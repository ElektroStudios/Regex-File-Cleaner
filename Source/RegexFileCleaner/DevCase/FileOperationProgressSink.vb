
#Region " Usage Examples "

' Public NotInheritable Class Form1 : Inherits Form
' 
'     Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
' 
'         ' Instance the file operation progress callback class.
'         Dim fsOperationProgress As New CustomFileOperationProgress() With {.TraceActionEnabled = False}
' 
'         Dim fsOperation As New FileOperation(fsOperationProgress, DirectCast(Me, IWin32Window)) With {
'             .OperationFlags = FileOperationFlags.AddUndoRecord Or
'                               FileOperationFlags.NoConfirmMakeDir Or
'                               FileOperationFlags.RecycleOnDelete Or
'                               FileOperationFlags.RenameCollision Or
'                               FileOperationFlags.PreserveFileExtensions
'         }
' 
'         ' Declare and create the test source directory.
'         Dim srcDir As New DirectoryInfo("C:\Test_Source_Directory")
'         srcDir.Create()
' 
'         ' Queue a copy of test directory into its own directory.
'         fsOperation.QueueCopy(srcDir)
' 
'         ' Queue a copy of test directory the temp directory.
'         fsOperation.QueueCopy(srcDir, New DirectoryInfo(Path.GetTempPath), "NewDirName")
' 
'         ' Perform the queued copy operations.
'         Dim result As Integer = fsOperation.PerformOperations()
'         If result <> HResult.S_OK Then
'             Throw Marshal.GetExceptionForHR(result)
'         End If
' 
'     End Sub
' 
' End Class
' 
' Friend Class CustomFileOperationProgress : Inherits FileOperationProgressSink
' 
'     Protected Overrides Sub StartOperations()
'         ' MyBase.StartOperations()
'         Console.WriteLine("Operation Started.")
'     End Sub
' 
'     Protected Overrides Sub FinishOperations(result As Integer)
'         ' MyBase.FinishOperations(result)
'         Console.WriteLine($"Operation Finished ({Me.LastResult.Value})")
'     End Sub
' 
'     Protected Overrides Sub UpdateProgress(workTotal As UInteger, workSoFar As UInteger)
'         ' MyBase.UpdateProgress(workTotal, workSoFar)
'         If workSoFar <> 0 Then
'             Debug.WriteLine($"Operation Progress: {workSoFar / workTotal * 100:0.00}% ( {workSoFar}/{workTotal} )")
'         End If
'     End Sub
' 
' End Class

#End Region

#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices

Imports DevCase.Win32.Enums
Imports DevCase.Win32.Interfaces

#End Region

#Region " FileOperationProgressSink "

' ReSharper disable once CheckNamespace

Namespace DevCase.Core.IO.FileSystem

    ''' <summary>
    ''' Exposes methods that provide a rich notification system used by callers of <see cref="FileOperation"/> 
    ''' to monitor the details of the operations they are performing through that class.
    ''' <para></para>
    ''' You can inherit all members of this class to personalize progress report.
    ''' </summary>
    '''
    ''' <example> This is a code example.
    ''' <code language="VB.NET">
    ''' Public NotInheritable Class Form1 : Inherits Form
    ''' 
    '''     Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
    ''' 
    '''         ' Instance the file operation progress callback class.
    '''         Dim fsOperationProgress As New CustomFileOperationProgress() With {.TraceActionEnabled = False}
    ''' 
    '''         Dim fsOperation As New FileOperation(fsOperationProgress, DirectCast(Me, IWin32Window)) With {
    '''             .OperationFlags = FileOperationFlags.AddUndoRecord Or
    '''                               FileOperationFlags.NoConfirmMakeDir Or
    '''                               FileOperationFlags.RecycleOnDelete Or
    '''                               FileOperationFlags.RenameCollision Or
    '''                               FileOperationFlags.PreserveFileExtensions
    '''         }
    ''' 
    '''         ' Declare and create the test source directory.
    '''         Dim srcDir As New DirectoryInfo("C:\Test_Source_Directory")
    '''         srcDir.Create()
    ''' 
    '''         ' Queue a copy of test directory into its own directory.
    '''         fsOperation.QueueCopy(srcDir)
    ''' 
    '''         ' Queue a copy of test directory the temp directory.
    '''         fsOperation.QueueCopy(srcDir, New DirectoryInfo(Path.GetTempPath), "NewDirName")
    ''' 
    '''         ' Perform the queued copy operations.
    '''         Dim result As Integer = fsOperation.PerformOperations()
    '''         If result &lt;&gt; HResult.S_OK Then
    '''             Throw Marshal.GetExceptionForHR(result)
    '''         End If
    ''' 
    '''     End Sub
    ''' 
    ''' End Class
    ''' 
    ''' Friend Class CustomFileOperationProgress : Inherits FileOperationProgressSink
    ''' 
    '''     Protected Overrides Sub StartOperations()
    '''         ' MyBase.StartOperations()
    '''         Console.WriteLine("Operation Started.")
    '''     End Sub
    ''' 
    '''     Protected Overrides Sub FinishOperations(result As Integer)
    '''         ' MyBase.FinishOperations(result)
    '''         Console.WriteLine($"Operation Finished ({Me.LastResult.Value})")
    '''     End Sub
    ''' 
    '''     Protected Overrides Sub UpdateProgress(workTotal As UInteger, workSoFar As UInteger)
    '''         ' MyBase.UpdateProgress(workTotal, workSoFar)
    '''         If workSoFar &lt;&gt; 0 Then
    '''             Debug.WriteLine($"Operation Progress: {workSoFar / workTotal * 100:0.00}% ( {workSoFar}/{workTotal} )")
    '''         End If
    '''     End Sub
    ''' 
    ''' End Class
    ''' </code>
    ''' </example>
    '''
    ''' <remarks>
    ''' <see href="https://docs.microsoft.com/en-us/windows/win32/api/shobjidl_core/nn-shobjidl_core-ifileoperationprogresssink"/>
    ''' <para></para>
    ''' <see href="https://github.com/martin-holy/PictureManager/tree/master/PictureManagerWPF/ShellStuff"/>
    ''' </remarks>
    Public Class FileOperationProgressSink : Implements IFileOperationProgressSink

