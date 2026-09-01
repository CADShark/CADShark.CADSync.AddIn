# Building CADShark.CADSync.AddIn

This document captures the concrete build prerequisites and known limitations
for `CADShark.CADSync.AddIn` as of the A1.1 build/dependency reconciliation
pass. It does not replace a future packaging/deployment architecture; it makes
the current checkout layout explicit and prevents silent build failures.

## 1. SOLIDWORKS interop prerequisite (required)

`CADShark.CADSync.AddIn.csproj` and `CADShark.CADSync.AddIn.Tests.csproj`
reference three SOLIDWORKS interop assemblies by relative path under the
`References` folder **sibling to this repository**:

- `..\References\2025\SolidWorks.Interop.sldworks.dll`
- `..\References\2025\SolidWorks.Interop.swconst.dll`
- `..\References\2025\SolidWorks.Interop.swpublished.dll`

These files are **not** stored in the repository (proprietary SOLIDWORKS SDK
binaries are intentionally not committed) and, by default, the `..\References`
folder is not present in a fresh checkout. They must be provisioned from the
approved SOLIDWORKS SDK/interops before the project can build.

Intended layout (all three files present):

```text
<parent of this repo>\
  References\
    2025\
      SolidWorks.Interop.sldworks.dll
      SolidWorks.Interop.swconst.dll
      SolidWorks.Interop.swpublished.dll
  CADShark.CADSync.AddIn\
    CADShark.CADSync.AddIn.csproj
```

The `CADShark.CADSync.AddIn.csproj` build fails fast with a descriptive error
if any of the three interop assemblies is missing (see the
`ValidateSolidWorksInteropReferences` MSBuild target, which checks the same
`..\References\2025` location as the `HintPath`s).

## 2. Required toolchain

- .NET Framework 4.8 targeting pack / reference assemblies.
- MSBuild that understands the legacy `ToolsVersion="15.0"` project format.
  Verified commands below run through `dotnet msbuild` (SDK 10.0.400,
  MSBuild 18.9.6.38015) and through Visual Studio Build Tools
  `MSBuild\Current\Bin\MSBuild.exe` if Visual Studio / Build Tools are installed.
- SDK-style `net48` test project requires a .NET SDK (tested with SDK 10.0.400).

## 3. Sibling dependency repositories (required for full solution build)

The solution references these sibling repositories via relative project
references, so their checkouts must be placed as siblings of this repository:

