# Quasar 🌀

![Unity Version](https://img.shields.io/badge/unity-2021.3%2B-blue.svg)
![License](https://img.shields.io/badge/license-MIT-green.svg)

**Quasar** is a modular framework and toolkit designed for building robust, scalable gameplay systems in Unity and pure C#. It prioritizes decoupled architecture through dependency injection and follows modern software engineering principles.

---

## 🏛 Architecture

The repository is organized into a modular structure where every component is an independent package with its own tests and assembly definitions:

- **Core/**: Contains foundation modules. These are often engine-independent (pure C#) and serve as the backbone for the rest of the project.
- **Features/**: Contains specific gameplay systems (e.g., Abilities, AI, Inventory) that build upon the Core modules.

---

## 📦 Key Modules

### 🔹 [Quasar DI](Core/DependencyInjection) (`com.quasar.dependencyinjection`)
A lightweight, high-performance **Dependency Injection** container.
- **Engine Independent**: Can be used in pure C# projects or within Unity.
- **Surgical**: Built to avoid heavy reflection where possible, focusing on robustness and simplicity.
- **Tested**: Includes a full suite of unit tests for container lifecycle and registration.

### 🔹 [Quasar Abilities](Features/AbilitiesService) (`com.quasar.abilitiesservice`) — ⚠️ **BETA**
A modular **Abilities & Effects** system for gameplay entities.
- **Status**: Currently in **Beta**. APIs are subject to change.
- **Decoupled**: Uses `Quasar DI` to handle its dependencies (Factories, Handlers, etc.).
- **Extensible**: Define custom Abilities, Effects, and Projectiles through interfaces (`IAbility`, `IEffect`).
- **Data-Driven**: Integrates with ScriptableObjects for easy configuration.

---

## 🛠 Installation

The recommended way to install Quasar modules is via **Unity Package Manager (UPM)** using the Git URL.

1. In Unity, open the **Package Manager** (`Window > Package Manager`).
2. Click the **+** button in the top-left corner and select **"Add package from git URL..."**.
3. Paste the URL for the specific module you want to install:

#### 🔹 Core: Dependency Injection
```text
https://github.com/Danielmontesgil/Quasar.git?path=/Core/DependencyInjection
```

#### 🔹 Feature: Abilities Service (Beta)
*(Requires Dependency Injection module)*
```text
https://github.com/Danielmontesgil/Quasar.git?path=/Features/AbilitiesService
```

---

## 🧪 Testing

Each module contains its own **Unity Test Runner** compatible tests.
To run tests:
1. Open Unity.
2. Go to `Window > General > Test Runner`.
3. Select the `PlayMode` or `EditMode` tab to find tests for each assembly (e.g., `Quasar.DependencyInjection.Tests`).

---

## 📜 License

Distributed under the **MIT License**. See `LICENSE` for more information.

Copyright (c) 2026 Daniel Montes Gil
