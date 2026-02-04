<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSH08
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
	Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imtPtnNM As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cmdRegist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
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
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmSH08))
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox()
        Me.imtPtnNM = New GrapeCity.Win.Editors.GcTextBox()
        Me.cmdRegist = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image()
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label()
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtPtnNM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' imgHondalogo
        '
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(365, 51)
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.BackColor = SystemColors.Menu
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.TabIndex = 9
        Me.imgHondalogo.TabStop = False
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.imgHondalogo.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        '
        ' imtPtnNM
        '
        Me.imtPtnNM.Name = "imtPtnNM"
        Me.imtPtnNM.Size = New System.Drawing.Size(313, 21)
        Me.imtPtnNM.Location = New System.Drawing.Point(24, 144)
        Me.imtPtnNM.TabIndex = 1
        'Me.imtPtnNM.OcxState = CType(resources.GetObject("imtPtnNM.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' cmdRegist
        '
        Me.cmdRegist.Name = "cmdRegist"
        Me.cmdRegist.Size = New System.Drawing.Size(76, 38)
        Me.cmdRegist.Location = New System.Drawing.Point(168, 208)
        Me.AcceptButton = Me.cmdRegist
        Me.cmdRegist.TabIndex = 3
        Me.cmdRegist.TabStop = False
        Me.cmdRegist.Caption = "パターン登録"
        Me.cmdRegist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRegist.BackColor = SystemColors.Control
        Me.cmdRegist.ForeColor = SystemColors.ControlText
        '
        ' cmdClose
        '
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.Location = New System.Drawing.Point(264, 208)
        Me.cmdClose.TabIndex = 2
        Me.cmdClose.TabStop = False
        Me.cmdClose.Caption = "閉じる"
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.BackColor = SystemColors.Control
        Me.cmdClose.ForeColor = SystemColors.ControlText
        '
        ' cmdHrdCpy
        '
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.Location = New System.Drawing.Point(336, 52)
        Me.cmdHrdCpy.TabIndex = 0
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.BackColor = SystemColors.Control
        Me.cmdHrdCpy.ForeColor = SystemColors.ControlText
        '
        ' imgPoint
        '
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Stretch = False
        '
        ' Label1_011
        '
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(27, 12)
        Me.Label1_011.Location = New System.Drawing.Point(304, 56)
        Me.Label1_011.AutoSize = True
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Caption = "SH08"
        Me.Label1_011.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_011.TabIndex = 8
        Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.Label1_010.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_010.TabIndex = 7
        Me.Label1_010.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_010.BackColor = SystemColors.Control
        '
        ' Label1_003
        '
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(313, 12)
        Me.Label1_003.Location = New System.Drawing.Point(24, 124)
        Me.Label1_003.Alignment = CodeArchitects.VB6Library.VBRUN.AlignmentConstants.vbCenter
        Me.Label1_003.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_003.Caption = "パターン名"
        Me.Label1_003.TabIndex = 6
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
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
        Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H800000))
        Me.lblMes_000.TabIndex = 5
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.AutoSize = False
        Me.lblMes_000.BackColor = SystemColors.Control
        '
        ' Label4
        '
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(182, 16)
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.AutoSize = True
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Caption = "【製品商談パターン登録】"
        Me.Label4.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label4.TabIndex = 4
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.BackColor = SystemColors.Control
        '
        ' frmSH08
        '
        Me.Name = "frmSH08"
        Me.BackColor = FromOleColor6(CInt(&HFFFFFF))
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.Caption = "製品商談 - 製品商談パターン登録"
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaxButton = False
        Me.MinButton = False
        Me.ShowInTaskbar = False
        Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
        Me.Location = New System.Drawing.Point(4, 23)
        Me.ClientSize = New System.Drawing.Size(359, 254)

        Me.Controls.Add(imgHondalogo)
        Me.Controls.Add(imtPtnNM)
        Me.Controls.Add(cmdRegist)
        Me.Controls.Add(cmdClose)
        Me.Controls.Add(cmdHrdCpy)
        Me.Controls.Add(imgPoint)
        Me.Controls.Add(Label1_011)
        Me.Controls.Add(Label1_010)
        Me.Controls.Add(Label1_003)
        Me.Controls.Add(lblMes_000)
        Me.Controls.Add(Label4)
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtPtnNM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
		Me.PerformLayout()

		Me.imtPtnNM.ImeMode = Windows.Forms.ImeMode.Hiragana
		Me.imtPtnNM.MaxLength = 70
		Me.imtPtnNM.AutoConvert = True
		Me.imtPtnNM.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
		Me.imtPtnNM.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both

    End Sub

#End Region


End Class
