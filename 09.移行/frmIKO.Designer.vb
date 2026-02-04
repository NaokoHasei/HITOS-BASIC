<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmIKO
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_014, Label1_013, Label1_012, Label1_011, Label1_010, Label1_009, Label1_008, Label1_005, Label1_004, Label1_003, Label1_002, Label1_001, Label1_000, Label1_023, Label1_006, Label1_007)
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

	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents sscIkoRun As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents sscIkoCsv As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents sscIkoErr As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents sscIkoEnd As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Text2 As CodeArchitects.VB6Library.VB6TextBox
	Public WithEvents Text1 As CodeArchitects.VB6Library.VB6TextBox
	Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_023 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Image2 As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line4 As CodeArchitects.VB6Library.VB6Line

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmIKO))
		Me.sscIkoRun = New CodeArchitects.VB6Library.VB6SSCommand
		Me.sscIkoCsv = New CodeArchitects.VB6Library.VB6SSCommand
		Me.sscIkoErr = New CodeArchitects.VB6Library.VB6SSCommand
		Me.sscIkoEnd = New CodeArchitects.VB6Library.VB6SSCommand
		Me.Text2 = New CodeArchitects.VB6Library.VB6TextBox
		Me.Text1 = New CodeArchitects.VB6Library.VB6TextBox
		Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_023 = New CodeArchitects.VB6Library.VB6Label
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
		Me.Image2 = New CodeArchitects.VB6Library.VB6Image
		Me.Label2 = New CodeArchitects.VB6Library.VB6Label
		Me.Line3 = New CodeArchitects.VB6Library.VB6Line
		Me.Line4 = New CodeArchitects.VB6Library.VB6Line
		CType(Me.Image2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'sscIkoRun
		'
		Me.sscIkoRun.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoRun.BackColor = System.Drawing.SystemColors.Window
		Me.sscIkoRun.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.sscIkoRun.ForeColor = System.Drawing.SystemColors.ControlText
		Me.sscIkoRun.Image = CType(resources.GetObject("sscIkoRun.Image"), System.Drawing.Image)
		Me.sscIkoRun.Location = New System.Drawing.Point(312, 296)
		Me.sscIkoRun.Name = "sscIkoRun"
		Me.sscIkoRun.Picture = CType(resources.GetObject("sscIkoRun.Picture"), System.Drawing.Image)
		Me.sscIkoRun.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoRun.Size = New System.Drawing.Size(81, 41)
		Me.sscIkoRun.Style = CodeArchitects.VB6Library.VBRUN.ButtonConstants.vbButtonGraphical
		Me.sscIkoRun.TabIndex = 23
		Me.sscIkoRun.UseVisualStyleBackColor = False
		'
		'sscIkoCsv
		'
		Me.sscIkoCsv.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoCsv.BackColor = System.Drawing.SystemColors.Window
		Me.sscIkoCsv.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.sscIkoCsv.ForeColor = System.Drawing.SystemColors.ControlText
		Me.sscIkoCsv.Image = CType(resources.GetObject("sscIkoCsv.Image"), System.Drawing.Image)
		Me.sscIkoCsv.Location = New System.Drawing.Point(464, 237)
		Me.sscIkoCsv.Name = "sscIkoCsv"
		Me.sscIkoCsv.Picture = CType(resources.GetObject("sscIkoCsv.Picture"), System.Drawing.Image)
		Me.sscIkoCsv.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoCsv.Size = New System.Drawing.Size(49, 25)
		Me.sscIkoCsv.Style = CodeArchitects.VB6Library.VBRUN.ButtonConstants.vbButtonGraphical
		Me.sscIkoCsv.TabIndex = 22
		Me.sscIkoCsv.UseVisualStyleBackColor = False
		'
		'sscIkoErr
		'
		Me.sscIkoErr.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoErr.BackColor = System.Drawing.SystemColors.Window
		Me.sscIkoErr.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.sscIkoErr.ForeColor = System.Drawing.SystemColors.ControlText
		Me.sscIkoErr.Image = CType(resources.GetObject("sscIkoErr.Image"), System.Drawing.Image)
		Me.sscIkoErr.Location = New System.Drawing.Point(464, 264)
		Me.sscIkoErr.Name = "sscIkoErr"
		Me.sscIkoErr.Picture = CType(resources.GetObject("sscIkoErr.Picture"), System.Drawing.Image)
		Me.sscIkoErr.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoErr.Size = New System.Drawing.Size(49, 25)
		Me.sscIkoErr.Style = CodeArchitects.VB6Library.VBRUN.ButtonConstants.vbButtonGraphical
		Me.sscIkoErr.TabIndex = 21
		Me.sscIkoErr.UseVisualStyleBackColor = False
		'
		'sscIkoEnd
		'
		Me.sscIkoEnd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoEnd.BackColor = System.Drawing.SystemColors.Window
		Me.sscIkoEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.sscIkoEnd.ForeColor = System.Drawing.SystemColors.ControlText
		Me.sscIkoEnd.Image = CType(resources.GetObject("sscIkoEnd.Image"), System.Drawing.Image)
		Me.sscIkoEnd.Location = New System.Drawing.Point(416, 296)
		Me.sscIkoEnd.Name = "sscIkoEnd"
		Me.sscIkoEnd.Picture = CType(resources.GetObject("sscIkoEnd.Picture"), System.Drawing.Image)
		Me.sscIkoEnd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.sscIkoEnd.Size = New System.Drawing.Size(81, 41)
		Me.sscIkoEnd.Style = CodeArchitects.VB6Library.VBRUN.ButtonConstants.vbButtonGraphical
		Me.sscIkoEnd.TabIndex = 20
		Me.sscIkoEnd.UseVisualStyleBackColor = False
		'
		'Text2
		'
		Me.Text2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Text2.Location = New System.Drawing.Point(161, 267)
		Me.Text2.Name = "Text2"
		Me.Text2.Size = New System.Drawing.Size(285, 20)
		Me.Text2.TabIndex = 17
		'
		'Text1
		'
		Me.Text1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Text1.Location = New System.Drawing.Point(160, 240)
		Me.Text1.Name = "Text1"
		Me.Text1.Size = New System.Drawing.Size(286, 20)
		Me.Text1.TabIndex = 16
		'
		'Label1_014
		'
		Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_014.Location = New System.Drawing.Point(47, 271)
		Me.Label1_014.Name = "Label1_014"
		Me.Label1_014.Size = New System.Drawing.Size(114, 24)
		Me.Label1_014.TabIndex = 19
		Me.Label1_014.Text = "エラー出力フォルダ"
		'
		'Label1_013
		'
		Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_013.Location = New System.Drawing.Point(47, 243)
		Me.Label1_013.Name = "Label1_013"
		Me.Label1_013.Size = New System.Drawing.Size(114, 17)
		Me.Label1_013.TabIndex = 18
		Me.Label1_013.Text = "移行データフォルダ"
		'
		'Label1_012
		'
		Me.Label1_012.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_012.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_012.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_012.Location = New System.Drawing.Point(438, 191)
		Me.Label1_012.Name = "Label1_012"
		Me.Label1_012.Size = New System.Drawing.Size(81, 24)
		Me.Label1_012.TabIndex = 15
		Me.Label1_012.Text = "ファイル"
		'
		'Label1_011
		'
		Me.Label1_011.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_011.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_011.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_011.Location = New System.Drawing.Point(482, 126)
		Me.Label1_011.Name = "Label1_011"
		Me.Label1_011.Size = New System.Drawing.Size(25, 24)
		Me.Label1_011.TabIndex = 14
		Me.Label1_011.Text = "件"
		'
		'Label1_010
		'
		Me.Label1_010.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_010.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_010.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_010.Location = New System.Drawing.Point(336, 126)
		Me.Label1_010.Name = "Label1_010"
		Me.Label1_010.Size = New System.Drawing.Size(56, 24)
		Me.Label1_010.TabIndex = 13
		Me.Label1_010.Text = "0"
		Me.Label1_010.TextAlign = System.Drawing.ContentAlignment.TopCenter
		'
		'Label1_009
		'
		Me.Label1_009.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_009.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_009.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_009.Location = New System.Drawing.Point(419, 126)
		Me.Label1_009.Name = "Label1_009"
		Me.Label1_009.Size = New System.Drawing.Size(59, 24)
		Me.Label1_009.TabIndex = 12
		Me.Label1_009.Text = "0"
		Me.Label1_009.TextAlign = System.Drawing.ContentAlignment.TopRight
		'
		'Label1_008
		'
		Me.Label1_008.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_008.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_008.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_008.Location = New System.Drawing.Point(384, 126)
		Me.Label1_008.Name = "Label1_008"
		Me.Label1_008.Size = New System.Drawing.Size(25, 24)
		Me.Label1_008.TabIndex = 11
		Me.Label1_008.Text = "／"
		'
		'Label1_005
		'
		Me.Label1_005.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_005.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_005.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_005.Location = New System.Drawing.Point(383, 192)
		Me.Label1_005.Name = "Label1_005"
		Me.Label1_005.Size = New System.Drawing.Size(25, 24)
		Me.Label1_005.TabIndex = 10
		Me.Label1_005.Text = "／"
		'
		'Label1_004
		'
		Me.Label1_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_004.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_004.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_004.Location = New System.Drawing.Point(424, 192)
		Me.Label1_004.Name = "Label1_004"
		Me.Label1_004.Size = New System.Drawing.Size(25, 24)
		Me.Label1_004.TabIndex = 9
		Me.Label1_004.Text = "0"
		'
		'Label1_003
		'
		Me.Label1_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_003.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_003.Location = New System.Drawing.Point(357, 192)
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(25, 24)
		Me.Label1_003.TabIndex = 8
		Me.Label1_003.Text = "0"
		'
		'Label1_002
		'
		Me.Label1_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_002.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_002.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
		Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_002.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_002.Location = New System.Drawing.Point(179, 155)
		Me.Label1_002.Name = "Label1_002"
		Me.Label1_002.Size = New System.Drawing.Size(328, 24)
		Me.Label1_002.TabIndex = 7
		'
		'Label1_001
		'
		Me.Label1_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Label1_001.BackColor = System.Drawing.SystemColors.Window
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Label1_001.Location = New System.Drawing.Point(179, 96)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(328, 24)
		Me.Label1_001.TabIndex = 6
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(52, 155)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(121, 24)
		Me.Label1_000.TabIndex = 5
		Me.Label1_000.Text = "処理ファイル"
		'
		'Label1_023
		'
		Me.Label1_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_023.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_023.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_023.Location = New System.Drawing.Point(52, 96)
		Me.Label1_023.Name = "Label1_023"
		Me.Label1_023.Size = New System.Drawing.Size(93, 24)
		Me.Label1_023.TabIndex = 4
		Me.Label1_023.Text = "処理状況"
		'
		'Label4
		'
		Me.Label4.AutoSize = True
		Me.Label4.BackColor = System.Drawing.SystemColors.Control
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.ForeColor = System.Drawing.Color.Black
		Me.Label4.Location = New System.Drawing.Point(8, 56)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(139, 16)
		Me.Label4.TabIndex = 2
		Me.Label4.Text = "【データ移行処理】"
		'
		'Label1_006
		'
		Me.Label1_006.AutoSize = True
		Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_006.ForeColor = System.Drawing.Color.Black
		Me.Label1_006.Location = New System.Drawing.Point(483, 56)
		Me.Label1_006.Name = "Label1_006"
		Me.Label1_006.Size = New System.Drawing.Size(24, 13)
		Me.Label1_006.TabIndex = 1
		Me.Label1_006.Text = "ID："
		'
		'Label1_007
		'
		Me.Label1_007.AutoSize = True
		Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_007.ForeColor = System.Drawing.Color.Black
		Me.Label1_007.Location = New System.Drawing.Point(506, 56)
		Me.Label1_007.Name = "Label1_007"
		Me.Label1_007.Size = New System.Drawing.Size(25, 13)
		Me.Label1_007.TabIndex = 0
		Me.Label1_007.Text = "IKO"
		'
		'Image2
		'
		Me.Image2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Image2.Image = CType(resources.GetObject("Image2.Image"), System.Drawing.Image)
		Me.Image2.Location = New System.Drawing.Point(-3, -1)
		Me.Image2.Name = "Image2"
		Me.Image2.Size = New System.Drawing.Size(805, 51)
		Me.Image2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.Image2.TabIndex = 24
		Me.Image2.TabStop = False
		'
		'Label2
		'
		Me.Label2.BackColor = System.Drawing.Color.White
		Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Location = New System.Drawing.Point(0, 0)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(81, 25)
		Me.Label2.TabIndex = 3
		'
		'Line3
		'
		Me.Line3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line3.Container = Me
		Me.Line3.Name = "Line3"
		Me.Line3.Name6 = "Line3"
		Me.Line3.ParentForm = Me
		Me.Line3.X1 = 7725.0!
		Me.Line3.X2 = 525.0!
		Me.Line3.Y1 = 3375.0!
		Me.Line3.Y2 = 3375.0!
		'
		'Line4
		'
		Me.Line4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line4.BorderWidth = CType(2, Short)
		Me.Line4.Container = Me
		Me.Line4.Name = "Line4"
		Me.Line4.Name6 = "Line4"
		Me.Line4.ParentForm = Me
		Me.Line4.X1 = 7725.0!
		Me.Line4.X2 = 525.0!
		Me.Line4.Y1 = 3360.0!
		Me.Line4.Y2 = 3345.0!
		'
		'frmIKO
		'
		Me.BackColor = System.Drawing.Color.White
		Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(531, 351)
		Me.Controls.Add(Me.sscIkoRun)
		Me.Controls.Add(Me.sscIkoCsv)
		Me.Controls.Add(Me.sscIkoErr)
		Me.Controls.Add(Me.sscIkoEnd)
		Me.Controls.Add(Me.Text2)
		Me.Controls.Add(Me.Text1)
		Me.Controls.Add(Me.Label1_014)
		Me.Controls.Add(Me.Label1_013)
		Me.Controls.Add(Me.Label1_012)
		Me.Controls.Add(Me.Label1_011)
		Me.Controls.Add(Me.Label1_010)
		Me.Controls.Add(Me.Label1_009)
		Me.Controls.Add(Me.Label1_008)
		Me.Controls.Add(Me.Label1_005)
		Me.Controls.Add(Me.Label1_004)
		Me.Controls.Add(Me.Label1_003)
		Me.Controls.Add(Me.Label1_002)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_023)
		Me.Controls.Add(Me.Label4)
		Me.Controls.Add(Me.Label1_006)
		Me.Controls.Add(Me.Label1_007)
		Me.Controls.Add(Me.Image2)
		Me.Controls.Add(Me.Label2)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(10, 29)
		Me.MaxButton = False
		Me.MinButton = False
		Me.MinimizeBox = False
		Me.Name = "frmIKO"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "H.I.T.O.S.販売管理"
		CType(Me.Image2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
