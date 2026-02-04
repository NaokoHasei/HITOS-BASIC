' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Structure SHFILEOPSTRUCT

	Public hwnd As Integer
	Public wFunc As Integer
	Public pFrom As String
	Public pTo As String
	Public fFlags As Short
	Public fAnyOperationsAborted As Short
	Public hNameMappings As Integer
	Public lpszProgressTitle As String
End Structure

'ドライブタイプの定数
Public Enum DriveTypeEnum
	DRIVE_REMOVABLE = 2 'DriveTypeがFDやｶｰﾄﾘｯｼﾞﾃﾞｨｽｸ
	DRIVE_FIXED = 3 'DriveTypeが固定ﾃﾞｨｽｸ
	DRIVE_REMOTE = 4 'DriveTypeがﾈｯﾄﾜｰｸﾄﾞﾗｲﾌﾞ
	DRIVE_CDROM = 5 'DriveTypeがCD-ROM
	DRIVE_RAMDISK = 6 'DriveTypeがRAMﾃﾞｨｽｸ
End Enum

Friend Module modKN03

	'--------------------------------------
	'概要
	'KN03,KN04　共通モジュール
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/15
	'--------------------------------------
	
	Public Const CHG_ON As Short = 1
	'変更あり
	Public Const CHG_OFF As Short = 0
	'変更なし
	
	Public Const CHK_OK As Short = 0
	'チェックＯＫ
	Public Const CHK_NG As Short = 1
	'チェックＮＧ
	
	Public Const PROC_OK As Short = 0
	'正常終了
	Public Const PROC_NG As Short = 1
	'異常終了
	Public Const PROC_CAN As Short = 2
	'キャンセル
	
	Public Const DIV_NOT As Short = 0
	'圧縮後ファイルの分割形式（分割なし）
	Public Const DIV_2HD As Short = 1
	'圧縮後ファイルの分割形式（2HDのフロッピーサイズに分割）
	
	Public RetErrBtn As Short 'メッセージボックスの返り値
	
	'============
	' パス名、ファイル名の指定
	'============
	Public Const MDBFILE_NM As String = "HITOS.MDB"
	'ＭＤＢファイル名"
	Public Const INIFILE_NM As String = "HITOS.INI"
	'環境設定ファイル名"
	Public Const BACKUP_FILE_NM As String = "BACKUP.CAB"
	'バックアップファイル名
	Public Const BACKUP_FILE_NM_FD As String = "BACKUP*.CAB"
	'バックアップファイル名（ＦＤ用）
	Public Const BACKUP_DIV_DATAFILE As String = "BACKCHK.DAT"
	'分割時のデータファイル名
	
	Public DATAFILE_PATH As String = "" 'ＨＩＴＯＳデータフォルダ
	Public IMAGE_PATH As String = "" 'ＨＩＴＯＳ画像フォルダ
	
	Public WORK_TMP_PATH As String = "" '作業用フォルダ１
	Public WORK_ARCHIVE_PATH As String = "" '作業用フォルダ２
	
	Public INPUT_PATH As String = "" '入力のバックアップファイルパス名
	
	Public FD_DRIVE As String = "" 'ＦＤドライブ名
	
	'============
	' ＦＤ分割サイズ
	'============
	Public Const BACKUP_DIV_SIZE As Integer = 1024& * 1024&
	
	'============
	' ドライブ属性
	'============
	Public Const DRV_NOTSET As Short = 0
	Public Const DRV_NETWORKPATH As Short = 1
	Public Const DRV_REMOVABLE As Short = 2
	Public Const DRV_HARDDISK As Short = 3
	Public Const DRV_NETWORKDRIVE As Short = 4
	Public Const DRV_CDROM As Short = 5
	Public Const DRV_RAMDISK As Short = 6
	Public Const DRV_CANTDECIDE As Short = 7
	
	'============
	'ファイルコピーＡＰＩに関する宣言
	'============
	Public Declare Function SHFileOperation Lib "SHELL32" (ByRef lpFileOp As SHFILEOPSTRUCT) As Integer
	Public Const FO_COPY As Short = &H2S
	'ファイルのコピー
	Public Const FO_MOVE As Short = &H1S
	'ファイルの移動
	Public Const FOF_NOCONFIRMATION As Short = &H10S
	'上書き保存の確認なし
	
	'============
	'ファイル分割処理に関する宣言
	'============
	' IGNORED: Public Declare Sub CopyMemory Lib "kernel32" Alias "RtlMoveMemory"  (hpvDest As Any, hpvSource As Any, ByVal cbCopy As Long)
	
	'============
	'エラー処理ＡＰＩに関する宣言
	'============
	Public Declare Function SetErrorMode Lib "kernel32" (ByVal wMode As Integer) As Integer
	
    Public Const SEM_FAILCRITICALERRORS As Short = &H1S

    ' MODIFIED sugisawa Win32 API Structure
