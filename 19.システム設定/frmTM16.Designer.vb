Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmTM16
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
        Me.Leap_Ctl = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(Leap_Ctl_000, Leap_Ctl_001, Leap_Ctl_002)
        Me.lblType3 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblType3_002)
        Me.Non_Day = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(Non_Day_000, Non_Day_001)
        Me.lblType1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblType1_001, lblType1_000)
        Me.LastDay = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)(LastDay_000, LastDay_001)
        Me.btn_AplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007)
        Me.lblGrid1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblGrid1_001, lblGrid1_000)
        Me.Line1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line1_002)
        Me.lblGrid2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblGrid2_000)
        Me.lblAplID = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblAplID_006)
        Me.lblMessage = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMessage_000)
        Me.Line2 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)(Line2_005)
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

    Public Leap_Ctl As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public lblType3 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Non_Day As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public lblType1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public LastDay As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6OptionButton)
    Public btn_AplMenu As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public lblGrid1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    Public lblGrid2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblAplID As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMessage As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Line2 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Line)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents Frame3 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents Leap_Ctl_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Leap_Ctl_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Leap_Ctl_002 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents lblType3_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Frame2 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents Non_Day_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents Non_Day_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents lblType1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Frame1 As CodeArchitects.VB6Library.VB6FrameNoBorder
    Public WithEvents LastDay_000 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents LastDay_001 As CodeArchitects.VB6Library.VB6OptionButton
    Public WithEvents lblType1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents grdCalType As OvrFlxGrd
    Public WithEvents grdCalAmt As OvrFlxGrd
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btn_AplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btn_AplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRegist As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAddCalType As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAddCalAmt As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnDelCalAmt As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBacktoMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblGrid1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1_002 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents lblGrid2_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblGrid1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblAplID_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblAplTitle As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPochi As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMessage_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2_005 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTM16))
        Me.Frame3 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.Leap_Ctl_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Leap_Ctl_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Leap_Ctl_002 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.lblType3_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Frame2 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.Non_Day_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.Non_Day_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.lblType1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Frame1 = New CodeArchitects.VB6Library.VB6FrameNoBorder
        Me.LastDay_000 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.LastDay_001 = New CodeArchitects.VB6Library.VB6OptionButton
        Me.lblType1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.grdCalType = New OvrFlxGrd
        Me.grdCalAmt = New OvrFlxGrd
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btn_AplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btn_AplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRegist = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAddCalType = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAddCalAmt = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnDelCalAmt = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBacktoMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.lblGrid1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1_002 = New CodeArchitects.VB6Library.VB6Line
        Me.lblGrid2_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblGrid1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplID_006 = New CodeArchitects.VB6Library.VB6Label
        Me.lblAplTitle = New CodeArchitects.VB6Library.VB6Label
        Me.imgPochi = New CodeArchitects.VB6Library.VB6Image
        Me.lblMessage_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2_005 = New CodeArchitects.VB6Library.VB6Line
        Me.Frame3.SuspendLayout()
        Me.Frame2.SuspendLayout()
        Me.Frame1.SuspendLayout()
        CType(Me.grdCalType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdCalAmt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHondalogo.SuspendLayout()
        CType(Me.Line1_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Frame3
        '
        Me.Frame3.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame3.BackColor = System.Drawing.Color.White
        Me.Frame3.Controls.Add(Me.Leap_Ctl_000)
        Me.Frame3.Controls.Add(Me.Leap_Ctl_001)
        Me.Frame3.Controls.Add(Me.Leap_Ctl_002)
        Me.Frame3.Controls.Add(Me.lblType3_002)
        Me.Frame3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame3.Location = New System.Drawing.Point(184, 323)
        Me.Frame3.Name = "Frame3"
        Me.Frame3.Size = New System.Drawing.Size(497, 17)
        Me.Frame3.TabIndex = 29
        Me.Frame3.Text = "Frame3"
        '
        'Leap_Ctl_000
        '
        Me.Leap_Ctl_000.BackColor = System.Drawing.Color.White
        Me.Leap_Ctl_000.Checked = True
        Me.Leap_Ctl_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Leap_Ctl_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Leap_Ctl_000.Location = New System.Drawing.Point(144, 0)
        Me.Leap_Ctl_000.Name = "Leap_Ctl_000"
        Me.Leap_Ctl_000.Size = New System.Drawing.Size(97, 17)
        Me.Leap_Ctl_000.TabIndex = 5
        Me.Leap_Ctl_000.TabStop = True
        Me.Leap_Ctl_000.Text = "制御しない"
        Me.Leap_Ctl_000.UseVisualStyleBackColor = False
        '
        'Leap_Ctl_001
        '
        Me.Leap_Ctl_001.BackColor = System.Drawing.Color.White
        Me.Leap_Ctl_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Leap_Ctl_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Leap_Ctl_001.Location = New System.Drawing.Point(256, 0)
        Me.Leap_Ctl_001.Name = "Leap_Ctl_001"
        Me.Leap_Ctl_001.Size = New System.Drawing.Size(89, 17)
        Me.Leap_Ctl_001.TabIndex = 6
        Me.Leap_Ctl_001.TabStop = True
        Me.Leap_Ctl_001.Text = "翌月１日まで"
        Me.Leap_Ctl_001.UseVisualStyleBackColor = False
        '
        'Leap_Ctl_002
        '
        Me.Leap_Ctl_002.BackColor = System.Drawing.Color.White
        Me.Leap_Ctl_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Leap_Ctl_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Leap_Ctl_002.Location = New System.Drawing.Point(360, 0)
        Me.Leap_Ctl_002.Name = "Leap_Ctl_002"
        Me.Leap_Ctl_002.Size = New System.Drawing.Size(97, 17)
        Me.Leap_Ctl_002.TabIndex = 7
        Me.Leap_Ctl_002.TabStop = True
        Me.Leap_Ctl_002.Text = "同月末日まで"
        Me.Leap_Ctl_002.UseVisualStyleBackColor = False
        '
        'lblType3_002
        '
        Me.lblType3_002.AutoSize = True
        Me.lblType3_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblType3_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblType3_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblType3_002.ForeColor = System.Drawing.Color.Black
        Me.lblType3_002.Location = New System.Drawing.Point(0, 2)
        Me.lblType3_002.Name = "lblType3_002"
        Me.lblType3_002.Size = New System.Drawing.Size(135, 13)
        Me.lblType3_002.TabIndex = 30
        Me.lblType3_002.Text = "２月２９日登録の場合"
        '
        'Frame2
        '
        Me.Frame2.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame2.BackColor = System.Drawing.Color.White
        Me.Frame2.Controls.Add(Me.Non_Day_000)
        Me.Frame2.Controls.Add(Me.Non_Day_001)
        Me.Frame2.Controls.Add(Me.lblType1_001)
        Me.Frame2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame2.Location = New System.Drawing.Point(184, 304)
        Me.Frame2.Name = "Frame2"
        Me.Frame2.Size = New System.Drawing.Size(473, 17)
        Me.Frame2.TabIndex = 27
        Me.Frame2.Text = "Frame2"
        '
        'Non_Day_000
        '
        Me.Non_Day_000.BackColor = System.Drawing.Color.White
        Me.Non_Day_000.Enabled = False
        Me.Non_Day_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Non_Day_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Non_Day_000.Location = New System.Drawing.Point(144, 0)
        Me.Non_Day_000.Name = "Non_Day_000"
        Me.Non_Day_000.Size = New System.Drawing.Size(137, 17)
        Me.Non_Day_000.TabIndex = 3
        Me.Non_Day_000.TabStop = True
        Me.Non_Day_000.Text = "同月末日まで"
        Me.Non_Day_000.UseVisualStyleBackColor = False
        '
        'Non_Day_001
        '
        Me.Non_Day_001.BackColor = System.Drawing.Color.White
        Me.Non_Day_001.Checked = True
        Me.Non_Day_001.Enabled = False
        Me.Non_Day_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Non_Day_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Non_Day_001.Location = New System.Drawing.Point(304, 0)
        Me.Non_Day_001.Name = "Non_Day_001"
        Me.Non_Day_001.Size = New System.Drawing.Size(137, 17)
        Me.Non_Day_001.TabIndex = 4
        Me.Non_Day_001.TabStop = True
        Me.Non_Day_001.Text = "翌月１日まで"
        Me.Non_Day_001.UseVisualStyleBackColor = False
        '
        'lblType1_001
        '
        Me.lblType1_001.AutoSize = True
        Me.lblType1_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblType1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblType1_001.Enabled = False
        Me.lblType1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblType1_001.ForeColor = System.Drawing.Color.Black
        Me.lblType1_001.Location = New System.Drawing.Point(0, 2)
        Me.lblType1_001.Name = "lblType1_001"
        Me.lblType1_001.Size = New System.Drawing.Size(118, 13)
        Me.lblType1_001.TabIndex = 28
        Me.lblType1_001.Text = "同一日が無い場合"
        '
        'Frame1
        '
        Me.Frame1.Appearance = CodeArchitects.VB6Library.VB6AppearanceConstants.ThreeD
        Me.Frame1.BackColor = System.Drawing.Color.White
        Me.Frame1.Controls.Add(Me.LastDay_000)
        Me.Frame1.Controls.Add(Me.LastDay_001)
        Me.Frame1.Controls.Add(Me.lblType1_000)
        Me.Frame1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Frame1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Frame1.Location = New System.Drawing.Point(184, 280)
        Me.Frame1.Name = "Frame1"
        Me.Frame1.Size = New System.Drawing.Size(465, 25)
        Me.Frame1.TabIndex = 25
        Me.Frame1.Text = "Frame1"
        '
        'LastDay_000
        '
        Me.LastDay_000.BackColor = System.Drawing.Color.White
        Me.LastDay_000.Checked = True
        Me.LastDay_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LastDay_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LastDay_000.Location = New System.Drawing.Point(144, 0)
        Me.LastDay_000.Name = "LastDay_000"
        Me.LastDay_000.Size = New System.Drawing.Size(153, 25)
        Me.LastDay_000.TabIndex = 1
        Me.LastDay_000.TabStop = True
        Me.LastDay_000.Text = "月末までを契約日"
        Me.LastDay_000.UseVisualStyleBackColor = False
        '
        'LastDay_001
        '
        Me.LastDay_001.BackColor = System.Drawing.Color.White
        Me.LastDay_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LastDay_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LastDay_001.Location = New System.Drawing.Point(304, 0)
        Me.LastDay_001.Name = "LastDay_001"
        Me.LastDay_001.Size = New System.Drawing.Size(145, 25)
        Me.LastDay_001.TabIndex = 2
        Me.LastDay_001.TabStop = True
        Me.LastDay_001.Text = "それ以外"
        Me.LastDay_001.UseVisualStyleBackColor = False
        '
        'lblType1_000
        '
        Me.lblType1_000.AutoSize = True
        Me.lblType1_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblType1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblType1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblType1_000.ForeColor = System.Drawing.Color.Black
        Me.lblType1_000.Location = New System.Drawing.Point(0, 6)
        Me.lblType1_000.Name = "lblType1_000"
        Me.lblType1_000.Size = New System.Drawing.Size(133, 13)
        Me.lblType1_000.TabIndex = 26
        Me.lblType1_000.Text = "開始日が月末の場合"
        '
        'grdCalType
        '
        Me.grdCalType.Location = New System.Drawing.Point(167, 132)
        'Me.grdCalType.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdCalType.Name = "grdCalType"
        'Me.grdCalType.OcxState = CType(resources.GetObject("grdCalType.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdCalType.Size = New System.Drawing.Size(487, 107)
        Me.grdCalType.TabIndex = 0
        Me.grdCalType.Tag = "DataMember=;"
        '
        'grdCalAmt
        '
        Me.grdCalAmt.Location = New System.Drawing.Point(167, 360)
        'Me.grdCalAmt.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.grdCalAmt.Name = "grdCalAmt"
        'Me.grdCalAmt.OcxState = CType(resources.GetObject("grdCalAmt.OcxState"), System.Windows.Forms.AxHost.State)
        Me.grdCalAmt.Size = New System.Drawing.Size(487, 107)
        Me.grdCalAmt.TabIndex = 8
        Me.grdCalAmt.Tag = "DataMember=;"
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
        Me.imgHondalogo.TabIndex = 9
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
        Me.btn_AplMenu_000.TabIndex = 10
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
        Me.btn_AplMenu_001.TabIndex = 17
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
        Me.btn_AplMenu_002.TabIndex = 11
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
        Me.btn_AplMenu_003.TabIndex = 12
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
        Me.btn_AplMenu_004.TabIndex = 13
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
        Me.btn_AplMenu_005.TabIndex = 14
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
        Me.btn_AplMenu_006.TabIndex = 15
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
        Me.btn_AplMenu_007.TabIndex = 16
        Me.btn_AplMenu_007.TabStop = False
        Me.btn_AplMenu_007.Text = "SSCommand1"
        Me.btn_AplMenu_007.UseVisualStyleBackColor = False
        '
        'btnRegist
        '
        Me.btnRegist.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRegist.BackColor = System.Drawing.SystemColors.Control
        Me.btnRegist.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegist.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRegist.Location = New System.Drawing.Point(360, 528)
        Me.btnRegist.Name = "btnRegist"
        Me.btnRegist.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRegist.Size = New System.Drawing.Size(76, 38)
        Me.btnRegist.TabIndex = 34
        Me.btnRegist.TabStop = False
        Me.btnRegist.Text = "SSCommand3"
        Me.btnRegist.UseVisualStyleBackColor = False
        '
        'btnAddCalType
        '
        Me.btnAddCalType.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddCalType.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddCalType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddCalType.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAddCalType.Location = New System.Drawing.Point(593, 245)
        Me.btnAddCalType.Name = "btnAddCalType"
        Me.btnAddCalType.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddCalType.Size = New System.Drawing.Size(60, 20)
        Me.btnAddCalType.TabIndex = 23
        Me.btnAddCalType.TabStop = False
        Me.btnAddCalType.Text = "SSCommand3"
        Me.btnAddCalType.UseVisualStyleBackColor = False
        '
        'btnHrdCpy
        '
        Me.btnHrdCpy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.BackColor = System.Drawing.SystemColors.Control
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.TabIndex = 18
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
        '
        'btnAddCalAmt
        '
        Me.btnAddCalAmt.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddCalAmt.BackColor = System.Drawing.SystemColors.Control
        Me.btnAddCalAmt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddCalAmt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnAddCalAmt.Location = New System.Drawing.Point(528, 472)
        Me.btnAddCalAmt.Name = "btnAddCalAmt"
        Me.btnAddCalAmt.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnAddCalAmt.Size = New System.Drawing.Size(60, 20)
        Me.btnAddCalAmt.TabIndex = 32
        Me.btnAddCalAmt.TabStop = False
        Me.btnAddCalAmt.Text = "SSCommand3"
        Me.btnAddCalAmt.UseVisualStyleBackColor = False
        '
        'btnDelCalAmt
        '
        Me.btnDelCalAmt.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelCalAmt.BackColor = System.Drawing.SystemColors.Control
        Me.btnDelCalAmt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelCalAmt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnDelCalAmt.Location = New System.Drawing.Point(592, 472)
        Me.btnDelCalAmt.Name = "btnDelCalAmt"
        Me.btnDelCalAmt.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnDelCalAmt.Size = New System.Drawing.Size(60, 20)
        Me.btnDelCalAmt.TabIndex = 33
        Me.btnDelCalAmt.TabStop = False
        Me.btnDelCalAmt.Text = "SSCommand3"
        Me.btnDelCalAmt.UseVisualStyleBackColor = False
        '
        'btnBacktoMenu
        '
        Me.btnBacktoMenu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBacktoMenu.BackColor = System.Drawing.SystemColors.Control
        Me.btnBacktoMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBacktoMenu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnBacktoMenu.Location = New System.Drawing.Point(696, 528)
        Me.btnBacktoMenu.Name = "btnBacktoMenu"
        Me.btnBacktoMenu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnBacktoMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBacktoMenu.TabIndex = 35
        Me.btnBacktoMenu.TabStop = False
        Me.btnBacktoMenu.Text = "SSCommand3"
        Me.btnBacktoMenu.UseVisualStyleBackColor = False
        '
        'lblGrid1_001
        '
        Me.lblGrid1_001.AutoSize = True
        Me.lblGrid1_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblGrid1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGrid1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGrid1_001.ForeColor = System.Drawing.Color.Black
        Me.lblGrid1_001.Location = New System.Drawing.Point(168, 264)
        Me.lblGrid1_001.Name = "lblGrid1_001"
        Me.lblGrid1_001.Size = New System.Drawing.Size(105, 13)
        Me.lblGrid1_001.TabIndex = 24
        Me.lblGrid1_001.Text = "保険期間の算定"
        '
        'Line1_002
        '
        Me.Line1_002.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Line1_002.Container = Me
        Me.Line1_002.Name = "Line1_002"
        Me.Line1_002.Name6 = "Line1_002"
        Me.Line1_002.ParentForm = Me
        Me.Line1_002.X1 = 2520.0!
        Me.Line1_002.X2 = 9840.0!
        Me.Line1_002.Y1 = 5490.0!
        Me.Line1_002.Y2 = 5490.0!
        '
        'lblGrid2_000
        '
        Me.lblGrid2_000.AutoSize = True
        Me.lblGrid2_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblGrid2_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGrid2_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGrid2_000.ForeColor = System.Drawing.Color.Black
        Me.lblGrid2_000.Location = New System.Drawing.Point(167, 378)
        Me.lblGrid2_000.Name = "lblGrid2_000"
        Me.lblGrid2_000.Size = New System.Drawing.Size(49, 13)
        Me.lblGrid2_000.TabIndex = 31
        Me.lblGrid2_000.Text = "保険料"
        '
        'lblGrid1_000
        '
        Me.lblGrid1_000.AutoSize = True
        Me.lblGrid1_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblGrid1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblGrid1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblGrid1_000.ForeColor = System.Drawing.Color.Black
        Me.lblGrid1_000.Location = New System.Drawing.Point(167, 116)
        Me.lblGrid1_000.Name = "lblGrid1_000"
        Me.lblGrid1_000.Size = New System.Drawing.Size(77, 13)
        Me.lblGrid1_000.TabIndex = 22
        Me.lblGrid1_000.Text = "保険区分名"
        '
        'lblAplID_006
        '
        Me.lblAplID_006.AutoSize = True
        Me.lblAplID_006.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplID_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplID_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAplID_006.ForeColor = System.Drawing.Color.Black
        Me.lblAplID_006.Location = New System.Drawing.Point(712, 56)
        Me.lblAplID_006.Name = "lblAplID_006"
        Me.lblAplID_006.Size = New System.Drawing.Size(52, 13)
        Me.lblAplID_006.TabIndex = 20
        Me.lblAplID_006.Text = "ID：TM16"
        '
        'lblAplTitle
        '
        Me.lblAplTitle.AutoSize = True
        Me.lblAplTitle.BackColor = System.Drawing.SystemColors.Control
        Me.lblAplTitle.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblAplTitle.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblAplTitle.ForeColor = System.Drawing.Color.Black
        Me.lblAplTitle.Location = New System.Drawing.Point(4, 56)
        Me.lblAplTitle.Name = "lblAplTitle"
        Me.lblAplTitle.Size = New System.Drawing.Size(162, 16)
        Me.lblAplTitle.TabIndex = 19
        Me.lblAplTitle.Text = "【自賠責保険料登録】"
        '
        'imgPochi
        '
        Me.imgPochi.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPochi.Location = New System.Drawing.Point(12, 80)
        Me.imgPochi.Name = "imgPochi"
        Me.imgPochi.Size = New System.Drawing.Size(12, 12)
        Me.imgPochi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPochi.TabIndex = 36
        Me.imgPochi.TabStop = False
        '
        'lblMessage_000
        '
        Me.lblMessage_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMessage_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMessage_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMessage_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMessage_000.Location = New System.Drawing.Point(28, 80)
        Me.lblMessage_000.Name = "lblMessage_000"
        Me.lblMessage_000.Size = New System.Drawing.Size(449, 21)
        Me.lblMessage_000.TabIndex = 21
        Me.lblMessage_000.Text = "自賠責保険料情報を設定してください。"
        '
        'Line2_005
        '
        Me.Line2_005.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2_005.BorderWidth = CType(2, Short)
        Me.Line2_005.Container = Me
        Me.Line2_005.Name = "Line2_005"
        Me.Line2_005.Name6 = "Line2_005"
        Me.Line2_005.ParentForm = Me
        Me.Line2_005.X1 = 9435.0!
        Me.Line2_005.X2 = 2835.0!
        Me.Line2_005.Y1 = 5490.0!
        Me.Line2_005.Y2 = 5490.0!
        '
        'frmTM16
        '
        Me.AcceptButton = Me.btnRegist
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.Frame3)
        Me.Controls.Add(Me.Frame2)
        Me.Controls.Add(Me.Frame1)
        Me.Controls.Add(Me.grdCalType)
        Me.Controls.Add(Me.grdCalAmt)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.btnRegist)
        Me.Controls.Add(Me.btnAddCalType)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnAddCalAmt)
        Me.Controls.Add(Me.btnDelCalAmt)
        Me.Controls.Add(Me.btnBacktoMenu)
        Me.Controls.Add(Me.lblGrid1_001)
        Me.Controls.Add(Me.lblGrid2_000)
        Me.Controls.Add(Me.lblGrid1_000)
        Me.Controls.Add(Me.lblAplID_006)
        Me.Controls.Add(Me.lblAplTitle)
        Me.Controls.Add(Me.imgPochi)
        Me.Controls.Add(Me.lblMessage_000)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmTM16"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "システム設定  - 自賠責保険料登録"
        Me.Frame3.ResumeLayout(False)
        Me.Frame3.PerformLayout()
        Me.Frame2.ResumeLayout(False)
        Me.Frame2.PerformLayout()
        Me.Frame1.ResumeLayout(False)
        Me.Frame1.PerformLayout()
        CType(Me.grdCalType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdCalAmt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHondalogo.ResumeLayout(False)
        CType(Me.Line1_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPochi, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2_005, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
