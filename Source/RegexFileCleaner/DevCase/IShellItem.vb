
#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Security

Imports DevCase.Win32.Enums

#End Region

#Region " IShellItem "

' ReSharper disable once CheckNamespace

Namespace DevCase.Win32.Interfaces

    ''' <summary>
    ''' Exposes a method to return either icons or thumbnails for Shell items. 
    ''' <para></para>
    ''' If no thumbnail or icon is available for the requested item, a per-class icon may be provided from the Shell
    ''' </summary>
    '''
    ''' <remarks>
    ''' <see href="https://docs.microsoft.com/en-us/windows/win32/api/shobjidl_core/nn-shobjidl_core-ishellitem"/>
    ''' </remarks>
    <SuppressUnmanagedCodeSecurity>
    <ComImport>
    <InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    <Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")>
    Public Interface IShellItem

        ''' <summary>
        ''' Binds to a handler for an item as specified by the handler ID value (BHID).
        ''' </summary>
        '''
        ''' <param name="pbc">
        ''' An <see cref="IBindCtx"/> interface on a bind context object. 
        ''' Used to pass optional parameters to the handler. 
        ''' <para></para>
        ''' The contents of the bind context are handler-specific. 
        ''' For example, when binding to BHID_Stream, the STGM flags in the bind context indicate 
        ''' the mode of access desired (read or read/write).
        ''' </param>
        ''' 
        ''' <param name="refBHID">
        ''' Reference to a GUID that specifies which handler will be created.
        ''' </param>
        ''' 
        ''' <param name="refIID">
        ''' IID of the object type to retrieve.
        ''' </param>
        '''
        ''' <returns>
        ''' When this method returns, contains a pointer of type <paramref name="refIID"/> 
        ''' that is returned by the handler specified by <paramref name="refBHID"/>.
        ''' </returns>
        Function BindToHandler(pbc As IBindCtx,
                               ByRef refBHID As Guid,
                               ByRef refIID As Guid) As <MarshalAs(UnmanagedType.Interface)> Object

        ''' <summary>
        ''' Gets the parent of an <see cref="IShellItem"/> object.
        ''' </summary>
        '''
        ''' <returns>
        ''' The address of a pointer to the parent of an <see cref="IShellItem"/> interface.
        ''' </returns>
        Function GetParent() As IShellItem

        ' @@@ChatGPT: El Shell devuelve un puntero a una cadena asignada con el asignador COM.
        ''' <summary>
        ''' Gets the display name of the <see cref="IShellItem"/> object.
        ''' </summary>
        '''
        ''' <param name="sigdn">
        ''' One of the <see cref="ShellItemGetDisplayName"/> values that indicates how the name should look.
        ''' </param>
        '''
        ''' <returns>
        ''' A value that, when this function returns successfully, 
        ''' receives the address of a pointer to the retrieved display name.
        ''' </returns>
        <MethodImpl(MethodImplOptions.InternalCall, MethodCodeType:=MethodCodeType.Runtime)>
        Function GetDisplayName(sigdn As ShellItemGetDisplayName) As <MarshalAs(UnmanagedType.LPWStr)> String

        ''' <summary>
        ''' Gets a requested set of attributes of the <see cref="IShellItem"/> object.
        ''' </summary>
        '''
        ''' <param name="sfgaoMask">
        ''' Specifies the attributes to retrieve. One or more of the <see cref="ShellItemAttributesMask"/> values.
        ''' </param>
        '''
        ''' <returns>
        ''' A value that, when this method returns successfully, contains the requested attributes.
        ''' <para></para>
        ''' Only those attributes specified by <paramref name="sfgaoMask"/> are returned; 
        ''' other attribute values are undefined.
        ''' </returns>
        Function GetAttributes(sfgaoMask As ShellItemAttributesMask) As ShellItemAttributesMask

        ''' <summary>
        ''' Compares two <see cref="IShellItem"/> objects.
        ''' </summary>
        '''
        ''' <param name="psi">
        ''' A <see cref="IShellItem"/> object to compare with the existing <see cref="IShellItem"/> object.
        ''' </param>
        ''' 
        ''' <param name="hint">
        ''' One of the <see cref="ShellItemCompareHint"/> values that determines how to perform the comparison. 
        ''' </param>
        '''
        ''' <returns>
        ''' This parameter receives the result of the comparison.
        ''' <para></para>
        ''' If the two items are the same this parameter equals zero; 
        ''' if they are different the parameter is nonzero.
        ''' </returns>
        Function Compare(psi As IShellItem, hint As ShellItemCompareHint) As Integer

    End Interface

End Namespace

#End Region