#Region " Properties "

        ''' <summary>
        ''' Gets or sets a value indicating whether to trace the execution of the current file operation.
        ''' <para></para>
        ''' If enabled, every method will make a call to <see cref="FileOperationProgressSink.TraceAction"/> method on execution.
        ''' <para></para>
        ''' This is for debugging purposes only.
        ''' </summary>
        Public Property TraceActionEnabled As Boolean = True

        ''' <summary>
        ''' Gets a value indicating the result of the last performed file operation.
        ''' </summary>
        Public ReadOnly Property LastResult As KeyValuePair(Of String, Integer)
            Get
                Return Me.lastResult_
            End Get
        End Property

        ''' <summary>
        ''' A value indicating the result of the last performed file operation.
        ''' </summary>
        Private lastResult_ As KeyValuePair(Of String, Integer)

#End Region

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="FileOperationProgressSink"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

#Region " IFileOperationProgressSink Implementation "

        ''' <summary>
        ''' Performs caller-implemented actions before any specific file operations are performed.
        ''' </summary>
        Protected Overridable Sub StartOperations() Implements IFileOperationProgressSink.StartOperations
            If Me.TraceActionEnabled Then
                TraceAction(Nothing, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("StartOperations", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the last operation performed by the 
        ''' call to <see cref="FileOperation"/> is complete.
        ''' </summary>
        '''
        ''' <param name="result">
        ''' The result of the actual operation, such as copy, delete, or move.</param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub FinishOperations(result As Integer) Implements IFileOperationProgressSink.FinishOperations
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(Nothing, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("FinishOperations", result)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions before the rename process for each item begins.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that control the operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the item to be renamed.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The new display name of the item.
        ''' </param>
        Protected Overridable Sub PreRenameItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String) Implements IFileOperationProgressSink.PreRenameItem
            If Me.TraceActionEnabled Then
                TraceAction(item, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PreRenameItem", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the rename process for each item is complete.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that were used during the rename operation.
        ''' <para></para>
        ''' Some values can be set or changed during the rename operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the item before it was renamed.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The new display name of the item.
        ''' <para></para>
        ''' Note that this might not be the name that you asked for, given collisions and other naming rules.
        ''' </param>
        ''' 
        ''' <param name="result">
        ''' The result of the actual rename operation.
        ''' </param>
        ''' 
        ''' <param name="newlyCreated">
        ''' A <see cref="IShellItem"/> that represents the item with its new name.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub PostRenameItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String, <MarshalAs(UnmanagedType.U4)> result As Integer, newlyCreated As IShellItem) Implements IFileOperationProgressSink.PostRenameItem
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(newlyCreated, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PostRenameItem", result)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions before the move process for each item begins.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that control the operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the item to be moved.
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder to contain the moved item.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' A new name for the item in its new location.
        ''' <para></para>
        ''' If NULL, the name of the destination item is the same as the source.
        ''' </param>
        Protected Overridable Sub PreMoveItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String) Implements IFileOperationProgressSink.PreMoveItem
            If Me.TraceActionEnabled Then
                TraceAction(item, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PreMoveItem", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the move process for each item is complete.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that were used during the move operation.
        ''' <para></para>
        ''' Some values can be set or changed during the move operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the source item.
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder that contains the moved item.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The name that was given to the item after it was moved.
        ''' <para></para>
        ''' Note that this might not be the name that you asked for, given collisions and other naming rules.
        ''' </param>
        ''' 
        ''' <param name="result">
        ''' The result of the actual move.
        ''' </param>
        ''' 
        ''' <param name="newlyCreated">
        ''' A <see cref="IShellItem"/> that represents the moved item in its new location.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub PostMoveItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String, <MarshalAs(UnmanagedType.U4)> result As Integer, newlyCreated As IShellItem) Implements IFileOperationProgressSink.PostMoveItem
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(newlyCreated, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PostMoveItem", result)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions before the copy process for each item begins.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that control the operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the source item.
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder to contain the copy of the item.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' A new name for the item after it has been copied.
        ''' <para></para>
        ''' If NULL, the name of the destination item is the same as the source.
        ''' </param>
        Protected Overridable Sub PreCopyItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String) Implements IFileOperationProgressSink.PreCopyItem
            If Me.TraceActionEnabled Then
                TraceAction(item, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PreCopyItem", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the copy process for each item is complete.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that were used during the copy operation.
        ''' <para></para>
        ''' Some values can be set or changed during the copy operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the source item.
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder to which the item was copied.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The new name that was given to the item after it was copied.
        ''' <para></para>
        ''' Note that this might not be the name that you asked for, given collisions and other naming rules.
        ''' </param>
        ''' 
        ''' <param name="result">
        ''' The result of the actual copy.
        ''' </param>
        ''' 
        ''' <param name="newlyCreated">
        ''' A <see cref="IShellItem"/> that represents the new copy of the item.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub PostCopyItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String, <MarshalAs(UnmanagedType.U4)> result As Integer, newlyCreated As IShellItem) Implements IFileOperationProgressSink.PostCopyItem
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(newlyCreated, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PostCopyItem", result)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions before the delete process for each item begins.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that control the operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the item to be deleted.
        ''' </param>
        Protected Overridable Sub PreDeleteItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem) Implements IFileOperationProgressSink.PreDeleteItem
            If Me.TraceActionEnabled Then
                TraceAction(item, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PreDeleteItem", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the delete process for each item is complete.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that were used during the delete operation.
        ''' <para></para>
        ''' Some values can be set or changed during the delete operation.
        ''' </param>
        ''' 
        ''' <param name="item">
        ''' A <see cref="IShellItem"/> that specifies the item that was deleted.
        ''' </param>
        ''' 
        ''' <param name="result">
        ''' The result of the actual deletion.
        ''' </param>
        ''' 
        ''' <param name="newlyCreated">
        ''' A <see cref="IShellItem"/> that specifies the deleted item, now in the Recycle Bin.
        ''' <para></para>
        ''' If the item was fully deleted, this value is NULL.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub PostDeleteItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, item As IShellItem, <MarshalAs(UnmanagedType.U4)> result As Integer, newlyCreated As IShellItem) Implements IFileOperationProgressSink.PostDeleteItem
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(item, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PostDeleteItem", result)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions before the process to create a new item begins.
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that control the operation.
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder that will contain the new item.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The file name of the new item, for instance Newfile.txt.
        ''' </param>
        Protected Overridable Sub PreNewItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String) Implements IFileOperationProgressSink.PreNewItem
            If Me.TraceActionEnabled Then
                TraceAction(Nothing, 0)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PreNewItem", 0)
        End Sub

        ''' <summary>
        ''' Performs caller-implemented actions after the new item is created
        ''' </summary>
        '''
        ''' <param name="flags">
        ''' Flags that were used during the creation operation. 
        ''' <para></para>
        ''' Some values can be set or changed during the creation operation. 
        ''' </param>
        ''' 
        ''' <param name="destFolder">
        ''' A <see cref="IShellItem"/> that specifies the destination folder to which the new item was added.
        ''' </param>
        ''' 
        ''' <param name="newName">
        ''' The file name of the new item, for instance Newfile.txt.
        ''' </param>
        ''' 
        ''' <param name="templateName">
        ''' The name of the template file (for example Excel9.xls) that the new item is based on, 
        ''' stored in one of the following locations:
        ''' <para></para>
        '''   - CSIDL_COMMON_TEMPLATES. The default path for this folder is %ALLUSERSPROFILE%\Templates.
        ''' <para></para>
        '''   - CSIDL_TEMPLATES. The default path for this folder is %USERPROFILE%\Templates.
        ''' <para></para>
        '''   - %SystemRoot%\shellnew
        ''' <para></para>
        ''' This is a string used to specify an existing file of the same type as the new file, 
        ''' containing the minimal content that an application wants to include in any new file.
        ''' <para></para>
        ''' This parameter is normally NULL to specify a new, blank file.
        ''' </param>
        ''' 
        ''' <param name="attribs">
        ''' The file attributes applied to the new item.
        ''' </param>
        ''' 
        ''' <param name="result">
        ''' The result of the actual creation.
        ''' </param>
        ''' 
        ''' <param name="newItem">
        ''' A <see cref="IShellItem"/> that represents the new item.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        Protected Overridable Sub PostNewItem(<MarshalAs(UnmanagedType.U4)> flags As TransferSourceFlags, destFolder As IShellItem, <MarshalAs(UnmanagedType.LPWStr)> newName As String, <MarshalAs(UnmanagedType.LPWStr)> templateName As String, <MarshalAs(UnmanagedType.U4)> attribs As FileAttributes, <MarshalAs(UnmanagedType.U4)> result As Integer, newItem As IShellItem) Implements IFileOperationProgressSink.PostNewItem
            'If Not [Enum].IsDefined(GetType(HResult), result) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(result), result, GetType(HResult))
            'End If

            If Me.TraceActionEnabled Then
                TraceAction(newItem, result)
            End If
            Me.lastResult_ = New KeyValuePair(Of String, Integer)("PostNewItem", result)
        End Sub

        ''' <summary>
        ''' Provides an estimate of the total amount of work currently done in relation to the total amount of work.
        ''' </summary>
        '''
        ''' <param name="workTotal">
        ''' An estimate of the amount of work to be completed.
        ''' </param>
        ''' 
        ''' <param name="workSoFar">
        ''' The portion of <paramref name="workTotal"/> that has been completed so far.
        ''' </param>
        Protected Overridable Sub UpdateProgress(workTotal As UInteger, workSoFar As UInteger) Implements IFileOperationProgressSink.UpdateProgress
            If Me.TraceActionEnabled Then
                Debug.WriteLine($"UpdateProgress: {workSoFar / workTotal * 100:0.00}% ( {workSoFar}/{workTotal} )")
            End If
        End Sub

        ''' <summary>
        ''' Not supported.
        ''' </summary>
        Protected Overridable Sub ResetTimer() Implements IFileOperationProgressSink.ResetTimer
            If Me.TraceActionEnabled Then
                TraceAction(Nothing, 0)
            End If
        End Sub

        ''' <summary>
        ''' Not supported.
        ''' </summary>
        Protected Overridable Sub PauseTimer() Implements IFileOperationProgressSink.PauseTimer
            If Me.TraceActionEnabled Then
                TraceAction(Nothing, 0)
            End If
        End Sub

        ''' <summary>
        ''' Not supported.
        ''' </summary>
        Protected Overridable Sub ResumeTimer() Implements IFileOperationProgressSink.ResumeTimer
            If Me.TraceActionEnabled Then
                TraceAction(Nothing, 0)
            End If
        End Sub

#End Region

#Region " Private Methods "

        ''' <summary>
        ''' Traces the execution of the current file operation.
        ''' </summary>
        '''
        ''' <param name="item">
        ''' The shell item.
        ''' </param>
        ''' 
        ''' <param name="hresult">
        ''' The operation result.
        ''' </param>
        ''' 
        ''' <param name="methodName">
        ''' The method name of the caller.
        ''' </param>
        '''
        ''' <exception cref="ComponentModel.InvalidEnumArgumentException"></exception>
        <Conditional("DEBUG")>
        Protected Shared Sub TraceAction(item As IShellItem, hresult As Integer, <CallerMemberName> Optional methodName As String = "")

            'If Not [Enum].IsDefined(GetType(HResult), hresult) Then
            '    Throw New ComponentModel.InvalidEnumArgumentException(NameOf(hresult), hresult, GetType(HResult))
            'End If

            Dim message As String = $"{methodName} ({hresult})"

            Dim itemName As String = item?.GetDisplayName(ShellItemGetDisplayName.FileSystemPath)
            If Not String.IsNullOrEmpty(itemName) Then
                message &= $" : {itemName}"
            End If

            Trace.WriteLine(message)

        End Sub

#End Region

    End Class

End Namespace

#End Region
