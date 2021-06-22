Imports ModernWpf

Public Class MediaInfoWindow
    Private Sub frmMediaWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles frmMediaWindow.Loaded
        ThemeManager.Current.ApplicationTheme = ApplicationTheme.Dark
    End Sub
End Class
