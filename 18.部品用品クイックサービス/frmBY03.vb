' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmBY03

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       2001/10/15  新規作成
	'       2009/01/27  Ver5.0 7.パターン登録ボタン修正 持田
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim Push As Short
		
		On Error Resume Next
		Err.Clear()
		
		'------------
		'ボタン初期化
		'------------
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) 'Picture設定
		Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
		'******< 2009/02/05 持田-START (VER5.0 7.パターン登録ボタン修正) >******
		Call ZZ00_Com.com_initSSCommand(cmdRegist, 4, "商談パターンを登録します。")
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "商談パターン登録を終了します。")
		'******< 2009/01/27 持田-E N D (VER5.0 7.パターン登録ボタン修正) >******
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'フォームをアンロードする
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'        2001/10/15　新規作成
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False 'ボタンの２重起動抑止
		
		Unload6(Me) '画面のアンロード
	End Sub

	'--------------------------------------
	'概要
	'売上パターン登録ボタン処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       2001/10/15　新規作成
	'       2004/12/24  修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click

		Dim MAXNO As Integer 'パターンテーブルの最大値
		Dim BsnLastUpdate As Date '更新日時
		Dim ptnNM As String = "" 'パターン名
		Dim Ret As Short 'もどりち
		Dim PushBtn As Short '
		
		On Error Resume Next
		Err.Clear()
		
		ptnNM = imtPtnNM.Text 'テキストボックスの値取得
		BsnLastUpdate = Format6(Now, "YYYY/MM/DD hh:nn:ss") '更新日時の取得
		
		Me.Enabled = False 'ボタンの２重起動抑止
		
		'入力チェック関数呼出
		Ret = chkExist(ptnNM)
		If Ret = FAILURE Then '入力エラー時
			Me.Enabled = True '画面抑止の解除
            imtPtnNM.Focus() 'テキストボックスにフォーカスをセット
			Exit Sub '処理終了
		End If
		
		SysDB.BeginTrans() 'トランザクションの開始
		
		'修理商談パターンTBLへのインサート処理
		Ret = rgsRprPtn(MAXNO, BsnLastUpdate)
		If Ret <> SUCCESS Then '失敗時
			SysDB.RollbackTrans() 'ロールバック
			Me.Enabled = True '画面抑止解除
			Exit Sub '処理終了
		End If
		
		'修理商談パターン明細TBLへのインサート処理
		Ret = rgsRprPtnD(MAXNO, BsnLastUpdate)
		If Ret <> SUCCESS Then '失敗時
			SysDB.RollbackTrans() 'ロールバック
			Me.Enabled = True '画面抑止解除
			Exit Sub '処理終了
		End If
		
		SysDB.CommitTrans() 'コミットを行う

		'********<< 2004/12/24 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		
		Call frmBY01.setBY01Title() 'frmBY01のタイトル設定
		
		'********<< 2004/12/24 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********
		
		'******** << 編集開始：故障対応－４３６ 2001/11/13 NAGAI >> ****************************************
		
		Unload6(Me) '画面の開放
		
		'******** << 編集終了：故障対応－４３６ 2001/11/13 NAGAI >> ****************************************
		
	End Sub

	'--------------------------------------
	'概要
	'入力・存在チェック処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値    , O , 処理結果(SUCCESS：正常、FAILURE：異常)
	'履歴
	'        2001/10/15　新規作成
	'--------------------------------------
	Private Function chkExist(ByRef ptnNM As Object) As Short
		Dim Push As Short '押下ボタン
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short 'エラー処理返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkExist = FAILURE '初期値
		
		'--------------
		'未入力チェック
		'--------------
		If Trim(imtPtnNM.Text) = "" Then
			Ret = ZZ00_Com.com_showMessage("BY04E01", Me.hWnd, Push) 'メッセージ表示
			Exit Function '処理終了
		End If
		
		'「*」チェック
		'アスタリスクチェック
		If InStr(imtPtnNM.Text, "*") <> 0 Then '***** 半角アスタリスク有り
			Call ZZ00_Com.com_showMessage("SH01E90", frmBY04.hWnd, Push) '----- メッセージ出力（エラー）
			Exit Function '----- 処理終了
		End If
		
		'------------
		'存在チェック
		'------------
		SqlCommand = " SELECT rprptn_nm FROM TTB_RPRPTNSTD WHERE "
		SqlCommand &= "rprptn_typecd = '1'"
		SqlCommand = SqlCommand & " AND rprptn_nm=" & ZZ00_Com.com_convSQL(imtPtnNM.Text, False)
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs) 'レコードセットのオープン
		Select Case Ret
			Case SUCCESS
				Ret = ZZ00_Com.com_showMessage("BY04E02", Me.hWnd, Push)
				Exit Function
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, Push, "chkExist", "BY03") 'メッセージ表示
				Exit Function
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Push, "chkExist", "BY03", "パターン取得エラー") 'メッセージ表示
				Exit Function '処理終了
		End Select
		
		Return SUCCESS '処理正常終了
		
	End Function

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'        2001/10/15　新規作成
	'--------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		Dim nRet As Short '処理の戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '画面抑止
		
		nRet = ZZ00_Com.com_prtScreenImage '共通ハードコピー関数を呼び出す
		
		Me.Enabled = True '画面抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'修理商談パターンTBLへのインサート処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO         , O , パターンテーブルの最大値
	'BsnLastUpdate , I , 最新更新日付
	'返り値        , O , 処理結果(SUCCESS：正常、FAILURE：異常)
	'履歴
	'        2001/10/15　新規作成
	'        2005/01/12  修正 SAGARA Ver4.0対応(調整項目a1)
	'        2005/02/01  修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function rgsRprPtn(ByRef MAXNO As Integer, ByRef BsnLastUpdate As Date) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short 'エラー処理返り値
		'********<< 2005/02/01 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		Dim curCalc As Decimal '税抜き金額
		'********<< 2005/02/01 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		On Error Resume Next
		Err.Clear()
		
		rgsRprPtn = FAILURE
		
		'--------------
		'パタン番号取得
		'--------------
		SqlCommand = "SELECT Max(rprptn_no) as rprptn_no FROM  TTB_RPRPTNSTD "
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "rgsRprPtn", "BY02") 'メッセージ表示
				Exit Function '処理終了
				
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "rgsRprPtn", "BY03", "パターン番号取得エラー") 'メッセージダイアログ呼出
				Exit Function '処理終了
		End Select
		
		With rs 'レコードセットがないか、あるいはパターン番号がNullのとき
			If .RecordCount = 0 Or IsNull6(.Fields("rprptn_no").Value) Then
				MAXNO = 1 '新規のパターン番号は１
			Else
				MAXNO = .Fields("rprptn_no").Value + 1 '新規のパターン番号は最大値＋１
			End If
			.Close() 'レコードセットクローズ
		End With
		
		'---------------------
		'修理商談パタンTBL追加
		'---------------------
		With frmBY01

            '********<< 2005/02/01 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            SqlCommand = "INSERT INTO TTB_RPRPTNSTD (" 'SQL文作成
            SqlCommand &= "rprptn_no," '修理商談パターン番号
            SqlCommand &= "rprptn_nm," '修理商談パターン名称
            SqlCommand &= "rprptn_typecd," 'パターン登録区分
            SqlCommand &= "rprest_typecd," '修理区分コード
            SqlCommand &= "rprest_usedcd," '修理内容
            SqlCommand &= "gds_typecd," '商品区分コード
            SqlCommand &= "maker_cd," 'メーカーコード
            SqlCommand &= "gds_model," '商品機種
            SqlCommand &= "gds_type," '商品タイプ
            SqlCommand &= "gds_clr," '商品カラー
            SqlCommand &= "gds_year," '年式
            SqlCommand &= "rprest_hm_model," '社内機種
            SqlCommand &= "rprest_hm_type," '社内タイプ
            SqlCommand &= "rprest_hm_hes," 'HES名
            SqlCommand &= "gds_ted," '排気量
            SqlCommand &= "bill_amt," '請求額
            SqlCommand &= "tax_amt," '課税対象合計
            SqlCommand &= "notx_amt," '非課税対象合計
            SqlCommand &= "gds_tax," '消費税
            SqlCommand &= "rpr_partsamt," '部品代
            SqlCommand &= "rpr_itemamt," '用品代
            SqlCommand &= "rpr_oilamt," '油脂代
            SqlCommand &= "rpr_lchargeamt," '工賃計
            SqlCommand &= "parts_tax," '部用品合計(課税)
            SqlCommand &= "gds_expstx_tax," '登録諸費用(課税)
            SqlCommand &= "gds_dsct_tax," '調整額(課税)
            SqlCommand &= "parts_notx," '部用品合計(非課税)
            SqlCommand &= "gds_expstx_notx," '登録諸費用(非課税)
            SqlCommand &= "rprbsnest_memo," 'メモ
            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            SqlCommand &= "last_update," '最終更新日付
            SqlCommand &= "tax_tax_amt," '消費税額(課税対象合計)
            SqlCommand &= "tax_rpr_partsamt," '消費税額(部品代)
            SqlCommand &= "tax_rpr_itemamt," '消費税額(用品代)
            SqlCommand &= "tax_rpr_oilamt," '消費税額(油脂代)
            SqlCommand &= "tax_rpr_lchargeamt," '消費税額(工賃計)
            SqlCommand &= "tax_parts_tax," '消費税額(部用品合計)
            SqlCommand &= "tax_gds_expstx_tax," '消費税額(登録諸費用)
            SqlCommand &= "tax_gds_dsct_tax)" '消費税額(調整額)
            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            SqlCommand &= " VALUES("
            SqlCommand = SqlCommand & MAXNO & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(Trim(Me.imtPtnNM.Text)) & ","
            SqlCommand &= "'1',"
            If .drpSyriKbn.SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.drpSyriKbn.SelectedIndex) & ","
            End If
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.cmbSyriNaiyo.Text) & ","
            If .drpSyohin.SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.drpSyohin.SelectedIndex) & ","
            End If
            If .drpMaker.SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.drpMaker.SelectedIndex) & ","
            End If
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.cmbKisyu.Text) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.cmbType.Text) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.cmbColor.Text) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.cmbNensiki.Text) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(gWK_hmModel) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(gWK_hmType) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(gWK_hmHES) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumHaiki.Text) & ","
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumMoneyTotal.Text) & ","
            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxKazeiSum.Value) & "," '課税対象合計(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumMoney11.Value) & "," '非課税対象合計
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumMoney12.Value) & "," '消費税(内消費税)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney01.Value) & "," '部品代(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney02.Value) & "," '用品代(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney03.Value) & "," '油脂代(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney04.Value) & "," '工賃代(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney05.Value) & "," '部用品合計(課税)(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxMoney06.Value) & "," '登録諸費用(課税)(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumNotTaxChousei.Value) & "," '調整額(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumMoney08.Value) & "," '部用品合計(非課税)(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imnumMoney09.Value) & "," '登録諸費用(非課税)(税抜)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(.imtxtMemo.Text) & "," 'メモ
            SqlCommand = SqlCommand & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#," '最終更新日付
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxTaxAmt) & "," '消費税額(課税対象合計)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxParts) & "," '消費税額(部品代)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxItem) & "," '消費税額(用品代)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxOil) & "," '消費税額(油脂代)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxLcharge) & "," '消費税額(工賃計)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxPartsItem) & "," '消費税額(部用品合計)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxGdsExpstx) & "," '消費税額(登録諸費用)
            SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(m_curTaxRprDsct) & ")" '消費税額(調整額)
            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        End With
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "rgsRprPtn", "BY02")
				Exit Function
				
			Case cERROTHER, cNODATA
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "rgsRprPtn", "BY03")
				Exit Function
		End Select
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談パターン明細TBLへのインサート処理
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO     , I , ﾊﾟﾀｰﾝテーブルの最大値
	'返り値    , O , 処理結果(SUCCESS：正常、FAILURE：異常)
	'担当者
	'三戸　佑介
	'履歴
	'        2001/10/15　新規作成
	'        2005/01/12  修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function rgsRprPtnD(ByRef MAXNO As Integer, ByRef BsnLastUpdate As Date) As Short
		
		Dim myConTmp As ADODB.Connection '作業用データベース用コネクション
        Dim myRstTmp As ADODB.Recordset '作業用データベース用レコードセット
		Dim Ret As Short '処理結果返り値
		Dim i As Short 'ループ変数
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Cnt As Short '表示順番用カウンタ
		Dim sNaiyou As String = "" '整備内容
		Dim sBuhinno As String = "" '部品番号
		Dim sBunrui As String = "" '分類
		Dim sSagyou As String = "" '作業
		Dim sTanka As String = "" '単価
		Dim sCount As String = "" '数量
		Dim sKousu As String = "" '工数
		Dim sKoutin As String = "" '工賃
		Dim sKazei As String = "" '課税非課税区分
		'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		Dim sNtaxTanka As String = "" '単価(税抜)
		Dim sNtaxKoutin As String = "" '工賃(税抜)
		Dim sSyohiTanka As String = "" '消費税額(単価)
		Dim sSyohiKoutin As String = "" '消費税額(工賃)
		'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		On Error Resume Next
		Err.Clear()
		
		rgsRprPtnD = FAILURE '初期値
		
		With frmBY01.grdMeisai
			
			For i = .FixedRows To .Rows - 1
				
                sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
                sBuhinno = .TextMatrix(i, cBUHIN_NO)
                sBunrui = .TextMatrix(i, cBUNRUI)
                sSagyou = .TextMatrix(i, cSAGYOU)
                sTanka = .TextMatrix(i, cTANKA)
                sCount = .TextMatrix(i, cCOUNT)
                sKousu = .TextMatrix(i, cKOUSU)
                sKoutin = .TextMatrix(i, cKOUTIN)
                'sKazei = CStr(.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI))
                sKazei = CStr(CDec(.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI)))
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sNtaxTanka = .TextMatrix(i, cNTAX_TANKA) '単価(税抜)
                sNtaxKoutin = .TextMatrix(i, cNTAX_KOUTIN) '工賃(税抜)
                sSyohiTanka = .TextMatrix(i, cSYOHI_TANKA) '消費税額(単価)
                sSyohiKoutin = .TextMatrix(i, cSYOHI_KOUTIN) '消費税額(工賃)
				'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
				
				If sNaiyou <> vbNullString Or sBuhinno <> vbNullString Or sBunrui <> vbNullString Or sSagyou <> vbNullString Or sTanka <> vbNullString Or sCount <> vbNullString Or sKousu <> vbNullString Or sKoutin <> vbNullString Or sKazei = "-1" Then
					'--------
					'SQL生成
					'--------
					SqlCommand = "INSERT INTO DTB_RPRPTNDTL("
					SqlCommand &= "rprptn_no,"
					SqlCommand &= "group_cd,"
					SqlCommand &= "wrktype_cd,"
					SqlCommand &= "parts_wrknm,"
					SqlCommand &= "parts_no,"
					SqlCommand &= "prc,"
					SqlCommand &= "cnt,"
					SqlCommand &= "rpr_amt,"
					SqlCommand &= "[hour],"
					SqlCommand &= "rpr_lcharge,"
					SqlCommand &= "tax_typecd,"
					SqlCommand &= "dsp_num,"
					'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
					SqlCommand &= "last_update," '最終更新日付
					SqlCommand &= "tax_prc," '消費税額(単価)
					SqlCommand &= "tax_rpr_lcharge)" '消費税額(工賃)
					'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
					SqlCommand &= " VALUES("
					SqlCommand = SqlCommand & MAXNO & ","
					SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(sBunrui) & ","
					SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(sSagyou) & ","
					SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(sNaiyou) & ","
					SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(sBuhinno) & ","
					'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
					'単価(税抜)
					If sNtaxTanka = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sNtaxTanka)) & ","
					End If
					'数量
					If sCount = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sCount)) & ","
					End If
					'小計(税抜)
					If sNtaxTanka = vbNullString Or sCount = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & CDec(sNtaxTanka) * CDec(sCount) & ","
					End If
					'工数
					If sKousu = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sKousu)) & ","
					End If
					'工賃(税抜)
					If sNtaxKoutin = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sNtaxKoutin)) & ","
					End If
					'非課税
					SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CShort(sKazei)) & ","
					'表示順番
					SqlCommand = SqlCommand & CInt(i) & ","
					'最終更新日付
					SqlCommand = SqlCommand & "#" & Format6(BsnLastUpdate, "YYYY/MM/DD HH:NN:SS") & "#,"
					'消費税額(単価)
					If sSyohiTanka = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sSyohiTanka)) & ","
					End If
					'消費税額(工賃)
					If sSyohiKoutin = vbNullString Then
						SqlCommand &= "NULL)"
					Else
						SqlCommand = SqlCommand & ZZ00_Com.com_convSQL(CDec(sSyohiKoutin)) & ")"
					End If
					'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
					'--------
					'SQL実行
					'--------
					Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
					Select Case Ret
						Case cLOCK
							Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY03") 'メッセージ呼出
							Exit Function '処理終了
						Case cNODATA, cERROTHER
							Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "rgsRprPtnD", "BY03", "システムDB取得エラー") 'メッセージ呼出
							Exit Function '処理終了
					End Select
				End If
			Next
		End With
		
		Return SUCCESS '処理正常終了
		
	End Function

	'--------------------------------------
	'概要
	'フォームをクローズする時の共通処理
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO     , I , ﾊﾟﾀｰﾝテーブルの最大値
	'返り値    , O , 処理結果(SUCCESS：正常、FAILURE：異常)
	'担当者
	'三戸　佑介
	'履歴
	'        2001/10/15　新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

End Class
