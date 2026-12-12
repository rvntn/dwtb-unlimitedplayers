using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using FS.Network;
using Fusion;
using PlaySide.Platform.Steam;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumbWaysUnlimitedPlayers;

[BepInPlugin("com.custom.dumbways.unlimitedplayers", "Unlimited Players Mod", "1.0.1")]
public class Plugin : BasePlugin
{
    public static ConfigEntry<int> MaxPlayersConfig { get; private set; }
    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        MaxPlayersConfig = Config.Bind("General", "MaxPlayers", 16, "Batas maksimal pemain di lobby.");

        Logger.LogInfo($"[Init] Unlimited Players Mod aktif (Target: {MaxPlayersConfig.Value})");
        Harmony.CreateAndPatchAll(typeof(LobbyLimitPatches));

        // Paksa ubah nilai ScriptableObject LargeLobbySettings setiap kali scene dimuat
        SceneManager.sceneLoaded += (UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var settingsList = Resources.FindObjectsOfTypeAll<LargeLobbySettings>();
        foreach (var s in settingsList)
        {
            s.EnableLargeLobbies = true;
            s.LargeLobbyMaxSize = MaxPlayersConfig.Value;
            Logger.LogInfo($"[Memory] LargeLobbySettings ditemukan & diubah -> Enable={s.EnableLargeLobbies}, MaxSize={s.LargeLobbyMaxSize}");
        }
    }
}

public static class LobbyLimitPatches
{
    // 1. Hook inti Photon Fusion saat sesi dimulai (StartGame)
    [HarmonyPatch(typeof(NetworkRunner), nameof(NetworkRunner.StartGame))]
    [HarmonyPrefix]
    public static void PatchFusionStartGame(ref StartGameArgs args)
    {
        int limit = Plugin.MaxPlayersConfig.Value;
        Plugin.Logger.LogInfo($"[Hook] NetworkRunner.StartGame dipanggil! PlayerCount awal: {args.PlayerCount}");
        args.PlayerCount = new Il2CppSystem.Nullable<int>(limit);
        Plugin.Logger.LogInfo($"[Hook] NetworkRunner.StartGame diubah menjadi: {args.PlayerCount}");
    }

    // 2. Hook Steamworks CreateLobbyAsync
    [HarmonyPatch(typeof(SteamPlatformLobby), nameof(SteamPlatformLobby.CreateLobbyAsync))]
    [HarmonyPrefix]
    public static void PatchSteamCreateLobby(ref int maxPlayers)
    {
        int limit = Plugin.MaxPlayersConfig.Value;
        Plugin.Logger.LogInfo($"[Hook] Steam CreateLobbyAsync dipanggil! maxPlayers awal: {maxPlayers} -> {limit}");
        if (maxPlayers < limit) maxPlayers = limit;
    }

    // 3. Hook Steamworks JoinLobbyAsync
    [HarmonyPatch(typeof(SteamPlatformLobby), nameof(SteamPlatformLobby.JoinLobbyAsync))]
    [HarmonyPrefix]
    public static void PatchSteamJoinLobby(ref int maxPlayers)
    {
        int limit = Plugin.MaxPlayersConfig.Value;
        if (maxPlayers < limit) maxPlayers = limit;
    }
}