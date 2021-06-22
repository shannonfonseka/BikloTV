Imports System.ComponentModel
Imports System.Configuration
Imports System.IO
Imports System.Net
Imports System.Windows.Forms
Imports System.Windows.Threading
Imports ModernWpf
Imports ModernWpf.Controls

Class MainWindow
    Public Shared communicator As BikloTV.MainWindow
    Private cAppConfig As Configuration = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
    Private asSettings As AppSettingsSection = cAppConfig.AppSettings
    Private ReadOnly appSettings = ConfigurationManager.AppSettings
    Private ReadOnly varAspectRatio As Integer = appSettings("settingAspectRatio")
    Private ReadOnly varCrop As Integer = appSettings("settingCrop")
    Private ReadOnly varVolume As Integer = appSettings("settingVolume")
    Private ReadOnly varExtraVolume As Boolean = appSettings("settingExtraVolume")
    Private ReadOnly varShowAds As Boolean = appSettings("settingShowAds")
    Private ReadOnly varUseSystemAccentColour As Boolean = appSettings("settingUseSystemAccentColour")
    Private ReadOnly varColourSwatch As Integer = appSettings("settingColourSwatch")
    Private ReadOnly varInstanceExists = System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1
    Private WithEvents playlistdownloader As New WebClient
    'Private WithEvents updatechecker As New WebClient
    'Private WithEvents updatedownloader As New WebClient
    Private ReadOnly playlistPath As String = AppDomain.CurrentDomain.BaseDirectory & "\"
    Private ReadOnly tmrSysColourUpdater As DispatcherTimer
    Private ReadOnly tmrVLCComponentCommunicator As DispatcherTimer
    Private ReadOnly tmrPlaybackTime As DispatcherTimer
    Private varPlaylistDownloadMode = "tv"
    Public varBufferProgress As Integer = 0
    Private varIsStopped As Boolean = True
    Private varIsPlaying As Boolean = False
    Public varStreamType As String = "null"
    Public nowPlaying As String = Nothing
    Private nowPlayinglink As String = Nothing
    Private file As IO.StreamReader
    Private ReadOnly CropValues() As String = {"4:3", "16:9", "1:1", "16:10", "2.21:1", "2.35:1", "2.39:1", "5:4"}
    Private ReadOnly AspectRatioValues() As String = {"4:3", "16:9", "1:1", "16:10", "2.21:1", "2.35:1", "2.39:1", "5:4"}
    Private ReadOnly streamrecorder = New Process
    Private isRecording As Boolean = False
    Friend WithEvents notifyIcon1 As New System.Windows.Forms.NotifyIcon
    Private RecordFileName As String = ""
    Private IsOffline As Boolean = False

    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs) Handles Me.Loaded
        communicator = Me
        Try
            InitializeComponent()
        Catch ex As Exception
            MsgBox(ex.ToString)
            End
        End Try
        'Threading.Thread.Sleep(650)
        'Check for an existing instance, only one instance is allowed
        If System.IO.File.Exists(playlistPath + "tempdata.bikloTemp") = True Then
            System.IO.File.Delete(playlistPath + "tempdata.bikloTemp")
        End If
        If varInstanceExists = True Then
            Me.Hide()
            Dim instanceresult As DialogResult = MessageBox.Show("Another instance of Biklo is already running, check your taskbar. To prevent further errors, this instance will close the moment you press OK.",
            "Biklo multiple instance error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Exclamation,
            MessageBoxDefaultButton.Button1)
            If instanceresult = Forms.DialogResult.OK Then
                End
            End If
        End If
        'set the left hand side menu to the first item and load ui and app info
        procedureHideUiForLoad()
        lstbxMenu.SelectedIndex = 0
        WindowState = WindowState.Maximized
        lblCompany.Text = My.Application.Info.CompanyName.ToString
        lblProductName.Text = My.Application.Info.Title.ToString
        lblVersion.Text = "Version: " + My.Application.Info.Version.ToString
        lblDescription.Text = My.Application.Info.Description.ToString + vbNewLine + vbNewLine + My.Application.Info.Copyright.ToString + vbNewLine + "
