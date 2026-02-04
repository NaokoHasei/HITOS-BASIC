Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK04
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
        Me.optBuyer = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optBuyer_002, optBuyer_000, optBuyer_001)
        Me.optUsedcd = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optUsedcd_002, optUsedcd_001, optUsedcd_000)
        Me.optSellStat = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optSellStat_002, optSellStat_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_000, Label1_014, Label1_018, Label1_999, Label1_991, Label1_981, Label1_993, Label1_995, Label1_996, Label1_994, Label1_990, Label1_985, Label1_989, Label1_987, Label1_998, Label1_997, Label1_992, Label1_984, Label1_980, Label1_982)
        Me.Label_Info = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_Info_001, Label_Info_000)
        Me.imtxtFrmhed = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(imtxtFrmhed_986)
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

    Public Frame1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6FrameNoBorder)
    Public optBuyer As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optUsedcd As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optSellStat As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public imtxtFrmhed As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame1_001 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optBuyer_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyer_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optBuyer_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents imtxtFrmhead As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents xdrGDStype As System.Windows.Forms.ComboBox
    Public WithEvents optUsedcd_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optUsedcd_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1_000 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optSellStat_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optSellStat_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnPrint As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents xcbGDS_001 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_002 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_003 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_004 As System.Windows.Forms.ComboBox
    Public WithEvents imDate_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents xdrMaker As System.Windows.Forms.ComboBox
    Public WithEvents xdrBuyer As System.Windows.Forms.ComboBox
    Public WithEvents xdrStrCtg As System.Windows.Forms.ComboBox
    Public WithEvents xdrCatCtg As System.Windows.Forms.ComboBox
    Public WithEvents imtxtFrmno_E As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmno_S As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imTxtCust As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_999 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_991 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_981 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_993 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_995 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_996 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_994 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_990 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imtxtFrmhed_986 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_985 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_989 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_987 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_998 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_997 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_992 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_984 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_983 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_980 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_982 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK04))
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
        Me.Frame1_001 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optBuyer_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyer_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optBuyer_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.imtxtFrmhead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.FgrdList = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.xdrGDStype = New System.Windows.Forms.ComboBox
        Me.optUsedcd_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optUsedcd_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1_000 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optSellStat_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optSellStat_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnPrint = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.xcbGDS_001 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_002 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_003 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_004 = New System.Windows.Forms.ComboBox
        Me.imDate_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.xdrMaker = New System.Windows.Forms.ComboBox
        Me.xdrBuyer = New System.Windows.Forms.ComboBox
        Me.xdrStrCtg = New System.Windows.Forms.ComboBox
        Me.xdrCatCtg = New System.Windows.Forms.ComboBox
        Me.imtxtFrmno_E = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmno_S = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imTxtCust = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_999 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_991 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_981 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_993 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_995 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_996 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_994 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_990 = New CodeArchitects.VB6Library.VB6Label
        Me.imtxtFrmhed_986 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_985 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_989 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_987 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_998 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_997 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_992 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_984 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_983 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_980 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_982 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.FgrdSum = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Frame1_001.SuspendLayout()
        CType(Me.imtxtFrmhead, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Frame1_000.SuspendLayout()
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imTxtCust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame1_001
        '
        Me.Frame1_001.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1_001.BackColor = System.Drawing.Color.White
        Me.Frame1_001.Controls.Add(Me.optBuyer_002)
        Me.Frame1_001.Controls.Add(Me.optBuyer_000)
        Me.Frame1_001.Controls.Add(Me.optBuyer_001)
        Me.Frame1_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1_001.Location = New System.Drawing.Point(512, 99)
        Me.Frame1_001.Name = "Frame1_001"
        Me.Frame1_001.Size = New System.Drawing.Size(205, 17)
        Me.Frame1_001.TabIndex = 31
        Me.Frame1_001.Text = "Frame1"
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
        'optBuyer_000
        '
        Me.optBuyer_000.BackColor = System.Drawing.Color.White
        Me.optBuyer_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optBuyer_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optBuyer_000.Location = New System.Drawing.Point(0, 0)
        Me.optBuyer_000.Name = "optBuyer_000"
        Me.optBuyer_000.Size = New System.Drawing.Size(66, 17)
        Me.optBuyer_000.TabIndex = 32
        Me.optBuyer_000.TabStop = True
        Me.optBuyer_000.Text = "仕入先"
        Me.optBuyer_000.UseVisualStyleBackColor = False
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
        'imtxtFrmhead
        '
        Me.imtxtFrmhead.CausesValidation = False
        Me.imtxtFrmhead.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmhead.Format = "A9@"
        Me.imtxtFrmhead.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmhead.Location = New System.Drawing.Point(156, 216)
        Me.imtxtFrmhead.MaxLength = 20
        Me.imtxtFrmhead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmhead.Name = "imtxtFrmhead"
        Me.imtxtFrmhead.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmhead.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmhead.TabIndex = 17
        '
        'FgrdList
        '
        Me.FgrdList.AllowBigSelection = False
        Me.FgrdList.AllowSelection = False
        Me.FgrdList.AllowUserResizing = 1
        Me.FgrdList.Appearance = 1
        Me.FgrdList.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.FgrdList.BackColorFixed = System.Drawing.SystemColors.Control
        Me.FgrdList.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.FgrdList.CellAlignment = 9
        Me.FgrdList.CellChecked = 0
        Me.FgrdList.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.FgrdList.Cols = 10
        Me.FgrdList.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.FgrdList.ComboIndex = -1
        Me.FgrdList.DataMode = 0
        Me.FgrdList.Editable = 1
        Me.FgrdList.EditMaxLength = CType(0, Long)
        Me.FgrdList.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.FgrdList.EditSelStart = CType(0, Long)
        Me.FgrdList.EditText = Nothing
        Me.FgrdList.ExplorerBar = 1
        Me.FgrdList.FillStyle = 0
        Me.FgrdList.FixedCols = 1
        Me.FgrdList.FixedRows = 1
        Me.FgrdList.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.FgrdList.GridColor = System.Drawing.SystemColors.Control
        Me.FgrdList.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.FgrdList.GridLines = 1
        Me.FgrdList.GridLinesFixed = 1
        Me.FgrdList.Height = 2655
        Me.FgrdList.Left = 240
        Me.FgrdList.Location = New System.Drawing.Point(16, 320)
        Me.FgrdList.MergeCells = 0
        Me.FgrdList.Name = "FgrdList"
        Me.FgrdList.Rows = 50
        Me.FgrdList.SelectionMode = 0
        Me.FgrdList.ShowComboButton = False
        Me.FgrdList.Size = New System.Drawing.Size(755, 177)
        Me.FgrdList.StyleInfo = resources.GetString("FgrdList.StyleInfo")
        Me.FgrdList.TabBehavior = 0
        Me.FgrdList.TabIndex = 54
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        Me.FgrdList.Width = 11325
        '
        'xdrGDStype
        '
        Me.xdrGDStype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrGDStype.Location = New System.Drawing.Point(156, 120)
        Me.xdrGDStype.Name = "xdrGDStype"
        Me.xdrGDStype.Size = New System.Drawing.Size(201, 20)
        Me.xdrGDStype.TabIndex = 7
        '
        'optUsedcd_002
        '
        Me.optUsedcd_002.BackColor = System.Drawing.Color.White
        Me.optUsedcd_002.Checked = True
        Me.optUsedcd_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_002.Location = New System.Drawing.Point(291, 146)
        Me.optUsedcd_002.Name = "optUsedcd_002"
        Me.optUsedcd_002.Size = New System.Drawing.Size(80, 18)
        Me.optUsedcd_002.TabIndex = 11
        Me.optUsedcd_002.TabStop = True
        Me.optUsedcd_002.Text = "指定無し"
        Me.optUsedcd_002.UseVisualStyleBackColor = False
        '
        'optUsedcd_001
        '
        Me.optUsedcd_001.BackColor = System.Drawing.Color.White
        Me.optUsedcd_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_001.Location = New System.Drawing.Point(224, 146)
        Me.optUsedcd_001.Name = "optUsedcd_001"
        Me.optUsedcd_001.Size = New System.Drawing.Size(71, 17)
        Me.optUsedcd_001.TabIndex = 10
        Me.optUsedcd_001.TabStop = True
        Me.optUsedcd_001.Text = "中古車"
        Me.optUsedcd_001.UseVisualStyleBackColor = False
        '
        'optUsedcd_000
        '
        Me.optUsedcd_000.BackColor = System.Drawing.Color.White
        Me.optUsedcd_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optUsedcd_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optUsedcd_000.Location = New System.Drawing.Point(160, 146)
        Me.optUsedcd_000.Name = "optUsedcd_000"
        Me.optUsedcd_000.Size = New System.Drawing.Size(57, 17)
        Me.optUsedcd_000.TabIndex = 9
        Me.optUsedcd_000.TabStop = True
        Me.optUsedcd_000.Text = "新車"
        Me.optUsedcd_000.UseVisualStyleBackColor = False
        '
        'Frame1_000
        '
        Me.Frame1_000.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1_000.BackColor = System.Drawing.Color.White
        Me.Frame1_000.Controls.Add(Me.optSellStat_002)
        Me.Frame1_000.Controls.Add(Me.optSellStat_001)
        Me.Frame1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1_000.Location = New System.Drawing.Point(156, 265)
        Me.Frame1_000.Name = "Frame1_000"
        Me.Frame1_000.Size = New System.Drawing.Size(149, 17)
        Me.Frame1_000.TabIndex = 23
        Me.Frame1_000.Text = "Frame1"
        '
        'optSellStat_002
        '
        Me.optSellStat_002.BackColor = System.Drawing.Color.White
        Me.optSellStat_002.CausesValidation = False
        Me.optSellStat_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSellStat_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSellStat_002.Location = New System.Drawing.Point(64, 0)
        Me.optSellStat_002.Name = "optSellStat_002"
        Me.optSellStat_002.Size = New System.Drawing.Size(69, 17)
        Me.optSellStat_002.TabIndex = 25
        Me.optSellStat_002.TabStop = True
        Me.optSellStat_002.Text = "含まない"
        Me.optSellStat_002.UseVisualStyleBackColor = False
        '
        'optSellStat_001
        '
        Me.optSellStat_001.BackColor = System.Drawing.Color.White
        Me.optSellStat_001.Checked = True
        Me.optSellStat_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optSellStat_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optSellStat_001.Location = New System.Drawing.Point(0, 0)
        Me.optSellStat_001.Name = "optSellStat_001"
        Me.optSellStat_001.Size = New System.Drawing.Size(49, 17)
        Me.optSellStat_001.TabIndex = 24
        Me.optSellStat_001.TabStop = True
        Me.optSellStat_001.Text = "含む"
        Me.optSellStat_001.UseVisualStyleBackColor = False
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
        Me.btnHrdCpy.TabIndex = 29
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
        Me.btnPrint.TabIndex = 55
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
        Me.btnBackMenu.TabIndex = 56
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'xcbGDS_001
        '
        Me.xcbGDS_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_001.Location = New System.Drawing.Point(512, 192)
        Me.xcbGDS_001.Name = "xcbGDS_001"
        Me.xcbGDS_001.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_001.TabIndex = 42
        '
        'xcbGDS_002
        '
        Me.xcbGDS_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_002.Location = New System.Drawing.Point(512, 216)
        Me.xcbGDS_002.Name = "xcbGDS_002"
        Me.xcbGDS_002.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_002.TabIndex = 44
        '
        'xcbGDS_003
        '
        Me.xcbGDS_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_003.Location = New System.Drawing.Point(512, 240)
        Me.xcbGDS_003.Name = "xcbGDS_003"
        Me.xcbGDS_003.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_003.TabIndex = 46
        '
        'xcbGDS_004
        '
        Me.xcbGDS_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_004.Location = New System.Drawing.Point(512, 264)
        Me.xcbGDS_004.Name = "xcbGDS_004"
        Me.xcbGDS_004.Size = New System.Drawing.Size(177, 20)
        Me.xcbGDS_004.TabIndex = 48
        '
        'imDate_E
        '
        Me.imDate_E.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField1.Text = "/"
        DateMonthDisplayField1.ShowLeadingZero = True
        DateLiteralDisplayField2.Text = "/"
        DateDayDisplayField1.ShowLeadingZero = True
        Me.imDate_E.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
        Me.imDate_E.DropDownCalendar.ShowTodayMark = False
        DateLiteralField1.Text = "/"
        DateLiteralField2.Text = "/"
        Me.imDate_E.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField1, DateMonthField1, DateLiteralField2, DateDayField1})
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
        'imDate_S
        '
        Me.imDate_S.DisabledBackColor = System.Drawing.Color.White
        DateYearDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField3.Text = "/"
        DateMonthDisplayField2.ShowLeadingZero = True
        DateLiteralDisplayField4.Text = "/"
        DateDayDisplayField2.ShowLeadingZero = True
        Me.imDate_S.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField2, DateLiteralDisplayField3, DateMonthDisplayField2, DateLiteralDisplayField4, DateDayDisplayField2})
        Me.imDate_S.DropDownCalendar.ShowTodayMark = False
        DateLiteralField3.Text = "/"
        DateLiteralField4.Text = "/"
        Me.imDate_S.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField2, DateLiteralField3, DateMonthField2, DateLiteralField4, DateDayField2})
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
        Me.xdrBuyer.Location = New System.Drawing.Point(512, 120)
        Me.xdrBuyer.Name = "xdrBuyer"
        Me.xdrBuyer.Size = New System.Drawing.Size(177, 20)
        Me.xdrBuyer.TabIndex = 36
        '
        'xdrStrCtg
        '
        Me.xdrStrCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrStrCtg.Location = New System.Drawing.Point(156, 192)
        Me.xdrStrCtg.Name = "xdrStrCtg"
        Me.xdrStrCtg.Size = New System.Drawing.Size(201, 20)
        Me.xdrStrCtg.TabIndex = 15
        '
        'xdrCatCtg
        '
        Me.xdrCatCtg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrCatCtg.Location = New System.Drawing.Point(156, 168)
        Me.xdrCatCtg.Name = "xdrCatCtg"
        Me.xdrCatCtg.Size = New System.Drawing.Size(201, 20)
        Me.xdrCatCtg.TabIndex = 13
        '
        'imtxtFrmno_E
        '
        Me.imtxtFrmno_E.CausesValidation = False
        Me.imtxtFrmno_E.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_E.Format = "A9@"
        Me.imtxtFrmno_E.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_E.Location = New System.Drawing.Point(264, 240)
        Me.imtxtFrmno_E.MaxLength = 20
        Me.imtxtFrmno_E.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_E.Name = "imtxtFrmno_E"
        Me.imtxtFrmno_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_E.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_E.TabIndex = 21
        '
        'imtxtFrmno_S
        '
        Me.imtxtFrmno_S.CausesValidation = False
        Me.imtxtFrmno_S.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_S.Format = "A9@"
        Me.imtxtFrmno_S.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_S.Location = New System.Drawing.Point(156, 240)
        Me.imtxtFrmno_S.MaxLength = 20
        Me.imtxtFrmno_S.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_S.Name = "imtxtFrmno_S"
        Me.imtxtFrmno_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_S.Size = New System.Drawing.Size(93, 19)
        Me.imtxtFrmno_S.TabIndex = 19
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
        Me.imTxtCust.Location = New System.Drawing.Point(512, 144)
        Me.imTxtCust.MaxLength = 82
        Me.imTxtCust.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imTxtCust.Name = "imTxtCust"
        Me.imTxtCust.SingleBorderColor = System.Drawing.Color.Black
        Me.imTxtCust.Size = New System.Drawing.Size(177, 20)
        Me.imTxtCust.TabIndex = 38
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(400, 101)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(109, 12)
        Me.Label1_001.TabIndex = 30
        Me.Label1_001.Text = "仕入先区分"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(400, 147)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(109, 12)
        Me.Label1_000.TabIndex = 37
        Me.Label1_000.Text = "お客様名"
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
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(623, 302)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(51, 12)
        Me.Label1_014.TabIndex = 51
        Me.Label1_014.Text = "総件数："
        Me.Label1_014.TextAlign = System.Drawing.ContentAlignment.TopRight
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
        Me.Label_Info_001.TabIndex = 27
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
        Me.Label_Info_000.TabIndex = 26
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label1_999
        '
        Me.Label1_999.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_999.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_999.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_999.Location = New System.Drawing.Point(36, 101)
        Me.Label1_999.Name = "Label1_999"
        Me.Label1_999.Size = New System.Drawing.Size(117, 12)
        Me.Label1_999.TabIndex = 2
        Me.Label1_999.Text = "仕入年月日"
        '
        'Label1_991
        '
        Me.Label1_991.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_991.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_991.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_991.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_991.Location = New System.Drawing.Point(36, 267)
        Me.Label1_991.Name = "Label1_991"
        Me.Label1_991.Size = New System.Drawing.Size(117, 12)
        Me.Label1_991.TabIndex = 22
        Me.Label1_991.Text = "売上済車両"
        '
        'Label1_981
        '
        Me.Label1_981.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_981.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_981.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_981.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_981.Location = New System.Drawing.Point(250, 243)
        Me.Label1_981.Name = "Label1_981"
        Me.Label1_981.Size = New System.Drawing.Size(17, 12)
        Me.Label1_981.TabIndex = 20
        Me.Label1_981.Text = "～"
        '
        'Label1_993
        '
        Me.Label1_993.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_993.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_993.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_993.Location = New System.Drawing.Point(36, 243)
        Me.Label1_993.Name = "Label1_993"
        Me.Label1_993.Size = New System.Drawing.Size(117, 12)
        Me.Label1_993.TabIndex = 18
        Me.Label1_993.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_995
        '
        Me.Label1_995.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_995.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_995.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_995.Location = New System.Drawing.Point(36, 195)
        Me.Label1_995.Name = "Label1_995"
        Me.Label1_995.Size = New System.Drawing.Size(117, 12)
        Me.Label1_995.TabIndex = 14
        Me.Label1_995.Text = "自店カテゴリ"
        '
        'Label1_996
        '
        Me.Label1_996.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_996.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_996.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_996.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_996.Location = New System.Drawing.Point(36, 171)
        Me.Label1_996.Name = "Label1_996"
        Me.Label1_996.Size = New System.Drawing.Size(121, 12)
        Me.Label1_996.TabIndex = 12
        Me.Label1_996.Text = "カタログカテゴリ"
        '
        'Label1_994
        '
        Me.Label1_994.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_994.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_994.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_994.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_994.Location = New System.Drawing.Point(36, 219)
        Me.Label1_994.Name = "Label1_994"
        Me.Label1_994.Size = New System.Drawing.Size(117, 12)
        Me.Label1_994.TabIndex = 16
        Me.Label1_994.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_990
        '
        Me.Label1_990.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_990.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_990.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_990.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_990.Location = New System.Drawing.Point(400, 171)
        Me.Label1_990.Name = "Label1_990"
        Me.Label1_990.Size = New System.Drawing.Size(109, 12)
        Me.Label1_990.TabIndex = 39
        Me.Label1_990.Text = "メーカー"
        '
        'imtxtFrmhed_986
        '
        Me.imtxtFrmhed_986.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.imtxtFrmhed_986.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.imtxtFrmhed_986.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imtxtFrmhed_986.Location = New System.Drawing.Point(400, 243)
        Me.imtxtFrmhed_986.Name = "imtxtFrmhed_986"
        Me.imtxtFrmhed_986.Size = New System.Drawing.Size(109, 12)
        Me.imtxtFrmhed_986.TabIndex = 45
        Me.imtxtFrmhed_986.Text = "カラー"
        '
        'Label1_985
        '
        Me.Label1_985.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_985.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_985.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_985.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_985.Location = New System.Drawing.Point(400, 267)
        Me.Label1_985.Name = "Label1_985"
        Me.Label1_985.Size = New System.Drawing.Size(109, 12)
        Me.Label1_985.TabIndex = 47
        Me.Label1_985.Text = "年式"
        '
        'Label1_989
        '
        Me.Label1_989.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_989.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_989.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_989.Location = New System.Drawing.Point(400, 195)
        Me.Label1_989.Name = "Label1_989"
        Me.Label1_989.Size = New System.Drawing.Size(109, 12)
        Me.Label1_989.TabIndex = 41
        Me.Label1_989.Text = "機種"
        '
        'Label1_987
        '
        Me.Label1_987.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_987.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_987.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_987.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_987.Location = New System.Drawing.Point(400, 219)
        Me.Label1_987.Name = "Label1_987"
        Me.Label1_987.Size = New System.Drawing.Size(109, 12)
        Me.Label1_987.TabIndex = 43
        Me.Label1_987.Text = "タイプ"
        '
        'Label1_998
        '
        Me.Label1_998.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_998.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_998.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_998.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_998.Location = New System.Drawing.Point(36, 123)
        Me.Label1_998.Name = "Label1_998"
        Me.Label1_998.Size = New System.Drawing.Size(117, 12)
        Me.Label1_998.TabIndex = 6
        Me.Label1_998.Text = "商品区分"
        '
        'Label1_997
        '
        Me.Label1_997.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_997.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_997.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_997.Location = New System.Drawing.Point(36, 147)
        Me.Label1_997.Name = "Label1_997"
        Me.Label1_997.Size = New System.Drawing.Size(117, 12)
        Me.Label1_997.TabIndex = 8
        Me.Label1_997.Text = "新中区分"
        '
        'Label1_992
        '
        Me.Label1_992.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_992.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_992.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_992.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_992.Location = New System.Drawing.Point(400, 124)
        Me.Label1_992.Name = "Label1_992"
        Me.Label1_992.Size = New System.Drawing.Size(109, 12)
        Me.Label1_992.TabIndex = 35
        Me.Label1_992.Text = "仕入先"
        '
        'Label1_984
        '
        Me.Label1_984.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_984.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_984.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_984.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_984.Location = New System.Drawing.Point(16, 302)
        Me.Label1_984.Name = "Label1_984"
        Me.Label1_984.Size = New System.Drawing.Size(97, 12)
        Me.Label1_984.TabIndex = 50
        Me.Label1_984.Text = "仕入車両一覧"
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
        Me.imgPoint.TabIndex = 58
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
        Me.Label4.Size = New System.Drawing.Size(162, 16)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【仕入車両一覧照会】"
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
        Me.Label1_980.TabIndex = 28
        Me.Label1_980.Text = "ID：ZK04"
        '
        'Label1_982
        '
        Me.Label1_982.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_982.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_982.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_982.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_982.Location = New System.Drawing.Point(250, 101)
        Me.Label1_982.Name = "Label1_982"
        Me.Label1_982.Size = New System.Drawing.Size(17, 12)
        Me.Label1_982.TabIndex = 4
        Me.Label1_982.Text = "～"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(18, 291)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 62
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(18, 292)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 63
        '
        'FgrdSum
        '
        Me.FgrdSum.AllowBigSelection = False
        Me.FgrdSum.AllowSelection = False
        Me.FgrdSum.AllowUserResizing = 1
        Me.FgrdSum.Appearance = 1
        Me.FgrdSum.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.FgrdSum.BackColorFixed = System.Drawing.SystemColors.Control
        Me.FgrdSum.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.FgrdSum.CellAlignment = 9
        Me.FgrdSum.CellChecked = 0
        Me.FgrdSum.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.FgrdSum.Cols = 10
        Me.FgrdSum.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.FgrdSum.ComboIndex = -1
        Me.FgrdSum.DataMode = 0
        Me.FgrdSum.Editable = 1
        Me.FgrdSum.EditMaxLength = CType(0, Long)
        Me.FgrdSum.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.FgrdSum.EditSelStart = CType(0, Long)
        Me.FgrdSum.EditText = Nothing
        Me.FgrdSum.ExplorerBar = 1
        Me.FgrdSum.FillStyle = 0
        Me.FgrdSum.FixedCols = 1
        Me.FgrdSum.FixedRows = 1
        Me.FgrdSum.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.FgrdSum.GridColor = System.Drawing.SystemColors.Control
        Me.FgrdSum.GridColorFixed = System.Drawing.SystemColors.ButtonHighlight
        Me.FgrdSum.GridLines = 1
        Me.FgrdSum.GridLinesFixed = 1
        Me.FgrdSum.Height = 285
        Me.FgrdSum.Left = 240
        Me.FgrdSum.Location = New System.Drawing.Point(16, 500)
        Me.FgrdSum.MergeCells = 0
        Me.FgrdSum.Name = "FgrdSum"
        Me.FgrdSum.Rows = 50
        Me.FgrdSum.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.FgrdSum.SelectionMode = 0
        Me.FgrdSum.ShowComboButton = False
        Me.FgrdSum.Size = New System.Drawing.Size(755, 19)
        Me.FgrdSum.StyleInfo = resources.GetString("FgrdSum.StyleInfo")
        Me.FgrdSum.TabBehavior = 0
        Me.FgrdSum.TabIndex = 65
        Me.FgrdSum.TabStop = False
        Me.FgrdSum.Tag = "DataMember=;"
        Me.FgrdSum.Width = 11325
        '
        'frmZK04
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.FgrdSum)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Frame1_001)
        Me.Controls.Add(Me.imtxtFrmhead)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.xdrGDStype)
        Me.Controls.Add(Me.optUsedcd_002)
        Me.Controls.Add(Me.optUsedcd_001)
        Me.Controls.Add(Me.optUsedcd_000)
        Me.Controls.Add(Me.Frame1_000)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.xcbGDS_001)
        Me.Controls.Add(Me.xcbGDS_002)
        Me.Controls.Add(Me.xcbGDS_003)
        Me.Controls.Add(Me.xcbGDS_004)
        Me.Controls.Add(Me.imDate_E)
        Me.Controls.Add(Me.imDate_S)
        Me.Controls.Add(Me.xdrMaker)
        Me.Controls.Add(Me.xdrBuyer)
        Me.Controls.Add(Me.xdrStrCtg)
        Me.Controls.Add(Me.xdrCatCtg)
        Me.Controls.Add(Me.imtxtFrmno_E)
        Me.Controls.Add(Me.imtxtFrmno_S)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imTxtCust)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label1_999)
        Me.Controls.Add(Me.Label1_991)
        Me.Controls.Add(Me.Label1_981)
        Me.Controls.Add(Me.Label1_993)
        Me.Controls.Add(Me.Label1_995)
        Me.Controls.Add(Me.Label1_996)
        Me.Controls.Add(Me.Label1_994)
        Me.Controls.Add(Me.Label1_990)
        Me.Controls.Add(Me.imtxtFrmhed_986)
        Me.Controls.Add(Me.Label1_985)
        Me.Controls.Add(Me.Label1_989)
        Me.Controls.Add(Me.Label1_987)
        Me.Controls.Add(Me.Label1_998)
        Me.Controls.Add(Me.Label1_997)
        Me.Controls.Add(Me.Label1_992)
        Me.Controls.Add(Me.Label1_984)
        Me.Controls.Add(Me.lblMes_983)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_980)
        Me.Controls.Add(Me.Label1_982)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmZK04"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "在庫管理 - 仕入車両一覧照会"
        Me.Frame1_001.ResumeLayout(False)
        CType(Me.imtxtFrmhead, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Frame1_000.ResumeLayout(False)
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imTxtCust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents FgrdSum As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd

#End Region


End Class
