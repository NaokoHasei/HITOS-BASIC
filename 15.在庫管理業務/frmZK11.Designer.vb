Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmZK11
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
        'Me.txtStcRpr = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)(txtStcRpr_000, txtStcRpr_002, txtStcRpr_003, txtStcRpr_005, txtStcRpr_006, txtStcRpr_001, txtStcRpr_004)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_071, Label1_124, Label1_008, Label1_012, Label1_014, Label1_016, Label1_017, Label1_000, Label1_006)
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
    'Public txtStcRpr As CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.gctextbox)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents FgrdTotal As OvrFlxGrd
    ' MODIFIED tada
    Public WithEvents txtStcRpr_000 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents FgrdList As OvrFlxGrd
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnSelect As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    ' MODIFIED tada start
    Public WithEvents txtStcRpr_002 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtStcRpr_003 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtStcRpr_005 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    ' MODIFIED tada start
    Public WithEvents txtStcRpr_006 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtStcRpr_001 As GrapeCity.Win.Editors.GcTextBox
    Public WithEvents txtStcRpr_004 As GrapeCity.Win.Editors.GcTextBox
    ' MODIFIED tada end
    Public WithEvents Line27 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_071 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_124 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_012 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_017 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line28 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmZK11))
        Me.FgrdTotal = New OvrFlxGrd()
        ' MODIFIED tada
        Me.txtStcRpr_000 = New GrapeCity.Win.Editors.GcTextBox()
        Me.FgrdList = New OvrFlxGrd()
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.btnSelect = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand()
        ' MODIFIED tada start
        Me.txtStcRpr_002 = New GrapeCity.Win.Editors.GcTextBox()
        Me.txtStcRpr_003 = New GrapeCity.Win.Editors.GcTextBox()
        Me.txtStcRpr_005 = New GrapeCity.Win.Editors.GcTextBox()
        ' MODIFIED tada end
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox()
        ' MODIFIED tada start
        Me.txtStcRpr_006 = New GrapeCity.Win.Editors.GcTextBox()
        Me.txtStcRpr_001 = New GrapeCity.Win.Editors.GcTextBox()
        Me.txtStcRpr_004 = New GrapeCity.Win.Editors.GcTextBox()
        ' MODIFIED tada end
        Me.Line27 = New CodeArchitects.VB6Library.VB6Line()
        Me.Label1_071 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_124 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_012 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_017 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label()
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image()
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label()
        Me.Line28 = New CodeArchitects.VB6Library.VB6Line()
        ' MODIFIED tada start
        Me.txtStcRpr_000.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_001.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_002.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_003.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_004.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_005.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_006.DisabledBackColor = System.Drawing.Color.White
        Me.txtStcRpr_000.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_001.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_002.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_003.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_004.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_005.SingleBorderColor = System.Drawing.Color.Black
        Me.txtStcRpr_006.SingleBorderColor = System.Drawing.Color.Black
        ' MODIFIED tada end
        CType(Me.FgrdTotal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_000, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_002, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_003, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_005, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_006, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_001, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtStcRpr_004, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line27, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line28, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' FgrdTotal
        '
        Me.FgrdTotal.Name = "FgrdTotal"
        Me.FgrdTotal.Size = New System.Drawing.Size(745, 19)
        Me.FgrdTotal.Location = New System.Drawing.Point(24, 496)
        Me.FgrdTotal.TabIndex = 21
        Me.FgrdTotal.TabStop = False
        Me.FgrdTotal.Tag = "DataMember=;"
        'Me.FgrdTotal.OcxState = CType(resources.GetObject("FgrdTotal.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' txtStcRpr_000
        '
        Me.txtStcRpr_000.Name = "txtStcRpr_000"
        Me.txtStcRpr_000.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_000.Location = New System.Drawing.Point(152, 116)
        Me.txtStcRpr_000.TabIndex = 16
        Me.txtStcRpr_000.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_000.OcxState = CType(resources.GetObject("txtStcRpr_000.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' FgrdList
        '
        Me.FgrdList.Name = "FgrdList"
        Me.FgrdList.Size = New System.Drawing.Size(745, 257)
        Me.FgrdList.Location = New System.Drawing.Point(24, 240)
        Me.FgrdList.TabIndex = 11
        Me.FgrdList.TabStop = False
        Me.FgrdList.Tag = "DataMember=;"
        'Me.FgrdList.OcxState = CType(resources.GetObject("FgrdList.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' btnHrdCpy
        '
        Me.btnHrdCpy.Name = "btnHrdCpy"
        Me.btnHrdCpy.Size = New System.Drawing.Size(22, 22)
        Me.btnHrdCpy.Location = New System.Drawing.Point(768, 52)
        Me.btnHrdCpy.TabIndex = 13
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHrdCpy.BackColor = SystemColors.Control
        Me.btnHrdCpy.ForeColor = SystemColors.ControlText
        '
        ' btnSelect
        '
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(76, 38)
        Me.btnSelect.Location = New System.Drawing.Point(360, 528)
        Me.AcceptButton = Me.btnSelect
        Me.btnSelect.TabIndex = 14
        Me.btnSelect.TabStop = False
        Me.btnSelect.Caption = "SSCommand3"
        Me.btnSelect.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelect.BackColor = SystemColors.Control
        Me.btnSelect.ForeColor = SystemColors.ControlText
        '
        ' btnBackMenu
        '
        Me.btnBackMenu.Name = "btnBackMenu"
        Me.btnBackMenu.Size = New System.Drawing.Size(76, 38)
        Me.btnBackMenu.Location = New System.Drawing.Point(696, 528)
        Me.btnBackMenu.TabIndex = 15
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Caption = "SSCommand4"
        Me.btnBackMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackMenu.BackColor = SystemColors.Control
        Me.btnBackMenu.ForeColor = SystemColors.ControlText
        '
        ' txtStcRpr_002
        '
        Me.txtStcRpr_002.Name = "txtStcRpr_002"
        Me.txtStcRpr_002.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_002.Location = New System.Drawing.Point(152, 140)
        Me.txtStcRpr_002.TabIndex = 17
        Me.txtStcRpr_002.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_002.OcxState = CType(resources.GetObject("txtStcRpr_002.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' txtStcRpr_003
        '
        Me.txtStcRpr_003.Name = "txtStcRpr_003"
        Me.txtStcRpr_003.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_003.Location = New System.Drawing.Point(152, 164)
        Me.txtStcRpr_003.TabIndex = 18
        Me.txtStcRpr_003.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_003.OcxState = CType(resources.GetObject("txtStcRpr_003.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' txtStcRpr_005
        '
        Me.txtStcRpr_005.Name = "txtStcRpr_005"
        Me.txtStcRpr_005.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_005.Location = New System.Drawing.Point(580, 140)
        Me.txtStcRpr_005.TabIndex = 19
        Me.txtStcRpr_005.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_005.OcxState = CType(resources.GetObject("txtStcRpr_005.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' imgHondalogo
        '
        Me.imgHondalogo.Name = "imgHondalogo"
        Me.imgHondalogo.Size = New System.Drawing.Size(800, 50)
        Me.imgHondalogo.Location = New System.Drawing.Point(0, 0)
        Me.imgHondalogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHondalogo.TabIndex = 12
        Me.imgHondalogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHondalogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.imgHondalogo.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.imgHondalogo.BackColor = SystemColors.Control
        '
        ' txtStcRpr_006
        '
        Me.txtStcRpr_006.Name = "txtStcRpr_006"
        Me.txtStcRpr_006.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_006.Location = New System.Drawing.Point(580, 164)
        Me.txtStcRpr_006.TabIndex = 20
        Me.txtStcRpr_006.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_006.OcxState = CType(resources.GetObject("txtStcRpr_006.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' txtStcRpr_001
        '
        Me.txtStcRpr_001.Name = "txtStcRpr_001"
        Me.txtStcRpr_001.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_001.Location = New System.Drawing.Point(312, 116)
        Me.txtStcRpr_001.TabIndex = 22
        Me.txtStcRpr_001.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_001.OcxState = CType(resources.GetObject("txtStcRpr_001.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' txtStcRpr_004
        '
        Me.txtStcRpr_004.Name = "txtStcRpr_004"
        Me.txtStcRpr_004.Size = New System.Drawing.Size(146, 19)
        Me.txtStcRpr_004.Location = New System.Drawing.Point(580, 116)
        Me.txtStcRpr_004.TabIndex = 23
        Me.txtStcRpr_004.TabStop = False
        ' MODIFIED tada
        'Me.txtStcRpr_004.OcxState = CType(resources.GetObject("txtStcRpr_004.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' Line27
        '
        Me.Line27.Name = "Line27"
        Me.Line27.ParentForm = Me
        Me.Line27.Name6 = "Line27"
        Me.Line27.BorderColor = FromOleColor6(CInt(&HB26C3C))
        Me.Line27.X1 = 11488.94
        Me.Line27.X2 = 360.909
        Me.Line27.Y1 = 3000
        Me.Line27.Y2 = 3000
        '
        ' Label1_071
        '
        Me.Label1_071.Name = "Label1_071"
        Me.Label1_071.Size = New System.Drawing.Size(85, 12)
        Me.Label1_071.Location = New System.Drawing.Point(64, 119)
        Me.Label1_071.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_071.Caption = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
        Me.Label1_071.TabIndex = 10
        Me.Label1_071.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_071.AutoSize = False
        Me.Label1_071.ForeColor = SystemColors.ControlText
        '
        ' Label1_124
        '
        Me.Label1_124.Name = "Label1_124"
        Me.Label1_124.Size = New System.Drawing.Size(17, 12)
        Me.Label1_124.Location = New System.Drawing.Point(299, 119)
        Me.Label1_124.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_124.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_124.Caption = "－"
        Me.Label1_124.TabIndex = 9
        Me.Label1_124.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_124.AutoSize = False
        Me.Label1_124.ForeColor = SystemColors.ControlText
        '
        ' Label1_008
        '
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(85, 12)
        Me.Label1_008.Location = New System.Drawing.Point(492, 120)
        Me.Label1_008.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_008.Caption = "タイプ"
        Me.Label1_008.TabIndex = 8
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.AutoSize = False
        Me.Label1_008.ForeColor = SystemColors.ControlText
        '
        ' Label1_012
        '
        Me.Label1_012.Name = "Label1_012"
        Me.Label1_012.Size = New System.Drawing.Size(85, 12)
        Me.Label1_012.Location = New System.Drawing.Point(64, 168)
        Me.Label1_012.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_012.Caption = "機種"
        Me.Label1_012.TabIndex = 7
        Me.Label1_012.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_012.AutoSize = False
        Me.Label1_012.ForeColor = SystemColors.ControlText
        '
        ' Label1_014
        '
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(85, 12)
        Me.Label1_014.Location = New System.Drawing.Point(492, 168)
        Me.Label1_014.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_014.Caption = "年式"
        Me.Label1_014.TabIndex = 6
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.AutoSize = False
        Me.Label1_014.ForeColor = SystemColors.ControlText
        '
        ' Label1_016
        '
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(85, 12)
        Me.Label1_016.Location = New System.Drawing.Point(492, 144)
        Me.Label1_016.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Caption = "カラー"
        Me.Label1_016.TabIndex = 5
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.AutoSize = False
        Me.Label1_016.ForeColor = SystemColors.ControlText
        '
        ' Label1_017
        '
        Me.Label1_017.Name = "Label1_017"
        Me.Label1_017.Size = New System.Drawing.Size(85, 12)
        Me.Label1_017.Location = New System.Drawing.Point(64, 144)
        Me.Label1_017.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_017.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_017.Caption = "メーカー"
        Me.Label1_017.TabIndex = 4
        Me.Label1_017.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_017.AutoSize = False
        Me.Label1_017.ForeColor = SystemColors.ControlText
        '
        ' Label1_000
        '
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(121, 12)
        Me.Label1_000.Location = New System.Drawing.Point(24, 216)
        Me.Label1_000.BackColor = FromOleColor6(CInt(&HFFC0C0))
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Caption = "加修履歴"
        Me.Label1_000.TabIndex = 3
        Me.Label1_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_000.AutoSize = False
        Me.Label1_000.ForeColor = SystemColors.ControlText
        '
        ' imgPoint
        '
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Stretch = False
        '
        ' lblMes_000
        '
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Caption = "加修情報を選択してください。"
        Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H800000))
        Me.lblMes_000.TabIndex = 2
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.AutoSize = False
        Me.lblMes_000.BackColor = SystemColors.Control
        '
        ' Label4
        '
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 16)
        Me.Label4.Location = New System.Drawing.Point(4, 56)
        Me.Label4.AutoSize = True
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Caption = "【加修履歴】"
        Me.Label4.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label4.TabIndex = 1
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.BackColor = SystemColors.Control
        '
        ' Label1_006
        '
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(43, 12)
        Me.Label1_006.Location = New System.Drawing.Point(712, 56)
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Caption = "ID：ZK11"
        Me.Label1_006.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_006.TabIndex = 0
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.BackColor = SystemColors.Control
        '
        ' Line28
        '
        Me.Line28.Name = "Line28"
        Me.Line28.ParentForm = Me
        Me.Line28.Name6 = "Line28"
        Me.Line28.BorderColor = FromOleColor6(CInt(&HE0CCBC))
        Me.Line28.BorderWidth = 2
        Me.Line28.X1 = 11488.94
        Me.Line28.X2 = 360.909
        Me.Line28.Y1 = 3000
        Me.Line28.Y2 = 3000
        '
        ' frmZK11
        '
        Me.Name = "frmZK11"
        Me.BackColor = FromOleColor6(CInt(&HFFFFFF))
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.Caption = "加修登録 - 加修履歴"
        Me.ForeColor = FromOleColor6(CInt(&H0))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaxButton = False
        Me.MinButton = False
        Me.ScaleHeight = 8595
        Me.ScaleMode = CodeArchitects.VB6Library.VBRUN.ScaleModeConstants.vbUser
        Me.ScaleWidth = 11910
        Me.ShowInTaskbar = False
        Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
        Me.Location = New System.Drawing.Point(4, 23)
        Me.ClientSize = New System.Drawing.Size(792, 573)

        Me.Controls.Add(FgrdTotal)
        Me.Controls.Add(txtStcRpr_000)
        Me.Controls.Add(FgrdList)
        Me.Controls.Add(btnHrdCpy)
        Me.Controls.Add(btnSelect)
        Me.Controls.Add(btnBackMenu)
        Me.Controls.Add(txtStcRpr_002)
        Me.Controls.Add(txtStcRpr_003)
        Me.Controls.Add(txtStcRpr_005)
        Me.Controls.Add(imgHondalogo)
        Me.Controls.Add(txtStcRpr_006)
        Me.Controls.Add(txtStcRpr_001)
        Me.Controls.Add(txtStcRpr_004)
        Me.Controls.Add(Label1_071)
        Me.Controls.Add(Label1_124)
        Me.Controls.Add(Label1_008)
        Me.Controls.Add(Label1_012)
        Me.Controls.Add(Label1_014)
        Me.Controls.Add(Label1_016)
        Me.Controls.Add(Label1_017)
        Me.Controls.Add(Label1_000)
        Me.Controls.Add(imgPoint)
        Me.Controls.Add(lblMes_000)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Label1_006)
        CType(Me.FgrdTotal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_000, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_002, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_003, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_005, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_006, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_001, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtStcRpr_004, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line27, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line28, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

        Me.txtStcRpr_000.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_000.MaxLength = 0
        Me.txtStcRpr_000.AutoConvert = True
        Me.txtStcRpr_000.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_000.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_001.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_001.MaxLength = 0
        Me.txtStcRpr_001.AutoConvert = True
        Me.txtStcRpr_001.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_001.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_002.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_002.MaxLength = 0
        Me.txtStcRpr_002.AutoConvert = True
        Me.txtStcRpr_002.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_002.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_003.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_003.MaxLength = 0
        Me.txtStcRpr_003.AutoConvert = True
        Me.txtStcRpr_003.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_003.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_004.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_004.MaxLength = 0
        Me.txtStcRpr_004.AutoConvert = True
        Me.txtStcRpr_004.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_004.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_005.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_005.MaxLength = 0
        Me.txtStcRpr_005.AutoConvert = True
        Me.txtStcRpr_005.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_005.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both
        Me.txtStcRpr_006.ImeMode = Windows.Forms.ImeMode.NoControl
        Me.txtStcRpr_006.MaxLength = 0
        Me.txtStcRpr_006.AutoConvert = True
        Me.txtStcRpr_006.MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.TextElement
        Me.txtStcRpr_006.AllowSpace = GrapeCity.Win.Editors.AllowSpace.Both

    End Sub

#End Region


End Class
