![Aspid.MVVMHeaderImage.png](Docs/docs/Images/Aspid.MVVMHeaderImage.png)
[![Unity](https://img.shields.io/badge/Unity_6.0%2B-000000?style=flat&logo=unity&logoColor=white&color=4fa35d)](https://assetstore.unity.com/packages/slug/298463)
[![Stable](https://img.shields.io/github/v/release/VPDPersonal/Aspid.MVVM?label=Stable&labelColor=254d2c&color=4fa35d)](https://github.com/VPDPersonal/Aspid.MVVM/releases)
[![Preview](https://img.shields.io/github/package-json/v/VPDPersonal/Aspid.MVVM/upm-preview?label=Preview&labelColor=4d4425&color=a3923d)](https://github.com/VPDPersonal/Aspid.MVVM/releases)
[![License](https://img.shields.io/github/license/VPDPersonal/Aspid.MVVM?label=License&labelColor=254d2c&color=4fa35d)](LICENSE)

# Introduction
$\color{#6aba7d}\large{\textbf{Aspid.MVVM is a high-performance MVVM framework}}$ for Unity, built on Source Generator, designed 
with a focus on simplicity, scalability, and clear separation of business logic from presentation.

The framework enables a clean architecture where the View, logic, and data are distinctly separated.
This allows programmers and designers to work in parallel without interfering with each other, enabling
teams to scale projects without descending into chaos.

---

### \[[Documentation](https://vpdpersonal.github.io/Aspid.MVVM/)\] \[[Unity Assets Store](https://assetstore.unity.com/packages/slug/298463)\] \[[Support](#support-the-project)\] \[[Get Started](#get-started)\]

---

## Source Code
### \[[Aspid.MVVM](https://github.com/VPDPersonal/Aspid.MVVM/tree/main)\] \[[Aspid.MVVM.Generators](https://github.com/VPDPersonal/Aspid.MVVM/tree/main/Roslyn/Aspid.MVVM.Generators)\]
### \[[Aspid.MVVM.Unity.Generators](https://github.com/VPDPersonal/Aspid.MVVM/tree/main/Roslyn/Aspid.MVVM.Unity.Generators)\] \[[Aspid.MVVM.Analyzers](https://github.com/VPDPersonal/Aspid.MVVM/tree/main/Roslyn/Aspid.MVVM.Analyzers)\]

### Working on the repository

Install the Unity version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) and
[.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) 10.0.300 or a later 10.0.3xx patch.
CI builds the shipped DLLs with 10.0.300. These tools are for contributors working on the full checkout.

Open the repository root in Unity and select your IDE in **Preferences → External Tools**.
Use **Assets → Open C# Project** to open the generated solution.
Unity includes the generators, analyzers and tests listed in [the Roslyn solution](Roslyn/Aspid.MVVM.Roslyn.slnx).

| IDE | Setup |
| --- | --- |
| Rider | Unity generates a local `.sln.DotSettings` to select a compatible SDK. Personal overrides take precedence. |
| Visual Studio 2026 | Install the **Game development with Unity** workload. |
| VS Code | Install Microsoft's **Unity** extension, which includes C# Dev Kit. |

For a custom SDK location, set `DOTNET_ROOT` before launching Unity Hub.
If package restore is disabled in your IDE, run `dotnet restore Roslyn/Aspid.MVVM.Roslyn.slnx` from the repository root.

---

## Integration

### Stable (recommended)

The current stable release is the recommended choice for production. Install it either way:

* **Unity Asset Store** — add it to your account from the
  [Asset Store page](https://assetstore.unity.com/packages/slug/298463), then import it through the
  Package Manager (*Window → Package Manager → My Assets*).
* **Releases page** — download the package from the
  [Releases](https://github.com/VPDPersonal/Aspid.MVVM/releases) page and import it into your project.

<details>
<summary><b>🧪 Preview (1.1.0) — install via UPM</b></summary>

<br>

The `1.1.0` line is published as a UPM package on the `upm-preview` branch and is installed through the
Unity Package Manager via Git URLs (*Window → Package Manager → + → Install package from git URL…*).
The release workflow publishes a branch containing only the package contents at its root, so no `?path=`
query is needed.

The unreleased 1.1 source requires Aspid.FastTools. Without it, MVVM assemblies are excluded from compilation. Use
**Install package from disk** with `Packages/tech.aspid.mvvm/package.json` to test it
on Unity **6000.0.53f1** or newer. Published preview tags retain their original dependency requirements.

Install the required FastTools package first: `https://github.com/VPDPersonal/Aspid.FastTools.git#upm-preview/1.0.0-rc.9`.

Optional source profiles:

- uGUI/TMP samples: `com.unity.ugui` 2.0.0 or the compatible version supplied by your Editor.
- Observable collections: `https://github.com/VPDPersonal/Aspid.Collections.git#upm/1.1.1`.
- Counter scenes also need `com.unity.inputsystem` 1.20.0 with Input System enabled.
- UI Toolkit: `com.unity.modules.uielements`; other binders follow their corresponding Unity modules.

See [Getting Started](Docs/docs/01-getting-started.md) for the minimal and Counter profiles.

**Aspid.MVVM** — preview channel:

```
https://github.com/VPDPersonal/Aspid.MVVM.git#upm-preview
```

The `upm-preview` branch always points to the latest **preview** release (beta, rc, …). To pin a specific
preview version, target its immutable per-release tag (see
[Releases](https://github.com/VPDPersonal/Aspid.MVVM/releases) for the list of available versions):

```
https://github.com/VPDPersonal/Aspid.MVVM.git#upm/1.1.0-beta.1
```

</details>

---

## ⚡️Key Features
### Data Binding
* $\color{#6aba7d}\large{\textbf{Aspid.MVVM}}$ supports four primary data binding modes between View and ViewModel:
* $\color{#6aba7d}\large{\textbf{OneWay}}$ – Automatically updates the View when the ViewModel changes.
* $\color{#6aba7d}\large{\textbf{TwoWay}}$ – Bidirectional synchronization between View and ViewModel.
* $\color{#6aba7d}\large{\textbf{OneTime}}$ – Sets the value once during initialization.
* $\color{#6aba7d}\large{\textbf{OneWayToSource}}$ – Updates the ViewModel when the View changes.

Binding modes can be easily specified:
* In the **View**: Directly via the Unity Inspector.
* In the **ViewModel**: Using attributes to restrict allowed binding modes.

$\color{#4fa35d}\large{\textbf{Bindings operate without reflection or boxing/unboxing, ensuring high performance.}}$

### ViewModel
With the built-in Source Generator, you can bind any data type:
* No need to inherit from specialized base classes.
* No wrappers or wrapped properties required.
* No boilerplate code, using attributes for configuration.

### Commands
A power command mechanism:
* Supports up to four parameters — simply select the desired signature.
* The `[RelayCommand]` attribute transforms a regular method into a command with `CanExecute` support.

### Observable Collections
A set of flexible, covariant observable collections:
* `ObservableList<T>`
* `ObservableDictionary<TKey, TValue>`
* `ObservableHasSet<T>`
* `ObservableStack<T>`
* `ObservableQueue<T>`

Features:
* Easy synchronization between two dependent collections.
* Support for filtering and sorting without modifying the source collection.

### StarterKit
A ready-to-use set of components for a quick start:
* $\color{#6aba7d}\large{\textbf{Binders}}$: Quickly connect to the desired component property.
* $\color{#6aba7d}\large{\textbf{Value Converters}}$: Transform values for display without altering the ViewModel.
* $\color{#6aba7d}\large{\textbf{List Components}}$: Including:
  * $\color{#6aba7d}\large{\textbf{Virtualized List}}$: Efficiently handles thousands of elements.
* $\color{#6aba7d}\large{\textbf{Dynamic ViewModel}}$: For simple structured data without writing a specialized ViewModel.
* $\color{#6aba7d}\large{\textbf{View Initialization Components}}$: Initialize Views by ViewModel via the Unity Inspector, with support for popular DI frameworks: Zenject, VContainer.

### Convenient Debugging:
* View and modify ViewModel state directly in the Unity Inspector, even for plain C# classes.
* `[BinderLog]` attribute for automatic logging of value changes.
* Clear visual errors in the editor for incorrect bindings.

### High Performance
$\color{#6aba7d}\large{\textbf{Aspid.MVVM}}$ is designed with performance in mind:
* No reflection in bindings.
* No boxing/unboxing when passing values.
* Minimized memory allocations.

### Extensibility
The framework is easily extensible:
* Create custom binders, converters, components, and more.
* Extend the framework to suit project needs without modifying its core.

### Cross-Platform Support
$\color{#6aba7d}\large{\textbf{Aspid.MVVM}}$ works on all Unity-supported platforms:
* PC, mobile devices, consoles.
* Create different Views for different platforms without changing the ViewModel or business logic.

---

## Who is Aspid.MVVM For?
### $\color{#6aba7d}\large{\textbf{Unity Developers}}$, who want to:
* Simplify maintenance of complex UI and other presentations.
* Improve code structure, avoiding "spaghetti code" in large projects.
* Achieve an architecture suitable for testing and extension.

### $\color{#6aba7d}\large{\textbf{Teams}}$, aiming to:
* Enable parallel work for designers and developers.
* Implement modular development and testing.
* Build scalable applications.

### $\color{#6aba7d}\large{\textbf{Projects}}$, where the following are critical:
* Flexibility in adapting to changing requirements.
* Robust architecture.
* High performance.

---

## Support the project

I develop Aspid.MVVM in my spare time. Your support helps me maintain the package and its documentation.

<p><a href="https://ko-fi.com/vpdaspid"><picture><source media="(max-width: 640px)" srcset="https://vpdpersonal.github.io/VPDPersonal/support/kofi-button.svg#stacked" width="100%" height="48" /><img src="https://vpdpersonal.github.io/VPDPersonal/support/kofi-button.svg" alt="Tip on Ko-fi" width="50%" height="48"></picture></a><a href="https://assetstore.unity.com/packages/slug/298463"><picture><source media="(max-width: 640px)" srcset="https://vpdpersonal.github.io/VPDPersonal/support/unity-asset-store-button.svg#stacked" width="100%" height="48" /><img src="https://vpdpersonal.github.io/VPDPersonal/support/unity-asset-store-button.svg" alt="Buy on the Unity Asset Store" width="50%" height="48"></picture></a></p>

---

# Get Started
Here are some helpful pages to quickly and easily get started with our product:

* [Getting Started](https://vpdpersonal.github.io/Aspid.MVVM/docs/getting-started)
* [Architecture](https://vpdpersonal.github.io/Aspid.MVVM/docs/architecture)
* [ViewModels](https://vpdpersonal.github.io/Aspid.MVVM/docs/viewmodels)
* [Views](https://vpdpersonal.github.io/Aspid.MVVM/docs/views)
* [Binders](https://vpdpersonal.github.io/Aspid.MVVM/docs/binders)
* [Commands](https://vpdpersonal.github.io/Aspid.MVVM/docs/commands)
* [Tutorials](https://vpdpersonal.github.io/Aspid.MVVM/tutorials/counter)

---

$\color{#4fa35d}\Huge{\textbf{Aspid.MVVM makes MVVM in Unity not only possible but also convenient.}}$

---
