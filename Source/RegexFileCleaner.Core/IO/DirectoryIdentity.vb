Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports Microsoft.Win32.SafeHandles

''' <summary>Resolves Windows directory aliases, including short names, before testing containment.</summary>
Friend Module DirectoryIdentity
    ''' <summary>Resolves a directory through its native handle on Windows.</summary>
    ''' <param name="directory">Directory whose identity is requested.</param>
    ''' <returns>The canonical directory path used for containment comparisons.</returns>
    '''
    ''' <exception cref="IOException"></exception>
    Friend Function Resolve(directory As String) As String
        Dim full As String = Path.GetFullPath(directory)
        If Path.DirectorySeparatorChar <> "\"c Then Return full.TrimEnd(Path.DirectorySeparatorChar)
        If full.Length > Path.GetPathRoot(full).Length Then full = full.TrimEnd(Path.DirectorySeparatorChar)
        Using handle As SafeFileHandle = NativeMethods.CreateFile(full, 0UI, 7UI, IntPtr.Zero, 3UI, &H2000000UI, IntPtr.Zero)
            If handle.IsInvalid Then Throw New IOException("Cannot open folder: " & full, New ComponentModel.Win32Exception(Marshal.GetLastWin32Error()))
            Dim buffer As New StringBuilder(32768)
            Dim count As UInteger = NativeMethods.GetFinalPathNameByHandle(handle, buffer, CUInt(buffer.Capacity), 0UI)
            If count = 0 OrElse count >= buffer.Capacity Then Throw New IOException("Cannot resolve folder: " & full)
            Return buffer.ToString().TrimEnd(Path.DirectorySeparatorChar)
        End Using
    End Function
End Module
