<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmMain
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
		Me.Picture1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6PictureBox)(Picture1_005, Picture1_015, Picture1_014, Picture1_013, Picture1_012, Picture1_011, Picture1_010, Picture1_009, Picture1_008, Picture1_007, Picture1_006, Picture1_004, Picture1_003, Picture1_002, Picture1_001)
		Me.btn_CfFolder = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_CfFolder_001, btn_CfFolder_002, btn_CfFolder_003, btn_CfFolder_004, btn_CfFolder_006, btn_CfFolder_007, btn_CfFolder_008, btn_CfFolder_009, btn_CfFolder_010, btn_CfFolder_011, btn_CfFolder_012, btn_CfFolder_013, btn_CfFolder_014, btn_CfFolder_015, btn_CfFolder_005)
		Me.opt_AutoBackup = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(opt_AutoBackup_001, opt_AutoBackup_000)
		Me.lbl_Folder = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Folder_005, lbl_Folder_015, lbl_Folder_014, lbl_Folder_013, lbl_Folder_012, lbl_Folder_011, lbl_Folder_010, lbl_Folder_009, lbl_Folder_008, lbl_Folder_007, lbl_Folder_006, lbl_Folder_004, lbl_Folder_003, lbl_Folder_002, lbl_Folder_001)
		Me.lbl_FolderName = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_FolderName_005, lbl_FolderName_002, lbl_FolderName_001, lbl_FolderName_003, lbl_FolderName_007, lbl_FolderName_008, lbl_FolderName_009, lbl_FolderName_010, lbl_FolderName_011, lbl_FolderName_012, lbl_FolderName_013, lbl_FolderName_004, lbl_FolderName_006, lbl_FolderName_015, lbl_FolderName_014)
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

	Public Picture1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6PictureBox)
	Public btn_CfFolder As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public opt_AutoBackup As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
	Public lbl_Folder As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_FolderName As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents fra_Folder As CodeArchitects.VB6Library.VB6Frame
	Public WithEvents Picture1_005 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btn_CfFolder_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_008 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_009 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_010 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_011 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_012 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_013 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_014 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_CfFolder_015 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Picture1_015 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_014 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_013 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_012 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_011 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_010 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_009 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_008 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_007 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_006 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_004 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_003 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_002 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Picture1_001 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents fra_AutoBackup As CodeArchitects.VB6Library.VB6FrameNoBorder
	Public WithEvents opt_AutoBackup_001 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents opt_AutoBackup_000 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents btn_CfFolder_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents lbl_Folder_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_015 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Folder_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Ver As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_VerTxt As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_tyouhyou As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_AutoBackup As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_015 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_FolderName_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents btn_ChkFolder As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_ClrReg As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_Close As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnRegRegistory As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_RestoreReg As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnFileOut As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_BackupReg As CodeArchitects.VB6Library.VB6SSCommand

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.fra_Folder = New CodeArchitects.VB6Library.VB6Frame
        Me.Picture1_005 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_CfFolder_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_008 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_009 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_010 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_011 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_012 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_013 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_014 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_CfFolder_015 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Picture1_015 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_014 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_013 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_012 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_011 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_010 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_009 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_008 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_007 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_006 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_004 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_003 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_002 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.Picture1_001 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.fra_AutoBackup = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.opt_AutoBackup_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.opt_AutoBackup_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.btn_CfFolder_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lbl_Folder_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_014 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_012 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Folder_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Ver = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_VerTxt = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_tyouhyou = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_012 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_AutoBackup = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_FolderName_014 = New CodeArchitects.VB6Library.VB6Label
        Me.btn_ChkFolder = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_ClrReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_Close = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRegRegistory = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_RestoreReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnFileOut = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_BackupReg = New CodeArchitects.VB6Library.VB6SSCommand
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_DBVerTxt = New CodeArchitects.VB6Library.VB6Label
        Me.fra_Folder.SuspendLayout()
        CType(Me.Picture1_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_015, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_014, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_013, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_012, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_010, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.fra_AutoBackup.SuspendLayout()
        Me.SuspendLayout()
        '
        'fra_Folder
        '
        Me.fra_Folder.BackColor = System.Drawing.Color.White
        Me.fra_Folder.Controls.Add(Me.VB6Label1)
        Me.fra_Folder.Controls.Add(Me.lbl_DBVerTxt)
        Me.fra_Folder.Controls.Add(Me.Picture1_005)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_001)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_002)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_003)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_004)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_006)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_007)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_008)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_009)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_010)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_011)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_012)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_013)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_014)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_015)
        Me.fra_Folder.Controls.Add(Me.Picture1_015)
        Me.fra_Folder.Controls.Add(Me.Picture1_014)
        Me.fra_Folder.Controls.Add(Me.Picture1_013)
        Me.fra_Folder.Controls.Add(Me.Picture1_012)
        Me.fra_Folder.Controls.Add(Me.Picture1_011)
        Me.fra_Folder.Controls.Add(Me.Picture1_010)
        Me.fra_Folder.Controls.Add(Me.Picture1_009)
        Me.fra_Folder.Controls.Add(Me.Picture1_008)
        Me.fra_Folder.Controls.Add(Me.Picture1_007)
        Me.fra_Folder.Controls.Add(Me.Picture1_006)
        Me.fra_Folder.Controls.Add(Me.Picture1_004)
        Me.fra_Folder.Controls.Add(Me.Picture1_003)
        Me.fra_Folder.Controls.Add(Me.Picture1_002)
        Me.fra_Folder.Controls.Add(Me.Picture1_001)
        Me.fra_Folder.Controls.Add(Me.fra_AutoBackup)
        Me.fra_Folder.Controls.Add(Me.btn_CfFolder_005)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_005)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_005)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_015)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_014)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_013)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_012)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_011)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_010)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_009)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_008)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_007)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_006)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_004)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_003)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_002)
        Me.fra_Folder.Controls.Add(Me.lbl_Folder_001)
        Me.fra_Folder.Controls.Add(Me.lbl_Ver)
        Me.fra_Folder.Controls.Add(Me.lbl_VerTxt)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_002)
        Me.fra_Folder.Controls.Add(Me.lbl_tyouhyou)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_001)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_003)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_007)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_008)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_009)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_010)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_011)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_012)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_013)
        Me.fra_Folder.Controls.Add(Me.lbl_AutoBackup)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_004)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_006)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_015)
        Me.fra_Folder.Controls.Add(Me.lbl_FolderName_014)
        Me.fra_Folder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fra_Folder.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fra_Folder.Location = New System.Drawing.Point(16, 48)
        Me.fra_Folder.Name = "fra_Folder"
        Me.fra_Folder.Size = New System.Drawing.Size(737, 455)
        Me.fra_Folder.TabIndex = 0
        Me.fra_Folder.TabStop = False
        '
        'Picture1_005
        '
        Me.Picture1_005.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_005.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_005.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_005.Location = New System.Drawing.Point(600, 160)
        Me.Picture1_005.Name = "Picture1_005"
        Me.Picture1_005.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_005.TabIndex = 72
        '
        'btn_CfFolder_001
        '
        Me.btn_CfFolder_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_001.Location = New System.Drawing.Point(652, 39)
        Me.btn_CfFolder_001.Name = "btn_CfFolder_001"
        Me.btn_CfFolder_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_001.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_001.TabIndex = 4
        Me.btn_CfFolder_001.TabStop = False
        Me.btn_CfFolder_001.Text = "変更"
        Me.btn_CfFolder_001.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_002
        '
        Me.btn_CfFolder_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_002.Location = New System.Drawing.Point(652, 87)
        Me.btn_CfFolder_002.Name = "btn_CfFolder_002"
        Me.btn_CfFolder_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_002.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_002.TabIndex = 5
        Me.btn_CfFolder_002.TabStop = False
        Me.btn_CfFolder_002.Text = "変更"
        Me.btn_CfFolder_002.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_003
        '
        Me.btn_CfFolder_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_003.Location = New System.Drawing.Point(652, 111)
        Me.btn_CfFolder_003.Name = "btn_CfFolder_003"
        Me.btn_CfFolder_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_003.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_003.TabIndex = 6
        Me.btn_CfFolder_003.TabStop = False
        Me.btn_CfFolder_003.Text = "変更"
        Me.btn_CfFolder_003.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_004
        '
        Me.btn_CfFolder_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_004.Location = New System.Drawing.Point(652, 135)
        Me.btn_CfFolder_004.Name = "btn_CfFolder_004"
        Me.btn_CfFolder_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_004.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_004.TabIndex = 7
        Me.btn_CfFolder_004.TabStop = False
        Me.btn_CfFolder_004.Text = "変更"
        Me.btn_CfFolder_004.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_006
        '
        Me.btn_CfFolder_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_006.Location = New System.Drawing.Point(652, 207)
        Me.btn_CfFolder_006.Name = "btn_CfFolder_006"
        Me.btn_CfFolder_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_006.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_006.TabIndex = 8
        Me.btn_CfFolder_006.TabStop = False
        Me.btn_CfFolder_006.Text = "変更"
        Me.btn_CfFolder_006.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_007
        '
        Me.btn_CfFolder_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_007.Location = New System.Drawing.Point(652, 231)
        Me.btn_CfFolder_007.Name = "btn_CfFolder_007"
        Me.btn_CfFolder_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_007.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_007.TabIndex = 9
        Me.btn_CfFolder_007.TabStop = False
        Me.btn_CfFolder_007.Text = "変更"
        Me.btn_CfFolder_007.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_008
        '
        Me.btn_CfFolder_008.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_008.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_008.Location = New System.Drawing.Point(652, 255)
        Me.btn_CfFolder_008.Name = "btn_CfFolder_008"
        Me.btn_CfFolder_008.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_008.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_008.TabIndex = 10
        Me.btn_CfFolder_008.TabStop = False
        Me.btn_CfFolder_008.Text = "変更"
        Me.btn_CfFolder_008.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_009
        '
        Me.btn_CfFolder_009.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_009.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_009.Location = New System.Drawing.Point(652, 279)
        Me.btn_CfFolder_009.Name = "btn_CfFolder_009"
        Me.btn_CfFolder_009.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_009.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_009.TabIndex = 11
        Me.btn_CfFolder_009.TabStop = False
        Me.btn_CfFolder_009.Text = "変更"
        Me.btn_CfFolder_009.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_010
        '
        Me.btn_CfFolder_010.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_010.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_010.Location = New System.Drawing.Point(652, 303)
        Me.btn_CfFolder_010.Name = "btn_CfFolder_010"
        Me.btn_CfFolder_010.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_010.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_010.TabIndex = 12
        Me.btn_CfFolder_010.TabStop = False
        Me.btn_CfFolder_010.Text = "変更"
        Me.btn_CfFolder_010.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_011
        '
        Me.btn_CfFolder_011.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_011.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_011.Location = New System.Drawing.Point(652, 327)
        Me.btn_CfFolder_011.Name = "btn_CfFolder_011"
        Me.btn_CfFolder_011.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_011.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_011.TabIndex = 13
        Me.btn_CfFolder_011.TabStop = False
        Me.btn_CfFolder_011.Text = "変更"
        Me.btn_CfFolder_011.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_012
        '
        Me.btn_CfFolder_012.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_012.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_012.Location = New System.Drawing.Point(652, 351)
        Me.btn_CfFolder_012.Name = "btn_CfFolder_012"
        Me.btn_CfFolder_012.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_012.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_012.TabIndex = 14
        Me.btn_CfFolder_012.TabStop = False
        Me.btn_CfFolder_012.Text = "変更"
        Me.btn_CfFolder_012.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_013
        '
        Me.btn_CfFolder_013.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_013.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_013.Location = New System.Drawing.Point(652, 375)
        Me.btn_CfFolder_013.Name = "btn_CfFolder_013"
        Me.btn_CfFolder_013.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_013.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_013.TabIndex = 15
        Me.btn_CfFolder_013.TabStop = False
        Me.btn_CfFolder_013.Text = "変更"
        Me.btn_CfFolder_013.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_014
        '
        Me.btn_CfFolder_014.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_014.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_014.Location = New System.Drawing.Point(652, 399)
        Me.btn_CfFolder_014.Name = "btn_CfFolder_014"
        Me.btn_CfFolder_014.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_014.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_014.TabIndex = 16
        Me.btn_CfFolder_014.TabStop = False
        Me.btn_CfFolder_014.Text = "変更"
        Me.btn_CfFolder_014.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_015
        '
        Me.btn_CfFolder_015.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_015.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_015.Location = New System.Drawing.Point(652, 423)
        Me.btn_CfFolder_015.Name = "btn_CfFolder_015"
        Me.btn_CfFolder_015.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_015.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_015.TabIndex = 17
        Me.btn_CfFolder_015.TabStop = False
        Me.btn_CfFolder_015.Text = "変更"
        Me.btn_CfFolder_015.UseVisualStyleBackColor = False
        '
        'Picture1_015
        '
        Me.Picture1_015.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_015.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_015.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_015.Location = New System.Drawing.Point(600, 424)
        Me.Picture1_015.Name = "Picture1_015"
        Me.Picture1_015.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_015.TabIndex = 47
        '
        'Picture1_014
        '
        Me.Picture1_014.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_014.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_014.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_014.Location = New System.Drawing.Point(600, 400)
        Me.Picture1_014.Name = "Picture1_014"
        Me.Picture1_014.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_014.TabIndex = 46
        '
        'Picture1_013
        '
        Me.Picture1_013.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_013.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_013.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_013.Location = New System.Drawing.Point(600, 376)
        Me.Picture1_013.Name = "Picture1_013"
        Me.Picture1_013.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_013.TabIndex = 45
        '
        'Picture1_012
        '
        Me.Picture1_012.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_012.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_012.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_012.Location = New System.Drawing.Point(600, 352)
        Me.Picture1_012.Name = "Picture1_012"
        Me.Picture1_012.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_012.TabIndex = 44
        '
        'Picture1_011
        '
        Me.Picture1_011.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_011.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_011.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_011.Location = New System.Drawing.Point(600, 328)
        Me.Picture1_011.Name = "Picture1_011"
        Me.Picture1_011.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_011.TabIndex = 43
        '
        'Picture1_010
        '
        Me.Picture1_010.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_010.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_010.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_010.Location = New System.Drawing.Point(600, 304)
        Me.Picture1_010.Name = "Picture1_010"
        Me.Picture1_010.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_010.TabIndex = 42
        '
        'Picture1_009
        '
        Me.Picture1_009.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_009.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_009.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_009.Location = New System.Drawing.Point(600, 280)
        Me.Picture1_009.Name = "Picture1_009"
        Me.Picture1_009.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_009.TabIndex = 41
        '
        'Picture1_008
        '
        Me.Picture1_008.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_008.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_008.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_008.Location = New System.Drawing.Point(600, 256)
        Me.Picture1_008.Name = "Picture1_008"
        Me.Picture1_008.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_008.TabIndex = 40
        '
        'Picture1_007
        '
        Me.Picture1_007.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_007.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_007.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_007.Location = New System.Drawing.Point(600, 232)
        Me.Picture1_007.Name = "Picture1_007"
        Me.Picture1_007.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_007.TabIndex = 39
        '
        'Picture1_006
        '
        Me.Picture1_006.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_006.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_006.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_006.Location = New System.Drawing.Point(600, 208)
        Me.Picture1_006.Name = "Picture1_006"
        Me.Picture1_006.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_006.TabIndex = 38
        '
        'Picture1_004
        '
        Me.Picture1_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_004.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_004.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_004.Location = New System.Drawing.Point(600, 136)
        Me.Picture1_004.Name = "Picture1_004"
        Me.Picture1_004.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_004.TabIndex = 37
        '
        'Picture1_003
        '
        Me.Picture1_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_003.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_003.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_003.Location = New System.Drawing.Point(600, 112)
        Me.Picture1_003.Name = "Picture1_003"
        Me.Picture1_003.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_003.TabIndex = 36
        '
        'Picture1_002
        '
        Me.Picture1_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_002.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_002.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_002.Location = New System.Drawing.Point(600, 88)
        Me.Picture1_002.Name = "Picture1_002"
        Me.Picture1_002.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_002.TabIndex = 35
        '
        'Picture1_001
        '
        Me.Picture1_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Picture1_001.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.Picture1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1_001.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1_001.Location = New System.Drawing.Point(600, 40)
        Me.Picture1_001.Name = "Picture1_001"
        Me.Picture1_001.Size = New System.Drawing.Size(51, 17)
        Me.Picture1_001.TabIndex = 34
        '
        'fra_AutoBackup
        '
        Me.fra_AutoBackup.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.fra_AutoBackup.BackColor = System.Drawing.Color.White
        Me.fra_AutoBackup.Controls.Add(Me.opt_AutoBackup_001)
        Me.fra_AutoBackup.Controls.Add(Me.opt_AutoBackup_000)
        Me.fra_AutoBackup.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fra_AutoBackup.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fra_AutoBackup.Location = New System.Drawing.Point(232, 64)
        Me.fra_AutoBackup.Name = "fra_AutoBackup"
        Me.fra_AutoBackup.Size = New System.Drawing.Size(176, 18)
        Me.fra_AutoBackup.TabIndex = 1
        Me.fra_AutoBackup.Text = "Frame1"
        '
        'opt_AutoBackup_001
        '
        Me.opt_AutoBackup_001.BackColor = System.Drawing.Color.White
        Me.opt_AutoBackup_001.Enabled = False
        Me.opt_AutoBackup_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_AutoBackup_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_AutoBackup_001.Location = New System.Drawing.Point(77, 0)
        Me.opt_AutoBackup_001.Name = "opt_AutoBackup_001"
        Me.opt_AutoBackup_001.Size = New System.Drawing.Size(60, 18)
        Me.opt_AutoBackup_001.TabIndex = 3
        Me.opt_AutoBackup_001.TabStop = True
        Me.opt_AutoBackup_001.Text = "しない"
        Me.opt_AutoBackup_001.UseVisualStyleBackColor = False
        '
        'opt_AutoBackup_000
        '
        Me.opt_AutoBackup_000.BackColor = System.Drawing.Color.White
        Me.opt_AutoBackup_000.Checked = True
        Me.opt_AutoBackup_000.Enabled = False
        Me.opt_AutoBackup_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_AutoBackup_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_AutoBackup_000.Location = New System.Drawing.Point(0, 0)
        Me.opt_AutoBackup_000.Name = "opt_AutoBackup_000"
        Me.opt_AutoBackup_000.Size = New System.Drawing.Size(50, 18)
        Me.opt_AutoBackup_000.TabIndex = 2
        Me.opt_AutoBackup_000.TabStop = True
        Me.opt_AutoBackup_000.Text = "する"
        Me.opt_AutoBackup_000.UseVisualStyleBackColor = False
        '
        'btn_CfFolder_005
        '
        Me.btn_CfFolder_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_CfFolder_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_CfFolder_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_CfFolder_005.Location = New System.Drawing.Point(652, 159)
        Me.btn_CfFolder_005.Name = "btn_CfFolder_005"
        Me.btn_CfFolder_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_CfFolder_005.Size = New System.Drawing.Size(60, 20)
        Me.btn_CfFolder_005.TabIndex = 74
        Me.btn_CfFolder_005.TabStop = False
        Me.btn_CfFolder_005.Text = "変更"
        Me.btn_CfFolder_005.UseVisualStyleBackColor = False
        '
        'lbl_Folder_005
        '
        Me.lbl_Folder_005.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_005.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_005.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_005.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_005.Location = New System.Drawing.Point(228, 160)
        Me.lbl_Folder_005.Name = "lbl_Folder_005"
        Me.lbl_Folder_005.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_005.TabIndex = 73
        Me.lbl_Folder_005.Text = "Label1"
        '
        'lbl_FolderName_005
        '
        Me.lbl_FolderName_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_005.Location = New System.Drawing.Point(20, 164)
        Me.lbl_FolderName_005.Name = "lbl_FolderName_005"
        Me.lbl_FolderName_005.Size = New System.Drawing.Size(201, 12)
        Me.lbl_FolderName_005.TabIndex = 71
        Me.lbl_FolderName_005.Text = "APE連携ファイル出力フォルダ"
        '
        'lbl_Folder_015
        '
        Me.lbl_Folder_015.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_015.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_015.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_015.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_015.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_015.Location = New System.Drawing.Point(228, 424)
        Me.lbl_Folder_015.Name = "lbl_Folder_015"
        Me.lbl_Folder_015.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_015.TabIndex = 67
        Me.lbl_Folder_015.Text = "Label1"
        '
        'lbl_Folder_014
        '
        Me.lbl_Folder_014.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_014.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_014.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_014.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_014.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_014.Location = New System.Drawing.Point(228, 400)
        Me.lbl_Folder_014.Name = "lbl_Folder_014"
        Me.lbl_Folder_014.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_014.TabIndex = 66
        Me.lbl_Folder_014.Text = "Label1"
        '
        'lbl_Folder_013
        '
        Me.lbl_Folder_013.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_013.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_013.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_013.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_013.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_013.Location = New System.Drawing.Point(228, 376)
        Me.lbl_Folder_013.Name = "lbl_Folder_013"
        Me.lbl_Folder_013.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_013.TabIndex = 65
        Me.lbl_Folder_013.Text = "Label1"
        '
        'lbl_Folder_012
        '
        Me.lbl_Folder_012.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_012.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_012.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_012.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_012.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_012.Location = New System.Drawing.Point(228, 352)
        Me.lbl_Folder_012.Name = "lbl_Folder_012"
        Me.lbl_Folder_012.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_012.TabIndex = 64
        Me.lbl_Folder_012.Text = "Label1"
        '
        'lbl_Folder_011
        '
        Me.lbl_Folder_011.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_011.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_011.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_011.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_011.Location = New System.Drawing.Point(228, 328)
        Me.lbl_Folder_011.Name = "lbl_Folder_011"
        Me.lbl_Folder_011.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_011.TabIndex = 63
        Me.lbl_Folder_011.Text = "Label1"
        '
        'lbl_Folder_010
        '
        Me.lbl_Folder_010.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_010.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_010.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_010.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_010.Location = New System.Drawing.Point(228, 304)
        Me.lbl_Folder_010.Name = "lbl_Folder_010"
        Me.lbl_Folder_010.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_010.TabIndex = 62
        Me.lbl_Folder_010.Text = "Label1"
        '
        'lbl_Folder_009
        '
        Me.lbl_Folder_009.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_009.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_009.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_009.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_009.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_009.Location = New System.Drawing.Point(228, 280)
        Me.lbl_Folder_009.Name = "lbl_Folder_009"
        Me.lbl_Folder_009.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_009.TabIndex = 61
        Me.lbl_Folder_009.Text = "Label1"
        '
        'lbl_Folder_008
        '
        Me.lbl_Folder_008.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_008.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_008.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_008.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_008.Location = New System.Drawing.Point(228, 256)
        Me.lbl_Folder_008.Name = "lbl_Folder_008"
        Me.lbl_Folder_008.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_008.TabIndex = 60
        Me.lbl_Folder_008.Text = "Label1"
        '
        'lbl_Folder_007
        '
        Me.lbl_Folder_007.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_007.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_007.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_007.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_007.Location = New System.Drawing.Point(228, 232)
        Me.lbl_Folder_007.Name = "lbl_Folder_007"
        Me.lbl_Folder_007.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_007.TabIndex = 59
        Me.lbl_Folder_007.Text = "Label1"
        '
        'lbl_Folder_006
        '
        Me.lbl_Folder_006.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_006.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_006.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_006.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_006.Location = New System.Drawing.Point(228, 208)
        Me.lbl_Folder_006.Name = "lbl_Folder_006"
        Me.lbl_Folder_006.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_006.TabIndex = 58
        Me.lbl_Folder_006.Text = "Label1"
        '
        'lbl_Folder_004
        '
        Me.lbl_Folder_004.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_004.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_004.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_004.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_004.Location = New System.Drawing.Point(228, 136)
        Me.lbl_Folder_004.Name = "lbl_Folder_004"
        Me.lbl_Folder_004.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_004.TabIndex = 57
        Me.lbl_Folder_004.Text = "Label1"
        '
        'lbl_Folder_003
        '
        Me.lbl_Folder_003.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_003.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_003.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_003.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_003.Location = New System.Drawing.Point(228, 112)
        Me.lbl_Folder_003.Name = "lbl_Folder_003"
        Me.lbl_Folder_003.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_003.TabIndex = 56
        Me.lbl_Folder_003.Text = "Label1"
        '
        'lbl_Folder_002
        '
        Me.lbl_Folder_002.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_002.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Folder_002.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_002.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_002.Location = New System.Drawing.Point(228, 88)
        Me.lbl_Folder_002.Name = "lbl_Folder_002"
        Me.lbl_Folder_002.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_002.TabIndex = 55
        Me.lbl_Folder_002.Text = "Label1"
        '
        'lbl_Folder_001
        '
        Me.lbl_Folder_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Folder_001.BackColor = System.Drawing.Color.White
        Me.lbl_Folder_001.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_Folder_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Folder_001.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Folder_001.Location = New System.Drawing.Point(228, 40)
        Me.lbl_Folder_001.Name = "lbl_Folder_001"
        Me.lbl_Folder_001.Size = New System.Drawing.Size(367, 17)
        Me.lbl_Folder_001.TabIndex = 54
        Me.lbl_Folder_001.Text = "Label1"
        '
        'lbl_Ver
        '
        Me.lbl_Ver.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_Ver.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_Ver.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Ver.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Ver.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_Ver.Location = New System.Drawing.Point(20, 20)
        Me.lbl_Ver.Name = "lbl_Ver"
        Me.lbl_Ver.Size = New System.Drawing.Size(201, 12)
        Me.lbl_Ver.TabIndex = 53
        Me.lbl_Ver.Text = "アプリケーションのバージョン"
        '
        'lbl_VerTxt
        '
        Me.lbl_VerTxt.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_VerTxt.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_VerTxt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_VerTxt.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_VerTxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_VerTxt.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_VerTxt.Location = New System.Drawing.Point(228, 16)
        Me.lbl_VerTxt.Name = "lbl_VerTxt"
        Me.lbl_VerTxt.Size = New System.Drawing.Size(65, 17)
        Me.lbl_VerTxt.TabIndex = 52
        Me.lbl_VerTxt.Text = "Label1"
        '
        'lbl_FolderName_002
        '
        Me.lbl_FolderName_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_002.Location = New System.Drawing.Point(20, 92)
        Me.lbl_FolderName_002.Name = "lbl_FolderName_002"
        Me.lbl_FolderName_002.Size = New System.Drawing.Size(201, 12)
        Me.lbl_FolderName_002.TabIndex = 33
        Me.lbl_FolderName_002.Text = "データベースバックアップフォルダ１"
        '
        'lbl_tyouhyou
        '
        Me.lbl_tyouhyou.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_tyouhyou.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_tyouhyou.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_tyouhyou.Location = New System.Drawing.Point(20, 188)
        Me.lbl_tyouhyou.Name = "lbl_tyouhyou"
        Me.lbl_tyouhyou.Size = New System.Drawing.Size(201, 12)
        Me.lbl_tyouhyou.TabIndex = 32
        Me.lbl_tyouhyou.Text = "帳票フォーマットのフォルダ"
        '
        'lbl_FolderName_001
        '
        Me.lbl_FolderName_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_001.Location = New System.Drawing.Point(20, 44)
        Me.lbl_FolderName_001.Name = "lbl_FolderName_001"
        Me.lbl_FolderName_001.Size = New System.Drawing.Size(201, 12)
        Me.lbl_FolderName_001.TabIndex = 31
        Me.lbl_FolderName_001.Text = "データベースのフォルダ"
        '
        'lbl_FolderName_003
        '
        Me.lbl_FolderName_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_003.Location = New System.Drawing.Point(20, 116)
        Me.lbl_FolderName_003.Name = "lbl_FolderName_003"
        Me.lbl_FolderName_003.Size = New System.Drawing.Size(201, 12)
        Me.lbl_FolderName_003.TabIndex = 30
        Me.lbl_FolderName_003.Text = "データベースバックアップフォルダ２"
        '
        'lbl_FolderName_007
        '
        Me.lbl_FolderName_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_007.Location = New System.Drawing.Point(48, 236)
        Me.lbl_FolderName_007.Name = "lbl_FolderName_007"
        Me.lbl_FolderName_007.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_007.TabIndex = 29
        Me.lbl_FolderName_007.Text = "お客様情報一覧"
        '
        'lbl_FolderName_008
        '
        Me.lbl_FolderName_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_008.Location = New System.Drawing.Point(48, 260)
        Me.lbl_FolderName_008.Name = "lbl_FolderName_008"
        Me.lbl_FolderName_008.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_008.TabIndex = 28
        Me.lbl_FolderName_008.Text = "車両情報一覧"
        '
        'lbl_FolderName_009
        '
        Me.lbl_FolderName_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_009.Location = New System.Drawing.Point(48, 284)
        Me.lbl_FolderName_009.Name = "lbl_FolderName_009"
        Me.lbl_FolderName_009.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_009.TabIndex = 27
        Me.lbl_FolderName_009.Text = "ご商談メモ"
        '
        'lbl_FolderName_010
        '
        Me.lbl_FolderName_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_010.Location = New System.Drawing.Point(48, 308)
        Me.lbl_FolderName_010.Name = "lbl_FolderName_010"
        Me.lbl_FolderName_010.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_010.TabIndex = 26
        Me.lbl_FolderName_010.Text = "修理見積書"
        '
        'lbl_FolderName_011
        '
        Me.lbl_FolderName_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_011.Location = New System.Drawing.Point(48, 332)
        Me.lbl_FolderName_011.Name = "lbl_FolderName_011"
        Me.lbl_FolderName_011.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_011.TabIndex = 25
        Me.lbl_FolderName_011.Text = "自賠責保険証"
        '
        'lbl_FolderName_012
        '
        Me.lbl_FolderName_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_012.Location = New System.Drawing.Point(48, 356)
        Me.lbl_FolderName_012.Name = "lbl_FolderName_012"
        Me.lbl_FolderName_012.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_012.TabIndex = 24
        Me.lbl_FolderName_012.Text = "自賠責集計表"
        '
        'lbl_FolderName_013
        '
        Me.lbl_FolderName_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_013.Location = New System.Drawing.Point(48, 380)
        Me.lbl_FolderName_013.Name = "lbl_FolderName_013"
        Me.lbl_FolderName_013.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_013.TabIndex = 23
        Me.lbl_FolderName_013.Text = "登録書類"
        '
        'lbl_AutoBackup
        '
        Me.lbl_AutoBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_AutoBackup.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_AutoBackup.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_AutoBackup.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_AutoBackup.Location = New System.Drawing.Point(20, 68)
        Me.lbl_AutoBackup.Name = "lbl_AutoBackup"
        Me.lbl_AutoBackup.Size = New System.Drawing.Size(201, 12)
        Me.lbl_AutoBackup.TabIndex = 22
        Me.lbl_AutoBackup.Text = "自動バックアップ"
        '
        'lbl_FolderName_004
        '
        Me.lbl_FolderName_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_004.Location = New System.Drawing.Point(20, 140)
        Me.lbl_FolderName_004.Name = "lbl_FolderName_004"
        Me.lbl_FolderName_004.Size = New System.Drawing.Size(201, 12)
        Me.lbl_FolderName_004.TabIndex = 21
        Me.lbl_FolderName_004.Text = "ＨＯＰＳデータ取込フォルダ"
        '
        'lbl_FolderName_006
        '
        Me.lbl_FolderName_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_006.Location = New System.Drawing.Point(48, 212)
        Me.lbl_FolderName_006.Name = "lbl_FolderName_006"
        Me.lbl_FolderName_006.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_006.TabIndex = 20
        Me.lbl_FolderName_006.Text = "ＤＭラベル"
        '
        'lbl_FolderName_015
        '
        Me.lbl_FolderName_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_015.Location = New System.Drawing.Point(48, 428)
        Me.lbl_FolderName_015.Name = "lbl_FolderName_015"
        Me.lbl_FolderName_015.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_015.TabIndex = 19
        Me.lbl_FolderName_015.Text = "ご請求書"
        '
        'lbl_FolderName_014
        '
        Me.lbl_FolderName_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_FolderName_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_FolderName_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_FolderName_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_FolderName_014.Location = New System.Drawing.Point(48, 404)
        Me.lbl_FolderName_014.Name = "lbl_FolderName_014"
        Me.lbl_FolderName_014.Size = New System.Drawing.Size(173, 12)
        Me.lbl_FolderName_014.TabIndex = 18
        Me.lbl_FolderName_014.Text = "部品用品クイック売上表"
        '
        'btn_ChkFolder
        '
        Me.btn_ChkFolder.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_ChkFolder.BackColor = System.Drawing.SystemColors.Control
        Me.btn_ChkFolder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ChkFolder.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_ChkFolder.Location = New System.Drawing.Point(16, 16)
        Me.btn_ChkFolder.Name = "btn_ChkFolder"
        Me.btn_ChkFolder.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_ChkFolder.Size = New System.Drawing.Size(84, 28)
        Me.btn_ChkFolder.TabIndex = 48
        Me.btn_ChkFolder.TabStop = False
        Me.btn_ChkFolder.Text = "診断開始"
        Me.btn_ChkFolder.UseVisualStyleBackColor = False
        '
        'btn_ClrReg
        '
        Me.btn_ClrReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_ClrReg.BackColor = System.Drawing.SystemColors.Control
        Me.btn_ClrReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ClrReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_ClrReg.Location = New System.Drawing.Point(16, 512)
        Me.btn_ClrReg.Name = "btn_ClrReg"
        Me.btn_ClrReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_ClrReg.Size = New System.Drawing.Size(76, 20)
        Me.btn_ClrReg.TabIndex = 49
        Me.btn_ClrReg.TabStop = False
        Me.btn_ClrReg.Text = "設定初期化"
        Me.btn_ClrReg.UseVisualStyleBackColor = False
        '
        'btn_Close
        '
        Me.btn_Close.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Close.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Close.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Close.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_Close.Location = New System.Drawing.Point(664, 512)
        Me.btn_Close.Name = "btn_Close"
        Me.btn_Close.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Close.Size = New System.Drawing.Size(84, 28)
        Me.btn_Close.TabIndex = 50
        Me.btn_Close.TabStop = False
        Me.btn_Close.Text = "閉じる"
        Me.btn_Close.UseVisualStyleBackColor = False
        '
        'btnRegRegistory
        '
        Me.btnRegRegistory.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRegRegistory.BackColor = System.Drawing.SystemColors.Control
        Me.btnRegRegistory.Enabled = False
        Me.btnRegRegistory.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegRegistory.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRegRegistory.Location = New System.Drawing.Point(568, 512)
        Me.btnRegRegistory.Name = "btnRegRegistory"
        Me.btnRegRegistory.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRegRegistory.Size = New System.Drawing.Size(84, 28)
        Me.btnRegRegistory.TabIndex = 51
        Me.btnRegRegistory.TabStop = False
        Me.btnRegRegistory.Text = "設定反映"
        Me.btnRegRegistory.UseVisualStyleBackColor = False
        '
        'btn_RestoreReg
        '
        Me.btn_RestoreReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_RestoreReg.BackColor = System.Drawing.SystemColors.Control
        Me.btn_RestoreReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_RestoreReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_RestoreReg.Location = New System.Drawing.Point(192, 512)
        Me.btn_RestoreReg.Name = "btn_RestoreReg"
        Me.btn_RestoreReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_RestoreReg.Size = New System.Drawing.Size(76, 20)
        Me.btn_RestoreReg.TabIndex = 68
        Me.btn_RestoreReg.TabStop = False
        Me.btn_RestoreReg.Text = "設定読込"
        Me.btn_RestoreReg.UseVisualStyleBackColor = False
        '
        'btnFileOut
        '
        Me.btnFileOut.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnFileOut.BackColor = System.Drawing.SystemColors.Control
        Me.btnFileOut.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFileOut.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnFileOut.Location = New System.Drawing.Point(472, 512)
        Me.btnFileOut.Name = "btnFileOut"
        Me.btnFileOut.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnFileOut.Size = New System.Drawing.Size(84, 28)
        Me.btnFileOut.TabIndex = 69
        Me.btnFileOut.TabStop = False
        Me.btnFileOut.Text = "ファイル出力"
        Me.btnFileOut.UseVisualStyleBackColor = False
        Me.btnFileOut.Visible = False
        '
        'btn_BackupReg
        '
        Me.btn_BackupReg.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackupReg.BackColor = System.Drawing.SystemColors.Control
        Me.btn_BackupReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_BackupReg.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_BackupReg.Location = New System.Drawing.Point(104, 512)
        Me.btn_BackupReg.Name = "btn_BackupReg"
        Me.btn_BackupReg.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackupReg.Size = New System.Drawing.Size(76, 20)
        Me.btn_BackupReg.TabIndex = 70
        Me.btn_BackupReg.TabStop = False
        Me.btn_BackupReg.Text = "設定保存"
        Me.btn_BackupReg.UseVisualStyleBackColor = False
        '
        'VB6Label1
        '
        Me.VB6Label1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.VB6Label1.BackColor = System.Drawing.SystemColors.Window
        Me.VB6Label1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.VB6Label1.Location = New System.Drawing.Point(327, 20)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(160, 12)
        Me.VB6Label1.TabIndex = 76
        Me.VB6Label1.Text = "データベースのバージョン"
        '
        'lbl_DBVerTxt
        '
        Me.lbl_DBVerTxt.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.lbl_DBVerTxt.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_DBVerTxt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_DBVerTxt.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.lbl_DBVerTxt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_DBVerTxt.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lbl_DBVerTxt.Location = New System.Drawing.Point(490, 16)
        Me.lbl_DBVerTxt.Name = "lbl_DBVerTxt"
        Me.lbl_DBVerTxt.Size = New System.Drawing.Size(65, 17)
        Me.lbl_DBVerTxt.TabIndex = 75
        Me.lbl_DBVerTxt.Text = "Label1"
        '
        'frmMain
        '
        Me.AcceptButton = Me.btn_ChkFolder
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(767, 561)
        Me.Controls.Add(Me.fra_Folder)
        Me.Controls.Add(Me.btn_ChkFolder)
        Me.Controls.Add(Me.btn_ClrReg)
        Me.Controls.Add(Me.btn_Close)
        Me.Controls.Add(Me.btnRegRegistory)
        Me.Controls.Add(Me.btn_RestoreReg)
        Me.Controls.Add(Me.btnFileOut)
        Me.Controls.Add(Me.btn_BackupReg)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(10, 29)
        Me.MaxButton = False
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "H.I.T.O.S.-BASIC環境設定診断"
        Me.fra_Folder.ResumeLayout(False)
        CType(Me.Picture1_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_015, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_014, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_013, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_012, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_010, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.fra_AutoBackup.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lbl_DBVerTxt As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
