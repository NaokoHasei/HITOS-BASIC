Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmNM01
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
        Me.btnGdsSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnGdsSelect_000, btnGdsSelect_001, btnGdsSelect_002)
        Me.btnRprSelect = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnRprSelect_000, btnRprSelect_001)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_002, Label1_001, Label1_018, Label1_014, Label1_000)
        Me.lblTotalRec = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblTotalRec_001, lblTotalRec_000)
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_002, lblMes_001, lblMes_000)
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

    Public btnGdsSelect As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public btnRprSelect As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblTotalRec As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents FgrdRprList As OvrFlxGrd
    Public WithEvents FgrdGdsList As OvrFlxGrd
    Public WithEvents btnHrdCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnBackMenu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHondalogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btnGdsSelect_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnGdsSelect_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnGdsSelect_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRprSelect_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnRprSelect_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_018 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_014 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblTotalRec_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmNM01))
        Me.FgrdRprList = New OvrFlxGrd
        Me.FgrdGdsList = New OvrFlxGrd
        Me.btnHrdCpy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnBackMenu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHondalogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnGdsSelect_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnGdsSelect_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnGdsSelect_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRprSelect_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnRprSelect_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_018 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_014 = New CodeArchitects.VB6Library.VB6Label
        Me.lblTotalRec_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_000 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_002 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_001 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        CType(Me.FgrdRprList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdGdsList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FgrdRprList
        '
        Me.FgrdRprList.Location = New System.Drawing.Point(24, 352)
        'Me.FgrdRprList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdRprList.Name = "FgrdRprList"
        'Me.FgrdRprList.OcxState = CType(resources.GetObject("FgrdRprList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdRprList.Size = New System.Drawing.Size(745, 169)
        Me.FgrdRprList.TabIndex = 9
        Me.FgrdRprList.TabStop = False
        Me.FgrdRprList.Tag = "DataMember=;"
        '
        'FgrdGdsList
        '
        Me.FgrdGdsList.Location = New System.Drawing.Point(24, 120)
        'Me.FgrdGdsList.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.FgrdGdsList.Name = "FgrdGdsList"
        'Me.FgrdGdsList.OcxState = CType(resources.GetObject("FgrdGdsList.OcxState"), System.Windows.Forms.AxHost.State)
        Me.FgrdGdsList.Size = New System.Drawing.Size(745, 169)
        Me.FgrdGdsList.TabIndex = 8
        Me.FgrdGdsList.TabStop = False
        Me.FgrdGdsList.Tag = "DataMember=;"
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
        Me.btnHrdCpy.TabIndex = 2
        Me.btnHrdCpy.TabStop = False
        Me.btnHrdCpy.UseVisualStyleBackColor = False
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
        Me.btnBackMenu.TabIndex = 3
        Me.btnBackMenu.TabStop = False
        Me.btnBackMenu.Text = "SSCommand4"
        Me.btnBackMenu.UseVisualStyleBackColor = False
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
        Me.imgHondalogo.TabIndex = 4
        Me.imgHondalogo.TabStop = False
        '
        'btnGdsSelect_000
        '
        Me.btnGdsSelect_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsSelect_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsSelect_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsSelect_000.Location = New System.Drawing.Point(269, 308)
        Me.btnGdsSelect_000.Name = "btnGdsSelect_000"
        Me.btnGdsSelect_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_000.Size = New System.Drawing.Size(60, 20)
        Me.btnGdsSelect_000.TabIndex = 7
        Me.btnGdsSelect_000.TabStop = False
        Me.btnGdsSelect_000.Text = "SSCommand3"
        Me.btnGdsSelect_000.UseVisualStyleBackColor = False
        '
        'btnGdsSelect_001
        '
        Me.btnGdsSelect_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsSelect_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsSelect_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsSelect_001.Location = New System.Drawing.Point(357, 308)
        Me.btnGdsSelect_001.Name = "btnGdsSelect_001"
        Me.btnGdsSelect_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_001.Size = New System.Drawing.Size(60, 20)
        Me.btnGdsSelect_001.TabIndex = 17
        Me.btnGdsSelect_001.TabStop = False
        Me.btnGdsSelect_001.Text = "SSCommand3"
        Me.btnGdsSelect_001.UseVisualStyleBackColor = False
        '
        'btnGdsSelect_002
        '
        Me.btnGdsSelect_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_002.BackColor = System.Drawing.SystemColors.Control
        Me.btnGdsSelect_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGdsSelect_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnGdsSelect_002.Location = New System.Drawing.Point(448, 308)
        Me.btnGdsSelect_002.Name = "btnGdsSelect_002"
        Me.btnGdsSelect_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnGdsSelect_002.Size = New System.Drawing.Size(60, 20)
        Me.btnGdsSelect_002.TabIndex = 18
        Me.btnGdsSelect_002.TabStop = False
        Me.btnGdsSelect_002.Text = "SSCommand3"
        Me.btnGdsSelect_002.UseVisualStyleBackColor = False
        '
        'btnRprSelect_000
        '
        Me.btnRprSelect_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRprSelect_000.BackColor = System.Drawing.SystemColors.Control
        Me.btnRprSelect_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRprSelect_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRprSelect_000.Location = New System.Drawing.Point(269, 539)
        Me.btnRprSelect_000.Name = "btnRprSelect_000"
        Me.btnRprSelect_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRprSelect_000.Size = New System.Drawing.Size(60, 20)
        Me.btnRprSelect_000.TabIndex = 19
        Me.btnRprSelect_000.TabStop = False
        Me.btnRprSelect_000.Text = "SSCommand3"
        Me.btnRprSelect_000.UseVisualStyleBackColor = False
        '
        'btnRprSelect_001
        '
        Me.btnRprSelect_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRprSelect_001.BackColor = System.Drawing.SystemColors.Control
        Me.btnRprSelect_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRprSelect_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnRprSelect_001.Location = New System.Drawing.Point(357, 539)
        Me.btnRprSelect_001.Name = "btnRprSelect_001"
        Me.btnRprSelect_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.btnRprSelect_001.Size = New System.Drawing.Size(60, 20)
        Me.btnRprSelect_001.TabIndex = 20
        Me.btnRprSelect_001.TabStop = False
        Me.btnRprSelect_001.Text = "SSCommand3"
        Me.btnRprSelect_001.UseVisualStyleBackColor = False
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(749, 336)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(16, 12)
        Me.Label1_002.TabIndex = 16
        Me.Label1_002.Text = "件"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(616, 336)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(51, 12)
        Me.Label1_001.TabIndex = 15
        Me.Label1_001.Text = "総件数："
        Me.Label1_001.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblTotalRec_001
        '
        Me.lblTotalRec_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec_001.Location = New System.Drawing.Point(672, 336)
        Me.lblTotalRec_001.Name = "lblTotalRec_001"
        Me.lblTotalRec_001.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec_001.TabIndex = 14
        Me.lblTotalRec_001.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_018
        '
        Me.Label1_018.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_018.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_018.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_018.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_018.Location = New System.Drawing.Point(749, 104)
        Me.Label1_018.Name = "Label1_018"
        Me.Label1_018.Size = New System.Drawing.Size(16, 12)
        Me.Label1_018.TabIndex = 13
        Me.Label1_018.Text = "件"
        '
        'Label1_014
        '
        Me.Label1_014.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_014.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_014.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_014.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_014.Location = New System.Drawing.Point(616, 104)
        Me.Label1_014.Name = "Label1_014"
        Me.Label1_014.Size = New System.Drawing.Size(51, 12)
        Me.Label1_014.TabIndex = 12
        Me.Label1_014.Text = "総件数："
        Me.Label1_014.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'lblTotalRec_000
        '
        Me.lblTotalRec_000.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalRec_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblTotalRec_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblTotalRec_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalRec_000.Location = New System.Drawing.Point(672, 104)
        Me.lblTotalRec_000.Name = "lblTotalRec_000"
        Me.lblTotalRec_000.Size = New System.Drawing.Size(72, 12)
        Me.lblTotalRec_000.TabIndex = 11
        Me.lblTotalRec_000.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label1_000
        '
        Me.Label1_000.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_000.Location = New System.Drawing.Point(712, 56)
        Me.Label1_000.Name = "Label1_000"
        Me.Label1_000.Size = New System.Drawing.Size(68, 16)
        Me.Label1_000.TabIndex = 10
        Me.Label1_000.Text = "ID：NM01"
        '
        'lblMes_002
        '
        Me.lblMes_002.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_002.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_002.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_002.Location = New System.Drawing.Point(24, 336)
        Me.lblMes_002.Name = "lblMes_002"
        Me.lblMes_002.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_002.TabIndex = 6
        Me.lblMes_002.Text = "修理納車待ち一覧"
        '
        'lblMes_001
        '
        Me.lblMes_001.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_001.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_001.Location = New System.Drawing.Point(24, 104)
        Me.lblMes_001.Name = "lblMes_001"
        Me.lblMes_001.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_001.TabIndex = 5
        Me.lblMes_001.Text = "製品納車待ち一覧"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 21
        Me.imgPoint.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(32, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(244, 21)
        Me.lblMes_000.TabIndex = 1
        Me.lblMes_000.Text = "納車待ち製品一覧です。"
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
        Me.Label4.Size = New System.Drawing.Size(126, 16)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "【納車待ち一覧】"
        '
        'frmNM01
        '
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.FgrdRprList)
        Me.Controls.Add(Me.FgrdGdsList)
        Me.Controls.Add(Me.btnHrdCpy)
        Me.Controls.Add(Me.btnBackMenu)
        Me.Controls.Add(Me.imgHondalogo)
        Me.Controls.Add(Me.btnGdsSelect_000)
        Me.Controls.Add(Me.btnGdsSelect_001)
        Me.Controls.Add(Me.btnGdsSelect_002)
        Me.Controls.Add(Me.btnRprSelect_000)
        Me.Controls.Add(Me.btnRprSelect_001)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.lblTotalRec_001)
        Me.Controls.Add(Me.Label1_018)
        Me.Controls.Add(Me.Label1_014)
        Me.Controls.Add(Me.lblTotalRec_000)
        Me.Controls.Add(Me.Label1_000)
        Me.Controls.Add(Me.lblMes_002)
        Me.Controls.Add(Me.lblMes_001)
        Me.Controls.Add(Me.imgPoint)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label4)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmNM01"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "納車待ち管理 - 納車待ち一覧"
        CType(Me.FgrdRprList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdGdsList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHondalogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region


End Class
