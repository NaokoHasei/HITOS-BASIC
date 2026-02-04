<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSH04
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_008, Label1_000, Label1_003, Label1_002, Label1_031, Label1_030, Label1_001, Label1_004, Label1_005, Label1_006, Label1_007)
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
    Public WithEvents imNum1 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imNum2 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum3 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum4 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imNum5 As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberSignDisplayField5 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField5 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSH04))
        Me.imNum1 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imNum2 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNum3 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNum4 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imNum5 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.imNum1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imNum5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imNum1
        '
        Me.imNum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNum1.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum1.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imNum1.Enabled = False
        Me.imNum1.Fields.DecimalPart.MaxDigits = 0
        Me.imNum1.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum1.Fields.IntegerPart.MaxDigits = 10
        Me.imNum1.Fields.IntegerPart.MinDigits = 1
        Me.imNum1.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum1.Location = New System.Drawing.Point(360, 124)
        Me.imNum1.Name = "imNum1"
        Me.GcShortcut1.SetShortcuts(Me.imNum1, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum1, Object), CType(Me.imNum1, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum1.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum1.Size = New System.Drawing.Size(89, 17)
        Me.imNum1.Spin.AllowSpin = False
        Me.imNum1.TabIndex = 15
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Menu
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 12
        Me.imgHondalogo.TabStop = False
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(496, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 13
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClose.BackColor = System.Drawing.SystemColors.Control
        Me.btnClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnClose.Location = New System.Drawing.Point(432, 320)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClose.Size = New System.Drawing.Size(76, 38)
        Me.btnClose.TabIndex = 14
        Me.btnClose.TabStop = False
        Me.btnClose.Text = "閉じる"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'imNum2
        '
        Me.imNum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNum2.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum2.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imNum2.Enabled = False
        Me.imNum2.Fields.DecimalPart.MaxDigits = 0
        Me.imNum2.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum2.Fields.IntegerPart.MaxDigits = 10
        Me.imNum2.Fields.IntegerPart.MinDigits = 1
        Me.imNum2.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum2.Location = New System.Drawing.Point(360, 156)
        Me.imNum2.Name = "imNum2"
        Me.GcShortcut1.SetShortcuts(Me.imNum2, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum2, Object), CType(Me.imNum2, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum2.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum2.Size = New System.Drawing.Size(89, 17)
        Me.imNum2.Spin.AllowSpin = False
        Me.imNum2.TabIndex = 17
        '
        'imNum3
        '
        Me.imNum3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNum3.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum3.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imNum3.Enabled = False
        Me.imNum3.Fields.DecimalPart.MaxDigits = 0
        Me.imNum3.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum3.Fields.IntegerPart.MaxDigits = 10
        Me.imNum3.Fields.IntegerPart.MinDigits = 1
        Me.imNum3.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum3.Location = New System.Drawing.Point(360, 188)
        Me.imNum3.Name = "imNum3"
        Me.GcShortcut1.SetShortcuts(Me.imNum3, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum3, Object), CType(Me.imNum3, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum3.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum3.Size = New System.Drawing.Size(89, 17)
        Me.imNum3.Spin.AllowSpin = False
        Me.imNum3.TabIndex = 18
        '
        'imNum4
        '
        Me.imNum4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNum4.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum4.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imNum4.Enabled = False
        Me.imNum4.Fields.DecimalPart.MaxDigits = 0
        Me.imNum4.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum4.Fields.IntegerPart.MaxDigits = 10
        Me.imNum4.Fields.IntegerPart.MinDigits = 1
        Me.imNum4.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum4.Location = New System.Drawing.Point(360, 219)
        Me.imNum4.Name = "imNum4"
        Me.GcShortcut1.SetShortcuts(Me.imNum4, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum4, Object), CType(Me.imNum4, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum4.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum4.Size = New System.Drawing.Size(89, 17)
        Me.imNum4.Spin.AllowSpin = False
        Me.imNum4.TabIndex = 19
        '
        'imNum5
        '
        Me.imNum5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imNum5.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum5.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imNum5.Enabled = False
        Me.imNum5.Fields.DecimalPart.MaxDigits = 0
        Me.imNum5.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 3, 0}
        Me.imNum5.Fields.IntegerPart.MaxDigits = 10
        Me.imNum5.Fields.IntegerPart.MinDigits = 1
        Me.imNum5.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imNum5.Location = New System.Drawing.Point(360, 268)
        Me.imNum5.Name = "imNum5"
        Me.GcShortcut1.SetShortcuts(Me.imNum5, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imNum5, Object), CType(Me.imNum5, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imNum5.SingleBorderColor = System.Drawing.Color.Black
        Me.imNum5.Size = New System.Drawing.Size(89, 17)
        Me.imNum5.Spin.AllowSpin = False
        Me.imNum5.TabIndex = 20
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 21
        Me.imgPoint.TabStop = False
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(80, 216)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(275, 12)
        Me.Label1_008.TabIndex = 16
        Me.Label1_008.Text = "調整額"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 16)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "【粗利確認】"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(80, 184)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(275, 12)
        Me.Label1_000.TabIndex = 10
        Me.Label1_000.Text = "手数料粗利"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(80, 152)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(275, 12)
        Me.Label1_003.TabIndex = 9
        Me.Label1_003.Text = "付属品粗利"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(80, 120)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(275, 12)
        Me.Label1_002.TabIndex = 8
        Me.Label1_002.Text = "製品粗利"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(153, 13)
        Me.lblMes_000.TabIndex = 7
        Me.lblMes_000.Text = "粗利を確認してください。"
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(464, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(34, 13)
        Me.Label1_031.TabIndex = 6
        Me.Label1_031.Text = "SH04"
        '
        'Label1_030
        '
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.Color.Black
        Me.Label1_030.Location = New System.Drawing.Point(440, 56)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(24, 13)
        Me.Label1_030.TabIndex = 5
        Me.Label1_030.Text = "ID："
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(80, 264)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(275, 12)
        Me.Label1_001.TabIndex = 4
        Me.Label1_001.Text = "粗利額"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(80, 132)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(275, 12)
        Me.Label1_004.TabIndex = 3
        Me.Label1_004.Text = "（製品売上額-製品原価-値引き）"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(80, 164)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(275, 12)
        Me.Label1_005.TabIndex = 2
        Me.Label1_005.Text = "（付属品売上額-付属品原価）"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(80, 196)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(275, 12)
        Me.Label1_006.TabIndex = 1
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(72, 280)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(275, 12)
        Me.Label1_007.TabIndex = 0
        Me.Label1_007.Text = "（製品粗利益+付属品粗利+手数料粗利+調整額）"
        '
        'Line1
        '
        Me.Line1.BorderWidth = CType(2, Short)
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 960.0!
        Me.Line1.X2 = 6960.0!
        Me.Line1.Y1 = 3720.0!
        Me.Line1.Y2 = 3720.0!
        '
        'frmSH04
        '
        Me.AcceptButton = Me.btnClose
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(525, 373)
        Me.Controls.Add(Me.imNum1)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.imNum2)
        Me.Controls.Add(Me.imNum3)
        Me.Controls.Add(Me.imNum4)
        Me.Controls.Add(Me.imNum5)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_007)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmSH04"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "製品商談 － 粗利確認"
        CType(Me.imNum1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imNum5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
