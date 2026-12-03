Imports System.IO

''' <summary>Provides isolated test files and removes them after each test.</summary>
Friend NotInheritable Class TemporaryFolder
    Implements IDisposable

    ''' <summary>Creates a unique directory in the system temporary folder.</summary>
    Friend Sub New()
        Root = Directory.CreateTempSubdirectory("regex-file-cleaner-").FullName
    End Sub

    ''' <summary>Gets the temporary directory's full path.</summary>
    Friend ReadOnly Property Root As String

    ''' <summary>Creates and returns the path of a fixture file.</summary>
    Friend Function WriteFile(relativePath As String, Optional contents As String = "fixture") As String
        Dim filePath As String = Path.Combine(Root, relativePath)
        Directory.CreateDirectory(Path.GetDirectoryName(filePath))
        File.WriteAllText(filePath, contents)
        Return filePath
    End Function

    ''' <summary>Removes the fixture folder and its contents.</summary>
    Public Sub Dispose() Implements IDisposable.Dispose
        Directory.Delete(Root, recursive:=True)
    End Sub
End Class
