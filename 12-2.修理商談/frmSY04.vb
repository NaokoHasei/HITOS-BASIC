' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSY04

	Private Const MeID As String = "SY04"
	'----- 画面ＩＤ
	
	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	
	Private Recordset As ADODB.RecordSet '----- レコードセット（共用）
	
	Private RegistedFlg As frmSY04.enmRegistedFlg '----- 登録済フラグ
	Friend Enum enmRegistedFlg
		'***** 登録済フラグ内容（列挙型）
		enmRegistedFlg_Before = 0 '----- 登録前
		enmRegistedFlg_After = 1 '----- 登録済
		enmRegistedFlg_Error = 2 '----- 登録エラー
	End Enum

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'登録ボタン処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'           2004/12/24  修正 FUJISAKU VER4.00対応(項番2：パターン名表示)
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'入力チェック実行
		If chkExist() = FAILURE Then '***** 入力チェックＮＧの場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
            imtPtnNM.Focus() '----- フォーカス設定（パターン名）
			Exit Sub '----- 処理終了
		End If
		
		'修理商談パターン登録処理
		If rgsRprPtnIns() = FAILURE Then '***** 登録処理異常時
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		'********<< 2004/12/24 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		
		Call frmSY01.setSY01Title() 'frmSY01のタイトル設定
		
		'********<< 2004/12/24 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

		RegistedFlg = enmRegistedFlg.enmRegistedFlg_After '----- 登録済フラグ（登録済）
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'修理商談パターン、パターン明細TBLへのインサート処理呼出
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Function rgsRprPtnIns() As Short
		
		Dim MAXNO As String = "" '----- パターンテーブルの最大値
		Dim PtnLastUpdate As Date '----- 最終更新日時
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprPtnIns = FAILURE '----- 戻り値
		
		PtnLastUpdate = Format6(Now, "YYYY/MM/DD hh:mm:ss") '----- 最終更新日時
		
		'********************************
		'*     トランザクション開始     *
		'********************************
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		'修理商談パターンＴＢＬへのインサート処理
		If rgsRprPtn(MAXNO, PtnLastUpdate) = FAILURE Then '***** エラー時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		'修理商談パターン明細ＴＢＬへのインサート処理
		If rgsRprPtnD(MAXNO, PtnLastUpdate) = FAILURE Then '***** エラー時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		G_SysDb.CommitTrans() '----- コミット
		'********************************
		'*     トランザクション終了     *
		'********************************
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Recordset = New ADODB.RecordSet() '----- レコードセットの生成（共用）
		
		'画像設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定
		
		'ボタン設定
		Call ZZ00_com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
		Call ZZ00_com.com_initSSCommand(cmdRegist, 4, "商談パターンを登録します。") '----- パターン登録ボタン
		Call ZZ00_com.com_initSSCommand(cmdClose, 7, "商談パターン登録を終了します。") '----- 閉じるボタン
		
		Unload6(WaitForm) '----- 実行待ち画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'入力・存在チェック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'戻り値　　 , O ,       処理結果(SUCCESS：正常、FAILURE：異常)
	'履歴
	'           2001/08/21  新規作成
	'--------------------------------------
	Private Function chkExist() As Short
		
		Dim PushBtn As Short '----- 押下ボタン
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkExist = FAILURE '----- 戻り値
		
		If Trim(imtPtnNM.Text) = "" Then '***** パターン名が入力無しの場合
			Call ZZ00_com.com_showMessage("SY04E01", Me.hWnd, PushBtn) '----- エラーメッセージ出力
			Exit Function '----- 処理終了
		End If
		
		'アスタリスクチェック
		If InStr(imtPtnNM.Text, "*") <> 0 Then '***** 半角アスタリスク有り
			Call ZZ00_com.com_showMessage("SH01E90", Me.hWnd, PushBtn) '----- メッセージ出力（エラー）
			Exit Function '----- 処理終了
		End If
		
		'********<< 2005/01/13 FUJISAKU EDIT-START （故障対応　VER4.00 HSY4-0006） >>********
		SqlCommand = " SELECT rprptn_nm " & " FROM   TTB_RPRPTNSTD " & " WHERE (rprptn_nm=" & ZZ00_com.com_convSQL(imtPtnNM.Text) & ")" & " and rprptn_typecd = '0'"
		'********<< 2005/01/13 FUJISAKU EDIT-E N D （故障対応　VER4.00 HSY4-0006） >>********

		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録")
			Recordset.Close() '----- レコードセットクローズ
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "chkExist", "修理商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		If Recordset.RecordCount <> 0 Then '***** パターン名が既に登録済の場合
			Call ZZ00_com.com_showMessage("SY04E02", Me.hWnd, PushBtn) '----- エラーメッセージ出力
			Exit Function '----- 処理終了
		End If
		
		Recordset.Close() '----- レコードセットクローズ
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/20  新規作成
	'--------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'鈴木　麻季代
	'ﾊﾟﾗﾒｰﾀ
	'Cancel     , O ,       画面処理（FALSE：消去する、TRUE：消去しない）
	'履歴
	'           2001/08/20  新規作成
	'           2001/10/03  故障対応【フォームがモードレスで表示されている】
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		If (RegistedFlg = enmRegistedFlg.enmRegistedFlg_Before) And (imtPtnNM.Text <> "") Then
			'画面遷移確認ダイアログを出力
			Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "修理商談")
			'押下ボタンの種別を判定
			If PushBtn <> MsgBoxResult.Ok Then '***** 「ＯＫ」以外の場合
				Cancel = CShort(True) '----- フォームアンロードキャンセル
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 処理終了
			End If
		End If
		
		Recordset = Nothing '----- レコードセットの開放（共用）
		
		'EXCLUDED: Me = Nothing '----- 画面の開放
		
		Err.Clear() '----- エラー値クリア
		
	End Sub

	'--------------------------------------
	'概要
	'修理商談パターンＴＢＬへのインサート処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO          , O ,   パターンテーブルの最大値
	'PtnLastUpdate  , I ,   最新更新日付
	'戻り値　　     , O ,   処理結果(SUCCESS：正常、FAILURE：異常)
	'履歴
	'           2001/8/24   新規作成
	'           2004/12/21  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function rgsRprPtn(ByRef MAXNO As String, ByRef PtnLastUpdate As Date) As Short
		
		Dim SqlCommand As String = "" '----- ＳＱＬコマンド
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- エラー処理返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprPtn = FAILURE '----- 戻り値
		
		'******************************
		'*     パターン番号の取得     *
		'******************************
		SqlCommand = "SELECT Max(rprptn_no) as rprptn_no FROM   TTB_RPRPTNSTD"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録")
			Recordset.Close() '----- レコードセットクローズ
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsRprPtn", "修理商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		'INSERT時のﾊﾟﾀｰﾝ番号を作成
		With Recordset
			If (.RecordCount = 0) Or (IsNull6(.Fields("rprptn_no").Value) = True) Then
				MAXNO = 1 '***** "1"からスタート
			Else
				MAXNO = .Fields("rprptn_no").Value + 1 '***** 最大値 + 1
			End If
			
			.Close() '----- レコードセットクローズ
		End With

        '********<< 2005/05/01 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        '********<< 2023/09/14 KAWACHI-START （VER5.90 インボイス対応） >>********
        '不要のため削除
		'調整額の入力値より、金額タブの税込調整額、税抜き調整額、消費税を算出する
        'Call frmSY01.Sub_Calc_SY01Dsct()
        '********<< 2023/09/14 KAWACHI-START （VER5.90 インボイス対応） >>********
		'********<< 2005/02/01 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

		'********************************************
		'*     修理商談パターンＴＢＬインサート     *
		'********************************************
		With frmSY01
			SqlCommand = "INSERT INTO TTB_RPRPTNSTD (" 'SQL文作成
			SqlCommand &= "rprptn_no," '01 修理商談パターン番号
			SqlCommand &= "rprptn_nm," '02 修理商談パターン名称
			SqlCommand &= "rprptn_typecd," '03 パターン登録区分
			SqlCommand &= "rprest_typecd," '04 修理区分コード
			SqlCommand &= "rprest_usedcd," '05 修理内容
			SqlCommand &= "gds_typecd," '06 商品区分コード
			SqlCommand &= "maker_cd," '07 メーカーコード
			SqlCommand &= "gds_model," '08 商品機種
			SqlCommand &= "gds_type," '09 商品タイプ
			SqlCommand &= "gds_clr," '10 商品カラー
			SqlCommand &= "gds_year," '11 年式
			SqlCommand &= "rprest_hm_model," '12 社内機種
			SqlCommand &= "rprest_hm_type," '13 社内タイプ
			SqlCommand &= "rprest_hm_hes," '14 HES名
			SqlCommand &= "gds_ted," '15 排気量
			SqlCommand &= "bill_amt," '16 請求額
			SqlCommand &= "tax_amt," '17 課税対象合計
			SqlCommand &= "notx_amt," '18 非課税対象合計
			SqlCommand &= "gds_tax," '19 消費税
			SqlCommand &= "rpr_partsamt," '20 部品代
			SqlCommand &= "rpr_itemamt," '21 用品代
			SqlCommand &= "rpr_oilamt," '22 油脂代
			SqlCommand &= "rpr_lchargeamt," '23 工賃計
			SqlCommand &= "parts_tax," '24 部用品合計(課税)
			SqlCommand &= "gds_expstx_tax," '25 登録諸費用(課税)
			SqlCommand &= "gds_dsct_tax," '26 調整額(課税)
			SqlCommand &= "parts_notx," '27 部用品合計(非課税)
			SqlCommand &= "gds_expstx_notx," '28 登録諸費用(非課税)
			SqlCommand &= "rprbsnest_memo," '29 メモ
			SqlCommand &= "last_update," '30 最終更新日付
			SqlCommand &= "rpr_moptype_cash," '31 支払方法（現金）
			SqlCommand &= "rpr_mopamt_cash," '32 現金金額
			SqlCommand &= "rpr_moptype_crdt," '33 支払方法（クレジット）
			SqlCommand &= "rpr_mopamt_crdt," '34 クレジット金額
			SqlCommand &= "rpr_moptype_oth," '35 支払方法（その他）
			SqlCommand &= "rpr_mopcont_oth," '36 その他内容
			SqlCommand &= "rpr_mopamt_oth," '37 その他金額
			SqlCommand &= "rpr_paycrdt_cocd," '38 クレジット会社コード
			SqlCommand &= "rpr_paycnt," '39 支払回数
			SqlCommand &= "rpr_payfee," '40 分割手数料
			SqlCommand &= "rpr_payfst_amt," '41 初回金額
			SqlCommand &= "rpr_payrst_amt," '42 2回目以降金額
			SqlCommand &= "rpr_paycnt_rst," '43 2回目以降回数
			SqlCommand &= "rpr_paybns," '44 ボーナス支払金額
			SqlCommand &= "rpr_paycnt_bns," '45 ボーナス支払回数
			SqlCommand &= "cddt_rate," '46 クレジット利率
			
			'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			'        SqlCommand = SqlCommand & "crdt_typecd)"                        '47 利率区分コード
			SqlCommand &= "crdt_typecd," '47 利率区分コード
			SqlCommand &= "tax_tax_amt," '48 消費税額(課税対象合計)
			SqlCommand &= "tax_rpr_partsamt," '49 消費税額(部品代)
			SqlCommand &= "tax_rpr_itemamt," '50 消費税額(用品代)
			SqlCommand &= "tax_rpr_oilamt," '51 消費税額(油脂代)
			SqlCommand &= "tax_rpr_lchargeamt," '52 消費税額(工賃計)
			SqlCommand &= "tax_parts_tax," '53 消費税額(部用品合計(課税))
			SqlCommand &= "tax_gds_expstx_tax," '54 消費税額(登録諸費用(課税))
			SqlCommand &= "tax_gds_dsct_tax)" '55 消費税額(調整額(課税))
			
			'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			
			SqlCommand &= " VALUES("
			SqlCommand = SqlCommand & CDec(MAXNO) & "," '01 パターン番号
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(Trim(imtPtnNM.Text)) & "," '02 パターン名
			SqlCommand &= "'0'," '03 パターン登録区分
            If .cboArrayD(8).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayD(8).Tag(.cboArrayD(8).SelectedIndex)) & "," '04 修理区分
            End If
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayC(9).Text) & "," '05 修理内容
            If .cboArrayD(1).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayD(1).Tag(.cboArrayD(1).SelectedIndex)) & "," '06 商品区分
            End If
            If .cboArrayD(2).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayD(2).Tag(.cboArrayD(2).SelectedIndex)) & "," '07 メーカー
            End If
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayC(3).Text) & "," '08 商品機種
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayC(4).Text) & "," '09 商品タイプ
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayC(5).Text) & "," '10 カラー
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.cboArrayC(6).Text) & "," '11 年式
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.txtSyanai(0).Text) & "," '12 社内機種
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.txtSyanai(1).Text) & "," '13 社内タイプ
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.txtSyanai(2).Text) & "," '14 HES名
            If .imnumArray1(0).Value Is Nothing Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray1(0).Value) & "," '15 排気量
            End If
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(0).Value) & "," '16 請求額
			
			'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(11).Value) & "," '17 課税合計(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(2).Value) & "," '18 非課税合計
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(3).Value) & "," '19 消費税
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(4).Value) & "," '20 部品代(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(5).Value) & "," '21 用品代(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(6).Value) & "," '22 油脂代(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(7).Value) & "," '23 工賃計(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(8).Value) & "," '24 部用品合計（課税）(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(9).Value) & "," '25 登録諸費用合計（課税）(税抜)
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(35).Value) & "," '26 調整額(税抜)
			
			'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(12).Value) & "," '27 部用品合計（非課税）
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(13).Value) & "," '28 登録諸費用合計（非課税）
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imtxtArray(5).Text) & "," '29 メモ
			SqlCommand = SqlCommand & "#" & Format6(PtnLastUpdate, "YYYY/MM/DD hh:mm:ss") & "#," '30 最終更新日時
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.chkArray(0).Value) & "," '31 支払方法（現金）
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(15).Value) & "," '32 現金金額
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.chkArray(1).Value) & "," '33 支払方法（クレジット）
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(16).Value) & "," '34 クレジット金額
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.chkArray(2).Value) & "," '35 支払方法（その他）
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imtxtArray(2).Text) & "," '36 その他内容
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(17).Value) & "," '37 その他金額
            If .cboArrayD(10).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & .cboArrayD(10).Tag(.cboArrayD(10).SelectedIndex) & "," '38 クレジット会社
            End If
            If .cboArrayD(11).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & .cboArrayD(11).Tag(.cboArrayD(11).SelectedIndex) & "," '39 支払回数
            End If
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(19).Value) & "," '40 分割手数料
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(20).Value) & "," '41 初回金額
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(21).Value) & "," '42 2回目以降金額
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(22).Value) & "," '43 2回目以降回数
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(23).Value) & "," '44 ボーナス支払金額
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(24).Value) & "," '45 ボーナス支払回数
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.imnumArray2(18).Value) & "," '46 クレジット利率
			
			'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            If .cboArrayD(3).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & .cboArrayD(3).Tag(.cboArrayD(3).SelectedIndex) & "," '47 利率区分
            End If
			
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxTaxAmt)) & "," '48 消費税額(課税対象合計)
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxParts)) & "," '49 消費税額(部品代)
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxItem)) & "," '50 消費税額(用品代)
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxOil)) & "," '51 消費税額(油脂代)
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxLcharge)) & "," '52 消費税額(工賃計)
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxPartsItem)) & "," '53 消費税額(部用品合計(課税))
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxGdsExpstx)) & "," '54 消費税額(登録諸費用(課税))
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CStr(frmSY01.m_curTaxRprDsct)) & ")" '55 消費税額(調整額(課税))
			
			'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			
		End With
		
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		Select Case Ret
			Case 2
				Ret = ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, "rgsRprPtn", "SY04")
				Exit Function
				
			Case 1, 3
				Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "rgsRprPtn", "SY04")
				Exit Function
		End Select
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'修理商談パターン明細ＴＢＬへのインサート処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO          , I ,   ﾊﾟﾀｰﾝテーブルの最大値
	'PtnLastUpdate  , I ,   最終更新日時
	'戻り値　　     , O ,   処理結果(SUCCESS：正常、FAILURE：異常)
	'履歴
	'           2001/8/24   新規作成
	'           2004/12/21  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function rgsRprPtnD(ByRef MAXNO As String, ByRef PtnLastUpdate As Date) As Short
		
		Dim Ret As Short '処理結果返り値
		Dim i As Short 'ループ変数
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Cnt As Short '表示順番用カウンタ
		Dim RstTmp As ADODB.RecordSet
		Dim sNaiyou As String = "" '整備内容
		Dim sBuhinno As String = "" '部品番号
		Dim sBunrui As String = "" '分類
		Dim sSagyou As String = "" '作業
		Dim sTanka As String = "" '単価
		Dim sCount As String = "" '数量
		Dim sKousu As String = "" '工数
		Dim sKoutin As String = "" '工賃
		Dim sKazei As String = "" '課税非課税区分
		
		'********<< 2004/12/21 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Dim sTaxTanka As String = "" '消費税額(単価)
		Dim sTaxKoutin As String = "" '消費税額(工賃)
		'********<< 2004/12/21 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		On Error Resume Next
		Err.Clear()
		
		rgsRprPtnD = FAILURE '初期値
		
		With frmSY01.grdRprBsnD
			
			For i = .FixedRows To .Rows - 1
				
                sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
                sBuhinno = .TextMatrix(i, cBUHIN_NO)
                sBunrui = .TextMatrix(i, cBUNRUI)
                sSagyou = .TextMatrix(i, cSAGYOU)

                '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                sTanka = .TextMatrix(i, cTANKA_ZEINUKI) '単価(税抜)
                sCount = .TextMatrix(i, cCOUNT) '数量
                sKousu = .TextMatrix(i, cKOUSU) '工数
                sKoutin = .TextMatrix(i, cKOUTIN_ZEINUKI) '工賃(税抜)
                sTaxTanka = .TextMatrix(i, cTAX_TANKA) '消費税額(単価)
                sTaxKoutin = .TextMatrix(i, cTAX_KOUTIN) '消費税額(工賃)
				'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

				'***************<<↓↓　故障修正開始　2001/12/01　三戸　↓↓>>***************
				If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, cKAZEI) = VSFlex7.CellCheckedSettings.flexChecked Then
					sKazei = "-1"
				Else
					sKazei = "0"
				End If
				'***************<<↑↑　故障修正終了　2001/12/01　三戸　↑↑>>***************
				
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
					
					'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					SqlCommand &= "last_update,"
					SqlCommand &= "tax_prc," '消費税額(単価)
					SqlCommand &= "tax_rpr_lcharge)" '消費税額(工賃)
					'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

					SqlCommand &= " VALUES("
					SqlCommand = SqlCommand & MAXNO & ","
					SqlCommand = SqlCommand & ZZ00_com.com_convSQL(sBunrui) & ","
					SqlCommand = SqlCommand & ZZ00_com.com_convSQL(sSagyou) & ","
					SqlCommand = SqlCommand & ZZ00_com.com_convSQL(sNaiyou) & ","
					SqlCommand = SqlCommand & ZZ00_com.com_convSQL(sBuhinno) & ","
					If sTanka = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sTanka)) & ","
					End If
					If sCount = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sCount)) & ","
					End If
					If sTanka = vbNullString And sCount = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						If sTanka = vbNullString Then
							sTanka = "1"
						End If
						If sCount = vbNullString Then
							sCount = "1"
						End If
						SqlCommand = SqlCommand & CDec(sTanka) * CDec(sCount) & ","
					End If
					If sKousu = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sKousu)) & ","
					End If
					If sKoutin = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sKoutin)) & ","
					End If
					SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CShort(sKazei)) & ","
					SqlCommand = SqlCommand & CInt(i) & ","
					
					'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					SqlCommand = SqlCommand & "#" & Format6(PtnLastUpdate, "YYYY/MM/DD hh:mm:ss") & "#,"
					
					'消費税額(単価)
					If sTaxTanka = vbNullString Then
						SqlCommand &= "NULL,"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sTaxTanka)) & ","
					End If
					'消費税額(工賃)
					If sTaxKoutin = vbNullString Then
						SqlCommand &= "NULL)"
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(CDec(sTaxKoutin)) & ")"
					End If
					
					'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					
					'--------
					'SQL実行
					'--------
					Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", RstTmp)
					Select Case Ret
						Case 2
							Ret = ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "SY04") 'メッセージ呼出
							Exit Function '処理終了
						Case 1, 3
							Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "rgsRprPtnD", "SY04", "システムDB取得エラー") 'メッセージ呼出
							Exit Function '処理終了
					End Select
				End If
			Next
		End With
		
		RstTmp = Nothing '----- レコードセット開放　　（作業用）
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'フォームロック設定処理
	'システムエラー発生時の画面抑止を行う
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/18  新規作成
	'--------------------------------------
	Private Sub setFormLock()
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With Me
			
			'***** 画面項目の抑止
			.imtPtnNM.Enabled = False '----- パターン名
			
			'***** ボタン類の抑止
			.cmdHrdCpy.Enabled = False '----- ハードコピーボタン
			.cmdRegist.Enabled = False '----- パターン登録ボタン
			
		End With
		
		RegistedFlg = enmRegistedFlg.enmRegistedFlg_Error '----- 登録フラグ（登録エラー）
		
	End Sub

End Class
