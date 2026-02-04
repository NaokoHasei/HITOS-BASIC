' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'月次営業成績TBL ファイル情報構造体
Friend Structure VS_TTB_BUSRSLMTL

	Public mng_date As String '管理年月
	Public slscnt_2new As Integer '売上台数(二輪新車)
	Public slscnt_4new As Integer '売上台数(四輪新車)
	Public slscnt_bnew As Integer '売上台数(自転車新車)
	Public slscnt_gnew As Integer '売上台数(汎用新車)
	Public slscnt_onew As Integer '売上台数(その他新車)
	Public slscnt_newsum As Integer '売上台数(新車合計)
	Public slscnt_2used As Integer '売上台数(二輪中古)
	Public slscnt_4used As Integer '売上台数(四輪中古)
	Public slscnt_bused As Integer '売上台数(自転車中古)
	Public slscnt_gused As Integer '売上台数(汎用中古)
	Public slscnt_oused As Integer '売上台数(その他中古)
	Public slscnt_usedsum As Integer '売上台数(中古合計)
	Public ksycnt_kasyu As Integer '加修台数(加修台数) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	Public sell_2new As Decimal '売上高(二輪新車)
	Public sell_4new As Decimal '売上高(四輪新車)
	Public sell_bnew As Decimal '売上高(自転車新車)
	Public sell_gnew As Decimal '売上高(汎用新車)
	Public sell_onew As Decimal '売上高(その他新車)
	Public sell_newsum As Decimal '売上高(新車合計)
	Public sell_2used As Decimal '売上高(二輪中古)
	Public sell_4used As Decimal '売上高(四輪中古)
	Public sell_bused As Decimal '売上高(自転車中古)
	Public sell_gused As Decimal '売上高(汎用中古)
	Public sell_oused As Decimal '売上高(その他中古)
	Public sell_usedsum As Decimal '売上高(中古合計)
	Public sell_auxs As Decimal '売上高(付属品)
	Public sell_srvprt As Decimal '売上高(サービス：部品)
	Public sell_srvitem As Decimal '売上高(サービス：用品)
	Public sell_srvoil As Decimal '売上高(サービス：油脂)
	Public sell_srvwag As Decimal '売上高(サービス：工賃)
	Public sell_srv As Decimal '売上高サービス計
	Public sell_rcvfee As Decimal '売上高(受取手数料)
	Public sell_grtfeetax As Decimal '売上高(内登録手数料課税分)
	Public sell_other As Decimal '売上高(その他売上)
	Public sell_dsct As Decimal '売上高(売上値引)
	Public sell_tol As Decimal '売上高合計
	Public gamt_2new As Decimal '粗利高(二輪新車)
	Public gamt_4new As Decimal '粗利高(四輪新車)
	Public gamt_bnew As Decimal '粗利高(自転車新車)
	Public gamt_gnew As Decimal '粗利高(汎用新車)
	Public gamt_onew As Decimal '粗利高(その他新車)
	Public gamt_newsum As Decimal '粗利高(新車合計)
	Public gamt_2used As Decimal '粗利高(二輪中古)
	Public gamt_4used As Decimal '粗利高(四輪中古)
	Public gamt_bused As Decimal '粗利高(自転車中古)
	Public gamt_gused As Decimal '粗利高(汎用中古)
	Public gamt_oused As Decimal '粗利高(その他中古)
	Public gamt_usedsum As Decimal '粗利高(中古合計)
	Public gamt_auxs As Decimal '粗利高(付属品)
	Public gamt_srvprt As Decimal '粗利高(サービス：部品)
	Public gamt_srvitem As Decimal '粗利高(サービス：用品)
	Public gamt_srvoil As Decimal '粗利高(サービス：油脂)
	Public gamt_srvwag As Decimal '粗利高(サービス：工賃)
	Public gamt_srv As Decimal '粗利高サービス計
	Public gamt_rcvfee As Decimal '粗利高(受取手数料)
	Public gamt_grtfeetax As Decimal '粗利高(内登録手数料課税分)
	Public gamt_other As Decimal '粗利高(その他売上)
	Public gamt_kasyukotin As Decimal '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	Public gamt_dsct As Decimal '粗利高(割戻し差)
	Public gamt_tol As Decimal '粗利高合計
	Public grat_2new As Decimal '粗利経費率(二輪新車)
	Public grat_4new As Decimal '粗利経費率(四輪新車)
	Public grat_bnew As Decimal '粗利経費率(自転車新車)
	Public grat_gnew As Decimal '粗利経費率(汎用新車)
	Public grat_onew As Decimal '粗利経費率(その他新車)
	Public grat_newsum As Decimal '粗利経費率(新車合計)
	Public grat_2used As Decimal '粗利経費率(二輪中古)
	Public grat_4used As Decimal '粗利経費率(四輪中古)
	Public grat_bused As Decimal '粗利経費率(自転車中古)
	Public grat_gused As Decimal '粗利経費率(汎用中古)
	Public grat_oused As Decimal '粗利経費率(その他中古)
	Public grat_usedsum As Decimal '粗利経費率(中古合計)
	Public grat_auxs As Decimal '粗利経費率(付属品)
	Public grat_srvprt As Decimal '粗利経費率(サービス：部品)
	Public grat_srvitem As Decimal '粗利経費率(サービス：用品)
	Public grat_srvoil As Decimal '粗利経費率(サービス：油脂)
	Public grat_srvwag As Decimal '粗利経費率(サービス：工賃)
	Public grat_srv As Decimal '粗利経費率サービス計
	Public grat_rcvfee As Decimal '粗利経費率(受取手数料)
	Public grat_grtfeetax As Decimal '粗利経費率(内登録手数料課税分)
	Public grat_other As Decimal '粗利経費率(その他売上)
	Public grat_kasyukotin As Decimal '粗利経費率(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
	Public grat_dsct As Decimal '粗利経費率(割戻し差)
	Public grat_tol As Decimal '粗利経費率合計
	Public exp_salescm As Decimal '経費:販売費:宣伝広告費
	Public exp_salesoth As Decimal '経費:販売費:その他
	Public exp_salestol As Decimal '経費:販売費:合計
	Public exp_eqp As Decimal '経費:設備費
	Public exp_eqples As Decimal '経費:設備費(内賃貸料)
	Public exp_labcst As Decimal '経費:人件費
	Public exp_slrbns As Decimal '経費:人件費(内給与･賞与)
	Public exp_cnt As Decimal '経費:管理費
	Public exp_tol As Decimal '経費合計
	Public sls_gain As Decimal '営業利益
	Public nosls_gain As Decimal '営業外収益
	Public nosls_cst As Decimal '営業外費用
	Public inc_gain As Decimal '経常利益
	Public del_flg As Integer '削除フラグ
	Public last_update As Date '最終更新日時
End Structure

'担当者別営業成績TBL ファイル情報構造体
Friend Structure VS_TTB_PICBUSRST

	Public mng_date As String '管理年月
	Public pic_cd As Integer '担当者コード
	Public slscnt_new As Integer '売上台数(新車)
	Public sell_new As Decimal '売上高(新車)
	Public gamt_new As Decimal '粗利高(新車)
	Public slscnt_used As Integer '売上台数(中古)
	Public sell_used As Decimal '売上高(中古)
	Public gamt_used As Decimal '粗利高(中古)
	Public slscnt_other As Integer '売上台数(その他)
	Public sell_other As Decimal '売上高(その他)
	Public gamt_other As Decimal '粗利高(その他)
	Public sell_parts As Decimal '売上高(部品用品油脂)
	Public sell_rpr As Decimal '売上高(工賃)
	Public sell_prtol As Decimal '売上高計(部品用品・修理)
	Public gamt_prtol As Decimal '粗利高(部品用品・修理)
	Public dsct_tol As Decimal '値引額合計(2002/02/18 追加 日立INS 松本 担当者別売上実績表に調整額を設ける)
	Public sell_tol As Decimal '売上高合計
	Public gamt_tol As Decimal '粗利高合計
	Public del_flg As Integer '削除フラグ
	Public last_update As Date '最終更新日時
	'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
	Public gds_expstx As Decimal '登録諸費用Ａ
	'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
End Structure

'カテゴリ別営業成績TBL ファイル情報構造体
Friend Structure VS_TTB_CTGBUSRST

	Public mng_date As String '管理年月
	Public gds_usedcd As String '新中区分コード
	Public ctg_cd As String 'カテゴリコード
	Public sls_cnt As Integer '実績台数
	Public del_flg As Integer '削除フラグ
	Public last_update As Date '最終更新日時
End Structure

'キー入力のクリア
Friend Structure POINTAPI

	Public x As Integer
	Public Y As Integer
End Structure

Friend Structure msg

	Public hwnd As Integer
	Public message As Integer
	Public wParam As Integer
	Public lParam As Integer
	Public time As Integer
	Public pt As POINTAPI
End Structure

