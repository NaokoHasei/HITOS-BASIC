<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKN05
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
		Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
		Me.opt_AutoBackup = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(opt_AutoBackup_000, opt_AutoBackup_001)
        'Me.imtxt_Folder = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxt_Folder_001, imtxt_Folder_002, imtxt_Folder_003, imtxt_Folder_004, imtxt_Folder_006, imtxt_Folder_007, imtxt_Folder_008, imtxt_Folder_009, imtxt_Folder_010, imtxt_Folder_011, imtxt_Folder_012, imtxt_Folder_005, imtxt_Folder_013, imtxt_Folder_014, imtxt_Folder_015)
        Me.btn_CfFolder = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_CfFolder_001, btn_CfFolder_002, btn_CfFolder_003, btn_CfFolder_004, btn_CfFolder_005, btn_CfFolder_006, btn_CfFolder_007, btn_CfFolder_008, btn_CfFolder_009, btn_CfFolder_012, btn_CfFolder_013, btn_CfFolder_014, btn_CfFolder_015)
        Me.lbl_Folder = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Folder_015, lbl_Folder_013, lbl_Folder_014, lbl_Folder_005, lbl_Folder_004, lbl_Folder_012, lbl_Folder_009, lbl_Folder_008, lbl_Folder_007, lbl_Folder_006, lbl_Folder_003, lbl_Folder_001, lbl_Folder_002)
        Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_000)
        Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_000)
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
    Public opt_AutoBackup As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    'Public imtxt_Folder As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
    Public btn_CfFolder As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public lbl_Folder As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
    Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents fra_Folder As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents fra_AutoBackup As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents opt_AutoBackup_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents opt_AutoBackup_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imtxt_Folder_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_007 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_008 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_009 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_012 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_005 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btn_CfFolder_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_008 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_009 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_012 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxt_Folder_013 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_Folder_014 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btn_CfFolder_013 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_CfFolder_014 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxt_Folder_015 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btn_CfFolder_015 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lbl_Folder_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_AutoBackup As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_tyouhyou As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_Folder_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_FileName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_Regist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKN05))
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.fra_Folder = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.fra_AutoBackup = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.opt_AutoBackup_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.opt_AutoBackup_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imtxt_Folder_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_012 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btn_CfFolder_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_008 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_009 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_012 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxt_Folder_013 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_Folder_014 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btn_CfFolder_013 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_014 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxt_Folder_015 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btn_CfFolder_015 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lbl_Folder_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_014 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_AutoBackup = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_012 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_tyouhyou = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FileName = New CodeArchitects.VB6Library.VB6Label
        Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_Regist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.img_Logo.SuspendLayout()
        Me.fra_Folder.SuspendLayout()
        Me.fra_AutoBackup.SuspendLayout()
        CType(Me.imtxt_Folder_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_012, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_013, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_014, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_Folder_015, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_000)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_001)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_002)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_003)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_004)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_005)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_006)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_007)
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(800, 51)
        Me.img_Logo.TabIndex = 16
        Me.img_Logo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_000.TabIndex = 17
        Me.btn_AplMenu_000.TabStop = False
        Me.btn_AplMenu_000.Text = "SSCommand1"
        Me.btn_AplMenu_000.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_001
        '
        Me.btn_AplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(715, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 24
        Me.btn_AplMenu_001.TabStop = False
        Me.btn_AplMenu_001.Text = "SSCommand1"
        Me.btn_AplMenu_001.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_002
        '
        Me.btn_AplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(229, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_002.TabIndex = 18
        Me.btn_AplMenu_002.TabStop = False
        Me.btn_AplMenu_002.Text = "SSCommand1"
        Me.btn_AplMenu_002.UseMaskColor = True
        Me.btn_AplMenu_002.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_003
        '
        Me.btn_AplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(310, 0)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_003.TabIndex = 19
        Me.btn_AplMenu_003.TabStop = False
        Me.btn_AplMenu_003.Text = "SSCommand1"
        Me.btn_AplMenu_003.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_004
        '
        Me.btn_AplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(391, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 20
        Me.btn_AplMenu_004.TabStop = False
        Me.btn_AplMenu_004.Text = "SSCommand1"
        Me.btn_AplMenu_004.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_005
        '
        Me.btn_AplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(472, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 21
        Me.btn_AplMenu_005.TabStop = False
        Me.btn_AplMenu_005.Text = "SSCommand1"
        Me.btn_AplMenu_005.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_006
        '
        Me.btn_AplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(553, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 22
        Me.btn_AplMenu_006.TabStop = False
        Me.btn_AplMenu_006.Text = "SSCommand1"
        Me.btn_AplMenu_006.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_007
        '
        Me.btn_AplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(634, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 23
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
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
        Me.img_HdCopyIco.TabIndex = 25
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'fra_Folder
        '
        Me.fra_Folder.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.fra_Folder.BackColor = System.Drawing.Color.White
        Me.fra_Folder.Controls.Add(Me.fra_AutoBackup)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_001)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_002)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_003)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_004)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_006)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_007)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_008)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_009)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_012)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_005)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_001)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_002)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_003)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_004)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_005)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_006)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_007)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_008)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_009)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_012)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_013)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_014)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_013)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_014)
        Me.fra_Folder.Controls.Add(Me.imtxt_Folder_015)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_015)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_015)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_013)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_014)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_005)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_004)
        Me.fra_Folder.Controls.Add(Me.lbl_AutoBackup)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_012)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_009)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_008)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_007)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_006)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_003)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_001)
        Me.fra_Folder.Controls.Add(Me.lbl_tyouhyou)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_002)
        Me.fra_Folder.Controls.Add(Me.lbl_FileName)
        Me.fra_Folder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fra_Folder.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fra_Folder.Location = New System.Drawing.Point(35, 107)
        Me.fra_Folder.Name = "fra_Folder"
        Me.fra_Folder.Size = New System.Drawing.Size(689, 421)
        Me.fra_Folder.TabIndex = 29
        Me.fra_Folder.Text = "Frame1"
        '
        'fra_AutoBackup
        '
        Me.fra_AutoBackup.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.fra_AutoBackup.BackColor = System.Drawing.Color.White
        Me.fra_AutoBackup.Controls.Add(Me.opt_AutoBackup_000)
        Me.fra_AutoBackup.Controls.Add(Me.opt_AutoBackup_001)
        Me.fra_AutoBackup.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fra_AutoBackup.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fra_AutoBackup.Location = New System.Drawing.Point(268, 31)
        Me.fra_AutoBackup.Name = "fra_AutoBackup"
        Me.fra_AutoBackup.Size = New System.Drawing.Size(176, 18)
        Me.fra_AutoBackup.TabIndex = 32
        Me.fra_AutoBackup.Text = "Frame1"
        '
        'opt_AutoBackup_000
        '
        Me.opt_AutoBackup_000.BackColor = System.Drawing.Color.White
        Me.opt_AutoBackup_000.Checked = True
        Me.opt_AutoBackup_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_AutoBackup_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_AutoBackup_000.Location = New System.Drawing.Point(0, 0)
        Me.opt_AutoBackup_000.Name = "opt_AutoBackup_000"
        Me.opt_AutoBackup_000.Size = New System.Drawing.Size(50, 18)
        Me.opt_AutoBackup_000.TabIndex = 1
        Me.opt_AutoBackup_000.TabStop = True
        Me.opt_AutoBackup_000.Text = "する"
        Me.opt_AutoBackup_000.UseVisualStyleBackColor = False
        '
        'opt_AutoBackup_001
        '
        Me.opt_AutoBackup_001.BackColor = System.Drawing.Color.White
        Me.opt_AutoBackup_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_AutoBackup_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_AutoBackup_001.Location = New System.Drawing.Point(77, 0)
        Me.opt_AutoBackup_001.Name = "opt_AutoBackup_001"
        Me.opt_AutoBackup_001.Size = New System.Drawing.Size(60, 18)
        Me.opt_AutoBackup_001.TabIndex = 2
        Me.opt_AutoBackup_001.TabStop = True
        Me.opt_AutoBackup_001.Text = "しない"
        Me.opt_AutoBackup_001.UseVisualStyleBackColor = False
        '
        'imtxt_Folder_001
        '
        Me.imtxt_Folder_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_001.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_001.Location = New System.Drawing.Point(268, 7)
        Me.imtxt_Folder_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_001.Name = "imtxt_Folder_001"
        Me.imtxt_Folder_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_001.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_001.TabIndex = 0
        '
        'imtxt_Folder_002
        '
        Me.imtxt_Folder_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_002.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_002.Location = New System.Drawing.Point(268, 56)
        Me.imtxt_Folder_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_002.Name = "imtxt_Folder_002"
        Me.imtxt_Folder_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_002.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_002.TabIndex = 3
        '
        'imtxt_Folder_003
        '
        Me.imtxt_Folder_003.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_003.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_003.Location = New System.Drawing.Point(268, 83)
        Me.imtxt_Folder_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_003.Name = "imtxt_Folder_003"
        Me.imtxt_Folder_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_003.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_003.TabIndex = 4
        '
        'imtxt_Folder_004
        '
        Me.imtxt_Folder_004.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_004.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_004.Location = New System.Drawing.Point(268, 109)
        Me.imtxt_Folder_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_004.Name = "imtxt_Folder_004"
        Me.imtxt_Folder_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_004.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_004.TabIndex = 5
        '
        'imtxt_Folder_006
        '
        Me.imtxt_Folder_006.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_006.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_006.Location = New System.Drawing.Point(268, 208)
        Me.imtxt_Folder_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_006.Name = "imtxt_Folder_006"
        Me.imtxt_Folder_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_006.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_006.TabIndex = 7
        '
        'imtxt_Folder_007
        '
        Me.imtxt_Folder_007.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_007.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_007.Location = New System.Drawing.Point(268, 232)
        Me.imtxt_Folder_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_007.Name = "imtxt_Folder_007"
        Me.imtxt_Folder_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_007.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_007.TabIndex = 8
        '
        'imtxt_Folder_008
        '
        Me.imtxt_Folder_008.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_008.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_008.Location = New System.Drawing.Point(268, 256)
        Me.imtxt_Folder_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_008.Name = "imtxt_Folder_008"
        Me.imtxt_Folder_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_008.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_008.TabIndex = 9
        '
        'imtxt_Folder_009
        '
        Me.imtxt_Folder_009.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_009.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_009.Location = New System.Drawing.Point(268, 280)
        Me.imtxt_Folder_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_009.Name = "imtxt_Folder_009"
        Me.imtxt_Folder_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_009.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_009.TabIndex = 10
        '
        'imtxt_Folder_012
        '
        Me.imtxt_Folder_012.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_012.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_012.Location = New System.Drawing.Point(268, 303)
        Me.imtxt_Folder_012.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_012.Name = "imtxt_Folder_012"
        Me.imtxt_Folder_012.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_012.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_012.TabIndex = 13
        '
        'imtxt_Folder_005
        '
        Me.imtxt_Folder_005.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_005.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_005.Location = New System.Drawing.Point(268, 184)
        Me.imtxt_Folder_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_005.Name = "imtxt_Folder_005"
        Me.imtxt_Folder_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_005.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_005.TabIndex = 6
        '
        'btn_CfFolder_001
        '
        Me.btn_CfFolder_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_001.Location = New System.Drawing.Point(588, 6)
        Me.btn_CfFolder_001.Name = "btn_CfFolder_001"
        Me.btn_CfFolder_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_001.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_001.TabIndex = 30
        Me.btn_CfFolder_001.TabStop = False
        Me.btn_CfFolder_001.Text = "SSCommand1"
        Me.btn_CfFolder_001.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_002
        '
        Me.btn_CfFolder_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_002.Location = New System.Drawing.Point(588, 55)
        Me.btn_CfFolder_002.Name = "btn_CfFolder_002"
        Me.btn_CfFolder_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_002.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_002.TabIndex = 34
        Me.btn_CfFolder_002.TabStop = False
        Me.btn_CfFolder_002.Text = "SSCommand1"
        Me.btn_CfFolder_002.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_003
        '
        Me.btn_CfFolder_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_003.Location = New System.Drawing.Point(588, 82)
        Me.btn_CfFolder_003.Name = "btn_CfFolder_003"
        Me.btn_CfFolder_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_003.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_003.TabIndex = 37
        Me.btn_CfFolder_003.TabStop = False
        Me.btn_CfFolder_003.Text = "SSCommand1"
        Me.btn_CfFolder_003.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_004
        '
        Me.btn_CfFolder_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_004.Location = New System.Drawing.Point(588, 108)
        Me.btn_CfFolder_004.Name = "btn_CfFolder_004"
        Me.btn_CfFolder_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_004.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_004.TabIndex = 39
        Me.btn_CfFolder_004.TabStop = False
        Me.btn_CfFolder_004.Text = "SSCommand1"
        Me.btn_CfFolder_004.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_005
        '
        Me.btn_CfFolder_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_005.Location = New System.Drawing.Point(588, 184)
        Me.btn_CfFolder_005.Name = "btn_CfFolder_005"
        Me.btn_CfFolder_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_005.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_005.TabIndex = 42
        Me.btn_CfFolder_005.TabStop = False
        Me.btn_CfFolder_005.Text = "SSCommand1"
        Me.btn_CfFolder_005.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_006
        '
        Me.btn_CfFolder_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_006.Location = New System.Drawing.Point(588, 208)
        Me.btn_CfFolder_006.Name = "btn_CfFolder_006"
        Me.btn_CfFolder_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_006.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_006.TabIndex = 44
        Me.btn_CfFolder_006.TabStop = False
        Me.btn_CfFolder_006.Text = "SSCommand1"
        Me.btn_CfFolder_006.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_007
        '
        Me.btn_CfFolder_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_007.Location = New System.Drawing.Point(588, 232)
        Me.btn_CfFolder_007.Name = "btn_CfFolder_007"
        Me.btn_CfFolder_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_007.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_007.TabIndex = 46
        Me.btn_CfFolder_007.TabStop = False
        Me.btn_CfFolder_007.Text = "SSCommand1"
        Me.btn_CfFolder_007.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_008
        '
        Me.btn_CfFolder_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_008.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_008.Location = New System.Drawing.Point(588, 256)
        Me.btn_CfFolder_008.Name = "btn_CfFolder_008"
        Me.btn_CfFolder_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_008.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_008.TabIndex = 48
        Me.btn_CfFolder_008.TabStop = False
        Me.btn_CfFolder_008.Text = "SSCommand1"
        Me.btn_CfFolder_008.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_009
        '
        Me.btn_CfFolder_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_009.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_009.Location = New System.Drawing.Point(588, 280)
        Me.btn_CfFolder_009.Name = "btn_CfFolder_009"
        Me.btn_CfFolder_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_009.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_009.TabIndex = 50
        Me.btn_CfFolder_009.TabStop = False
        Me.btn_CfFolder_009.Text = "SSCommand1"
        Me.btn_CfFolder_009.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_012
        '
        Me.btn_CfFolder_012.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_012.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_012.Location = New System.Drawing.Point(588, 303)
        Me.btn_CfFolder_012.Name = "btn_CfFolder_012"
        Me.btn_CfFolder_012.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_012.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_012.TabIndex = 56
        Me.btn_CfFolder_012.TabStop = False
        Me.btn_CfFolder_012.Text = "SSCommand1"
        Me.btn_CfFolder_012.UseVisualStyleBackColor = False
        '
        'imtxt_Folder_013
        '
        Me.imtxt_Folder_013.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_013.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_013.Location = New System.Drawing.Point(268, 327)
        Me.imtxt_Folder_013.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_013.Name = "imtxt_Folder_013"
        Me.imtxt_Folder_013.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_013.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_013.TabIndex = 14
        '
        'imtxt_Folder_014
        '
        Me.imtxt_Folder_014.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_014.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_014.Location = New System.Drawing.Point(268, 351)
        Me.imtxt_Folder_014.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_014.Name = "imtxt_Folder_014"
        Me.imtxt_Folder_014.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_014.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_014.TabIndex = 15
        '
        'btn_CfFolder_013
        '
        Me.btn_CfFolder_013.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_013.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_013.Location = New System.Drawing.Point(588, 327)
        Me.btn_CfFolder_013.Name = "btn_CfFolder_013"
        Me.btn_CfFolder_013.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_013.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_013.TabIndex = 58
        Me.btn_CfFolder_013.TabStop = False
        Me.btn_CfFolder_013.Text = "SSCommand1"
        Me.btn_CfFolder_013.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_014
        '
        Me.btn_CfFolder_014.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_014.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_014.Location = New System.Drawing.Point(588, 351)
        Me.btn_CfFolder_014.Name = "btn_CfFolder_014"
        Me.btn_CfFolder_014.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_014.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_014.TabIndex = 60
        Me.btn_CfFolder_014.TabStop = False
        Me.btn_CfFolder_014.Text = "SSCommand1"
        Me.btn_CfFolder_014.UseVisualStyleBackColor = False
        '
        'imtxt_Folder_015
        '
        Me.imtxt_Folder_015.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_Folder_015.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.imtxt_Folder_015.Location = New System.Drawing.Point(268, 140)
        Me.imtxt_Folder_015.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_Folder_015.Name = "imtxt_Folder_015"
        Me.imtxt_Folder_015.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_Folder_015.Size = New System.Drawing.Size(313, 18)
        Me.imtxt_Folder_015.TabIndex = 65
        '
        'btn_CfFolder_015
        '
        Me.btn_CfFolder_015.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_015.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_015.Location = New System.Drawing.Point(588, 135)
        Me.btn_CfFolder_015.Name = "btn_CfFolder_015"
        Me.btn_CfFolder_015.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_015.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_015.TabIndex = 66
        Me.btn_CfFolder_015.TabStop = False
        Me.btn_CfFolder_015.Text = "SSCommand1"
        Me.btn_CfFolder_015.UseVisualStyleBackColor = False
        '
        'lbl_Folder_015
        '
        Me.lbl_Folder_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_015.Location = New System.Drawing.Point(60, 140)
        Me.lbl_Folder_015.Name = "lbl_Folder_015"
        Me.lbl_Folder_015.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Folder_015.TabIndex = 64
        Me.lbl_Folder_015.Text = "APE連携ファイル出力フォルダ"
        '
        'lbl_Folder_013
        '
        Me.lbl_Folder_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_013.Location = New System.Drawing.Point(88, 331)
        Me.lbl_Folder_013.Name = "lbl_Folder_013"
        Me.lbl_Folder_013.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_013.TabIndex = 59
        Me.lbl_Folder_013.Text = "部品用品クイック売上表"
        '
        'lbl_Folder_014
        '
        Me.lbl_Folder_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_014.Location = New System.Drawing.Point(88, 355)
        Me.lbl_Folder_014.Name = "lbl_Folder_014"
        Me.lbl_Folder_014.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_014.TabIndex = 61
        Me.lbl_Folder_014.Text = "ご請求書"
        '
        'lbl_Folder_005
        '
        Me.lbl_Folder_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_005.Location = New System.Drawing.Point(88, 188)
        Me.lbl_Folder_005.Name = "lbl_Folder_005"
        Me.lbl_Folder_005.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_005.TabIndex = 43
        Me.lbl_Folder_005.Text = "ＤＭラベル"
        '
        'lbl_Folder_004
        '
        Me.lbl_Folder_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_004.Location = New System.Drawing.Point(60, 113)
        Me.lbl_Folder_004.Name = "lbl_Folder_004"
        Me.lbl_Folder_004.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Folder_004.TabIndex = 40
        Me.lbl_Folder_004.Text = "ＨＯＰＳデータ取込フォルダ"
        '
        'lbl_AutoBackup
        '
        Me.lbl_AutoBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_AutoBackup.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_AutoBackup.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_AutoBackup.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_AutoBackup.Location = New System.Drawing.Point(60, 36)
        Me.lbl_AutoBackup.Name = "lbl_AutoBackup"
        Me.lbl_AutoBackup.Size = New System.Drawing.Size(201, 12)
        Me.lbl_AutoBackup.TabIndex = 33
        Me.lbl_AutoBackup.Text = "自動バックアップ"
        '
        'lbl_Folder_012
        '
        Me.lbl_Folder_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_012.Location = New System.Drawing.Point(88, 307)
        Me.lbl_Folder_012.Name = "lbl_Folder_012"
        Me.lbl_Folder_012.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_012.TabIndex = 57
        Me.lbl_Folder_012.Text = "登録書類"
        '
        'lbl_Folder_009
        '
        Me.lbl_Folder_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_009.Location = New System.Drawing.Point(88, 284)
        Me.lbl_Folder_009.Name = "lbl_Folder_009"
        Me.lbl_Folder_009.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_009.TabIndex = 51
        Me.lbl_Folder_009.Text = "修理見積書"
        '
        'lbl_Folder_008
        '
        Me.lbl_Folder_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_008.Location = New System.Drawing.Point(88, 260)
        Me.lbl_Folder_008.Name = "lbl_Folder_008"
        Me.lbl_Folder_008.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_008.TabIndex = 49
        Me.lbl_Folder_008.Text = "ご商談メモ"
        '
        'lbl_Folder_007
        '
        Me.lbl_Folder_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_007.Location = New System.Drawing.Point(88, 236)
        Me.lbl_Folder_007.Name = "lbl_Folder_007"
        Me.lbl_Folder_007.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_007.TabIndex = 47
        Me.lbl_Folder_007.Text = "車両情報一覧"
        '
        'lbl_Folder_006
        '
        Me.lbl_Folder_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_006.Location = New System.Drawing.Point(88, 212)
        Me.lbl_Folder_006.Name = "lbl_Folder_006"
        Me.lbl_Folder_006.Size = New System.Drawing.Size(173, 12)
        Me.lbl_Folder_006.TabIndex = 45
        Me.lbl_Folder_006.Text = "お客様情報一覧"
        '
        'lbl_Folder_003
        '
        Me.lbl_Folder_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Folder_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_003.Location = New System.Drawing.Point(60, 87)
        Me.lbl_Folder_003.Name = "lbl_Folder_003"
        Me.lbl_Folder_003.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Folder_003.TabIndex = 38
        Me.lbl_Folder_003.Text = "データベースバックアップフォルダ２"
        '
        'lbl_Folder_001
        '
        Me.lbl_Folder_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_001.Location = New System.Drawing.Point(60, 12)
        Me.lbl_Folder_001.Name = "lbl_Folder_001"
        Me.lbl_Folder_001.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Folder_001.TabIndex = 31
        Me.lbl_Folder_001.Text = "データベースのフォルダ"
        '
        'lbl_tyouhyou
        '
        Me.lbl_tyouhyou.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_tyouhyou.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_tyouhyou.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_tyouhyou.Location = New System.Drawing.Point(60, 164)
        Me.lbl_tyouhyou.Name = "lbl_tyouhyou"
        Me.lbl_tyouhyou.Size = New System.Drawing.Size(201, 12)
        Me.lbl_tyouhyou.TabIndex = 41
        Me.lbl_tyouhyou.Text = "帳票フォーマットのフォルダ"
        '
        'lbl_Folder_002
        '
        Me.lbl_Folder_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Folder_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Folder_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Folder_002.Location = New System.Drawing.Point(60, 60)
        Me.lbl_Folder_002.Name = "lbl_Folder_002"
        Me.lbl_Folder_002.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Folder_002.TabIndex = 35
        Me.lbl_Folder_002.Text = "データベースバックアップフォルダ１"
        '
        'lbl_FileName
        '
        Me.lbl_FileName.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_FileName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FileName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_FileName.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FileName.Location = New System.Drawing.Point(128, 68)
        Me.lbl_FileName.Name = "lbl_FileName"
        Me.lbl_FileName.Size = New System.Drawing.Size(93, 21)
        Me.lbl_FileName.TabIndex = 36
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
        Me.btn_BackMenu.TabIndex = 63
        Me.btn_BackMenu.TabStop = False
        Me.btn_BackMenu.Text = "SSCommand5"
        Me.btn_BackMenu.UseVisualStyleBackColor = False
        '
        'btn_Regist
        '
        Me.btn_Regist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Regist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Regist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_Regist.Location = New System.Drawing.Point(362, 528)
        Me.btn_Regist.Name = "btn_Regist"
        Me.btn_Regist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.Size = New System.Drawing.Size(76, 38)
        Me.btn_Regist.TabIndex = 62
        Me.btn_Regist.TabStop = False
        Me.btn_Regist.Text = "SSCommand4"
        Me.btn_Regist.UseVisualStyleBackColor = False
        '
        'lbl_ScreenId
        '
        Me.lbl_ScreenId.AutoSize = True
        Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId.Name = "lbl_ScreenId"
        Me.lbl_ScreenId.Size = New System.Drawing.Size(51, 13)
        Me.lbl_ScreenId.TabIndex = 27
        Me.lbl_ScreenId.Text = "ID：KN05"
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
        Me.lbl_ProcName.Size = New System.Drawing.Size(94, 16)
        Me.lbl_ProcName.TabIndex = 26
        Me.lbl_ProcName.Text = "【環境設定】"
        '
        'img_ProcExp_000
        '
        Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
        Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 80)
        Me.img_ProcExp_000.Name = "img_ProcExp_000"
        Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_000.TabIndex = 64
        Me.img_ProcExp_000.TabStop = False
        '
        'lbl_ProcExp_000
        '
        Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 80)
        Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(384, 12)
        Me.lbl_ProcExp_000.TabIndex = 28
        Me.lbl_ProcExp_000.Text = "環境項目を設定してください。"
        '
        'frmKN05
        '
        Me.AcceptButton = Me.btn_Regist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.fra_Folder)
        Me.Controls.Add(Me.btn_BackMenu)
        Me.Controls.Add(Me.btn_Regist)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Controls.Add(Me.img_ProcExp_000)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKN05"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 環境設定"
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.img_Logo.ResumeLayout(False)
        Me.fra_Folder.ResumeLayout(False)
        Me.fra_AutoBackup.ResumeLayout(False)
        CType(Me.imtxt_Folder_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_012, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_013, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_014, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_Folder_015, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