#If 0 Then
typedef struct tagOFNA {
   DWORD        lStructSize;
   HWND         hwndOwner;
   HINSTANCE    hInstance;
   LPCSTR       lpstrFilter;
   LPSTR        lpstrCustomFilter;
   DWORD        nMaxCustFilter;
   DWORD        nFilterIndex;
   LPSTR        lpstrFile;
   DWORD        nMaxFile;
   LPSTR        lpstrFileTitle;
   DWORD        nMaxFileTitle;
   LPCSTR       lpstrInitialDir;
   LPCSTR       lpstrTitle;
   DWORD        Flags;
   WORD         nFileOffset;
   WORD         nFileExtension;
   LPCSTR       lpstrDefExt;
   LPARAM       lCustData;
   LPOFNHOOKPROC lpfnHook;
   LPCSTR       lpTemplateName;
   void *        pvReserved;
   DWORD        dwReserved;
   DWORD        FlagsEx;
} OPENFILENAMEA, *LPOPENFILENAMEA;
#End If
	
	'============
	'ファイルを開くダイアログボックス関連
	'============
    <System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)> _
     Friend Structure OPENFILENAME

        Public lStructSize As Integer 'この構造体の長さ
        Public hwndOwner As Integer '呼び出し元ウインドウハンドル
        Public hInstance As Integer 'モジュールのインスタンスハンドル
        Public lpstrFilter As String 'フィルタ文字列
        Public lpstrCustomFilter As String 'ユーザー定義のフィルタ文字列のペア
        Public nMaxCustrFilter As Integer 'lpstrCustomFilterのバッファサイズ
        Public nFilterIndex As Integer 'フィルタコンボボックスの初期インデックス値
        Public lpstrFile As String '選択されたファイル名のフルパス
        Public nMaxFile As Integer 'lpstrFileのバッファサイズ
        Public lpstrFileTitle As String '選択されたファイル名のタイトル
        Public nMaxFileTitle As Integer 'lpstrFileTitleのバッファサイズ
        Public lpstrInitialDir As String '初期フォルダ名
        Public lpstrTitle As String 'ダイアログボックスのタイトル名
        Public flags As Integer 'Flagsの値
        Public nFileOffset As Short 'lpstrFileの最後の \までのオフセット値
        Public nFileExtension As Short '拡張子までのオフセット値
        Public lpstrDefExt As String 'ファイル名の入力時、拡張子が省略された時の拡張子
        Public lCustrData As Integer 'OSがlpfnHookで指定されたフック関数に渡すデータ
        Public lpfnHook As Integer 'メッセージを処理するフック関数のポインタ
        Public lpTemplateName As String
        Public pvReserved As Integer
        Public dwReserved As Integer
        Public FlagsEx As Integer
    End Structure

	'「ファイルを開く」コモンダイアログを呼び出すＡＰＩ
	Private Declare Function GetOpenFileName Lib "comdlg32.dll" Alias "GetOpenFileNameA" (ByRef pOpenfilename As modKN03.OPENFILENAME) As Integer
	
	'Flagsに設定する値
	'ファイル名リストボックスで複数選択を可能にする
	Private Const OFN_ALLOWMULTISELECT As Short = &H200S
	'現在存在しないファイルを作成するかを確認する
	Private Const OFN_CREATEPROMPT As Short = &H2000S
	'ファイル名の拡張子とlpstrDefExtで指定された拡張子が異なる
	Private Const OFN_EXTENSIONDIFFERENT As Short = &H400S
	'既存のファイルだけ入力できるようにする
	Private Const OFN_FILEMUSTEXIST As Short = &H1000S
	'[読み取り専用]チェックボックスを表示しない
	Private Const OFN_HIDEREADONLY As Short = &H4S
	'ダイアログボックスを開いたときに現在のディレクトリを表示する
	Private Const OFN_NOCHANGEDIR As Short = &H8S
	'読み取り専用属性を持たず、読み取り専用フォルダにないファイルを取得する
	Private Const OFN_NOREADONLYRETURN As Short = &H8000S
	'無効な文字を含むファイル名を指定出来るようにする
	Private Const OFN_NOVALIDATE As Short = &H100S
	'選択したファイルが存在する場合の上書確認する
	Private Const OFN_OVERWRITEPROMPT As Short = &H2S
	'無効なパスを入力したときに警告メッセージを表示する
	Private Const OFN_PATHMUSTEXIST As Short = &H800S
	'[読み取り専用]チェックボックスをオンにする
	Private Const OFN_READONLY As Short = &H1S
	'共有違反エラーを無視する
	Private Const OFN_SHAREAWARE As Short = &H4000S
	'ダイアログ ボックスに [ヘルプ] ボタンを表示する
	Private Const OFN_SHOWHELP As Short = &H10S
	'エクスプローラに似たダイアログボックスにする
	Private Const OFN_EXPLORER As Integer = &H80000I
	'ショートカットを実行しない
	Private Const OFN_NODEREFERENCELINKS As Integer = &H100000I
	'長いファイル名を使用する
	Private Const OFN_LONGNAMES As Integer = &H200000I
	Private Const MAX_PATH As Short = 255
	
	Public Const pncGET_FILE_NAME_FULL_PATH As Short = 0
	' フルパスを取得
	Public Const pncGET_FILE_NAME_PATH_ONLY As Short = 1
	' パスのみを取得
	Public Const pncGET_FILE_NAME_FILE_ONLY As Short = 2
	' ファイル名のみを取得
	
	'============
	'デスクトップフォルダ取得関連
	'============
	Private Declare Function SHGetSpecialFolderLocation Lib "SHELL32" (ByVal hwnd As Integer, ByVal nFolder As Integer, ByRef ppidl As Integer) As Integer
	
	Private Declare Function SHGetPathFromIDList Lib "SHELL32" Alias "SHGetPathFromIDListA" (ByVal ppidl As Integer, ByVal pszPath As String) As Integer
	
	Private Const CSIDL_DESKTOP As Short = &H0S
	
	'============
	'ドライブ取得関連
	'============
	
	'全ての論理ドライブ文字列を取得する関数
	Public Declare Function GetLogicalDriveStringsA Lib "kernel32" (ByVal nBufferLength As Integer, ByVal lpBuffer As String) As Integer
	
	'指定ドライブのタイプを取得する関数
	Public Declare Function GetDriveTypeA Lib "kernel32" (ByVal nDrive As String) As Integer
	
	'--------------------------------------
	'概要
	'「ファイルを開く」ダイアログボックス表示
	'隠しファイルは検索対象外。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sReturnPath        ,O,選択したパスを保存(返り値格納用)
	'hwnd               ,I,フォームのウインドウハンドル
	'nGetType           ,I,取得タイプ（pncGET_FILE_NAME_FULL_PATH：フルパス、pncGET_FILE_NAME_PATH_ONLY：パスのみ、pncGET_FILE_NAME_FILE_ONLY：ファイル名のみ）
	'sTitle             ,I,タイトル（例: "ファイルを選択してください"）
	'sInitialDir        ,I,初期ディレクトリ(ないときは vbNullStringを指定)（例: "C:\tmp"）
	'sInitialFile       ,I,初期ファイル名(ないときは vbNullStringを指定)（例: "xxx.txt"）
	'sFilter            ,I,フィルタ文字列（例： "ﾃｷｽﾄ (*.txt,*.csv)" & vbNullChar & "*.txt;*.csv" & vbNullChar & "全てのﾌｧｲﾙ (*.*)" & vbNullChar & "*.*"）
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function plAPI_GetFileName(ByRef sReturnPath As String, ByRef hwnd As Integer, ByRef nGetType As Short, ByRef sTitle As String, ByRef sInitialDir As String, ByRef sInitialFile As String, ByRef sFilter As String) As Integer
		Dim GetFileName As modKN03.OPENFILENAME
		Dim lngRet As Integer
		Dim sFullPath As String = ""
		Dim sPathOnly As String = ""
		Dim sFileOnly As String = ""
		Dim sBuf As String = ""
		
		On Error GoTo ErrorProcDriveNotReady
		
		If Len6(sInitialDir) = 0 Then
			sInitialDir = GetDeskTopFolder()
		End If
		'デフォルトディレクトリにアクセスできるかをチェック
		sBuf = Dir6(sInitialDir, FileAttribute.Directory)
		
		On Error GoTo 0
		'コモンダイアログを呼び出す
		With GetFileName
			'構造体の長さ
            .lStructSize = System.Runtime.InteropServices.Marshal.SizeOf(GetFileName)
			'呼び出し元ウインドウハンドル
			.hwndOwner = hwnd
			'モジュールのインスタンスハンドル
			'Accessの場合、 .hInstance = 0
			.hInstance = App6.hInstance
			'フィルタ文字列
			.lpstrFilter = sFilter
			'lpstrCustomFilterのバッファサイズ
			.nMaxCustrFilter = 0%
			'フィルタコンボボックスの初期インデックス値
			.nFilterIndex = 0
			'選択されたファイル名のフルパス(または初期ファイル名の指定)
			.lpstrFile = sInitialFile & String6(MAX_PATH - Len6(sInitialFile), 0)
			'lpstrFileのバッファサイズ
			.nMaxFile = MAX_PATH
			'選択されたファイル名のタイトル
			.lpstrFileTitle = String6(MAX_PATH, 0)
			'lpstrFileTitleのバッファサイズ
			.nMaxFileTitle = MAX_PATH + 1
			'初期フォルダ名
			.lpstrInitialDir = sInitialDir
			'ダイアログボックスのタイトル名
            .lpstrTitle = sTitle
            ' MODIFIED sugisawa no change dir
			'Flagsの値
            .flags = OFN_HIDEREADONLY Or OFN_OVERWRITEPROMPT Or OFN_NOCHANGEDIR
			'ファイル名の入力時、拡張子が省略された時の拡張子
			.lpstrDefExt = "mdb"
		End With
		
		'存在するファイルを選択するまでループ
		Do Until Len6(sReturnPath) > 0
			'ＡＰＩコール
			plAPI_GetFileName = GetOpenFileName(GetFileName)
			
			'キャンセル時
			If plAPI_GetFileName = 0 Then
				Exit Function
				'通常時
            Else
                ' MODIFIED sugisawa start
                sFullPath = GetFileName.lpstrFile
                sFileOnly = System.IO.Path.GetFileName(sFullPath)
                sPathOnly = System.IO.Path.GetDirectoryName(sFullPath)

                'sFullPath = Mid(GetFileName.lpstrFile, 1, InStr(GetFileName.lpstrFile, ControlChars.NullChar) - 1)
                'sPathOnly = StrConv6(LeftB6(StrConv6(GetFileName.lpstrFile, VBA.VbStrConv.vbFromUnicode), GetFileName.nFileOffset), VBA.VbStrConv.vbUnicode)
                'sFileOnly = Mid(GetFileName.lpstrFileTitle, 1, InStr(GetFileName.lpstrFileTitle, ControlChars.NullChar) - 1)

                '返り値のタイプ指定により分岐して返り値を設定
                Select Case nGetType
                    'フルパス
                    Case pncGET_FILE_NAME_FULL_PATH
                        sReturnPath = sFullPath
                        'パス名のみ
                    Case pncGET_FILE_NAME_PATH_ONLY
                        sReturnPath = sPathOnly
                        'ファイル名のみ
                    Case pncGET_FILE_NAME_FILE_ONLY
                        sReturnPath = sFileOnly
                End Select
				
			End If
		Loop
		Exit Function
		
