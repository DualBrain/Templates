# Templates

`dotnet new` templates for Visual Basic projects, from yours truly.

```bash
dotnet new install DualBrain.Templates
dotnet new list qb
```

## vbPixelGameEngine

Games and graphics programs that use [vbPixelGameEngine](https://github.com/DualBrain/vbPixelGameEngine), in the style of olcPixelGameEngine (`OnUserCreate` and `OnUserUpdate`). The templates reference the newest stable `vbPixelGameEngine` package from nuget.org when a project is restored, so a new library release needs no new version of the templates.

| Template | Short name | |
|---|---|---|
| vbPixelGameEngine game | `vbpge` | a game in a window (Windows and Linux) |
| vbPixelGameEngine web game | `vbpge-wasm` | the same kind of game running in a web page, on .NET's WebAssembly runtime; `dotnet run` serves it and opens the page |
| vbPixelGameEngine cross-platform game | `vbpge-cross` | one game for Windows, Linux and the web: the game in a shared library, a `.Desktop` project for the window and a `.Web` project for WebAssembly, with a solution (`.slnx`) |

```bash
dotnet new vbpge -n MyGame
dotnet run --project MyGame
```

## QB.Compatibility

Programs that use [QB.Compatibility](https://github.com/DualBrain/QB.Compatibility), the QuickBASIC 4.5 / QBasic compatibility library for Visual Basic (.NET):

| Template | Short name | |
|---|---|---|
| QB.Compatibility text program | `qb-text` | a console program: `PRINT`, `INPUT`, `LOCATE`, files, sound |
| QB.Compatibility graphics program | `qb-graphics` | draws in an SDL2 window: `SCREEN`, `PSET`, `LINE`, `CIRCLE`, `PAINT` |

```bash
dotnet new qb-text -n Hello
dotnet run --project Hello
```

The templates reference the newest stable QB.Compatibility when a project is restored, so a new library release needs no new version of the templates.

## Building and testing

```bash
dotnet pack -c Release -o artifacts
./test-templates.sh artifacts         # installs the package in a scratch location, creates each template and builds it
```
