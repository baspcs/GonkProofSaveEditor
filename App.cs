// GonkProof Save Editor
// Created by baspcs with the assistance of Claude.
// Free. Download it only from Nexus Mods or github.com/baspcs, and report bugs there too. It never connects to the internet.
// Provided as is, with no warranty of any kind. Use at your own risk and keep backups. See README.txt.
// Unofficial fan tool. Not affiliated with or endorsed by CD PROJEKT RED or Anthropic.

/*
================================================================================
 CREDITS AND STAYING SAFE
================================================================================

 Created by baspcs with the assistance of Claude.

 baspcs, a novice coder, started writing this program in C#, then realized that
 Claude could build it faster and better, and handed the coding over. The code
 in this version was written by Claude. baspcs came up with the idea, chose the
 features and design, and tested it in the game.

 Music: "Cyberpunk - Cyberpunk Music" by ViacheslavStarostin, from Pixabay, used
 under the Pixabay Content License. It is here as part of this program. Please
 don't share the track on its own; get it from the artist's page instead:
 https://pixabay.com/music/electro-cyberpunk-cyberpunk-music-647789/

 This program is free. If you paid for it, someone is selling it without
 permission.

 There are only two safe places to download it, both run by baspcs:

 - Nexus Mods: the GonkProof Save Editor page
 - GitHub: github.com/baspcs

 If you got it anywhere else, don't trust it.

 This program will never:

 - ask to connect to the internet, or for permission through your
   firewall
 - ask for money, a password, an account or an email address
 - ask for administrator rights
 - ask you to turn off your antivirus
 - download or install anything else, or start with Windows

 If it does any of these things, or anything else seems out of the
 ordinary, you may have a copy that someone changed to do harm. Close
 it, delete it right away, and scan your PC for viruses.

 One warning is normal: Windows may say that the publisher is unknown,
 because the program is not signed.

 To report a bug, use the page you downloaded from:

 - Nexus Mods: the Bugs tab on the mod page
 - GitHub: the Issues tab on the project page

 Say what you did, what happened, and which game version you have. The
 log file helps too, but look it over first, because it can include
 folder names from your PC.


================================================================================
 WHAT THIS PROGRAM DOES
================================================================================

 This is a save editor for Cyberpunk 2077 on PC. You pick one of your saves,
 change numbers such as your level, money or ammo, and it writes a save that the
 game can load. It works on save files only. It doesn't touch the game itself,
 your mods or the internet.


 LANGUAGE AND SYSTEM REQUIREMENTS

 Written in    C# (version 7), with Windows Forms for the windows and buttons.
               It uses no outside libraries.
 Windows       10 or 11.
 .NET          Microsoft .NET Framework 4.5 or newer. Windows 10 and 11 already
               include a newer 4.x version, so there is normally nothing to
               install. The separate downloads named ".NET 6", ".NET 8" and so on
               are a different product and aren't needed.
 Game          Cyberpunk 2077 on PC, with saves from version 2.0 or later. Tested
               with saves from 2.0, 2.31, 2.5 and 2.51.
 Disk space    About 8 MB for the program, most of it music, plus room for
               backups. A full backup is as big as all your saves together.
 To build it   Compile Engine.cs and App.cs together as a Windows program, with
               references to System, System.Core, System.Drawing and
               System.Windows.Forms. The music is an embedded resource named
               music.mp3. It isn't in the source folder, and the program works
               without it.


 HOW TO FIND YOUR WAY AROUND

 Opening
   A splash screen waits for any key or a click. Then a "breaching" screen plays
   for three seconds. That part is only for show, since nothing is loading.
   Background music plays quietly on a loop. Above the save list, the speaker
   button turns it off and the slider sets the volume. Both are remembered.

 Start screen
   Warns that this is experimental, shows where the game keeps its saves, and
   asks you to copy them somewhere safe by hand. The rest of the program stays
   hidden until you choose a theme.

 Save list (left side)
   Every save in the folder, newest first, with its level, date and game version.
   Click one to open it.

   Refresh       Looks for new or changed saves.
   Config        Sets where your saves are and where backups go. The usual folders
                 are already filled in, so most people never need it.
   Saves         Opens the current save folder in File Explorer.
   Full backup   Copies every save into a new dated folder in the backup folder,
                 and checks each copy.
   Backups       Opens the backup folder. Unless you change it, that is
                 Documents\GonkProof Save Editor Backups.

 Character tab
   Level and Street Cred, with the XP toward the next level of each
   Unspent attribute, perk and relic points
   The five attributes: Body, Reflexes, Technical Ability, Intelligence, Cool
   The five skills and their XP: Solo, Shinobi, Engineer, Netrunner, Headhunter

 Inventory tab
   Eurodollars, four kinds of ammo, and item and quickhack components.
   Greyed out items are ones V isn't carrying. Pick one up in the game first.

 Max buttons
   Max                   Next to each box. Sets it to the highest value allowed.
   Max all               At the bottom of each tab. Does the same for the whole
                         tab, after asking if you are sure. On the Character tab,
                         XP goes to 0, because there is none to earn at the top
                         level. Items V isn't carrying are skipped.
   These never lower a number, and nothing is saved until you save.

 Bottom row
   Save as a new slot    Writes your changes as a new manual save. The original
                         stays as it was. This is the safer choice.
   Overwrite this save   Backs up the save, then replaces it. The game has to be
                         closed.
   Undo changes          Puts every number back to what is in the save.
   Theme                 Changes the colors and the window title: Zetatech,
                         Arasaka, Kiroshi, Raven or Night Corp. Only the look
                         changes.

 Limits
   A number that is too high changes to the highest value allowed. A negative
   number changes to 0, or to the lowest value allowed if the game doesn't use 0.
   Level and point limits are lower for saves without Phantom Liberty. A number
   that was already over a limit is left alone unless you change it.
   The limits for XP, eurodollars and components are safety limits chosen for this
   program, because no published game limit was found.


 HOW IT WORKS

 Each save is a folder. Inside are sav.dat (the save itself), metadata.9.json (a
 small text file with details such as the level and date) and a screenshot.

  1. Read      sav.dat is loaded into memory. The file on disk isn't touched.
  2. Unpack    The game stores the save as a row of compressed blocks. Each one
               is unpacked and joined into one long piece of data.
  3. Find      The save has its own table of contents. The program uses it to go
               to the sections for V's character, stats and inventory, and finds
               the spot where each number is kept.
  4. Change    Only the numbers you edited are replaced. Level, skill levels and
               attributes are stored in two places, so both are changed together.
               If the two copies can't be matched safely, those boxes are locked.
               The game leaves out some numbers when they are 0. To set one of
               those, the program makes room for it and updates the table of
               contents to match.
  5. Repack    Blocks that changed are compressed again. All others are copied
               exactly as they were.
  6. Check     The finished save is opened again from scratch, and every number
               the program knows about is compared with what it should be. If
               anything is off, nothing is written.
  7. Write     The save goes to disk and is read back to make sure it arrived
               intact. metadata.9.json is updated too. If an overwrite fails, the
               backup is put back.

 The check proves that the file is well formed and the numbers are right. It can't
 prove that the game will like every combination, so keep your own backups.


 WHERE THINGS ARE IN THE CODE

 Engine.cs   Everything that understands sav.dat: Lz4 (compression), Package (the
             game's own data format) and SaveFile (steps 1 to 6). It has no
             windows or buttons, so it can be used on its own.
 App.cs      This file. SaveStore handles files, folders, backups and writing. Theme and
             Look hold the colors. NumBox is a number box with limits. IntroScreen,
             StartScreen and MainForm are the screens you see, in that order. Music
             plays the background track.


================================================================================
 VERSION HISTORY
================================================================================

 Versions 1.0 to 1.16 were made in December 2026. Newest first.

 1.16
 - Added GitHub as a second place to download the program
 - Bug reports now go through Nexus Mods or GitHub

 1.15
 - Renamed the program to GonkProof Save Editor. It was called
   Cyberpunk Save Editor before.

 1.14
 - Built the music into the program, so there is no separate music file
 - Added a volume slider next to the music button

 1.13
 - Added a splash screen and a three-second breaching effect
 - Added background music, with a button to turn it off

 1.12
 - Added a Max button to every box, and Max all to both tabs
 - Replaced Select with Config, which sets the save and backup folders
 - The full backup message can now open the backup folder too

 1.11
 - Fixed hover descriptions that were cut off on Windows

 1.10
 - Added limits, so numbers that are too high or negative are corrected
 - Fixed a bug where one save's high number raised the limit for the
   next save opened
 - Added hover descriptions to the buttons and boxes
 - Renamed Saves to Select, added a new Saves button that opens the
   save folder, and shortened "Back up all saves" to "Full backup"

 1.9
 - Moved full backups out of the save folder and into Documents
 - Took the backup button off the start screen, so people make their
   own backup first
 - Renamed the Folder button to Saves

 1.8
 - Added a button that backs up every save at once

 1.7
 - Added the Kiroshi, Raven and Night Corp themes
 - Added a theme picker

 1.6
 - Added themes, starting with Zetatech and Arasaka
 - Added the start screen with the warning and backup instructions

 1.5
 - Gave the window an in-game style name

 1.4
 - Redesigned the program to look like an in-game menu, always dark

 1.3
 - Added the readme and credits

 1.2
 - Fixed the problem that kept the program from opening on Windows

 1.1
 - Added a log file and error messages, to find out why 1.0 wouldn't
   open

 1.0
 - First version: edit level, points, attributes, skills, money, ammo
   and components


================================================================================
 IDEAS FOR FUTURE VERSIONS
================================================================================

 None of these have been started, and none are promised. They are grouped by how
 hard they look from here.

 Should be fairly simple
  - Edit more things that V carries in stacks, such as grenades and healing items
  - Remember the last theme
  - Show the start screen only the first time, or once per version
  - Restore a backup from inside the program, and clear out old ones
  - A summary of all changes before saving
  - Compare two saves side by side
  - A high contrast theme and more color choices
  - Other languages

 Possible, but needs more research into the save format
  - Add stackable items that V isn't carrying yet, including the greyed out ones
  - Add weapons, including iconic ones
  - Add clothes, and unlock outfits in the wardrobe
  - Edit an item's attributes: tier, damage, armor, and mod slots
  - Add or swap weapon mods, scopes and silencers
  - Add cyberware and change cyberware capacity
  - Add quickhacks and crafting recipes
  - Add vehicles to V's garage
  - Refund or reset perks and attributes
  - Remove unwanted items, or everything marked as junk
  - A searchable item list with names and pictures

 Hard or risky
  - Change quest progress, choices or relationships. One wrong value could break a
    story much later, long after the save seemed fine.
  - Change V's appearance, voice or life path
  - Items added by mods. These only work if the same mods are installed.
  - Move a character between PC and console saves
  - Unlock level editing for older saves where it is locked now

 Upkeep
  - Test with new game patches as they come out
  - Test on more saves from more players, including ones without Phantom Liberty
  - Find the game's real XP needed for each level, and use it as the XP limit

================================================================================
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;
using System.Windows.Forms;

[assembly: AssemblyTitle("GonkProof Save Editor")]
[assembly: AssemblyProduct("GonkProof Save Editor")]
[assembly: AssemblyDescription("Unofficial save editor for Cyberpunk 2077. Created by baspcs with the assistance of Claude. Free. Use at your own risk.")]
[assembly: AssemblyCompany("baspcs with the assistance of Claude")]
[assembly: AssemblyCopyright("Created by baspcs with the assistance of Claude. No warranty.")]
[assembly: AssemblyVersion("1.16.0.0")]

namespace CpSaveEditor
{
    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        static readonly string LogName = "GonkProofSaveEditor-log.txt"; static string logPath;
        public static void Log(string m)
        {
            var line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "  " + m + "\r\n";
            if (logPath != null) { try { File.AppendAllText(logPath, line); } catch { } return; }
            foreach (var d in new[] { AppDomain.CurrentDomain.BaseDirectory, Path.GetTempPath() })
                try { var p = Path.Combine(d, LogName); File.WriteAllText(p, line); logPath = p; return; } catch { }
        }
        public static void Fail(string where, Exception x)
        {
            Log("ERROR (" + where + "): " + x);
            try { MessageBox.Show("The editor ran into a problem. Your saves were not changed by it.\n\n" + x.GetType().Name + ": " + x.Message + "\n\nDetails are in:\n" + logPath, "GonkProof Save Editor", MessageBoxButtons.OK, MessageBoxIcon.Error); } catch { }
        }
        [STAThread]
        static void Main(string[] args)
        {
            Log("Started, version 1.16, " + Environment.OSVersion + ", .NET " + Environment.Version + ", 64-bit " + Environment.Is64BitProcess);
            AppDomain.CurrentDomain.UnhandledException += (o, e) => Log("ERROR (unhandled): " + e.ExceptionObject);
            try { Run(args); Log("Closed normally"); } catch (Exception x) { Fail("startup", x); }
        }
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void Run(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (o, e) => Fail("window", e.Exception);
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Log("Building the window"); var f = new MainForm(args.Length > 0 ? args[0] : null);
            f.Shown += (o, e) => Log("Window is open at " + f.Bounds + " on screen " + Screen.PrimaryScreen.WorkingArea);
            Log("Opening the window"); Application.Run(f);
        }
    }

    /// <summary>File handling: listing, backups, writing. Kept apart from the window so it can be tested.</summary>
    public static class SaveStore
    {
        /// <summary>The usual save folder, written the way people paste it into the Run box or File Explorer.</summary>
        public const string ShownFolder = @"%USERPROFILE%\Saved Games\CD Projekt Red\Cyberpunk 2077\";
        public static string DefaultFolder { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Saved Games", "CD Projekt Red", "Cyberpunk 2077"); } }
        public static readonly string DefaultBackups = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "GonkProof Save Editor Backups");
        /// <summary>The two folders in use. They are the default ones unless someone changed them with the Config button.</summary>
        public static string SavesFolder = DefaultFolder, BackupFolder = DefaultBackups;

        // Config choices, and the music settings, are kept in a small text file next to the program, or in the user's AppData if that folder is read only.
        static string[] SettingsFiles { get { return new[] { AppDomain.CurrentDomain.BaseDirectory, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GonkProof Save Editor") }.Select(d => Path.Combine(d, "GonkProofSaveEditor-settings.txt")).ToArray(); } }
        public static void LoadFolders()
        {
            try
            {
                var f = SettingsFiles.Where(File.Exists).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault(); if (f == null) return;
                foreach (var l in File.ReadAllLines(f))
                {
                    int i = l.IndexOf('='); if (i < 0) continue; var v = l.Substring(i + 1).Trim(); int loud; if (l.StartsWith("music=")) Music.On = v != "off"; if (l.StartsWith("volume=") && int.TryParse(v, out loud)) Music.Volume = loud; if (v == "" || !Path.IsPathRooted(v)) continue;
                    if (l.StartsWith("saves=")) SavesFolder = v; if (l.StartsWith("backups=")) BackupFolder = v;
                }
            }
            catch (Exception x) { Program.Log("The settings could not be read: " + x.Message); }
        }
        public static void KeepFolders(string saves, string backups)
        {
            // a default folder is left blank, so it keeps following Windows if the user's folders move
            var text = "Settings for GonkProof Save Editor. A blank folder means the default.\r\nmusic=" + (Music.On ? "on" : "off") + "\r\nvolume=" + Music.Volume + "\r\nsaves=" + (Same(saves, DefaultFolder) ? "" : saves) + "\r\nbackups=" + (Same(backups, DefaultBackups) ? "" : backups) + "\r\n"; Exception last = null;
            foreach (var f in SettingsFiles) try { Directory.CreateDirectory(Path.GetDirectoryName(f)); File.WriteAllText(f, text); SavesFolder = saves; BackupFolder = backups; return; } catch (Exception x) { last = x; }
            throw new IOException("The settings could not be saved. " + last.Message);
        }
        static string Full(string p) { return Path.GetFullPath(p).TrimEnd('\\', '/'); }
        public static bool Same(string a, string b) { return string.Equals(Full(a), Full(b), StringComparison.OrdinalIgnoreCase); }
        public static bool Inside(string child, string parent) { return (Full(child) + Path.DirectorySeparatorChar).StartsWith(Full(parent) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase); }

        public static string Meta(string text, string key)
        {
            var m = Regex.Match(text, "\"" + key + "\"\\s*:\\s*(\"([^\"]*)\"|[-\\d.]+)"); if (!m.Success) return "";
            return m.Groups[2].Success ? m.Groups[2].Value : m.Groups[1].Value;
        }
        static string SetMeta(string text, string key, string value)
        { return new Regex("(\"" + key + "\"\\s*:\\s*)(\"[^\"]*\"|[-\\d.]+)").Replace(text, m => m.Groups[1].Value + value, 1); }

        public static string MetaPath(string dir) { return Path.Combine(dir, "metadata.9.json"); }

        static string NewMeta(string text, Dictionary<string, long> v, int size, string name)
        {
            var map = new Dictionary<string, string> { { "level", "lvl.Level" }, { "streetCred", "lvl.StreetCred" }, { "strength", "attr.Strength" }, { "intelligence", "attr.Intelligence" }, { "reflexes", "attr.Reflexes" }, { "technicalAbility", "attr.TechnicalAbility" }, { "cool", "attr.Cool" } };
            foreach (var m in map) if (v.ContainsKey(m.Value)) text = SetMeta(text, m.Key, v[m.Value] + ".0");
            text = SetMeta(text, "fileSize", size.ToString());
            if (name != null)
            {
                text = SetMeta(text, "name", "\"" + name + "\"");
                text = SetMeta(text, "timestampString", "\"" + DateTime.Now.ToString("HH:mm:ss, dd.MM.yyyy", CultureInfo.InvariantCulture) + "\"");
            }
            return text;
        }
        static void Verify(string path, byte[] want)
        { if (!File.ReadAllBytes(path).SequenceEqual(want)) throw new IOException("The file on disk does not match what was written: " + path); }

        /// <summary>Writes the edit as a brand new manual save. The original is only read.</summary>
        public static string SaveAsNew(string dir, byte[] sav, Dictionary<string, long> changes)
        {
            var root = Path.GetDirectoryName(dir); int n = 0;
            foreach (var d in Directory.GetDirectories(root, "ManualSave-*")) { int k; if (int.TryParse(Path.GetFileName(d).Substring(11), out k)) n = Math.Max(n, k + 1); }
            string name = "ManualSave-" + n, to = Path.Combine(root, name), tmp = Path.Combine(Path.GetTempPath(), "cpse-" + Guid.NewGuid().ToString("N"));
            var meta = NewMeta(File.ReadAllText(MetaPath(dir)), changes, sav.Length, name);
            Directory.CreateDirectory(tmp);
            try
            {
                foreach (var f in Directory.GetFiles(dir)) { var fn = Path.GetFileName(f); if (fn != "sav.dat" && fn != "metadata.9.json") File.Copy(f, Path.Combine(tmp, fn)); }
                File.WriteAllBytes(Path.Combine(tmp, "sav.dat"), sav); File.WriteAllText(MetaPath(tmp), meta, new UTF8Encoding(false));
                Verify(Path.Combine(tmp, "sav.dat"), sav);
                Directory.CreateDirectory(to);
                foreach (var f in Directory.GetFiles(tmp)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), false);
                Verify(Path.Combine(to, "sav.dat"), sav);
            }
            finally { try { Directory.Delete(tmp, true); } catch { } }
            return name;
        }
        public static string Backup(string dir)
        {
            var to = Path.Combine(BackupFolder, Path.GetFileName(dir) + " " + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")); Directory.CreateDirectory(to);
            foreach (var f in Directory.GetFiles(dir)) { var t = Path.Combine(to, Path.GetFileName(f)); File.Copy(f, t, true); Verify(t, File.ReadAllBytes(f)); }
            return to;
        }
        /// <summary>Copies every save, plus loose files, into a new dated folder in the backup folder and checks each copy. The originals are only read.</summary>
        public static string BackupAll(string root, Action<int, int> progress, out int count)
        {
            var saves = Directory.Exists(root) ? Directory.GetDirectories(root).Where(d => File.Exists(Path.Combine(d, "sav.dat"))).ToArray() : new string[0]; count = saves.Length;
            if (count == 0) throw new IOException("There are no saves in this folder:\n" + root);
            var loose = Directory.GetFiles(root); long size = loose.Concat(saves.SelectMany(d => Directory.GetFiles(d))).Sum(f => new FileInfo(f).Length), free = long.MaxValue;
            try { free = new DriveInfo(Path.GetPathRoot(BackupFolder)).AvailableFreeSpace; } catch (Exception) { }
            if (free < size + (50L << 20)) throw new IOException("There isn't enough free space on the drive that holds your backup folder. The backup needs about " + ((size >> 20) + 50) + " MB.");
            string stamp = Path.Combine(BackupFolder, "All saves " + DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture)), to = stamp; for (int n = 2; Directory.Exists(to); n++) to = stamp + " (" + n + ")";
            string part = to + " unfinished"; Directory.CreateDirectory(part);
            try
            {
                foreach (var f in loose) CopyChecked(f, part);
                for (int i = 0; i < saves.Length; i++)
                {
                    progress(i + 1, saves.Length); var d = Path.Combine(part, Path.GetFileName(saves[i])); Directory.CreateDirectory(d);
                    foreach (var f in Directory.GetFiles(saves[i])) CopyChecked(f, d);
                }
                Directory.Move(part, to);
            }
            catch { try { Directory.Delete(part, true); } catch { } throw; }
            return to;
        }
        static void CopyChecked(string file, string dir) { var t = Path.Combine(dir, Path.GetFileName(file)); File.Copy(file, t, false); Verify(t, File.ReadAllBytes(file)); }

        /// <summary>Backs up the whole save, then replaces it.</summary>
        public static string Overwrite(string dir, byte[] sav, Dictionary<string, long> changes)
        {
            var b = Backup(dir); string p = Path.Combine(dir, "sav.dat");
            try
            {
                var meta = NewMeta(File.ReadAllText(MetaPath(dir)), changes, sav.Length, null);
                File.WriteAllBytes(p, sav); Verify(p, sav); File.WriteAllText(MetaPath(dir), meta, new UTF8Encoding(false));
            }
            catch { foreach (var f in Directory.GetFiles(b)) File.Copy(f, Path.Combine(dir, Path.GetFileName(f)), true); throw; }
            return b;
        }
    }

    /// <summary>One look for the whole program: the pretend brand, the window title and every color.</summary>
    class Theme
    {
        public string Maker, Tool; public Color Back, Deck, Row, Main, MainDim, Hero, Fill, FillHot, FillText, Edit, Warn, TabText, TabFill, TabLine, Grey, Off, White, Hover, Idle, Pick, Scan, Rule;
        public string Title { get { return Maker + "  //  " + Tool; } }
        static Color C(int rgb) { return Color.FromArgb(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255); }
        /// <summary>Colors that ordinary labels and panels use. A theme change swaps them one for one, so no two may be the same.</summary>
        public Color[] Shared { get { return new[] { Back, Deck, Row, Main, Hero, Warn, Grey, Off, White, Rule }; } }

        public static readonly Theme Zetatech = new Theme
        {
            Maker = "ZETATECH", Tool = "CHIPWARE TUNER", Back = C(0x090B11), Deck = C(0x111321), Row = C(0x191E2F), Main = C(0x4DECE6), MainDim = C(0x235C66), Hero = C(0xFFD65C), Fill = C(0xFFD65C), FillHot = C(0xFFE68C), FillText = C(0x000000),
            Edit = C(0xFFD65C), Warn = C(0xFF5C58), TabText = C(0xFF5C58), TabFill = C(0x5C1C24), TabLine = C(0x963036), Grey = C(0x96A0AC), Off = C(0x4E5864), White = C(0xE2F4F4), Hover = C(0x183A42), Idle = C(0x282F3E), Pick = C(0x143E46), Scan = C(0x0E1219), Rule = C(0x223040)
        };
        public static readonly Theme Arasaka = new Theme
        {
            Maker = "ARASAKA", Tool = "PERSONNEL OVERRIDE", Back = C(0x050404), Deck = C(0x0E0A0B), Row = C(0x1E1113), Main = C(0xFF4A44), MainDim = C(0x6E2224), Hero = C(0xFFFAF7), Fill = C(0xD0161E), FillHot = C(0xE82A30), FillText = C(0xFFFFFF),
            Edit = C(0xFFB24A), Warn = C(0xFFB24B), TabText = C(0xA08C8C), TabFill = C(0x241A1C), TabLine = C(0x4A3436), Grey = C(0xA89696), Off = C(0x665354), White = C(0xEFDEDC), Hover = C(0x3A1417), Idle = C(0x33201F), Pick = C(0x4A1216), Scan = C(0x0C0708), Rule = C(0x3E2022)
        };
        public static readonly Theme Kiroshi = new Theme
        {
            Maker = "KIROSHI", Tool = "OPTICS CALIBRATOR", Back = C(0x0A0712), Deck = C(0x130E22), Row = C(0x1F1735), Main = C(0xB794FF), MainDim = C(0x503C80), Hero = C(0xFF8AD8), Fill = C(0xFF8AD8), FillHot = C(0xFFACE4), FillText = C(0x000000),
            Edit = C(0xFFD166), Warn = C(0xFFB454), TabText = C(0xA79AC4), TabFill = C(0x241B3C), TabLine = C(0x4C3D74), Grey = C(0xA49CB8), Off = C(0x5F5674), White = C(0xEDE7FA), Hover = C(0x33245C), Idle = C(0x2E2645), Pick = C(0x3A2868), Scan = C(0x0F0B1A), Rule = C(0x352A55)
        };
        public static readonly Theme Raven = new Theme
        {
            Maker = "RAVEN", Tool = "CYBERDECK DEBUGGER", Back = C(0x050906), Deck = C(0x0B130D), Row = C(0x142118), Main = C(0x5CF08A), MainDim = C(0x266B3D), Hero = C(0xD8FF5E), Fill = C(0x5CF08A), FillHot = C(0x8CF7AD), FillText = C(0x000000),
            Edit = C(0xFFC94D), Warn = C(0xFFA94D), TabText = C(0x8BA892), TabFill = C(0x18261C), TabLine = C(0x35543E), Grey = C(0x93A698), Off = C(0x50624F), White = C(0xDDF3E2), Hover = C(0x173A22), Idle = C(0x223428), Pick = C(0x1A4628), Scan = C(0x090F0A), Rule = C(0x233C2B)
        };
        public static readonly Theme NightCorp = new Theme
        {
            Maker = "NIGHT CORP", Tool = "CITIZEN RECORDS", Back = C(0x060A14), Deck = C(0x0C1426), Row = C(0x14203A), Main = C(0x6FA8FF), MainDim = C(0x2C4C80), Hero = C(0xE9C46A), Fill = C(0xE9C46A), FillHot = C(0xF3D78F), FillText = C(0x000000),
            Edit = C(0xFFD65C), Warn = C(0xFF9A5C), TabText = C(0x8FA0BC), TabFill = C(0x18243C), TabLine = C(0x384E78), Grey = C(0x98A5BA), Off = C(0x52607A), White = C(0xE3ECFA), Hover = C(0x1A3158), Idle = C(0x232F48), Pick = C(0x1D3A6A), Scan = C(0x0A101C), Rule = C(0x263858)
        };
        public static readonly Theme[] All = { Zetatech, Arasaka, Kiroshi, Raven, NightCorp };

        /// <summary>Emblems drawn for this program. They are original and are not the companies' logos from the game.</summary>
        public void Emblem(Graphics g, RectangleF r, Color line, Color accent, Color behind)
        {
            var old = g.SmoothingMode; g.SmoothingMode = SmoothingMode.AntiAlias; float s = Math.Min(r.Width, r.Height), x = r.X + (r.Width - s) / 2, y = r.Y + (r.Height - s) / 2; Func<float, float, PointF> P = (a, b) => new PointF(x + a * s, y + b * s);
            using (var n = new Pen(line, Math.Max(1.4f, s * .055f))) using (var b1 = new SolidBrush(line)) using (var b2 = new SolidBrush(accent))
            {
                if (this == Zetatech)
                {   // a chip with legs and a pulse running through it
                    for (int i = 0; i < 3; i++) { float t = .34f + i * .16f; g.DrawLine(n, P(t, .04f), P(t, .2f)); g.DrawLine(n, P(t, .8f), P(t, .96f)); g.DrawLine(n, P(.04f, t), P(.2f, t)); g.DrawLine(n, P(.8f, t), P(.96f, t)); }
                    g.DrawPolygon(n, new[] { P(.2f, .2f), P(.8f, .2f), P(.8f, .66f), P(.66f, .8f), P(.2f, .8f) });
                    using (var p = new Pen(accent, n.Width)) g.DrawLines(p, new[] { P(.3f, .52f), P(.42f, .52f), P(.48f, .34f), P(.56f, .66f), P(.61f, .52f), P(.7f, .52f) });
                }
                else if (this == Kiroshi)
                {   // six shutter blades of a camera lens, with a lit center
                    Func<double, float, PointF> A = (d, q) => P(.5f + q * (float)Math.Cos(d * Math.PI / 180), .5f + q * (float)Math.Sin(d * Math.PI / 180));
                    g.DrawEllipse(n, x + .06f * s, y + .06f * s, .88f * s, .88f * s); for (int i = 0; i < 6; i++) g.DrawLine(n, A(i * 60, .22f), A(i * 60 + 72, .44f));
                    g.DrawPolygon(n, new[] { A(0, .22f), A(60, .22f), A(120, .22f), A(180, .22f), A(240, .22f), A(300, .22f) }); g.FillEllipse(b2, x + .42f * s, y + .42f * s, .16f * s, .16f * s);
                }
                else if (this == Raven)
                {   // circuit traces branching from one core to five contacts
                    g.DrawLine(n, P(.5f, .94f), P(.5f, .2f)); g.DrawLines(n, new[] { P(.5f, .8f), P(.3f, .6f), P(.3f, .36f) }); g.DrawLines(n, new[] { P(.5f, .8f), P(.7f, .6f), P(.7f, .36f) }); g.DrawLines(n, new[] { P(.5f, .92f), P(.1f, .7f), P(.1f, .56f) }); g.DrawLines(n, new[] { P(.5f, .92f), P(.9f, .7f), P(.9f, .56f) });
                    foreach (var q in new[] { P(.5f, .13f), P(.3f, .3f), P(.7f, .3f), P(.1f, .5f), P(.9f, .5f) }) g.FillRectangle(b2, q.X - .075f * s, q.Y - .075f * s, .15f * s, .15f * s);
                }
                else if (this == NightCorp)
                {   // a crescent moon over a city horizon
                    using (var m = new GraphicsPath()) using (var cut = new GraphicsPath())
                    {
                        m.AddEllipse(x + .3f * s, y + .04f * s, .44f * s, .44f * s); g.FillPath(b2, m); cut.AddEllipse(x + .43f * s, y, .38f * s, .38f * s);
                        using (var bg = new SolidBrush(behind)) g.FillPath(bg, cut);
                    }
                    g.FillPolygon(b1, new[] { P(.04f, .94f), P(.04f, .72f), P(.2f, .72f), P(.2f, .6f), P(.36f, .6f), P(.36f, .78f), P(.48f, .78f), P(.48f, .56f), P(.64f, .56f), P(.64f, .7f), P(.8f, .7f), P(.8f, .64f), P(.96f, .64f), P(.96f, .94f) });
                }
                else
                {   // three office towers behind a guarded gate line
                    g.FillPolygon(b1, new[] { P(.4f, .16f), P(.6f, .04f), P(.6f, .76f), P(.4f, .76f) }); g.FillPolygon(b2, new[] { P(.14f, .42f), P(.34f, .3f), P(.34f, .76f), P(.14f, .76f) }); g.FillPolygon(b2, new[] { P(.66f, .3f), P(.86f, .42f), P(.86f, .76f), P(.66f, .76f) });
                    g.FillRectangle(b1, x + .04f * s, y + .84f * s, .92f * s, .08f * s);
                }
            }
            g.SmoothingMode = old;
        }
    }

    /// <summary>The theme in use, fonts and drawing helpers. Colors never come from Windows, so its light or dark setting has no effect.</summary>
    static class Look
    {
        public const string Version = "1.16"; public static Theme T = Theme.Zetatech;
        static string family;
        public static Font Get(float size, FontStyle st = FontStyle.Regular)
        {
            if (family == null)
            {
                var have = new HashSet<string>(FontFamily.Families.Select(f => f.Name));
                family = new[] { "Bahnschrift SemiCondensed", "Bahnschrift", "Segoe UI" }.FirstOrDefault(have.Contains) ?? FontFamily.GenericSansSerif.Name;
            }
            return new Font(family, size, st);
        }
        public static GraphicsPath Cut(int x, int y, int w, int h, int c)
        { var p = new GraphicsPath(); p.AddPolygon(new[] { new Point(x, y), new Point(x + w, y), new Point(x + w, y + h - c), new Point(x + w - c, y + h), new Point(x, y + h) }); return p; }
        public static void Text(Graphics g, string s, Font f, Rectangle r, Color c, TextFormatFlags a)
        { TextRenderer.DrawText(g, s, f, r, c, a | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine); }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string ids);
        /// <summary>Dark title bar. Older Windows versions ignore it.</summary>
        public static void DarkTitle(Form f)
        {
            try
            {
                int on = 1; if (DwmSetWindowAttribute(f.Handle, 20, ref on, 4) != 0) DwmSetWindowAttribute(f.Handle, 19, ref on, 4);
                int cap = T.Back.R | T.Back.G << 8 | T.Back.B << 16, txt = T.Main.R | T.Main.G << 8 | T.Main.B << 16;
                DwmSetWindowAttribute(f.Handle, 35, ref cap, 4); DwmSetWindowAttribute(f.Handle, 36, ref txt, 4); DwmSetWindowAttribute(f.Handle, 34, ref txt, 4);
            }
            catch { }
        }
        public static void DarkScroll(Control c) { try { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); } catch { } }
    }

    /// <summary>Button with a cut corner. Main buttons are filled, the others are outlined.</summary>
    class CutButton : Button
    {
        readonly bool main; bool hot, down; readonly int c;
        public CutButton(string t, bool main, float k, bool small = false)
        { Text = t.ToUpperInvariant(); this.main = main; c = (int)((small ? 5 : 9) * k); SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); Font = Look.Get(small ? 9f : 10.5f, main ? FontStyle.Bold : FontStyle.Regular); Cursor = Cursors.Hand; }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Parent == null ? Look.T.Back : Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
            Color line = !Enabled ? Look.T.Off : main ? Look.T.Fill : Look.T.Main, fill = !Enabled ? Look.T.Back : main ? (hot || down ? Look.T.FillHot : Look.T.Fill) : (down ? Look.T.MainDim : hot || Focused ? Look.T.Hover : Look.T.Deck);
            using (var p = Look.Cut(0, 0, Width - 1, Height - 1, c)) using (var b = new SolidBrush(fill)) using (var n = new Pen(line)) { g.FillPath(b, p); g.DrawPath(n, p); }
            Look.Text(g, Text, Font, ClientRectangle, !Enabled ? Look.T.Off : main ? Look.T.FillText : Look.T.Main, TextFormatFlags.HorizontalCenter);
        }
    }

    /// <summary>A number box in a thin frame. Cyan is a normal value, yellow is a changed one, grey is not available.</summary>
    class NumBox : Panel
    {
        readonly TextBox t = new TextBox(); public long Minimum, Maximum = 999999, Original = -1; public string Title; public CutButton Max; long val; bool own, active, changed;
        public event EventHandler ValueChanged; public event Action<NumBox, long> Limited;
        public NumBox(string name)
        {
            Title = name; BackColor = Look.T.Row; DoubleBuffered = true; t.BorderStyle = BorderStyle.None; t.TextAlign = HorizontalAlignment.Right; t.Font = Look.Get(11f); t.BackColor = Look.T.Row; t.AccessibleName = name; Controls.Add(t);
            t.KeyPress += (o, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && !(e.KeyChar == '-' && t.SelectionStart == 0)) e.Handled = true;
                if (e.KeyChar == (char)13) { Commit(); t.SelectAll(); e.Handled = true; }
            };
            t.TextChanged += (o, e) =>
            {
                if (own || !active) return; var s = t.Text.Trim(); bool minus = s.StartsWith("-") || s.StartsWith("\u2212"); int dot = s.IndexOf('.'); if (dot >= 0) s = s.Substring(0, dot);
                var d = new string(s.Where(c => c >= '0' && c <= '9').ToArray()); if (d == "") return; long v; if (!long.TryParse(d, out v)) v = long.MaxValue; if (minus) v = -v;
                val = Fit(v); bool high = v > val, low = v < 0; if (high) { Put(val.ToString("N0", CultureInfo.InvariantCulture)); t.SelectionStart = t.TextLength; }
                if (ValueChanged != null) ValueChanged(this, e); if ((high || low) && Limited != null) Limited(this, val);
            };
            t.Enter += (o, e) => { Invalidate(); if (IsHandleCreated) BeginInvoke((Action)t.SelectAll); }; t.Leave += (o, e) => { Commit(); Invalidate(); };
            Click += (o, e) => t.Focus(); Active = false;
        }
        /// <summary>Keeps a number inside the limits. The value the save already had is always allowed, so opening a save never changes it.</summary>
        long Fit(long v) { return v == Original && v >= 0 ? v : Math.Max(Minimum, Math.Min(Maximum, v)); }
        public Control Inner { get { return t; } }
        public bool Active { get { return active; } set { active = value; t.ReadOnly = !value; t.TabStop = value; if (Max != null) Max.Enabled = value; t.BackColor = Look.T.Row; Tint(); } }
        public bool Changed { get { return changed; } set { changed = value; Tint(); } }
        void Tint() { t.ForeColor = !active ? Look.T.Off : changed ? Look.T.Edit : Look.T.White; Invalidate(); }
        public void Retint() { BackColor = t.BackColor = Look.T.Row; Tint(); }
        public long Value { get { return val; } set { val = Fit(value); Put(val.ToString("N0", CultureInfo.InvariantCulture)); } }
        /// <summary>Goes to the highest value allowed. Never lowers a number that was already higher.</summary>
        public void ToMax() { if (active) Value = Math.Max(val, Maximum); }
        public void Blank() { Put(""); }
        void Put(string s) { own = true; t.Text = s; own = false; }
        void Commit() { if (active) Put(val.ToString("N0", CultureInfo.InvariantCulture)); }
        protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); t.SetBounds(6, Math.Max(1, (Height - t.PreferredHeight) / 2), Math.Max(1, Width - 14), t.PreferredHeight); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Look.T.Deck); using (var p = Look.Cut(0, 0, Width - 1, Height - 1, 5)) using (var b = new SolidBrush(Look.T.Row))
            using (var n = new Pen(!active ? Look.T.Idle : t.Focused ? Look.T.Main : changed ? Look.T.Edit : Look.T.MainDim)) { e.Graphics.FillPath(b, p); e.Graphics.DrawPath(n, p); }
        }
    }

    /// <summary>The main panel: tabs on top and a cyan outline that runs around the open tab.</summary>
    class Deck : Panel
    {
        public string[] Tabs; public Panel[] Pages; public int TabW, TabH, Corner; int open; readonly Font f = Look.Get(12.5f, FontStyle.Bold), mark = Look.Get(12f, FontStyle.Bold), tag = Look.Get(8.5f);
        public Deck() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Look.T.Back; }
        public int Open { get { return open; } set { open = value; for (int i = 0; i < Pages.Length; i++) Pages[i].Visible = i == open; Invalidate(); } }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Y < TabH && e.X / TabW < Tabs.Length) Open = e.X / TabW; }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); Cursor = e.Y < TabH && e.X / TabW < Tabs.Length ? Cursors.Hand : Cursors.Default; }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; int w = Width - 2, h = Height - 2, c = Corner, x0 = open * TabW + 1, x1 = x0 + TabW - 2;
            for (int i = 0; i < Tabs.Length; i++) if (i != open)
                {
                    int a = i * TabW + 3, b = a + TabW - 6;
                    var pts = new[] { new Point(a, 2), new Point(b - c, 2), new Point(b, 2 + c), new Point(b, TabH - 4), new Point(a, TabH - 4) };
                    using (var br = new SolidBrush(Look.T.TabFill)) g.FillPolygon(br, pts); using (var n = new Pen(Look.T.TabLine)) g.DrawPolygon(n, pts);
                }
            var o = new[] { new Point(1, TabH), new Point(x0, TabH), new Point(x0, 1), new Point(x1 - c, 1), new Point(x1, 1 + c), new Point(x1, TabH), new Point(w, TabH), new Point(w, h - c * 2), new Point(w - c * 2, h), new Point(1, h) };
            using (var br = new SolidBrush(Look.T.Deck)) g.FillPolygon(br, o);
            using (var glow = new Pen(Color.FromArgb(45, Look.T.Main), 5)) g.DrawPolygon(glow, o); using (var n = new Pen(Look.T.Main, 1.6f)) g.DrawPolygon(n, o);
            for (int i = 0; i < Tabs.Length; i++) Look.Text(g, Tabs[i], f, new Rectangle(i * TabW + c + 4, 2, TabW - c * 2, TabH - 4), i == open ? Look.T.Main : Look.T.TabText, TextFormatFlags.Left);
            // maker's name in the free space right of the tabs
            int bx = Tabs.Length * TabW + c, em = TabH - 8, bw = Width - bx - em - c; if (bw > 0) { Look.T.Emblem(g, new RectangleF(Width - em - 3, 1, em, em), Look.T.Main, Look.T.Hero, BackColor); Look.Text(g, Look.T.Maker, mark, new Rectangle(bx, 1, bw, TabH / 2 + 1), Look.T.Hero, TextFormatFlags.Right); Look.Text(g, Look.T.Tool + "  v" + Look.Version, tag, new Rectangle(bx, TabH / 2 - 1, bw, TabH / 2 - 3), Look.T.Grey, TextFormatFlags.Right); }
        }
    }

    class Entry { public string Dir, Name, Patch, Level, Life; public DateTime When; public double Hours; public bool Expansion; }

    /// <summary>The list of saves, with its own scrollbar so it always matches the window.</summary>
    class SaveList : Control
    {
        public readonly List<Entry> Items = new List<Entry>(); int sel = -1, top, hot = -1, dragY = -1, dragTop; readonly int rowH, pad; readonly Font big = Look.Get(12f, FontStyle.Bold), small = Look.Get(9.75f);
        public event EventHandler Picked;
        public SaveList(float k) { rowH = (int)(52 * k); pad = (int)(12 * k); SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true); TabStop = true; }
        int Max { get { return Math.Max(0, Items.Count * rowH - Height + 4); } }
        int Bar { get { return pad / 2; } }
        public int Selected { get { return sel; } set { sel = value; if (sel >= 0) { if (sel * rowH < top) top = sel * rowH; if ((sel + 1) * rowH > top + Height - 4) top = (sel + 1) * rowH - Height + 4; } Clamp(); if (Picked != null) Picked(this, EventArgs.Empty); } }
        public void Mark(int i) { sel = i; Invalidate(); }
        public void Fill(IEnumerable<Entry> l) { Items.Clear(); Items.AddRange(l); sel = -1; top = 0; Invalidate(); }
        void Clamp() { top = Math.Max(0, Math.Min(Max, top)); Invalidate(); }
        int At(int y) { int i = (y + top - 2) / rowH; return i >= 0 && i < Items.Count ? i : -1; }
        Rectangle Thumb() { int h = Math.Max(rowH / 2, Height * Height / Math.Max(1, Items.Count * rowH)); return new Rectangle(Width - Bar - 3, Max == 0 ? 0 : 3 + (Height - 6 - h) * top / Max, Bar, h); }
        protected override void OnResize(EventArgs e) { base.OnResize(e); Clamp(); }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); top -= Math.Sign(e.Delta) * rowH; Clamp(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e); Focus(); if (Max > 0 && e.X >= Width - Bar - 6) { var t = Thumb(); if (e.Y < t.Top || e.Y > t.Bottom) { top = (e.Y - t.Height / 2) * Max / Math.Max(1, Height - t.Height); Clamp(); } dragY = e.Y; dragTop = top; return; }
            int i = At(e.Y); if (i >= 0) Selected = i;
        }
        protected override void OnMouseMove(MouseEventArgs e)
        { base.OnMouseMove(e); if (dragY >= 0) { top = dragTop + (e.Y - dragY) * Max / Math.Max(1, Height - Thumb().Height); Clamp(); return; } int i = At(e.Y); if (i != hot) { hot = i; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); dragY = -1; }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hot = -1; Invalidate(); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Up || k == Keys.Down || k == Keys.Home || k == Keys.End || base.IsInputKey(k); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e); if (Items.Count == 0) return; int n = e.KeyCode == Keys.Up ? sel - 1 : e.KeyCode == Keys.Down ? sel + 1 : e.KeyCode == Keys.Home ? 0 : e.KeyCode == Keys.End ? Items.Count - 1 : sel;
            n = Math.Max(0, Math.Min(Items.Count - 1, n)); if (n != sel) Selected = n;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Look.T.Deck); int w = Width - (Max > 0 ? Bar + 8 : 2);
            for (int i = 0; i < Items.Count; i++)
            {
                int y = 2 + i * rowH - top; if (y > Height || y + rowH < 0) continue; var it = Items[i]; bool s = i == sel;
                if (s || i == hot) using (var b = new SolidBrush(s ? Look.T.Pick : Look.T.Row)) g.FillRectangle(b, 2, y, w - 2, rowH - 2);
                if (s) using (var b = new SolidBrush(Look.T.Main)) g.FillRectangle(b, 2, y, 3, rowH - 2);
                Look.Text(g, it.Name, big, new Rectangle(pad, y + 2, w - pad * 2, rowH / 2), s ? Look.T.Hero : Look.T.Main, TextFormatFlags.Left); Look.Text(g, it.Patch, small, new Rectangle(pad, y + 2, w - pad * 2, rowH / 2), Look.T.Grey, TextFormatFlags.Right);
                Look.Text(g, "LVL " + it.Level + "   " + it.When.ToString("MMM d, h:mm tt", CultureInfo.InvariantCulture), small, new Rectangle(pad, y + rowH / 2 - 2, w - pad * 2, rowH / 2 - 2), Look.T.Grey, TextFormatFlags.Left);
            }
            if (Max > 0) using (var b = new SolidBrush(dragY >= 0 ? Look.T.Main : Look.T.MainDim)) g.FillRectangle(b, Thumb());
            using (var n = new Pen(Look.T.MainDim)) g.DrawRectangle(n, 0, 0, Width - 1, Height - 1);
        }
    }

    /// <summary>Message window in the same style, because the Windows one follows the PC's light or dark setting.</summary>
    class Prompt : Form
    {
        Prompt(string msg, string yes, string no, float k, params KeyValuePair<string, Action>[] more)
        {
            Func<int, int> S = v => (int)Math.Round(v * k); Text = Look.T.Title; BackColor = Look.T.Deck; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; AutoScaleMode = AutoScaleMode.None;
            var l = new Label { Text = msg, ForeColor = Look.T.White, Font = Look.Get(11f), UseMnemonic = false }; Controls.Add(l);
            int h = TextRenderer.MeasureText(msg, l.Font, new Size(S(440), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + S(4); l.SetBounds(S(22), S(22), S(460), h); ClientSize = new Size(S(504), h + S(98)); int x = ClientSize.Width - S(22);
            foreach (var t in new[] { no, yes })
            {
                if (t == null) continue; var b = new CutButton(t, t == yes, k) { DialogResult = t == yes ? DialogResult.OK : DialogResult.Cancel }; x -= S(140); b.SetBounds(x, h + S(44), S(140), S(36)); x -= S(12); Controls.Add(b);
                if (t == yes) AcceptButton = b; if (t == no || no == null) CancelButton = b;
            }
            // these do something without closing the message
            foreach (var m in more) { var b = new CutButton(m.Key, false, k); x -= S(140); b.SetBounds(x, h + S(44), S(140), S(36)); x -= S(12); var act = m.Value; b.Click += (o, e) => act(); Controls.Add(b); }
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Look.DarkTitle(this); }
        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); using (var n = new Pen(Look.T.Main)) e.Graphics.DrawRectangle(n, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1); }
        public static void Tell(IWin32Window o, float k, string msg, string close, params KeyValuePair<string, Action>[] more) { using (var p = new Prompt(msg, close, null, k, more)) p.ShowDialog(o); }
        public static bool Ask(IWin32Window o, float k, string msg, string yes, string no) { using (var p = new Prompt(msg, yes, no, k)) return p.ShowDialog(o) == DialogResult.OK; }
    }

    /// <summary>Shown while all saves are copied. The copying runs on its own thread, so the window keeps responding.</summary>
    class CopyWindow : Form
    {
        readonly Label l = new Label(); bool done; public string Folder; public int Count; public Exception Error;
        public CopyWindow(string root, float k)
        {
            Func<int, int> S = v => (int)Math.Round(v * k); Text = "Backing up"; BackColor = Look.T.Deck; FormBorderStyle = FormBorderStyle.FixedDialog; ControlBox = ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(S(380), S(90));
            l.Text = "Copying your saves..."; l.ForeColor = Look.T.White; l.Font = Look.Get(12f); l.TextAlign = ContentAlignment.MiddleCenter; l.Dock = DockStyle.Fill; Controls.Add(l);
            Shown += (o, e) => new Thread(() =>
            {
                try { Folder = SaveStore.BackupAll(root, (i, n) => BeginInvoke((Action)(() => l.Text = "Copying save " + i + " of " + n + "...")), out Count); } catch (Exception x) { Error = x; }
                BeginInvoke((Action)(() => { done = true; Close(); }));
            }) { IsBackground = true }.Start();
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Look.DarkTitle(this); }
        protected override void OnFormClosing(FormClosingEventArgs e) { if (!done && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; base.OnFormClosing(e); }
    }

    /// <summary>
    /// Background music, looped. The track is stored inside the program. Windows can only play it from a file, so it is unpacked to the Temp folder while the program runs and deleted when it closes.
    /// </summary>
    static class Music
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] static extern int mciSendString(string command, StringBuilder answer, int size, IntPtr window);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern int GetShortPathName(string path, StringBuilder answer, int size);
        public static bool On = true; static bool open; static string file; static int volume = 30;
        /// <summary>0 to 100. Takes effect right away.</summary>
        public static int Volume { get { return volume; } set { volume = Math.Max(0, Math.Min(100, value)); try { if (open) SetVolume(); } catch { } } }
        static bool SetVolume() { return Do("setaudio tune volume to " + volume * 10); } // Windows counts to 1000
        const string TempName = "GonkProofSaveEditor-music-";
        static string Unpack()
        {
            // clear up after a crash; a copy that another window is playing can't be deleted, which is fine
            foreach (var old in Directory.GetFiles(Path.GetTempPath(), TempName + "*.mp3")) try { File.Delete(old); } catch { }
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("music.mp3"))
            {
                if (s == null) return null; var p = Path.Combine(Path.GetTempPath(), TempName + Guid.NewGuid().ToString("N").Substring(0, 8) + ".mp3"); using (var f = File.Create(p)) s.CopyTo(f); return p;
            }
        }
        static bool Do(string command) { return mciSendString(command, null, 0, IntPtr.Zero) == 0; }
        /// <summary>Starts or pauses the music to match On. A problem here is only logged, because the editor works fine without sound.</summary>
        public static void Apply()
        {
            try
            {
                if (!On) { if (open) Do("pause tune"); return; }
                if (!open)
                {
                    if (file == null) file = Unpack(); if (file == null) { Program.Log("This copy was built without music"); return; }
                    if (!Do("open \"" + file + "\" type mpegvideo alias tune"))
                    {   // very long folder names can be a problem, so try the short form
                        var s = new StringBuilder(600); if (GetShortPathName(file, s, s.Capacity) == 0 || !Do("open \"" + s + "\" type mpegvideo alias tune")) { Program.Log("Windows could not open the music"); return; }
                    }
                    // never play at full volume by accident
                    if (!SetVolume()) { Do("close tune"); Program.Log("The music volume could not be set, so the music stays off"); return; }
                    open = true;
                }
                if (!Do("play tune repeat")) Program.Log("Windows could not play the music");
            }
            catch (Exception x) { Program.Log("No music: " + x.Message); }
        }
        public static void Close() { try { if (open) Do("close tune"); } catch { } open = false; for (int i = 0; file != null && i < 5; i++) try { File.Delete(file); file = null; } catch { Thread.Sleep(80); } } // Windows can hold on to the file for a moment
    }

    /// <summary>Small speaker button that turns the music on and off.</summary>
    class SoundButton : CutButton
    {
        public SoundButton(float k) : base("", false, k, true) { AccessibleName = "Music on or off"; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); var g = e.Graphics; float s = Height * .56f, x = (Width - s * 1.15f) / 2, y = (Height - s) / 2; var c = Music.On ? Look.T.Main : Look.T.Grey;
            using (var b = new SolidBrush(c)) using (var n = new Pen(c, Math.Max(1.4f, s * .1f)))
            {
                g.FillPolygon(b, new[] { new PointF(x, y + s * .32f), new PointF(x + s * .22f, y + s * .32f), new PointF(x + s * .52f, y + s * .04f), new PointF(x + s * .52f, y + s * .96f), new PointF(x + s * .22f, y + s * .68f), new PointF(x, y + s * .68f) });
                if (Music.On) { g.DrawArc(n, x + s * .38f, y + s * .28f, s * .44f, s * .44f, -55, 110); g.DrawArc(n, x + s * .3f, y + s * .1f, s * .8f, s * .8f, -50, 100); }
                else { g.DrawLine(n, x + s * .7f, y + s * .32f, x + s * 1.08f, y + s * .68f); g.DrawLine(n, x + s * 1.08f, y + s * .32f, x + s * .7f, y + s * .68f); }
            }
        }
    }

    /// <summary>Music volume, 0 to 100%. Drag, click, scroll, or use the arrow keys.</summary>
    class VolumeSlider : Control
    {
        readonly float k; readonly Font f = Look.Get(9f); bool drag, hot; public event Action Moved, Settled;
        public VolumeSlider(float k) { this.k = k; SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true); TabStop = true; Cursor = Cursors.Hand; AccessibleName = "Music volume"; AccessibleRole = AccessibleRole.Slider; }
        float Left0 { get { return 42 * k; } } float Long { get { return Width - Left0 - 8 * k; } }
        void Set(int v) { v = Math.Max(0, Math.Min(100, v)); if (v == Music.Volume) return; Music.Volume = v; Invalidate(); if (Moved != null) Moved(); }
        void Done() { if (Settled != null) Settled(); }
        void At(int x) { Set((int)Math.Round((x - Left0) / Long * 100)); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button != MouseButtons.Left) return; Focus(); drag = true; At(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (drag) At(e.X); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (drag) { drag = false; Done(); } }
        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Set(Music.Volume + Math.Sign(e.Delta) * 5); Done(); }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override bool IsInputKey(Keys q) { return q == Keys.Left || q == Keys.Right || q == Keys.Up || q == Keys.Down || base.IsInputKey(q); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e); int d = e.KeyCode == Keys.Left || e.KeyCode == Keys.Down ? -5 : e.KeyCode == Keys.Right || e.KeyCode == Keys.Up ? 5 : 0; if (d != 0) { Set(Music.Volume + d); Done(); e.Handled = true; }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; g.Clear(Look.T.Back); bool on = Music.On; float y = Height / 2f, x = Left0 + Long * Music.Volume / 100f, h = 4 * k; var c = on ? Look.T.Main : Look.T.Grey;
            Look.Text(g, Music.Volume + "%", f, new Rectangle(0, 0, (int)(36 * k), Height), on ? Look.T.White : Look.T.Grey, TextFormatFlags.Right);
            using (var b = new SolidBrush(Look.T.Idle)) g.FillRectangle(b, Left0, y - h / 2, Long, h); using (var b = new SolidBrush(c)) { g.FillRectangle(b, Left0, y - h / 2, x - Left0, h); g.FillRectangle(b, x - 3 * k, y - 7 * k, 6 * k, 14 * k); }
            if (hot || Focused) using (var n = new Pen(Look.T.White)) g.DrawRectangle(n, x - 3 * k, y - 7 * k, 6 * k, 14 * k);
        }
    }

    /// <summary>
    /// The opening: a splash screen that waits for any key or click, then three seconds of "breaching", then it calls done.
    /// All of the artwork is drawn here in code and is original. The breach moves slices around instead of flashing the whole screen, which is easier on the eyes.
    /// </summary>
    class IntroScreen : Control
    {
        const double BreachSeconds = 3; static readonly Color Teal = Color.FromArgb(92, 232, 222), Red = Color.FromArgb(255, 74, 92);
        readonly float k; readonly Action done; readonly System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer { Interval = 33 }; readonly Stopwatch clock = Stopwatch.StartNew(); Bitmap back, snap; double breach = -1; bool over;
        readonly Font big = Look.Get(17f, FontStyle.Bold), mid = Look.Get(12f), small = Look.Get(9f); readonly float[][] dust;
        int S(float v) { return (int)Math.Round(v * k); }
        public IntroScreen(float k, Action done)
        {
            this.k = k; this.done = done; Cursor = Cursors.Hand; AccessibleName = "Press any key to continue"; SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
            var r = new Random(7); dust = Enumerable.Range(0, 60).Select(i => new[] { (float)r.NextDouble(), (float)r.NextDouble(), .2f + (float)r.NextDouble(), (float)r.NextDouble() }).ToArray();
            tick.Tick += (o, e) => { if (over) return; if (breach >= 0 && clock.Elapsed.TotalSeconds - breach >= BreachSeconds) { over = true; tick.Stop(); this.done(); } else Invalidate(); }; tick.Start();
        }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); Go(); }
        /// <summary>Any key or click ends the splash. During the breach it does nothing.</summary>
        public void Go()
        {
            if (breach >= 0 || Width < 1 || Height < 1) return; var b = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb); using (var g = Graphics.FromImage(b)) Splash(g, clock.Elapsed.TotalSeconds, false); snap = b; breach = clock.Elapsed.TotalSeconds; Cursor = Cursors.Default; Invalidate();
        }
        protected override void Dispose(bool all) { if (all) { tick.Dispose(); if (back != null) back.Dispose(); if (snap != null) snap.Dispose(); big.Dispose(); mid.Dispose(); small.Dispose(); } base.Dispose(all); }
        protected override void OnPaint(PaintEventArgs e) { if (Width < 1 || Height < 1) return; if (breach < 0) Splash(e.Graphics, clock.Elapsed.TotalSeconds, true); else Breach(e.Graphics, clock.Elapsed.TotalSeconds - breach); }

        /// <summary>The parts that don't move are drawn once: sky, city, title and scan lines.</summary>
        Bitmap Still()
        {
            if (back != null && back.Width == Width && back.Height == Height) return back; if (back != null) back.Dispose();
            int w = Width, h = Height, sea = (int)(h * .62f); var r = new Random(2077); back = new Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(back))
            {
                g.Clear(Color.Black); using (var b = new LinearGradientBrush(new Rectangle(0, 0, w, sea + 1), Color.FromArgb(6, 8, 14), Color.FromArgb(22, 52, 62), 90f)) g.FillRectangle(b, 0, 0, w, sea);
                // two rows of towers, the far one paler, with lit windows on the near one
                for (int row = 0; row < 2; row++)
                    for (int x = -S(10); x < w; )
                    {
                        int tw = S(26 + r.Next(54)), th = (int)(h * (row == 0 ? .12 + r.NextDouble() * .24 : .05 + r.NextDouble() * .17)), top = sea - th; using (var b = new SolidBrush(row == 0 ? Color.FromArgb(17, 38, 47) : Color.FromArgb(8, 14, 20))) { g.FillRectangle(b, x, top, tw, th); if (r.Next(3) == 0) g.FillRectangle(b, x + tw / 2, top - S(18), S(2), S(18)); }
                        if (row == 1) for (int wy = top + S(6); wy < sea - S(6); wy += S(7)) for (int wx = x + S(5); wx < x + tw - S(6); wx += S(7)) if (r.Next(5) == 0) using (var b = new SolidBrush(Color.FromArgb(150, r.Next(4) == 0 ? Red : Teal))) g.FillRectangle(b, wx, wy, S(3), S(2));
                        x += tw + (row == 0 ? S(4) : S(r.Next(14)));
                    }
                using (var b = new LinearGradientBrush(new Rectangle(0, sea - 1, w, h - sea + 2), Color.FromArgb(16, 30, 38), Color.FromArgb(4, 5, 8), 90f)) g.FillRectangle(b, 0, sea, w, h - sea);
                for (int i = 7; i >= 0; i--) using (var b = new SolidBrush(Color.FromArgb(i == 0 ? 255 : 20, Red))) g.FillRectangle(b, 0, sea - S(i * 1.6f), w, Math.Max(2, S(2 + i * 3.2f)));
                Title(g, w, h); using (var n = new Pen(Color.FromArgb(46, 0, 0, 0))) for (int y = 0; y < h; y += 3) g.DrawLine(n, 0, y, w, y);
            }
            return back;
        }
        void Title(Graphics g, int w, int h)
        {
            using (var p = new GraphicsPath()) using (var m = new Matrix())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; p.AddString("SAVE EDITOR", big.FontFamily, (int)FontStyle.Bold, 100, PointF.Empty, StringFormat.GenericTypographic); var b = p.GetBounds(); float z = Math.Min(w * .66f / b.Width, h * .17f / b.Height);
                m.Translate(w / 2f, h * .3f); m.Scale(z, z); m.Shear(-.14f, 0); m.Translate(-b.X - b.Width / 2, -b.Y - b.Height / 2); p.Transform(m); b = p.GetBounds();
                Action<float, float, Color> put = (dx, dy, c) => { using (var q = (GraphicsPath)p.Clone()) using (var t = new Matrix()) using (var f = new SolidBrush(c)) { t.Translate(dx, dy); q.Transform(t); g.FillPath(f, q); } };
                put(-S(5), S(2), Color.FromArgb(200, Red)); put(S(5), -S(2), Color.FromArgb(200, Teal)); put(0, 0, Color.FromArgb(240, 246, 246));
                // the name, smaller, centered above
                using (var q = new GraphicsPath()) using (var t = new Matrix())
                {
                    q.AddString("GonkProof", big.FontFamily, (int)FontStyle.Bold, 100, PointF.Empty, StringFormat.GenericTypographic); var c = q.GetBounds(); float s = b.Height * .5f / c.Height;
                    t.Translate(w / 2f, b.Y - b.Height * .52f); t.Scale(s, s); t.Shear(-.14f, 0); t.Translate(-c.X - c.Width / 2, -c.Y - c.Height / 2); q.Transform(t);
                    using (var f = new SolidBrush(Red)) g.FillPath(f, q);
                }
                // two thin cuts, with the band between them pushed sideways
                var old = g.Clip; g.SetClip(new RectangleF(0, b.Y + b.Height * .56f, w, b.Height * .13f)); using (var f = new SolidBrush(Color.FromArgb(12, 24, 31))) g.FillRectangle(f, b.X - S(12), b.Y, b.Width + S(24), b.Height); put(S(13), 0, Teal); g.Clip = old;
                g.SmoothingMode = SmoothingMode.Default; Look.Text(g, "UNOFFICIAL TOOL FOR CYBERPUNK 2077", mid, new Rectangle(0, (int)b.Bottom + S(16), w, S(26)), Teal, TextFormatFlags.HorizontalCenter); Look.Text(g, "VERSION " + Look.Version + "   //   BY BASPCS", small, new Rectangle(0, (int)b.Bottom + S(42), w, S(20)), Color.FromArgb(150, 176, 180), TextFormatFlags.HorizontalCenter);
            }
        }
        void Splash(Graphics g, double t, bool prompt)
        {
            int w = Width, h = Height, sea = (int)(h * .62f); g.DrawImage(Still(), new Rectangle(0, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel); g.SmoothingMode = SmoothingMode.AntiAlias; g.SetClip(new Rectangle(0, sea + S(6), w, h - sea));
            using (var n = new Pen(Color.FromArgb(80, Teal))) for (int i = -14; i <= 14; i++) g.DrawLine(n, w / 2f + i * w * .035f, sea, w / 2f + i * w * .19f, h);
            for (int i = 0; i < 12; i++) { double d = (i + t * .5 % 1) / 12; using (var n = new Pen(Color.FromArgb((int)(20 + 110 * d), Teal))) { float y = sea + (float)((h - sea) * d * d); g.DrawLine(n, 0, y, w, y); } }
            g.ResetClip(); g.SmoothingMode = SmoothingMode.Default;
            foreach (var d in dust) { double y = (d[1] - t * .025 * d[2]) % 1; if (y < 0) y += 1; using (var b = new SolidBrush(Color.FromArgb((int)(40 + 70 * (.5 + .5 * Math.Sin(t * 1.5 + d[3] * 6))), d[3] < .2f ? Red : Teal))) g.FillRectangle(b, d[0] * w, (float)y * h, S(1 + d[2] * 1.4f), S(1 + d[2] * 1.4f)); }
            if (!prompt) return;
            // "PRESS [space key] TO CONTINUE", measured so the key fits between the words
            const string a = "PRESS", z = "TO CONTINUE"; var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix; int aw = TextRenderer.MeasureText(g, a, big, Size.Empty, flags).Width, zw = TextRenderer.MeasureText(g, z, big, Size.Empty, flags).Width, key = S(46), gap = S(11), total = aw + zw + key + gap * 2, bx = (w - total) / 2, by = (int)(h * .8f), bh = S(50); int glow = (int)(222 + 33 * Math.Sin(t * 3));
            var c = Color.FromArgb(255, Red.R * glow / 255, Red.G * glow / 255, Red.B * glow / 255); using (var f = new SolidBrush(Color.FromArgb(205, 8, 8, 12))) g.FillRectangle(f, bx - S(18), by, total + S(36), bh); using (var n = new Pen(c, Math.Max(1, S(1.6f)))) g.DrawRectangle(n, bx - S(18), by, total + S(36), bh);
            var mode = flags | TextFormatFlags.VerticalCenter; TextRenderer.DrawText(g, a, big, new Rectangle(bx, by, aw + S(4), bh), c, mode); TextRenderer.DrawText(g, z, big, new Rectangle(bx + aw + key + gap * 2, by, zw + S(4), bh), c, mode);
            g.SmoothingMode = SmoothingMode.AntiAlias; int kx = bx + aw + gap, ky = by + S(11); using (var p = Look.Cut(kx, ky, key, bh - S(22), S(5))) using (var n = new Pen(Teal, Math.Max(1.4f, 1.8f * k))) { g.DrawPath(n, p); g.DrawLines(n, new[] { new Point(kx + S(12), ky + S(12)), new Point(kx + S(12), ky + S(18)), new Point(kx + key - S(12), ky + S(18)), new Point(kx + key - S(12), ky + S(12)) }); }
            g.SmoothingMode = SmoothingMode.Default; Look.Text(g, "Any key or a click works too", small, new Rectangle(0, by + bh + S(8), w, S(20)), Color.FromArgb(140, 160, 164), TextFormatFlags.HorizontalCenter);
        }
        void Breach(Graphics g, double t)
        {
            int w = Width, h = Height; var all = new Rectangle(0, 0, w, h); int step = (int)(t * 11); var r = new Random(step * 7919 + 13); double done = Math.Min(1, t / BreachSeconds), force = .35 + .65 * Math.Abs(Math.Sin(t * 2.3)); g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(snap, all, 0, 0, snap.Width, snap.Height, GraphicsUnit.Pixel); using (var b = new SolidBrush(Color.FromArgb((int)(110 + 120 * done), 5, 7, 12))) g.FillRectangle(b, all);
            // strips of the picture slide out of place, some with a colored edge
            for (int i = 0; i < 16; i++)
            {
                int y = r.Next(h), sh = S(3 + r.Next(26)), dx = (int)((r.NextDouble() - .5) * w * .3 * force); sh = Math.Min(sh, h - y); if (sh < 1) continue; g.DrawImage(snap, new Rectangle(dx, y, w, sh), 0, y * snap.Height / h, snap.Width, Math.Max(1, sh * snap.Height / h), GraphicsUnit.Pixel);
                if (i % 3 == 0) using (var b = new SolidBrush(Color.FromArgb(70, i % 2 == 0 ? Teal : Red))) g.FillRectangle(b, dx, y, w, sh);
            }
            for (int i = 0; i < 12; i++) using (var b = new SolidBrush(Color.FromArgb(60 + r.Next(110), r.Next(2) == 0 ? Teal : Red))) g.FillRectangle(b, r.Next(w), r.Next(h), S(8 + r.Next(90)), S(2 + r.Next(9)));
            // columns of made-up code on both sides
            for (int side = 0; side < 2; side++) for (int y = 0; y < h / S(18); y++) { var s = r.Next(256).ToString("X2") + " " + r.Next(256).ToString("X2") + " " + r.Next(256).ToString("X2"); Look.Text(g, s, small, new Rectangle(side == 0 ? S(20) : w - S(110), y * S(18), S(90), S(18)), r.Next(6) == 0 ? Red : Color.FromArgb(52, 124, 124), side == 0 ? TextFormatFlags.Left : TextFormatFlags.Right); }
            int bw = S(330), bh = S(64), bx = (w - bw) / 2 + (step % 5 == 0 ? r.Next(-S(7), S(7)) : 0), by = (h - bh) / 2; using (var b = new SolidBrush(Color.FromArgb(232, 6, 8, 12))) g.FillRectangle(b, bx, by, bw, bh); using (var n = new Pen(Red, Math.Max(1, S(1.6f)))) g.DrawRectangle(n, bx, by, bw, bh);
            var word = new Rectangle(bx + S(84), by, bw - S(84), bh); var line = "BREACHING" + new string('.', 1 + (int)(t * 4) % 3); if (step % 4 == 0) Look.Text(g, line, big, new Rectangle(word.X - S(3), word.Y, word.Width, word.Height), Color.FromArgb(170, 50, 64), TextFormatFlags.Left); Look.Text(g, line, big, word, Teal, TextFormatFlags.Left);
            using (var b = new SolidBrush(Color.FromArgb(40, 46, 52))) g.FillRectangle(b, bx, by + bh + S(12), bw, S(5)); using (var b = new SolidBrush(Red)) g.FillRectangle(b, bx, by + bh + S(12), (int)(bw * done), S(5));
            using (var n = new Pen(Color.FromArgb(60, 0, 0, 0))) for (int y = 0; y < h; y += 3) g.DrawLine(n, 0, y, w, y);
            if (t > BreachSeconds - .35) using (var b = new SolidBrush(Color.FromArgb((int)Math.Min(255, 255 * (t - BreachSeconds + .35) / .35), 0, 0, 0))) g.FillRectangle(b, all);
        }
    }

    /// <summary>Theme choice on the start screen, painted in that theme's own colors.</summary>
    class ThemeCard : Control
    {
        readonly Theme t; readonly float k; bool hot; readonly Font a = Look.Get(17f, FontStyle.Bold), b = Look.Get(10f);
        public ThemeCard(Theme t, float k) { this.t = t; this.k = k; SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable | ControlStyles.StandardClick, true); TabStop = true; Cursor = Cursors.Hand; AccessibleName = t.Maker + " theme"; AccessibleRole = AccessibleRole.PushButton; }
        protected override void OnMouseEnter(EventArgs e) { hot = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hot = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override bool IsInputKey(Keys q) { return q == Keys.Enter || base.IsInputKey(q); }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) OnClick(EventArgs.Empty); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics; bool on = hot || Focused; int h = Height; g.Clear(Parent == null ? Color.Black : Parent.BackColor); g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Look.Cut(1, 1, Width - 3, h - 3, (int)(16 * k))) using (var f = new SolidBrush(on ? t.Hover : t.Deck)) using (var n = new Pen(on ? t.Main : t.MainDim, on ? 2.4f : 1.4f)) { g.FillPath(f, p); g.DrawPath(n, p); }
            t.Emblem(g, new RectangleF(0, h * .12f, Width, h * .46f), t.Main, t.Hero, on ? t.Hover : t.Deck);
            Look.Text(g, t.Maker, a, new Rectangle(4, (int)(h * .63f), Width - 8, (int)(h * .17f)), t.Hero, TextFormatFlags.HorizontalCenter); Look.Text(g, t.Tool, b, new Rectangle(4, (int)(h * .8f), Width - 8, (int)(h * .12f)), t.Main, TextFormatFlags.HorizontalCenter);
        }
    }

    /// <summary>Theme choice from the main window. Starts on the theme in use; Esc keeps it.</summary>
    class ThemePicker : Form
    {
        Theme chosen;
        ThemePicker(float k, ToolTip tip)
        {
            Func<int, int> S = v => (int)Math.Round(v * k); Text = "Choose a theme"; BackColor = Color.Black; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; AutoScaleMode = AutoScaleMode.None; KeyPreview = true; ClientSize = new Size(S(976), S(208));
            for (int i = 0; i < Theme.All.Length; i++) { var t = Theme.All[i]; var c = new ThemeCard(t, k); c.SetBounds(S(14) + i * S(191), S(16), S(184), S(176)); tip.SetToolTip(c, "Switch to the " + t.Maker + " theme"); c.Click += (o, e) => { chosen = t; DialogResult = DialogResult.OK; }; Controls.Add(c); if (t == Look.T) ActiveControl = c; }
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Look.DarkTitle(this); }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; }
        public static Theme Ask(IWin32Window o, float k, ToolTip tip) { using (var p = new ThemePicker(k, tip)) return p.ShowDialog(o) == DialogResult.OK ? p.chosen : null; }
    }

    /// <summary>Config: where the saves are and where backups go. Nothing is kept until Save is clicked and both folders pass the checks.</summary>
    class ConfigWindow : Form
    {
        readonly TextBox a = new TextBox(), b = new TextBox(); readonly Label bad = new Label(); public string Saves, Backups;
        public ConfigWindow(float k, string saves, ToolTip tip)
        {
            Func<int, int> S = v => (int)Math.Round(v * k); Text = "Config"; BackColor = Look.T.Deck; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = MinimizeBox = ShowInTaskbar = false; StartPosition = FormStartPosition.CenterParent; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(S(780), S(344));
            Action<string, float, Color, int, int> line = (s, z, c, y, h) => { var l = new Label { Text = s, Font = Look.Get(z), ForeColor = c, UseMnemonic = false }; l.SetBounds(S(20), S(y), S(740), S(h)); Controls.Add(l); };
            Action<TextBox, string, string, string, string, int> row = (box, value, usual, name, ask, y) =>
            {
                box.Text = value; box.AccessibleName = name; box.BorderStyle = BorderStyle.FixedSingle; box.BackColor = Look.T.Row; box.ForeColor = Look.T.White; box.Font = Look.Get(11f); box.SetBounds(S(22), S(y), S(530), S(28)); Controls.Add(box);
                var pick = new CutButton("Browse", false, k); pick.SetBounds(S(562), S(y) - S(2), S(94), S(30)); tip.SetToolTip(pick, "Choose a folder"); Controls.Add(pick);
                pick.Click += (o, e) => { var now = Clean(box.Text); using (var d = new FolderBrowserDialog { Description = ask, SelectedPath = Directory.Exists(now) ? now : "" }) if (d.ShowDialog(this) == DialogResult.OK) { box.Text = d.SelectedPath; bad.Text = ""; } };
                var back = new CutButton("Default", false, k); back.SetBounds(S(664), S(y) - S(2), S(94), S(30)); tip.SetToolTip(back, "Go back to the usual folder"); back.Click += (o, e) => { box.Text = usual; bad.Text = ""; }; Controls.Add(back);
            };
            line("SAVE FOLDER", 12f, Look.T.Main, 18, 24); line("Where the game keeps your saves. Change this only if yours are somewhere else.", 10f, Look.T.Grey, 42, 22);
            row(a, SaveStore.Same(saves, SaveStore.DefaultFolder) ? SaveStore.ShownFolder : saves, SaveStore.ShownFolder, "Save folder", "Pick the folder that contains your ManualSave and AutoSave folders", 68);
            line("BACKUP FOLDER", 12f, Look.T.Main, 124, 24); line("Where new backups go. Backups you already have stay where they are.", 10f, Look.T.Grey, 148, 22);
            row(b, SaveStore.BackupFolder, SaveStore.DefaultBackups, "Backup folder", "Pick a folder for your backups", 174);
            bad.Font = Look.Get(10.5f); bad.ForeColor = Look.T.Warn; bad.UseMnemonic = false; bad.SetBounds(S(20), S(222), S(740), S(44)); Controls.Add(bad);
            var no = new CutButton("Cancel", false, k) { DialogResult = DialogResult.Cancel }; no.SetBounds(S(618), S(284), S(140), S(38)); var ok = new CutButton("Save", true, k); ok.SetBounds(S(466), S(284), S(140), S(38)); ok.Click += (o, e) => Accept(); Controls.Add(ok); Controls.Add(no); AcceptButton = ok; CancelButton = no; ActiveControl = no;
        }
        /// <summary>Understands pasted paths with quotes or with names like %USERPROFILE%.</summary>
        static string Clean(string s) { return Environment.ExpandEnvironmentVariables(s.Trim().Trim('"').Trim()); }
        void Accept()
        {
            bad.Text = "";
            try
            {
                // the default is compared as text first, so it works even where Windows has no USERPROFILE
                string s = a.Text.Trim() == SaveStore.ShownFolder ? SaveStore.DefaultFolder : Clean(a.Text), d = Clean(b.Text);
                if (s == "" || !Path.IsPathRooted(s) || !Directory.Exists(s) && !SaveStore.Same(s, SaveStore.DefaultFolder)) { bad.Text = "That save folder doesn't exist."; return; }
                if (File.Exists(Path.Combine(s, "sav.dat"))) { bad.Text = "That is a single save. Choose the folder that holds all of your saves, one level up."; return; }
                if (d == "" || !Path.IsPathRooted(d)) { bad.Text = "Choose a backup folder, starting with the drive letter."; return; }
                if (SaveStore.Inside(d, s)) { bad.Text = "Choose a backup folder that isn't inside your save folder, so the game doesn't see the backups."; return; }
                if (!SaveStore.Same(d, SaveStore.DefaultBackups)) { Directory.CreateDirectory(d); var test = Path.Combine(d, "write-test-" + Guid.NewGuid().ToString("N") + ".tmp"); File.WriteAllText(test, ""); File.Delete(test); }
                Saves = s; Backups = d; DialogResult = DialogResult.OK;
            }
            catch (Exception x) { bad.Text = "That folder can't be used. " + x.Message; }
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Look.DarkTitle(this); }
        protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); using (var n = new Pen(Look.T.Main)) e.Graphics.DrawRectangle(n, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1); }
    }

    /// <summary>First screen: the warning, where the saves are, and the theme choice. Nothing else shows until a theme is picked.</summary>
    class StartScreen : Panel
    {
        readonly Panel mid = new Panel();
        public StartScreen(float k, string folder, ToolTip tip, Action<string> open, Action<Theme> pick)
        {
            Func<int, int> S = v => (int)Math.Round(v * k); Color white = Color.FromArgb(232, 232, 232), grey = Color.FromArgb(160, 160, 160), amber = Color.FromArgb(255, 190, 70); BackColor = Color.Black; mid.BackColor = Color.Black; mid.Size = new Size(S(960), S(508)); Controls.Add(mid);
            Action<string, float, FontStyle, Color, int, int> line = (s, z, st, c, y, h) => { var l = new Label { Text = s, Font = Look.Get(z, st), ForeColor = c, BackColor = Color.Black, UseMnemonic = false, TextAlign = ContentAlignment.TopCenter }; l.SetBounds(0, S(y), S(960), S(h)); mid.Controls.Add(l); };
            line("EXPERIMENTAL SOFTWARE", 21f, FontStyle.Bold, amber, 0, 42);
            line("This is an unofficial tool and it may not work with your game, mods or saves.\nIt could damage a save or cause problems that only show up later. Use it at your own risk.", 11f, FontStyle.Regular, white, 48, 48);
            line("BACK UP YOUR SAVES YOURSELF BEFORE YOU START", 12.5f, FontStyle.Bold, white, 112, 26);
            line("Open the save folder and copy everything in it to a place you choose, such as another drive:", 11f, FontStyle.Regular, white, 140, 24);
            var path = new TextBox { Text = SaveStore.Same(folder, SaveStore.DefaultFolder) ? SaveStore.ShownFolder : folder, ReadOnly = true, BorderStyle = BorderStyle.None, TextAlign = HorizontalAlignment.Center, BackColor = Color.FromArgb(24, 24, 24), ForeColor = amber, Font = Look.Get(11f), TabStop = false }; path.SetBounds(S(200), S(170), S(560), S(24)); mid.Controls.Add(path);
            var go = new CutButton("Open this folder", false, k); go.SetBounds(S(389), S(204), S(182), S(34)); go.Click += (o, e) => open(folder); tip.SetToolTip(go, "Open your save folder so you can copy your saves"); mid.Controls.Add(go);
            line("CHOOSE A THEME TO CONTINUE", 12.5f, FontStyle.Bold, white, 266, 26); line("You can change it later with the Theme button.", 10f, FontStyle.Regular, grey, 291, 22);
            for (int i = 0; i < Theme.All.Length; i++) { var t = Theme.All[i]; var c = new ThemeCard(t, k); c.SetBounds(S(6) + i * S(191), S(324), S(184), S(176)); c.Click += (o, e) => pick(t); tip.SetToolTip(c, "Start with the " + t.Maker + " theme"); mid.Controls.Add(c); }
            Resize += (o, e) => mid.Location = new Point((Width - mid.Width) / 2, Math.Max(S(8), (Height - mid.Height) / 2));
        }
    }

    class MainForm : Form
    {
        readonly SaveList list; readonly Label title = new Label(), sub = new Label(), note = new Label(), status = new Label(), folderLabel = new Label(); readonly PictureBox shot = new PictureBox();
        readonly CutButton bNew, bOver, bReset, bFolder, bRefresh, bBack, bTheme, bAll, bSaves; readonly CutButton[] bMax = new CutButton[2]; SoundButton bSound; VolumeSlider volume; IntroScreen intro; StartScreen start; readonly Deck deck = new Deck(); readonly ToolTip tip = new ToolTip();
        readonly Dictionary<string, NumBox> box = new Dictionary<string, NumBox>(); readonly Font tipFont = Look.Get(10f); readonly Dictionary<string, string> about = new Dictionary<string, string>(); const int MostXp = 9999; string hint;
        /// <summary>Descriptions can have more than one line, so they are measured and drawn the same way, and never forced onto one line or shortened.</summary>
        const TextFormatFlags TipText = TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.Top;
        string folder; Entry cur; byte[] file; SaveFile save; bool loading; int shown = -1; readonly float K;
        int S(int v) { return (int)Math.Round(v * K); }

        public MainForm(string from)
        {
            using (var g = CreateGraphics()) K = g.DpiX / 96f;
            Text = "GonkProof Save Editor"; BackColor = Look.T.Back; ForeColor = Look.T.White; Font = Look.Get(11f); AutoScaleMode = AutoScaleMode.None; DoubleBuffered = true;
            list = new SaveList(K); bNew = new CutButton("Save as a new slot", true, K); bOver = new CutButton("Overwrite this save", false, K); bReset = new CutButton("Undo changes", false, K); bFolder = new CutButton("Config", false, K); bSaves = new CutButton("Saves", false, K); bRefresh = new CutButton("Refresh", false, K); bBack = new CutButton("Backups", false, K); bTheme = new CutButton("Theme", false, K); bAll = new CutButton("Full backup", false, K);
            ClientSize = new Size(S(1100), S(734)); MinimumSize = new Size(S(1070), S(600)); StartPosition = FormStartPosition.CenterScreen;
            var area = Screen.PrimaryScreen.WorkingArea; if (Height > area.Height) Height = area.Height; if (Width > area.Width) Width = area.Width;
            tip.OwnerDraw = true; tip.Popup += (o, e) => { var z = TextRenderer.MeasureText((e.AssociatedControl == this || e.AssociatedControl == deck ? hint : tip.GetToolTip(e.AssociatedControl)) ?? "", tipFont, new Size(S(600), 0), TipText); e.ToolTipSize = new Size(z.Width + S(18), z.Height + S(12)); };
            tip.Draw += (o, e) => { e.Graphics.Clear(Look.T.Row); using (var n = new Pen(Look.T.MainDim)) e.Graphics.DrawRectangle(n, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1); TextRenderer.DrawText(e.Graphics, e.ToolTipText, tipFont, new Rectangle(S(8), S(6), e.Bounds.Width - S(9), e.Bounds.Height - S(7)), Look.T.White, TipText); };
            SaveStore.LoadFolders(); folder = from ?? SaveStore.SavesFolder; BuildLeft(); BuildRight();
            FormClosing += (o, e) => { if (!Discard()) e.Cancel = true; }; FormClosed += (o, e) => Music.Close(); ShowIntro(); Shown += (o, e) => BeginInvoke((Action)Music.Apply);
        }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Look.DarkTitle(this); }
        void ShowIntro()
        {
            foreach (Control c in Controls) c.Visible = false; intro = new IntroScreen(K, EndIntro) { Dock = DockStyle.Fill }; Controls.Add(intro); ActiveControl = intro;
        }
        void EndIntro() { var old = intro; intro = null; ShowStart(); Controls.Remove(old); old.Dispose(); ActiveControl = null; }
        /// <summary>On the splash screen every ordinary key counts, including Tab and Enter. Alt, volume and Print Screen keep their usual jobs.</summary>
        protected override bool ProcessCmdKey(ref Message m, Keys keys)
        {
            if (intro == null) return base.ProcessCmdKey(ref m, keys); var c = keys & Keys.KeyCode;
            if ((keys & Keys.Alt) != 0 || c == Keys.ShiftKey || c == Keys.ControlKey || c == Keys.Menu || c == Keys.LWin || c == Keys.RWin || c == Keys.PrintScreen || c == Keys.CapsLock || c == Keys.NumLock || c >= Keys.VolumeMute && c <= Keys.LaunchApplication2) return base.ProcessCmdKey(ref m, keys);
            intro.Go(); return true;
        }
        void ShowStart()
        {
            foreach (Control c in Controls) c.Visible = false;
            start = new StartScreen(K, SaveStore.SavesFolder, tip, OpenFolder, t => { Use(t); foreach (Control c in Controls) c.Visible = c != start; var old = start; start = null; old.Visible = false; BeginInvoke((Action)(() => { Controls.Remove(old); old.Dispose(); })); Reload(null); list.Focus(); }) { Dock = DockStyle.Fill }; Controls.Add(start);
        }
        void BackupAll(string root)
        {
            if (Process.GetProcessesByName("Cyberpunk2077").Length > 0) { Prompt.Ask(this, K, "Close Cyberpunk 2077 first, so no save is copied while the game is writing it.", "OK", null); return; }
            using (var w = new CopyWindow(root, K))
            {
                w.ShowDialog(this);
                if (w.Error != null) { Program.Log("Backup of all saves failed: " + w.Error); Prompt.Ask(this, K, "The backup wasn't made. Your saves were not changed.\n\n" + w.Error.Message, "OK", null); return; }
                Program.Log("Backed up all saves: " + w.Count);
                Prompt.Tell(this, K, (w.Count == 1 ? "Your save was" : "All " + w.Count + " saves were") + " copied and checked. The copy is here:\n" + w.Folder + "\n\nPlease still make your own backup. Open the save folder and copy your saves somewhere else, such as another drive.", "Close", new KeyValuePair<string, Action>("Open backups", OpenBackups), new KeyValuePair<string, Action>("Open saves", () => OpenFolder(root)));
            }
        }
        void OpenBackups()
        {
            try { Directory.CreateDirectory(SaveStore.BackupFolder); } catch (Exception x) { Prompt.Ask(this, K, "The backup folder can't be opened. You can choose another one with the Config button.\n\n" + x.Message, "OK", null); return; }
            Process.Start(SaveStore.BackupFolder);
        }
        void OpenFolder(string f)
        {
            if (Directory.Exists(f)) Process.Start(f); else Prompt.Ask(this, K, "That folder isn't on this PC. Your saves may be somewhere else, or the game hasn't made any yet.", "OK", null);
        }
        /// <summary>Switches the title and every color. Edits that aren't saved yet stay as they are.</summary>
        void Use(Theme t)
        {
            var a = Look.T.Shared; var b = t.Shared; Look.T = t; Text = t.Title; Swap(this, a, b); foreach (var n in box.Values) n.Retint(); Look.DarkTitle(this); Program.Log("Theme: " + t.Maker); Invalidate(true);
        }
        static void Swap(Control c, Color[] a, Color[] b)
        {
            if (c is StartScreen) return; int f = Array.IndexOf(a, c.ForeColor), k = Array.IndexOf(a, c.BackColor); if (f >= 0) c.ForeColor = b[f]; if (k >= 0) c.BackColor = b[k];
            foreach (Control x in c.Controls) Swap(x, a, b);
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Look.T.Back); using (var n = new Pen(Look.T.Scan)) for (int y = 0; y < ClientSize.Height; y += 4) e.Graphics.DrawLine(n, 0, y, ClientSize.Width, y);
        }
        Label Small(string t, int x, int y) { return new Label { Text = t, ForeColor = Look.T.Grey, Font = Look.Get(9.75f), Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent }; }

        void BuildLeft()
        {
            int H = ClientSize.Height; Controls.Add(Small("SAVE FILES", S(16), S(24)));
            list.SetBounds(S(16), S(48), S(290), H - S(48) - S(140)); list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left; list.Picked += (o, e) => Pick();
            int i = 0; foreach (var b in new[] { bRefresh, bFolder, bSaves }) { b.SetBounds(S(16) + i++ * S(99), H - S(128), S(92), S(34)); b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(b); }
            bRefresh.Click += (o, e) => { if (Discard()) Reload(cur == null ? null : cur.Name); }; bFolder.Click += (o, e) => Configure();
            bBack.Click += (o, e) => OpenBackups();
            i = 0; foreach (var b in new[] { bAll, bBack }) { b.SetBounds(S(16) + i++ * S(148), H - S(86), S(142), S(34)); b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(b); }
            bAll.Click += (o, e) => BackupAll(folder); bSaves.Click += (o, e) => OpenFolder(folder);
            tip.SetToolTip(bRefresh, "Look for new or changed saves"); tip.SetToolTip(bFolder, "Set where your saves and backups are kept"); tip.SetToolTip(bSaves, "Open the current save folder in File Explorer");
            tip.SetToolTip(bAll, "Copy every save into a new dated folder in your backup folder\nPlease keep your own backup as well"); tip.SetToolTip(bBack, "Open the folder that holds all backups");
            folderLabel.SetBounds(S(16), H - S(44), S(290), S(36)); folderLabel.ForeColor = Look.T.Off; folderLabel.BackColor = Color.Transparent; folderLabel.Font = Look.Get(9f); folderLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; folderLabel.AutoEllipsis = true;
            bSound = new SoundButton(K); bSound.SetBounds(S(270), S(14), S(36), S(27)); Action say = () => tip.SetToolTip(bSound, Music.On ? "Turn the music off" : "Turn the music on"); say();
            Action keep = () => { try { SaveStore.KeepFolders(SaveStore.SavesFolder, SaveStore.BackupFolder); } catch (Exception x) { Program.Log(x.Message); } };
            Action<bool> turn = on => { Music.On = on; Music.Apply(); bSound.Invalidate(); volume.Invalidate(); say(); }; bSound.Click += (o, e) => { turn(!Music.On); keep(); }; Controls.Add(bSound);
            // moving the slider while the music is off turns it back on
            volume = new VolumeSlider(K); volume.SetBounds(S(112), S(14), S(152), S(27)); volume.Moved += () => { if (!Music.On && Music.Volume > 0) turn(true); }; volume.Settled += keep; tip.SetToolTip(volume, "Music volume"); Controls.Add(volume);
            Controls.Add(list); Controls.Add(folderLabel);
        }

        void BuildRight()
        {
            int x = S(324), W = ClientSize.Width - x - S(16), H = ClientSize.Height, th = S(42); var all = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; var wide = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            deck.Tabs = new[] { "CHARACTER", "INVENTORY" }; deck.TabW = S(210); deck.TabH = th; deck.Corner = S(9); deck.SetBounds(x, S(14), W, H - S(14) - S(98)); deck.Anchor = all;
            shot.SetBounds(S(20), th + S(18), S(150), S(84)); shot.SizeMode = PictureBoxSizeMode.Zoom; shot.BackColor = Look.T.Row;
            var cap = Small("SCAN RESULTS", S(186), th + S(14)); cap.BackColor = Look.T.Deck;
            title.SetBounds(S(183), th + S(32), W - S(203), S(32)); title.Font = Look.Get(18f); title.ForeColor = Look.T.Hero; sub.SetBounds(S(186), th + S(64), W - S(206), S(20)); sub.Font = Look.Get(10.5f); sub.ForeColor = Look.T.White; note.SetBounds(S(186), th + S(84), W - S(206), S(36)); note.Font = Look.Get(9.75f);
            foreach (var l in new[] { title, sub, note }) { l.BackColor = Look.T.Deck; l.Anchor = wide; l.UseMnemonic = false; }
            deck.Pages = new[] { new Panel(), new Panel() };
            foreach (var p in deck.Pages) { p.BackColor = Look.T.Deck; p.AutoScroll = true; p.SetBounds(S(12), th + S(124), W - S(24), deck.Height - th - S(124) - S(56)); p.Anchor = all; deck.Controls.Add(p); p.HandleCreated += (o, e) => Look.DarkScroll((Control)o); }
            int c1 = S(8), c2 = S(376), w = S(344); var a = deck.Pages[0]; var b2 = deck.Pages[1];
            int y = Group(a, "LEVEL", c1, 0, w, new[] { "lvl.Level|Level|1|60|Raising your level here does not add perk or attribute points. Set those under Unspent points", "xp.Level|XP toward next level|0|9999|Progress inside the current level, not lifetime XP", "lvl.StreetCred|Street Cred|1|50|V's reputation in Night City", "xp.StreetCred|Street Cred XP|0|9999|Progress inside the current Street Cred level" });
            Group(a, "UNSPENT POINTS", c1, y, w, new[] { "pts.Attribute|Attribute points|0|81|Unspent points for raising attributes", "pts.Primary|Perk points|0|80|Unspent points for buying perks", "pts.Espionage|Relic points|0|15|Unspent points for Relic perks. Phantom Liberty only" });
            y = Group(a, "ATTRIBUTES", c2, 0, w, new[] { "attr.Strength|Body|3|20|", "attr.Reflexes|Reflexes|3|20|", "attr.TechnicalAbility|Technical Ability|3|20|", "attr.Intelligence|Intelligence|3|20|", "attr.Cool|Cool|3|20|" });
            Group(a, "SKILLS (LEVEL AND XP)", c2, y, w, new[] { "lvl.StrengthSkill+xp.StrengthSkill|Solo|1|60|", "lvl.ReflexesSkill+xp.ReflexesSkill|Shinobi|1|60|", "lvl.TechnicalAbilitySkill+xp.TechnicalAbilitySkill|Engineer|1|60|", "lvl.IntelligenceSkill+xp.IntelligenceSkill|Netrunner|1|60|", "lvl.CoolSkill+xp.CoolSkill|Headhunter|1|60|" });
            const string trim = "The most V can carry without mods";
            y = Group(b2, "MONEY", c1, 0, w, new[] { "item.Items.money|Eurodollars|0|999999999|V's money" });
            Group(b2, "AMMO", c1, y, w, new[] { "item.Ammo.HandgunAmmo|Handgun ammo|0|999|" + trim, "item.Ammo.RifleAmmo|Rifle and SMG ammo|0|999|" + trim, "item.Ammo.ShotgunAmmo|Shotgun ammo|0|200|" + trim, "item.Ammo.SniperRifleAmmo|Sniper ammo|0|175|" + trim });
            y = Group(b2, "ITEM COMPONENTS", c2, 0, w, new[] { "item.Items.CommonMaterial1|Tier 1|0|999999|", "item.Items.UncommonMaterial1|Tier 2|0|999999|", "item.Items.RareMaterial1|Tier 3|0|999999|", "item.Items.EpicMaterial1|Tier 4|0|999999|", "item.Items.LegendaryMaterial1|Tier 5|0|999999|" });
            Group(b2, "QUICKHACK COMPONENTS", c2, y, w, new[] { "item.Items.QuickHackUncommonMaterial1|Tier 2|0|999999|", "item.Items.QuickHackRareMaterial1|Tier 3|0|999999|", "item.Items.QuickHackEpicMaterial1|Tier 4|0|999999|", "item.Items.QuickHackLegendaryMaterial1|Tier 5|0|999999|" });
            for (int i = 0; i < 2; i++)
            {
                int tab = i; var m = bMax[i] = new CutButton("Max all", false, K) { Enabled = false }; m.SetBounds(S(12) + c2 + w - S(150), deck.Height - S(49), S(150), S(34)); m.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; m.Click += (o, e) => MaxAll(tab == 0); m.Visible = tab == 0;
                tip.SetToolTip(m, tab == 0 ? "Set every character value to the highest allowed\nAsks you first" : "Set every inventory value to the highest allowed\nAsks you first"); deck.Controls.Add(m); deck.Pages[i].VisibleChanged += (o, e) => m.Visible = deck.Open == tab;
            }
            deck.Controls.AddRange(new Control[] { shot, cap, title, sub, note }); deck.Open = 0;
            bNew.SetBounds(x, H - S(86), S(220), S(38)); bNew.Click += (o, e) => Write(true); bOver.SetBounds(x + S(232), H - S(86), S(200), S(38)); bOver.Click += (o, e) => Write(false); bReset.SetBounds(x + S(444), H - S(86), S(150), S(38)); bReset.Click += (o, e) => Fill();
            tip.SetToolTip(bNew, "Save your changes as a new manual save\nThe original stays as it was"); tip.SetToolTip(bOver, "Back up this save, then replace it with your changes");
            foreach (var b in new[] { bNew, bOver, bReset }) { b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(b); }
            bTheme.SetBounds(x + W - S(110), H - S(86), S(110), S(38)); bTheme.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; bTheme.Click += (o, e) => { var t = ThemePicker.Ask(this, K, tip); if (t != null) Use(t); }; tip.SetToolTip(bTheme, "Change the colors and title of this window"); tip.SetToolTip(bReset, "Put every number back to what is in the save"); Controls.Add(bTheme);
            status.SetBounds(x, H - S(42), W, S(38)); status.ForeColor = Look.T.Main; status.BackColor = Color.Transparent; status.Font = Look.Get(10.5f); status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(deck); Controls.Add(status);
            // greyed out buttons get no mouse messages of their own, so the window shows their descriptions
            MouseMove += (o, e) => Hint(this, new[] { bNew, bOver, bReset }.Where(b => !b.Enabled && b.Visible && b.Bounds.Contains(e.Location)).Select(b => tip.GetToolTip(b) + "\nAvailable once you change something").FirstOrDefault(), e.Location);
            MouseLeave += (o, e) => Hint(this, null, Point.Empty); deck.MouseLeave += (o, e) => Hint(deck, null, Point.Empty);
            deck.MouseMove += (o, e) => Hint(deck, e.Y >= deck.TabH ? null : e.X < deck.TabW ? "Level, points, attributes and skills" : e.X < deck.TabW * 2 ? "Money, ammo and crafting components" : null, e.Location);
        }

        /// <summary>Shows a description for something that can't have its own: a greyed out button or a tab.</summary>
        void Hint(Control c, string s, Point at) { if (hint == s) return; hint = s; tip.Hide(c); if (s != null) tip.Show(s, c, at.X + S(12), at.Y + S(20), 8000); }

        int Group(Panel p, string head, int x, int y, int w, string[] rows)
        {
            var h = Small(head, x, y + S(2)); h.BackColor = Look.T.Deck; p.Controls.Add(h); var line = new Panel { BackColor = Look.T.Rule }; line.SetBounds(x, y + S(23), w, 1); p.Controls.Add(line);
            for (int i = 0; i < rows.Length; i++)
            {
                var r = rows[i].Split(new[] { '|' }); var keys = r[0].Split(new[] { '+' }); int ty = y + S(29) + i * S(32);
                var l = new Label { Text = r[1].ToUpperInvariant(), ForeColor = Look.T.Main, BackColor = Look.T.Deck, TextAlign = ContentAlignment.MiddleLeft, Font = Look.Get(11f) }; l.SetBounds(x, ty, w - (keys.Length == 1 ? S(150) : S(206)), S(27)); p.Controls.Add(l); if (r[4] != "") tip.SetToolTip(l, r[4]);
                for (int k = 0; k < keys.Length; k++)
                {
                    var n = new NumBox(r[1] + (k == 1 ? " XP" : "")) { Minimum = k == 0 ? int.Parse(r[2]) : 0, Maximum = k == 0 && !keys[0].StartsWith("xp.") ? int.Parse(r[3]) : MostXp };
                    int right = x + w - (keys.Length == 2 && k == 0 ? S(112) : 0), bw = keys.Length == 1 ? S(104) : k == 0 ? S(44) : S(62); n.SetBounds(right - S(42) - bw, ty, bw, S(27));
                    var m = new CutButton("Max", false, K, true) { TabStop = false, Enabled = false, AccessibleName = n.Title + " maximum" }; m.SetBounds(right - S(39), ty, S(39), S(27)); n.Max = m; m.Click += (o, e) => { n.ToMax(); Changed(); }; p.Controls.Add(m);
                    about[keys[k]] = keys.Length == 2 ? (k == 0 ? r[1] + " skill level" : "XP toward the next " + r[1] + " level") : r[4];
                    n.ValueChanged += (o, e) => Changed(); n.Limited += (q, v) => status.Text = q.Title + ": changed to " + v.ToString("N0", CultureInfo.InvariantCulture) + ", the " + (v > q.Minimum || q.Maximum == q.Minimum ? "highest" : "lowest") + " value allowed."; box[keys[k]] = n; Describe(keys[k]); p.Controls.Add(n);
                }
            }
            return y + S(29) + rows.Length * S(32) + S(12);
        }

        void Reload(string select)
        {
            folderLabel.Text = folder; var l = new List<Entry>();
            if (Directory.Exists(folder)) foreach (var d in Directory.GetDirectories(folder))
                {
                    try
                    {
                        if (!File.Exists(Path.Combine(d, "sav.dat")) || !File.Exists(SaveStore.MetaPath(d))) continue; var t = File.ReadAllText(SaveStore.MetaPath(d)); double h, v;
                        double.TryParse(SaveStore.Meta(t, "playthroughTime"), NumberStyles.Any, CultureInfo.InvariantCulture, out h); double.TryParse(SaveStore.Meta(t, "level"), NumberStyles.Any, CultureInfo.InvariantCulture, out v); DateTime w;
                        if (!DateTime.TryParseExact(SaveStore.Meta(t, "timestampString"), "HH:mm:ss, dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out w)) w = File.GetLastWriteTime(Path.Combine(d, "sav.dat"));
                        l.Add(new Entry { Dir = d, Name = Path.GetFileName(d), Patch = SaveStore.Meta(t, "buildPatch"), Level = v.ToString("0"), Life = SaveStore.Meta(t, "lifePath"), Hours = h / 3600, When = w, Expansion = Regex.IsMatch(t, "\"additionalContentIds\"\\s*:\\s*\\[[^\\]]*\"EP1\"") });
                    }
                    catch (Exception) { }
                }
            list.Fill(l.OrderByDescending(q => q.When)); Clear(); shown = -1;
            if (list.Items.Count == 0) { title.Text = "NO SAVES FOUND"; sub.Text = "Use the Config button to set your Cyberpunk 2077 save folder."; return; }
            list.Selected = Math.Max(list.Items.FindIndex(q => q.Name == select), 0);
        }

        void Clear()
        {
            cur = null; save = null; file = null; loading = true; foreach (var n in box.Values) { n.Active = false; n.Changed = false; n.Blank(); }
            loading = false; if (shot.Image != null) { var i = shot.Image; shot.Image = null; i.Dispose(); }
            title.Text = sub.Text = note.Text = ""; bNew.Enabled = bOver.Enabled = bReset.Enabled = bMax[0].Enabled = bMax[1].Enabled = false;
        }

        void Pick()
        {
            int i = list.Selected; if (i < 0 || i == shown) return;
            if (!Discard()) { list.Mark(shown); return; }
            var e = list.Items[i]; shown = i; Clear(); cur = e; title.Text = e.Name.ToUpperInvariant(); Cursor = Cursors.WaitCursor;
            try
            {
                var p = Path.Combine(e.Dir, "screenshot.png"); if (File.Exists(p)) try { using (var m = new MemoryStream(File.ReadAllBytes(p))) using (var im = Image.FromStream(m)) shot.Image = new Bitmap(im); } catch { }
                file = File.ReadAllBytes(Path.Combine(e.Dir, "sav.dat")); save = new SaveFile(file);
                sub.Text = string.Format("{0}  |  {1:0} hours played  |  game version {2}", e.Life == "" ? "V" : e.Life, e.Hours, e.Patch);
                note.Text = save.StatsNote ?? (save.GameVersion > 2519 ? "This save is from a newer game version than this editor was tested with (2.0 to 2.51). Use Save as a new slot." : "Greyed out items are ones V isn't carrying. Pick one up in game first.");
                note.ForeColor = save.StatsNote != null || save.GameVersion > 2519 ? Look.T.Warn : Look.T.Grey; status.Text = ""; Fill();
            }
            catch (Exception x) { save = null; sub.Text = "This save can't be opened."; note.ForeColor = Look.T.Warn; note.Text = x is SaveFormatException || x is IOException ? x.Message : "Its data is not laid out as expected."; }
            finally { Cursor = Cursors.Default; }
        }

        void Fill()
        {
            if (save == null) return; loading = true; Limits(cur.Expansion);
            foreach (var b in box)
            {
                long v; bool has = save.Values.TryGetValue(b.Key, out v); bool twin = b.Key.StartsWith("lvl.") || b.Key.StartsWith("attr.");
                var n = b.Value; n.Active = has && (!twin || save.StatsOk); if (!has) { n.Blank(); continue; }
                n.Original = v; n.Value = v;
            }
            bMax[0].Enabled = box.Any(b => !IsItem(b.Key) && b.Value.Active); bMax[1].Enabled = box.Any(b => IsItem(b.Key) && b.Value.Active); loading = false; Changed();
        }

        static bool IsItem(string key) { return key.StartsWith("item."); }
        void MaxAll(bool character)
        {
            bool levels = box["lvl.Level"].Active; string what = !character ? "This sets your money, ammo and components to the highest value allowed. Items V isn't carrying are skipped."
                : levels ? "This sets level, Street Cred, attributes, skills and unspent points to the highest value allowed. XP goes to 0, because there is none to earn at the top level." : "This sets your unspent points to the highest value allowed. The other values are locked in this save.";
            if (!Prompt.Ask(this, K, "Are you sure you want to max all " + (character ? "character" : "inventory") + " values?\n\n" + what + "\n\nYour save file isn't changed until you save. Undo changes takes it back.", "Max all", "Cancel")) return;
            foreach (var b in box) if (IsItem(b.Key) != character && !b.Key.StartsWith("xp.")) b.Value.ToMax();
            Changed();
        }
        /// <summary>The game's limits for this save. Some are lower without Phantom Liberty.</summary>
        void Limits(bool expansion)
        {
            box["lvl.Level"].Maximum = expansion ? 60 : 50; box["pts.Attribute"].Maximum = expansion ? 81 : 71; box["pts.Primary"].Maximum = expansion ? 80 : 70; box["pts.Espionage"].Maximum = expansion ? 15 : 0;
            foreach (var b in box) { b.Value.Original = -1; if (b.Key.StartsWith("xp.")) b.Value.Maximum = MostXp; Describe(b.Key); }
        }
        void Describe(string key)
        { var n = box[key]; string a; about.TryGetValue(key, out a); var s = a + (a == "" ? "" : "\n") + "Allowed: " + n.Minimum.ToString("N0", CultureInfo.InvariantCulture) + " to " + n.Maximum.ToString("N0", CultureInfo.InvariantCulture); tip.SetToolTip(n.Inner, s); tip.SetToolTip(n, s); tip.SetToolTip(n.Max, "Set to the highest value allowed: " + n.Maximum.ToString("N0", CultureInfo.InvariantCulture)); }
        /// <summary>There is no XP to earn at the top level, so raising a level to its limit sets its XP to 0. Lowering it again brings the XP back.</summary>
        void MatchXp()
        {
            foreach (var b in box.Where(q => q.Key.StartsWith("xp.")).ToList())
            {
                var l = box["lvl." + b.Key.Substring(3)]; if (!l.Active || !b.Value.Active) continue; long was = b.Value.Maximum, now = l.Value >= l.Maximum ? 0 : MostXp; if (was == now) continue;
                b.Value.Maximum = now; long o = b.Value.Original; if (now == 0 && l.Value == l.Original) { } else if (now == 0) { b.Value.Original = -1; b.Value.Value = 0; b.Value.Original = o; } else b.Value.Value = o; Describe(b.Key);
            }
        }

        Dictionary<string, long> Changes()
        {
            var r = new Dictionary<string, long>(); if (save == null) return r;
            foreach (var b in box) if (b.Value.Active && save.Values.ContainsKey(b.Key) && b.Value.Value != save.Values[b.Key]) r[b.Key] = b.Value.Value;
            return r;
        }
        void Changed()
        {
            if (loading || save == null) return; MatchXp(); var c = Changes(); foreach (var b in box) if (b.Value.Changed != c.ContainsKey(b.Key)) b.Value.Changed = !b.Value.Changed;
            bNew.Enabled = bOver.Enabled = bReset.Enabled = c.Count > 0; status.Text = c.Count == 0 ? "" : c.Count + (c.Count == 1 ? " change" : " changes") + " not saved yet";
        }
        bool Discard() { return Changes().Count == 0 || Prompt.Ask(this, K, "You have changes that aren't saved. Discard them?", "Discard", "Keep editing"); }

        void Configure()
        {
            using (var c = new ConfigWindow(K, folder, tip))
            {
                if (c.ShowDialog(this) != DialogResult.OK) return; bool moved = !SaveStore.Same(c.Saves, folder); if (moved && !Discard()) return;
                try { SaveStore.KeepFolders(c.Saves, c.Backups); } catch (Exception x) { Prompt.Ask(this, K, x.Message, "OK", null); return; }
                Program.Log("Folders changed in Config"); if (moved) { folder = c.Saves; Reload(null); }
            }
        }

        void Write(bool asNew)
        {
            var c = Changes(); if (c.Count == 0 || cur == null) return;
            if (!asNew && Process.GetProcessesByName("Cyberpunk2077").Length > 0) { Prompt.Ask(this, K, "Close Cyberpunk 2077 before overwriting a save. You can still use Save as a new slot.", "OK", null); return; }
            if (!asNew && !Prompt.Ask(this, K, "Replace " + cur.Name + "?\n\nA full backup is made first in:\n" + SaveStore.BackupFolder, "Overwrite", "Cancel")) return;
            Cursor = Cursors.WaitCursor; string msg, sel;
            try
            {
                if (!File.ReadAllBytes(Path.Combine(cur.Dir, "sav.dat")).SequenceEqual(file)) throw new IOException("The game changed this save after it was opened here. Press Undo changes, then Refresh, and make your edits again.");
                var r = SaveFile.Edit(file, c);
                if (asNew) { sel = SaveStore.SaveAsNew(cur.Dir, r, c); msg = "Saved and checked as " + sel + ". " + cur.Name + " was not changed. Load " + sel + " in the game."; }
                else { var b = SaveStore.Overwrite(cur.Dir, r, c); sel = cur.Name; msg = "Saved and checked. Backup: " + Path.GetFileName(b); }
            }
            catch (Exception x) { Cursor = Cursors.Default; Prompt.Ask(this, K, "Nothing was changed in your original save.\n\n" + x.Message, "OK", null); return; }
            Cursor = Cursors.Default; save = null; Reload(sel); status.Text = msg;
        }
    }
}
