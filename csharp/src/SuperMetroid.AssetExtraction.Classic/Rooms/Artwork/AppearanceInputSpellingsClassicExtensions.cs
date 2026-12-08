using SuperMetroid.Core.Assets;
using SuperMetroid.Core.Rooms.Artwork;

namespace SuperMetroid.AssetExtraction.Rooms.Artwork;

/// <summary>The members of <see cref="AppearanceInputSpellings"/> only the classic game's installation uses.</summary>
internal static partial class AppearanceInputSpellingsClassicExtensions
{
    extension(AppearanceInputSpellings)
    {
        /// <summary>The input <paramref name="token"/> spells.</summary>
        /// <exception cref="InvalidDataException">The token spells no appearance input.</exception>
        internal static AppearanceInput Parse(string token)
        {
            ArgumentException.ThrowIfNullOrEmpty(token);
            if (token == AppearanceInputTokens.KraidBackdrop)
                return AppearanceInputSpellings.KraidBackdrop;
            if (token.StartsWith(AppearanceInputTokens.AnimationPrefix, StringComparison.Ordinal) && token.Length > AppearanceInputTokens.AnimationPrefix.Length)
                return new AnimationAppearance(new ArtworkAnimation(token[AppearanceInputTokens.AnimationPrefix.Length..]));
            if (token.StartsWith(AppearanceInputTokens.EncounterLookPrefix, StringComparison.Ordinal)
                && token[AppearanceInputTokens.EncounterLookPrefix.Length..].Split(' ') is [string encounterName, string lookName]
                && EncounterArtworkKeys.Installed.TryParse(encounterName, out EncounterArtwork encounter) && lookName.Length > 0)
                return new EncounterLookAppearance(new EncounterLook(encounter, lookName));
            throw new InvalidDataException($"No appearance input is spelled \"{token}\".");
        }
    }
}
