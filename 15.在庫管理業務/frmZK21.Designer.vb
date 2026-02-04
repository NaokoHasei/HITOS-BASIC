Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK21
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
        ' MODIFIED tada
        'Me.imtxt = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)(imtxt_002, imtxt_001, imtxt_004, imtxt_005, imtxt_003)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_019, Label1_018, Label1_068, Label1_070, Label1_071, Label1_013, Label1_010, Label1_008, Label1_001, Label1_006, Label1_000, Label1_005, Label1_002, Label1_003, Label1_004, Label1_007, Label1_009, Label1_011, Label1_014, Label1_016)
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

    ' MODIFIED tada
    'Public imtxt As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents xdrArea As System.Windows.Forms.ComboBox
    ' MODIFIED tada start
    Public WithEvents imtxt_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_001 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents xcbGDS_002 As System.Windows.Forms.ComboBox
    Public WithEvents xdrGDStype As System.Windows.Forms.ComboBox
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents xdrMaker As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_004 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_003 As System.Windows.Forms.ComboBox
    Public WithEvents xcbGDS_001 As System.Windows.Forms.ComboBox
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents imtxtFrmno_S As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmno_E As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxtFrmhed As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_004 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents imtxt_005 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    ' MODIFIED tada
    Public WithEvents imtxt_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblTotalRec As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_019 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_068 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_070 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_013 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmZK21))
        Me.xdrArea = New System.Windows.Forms.ComboBox
        Me.imtxt_002 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_001 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.xcbGDS_002 = New System.Windows.Forms.ComboBox
        Me.xdrGDStype = New System.Windows.Forms.ComboBox
        Me.FgrdList = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.xdrMaker = New System.Windows.Forms.ComboBox
        Me.xcbGDS_004 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_003 = New System.Windows.Forms.ComboBox
        Me.xcbGDS_001 = New System.Windows.Forms.ComboBox
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imtxtFrmno_S = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmno_E = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxtFrmhed = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_004 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imtxt_005 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imtxt_003 = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btnSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_019 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_068 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_070 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_013 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        CType(Me.imtxt_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxt_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xdrArea
        '
        Me.xdrArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrArea.Location = New System.Drawing.Point(152, 240)
        Me.xdrArea.Name = "xdrArea"
        Me.xdrArea.Size = New System.Drawing.Size(132, 20)
        Me.xdrArea.TabIndex = 7
        '
        'imtxt_002
        '
        Me.imtxt_002.AutoConvert = False
        Me.imtxt_002.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_002.Format = "Ｚ@"
        Me.imtxt_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_002.Location = New System.Drawing.Point(156, 128)
        Me.imtxt_002.MaxLength = 82
        Me.imtxt_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxt_002.Name = "imtxt_002"
        Me.imtxt_002.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_002.Size = New System.Drawing.Size(241, 19)
        Me.imtxt_002.TabIndex = 2
        '
        'imtxt_001
        '
        Me.imtxt_001.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxt_001.AutoConvert = False
        Me.imtxt_001.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_001.Format = "aA9@"
        Me.imtxt_001.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxt_001.Location = New System.Drawing.Point(156, 104)
        Me.imtxt_001.MaxLength = 11
        Me.imtxt_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxt_001.Name = "imtxt_001"
        Me.imtxt_001.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_001.Size = New System.Drawing.Size(185, 19)
        Me.imtxt_001.TabIndex = 1
        '
        'xcbGDS_002
        '
        Me.xcbGDS_002.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_002.Location = New System.Drawing.Point(532, 176)
        Me.xcbGDS_002.Name = "xcbGDS_002"
        Me.xcbGDS_002.Size = New System.Drawing.Size(217, 20)
        Me.xcbGDS_002.TabIndex = 14
        '
        'xdrGDStype
        '
        Me.xdrGDStype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrGDStype.Location = New System.Drawing.Point(532, 104)
        Me.xdrGDStype.Name = "xdrGDStype"
        Me.xdrGDStype.Size = New System.Drawing.Size(217, 20)
        Me.xdrGDStype.TabIndex = 11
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
        Me.FgrdList.Height = 2895
        Me.FgrdList.Left = 420
        Me.FgrdList.Location = New System.Drawing.Point(28, 328)
        Me.FgrdList.MergeCells = 0
        Me.FgrdList.Name = "FgrdList"
        Me.FgrdList.Rows = 50
        Me.FgrdList.SelectionMode = 0
        Me.FgrdList.ShowComboButton = False
        Me.FgrdList.Size = New System.Drawing.Size(742, 193)
        Me.FgrdList.TabBehavior = 0
        Me.FgrdList.TabIndex = 17
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        Me.FgrdList.Width = 11130
        '
        'xdrMaker
        '
        Me.xdrMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xdrMaker.Location = New System.Drawing.Point(532, 128)
        Me.xdrMaker.Name = "xdrMaker"
        Me.xdrMaker.Size = New System.Drawing.Size(217, 20)
        Me.xdrMaker.TabIndex = 12
        '
        'xcbGDS_004
        '
        Me.xcbGDS_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_004.Location = New System.Drawing.Point(532, 224)
        Me.xcbGDS_004.Name = "xcbGDS_004"
        Me.xcbGDS_004.Size = New System.Drawing.Size(217, 20)
        Me.xcbGDS_004.TabIndex = 16
        '
        'xcbGDS_003
        '
        Me.xcbGDS_003.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_003.Location = New System.Drawing.Point(532, 200)
        Me.xcbGDS_003.Name = "xcbGDS_003"
        Me.xcbGDS_003.Size = New System.Drawing.Size(217, 20)
        Me.xcbGDS_003.TabIndex = 15
        '
        'xcbGDS_001
        '
        Me.xcbGDS_001.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.xcbGDS_001.Location = New System.Drawing.Point(532, 152)
        Me.xcbGDS_001.Name = "xcbGDS_001"
        Me.xcbGDS_001.Size = New System.Drawing.Size(217, 20)
        Me.xcbGDS_001.TabIndex = 13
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
        Me.btnHrdCpy.TabIndex = 31
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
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
        Me.btnSelect.TabIndex = 32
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
        Me.btnBackMenu.TabIndex = 33
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
        '
        'imtxtFrmno_S
        '
        Me.imtxtFrmno_S.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_S.Format = "A9@"
        Me.imtxtFrmno_S.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_S.Location = New System.Drawing.Point(156, 200)
        Me.imtxtFrmno_S.MaxLength = 20
        Me.imtxtFrmno_S.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_S.Name = "imtxtFrmno_S"
        Me.imtxtFrmno_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_S.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmno_S.TabIndex = 5
        '
        'imtxtFrmno_E
        '
        Me.imtxtFrmno_E.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmno_E.Format = "A9@"
        Me.imtxtFrmno_E.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmno_E.Location = New System.Drawing.Point(284, 200)
        Me.imtxtFrmno_E.MaxLength = 20
        Me.imtxtFrmno_E.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmno_E.Name = "imtxtFrmno_E"
        Me.imtxtFrmno_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmno_E.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmno_E.TabIndex = 6
        '
        'imtxtFrmhed
        '
        Me.imtxtFrmhed.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmhed.Format = "A9@"
        Me.imtxtFrmhed.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmhed.Location = New System.Drawing.Point(156, 176)
        Me.imtxtFrmhed.MaxLength = 20
        Me.imtxtFrmhed.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmhed.Name = "imtxtFrmhed"
        Me.imtxtFrmhed.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmhed.Size = New System.Drawing.Size(113, 19)
        Me.imtxtFrmhed.TabIndex = 4
        '
        'imtxt_004
        '
        Me.imtxt_004.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxt_004.AutoConvert = False
        Me.imtxt_004.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_004.Format = "Ｚ"
        Me.imtxt_004.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.imtxt_004.Location = New System.Drawing.Point(285, 240)
        Me.imtxt_004.MaxLength = 3
        Me.imtxt_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.imtxt_004.Name = "imtxt_004"
        Me.imtxt_004.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_004.Size = New System.Drawing.Size(45, 19)
        Me.imtxt_004.TabIndex = 8
        '
        'imtxt_005
        '
        Me.imtxt_005.AllowSpace = GrapeCity.Win.Editors.AllowSpace.None
        Me.imtxt_005.AutoConvert = False
        Me.imtxt_005.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_005.Format = "9Aa@"
        Me.imtxt_005.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxt_005.Location = New System.Drawing.Point(332, 240)
        Me.imtxt_005.MaxLength = 8
        Me.imtxt_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxt_005.Name = "imtxt_005"
        Me.imtxt_005.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_005.Size = New System.Drawing.Size(66, 19)
        Me.imtxt_005.TabIndex = 9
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
        Me.imgHondalogo.TabIndex = 30
        Me.imgHondalogo.TabStop = False
        '
        'imtxt_003
        '
        Me.imtxt_003.AutoConvert = False
        Me.imtxt_003.DisabledBackColor = System.Drawing.Color.White
        Me.imtxt_003.Format = "H@"
        Me.imtxt_003.ImeMode = System.Windows.Forms.ImeMode.KatakanaHalf
        Me.imtxt_003.Location = New System.Drawing.Point(156, 152)
        Me.imtxt_003.MaxLength = 161
        Me.imtxt_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxt_003.Name = "imtxt_003"
        Me.imtxt_003.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxt_003.Size = New System.Drawing.Size(241, 19)
        Me.imtxt_003.TabIndex = 3
        '
        'btnSearch
        '
        Me.btnSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.BackColor = System.Drawing.SystemColors.Control
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSearch.Location = New System.Drawing.Point(696, 253)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnSearch.Size = New System.Drawing.Size(76, 38)
        Me.btnSearch.TabIndex = 40
        Me.btnSearch.TabStop = False
        Me.btnSearch.Text = "SSCommand2"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'lblTotalRec
        '
        Me.lblTotalRec.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec.Location = New System.Drawing.Point(679, 310)
        Me.lblTotalRec.Name = "lblTotalRec"
        Me.lblTotalRec.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec.TabIndex = 45
        Me.lblTotalRec.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_019
        '
        Me.Label1_019.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_019.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_019.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_019.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_019.Location = New System.Drawing.Point(623, 310)
        Me.Label1_019.Name = "Label1_019"
        Me.Label1_019.Size = New System.Drawing.Size(51, 12)
        Me.Label1_019.TabIndex = 44
        Me.Label1_019.Text = "総件数："
        Me.Label1_019.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(756, 310)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 43
        Me.Label1_018.Text = "件"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(392, 80)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_001.TabIndex = 42
        Me.Label_Info_001.Text = "（機種に「C50*」と入力した場合、上3桁が「C50」の情報を検索します。）"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(392, 64)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(314, 20)
        Me.Label_Info_000.TabIndex = 41
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label1_068
        '
        Me.Label1_068.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_068.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_068.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_068.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_068.Location = New System.Drawing.Point(152, 228)
        Me.Label1_068.Name = "Label1_068"
        Me.Label1_068.Size = New System.Drawing.Size(55, 12)
        Me.Label1_068.TabIndex = 39
        Me.Label1_068.Text = "地区"
        '
        'Label1_070
        '
        Me.Label1_070.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_070.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_070.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_070.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_070.Location = New System.Drawing.Point(287, 228)
        Me.Label1_070.Name = "Label1_070"
        Me.Label1_070.Size = New System.Drawing.Size(31, 12)
        Me.Label1_070.TabIndex = 38
        Me.Label1_070.Text = "かな"
        '
        'Label1_071
        '
        Me.Label1_071.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_071.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_071.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_071.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_071.Location = New System.Drawing.Point(332, 228)
        Me.Label1_071.Name = "Label1_071"
        Me.Label1_071.Size = New System.Drawing.Size(35, 12)
        Me.Label1_071.TabIndex = 37
        Me.Label1_071.Text = "番号"
        '
        'Label1_013
        '
        Me.Label1_013.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_013.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_013.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_013.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_013.Location = New System.Drawing.Point(28, 245)
        Me.Label1_013.Name = "Label1_013"
        Me.Label1_013.Size = New System.Drawing.Size(121, 12)
        Me.Label1_013.TabIndex = 36
        Me.Label1_013.Text = "登録番号"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(28, 131)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(121, 12)
        Me.Label1_010.TabIndex = 35
        Me.Label1_010.Text = "お客様名"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(28, 155)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(121, 12)
        Me.Label1_008.TabIndex = 34
        Me.Label1_008.Text = "お客様名フリガナ"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(28, 107)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 0
        Me.Label1_001.Text = "お客様コード"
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
        Me.Label1_006.Text = "ID：ZK21"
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
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "【車両検索】"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 79)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 46
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(31, 78)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_000.TabIndex = 27
        Me.lblMes_000.Text = "検索条件を指定してください。"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(24, 310)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(97, 12)
        Me.Label1_000.TabIndex = 26
        Me.Label1_000.Text = "検索結果"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(444, 107)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(85, 12)
        Me.Label1_005.TabIndex = 25
        Me.Label1_005.Text = "商品区分"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(444, 180)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(85, 12)
        Me.Label1_002.TabIndex = 24
        Me.Label1_002.Text = "タイプ"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(444, 155)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(85, 12)
        Me.Label1_003.TabIndex = 23
        Me.Label1_003.Text = "機種"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(444, 227)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(85, 12)
        Me.Label1_004.TabIndex = 22
        Me.Label1_004.Text = "年式"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(444, 203)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(85, 12)
        Me.Label1_007.TabIndex = 21
        Me.Label1_007.Text = "カラー"
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(444, 132)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(85, 12)
        Me.Label1_009.TabIndex = 20
        Me.Label1_009.Text = "メーカー"
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(28, 179)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(121, 12)
        Me.Label1_011.TabIndex = 19
        Me.Label1_011.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(28, 203)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(121, 12)
        Me.Label1_014.TabIndex = 18
        Me.Label1_014.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(271, 203)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(17, 12)
        Me.Label1_016.TabIndex = 10
        Me.Label1_016.Text = "～"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(24, 300)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 63
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(24, 299)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 64
        '
        'frmZK21
        '
        Me.AcceptButton = Me.btnSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.xdrArea)
        Me.Controls.Add(Me.imtxt_002)
        Me.Controls.Add(Me.imtxt_001)
        Me.Controls.Add(Me.xcbGDS_002)
        Me.Controls.Add(Me.xdrGDStype)
        Me.Controls.Add(Me.FgrdList)
        Me.Controls.Add(Me.xdrMaker)
        Me.Controls.Add(Me.xcbGDS_004)
        Me.Controls.Add(Me.xcbGDS_003)
        Me.Controls.Add(Me.xcbGDS_001)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnSelect)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.imtxtFrmno_S)
        Me.Controls.Add(Me.imtxtFrmno_E)
        Me.Controls.Add(Me.imtxtFrmhed)
        Me.Controls.Add(Me.imtxt_004)
        Me.Controls.Add(Me.imtxt_005)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imtxt_003)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.lblTotalRec)
        Me.Controls.Add(Me.Label1_019)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Controls.Add(Me.Label1_068)
        Me.Controls.Add(Me.Label1_070)
        Me.Controls.Add(Me.Label1_071)
        Me.Controls.Add(Me.Label1_013)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.Label1_016)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmZK21"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19448.91!
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "仕入管理 - 車両検索"
        CType(Me.imtxt_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmno_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmhed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxt_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label

#End Region


End Class
