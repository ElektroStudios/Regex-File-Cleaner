Namespace Global.RegexFileCleaner.Presentation
    ''' <summary>Identifies the command selected in the file action menu.</summary>
    Friend Enum FileAction
        ''' <summary>Send selected items to the Recycle Bin.</summary>
        Recycle
        ''' <summary>Permanently delete selected items.</summary>
        Delete
        ''' <summary>Copy selected items without removing their sources.</summary>
        Copy
        ''' <summary>Transfer selected items and remove their sources.</summary>
        Move
    End Enum
End Namespace
