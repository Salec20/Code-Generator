# 🚀 ProjectLayeredApp

![.NET](https://img.shields.io/badge/.NET-Framework%204.7.2-blueviolet)
![Architecture](https://img.shields.io/badge/Architecture-Layered-blue)
![License](https://img.shields.io/badge/License-MIT-green)

A professional **Code Generator Suite** built with a clean **Layered Architecture**.  
This tool automates WinForms project scaffolding and database schema generation to accelerate development while enforcing architectural best practices.

---

## 📌 Project Overview

**ProjectLayeredApp** eliminates repetitive setup work by providing a unified dashboard that launches specialized generators.

Instead of manually creating project structures or database scripts, developers interact with visual tools that produce consistent, production-ready outputs.

### Goals

- ⚡ Faster development workflow  
- 📐 Architectural consistency  
- 🧠 Learning professional layered design  
- 🛠 Reduced manual boilerplate work  

---

# 💻 Generator Dashboard

The dashboard is the central hub that allows developers to choose which generator to run.

<p align="center">
  <img src="docs/main-dashboard-launcher.png" width="750" alt="Generator Dashboard">
</p>

### Dashboard Responsibilities

- Unified navigation between generators  
- Clean workflow entry point  
- Visual feedback and selection system  

---

# 🧩 WinForms Generator

Automatically scaffolds structured Windows Forms projects.

## WinForms UI Preview

<p align="center">
  <img src="docs/WinForms/UI-Preview.png" width="700" alt="WinForms Generator UI">
</p>

## Generated Output Example

<p align="center">
  <img src="docs/WinForms/generated-structure.png" width="700" alt="Generated WinForms Output">
</p>

### Capabilities

- Structured WinForms project layout  
- Ready-to-build Visual Studio solution  
- Organized UI file generation  

---

# 🗄 Database Generator

The database generator module is currently under active development.

Planned features:

- Visual schema designer  
- SQL Server script generation  
- POCO class generation  
- Constraint management  

---

## 🏗 Layered Architecture

The generator itself follows strict separation of concerns:

1. **UI Layer** — Windows Forms interface  
2. **Business Logic Layer** — validation & coordination  
3. **Code Generation Layer** — template engine  
4. **Infrastructure Layer** — file system operations  

---

## 🔁 Architecture Flow

```mermaid
graph LR
    UI[Presentation Layer] --> BLL[Business Logic]
    BLL --> CG[Code Generation]
    CG --> INF[Infrastructure]

    style UI fill:#0B0F2A,color:#fff
    style INF fill:#1a1a1a,color:#fff
```

---

## 📁 Project Structure

```
ProjectLayeredApp/
∣
⊢− 📁UI/
∣   ⊢− 📄Dashboard
∣   ⊢− 📄WinForms Generator
∣   ∟ 📄Database Generator (WIP)
∣
⊢− 📁BLL/
∣     ∟ 📄Services
⊢− 📁CodeGenerator/
∣     ∟ 📄Templates
⊢− 📁Infrastructure/
∣      ∟ 📄FileSystem
∟ docs/
    ∟ screenshots
```

---

## 🧰 Getting Started

### Requirements

- Windows 10 / 11  
- Visual Studio 2019+  
- .NET Framework 4.7.2  

---

### Installation

Clone repository:

```bash
git clone https://github.com/yourusername/ProjectLayeredApp.git
```

Open:

```
Code Generator.sln
```

Restore packages → Build → Run.

---

## 🎯 Roadmap

- Advanced SQL Server schema generation  
- 3-Tier architecture templates  
- Custom template engine expansion  

---

## 🤝 Contributing

```
git checkout -b feature/YourFeature
git commit -m "Add feature"
git push origin feature/YourFeature
```

Open a Pull Request.

---

## 📜 License

MIT License — see LICENSE file.

---

## ❤ Author

Built with passion by **Salec Mohamed-lamin**

---

> Automation + Architecture = Professional Development Workflow

