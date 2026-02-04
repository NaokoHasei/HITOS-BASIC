<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK21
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
		Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_005, Label1_004, Label1_003, Label1_001, Label1_000, Label1_002, Label1_006)
		Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
		Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_000, Line2_001, Line2_004, Line2_003, Line2_002, Line2_005)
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
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line7 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line6 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line5 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line4 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line2_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_001 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_004 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_003 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_002 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_005 As CodeArchitects.VB6Library.VB6Line

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK21))
		Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
		Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
		Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
		Me.Line7 = New CodeArchitects.VB6Library.VB6Line
		Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Line6 = New CodeArchitects.VB6Library.VB6Line
		Me.Line5 = New CodeArchitects.VB6Library.VB6Line
		Me.Line4 = New CodeArchitects.VB6Library.VB6Line
		Me.Line3 = New CodeArchitects.VB6Library.VB6Line
		Me.Line1 = New CodeArchitects.VB6Library.VB6Line
		Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
		Me.Line2_000 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_001 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_004 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_003 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_002 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_005 = New CodeArchitects.VB6Library.VB6Line
		CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line7, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line6, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line5, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_004, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'img_Logo
		'
		Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
		Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
		Me.img_Logo.Location = New System.Drawing.Point(-3, 0)
		Me.img_Logo.Name = "img_Logo"
		Me.img_Logo.Size = New System.Drawing.Size(800, 51)
		Me.img_Logo.TabIndex = 9
		Me.img_Logo.TabStop = False
		'
		'img_HdCopyIco
		'
		Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
		Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
		Me.img_HdCopyIco.Location = New System.Drawing.Point(765, 54)
		Me.img_HdCopyIco.Name = "img_HdCopyIco"
		Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
		Me.img_HdCopyIco.TabIndex = 10
		Me.img_HdCopyIco.TabStop = False
		Me.img_HdCopyIco.Text = "SSCommand1"
		Me.img_HdCopyIco.UseVisualStyleBackColor = False
		'
		' btn_AplMenu_001
		'
		Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
		Me.btn_AplMenu_001.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_001.Location = New System.Drawing.Point(174, 132)
		Me.btn_AplMenu_001.TabIndex = 11
		Me.btn_AplMenu_001.TabStop = False
		Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_001.BackColor = SystemColors.Control 
		Me.btn_AplMenu_001.ForeColor = SystemColors.ControlText 
		'
		' btn_AplMenu_002
		'
		Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
		Me.btn_AplMenu_002.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_002.Location = New System.Drawing.Point(174, 193)
		Me.btn_AplMenu_002.TabIndex = 12
		Me.btn_AplMenu_002.TabStop = False
		Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_002.BackColor = SystemColors.Control 
		Me.btn_AplMenu_002.ForeColor = SystemColors.ControlText 
		'
		' btn_AplMenu_003
		'
		Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
		Me.btn_AplMenu_003.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_003.Location = New System.Drawing.Point(174, 254)
		Me.btn_AplMenu_003.TabIndex = 13
		Me.btn_AplMenu_003.TabStop = False
		Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_003.BackColor = SystemColors.Control 
		Me.btn_AplMenu_003.ForeColor = SystemColors.ControlText 
		'
		' btn_AplMenu_004
		'
		Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
		Me.btn_AplMenu_004.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_004.Location = New System.Drawing.Point(174, 316)
		Me.btn_AplMenu_004.TabIndex = 14
		Me.btn_AplMenu_004.TabStop = False
		Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_004.BackColor = SystemColors.Control 
		Me.btn_AplMenu_004.ForeColor = SystemColors.ControlText 
		'
		' btn_AplMenu_005
		'
		Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
		Me.btn_AplMenu_005.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_005.Location = New System.Drawing.Point(174, 377)
		Me.btn_AplMenu_005.TabIndex = 15
		Me.btn_AplMenu_005.TabStop = False
		Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_005.BackColor = SystemColors.Control 
		Me.btn_AplMenu_005.ForeColor = SystemColors.ControlText 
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
		Me.btn_BackMenu.TabIndex = 16
		Me.btn_BackMenu.TabStop = False
		Me.btn_BackMenu.UseVisualStyleBackColor = False
		'
		' btn_AplMenu_006
		'
		Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
		Me.btn_AplMenu_006.Size = New System.Drawing.Size(78, 50)
		Me.btn_AplMenu_006.Location = New System.Drawing.Point(174, 438)
		Me.btn_AplMenu_006.TabIndex = 17
		Me.btn_AplMenu_006.TabStop = False
		Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btn_AplMenu_006.BackColor = SystemColors.Control 
		Me.btn_AplMenu_006.ForeColor = SystemColors.ControlText 
		'
		'imgPoint
		'
		Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPoint.Location = New System.Drawing.Point(6, 81)
		Me.imgPoint.Name = "imgPoint"
		Me.imgPoint.Size = New System.Drawing.Size(12, 12)
		Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgPoint.TabIndex = 18
		Me.imgPoint.TabStop = False
		'
		'Label1_005
		'
		Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_005.Location = New System.Drawing.Point(260, 223)
		Me.Label1_005.Name = "Label1_005"
		Me.Label1_005.Size = New System.Drawing.Size(261, 13)
		Me.Label1_005.TabIndex = 8
		Me.Label1_005.Text = "担当者別売上実績表を印刷します"
		'
		'Line7
		'
		Me.Line7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line7.Container = Me
		Me.Line7.Name = "Line7"
		Me.Line7.Name6 = "Line7"
		Me.Line7.ParentForm = Me
		Me.Line7.X1 = 9000.0!
		Me.Line7.X2 = 3780.0!
		Me.Line7.Y1 = 3585.0!
		Me.Line7.Y2 = 3585.0!
		'
		'Label1_004
		'
		Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_004.Location = New System.Drawing.Point(260, 405)
		Me.Label1_004.Name = "Label1_004"
		Me.Label1_004.Size = New System.Drawing.Size(317, 13)
		Me.Label1_004.TabIndex = 7
		Me.Label1_004.Text = "月次営業成績表を印刷します"
		'
		'Label1_003
		'
		Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_003.Location = New System.Drawing.Point(260, 345)
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(317, 13)
		Me.Label1_003.TabIndex = 6
		Me.Label1_003.Text = "販管費及び原価の入力を行います"
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_001.Location = New System.Drawing.Point(260, 160)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(317, 13)
		Me.Label1_001.TabIndex = 5
		Me.Label1_001.Text = "売上入金日計表の印刷を行います"
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(260, 282)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(317, 13)
		Me.Label1_000.TabIndex = 4
		Me.Label1_000.Text = "各種粗利管理表の印刷を行います"
		'
		'Line6
		'
		Me.Line6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line6.Container = Me
		Me.Line6.Name = "Line6"
		Me.Line6.Name6 = "Line6"
		Me.Line6.ParentForm = Me
		Me.Line6.X1 = 9000.0!
		Me.Line6.X2 = 3780.0!
		Me.Line6.Y1 = 6315.0!
		Me.Line6.Y2 = 6315.0!
		'
		'Line5
		'
		Me.Line5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line5.Container = Me
		Me.Line5.Name = "Line5"
		Me.Line5.Name6 = "Line5"
		Me.Line5.ParentForm = Me
		Me.Line5.X1 = 9000.0!
		Me.Line5.X2 = 3780.0!
		Me.Line5.Y1 = 5415.0!
		Me.Line5.Y2 = 5415.0!
		'
		'Line4
		'
		Me.Line4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line4.Container = Me
		Me.Line4.Name = "Line4"
		Me.Line4.Name6 = "Line4"
		Me.Line4.ParentForm = Me
		Me.Line4.X1 = 9000.0!
		Me.Line4.X2 = 3780.0!
		Me.Line4.Y1 = 2640.0!
		Me.Line4.Y2 = 2640.0!
		'
		'Line3
		'
		Me.Line3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line3.Container = Me
		Me.Line3.Name = "Line3"
		Me.Line3.Name6 = "Line3"
		Me.Line3.ParentForm = Me
		Me.Line3.X1 = 9000.0!
		Me.Line3.X2 = 3780.0!
		Me.Line3.Y1 = 4470.0!
		Me.Line3.Y2 = 4470.0!
		'
		'Line1
		'
		Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line1.Container = Me
		Me.Line1.Name = "Line1"
		Me.Line1.Name6 = "Line1"
		Me.Line1.ParentForm = Me
		Me.Line1.X1 = 9000.0!
		Me.Line1.X2 = 3780.0!
		Me.Line1.Y1 = 7230.0!
		Me.Line1.Y2 = 7230.0!
		'
		'Label1_002
		'
		Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_002.Location = New System.Drawing.Point(260, 466)
		Me.Label1_002.Name = "Label1_002"
		Me.Label1_002.Size = New System.Drawing.Size(173, 13)
		Me.Label1_002.TabIndex = 3
		Me.Label1_002.Text = "月次締上げ処理を行います"
		'
		'lblMes_000
		'
		Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_000.Location = New System.Drawing.Point(24, 80)
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(713, 21)
		Me.lblMes_000.TabIndex = 2
		Me.lblMes_000.Text = "実績管理処理を選択してください"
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
		Me.Label4.TabIndex = 1
		Me.Label4.Text = "【実績管理メニュー】"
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
		Me.Label1_006.Size = New System.Drawing.Size(50, 13)
		Me.Label1_006.TabIndex = 0
		Me.Label1_006.Text = "ID：KK21"
		'
		'Line2_000
		'
		Me.Line2_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_000.BorderWidth = CType(2, Short)
		Me.Line2_000.Container = Me
		Me.Line2_000.Name = "Line2_000"
		Me.Line2_000.Name6 = "Line2_000"
		Me.Line2_000.ParentForm = Me
		Me.Line2_000.X1 = 9000.0!
		Me.Line2_000.X2 = 3780.0!
		Me.Line2_000.Y1 = 4470.0!
		Me.Line2_000.Y2 = 4470.0!
		'
		'Line2_001
		'
		Me.Line2_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_001.BorderWidth = CType(2, Short)
		Me.Line2_001.Container = Me
		Me.Line2_001.Name = "Line2_001"
		Me.Line2_001.Name6 = "Line2_001"
		Me.Line2_001.ParentForm = Me
		Me.Line2_001.X1 = 9000.0!
		Me.Line2_001.X2 = 3780.0!
		Me.Line2_001.Y1 = 7230.0!
		Me.Line2_001.Y2 = 7230.0!
		'
		'Line2_004
		'
		Me.Line2_004.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_004.BorderWidth = CType(2, Short)
		Me.Line2_004.Container = Me
		Me.Line2_004.Name = "Line2_004"
		Me.Line2_004.Name6 = "Line2_004"
		Me.Line2_004.ParentForm = Me
		Me.Line2_004.X1 = 9000.0!
		Me.Line2_004.X2 = 3780.0!
		Me.Line2_004.Y1 = 6315.0!
		Me.Line2_004.Y2 = 6315.0!
		'
		'Line2_003
		'
		Me.Line2_003.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_003.BorderWidth = CType(2, Short)
		Me.Line2_003.Container = Me
		Me.Line2_003.Name = "Line2_003"
		Me.Line2_003.Name6 = "Line2_003"
		Me.Line2_003.ParentForm = Me
		Me.Line2_003.X1 = 9000.0!
		Me.Line2_003.X2 = 3780.0!
		Me.Line2_003.Y1 = 5415.0!
		Me.Line2_003.Y2 = 5415.0!
		'
		'Line2_002
		'
		Me.Line2_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_002.BorderWidth = CType(2, Short)
		Me.Line2_002.Container = Me
		Me.Line2_002.Name = "Line2_002"
		Me.Line2_002.Name6 = "Line2_002"
		Me.Line2_002.ParentForm = Me
		Me.Line2_002.X1 = 9000.0!
		Me.Line2_002.X2 = 3780.0!
		Me.Line2_002.Y1 = 2640.0!
		Me.Line2_002.Y2 = 2640.0!
		'
		'Line2_005
		'
		Me.Line2_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_005.BorderWidth = CType(2, Short)
		Me.Line2_005.Container = Me
		Me.Line2_005.Name = "Line2_005"
		Me.Line2_005.Name6 = "Line2_005"
		Me.Line2_005.ParentForm = Me
		Me.Line2_005.X1 = 9000.0!
		Me.Line2_005.X2 = 3780.0!
		Me.Line2_005.Y1 = 3585.0!
		Me.Line2_005.Y2 = 3585.0!
		'
		'frmKK21
		'
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(792, 573)
		Me.Controls.Add(Me.img_Logo)
		Me.Controls.Add(Me.img_HdCopyIco)
		Me.Controls.Add(Me.btn_AplMenu_001)
		Me.Controls.Add(Me.btn_AplMenu_002)
		Me.Controls.Add(Me.btn_AplMenu_003)
		Me.Controls.Add(Me.btn_AplMenu_004)
		Me.Controls.Add(Me.btn_AplMenu_005)
		Me.Controls.Add(Me.btn_BackMenu)
		Me.Controls.Add(Me.btn_AplMenu_006)
		Me.Controls.Add(Me.imgPoint)
		Me.Controls.Add(Me.Label1_005)
		Me.Controls.Add(Me.Label1_004)
		Me.Controls.Add(Me.Label1_003)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_002)
		Me.Controls.Add(Me.lblMes_000)
		Me.Controls.Add(Me.Label4)
		Me.Controls.Add(Me.Label1_006)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.Name = "frmKK21"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "実績管理 - 実績管理メニュー"
		CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line7, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line6, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line5, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_004, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
