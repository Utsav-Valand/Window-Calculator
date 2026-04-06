# 🧮 Windows Forms Calculator

A clean, dark-themed **Windows Forms Calculator** built with **C# / .NET 6**.

## Features

- Basic arithmetic: `+` `−` `×` `÷`
- Decimal number support
- Division by zero protection
- Backspace & Clear
- Full **keyboard input** support
- Operator chaining (e.g. `2 + 3 * 4`)

## Project Structure

```
Calculator/
├── Calculator.csproj      ← Project file (.NET 6 WinForms)
├── Program.cs             ← Entry point
├── CalculatorEngine.cs    ← Pure arithmetic logic
└── MainForm.cs            ← UI layout + event handling
```

## How to Run

### Requirements
- [.NET 6 SDK or later](https://dotnet.microsoft.com/download) (Windows)

### Terminal
```bash
cd Calculator
dotnet run
```

### Visual Studio
Open `Calculator.csproj` → Press **F5**

## Keyboard Shortcuts

| Key | Action |
|---|---|
| `0`–`9`, Numpad | Digit |
| `+` `−` `*` `/` | Operator |
| `Shift+=` | `+` |
| `Shift+8` | `*` |
| `.` | Decimal |
| `Enter` | Equals |
| `Backspace` | Delete last digit |
| `Escape` | Clear all |
