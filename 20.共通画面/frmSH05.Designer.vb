Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmSH05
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
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_011, Label1_010, Label1_009, Label1_008, Label1_007, Label1_006, Label1_005, Label1_000, Label1_016, Label1_004, Label1_001, Label1_030, Label1_031, Label1_002, Label1_003)
        Me.lblCount = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCount_000, lblCount_003)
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
    Public lblCount As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label_Info As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    ' MODIFIED tada
    Public WithEvents imtxtSyanaiKisyu As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents grdGds As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents imnumLted As GrapeCity.Win.Editors.GcNumber
    Public WithEvents imnumSTed As GrapeCity.Win.Editors.GcNumber
    Public WithEvents cmdSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSerch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboGdsType As System.Windows.Forms.ComboBox
    Public WithEvents cboMaker As System.Windows.Forms.ComboBox
    Public WithEvents cboCatalog As System.Windows.Forms.ComboBox
    Public WithEvents cboStore As System.Windows.Forms.ComboBox
    Public WithEvents cboMdy As System.Windows.Forms.ComboBox
    Public WithEvents cboColor As System.Windows.Forms.ComboBox
    Public WithEvents cboGroup As System.Windows.Forms.ComboBox
    Public WithEvents cboGdsKind As System.Windows.Forms.ComboBox
    ' MODIFIED tada
    Public WithEvents imtxtSyanaiType As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents btnClear As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_011 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_009 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_Info_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_031 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSH05))
        Dim NumberSignDisplayField1 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField1 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange1 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Dim NumberSignDisplayField2 As GrapeCity.Win.Editors.Fields.NumberSignDisplayField = New GrapeCity.Win.Editors.Fields.NumberSignDisplayField
        Dim NumberIntegerPartDisplayField2 As GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField = New GrapeCity.Win.Editors.Fields.NumberIntegerPartDisplayField
        Dim InvalidRange2 As GrapeCity.Win.Editors.GcNumberValidator.InvalidRange = New GrapeCity.Win.Editors.GcNumberValidator.InvalidRange
        Me.imtxtSyanaiKisyu = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.grdGds = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.imnumLted = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.imnumSTed = New GrapeCity.Win.Editors.GcNumber(Me.components)
        Me.cmdSelect = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSerch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboGdsType = New System.Windows.Forms.ComboBox
        Me.cboMaker = New System.Windows.Forms.ComboBox
        Me.cboCatalog = New System.Windows.Forms.ComboBox
        Me.cboStore = New System.Windows.Forms.ComboBox
        Me.cboMdy = New System.Windows.Forms.ComboBox
        Me.cboColor = New System.Windows.Forms.ComboBox
        Me.cboGroup = New System.Windows.Forms.ComboBox
        Me.cboGdsKind = New System.Windows.Forms.ComboBox
        Me.imtxtSyanaiType = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.btnClear = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_011 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_009 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_Info_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_031 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.GcNumberValidator1 = New GrapeCity.Win.Editors.GcNumberValidator
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        Me.imtxtFrmHead = New GrapeCity.Win.Editors.GcTextBox(Me.components)
        Me.VB6Label1 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.imtxtSyanaiKisyu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdGds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumLted, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imnumSTed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtSyanaiType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imtxtFrmHead, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'imtxtSyanaiKisyu
        '
        Me.imtxtSyanaiKisyu.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtSyanaiKisyu.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtSyanaiKisyu.Location = New System.Drawing.Point(536, 192)
        Me.imtxtSyanaiKisyu.MaxLength = 7
        Me.imtxtSyanaiKisyu.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtSyanaiKisyu.Name = "imtxtSyanaiKisyu"
        Me.imtxtSyanaiKisyu.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtSyanaiKisyu.Size = New System.Drawing.Size(241, 20)
        Me.imtxtSyanaiKisyu.TabIndex = 11
        '
        'grdGds
        '
        Me.grdGds.AllowBigSelection = False
        Me.grdGds.AllowSelection = False
        Me.grdGds.AllowUserResizing = 1
        Me.grdGds.Appearance = 1
        Me.grdGds.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdGds.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdGds.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdGds.CellAlignment = 9
        Me.grdGds.CellChecked = 0
        Me.grdGds.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdGds.Cols = 10
        Me.grdGds.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdGds.ComboIndex = -1
        Me.grdGds.DataMode = 0
        Me.grdGds.Editable = 1
        Me.grdGds.EditMaxLength = CType(0, Long)
        Me.grdGds.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdGds.EditSelStart = CType(0, Long)
        Me.grdGds.EditText = Nothing
        Me.grdGds.ExplorerBar = 1
        Me.grdGds.FillStyle = 0
        Me.grdGds.FixedCols = 1
        Me.grdGds.FixedRows = 1
        Me.grdGds.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdGds.GridColor = System.Drawing.SystemColors.Control
        Me.grdGds.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdGds.GridLines = 1
        Me.grdGds.GridLinesFixed = 1
        Me.grdGds.Height = 3135
        Me.grdGds.Left = 240
        Me.grdGds.Location = New System.Drawing.Point(16, 312)
        Me.grdGds.MergeCells = 0
        Me.grdGds.Name = "grdGds"
        Me.grdGds.Redraw = 0
        Me.grdGds.Rows = 50
        Me.grdGds.SelectionMode = 0
        Me.grdGds.ShowComboButton = False
        Me.grdGds.Size = New System.Drawing.Size(769, 209)
        Me.grdGds.StyleInfo = resources.GetString("grdGds.StyleInfo")
        Me.grdGds.TabBehavior = 0
        Me.grdGds.TabIndex = 14
        Me.grdGds.Tag = "DataMember=;"
        Me.grdGds.VirtualData = False
        Me.grdGds.Width = 11535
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
        Me.imgHondalogo.TabIndex = 16
        Me.imgHondalogo.TabStop = False
        '
        'imnumLted
        '
        Me.imnumLted.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField1.GroupSizes = New Integer() {0}
        Me.imnumLted.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField1, NumberIntegerPartDisplayField1})
        Me.imnumLted.DropDown.AllowDrop = False
        Me.imnumLted.Fields.DecimalPart.MaxDigits = 0
        Me.imnumLted.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumLted.Fields.IntegerPart.MaxDigits = 4
        Me.imnumLted.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumLted.Location = New System.Drawing.Point(664, 120)
        Me.imnumLted.Name = "imnumLted"
        Me.GcShortcut1.SetShortcuts(Me.imnumLted, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumLted, Object), CType(Me.imnumLted, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumLted.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumLted.Size = New System.Drawing.Size(113, 17)
        Me.imnumLted.Spin.AllowSpin = False
        Me.imnumLted.TabIndex = 8
        InvalidRange1.MaxValue = New Decimal(New Integer() {99999, 0, 0, 0})
        InvalidRange1.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumLted).AddRange(New Object() {InvalidRange1})
        Me.imnumLted.Value = Nothing
        Me.imnumLted.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
        '
        'imnumSTed
        '
        Me.imnumSTed.DisabledBackColor = System.Drawing.Color.White
        NumberIntegerPartDisplayField2.GroupSizes = New Integer() {0}
        Me.imnumSTed.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.NumberDisplayField() {NumberSignDisplayField2, NumberIntegerPartDisplayField2})
        Me.imnumSTed.DropDown.AllowDrop = False
        Me.imnumSTed.Fields.DecimalPart.MaxDigits = 0
        Me.imnumSTed.Fields.IntegerPart.GroupSizes = New Integer() {0}
        Me.imnumSTed.Fields.IntegerPart.MaxDigits = 4
        Me.imnumSTed.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.imnumSTed.Location = New System.Drawing.Point(536, 120)
        Me.imnumSTed.Name = "imnumSTed"
        Me.GcShortcut1.SetShortcuts(Me.imnumSTed, New GrapeCity.Win.Editors.ShortcutCollection(New System.Windows.Forms.Keys() {System.Windows.Forms.Keys.OemMinus, System.Windows.Forms.Keys.Subtract}, New Object() {CType(Me.imnumSTed, Object), CType(Me.imnumSTed, Object)}, New String() {"SwitchSign", "SwitchSign"}))
        Me.imnumSTed.SingleBorderColor = System.Drawing.Color.Black
        Me.imnumSTed.Size = New System.Drawing.Size(113, 17)
        Me.imnumSTed.Spin.AllowSpin = False
        Me.imnumSTed.TabIndex = 7
        InvalidRange2.MaxValue = New Decimal(New Integer() {9999, 0, 0, 0})
        InvalidRange2.MinValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.GcNumberValidator1.GetValidateItems(Me.imnumSTed).AddRange(New Object() {InvalidRange2})
        Me.imnumSTed.Value = Nothing
        Me.imnumSTed.ValueSign = GrapeCity.Win.Editors.ValueSignControl.Positive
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
        Me.cmdSelect.TabIndex = 15
        Me.cmdSelect.Text = "SSCommand3"
        Me.cmdSelect.UseVisualStyleBackColor = False
        '
        'cmdClose
        '
        Me.cmdClose.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.BackColor = System.Drawing.SystemColors.Control
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.TabIndex = 16
        Me.cmdClose.Text = "SSCommand3"
        Me.cmdClose.UseVisualStyleBackColor = False
        '
        'cmdSerch
        '
        Me.cmdSerch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSerch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSerch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSerch.Location = New System.Drawing.Point(696, 240)
        Me.cmdSerch.Name = "cmdSerch"
        Me.cmdSerch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSerch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSerch.TabIndex = 13
        Me.cmdSerch.Text = "SSCommand3"
        Me.cmdSerch.UseVisualStyleBackColor = False
        '
        'cmdHrdCpy
        '
        Me.cmdHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHrdCpy.Location = New System.Drawing.Point(768, 56)
        Me.cmdHrdCpy.Name = "cmdHrdCpy"
        Me.cmdHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHrdCpy.TabIndex = 20
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'cboGdsType
        '
        Me.cboGdsType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGdsType.Location = New System.Drawing.Point(144, 120)
        Me.cboGdsType.Name = "cboGdsType"
        Me.cboGdsType.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsType.TabIndex = 0
        '
        'cboMaker
        '
        Me.cboMaker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMaker.Location = New System.Drawing.Point(144, 144)
        Me.cboMaker.Name = "cboMaker"
        Me.cboMaker.Size = New System.Drawing.Size(241, 20)
        Me.cboMaker.TabIndex = 1
        '
        'cboCatalog
        '
        Me.cboCatalog.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCatalog.Location = New System.Drawing.Point(536, 144)
        Me.cboCatalog.Name = "cboCatalog"
        Me.cboCatalog.Size = New System.Drawing.Size(241, 20)
        Me.cboCatalog.TabIndex = 9
        '
        'cboStore
        '
        Me.cboStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStore.Location = New System.Drawing.Point(536, 168)
        Me.cboStore.Name = "cboStore"
        Me.cboStore.Size = New System.Drawing.Size(241, 20)
        Me.cboStore.TabIndex = 10
        '
        'cboMdy
        '
        Me.cboMdy.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboMdy.Location = New System.Drawing.Point(144, 240)
        Me.cboMdy.Name = "cboMdy"
        Me.cboMdy.Size = New System.Drawing.Size(241, 20)
        Me.cboMdy.TabIndex = 5
        '
        'cboColor
        '
        Me.cboColor.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboColor.Location = New System.Drawing.Point(144, 216)
        Me.cboColor.Name = "cboColor"
        Me.cboColor.Size = New System.Drawing.Size(241, 20)
        Me.cboColor.TabIndex = 4
        '
        'cboGroup
        '
        Me.cboGroup.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGroup.Location = New System.Drawing.Point(144, 192)
        Me.cboGroup.Name = "cboGroup"
        Me.cboGroup.Size = New System.Drawing.Size(241, 20)
        Me.cboGroup.TabIndex = 3
        '
        'cboGdsKind
        '
        Me.cboGdsKind.ImeMode = System.Windows.Forms.ImeMode.Hiragana
        Me.cboGdsKind.Location = New System.Drawing.Point(144, 168)
        Me.cboGdsKind.Name = "cboGdsKind"
        Me.cboGdsKind.Size = New System.Drawing.Size(241, 20)
        Me.cboGdsKind.TabIndex = 2
        '
        'imtxtSyanaiType
        '
        Me.imtxtSyanaiType.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtSyanaiType.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtSyanaiType.Location = New System.Drawing.Point(536, 216)
        Me.imtxtSyanaiType.MaxLength = 5
        Me.imtxtSyanaiType.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtSyanaiType.Name = "imtxtSyanaiType"
        Me.imtxtSyanaiType.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtSyanaiType.Size = New System.Drawing.Size(241, 20)
        Me.imtxtSyanaiType.TabIndex = 12
        '
        'btnClear
        '
        Me.btnClear.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClear.BackColor = System.Drawing.SystemColors.Control
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnClear.Location = New System.Drawing.Point(325, 96)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnClear.Size = New System.Drawing.Size(60, 20)
        Me.btnClear.TabIndex = 39
        Me.btnClear.TabStop = False
        Me.btnClear.Text = "クリア"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'Label1_011
        '
        Me.Label1_011.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_011.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_011.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_011.Location = New System.Drawing.Point(408, 219)
        Me.Label1_011.Name = "Label1_011"
        Me.Label1_011.Size = New System.Drawing.Size(121, 12)
        Me.Label1_011.TabIndex = 38
        Me.Label1_011.Text = "社内タイプ"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(408, 195)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(121, 12)
        Me.Label1_010.TabIndex = 37
        Me.Label1_010.Text = "社内機種"
        '
        'lblCount_000
        '
        Me.lblCount_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_000.Location = New System.Drawing.Point(668, 297)
        Me.lblCount_000.Name = "lblCount_000"
        Me.lblCount_000.Size = New System.Drawing.Size(117, 13)
        Me.lblCount_000.TabIndex = 36
        Me.lblCount_000.Text = "99,999,999 件"
        Me.lblCount_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblCount_003
        '
        Me.lblCount_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_003.Location = New System.Drawing.Point(643, 296)
        Me.lblCount_003.Name = "lblCount_003"
        Me.lblCount_003.Size = New System.Drawing.Size(58, 13)
        Me.lblCount_003.TabIndex = 35
        Me.lblCount_003.Text = "総件数："
        '
        'Label1_009
        '
        Me.Label1_009.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_009.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_009.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_009.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_009.Location = New System.Drawing.Point(650, 123)
        Me.Label1_009.Name = "Label1_009"
        Me.Label1_009.Size = New System.Drawing.Size(17, 12)
        Me.Label1_009.TabIndex = 26
        Me.Label1_009.Text = "～"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(408, 171)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(121, 12)
        Me.Label1_008.TabIndex = 30
        Me.Label1_008.Text = "自店カテゴリ"
        '
        'Label_Info_000
        '
        Me.Label_Info_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_000.Location = New System.Drawing.Point(390, 64)
        Me.Label_Info_000.Name = "Label_Info_000"
        Me.Label_Info_000.Size = New System.Drawing.Size(393, 17)
        Me.Label_Info_000.TabIndex = 22
        Me.Label_Info_000.Text = "検索条件に「*」を入力すると、あいまい検索が可能です。"
        '
        'Label_Info_001
        '
        Me.Label_Info_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_Info_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_Info_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label_Info_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_Info_001.Location = New System.Drawing.Point(390, 81)
        Me.Label_Info_001.Name = "Label_Info_001"
        Me.Label_Info_001.Size = New System.Drawing.Size(410, 21)
        Me.Label_Info_001.TabIndex = 23
        Me.Label_Info_001.Text = "（商品機種に「*1234」と入力した場合、下4桁が「1234」の情報を検索します。）"
        '
        'Label1_007
        '
        Me.Label1_007.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_007.Location = New System.Drawing.Point(408, 147)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(121, 12)
        Me.Label1_007.TabIndex = 28
        Me.Label1_007.Text = "カタログカテゴリ"
        '
        'Label1_006
        '
        Me.Label1_006.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_006.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_006.Location = New System.Drawing.Point(16, 219)
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(121, 12)
        Me.Label1_006.TabIndex = 32
        Me.Label1_006.Text = "カラー"
        '
        'Label1_005
        '
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(16, 243)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(121, 12)
        Me.Label1_005.TabIndex = 33
        Me.Label1_005.Text = "年式"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(16, 195)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 31
        Me.Label1_000.Text = "タイプ"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(16, 296)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(129, 17)
        Me.Label1_016.TabIndex = 34
        Me.Label1_016.Text = "検索結果"
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(16, 123)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(121, 12)
        Me.Label1_004.TabIndex = 24
        Me.Label1_004.Text = "商品区分"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(408, 123)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 25
        Me.Label1_001.Text = "排気量"
        '
        'Label1_030
        '
        Me.Label1_030.AutoSize = True
        Me.Label1_030.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_030.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_030.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_030.ForeColor = System.Drawing.Color.Black
        Me.Label1_030.Location = New System.Drawing.Point(712, 53)
        Me.Label1_030.Name = "Label1_030"
        Me.Label1_030.Size = New System.Drawing.Size(24, 13)
        Me.Label1_030.TabIndex = 17
        Me.Label1_030.Text = "ID："
        '
        'Label1_031
        '
        Me.Label1_031.AutoSize = True
        Me.Label1_031.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_031.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_031.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_031.ForeColor = System.Drawing.Color.Black
        Me.Label1_031.Location = New System.Drawing.Point(736, 53)
        Me.Label1_031.Name = "Label1_031"
        Me.Label1_031.Size = New System.Drawing.Size(34, 13)
        Me.Label1_031.TabIndex = 18
        Me.Label1_031.Text = "SH05"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(166, 17)
        Me.lblMes_000.TabIndex = 21
        Me.lblMes_000.Text = "商品を選択してください。"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(16, 147)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(121, 12)
        Me.Label1_002.TabIndex = 27
        Me.Label1_002.Text = "メーカー"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(16, 171)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(121, 12)
        Me.Label1_003.TabIndex = 29
        Me.Label1_003.Text = "機種"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 40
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
        Me.Label4.Size = New System.Drawing.Size(94, 16)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "【商品選択】"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Label3.Enabled = False
        Me.Label3.Location = New System.Drawing.Point(18, 286)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(756, 1)
        Me.Label3.TabIndex = 64
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label2.Enabled = False
        Me.Label2.Location = New System.Drawing.Point(18, 285)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(756, 2)
        Me.Label2.TabIndex = 65
        '
        'imtxtFrmHead
        '
        Me.imtxtFrmHead.DisabledBackColor = System.Drawing.Color.White
        Me.imtxtFrmHead.Format = "Aa9@"
        Me.imtxtFrmHead.ImeMode = System.Windows.Forms.ImeMode.Off
        Me.imtxtFrmHead.Location = New System.Drawing.Point(536, 96)
        Me.imtxtFrmHead.MaxLength = 20
        Me.imtxtFrmHead.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.[Byte]
        Me.imtxtFrmHead.Name = "imtxtFrmHead"
        Me.imtxtFrmHead.SingleBorderColor = System.Drawing.Color.Black
        Me.imtxtFrmHead.Size = New System.Drawing.Size(241, 20)
        Me.imtxtFrmHead.TabIndex = 6
        '
        'VB6Label1
        '
        Me.VB6Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.VB6Label1.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.VB6Label1.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.VB6Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VB6Label1.Location = New System.Drawing.Point(408, 99)
        Me.VB6Label1.Name = "VB6Label1"
        Me.VB6Label1.Size = New System.Drawing.Size(121, 12)
        Me.VB6Label1.TabIndex = 67
        Me.VB6Label1.Text = "ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD"
        '
        'frmSH05
        '
        Me.AcceptButton = Me.cmdSerch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.imtxtFrmHead)
        Me.Controls.Add(Me.VB6Label1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblCount_003)
        Me.Controls.Add(Me.imtxtSyanaiKisyu)
        Me.Controls.Add(Me.grdGds)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.imnumLted)
        Me.Controls.Add(Me.imnumSTed)
        Me.Controls.Add(Me.cmdSelect)
        Me.Controls.Add(Me.cmdClose)
        Me.Controls.Add(Me.cmdSerch)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.cboGdsType)
        Me.Controls.Add(Me.cboMaker)
        Me.Controls.Add(Me.cboCatalog)
        Me.Controls.Add(Me.cboStore)
        Me.Controls.Add(Me.cboMdy)
        Me.Controls.Add(Me.cboColor)
        Me.Controls.Add(Me.cboGroup)
        Me.Controls.Add(Me.cboGdsKind)
        Me.Controls.Add(Me.imtxtSyanaiType)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.Label1_011)
        Me.Controls.Add(Me.Label1_010)
        Me.Controls.Add(Me.lblCount_000)
        Me.Controls.Add(Me.Label1_009)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label_Info_001)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.Label1_031)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label_Info_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.MinButton = False
        Me.MinimizeBox = False
        Me.Name = "frmSH05"
        Me.ScaleHeight = 15990.05!
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 19399.92!
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "商品選択"
        CType(Me.imtxtSyanaiKisyu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdGds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumLted, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imnumSTed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtSyanaiType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imtxtFrmHead, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcNumberValidator1 As GrapeCity.Win.Editors.GcNumberValidator
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Public WithEvents imtxtFrmHead As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents VB6Label1 As CodeArchitects.VB6Library.VB6Label

#End Region


End Class
