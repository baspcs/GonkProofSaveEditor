![GonkProof Save Editor](images/banner.png)

# GonkProof Save Editor

An unofficial save editor for Cyberpunk 2077 on PC. It changes level, points, attributes, skills, money, ammo and crafting components.

## Download

Get the finished program from the **Releases** section of this page, or from its page on Nexus Mods. Those are the only two safe places to download it. If you got it anywhere else, don't trust it.

Unzip everything, then open `GonkProofSaveEditor.exe`. There is nothing to install.

**This is experimental software. Back up your saves by hand before you use it.**

![Character tab](images/character.png)

## Files

| File | What it is |
|---|---|
| `App.cs` | The windows, buttons, backups and music. A plain-English guide is at the top. |
| `Engine.cs` | Reads, changes, checks and writes the save file. |
| `build.bat` | Builds the program. |

## How to build it

You need Windows 10 or 11. Nothing else has to be installed, because the compiler comes with Windows.

1. Click **Code**, then **Download ZIP**, and unzip it.
2. Optional: to include the music, download [the track from Pixabay](https://pixabay.com/music/electro-cyberpunk-cyberpunk-music-647789/) and save it next to `build.bat` as `music.mp3`. It isn't included here because its license doesn't allow sharing the track on its own. The program works without it.
3. Double-click `build.bat`. It creates `GonkProofSaveEditor.exe` in the same folder.

The finished program, here and on Nexus Mods, was built from the same two source files with the Mono C# compiler:

```
mcs -langversion:7 -optimize -target:winexe -out:GonkProofSaveEditor.exe -resource:music.mp3,music.mp3 -r:System.dll -r:System.Core.dll -r:System.Drawing.dll -r:System.Windows.Forms.dll Engine.cs App.cs
```

It was compiled against the .NET Framework 4.5 reference assemblies. A different compiler writes a slightly different file, so your copy won't match the release byte for byte.

SHA-256 of `GonkProofSaveEditor.exe` in release 1.16:

```
73057c045cd8fd4c248f98d66cebc61564af85349df279f64dffc24dfdc81fb8
```

## What it does on your PC

- Reads the Cyberpunk 2077 save folder, and writes a save there only when you click a save button.
- Writes backups to `Documents\GonkProof Save Editor Backups`, or a folder you choose.
- Writes a small log file and a settings file next to the program. If that folder is read-only, they go in the user's own folders instead.
- Unpacks its background music to the Temp folder while it runs, because Windows can only play it from a file. The copy is deleted when the program closes.
- Has no internet code, doesn't ask for administrator rights, and doesn't start with Windows.

## Reporting bugs

If you downloaded it here, open the **Issues** tab and click **New issue**. If you downloaded it from Nexus Mods, use the **Bugs** tab on the mod page.

Say what you did, what happened, and which game version you have. The file `GonkProofSaveEditor-log.txt` helps too, but look it over first, because it can include folder names from your PC.

## Credits

Created by baspcs with the assistance of Claude. The code in this version was written by Claude.

The Cyberpunk modding community worked out the save format. The source code of WolvenKit and CyberCAT-SimpleGUI was used as a reference for how saves are laid out.

Music in the release: "Cyberpunk - Cyberpunk Music" by ViacheslavStarostin, from Pixabay, used under the Pixabay Content License.

Unofficial fan tool. Not affiliated with or endorsed by CD PROJEKT RED, R. Talsorian Games or Anthropic.
