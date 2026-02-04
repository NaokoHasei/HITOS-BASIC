Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK03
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
        Me.cmdAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdAplMenu_003, cmdAplMenu_002, cmdAplMenu_006, cmdAplMenu_005, cmdAplMenu_004, cmdAplMenu_001, cmdAplMenu_000, cmdAplMenu_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_030, Label1_008, Label1_016)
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

    Public cmdAplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents oFG As OvrFlxGrd
    Public WithEvents Picture1 As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents lblNengetu As CodeArchitects.VB6Library.VB6Label
    Public WithEvents txtHidden2 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents txtHidden1 As CodeArchitects.VB6Library.VB6TextBox
    Public WithEvents cmdAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdInsert As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK03))
        Me.oFG = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Picture1 = New CodeArchitects.VB6Library.VB6PictureBox
        Me.lblNengetu = New CodeArchitects.VB6Library.VB6Label
        Me.txtHidden2 = New CodeArchitects.VB6Library.VB6TextBox
        Me.txtHidden1 = New CodeArchitects.VB6Library.VB6TextBox
        Me.cmdAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdInsert = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.cmdAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        CType(Me.oFG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Picture1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Picture1.SuspendLayout()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'oFG
        '
        Me.oFG.AllowBigSelection = False
        Me.oFG.AllowSelection = False
        Me.oFG.AllowUserResizing = 1
        Me.oFG.Appearance = 1
        Me.oFG.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.oFG.BackColorFixed = System.Drawing.SystemColors.Control
        Me.oFG.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.oFG.CellAlignment = 9
        Me.oFG.CellChecked = 0
        Me.oFG.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.oFG.Cols = 10
        Me.oFG.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.oFG.ComboIndex = -1
        Me.oFG.DataMode = 0
        Me.oFG.Editable = 1
        Me.oFG.EditMaxLength = CType(0, Long)
        Me.oFG.EditSelStart = CType(0, Long)
        Me.oFG.EditText = Nothing
        Me.oFG.ExplorerBar = 1
        Me.oFG.FillStyle = 0
        Me.oFG.FixedCols = 1
        Me.oFG.FixedRows = 1
        Me.oFG.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.oFG.GridColor = System.Drawing.SystemColors.Control
        Me.oFG.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.oFG.GridLines = 1
        Me.oFG.GridLinesFixed = 1
        Me.oFG.Height = 4350
        Me.oFG.Left = 480
        Me.oFG.Location = New System.Drawing.Point(32, 216)
        Me.oFG.MergeCells = 0
        Me.oFG.Name = "oFG"
        Me.oFG.Rows = 50
        Me.oFG.SelectionMode = 0
        Me.oFG.ShowComboButton = False
        Me.oFG.Size = New System.Drawing.Size(731, 290)
        Me.oFG.TabBehavior = 0
        Me.oFG.TabIndex = 0
        Me.oFG.Tag = "DataMember=;"
        Me.oFG.Width = 10965
        '
        'Picture1
        '
        Me.Picture1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.Flat
        Me.Picture1.BackColor = System.Drawing.SystemColors.Window
        Me.Picture1.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.FixedSingle
        Me.Picture1.Controls.Add(Me.lblNengetu)
        Me.Picture1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Picture1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Picture1.Location = New System.Drawing.Point(348, 132)
        Me.Picture1.Name = "Picture1"
        Me.Picture1.Size = New System.Drawing.Size(105, 19)
        Me.Picture1.TabIndex = 19
        '
        'lblNengetu
        '
        Me.lblNengetu.BackColor = System.Drawing.SystemColors.Control
        Me.lblNengetu.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblNengetu.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblNengetu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNengetu.Location = New System.Drawing.Point(27, 3)
        Me.lblNengetu.Name = "lblNengetu"
        Me.lblNengetu.Size = New System.Drawing.Size(71, 12)
        Me.lblNengetu.TabIndex = 20
        '
        'txtHidden2
        '
        Me.txtHidden2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHidden2.Location = New System.Drawing.Point(837, 69)
        Me.txtHidden2.Name = "txtHidden2"
        Me.txtHidden2.Size = New System.Drawing.Size(34, 20)
        Me.txtHidden2.TabIndex = 18
        Me.txtHidden2.Text = "Text2"
        Me.txtHidden2.Visible = False
        '
        'txtHidden1
        '
        Me.txtHidden1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHidden1.Location = New System.Drawing.Point(837, 30)
        Me.txtHidden1.Name = "txtHidden1"
        Me.txtHidden1.Size = New System.Drawing.Size(34, 20)
        Me.txtHidden1.TabIndex = 17
        Me.txtHidden1.Text = "Text1"
        '
        'cmdAplMenu_003
        '
        Me.cmdAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.cmdAplMenu_003.Name = "cmdAplMenu_003"
        Me.cmdAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_003.TabIndex = 9
        Me.cmdAplMenu_003.TabStop = False
        Me.cmdAplMenu_003.Text = "担当者別売上実績"
        Me.cmdAplMenu_003.UseVisualStyleBackColor = False
        '
        'cmdAplMenu_002
        '
        Me.cmdAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.cmdAplMenu_002.Name = "cmdAplMenu_002"
        Me.cmdAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_002.TabIndex = 8
        Me.cmdAplMenu_002.TabStop = False
        Me.cmdAplMenu_002.Text = "売上入金日計"
        Me.cmdAplMenu_002.UseVisualStyleBackColor = False
        '
        'cmdBackMenu
        '
        Me.cmdBackMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBackMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBackMenu.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdBackMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBackMenu.Location = New System.Drawing.Point(693, 528)
        Me.cmdBackMenu.Name = "cmdBackMenu"
        Me.cmdBackMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdBackMenu.TabIndex = 2
        Me.cmdBackMenu.TabStop = False
        Me.cmdBackMenu.Text = "メニューへ戻る"
        Me.cmdBackMenu.UseVisualStyleBackColor = False
        '
        'cmdInsert
        '
        Me.cmdInsert.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdInsert.BackColor = System.Drawing.SystemColors.Control
        Me.cmdInsert.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdInsert.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdInsert.Location = New System.Drawing.Point(363, 528)
        Me.cmdInsert.Name = "cmdInsert"
        Me.cmdInsert.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdInsert.Size = New System.Drawing.Size(76, 38)
        Me.cmdInsert.TabIndex = 1
        Me.cmdInsert.TabStop = False
        Me.cmdInsert.Text = "登録"
        Me.cmdInsert.UseVisualStyleBackColor = False
        '
        'cmdHardCopy
        '
        Me.cmdHardCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCopy.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.cmdHardCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCopy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCopy.Name = "cmdHardCopy"
        Me.cmdHardCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.Size = New System.Drawing.Size(22, 18)
        Me.cmdHardCopy.TabIndex = 13
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "ハードコピー"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdAplMenu_006
        '
        Me.cmdAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_006.Location = New System.Drawing.Point(556, 0)
        Me.cmdAplMenu_006.Name = "cmdAplMenu_006"
        Me.cmdAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_006.TabIndex = 12
        Me.cmdAplMenu_006.TabStop = False
        Me.cmdAplMenu_006.Text = "月次締上"
        Me.cmdAplMenu_006.UseVisualStyleBackColor = False
        '
        'cmdAplMenu_005
        '
        Me.cmdAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.cmdAplMenu_005.Name = "cmdAplMenu_005"
        Me.cmdAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_005.TabIndex = 11
        Me.cmdAplMenu_005.TabStop = False
        Me.cmdAplMenu_005.Text = "月次営業成績"
        Me.cmdAplMenu_005.UseVisualStyleBackColor = False
        '
        'cmdAplMenu_004
        '
        Me.cmdAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.cmdAplMenu_004.Name = "cmdAplMenu_004"
        Me.cmdAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_004.TabIndex = 10
        Me.cmdAplMenu_004.TabStop = False
        Me.cmdAplMenu_004.Text = "粗理管理"
        Me.cmdAplMenu_004.UseVisualStyleBackColor = False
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
        'cmdAplMenu_001
        '
        Me.cmdAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_001.Location = New System.Drawing.Point(288, 16)
        Me.cmdAplMenu_001.Name = "cmdAplMenu_001"
        Me.cmdAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.Size = New System.Drawing.Size(17, 17)
        Me.cmdAplMenu_001.TabIndex = 14
        Me.cmdAplMenu_001.Text = "SSCommand2"
        Me.cmdAplMenu_001.UseVisualStyleBackColor = False
        '
        'cmdAplMenu_000
        '
        Me.cmdAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_000.Location = New System.Drawing.Point(200, 16)
        Me.cmdAplMenu_000.Name = "cmdAplMenu_000"
        Me.cmdAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.Size = New System.Drawing.Size(17, 17)
        Me.cmdAplMenu_000.TabIndex = 15
        Me.cmdAplMenu_000.Text = "SSCommand3"
        Me.cmdAplMenu_000.UseVisualStyleBackColor = False
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11640.0!
        Me.Line1.X2 = 180.0!
        Me.Line1.Y1 = 2610.0!
        Me.Line1.Y2 = 2610.0!
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11640.0!
        Me.Line2.X2 = 180.0!
        Me.Line2.Y1 = 2640.0!
        Me.Line2.Y2 = 2640.0!
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 20
        Me.imgPoint.TabStop = False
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
        Me.Label1_030.TabIndex = 7
        Me.Label1_030.Text = "ID：KK03"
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
        Me.lblMes_000.TabIndex = 6
        Me.lblMes_000.Text = "販管費及び原価を入力してください。"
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
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "【販管費／原価管理】"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.Color.Black
        Me.Label1_008.Location = New System.Drawing.Point(460, 136)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(45, 12)
        Me.Label1_008.TabIndex = 4
        Me.Label1_008.Text = "月度"
        '
        'Label1_016
        '
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(32, 192)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(282, 12)
        Me.Label1_016.TabIndex = 3
        Me.Label1_016.Text = "販管費及び原価（累計）"
        '
        'cmdAplMenu_007
        '
        Me.cmdAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_007.Location = New System.Drawing.Point(637, 0)
        Me.cmdAplMenu_007.Name = "cmdAplMenu_007"
        Me.cmdAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_007.TabIndex = 21
        Me.cmdAplMenu_007.TabStop = False
        Me.cmdAplMenu_007.Text = "ダミー"
        Me.cmdAplMenu_007.UseVisualStyleBackColor = False
        Me.cmdAplMenu_007.Visible = False
        '
        'frmKK03
        '
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.cmdAplMenu_007)
        Me.Controls.Add(Me.oFG)
        Me.Controls.Add(Me.Picture1)
        Me.Controls.Add(Me.txtHidden2)
        Me.Controls.Add(Me.txtHidden1)
        Me.Controls.Add(Me.cmdAplMenu_003)
        Me.Controls.Add(Me.cmdAplMenu_002)
        Me.Controls.Add(Me.cmdBackMenu)
        Me.Controls.Add(Me.cmdInsert)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdAplMenu_006)
        Me.Controls.Add(Me.cmdAplMenu_005)
        Me.Controls.Add(Me.cmdAplMenu_004)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.cmdAplMenu_001)
        Me.Controls.Add(Me.cmdAplMenu_000)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_016)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKK03"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "実績管理 - 販管費／原価管理"
        CType(Me.oFG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Picture1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Picture1.ResumeLayout(False)
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents cmdAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand

#End Region


End Class
