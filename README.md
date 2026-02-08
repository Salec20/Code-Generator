# Code Generator Pro

![.NET](https://img.shields.io/badge/.NET-Framework%204.7.2-blueviolet)
![Architecture](https://img.shields.io/badge/Architecture-4--Tier-blue)

Automates the creation of structured C# WinForms projects by generating clean, repeatable architecture scaffolding. This tool eliminates repetitive setup work while enforcing consistent project organization.

---

## Overview

**Code Generator Pro** is a desktop application that generates ready-to-use C# WinForms project structures following a layered architecture approach.

Instead of manually creating folders, classes, and boilerplate files, the generator builds a clean foundation instantly �� helping developers start faster with a maintainable structure.

The goal is to improve productivity, consistency, and architectural discipline when creating new projects.

---

## Architecture

The generator produces solutions organized using a **4-tier architecture**, promoting separation of concerns and maintainability.

Dependency flow:

```
UI ⇾ Business Logic ⇾ Code Generation ⇾ Infrastructure
```

### Architecture Diagram

```mermaid
graph LR
    UI[Presentation Layer] --> BLL[Business Logic]
    BLL --> CG[Code Generation]
    CG --> INF[Infrastructure]

    style UI fill:#0B0F2A,color:#fff
    style INF fill:#1a1a1a,color:#fff
```

### Layers

**Presentation Layer (UI)**  
Handles user interaction and application flow.

**Business Logic Layer (BLL)**  
Validates inputs and enforces application rules.

**Code Generation Layer**  
Processes templates and generates structured source files.

**Infrastructure Layer**  
Manages filesystem operations and project structure creation.

---

## What the Generator Creates

Example generated structure:

```
ProjectLayerdApp/
∣
⊢ 📁UI/
∣   ∟ 📄Forms
∣
⊢ 📁BLL/
∣   ∟ 📄Services
∣
⊢ 📁CodeGen/
∣   ∟ 📄Templates
∣
∟ 📁Infrastructure/
    ∟ 📄FileSystem
```

Each layer is scaffolded with starter classes to accelerate development while maintaining organization.

---

## Key Features

- Automated layered project scaffolding
- Input validation before generation
- Modular template system
- Desktop WinForms interface
- Consistent folder and naming structure
- Extensible architecture design

---

## UI Preview

<p align="center">
  <img src="docs/UI-Preview.png" width="400" alt="Main Window">
  <img src="docs/generated-structure.png" width="400" alt="Generated Structure">
</p>

Suggested screenshots:

- Main generator window  
- Generated folder structure  
- Example generated file  

---

## Why This Project Exists

Starting a new project often involves repetitive setup work − creating folders, organizing layers, and writing boilerplate classes.

This tool was built to:

- Reduce manual setup time
- Enforce architectural consistency
- Provide reusable project foundations
- Support learning structured software design

It reflects practical understanding of layered architecture and automation in desktop development.

---

## Technology Stack

- C# WinForms
- .NET Framework 4.7.2
- File System IO
- Template-driven code generation
- Layered architecture principles

---

## Roadmap

- SQL Server schema ⇢ model generation
- Optional 3-tier architecture support

---

## Installation & Usage

### Requirements

- Windows OS
- Visual Studio 2019 or later
- .NET Framework 4.7.2 Runtime

### Setup

Clone the repository:

```
git clone https://github.com/yourusername/Code-Generator-Pro.git
```

Open the solution:

```
Code Generator.sln
```

Restore dependencies and run:

```
F5
```

---

## Learning Value

This project demonstrates:

- Architectural thinking
- Automation design
- Layer separation
- Desktop UI implementation
- Template-driven code generation

It serves both as a productivity tool and a portfolio project showcasing structured engineering practices.

---

## License

MIT License

---

*Built and maintained ❤️ by Salec Mohamed-lamin*
