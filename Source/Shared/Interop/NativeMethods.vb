Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Text

#If DESKTOP_NATIVE Then
Imports DevCase.Win32.Interfaces
#End If

#If CORE_NATIVE Then
Imports Microsoft.Win32.SafeHandles
#End If

#If DESKTOP_NATIVE Then
Namespace Global.RegexFileCleaner.Interop
#Else
Namespace Interop
#End If
    ''' <summary>Groups the Windows entry points used by this assembly.</summary>
    Friend Module NativeMethods
#If CORE_NATIVE Then
        ''' <summary>Opens a Windows file-system object for directory identity checks.</summary>
        ''' <param name="path">File-system path to process.</param>
        ''' <param name="access">Requested file access mask.</param>
        ''' <param name="share">Allowed file sharing modes.</param>
        ''' <param name="security">Optional native security attributes pointer.</param>
        ''' <param name="disposition">Win32 file creation or opening mode.</param>
        ''' <param name="flags">Native operation flags.</param>
        ''' <param name="template">Optional template file handle.</param>
        ''' <returns>A caller-owned file handle, invalid on failure.</returns>
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True, ExactSpelling:=True, EntryPoint:="CreateFileW")>
        Friend Function CreateFile(path As String, access As UInteger, share As UInteger, security As IntPtr, disposition As UInteger,
                                    flags As UInteger, template As IntPtr) As SafeFileHandle
        End Function

        ''' <summary>Resolves the final path associated with an open handle.</summary>
        ''' <param name="handle">Open handle to the directory.</param>
        ''' <param name="path">Buffer receiving the resolved path.</param>
        ''' <param name="capacity">Output buffer capacity in UTF-16 characters.</param>
        ''' <param name="flags">Native operation flags.</param>
        ''' <returns>The path length or required buffer capacity in characters, or zero on failure.</returns>
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode, SetLastError:=True, ExactSpelling:=True, EntryPoint:="GetFinalPathNameByHandleW")>
        Friend Function GetFinalPathNameByHandle(handle As SafeFileHandle, path As StringBuilder, capacity As UInteger, flags As UInteger) As UInteger
        End Function

