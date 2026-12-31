# What is FalaOS?

> [!NOTE]
> QEMU needs the HDA sound card for audio: `cosmos run --audio intel-hda`.  
> Without it, playback is refused and sounds silently don't play.

**FalaOS** is a PSP-**inspired** operating system created in Cosmos gen3.

Read this file before making any changes.

> [!NOTE]
> This repository contains a Git submodule, you must recurse the submodules when cloning (`--recurse-submodules`)

## Before building or running

Before you try to compile and run the OS, you must first install the Cosmos toolchain (alongside .NET 10).

### To do so:

> [!WARNING]
> Unless you're told explicitly, do not download the latest Cosmos version.

1. Check `FalaOS/FalaOS.csproj` for the `<PackageReference Include="Cosmos.Sdk" Version="x.y.z" />` value.
2. Install the toolchain (Clang, QEMU, etc.):  
   `cosmos install`
3. Replace `[VERSION]` below with that version:  
   `dotnet tool install -g Cosmos.Tools@[VERSION]`  
   `cosmos update --version [VERSION]`  

## Build / Run

### To compile the OS:

```bash
cosmos build
```

This should also build the TrueDotBin.CosmosUtils submodule.  
If that doesn't work, try `dotnet build`.

### To run the OS:

```bash
cosmos run
```

Or, if you prefer to run it without QEMU's graphical window:

```bash
cosmos run --headless
```

## Graphics

- **Design space**: all UI coordinates are 480×272 design units via CanvasManager.X/Y/S — **not raw canvas pixels**.
- Drawing methods take `int`. If you must, cast any non-`int` types (i.e., `float`, `double`, etc.) into an `int`.
- **Alpha blending**: `DrawFilledRectangle` supports alpha blending in Cosmos.Sdk 3.0.110 and newer. Colors with alpha values below 255 are blended with the existing canvas pixels.
- The font used in the interface is Inter, the text viewer uses JetBrains Mono.
- As of writing this, there are three categories:

```
Settings
    System Settings
    About
    Power Off
    Restart

Photo
    Memory Card

File
    Text Viewer
```

- The interface is an XrossMediaBar-like interface.

## File system

- The file system is formatted as **ext2**, and mounted at `/fala`
- The filesystem structure is as follows:

```
/fala - FalaOS' root
    /assets - Assets used by the interface
        /icons - Icons used by the interface
        /fonts - Fonts used by the interface

    /user - User files
        /photos - The user's photos
        /documents - The user's text documents

    /etc - System configuration and state
```

## Non-goals

- Do ***NOT*** add any Sony or PSP trademarks.
- Don't add any PSP emulation or support for Linux ELF syscalls.

## Commits

Commits must use the Conventional Commits specification.

## Branches

Branches must follow this format:
```
[feature|fix]/[name]
```

Where `[feature|fix]` is whether the branch adds a new feature or fixes an existing one, and `[name]` being what it adds/fixes.

Do not use `[username]-[name]` (e.g., `truedotbin-text-viewer-scrolling`)
