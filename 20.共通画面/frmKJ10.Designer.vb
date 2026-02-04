<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ10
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
		Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_031, Label1_030)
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

	Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents lstFileNM As CodeArchitects.VB6Library.VB6ListBox
	Public WithEvents cmdJikko As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmKJ10))
		Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox()
		Me.lstFileNM = New CodeArchitects.VB6Library.VB6ListBox()
		Me.cmdJikko = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
		Me.imgPochi = New CodeArchitects.VB6Library.VB6Image()
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label()
		CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		' imgHondalogo
		'
		Me.imgHondalogo.Name = "imgHondalogo"
		Me.imgHondalogo.Size = New System.Drawing.Size(500, 50)
		Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
		Me.imgHondalogo.BackColor = SystemColors.Window 
		Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHondalogo.TabIndex = 3
		Me.imgHondalogo.TabStop = False
		Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHondalogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.imgHondalogo.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
		'
		' lstFileNM
		'
		Me.lstFileNM.Name = "lstFileNM"
		Me.lstFileNM.Size = New System.Drawing.Size(265, 172)
		Me.lstFileNM.Location = New System.Drawing.Point(112, 104)
		Me.lstFileNM.TabIndex = 0
		Me.lstFileNM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		'
		' cmdJikko
		'
		Me.cmdJikko.Name = "cmdJikko"
		Me.cmdJikko.Size = New System.Drawing.Size(76, 38)
		Me.cmdJikko.Location = New System.Drawing.Point(290, 296)
		Me.AcceptButton = Me.cmdJikko
		Me.cmdJikko.TabIndex = 1
		Me.cmdJikko.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdJikko.BackColor = SystemColors.Control 
		Me.cmdJikko.ForeColor = SystemColors.ControlText 
		'
		' cmdClose
		'
		Me.cmdClose.Name = "cmdClose"
		Me.cmdClose.Size = New System.Drawing.Size(76, 38)
		Me.cmdClose.Location = New System.Drawing.Point(379, 296)
		Me.cmdClose.TabIndex = 2
		Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdClose.BackColor = SystemColors.Control 
		Me.cmdClose.ForeColor = SystemColors.ControlText 
		'
		' img_HdCopyIco
		'
		Me.img_HdCopyIco.Name = "img_HdCopyIco"
		Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 18)
		Me.img_HdCopyIco.Location = New System.Drawing.Point(470, 52)
		Me.img_HdCopyIco.TabIndex = 4
		Me.img_HdCopyIco.TabStop = False
		Me.img_HdCopyIco.Caption = "SSCommand1"
		Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.img_HdCopyIco.BackColor = SystemColors.Control 
		Me.img_HdCopyIco.ForeColor = SystemColors.ControlText 
		'
		' Label4
		'
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(144, 16)
		Me.Label4.Location = New System.Drawing.Point(4, 56)
		Me.Label4.AutoSize = True
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Caption = "【印刷ファイル選択】"
		Me.Label4.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label4.TabIndex = 5
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.BackColor = SystemColors.Control 
		'
		' imgPochi
		'
		Me.imgPochi.Name = "imgPochi"
		Me.imgPochi.Size = New System.Drawing.Size(12, 12)
		Me.imgPochi.Location = New System.Drawing.Point(12, 80)
		Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgPochi.Stretch = False
		'
		' lblMes_000
		'
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
		Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Caption = "印刷するファイルを選択して下さい。"
		Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H00800000))
		Me.lblMes_000.TabIndex = 8
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.AutoSize = False
		Me.lblMes_000.BackColor = SystemColors.Control 
		'
		' Label1_031
		'
		Me.Label1_031.Name = "Label1_031"
		Me.Label1_031.Size = New System.Drawing.Size(26, 12)
		Me.Label1_031.Location = New System.Drawing.Point(440, 56)
		Me.Label1_031.AutoSize = True
		Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_031.Caption = "KJ10"
		Me.Label1_031.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_031.TabIndex = 7
		Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_031.BackColor = SystemColors.Control 
		'
		' Label1_030
		'
		Me.Label1_030.Name = "Label1_030"
		Me.Label1_030.Size = New System.Drawing.Size(21, 12)
		Me.Label1_030.Location = New System.Drawing.Point(424, 56)
		Me.Label1_030.AutoSize = True
		Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_030.Caption = "ID："
		Me.Label1_030.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_030.TabIndex = 6
		Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_030.BackColor = SystemColors.Control 
		'
		' frmKJ10
		'
		Me.Name = "frmKJ10"
		Me.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.Caption = "お客様情報 - 印刷ファイル選択"
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.Location = New System.Drawing.Point(4, 23)
		Me.ClientSize = New System.Drawing.Size(493, 357)

		Me.Controls.Add(imgHondalogo)
		Me.Controls.Add(lstFileNM)
		Me.Controls.Add(cmdJikko)
		Me.Controls.Add(cmdClose)
		Me.Controls.Add(img_HdCopyIco)
		Me.Controls.Add(Label4)
		Me.Controls.Add(imgPochi)
		Me.Controls.Add(lblMes_000)
		Me.Controls.Add(Label1_031)
		Me.Controls.Add(Label1_030)
		CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
