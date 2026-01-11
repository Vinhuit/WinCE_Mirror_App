# How to Compile UniversalMirror for WinCE

Since Windows CE is an older platform, you generally need an older environment to compile this code into an `.exe` file that your car can run.

## Requirements
*   **Visual Studio 2008 Professional** (The standard for WinCE development).
*   **Windows Mobile 6 SDK** or **Windows Embedded CE 6.0 SDK**.
*   **.NET Compact Framework 3.5**.

## Compilation Steps
1.  **Open Project**: Open `UniversalMirror.csproj` in Visual Studio 2008.
2.  **Select Target**: Change the target device from "Windows Mobile 6 Professional Emulator" to your specific SDK or "Windows CE Device".
3.  **Build**: Go to **Build** > **Build Solution** (or press F6).
4.  **Locate EXE**: The compiled file will be in `bin\Release\UniversalMirror.exe`.

## If you don't have Visual Studio 2008
You can ask a developer with "Legacy .NET experience" to compile this folder for you. The code is complete and ready to build.

## Installation on Head Unit
1.  Copy `UniversalMirror.exe` to your SD Card.
2.  Set your Navigation Path to point to this new `.exe`.
3.  Connect your phone via USB.
4.  Enable **USB Tethering** on your phone.
5.  Start the app on your car.
