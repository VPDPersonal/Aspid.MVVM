# Nullable reference types

Never add `#nullable enable` to C# files under `Packages/tech.aspid.mvvm/Source/`.
The [compiler response file](Packages/tech.aspid.mvvm/Source/csc.rsp) already sets `-nullable:enable`.

# Repository layout

The repository root is the Unity project. The package lives in `Packages/tech.aspid.mvvm/`
and the standalone compiler solution lives in `Roslyn/Aspid.MVVM.Roslyn.slnx`.
Use these paths when applying the package and Roslyn rules in `.claude/asp-pr.md`.
