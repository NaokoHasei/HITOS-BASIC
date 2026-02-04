' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module Module1

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		Dim Y As String = "" 'システム日付の年
		Dim M As String = "" 'システム日付の月
		Dim D As String = "" 'システム日付の日
		Dim YMD As String = Format6(Today, "YYYYMMDD") 'システム日付の年月日
		Dim wk_Password As String = ""
		Dim ret As Integer
		
		'年月日を取得する
		'システム日付の年を取得
		Y = Mid(YMD, 1, 4)
		'システム日付の月を取得
		M = Mid(YMD, 5, 2)
		'システム日付の日を取得
		D = Mid(YMD, 7, 2)
		
		'一時パスワードを計算
		wk_Password = VB.Right(Format6((CDbl(YMD) * CDbl(Y) * CDbl(M) * (CDbl(CShort(D) Mod 10) + 1) * 319), "############0"), 8)

		ret = MsgBox6("本日のパスワードは以下の通りです" & ControlChars.CrLf & ControlChars.CrLf & "　　　" & wk_Password & ControlChars.CrLf, MsgBoxStyle.Information + MsgBoxStyle.DefaultButton1, "HITOS OneDayPassword発行")
		ApplicationExit6(): End
	End Sub

End Module
