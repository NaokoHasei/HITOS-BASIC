<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZZ00_AdrSearch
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_030, Label1_031)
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
	Public WithEvents lstResult As CodeArchitects.VB6Library.VB6ListBox
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmZZ00_AdrSearch))
		Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox()
		Me.lstResult = New CodeArchitects.VB6Library.VB6ListBox()
		Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label()
		Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label()
		Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
		Me.imgLogo = New CodeArchitects.VB6Library.VB6Image()
		Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		' imgHonda
		'
		Me.imgHonda.Name = "imgHonda"
		Me.imgHonda.Size = New System.Drawing.Size(633, 51)
		Me.imgHonda.Location = New System.Drawing.Point(0, 0)
		Me.imgHonda.BackColor = SystemColors.Window 
		Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgHonda.TabIndex = 5
		Me.imgHonda.TabStop = False
		Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgHonda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
		Me.imgHonda.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
		'
		' lstResult
		'
		Me.lstResult.Name = "lstResult"
		Me.lstResult.Size = New System.Drawing.Size(409, 160)
		Me.lstResult.Location = New System.Drawing.Point(16, 104)
		Me.lstResult.TabIndex = 0
		Me.lstResult.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		'
		' cmdClose
		'
		Me.cmdClose.Name = "cmdClose"
		Me.cmdClose.Size = New System.Drawing.Size(76, 36)
		Me.cmdClose.Location = New System.Drawing.Point(360, 280)
		Me.cmdClose.TabIndex = 3
		Me.cmdClose.BackColor = SystemColors.ActiveCaptionText 
		Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdClose.ForeColor = SystemColors.ControlText 
		'
		' cmdSelect
		'
		Me.cmdSelect.Name = "cmdSelect"
		Me.cmdSelect.Size = New System.Drawing.Size(76, 36)
		Me.cmdSelect.Location = New System.Drawing.Point(272, 280)
		Me.AcceptButton = Me.cmdSelect
		Me.cmdSelect.TabIndex = 4
		Me.cmdSelect.BackColor = SystemColors.ActiveCaptionText 
		Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdSelect.ForeColor = SystemColors.ControlText 
		'
		' cmdHardCpy
		'
		Me.cmdHardCpy.Name = "cmdHardCpy"
		Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
		Me.cmdHardCpy.Location = New System.Drawing.Point(424, 64)
		Me.cmdHardCpy.TabIndex = 8
		Me.cmdHardCpy.TabStop = False
		Me.ToolTip1.SetToolTip(Me.cmdHardCpy, "表示中の画面を印刷します。")
		Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdHardCpy.BackColor = SystemColors.Control 
		Me.cmdHardCpy.ForeColor = SystemColors.ControlText 
		'
		' Label1_030
		'
		Me.Label1_030.Name = "Label1_030"
		Me.Label1_030.Size = New System.Drawing.Size(21, 12)
		Me.Label1_030.Location = New System.Drawing.Point(376, 68)
		Me.Label1_030.AutoSize = True
		Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_030.Caption = "ID："
		Me.Label1_030.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_030.TabIndex = 1
		Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_030.BackColor = SystemColors.Control 
		'
		' Label1_031
		'
		Me.Label1_031.Name = "Label1_031"
		Me.Label1_031.Size = New System.Drawing.Size(26, 12)
		Me.Label1_031.Location = New System.Drawing.Point(392, 68)
		Me.Label1_031.AutoSize = True
		Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_031.Caption = "KJ11"
		Me.Label1_031.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label1_031.TabIndex = 2
		Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_031.BackColor = SystemColors.Control 
		'
		' lblMes_000
		'
		Me.lblMes_000.Name = "lblMes_000"
		Me.lblMes_000.Size = New System.Drawing.Size(449, 21)
		Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
		Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblMes_000.Caption = "表示する住所を選択して下さい。"
		Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H00800000))
		Me.lblMes_000.TabIndex = 7
		Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblMes_000.AutoSize = False
		Me.lblMes_000.BackColor = SystemColors.Control 
		'
		' imgLogo
		'
		Me.imgLogo.Name = "imgLogo"
		Me.imgLogo.Size = New System.Drawing.Size(12, 12)
		Me.imgLogo.Location = New System.Drawing.Point(12, 80)
		Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgLogo.Stretch = False
		'
		' Label4
		'
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(120, 16)
		Me.Label4.Location = New System.Drawing.Point(4, 56)
		Me.Label4.AutoSize = True
		Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label4.Caption = "【住所選択画面】"
		Me.Label4.ForeColor = FromOleColor6(CInt(&H00000000))
		Me.Label4.TabIndex = 6
		Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label4.BackColor = SystemColors.Control 
		'
		' frmZZ00_AdrSearch
		'
		Me.Name = "frmZZ00_AdrSearch"
		Me.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.Caption = "住所一覧"
		Me.Icon = Nothing
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpOwner
		Me.Location = New System.Drawing.Point(3, 22)
		Me.ClientSize = New System.Drawing.Size(452, 330)

		Me.Controls.Add(imgHonda)
		Me.Controls.Add(lstResult)
		Me.Controls.Add(cmdClose)
		Me.Controls.Add(cmdSelect)
		Me.Controls.Add(cmdHardCpy)
		Me.Controls.Add(Label1_030)
		Me.Controls.Add(Label1_031)
		Me.Controls.Add(lblMes_000)
		Me.Controls.Add(imgLogo)
		Me.Controls.Add(Label4)
		CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
