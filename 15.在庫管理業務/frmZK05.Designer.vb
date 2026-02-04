Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK05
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
        Me.Frame1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)(Frame1_001, Frame1_000)
        Me.optBuyer = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optBuyer_001, optBuyer_000, optBuyer_002)
        Me.optUsedcd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsedcd_000, optUsedcd_001, optUsedcd_002)
        Me.optSellStat = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSellStat_000, optSellStat_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_021, Label1_020, Label1_019, Label1_018, Label1_017, Label1_001, Label1_008, Label1_006, Label1_000, Label1_010, Label1_015, Label1_005, Label1_002, Label1_003, Label1_004, Label1_007, Label1_009, Label1_011, Label1_012, Label1_013, Label1_014, Label1_016)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_001, Label_Info_000)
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

    Public Frame1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)
    Public optBuyer As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optUsedcd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optSellStat As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame1_001 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optBuyer_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyer_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyer_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imtxtFrmhed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents xcbGDS_002 As System.Windows.Forms.ComboBox
    Public WithEvents xDrGDStype As System.Windows.Forms.ComboBox
    Public WithEvents imDate_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optUsedcd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1_000 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSellStat_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSellStat_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imDate_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents xdrStrCtg As System.Windows.Forms.ComboBox
    Public WithEvents xdrCatCtg As System.Windows.Forms.ComboBox
    Public WithEvents xdrMaker As System.Windows.Forms.ComboBox
    Public WithEvents xdrBuyer As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_004 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_003 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_001 As System.Windows.Forms.ComboBox
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxtFrmno_S As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmno_E As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imTxtCust As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_021 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_020 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_015 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK05))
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
        Me.Frame1_001 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optBuyer_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyer_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyer_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imtxtFrmhed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.xcbGDS_002 = New System.Windows.Forms.ComboBox
        Me.xDrGDStype = New System.Windows.Forms.ComboBox
        Me.imDate_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.FgrdList = New OvrFlxGrd
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optUsedcd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1_000 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSellStat_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSellStat_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imDate_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.xdrStrCtg = New System.Windows.Forms.ComboBox
        Me.xdrCatCtg = New System.Windows.Forms.ComboBox
        Me.xdrMaker = New System.Windows.Forms.ComboBox
        Me.xdrBuyer = New System.Windows.Forms.ComboBox
        Me.xcbGDS_004 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_003 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_001 = New System.Windows.Forms.ComboBox
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtFrmno_S = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmno_E = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imTxtCust = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_021 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_020 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_015 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Frame1_001.SuspendLayout()
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame2.SuspendLayout()
        Me.Frame1_000.SuspendLayout()
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imTxtCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame1_001
        '
        Me.Frame1_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1_001.BackColor = System.Drawing.Color.White
        Me.Frame1_001.Controls.Add(Me.optBuyer_001)
        Me.Frame1_001.Controls.Add(Me.optBuyer_000)
        Me.Frame1_001.Controls.Add(Me.optBuyer_002)
        Me.Frame1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1_001.Location = New System.Drawing.Point(512, 96)
        Me.Frame1_001.Name = "Frame1_001"
        Me.Frame1_001.Size = New System.Drawing.Size(205, 17)
        Me.Frame1_001.TabIndex = 31
        Me.Frame1_001.Text = "Frame1"
        '
        'optBuyer_001
        '
        Me.optBuyer_001.BackColor = System.Drawing.Color.White
        Me.optBuyer_001.CausesValidation = False
        Me.optBuyer_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyer_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyer_001.Location = New System.Drawing.Point(72, 0)
        Me.optBuyer_001.Name = "optBuyer_001"
        Me.optBuyer_001.Size = New System.Drawing.Size(61, 17)
        Me.optBuyer_001.TabIndex = 33
        Me.optBuyer_001.TabStop = True
        Me.optBuyer_001.Text = "お客様"
        Me.optBuyer_001.UseVisualStyleBackColor = False
        '
        'optBuyer_000
        '
        Me.optBuyer_000.BackColor = System.Drawing.Color.White
        Me.optBuyer_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyer_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyer_000.Location = New System.Drawing.Point(0, 0)
        Me.optBuyer_000.Name = "optBuyer_000"
        Me.optBuyer_000.Size = New System.Drawing.Size(71, 17)
        Me.optBuyer_000.TabIndex = 32
        Me.optBuyer_000.TabStop = True
        Me.optBuyer_000.Text = "仕入先"
        Me.optBuyer_000.UseVisualStyleBackColor = False
        '
        'optBuyer_002
        '
        Me.optBuyer_002.BackColor = System.Drawing.Color.White
        Me.optBuyer_002.CausesValidation = False
        Me.optBuyer_002.Checked = True
        Me.optBuyer_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyer_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyer_002.Location = New System.Drawing.Point(144, 0)
        Me.optBuyer_002.Name = "optBuyer_002"
        Me.optBuyer_002.Size = New System.Drawing.Size(58, 17)
        Me.optBuyer_002.TabIndex = 34
        Me.optBuyer_002.TabStop = True
        Me.optBuyer_002.Text = "全て"
        Me.optBuyer_002.UseVisualStyleBackColor = False
        '
        'imtxtFrmhed
        '
        Me.imtxtFrmhed.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmhed.Format = "A9@"
        Me.imtxtFrmhed.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmhed.Location = New System.Drawing.Point(156, 216)
        Me.imtxtFrmhed.MaxLength = 20
        Me.imtxtFrmhed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmhed.Name = "imtxtFrmhed"
        Me.imtxtFrmhed.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmhed.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmhed.TabIndex = 18
        '
        'xcbGDS_002
        '
        Me.xcbGDS_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_002.Location = New System.Drawing.Point(512, 216)
        Me.xcbGDS_002.Name = "xcbGDS_002"
        Me.xcbGDS_002.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_002.TabIndex = 44
        '
        'xDrGDStype
        '
        Me.xDrGDStype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xDrGDStype.Location = New System.Drawing.Point(156, 120)
        Me.xDrGDStype.Name = "xDrGDStype"
        Me.xDrGDStype.Size = New System.Drawing.Size(201, 20)
        Me.xDrGDStype.TabIndex = 7
        '
        'imDate_S
        '
        Me.imDate_S.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDate_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDate_S.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDate_S.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDate_S.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_S.Location = New System.Drawing.Point(156, 97)
        Me.imDate_S.Name = "imDate_S"
        Me.imDate_S.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDate_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_S.Size = New System.Drawing.Size(93, 18)
        Me.imDate_S.Spin.AllowSpin = False
        Me.imDate_S.TabIndex = 3
        Me.imDate_S.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'FgrdList
        '
        Me.FgrdList.Location = New System.Drawing.Point(16, 320)
        'Me.FgrdList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdList.Name = "FgrdList"
        'Me.FgrdList.OcxState = CType(resources.GetObject("FgrdList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdList.Size = New System.Drawing.Size(754, 201)
        Me.FgrdList.TabIndex = 54
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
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
        Me.Frame2.Location = New System.Drawing.Point(160, 146)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(197, 17)
        Me.Frame2.TabIndex = 9
        Me.Frame2.Text = "Frame1"
        '
        'optUsedcd_000
        '
        Me.optUsedcd_000.BackColor = System.Drawing.Color.White
        Me.optUsedcd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_000.Location = New System.Drawing.Point(0, 0)
        Me.optUsedcd_000.Name = "optUsedcd_000"
        Me.optUsedcd_000.Size = New System.Drawing.Size(49, 17)
        Me.optUsedcd_000.TabIndex = 10
        Me.optUsedcd_000.TabStop = True
        Me.optUsedcd_000.Text = "新車"
        Me.optUsedcd_000.UseVisualStyleBackColor = False
        '
        'optUsedcd_001
        '
        Me.optUsedcd_001.BackColor = System.Drawing.Color.White
        Me.optUsedcd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_001.Location = New System.Drawing.Point(64, 0)
        Me.optUsedcd_001.Name = "optUsedcd_001"
        Me.optUsedcd_001.Size = New System.Drawing.Size(65, 17)
        Me.optUsedcd_001.TabIndex = 11
        Me.optUsedcd_001.TabStop = True
        Me.optUsedcd_001.Text = "中古車"
        Me.optUsedcd_001.UseVisualStyleBackColor = False
        '
        'optUsedcd_002
        '
        Me.optUsedcd_002.BackColor = System.Drawing.Color.White
        Me.optUsedcd_002.Checked = True
        Me.optUsedcd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_002.Location = New System.Drawing.Point(132, 0)
        Me.optUsedcd_002.Name = "optUsedcd_002"
        Me.optUsedcd_002.Size = New System.Drawing.Size(87, 17)
        Me.optUsedcd_002.TabIndex = 12
        Me.optUsedcd_002.TabStop = True
        Me.optUsedcd_002.Text = "指定無し"
        Me.optUsedcd_002.UseVisualStyleBackColor = False
        '
        'Frame1_000
        '
        Me.Frame1_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1_000.BackColor = System.Drawing.Color.White
        Me.Frame1_000.Controls.Add(Me.optSellStat_000)
        Me.Frame1_000.Controls.Add(Me.optSellStat_001)
        Me.Frame1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1_000.Location = New System.Drawing.Point(156, 266)
        Me.Frame1_000.Name = "Frame1_000"
        Me.Frame1_000.Size = New System.Drawing.Size(141, 17)
        Me.Frame1_000.TabIndex = 24
        Me.Frame1_000.Text = "Frame1"
        '
        'optSellStat_000
        '
        Me.optSellStat_000.BackColor = System.Drawing.Color.White
        Me.optSellStat_000.Checked = True
        Me.optSellStat_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSellStat_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSellStat_000.Location = New System.Drawing.Point(0, 0)
        Me.optSellStat_000.Name = "optSellStat_000"
        Me.optSellStat_000.Size = New System.Drawing.Size(49, 17)
        Me.optSellStat_000.TabIndex = 25
        Me.optSellStat_000.TabStop = True
        Me.optSellStat_000.Text = "含む"
        Me.optSellStat_000.UseVisualStyleBackColor = False
        '
        'optSellStat_001
        '
        Me.optSellStat_001.BackColor = System.Drawing.Color.White
        Me.optSellStat_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSellStat_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSellStat_001.Location = New System.Drawing.Point(64, 0)
        Me.optSellStat_001.Name = "optSellStat_001"
        Me.optSellStat_001.Size = New System.Drawing.Size(69, 17)
        Me.optSellStat_001.TabIndex = 26
        Me.optSellStat_001.TabStop = True
        Me.optSellStat_001.Text = "含まない"
        Me.optSellStat_001.UseVisualStyleBackColor = False
        '
        'imDate_E
        '
        Me.imDate_E.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDate_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDate_E.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDate_E.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDate_E.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDate_E.Location = New System.Drawing.Point(264, 97)
        Me.imDate_E.Name = "imDate_E"
        Me.imDate_E.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_E.Size = New System.Drawing.Size(93, 18)
        Me.imDate_E.Spin.AllowSpin = False
        Me.imDate_E.TabIndex = 5
        Me.imDate_E.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'xdrStrCtg
        '
        Me.xdrStrCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrStrCtg.Location = New System.Drawing.Point(156, 192)
        Me.xdrStrCtg.Name = "xdrStrCtg"
        Me.xdrStrCtg.Size = New System.Drawing.Size(201, 20)
        Me.xdrStrCtg.TabIndex = 16
        '
        'xdrCatCtg
        '
        Me.xdrCatCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrCatCtg.Location = New System.Drawing.Point(156, 168)
        Me.xdrCatCtg.Name = "xdrCatCtg"
        Me.xdrCatCtg.Size = New System.Drawing.Size(201, 20)
        Me.xdrCatCtg.TabIndex = 14
        '
        'xdrMaker
        '
        Me.xdrMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrMaker.Location = New System.Drawing.Point(512, 168)
        Me.xdrMaker.Name = "xdrMaker"
        Me.xdrMaker.Size = New System.Drawing.Size(177, 20)
        Me.xdrMaker.TabIndex = 40
        '
        'xdrBuyer
        '
        Me.xdrBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrBuyer.Enabled = False
        Me.xdrBuyer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.xdrBuyer.Location = New System.Drawing.Point(512, 118)
        Me.xdrBuyer.Name = "xdrBuyer"
        Me.xdrBuyer.Size = New System.Drawing.Size(177, 20)
        Me.xdrBuyer.TabIndex = 36
        '
        'xcbGDS_004
        '
        Me.xcbGDS_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_004.Location = New System.Drawing.Point(512, 264)
        Me.xcbGDS_004.Name = "xcbGDS_004"
        Me.xcbGDS_004.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_004.TabIndex = 48
        '
        'xcbGDS_003
        '
        Me.xcbGDS_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_003.Location = New System.Drawing.Point(512, 240)
        Me.xcbGDS_003.Name = "xcbGDS_003"
        Me.xcbGDS_003.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_003.TabIndex = 46
        '
        'xcbGDS_001
        '
        Me.xcbGDS_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_001.Location = New System.Drawing.Point(512, 192)
        Me.xcbGDS_001.Name = "xcbGDS_001"
        Me.xcbGDS_001.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_001.TabIndex = 42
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
        Me.btnHrdCpy.TabIndex = 58
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSearch.Location = New System.Drawing.Point(696, 248)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnSearch.TabIndex = 49
        Me.btnSearch.TabStop = False
        Me.btnSearch.Text = "SSCommand2"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnSelect
        '
        Me.btnSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSelect.BackColor = System.Drawing.SystemColors.Control
        Me.btnSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSelect.Location = New System.Drawing.Point(360, 528)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSelect.Size = New System.Drawing.Size(76, 38)
        Me.btnSelect.TabIndex = 55
        Me.btnSelect.TabStop = False
        Me.btnSelect.Text = "SSCommand3"
        Me.btnSelect.UseVisualStyleBackColor = False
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
        Me.btnBackMenu.TabIndex = 56
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'imtxtFrmno_S
        '
        Me.imtxtFrmno_S.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_S.Format = "A9@"
        Me.imtxtFrmno_S.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_S.Location = New System.Drawing.Point(156, 240)
        Me.imtxtFrmno_S.MaxLength = 20
        Me.imtxtFrmno_S.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_S.Name = "imtxtFrmno_S"
        Me.imtxtFrmno_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_S.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_S.TabIndex = 20
        '
        'imtxtFrmno_E
        '
        Me.imtxtFrmno_E.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_E.Format = "A9@"
        Me.imtxtFrmno_E.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_E.Location = New System.Drawing.Point(264, 240)
        Me.imtxtFrmno_E.MaxLength = 20
        Me.imtxtFrmno_E.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_E.Name = "imtxtFrmno_E"
        Me.imtxtFrmno_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_E.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_E.TabIndex = 22
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Control
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 50)
        Me.imgHondalogo.TabIndex = 57
        Me.imgHondalogo.TabStop = False
        '
        'imTxtCust
        '
        Me.imTxtCust.AutoConvert = False
        Me.imTxtCust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.imTxtCust.CausesValidation = False
        Me.imTxtCust.DisabledBackColor = System.Drawing.Color.White
        Me.imTxtCust.Enabled = False
        Me.imTxtCust.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imTxtCust.Location = New System.Drawing.Point(512, 143)
        Me.imTxtCust.MaxLength = 82
        Me.imTxtCust.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imTxtCust.Name = "imTxtCust"
        Me.imTxtCust.SingleBorderColor = System.Drawing.Color.Black
        Me.imTxtCust.Size = New System.Drawing.Size(177, 20)
        Me.imTxtCust.TabIndex = 38
        '
        'Label1_021
        '
        Me.Label1_021.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_021.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_021.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_021.Location = New System.Drawing.Point(400, 149)
        Me.Label1_021.Name = "Label1_021"
        Me.Label1_021.Size = New System.Drawing.Size(109, 12)
        Me.Label1_021.TabIndex = 37
        Me.Label1_021.Text = "お客様名"
        '
        'Label1_020
        '
        Me.Label1_020.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_020.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_020.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_020.Location = New System.Drawing.Point(400, 101)
        Me.Label1_020.Name = "Label1_020"
        Me.Label1_020.Size = New System.Drawing.Size(109, 12)
        Me.Label1_020.TabIndex = 30
        Me.Label1_020.Text = "仕入先区分"
        '
        'lblTotalRec
        '
        Me.lblTotalRec.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec.Location = New System.Drawing.Point(679, 302)
        Me.lblTotalRec.Name = "lblTotalRec"
        Me.lblTotalRec.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec.TabIndex = 52
        Me.lblTotalRec.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(623, 302)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(51, 12)
        Me.Label1_019.TabIndex = 51
        Me.Label1_019.Text = "総件数："
        Me.Label1_019.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(756, 302)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 53
        Me.Label1_018.Text = "件"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(400, 72)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_001.TabIndex = 28
        Me.Label_Info_001.Text = "（機種に「C50*」と入力した場合、上3桁が「C50」の情報を検索します。）"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(400, 56)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(306, 20)
        Me.Label_Info_000.TabIndex = 27
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label1_017
        '
        Me.Label1_017.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_017.Location = New System.Drawing.Point(36, 268)
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(117, 12)
        Me.Label1_017.TabIndex = 23
        Me.Label1_017.Text = "売上済車両"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(36, 101)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(117, 12)
        Me.Label1_001.TabIndex = 2
        Me.Label1_001.Text = "仕入年月日"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(250, 101)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 4
        Me.Label1_008.Text = "～"
        '
        'Label1_006
        '
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.ForeColor = System.Drawing.Color.Black
        Me.Label1_006.Location = New System.Drawing.Point(712, 56)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(50, 13)
        Me.Label1_006.TabIndex = 29
        Me.Label1_006.Text = "ID：ZK05"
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
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【仕入検索】"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 79)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 59
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(34, 78)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_000.TabIndex = 1
        Me.lblMes_000.Text = "検索条件を指定してください。"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 304)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(97, 12)
        Me.Label1_000.TabIndex = 50
        Me.Label1_000.Text = "仕入車両一覧"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(400, 125)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(109, 12)
        Me.Label1_010.TabIndex = 35
        Me.Label1_010.Text = "仕入先"
        '
        'Label1_015
        '
        Me.Label1_015.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_015.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_015.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_015.Location = New System.Drawing.Point(36, 147)
        Me.Label1_015.Name = "Label1_015"
        Me.Label1_015.Size = New System.Drawing.Size(117, 12)
        Me.Label1_015.TabIndex = 8
        Me.Label1_015.Text = "新中区分"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(36, 123)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(117, 12)
        Me.Label1_005.TabIndex = 6
        Me.Label1_005.Text = "商品区分"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(400, 220)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(109, 12)
        Me.Label1_002.TabIndex = 43
        Me.Label1_002.Text = "タイプ"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(400, 196)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(109, 12)
        Me.Label1_003.TabIndex = 41
        Me.Label1_003.Text = "機種"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(400, 268)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(109, 12)
        Me.Label1_004.TabIndex = 47
        Me.Label1_004.Text = "年式"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(400, 244)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(109, 12)
        Me.Label1_007.TabIndex = 45
        Me.Label1_007.Text = "カラー"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(400, 172)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(109, 12)
        Me.Label1_009.TabIndex = 39
        Me.Label1_009.Text = "メーカー"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(36, 219)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(117, 12)
        Me.Label1_011.TabIndex = 17
        Me.Label1_011.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(36, 171)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(121, 12)
        Me.Label1_012.TabIndex = 13
        Me.Label1_012.Text = "カタログカテゴリ"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(36, 195)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(117, 12)
        Me.Label1_013.TabIndex = 15
        Me.Label1_013.Text = "自店カテゴリ"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(36, 243)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(117, 12)
        Me.Label1_014.TabIndex = 19
        Me.Label1_014.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(250, 243)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(17, 12)
        Me.Label1_016.TabIndex = 21
        Me.Label1_016.Text = "～"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(16, 294)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 61
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(16, 295)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 62
        '
        'frmZK05
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Frame1_001)
        Me.Controls.Add(Me.imtxtFrmhed)
        Me.Controls.Add(Me.xcbGDS_002)
        Me.Controls.Add(Me.xDrGDStype)
        Me.Controls.Add(Me.imDate_S)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1_000)
        Me.Controls.Add(Me.imDate_E)
        Me.Controls.Add(Me.xdrStrCtg)
        Me.Controls.Add(Me.xdrCatCtg)
        Me.Controls.Add(Me.xdrMaker)
        Me.Controls.Add(Me.xdrBuyer)
        Me.Controls.Add(Me.xcbGDS_004)
        Me.Controls.Add(Me.xcbGDS_003)
        Me.Controls.Add(Me.xcbGDS_001)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnSelect)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.imtxtFrmno_S)
        Me.Controls.Add(Me.imtxtFrmno_E)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imTxtCust)
        Me.Controls.Add(Me.Label1_021)
        Me.Controls.Add(Me.Label1_020)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label1_017)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_015)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_016)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmZK05"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "仕入管理 - 仕入検索"
        Me.Frame1_001.ResumeLayout(False)
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame2.ResumeLayout(False)
        Me.Frame1_000.ResumeLayout(False)
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imTxtCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label

#End Region


End Class
