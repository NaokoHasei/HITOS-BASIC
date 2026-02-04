Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK06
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
        Me.optUsedcd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsedcd_002, optUsedcd_001, optUsedcd_000)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_001, Label_Info_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_000, Label1_014, Label1_018, Label1_999, Label1_981, Label1_993, Label1_994, Label1_997, Label1_984, Label1_980, Label1_982)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_983)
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
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents imtxtFrmhead As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents optUsedcd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDateSIIR_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDateSIIR_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents imtxtFrmno_E As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmno_S As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imDateSYUKA_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDateSYUKA_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_999 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_981 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_993 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_994 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_997 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_984 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_983 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_980 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_982 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK06))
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
        Dim DateYearDisplayField3 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField5 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField3 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField6 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField3 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField3 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField5 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField3 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField6 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField3 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField4 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField7 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField4 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField8 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField4 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField4 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField7 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField4 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField8 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField4 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Me.imtxtFrmhead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.FgrdList = New OvrFlxGrd
        Me.optUsedcd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDateSIIR_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton3 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDateSIIR_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imtxtFrmno_E = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmno_S = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imDateSYUKA_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton4 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDateSYUKA_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_999 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_981 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_993 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_994 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_997 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_984 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_983 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_980 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_982 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        CType(Me.imtxtFrmhead, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDateSIIR_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDateSIIR_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDateSYUKA_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDateSYUKA_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imtxtFrmhead
        '
        Me.imtxtFrmhead.CausesValidation = False
        Me.imtxtFrmhead.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmhead.Format = "A9@"
        Me.imtxtFrmhead.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmhead.Location = New System.Drawing.Point(528, 104)
        Me.imtxtFrmhead.MaxLength = 20
        Me.imtxtFrmhead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmhead.Name = "imtxtFrmhead"
        Me.imtxtFrmhead.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmhead.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmhead.TabIndex = 15
        '
        'FgrdList
        '
        Me.FgrdList.Location = New System.Drawing.Point(16, 272)
        'Me.FgrdList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdList.Name = "FgrdList"
        'Me.FgrdList.OcxState = CType(resources.GetObject("FgrdList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdList.Size = New System.Drawing.Size(755, 249)
        Me.FgrdList.TabIndex = 28
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        '
        'optUsedcd_002
        '
        Me.optUsedcd_002.BackColor = System.Drawing.Color.White
        Me.optUsedcd_002.Checked = True
        Me.optUsedcd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_002.Location = New System.Drawing.Point(288, 175)
        Me.optUsedcd_002.Name = "optUsedcd_002"
        Me.optUsedcd_002.Size = New System.Drawing.Size(79, 17)
        Me.optUsedcd_002.TabIndex = 13
        Me.optUsedcd_002.TabStop = True
        Me.optUsedcd_002.Text = "指定無し"
        Me.optUsedcd_002.UseVisualStyleBackColor = False
        '
        'optUsedcd_001
        '
        Me.optUsedcd_001.BackColor = System.Drawing.Color.White
        Me.optUsedcd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_001.Location = New System.Drawing.Point(217, 175)
        Me.optUsedcd_001.Name = "optUsedcd_001"
        Me.optUsedcd_001.Size = New System.Drawing.Size(65, 17)
        Me.optUsedcd_001.TabIndex = 12
        Me.optUsedcd_001.TabStop = True
        Me.optUsedcd_001.Text = "中古車"
        Me.optUsedcd_001.UseVisualStyleBackColor = False
        '
        'optUsedcd_000
        '
        Me.optUsedcd_000.BackColor = System.Drawing.Color.White
        Me.optUsedcd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_000.Location = New System.Drawing.Point(160, 175)
        Me.optUsedcd_000.Name = "optUsedcd_000"
        Me.optUsedcd_000.Size = New System.Drawing.Size(57, 17)
        Me.optUsedcd_000.TabIndex = 11
        Me.optUsedcd_000.TabStop = True
        Me.optUsedcd_000.Text = "新車"
        Me.optUsedcd_000.UseVisualStyleBackColor = False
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
        Me.btnHrdCpy.TabIndex = 22
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnSearch
        '
        Me.btnSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSearch.Location = New System.Drawing.Point(696, 192)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnSearch.TabIndex = 23
        Me.btnSearch.TabStop = False
        Me.btnSearch.Text = "SSCommand2"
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
        Me.btnPrint.TabIndex = 29
        Me.btnPrint.TabStop = False
        Me.btnPrint.Text = "SSCommand3"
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
        Me.btnBackMenu.TabIndex = 30
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'imDateSIIR_E
        '
        Me.imDateSIIR_E.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDateSIIR_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDateSIIR_E.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDateSIIR_E.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
        Me.imDateSIIR_E.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateSIIR_E.Location = New System.Drawing.Point(264, 104)
        Me.imDateSIIR_E.Name = "imDateSIIR_E"
        Me.imDateSIIR_E.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton3})
        Me.imDateSIIR_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateSIIR_E.Size = New System.Drawing.Size(93, 18)
        Me.imDateSIIR_E.Spin.AllowSpin = False
        Me.imDateSIIR_E.TabIndex = 5
        Me.imDateSIIR_E.Value = Nothing
        '
        'DropDownButton3
        '
        Me.DropDownButton3.Name = "DropDownButton3"
        '
        'imDateSIIR_S
        '
        Me.imDateSIIR_S.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDateSIIR_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDateSIIR_S.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDateSIIR_S.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
        Me.imDateSIIR_S.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateSIIR_S.Location = New System.Drawing.Point(156, 104)
        Me.imDateSIIR_S.Name = "imDateSIIR_S"
        Me.imDateSIIR_S.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDateSIIR_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateSIIR_S.Size = New System.Drawing.Size(93, 18)
        Me.imDateSIIR_S.Spin.AllowSpin = False
        Me.imDateSIIR_S.TabIndex = 3
        Me.imDateSIIR_S.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imtxtFrmno_E
        '
        Me.imtxtFrmno_E.CausesValidation = False
        Me.imtxtFrmno_E.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_E.Format = "A9@"
        Me.imtxtFrmno_E.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_E.Location = New System.Drawing.Point(640, 136)
        Me.imtxtFrmno_E.MaxLength = 20
        Me.imtxtFrmno_E.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_E.Name = "imtxtFrmno_E"
        Me.imtxtFrmno_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_E.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_E.TabIndex = 19
        '
        'imtxtFrmno_S
        '
        Me.imtxtFrmno_S.CausesValidation = False
        Me.imtxtFrmno_S.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_S.Format = "A9@"
        Me.imtxtFrmno_S.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_S.Location = New System.Drawing.Point(528, 136)
        Me.imtxtFrmno_S.MaxLength = 20
        Me.imtxtFrmno_S.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_S.Name = "imtxtFrmno_S"
        Me.imtxtFrmno_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_S.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_S.TabIndex = 17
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
        Me.imgHondalogo.TabIndex = 31
        Me.imgHondalogo.TabStop = False
        '
        'imDateSYUKA_E
        '
        Me.imDateSYUKA_E.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField5.Text = "/"
        DateMonthDisplayField3.ShowLeadingZero = True
        DateLiteralDisplayField6.Text = "/"
        DateDayDisplayField3.ShowLeadingZero = True
        Me.imDateSYUKA_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField3, DateLiteralDisplayField5, DateMonthDisplayField3, DateLiteralDisplayField6, DateDayDisplayField3})
        Me.imDateSYUKA_E.DropDownCalendar.ShowTodayMark = False
        DateLiteralField5.Text = "/"
        DateLiteralField6.Text = "/"
        Me.imDateSYUKA_E.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField3, DateLiteralField5, DateMonthField3, DateLiteralField6, DateDayField3})
        Me.imDateSYUKA_E.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateSYUKA_E.Location = New System.Drawing.Point(264, 136)
        Me.imDateSYUKA_E.Name = "imDateSYUKA_E"
        Me.imDateSYUKA_E.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton4})
        Me.imDateSYUKA_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateSYUKA_E.Size = New System.Drawing.Size(93, 18)
        Me.imDateSYUKA_E.Spin.AllowSpin = False
        Me.imDateSYUKA_E.TabIndex = 9
        Me.imDateSYUKA_E.Value = Nothing
        '
        'DropDownButton4
        '
        Me.DropDownButton4.Name = "DropDownButton4"
        '
        'imDateSYUKA_S
        '
        Me.imDateSYUKA_S.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField7.Text = "/"
        DateMonthDisplayField4.ShowLeadingZero = True
        DateLiteralDisplayField8.Text = "/"
        DateDayDisplayField4.ShowLeadingZero = True
        Me.imDateSYUKA_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField4, DateLiteralDisplayField7, DateMonthDisplayField4, DateLiteralDisplayField8, DateDayDisplayField4})
        Me.imDateSYUKA_S.DropDownCalendar.ShowTodayMark = False
        DateLiteralField7.Text = "/"
        DateLiteralField8.Text = "/"
        Me.imDateSYUKA_S.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField4, DateLiteralField7, DateMonthField4, DateLiteralField8, DateDayField4})
        Me.imDateSYUKA_S.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imDateSYUKA_S.Location = New System.Drawing.Point(156, 136)
        Me.imDateSYUKA_S.Name = "imDateSYUKA_S"
        Me.imDateSYUKA_S.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDateSYUKA_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imDateSYUKA_S.Size = New System.Drawing.Size(93, 18)
        Me.imDateSYUKA_S.Spin.AllowSpin = False
        Me.imDateSYUKA_S.TabIndex = 7
        Me.imDateSYUKA_S.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(340, 72)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(439, 25)
        Me.Label_Info_001.TabIndex = 32
        Me.Label_Info_001.Text = "（ﾌﾚｰﾑﾅﾝﾊﾞｰHEADに「AA*」と入力した場合、上2桁が「AA」の情報を検索します。）"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(250, 140)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(17, 12)
        Me.Label1_001.TabIndex = 8
        Me.Label1_001.Text = "～"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(34, 142)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(117, 12)
        Me.Label1_000.TabIndex = 6
        Me.Label1_000.Text = "出荷年月日"
        '
        'lblTotalRec
        '
        Me.lblTotalRec.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec.Location = New System.Drawing.Point(679, 256)
        Me.lblTotalRec.Name = "lblTotalRec"
        Me.lblTotalRec.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec.TabIndex = 26
        Me.lblTotalRec.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(624, 256)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(51, 12)
        Me.Label1_014.TabIndex = 25
        Me.Label1_014.Text = "総件数："
        Me.Label1_014.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(756, 256)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 27
        Me.Label1_018.Text = "件"
        '
        'Label1_999
        '
        Me.Label1_999.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_999.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_999.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_999.Location = New System.Drawing.Point(34, 109)
        Me.Label1_999.Name = "Label1_999"
        Me.Label1_999.Size = New System.Drawing.Size(117, 12)
        Me.Label1_999.TabIndex = 2
        Me.Label1_999.Text = "仕入年月日"
        '
        'Label1_981
        '
        Me.Label1_981.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_981.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_981.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_981.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_981.Location = New System.Drawing.Point(624, 141)
        Me.Label1_981.Name = "Label1_981"
        Me.Label1_981.Size = New System.Drawing.Size(17, 12)
        Me.Label1_981.TabIndex = 18
        Me.Label1_981.Text = "～"
        '
        'Label1_993
        '
        Me.Label1_993.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_993.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_993.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_993.Location = New System.Drawing.Point(400, 109)
        Me.Label1_993.Name = "Label1_993"
        Me.Label1_993.Size = New System.Drawing.Size(117, 12)
        Me.Label1_993.TabIndex = 14
        Me.Label1_993.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_994
        '
        Me.Label1_994.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_994.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_994.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_994.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_994.Location = New System.Drawing.Point(400, 142)
        Me.Label1_994.Name = "Label1_994"
        Me.Label1_994.Size = New System.Drawing.Size(117, 12)
        Me.Label1_994.TabIndex = 16
        Me.Label1_994.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_997
        '
        Me.Label1_997.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_997.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_997.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_997.Location = New System.Drawing.Point(34, 176)
        Me.Label1_997.Name = "Label1_997"
        Me.Label1_997.Size = New System.Drawing.Size(117, 12)
        Me.Label1_997.TabIndex = 10
        Me.Label1_997.Text = "新中区分"
        '
        'Label1_984
        '
        Me.Label1_984.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_984.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_984.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_984.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_984.Location = New System.Drawing.Point(16, 256)
        Me.Label1_984.Name = "Label1_984"
        Me.Label1_984.Size = New System.Drawing.Size(97, 12)
        Me.Label1_984.TabIndex = 24
        Me.Label1_984.Text = "入出庫一覧"
        '
        'lblMes_983
        '
        Me.lblMes_983.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_983.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_983.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_983.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_983.Location = New System.Drawing.Point(34, 78)
        Me.lblMes_983.Name = "lblMes_983"
        Me.lblMes_983.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_983.TabIndex = 1
        Me.lblMes_983.Text = "検索条件を指定してください。"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 79)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 33
        Me.imgPoint.TabStop = False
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
        Me.Label4.Size = New System.Drawing.Size(145, 16)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【入出庫一覧照会】"
        '
        'Label1_980
        '
        Me.Label1_980.AutoSize = True
        Me.Label1_980.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_980.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_980.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_980.ForeColor = System.Drawing.Color.Black
        Me.Label1_980.Location = New System.Drawing.Point(712, 56)
        Me.Label1_980.Name = "Label1_980"
        Me.Label1_980.Size = New System.Drawing.Size(50, 13)
        Me.Label1_980.TabIndex = 21
        Me.Label1_980.Text = "ID：ZK06"
        '
        'Label1_982
        '
        Me.Label1_982.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_982.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_982.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_982.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_982.Location = New System.Drawing.Point(250, 108)
        Me.Label1_982.Name = "Label1_982"
        Me.Label1_982.Size = New System.Drawing.Size(17, 12)
        Me.Label1_982.TabIndex = 4
        Me.Label1_982.Text = "～"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(340, 56)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(385, 20)
        Me.Label_Info_000.TabIndex = 20
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(18, 246)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 63
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(18, 247)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 64
        '
        'frmZK06
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.imtxtFrmhead)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.optUsedcd_002)
        Me.Controls.Add(Me.optUsedcd_001)
        Me.Controls.Add(Me.optUsedcd_000)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.imDateSIIR_E)
        Me.Controls.Add(Me.imDateSIIR_S)
        Me.Controls.Add(Me.imtxtFrmno_E)
        Me.Controls.Add(Me.imtxtFrmno_S)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imDateSYUKA_E)
        Me.Controls.Add(Me.imDateSYUKA_S)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label1_999)
        Me.Controls.Add(Me.Label1_981)
        Me.Controls.Add(Me.Label1_993)
        Me.Controls.Add(Me.Label1_994)
        Me.Controls.Add(Me.Label1_997)
        Me.Controls.Add(Me.Label1_984)
        Me.Controls.Add(Me.lblMes_983)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_980)
        Me.Controls.Add(Me.Label1_982)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmZK06"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 入出庫一覧照会"
        CType(Me.imtxtFrmhead, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDateSIIR_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDateSIIR_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDateSYUKA_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDateSYUKA_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton3 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton4 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label

#End Region


End Class
