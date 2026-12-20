# AGENTS.md (LightningPDF)

Read the workspace root `AGENTS.md` first, including its C#/.NET section. This file covers what is specific to this repo. The repo is public.

## What this is

A Windows Forms PDF viewer and manipulation tool (2017): fast viewing through the Adobe Acrobat Reader ActiveX control, plus merge, rotate and a double-sided scan reorder utility. It is the workspace's PDF tool; the `marksjac` libraries deliberately carry no PDF code. The assembly is still called `pdfman`.

## Layout

- `pdfman.csproj` / `pdfman.sln`: an SDK-style project, `net48`, `OutputType` WinExe with `UseWindowsForms`. Assembly attributes stay in `Properties/AssemblyInfo.cs` (`GenerateAssemblyInfo` is off).
- `pdfman.cs` is the main form, `pdfmandlp.cs` the reorder dialog, `InputDialog.cs` a prompt, `OrderingUtil.cs` the page-order logic.
- PDF manipulation uses the `iTextSharp-LGPL` 4.1.6 NuGet package (`PackageReference`; restore is automatic).
- Rendering uses Adobe Acrobat Reader's ActiveX control (`AcroPDFLib`), so Acrobat Reader must be installed to run the app. The interop assemblies `Solution Items/Interop.AcroPDFLib.dll` and `AxInterop.AcroPDFLib.dll` (generated earlier with tlbimp/aximp) are tracked in the repo and referenced by `HintPath`, because the dotnet CLI cannot run `COMReference`. If Adobe ever changes the type library, regenerate them on Windows with `tlbimp`/`aximp`.

## Building

```sh
dotnet build pdfman.csproj -c Release
```

Builds on any OS with the .NET SDK (verified on macOS with SDK 10.0.405, 2026-12-20: 0 warnings, 0 errors); the .NET Framework 4.8 reference assemblies come in automatically. Output goes to `bin/<Configuration>/net48/`. Running the app needs Windows with .NET Framework 4.8 and Acrobat Reader.

On the SMB share, pass `-m:1` if a parallel build hits a file lock.

There are no tests and no CI workflow.

## Landing and releases

- Default branch `main`. Work on a branch, open a PR and merge it; with no CI, `dotnet build` is the check, and a run on Windows for UI changes.
- There are no releases. If one is ever published, its assets must carry a GitHub artifact attestation as the root `AGENTS.md` describes, and tag only when I say so.
- Before redistributing anything, check that Adobe's terms allow shipping the AcroPDFLib interop assemblies publicly (workspace item 24p).
