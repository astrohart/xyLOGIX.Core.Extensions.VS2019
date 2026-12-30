# xyLOGIX.Core.Extensions `module`

`xyLOGIX.Core.Extensions` provides extension methods and small helper libraries for C# 7.3 and .NET Framework 4.8. A caller can select a fallback value, format a string or update a Windows Forms control from a worker thread. Start with the [usage examples](#using-the-libraries), then follow the [class hierarchy](#class-hierarchy) to the implementation.

For a UI update, call `InvokeIfRequired` with the work that needs the control. The helper checks lifetime on the owning thread immediately before the callback. For a paint operation that must stay on the current thread, use [the control access checks](#winforms-utilities) instead.

## Contents

- [Important notice](#important-notice)
- [Target stack](#target-stack)
- [Solution overview](#solution-overview)
- [Using the libraries](#using-the-libraries)
- [Repository shape](#repository-shape)
- [Architecture and dependency direction](#architecture-and-dependency-direction)
- [Class hierarchy](#class-hierarchy)
  - [Control access and lifetime](#control-access-and-lifetime)
  - [Enum binding](#enum-binding)
  - [Text and articles](#text-and-articles)
  - [Other entry points](#other-entry-points)
- [Project guide](#project-guide)
- [API area guide](#api-area-guide)
- [Cross-cutting design conventions](#cross-cutting-design-conventions)
- [Build, packages, and generated documentation](#build-packages-and-generated-documentation)
- [Running tests](#running-tests)
- [Contributor workflow](#contributor-workflow)
- [Detailed API reference](#detailed-api-reference)
  - [WinForms utilities](#winforms-utilities)
- [Documentation links](#documentation-links)

## Important notice

This codebase is proprietary software. It is not MIT licensed.

Do not add MIT license text, MIT license references, or mandatory MIT-style source-file headers to this repository. Preserve existing file headers or above-namespace documentation if present, but do not introduce a new mandatory header standard.

[Back to TOC](#contents)

## Target stack

| Area | Technology |
|---|---|
| Language | C# 7.3 |
| Runtime | .NET Framework 4.8 |
| IDE | Visual Studio with the .NET Framework 4.8 targeting pack |
| Project format | Legacy MSBuild `.csproj` |
| NuGet style | `packages.config` |
| Logging | `xyLOGIX.Core.Debug`, log4net 3.6.0, PostSharp Diagnostics |
| AOP / threading | PostSharp 2024.1.6 |
| File system | AlphaFS 2.2.6 where already used |
| JSON | Newtonsoft.Json 13.0.4 where already used |
| Documentation | Vsxmd 1.4.6 |
| Tests | NUnit 4.3.2 |
| Strong naming support | StrongNamer 0.2.5 where present |

Do not convert these projects to SDK-style format, migrate to `PackageReference`, introduce nullable reference types, or use C# language features newer than C# 7.3 unless explicitly requested.

[Back to TOC](#contents)

## Solution overview

The `xyLOGIX.Core.Extensions` solution is a cohesive group of .NET Framework class libraries whose collective purpose is to augment the Base Class Library and Windows Forms with focused, defensive extension methods, action classes, and provider infrastructure.

The module emphasizes:

- Backward compatibility for public API consumers.
- Defensive validation before work is attempted.
- Safe default return values instead of avoidable exception propagation.
- Explicit logging through `xyLOGIX.Core.Debug.DebugUtils`.
- PostSharp logging, synchronization, and `[NotLogged]` usage.
- XML documentation that can be converted into Markdown documentation by Vsxmd.
- Clean dependency direction with no circular project references.
- Small, focused helpers rather than broad framework rewrites.

Most nontrivial non-`void` methods follow the local `result` variable pattern: initialize a safe default, validate eagerly, perform work inside a `try` block, log exceptions in `catch`, reset to a safe default if needed, and return `result`.

[Back to TOC](#contents)

## Using the libraries

Reference only the projects needed by the consuming code.

Common namespaces:

```csharp
using xyLOGIX.Core.Extensions;          // Core extension methods
using xyLOGIX.Core.Extensions.Actions;  // Prefer, Round
using xyLOGIX.Core.Extensions.Dynamic;  // DynamicPrefer
```

Examples:

```csharp
using xyLOGIX.Core.Extensions;

if (someGuid.IsZero()) return;

var text = "hello world".ToTitleCase();
var code = "value`with`ticks".AsCode();
```

```csharp
using xyLOGIX.Core.Extensions.Actions;

var port = Prefer.IntOverNull(commandLinePort, configuredPort);
var amount = Round.ToNearestCent(rawAmount);
```

```csharp
using xyLOGIX.Core.Extensions;

myLabel.InvokeIfRequired(() => { myLabel.Text = "Ready"; });
```

This call can block a worker until the UI thread handles the update. Keep the UI thread free to process messages. Avoid waiting there for a worker that needs to call back into the form. See [WinForms utilities](#winforms-utilities) for queued work and handle creation.

If consuming path-related helpers, ensure AlphaFS is available in the consuming project. If consuming projects are woven by PostSharp, align PostSharp package versions with this repository.

[Back to TOC](#contents)

## Repository shape

The [solution](xyLOGIX.Core.Extensions.sln) contains seven projects in this repository. Two other projects come from sibling repositories.

| Project | Responsibility |
|---|---|
| `xyLOGIX.Core.Extensions` | Primary extension-method library plus WinForms interfaces, helper types, validators, and utility classes. |
| `xyLOGIX.Core.Extensions.Actions` | Fluent static action classes such as `Prefer` and `Round`. |
| `xyLOGIX.Core.Extensions.Dynamic` | Dynamic-value helpers such as `DynamicPrefer`, isolated from the main library. |
| `xyLOGIX.Core.Extensions.Providers.Interfaces` | Provider contracts, currently including `IControlFormAssociationProvider`. |
| `xyLOGIX.Core.Extensions.Providers` | Provider implementations, currently including `ControlFormAssociationProvider`. |
| `xyLOGIX.Core.Extensions.Providers.Factories` | Factory accessors such as `GetControlFormAssociationProvider.SoleInstance()`. |
| `xyLOGIX.Core.Extensions.Tests` | NUnit tests for extension and action behavior. |

The solution also references external sibling repositories/projects, including:

- `xyLOGIX.Core.Debug`
- `xyLOGIX.Collections.Synchronized`

Keep `xyLOGIX.Core.Debug.VS2019` and `xyLOGIX.Collections.Synchronized.VS2019` beside this checkout for the project references to resolve.

[Back to TOC](#contents)

## Architecture and dependency direction

Each row lists the projects referenced directly by that library. Short names use the `xyLOGIX.Core.Extensions` prefix. The main library references provider contracts and obtains the provider through the factory.

| Project | Direct project references |
| --- | --- |
| `xyLOGIX.Core.Extensions` | `Providers.Interfaces`, `Providers.Factories`, `xyLOGIX.Core.Debug`, `xyLOGIX.Collections.Synchronized` |
| `Actions` | `xyLOGIX.Core.Debug` |
| `Dynamic` | `xyLOGIX.Core.Debug` |
| `Providers.Interfaces` | None |
| `Providers` | `Providers.Interfaces`, `xyLOGIX.Core.Debug` |
| `Providers.Factories` | `Providers.Interfaces`, `Providers` |
| `Tests` | `xyLOGIX.Core.Extensions`, `Actions` |

Before adding a dependency, check the direction of existing references.

| Rule | Detail |
|---|---|
| Avoid cycles | Before adding a project reference, verify the direct and transitive reference graph. |
| Keep provider contracts low-level | `Providers.Interfaces` defines contracts and must not depend on implementation projects. |
| Keep dynamic usage isolated | `xyLOGIX.Core.Extensions.Dynamic` contains dynamic-specific helpers so the main library does not accumulate avoidable DLR usage. |
| Keep actions independent | `xyLOGIX.Core.Extensions.Actions` does not depend on the main `Extensions` project. |
| Use factories for provider access | Consumers should use factory accessors rather than directly constructing provider implementations. |

[Back to TOC](#contents)

## Class hierarchy

★ marks a public entry point. Thin arrows point to code used by a caller. A dotted line pairs an accessor with the object it supplies. The diagrams use short roles with links to the declarations below each chart. Most helpers are independent static classes. Pick the family that matches the operation.

### Control access and lifetime

```mermaid
flowchart TB
    Form["★ Form checks"] --> Component["★ Lifetime checks"]
    Component -->|Dispatch| Control["★ Control access"]
    Control --> Factory["Provider accessor"]
    Factory -.- Provider["Form associations"]
    classDef default fill:#ebeeda,stroke:#889465,color:#1d2618
    classDef entry fill:#d5deb7,stroke:#68764c,color:#15200f,stroke-width:2px
    class Form,Component,Control entry
```

| Role | Declaration | Responsibility |
| --- | --- | --- |
| Form checks | [`FormExtensions`](xyLOGIX.Core.Extensions/FormExtensions.cs) | Adapts the lifetime check for `IForm` and protects queued work. |
| Lifetime checks | [`ComponentExtensions`](xyLOGIX.Core.Extensions/ComponentExtensions.cs) | Routes a component query to the owning thread when needed. |
| Control access | [`ControlExtensions`](xyLOGIX.Core.Extensions/ControlExtensions.cs) | Dispatches the operation and supports control-to-form lookups. |
| Provider accessor | [`GetControlFormAssociationProvider`](xyLOGIX.Core.Extensions.Providers.Factories/GetControlFormAssociationProvider.cs) | Returns the shared provider through [`IControlFormAssociationProvider`](xyLOGIX.Core.Extensions.Providers.Interfaces/IControlFormAssociationProvider.cs). |
| Form associations | [`ControlFormAssociationProvider`](xyLOGIX.Core.Extensions.Providers/ControlFormAssociationProvider.cs) | Associates a registered control with its parent form. |

A lifetime query dispatches an inspection. The dispatch helper never calls the public lifetime query in return. Once on the owner thread, both inspection and guarded callbacks can read the same disposal flags directly. Provider lookup is a separate path. See [WinForms utilities](#winforms-utilities) for the difference between checking a control and scheduling work.

[Back to TOC](#contents)

### Enum binding

```mermaid
flowchart TB
    Combo["★ Combo box binding"] --> Item["Bound item"]
    Item --> EnumText["Enum text"]
    classDef default fill:#ebeeda,stroke:#889465,color:#1d2618
    classDef entry fill:#d5deb7,stroke:#68764c,color:#15200f,stroke-width:2px
    class Combo entry
```

- **Combo box binding.** [`ComboBoxExtensions`](xyLOGIX.Core.Extensions/ComboBoxExtensions.cs) builds display items for the enum values.
- **Bound item.** [`EnumBoundComboBoxItem`](xyLOGIX.Core.Extensions/EnumBoundComboBoxItem.cs) stores the typed value and its description.
- **Enum text.** [`EnumExtensions`](xyLOGIX.Core.Extensions/EnumExtensions.cs) reads an available description or falls back to the enum text.

The separate [`BoundComboBox`](xyLOGIX.Core.Extensions/BoundComboBox.cs) control writes a changed selection back to its `SelectedItem` binding.

[Back to TOC](#contents)

### Text and articles

```mermaid
flowchart TB
    Text["★ String helpers"] --> Accessor["Validator accessor"]
    Accessor -.- Validator["Article validator"]
    classDef default fill:#ebeeda,stroke:#889465,color:#1d2618
    classDef entry fill:#d5deb7,stroke:#68764c,color:#15200f,stroke-width:2px
    class Text entry
```

- **String helpers.** [`StringExtensions`](xyLOGIX.Core.Extensions/StringExtensions.cs) requests a validator for operations that use a grammatical article.
- **Validator accessor.** [`GetLanguageArticleTypeValidator`](xyLOGIX.Core.Extensions/GetLanguageArticleTypeValidator.cs) returns the shared [`ILanguageArticleTypeValidator`](xyLOGIX.Core.Extensions/ILanguageArticleTypeValidator.cs).
- **Article validator.** [`LanguageArticleTypeValidator`](xyLOGIX.Core.Extensions/LanguageArticleTypeValidator.cs) checks for a defined value other than `Unknown`.

[Back to TOC](#contents)

### Other entry points

Find the class by the value or operation you are working with. Read the [API area guide](#api-area-guide) for examples.

| Area | Declarations |
| --- | --- |
| Text and files | [`CharExtensions`](xyLOGIX.Core.Extensions/CharExtensions.cs), [`StringArrayExtensions`](xyLOGIX.Core.Extensions/StringArrayExtensions.cs), [`MarkdownExtensions`](xyLOGIX.Core.Extensions/MarkdownExtensions.cs), [`PathnameExtensions`](xyLOGIX.Core.Extensions/PathnameExtensions.cs), [`Transform`](xyLOGIX.Core.Extensions/Transform.cs) |
| Collections | [`EnumerableExtensions`](xyLOGIX.Core.Extensions/EnumerableExtensions.cs), [`CollectionExtensions`](xyLOGIX.Core.Extensions/CollectionExtensions.cs), [`ListExtensions`](xyLOGIX.Core.Extensions/ListExtensions.cs), [`SetExtensions`](xyLOGIX.Core.Extensions/SetExtensions.cs), [`DictionaryExtensions`](xyLOGIX.Core.Extensions/DictionaryExtensions.cs) |
| Numbers | [`NumberExtensions`](xyLOGIX.Core.Extensions/NumberExtensions.cs), [`IntExtensions`](xyLOGIX.Core.Extensions/IntExtensions.cs), [`LongExtensions`](xyLOGIX.Core.Extensions/LongExtensions.cs), [`UInt32Extensions`](xyLOGIX.Core.Extensions/UInt32Extensions.cs), [`UnsignedIntExtensions`](xyLOGIX.Core.Extensions/UnsignedIntExtensions.cs), [`Calculate`](xyLOGIX.Core.Extensions/Calculate.cs) |
| Nullable values | [`NullableIntExtensions`](xyLOGIX.Core.Extensions/NullableIntExtensions.cs), [`NullableLongExtensions`](xyLOGIX.Core.Extensions/NullableLongExtensions.cs), [`NullableDecimalExtensions`](xyLOGIX.Core.Extensions/NullableDecimalExtensions.cs), [`NullableDoubleExtensions`](xyLOGIX.Core.Extensions/NullableDoubleExtensions.cs) |
| Dates and identifiers | [`DateTimeExtensions`](xyLOGIX.Core.Extensions/DateTimeExtensions.cs), [`DateTimeOffsetExtensions`](xyLOGIX.Core.Extensions/DateTimeOffsetExtensions.cs), [`GuidExtensions`](xyLOGIX.Core.Extensions/GuidExtensions.cs) |
| Conversion and inspection | [`ObjectExtensions`](xyLOGIX.Core.Extensions/ObjectExtensions.cs), [`TypeExtensions`](xyLOGIX.Core.Extensions/TypeExtensions.cs), [`ByteArrayExtensions`](xyLOGIX.Core.Extensions/ByteArrayExtensions.cs) |
| Additional control helpers | [`TextBoxExtensions`](xyLOGIX.Core.Extensions/TextBoxExtensions.cs), [`BindingManagerBaseExtensions`](xyLOGIX.Core.Extensions/BindingManagerBaseExtensions.cs), [`CheckedListBoxExtensions`](xyLOGIX.Core.Extensions/CheckedListBoxExtensions.cs), [`ToolStripMenuItemExtensions`](xyLOGIX.Core.Extensions/ToolStripMenuItemExtensions.cs) |
| Actions | [`Prefer`](xyLOGIX.Core.Extensions.Actions/Prefer.cs), [`Round`](xyLOGIX.Core.Extensions.Actions/Round.cs) |
| Dynamic values | [`DynamicPrefer`](xyLOGIX.Core.Extensions.Dynamic/DynamicPrefer.cs) |
| Test fixtures | [`NumberExtensionsTests`](xyLOGIX.Core.Extensions.Tests/NumberExtensionsTests.cs), [`PreferTests`](xyLOGIX.Core.Extensions.Tests/PreferTests.cs) |

<details>
<summary>Generated resource classes</summary>

Each project declares its own `Resources` class under `Properties`. Edit the associated `.resx` file when a resource needs to change.

- [`xyLOGIX.Core.Extensions.Properties.Resources`](xyLOGIX.Core.Extensions/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Actions.Properties.Resources`](xyLOGIX.Core.Extensions.Actions/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Dynamic.Properties.Resources`](xyLOGIX.Core.Extensions.Dynamic/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Providers.Properties.Resources`](xyLOGIX.Core.Extensions.Providers/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Providers.Factories.Properties.Resources`](xyLOGIX.Core.Extensions.Providers.Factories/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Providers.Interfaces.Properties.Resources`](xyLOGIX.Core.Extensions.Providers.Interfaces/Properties/Resources.Designer.cs)
- [`xyLOGIX.Core.Extensions.Tests.Properties.Resources`](xyLOGIX.Core.Extensions.Tests/Properties/Resources.Designer.cs)

</details>

[Back to TOC](#contents)

## Project guide

### `xyLOGIX.Core.Extensions`

This is the primary library. It contains:

- Static `*Extensions` classes for BCL, collection, path, markdown, enum, type, string, numeric, and WinForms types.
- WinForms interfaces such as `IForm`, `IControl`, `IUserControl`, `IScrollableControl`, `IComboBox`, `IListView`, and `ITextBox`.
- Helper types such as `BoundComboBox` and `EnumBoundComboBoxItem`.
- Enums and validators such as `LanguageArticleType`, `LanguageArticleTypeValidator`, and `ReplaceAnyOfOption`.
- Static helper/action-style classes such as `Calculate` and `Transform`.

When adding extension methods, place them in the extension class that matches the extended type. If no suitable class exists, create a public static `<Type>Extensions` class in the `xyLOGIX.Core.Extensions` namespace.

[Back to TOC](#contents)

### `xyLOGIX.Core.Extensions.Actions`

This project contains static action classes that are named as verbs and read fluently at call sites.

| Class | Purpose |
|---|---|
| `Prefer` | Merges nullable or optional input values with preferred fallback values. |
| `Round` | Performs rounding operations such as rounding decimal values to the nearest cent. |

The project intentionally stays independent from the main `Extensions` project.

[Back to TOC](#contents)

### `xyLOGIX.Core.Extensions.Dynamic`

This project contains dynamic-value helpers such as `DynamicPrefer`.

`dynamic` is isolated here so the main extension library does not acquire avoidable DLR-related behavior. Add dynamic-specific behavior here rather than to `xyLOGIX.Core.Extensions` unless the owner explicitly requests otherwise.

[Back to TOC](#contents)

### Provider projects

Use the provider contract to find the parent form without coupling callers to the implementation.

| Project | Role |
|---|---|
| `xyLOGIX.Core.Extensions.Providers.Interfaces` | Defines provider contracts such as `IControlFormAssociationProvider`. |
| `xyLOGIX.Core.Extensions.Providers` | Implements provider contracts, including singleton-style provider implementations. |
| `xyLOGIX.Core.Extensions.Providers.Factories` | Exposes fluent factory accessors such as `GetControlFormAssociationProvider.SoleInstance()`. |

`ControlFormAssociationProvider` tracks each control by reference, so two value-equal controls can belong to different forms. It refreshes descendant associations when a container moves and drops obsolete subscriptions on removal, disposal, handle loss or form closure. After detaching and reattaching an entire subtree, call `AssociateWithParentForm` again on its UI thread.

Register a child on its UI thread. While the registration exists, the provider also checks that thread when a handle is unavailable. A worker cannot replace or remove the entry. A first attachment still requires a known UI thread. A single `InvokeRequired` result cannot establish this during handle recreation.

[Back to TOC](#contents)

### `xyLOGIX.Core.Extensions.Tests`

This project contains NUnit tests for selected library behavior. Existing tests cover areas such as `Prefer` and `NumberExtensions`.

Add tests here when requested or when a change is risky enough to warrant coverage. Prefer focused fixtures corresponding to the concrete class or extension class under test.

[Back to TOC](#contents)

## API area guide

### Core extension classes

The main project contains extension classes including, but not limited to:

| Area | Representative class(es) | Purpose |
|---|---|---|
| Strings | `StringExtensions`, `StringArrayExtensions`, `MarkdownExtensions` | Case conversion, matching, replacement, Markdown formatting and pluralization. |
| Collections | `EnumerableExtensions`, `CollectionExtensions`, `ListExtensions`, `SetExtensions`, `DictionaryExtensions` | Null-safe enumeration, additions, lookups, snapshots, and collection helpers. |
| Numbers | `NumberExtensions`, `IntExtensions`, `LongExtensions`, nullable numeric extensions | Sign checks, zero checks, range checks, nullable numeric guards and conversions. |
| Dates | `DateTimeExtensions`, `DateTimeOffsetExtensions` | RFC 3339 formatting, sentence fragments and comparisons. |
| GUIDs | `GuidExtensions` | GUID formatting and Zero GUID detection. |
| Enums | `EnumExtensions`, validators | Description lookup and range validation. |
| Bytes | `ByteArrayExtensions` | Safe length and hexadecimal formatting. |
| Types | `TypeExtensions` | Reflection helpers and cached actual-type resolution. |
| Paths | `PathnameExtensions` | AlphaFS-backed path helpers. |
| WinForms | `ControlExtensions`, `FormExtensions`, `TextBoxExtensions`, `ComboBoxExtensions`, `CheckedListBoxExtensions`, `ToolStripMenuItemExtensions`, `BindingManagerBaseExtensions`, `ComponentExtensions` | UI-thread, lifetime, geometry, cue-banner, binding, and control helpers. |

[Back to TOC](#contents)

### Fluent action classes

`xyLOGIX.Core.Extensions.Actions` contains verb-named utility classes whose method names complete the phrase at the call site.

Examples:

```csharp
var port = Prefer.IntOverNull(userPort, configuredPort);
var amount = Round.ToNearestCent(rawAmount);
```

[Back to TOC](#contents)

### Dynamic helpers

`xyLOGIX.Core.Extensions.Dynamic` contains `DynamicPrefer`, which provides prefer-over-null semantics for `dynamic` values without adding DLR-oriented behavior to the main extension library.

[Back to TOC](#contents)

### Provider infrastructure

`ControlExtensions` uses the provider/factory trio to associate WinForms controls with parent forms while keeping dependency direction clean:

```csharp
using xyLOGIX.Core.Extensions;

// Associate the control on its UI thread once it belongs to a form.
control.AssociateWithParentForm();
var form = control.GetParentForm();
```

Consumers normally use the extension methods rather than calling the provider directly.

[Back to TOC](#contents)

## Cross-cutting design conventions

### Defensive programming

Methods should validate input values before they are used. Do not assume:

- Strings are nonblank.
- Paths exist.
- Collections contain useful values.
- Enum values are defined.
- WinForms controls are alive, undisposed, or handle-created.
- Numeric values, counts, sizes, or indexes are positive or in range.
- File-system operations succeed.
- Called helper methods return useful values.

Prefer guard clauses and early returns. Avoid deep nesting. Keep validation gates explicit when separate checks improve logging and control-flow clarity.

[Back to TOC](#contents)

### Result-variable pattern

Most value-returning methods use a `result` variable:

```csharp
public bool TryDoSomething(string value)
{
    var result = false;

    try
    {
        if (string.IsNullOrWhiteSpace(value)) return result;

        /* If we made it this far with no Exception(s) getting caught, then assume that the operation(s) succeeded. */
        result = true;
    }
    catch (Exception ex)
    {
        // dump all the exception info to the log
        DebugUtils.LogException(ex);

        result = false;
    }

    return result;
}
```

Match the surrounding method family when it uses a more specific variant of this pattern.

[Back to TOC](#contents)

### Logging and PostSharp

The projects use `xyLOGIX.Core.Debug.DebugUtils`, log4net, and PostSharp Diagnostics.

Common conventions:

- Use `DebugUtils.LogException(ex);` in exception paths.
- Place `// dump all the exception info to the log` immediately before exception logging.
- Use `*** SUCCESS ***`, `*** WARNING ***`, and `*** ERROR ***` consistently where surrounding code does so.
- Log final `Result = {result}` values where the surrounding method family does so.
- Avoid `GetType().Name` in log messages when the literal type name is known.
- Use `[Log(AttributeExclude = true)]` for static constructors and other members that should be excluded from automatic PostSharp logging.
- Do not apply `[Log(AttributeExclude = true)]` to enums or enum members.
- Do not regenerate `GlobalAspects.cs` unless explicitly requested.

[Back to TOC](#contents)

### `[NotLogged]` usage

Use `[NotLogged]` on method parameters that should not be captured by PostSharp logging, including complex reference types, `object`, delegates, WinForms controls and forms, collections, and structured value types such as `Guid` or `Rectangle`.

Use `[return: NotLogged]` on methods returning non-primitive or sensitive values.

Do not add `[return: NotLogged]` to properties solely because the property type is complex. The projects' `GlobalAspects.cs` files already exclude property getters and setters from logging.

[Back to TOC](#contents)

### XML documentation

XML documentation matters because Vsxmd turns it into project README files.

General expectations:

- Document public, internal, protected, and private code entities when generating or revising code.
- Preserve existing documentation unless behavior changes.
- Use fully qualified `<see cref="..." />` references when doing so is valid and does not create an inappropriate project reference or circular dependency.
- Use `<c>...</c>` for file names, attributes, code constructs, and conceptual type mentions that should not be cross-reference targets.
- Use `<see langword="null" />`, `<see langword="true" />`, and `<see langword="false" />` for C# keywords when referring to keyword values.
- Start new `<param>` tag contents with `(Required.)` or `(Optional.)`.
- Use `<paramref name="..." />` when referring to parameters.
- Use `<para />` between adjacent documentation sentences when multiline remarks are needed.
- Use accurate value-type and reference-type wording.

[Back to TOC](#contents)

### Collections, LINQ, and thread safety

Avoid materializing collections unless it is necessary for correctness, performance, or thread safety.

Avoid reading an `IEnumerable<T>` twice. When a snapshot is necessary, coordinate with writers during the copy or use the collection's supported snapshot operation. Calling `ToArray()` alone cannot synchronize access to a mutable collection.

Avoid LINQ extension methods in hot, multithreaded, or parallel-processing paths when an explicit loop provides safer control. LINQ is acceptable in ordinary non-thread-sensitive code when it improves clarity and matches the surrounding implementation.

[Back to TOC](#contents)

### General code style

- Use C# 7.3-compatible syntax only.
- Prefer `var`, `out var`, and compatible pattern matching where it matches surrounding code.
- Place fields and constants before properties that depend on them.
- Use auto-properties where possible.
- Decorate property getters and setters with `[DebuggerStepThrough]` when surrounding code does so.
- Do not use `#region` or `#endregion`.
- Avoid `++` and `--`; prefer `Interlocked.Increment` and `Interlocked.Decrement` when mutation must be atomic or thread-aware.
- Delete dead code when a refactor makes it obsolete, unless asked to preserve it.
- Do not regenerate `AssemblyInfo.cs` unless explicitly requested.

[Back to TOC](#contents)

## Build, packages, and generated documentation

This repository intentionally uses legacy project conventions.

When changing dependencies:

- Do not migrate to `PackageReference` unless explicitly requested.
- Do not update package versions as incidental cleanup.
- Keep `allowedVersions` ranges aligned with pinned package versions where already present.
- Keep `PostSharp.props`, `PostSharp.targets`, `NUnit.props`, and `Vsxmd.targets` imports intact.
- Do not add project references unless there is a clear requirement and no circular dependency risk.

The projects import Vsxmd targets and contain generated `README.md` files. When changing public XML documentation, ensure generated Markdown remains useful and conceptually aligned.

[Back to TOC](#contents)

## Running tests

Tests are located in `xyLOGIX.Core.Extensions.Tests`.

For .NET Framework 4.8 projects, Visual Studio Test Explorer or `vstest.console.exe` is usually the most reliable runner.

```shell
vstest.console.exe xyLOGIX.Core.Extensions.Tests\bin\Debug\xyLOGIX.Core.Extensions.Tests.dll /Framework:net48
```

If using a Developer Command Prompt or an environment with compatible .NET test tooling, `dotnet test` may also work:

```shell
dotnet test xyLOGIX.Core.Extensions.Tests\xyLOGIX.Core.Extensions.Tests.csproj
```

When adding or updating tests:

1. Put tests in `xyLOGIX.Core.Extensions.Tests` unless a new test project is explicitly requested.
2. Prefer focused fixtures corresponding to the concrete class or extension class under test.
3. Preserve existing NUnit style and naming patterns.
4. Use `Assert.That(...)` where the surrounding tests do.
5. Wrap test bodies in `try`/`catch` when following repository-wide test style.
6. Log exceptions and rethrow them; do not swallow test failures.

[Back to TOC](#contents)

## Contributor workflow

Before modifying existing code:

1. Read the target file.
2. Read nearby related files, especially interfaces, providers, factories, enums, validators, and tests.
3. If a class is `partial`, scan adjacent files for other parts of the same class.
4. Check the `.csproj` for compile inclusion and package/reference context.
5. Determine whether the requested change already exists.
6. Emit the smallest useful delta.

When generating code, use reference order: code that depends on nothing else first, then code that depends on it, and so forth. Within a class, place fields and constants before properties that use them.

For a brand-new Strategy Pattern family, define:

1. Strategy enum.
2. Strategy interface.
3. Abstract base class using the Template Method pattern.
4. Concrete strategy classes, one by one.
5. Factory for each concrete class when applicable.
6. Strategy factory.

[Back to TOC](#contents)

## Detailed API reference

### String utilities

**Class:** `StringExtensions`

`StringExtensions` is the largest class in the solution. It provides case conversion, title formatting, GUID detection, substring matching, replacement, pluralization, language-article selection, repetition, removal, and other string-manipulation helpers.

Representative methods include:

| Method | Purpose |
|---|---|
| `ToTitleCase` | Applies the current culture's title casing while preserving recognized acronyms. |
| `ContainsAnyOf` | Checks a string for one of the supplied candidates. |
| `IsValidLowercaseGuidWithNoBraces` | Accepts only a complete lowercase GUID in the hyphenated `D` format. Spaces, braces, extra text and a trailing newline fail the check. |
| `ReplaceAnyOf` | Replaces matching candidates in a string. |
| `RemoveTrailingBackslashes` | Removes backslashes at the end of a string. |
| `PluralizeWord` | Produces a plural form using the specified or current UI culture. |
| `PrependLanguageArticle` | Adds an article to the supplied text. |

[Back to TOC](#contents)

### Enumerable and collection utilities

**Classes:** `EnumerableExtensions`, `CollectionExtensions`, `ListExtensions`, `SetExtensions`, `DictionaryExtensions`

These classes provide null-safe collection checks, bulk additions, typed list searching, dictionary lookup helpers, set additions, and materialization into PostSharp-friendly collection types.

Representative methods include:

| Method | Purpose |
|---|---|
| `IsNullOrEmpty<T>` | Checks an `ICollection<T>` for null or zero items. |
| `ForEach<T>` | Iterates a sequence and applies an action. |
| `AnyAre<T>` | Tests non-null elements until a predicate matches. It copies collection inputs before calling the predicate and reads other sequences once. |
| `AddMultiple<T>` | Adds a parameter array of items to a collection. |
| `FindIndex<T>` | Looks for a match in a list. |
| `AddRange<T>` | Adds multiple elements to a list or set. |
| `AddDistinct<K, V>` | Adds or replaces the value for a nondefault key. A default key leaves the dictionary unchanged. |

`AnyEqual<T>` and `AnyEqualAnyOf<T>` stop at the first match, even when it occurs late in the sequence. They use the default equality comparer, including for null elements. The single-value `Except<T>` overload filters as the caller enumerates. It preserves the order and duplicates of the remaining items.

For an `IList<T>`, `RemoveRange(index, count)` removes consecutive elements starting at `index`. Adding a list to itself with `AddRange` uses the original contents once.

For collections that advertise synchronization, these helpers use the collection’s own `SyncRoot` for compound reads and edits. They release it before running your predicates or selectors. Coordinate writes to an ordinary mutable list yourself. To capture all entries of a `ConcurrentDictionary<TKey, TValue>` at one instant, call its instance `ToArray()` before passing the result to a helper.

The list overload of `TakeAllButLast` returns an independent copy. With `includeNulls: false`, it skips nulls even when the count is zero. The sequence overload holds one pending element, so it can stream the rest. `ToConcurrentDictionary` reads a one-shot source once. For duplicate keys, the last value wins.

[Back to TOC](#contents)

### Numeric utilities

**Classes:** `NumberExtensions`, `IntExtensions`, `LongExtensions`, nullable numeric extensions

Numeric helpers emphasize safe sign checks, zero checks, range checks, nullable value guards, and simple conversion behavior.

Representative methods include:

| Method | Purpose |
|---|---|
| `AsDecimal` | Converts a `double` to a `decimal` safely. |
| `FloorOf` | Applies a lower bound. For example, `(-3).FloorOf(0)` returns 0 and `(5).FloorOf(0)` returns 5. |
| `IsZero` | Checks whether a numeric value is zero. |
| `IsPositive` | Checks whether a numeric value is positive. |
| `IsNegative` | Checks whether a numeric value is negative. |
| `IsBetween` | Excludes both endpoints. Equal or reversed bounds yield `false`. |
| `IsIncludedInRange` | Includes both endpoints, so an interval with equal bounds accepts that single value. Reversed bounds yield `false`. |
| `IsNonzero` | Checks whether the supplied number differs from zero. |

[Back to TOC](#contents)

### Date, GUID, enum, byte, type, and Markdown utilities

| Area | Class | Purpose |
|---|---|---|
| Date/time | `DateTimeExtensions`, `DateTimeOffsetExtensions` | RFC 3339 formatting and readable sentence-part formatting. |
| GUID | `GuidExtensions` | GUID formatting and Zero GUID checks. |
| Enum | `EnumExtensions` | Description lookup and defined-value checks. |
| Byte arrays | `ByteArrayExtensions` | Safe length and hexadecimal formatting. |
| Reflection | `TypeExtensions` | Actual-type resolution, interface checks, nullable type checks, and caching. |
| Markdown | `MarkdownExtensions` | Inline code formatting, Markdown escaping and anchor generation. |

Use `ToRFC3339()` for interchange. It converts the instant to UTC and retains all seven fractional digits, as in `2026-12-29T22:05:02.7860000Z`. Use `ToSentencePart()` for local display. Supply a `DateTime` with an explicit kind. For an unspecified kind, the UTC conversion assumes local time and the local conversion assumes UTC.

`TruncateDecimalPlaces` drops digits toward zero. At two places, `-1.239m` becomes `-1.23m` and `1.230m` keeps its value. The supported precision is zero through 28 places.

[Back to TOC](#contents)

### WinForms utilities

Choose a check based on what the caller is about to do. A `Form` is an `IComponent`. A plain Windows Forms form therefore uses `ComponentExtensions.IsNullOrDisposed()`. A variable declared as `IForm` uses the existing `FormExtensions` overload.

| Call | Use it when |
| --- | --- |
| `control.IsNullOrDisposed()` | You need a lifetime check. A null, disposing, disposed or inaccessible control returns `true`. The check can marshal to the owner. |
| `control.IsUsable()` | A layout or paint operation should proceed immediately on the current UI thread. The check rejects a required thread switch and does not require a handle. |
| `control.IsUsable(requireHandle: true)` | You already run on the owner thread and need an existing handle to translate coordinates. This check never dispatches or creates a window. |
| `control.IsUsable(false, out var requiresMarshaling)` | You need to distinguish a known thread mismatch from other reasons to skip the operation. The output is `true` if Windows Forms, a previous dispatch or explicit owner capture identifies a different owner. |
| `control.TryCaptureOwner(out var requiresMarshaling)` | You are attaching a UI service on the owning thread. This records the owner when the control has a handle, without creating a window or dispatching. Before the first handle, success allows attachment but records no owner. |
| `control.IsUsableWithHandle()` | You need to verify that the current thread owns a live window. The first check can dispatch synchronously to establish ownership. |
| `control.InvokeIfRequired(...)` | You need to perform work on the owner thread. Both overloads check lifetime inside the dispatched operation. |
| `form.DoIfNotDisposed(...)` | You can defer work on an `IForm`. Even a first call from the UI thread can be queued. A verified owner with a handle can run the action immediately. The action checks lifetime at execution time. |

A lifetime result describes one instant. A form can close between a worker's check and the next line. Put the entire update inside the callback. The synchronous helper separates failure to dispatch from a valid `false` returned by the lifetime check.

If a control has no handle, an ancestor can still provide a route to its owning thread. When no route exists, `InvokeRequired` can be `false` even on a worker thread. Recreating a handle can also change the answer between reads. Use `IsUsable` for immediate work on the known UI thread. When you need the reason for a failed check, read `requiresMarshaling` from the same call. A value of `false` alone cannot establish ownership before the first handle or dispatch. Use `InvokeIfRequired` to run work from a worker thread.

The extensions remember the thread identified by a dispatched callback or explicit capture with a live handle. They keep that association by control identity across handle recreation and release it when the control is collected. Avoid holding a lock the UI thread needs while making a synchronous call.

A failed lifetime query means to skip the operation. It does not prove that the control was disposed. `DoIfDisposed` can run for a null reference, but skips a live form or an inspection it cannot safely dispatch.

| Class | Other entry points |
| --- | --- |
| `ControlExtensions` | Associate a control with a form and look up its parent form. |
| `FormExtensions` | On the UI thread, `CenterForm(screen)` includes the working area's origin and leaves `StartPosition` set to `Manual` so the form opens on the requested display. `ShowOnPrimaryMonitor()` selects the primary display. |
| `TextBoxExtensions` | Set a cue banner. |
| `ComboBoxExtensions` | Bind enum values or select the first item. |
| `CheckedListBoxExtensions` | Inspect checked items and check items by name. |
| `ToolStripMenuItemExtensions` | Find a named menu item. |
| `BindingManagerBaseExtensions` | Suspend two-way binding or update the bound object. |
| `ComponentExtensions` | Inspect the available disposal indicators of a component. |

[Back to TOC](#contents)

### Actions, dynamic helpers, and providers

| Class | Project | Purpose |
|---|---|---|
| `Prefer` | `xyLOGIX.Core.Extensions.Actions` | Selects user-supplied nullable values over preferred fallback values. |
| `Round` | `xyLOGIX.Core.Extensions.Actions` | Rounds decimal values using project-specific rules. |
| `Calculate` | `xyLOGIX.Core.Extensions` | Calculates deltas, fractional changes, and percent changes. |
| `Transform` | `xyLOGIX.Core.Extensions` | Converts PascalCase or CamelCase text to readable phrases. |
| `DynamicPrefer` | `xyLOGIX.Core.Extensions.Dynamic` | Provides prefer-over-null semantics for `dynamic` values. |
| `ControlFormAssociationProvider` | `xyLOGIX.Core.Extensions.Providers` | Tracks control-to-form associations as the control tree changes. |
| `GetControlFormAssociationProvider` | `xyLOGIX.Core.Extensions.Providers.Factories` | Returns the provider singleton through the factory layer. |

[Back to TOC](#contents)

## Documentation links

Per-project API documentation is generated from XML documentation by Vsxmd.

| Project | Documentation |
|---|---|
| `xyLOGIX.Core.Extensions` | [xyLOGIX.Core.Extensions/README.md](xyLOGIX.Core.Extensions/README.md) |
| `xyLOGIX.Core.Extensions.Actions` | [xyLOGIX.Core.Extensions.Actions/README.md](xyLOGIX.Core.Extensions.Actions/README.md) |
| `xyLOGIX.Core.Extensions.Dynamic` | [xyLOGIX.Core.Extensions.Dynamic/README.md](xyLOGIX.Core.Extensions.Dynamic/README.md) |
| `xyLOGIX.Core.Extensions.Providers.Interfaces` | [xyLOGIX.Core.Extensions.Providers.Interfaces/README.md](xyLOGIX.Core.Extensions.Providers.Interfaces/README.md) |
| `xyLOGIX.Core.Extensions.Providers` | [xyLOGIX.Core.Extensions.Providers/README.md](xyLOGIX.Core.Extensions.Providers/README.md) |
| `xyLOGIX.Core.Extensions.Providers.Factories` | [xyLOGIX.Core.Extensions.Providers.Factories/README.md](xyLOGIX.Core.Extensions.Providers.Factories/README.md) |
| `xyLOGIX.Core.Extensions.Tests` | [xyLOGIX.Core.Extensions.Tests/README.md](xyLOGIX.Core.Extensions.Tests/README.md) |

The GitHub repository for this solution is:

[https://github.com/astrohart/xyLOGIX.Core.Extensions.VS2019](https://github.com/astrohart/xyLOGIX.Core.Extensions.VS2019)

[Back to TOC](#contents)
