namespace SuperMetroid.Core.Bosses.MotherBrain;

/// <summary>
/// The room's random number as one Mother Brain update reads it without advancing the generator. Mother Brain's
/// choices read its named fields and the named chances they take, so the sample answers those questions by name; the range 0..65535 is the generator's own and is load-bearing, because each test reads a different
/// part of the same number.
/// </summary>
public readonly partial record struct MotherBrainRandomSample
{
    /// <summary>The number of distinct values the generator produces.</summary>
    private const int ValueCount = 65536;

    /// <summary>Retains one generator value from zero through 65535.</summary>
    private MotherBrainRandomSample(int value) => Value = value;

    /// <summary>The sampled generator value, from zero through 65535.</summary>
    private int Value { get; }

    /// <summary>The value <paramref name="field"/> reads from the number.</summary>
    /// <param name="field">The choice the number makes.</param>
    internal int Read(RandomSampleField field) => field.Of(Value);
}
