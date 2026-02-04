<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK05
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
		Me.Check1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(Check1_010, Check1_001, Check1_002, Check1_008, Check1_009, Check1_007, Check1_006, Check1_005, Check1_004, Check1_003, Check1_000)
		Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_018, Label1_017, Label1_016, Label1_015, Label1_014, Label1_012, Label1_013, Label1_011, Label1_010, Label1_009, Label1_008, Label1_007, Label1_006, Label1_005, Label1_004, Label1_003, Label1_002, Label1_000, Label1_001, Label1_030)
		Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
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

	Public Check1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
	Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents Picture1 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Check1_010 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_001 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_002 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_008 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_009 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_007 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_006 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_005 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_004 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_003 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents Check1_000 As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdJikko As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents imgHCopy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK05))
		Me.Picture1 = New CodeArchitects.VB6Library.VB6PictureBox
		Me.Label3 = New CodeArchitects.VB6Library.VB6Label
		Me.Check1_010 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_001 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_002 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_008 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_009 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_007 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_006 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_005 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_004 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_003 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.Check1_000 = New CodeArchitects.VB6Library.VB6CheckBox
		Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdJikko = New CodeArchitects.VB6Library.VB6SSCommand
		Me.imgHCopy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
		Me.Line3 = New CodeArchitects.VB6Library.VB6Line
		Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
		Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
		CType(Me.Picture1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Picture1.SuspendLayout()
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.imgHonda.SuspendLayout()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'Picture1
		'
		Me.Picture1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.Picture1.BackColor = System.Drawing.SystemColors.Window
		Me.Picture1.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
		Me.Picture1.Controls.Add(Me.Label3)
		Me.Picture1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Picture1.ForeColor = System.Drawing.SystemColors.WindowText
		Me.Picture1.Location = New System.Drawing.Point(351, 144)
		Me.Picture1.Name = "Picture1"
		Me.Picture1.Size = New System.Drawing.Size(127, 19)
		Me.Picture1.TabIndex = 42
		Me.Picture1.TabStop = False
		'
		'Label3
		'
		Me.Label3.BackColor = System.Drawing.SystemColors.Control
		Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label3.Location = New System.Drawing.Point(12, 3)
		Me.Label3.Name = "Label3"
		Me.Label3.Size = New System.Drawing.Size(91, 16)
		Me.Label3.TabIndex = 43
		Me.Label3.Text = "Label3"
		'
		'Check1_010
		'
		Me.Check1_010.BackColor = System.Drawing.Color.White
		Me.Check1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_010.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_010.Location = New System.Drawing.Point(460, 496)
		Me.Check1_010.Name = "Check1_010"
		Me.Check1_010.Size = New System.Drawing.Size(29, 17)
		Me.Check1_010.TabIndex = 11
		Me.Check1_010.UseVisualStyleBackColor = False
		'
		'Check1_001
		'
		Me.Check1_001.BackColor = System.Drawing.Color.White
		Me.Check1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_001.Location = New System.Drawing.Point(460, 314)
		Me.Check1_001.Name = "Check1_001"
		Me.Check1_001.Size = New System.Drawing.Size(29, 17)
		Me.Check1_001.TabIndex = 2
		Me.Check1_001.UseVisualStyleBackColor = False
		'
		'Check1_002
		'
		Me.Check1_002.BackColor = System.Drawing.Color.White
		Me.Check1_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_002.Location = New System.Drawing.Point(460, 334)
		Me.Check1_002.Name = "Check1_002"
		Me.Check1_002.Size = New System.Drawing.Size(29, 17)
		Me.Check1_002.TabIndex = 3
		Me.Check1_002.UseVisualStyleBackColor = False
		'
		'Check1_008
		'
		Me.Check1_008.BackColor = System.Drawing.Color.White
		Me.Check1_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_008.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_008.Location = New System.Drawing.Point(460, 454)
		Me.Check1_008.Name = "Check1_008"
		Me.Check1_008.Size = New System.Drawing.Size(29, 17)
		Me.Check1_008.TabIndex = 9
		Me.Check1_008.UseVisualStyleBackColor = False
		'
		'Check1_009
		'
		Me.Check1_009.BackColor = System.Drawing.Color.White
		Me.Check1_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_009.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_009.Location = New System.Drawing.Point(460, 476)
		Me.Check1_009.Name = "Check1_009"
		Me.Check1_009.Size = New System.Drawing.Size(29, 17)
		Me.Check1_009.TabIndex = 10
		Me.Check1_009.UseVisualStyleBackColor = False
		'
		'Check1_007
		'
		Me.Check1_007.BackColor = System.Drawing.Color.White
		Me.Check1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_007.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_007.Location = New System.Drawing.Point(460, 434)
		Me.Check1_007.Name = "Check1_007"
		Me.Check1_007.Size = New System.Drawing.Size(29, 17)
		Me.Check1_007.TabIndex = 8
		Me.Check1_007.UseVisualStyleBackColor = False
		'
		'Check1_006
		'
		Me.Check1_006.BackColor = System.Drawing.Color.White
		Me.Check1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_006.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_006.Location = New System.Drawing.Point(460, 414)
		Me.Check1_006.Name = "Check1_006"
		Me.Check1_006.Size = New System.Drawing.Size(29, 17)
		Me.Check1_006.TabIndex = 7
		Me.Check1_006.UseVisualStyleBackColor = False
		'
		'Check1_005
		'
		Me.Check1_005.BackColor = System.Drawing.Color.White
		Me.Check1_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_005.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_005.Location = New System.Drawing.Point(460, 394)
		Me.Check1_005.Name = "Check1_005"
		Me.Check1_005.Size = New System.Drawing.Size(29, 17)
		Me.Check1_005.TabIndex = 6
		Me.Check1_005.UseVisualStyleBackColor = False
		'
		'Check1_004
		'
		Me.Check1_004.BackColor = System.Drawing.Color.White
		Me.Check1_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_004.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_004.Location = New System.Drawing.Point(460, 374)
		Me.Check1_004.Name = "Check1_004"
		Me.Check1_004.Size = New System.Drawing.Size(29, 17)
		Me.Check1_004.TabIndex = 5
		Me.Check1_004.UseVisualStyleBackColor = False
		'
		'Check1_003
		'
		Me.Check1_003.BackColor = System.Drawing.Color.White
		Me.Check1_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_003.Location = New System.Drawing.Point(460, 354)
		Me.Check1_003.Name = "Check1_003"
		Me.Check1_003.Size = New System.Drawing.Size(29, 17)
		Me.Check1_003.TabIndex = 4
		Me.Check1_003.UseVisualStyleBackColor = False
		'
		'Check1_000
		'
		Me.Check1_000.BackColor = System.Drawing.Color.White
		Me.Check1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Check1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Check1_000.Location = New System.Drawing.Point(460, 294)
		Me.Check1_000.Name = "Check1_000"
		Me.Check1_000.Size = New System.Drawing.Size(29, 17)
		Me.Check1_000.TabIndex = 1
		Me.Check1_000.UseVisualStyleBackColor = False
		'
		'cmdMenuBack
		'
		Me.cmdMenuBack.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdMenuBack.BackColor = System.Drawing.SystemColors.Control
		Me.cmdMenuBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdMenuBack.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdMenuBack.Location = New System.Drawing.Point(696, 528)
		Me.cmdMenuBack.Name = "cmdMenuBack"
		Me.cmdMenuBack.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdMenuBack.Size = New System.Drawing.Size(76, 38)
		Me.cmdMenuBack.TabIndex = 39
		Me.cmdMenuBack.TabStop = False
		Me.cmdMenuBack.Text = "メニュー"
		Me.ToolTip1.SetToolTip(Me.cmdMenuBack, "メニュー画面へ戻ります。")
		Me.cmdMenuBack.UseVisualStyleBackColor = False
		'
		'cmdJikko
		'
		Me.cmdJikko.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdJikko.BackColor = System.Drawing.SystemColors.Control
		Me.cmdJikko.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdJikko.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdJikko.Location = New System.Drawing.Point(360, 528)
		Me.cmdJikko.Name = "cmdJikko"
		Me.cmdJikko.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdJikko.Size = New System.Drawing.Size(76, 38)
		Me.cmdJikko.TabIndex = 40
		Me.cmdJikko.TabStop = False
		Me.cmdJikko.Text = "実行"
		Me.cmdJikko.UseVisualStyleBackColor = False
		'
		'imgHCopy
		'
		Me.imgHCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.imgHCopy.BackColor = System.Drawing.SystemColors.Control
		Me.imgHCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHCopy.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgHCopy.Location = New System.Drawing.Point(768, 52)
		Me.imgHCopy.Name = "imgHCopy"
		Me.imgHCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.imgHCopy.Size = New System.Drawing.Size(22, 18)
		Me.imgHCopy.TabIndex = 41
		Me.imgHCopy.TabStop = False
		Me.imgHCopy.Text = "SSCommand1"
		Me.imgHCopy.UseVisualStyleBackColor = False
		'
		'imgHonda
		'
		Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
		Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHonda.Controls.Add(Me.btnAplMenu_002)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_003)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_004)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_005)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_006)
		Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgHonda.Location = New System.Drawing.Point(0, 0)
		Me.imgHonda.Name = "imgHonda"
		Me.imgHonda.Size = New System.Drawing.Size(800, 51)
		Me.imgHonda.TabIndex = 33
		Me.imgHonda.TabStop = False
		'
		'btnAplMenu_002
		'
        Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_002.Location = New System.Drawing.Point(236, 0)
		Me.btnAplMenu_002.Name = "btnAplMenu_002"
        Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_002.Size = New System.Drawing.Size(81, 49)
		Me.btnAplMenu_002.TabIndex = 34
		Me.btnAplMenu_002.TabStop = False
		Me.btnAplMenu_002.Text = "売上"
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
		'
		'btnAplMenu_003
		'
        Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_003.Location = New System.Drawing.Point(316, 0)
		Me.btnAplMenu_003.Name = "btnAplMenu_003"
        Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_003.Size = New System.Drawing.Size(81, 49)
		Me.btnAplMenu_003.TabIndex = 35
		Me.btnAplMenu_003.TabStop = False
		Me.btnAplMenu_003.Text = "担当者"
        Me.btnAplMenu_003.UseVisualStyleBackColor = False
		'
		'btnAplMenu_004
		'
        Me.btnAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_004.Location = New System.Drawing.Point(396, 0)
		Me.btnAplMenu_004.Name = "btnAplMenu_004"
        Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_004.Size = New System.Drawing.Size(81, 49)
		Me.btnAplMenu_004.TabIndex = 36
		Me.btnAplMenu_004.TabStop = False
		Me.btnAplMenu_004.Text = "粗利"
        Me.btnAplMenu_004.UseVisualStyleBackColor = False
		'
		'btnAplMenu_005
		'
        Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_005.Location = New System.Drawing.Point(476, 0)
		Me.btnAplMenu_005.Name = "btnAplMenu_005"
        Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_005.Size = New System.Drawing.Size(81, 49)
		Me.btnAplMenu_005.TabIndex = 37
		Me.btnAplMenu_005.TabStop = False
		Me.btnAplMenu_005.Text = "販売費"
        Me.btnAplMenu_005.UseVisualStyleBackColor = False
		'
		'btnAplMenu_006
		'
        Me.btnAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_006.Location = New System.Drawing.Point(556, 0)
		Me.btnAplMenu_006.Name = "btnAplMenu_006"
        Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_006.Size = New System.Drawing.Size(81, 49)
		Me.btnAplMenu_006.TabIndex = 38
		Me.btnAplMenu_006.TabStop = False
		Me.btnAplMenu_006.Text = "月次"
        Me.btnAplMenu_006.UseVisualStyleBackColor = False
		'
		'Label1_018
		'
		Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_018.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_018.Location = New System.Drawing.Point(312, 336)
		Me.Label1_018.Name = "Label1_018"
		Me.Label1_018.Size = New System.Drawing.Size(121, 12)
		Me.Label1_018.TabIndex = 32
		Me.Label1_018.Text = "加修実績集計表"
		'
		'Label1_017
		'
		Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_017.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_017.Location = New System.Drawing.Point(312, 316)
		Me.Label1_017.Name = "Label1_017"
		Me.Label1_017.Size = New System.Drawing.Size(121, 12)
		Me.Label1_017.TabIndex = 31
		Me.Label1_017.Text = "在庫一覧表"
		'
		'Label1_016
		'
		Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_016.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_016.Location = New System.Drawing.Point(278, 148)
		Me.Label1_016.Name = "Label1_016"
		Me.Label1_016.Size = New System.Drawing.Size(81, 12)
		Me.Label1_016.TabIndex = 30
		Me.Label1_016.Text = "締上対象月"
		'
		'Label1_015
		'
		Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_015.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_015.Location = New System.Drawing.Point(312, 296)
		Me.Label1_015.Name = "Label1_015"
		Me.Label1_015.Size = New System.Drawing.Size(121, 12)
		Me.Label1_015.TabIndex = 29
		Me.Label1_015.Text = "仕入車両一覧表"
		'
		'Label1_014
		'
		Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_014.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_014.Location = New System.Drawing.Point(312, 396)
		Me.Label1_014.Name = "Label1_014"
		Me.Label1_014.Size = New System.Drawing.Size(121, 12)
		Me.Label1_014.TabIndex = 28
		Me.Label1_014.Text = "前受金管理表"
		'
		'Label1_012
		'
		Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_012.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_012.Location = New System.Drawing.Point(312, 436)
		Me.Label1_012.Name = "Label1_012"
		Me.Label1_012.Size = New System.Drawing.Size(121, 12)
		Me.Label1_012.TabIndex = 27
		Me.Label1_012.Text = "売上入金集計表"
		'
		'Label1_013
		'
		Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_013.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_013.Location = New System.Drawing.Point(456, 272)
		Me.Label1_013.Name = "Label1_013"
		Me.Label1_013.Size = New System.Drawing.Size(41, 12)
		Me.Label1_013.TabIndex = 26
		Me.Label1_013.Text = "完了"
		'
		'Line3
		'
		Me.Line3.Container = Me
		Me.Line3.Name = "Line3"
		Me.Line3.Name6 = "Line3"
		Me.Line3.ParentForm = Me
		Me.Line3.X1 = 4620.0!
		Me.Line3.X2 = 7320.0!
		Me.Line3.Y1 = 4320.0!
		Me.Line3.Y2 = 4320.0!
		'
		'Label1_011
		'
		Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_011.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_011.Location = New System.Drawing.Point(312, 496)
		Me.Label1_011.Name = "Label1_011"
		Me.Label1_011.Size = New System.Drawing.Size(121, 12)
		Me.Label1_011.TabIndex = 25
		Me.Label1_011.Text = "預り金Ｂ管理表"
		'
		'Label1_010
		'
		Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_010.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_010.Location = New System.Drawing.Point(312, 356)
		Me.Label1_010.Name = "Label1_010"
		Me.Label1_010.Size = New System.Drawing.Size(121, 12)
		Me.Label1_010.TabIndex = 24
		Me.Label1_010.Text = "入金一覧表"
		'
		'Label1_009
		'
		Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_009.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_009.Location = New System.Drawing.Point(312, 376)
		Me.Label1_009.Name = "Label1_009"
		Me.Label1_009.Size = New System.Drawing.Size(121, 12)
		Me.Label1_009.TabIndex = 23
		Me.Label1_009.Text = "請求書発行一覧"
		'
		'Label1_008
		'
		Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_008.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_008.Location = New System.Drawing.Point(312, 416)
		Me.Label1_008.Name = "Label1_008"
		Me.Label1_008.Size = New System.Drawing.Size(121, 12)
		Me.Label1_008.TabIndex = 22
		Me.Label1_008.Text = "売上・売掛金管理表"
		'
		'Label1_007
		'
		Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_007.Location = New System.Drawing.Point(312, 456)
		Me.Label1_007.Name = "Label1_007"
		Me.Label1_007.Size = New System.Drawing.Size(121, 12)
		Me.Label1_007.TabIndex = 21
		Me.Label1_007.Text = "粗利管理表"
		'
		'Label1_006
		'
		Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_006.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_006.Location = New System.Drawing.Point(312, 476)
		Me.Label1_006.Name = "Label1_006"
		Me.Label1_006.Size = New System.Drawing.Size(121, 12)
		Me.Label1_006.TabIndex = 20
		Me.Label1_006.Text = "担当者別売上実績表"
		'
		'Label1_005
		'
		Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_005.Location = New System.Drawing.Point(312, 272)
		Me.Label1_005.Name = "Label1_005"
		Me.Label1_005.Size = New System.Drawing.Size(121, 12)
		Me.Label1_005.TabIndex = 19
		Me.Label1_005.Text = "帳票名"
		'
		'Label1_004
		'
		Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_004.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_004.Location = New System.Drawing.Point(148, 230)
		Me.Label1_004.Name = "Label1_004"
		Me.Label1_004.Size = New System.Drawing.Size(569, 24)
		Me.Label1_004.TabIndex = 18
		Me.Label1_004.Text = "出力が完了の場合は「完了」にチェックを入れてください。"
		'
		'Label1_003
		'
		Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_003.Location = New System.Drawing.Point(148, 206)
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(569, 24)
		Me.Label1_003.TabIndex = 17
		Me.Label1_003.Text = "全ての月次帳票に関わる出力は完了しましたか？"
		'
		'Label1_002
		'
		Me.Label1_002.AutoSize = True
		Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_002.Location = New System.Drawing.Point(317, 182)
		Me.Label1_002.Name = "Label1_002"
		Me.Label1_002.Size = New System.Drawing.Size(104, 16)
		Me.Label1_002.TabIndex = 16
		Me.Label1_002.Text = "2001年7月度"
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(148, 182)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(569, 24)
		Me.Label1_000.TabIndex = 15
		Me.Label1_000.Text = "月次締上処理を行うと　　　　　　 の帳票が出力できなくなります。　　"
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_001.Location = New System.Drawing.Point(488, 148)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(121, 12)
		Me.Label1_001.TabIndex = 14
		Me.Label1_001.Text = "月度"
		'
		'Label4
		'
		Me.Label4.AutoSize = True
		Me.Label4.BackColor = System.Drawing.SystemColors.Control
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.ForeColor = System.Drawing.Color.Black
		Me.Label4.Location = New System.Drawing.Point(4, 53)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(94, 16)
		Me.Label4.TabIndex = 13
		Me.Label4.Text = "【月次締上】"
		'
		'lblMes_000
		'
		Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(357, 21)
		Me.lblMes_000.TabIndex = 12
		Me.lblMes_000.Text = "月次締上げ処理を行う場合は、実行ボタンを押してください。"
		'
		'Label1_030
		'
		Me.Label1_030.AutoSize = True
		Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_030.ForeColor = System.Drawing.Color.Black
		Me.Label1_030.Location = New System.Drawing.Point(712, 56)
		Me.Label1_030.Name = "Label1_030"
		Me.Label1_030.Size = New System.Drawing.Size(50, 13)
		Me.Label1_030.TabIndex = 0
		Me.Label1_030.Text = "ID：KK05"
		'
		'imgPoint
		'
		Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPoint.Location = New System.Drawing.Point(12, 80)
		Me.imgPoint.Name = "imgPoint"
		Me.imgPoint.Size = New System.Drawing.Size(12, 12)
		Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgPoint.TabIndex = 43
		Me.imgPoint.TabStop = False
		'
		'frmKK05
		'
		Me.AcceptButton = Me.cmdJikko
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(792, 573)
		Me.Controls.Add(Me.Picture1)
		Me.Controls.Add(Me.Check1_010)
		Me.Controls.Add(Me.Check1_001)
		Me.Controls.Add(Me.Check1_002)
		Me.Controls.Add(Me.Check1_008)
		Me.Controls.Add(Me.Check1_009)
		Me.Controls.Add(Me.Check1_007)
		Me.Controls.Add(Me.Check1_006)
		Me.Controls.Add(Me.Check1_005)
		Me.Controls.Add(Me.Check1_004)
		Me.Controls.Add(Me.Check1_003)
		Me.Controls.Add(Me.Check1_000)
		Me.Controls.Add(Me.cmdMenuBack)
		Me.Controls.Add(Me.cmdJikko)
		Me.Controls.Add(Me.imgHCopy)
		Me.Controls.Add(Me.imgHonda)
		Me.Controls.Add(Me.Label1_018)
		Me.Controls.Add(Me.Label1_017)
		Me.Controls.Add(Me.Label1_016)
		Me.Controls.Add(Me.Label1_015)
		Me.Controls.Add(Me.Label1_014)
		Me.Controls.Add(Me.Label1_012)
		Me.Controls.Add(Me.Label1_013)
		Me.Controls.Add(Me.Label1_011)
		Me.Controls.Add(Me.Label1_010)
		Me.Controls.Add(Me.Label1_009)
		Me.Controls.Add(Me.Label1_008)
		Me.Controls.Add(Me.Label1_007)
		Me.Controls.Add(Me.Label1_006)
		Me.Controls.Add(Me.Label1_005)
		Me.Controls.Add(Me.Label1_004)
		Me.Controls.Add(Me.Label1_003)
		Me.Controls.Add(Me.Label1_002)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label4)
		Me.Controls.Add(Me.lblMes_000)
		Me.Controls.Add(Me.Label1_030)
		Me.Controls.Add(Me.imgPoint)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.Name = "frmKK05"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "実績管理 - 月次締上"
		CType(Me.Picture1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Picture1.ResumeLayout(False)
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
		Me.imgHonda.ResumeLayout(False)
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
