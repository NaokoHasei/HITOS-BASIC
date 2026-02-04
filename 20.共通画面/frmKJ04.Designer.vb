<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ04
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_011, Label1_010, Label1_003)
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
	Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
	' MODIFIED tada
	Public WithEvents txtSptnNm As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdInsert As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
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
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmKJ04))
		Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox()
		' MODIFIED tada
		Me.txtSptnNm = New GrapeCity.Win.Editors.GcTextBox()
		Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.cmdInsert = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.imgPoint = New CodeArchitects.VB6Library.VB6Image()
		Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label()
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
		' MODIFIED tada start
        Me.txtSptnNm.DisabledBackColor = System.Drawing.Color.White
        Me.txtSptnNm.SingleBorderColor = System.Drawing.Color.Black
		' MODIFIED tada end
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtSptnNm, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		' imgHonda
		'
		Me.imgHonda.Name = "imgHonda"
		Me.imgHonda.Size = New System.Drawing.Size(365, 51)
		Me.imgHonda.Location = New System.Drawing.Point(0, 0)
		Me.imgHonda.BackColor = SystemColors.Window 
		Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHonda.TabIndex = 3
		Me.imgHonda.TabStop = False
		Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHonda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.imgHonda.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
		'
		' txtSptnNm
		'
		Me.txtSptnNm.Name = "txtSptnNm"
		Me.txtSptnNm.Size = New System.Drawing.Size(316, 18)
		Me.txtSptnNm.Location = New System.Drawing.Point(23, 147)
		Me.txtSptnNm.TabIndex = 0
		' MODIFIED tada
		'Me.txtSptnNm.OcxState = CType(resources.GetObject("txtSptnNm.OcxState"), System.Windows.Forms.AxHost.State)
		'
		' cmdClose
		'
		Me.cmdClose.Name = "cmdClose"
		Me.cmdClose.Size = New System.Drawing.Size(76, 38)
		Me.cmdClose.Location = New System.Drawing.Point(238, 205)
		Me.cmdClose.TabIndex = 2
		Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdClose.BackColor = SystemColors.Control 
		Me.cmdClose.ForeColor = SystemColors.ControlText 
		'
		' cmdInsert
		'
		Me.cmdInsert.Name = "cmdInsert"
		Me.cmdInsert.Size = New System.Drawing.Size(76, 38)
		Me.cmdInsert.Location = New System.Drawing.Point(137, 205)
		Me.AcceptButton = Me.cmdInsert
		Me.cmdInsert.TabIndex = 1
		Me.cmdInsert.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdInsert.BackColor = SystemColors.Control 
		Me.cmdInsert.ForeColor = SystemColors.ControlText 
		'
		' cmdHardCpy
		'
		Me.cmdHardCpy.Name = "cmdHardCpy"
		Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
		Me.cmdHardCpy.Location = New System.Drawing.Point(334, 52)
		Me.cmdHardCpy.TabIndex = 4
		Me.cmdHardCpy.TabStop = False
		Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdHardCpy.BackColor = SystemColors.Control 
		Me.cmdHardCpy.ForeColor = SystemColors.ControlText 
		'
		' imgPoint
		'
		Me.imgPoint.Name = "imgPoint"
		Me.imgPoint.Size = New System.Drawing.Size(12, 12)
		Me.imgPoint.Location = New System.Drawing.Point(12, 80)
		Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPoint.Stretch = False
		'
		' Label1_011
		'
		Me.Label1_011.Name = "Label1_011"
		Me.Label1_011.Size = New System.Drawing.Size(26, 12)
		Me.Label1_011.Location = New System.Drawing.Point(298, 56)
		Me.Label1_011.AutoSize = True
		Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_011.Caption = "KJ04"
		Me.Label1_011.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_011.TabIndex = 7
		Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_011.BackColor = SystemColors.Control 
		'
		' Label1_010
		'
		Me.Label1_010.Name = "Label1_010"
		Me.Label1_010.Size = New System.Drawing.Size(21, 12)
		Me.Label1_010.Location = New System.Drawing.Point(280, 56)
		Me.Label1_010.AutoSize = True
		Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_010.Caption = "ID："
		Me.Label1_010.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_010.TabIndex = 6
		Me.Label1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_010.BackColor = SystemColors.Control 
		'
		' Label1_003
		'
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(313, 12)
		Me.Label1_003.Location = New System.Drawing.Point(25, 126)
		Me.Label1_003.Alignment = CodeArchitects.VB6Library.VBRUN.AlignmentConstants.vbCenter
		Me.Label1_003.BackColor = FromOleColor6(CInt(&H00FFC0C0))
		Me.Label1_003.Caption = "パターン名"
		Me.Label1_003.TabIndex = 9
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.AutoSize = False
		Me.Label1_003.ForeColor = SystemColors.ControlText 
		'
		' lblMes_000
		'
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(277, 21)
		Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Caption = "パターン名を設定してください。"
		Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H00800000))
		Me.lblMes_000.TabIndex = 8
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.AutoSize = False
		Me.lblMes_000.BackColor = SystemColors.Control 
		'
		' Label4
		'
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(147, 16)
		Me.Label4.Location = New System.Drawing.Point(4, 56)
		Me.Label4.AutoSize = True
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Caption = "【検索パターン登録】"
		Me.Label4.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label4.TabIndex = 5
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.BackColor = SystemColors.Control 
		'
		' frmKJ04
		'
		Me.Name = "frmKJ04"
		Me.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.Caption = "お客様情報検索 - 検索パターン登録"
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.Location = New System.Drawing.Point(4, 23)
		Me.ClientSize = New System.Drawing.Size(359, 254)

		Me.Controls.Add(imgHonda)
		Me.Controls.Add(txtSptnNm)
		Me.Controls.Add(cmdClose)
		Me.Controls.Add(cmdInsert)
		Me.Controls.Add(cmdHardCpy)
		Me.Controls.Add(imgPoint)
		Me.Controls.Add(Label1_011)
		Me.Controls.Add(Label1_010)
		Me.Controls.Add(Label1_003)
		Me.Controls.Add(lblMes_000)
		Me.Controls.Add(Label4)
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtSptnNm, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()
        Me.txtSptnNm.ImeMode = Windows.Forms.ImeMode.Hiragana
        Me.txtSptnNm.MaxLength = 70
        Me.txtSptnNm.AutoConvert = True
        Me.txtSptnNm.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtSptnNm.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
    End Sub

#End Region


End Class