- `..\CADShark.CADSync.UI\` (required by the AddIn project)
- `..\CADShark.Common.Solidworks\` (required by CADSync.UI)
- `..\CADShark.Common.DBManager\` (referenced by CADSync.UI **and NOT part of
  the current solution**; see ADDIN-BUILD-002 below)

### ADDIN-BUILD-002: solution/production build is BLOCKED at CADSync.UI

The current `master` of the `CADShark.Common.DBManager` repository has been
renamed to `CADShark.OpenManage.Client` (`CADShark.OpenManage.Client.csproj`,
assembly/namespace `OpenManage.Client`). Two consequences:

1. `CADShark.CADSync.UI\CADShark.CADSync.UI.csproj` still has a
   `ProjectReference` to `..\CADShark.Common.DBManager\CADShark.Common.DBManager.csproj`,
   which no longer exists on disk (MSB9008).
2. The replacement `OpenManage.Client` API is **not a drop-in** for the old
   `CADShark.Common.DBManager` API consumed by
   `OpenManageAPI\AddObjects.cs` (old `OpenVaultApi`/`SearchRequest`/`Filter`
   vs new `OpenManageClient`/`SearchClient`/objects clients). Bridging the two
   requires a source-level client migration, which is **out of scope for the
   A1.1 build pass**.

Consequently the **full solution build and the AddIn production build do not
complete** from the current masters of all sibling repositories. This is a
documented blocker (status `A1.1-DEFERRED-CLIENT-MIGRATION`), **not** a
silently-passing build.

### ADDIN-BUILD-001: SOLIDWORKS interop layout

The accepted A1 baseline pins interop `HintPath`s for `CADShark.CADSync.AddIn`
and the test project to `..\References\2025\...`. The sibling projects
(`CADShark.CADSync.UI`, `CADShark.Common.Solidworks`) still use the legacy
root layout (`..\References\SolidWorks.Interop.sldworks.dll`, no `2025`
subfolder).

- `CADShark.Common.Solidworks` builds standalone on a machine that has the
  interop assemblies resolvable (verified: 0 warnings/errors), but its
  `HintPath` points at the root layout that no longer exists.
- `CADShark.CADSync.UI` fails reference resolution (MSB3245) for
  `SolidWorks.Interop.sldworks` and `SolidWorks.Interop.swconst` until its
  `HintPath`s are aligned to the `2025` layout.
- `CADShark.CADSync.UI` also references `stdole, Version=7.0.3300.0`
  (no `HintPath`); on the verified machine the assembly is present in the GAC
  but not in the .NET Framework reference-assembly folders, so MSBuild reports
  MSB3245 until it is provisioned/resolved.
- `CADShark.CADSync.UI` fails resource generation with MSB3822/MSB3823
  ("non-string resources") because its `.resx` files embed non-string values
  and the project does not opt into preserialized resource generation.

These are **sibling-repository configurations**, not defects of this
repository, and are corrected in the owning repositories.

## 4. Version pinning note

`CADShark.CADSync.AddIn.csproj` and the test project reference
`Microsoft.Extensions.DependencyInjection` 10.0.8 to match the AddIn/UI DI
composition baseline. Do not drift this version independently of CADSync.UI.

## 5. Build commands

Verified matrix (see Section 6 for `dotnet msbuild` vs `MSBuild.exe`):

1. Build the test project only (does not depend on the blocked sibling graph):

   ```powershell
   dotnet build CADShark.CADSync.AddIn.Tests\CADShark.CADSync.AddIn.Tests.csproj
   ```

2. Run the test suite:

   ```powershell
   dotnet test CADShark.CADSync.AddIn.Tests\CADShark.CADSync.AddIn.Tests.csproj
   ```

   Baseline: **43 tests passed** (as of A1.1).

3. Address the interop validation target in isolation:

   ```powershell
   dotnet msbuild CADShark.CADSync.AddIn.csproj -t:ValidateSolidWorksInteropReferences
   ```

4. Production build (BLOCKED as long as ADDIN-BUILD-002 is open):

   ```powershell
   dotnet msbuild CADShark.CADSync.AddIn.csproj -t:Build -p:Configuration=Debug
   ```

5. Full solution build (BLOCKED for the same reason):

   ```powershell
   dotnet msbuild CADShark.CADSync.AddIn.sln -t:Build -p:Configuration=Debug
   ```

## 6. How to not misreport a build

- A project that fails to compile must not be counted as passing.
- Unresolved-reference warnings are not acceptable substitutes for a build.
- Do not remove a required project just to get a green solution.
- Do not disable `WarningAsError` or skip resource generation to hide failures.
- `BuildProjectReferences=false` and artificial target bypasses are not used.

## 7. Dependency inventory

| Dependency | Owner | Required for | Resolution | Repo- or machine-owned | Status |
| --- | --- | --- | --- | --- | --- |
| SOLIDWORKS interop (sldworks/swconst/swpublished) | Proprietary SDK | AddIn compile; Tests compile; UI; Common.Solidworks | Provision under `..\References\2025\` | Machine/environment (not committed) | Verified present on dev machine |
| .NET Framework 4.8 reference assemblies | Microsoft | AddIn/UI/Common.Solidworks compile | Targeting pack | Machine | Verified present |
| .NET SDK (10.0.400 verified) | Microsoft | Tests build/run | Global SDK | Machine | Verified present |
| `Microsoft.Extensions.DependencyInjection` 10.0.8 | NuGet | AddIn, UI, Tests | PackageReference | Repo (critical version pin) | Resolved |
| `DevExpress.Win.TreeList` 25.2.7 | DevExpress, licensed | CADSync.UI | PackageReference | Repo reference / licensed machine | Not exercised (UI blocked earlier) |
| `Newtonsoft.Json` 13.0.4 | NuGet | CADSync.UI | PackageReference | Repo | Not exercised |
| `CADShark.Common.Solidworks` sibling | CADShark | UI; solution | `..\` project reference | Repo (must be checked out) | Standalone build PASS (0/0) |
| `CADShark.CADSync.UI` sibling | CADShark | AddIn; solution | `..\` project reference | Repo (must be checked out) | Build FAILED (see ADDIN-BUILD-002) |
| `CADShark.Common.DBManager` → `CADShark.OpenManage.Client` sibling | CADShark | UI (stale reference) | `..\` project reference | Repo (renamed project) | DEFERRED (A1.1-DEFERRED-CLIENT-MIGRATION) |

## 8. Recommendations

- Do **not** copy SOLIDWORKS interop binaries into this repository.
- Keep interop provisioning at the sibling `..\References\2025` folder; align
  sibling projects' `HintPath`s to that convention.
- Resolve ADDIN-BUILD-002 (client migration onto `OpenManage.Client`) before
  declaring production/solution builds possible.
- Do **not** re-add `CADShark.Common.DBManager` to the solution: the project
  file no longer exists under that name; the correct successor is the
  `OpenManage.Client` project in the renamed repo.