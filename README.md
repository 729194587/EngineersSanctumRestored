# Calamity: Engineer's Sanctum Restored

This unofficial client-side tModLoader add-on brings back Heart Plus Up!'s original *Engineer's Sanctum* in Draedon's Bio-center Labs. The Bio Lab music box plays the original too.

## Install

1. Subscribe to [Calamity Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) and [Calamity Mod Music](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688266) on Steam.
2. Install this add-on from the Workshop or copy `EngineersSanctumRestored.tmod` into the folder opened by **Workshop → Manage Mods → Open Mods Folder**.
3. Enable all three mods and reload. Visit a Bio-center Lab or play the Bio Lab music box. Existing worlds work, and servers need no changes.

## How it works

Calamity's `BioLabMusicScene` checks lab tiles, walls and proximity to a lab center. It requests `BioLab` through `GetMusicFromMusicMod`. Calamity Mod Music uses the same path for its music box. After content setup, this add-on replaces the audio in the existing `CalamityModMusic/Sounds/Music/BioLab` slot once. Calamity retains its scene conditions, weight and priority. Avoid combining add-ons that replace this same slot.

The Steam subscription includes a legacy build at `workshop/content/1281930/2824688266/2022.9/CalamityModMusic.tmod`. The add-on reads only `Sounds/Music/BioLab.ogg` from that archive into memory and checks its SHA-256 against the recording in Calamity Mod Music 2.0.2.2. Leave the current music mod enabled. Do not install the legacy build as a separate mod.

If the legacy archive is missing, unreadable or contains a different recording, the current theme stays in place. Check `client.log` for `EngineersSanctumRestored` and verify the Workshop subscription. The archive layout and tModLoader's internal `TmodFile` constructor may change in future releases.

## Music and permissions

Heart Plus Up! composed [Engineer's Sanctum](https://calamitymod.wiki.gg/wiki/Music#Engineer's_Sanctum). Calamity Mod Music [added the track in 2.0.2.1](https://calamitymod.wiki.gg/wiki/2.0.2.001_%28music%29) and [introduced the remaster in 2.0.4.1](https://calamitymod.wiki.gg/wiki/2.0.4.001_%28music%29).

The [Calamity Mod Music license](https://github.com/CalamityTeam/CalamityModMusicPublic/blob/1.4.4/LICENSE.md) reserves music rights to the composers and prohibits redistribution of the music mod. No separate permission to redistribute this recording was found. This project ships no music and makes no downloads. Obtain permission from the rights holder before bundling the recording.

## Build

Use tModLoader for Terraria 1.4.4 with both dependencies installed. Place this source folder under `ModSources/EngineersSanctumRestored` and select **Workshop → Develop Mods → Build + Reload**. The built-in compiler needs no separate SDK or music files in the source folder.

Build verified with tModLoader 2026.10.3.1, Calamity Mod 2.2.4 and Calamity Mod Music 2.1.
