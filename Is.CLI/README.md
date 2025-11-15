# is — Developer Assistant CLI

**is**: a minimalistic, extensible developer assistant CLI designed for the **is/Cloud** ecosystem.  
It provides simple commands to inspect, build, automate, and deploy projects — from monorepos to cloud services — with a clear philosophy:

> **Do more with less.**  
> Short commands, predictable behaviors, and deep integration with modern .NET and cloud workflows.

---

## ✨ Features (current)

- **Tree view of solution structure**  
  `is tree` prints a clean, filtered view of `.sln`, `.csproj`, and `.cs` files.
- **Extensible command router**  
  Allows new commands like: `is cloud`, `is yoga`, `is doctor`, etc.
- **Global .NET tool**  
  Install once, use everywhere.

This is the first preview version (`0.1.x`), focused on core ergonomics and a minimal architecture.

---

## 🚀 Installation

### Install globally

```bash
dotnet tool install --global is.cli
```

After installation:

```bash
is help
```

---

## 🧭 Usage

### Show help

```bash
is help
```

### Print a clean tree of a repository

```bash
is tree
```

Or target a specific directory:

```bash
is tree ./apps/yoga
```

---

## 🧩 Philosophy

**is** follows three core principles:

### 1. Minimal surface area  
Commands should be short and predictable.

### 2. Convention over configuration  
The CLI understands common patterns used across **is/Cloud** repositories.

### 3. Grow with your ecosystem  
As your projects evolve, `is` grows with them.

---

## 🗺️ Roadmap

### Core commands
- `is info`
- `is doctor`
- `is build <project>`
- `is clean`

### Cloud automation
- `is cloud compose`
- `is cloud deploy`
- `is cloud secrets`

### Domain-specific
- `is yoga`
- `is maps`
- `is tenant`

### AI integration
- `is ai`
- `is ai review`
- `is ai gen`

---

## 🛠️ Development

```bash
dotnet build
dotnet run -- tree
dotnet pack -c Release
dotnet tool install --global is.cli --add-source ./bin/Release
```

---

## 🤝 Contributing

Contributions and ideas are welcome.

---

## 📄 License

MIT License  
Copyright (c) 2025 Martín
