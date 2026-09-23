# FastDcReplace

A Windows application that reverses the project's CD transformations. It reads `*-CDout.txt` and `*-CDout.bin` files from a selected `CD-out` folder, shows progress, and can write reconstructed text. It is the companion to [FastCdReplace](https://github.com/andrew-berezovskyi/FastCdReplace).

## Requirements and run

Install Windows and the .NET 8 SDK. Open `FastDcReplace.slnx` in a compatible Visual Studio version, or run from the repository root:

```powershell
dotnet run --project FastDcReplace/FastDcReplace.csproj
```

Select the `CD-out` folder containing CD results and start processing. The app searches for matching text and binary files at the top level of that folder. By default, it creates a sibling `DC-out` folder with `<name>-DCout.txt` for text input and `<name>-DCout-bin.txt` for binary input.

Text input is organized into blocks: a count followed by that many positive integers. Binary blocks use the format handled by `DcBinaryReader`. The UI also offers statistics and a mode that processes without writing output files.

Reverse transformation rules are in `FastDcReplace/Core/DcTextTransformer.cs`. They target the patterns of the companion educational project; arbitrary `.bin` files are not supported.
