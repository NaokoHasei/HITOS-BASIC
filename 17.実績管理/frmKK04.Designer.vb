<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK04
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
		Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_001, btnAplMenu_000, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_030)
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

	Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdPriSei As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdPriSui As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents imgHCopy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cboYMfrom As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
	Public WithEvents cboYMto As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
	Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK04))
		Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
		Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdPriSei = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdPriSui = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
		Me.imgHCopy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cboYMfrom = New System.Windows.Forms.ComboBox
		Me.cboYMto = New System.Windows.Forms.ComboBox
		Me.Label2 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
		Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.imgHonda.SuspendLayout()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'imgHonda
		'
		Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
		Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHonda.Controls.Add(Me.btnAplMenu_001)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_000)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_002)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_003)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_004)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_005)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_006)
		Me.imgHonda.Controls.Add(Me.btnAplMenu_007)
		Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgHonda.Location = New System.Drawing.Point(0, 0)
		Me.imgHonda.Name = "imgHonda"
		Me.imgHonda.Size = New System.Drawing.Size(800, 51)
		Me.imgHonda.TabIndex = 9
		Me.imgHonda.TabStop = False
		'
		'btnAplMenu_001
		'
		Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
		Me.btnAplMenu_001.Enabled = False
		Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_001.Location = New System.Drawing.Point(720, 0)
		Me.btnAplMenu_001.Name = "btnAplMenu_001"
		Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_001.Size = New System.Drawing.Size(25, 17)
		Me.btnAplMenu_001.TabIndex = 18
		Me.btnAplMenu_001.TabStop = False
		Me.btnAplMenu_001.Text = "SSCommand2"
		Me.btnAplMenu_001.UseVisualStyleBackColor = False
		'
		'btnAplMenu_000
		'
		Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
		Me.btnAplMenu_000.Enabled = False
		Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_000.Location = New System.Drawing.Point(208, 0)
		Me.btnAplMenu_000.Name = "btnAplMenu_000"
		Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_000.Size = New System.Drawing.Size(25, 17)
		Me.btnAplMenu_000.TabIndex = 17
		Me.btnAplMenu_000.TabStop = False
		Me.btnAplMenu_000.Text = "SSCommand1"
		Me.btnAplMenu_000.UseVisualStyleBackColor = False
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
		Me.btnAplMenu_002.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_002.TabIndex = 10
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
		Me.btnAplMenu_003.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_003.TabIndex = 11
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
		Me.btnAplMenu_004.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_004.TabIndex = 12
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
		Me.btnAplMenu_005.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_005.TabIndex = 13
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
		Me.btnAplMenu_006.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_006.TabIndex = 14
		Me.btnAplMenu_006.TabStop = False
		Me.btnAplMenu_006.Text = "月次印刷"
		Me.btnAplMenu_006.UseVisualStyleBackColor = False
		'
		'btnAplMenu_007
		'
		Me.btnAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_007.BackColor = System.Drawing.SystemColors.Control
		Me.btnAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnAplMenu_007.Location = New System.Drawing.Point(636, 0)
		Me.btnAplMenu_007.Name = "btnAplMenu_007"
		Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnAplMenu_007.Size = New System.Drawing.Size(79, 50)
		Me.btnAplMenu_007.TabIndex = 19
		Me.btnAplMenu_007.TabStop = False
		Me.btnAplMenu_007.Text = "月次"
		Me.btnAplMenu_007.UseVisualStyleBackColor = False
		'
		'cmdPriSei
		'
		Me.cmdPriSei.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdPriSei.BackColor = System.Drawing.SystemColors.Control
		Me.cmdPriSei.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdPriSei.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdPriSei.Location = New System.Drawing.Point(320, 528)
		Me.cmdPriSei.Name = "cmdPriSei"
		Me.cmdPriSei.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdPriSei.Size = New System.Drawing.Size(76, 38)
		Me.cmdPriSei.TabIndex = 3
		Me.cmdPriSei.TabStop = False
		Me.cmdPriSei.Text = "成績表"
		Me.cmdPriSei.UseVisualStyleBackColor = False
		'
		'cmdPriSui
		'
		Me.cmdPriSui.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdPriSui.BackColor = System.Drawing.SystemColors.Control
		Me.cmdPriSui.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdPriSui.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdPriSui.Location = New System.Drawing.Point(404, 528)
		Me.cmdPriSui.Name = "cmdPriSui"
		Me.cmdPriSui.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdPriSui.Size = New System.Drawing.Size(76, 38)
		Me.cmdPriSui.TabIndex = 6
		Me.cmdPriSui.TabStop = False
		Me.cmdPriSui.Text = "推移表"
		Me.cmdPriSui.UseVisualStyleBackColor = False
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
		Me.cmdMenuBack.TabIndex = 7
		Me.cmdMenuBack.TabStop = False
		Me.cmdMenuBack.Text = "メニュー"
		Me.ToolTip1.SetToolTip(Me.cmdMenuBack, "メニュー画面へ戻ります。")
		Me.cmdMenuBack.UseVisualStyleBackColor = False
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
		Me.imgHCopy.TabIndex = 8
		Me.imgHCopy.TabStop = False
		Me.imgHCopy.Text = "SSCommand1"
		Me.imgHCopy.UseVisualStyleBackColor = False
		'
		'cboYMfrom
		'
		Me.cboYMfrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.cboYMfrom.Location = New System.Drawing.Point(344, 225)
		Me.cboYMfrom.Name = "cboYMfrom"
		Me.cboYMfrom.Size = New System.Drawing.Size(97, 20)
		Me.cboYMfrom.TabIndex = 0
		'
		'cboYMto
		'
		Me.cboYMto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
		Me.cboYMto.Location = New System.Drawing.Point(464, 225)
		Me.cboYMto.Name = "cboYMto"
		Me.cboYMto.Size = New System.Drawing.Size(97, 20)
		Me.cboYMto.TabIndex = 1
		'
		'Label2
		'
		Me.Label2.BackColor = System.Drawing.SystemColors.Control
		Me.Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label2.Location = New System.Drawing.Point(447, 229)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(17, 9)
		Me.Label2.TabIndex = 16
		Me.Label2.Text = "～"
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_001.Location = New System.Drawing.Point(211, 229)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(121, 12)
		Me.Label1_001.TabIndex = 15
		Me.Label1_001.Text = "集計年月"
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
		Me.Label1_030.TabIndex = 5
		Me.Label1_030.Text = "ID：KK04"
		'
		'imgPoint
		'
		Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPoint.Location = New System.Drawing.Point(12, 80)
		Me.imgPoint.Name = "imgPoint"
		Me.imgPoint.Size = New System.Drawing.Size(12, 12)
		Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgPoint.TabIndex = 17
		Me.imgPoint.TabStop = False
		'
		'lblMes_000
		'
		Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(321, 21)
		Me.lblMes_000.TabIndex = 2
		Me.lblMes_000.Text = "処理対象年月を指定し、印刷ボタンを押してください。"
		'
		'Label4
		'
		Me.Label4.AutoSize = True
		Me.Label4.BackColor = System.Drawing.SystemColors.Control
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.ForeColor = System.Drawing.Color.Black
		Me.Label4.Location = New System.Drawing.Point(4, 56)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(162, 16)
		Me.Label4.TabIndex = 4
		Me.Label4.Text = "【月次営業成績管理】"
		'
		'frmKK04
		'
		Me.AcceptButton = Me.cmdPriSui
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(792, 573)
		Me.Controls.Add(Me.imgHonda)
		Me.Controls.Add(Me.cmdPriSei)
		Me.Controls.Add(Me.cmdPriSui)
		Me.Controls.Add(Me.cmdMenuBack)
		Me.Controls.Add(Me.imgHCopy)
		Me.Controls.Add(Me.cboYMfrom)
		Me.Controls.Add(Me.cboYMto)
		Me.Controls.Add(Me.Label2)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label1_030)
		Me.Controls.Add(Me.imgPoint)
		Me.Controls.Add(Me.lblMes_000)
		Me.Controls.Add(Me.Label4)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.Name = "frmKK04"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "実績管理 - 月次営業成績管理"
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
		Me.imgHonda.ResumeLayout(False)
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