#End If
#If DESKTOP_NATIVE Then
        ''' <summary>Applies one attribute to the native window frame.</summary>
        ''' <param name="wnd">Window whose frame attribute is being changed.</param>
        ''' <param name="attribute">Desktop window attribute identifier.</param>
        ''' <param name="value">Attribute data passed by reference.</param>
        ''' <param name="size">Attribute value size in bytes.</param>
        ''' <returns>The HRESULT returned by the desktop window manager.</returns>
        <DllImport("dwmapi.dll", ExactSpelling:=True)>
        Friend Function DwmSetWindowAttribute(wnd As IntPtr, attribute As Integer, ByRef value As Integer, size As Integer) As Integer
        End Function

        ''' <summary>Retrieves the active window for the calling thread.</summary>
        ''' <returns>The calling thread's active window handle, or zero if none is active.</returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Friend Function GetActiveWindow() As IntPtr
        End Function

        ''' <summary>Dispatches a synchronous message to a window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="message">Numeric window message identifier.</param>
        ''' <param name="wParam">Message-specific first argument.</param>
        ''' <param name="lParam">Message-specific second argument.</param>
        ''' <returns>The result returned by the target window procedure.</returns>
        <DllImport("user32.dll", EntryPoint:="SendMessageW", ExactSpelling:=True)>
        Friend Function SendMessage(hwnd As IntPtr, message As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function

        ''' <summary>Invalidates or repaints the requested area of a window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="rect">Optional update rectangle pointer.</param>
        ''' <param name="region">Optional update region handle.</param>
        ''' <param name="flags">Native operation flags.</param>
        ''' <returns>True if Windows accepted the redraw request.</returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Friend Function RedrawWindow(hwnd As IntPtr, rect As IntPtr, region As IntPtr, flags As UInteger) As Boolean
        End Function

        ''' <summary>Releases an owned native icon handle.</summary>
        ''' <param name="handle">Owned HICON obtained from the rendered bitmap.</param>
        ''' <returns>True if the native icon was destroyed.</returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Friend Function DestroyIcon(handle As IntPtr) As Boolean
        End Function

        ''' <summary>Registers the shell notification name for use across processes.</summary>
        ''' <param name="name">Unique message name shared with the shell.</param>
        ''' <returns>The system-wide message identifier, or zero on failure.</returns>
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Friend Function RegisterWindowMessage(name As String) As Integer
        End Function

        ''' <summary>Retrieves the last dequeued message timestamp.</summary>
        ''' <returns>The timestamp of the last message retrieved by the calling thread, in milliseconds.</returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Friend Function GetMessageTime() As Integer
        End Function

        ''' <summary>Compares two Unicode strings using Windows numeric ordering.</summary>
        ''' <param name="left">Left comparison operand.</param>
        ''' <param name="right">Right comparison operand.</param>
        ''' <returns>A negative, zero or positive value indicating natural Windows sort order.</returns>
        <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True)>
        Friend Function StrCmpLogicalW(left As String, right As String) As Integer
        End Function

        ''' <summary>
        ''' Creates and initializes a Shell item object from a parsing name.
        ''' </summary>
        '''
        ''' <remarks>
        ''' <see href="https://docs.microsoft.com/en-us/windows/desktop/api/shobjidl_core/nf-shobjidl_core-shcreateitemfromparsingname"/>
        ''' </remarks>
        '''
        ''' <param name="path">
        ''' A display name.
        ''' </param>
        '''
        ''' <param name="pbc">
        ''' Optional. A pointer to a bind context used to pass parameters as inputs and outputs to the parsing function. 
        ''' <para></para>
        ''' These passed parameters are often specific to the data source and are documented by the data source owners. 
        ''' <para></para>
        ''' For example, the file system data source accepts the name being parsed (as a "Win32FindDataW" structure), 
        ''' using the STR_FILE_SYS_BIND_DATA bind context parameter.
        ''' </param>
        ''' 
        ''' <param name="refIID">
        ''' A reference to the IID of the interface to retrieve through ppv, typically IID_IShellItem or IID_IShellItem2.
        ''' </param>
        ''' 
        ''' <param name="refShellItem">
        ''' When this method returns successfully, contains the interface pointer requested in <paramref name="refIID"/>. 
        ''' This is typically <see cref="IShellItem"/> or IShellItem2.
        ''' </param>
        '''
        ''' <returns>
        ''' If this function succeeds, it returns "HResult.S_OK". 
        ''' Otherwise, it returns an "HResult" error code.
        ''' </returns>
        <DllImport("shell32.dll", SetLastError:=False, ExactSpelling:=True, CharSet:=CharSet.Auto, BestFitMapping:=False, ThrowOnUnmappableChar:=True)>
        Public Function SHCreateItemFromParsingName(path As String,
                                                           pbc As IntPtr,
                                                           ByRef refIID As Guid,
                      <MarshalAs(UnmanagedType.Interface)> ByRef refShellItem As IShellItem
        ) As Integer ' HResult
        End Function

#End If
#If TEST_NATIVE Then
        ''' <summary>Checks whether a captured GDI object is still live.</summary>
        ''' <param name="handle">Borrowed handle observed by the test.</param>
        ''' <returns>The GDI object type, or zero for an invalid handle.</returns>
        <DllImport("gdi32.dll", ExactSpelling:=True)>
        Friend Function GetObjectType(handle As IntPtr) As UInteger
        End Function

        ''' <summary>Checks whether the supplied native window still exists.</summary>
        ''' <param name="hwnd">Window handle retained before disposal.</param>
        ''' <returns>True while Windows still recognizes the handle.</returns>
        <DllImport("user32.dll", ExactSpelling:=True)>
        Friend Function IsWindow(hwnd As IntPtr) As Boolean
        End Function

        ''' <summary>Queries the current per-process GDI or USER resource count.</summary>
        ''' <param name="process">Handle of the process whose resources are counted.</param>
        ''' <param name="kind">Resource category, zero for GDI or one for USER.</param>
        ''' <returns>The number of GUI objects of the requested kind owned by the process.</returns>
        <DllImport("user32.dll", SetLastError:=True)>
        Friend Function GetGuiResources(process As IntPtr, kind As UInteger) As UInteger
        End Function

#End If
    End Module
End Namespace
