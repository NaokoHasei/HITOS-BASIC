<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class SelectForm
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
		Me.btntbl = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CommandButton)(btntbl_001, btntbl_000)
		Me.lblnaiyo = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblnaiyo_001, lblnaiyo_000)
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

	Public btntbl As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CommandButton)
	Public lblnaiyo As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents btntbl_001 As CodeArchitects.VB6Library.VB6CommandButton
	Public WithEvents btntbl_000 As CodeArchitects.VB6Library.VB6CommandButton
	Public WithEvents lblnaiyo_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblnaiyo_000 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Me.btntbl_001 = New CodeArchitects.VB6Library.VB6CommandButton()
		Me.btntbl_000 = New CodeArchitects.VB6Library.VB6CommandButton()
		Me.lblnaiyo_001 = New CodeArchitects.VB6Library.VB6Label()
		Me.lblnaiyo_000 = New CodeArchitects.VB6Library.VB6Label()
		Me.SuspendLayout()
		'
		' btntbl_001
		'
		Me.btntbl_001.Name = "btntbl_001"
		Me.btntbl_001.Size = New System.Drawing.Size(169, 41)
		Me.btntbl_001.Location = New System.Drawing.Point(248, 72)
		Me.btntbl_001.Caption = "在庫情報"
		Me.btntbl_001.TabIndex = 3
		Me.btntbl_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.btntbl_001.BackColor = SystemColors.Control 
		Me.btntbl_001.ForeColor = SystemColors.ControlText 
		'
		' btntbl_000
		'
		Me.btntbl_000.Name = "btntbl_000"
		Me.btntbl_000.Size = New System.Drawing.Size(169, 41)
		Me.btntbl_000.Location = New System.Drawing.Point(32, 72)
		Me.btntbl_000.Caption = "商品情報"
		Me.btntbl_000.TabIndex = 2
		Me.btntbl_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.btntbl_000.BackColor = SystemColors.Control 
		Me.btntbl_000.ForeColor = SystemColors.ControlText 
		'
		' lblnaiyo_001
		'
		Me.lblnaiyo_001.Name = "lblnaiyo_001"
		Me.lblnaiyo_001.Size = New System.Drawing.Size(409, 17)
		Me.lblnaiyo_001.Location = New System.Drawing.Point(24, 32)
		Me.lblnaiyo_001.BackColor = FromOleColor6(CInt(&H00FFC0C0))
		Me.lblnaiyo_001.Caption = "商品情報・在庫情報のどちらを使用しますか？"
		Me.lblnaiyo_001.TabIndex = 1
		Me.lblnaiyo_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblnaiyo_001.AutoSize = False
		Me.lblnaiyo_001.ForeColor = SystemColors.ControlText 
		'
		' lblnaiyo_000
		'
		Me.lblnaiyo_000.Name = "lblnaiyo_000"
		Me.lblnaiyo_000.Size = New System.Drawing.Size(409, 17)
		Me.lblnaiyo_000.Location = New System.Drawing.Point(24, 16)
		Me.lblnaiyo_000.BackColor = FromOleColor6(CInt(&H00FFC0C0))
		Me.lblnaiyo_000.Caption = "商品情報の内容と、在庫情報の内容が一致しません。"
		Me.lblnaiyo_000.TabIndex = 0
		Me.lblnaiyo_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblnaiyo_000.AutoSize = False
		Me.lblnaiyo_000.ForeColor = SystemColors.ControlText 
		'
		' SelectForm
		'
		Me.Name = "SelectForm"
		Me.BackColor = FromOleColor6(CInt(&H00FFFFFF))
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.ControlBox = False
		Me.MaxButton = False
		Me.MinButton = False
		Me.ShowInTaskbar = False
		Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
		Me.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Location = New System.Drawing.Point(3, 3)
		Me.ClientSize = New System.Drawing.Size(450, 121)

		Me.Controls.Add(btntbl_001)
		Me.Controls.Add(btntbl_000)
		Me.Controls.Add(lblnaiyo_001)
		Me.Controls.Add(lblnaiyo_000)
		Me.ResumeLayout(False)
		Me.PerformLayout()
	End Sub

#End Region


End Class
