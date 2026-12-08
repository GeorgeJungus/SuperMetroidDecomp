using SuperMetroid.Tooling;
using static SuperMetroid.Verification.Harness.RepositoryInputsVerification;
using System.Text;
using System.Text.Json.Nodes;
using SuperMetroid.AssetExtraction.Cartridge;
using static SuperMetroid.Verification.Harness.SuiteTimingVerification;
using SuperMetroid.Core.Frontend.Ending;
using SuperMetroid.Core.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction.Frontend.Ending.Artwork;
using SuperMetroid.AssetExtraction;
namespace SuperMetroid.Verification.Frontend.Ending.Artwork;
using SuperMetroid.Verification.Harness;
using SuperMetroid.Core.Assets;

/// <summary>Checks extracted staff-credit rows, playback cadence, and document validation.</summary>
internal static class CreditsPresentationVerification
{
    /// <summary>Compares every native credit row and exercises runtime scrolling and strict JSON validation.</summary>
    internal static void VerifyCreditsPresentation(string romPath)
    {
        ISnesAddressSpace bus = SuperMetroid.AssetExtraction.Cartridge.CartridgeImportAddressSpaceTooling.LoadRetailRom(romPath);
        var extracted = SuperMetroid.AssetExtraction.Frontend.Ending.CreditsPresentationExtractor.Document(bus);

        CreditsPresentation presentation = CreditsPresentation.Compile(extracted);
        ushort[][] nativeRows =
            SuperMetroid.AssetExtraction.Frontend.Ending.CreditsPresentationExtractor.ReadNativeRows(bus);
        AssertEqual(nativeRows.Length,
            CreditsPresentationDefinitions.RowCount, "installed credits retain the fixed native schedule");
        for (int row = 0; row < nativeRows.Length; row++)
        {
            AssertTrue(BackgroundTileWordBytes.Words(presentation.GetRow(row)).SequenceEqual(nativeRows[row]),
                $"installed credits row {row}, encoded through the codec, matches the native row program");
        }

        // Every row the installed document gives text is a row one of the roll's line pictures covers.
        for (int row = 0; row < nativeRows.Length; row++)
        {
            int top = row * CreditsPresentationDefinitions.RowHeight;
            AssertTrue(CreditsRollLines.Lines.Any(line => line.Top <= top && top < line.Top + line.Height)
                || presentation.GetRow(row).ToArray().All(tile => tile == CreditsPresentationDefinitions.BlankTile),
                $"credits row {row} with text is covered by a line picture");
        }

        // Exercise actual runtime cadence through completion. CreditsScroll has no bus
        // dependency, so this also proves installed playback cannot fall back to ROM text. The native
        // row object takes a row every eight scrolled pixels and finishes on the boundary after its final
        // row; the roll finishes on the same update.
        var runtime = new CreditsScroll();
        int nativeFinish = (nativeRows.Length + 1) * CreditsPresentationDefinitions.RowHeight;
        int updates = 0;
        while (!runtime.Finished)
        {
            AssertTrue(updates < 2 * nativeFinish, "credits finish within the native row object's updates");
            runtime.Step();
            updates++;
        }
        AssertEqual(2 * nativeFinish, updates, "credits finish on the native boundary after the final installed row");
        AssertEqual(nativeFinish, runtime.ScrolledPixels, "credits finish having scrolled to the native boundary after the final row");

        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(extracted with { Version = 2 },
            "unsupported staff-credit schema rejected"));
        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(extracted with { Lines = extracted.Lines[1..] },
            "missing staff-credit line rejected"));
        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(FirstLine(extracted, line => line with { Id = "wrong" }),
            "reordered staff-credit identity rejected"));
        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(FirstLine(extracted, line => line with { Text = "BAD?" }),
            "unsupported staff-credit glyph rejected"));
        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(FirstLine(extracted, line => line with { Column = 31 }),
            "overflowing staff-credit line rejected"));
        Suite(nameof(VerifyBadCreditDocument), () => VerifyBadCreditDocument(FirstLine(extracted, line => line with { Palette = 8 }),
            "invalid staff-credit palette rejected"));

        Console.WriteLine(
            $"Credits presentation: {nativeRows.Length} native rows, 67 editable lines, " +
            "runtime cadence and strict validation pass.");
    }

    /// <summary>Checks that compiling rejects the specified invalid credit document.</summary>
    private static void VerifyBadCreditDocument(CreditsPresentationDocument document, string identity) =>
        AssertThrows<InvalidDataException>(() => CreditsPresentation.Compile(document), identity);

    /// <summary><paramref name="document"/> with its first line edited by <paramref name="edit"/>.</summary>
    private static CreditsPresentationDocument FirstLine(CreditsPresentationDocument document,
        Func<CreditsLineDocument, CreditsLineDocument> edit) =>
        document with { Lines = [edit(document.Lines[0]), .. document.Lines[1..]] };

    /// <summary>Dispatches the cartridge-backed credits presentation verification command.</summary>
    [VerificationCommand("--credits-presentation")]
    internal static int CreditsPresentationCommand()
    {
        string creditsRom = RepositoryRomPath;
        Suite(nameof(VerifyCreditsPresentation), () => VerifyCreditsPresentation(creditsRom));
        return 0;
    }
}
