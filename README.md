# ⚡ 2D Command Pattern Ability System (Unity)

A highly optimized, AAA-standard ability system for 2D Unity games. This project demonstrates how to decouple player input from ability execution using the **Command Pattern**, ensuring scalable, maintainable, and memory-efficient gameplay architecture.

## 🚀 Overview
In typical beginner projects, abilities are hardcoded directly into player scripts (e.g., `if (Input.GetKeyDown) CastSpell();`), leading to bloated "God Classes" and tightly coupled code. 

This architecture solves that by treating every ability as an independent **Command** object. Inputs merely send requests to an `AbilityQueue`, which processes them using a shared `AbilityContext`. This is the exact foundational architecture used for Input Buffering, Replay Systems, and Rollback Netcode in modern 2D games.

## 🧠 Design Patterns & Principles

* **The Command Pattern:** Abilities (`DashCommand`, `HealCommand`) encapsulate requests as objects, completely separating the *what* from the *how*.
* **The Flyweight Pattern (Zero-Allocation):** Commands are instantiated exactly once at startup and cached. Since they rely on an injected `AbilityContext` struct for dynamic data, they act statelessly, resulting in **zero Garbage Collection (GC) spikes** during gameplay.
* **Clean Architecture:** The core logic is written in pure C# and has absolutely zero dependency on Unity's `MonoBehaviour` lifecycle, making the abilities highly testable.
* **Undo/Redo Support:** The system includes a built-in history stack, allowing executed logic to be reversed (ideal for turn-based or tactical 2D games).

## 🏗️ Architecture Diagram

```mermaid
graph TD
    %% Subgraphs with strict ID and string labels
    subgraph UnityLayer ["Unity Layer"]
        AC["AbilityController.cs<br>(MonoBehaviour)"]
    end

    subgraph CoreLayer ["Core Layer (Pure C#)"]
        AQ["AbilityQueue.cs<br>(Invoker)"]
        Ctx["AbilityContext<br>(Data Struct)"]
        IC["IAbilityCommand<br>(Interface)"]
    end

    subgraph CommandsLayer ["Commands Layer (Pure C#)"]
        DC["DashCommand.cs<br>(2D Physics)"]
        HC["HealCommand.cs<br>(Pure Logic)"]
    end

    %% Execution Flow
    PlayerInput["Player Input"] -->|"Left Shift / Q"| AC
    AC -->|"Enqueues Cached Command"| AQ
    AQ -->|"Executes with Context"| IC
    
    DC -.->|"Implements"| IC
    HC -.->|"Implements"| IC
    
    IC -.->|"Reads Data From"| Ctx

    %% Styling
    classDef unity fill:#4b5363,stroke:#fff,stroke-width:2px,color:#fff
    classDef core fill:#2374ab,stroke:#fff,stroke-width:2px,color:#fff
    classDef cmd fill:#4caf50,stroke:#fff,stroke-width:2px,color:#fff

    class AC unity
    class AQ,Ctx,IC core
    class DC,HC cmd
