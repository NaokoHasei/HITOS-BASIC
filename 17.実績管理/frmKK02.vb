' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKK02

	'###--------------注意---------------###
	'画面上は商品区分の表示順変更していますが
	'ソース内のコメント等は変更されていません
	'修正を行う場合は注意してください
	'
	'【変更前】
	'二輪
	'四輪
	'自転車
	'汎用
	'
	'【変更後】
	'二輪
	'自転車
	'汎用
	'四輪
	'
	'#######################################

	'--------------------------------------
	'概要
	'       売上、入金情報を検索表示し、その内容を帳票に出力する
	'担当者
	'       松原　優
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	
	Private Const NO_REC As Short = 2
	'レコードセットがない時の値
	Private mFrm_id As Integer '表示フォームハンドル
	Private PushBtn As Short
	Private strDate_S As String = "" '指定日（自）
	Private strDate_E As String = "" '指定日（至）
	Private FormID As String = "" 'フォームＩＤ
	Private OverFlowFlg As Boolean 'オーバーフロー判定フラグ
	Private KK02g_mng_date As String = "" '再取得管理年月
	Private strSQL As String = "" 'SQL文
	
	'--- レコードセット ---
	Private rsBSNSTD1 As ADODB.RecordSet '製品商談レコードセット（当日用）
    Private rsBSNSTD2 As ADODB.Recordset '製品商談レコードセット（指定日用）
    'modified yukuta
    Private rsBSNSTD_DEL1 As ADODB.Recordset '製品商談レコードセット（削除台数カウント・当日用）
    Private rsBSNSTD_DEL2 As ADODB.Recordset '製品商談レコードセット（削除台数カウント・指定日用）
    Private rsRPRSTD1 As ADODB.Recordset '修理商談レコードセット（当日用）
	Private rsRPRSTD2 As ADODB.RecordSet '修理商談レコードセット（指定日用）
	Private rsPAYMNG1 As ADODB.RecordSet '入金管理レコードセット（当日用）
	Private rsPAYMNG2 As ADODB.RecordSet '入金管理レコードセット（指定日用）
	Private rsSTOREINF As ADODB.RecordSet '店舗情報マスタレコードセット
	
	'--- レコードセット関数　戻り値格納 ---
	Private RetSei1 As Short '製品商談（当日）
	Private RetSei2 As Short '製品商談（指定日）
	Private RetSri1 As Short '修理商談（当日）
	Private RetSri2 As Short '修理商談（指定日）
	Private RetNyu1 As Short '入金管理（当日）
	Private RetNyu2 As Short '入金管理（指定日）
	Private RetTen As Short '店舗マスタ
	
	'--- 帳票印刷用構造体 ---
	' MODIFIED tada start
	Private Uri(17) As hitossub.VR_KK02_REC1 '売上実績構造体
	Private Nyu(4) As hitossub.VR_KK02_REC2 '入金実績構造体
	' MODIFIED tada end
	Private Head As hitossub.VR_KK00_REC3 '帳票見出し構造体
	
	'---　集計用変数　---
	Private strKubun As String = ""
	Private lngSyohiyou_Kazei As Decimal '諸費用（課税）当日用
	Private lngFuzokuhin As Decimal '付属品計　当日用
	Private lngCyouseigaku As Decimal '調整額（値引）　当日用
	'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
	Private lngAuxamt As Decimal '付属品(単価*数量)計　当日用
	Private lngAuxcharge As Decimal '付属品工賃計　当日用
	'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////


	'--------------------------------------
	'概要
	'【売上入金日計】フォームロード時
	'ロゴ設定、ボタン設定、コンボ設定、テキストの値設定とフォームロード時テキスト内容取得処理を行う
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		On Error Resume Next
		Err.Clear()

		mFrm_id = Me.hWnd 'フォームハンドル取得
		FormID = "KK02" '画面ID
		
		'ボタン・画像設定
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAロゴ
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '
		
		Call ZZ00_Com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。") 'メニューへ戻る
		Call ZZ00_Com.com_initSSCommand(imgHCopy, "9002", "表示中の画面を印刷します。") 'ハードコピー
		Call ZZ00_Com.com_initSSCommand(cmdKensaku, 2, "売上入金集計情報を検索します。") '検索
		Call ZZ00_Com.com_initSSCommand(cmdInsatu, 600, "売上入金集計表を印刷します。") '印刷
		
		'★メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btnAplMenu, "KK02", MenuOffset)
		
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, "" & FormID & "", "Form_Load", "" & Err.Number & "", "" & Err.Description & "")
			NextScreenId = "KK21"
			Unload6(Me)
			Err.Clear()
			Exit Sub
		End If
		
		'コンボボックスの設定
		imDate_S.Text = Format6(Today, "yyyy/mm/01")
		imDate_E.Text = Format6(Today, "yyyy/mm/dd")

		'グリットの初期化
		'売上
		Call ZZ00_Com.com_initFlexGrid(vsfUriage, 9, 19, 9, 19)
		'入金
		Call ZZ00_Com.com_initFlexGrid(vsfNyukin, 3, 6, 3, 6)
		
		Call subGridInit() 'グリッドに初期値を設定
		
		'ボタンのステータス設定
		Call subBtnInit(1)
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】検索ボタン押下時の処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdKensaku_Click() Handles cmdKensaku.Click
		On Error Resume Next
		Err.Clear()
		'オーバーフローフラグの初期化
		OverFlowFlg = False
		
		'グリッドに初期値を設定
		Call subGridInit() '2001/11/09 matubara add
		
		'店舗情報マスタ検索
		If fncGetTenpo() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsSTOREINF = Nothing
			Exit Sub
		End If

		'未入力チェック
        If imDate_S.Value Is Nothing Then
            Call subBtnInit(1)
            Call ZZ00_Com.com_showMessage("KK02E01", mFrm_id, PushBtn)
            imDate_S.Focus()
            Exit Sub
        End If
        If imDate_E.Value Is Nothing Then
            Call subBtnInit(1)
            Call ZZ00_Com.com_showMessage("KK02E01", mFrm_id, PushBtn)
            imDate_E.Focus()
            Exit Sub
        End If

		'未来日チェック
		If Format6(Trim(imDate_S.Text), "yyyymmdd") > Format6(Today, "yyyymmdd") Then
			Call subBtnInit(1)
			Call ZZ00_Com.com_showMessage("KK02E02", mFrm_id, PushBtn)
			imDate_S.Focus()
			Exit Sub
		End If
		If Format6(Trim(imDate_E.Text), "yyyymmdd") > Format6(Today, "yyyymmdd") Then
			Call subBtnInit(1)
			Call ZZ00_Com.com_showMessage("KK02E02", mFrm_id, PushBtn)
			imDate_E.Focus()
			Exit Sub
		End If
		
		'管理年月チェック
		If g_mng_date = KK02g_mng_date Then 'グローバルの管理年月と再取得した管理年月が同じ
			
			If VB.Left(Format6(Trim(imDate_S.Text), "yyyymmdd"), 6) < Format6(DateAdd6("m", -1, Format6(g_mng_date, "####/##") & "/01"), "yyyymm") Then
				Call subBtnInit(1)
				Call ZZ00_Com.com_showMessage("KK02E03", mFrm_id, PushBtn)
				imDate_S.Focus()
				Exit Sub
			End If
			If VB.Left(Format6(Trim(imDate_E.Text), "yyyymmdd"), 6) < Format6(DateAdd6("m", -1, Format6(g_mng_date, "####/##") & "/01"), "yyyymm") Then
				Call subBtnInit(1)
				Call ZZ00_Com.com_showMessage("KK02E03", mFrm_id, PushBtn)
				imDate_E.Focus()
				Exit Sub
			End If
		Else 'グローバルの管理年月と再取得した管理年月が異なる
			Call subBtnInit(1)
			Call ZZ00_Com.com_showMessage("KK02E03", mFrm_id, PushBtn)
			Exit Sub
		End If
		
		'月跨りチェック
		If VB.Left(Trim(imDate_S.Text), 7) <> VB.Left(Trim(imDate_E.Text), 7) Then
			Call subBtnInit(1)
			Call ZZ00_Com.com_showMessage("KK02E04", mFrm_id, PushBtn)
			imDate_S.Focus()
			Exit Sub
		End If
		
		'ボタンのステータス
		Call subBtnInit(2)
		
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-S
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応-E
		
		'指定日の大小チェック
		If Format6(Trim(imDate_S.Text), "yyyymmdd") <= Format6(Trim(imDate_E.Text), "yyyymmdd") Then
			'スタートの方が小さい
			strDate_S = Trim(imDate_S.Text)
			strDate_E = Trim(imDate_E.Text)
		Else
			'エンドの方が小さい
			strDate_S = Trim(imDate_E.Text)
			strDate_E = Trim(imDate_S.Text)
		End If

		'------------ＤＢ読込み--------------
		'製品商談ＤＢ検索
		'（当日）
		If fncGetSeihinsyodan1() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsBSNSTD1 = Nothing
			Exit Sub
		End If
		'（指定日）
		If fncGetSeihinsyodan2() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsBSNSTD2 = Nothing
			Exit Sub
		End If
		
		'修理商談ＤＢ検索
		'（当日）
		If fncGetSyurisyodan1() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsRPRSTD1 = Nothing
			Exit Sub
		End If
		'（指定日）
		If fncGetSyurisyodan2() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsRPRSTD2 = Nothing
			Exit Sub
		End If
		
		'入金管理ＤＢ検索
		'（当日）
		If fncGetNyukin1() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsPAYMNG1 = Nothing
			Exit Sub
		End If
		'（指定日）
		If fncGetNyukin2() = FAILURE Then
			Call subBtnInit(5) 'システムエラー
			rsPAYMNG2 = Nothing
			Exit Sub
		End If

		Call subGridInit() 'グリッドに初期値を設定
		
		'グリットに取得データ表示する
		Call subDataHyouji()
		
		'グリッドのマイナス値を赤色表示する
		Call subValueColorSet()
		
		'グリッドにセットされた値を構造体にセット
		Call subKouzoutaiSet()
		
		Call subTotalSet()

		'ボタンのステータス
		Call subBtnInit(3) '成功
		
		If OverFlowFlg = True Then
			Call ZZ00_Com.com_showMessage("K000E30", mFrm_id, PushBtn)
		End If
		
		'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応
		'    Unload frmKKInfo
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】グリッドのマイナス値を赤色表示する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subValueColorSet()
		Dim i As Short 'グリッドの行番号ループカウンタ
		Dim n As Short 'グリッドの列番号ループカウンタ
		
		'売上グリッド
		With vsfUriage
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			For i = 1 To 8
				.Col = i
				For n = 1 To 18
					.Row = n
					If IsNumeric6(.Text) = True Then
						'マイナス値ならば赤色をセットする
						If .Text < 0 Then
							.CellForeColor = Color.Red 
						Else
							.CellForeColor = Color.Black 
						End If
					Else
						.CellForeColor = Color.Black 
					End If
				Next
			Next
			.Col = -1
			.Row = -1
			
			'画面のちらつきを抑える
			.Redraw = CShort(True)
		End With
		
		'入金グリッド
		With vsfNyukin
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			For i = 1 To 2
				.Col = i
				For n = 1 To 5
					.Row = n
					If IsNumeric6(.Text) = True Then
						'マイナス値ならば赤色をセットする
						If .Text < 0 Then
							.CellForeColor = Color.Red 
						Else
							.CellForeColor = Color.Black 
						End If
					Else
						.CellForeColor = Color.Black 
					End If
				Next
			Next
			.Col = -1
			.Row = -1
			
			'画面のちらつきを抑える
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】製品商談ＤＢよりデータを取得する（当日）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値,O,（SUCCESS：成功、NO_REC：レコードなし、FAILURE：失敗）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetSeihinsyodan1() As Object
		On Error Resume Next
		Err.Clear()
		fncGetSeihinsyodan1 = FAILURE
		
		'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
		'製品商談ＤＢ
        strSQL = "SELECT * FROM(("
		strSQL &= "SELECT "
		strSQL &= "COUNT(bsn_cd) AS DAISU, " 'ご商談番号
        strSQL &= "gds_typecd AS SYOHIN_CD, " '商品区分コード
        strSQL &= "gds_usedcd AS SINCYU_CD, " '新中区分コード
		strSQL &= "SUM(gds_dsct) AS CYOSEI, " '調整額
		strSQL &= "SUM(gds_mainprc) AS KAKAKU, " '車両本体価格
		strSQL &= "SUM(gds_maindsct) AS NEBIKI, " '車両本体値引
		strSQL &= "SUM(gds_auxsamt) AS FUZOKU, " '付属品計
		strSQL &= "SUM(gds_expstx_rgt) AS TETUZUKI, " '登録諸費用Ａ（手続代行費用）
		strSQL &= "SUM(gds_expstx_used) AS SITADORI, " '登録諸費用Ａ（下取車諸手続）
		strSQL &= "SUM(gds_expstx_dlv) AS NOUSYA, " '登録諸費用Ａ（納車費用）
		strSQL &= "SUM(gds_expstx_crmrgt) AS G_BOUHAN, " '登録諸費用Ａ（G防犯登録）
		strSQL &= "SUM(gds_expstx_1amt) AS A1, " '登録諸費用Ａ１金額
		strSQL &= "SUM(gds_expstx_2amt) AS A2, " '登録諸費用Ａ２金額
        strSQL &= "SUM(spr_stcprc) AS GENKA " '商品原価
        strSQL &= "FROM TTB_BSNSTD "
		strSQL = strSQL & "WHERE gds_selldate = #" & imDate_E.Text & "# "
		strSQL &= "AND bsn_statcd = '12' "
        'modified yukuta 削除伝票が出力されないため修正
        'strSQL &= "AND del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY "
		strSQL &= "gds_typecd, " '商品区分コード
		strSQL &= "gds_usedcd " '新中区分コード
        'modified yukuta start 削除台数取得
        strSQL &= ") BSN LEFT JOIN"
        strSQL &= "(SELECT "
        strSQL &= "gds_typecd,"
        strSQL &= "gds_usedcd,"
        strSQL &= "iif(isnull(COUNT(C.bsn_cd)),0,COUNT(C.bsn_cd)) * 2 AS DELDAISU " '削除台数計
        strSQL &= "FROM TTB_BSNSTD AS C "
        strSQL &= "WHERE C.gds_selldate = #" & imDate_E.Text & "# "
        strSQL &= "AND C.bsn_statcd = '12' "
        strSQL &= "AND C.del_flg = -1 "
        strSQL &= "AND not C.target_cd is null "
        strSQL &= "GROUP BY "
        strSQL &= "C.gds_typecd, " '商品区分コード
        strSQL &= "C.gds_usedcd " '新中区分コード
        strSQL &= ")DELDAISU "
        strSQL &= "ON BSN.SYOHIN_CD = DELDAISU.gds_typecd "
        strSQL &= "AND BSN.SINCYU_CD = DELDAISU.gds_usedcd "
        strSQL &= ") LEFT JOIN"
        'modified yukuta end
        strSQL &= "(SELECT "
		strSQL &= "B.gds_typecd,"
		strSQL &= "B.gds_usedcd,"
		strSQL = strSQL & "SUM(A.auxs_amt * A.cnt) AS AUX, " '付属品(単価*数量)計
		strSQL &= "SUM(A.lcharge) As CHARGE " '付属品(工賃)計
		strSQL &= "FROM TTB_BSNSTD AS B "
		strSQL &= "INNER JOIN DTB_BSNAUXS AS A "
		strSQL &= "ON B.bsn_cd = A.bsn_cd "
		strSQL = strSQL & "WHERE B.gds_selldate = #" & imDate_E.Text & "# "
		strSQL &= "AND B.bsn_statcd = '12' "
        'modified yukuta 削除伝票が出力されないため修正
        'strSQL &= "AND B.del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY "
		strSQL &= "B.gds_typecd, " '商品区分コード
		strSQL &= "B.gds_usedcd " '新中区分コード
		strSQL &= ")AUX "
		strSQL &= "ON BSN.SYOHIN_CD = AUX.gds_typecd "
        strSQL &= "AND BSN.SINCYU_CD = AUX.gds_usedcd "
        '/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////

		'レコードセットのオープン
		RetSei1 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsBSNSTD1)
		
		'エラー処理
		Select Case RetSei1
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetSeihinsyodan1", Err.Number, "製品商談ＤＢ取得エラー")
				rsBSNSTD1 = Nothing
				Return FAILURE
		End Select

    End Function

	'--------------------------------------
	'概要
	'【売上入金日計】製品商談ＤＢよりデータを取得する（指定日）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値 ,O,（SUCCESS：成功、NO_REC：レコードなし、FAILURE：失敗）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetSeihinsyodan2() As Object
		On Error Resume Next
		Err.Clear()
		fncGetSeihinsyodan2 = FAILURE
		
		'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
		'製品商談ＤＢ
        strSQL = "SELECT * FROM(("
		strSQL &= "SELECT "
		strSQL &= "COUNT(bsn_cd) AS DAISU, " 'ご商談番号
        strSQL &= "gds_typecd AS SYOHIN_CD, " '商品区分コード
        strSQL &= "gds_usedcd AS SINCYU_CD, " '新中区分コード
		strSQL &= "SUM(gds_dsct) AS CYOSEI, " '調整額
		strSQL &= "SUM(gds_mainprc) AS KAKAKU, " '車両本体価格
		strSQL &= "SUM(gds_maindsct) AS NEBIKI, " '車両本体値引
		strSQL &= "SUM(gds_auxsamt) AS FUZOKU, " '付属品計
		strSQL &= "SUM(gds_expstx_rgt) AS TETUZUKI, " '登録諸費用Ａ（手続代行費用）
		strSQL &= "SUM(gds_expstx_used) AS SITADORI, " '登録諸費用Ａ（下取車諸手続）
		strSQL &= "SUM(gds_expstx_dlv) AS NOUSYA, " '登録諸費用Ａ（納車費用）
		strSQL &= "SUM(gds_expstx_crmrgt) AS G_BOUHAN, " '登録諸費用Ａ（G防犯登録）
		strSQL &= "SUM(gds_expstx_1amt) AS A1, " '登録諸費用Ａ１金額
		strSQL &= "SUM(gds_expstx_2amt) AS A2, " '登録諸費用Ａ２金額
        strSQL &= "SUM(spr_stcprc) AS GENKA " '商品原価
        strSQL &= "FROM TTB_BSNSTD "
		strSQL = strSQL & "WHERE gds_selldate >= #" & strDate_S & "# "
		strSQL = strSQL & "AND gds_selldate <= #" & strDate_E & "# "
		strSQL &= "AND bsn_statcd = '12' "
        'modified yukuta 削除伝票が出力されないため修正
        'strSQL &= "AND del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY "
		strSQL &= "gds_typecd, " '商品区分コード
        strSQL &= "gds_usedcd " '新中区分コード
        'modified yukuta start 削除台数取得
        strSQL &= ") BSN LEFT JOIN"
        strSQL &= "(SELECT "
        strSQL &= "gds_typecd,"
        strSQL &= "gds_usedcd,"
        strSQL &= "iif(isnull(COUNT(C.bsn_cd)),0,COUNT(C.bsn_cd)) * 2 AS DELDAISU " '削除台数計
        strSQL &= "FROM TTB_BSNSTD AS C "
        strSQL = strSQL & "WHERE C.gds_selldate >= #" & strDate_S & "# "
        strSQL = strSQL & "AND C.gds_selldate <= #" & strDate_E & "# "
        strSQL &= "AND C.bsn_statcd = '12' "
        strSQL &= "AND C.del_flg = -1 "
        strSQL &= "AND not C.target_cd is null "
        strSQL &= "GROUP BY "
        strSQL &= "C.gds_typecd, " '商品区分コード
        strSQL &= "C.gds_usedcd " '新中区分コード
        strSQL &= ") DELDAISU "
        strSQL &= "ON BSN.SYOHIN_CD = DELDAISU.gds_typecd "
        strSQL &= "AND BSN.SINCYU_CD = DELDAISU.gds_usedcd "
        'modified yukuta end
        strSQL &= ") LEFT JOIN"
		strSQL &= "(SELECT "
		strSQL &= "B.gds_typecd,"
		strSQL &= "B.gds_usedcd,"
		strSQL = strSQL & "SUM(A.auxs_amt * A.cnt) AS AUX, " '付属品(単価*数量)計
		strSQL &= "SUM(A.lcharge) As CHARGE " '付属品(工賃)計
		strSQL &= "FROM TTB_BSNSTD AS B "
		strSQL &= "INNER JOIN DTB_BSNAUXS AS A "
		strSQL &= "ON B.bsn_cd = A.bsn_cd "
		strSQL = strSQL & "WHERE B.gds_selldate >= #" & strDate_S & "# "
		strSQL = strSQL & "AND B.gds_selldate <= #" & strDate_E & "# "
		strSQL &= "AND B.bsn_statcd = '12' "
        'modified yukuta 削除伝票が出力されないため修正
        'strSQL &= "AND B.del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY "
		strSQL &= "B.gds_typecd, " '商品区分コード
		strSQL &= "B.gds_usedcd " '新中区分コード
		strSQL &= ")AUX "
		strSQL &= "ON BSN.SYOHIN_CD = AUX.gds_typecd "
		strSQL &= "AND BSN.SINCYU_CD = AUX.gds_usedcd "
		'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
		
		'レコードセットのオープン
		RetSei2 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsBSNSTD2)
		
		'エラー処理
		Select Case RetSei2
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetSeihinsyodan2", Err.Number, "製品商談ＤＢ取得エラー")
				rsBSNSTD2 = Nothing
				Return FAILURE
		End Select

    End Function

	'--------------------------------------
	'概要
	'【売上入金日計】修理商談ＤＢよりデータを取得する。（当日)
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値 ,O,（SUCCESS：成功、NO_REC：レコードなし、FAILURE：失敗）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetSyurisyodan1() As Object
		On Error Resume Next
		Err.Clear()
		fncGetSyurisyodan1 = FAILURE
		
		'修理商談ＤＢ
		strSQL = "SELECT "
		strSQL &= "del_flg, " '削除フラグ
		strSQL &= "SUM(parts) AS PARTS_DAI, " '部品代
		strSQL &= "SUM(item) AS ITEM_DAI, " '用品代
		strSQL &= "SUM(oil) AS OIL_DAI, " '油脂代
		strSQL &= "SUM(lcharge) AS LCHARGE_KEI, " '工賃計
		strSQL &= "SUM(gds_expstx_tax) AS TOUROKU_KAZEI, " '登録諸費用（課税）
		strSQL &= "SUM(rpr_dsct) AS CYOUSEI_KAZEI " '調整額（課税）
		strSQL &= "FROM TTB_RPRSTD "
		strSQL &= "WHERE (bsn_statcd = '22' OR bsn_statcd = '32') " '製品商談ステータス
		'2001/12/19 UPD
		strSQL = strSQL & "AND rpr_selldate = #" & imDate_E.Text & "# "	'売上年月日
        strSQL &= "AND del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY del_flg; "
		
		'レコードセットのオープン
		RetSri1 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsRPRSTD1)
		'エラー処理
		
		Select Case RetSri1
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetSyurisyodan1", Err.Number, Err.Description, "修理商談ＤＢ取得エラー")
				rsRPRSTD1 = Nothing
				Return FAILURE
		End Select

	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】修理商談ＤＢよりデータを取得する。（指定日）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値 ,O,（SUCCESS：成功、NO_REC：レコードなし、FAILURE：失敗）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetSyurisyodan2() As Object
		On Error Resume Next
		Err.Clear()
		fncGetSyurisyodan2 = FAILURE
		
		'修理商談ＤＢ
		strSQL = "SELECT "
		strSQL &= "del_flg, " '削除フラグ
		strSQL &= "SUM(parts) AS PARTS_DAI, " '部品代
		strSQL &= "SUM(item) AS ITEM_DAI, " '用品代
		strSQL &= "SUM(oil) AS OIL_DAI, " '油脂代
		strSQL &= "SUM(lcharge) AS LCHARGE_KEI, " '工賃計
		strSQL &= "SUM(gds_expstx_tax) AS TOUROKU_KAZEI, " '登録諸費用（課税）
		strSQL &= "SUM(rpr_dsct) AS CYOUSEI_KAZEI " '調整額（課税）
		strSQL &= "FROM TTB_RPRSTD "
		strSQL &= "WHERE (bsn_statcd = '22' OR bsn_statcd = '32') " '商談ステータスコード
		strSQL = strSQL & "AND rpr_selldate >= #" & strDate_S & "# " '売上年月日
		strSQL = strSQL & "AND rpr_selldate <= #" & strDate_E & "# " '売上年月日
        strSQL &= "AND del_flg = 0 " '削除フラグ
		strSQL &= "GROUP BY del_flg; "
		
		'レコードセットのオープン
		RetSri2 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsRPRSTD2)
		
		'エラー処理
		Select Case RetSri2
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetSyurisyodan2", Err.Number, "修理商談ＤＢ取得エラー")
				rsRPRSTD2 = Nothing
				Return FAILURE
		End Select

	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】店舗情報マスタよりデータを取得する
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値 ,O,（SUCCESS：成功、NO_REC：レコードなし、FAILURE：失敗）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetTenpo() As Object
		On Error Resume Next
		Err.Clear()
		fncGetTenpo = FAILURE
		
		'店舗情報マスタ
		strSQL = "SELECT "
		strSQL &= "store_cd, " '販売店コード
		strSQL &= "store_nm, " '販売店名
		strSQL &= "ctl_date, " '管理年月
		
		strSQL &= "auxs_cstrate AS F_GENKARITU, " '付属品原価率
		strSQL &= "item_cstrate AS Y_GENKARITU, " '用品原価率
		strSQL &= "prt_cstrate  AS B_GENKARITU, " '部品原価率
		strSQL &= "oil_cstrate  AS O_GENKARITU " '油脂類原価率
		strSQL &= "FROM MTB_STOREINF;"
		
		'レコードセットのオープン
		RetTen = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsSTOREINF)
		'エラー処理
		Select Case RetTen
			Case 0
				KK02g_mng_date = rsSTOREINF.Fields("ctl_date").Value
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetTenpo", Err.Number, "店舗情報マスタ取得エラー")
				rsSTOREINF = Nothing
				Return FAILURE
		End Select
	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】入金管理ＤＢよりデータを取得する（当日）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetNyukin1() As Object
		On Error Resume Next
		Err.Clear()
		fncGetNyukin1 = FAILURE
		
		'入金管理ＤＢ
		strSQL = "SELECT "
		strSQL &= "SUM(pay_cash) AS GENKIN, " '現金入金額
		strSQL &= "SUM(pay_crdt) AS CREGET, " 'クレジット入金額
		strSQL &= "SUM(pay_trd)  AS SITADORI, " '下取入金額
		strSQL &= "SUM(pay_oth)  AS SONOTA, " 'その他入金額
		'2001/12/19 UPD
		strSQL &= "SUM(pay_disc) AS NEBIKI " '回収時値引き
		
		strSQL &= "FROM TTB_PAYMNG "
		'2001/12/19 UPD
		strSQL = strSQL & "WHERE (pay_date = #" & imDate_E.Text & "#); "
		
		'レコードセットのオープン
		RetNyu1 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsPAYMNG1)
		'エラー処理
		Select Case RetNyu1
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
				Call ZZ00_Com.com_showMessage("K000E28", mFrm_id, PushBtn, FormID, "fncGetSeihinsyodan1", Err.Number, "")
				Return SUCCESS
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetNyukin1", Err.Number, "入金管理ＤＢ取得エラー")
				rsPAYMNG1 = Nothing
				Return FAILURE
		End Select
	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】入金管理ＤＢよりデータを取得する（指定日）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function fncGetNyukin2() As Object
		On Error Resume Next
		Err.Clear()
		fncGetNyukin2 = FAILURE
		
		'入金管理ＤＢ
		strSQL = "SELECT "
		strSQL &= "SUM(pay_cash) AS GENKIN, " '現金入金額
		strSQL &= "SUM(pay_crdt) AS CREGET, " 'クレジット入金額
		strSQL &= "SUM(pay_trd)  AS SITADORI, " '下取入金額
		strSQL &= "SUM(pay_oth) AS SONOTA, " 'その他入金額
		'2001/12/19 UPD
		strSQL &= "SUM(pay_disc) AS NEBIKI " '回収時値引き
		
		strSQL &= "FROM TTB_PAYMNG "
		strSQL = strSQL & "WHERE (pay_date >= #" & strDate_S & "#) "
		strSQL = strSQL & "AND (pay_date <= #" & strDate_E & "#);"
		
		'レコードセットのオープン
		RetNyu2 = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsPAYMNG2)
		'エラー処理
		Select Case RetNyu2
			Case 0
				Return SUCCESS
			Case 1 'レコードなし
				Return NO_REC
			Case 2 'ロックエラー
				Call ZZ00_Com.com_showMessage("K000E28", mFrm_id, PushBtn, FormID, "fncGetSeihinsyodan1", Err.Number, "")
				Return SUCCESS
			Case 3 'その他エラー
				Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, FormID, "fncGetNyukin2", Err.Number, "入金管理ＤＢ取得エラー")
				rsPAYMNG2 = Nothing
				Return FAILURE
		End Select
		
	End Function
	
	'--------------------------------------
	'概要
	'【売上入金日計】各ＤＢのレコード存在状況により、計算パターンを振り分ける
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subDataHyouji()
		On Error Resume Next
		Err.Clear()
		
		'***** 売上実績　当日分 *****
		If RetSei1 = 0 Then
			If RetSri1 = 0 Then
				'製品商談、修理商談ともにレコードあり
				Call subUriageSet_Main(rsBSNSTD1, rsRPRSTD1, 1)
			Else
				'製品商談のみレコードあり
				Call subUriageSet_Main2(rsBSNSTD1, 1)
			End If
		Else
			If RetSri1 = 0 Then
				'修理商談のみレコードあり
				Call subUriageSet_Main1(rsRPRSTD1, 1)
			Else
				'製品商談、修理商談ともにレコードなし
			End If
		End If
		
		'***** 売上実績　指定日分 *****
		If RetSei2 = 0 Then
			If RetSri2 = 0 Then
				'製品商談、修理商談ともにレコードあり
				Call subUriageSet_Main(rsBSNSTD2, rsRPRSTD2, 5)
			Else
				'製品商談のみレコードあり
				Call subUriageSet_Main2(rsBSNSTD2, 5)
			End If
		Else
			If RetSri2 = 0 Then
				'修理商談のみレコードあり
				Call subUriageSet_Main1(rsRPRSTD2, 5)
			Else
				'製品商談、修理商談ともにレコードなし
			End If
		End If

		'***** 入金管理グリットコントロールに値をセットする。（レコードがなければ処理をとばす）*****
		If RetNyu1 = 0 Then
			Call subNyukin_GridSet(rsPAYMNG1, 1)
		End If
		
		If RetNyu2 = 0 Then
			Call subNyukin_GridSet(rsPAYMNG2, 2)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】売上実績セット（製品商談、修理商談レコードセットありの場合）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'rs_SEIHIN  ,I,     製品商談レコードセット
	'rs_SYURI   ,I,     修理商談レコードセット
	'intColCnt  ,I,     列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subUriageSet_Main(ByRef rs_SEIHIN As ADODB.RecordSet, ByRef rs_SYURI As ADODB.RecordSet, ByRef intColCnt As Short)
		On Error Resume Next
		Err.Clear()
		
		Dim n As Short = 0
		Dim lngNullCNT As Integer 'NULLチェックカウンター
		
		'変数の初期化
		lngSyohiyou_Kazei = 0 '諸費用（課税）
		lngCyouseigaku = 0 '調整額（値引）
		lngFuzokuhin = 0 '付属品計
		'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
		lngAuxamt = 0 '付属品(単価*数量)計
		lngAuxcharge = 0 '付属品工賃計
		'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
		'ループカウンタ
		
		With vsfUriage
			
			'グリッドのプロパティ設定
            For n = intColCnt To intColCnt + 3
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 Start
                .ColFormat(n) = "###,###,##0"
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 End
            Next
			
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			rs_SEIHIN.MoveFirst()
			
			'*** 計算（二輪新車～その他中古）***
			Do While Not rs_SEIHIN.EOF
				
				'製品商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rs_SEIHIN.Fields.Count - 1
					If IsNull6(rs_SEIHIN.Fields(lngNullCNT).Value) = True Then
						rs_SEIHIN.Fields(lngNullCNT).Value = 0
					End If
				Next
				
				strKubun = rs_SEIHIN.Fields("SYOHIN_CD").Value & rs_SEIHIN.Fields("SINCYU_CD").Value
				'商品区分、新中区分による場合わけ
				Select Case strKubun
						'二輪新車
					Case "10"
						.Row = 1
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'二輪中古
					Case "11"
						.Row = 2
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'四輪新車
					Case "20"
						.Row = 3
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'四輪中古
					Case "21"
						.Row = 4
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'自転車新車
					Case "30"
						.Row = 5
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'自転車中古
					Case "31"
						.Row = 6
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'汎用機新車
					Case "40"
						.Row = 7
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'汎用機中古
					Case "41"
						.Row = 8
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'その他新車
					Case "50"
						.Row = 9
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'その他中古
					Case "51"
						.Row = 10
						Call subGridSet1(rs_SEIHIN, intColCnt)
				End Select

				'諸費用（課税）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("TETUZUKI").Value) '登録諸費用Ａ（手続代行費用）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("SITADORI").Value) '登録諸費用Ａ（下取車諸手続）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("NOUSYA").Value) '登録諸費用Ａ（納車費用）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("G_BOUHAN").Value) '登録諸費用Ａ（G防犯登録）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("A1").Value) '登録諸費用Ａ１金額
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("A2").Value) '登録諸費用Ａ２金額
				
				'付属品計
				lngFuzokuhin += NullChk(rs_SEIHIN.Fields("FUZOKU").Value)
				'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
				lngAuxamt += NullChk(rs_SEIHIN.Fields("AUX").Value)
				lngAuxcharge += NullChk(rs_SEIHIN.Fields("CHARGE").Value)
				'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
				
				'調整額
				lngCyouseigaku = lngCyouseigaku + NullChk(rs_SEIHIN.Fields("CYOSEI").Value) + NullChk(rs_SEIHIN.Fields("NEBIKI").Value) '2001/12/19
				
				rs_SEIHIN.CancelUpdate()
				rs_SEIHIN.MoveNext()
			Loop

			'諸費用（課税）の表示
			lngSyohiyou_Kazei += NullChk(rs_SYURI.Fields("TOUROKU_KAZEI").Value) '登録諸費用（課税）
			.Row = 11
			.Col = intColCnt + 1
			.Text = LenChk(lngSyohiyou_Kazei)
			.Col = intColCnt + 3
			.Text = LenChk(lngSyohiyou_Kazei)
			
			'--- 付属品計の表示 ---
			.Row = 12
			.Col = intColCnt + 1
			.Text = LenChk(lngFuzokuhin) '売上高
			
			'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(lngAuxamt * (rsSTOREINF.Fields("F_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(lngFuzokuhin - NullChk(lngAuxamt * (rsSTOREINF.Fields("F_GENKARITU").Value / 100)), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(lngFuzokuhin) '粗利
			End If
			'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
			
			'--- 部品 ---
			.Row = 13
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("PARTS_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("PARTS_DAI").Value * (rsSTOREINF.Fields("B_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("PARTS_DAI").Value) - NullChk(rs_SYURI.Fields("PARTS_DAI").Value * (rsSTOREINF.Fields("B_GENKARITU").Value / 100)), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("PARTS_DAI").Value)) '粗利
			End If

			'--- 用品 ---
			.Row = 14
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("ITEM_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("ITEM_DAI").Value * (rsSTOREINF.Fields("Y_GENKARITU").Value / 100)), "0"))	'原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("ITEM_DAI").Value) - NullChk(rs_SYURI.Fields("ITEM_DAI").Value * (rsSTOREINF.Fields("Y_GENKARITU").Value / 100)), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("ITEM_DAI").Value)) '粗利
			End If

			'--- 油脂 ---
			.Row = 15
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("OIL_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("OIL_DAI").Value * (rsSTOREINF.Fields("O_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("OIL_DAI").Value) - NullChk(rs_SYURI.Fields("OIL_DAI").Value * (rsSTOREINF.Fields("O_GENKARITU").Value / 100)), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("OIL_DAI").Value)) '粗利
			End If

			'--- 工賃 ---
			.Row = 16
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("LCHARGE_KEI").Value)) '売上高
			.Col = intColCnt + 3
			.Text = LenChk(NullChk(rs_SYURI.Fields("LCHARGE_KEI").Value)) '粗利
			
			'--- 調整額 ---
			.Row = 17
			.Col = intColCnt + 1
			.Text = LenChk(lngCyouseigaku + NullChk(rs_SYURI.Fields("CYOUSEI_KAZEI").Value)) '売上高
			
			'----　合計　----
			Call subGridSet_Goukei(intColCnt)
			
			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】売上実績セット（製品商談レコードセットなしの場合）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'rs_SYURI   ,I,     修理商談レコードセット
	'intColCnt  ,I,     列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subUriageSet_Main1(ByRef rs_SYURI As ADODB.RecordSet, ByRef intColCnt As Short)
		On Error Resume Next
		Err.Clear()
		
		Dim n As Short = 0
		
		With vsfUriage
			
			'グリッドのプロパティ設定
            For n = intColCnt To intColCnt + 3
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 Start
                .ColFormat(n) = "###,###,##0"
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 End
            Next
			
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
            '--- 諸費用（課税） ---
            .Row = 11
            .Col = intColCnt + 1 '売上高
            .Text = LenChk(NullChk(rs_SYURI.Fields("TOUROKU_KAZEI").Value)) '登録諸費用（課税）
            .Col = intColCnt + 3 '粗利
            .Text = LenChk(NullChk(rs_SYURI.Fields("TOUROKU_KAZEI").Value)) '登録諸費用（課税）

			'--- 部品 ---
			.Row = 13
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("PARTS_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("PARTS_DAI").Value * (rsSTOREINF.Fields("B_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("PARTS_DAI").Value) - NullChk((rs_SYURI.Fields("PARTS_DAI").Value * (rsSTOREINF.Fields("B_GENKARITU").Value / 100))), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("PARTS_DAI").Value)) '粗利
			End If

			'--- 用品 ---
			.Row = 14
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("ITEM_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("ITEM_DAI").Value) * (NullChk(rsSTOREINF.Fields("Y_GENKARITU").Value) / 100), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("ITEM_DAI").Value) - NullChk((rs_SYURI.Fields("ITEM_DAI").Value * (rsSTOREINF.Fields("Y_GENKARITU").Value / 100))), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("ITEM_DAI").Value)) '粗利
			End If

			'--- 油脂 ---
			.Row = 15
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("OIL_DAI").Value)) '売上高
			
			If RetTen <> 1 Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("OIL_DAI").Value * (rsSTOREINF.Fields("O_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(NullChk(rs_SYURI.Fields("OIL_DAI").Value) - NullChk((rs_SYURI.Fields("OIL_DAI").Value * (rsSTOREINF.Fields("O_GENKARITU").Value / 100))), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(NullChk(rs_SYURI.Fields("OIL_DAI").Value)) '粗利
			End If

			'--- 工賃 ---
			.Row = 16
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("LCHARGE_KEI").Value)) '売上高
			.Col = intColCnt + 3
			.Text = LenChk(NullChk(rs_SYURI.Fields("LCHARGE_KEI").Value)) '粗利
			
			'--- 調整額 ---
			.Row = 17
			.Col = intColCnt + 1
			.Text = LenChk(NullChk(rs_SYURI.Fields("CYOUSEI_KAZEI").Value)) '売上高
			
			'----　合計　----
			Call subGridSet_Goukei(intColCnt)
			
			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】売上グリットをセット（修理商談レコードセットなしの場合）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'rs_SEIHIN  ,I, 製品商談レコードセット
	'intColCnt  ,I, 列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subUriageSet_Main2(ByRef rs_SEIHIN As ADODB.RecordSet, ByRef intColCnt As Short)
		On Error Resume Next
		Err.Clear()
		Dim n As Short = 0
		Dim lngNullCNT As Integer 'NULLチェックカウンター
		
		'変数の初期化
		lngSyohiyou_Kazei = 0 '諸費用（課税）
		lngCyouseigaku = 0 '調整額（値引）
		lngFuzokuhin = 0 '付属品計
		'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
		lngAuxamt = 0 '付属品(単価*数量)計
		lngAuxcharge = 0 '付属品工賃計
		'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
		'ループカウンタ
		
		With vsfUriage
			'グリッドのプロパティ設定
            For n = intColCnt To intColCnt + 3
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 Start
                .ColFormat(n) = "###,###,##0"
                ' 2014/01/30 Ver5.00 フォーマットバグ修正 End
            Next
			
			'画面のちらつきを抑える
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			rs_SEIHIN.MoveFirst()
			
			'*** 計算（二輪新車～その他中古）***
			Do While Not rs_SEIHIN.EOF
				
				'製品商談TBLのNULL値変換処理
				For lngNullCNT = 0 To rs_SEIHIN.Fields.Count - 1
					If IsNull6(rs_SEIHIN.Fields(lngNullCNT).Value) = True Then
						rs_SEIHIN.Fields(lngNullCNT).Value = 0
					End If
				Next
				
				strKubun = rs_SEIHIN.Fields("SYOHIN_CD").Value & rs_SEIHIN.Fields("SINCYU_CD").Value
				'商品区分、新中区分による場合わけ
				Select Case strKubun
						'二輪新車
					Case "10"
						.Row = 1
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'二輪中古
					Case "11"
						.Row = 2
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'四輪新車
					Case "20"
						.Row = 3
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'四輪中古
					Case "21"
						.Row = 4
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'自転車新車
					Case "30"
						.Row = 5
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'自転車中古
					Case "31"
						.Row = 6
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'汎用機新車
					Case "40"
						.Row = 7
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'汎用機中古
					Case "41"
						.Row = 8
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'その他新車
					Case "50"
						.Row = 9
						Call subGridSet1(rs_SEIHIN, intColCnt)
						'その他中古
					Case "51"
						.Row = 10
						Call subGridSet1(rs_SEIHIN, intColCnt)
				End Select

				'諸費用（課税）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("TETUZUKI").Value) '登録諸費用Ａ（手続代行費用）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("SITADORI").Value) '登録諸費用Ａ（下取車諸手続）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("NOUSYA").Value) '登録諸費用Ａ（納車費用）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("G_BOUHAN").Value) '登録諸費用Ａ（G防犯登録）
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("A1").Value) '登録諸費用Ａ１金額
				lngSyohiyou_Kazei += NullChk(rs_SEIHIN.Fields("A2").Value) '登録諸費用Ａ２金額
				
				'付属品計
				lngFuzokuhin += NullChk(rs_SEIHIN.Fields("FUZOKU").Value)
				'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
				lngAuxamt += NullChk(rs_SEIHIN.Fields("AUX").Value)
				lngAuxcharge += NullChk(rs_SEIHIN.Fields("CHARGE").Value)
				'/////追加 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
				
				'調整額
				lngCyouseigaku = lngCyouseigaku + NullChk(rs_SEIHIN.Fields("CYOSEI").Value) + NullChk(rs_SEIHIN.Fields("NEBIKI").Value) '2001/12/19
				
				rs_SEIHIN.CancelUpdate()
				rs_SEIHIN.MoveNext()
			Loop

			'--- 諸費用（課税） ---
			lngSyohiyou_Kazei = lngSyohiyou_Kazei '登録諸費用（課税）
			.Row = 11
			.Col = intColCnt + 1
			.Text = LenChk(lngSyohiyou_Kazei)
			.Col = intColCnt + 3
			.Text = LenChk(lngSyohiyou_Kazei)

			'--- 付属品計の表示 ---
			.Row = 12
			.Col = intColCnt + 1
			.Text = LenChk(lngFuzokuhin) '売上高
			
			'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_S /////
			If RetTen <> 1 Then
				'        If fncGetTenpo <> NO_REC Then
				'店舗情報マスタのレコードセットありの場合
				.Col = intColCnt + 2
				.Text = LenChk(Format6(NullChk(lngAuxamt * (rsSTOREINF.Fields("F_GENKARITU").Value / 100)), "0")) '原価
				.Col = intColCnt + 3
				.Text = LenChk(Format6(lngFuzokuhin - NullChk(lngAuxamt * (rsSTOREINF.Fields("F_GENKARITU").Value / 100)), "0")) '粗利
			Else
				'レコードセットなしの場合
				.Col = intColCnt + 3
				.Text = LenChk(lngFuzokuhin) '粗利
			End If
			'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0302-02対応_E /////
			
			'2001/11/01　add matubara
			'--- 調整額 ---
			.Row = 17
			.Col = intColCnt + 1
			.Text = LenChk(lngCyouseigaku) '売上高
			'2001/11/01　add matubara
			
			'----　合計　----
			Call subGridSet_Goukei(intColCnt)
			
			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With
	End Sub
	
	'--------------------------------------
	'概要
	'【売上入金日計】入金グリッドをセットする（当日、指定日共用）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'rs ,I, 入金管理レコードセット
	'i  ,I, 列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subNyukin_GridSet(ByRef rs As ADODB.RecordSet, ByRef i As Short)
		On Error Resume Next
		Err.Clear()
		
		Dim curNebiki As Decimal = 0

		With vsfNyukin
            'グリッドのプロパティ設定
            ' 2014/01/30 Ver5.00 フォーマットバグ修正 Start
            .ColFormat(i) = "###,###,##0"
            ' 2014/01/30 Ver5.00 フォーマットバグ修正 End

			' 再描画を一次中止してちらつきを防止します。
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			rs.MoveFirst()
			Do While Not rs.EOF
				.Col = i
				'現金
				.Row = 1
				.Text = LenChk2(NullChk(rs.Fields("GENKIN").Value))
				'クレジット
				.Row = 2
				.Text = LenChk2(NullChk(rs.Fields("CREGET").Value))
				'下取
				.Row = 3
				.Text = LenChk2(NullChk(rs.Fields("SITADORI").Value))
				'その他
				.Row = 4
				.Text = LenChk2(NullChk(rs.Fields("SONOTA").Value))
				
				'2001/12/19 UPD
				'回収時値引き
				curNebiki = LenChk2(NullChk(rs.Fields("NEBIKI").Value))
				
				'合計
				.Row = 5
				.Text = LenChk2(NullChk(rs.Fields("GENKIN").Value) + NullChk(rs.Fields("CREGET").Value) + NullChk(rs.Fields("SITADORI").Value) + NullChk(rs.Fields("SONOTA").Value))
				' MODIFIED esaki
				rs.CancelUpdate()
				rs.MoveNext()
			Loop

			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With
		
		'2001/12/19 UPD   START
		'調整額値引きのセット
		With vsfUriage
			.Row = 17
			If i = 1 Then
				.Col = 2 '集計日売上高
				.Text = .TextMatrix(17, 2) - curNebiki
				.Col = 4 '集計日粗利額
				.Text = .TextMatrix(17, 2)
			End If
			If i = 2 Then
				.Col = 6 '累計売上高
				.Text = .TextMatrix(17, 6) - curNebiki
				.Col = 8 '累計粗利額
				.Text = .TextMatrix(17, 6)
			End If
		End With
		'2001/12/19 UPD   END
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】グリッドコントロールに値をセットする（二輪新車～その他中古）　　当日分、指定日分共通
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'rs ,I, 製品商談レコードセット
	'i  ,I, 列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subGridSet1(ByRef rs As ADODB.Recordset, ByRef i As Short)
		On Error Resume Next
		Err.Clear()
		With vsfUriage
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			'売上台数
            .Col = i
            'modified yukuta 削除台数の反映
            .Text = LenChk(NullChk(rs.Fields("DAISU").Value) - rs.Fields("DELDAISU").Value)
            '売上高・・・・①
			.Col = i + 1
			.Text = LenChk(NullChk(rs.Fields("KAKAKU").Value)) '2001/12/19
			'原価・・・・・②
			.Col = i + 2
			.Text = NullChk(rs.Fields("GENKA").Value)
			'粗利額・・・・①－②
			.Col = i + 3
			.Text = LenChk(NullChk(rs.Fields("KAKAKU").Value) - NullChk(rs.Fields("GENKA").Value))
			'2001/12/19
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】合計の計算（売上）　当日分、指定日分共通
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'i  ,I, 列番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subGridSet_Goukei(ByRef i As Short)
		On Error Resume Next
		Err.Clear()
		With vsfUriage
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			.Row = 18
			.Col = i '（売上台数）
			.Text = LenChk(CDec(.TextMatrix(1, i)) + CDec(.TextMatrix(2, i)) + CDec(.TextMatrix(3, i)) + CDec(.TextMatrix(4, i)) + CDec(.TextMatrix(5, i)) + CDec(.TextMatrix(6, i)) + CDec(.TextMatrix(7, i)) + CDec(.TextMatrix(8, i)) + CDec(.TextMatrix(9, i)) + CDec(.TextMatrix(10, i)))

			.Col = i + 1 '（売上高）
			.Text = LenChk(CDec(.TextMatrix(1, i + 1)) + CDec(.TextMatrix(2, i + 1)) + CDec(.TextMatrix(3, i + 1)) + CDec(.TextMatrix(4, i + 1)) + CDec(.TextMatrix(5, i + 1)) + CDec(.TextMatrix(6, i + 1)) + CDec(.TextMatrix(7, i + 1)) + CDec(.TextMatrix(8, i + 1)) + CDec(.TextMatrix(9, i + 1)) + CDec(.TextMatrix(10, i + 1)) + CDec(.TextMatrix(11, i + 1)) + CDec(.TextMatrix(12, i + 1)) + CDec(.TextMatrix(13, i + 1)) + CDec(.TextMatrix(14, i + 1)) + CDec(.TextMatrix(15, i + 1)) + CDec(.TextMatrix(16, i + 1)) + CDec(.TextMatrix(17, i + 1)))

			.Col = i + 2 '（原価）　   売上高*(原価率/100)
			.Text = LenChk(CDec(.TextMatrix(1, i + 2)) + CDec(.TextMatrix(2, i + 2)) + CDec(.TextMatrix(3, i + 2)) + CDec(.TextMatrix(4, i + 2)) + CDec(.TextMatrix(5, i + 2)) + CDec(.TextMatrix(6, i + 2)) + CDec(.TextMatrix(7, i + 2)) + CDec(.TextMatrix(8, i + 2)) + CDec(.TextMatrix(9, i + 2)) + CDec(.TextMatrix(10, i + 2)) + CDec(.TextMatrix(12, i + 2)) + CDec(.TextMatrix(13, i + 2)) + CDec(.TextMatrix(14, i + 2)) + CDec(.TextMatrix(15, i + 2)))

			.Col = i + 3 '（粗利額）   売上高-原価
			.Text = LenChk(CDec(.TextMatrix(1, i + 3)) + CDec(.TextMatrix(2, i + 3)) + CDec(.TextMatrix(3, i + 3)) + CDec(.TextMatrix(4, i + 3)) + CDec(.TextMatrix(5, i + 3)) + CDec(.TextMatrix(6, i + 3)) + CDec(.TextMatrix(7, i + 3)) + CDec(.TextMatrix(8, i + 3)) + CDec(.TextMatrix(9, i + 3)) + CDec(.TextMatrix(10, i + 3)) + CDec(.TextMatrix(11, i + 3)) + CDec(.TextMatrix(12, i + 3)) + CDec(.TextMatrix(13, i + 3)) + CDec(.TextMatrix(14, i + 3)) + CDec(.TextMatrix(15, i + 3)) + CDec(.TextMatrix(16, i + 3)) + CDec(.TextMatrix(17, i + 3)))
			.Redraw = CShort(True)
		End With
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】印刷ボタン押下処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub cmdInsatu_Click() Handles cmdInsatu.Click
		On Error Resume Next
		Err.Clear()

		Dim lngNullCNT As Integer 'NULLチェックカウンター
		Dim i As Integer

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		'印刷確認メッセージ
		Call ZZ00_Com.com_showMessage("KK02Q05", mFrm_id, PushBtn)
		If PushBtn = MsgBoxResult.Cancel Then
			Exit Sub
		End If

		' MODIFIED nagano START
		' TODO: Dim Prt_com As Object = CreateObject6("HITOSSUB.Report")
		asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		Dim Prt_com As Object = asmCom.CreateInstance("hitossub.Report")
		' MODIFIED nagano END

		'印刷ファイル共通画面オブジェクト
		If Err.Number <> 0 Then
			Prt_com = Nothing
			Exit Sub
		End If

		'販売店コード、販売店名のセット
		'店舗情報TBLのNULL値変換処理
		For lngNullCNT = 0 To rsSTOREINF.Fields.Count - 1
			If IsNull6(rsSTOREINF.Fields(lngNullCNT).Value) = True Then
				rsSTOREINF.Fields(lngNullCNT).Value = 0
			End If
		Next

		'合計設定処理
		Uri(UBound6(Uri)).slscnt = 0
		Uri(UBound6(Uri)).r_sell = 0
		Uri(UBound6(Uri)).r_selcst = 0
		Uri(UBound6(Uri)).r_gamt = 0
		Uri(UBound6(Uri)).gr_slscnt = 0
		Uri(UBound6(Uri)).gr_sell = 0
		Uri(UBound6(Uri)).gr_selcst = 0
		Uri(UBound6(Uri)).gr_gamt = 0
		For i = LBound6(Uri) To UBound6(Uri) - 1
			Uri(UBound6(Uri)).slscnt += Uri(i).slscnt
			Uri(UBound6(Uri)).r_sell += Uri(i).r_sell
			Uri(UBound6(Uri)).r_selcst += Uri(i).r_selcst
			Uri(UBound6(Uri)).r_gamt += Uri(i).r_gamt
			Uri(UBound6(Uri)).gr_slscnt += Uri(i).gr_slscnt
			Uri(UBound6(Uri)).gr_sell += Uri(i).gr_sell
			Uri(UBound6(Uri)).gr_selcst += Uri(i).gr_selcst
			Uri(UBound6(Uri)).gr_gamt += Uri(i).gr_gamt
		Next

		If Prt_com.KKU_Print(ZZ00_Com, Head, Uri, Nyu) = FAILURE Then
		End If

		Prt_com = Nothing

	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】メニューに戻るボタン押下時
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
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
	'【売上入金日計】メニューボタン押下時
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Index  ,I, 押下されたボタン番号
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		Dim wIntRet As Short
		Dim wIntBtn As Short

		On Error Resume Next
		Err.Clear()

		'共通メニューボタン押下関数を呼び出す
		wIntRet = ZZ00_Com.com_MenuBtnClick(btnAplMenu, FormID, Index, NextScreenId)

		If wIntRet <> 0 Then
			wIntRet = ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "btnAplMenu_Click", "" & Err.Number & "", "" & Err.Description & "")
			Me.Enabled = True
			cmdInsatu.Enabled = False
			Exit Sub
		End If

		Unload6(Me)

	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】ハードコピーアイコンクリック処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   無し
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub imgHCopy_Click() Handles imgHCopy.Click
		On Error Resume Next
		Err.Clear()

		'共通ハードコピー関数を呼び出す
		If ZZ00_Com.com_prtScreenImage = 1 Then	'エラー
			Call ZZ00_Com.com_showMessage("K000E14", mFrm_id, PushBtn)
		End If
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】×ボタン押下時
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I,     クローズキャンセル
	'UnloadMode     ,I,     ×ボタン押下判定
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		On Error Resume Next
		Err.Clear()

		If rsBSNSTD1 IsNot Nothing Then	'製品商談レコードセット（当日用）
			rsBSNSTD1 = Nothing	'破棄する
		End If
		If rsBSNSTD2 IsNot Nothing Then	'製品商談レコードセット（指定日用）
			rsBSNSTD2 = Nothing	'破棄する
		End If
		If rsRPRSTD1 IsNot Nothing Then	'修理商談レコードセット（当日用）
			rsRPRSTD1 = Nothing	'破棄する
		End If
		If rsRPRSTD2 IsNot Nothing Then	'修理商談レコードセット（指定日用）
			rsRPRSTD2 = Nothing	'破棄する
		End If
		If rsPAYMNG1 IsNot Nothing Then	'入金管理レコードセット（当日用）
			rsPAYMNG1 = Nothing	'破棄する
		End If
		If rsPAYMNG2 IsNot Nothing Then	'入金管理レコードセット（指定日用）
			rsPAYMNG2 = Nothing	'破棄する
		End If
		If rsSTOREINF IsNot Nothing Then '店舗情報マスタレコードセット
			rsSTOREINF = Nothing '破棄する
		End If

		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KK21"
		End If

	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】フォームアンロード
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I,     クローズキャンセル
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		If Me IsNot Nothing Then '
			'EXCLUDED: Me = Nothing '
		End If
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】ＮＵＬＬチェック
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Expression ,I, ＮＵＬＬ判定を行いたいデータ
	'戻り値     ,O, （Expression：正常、0：ＮＵＬＬだった場合）
	'
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
    Private Function NullChk(ByRef Expression As Object) As Object
        On Error Resume Next
        Err.Clear()
        If IsNull6(Expression) = True Then
            Return 0
        Else
            Return Expression
        End If
    End Function

	'--------------------------------------
	'概要
	'【売上入金日計】ＭＡＸ桁数チェック処理（売上用）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Expression ,I, 桁数判定する対象データ
	'戻り値     ,O,（Expression：正常、99999999：桁あふれ（正）、-99999999：桁あふれ（負））
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function LenChk(ByRef Expression As Decimal) As Decimal
		On Error Resume Next
		Err.Clear()
		LenChk = Expression
		If Expression >= 0 Then
			' MODIFIED sugisawa LenB ->GetEncoding()..GetByteCount
			' TODO :If System.Text.Encoding.GetEncoding("Shift-Jis").GetByteCount(Trim(Expression)) > 8 Then '99999999
			If Expression > 99999999 Then '99999999
				LenChk = 99999999
				OverFlowFlg = True
			End If
		Else
			'マイナス
			' MODIFIED sugisawa LenB ->GetEncoding()..GetByteCount
			' TODO :If System.Text.Encoding.GetEncoding("Shift-Jis").GetByteCount(Trim(Expression)) > 9 Then '-99999999
			If Expression < -99999999 Then	'-99999999
				LenChk = -99999999
				OverFlowFlg = True
			End If
		End If
	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】ＭＡＸ桁数チェック処理（入金用）
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'Expression ,I, 桁数判定する対象データ
	'戻り値     ,O,（Expression：正常、999999999：桁あふれ（正）、-999999999：桁あふれ（負））
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Function LenChk2(ByRef Expression As Decimal) As Decimal
		On Error Resume Next
		Err.Clear()
		LenChk2 = Expression
		If Expression >= 0 Then
			' MODIFIED sugisawa LenB ->GetEncoding()..GetByteCount
			' TODO :If System.Text.Encoding.GetEncoding("Shift-Jis").GetByteCount(Trim(Expression)) > 9 Then '999999999
			If Expression > 999999999 Then '999999999
				LenChk2 = 999999999
				OverFlowFlg = True
			End If
		Else
			'マイナス
			' MODIFIED sugisawa LenB ->GetEncoding()..GetByteCount
			' TODO :If System.Text.Encoding.GetEncoding("Shift-Jis").GetByteCount(Trim(Expression)) > 10 Then '-999999999
			If Expression < -999999999 Then	'-999999999
				LenChk2 = -999999999
				OverFlowFlg = True
			End If
		End If
	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】StrConv関数　32ビット対応
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'strArg ,I, 対象データ
	'flag   ,I, vbFromUnicode
	'戻り値 ,O,（Win32：StrConv(strArg, flag)　、Win32以外：strArg）
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Public Function hitStrConv(ByRef strArg As Object, ByRef flag As Object) As Object
		On Error Resume Next
		Err.Clear()
