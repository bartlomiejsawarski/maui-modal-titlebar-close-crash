# .NET MAUI (Windows): crash when closing a window with a TitleBar while a modal page is open

Minimal reproduction. The app sets `Window.TitleBar` and pushes a modal page shortly after it starts. Closing the window while the modal is open crashes the app. All the relevant code is in [App.xaml.cs](App.xaml.cs).

## Steps

1. On Windows, with the .NET 10 SDK and the MAUI workload installed, run `dotnet run -c Release`.
2. Wait until the modal page is visible.
3. Close the window.

**Expected:** the app closes without an exception.

**Actual:** an unhandled `System.ArgumentException` is thrown and the process exits with `0xC000027B`.

To test another MAUI version: `dotnet run -c Release -p:MauiVersion=10.0.90`.

## Results

Measured with a variant of this app that switches between the cases below. 5 runs per case, Release, win-arm64, Windows 11 (build 26300.10251). The window was closed with `Process.CloseMainWindow()`.

| Window with a `TitleBar`, closed when | 10.0.90 | 10.0.130 |
|---|---|---|
| no modal was ever pushed | 0/5 crash | 0/5 crash |
| a modal was pushed and popped | 0/5 crash | 0/5 crash |
| a modal is open | **5/5 crash** | **5/5 crash** |
| a modal with a transparent background is open | **5/5 crash** | **5/5 crash** |

## Stack trace

```
System.ArgumentException: Value does not fall within the expected range.
   at WinRT.ExceptionHelpers.<ThrowExceptionForHR>g__Throw|38_0(Int32 hr)
   at ABI.Microsoft.UI.Input.IInputNonClientPointerSourceStaticsMethods.GetForWindowId(IObjectReference _obj, WindowId windowId)
   at Microsoft.Maui.Platform.WindowRootView.UpdateTitleBarContentSize()
   at ABI.System.EventHandlerMethods`2.Abi_Invoke(IntPtr thisPtr, Object sender, T args)
   at WinRT.GenericTypeInstantiations.Windows_Foundation_EventHandler_1_object.Do_Abi_Invoke(IntPtr thisPtr, IntPtr sender, IntPtr args)
```
