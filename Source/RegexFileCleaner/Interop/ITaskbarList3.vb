Imports System.Runtime.InteropServices

Namespace Global.RegexFileCleaner.Interop
    ' IUnknown, ITaskbarList and ITaskbarList2 precede the two progress slots.
    ''' <summary>Declares the shell taskbar interface through its progress slots in COM vtable order.</summary>
    <ComImport, Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface ITaskbarList3
        ''' <summary>Initializes the taskbar object before any tab or progress calls.</summary>
        Sub HrInit()
        ''' <summary>Registers a taskbar tab for the window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        Sub AddTab(hwnd As IntPtr)
        ''' <summary>Removes the window's taskbar tab.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        Sub DeleteTab(hwnd As IntPtr)
        ''' <summary>Activates the specified tab.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        Sub ActivateTab(hwnd As IntPtr)
        ''' <summary>Marks the alternate active taskbar tab.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        Sub SetActiveAlt(hwnd As IntPtr)
        ''' <summary>Updates the shell's full-screen status for the window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="fullscreen">Whether the window occupies the full screen.</param>
        Sub MarkFullscreenWindow(hwnd As IntPtr, <MarshalAs(UnmanagedType.Bool)> fullscreen As Boolean)
        ''' <summary>Reports completed work to the taskbar button.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="completed">Number of completed work units.</param>
        ''' <param name="total">Total number of work units.</param>
        Sub SetProgressValue(hwnd As IntPtr, completed As ULong, total As ULong)
        ''' <summary>Sets or clears the taskbar progress indicator.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="state">Taskbar progress state flag.</param>
        Sub SetProgressState(hwnd As IntPtr, state As Integer)
    End Interface
End Namespace