#If WIN32 Then
		hitStrConv = StrConv6(strArg, flag)
#Else
		hitStrConv = strArg
#End If
	End Function

	'--------------------------------------
	'概要
	'【売上入金日計】売上グリッドロストフォーカス処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub vsfUriage_LostFocus() Handles vsfUriage.LostFocus
		On Error Resume Next
		Err.Clear()
		vsfUriage.Col = -1
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】入金グリッドロストフォーカス処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub vsfNyukin_LostFocus() Handles vsfNyukin.LostFocus
		On Error Resume Next
		Err.Clear()
		vsfNyukin.Col = -1
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】グリッドの初期化処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subGridInit()
		On Error Resume Next
		Err.Clear()
		Dim i As Short 'ループカウンタ
		Dim j As Short 'ループカウンタ
		'売上
		With vsfUriage
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			.Left = 700
			.Width = 11010
			.Height = 4350

			.Cols = 9
			.Rows = 19
			.FixedCols = 0
			.FixedRows = 1

			.AllowBigSelection = False
			.AllowSelection = False
			.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone

			'セルの幅を設定
			.ColWidth(0) = 1300
			.ColWidth(1) = 1200
			.ColWidth(2) = 1200
			.ColWidth(3) = 1200
			.ColWidth(4) = 1200
			.ColWidth(5) = 1200
			.ColWidth(6) = 1200
			.ColWidth(7) = 1200
			.ColWidth(8) = 1200

			'項目名の表示位置設定
			For i = 0 To 8
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next

			.TextMatrix(0, 0) = "商品区分"
			.TextMatrix(0, 1) = "売上台数"
			.TextMatrix(0, 2) = "集計日売上高"
			.TextMatrix(0, 3) = "集計日原価"
			.TextMatrix(0, 4) = "集計日粗利額"
			.TextMatrix(0, 5) = "累計台数"
			.TextMatrix(0, 6) = "累計売上高"
			.TextMatrix(0, 7) = "累計原価"
			.TextMatrix(0, 8) = "累計粗利額"

			.TextMatrix(1, 0) = "二輪新車"
			.TextMatrix(2, 0) = "二輪中古"
			.TextMatrix(3, 0) = "自転車新車"
			.TextMatrix(4, 0) = "自転車中古"
			.TextMatrix(5, 0) = "汎用新車"
			.TextMatrix(6, 0) = "汎用中古"
			.TextMatrix(7, 0) = "四輪新車"
			.TextMatrix(8, 0) = "四輪中古"
			.TextMatrix(9, 0) = "その他新車"
			.TextMatrix(10, 0) = "その他中古"
			.TextMatrix(11, 0) = "諸費用（課税）"
			.TextMatrix(12, 0) = "付属品"
			.TextMatrix(13, 0) = "部品"
			.TextMatrix(14, 0) = "用品"
			.TextMatrix(15, 0) = "油脂"
			.TextMatrix(16, 0) = "工賃"
			.TextMatrix(17, 0) = "調整額(値引)"
			.TextMatrix(18, 0) = "合計"

			'グリッドにＡＬＬ０設定
			For i = 1 To 8
                .Col = i
                ' 2014/01/30 Ver5.00 表示改善 Start
                CType(vsfUriage, C1.Win.C1FlexGrid.C1FlexGrid).Cols(i).Format = Nothing
                CType(vsfUriage, C1.Win.C1FlexGrid.C1FlexGrid).Cols(i).DataType = Nothing
                ' 2014/01/30 Ver5.00 表示改善 End
                For j = 1 To 18
                    .Row = j
                    .Text = 0
                Next
			Next

			'*** ハイフン（－）の設定 ***
			'売上台数
			.TextMatrix(11, 1) = "－"
			.TextMatrix(12, 1) = "－"
			.TextMatrix(13, 1) = "－"
			.TextMatrix(14, 1) = "－"
			.TextMatrix(15, 1) = "－"
			.TextMatrix(16, 1) = "－"
			.TextMatrix(17, 1) = "－"
			'原価
			.TextMatrix(11, 3) = "－"
			.TextMatrix(16, 3) = "－"
			.TextMatrix(17, 3) = "－"
			'2001/12/19 DEL

			'売上台数
			.TextMatrix(11, 5) = "－"
			.TextMatrix(12, 5) = "－"
			.TextMatrix(13, 5) = "－"
			.TextMatrix(14, 5) = "－"
			.TextMatrix(15, 5) = "－"
			.TextMatrix(16, 5) = "－"
			.TextMatrix(17, 5) = "－"
			'原価
			.TextMatrix(11, 7) = "－"
			.TextMatrix(16, 7) = "－"
			.TextMatrix(17, 7) = "－"
			'2001/12/19 DEL
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 1, 1, 18, 8) = VSFlex7.AlignmentSettings.flexAlignRightCenter

			'*** ハイフン（－）のセンタリング表示設定 ***
			'（当日分）
			.Select(11, 1, 17, 1)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter

			.Select(11, 3, 11, 3)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter

			.Select(16, 3, 17, 3)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			'2001/12/19 DEL

			'（指定日分）
			.Select(11, 5, 17, 5)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter

			.Select(11, 7, 11, 7)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter

			.Select(16, 7, 17, 7)
			.FillStyle = VSFlex7.FillStyleSettings.flexFillRepeat
			.CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			'2001/12/19 DEL

			.FillStyle = VSFlex7.FillStyleSettings.flexFillSingle

			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With

		'***　入金　***
		With vsfNyukin
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			.Left = 700
			.Width = 3780
			.Height = 1440

			.Cols = 3
			.FixedCols = 0
			.FixedRows = 1

			.AllowBigSelection = False
			.AllowSelection = False
			.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone

			.ColWidth(0) = 1300
			.ColWidth(1) = 1200
			.ColWidth(2) = 1200

			For i = 0 To 2
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next

			.TextMatrix(0, 0) = "入金区分"
			.TextMatrix(0, 1) = "当日入金額"
			.TextMatrix(0, 2) = "累計入金額"

			.TextMatrix(1, 0) = "現金"
			.TextMatrix(2, 0) = "クレジット"
			.TextMatrix(3, 0) = "下取"
			.TextMatrix(4, 0) = "その他"
			.TextMatrix(5, 0) = "合計"

			'グリッドにＡＬＬ０設定
			For i = 1 To 2
				.Col = i
				For j = 1 To 5
					.Row = j
					.Text = 0
				Next
			Next

			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 1, 1, 5, 2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.Col = -1 'フォーカスの設定
			.Redraw = CShort(True)
		End With

		Call subValueColorSet()	'グリッドマイナス値赤色表示

	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】ボタンのステータス初期化関数
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'intType,I,（1：デフォルト、2：検索中、3：検索成功、4：検索失敗（通常エラー）、5：検索失敗（システムエラー））
	'戻り値
	'   無し
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subBtnInit(ByRef intType As Short)
		Dim i As Short 'ループカウンタ

		On Error Resume Next
		Err.Clear()

		Select Case intType
			Case 1 'デフォルト
				For i = 2 To 6 '各メニューボタン　 　活性
					btnAplMenu(i).Enabled = True
				Next
				cmdKensaku.Enabled = True '検索ボタン         　活性
				cmdInsatu.Enabled = False '印刷ボタン         　非活性
				cmdMenuBack.Enabled = True 'メニューに戻るボタン　活性

				imDate_S.Enabled = True	'コンボボックス       活性
				imDate_E.Enabled = True	'コンボボックス       活性
			Case 2 '検索中
				For i = 2 To 6 '各メニューボタン　 　活性
					btnAplMenu(i).Enabled = False
				Next
				cmdKensaku.Enabled = False '検索ボタン         　活性
				cmdInsatu.Enabled = False '印刷ボタン         　非活性
				cmdMenuBack.Enabled = False	'メニューに戻るボタン　活性

				imDate_S.Enabled = False 'コンボボックス       非活性
				imDate_E.Enabled = False 'コンボボックス       非活性

			Case 3 '検索成功
				For i = 2 To 6 '各メニューボタン　 　活性
					btnAplMenu(i).Enabled = True
				Next
				cmdKensaku.Enabled = True '検索ボタン         　活性
				cmdInsatu.Enabled = True '印刷ボタン         　非活性
				cmdMenuBack.Enabled = True 'メニューに戻るボタン　活性

				imDate_S.Enabled = True	'コンボボックス       活性
				imDate_E.Enabled = True	'コンボボックス       活性
			Case 4 '検索失敗（通常エラー）
				For i = 2 To 6 '各メニューボタン　 　活性
					btnAplMenu(i).Enabled = True
				Next
				cmdKensaku.Enabled = True '検索ボタン         　活性
				cmdInsatu.Enabled = False '印刷ボタン         　非活性
				cmdMenuBack.Enabled = True 'メニューに戻るボタン　活性

				imDate_S.Enabled = True	'コンボボックス       活性
				imDate_E.Enabled = True	'コンボボックス       活性
			Case 5 '検索失敗（システムエラー）
				For i = 2 To 6 '各メニューボタン　 　活性
					btnAplMenu(i).Enabled = False
				Next
				cmdKensaku.Enabled = False '検索ボタン         　活性
				cmdInsatu.Enabled = False '印刷ボタン         　非活性
				cmdMenuBack.Enabled = True 'メニューに戻るボタン　活性

				imDate_S.Enabled = False 'コンボボックス       活性
				imDate_E.Enabled = False 'コンボボックス       活性

				'2001/11/15 del matubara　「検索中です」ダイアログ非表示対応
				vsfUriage.Enabled = False 'グリッド
				vsfNyukin.Enabled = False

		End Select
		DoEvents6()
	End Sub

	'--------------------------------------
	'概要
	'【売上入金日計】グリッドの内容を構造体にセットする処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subKouzoutaiSet()
		Dim n As Short 'ループカウンタ

		On Error Resume Next
		Err.Clear()
		'header
		Head.store_cd_nm = rsSTOREINF.Fields("store_cd").Value & "－" & rsSTOREINF.Fields("store_nm").Value
		Head.frto_date = Format6(strDate_S, "yyyy/m/d") & "～" & Format6(strDate_E, "yyyy/m/d")

		'売上
		With vsfUriage
			For n = 1 To 18
				'商品区分
				' MODIFIED tada
				Uri(n - 1).typenm = .TextMatrix(n, 0)

				'売上台数
				If n >= 11 And n <= 17 Then	'ハイフンがセットされているセルの場合は０を送る
					' MODIFIED tada
					Uri(n - 1).slscnt = 0
				Else
					' MODIFIED tada
					Uri(n - 1).slscnt = .TextMatrix(n, 1)
				End If

				'集計日売上高
				' MODIFIED tada
				Uri(n - 1).r_sell = .TextMatrix(n, 2)

                '集計日原価
                ' 2014/01/30 Ver5.00 既存バグ修正 Start
                If n = 11 Or n = 16 Or n = 17 Then 'ハイフンがセットされているセルの場合は０を送る
                    ' MODIFIED tada
                    Uri(n - 1).r_selcst = 0
                Else
                    ' MODIFIED tada
                    Uri(n - 1).r_selcst = .TextMatrix(n, 3)
                End If
                ' 2014/01/30 Ver5.00 既存バグ修正 End

				'集計日粗利額
				'2001/12/19 DEL
				' MODIFIED tada
				Uri(n - 1).r_gamt = .TextMatrix(n, 4)

				'累計台数
				If n >= 11 And n <= 17 Then	'ハイフンがセットされているセルの場合は０を送る
					' MODIFIED tada
					Uri(n - 1).gr_slscnt = 0
				Else
					' MODIFIED tada
					Uri(n - 1).gr_slscnt = .TextMatrix(n, 5)
				End If

				'累計売上高
				' MODIFIED tada
				Uri(n - 1).gr_sell = .TextMatrix(n, 6)

                '累計原価
                ' 2014/01/30 Ver5.00 既存バグ修正 Start
                If n = 11 Or n = 16 Or n = 17 Then 'ハイフンがセットされているセルの場合は０を送る
                    ' MODIFIED tada
                    Uri(n - 1).gr_selcst = 0
                Else
                    ' MODIFIED tada
                    Uri(n - 1).gr_selcst = .TextMatrix(n, 7)
                End If
                ' 2014/01/30 Ver5.00 既存バグ修正 End

				'累計粗利額
				'2001/12/19 DEL
				' MODIFIED tada
				Uri(n - 1).gr_gamt = .TextMatrix(n, 8)
			Next
		End With

		'入金
		With vsfNyukin
			For n = 1 To 5
				'入金区分
				' MODIFIED tada
				Nyu(n - 1).typenm = .TextMatrix(n, 0)

				'当日入金額
				' MODIFIED tada
				Nyu(n - 1).r_sell = .TextMatrix(n, 1)

				'累計入金額
				' MODIFIED tada
				Nyu(n - 1).r_selcst = .TextMatrix(n, 2)
			Next
		End With
	End Sub

	'--------------------------------------
	'概要
	'   合計設定処理
	'担当者
	'   松原　優
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'   なし
	'履歴
	'       2001/10/31 　新規作成
	'--------------------------------------
	Private Sub subTotalSet()

		On Error Resume Next
		Err.Clear()

		Dim nRow As Integer
		Dim nCol As Integer
		Dim nSum As Integer

		With vsfUriage
			.Redraw = VSFlex7.RedrawSettings.flexRDNone

			For nCol = .FixedCols + 1 To .Cols - 1
				nSum = 0
				For nRow = .FixedRows To .Rows - 1 - 1
					If IsNumeric6(.TextMatrix(nRow, nCol)) = True Then
						nSum += .TextMatrix(nRow, nCol)
					End If
				Next

				.TextMatrix(.Rows - 1, nCol) = nSum
			Next

			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With

	End Sub

End Class
