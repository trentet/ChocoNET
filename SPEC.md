# ChocoNET specification

Status: written 28 Nov 2026, after the code (2020). The code is traced retroactively: its lines are listed in `trace.json` under `retroactive_until` and are exempt from the order check only. Requirements first, test cases next, trace markers last, each in its own commit.

## Requirements

Each requirement is one sentence of Trent's own words in this repository's history (`trace.json`, `record`): his README in the first commit and his commit message on the code. `trace.json` cites each sentence by reference (its record, character offsets and SHA-256), not by copying it. The trace check proves the references with `--record`, a private copy of the two texts made by code from those git objects and kept outside this repository.

| Id | Source | Sentence starts |
|----|----|----|
| CN-01 | README.md at ce03eca (his first commit) | "A library offering a C# .NET object model ..." |
| CN-02 | same | "This is especially useful for programmatically building ..." |
| CN-03 | commit message of 15c48ec (his code commit) | "Currently only the Upgrade command ..." |

### My readings (mine, not his words)

- The README and the commit message are his words because he wrote them (author of ce03eca and 15c48ec). His saved messages hold nothing about ChocoNET.
- "object model for the choco program" (CN-01): a type for the choco program, a type for each choco command, and a type for each upgrade switch.
- "outputting choco commands" (CN-02): the output is the command line Chocolatey's documentation writes: `choco upgrade <pkg|all> [<pkg2> <pkgN>] [<options/switches>]`, each switch as the page lists it, a value after `=`.
- "type safety" (CN-02): a switch is chosen from one fixed list, each entry with its switch text and one type.
- CN-03 makes the empty command types placeholders, not missing work.

## Vendor documentation

Expected switch text comes from Chocolatey's upgrade page, https://docs.chocolatey.org/en-us/choco/commands/upgrade/ ("Deployed from f53b8f9"), read 28 Nov 2026. The 86 switch lines of its "Options and Switches" section are kept verbatim in `tests/vendor/choco-upgrade-switches.txt`.

## Use cases

In `trace.json` (`use_cases`), UC-CN-01 to UC-CN-06.

## Test cases

| Id | Use case | Requirements | Expected |
|----|----|----|----|
| TC-CN-01 | UC-CN-01 | CN-01 | The choco type is public with a public parameterless constructor; its object is named "choco" and its commands hold one upgrade command named "upgrade". |
| TC-CN-02 | UC-CN-02 | CN-02 | An upgrade command for packages git and 7zip with the confirm switch outputs `choco upgrade git 7zip --confirm`. |
| TC-CN-03 | UC-CN-02 | CN-02 | An upgrade command for all packages outputs `choco upgrade all`. |
| TC-CN-04 | UC-CN-03 | CN-02 | Every switch type's output names a switch listed on the vendor page. |
| TC-CN-05 | UC-CN-03 | CN-02 | A value switch outputs its value after `=`: Proxy("http://proxy:8080") outputs `--proxy=http://proxy:8080`. |
| TC-CN-06 | UC-CN-04 | CN-02 | Every entry of the upgrade switch list has a description, no two descriptions repeat, and every entry has exactly one switch type. |
| TC-CN-07 | UC-CN-04 | CN-02 | The description lookup returns an entry's description, and nothing for a value that is not a list entry. |
| TC-CN-08 | UC-CN-05 | CN-01, CN-03 | Each other choco command has its own type in ChocoNET.Commands, and each is empty. |
| TC-CN-09 | UC-CN-06 | CN-01 | The built library's assembly is named ChocoNET and its title is ChocoNET. |
| TC-CN-10 | UC-CN-01 | CN-01, CN-02 | The runner records the versions under test (SHA-256 of ChocoNET.dll and CLITools.dll, runtime), runs every test case and exits 1 when any fails. |

## Held for his decision

Lines his words do not support. Their marker names a HELD id, so the trace check fails on them until he decides. Nothing is removed without his decision.

| Id | Where | What |
|----|----|----|
| HELD-CN-01 | ChocoNET/Commands/Upgrade/UpgradeCommand.cs, the two commented-out constructors | 84 commented-out lines: a constructor that sets every switch to a default, and a one-switch constructor. Not compiled; no sentence of his asks for them. |

## Running

The build needs CLITools (trentet/CLITools) cloned next to this repository, as ChocoNET.csproj expects (`..\CLITools`).

- Windows: `msbuild ChocoNET\ChocoNET.csproj /p:ReferencePath=<CLITools>\CLITools\bin\Debug\`, then `dotnet run --project tests/ChocoNET.Tests -- ChocoNET\bin\Debug\ChocoNET.dll`.
- Any platform: `dotnet build tests/ChocoNET.Library`, then `dotnet run --project tests/ChocoNET.Tests -- tests/ChocoNET.Library/bin/Debug/net8.0/ChocoNET.dll`.
- Trace check: `python trace.py --repo <this clone> --record <private copy>` from trentet/helm-toolbox `tools/requirements-as-specs/trace/`, on a full clone. The private copy holds one JSON line per record (`id`, `at`, `text`); its texts are `git show ce03eca:README.md` and the message of commit 15c48ec.
