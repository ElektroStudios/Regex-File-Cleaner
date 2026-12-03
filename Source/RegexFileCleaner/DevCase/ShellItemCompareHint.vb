

#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports DevCase.Win32.Interfaces

#End Region

#Region " ShellItemCompareFlags "

' ReSharper disable once CheckNamespace

Namespace DevCase.Win32.Enums

    ''' <summary>
    ''' Used to determine how to compare two Shell items.
    ''' <para></para>
    ''' For <see cref="IShellItem.Compare"/> function.
    ''' </summary>
    '''
    ''' <remarks>
    ''' <see href="https://docs.microsoft.com/en-us/windows/desktop/api/shobjidl_core/nf-shobjidl_core-ishellitem-compare"/>
    ''' </remarks>
    Public Enum ShellItemCompareHint As UInteger

        ''' <summary>
        ''' Exact comparison of two instances of a Shell item.
        ''' </summary>
        AllFields = &H80000000UI

        ''' <summary>
        ''' This relates to the iOrder parameter of the <see cref="IShellItem.Compare"/> interface 
        ''' and indicates that the comparison is based on a canonical name.
        ''' </summary>
        Canonical = &H10000000

        ''' <summary>
        ''' This relates to the iOrder parameter of the <see cref="IShellItem.Compare"/> interface 
        ''' and indicates that the comparison is based on the display in a folder view.
        ''' </summary>
        Display = 0

        ''' <summary>
        ''' If the Shell items are not the same, test the file system paths.
        ''' </summary>
        TestFileSysPathIfNotEqual = &H20000000

    End Enum

End Namespace

#End Region
