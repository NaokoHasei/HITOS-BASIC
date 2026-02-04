<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKN01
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
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007, btn_AplMenu_008, btn_AplMenu_009, btn_AplMenu_011, btn_AplMenu_012, btn_AplMenu_013, btn_AplMenu_014, btn_AplMenu_015, btn_AplMenu_016, btn_AplMenu_017, btn_AplMenu_018, btn_AplMenu_019, btn_AplMenu_020, btn_AplMenu_021, btn_AplMenu_022, btn_AplMenu_023, btn_AplMenu_025, btn_AplMenu_029, btn_AplMenu_030, btn_AplMenu_031, btn_AplMenu_002, btn_AplMenu_010, btn_AplMenu_032, btn_AplMenu_033)
		Me.lbl_Title = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Title_002, lbl_Title_000, lbl_Title_001)
		Me.lin_dark = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_dark_002, lin_dark_003, lin_dark_001, lin_dark_000, lin_dark_004, lin_dark_005, lin_dark_006, lin_dark_007)
		Me.lin_light = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(lin_light_002, lin_light_003, lin_light_001, lin_light_000, lin_light_004, lin_light_005, lin_light_006, lin_light_007)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_022)
		Me.lbl_Exp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Exp_007, lbl_Exp_008, lbl_Exp_002, lbl_Exp_003, lbl_Exp_000, lbl_Exp_001, lbl_Exp_004, lbl_Exp_006, lbl_Exp_005)
		Me.lbl_SubTitle = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_SubTitle_005, lbl_SubTitle_001, lbl_SubTitle_000, lbl_SubTitle_002, lbl_SubTitle_004, lbl_SubTitle_003)
		Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_000)
		Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ScreenId_006)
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

	Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public lbl_Title As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lin_dark As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	Public lin_light As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_Exp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_SubTitle As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_ScreenId As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_008 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_009 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_011 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_012 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_013 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_014 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_015 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_016 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_017 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_018 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_019 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_020 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_021 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_022 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_023 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_025 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_029 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_030 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_031 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_010 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_032 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_033 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents HONDA_WING As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Title_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lin_dark_002 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_002 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_dark_003 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_003 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_dark_001 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_001 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_022 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lin_dark_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lbl_Exp_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Title_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Title_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lin_dark_004 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_dark_005 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_dark_006 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_dark_007 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lbl_SubTitle_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_SubTitle_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_SubTitle_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_SubTitle_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_SubTitle_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_SubTitle_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Exp_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ScreenId_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
	Public WithEvents img_ProcExp As CodeArchitects.VB6Library.VB6Image
	Public WithEvents lin_light_004 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_005 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_006 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents lin_light_007 As CodeArchitects.VB6Library.VB6Line

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKN01))
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_008 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_009 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_011 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_012 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_013 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_014 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_015 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_016 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_017 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_018 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_019 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_020 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_021 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_022 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_023 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_025 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_029 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_030 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_031 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_010 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_032 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_033 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.HONDA_WING = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_dark_002 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_002 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_dark_003 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_003 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_dark_001 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_001 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_022 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_dark_000 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_000 = New CodeArchitects.VB6Library.VB6Line
        Me.lbl_Exp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Title_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lin_dark_004 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_dark_005 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_dark_006 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_dark_007 = New CodeArchitects.VB6Library.VB6Line
        Me.lbl_SubTitle_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_SubTitle_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_SubTitle_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_SubTitle_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_SubTitle_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_SubTitle_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Exp_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp = New CodeArchitects.VB6Library.VB6Image
        Me.lin_light_004 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_005 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_006 = New CodeArchitects.VB6Library.VB6Line
        Me.lin_light_007 = New CodeArchitects.VB6Library.VB6Line
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_dark_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lin_light_007, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(800, 51)
        Me.img_Logo.TabIndex = 1
        Me.img_Logo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(112, 126)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_000.TabIndex = 8
        Me.btn_AplMenu_000.TabStop = False
        Me.btn_AplMenu_000.Text = "バックアップ"
        Me.btn_AplMenu_000.UseVisualStyleBackColor = False
        '
        'img_HdCopyIco
        '
        Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
        Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_HdCopyIco.Location = New System.Drawing.Point(768, 52)
        Me.img_HdCopyIco.Name = "img_HdCopyIco"
        Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
        Me.img_HdCopyIco.TabIndex = 3
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand1"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'btn_BackMenu
        '
        Me.btn_BackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btn_BackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_BackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_BackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btn_BackMenu.Name = "btn_BackMenu"
        Me.btn_BackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btn_BackMenu.TabIndex = 0
        Me.btn_BackMenu.Text = "メニュー"
        Me.btn_BackMenu.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_001
        '
        Me.btn_AplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(364, 126)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_001.TabIndex = 9
        Me.btn_AplMenu_001.TabStop = False
        Me.btn_AplMenu_001.Text = "リストア"
        Me.btn_AplMenu_001.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_003
        '
        Me.btn_AplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(196, 199)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_003.TabIndex = 16
        Me.btn_AplMenu_003.TabStop = False
        Me.btn_AplMenu_003.Text = "担当者名登録"
        Me.btn_AplMenu_003.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_004
        '
        Me.btn_AplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(112, 257)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_004.TabIndex = 18
        Me.btn_AplMenu_004.TabStop = False
        Me.btn_AplMenu_004.Text = "接触事由登録"
        Me.btn_AplMenu_004.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_005
        '
        Me.btn_AplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(196, 257)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_005.TabIndex = 19
        Me.btn_AplMenu_005.TabStop = False
        Me.btn_AplMenu_005.Text = "会員種類区分"
        Me.btn_AplMenu_005.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_006
        '
        Me.btn_AplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(280, 257)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_006.TabIndex = 20
        Me.btn_AplMenu_006.TabStop = False
        Me.btn_AplMenu_006.Text = "職業登録"
        Me.btn_AplMenu_006.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_007
        '
        Me.btn_AplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(364, 257)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_007.TabIndex = 21
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "免許種別登録"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_008
        '
        Me.btn_AplMenu_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_008.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_008.Location = New System.Drawing.Point(448, 257)
        Me.btn_AplMenu_008.Name = "btn_AplMenu_008"
        Me.btn_AplMenu_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_008.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_008.TabIndex = 22
        Me.btn_AplMenu_008.TabStop = False
        Me.btn_AplMenu_008.Text = "趣味登録"
        Me.btn_AplMenu_008.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_009
        '
        Me.btn_AplMenu_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_009.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_009.Location = New System.Drawing.Point(532, 257)
        Me.btn_AplMenu_009.Name = "btn_AplMenu_009"
        Me.btn_AplMenu_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_009.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_009.TabIndex = 23
        Me.btn_AplMenu_009.TabStop = False
        Me.btn_AplMenu_009.Text = "お客様その他"
        Me.btn_AplMenu_009.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_011
        '
        Me.btn_AplMenu_011.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_011.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_011.Location = New System.Drawing.Point(196, 315)
        Me.btn_AplMenu_011.Name = "btn_AplMenu_011"
        Me.btn_AplMenu_011.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_011.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_011.TabIndex = 26
        Me.btn_AplMenu_011.TabStop = False
        Me.btn_AplMenu_011.Text = "メーカー登録"
        Me.btn_AplMenu_011.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_012
        '
        Me.btn_AplMenu_012.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_012.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_012.Location = New System.Drawing.Point(280, 315)
        Me.btn_AplMenu_012.Name = "btn_AplMenu_012"
        Me.btn_AplMenu_012.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_012.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_012.TabIndex = 27
        Me.btn_AplMenu_012.TabStop = False
        Me.btn_AplMenu_012.Text = "在庫置場登録"
        Me.btn_AplMenu_012.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_013
        '
        Me.btn_AplMenu_013.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_013.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_013.Location = New System.Drawing.Point(364, 315)
        Me.btn_AplMenu_013.Name = "btn_AplMenu_013"
        Me.btn_AplMenu_013.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_013.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_013.TabIndex = 28
        Me.btn_AplMenu_013.TabStop = False
        Me.btn_AplMenu_013.Text = "仕入先名登録"
        Me.btn_AplMenu_013.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_014
        '
        Me.btn_AplMenu_014.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_014.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_014.Location = New System.Drawing.Point(448, 315)
        Me.btn_AplMenu_014.Name = "btn_AplMenu_014"
        Me.btn_AplMenu_014.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_014.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_014.TabIndex = 29
        Me.btn_AplMenu_014.TabStop = False
        Me.btn_AplMenu_014.Text = "登録地区登録"
        Me.btn_AplMenu_014.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_015
        '
        Me.btn_AplMenu_015.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_015.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_015.Location = New System.Drawing.Point(532, 315)
        Me.btn_AplMenu_015.Name = "btn_AplMenu_015"
        Me.btn_AplMenu_015.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_015.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_015.TabIndex = 30
        Me.btn_AplMenu_015.TabStop = False
        Me.btn_AplMenu_015.Text = "商品区分登録"
        Me.btn_AplMenu_015.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_016
        '
        Me.btn_AplMenu_016.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_016.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_016.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_016.Location = New System.Drawing.Point(616, 315)
        Me.btn_AplMenu_016.Name = "btn_AplMenu_016"
        Me.btn_AplMenu_016.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_016.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_016.TabIndex = 31
        Me.btn_AplMenu_016.TabStop = False
        Me.btn_AplMenu_016.Text = "商品情報登録"
        Me.btn_AplMenu_016.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_017
        '
        Me.btn_AplMenu_017.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_017.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_017.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_017.Location = New System.Drawing.Point(700, 315)
        Me.btn_AplMenu_017.Name = "btn_AplMenu_017"
        Me.btn_AplMenu_017.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_017.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_017.TabIndex = 32
        Me.btn_AplMenu_017.TabStop = False
        Me.btn_AplMenu_017.Text = "自店カテゴリ"
        Me.btn_AplMenu_017.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_018
        '
        Me.btn_AplMenu_018.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_018.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_018.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_018.Location = New System.Drawing.Point(112, 373)
        Me.btn_AplMenu_018.Name = "btn_AplMenu_018"
        Me.btn_AplMenu_018.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_018.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_018.TabIndex = 34
        Me.btn_AplMenu_018.TabStop = False
        Me.btn_AplMenu_018.Text = "保険会社登録"
        Me.btn_AplMenu_018.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_019
        '
        Me.btn_AplMenu_019.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_019.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_019.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_019.Location = New System.Drawing.Point(196, 373)
        Me.btn_AplMenu_019.Name = "btn_AplMenu_019"
        Me.btn_AplMenu_019.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_019.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_019.TabIndex = 35
        Me.btn_AplMenu_019.TabStop = False
        Me.btn_AplMenu_019.Text = "修理区分登録"
        Me.btn_AplMenu_019.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_020
        '
        Me.btn_AplMenu_020.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_020.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_020.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_020.Location = New System.Drawing.Point(280, 373)
        Me.btn_AplMenu_020.Name = "btn_AplMenu_020"
        Me.btn_AplMenu_020.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_020.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_020.TabIndex = 36
        Me.btn_AplMenu_020.TabStop = False
        Me.btn_AplMenu_020.Text = "修理内容登録"
        Me.btn_AplMenu_020.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_021
        '
        Me.btn_AplMenu_021.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_021.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_021.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_021.Location = New System.Drawing.Point(364, 373)
        Me.btn_AplMenu_021.Name = "btn_AplMenu_021"
        Me.btn_AplMenu_021.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_021.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_021.TabIndex = 37
        Me.btn_AplMenu_021.TabStop = False
        Me.btn_AplMenu_021.Text = "クレジット利率"
        Me.btn_AplMenu_021.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_022
        '
        Me.btn_AplMenu_022.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_022.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_022.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_022.Location = New System.Drawing.Point(448, 373)
        Me.btn_AplMenu_022.Name = "btn_AplMenu_022"
        Me.btn_AplMenu_022.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_022.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_022.TabIndex = 38
        Me.btn_AplMenu_022.TabStop = False
        Me.btn_AplMenu_022.Text = "修理明細区分"
        Me.btn_AplMenu_022.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_023
        '
        Me.btn_AplMenu_023.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_023.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_023.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_023.Location = New System.Drawing.Point(532, 373)
        Me.btn_AplMenu_023.Name = "btn_AplMenu_023"
        Me.btn_AplMenu_023.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_023.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_023.TabIndex = 39
        Me.btn_AplMenu_023.TabStop = False
        Me.btn_AplMenu_023.Text = "期限切データ"
        Me.btn_AplMenu_023.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_025
        '
        Me.btn_AplMenu_025.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_025.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_025.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_025.Location = New System.Drawing.Point(112, 435)
        Me.btn_AplMenu_025.Name = "btn_AplMenu_025"
        Me.btn_AplMenu_025.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_025.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_025.TabIndex = 42
        Me.btn_AplMenu_025.TabStop = False
        Me.btn_AplMenu_025.Text = "自賠責保険料"
        Me.btn_AplMenu_025.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_029
        '
        Me.btn_AplMenu_029.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_029.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_029.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_029.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_029.Location = New System.Drawing.Point(196, 435)
        Me.btn_AplMenu_029.Name = "btn_AplMenu_029"
        Me.btn_AplMenu_029.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_029.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_029.TabIndex = 47
        Me.btn_AplMenu_029.TabStop = False
        Me.btn_AplMenu_029.Text = "登録書類項目"
        Me.btn_AplMenu_029.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_030
        '
        Me.btn_AplMenu_030.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_030.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_030.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_030.Location = New System.Drawing.Point(112, 511)
        Me.btn_AplMenu_030.Name = "btn_AplMenu_030"
        Me.btn_AplMenu_030.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_030.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_030.TabIndex = 51
        Me.btn_AplMenu_030.TabStop = False
        Me.btn_AplMenu_030.Text = "環境設定"
        Me.btn_AplMenu_030.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_031
        '
        Me.btn_AplMenu_031.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_031.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_031.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_031.Location = New System.Drawing.Point(364, 511)
        Me.btn_AplMenu_031.Name = "btn_AplMenu_031"
        Me.btn_AplMenu_031.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_031.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_031.TabIndex = 52
        Me.btn_AplMenu_031.TabStop = False
        Me.btn_AplMenu_031.Text = "業務使用制限"
        Me.btn_AplMenu_031.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_002
        '
        Me.btn_AplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(112, 199)
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_002.TabIndex = 15
        Me.btn_AplMenu_002.TabStop = False
        Me.btn_AplMenu_002.Text = "店舗情報登録"
        Me.btn_AplMenu_002.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_010
        '
        Me.btn_AplMenu_010.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_010.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_010.Location = New System.Drawing.Point(112, 315)
        Me.btn_AplMenu_010.Name = "btn_AplMenu_010"
        Me.btn_AplMenu_010.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_010.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_010.TabIndex = 25
        Me.btn_AplMenu_010.TabStop = False
        Me.btn_AplMenu_010.Text = "商品情報取込"
        Me.btn_AplMenu_010.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_032
        '
        Me.btn_AplMenu_032.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_032.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_032.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_032.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_032.Location = New System.Drawing.Point(616, 257)
        Me.btn_AplMenu_032.Name = "btn_AplMenu_032"
        Me.btn_AplMenu_032.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_032.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_032.TabIndex = 58
        Me.btn_AplMenu_032.TabStop = False
        Me.btn_AplMenu_032.Text = "住所変更"
        Me.btn_AplMenu_032.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_033
        '
        Me.btn_AplMenu_033.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_033.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_033.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_033.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_033.Location = New System.Drawing.Point(280, 435)
        Me.btn_AplMenu_033.Name = "btn_AplMenu_033"
        Me.btn_AplMenu_033.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_033.Size = New System.Drawing.Size(78, 50)
        Me.btn_AplMenu_033.TabIndex = 59
        Me.btn_AplMenu_033.TabStop = False
        Me.btn_AplMenu_033.Text = "e-JIBAI接続"
        Me.btn_AplMenu_033.UseVisualStyleBackColor = False
        '
        'HONDA_WING
        '
        Me.HONDA_WING.BackColor = System.Drawing.Color.White
        Me.HONDA_WING.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.HONDA_WING.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HONDA_WING.ForeColor = System.Drawing.SystemColors.ControlText
        Me.HONDA_WING.Location = New System.Drawing.Point(8, 16)
        Me.HONDA_WING.Name = "HONDA_WING"
        Me.HONDA_WING.Size = New System.Drawing.Size(145, 49)
        Me.HONDA_WING.TabIndex = 2
        '
        'lbl_Title_002
        '
        Me.lbl_Title_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_002.Location = New System.Drawing.Point(21, 497)
        Me.lbl_Title_002.Name = "lbl_Title_002"
        Me.lbl_Title_002.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_002.TabIndex = 50
        Me.lbl_Title_002.Text = "システム設定"
        '
        'lin_dark_002
        '
        Me.lin_dark_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_002.Container = Me
        Me.lin_dark_002.Name = "lin_dark_002"
        Me.lin_dark_002.Name6 = "lin_dark_002"
        Me.lin_dark_002.ParentForm = Me
        Me.lin_dark_002.X1 = 5345.0!
        Me.lin_dark_002.X2 = 2880.0!
        Me.lin_dark_002.Y1 = 8325.0!
        Me.lin_dark_002.Y2 = 8325.0!
        '
        'lin_light_002
        '
        Me.lin_light_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_002.BorderWidth = CType(2, Short)
        Me.lin_light_002.Container = Me
        Me.lin_light_002.Name = "lin_light_002"
        Me.lin_light_002.Name6 = "lin_light_002"
        Me.lin_light_002.ParentForm = Me
        Me.lin_light_002.X1 = 5345.0!
        Me.lin_light_002.X2 = 2880.0!
        Me.lin_light_002.Y1 = 8320.0!
        Me.lin_light_002.Y2 = 8320.0!
        '
        'lin_dark_003
        '
        Me.lin_dark_003.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_003.Container = Me
        Me.lin_dark_003.Name = "lin_dark_003"
        Me.lin_dark_003.Name6 = "lin_dark_003"
        Me.lin_dark_003.ParentForm = Me
        Me.lin_dark_003.X1 = 9125.0!
        Me.lin_dark_003.X2 = 6660.0!
        Me.lin_dark_003.Y1 = 8325.0!
        Me.lin_dark_003.Y2 = 8325.0!
        '
        'lin_light_003
        '
        Me.lin_light_003.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_003.BorderWidth = CType(2, Short)
        Me.lin_light_003.Container = Me
        Me.lin_light_003.Name = "lin_light_003"
        Me.lin_light_003.Name6 = "lin_light_003"
        Me.lin_light_003.ParentForm = Me
        Me.lin_light_003.X1 = 9125.0!
        Me.lin_light_003.X2 = 6660.0!
        Me.lin_light_003.Y1 = 8320.0!
        Me.lin_light_003.Y2 = 8320.0!
        '
        'lin_dark_001
        '
        Me.lin_dark_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_001.Container = Me
        Me.lin_dark_001.Name = "lin_dark_001"
        Me.lin_dark_001.Name6 = "lin_dark_001"
        Me.lin_dark_001.ParentForm = Me
        Me.lin_dark_001.X1 = 9125.0!
        Me.lin_dark_001.X2 = 6660.0!
        Me.lin_dark_001.Y1 = 2520.0!
        Me.lin_dark_001.Y2 = 2520.0!
        '
        'lin_light_001
        '
        Me.lin_light_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_001.BorderWidth = CType(2, Short)
        Me.lin_light_001.Container = Me
        Me.lin_light_001.Name = "lin_light_001"
        Me.lin_light_001.Name6 = "lin_light_001"
        Me.lin_light_001.ParentForm = Me
        Me.lin_light_001.X1 = 9125.0!
        Me.lin_light_001.X2 = 6660.0!
        Me.lin_light_001.Y1 = 2520.0!
        Me.lin_light_001.Y2 = 2520.0!
        '
        'Label1_022
        '
        Me.Label1_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_022.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_022.Location = New System.Drawing.Point(458, 431)
        Me.Label1_022.Name = "Label1_022"
        Me.Label1_022.Size = New System.Drawing.Size(200, 12)
        Me.Label1_022.TabIndex = 46
        '
        'lbl_Exp_007
        '
        Me.lbl_Exp_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_007.Location = New System.Drawing.Point(444, 529)
        Me.lbl_Exp_007.Name = "lbl_Exp_007"
        Me.lbl_Exp_007.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_007.TabIndex = 55
        Me.lbl_Exp_007.Text = "各業務を使用するための"
        '
        'lbl_Exp_008
        '
        Me.lbl_Exp_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_008.Location = New System.Drawing.Point(444, 541)
        Me.lbl_Exp_008.Name = "lbl_Exp_008"
        Me.lbl_Exp_008.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_008.TabIndex = 57
        Me.lbl_Exp_008.Text = "パスワードを設定します。"
        '
        'lbl_Exp_002
        '
        Me.lbl_Exp_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_002.Location = New System.Drawing.Point(444, 140)
        Me.lbl_Exp_002.Name = "lbl_Exp_002"
        Me.lbl_Exp_002.Size = New System.Drawing.Size(171, 12)
        Me.lbl_Exp_002.TabIndex = 11
        Me.lbl_Exp_002.Text = "手動でデータベースのリストア"
        '
        'lbl_Exp_003
        '
        Me.lbl_Exp_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_003.Location = New System.Drawing.Point(444, 154)
        Me.lbl_Exp_003.Name = "lbl_Exp_003"
        Me.lbl_Exp_003.Size = New System.Drawing.Size(171, 12)
        Me.lbl_Exp_003.TabIndex = 13
        Me.lbl_Exp_003.Text = "を行います。"
        '
        'lin_dark_000
        '
        Me.lin_dark_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_000.Container = Me
        Me.lin_dark_000.Name = "lin_dark_000"
        Me.lin_dark_000.Name6 = "lin_dark_000"
        Me.lin_dark_000.ParentForm = Me
        Me.lin_dark_000.X1 = 5345.0!
        Me.lin_dark_000.X2 = 2880.0!
        Me.lin_dark_000.Y1 = 2520.0!
        Me.lin_dark_000.Y2 = 2520.0!
        '
        'lin_light_000
        '
        Me.lin_light_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_000.BorderWidth = CType(2, Short)
        Me.lin_light_000.Container = Me
        Me.lin_light_000.Name = "lin_light_000"
        Me.lin_light_000.Name6 = "lin_light_000"
        Me.lin_light_000.ParentForm = Me
        Me.lin_light_000.X1 = 5345.0!
        Me.lin_light_000.X2 = 2880.0!
        Me.lin_light_000.Y1 = 2520.0!
        Me.lin_light_000.Y2 = 2520.0!
        '
        'lbl_Exp_000
        '
        Me.lbl_Exp_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_000.Location = New System.Drawing.Point(192, 140)
        Me.lbl_Exp_000.Name = "lbl_Exp_000"
        Me.lbl_Exp_000.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_000.TabIndex = 10
        Me.lbl_Exp_000.Text = "手動でデータベースのバック"
        '
        'lbl_Exp_001
        '
        Me.lbl_Exp_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_001.Location = New System.Drawing.Point(192, 154)
        Me.lbl_Exp_001.Name = "lbl_Exp_001"
        Me.lbl_Exp_001.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_001.TabIndex = 12
        Me.lbl_Exp_001.Text = "アップを行います。"
        '
        'lbl_Exp_004
        '
        Me.lbl_Exp_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_004.Location = New System.Drawing.Point(192, 518)
        Me.lbl_Exp_004.Name = "lbl_Exp_004"
        Me.lbl_Exp_004.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_004.TabIndex = 53
        Me.lbl_Exp_004.Text = "データベースのフォルダ及び"
        '
        'lbl_Title_000
        '
        Me.lbl_Title_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_000.Location = New System.Drawing.Point(21, 105)
        Me.lbl_Title_000.Name = "lbl_Title_000"
        Me.lbl_Title_000.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_000.TabIndex = 7
        Me.lbl_Title_000.Text = "バックアップ"
        '
        'lbl_Title_001
        '
        Me.lbl_Title_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Title_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Title_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Title_001.Location = New System.Drawing.Point(21, 182)
        Me.lbl_Title_001.Name = "lbl_Title_001"
        Me.lbl_Title_001.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Title_001.TabIndex = 14
        Me.lbl_Title_001.Text = "テーブルメンテナンス"
        '
        'lin_dark_004
        '
        Me.lin_dark_004.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_004.Container = Me
        Me.lin_dark_004.Name = "lin_dark_004"
        Me.lin_dark_004.Name6 = "lin_dark_004"
        Me.lin_dark_004.ParentForm = Me
        Me.lin_dark_004.X1 = 11495.0!
        Me.lin_dark_004.X2 = 1710.0!
        Me.lin_dark_004.Y1 = 3780.0!
        Me.lin_dark_004.Y2 = 3780.0!
        '
        'lin_dark_005
        '
        Me.lin_dark_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_005.Container = Me
        Me.lin_dark_005.Name = "lin_dark_005"
        Me.lin_dark_005.Name6 = "lin_dark_005"
        Me.lin_dark_005.ParentForm = Me
        Me.lin_dark_005.X1 = 11495.0!
        Me.lin_dark_005.X2 = 1710.0!
        Me.lin_dark_005.Y1 = 4650.0!
        Me.lin_dark_005.Y2 = 4650.0!
        '
        'lin_dark_006
        '
        Me.lin_dark_006.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_006.Container = Me
        Me.lin_dark_006.Name = "lin_dark_006"
        Me.lin_dark_006.Name6 = "lin_dark_006"
        Me.lin_dark_006.ParentForm = Me
        Me.lin_dark_006.X1 = 11495.0!
        Me.lin_dark_006.X2 = 1710.0!
        Me.lin_dark_006.Y1 = 5520.0!
        Me.lin_dark_006.Y2 = 5520.0!
        '
        'lin_dark_007
        '
        Me.lin_dark_007.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.lin_dark_007.Container = Me
        Me.lin_dark_007.Name = "lin_dark_007"
        Me.lin_dark_007.Name6 = "lin_dark_007"
        Me.lin_dark_007.ParentForm = Me
        Me.lin_dark_007.X1 = 11495.0!
        Me.lin_dark_007.X2 = 1710.0!
        Me.lin_dark_007.Y1 = 6390.0!
        Me.lin_dark_007.Y2 = 6390.0!
        '
        'lbl_SubTitle_005
        '
        Me.lbl_SubTitle_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_005.Location = New System.Drawing.Point(32, 455)
        Me.lbl_SubTitle_005.Name = "lbl_SubTitle_005"
        Me.lbl_SubTitle_005.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_005.TabIndex = 49
        Me.lbl_SubTitle_005.Text = "登録書類関連"
        '
        'lbl_SubTitle_001
        '
        Me.lbl_SubTitle_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_001.Location = New System.Drawing.Point(32, 275)
        Me.lbl_SubTitle_001.Name = "lbl_SubTitle_001"
        Me.lbl_SubTitle_001.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_001.TabIndex = 24
        Me.lbl_SubTitle_001.Text = "お客様関連"
        '
        'lbl_Exp_006
        '
        Me.lbl_Exp_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_006.Location = New System.Drawing.Point(192, 541)
        Me.lbl_Exp_006.Name = "lbl_Exp_006"
        Me.lbl_Exp_006.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_006.TabIndex = 56
        Me.lbl_Exp_006.Text = "フォルダを設定します。"
        '
        'lbl_SubTitle_000
        '
        Me.lbl_SubTitle_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_000.Location = New System.Drawing.Point(32, 217)
        Me.lbl_SubTitle_000.Name = "lbl_SubTitle_000"
        Me.lbl_SubTitle_000.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_000.TabIndex = 17
        Me.lbl_SubTitle_000.Text = "店舗関連"
        '
        'lbl_SubTitle_002
        '
        Me.lbl_SubTitle_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_002.Location = New System.Drawing.Point(32, 333)
        Me.lbl_SubTitle_002.Name = "lbl_SubTitle_002"
        Me.lbl_SubTitle_002.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_002.TabIndex = 33
        Me.lbl_SubTitle_002.Text = "製品関連"
        '
        'lbl_SubTitle_004
        '
        Me.lbl_SubTitle_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_004.Location = New System.Drawing.Point(32, 439)
        Me.lbl_SubTitle_004.Name = "lbl_SubTitle_004"
        Me.lbl_SubTitle_004.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_004.TabIndex = 48
        Me.lbl_SubTitle_004.Text = "自賠責／"
        '
        'lbl_SubTitle_003
        '
        Me.lbl_SubTitle_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_SubTitle_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_SubTitle_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_SubTitle_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_SubTitle_003.Location = New System.Drawing.Point(32, 391)
        Me.lbl_SubTitle_003.Name = "lbl_SubTitle_003"
        Me.lbl_SubTitle_003.Size = New System.Drawing.Size(100, 12)
        Me.lbl_SubTitle_003.TabIndex = 40
        Me.lbl_SubTitle_003.Text = "商談関連"
        '
        'lbl_ProcExp_000
        '
        Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 80)
        Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(405, 12)
        Me.lbl_ProcExp_000.TabIndex = 6
        Me.lbl_ProcExp_000.Text = "システム設定項目を選択してください。"
        '
        'lbl_Exp_005
        '
        Me.lbl_Exp_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Exp_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Exp_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Exp_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Exp_005.Location = New System.Drawing.Point(192, 529)
        Me.lbl_Exp_005.Name = "lbl_Exp_005"
        Me.lbl_Exp_005.Size = New System.Drawing.Size(167, 12)
        Me.lbl_Exp_005.TabIndex = 54
        Me.lbl_Exp_005.Text = "各種帳票フォーマットの"
        '
        'lbl_ScreenId_006
        '
        Me.lbl_ScreenId_006.AutoSize = True
        Me.lbl_ScreenId_006.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ScreenId_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId_006.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId_006.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId_006.Name = "lbl_ScreenId_006"
        Me.lbl_ScreenId_006.Size = New System.Drawing.Size(51, 13)
        Me.lbl_ScreenId_006.TabIndex = 5
        Me.lbl_ScreenId_006.Text = "ID：KN01"
        '
        'lbl_ProcName
        '
        Me.lbl_ProcName.AutoSize = True
        Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
        Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
        Me.lbl_ProcName.Name = "lbl_ProcName"
        Me.lbl_ProcName.Size = New System.Drawing.Size(187, 16)
        Me.lbl_ProcName.TabIndex = 4
        Me.lbl_ProcName.Text = "【 システム設定メニュー】"
        '
        'img_ProcExp
        '
        Me.img_ProcExp.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp.Image = CType(resources.GetObject("img_ProcExp.Image"), System.Drawing.Image)
        Me.img_ProcExp.Location = New System.Drawing.Point(12, 80)
        Me.img_ProcExp.Name = "img_ProcExp"
        Me.img_ProcExp.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp.TabIndex = 61
        Me.img_ProcExp.TabStop = False
        '
        'lin_light_004
        '
        Me.lin_light_004.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_004.BorderWidth = CType(2, Short)
        Me.lin_light_004.Container = Me
        Me.lin_light_004.Name = "lin_light_004"
        Me.lin_light_004.Name6 = "lin_light_004"
        Me.lin_light_004.ParentForm = Me
        Me.lin_light_004.X1 = 11495.0!
        Me.lin_light_004.X2 = 1710.0!
        Me.lin_light_004.Y1 = 3780.0!
        Me.lin_light_004.Y2 = 3780.0!
        '
        'lin_light_005
        '
        Me.lin_light_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_005.BorderWidth = CType(2, Short)
        Me.lin_light_005.Container = Me
        Me.lin_light_005.Name = "lin_light_005"
        Me.lin_light_005.Name6 = "lin_light_005"
        Me.lin_light_005.ParentForm = Me
        Me.lin_light_005.X1 = 11495.0!
        Me.lin_light_005.X2 = 1710.0!
        Me.lin_light_005.Y1 = 4650.0!
        Me.lin_light_005.Y2 = 4650.0!
        '
        'lin_light_006
        '
        Me.lin_light_006.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_006.BorderWidth = CType(2, Short)
        Me.lin_light_006.Container = Me
        Me.lin_light_006.Name = "lin_light_006"
        Me.lin_light_006.Name6 = "lin_light_006"
        Me.lin_light_006.ParentForm = Me
        Me.lin_light_006.X1 = 11495.0!
        Me.lin_light_006.X2 = 1710.0!
        Me.lin_light_006.Y1 = 5520.0!
        Me.lin_light_006.Y2 = 5520.0!
        '
        'lin_light_007
        '
        Me.lin_light_007.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lin_light_007.BorderWidth = CType(2, Short)
        Me.lin_light_007.Container = Me
        Me.lin_light_007.Name = "lin_light_007"
        Me.lin_light_007.Name6 = "lin_light_007"
        Me.lin_light_007.ParentForm = Me
        Me.lin_light_007.X1 = 11495.0!
        Me.lin_light_007.X2 = 1710.0!
        Me.lin_light_007.Y1 = 6390.0!
        Me.lin_light_007.Y2 = 6390.0!
        '
        'frmKN01
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.btn_AplMenu_000)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.btn_BackMenu)
        Me.Controls.Add(Me.btn_AplMenu_001)
        Me.Controls.Add(Me.btn_AplMenu_003)
        Me.Controls.Add(Me.btn_AplMenu_004)
        Me.Controls.Add(Me.btn_AplMenu_005)
        Me.Controls.Add(Me.btn_AplMenu_006)
        Me.Controls.Add(Me.btn_AplMenu_007)
        Me.Controls.Add(Me.btn_AplMenu_008)
        Me.Controls.Add(Me.btn_AplMenu_009)
        Me.Controls.Add(Me.btn_AplMenu_011)
        Me.Controls.Add(Me.btn_AplMenu_012)
        Me.Controls.Add(Me.btn_AplMenu_013)
        Me.Controls.Add(Me.btn_AplMenu_014)
        Me.Controls.Add(Me.btn_AplMenu_015)
        Me.Controls.Add(Me.btn_AplMenu_016)
        Me.Controls.Add(Me.btn_AplMenu_017)
        Me.Controls.Add(Me.btn_AplMenu_018)
        Me.Controls.Add(Me.btn_AplMenu_019)
        Me.Controls.Add(Me.btn_AplMenu_020)
        Me.Controls.Add(Me.btn_AplMenu_021)
        Me.Controls.Add(Me.btn_AplMenu_022)
        Me.Controls.Add(Me.btn_AplMenu_023)
        Me.Controls.Add(Me.btn_AplMenu_025)
        Me.Controls.Add(Me.btn_AplMenu_029)
        Me.Controls.Add(Me.btn_AplMenu_030)
        Me.Controls.Add(Me.btn_AplMenu_031)
        Me.Controls.Add(Me.btn_AplMenu_002)
        Me.Controls.Add(Me.btn_AplMenu_010)
        Me.Controls.Add(Me.btn_AplMenu_032)
        Me.Controls.Add(Me.btn_AplMenu_033)
        Me.Controls.Add(Me.HONDA_WING)
        Me.Controls.Add(Me.lbl_Title_002)
        Me.Controls.Add(Me.Label1_022)
        Me.Controls.Add(Me.lbl_Exp_007)
        Me.Controls.Add(Me.lbl_Exp_008)
        Me.Controls.Add(Me.lbl_Exp_002)
        Me.Controls.Add(Me.lbl_Exp_003)
        Me.Controls.Add(Me.lbl_Exp_000)
        Me.Controls.Add(Me.lbl_Exp_001)
        Me.Controls.Add(Me.lbl_Exp_004)
        Me.Controls.Add(Me.lbl_Title_000)
        Me.Controls.Add(Me.lbl_Title_001)
        Me.Controls.Add(Me.lbl_SubTitle_005)
        Me.Controls.Add(Me.lbl_SubTitle_001)
        Me.Controls.Add(Me.lbl_Exp_006)
        Me.Controls.Add(Me.lbl_SubTitle_000)
        Me.Controls.Add(Me.lbl_SubTitle_002)
        Me.Controls.Add(Me.lbl_SubTitle_004)
        Me.Controls.Add(Me.lbl_SubTitle_003)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Controls.Add(Me.lbl_Exp_005)
        Me.Controls.Add(Me.lbl_ScreenId_006)
        Me.Controls.Add(Me.img_ProcExp)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKN01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - システム設定メニュー"
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_dark_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lin_light_007, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
