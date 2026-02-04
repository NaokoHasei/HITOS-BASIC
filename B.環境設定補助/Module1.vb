' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module Module1

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		' UPGRADE_INFO (#05B1): The 'vbinfomation' variable wasn't declared explicitly.
		Dim wk_Password As String = CStr(Format6(Now, "YYYYMMDD"))
		Dim ret As Integer
		
		wk_Password = ((CShort(Mid(wk_Password, 1, 1)) * 8) / 10) * 10 & ((CShort(Mid(wk_Password, 7, 1)) * 7) / 10) * 10 & ((CShort(Mid(wk_Password, 5, 1)) * 6) / 10) * 10 & ((CShort(Mid(wk_Password, 3, 1)) * 5) / 10) * 10 & ((CShort(Mid(wk_Password, 2, 1)) * 4) / 10) * 10 & ((CShort(Mid(wk_Password, 4, 1)) * 3) / 10) * 10 & ((CShort(Mid(wk_Password, 6, 1)) * 2) / 10) * 10 & ((CShort(Mid(wk_Password, 8, 1)) * 1) / 10) * 10
		
		ret = MsgBox6("本日のパスワードは以下の通りです" & ControlChars.CrLf & ControlChars.CrLf & "      " & wk_Password & ControlChars.CrLf & ControlChars.CrLf & "使用方法は次の通りです。" & ControlChars.CrLf & ControlChars.CrLf & "C:\Program Files\HITOS\hitosset.exe [パスワード]", vbinfomation + MsgBoxStyle.DefaultButton1, "HITOS設定クリアパスワード取得")
		ApplicationExit6(): End
	End Sub

End Module
