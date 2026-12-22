using System.Text;

namespace discordScreenshots.Patches
{
    internal static class DeathScreenshotName
    {
        // Limit only the player part. Leave the timestamp and image extension intact.
        internal static string FileStem(string name)
        {
            const int limit = 48;
            StringBuilder result = new StringBuilder(limit);
            for (int i = 0; i < name.Length && result.Length < limit; i++)
            {
                int width = char.IsSurrogatePair(name, i) ? 2 : 1;
                if (char.IsLetterOrDigit(name, i))
                {
                    if (result.Length + width > limit)
                        break;
                    result.Append(name, i, width);
                }
                else if (result.Length > 0 && result[result.Length - 1] != '_')
                {
                    result.Append('_');
                }
                i += width - 1;
            }
            return result.Length == 0 ? "Player" : result.ToString().TrimEnd('_');
        }

        internal static string EscapeMarkdown(string name)
        {
            StringBuilder result = new StringBuilder();
            foreach (char c in name)
            {
                if (@"\*_`~|[]<>".IndexOf(c) >= 0)
                    result.Append('\\');
                result.Append(c);
                if (c == '@')
                    result.Append('\u200B'); // Prevent mentions such as @everyone.
            }
            return result.ToString();
        }
    }
}
