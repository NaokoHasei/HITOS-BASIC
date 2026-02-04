<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmMN02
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
		Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_000, btnAplMenu_001, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007, btnAplMenu_008, btnAplMenu_009, btnAplMenu_010)
		'Me.Line14 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line14_002, Line14_001, Line14_003, Line14_007)
		'Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_011, Line2_000, Line2_001, Line2_002, Line2_003, Line2_004, Line2_005, Line2_008, Line2_007, Line2_006, Line2_022, Line2_020, Line2_014, Line2_017, Line2_009)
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

	Public pnlTitle As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSPanel)
	Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Line14 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents imgHondaLogo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btnEnd As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_008 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_009 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_010 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents lblVerTitle As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblAplVer As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Title As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblAplID As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMN02))
        Me.imgHondaLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnEnd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_008 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_009 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_010 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblVerTitle = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplVer = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplID = New CodeArchitects.VB6Library.VB6Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        CType(Me.imgHondaLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imgHondaLogo
        '
        Me.imgHondaLogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondaLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondaLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondaLogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondaLogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondaLogo.Name = "imgHondaLogo"
        Me.imgHondaLogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondaLogo.TabIndex = 1
        Me.imgHondaLogo.TabStop = False
        '
        'btnEnd
        '
        Me.btnEnd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnEnd.BackColor = System.Drawing.SystemColors.Control
        Me.btnEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnEnd.Location = New System.Drawing.Point(676, 528)
        Me.btnEnd.Name = "btnEnd"
        Me.btnEnd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnEnd.Size = New System.Drawing.Size(76, 38)
        Me.btnEnd.TabIndex = 0
        Me.btnEnd.Text = "SSCommand2"
        Me.btnEnd.UseVisualStyleBackColor = False
        '
        'btnAplMenu_000
        '
        Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_000.Location = New System.Drawing.Point(362, 174)
        Me.btnAplMenu_000.Name = "btnAplMenu_000"
        Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_000.TabIndex = 10
        Me.btnAplMenu_000.TabStop = False
        Me.btnAplMenu_000.UseVisualStyleBackColor = False
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(25, 25)
        Me.btnHrdCpy.TabIndex = 2
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.Text = "SSCommand1"
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnAplMenu_001
        '
        Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_001.Location = New System.Drawing.Point(442, 203)
        Me.btnAplMenu_001.Name = "btnAplMenu_001"
        Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_001.TabIndex = 15
        Me.btnAplMenu_001.TabStop = False
        Me.btnAplMenu_001.UseVisualStyleBackColor = False
        '
        'btnAplMenu_002
        '
        Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_002.Location = New System.Drawing.Point(485, 253)
        Me.btnAplMenu_002.Name = "btnAplMenu_002"
        Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_002.TabIndex = 18
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
        '
        'btnAplMenu_003
        '
        Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_003.Location = New System.Drawing.Point(503, 305)
        Me.btnAplMenu_003.Name = "btnAplMenu_003"
        Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_003.TabIndex = 25
        Me.btnAplMenu_003.TabStop = False
        Me.btnAplMenu_003.UseVisualStyleBackColor = False
        '
        'btnAplMenu_004
        '
        Me.btnAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_004.Location = New System.Drawing.Point(470, 357)
        Me.btnAplMenu_004.Name = "btnAplMenu_004"
        Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_004.TabIndex = 29
        Me.btnAplMenu_004.TabStop = False
        Me.btnAplMenu_004.UseVisualStyleBackColor = False
        '
        'btnAplMenu_005
        '
        Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_005.Location = New System.Drawing.Point(405, 403)
        Me.btnAplMenu_005.Name = "btnAplMenu_005"
        Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_005.TabIndex = 33
        Me.btnAplMenu_005.TabStop = False
        Me.btnAplMenu_005.UseVisualStyleBackColor = False
        '
        'btnAplMenu_006
        '
        Me.btnAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_006.Location = New System.Drawing.Point(323, 403)
        Me.btnAplMenu_006.Name = "btnAplMenu_006"
        Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_006.TabIndex = 32
        Me.btnAplMenu_006.TabStop = False
        Me.btnAplMenu_006.UseVisualStyleBackColor = False
        '
        'btnAplMenu_007
        '
        Me.btnAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_007.Location = New System.Drawing.Point(254, 357)
        Me.btnAplMenu_007.Name = "btnAplMenu_007"
        Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_007.TabIndex = 28
        Me.btnAplMenu_007.TabStop = False
        Me.btnAplMenu_007.UseVisualStyleBackColor = False
        '
        'btnAplMenu_008
        '
        Me.btnAplMenu_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_008.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_008.Location = New System.Drawing.Point(224, 305)
        Me.btnAplMenu_008.Name = "btnAplMenu_008"
        Me.btnAplMenu_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_008.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_008.TabIndex = 24
        Me.btnAplMenu_008.TabStop = False
        Me.btnAplMenu_008.UseVisualStyleBackColor = False
        '
        'btnAplMenu_009
        '
        Me.btnAplMenu_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_009.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_009.Location = New System.Drawing.Point(241, 253)
        Me.btnAplMenu_009.Name = "btnAplMenu_009"
        Me.btnAplMenu_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_009.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_009.TabIndex = 17
        Me.btnAplMenu_009.TabStop = False
        Me.btnAplMenu_009.UseVisualStyleBackColor = False
        '
        'btnAplMenu_010
        '
        Me.btnAplMenu_010.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_010.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_010.Location = New System.Drawing.Point(283, 203)
        Me.btnAplMenu_010.Name = "btnAplMenu_010"
        Me.btnAplMenu_010.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_010.Size = New System.Drawing.Size(75, 40)
        Me.btnAplMenu_010.TabIndex = 14
        Me.btnAplMenu_010.TabStop = False
        Me.btnAplMenu_010.UseVisualStyleBackColor = False
        '
        'lblVerTitle
        '
        Me.lblVerTitle.AutoSize = True
        Me.lblVerTitle.BackColor = System.Drawing.SystemColors.Control
        Me.lblVerTitle.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblVerTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVerTitle.ForeColor = System.Drawing.Color.Black
        Me.lblVerTitle.Location = New System.Drawing.Point(648, 56)
        Me.lblVerTitle.Name = "lblVerTitle"
        Me.lblVerTitle.Size = New System.Drawing.Size(23, 13)
        Me.lblVerTitle.TabIndex = 4
        Me.lblVerTitle.Text = "Ver"
        '
        'lblAplVer
        '
        Me.lblAplVer.AutoSize = True
        Me.lblAplVer.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplVer.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplVer.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAplVer.ForeColor = System.Drawing.Color.Black
        Me.lblAplVer.Location = New System.Drawing.Point(672, 56)
        Me.lblAplVer.Name = "lblAplVer"
        Me.lblAplVer.Size = New System.Drawing.Size(28, 13)
        Me.lblAplVer.TabIndex = 5
        Me.lblAplVer.Text = "1.00"
        '
        'lbl_Title
        '
        Me.lbl_Title.AutoSize = True
        Me.lbl_Title.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Title.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Title.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title.ForeColor = System.Drawing.Color.Black
        Me.lbl_Title.Location = New System.Drawing.Point(4, 56)
        Me.lbl_Title.Name = "lbl_Title"
        Me.lbl_Title.Size = New System.Drawing.Size(85, 16)
        Me.lbl_Title.TabIndex = 3
        Me.lbl_Title.Text = "【メニュー】"
        '
        'lblAplID
        '
        Me.lblAplID.AutoSize = True
        Me.lblAplID.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplID.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAplID.ForeColor = System.Drawing.Color.Black
        Me.lblAplID.Location = New System.Drawing.Point(712, 56)
        Me.lblAplID.Name = "lblAplID"
        Me.lblAplID.Size = New System.Drawing.Size(53, 13)
        Me.lblAplID.TabIndex = 6
        Me.lblAplID.Text = "ID：MN02"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(3, 80)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(787, 444)
        Me.PictureBox1.TabIndex = 34
        Me.PictureBox1.TabStop = False
        '
        'frmMN02
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imgHondaLogo)
        Me.Controls.Add(Me.btnEnd)
        Me.Controls.Add(Me.btnAplMenu_000)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnAplMenu_001)
        Me.Controls.Add(Me.btnAplMenu_002)
        Me.Controls.Add(Me.btnAplMenu_003)
        Me.Controls.Add(Me.btnAplMenu_004)
        Me.Controls.Add(Me.btnAplMenu_005)
        Me.Controls.Add(Me.btnAplMenu_006)
        Me.Controls.Add(Me.btnAplMenu_007)
        Me.Controls.Add(Me.btnAplMenu_008)
        Me.Controls.Add(Me.btnAplMenu_009)
        Me.Controls.Add(Me.btnAplMenu_010)
        Me.Controls.Add(Me.lblVerTitle)
        Me.Controls.Add(Me.lblAplVer)
        Me.Controls.Add(Me.lbl_Title)
        Me.Controls.Add(Me.lblAplID)
        Me.Controls.Add(Me.PictureBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmMN02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "メニュー"
        CType(Me.imgHondaLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
	Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox

#End Region


End Class
