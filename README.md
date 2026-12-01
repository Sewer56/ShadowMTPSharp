<div align="center">
	<h1>Shadow MTP Library</h1>
	<strong>Simple library for Importing/Exporting MTP from Shadow the Hedgehog</strong>
</div>

# About

This is a simple library that allows you to import and export .MTP "MotionPackage" archives from Shadow The Hedgehog.

## Usage (Library)

1. Download the nupkg from [releases](https://github.com/Sewer56/ShadowMTPSharp/releases) (or nuget if its uploaded there at some point).
2. Use in your project.

OR

1. Add this git repository as a submodule.
2. Add MTPLib to your solution.
3. Add MTPLib as a project reference to your project.

For an example/sample of using the library, see the `MTPConsole` project.

## Usage (Sample Console Application)

To use the sample application, simply run it as such:

```csharp
MTPConsole.exe [--platform gc|xbox] <list of space separated files or directories>
```

GameCube and Xbox MTPs are both supported, and autowrite their type on unpack.
`.MTN` files are not converted between platforms.

Example:
```csharp
MTPConsole.exe BkChaos.mtp "BkLarva"
```

Would perform the following.
- Extract `BkChaos.mtp` to directory `BkChaos`. 
- Pack directory `BkLarva` into `BkLarva.MTP`.

## GameCube vs Xbox

Xbox MTPs have the same layout as GameCube but in little endian

- If 0x04 of the MTP is 0 its Xbox, 1 is GC. (Note: MTNs have the same identifier at 0x01)
- Props on Xbox are full 32 bit vs GC having two 16 bit entries per prop
- Interestingly the game has both endian format parsers so you can use Xbox MTPs on GC and vice versa. Just keep the MTN endianess matching to ensure it works.