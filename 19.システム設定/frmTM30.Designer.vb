<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM30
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
		Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000, Label1_005, Label1_007, Label1_009, Label1_012, Label1_014, Label1_016, Label1_017, Label1_001, Label1_002, Label1_003, Label1_004, Label1_006, Label1_008, Label1_010, Label1_013, Label1_015, Label1_011)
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
	Public WithEvents txtGdsCd As CodeArchitects.VB6Library.VB6TextBox
	Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cboGdsTypeCd As System.Windows.Forms.ComboBox	'xDrop_WPOCX.VB6xDrop
	Public WithEvents cboMakerCd As System.Windows.Forms.ComboBox	'xDrop_WPOCX.VB6xDrop
	Public WithEvents cboStoreCtgCd As System.Windows.Forms.ComboBox	'xDrop_WPOCX.VB6xDrop
	Public WithEvents cboCatCtgCd As System.Windows.Forms.ComboBox	'xDrop_WPOCX.VB6xDrop
	Public WithEvents txtStdPrc As GrapeCity.Win.Editors.GcNumber
	Public WithEvents txtGdsTed As GrapeCity.Win.Editors.GcNumber
	Public WithEvents txtGdsFrmHed As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtHmModel As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtGdsYear As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtGdsType As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtGdsModel As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtGdsClr As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtHmType As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtHmHes As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtGdsEngHed As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents txtStdWsPrc As GrapeCity.Win.Editors.GcNumber
	Public WithEvents cmdRegist As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lblMes As CodeArchitects.VB6Library.VB6Label
	Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
	Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM30))
        Me.txtGdsCd = New CodeArchitects.VB6Library.VB6TextBox
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboGdsTypeCd = New System.Windows.Forms.ComboBox
        Me.cboMakerCd = New System.Windows.Forms.ComboBox
        Me.cboStoreCtgCd = New System.Windows.Forms.ComboBox
        Me.cboCatCtgCd = New System.Windows.Forms.ComboBox
        Me.txtStdPrc = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.txtGdsTed = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.txtGdsFrmHed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtHmModel = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsYear = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsType = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsModel = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsClr = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtHmType = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtHmHes = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtGdsEngHed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.txtStdWsPrc = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cmdRegist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStdPrc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsTed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsFrmHed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHmModel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsModel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsClr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHmType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtHmHes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtGdsEngHed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStdWsPrc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtGdsCd
        '
        Me.txtGdsCd.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.txtGdsCd.BackColor = System.Drawing.Color.White
        Me.txtGdsCd.Enabled = False
        Me.txtGdsCd.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.txtGdsCd.Location = New System.Drawing.Point(144, 96)
        Me.txtGdsCd.Name = "txtGdsCd"
        Me.txtGdsCd.Size = New System.Drawing.Size(41, 19)
        Me.txtGdsCd.TabIndex = 21
        Me.txtGdsCd.TabStop = False
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(800, 51)
        Me.img_Logo.TabIndex = 16
        Me.img_Logo.TabStop = False
        '
        'img_HdCopyIco
        '
        Me.img_HdCopyIco.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.BackColor = System.Drawing.SystemColors.Control
        Me.img_HdCopyIco.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_HdCopyIco.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_HdCopyIco.Location = New System.Drawing.Point(768, 52)
        Me.img_HdCopyIco.Name = "img_HdCopyIco"
        Me.img_HdCopyIco.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.img_HdCopyIco.Size = New System.Drawing.Size(22, 22)
        Me.img_HdCopyIco.TabIndex = 17
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'cboGdsTypeCd
        '
        Me.cboGdsTypeCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsTypeCd.Location = New System.Drawing.Point(296, 96)
        Me.cboGdsTypeCd.Name = "cboGdsTypeCd"
        Me.cboGdsTypeCd.Size = New System.Drawing.Size(89, 20)
        Me.cboGdsTypeCd.TabIndex = 0
        '
        'cboMakerCd
        '
        Me.cboMakerCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMakerCd.Location = New System.Drawing.Point(144, 120)
        Me.cboMakerCd.Name = "cboMakerCd"
        Me.cboMakerCd.Size = New System.Drawing.Size(241, 20)
        Me.cboMakerCd.TabIndex = 1
        '
        'cboStoreCtgCd
        '
        Me.cboStoreCtgCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStoreCtgCd.Location = New System.Drawing.Point(144, 168)
        Me.cboStoreCtgCd.Name = "cboStoreCtgCd"
        Me.cboStoreCtgCd.Size = New System.Drawing.Size(241, 20)
        Me.cboStoreCtgCd.TabIndex = 3
        '
        'cboCatCtgCd
        '
        Me.cboCatCtgCd.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatCtgCd.Location = New System.Drawing.Point(144, 144)
        Me.cboCatCtgCd.Name = "cboCatCtgCd"
        Me.cboCatCtgCd.Size = New System.Drawing.Size(241, 20)
        Me.cboCatCtgCd.TabIndex = 2
        '
        'txtStdPrc
        '
        Me.txtStdPrc.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {3, 3, 0}
        Me.txtStdPrc.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.txtStdPrc.DropDown.AllowDrop = False
        Me.txtStdPrc.Fields.DecimalPart.MaxDigits = 0
        Me.txtStdPrc.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.txtStdPrc.Fields.IntegerPart.MaxDigits = 8
        Me.txtStdPrc.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtStdPrc.Location = New System.Drawing.Point(552, 192)
        Me.txtStdPrc.Name = "txtStdPrc"
        Me.GcShortcut1.SetShortcuts(Me.txtStdPrc, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.txtStdPrc, Object), CType(Me.txtStdPrc, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.txtStdPrc.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStdPrc.Size = New System.Drawing.Size(137, 19)
        Me.txtStdPrc.Spin.AllowSpin = False
        Me.txtStdPrc.TabIndex = 14
        InvalidRange1.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.txtStdPrc).AddRange(New Object() {InvalidRange1})
        Me.txtStdPrc.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'txtGdsTed
        '
        Me.txtGdsTed.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {3, 0}
        Me.txtGdsTed.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.txtGdsTed.DropDown.AllowDrop = False
        Me.txtGdsTed.Fields.DecimalPart.MaxDigits = 0
        Me.txtGdsTed.Fields.IntegerPart.GroupSizes = New Integer() {3, 0}
        Me.txtGdsTed.Fields.IntegerPart.MaxDigits = 4
        Me.txtGdsTed.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtGdsTed.Location = New System.Drawing.Point(552, 168)
        Me.txtGdsTed.Name = "txtGdsTed"
        Me.GcShortcut1.SetShortcuts(Me.txtGdsTed, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.txtGdsTed, Object), CType(Me.txtGdsTed, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.txtGdsTed.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsTed.Size = New System.Drawing.Size(137, 19)
        Me.txtGdsTed.Spin.AllowSpin = False
        Me.txtGdsTed.TabIndex = 13
        InvalidRange2.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.txtGdsTed).AddRange(New Object() {InvalidRange2})
        '
        'txtGdsFrmHed
        '
        Me.txtGdsFrmHed.AutoConvert = False
        Me.txtGdsFrmHed.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsFrmHed.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsFrmHed.Location = New System.Drawing.Point(552, 120)
        Me.txtGdsFrmHed.MaxLength = 20
        Me.txtGdsFrmHed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsFrmHed.Name = "txtGdsFrmHed"
        Me.txtGdsFrmHed.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsFrmHed.Size = New System.Drawing.Size(137, 19)
        Me.txtGdsFrmHed.TabIndex = 11
        '
        'txtHmModel
        '
        Me.txtHmModel.DisabledBackColor = System.Drawing.Color.White
        Me.txtHmModel.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtHmModel.Location = New System.Drawing.Point(472, 96)
        Me.txtHmModel.MaxLength = 7
        Me.txtHmModel.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtHmModel.Name = "txtHmModel"
        Me.txtHmModel.SingleBorderColor = System.Drawing.Color.Black
        Me.txtHmModel.Size = New System.Drawing.Size(49, 19)
        Me.txtHmModel.TabIndex = 8
        '
        'txtGdsYear
        '
        Me.txtGdsYear.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsYear.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsYear.Location = New System.Drawing.Point(144, 264)
        Me.txtGdsYear.MaxLength = 8
        Me.txtGdsYear.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsYear.Name = "txtGdsYear"
        Me.txtGdsYear.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsYear.Size = New System.Drawing.Size(57, 19)
        Me.txtGdsYear.TabIndex = 7
        '
        'txtGdsType
        '
        Me.txtGdsType.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsType.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtGdsType.Location = New System.Drawing.Point(144, 216)
        Me.txtGdsType.MaxLength = 30
        Me.txtGdsType.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsType.Name = "txtGdsType"
        Me.txtGdsType.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsType.Size = New System.Drawing.Size(241, 19)
        Me.txtGdsType.TabIndex = 5
        '
        'txtGdsModel
        '
        Me.txtGdsModel.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsModel.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtGdsModel.Location = New System.Drawing.Point(144, 192)
        Me.txtGdsModel.MaxLength = 30
        Me.txtGdsModel.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsModel.Name = "txtGdsModel"
        Me.txtGdsModel.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsModel.Size = New System.Drawing.Size(241, 19)
        Me.txtGdsModel.TabIndex = 4
        '
        'txtGdsClr
        '
        Me.txtGdsClr.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsClr.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.txtGdsClr.Location = New System.Drawing.Point(144, 240)
        Me.txtGdsClr.MaxLength = 30
        Me.txtGdsClr.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsClr.Name = "txtGdsClr"
        Me.txtGdsClr.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsClr.Size = New System.Drawing.Size(241, 19)
        Me.txtGdsClr.TabIndex = 6
        '
        'txtHmType
        '
        Me.txtHmType.DisabledBackColor = System.Drawing.Color.White
        Me.txtHmType.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtHmType.Location = New System.Drawing.Point(600, 96)
        Me.txtHmType.MaxLength = 5
        Me.txtHmType.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtHmType.Name = "txtHmType"
        Me.txtHmType.SingleBorderColor = System.Drawing.Color.Black
        Me.txtHmType.Size = New System.Drawing.Size(49, 19)
        Me.txtHmType.TabIndex = 9
        '
        'txtHmHes
        '
        Me.txtHmHes.DisabledBackColor = System.Drawing.Color.White
        Me.txtHmHes.DropDown.AllowDrop = False
        Me.txtHmHes.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtHmHes.Location = New System.Drawing.Point(704, 96)
        Me.txtHmHes.MaxLength = 10
        Me.txtHmHes.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtHmHes.Name = "txtHmHes"
        Me.txtHmHes.SingleBorderColor = System.Drawing.Color.Black
        Me.txtHmHes.Size = New System.Drawing.Size(73, 19)
        Me.txtHmHes.TabIndex = 10
        '
        'txtGdsEngHed
        '
        Me.txtGdsEngHed.DisabledBackColor = System.Drawing.Color.White
        Me.txtGdsEngHed.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.txtGdsEngHed.Location = New System.Drawing.Point(552, 144)
        Me.txtGdsEngHed.MaxLength = 20
        Me.txtGdsEngHed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.txtGdsEngHed.Name = "txtGdsEngHed"
        Me.txtGdsEngHed.SingleBorderColor = System.Drawing.Color.Black
        Me.txtGdsEngHed.Size = New System.Drawing.Size(137, 19)
        Me.txtGdsEngHed.TabIndex = 12
        '
        'txtStdWsPrc
        '
        Me.txtStdWsPrc.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {3, 3, 0}
        Me.txtStdWsPrc.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.txtStdWsPrc.Fields.DecimalPart.MaxDigits = 0
        Me.txtStdWsPrc.Fields.IntegerPart.GroupSizes = New Integer() {3, 3, 0}
        Me.txtStdWsPrc.Fields.IntegerPart.MaxDigits = 8
        Me.txtStdWsPrc.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtStdWsPrc.Location = New System.Drawing.Point(552, 216)
        Me.txtStdWsPrc.Name = "txtStdWsPrc"
        Me.GcShortcut1.SetShortcuts(Me.txtStdWsPrc, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.txtStdWsPrc, Object), CType(Me.txtStdWsPrc, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.txtStdWsPrc.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStdWsPrc.Size = New System.Drawing.Size(137, 19)
        Me.txtStdWsPrc.Spin.AllowSpin = False
        Me.txtStdWsPrc.TabIndex = 15
        InvalidRange3.MaxValue = New Decimal(New Integer() {99999999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.txtStdWsPrc).AddRange(New Object() {InvalidRange3})
        '
        'cmdRegist
        '
        Me.cmdRegist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.BackColor = System.Drawing.SystemColors.Control
        Me.cmdRegist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRegist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdRegist.Location = New System.Drawing.Point(352, 296)
        Me.cmdRegist.Name = "cmdRegist"
        Me.cmdRegist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdRegist.Size = New System.Drawing.Size(76, 38)
        Me.cmdRegist.TabIndex = 40
        Me.cmdRegist.TabStop = False
        Me.cmdRegist.Text = "cmdRegist"
        Me.cmdRegist.UseVisualStyleBackColor = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(695, 296)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 41
        Me.cmdClose.TabStop = False
        Me.cmdClose.Text = "cmdClose"
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 100)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(122, 12)
        Me.Label1_000.TabIndex = 22
        Me.Label1_000.Text = "商品コード"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 124)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(122, 12)
        Me.Label1_005.TabIndex = 27
        Me.Label1_005.Text = "メーカー*"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 148)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(122, 12)
        Me.Label1_007.TabIndex = 29
        Me.Label1_007.Text = "カタログカテゴリ"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 172)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(122, 12)
        Me.Label1_009.TabIndex = 31
        Me.Label1_009.Text = "自店カテゴリ*"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(16, 196)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(122, 12)
        Me.Label1_012.TabIndex = 34
        Me.Label1_012.Text = "機種*"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(16, 220)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(122, 12)
        Me.Label1_014.TabIndex = 36
        Me.Label1_014.Text = "タイプ*"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 244)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(122, 12)
        Me.Label1_016.TabIndex = 38
        Me.Label1_016.Text = "カラー*"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(16, 268)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(122, 12)
        Me.Label1_017.TabIndex = 39
        Me.Label1_017.Text = "年式*"
        '
        'lblMes
        '
        Me.lblMes.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes.ForeColor = System.Drawing.Color.Navy
        Me.lblMes.Location = New System.Drawing.Point(25, 80)
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Size = New System.Drawing.Size(449, 17)
        Me.lblMes.TabIndex = 20
        Me.lblMes.Text = "商品情報を設定してください。"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(8, 81)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(15, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 42
        Me.imgPochi.TabStop = False
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(232, 100)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(59, 12)
        Me.Label1_001.TabIndex = 23
        Me.Label1_001.Text = "商品区分*"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(400, 100)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(64, 12)
        Me.Label1_002.TabIndex = 24
        Me.Label1_002.Text = "社内機種"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(528, 100)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(73, 12)
        Me.Label1_003.TabIndex = 25
        Me.Label1_003.Text = "社内タイプ"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(656, 100)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(42, 12)
        Me.Label1_004.TabIndex = 26
        Me.Label1_004.Text = "HES名"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(400, 124)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(145, 12)
        Me.Label1_006.TabIndex = 28
        Me.Label1_006.Text = "フレームナンバーHEAD"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(400, 148)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(145, 12)
        Me.Label1_008.TabIndex = 30
        Me.Label1_008.Text = "エンジンナンバーHEAD"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(400, 172)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(145, 12)
        Me.Label1_010.TabIndex = 32
        Me.Label1_010.Text = "排気量*"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(400, 196)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(145, 12)
        Me.Label1_013.TabIndex = 35
        Me.Label1_013.Text = "標準小売価格*"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(400, 220)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(145, 12)
        Me.Label1_015.TabIndex = 37
        Me.Label1_015.Text = "基本仕切り価格*"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(696, 172)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(27, 15)
        Me.Label1_011.TabIndex = 33
        Me.Label1_011.Text = "cc"
        '
        'lbl_ScreenId
        '
        Me.lbl_ScreenId.AutoSize = True
        Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId.Name = "lbl_ScreenId"
        Me.lbl_ScreenId.Size = New System.Drawing.Size(52, 13)
        Me.lbl_ScreenId.TabIndex = 19
        Me.lbl_ScreenId.Text = "ID：TM30"
        '
        'lbl_ProcName
        '
        Me.lbl_ProcName.AutoSize = True
        Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Window
        Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
        Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
        Me.lbl_ProcName.Name = "lbl_ProcName"
        Me.lbl_ProcName.Size = New System.Drawing.Size(128, 16)
        Me.lbl_ProcName.TabIndex = 18
        Me.lbl_ProcName.Text = "【商品情報登録】"
        '
        'frmTM30
        '
        Me.AcceptButton = Me.cmdRegist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 341)
        Me.Controls.Add(Me.txtGdsCd)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.cboGdsTypeCd)
        Me.Controls.Add(Me.cboMakerCd)
        Me.Controls.Add(Me.cboStoreCtgCd)
        Me.Controls.Add(Me.cboCatCtgCd)
        Me.Controls.Add(Me.txtStdPrc)
        Me.Controls.Add(Me.txtGdsTed)
        Me.Controls.Add(Me.txtGdsFrmHed)
        Me.Controls.Add(Me.txtHmModel)
        Me.Controls.Add(Me.txtGdsYear)
        Me.Controls.Add(Me.txtGdsType)
        Me.Controls.Add(Me.txtGdsModel)
        Me.Controls.Add(Me.txtGdsClr)
        Me.Controls.Add(Me.txtHmType)
        Me.Controls.Add(Me.txtHmHes)
        Me.Controls.Add(Me.txtGdsEngHed)
        Me.Controls.Add(Me.txtStdWsPrc)
        Me.Controls.Add(Me.cmdRegist)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.lblMes)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmTM30"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 商品情報登録"
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStdPrc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsTed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsFrmHed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHmModel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsModel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsClr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHmType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtHmHes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtGdsEngHed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStdWsPrc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut

#End Region


End Class