The names """ + My.Application.Info.Trademark.ToString + """ and portions of this software solely belongs to, licenced to and trademarked to """ + My.Application.Info.CompanyName.ToString + """. " +
"Other portions of software or plugins used in this software solely belongs to their respective copyright holders. " + vbNewLine + vbNewLine + "LEGAL : No video files are stored on our server. Our server simply contains user-submitted links made available for public viewing, which to the best of our knowledge have been intentionally submitted to us by the copyright holders. If any streams in our server infringe on your rights as a copyright holder, they may be removed by contacting us as soon as possible. However, note that we have no control over the destination of the link, and just removing the link from our server will not remove its contents from the web. Note that linking does not directly infringe copyright because no copy is made on the site providing the link, and thus this is not a valid reason to send a DMCA notice to us. To remove this content from the web, you should contact the web host that's actually hosting the content (not ""The Biklo Entertainment project"" and the maintainers of this project)." +
 vbNewLine + vbNewLine + "Feel free to donate to this project. Donations are appreciated ;)" + vbNewLine + vbNewLine + "If you see a bug or would like to suggest us a feature, send them to feedback@biklo.com."
        txtbxReferences.Text = "VLC Media Player: https://www.videolan.org/" + vbNewLine + "ModernWPF:  https://github.com/Kinnara/ModernWpf" + vbNewLine + "Emoji.Wpf:  https://github.com/samhocevar/emoji.wpf" + vbNewLine + "FluentWPF: https://github.com/sourcechord/FluentWPF"
        'open the settings file and load the setting values to components. eg: the value of the volume
        Dim cAppConfig As Configuration = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        Dim asSettings As AppSettingsSection = cAppConfig.AppSettings
        Dim appSettings = ConfigurationManager.AppSettings
        Try

            cmbxAspectRatio.SelectedIndex = varAspectRatio
            cmbxCrop.SelectedIndex = varCrop
            If varExtraVolume = True Then
                sliderVolume.Maximum = 200
            End If
            chkbxExtraVolume.IsChecked = varExtraVolume
            sliderVolume.Value = varVolume
            If varShowAds = False Then
                picboxAboutAd.Visibility = Visibility.Collapsed
                picboxSettingsAd.Visibility = Visibility.Collapsed
            Else
                'show and load ads
                procedureLoadAds()
            End If
            toggleswitchAds.IsOn = varShowAds

            cmbbxAccentColour.SelectedIndex = varColourSwatch
            If varUseSystemAccentColour = True Then
                'using system colour
                radiobtnUseSystemColour.IsChecked = True
                radiobtnUseFromColour.IsChecked = False
                cmbbxAccentColour.IsEnabled = False
            Else
                'not using system colour
                radiobtnUseSystemColour.IsChecked = False
                radiobtnUseFromColour.IsChecked = True
                cmbbxAccentColour.IsEnabled = True
                'cmbbxAccentColour.SelectedIndex = varColourSwatch
            End If
        Catch ec As ConfigurationErrorsException
            Dim settingsconfigurationresult As DialogResult = MessageBox.Show(ec.Errors.ToString,
            "Biklo App error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Exclamation,
            MessageBoxDefaultButton.Button1)
        End Try
        frmHostVideoPlayer.communicator.axvlcVideoPlayer.Hide()
        notifyIcon1.Icon = New System.Drawing.Icon(AppDomain.CurrentDomain.BaseDirectory + "\ico.ico")
        ThemeManager.Current.ApplicationTheme = ApplicationTheme.Dark
        lblTitle.Text = My.Application.Info.Title.ToString
        procedureSetUpRecordingsFolder()
        'Threading.Thread.Sleep(650)
        rowControlsPanel.Height = New GridLength(0, GridUnitType.Star)
        Focus()
        Focus()
        Focus()
        Focus()
        Focus()
        'the ui is fully loaded
        procedureLoad_TVPlaylist()
    End Sub

    Public Sub New() 'create a component called timer with events
        tmrSysColourUpdater = New DispatcherTimer With {
            .Interval = TimeSpan.FromTicks(1)
        }
        AddHandler tmrSysColourUpdater.Tick, AddressOf tmrSysColourUpdater_Tick

        tmrVLCComponentCommunicator = New DispatcherTimer With {
            .Interval = TimeSpan.FromMilliseconds(500)
        }
        AddHandler tmrVLCComponentCommunicator.Tick, AddressOf tmrVLCComponentCommunicator_Tick

        tmrPlaybackTime = New DispatcherTimer With {
            .Interval = TimeSpan.FromTicks(100)
        }
        AddHandler tmrPlaybackTime.Tick, AddressOf tmrPlaybackTime_Tick

        tmrVLCComponentCommunicator.Start()
        tmrSysColourUpdater.Start()
        tmrPlaybackTime.Start()
    End Sub

    Private Sub tmrSysColourUpdater_Tick() 'what happens when the timer tick
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        If asSettings.Settings.Item("settingUseSystemAccentColour").Value = True Then
            gridControls.Background = SystemParameters.WindowGlassBrush
        End If
    End Sub
    Private Sub tmrPlaybackTime_Tick()
        Dim totallength As Double = frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.length
        Dim lengthplayed As Double = frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time
        Dim tl As TimeSpan = TimeSpan.FromMilliseconds(totallength)
        Dim lp As TimeSpan = TimeSpan.FromMilliseconds(lengthplayed)
        'Try
        '    With trkbrSeekbar
        '        .Minimum = 0
        '        .Maximum = frmVideoPlayer.axvlcVideoPlayer.input.length
        '    End With
        '    trkbrSeekbar.Value = frmVideoPlayer.axvlcVideoPlayer.input.time
        'Catch ex As Exception

        'End Try
        Try
            If isRecording = False Then
                If lp.Seconds > 0 Or varIsStopped = False Then
                    If varBufferProgress = 100 Then
                        If varStreamType = "dvr" Then
                            If tl.Hours.ToString >= 1 Then
                                lblContentTitle.Content = Title.ToString
                                lblTimeElasped.Text = lp.Hours.ToString & "h " & lp.Minutes.ToString & "' " & lp.Seconds.ToString + """"
                                lblTotalTime.Text = tl.Hours.ToString & "h " & tl.Minutes.ToString & "' " & tl.Seconds.ToString + """"
                            Else
                                lblContentTitle.Content = Title.ToString
                                lblTimeElasped.Text = lp.Minutes.ToString & "' " & lp.Seconds.ToString + """"
                                lblTotalTime.Text = tl.Minutes.ToString & "' " & tl.Seconds.ToString + """"
                            End If
                        Else
                            lblContentTitle.Content = Title.ToString
                            lblTimeElasped.Text = lp.Hours.ToString & "h " & lp.Minutes.ToString & "' " & lp.Seconds.ToString + """"
                            lblTotalTime.Text = ". . ."
                        End If
                    Else
                        lblContentTitle.Content = "buffering " + varBufferProgress.ToString + "%"
                        lblTimeElasped.Text = lp.Hours.ToString & "h " & lp.Minutes.ToString & "' " & lp.Seconds.ToString + """"
                        lblTotalTime.Text = ". . ."
                    End If
                Else
                    lblContentTitle.Content = "select a channel to start playing..."
                    lblTimeElasped.Text = "0' 0"""
                    lblTotalTime.Text = "0' 0"""
                End If
            Else
                lblContentTitle.Content = "recording in progress..."
                lblTimeElasped.Text = ". . ."
                lblTotalTime.Text = ". . ."
            End If
        Catch ex As Exception
            'lblContentTitle.Content = "-- : -- / -- : --"
        End Try
    End Sub

    Private Sub tmrVLCComponentCommunicator_Tick()
        If varBufferProgress < 100 And varIsStopped = False Then
            prgrssbrBuffering.IsActive = True
            prgrssbrBuffering.Visibility = Visibility.Visible
            TaskbarItemInfo.ProgressState = Shell.TaskbarItemProgressState.Indeterminate
            TaskbarItemInfo.Description = "Buffering " + varBufferProgress.ToString + "%"
            Title = "buffering " + varBufferProgress.ToString + "%"
            frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiRefresh")
        ElseIf varBufferProgress = 100 Then
            prgrssbrBuffering.IsActive = True
            prgrssbrBuffering.Visibility = Visibility.Collapsed
            TaskbarItemInfo.ProgressState = Shell.TaskbarItemProgressState.None
            If varStreamType = "tv" Then
                TaskbarItemInfo.Description = "Now playing: " + nowPlaying
                frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiTV")
                Title = nowPlaying
            ElseIf varStreamType = "fm" Then
                TaskbarItemInfo.Description = "Now playing: " + nowPlaying
                frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiFM")
                Title = nowPlaying
            ElseIf varStreamType = "dvr" Then
                TaskbarItemInfo.Description = "Now playing: " + nowPlaying
                frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiTV")
                Title = nowPlaying
            ElseIf varStreamType = "null" Then
                prgrssbrBuffering.IsActive = False
                prgrssbrBuffering.Visibility = Visibility.Collapsed
                TaskbarItemInfo.ProgressState = Shell.TaskbarItemProgressState.None
                TaskbarItemInfo.Description = "Nothing playing right now" 'display when the buffer is 100
                Title = "Biklo"
            End If
        Else
            prgrssbrBuffering.IsActive = False
            prgrssbrBuffering.Visibility = Visibility.Collapsed
            TaskbarItemInfo.ProgressState = Shell.TaskbarItemProgressState.None
            TaskbarItemInfo.Description = "Nothing playing right now" 'display when the buffer is less than 100
            Title = "Biklo"
        End If
        frmHostVideoPlayer.communicator.axvlcVideoPlayer.video.aspectRatio = AspectRatioValues(cmbxAspectRatio.SelectedIndex)
        frmHostVideoPlayer.communicator.axvlcVideoPlayer.video.crop = CropValues(cmbxCrop.SelectedIndex)
        Dim integerVol As Integer
        integerVol = Math.Round(sliderVolume.Value)
        frmHostVideoPlayer.communicator.axvlcVideoPlayer.volume = integerVol
        lblControlsVolume.Text = integerVol
        'lblTitle.Text = Title.ToString
    End Sub

    Private Sub procedureLoadAds()
        'load images for each picbox (reloading of the ads is also done here)
        Dim bitmapforAbout As New BitmapImage()
        bitmapforAbout.BeginInit()
        bitmapforAbout.UriSource = New Uri("https://cdn.cryptobrowser.store/media/pb/290/a08d51a5bda543b6a45cec76c05b673b.jpg")
        bitmapforAbout.EndInit()
        picboxAboutAd.Source = bitmapforAbout

        Dim bitmapforSettings As New BitmapImage()
        bitmapforSettings.BeginInit()
        bitmapforSettings.UriSource = New Uri("https://cdn.cryptobrowser.store/media/pb/337/c607371f63ea4651832870689b549bc1.jpg")
        bitmapforSettings.EndInit()
        picboxSettingsAd.Source = bitmapforSettings
    End Sub

    Private Async Sub lstbxMenu_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstbxMenu.SelectionChanged
        Dim index = lstbxMenu.SelectedIndex
        txtbxTVSearch.Text = ""
        txtbxFMSearch.Text = ""
        Try
            tabctrlPage.SelectedIndex = index
        Catch ex As Exception
        End Try
        scrollviewerSettings.ScrollToTop()
        scrollviewerAbout.ScrollToTop()
        If isRecording = True And index = 3 Then
            If varStreamType = "tv" Then
                lstbxMenu.SelectedIndex = 0
            ElseIf varStreamType = "fm" Then
                lstbxMenu.SelectedIndex = 1
            End If
            Dim LoadDVRListWhileRecordingDialog As New ContentDialog With {
    .Title = "Recording in progress...",
    .Content = "A recording is in progress... You cannot view the previous recordings until this recording has stopped.",
    .PrimaryButtonText = "Okay",
    .DefaultButton = ContentDialogButton.Primary
    }
            Dim result As ContentDialogResult = Await LoadDVRListWhileRecordingDialog.ShowAsync()
        End If
    End Sub

    Private Sub picboxAboutAd_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles picboxAboutAd.MouseUp
        'when the user clicks an ad
        System.Diagnostics.Process.Start("https://cryptotabbrowser.com/landing/57/16132759")
    End Sub

    Private Sub picboxSettingsAd_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles picboxSettingsAd.MouseUp
        'when the user clicks an ad
        System.Diagnostics.Process.Start("https://cryptotabbrowser.com/landing/1/16132759")
    End Sub

    Private Async Sub btnUninstall_Click(sender As Object, e As RoutedEventArgs) Handles btnUninstall.Click
        'show a dialog and uninstall the product. this code also shows a second dialog ("ThankYou") when the user selects no from the first dialog
        Dim UninstallDialog As New ContentDialog With {
    .Title = "Uninstall Biklo",
    .Content = "It's really sad to see you leave :'(" + vbNewLine + "Are you sure you want to uninstall Biklo from your PC?",
    .PrimaryButtonText = "I'm uninstalling",
    .CloseButtonText = "Pfft, I'm not uninstalling",
    .DefaultButton = ContentDialogButton.Close
    }
        Dim result As ContentDialogResult = Await UninstallDialog.ShowAsync()
        If result = ContentDialogResult.None Then
            Dim HappyDialog As New ContentDialog With {
            .Title = "That's right... (☞ﾟヮﾟ)☞",
            .PrimaryButtonText = "☜(ﾟヮﾟ☜)",
    .DefaultButton = ContentDialogButton.Primary
    }
            Dim tempresult As ContentDialogResult = Await HappyDialog.ShowAsync()
        Else 'when the user select yes to uninstall the product
            End
        End If
    End Sub

    Private Async Sub chkbxExtraVolume_Click(sender As Object, e As RoutedEventArgs) Handles chkbxExtraVolume.Click
        'load the settings file and keep ready to save the settings to the config file
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        'check the checkbox's check status and display a warning about the use of this feature
        If chkbxExtraVolume.IsChecked Then
            Dim DangerDialog As New ContentDialog With {
    .Title = "Warning: May cause permanent injury",
    .Content = "Do not use a headphone or stay close to the speaker, using extra volume for a prolonged period may cause permanent hearing damage. Using this feature is Strongly Cautioned!",
    .PrimaryButtonText = "Okay, I understand",
    .CloseButtonText = "Nope, go back",
    .DefaultButton = ContentDialogButton.Close
    }
            Dim result As ContentDialogResult = Await DangerDialog.ShowAsync()
            If result = ContentDialogResult.Primary Then 'when the user selected yes and enable extra vol and save settings
                sliderVolume.Maximum = 200
                asSettings.Settings.Item("settingExtraVolume").Value = chkbxExtraVolume.IsChecked
                cAppConfig.Save(ConfigurationSaveMode.Modified)
            Else 'if the user selected no
                chkbxExtraVolume.IsChecked = False
            End If
        Else 'when the user disables the extravol to normal vol and save settings
            sliderVolume.Maximum = 100
            asSettings.Settings.Item("settingExtraVolume").Value = chkbxExtraVolume.IsChecked
            cAppConfig.Save(ConfigurationSaveMode.Modified)
        End If
    End Sub

    Private Sub cmbxAspectRatio_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles cmbxAspectRatio.SelectionChanged
        'load the settings file and save the aspect ratio
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        asSettings.Settings.Item("settingAspectRatio").Value = cmbxAspectRatio.SelectedIndex
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Sub cmbxCrop_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles cmbxCrop.SelectionChanged
        'load the settings file and save the cropvalue
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        asSettings.Settings.Item("settingCrop").Value = cmbxCrop.SelectedIndex
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Sub sliderVolume_ValueChanged(sender As Object, e As RoutedPropertyChangedEventArgs(Of Double)) Handles sliderVolume.ValueChanged
        'load the settings file and save the volume
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        asSettings.Settings.Item("settingVolume").Value = sliderVolume.Value
        'sliderVolume2.Value = sliderVolume.Value
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Async Sub toggleswitchAds_Toggled(sender As Object, e As RoutedEventArgs) Handles toggleswitchAds.Toggled
        'load the settings file and save the show ads
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        If toggleswitchAds.IsOn = False Then
            Dim HideAdDialog As New ContentDialog With {
    .Title = "Reconsider disabling ads",
    .Content = "We earn very little revenue from the ads, disabling ads would not give us any revenue. You can support our project by donating to us, go to the about page.",
    .PrimaryButtonText = "I don't care, disable ads",
    .CloseButtonText = "I'll allow ads",
    .DefaultButton = ContentDialogButton.Close
    }
            Dim result As ContentDialogResult = Await HideAdDialog.ShowAsync()
            If result = ContentDialogResult.Primary Then
                'hide ads / toggel switch - FALSE
                asSettings.Settings.Item("settingShowAds").Value = False
                cAppConfig.Save(ConfigurationSaveMode.Modified)
                picboxSettingsAd.Visibility = Visibility.Collapsed
                picboxAboutAd.Visibility = Visibility.Collapsed
            Else 'when the allows ads instead of disableing
                toggleswitchAds.IsOn = True
                asSettings.Settings.Item("settingShowAds").Value = True
                cAppConfig.Save(ConfigurationSaveMode.Modified)
            End If
        Else
            asSettings.Settings.Item("settingShowAds").Value = True
            cAppConfig.Save(ConfigurationSaveMode.Modified)
            'show ads / toggel switch - TRUE
            procedureLoadAds()
            toggleswitchAds.IsOn = True
            picboxAboutAd.Visibility = Visibility.Visible
            picboxSettingsAd.Visibility = Visibility.Visible
        End If
    End Sub

    Private Sub procedureLoad_TVPlaylist()
        Try
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.Hide()
            lstbxFMNames.Items.Clear()
            lstbxFMLinks.Items.Clear()
            lstbxTVNames.Items.Clear()
            lstbxTVLinks.Items.Clear()
            lblDVRRecordingsCount.Text = "0 recordings"
            lblTVChannelsCount.Text = "0 channels"
            lblRadioChannelsCount.Text = "0 channels"
            procedureHideUiForLoad()
            varPlaylistDownloadMode = "tv"
            playlistdownloader.DownloadFileAsync(New Uri("https://pastebin.com/raw/ey6A1gss"), playlistPath + "tempdata.bikloTemp")
        Catch ex As Exception
            MsgBox(ex.Message.ToString)
            procedureHideUi()
        End Try
    End Sub

    Private Sub procedureLoad_FMPlaylist()
        Try
            procedureHideUiForLoad()
            varPlaylistDownloadMode = "fm"
            playlistdownloader.DownloadFileAsync(New Uri("https://pastebin.com/raw/8zeSvZzM"), playlistPath + "tempdata.bikloTemp")
        Catch ex As Exception
            MsgBox(ex.Message.ToString)
            procedureHideUi()
        End Try
    End Sub

    Private Async Sub playlistdownloader_DownloadFileCompleted(sender As Object, e As AsyncCompletedEventArgs) Handles playlistdownloader.DownloadFileCompleted
        If Not e.Cancelled AndAlso e.Error Is Nothing Then
            If varPlaylistDownloadMode = "tv" Then
                lstbxTemp.Items.Clear()
                file = New IO.StreamReader(playlistPath + "tempdata.bikloTemp")
                While file.Peek() > -1
                    lstbxTemp.Items.Add(file.ReadLine)
                End While
                file.Close()
                file.Dispose()
                Dim nextchar As Integer
                Dim str As String
                For count = 0 To lstbxTemp.Items.Count - 1
                    str = ""
                    nextchar = 0
                    'listbox which contain combined string
                    lstbxTemp.SelectedIndex = count
                    Do Until lstbxTemp.SelectedItem(nextchar) = "|"
                        str += lstbxTemp.SelectedItem(nextchar)
                        nextchar += 1
                    Loop
                    'Name list
                    lstbxTVNames.Items.Add(str)
                    str = ""
                    nextchar += 1
                    Do Until lstbxTemp.SelectedItem(nextchar) = "#"
                        str += lstbxTemp.SelectedItem(nextchar)
                        nextchar += 1
                    Loop
                    'other list
                    lstbxTVLinks.Items.Add(str)
                Next
                If lstbxTemp.Items.Count = 1 Then
                    lblTVChannelsCount.Text = "1 channel"
                Else
                    lblTVChannelsCount.Text = lstbxTemp.Items.Count.ToString + " channels"
                End If
                If System.IO.File.Exists(playlistPath + "tempdata.bikloTemp") = True Then
                    System.IO.File.Delete(playlistPath + "tempdata.bikloTemp")
                End If
                lstbxTVNames.SelectedIndex = 0
                procedureLoad_FMPlaylist()

            ElseIf varPlaylistDownloadMode = "fm" Then

                lstbxTemp.Items.Clear()
                file = New IO.StreamReader(playlistPath + "tempdata.bikloTemp")
                While file.Peek() > -1
                    lstbxTemp.Items.Add(file.ReadLine)
                End While
                file.Close()
                file.Dispose()
                Dim nextchar As Integer
                Dim str As String
                For count = 0 To lstbxTemp.Items.Count - 1
                    str = ""
                    nextchar = 0
                    'listbox which contain combined string
                    lstbxTemp.SelectedIndex = count
                    Do Until lstbxTemp.SelectedItem(nextchar) = "|"
                        str += lstbxTemp.SelectedItem(nextchar)
                        nextchar += 1
                    Loop
                    'Name list
                    lstbxFMNames.Items.Add(str)
                    str = ""
                    nextchar += 1
                    Do Until lstbxTemp.SelectedItem(nextchar) = "#"
                        str += lstbxTemp.SelectedItem(nextchar)
                        nextchar += 1
                    Loop
                    'other list
                    lstbxFMLinks.Items.Add(str)
                Next
                If lstbxTemp.Items.Count = 1 Then
                    lblRadioChannelsCount.Text = "1 channel"
                Else
                    lblRadioChannelsCount.Text = lstbxTemp.Items.Count.ToString + " channels"
                End If
                If System.IO.File.Exists(playlistPath + "tempdata.bikloTemp") = True Then
                    System.IO.File.Delete(playlistPath + "tempdata.bikloTemp")
                End If
                'SearchTVList.Clear()
                'SearchTVListLower.Clear()
                'For Each item As String In lstbxTVNames.Items
                '    SearchTVList.Add(item)
                '    SearchTVListLower.Add(item.ToLower)
                'Next
                lstbxFMNames.SelectedIndex = 0
                lstbxMenu.SelectedIndex = 0
                playlistdownloader.CancelAsync()
                lstbxTVNames.ScrollIntoView(lstbxTVNames.SelectedItem)
                lstbxFMNames.ScrollIntoView(lstbxFMNames.SelectedItem)
                procedureSetUpRecordingsFolder()
                procedureShowUi()
            End If
        Else
            Dim NoInternetDialog As New ContentDialog With {
   .Title = "No internet!",
   .Content = "You are not connected to the internet. In order to work, Biklo needs an active internet connection. Connect to a network and try again.",
   .PrimaryButtonText = "Reload",
   .SecondaryButtonText = "Go offline",
   .DefaultButton = ContentDialogButton.Primary
   }
            Dim result As ContentDialogResult = Await NoInternetDialog.ShowAsync()
            If result = ContentDialogResult.Primary Then
                playlistdownloader.CancelAsync()
                procedureLoad_TVPlaylist()
            ElseIf result = ContentDialogResult.Secondary Then
                'Process.Start("ncpa.cpl")
                'winformhostVLCPlayer.Visibility = Visibility.Visible
                'procedureLoad_TVPlaylist()
                IsOffline = True
                procedureShowUi()
                procedureSetUpRecordingsFolder()
                lstbxMenu.SelectedIndex = 3
                wrappanelTV.Visibility = Visibility.Hidden
                wrappanelRadio.Visibility = Visibility.Hidden
                lblRadioChannelsCount.Visibility = Visibility.Hidden
                lblTVChannelsCount.Visibility = Visibility.Hidden
                lstbxTVNames.Visibility = Visibility.Hidden
                lstbxFMNames.Visibility = Visibility.Hidden
                lblTVOffline.Visibility = Visibility.Visible
                lblRadioOffline.Visibility = Visibility.Visible
                lblTitle.Text = My.Application.Info.Title.ToString + " [Offline Mode]"
            End If
            'MsgBox(e.Error.ToString)
        End If
    End Sub
    Private Sub procedureHideUi()
        'frmBiklo.IsEnabled = False
        gridTabPageControl.Visibility = Visibility.Hidden
        lstbxMenu.Visibility = Visibility.Hidden
        gridControls.Visibility = Visibility.Hidden
        prgrssbrLoading.Visibility = Visibility.Hidden
        picbxLogo.Visibility = Visibility.Hidden
        prgrssbrLoading.IsActive = False
    End Sub
    Private Sub procedureHideUiForLoad()
        'frmBiklo.IsEnabled = False
        gridTabPageControl.Visibility = Visibility.Hidden
        lstbxMenu.Visibility = Visibility.Hidden
        gridControls.Visibility = Visibility.Hidden
        prgrssbrLoading.Visibility = Visibility.Visible
        picbxLogo.Visibility = Visibility.Visible
        prgrssbrLoading.IsActive = True
    End Sub
    Private Sub procedureShowUi()
        frmBiklo.IsEnabled = True
        gridTabPageControl.Visibility = Visibility.Visible
        lstbxMenu.Visibility = Visibility.Visible
        gridControls.Visibility = Visibility.Visible
        prgrssbrLoading.Visibility = Visibility.Hidden
        picbxLogo.Visibility = Visibility.Hidden
        wrappanelTV.Visibility = Visibility.Visible
        wrappanelRadio.Visibility = Visibility.Visible
        lblRadioChannelsCount.Visibility = Visibility.Visible
        lblTVChannelsCount.Visibility = Visibility.Visible
        lstbxTVNames.Visibility = Visibility.Visible
        lstbxFMNames.Visibility = Visibility.Visible
        lblTVOffline.Visibility = Visibility.Hidden
        lblRadioOffline.Visibility = Visibility.Hidden
        prgrssbrLoading.IsActive = False
    End Sub

    Private Sub radiobtnUseSystemColour_Checked(sender As Object, e As RoutedEventArgs) Handles radiobtnUseSystemColour.Checked
        'load the settings file and save the "usesystemcolour"
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        asSettings.Settings.Item("settingUseSystemAccentColour").Value = True
        ThemeManager.Current.AccentColor = Nothing
        cmbbxAccentColour.IsEnabled = False
        radiobtnUseFromColour.IsChecked = False
        gridControls.Background = SystemParameters.WindowGlassBrush
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Sub radiobtnUseFromColour_Checked(sender As Object, e As RoutedEventArgs) Handles radiobtnUseFromColour.Checked
        'load the settings file and save the "usecoloursawtch"
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        asSettings.Settings.Item("settingUseSystemAccentColour").Value = False
        cmbbxAccentColour.IsEnabled = True
        radiobtnUseSystemColour.IsChecked = False
        procedureSetAccentColour()
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Sub cmbbxAccentColour_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles cmbbxAccentColour.SelectionChanged
        'load the settings file and save the "coloursawtch" index number
        cAppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory & "\Biklo App.exe")
        asSettings = cAppConfig.AppSettings
        procedureSetAccentColour()
        cAppConfig.Save(ConfigurationSaveMode.Modified)
    End Sub

    Private Sub procedureSetAccentColour()
        If cmbbxAccentColour.SelectedIndex = 0 Then
            'default greay
            ThemeManager.Current.AccentColor = Colors.Gray
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 62, 62, 62))
            asSettings.Settings.Item("settingColourSwatch").Value = 0
        ElseIf cmbbxAccentColour.SelectedIndex = 1 Then
            'yellow
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 212, 170, 0)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 170, 136, 0))
            asSettings.Settings.Item("settingColourSwatch").Value = 1
        ElseIf cmbbxAccentColour.SelectedIndex = 2 Then
            'orange
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 170, 68, 0)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 170, 68, 0))
            asSettings.Settings.Item("settingColourSwatch").Value = 2
        ElseIf cmbbxAccentColour.SelectedIndex = 3 Then
            'rose
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 170, 0, 0)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 170, 0, 0))
            asSettings.Settings.Item("settingColourSwatch").Value = 3
        ElseIf cmbbxAccentColour.SelectedIndex = 4 Then
            'plum
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 85, 0, 0)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 85, 0, 0))
            asSettings.Settings.Item("settingColourSwatch").Value = 4
        ElseIf cmbbxAccentColour.SelectedIndex = 5 Then
            'blue
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 0, 97, 174)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 0, 97, 174))
            asSettings.Settings.Item("settingColourSwatch").Value = 5
        ElseIf cmbbxAccentColour.SelectedIndex = 6 Then
            'teal
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 44, 160, 137)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 44, 160, 137))
            asSettings.Settings.Item("settingColourSwatch").Value = 6
        ElseIf cmbbxAccentColour.SelectedIndex = 7 Then
            'brown
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 72, 55, 62)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 72, 55, 62))
            asSettings.Settings.Item("settingColourSwatch").Value = 7
        ElseIf cmbbxAccentColour.SelectedIndex = 8 Then
            'green
            ThemeManager.Current.AccentColor = Color.FromArgb(255, 0, 128, 0)
            gridControls.Background = New SolidColorBrush(Color.FromArgb(255, 0, 128, 0))
            asSettings.Settings.Item("settingColourSwatch").Value = 8
        End If
    End Sub

    Private Sub lstbxTVNames_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstbxTVNames.SelectionChanged
        lstbxTVLinks.SelectedIndex = lstbxTVNames.SelectedIndex
    End Sub

    Private Sub lstbxFMNames_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstbxFMNames.SelectionChanged
        lstbxFMLinks.SelectedIndex = lstbxFMNames.SelectedIndex
    End Sub

    Private Sub btnReload_Click(sender As Object, e As RoutedEventArgs) Handles btnReload.Click
        procedureHideUi()
        'Threading.Thread.Sleep(650)
        procedurePlayerStop()
        procedureLoad_TVPlaylist()
        procedureSetUpRecordingsFolder()
        lblTitle.Text = My.Application.Info.Title.ToString
        IsOffline = False
    End Sub

    Public Sub lstbxTVNames_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs) Handles lstbxTVNames.MouseDoubleClick
        If lstbxTVLinks.SelectedItem <> Nothing Then
            If isRecording = True Then
                MessageBox.Show("Uh uh! A recording is in progress. Stop the recording and start playing the " + lstbxTVNames.SelectedItem.ToString + " channel.",
"Recording in progress...",
MessageBoxButtons.OK,
MessageBoxIcon.Information,
MessageBoxDefaultButton.Button1)
            ElseIf lstbxTVNames.SelectedItem IsNot nowPlaying Then
                procedureLoadTVChannelToPlayer()
            ElseIf isRecording = False And lstbxTVNames.SelectedItem IsNot nowPlaying Then
                procedureLoadTVChannelToPlayer()
            End If
        Else
            lstbxTVNames.SelectedItem = 0
        End If
    End Sub

    Public Sub lstbxFMNames_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs) Handles lstbxFMNames.MouseDoubleClick
        If lstbxFMLinks.SelectedItem <> Nothing Then
            If isRecording = True Then
                MessageBox.Show("Uh uh! A recording is in progress. Stop the recording and start playing the " + lstbxFMNames.SelectedItem.ToString + " channel.",
        "Recording in progress...",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information,
        MessageBoxDefaultButton.Button1)
            ElseIf lstbxFMNames.SelectedItem IsNot nowPlaying Then
                procedureLoadFMChannelToPlayer()
            ElseIf isRecording = False And lstbxFMNames.SelectedItem IsNot nowPlaying Then
                procedureLoadFMChannelToPlayer()
            End If
        Else
            lstbxFMNames.SelectedItem = 0
        End If
    End Sub

    Private Sub btnControlsStop_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsStop.Click
        procedurePlayerStop()
    End Sub

    Private Sub btnTVPlay_Click(sender As Object, e As RoutedEventArgs) Handles btnTVPlay.Click
        If lstbxTVLinks.SelectedItem <> Nothing Then
            If isRecording = True Then
                MessageBox.Show("Uh uh! A recording is in progress. Stop the recording and start playing the " + lstbxTVNames.SelectedItem.ToString + " channel.",
"Recording in progress...",
MessageBoxButtons.OK,
MessageBoxIcon.Information,
MessageBoxDefaultButton.Button1)
            ElseIf lstbxTVNames.SelectedItem IsNot nowPlaying Then
                procedureLoadTVChannelToPlayer()
            ElseIf isRecording = False And lstbxTVNames.SelectedItem IsNot nowPlaying Then
                procedureLoadTVChannelToPlayer()
            End If
        Else
            lstbxTVNames.SelectedItem = 0
        End If
    End Sub
    Private Sub procedureLoadTVChannelToPlayer()
        Try

            'frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiTV")
            Dim myUri = New Uri(lstbxTVLinks.SelectedItem.ToString)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.stop()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.clear()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.add(myUri.ToString)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.play()
            frmHostVideoPlayer.communicator.picbxBackround.Hide()
            rowControlsPanel.Height = New GridLength(100, GridUnitType.Star)
            lstbxMenu.SelectedIndex = 4
            btnControlsPlay.IsChecked = False
            btnControlsPlay.ToolTip = "Pause"
            varStreamType = "tv"
            varIsStopped = False
            nowPlaying = lstbxTVNames.SelectedItem.ToString
            nowPlayinglink = lstbxTVLinks.SelectedItem.ToString
            'frmHostVideoPlayer.communicator.axvlcVideoPlayer.Show()
            btnControlsPrevious.IsEnabled = True
            btnControlsRewind.IsEnabled = False
            btnControlsStop.IsEnabled = True
            btnControlsPlay.IsEnabled = False
            btnControlsRecord.IsEnabled = True
            btnControlsFastForward.IsEnabled = False
            btnControlsSkip.IsEnabled = True
            btnControlsFullscreen.IsEnabled = True
            btnControlsHQ.IsEnabled = True
            btnControlsInfo.IsEnabled = True
            btnControlsStop.FontSize = 30
            btnControlsPrevious.Visibility = Visibility.Visible
            btnControlsRewind.Visibility = Visibility.Collapsed
            btnControlsStop.Visibility = Visibility.Visible
            btnControlsPlay.Visibility = Visibility.Collapsed
            btnControlsRecord.Visibility = Visibility.Visible
            btnControlsFastForward.Visibility = Visibility.Collapsed
            btnControlsSkip.Visibility = Visibility.Visible
            btnControlsHQ.Visibility = Visibility.Visible
            btnControlsFullscreen.Visibility = Visibility.Visible
            TaskbarItemInfo.ThumbButtonInfos(2).IsEnabled = True
            TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = False
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPlay")
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString,'"Rats! We could not find a link to the stream or the link is invalid.",
            "TV URI parsing error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1)
            'rowControlsPanel.Height = New GridLength(0, GridUnitType.Star)
        End Try
    End Sub

    Private Sub procedureLoadFMChannelToPlayer()
        Try
            'frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiFM")
            Dim myUri As New Uri(lstbxFMLinks.SelectedItem.ToString)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.stop()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.clear()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.add(myUri.ToString)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.play()
            frmHostVideoPlayer.communicator.picbxBackround.Show()
            rowControlsPanel.Height = New GridLength(100, GridUnitType.Star)
            btnControlsPlay.IsChecked = True
            lstbxMenu.SelectedIndex = 1
            varStreamType = "fm"
            varIsStopped = False
            nowPlaying = lstbxFMNames.SelectedItem.ToString
            nowPlayinglink = lstbxFMLinks.SelectedItem.ToString
            btnControlsPlay.Content = "" 'show the pauseicon
            btnControlsPlay.ToolTip = "Pause"
            varIsPlaying = True
            btnControlsPrevious.IsEnabled = True
            btnControlsRewind.IsEnabled = True
            btnControlsStop.IsEnabled = True
            btnControlsPlay.IsEnabled = True
            btnControlsRecord.IsEnabled = True
            btnControlsFastForward.IsEnabled = True
            btnControlsSkip.IsEnabled = True
            btnControlsFullscreen.IsEnabled = False
            btnControlsHQ.IsEnabled = True
            btnControlsInfo.IsEnabled = True
            btnControlsStop.FontSize = 20
            btnControlsPrevious.Visibility = Visibility.Visible
            btnControlsRewind.Visibility = Visibility.Visible
            btnControlsStop.Visibility = Visibility.Visible
            btnControlsPlay.Visibility = Visibility.Visible
            btnControlsRecord.Visibility = Visibility.Visible
            btnControlsFastForward.Visibility = Visibility.Visible
            btnControlsSkip.Visibility = Visibility.Visible
            btnControlsHQ.Visibility = Visibility.Visible
            btnControlsFullscreen.Visibility = Visibility.Collapsed
            TaskbarItemInfo.ThumbButtonInfos(2).IsEnabled = True
            TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = True
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPause")
        Catch ex As Exception
            MessageBox.Show("Rats! We could not find a link to the stream or the link is invalid.",
        "Radio URI parsing error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information,
        MessageBoxDefaultButton.Button1)
            'rowControlsPanel.Height = New GridLength(0, GridUnitType.Star)
        End Try
    End Sub

    Private Sub btnFMPlay_Click(sender As Object, e As RoutedEventArgs) Handles btnFMPlay.Click
        If lstbxFMLinks.SelectedItem <> Nothing Then
            If isRecording = True Then
                MessageBox.Show("Uh uh! A recording is in progress. Stop the recording and start playing the " + lstbxFMNames.SelectedItem.ToString + " channel.",
        "Recording in progress...",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information,
        MessageBoxDefaultButton.Button1)
            ElseIf lstbxFMNames.SelectedItem IsNot nowPlaying Then
                procedureLoadFMChannelToPlayer()
            ElseIf isRecording = False And lstbxFMNames.SelectedItem IsNot nowPlaying Then
                procedureLoadFMChannelToPlayer()
            End If
        Else
            lstbxFMNames.SelectedItem = 0
        End If
    End Sub

    Public Sub procedurePlayerStop()
        If isRecording = True Then
            Dim result As DialogResult = MessageBox.Show("Stopping the stream would also stop the recording. Are you sure you want to stop the stream and the recording?",
            "Stop stream while recording?",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1)
            If result = Forms.DialogResult.Yes Then
                procedureRecordStream()
                procedurePlayerStop()
            Else
                Exit Sub
            End If
        Else
            'TintOpacity = 0.6
            btnControlsPlay.IsChecked = False
            btnControlsRecord.IsChecked = False
            frmBiklo.TaskbarItemInfo.Overlay = Nothing
            frmHostVideoPlayer.communicator.picbxBackround.Show()
            TaskbarItemInfo.ThumbButtonInfos(2).IsEnabled = False
            TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = False
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPlay")
            varIsStopped = True
            isRecording = False
            nowPlaying = ""
            nowPlayinglink = ""
            RecordFileName = ""
            If lstbxMenu.SelectedIndex = 4 Then
                If varStreamType = "tv" Then
                    lstbxMenu.SelectedIndex = 0
                ElseIf varStreamType = "fm" Then
                    lstbxMenu.SelectedIndex = 1
                ElseIf varStreamType = "dvr" Then
                    lstbxMenu.SelectedIndex = 3
                End If
            End If
            btnControlsPlay.ToolTip = "Pause"
            btnControlsPlay.Content = "" 'show the playicon
            varIsPlaying = False
            varStreamType = "null"
            btnControlsPrevious.IsEnabled = False
            btnControlsRewind.IsEnabled = False
            btnControlsStop.IsEnabled = False
            btnControlsPlay.IsEnabled = False
            btnControlsRecord.IsEnabled = False
            btnControlsFastForward.IsEnabled = False
            btnControlsSkip.IsEnabled = False
            btnControlsFullscreen.IsEnabled = False
            btnControlsHQ.IsEnabled = False
            btnControlsInfo.IsEnabled = False
            btnControlsStop.FontSize = 20
            btnControlsPrevious.Visibility = Visibility.Visible
            btnControlsRewind.Visibility = Visibility.Visible
            btnControlsStop.Visibility = Visibility.Visible
            btnControlsPlay.Visibility = Visibility.Visible
            btnControlsRecord.Visibility = Visibility.Visible
            btnControlsFastForward.Visibility = Visibility.Visible
            btnControlsSkip.Visibility = Visibility.Visible
            btnControlsHQ.Visibility = Visibility.Visible
            btnControlsFullscreen.Visibility = Visibility.Visible
            'frmHostVideoPlayer.communicator.axvlcVideoPlayer.Hide()
            procedureCheckVLCProcessAndKill()
            'Threading.Thread.Sleep(250)
            rowControlsPanel.Height = New GridLength(0, GridUnitType.Star)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.stop()
        End If
    End Sub

    Private Sub btnControlsRewind_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsRewind.Click
        If frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time > 5000 Then
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time -= 5000
        Else
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time = 0
        End If
    End Sub

    Private Sub btnControlsFastForward_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsFastForward.Click
        Dim checklength As Integer
        checklength = frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.length - frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time
        If checklength > 5000 Then
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time += 5000
        Else
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.time = frmHostVideoPlayer.communicator.axvlcVideoPlayer.input.length
        End If
    End Sub

    Private Sub btnControlsRecord_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsRecord.Click
        procedureRecordStream()
    End Sub

    Private Sub MainWindow_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        If isRecording = True Then
            procedureRecordStream()
        End If
        notifyIcon1.Visible = False
        If System.IO.File.Exists(playlistPath + "tempdata.bikloTemp") = True Then
            System.IO.File.Delete(playlistPath + "tempdata.bikloTemp")
        End If
        procedureCheckVLCProcessAndKill()
        End
    End Sub
    Private Sub procedureCheckVLCProcessAndKill()
        Dim runningvlc As Process
        Dim runningvlcs As Process() = Process.GetProcessesByName("vlc") 'creates an array with all running processes with the same name
        For Each runningvlc In runningvlcs
            runningvlc.Kill()
        Next
        Threading.Thread.Sleep(250)
    End Sub

    Private Sub btnControlsPlay_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsPlay.Click
        procedureTogglePlayButton()
    End Sub

    Private Sub procedureTogglePlayButton()
        If varIsPlaying = False Then
            btnControlsPlay.Content = "" 'show the pauseicon
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.play()
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPause")
            If varStreamType <> "dvr" Then
                btnControlsRecord.IsEnabled = True
            End If
            btnControlsPlay.ToolTip = "Pause"
            btnControlsPlay.IsChecked = True
            varIsPlaying = True
        Else
            btnControlsPlay.Content = "" 'show the playicon
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.pause()
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPlay")
            If varStreamType <> "dvr" Then
                btnControlsRecord.IsEnabled = False
            End If
            btnControlsPlay.ToolTip = "Play"
            btnControlsPlay.IsChecked = False
            varIsPlaying = False
        End If
    End Sub
    Private Sub procedureRecordStream()
        Try
            procedureCheckVLCProcessAndKill()
            Dim myfilename As String = ""
            notifyIcon1.Visible = False
            notifyIcon1.Visible = True
            If Not System.IO.Directory.Exists(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\") Then
                System.IO.Directory.CreateDirectory(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\")
            End If
            If isRecording = False Then
                streamrecorder.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory.ToString + "\libvlc\vlc.exe"
                'Dim ChildFolder As String = Strings.Left(AppDomain.CurrentDomain.BaseDirectory.ToString, AppDomain.CurrentDomain.BaseDirectory.Count - 1) 'goes one folder up
                'Dim ParentFolder As String = System.IO.Directory.GetParent(ChildFolder).FullName
                If varStreamType = "tv" Then
                    myfilename = AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + nowPlaying + Format(Now, "-yyyy-MM-dd HH-mm-ss").ToString + ".mkv"
                    RecordFileName = nowPlaying + Format(Now, "-yyyy-MM-dd HH-mm-ss").ToString + ".mkv"
                    streamrecorder.StartInfo.Arguments = "-vvv " + nowPlayinglink.ToString + " --sout file/ts:""" & myfilename & """ -Idummy --dummy-quiet"
                    streamrecorder.Start
                ElseIf varStreamType = "fm" Then
                    myfilename = AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + nowPlaying + Format(Now, "-yyyy-MM-dd HH-mm-ss").ToString + ".flac"
                    RecordFileName = nowPlaying + Format(Now, "-yyyy-MM-dd HH-mm-ss").ToString + ".flac"
                    streamrecorder.StartInfo.Arguments = "-vvv " + nowPlayinglink.ToString + " --sout file/ts:""" & myfilename & """ -Idummy --dummy-quiet"
                    streamrecorder.Start
                End If
                If lstbxMenu.SelectedIndex = 3 Then
                    If varStreamType = "tv" Then
                        lstbxMenu.SelectedIndex = 4
                    ElseIf varStreamType = "fm" Then
                        lstbxMenu.SelectedIndex = 1
                    ElseIf varStreamType = "dvr" Then
                        lstbxMenu.SelectedIndex = 3
                    End If
                End If
                btnControlsRecord.IsChecked = True
                btnControlsRecord.ToolTip = "Stop recording?"
                btnControlsPrevious.IsEnabled = False
                btnControlsRewind.IsEnabled = False
                btnControlsFastForward.IsEnabled = False
                btnControlsPlay.IsEnabled = False
                btnControlsSkip.IsEnabled = False
                btnControlsHQ.IsEnabled = False
                TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = False
                isRecording = True
                btnControlsRecord.Content = "" 'show "recording..."
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info
                notifyIcon1.BalloonTipTitle = "Recording has started..."
                notifyIcon1.BalloonTipText = nowPlaying.ToString + " is recording right now. Some functions have been disabled, they will be enabled after stopping the recording."
                notifyIcon1.ShowBalloonTip(100)
            Else
                btnControlsRecord.IsChecked = False
                btnControlsRecord.ToolTip = "Start recording?"
                btnControlsPrevious.IsEnabled = True
                btnControlsRewind.IsEnabled = True
                btnControlsPlay.IsEnabled = True
                btnControlsFastForward.IsEnabled = True
                btnControlsSkip.IsEnabled = True
                btnControlsHQ.IsEnabled = True
                isRecording = False
                TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = True
                btnControlsRecord.Content = "" 'show the "record" icon
                procedureCheckVLCProcessAndKill()
                Threading.Thread.Sleep(250)
                Dim fi As New IO.FileInfo(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + RecordFileName)
                Dim exists As Boolean = fi.Exists
                Dim size As Long = fi.Length 'get file size
                If fi.Exists Then
                    If size < 1024 Then '1kB
                        IO.File.Delete(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + RecordFileName)
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Warning
                        notifyIcon1.BalloonTipTitle = "This recording has not been saved..."
                        notifyIcon1.BalloonTipText = "In order to prevent filling up your storage by empty recordings, recordings with less than 1KB will be deleted."
                        notifyIcon1.ShowBalloonTip(100)
                        procedureSetUpRecordingsFolder()
                    Else
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Info
                        notifyIcon1.BalloonTipTitle = "Recording has been saved..."
                        notifyIcon1.BalloonTipText = "Your recording has successfully saved as """ + RecordFileName.ToString + """. You can go to the DVR section/DVR folder to see your recordings."
                        notifyIcon1.ShowBalloonTip(100)
                        procedureSetUpRecordingsFolder()
                    End If
                End If
            End If
        Catch ex As Exception
            If ex.Message.ToString <> "Access is denied" Then
                MessageBox.Show("We could not find the recorder, unable to perform recoding! Re-install the application.",
"No recorder found",
MessageBoxButtons.OK,
MessageBoxIcon.Exclamation,
MessageBoxDefaultButton.Button1)
            Else
                MessageBox.Show(ex.Message.ToString,
"Err",
MessageBoxButtons.OK,
MessageBoxIcon.Exclamation,
MessageBoxDefaultButton.Button1)
            End If
        End Try
    End Sub

    Private Sub txtbxTVSearch_TextChanged(sender As AutoSuggestBox, args As AutoSuggestBoxTextChangedEventArgs) Handles txtbxTVSearch.TextChanged
        If String.IsNullOrEmpty(txtbxTVSearch.Text.Trim()) = False Then
            procedureSearchTVListBox()
        Else
            lstbxTVSearch.Visibility = Visibility.Collapsed
        End If
    End Sub
    Private Sub procedureSearchTVListBox()
        If String.IsNullOrEmpty(txtbxTVSearch.Text.Trim()) = False Then
            Dim items = From it In lstbxTVNames.Items.Cast(Of Object)() Where it.ToString().IndexOf(txtbxTVSearch.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0
            Dim matchingItemList As List(Of Object) = items.ToList()
            lstbxTVSearch.BeginInit()
            lstbxTVSearch.Items.Clear()
            For Each item In matchingItemList
                lstbxTVSearch.Items.Add(item)
            Next
            lstbxTVSearch.EndInit()
        Else
            lstbxTVSearch.Visibility = Visibility.Collapsed
        End If
        Try
            ' if found
            lstbxTVSearch.Visibility = Visibility.Visible
        Catch ex As Exception
            'not found
            lstbxTVSearch.Visibility = Visibility.Collapsed
        End Try
    End Sub

    Private Sub lstbxTVSearch_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstbxTVSearch.SelectionChanged
        lstbxTVNames.SelectedItem = lstbxTVSearch.SelectedItem
        lstbxTVNames.ScrollIntoView(lstbxTVNames.SelectedItem)
        lstbxTVSearch.Visibility = Visibility.Collapsed
    End Sub

    Private Sub lstbxTVNames_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lstbxTVNames.MouseUp
        lstbxTVSearch.Visibility = Visibility.Collapsed
        txtbxTVSearch.Text = ""
    End Sub

    Private Sub txtbxFMSearch_TextChanged(sender As AutoSuggestBox, args As AutoSuggestBoxTextChangedEventArgs) Handles txtbxFMSearch.TextChanged
        If String.IsNullOrEmpty(txtbxFMSearch.Text.Trim()) = False Then
            procedureSearchFMListBox()
        Else
            lstbxFMSearch.Visibility = Visibility.Collapsed
        End If
    End Sub
    Private Sub procedureSearchFMListBox()
        If String.IsNullOrEmpty(txtbxFMSearch.Text.Trim()) = False Then
            Dim items = From it In lstbxFMNames.Items.Cast(Of Object)() Where it.ToString().IndexOf(txtbxFMSearch.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0
            Dim matchingItemList As List(Of Object) = items.ToList()
            lstbxFMSearch.BeginInit()
            lstbxFMSearch.Items.Clear()
            For Each item In matchingItemList
                lstbxFMSearch.Items.Add(item)
            Next
            lstbxFMSearch.EndInit()
        Else
            lstbxFMSearch.Visibility = Visibility.Collapsed
        End If
        Try
            ' if found
            lstbxFMSearch.Visibility = Visibility.Visible
        Catch ex As Exception
            'not found
            lstbxTVSearch.Visibility = Visibility.Collapsed
        End Try
    End Sub

    Private Sub lstbxFMSearch_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles lstbxFMSearch.SelectionChanged
        lstbxFMNames.SelectedItem = lstbxFMSearch.SelectedItem
        lstbxFMNames.ScrollIntoView(lstbxFMNames.SelectedItem)
        lstbxFMSearch.Visibility = Visibility.Collapsed
    End Sub

    Private Sub lstbxFMNames_MouseUp(sender As Object, e As MouseButtonEventArgs) Handles lstbxFMNames.MouseUp
        lstbxFMSearch.Visibility = Visibility.Collapsed
        txtbxFMSearch.Text = ""
    End Sub
    Private Sub procedureSetUpRecordingsFolder()
        Try
            lstbxDVRNames.Items.Clear()
            lstbxDVRNames.Visibility = Visibility.Visible
            wrappanelDVR.Visibility = Visibility.Visible
            lblDVRRecordingsCount.Visibility = Visibility.Visible
            lblDVREmpty.Visibility = Visibility.Collapsed
            Dim totalsize As ULong
            Dim folderpath = AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\"
            Dim directoryfiles As String() = Directory.GetFiles(folderpath)
            For Each singlefile As String In directoryfiles
                Dim fi As New IO.FileInfo(singlefile)
                Dim exists As Boolean = fi.Exists
                Dim size As Long = fi.Length 'get file size
                If singlefile.ToString.Contains(".mkv") Or singlefile.ToString.Contains(".flac") Then
                    lstbxDVRNames.Items.Add(Mid(singlefile, folderpath.Length + 1, singlefile.Length))
                    If fi.Exists Then
                        totalsize += size
                    End If
                End If
            Next

            Dim x As Integer : x = 0
            Dim sizeSuffix As String : sizeSuffix = ""
            Dim sizeResult As Single : sizeResult = totalsize

            Do Until Int(sizeResult) < 1000
                x = x + 1
                sizeResult = sizeResult / 1024
            Loop

            sizeResult = Math.Round(sizeResult, 2)

            Select Case x
                Case 0
                    sizeSuffix = "Bytes"
                Case 1 'KiloBytes
                    sizeSuffix = "KB"
                Case 2 'MegaBytes
                    sizeSuffix = "MB"
                Case 3 'GigaBytes
                    sizeSuffix = "GB"
                Case 4 'TeraBytes
                    sizeSuffix = "TB"
                Case 5 'PetaBytes
                    sizeSuffix = "PB"
                Case 6 'ExaBytes
                    sizeSuffix = "EB"
                Case 7 'ZettaBytes
                    sizeSuffix = "ZB"
                Case 8 'YottaBytes
                    sizeSuffix = "YB"
                Case Else
                    sizeSuffix = "Too big to compute :)"
            End Select

            'Threading.Thread.Sleep(250)

            If lstbxDVRNames.Items.Count = 1 Then
                lblDVRRecordingsCount.Text = "1 item   |   Size: " + Format(sizeResult, "#,##0.00") & " " & sizeSuffix
            ElseIf lstbxDVRNames.Items.Count = 0 Then
                lstbxDVRNames.Visibility = Visibility.Collapsed
                wrappanelDVR.Visibility = Visibility.Collapsed
                lblDVRRecordingsCount.Visibility = Visibility.Collapsed
                lblDVREmpty.Visibility = Visibility.Visible
            Else
                lblDVRRecordingsCount.Text = lstbxDVRNames.Items.Count.ToString + " items   |   Size: " + Format(sizeResult, "#,##0.00") & " " & sizeSuffix
            End If
        Catch ex As Exception
            lstbxDVRNames.Visibility = Visibility.Collapsed
            wrappanelDVR.Visibility = Visibility.Collapsed
            lblDVRRecordingsCount.Visibility = Visibility.Collapsed
            lblDVREmpty.Visibility = Visibility.Visible
        End Try
        Try
            lstbxDVRNames.SelectedIndex = 0
            lstbxDVRNames.ScrollIntoView(lstbxDVRNames.SelectedItem)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub lstbxDVRNames_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs) Handles lstbxDVRNames.MouseDoubleClick
        procedureLoadRecordingToPlayer()
    End Sub
    Private Sub procedureLoadRecordingToPlayer()
        Try
            If lstbxDVRNames.SelectedItem.ToString.Contains(".mkv") Then
                frmHostVideoPlayer.communicator.picbxBackround.Hide()
                frmHostVideoPlayer.communicator.axvlcVideoPlayer.Show()
                btnControlsFullscreen.Visibility = Visibility.Visible
                lstbxMenu.SelectedIndex = 4
            ElseIf lstbxDVRNames.SelectedItem.ToString.Contains(".flac") Then
                frmHostVideoPlayer.communicator.picbxBackround.Show()
                frmHostVideoPlayer.communicator.axvlcVideoPlayer.Hide()
                btnControlsFullscreen.Visibility = Visibility.Collapsed
                lstbxMenu.SelectedIndex = 3
            Else
                MessageBox.Show("This recording is not an identified Biklo recording, this recording could have been a recording made in a previous version of Biklo.
Try playing this recording on a third-party video player.",
            "Unidentified recording",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1)
                procedurePlayerStop()
                Exit Sub
            End If
            rowControlsPanel.Height = New GridLength(100, GridUnitType.Star)
            'frmBiklo.TaskbarItemInfo.Overlay = Me.FindResource("overlay_emojiFM")
            Dim myUri = "file:///" + AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + lstbxDVRNames.SelectedItem
            btnControlsPlay.IsChecked = True
            varStreamType = "dvr"
            varIsStopped = False
            nowPlaying = lstbxDVRNames.SelectedItem.ToString
            nowPlayinglink = ""
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.stop()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.clear()
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.add(myUri.ToString)
            frmHostVideoPlayer.communicator.axvlcVideoPlayer.playlist.play()
            btnControlsPlay.Content = "" 'show the pauseicon
            varIsPlaying = True
            btnControlsPrevious.IsEnabled = True
            btnControlsRewind.IsEnabled = True
            btnControlsStop.IsEnabled = True
            btnControlsPlay.IsEnabled = True
            btnControlsRecord.IsEnabled = False
            btnControlsFastForward.IsEnabled = True
            btnControlsSkip.IsEnabled = True
            btnControlsFullscreen.IsEnabled = True
            btnControlsHQ.IsEnabled = False
            btnControlsInfo.IsEnabled = True
            btnControlsStop.FontSize = 20
            btnControlsPrevious.Visibility = Visibility.Visible
            btnControlsRewind.Visibility = Visibility.Visible
            btnControlsStop.Visibility = Visibility.Visible
            btnControlsPlay.Visibility = Visibility.Visible
            btnControlsRecord.Visibility = Visibility.Visible
            btnControlsFastForward.Visibility = Visibility.Visible
            btnControlsSkip.Visibility = Visibility.Visible
            btnControlsHQ.Visibility = Visibility.Collapsed
            'btnControlsFullscreen.Visibility = Visibility.Visible
            TaskbarItemInfo.ThumbButtonInfos(2).IsEnabled = True
            TaskbarItemInfo.ThumbButtonInfos(1).IsEnabled = True
            TaskbarItemInfo.ThumbButtonInfos(1).ImageSource = Me.FindResource("overlay_emojiPause")
        Catch ex As Exception
            MessageBox.Show("Rats! We could not find a link to the stream or the link is invalid.",
            "Recording URI parsing error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1)
            rowControlsPanel.Height = New GridLength(0, GridUnitType.Star)
        End Try
    End Sub

    Private Sub btnDVRPlay_Click(sender As Object, e As RoutedEventArgs) Handles btnDVRPlay.Click
        If lstbxDVRNames.SelectedItem <> Nothing Then
            procedureLoadRecordingToPlayer()
        Else
            lstbxDVRNames.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnDVRRefresh_Click(sender As Object, e As RoutedEventArgs) Handles btnDVRRefresh.Click
        procedureSetUpRecordingsFolder()
    End Sub

    Private Sub btnDVRDelete_Click(sender As Object, e As RoutedEventArgs) Handles btnDVRDelete.Click
        Try
            If lstbxDVRNames.SelectedItem <> Nothing Then
                Dim result As MessageBoxResult = MessageBox.Show("Are you sure you want to delete """ + lstbxDVRNames.SelectedItem + """?",
           "Delete confirmation",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Information,
           MessageBoxDefaultButton.Button1)
                If result = MessageBoxResult.Yes Then
                    IO.File.Delete(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + lstbxDVRNames.SelectedItem)
                    procedureSetUpRecordingsFolder()
                End If
            Else
                lstbxDVRNames.SelectedIndex = 0
            End If
        Catch ex As Exception
            If ex.Message.ToString.Contains("used by another process") Then
                procedurePlayerStop()
                IO.File.Delete(AppDomain.CurrentDomain.BaseDirectory.ToString + "dvr\" + lstbxDVRNames.SelectedItem)
                procedureSetUpRecordingsFolder()
            Else
                MessageBox.Show(ex.Message.ToString,
               ex.Source.ToString,
               MessageBoxButtons.OK,
               MessageBoxIcon.Information,
               MessageBoxDefaultButton.Button1)
            End If
        End Try
    End Sub

    Private Sub btnControlsVolUp_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsVolUp.Click
        sliderVolume.Value += 5
        lblControlsVolume.Text = sliderVolume.Value
    End Sub

    Private Sub btnControlsVolDown_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsVolDown.Click
        sliderVolume.Value -= 5
        lblControlsVolume.Text = sliderVolume.Value
    End Sub

    Private Sub btnControlsPrevious_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsPrevious.Click
        Try
            If varStreamType = "tv" Then
                lstbxTVNames.SelectedItem = nowPlaying
                If lstbxTVNames.SelectedIndex <> Nothing Then
                    lstbxTVNames.SelectedIndex = lstbxTVNames.SelectedIndex - 1
                    procedureLoadTVChannelToPlayer()
                Else
                    lstbxTVNames.SelectedIndex = 0
                End If
            ElseIf varStreamType = "fm" Then
                lstbxFMNames.SelectedItem = nowPlaying
                If lstbxFMNames.SelectedIndex <> Nothing Then
                    lstbxFMNames.SelectedIndex = lstbxFMNames.SelectedIndex - 1
                    procedureLoadFMChannelToPlayer()
                Else
                    lstbxFMNames.SelectedIndex = 0
                End If
            ElseIf varStreamType = "dvr" Then
                lstbxDVRNames.SelectedItem = nowPlaying
                If lstbxDVRNames.SelectedIndex <> Nothing Then
                    lstbxDVRNames.SelectedIndex = lstbxDVRNames.SelectedIndex - 1
                    procedureLoadRecordingToPlayer()
                Else
                    lstbxDVRNames.SelectedIndex = 0
                End If
            End If
        Catch ex As Exception
            'If varStreamType = "tv" Then
            'ElseIf varStreamType = "fm" Then
            'ElseIf varStreamType = "dvr" Then
            '    lstbxDVRNames.SelectedIndex = 0
            'End If
        End Try
    End Sub

    Private Sub btnControlsSkip_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsSkip.Click
        Try
            If varStreamType = "tv" Then
                lstbxTVNames.SelectedItem = nowPlaying
                If lstbxTVNames.SelectedIndex <> lstbxTVNames.Items.Count - 1 Then
                    lstbxTVNames.SelectedIndex = lstbxTVNames.SelectedIndex + 1
                    procedureLoadTVChannelToPlayer()
                Else
                    lstbxTVNames.SelectedIndex = lstbxTVNames.Items.Count - 1
                End If
            ElseIf varStreamType = "fm" Then
                lstbxFMNames.SelectedItem = nowPlaying
                If lstbxFMNames.SelectedIndex <> lstbxFMNames.Items.Count - 1 Then
                    lstbxFMNames.SelectedIndex = lstbxFMNames.SelectedIndex + 1
                    procedureLoadFMChannelToPlayer()
                Else
                    lstbxFMNames.SelectedIndex = lstbxFMNames.Items.Count - 1
                End If
            ElseIf varStreamType = "dvr" Then
                lstbxDVRNames.SelectedItem = nowPlaying
                If lstbxDVRNames.SelectedIndex <> lstbxDVRNames.Items.Count - 1 Then
                    lstbxDVRNames.SelectedIndex = lstbxDVRNames.SelectedIndex + 1
                    procedureLoadRecordingToPlayer()
                Else
                    lstbxDVRNames.SelectedIndex = lstbxDVRNames.Items.Count - 1
                End If
            End If
        Catch ex As Exception
            'If varStreamType = "tv" Then
            'ElseIf varStreamType = "fm" Then
            'ElseIf varStreamType = "dvr" Then
            '    lstbxDVRNames.SelectedIndex = lstbxDVRNames.Items.Count - 1
            'End If
        End Try
    End Sub
    'Private Sub procedureRefreshSettings()
    '    Try
    '        frmHostVideoPlayer.communicator.axvlcVideoPlayer.video.aspectRatio = AspectRatioValues(cmbxAspectRatio.SelectedIndex)
    '        frmHostVideoPlayer.communicator.axvlcVideoPlayer.video.crop = CropValues(cmbxCrop.SelectedIndex)
    '        Dim integerVol As Integer
    '        integerVol = Math.Round(sliderVolume.Value)
    '        frmHostVideoPlayer.communicator.axvlcVideoPlayer.volume = integerVol
    '        lblControlsVolume.Text = integerVol
    '    Catch ex As Exception
    '    End Try
    'End Sub

    Private Sub btnControlsInfo_Click(sender As Object, e As RoutedEventArgs) Handles btnControlsInfo.Click
        Dim mediainfo = New MediaInfoWindow
        mediainfo.ShowDialog()
    End Sub
End Class