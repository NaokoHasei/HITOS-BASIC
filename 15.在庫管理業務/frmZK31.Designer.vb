<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK31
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
		Me.btnMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnMenu_000, btnMenu_001, btnMenu_002, btnMenu_003, btnMenu_004, btnMenu_005)
		Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_001, Line2_005, Line2_000, Line2_002, Line2_003)
		Me.Label = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_004, Label_002, Label_001, Label_000, Label_003)
		Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_001)
		Me.Label4 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label4_001)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_019)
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

	Public btnMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
	Public Label As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label4 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents btnHdCopy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents picHondaLogo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents Line2_001 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label4_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line5 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line4 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line3 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Label_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Line2_005 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_000 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_002 As CodeArchitects.VB6Library.VB6Line
	Public WithEvents Line2_003 As CodeArchitects.VB6Library.VB6Line

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK31))
		Me.btnHdCopy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btnMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btnMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btnMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btnMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.btnMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.picHondaLogo = New CodeArchitects.VB6Library.VB6PictureBox
		Me.Line2_001 = New CodeArchitects.VB6Library.VB6Line
		Me.Label_004 = New CodeArchitects.VB6Library.VB6Label
		Me.lblMes_001 = New CodeArchitects.VB6Library.VB6Label
		Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
		Me.Label4_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
		Me.Label_002 = New CodeArchitects.VB6Library.VB6Label
		Me.Label_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Line5 = New CodeArchitects.VB6Library.VB6Line
		Me.Line4 = New CodeArchitects.VB6Library.VB6Line
		Me.Line3 = New CodeArchitects.VB6Library.VB6Line
		Me.Line1 = New CodeArchitects.VB6Library.VB6Line
		Me.Label_003 = New CodeArchitects.VB6Library.VB6Label
		Me.Line2_005 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_000 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_002 = New CodeArchitects.VB6Library.VB6Line
		Me.Line2_003 = New CodeArchitects.VB6Library.VB6Line
		CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line5, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'btnHdCopy
		'
		Me.btnHdCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnHdCopy.BackColor = System.Drawing.SystemColors.Control
		Me.btnHdCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnHdCopy.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnHdCopy.Location = New System.Drawing.Point(769, 52)
		Me.btnHdCopy.Name = "btnHdCopy"
		Me.btnHdCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnHdCopy.Size = New System.Drawing.Size(22, 22)
		Me.btnHdCopy.TabIndex = 5
		Me.btnHdCopy.TabStop = False
		Me.btnHdCopy.UseVisualStyleBackColor = False
		'
		' btnMenu_000
		'
		Me.btnMenu_000.Name = "btnMenu_000"
		Me.btnMenu_000.Size = New System.Drawing.Size(79, 50)
		Me.btnMenu_000.Location = New System.Drawing.Point(196, 182)
		Me.btnMenu_000.TabIndex = 9
		Me.btnMenu_000.TabStop = False
		Me.btnMenu_000.Caption = "SSCommand1"
		Me.btnMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_000.BackColor = SystemColors.Control 
		Me.btnMenu_000.ForeColor = SystemColors.ControlText 
		'
		' btnMenu_001
		'
		Me.btnMenu_001.Name = "btnMenu_001"
		Me.btnMenu_001.Size = New System.Drawing.Size(79, 50)
		Me.btnMenu_001.Location = New System.Drawing.Point(196, 245)
		Me.btnMenu_001.TabIndex = 10
		Me.btnMenu_001.TabStop = False
		Me.btnMenu_001.Caption = "SSCommand1"
		Me.btnMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_001.BackColor = SystemColors.Control 
		Me.btnMenu_001.ForeColor = SystemColors.ControlText 
		'
		' btnMenu_002
		'
		Me.btnMenu_002.Name = "btnMenu_002"
		Me.btnMenu_002.Size = New System.Drawing.Size(79, 50)
		Me.btnMenu_002.Location = New System.Drawing.Point(196, 308)
		Me.btnMenu_002.TabIndex = 11
		Me.btnMenu_002.TabStop = False
		Me.btnMenu_002.Caption = "SSCommand1"
		Me.btnMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_002.BackColor = SystemColors.Control 
		Me.btnMenu_002.ForeColor = SystemColors.ControlText 
		'
		' btnMenu_003
		'
		Me.btnMenu_003.Name = "btnMenu_003"
		Me.btnMenu_003.Size = New System.Drawing.Size(79, 50)
		Me.btnMenu_003.Location = New System.Drawing.Point(196, 371)
		Me.btnMenu_003.TabIndex = 12
		Me.btnMenu_003.TabStop = False
		Me.btnMenu_003.Caption = "SSCommand1"
		Me.btnMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_003.BackColor = SystemColors.Control 
		Me.btnMenu_003.ForeColor = SystemColors.ControlText 
		'
		' btnMenu_004
		'
		Me.btnMenu_004.Name = "btnMenu_004"
		Me.btnMenu_004.Size = New System.Drawing.Size(76, 38)
		Me.btnMenu_004.Location = New System.Drawing.Point(696, 528)
		Me.btnMenu_004.TabIndex = 13
		Me.btnMenu_004.TabStop = False
		Me.btnMenu_004.Caption = "SSCommand1"
		Me.btnMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_004.BackColor = SystemColors.Control 
		Me.btnMenu_004.ForeColor = SystemColors.ControlText 
		'
		' btnMenu_005
		'
		Me.btnMenu_005.Name = "btnMenu_005"
		Me.btnMenu_005.Size = New System.Drawing.Size(79, 50)
		Me.btnMenu_005.Location = New System.Drawing.Point(196, 434)
		Me.btnMenu_005.TabIndex = 14
		Me.btnMenu_005.TabStop = False
		Me.btnMenu_005.Caption = "SSCommand1"
		Me.btnMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnMenu_005.BackColor = SystemColors.Control 
		Me.btnMenu_005.ForeColor = SystemColors.ControlText 
		'
		'picHondaLogo
		'
		Me.picHondaLogo.BackColor = System.Drawing.SystemColors.Control
		Me.picHondaLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.picHondaLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.picHondaLogo.ForeColor = System.Drawing.SystemColors.ControlText
		Me.picHondaLogo.Location = New System.Drawing.Point(0, 0)
		Me.picHondaLogo.Name = "picHondaLogo"
		Me.picHondaLogo.Size = New System.Drawing.Size(800, 50)
		Me.picHondaLogo.TabIndex = 4
		Me.picHondaLogo.TabStop = False
		'
		'Line2_001
		'
		Me.Line2_001.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line2_001.Container = Me
		Me.Line2_001.Name = "Line2_001"
		Me.Line2_001.Name6 = "Line2_001"
		Me.Line2_001.ParentForm = Me
		Me.Line2_001.X1 = 8710.0!
		Me.Line2_001.X2 = 4200.0!
		Me.Line2_001.Y1 = 7200.0!
		Me.Line2_001.Y2 = 7200.0!
		'
		'Label_004
		'
		Me.Label_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label_004.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label_004.Location = New System.Drawing.Point(294, 464)
		Me.Label_004.Name = "Label_004"
		Me.Label_004.Size = New System.Drawing.Size(233, 12)
		Me.Label_004.TabIndex = 15
		Me.Label_004.Text = "入出庫一覧表を印刷します"
		'
		'lblMes_001
		'
		Me.lblMes_001.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_001.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_001.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_001.Name = "lblMes_001"
		Me.lblMes_001.Size = New System.Drawing.Size(237, 12)
		Me.lblMes_001.TabIndex = 8
		Me.lblMes_001.Text = "在庫管理処理を選択してください。"
		'
		'imgPochi
		'
		Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPochi.Location = New System.Drawing.Point(12, 80)
		Me.imgPochi.Name = "imgPochi"
		Me.imgPochi.Size = New System.Drawing.Size(12, 12)
		Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgPochi.TabIndex = 16
		Me.imgPochi.TabStop = False
		'
		'Label4_001
		'
		Me.Label4_001.AutoSize = True
		Me.Label4_001.BackColor = System.Drawing.SystemColors.Control
		Me.Label4_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4_001.ForeColor = System.Drawing.Color.Black
		Me.Label4_001.Location = New System.Drawing.Point(4, 56)
		Me.Label4_001.Name = "Label4_001"
		Me.Label4_001.Size = New System.Drawing.Size(153, 16)
		Me.Label4_001.TabIndex = 7
		Me.Label4_001.Text = "【在庫管理メニュー】"
		'
		'Label1_019
		'
		Me.Label1_019.AutoSize = True
		Me.Label1_019.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_019.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_019.ForeColor = System.Drawing.Color.Black
		Me.Label1_019.Location = New System.Drawing.Point(712, 56)
		Me.Label1_019.Name = "Label1_019"
		Me.Label1_019.Size = New System.Drawing.Size(50, 13)
		Me.Label1_019.TabIndex = 6
		Me.Label1_019.Text = "ID：ZK31"
		'
		'Label_002
		'
		Me.Label_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label_002.Location = New System.Drawing.Point(294, 339)
		Me.Label_002.Name = "Label_002"
		Me.Label_002.Size = New System.Drawing.Size(233, 12)
		Me.Label_002.TabIndex = 3
		Me.Label_002.Text = "仕入車両一覧表を印刷します"
		'
		'Label_001
		'
		Me.Label_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label_001.Location = New System.Drawing.Point(294, 276)
		Me.Label_001.Name = "Label_001"
		Me.Label_001.Size = New System.Drawing.Size(233, 12)
		Me.Label_001.TabIndex = 2
		Me.Label_001.Text = "仕入車両の登録・修正を行います"
		'
		'Label_000
		'
		Me.Label_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label_000.Location = New System.Drawing.Point(294, 213)
		Me.Label_000.Name = "Label_000"
		Me.Label_000.Size = New System.Drawing.Size(233, 12)
		Me.Label_000.TabIndex = 1
		Me.Label_000.Text = "在庫車両の検索・照会を行います"
		'
		'Line5
		'
		Me.Line5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line5.Container = Me
		Me.Line5.Name = "Line5"
		Me.Line5.Name6 = "Line5"
		Me.Line5.ParentForm = Me
		Me.Line5.X1 = 8710.0!
		Me.Line5.X2 = 4200.0!
		Me.Line5.Y1 = 5355.0!
		Me.Line5.Y2 = 5355.0!
		'
		'Line4
		'
		Me.Line4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line4.Container = Me
		Me.Line4.Name = "Line4"
		Me.Line4.Name6 = "Line4"
		Me.Line4.ParentForm = Me
		Me.Line4.X1 = 8710.0!
		Me.Line4.X2 = 4200.0!
		Me.Line4.Y1 = 4410.0!
		Me.Line4.Y2 = 4410.0!
		'
		'Line3
		'
		Me.Line3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line3.Container = Me
		Me.Line3.Name = "Line3"
		Me.Line3.Name6 = "Line3"
		Me.Line3.ParentForm = Me
		Me.Line3.X1 = 8710.0!
		Me.Line3.X2 = 4200.0!
		Me.Line3.Y1 = 3465.0!
		Me.Line3.Y2 = 3465.0!
		'
		'Line1
		'
		Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
		Me.Line1.Container = Me
		Me.Line1.Name = "Line1"
		Me.Line1.Name6 = "Line1"
		Me.Line1.ParentForm = Me
		Me.Line1.X1 = 8710.0!
		Me.Line1.X2 = 4200.0!
		Me.Line1.Y1 = 6300.0!
		Me.Line1.Y2 = 6300.0!
		'
		'Label_003
		'
		Me.Label_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label_003.Location = New System.Drawing.Point(294, 402)
		Me.Label_003.Name = "Label_003"
		Me.Label_003.Size = New System.Drawing.Size(233, 12)
		Me.Label_003.TabIndex = 0
		Me.Label_003.Text = "加修一覧表を印刷します"
		'
		'Line2_005
		'
		Me.Line2_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_005.BorderWidth = CType(2, Short)
		Me.Line2_005.Container = Me
		Me.Line2_005.Name = "Line2_005"
		Me.Line2_005.Name6 = "Line2_005"
		Me.Line2_005.ParentForm = Me
		Me.Line2_005.X1 = 8710.0!
		Me.Line2_005.X2 = 4200.0!
		Me.Line2_005.Y1 = 6300.0!
		Me.Line2_005.Y2 = 6300.0!
		'
		'Line2_000
		'
		Me.Line2_000.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_000.BorderWidth = CType(2, Short)
		Me.Line2_000.Container = Me
		Me.Line2_000.Name = "Line2_000"
		Me.Line2_000.Name6 = "Line2_000"
		Me.Line2_000.ParentForm = Me
		Me.Line2_000.X1 = 8710.0!
		Me.Line2_000.X2 = 4200.0!
		Me.Line2_000.Y1 = 3465.0!
		Me.Line2_000.Y2 = 3465.0!
		'
		'Line2_002
		'
		Me.Line2_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_002.BorderWidth = CType(2, Short)
		Me.Line2_002.Container = Me
		Me.Line2_002.Name = "Line2_002"
		Me.Line2_002.Name6 = "Line2_002"
		Me.Line2_002.ParentForm = Me
		Me.Line2_002.X1 = 8710.0!
		Me.Line2_002.X2 = 4200.0!
		Me.Line2_002.Y1 = 4410.0!
		Me.Line2_002.Y2 = 4410.0!
		'
		'Line2_003
		'
		Me.Line2_003.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
		Me.Line2_003.BorderWidth = CType(2, Short)
		Me.Line2_003.Container = Me
		Me.Line2_003.Name = "Line2_003"
		Me.Line2_003.Name6 = "Line2_003"
		Me.Line2_003.ParentForm = Me
		Me.Line2_003.X1 = 8710.0!
		Me.Line2_003.X2 = 4200.0!
		Me.Line2_003.Y1 = 5355.0!
		Me.Line2_003.Y2 = 5355.0!
		'
		'frmZK31
		'
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(792, 573)
		Me.Controls.Add(Me.btnHdCopy)
		Me.Controls.Add(Me.btnMenu_000)
		Me.Controls.Add(Me.btnMenu_001)
		Me.Controls.Add(Me.btnMenu_002)
		Me.Controls.Add(Me.btnMenu_003)
		Me.Controls.Add(Me.btnMenu_004)
		Me.Controls.Add(Me.btnMenu_005)
		Me.Controls.Add(Me.picHondaLogo)
		Me.Controls.Add(Me.Label_004)
		Me.Controls.Add(Me.lblMes_001)
		Me.Controls.Add(Me.imgPochi)
		Me.Controls.Add(Me.Label4_001)
		Me.Controls.Add(Me.Label1_019)
		Me.Controls.Add(Me.Label_002)
		Me.Controls.Add(Me.Label_001)
		Me.Controls.Add(Me.Label_000)
		Me.Controls.Add(Me.Label_003)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 424)
		Me.MaxButton = False
		Me.Name = "frmZK31"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "在庫管理 - 在庫管理メニュー"
		CType(Me.picHondaLogo, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_001, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line5, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line4, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line3, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_000, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_002, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Line2_003, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