ErrorProcDriveNotReady:
		'ドライブの準備ができていないときの処理
		sInitialDir = GetDeskTopFolder()
		Resume Next
	End Function

	'--------------------------------------
	'概要
	'デスクトップフォルダの取得
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function GetDeskTopFolder() As String
		
		Dim lngRet As Integer
		Dim lngBuff As Integer
		Dim strBuff As New VB6FixedString(256)
		
		lngRet = SHGetSpecialFolderLocation(0%, CSIDL_DESKTOP, lngBuff)
		lngRet = SHGetPathFromIDList(lngBuff, strBuff.Value)
		Return VB.Left(strBuff.Value, InStr(strBuff.Value, ControlChars.NullChar) - 1)
		
	End Function

	'--------------------------------------
	'概要
	'ファイル操作処理
	'コピー先の空き容量を調査し、不足する場合はメッセージを出力する。コピー中ダイアログボックスを表示する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sOldDirpath        ,I,コピー（移動）元ファイルパス
	'sNewDirpath        ,I,コピー（移動）先ファイルパス
	'nProcType          ,I,処理種別（省略可。省略時はコピー）（FO_COPY：コピー、FO_MOVE：移動）
	'返り値             ,O,（0：正常終了、1：異常終了、2：キャンセル、3：容量不足）
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function bas_FileOpe(ByRef sOldDirpath As String, ByRef sNewDirpath As String, Optional ByRef nProcType As Short = FO_COPY) As Short
		
		On Error GoTo Err_Syori
		
		Dim nRet As Short
		Dim SH As SHFILEOPSTRUCT
		Dim oDrv As Object = Nothing
		Dim oFso As Object = CreateObject6("Scripting.FileSystemObject")
		Dim sDrvPath As String = VB.Left(sNewDirpath, 3)
		Dim sDrvName As String = ""
		
		'コピー先ドライブの設定
		oDrv = oFso.GetDrive(sDrvPath)
		
		'コピー（移動）先の空き領域確認
		If (FileLen(sOldDirpath) > oDrv.FreeSpace) Then
			Return 3
		Else
			With SH
				.hwnd = 0
				.wFunc = nProcType
				.pFrom = sOldDirpath
				.pTo = sNewDirpath
				.fFlags = FOF_NOCONFIRMATION '上書き保存の確認なし
				.fAnyOperationsAborted = 1
			End With
			
			nRet = SHFileOperation(SH)
			If nRet = PROC_OK Then
				Return PROC_OK
			Else
				If SH.fAnyOperationsAborted = 1 Then
					Return PROC_CAN
				Else
					GoTo Err_Syori
				End If
			End If
		End If
		
		Exit Function
		
