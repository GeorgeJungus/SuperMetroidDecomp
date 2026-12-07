using System.Collections.Concurrent;

namespace SuperMetroid.AssetExtraction.Engine;

/// <summary>
/// Runs work that fills the processors the rest of the writing leaves idle: its tasks run on threads of its own, one for
/// each of the processor's, below normal priority, so whatever the writing waits on is never slowed by it. Work started
/// in one of its tasks that schedules on the current scheduler (<see cref="Parallel"/>'s loops) runs here too.
/// Disposing it ends its threads once every task given has run.
/// </summary>
internal sealed partial class IdleProcessorScheduler : TaskScheduler, IDisposable
{
    /// <summary>The tasks waiting for a thread.</summary>
    private readonly BlockingCollection<Task> _waiting = [];

    /// <summary>The threads the tasks run on.</summary>
    private readonly Thread[] _threads;

    /// <summary>Whether the calling thread is one of a scheduler's.</summary>
    [ThreadStatic]
    private static IdleProcessorScheduler? t_runningFor;

    /// <summary>A scheduler with its threads started.</summary>
    internal IdleProcessorScheduler()
    {
        _threads = new Thread[Environment.ProcessorCount];
        for (int index = 0; index < _threads.Length; index++)
        {
            _threads[index] = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.BelowNormal, Name = $"Idle processor work {index}" };
            _threads[index].Start();
        }
    }

    /// <inheritdoc />
    public override int MaximumConcurrencyLevel => _threads.Length;

    /// <summary>Runs <paramref name="work"/> here.</summary>
    internal Task Run(Action work) => Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.DenyChildAttach, this);

    /// <summary>Ends the threads once every task given has run.</summary>
    public void Dispose()
    {
        _waiting.CompleteAdding();
        foreach (Thread thread in _threads)
            thread.Join();
        _waiting.Dispose();
    }

    /// <inheritdoc />
    protected override void QueueTask(Task task) => _waiting.Add(task);

    /// <inheritdoc />
    /// <remarks>A task is run in line only on the scheduler's own threads, so none of its work runs at another's priority.</remarks>
    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) =>
        t_runningFor == this && TryExecuteTask(task);

    /// <inheritdoc />
    protected override IEnumerable<Task> GetScheduledTasks() => [.. _waiting];

    /// <summary>What each thread does: the tasks waiting, one at a time, until the scheduler is disposed.</summary>
    private void Run()
    {
        t_runningFor = this;
        foreach (Task task in _waiting.GetConsumingEnumerable())
            TryExecuteTask(task);
    }
}
