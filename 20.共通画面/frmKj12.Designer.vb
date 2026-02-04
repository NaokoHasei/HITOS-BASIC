<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKj12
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
		' MODIFIED tada
		'Me.imText = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(imText_000, imText_001, imText_002, imText_003)
		Me.lblHihon = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblHihon_001, lblHihon_000, lblHihon_002)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000, Label1_001, Label1_011, Label1_010, Label1_003)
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

	' MODIFIED tada
	'Public imText As CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)
	Public lblHihon As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdInsert As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
	' MODIFIED tada start
	Public WithEvents imText_000 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imText_001 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imText_002 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imText_003 As GrapeCity.Win.Editors.GcTextBox
	' MODIFIED tada end
	Public WithEvents lblHihon_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblHihon_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblHihon_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKj12))
		Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
		Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdInsert = New CodeArchitects.VB6Library.VB6SSCommand
		Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.imText_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.imText_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.imText_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.imText_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.lblHihon_001 = New CodeArchitects.VB6Library.VB6Label
		Me.lblHihon_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.lblHihon_002 = New CodeArchitects.VB6Library.VB6Label
		Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
		Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imText_000, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imText_001, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imText_002, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imText_003, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'imgHonda
		'
		Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
		Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgHonda.Location = New System.Drawing.Point(0, 0)
		Me.imgHonda.Name = "imgHonda"
		Me.imgHonda.Size = New System.Drawing.Size(365, 51)
		Me.imgHonda.TabIndex = 5
		Me.imgHonda.TabStop = False
		'
		'cmdClose
		'
		Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
		Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdClose.Location = New System.Drawing.Point(238, 205)
		Me.cmdClose.Name = "cmdClose"
		Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdClose.Size = New System.Drawing.Size(76, 38)
		Me.cmdClose.TabIndex = 3
		Me.cmdClose.UseVisualStyleBackColor = False
		'
		'cmdInsert
		'
		Me.cmdInsert.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdInsert.BackColor = System.Drawing.SystemColors.Control
		Me.cmdInsert.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdInsert.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdInsert.Location = New System.Drawing.Point(137, 205)
		Me.cmdInsert.Name = "cmdInsert"
		Me.cmdInsert.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdInsert.Size = New System.Drawing.Size(76, 38)
		Me.cmdInsert.TabIndex = 2
		Me.cmdInsert.UseVisualStyleBackColor = False
		'
		'cmdHardCpy
		'
		Me.cmdHardCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdHardCpy.BackColor = System.Drawing.SystemColors.Control
		Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdHardCpy.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdHardCpy.Location = New System.Drawing.Point(334, 52)
		Me.cmdHardCpy.Name = "cmdHardCpy"
		Me.cmdHardCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
		Me.cmdHardCpy.TabIndex = 4
		Me.cmdHardCpy.TabStop = False
		Me.cmdHardCpy.UseVisualStyleBackColor = False
		'
		'imText_000
		'
		Me.imText_000.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.imText_000.DisabledBackColor = System.Drawing.Color.White
		Me.imText_000.Enabled = False
		Me.imText_000.Location = New System.Drawing.Point(112, 131)
		Me.imText_000.Name = "imText_000"
		Me.imText_000.SingleBorderColor = System.Drawing.Color.Black
		Me.imText_000.Size = New System.Drawing.Size(84, 18)
		Me.imText_000.TabIndex = 15
		'
		'imText_001
		'
		Me.imText_001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.imText_001.DisabledBackColor = System.Drawing.Color.White
		Me.imText_001.Enabled = False
		Me.imText_001.Location = New System.Drawing.Point(216, 131)
		Me.imText_001.Name = "imText_001"
		Me.imText_001.SingleBorderColor = System.Drawing.Color.Black
		Me.imText_001.Size = New System.Drawing.Size(84, 18)
		Me.imText_001.TabIndex = 16
		'
		'imText_002
		'
		Me.imText_002.DisabledBackColor = System.Drawing.Color.White
		Me.imText_002.Location = New System.Drawing.Point(112, 168)
		Me.imText_002.Name = "imText_002"
		Me.imText_002.SingleBorderColor = System.Drawing.Color.Black
		Me.imText_002.Size = New System.Drawing.Size(84, 18)
		Me.imText_002.TabIndex = 0
		'
		'imText_003
		'
		Me.imText_003.DisabledBackColor = System.Drawing.Color.White
		Me.imText_003.Location = New System.Drawing.Point(216, 168)
		Me.imText_003.Name = "imText_003"
		Me.imText_003.SingleBorderColor = System.Drawing.Color.Black
		Me.imText_003.Size = New System.Drawing.Size(84, 18)
		Me.imText_003.TabIndex = 1
		'
		'lblHihon_001
		'
		Me.lblHihon_001.BackColor = System.Drawing.SystemColors.Control
		Me.lblHihon_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblHihon_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblHihon_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lblHihon_001.Location = New System.Drawing.Point(200, 171)
		Me.lblHihon_001.Name = "lblHihon_001"
		Me.lblHihon_001.Size = New System.Drawing.Size(16, 12)
		Me.lblHihon_001.TabIndex = 14
		Me.lblHihon_001.Text = "－"
		'
		'lblHihon_000
		'
		Me.lblHihon_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblHihon_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblHihon_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblHihon_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lblHihon_000.Location = New System.Drawing.Point(200, 134)
		Me.lblHihon_000.Name = "lblHihon_000"
		Me.lblHihon_000.Size = New System.Drawing.Size(16, 12)
		Me.lblHihon_000.TabIndex = 17
		Me.lblHihon_000.Text = "－"
		'
		'Label1_000
		'
		Me.Label1_000.AutoSize = True
		Me.Label1_000.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_000.ForeColor = System.Drawing.Color.Black
		Me.Label1_000.Location = New System.Drawing.Point(56, 134)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(31, 13)
		Me.Label1_000.TabIndex = 13
		Me.Label1_000.Text = "現在"
		'
		'Label1_001
		'
		Me.Label1_001.AutoSize = True
		Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_001.ForeColor = System.Drawing.Color.Black
		Me.Label1_001.Location = New System.Drawing.Point(56, 171)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(43, 13)
		Me.Label1_001.TabIndex = 12
		Me.Label1_001.Text = "修正後"
		'
		'lblHihon_002
		'
		Me.lblHihon_002.BackColor = System.Drawing.SystemColors.Control
		Me.lblHihon_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblHihon_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblHihon_002.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lblHihon_002.Location = New System.Drawing.Point(200, 153)
		Me.lblHihon_002.Name = "lblHihon_002"
		Me.lblHihon_002.Size = New System.Drawing.Size(16, 12)
		Me.lblHihon_002.TabIndex = 11
		Me.lblHihon_002.Text = "↓"
		'
		'imgPoint
		'
		Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPoint.Location = New System.Drawing.Point(12, 80)
		Me.imgPoint.Name = "imgPoint"
		Me.imgPoint.Size = New System.Drawing.Size(12, 12)
		Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
		Me.imgPoint.TabIndex = 18
		Me.imgPoint.TabStop = False
		'
		'Label1_011
		'
		Me.Label1_011.AutoSize = True
		Me.Label1_011.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_011.ForeColor = System.Drawing.Color.Black
		Me.Label1_011.Location = New System.Drawing.Point(298, 56)
		Me.Label1_011.Name = "Label1_011"
		Me.Label1_011.Size = New System.Drawing.Size(31, 13)
		Me.Label1_011.TabIndex = 8
		Me.Label1_011.Text = "KJ12"
		'
		'Label1_010
		'
		Me.Label1_010.AutoSize = True
		Me.Label1_010.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_010.ForeColor = System.Drawing.Color.Black
		Me.Label1_010.Location = New System.Drawing.Point(280, 56)
		Me.Label1_010.Name = "Label1_010"
		Me.Label1_010.Size = New System.Drawing.Size(24, 13)
		Me.Label1_010.TabIndex = 7
		Me.Label1_010.Text = "ID："
		'
		'Label1_003
		'
		Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_003.Location = New System.Drawing.Point(25, 104)
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(313, 12)
		Me.Label1_003.TabIndex = 10
		Me.Label1_003.Text = "フレームナンバー"
		Me.Label1_003.TextAlign = System.Drawing.ContentAlignment.TopCenter
		'
		'lblMes_000
		'
		Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
		Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(277, 21)
		Me.lblMes_000.TabIndex = 9
		Me.lblMes_000.Text = "修正後のフレームナンバーを設定してください。"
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
		Me.Label4.Size = New System.Drawing.Size(186, 16)
		Me.Label4.TabIndex = 6
		Me.Label4.Text = "【フレームナンバー修正】"
		'
		'frmKj12
		'
		Me.AcceptButton = Me.cmdInsert
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.ClientSize = New System.Drawing.Size(359, 254)
		Me.Controls.Add(Me.imgHonda)
		Me.Controls.Add(Me.cmdClose)
		Me.Controls.Add(Me.cmdInsert)
		Me.Controls.Add(Me.cmdHardCpy)
		Me.Controls.Add(Me.imText_000)
		Me.Controls.Add(Me.imText_001)
		Me.Controls.Add(Me.imText_002)
		Me.Controls.Add(Me.imText_003)
		Me.Controls.Add(Me.lblHihon_001)
		Me.Controls.Add(Me.lblHihon_000)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.lblHihon_002)
		Me.Controls.Add(Me.imgPoint)
		Me.Controls.Add(Me.Label1_011)
		Me.Controls.Add(Me.Label1_010)
		Me.Controls.Add(Me.Label1_003)
		Me.Controls.Add(Me.lblMes_000)
		Me.Controls.Add(Me.Label4)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.MinButton = False
		Me.MinimizeBox = False
		Me.Name = "frmKj12"
		Me.ShowInTaskbar = False
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "保有車情報登録 - フレームナンバー修正"
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imText_000, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imText_001, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imText_002, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imText_003, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()
        Me.imText_000.ImeMode = Windows.Forms.ImeMode.Off
        Me.imText_000.MaxLength = 20
        Me.imText_000.AutoConvert = False
        Me.imText_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_000.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_001.ImeMode = Windows.Forms.ImeMode.Off
        Me.imText_001.MaxLength = 20
        Me.imText_001.AutoConvert = False
        Me.imText_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_001.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_002.ImeMode = Windows.Forms.ImeMode.Off
        Me.imText_002.MaxLength = 20
        Me.imText_002.AutoConvert = False
        Me.imText_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_002.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.imText_003.ImeMode = Windows.Forms.ImeMode.Off
        Me.imText_003.MaxLength = 20
        Me.imText_003.AutoConvert = False
        Me.imText_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imText_003.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both

	End Sub

#End Region


End Class
