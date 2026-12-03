Imports System.Configuration

Imports DevCase.Core.Application.UserSettings

Namespace My

    ''' <summary>Stores the rule list, rule colors and theme preference for the current user.</summary>
    <SettingsProvider(GetType(FlexibleSettingsProvider))>
    Partial Friend NotInheritable Class MySettings

        ''' <summary>Configures portable settings storage next to the application.</summary>
        Public Sub New()
            FlexibleSettingsProvider.BaseDirectoryPath = ".\"
            FlexibleSettingsProvider.DirectoryName = Nothing
            FlexibleSettingsProvider.DirectoryNameFlags = FlexibleSettingsDirectoryNameFlags.None
            FlexibleSettingsProvider.FileName = "user.config"
        End Sub

    End Class
End Namespace