Err_Syori:
		'異常終了の戻り値をセット
		bas_FileOpe = PROC_NG
		'コピーしかけのファイルが存在する場合、削除する
		Call pKill(sNewDirpath)
		
	End Function

	'--------------------------------------
	'概要
	'ファイル削除
	'指定されたファイルを強制削除する。
	'通常の Kill ではファイルがないときにエラーになるのを回避するために使用。読み取り専用ファイルは削除不可。
	'担当者
	'
	'ﾊﾟﾗﾒｰﾀ
	'sFileName          ,I,削除ファイル名（ワイルドカード指定も可能）
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Sub pKill(ByRef sFileName As String)
		On Error Resume Next
		'ファイルがあるとき
		If Len6(Dir6(sFileName)) > 0 Then
			'ファイル削除
			Kill((sFileName))
		End If
	End Sub

	'--------------------------------------
	'概要
	'タイプ別ドライブ検索
	'通常の Kill 指定されたタイプのドライブを取得する。
	'担当者
	'
	'ﾊﾟﾗﾒｰﾀ
	'lDriveType         ,I,ドライブの種類（次の定数から指定）
	'　　　　　　　　　　　DRIVE_REMOVABLE  ＦＤやカートリッジディスク
	'　　　　　　　　　　　DRIVE_FIXED      固定ディスク
	'　　　　　　　　　　　DRIVE_REMOTE     ネットワークドライブ
	'　　　　　　　　　　  DRIVE_CDROM      ＣＤ－ＲＯＭ
	'　　　　　　　　　　  DRIVE_RAMDISK    ＲＡＭディスク
	'返り値 　           ,O,（該当ドライブ名を列挙した文字列）（例）A,B,D ドライブが該当のとき "A:\B:\D:\"
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function psDriveSerachOnType(ByRef lDriveType As DriveTypeEnum) As String
		Dim piCnt As Short 'ｶｳﾝﾀ変数
		Dim plDriveNum As Integer 'ﾄﾞﾗｲﾌﾞ数の格納変数
		Dim pcDrives As New VB6FixedString(1000) '全ﾄﾞﾗｲﾌﾞ文字列の格納変数
		Dim pcDriveName As String = "" '1ﾄﾞﾗｲﾌﾞ文字列の格納変数
		Dim pcBuf As String = "" 'ﾄﾞﾗｲﾌﾞ文字列の格納変数
		
		'ﾄﾞﾗｲﾌﾞのｸﾘｱ
		'全ての論理ﾄﾞﾗｲﾌﾞ文字列の取得
		plDriveNum = GetLogicalDriveStringsA(1000, pcDrives.Value)
		'関数がｴﾗｰのとき
		If plDriveNum = 0 Then
			'処理の終了
			Return ""
		End If
		'ﾄﾞﾗｲﾌﾞ数の取得
		plDriveNum /= 4
		'ﾄﾞﾗｲﾌﾞ数の数だけLoop
		For piCnt = 0 To plDriveNum - 1
			'1ﾄﾞﾗｲﾌﾞの取得
			pcDriveName = Mid(pcDrives.Value, (piCnt * 4 + 1), 3)
			
			'1ﾄﾞﾗｲﾌﾞのﾀｲﾌﾟが指定されたタイプのドライブのとき
			If GetDriveTypeA(pcDriveName) = lDriveType Then
				'ドライブ名を追加
				pcBuf &= pcDriveName
			End If
		Next
		
		'ドライブ名を大文字に変換
		pcBuf = UCase(pcBuf)
		'返り値にFDﾄﾞﾗｲﾌﾞを設定
		Return pcBuf
		
	End Function

	'--------------------------------------
	'概要
	'文字列出現回数カウント
	'ARG1にARG2がいくつ含まれるかを返す
	'担当者
	'
	'ﾊﾟﾗﾒｰﾀ
	'ARG1               ,I,検索される文字列
	'ARG2               ,I,検索する文字列
	'返り値 　           ,O,ARG2が含まれる数
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function plInStrCount(ByRef sStr As String, ByRef sSearch As String) As Integer
		Dim lSearchPoint As Integer = 1 '文字列の検索位置用
		
		'置換数の初期化
		plInStrCount = 0
		'文字列の検索位置を設定
		'文字列の終端まで繰り返し
		Do Until (lSearchPoint > Len6(sStr))
			'検索文字の位置を取得
			lSearchPoint = InStr(lSearchPoint, sStr, sSearch)
			'検索文字が検出されなかったとき
			If lSearchPoint = 0 Then
				'' ループ終了
				Exit Do
			End If
			'置換数を1加算
			plInStrCount = plInStrCount + 1
			'文字列の検索位置を移動
			lSearchPoint += Len6(sSearch)
		Loop
	End Function

	'--------------------------------------
	'概要
	'後ろから検索する InStr関数
	'ARG1にARG2がいくつ含まれるかを返す
	'担当者
	'
	'ﾊﾟﾗﾒｰﾀ
	'ARG1               ,I,検索対象となる文字列
	'ARG2               ,I,ARG1内で検索する文字列
	'返り値 　          ,O,見つかった文字列の位置（見つからなかった場合は 0）
	'履歴
	'       新規作成    2001/08/28
	'--------------------------------------
	Public Function plRevInStr(ByRef sBuf As String, ByRef sSubBuf As String) As Integer
		Dim lLoopCnt As Integer
		Dim lLoopMax As Integer = Len6(sBuf)
		
		' 検索対象文字列の長さ取得
		' 文字列内を検索
		For lLoopCnt = 1 To lLoopMax
			' 見つかった場合はループをぬける
			If InStr(VB.Right(sBuf, lLoopCnt), sSubBuf) > 0 Then Exit For
		Next
		
		' 見つかった位置を返す
		Return lLoopMax - lLoopCnt + 1
	End Function

End Module
