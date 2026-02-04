Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK02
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
        Me.optUsedcd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsedcd_000, optUsedcd_001, optUsedcd_002)
        Me.optSpr_typecd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSpr_typecd_002, optSpr_typecd_001, optSpr_typecd_000)
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_002, btnAplMenu_001, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007, btnAplMenu_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_011, Label1_008, Label1_002, Label1_004, Label1_015, Label1_010, Label1_009, Label1_007, Label1_006, Label1_003, Label1_000, Label1_001, Label1_013, Label1_017, Label1_014, Label1_018, Label1_030, Label1_016, Label1_005, Label1_012)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_000, Label_Info_001)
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

    Public optUsedcd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optSpr_typecd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optUsedcd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSpr_typecd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSpr_typecd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSpr_typecd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents imnumTed_S As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imtxtFrmno_S As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmhed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents xcbGDS_001 As System.Windows.Forms.ComboBox
    Public WithEvents xdrGDStype As System.Windows.Forms.ComboBox
    Public WithEvents imdateSTC As GrapeCity.Win.Editors.GcDate
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents xdrMaker As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_002 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_003 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_004 As System.Windows.Forms.ComboBox
    Public WithEvents xdrCatCtg As System.Windows.Forms.ComboBox
    Public WithEvents xdrStrCtg As System.Windows.Forms.ComboBox
    Public WithEvents imtxtFrmno_E As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imnumTed_E As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK02))
        Dim NumberSignDisplayField3 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField3 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange3 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim NumberSignDisplayField4 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField4 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange4 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optUsedcd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSpr_typecd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSpr_typecd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSpr_typecd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.FgrdList = New OvrFlxGrd
        Me.imnumTed_S = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imtxtFrmno_S = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmhed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.xcbGDS_001 = New System.Windows.Forms.ComboBox
        Me.xdrGDStype = New System.Windows.Forms.ComboBox
        Me.imdateSTC = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.xdrMaker = New System.Windows.Forms.ComboBox
        Me.xcbGDS_002 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_003 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_004 = New System.Windows.Forms.ComboBox
        Me.xdrCatCtg = New System.Windows.Forms.ComboBox
        Me.xdrStrCtg = New System.Windows.Forms.ComboBox
        Me.imtxtFrmno_E = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imnumTed_E = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.btnGdsHst = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumTed_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdateSTC, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumTed_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.optUsedcd_000)
        Me.Frame2.Controls.Add(Me.optUsedcd_001)
        Me.Frame2.Controls.Add(Me.optUsedcd_002)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(144, 155)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(239, 20)
        Me.Frame2.TabIndex = 21
        Me.Frame2.Text = "Frame2"
        '
        'optUsedcd_000
        '
        Me.optUsedcd_000.BackColor = System.Drawing.Color.White
        Me.optUsedcd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_000.Location = New System.Drawing.Point(0, 0)
        Me.optUsedcd_000.Name = "optUsedcd_000"
        Me.optUsedcd_000.Size = New System.Drawing.Size(49, 20)
        Me.optUsedcd_000.TabIndex = 4
        Me.optUsedcd_000.Text = "新車"
        Me.optUsedcd_000.UseVisualStyleBackColor = False
        '
        'optUsedcd_001
        '
        Me.optUsedcd_001.BackColor = System.Drawing.Color.White
        Me.optUsedcd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_001.Location = New System.Drawing.Point(88, 0)
        Me.optUsedcd_001.Name = "optUsedcd_001"
        Me.optUsedcd_001.Size = New System.Drawing.Size(70, 20)
        Me.optUsedcd_001.TabIndex = 5
        Me.optUsedcd_001.Text = "中古車"
        Me.optUsedcd_001.UseVisualStyleBackColor = False
        '
        'optUsedcd_002
        '
        Me.optUsedcd_002.BackColor = System.Drawing.Color.White
        Me.optUsedcd_002.Checked = True
        Me.optUsedcd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_002.Location = New System.Drawing.Point(176, 0)
        Me.optUsedcd_002.Name = "optUsedcd_002"
        Me.optUsedcd_002.Size = New System.Drawing.Size(72, 20)
        Me.optUsedcd_002.TabIndex = 6
        Me.optUsedcd_002.TabStop = True
        Me.optUsedcd_002.Text = "指定無し"
        Me.optUsedcd_002.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optSpr_typecd_002)
        Me.Frame1.Controls.Add(Me.optSpr_typecd_001)
        Me.Frame1.Controls.Add(Me.optSpr_typecd_000)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(147, 104)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(239, 20)
        Me.Frame1.TabIndex = 20
        Me.Frame1.Text = "Frame1"
        '
        'optSpr_typecd_002
        '
        Me.optSpr_typecd_002.BackColor = System.Drawing.Color.White
        Me.optSpr_typecd_002.Checked = True
        Me.optSpr_typecd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSpr_typecd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSpr_typecd_002.Location = New System.Drawing.Point(176, 0)
        Me.optSpr_typecd_002.Name = "optSpr_typecd_002"
        Me.optSpr_typecd_002.Size = New System.Drawing.Size(72, 20)
        Me.optSpr_typecd_002.TabIndex = 2
        Me.optSpr_typecd_002.TabStop = True
        Me.optSpr_typecd_002.Text = "指定無し"
        Me.optSpr_typecd_002.UseVisualStyleBackColor = False
        '
        'optSpr_typecd_001
        '
        Me.optSpr_typecd_001.BackColor = System.Drawing.Color.White
        Me.optSpr_typecd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSpr_typecd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSpr_typecd_001.Location = New System.Drawing.Point(88, 0)
        Me.optSpr_typecd_001.Name = "optSpr_typecd_001"
        Me.optSpr_typecd_001.Size = New System.Drawing.Size(57, 20)
        Me.optSpr_typecd_001.TabIndex = 1
        Me.optSpr_typecd_001.Text = "委託"
        Me.optSpr_typecd_001.UseVisualStyleBackColor = False
        '
        'optSpr_typecd_000
        '
        Me.optSpr_typecd_000.BackColor = System.Drawing.Color.White
        Me.optSpr_typecd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSpr_typecd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSpr_typecd_000.Location = New System.Drawing.Point(0, 0)
        Me.optSpr_typecd_000.Name = "optSpr_typecd_000"
        Me.optSpr_typecd_000.Size = New System.Drawing.Size(49, 20)
        Me.optSpr_typecd_000.TabIndex = 0
        Me.optSpr_typecd_000.Text = "買取"
        Me.optSpr_typecd_000.UseVisualStyleBackColor = False
        '
        'FgrdList
        '
        Me.FgrdList.Location = New System.Drawing.Point(16, 320)
        'Me.FgrdList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdList.Name = "FgrdList"
        'Me.FgrdList.OcxState = CType(resources.GetObject("FgrdList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdList.Size = New System.Drawing.Size(761, 201)
        Me.FgrdList.TabIndex = 43
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        '
        'imnumTed_S
        '
        Me.imnumTed_S.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField3.GroupSizes = New Integer() {0}
        Me.imnumTed_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField3, NumberIntegerPartDisplayField3})
        Me.imnumTed_S.Fields.DecimalPart.MaxDigits = 0
        Me.imnumTed_S.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumTed_S.Fields.IntegerPart.MaxDigits = 4
        Me.imnumTed_S.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumTed_S.Location = New System.Drawing.Point(536, 128)
        Me.imnumTed_S.Name = "imnumTed_S"
        Me.GcShortcut1.SetShortcuts(Me.imnumTed_S, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumTed_S, Object), CType(Me.imnumTed_S, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumTed_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumTed_S.Size = New System.Drawing.Size(113, 19)
        Me.imnumTed_S.Spin.AllowSpin = False
        Me.imnumTed_S.TabIndex = 12
        InvalidRange3.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange3.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumTed_S).AddRange(New Object() {InvalidRange3})
        Me.imnumTed_S.Value = Nothing
        Me.imnumTed_S.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imtxtFrmno_S
        '
        Me.imtxtFrmno_S.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_S.Format = "A9@"
        Me.imtxtFrmno_S.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_S.Location = New System.Drawing.Point(536, 224)
        Me.imtxtFrmno_S.MaxLength = 20
        Me.imtxtFrmno_S.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_S.Name = "imtxtFrmno_S"
        Me.imtxtFrmno_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_S.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmno_S.TabIndex = 17
        '
        'imtxtFrmhed
        '
        Me.imtxtFrmhed.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmhed.Format = "A9@"
        Me.imtxtFrmhed.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmhed.Location = New System.Drawing.Point(536, 200)
        Me.imtxtFrmhed.MaxLength = 20
        Me.imtxtFrmhed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmhed.Name = "imtxtFrmhed"
        Me.imtxtFrmhed.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmhed.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmhed.TabIndex = 16
        '
        'xcbGDS_001
        '
        Me.xcbGDS_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_001.Location = New System.Drawing.Point(144, 200)
        Me.xcbGDS_001.Name = "xcbGDS_001"
        Me.xcbGDS_001.Size = New System.Drawing.Size(241, 20)
        Me.xcbGDS_001.TabIndex = 8
        '
        'xdrGDStype
        '
        Me.xdrGDStype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrGDStype.Location = New System.Drawing.Point(144, 128)
        Me.xdrGDStype.Name = "xdrGDStype"
        Me.xdrGDStype.Size = New System.Drawing.Size(241, 20)
        Me.xdrGDStype.TabIndex = 3
        '
        'imdateSTC
        '
        Me.imdateSTC.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imdateSTC.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imdateSTC.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imdateSTC.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imdateSTC.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdateSTC.Location = New System.Drawing.Point(536, 248)
        Me.imdateSTC.Name = "imdateSTC"
        Me.imdateSTC.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdateSTC.SingleBorderColor = System.Drawing.Color.Black
        Me.imdateSTC.Size = New System.Drawing.Size(113, 18)
        Me.imdateSTC.Spin.AllowSpin = False
        Me.imdateSTC.TabIndex = 19
        Me.imdateSTC.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(769, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 40
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSearch.Location = New System.Drawing.Point(696, 247)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnSearch.TabIndex = 41
        Me.btnSearch.TabStop = False
        Me.btnSearch.Text = "SSCommand3"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPrint.BackColor = System.Drawing.SystemColors.Control
        Me.btnPrint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnPrint.Location = New System.Drawing.Point(360, 528)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnPrint.Size = New System.Drawing.Size(76, 38)
        Me.btnPrint.TabIndex = 22
        Me.btnPrint.TabStop = False
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnBackMenu
        '
        Me.btnBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.TabIndex = 42
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "Close"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'xdrMaker
        '
        Me.xdrMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrMaker.Location = New System.Drawing.Point(144, 176)
        Me.xdrMaker.Name = "xdrMaker"
        Me.xdrMaker.Size = New System.Drawing.Size(241, 20)
        Me.xdrMaker.TabIndex = 7
        '
        'xcbGDS_002
        '
        Me.xcbGDS_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_002.Location = New System.Drawing.Point(144, 224)
        Me.xcbGDS_002.Name = "xcbGDS_002"
        Me.xcbGDS_002.Size = New System.Drawing.Size(241, 20)
        Me.xcbGDS_002.TabIndex = 9
        '
        'xcbGDS_003
        '
        Me.xcbGDS_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_003.Location = New System.Drawing.Point(144, 248)
        Me.xcbGDS_003.Name = "xcbGDS_003"
        Me.xcbGDS_003.Size = New System.Drawing.Size(241, 20)
        Me.xcbGDS_003.TabIndex = 10
        '
        'xcbGDS_004
        '
        Me.xcbGDS_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_004.Location = New System.Drawing.Point(144, 272)
        Me.xcbGDS_004.Name = "xcbGDS_004"
        Me.xcbGDS_004.Size = New System.Drawing.Size(241, 20)
        Me.xcbGDS_004.TabIndex = 11
        '
        'xdrCatCtg
        '
        Me.xdrCatCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrCatCtg.Location = New System.Drawing.Point(536, 152)
        Me.xdrCatCtg.Name = "xdrCatCtg"
        Me.xdrCatCtg.Size = New System.Drawing.Size(241, 20)
        Me.xdrCatCtg.TabIndex = 14
        '
        'xdrStrCtg
        '
        Me.xdrStrCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrStrCtg.Location = New System.Drawing.Point(536, 176)
        Me.xdrStrCtg.Name = "xdrStrCtg"
        Me.xdrStrCtg.Size = New System.Drawing.Size(241, 20)
        Me.xdrStrCtg.TabIndex = 15
        '
        'imtxtFrmno_E
        '
        Me.imtxtFrmno_E.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_E.Format = "A9@"
        Me.imtxtFrmno_E.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_E.Location = New System.Drawing.Point(664, 224)
        Me.imtxtFrmno_E.MaxLength = 20
        Me.imtxtFrmno_E.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_E.Name = "imtxtFrmno_E"
        Me.imtxtFrmno_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_E.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmno_E.TabIndex = 18
        '
        'imnumTed_E
        '
        NumberIntegerPartDisplayField4.GroupSizes = New Integer() {0}
        Me.imnumTed_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField4, NumberIntegerPartDisplayField4})
        Me.imnumTed_E.Fields.DecimalPart.MaxDigits = 0
        Me.imnumTed_E.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumTed_E.Fields.IntegerPart.MaxDigits = 4
        Me.imnumTed_E.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumTed_E.Location = New System.Drawing.Point(664, 128)
        Me.imnumTed_E.Name = "imnumTed_E"
        Me.GcShortcut1.SetShortcuts(Me.imnumTed_E, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumTed_E, Object), CType(Me.imnumTed_E, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumTed_E.Size = New System.Drawing.Size(113, 19)
        Me.imnumTed_E.Spin.AllowSpin = False
        Me.imnumTed_E.TabIndex = 13
        InvalidRange4.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange4.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumTed_E).AddRange(New Object() {InvalidRange4})
        Me.imnumTed_E.Value = Nothing
        Me.imnumTed_E.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Control
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_002)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_001)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_003)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_004)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_005)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_006)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_007)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_000)
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 50)
        Me.imgHondalogo.TabIndex = 31
        Me.imgHondalogo.TabStop = False
        '
        'btnAplMenu_002
        '
        Me.btnAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.btnAplMenu_002.Name = "btnAplMenu_002"
        Me.btnAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_002.TabIndex = 32
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.Text = "SSCommand1"
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
        '
        'btnAplMenu_001
        '
        Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_001.Location = New System.Drawing.Point(720, 0)
        Me.btnAplMenu_001.Name = "btnAplMenu_001"
        Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.Size = New System.Drawing.Size(32, 50)
        Me.btnAplMenu_001.TabIndex = 34
        Me.btnAplMenu_001.TabStop = False
        Me.btnAplMenu_001.Text = "SSCommand1"
        Me.btnAplMenu_001.UseVisualStyleBackColor = False
        '
        'btnAplMenu_003
        '
        Me.btnAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.btnAplMenu_003.Name = "btnAplMenu_003"
        Me.btnAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_003.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_003.TabIndex = 35
        Me.btnAplMenu_003.TabStop = False
        Me.btnAplMenu_003.Text = "SSCommand1"
        Me.btnAplMenu_003.UseVisualStyleBackColor = False
        '
        'btnAplMenu_004
        '
        Me.btnAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.btnAplMenu_004.Name = "btnAplMenu_004"
        Me.btnAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_004.TabIndex = 36
        Me.btnAplMenu_004.TabStop = False
        Me.btnAplMenu_004.Text = "SSCommand1"
        Me.btnAplMenu_004.UseVisualStyleBackColor = False
        '
        'btnAplMenu_005
        '
        Me.btnAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.btnAplMenu_005.Name = "btnAplMenu_005"
        Me.btnAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_005.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_005.TabIndex = 37
        Me.btnAplMenu_005.TabStop = False
        Me.btnAplMenu_005.Text = "SSCommand1"
        Me.btnAplMenu_005.UseVisualStyleBackColor = False
        '
        'btnAplMenu_006
        '
        Me.btnAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_006.Location = New System.Drawing.Point(556, 0)
        Me.btnAplMenu_006.Name = "btnAplMenu_006"
        Me.btnAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_006.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_006.TabIndex = 38
        Me.btnAplMenu_006.TabStop = False
        Me.btnAplMenu_006.Text = "SSCommand1"
        Me.btnAplMenu_006.UseVisualStyleBackColor = False
        '
        'btnAplMenu_007
        '
        Me.btnAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_007.Location = New System.Drawing.Point(636, 0)
        Me.btnAplMenu_007.Name = "btnAplMenu_007"
        Me.btnAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_007.Size = New System.Drawing.Size(79, 50)
        Me.btnAplMenu_007.TabIndex = 39
        Me.btnAplMenu_007.TabStop = False
        Me.btnAplMenu_007.Text = "SSCommand1"
        Me.btnAplMenu_007.UseVisualStyleBackColor = False
        '
        'btnAplMenu_000
        '
        Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btnAplMenu_000.Name = "btnAplMenu_000"
        Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.Size = New System.Drawing.Size(32, 50)
        Me.btnAplMenu_000.TabIndex = 33
        Me.btnAplMenu_000.TabStop = False
        Me.btnAplMenu_000.Text = "SSCommand1"
        Me.btnAplMenu_000.UseVisualStyleBackColor = False
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(408, 226)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(121, 12)
        Me.Label1_011.TabIndex = 60
        Me.Label1_011.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(408, 178)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(121, 12)
        Me.Label1_008.TabIndex = 59
        Me.Label1_008.Text = "自店カテゴリ"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(408, 155)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 58
        Me.Label1_002.Text = "カタログカテゴリ"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 130)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(121, 12)
        Me.Label1_004.TabIndex = 57
        Me.Label1_004.Text = "商品区分"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(16, 155)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(121, 12)
        Me.Label1_015.TabIndex = 56
        Me.Label1_015.Text = "新中区分"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(16, 178)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(121, 12)
        Me.Label1_010.TabIndex = 55
        Me.Label1_010.Text = "メーカー"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(408, 202)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(121, 12)
        Me.Label1_009.TabIndex = 54
        Me.Label1_009.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 250)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 53
        Me.Label1_007.Text = "カラー"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(16, 274)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(121, 12)
        Me.Label1_006.TabIndex = 52
        Me.Label1_006.Text = "年式"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(16, 202)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 51
        Me.Label1_003.Text = "機種"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 226)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 50
        Me.Label1_000.Text = "タイプ"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(408, 130)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 49
        Me.Label1_001.Text = "排気量"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(408, 250)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(121, 12)
        Me.Label1_013.TabIndex = 48
        Me.Label1_013.Text = "在庫基準日"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(16, 104)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(121, 12)
        Me.Label1_017.TabIndex = 47
        Me.Label1_017.Text = "仕入区分"
        '
        'lblTotalRec
        '
        Me.lblTotalRec.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec.Location = New System.Drawing.Point(686, 304)
        Me.lblTotalRec.Name = "lblTotalRec"
        Me.lblTotalRec.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec.TabIndex = 46
        Me.lblTotalRec.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(630, 304)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(51, 12)
        Me.Label1_014.TabIndex = 45
        Me.Label1_014.Text = "総件数："
        Me.Label1_014.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(763, 304)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 44
        Me.Label1_018.Text = "件"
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
        Me.Label4.TabIndex = 30
        Me.Label4.Text = "【在庫検索】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(29, 78)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(357, 21)
        Me.lblMes_000.TabIndex = 29
        Me.lblMes_000.Text = "検索条件を指定してください。"
        '
        'Label1_030
        '
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.Color.Black
        Me.Label1_030.Location = New System.Drawing.Point(712, 56)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(50, 13)
        Me.Label1_030.TabIndex = 28
        Me.Label1_030.Text = "ID：ZK02"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 304)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 27
        Me.Label1_016.Text = "検索結果"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 79)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 61
        Me.imgPoint.TabStop = False
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(400, 72)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(393, 20)
        Me.Label_Info_000.TabIndex = 26
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(400, 88)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_001.TabIndex = 25
        Me.Label_Info_001.Text = "（機種に「C50*」と入力した場合、上3桁が「C50」の情報を検索します。）"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(650, 131)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(17, 12)
        Me.Label1_005.TabIndex = 24
        Me.Label1_005.Text = "～"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(650, 227)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(17, 12)
        Me.Label1_012.TabIndex = 23
        Me.Label1_012.Text = "～"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(18, 296)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 62
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(18, 297)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 63
        '
        'btnGdsHst
        '
        Me.btnGdsHst.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsHst.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsHst.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsHst.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsHst.Location = New System.Drawing.Point(16, 528)
        Me.btnGdsHst.Name = "btnGdsHst"
        Me.btnGdsHst.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsHst.Size = New System.Drawing.Size(76, 38)
        Me.btnGdsHst.TabIndex = 22
        Me.btnGdsHst.TabStop = False
        Me.btnGdsHst.Text = "GdsHist"
        Me.btnGdsHst.UseVisualStyleBackColor = False
        '
        'frmZK02
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.imnumTed_S)
        Me.Controls.Add(Me.imtxtFrmno_S)
        Me.Controls.Add(Me.imtxtFrmhed)
        Me.Controls.Add(Me.xcbGDS_001)
        Me.Controls.Add(Me.xdrGDStype)
        Me.Controls.Add(Me.imdateSTC)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnGdsHst)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.xdrMaker)
        Me.Controls.Add(Me.xcbGDS_002)
        Me.Controls.Add(Me.xcbGDS_003)
        Me.Controls.Add(Me.xcbGDS_004)
        Me.Controls.Add(Me.xdrCatCtg)
        Me.Controls.Add(Me.xdrStrCtg)
        Me.Controls.Add(Me.imtxtFrmno_E)
        Me.Controls.Add(Me.imnumTed_E)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_012)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(3, 23)
        Me.MaxButton = False
        Me.Name = "frmZK02"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 在庫検索"
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumTed_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdateSTC, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumTed_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents btnGdsHst As CodeArchitects.VB6Library.VB6SSCommand

#End Region


End Class
