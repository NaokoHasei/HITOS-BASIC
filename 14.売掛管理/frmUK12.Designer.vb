Imports hitoscom.C1FlexGrid.OvrFlxGrd
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmUK12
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
        Me.cmdAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(cmdAplMenu_000, cmdAplMenu_001, cmdAplMenu_002, cmdAplMenu_003, cmdAplMenu_004, cmdAplMenu_005, cmdAplMenu_006, cmdAplMenu_007)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_004, Label1_002, Label1_001, Label1_003, Label1_007, Label1_006, Label1_010)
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
    Public WithEvents lstDay As CodeArchitects.VB6Library.VB6ListBox
    Public WithEvents grdMain As OvrFlxGrd
    Public WithEvents imgLogo As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdAplMenu_000 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_001 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_002 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_003 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_004 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_005 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_006 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdAplMenu_007 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCopy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSearch As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdReturn As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSeikyuIchiran As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdSeikyusyo As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboMonth As System.Windows.Forms.ComboBox
    Public WithEvents cmdMeisai As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cboBill As System.Windows.Forms.ComboBox
    Public WithEvents cmdKobetsu As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents Label1_004 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_002 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_001 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_003 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label7 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblPrintCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label2 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label6 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents lblDataCnt As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label3 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgItem As CodeArchitects.VB6Library.VB6Image
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line1 As CodeArchitects.VB6Library.VB6Line
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_010 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Line2 As CodeArchitects.VB6Library.VB6Line

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUK12))
        Me.lstDay = New CodeArchitects.VB6Library.VB6ListBox
        Me.imgLogo = New CodeArchitects.VB6Library.VB6PictureBox
        Me.cmdAplMenu_000 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_001 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_002 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_003 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_004 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_005 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_006 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdAplMenu_007 = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdHardCopy = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSearch = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdReturn = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSeikyuIchiran = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cmdSeikyusyo = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboMonth = New System.Windows.Forms.ComboBox
        Me.cmdMeisai = New CodeArchitects.VB6Library.VB6SSCommand
        Me.cboBill = New System.Windows.Forms.ComboBox
        Me.cmdKobetsu = New CodeArchitects.VB6Library.VB6SSCommand
        Me.Label1_004 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_002 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_001 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_003 = New CodeArchitects.VB6Library.VB6Label
        Me.Label7 = New CodeArchitects.VB6Library.VB6Label
        Me.lblPrintCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label2 = New CodeArchitects.VB6Library.VB6Label
        Me.Label6 = New CodeArchitects.VB6Library.VB6Label
        Me.lblDataCnt = New CodeArchitects.VB6Library.VB6Label
        Me.Label3 = New CodeArchitects.VB6Library.VB6Label
        Me.imgItem = New CodeArchitects.VB6Library.VB6Image
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label
        Me.Line1 = New CodeArchitects.VB6Library.VB6Line
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label
        Me.Label1_010 = New CodeArchitects.VB6Library.VB6Label
        Me.Line2 = New CodeArchitects.VB6Library.VB6Line
        Me.cmdSelectAll_Seikyu = New System.Windows.Forms.Button
        Me.cmdCancelAll_Seikyu = New System.Windows.Forms.Button
        Me.cmdCancelAll_Syosai = New System.Windows.Forms.Button
        Me.cmdSelectAll_Syosai = New System.Windows.Forms.Button
        Me.grdMain = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        Me.FgrdSum = New hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.imgLogo.SuspendLayout()
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lstDay
        '
        Me.lstDay.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstDay.ItemDataValues = resources.GetString("lstDay.ItemDataValues")
        Me.lstDay.Location = New System.Drawing.Point(382, 128)
        Me.lstDay.Name = "lstDay"
        Me.lstDay.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended
        Me.lstDay.Size = New System.Drawing.Size(100, 56)
        Me.lstDay.TabIndex = 2
        '
        'imgLogo
        '
        Me.imgLogo.BackColor = System.Drawing.SystemColors.Window
        Me.imgLogo.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_000)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_001)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_002)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_003)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_004)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_005)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_006)
        Me.imgLogo.Controls.Add(Me.cmdAplMenu_007)
        Me.imgLogo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgLogo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.imgLogo.Location = New System.Drawing.Point(0, 0)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.Size = New System.Drawing.Size(800, 51)
        Me.imgLogo.TabIndex = 11
        Me.imgLogo.TabStop = False
        '
        'cmdAplMenu_000
        '
        Me.cmdAplMenu_000.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_000.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_000.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_000.Location = New System.Drawing.Point(208, 0)
        Me.cmdAplMenu_000.Name = "cmdAplMenu_000"
        Me.cmdAplMenu_000.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_000.Size = New System.Drawing.Size(25, 49)
        Me.cmdAplMenu_000.TabIndex = 12
        Me.cmdAplMenu_000.TabStop = False
        Me.cmdAplMenu_000.Text = "＜"
        Me.cmdAplMenu_000.UseVisualStyleBackColor = False
        Me.cmdAplMenu_000.Visible = False
        '
        'cmdAplMenu_001
        '
        Me.cmdAplMenu_001.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_001.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_001.Location = New System.Drawing.Point(720, 0)
        Me.cmdAplMenu_001.Name = "cmdAplMenu_001"
        Me.cmdAplMenu_001.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_001.Size = New System.Drawing.Size(25, 49)
        Me.cmdAplMenu_001.TabIndex = 13
        Me.cmdAplMenu_001.TabStop = False
        Me.cmdAplMenu_001.Text = "＞"
        Me.cmdAplMenu_001.UseVisualStyleBackColor = False
        Me.cmdAplMenu_001.Visible = False
        '
        'cmdAplMenu_002
        '
        Me.cmdAplMenu_002.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_002.Location = New System.Drawing.Point(236, 0)
        Me.cmdAplMenu_002.Name = "cmdAplMenu_002"
        Me.cmdAplMenu_002.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_002.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_002.TabIndex = 14
        Me.cmdAplMenu_002.TabStop = False
        Me.cmdAplMenu_002.Text = "お客様"
        Me.cmdAplMenu_002.UseVisualStyleBackColor = False
        Me.cmdAplMenu_002.Visible = False
        '
        'cmdAplMenu_003
        '
        Me.cmdAplMenu_003.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_003.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_003.Location = New System.Drawing.Point(316, 0)
        Me.cmdAplMenu_003.Name = "cmdAplMenu_003"
        Me.cmdAplMenu_003.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_003.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_003.TabIndex = 15
        Me.cmdAplMenu_003.TabStop = False
        Me.cmdAplMenu_003.Text = "入金"
        Me.cmdAplMenu_003.UseVisualStyleBackColor = False
        Me.cmdAplMenu_003.Visible = False
        '
        'cmdAplMenu_004
        '
        Me.cmdAplMenu_004.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_004.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_004.Location = New System.Drawing.Point(396, 0)
        Me.cmdAplMenu_004.Name = "cmdAplMenu_004"
        Me.cmdAplMenu_004.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_004.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_004.TabIndex = 16
        Me.cmdAplMenu_004.TabStop = False
        Me.cmdAplMenu_004.Text = "請求一覧"
        Me.cmdAplMenu_004.UseVisualStyleBackColor = False
        Me.cmdAplMenu_004.Visible = False
        '
        'cmdAplMenu_005
        '
        Me.cmdAplMenu_005.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_005.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_005.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_005.Location = New System.Drawing.Point(476, 0)
        Me.cmdAplMenu_005.Name = "cmdAplMenu_005"
        Me.cmdAplMenu_005.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_005.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_005.TabIndex = 17
        Me.cmdAplMenu_005.TabStop = False
        Me.cmdAplMenu_005.Text = "入金一覧"
        Me.cmdAplMenu_005.UseVisualStyleBackColor = False
        Me.cmdAplMenu_005.Visible = False
        '
        'cmdAplMenu_006
        '
        Me.cmdAplMenu_006.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_006.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_006.Location = New System.Drawing.Point(556, 0)
        Me.cmdAplMenu_006.Name = "cmdAplMenu_006"
        Me.cmdAplMenu_006.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_006.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_006.TabIndex = 18
        Me.cmdAplMenu_006.TabStop = False
        Me.cmdAplMenu_006.Text = "みしよう"
        Me.cmdAplMenu_006.UseVisualStyleBackColor = False
        Me.cmdAplMenu_006.Visible = False
        '
        'cmdAplMenu_007
        '
        Me.cmdAplMenu_007.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.BackColor = System.Drawing.SystemColors.Control
        Me.cmdAplMenu_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdAplMenu_007.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdAplMenu_007.Location = New System.Drawing.Point(636, 0)
        Me.cmdAplMenu_007.Name = "cmdAplMenu_007"
        Me.cmdAplMenu_007.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdAplMenu_007.Size = New System.Drawing.Size(79, 50)
        Me.cmdAplMenu_007.TabIndex = 19
        Me.cmdAplMenu_007.TabStop = False
        Me.cmdAplMenu_007.Text = "みしよう"
        Me.cmdAplMenu_007.UseVisualStyleBackColor = False
        Me.cmdAplMenu_007.Visible = False
        '
        'cmdHardCopy
        '
        Me.cmdHardCopy.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.BackColor = System.Drawing.SystemColors.Control
        Me.cmdHardCopy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCopy.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdHardCopy.Location = New System.Drawing.Point(768, 52)
        Me.cmdHardCopy.Name = "cmdHardCopy"
        Me.cmdHardCopy.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdHardCopy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCopy.TabIndex = 15
        Me.cmdHardCopy.TabStop = False
        Me.cmdHardCopy.Text = "SSCommand1"
        Me.cmdHardCopy.UseVisualStyleBackColor = False
        '
        'cmdSearch
        '
        Me.cmdSearch.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSearch.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSearch.Location = New System.Drawing.Point(690, 153)
        Me.cmdSearch.Name = "cmdSearch"
        Me.cmdSearch.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSearch.Size = New System.Drawing.Size(76, 38)
        Me.cmdSearch.TabIndex = 3
        Me.cmdSearch.TabStop = False
        Me.cmdSearch.Text = "検索"
        Me.ToolTip1.SetToolTip(Me.cmdSearch, "自賠責情報を登録・印刷します。")
        Me.cmdSearch.UseVisualStyleBackColor = False
        '
        'cmdReturn
        '
        Me.cmdReturn.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.BackColor = System.Drawing.SystemColors.Control
        Me.cmdReturn.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdReturn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdReturn.Location = New System.Drawing.Point(696, 528)
        Me.cmdReturn.Name = "cmdReturn"
        Me.cmdReturn.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdReturn.Size = New System.Drawing.Size(76, 38)
        Me.cmdReturn.TabIndex = 14
        Me.cmdReturn.TabStop = False
        Me.cmdReturn.Text = "メニュ戻"
        Me.ToolTip1.SetToolTip(Me.cmdReturn, "自賠責情報を登録・印刷します。")
        Me.cmdReturn.UseVisualStyleBackColor = False
        '
        'cmdSeikyuIchiran
        '
        Me.cmdSeikyuIchiran.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyuIchiran.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSeikyuIchiran.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSeikyuIchiran.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSeikyuIchiran.Location = New System.Drawing.Point(20, 528)
        Me.cmdSeikyuIchiran.Name = "cmdSeikyuIchiran"
        Me.cmdSeikyuIchiran.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyuIchiran.Size = New System.Drawing.Size(76, 38)
        Me.cmdSeikyuIchiran.TabIndex = 9
        Me.cmdSeikyuIchiran.TabStop = False
        Me.cmdSeikyuIchiran.Text = "請求一覧表"
        Me.ToolTip1.SetToolTip(Me.cmdSeikyuIchiran, "自賠責情報を登録・印刷します。")
        Me.cmdSeikyuIchiran.UseVisualStyleBackColor = False
        '
        'cmdSeikyusyo
        '
        Me.cmdSeikyusyo.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyusyo.BackColor = System.Drawing.SystemColors.Control
        Me.cmdSeikyusyo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdSeikyusyo.ForeColor = System.Drawing.SystemColors.ControlText
        Me.cmdSeikyusyo.Location = New System.Drawing.Point(200, 528)
        Me.cmdSeikyusyo.Name = "cmdSeikyusyo"
        Me.cmdSeikyusyo.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdSeikyusyo.Size = New System.Drawing.Size(76, 38)
        Me.cmdSeikyusyo.TabIndex = 10
        Me.cmdSeikyusyo.TabStop = False
        Me.cmdSeikyusyo.Text = "請求書"
        Me.ToolTip1.SetToolTip(Me.cmdSeikyusyo, "自賠責情報を登録・印刷します。")
        Me.cmdSeikyusyo.UseVisualStyleBackColor = False
        '
        'cboMonth
        '
        Me.cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMonth.Location = New System.Drawing.Point(382, 104)
        Me.cboMonth.Name = "cboMonth"
        Me.cboMonth.Size = New System.Drawing.Size(100, 20)
        Me.cboMonth.TabIndex = 1
        '
        'cmdMeisai
        '
        Me.cmdMeisai.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMeisai.BackColor = System.Drawing.SystemColors.Control
        Me.cmdMeisai.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdMeisai.ForeColor = System.Drawing.Color.White
        Me.cmdMeisai.Location = New System.Drawing.Point(530, 528)
        Me.cmdMeisai.Name = "cmdMeisai"
        Me.cmdMeisai.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdMeisai.Size = New System.Drawing.Size(76, 38)
        Me.cmdMeisai.TabIndex = 13
        Me.cmdMeisai.TabStop = False
        Me.cmdMeisai.Text = "　請求明細　照会"
        Me.ToolTip1.SetToolTip(Me.cmdMeisai, "自賠責情報を登録・印刷します。")
        Me.cmdMeisai.UseVisualStyleBackColor = False
        Me.cmdMeisai.Visible = False
        '
        'cboBill
        '
        Me.cboBill.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBill.Location = New System.Drawing.Point(280, 548)
        Me.cboBill.Name = "cboBill"
        Me.cboBill.Size = New System.Drawing.Size(48, 20)
        Me.cboBill.TabIndex = 11
        '
        'cmdKobetsu
        '
        Me.cmdKobetsu.Alignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKobetsu.BackColor = System.Drawing.SystemColors.Control
        Me.cmdKobetsu.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKobetsu.ForeColor = System.Drawing.Color.White
        Me.cmdKobetsu.Location = New System.Drawing.Point(368, 528)
        Me.cmdKobetsu.Name = "cmdKobetsu"
        Me.cmdKobetsu.PictureAlignment = CodeArchitects.VB6Library.Threed.Constants_Alignment.ssCenterMiddle
        Me.cmdKobetsu.Size = New System.Drawing.Size(76, 38)
        Me.cmdKobetsu.TabIndex = 12
        Me.cmdKobetsu.TabStop = False
        Me.cmdKobetsu.Text = "個別設定"
        Me.ToolTip1.SetToolTip(Me.cmdKobetsu, "自賠責情報を登録・印刷します。")
        Me.cmdKobetsu.UseVisualStyleBackColor = False
        '
        'Label1_004
        '
        Me.Label1_004.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_004.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_004.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_004.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_004.Location = New System.Drawing.Point(280, 534)
        Me.Label1_004.Name = "Label1_004"
        Me.Label1_004.Size = New System.Drawing.Size(71, 12)
        Me.Label1_004.TabIndex = 33
        Me.Label1_004.Text = "請求期間"
        '
        'Label1_002
        '
        Me.Label1_002.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_002.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_002.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_002.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_002.Location = New System.Drawing.Point(330, 552)
        Me.Label1_002.Name = "Label1_002"
        Me.Label1_002.Size = New System.Drawing.Size(29, 12)
        Me.Label1_002.TabIndex = 32
        Me.Label1_002.Text = "まで"
        '
        'Label1_001
        '
        Me.Label1_001.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_001.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_001.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_001.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_001.Location = New System.Drawing.Point(246, 131)
        Me.Label1_001.Name = "Label1_001"
        Me.Label1_001.Size = New System.Drawing.Size(129, 12)
        Me.Label1_001.TabIndex = 29
        Me.Label1_001.Text = "請求書締め日"
        '
        'Label1_003
        '
        Me.Label1_003.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_003.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_003.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_003.Location = New System.Drawing.Point(246, 107)
        Me.Label1_003.Name = "Label1_003"
        Me.Label1_003.Size = New System.Drawing.Size(129, 12)
        Me.Label1_003.TabIndex = 28
        Me.Label1_003.Text = "請求書締め月"
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.SystemColors.Control
        Me.Label7.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label7.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label7.Location = New System.Drawing.Point(616, 234)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 16)
        Me.Label7.TabIndex = 25
        Me.Label7.Text = "印刷対象："
        '
        'lblPrintCnt
        '
        Me.lblPrintCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblPrintCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblPrintCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblPrintCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblPrintCnt.Location = New System.Drawing.Point(673, 234)
        Me.lblPrintCnt.Name = "lblPrintCnt"
        Me.lblPrintCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblPrintCnt.TabIndex = 24
        Me.lblPrintCnt.Text = "0"
        Me.lblPrintCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label2.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(741, 234)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(13, 14)
        Me.Label2.TabIndex = 23
        Me.Label2.Text = "件"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.Control
        Me.Label6.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label6.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(592, 234)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(13, 14)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "件"
        '
        'lblDataCnt
        '
        Me.lblDataCnt.BackColor = System.Drawing.SystemColors.Control
        Me.lblDataCnt.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblDataCnt.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblDataCnt.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDataCnt.Location = New System.Drawing.Point(524, 234)
        Me.lblDataCnt.Name = "lblDataCnt"
        Me.lblDataCnt.Size = New System.Drawing.Size(67, 14)
        Me.lblDataCnt.TabIndex = 21
        Me.lblDataCnt.Text = "0"
        Me.lblDataCnt.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label3.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(479, 234)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 14)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "総件数："
        '
        'imgItem
        '
        Me.imgItem.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgItem.Location = New System.Drawing.Point(16, 80)
        Me.imgItem.Name = "imgItem"
        Me.imgItem.Size = New System.Drawing.Size(12, 12)
        Me.imgItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.imgItem.TabIndex = 35
        Me.imgItem.TabStop = False
        '
        'lblMes_000
        '
        Me.lblMes_000.BackColor = System.Drawing.SystemColors.Control
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.ForeColor = System.Drawing.Color.Navy
        Me.lblMes_000.Location = New System.Drawing.Point(36, 80)
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(331, 21)
        Me.lblMes_000.TabIndex = 5
        Me.lblMes_000.Text = "請求書を作成します。"
        '
        'Line1
        '
        Me.Line1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(108, Byte), Integer), CType(CType(178, Byte), Integer))
        Me.Line1.Container = Me
        Me.Line1.Name = "Line1"
        Me.Line1.Name6 = "Line1"
        Me.Line1.ParentForm = Me
        Me.Line1.X1 = 11440.0!
        Me.Line1.X2 = 300.0!
        Me.Line1.Y1 = 3065.0!
        Me.Line1.Y2 = 3065.0!
        '
        'Label1_007
        '
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackColor = System.Drawing.SystemColors.Control
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.ForeColor = System.Drawing.Color.Black
        Me.Label1_007.Location = New System.Drawing.Point(728, 56)
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(34, 13)
        Me.Label1_007.TabIndex = 4
        Me.Label1_007.Text = "UK12"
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
        Me.Label1_006.Size = New System.Drawing.Size(24, 13)
        Me.Label1_006.TabIndex = 3
        Me.Label1_006.Text = "ID："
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
        Me.Label4.Size = New System.Drawing.Size(128, 16)
        Me.Label4.TabIndex = 2
        Me.Label4.Text = "【請求一覧照会】"
        '
        'Label1_010
        '
        Me.Label1_010.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label1_010.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_010.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1_010.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1_010.Location = New System.Drawing.Point(28, 213)
        Me.Label1_010.Name = "Label1_010"
        Me.Label1_010.Size = New System.Drawing.Size(128, 14)
        Me.Label1_010.TabIndex = 1
        Me.Label1_010.Text = "請求情報一覧"
        '
        'Line2
        '
        Me.Line2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(188, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Line2.BorderWidth = CType(2, Short)
        Me.Line2.Container = Me
        Me.Line2.Name = "Line2"
        Me.Line2.Name6 = "Line2"
        Me.Line2.ParentForm = Me
        Me.Line2.X1 = 11440.0!
        Me.Line2.X2 = 300.0!
        Me.Line2.Y1 = 3050.0!
        Me.Line2.Y2 = 3050.0!
        '
        'cmdSelectAll_Seikyu
        '
        Me.cmdSelectAll_Seikyu.Location = New System.Drawing.Point(30, 228)
        Me.cmdSelectAll_Seikyu.Name = "cmdSelectAll_Seikyu"
        Me.cmdSelectAll_Seikyu.Size = New System.Drawing.Size(90, 20)
        Me.cmdSelectAll_Seikyu.TabIndex = 4
        Me.cmdSelectAll_Seikyu.Text = "請求書全選択"
        Me.cmdSelectAll_Seikyu.UseVisualStyleBackColor = True
        '
        'cmdCancelAll_Seikyu
        '
        Me.cmdCancelAll_Seikyu.Location = New System.Drawing.Point(120, 228)
        Me.cmdCancelAll_Seikyu.Name = "cmdCancelAll_Seikyu"
        Me.cmdCancelAll_Seikyu.Size = New System.Drawing.Size(90, 20)
        Me.cmdCancelAll_Seikyu.TabIndex = 5
        Me.cmdCancelAll_Seikyu.Text = "請求書全解除"
        Me.cmdCancelAll_Seikyu.UseVisualStyleBackColor = True
        '
        'cmdCancelAll_Syosai
        '
        Me.cmdCancelAll_Syosai.Location = New System.Drawing.Point(308, 228)
        Me.cmdCancelAll_Syosai.Name = "cmdCancelAll_Syosai"
        Me.cmdCancelAll_Syosai.Size = New System.Drawing.Size(90, 20)
        Me.cmdCancelAll_Syosai.TabIndex = 7
        Me.cmdCancelAll_Syosai.Text = "詳細全解除"
        Me.cmdCancelAll_Syosai.UseVisualStyleBackColor = True
        '
        'cmdSelectAll_Syosai
        '
        Me.cmdSelectAll_Syosai.Location = New System.Drawing.Point(218, 228)
        Me.cmdSelectAll_Syosai.Name = "cmdSelectAll_Syosai"
        Me.cmdSelectAll_Syosai.Size = New System.Drawing.Size(90, 20)
        Me.cmdSelectAll_Syosai.TabIndex = 6
        Me.cmdSelectAll_Syosai.Text = "詳細全選択"
        Me.cmdSelectAll_Syosai.UseVisualStyleBackColor = True
        '
        'grdMain
        '
        Me.grdMain.AllowBigSelection = False
        Me.grdMain.AllowSelection = False
        Me.grdMain.AllowUserResizing = 1
        Me.grdMain.Appearance = 1
        Me.grdMain.BackColorAlternate = System.Drawing.SystemColors.Window
        Me.grdMain.BackColorFixed = System.Drawing.SystemColors.Control
        Me.grdMain.BackColorSel = System.Drawing.SystemColors.Highlight
        Me.grdMain.CellAlignment = 9
        Me.grdMain.CellChecked = 0
        Me.grdMain.CellForeColor = System.Drawing.SystemColors.WindowText
        Me.grdMain.Cols = 10
        Me.grdMain.ColumnInfo = "10,1,0,0,0,90,Columns:"
        Me.grdMain.ComboIndex = -1
        Me.grdMain.DataMode = 0
        Me.grdMain.Editable = 1
        Me.grdMain.EditMaxLength = CType(0, Long)
        Me.grdMain.EditOptions = CType((((((C1.Win.C1FlexGrid.EditFlags.AutoSearch Or C1.Win.C1FlexGrid.EditFlags.CycleOnDoubleClick) _
                    Or C1.Win.C1FlexGrid.EditFlags.MultiCheck) _
                    Or C1.Win.C1FlexGrid.EditFlags.UseNumericEditor) _
                    Or C1.Win.C1FlexGrid.EditFlags.DelayedCommit) _
                    Or C1.Win.C1FlexGrid.EditFlags.ExitOnLeftRightKeys), C1.Win.C1FlexGrid.EditFlags)
        Me.grdMain.EditSelStart = CType(0, Long)
        Me.grdMain.EditText = Nothing
        Me.grdMain.ExplorerBar = 1
        Me.grdMain.FillStyle = 0
        Me.grdMain.FixedCols = 1
        Me.grdMain.FixedRows = 1
        Me.grdMain.ForeColorSel = System.Drawing.SystemColors.HighlightText
        Me.grdMain.GridColor = System.Drawing.SystemColors.Control
        Me.grdMain.GridColorFixed = System.Drawing.SystemColors.ControlDark
        Me.grdMain.GridLines = 1
        Me.grdMain.GridLinesFixed = 1
        Me.grdMain.Height = 3600
        Me.grdMain.Left = 450
        Me.grdMain.Location = New System.Drawing.Point(30, 250)
        Me.grdMain.MergeCells = 0
        Me.grdMain.Name = "grdMain"
        Me.grdMain.Redraw = 1
        Me.grdMain.Rows = 50
        Me.grdMain.SelectionMode = 0
        Me.grdMain.ShowComboButton = False
        Me.grdMain.Size = New System.Drawing.Size(726, 240)
        Me.grdMain.StyleInfo = resources.GetString("grdMain.StyleInfo")
        Me.grdMain.TabBehavior = 0
        Me.grdMain.TabIndex = 8
        Me.grdMain.TabStop = False
        Me.grdMain.Tag = "DataMember=;"
        Me.grdMain.VirtualData = False
        Me.grdMain.Width = 10890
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
        Me.FgrdSum.Left = 450
        Me.FgrdSum.Location = New System.Drawing.Point(30, 499)
        Me.FgrdSum.MergeCells = 0
        Me.FgrdSum.Name = "FgrdSum"
        Me.FgrdSum.Redraw = 1
        Me.FgrdSum.Rows = 50
        Me.FgrdSum.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.FgrdSum.SelectionMode = 0
        Me.FgrdSum.ShowComboButton = False
        Me.FgrdSum.Size = New System.Drawing.Size(726, 19)
        Me.FgrdSum.StyleInfo = resources.GetString("FgrdSum.StyleInfo")
        Me.FgrdSum.TabBehavior = 0
        Me.FgrdSum.TabIndex = 66
        Me.FgrdSum.TabStop = False
        Me.FgrdSum.Tag = "DataMember=;"
        Me.FgrdSum.VirtualData = False
        Me.FgrdSum.Width = 10890
        '
        'frmUK12
        '
        Me.AcceptButton = Me.cmdSearch
        Me.BackColor = System.Drawing.Color.White
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedSingle
        Me.ClientSize = New System.Drawing.Size(792, 573)
        Me.Controls.Add(Me.FgrdSum)
        Me.Controls.Add(Me.cmdCancelAll_Syosai)
        Me.Controls.Add(Me.cmdSelectAll_Syosai)
        Me.Controls.Add(Me.cmdCancelAll_Seikyu)
        Me.Controls.Add(Me.cmdSelectAll_Seikyu)
        Me.Controls.Add(Me.lstDay)
        Me.Controls.Add(Me.grdMain)
        Me.Controls.Add(Me.imgLogo)
        Me.Controls.Add(Me.cmdHardCopy)
        Me.Controls.Add(Me.cmdSearch)
        Me.Controls.Add(Me.cmdReturn)
        Me.Controls.Add(Me.cmdSeikyuIchiran)
        Me.Controls.Add(Me.cmdSeikyusyo)
        Me.Controls.Add(Me.cboMonth)
        Me.Controls.Add(Me.cmdMeisai)
        Me.Controls.Add(Me.cboBill)
        Me.Controls.Add(Me.cmdKobetsu)
        Me.Controls.Add(Me.Label1_004)
        Me.Controls.Add(Me.Label1_002)
        Me.Controls.Add(Me.Label1_001)
        Me.Controls.Add(Me.Label1_003)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.lblPrintCnt)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblDataCnt)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.imgItem)
        Me.Controls.Add(Me.lblMes_000)
        Me.Controls.Add(Me.Label1_007)
        Me.Controls.Add(Me.Label1_006)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1_010)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(109, 84)
        Me.MaxButton = False
        Me.Name = "frmUK12"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "売掛管理 - 請求一覧照会"
        CType(Me.imgLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.imgLogo.ResumeLayout(False)
        CType(Me.imgItem, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Line2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdMain, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FgrdSum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cmdCancelAll_Seikyu As System.Windows.Forms.Button
    Friend WithEvents cmdSelectAll_Seikyu As System.Windows.Forms.Button
    Friend WithEvents cmdCancelAll_Syosai As System.Windows.Forms.Button
    Friend WithEvents cmdSelectAll_Syosai As System.Windows.Forms.Button
    Public WithEvents FgrdSum As hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd

#End Region


End Class
