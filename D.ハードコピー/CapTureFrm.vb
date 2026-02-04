' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class CapTureFrm

    '構造体の定義
    Public Const OSVESIONINFO_LEN As Integer = 148
    <System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)> _
    Friend Structure OSVERSIONINFO
        Implements ICloneable

        Public dwOSVersionInfoSize As Integer 'この構造体のサイズ
        Public dwMajorVersion As Integer 'メジャーバージョン
        Public dwMinorVersion As Integer 'マイナーバージョン
        Public dwBuildNumber As Integer 'ビルド番号
        Public dwPlatformId As Integer 'OS名の定義番号
        ' MODIFIED sugisawa for fixed string
        'Public szCSDVersion As VB6FixedString 'OSに関する説明
        <System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValTStr, SizeConst:=128)> _
        Public szCSDVersion As String


#Region "Initialization"

        Public Sub New(ByVal dummyArg As Boolean)
            InitializeUDT()
        End Sub

        Public Sub InitializeUDT()
            szCSDVersion = New VB6FixedString(128)
        End Sub

#End Region

#Region "Clone methods"

        Public Function Clone() As OSVERSIONINFO
            Dim copy As OSVERSIONINFO = Me
            'copy.szCSDVersion.Value = szCSDVersion.Value
            copy.szCSDVersion = szCSDVersion
            Return copy
        End Function

        Private Function Clone_() As Object Implements System.ICloneable.Clone
            Return Me.Clone()
        End Function

#End Region

    End Structure

    'APIの宣言
    Private Declare Function GetVersionEx Lib "kernel32" Alias "GetVersionExA" (ByRef lpVersionInformation As CapTureFrm.OSVersionInfo) As Integer

    'OS名の定義
    Private Const VER_PLATFORM_WIN32s As Integer = 0&
    '未定義
    Private Const VER_PLATFORM_WIN32_WINDOWS As Integer = 1&
    'WINDOWS95
    Private Const VER_PLATFORM_WIN32_NT As Integer = 2&
    ' MODIFIED sugisawa 
    Private Const NOTIFYICONDATA_V2_SIZE As Short = 488
    'WINDOWSNT
    <System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)> _
    Friend Structure NOTIFYICONDATA
        Implements ICloneable

        Public cbSize As Integer
        Public hwnd As Integer
        Public uID As Integer
        Public uFlags As Integer
        Public uCallbackMessage As Integer
        Public hIcon As Integer
        ' MODIFIED sugisawa for fixed string
        'Public szTip As VB6FixedString
        <System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValTStr, SizeConst:=128)> _
        Public szTip As String

#Region "Initialization"

        Public Sub New(ByVal dummyArg As Boolean)
            InitializeUDT()
        End Sub

        Public Sub InitializeUDT()
            szTip = New VB6FixedString(64)
        End Sub

#End Region

#Region "Clone methods"

        Public Function Clone() As NOTIFYICONDATA
            Dim copy As NOTIFYICONDATA = Me
            ' MODIFIED sugisawa 
            'copy.szTip.Value = szTip.Value
            copy.szTip = szTip
            Return copy
        End Function

        Private Function Clone_() As Object Implements System.ICloneable.Clone
            Return Me.Clone()
        End Function

