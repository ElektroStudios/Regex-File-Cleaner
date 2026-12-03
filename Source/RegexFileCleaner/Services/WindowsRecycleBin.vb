Imports System.IO
Imports System.Runtime.InteropServices

Imports DevCase.Core.IO.FileSystem
Imports DevCase.Win32.Enums
Imports DevCase.Win32.Interfaces
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Services
    ''' <summary>Requests recycling through the Windows Shell and verifies the result for each file.</summary>
    Friend Module WindowsRecycleBin

        ''' <summary>Invokes the shell on its STA worker and allows recycling only.</summary>
        ''' <param name="path">File-system path to process.</param>
        ''' <param name="owner">Parent window for the operation.</param>
        ''' <returns>The verified Recycle Bin disposition.</returns>
        '''
        ''' <exception cref="IOException"></exception>
        Friend Function RecycleFile(path As String, owner As IWin32Window) As RemovalDisposition
            Dim sink As New DeleteProgressSink With {.TraceActionEnabled = False}
            Try
                Using operation As New FileOperation(sink, owner)
                    operation.OperationFlags = FileOperationFlags.AllowUndo Or FileOperationFlags.RecycleOnDelete Or
                        FileOperationFlags.NoErrorUI Or FileOperationFlags.EarlyFailure Or FileOperationFlags.Silent Or
                        FileOperationFlags.NoConfirmation
                    operation.QueueDelete(path)
                    Dim result As Integer = operation.PerformOperations()

                    If sink.Recycled Then Return RemovalDisposition.Recycled
                    If sink.Refused Then Throw New IOException("Windows did not offer recycling for this item.")
                    If sink.Failure.HasValue Then Throw DescribeResult("Recycling", sink.Failure.Value)
                    If result <> 0 Then Throw DescribeResult("Windows Shell", result)
                    Throw New IOException("Windows did not confirm that this item was moved to the Recycle Bin.")
                End Using
            Catch ex As COMException
                Throw New IOException(ex.Message, ex)
            End Try
        End Function

        ''' <summary>Creates an error message for the shell or per-file HRESULT.</summary>
        ''' <param name="source">Name of the operation reporting the error.</param>
        ''' <param name="result">HRESULT returned by the shell.</param>
        ''' <returns>An I/O exception containing the original HRESULT and available shell details.</returns>
        Private Function DescribeResult(source As String, result As Integer) As IOException
            Dim errorValue As Exception = Marshal.GetExceptionForHR(CInt(result))
            Dim detail As String = If(errorValue Is Nothing, "", $" {errorValue.Message}")
            Return New IOException($"{source} returned 0x{CInt(result):X8}.{detail}", errorValue)
        End Function

        ''' <summary>Captures the shell's per-file status and the presence of a Recycle Bin item.</summary>
        Private NotInheritable Class DeleteProgressSink
            Inherits FileOperationProgressSink

            ''' <summary>Records whether the shell produced a Recycle Bin item.</summary>
            Friend Recycled As Boolean
            ''' <summary>Records whether the shell declined safe recycling.</summary>
            Friend Refused As Boolean
            ''' <summary>Stores the per-item shell failure code.</summary>
            Friend Failure As Integer?

#Region " Constructors "

            ''' <summary>
            ''' Initializes a new instance of the <see cref="DeleteProgressSink"/> class.
            ''' </summary>
            Public Sub New()
            End Sub

#End Region

            ''' <summary>Vetoes an operation when the shell is not requesting recycling.</summary>
            ''' <param name="flags">Native operation flags.</param>
            ''' <param name="item">Snapshot of the entry being processed.</param>
            '''
            ''' <exception cref="COMException"></exception>
            Protected Overrides Sub PreDeleteItem(flags As TransferSourceFlags, item As IShellItem)
                If (flags And TransferSourceFlags.DeleteRecycleIfPossible) = 0 Then
                    Refused = True
                    Throw New COMException("The item cannot be recycled.", &H80004004)
                End If
            End Sub

            ''' <summary>Requires the shell to report a created Recycle Bin item.</summary>
            ''' <param name="flags">Native operation flags.</param>
            ''' <param name="item">Snapshot of the entry being processed.</param>
            ''' <param name="result">HRESULT returned by the shell.</param>
            ''' <param name="newlyCreated">Shell item returned by the operation.</param>
            Protected Overrides Sub PostDeleteItem(flags As TransferSourceFlags, item As IShellItem,
                                                   result As Integer, newlyCreated As IShellItem)
                If CInt(result) < 0 Then
                    Failure = result
                ElseIf newlyCreated IsNot Nothing Then
                    Recycled = True
                ElseIf result <> 0 Then
                    Failure = result
                End If
            End Sub
        End Class

        ''' <summary>Passes a UI-thread window handle to the shell without accessing form controls from the worker.</summary>
        Friend NotInheritable Class WindowOwner
            Implements IWin32Window

            ''' <summary>Stores the already-created handle.</summary>
            ''' <param name="handle">Native handle used by the operation.</param>
            Friend Sub New(handle As IntPtr)
                Me.Handle = handle
            End Sub

            ''' <summary>Gets the owner HWND.</summary>
            ''' <value>The owner window handle passed to the shell.</value>
            Public ReadOnly Property Handle As IntPtr Implements IWin32Window.Handle
        End Class
    End Module
End Namespace
