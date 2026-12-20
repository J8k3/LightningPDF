# AGENTS.md (LightningPDF)

Read the workspace root `AGENTS.md` first, including its C#/.NET section. This file covers what is specific to this repo. The repo is public.

## What this is

A Windows Forms PDF viewer and manipulation tool (2017): fast viewing through the Adobe Acrobat Reader ActiveX control, plus merge, rotate and a double-sided scan reorder utility. It is the workspace's PDF tool; the `marksjac` libraries deliberately carry no PDF code. The assembly is still called `pdfman`.

## Layout

- `pdfman.csproj` / `pdfman.sln`: an old-style (non-SDK) project, `TargetFrameworkVersion` v4.8, `OutputType` WinExe.
- `pdfman.cs` is the main form, `pdfmandlp.cs` the reorder dialog, `InputDialog.cs` a prompt, `OrderingUtil.cs` the page-order logic.
- PDF manipulation uses `iTextSharp-LGPL` 4.1.6 from `packages.config`, referenced by `HintPath` into the git-ignored `packages/` folder (restore with NuGet's `packages.config` restore, for example Visual Studio).
- Rendering uses Adobe's `AcroPDFLib` through two `COMReference` items, so Adobe Acrobat Reader must be installed. The interop assemblies `Solution Items/AxInterop.AcroPDFLib.dll` and `Interop.AcroPDFLib.dll` are tracked in the repo and copied to the output as content.

## Building

Builds only on Windows with Visual Studio (or its MSBuild) and the .NET Framework 4.8 developer pack.

Verified on macOS (2026-12-20): `dotnet build pdfman.csproj` fails with MSB3644 (no .NET Framework 4.8 reference assemblies). Converting the project to SDK style with the `Microsoft.NETFramework.ReferenceAssemblies` package would fix that part, but the `COMReference` items still need Windows and a registered Acrobat type library (unverified on .NET SDK builds). Tracked as workspace item 24b.

There are no tests and no CI workflow.

## Landing and releases

- Default branch `main`. Work on a branch, open a PR and merge it; with no CI, a Windows build is the check.
- There are no releases. If one is ever published, its assets must carry a GitHub artifact attestation as the root `AGENTS.md` describes, and tag only when I say so.
- Before redistributing anything, check that Adobe's terms allow shipping the AcroPDFLib interop assemblies publicly (workspace item 24b).
