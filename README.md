# ⚡ 2D Command Pattern Ability System (Unity)

![Unity](https://img.shields.io/badge/Unity-2021%2B-black)
![Pattern](https://img.shields.io/badge/Pattern-Command%20Pattern-blue)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-green)
![License](https://img.shields.io/badge/License-MIT-lightgrey)

A **highly optimized ability system architecture for 2D Unity games** demonstrating how to decouple player input from gameplay logic using the **Command Pattern**.

This system provides a scalable way to implement abilities such as:

* Dash
* Heal
* Attacks
* Skills
* Special moves

while maintaining **clean architecture, low coupling, and zero runtime allocations**.

---

# 🚀 Overview

In many beginner Unity projects, abilities are implemented directly inside player scripts:

```csharp
if (Input.GetKeyDown(KeyCode.Q))
{
    CastHeal();
}
```

This leads to:

* Bloated player scripts
* Hardcoded ability logic
* Tight coupling between input and gameplay systems

This project solves the problem using the **Command Pattern**.

Each ability is represented as an independent **Command object**, while input simply **requests execution** through an `AbilityQueue`.

This architecture is the foundation for advanced systems such as:

* Input buffering
* Replay systems
* Rollback netcode
* Turn-based command history

---

# 🧠 Design Patterns Used

## Command Pattern

Abilities encapsulate gameplay actions as objects.

Example commands:

* `DashCommand`
* `HealCommand`

Input does not execute gameplay logic directly.

Instead:

```
Input → AbilityController → AbilityQueue → Command.Execute()
```

Benefits:

* Decoupled input and gameplay logic
* Easier ability expansion
* Flexible command handling

---

## Flyweight Pattern (Zero Allocation)

Commands are instantiated **once at startup** and cached.

Dynamic data is passed using a lightweight struct:

```
AbilityContext
```

Commands therefore remain **stateless**, allowing them to be reused without creating new objects.

Benefits:

* No garbage collection spikes
* Improved performance stability
* Ideal for fast-paced gameplay

---

## Clean Architecture

Gameplay logic exists outside Unity’s MonoBehaviour lifecycle.

Layer separation:

```
Unity Layer  →  Input & Controllers
Core Layer   →  Ability Queue + Context
Commands     →  Gameplay logic
```

Benefits:

* Testable outside Unity
* Reusable gameplay logic
* Clear dependency boundaries

---

## Undo / Replay Support

Executed commands are stored in a **history stack**.

This enables features such as:

* Undo systems
* Replay systems
* Turn-based gameplay
* Debug replay tools

---

# 🏗️ Architecture Diagram

```mermaid
graph TD

subgraph UnityLayer ["Unity Layer"]
AC["AbilityController (MonoBehaviour)"]
end

subgraph CoreLayer ["Core Layer (Pure C#)"]
AQ["AbilityQueue (Invoker)"]
CTX["AbilityContext (Data Struct)"]
IC["IAbilityCommand (Interface)"]
end

subgraph CommandsLayer ["Commands Layer (Pure C#)"]
DC["DashCommand"]
HC["HealCommand"]
end

Input["Player Input"] --> AC
AC -->|Enqueue Command| AQ
AQ -->|Execute| IC

DC -->|Implements| IC
HC -->|Implements| IC

IC -->|Uses| CTX
```

---

# 🔄 Execution Flow

### 1️⃣ Player Input

The player presses an input key.

Example:

```
Left Shift → Dash
Q → Heal
```

---

### 2️⃣ Ability Controller

The `AbilityController` detects the input and **enqueues a command**.

Example:

```csharp
abilityQueue.Enqueue(dashCommand);
```

---

### 3️⃣ Ability Queue

The queue processes commands in order and executes them.

```
AbilityQueue → Execute(command, context)
```

---

### 4️⃣ Command Execution

Each command performs its gameplay logic using the shared context.

Example commands:

* `DashCommand`
* `HealCommand`

---

### 5️⃣ Gameplay Effect

Commands interact with gameplay systems through the context.

Examples:

* Apply movement impulse
* Restore health
* Trigger animations

---

# 📂 Example Project Structure

```
Assets/

Core/
  IAbilityCommand.cs
  AbilityQueue.cs
  AbilityContext.cs

Commands/
  DashCommand.cs
  HealCommand.cs

Unity/
  AbilityController.cs
```

---

# ⚡ Performance Considerations

This system is designed for **runtime stability and minimal allocations**.

### Cached Command Instances

Commands are created once during initialization.

```
DashCommand dashCommand = new DashCommand();
```

---

### Context Struct

Runtime data is passed using a lightweight struct.

```
AbilityContext
```

This prevents unnecessary heap allocations.

---

### No Runtime Instantiation

Abilities execute without:

* New object creation
* String lookups
* Dynamic component searching

---

# 🎯 Ideal Use Cases

This system works particularly well for:

* Action games
* Platformers
* Ability-based combat systems
* Fighting games
* Turn-based command systems
* Replay systems

---

# 📌 Requirements

* **Unity 2021+**
* C# 9+
* Assembly Definition support (recommended)

---

# 📄 License

MIT License.

---
