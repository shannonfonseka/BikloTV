<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHostVideoPlayer
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Animation2 As BunifuAnimatorNS.Animation = New BunifuAnimatorNS.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmHostVideoPlayer))
        Me.axvlcVideoPlayer = New AxAXVLC.AxVLCPlugin2()
        Me.buniuiTransition = New BunifuAnimatorNS.BunifuTransition(Me.components)
        Me.picbxBackround = New System.Windows.Forms.PictureBox()
        Me.picbxBlank = New System.Windows.Forms.PictureBox()
        CType(Me.axvlcVideoPlayer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxBackround, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picbxBlank, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'axvlcVideoPlayer
        '
        Me.buniuiTransition.SetDecoration(Me.axvlcVideoPlayer, BunifuAnimatorNS.DecorationType.None)
        Me.axvlcVideoPlayer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.axvlcVideoPlayer.Enabled = True
        Me.axvlcVideoPlayer.Location = New System.Drawing.Point(0, 0)
        Me.axvlcVideoPlayer.Name = "axvlcVideoPlayer"
        Me.axvlcVideoPlayer.OcxState = CType(resources.GetObject("axvlcVideoPlayer.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axvlcVideoPlayer.Size = New System.Drawing.Size(594, 400)
        Me.axvlcVideoPlayer.TabIndex = 0
        '
        'buniuiTransition
        '
        Me.buniuiTransition.AnimationType = BunifuAnimatorNS.AnimationType.VertSlide
        Me.buniuiTransition.Cursor = Nothing
        Animation2.AnimateOnlyDifferences = True
        Animation2.BlindCoeff = CType(resources.GetObject("Animation2.BlindCoeff"), System.Drawing.PointF)
        Animation2.LeafCoeff = 0!
        Animation2.MaxTime = 1.0!
        Animation2.MinTime = 0!
        Animation2.MosaicCoeff = CType(resources.GetObject("Animation2.MosaicCoeff"), System.Drawing.PointF)
        Animation2.MosaicShift = CType(resources.GetObject("Animation2.MosaicShift"), System.Drawing.PointF)
        Animation2.MosaicSize = 0
        Animation2.Padding = New System.Windows.Forms.Padding(0)
        Animation2.RotateCoeff = 0!
        Animation2.RotateLimit = 0!
        Animation2.ScaleCoeff = CType(resources.GetObject("Animation2.ScaleCoeff"), System.Drawing.PointF)
        Animation2.SlideCoeff = CType(resources.GetObject("Animation2.SlideCoeff"), System.Drawing.PointF)
        Animation2.TimeCoeff = 0!
        Animation2.TransparencyCoeff = 0!
        Me.buniuiTransition.DefaultAnimation = Animation2
        '
        'picbxBackround
        '
        Me.picbxBackround.BackgroundImage = Global.BikloTV.My.Resources.Resources.stopBackround
        Me.picbxBackround.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.buniuiTransition.SetDecoration(Me.picbxBackround, BunifuAnimatorNS.DecorationType.None)
        Me.picbxBackround.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picbxBackround.Location = New System.Drawing.Point(0, 0)
        Me.picbxBackround.Name = "picbxBackround"
        Me.picbxBackround.Size = New System.Drawing.Size(594, 400)
        Me.picbxBackround.TabIndex = 1
        Me.picbxBackround.TabStop = False
        '
        'picbxBlank
        '
        Me.picbxBlank.BackgroundImage = Global.BikloTV.My.Resources.Resources.Base
        Me.picbxBlank.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.buniuiTransition.SetDecoration(Me.picbxBlank, BunifuAnimatorNS.DecorationType.None)
        Me.picbxBlank.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picbxBlank.Location = New System.Drawing.Point(0, 0)
        Me.picbxBlank.Name = "picbxBlank"
        Me.picbxBlank.Size = New System.Drawing.Size(594, 400)
        Me.picbxBlank.TabIndex = 2
        Me.picbxBlank.TabStop = False
        Me.picbxBlank.Visible = False
        '
        'frmHostVideoPlayer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.Controls.Add(Me.picbxBackround)
        Me.Controls.Add(Me.axvlcVideoPlayer)
        Me.Controls.Add(Me.picbxBlank)
        Me.buniuiTransition.SetDecoration(Me, BunifuAnimatorNS.DecorationType.None)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.Name = "frmHostVideoPlayer"
        Me.Size = New System.Drawing.Size(594, 400)
        CType(Me.axvlcVideoPlayer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxBackround, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picbxBlank, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents axvlcVideoPlayer As AxAXVLC.AxVLCPlugin2
    Friend WithEvents picbxBackround As Forms.PictureBox
    Friend WithEvents buniuiTransition As BunifuAnimatorNS.BunifuTransition
    Friend WithEvents picbxBlank As Forms.PictureBox
End Class
