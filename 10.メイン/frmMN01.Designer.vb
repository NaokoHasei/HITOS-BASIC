<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmMN01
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
		'Me.txtData = New CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)(txtData_000, txtData_001)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000, Label1_001)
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

	'Public txtData As CodeArchitects.VB6Library.VB6ControlArray(Of TEXT60_WPOCX.VB6imText)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents imgHondaLogo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents txtData_000 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents btnExec As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnEnd As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents txtData_001 As GrapeCity.Win.Editors.GcMask
	Public WithEvents lblAplID As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Title As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container
		Dim MaskPatternField1 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMN01))
		Me.imgHondaLogo = New CodeArchitects.VB6Library.VB6PictureBox
		Me.txtData_000 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
		Me.btnExec = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnEnd = New CodeArchitects.VB6Library.VB6SSCommand
		Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
		Me.txtData_001 = New GrapeCity.Win.Editors.GcMask(Me.components)
		Me.lblAplID = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.lbl_Title = New CodeArchitects.VB6Library.VB6Label
		Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
		CType(Me.imgHondaLogo, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtData_000, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtData_001, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'imgHondaLogo
		'
		Me.imgHondaLogo.BackColor = System.Drawing.SystemColors.Window
		Me.imgHondaLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHondaLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHondaLogo.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgHondaLogo.Location = New System.Drawing.Point(0, 0)
		Me.imgHondaLogo.Name = "imgHondaLogo"
		Me.imgHondaLogo.Size = New System.Drawing.Size(380, 51)
		Me.imgHondaLogo.TabIndex = 2
		'
		'txtData_000
		'
		Me.txtData_000.DisabledBackColor = System.Drawing.Color.White
		Me.txtData_000.ImeMode = System.Windows.Forms.ImeMode.NoControl
		Me.txtData_000.Location = New System.Drawing.Point(176, 108)
		Me.txtData_000.MaxLength = 8
		Me.txtData_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
		Me.txtData_000.Name = "txtData_000"
		Me.txtData_000.SingleBorderColor = System.Drawing.Color.Black
		Me.txtData_000.Size = New System.Drawing.Size(157, 18)
		Me.txtData_000.TabIndex = 0
		'
		'btnExec
		'
		Me.btnExec.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnExec.BackColor = System.Drawing.SystemColors.Control
		Me.btnExec.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnExec.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnExec.Location = New System.Drawing.Point(172, 188)
		Me.btnExec.Name = "btnExec"
		Me.btnExec.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnExec.Size = New System.Drawing.Size(76, 38)
		Me.btnExec.TabIndex = 8
		Me.btnExec.TabStop = False
		Me.btnExec.Text = "SSCommand1"
		Me.btnExec.UseVisualStyleBackColor = False
		'
		'btnEnd
		'
		Me.btnEnd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnEnd.BackColor = System.Drawing.SystemColors.Control
		Me.btnEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnEnd.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnEnd.Location = New System.Drawing.Point(256, 188)
		Me.btnEnd.Name = "btnEnd"
		Me.btnEnd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnEnd.Size = New System.Drawing.Size(76, 38)
		Me.btnEnd.TabIndex = 9
		Me.btnEnd.TabStop = False
		Me.btnEnd.Text = "SSCommand1"
		Me.btnEnd.UseVisualStyleBackColor = False
		'
		'btnHrdCpy
		'
		Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
		Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
		Me.btnHrdCpy.Location = New System.Drawing.Point(348, 52)
		Me.btnHrdCpy.Name = "btnHrdCpy"
		Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
		Me.btnHrdCpy.Size = New System.Drawing.Size(25, 25)
		Me.btnHrdCpy.TabIndex = 3
		Me.btnHrdCpy.TabStop = False
		Me.btnHrdCpy.Text = "SSCommand1"
		Me.btnHrdCpy.UseVisualStyleBackColor = False
		'
		'txtData_001
		'
		Me.txtData_001.DisabledBackColor = System.Drawing.Color.White
		MaskPatternField1.MaxLength = 8
		MaskPatternField1.MinLength = 0
		MaskPatternField1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		MaskPatternField1.PromptChar = Global.Microsoft.VisualBasic.ChrW(32)
		Me.txtData_001.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField1})
		Me.txtData_001.ImeMode = System.Windows.Forms.ImeMode.Disable
		Me.txtData_001.Location = New System.Drawing.Point(176, 132)
		Me.txtData_001.Name = "txtData_001"
		Me.txtData_001.PromptChar = Global.Microsoft.VisualBasic.ChrW(32)
		Me.txtData_001.SingleBorderColor = System.Drawing.Color.Black
		Me.txtData_001.Size = New System.Drawing.Size(157, 18)
		Me.txtData_001.TabIndex = 1
		'
		'lblAplID
		'
		Me.lblAplID.AutoSize = True
		Me.lblAplID.BackColor = System.Drawing.SystemColors.Control
		Me.lblAplID.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblAplID.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblAplID.ForeColor = System.Drawing.Color.Black
		Me.lblAplID.Location = New System.Drawing.Point(288, 56)
		Me.lblAplID.Name = "lblAplID"
		Me.lblAplID.Size = New System.Drawing.Size(53, 13)
		Me.lblAplID.TabIndex = 4
		Me.lblAplID.Text = "ID：MN01"
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(56, 108)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(116, 12)
		Me.Label1_000.TabIndex = 6
		Me.Label1_000.Text = "ログインＩＤ"
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_001.Location = New System.Drawing.Point(56, 132)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(116, 12)
		Me.Label1_001.TabIndex = 7
		Me.Label1_001.Text = "パスワード"
		'
		'lbl_Title
		'
		Me.lbl_Title.AutoSize = True
		Me.lbl_Title.BackColor = System.Drawing.SystemColors.Control
		Me.lbl_Title.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_Title.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_Title.ForeColor = System.Drawing.Color.Black
		Me.lbl_Title.Location = New System.Drawing.Point(8, 60)
		Me.lbl_Title.Name = "lbl_Title"
		Me.lbl_Title.Size = New System.Drawing.Size(86, 16)
		Me.lbl_Title.TabIndex = 5
		Me.lbl_Title.Text = "【ログイン】"
		'
		'frmMN01
		'
		Me.AcceptButton = Me.btnExec
		Me.BackColor = System.Drawing.Color.White
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.ClientSize = New System.Drawing.Size(373, 235)
		Me.Controls.Add(Me.imgHondaLogo)
		Me.Controls.Add(Me.txtData_000)
		Me.Controls.Add(Me.btnExec)
		Me.Controls.Add(Me.btnEnd)
		Me.Controls.Add(Me.btnHrdCpy)
		Me.Controls.Add(Me.txtData_001)
		Me.Controls.Add(Me.lblAplID)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.lbl_Title)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.Name = "frmMN01"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "ログイン"
		CType(Me.imgHondaLogo, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtData_000, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtData_001, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()

	End Sub
	Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
