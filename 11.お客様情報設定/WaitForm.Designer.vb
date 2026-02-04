<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class WaitForm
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_000)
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
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
    Public WithEvents Image1 As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WaitForm))
        Me.Image1 = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.Image1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Image1
        '
        Me.Image1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Image1.Image = CType(resources.GetObject("Image1.Image"), System.Drawing.Image)
        Me.Image1.Location = New System.Drawing.Point(16, 16)
        Me.Image1.Name = "Image1"
        Me.Image1.Size = New System.Drawing.Size(32, 32)
        Me.Image1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.Image1.TabIndex = 0
        Me.Image1.TabStop = False
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(64, 40)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(185, 17)
        Me.Label1_001.TabIndex = 1
        Me.Label1_001.Text = "しばらくお待ちください"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(64, 16)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(217, 17)
        Me.Label1_000.TabIndex = 0
        Me.Label1_000.Text = "プログラムを起動しています"
        '
        'Timer1
        '
        '
        'WaitForm
        '
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(277, 76)
        Me.ControlBox = False
        Me.Controls.Add(Me.Image1)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_000)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "WaitForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.Image1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

#End Region


End Class
