' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module Module1

	'--------------------------------------
	'概要
	'   環境設定
	'   レジストリに格納されたHITOSの設定を初期状態に戻す
	'担当者
	'履歴
	'   新規作成
	'--------------------------------------
	
	'API関係
	'レジストリ参照
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegQueryValueEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.GetValue.
	' IGNORED: Declare Function RegQueryValueEx  Lib "advapi32" Alias "RegQueryValueExA" (  ByVal hKey As Long,  ByVal lpszValueName As String,  ByVal dwReserved As Long,  lpdwType As Long,  lpbData As Any,  cbData As Long  ) As Long
	Declare Function RegQueryValueEx Lib "advapi32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As Integer, ByRef cbData As Integer) As Integer
	Declare Function RegQueryValueEx Lib "advapi32" Alias "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpszValueName As String, ByVal dwReserved As Integer, ByRef lpdwType As Integer, ByVal lpbData As String, ByRef cbData As Integer) As Integer
	
	'レジストリオープン
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegOpenKeyEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.OpenSubKey.
	Declare Function RegOpenKeyEx Lib "advapi32" Alias "RegOpenKeyExA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer, ByVal samDesired As Integer, ByRef phkResult As Integer) As Integer
	
	'レジストリクローズ
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegCloseKey' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.Close.
	Declare Function RegCloseKey Lib "advapi32" (ByVal hKey As Integer) As Integer
	
	'レジストリ作成
	Declare Function RegCreateKey Lib "advapi32.dll" Alias "RegCreateKeyA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByRef phkResult As Integer) As Integer
	
	'レジストリ設定
	' UPGRADE_INFO (#0531): You can replace calls to the 'RegSetValueEx' unmanaged method with the following .NET member(s): Microsoft.Win32.RegistryKey.SetValue.
	' IGNORED: Declare Function RegSetValueEx  Lib "advapi32.dll" Alias "RegSetValueExA" (  ByVal hKey As Long,  ByVal lpValueName As String,  ByVal Reserved As Long,  ByVal dwType As Long,  lpData As Any,  ByVal cbData As Long  ) As Long
	Declare Function RegSetValueEx Lib "advapi32.dll" Alias "RegSetValueExA" (ByVal hKey As Integer, ByVal lpValueName As String, ByVal Reserved As Integer, ByVal dwType As Integer, ByVal lpData As String, ByVal cbData As Integer) As Integer

	' UPGRADE_INFO (#0501): The 'HKEY_CLASSES_ROOT' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'HKEY_CLASSES_ROOT' symbol was defined without an explicit "As" clause.
	Public Const HKEY_CLASSES_ROOT As Integer = &H80000000I
	' UPGRADE_INFO (#0501): The 'HKEY_CURRENT_USER' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'HKEY_CURRENT_USER' symbol was defined without an explicit "As" clause.
	Public Const HKEY_CURRENT_USER As Integer = &H80000001I
	' UPGRADE_INFO (#0561): The 'HKEY_LOCAL_MACHINE' symbol was defined without an explicit "As" clause.
	Public Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	' UPGRADE_INFO (#0501): The 'HKEY_USERS' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'HKEY_USERS' symbol was defined without an explicit "As" clause.
	Public Const HKEY_USERS As Integer = &H80000003I
	' UPGRADE_INFO (#0501): The 'HKEY_CURRENT_CONFIG' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'HKEY_CURRENT_CONFIG' symbol was defined without an explicit "As" clause.
	Public Const HKEY_CURRENT_CONFIG As Integer = &H80000005I
	' UPGRADE_INFO (#0501): The 'HKEY_DYN_DATA' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'HKEY_DYN_DATA' symbol was defined without an explicit "As" clause.
	Public Const HKEY_DYN_DATA As Integer = &H80000006I

	' UPGRADE_INFO (#0501): The 'REG_BINARY' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_BINARY' symbol was defined without an explicit "As" clause.
	Public Const REG_BINARY As Short = 3
	' Free form binary
	' UPGRADE_INFO (#0501): The 'REG_DWORD' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_DWORD' symbol was defined without an explicit "As" clause.
	Public Const REG_DWORD As Short = 4
	' 32-bit number
	' UPGRADE_INFO (#0501): The 'REG_DWORD_LITTLE_ENDIAN' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_DWORD_LITTLE_ENDIAN' symbol was defined without an explicit "As" clause.
	Public Const REG_DWORD_LITTLE_ENDIAN As Short = 4
	' 32-bit number (same as REG_DWORD)
	' UPGRADE_INFO (#0501): The 'REG_DWORD_BIG_ENDIAN' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_DWORD_BIG_ENDIAN' symbol was defined without an explicit "As" clause.
	Public Const REG_DWORD_BIG_ENDIAN As Short = 5
	' 32-bit number
	' UPGRADE_INFO (#0501): The 'REG_EXPAND_SZ' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_EXPAND_SZ' symbol was defined without an explicit "As" clause.
	Public Const REG_EXPAND_SZ As Short = 2
	' Unicode nul terminated string
	' UPGRADE_INFO (#0501): The 'REG_LINK' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_LINK' symbol was defined without an explicit "As" clause.
	Public Const REG_LINK As Short = 6
	' Symbolic Link (unicode)
	' UPGRADE_INFO (#0501): The 'REG_MULTI_SZ' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_MULTI_SZ' symbol was defined without an explicit "As" clause.
	Public Const REG_MULTI_SZ As Short = 7
	' Multiple Unicode strings
	' UPGRADE_INFO (#0501): The 'REG_NONE' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_NONE' symbol was defined without an explicit "As" clause.
	Public Const REG_NONE As Short = 0
	' No value type
	' UPGRADE_INFO (#0501): The 'REG_RESOURCE_LIST' member isn't used anywhere in current application.
	' UPGRADE_INFO (#0561): The 'REG_RESOURCE_LIST' symbol was defined without an explicit "As" clause.
	Public Const REG_RESOURCE_LIST As Short = 8
	' Resource list in the resource map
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
	
	' UPGRADE_INFO (#0561): The 'KEY_ALL_ACCESS' symbol was defined without an explicit "As" clause.
	Public Const KEY_ALL_ACCESS As Integer = ((STANDARD_RIGHTS_ALL Or KEY_QUERY_VALUE Or KEY_SET_VALUE Or KEY_CREATE_SUB_KEY Or KEY_ENUMERATE_SUB_KEYS Or KEY_NOTIFY Or KEY_CREATE_LINK) And (Not SYNCHRONIZE))
	' UPGRADE_INFO (#0561): The 'ERROR_SUCCESS' symbol was defined without an explicit "As" clause.
	Public Const ERROR_SUCCESS As Integer = 0&
	
	'変数
	Public Job_Type As Short '設定モード(1:環境設定 2:初期設定)
	
	'--------------------------------------
	'概要
	'   メイン処理
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成
	'--------------------------------------
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
		On Error Resume Next

        frmMain.Show()

        ApplicationExit6() : End
		
	End Sub

    '--------------------------------------
    '概要
    '   レジストリデータ取得
    '担当者
    'ﾊﾟﾗﾒｰﾀ
    '   Reg_Key             , I , レジストリキー
    '   Reg_Value           , O , 値
    '履歴
    '   新規作成
    '--------------------------------------
	Public Sub S110_Get(ByVal Reg_Key As String, ByRef Reg_Value As String)
		
		On Error Resume Next
		
		Dim Ret As Integer
		Dim lngKey As Integer
		Dim lngDataType As Integer
		Dim lngLen As Integer
		Dim strbuf As String = ""
		
		Ret = RegOpenKeyEx(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", 0, KEY_ALL_ACCESS, lngKey)
		If Ret <> ERROR_SUCCESS Then
			Reg_Value = ""
			Err.Clear()
			Exit Sub
		End If
		
		Ret = RegQueryValueEx(lngKey, Reg_Key, 0, lngDataType, 0, lngLen)
		If Ret = ERROR_SUCCESS Then
			strbuf = String6(lngLen, ControlChars.NullChar)
			Ret = RegQueryValueEx(lngKey, Reg_Key, 0, lngDataType, strbuf, lngLen)
			Reg_Value = VB.Left(strbuf, InStr(strbuf, ControlChars.NullChar) - 1)
			Ret = RegCloseKey(lngKey)
		Else
			Reg_Value = ""
		End If
		
	End Sub

    '--------------------------------------
    '概要
    '   ディレクトリをコピーする
    '担当者
    'ﾊﾟﾗﾒｰﾀ
    '   sourceDirName   コピーするディレクトリ
    '   destDirName     コピー先のディレクトリ
    '履歴
    '   新規作成
    '--------------------------------------
    Public Sub CopyDirectory( _
            ByVal sourceDirName As String, _
            ByVal destDirName As String)

        'コピー先のディレクトリがないときは作る
        If Not System.IO.Directory.Exists(destDirName) Then
            System.IO.Directory.CreateDirectory(destDirName)
            '属性もコピー
            System.IO.File.SetAttributes(destDirName, _
                System.IO.File.GetAttributes(sourceDirName))
        End If

        'コピー先のディレクトリ名の末尾に"\"をつける
        If destDirName.Chars((destDirName.Length - 1)) <> _
                System.IO.Path.DirectorySeparatorChar Then
            destDirName = destDirName + System.IO.Path.DirectorySeparatorChar
        End If

        'コピー元のディレクトリにあるファイルをコピー
        Dim fs As String() = System.IO.Directory.GetFiles(sourceDirName)
        Dim f As String
        For Each f In fs
            System.IO.File.Copy(f, _
                destDirName + System.IO.Path.GetFileName(f), True)
        Next

        'コピー元のディレクトリにあるディレクトリをコピー
        Dim dirs As String() = System.IO.Directory.GetDirectories(sourceDirName)
        Dim dir As String
        For Each dir In dirs
            CopyDirectory(dir, destDirName + System.IO.Path.GetFileName(dir))
        Next
    End Sub

    Public Function subBackupFiles() As Boolean
        Dim sAppPath1 As String = App6.Path
        Dim sRet As String
        Dim iRet As Integer

        On Error Resume Next

        subBackupFiles = False

        'APのパス取得
        If VB.Right(sAppPath1, 1) = "\" Then '末尾が\の場合
            sAppPath1 = sAppPath1
        Else '末尾が\でない場合
            sAppPath1 = sAppPath1 & "\"
        End If

        'バックアップ先の設定
        sAppPath1 = sAppPath1 & "BackupFiles\"

        'バックアップ開始
        Call S110_Get("PATH_PRTFMT_DMLBL", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\DM\")

        Call S110_Get("PATH_PRTFMT_CSTLST", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Okyaku\")

        Call S110_Get("PATH_PRTFMT_CARLST", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Syaryo\")

        Call S110_Get("PATH_PRTFMT_BSNMEM", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Syodan\")

        Call S110_Get("PATH_PRTFMT_RPREST", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Syuri\")

        Call S110_Get("PATH_PRTFMT_CALASR", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Jibai\")

        Call S110_Get("PATH_PRTFMT_CALTTL", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Jibaisyukei\")

        Call S110_Get("PATH_PRTFMT_RGTDOC", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Toroku\")

        Call S110_Get("PATH_PRTFMT_UKBILL", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Seikyu\")

        Call S110_Get("PATH_PRTFMT_BYQUIK", sRet)
        Call CopyDirectory(sRet, sAppPath1 & "Format\Quick\")

        '戻り値
        subBackupFiles = True

    End Function

    Public Function subRestoreFiles() As Boolean
        Dim sAppPath1 As String = App6.Path
        Dim sRet As String
        Dim iRet As Integer

        On Error Resume Next

        subRestoreFiles = False

        'APのパス取得
        If VB.Right(sAppPath1, 1) = "\" Then '末尾が\の場合
            sAppPath1 = sAppPath1
        Else '末尾が\でない場合
            sAppPath1 = sAppPath1 & "\"
        End If

        'リストア元の設定
        sAppPath1 = sAppPath1 & "BackupFiles\"

        'バックアップ開始
        Call S110_Get("PATH_PRTFMT_DMLBL", sRet)
        Call CopyDirectory(sAppPath1 & "Format\DM\", sRet)

        Call S110_Get("PATH_PRTFMT_CSTLST", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Okyaku\", sRet)

        Call S110_Get("PATH_PRTFMT_CARLST", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Syaryo\", sRet)

        Call S110_Get("PATH_PRTFMT_BSNMEM", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Syodan\", sRet)

        Call S110_Get("PATH_PRTFMT_RPREST", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Syuri\", sRet)

        Call S110_Get("PATH_PRTFMT_CALASR", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Jibai\", sRet)

        Call S110_Get("PATH_PRTFMT_CALTTL", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Jibaisyukei\", sRet)

        Call S110_Get("PATH_PRTFMT_RGTDOC", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Toroku\", sRet)

        Call S110_Get("PATH_PRTFMT_UKBILL", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Seikyu\", sRet)

        Call S110_Get("PATH_PRTFMT_BYQUIK", sRet)
        Call CopyDirectory(sAppPath1 & "Format\Quick\", sRet)

        '戻り値
        subRestoreFiles = True

    End Function

End Module
