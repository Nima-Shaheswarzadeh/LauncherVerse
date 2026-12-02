<div align="center">

# 🌌 LauncherVerse

### One launcher. Your entire digital universe.

![Version](https://img.shields.io/badge/Version-1.1.1-blue?style=for-the-badge)
![Windows](https://img.shields.io/badge/Windows-0078D4?style=for-the-badge&logo=windows)
![Architecture](https://img.shields.io/badge/Architecture-x64-444444?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Pre--release-orange?style=for-the-badge)

<img src="https://github.com/user-attachments/assets/1acc45c4-9ccd-4952-84ee-49932c202c1c" width="100%" alt="LauncherVerse Banner">

**Your games. Your apps. Your rules.**

[Download](#-download) • [Features](#-features) • [Installation](#-installation) • [Development](#-development)

</div>

---

## 🌌 About LauncherVerse

LauncherVerse is a modern, customizable desktop launcher designed to bring your games, applications, utilities and system controls together in one unified Windows experience.

Built using C#, .NET 8 and WinUI 3, LauncherVerse combines Fluent Design aesthetics with practical functionality, giving users greater control over their digital workspace.

## ⚡ Features

| Feature | Description |
| --- | --- |
| 🎮 Game Library | Organize and launch your favorite games |
| 📦 Application Library | Manage desktop applications and utilities |
| 📌 Pinned Items | Quickly access favorite applications |
| 🖼️ Custom Icons | Personalize application icons |
| 📱 Android Space | Interface for external Android tools, including ADB and WSA |
| 🎛️ System Controls | Quick access to system control options |
| 🔊 Audio | System volume control |
| 📶 Connectivity | Wi-Fi and Bluetooth controls |
| 🌙 Focus | Do Not Disturb control option |
| 🎨 Personalization | Customize the interface and library layout |
| 🪟 Fluent Design | Mica and Acrylic background options |
| ✨ Animations | Optional smooth interface animations |
| 🌐 Localization | English and Persian language support |
| ↔️ RTL Layout | Right-to-left interface support |
| 🔠 Scaling | Adjustable interface and font sizes |

## 🎨 Personalization

Make LauncherVerse your own with:

- Mica and Acrylic background effects
- Poster card layout
- Compact grid layout
- Horizontal library layout
- Custom application icons
- Adjustable interface scaling
- Adjustable font size
- Optional interaction sounds
- Optional interface animations
- English and Persian localization

## 📱 Android Space

Android Space provides a dedicated interface for Android-related applications and tools.

- ADB configuration
- WSA tool integration options
- Android application organization
- Device status interface
- Quick-access tools

> [!NOTE]
> Android functionality depends on compatible external tools and environments. LauncherVerse is not a standalone Android emulator.

## 🛠️ Technology Stack

![C Sharp](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![WinUI](https://img.shields.io/badge/WinUI-3-0078D4?style=for-the-badge)
![Visual Studio](https://img.shields.io/badge/Visual_Studio-5C2D91?style=for-the-badge&logo=visualstudio)

| Component | Technology |
| --- | --- |
| Programming Language | C# |
| Runtime | .NET 8 |
| UI Framework | WinUI 3 |
| Design System | Fluent Design |
| UI Markup | XAML |
| Windows App Runtime | 1.8 |
| Distribution | MSI / MSIX |
| Current Version | 1.1.1 |
| Release Architecture | x64 |

## 📥 Download

Get the latest available release from the GitHub Releases page.

[![Download LauncherVerse](https://img.shields.io/badge/Download-LauncherVerse-0078D4?style=for-the-badge&logo=github)](../../releases)

| Package | Size | Description |
| --- | ---: | --- |
| MSI | 75.9 MiB | Traditional Windows installer |
| MSIX | 58.3 MiB | Modern Windows application package |
| CER | < 1 KiB | Publisher certificate |
| Source Code | — | Project source files |

## 💿 Installation

### Option 1 — MSI Installer

1. Download LauncherVerse-Setup-1.1.1-x64.msi.
2. Open the installer.
3. Follow the installation wizard.
4. Launch LauncherVerse.

### Option 2 — MSIX Package

1. Download LauncherVerse_1.1.1.0_x64.msix.
2. Ensure the required Windows App Runtime dependencies are available.
3. Verify the publisher certificate and package integrity.
4. Install the package using Windows App Installer.
5. Launch LauncherVerse.

> [!WARNING]
> The current MSI installer is unsigned. The MSIX signature has been verified on the development computer. Other systems may require publisher certificate trust. Only install packages and certificates obtained from a trusted source.

## 💻 System Requirements

| Requirement | Details |
| --- | --- |
| Operating System | Windows 10 / Windows 11 |
| Architecture | x64 for the current release |
| Minimum Platform Declared | Windows build 17763 |
| Windows App Runtime | 1.8 where required |
| Android Tools | Optional |

Actual minimum hardware requirements and full Windows compatibility are pending further testing.

## 📂 Project Structure

```text
LauncherVerse/
├── Assets/
├── Converters/
├── Models/
├── Services/
├── Views/
│   ├── HomePage.xaml
│   ├── LibraryPage.xaml
│   ├── AndroidSpacePage.xaml
│   └── SettingsPage.xaml
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── LauncherVerse.csproj
└── README.md
```

## 👨‍💻 Development

Suggested development environment:

- Visual Studio with Windows application development support
- .NET 8 SDK
- Windows SDK
- WinUI 3 / Windows App SDK development tools
- Git

Clone the repository if you have access:

```bash
git clone https://github.com/Nima-Shaheswarzadeh/LauncherVerse.git
cd LauncherVerse
```

Open LauncherVerse.csproj in Visual Studio, restore the required dependencies, select the appropriate architecture and build the project.

## 🚧 Development Status

LauncherVerse is currently available as a pre-release.

The following items are proposed priorities for future development.

- [x] Unified application and game library
- [x] Modern WinUI 3 interface
- [x] Interface personalization
- [x] English and Persian localization
- [x] Android Space interface
- [x] MSI and MSIX distribution
- [ ] Extended compatibility testing
- [ ] Production code signing
- [ ] Performance optimization
- [ ] Improved Android integration
- [ ] Automatic update system
- [ ] Stable public release

## 🐞 Bug Reports and Feedback

Found a bug or have an idea for LauncherVerse?

Please include:

- LauncherVerse version
- Windows version and build
- Steps to reproduce the issue
- Expected and actual behavior
- Screenshots or error messages, if available

[Report an issue](../../issues)

## 🤝 Contributing

Suggestions, feedback and improvement ideas are welcome.

Please discuss major changes with the project maintainer before submitting a pull request.

## 📜 License

Please refer to the repository's license information.

If no license has been published, contact the developer before redistributing, modifying or reusing the source code.

## 👤 Developer

**Nima.Sh**

Creator and developer of LauncherVerse.

[![GitHub](https://img.shields.io/badge/GitHub-Nima.Sh-181717?style=for-the-badge&logo=github)](https://github.com/Nima-Shaheswarzadeh)

---

<div align="center">

### 🌌 LauncherVerse

**More than a launcher. Your digital universe.**

Made with ❤️ and C#

</div>
