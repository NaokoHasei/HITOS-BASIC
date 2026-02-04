' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitoscom.HCP")> _ 
<VB6Object("hitoscom.HCP")> _
Public Class HCP

	'--------------------------------------
	'概要
	'   ハードコピークラス
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   再利用として取り込み
	'--------------------------------------
	
	Private Const RASTERCAPS As Integer = 38
	Private Const RC_PALETTE As Integer = &H100I
	Private Const SIZEPALETTE As Integer = 104
	
	Friend Structure PALETTEENTRY
	
		Public peRed As Byte
		Public peGreen As Byte
		Public peBlue As Byte
		Public peFlags As Byte
	End Structure

	Friend Structure LOGPALETTE
		Implements ICloneable
	
		Public palVersion As Short
		Public palNumEntries As Short
		<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=256)> _
		Public palPalEntry() As HCP.PALETTEENTRY 'Enough for 256 colors
	
	#Region "Initialization"

		Public Sub New(ByVal dummyArg As Boolean)
			InitializeUDT()
		End Sub
	
		Public Sub InitializeUDT()
			ReDim palPalEntry(255)
		End Sub
	
	#End Region

	#Region "Clone methods"
	
		Public Function Clone() As LOGPALETTE
			Const DeepCloning As Boolean = False
			Dim copy As LOGPALETTE = Me
			copy.palPalEntry = CloneArray6(palPalEntry, DeepCloning)
			Return copy
		End Function
	
		Private Function Clone_() As Object Implements System.ICloneable.Clone
			Return Me.Clone()
		End Function
	
	#End Region
	
	End Structure

	Friend Structure GUID
		Implements ICloneable
	
		Public Data1 As Integer
		Public Data2 As Short
		Public Data3 As Short
		<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=8, ArraySubType:=System.Runtime.InteropServices.UnmanagedType.U1)> _
		Public Data4() As Byte
	
	#Region "Initialization"

		Public Sub New(ByVal dummyArg As Boolean)
			InitializeUDT()
		End Sub
	
		Public Sub InitializeUDT()
			ReDim Data4(7)
		End Sub
	
	#End Region

	#Region "Clone methods"
	
		Public Function Clone() As GUID
			Const DeepCloning As Boolean = False
			Dim copy As GUID = Me
			copy.Data4 = CloneArray6(Data4, DeepCloning)
			Return copy
		End Function
	
		Private Function Clone_() As Object Implements System.ICloneable.Clone
			Return Me.Clone()
		End Function
	
	#End Region
	
	End Structure

	Friend Structure RECT
	
		Public Left As Integer
		Public Top As Integer
		Public Right As Integer
		Public Bottom As Integer
	End Structure

	Friend Structure PicBmp
	
		Public Size As Integer
		Public Type As Integer
		Public hBmp As Integer
		Public hPal As Integer
		Public Reserved As Integer
	End Structure

	Private Declare Function CreateCompatibleDC Lib "GDI32" (ByVal hDC As Integer) As Integer
	Private Declare Function CreateCompatibleBitmap Lib "GDI32" (ByVal hDC As Integer, ByVal nWidth As Integer, ByVal nHeight As Integer) As Integer
	Private Declare Function GetDeviceCaps Lib "GDI32" (ByVal hDC As Integer, ByVal iCapabilitiy As Integer) As Integer
	Private Declare Function GetSystemPaletteEntries Lib "GDI32" (ByVal hDC As Integer, ByVal wStartIndex As Integer, ByVal wNumEntries As Integer, ByRef lpPaletteEntries As HCP.PALETTEENTRY) As Integer
	Private Declare Function CreatePalette Lib "GDI32" (ByRef lpLogPalette As HCP.LOGPALETTE) As Integer
	Private Declare Function SelectObject Lib "GDI32" (ByVal hDC As Integer, ByVal hObject As Integer) As Integer
	Private Declare Function BitBlt Lib "GDI32" (ByVal hDCDest As Integer, ByVal XDest As Integer, ByVal YDest As Integer, ByVal nWidth As Integer, ByVal nHeight As Integer, ByVal hDCSrc As Integer, ByVal XSrc As Integer, ByVal YSrc As Integer, ByVal dwRop As Integer) As Integer
	Private Declare Function DeleteDC Lib "GDI32" (ByVal hDC As Integer) As Integer
	Private Declare Function GetForegroundWindow Lib "USER32" () As Integer
	Private Declare Function SelectPalette Lib "GDI32" (ByVal hDC As Integer, ByVal hPalette As Integer, ByVal bForceBackground As Integer) As Integer
	Private Declare Function RealizePalette Lib "GDI32" (ByVal hDC As Integer) As Integer
	Private Declare Function GetWindowDC Lib "USER32" (ByVal hWnd As Integer) As Integer
	Private Declare Function GetDC Lib "USER32" (ByVal hWnd As Integer) As Integer
	Private Declare Function GetWindowRect Lib "USER32" (ByVal hWnd As Integer, ByRef lpRect As HCP.RECT) As Integer
	Private Declare Function ReleaseDC Lib "USER32" (ByVal hWnd As Integer, ByVal hDC As Integer) As Integer
	Private Declare Function GetDesktopWindow Lib "USER32" () As Integer
	Private Declare Function OleCreatePictureIndirect Lib "olepro32.dll" (ByRef PicDesc As HCP.PicBmp, ByRef RefIID As HCP.GUID, ByVal fPictureOwnsHandle As Integer, ByRef IPic As Image) As Integer

    ' MODIFIED sugisawa use to .net Printing Sequence start
    Private WithEvents PrintHC As New System.Drawing.Printing.PrintDocument()
    Private Sub PrintPictureToFitPage_dotnet()
        Dim papersize As System.Drawing.Printing.PaperSize
        ' A4 用紙指定
        For Each papersize In PrintHC.PrinterSettings.PaperSizes
            If papersize.PaperName Like "*A4*" Then
                PrintHC.DefaultPageSettings.PaperSize = papersize
                PrintHC.DefaultPageSettings.Landscape = True
                Exit For
            End If
        Next
        PrintHC.DocumentName = "Hard Copy(Common)"
        PrintHC.Print()
    End Sub
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintHC.PrintPage
        Dim imgRect As Rectangle
        Dim prtRect As Rectangle = e.PageBounds
        Dim xrate As Double = 0.0F
        Dim yrate As Double = 0.0F

        imgRect.X = 0
        imgRect.Y = 0
        imgRect.Width = HiddenForm.Picture1.Width
        imgRect.Height = HiddenForm.Picture1.Height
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
        e.Graphics.DrawImage(HiddenForm.Picture1.Image, prtRect)
        e.HasMorePages = False
    End Sub


    '--------------------------------------
    '概要
    '   画面をキャプチャーし、印刷する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 絵
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------
    Public Function CaptureActiveWindow() As Image

        On Error Resume Next

        Dim hWndActive As Integer = GetForegroundWindow()
        Dim r As Integer
        Dim RectActive As HCP.RECT

        r = GetWindowRect(hWndActive, RectActive)
        HiddenForm.Picture1.Picture = CaptureWindow(hWndActive, False, 0, 0, RectActive.Right - RectActive.Left, RectActive.Bottom - RectActive.Top)

        ' MODIFIED sugisawa use .net Printing
        'PrintPictureToFitPage(Printer6, ByVal6(HiddenForm.Picture1.Picture))
        'Printer6.EndDoc()
        PrintPictureToFitPage_dotnet()

    End Function
    ' MODIFIED sugisawa use to .net Printing Sequence end

    '--------------------------------------
    '概要
    '   画面をキャプチャーする
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 絵
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------
    Private Function CaptureWindow(ByVal hWndSrc As Integer, ByVal Client As Boolean, ByVal LeftSrc As Integer, ByVal TopSrc As Integer, ByVal WidthSrc As Integer, ByVal HeightSrc As Integer) As Image

        Dim hDCMemory As Integer
        Dim hBmp As Integer
        Dim hBmpPrev As Integer
        Dim r As Integer
        Dim hDCSrc As Integer
        Dim hPal As Integer
        Dim hPalPrev As Integer
        Dim RasterCapsScrn As Integer
        Dim HasPaletteScrn As Integer
        Dim PaletteSizeScrn As Integer
        Dim LogPal As New HCP.LOGPALETTE(True)

        If Client Then
            hDCSrc = GetDC(hWndSrc)
        Else
            hDCSrc = GetWindowDC(hWndSrc)
        End If

        hDCMemory = CreateCompatibleDC(hDCSrc)
        hBmp = CreateCompatibleBitmap(hDCSrc, WidthSrc, HeightSrc)
        hBmpPrev = SelectObject(hDCMemory, hBmp)
        RasterCapsScrn = GetDeviceCaps(hDCSrc, RASTERCAPS)
        HasPaletteScrn = RasterCapsScrn And RC_PALETTE
        PaletteSizeScrn = GetDeviceCaps(hDCSrc, SIZEPALETTE)
        If HasPaletteScrn And (PaletteSizeScrn = 256) Then
            LogPal.palVersion = &H300
            LogPal.palNumEntries = 256
            r = GetSystemPaletteEntries(hDCSrc, 0, 256, LogPal.palPalEntry(0))
            hPal = CreatePalette(LogPal)
            hPalPrev = SelectPalette(hDCMemory, hPal, 0)
            r = RealizePalette(hDCMemory)
        End If
        r = BitBlt(hDCMemory, 0, 0, WidthSrc, HeightSrc, hDCSrc, LeftSrc, TopSrc, VBRUN.RasterOpConstants.vbSrcCopy)
        hBmp = SelectObject(hDCMemory, hBmpPrev)
        If HasPaletteScrn And (PaletteSizeScrn = 256) Then
            hPal = SelectPalette(hDCMemory, hPalPrev, 0)
        End If
        r = DeleteDC(hDCMemory)
        r = ReleaseDC(hWndSrc, hDCSrc)
        ' MODIFIED sugisawa Image.FromHBitmap
        'Return CreateBitmapPicture(hBmp, hPal)
        Return System.Drawing.Image.FromHbitmap(hBmp)

    End Function

    '--------------------------------------
    '概要
    '   ビットマップを作成する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 絵
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------
    Private Function CreateBitmapPicture(ByVal hBmp As Integer, ByVal hPal As Integer) As Image

        Dim r As Integer
        Dim Pic As HCP.PicBmp
        Dim IPic As Image
        Dim IID_IDispatch As New HCP.GUID(True)

        With IID_IDispatch
            .Data1 = &H20400
            .Data4(0) = &HC0
            .Data4(7) = &H46
        End With

        With Pic
            .Size = Len6(Pic)
            .Type = VBRUN.PictureTypeConstants.vbPicTypeBitmap
            .hBmp = hBmp
            .hPal = hPal
        End With

        r = OleCreatePictureIndirect(Pic, IID_IDispatch, 1, IPic)

        Return IPic

    End Function

    '--------------------------------------
    '概要
    '   印刷する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 絵
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------
    Private Sub PrintPictureToFitPage(ByRef Prn As VB6Printer, ByRef Pic As Image)

        Const vbHiMetric As Short = 8

        Dim PicRatio As Double
        Dim PrnWidth As Double
        Dim PrnHeight As Double
        Dim PrnRatio As Double
        Dim PrnPicWidth As Double
        Dim PrnPicHeight As Double

        If Pic.Height >= Pic.Width Then
            Prn.Orientation = VBRUN.PrinterObjectConstants.vbPRORPortrait
        Else
            Prn.Orientation = VBRUN.PrinterObjectConstants.vbPRORLandscape
        End If

        PicRatio = Pic.Width / Pic.Height

        PrnWidth = Prn.ScaleX(Prn.ScaleWidth, Prn.ScaleMode, vbHiMetric)
        PrnHeight = Prn.ScaleY(Prn.ScaleHeight, Prn.ScaleMode, vbHiMetric)
        PrnRatio = PrnWidth / PrnHeight

        If PicRatio >= PrnRatio Then
            PrnPicWidth = Prn.ScaleX(PrnWidth, vbHiMetric, Prn.ScaleMode)
            PrnPicHeight = Prn.ScaleY(PrnWidth / PicRatio, vbHiMetric, Prn.ScaleMode)
        Else
            PrnPicHeight = Prn.ScaleY(PrnHeight, vbHiMetric, Prn.ScaleMode)
            PrnPicWidth = Prn.ScaleX(PrnHeight * PicRatio, vbHiMetric, Prn.ScaleMode)
        End If
        Prn.PaintPicture(Pic, 0, 0, PrnPicWidth, PrnPicHeight)

    End Sub

#Region "Constructor"

    'A public default constructor
    Public Sub New()
        ' Add initialization code here
    End Sub

#End Region

#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Shared Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

End Class
