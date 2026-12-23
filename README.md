# C# Practice Projects

A collection of small C# examples and console applications for practicing the language and object-oriented programming. Projects are kept in separate folders so each exercise can be explored on its own. The repository includes both foundational topics and newer features such as primary constructors.

## Topics covered

- **Language fundamentals:** variables, dynamic typing, null values and null coalescing, type conversion, `is`/`as`/`typeof`/`sizeof`, boxing and unboxing, and string concatenation.
- **Control flow:** `if`/`else`, `else if`, `switch`, and `for`, `foreach`, `while`, and `do while` loops.
- **Types and data:** enums, fields, constants, `readonly` fields, arrays, jagged arrays, and nullable objects.
- **Methods and values:** method parameters including `ref`, `out`, and `in`, swapping values, and tuples.
- **Classes and object-oriented programming:** objects and references, static and instance members, properties, constructor overloading, copy constructors, primary constructors, and `init` properties.
- **OOP relationships and behavior:** inheritance, base-constructor order, abstract classes and methods, interfaces, multiple interfaces, and operator overloading.
- **Resource lifetime:** finalizers, `IDisposable`, and disposal examples.

## Project map

| Area | Folders / examples |
| --- | --- |
| Language and type fundamentals | Root-level `.cs` examples; `FirstProject` |
| Branching and loops | `ConditionalBranching`, `ConditionalLopping` |
| Fields, enums, properties, and methods | `Fields`, `EnumBasics`, `Publicproperty`, `MethodParameters`, `StaticAndNon-StaticMethods` |
| Classes, constructors, and object basics | `InstancesAndReferences`, `ConstructorOverloading`, `CopyConstructor`, `PrimaryConstructor`, `StaticAndNonstaticConstructor`, `StaticNonStatic` |
| Inheritance and abstraction | `InheritancePractice`, `InheritancePractice2`, `AbsClass_AbsMethods`, `Entity_Concept` |
| Interfaces and operator behavior | `InterfacePractice`, `OperatorOverloading` |
| Arrays | `jagged` |
| Resource cleanup | `DisposeProject`, `FinalizerProject`, `DestDemo1` |
| General OOP exercises | `OOPSProject`, `OOPSProject2`, `SecondProject` |

## Running an example

Most folders contain an independent `.csproj` (and often a `.slnx`). Run a project from the repository root with the .NET SDK installed:

```powershell
dotnet run --project <path-to-project.csproj>
```

For example:

```powershell
dotnet run --project PrimaryConstructor/PrimaryConstructor/PrimaryConstructor.csproj
```

The projects target different .NET versions; use an installed SDK compatible with the selected project's target framework. Build output folders such as `bin/` and `obj/` are excluded from source control.
