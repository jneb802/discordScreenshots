using System;
using discordScreenshots.Patches;

string longName = new string('A', 120);
var cases = new (string Name, string Stem, string Message)[]
{
    ("Einar", "Einar", "Einar"),
    ("VOo\"Spider\"Oov", "VOo_Spider_Oov", "VOo\"Spider\"Oov"),
    (@"Ice\Wolf", "Ice_Wolf", @"Ice\\Wolf"),
    ("Ice/Wolf", "Ice_Wolf", "Ice/Wolf"),
    ("Ice:Wolf", "Ice_Wolf", "Ice:Wolf"),
    ("Wolf🐺", "Wolf", "Wolf🐺"),
    ("🐺", "Player", "🐺"),
    ("Róttén", "Róttén", "Róttén"),
    ("Ice Wolf", "Ice_Wolf", "Ice Wolf"),
    (longName, longName.Substring(0, 48), longName),
    ("**Wolf**_x_", "Wolf_x", @"\*\*Wolf\*\*\_x\_"),
    ("A\r\nB", "A_B", "A\r\nB"),
    ("@everyone", "everyone", "@\u200Beveryone"),
    ("[a]|`~<b>", "a_b", @"\[a\]\|\`\~\<b\>")
};
foreach ((string name, string stem, string message) in cases)
{
    if (DeathScreenshotName.FileStem(name) != stem)
        throw new Exception($"Wrong file stem for {name}");
    if (DeathScreenshotName.EscapeMarkdown(name) != message)
        throw new Exception($"Wrong message for {name}");
}
Console.WriteLine($"Passed both checks for {cases.Length} names.");
