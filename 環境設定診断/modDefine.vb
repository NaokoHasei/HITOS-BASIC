' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'チェック結果出力用構造体
'true：正常 false：異常
Friend Structure str_DIR_CHECK

	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnMDB_EXIST As Boolean '  システムＤＢ有無
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnREG_ENTRY As Boolean ' レジストリ登録有無
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnREG_CONSIST As Boolean ' レジストリ整合性
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnDIR_EXIST As Boolean ' フォルダ存在有無
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnDIR_HIDDEN As Boolean ' フォルダ隠し属性
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public blnDIR_WRITE As Boolean ' フォルダ書込み可否
End Structure

'フォルダ選択ダイアログ用
Friend Structure BROWSEINFO

	Public hwndOwner As Integer
	Public pidlRoot As Integer
	Public pszDisplayName As String '' // Return display name of item selected.
	Public lpszTitle As String '' // text to go in the banner over the tree.
	Public ulFlags As Integer '' // Flags that control the return stuff
	Public lpfn As Integer
	Public lParam As Integer '' // extra info that's passed back in callbacks
	Public iImage As Integer '' // output var: where to return the Image index.
End Structure

'動作条件を設定するOPENFILENAME構造体
Friend Structure OPENFILENAME

	Public lStructSize As Integer '構造体のサイズ
	Public hwndOwner As Integer '親ウィンドウのハンドル
	Public hInstance As Integer 'モジュールのインスタンスハンドル
	Public lpstrFilter As String 'VBのファイルパターン
	Public lpstrCustomFilter As String 'カスタムフィルタ
	Public nMaxCustFilter As Integer '同バイト数
	Public nFilterIndex As Integer 'フィルタのインデックス
	Public lpstrFile As String 'フルパス名を受取るバッファ
	Public nMaxFile As Integer '同バイト数
	Public lpstrFileTitle As String 'ファイル名を受取るバッファ
	Public nMaxFileTitle As Integer '同バイト数
	Public lpstrInitialDir As String '初期ディレクトリ名
	Public lpstrTitle As String 'ダイアログボックスのキャプションタイトル
	Public flags As Integer '動作を指定する定数の組合せ
	Public nFileOffset As Short 'フルパス中のファイル名までのオフセット
	Public nFileExtension As Short '同　拡張子までのオフセット
	Public lpstrDefExt As String 'デフォルトの拡張子
	Public lCustData As Integer 'フックプロシージャに渡すデータ
	Public lpfnHook As Integer 'フックプロシージャOFNHookprocへのポインタ
	Public lpTemplateName As String 'テンプレートリソース名
End Structure

