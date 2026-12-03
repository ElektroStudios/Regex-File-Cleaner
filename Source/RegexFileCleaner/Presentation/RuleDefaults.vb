Imports System.Collections.Specialized

Namespace Global.RegexFileCleaner.Presentation
    ''' <summary>Supplies the built-in expressions for first use and reset.</summary>
    Friend Module RuleDefaults

        ''' <summary>Ordered expressions offered when restoring the built-in rules.</summary>
        Friend ReadOnly DefaultRegexes As New StringCollection() From {
            "(?i)^(?<name>.*?[^.])(?:\.(?<extension>[^.]+))?\.*$"
        }

    End Module
End Namespace
