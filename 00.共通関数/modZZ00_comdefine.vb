' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'ファイル情報構造体
Public Structure VS_FIXEDFILEINFO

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

	'--------------------------------------
	'概要
	'   共通関数用定義モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   新規作成
	'--------------------------------------
	
	Public ZZ00isAuthorized As Boolean 'パスワード要求画面の認証成功フラグ
	Public ZZ00answerPass As String = "" 'パスワード要求画面の正解パスワード
	Public ZZ00ODP As String = "" 'パスワード要求画面の一時パスワード
	'一時パスワードを許さない場合は空文字列
	
	'圧縮関数の定義
	Declare Function Unlha Lib "UNLHA32.DLL" (ByVal Callhwnd As Integer, ByVal LHACommand As String, ByVal RetBuff As String, ByVal RetBuffSize As Integer) As Integer
	
	'プロセス終了コード取得処理の定義
	Declare Function GetExitCodeProcess Lib "kernel32" (ByVal hProcess As Integer, ByRef lpExitCode As Integer) As Integer
	
	'プロセス監視APIの宣言
	Declare Function OpenProcess Lib "kernel32" (ByVal dwDesiredAccess As Integer, ByVal bInheritHandle As Integer, ByVal dwProcessId As Integer) As Integer
	
	'プロセススリープ処理の宣言
	Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'指定ドライブのタイプを取得する関数
	Public Declare Function GetDriveTypeA Lib "kernel32" (ByVal nDrive As String) As Integer
	
	'メッセージ表示
	Public Declare Function MessageBox Lib "USER32" Alias "MessageBoxA" (ByVal hWnd As Integer, ByVal lpText As String, ByVal lpCaption As String, ByVal wType As Integer) As Integer
	
	'ディスク空容量取得
	Public Declare Function GetDiskFreeSpace Lib "kernel32" Alias "GetDiskFreeSpaceA" (ByVal lpRootPathName As String, ByRef lpSectorsPerCluster As Integer, ByRef lpBytesPerSector As Integer, ByRef lpNumberOfFreeClusters As Integer, ByRef lpTotalNumberOfClusters As Integer) As Integer
	
	' IGNORED: Declare Function GetFileVersionInfo Lib "Version.dll" Alias "GetFileVersionInfoA" (  ByVal lptstrFilename As String,  ByVal dwHandle As Long,  ByVal dwLen As Long,  lpData As Any) As Long
	
	Declare Function GetFileVersionInfoSize Lib "Version.dll" Alias "GetFileVersionInfoSizeA" (ByVal lptstrFilename As String, ByRef lpdwHandle As Integer) As Integer
	
	' IGNORED: Declare Function VerQueryValue Lib "Version.dll" Alias "VerQueryValueA" (  pBlock As Any,  ByVal lpSubBlock As String,  lplpBuffer As Any,  puLen As Long) As Long
	
	' IGNORED: Declare Sub MoveMemory Lib "kernel32" Alias "RtlMoveMemory" (  dest As Any,  ByVal Source As Long,  ByVal length As Long)
	
	'IME
	' ウィンドウに関連付けされた入力コンテキストを取得する関数の宣言
	Declare Function ImmGetContext Lib "imm32" (ByVal hWnd As Integer) As Integer
	
	' ウィンドウに関連付けされた入力コンテキストを開放する関数の宣言
	Declare Function ImmReleaseContext Lib "imm32" (ByVal hWnd As Integer, ByVal hIMC As Integer) As Integer
	
	' IMEのオープン状態を取得する関数の宣言
	Declare Function ImmGetOpenStatus Lib "imm32" (ByVal hIMC As Integer) As Integer
	
	' IMEのオープン状態を設定する関数の宣言
	Declare Function ImmSetOpenStatus Lib "imm32" (ByVal hIMC As Integer, ByVal fOpen As Integer) As Integer

	'レジストリ参照
	' IGNORED: Declare Function RegQueryValueEx  Lib "advapi32" Alias "RegQueryValueExA" (  ByVal hKey As Long,  ByVal lpszValueName As String,  ByVal dwReserved As Long,  lpdwType As Long,  lpbData As Any,  cbData As Long  ) As Long
	Declare Function RegQueryValueEx Lib "advapi32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As Integer, ByRef cbData As Integer) As Integer
	Declare Function RegQueryValueEx Lib "advapi32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As String, ByRef cbData As Integer) As Integer
	
	'レジストリオープン
	Declare Function RegOpenKeyEx Lib "advapi32" Alias "RegOpenKeyExA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer, ByVal samDesired As Integer, ByRef phkResult As Integer) As Integer
	
	'レジストリクローズ
	Declare Function RegCloseKey Lib "advapi32" (ByVal hKey As Integer) As Integer
	
	'レジストリ作成
	Declare Function RegCreateKey Lib "advapi32.dll" Alias "RegCreateKeyA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByRef phkResult As Integer) As Integer
	
	'レジストリ設定
	' IGNORED: Declare Function RegSetValueEx  Lib "advapi32.dll" Alias "RegSetValueExA" (  ByVal hKey As Long,  ByVal lpValueName As String,  ByVal Reserved As Long,  ByVal dwType As Long,  lpData As Any,  ByVal cbData As Long  ) As Long
	Declare Function RegSetValueEx Lib "advapi32.dll" Alias "RegSetValueExA" (ByVal hKey As Integer, ByVal lpValueName As String, ByVal Reserved As Integer, ByVal dwType As Integer, ByVal lpData As String, ByVal cbData As Integer) As Integer
	
	Declare Function ImmSetConversionStatus Lib "imm32" (ByVal hIMC As Integer, ByVal fdwConversion As Integer, ByVal fdwSentence As Integer) As Integer

	Public Const HKEY_CLASSES_ROOT As Integer = &H80000000I
	Public Const HKEY_CURRENT_USER As Integer = &H80000001I
	Public Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	Public Const HKEY_USERS As Integer = &H80000003I
	Public Const HKEY_CURRENT_CONFIG As Integer = &H80000005I
	Public Const HKEY_DYN_DATA As Integer = &H80000006I

	Public Const REG_BINARY As Short = 3
	' Free form binary
	Public Const REG_DWORD As Short = 4
	' 32-bit number
	Public Const REG_DWORD_LITTLE_ENDIAN As Short = 4
	' 32-bit number (same as REG_DWORD)
	Public Const REG_DWORD_BIG_ENDIAN As Short = 5
	' 32-bit number
	Public Const REG_EXPAND_SZ As Short = 2
	' Unicode nul terminated string
	Public Const REG_LINK As Short = 6
	' Symbolic Link (unicode)
	Public Const REG_MULTI_SZ As Short = 7
	' Multiple Unicode strings
	Public Const REG_NONE As Short = 0
	' No value type
	Public Const REG_RESOURCE_LIST As Short = 8
	' Resource list in the resource map
	Public Const REG_SZ As Short = 1
	' Unicode nul terminated string

	Public Const STANDARD_RIGHTS_ALL As Integer = &H1F0000I
	Public Const KEY_QUERY_VALUE As Short = &H1S
	Public Const KEY_SET_VALUE As Short = &H2S
	Public Const KEY_CREATE_SUB_KEY As Short = &H4S
	Public Const KEY_ENUMERATE_SUB_KEYS As Short = &H8S
	Public Const KEY_NOTIFY As Short = &H10S
	Public Const KEY_CREATE_LINK As Short = &H20S
	Public Const SYNCHRONIZE As Integer = &H100000I
	
	Public Const KEY_ALL_ACCESS As Integer = ((STANDARD_RIGHTS_ALL Or KEY_QUERY_VALUE Or KEY_SET_VALUE Or KEY_CREATE_SUB_KEY Or KEY_ENUMERATE_SUB_KEYS Or KEY_NOTIFY Or KEY_CREATE_LINK) And (Not SYNCHRONIZE))
	Public Const ERROR_SUCCESS As Integer = 0&

    'modified yukuta start
    Public Const REG_KEY_NAME As String = "SOFTWARE\HITOS\"
    'modified yukuta end

End Module
