<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZZ00_InputPswd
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

	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents btnCancel As CodeArchitects.VB6Library.VB6CommandButton
	Public WithEvents btnOK As CodeArchitects.VB6Library.VB6CommandButton
	Public WithEvents txtPassword As CodeArchitects.VB6Library.VB6TextBox
	Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents SSCommand1 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents SSCommand2 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents lblMessage As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblPassword As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
 		Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmZZ00_InputPswd))
		Me.btnCancel = New CodeArchitects.VB6Library.VB6CommandButton()
		Me.btnOK = New CodeArchitects.VB6Library.VB6CommandButton()
		Me.txtPassword = New CodeArchitects.VB6Library.VB6TextBox()
		Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.SSCommand1 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.SSCommand2 = New CodeArchitects.VB6Library.VB6SSCommand()
		Me.lblMessage = New CodeArchitects.VB6Library.VB6Label()
		Me.lblPassword = New CodeArchitects.VB6Library.VB6Label()
		Me.SuspendLayout()
		'
		' btnCancel
		'
		Me.btnCancel.Name = "btnCancel"
		Me.btnCancel.Size = New System.Drawing.Size(65, 21)
		Me.btnCancel.Location = New System.Drawing.Point(136, 72)
		Me.btnCancel.Caption = "キャンセル"
		Me.btnCancel.TabIndex = 3
		Me.btnCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnCancel.BackColor = SystemColors.Control 
		Me.btnCancel.ForeColor = SystemColors.ControlText 
		'
		' btnOK
		'
		Me.btnOK.Name = "btnOK"
		Me.btnOK.Size = New System.Drawing.Size(65, 21)
		Me.btnOK.Location = New System.Drawing.Point(64, 72)
		Me.AcceptButton = Me.btnOK
		Me.btnOK.Caption = "OK"
		Me.btnOK.TabIndex = 2
		Me.btnOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnOK.BackColor = SystemColors.Control 
		Me.btnOK.ForeColor = SystemColors.ControlText 
		'
		' txtPassword
		'
		Me.txtPassword.Name = "txtPassword"
		Me.txtPassword.Size = New System.Drawing.Size(141, 18)
		Me.txtPassword.Location = New System.Drawing.Point(96, 40)
		Me.txtPassword.IMEMode = Windows.Forms.ImeMode.Disable
		Me.txtPassword.MaxLength = 8
		Me.txtPassword.PasswordChar_ = "*"
		Me.txtPassword.TabIndex = 0
		Me.txtPassword.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		'
		' btnHrdCpy
		'
		Me.btnHrdCpy.Name = "btnHrdCpy"
		Me.btnHrdCpy.Size = New System.Drawing.Size(25, 25)
		Me.btnHrdCpy.Location = New System.Drawing.Point(348, 52)
		Me.btnHrdCpy.TabIndex = 4
		Me.btnHrdCpy.Caption = "SSCommand1"
		Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnHrdCpy.BackColor = SystemColors.Control 
		Me.btnHrdCpy.ForeColor = SystemColors.ControlText 
		'
		' SSCommand1
		'
		Me.SSCommand1.Name = "SSCommand1"
		Me.SSCommand1.Size = New System.Drawing.Size(76, 38)
		Me.SSCommand1.Location = New System.Drawing.Point(172, 188)
		Me.SSCommand1.TabIndex = 5
		Me.SSCommand1.Caption = "SSCommand1"
		Me.SSCommand1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.SSCommand1.BackColor = SystemColors.Control 
		Me.SSCommand1.ForeColor = SystemColors.ControlText 
		'
		' SSCommand2
		'
		Me.SSCommand2.Name = "SSCommand2"
		Me.SSCommand2.Size = New System.Drawing.Size(76, 38)
		Me.SSCommand2.Location = New System.Drawing.Point(256, 188)
		Me.SSCommand2.TabIndex = 6
		Me.SSCommand2.Caption = "SSCommand1"
		Me.SSCommand2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.SSCommand2.BackColor = SystemColors.Control 
		Me.SSCommand2.ForeColor = SystemColors.ControlText 
		'
		' lblMessage
		'
		Me.lblMessage.Name = "lblMessage"
		Me.lblMessage.Size = New System.Drawing.Size(241, 25)
		Me.lblMessage.Location = New System.Drawing.Point(8, 8)
		Me.lblMessage.TabIndex = 7
		Me.lblMessage.Font = New System.Drawing.Font("Microsoft Sans Serif", 8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblMessage.AutoSize = False
		Me.lblMessage.BackColor = SystemColors.Control 
		Me.lblMessage.ForeColor = SystemColors.ControlText 
		'
		' lblPassword
		'
		Me.lblPassword.Name = "lblPassword"
		Me.lblPassword.Size = New System.Drawing.Size(116, 12)
		Me.lblPassword.Location = New System.Drawing.Point(24, 43)
		Me.lblPassword.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.lblPassword.Caption = "パスワード"
		Me.lblPassword.TabIndex = 1
		Me.lblPassword.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblPassword.AutoSize = False
		Me.lblPassword.BackColor = SystemColors.Control 
		Me.lblPassword.ForeColor = SystemColors.ControlText 
		'
		' frmZZ00_InputPswd
		'
		Me.Name = "frmZZ00_InputPswd"
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
		Me.Caption = "共通 － パスワード入力"
		Me.ControlBox = False
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.WhatsThisHelp = True
		Me.Location = New System.Drawing.Point(3, 22)
		Me.ClientSize = New System.Drawing.Size(261, 101)

		Me.Controls.Add(btnCancel)
		Me.Controls.Add(btnOK)
		Me.Controls.Add(txtPassword)
		Me.Controls.Add(btnHrdCpy)
		Me.Controls.Add(SSCommand1)
		Me.Controls.Add(SSCommand2)
		Me.Controls.Add(lblMessage)
		Me.Controls.Add(lblPassword)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
