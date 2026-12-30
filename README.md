# CfgDeck Core

A small C# extract from my Windows game-profile manager. The sample reads quoted key/value pairs, drops a display name and changes the volume in memory.

[![Checks](https://github.com/Scaifoll/cfgdeck-core/actions/workflows/check.yml/badge.svg)](https://github.com/Scaifoll/cfgdeck-core/actions/workflows/check.yml)

## Run the sample

With the .NET 9 SDK installed, run the demo and its six checks.

```sh
dotnet run
dotnet run -- --test
```

[KeyValues.cs](KeyValues.cs) contains the original line-oriented matching logic. [Program.cs](Program.cs) uses a synthetic configuration. No Steam installation, registry access or configuration files are required.

The parser targets one quoted pair per line in a single block. It does not understand arbitrary nested KeyValues syntax. The filter recognizes selected fields only. Review any real configuration manually before sharing it.
