Imports AxAXVLC

Public Class frmHostVideoPlayer
    Public Shared communicator As frmHostVideoPlayer

    Private Sub frmHostVideoPlayer_Load(sender As Object, e As EventArgs) Handles Me.Load
        communicator = Me
    End Sub

    Private Sub axvlcVideoPlayer_MediaPlayerBuffering(sender As Object, e As DVLCEvents_MediaPlayerBufferingEvent) Handles axvlcVideoPlayer.MediaPlayerBuffering
        MainWindow.communicator.varBufferProgress = e.cache
        If e.cache = 100 And MainWindow.communicator.varStreamType = "tv" Or (MainWindow.communicator.varStreamType = "dvr" And MainWindow.communicator.nowPlaying.Contains(".mkv")) Then
            picbxBackround.Hide()
        Else
            picbxBackround.Show()
        End If
    End Sub

    Private Sub axvlcVideoPlayer_MediaPlayerEndReached(sender As Object, e As EventArgs) Handles axvlcVideoPlayer.MediaPlayerEndReached
        If MainWindow.communicator.varStreamType = "dvr" Then
            MainWindow.communicator.procedurePlayerStop()
        End If
    End Sub
End Class
