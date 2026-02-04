Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM31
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
        Me.chkConvert = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)(chkConvert_005, chkConvert_003, chkConvert_001, chkConvert_004, chkConvert_002, chkConvert_000)
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_000)
        Me.Label2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label2_005, Label2_003, Label2_001, Label2_004, Label2_002, Label2_000)
        Me.Label = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label_000)
        Me.lblCount = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblCount_003, lblCount_000)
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

    Public chkConvert As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6CheckBox)
    Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblCount As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents TestSScmdAllChk As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents chkConvert_005 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkConvert_003 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkConvert_001 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkConvert_004 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkConvert_002 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents chkConvert_000 As CodeArchitects.VB6Library.VB6CheckBox
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdUpdate As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdBacktoMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents grdAddress As OvrFlxGrd
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblCount_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lblScreenId As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTitle As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM31))
        Me.TestSScmdAllChk = New CodeArchitects.VB6Library.VB6SSCommand
        Me.chkConvert_005 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkConvert_003 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkConvert_001 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkConvert_004 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkConvert_002 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.chkConvert_000 = New CodeArchitects.VB6Library.VB6CheckBox
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdUpdate = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdBacktoMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.grdAddress = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label2_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_003 = New CodeArchitects.VB6Library.VB6Label
        Me.lblCount_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.lblScreenId = New CodeArchitects.VB6Library.VB6Label
        Me.lblTitle = New CodeArchitects.VB6Library.VB6Label
        Me.GcAddress1 = New GrapeCity.Win.Editors.GcAddress
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.grdAddress, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TestSScmdAllChk
        '
        Me.TestSScmdAllChk.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.TestSScmdAllChk.BackColor = System.Drawing.SystemColors.Control
        Me.TestSScmdAllChk.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TestSScmdAllChk.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TestSScmdAllChk.Location = New System.Drawing.Point(32, 536)
        Me.TestSScmdAllChk.Name = "TestSScmdAllChk"
        Me.TestSScmdAllChk.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.TestSScmdAllChk.Size = New System.Drawing.Size(57, 25)
        Me.TestSScmdAllChk.TabIndex = 32
        Me.TestSScmdAllChk.Text = "全選択"
        Me.TestSScmdAllChk.UseVisualStyleBackColor = False
        Me.TestSScmdAllChk.Visible = False
        '
        'chkConvert_005
        '
        Me.chkConvert_005.BackColor = System.Drawing.Color.White
        Me.chkConvert_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_005.Location = New System.Drawing.Point(356, 144)
        Me.chkConvert_005.Name = "chkConvert_005"
        Me.chkConvert_005.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_005.TabIndex = 5
        Me.chkConvert_005.UseVisualStyleBackColor = False
        '
        'chkConvert_003
        '
        Me.chkConvert_003.BackColor = System.Drawing.Color.White
        Me.chkConvert_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_003.Location = New System.Drawing.Point(356, 124)
        Me.chkConvert_003.Name = "chkConvert_003"
        Me.chkConvert_003.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_003.TabIndex = 3
        Me.chkConvert_003.UseVisualStyleBackColor = False
        '
        'chkConvert_001
        '
        Me.chkConvert_001.BackColor = System.Drawing.Color.White
        Me.chkConvert_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_001.Location = New System.Drawing.Point(356, 104)
        Me.chkConvert_001.Name = "chkConvert_001"
        Me.chkConvert_001.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_001.TabIndex = 1
        Me.chkConvert_001.UseVisualStyleBackColor = False
        '
        'chkConvert_004
        '
        Me.chkConvert_004.BackColor = System.Drawing.Color.White
        Me.chkConvert_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_004.Location = New System.Drawing.Point(16, 144)
        Me.chkConvert_004.Name = "chkConvert_004"
        Me.chkConvert_004.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_004.TabIndex = 4
        Me.chkConvert_004.UseVisualStyleBackColor = False
        '
        'chkConvert_002
        '
        Me.chkConvert_002.BackColor = System.Drawing.Color.White
        Me.chkConvert_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_002.Location = New System.Drawing.Point(16, 124)
        Me.chkConvert_002.Name = "chkConvert_002"
        Me.chkConvert_002.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_002.TabIndex = 2
        Me.chkConvert_002.UseVisualStyleBackColor = False
        '
        'chkConvert_000
        '
        Me.chkConvert_000.BackColor = System.Drawing.Color.White
        Me.chkConvert_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConvert_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.chkConvert_000.Location = New System.Drawing.Point(16, 104)
        Me.chkConvert_000.Name = "chkConvert_000"
        Me.chkConvert_000.Size = New System.Drawing.Size(25, 17)
        Me.chkConvert_000.TabIndex = 0
        Me.chkConvert_000.UseVisualStyleBackColor = False
        '
        'imgHondalogo
        '
        Me.imgHondalogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_000)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_001)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_002)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_003)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_004)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_005)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_006)
        Me.imgHondalogo.Controls.Add(Me.btn_AplMenu_007)
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 51)
        Me.imgHondalogo.TabIndex = 6
        Me.imgHondalogo.TabStop = False
        '
        'btn_AplMenu_000
        '
        Me.btn_AplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.btn_AplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_AplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btn_AplMenu_000.Location = New System.Drawing.Point(196, 0)
        Me.btn_AplMenu_000.Name = "btn_AplMenu_000"
        Me.btn_AplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_000.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_000.TabIndex = 7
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
        Me.btn_AplMenu_001.Location = New System.Drawing.Point(715, 0)
        Me.btn_AplMenu_001.Name = "btn_AplMenu_001"
        Me.btn_AplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_001.Size = New System.Drawing.Size(33, 49)
        Me.btn_AplMenu_001.TabIndex = 14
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
        Me.btn_AplMenu_002.Location = New System.Drawing.Point(229, 0)
        Me.btn_AplMenu_002.MaskColor = System.Drawing.Color.FromArgb(CType(CType(1, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_AplMenu_002.Name = "btn_AplMenu_002"
        Me.btn_AplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_002.TabIndex = 8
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
        Me.btn_AplMenu_003.Location = New System.Drawing.Point(310, 0)
        Me.btn_AplMenu_003.Name = "btn_AplMenu_003"
        Me.btn_AplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_003.TabIndex = 9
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
        Me.btn_AplMenu_004.Location = New System.Drawing.Point(391, 0)
        Me.btn_AplMenu_004.Name = "btn_AplMenu_004"
        Me.btn_AplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_004.TabIndex = 10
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
        Me.btn_AplMenu_005.Location = New System.Drawing.Point(472, 0)
        Me.btn_AplMenu_005.Name = "btn_AplMenu_005"
        Me.btn_AplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_005.TabIndex = 11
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
        Me.btn_AplMenu_006.Location = New System.Drawing.Point(553, 0)
        Me.btn_AplMenu_006.Name = "btn_AplMenu_006"
        Me.btn_AplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_006.TabIndex = 12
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
        Me.btn_AplMenu_007.Location = New System.Drawing.Point(634, 0)
        Me.btn_AplMenu_007.Name = "btn_AplMenu_007"
        Me.btn_AplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btn_AplMenu_007.Size = New System.Drawing.Size(81, 49)
        Me.btn_AplMenu_007.TabIndex = 13
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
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
        Me.cmdHrdCpy.TabIndex = 15
        Me.cmdHrdCpy.TabStop = False
        Me.cmdHrdCpy.UseVisualStyleBackColor = False
        '
        'cmdUpdate
        '
        Me.cmdUpdate.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUpdate.BackColor = System.Drawing.SystemColors.Control
        Me.cmdUpdate.Enabled = False
        Me.cmdUpdate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdUpdate.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdUpdate.Location = New System.Drawing.Point(352, 528)
        Me.cmdUpdate.Name = "cmdUpdate"
        Me.cmdUpdate.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdUpdate.Size = New System.Drawing.Size(76, 38)
        Me.cmdUpdate.TabIndex = 30
        Me.cmdUpdate.TabStop = False
        Me.cmdUpdate.Text = "SSCommand1"
        Me.cmdUpdate.UseVisualStyleBackColor = False
        '
        'cmdBacktoMenu
        '
        Me.cmdBacktoMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdBacktoMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBacktoMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdBacktoMenu.Location = New System.Drawing.Point(695, 528)
        Me.cmdBacktoMenu.Name = "cmdBacktoMenu"
        Me.cmdBacktoMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdBacktoMenu.Size = New System.Drawing.Size(76, 38)
        Me.cmdBacktoMenu.TabIndex = 31
        Me.cmdBacktoMenu.TabStop = False
        Me.cmdBacktoMenu.Text = "SSCommand1"
        Me.cmdBacktoMenu.UseVisualStyleBackColor = False
        '
        'cmdSearch
        '
        Me.cmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSearch.Location = New System.Drawing.Point(695, 120)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSearch.TabIndex = 21
        Me.cmdSearch.TabStop = False
        Me.cmdSearch.Text = "SSCommand1"
        Me.cmdSearch.UseVisualStyleBackColor = False
        '
        'grdAddress
        '
        Me.grdAddress.AllowBigSelection = False
        Me.grdAddress.AllowSelection = False
        Me.grdAddress.AllowUserResizing = 1
        Me.grdAddress.Appearance = 1
        Me.grdAddress.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdAddress.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdAddress.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdAddress.CellAlignment = 9
        Me.grdAddress.CellChecked = 0
        Me.grdAddress.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdAddress.Cols = 10
        Me.grdAddress.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdAddress.ComboIndex = -1
        Me.grdAddress.DataMode = 0
        Me.grdAddress.Editable = 1
        Me.grdAddress.EditMaxLength = CType(0, Long)
        Me.grdAddress.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdAddress.EditSelStart = CType(0, Long)
        Me.grdAddress.EditText = Nothing
        Me.grdAddress.ExplorerBar = 1
        Me.grdAddress.FillStyle = 0
        Me.grdAddress.FixedCols = 1
        Me.grdAddress.FixedRows = 1
        Me.grdAddress.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdAddress.GridColor = System.Drawing.SystemColors.Control
        Me.grdAddress.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdAddress.GridLines = 1
        Me.grdAddress.GridLinesFixed = 1
        Me.grdAddress.Height = 4665
        Me.grdAddress.Left = 300
        Me.grdAddress.Location = New System.Drawing.Point(20, 209)
        Me.grdAddress.MergeCells = 0
        Me.grdAddress.Name = "grdAddress"
        Me.grdAddress.Rows = 50
        Me.grdAddress.SelectionMode = 0
        Me.grdAddress.ShowComboButton = False
        Me.grdAddress.Size = New System.Drawing.Size(753, 311)
        Me.grdAddress.StyleInfo = resources.GetString("grdAddress.StyleInfo")
        Me.grdAddress.TabBehavior = 0
        Me.grdAddress.TabIndex = 29
        Me.grdAddress.TabStop = False
        Me.grdAddress.Tag = "DataMember=;"
        Me.grdAddress.Width = 11295
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.Color.White
        Me.Label1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(216, 187)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(377, 17)
        Me.Label1_000.TabIndex = 33
        Me.Label1_000.Text = "（新住所の候補が複数存在する場合は、その行が赤色で表示されます）"
        '
        'Label2_005
        '
        Me.Label2_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_005.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_005.Location = New System.Drawing.Point(388, 148)
        Me.Label2_005.Name = "Label2_005"
        Me.Label2_005.Size = New System.Drawing.Size(285, 13)
        Me.Label2_005.TabIndex = 25
        Me.Label2_005.Text = "住所の後ろの文字を無視する"
        '
        'Label2_003
        '
        Me.Label2_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_003.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_003.Location = New System.Drawing.Point(388, 128)
        Me.Label2_003.Name = "Label2_003"
        Me.Label2_003.Size = New System.Drawing.Size(285, 13)
        Me.Label2_003.TabIndex = 23
        Me.Label2_003.Tag = " "
        Me.Label2_003.Text = """ヶ""""ケ""""ガ""""が""と""ノ""""の""を区別しない"
        '
        'Label2_001
        '
        Me.Label2_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_001.Location = New System.Drawing.Point(388, 108)
        Me.Label2_001.Name = "Label2_001"
        Me.Label2_001.Size = New System.Drawing.Size(285, 13)
        Me.Label2_001.TabIndex = 20
        Me.Label2_001.Text = "全角半角を区別しない"
        '
        'Label2_004
        '
        Me.Label2_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_004.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_004.Location = New System.Drawing.Point(48, 148)
        Me.Label2_004.Name = "Label2_004"
        Me.Label2_004.Size = New System.Drawing.Size(285, 13)
        Me.Label2_004.TabIndex = 24
        Me.Label2_004.Text = "都道府県が抜けているデータを区別しない"
        '
        'Label2_002
        '
        Me.Label2_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_002.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_002.Location = New System.Drawing.Point(48, 128)
        Me.Label2_002.Name = "Label2_002"
        Me.Label2_002.Size = New System.Drawing.Size(285, 13)
        Me.Label2_002.TabIndex = 22
        Me.Label2_002.Text = "123456789と一二三四五六七八九を区別しない"
        '
        'Label2_000
        '
        Me.Label2_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label2_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2_000.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2_000.Location = New System.Drawing.Point(48, 108)
        Me.Label2_000.Name = "Label2_000"
        Me.Label2_000.Size = New System.Drawing.Size(285, 13)
        Me.Label2_000.TabIndex = 19
        Me.Label2_000.Text = "スペースを無視する"
        '
        'Label_000
        '
        Me.Label_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label_000.Location = New System.Drawing.Point(16, 187)
        Me.Label_000.Name = "Label_000"
        Me.Label_000.Size = New System.Drawing.Size(192, 17)
        Me.Label_000.TabIndex = 26
        Me.Label_000.Text = "新旧住所（県市区郡町村）情報"
        '
        'lblCount_003
        '
        Me.lblCount_003.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_003.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_003.Location = New System.Drawing.Point(644, 188)
        Me.lblCount_003.Name = "lblCount_003"
        Me.lblCount_003.Size = New System.Drawing.Size(49, 13)
        Me.lblCount_003.TabIndex = 27
        Me.lblCount_003.Text = "総件数："
        '
        'lblCount_000
        '
        Me.lblCount_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblCount_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblCount_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCount_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblCount_000.Location = New System.Drawing.Point(656, 188)
        Me.lblCount_000.Name = "lblCount_000"
        Me.lblCount_000.Size = New System.Drawing.Size(117, 13)
        Me.lblCount_000.TabIndex = 28
        Me.lblCount_000.Text = "0 件"
        Me.lblCount_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblMes
        '
        Me.lblMes.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes.ForeColor = System.Drawing.Color.Navy
        Me.lblMes.Location = New System.Drawing.Point(28, 80)
        Me.lblMes.Name = "lblMes"
        Me.lblMes.Size = New System.Drawing.Size(381, 21)
        Me.lblMes.TabIndex = 18
        Me.lblMes.Text = "検索ボタンを押下して、変更したい住所をチェックしてください。"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 34
        Me.imgPoint.TabStop = False
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11715.0!
        Me.Line2.X2 = 435.0!
        Me.Line2.Y1 = 2580.0!
        Me.Line2.Y2 = 2580.0!
        '
        'lblScreenId
        '
        Me.lblScreenId.AutoSize = True
        Me.lblScreenId.BackColor = System.Drawing.SystemColors.Control
        Me.lblScreenId.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblScreenId.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblScreenId.ForeColor = System.Drawing.Color.Black
        Me.lblScreenId.Location = New System.Drawing.Point(712, 56)
        Me.lblScreenId.Name = "lblScreenId"
        Me.lblScreenId.Size = New System.Drawing.Size(52, 13)
        Me.lblScreenId.TabIndex = 17
        Me.lblScreenId.Text = "ID：TM31"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.BackColor = System.Drawing.SystemColors.Control
        Me.lblTitle.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.Black
        Me.lblTitle.Location = New System.Drawing.Point(4, 56)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(94, 16)
        Me.lblTitle.TabIndex = 16
        Me.lblTitle.Text = "【住所変更】"
        '
        'frmTM31
        '
        Me.AcceptButton = Me.cmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.TestSScmdAllChk)
        Me.Controls.Add(Me.chkConvert_005)
        Me.Controls.Add(Me.chkConvert_003)
        Me.Controls.Add(Me.chkConvert_001)
        Me.Controls.Add(Me.chkConvert_004)
        Me.Controls.Add(Me.chkConvert_002)
        Me.Controls.Add(Me.chkConvert_000)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.cmdHrdCpy)
        Me.Controls.Add(Me.cmdUpdate)
        Me.Controls.Add(Me.cmdBacktoMenu)
        Me.Controls.Add(Me.cmdSearch)
        Me.Controls.Add(Me.grdAddress)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.Label2_005)
        Me.Controls.Add(Me.Label2_003)
        Me.Controls.Add(Me.Label2_001)
        Me.Controls.Add(Me.Label2_004)
        Me.Controls.Add(Me.Label2_002)
        Me.Controls.Add(Me.Label2_000)
        Me.Controls.Add(Me.Label_000)
        Me.Controls.Add(Me.lblCount_003)
        Me.Controls.Add(Me.lblCount_000)
        Me.Controls.Add(Me.lblMes)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblScreenId)
        Me.Controls.Add(Me.lblTitle)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM31"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定 - 住所変更"
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.grdAddress, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
        Me.TopMost = True

    End Sub
    Friend WithEvents GcAddress1 As GrapeCity.Win.Editors.GcAddress

#End Region


End Class
