' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic
Imports System.Reflection

Friend Module mdlMN_main

	'---------------------------------------------------------------------------------------------------
	'概要
	'   メインＥＸＥの共通モジュール
	'担当者
	'   太田知克
	'履歴
	'   2001/8/29   新規作成
	'---------------------------------------------------------------------------------------------------
	
	Private Declare Function GetSystemDirectory Lib "kernel32" Alias "GetSystemDirectoryA" (ByVal lpBuffer As String, ByVal nSize As Integer) As Integer
	
	'定数
	Public Const VERSIONFILENM As String = "HITOS.ver"
	'バージョンチェックファイル
	Public Const PARAM_PATHSYSMDB As String = "PATH_SYSMDB"
	'システムデータベースパスの設定ファイルパラメータ名
	Public Const PARAM_AUTOBACKUP As String = "AUTOBACKUP"
	Public Const PARAM_PATH_BACKUPAUTO1 As String = "PATH_BACKUPAUTO1"
	Public Const PARAM_PATH_BACKUPAUTO2 As String = "PATH_BACKUPAUTO2"
	Public Const PARAM_PATH_BACKUPBEFORE As String = "PATH_BACKUPBEFORE"
	Public Const PARAM_DATE_BACKUPBEFORE As String = "DATE_BACKUPBEFORE"
	Public Const PARAM_FILE_BACKUPBEFORE As String = "FILE_BACKUPBEFORE"
	Public Const PARAM_DIV_BACKUPBEFORE As String = "DIV_BACKUPBEFORE"
	Public Const PARAM_PATH_HOPSDATA As String = "PATH_HOPSDATA"
	Public Const PARAM_PATH_PRTFMT_DMLBL As String = "PATH_PRTFMT_DMLBL"
	Public Const PARAM_PATH_PRTFMT_CSTLST As String = "PATH_PRTFMT_CSTLST"
	Public Const PARAM_PATH_PRTFMT_CARLST As String = "PATH_PRTFMT_CARLST"
	Public Const PARAM_PATH_PRTFMT_BSNMEM As String = "PATH_PRTFMT_BSNMEM"
	Public Const PARAM_PATH_PRTFMT_RPREST As String = "PATH_PRTFMT_RPREST"
	Public Const PARAM_PATH_PRTFMT_CALASR As String = "PATH_PRTFMT_CALASR"
	Public Const PARAM_PATH_PRTFMT_CALTTL As String = "PATH_PRTFMT_CALTTL"
	Public Const PARAM_PATH_PRTFMT_RGTDOC As String = "PATH_PRTFMT_RGTDOC"
	Public Const PARAM_PATH_PRTFMT_UKBILL As String = "PATH_PRTFMT_UKBILL"
	Public Const PARAM_PATH_PRTFMT_BYQUIK As String = "PATH_PRTFMT_BYQUIK"
	Public Const AUTOBACKUP_FNM As String = "AUTOBACKUP"
	'自動バックアップファイル名
	Public Const AUTOBACKUP_FNMSFX As String = "cab"
	'自動バックアップファイル名拡張子
	Public Const SYSMDBNAME As String = "HITOS.MDB"
	'システムデータベースファイル名
	Public Const TMPMDBNAME As String = "HITOSTMP.MDB"
	'作業用ＭＤＢ名
	Public Const INIFILENM As String = "HITOS.ini"
	'設定ファイル名
	Public Const MSGFILENM As String = "HITOS.msg"
	'メッセージファイル名
	Public Const SYS_MDB_IKO As String = "HITOSSMI.EXE"
	'システムＭＤＢ移行ＡＰ
	Public Const TMP_MDB_IKO As String = "HITOSSMI.EXE"
	'一時ＭＤＢ移行ＡＰ
	Public Const PARAM_EXEC_CMDLINE As String = "HITOS_HAND_OVER"
	
	Public Const MSGTXT_CREATEHITOSINSTANCE As String = "DLLの読み込みに失敗しました。"
	
	'変数
	Public flgInitLogin As Boolean '初回ログインフラグ
	Public ZZ00_com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	'モジュール名
	Private Const MDLNM As String = "mdlMN_main"
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   メインＥＸＥ実行時に呼ばれる関数。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/27   新規作成
	'---------------------------------------------------------------------------------------------------
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する

		' MODIFIED esaki
		If InitializeFormChaining6() Then Exit Sub

        Dim asmCom As Assembly

		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Const FUNCNM As String = "Main"
		
		'初期設定
		flgInitLogin = False '初回ログインフラグを初期化

        'modified yukuta start
		'2重起動チェック
        'If App6.PrevInstance = True Then
        '	MsgBox6(MSGTXT_PREVINSTANCE, MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
        '	Call CloseDatabase() 'データベースクローズ
        '	Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '自アプリケーション終了
        'End If
        Dim mutex As System.Threading.Mutex = New System.Threading.Mutex(False, "HITOS")
        If mutex.WaitOne(0, False) = False Then
            MsgBox6(MSGTXT_PREVINSTANCE, MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
            Return
        End If
        'modified yukuta end

		Ret = RegisterDlls()
		If Ret <> GRETVAL_OK Then
            'modified yukuta 
            mutex.ReleaseMutex()
            Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '自アプリケーション終了
		End If
		
		'共通関数オープン
        'ZZ00_com = CreateObject6("hitoscom.Common") '共通関数インスタンス作成
        asmCom = Assembly.LoadFrom("hitoscom.dll")
        ZZ00_com = asmCom.CreateInstance("hitoscom.Common")

		If Err.Number <> 0 Then '実行時エラー発生時
			MsgBox6(MSGTXT_CREATEHITOSINSTANCE, MsgBoxStyle.Critical + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
			Call CloseDatabase() 'データベースクローズ
            'modified yukuta 
            mutex.ReleaseMutex()
            Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG) '自アプリケーション終了
		End If
		
		'システム構成ファイルチェック
		Ret = CheckFileVar() 'システム構成ファイルのチェックを行う
		
		If Ret <> GRETVAL_OK Then 'エラー発生時
			Call CloseDatabase() 'データベースクローズ
            'modified yukuta 
            mutex.ReleaseMutex()
            Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '自アプリケーション終了
		End If
		
        frmMN01.Show(VBRUN.FormShowConstants.vbModeless) 'メニュー画面を表示する

        Dim Num As Integer
        Do
            DoEvents6()
            Num = DoEvents6() 'フォームの状態を取得
            Num = System.Windows.Forms.Application.OpenForms.Count
            If Num <> 0 Then 'フォームがアンロードされた場合
                System.Threading.Thread.Sleep((100))
                System.Windows.Forms.Application.DoEvents()
            Else
                Exit Do
            End If
        Loop

        'modified yukuta 
        mutex.ReleaseMutex()

    End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   データベースオープン
	'   データベースをオープンし、共通関数のインスタンスを作成する
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , 0:成功、1:ロックエラー、2:共通関数作成エラー、3:その他エラー
	'履歴
	'   2001/10/10  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function OpenDatabase() As Short
		
		Dim RST As ADODB.RecordSet 'ＤＢアクセス用レコードセット
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		
		Dim FileVerMaj As Integer 'メジャーバージョン
		Dim FileVerMin As Integer 'マイナーバージョン
		Dim FileVerMin2 As Integer 'マイナー２バージョン
		Dim FileVerRev As Integer 'リビジョン
		Dim procID As Object = Nothing 'プロセスID
		Dim cHandle As Integer '実行プログラムのハンドル
		Dim cLPDWORD As Integer
		Dim bret As Boolean '論理型の処理結果
		Dim ComvFg As Boolean '2002/05/27 追加 日立INS 松本 HIT2-0006対応
		Dim MsgID As String = "" '2002/05/27 追加 日立INS 松本 HIT2-0006対応
		
		Const FUNCNM As String = "OpenDatabase"
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		'2002/05/27 ↓追加 日立INS 松本 HIT2-0006対応
		Do
			ComvFg = True
			MsgID = ""
			
			'データベースクローズ処理
			'システムデータベースクローズ
			If gdbSysConnection IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
				gdbSysConnection.Close() '閉じる
				gdbSysConnection = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'作業用データベースクローズ
			If gdbTmpConnection IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
				gdbTmpConnection.Close() '閉じる
				gdbTmpConnection = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'データベースオープン処理
			'システムデータベースオープン(共有モード)
			Ret = ZZ00_com.com_dbStartSession(0, gdbSysConnection, 0) 'システムデータベース接続オブジェクトインスタンス作成
			If Ret = 1 Then 'データベースがロック中の場合
				ZZ00_com.com_showMessage("K000E19", 0, btnret, "ログイン")
				Return 1 '異常終了
			ElseIf Ret <> 0 Then 'ロック以外のエラーの場合
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Err.Number, "セッションオープン異常(システム)" & Ret)
				Return 3 '異常終了
			End If
			
			'作業用データベースオープン(共有モード)
			Ret = ZZ00_com.com_dbStartSession(1, gdbTmpConnection, 0) '作業用データベース接続オブジェクトインスタンス作成
			If Ret = 1 Then 'データベースがロック中の場合
				ZZ00_com.com_showMessage("K000E19", 0, btnret, "ログイン")
				Return 1 '異常終了
			ElseIf Ret <> 0 Then 'ロック以外のエラーの場合
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Err.Number, "セッションオープン異常(作業用)" & Ret)
				Return 3 '異常終了
			End If
			
			'データベースのバージョンチェック
			'作業用データベースのバージョンチェック
			Ret = ZZ00_com.Get_File_Ver(TMPMDBNAME, FileVerMaj, FileVerMin, FileVerMin2, FileVerRev)
			If Ret <> GRETVAL_OK Then '失敗
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バージョン情報取得共通関数(" & TMPMDBNAME & ")")
				Return GRETVAL_NG 'その他エラー
			End If
			Ret = ZZ00_com.com_makNewRecordset(gdbTmpConnection, "SELECT ver FROM MTB_VER", "", RST)
			If Ret = 2 Or Ret = 3 Then
				Ret = ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "一時データベースの版数がわかりません")
				Return GRETVAL_NG 'その他エラー
			End If
			'///// 2005/01/20 江崎 Ver4.00 リビジョンアップ 対応_S/////
			'マイナーバージョン2＆リビジョンも参照(Ver2.01から)　形式「0.000」
			If RST.Fields("Ver").Value <> FileVerMaj & "." & FileVerMin & FileVerMin2 & FileVerRev Then 'バージョン違い
				'///// 2005/01/20 江崎 Ver4.00 リビジョンアップ 対応_E/////
				ComvFg = False
				MsgID = "K000Q33"
			End If
			
			'システムデータベースのバージョンチェック
			Ret = ZZ00_com.Get_File_Ver(SYSMDBNAME, FileVerMaj, FileVerMin, FileVerMin2, FileVerRev)
			If Ret <> GRETVAL_OK Then '失敗
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バージョン情報取得共通関数(" & SYSMDBNAME & ")")
				Return GRETVAL_NG 'その他エラー
			End If
			Ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, "SELECT ver FROM MTB_VER", "", RST)
			If Ret = 2 Or Ret = 3 Then
				Ret = ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "システムデータベースの版数がわかりません")
				Return GRETVAL_NG 'その他エラー
			End If
			'///// 2002/11/26 江崎 Ver2.01 リビジョンアップ 対応_S/////
			'マイナーバージョン2＆リビジョンも参照(Ver2.01から)　形式「0.000」
			If RST.Fields("Ver").Value <> FileVerMaj & "." & FileVerMin & FileVerMin2 & FileVerRev Then
				ComvFg = False
				MsgID = "K000Q32"
			End If
			'///// 2002/11/26 江崎 Ver2.01 リビジョンアップ 対応_E/////
			
			If ComvFg = True Then 'バージョンOK
				Exit Do
			End If
			
			'データベースクローズ処理
			'システムデータベースクローズ
			If gdbSysConnection IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
				gdbSysConnection.Close() '閉じる
				gdbSysConnection = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			'作業用データベースクローズ
			If gdbTmpConnection IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
				gdbTmpConnection.Close() '閉じる
				gdbTmpConnection = Nothing '破棄する
				Err.Clear() 'すでに閉じているがNothingではなかった場合
			End If
			
			Ret = ZZ00_com.com_showMessage(MsgID, 0, btnret)
			If btnret = MsgBoxResult.Yes Then
				procID = Shell(App6.Path & "\" & SYS_MDB_IKO & Space(1) & PARAM_EXEC_CMDLINE, AppWinStyle.NormalFocus)
				If Err.Number <> 0 Then '実行時エラー発生時
					ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "SYSMDB移行起動失敗:" & SYS_MDB_IKO)
					Return 3
				End If
				
				cHandle = OpenProcess(&H401, CShort(False), procID) 'プロセスのハンドルを取得
				If cHandle = 0 Then '実行時エラー発生時
					Call ZZ00_com.com_showMessage("K000W02", 0, btnret, MDLNM, FUNCNM, Err.Number, "プロセス起動失敗:" & SYS_MDB_IKO)
					Return 3
				End If
				Do '起動AP終了までループ
					Call System.Threading.Thread.Sleep(100)
					DoEvents6()
					bret = GetExitCodeProcess(cHandle, cLPDWORD)
					If bret = True Then
						If cLPDWORD <> &H103 Then 'プロセスが終了したとき
							Exit Do
						End If
					End If
				Loop
			Else
				Ret = ZZ00_com.com_showMessage("K000W42", 0, btnret)
				Return 3
			End If
		Loop
		'2002/05/27 ↑追加 日立INS 松本 HIT2-0006対応
		
		'2002/05/27 ↓削除 日立INS 松本 HIT2-0006対応
		'2002/05/27 ↑削除 日立INS 松本 HIT2-0006対応
		
		Return GRETVAL_OK '正常終了
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   データベースクローズ
	'   データベースをクローズし、共通関数のインスタンスを破棄する
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/10  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub CloseDatabase()
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		'システムデータベースクローズ
		If gdbSysConnection IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
			gdbSysConnection.Close() '閉じる
			gdbSysConnection = Nothing '破棄する
		End If
		
		'作業用データベースクローズ
		If gdbTmpConnection IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
			gdbTmpConnection.Close() '閉じる
			gdbTmpConnection = Nothing '破棄する
		End If
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   パスの末尾に”￥”を付与する
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   myPath          , I , Path文字列
	'   戻り値          , O , 修正後Path文字列
	'履歴
	'   2001/9/13   新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function convCorrectPath(ByVal myPath As String) As String
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		If myPath = "" Then '文字列長が0文字の時
			Return "" '0文字として返却
		Else
			If VB.Right(myPath, 1) = "\" Then '右1文字が"\"
				Return myPath
			Else '右1文字が"\"でない
				Return myPath & "\"
			End If
		End If
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   システム構成ファイルチェック
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O ,
	'履歴
	'   2001/9/13   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function CheckFileVar() As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim File_Name As String = "" 'Dir関数の受取用ワーク
		Dim sTmp As String = ""
		Dim Dir_Name As String = convCorrectPath(App6.Path)
		Const FUNCNM As String = "CheckFileVar"
		
		'初期処理
		'Exeファイルパス取得
		
		'ディレクトリ存在チェック
		Ret = CheckDir(Dir_Name, DR_NAME_TMP) '一時ディレクトリ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckDir(Dir_Name, DR_NAME_ARC) 'アーカイブディレクトリ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckDir(Dir_Name, DR_NAME_RPT) 'レポートディレクトリ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		'Exe存在＆バージョンチェック
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_MNU_name) 'メニュー
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_COM_Name) '共通関数
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_RES_Name) '共通リソース
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_SUB_Name) '共通画面
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_BUS_Name) 'ＢＵＳ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_REP_Name) 'ＲＥＰ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_CST_Name) 'ＣＳＴ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_RPT_Name) 'ＲＰＴ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_SYS_Name) 'ＳＹＳ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_URK_name) 'URK
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_SPY_name) 'ＳＰＹ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_RST_name) 'ＲＳＴ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_QUK_name) 'ＱＵＫ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Ret = CheckExeAndDll(Dir_Name, AP_NAME_BUY_Name) 'BUY
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		'レジストリ
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATHSYSMDB)) 'システムデータベース格納位置取得
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "データベースの格納位置がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "データベースの格納場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_AUTOBACKUP)) '自動バックアップ先
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自動バックアップ有無がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_BACKUPAUTO1)) '自動バックアップ先
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自動バックアップ先１がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_BACKUPAUTO2)) '自動バックアップ先
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自動バックアップ先２がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_BACKUPBEFORE)) '前回バックアップ場所
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "前回バックアップ場所がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_DATE_BACKUPBEFORE)) '前回バックアップ場所
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "前回バックアップ日付がわかりません")
			Return GRETVAL_CHKERR
		End If

		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_FILE_BACKUPBEFORE)) '前回バックアップ場所
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "前回バックアップファイル名がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_DIV_BACKUPBEFORE)) '前回バックアップ場所
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バックアップ有無がわかりません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_HOPSDATA))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "ＨＯＰＳデータ場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "ＨＯＰＳデータ場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_DMLBL))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "ＤＭＬＢＬデータ場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "ＤＭＬＢＬデータ場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_CSTLST))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "お客様一覧ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "お客様一覧ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If

		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_CARLST))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "商談メモファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "商談メモファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_BSNMEM))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "修理見積票ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "修理見積票ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_RPREST))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責保険証帳票ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責保険証帳票ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_CALASR))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責集計表帳票ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責集計表帳票ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_CALTTL))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責集計表帳票ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "自賠責集計表帳票ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_RGTDOC))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "登録書類ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "登録書類ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_UKBILL))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "請求書ファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "請求書ファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATH_PRTFMT_BYQUIK))
		If File_Name = "\" Then '位置がわからないとき
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "クイックファイルの場所がわかりません")
			Return GRETVAL_CHKERR
		Else
			sTmp = Dir6(File_Name, FileAttribute.Directory)
			If Len6(sTmp) = 0 Then
				ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "クイックファイルの場所にアクセスできません")
				Return GRETVAL_CHKERR
			End If
		End If
		
		'データベース
		If Len6(Dir6(App6.Path & "\" & DB_NAME_WRK)) = 0 Then '作業用データベースが存在しない場合
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "作業用データベースがありません")
			Return GRETVAL_CHKERR
		End If
		
		File_Name = convCorrectPath(ZZ00_com.Get_Key_Value(PARAM_PATHSYSMDB)) 'システムデータベース格納位置取得
		If Len6(Dir6(File_Name & DB_NAME_SYS)) = 0 Then 'システムデータベースが存在しない場合
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "データベースが見つかりません")
			Return GRETVAL_CHKERR
		End If
		
		'イメージディレクトリ
		Ret = CheckDir(File_Name, "image") 'イメージディレクトリ
		If Ret <> GRETVAL_OK Then '実行時エラー発生時
			Return Ret
		End If
		
		Return GRETVAL_OK
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   ディレクトリチェック
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , 0:正常、1:異常
	'履歴
	'   2001/10/10  新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function CheckDir(ByVal DirPath As String, ByVal DirName As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim btnret As Short '押ボタン値格納用
		Const FUNCNM As String = "CheckDir"
		
		If Len6(Dir6(DirPath & DirName, FileAttribute.Directory)) = 0 Then 'ディレクトリが存在しない場合
			MkDir(DirPath & DirName) 'ディレクトリを作成
		End If
		
		If Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Err.Number, "ディレクトリ作成(" & DirName & ")")
			Return GRETVAL_NG '異常
		End If
		
		Return GRETVAL_OK '正常
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   実行ファイル＆DLLチェック
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , 0:正常、1:異常、2:チェックエラー
	'履歴
	'   2001/10/10  新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function CheckExeAndDll(ByVal FilePath As String, ByVal FileName As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Integer '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim Dummy As Integer 'ダミー
		Dim InfoSize As Integer 'バージョン情報バッファサイズ
		Dim InfoBuffer() As Byte 'バージョン情報バッファ
		Dim PtrBuffer As Integer 'バージョン情報ポインタ
		Dim LenBuffer As Integer 'バージョン情報サイズ
		Dim VerInfo As VS_FIXEDFILEINFO 'デコード後バージョン情報
		Dim FileVerMaj As Integer 'メジャーバージョン
		Dim FileVerMin As Integer 'マイナーバージョン
		Dim FileVerMin2 As Integer 'マイナー２バージョン
		Dim FileVerRev As Integer 'リビジョン
		Const FUNCNM As String = "CheckExeAndDll"
		
		'ファイル存在チェック
		If Len6(Dir6(FilePath & FileName)) = 0 Then 'ファイルが存在しない場合
			ZZ00_com.com_showMessage("K000W03", 0, btnret, MDLNM, FUNCNM, Err.Number, FileName & "がありません")
			Return GRETVAL_CHKERR 'ファイルなしエラー
		End If
		
		'バージョンチェック
		'バージョン情報取得(現存ファイルより)
		InfoSize = GetFileVersionInfoSize(FilePath & FileName, Dummy) 'バージョン情報バッファ長取得
		If InfoSize = 0 Then '失敗
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, InfoSize, "バージョン情報バッファ長取得(" & FileName & ")")
			Return GRETVAL_NG 'その他エラー
		End If
		
		ReDim InfoBuffer(InfoSize) 'バージョン情報バッファ設定
		If Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Err.Number, "バージョン情報バッファ設定(" & FileName & ")")
			Return GRETVAL_NG 'その他エラー
		End If
		
		Ret = GetFileVersionInfo(FilePath & FileName, 0%, InfoSize, InfoBuffer(0)) 'バージョン情報取得
		If Ret = 0 Then '失敗
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バージョン情報取得(" & FileName & ")")
			Return GRETVAL_NG 'その他エラー
		End If
		
		Ret = VerQueryValue(InfoBuffer(0), "\", PtrBuffer, LenBuffer) 'バージョン情報変換
		If Ret = 0 Then '失敗
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バージョン情報取得現存ファイル(" & FileName & ")")
			Return GRETVAL_NG 'その他エラー
		End If
		
		MoveMemory(VerInfo, PtrBuffer, Len6(VerInfo)) 'バージョン構造体にキャスト
		
		'バージョン情報取得(共通関数より)
		Ret = ZZ00_com.Get_File_Ver(FileName, FileVerMaj, FileVerMin, FileVerMin2, FileVerRev)
		If Ret <> GRETVAL_OK Then '失敗
			ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, FUNCNM, Ret, "バージョン情報取得共通関数(" & FileName & ")")
			Return GRETVAL_NG 'その他エラー
		End If
		
		'バージョンチェック
		If VerInfo.dwFileVersionMSh <> FileVerMaj Or VerInfo.dwFileVersionMSl <> FileVerMin Or VerInfo.dwFileVersionLSh <> FileVerMin2 Or VerInfo.dwFileVersionLSl <> FileVerRev Then 'バージョンが違う場合
			ZZ00_com.com_showMessage("K000W03", 0, btnret, MDLNM, FUNCNM, Err.Number, FileName & "の版数が誤っています")
			Return GRETVAL_CHKERR 'バージョン違い
		End If
		
		Return GRETVAL_OK
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   hitos関係のdllをレジストリに登録する処理
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/27   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function RegisterDlls() As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Integer '関数戻り値格納用
		Dim btnret As Short '押ボタン値格納用
		Dim SystPath As String = Space(256)
		Const FUNCNM As String = "RegisterDlls"
		
		'regsvr32.exeの場所を取得
		Ret = GetSystemDirectory(SystPath, Len6(SystPath))
		If Ret = 0 Then
			MsgBox6("システムディレクトリの取得時にエラーが発生しました。", MsgBoxStyle.Critical + MsgBoxStyle.DefaultButton1, MSGTXT_TITLE)
			Return GRETVAL_NG 'その他エラー
		End If
		SystPath = VB.Left(SystPath, InStr(1, SystPath, ControlChars.NullChar, CompareMethod.Binary) - 1)
		If VB.Right(SystPath, 1) = "\" Then
			SystPath &= "regsvr32.exe"
		Else
			SystPath = SystPath & "\regsvr32.exe"
		End If
		
		'Dll達をレジストする
		Ret = ShellEx("""" & SystPath & """ /s """ & convCorrectPath(App6.Path) & "hitosres.dll""", AppWinStyle.MinimizedFocus, True)
		If Ret <> GRETVAL_OK Then
			Return GRETVAL_OK
		End If
		
		Ret = ShellEx("""" & SystPath & """ /s """ & convCorrectPath(App6.Path) & "hitoscom.dll""", AppWinStyle.MinimizedFocus, True)
		If Ret <> GRETVAL_OK Then
			Return GRETVAL_OK
		End If
		
		Ret = ShellEx("""" & SystPath & """ /s """ & convCorrectPath(App6.Path) & "hitossub.dll""", AppWinStyle.MinimizedFocus, True)
		If Ret <> GRETVAL_OK Then
			Return GRETVAL_OK
		End If
		
		Ret = ShellEx("""" & SystPath & """ /s """ & convCorrectPath(App6.Path) & "hitosbuy.dll""", AppWinStyle.MinimizedFocus, True)
		If Ret <> GRETVAL_OK Then
			Return GRETVAL_OK
		End If
		
		Return GRETVAL_OK
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   Shellの上位互換関数？
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/8/27   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function ShellEx(ByRef PathName As String, Optional ByRef WindowStyle As AppWinStyle = AppWinStyle.MinimizedFocus, Optional ByRef Wait As Boolean = True) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim procID As Object = Shell(PathName, WindowStyle) 'プロセスID
		Dim cHandle As Integer '実行プログラムのハンドル
		Dim cLPDWORD As Integer
		Dim bret As Boolean '論理型の処理結果

		If Err.Number <> 0 Then '実行時エラー発生時
			Return GRETVAL_NG '異常終了
		End If
		
		If Wait = False Then 'プロセス終了を待たない場合
			Return GRETVAL_OK '正常終了
		End If
		
		cHandle = OpenProcess(&H401, CShort(False), procID) 'プロセスのハンドルを取得
		If cHandle = 0 Then '起動した瞬間終了した場合
			Return GRETVAL_OK '正常終了
		End If
		
		Do '起動AP終了までループ
			Call System.Threading.Thread.Sleep(100)
			DoEvents6()
			bret = GetExitCodeProcess(cHandle, cLPDWORD)
			If bret = True Then
				If cLPDWORD <> &H103 Then 'プロセスが終了したとき
					Exit Do
				End If
			End If
		Loop
		
		Return GRETVAL_OK '正常終了
		
	End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '仕入検索条件を削除
    '仕入検索テーブル(TTB_STCSRC)に保持されている検索条件を削除する
    '担当者
    '   原田隆貴
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2011/3/25  新規作成
    '---------------------------------------------------------------------------------------------------
    Public Sub DelTTB_STCSRC()

        '変数宣言
        Dim btnret As Short '押ボタン値格納用
        Dim strSQL As String 'SQL文
        Dim nRet As Integer '関数戻り値格納用

        strSQL = "DELETE FROM TTB_STCSRC"
        gdbSysConnection.Execute(strSQL)
        If Err.Number <> 0 Then
            nRet = ZZ00_com.com_showMessage("K000W01", 0, btnret, MDLNM, , "DelTTB_STCSRC", Err.Number, Err.Description)

            CloseDatabase()

            Exit Sub
        End If
    End Sub

End Module
