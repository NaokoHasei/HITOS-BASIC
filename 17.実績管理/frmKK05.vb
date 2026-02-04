' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKK05

	'--------------------------------------
	'概要
	'   月次締上処理
	'   バックアップ後、月次締上処理、過去データの削除処理を行い管理年月の繰り上げをする。
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/27 　新規作成
	'--------------------------------------
	
	Private str_mng_date As String = "" '月次締上管理年月（月次締上処理内での管理年月）
	Private str_del_date As String = "" '削除対象管理年月（月次締上処理内での管理年月）
	Private mFrm_id As Integer '表示フォームハンドル
	Private FormID As String = "" '画面ID
	Private rsSTOREINF As ADODB.RecordSet '店舗情報マスタレコードセット
	Private rsPICNM As ADODB.RecordSet '担当者名マスタレコードセット
	Private rsBSNSTD As ADODB.RecordSet '製品商談レコードセット
	Private rsRPRSTD As ADODB.RecordSet '修理商談レコードセット
	Private rsSLSMNGCST As ADODB.RecordSet '販管費・原価管理レコードセット
	Private rsCTGBUSRST As ADODB.RecordSet 'カテゴリ別営業成績レコードセット
	Private rsPICBUSRST As ADODB.RecordSet '担当者別営業成績レコードセット
	Private rsBUSRSLMTL As ADODB.RecordSet '月次営業成績レコードセット
	Private rsSPRSTCINF As ADODB.RecordSet '仕入れ・在庫情報レコードセット
	Private rsSTCRPRINF As ADODB.RecordSet '加修情報レコードセット
	Private rsDPTMNG As ADODB.RecordSet '預り金B管理レコードセット
	Private rsTRDINFMNG As ADODB.RecordSet '取引管理レコードセット
	Private rsTRDINFMNG1 As ADODB.RecordSet '取引管理レコードセット（削除用）
	Private rsPAYMNG As ADODB.RecordSet '入金管理レコードセット
	Private rsADVMNG As ADODB.RecordSet '前受金レコードセット
	Private rsADVMNGr As ADODB.RecordSet '前受金履歴レコードセット
	Private PushBtn As Short '押下ボタン
	Private del_cst_cd() As String 'お客様コードの動的配列の宣言
	Private BEFORE_FNM As String = "" '前月のバックアップファイル名（削除対象）
	Private BEFORE0_FNM As String = "" '前々月のバックアップファイル名（削除対象）
	Private BEFORE1_FNM As String = "" '前々月のフルパスバックアップファイル名（削除対象）
	Private BEFORE2_FNM As String = "" '前々月のフルパスバックアップファイル名（削除対象）


	'--------------------------------------
	'概要
	'   【月次締上処理】フォームロード
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/27 　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim cmpdate As String = Format6(g_mng_date & "01", "####/##/##") '処理年月計算ワーク


		str_mng_date = g_mng_date '管理年月をグローバルから取得し月次締上管理年月に設定
		str_del_date = g_mng_date & "01"
		str_del_date = Format6(str_del_date, "####/##/##") '管理年月をグローバルから取得し月次締上管理年月に設定
		cmpdate = Format6(DateAdd6("m", -1, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		FormID = "KK05" '画面ID
		Label3.Caption = Format6(str_mng_date, "####/##") '管理年月をグローバルから取得し月次締上管理年月に設定
		Label1(2).Caption = VB.Left(cmpdate, 4) & "年" & CShort(VB.Right(cmpdate, 2)) & "月度"
		
		'★メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btnAplMenu, "KK05", 0)
		
		'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。")
		
		'実行ボタン
		Call ZZ00_Com.com_initSSCommand(cmdJikko, 1, "月次締上処理を行います。")
		
		'ハードコピーボタン表示
		Call ZZ00_Com.com_initSSCommand(imgHCopy, "9002", "表示中の画面を印刷します。")
		'本田ロゴ表示
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)

		'実行ボタン　非活性
		cmdJikko.Enabled = False
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'   【月次締上処理】×ボタン押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I,       クローズキャンセル
	'UnloadMode     ,I,       ×ボタン押下判定
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		If rsSTOREINF IsNot Nothing Then '店舗情報マスタレコードセット
			rsSTOREINF = Nothing '破棄する
		End If
		If rsPICNM IsNot Nothing Then '担当者名マスタレコードセット
			rsPICNM = Nothing '破棄する
		End If
		If rsBSNSTD IsNot Nothing Then '製品商談レコードセット
			rsBSNSTD = Nothing '破棄する
		End If
		If rsRPRSTD IsNot Nothing Then '修理商談レコードセット
			rsRPRSTD = Nothing '破棄する
		End If
		If rsSLSMNGCST IsNot Nothing Then '販管費・原価管理レコードセット
			rsSLSMNGCST = Nothing '破棄する
		End If
		If rsCTGBUSRST IsNot Nothing Then 'カテゴリ別営業成績レコードセット
			rsCTGBUSRST = Nothing '破棄する
		End If
		If rsPICBUSRST IsNot Nothing Then '担当者別営業成績レコードセット
			rsPICBUSRST = Nothing '破棄する
		End If
		If rsBUSRSLMTL IsNot Nothing Then '月次営業成績レコードセット
			rsBUSRSLMTL = Nothing '破棄する
		End If
		If rsSPRSTCINF IsNot Nothing Then '仕入れ・在庫情報レコードセット
			rsSPRSTCINF = Nothing '破棄する
		End If
		If rsSTCRPRINF IsNot Nothing Then '加修情報レコードセット
			rsSTCRPRINF = Nothing '破棄する
		End If
		If rsDPTMNG IsNot Nothing Then '預り金B管理レコードセット
			rsDPTMNG = Nothing '破棄する
		End If
		If rsTRDINFMNG IsNot Nothing Then '取引管理レコードセット
			rsTRDINFMNG = Nothing '破棄する
		End If
		If rsTRDINFMNG1 IsNot Nothing Then '取引管理レコードセット（削除用）
			rsTRDINFMNG1 = Nothing '破棄する
		End If
		If rsPAYMNG IsNot Nothing Then '入金管理レコードセット
			rsPAYMNG = Nothing '破棄する
		End If
		If rsADVMNG IsNot Nothing Then '前受金レコードセット
			rsADVMNG = Nothing '破棄する
		End If
		If rsADVMNGr IsNot Nothing Then '前受金履歴レコードセット
			rsADVMNGr = Nothing '破棄する
		End If
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then 'フォームのコントロール メニューの [閉じる] をクリック
			NextScreenId = "KK21" ''遷移先にメインメニュー画面をセットする
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'【月次締上処理】フォームアンロード
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I,       クローズキャンセル
	'履歴
	'       2001/10/00 　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		If Me IsNot Nothing Then '
			'EXCLUDED: Me = Nothing '
		End If
	End Sub

	'--------------------------------------
	'概要
	'【月次締上処理】メニューに戻るボタン押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/21 　新規作成
	'--------------------------------------
	Private Sub cmdMenuBack_Click() Handles cmdMenuBack.Click
		On Error Resume Next
		Err.Clear()

		'遷移先画面ID
		NextScreenId = "KK21"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【月次締上処理】メニューボタン押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/21 　新規作成
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		Dim wIntRet As Short
		Dim wIntBtn As Short

		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		wIntRet = ZZ00_Com.com_MenuBtnClick(btnAplMenu, FormID, Index, NextScreenId)
		
		If wIntRet <> 0 Then
			wIntRet = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, wIntBtn, "" & FormID & "", "btnAplMenu_Click", "" & Err.Number & "", "" & Err.Description & "")
			Me.Enabled = True
			cmdJikko.Enabled = False
			Exit Sub
		End If
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'【月次締上処理】印刷完了チェックボックス押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/21 　新規作成
	'--------------------------------------
	Private Sub Check1_Click(ByRef Index As Short)
		Dim intCNT As Short
		
		For intCNT = 0 To 10
			If Check1(intCNT).Value <> 1 Then
				cmdJikko.Enabled = False '実行ボタン　非活性
				Exit Sub
			End If
		Next
		
		cmdJikko.Enabled = True '実行ボタン　活性
	End Sub

	'=========================================================================================
	'--------------------------------------
	'概要
	'【月次締上処理】エラーが発生した場合の画面設定
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/30 　新規作成
	'--------------------------------------
	Private Sub Err_Screen_Set()
		Dim Ret As Short '処理結果格納用
		Dim intCNT As Short
		
		'データベースを排他モードから共有モードに戻す。
		Call CloseDatabase()
		'システムデータベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		'作業用データベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, 0)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		'画面制御
		Unload6(frmKKInfo)
		DoEvents6()
		If frmKKInfo IsNot Nothing Then '
			frmKKInfo = Nothing '
		End If
		For intCNT = 0 To 10
			Check1(intCNT).Value = 0
			Check1(intCNT).Enabled = False
		Next
		cmdJikko.Enabled = False '実行ボタン　非活性
		Me.Enabled = True
	End Sub

	'=========================================================================================
	
	'--------------------------------------
	'概要
	'【月次締上処理】実行ボタン押下時
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       2001/10/27 　新規作成
	'--------------------------------------
	Private Sub cmdJikko_Click() Handles cmdJikko.Click
		
		Dim intResult As Short '処理開始確認メッセージの戻り値
		Dim Ret As Short '処理結果格納用
		Dim rec_BUSRSLMTL As VS_TTB_BUSRSLMTL '月次営業成績TBL ファイル情報構造体
		Dim rec_PICBUSRST As VS_TTB_PICBUSRST '担当者別営業成績TBL ファイル情報構造体
		Dim rec_CTGBUSRST As VS_TTB_CTGBUSRST 'カテゴリ別営業成績TBL ファイル情報構造体
		
		Dim lngLoopCounter As Integer 'ループカウンタ
		Dim lngLoopCounter1 As Integer 'ループカウンタ
		Dim lngNullCNT As Integer 'NULL値変換処理ループカウンタ
		Dim cmpdate As String = "" '処理年月計算ワーク

		Me.Enabled = False
		DoEvents6()
		
		AUTOBACKUP_FNM = "shime" & g_mng_date '管理年月のバックアップファイル名
		cmpdate = Format6(g_mng_date & "01", "####/##/##")
		cmpdate = Format6(DateAdd6("m", -1, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		BEFORE_FNM = "shime" & VB.Left(cmpdate, 4) & VB.Right(cmpdate, 2) '前月のバックアップファイル名（削除対象）
		cmpdate = Format6(g_mng_date & "01", "####/##/##")
		cmpdate = Format6(DateAdd6("m", -2, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		BEFORE0_FNM = "shime" & VB.Left(cmpdate, 4) & VB.Right(cmpdate, 2) '前々月のバックアップファイル名（削除対象）

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next

		'-店舗情報マスタの管理年月が月次締上処理可能かの判定-
		If checkMTB_STOREINF() = FAILURE Then
			'月次締上処理は不可能
			'開始指示前に戻る
			Me.Enabled = True
			DoEvents6()
			Exit Sub
		End If
		
		'店舗情報マスタのNULL値変換処理
		For lngNullCNT = 0 To rsSTOREINF.Fields.Count - 1
			If IsNull6(rsSTOREINF.Fields(lngNullCNT).Value) = True Then
				rsSTOREINF.Fields(lngNullCNT).Value = 0
			End If
		Next
		
		'-月次締上処理開始確認メッセージを表示-
		intResult = ZZ00_Com.com_showMessage("KK05Q02", Me.hWnd, PushBtn)
		
		If PushBtn = MsgBoxResult.Cancel Then '「いいえ」の場合の処理
			'開始指示前に戻る
			Me.Enabled = True
			DoEvents6()
			Exit Sub
		End If

		'-自動バックアップ処理-
		Call BackUp_MDB()
		DoEvents6()
		
		'-月次締上処理開始メッセージの表示-
		frmKKInfo.Label1.Caption = "月次締上処理中です"
		Load6(frmKKInfo)
		frmKKInfo.Show(VBRUN.FormShowConstants.vbModeless)
		DoEvents6()
		
		'===============================================================================================
		
		'トランザクション開始
		
		SysDb.BeginTrans()
		
		'月次営業成績TBLへの管理年月の営業成績を集計
		KK_hwnd = Me.hWnd
		If getWRK_BUSRSLMTL(str_mng_date, rec_BUSRSLMTL) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'============================================================================================
		'月次営業成績TBLのレコードセット取得
		If setTTB_BUSRSLMTL(SysDb, rsBUSRSLMTL) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		'-月次営業成績TBLに書込-
		With rsBUSRSLMTL
			.AddNew()
			.Fields("mng_date").Value = rec_BUSRSLMTL.mng_date '管理年月
			.Fields("slscnt_2new").Value = rec_BUSRSLMTL.slscnt_2new '売上台数(二輪新車)
			.Fields("slscnt_4new").Value = rec_BUSRSLMTL.slscnt_4new '売上台数(四輪新車)
			.Fields("slscnt_bnew").Value = rec_BUSRSLMTL.slscnt_bnew '売上台数(自転車新車)
			.Fields("slscnt_gnew").Value = rec_BUSRSLMTL.slscnt_gnew '売上台数(汎用新車)
			.Fields("slscnt_onew").Value = rec_BUSRSLMTL.slscnt_onew '売上台数(その他新車)
			.Fields("slscnt_newsum").Value = rec_BUSRSLMTL.slscnt_newsum '売上台数(新車合計)
			.Fields("slscnt_2used").Value = rec_BUSRSLMTL.slscnt_2used '売上台数(二輪中古)
			.Fields("slscnt_4used").Value = rec_BUSRSLMTL.slscnt_4used '売上台数(四輪中古)
			.Fields("slscnt_bused").Value = rec_BUSRSLMTL.slscnt_bused '売上台数(自転車中古)
			.Fields("slscnt_gused").Value = rec_BUSRSLMTL.slscnt_gused '売上台数(汎用中古)
			.Fields("slscnt_oused").Value = rec_BUSRSLMTL.slscnt_oused '売上台数(その他中古)
			.Fields("slscnt_usedsum").Value = rec_BUSRSLMTL.slscnt_usedsum '売上台数(中古合計)
			.Fields("ksycnt_kasyu").Value = rec_BUSRSLMTL.ksycnt_kasyu '加修台数(加修台数) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.Fields("sell_2new").Value = rec_BUSRSLMTL.sell_2new '売上高(二輪新車)
			.Fields("sell_4new").Value = rec_BUSRSLMTL.sell_4new '売上高(四輪新車)
			.Fields("sell_bnew").Value = rec_BUSRSLMTL.sell_bnew '売上高(自転車新車)
			.Fields("sell_gnew").Value = rec_BUSRSLMTL.sell_gnew '売上高(汎用新車)
			.Fields("sell_onew").Value = rec_BUSRSLMTL.sell_onew '売上高(その他新車)
			.Fields("sell_newsum").Value = rec_BUSRSLMTL.sell_newsum '売上高(新車合計)
			.Fields("sell_2used").Value = rec_BUSRSLMTL.sell_2used '売上高(二輪中古)
			.Fields("sell_4used").Value = rec_BUSRSLMTL.sell_4used '売上高(四輪中古)
			.Fields("sell_bused").Value = rec_BUSRSLMTL.sell_bused '売上高(自転車中古)
			.Fields("sell_gused").Value = rec_BUSRSLMTL.sell_gused '売上高(汎用中古)
			.Fields("sell_oused").Value = rec_BUSRSLMTL.sell_oused '売上高(その他中古)
			.Fields("sell_usedsum").Value = rec_BUSRSLMTL.sell_usedsum '売上高(中古合計)
			.Fields("sell_auxs").Value = rec_BUSRSLMTL.sell_auxs '売上高(付属品)
			.Fields("sell_srvprt").Value = rec_BUSRSLMTL.sell_srvprt '売上高(サービス：部品)
			.Fields("sell_srvitem").Value = rec_BUSRSLMTL.sell_srvitem '売上高(サービス：用品)
			.Fields("sell_srvoil").Value = rec_BUSRSLMTL.sell_srvoil '売上高(サービス：油脂)
			.Fields("sell_srvwag").Value = rec_BUSRSLMTL.sell_srvwag '売上高(サービス：工賃)
			.Fields("sell_srv").Value = rec_BUSRSLMTL.sell_srv '売上高サービス計
			.Fields("sell_rcvfee").Value = rec_BUSRSLMTL.sell_rcvfee '売上高(受取手数料)
			.Fields("sell_grtfeetax").Value = rec_BUSRSLMTL.sell_grtfeetax '売上高(内登録手数料課税分)
			.Fields("sell_other").Value = rec_BUSRSLMTL.sell_other '売上高(その他売上)
			.Fields("sell_dsct").Value = rec_BUSRSLMTL.sell_dsct '売上高(売上値引)
			.Fields("sell_tol").Value = rec_BUSRSLMTL.sell_tol '売上高合計
			.Fields("gamt_2new").Value = rec_BUSRSLMTL.gamt_2new '粗利高(二輪新車)
			.Fields("gamt_4new").Value = rec_BUSRSLMTL.gamt_4new '粗利高(四輪新車)
			.Fields("gamt_bnew").Value = rec_BUSRSLMTL.gamt_bnew '粗利高(自転車新車)
			.Fields("gamt_gnew").Value = rec_BUSRSLMTL.gamt_gnew '粗利高(汎用新車)
			.Fields("gamt_onew").Value = rec_BUSRSLMTL.gamt_onew '粗利高(その他新車)
			.Fields("gamt_newsum").Value = rec_BUSRSLMTL.gamt_newsum '粗利高(新車合計)
			.Fields("gamt_2used").Value = rec_BUSRSLMTL.gamt_2used '粗利高(二輪中古)
			.Fields("gamt_4used").Value = rec_BUSRSLMTL.gamt_4used '粗利高(四輪中古)
			.Fields("gamt_bused").Value = rec_BUSRSLMTL.gamt_bused '粗利高(自転車中古)
			.Fields("gamt_gused").Value = rec_BUSRSLMTL.gamt_gused '粗利高(汎用中古)
			.Fields("gamt_oused").Value = rec_BUSRSLMTL.gamt_oused '粗利高(その他中古)
			.Fields("gamt_usedsum").Value = rec_BUSRSLMTL.gamt_usedsum '粗利高(中古合計)
			.Fields("gamt_auxs").Value = rec_BUSRSLMTL.gamt_auxs '粗利高(付属品)
			.Fields("gamt_srvprt").Value = rec_BUSRSLMTL.gamt_srvprt '粗利高(サービス：部品)
			.Fields("gamt_srvitem").Value = rec_BUSRSLMTL.gamt_srvitem '粗利高(サービス：用品)
			.Fields("gamt_srvoil").Value = rec_BUSRSLMTL.gamt_srvoil '粗利高(サービス：油脂)
			.Fields("gamt_srvwag").Value = rec_BUSRSLMTL.gamt_srvwag '粗利高(サービス：工賃)
			.Fields("gamt_srv").Value = rec_BUSRSLMTL.gamt_srv '粗利高サービス計
			.Fields("gamt_rcvfee").Value = rec_BUSRSLMTL.gamt_rcvfee '粗利高(受取手数料)
			.Fields("gamt_grtfeetax").Value = rec_BUSRSLMTL.gamt_grtfeetax '粗利高(内登録手数料課税分)
			.Fields("gamt_other").Value = rec_BUSRSLMTL.gamt_other '粗利高(その他売上)
			.Fields("gamt_kasyukotin").Value = rec_BUSRSLMTL.gamt_kasyukotin '粗利高(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.Fields("gamt_dsct").Value = rec_BUSRSLMTL.gamt_dsct '粗利高(割戻し差)
			.Fields("gamt_tol").Value = rec_BUSRSLMTL.gamt_tol '粗利高合計
			.Fields("grat_2new").Value = rec_BUSRSLMTL.grat_2new '粗利経費率(二輪新車)
			.Fields("grat_4new").Value = rec_BUSRSLMTL.grat_4new '粗利経費率(四輪新車)
			.Fields("grat_bnew").Value = rec_BUSRSLMTL.grat_bnew '粗利経費率(自転車新車)
			.Fields("grat_gnew").Value = rec_BUSRSLMTL.grat_gnew '粗利経費率(汎用新車)
			.Fields("grat_onew").Value = rec_BUSRSLMTL.grat_onew '粗利経費率(その他新車)
			.Fields("grat_newsum").Value = rec_BUSRSLMTL.grat_newsum '粗利経費率(新車合計)
			.Fields("grat_2used").Value = rec_BUSRSLMTL.grat_2used '粗利経費率(二輪中古)
			.Fields("grat_4used").Value = rec_BUSRSLMTL.grat_4used '粗利経費率(四輪中古)
			.Fields("grat_bused").Value = rec_BUSRSLMTL.grat_bused '粗利経費率(自転車中古)
			.Fields("grat_gused").Value = rec_BUSRSLMTL.grat_gused '粗利経費率(汎用中古)
			.Fields("grat_oused").Value = rec_BUSRSLMTL.grat_oused '粗利経費率(その他中古)
			.Fields("grat_usedsum").Value = rec_BUSRSLMTL.grat_usedsum '粗利経費率(中古合計)
			.Fields("grat_auxs").Value = rec_BUSRSLMTL.grat_auxs '粗利経費率(付属品)
			.Fields("grat_srvprt").Value = rec_BUSRSLMTL.grat_srvprt '粗利経費率(サービス：部品)
			.Fields("grat_srvitem").Value = rec_BUSRSLMTL.grat_srvitem '粗利経費率(サービス：用品)
			.Fields("grat_srvoil").Value = rec_BUSRSLMTL.grat_srvoil '粗利経費率(サービス：油脂)
			.Fields("grat_srvwag").Value = rec_BUSRSLMTL.grat_srvwag '粗利経費率(サービス：工賃)
			.Fields("grat_srv").Value = rec_BUSRSLMTL.grat_srv '粗利経費率サービス計
			.Fields("grat_rcvfee").Value = rec_BUSRSLMTL.grat_rcvfee '粗利経費率(受取手数料)
			.Fields("grat_grtfeetax").Value = rec_BUSRSLMTL.grat_grtfeetax '粗利経費率(内登録手数料課税分)
			.Fields("grat_other").Value = rec_BUSRSLMTL.grat_other '粗利経費率(その他売上)
			.Fields("grat_kasyukotin").Value = rec_BUSRSLMTL.grat_kasyukotin '粗利経費率(社内加修工賃) 2002/05/17 追加 日立INS 松本 加修工賃を車両原価に追加し、実績の一部変更を行う。
			.Fields("grat_dsct").Value = rec_BUSRSLMTL.grat_dsct '粗利経費率(割戻し差)
			.Fields("grat_tol").Value = rec_BUSRSLMTL.grat_tol '粗利経費率合計
			.Fields("exp_salescm").Value = rec_BUSRSLMTL.exp_salescm '経費:販売費:宣伝広告費
			.Fields("exp_salesoth").Value = rec_BUSRSLMTL.exp_salesoth '経費:販売費:その他
			.Fields("exp_salestol").Value = rec_BUSRSLMTL.exp_salestol '経費:販売費:合計
			.Fields("exp_eqp").Value = rec_BUSRSLMTL.exp_eqp '経費:設備費
			.Fields("exp_eqples").Value = rec_BUSRSLMTL.exp_eqples '経費:設備費(内賃貸料)
			.Fields("exp_labcst").Value = rec_BUSRSLMTL.exp_labcst '経費:人件費
			.Fields("exp_slrbns").Value = rec_BUSRSLMTL.exp_slrbns '経費:人件費(内給与･賞与)
			.Fields("exp_cnt").Value = rec_BUSRSLMTL.exp_cnt '経費:管理費
			.Fields("exp_tol").Value = rec_BUSRSLMTL.exp_tol '経費合計
			.Fields("sls_gain").Value = rec_BUSRSLMTL.sls_gain '営業利益
			.Fields("nosls_gain").Value = rec_BUSRSLMTL.nosls_gain '営業外収益
			.Fields("nosls_cst").Value = rec_BUSRSLMTL.nosls_cst '営業外費用
			.Fields("inc_gain").Value = rec_BUSRSLMTL.inc_gain '経常利益
			.Fields("del_flg").Value = rec_BUSRSLMTL.del_flg '削除フラグ
			.Fields("last_update").Value = rec_BUSRSLMTL.last_update '最終更新日時
			.Update()
		End With
		If Err.Number <> 0 Then
			SysDb.RollbackTrans() '月次締上処理中止
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "cmdJikko.月次営業成績TBL", Err.Number, Err.Description)
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		'==============================================================================================================================================================================
		'
		'担当者別営業成績TBLのレコードセット取得
		If setTTB_PICBUSRST(SysDb, rsPICBUSRST) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'-担当者名マスタより項目を取得-
		If getMTB_PICNM(SysDb, rsPICNM) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		If rsPICNM.RecordCount > 0 Then '対象データあり
			rsPICNM.MoveFirst()
			For lngLoopCounter = 1 To rsPICNM.RecordCount
				'担当者名マスタのNULL値変換処理
				For lngNullCNT = 0 To rsPICNM.Fields.Count - 1
					If IsNull6(rsPICNM.Fields(lngNullCNT).Value) = True Then
						rsPICNM.Fields(lngNullCNT).Value = 0
					End If
				Next
				'指定された期間の担当者別営業成績をデータ集計
				KK_hwnd = Me.hWnd
				If getWRK_PICBUSRST(ByVal6(rsPICNM.Fields("pic_cd").Value), str_mng_date, rec_PICBUSRST) = FAILURE Then
					SysDb.RollbackTrans() '月次締上処理中止
					Err_Screen_Set() '処理画面エラー対応設定
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
				End If
				
				'-担当者別営業成績TBLに書込-
				With rsPICBUSRST
					.AddNew()
					.Fields("mng_date").Value = rec_PICBUSRST.mng_date '管理年月
					.Fields("pic_cd").Value = rec_PICBUSRST.pic_cd '担当者コード
					.Fields("slscnt_new").Value = rec_PICBUSRST.slscnt_new '売上台数(新車)
					.Fields("sell_new").Value = rec_PICBUSRST.sell_new '売上高(新車)
					.Fields("gamt_new").Value = rec_PICBUSRST.gamt_new '粗利高(新車)
					.Fields("slscnt_used").Value = rec_PICBUSRST.slscnt_used '売上台数(中古)
					.Fields("sell_used").Value = rec_PICBUSRST.sell_used '売上高(中古)
					.Fields("gamt_used").Value = rec_PICBUSRST.gamt_used '粗利高(中古)
					.Fields("slscnt_other").Value = rec_PICBUSRST.slscnt_other '売上台数(その他)
					.Fields("sell_other").Value = rec_PICBUSRST.sell_other '売上高(その他)
					.Fields("gamt_other").Value = rec_PICBUSRST.gamt_other '粗利高(その他)
					.Fields("sell_parts").Value = rec_PICBUSRST.sell_parts '売上高(部品用品油脂)
					.Fields("sell_rpr").Value = rec_PICBUSRST.sell_rpr '売上高(工賃)
					.Fields("sell_prtol").Value = rec_PICBUSRST.sell_prtol '売上高計(部品用品・修理)
					.Fields("gamt_prtol").Value = rec_PICBUSRST.gamt_prtol '粗利高(部品用品・修理)
					.Fields("dsct_tol").Value = rec_PICBUSRST.dsct_tol '値引額合計(2002/02/18 追加 日立INS 松本 担当者別売上実績表に調整額を設ける)
					.Fields("sell_tol").Value = rec_PICBUSRST.sell_tol '売上高合計
					.Fields("gamt_tol").Value = rec_PICBUSRST.gamt_tol '粗利高合計
					.Fields("del_flg").Value = rec_PICBUSRST.del_flg '削除フラグ
					.Fields("last_update").Value = rec_PICBUSRST.last_update '最終更新日時
					'/////修正 2005/01/04 江崎 Ver4.00 HPT4-0012対応_S /////
					.Fields("gds_expstx").Value = rec_PICBUSRST.gds_expstx '登録諸費用Ａ（再掲）
					'/////修正 2005/01/04 江崎 Ver4.00 HPT4-0012対応_E /////
					.Update()
				End With
				If Err.Number <> 0 Then
					SysDb.RollbackTrans() '月次締上処理中止
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "cmdJikko.担当者別営業成績TBL", Err.Number, Err.Description)
					Err_Screen_Set() '処理画面エラー対応設定
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
				End If
				rsPICNM.CancelUpdate()
				rsPICNM.MoveNext()
			Next
			
		End If

		'============================================================================================
		'カテゴリ別営業成績TBLへの集計
		
		'カテゴリ別営業成績TBLのレコードセット取得
		If setTTB_CTGBUSRST(SysDb, rsCTGBUSRST) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'-製品商談TBLより対象期間の項目を取得-
		If getTTB_BSNSTD_C(SysDb, rsBSNSTD, str_mng_date) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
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
				'-カテゴリ別営業成績TBLの項目等を編集--
				With rec_CTGBUSRST
					.mng_date = str_mng_date '管理年月 = 月次締上管理年月（月次締上処理内での管理年月）
					.gds_usedcd = rsBSNSTD.Fields("gds_usedcd").Value '新中区分コード
					.ctg_cd = rsBSNSTD.Fields("gds_store_ctgcd").Value 'カテゴリコード
					'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
					.sls_cnt = rsBSNSTD.Fields("gds_Count").Value - rsBSNSTD.Fields("minus_gds_Count").Value '実績台数
					'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
					.del_flg = 0 '削除フラグ
					.last_update = Format6(Now, "yyyy/mm/dd hh:mm:ss") '最終更新日時
				End With
				'-カテゴリ別営業成績TBLに書込-
				With rsCTGBUSRST
					.AddNew()
					.Fields("mng_date").Value = rec_CTGBUSRST.mng_date '管理年月
					.Fields("gds_usedcd").Value = rec_CTGBUSRST.gds_usedcd '新中区分コード
					.Fields("ctg_cd").Value = rec_CTGBUSRST.ctg_cd 'カテゴリコード
					.Fields("sls_cnt").Value = rec_CTGBUSRST.sls_cnt '実績台数
					.Fields("del_flg").Value = rec_CTGBUSRST.del_flg '削除フラグ
					.Fields("last_update").Value = rec_CTGBUSRST.last_update '最終更新日時
					.Update()
				End With
				If Err.Number <> 0 Then
					SysDb.RollbackTrans() '月次締上処理中止
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "cmdJikko.カテゴリ別営業成績TBL", Err.Number, Err.Description)
					Err_Screen_Set() '処理画面エラー対応設定
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
				End If
				rsBSNSTD.CancelUpdate()
				rsBSNSTD.MoveNext()
			Next
		End If
		
		'================================================================================================
		'
		'   月締実施日の登録
		'           ------------> 製品商談TBL．月締年月日にシステム日付を設定
		'           ------------> 修理商談TBL．月締年月日にシステム日付を設定
		'           ------------> 店舗情報TBL．管理年月に次管理年月（月に＋１）を設定
		'================================================================================================
		
		'-製品商談TBLの月締年月日にシステム日付を更新-
		If updateTTB_BSNSTD(SysDb, rsBSNSTD, str_mng_date) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'-修理商談TBLの月締年月日にシステム日付を更新-
		If updateTTB_RPRSTD(SysDb, rsRPRSTD, str_mng_date) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'-店舗情報マスタの管理年月に次管理年月を更新-
		If updateMTB_STOREINF(SysDb, rsSTOREINF) = FAILURE Then
			SysDb.RollbackTrans() '月次締上処理中止
			Err_Screen_Set() '処理画面エラー対応設定
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If

		'トランザクション終了
		SysDb.CommitTrans()
		
		'前々月のバックアップファイルの削除
		If Len6(Dir6(BEFORE1_FNM)) <> 0 Then
			Kill(BEFORE1_FNM)
		End If
		'前々月のバックアップファイルの削除
		If Len6(Dir6(BEFORE2_FNM)) <> 0 Then
			Kill(BEFORE2_FNM)
		End If
		
		'データベースを排他モードから共有モードに戻す。
		Call CloseDatabase()
		'システムデータベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		'作業用データベースのセッションを開始する(共有モード)
		Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, 0)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		'月次締上処理中画面を閉じる
		Unload6(frmKKInfo)
		DoEvents6()
		If frmKKInfo IsNot Nothing Then '
			frmKKInfo = Nothing '
		End If

		'-店舗情報マスタTBLから最新の管理年月を取得-
		If getMTB_STOREINF(SysDb, rsSTOREINF) = FAILURE Then
			'DB読み込みエラー
		End If
		rsSTOREINF.MoveFirst()
		g_mng_date = rsSTOREINF.Fields("ctl_date").Value '店舗情報マスタの管理年月をグローバル管理年月に設定
		
		'月次締上処理画面を初期状態にする
		'-----------------------------------------------
		str_mng_date = g_mng_date '管理年月をグローバルから取得し月次締上管理年月に設定
		str_del_date = g_mng_date & "01"
		str_del_date = Format6(str_del_date, "####/##/##") '管理年月をグローバルから取得し月次締上管理年月に設定
		cmpdate = Format6(g_mng_date & "01", "####/##/##")
		cmpdate = Format6(DateAdd6("m", -1, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		Label3.Caption = Format6(str_mng_date, "####/##") '管理年月をグローバルから取得し月次締上管理年月に設定
		Label1(2).Caption = VB.Left(cmpdate, 4) & "年" & CShort(VB.Right(cmpdate, 2)) & "月度"
		
		'帳票出力確認チェックボックスを全て未チェック状態に設定
		For lngLoopCounter = 0 To 10
			Check1(lngLoopCounter).Value = 0
		Next
		cmdJikko.Enabled = False '実行ボタン　非活性
		
		Me.Enabled = True
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		'-月次締上げ処理終了確認メッセージを表示-
		Call ZZ00_Com.com_showMessage("KK05I03", Me.hWnd, PushBtn) '月次締上処理が終了しました。
		
	End Sub

	'========================================================================================================
	
	'========================================================================================================

	'--------------------------------------
	'概要
	'【月次締上処理】店舗情報マスタの管理年月が月次締上処理可能かの判定
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function checkMTB_STOREINF() As Short
		Dim str_pc_date As String = ""
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		
		checkMTB_STOREINF = FAILURE
		
		'-店舗情報マスタTBLより項目を取得-
		If getMTB_STOREINF(SysDb, rsSTOREINF) = FAILURE Then
			Exit Function
		End If
		If rsSTOREINF.RecordCount < 1 Then '対象データなし
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "checkMTB_STOREINF", "店舗情報マスタ取得エラー")
			Exit Function
		End If
		rsSTOREINF.MoveFirst()
		
		'-管理年月と店舗情報の管理年月の比較-
		If str_mng_date <> rsSTOREINF.Fields("ctl_date").Value Then
			Call ZZ00_Com.com_showMessage("KK05E04", Me.hWnd, PushBtn) '他端末で処理済みです
			Exit Function
		End If
		'-管理年月とシステム年月（PC）の比較-
		If str_mng_date >= Format6(Now, "yyyymm") Then
			'エラーメッセージ　KK05I01
			'画面は活性にし、最新の管理年月を表示し「メニューへ戻る」ボタン以外のボタン非活性とする。
			Call ZZ00_Com.com_showMessage("KK05I01", Me.hWnd, PushBtn, CShort(VB.Right(str_mng_date, 2)), "checkMTB_STOREINF")
			Exit Function
		End If
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】店舗情報マスタより項目を取得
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
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getMTB_STOREINF", "店舗情報マスタ取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】店舗情報マスタの管理年月に次管理年月を設定し更新
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function updateMTB_STOREINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		Dim strSYSTEM As String = "" 'システム日付

		Dim cmpdate As String = Format6(g_mng_date & "01", "####/##/##") '処理年月計算ワーク
		cmpdate = Format6(DateAdd6("m", 1, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		cmpdate = VB.Left(cmpdate, 4) & VB.Right(cmpdate, 2)
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		updateMTB_STOREINF = FAILURE
		
		'-システム日付の生成-
		strSYSTEM = "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#"
		
		'-SQL文の生成-
		SqlCommand = "UPDATE MTB_STOREINF "
		SqlCommand &= " SET "
		SqlCommand = SqlCommand & " ctl_date = '" & cmpdate & "' ,"
		SqlCommand = SqlCommand & " last_update = " & strSYSTEM
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "updateMTB_STOREINF", "店舗情報マスタ更新エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'================================================================================================
	'--------------------------------------
	'概要
	'【月次締上処理】月次営業成績TBLのレコードセット取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function setTTB_BUSRSLMTL(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		setTTB_BUSRSLMTL = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT * FROM TTB_BUSRSLMTL"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "setTTB_CTGBUSRST", "月次営業成績TBL")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】担当者名マスタより項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getMTB_PICNM(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getMTB_PICNM = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT * "
		SqlCommand &= "FROM MTB_PICNM "
		SqlCommand &= "WHERE "
		SqlCommand &= "del_flg = 0" '削除フラグ
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getBsn", "担当者名マスタ取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】製品商談TBLの月締年月日にシステム日付を更新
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
	Private Function updateTTB_BSNSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim strSYSTEM As String = "" 'システム日付
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		updateTTB_BSNSTD = FAILURE
		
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
		'-システム日付の生成-
		strSYSTEM = "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#"
		
		'-SQL文の生成-
		SqlCommand = "UPDATE TTB_BSNSTD SET gds_totaldate= " & strSYSTEM
		SqlCommand = SqlCommand & ", last_update= " & strSYSTEM
		SqlCommand &= " WHERE "
		SqlCommand &= "bsn_statcd = '12'" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "gds_selldate < #" & strTOselldate & "#" '売上年月日
		'/////修正 2002/12/12 橋本 Ver2.01 HIT21-0012対応_S /////
		'/////修正 2002/12/12 橋本 Ver2.01 HIT21-0012対応_E /////
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "updateTTB_BSNSTD", "製品商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】製品商談TBLよりカテゴリ別の項目を取得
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
	Private Function getTTB_BSNSTD_C(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_BSNSTD_C = FAILURE
		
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
		SqlCommand = "SELECT "
		SqlCommand &= "gds_usedcd, "
		SqlCommand &= "gds_store_ctgcd, "
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		SqlCommand &= "Count(gds_store_ctgcd) AS gds_Count, "
		SqlCommand = SqlCommand & "(Count(target_cd) * 2) As Minus_gds_Count "
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		SqlCommand &= "FROM TTB_BSNSTD "
		SqlCommand &= "WHERE "
		SqlCommand &= "bsn_statcd = '12'" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "gds_selldate >= #" & strFRselldate & "#" '売上年月日
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "gds_selldate < #" & strTOselldate & "#" '売上年月日
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_S /////
		SqlCommand &= " GROUP BY "
		'/////修正 2002/12/11 橋本 Ver2.01 HIT21-0012対応_E /////
		SqlCommand &= "gds_usedcd, " '新中区分コード
		SqlCommand &= "gds_store_ctgcd " '自店カテゴリコード(製品)
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getTTB_BSNSTD_C", "製品商談取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】修理商談TBLの月締年月日にシステム日付を更新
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
	Private Function updateTTB_RPRSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef selldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		Dim strFRselldate As String = "" 'FROM 売上年月日
		Dim strTOselldate As String = "" 'TO   売上年月日
		Dim strSYSTEM As String = "" 'システム日付
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		updateTTB_RPRSTD = FAILURE
		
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
		
		'-システム日付の生成-
		strSYSTEM = "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#"
		
		'-SQL文の生成-
		SqlCommand = "UPDATE TTB_RPRSTD SET rpr_totaldate = " & strSYSTEM
		SqlCommand = SqlCommand & ", last_update= " & strSYSTEM
		SqlCommand &= " WHERE "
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
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "updateTTB_RPRSTD", "修理商談更新エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】担当者別営業成績TBLのレコードセット取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function setTTB_PICBUSRST(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		setTTB_PICBUSRST = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT * FROM TTB_PICBUSRST"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "setTTB_PICBUSRST", "担当者別営業成績TBL")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】カテゴリ別営業成績TBLのレコードセット取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function setTTB_CTGBUSRST(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		setTTB_CTGBUSRST = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT * FROM TTB_CTGBUSRST"
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "setTTB_CTGBUSRST", "カテゴリ別営業成績TBL")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function
	
	'========================================================================================================
	'--------------------------------------
	'概要
	'【月次締上処理】仕入・在庫情報TBLより前月分データの削除
	'                   仕入・在庫情報を削除する時に関連する 加修情報・加修情報明細TBL のデータも削除する。
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'deldate    , I ,       削除対象管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_SPRSTCINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef deldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値
		Dim lngRecCnt As Integer 'ループカウンタ
		
		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_SPRSTCINF = FAILURE
		
		'-引数の検証-
		If deldate = vbNullString Then
			Exit Function
		End If
		
		'仕入・在庫情報TBLより加修情報・加修情報明細TBL のデータを削除する。
		'-SQL文の生成-
		SqlCommand = "SELECT sprstc_cd "
		SqlCommand &= "FROM TTB_SPRSTCINF "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "spr_selldate < #" & deldate & "# " '売上年月日
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_SPRSTCINF", "仕入・在庫情報TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		'加修情報・加修情報明細TBLのデータの削除
		If rs.RecordCount > 0 Then '対象データあり
			For lngRecCnt = 1 To rs.RecordCount '取得した件数分ループします。
				'加修情報・加修情報明細TBLのデータの削除（仕入在庫情報番号の指定）
				Call delHTB_STCRPRINF(SysDb, rsSTCRPRINF, ByVal6(rs.Fields("sprstc_cd").Value))
				rs.MoveNext()
			Next
		End If
		
		'仕入・在庫情報TBLの削除
		'-SQL文の生成-
		SqlCommand = "DELETE FROM TTB_SPRSTCINF "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "TTB_SPRSTCINF.spr_selldate < #" & deldate & "# " '売上年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_SPRSTCINF", "仕入・在庫情報TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】製品商談・製品商談明細TBLの前月分データの削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'deldate    , I ,       削除対象管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_BSNSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef deldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_BSNSTD = FAILURE
		
		'-引数の検証-
		If deldate = vbNullString Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE DTB_BSNAUXS.*, TTB_BSNSTD.bsn_statcd, TTB_BSNSTD.gds_selldate "
		SqlCommand &= " FROM TTB_BSNSTD "
		SqlCommand &= "LEFT JOIN DTB_BSNAUXS ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd "
		SqlCommand &= "WHERE "
		SqlCommand &= "TTB_BSNSTD.bsn_statcd = '12'" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "TTB_BSNSTD.gds_selldate < #" & deldate & "# " '売上年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_BSNSTD", "製品商談・製品商談明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE "
		SqlCommand &= " FROM TTB_BSNSTD "
		SqlCommand &= "WHERE "
		SqlCommand &= "TTB_BSNSTD.bsn_statcd = '12'" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "TTB_BSNSTD.gds_selldate < #" & deldate & "# " '売上年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_BSNSTD", "製品商談・製品商談明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If

		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】加修情報・加修情報明細TBLの前月分データの削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'sprstc_cd  , I ,       仕入在庫情報番号
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　 2001/10/21
	'           修正        2001/11/13
	'--------------------------------------
	Private Function delHTB_STCRPRINF(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef sprstc_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delHTB_STCRPRINF = FAILURE
		
		'-引数の検証-
		If sprstc_cd = vbNullString Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE DTB_STCRPRDTL.*, HTB_STCRPRINF.rpr_date "
		SqlCommand &= " FROM HTB_STCRPRINF "
		SqlCommand &= "LEFT JOIN DTB_STCRPRDTL ON HTB_STCRPRINF.rpr_rprno = DTB_STCRPRDTL.rpr_rprno "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "HTB_STCRPRINF.sprstc_cd = " & ZZ00_Com.com_convSQL(sprstc_cd) & " " '仕入在庫情報番号
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delHTB_STCRPRINF", "加修情報・加修情報明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE "
		SqlCommand &= " FROM HTB_STCRPRINF "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "HTB_STCRPRINF.sprstc_cd = " & ZZ00_Com.com_convSQL(sprstc_cd) & " " '仕入在庫情報番号
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delHTB_STCRPRINF", "加修情報・加修情報明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】修理商談・修理商談明細TBLの前月分データの削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'deldate    , I ,       削除対象管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_RPRSTD(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef deldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_RPRSTD = FAILURE
		
		'-引数の検証-
		If deldate = vbNullString Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE DTB_RPRSTDDTL.*, TTB_RPRSTD.bsn_statcd, TTB_RPRSTD.rpr_selldate  "
		SqlCommand &= " FROM TTB_RPRSTD "
		SqlCommand &= "LEFT JOIN DTB_RPRSTDDTL ON TTB_RPRSTD.bsn_cd = DTB_RPRSTDDTL.bsn_cd "
		SqlCommand &= "WHERE "
		SqlCommand &= "(TTB_RPRSTD.bsn_statcd = '22' OR TTB_RPRSTD.bsn_statcd = '32')" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "TTB_RPRSTD.rpr_selldate < #" & deldate & "# " '売上年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_RPRSTD", "修理商談・修理商談明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE "
		SqlCommand &= " FROM TTB_RPRSTD "
		SqlCommand &= "WHERE "
		SqlCommand &= "(TTB_RPRSTD.bsn_statcd = '22' OR TTB_RPRSTD.bsn_statcd = '32')" '商談ステータスコード
		SqlCommand &= " AND "
		SqlCommand = SqlCommand & "TTB_RPRSTD.rpr_selldate < #" & deldate & "# " '売上年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_RPRSTD", "修理商談・修理商談明細TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】預り金B管理TBLより前月分データの削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'deldate    , I ,       削除対象管理年月
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_DPTMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef deldate As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_DPTMNG = FAILURE
		
		'-引数の検証-
		If deldate = vbNullString Then
			Exit Function
		End If
		
		'-SQL文の生成-
		SqlCommand = "DELETE FROM TTB_DPTMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "dpt_date < #" & deldate & "# " '預り年月日
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_DPTMNG", "預り金B管理TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】取引管理TBLより集計項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getTTB_TRDINFMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_TRDINFMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT "
		SqlCommand &= "cst_cd, buycrd_cd, Sum(buycrd_amt) AS kungaku, Max(trd_date) AS MaxDate "
		SqlCommand &= "FROM TTB_TRDINFMNG "
		SqlCommand &= "GROUP BY "
		SqlCommand &= "cst_cd, buycrd_cd "
		SqlCommand &= "HAVING  buycrd_cd=1031 Or 1032 Or 1033 Or 1039 Or 1011 Or 5211 "
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, "cst_cd, buycrd_cd", rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getTTB_TRDINFMNG", "取引管理TBL取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】取引管理TBLより削除対象のお客様コードのデータ削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_TRDINFMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_TRDINFMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "DELETE FROM TTB_TRDINFMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " " 'お客様コード
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_TRDINFMNG", "取引管理TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】入金管理TBLより削除対象のお客様コードのデータ削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_PAYMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_PAYMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "DELETE FROM TTB_PAYMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " " 'お客様コード
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_PAYMNG", "入金管理TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】前受金TBLより集計項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getTTB_ADVMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getTTB_ADVMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT "
		SqlCommand &= "cst_cd,Max(advrst_amt) AS Max_advrst_amt "
		SqlCommand &= "FROM TTB_ADVMNG "
		SqlCommand &= "WHERE "
		SqlCommand &= "del_flg = 0 "
		SqlCommand &= "GROUP BY "
		SqlCommand &= "cst_cd "
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getTTB_ADVMNG", "前受金TBL取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】前受金履歴TBLより集計項目を取得
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function getHTB_ADVMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		getHTB_ADVMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "SELECT "
		SqlCommand &= "cst_cd, Max(adv_date) AS Max_date "
		SqlCommand &= "FROM HTB_ADVMNG "
		SqlCommand &= "GROUP BY "
		SqlCommand &= "cst_cd "
		SqlCommand &= "HAVING "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " "
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "getHTB_ADVMNG", "前受金履歴TBL取得エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】前受金TBLより削除対象のお客様コードのデータ削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_ADVMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delTTB_ADVMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "DELETE FROM TTB_ADVMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " " 'お客様コード
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delTTB_ADVMNG", "前受金TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】前受金履歴TBLより削除対象のお客様コードのデータ削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delHTB_ADVMNG(ByRef con As ADODB.Connection, ByRef rs As ADODB.RecordSet, ByRef cst_cd As String) As Short
		Dim SqlCommand As String = "" 'SQL文
		Dim ErrNo As Integer 'エラーナンバー
		Dim Desc As String = "" 'エラーオブジェクトのDescription
		Dim intbtnFlg As Short 'エラーダイアログ表示の関数に押されたボタンNOとして渡される変数
		Dim Ret As Short 'エラー処理結果返り値

		'-エラーオブジェクトの初期化-
		Err.Clear()
		On Error Resume Next
		delHTB_ADVMNG = FAILURE
		
		'-SQL文の生成-
		SqlCommand = "DELETE FROM HTB_ADVMNG "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " " 'お客様コード
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)
		'エラー処理
		If Ret = 3 Then
			'その他エラー
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, FormID, "delHTB_ADVMNG", "前受金履歴TBL削除エラー")
			rs = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'========================================================================================================
	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】月次締上げ前バックアップ処理
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub BackUp_MDB()
		
		'2002/02/26 ↓追加 日立INS 松本 バックアップ方法統一
		On Error Resume Next
		Err.Clear()
		'2002/02/26 ↑追加 日立INS 松本 バックアップ方法統一
		
		Dim PathSysMDB As String = "" 'システムデータベースのパス
		Dim DrvAttr As Short 'ドライブ属性
		Dim Ret As Short '関数戻り値格納用
		Dim btnRet As Short '押ボタン値格納用
		Dim tgtDir As String = "" 'バックアップ先ディレクトリ 2002/02/26 追加 日立INS 松本 バックアップ方法統一
		
		Dim MDLNM As String = ""
		Const FUNCNM As String = "BackUp_MDB"
		
		'2002/02/26 ↓削除 日立INS 松本 バックアップ方法統一
		'2002/02/26 ↑削除 日立INS 松本 バックアップ方法統一
		
		'2002/02/26 ↓追加 日立INS 松本 バックアップ方法統一
		Call CloseDatabase() 'データベースを閉じる
		
		Ret = getAutoBkupFlder(tgtDir) '自動バックアップフォルダの決定
		Select Case Ret
			Case 1 'パラメータ取得異常
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnRet, MDLNM, FUNCNM, Err.Number, "パラメータ取得異常")
				Call CloseDatabase()
				Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
				ApplicationExit6(): End
			Case 2 '自動バックアップフォルダなし
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				ZZ00_Com.com_showMessage("MN02E04", Me.hWnd, btnRet)
				Call CloseDatabase()
				Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
				ApplicationExit6(): End
		End Select
		
		Ret = ZZ00_Com.com_BackupDatabase(tgtDir, AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX, 0, Me.hWnd, True)
		If Ret = 9 Then
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnRet, MDLNM, FUNCNM, Err.Number, "ZZ00_Com.com_BackupDatabase")
			Call CloseDatabase()
			Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
			ApplicationExit6(): End
		End If
		'2002/02/26 ↑追加 日立INS 松本 バックアップ方法統一
		
		'正常終了した
		Call CloseDatabase()
		'システムデータベースのセッションを開始する(排他モード)
		Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		'作業用データベースのセッションを開始する(排他モード)
		Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, EXCLUSIVE_MODE)
		If Ret <> 0 Then
			Call CloseDatabase()
			ApplicationExit6(): End
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】自動バックアップフォルダ取得
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 0:正常、1:パラメータ取得異常、2:自動バックアップフォルダなし
	'                     7:その他異常
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getAutoBkupFlder(ByRef tgtDir As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Ret As Short '関数戻り値格納用
		Dim Bkupdir1 As String = "" '自動バックアップフォルダ１
		Dim Bkupdir2 As String = "" '自動バックアップフフォルダ２
		Dim existFldr1 As Boolean = False 'バックアップフォルダ１存在フラグ
		Dim existFldr2 As Boolean 'バックアップフォルダ２存在フラグ
		Dim DrvAttr1 As String = 9 '自動バックアップフォルダ１の属性
		Dim DrvAttr2 As String = "" '自動バックアップフォルダ２の属性
		Dim Timestamp1 As String = "" '自動バックアップファイル１のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Timestamp2 As String = "" '自動バックアップファイル２のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Bkupfnm1 As String = "" 'バックアップファイル名１
		Dim Bkupfnm2 As String = "" 'バックアップファイル名２
		
		'----- 自動バックアップフォルダ１のパラメータ取得
		Ret = ZZ00_Com.com_getEnvParam("PATH_BACKUPAUTO1", Bkupdir1) '自動バックアップフォルダ１を取得
		If Ret = 1 Or Ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir1 = ""
		ElseIf Err.Number <> 0 Or Ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir1 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir1, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr1 = False
			Else
				existFldr1 = True
			End If
		End If
		
		'---- 自動バックアップフォルダ２のパラメータ取得 ---
		Bkupdir2 = ""
		existFldr2 = False
		DrvAttr2 = 9
		Ret = ZZ00_Com.com_getEnvParam("PATH_BACKUPAUTO2", Bkupdir2) '自動バックアップフォルダ２を取得
		If Ret = 1 Or Ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir2 = ""
		ElseIf Err.Number <> 0 Or Ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir2 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir2, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr2 = False
			Else
				existFldr2 = True
			End If
		End If
		
		'----- 取得したパラメータの検証 -----
		If Bkupdir1 = "" And Bkupdir2 = "" Then 'バックアップフォルダ１，２がともに未設定
			Return 2
		End If

		'自動バックアップファイル１のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm1 = convCorrectPath(Bkupdir1) & BEFORE_FNM & "." & AUTOBACKUP_FNMSFX
		
		'自動バックアップファイル２のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm2 = convCorrectPath(Bkupdir2) & BEFORE_FNM & "." & AUTOBACKUP_FNMSFX

		'削除対象のバックアァプファイルのフルパス名称の生成
		BEFORE1_FNM = convCorrectPath(Bkupdir1) & BEFORE0_FNM & "." & AUTOBACKUP_FNMSFX 'バックアップファイル名を作成する
		BEFORE2_FNM = convCorrectPath(Bkupdir2) & BEFORE0_FNM & "." & AUTOBACKUP_FNMSFX 'バックアップファイル名を作成する

		If existFldr1 = False And existFldr2 = False Then 'バックアップフォルダ１、２がともに存在しない
			Return 2
		End If
		
		If existFldr1 And (Not existFldr2) Then 'ディレクトリ１が存在して、ドライブ２が存在しないとき
			tgtDir = Bkupdir1
			Return 0
		End If
		
		If (Not existFldr1) And existFldr2 Then 'ドライブ１の属性が正常で、ドライブ２の属性が異常のとき
			tgtDir = Bkupdir2
			Return 0
		End If
		
		'-----ドライブ１，２がともに正常なとき-----
		'自動バックアップファイル１のタイムスタンプ取得
		If Len6(Dir6(Bkupfnm1)) <> 0 Then
			Timestamp1 = Format6(FileDateTime6(Bkupfnm1), "YYYYMMDDHHMMSS")
		Else
			Timestamp1 = "00000000000000"
		End If
		If Len6(Dir6(Bkupfnm2)) <> 0 Then
			Timestamp2 = Format6(FileDateTime6(Bkupfnm2), "YYYYMMDDHHMMSS")
		Else
			Timestamp2 = "00000000000000"
		End If
		
		'---- 最新フォルダ判定 ----
		If Timestamp2 >= Timestamp1 Then '日付のチェックを行い最古の方にバックアップを作る
			tgtDir = Bkupdir1
		Else
			tgtDir = Bkupdir2
		End If
		
		If Err.Number <> 0 Then 'ＶＢエラーの判定
			Return 7
		Else
			Return 0
		End If
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】パスの末尾に”￥”を付与する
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

	'--------------------------------------
	'概要
	'【月次締上処理】ハードコピーアイコンクリック処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/21 　新規作成
	'--------------------------------------
	Private Sub imgHCopy_Click() Handles imgHCopy.Click
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す
		Call ZZ00_Com.com_prtScreenImage
	End Sub

End Class