#End Region

    End Structure

    Private pnid As New CapTureFrm.NOTIFYICONDATA(True)
    Private Const NIM_ADD As Short = &H0S
    Private Const NIM_DELETE As Short = &H2S
    Private Const NIF_MESSAGE As Short = &H1S
    Private Const NIF_ICON As Short = &H2S
    Private Const NIF_TIP As Short = &H4S
    Private Const WM_MOUSEMOVE As Short = &H200S
    Private Const WM_RBUTTONDOWN As Short = &H204S
    Private Const WM_LBUTTONDOWN As Short = &H201S
    Private Const VK_SNAPSHOT As Short = &H2CS
    Private Const myMessage As String = "ハードコピー:Clickで印刷 右Clickで終了"

    Private Declare Function Shell_NotifyIcon Lib "shell32.dll" Alias "Shell_NotifyIconA" (ByVal dwMessage As Integer, ByRef lpData As CapTureFrm.NOTIFYICONDATA) As Integer
    Private Declare Sub keybd_event Lib "user32.dll" (ByVal bVk As Byte, ByVal bScan As Byte, ByVal dwFlags As Integer, ByVal dwExtraInfo As Integer)
    Private Declare Function GetAsyncKeyState Lib "user32" (ByVal vKey As Integer) As Short
    Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
    Public OS_TYPE As Byte
    Private Sub Form_Load() Handles MyBase.Load
        On Error Resume Next

        If App6.PrevInstance = True Then
            ApplicationExit6() : End
        End If
        Dim OsVerInfo As New CapTureFrm.OSVersionInfo(True)
        Dim msg As String = ""
        Dim MaVer As Integer
        Dim MiVer As Integer
        Dim BNum As Integer

        '関数を呼び出す前に引数の構造体のサイズを格納しなくてはいけない
        ' MODIFIED sugisawa set literal fixed size.
        'OsVerInfo.dwOSVersionInfoSize = Len6(OsVerInfo)
        OsVerInfo.dwOSVersionInfoSize = OSVESIONINFO_LEN
        If GetVersionEx(OsVerInfo) = 0 Then Exit Sub
        MaVer = OsVerInfo.dwMajorVersion
        MiVer = OsVerInfo.dwMinorVersion

        Select Case OsVerInfo.dwPlatformId
            Case 0%
                OS_TYPE = CByte(1)
            Case 1%
                'Windows 95 - 上位2バイトがメジャーバージョン(上位1バイト）
                'とマイナーバージョン (下位1バイト)
                '下位2バイトにビルド番号(1000 > の時 Windows 95 OSR 2 以降)
                BNum = OsVerInfo.dwBuildNumber Mod CInt((2% ^ 16%))
                OS_TYPE = CByte(1)
            Case 2%
                'Windows NT - ビルド番号
                BNum = OsVerInfo.dwBuildNumber
                OS_TYPE = CByte(0)
        End Select
        Call sTaskTraySet(Me, myMessage, True)
        ' MODIFIED sugisawa
        Me.Visible = False

    End Sub

    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        Call sTaskTraySet(Me, "", False)
        ApplicationExit6() : End
    End Sub

    Private Sub menEnd_Click() Handles menEnd.Click
        On Error Resume Next

        Unload6(Me)

    End Sub

    Private Sub menPrint_Click()
        On Error Resume Next
        DoEvents6()
        Call Capture_Print()

    End Sub

    Private Sub menclose_Click() Handles menClose.Click
        On Error Resume Next
        DoEvents6()
    End Sub

    ' MODIFIED sugisawa use to .net Printing Sequence start
    Private WithEvents PrintHC As New System.Drawing.Printing.PrintDocument()
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintHC.PrintPage
        Dim imgRect As Rectangle
        Dim prtRect As Rectangle = e.PageBounds
        Dim xrate As Double = 0.0F
        Dim yrate As Double = 0.0F

        imgRect.X = 0
        imgRect.Y = 0
        imgRect.Width = Picture1.Width
        imgRect.Height = Picture1.Height
        '用紙にFitさせる
        xrate = (CDbl(prtRect.Width) / CDbl(imgRect.Width))
        yrate = (CDbl(prtRect.Height) / CDbl(imgRect.Height))
        If xrate < yrate Then
            prtRect.Width = (CDbl(imgRect.Width) * xrate)
            prtRect.Height = (CDbl(imgRect.Height) * xrate)
        Else
            prtRect.Width = (CDbl(imgRect.Width) * yrate)
            prtRect.Height = (CDbl(imgRect.Height) * yrate)
        End If
        e.Graphics.DrawImage(Picture1.Image, prtRect)
        e.HasMorePages = False
    End Sub
    Private Sub sPrint()
        Dim papersize As System.Drawing.Printing.PaperSize

        Picture1.ScaleMode = VBRUN.ScaleModeConstants.vbTwips
        ' A4 用紙指定
        For Each papersize In PrintHC.PrinterSettings.PaperSizes
            If papersize.PaperName Like "*A4*" Then
                PrintHC.DefaultPageSettings.PaperSize = papersize
                PrintHC.DefaultPageSettings.Landscape = True
                Exit For
            End If
        Next
        PrintHC.DocumentName = "Hard Copy"
        PrintHC.Print()
    End Sub
    ' MODIFIED sugisawa use to .net printing sequence end

    Private Sub Form_MouseMove(ByRef Button As Short, ByRef Shift As Short, ByRef x As Single, ByRef y As Single) Handles MyBase.MouseMove
        On Error Resume Next
        Dim lParam As Integer
        If Me.ScaleMode = VBRUN.ScaleModeConstants.vbPixels Then
            lParam = x
        Else
            lParam = x \ Screen6.TwipsPerPixelX
        End If
        If lParam = WM_RBUTTONDOWN Then
            Me.PopupMenu(MyPopMe)
        End If
        If lParam = WM_LBUTTONDOWN Then
            Call Capture_Print()
        End If
    End Sub

    Private Sub sTaskTraySet(ByRef myForm As VB6Form, ByRef myMsg As String, ByRef TraySet As Boolean)
        On Error Resume Next
        Dim lngResult As Integer
        With pnid
            ' MODIFIED sugisawa set literal fixed size.
            .cbSize = NOTIFYICONDATA_V2_SIZE
            '.cbSize = Len6(pnid)
            .hwnd = myForm.hWnd
            .uID = 0
            .uFlags = NIF_MESSAGE Or NIF_ICON Or NIF_TIP
            .uCallbackMessage = WM_MOUSEMOVE
            .hIcon = myForm.Icon.Handle
            ' MODIFIED sugisawa
            '.szTip.Value = myMsg & ControlChars.NullChar
            .szTip = myMsg & ControlChars.NullChar
        End With
        If TraySet = True Then
            lngResult = Shell_NotifyIcon(NIM_ADD, pnid)
        Else
            lngResult = Shell_NotifyIcon(NIM_DELETE, pnid)
        End If
    End Sub

    Private Sub Capture_Print()
        On Error Resume Next
        Dim Wk_Ret As Short
        Clipboard6.Clear()
        Picture1.Cls()
        Call keybd_event(VK_SNAPSHOT, OS_TYPE, 0, 0)
        DoEvents6()
        Picture1.Picture = Clipboard6.GetData()
        DoEvents6()
        Call sPrint()

    End Sub

End Class
