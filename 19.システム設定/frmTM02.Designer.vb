<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM02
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
		Me.opt_eJIBAI = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(opt_eJIBAI_001, opt_eJIBAI_000)
		Me.opt_bill = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(opt_bill_000, opt_bill_001)
		Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
		Me.opt_Opt = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(opt_Opt_001, opt_Opt_000)
        'Me.imtxt_ShopInf = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxt_ShopInf_014, imtxt_ShopInf_015, imtxt_ShopInf_004, imtxt_ShopInf_005, imtxt_ShopInf_006, imtxt_ShopInf_007, imtxt_ShopInf_008, imtxt_ShopInf_009, imtxt_ShopInf_010, imtxt_ShopInf_011, imtxt_ShopInf_012, imtxt_ShopInf_013, imtxt_ShopInf_001, imtxt_ShopInf_002, imtxt_ShopInf_003, imtxt_ShopInf_016)
		'Me.imnum_ShopInf = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnum_ShopInf_002, imnum_ShopInf_004, imnum_ShopInf_005, imnum_ShopInf_006, imnum_ShopInf_007, imnum_ShopInf_008, imnum_ShopInf_001, imnum_ShopInf_003, imnum_ShopInf_000)
		Me.lbl_Label = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Label_027, lbl_Label_026, lbl_Label_025, lbl_Label_000, lbl_Label_011, lbl_Label_010, lbl_Label_009, lbl_Label_008, lbl_Label_007, lbl_Label_002, lbl_Label_001, lbl_Label_005, lbl_Label_003, lbl_Label_004, lbl_Label_006, lbl_Label_013, lbl_Label_014, lbl_Label_015, lbl_Label_012, lbl_Label_020, lbl_Label_019, lbl_Label_016, lbl_Label_017, lbl_Label_018, lbl_Label_021, lbl_Label_022, lbl_Label_024, lbl_Label_023)
		Me.lbl_Unit = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_Unit_008, lbl_Unit_007, lbl_Unit_006, lbl_Unit_005, lbl_Unit_004, lbl_Unit_001, lbl_Unit_003, lbl_Unit_000, lbl_Unit_002)
		Me.lbl_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lbl_ProcExp_000)
		Me.img_ProcExp = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)(img_ProcExp_000)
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

	Public opt_eJIBAI As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
	Public opt_bill As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
	Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
	Public opt_Opt As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
	'Public imtxt_ShopInf As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
	'Public imnum_ShopInf As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)
	Public lbl_Label As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_Unit As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public lbl_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
	Public img_ProcExp As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Image)
	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer
	Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
	Public WithEvents opt_eJIBAI_001 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents opt_eJIBAI_000 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
	Public WithEvents opt_bill_000 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents opt_bill_001 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents cbo_Cbo As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
	Public WithEvents img_Logo As CodeArchitects.VB6Library.VB6PictureBox
	Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents fra_Opt As CodeArchitects.VB6Library.VB6FrameNoBorder
	Public WithEvents opt_Opt_001 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents opt_Opt_000 As CodeArchitects.VB6Library.VB6OptionButton
	Public WithEvents img_HdCopyIco As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_BackMenu As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents btn_Regist As CodeArchitects.VB6Library.VB6SSCommand
	Public WithEvents imtxt_ShopInf_014 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_015 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents impst_ShopInf As GrapeCity.Win.Editors.GcMask
	Public WithEvents imtxt_ShopInf_004 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_005 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_006 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_007 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_008 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_009 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_010 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_011 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_012 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_013 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_001 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_002 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imtxt_ShopInf_003 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents imnum_ShopInf_002 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_004 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_005 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_006 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_007 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_008 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_001 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_003 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents imnum_ShopInf_000 As GrapeCity.Win.Editors.GcNumber
	Public WithEvents cbo_GW As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
	Public WithEvents imtxt_ShopInf_016 As GrapeCity.Win.Editors.GcTextBox
	Public WithEvents lbl_Label_027 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_026 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_025 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents Label1 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_011 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_OptLabel As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_010 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_009 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_008 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_007 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_005 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_001 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_003 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_004 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_006 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Unit_002 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_013 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_014 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_015 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_012 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_CboLabel As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_020 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_019 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_016 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_017 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_018 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_021 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_022 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ProcExp_000 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents img_ProcExp_000 As CodeArchitects.VB6Library.VB6Image
	Public WithEvents lbl_ProcName As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_ScreenId As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Notes As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_024 As CodeArchitects.VB6Library.VB6Label
	Public WithEvents lbl_Label_023 As CodeArchitects.VB6Library.VB6Label

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim MaskPatternField1 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim MaskLiteralField1 As GrapeCity.Win.Editors.Fields.MaskLiteralField = New GrapeCity.Win.Editors.Fields.MaskLiteralField
        Dim MaskPatternField2 As GrapeCity.Win.Editors.Fields.MaskPatternField = New GrapeCity.Win.Editors.Fields.MaskPatternField
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberDecimalSeparatorDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField
        Dim NumberDecimalPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberDecimalSeparatorDisplayField2 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField
        Dim NumberDecimalPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberDecimalSeparatorDisplayField3 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField
        Dim NumberDecimalPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField
        Dim InvalidRange4 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField5 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField5 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange5 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField6 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField6 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange6 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField7 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField7 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange7 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim InvalidValue1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidValue = New GrapeCity.Win.Editors.GcNumberValidator.InvalidValue
        Dim NumberSignDisplayField8 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField8 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim NumberDecimalSeparatorDisplayField4 As GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalSeparatorDisplayField
        Dim NumberDecimalPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberDecimalPartDisplayField
        Dim InvalidRange8 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField9 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField9 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange9 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM02))
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.opt_eJIBAI_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.opt_eJIBAI_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.opt_bill_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.opt_bill_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.cbo_Cbo = New System.Windows.Forms.ComboBox
        Me.img_Logo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.fra_Opt = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.opt_Opt_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.opt_Opt_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.img_HdCopyIco = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_BackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_Regist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxt_ShopInf_014 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_015 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.impst_ShopInf = New GrapeCity.Win.Editors.GcMask(Me.components)
        Me.imtxt_ShopInf_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_006 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_007 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_008 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_009 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_010 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_011 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_012 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_013 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_ShopInf_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imnum_ShopInf_002 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_004 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_005 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_006 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_007 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_008 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_001 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_003 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnum_ShopInf_000 = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cbo_GW = New System.Windows.Forms.ComboBox
        Me.imtxt_ShopInf_016 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.lbl_Label_027 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_026 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_025 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_011 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_OptLabel = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_009 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_008 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_007 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_005 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_004 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Unit_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_013 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_014 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_015 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_012 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_CboLabel = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_020 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_019 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_016 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_017 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_018 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_021 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_022 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ProcExp_000 = New CodeArchitects.VB6Library.VB6Label
        Me.img_ProcExp_000 = New CodeArchitects.VB6Library.VB6Image
        Me.lbl_ProcName = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_ScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Notes = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_024 = New CodeArchitects.VB6Library.VB6Label
        Me.lbl_Label_023 = New CodeArchitects.VB6Library.VB6Label
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.lbl_Label_028 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxt_ShopInf_017 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.img_Logo.SuspendLayout()
        Me.fra_Opt.SuspendLayout()
        CType(Me.imtxt_ShopInf_014, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_015, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.impst_ShopInf, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_009, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_010, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_011, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_012, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_013, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_007, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_008, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnum_ShopInf_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_016, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_ShopInf_017, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.opt_eJIBAI_001)
        Me.Frame2.Controls.Add(Me.opt_eJIBAI_000)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(184, 493)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(165, 15)
        Me.Frame2.TabIndex = 29
        '
        'opt_eJIBAI_001
        '
        Me.opt_eJIBAI_001.BackColor = System.Drawing.Color.White
        Me.opt_eJIBAI_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_eJIBAI_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_eJIBAI_001.Location = New System.Drawing.Point(0, -1)
        Me.opt_eJIBAI_001.Name = "opt_eJIBAI_001"
        Me.opt_eJIBAI_001.Size = New System.Drawing.Size(65, 16)
        Me.opt_eJIBAI_001.TabIndex = 29
        Me.opt_eJIBAI_001.TabStop = True
        Me.opt_eJIBAI_001.Text = "する"
        Me.opt_eJIBAI_001.UseVisualStyleBackColor = False
        '
        'opt_eJIBAI_000
        '
        Me.opt_eJIBAI_000.BackColor = System.Drawing.Color.White
        Me.opt_eJIBAI_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_eJIBAI_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_eJIBAI_000.Location = New System.Drawing.Point(80, -1)
        Me.opt_eJIBAI_000.Name = "opt_eJIBAI_000"
        Me.opt_eJIBAI_000.Size = New System.Drawing.Size(89, 16)
        Me.opt_eJIBAI_000.TabIndex = 29
        Me.opt_eJIBAI_000.TabStop = True
        Me.opt_eJIBAI_000.Text = "しない"
        Me.opt_eJIBAI_000.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.opt_bill_000)
        Me.Frame1.Controls.Add(Me.opt_bill_001)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(184, 400)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(165, 20)
        Me.Frame1.TabIndex = 12
        '
        'opt_bill_000
        '
        Me.opt_bill_000.BackColor = System.Drawing.Color.White
        Me.opt_bill_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_bill_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_bill_000.Location = New System.Drawing.Point(80, -1)
        Me.opt_bill_000.Name = "opt_bill_000"
        Me.opt_bill_000.Size = New System.Drawing.Size(89, 17)
        Me.opt_bill_000.TabIndex = 12
        Me.opt_bill_000.TabStop = True
        Me.opt_bill_000.Text = "発行しない"
        Me.opt_bill_000.UseVisualStyleBackColor = False
        '
        'opt_bill_001
        '
        Me.opt_bill_001.BackColor = System.Drawing.Color.White
        Me.opt_bill_001.Checked = True
        Me.opt_bill_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_bill_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_bill_001.Location = New System.Drawing.Point(0, -1)
        Me.opt_bill_001.Name = "opt_bill_001"
        Me.opt_bill_001.Size = New System.Drawing.Size(89, 17)
        Me.opt_bill_001.TabIndex = 12
        Me.opt_bill_001.TabStop = True
        Me.opt_bill_001.Text = "発行する"
        Me.opt_bill_001.UseVisualStyleBackColor = False
        '
        'cbo_Cbo
        '
        Me.cbo_Cbo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_Cbo.Location = New System.Drawing.Point(503, 352)
        Me.cbo_Cbo.Name = "cbo_Cbo"
        Me.cbo_Cbo.Size = New System.Drawing.Size(157, 20)
        Me.cbo_Cbo.TabIndex = 23
        '
        'img_Logo
        '
        Me.img_Logo.BackColor = System.Drawing.SystemColors.Window
        Me.img_Logo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_000)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_001)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_002)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_003)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_004)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_005)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_006)
        Me.img_Logo.Controls.Add(Me.btn_AplMenu_007)
        Me.img_Logo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_Logo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.img_Logo.Location = New System.Drawing.Point(0, 0)
        Me.img_Logo.Name = "img_Logo"
        Me.img_Logo.Size = New System.Drawing.Size(800, 51)
        Me.img_Logo.TabIndex = 34
        Me.img_Logo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(200, 0)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_000.TabIndex = 35
        Me.btn_AplMenu_000.TabStop = False
        Me.btn_AplMenu_000.Text = "SSCommand1"
        Me.btn_AplMenu_000.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_001
        '
        Me.btn_AplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(719, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 42
        Me.btn_AplMenu_001.TabStop = False
        Me.btn_AplMenu_001.Text = "SSCommand1"
        Me.btn_AplMenu_001.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_002
        '
        Me.btn_AplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(233, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_002.TabIndex = 36
        Me.btn_AplMenu_002.TabStop = False
        Me.btn_AplMenu_002.Text = "SSCommand1"
        Me.btn_AplMenu_002.UseMaskColor = True
        Me.btn_AplMenu_002.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_003
        '
        Me.btn_AplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(314, 0)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_003.TabIndex = 37
        Me.btn_AplMenu_003.TabStop = False
        Me.btn_AplMenu_003.Text = "SSCommand1"
        Me.btn_AplMenu_003.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_004
        '
        Me.btn_AplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(395, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 38
        Me.btn_AplMenu_004.TabStop = False
        Me.btn_AplMenu_004.Text = "SSCommand1"
        Me.btn_AplMenu_004.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_005
        '
        Me.btn_AplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 39
        Me.btn_AplMenu_005.TabStop = False
        Me.btn_AplMenu_005.Text = "SSCommand1"
        Me.btn_AplMenu_005.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_006
        '
        Me.btn_AplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(557, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 40
        Me.btn_AplMenu_006.TabStop = False
        Me.btn_AplMenu_006.Text = "SSCommand1"
        Me.btn_AplMenu_006.UseVisualStyleBackColor = False
        '
        'btn_AplMenu_007
        '
        Me.btn_AplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(638, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 41
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
        '
        'fra_Opt
        '
        Me.fra_Opt.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.fra_Opt.BackColor = System.Drawing.Color.White
        Me.fra_Opt.Controls.Add(Me.opt_Opt_001)
        Me.fra_Opt.Controls.Add(Me.opt_Opt_000)
        Me.fra_Opt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.fra_Opt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.fra_Opt.Location = New System.Drawing.Point(184, 378)
        Me.fra_Opt.Name = "fra_Opt"
        Me.fra_Opt.Size = New System.Drawing.Size(165, 16)
        Me.fra_Opt.TabIndex = 11
        '
        'opt_Opt_001
        '
        Me.opt_Opt_001.BackColor = System.Drawing.Color.White
        Me.opt_Opt_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_Opt_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_Opt_001.Location = New System.Drawing.Point(80, 0)
        Me.opt_Opt_001.Name = "opt_Opt_001"
        Me.opt_Opt_001.Size = New System.Drawing.Size(57, 17)
        Me.opt_Opt_001.TabIndex = 11
        Me.opt_Opt_001.TabStop = True
        Me.opt_Opt_001.Text = "しない"
        Me.opt_Opt_001.UseVisualStyleBackColor = False
        '
        'opt_Opt_000
        '
        Me.opt_Opt_000.BackColor = System.Drawing.Color.White
        Me.opt_Opt_000.Checked = True
        Me.opt_Opt_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.opt_Opt_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.opt_Opt_000.Location = New System.Drawing.Point(0, 0)
        Me.opt_Opt_000.Name = "opt_Opt_000"
        Me.opt_Opt_000.Size = New System.Drawing.Size(57, 17)
        Me.opt_Opt_000.TabIndex = 11
        Me.opt_Opt_000.TabStop = True
        Me.opt_Opt_000.Text = "する"
        Me.opt_Opt_000.UseVisualStyleBackColor = False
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
        Me.img_HdCopyIco.TabIndex = 43
        Me.img_HdCopyIco.TabStop = False
        Me.img_HdCopyIco.Text = "SSCommand2"
        Me.img_HdCopyIco.UseVisualStyleBackColor = False
        '
        'btn_BackMenu
        '
        Me.btn_BackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btn_BackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_BackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_BackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btn_BackMenu.Name = "btn_BackMenu"
        Me.btn_BackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_BackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btn_BackMenu.TabIndex = 86
        Me.btn_BackMenu.TabStop = False
        Me.btn_BackMenu.Text = "SSCommand5"
        Me.btn_BackMenu.UseVisualStyleBackColor = False
        '
        'btn_Regist
        '
        Me.btn_Regist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.BackColor = System.Drawing.SystemColors.Control
        Me.btn_Regist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_Regist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_Regist.Location = New System.Drawing.Point(362, 528)
        Me.btn_Regist.Name = "btn_Regist"
        Me.btn_Regist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_Regist.Size = New System.Drawing.Size(76, 38)
        Me.btn_Regist.TabIndex = 85
        Me.btn_Regist.TabStop = False
        Me.btn_Regist.Text = "SSCommand4"
        Me.btn_Regist.UseVisualStyleBackColor = False
        '
        'imtxt_ShopInf_014
        '
        Me.imtxt_ShopInf_014.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_014.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_014.Location = New System.Drawing.Point(184, 442)
        Me.imtxt_ShopInf_014.MaxLength = 100
        Me.imtxt_ShopInf_014.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_014.Name = "imtxt_ShopInf_014"
        Me.imtxt_ShopInf_014.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_014.Size = New System.Drawing.Size(556, 18)
        Me.imtxt_ShopInf_014.TabIndex = 27
        '
        'imtxt_ShopInf_015
        '
        Me.imtxt_ShopInf_015.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_015.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_015.Location = New System.Drawing.Point(184, 464)
        Me.imtxt_ShopInf_015.MaxLength = 100
        Me.imtxt_ShopInf_015.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_015.Name = "imtxt_ShopInf_015"
        Me.imtxt_ShopInf_015.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_015.Size = New System.Drawing.Size(556, 18)
        Me.imtxt_ShopInf_015.TabIndex = 28
        '
        'impst_ShopInf
        '
        Me.impst_ShopInf.DisabledBackColor = System.Drawing.Color.White
        MaskPatternField1.MaxLength = 3
        MaskPatternField1.MinLength = 3
        MaskPatternField1.Pattern = "\D"
        MaskLiteralField1.Text = "-"
        MaskPatternField2.MaxLength = 4
        MaskPatternField2.MinLength = 4
        MaskPatternField2.Pattern = "\D"
        Me.impst_ShopInf.Fields.AddRange(New GrapeCity.Win.Editors.Fields.MaskField() {MaskPatternField1, MaskLiteralField1, MaskPatternField2})
        Me.impst_ShopInf.Location = New System.Drawing.Point(503, 175)
        Me.impst_ShopInf.Name = "impst_ShopInf"
        Me.impst_ShopInf.SingleBorderColor = System.Drawing.Color.Black
        Me.impst_ShopInf.Size = New System.Drawing.Size(64, 18)
        Me.impst_ShopInf.TabIndex = 15
        '
        'imtxt_ShopInf_004
        '
        Me.imtxt_ShopInf_004.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_004.Location = New System.Drawing.Point(503, 131)
        Me.imtxt_ShopInf_004.MaxLength = 15
        Me.imtxt_ShopInf_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_004.Name = "imtxt_ShopInf_004"
        Me.imtxt_ShopInf_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_004.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_004.TabIndex = 13
        '
        'imtxt_ShopInf_005
        '
        Me.imtxt_ShopInf_005.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_005.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_005.Location = New System.Drawing.Point(503, 198)
        Me.imtxt_ShopInf_005.MaxLength = 60
        Me.imtxt_ShopInf_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_005.Name = "imtxt_ShopInf_005"
        Me.imtxt_ShopInf_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_005.Size = New System.Drawing.Size(240, 18)
        Me.imtxt_ShopInf_005.TabIndex = 16
        '
        'imtxt_ShopInf_006
        '
        Me.imtxt_ShopInf_006.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_006.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_006.Location = New System.Drawing.Point(503, 220)
        Me.imtxt_ShopInf_006.MaxLength = 60
        Me.imtxt_ShopInf_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_006.Name = "imtxt_ShopInf_006"
        Me.imtxt_ShopInf_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_006.Size = New System.Drawing.Size(240, 18)
        Me.imtxt_ShopInf_006.TabIndex = 17
        '
        'imtxt_ShopInf_007
        '
        Me.imtxt_ShopInf_007.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_007.Location = New System.Drawing.Point(503, 242)
        Me.imtxt_ShopInf_007.MaxLength = 100
        Me.imtxt_ShopInf_007.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_007.Name = "imtxt_ShopInf_007"
        Me.imtxt_ShopInf_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_007.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_007.TabIndex = 18
        '
        'imtxt_ShopInf_008
        '
        Me.imtxt_ShopInf_008.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_008.Location = New System.Drawing.Point(503, 264)
        Me.imtxt_ShopInf_008.MaxLength = 100
        Me.imtxt_ShopInf_008.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_008.Name = "imtxt_ShopInf_008"
        Me.imtxt_ShopInf_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_008.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_008.TabIndex = 19
        '
        'imtxt_ShopInf_009
        '
        Me.imtxt_ShopInf_009.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_009.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_009.Location = New System.Drawing.Point(503, 286)
        Me.imtxt_ShopInf_009.MaxLength = 100
        Me.imtxt_ShopInf_009.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_009.Name = "imtxt_ShopInf_009"
        Me.imtxt_ShopInf_009.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_009.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_009.TabIndex = 20
        '
        'imtxt_ShopInf_010
        '
        Me.imtxt_ShopInf_010.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_010.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_010.Location = New System.Drawing.Point(503, 309)
        Me.imtxt_ShopInf_010.MaxLength = 30
        Me.imtxt_ShopInf_010.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_010.Name = "imtxt_ShopInf_010"
        Me.imtxt_ShopInf_010.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_010.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_010.TabIndex = 21
        '
        'imtxt_ShopInf_011
        '
        Me.imtxt_ShopInf_011.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_011.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_011.Location = New System.Drawing.Point(503, 331)
        Me.imtxt_ShopInf_011.MaxLength = 30
        Me.imtxt_ShopInf_011.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_011.Name = "imtxt_ShopInf_011"
        Me.imtxt_ShopInf_011.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_011.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_011.TabIndex = 22
        '
        'imtxt_ShopInf_012
        '
        Me.imtxt_ShopInf_012.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_012.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_012.Location = New System.Drawing.Point(503, 375)
        Me.imtxt_ShopInf_012.MaxLength = 8
        Me.imtxt_ShopInf_012.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_012.Name = "imtxt_ShopInf_012"
        Me.imtxt_ShopInf_012.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_012.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_012.TabIndex = 24
        '
        'imtxt_ShopInf_013
        '
        Me.imtxt_ShopInf_013.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_013.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_013.Location = New System.Drawing.Point(503, 397)
        Me.imtxt_ShopInf_013.MaxLength = 40
        Me.imtxt_ShopInf_013.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_013.Name = "imtxt_ShopInf_013"
        Me.imtxt_ShopInf_013.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_013.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_013.TabIndex = 25
        '
        'imtxt_ShopInf_001
        '
        Me.imtxt_ShopInf_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_001.Location = New System.Drawing.Point(184, 131)
        Me.imtxt_ShopInf_001.MaxLength = 10
        Me.imtxt_ShopInf_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_001.Name = "imtxt_ShopInf_001"
        Me.imtxt_ShopInf_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_001.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_001.TabIndex = 0
        '
        'imtxt_ShopInf_002
        '
        Me.imtxt_ShopInf_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_ShopInf_002.Location = New System.Drawing.Point(184, 153)
        Me.imtxt_ShopInf_002.MaxLength = 40
        Me.imtxt_ShopInf_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_002.Name = "imtxt_ShopInf_002"
        Me.imtxt_ShopInf_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_002.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_002.TabIndex = 1
        '
        'imtxt_ShopInf_003
        '
        Me.imtxt_ShopInf_003.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_003.Location = New System.Drawing.Point(184, 175)
        Me.imtxt_ShopInf_003.MaxLength = 5
        Me.imtxt_ShopInf_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_003.Name = "imtxt_ShopInf_003"
        Me.imtxt_ShopInf_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_003.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_003.TabIndex = 2
        '
        'imnum_ShopInf_002
        '
        Me.imnum_ShopInf_002.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_002.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnum_ShopInf_002.DropDown.AllowDrop = False
        Me.imnum_ShopInf_002.Fields.DecimalPart.MaxDigits = 0
        Me.imnum_ShopInf_002.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_002.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_002.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_002.Location = New System.Drawing.Point(184, 220)
        Me.imnum_ShopInf_002.Name = "imnum_ShopInf_002"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_002, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_002, Object), CType(Me.imnum_ShopInf_002, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_002.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_002.Spin.AllowSpin = False
        Me.imnum_ShopInf_002.TabIndex = 4
        InvalidRange1.MaxValue = New Decimal(New Integer() {999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_002).AddRange(New Object() {InvalidRange1})
        Me.imnum_ShopInf_002.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_004
        '
        Me.imnum_ShopInf_004.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        NumberDecimalPartDisplayField1.MaxDigits = 2
        NumberDecimalPartDisplayField1.MinDigits = 2
        Me.imnum_ShopInf_004.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2, NumberDecimalSeparatorDisplayField1, NumberDecimalPartDisplayField1})
        Me.imnum_ShopInf_004.DropDown.AllowDrop = False
        Me.imnum_ShopInf_004.Fields.DecimalPart.MaxDigits = 2
        Me.imnum_ShopInf_004.Fields.DecimalPart.MinDigits = 2
        Me.imnum_ShopInf_004.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_004.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_004.Fields.IntegerPart.MinDigits = 1
        Me.imnum_ShopInf_004.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_004.Location = New System.Drawing.Point(184, 264)
        Me.imnum_ShopInf_004.Name = "imnum_ShopInf_004"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_004, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_004, Object), CType(Me.imnum_ShopInf_004, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_004.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_004.Spin.AllowSpin = False
        Me.imnum_ShopInf_004.TabIndex = 6
        InvalidRange2.MaxValue = New Decimal(New Integer() {100, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_004).AddRange(New Object() {InvalidRange2})
        Me.imnum_ShopInf_004.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_005
        '
        Me.imnum_ShopInf_005.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {0}
        NumberDecimalPartDisplayField2.MaxDigits = 2
        NumberDecimalPartDisplayField2.MinDigits = 2
        Me.imnum_ShopInf_005.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3, NumberDecimalSeparatorDisplayField2, NumberDecimalPartDisplayField2})
        Me.imnum_ShopInf_005.DropDown.AllowDrop = False
        Me.imnum_ShopInf_005.Fields.DecimalPart.MaxDigits = 2
        Me.imnum_ShopInf_005.Fields.DecimalPart.MinDigits = 2
        Me.imnum_ShopInf_005.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_005.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_005.Fields.IntegerPart.MinDigits = 1
        Me.imnum_ShopInf_005.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_005.Location = New System.Drawing.Point(184, 286)
        Me.imnum_ShopInf_005.Name = "imnum_ShopInf_005"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_005, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_005, Object), CType(Me.imnum_ShopInf_005, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_005.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_005.Spin.AllowSpin = False
        Me.imnum_ShopInf_005.TabIndex = 7
        InvalidRange3.MaxValue = New Decimal(New Integer() {100, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_005).AddRange(New Object() {InvalidRange3})
        Me.imnum_ShopInf_005.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_006
        '
        Me.imnum_ShopInf_006.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {0}
        NumberDecimalPartDisplayField3.MaxDigits = 2
        NumberDecimalPartDisplayField3.MinDigits = 2
        Me.imnum_ShopInf_006.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4, NumberDecimalSeparatorDisplayField3, NumberDecimalPartDisplayField3})
        Me.imnum_ShopInf_006.DropDown.AllowDrop = False
        Me.imnum_ShopInf_006.Fields.DecimalPart.MaxDigits = 2
        Me.imnum_ShopInf_006.Fields.DecimalPart.MinDigits = 2
        Me.imnum_ShopInf_006.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_006.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_006.Fields.IntegerPart.MinDigits = 1
        Me.imnum_ShopInf_006.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_006.Location = New System.Drawing.Point(184, 309)
        Me.imnum_ShopInf_006.Name = "imnum_ShopInf_006"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_006, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_006, Object), CType(Me.imnum_ShopInf_006, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_006.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_006.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_006.Spin.AllowSpin = False
        Me.imnum_ShopInf_006.TabIndex = 8
        InvalidRange4.MaxValue = New Decimal(New Integer() {100, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_006).AddRange(New Object() {InvalidRange4})
        Me.imnum_ShopInf_006.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_007
        '
        Me.imnum_ShopInf_007.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField5.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_007.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField5, NumberIntegerPartDisplayField5})
        Me.imnum_ShopInf_007.DropDown.AllowDrop = False
        Me.imnum_ShopInf_007.Fields.DecimalPart.MaxDigits = 0
        Me.imnum_ShopInf_007.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_007.Fields.IntegerPart.MaxDigits = 2
        Me.imnum_ShopInf_007.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_007.Location = New System.Drawing.Point(184, 331)
        Me.imnum_ShopInf_007.Name = "imnum_ShopInf_007"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_007, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_007, Object), CType(Me.imnum_ShopInf_007, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_007.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_007.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_007.Spin.AllowSpin = False
        Me.imnum_ShopInf_007.TabIndex = 9
        InvalidRange5.MaxValue = New Decimal(New Integer() {99, 0, 0, 0})
        InvalidRange5.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_007).AddRange(New Object() {InvalidRange5})
        '
        'imnum_ShopInf_008
        '
        Me.imnum_ShopInf_008.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField6.GroupSizes = New Integer() {3, 0}
        Me.imnum_ShopInf_008.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField6, NumberIntegerPartDisplayField6})
        Me.imnum_ShopInf_008.DropDown.AllowDrop = False
        Me.imnum_ShopInf_008.Fields.DecimalPart.MaxDigits = 0
        Me.imnum_ShopInf_008.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_008.Fields.IntegerPart.MaxDigits = 5
        Me.imnum_ShopInf_008.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_008.Location = New System.Drawing.Point(184, 353)
        Me.imnum_ShopInf_008.Name = "imnum_ShopInf_008"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_008, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_008, Object), CType(Me.imnum_ShopInf_008, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_008.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_008.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_008.Spin.AllowSpin = False
        Me.imnum_ShopInf_008.TabIndex = 10
        InvalidRange6.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        InvalidRange6.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_008).AddRange(New Object() {InvalidRange6})
        Me.imnum_ShopInf_008.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_001
        '
        Me.imnum_ShopInf_001.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField7.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_001.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField7, NumberIntegerPartDisplayField7})
        Me.imnum_ShopInf_001.DropDown.AllowDrop = False
        Me.imnum_ShopInf_001.Fields.DecimalPart.MaxDigits = 0
        Me.imnum_ShopInf_001.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_001.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_001.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_001.Location = New System.Drawing.Point(184, 198)
        Me.imnum_ShopInf_001.Name = "imnum_ShopInf_001"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_001, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_001, Object), CType(Me.imnum_ShopInf_001, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_001.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_001.Spin.AllowSpin = False
        Me.imnum_ShopInf_001.TabIndex = 3
        InvalidRange7.MaxValue = New Decimal(New Integer() {999, 0, 0, 0})
        InvalidRange7.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_001).AddRange(New Object() {InvalidRange7, InvalidValue1})
        Me.imnum_ShopInf_001.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_003
        '
        Me.imnum_ShopInf_003.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField8.GroupSizes = New Integer() {0}
        NumberDecimalPartDisplayField4.MaxDigits = 2
        NumberDecimalPartDisplayField4.MinDigits = 2
        Me.imnum_ShopInf_003.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField8, NumberIntegerPartDisplayField8, NumberDecimalSeparatorDisplayField4, NumberDecimalPartDisplayField4})
        Me.imnum_ShopInf_003.DropDown.AllowDrop = False
        Me.imnum_ShopInf_003.Fields.DecimalPart.MaxDigits = 2
        Me.imnum_ShopInf_003.Fields.DecimalPart.MinDigits = 2
        Me.imnum_ShopInf_003.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_003.Fields.IntegerPart.MaxDigits = 3
        Me.imnum_ShopInf_003.Fields.IntegerPart.MinDigits = 1
        Me.imnum_ShopInf_003.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_003.Location = New System.Drawing.Point(184, 242)
        Me.imnum_ShopInf_003.Name = "imnum_ShopInf_003"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_003, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_003, Object), CType(Me.imnum_ShopInf_003, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_003.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_003.Spin.AllowSpin = False
        Me.imnum_ShopInf_003.TabIndex = 5
        InvalidRange8.MaxValue = New Decimal(New Integer() {100, 0, 0, 0})
        InvalidRange8.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_003).AddRange(New Object() {InvalidRange8})
        Me.imnum_ShopInf_003.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnum_ShopInf_000
        '
        Me.imnum_ShopInf_000.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField9.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_000.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField9, NumberIntegerPartDisplayField9})
        Me.imnum_ShopInf_000.DropDown.AllowDrop = False
        Me.imnum_ShopInf_000.Fields.DecimalPart.MaxDigits = 0
        Me.imnum_ShopInf_000.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnum_ShopInf_000.Fields.IntegerPart.MaxDigits = 2
        Me.imnum_ShopInf_000.Fields.IntegerPart.MinDigits = 1
        Me.imnum_ShopInf_000.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnum_ShopInf_000.Location = New System.Drawing.Point(184, 420)
        Me.imnum_ShopInf_000.Name = "imnum_ShopInf_000"
        Me.GcShortcut1.SetShortcuts(Me.imnum_ShopInf_000, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnum_ShopInf_000, Object), CType(Me.imnum_ShopInf_000, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnum_ShopInf_000.SingleBorderColor = System.Drawing.Color.Black
        Me.imnum_ShopInf_000.Size = New System.Drawing.Size(144, 18)
        Me.imnum_ShopInf_000.Spin.AllowSpin = False
        Me.imnum_ShopInf_000.TabIndex = 26
        InvalidRange9.MaxValue = New Decimal(New Integer() {99, 0, 0, 0})
        InvalidRange9.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnum_ShopInf_000).AddRange(New Object() {InvalidRange9})
        Me.imnum_ShopInf_000.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'cbo_GW
        '
        Me.cbo_GW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbo_GW.Location = New System.Drawing.Point(503, 488)
        Me.cbo_GW.Name = "cbo_GW"
        Me.cbo_GW.Size = New System.Drawing.Size(157, 20)
        Me.cbo_GW.TabIndex = 30
        '
        'imtxt_ShopInf_016
        '
        Me.imtxt_ShopInf_016.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_016.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_016.Location = New System.Drawing.Point(503, 153)
        Me.imtxt_ShopInf_016.MaxLength = 15
        Me.imtxt_ShopInf_016.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_016.Name = "imtxt_ShopInf_016"
        Me.imtxt_ShopInf_016.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_016.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_016.TabIndex = 14
        '
        'lbl_Label_027
        '
        Me.lbl_Label_027.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_027.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_027.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_027.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_027.Location = New System.Drawing.Point(363, 156)
        Me.lbl_Label_027.Name = "lbl_Label_027"
        Me.lbl_Label_027.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_027.TabIndex = 92
        Me.lbl_Label_027.Text = "FAX番号"
        '
        'lbl_Label_026
        '
        Me.lbl_Label_026.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_026.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_026.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_026.Location = New System.Drawing.Point(363, 493)
        Me.lbl_Label_026.Name = "lbl_Label_026"
        Me.lbl_Label_026.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_026.TabIndex = 91
        Me.lbl_Label_026.Text = "e-JIBAI接続先ＧＷ*"
        '
        'lbl_Label_025
        '
        Me.lbl_Label_025.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_025.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_025.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_025.Location = New System.Drawing.Point(44, 493)
        Me.lbl_Label_025.Name = "lbl_Label_025"
        Me.lbl_Label_025.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_025.TabIndex = 90
        Me.lbl_Label_025.Text = "e-JIBAI接続*"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(44, 400)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 12)
        Me.Label1.TabIndex = 88
        Me.Label1.Text = "請求書発行の初期値*"
        '
        'lbl_Label_000
        '
        Me.lbl_Label_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_000.Location = New System.Drawing.Point(44, 423)
        Me.lbl_Label_000.Name = "lbl_Label_000"
        Me.lbl_Label_000.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_000.TabIndex = 81
        Me.lbl_Label_000.Text = "商談メモ保存期間"
        '
        'lbl_Label_011
        '
        Me.lbl_Label_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_011.Location = New System.Drawing.Point(44, 356)
        Me.lbl_Label_011.Name = "lbl_Label_011"
        Me.lbl_Label_011.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_011.TabIndex = 75
        Me.lbl_Label_011.Text = "レバレート(税込)*"
        '
        'lbl_Unit_008
        '
        Me.lbl_Unit_008.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_008.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_008.Location = New System.Drawing.Point(331, 423)
        Me.lbl_Unit_008.Name = "lbl_Unit_008"
        Me.lbl_Unit_008.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_008.TabIndex = 82
        Me.lbl_Unit_008.Text = "年"
        '
        'lbl_Unit_007
        '
        Me.lbl_Unit_007.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_007.Location = New System.Drawing.Point(331, 356)
        Me.lbl_Unit_007.Name = "lbl_Unit_007"
        Me.lbl_Unit_007.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_007.TabIndex = 76
        Me.lbl_Unit_007.Text = "円"
        '
        'lbl_Unit_006
        '
        Me.lbl_Unit_006.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_006.Location = New System.Drawing.Point(331, 334)
        Me.lbl_Unit_006.Name = "lbl_Unit_006"
        Me.lbl_Unit_006.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_006.TabIndex = 73
        Me.lbl_Unit_006.Text = "％"
        '
        'lbl_Unit_005
        '
        Me.lbl_Unit_005.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_005.Location = New System.Drawing.Point(331, 312)
        Me.lbl_Unit_005.Name = "lbl_Unit_005"
        Me.lbl_Unit_005.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_005.TabIndex = 70
        Me.lbl_Unit_005.Text = "％"
        '
        'lbl_Unit_004
        '
        Me.lbl_Unit_004.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_004.Location = New System.Drawing.Point(331, 290)
        Me.lbl_Unit_004.Name = "lbl_Unit_004"
        Me.lbl_Unit_004.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_004.TabIndex = 67
        Me.lbl_Unit_004.Text = "％"
        '
        'lbl_OptLabel
        '
        Me.lbl_OptLabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_OptLabel.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_OptLabel.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_OptLabel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_OptLabel.Location = New System.Drawing.Point(44, 378)
        Me.lbl_OptLabel.Name = "lbl_OptLabel"
        Me.lbl_OptLabel.Size = New System.Drawing.Size(132, 12)
        Me.lbl_OptLabel.TabIndex = 79
        Me.lbl_OptLabel.Text = "販売店名印刷*"
        '
        'lbl_Label_010
        '
        Me.lbl_Label_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_010.Location = New System.Drawing.Point(44, 334)
        Me.lbl_Label_010.Name = "lbl_Label_010"
        Me.lbl_Label_010.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_010.TabIndex = 72
        Me.lbl_Label_010.Text = "消費税率*"
        '
        'lbl_Label_009
        '
        Me.lbl_Label_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_009.Location = New System.Drawing.Point(44, 312)
        Me.lbl_Label_009.Name = "lbl_Label_009"
        Me.lbl_Label_009.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_009.TabIndex = 69
        Me.lbl_Label_009.Text = "油脂類原価率*"
        '
        'lbl_Label_008
        '
        Me.lbl_Label_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_008.Location = New System.Drawing.Point(44, 289)
        Me.lbl_Label_008.Name = "lbl_Label_008"
        Me.lbl_Label_008.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_008.TabIndex = 66
        Me.lbl_Label_008.Text = "部品原価率*"
        '
        'lbl_Label_007
        '
        Me.lbl_Label_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_007.Location = New System.Drawing.Point(44, 267)
        Me.lbl_Label_007.Name = "lbl_Label_007"
        Me.lbl_Label_007.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_007.TabIndex = 63
        Me.lbl_Label_007.Text = "用品原価率*"
        '
        'lbl_Label_002
        '
        Me.lbl_Label_002.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Label_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_002.Location = New System.Drawing.Point(44, 156)
        Me.lbl_Label_002.Name = "lbl_Label_002"
        Me.lbl_Label_002.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_002.TabIndex = 50
        Me.lbl_Label_002.Text = "販売店名*"
        '
        'lbl_Label_001
        '
        Me.lbl_Label_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_001.Location = New System.Drawing.Point(44, 134)
        Me.lbl_Label_001.Name = "lbl_Label_001"
        Me.lbl_Label_001.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_001.TabIndex = 48
        Me.lbl_Label_001.Text = "販売店コード*"
        '
        'lbl_Label_005
        '
        Me.lbl_Label_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_005.Location = New System.Drawing.Point(44, 223)
        Me.lbl_Label_005.Name = "lbl_Label_005"
        Me.lbl_Label_005.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_005.TabIndex = 57
        Me.lbl_Label_005.Text = "修理見積有効期限*"
        '
        'lbl_Unit_001
        '
        Me.lbl_Unit_001.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_001.Location = New System.Drawing.Point(331, 225)
        Me.lbl_Unit_001.Name = "lbl_Unit_001"
        Me.lbl_Unit_001.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_001.TabIndex = 58
        Me.lbl_Unit_001.Text = "日"
        '
        'lbl_Unit_003
        '
        Me.lbl_Unit_003.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_003.Location = New System.Drawing.Point(331, 268)
        Me.lbl_Unit_003.Name = "lbl_Unit_003"
        Me.lbl_Unit_003.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_003.TabIndex = 64
        Me.lbl_Unit_003.Text = "％"
        '
        'lbl_Label_003
        '
        Me.lbl_Label_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_003.Location = New System.Drawing.Point(44, 178)
        Me.lbl_Label_003.Name = "lbl_Label_003"
        Me.lbl_Label_003.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_003.TabIndex = 52
        Me.lbl_Label_003.Text = "拠点コード*"
        '
        'lbl_Unit_000
        '
        Me.lbl_Unit_000.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_000.Location = New System.Drawing.Point(331, 203)
        Me.lbl_Unit_000.Name = "lbl_Unit_000"
        Me.lbl_Unit_000.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_000.TabIndex = 55
        Me.lbl_Unit_000.Text = "日"
        '
        'lbl_Label_004
        '
        Me.lbl_Label_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_004.Location = New System.Drawing.Point(44, 201)
        Me.lbl_Label_004.Name = "lbl_Label_004"
        Me.lbl_Label_004.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_004.TabIndex = 54
        Me.lbl_Label_004.Text = "商談見積有効期限*"
        '
        'lbl_Label_006
        '
        Me.lbl_Label_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_006.Location = New System.Drawing.Point(44, 245)
        Me.lbl_Label_006.Name = "lbl_Label_006"
        Me.lbl_Label_006.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_006.TabIndex = 60
        Me.lbl_Label_006.Text = "付属品原価率*"
        '
        'lbl_Unit_002
        '
        Me.lbl_Unit_002.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_Unit_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Unit_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Unit_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Unit_002.Location = New System.Drawing.Point(331, 247)
        Me.lbl_Unit_002.Name = "lbl_Unit_002"
        Me.lbl_Unit_002.Size = New System.Drawing.Size(16, 12)
        Me.lbl_Unit_002.TabIndex = 61
        Me.lbl_Unit_002.Text = "％"
        '
        'lbl_Label_013
        '
        Me.lbl_Label_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_013.Location = New System.Drawing.Point(363, 178)
        Me.lbl_Label_013.Name = "lbl_Label_013"
        Me.lbl_Label_013.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_013.TabIndex = 51
        Me.lbl_Label_013.Text = "郵便番号*"
        '
        'lbl_Label_014
        '
        Me.lbl_Label_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_014.Location = New System.Drawing.Point(363, 201)
        Me.lbl_Label_014.Name = "lbl_Label_014"
        Me.lbl_Label_014.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_014.TabIndex = 53
        Me.lbl_Label_014.Text = "住所(県市区郡町村)*"
        '
        'lbl_Label_015
        '
        Me.lbl_Label_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_015.Location = New System.Drawing.Point(363, 223)
        Me.lbl_Label_015.Name = "lbl_Label_015"
        Me.lbl_Label_015.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_015.TabIndex = 56
        Me.lbl_Label_015.Text = "住所(番地)*"
        '
        'lbl_Label_012
        '
        Me.lbl_Label_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_012.Location = New System.Drawing.Point(363, 134)
        Me.lbl_Label_012.Name = "lbl_Label_012"
        Me.lbl_Label_012.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_012.TabIndex = 49
        Me.lbl_Label_012.Text = "電話番号*"
        '
        'lbl_CboLabel
        '
        Me.lbl_CboLabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_CboLabel.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_CboLabel.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_CboLabel.Location = New System.Drawing.Point(363, 356)
        Me.lbl_CboLabel.Name = "lbl_CboLabel"
        Me.lbl_CboLabel.Size = New System.Drawing.Size(132, 12)
        Me.lbl_CboLabel.TabIndex = 74
        Me.lbl_CboLabel.Text = "口座（種類）"
        '
        'lbl_Label_020
        '
        Me.lbl_Label_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_020.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_020.Location = New System.Drawing.Point(363, 334)
        Me.lbl_Label_020.Name = "lbl_Label_020"
        Me.lbl_Label_020.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_020.TabIndex = 71
        Me.lbl_Label_020.Text = "口座（支店名）"
        '
        'lbl_Label_019
        '
        Me.lbl_Label_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_019.Location = New System.Drawing.Point(363, 312)
        Me.lbl_Label_019.Name = "lbl_Label_019"
        Me.lbl_Label_019.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_019.TabIndex = 68
        Me.lbl_Label_019.Text = "口座（金融機関名）"
        '
        'lbl_Label_016
        '
        Me.lbl_Label_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_016.Location = New System.Drawing.Point(363, 245)
        Me.lbl_Label_016.Name = "lbl_Label_016"
        Me.lbl_Label_016.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_016.TabIndex = 59
        Me.lbl_Label_016.Text = "E-mailアドレス１"
        '
        'lbl_Label_017
        '
        Me.lbl_Label_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_017.Location = New System.Drawing.Point(363, 267)
        Me.lbl_Label_017.Name = "lbl_Label_017"
        Me.lbl_Label_017.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_017.TabIndex = 62
        Me.lbl_Label_017.Text = "E-mailアドレス２"
        '
        'lbl_Label_018
        '
        Me.lbl_Label_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_018.Location = New System.Drawing.Point(363, 289)
        Me.lbl_Label_018.Name = "lbl_Label_018"
        Me.lbl_Label_018.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_018.TabIndex = 65
        Me.lbl_Label_018.Text = "ホームページアドレス"
        '
        'lbl_Label_021
        '
        Me.lbl_Label_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_021.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_021.Location = New System.Drawing.Point(363, 378)
        Me.lbl_Label_021.Name = "lbl_Label_021"
        Me.lbl_Label_021.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_021.TabIndex = 77
        Me.lbl_Label_021.Text = "口座（番号）"
        '
        'lbl_Label_022
        '
        Me.lbl_Label_022.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_022.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_022.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_022.Location = New System.Drawing.Point(363, 400)
        Me.lbl_Label_022.Name = "lbl_Label_022"
        Me.lbl_Label_022.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_022.TabIndex = 78
        Me.lbl_Label_022.Text = "口座（名義）"
        '
        'lbl_ProcExp_000
        '
        Me.lbl_ProcExp_000.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcExp_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcExp_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcExp_000.ForeColor = System.Drawing.Color.Navy
        Me.lbl_ProcExp_000.Location = New System.Drawing.Point(28, 80)
        Me.lbl_ProcExp_000.Name = "lbl_ProcExp_000"
        Me.lbl_ProcExp_000.Size = New System.Drawing.Size(217, 12)
        Me.lbl_ProcExp_000.TabIndex = 46
        Me.lbl_ProcExp_000.Text = "店舗情報を設定してください。"
        '
        'img_ProcExp_000
        '
        Me.img_ProcExp_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.img_ProcExp_000.Image = CType(resources.GetObject("img_ProcExp_000.Image"), System.Drawing.Image)
        Me.img_ProcExp_000.Location = New System.Drawing.Point(12, 80)
        Me.img_ProcExp_000.Name = "img_ProcExp_000"
        Me.img_ProcExp_000.Size = New System.Drawing.Size(12, 12)
        Me.img_ProcExp_000.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.img_ProcExp_000.TabIndex = 93
        Me.img_ProcExp_000.TabStop = False
        '
        'lbl_ProcName
        '
        Me.lbl_ProcName.AutoSize = True
        Me.lbl_ProcName.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ProcName.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ProcName.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_ProcName.ForeColor = System.Drawing.Color.Black
        Me.lbl_ProcName.Location = New System.Drawing.Point(4, 56)
        Me.lbl_ProcName.Name = "lbl_ProcName"
        Me.lbl_ProcName.Size = New System.Drawing.Size(128, 16)
        Me.lbl_ProcName.TabIndex = 44
        Me.lbl_ProcName.Text = "【店舗情報登録】"
        '
        'lbl_ScreenId
        '
        Me.lbl_ScreenId.AutoSize = True
        Me.lbl_ScreenId.BackColor = System.Drawing.SystemColors.Control
        Me.lbl_ScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_ScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ScreenId.ForeColor = System.Drawing.Color.Black
        Me.lbl_ScreenId.Location = New System.Drawing.Point(712, 56)
        Me.lbl_ScreenId.Name = "lbl_ScreenId"
        Me.lbl_ScreenId.Size = New System.Drawing.Size(52, 13)
        Me.lbl_ScreenId.TabIndex = 45
        Me.lbl_ScreenId.Text = "ID：TM02"
        '
        'lbl_Notes
        '
        Me.lbl_Notes.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Notes.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Notes.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Notes.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Notes.Location = New System.Drawing.Point(644, 109)
        Me.lbl_Notes.Name = "lbl_Notes"
        Me.lbl_Notes.Size = New System.Drawing.Size(156, 19)
        Me.lbl_Notes.TabIndex = 47
        Me.lbl_Notes.Text = "*の項目は必須入力です。"
        '
        'lbl_Label_024
        '
        Me.lbl_Label_024.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_024.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_024.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_024.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_024.Location = New System.Drawing.Point(44, 467)
        Me.lbl_Label_024.Name = "lbl_Label_024"
        Me.lbl_Label_024.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_024.TabIndex = 84
        Me.lbl_Label_024.Text = "メッセージ２"
        '
        'lbl_Label_023
        '
        Me.lbl_Label_023.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_023.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_023.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_023.Location = New System.Drawing.Point(44, 445)
        Me.lbl_Label_023.Name = "lbl_Label_023"
        Me.lbl_Label_023.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_023.TabIndex = 83
        Me.lbl_Label_023.Text = "メッセージ１"
        '
        'lbl_Label_028
        '
        Me.lbl_Label_028.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbl_Label_028.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lbl_Label_028.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lbl_Label_028.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_Label_028.Location = New System.Drawing.Point(363, 423)
        Me.lbl_Label_028.Name = "lbl_Label_028"
        Me.lbl_Label_028.Size = New System.Drawing.Size(132, 12)
        Me.lbl_Label_028.TabIndex = 94
        Me.lbl_Label_028.Text = "適格事業者登録番号"
        '
        'imtxt_ShopInf_017
        '
        Me.imtxt_ShopInf_017.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxt_ShopInf_017.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_ShopInf_017.Format = "T0123456789012"
        Me.imtxt_ShopInf_017.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxt_ShopInf_017.Location = New System.Drawing.Point(503, 421)
        Me.imtxt_ShopInf_017.MaxLength = 14
        Me.imtxt_ShopInf_017.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_ShopInf_017.Name = "imtxt_ShopInf_017"
        Me.imtxt_ShopInf_017.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_ShopInf_017.Size = New System.Drawing.Size(157, 18)
        Me.imtxt_ShopInf_017.TabIndex = 95
        Me.imtxt_ShopInf_017.Text = "T"
        '
        'frmTM02
        '
        Me.AcceptButton = Me.btn_Regist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxt_ShopInf_017)
        Me.Controls.Add(Me.lbl_Label_028)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.cbo_Cbo)
        Me.Controls.Add(Me.img_Logo)
        Me.Controls.Add(Me.fra_Opt)
        Me.Controls.Add(Me.img_HdCopyIco)
        Me.Controls.Add(Me.btn_BackMenu)
        Me.Controls.Add(Me.btn_Regist)
        Me.Controls.Add(Me.imtxt_ShopInf_014)
        Me.Controls.Add(Me.imtxt_ShopInf_015)
        Me.Controls.Add(Me.impst_ShopInf)
        Me.Controls.Add(Me.imtxt_ShopInf_004)
        Me.Controls.Add(Me.imtxt_ShopInf_005)
        Me.Controls.Add(Me.imtxt_ShopInf_006)
        Me.Controls.Add(Me.imtxt_ShopInf_007)
        Me.Controls.Add(Me.imtxt_ShopInf_008)
        Me.Controls.Add(Me.imtxt_ShopInf_009)
        Me.Controls.Add(Me.imtxt_ShopInf_010)
        Me.Controls.Add(Me.imtxt_ShopInf_011)
        Me.Controls.Add(Me.imtxt_ShopInf_012)
        Me.Controls.Add(Me.imtxt_ShopInf_013)
        Me.Controls.Add(Me.imtxt_ShopInf_001)
        Me.Controls.Add(Me.imtxt_ShopInf_002)
        Me.Controls.Add(Me.imtxt_ShopInf_003)
        Me.Controls.Add(Me.imnum_ShopInf_002)
        Me.Controls.Add(Me.imnum_ShopInf_004)
        Me.Controls.Add(Me.imnum_ShopInf_005)
        Me.Controls.Add(Me.imnum_ShopInf_006)
        Me.Controls.Add(Me.imnum_ShopInf_007)
        Me.Controls.Add(Me.imnum_ShopInf_008)
        Me.Controls.Add(Me.imnum_ShopInf_001)
        Me.Controls.Add(Me.imnum_ShopInf_003)
        Me.Controls.Add(Me.imnum_ShopInf_000)
        Me.Controls.Add(Me.cbo_GW)
        Me.Controls.Add(Me.imtxt_ShopInf_016)
        Me.Controls.Add(Me.lbl_Label_027)
        Me.Controls.Add(Me.lbl_Label_026)
        Me.Controls.Add(Me.lbl_Label_025)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lbl_Label_000)
        Me.Controls.Add(Me.lbl_Label_011)
        Me.Controls.Add(Me.lbl_Unit_008)
        Me.Controls.Add(Me.lbl_Unit_007)
        Me.Controls.Add(Me.lbl_Unit_006)
        Me.Controls.Add(Me.lbl_Unit_005)
        Me.Controls.Add(Me.lbl_Unit_004)
        Me.Controls.Add(Me.lbl_OptLabel)
        Me.Controls.Add(Me.lbl_Label_010)
        Me.Controls.Add(Me.lbl_Label_009)
        Me.Controls.Add(Me.lbl_Label_008)
        Me.Controls.Add(Me.lbl_Label_007)
        Me.Controls.Add(Me.lbl_Label_002)
        Me.Controls.Add(Me.lbl_Label_001)
        Me.Controls.Add(Me.lbl_Label_005)
        Me.Controls.Add(Me.lbl_Unit_001)
        Me.Controls.Add(Me.lbl_Unit_003)
        Me.Controls.Add(Me.lbl_Label_003)
        Me.Controls.Add(Me.lbl_Unit_000)
        Me.Controls.Add(Me.lbl_Label_004)
        Me.Controls.Add(Me.lbl_Label_006)
        Me.Controls.Add(Me.lbl_Unit_002)
        Me.Controls.Add(Me.lbl_Label_013)
        Me.Controls.Add(Me.lbl_Label_014)
        Me.Controls.Add(Me.lbl_Label_015)
        Me.Controls.Add(Me.lbl_Label_012)
        Me.Controls.Add(Me.lbl_CboLabel)
        Me.Controls.Add(Me.lbl_Label_020)
        Me.Controls.Add(Me.lbl_Label_019)
        Me.Controls.Add(Me.lbl_Label_016)
        Me.Controls.Add(Me.lbl_Label_017)
        Me.Controls.Add(Me.lbl_Label_018)
        Me.Controls.Add(Me.lbl_Label_021)
        Me.Controls.Add(Me.lbl_Label_022)
        Me.Controls.Add(Me.lbl_ProcExp_000)
        Me.Controls.Add(Me.img_ProcExp_000)
        Me.Controls.Add(Me.lbl_ProcName)
        Me.Controls.Add(Me.lbl_ScreenId)
        Me.Controls.Add(Me.lbl_Notes)
        Me.Controls.Add(Me.lbl_Label_024)
        Me.Controls.Add(Me.lbl_Label_023)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 店舗情報登録"
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.img_Logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.img_Logo.ResumeLayout(False)
        Me.fra_Opt.ResumeLayout(False)
        CType(Me.imtxt_ShopInf_014, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_015, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.impst_ShopInf, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_009, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_010, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_011, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_012, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_013, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_007, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_008, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnum_ShopInf_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_016, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.img_ProcExp_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_ShopInf_017, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Public WithEvents lbl_Label_028 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxt_ShopInf_017 As GrapeCity.Win.Editors.GcTextBox

#End Region


End Class
