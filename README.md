# Custom Dakimakura Loader

A C# / .NET 6 MelonLoader modification originally developed for Anime Shop Simulator (Unity IL2CPP).

The modification loads user-supplied PNG textures at runtime, replaces existing in-game textures and automatically generates matching shop preview icons.

This repository represents a source-code portfolio snapshot of version 1.2.2 and is no longer actively maintained.

## Features

- Automatic loading of custom PNG textures
- Case-insensitive texture matching
- Filename and prefix normalization
- Runtime texture replacement
- Automatic pillow preview generation
- Pixel-based image processing
- Bilinear texture sampling
- Image rotation, shading and shadow generation
- Periodic texture discovery
- Processed texture ID tracking to avoid redundant operations

## Technologies

- C#
- .NET 6
- Unity Engine
- MelonLoader
- IL2CPP
- LINQ
- Object-oriented programming

## Build

### Requirements

- .NET 6 SDK
- Visual Studio 2022 or another compatible development environment
- Compatible Anime Shop Simulator installation
- MelonLoader with generated IL2CPP assemblies

Third-party binaries and original game assets are not included.

From the repository root in PowerShell:

```powershell
$env:DAKIMAKURA_GAME_DIR = 'C:\Path\To\Anime Shop Simulator'
dotnet build CustomDakimakuraMod.sln -c Release
```

## Runtime

Place the compiled modification DLL inside the MelonLoader `Mods` directory.

Custom PNG textures belong in:

```text
UserData/CustomDakimakura/
```

The modification matches user-provided filenames against in-game texture names and automatically replaces compatible textures during gameplay.

Only use images and assets you have permission to use.

## Technical Highlights

The project demonstrates practical experience in runtime texture manipulation, file processing, collection management and pixel-based image processing.

The preview generation algorithm uses bilinear sampling, rotation, shading and shadows to create matching shop icons from custom textures.

Periodic scanning and processed texture tracking are used to reduce redundant operations.

## Limitations

Compatibility with newer game versions is not guaranteed.

The project configuration has been adapted to support portable dependency paths. This portfolio version has not been compiled or tested in-game after these adjustments.

## Project Status

Development has been discontinued. This repository is maintained as a software development portfolio reference.

## License

This project is licensed under the MIT License.

See the LICENSE file for details.

Third-party dependencies remain subject to their respective licenses. This project is not affiliated with the original game developer.
