
#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports DevCase.Win32.Interfaces

#End Region

#Region " TransferSourceFlags "

' ReSharper disable once CheckNamespace

Namespace DevCase.Win32.Enums

    ''' <summary>
    ''' Flags used by methods of the ITransferSource, ITransferDestination 
    ''' and <see cref="IFileOperation"/> interfaces to control their file operations.
    ''' </summary>
    '''
    ''' <remarks>
    ''' <see href="https://docs.microsoft.com/en-us/windows/win32/api/shobjidl_core/ne-shobjidl_core-_transfer_source_flags"/>
    ''' </remarks>
    <Flags>
    Public Enum TransferSourceFlags As UInteger

        ''' <summary>
        ''' Fail if the destination already exists, 
        ''' unless <see cref="TransferSourceFlags.OverwriteExist"/> is specified. 
        ''' This is a default behavior.
        ''' </summary>
        Normal = 0

        ''' <summary>
        ''' Fail if the destination already exists, 
        ''' unless <see cref="TransferSourceFlags.OverwriteExist"/> is specified. 
        ''' This is a default behavior
        ''' </summary>
        FailExist = TransferSourceFlags.Normal

        ''' <summary>
        ''' Rename with auto-name generation if the destination already exists.
        ''' </summary>
        RenameExist = &H1

        ''' <summary>
        ''' Overwrite or merge with the destination
        ''' </summary>
        OverwriteExist = &H2

        ''' <summary>
        ''' Allow creation of a decrypted destination.
        ''' </summary>
        AllowDecryption = &H4

        ''' <summary>
        ''' No discretionary access control list (DACL), 
        ''' system access control list (SACL), or owner.
        ''' </summary>
        NoSecurity = &H8

        ''' <summary>
        ''' Copy the creation time as part of the copy. 
        ''' <para></para>
        ''' This can be useful for a move operation that is being used 
        ''' as a copy and delete operation (<see cref="TransferSourceFlags.MoveAsCopyDelete"/>)
        ''' </summary>
        CopyCreationTime = &H10

        ''' <summary>
        ''' Copy the last write time as part of the copy.
        ''' </summary>
        CopyWriteTime = &H20

        ''' <summary>
        ''' Assign write, read, and delete permissions as share mode.
        ''' </summary>
        UseFullAccess = &H40

        ''' <summary>
        ''' Recycle on file delete, if possible.
        ''' </summary>
        DeleteRecycleIfPossible = &H80

        ''' <summary>
        ''' Hard link to the desired source (not required). 
        ''' This avoids a normal copy operation.
        ''' </summary>
        CopyHardLink = &H100

        ''' <summary>
        ''' Copy the localized name.
        ''' </summary>
        CopyLocalizedName = &H200

        ''' <summary>
        ''' Move as a copy and delete operation.
        ''' </summary>
        MoveAsCopyDelete = &H400

        ''' <summary>
        ''' Suspend Shell events.
        ''' </summary>
        SuspendShellEvents = &H800

    End Enum

End Namespace

#End Region
