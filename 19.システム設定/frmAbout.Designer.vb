<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmAbout
	Inherits CodeArchitects.VB6Library.VB6Form


#Region "Static constructor"

' This static constructor ensures that the VB6 support library be initialized before using current class.
Shared Sub New()
	EnsureVB6LibraryInitialization()
End Sub

#End Region

#Region "Windows Form Designer generated code "

	<System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
		MyBase.New()
		'Create all controls and control arrays.
		InitializeComponents()
	End Sub

	' This method wraps the call to InitializeComponent, but can be called from base class.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overrides Sub InitializeComponents()
		Me.ObjectIsInitializing = True
		InitializeComponent()
		' Initialize control arrays.
		Me.Line1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line1_001, Line1_000)
		Me.ObjectIsInitializing = False
	End Sub

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing Then
				If components IsNot Nothing Then components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	Public Line1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents picIcon As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Command1 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdOK As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdSysInfo As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents LblKeyType As CodeArchitects.VB6Library.VB6Label
	Public WithEvents LblUseLimit As CodeArchitects.VB6Library.VB6Label
	Public WithEvents LBLOwner As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line1_001 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lblDescription As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblTitle As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line1_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lblVersion As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblDisclaimer As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAbout))
        Me.picIcon = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Command1 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdOK = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSysInfo = New CodeArchitects.VB6Library.VB6SSCommand
        Me.LblKeyType = New CodeArchitects.VB6Library.VB6Label
        Me.LblUseLimit = New CodeArchitects.VB6Library.VB6Label
        Me.LBLOwner = New CodeArchitects.VB6Library.VB6Label
        Me.Line1_001 = New CodeArchitects.VB6Library.VB6Line
        Me.lblDescription = New CodeArchitects.VB6Library.VB6Label
        Me.lblTitle = New CodeArchitects.VB6Library.VB6Label
        Me.Line1_000 = New CodeArchitects.VB6Library.VB6Line
        Me.lblVersion = New CodeArchitects.VB6Library.VB6Label
        Me.lblDisclaimer = New CodeArchitects.VB6Library.VB6Label
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picIcon
        '
        Me.picIcon.AutoRedraw = True
        Me.picIcon.AutoSize = True
        Me.picIcon.BackColor = System.Drawing.Color.White
        Me.picIcon.BackgroundImage = CType(resources.GetObject("picIcon.BackgroundImage"), System.Drawing.Image)
        Me.picIcon.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.picIcon.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picIcon.ForeColor = System.Drawing.SystemColors.ControlText
        Me.picIcon.Location = New System.Drawing.Point(8, 8)
        Me.picIcon.Name = "picIcon"
        Me.picIcon.ScaleHeight = 416.8484!
        Me.picIcon.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.picIcon.ScaleWidth = 500.2932!
        Me.picIcon.Size = New System.Drawing.Size(57, 49)
        Me.picIcon.TabIndex = 0
        '
        'Command1
        '
        Me.Command1.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Command1.BackColor = System.Drawing.Color.White
        Me.Command1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Command1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command1.Location = New System.Drawing.Point(336, 112)
        Me.Command1.Name = "Command1"
        Me.Command1.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.Command1.Size = New System.Drawing.Size(76, 30)
        Me.Command1.TabIndex = 7
        Me.Command1.TabStop = False
        Me.Command1.Text = "ライセンス登録"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'cmdOK
        '
        Me.cmdOK.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdOK.BackColor = System.Drawing.Color.White
        Me.cmdOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdOK.Location = New System.Drawing.Point(344, 176)
        Me.cmdOK.Name = "cmdOK"
        Me.cmdOK.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdOK.Size = New System.Drawing.Size(63, 22)
        Me.cmdOK.TabIndex = 8
        Me.cmdOK.TabStop = False
        Me.cmdOK.Text = "ＯＫ"
        Me.cmdOK.UseVisualStyleBackColor = False
        '
        'cmdSysInfo
        '
        Me.cmdSysInfo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSysInfo.BackColor = System.Drawing.Color.White
        Me.cmdSysInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSysInfo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSysInfo.Location = New System.Drawing.Point(344, 208)
        Me.cmdSysInfo.Name = "cmdSysInfo"
        Me.cmdSysInfo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSysInfo.Size = New System.Drawing.Size(63, 22)
        Me.cmdSysInfo.TabIndex = 9
        Me.cmdSysInfo.TabStop = False
        Me.cmdSysInfo.Text = "システム情報"
        Me.cmdSysInfo.UseVisualStyleBackColor = False
        '
        'LblKeyType
        '
        Me.LblKeyType.BackColor = System.Drawing.Color.White
        Me.LblKeyType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblKeyType.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblKeyType.Location = New System.Drawing.Point(104, 116)
        Me.LblKeyType.Name = "LblKeyType"
        Me.LblKeyType.Size = New System.Drawing.Size(177, 13)
        Me.LblKeyType.TabIndex = 10
        Me.LblKeyType.Text = "キー種別：STEP2"
        '
        'LblUseLimit
        '
        Me.LblUseLimit.BackColor = System.Drawing.Color.White
        Me.LblUseLimit.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUseLimit.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblUseLimit.Location = New System.Drawing.Point(104, 132)
        Me.LblUseLimit.Name = "LblUseLimit"
        Me.LblUseLimit.Size = New System.Drawing.Size(177, 13)
        Me.LblUseLimit.TabIndex = 3
        Me.LblUseLimit.Text = "利用期限：2002/12/31"
        '
        'LBLOwner
        '
        Me.LBLOwner.BackColor = System.Drawing.Color.White
        Me.LBLOwner.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LBLOwner.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LBLOwner.Location = New System.Drawing.Point(88, 96)
        Me.LBLOwner.Name = "LBLOwner"
        Me.LBLOwner.Size = New System.Drawing.Size(281, 13)
        Me.LBLOwner.TabIndex = 1
        Me.LBLOwner.Text = "ホンダ青山"
        '
        'Line1_001
        '
        Me.Line1_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Line1_001.Container = Me
        Me.Line1_001.Name = "Line1_001"
        Me.Line1_001.Name6 = "Line1_001"
        Me.Line1_001.ParentForm = Me
        Me.Line1_001.X1 = 120.0!
        Me.Line1_001.X2 = 6570.0!
        Me.Line1_001.Y1 = 2460.0!
        Me.Line1_001.Y2 = 2460.0!
        '
        'lblDescription
        '
        Me.lblDescription.BackColor = System.Drawing.Color.White
        Me.lblDescription.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lblDescription.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescription.ForeColor = System.Drawing.Color.Black
        Me.lblDescription.Location = New System.Drawing.Point(70, 75)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(355, 78)
        Me.lblDescription.TabIndex = 2
        Me.lblDescription.Text = "この製品は以下の通りライセンスされています。"
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.White
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.Black
        Me.lblTitle.Location = New System.Drawing.Point(70, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(259, 16)
        Me.lblTitle.TabIndex = 4
        Me.lblTitle.Text = "H.I.T.O.S 販売管理　　Ver.1.0"
        '
        'Line1_000
        '
        Me.Line1_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line1_000.BorderWidth = CType(2, Short)
        Me.Line1_000.Container = Me
        Me.Line1_000.Name = "Line1_000"
        Me.Line1_000.Name6 = "Line1_000"
        Me.Line1_000.ParentForm = Me
        Me.Line1_000.X1 = 120.0!
        Me.Line1_000.X2 = 6570.0!
        Me.Line1_000.Y1 = 2460.0!
        Me.Line1_000.Y2 = 2460.0!
        '
        'lblVersion
        '
        Me.lblVersion.BackColor = System.Drawing.Color.White
        Me.lblVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVersion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblVersion.Location = New System.Drawing.Point(70, 52)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(363, 15)
        Me.lblVersion.TabIndex = 6
        Me.lblVersion.Text = "Copyright(C) 2001 株式会社 ホンダ モーターサイクル ジャパン"
        '
        'lblDisclaimer
        '
        Me.lblDisclaimer.BackColor = System.Drawing.Color.White
        Me.lblDisclaimer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDisclaimer.ForeColor = System.Drawing.Color.Black
        Me.lblDisclaimer.Location = New System.Drawing.Point(17, 175)
        Me.lblDisclaimer.Name = "lblDisclaimer"
        Me.lblDisclaimer.Size = New System.Drawing.Size(282, 55)
        Me.lblDisclaimer.TabIndex = 5
        Me.lblDisclaimer.Text = "この製品は、日本国著作権法および国際条約により保護されています。この製品の全部または一部を無断で複製したり、無断で複製物を頒布すると、著作権の侵害となりますのでご" & _
            "注意ください。"
        '
        'frmAbout
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(445, 237)
        Me.Controls.Add(Me.picIcon)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.cmdOK)
        Me.Controls.Add(Me.cmdSysInfo)
        Me.Controls.Add(Me.LblKeyType)
        Me.Controls.Add(Me.LblUseLimit)
        Me.Controls.Add(Me.LBLOwner)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblVersion)
        Me.Controls.Add(Me.lblDisclaimer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmAbout"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "H.I.T.O.S 販売管理  バージョン情報"
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
