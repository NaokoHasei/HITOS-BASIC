Imports hitoscom.C1FlexGrid.OvrFlxGrd

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmKJ03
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
        Me.lblMes = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(lblMes_000)
        Me.Label1 = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)(Label1_006, Label1_007)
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

    Public lblMes As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    Public Label1 As CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6Label)
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer
    Public WithEvents grdKJ03 As OvrFlxGrd
    Public WithEvents imgHonda As CodeArchitects.VB6Library.VB6PictureBox
    Public WithEvents cmdClose As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdDelet As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdKJ02 As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents cmdHardCpy As CodeArchitects.VB6Library.VB6SSCommand
    Public WithEvents lblMes_000 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents imgPoint As CodeArchitects.VB6Library.VB6Image
    Public WithEvents Label4 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_006 As CodeArchitects.VB6Library.VB6Label
    Public WithEvents Label1_007 As CodeArchitects.VB6Library.VB6Label

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(frmKJ03))
        Me.grdKJ03 = New OvrFlxGrd()
        Me.imgHonda = New CodeArchitects.VB6Library.VB6PictureBox()
        Me.cmdClose = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdDelet = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdKJ02 = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.cmdHardCpy = New CodeArchitects.VB6Library.VB6SSCommand()
        Me.lblMes_000 = New CodeArchitects.VB6Library.VB6Label()
        Me.imgPoint = New CodeArchitects.VB6Library.VB6Image()
        Me.Label4 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_006 = New CodeArchitects.VB6Library.VB6Label()
        Me.Label1_007 = New CodeArchitects.VB6Library.VB6Label()
        CType(Me.grdKJ03, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        ' grdKJ03
        '
        Me.grdKJ03.Name = "grdKJ03"
        Me.grdKJ03.Size = New System.Drawing.Size(683, 405)
        Me.grdKJ03.Location = New System.Drawing.Point(54, 100)
        Me.grdKJ03.TabIndex = 0
        Me.grdKJ03.Tag = "DataMember=;"
        'Me.grdKJ03.OcxState = CType(resources.GetObject("grdKJ03.OcxState"), System.Windows.Forms.AxHost.State)
        '
        ' imgHonda
        '
        Me.imgHonda.Name = "imgHonda"
        Me.imgHonda.Size = New System.Drawing.Size(800, 50)
        Me.imgHonda.Location = New System.Drawing.Point(0, 0)
        Me.imgHonda.BackColor = SystemColors.Window
        Me.imgHonda.BorderStyle = CodeArchitects.VB6Library.VB6BorderStyleConstants.None
        Me.imgHonda.TabIndex = 4
        Me.imgHonda.TabStop = False
        Me.imgHonda.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgHonda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.imgHonda.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        '
        ' cmdClose
        '
        Me.cmdClose.Name = "cmdClose"
        Me.cmdClose.Size = New System.Drawing.Size(76, 38)
        Me.cmdClose.Location = New System.Drawing.Point(696, 528)
        Me.cmdClose.TabIndex = 3
        Me.cmdClose.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdClose.BackColor = SystemColors.Control
        Me.cmdClose.ForeColor = SystemColors.ControlText
        '
        ' cmdDelet
        '
        Me.cmdDelet.Name = "cmdDelet"
        Me.cmdDelet.Size = New System.Drawing.Size(76, 38)
        Me.cmdDelet.Location = New System.Drawing.Point(356, 528)
        Me.cmdDelet.TabIndex = 2
        Me.cmdDelet.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdDelet.BackColor = SystemColors.Control
        Me.cmdDelet.ForeColor = SystemColors.ControlText
        '
        ' cmdKJ02
        '
        Me.cmdKJ02.Name = "cmdKJ02"
        Me.cmdKJ02.Size = New System.Drawing.Size(76, 38)
        Me.cmdKJ02.Location = New System.Drawing.Point(272, 528)
        Me.AcceptButton = Me.cmdKJ02
        Me.cmdKJ02.TabIndex = 1
        Me.cmdKJ02.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdKJ02.BackColor = SystemColors.Control
        Me.cmdKJ02.ForeColor = SystemColors.ControlText
        '
        ' cmdHardCpy
        '
        Me.cmdHardCpy.Name = "cmdHardCpy"
        Me.cmdHardCpy.Size = New System.Drawing.Size(22, 22)
        Me.cmdHardCpy.Location = New System.Drawing.Point(767, 50)
        Me.cmdHardCpy.TabIndex = 5
        Me.cmdHardCpy.TabStop = False
        Me.cmdHardCpy.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdHardCpy.BackColor = SystemColors.Control
        Me.cmdHardCpy.ForeColor = SystemColors.ControlText
        '
        ' lblMes_000
        '
        Me.lblMes_000.Name = "lblMes_000"
        Me.lblMes_000.Size = New System.Drawing.Size(289, 21)
        Me.lblMes_000.Location = New System.Drawing.Point(32, 78)
        Me.lblMes_000.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.lblMes_000.Caption = "検索パターンを選択してください。"
        Me.lblMes_000.ForeColor = FromOleColor6(CInt(&H800000))
        Me.lblMes_000.TabIndex = 9
        Me.lblMes_000.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblMes_000.AutoSize = False
        Me.lblMes_000.BackColor = SystemColors.Control
        '
        ' imgPoint
        '
        Me.imgPoint.Name = "imgPoint"
        Me.imgPoint.Size = New System.Drawing.Size(12, 12)
        Me.imgPoint.Location = New System.Drawing.Point(12, 80)
        Me.imgPoint.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.imgPoint.Stretch = False
        '
        ' Label4
        '
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(147, 16)
        Me.Label4.Location = New System.Drawing.Point(8, 57)
        Me.Label4.AutoSize = True
        Me.Label4.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label4.Caption = "【検索パターン呼出】"
        Me.Label4.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label4.TabIndex = 8
        Me.Label4.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.BackColor = SystemColors.Control
        '
        ' Label1_006
        '
        Me.Label1_006.Name = "Label1_006"
        Me.Label1_006.Size = New System.Drawing.Size(21, 12)
        Me.Label1_006.Location = New System.Drawing.Point(708, 55)
        Me.Label1_006.AutoSize = True
        Me.Label1_006.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_006.Caption = "ID："
        Me.Label1_006.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_006.TabIndex = 6
        Me.Label1_006.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_006.BackColor = SystemColors.Control
        '
        ' Label1_007
        '
        Me.Label1_007.Name = "Label1_007"
        Me.Label1_007.Size = New System.Drawing.Size(26, 12)
        Me.Label1_007.Location = New System.Drawing.Point(728, 55)
        Me.Label1_007.AutoSize = True
        Me.Label1_007.BackStyle = CodeArchitects.VB6Library.VB6BackStyleConstants.Transparent
        Me.Label1_007.Caption = "KJ03"
        Me.Label1_007.ForeColor = FromOleColor6(CInt(&H0))
        Me.Label1_007.TabIndex = 7
        Me.Label1_007.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1_007.BackColor = SystemColors.Control
        '
        ' frmKJ03
        '
        Me.Name = "frmKJ03"
        Me.BackColor = FromOleColor6(CInt(&HFFFFFF))
        Me.BorderStyle = CodeArchitects.VB6Library.VBRUN.FormBorderStyleConstants.vbFixedDouble
        Me.Caption = "お客様情報検索 - 検索パターン呼出"
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaxButton = False
        Me.MinButton = False
        Me.ShowInTaskbar = False
        Me.StartUpPosition = CodeArchitects.VB6Library.VBRUN.StartUpPositionConstants.vbStartUpScreen
        Me.Location = New System.Drawing.Point(4, 23)
        Me.ClientSize = New System.Drawing.Size(792, 573)

        Me.Controls.Add(grdKJ03)
        Me.Controls.Add(imgHonda)
        Me.Controls.Add(cmdClose)
        Me.Controls.Add(cmdDelet)
        Me.Controls.Add(cmdKJ02)
        Me.Controls.Add(cmdHardCpy)
        Me.Controls.Add(lblMes_000)
        Me.Controls.Add(imgPoint)
        Me.Controls.Add(Label4)
        Me.Controls.Add(Label1_006)
        Me.Controls.Add(Label1_007)
        CType(Me.grdKJ03, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgHonda, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgPoint, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

#End Region


End Class
