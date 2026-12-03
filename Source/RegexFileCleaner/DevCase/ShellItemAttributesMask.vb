
#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports DevCase.Win32.Interfaces

#End Region

#Region " ShellItemAttributesMask "

' ReSharper disable once CheckNamespace

Namespace DevCase.Win32.Enums

    ''' <summary>
    ''' Specifies the ttributes that can be retrieved on an item (file or folder) or set of items.
    ''' </summary>
    '''
    ''' <remarks>
    ''' <see href="https://docs.microsoft.com/en-us/windows/desktop/shell/sfgao"/>
    ''' </remarks>
    <Flags>
    Public Enum ShellItemAttributesMask As UInteger ' SFGAO

        ''' <summary>
        ''' </summary>
        None = &H0

        ''' <summary>
        ''' The specified items can be copied.
        ''' </summary>
        CanCopy = &H1

        ''' <summary>
        ''' The specified items can be moved.
        ''' </summary>
        CanMove = &H2

        ''' <summary>
        ''' Shortcuts can be created for the specified items. This attribute has the same value as DROPEFFECT_LINK.
        ''' <para></para>
        ''' If a namespace extension returns this attribute, a Create Shortcut entry with a default handler is 
        ''' added to the shortcut menu that is displayed during drag-and-drop operations. 
        ''' <para></para>
        ''' The extension can also implement its own handler for the link verb in place of the default. 
        ''' If the extension does so, it is responsible for creating the shortcut.
        ''' <para></para>
        ''' A Create Shortcut item is also added to the Windows Explorer File menu and to normal shortcut menus.
        ''' <para></para>
        ''' If the item is selected, your application's IContextMenu.InvokeCommand method is 
        ''' invoked with the lpVerb member of the CMINVOKECOMMANDINFO structure set to link. 
        ''' Your application is responsible for creating the link.
        ''' </summary>
        CanLink = &H4

        ''' <summary>
        ''' The specified items can be bound to an IStorage object through "IShellFolder.BindToObject". 
        ''' </summary>
        Storage = &H8

        ''' <summary>
        ''' The specified items can be renamed. 
        ''' <para></para>
        ''' Note that this value is essentially a suggestion; not all namespace clients allow items to be renamed. 
        ''' However, those that do must have this attribute set.
        ''' </summary>
        CanRename = &H10

        ''' <summary>
        ''' The specified items can be deleted.
        ''' </summary>
        CanDelete = &H20

        ''' <summary>
        ''' The specified items have property sheets.
        ''' </summary>
        HasPropertySheet = &H40

        ''' <summary>
        ''' The specified items are drop targets.
        ''' </summary>
        DropTarget = &H100

        ''' <summary>
        ''' This flag is a mask for the capability attributes: 
        ''' <see cref="ShellItemAttributesMask.CanCopy"/>, <see cref="ShellItemAttributesMask.CanMove"/>, 
        ''' <see cref="ShellItemAttributesMask.CanLink"/>, <see cref="ShellItemAttributesMask.CanRename"/>,
        ''' <see cref="ShellItemAttributesMask.CanDelete"/>, <see cref="ShellItemAttributesMask.HasPropertySheet"/>, 
        ''' and <see cref="ShellItemAttributesMask.DropTarget"/>. 
        ''' <para></para>
        ''' Callers normally do not use this value.
        ''' </summary>
        CapabilityMask = &H177

        ''' <summary>
        ''' The specified items are system items.
        ''' </summary>
        System = &H1000

        ''' <summary>
        ''' The specified items are encrypted and might require special presentation.
        ''' </summary>
        Encrypted = &H2000

        ''' <summary>
        ''' Accessing the item (through IStream or other storage interfaces) is expected to be a slow operation. 
        ''' <para></para>
        ''' Applications should avoid accessing items flagged with <see cref="ShellItemAttributesMask.IsSlow"/>. 
        ''' <para></para>
        ''' Opening a stream for an item is generally a slow operation at all times. 
        ''' <para></para>
        ''' <see cref="ShellItemAttributesMask.IsSlow"/> indicates that it is expected to be especially slow, 
        ''' for example in the case of slow network connections or offline (FILE_ATTRIBUTE_OFFLINE) files. 
        ''' However, querying <see cref="ShellItemAttributesMask.IsSlow"/> is itself a slow operation. 
        ''' <para></para>
        ''' Applications should query <see cref="ShellItemAttributesMask.IsSlow"/> only on a background thread. 
        ''' An alternate method, such as retrieving the PKEY_FileAttributes property and
        ''' testing for FILE_ATTRIBUTE_OFFLINE, could be used in place of a 
        ''' method call that involves <see cref="ShellItemAttributesMask.IsSlow"/>.
        ''' </summary>
        IsSlow = &H4000

        ''' <summary>
        ''' The specified items are shown as dimmed and unavailable to the user.
        ''' </summary>
        Ghosted = &H8000

        ''' <summary>
        ''' The specified items are shortcuts.
        ''' </summary>
        Link = &H10000

        ''' <summary>
        ''' The specified objects are shared.
        ''' </summary>
        Share = &H20000

        ''' <summary>
        ''' The specified items are read-only. 
        ''' <para></para>
        ''' In the case of folders, this means that new items cannot be created in those folders. 
        ''' <para></para>
        ''' This should not be confused with the behavior specified by the FILE_ATTRIBUTE_READONLY flag retrieved by
        ''' IColumnProvider.GetItemData in a SHCOLUMNDATA structure. 
        ''' FILE_ATTRIBUTE_READONLY has no meaning for Win32 file system folders.
        ''' </summary>
        [ReadOnly] = &H40000

        ''' <summary>
        ''' The item is hidden and should not be displayed 
        ''' unless the Show hidden files and folders option is enabled in Folder Settings.
        ''' </summary>
        Hidden = &H80000

        ''' <summary>
        ''' Do not use.
        ''' </summary>
        DisplayAttributeMask = &HFC000

        ''' <summary>
        ''' The items are nonenumerated items and should be hidden. 
        ''' <para></para>
        ''' They are not returned through an enumerator such as that created by the 
        ''' "IShellFolder.EnumObjects" method.
        ''' </summary>
        NonEnumerated = &H100000

        ''' <summary>
        ''' The items contain new content, as defined by the particular application.
        ''' </summary>
        NewContent = &H200000

        '''' <summary>
        '''' Not supported.
        '''' </summary>
        'CanMoniker = &H400000

        '''' <summary>
        '''' Not supported.
        '''' </summary>
        'HasStorage = &H400000

        ''' <summary>
        ''' Indicates that the item has a stream associated with it. 
        ''' <para></para>
        ''' That stream can be accessed through a call to 
        ''' "IShellFolder.BindToObject" or <see cref="IShellItem.BindToHandler"/> 
        ''' with IID_IStream in the refIID parameter.
        ''' </summary>
        Stream = &H400000

        ''' <summary>
        ''' Children of this item are accessible through IStream or IStorage. 
        ''' <para></para>
        ''' Those children are flagged with <see cref="ShellItemAttributesMask.Storage"/> 
        ''' or <see cref="ShellItemAttributesMask.Stream"/>.
        ''' </summary>
        StorageAncestor = &H800000

        ''' <summary>
        ''' When specified as input, <see cref="ShellItemAttributesMask.Validate"/> instructs the folder to 
        ''' validate that the items contained in a folder or Shell item array exist. 
        ''' <para></para>
        ''' If one or more of those items do not exist, "IShellFolder.GetAttributesOf" and IShellItemArray.GetAttributes
        ''' return a failure code. 
        ''' This flag is never returned as an [out] value.
        ''' <para></para>
        ''' When used with the file system folder, <see cref="ShellItemAttributesMask.Validate"/> instructs the folder to 
        ''' discard cached properties retrieved by clients of IShellFolder2.GetDetailsEx 
        ''' that might have accumulated for the specified items.
        ''' </summary>
        Validate = &H1000000

        ''' <summary>
        ''' The specified items are on removable media or are themselves removable devices.
        ''' </summary>
        Removable = &H2000000

        ''' <summary>
        ''' The specified items are compressed.
        ''' </summary>
        Compressed = &H4000000

        ''' <summary>
        ''' The specified items can be hosted inside a web browser or Windows Explorer frame.
        ''' </summary>
        Browsable = &H8000000

        ''' <summary>
        ''' The specified folders are either file system folders or contain at least one descendant 
        ''' (child, grandchild, or later) that is a file system (<see cref="ShellItemAttributesMask.FileSystem"/>) folder.
        ''' </summary>
        FileSystemAncestor = &H10000000

        ''' <summary>
        ''' The specified items are folders.
        ''' <para></para>
        ''' Some items can be flagged with both <see cref="ShellItemAttributesMask.Stream"/> 
        ''' and <see cref="ShellItemAttributesMask.Folder"/>, 
        ''' such as a compressed file with a .zip file name extension. 
        ''' <para></para>
        ''' Some applications might include this flag when testing for items that are both files and containers.
        ''' </summary>
        Folder = &H20000000

        ''' <summary>
        ''' The specified folders or files are part of the file system 
        ''' (that is, they are files, directories, or root directories). 
        ''' <para></para>
        ''' The parsed names of the items can be assumed to be valid Win32 file system paths. 
        ''' These paths can be either UNC or drive-letter based.
        ''' </summary>
        FileSystem = &H40000000

        ''' <summary>
        ''' This flag is a mask for the storage capability attributes: 
        ''' <see cref="ShellItemAttributesMask.Storage"/>, <see cref="ShellItemAttributesMask.Link"/>, 
        ''' <see cref="ShellItemAttributesMask.ReadOnly"/>, <see cref="ShellItemAttributesMask.Stream"/>,
        ''' <see cref="ShellItemAttributesMask.StorageAncestor"/>, <see cref="ShellItemAttributesMask.FileSystemAncestor"/>, 
        ''' <see cref="ShellItemAttributesMask.Folder"/>, and <see cref="ShellItemAttributesMask.FileSystemAncestor"/>. 
        ''' <para></para>
        ''' Callers normally do not use this value.
        ''' </summary>
        StorageCapMask = &H70C50008

        ''' <summary>
        ''' The specified folders have subfolders. 
        ''' <para></para>
        ''' The <see cref="ShellItemAttributesMask.HasSubfolder"/> attribute is only advisory and 
        ''' might be returned by Shell folder implementations even if they do not contain subfolders. 
        ''' Note, however, that the converse—failing to return <see cref="ShellItemAttributesMask.HasSubfolder"/>
        ''' —definitively states that the folder objects do not have subfolders.
        ''' <para></para>
        ''' Returning <see cref="ShellItemAttributesMask.HasSubfolder"/> is recommended whenever a 
        ''' significant amount of time is required to determine whether any subfolders exist. 
        ''' For example, the Shell always returns <see cref="ShellItemAttributesMask.HasSubfolder"/> when a 
        ''' folder is located on a network drive.
        ''' </summary>
        HasSubfolder = &H80000000UI

        ''' <summary>
        ''' This flag is a mask for content attributes, at present only <see cref="ShellItemAttributesMask.HasSubfolder"/>. 
        ''' <para></para>
        ''' Callers normally do not use this value.
        ''' </summary>
        ContentsMask = ShellItemAttributesMask.HasSubfolder

        ''' <summary>
        ''' Mask used by the PKEY_SFGAO flags property to determine attributes that are considered to cause 
        ''' slow calculations or lack context: 
        ''' <para></para>
        ''' <see cref="ShellItemAttributesMask.IsSlow"/>, <see cref="ShellItemAttributesMask.ReadOnly"/>, 
        ''' <see cref="ShellItemAttributesMask.HasSubfolder"/>, and <see cref="ShellItemAttributesMask.Validate"/>. 
        ''' <para></para>
        ''' Callers normally do not use this value.
        ''' </summary>
        PropertyKeyShellItemAttributesMask = &H81044000UI

    End Enum

End Namespace

#End Region
