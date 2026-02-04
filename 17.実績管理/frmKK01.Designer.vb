Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK01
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
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006, btnAplMenu_007, btnAplMenu_001, btnAplMenu_000, btnAplMenu_002)
        Me.optKubn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optKubn_005, optKubn_004, optKubn_003, optKubn_002, optKubn_001, optKubn_000)
        Me.optNewOldKubn = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(optNewOldKubn_002, optNewOldKubn_001, optNewOldKubn_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_001, Label1_002, Label1_016, Label1_003, Label1_000, Label1_030)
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

    Public btnAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public optKubn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public optNewOldKubn As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents vsfArari As OvrFlxGrd
    Public WithEvents xDrtanto As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents sscBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optKubn_005 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optKubn_004 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optKubn_003 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optKubn_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optKubn_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optKubn_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents optNewOldKubn_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optNewOldKubn_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents optNewOldKubn_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents sscSerch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents sscHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents sscPrnt As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents xDrYYMM As System.Windows.Forms.ComboBox 'xDrop_WPOCX.VB6xDrop
    Public WithEvents Label5 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblKensu As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK01))
        Me.vsfArari = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.xDrtanto = New System.Windows.Forms.ComboBox
        Me.sscBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optKubn_005 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optKubn_004 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optKubn_003 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optKubn_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optKubn_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optKubn_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.optNewOldKubn_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optNewOldKubn_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.optNewOldKubn_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.sscSerch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.sscHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.sscPrnt = New CodeArchitects.VB6Library.VB6SSCommand
        Me.xDrYYMM = New System.Windows.Forms.ComboBox
        Me.Label5 = New CodeArchitects.VB6Library.VB6Label
        Me.lblKensu = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.FgrdSum = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        CType(Me.vsfArari, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'vsfArari
        '
        Me.vsfArari.AllowBigSelection = False
        Me.vsfArari.AllowSelection = False
        Me.vsfArari.AllowUserResizing = 1
        Me.vsfArari.Appearance = 1
        Me.vsfArari.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.vsfArari.BackColorFixed = System.Drawing.SystemColors.Control
        Me.vsfArari.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.vsfArari.CellAlignment = 9
        Me.vsfArari.CellChecked = 0
        Me.vsfArari.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.vsfArari.Cols = 10
        Me.vsfArari.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.vsfArari.ComboIndex = -1
        Me.vsfArari.DataMode = 0
        Me.vsfArari.Editable = 1
        Me.vsfArari.EditMaxLength = CType(0, Long)
        Me.vsfArari.EditSelStart = CType(0, Long)
        Me.vsfArari.EditText = Nothing
        Me.vsfArari.ExplorerBar = 1
        Me.vsfArari.FillStyle = 0
        Me.vsfArari.FixedCols = 1
        Me.vsfArari.FixedRows = 1
        Me.vsfArari.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.vsfArari.GridColor = System.Drawing.SystemColors.Control
        Me.vsfArari.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.vsfArari.GridLines = 1
        Me.vsfArari.GridLinesFixed = 1
        Me.vsfArari.Height = 3000
        Me.vsfArari.Left = 315
        Me.vsfArari.Location = New System.Drawing.Point(21, 288)
        Me.vsfArari.MergeCells = 0
        Me.vsfArari.Name = "vsfArari"
        Me.vsfArari.Rows = 50
        Me.vsfArari.SelectionMode = 0
        Me.vsfArari.ShowComboButton = False
        Me.vsfArari.Size = New System.Drawing.Size(755, 200)
        Me.vsfArari.TabBehavior = 0
        Me.vsfArari.TabIndex = 20
        Me.vsfArari.TabStop = False
        Me.vsfArari.Tag = "DataMember=;"
        Me.vsfArari.Width = 11325
        '
        'xDrtanto
        '
        Me.xDrtanto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xDrtanto.Location = New System.Drawing.Point(151, 162)
        Me.xDrtanto.Name = "xDrtanto"
        Me.xDrtanto.Size = New System.Drawing.Size(163, 20)
        Me.xDrtanto.TabIndex = 1
        '
        'sscBackMenu
        '
        Me.sscBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.sscBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sscBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.sscBackMenu.Location = New System.Drawing.Point(696, 528)
        Me.sscBackMenu.Name = "sscBackMenu"
        Me.sscBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.sscBackMenu.TabIndex = 31
        Me.sscBackMenu.TabStop = False
        Me.sscBackMenu.Text = "メニューへ戻る"
        Me.sscBackMenu.UseVisualStyleBackColor = False
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_003)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_004)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_005)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_006)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_007)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_001)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_000)
        Me.imgHondalogo.Controls.Add(Me.btnAplMenu_002)
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(790, 50)
        Me.imgHondalogo.TabIndex = 22
        Me.imgHondalogo.TabStop = False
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
        Me.btnAplMenu_003.TabIndex = 23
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
        Me.btnAplMenu_004.TabIndex = 24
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
        Me.btnAplMenu_005.TabIndex = 25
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
        Me.btnAplMenu_006.TabIndex = 26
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
        Me.btnAplMenu_007.TabIndex = 27
        Me.btnAplMenu_007.TabStop = False
        Me.btnAplMenu_007.Text = "SSCommand1"
        Me.btnAplMenu_007.UseVisualStyleBackColor = False
        '
        'btnAplMenu_001
        '
        Me.btnAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_001.Location = New System.Drawing.Point(636, 0)
        Me.btnAplMenu_001.Name = "btnAplMenu_001"
        Me.btnAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_001.Size = New System.Drawing.Size(79, 2)
        Me.btnAplMenu_001.TabIndex = 28
        Me.btnAplMenu_001.Text = "SSCommand1"
        Me.btnAplMenu_001.UseVisualStyleBackColor = False
        Me.btnAplMenu_001.Visible = False
        '
        'btnAplMenu_000
        '
        Me.btnAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAplMenu_000.Location = New System.Drawing.Point(66, 0)
        Me.btnAplMenu_000.Name = "btnAplMenu_000"
        Me.btnAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAplMenu_000.Size = New System.Drawing.Size(79, 2)
        Me.btnAplMenu_000.TabIndex = 33
        Me.btnAplMenu_000.Text = "SSCommand1"
        Me.btnAplMenu_000.UseVisualStyleBackColor = False
        Me.btnAplMenu_000.Visible = False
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
        Me.btnAplMenu_002.TabIndex = 34
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.Text = "SSCommand1"
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
        Me.btnAplMenu_002.Visible = False
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.optKubn_005)
        Me.Frame2.Controls.Add(Me.optKubn_004)
        Me.Frame2.Controls.Add(Me.optKubn_003)
        Me.Frame2.Controls.Add(Me.optKubn_002)
        Me.Frame2.Controls.Add(Me.optKubn_001)
        Me.Frame2.Controls.Add(Me.optKubn_000)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(455, 122)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(313, 50)
        Me.Frame2.TabIndex = 19
        '
        'optKubn_005
        '
        Me.optKubn_005.BackColor = System.Drawing.Color.White
        Me.optKubn_005.Checked = True
        Me.optKubn_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_005.Location = New System.Drawing.Point(140, 28)
        Me.optKubn_005.Name = "optKubn_005"
        Me.optKubn_005.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_005.TabIndex = 7
        Me.optKubn_005.TabStop = True
        Me.optKubn_005.Text = "部品用品"
        Me.optKubn_005.UseVisualStyleBackColor = False
        '
        'optKubn_004
        '
        Me.optKubn_004.BackColor = System.Drawing.Color.White
        Me.optKubn_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_004.Location = New System.Drawing.Point(68, 28)
        Me.optKubn_004.Name = "optKubn_004"
        Me.optKubn_004.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_004.TabIndex = 6
        Me.optKubn_004.TabStop = True
        Me.optKubn_004.Text = "その他"
        Me.optKubn_004.UseVisualStyleBackColor = False
        '
        'optKubn_003
        '
        Me.optKubn_003.BackColor = System.Drawing.Color.White
        Me.optKubn_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_003.Location = New System.Drawing.Point(0, 28)
        Me.optKubn_003.Name = "optKubn_003"
        Me.optKubn_003.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_003.TabIndex = 5
        Me.optKubn_003.TabStop = True
        Me.optKubn_003.Text = "四輪"
        Me.optKubn_003.UseVisualStyleBackColor = False
        '
        'optKubn_002
        '
        Me.optKubn_002.BackColor = System.Drawing.Color.White
        Me.optKubn_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_002.Location = New System.Drawing.Point(140, 12)
        Me.optKubn_002.Name = "optKubn_002"
        Me.optKubn_002.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_002.TabIndex = 4
        Me.optKubn_002.TabStop = True
        Me.optKubn_002.Text = "汎用"
        Me.optKubn_002.UseVisualStyleBackColor = False
        '
        'optKubn_001
        '
        Me.optKubn_001.BackColor = System.Drawing.Color.White
        Me.optKubn_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_001.Location = New System.Drawing.Point(68, 12)
        Me.optKubn_001.Name = "optKubn_001"
        Me.optKubn_001.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_001.TabIndex = 3
        Me.optKubn_001.TabStop = True
        Me.optKubn_001.Text = "自転車"
        Me.optKubn_001.UseVisualStyleBackColor = False
        '
        'optKubn_000
        '
        Me.optKubn_000.BackColor = System.Drawing.Color.White
        Me.optKubn_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optKubn_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optKubn_000.Location = New System.Drawing.Point(0, 12)
        Me.optKubn_000.Name = "optKubn_000"
        Me.optKubn_000.Size = New System.Drawing.Size(73, 20)
        Me.optKubn_000.TabIndex = 2
        Me.optKubn_000.TabStop = True
        Me.optKubn_000.Text = "二輪"
        Me.optKubn_000.UseVisualStyleBackColor = False
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.optNewOldKubn_002)
        Me.Frame1.Controls.Add(Me.optNewOldKubn_001)
        Me.Frame1.Controls.Add(Me.optNewOldKubn_000)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(455, 169)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(225, 40)
        Me.Frame1.TabIndex = 18
        '
        'optNewOldKubn_002
        '
        Me.optNewOldKubn_002.BackColor = System.Drawing.Color.White
        Me.optNewOldKubn_002.Checked = True
        Me.optNewOldKubn_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optNewOldKubn_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optNewOldKubn_002.Location = New System.Drawing.Point(140, 12)
        Me.optNewOldKubn_002.Name = "optNewOldKubn_002"
        Me.optNewOldKubn_002.Size = New System.Drawing.Size(77, 20)
        Me.optNewOldKubn_002.TabIndex = 10
        Me.optNewOldKubn_002.TabStop = True
        Me.optNewOldKubn_002.Text = "指定なし"
        Me.optNewOldKubn_002.UseVisualStyleBackColor = False
        '
        'optNewOldKubn_001
        '
        Me.optNewOldKubn_001.BackColor = System.Drawing.Color.White
        Me.optNewOldKubn_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optNewOldKubn_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optNewOldKubn_001.Location = New System.Drawing.Point(68, 12)
        Me.optNewOldKubn_001.Name = "optNewOldKubn_001"
        Me.optNewOldKubn_001.Size = New System.Drawing.Size(73, 20)
        Me.optNewOldKubn_001.TabIndex = 9
        Me.optNewOldKubn_001.TabStop = True
        Me.optNewOldKubn_001.Text = "中古車"
        Me.optNewOldKubn_001.UseVisualStyleBackColor = False
        '
        'optNewOldKubn_000
        '
        Me.optNewOldKubn_000.BackColor = System.Drawing.Color.White
        Me.optNewOldKubn_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optNewOldKubn_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.optNewOldKubn_000.Location = New System.Drawing.Point(0, 12)
        Me.optNewOldKubn_000.Name = "optNewOldKubn_000"
        Me.optNewOldKubn_000.Size = New System.Drawing.Size(73, 20)
        Me.optNewOldKubn_000.TabIndex = 8
        Me.optNewOldKubn_000.TabStop = True
        Me.optNewOldKubn_000.Text = "新車"
        Me.optNewOldKubn_000.UseVisualStyleBackColor = False
        '
        'sscSerch
        '
        Me.sscSerch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscSerch.BackColor = System.Drawing.SystemColors.Control
        Me.sscSerch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sscSerch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.sscSerch.Location = New System.Drawing.Point(700, 212)
        Me.sscSerch.Name = "sscSerch"
        Me.sscSerch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscSerch.Size = New System.Drawing.Size(76, 38)
        Me.sscSerch.TabIndex = 29
        Me.sscSerch.TabStop = False
        Me.sscSerch.Text = "検索"
        Me.sscSerch.UseVisualStyleBackColor = False
        '
        'sscHrdCpy
        '
        Me.sscHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.sscHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sscHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.sscHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.sscHrdCpy.Name = "sscHrdCpy"
        Me.sscHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscHrdCpy.Size = New System.Drawing.Size(22, 18)
        Me.sscHrdCpy.TabIndex = 30
        Me.sscHrdCpy.TabStop = False
        Me.sscHrdCpy.UseVisualStyleBackColor = False
        '
        'sscPrnt
        '
        Me.sscPrnt.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscPrnt.BackColor = System.Drawing.SystemColors.Control
        Me.sscPrnt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.sscPrnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.sscPrnt.Location = New System.Drawing.Point(20, 528)
        Me.sscPrnt.Name = "sscPrnt"
        Me.sscPrnt.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.sscPrnt.Size = New System.Drawing.Size(76, 38)
        Me.sscPrnt.TabIndex = 32
        Me.sscPrnt.TabStop = False
        Me.sscPrnt.Text = "粗利管理表印刷"
        Me.sscPrnt.UseVisualStyleBackColor = False
        '
        'xDrYYMM
        '
        Me.xDrYYMM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.xDrYYMM.Location = New System.Drawing.Point(151, 135)
        Me.xDrYYMM.Name = "xDrYYMM"
        Me.xDrYYMM.Size = New System.Drawing.Size(163, 20)
        Me.xDrYYMM.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.Control
        Me.Label5.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label5.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(742, 268)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 13)
        Me.Label5.TabIndex = 37
        Me.Label5.Text = "件"
        '
        'lblKensu
        '
        Me.lblKensu.BackColor = System.Drawing.SystemColors.Control
        Me.lblKensu.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblKensu.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblKensu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKensu.Location = New System.Drawing.Point(678, 268)
        Me.lblKensu.Name = "lblKensu"
        Me.lblKensu.Size = New System.Drawing.Size(59, 15)
        Me.lblKensu.TabIndex = 36
        Me.lblKensu.Text = "99999"
        Me.lblKensu.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(624, 268)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(73, 15)
        Me.Label2.TabIndex = 35
        Me.Label2.Text = "総件数："
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 38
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
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "【粗利管理】"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(20, 137)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 13
        Me.Label1_001.Text = "集計年月"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(359, 137)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(89, 12)
        Me.Label1_002.TabIndex = 17
        Me.Label1_002.Text = "区分"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11685.0!
        Me.Line1.X2 = 225.0!
        Me.Line1.Y1 = 3900.0!
        Me.Line1.Y2 = 3900.0!
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(20, 268)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(282, 12)
        Me.Label1_016.TabIndex = 16
        Me.Label1_016.Text = "粗利管理表"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11685.0!
        Me.Line2.X2 = 225.0!
        Me.Line2.Y1 = 3900.0!
        Me.Line2.Y2 = 3900.0!
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(359, 184)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(89, 12)
        Me.Label1_003.TabIndex = 15
        Me.Label1_003.Text = "新中区分"
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(20, 169)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.TabIndex = 14
        Me.Label1_000.Text = "担当者"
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
        Me.Label1_030.TabIndex = 12
        Me.Label1_030.Text = "ID：KK01"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(357, 21)
        Me.lblMes_000.TabIndex = 11
        Me.lblMes_000.Text = "検索条件を指定し、検索ボタンを押してください。"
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
        Me.FgrdSum.Left = 300
        Me.FgrdSum.Location = New System.Drawing.Point(20, 496)
        Me.FgrdSum.MergeCells = 0
        Me.FgrdSum.Name = "FgrdSum"
        Me.FgrdSum.Rows = 50
        Me.FgrdSum.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.FgrdSum.SelectionMode = 0
        Me.FgrdSum.ShowComboButton = False
        Me.FgrdSum.Size = New System.Drawing.Size(755, 19)
        Me.FgrdSum.StyleInfo = resources.GetString("FgrdSum.StyleInfo")
        Me.FgrdSum.TabBehavior = 0
        Me.FgrdSum.TabIndex = 66
        Me.FgrdSum.TabStop = False
        Me.FgrdSum.Tag = "DataMember=;"
        Me.FgrdSum.Width = 11325
        '
        'frmKK01
        '
        Me.AcceptButton = Me.sscSerch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.FgrdSum)
        Me.Controls.Add(Me.vsfArari)
        Me.Controls.Add(Me.xDrtanto)
        Me.Controls.Add(Me.sscBackMenu)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.sscSerch)
        Me.Controls.Add(Me.sscHrdCpy)
        Me.Controls.Add(Me.sscPrnt)
        Me.Controls.Add(Me.xDrYYMM)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblKensu)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.lblMes_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKK01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "実績管理 - 粗利管理"
        CType(Me.vsfArari, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        Me.Frame2.ResumeLayout(False)
        Me.Frame1.ResumeLayout(False)
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents FgrdSum As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd

#End Region


End Class
