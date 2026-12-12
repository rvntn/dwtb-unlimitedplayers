# Dumb Ways to Build - Unlimited Players Mod

A BepInEx 6 (IL2CPP) plugin for **Dumb Ways to Build** that removes the default multiplayer lobby player limit across both Steamworks Lobby and Photon Fusion layers.
Tested on Update v5.0.

## Features
- Overrides the default player cap in Steamworks ("CreateLobbyAsync" / "JoinLobbyAsync") and Photon Fusion ("NetworkRunner.StartGame" / "RoomOptions").
- Forces "LargeLobbySettings" to remain enabled at runtime.
- Configurable player limit via a generated ".cfg".
- Host only

## Prerequisites
- Game
- BepInEx 6 (Unity.IL2CPP x64) from [Nexus](https://www.nexusmods.com/dumbwaystobuild/mods/3) or from BepInEx/BepInEx

## Installation
1. Download the latest **BepInEx 6 (IL2CPP x64)** build from [Nexus](https://www.nexusmods.com/dumbwaystobuild/mods/3) and extract it into your game's root directory (next to "GameAssembly.dll").
2. Launch the game once until the main menu loads, then close it so BepInEx can generate the "BepInEx/plugins" and "BepInEx/interop" folders.
3. Download "DumbWaysUnlimitedPlayers.dll" from the [Releases](../../releases) page.
4. Place DumbWaysUnlimitedPlayers.dll" inside "Dumb Ways to Build/BepInEx/plugins/".
5. Launch the game. A configuration file will be generated at "BepInEx/config/com.custom.dumbways.unlimitedplayers.cfg".

## Configuration
Open "BepInEx/config/com.custom.dumbways.unlimitedplayers.cfg" with any text editor after running the game once:

```ini
[General]
# Maximum number of players allowed in the lobby (Steam & Photon).
MaxPlayers = 16
```
Restart the game after modifying the value.

# Building from Source
## Requirements
- .NET 6.0 SDK (or newer)
- An existing [BepInEx 6 IL2CPP installation](#Installation) in your game folder (required to generate BepInEx/interop/*.dll references)

## Build Steps
1. Clone this repository:
```bash
git clone https://github.com/rvntn/dwtb-unlimitedplayers.git
cd dwtb-unlimitedplayers
```
2. Open DumbWaysUnlimitedPlayers.csproj and update the <GameDir> property to match your local installation path of Dumb Ways to Build:
```xml
<GameDir>C:\Program Files (x86)\Steam\steamapps\common\Dumb Ways to Build</GameDir>
```
3. Compile
```bash
dotnet build -c Release
```
4. The compiled file will be output to **bin/Release/net6.0/DumbWaysUnlimitedPlayers.dll**