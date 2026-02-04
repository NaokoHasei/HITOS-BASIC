Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKK02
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
        Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_006)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_016, Label1_005, Label1_008, Label1_001, Label1_030)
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
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents vsfUriage As OvrFlxGrd
    Public WithEvents vsfNyukin As OvrFlxGrd
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents btnAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents btnAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imDate_E As GrapeCity.Win.Editors.GcDate
    Public WithEvents imDate_S As GrapeCity.Win.Editors.GcDate
    Public WithEvents cmdMenuBack As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdInsatu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKensaku As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents imgHCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_016 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_005 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_008 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_030 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmKK02))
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
        Me.vsfUriage = New OvrFlxGrd
        Me.vsfNyukin = New OvrFlxGrd
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox
        Me.btnAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.btnAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imDate_E = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton1 = New GrapeCity.Win.Editors.DropDownButton
        Me.imDate_S = New GrapeCity.Win.Editors.GcDate(Me.components)
        Me.DropDownButton2 = New GrapeCity.Win.Editors.DropDownButton
        Me.cmdMenuBack = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdInsatu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdKensaku = New CodeArchitects.VB6Library.VB6SSCommand
        Me.imgHCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_016 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_005 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_008 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_030 = New CodeArchitects.VB6Library.VB6Label
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.GcShortcut1 = New GrapeCity.Win.Editors.GcShortcut(Me.components)
        CType(Me.vsfUriage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.vsfNyukin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgHonda.SuspendLayout()
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'vsfUriage
        '
        Me.vsfUriage.Location = New System.Drawing.Point(104, 136)
        'Me.vsfUriage.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.vsfUriage.Name = "vsfUriage"
        'Me.vsfUriage.OcxState = CType(resources.GetObject("vsfUriage.OcxState"), System.Windows.Forms.AxHost.State)
        Me.vsfUriage.Size = New System.Drawing.Size(607, 293)
        Me.vsfUriage.TabIndex = 11
        Me.vsfUriage.TabStop = False
        Me.vsfUriage.Tag = "DataMember=;"
        '
        'vsfNyukin
        '
        Me.vsfNyukin.Location = New System.Drawing.Point(104, 429)
        'Me.vsfNyukin.MousePointer = CodeArchitects.VB6Library.VBRUN.MousePointerConstants.vbDefault
        Me.vsfNyukin.Name = "vsfNyukin"
        'Me.vsfNyukin.OcxState = CType(resources.GetObject("vsfNyukin.OcxState"), System.Windows.Forms.AxHost.State)
        Me.vsfNyukin.Size = New System.Drawing.Size(609, 97)
        Me.vsfNyukin.TabIndex = 12
        Me.vsfNyukin.TabStop = False
        Me.vsfNyukin.Tag = "DataMember=;"
        '
        'imgHonda
        '
        Me.imgHonda.BackColor = System.Drawing.SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.Controls.Add(Me.btnAplMenu_002)
        Me.imgHonda.Controls.Add(Me.btnAplMenu_003)
        Me.imgHonda.Controls.Add(Me.btnAplMenu_004)
        Me.imgHonda.Controls.Add(Me.btnAplMenu_005)
        Me.imgHonda.Controls.Add(Me.btnAplMenu_006)
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 51)
        Me.imgHonda.TabIndex = 15
        Me.imgHonda.TabStop = False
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
        Me.btnAplMenu_002.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_002.TabIndex = 16
        Me.btnAplMenu_002.TabStop = False
        Me.btnAplMenu_002.Text = "売上"
        Me.btnAplMenu_002.UseVisualStyleBackColor = False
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
        Me.btnAplMenu_003.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_003.TabIndex = 17
        Me.btnAplMenu_003.TabStop = False
        Me.btnAplMenu_003.Text = "担当者"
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
        Me.btnAplMenu_004.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_004.TabIndex = 18
        Me.btnAplMenu_004.TabStop = False
        Me.btnAplMenu_004.Text = "粗利"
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
        Me.btnAplMenu_005.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_005.TabIndex = 19
        Me.btnAplMenu_005.TabStop = False
        Me.btnAplMenu_005.Text = "販売費"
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
        Me.btnAplMenu_006.Size = New System.Drawing.Size(81, 49)
        Me.btnAplMenu_006.TabIndex = 20
        Me.btnAplMenu_006.TabStop = False
        Me.btnAplMenu_006.Text = "月次"
        Me.btnAplMenu_006.UseVisualStyleBackColor = False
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
        Me.imDate_E.Location = New System.Drawing.Point(452, 91)
        Me.imDate_E.Name = "imDate_E"
        Me.imDate_E.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton1})
        Me.imDate_E.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_E.Size = New System.Drawing.Size(107, 19)
        Me.imDate_E.Spin.AllowSpin = False
        Me.imDate_E.TabIndex = 14
        Me.imDate_E.Value = Nothing
        '
        'DropDownButton1
        '
        Me.DropDownButton1.Name = "DropDownButton1"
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
        Me.imDate_S.Location = New System.Drawing.Point(324, 91)
        Me.imDate_S.Name = "imDate_S"
        Me.imDate_S.SideButtons.AddRange(New GrapeCity.Win.Editors.SideButtonBase() {Me.DropDownButton2})
        Me.imDate_S.SingleBorderColor = System.Drawing.Color.Black
        Me.imDate_S.Size = New System.Drawing.Size(113, 19)
        Me.imDate_S.Spin.AllowSpin = False
        Me.imDate_S.TabIndex = 13
        Me.imDate_S.Value = Nothing
        '
        'DropDownButton2
        '
        Me.DropDownButton2.Name = "DropDownButton2"
        '
        'cmdMenuBack
        '
        Me.cmdMenuBack.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMenuBack.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMenuBack.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdMenuBack.Location = New System.Drawing.Point(696, 528)
        Me.cmdMenuBack.Name = "cmdMenuBack"
        Me.cmdMenuBack.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMenuBack.Size = New System.Drawing.Size(76, 38)
        Me.cmdMenuBack.TabIndex = 9
        Me.cmdMenuBack.TabStop = False
        Me.cmdMenuBack.Text = "メニューに戻る"
        Me.cmdMenuBack.UseVisualStyleBackColor = False
        '
        'cmdInsatu
        '
        Me.cmdInsatu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdInsatu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdInsatu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdInsatu.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdInsatu.Location = New System.Drawing.Point(36, 528)
        Me.cmdInsatu.Name = "cmdInsatu"
        Me.cmdInsatu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdInsatu.Size = New System.Drawing.Size(76, 38)
        Me.cmdInsatu.TabIndex = 8
        Me.cmdInsatu.TabStop = False
        Me.cmdInsatu.Text = "印刷"
        Me.cmdInsatu.UseVisualStyleBackColor = False
        '
        'cmdKensaku
        '
        Me.cmdKensaku.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKensaku.BackColor = System.Drawing.SystemColors.Control
        Me.cmdKensaku.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKensaku.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdKensaku.Location = New System.Drawing.Point(696, 82)
        Me.cmdKensaku.Name = "cmdKensaku"
        Me.cmdKensaku.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKensaku.Size = New System.Drawing.Size(76, 38)
        Me.cmdKensaku.TabIndex = 7
        Me.cmdKensaku.TabStop = False
        Me.cmdKensaku.Text = "検索"
        Me.cmdKensaku.UseVisualStyleBackColor = False
        '
        'imgHCopy
        '
        Me.imgHCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.imgHCopy.BackColor = System.Drawing.SystemColors.Control
        Me.imgHCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgHCopy.Location = New System.Drawing.Point(768, 52)
        Me.imgHCopy.Name = "imgHCopy"
        Me.imgHCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.imgHCopy.Size = New System.Drawing.Size(22, 18)
        Me.imgHCopy.TabIndex = 10
        Me.imgHCopy.TabStop = False
        Me.imgHCopy.Text = "SSCommand1"
        Me.imgHCopy.UseVisualStyleBackColor = False
        '
        'Label1_016
        '
        Me.Label1_016.AutoSize = True
        Me.Label1_016.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_016.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_016.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_016.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_016.Location = New System.Drawing.Point(14, 136)
        Me.Label1_016.Name = "Label1_016"
        Me.Label1_016.Size = New System.Drawing.Size(31, 12)
        Me.Label1_016.TabIndex = 6
        Me.Label1_016.Text = "売上"
        '
        'Label1_005
        '
        Me.Label1_005.AutoSize = True
        Me.Label1_005.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_005.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_005.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_005.Location = New System.Drawing.Point(14, 431)
        Me.Label1_005.Name = "Label1_005"
        Me.Label1_005.Size = New System.Drawing.Size(31, 12)
        Me.Label1_005.TabIndex = 5
        Me.Label1_005.Text = "入金"
        '
        'Label1_008
        '
        Me.Label1_008.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_008.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_008.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_008.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_008.Location = New System.Drawing.Point(437, 95)
        Me.Label1_008.Name = "Label1_008"
        Me.Label1_008.Size = New System.Drawing.Size(17, 12)
        Me.Label1_008.TabIndex = 4
        Me.Label1_008.Text = "～"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ ゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(196, 95)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(121, 12)
        Me.Label1_001.TabIndex = 3
        Me.Label1_001.Text = "年月日"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(4, 53)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(128, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "【売上入金日計】"
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(28, 75)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(357, 19)
        Me.lblMes_000.TabIndex = 1
        Me.lblMes_000.Text = "検索条件を指定し、検索ボタンを押してください。"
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
        Me.Label1_030.TabIndex = 0
        Me.Label1_030.Text = "ID：KK02"
        '
        'imgPoint
        '
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Location = New System.Drawing.Point(12, 75)
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgPoint.TabIndex = 16
        Me.imgPoint.TabStop = False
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
        Me.Line1.Y1 = 1920.0!
        Me.Line1.Y2 = 1920.0!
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
        Me.Line2.Y1 = 1920.0!
        Me.Line2.Y2 = 1920.0!
        '
        'frmKK02
        '
        Me.AcceptButton = Me.cmdKensaku
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.vsfUriage)
        Me.Controls.Add(Me.vsfNyukin)
        Me.Controls.Add(Me.imgHonda)
        Me.Controls.Add(Me.imDate_E)
        Me.Controls.Add(Me.imDate_S)
        Me.Controls.Add(Me.cmdMenuBack)
        Me.Controls.Add(Me.cmdInsatu)
        Me.Controls.Add(Me.cmdKensaku)
        Me.Controls.Add(Me.imgHCopy)
        Me.Controls.Add(Me.Label1_016)
        Me.Controls.Add(Me.Label1_005)
        Me.Controls.Add(Me.Label1_008)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_030)
        Me.Controls.Add(Me.imgPoint)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MaxButton = False
        Me.Name = "frmKK02"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "実績管理 - 売上入金日計"
        CType(Me.vsfUriage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.vsfNyukin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgHonda.ResumeLayout(False)
        CType(Me.imDate_E, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imDate_S, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GcShortcut1 As GrapeCity.Win.Editors.GcShortcut
    Friend WithEvents DropDownButton1 As GrapeCity.Win.Editors.DropDownButton
    Friend WithEvents DropDownButton2 As GrapeCity.Win.Editors.DropDownButton

#End Region


End Class
