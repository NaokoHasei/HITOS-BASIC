' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'--------------------------------------
'概要
'   メニュー業務用定義モジュール
'担当者
'   太田知克
'履歴
'   2001/9/12   新規作成
'--------------------------------------

'ファイル情報構造体
Friend Structure VS_FIXEDFILEINFO

	Public dwSignature As Integer
	Public dwStrucVersionl As Short
	Public dwStrucVersionh As Short
	Public dwFileVersionMSl As Short
	Public dwFileVersionMSh As Short
	Public dwFileVersionLSl As Short
	Public dwFileVersionLSh As Short
	Public dwProductVersionMSl As Short
	Public dwProductVersionMSh As Short
	Public dwProductVersionLSl As Short
	Public dwProductVersionLSh As Short
	Public dwFileFlagsMask As Integer
	Public dwFileFlags As Integer
	Public dwFileOS As Integer
	Public dwFileType As Integer
	Public dwFileSubtype As Integer
	Public dwFileDateMS As Integer
	Public dwFileDateLS As Integer
End Structure

Friend Module modZZ00_comdefine

	'ファイルバージョン情報取得ＡＰＩ
	' IGNORED: Declare Function GetFileVersionInfo Lib "Version.dll" Alias "GetFileVersionInfoA" (  ByVal lptstrFilename As String,  ByVal dwHandle As Long,  ByVal dwLen As Long,  lpData As Any) As Long
	Declare Function GetFileVersionInfo Lib "Version.dll" Alias "GetFileVersionInfoA" (ByVal lptstrFilename As String, ByVal dwHandle As Integer, ByVal dwLen As Integer, ByRef lpData As Byte) As Integer
	
	'ファイルバージョン情報サイズ取得ＡＰＩ
	Declare Function GetFileVersionInfoSize Lib "Version.dll" Alias "GetFileVersionInfoSizeA" (ByVal lptstrFilename As String, ByRef lpdwHandle As Integer) As Integer
	
	'ファイルバージョン情報取得ＡＰＩ
	' IGNORED: Declare Function VerQueryValue Lib "Version.dll" Alias "VerQueryValueA" (  pBlock As Any,  ByVal lpSubBlock As String,  lplpBuffer As Any,  puLen As Long) As Long
	Declare Function VerQueryValue Lib "Version.dll" Alias "VerQueryValueA" (ByRef pBlock As Byte, ByVal lpSubBlock As String, ByRef lplpBuffer As Integer, ByRef puLen As Integer) As Integer
	
	' IGNORED: Declare Sub MoveMemory Lib "kernel32" Alias "RtlMoveMemory" (  dest As Any,  ByVal Source As Long,  ByVal length As Long)
	Declare Sub MoveMemory Lib "kernel32" Alias "RtlMoveMemory" (ByRef dest As VS_FIXEDFILEINFO, ByVal Source As Integer, ByVal length As Integer)

	'プロセス終了コード取得処理の定義
	Declare Function GetExitCodeProcess Lib "kernel32" (ByVal hProcess As Integer, ByRef lpExitCode As Integer) As Integer
	
	'プロセス監視APIの宣言
	Declare Function OpenProcess Lib "kernel32" (ByVal dwDesiredAccess As Integer, ByVal bInheritHandle As Integer, ByVal dwProcessId As Integer) As Integer
	
	'プロセススリープ処理の宣言
	Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)

End Module
