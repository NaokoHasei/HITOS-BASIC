' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports System.Reflection

Friend Module modMain

    Public ZZ00_com As Object 'HITOS共通関数オブジェクト


	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

    <STAThread()> _
       Public Sub Main()

        Dim strPrevInstance As String = "" '二重起動メッセージ
        Dim asmCom As Assembly

        On Error Resume Next

        '2015/09/30 yukuta start
        '共通関数オープン
        asmCom = Assembly.LoadFrom("hitoscom.dll")
        ZZ00_com = asmCom.CreateInstance("hitoscom.Common")
        '2015/09/30 yukuta end

        '2重起動チェック
        If App6.PrevInstance = True Then
            strPrevInstance = "アプリケーションはすでに起動しています。"
            MsgBox6(strPrevInstance, MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
            Exit Sub
        End If

        Load6(frmMain)
        DoEvents6()

    End Sub

End Module
