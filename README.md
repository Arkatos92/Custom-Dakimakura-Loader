# Custom Dakimakura Loader

A C# / .NET 6 MelonLoader modification for Anime Shop Simulator (version 1.2.2 in the mod metadata).

## Features
- Loads user-provided PNG textures from `UserData/CustomDakimakura`.
- Matches texture names using case-insensitive lookup and prefix normalization.
- Replaces textures at runtime and generates pillow preview icons using bilinear sampling, rotation, shading and shadows.
- Uses periodic scanning and tracks processed texture IDs.

## Build
Requires a compatible game installation with MelonLoader, generated IL2CPP assemblies and the .NET 6 SDK. In PowerShell, from the repository root:

```powershell
$env:DAKIMAKURA_GAME_DIR = 'C:\path\to\Anime Shop Simulator'
dotnet build CustomDakimakuraMod.sln
```

No game binaries or artwork are included. Compatibility with current game versions is not verified. The project configuration was adapted for portable paths; this portfolio version has not been compiled or tested in-game.

## License
See LICENSE if supplied. Third-party dependencies retain their own terms.

Portfolio documentation and build-path cleanup assisted by ChatGPT.
