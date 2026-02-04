<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK21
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
        Me.cmdFrm = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdFrm_000, cmdFrm_001, cmdFrm_002, cmdFrm_003, cmdFrm_004, cmdFrm_005, cmdFrm_006)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_008, Label1_007, Label1_005, Label1_004, Label1_002, Label1_006, Label1_000, Label1_001, Label1_003)
		Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
		Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_003, Line2_002, Line2_000, Line2_005, Line2_004, Line2_001)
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

    Public cmdFrm As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents picHONDA As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdFrm_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cboDate_001 As System.Windows.Forms.ComboBox
	Public WithEvents cboDate_000 As System.Windows.Forms.ComboBox
	Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line7 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line6 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line4 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line5 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line2_003 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_002 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_005 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_004 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_001 As CodeArchitects.VB6Library.VB6Line

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK21))
        Me.picHONDA = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdFrm_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboDate_001 = New System.Windows.Forms.ComboBox
        Me.cboDate_000 = New System.Windows.Forms.ComboBox
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Line7 = New CodeArchitects.VB6Library.VB6Line
        Me.Line6 = New CodeArchitects.VB6Library.VB6Line
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Line3 = New CodeArchitects.VB6Library.VB6Line
        Me.Line4 = New CodeArchitects.VB6Library.VB6Line
        Me.Line5 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2_003 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2_002 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2_000 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2_005 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2_004 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2_001 = New CodeArchitects.VB6Library.VB6Line
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.picHONDA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picHONDA
        '
        Me.picHONDA.BackColor = System.Drawing.SystemColors.Window
        Me.picHONDA.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.picHONDA.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.picHONDA.ForeColor = System.Drawing.SystemColors.ControlText
        Me.picHONDA.Location = New System.Drawing.Point(0, 0)
        Me.picHONDA.Name = "picHONDA"
        Me.picHONDA.Size = New System.Drawing.Size(800, 51)
        Me.picHONDA.TabIndex = 21
        Me.picHONDA.TabStop = False
        '
        'cmdHardCpy
        '
        Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.TabIndex = 11
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.UseVisualStyleBackColor = False
        '
        'cmdFrm_000
        '
        Me.cmdFrm_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_000.Location = New System.Drawing.Point(162, 140)
        Me.cmdFrm_000.Name = "cmdFrm_000"
        Me.cmdFrm_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_000.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_000.TabIndex = 12
        Me.cmdFrm_000.TabStop = False
        Me.cmdFrm_000.UseVisualStyleBackColor = False
        '
        'cmdFrm_001
        '
        Me.cmdFrm_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_001.Location = New System.Drawing.Point(162, 200)
        Me.cmdFrm_001.Name = "cmdFrm_001"
        Me.cmdFrm_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_001.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_001.TabIndex = 13
        Me.cmdFrm_001.TabStop = False
        Me.cmdFrm_001.UseVisualStyleBackColor = False
        '
        'cmdFrm_002
        '
        Me.cmdFrm_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_002.Location = New System.Drawing.Point(162, 260)
        Me.cmdFrm_002.Name = "cmdFrm_002"
        Me.cmdFrm_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_002.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_002.TabIndex = 14
        Me.cmdFrm_002.TabStop = False
        Me.cmdFrm_002.UseVisualStyleBackColor = False
        '
        'cmdFrm_003
        '
        Me.cmdFrm_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_003.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_003.Location = New System.Drawing.Point(162, 320)
        Me.cmdFrm_003.Name = "cmdFrm_003"
        Me.cmdFrm_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_003.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_003.TabIndex = 15
        Me.cmdFrm_003.TabStop = False
        Me.cmdFrm_003.UseVisualStyleBackColor = False
        '
        'cmdFrm_004
        '
        Me.cmdFrm_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_004.Location = New System.Drawing.Point(162, 380)
        Me.cmdFrm_004.Name = "cmdFrm_004"
        Me.cmdFrm_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_004.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_004.TabIndex = 16
        Me.cmdFrm_004.TabStop = False
        Me.cmdFrm_004.UseVisualStyleBackColor = False
        '
        'cmdFrm_005
        '
        Me.cmdFrm_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdFrm_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_005.Location = New System.Drawing.Point(162, 440)
        Me.cmdFrm_005.Name = "cmdFrm_005"
        Me.cmdFrm_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_005.Size = New System.Drawing.Size(79, 50)
        Me.cmdFrm_005.TabIndex = 17
        Me.cmdFrm_005.TabStop = False
        Me.cmdFrm_005.UseVisualStyleBackColor = False
        '
        'cmdFrm_006
        '
        Me.cmdFrm_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_006.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdFrm_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdFrm_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdFrm_006.Location = New System.Drawing.Point(696, 528)
        Me.cmdFrm_006.MaskColor = System.Drawing.Color.White
        Me.cmdFrm_006.Name = "cmdFrm_006"
        Me.cmdFrm_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdFrm_006.Size = New System.Drawing.Size(77, 37)
        Me.cmdFrm_006.TabIndex = 18
        Me.cmdFrm_006.TabStop = False
        Me.cmdFrm_006.UseVisualStyleBackColor = False
        '
        'cboDate_001
        '
        Me.cboDate_001.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDate_001.Location = New System.Drawing.Point(539, 466)
        Me.cboDate_001.Name = "cboDate_001"
        Me.cboDate_001.Size = New System.Drawing.Size(82, 20)
        Me.cboDate_001.TabIndex = 1
        '
        'cboDate_000
        '
        Me.cboDate_000.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDate_000.Location = New System.Drawing.Point(539, 406)
        Me.cboDate_000.Name = "cboDate_000"
        Me.cboDate_000.Size = New System.Drawing.Size(82, 20)
        Me.cboDate_000.TabIndex = 0
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(8, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 22
        Me.imgPoint.TabStop = False
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(477, 471)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(59, 14)
        Me.Label1_008.TabIndex = 20
        Me.Label1_008.Text = "集計年月"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(475, 412)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(63, 13)
        Me.Label1_007.TabIndex = 19
        Me.Label1_007.Text = "集計年月"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(248, 472)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(317, 13)
        Me.Label1_005.TabIndex = 10
        Me.Label1_005.Text = "預り金Ｂ管理表の印刷を行います"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(248, 412)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(317, 13)
        Me.Label1_004.TabIndex = 9
        Me.Label1_004.Text = "売上・売掛金管理表の印刷を行います"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(248, 352)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(317, 13)
        Me.Label1_002.TabIndex = 8
        Me.Label1_002.Text = "入金一覧表の印刷を行います"
        '
        'Line7
        '
        Me.Line7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line7.Container = Me
        Me.Line7.Name = "Line7"
        Me.Line7.Name6 = "Line7"
        Me.Line7.ParentForm = Me
        Me.Line7.X1 = 9320.0!
        Me.Line7.X2 = 3600.0!
        Me.Line7.Y1 = 7320.0!
        Me.Line7.Y2 = 7320.0!
        '
        'Line6
        '
        Me.Line6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line6.Container = Me
        Me.Line6.Name = "Line6"
        Me.Line6.Name6 = "Line6"
        Me.Line6.ParentForm = Me
        Me.Line6.X1 = 9320.0!
        Me.Line6.X2 = 3600.0!
        Me.Line6.Y1 = 6420.0!
        Me.Line6.Y2 = 6420.0!
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 9320.0!
        Me.Line1.X2 = 3600.0!
        Me.Line1.Y1 = 5520.0!
        Me.Line1.Y2 = 5520.0!
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(712, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(51, 13)
        Me.Label1_006.TabIndex = 7
        Me.Label1_006.Text = "ID：UK21"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(0, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(153, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "【売掛管理メニュー】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(713, 21)
        Me.lblMes_000.TabIndex = 5
        Me.lblMes_000.Text = "売掛管理処理を選択してください。"
        '
        'Line3
        '
        Me.Line3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line3.Container = Me
        Me.Line3.Name = "Line3"
        Me.Line3.Name6 = "Line3"
        Me.Line3.ParentForm = Me
        Me.Line3.X1 = 9320.0!
        Me.Line3.X2 = 3600.0!
        Me.Line3.Y1 = 2820.0!
        Me.Line3.Y2 = 2820.0!
        '
        'Line4
        '
        Me.Line4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line4.Container = Me
        Me.Line4.Name = "Line4"
        Me.Line4.Name6 = "Line4"
        Me.Line4.ParentForm = Me
        Me.Line4.X1 = 9320.0!
        Me.Line4.X2 = 3600.0!
        Me.Line4.Y1 = 3720.0!
        Me.Line4.Y2 = 3720.0!
        '
        'Line5
        '
        Me.Line5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line5.Container = Me
        Me.Line5.Name = "Line5"
        Me.Line5.Name6 = "Line5"
        Me.Line5.ParentForm = Me
        Me.Line5.X1 = 9320.0!
        Me.Line5.X2 = 3600.0!
        Me.Line5.Y1 = 4620.0!
        Me.Line5.Y2 = 4620.0!
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(248, 172)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(317, 13)
        Me.Label1_000.TabIndex = 4
        Me.Label1_000.Text = "お客様の入金処理を行います"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(248, 232)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(317, 13)
        Me.Label1_001.TabIndex = 3
        Me.Label1_001.Text = "請求一覧表および請求書の印刷を行います"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(248, 292)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(317, 13)
        Me.Label1_003.TabIndex = 2
        Me.Label1_003.Text = "前受金一覧表の印刷を行います"
        '
        'Line2_003
        '
        Me.Line2_003.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_003.BorderWidth = CType(2, Short)
        Me.Line2_003.Container = Me
        Me.Line2_003.Name = "Line2_003"
        Me.Line2_003.Name6 = "Line2_003"
        Me.Line2_003.ParentForm = Me
        Me.Line2_003.X1 = 9320.0!
        Me.Line2_003.X2 = 3600.0!
        Me.Line2_003.Y1 = 4620.0!
        Me.Line2_003.Y2 = 4620.0!
        '
        'Line2_002
        '
        Me.Line2_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_002.BorderWidth = CType(2, Short)
        Me.Line2_002.Container = Me
        Me.Line2_002.Name = "Line2_002"
        Me.Line2_002.Name6 = "Line2_002"
        Me.Line2_002.ParentForm = Me
        Me.Line2_002.X1 = 9320.0!
        Me.Line2_002.X2 = 3600.0!
        Me.Line2_002.Y1 = 3720.0!
        Me.Line2_002.Y2 = 3720.0!
        '
        'Line2_000
        '
        Me.Line2_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_000.BorderWidth = CType(2, Short)
        Me.Line2_000.Container = Me
        Me.Line2_000.Name = "Line2_000"
        Me.Line2_000.Name6 = "Line2_000"
        Me.Line2_000.ParentForm = Me
        Me.Line2_000.X1 = 9320.0!
        Me.Line2_000.X2 = 3600.0!
        Me.Line2_000.Y1 = 2820.0!
        Me.Line2_000.Y2 = 2820.0!
        '
        'Line2_005
        '
        Me.Line2_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_005.BorderWidth = CType(2, Short)
        Me.Line2_005.Container = Me
        Me.Line2_005.Name = "Line2_005"
        Me.Line2_005.Name6 = "Line2_005"
        Me.Line2_005.ParentForm = Me
        Me.Line2_005.X1 = 9320.0!
        Me.Line2_005.X2 = 3600.0!
        Me.Line2_005.Y1 = 5520.0!
        Me.Line2_005.Y2 = 5520.0!
        '
        'Line2_004
        '
        Me.Line2_004.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_004.BorderWidth = CType(2, Short)
        Me.Line2_004.Container = Me
        Me.Line2_004.Name = "Line2_004"
        Me.Line2_004.Name6 = "Line2_004"
        Me.Line2_004.ParentForm = Me
        Me.Line2_004.X1 = 9320.0!
        Me.Line2_004.X2 = 3600.0!
        Me.Line2_004.Y1 = 6420.0!
        Me.Line2_004.Y2 = 6420.0!
        '
        'Line2_001
        '
        Me.Line2_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_001.BorderWidth = CType(2, Short)
        Me.Line2_001.Container = Me
        Me.Line2_001.Name = "Line2_001"
        Me.Line2_001.Name6 = "Line2_001"
        Me.Line2_001.ParentForm = Me
        Me.Line2_001.X1 = 9320.0!
        Me.Line2_001.X2 = 3600.0!
        Me.Line2_001.Y1 = 7320.0!
        Me.Line2_001.Y2 = 7320.0!
        '
        'frmUK21
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.picHONDA)
        Me.Controls.Add(Me.cmdHardCpy)
        Me.Controls.Add(Me.cmdFrm_000)
        Me.Controls.Add(Me.cmdFrm_001)
        Me.Controls.Add(Me.cmdFrm_002)
        Me.Controls.Add(Me.cmdFrm_003)
        Me.Controls.Add(Me.cmdFrm_004)
        Me.Controls.Add(Me.cmdFrm_005)
        Me.Controls.Add(Me.cmdFrm_006)
        Me.Controls.Add(Me.cboDate_001)
        Me.Controls.Add(Me.cboDate_000)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_003)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmUK21"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 売掛管理メニュー"
        CType(Me.picHONDA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
	Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
