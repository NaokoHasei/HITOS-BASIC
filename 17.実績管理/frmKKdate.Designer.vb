<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKKdate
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_002, Label1_003, Label1_000)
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
	Public WithEvents imgExclamation As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imMskNengetu As GrapeCity.Win.Editors.GcMask
    Public WithEvents cmdCancel As CodeArchitects.VB6Library.VB6CommandButton
    Public WithEvents cmdOK As CodeArchitects.VB6Library.VB6CommandButton
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDateName As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container
		Dim MaskPatternField1 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim MaskPatternField2 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim MaskPatternField3 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim MaskPatternField4 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim MaskLiteralField1 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
		Dim MaskPatternField5 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Dim MaskPatternField6 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
		Me.imgExclamation = New CodeArchitects.VB6Library.VB6PictureBox
		Me.imMskNengetu = New GrapeCity.Win.Editors.GcMask(Me.components)
		Me.cmdCancel = New CodeArchitects.VB6Library.VB6CommandButton
		Me.cmdOK = New CodeArchitects.VB6Library.VB6CommandButton
		Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
		Me.lblDateName = New CodeArchitects.VB6Library.VB6Label
		Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
		Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer
		Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape
		CType(Me.imgExclamation, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.imMskNengetu, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'imgExclamation
		'
		Me.imgExclamation.BackColor = System.Drawing.Color.White
		Me.imgExclamation.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
		Me.imgExclamation.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.imgExclamation.ForeColor = System.Drawing.SystemColors.ControlText
		Me.imgExclamation.Location = New System.Drawing.Point(16, 72)
		Me.imgExclamation.Name = "imgExclamation"
		Me.imgExclamation.Size = New System.Drawing.Size(40, 43)
		Me.imgExclamation.TabIndex = 5
		Me.imgExclamation.TabStop = False
		'
		'imMskNengetu
		'
		Me.imMskNengetu.DisabledBackColor = System.Drawing.Color.White
		MaskPatternField1.MaxLength = 1
		MaskPatternField1.Pattern = "\D"
		MaskPatternField2.MaxLength = 1
		MaskPatternField2.Pattern = "\D"
		MaskPatternField3.MaxLength = 1
		MaskPatternField3.Pattern = "\D"
		MaskPatternField4.MaxLength = 1
		MaskPatternField4.Pattern = "\D"
		MaskLiteralField1.Text = "/"
		MaskPatternField5.MaxLength = 1
		MaskPatternField5.Pattern = "\D"
		MaskPatternField6.MaxLength = 1
		MaskPatternField6.Pattern = "\D"
		Me.imMskNengetu.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField1, MaskPatternField2, MaskPatternField3, MaskPatternField4, MaskLiteralField1, MaskPatternField5, MaskPatternField6})
		Me.imMskNengetu.ImeMode = System.Windows.Forms.ImeMode.NoControl
		Me.imMskNengetu.Location = New System.Drawing.Point(175, 128)
		Me.imMskNengetu.Name = "imMskNengetu"
		Me.imMskNengetu.SingleBorderColor = System.Drawing.Color.Black
		Me.imMskNengetu.Size = New System.Drawing.Size(55, 19)
		Me.imMskNengetu.TabIndex = 1
		'
		'cmdCancel
		'
		Me.cmdCancel.BackColor = System.Drawing.SystemColors.Control
		Me.cmdCancel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdCancel.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdCancel.Location = New System.Drawing.Point(209, 159)
		Me.cmdCancel.Name = "cmdCancel"
		Me.cmdCancel.Size = New System.Drawing.Size(65, 17)
		Me.cmdCancel.TabIndex = 2
		Me.cmdCancel.TabStop = False
		Me.cmdCancel.Text = "キャンセル"
		Me.cmdCancel.UseVisualStyleBackColor = False
		'
		'cmdOK
		'
		Me.cmdOK.BackColor = System.Drawing.SystemColors.Control
		Me.cmdOK.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.cmdOK.ForeColor = System.Drawing.SystemColors.ControlText
		Me.cmdOK.Location = New System.Drawing.Point(39, 159)
		Me.cmdOK.Name = "cmdOK"
		Me.cmdOK.Size = New System.Drawing.Size(65, 17)
		Me.cmdOK.TabIndex = 0
		Me.cmdOK.TabStop = False
		Me.cmdOK.Text = "OK"
		Me.cmdOK.UseVisualStyleBackColor = False
		'
		'Label1_001
		'
		Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_001.ForeColor = System.Drawing.Color.Red
		Me.Label1_001.Location = New System.Drawing.Point(64, 64)
		Me.Label1_001.Name = "Label1_001"
		Me.Label1_001.Size = New System.Drawing.Size(233, 11)
		Me.Label1_001.TabIndex = 8
		Me.Label1_001.Text = "在庫又は売掛をセットアップする場合は、"
		'
		'Label1_002
		'
		Me.Label1_002.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_002.ForeColor = System.Drawing.Color.Red
		Me.Label1_002.Location = New System.Drawing.Point(64, 80)
		Me.Label1_002.Name = "Label1_002"
		Me.Label1_002.Size = New System.Drawing.Size(233, 11)
		Me.Label1_002.TabIndex = 7
		Me.Label1_002.Text = "操作マニュアルを必ず確認してから"
		'
		'Label1_003
		'
		Me.Label1_003.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_003.ForeColor = System.Drawing.Color.Red
		Me.Label1_003.Location = New System.Drawing.Point(64, 96)
		Me.Label1_003.Name = "Label1_003"
		Me.Label1_003.Size = New System.Drawing.Size(233, 11)
		Me.Label1_003.TabIndex = 6
		Me.Label1_003.Text = "管理年月をセットしてください。"
		'
		'lblDateName
		'
		Me.lblDateName.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
		Me.lblDateName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.lblDateName.ForeColor = System.Drawing.SystemColors.ControlText
		Me.lblDateName.Location = New System.Drawing.Point(82, 131)
		Me.lblDateName.Name = "lblDateName"
		Me.lblDateName.Size = New System.Drawing.Size(85, 12)
		Me.lblDateName.TabIndex = 4
		Me.lblDateName.Text = "管理年月"
		'
		'Label1_000
		'
		Me.Label1_000.BackColor = System.Drawing.SystemColors.Control
		Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
		Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
		Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
		Me.Label1_000.Location = New System.Drawing.Point(66, 20)
		Me.Label1_000.Name = "Label1_000"
		Me.Label1_000.Size = New System.Drawing.Size(193, 27)
		Me.Label1_000.TabIndex = 3
		Me.Label1_000.Text = "管理年月が指定されていません。管理年月を登録してください。"
		Me.Label1_000.TextAlign = System.Drawing.ContentAlignment.TopCenter
		'
		'ShapeContainer1
		'
		Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
		Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
		Me.ShapeContainer1.Name = "ShapeContainer1"
		Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1})
		Me.ShapeContainer1.Size = New System.Drawing.Size(318, 192)
		Me.ShapeContainer1.TabIndex = 9
		Me.ShapeContainer1.TabStop = False
		'
		'RectangleShape1
		'
		Me.RectangleShape1.BorderWidth = 2
		Me.RectangleShape1.Location = New System.Drawing.Point(0, 0)
		Me.RectangleShape1.Name = "RectangleShape1"
		Me.RectangleShape1.Size = New System.Drawing.Size(317, 191)
		'
		'frmKKdate
		'
		Me.AcceptButton = Me.cmdOK
		Me.AutoRedraw = True
		Me.BackColor = System.Drawing.SystemColors.Window
		Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
		Me.ClientSize = New System.Drawing.Size(318, 192)
		Me.ControlBox = False
		Me.Controls.Add(Me.imgExclamation)
		Me.Controls.Add(Me.imMskNengetu)
		Me.Controls.Add(Me.cmdCancel)
		Me.Controls.Add(Me.cmdOK)
		Me.Controls.Add(Me.Label1_001)
		Me.Controls.Add(Me.Label1_002)
		Me.Controls.Add(Me.Label1_003)
		Me.Controls.Add(Me.lblDateName)
		Me.Controls.Add(Me.Label1_000)
		Me.Controls.Add(Me.ShapeContainer1)
		Me.Location = New System.Drawing.Point(4, 23)
		Me.MaxButton = False
		Me.MinButton = False
		Me.MinimizeBox = False
		Me.Name = "frmKKdate"
		Me.ShowInTaskbar = False
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		CType(Me.imgExclamation, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.imMskNengetu, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
	Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape

#End Region


End Class