Friend Module mdlRST_main

	'---------------------------------------------------------------------------------------------------
	'概要
	'   【実績管理】共通モジュール
	'担当者
	'   櫻木
	'履歴
	'   2001/10/21   新規作成
	'---------------------------------------------------------------------------------------------------
	
	'定数
	Public g_mng_date As String = "" '実績管理業務内での管理年月
	Public KK_hwnd As Integer 'フォームハンドル取得

	Public Const MDL_NAME As String = "mdlRST_main"
	' MODIFIED nagano
	' TODO: Public Const COM_OBJ_NAME As String = "HITOSCOM.Common"
	Public Const COM_OBJ_NAME As String = "hitoscom.Common"
	' MODIFIED nagano
	'共通関数名
	Public Const SYSTEM_DB_ID As Short = 0
	'システムＤＢ識別子
	Public Const WORK_DB_ID As Short = 1
	'ワークＤＢ識別子
	Public Const EXCLUSIVE_MODE As Short = 1
	'オープンモード
	Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
	'起動パラメータ
	Public Const SET_ARGV As Short = 0
	'パラメータ設定識別子
	Public Const GET_ARGV As Short = 1
	'パラメータ取得識別子
	Public Const PARAM_PATHSYSMDB As String = "PATH_SYSMDB"
	'システムデータベースパスの設定ファイルパラメータ名
	Public AUTOBACKUP_FNM As String = "" '自動バックアップファイル名
	Public Const AUTOBACKUP_FNMSFX As String = "cab"
	'自動バックアップファイル名拡張子
	Public Const SYSMDBNAME As String = "HITOS.MDB"
	'システムデータベースファイル名
	Public Const TMPMDBNAME As String = "HITOSTMP.MDB"
	'作業用ＭＤＢ名

	'外部変数
	Public ZZ00_Com As Object '共通関数
	Public SysDb As ADODB.Connection 'システムＤＢコネクション
	Public WorkDB As ADODB.Connection '作業ＤＢコネクション
	Public NextScreenId As String = "" '遷移先画面ＩＤ受け渡し用
	Public NextScreenJpNm As String = "" '遷移先業務日本語名
	Public MenuOffset As Short 'メニューボタンのオフセット位置
	Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	Public Menu_End As Short '終了コード
	Public Const PM_REMOVE As Short = &H1S
	Public Const PM_NOREMOVE As Short = &H0S
	Public Const WM_KEYFIRST As Short = &H100S
	Public Const WM_KEYLAST As Short = &H108S
	Public Const WM_MOUSEFIRST As Short = &H200S
	Public Const WM_MOUSELAST As Short = &H20AS
	
	Declare Function PeekMessage Lib "USER32" Alias "PeekMessageA" (ByRef lpMsg As msg, ByVal hwnd As Integer, ByVal wMsgFilterMin As Integer, ByVal wMsgFilterMax As Integer, ByVal wRemoveMsg As Integer) As Integer
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   実績管理ＥＸＥ実行時に呼ばれる関数。
	'   メニューＥＸＥより実行される。
	'   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/31   新規作成
	'---------------------------------------------------------------------------------------------------
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
		On Error Resume Next
		Const FUNC_NAME As String = "Main"
		Dim Ret As Short '処理結果格納用
		Dim btnRet As Short '押下ボタン番号
		Dim Num As Short 'フォームの状態
		Dim Reg_Flg As Short

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		' MODIFIED esaki
		If InitializeFormChaining6() Then Exit Sub

		'<<< 初期処理 >>>
		KK_hwnd = 0
		'共通関数オブジェクトを生成する
		' MODIFIED nagano START
		' TODO: ZZ00_Com = CreateObject6(COM_OBJ_NAME)
		asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
		ZZ00_Com = asmCom.CreateInstance(COM_OBJ_NAME)
		' MODIFIED nagano END

		If Err.Number <> 0 Then
			Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG)
			ApplicationExit6(): End
		End If

		'===================最終的には、作動させる============================
		'    '起動パラメータが規定値であるか確認する
		If Command() <> ARG_VALUE Then
			Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, "H.I.T.O.S.販売管理")
			ZZ00_Com = Nothing
			Call w32_ExitProcess(genumExitCode.genumExitCode_HitosHandOverNG)
			ApplicationExit6(): End
		End If
		'====================================================================
		
		'作業用データベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, 0)
		If Ret <> 0 Then
			ZZ00_Com = Nothing
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
			ApplicationExit6(): End
		End If
		
		'システムデータベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
		If Ret <> 0 Then
			ZZ00_Com = Nothing
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
			ApplicationExit6(): End
		End If
		
		'===================最終的には、作動させる============================
		'    'メニュー処理がセットした引継ぎ情報を取得する
		Ret = ZZ00_Com.com_SetARGV(GET_ARGV, NextScreenId, WorkDB, Reg_Flg)
		If Ret <> 0 Or Err.Number <> 0 Then
			ZZ00_Com = Nothing
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
			ApplicationExit6(): End
		End If
		'====================================================================
		
		'メニューオフセット位置のクリア
		MenuOffset = 0
		
		'<<< 主処理(フォーム呼出) >>>
		'遷移指定に従い画面を呼出す。メニュー処理呼出しによりループを終了する
		Do
			Select Case NextScreenId
				Case "KK01"
					frmKK01.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK02"
					frmKK02.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK03"
					frmKK03.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK04"
					frmKK04.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK05"
					frmKK05.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK06"
					frmKK06.Show(VBRUN.FormShowConstants.vbModeless)
				Case "KK21"
					' MODIFIED esaki start
					If frmKK21.Visible = False Then
						frmKK21.Visible = True
					Else
						frmKK21.Show(VBRUN.FormShowConstants.vbModeless)
					End If
					' MODIFIED esaki end
				Case Else
					Exit Do
			End Select
			
			Do
				' MODIFIED esaki start
				DoEvents6()
				Num = System.Windows.Forms.Application.OpenForms.Count	'フォームの状態を取得
				If IIf(frmKK21.Visible = True, Num > 1, Num > 2) Then	  'フォームがアンロードされた場合
					System.Threading.Thread.Sleep((100))
				Else
					Exit Do
				End If
				' MODIFIED esaki end
			Loop
		Loop

		'<<< 終了処理 >>>
		'メニュー用にパラメータをセットする
		Ret = ZZ00_Com.com_SetARGV(SET_ARGV, NextScreenId, WorkDB, Reg_Flg)
		
		'リソースを開放してプログラムを終了する
		ZZ00_Com = Nothing
		Call CloseDatabase()
		
		'===================最終的には、作動させる============================
		Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '正常終了
		'====================================================================
		
		ApplicationExit6(): End
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   データベースクローズ
	'   データベースをクローズし、共通関数のインスタンスを破棄する
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/29  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub CloseDatabase()
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		'システムデータベースクローズ
		If SysDb IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
			SysDb.Close() '閉じる
			SysDb = Nothing '破棄する
		End If
		'作業用データベースクローズ
		If WorkDB IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
			WorkDB.Close() '閉じる
			WorkDB = Nothing '破棄する
		End If
	End Sub

	'--------------------------------------
	'概要
	'日本語業務名取得処理
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'NextScreenId       ,I,遷移先画面ＩＤ
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Public Sub get_ProcJpNm(ByRef NextScreenId As String)
		
		On Error Resume Next
		Err.Clear()
		
		' サブメニューボタンを初期化する
		Select Case NextScreenId
			Case "KK01"
				NextScreenJpNm = "粗利管理"
			Case "KK02"
				NextScreenJpNm = "売上入金日計"
			Case "KK03"
				NextScreenJpNm = "販管費／原価管理"
			Case "KK04"
				NextScreenJpNm = "月次営業成績管理"
			Case "KK05"
				NextScreenJpNm = "月次締上"
			Case "KK06"
				NextScreenJpNm = "担当者別売上実績"
		End Select
		
	End Sub

	'-----------------------------------------------------------------------------------------
	'概要
	'月次営業成績TBLより指定された期間のデータ集計
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	's_mng_date     , I ,       売上年月
	'rec_BUSRSLMTL  , I/O ,     月次営業成績TBL ファイル情報構造体
	'返り値         , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/27
	'-----------------------------------------------------------------------------------------
	Public Function getWRK_BUSRSLMTL(ByRef s_mng_date As String, ByRef rec_BUSRSLMTL As VS_TTB_BUSRSLMTL) As Short
		
		Dim rsSTOREINF As ADODB.RecordSet '店舗情報マスタレコードセット
		Dim rsBSNSTD As ADODB.RecordSet '製品商談レコードセット
		Dim rsRPRSTD As ADODB.RecordSet '修理商談レコードセット
		Dim rsSLSMNGCST As ADODB.RecordSet '販管費・原価管理レコードセット
		Dim rsPAYMNG As ADODB.RecordSet '入金管理レコードセット         '2001/12/11 改善項目
		Dim rsSTCRPRINF As ADODB.RecordSet '加修情報レコードセット         '2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		Dim lngLoopCounter As Integer 'ループカウンタ
		Dim lngLoopCounter1 As Integer 'ループカウンタ
		Dim lngNullCNT As Integer 'NULL値変換処理ループカウンタ
		
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
		Dim cntDaisu As Short '売上台数計算用（通常「1」、マイナス売上の場合「-1」）
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getWRK_BUSRSLMTL = FAILURE
		
		'-引数の検証-
		If s_mng_date = vbNullString Then
			Exit Function
		End If
		If Len6(s_mng_date) <> 6 Then
			Exit Function
		End If
		
		'-月次営業成績TBL ファイル情報構造体の初期化-
		Call ini_BUSRSLMTL(rec_BUSRSLMTL) '月次営業成績TBL ファイル情報構造体の初期化
		
		'-店舗情報マスタTBLから最新の管理年月を取得-
		If getMTB_STOREINF(SysDb, rsSTOREINF) = FAILURE Then
			Exit Function
		End If
		rsSTOREINF.MoveFirst()
		
		'店舗情報TBLのNULL値変換処理
		For lngNullCNT = 0 To rsSTOREINF.Fields.Count - 1
			If IsNull6(rsSTOREINF.Fields(lngNullCNT).Value) = True Then
				rsSTOREINF.Fields(lngNullCNT).Value = 0
			End If
		Next
		
		'月次営業成績TBLへの管理年月の営業成績を集計

		'==============================================================================================
		
		'-製品商談TBLより対象期間の項目を取得-
		If getTTB_BSNSTD(SysDb, rsBSNSTD, s_mng_date) = FAILURE Then
			Exit Function
		End If
		
		If rsBSNSTD.RecordCount > 0 Then '対象データあり
			rsBSNSTD.MoveFirst()
			For lngLoopCounter = 1 To rsBSNSTD.RecordCount
				'製品商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rsBSNSTD.Fields.Count - 1
					If IsNull6(rsBSNSTD.Fields(lngNullCNT).Value) = True Then
						rsBSNSTD.Fields(lngNullCNT).Value = 0
					End If
				Next
				
				'-月次営業成績TBL ファイル情報構造体に集計-
				
				'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
				'台数のカウント単位の設定
				'マイナス相殺データの場合、台数をマイナスする。
				If IsNull6(rsBSNSTD.Fields("target_cd").Value) = False And Len6(rsBSNSTD.Fields("target_cd").Value) = 10 Then
					cntDaisu = -1
				Else
					cntDaisu = 1
				End If
				
				'製品商談TBL.新中区分コードにて設定内容を決定する。
				Select Case rsBSNSTD.Fields("gds_usedcd").Value
					Case 0 '新車
						'製品商談TBL.商品区分コードにて設定内容を決定する。
						Select Case rsBSNSTD.Fields("gds_typecd").Value
							Case 1 '二輪
								With rec_BUSRSLMTL
									.slscnt_2new += cntDaisu '売上台数(二輪新車) + 1 or -1
									.sell_2new += rsBSNSTD.Fields("gds_mainprc").Value '売上高(二輪新車) + 車両本体価格
									.gamt_2new = .gamt_2new + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(二輪新車) + 車両本体価格 - 商品原価
								End With
							Case 4 '四輪
								With rec_BUSRSLMTL
									.slscnt_4new += cntDaisu '売上台数(四輪新車) + 1 or -1
									.sell_4new += rsBSNSTD.Fields("gds_mainprc").Value '売上高(四輪新車) + 車両本体価格
									.gamt_4new = .gamt_4new + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(四輪新車) + 車両本体価格 - 商品原価
								End With
							Case 2 '自転車
								With rec_BUSRSLMTL
									.slscnt_bnew += cntDaisu '売上台数(自転車新車) + 1 or -1
									.sell_bnew += rsBSNSTD.Fields("gds_mainprc").Value '売上高(自転車新車) + 車両本体価格
									.gamt_bnew = .gamt_bnew + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(自転車新車) + 車両本体価格 - 商品原価
								End With
							Case 3 '汎用
								With rec_BUSRSLMTL
									.slscnt_gnew += cntDaisu '売上台数(汎用新車) + 1 or -1
									.sell_gnew += rsBSNSTD.Fields("gds_mainprc").Value '売上高(汎用新車) + 車両本体価格
									.gamt_gnew = .gamt_gnew + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(汎用新車) + 車両本体価格 - 商品原価
								End With
							Case 5 'その他
								With rec_BUSRSLMTL
									.slscnt_onew += cntDaisu '売上台数(その他新車) + 1 or -1
									.sell_onew += rsBSNSTD.Fields("gds_mainprc").Value '売上高(その他新車) + 車両本体価格
									.gamt_onew = .gamt_onew + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(その他新車) + 車両本体価格 - 商品原価
								End With
						End Select
					Case 1 '中古車
						'製品商談TBL.商品区分コードにて設定内容を決定する。
						Select Case rsBSNSTD.Fields("gds_typecd").Value
							Case 1 '二輪
								With rec_BUSRSLMTL
									.slscnt_2used += cntDaisu '売上台数(二輪中古) + 1 or -1
									.sell_2used += rsBSNSTD.Fields("gds_mainprc").Value '売上高(二輪中古) + 車両本体価格
									.gamt_2used = .gamt_2used + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(二輪中古) + 車両本体価格 - 商品原価
								End With
							Case 4 '四輪
								With rec_BUSRSLMTL
									.slscnt_4used += cntDaisu '売上台数(四輪中古) + 1 or -1
									.sell_4used += rsBSNSTD.Fields("gds_mainprc").Value '売上高(四輪中古) + 車両本体価格
									.gamt_4used = .gamt_4used + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(四輪中古) + 車両本体価格 - 商品原価
								End With
							Case 2 '自転車
								With rec_BUSRSLMTL
									.slscnt_bused += cntDaisu '売上台数(自転車中古) + 1 or -1
									.sell_bused += rsBSNSTD.Fields("gds_mainprc").Value '売上高(自転車中古) + 車両本体価格
									.gamt_bused = .gamt_bused + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(自転車中古) + 車両本体価格 - 商品原価
								End With
							Case 3 '汎用
								With rec_BUSRSLMTL
									.slscnt_gused += cntDaisu '売上台数(汎用中古) + 1 or -1
									.sell_gused += rsBSNSTD.Fields("gds_mainprc").Value '売上高(汎用中古) + 車両本体価格
									.gamt_gused = .gamt_gused + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(汎用中古) + 車両本体価格 - 商品原価
								End With
							Case 5 'その他
								With rec_BUSRSLMTL
									.slscnt_oused += cntDaisu '売上台数(その他中古) + 1 or -1
									.sell_oused += rsBSNSTD.Fields("gds_mainprc").Value '売上高(その他中古) + 車両本体価格
									.gamt_oused = .gamt_oused + rsBSNSTD.Fields("gds_mainprc").Value - rsBSNSTD.Fields("spr_stcprc").Value '粗利高(その他中古) + 車両本体価格 - 商品原価
								End With
						End Select
				End Select
				'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
				
				With rec_BUSRSLMTL
					.sell_auxs += rsBSNSTD.Fields("gds_auxsamt").Value '売上高(付属品) + 付属品計
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_rgt").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ（手続代行費用）
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_used").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ（下取車諸手続）
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_dlv").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ（納車費用）
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_crmrgt").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ（Ｇ防犯登録）
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_1amt").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ１金額
					.sell_grtfeetax += rsBSNSTD.Fields("gds_expstx_2amt").Value '売上高(内登録手数料課税分) + 登録諸費用Ａ２金額
					.sell_dsct += rsBSNSTD.Fields("gds_maindsct").Value '売上高(売上値引) + 車両本体値引
					.sell_dsct += rsBSNSTD.Fields("gds_dsct").Value '売上高(売上値引) + 調整額
					'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
					.gamt_auxs = .gamt_auxs + (rsBSNSTD.Fields("total_amt").Value * (1 - rsSTOREINF.Fields("auxs_cstrate").Value / 100)) + rsBSNSTD.Fields("total_lcharge").Value '粗利高(付属品) = (付属品計 X (1 - 店舗情報マスタ.付属品原価率 / 100)) + 付属品工賃
					'***rsBSNSTD("total_amt")←製品商談明細の単価×数量の合計
					'***rsBSNSTD("total_lcharge")←製品商談明細の付属品工賃の合計
					'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
				End With
				rsBSNSTD.CancelUpdate()
				rsBSNSTD.MoveNext()
			Next
			
		End If
		
		'=============================================================================================
		
		'-修理商談TBLより対象期間の項目を取得-
		If getTTB_RPRSTD(SysDb, rsRPRSTD, s_mng_date) = FAILURE Then
			Exit Function
		End If
		
		If rsRPRSTD.RecordCount > 0 Then '対象データあり
			rsRPRSTD.MoveFirst()
			For lngLoopCounter = 1 To rsRPRSTD.RecordCount
				'修理商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rsRPRSTD.Fields.Count - 1
					If IsNull6(rsRPRSTD.Fields(lngNullCNT).Value) = True Then
						rsRPRSTD.Fields(lngNullCNT).Value = 0
					End If
				Next
				With rec_BUSRSLMTL
					.sell_srvprt += rsRPRSTD.Fields("parts").Value '売上高(サービス：部品) + 部品代
					.sell_srvitem += rsRPRSTD.Fields("Item").Value '売上高(サービス：用品) + 用品代
					.sell_srvoil += rsRPRSTD.Fields("Oil").Value '売上高(サービス：油脂) + 油脂代
					.sell_srvwag += rsRPRSTD.Fields("lcharge").Value '売上高(サービス：工賃) + 工賃計
					.gamt_srvprt = .gamt_srvprt + (rsRPRSTD.Fields("parts").Value * (1 - rsSTOREINF.Fields("prt_cstrate").Value / 100)) '粗利高(サービス：部品) = 部品代 X (1 - 店舗情報マスタ.部品原価率 / 100)
					.gamt_srvitem = .gamt_srvitem + (rsRPRSTD.Fields("Item").Value * (1 - rsSTOREINF.Fields("item_cstrate").Value / 100)) '粗利高(サービス：用品)= 用品代 X (1 - 店舗情報マスタ.用品原価率 / 100)
					.gamt_srvoil = .gamt_srvoil + (rsRPRSTD.Fields("Oil").Value * (1 - rsSTOREINF.Fields("oil_cstrate").Value / 100)) '粗利高(サービス：油脂) = 油脂代 X (1 - 店舗情報マスタ.油脂類原価率 / 100)
					.gamt_srvwag = .sell_srvwag '粗利高(サービス：工賃) = 売上高(サービス：工賃)
					.sell_grtfeetax += rsRPRSTD.Fields("gds_expstx_tax").Value '売上高(内登録手数料課税分) + 登録諸費用(課税)
					.sell_dsct += rsRPRSTD.Fields("rpr_dsct").Value '売上高(売上値引) + 調整額(課税)
				End With
				rsRPRSTD.CancelUpdate()
				rsRPRSTD.MoveNext()
			Next
		End If
		
		'=============================================================================================
		
		'-販管費・原価管理TBLより項目を取得-
		If getTTB_SLSMNGCST(SysDb, rsSLSMNGCST, s_mng_date) = FAILURE Then
			Exit Function
		End If
		
		If rsSLSMNGCST.RecordCount > 0 Then '対象データあり
			rsSLSMNGCST.MoveFirst()
			For lngLoopCounter = 1 To rsSLSMNGCST.RecordCount
				'販管費・原価管理TBLのNULL値変換処理
				For lngNullCNT = 0 To rsSLSMNGCST.Fields.Count - 1
					If IsNull6(rsSLSMNGCST.Fields(lngNullCNT).Value) = True Then
						rsSLSMNGCST.Fields(lngNullCNT).Value = 0
					End If
				Next
				With rec_BUSRSLMTL
					.sell_rcvfee = rsSLSMNGCST.Fields("rcvfee_notxsum").Value '売上高(受取手数料) = 受取手数料(税抜合計)
					.sell_other = rsSLSMNGCST.Fields("othsell_notxsum").Value '売上高(その他売上) = その他売上(税抜合計)
					.gamt_rcvfee = rsSLSMNGCST.Fields("rcvfee_notxsum").Value - rsSLSMNGCST.Fields("rgtexpcst_notxsum").Value '粗利高(受取手数料) = 受取手数料(税抜合計) - 登録諸費用原価(税抜合計)
					.gamt_other = rsSLSMNGCST.Fields("othsell_notxsum").Value - rsSLSMNGCST.Fields("othselcst_notxsum").Value '粗利高(その他売上) = その他売上(税抜合計) - その他売上原価(税抜合計)
					.gamt_dsct = rsSLSMNGCST.Fields("rcvrbt_notxsum").Value '粗利高(割戻し差) = 受取リベート(税抜合計)
					.exp_salescm = rsSLSMNGCST.Fields("expsalcm_notxsum").Value '経費:販売費:宣伝広告費 = 経費:販売費:宣伝広告費(税抜合計)
					.exp_salesoth = rsSLSMNGCST.Fields("expsaloth_notxsum").Value '経費:販売費:その他 = 経費:販売費:その他(税抜合計)
					.exp_salestol = rsSLSMNGCST.Fields("expsalsum_notxsum").Value '経費:販売費:合計 = 経費:販売費:合計(税抜合計)
					.exp_eqp = rsSLSMNGCST.Fields("expeqp_notxsum").Value '経費:設備費 = 経費:設備費(税抜合計)
					.exp_eqples = rsSLSMNGCST.Fields("expeqples_notxsum").Value '経費:設備費(内賃貸料) = 経費:(内賃貸料)(税抜合計)
					.exp_labcst = rsSLSMNGCST.Fields("explabcst_notxsum").Value '経費:人件費 = 経費:人件費(税抜合計)
					.exp_slrbns = rsSLSMNGCST.Fields("expslrbns_notxsum").Value '経費:人件費(内給与･賞与) = 経費:(内給与･賞与)(税抜合計)
					.exp_cnt = rsSLSMNGCST.Fields("expctloth_notxsum").Value '経費:管理費 = + 経費:管理費:外注工賃以外(税抜合計)
					.exp_cnt += rsSLSMNGCST.Fields("expctlout_notxsum").Value '経費:管理費 = + 経費:管理費:外注工賃(税抜合計)
					.exp_cnt += rsSLSMNGCST.Fields("expctl_notxsum").Value '経費:管理費 = + 経費:管理費:管理費(税抜合計)
					.nosls_gain = rsSLSMNGCST.Fields("pftunbsn_notxsum").Value '営業外収益 = 営業外利益(税抜合計)
					.nosls_cst = rsSLSMNGCST.Fields("expunbsn_notxsum").Value '営業外費用 = 営業外費用(税抜合計)
				End With
				rsSLSMNGCST.CancelUpdate()
				rsSLSMNGCST.MoveNext()
			Next
		End If
		rec_BUSRSLMTL.sell_rcvfee += rec_BUSRSLMTL.sell_grtfeetax '売上高(受取手数料) + 売上高(内登録手数料課税分)
		
		'入金管理テーブルの回収時値引を、売上値引に加算する。   2001/12/11 改善項目
		'-入金管理TBLより対象期間の項目を取得-
		If getTTB_PAYMNG(SysDb, rsPAYMNG, s_mng_date) = FAILURE Then
			Exit Function
		End If
		If rsPAYMNG.RecordCount > 0 Then '対象データあり
			If IsNull6(rsPAYMNG.Fields("sum_pay_disc").Value) = True Then
			Else
				rec_BUSRSLMTL.sell_dsct -= rsPAYMNG.Fields("sum_pay_disc").Value '売上高(売上値引) + 回収時値引の合計
			End If
		End If

		'2001/12/18 UPD
		rec_BUSRSLMTL.gamt_dsct += rec_BUSRSLMTL.sell_dsct '粗利高(割戻し差) =  売上高(売上値引)
		
		'2002/05/17 ↓追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		'2002/05/29 ↓変更 日立INS 松本 HIT2-0009対応
		'-加修情報TBLより対象期間の項目を取得-
		If getHTB_STCRPRINF(SysDb, rsSTCRPRINF, s_mng_date) = FAILURE Then
			Exit Function
		End If
		
		With rec_BUSRSLMTL
			rsSTCRPRINF.MoveLast()
			rsSTCRPRINF.MoveFirst()
			.ksycnt_kasyu = rsSTCRPRINF.RecordCount
			.gamt_kasyukotin = 0
			.grat_kasyukotin = 100
			Do While Not rsSTCRPRINF.EOF
				.gamt_kasyukotin += rsSTCRPRINF.Fields("sum_lcharge").Value
				rsSTCRPRINF.MoveNext()
			Loop
		End With
		
		rsSTCRPRINF.Close()
		rsSTCRPRINF = Nothing
		'2002/05/17 ↑追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
		
		'-月次営業成績TBLの合計項目等を集計-
		With rec_BUSRSLMTL
			.slscnt_newsum = .slscnt_2new + .slscnt_4new + .slscnt_bnew + .slscnt_gnew + .slscnt_onew '売上台数(新車合計) = 売上台数(二輪新車) + 売上台数(四輪新車) + 売上台数(自転車新車) + 売上台数(汎用新車) + 売上台数(その他新車)
			.slscnt_usedsum = .slscnt_2used + .slscnt_4used + .slscnt_bused + .slscnt_gused + .slscnt_oused '売上台数(中古合計) = 売上台数(二輪中古) + 売上台数(四輪中古) + 売上台数(自転車中古) + 売上台数(汎用中古) + 売上台数(その他中古)
			.sell_newsum = .sell_2new + .sell_4new + .sell_bnew + .sell_gnew + .sell_onew '売上高(新車合計) = 売上高(二輪新車) + 売上高(四輪新車) + 売上高(自転車新車) + 売上高(汎用新車) + 売上高(その他新車)
			.sell_usedsum = .sell_2used + .sell_4used + .sell_bused + .sell_gused + .sell_oused '売上高(中古合計) = 売上高(二輪中古) + 売上高(四輪中古) + 売上高(自転車中古) +
			.sell_srv = .sell_srvprt + .sell_srvitem + .sell_srvoil + .sell_srvwag '売上高サービス計 = 売上高(サービス：部品) + 売上高(サービス：用品) + 売上高(サービス：油脂) + 売上高(サービス：工賃)
			.sell_tol = .sell_srv + .sell_newsum + .sell_usedsum + .sell_dsct + .sell_auxs + .sell_rcvfee + .sell_other '売上高合計 = 売上高(新車合計) + 売上高(中古合計) + 売上高(売上値引)
			.gamt_newsum = .gamt_2new + .gamt_4new + .gamt_bnew + .gamt_gnew + .gamt_onew '粗利高(新車合計) = 粗利高(二輪新車) + 粗利高(四輪新車) + 粗利高(自転車新車) + 粗利高(汎用新車) + 粗利高(その他新車)
			.gamt_usedsum = .gamt_2used + .gamt_4used + .gamt_bused + .gamt_gused + .gamt_oused '粗利高(中古合計) = 粗利高(二輪中古) + 粗利高(四輪中古) + 粗利高(自転車中古) + 粗利高(汎用中古) + 粗利高(その他中古)
			.gamt_srv = .gamt_srvprt + .gamt_srvitem + .gamt_srvoil + .gamt_srvwag '粗利高サービス計 = 粗利高(サービス：部品) + 粗利高(サービス：用品) + 粗利高(サービス：油脂) + 粗利高(サービス：工賃)
			.gamt_grtfeetax = .sell_grtfeetax '粗利高(内登録手数料課税分) = 売上高(内登録手数料課税分)
			.gamt_rcvfee += .gamt_grtfeetax
			'2002/05/17 ↓変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.gamt_tol = .gamt_newsum + .gamt_usedsum + .gamt_auxs + .gamt_srv + .gamt_rcvfee + .gamt_other + .gamt_dsct + .gamt_kasyukotin '粗利高合計 = 粗利高(新車合計) + 粗利高(中古合計) + 粗利高(付属品) + 粗利高サービス計 + 粗利高(受取手数料) + 粗利高(内登録手数料課税分) + 粗利高(その他売上) + 粗利高(割戻し差) + 粗利高(社内加修工賃)
			'2002/05/17 ↑変更 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			'2001/12/18 UPD
			.exp_tol = .exp_salestol + .exp_eqp + .exp_labcst + .exp_cnt '経費合計 = 経費:販売費:合計 + 経費:設備費 + 経費:人件費 + 経費:管理費

			If .sell_2new = 0 Then '粗利経費率(二輪新車)
				.grat_2new = 0
			Else
				.grat_2new = Format6((.gamt_2new / .sell_2new) * 100, "#0.0") '粗利経費率(二輪新車)   = (粗利高(二輪新車)   / 売上高(二輪新車)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_4new = 0 Then '粗利経費率(四輪新車)
				.grat_4new = 0
			Else
				.grat_4new = Format6((.gamt_4new / .sell_4new) * 100, "#0.0") '粗利経費率(四輪新車)   = (粗利高(四輪新車)   / 売上高(四輪新車)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_bnew = 0 Then '粗利経費率(自転車新車)
				.grat_bnew = 0
			Else
				.grat_bnew = Format6((.gamt_bnew / .sell_bnew) * 100, "#0.0") '粗利経費率(自転車新車) = (粗利高(自転車新車) / 売上高(自転車新車)) x 100                        小数点以下２桁目四捨五入
			End If
			
			If .sell_gnew = 0 Then '粗利経費率(汎用新車)
				.grat_gnew = 0
			Else
				.grat_gnew = Format6((.gamt_gnew / .sell_gnew) * 100, "#0.0") '粗利経費率(汎用新車)   = (粗利高(汎用新車)   / 売上高(汎用新車)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_onew = 0 Then '粗利経費率(その他新車)
				.grat_onew = 0
			Else
				.grat_onew = Format6((.gamt_onew / .sell_onew) * 100, "#0.0") '粗利経費率(その他新車) = (粗利高(その他新車) / 売上高(その他新車)) x 100                        小数点以下２桁目四捨五入
			End If
			
			If .sell_newsum = 0 Then '粗利経費率(新車合計)
				.grat_newsum = 0
			Else
				.grat_newsum = Format6((.gamt_newsum / .sell_newsum) * 100, "#0.0") '粗利経費率(新車合計)   = (粗利高(新車合計)   / 売上高(新車合計)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_2used = 0 Then '粗利経費率(二輪中古)
				.grat_2used = 0
			Else
				.grat_2used = Format6((.gamt_2used / .sell_2used) * 100, "#0.0") '粗利経費率(二輪中古)   = (粗利高(二輪中古)   / 売上高(二輪中古)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_4used = 0 Then '粗利経費率(四輪中古)
				.grat_4used = 0
			Else
				.grat_4used = Format6((.gamt_4used / .sell_4used) * 100, "#0.0") '粗利経費率(四輪中古)   = (粗利高(四輪中古)   / 売上高(四輪中古)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_bused = 0 Then '粗利経費率(自転車中古)
				.grat_bused = 0
			Else
				.grat_bused = Format6((.gamt_bused / .sell_bused) * 100, "#0.0") '粗利経費率(自転車中古) = (粗利高(自転車中古) / 売上高(自転車中古)) x 100                       小数点以下２桁目四捨五入
			End If
			
			If .sell_gused = 0 Then '粗利経費率(汎用中古)
				.grat_gused = 0
			Else
				.grat_gused = Format6((.gamt_gused / .sell_gused) * 100, "#0.0") '粗利経費率(汎用中古)   = (粗利高(汎用中古)   / 売上高(汎用中古)) x 100                         小数点以下２桁目四捨五入
			End If
			
			If .sell_oused = 0 Then '粗利経費率(その他中古)
				.grat_oused = 0
			Else
				.grat_oused = Format6((.gamt_oused / .sell_oused) * 100, "#0.0") '粗利経費率(その他中古) = (粗利高(その他中古) / 売上高(その他中古)) x 100                       小数点以下２桁目四捨五入
			End If
			
			If .sell_usedsum = 0 Then '粗利経費率(中古合計)
				.grat_usedsum = 0
			Else
				.grat_usedsum = Format6((.gamt_usedsum / .sell_usedsum) * 100, "#0.0") '粗利経費率(中古合計)   = (粗利高(中古合計)   / 売上高(中古合計)) x 100                        小数点以下２桁目四捨五入
			End If
			
			If .sell_auxs = 0 Then '粗利経費率(付属品)
				.grat_auxs = 0
			Else
				.grat_auxs = Format6((.gamt_auxs / .sell_auxs) * 100, "#0.0") '粗利経費率(付属品)     = (粗利高(付属品)    / 売上高(付属品)) x 100                          小数点以下２桁目四捨五入
			End If
			
			If .sell_srvprt = 0 Then '粗利経費率(サービス：部品)
				.grat_srvprt = 0
			Else
				.grat_srvprt = Format6((.gamt_srvprt / .sell_srvprt) * 100, "#0.0") '粗利経費率(サービス：部品) = (粗利高(サービス：部品) / 売上高(サービス：部品)) x 100                小数点以下２桁目四捨五入
			End If
			
			If .sell_srvitem = 0 Then '粗利経費率(サービス：用品)
				.grat_srvitem = 0
			Else
				.grat_srvitem = Format6((.gamt_srvitem / .sell_srvitem) * 100, "#0.0") '粗利経費率(サービス：用品) = (粗利高(サービス：用品) / 売上高(サービス：用品)) x 100               小数点以下２桁目四捨五入
			End If
			
			If .sell_srvoil = 0 Then '粗利経費率(サービス：油脂)
				.grat_srvoil = 0
			Else
				.grat_srvoil = Format6((.gamt_srvoil / .sell_srvoil) * 100, "#0.0") '粗利経費率(サービス：油脂) = (粗利高(サービス：油脂) / 売上高(サービス：油脂)) x 100               小数点以下２桁目四捨五入
			End If
			
			If .sell_srvwag = 0 Then '粗利経費率(サービス：工賃)
				.grat_srvwag = 0
			Else
				.grat_srvwag = Format6((.gamt_srvwag / .sell_srvwag) * 100, "#0.0") '粗利経費率(サービス：工賃) = (粗利高(サービス：工賃) / 売上高(サービス：工賃)) x 100               小数点以下２桁目四捨五入
			End If
			
			If .sell_srv = 0 Then '粗利経費率サービス計
				.grat_srv = 0
			Else
				.grat_srv = Format6((.gamt_srv / .sell_srv) * 100, "#0.0") '粗利経費率サービス計           = (粗利高サービス計 / 売上高サービス計) x 100                      小数点以下２桁目四捨五入
			End If
			
			If .sell_rcvfee = 0 Then '粗利経費率(受取手数料)
				.grat_rcvfee = 0
			Else
				.grat_rcvfee = Format6((.gamt_rcvfee / .sell_rcvfee) * 100, "#0.0") '粗利経費率(受取手数料)         = (粗利高(受取手数料) / 売上高(受取手数料)) x 100                  小数点以下２桁目四捨五入
			End If
			
			If .sell_grtfeetax = 0 Then '粗利経費率(内登録手数料課税分)
				.grat_grtfeetax = 0
			Else
				.grat_grtfeetax = Format6((.gamt_grtfeetax / .sell_grtfeetax) * 100, "#0.0") '粗利経費率(内登録手数料課税分) = (粗利高(内登録手数料課税分) / 売上高(内登録手数料課税分)) x 100   小数点以下２桁目四捨五入
			End If
			
			If .sell_other = 0 Then '粗利経費率(その他売上)
				.grat_other = 0
			Else
				.grat_other = Format6((.gamt_other / .sell_other) * 100, "#0.0") '粗利経費率(その他売上)        = (粗利高(その他売上) / 売上高(その他売上)) x 100                  小数点以下２桁目四捨五入
			End If
			
			If .sell_newsum = 0 Then '粗利経費率(割戻し差)
				.grat_dsct = 0
			Else
				.grat_dsct = Format6((.gamt_dsct / .sell_newsum) * 100, "#0.0") '粗利経費率(割戻し差)          = (粗利高(割戻し差) / 売上高(新車合計) ) x 100                    小数点以下２桁目四捨五入
			End If
			
			If .sell_tol = 0 Then '粗利経費率合計
				.grat_tol = 0
			Else
				.grat_tol = Format6((.gamt_tol / .sell_tol) * 100, "#0.0") '粗利経費率合計 = (粗利高合計 / 売上高合計) x 100  小数点以下２桁目四捨五入
			End If
			
			.sls_gain = .gamt_tol - .exp_tol '営業利益 = 粗利高合計 - 経費合計
			.inc_gain = .sls_gain + .nosls_gain - .nosls_cst '経常利益 = 営業利益 + 営業外収益 - 営業外費用
			.mng_date = s_mng_date '管理年月
			.del_flg = 0 '削除フラグ
			.last_update = Format6(Now, "yyyy/mm/dd hh:mm:ss") '最終更新日時
		End With
		
		getWRK_BUSRSLMTL = SUCCESS
		KK_hwnd = 0
	End Function

	'--------------------------------------
	'概要
	'担当者別営業成績TBLより指定された期間のデータ集計
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'pic_cd     , I ,       担当者コード
	'selldate   , I ,       売上年月
	'rs         , I/O ,     担当者別営業成績TBL ファイル情報構造体
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Public Function getWRK_PICBUSRST(ByRef pic_cd As Integer, ByRef s_mng_date As String, ByRef rec_PICBUSRST As VS_TTB_PICBUSRST) As Short
		Dim rsSTOREINF As ADODB.RecordSet '店舗情報マスタレコードセット
		Dim rsBSNSTD As ADODB.RecordSet '製品商談レコードセット
		Dim rsRPRSTD As ADODB.RecordSet '修理商談レコードセット
		
		Dim lngLoopCounter As Integer 'ループカウンタ
		Dim lngLoopCounter1 As Integer 'ループカウンタ
		Dim lngNullCNT As Integer 'NULL値変換処理ループカウンタ
		
		'/////修正 2005/01/14 望月 Ver4.00 調整項目No20 対応_S /////
		Dim Chousei_Amt As Decimal
		'/////修正 2005/01/14 望月 Ver4.00 調整項目No20 対応_E /////
		
		Dim RetVal As Short
		
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
		Dim cntDaisu As Short '売上台数計算用（通常「1」、マイナス売上の場合「-1」）
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
		'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
		Dim curUri As Decimal '粗利高計算用
		'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
		'******< 2005/02/02 MOCHIZUKI-START HIT4-0011 故障対応 >******
		Dim Arari_Work As Decimal
		'******< 2005/02/02 MOCHIZUKI-E N D HIT4-0011 故障対応 >******
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getWRK_PICBUSRST = FAILURE
		
		'-引数の検証-
		If s_mng_date = vbNullString Then
			Exit Function
		End If
		If Len6(s_mng_date) <> 6 Then
			Exit Function
		End If
		
		'-担当者別営業成績TBL ファイル情報構造体の初期化-
		Call ini_PICBUSRST(rec_PICBUSRST) '担当者別営業成績TBL ファイル情報構造体の初期化
		
		'-店舗情報マスタTBLから最新の管理年月を取得-
		If getMTB_STOREINF(SysDb, rsSTOREINF) = FAILURE Then
			'DB読み込みエラー
		End If
		rsSTOREINF.MoveFirst()
		
		'店舗情報TBLのNULL値変換処理
		For lngNullCNT = 0 To rsSTOREINF.Fields.Count - 1
			If IsNull6(rsSTOREINF.Fields(lngNullCNT).Value) = True Then
				rsSTOREINF.Fields(lngNullCNT).Value = 0
			End If
		Next
		
		'お客様管理ＴＢＬおよび入金管理ＴＢＬより回収時値引きを算出する
		RetVal = getWRK_TTBPAYMNG(pic_cd, s_mng_date, rec_PICBUSRST)
		If RetVal <> SUCCESS Then
			Exit Function
		End If
		
		'-製品商談TBLより担当者別の対象期間の項目を取得-
		If getTTB_BSNSTD_T(SysDb, rsBSNSTD, s_mng_date, pic_cd) = FAILURE Then
			'DB読み込みエラー
		End If
		
		'/////修正 2005/03/09 江崎 Ver4.00 HMJ検証0308-02対応_S /////
		'製品売上額および部用品油脂売上額に「調整額」追加
		
		If rsBSNSTD.RecordCount > 0 Then '対象データあり
			rsBSNSTD.MoveFirst()
			For lngLoopCounter1 = 1 To rsBSNSTD.RecordCount
				'製品商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rsBSNSTD.Fields.Count - 1
					If IsNull6(rsBSNSTD.Fields(lngNullCNT).Value) = True Then
						rsBSNSTD.Fields(lngNullCNT).Value = 0
					End If
				Next
				'製品商談TBL.新中区分コードにて設定内容を決定する。
				
				'台数のカウント単位の設定
				'マイナス相殺データの場合、台数をマイナスする。
				If IsNull6(rsBSNSTD.Fields("target_cd").Value) = False And Len6(rsBSNSTD.Fields("target_cd").Value) = 10 Then
					cntDaisu = -1
				Else
					cntDaisu = 1
				End If
				
				'調整額の符号反転
				If rsBSNSTD.Fields("gds_dsct").Value < 0 Then
					Chousei_Amt = Abs6(rsBSNSTD.Fields("gds_dsct").Value)
				Else
					Chousei_Amt = -(Abs6(rsBSNSTD.Fields("gds_dsct").Value))
				End If
				Select Case rsBSNSTD.Fields("gds_usedcd").Value
					Case 0 '新車
						'製品商談TBL.商品区分コードにて設定内容を決定する。
						Select Case rsBSNSTD.Fields("gds_typecd").Value
							Case 1 '二輪
								With rec_PICBUSRST
									.slscnt_new += cntDaisu '売上台数(新車) + 1 or -1
									'売上高(新車) = (車両本体価格 - 車両本体値引) + 付属品 + (製品)工賃 + 登録諸費用Ａ - 調整額
									.sell_new = .sell_new + rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									curUri = rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									'粗利高(新車) = 売上高 - 商品原価 - 付属品原価
									Arari_Work = curUri - rsBSNSTD.Fields("spr_stcprc").Value - (rsBSNSTD.Fields("total_amt").Value * (rsSTOREINF.Fields("auxs_cstrate").Value / 100))
									Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
									.gamt_new += Arari_Work
								End With
							Case Else 'その他
								With rec_PICBUSRST
									.slscnt_other += cntDaisu '売上台数(その他) + 1 or -1
									'売上高(その他) =  (車両本体価格 - 車両本体値引) + 付属品 + (製品)工賃 + 登録諸費用Ａ - 調整額
									.sell_other = .sell_other + rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									curUri = rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									'粗利高(その他) = 売上高 - 商品原価 - 付属品原価
									Arari_Work = curUri - rsBSNSTD.Fields("spr_stcprc").Value - (rsBSNSTD.Fields("total_amt").Value * (rsSTOREINF.Fields("auxs_cstrate").Value / 100))
									Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
									.gamt_other += Arari_Work
								End With
						End Select
					Case 1 '中古車
						'製品商談TBL.商品区分コードにて設定内容を決定する。
						Select Case rsBSNSTD.Fields("gds_typecd").Value
							Case 1 '二輪
								With rec_PICBUSRST
									.slscnt_used += cntDaisu '売上台数(中古) + 1 or -1
									'売上高(中古) =  (車両本体価格 - 車両本体値引) + 付属品 + (製品)工賃 + 登録諸費用Ａ - 調整額
									.sell_used = .sell_used + rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									curUri = rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									'粗利高(中古) = 売上高 - 商品原価 - 付属品原価
									Arari_Work = curUri - rsBSNSTD.Fields("spr_stcprc").Value - (rsBSNSTD.Fields("total_amt").Value * (rsSTOREINF.Fields("auxs_cstrate").Value / 100))
									Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
									.gamt_used += Arari_Work
								End With
							Case Else
								With rec_PICBUSRST
									.slscnt_other += cntDaisu '売上台数(その他) + 1 or -1
									'売上高(その他) =  (車両本体価格 - 車両本体値引) + 付属品 + (製品)工賃 + 登録諸費用Ａ - 調整額
									.sell_other = .sell_other + rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									curUri = rsBSNSTD.Fields("gds_mainprc").Value + rsBSNSTD.Fields("gds_maindsct").Value + rsBSNSTD.Fields("total_amt").Value + rsBSNSTD.Fields("total_lcharge").Value + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value - Chousei_Amt
									'粗利高(その他) = 売上高 - 商品原価 - 付属品原価
									Arari_Work = curUri - rsBSNSTD.Fields("spr_stcprc").Value - (rsBSNSTD.Fields("total_amt").Value * (rsSTOREINF.Fields("auxs_cstrate").Value / 100))
									Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
									.gamt_other += Arari_Work
								End With
						End Select
				End Select
				
				With rec_PICBUSRST
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
					'登録諸費用Ａ
					.gds_expstx = .gds_expstx + rsBSNSTD.Fields("gds_expstx_rgt").Value + rsBSNSTD.Fields("gds_expstx_used").Value + rsBSNSTD.Fields("gds_expstx_dlv").Value + rsBSNSTD.Fields("gds_expstx_crmrgt").Value + rsBSNSTD.Fields("gds_expstx_1amt").Value + rsBSNSTD.Fields("gds_expstx_2amt").Value
					'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
				End With
				rsBSNSTD.CancelUpdate()
				rsBSNSTD.MoveNext()
			Next
		End If

		'-修理商談TBLより担当者別の対象期間の項目を取得-
		'-修理商談TBLより対象期間の項目を取得-
		If getTTB_RPRSTD_T(SysDb, rsRPRSTD, s_mng_date, pic_cd) = FAILURE Then
			'DB読み込みエラー
		End If
		
		If rsRPRSTD.RecordCount > 0 Then '対象データあり
			rsRPRSTD.MoveFirst()
			For lngLoopCounter1 = 1 To rsRPRSTD.RecordCount
				'修理商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rsRPRSTD.Fields.Count - 1
					If IsNull6(rsRPRSTD.Fields(lngNullCNT).Value) = True Then
						rsRPRSTD.Fields(lngNullCNT).Value = 0
					End If
				Next
				With rec_PICBUSRST
					.sell_parts += rsRPRSTD.Fields("parts").Value '売上高(部品用品油脂) + 部品代
					.sell_parts += rsRPRSTD.Fields("Item").Value '売上高(部品用品油脂) + 用品代
					.sell_parts += rsRPRSTD.Fields("Oil").Value '売上高(部品用品油脂) + 油脂代
					.sell_parts += rsRPRSTD.Fields("rpr_dsct").Value '売上高(部品用品油脂) + 調整額(課税)(修正 2005/03/09 復活)
					.sell_rpr += rsRPRSTD.Fields("lcharge").Value '売上高(工賃) + 工賃計
					'部品
					Arari_Work = (rsRPRSTD.Fields("parts").Value * (1 - rsSTOREINF.Fields("prt_cstrate").Value / 100)) '粗利高(部品用品・修理) = -(部品代 * (1 - 店舗情報TBL.部品原価率 / 100))
					Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
					.gamt_prtol += Arari_Work
					
					'用品
					Arari_Work = (rsRPRSTD.Fields("Item").Value * (1 - rsSTOREINF.Fields("item_cstrate").Value / 100)) '粗利高(部品用品・修理) = -(部品代 * (1 - 店舗情報TBL.用品原価率 / 100))
					Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
					.gamt_prtol += Arari_Work
					
					'油脂
					Arari_Work = (rsRPRSTD.Fields("Oil").Value * (1 - rsSTOREINF.Fields("oil_cstrate").Value / 100)) '粗利高(部品用品・修理) = -(部品代 * (1 - 店舗情報TBL.油脂類原価率 / 100))
					Arari_Work = Fix(Arari_Work + (0.5 * Math.Sign(Arari_Work)))
					.gamt_prtol += Arari_Work
					.gamt_prtol += rsRPRSTD.Fields("lcharge").Value '粗利高(部品用品・修理) = + 工賃計(2004/12/21 削除)
					.gamt_prtol += rsRPRSTD.Fields("gds_expstx_tax").Value '粗利高(部品用品・修理) = + 登録諸費用(課税)　2001/12/19 改善項目
					.gamt_prtol += rsRPRSTD.Fields("rpr_dsct").Value '粗利高(部品用品・修理) = + 調整額(課税)(2004/12/21 追加)
					.gds_expstx += rsRPRSTD.Fields("gds_expstx_tax").Value '登録諸費用Ａ
				End With
				rsRPRSTD.CancelUpdate()
				rsRPRSTD.MoveNext()
			Next
		End If
		'/////修正 2005/03/09 江崎 Ver4.00 HMJ検証0308-02対応_E /////
		
		'-担当者別営業成績TBLの合計項目等を集計--
		With rec_PICBUSRST
			.mng_date = s_mng_date '管理年月 = 月次締上管理年月（月次締上処理内での管理年月）
			.pic_cd = pic_cd '担当者コード = 担当者名マスタ．担当コード
			.sell_prtol = .sell_parts + .sell_rpr '売上高計(部品用品・修理) = 売上高(部品用品油脂) + 売上高(工賃)
			.sell_tol += .sell_new '売上高合計 = + 売上高(新車)
			.sell_tol += .sell_used '売上高合計 = + 売上高(中古)
			.sell_tol += .sell_other '売上高合計 = + 売上高(その他)
			.sell_tol += .sell_prtol '売上高合計 = + 売上高計(部品用品・修理)
			'/////削除 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
			'/////削除 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
			.gamt_tol += .gamt_new '粗利高合計 = + 粗利高(新車)
			.gamt_tol += .gamt_used '粗利高合計 = + 粗利高(中古)
			.gamt_tol += .gamt_other '粗利高合計 = + 粗利高(その他)
			.gamt_tol += .gamt_prtol '粗利高合計 = + 粗利高(部品用品・修理)
			.gamt_tol -= .dsct_tol '粗利高合計 = - 値引額合計(2002/02/18 追加 日立INS 松本 担当者別売上実績表に調整額を設ける)
			.del_flg = 0 '削除フラグ
			.last_update = Format6(Now, "yyyy/mm/dd hh:mm:ss") '最終更新日時
		End With

		getWRK_PICBUSRST = SUCCESS
		KK_hwnd = 0
	End Function

	'--------------------------------------
	'概要
	'   お客様管理ＴＢＬおよび入金管理ＴＢＬより回収時値引きを算出する
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'pic_cd     , I ,       担当者コード
	'selldate   , I ,       売上年月
	'rs         , I/O ,     担当者別営業成績TBL ファイル情報構造体
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Public Function getWRK_TTBPAYMNG(ByRef pic_cd As Integer, ByRef s_mng_date As String, ByRef rec_PICBUSRST As VS_TTB_PICBUSRST) As Short
		
		'エラーオブジェクトの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim RetVal As Short
		Dim PushBtn As Short
		Dim SQLString As String = ""
		Dim recRecordset As ADODB.RecordSet
		
		getWRK_TTBPAYMNG = FAILURE
		
		'引数の検証
		If s_mng_date = vbNullString Then
			Exit Function
		End If
		
		If Len6(s_mng_date) <> 6 Then
			Exit Function
		End If
		
		'SQLの作成
		SQLString = "SELECT Sum(TTB_PAYMNG.pay_disc) AS pay_disc_sum " & "FROM TTB_CSTSTD INNER JOIN TTB_PAYMNG ON TTB_CSTSTD.cst_cd = TTB_PAYMNG.cst_cd " & "WHERE TTB_CSTSTD.pic_cd = " & CStr(pic_cd) & " AND " & "Format(TTB_PAYMNG.pay_date, 'YYYYMM') = '" & s_mng_date & "'"
		
		'レコードセットの作成
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", recRecordset)
		If RetVal > 1 Then
			'重大なエラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, "KK", "getWRK_TTBPAYMNG", CStr(RetVal), "回収時値引算出時エラー")
			recRecordset = Nothing
			Exit Function
		End If
		
		'算出
		'2002/02/18 ↓変更 日立INS 松本 担当者別売上実績表に調整額を設ける
		If recRecordset.RecordCount = 0 Then
			rec_PICBUSRST.dsct_tol += 0
		ElseIf IsNull6(recRecordset.Fields("pay_disc_sum").Value) = True Then
			rec_PICBUSRST.dsct_tol += 0
		Else
			rec_PICBUSRST.dsct_tol += recRecordset.Fields("pay_disc_sum").Value
		End If
		'2002/02/18 ↑変更 日立INS 松本 担当者別売上実績表に調整額を設ける
		
		recRecordset.Close()
		recRecordset = Nothing
		
		Return SUCCESS
		
	End Function

	'=========================================================================================
	'--------------------------------------
	'概要
	'店舗情報マスタより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getMTB_STOREINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getMTB_STOREINF = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM MTB_STOREINF "

		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getMTB_STOREINF", "店舗情報マスタ取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'製品商談TBLより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getTTB_BSNSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_BSNSTD = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の売上年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 売上年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   売上年月日

		'-SQL文の生成-
		'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
		'' '/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
		'' '/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM "
		SqlCommand = SqlCommand & "(SELECT * "
		SqlCommand &= "FROM TTB_BSNSTD "
		SqlCommand &= "WHERE bsn_statcd = '12' " '商談ステータスコード
		SqlCommand = SqlCommand & " AND gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand = SqlCommand & " AND gds_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand &= ")STD LEFT JOIN "
		SqlCommand &= "(SELECT DTB_BSNAUXS.bsn_cd, "
		SqlCommand = SqlCommand & "       SUM(FIX(DTB_BSNAUXS.auxs_amt * DTB_BSNAUXS.cnt)) As total_amt, "
		SqlCommand &= "       SUM(DTB_BSNAUXS.lcharge) As total_lcharge "
		SqlCommand &= "  FROM TTB_BSNSTD "
		SqlCommand &= "       INNER JOIN DTB_BSNAUXS "
		SqlCommand &= "              ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd "
		SqlCommand &= " WHERE bsn_statcd = '12' " '商談ステータスコード
		SqlCommand = SqlCommand & "   AND TTB_BSNSTD.gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand = SqlCommand & "   AND TTB_BSNSTD.gds_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand &= " GROUP BY DTB_BSNAUXS.bsn_cd "
		SqlCommand &= ")AUX "
		SqlCommand &= "ON STD.bsn_cd = AUX.bsn_cd "
		'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
		
		'' '    '2001/12/18 UPD
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_BSNSTD", "製品商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'製品商談TBLより担当者別の項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'pic_cd　   , I ,       担当者コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getTTB_BSNSTD_T(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String, ByRef pic_cd As Integer) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		
		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_BSNSTD_T = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の売上年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 売上年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   売上年月日

		'-SQL文の生成-
		'/////修正 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_S /////
		'/////修正 2002/12/10 橋本 Ver2.01 HIT21-0012対応_E /////
		
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM "
		SqlCommand = SqlCommand & "(SELECT * "
		SqlCommand &= "FROM TTB_BSNSTD "
		SqlCommand &= "WHERE bsn_statcd = '12' "
		SqlCommand = SqlCommand & " AND gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand = SqlCommand & " AND gds_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand = SqlCommand & " AND pic_cd = " & pic_cd '担当者コード
		SqlCommand &= ")STD LEFT JOIN "
		SqlCommand &= "(SELECT DTB_BSNAUXS.bsn_cd, "
		SqlCommand = SqlCommand & "       SUM(FIX(DTB_BSNAUXS.auxs_amt * DTB_BSNAUXS.cnt)) As total_amt, "
		SqlCommand &= "       SUM(DTB_BSNAUXS.lcharge) As total_lcharge "
		SqlCommand &= "  FROM TTB_BSNSTD "
		SqlCommand &= "       INNER JOIN DTB_BSNAUXS "
		SqlCommand &= "              ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd "
		SqlCommand &= " WHERE bsn_statcd = '12' "
		SqlCommand = SqlCommand & "   AND TTB_BSNSTD.gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand = SqlCommand & "   AND TTB_BSNSTD.gds_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand = SqlCommand & "   AND TTB_BSNSTD.pic_cd = " & pic_cd '担当者コード
		SqlCommand &= " GROUP BY DTB_BSNAUXS.bsn_cd "
		SqlCommand &= ")AUX "
		SqlCommand &= "ON STD.bsn_cd = AUX.bsn_cd "
		
		'/////修正 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_BSNSTD_T", "製品商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談TBLより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成    2001/10/21
	'--------------------------------------
	Private Function getTTB_RPRSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		
		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_RPRSTD = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の売上年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 売上年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   売上年月日
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM TTB_RPRSTD "
		SqlCommand &= "WHERE "
		SqlCommand &= "(bsn_statcd = '22' OR bsn_statcd = '32')" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "rpr_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "rpr_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand &= "del_flg = 0"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_RPRSTD", "修理商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'修理商談TBLより担当者別の項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'pic_cd　   , I ,       担当者コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成    2001/10/21
	'--------------------------------------
	Private Function getTTB_RPRSTD_T(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String, ByRef pic_cd As Integer) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		
		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_RPRSTD_T = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の売上年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 売上年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   売上年月日
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM TTB_RPRSTD "
		SqlCommand &= "WHERE "
		SqlCommand &= "(bsn_statcd = '22' OR bsn_statcd = '32')" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "rpr_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "rpr_selldate < #" & strTOselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "pic_cd = " & pic_cd '担当者コード
		SqlCommand &= " AND "
		SqlCommand &= "del_flg = 0"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_RPRSTD_T", "修理商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'販管費・原価管理TBLより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'mng_date   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成    2001/10/21
	'--------------------------------------
	Private Function getTTB_SLSMNGCST(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef mng_date As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_SLSMNGCST = FAILURE
		
		'-引数の検証-
		If mng_date = vbNullString Then
			Exit Function
		End If
		If Len6(mng_date) <> 6 Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM TTB_SLSMNGCST "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "slsmngcst_date = '" & mng_date & "'" '管理年月
		SqlCommand &= " AND "
		SqlCommand &= "del_flg = 0"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_SLSMNGCST", "販売費・原価管理取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'入金管理TBLより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/12/11 改善項目
	'-----------------------------------------
	Private Function getTTB_PAYMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim strFRselldate As String = "" 'FROM 入金年月日
		Dim strTOselldate As String = "" 'TO   入金年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_PAYMNG = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の入金年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 入金年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   入金年月日
		
		'-SQL文の生成-
		SqlCommand = "SELECT Sum(pay_disc) AS sum_pay_disc "
		SqlCommand &= "FROM TTB_PAYMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "pay_date >= #" & strFRselldate & "#" '入金年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "pay_date < #" & strTOselldate & "#" '入金年月日
		SqlCommand &= " AND "
		SqlCommand &= "del_flg = 0" '削除フラグ
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_PAYMNG", "入金管理取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'仕入れ・在庫情報TBLより項目を取得
	'担当者
	'日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2002/05/17 加修工賃を車両原価に追加し、実績の一部変更を行う。
	'-----------------------------------------
	Private Function getTTB_SPRSTCINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim strFRselldate As String = "" 'FROM 加修年月日
		Dim strTOselldate As String = "" 'TO   加修年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		
		getTTB_SPRSTCINF = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の加修年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 加修年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   加修年月日
		
		'-SQL文の生成-
		SqlCommand = "SELECT TTB_SPRSTCINF.sprstc_cd "
		SqlCommand &= "FROM TTB_SPRSTCINF, HTB_STCRPRINF "
		SqlCommand &= "WHERE "
		SqlCommand &= "TTB_SPRSTCINF.sprstc_cd = HTB_STCRPRINF.sprstc_cd AND "
		SqlCommand = SqlCommand & "HTB_STCRPRINF.rpr_date >= #" & strFRselldate & "# AND " '加修年月日
		SqlCommand = SqlCommand & "HTB_STCRPRINF.rpr_date < #" & strTOselldate & "# AND " '加修年月日
		SqlCommand &= "TTB_SPRSTCINF.del_flg = 0 AND "
		SqlCommand &= "HTB_STCRPRINF.del_flg = 0 " '削除フラグ
		SqlCommand &= "GROUP BY TTB_SPRSTCINF.sprstc_cd"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getTTB_SPRSTCINF", "仕入れ・在庫情報取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'加修情報TBLより項目を取得
	'担当者
	'日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'selldate   , I ,       管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2002/05/17 加修工賃を車両原価に追加し、実績の一部変更を行う。
	'-----------------------------------------
	Private Function getHTB_STCRPRINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim PushBtn As Short '押下ボタン
		Dim strFRselldate As String = "" 'FROM 加修年月日
		Dim strTOselldate As String = "" 'TO   加修年月日
		Dim FormID As String = "KK" '画面ID
		'画面ID
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		
		getHTB_STCRPRINF = FAILURE
		
		'-引数の検証-
		If selldate = vbNullString Then
			Exit Function
		End If
		If Len6(selldate) <> 6 Then
			Exit Function
		End If
		
		'-範囲指定の加修年月日の生成-
		strFRselldate = Format6(Trim(selldate) & "01", "####/##/##") 'FROM 加修年月日
		strTOselldate = Format6(DateAdd6("m", 1, strFRselldate), "yyyy/mm/dd") 'TO   加修年月日
		
		'-SQL文の生成-
		'2002/05/29 ↓変更 日立INS 松本 HIT2-0009対応
		SqlCommand = "SELECT Sum(HTB_STCRPRINF.rpr_amt - HTB_STCRPRINF.oil - HTB_STCRPRINF.item - HTB_STCRPRINF.parts) AS sum_lcharge "
		SqlCommand &= "FROM TTB_SPRSTCINF INNER JOIN HTB_STCRPRINF ON TTB_SPRSTCINF.sprstc_cd = HTB_STCRPRINF.sprstc_cd "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "HTB_STCRPRINF.rpr_date >= #" & strFRselldate & "# AND " '加修年月日
		SqlCommand = SqlCommand & "HTB_STCRPRINF.rpr_date < #" & strTOselldate & "# AND " '加修年月日
		'/////削除 2005/03/09 江崎 Ver4.00 HSY4-0014対応_S /////
		'/////削除 2005/03/09 江崎 Ver4.00 HSY4-0014対応_E /////
		SqlCommand &= "HTB_STCRPRINF.del_flg = 0 " '削除フラグ
		SqlCommand &= "GROUP BY HTB_STCRPRINF.sprstc_cd "
		'///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
		'マイナス値の制限を削除
		SqlCommand = SqlCommand & "HAVING Sum(HTB_STCRPRINF.rpr_amt - HTB_STCRPRINF.oil - HTB_STCRPRINF.item - HTB_STCRPRINF.parts) "
		'///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
		'2002/05/29 ↑変更 日立INS 松本 HIT2-0009対応
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", KK_hwnd, PushBtn, FormID, "getHTB_STCRPRINF", "加修情報取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'月次営業成績TBL ファイル情報構造体の初期化
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'rs         , I/O ,     月次営業成績TBL ファイル情報構造体
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Public Function ini_BUSRSLMTL(ByRef rs As VS_TTB_BUSRSLMTL) As Short
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		ini_BUSRSLMTL = FAILURE
		
		'-月次営業成績TBL ファイル情報構造体の初期化-
		With rs
			.mng_date = "" '管理年月
			.slscnt_2new = 0 '売上台数(二輪新車)
			.slscnt_4new = 0 '売上台数(四輪新車)
			.slscnt_bnew = 0 '売上台数(自転車新車)
			.slscnt_gnew = 0 '売上台数(汎用新車)
			.slscnt_onew = 0 '売上台数(その他新車)
			.slscnt_newsum = 0 '売上台数(新車合計)
			.slscnt_2used = 0 '売上台数(二輪中古)
			.slscnt_4used = 0 '売上台数(四輪中古)
			.slscnt_bused = 0 '売上台数(自転車中古)
			.slscnt_gused = 0 '売上台数(汎用中古)
			.slscnt_oused = 0 '売上台数(その他中古)
			.slscnt_usedsum = 0 '売上台数(中古合計)
			.ksycnt_kasyu = 0 '加修台数(加修台数) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.sell_2new = 0 '売上高(二輪新車)
			.sell_4new = 0 '売上高(四輪新車)
			.sell_bnew = 0 '売上高(自転車新車)
			.sell_gnew = 0 '売上高(汎用新車)
			.sell_onew = 0 '売上高(その他新車)
			.sell_newsum = 0 '売上高(新車合計)
			.sell_2used = 0 '売上高(二輪中古)
			.sell_4used = 0 '売上高(四輪中古)
			.sell_bused = 0 '売上高(自転車中古)
			.sell_gused = 0 '売上高(汎用中古)
			.sell_oused = 0 '売上高(その他中古)
			.sell_usedsum = 0 '売上高(中古合計)
			.sell_auxs = 0 '売上高(付属品)
			.sell_srvprt = 0 '売上高(サービス：部品)
			.sell_srvitem = 0 '売上高(サービス：用品)
			.sell_srvoil = 0 '売上高(サービス：油脂)
			.sell_srvwag = 0 '売上高(サービス：工賃)
			.sell_srv = 0 '売上高サービス計
			.sell_rcvfee = 0 '売上高(受取手数料)
			.sell_grtfeetax = 0 '売上高(内登録手数料課税分)
			.sell_other = 0 '売上高(その他売上)
			.sell_dsct = 0 '売上高(売上値引)
			.sell_tol = 0 '売上高合計
			.gamt_2new = 0 '粗利高(二輪新車)
			.gamt_4new = 0 '粗利高(四輪新車)
			.gamt_bnew = 0 '粗利高(自転車新車)
			.gamt_gnew = 0 '粗利高(汎用新車)
			.gamt_onew = 0 '粗利高(その他新車)
			.gamt_newsum = 0 '粗利高(新車合計)
			.gamt_2used = 0 '粗利高(二輪中古)
			.gamt_4used = 0 '粗利高(四輪中古)
			.gamt_bused = 0 '粗利高(自転車中古)
			.gamt_gused = 0 '粗利高(汎用中古)
			.gamt_oused = 0 '粗利高(その他中古)
			.gamt_usedsum = 0 '粗利高(中古合計)
			.gamt_auxs = 0 '粗利高(付属品)
			.gamt_srvprt = 0 '粗利高(サービス：部品)
			.gamt_srvitem = 0 '粗利高(サービス：用品)
			.gamt_srvoil = 0 '粗利高(サービス：油脂)
			.gamt_srvwag = 0 '粗利高(サービス：工賃)
			.gamt_srv = 0 '粗利高サービス計
			.gamt_rcvfee = 0 '粗利高(受取手数料)
			.gamt_grtfeetax = 0 '粗利高(内登録手数料課税分)
			.gamt_other = 0 '粗利高(その他売上)
			.gamt_kasyukotin = 0 '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.gamt_dsct = 0 '粗利高(割戻し差)
			.gamt_tol = 0 '粗利高合計
			.grat_2new = 0 '粗利経費率(二輪新車)
			.grat_4new = 0 '粗利経費率(四輪新車)
			.grat_bnew = 0 '粗利経費率(自転車新車)
			.grat_gnew = 0 '粗利経費率(汎用新車)
			.grat_onew = 0 '粗利経費率(その他新車)
			.grat_newsum = 0 '粗利経費率(新車合計)
			.grat_2used = 0 '粗利経費率(二輪中古)
			.grat_4used = 0 '粗利経費率(四輪中古)
			.grat_bused = 0 '粗利経費率(自転車中古)
			.grat_gused = 0 '粗利経費率(汎用中古)
			.grat_oused = 0 '粗利経費率(その他中古)
			.grat_usedsum = 0 '粗利経費率(中古合計)
			.grat_auxs = 0 '粗利経費率(付属品)
			.grat_srvprt = 0 '粗利経費率(サービス：部品)
			.grat_srvitem = 0 '粗利経費率(サービス：用品)
			.grat_srvoil = 0 '粗利経費率(サービス：油脂)
			.grat_srvwag = 0 '粗利経費率(サービス：工賃)
			.grat_srv = 0 '粗利経費率サービス計
			.grat_rcvfee = 0 '粗利経費率(受取手数料)
			.grat_grtfeetax = 0 '粗利経費率(内登録手数料課税分)
			.grat_other = 0 '粗利経費率(その他売上)
			.grat_kasyukotin = 0 '粗利経費率(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.grat_dsct = 0 '粗利経費率(割戻し差)
			.grat_tol = 0 '粗利経費率合計
			.exp_salescm = 0 '経費:販売費:宣伝広告費
			.exp_salesoth = 0 '経費:販売費:その他
			.exp_salestol = 0 '経費:販売費:合計
			.exp_eqp = 0 '経費:設備費
			.exp_eqples = 0 '経費:設備費(内賃貸料)
			.exp_labcst = 0 '経費:人件費
			.exp_slrbns = 0 '経費:人件費(内給与･賞与)
			.exp_cnt = 0 '経費:管理費
			.exp_tol = 0 '経費合計
			.sls_gain = 0 '営業利益
			.nosls_gain = 0 '営業外収益
			.nosls_cst = 0 '営業外費用
			.inc_gain = 0 '経常利益
			.del_flg = 0 '削除フラグ
			.last_update = Format6(Now, "yyyy/mm/dd hh:mm:ss") '最終更新日時
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'担当者別営業成績TBL ファイル情報構造体の初期化
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'rs         , I/O ,     担当者別営業成績TBL ファイル情報構造体
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Public Function ini_PICBUSRST(ByRef rs As VS_TTB_PICBUSRST) As Short
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		ini_PICBUSRST = FAILURE
		
		'-担当者別営業成績TBL ファイル情報構造体の初期化-
		With rs
			.mng_date = "" '管理年月
			.pic_cd = 0 '担当者コード
			.slscnt_new = 0 '売上台数(新車)
			.sell_new = 0 '売上高(新車)
			.gamt_new = 0 '粗利高(新車)
			.slscnt_used = 0 '売上台数(中古)
			.sell_used = 0 '売上高(中古)
			.gamt_used = 0 '粗利高(中古)
			.slscnt_other = 0 '売上台数(その他)
			.sell_other = 0 '売上高(その他)
			.gamt_other = 0 '粗利高(その他)
			.sell_parts = 0 '売上高(部品用品油脂)
			.sell_rpr = 0 '売上高(工賃)
			.sell_prtol = 0 '売上高計(部品用品・修理)
			.gamt_prtol = 0 '粗利高(部品用品・修理)
			.dsct_tol = 0 '値引額合計(2002/02/18 追加 日立INS 松本 担当者別売上実績表に調整額を設ける)
			.sell_tol = 0 '売上高合計
			.gamt_tol = 0 '粗利高合計
			.del_flg = 0 '削除フラグ
			.last_update = Format6(Now, "yyyy/mm/dd hh:mm:ss") '最終更新日時
			'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
			.gds_expstx = 0 '登録諸費用Ａ
			'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
		End With
		Return SUCCESS
		
	End Function

End Module
