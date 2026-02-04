<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class CapTureFrm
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
	Public WithEvents Picture1 As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents MenuStrip1 As CodeArchitects.VB6Library.VB6MainMenu
	Public WithEvents MyPopMe As CodeArchitects.VB6Library.VB6Menu
	Public WithEvents menEnd As CodeArchitects.VB6Library.VB6Menu
	Public WithEvents menClose As CodeArchitects.VB6Library.VB6Menu

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CapTureFrm))
        Me.Picture1 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.MenuStrip1 = New CodeArchitects.VB6Library.VB6MainMenu
        Me.MyPopMe = New CodeArchitects.VB6Library.VB6Menu
        Me.menEnd = New CodeArchitects.VB6Library.VB6Menu
        Me.menClose = New CodeArchitects.VB6Library.VB6Menu
        CType(Me.Picture1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Picture1
        '
        Me.Picture1.AutoRedraw = True
        Me.Picture1.AutoSize = True
        Me.Picture1.BackColor = System.Drawing.SystemColors.Control
        Me.Picture1.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.Picture1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Picture1.Location = New System.Drawing.Point(8, 32)
        Me.Picture1.Name = "Picture1"
        Me.Picture1.Size = New System.Drawing.Size(113, 65)
        Me.Picture1.TabIndex = 0
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MyPopMe})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(130, 24)
        Me.MenuStrip1.TabIndex = 1
        '
        'MyPopMe
        '
        Me.MyPopMe.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menEnd, Me.menClose})
        Me.MyPopMe.Name = "MyPopMe"
        Me.MyPopMe.Size = New System.Drawing.Size(59, 20)
        Me.MyPopMe.Text = "Mymenu"
        Me.MyPopMe.Visible = False
        '
        'menEnd
        '
        Me.menEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menEnd.Name = "menEnd"
        Me.menEnd.Size = New System.Drawing.Size(98, 22)
        Me.menEnd.Text = "終了"
        '
        'menClose
        '
        Me.menClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.menClose.Name = "menClose"
        Me.menClose.Size = New System.Drawing.Size(98, 22)
        Me.menClose.Text = "戻る"
        '
        'CapTureFrm
        '
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(130, 107)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.Picture1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(3, 22)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "CapTureFrm"
        Me.Opacity = 0
        Me.Text = "ハードコピー"
        CType(Me.Picture1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
