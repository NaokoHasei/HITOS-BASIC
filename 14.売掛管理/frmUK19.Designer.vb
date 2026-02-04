<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK19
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_000, Label1_002, Label1_030, Label1_031)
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

	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents chkDtlPrint As CodeArchitects.VB6Library.VB6CheckBox
	Public WithEvents lstSeikyu As CodeArchitects.VB6Library.VB6ListBox
	Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents cmdDelete As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdSeikyusyo As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgItem As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK19))
		Me.chkDtlPrint = New CodeArchitects.VB6Library.VB6CheckBox
		Me.lstSeikyu = New CodeArchitects.VB6Library.VB6ListBox
		Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
		Me.cmdDelete = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdSeikyusyo = New CodeArchitects.VB6Library.VB6SSCommand
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
		Me.imgItem = New CodeArchitects.VB6Library.VB6Image
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'chkDtlPrint
		'
		Me.chkDtlPrint.BackColor = System.Drawing.Color.White
		Me.chkDtlPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.chkDtlPrint.ForeColor = System.Drawing.SystemColors.ControlText
		Me.chkDtlPrint.Location = New System.Drawing.Point(30, 280)
		Me.chkDtlPrint.Name = "chkDtlPrint"
		Me.chkDtlPrint.Size = New System.Drawing.Size(15, 17)
		Me.chkDtlPrint.TabIndex = 12
		Me.chkDtlPrint.UseVisualStyleBackColor = False
		'
		'lstSeikyu
		'
		Me.lstSeikyu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lstSeikyu.ItemDataValues = resources.GetString("lstSeikyu.ItemDataValues")
		Me.lstSeikyu.Location = New System.Drawing.Point(32, 126)
		Me.lstSeikyu.Name = "lstSeikyu"
		Me.lstSeikyu.Size = New System.Drawing.Size(342, 147)
		Me.lstSeikyu.TabIndex = 7
		'
		'imgLogo
		'
		Me.imgLogo.BackColor = System.Drawing.SystemColors.Window
		Me.imgLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgLogo.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgLogo.Location = New System.Drawing.Point(0, 0)
		Me.imgLogo.Name = "imgLogo"
		Me.imgLogo.Size = New System.Drawing.Size(800, 51)
		Me.imgLogo.TabIndex = 1
		Me.imgLogo.TabStop = False
		'
		'cmdDelete
		'
		Me.cmdDelete.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdDelete.BackColor = System.Drawing.SystemColors.Control
		Me.cmdDelete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdDelete.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdDelete.Location = New System.Drawing.Point(130, 300)
		Me.cmdDelete.Name = "cmdDelete"
		Me.cmdDelete.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdDelete.Size = New System.Drawing.Size(76, 38)
		Me.cmdDelete.TabIndex = 0
		Me.cmdDelete.TabStop = False
		Me.cmdDelete.Text = "削除"
		Me.cmdDelete.UseVisualStyleBackColor = False
		'
		'cmdHardCopy
		'
		Me.cmdHardCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdHardCopy.BackColor = System.Drawing.SystemColors.Control
		Me.cmdHardCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdHardCopy.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdHardCopy.Location = New System.Drawing.Point(380, 52)
		Me.cmdHardCopy.Name = "cmdHardCopy"
		Me.cmdHardCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdHardCopy.Size = New System.Drawing.Size(22, 22)
		Me.cmdHardCopy.TabIndex = 2
		Me.cmdHardCopy.TabStop = False
		Me.ToolTip1.SetToolTip(Me.cmdHardCopy, "表示中の画面を印刷します。")
		Me.cmdHardCopy.UseVisualStyleBackColor = False
		'
		'cmdClose
		'
		Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
		Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdClose.Location = New System.Drawing.Point(298, 300)
		Me.cmdClose.Name = "cmdClose"
		Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdClose.Size = New System.Drawing.Size(76, 38)
		Me.cmdClose.TabIndex = 8
		Me.cmdClose.TabStop = False
		Me.cmdClose.Text = "閉じる"
		Me.ToolTip1.SetToolTip(Me.cmdClose, "自賠責情報を登録・印刷します。")
		Me.cmdClose.UseVisualStyleBackColor = False
		'
		'cmdSeikyusyo
		'
		Me.cmdSeikyusyo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdSeikyusyo.BackColor = System.Drawing.SystemColors.Control
		Me.cmdSeikyusyo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdSeikyusyo.ForeColor = System.Drawing.Color.White
		Me.cmdSeikyusyo.Location = New System.Drawing.Point(30, 300)
		Me.cmdSeikyusyo.Name = "cmdSeikyusyo"
		Me.cmdSeikyusyo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdSeikyusyo.Size = New System.Drawing.Size(76, 38)
		Me.cmdSeikyusyo.TabIndex = 9
		Me.cmdSeikyusyo.TabStop = False
		Me.cmdSeikyusyo.Text = "　請求書　  印刷"
		Me.ToolTip1.SetToolTip(Me.cmdSeikyusyo, "自賠責情報を登録・印刷します。")
		Me.cmdSeikyusyo.UseVisualStyleBackColor = False
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_001.Location = New System.Drawing.Point(48, 282)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(116, 12)
		Me.Label1_001.TabIndex = 13
		Me.Label1_001.Text = "詳細印刷"
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(144, 112)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(132, 12)
		Me.Label1_000.TabIndex = 11
		Me.Label1_000.Text = "請求期間"
		'
		'Label1_002
		'
		Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_002.Location = New System.Drawing.Point(34, 112)
		Me.Label1_002.Name = "Label1_002"
		Me.Label1_002.Size = New System.Drawing.Size(132, 12)
		Me.Label1_002.TabIndex = 10
		Me.Label1_002.Text = "請求書番号"
		'
		'lblMes_000
		'
		Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_000.Location = New System.Drawing.Point(30, 80)
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(291, 19)
		Me.lblMes_000.TabIndex = 6
		Me.lblMes_000.Text = "印刷／削除を行う請求書を選択してください。"
		'
		'Label1_030
		'
		Me.Label1_030.AutoSize = True
		Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_030.ForeColor = System.Drawing.Color.Black
		Me.Label1_030.Location = New System.Drawing.Point(317, 56)
		Me.Label1_030.Name = "Label1_030"
		Me.Label1_030.Size = New System.Drawing.Size(24, 13)
		Me.Label1_030.TabIndex = 5
		Me.Label1_030.Text = "ID："
		'
		'Label1_031
		'
		Me.Label1_031.AutoSize = True
		Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_031.ForeColor = System.Drawing.Color.Black
		Me.Label1_031.Location = New System.Drawing.Point(340, 56)
		Me.Label1_031.Name = "Label1_031"
		Me.Label1_031.Size = New System.Drawing.Size(34, 13)
		Me.Label1_031.TabIndex = 4
		Me.Label1_031.Text = "UK19"
		'
		'imgItem
		'
		Me.imgItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgItem.Location = New System.Drawing.Point(12, 81)
		Me.imgItem.Name = "imgItem"
		Me.imgItem.Size = New System.Drawing.Size(12, 12)
		Me.imgItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgItem.TabIndex = 14
		Me.imgItem.TabStop = False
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
		Me.Label4.Size = New System.Drawing.Size(111, 16)
		Me.Label4.TabIndex = 3
		Me.Label4.Text = "【請求書選択】"
		'
		'frmUK19
		'
		Me.AcceptButton = Me.cmdSeikyusyo
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(403, 345)
		Me.Controls.Add(Me.chkDtlPrint)
		Me.Controls.Add(Me.lstSeikyu)
		Me.Controls.Add(Me.imgLogo)
		Me.Controls.Add(Me.cmdDelete)
		Me.Controls.Add(Me.cmdHardCopy)
		Me.Controls.Add(Me.cmdClose)
		Me.Controls.Add(Me.cmdSeikyusyo)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_002)
		Me.Controls.Add(Me.lblMes_000)
		Me.Controls.Add(Me.Label1_030)
		Me.Controls.Add(Me.Label1_031)
		Me.Controls.Add(Me.imgItem)
		Me.Controls.Add(Me.Label4)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(278, 218)
		Me.MaxButton = False
		Me.MinButton = False
		Me.MinimizeBox = False
		Me.Name = "frmUK19"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "売掛管理 - 請求書選択"
		CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub

#End Region


End Class
