<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmInfo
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
		Me.lbl_Info1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Info1_000, lbl_Info1_001)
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

	Public lbl_Info1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents ProgressBar1 As CodeArchitects.VB6Library.VB6ProgressBar
	Public WithEvents Timer1 As CodeArchitects.VB6Library.VB6Timer
	Public WithEvents lbl_Info1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Info1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Info As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmInfo))
		Me.ProgressBar1 = New CodeArchitects.VB6Library.VB6ProgressBar()
		Me.Timer1 = New CodeArchitects.VB6Library.VB6Timer(components)
		Me.lbl_Info1_000 = New CodeArchitects.VB6Library.VB6Label()
		Me.lbl_Info1_001 = New CodeArchitects.VB6Library.VB6Label()
		Me.lbl_Info = New CodeArchitects.VB6Library.VB6Label()
		Me.SuspendLayout()
		'
		' ProgressBar1
		'
		Me.ProgressBar1.Name = "ProgressBar1"
		Me.ProgressBar1.Size = New System.Drawing.Size(297, 17)
		Me.ProgressBar1.Location = New System.Drawing.Point(8, 88)
		Me.ProgressBar1.TabIndex = 3
		Me.ProgressBar1.Visible = False
		Me.ProgressBar1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		'
		' Timer1
		'
		Me.Timer1.Name = "Timer1"
		Me.Timer1.ParentForm = Me
		Me.Timer1.Name6 = "Timer1"
		Me.Timer1.Interval = 0
		'
		' lbl_Info1_000
		'
		Me.lbl_Info1_000.Name = "lbl_Info1_000"
		Me.lbl_Info1_000.Size = New System.Drawing.Size(310, 25)
		Me.lbl_Info1_000.Location = New System.Drawing.Point(0, 21)
		Me.lbl_Info1_000.Alignment = CodeArchitects.VB6Library.VBRUN.AlignmentConstants.vbCenter
		Me.lbl_Info1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_Info1_000.TabIndex = 1
		Me.lbl_Info1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_Info1_000.AutoSize = False
		Me.lbl_Info1_000.BackColor = SystemColors.Control 
		Me.lbl_Info1_000.ForeColor = SystemColors.ControlText 
		'
		' lbl_Info1_001
		'
		Me.lbl_Info1_001.Name = "lbl_Info1_001"
		Me.lbl_Info1_001.Size = New System.Drawing.Size(310, 22)
		Me.lbl_Info1_001.Location = New System.Drawing.Point(0, 56)
		Me.lbl_Info1_001.Alignment = CodeArchitects.VB6Library.VBRUN.AlignmentConstants.vbCenter
		Me.lbl_Info1_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
		Me.lbl_Info1_001.BackColor = SystemColors.Window 
		Me.lbl_Info1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_Info1_001.ForeColor = SystemColors.WindowText 
		Me.lbl_Info1_001.TabIndex = 2
		Me.lbl_Info1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lbl_Info1_001.AutoSize = False
		'
		' lbl_Info
		'
		Me.lbl_Info.Name = "lbl_Info"
		Me.lbl_Info.Size = New System.Drawing.Size(295, 71)
		Me.lbl_Info.Location = New System.Drawing.Point(7, 14)
		Me.lbl_Info.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.lbl_Info.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lbl_Info.TabIndex = 0
		Me.lbl_Info.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lbl_Info.AutoSize = False
		Me.lbl_Info.ForeColor = SystemColors.ControlText 
		'
		' frmInfo
		'
		Me.Name = "frmInfo"
		Me.AutoRedraw = True
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.Caption = "新商品情報取込"
		Me.ControlBox = False
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.Location = New System.Drawing.Point(4, 23)
		Me.ClientSize = New System.Drawing.Size(309, 117)

		Me.Controls.Add(ProgressBar1)
		Me.Controls.Add(lbl_Info1_000)
		Me.Controls.Add(lbl_Info1_001)
		Me.Controls.Add(lbl_Info)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
