# Black Screen

A small Windows app that displays a borderless black screen across the primary display.

## Use

- Run `BlackScreen.exe` to show the black screen.
- Press `Esc` or left-click anywhere to close the app.

The Windows cursor is hidden while the app is open and restored when it closes.

## Build from source

The app uses Windows Forms and can be compiled with the .NET Framework C# compiler included with Windows/.NET Framework developer tools:

```powershell
csc.exe /nologo /target:winexe /optimize+ /out:BlackScreen.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll BlackScreenApp.cs
```

## Release

Download the compiled Windows executable from the GitHub Releases section.
