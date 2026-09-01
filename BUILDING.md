# Building CADShark.CADSync.AddIn

This document captures the concrete build prerequisites and known limitations
for `CADShark.CADSync.AddIn` as of the Stabilization A1 pass. It does not
replace a future packaging/deployment architecture; it makes the current
checkout layout explicit and prevents silent build failures.

## 1. SOLIDWORKS interop prerequisite (required)

`CADShark.CADSync.AddIn.csproj` references three SOLIDWORKS interop assemblies by
relative path under the `References` folder **sibling to this repository**:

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
    SolidWorks.Interop.sldworks.dll
    SolidWorks.Interop.swconst.dll
    SolidWorks.Interop.swpublished.dll
  CADShark.CADSync.AddIn\
    CADShark.CADSync.AddIn.csproj
```

The build fails fast with a descriptive error if any of the three interop
assemblies is missing (see the `ValidateSolidWorksInteropReferences` MSBuild
target in `CADShark.CADSync.AddIn.csproj`).

The same interop references are required by `CADShark.CADSync.AddIn.Tests`
because it compiles the production command-configuration sources.

## 2. Sibling dependency repositories (required for full solution build)

The solution references these sibling repositories via relative project
references, so their checkouts must be placed as siblings of this repository:

- `..\CADShark.CADSync.UI\` (required by the AddIn project)
- `..\CADShark.Common.Solidworks\` (required by CADSync.UI)
- `..\CADShark.Common.DBManager\` (required by CADSync.UI and listed in the solution)

### Known limitation: CADShark.Common.DBManager renamed

The current `master` of the `CADShark.Common.DBManager` repository has been
renamed to `CADShark.OpenManage.Client` (`CADShark.OpenManage.Client.csproj`),
so `..\CADShark.Common.DBManager\CADShark.Common.DBManager.csproj` no longer
exists at that path. Consequently the **full solution does not build** from the
current masters of all sibling repositories.

Stabilization A1 does **not** migrate the AddIn/UI onto the new
`OpenManage.Client`; that is a separate later decision. Until the DBManager
rename is resolved in a follow-up, the solution-level build for
`CADShark.CADSync.AddIn` is **BLOCKED**. The `CADShark.CADSync.AddIn.csproj`
project itself does not reference DBManager directly; the dependency comes
through `CADShark.CADSync.UI`.

## 3. Recommendations

- Do **not** copy SOLIDWORKS interop binaries into this repository.
- Do **not** bind interop validation to a specific local drive; provisioning is
  by convention at the sibling `..\References` folder.
- Before attempting a solution build, ensure all three sibling repositories are
  present and their project paths resolve.
