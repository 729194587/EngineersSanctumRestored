using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;
using Terraria.Social.Steam;

namespace EngineersSanctumRestored;

public sealed class EngineersSanctumRestored : Mod
{
    private const string Track = "Sounds/Music/BioLab";
    private const string OriginalHash = "A0BC4B3209551FFD26D8BA7EA6557A648055371A0E09FDEC6BDAE72A2F092664";

    public override void PostSetupContent()
    {
        if (Main.dedServ || Main.audioSystem is not LegacyAudioSystem audio)
            return;

        int slot = MusicLoader.GetMusicSlot("CalamityModMusic/" + Track);
        if (slot <= 0 || slot >= audio.AudioTracks.Length)
        {
            Logger.Warn("Calamity Mod Music's BioLab slot was not found.");
            return;
        }

        OGGAudioTrack replacement;
        try
        {
            replacement = LoadOriginal();
        }
        catch (Exception ex)
        {
            Logger.Warn("Could not load the original Engineer's Sanctum. Keeping the current BioLab track.", ex);
            return;
        }

        // MusicLoader closes the current occupant of this slot when CalamityModMusic unloads.
        IAudioTrack previous = audio.AudioTracks[slot];
        audio.AudioTracks[slot] = replacement;
        previous?.Dispose();
    }

    private static OGGAudioTrack LoadOriginal()
    {
        // Steam ships the 1.4.3 music archive alongside the active 1.4.4 version.
        string workshop = WorkshopHelper.GetWorkshopFolder(new Steamworks.AppId_t(1281930));
        string path = Path.Combine(workshop, "content", "1281930", "2824688266", "2022.9", "CalamityModMusic.tmod");
        TmodFile archive = CreateArchive(path, null, null);
        using var handle = archive.Open();
        byte[] data = archive.GetBytes(Track + ".ogg");
        if (data == null || Convert.ToHexString(SHA256.HashData(data)) != OriginalHash)
            throw new InvalidDataException("Expected the BioLab recording from Calamity Mod Music 2.0.2.2.");

        return new OGGAudioTrack(new MemoryStream(data, writable: false));
    }

    // tModLoader exposes the archive reader but keeps its constructor internal.
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern TmodFile CreateArchive(string path, string name, Version version);
}
