<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class RegFrm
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
		Me.TxtInput = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)(TxtInput_001)
		Me.CmdBtn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(CmdBtn_000, CmdBtn_001)
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001)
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

	Public TxtInput As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6TextBox)
	Public CmdBtn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents TxtInput_001 As CodeArchitects.VB6Library.VB6TextBox
	Public WithEvents CmdBtn_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents CmdBtn_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(RegFrm))
		Me.TxtInput_001 = New CodeArchitects.VB6Library.VB6TextBox()
		Me.CmdBtn_000 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.CmdBtn_001 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label()
		Me.SuspendLayout()
		'
		' TxtInput_001
		'
		Me.TxtInput_001.Name = "TxtInput_001"
		Me.TxtInput_001.Size = New System.Drawing.Size(281, 18)
		Me.TxtInput_001.Location = New System.Drawing.Point(16, 24)
		Me.TxtInput_001.IMEMode = Windows.Forms.ImeMode.Disable
		Me.TxtInput_001.MaxLength = 40
		Me.TxtInput_001.TabIndex = 0
		Me.TxtInput_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		'
		' CmdBtn_000
		'
		Me.CmdBtn_000.Name = "CmdBtn_000"
		Me.CmdBtn_000.Size = New System.Drawing.Size(68, 22)
		Me.CmdBtn_000.Location = New System.Drawing.Point(144, 48)
		Me.CmdBtn_000.TabIndex = 2
		Me.CmdBtn_000.TabStop = False
		Me.CmdBtn_000.BackColor = Color.White 
		Me.CmdBtn_000.Caption = "登録"
		Me.CmdBtn_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdBtn_000.ForeColor = SystemColors.ControlText 
		'
		' CmdBtn_001
		'
		Me.CmdBtn_001.Name = "CmdBtn_001"
		Me.CmdBtn_001.Size = New System.Drawing.Size(68, 22)
		Me.CmdBtn_001.Location = New System.Drawing.Point(232, 48)
		Me.CmdBtn_001.TabIndex = 3
		Me.CmdBtn_001.TabStop = False
		Me.CmdBtn_001.BackColor = Color.White 
		Me.CmdBtn_001.Caption = "もどる"
		Me.CmdBtn_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdBtn_001.ForeColor = SystemColors.ControlText 
		'
		' Label1_001
		'
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(105, 17)
		Me.Label1_001.Location = New System.Drawing.Point(16, 8)
		Me.Label1_001.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.Label1_001.Caption = "ライセンスキー"
		Me.Label1_001.TabIndex = 1
		Me.Label1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Label1_001.AutoSize = False
		Me.Label1_001.ForeColor = SystemColors.ControlText 
		'
		' RegFrm
		'
		Me.Name = "RegFrm"
		Me.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.Caption = "H.I.T.O.S 販売管理　ライセンスキー登録"
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.Location = New System.Drawing.Point(4, 23)
		Me.ClientSize = New System.Drawing.Size(312, 81)

		Me.Controls.Add(TxtInput_001)
		Me.Controls.Add(CmdBtn_000)
		Me.Controls.Add(CmdBtn_001)
		Me.Controls.Add(Label1_001)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