Friend Module modDefine

	' API宣言
	'--------------------------------------
	' レジストリ関係
	'--------------------------------------
	
	'レジストリ参照
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegQueryValueEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.GetValue.
	' IGNORED: Declare Function RegQueryValueEx  Lib "ADVAPI32" Alias "RegQueryValueExA" (  ByVal hKey As Long,  ByVal lpszValueName As String,  ByVal dwReserved As Long,  lpdwType As Long,  lpbData As Any,  cbData As Long  ) As Long
	Declare Function RegQueryValueEx Lib "ADVAPI32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As Integer, ByRef cbData As Integer) As Integer
	Declare Function RegQueryValueEx Lib "ADVAPI32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As String, ByRef cbData As Integer) As Integer
	
	'レジストリオープン
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegOpenKeyEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.OpenSubKey.
	Declare Function RegOpenKeyEx Lib "ADVAPI32" Alias "RegOpenKeyExA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer, ByVal samDesired As Integer, ByRef phkResult As Integer) As Integer
	
	'レジストリクローズ
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegCloseKey' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.Close.
	Declare Function RegCloseKey Lib "ADVAPI32" (ByVal hKey As Integer) As Integer
	
	'レジストリ作成
	Declare Function RegCreateKey Lib "advapi32.dll" Alias "RegCreateKeyA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByRef phkResult As Integer) As Integer
	
	'レジストリ設定
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegSetValueEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.SetValue.
	' IGNORED: Declare Function RegSetValueEx  Lib "advapi32.dll" Alias "RegSetValueExA" (  ByVal hKey As Long,  ByVal lpValueName As String,  ByVal Reserved As Long,  ByVal dwType As Long,  lpData As Any,  ByVal cbData As Long  ) As Long
	Declare Function RegSetValueEx Lib "advapi32.dll" Alias "RegSetValueExA" (ByVal hKey As Integer, ByVal lpValueName As String, ByVal Reserved As Integer, ByVal dwType As Integer, ByVal lpData As String, ByVal cbData As Integer) As Integer
	
	'レジストリ削除
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegDeleteKey' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.DeleteSubKeyTree.
	Public Declare Function RegDeleteKey Lib "ADVAPI32" Alias "RegDeleteKeyA" (ByVal hKey As Integer, ByVal lpSubKey As String) As Integer
	
	'--------------------------------------
	' ファイル関係
	'--------------------------------------
	
	'一時ファイル作成
	' UPGRADE_INFO (#0531): You can replace calls to the 'GetTempFileName' unmanaged method with the following .NET member(s): System.IO.Path.GetTempFileName.
	Public Declare Function GetTempFileName Lib "kernel32" Alias "GetTempFileNameA" (ByVal DirName As String, ByVal Prefix As String, ByVal Unique As Integer, ByVal TempFile As String) As Integer
	
	'ファイル削除
	' UPGRADE_INFO (#01F1): References to the 'DeleteFile' Declare have been replaced by calls to the 'System.IO.File.Delete' method. Check that this Declare is useless and then delete it.
	Public Declare Function DeleteFile Lib "kernel32" Alias "DeleteFileA" (ByVal FileName As String) As Integer
	
	' フォルダ指定ダイアログを表示するAPI関数
	Public Declare Function SHBrowseForFolder Lib "shell32.dll" (ByRef lpBrowseInfo As BROWSEINFO) As Integer
	
	' アイテム識別子のリストをシステムパスへ変換するAPI関数
	Public Declare Function SHGetPathFromIDList Lib "shell32.dll" (ByVal pidl As Integer, ByVal pszPath As String) As Integer
	
	'ファイル選択ダイアログボックスを表示する
	' UPGRADE_INFO (#0531): You can replace calls to the 'GetOpenFileName' unmanaged method with the following .NET member(s): System.Windows.Forms.OpenFileDialog.ShowDialog.
	Public Declare Function GetOpenFileName Lib "comdlg32.dll" Alias "GetOpenFileNameA" (ByRef pOpenfilename As OPENFILENAME) As Integer
	
	'ファイル保存ダイアログボックスを表示する
	' UPGRADE_INFO (#0531): You can replace calls to the 'GetSaveFileName' unmanaged method with the following .NET member(s): System.Windows.Forms.SaveFileDialog.ShowDialog.
	Public Declare Function GetSaveFileName Lib "comdlg32.dll" Alias "GetSaveFileNameA" (ByRef pOpenfilename As OPENFILENAME) As Integer

	' 定数宣言
	'--------------------------------------
	' レジストリ関係
	'--------------------------------------
	
	' UPGRADE_INFO (#0561): The 'HKEY_LOCAL_MACHINE' symbol was defined without an explicit "As" clause.
	Public Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	Public Const SUBKEY As String = "SOFTWARE\HITOS\"
	
	' UPGRADE_INFO (#0561): The 'REG_SZ' symbol was defined without an explicit "As" clause.
	Public Const REG_SZ As Short = 1
	' Unicode nul terminated string
	
	' UPGRADE_INFO (#0561): The 'STANDARD_RIGHTS_ALL' symbol was defined without an explicit "As" clause.
	Public Const STANDARD_RIGHTS_ALL As Integer = &H1F0000I
	' UPGRADE_INFO (#0561): The 'KEY_QUERY_VALUE' symbol was defined without an explicit "As" clause.
	Public Const KEY_QUERY_VALUE As Short = &H1S
	' UPGRADE_INFO (#0561): The 'KEY_SET_VALUE' symbol was defined without an explicit "As" clause.
	Public Const KEY_SET_VALUE As Short = &H2S
	' UPGRADE_INFO (#0561): The 'KEY_CREATE_SUB_KEY' symbol was defined without an explicit "As" clause.
	Public Const KEY_CREATE_SUB_KEY As Short = &H4S
	' UPGRADE_INFO (#0561): The 'KEY_ENUMERATE_SUB_KEYS' symbol was defined without an explicit "As" clause.
	Public Const KEY_ENUMERATE_SUB_KEYS As Short = &H8S
	' UPGRADE_INFO (#0561): The 'KEY_NOTIFY' symbol was defined without an explicit "As" clause.
	Public Const KEY_NOTIFY As Short = &H10S
	' UPGRADE_INFO (#0561): The 'KEY_CREATE_LINK' symbol was defined without an explicit "As" clause.
	Public Const KEY_CREATE_LINK As Short = &H20S
	' UPGRADE_INFO (#0561): The 'SYNCHRONIZE' symbol was defined without an explicit "As" clause.
	Public Const SYNCHRONIZE As Integer = &H100000I
	
	Public Const ERROR_SUCCESS As Integer = 0&
	' UPGRADE_INFO (#0501): The 'ERROR_NO_MORE_ITEMS' member isn't used anywhere in current application.
	Public Const ERROR_NO_MORE_ITEMS As Integer = 259&
	' UPGRADE_INFO (#0501): The 'KEY_READ' member isn't used anywhere in current application.
	Public Const KEY_READ As Integer = &H20019I
	Public Const KEY_ALL_ACCESS As Integer = ((STANDARD_RIGHTS_ALL Or KEY_QUERY_VALUE Or KEY_SET_VALUE Or KEY_CREATE_SUB_KEY Or KEY_ENUMERATE_SUB_KEYS Or KEY_NOTIFY Or KEY_CREATE_LINK) And (Not SYNCHRONIZE))
	
	'--------------------------------------
	' ファイル関係
	'--------------------------------------
	Public Const MAX_PATH As Integer = 260
	Public Const BIF_RETURNONLYFSDIRS As Integer = &H1I
	'' // For finding a folder to start document searching
	' UPGRADE_INFO (#0501): The 'BIF_DONTGOBELOWDOMAIN' member isn't used anywhere in current application.
	Public Const BIF_DONTGOBELOWDOMAIN As Integer = &H2I
	'' // For starting the Find Computer
	' UPGRADE_INFO (#0501): The 'BIF_STATUSTEXT' member isn't used anywhere in current application.
	Public Const BIF_STATUSTEXT As Integer = &H4I
	' UPGRADE_INFO (#0501): The 'BIF_RETURNFSANCESTORS' member isn't used anywhere in current application.
	Public Const BIF_RETURNFSANCESTORS As Integer = &H8I
	' UPGRADE_INFO (#0501): The 'BIF_EDITBOX' member isn't used anywhere in current application.
	Public Const BIF_EDITBOX As Integer = &H10I
	' UPGRADE_INFO (#0501): The 'BIF_VALIDATE' member isn't used anywhere in current application.
	Public Const BIF_VALIDATE As Integer = &H20I
	'' // insist on valid result (or CANCEL)
	' UPGRADE_INFO (#0501): The 'BIF_BROWSEFORCOMPUTER' member isn't used anywhere in current application.
	Public Const BIF_BROWSEFORCOMPUTER As Integer = &H1000I
	'' // Browsing for Computers.
	' UPGRADE_INFO (#0501): The 'BIF_BROWSEFORPRINTER' member isn't used anywhere in current application.
	Public Const BIF_BROWSEFORPRINTER As Integer = &H2000I
	'' // Browsing for Printers
	' UPGRADE_INFO (#0501): The 'BIF_BROWSEINCLUDEFILES' member isn't used anywhere in current application.
	Public Const BIF_BROWSEINCLUDEFILES As Integer = &H4000I
	'' // Browsing for Everything
	
	' UPGRADE_INFO (#0501): The 'CSIDL_DESKTOP' member isn't used anywhere in current application.
	Public Const CSIDL_DESKTOP As Integer = &H0I
	' UPGRADE_INFO (#0501): The 'CSIDL_PROGRAMS' member isn't used anywhere in current application.
	Public Const CSIDL_PROGRAMS As Integer = &H2I
	' UPGRADE_INFO (#0501): The 'CSIDL_CONTROLS' member isn't used anywhere in current application.
	Public Const CSIDL_CONTROLS As Integer = &H3I
	' UPGRADE_INFO (#0501): The 'CSIDL_PRINTERS' member isn't used anywhere in current application.
	Public Const CSIDL_PRINTERS As Integer = &H4I
	' UPGRADE_INFO (#0501): The 'CSIDL_PERSONAL' member isn't used anywhere in current application.
	Public Const CSIDL_PERSONAL As Integer = &H5I
	' UPGRADE_INFO (#0501): The 'CSIDL_FAVORITES' member isn't used anywhere in current application.
	Public Const CSIDL_FAVORITES As Integer = &H6I
	' UPGRADE_INFO (#0501): The 'CSIDL_STARTUP' member isn't used anywhere in current application.
	Public Const CSIDL_STARTUP As Integer = &H7I
	' UPGRADE_INFO (#0501): The 'CSIDL_RECENT' member isn't used anywhere in current application.
	Public Const CSIDL_RECENT As Integer = &H8I
	' UPGRADE_INFO (#0501): The 'CSIDL_SENDTO' member isn't used anywhere in current application.
	Public Const CSIDL_SENDTO As Integer = &H9I
	' UPGRADE_INFO (#0501): The 'CSIDL_BITBUCKET' member isn't used anywhere in current application.
	Public Const CSIDL_BITBUCKET As Integer = &HAI
	' UPGRADE_INFO (#0501): The 'CSIDL_STARTMENU' member isn't used anywhere in current application.
	Public Const CSIDL_STARTMENU As Integer = &HBI
	' UPGRADE_INFO (#0501): The 'CSIDL_DESKTOPDIRECTORY' member isn't used anywhere in current application.
	Public Const CSIDL_DESKTOPDIRECTORY As Integer = &H10I
	' UPGRADE_INFO (#0501): The 'CSIDL_DRIVES' member isn't used anywhere in current application.
	Public Const CSIDL_DRIVES As Integer = &H11I
	' UPGRADE_INFO (#0501): The 'CSIDL_NETWORK' member isn't used anywhere in current application.
	Public Const CSIDL_NETWORK As Integer = &H12I
	' UPGRADE_INFO (#0501): The 'CSIDL_NETHOOD' member isn't used anywhere in current application.
	Public Const CSIDL_NETHOOD As Integer = &H13I
	' UPGRADE_INFO (#0501): The 'CSIDL_FONTS' member isn't used anywhere in current application.
	Public Const CSIDL_FONTS As Integer = &H14I
	' UPGRADE_INFO (#0501): The 'CSIDL_TEMPLATES' member isn't used anywhere in current application.
	Public Const CSIDL_TEMPLATES As Integer = &H15I
	
	' UPGRADE_INFO (#0561): The 'OFN_HIDEREADONLY' symbol was defined without an explicit "As" clause.
	Public Const OFN_HIDEREADONLY As Short = &H4S
	' UPGRADE_INFO (#0561): The 'OFN_OVERWRITEPROMPT' symbol was defined without an explicit "As" clause.
	Public Const OFN_OVERWRITEPROMPT As Short = &H2S
	' UPGRADE_INFO (#0561): The 'OFN_FILEMUSTEXIST' symbol was defined without an explicit "As" clause.
	Public Const OFN_FILEMUSTEXIST As Short = &H1000S
	' UPGRADE_INFO (#0561): The 'OFN_PATHMUSTEXIST' symbol was defined without an explicit "As" clause.
	Public Const OFN_PATHMUSTEXIST As Short = &H800S
	' UPGRADE_INFO (#0561): The 'OFN_EXPLORER' symbol was defined without an explicit "As" clause.
	Public Const OFN_EXPLORER As Integer = &H80000I

	'--------------------------------------
	' ＭＤＢ関係
	'--------------------------------------
	Public Const Lock_Fault As Integer = -2147467259
	' UPGRADE_INFO (#0501): The 'Wrong_Pass' member isn't used anywhere in current application.
	Public Const Wrong_Pass As Integer = -2147217843
	' UPGRADE_INFO (#0501): The 'Wait_1000ms' member isn't used anywhere in current application.
	Public Const Wait_1000ms As Integer = 1000
	'ＤＢオープンモード
	' UPGRADE_INFO (#0501): The 'Db_Execlusive_Mode' member isn't used anywhere in current application.
	Public Const Db_Execlusive_Mode As Short = 1
	' UPGRADE_INFO (#0501): The 'Db_Share_Mode' member isn't used anywhere in current application.
	Public Const Db_Share_Mode As Short = 0
	'DBコネクション
	Public DBconn As ADODB.Connection

	'--------------------------------------
	' その他
	'--------------------------------------
	Public Const SUCCESS As Integer = 0&
	Public Const FAILURE As Integer = -1&
	
	Public Const SIGNAL_OFF As Short = 101
	Public Const SIGNAL_Red As Short = 102
	Public Const SIGNAL_YELLOW As Short = 103
	Public Const SIGNAL_BLUE As Short = 104
	
	Public Const MSGTITLE As String = "H.I.T.O.S.-BASIC 環境設定診断ツール"
	'Msgboxのタイトルバー表示
	
	Public Const ERRMSG_MDB_EXIST As String = "・データベースのフォルダに[hitos.mdb]が存在しません。"
	Public Const ERRMSG_REG_ENTRY As String = "・このフォルダは環境設定に登録されていないので、登録してください。"
	Public Const ERRMSG_REG_CONSIST1 As String = "・レジストリに一部不整合が発生しています。"
	Public Const ERRMSG_REG_CONSIST2 As String = "　設定されたフォルダが正しいことを確認して設定反映ボタンを押してください。"
	Public Const ERRMSG_DIR_EXIST1 As String = "・設定されたフォルダは存在しないか、このコンピュータから参照できません。"
	Public Const ERRMSG_DIR_EXIST2 As String = "　正しいフォルダを登録してください。"
	Public Const ERRMSG_DIR_HIDDEN1 As String = "・設定されたフォルダに隠しファイル属性が設定されています。"
	Public Const ERRMSG_DIR_HIDDEN2 As String = "　フォルダのプロパティから隠しファイル属性を解除してください。"
	Public Const ERRMSG_DIR_WRITE1 As String = "・現在のユーザには設定されたフォルダへの適切なアクセス権限がありません。"
	Public Const ERRMSG_DIR_WRITE2 As String = "　権限設定を正しく設定してください。"

	' 変数宣言
	Public AppStartCheck As Short 'AP起動チェック
	'******< 2009/02/12 持田-START (VER5.0 1.APE連携対応) >******
	'' 'Public DirNm(1 To 14)           As String               'フォルダ名
	'' 'Public KeyNm(1 To 14)           As String               'レジストリのキー項目
	'' 'Public KeyNmAt(1 To 14)         As String               '＠レジストリのキー項目
	'' 'Public arr_DIR_CHECK(1 To 14)   As str_DIR_CHECK        '診断結果
	Public DirNm(15) As String 'フォルダ名
	Public KeyNm(15) As String 'レジストリのキー項目
	Public KeyNmAt(15) As String '＠レジストリのキー項目
	Public KeyNm_AutoBackup As String = "" 'レジストリのキー項目
	Public arr_DIR_CHECK(15) As str_DIR_CHECK '診断結果
	
	'******< 2009/02/12 持田-E N D (VER5.0 1.APE連携対応) >******
	
	Public strValueNames() As Object 'レジストリのキー項目
	Public strValues() As Object 'レジストリの値
	
	' UPGRADE_INFO (#0501): The 'BackupRegKey' member isn't used anywhere in current application.
	Public BackupRegKey() As String
	' UPGRADE_INFO (#0501): The 'BackupRegData' member isn't used anywhere in current application.
	Public BackupRegData() As String

End Module
