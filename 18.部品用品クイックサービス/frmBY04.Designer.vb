Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmBY04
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_008, Label1_009, Label1_007, Label1_016, Label1_030, Label1_031, Label1_002, Label1_003, Label1_000, Label1_001, Label1_005)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_000, Label_Info_001)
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
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents cboRprType As System.Windows.Forms.ComboBox
    Public WithEvents cboPicNm As System.Windows.Forms.ComboBox
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents chkUesama As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents imdatBsnDataF As GrapeCity.Win.Editors.GcDate
    Public WithEvents imdatBsnDataT As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdSerch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDispEnd As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imtxttCstKn As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstNm As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtBsnNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtCstcd As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents grdSerchList As OvrFlxGrd
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim DateYearDisplayField5 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField9 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField5 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField10 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField5 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField5 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField9 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField5 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField10 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField5 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateYearDisplayField6 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateLiteralDisplayField11 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateMonthDisplayField6 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateLiteralDisplayField12 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateDayDisplayField6 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateYearField6 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateLiteralField11 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthField6 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateLiteralField12 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateDayField6 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBY04))
        Me.cboRprType = New System.Windows.Forms.ComboBox
        Me.cboPicNm = New System.Windows.Forms.ComboBox
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.chkUesama = New CodeArchitects.VB6Library.VB6CheckBox
        Me.imdatBsnDataF = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imdatBsnDataT = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdSerch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdDispEnd = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxttCstKn = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstNm = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtBsnNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtCstcd = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.grdSerchList = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.cboGdsType = New System.Windows.Forms.ComboBox
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        Me.cboYear = New System.Windows.Forms.ComboBox
        Me.cmdShohin = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboColor = New System.Windows.Forms.ComboBox
        Me.cboType = New System.Windows.Forms.ComboBox
        Me.cboModel = New System.Windows.Forms.ComboBox
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtRgtKana = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtRgtNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.cboRgtArea = New System.Windows.Forms.ComboBox
        Me.Label1_130 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_100 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmNo = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmHed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.VB6Label5 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDataF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imdatBsnDataT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxttCstKn, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstNm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtBsnNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtCstcd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdSerchList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboRprType
        '
        Me.cboRprType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRprType.Location = New System.Drawing.Point(144, 142)
        Me.cboRprType.Name = "cboRprType"
        Me.cboRprType.Size = New System.Drawing.Size(220, 20)
        Me.cboRprType.TabIndex = 4
        '
        'cboPicNm
        '
        Me.cboPicNm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPicNm.Location = New System.Drawing.Point(144, 238)
        Me.cboPicNm.Name = "cboPicNm"
        Me.cboPicNm.Size = New System.Drawing.Size(220, 20)
        Me.cboPicNm.TabIndex = 9
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 28
        Me.imgHondalogo.TabStop = False
        '
        'chkUesama
        '
        Me.chkUesama.BackColor = System.Drawing.Color.White
        Me.chkUesama.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUesama.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkUesama.Location = New System.Drawing.Point(317, 166)
        Me.chkUesama.Name = "chkUesama"
        Me.chkUesama.Size = New System.Drawing.Size(58, 18)
        Me.chkUesama.TabIndex = 6
        Me.chkUesama.Text = "上様"
        Me.chkUesama.UseVisualStyleBackColor = False
        '
        'imdatBsnDataF
        '
        Me.imdatBsnDataF.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField9.Text = "/"
        DateMonthDisplayField5.ShowLeadingZero = True
        DateLiteralDisplayField10.Text = "/"
        DateDayDisplayField5.ShowLeadingZero = True
        Me.imdatBsnDataF.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField5, DateLiteralDisplayField9, DateMonthDisplayField5, DateLiteralDisplayField10, DateDayDisplayField5})
        Me.imdatBsnDataF.DropDownCalendar.ShowTodayMark = False
        DateLiteralField9.Text = "/"
        DateLiteralField10.Text = "/"
        Me.imdatBsnDataF.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField5, DateLiteralField9, DateMonthField5, DateLiteralField10, DateDayField5})
        Me.imdatBsnDataF.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDataF.Location = New System.Drawing.Point(144, 118)
        Me.imdatBsnDataF.Name = "imdatBsnDataF"
        Me.imdatBsnDataF.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imdatBsnDataF.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDataF.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDataF.Spin.AllowSpin = False
        Me.imdatBsnDataF.TabIndex = 2
        Me.imdatBsnDataF.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
        '
        'imdatBsnDataT
        '
        Me.imdatBsnDataT.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField11.Text = "/"
        DateMonthDisplayField6.ShowLeadingZero = True
        DateLiteralDisplayField12.Text = "/"
        DateDayDisplayField6.ShowLeadingZero = True
        Me.imdatBsnDataT.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField6, DateLiteralDisplayField11, DateMonthDisplayField6, DateLiteralDisplayField12, DateDayDisplayField6})
        Me.imdatBsnDataT.DropDownCalendar.ShowTodayMark = False
        DateLiteralField11.Text = "/"
        DateLiteralField12.Text = "/"
        Me.imdatBsnDataT.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField6, DateLiteralField11, DateMonthField6, DateLiteralField12, DateDayField6})
        Me.imdatBsnDataT.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imdatBsnDataT.Location = New System.Drawing.Point(261, 118)
        Me.imdatBsnDataT.Name = "imdatBsnDataT"
        Me.imdatBsnDataT.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imdatBsnDataT.SingleBorderColor = System.Drawing.Color.Black
        Me.imdatBsnDataT.Size = New System.Drawing.Size(103, 19)
        Me.imdatBsnDataT.Spin.AllowSpin = False
        Me.imdatBsnDataT.TabIndex = 3
        Me.imdatBsnDataT.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmdSerch
        '
        Me.cmdSerch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSerch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSerch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSerch.Location = New System.Drawing.Point(696, 272)
        Me.cmdSerch.Name = "cmdSerch"
        Me.cmdSerch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSerch.TabIndex = 21
        Me.cmdSerch.TabStop = False
        Me.cmdSerch.Text = "検索"
        Me.cmdSerch.UseVisualStyleBackColor = False
        '
        'cmdSelect
        '
        Me.cmdSelect.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSelect.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSelect.Location = New System.Drawing.Point(360, 528)
        Me.cmdSelect.Name = "cmdSelect"
        Me.cmdSelect.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSelect.Size = New System.Drawing.Size(76, 38)
        Me.cmdSelect.TabIndex = 23
        Me.cmdSelect.TabStop = False
        Me.cmdSelect.Text = "選択"
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdDispEnd
        '
        Me.cmdDispEnd.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDispEnd.BackColor = System.Drawing.SystemColors.Control
        Me.cmdDispEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDispEnd.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdDispEnd.Location = New System.Drawing.Point(696, 528)
        Me.cmdDispEnd.Name = "cmdDispEnd"
        Me.cmdDispEnd.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdDispEnd.Size = New System.Drawing.Size(76, 38)
        Me.cmdDispEnd.TabIndex = 24
        Me.cmdDispEnd.TabStop = False
        Me.cmdDispEnd.Text = "戻る"
        Me.cmdDispEnd.UseVisualStyleBackColor = False
        '
        'cmdHrdCpy
        '
        Me.cmdHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.TabIndex = 20
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'imtxttCstKn
        '
        Me.imtxttCstKn.AutoConvert = False
        Me.imtxttCstKn.DisabledBackColor = System.Drawing.Color.White
        Me.imtxttCstKn.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxttCstKn.Location = New System.Drawing.Point(144, 190)
        Me.imtxttCstKn.MaxLength = 81
        Me.imtxttCstKn.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxttCstKn.Name = "imtxttCstKn"
        Me.imtxttCstKn.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxttCstKn.Size = New System.Drawing.Size(220, 19)
        Me.imtxttCstKn.TabIndex = 7
        '
        'imtxtCstNm
        '
        Me.imtxtCstNm.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCstNm.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtCstNm.Location = New System.Drawing.Point(144, 214)
        Me.imtxtCstNm.MaxLength = 82
        Me.imtxtCstNm.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtCstNm.Name = "imtxtCstNm"
        Me.imtxtCstNm.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCstNm.Size = New System.Drawing.Size(220, 19)
        Me.imtxtCstNm.TabIndex = 8
        '
        'imtxtBsnNo
        '
        Me.imtxtBsnNo.AutoConvert = False
        Me.imtxtBsnNo.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtBsnNo.Format = "H"
        Me.imtxtBsnNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtBsnNo.Location = New System.Drawing.Point(144, 94)
        Me.imtxtBsnNo.MaxLength = 10
        Me.imtxtBsnNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtBsnNo.Name = "imtxtBsnNo"
        Me.imtxtBsnNo.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtBsnNo.Size = New System.Drawing.Size(220, 19)
        Me.imtxtBsnNo.TabIndex = 1
        '
        'imtxtCstcd
        '
        Me.imtxtCstcd.AutoConvert = False
        Me.imtxtCstcd.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtCstcd.Format = "H"
        Me.imtxtCstcd.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtCstcd.Location = New System.Drawing.Point(144, 166)
        Me.imtxtCstcd.MaxLength = 11
        Me.imtxtCstcd.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxtCstcd.Name = "imtxtCstcd"
        Me.imtxtCstcd.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtCstcd.Size = New System.Drawing.Size(165, 19)
        Me.imtxtCstcd.TabIndex = 5
        '
        'grdSerchList
        '
        Me.grdSerchList.AllowBigSelection = False
        Me.grdSerchList.AllowSelection = False
        Me.grdSerchList.AllowUserResizing = 1
        Me.grdSerchList.Appearance = 1
        Me.grdSerchList.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdSerchList.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdSerchList.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdSerchList.CellAlignment = 9
        Me.grdSerchList.CellChecked = 0
        Me.grdSerchList.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdSerchList.Cols = 10
        Me.grdSerchList.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdSerchList.ComboIndex = -1
        Me.grdSerchList.DataMode = 0
        Me.grdSerchList.Editable = 1
        Me.grdSerchList.EditMaxLength = CType(0, Long)
        Me.grdSerchList.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdSerchList.EditSelStart = CType(0, Long)
        Me.grdSerchList.EditText = Nothing
        Me.grdSerchList.ExplorerBar = 1
        Me.grdSerchList.FillStyle = 0
        Me.grdSerchList.FixedCols = 1
        Me.grdSerchList.FixedRows = 1
        Me.grdSerchList.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdSerchList.GridColor = System.Drawing.SystemColors.Control
        Me.grdSerchList.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdSerchList.GridLines = 1
        Me.grdSerchList.GridLinesFixed = 1
        Me.grdSerchList.Height = 2655
        Me.grdSerchList.Left = 240
        Me.grdSerchList.Location = New System.Drawing.Point(16, 344)
        Me.grdSerchList.MergeCells = 0
        Me.grdSerchList.Name = "grdSerchList"
        Me.grdSerchList.Rows = 50
        Me.grdSerchList.SelectionMode = 0
        Me.grdSerchList.ShowComboButton = False
        Me.grdSerchList.Size = New System.Drawing.Size(761, 177)
        Me.grdSerchList.StyleInfo = resources.GetString("grdSerchList.StyleInfo")
        Me.grdSerchList.TabBehavior = 0
        Me.grdSerchList.TabIndex = 22
        Me.grdSerchList.TabStop = False
        Me.grdSerchList.Tag = "DataMember=;"
        Me.grdSerchList.Width = 11415
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(650, 328)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 13)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "総件数："
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(693, 328)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 30
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(763, 328)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 29
        Me.Label6.Text = "件"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(244, 121)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 27
        Me.Label1_008.Text = "～"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(16, 193)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(121, 12)
        Me.Label1_009.TabIndex = 26
        Me.Label1_009.Text = "お客様名フリガナ"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(16, 241)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 25
        Me.Label1_007.Text = "担当者名"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(393, 59)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(300, 17)
        Me.Label_Info_000.TabIndex = 24
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(392, 76)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(405, 17)
        Me.Label_Info_001.TabIndex = 23
        Me.Label_Info_001.Text = "（ご商談番号に「*123」と入力した場合、下3桁が「123」の情報を検索します。）"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11520.0!
        Me.Line1.X2 = 240.0!
        Me.Line1.Y1 = 4800.0!
        Me.Line1.Y2 = 4800.0!
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 328)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(128, 12)
        Me.Label1_016.TabIndex = 22
        Me.Label1_016.Text = "検索結果"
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
        Me.Label1_030.Size = New System.Drawing.Size(24, 13)
        Me.Label1_030.TabIndex = 21
        Me.Label1_030.Text = "ID："
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(736, 56)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(33, 13)
        Me.Label1_031.TabIndex = 20
        Me.Label1_031.Text = "BY04"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 97)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 19
        Me.Label1_002.Text = "ご商談番号"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(16, 169)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 18
        Me.Label1_003.Text = "お客様コード"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 217)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 17
        Me.Label1_000.Text = "お客様名"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(16, 121)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 16
        Me.Label1_001.Text = "売上日"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 145)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(121, 12)
        Me.Label1_005.TabIndex = 15
        Me.Label1_005.Text = "修理区分"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 33
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(289, 17)
        Me.lblMes_000.TabIndex = 14
        Me.lblMes_000.Text = "クイック売上情報を選択してください。"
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
        Me.Label4.Size = New System.Drawing.Size(149, 16)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【クイック売上検索】"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11520.0!
        Me.Line2.X2 = 240.0!
        Me.Line2.Y1 = 4800.0!
        Me.Line2.Y2 = 4800.0!
        '
        'cboGdsType
        '
        Me.cboGdsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsType.Location = New System.Drawing.Point(556, 94)
        Me.cboGdsType.Name = "cboGdsType"
        Me.cboGdsType.Size = New System.Drawing.Size(220, 20)
        Me.cboGdsType.TabIndex = 10
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(388, 97)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label1.TabIndex = 35
        Me.VB6Label1.Text = "商品区分"
        '
        'cboYear
        '
        Me.cboYear.Location = New System.Drawing.Point(556, 190)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(220, 20)
        Me.cboYear.TabIndex = 15
        '
        'cmdShohin
        '
        Me.cmdShohin.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdShohin.BackColor = System.Drawing.SystemColors.Control
        Me.cmdShohin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdShohin.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdShohin.Location = New System.Drawing.Point(492, 116)
        Me.cmdShohin.Name = "cmdShohin"
        Me.cmdShohin.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdShohin.Size = New System.Drawing.Size(60, 22)
        Me.cmdShohin.TabIndex = 11
        Me.cmdShohin.TabStop = False
        Me.cmdShohin.Text = "商品選択"
        Me.cmdShohin.UseVisualStyleBackColor = False
        '
        'cboColor
        '
        Me.cboColor.Location = New System.Drawing.Point(556, 166)
        Me.cboColor.Name = "cboColor"
        Me.cboColor.Size = New System.Drawing.Size(220, 20)
        Me.cboColor.TabIndex = 14
        '
        'cboType
        '
        Me.cboType.Location = New System.Drawing.Point(556, 142)
        Me.cboType.Name = "cboType"
        Me.cboType.Size = New System.Drawing.Size(220, 20)
        Me.cboType.TabIndex = 13
        '
        'cboModel
        '
        Me.cboModel.Location = New System.Drawing.Point(556, 118)
        Me.cboModel.Name = "cboModel"
        Me.cboModel.Size = New System.Drawing.Size(220, 20)
        Me.cboModel.TabIndex = 12
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(388, 193)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(164, 12)
        Me.Label1_013.TabIndex = 52
        Me.Label1_013.Text = "年式"
        '
        'Label1_012
        '
        Me.Label1_012.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_012.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_012.Location = New System.Drawing.Point(388, 169)
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(164, 12)
        Me.Label1_012.TabIndex = 51
        Me.Label1_012.Text = "カラー"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(388, 145)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(164, 12)
        Me.Label1_011.TabIndex = 50
        Me.Label1_011.Text = "タイプ"
        '
        'VB6Label2
        '
        Me.VB6Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label2.Location = New System.Drawing.Point(388, 121)
        Me.VB6Label2.Name = "VB6Label2"
        Me.VB6Label2.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label2.TabIndex = 49
        Me.VB6Label2.Text = "機種"
        '
        'imtxtRgtKana
        '
        Me.imtxtRgtKana.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtKana.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtKana.Format = "Ｚ"
        Me.imtxtRgtKana.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxtRgtKana.Location = New System.Drawing.Point(666, 237)
        Me.imtxtRgtKana.MaxLength = 6
        Me.imtxtRgtKana.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtKana.Name = "imtxtRgtKana"
        Me.imtxtRgtKana.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtKana.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtKana.TabIndex = 19
        '
        'imtxtRgtNo
        '
        Me.imtxtRgtNo.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxtRgtNo.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtRgtNo.Format = "Aa9@"
        Me.imtxtRgtNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtRgtNo.Location = New System.Drawing.Point(726, 237)
        Me.imtxtRgtNo.MaxLength = 8
        Me.imtxtRgtNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtRgtNo.Name = "imtxtRgtNo"
        Me.imtxtRgtNo.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtRgtNo.Size = New System.Drawing.Size(50, 20)
        Me.imtxtRgtNo.TabIndex = 20
        '
        'cboRgtArea
        '
        Me.cboRgtArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRgtArea.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboRgtArea.Location = New System.Drawing.Point(556, 237)
        Me.cboRgtArea.Name = "cboRgtArea"
        Me.cboRgtArea.Size = New System.Drawing.Size(100, 20)
        Me.cboRgtArea.TabIndex = 18
        '
        'Label1_130
        '
        Me.Label1_130.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_130.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_130.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_130.Location = New System.Drawing.Point(388, 241)
        Me.Label1_130.Name = "Label1_130"
        Me.Label1_130.Size = New System.Drawing.Size(164, 12)
        Me.Label1_130.TabIndex = 106
        Me.Label1_130.Text = "登録番号(地区-かな-番号)"
        '
        'Label1_100
        '
        Me.Label1_100.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_100.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_100.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_100.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_100.Location = New System.Drawing.Point(713, 240)
        Me.Label1_100.Name = "Label1_100"
        Me.Label1_100.Size = New System.Drawing.Size(17, 12)
        Me.Label1_100.TabIndex = 109
        Me.Label1_100.Text = "－"
        '
        'imtxtFrmNo
        '
        Me.imtxtFrmNo.AutoConvert = False
        Me.imtxtFrmNo.Format = "Aa9@"
        Me.imtxtFrmNo.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmNo.Location = New System.Drawing.Point(706, 214)
        Me.imtxtFrmNo.MaxLength = 20
        Me.imtxtFrmNo.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmNo.Name = "imtxtFrmNo"
        Me.imtxtFrmNo.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmNo.TabIndex = 17
        '
        'VB6Label3
        '
        Me.VB6Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label3.Location = New System.Drawing.Point(629, 217)
        Me.VB6Label3.Name = "VB6Label3"
        Me.VB6Label3.Size = New System.Drawing.Size(80, 12)
        Me.VB6Label3.TabIndex = 105
        Me.VB6Label3.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'imtxtFrmHed
        '
        Me.imtxtFrmHed.AutoConvert = False
        Me.imtxtFrmHed.Format = "Aa9@"
        Me.imtxtFrmHed.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imtxtFrmHed.Location = New System.Drawing.Point(556, 214)
        Me.imtxtFrmHed.MaxLength = 20
        Me.imtxtFrmHed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmHed.Name = "imtxtFrmHed"
        Me.imtxtFrmHed.Size = New System.Drawing.Size(70, 19)
        Me.imtxtFrmHed.TabIndex = 16
        '
        'VB6Label4
        '
        Me.VB6Label4.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label4.Location = New System.Drawing.Point(388, 217)
        Me.VB6Label4.Name = "VB6Label4"
        Me.VB6Label4.Size = New System.Drawing.Size(164, 12)
        Me.VB6Label4.TabIndex = 103
        Me.VB6Label4.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'VB6Label5
        '
        Me.VB6Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label5.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label5.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label5.Location = New System.Drawing.Point(653, 240)
        Me.VB6Label5.Name = "VB6Label5"
        Me.VB6Label5.Size = New System.Drawing.Size(17, 12)
        Me.VB6Label5.TabIndex = 110
        Me.VB6Label5.Text = "－"
        '
        'frmBY04
        '
        Me.AcceptButton = Me.cmdSerch
        Me.AutoRedraw = True
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxtRgtKana)
        Me.Controls.Add(Me.imtxtRgtNo)
        Me.Controls.Add(Me.cboRgtArea)
        Me.Controls.Add(Me.Label1_130)
        Me.Controls.Add(Me.imtxtFrmNo)
        Me.Controls.Add(Me.imtxtFrmHed)
        Me.Controls.Add(Me.VB6Label4)
        Me.Controls.Add(Me.cboYear)
        Me.Controls.Add(Me.cmdShohin)
        Me.Controls.Add(Me.cboColor)
        Me.Controls.Add(Me.cboType)
        Me.Controls.Add(Me.cboModel)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_012)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.VB6Label2)
        Me.Controls.Add(Me.cboGdsType)
        Me.Controls.Add(Me.VB6Label1)
        Me.Controls.Add(Me.cboRprType)
        Me.Controls.Add(Me.cboPicNm)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imdatBsnDataF)
        Me.Controls.Add(Me.imdatBsnDataT)
        Me.Controls.Add(Me.cmdSerch)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdDispEnd)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.imtxttCstKn)
        Me.Controls.Add(Me.imtxtCstNm)
        Me.Controls.Add(Me.imtxtBsnNo)
        Me.Controls.Add(Me.imtxtCstcd)
        Me.Controls.Add(Me.grdSerchList)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.VB6Label5)
        Me.Controls.Add(Me.Label1_100)
        Me.Controls.Add(Me.chkUesama)
        Me.Controls.Add(Me.VB6Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmBY04"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "部品用品クイックサービス - クイック売上検索"
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDataF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imdatBsnDataT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxttCstKn, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstNm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtBsnNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtCstcd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdSerchList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtKana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtRgtNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmHed, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Public WithEvents cboGdsType As System.Windows.Forms.ComboBox
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents cboYear As System.Windows.Forms.ComboBox
    Public WithEvents cmdShohin As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboColor As System.Windows.Forms.ComboBox
    Public WithEvents cboType As System.Windows.Forms.ComboBox
    Public WithEvents cboModel As System.Windows.Forms.ComboBox
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtRgtKana As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtRgtNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents cboRgtArea As System.Windows.Forms.ComboBox
    Public WithEvents Label1_130 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_100 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmNo As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmHed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents VB6Label5 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
