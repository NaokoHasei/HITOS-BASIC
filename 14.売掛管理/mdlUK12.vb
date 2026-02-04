' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

'画面入力値保持構造体（前受金明細）
Friend Structure InputValue_UK15

	Public vUketoriDate As Object '受取日
	Public vMaeukeAmt As Object '前受金額
End Structure

Friend Module mdlUK12

	'--------------------------------------
	'概要
	'　Null値 → 任意値への変換
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　vValue           , I ,   変換前の値
	'　vConv            , I ,   Nullの場合に変換値（指定なしの場合は vbNullString）
	'　戻り値           , O ,   変換後の値
	'履歴
	'　2001/10/27   新規
	'--------------------------------------
	Public Function pvNVL(ByRef vValue As Object, Optional ByRef vConv As Object = vbNullString) As Object
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
        ' $TODO: 値がNullの場合(現状は、String時のみ処理記述)
		If TypeOf vValue Is String AndAlso (vValue Is Nothing OrElse String.Empty.Equals(vValue) OrElse IsNull6(vValue)) OrElse IsNull6(vValue) Then
			'変換後の値を返す
			Return vConv
			'Null以外の場合
		Else
			'変換せずに返す
			Return vValue
		End If
		
	End Function

	'--------------------------------------
	'概要
	'　部分文字列置換
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　lStart           , I ,   検索開始位置             （1以上の整数）
	'　sString          , I ,   検索の対象となる文字列   （長さ0：可）
	'　sOld             , I ,   置換前文字列             （長さ0：不可）
	'　sNew             , I ,   置換後文字列             （長さ0：可）
	'　nOption          , O ,   オプション               （1 - １つだけ置換      0 - 全置換）
	'　戻り値           , O ,   置換数
	'履歴
	'　2001/10/29 新規
	'--------------------------------------
	Public Function plChangeMidString(ByRef lStart As Short, ByRef sString As String, ByRef sOld As String, ByRef sNew As String, ByRef nOption As Short) As Integer
		
		Dim lSearchPoint As Integer = lStart ' 文字列の検索位置用
		
		' 置換数の初期化
		plChangeMidString = 0
		' 文字列の検索位置を設定
		' 文字列の終端まで繰り返し
		Do Until (lSearchPoint > Len6(sString))
			' 置換文字の位置を取得
			lSearchPoint = InStr(lSearchPoint, sString, sOld)
			' 区切り文字が検出されなかったとき
			If lSearchPoint = 0 Then
				' ループ終了
				Exit Do
			End If
			' 文字列を置換
			sString = VB.Left(sString, lSearchPoint - 1) & sNew & VB.Right(sString, Len6(sString) - (lSearchPoint - 1 + Len6(sOld)))
			' 置換数を1加算
			plChangeMidString = plChangeMidString + 1
			' オプションに「１つだけ置換」が設定されているとき
			If nOption = 1 Then
				' ループ終了
				Exit Do
			End If
			' 文字列の検索位置を置換場所の直後へ移動
			lSearchPoint += Len6(sNew)
		Loop
		
	End Function

	'--------------------------------------
	'概要
	'　末日取得処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　dtDate           , I ,   チェックする日
	'　bIsLastDay       , O ,   True : 末日
	'　                         False: 末日以外
	'　戻り値           , O ,   末日
	'履歴
	'　2001/10/24    新規
	'--------------------------------------
	Public Function mdtLastDay(ByVal dtDate As Date, Optional ByRef bIsLastDay As Boolean = False) As Date
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'末日を取得
		mdtLastDay = DateAdd6("d", -1, Format6(DateAdd6("m", 1, dtDate), "YYYY/MM") & "/01")
		
		'末日の場合
		If DateDiff6("d", dtDate, mdtLastDay) = 0 Then
			bIsLastDay = True
			'末日以外の場合
		Else
			bIsLastDay = False
		End If
		
	End Function

	'--------------------------------------
	'概要
	'　請求開始日取得処理
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　dtDate           , I ,   請求終了日
	'履歴
	'　2001/10/31 新規
	'--------------------------------------
	Public Function mdtGetBillFrom(ByVal dtBillTo As Date) As Date
		
		Dim bIsLastDay As Boolean '末日かどうかの戻り
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'末日かどうかをチェック
		Call mdtLastDay(dtBillTo, bIsLastDay)
		
		'末日の場合
		If bIsLastDay = True Then
			Return CDate6(Format6(dtBillTo, "YYYY/MM/") & "01")
			'末日以外の場合
		Else
			Return DateAdd6("d", 1, DateAdd6("m", -1, dtBillTo))
		End If
		
	End Function

	'--------------------------------------
	'概要
	'　請求書明細テーブルデータ追加
	'　　・請求書明細テーブルへお客様単位でデータを追加する
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sBillNum         , I ,   請求書番号（請求明細画面の Load処理から呼ばれた場合は仮番号を設定）
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         1: レコード0件
	'　                         2: ロックエラー
	'　                         3: その他エラー
	'履歴
	'　2001/10/29 新規
	'　2002/02/12 修正　　請求明細に車両機種名を表示されるように修正
	'　2004/12/15 修正　　消費税個別総額表示対応による修正
	'--------------------------------------
	Public Function pnUriageNyukinMeisaiInsert(ByVal sBillNum As String, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short
		
		Dim nRet As Short '戻り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート
		Dim rsDetail As ADODB.RecordSet '明細テーブル追加用レコードセット
		Dim rsSource As ADODB.RecordSet '明細テーブルへ追加する元データ
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'請求書明細TBLへ挿入するレコードセット作成
		sSQL = "SELECT * FROM TTB_BILLDETAIL " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & " "
		sSort = vbNullString
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsDetail)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'オブジェクト開放
				rsDetail = Nothing
				pnUriageNyukinMeisaiInsert = 3
		End Select
		
        '追加元データ取得（製品商談）
        '/////修正 2023/09/19 河内 Ver5.90 インボイス対応_S /////
		'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
        'sSQL = "SELECT " & " cst_cd, gds_selldate, bsn_cd, gds_gds_model, (SELECT gds_grpnm FROM MTB_GDSTYPE WHERE gds_grpcd = TTB_BSNSTD.gds_typecd) as typecd, IIf(gds_usedcd = '0', '新車', '中古') AS usedcd, typecd & '　' & usedcd AS item, " & " gds_mainprc_tax + tax_gds_mainprc_tax + gds_expstx_rgt + tax_gds_expstx_rgt + gds_expstx_used + tax_gds_expstx_used + gds_expstx_dlv + tax_gds_expstx_dlv + gds_expstx_crmrgt + tax_gds_expstx_crmrgt + gds_expstx_1amt + tax_gds_expstx_1amt + gds_expstx_2amt + tax_gds_expstx_2amt + gds_auxsamt_tax + tax_gds_auxsamt_tax + gds_dsct + tax_gds_dsct AS sls_kazei, " & " gds_mainprc_notx + gds_auxsamt_notx + gds_expsnotx_wgtx + gds_expsnotx_cal + gds_expsnotx_opt + gds_expsnotx_1amt + gds_expsnotx_2amt AS sls_hikazei, " & " gds_tax " & "FROM TTB_BILLORDER INNER JOIN TTB_BSNSTD " & " ON TTB_BILLORDER.bus_code = TTB_BSNSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " cst_cd, gds_selldate, bsn_cd, gds_gds_model, (SELECT gds_grpnm FROM MTB_GDSTYPE WHERE gds_grpcd = TTB_BSNSTD.gds_typecd) as typecd, IIf(gds_usedcd = '0', '新車', '中古') AS usedcd, typecd & '　' & usedcd AS item, " & " gds_mainprc_tax + gds_auxsamt_tax + gds_expstx_rgt + gds_expstx_used + gds_expstx_crmrgt + gds_expstx_dlv + gds_expstx_1amt + gds_expstx_2amt + gds_dsct AS sls_kazei, " & " gds_mainprc_notx + gds_auxsamt_notx + gds_expsnotx_wgtx + gds_expsnotx_cal + gds_expsnotx_opt + gds_expsnotx_1amt + gds_expsnotx_2amt AS sls_hikazei, " & " gds_tax " & "FROM TTB_BILLORDER INNER JOIN TTB_BSNSTD " & " ON TTB_BILLORDER.bus_code = TTB_BSNSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
        '/////修正 2023/09/19 河内 Ver5.90 インボイス対応_E /////
		'ソート指定
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		'エラー処理
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'課税
			If rsSource.Fields("sls_kazei").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "01"
				rsDetail.Fields("item_name").Value = rsSource.Fields("item").Value
				rsDetail.Fields("occr").Value = "お買上"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("sls_kazei").Value
				rsDetail.Fields("dsp_no").Value = "01"
				rsDetail.Update()
			End If
			'非課税
			If rsSource.Fields("sls_hikazei").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "02"
				rsDetail.Fields("item_name").Value = rsSource.Fields("item").Value
				rsDetail.Fields("occr").Value = "お買上"
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_all").Value = rsSource.Fields("sls_hikazei").Value
				rsDetail.Fields("dsp_no").Value = "02"
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
        '追加元データ取得（修理商談）
		'/////修正  高橋 Ver4.00 対応_S /////
        'sSQL = "SELECT " & " cst_cd, rpr_selldate, bsn_cd, gds_model, rpr_usedcd, " & " tax_amt + tax_tax_amt AS ctax_amt, " & " notx_amt, tax " & "FROM TTB_BILLORDER INNER JOIN TTB_RPRSTD " & " ON TTB_BILLORDER.bus_code = TTB_RPRSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " cst_cd, rpr_selldate, bsn_cd, gds_model, rpr_usedcd, " & " tax_amt  AS ctax_amt, " & " notx_amt, tax " & "FROM TTB_BILLORDER INNER JOIN TTB_RPRSTD " & " ON TTB_BILLORDER.bus_code = TTB_RPRSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
		'ソート指定
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'課税
			If rsSource.Fields("ctax_amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "01"
				rsDetail.Fields("item_name").Value = rsSource.Fields("rpr_usedcd").Value
				rsDetail.Fields("occr").Value = "お買上"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("ctax_amt").Value
				rsDetail.Fields("dsp_no").Value = "01"
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			'非課税
			If rsSource.Fields("notx_amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "02"
				rsDetail.Fields("item_name").Value = rsSource.Fields("rpr_usedcd").Value
				rsDetail.Fields("occr").Value = "お買上"
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_all").Value = rsSource.Fields("notx_amt").Value
				rsDetail.Fields("dsp_no").Value = "02"
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
		'追加元データ取得（入金）
		sSQL = "SELECT " & " cst_cd, pay_date, paymng_cd, " & " pay_adv, pay_cash, pay_crdt, pay_trd, pay_oth, pay_disc " & "FROM TTB_BILLORDER INNER JOIN TTB_PAYMNG " & " ON TTB_BILLORDER.bus_code = TTB_PAYMNG.paymng_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'前受金充当額
			If rsSource.Fields("pay_adv").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "11"
				rsDetail.Fields("item_name").Value = "前受金充当額"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_adv").Value
				rsDetail.Fields("dsp_no").Value = "11"
				rsDetail.Update()
			End If
			'現金
			If rsSource.Fields("pay_cash").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "12"
				rsDetail.Fields("item_name").Value = "現金"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_cash").Value
				rsDetail.Fields("dsp_no").Value = "12"
				rsDetail.Update()
			End If
			'クレジット
			If rsSource.Fields("pay_crdt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "13"
				rsDetail.Fields("item_name").Value = "クレジット"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_crdt").Value
				rsDetail.Fields("dsp_no").Value = "13"
				rsDetail.Update()
			End If
			'下取
			If rsSource.Fields("pay_trd").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "14"
				rsDetail.Fields("item_name").Value = "下取"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_trd").Value
				rsDetail.Fields("dsp_no").Value = "14"
				rsDetail.Update()
			End If
			'その他
			If rsSource.Fields("pay_oth").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "15"
				rsDetail.Fields("item_name").Value = "その他"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_oth").Value
				rsDetail.Fields("dsp_no").Value = "15"
				rsDetail.Update()
			End If
			'回収時値引
			If rsSource.Fields("pay_disc").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("paymng_cd").Value
				rsDetail.Fields("bill_discde").Value = "16"
				rsDetail.Fields("item_name").Value = "回収時値引"
				rsDetail.Fields("occr").Value = "ご入金"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_all").Value = rsSource.Fields("pay_disc").Value
				rsDetail.Fields("dsp_no").Value = "16"
				rsDetail.Update()
			End If
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing

		'追加元データ取得（明細・商談）
		'//// 2002/02/12（二期開発） 修正-S /////
		'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
        '//// 2002/2/12 修正-E /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_S /////
        'sSQL = "SELECT " & " cst_cd, gds_selldate, bsn_cd, gds_gds_model,gds_gds_frmhed,gds_gds_frmno, gds_mainprc_tax, gds_mainprc_notx, " & " gds_salesprc + tax_gds_salesprc AS c_salesprc, " & " gds_maindsct + tax_gds_maindsct AS c_maindsct, " & " gds_expstx_rgt + tax_gds_expstx_rgt AS c_a_rgt, " & " gds_expstx_used + tax_gds_expstx_used AS c_a_used, " & " gds_expstx_dlv + tax_gds_expstx_dlv AS c_a_dlv, " & " gds_expstx_crmrgt + tax_gds_expstx_crmrgt AS c_a_crmrgt, " & " gds_expstx_1nm, gds_expstx_1amt + tax_gds_expstx_1amt AS c_a_1amt, " & " gds_expstx_2nm, gds_expstx_2amt + tax_gds_expstx_2amt AS c_a_2amt, " & " gds_expsnotx_wgtx, gds_expsnotx_cal, gds_expsnotx_opt, gds_expsnotx_1nm, gds_expsnotx_1amt, gds_expsnotx_2nm, gds_expsnotx_2amt, " & " gds_dsct + tax_gds_dsct AS c_dsct, gds_tax, gds_tax_typecd " & "FROM TTB_BILLORDER INNER JOIN TTB_BSNSTD " & " ON TTB_BILLORDER.bus_code = TTB_BSNSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " cst_cd, gds_selldate, bsn_cd, gds_gds_model,gds_gds_frmhed,gds_gds_frmno, gds_mainprc_tax, gds_mainprc_notx, " & " gds_salesprc AS c_salesprc, " & " gds_maindsct AS c_maindsct, " & " gds_expstx_rgt AS c_a_rgt, " & " gds_expstx_used AS c_a_used, " & " gds_expstx_dlv AS c_a_dlv, " & " gds_expstx_crmrgt AS c_a_crmrgt, " & " gds_expstx_1nm, gds_expstx_1amt AS c_a_1amt, " & " gds_expstx_2nm, gds_expstx_2amt AS c_a_2amt, " & " gds_expsnotx_wgtx, gds_expsnotx_cal, gds_expsnotx_opt, gds_expsnotx_1nm, gds_expsnotx_1amt, gds_expsnotx_2nm, gds_expsnotx_2amt, " & " gds_dsct AS c_dsct, gds_tax, gds_tax_typecd " & "FROM TTB_BILLORDER INNER JOIN TTB_BSNSTD " & " ON TTB_BILLORDER.bus_code = TTB_BSNSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2023/08/22 河内 Ver5.00 対応_E /////
		
		'ソート指定
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'車両販売価格'
			If rsSource.Fields("c_salesprc").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("gds_gds_model").Value
				rsDetail.Fields("frm_no").Value = rsSource.Fields("gds_gds_frmhed").Value & "-" & rsSource.Fields("gds_gds_frmno").Value
				If rsSource.Fields("c_salesprc").Value = rsSource.Fields("gds_mainprc_notx").Value Or rsSource.Fields("gds_tax_typecd").Value = "-1" Then
					'非課税'
					rsDetail.Fields("non_tax").Value = "1"
				Else
					'課税'
					rsDetail.Fields("non_tax").Value = "0"
				End If
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_salesprc").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_salesprc").Value
				rsDetail.Fields("dsp_no").Value = -990
				rsDetail.Update()
			End If
			'車両本体値引
			If rsSource.Fields("c_maindsct").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
                rsDetail.Fields("item_name").Value = "車両本体値引"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_maindsct").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_maindsct").Value
				rsDetail.Fields("dsp_no").Value = -980
				rsDetail.Update()
			End If
			'手続代行費用
			If rsSource.Fields("c_a_rgt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "手続代行費用"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_rgt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_rgt").Value
				rsDetail.Fields("dsp_no").Value = 1010
				rsDetail.Update()
			End If
			'下取車諸手続
			If rsSource.Fields("c_a_used").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "下取車諸手続"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_used").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_used").Value
				rsDetail.Fields("dsp_no").Value = 1020
				rsDetail.Update()
			End If
			'納車費用
			If rsSource.Fields("c_a_dlv").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "納車費用"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_dlv").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_dlv").Value
				rsDetail.Fields("dsp_no").Value = 1030
				rsDetail.Update()
			End If
			'Ｇ防犯登録
			If rsSource.Fields("c_a_crmrgt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "Ｇ防犯登録"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_crmrgt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_crmrgt").Value
				rsDetail.Fields("dsp_no").Value = 1040
				rsDetail.Update()
			End If
			'登録諸費用Ａ１
			If rsSource.Fields("c_a_1amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("gds_expstx_1nm").Value
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_1amt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_1amt").Value
				rsDetail.Fields("dsp_no").Value = 1050
				rsDetail.Update()
			End If
			'登録諸費用Ａ２
			If rsSource.Fields("c_a_2amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("gds_expstx_2nm").Value
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_a_2amt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_a_2amt").Value
				rsDetail.Fields("dsp_no").Value = 1060
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			'重量税
			If rsSource.Fields("gds_expsnotx_wgtx").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "重量税"
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("gds_expsnotx_wgtx").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("gds_expsnotx_wgtx").Value
				rsDetail.Fields("dsp_no").Value = 1510
				rsDetail.Update()
			End If
			'自賠責保険
			If rsSource.Fields("gds_expsnotx_cal").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "自賠責保険"
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("gds_expsnotx_cal").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("gds_expsnotx_cal").Value
				rsDetail.Fields("dsp_no").Value = 1520
				rsDetail.Update()
			End If
			'任意保険
			If rsSource.Fields("gds_expsnotx_opt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "任意保険"
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("gds_expsnotx_opt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("gds_expsnotx_opt").Value
				rsDetail.Fields("dsp_no").Value = 1530
				rsDetail.Update()
			End If
			'登録諸費用Ｂ１
			If rsSource.Fields("gds_expsnotx_1amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("gds_expsnotx_1nm").Value
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("gds_expsnotx_1amt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("gds_expsnotx_1amt").Value
				rsDetail.Fields("dsp_no").Value = 1540
				rsDetail.Update()
			End If
			'登録諸費用Ｂ２
			If rsSource.Fields("gds_expsnotx_2amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("gds_expsnotx_2nm").Value
				rsDetail.Fields("non_tax").Value = "1"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("gds_expsnotx_2amt").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("gds_expsnotx_2amt").Value
				rsDetail.Fields("dsp_no").Value = 1550
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'調整額
			If rsSource.Fields("c_dsct").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "調整額"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_dsct").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_dsct").Value
				rsDetail.Fields("dsp_no").Value = 2010
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
		'追加元データ取得（明細・商談・付属品）
        '/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_S /////
        'sSQL = "SELECT " & " bsn_cd, auxs_nm, " & " auxs_amt + tax_auxs_amt AS c_auxs_amt, " & " tax_typecd, dsp_num, cnt, " & " lcharge + tax_lcharge AS c_lcharge, " & " Fix(IIF(IsNull(c_auxs_amt), 0, c_auxs_amt) * cnt) + IIf(IsNull(c_lcharge), 0, c_lcharge) AS c_total " & "FROM TTB_BILLORDER INNER JOIN DTB_BSNAUXS " & " ON TTB_BILLORDER.bus_code = DTB_BSNAUXS.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " bsn_cd, auxs_nm, " & " auxs_amt AS c_auxs_amt, " & " tax_typecd, dsp_num, cnt, " & " lcharge AS c_lcharge, " & " Fix(IIF(IsNull(c_auxs_amt), 0, c_auxs_amt) * cnt) + IIf(IsNull(c_lcharge), 0, c_lcharge) AS c_total " & "FROM TTB_BILLORDER INNER JOIN DTB_BSNAUXS " & " ON TTB_BILLORDER.bus_code = DTB_BSNAUXS.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_E /////
		'ソート指定
		sSort = vbNullString
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'付属品明細
			'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0304-01対応_S /////
			If rsSource.Fields("c_total").Value <> 0 Then
				'/////修正 2005/03/03 江崎 Ver4.00 HMJ検証0304-01対応_E /////
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("auxs_nm").Value
				rsDetail.Fields("non_tax").Value = CStr(Abs6(CShort(rsSource.Fields("tax_typecd").Value)))
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_auxs_amt").Value
				rsDetail.Fields("item_cnt").Value = rsSource.Fields("cnt").Value
				rsDetail.Fields("time_amt").Value = rsSource.Fields("c_lcharge").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_total").Value
				rsDetail.Fields("dsp_no").Value = rsSource.Fields("dsp_num").Value + 500
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
		'追加元データ取得（明細・修理）
        '/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_E /////
        'sSQL = "SELECT " & " cst_cd, bsn_cd, " & " rpr_dsct + tax_rpr_dsct AS c_rpr_dsct, tax " & "FROM TTB_BILLORDER INNER JOIN TTB_RPRSTD " & " ON TTB_BILLORDER.bus_code = TTB_RPRSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " cst_cd, bsn_cd, " & " rpr_dsct AS c_rpr_dsct, tax " & "FROM TTB_BILLORDER INNER JOIN TTB_RPRSTD " & " ON TTB_BILLORDER.bus_code = TTB_RPRSTD.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_E /////
		'ソート指定
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'調整額
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			If rsSource.Fields("c_rpr_dsct").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = "調整額"
				rsDetail.Fields("non_tax").Value = "0"
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_rpr_dsct").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("c_rpr_dsct").Value
				rsDetail.Fields("dsp_no").Value = 5010
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
		'追加元データ取得（明細・修理・修理明細）
        '/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_S /////
        'sSQL = "SELECT " & " bsn_cd, parts_wrknm, tax_typecd, prc + tax_prc AS c_prc, cnt, lcharge + tax_lcharge AS c_lcharge, Fix(IIF(IsNull(c_prc), 0, c_prc) * IIF(IsNull(cnt), 0, cnt)) + IIf(IsNull(c_lcharge), 0, c_lcharge) AS amt, dsp_num " & "FROM TTB_BILLORDER INNER JOIN DTB_RPRSTDDTL " & " ON TTB_BILLORDER.bus_code = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        sSQL = "SELECT " & " bsn_cd, parts_wrknm, tax_typecd, prc AS c_prc, cnt, lcharge AS c_lcharge, Fix(IIF(IsNull(c_prc), 0, c_prc) * IIF(IsNull(cnt), 0, cnt)) + IIf(IsNull(c_lcharge), 0, c_lcharge) AS amt, dsp_num " & "FROM TTB_BILLORDER INNER JOIN DTB_RPRSTDDTL " & " ON TTB_BILLORDER.bus_code = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_BILLORDER.bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ""
        '/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
        '/////修正 2023/08/22 河内 Ver5.00 対応_E /////
		'ソート指定
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSource, lErrNumber)
		If nRet = 3 Then
			'オブジェクト開放
			rsDetail.Close()
			rsDetail = Nothing
			rsSource = Nothing
			Return 3
		End If
		
		If rsSource.RecordCount > 0 Then
			rsSource.MoveFirst()
		End If
		Do Until rsSource.EOF
			'/////修正 2004/12/15 高橋 Ver4.00 対応_S /////
			'修理明細
			If rsSource.Fields("amt").Value <> 0 Then
				rsDetail.AddNew()
				rsDetail.Fields("bill_no").Value = sBillNum
				rsDetail.Fields("bus_code").Value = rsSource.Fields("bsn_cd").Value
				rsDetail.Fields("bill_discde").Value = "21"
				rsDetail.Fields("item_name").Value = rsSource.Fields("parts_wrknm").Value
				rsDetail.Fields("non_tax").Value = CStr(Abs6(CShort(rsSource.Fields("tax_typecd").Value)))
				rsDetail.Fields("item_amt").Value = rsSource.Fields("c_prc").Value
				rsDetail.Fields("item_cnt").Value = rsSource.Fields("cnt").Value
				rsDetail.Fields("time_amt").Value = rsSource.Fields("c_lcharge").Value
				rsDetail.Fields("item_all").Value = rsSource.Fields("amt").Value
				rsDetail.Fields("dsp_no").Value = rsSource.Fields("dsp_num").Value + 4000
				rsDetail.Update()
			End If
			'/////修正 2004/12/15 高橋 Ver4.00 対応_E /////
			rsSource.MoveNext()
		Loop
		rsSource.Close()
		rsSource = Nothing
		
		rsDetail.Close()
		rsDetail = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'　請求発行売上入金テーブルデータ追加
	'　　・請求期間内の売上／入金情報を追加する（方式１）
	'　　・特定の売上情報を追加する（方式２）
	'　　・売上管理テーブルも同時に更新する
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sBillNum         , I ,   請求書番号
	'　sCstCd           , I ,   お客様コード
	'　dtBillFrom       , I ,   請求期間（開始）　方式１，２，３で必要
	'　dtBillTo         , I ,   請求期間（終了）　方式１，２，３で必要
	'　sBsnCd           , I ,   ご商談番号　　　　方式４で必要
	'　nProc            , I ,   処理方式　1:請求期間内の売上／入金情報を追加
	'　                                  2:請求期間内の売上情報を追加
	'　                                  3:請求期間内の入金情報を追加
	'　                                  4:特定の売上情報を追加
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         2: ロックエラー
	'　                         3: その他エラー
	'履歴
	'　2001/12/11 新規
	'--------------------------------------
	Public Function pnPrintUriageNyukinInsert(ByVal sBillNum As String, ByVal sCstCd As String, Optional ByVal dtBillFrom As Date = EmptyDate6, Optional ByVal dtBillTo As Date = EmptyDate6, Optional ByVal sBsnCd As Object = MissingValue6, Optional ByVal nProc As Object = 1, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short
		FixOptionalParameter6(sBsnCd)
		
		Dim nRet As Short '戻り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		Select Case nProc
				'期間内の売上／入金情報の追加の場合
			Case 1
				sSQL = "INSERT INTO TTB_BILLORDER (bill_no, bus_code, occr_date) " & "SELECT DISTINCT '" & sBillNum & "' AS bill_no, chk_no AS bus_code, trd_date AS occr_date " & "FROM " & "(SELECT chk_no, trd_date FROM TTB_TRDINFMNG " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "  AND trd_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# " & "  AND spr1 = '0' " & " UNION " & " SELECT paymng_cd AS chk_no, pay_date AS trd_date FROM TTB_PAYMNG " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & "  " & "  AND pay_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# " & "  AND del_flg = 0 " & ") "
				sSort = vbNullString
				'期間内の売上情報の追加の場合
			Case 2
				sSQL = "INSERT INTO TTB_BILLORDER (bill_no, bus_code, occr_date) " & "SELECT DISTINCT '" & sBillNum & "', chk_no, trd_date " & "FROM TTB_TRDINFMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " AND Left$(chk_no,1) <> 'N' " & " AND trd_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# " & " AND spr1 = '0'"
				sSort = vbNullString
				'期間内の入金情報の追加の場合
			Case 3
				sSQL = "INSERT INTO TTB_BILLORDER (bill_no, bus_code, occr_date) " & "SELECT DISTINCT '" & sBillNum & "' AS bill_no, paymng_cd AS bus_code, pay_date AS occr_date " & "FROM TTB_PAYMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & " AND pay_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# " & " AND del_flg = 0 "
				sSort = vbNullString
				'特定の売上情報の場合
			Case 4
				sSQL = "INSERT INTO TTB_BILLORDER (bill_no, bus_code, occr_date) " & "SELECT DISTINCT '" & sBillNum & "', chk_no, trd_date " & "FROM TTB_TRDINFMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & " AND chk_no = " & ZZ00_Com.com_convSQL(sBsnCd) & " " & " AND spr1 = '0'"
				sSort = vbNullString
		End Select
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'オブジェクト開放
				rsTmp = Nothing
				pnPrintUriageNyukinInsert = 2
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				pnPrintUriageNyukinInsert = 3
		End Select
		
		rsTmp = Nothing
		
		'表示順番の付与
		sSQL = "SELECT bill_no, bus_code, dsp_no FROM TTB_BILLORDER " & "WHERE bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & " " & "ORDER BY occr_date ASC, IIf(Left$(bus_code,1)='N', 1, 0) ASC, bus_code ASC "
		sSort = vbNullString
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				pnPrintUriageNyukinInsert = 3
		End Select
		
		If rsTmp.RecordCount > 0 Then
			rsTmp.MoveFirst()
		End If
		Do Until rsTmp.EOF
			lLoopCnt += 1
			rsTmp.Fields("dsp_no").Value = lLoopCnt
			rsTmp.Update()
			rsTmp.MoveNext()
		Loop
		
		rsTmp.Close()
		rsTmp = Nothing
		
		sSQL = "UPDATE TTB_SELLMNG " & "SET dept_all = '" & sBillNum & "', dept_date = #" & Format6(dtBillTo, "YYYY/MM/DD") & "# " & "WHERE bus_code IN " & " (SELECT bus_code FROM TTB_BILLORDER WHERE bill_no = " & ZZ00_Com.com_convSQL(sBillNum) & ") "
		sSort = vbNullString
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'オブジェクト開放
				rsTmp = Nothing
				pnPrintUriageNyukinInsert = 2
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				pnPrintUriageNyukinInsert = 3
		End Select
		
		'オブジェクト開放
		rsTmp = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'　請求書出力対象お客様情報取得
	'　　・請求書出力時に必要となるお客様情報取得
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　rsCst            , I ,   請求お客さま情報レコードセット
	'　sCstCd           , I ,   お客様コード（親画面 → 請求明細 の遷移のときに指定）
	'　sCstDataGet      , I ,   お客様情報（名前、住所等）の取得有無
	'　                             True : 取得する
	'　                             False: 取得しない（後に請求番号払出しが必要な場合に指定）
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         1: レコード0件
	'　                         2: ロックエラー
	'　                         3: その他エラー
	'履歴
	'　2001/10/29 新規
	'--------------------------------------
	Public Function pnSeikyuCstGet(ByRef rsCst As ADODB.RecordSet, ByRef rsUriageNyukinMeisai As ADODB.RecordSet, ByRef rsSeikyuMeisai As ADODB.RecordSet, Optional ByRef sCstCd As String = "", Optional ByRef bCstDataGet As Boolean = False, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "", Optional ByVal dtLastUpdate As Date = EmptyDate6) As Short
		
		Dim nRet As Short '戻り値
		Dim dtDateFrom As Date '締め日範囲（開始）
		Dim dtDateTo As Date '締め日範囲（終了）
		Dim sMonthFrom As String = "" '締め日・年月（開始）
		Dim sMonthTo As String = "" '締め日・年月（終了）
		Dim sDayFrom As String = "" '締め日・日（開始）
		Dim sDayTo As String = "" '締め日・日（終了）
		Dim sLastDay As String = "" '末日
		Dim bInLastDay As Boolean '末日を含むか（True:含む／False:含まない）
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSubSQL1 As String = "" 'SQLステートメント（作業用）
		Dim sSubSQL2 As String = "" 'SQLステートメント（作業用）
		Dim sSort As String = "" 'ソート
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		Dim sNewLastUpdate As Integer '最終更新日時
		Dim sSeikyuDate As String = "" '請求日
		Dim sDairiten As String = "" '代理店
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
        '請求書出力対象お客様取得
        '/////修正 2023/08/14 河内 Ver5.00 新規項目追加 S/////
        sSQL = "SELECT TTB_CSTSTD.cst_cd, bill_no, open_date AS bill_day_from, close_date AS bill_day_to, target_month, " & " cst_fstname1 + '　' + IIf(IsNull(cst_lstname1), '', cst_lstname1) as name1, cst_zip, cst_addr1, cst_addr2, cst_addr3, " & " tht_billamt, bft_billamt, sls_amt AS tht_slsamt, tax_amt AS tht_taxamt, pmt_amt AS tht_pmtamt, cre_amt + oth_amt AS tht_payt_crdt, bill_footer, " & " car_amt AS tht_payt_used, print_flg, dtl_print_flg, report_flg, cst_billday, kazei_amt AS tht_kazeiamt, taxfree_amt AS tht_taxfreeamt " & "FROM TTB_BILLMNG " & "INNER JOIN TTB_CSTSTD " & "ON TTB_BILLMNG.cst_cd = TTB_CSTSTD.cst_cd " & "WHERE TTB_BILLMNG.last_update = #" & Format6(dtLastUpdate, "YYYY/MM/DD HH:MM:SS") & "# " & "ORDER BY TTB_BILLMNG.bill_no "
        '/////修正 2023/08/14 河内 Ver5.00 新規項目追加 E/////
        sSort = "bill_no ASC"
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsCst, lErrNumber)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				'オブジェクト開放
				rsCst.Close()
				'戻り値設定
				Return 1
				'その他エラー
			Case 3
				'戻り値設定
				Return 3
		End Select
		
		'売上入金明細取得
		sSQL = "SELECT " & " TTB_BILLMNG.bill_no AS bill_no, occr_date AS occ_date, TTB_BILLORDER.bus_code AS bsn_pay_cd, " & " item_name AS bill_item, occr AS occ_nm, IIf(bill_discde<='03',item_all,Null) AS sls_amt, " & " IIf(non_tax='1','非課税',Null) AS tax_typenm, IIf(bill_discde>='11' And bill_discde<='16',item_all,Null) AS pmt_amt " & "FROM " & " (TTB_BILLMNG INNER JOIN TTB_BILLORDER ON TTB_BILLMNG.bill_no = TTB_BILLORDER.bill_no) " & "  INNER JOIN TTB_BILLDETAIL ON (TTB_BILLORDER.bus_code = TTB_BILLDETAIL.bus_code) AND (TTB_BILLMNG.bill_no = TTB_BILLDETAIL.bill_no) " & "WHERE TTB_BILLDETAIL.bill_discde < '20' " & " AND TTB_BILLMNG.last_update = #" & Format6(dtLastUpdate, "YYYY/MM/DD HH:MM:SS") & "# " & "ORDER BY TTB_BILLMNG.bill_no ASC, TTB_BILLORDER.dsp_no ASC, TTB_BILLDETAIL.dsp_no ASC "
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsUriageNyukinMeisai, lErrNumber)
		
		'請求書明細取得
		'///// 2002/03/07（２期開発） 修正-S /////
		'///// 2012/03/07 (車両情報の表示変更対応） /////
''		sSQL = "SELECT " & " TTB_BILLMNG.bill_no AS bill_no, occr_date AS occ_date, TTB_BILLORDER.bus_code AS bsn_cd, " & " item_name AS bill_item, IIf(non_tax='1','非課税',Null) AS tax_typenm, item_amt AS prc, " & " item_cnt AS cnt, time_amt AS rpr_lcharge, item_all AS amt, TTB_BILLDETAIL.frm_no as frm_no " & "FROM " & " (TTB_BILLMNG INNER JOIN TTB_BILLORDER ON TTB_BILLMNG.bill_no = TTB_BILLORDER.bill_no) " & "  INNER JOIN TTB_BILLDETAIL ON (TTB_BILLORDER.bus_code = TTB_BILLDETAIL.bus_code) AND (TTB_BILLMNG.bill_no = TTB_BILLDETAIL.bill_no) " & "WHERE TTB_BILLDETAIL.bill_discde = '21' AND TTB_BILLMNG.dtl_print_flg = '1' " & " AND TTB_BILLMNG.last_update = #" & Format6(dtLastUpdate, "YYYY/MM/DD HH:MM:SS") & "# " & "ORDER BY TTB_BILLMNG.bill_no ASC, TTB_BILLORDER.dsp_no ASC, TTB_BILLDETAIL.dsp_no ASC "
		sSQL =        "SELECT TTB_BILLMNG.bill_no AS bill_no, "
		sSQL = sSQL & " occr_date AS occ_date, "
		sSQL = sSQL & " TTB_BILLORDER.bus_code AS bsn_cd, "
		sSQL = sSQL & " item_name AS bill_item, "
		sSQL = sSQL & " IIf(non_tax='1','非課税',Null) AS tax_typenm, "
		sSQL = sSQL & " IIf(TTB_BILLDETAIL.dsp_no = -990,"
		sSQL = sSQL & " IIf(GTB.amt_calc IS NOT NULL,item_amt - GTB.amt_calc,item_amt),"
		sSQL = sSQL & " item_amt"
		sSQL = sSQL & " ) AS prc,"
		sSQL = sSQL & " item_cnt AS cnt, "
		sSQL = sSQL & " time_amt AS rpr_lcharge, "
		sSQL = sSQL & " IIf(TTB_BILLDETAIL.dsp_no = -990,"
		sSQL = sSQL & " IIf(GTB.amt_calc IS NOT NULL,item_all - GTB.amt_calc,item_all),"
		sSQL = sSQL & " item_all"
		sSQL = sSQL & " ) AS amt,"
		sSQL = sSQL & " TTB_BILLDETAIL.frm_no as frm_no "
		sSQL = sSQL & " FROM	((TTB_BILLMNG INNER JOIN TTB_BILLORDER ON TTB_BILLMNG.bill_no = TTB_BILLORDER.bill_no) "
		sSQL = sSQL & " INNER JOIN TTB_BILLDETAIL ON (TTB_BILLORDER.bus_code = TTB_BILLDETAIL.bus_code) AND (TTB_BILLMNG.bill_no = TTB_BILLDETAIL.bill_no)) "
		sSQL = sSQL & " LEFT OUTER JOIN "
		sSQL = sSQL & " (SELECT TTB.bus_code AS bsn_cd_calc, "
		sSQL = sSQL & "  TTB.bill_no AS bill_no_calc, "
		sSQL = sSQL & "  TTB.bill_no,SUM(item_all) AS amt_calc "
		sSQL = sSQL & "  FROM TTB_BILLDETAIL TTB "
		sSQL = sSQL & "  WHERE TTB.bill_discde = '21' AND TTB.dsp_no = -980 "
		sSQL = sSQL & "  GROUP BY TTB.bus_code,TTB.bill_no "
		sSQL = sSQL & " )GTB ON (TTB_BILLDETAIL.bus_code = GTB.bsn_cd_calc) AND (TTB_BILLDETAIL.bill_no = GTB.bill_no_calc) "
		sSQL = sSQL & " WHERE	TTB_BILLDETAIL.bill_discde = '21' AND TTB_BILLMNG.dtl_print_flg = '1' AND "
		sSQL = sSQL & " TTB_BILLMNG.last_update = #" & Format6(dtLastUpdate, "YYYY/MM/DD HH:MM:SS") & "# "
		sSQL = sSQL & " ORDER BY TTB_BILLMNG.bill_no ASC, TTB_BILLORDER.dsp_no ASC, TTB_BILLDETAIL.dsp_no ASC "
		'///// 2012/03/07 (車両情報の表示変更対応） /////
		'///// 2002/03/07（２期開発） 修正-E /////
		
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsSeikyuMeisai, lErrNumber)
		
	End Function

	'--------------------------------------
	'概要
	'　お客様情報請求済年月更新
	'　　・請求書を印刷したお客様の請求済年月を更新
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　lBillMinNum      , I ,   発行した請求書番号（最小値）
	'　lBillMaxNum      , I ,   発行した請求書番号（最大値）
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         1: レコード0件
	'　                         2: ロックエラー
	'　                         3: その他エラー
	'履歴
	'　2001/10/29 新規
	'--------------------------------------
	Public Function pnCstBillOutUpdate(ByRef lBillMinNum As Integer, ByRef lBillMaxNum As Integer, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short
		
		Dim nRet As Short '戻り値
		Dim dtDateFrom As Date '締め日範囲（開始）
		Dim dtDateTo As Date '締め日範囲（終了）
		Dim sMonthFrom As String = "" '締め日・年月（開始）
		Dim sMonthTo As String = "" '締め日・年月（終了）
		Dim sDayFrom As String = "" '締め日・日（開始）
		Dim sDayTo As String = "" '締め日・日（終了）
		Dim sLastDay As String = "" '末日
		Dim bInLastDay As Boolean '末日を含むか（True:含む／False:含まない）
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSubSQL1 As String = "" 'SQLステートメント（作業用）
		Dim sSubSQL2 As String = "" 'SQLステートメント（作業用）
		Dim sSort As String = "" 'ソート
		Dim rsCst As ADODB.RecordSet '作業用レコードセット
		Dim rsBillMng As ADODB.RecordSet '請求管理
		Dim rsUriageNyukinMeisai As ADODB.RecordSet '請求売上入金明細
		Dim rsSeikyuMeisai As ADODB.RecordSet 'ご請求明細
		Dim lLoopCnt As Integer 'カウンタ
		Dim lLoopMax As Integer 'カウンタ上限
		Dim sNewLastUpdate As Integer '最終更新日時
		Dim sSeikyuDate As String = "" '請求日
		Dim sDairiten As String = "" '代理店
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'お客様基本テーブルの請求済年月および請求書締切日変更日の更新
		sSQL = "UPDATE TTB_CSTSTD INNER JOIN TTB_BILLMNG " & "ON TTB_CSTSTD.cst_cd = TTB_BILLMNG.cst_cd " & "SET bill_out = '999999', cst_billday_chg = Null " & "WHERE (bill_no BETWEEN '" & Format6(lBillMinNum, "0000000000") & "' AND '" & Format6(lBillMaxNum, "0000000000") & "') " & "AND TTB_BILLMNG.last_update = TTB_CSTSTD.last_update "
		sSort = vbNullString
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsCst, lErrNumber)
		'エラー処理
		Select Case nRet
				'ロックエラー
			Case 2
				'オブジェクト開放
				rsCst.Close()
				rsCst = Nothing
				'その他エラー
			Case 3
				'オブジェクト開放
				rsCst = Nothing
				'メッセージ設定
				sErrProc = "cmdSeikyusyo_Click com_makNewRecordset"
				sErrDescription = "レコードセット作成エラー"
		End Select
		
	End Function

	'--------------------------------------
	'概要
	'　売掛残高取得
	'　　・指定日までの売掛残高を取得する
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sCstCd           , I ,   お客様コード
	'　dtBillFrom       , I ,   期間の最終日（指定日までの売掛残高を取得する）
	'　cLastBillAmt     , O ,   売掛残高
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         3: その他エラー
	'履歴
	'　2001/12/11 新規
	'--------------------------------------
	Public Function pnLastBillAmtGet(ByVal sCstCd As String, ByVal dtBillFrom As Date, ByRef cLastBillAmt As Decimal, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short
		
		Dim nRet As Short '返り値
		Dim sSQL As String = "" 'ＳＱＬステートメント
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		Dim sBillNo As String = ""
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'売掛残高管理テーブルから売掛残高を取得
		sSQL = "SELECT bus_code, dept_all FROM TTB_DEPTALL WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & ""
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, lErrNumber)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				sErrProc = "pnLastBillAmtGet"
				sErrDescription = "取引情報取得エラー"
				'戻り値設定
				Return 3
		End Select
		
		'レコードがあれば金額を取得
		If rsTmp.RecordCount > 0 Then
			sBillNo = rsTmp.Fields("bus_code").Value
			cLastBillAmt = rsTmp.Fields("dept_all").Value
		Else
			cLastBillAmt = 0
		End If
		
		'///// 2003/06/09 江崎 Ver2.04 売掛故障　対応_S/////
		'過去の削除済入金を反映してしまう事象対応 SQL①_line8,15 SQL②_line6
		'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
		'最大管理番号を[日付]+[取引管理番号]に変更
		'売掛残高管理テーブルから売掛残高を得た場合は、取引管理テーブルから差分を取得
		If sBillNo <> vbNullString Then
			sSQL = "SELECT SUM(buy_amt) AS buy_amt, SUM(sls_amt) AS sls_amt " & "FROM " & " (SELECT SUM(buycrd_amt) AS buy_amt, SUM(slscrd_amt) As sls_amt " & "  FROM TTB_TRDINFMNG " & "  WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "   AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd > '" & sBillNo & "' " & "   AND trd_date <= #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# " & "   AND ((buycrd_cd BETWEEN 1031 AND 1039) OR (slscrd_cd BETWEEN 1031 AND 1039))  AND spr1 = '0'" & "  UNION " & "  SELECT 0 - SUM(buycrd_amt) AS buy_amt, 0 - SUM(slscrd_amt) As sls_amt " & "  FROM TTB_TRDINFMNG " & "  WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "   AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd <= '" & sBillNo & "' " & "   AND trd_date > #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# " & "   AND ((buycrd_cd BETWEEN 1031 AND 1039) OR (slscrd_cd BETWEEN 1031 AND 1039))  AND spr1 = '0'" & " )"
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
			
			'売掛残高管理テーブルにデータがない場合は、取引管理テーブルからお客様の全売掛を取得
		Else
			sSQL = "SELECT " & " SUM(buycrd_amt) AS buy_amt, SUM(slscrd_amt) As sls_amt " & " FROM TTB_TRDINFMNG " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "  AND trd_date <= #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# " & "  AND ((buycrd_cd BETWEEN 1031 AND 1039) OR (slscrd_cd BETWEEN 1031 AND 1039))  AND spr1 = '0'"
		End If
		'///// 2003/06/09 江崎 Ver2.04 売掛故障　対応_E/////
		
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp, lErrNumber)
		'エラー処理
		Select Case nRet
				'その他エラー
			Case 3
				'オブジェクト開放
				rsTmp = Nothing
				'メッセージ表示
				sErrProc = "pnLastBillAmtGet"
				sErrDescription = "取引情報取得エラー"
				'戻り値設定
				Return 3
		End Select
		
		'前回請求額取得
		If rsTmp.RecordCount > 0 Then
			cLastBillAmt = cLastBillAmt + CDec(pvNVL(rsTmp.Fields("buy_amt").Value, 0) - pvNVL(rsTmp.Fields("sls_amt").Value, 0))
		End If
		
		'オブジェクト開放
        'rsTmp.Close()
		rsTmp = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'　今回売上額／入金額取得
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sCstCd           , I ,   お客様コード
	'　dtBillFrom       , I ,   請求期間の開始日
	'　dtBillTo         , I ,   請求期間の終了日
	'　cSlsAmt          , O ,   売上額（税込）
	'　cTaxAmt          , O ,   内消費税
	'　cPayAmt          , O ,   入金額
	'　cUriCrdtAmt      , O ,   売掛クレジット
	'　cUriOthAmt       , O ,   売掛その他
	'　cUriTrdAmt       , O ,   売掛下取
	'　lTrdCnt          , O ,   取引レコード数
	'　sErrProc         , O ,   エラーモジュール
	'　lErrNumber       , O ,   エラー番号
	'　sErrDescription  , O ,   エラー内容
	'　戻り値           , O ,   0: 成功
	'　                         3: その他エラー
	'履歴
	'　2001/12/11 新規
	'--------------------------------------
	'###2001/12/18 UPDATE(S)###
    Public Function pnSlsPayGet(ByVal sCstCd As String, ByVal dtBillFrom As Date, ByVal dtBillTo As Date, ByRef cSlsAmt As Decimal, ByRef cTaxAmt As Decimal, ByRef cPayAmt As Decimal, ByRef cUriCrdtAmt As Decimal, ByRef cUriOthAmt As Decimal, ByRef cUriTrdAmt As Decimal, ByRef cKazeiAmt As Decimal, ByRef cTaxFreeAmt As Decimal, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "", Optional ByRef lTrdCnt As Integer = 0) As Short
        '###2001/12/18 UPDATE(E)###

        Dim nRet As Short '返り値
        Dim sSQL As String = "" 'ＳＱＬステートメント
        Dim sSort As String = "" 'ソート順
        Dim rsTmp As ADODB.Recordset 'レコードセット
        Dim sBillFrom As String = "" '請求期間（開始）
        Dim sBillTo As String = "" '請求期間（終了）
        Dim cB1011or5211 As Decimal
        Dim cS1011or5211 As Decimal

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '今回売上額／入金額取得SQL
        sBillFrom = Format6(dtBillFrom, "YYYY/MM/DD")
        sBillTo = Format6(dtBillTo, "YYYY/MM/DD")
        '###2001/12/18 UPDATE(S)###
        '###2023/08/15 kawachi UPDATE(S)###
        sSQL = "SELECT crd_cd, amt, cnt " & "FROM " & "(       SELECT 'b1011or5211' AS crd_cd, SUM(buycrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (buycrd_cd = 1011 OR buycrd_cd = 5211) " & "  UNION SELECT 'b1032'       AS crd_cd, SUM(buycrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (buycrd_cd = 1032) " & "  UNION SELECT 'b1033'       AS crd_cd, SUM(buycrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (buycrd_cd = 1033) " & "  UNION SELECT 'b1039'       AS crd_cd, SUM(buycrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (buycrd_cd = 1039) " & "  UNION SELECT 's1011or5211' AS crd_cd, SUM(slscrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (slscrd_cd = 1011 OR slscrd_cd = 5211) " & "  UNION SELECT 's2111'       AS crd_cd, SUM(slscrd_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (slscrd_cd = 2111) " & "  UNION SELECT 'kazeiamt' AS crd_cd, SUM(kazei_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (slscrd_cd = 2111) " & "  UNION SELECT 'taxfreeamt' AS crd_cd, SUM(taxfree_amt) AS amt, count(*) AS cnt FROM TTB_TRDINFMNG WHERE cst_cd='" & sCstCd & "' AND trd_date BETWEEN #" & sBillFrom & "# AND #" & sBillTo & "# AND spr1 = '0' AND (slscrd_cd = 2111) " & " ORDER BY crd_cd ASC " & ")"
        '###2023/08/15 kawachi UPDATE(E)###
        sSort = "crd_cd"
        'ＳＱＬ実行
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, lErrNumber)
        'エラー処理
        Select Case nRet
            'その他エラー
            Case 3
                'オブジェクト開放
                rsTmp = Nothing
                'メッセージ表示
                sErrProc = "pnSlsPayGet"
                sErrDescription = "取引情報取得エラー"
                '戻り値設定
                Return 3
        End Select

        '前回請求額取得
        If rsTmp.RecordCount > 0 Then
            lTrdCnt = 0
            '借方 現金＋回収時値引
            rsTmp.MoveFirst()
            cB1011or5211 = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '借方 売掛クレジット
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cUriCrdtAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '借方 売掛下取
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cUriTrdAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '借方 売掛その他
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cUriOthAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '/////修正 2023/08/15 河内 Ver5.00 新規帳票項目追加_S/////
            '課税対象額
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cKazeiAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '/////修正 2023/08/15 河内 Ver5.00 新規帳票項目追加_E/////
            '貸方 現金＋回収時値引
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cS1011or5211 = pvNVL(rsTmp.Fields("amt").Value, 0)
            cPayAmt = cB1011or5211 - cS1011or5211
            lTrdCnt += rsTmp.Fields("cnt").Value
            '貸方 借受消費税
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cTaxAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            ''貸方 売上額
            'rsTmp.CancelUpdate()
            'rsTmp.MoveNext()
            'cSlsAmt = pvNVL(rsTmp.Fields("amt").Value, 0)
            'cSlsAmt += cTaxAmt
            'lTrdCnt += rsTmp.Fields("cnt").Value
            '/////修正 2023/08/15 河内 Ver5.00 新規帳票項目追加_S/////
            '非課税対象額
            rsTmp.CancelUpdate()
            rsTmp.MoveNext()
            cTaxfreeamt = pvNVL(rsTmp.Fields("amt").Value, 0)
            lTrdCnt += rsTmp.Fields("cnt").Value
            '貸方 売上額(インボイス対応の為計算方法を変更)
            cSlsAmt = cKazeiAmt + cTaxAmt + cTaxFreeAmt
            '/////修正 2023/08/15 河内 Ver5.00 新規帳票項目追加_E/////
        Else
            '売上額
            cSlsAmt = 0
            '内消費税
            cTaxAmt = 0
            '入金額
            cPayAmt = 0
            '売掛クレジット
            cUriCrdtAmt = 0
            '売掛その他
            cUriOthAmt = 0
            '売掛下取
            cUriTrdAmt = 0
            'レコード数
            lTrdCnt = 0
        End If

        'オブジェクト開放
        'rsTmp.Close()
        rsTmp = Nothing

    End Function

    '--------------------------------------
    '概要
    '　新規請求書番号採番
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　sNewBillNo       , O ,   新規付与
    '　sErrProc         , O ,   エラーモジュール
    '　lErrNumber       , O ,   エラー番号
    '　sErrDescription  , O ,   エラー内容
    '　戻り値           , O ,   0: 成功
    '　                         3: その他エラー
    '履歴
    '　2001/12/12 新規
    '--------------------------------------
    Public Function pnNewBillNoGet(ByRef sNewBillNo As String, Optional ByRef sErrProc As String = "", Optional ByRef lErrNumber As Integer = 0, Optional ByRef sErrDescription As String = "") As Short

        Dim nRet As Short '返り値
        Dim sSQL As String = "" 'ＳＱＬステートメント
        Dim sSort As String = "" 'ソート順
        Dim rsTmp As ADODB.Recordset 'レコードセット

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '最大請求書番号取得SQL
        sSQL = "SELECT Max(bill_no) AS max_bill_no FROM TTB_BILLMNG"
        'ＳＱＬ実行
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp, lErrNumber)
        'エラー処理
        Select Case nRet
            'その他エラー
            Case 3
                'オブジェクト開放
                rsTmp = Nothing
                'メッセージ表示
                sErrProc = "pnSlsPayGet"
                sErrDescription = "請求情報取得エラー"
                '戻り値設定
                Return 3
        End Select

        '請求書情報がない場合
        If IsNull6(rsTmp.Fields("max_bill_no").Value) Then
            sNewBillNo = "0000000001-1"
            '請求書情報がある場合
        Else
            sNewBillNo = Format6(CInt(VB.Left(rsTmp.Fields("max_bill_no").Value, 10)) + 1, "0000000000") & "-1"
        End If

        'オブジェクト開放
        rsTmp.Close()
        rsTmp = Nothing

    End Function

    '--------------------------------------
    '概要
    '　請求書作成（期間指定による方式）
    '担当者
    '　佐藤
    'ﾊﾟﾗﾒｰﾀ
    '　sCstCd               , I , お客様コード
    '　dtBillFromPr         , I , 請求期間（１ヵ月）の開始日
    '　dtBillToPr           , I , 請求期間（１ヵ月）の終了日
    '　sBillDay             , I , お客様の請求書締め日（01～28 or 32)
    '　sSelBillDay          , I , 請求期間範囲の指定（01～28 or 32, 指定無しの場合はvbNullString)
    '　nDtlPrint            , I , 請求明細印刷（1:明細を印刷する／0:印刷しない)
    '　dtNow                , I , 現在の日付（一括して作成する分は共通の日付を指定）
    '　sBillNum             , O , 付与された請求書番号
    '　lFrmhWnd             , I , ウィンドウハンドル
    '　bCancelBillExist     , O , 無効になる請求書の有無
    '　bCancelBillMsgOn     , I , 無効になる請求書がある場合のメッセージ出力有無
    '　bCancelBillMsgDtl    , I , 無効になる請求書がある場合のメッセージの請求書番号出力有無
    '　bCannotBillExist     , O , 請求期間により出力対象外になる請求書の有無
    '　bCannotBillMsgOn     , I , 請求期間により出力対象外になる請求書がある場合のメッセージ出力有無
    '　sFormID              , I , 呼出元画面ID（入金処理からの呼出の場合にのみ指定）
    '　戻り値               , O , 0: 成功
    '　                           2: ロックエラー
    '　                           3: その他エラー
    '　                           4: キャンセル
    '履歴
    '　2001/10/29     新規
    '--------------------------------------
    Public Function pmMakeSeikyusyo(ByRef sCstCd As String, ByRef dtBillFromPr As Date, ByRef dtBillToPr As Date, ByRef sBillDay As String, ByRef sSelBillDay As String, ByRef nDtlPrint As Short, ByRef dtNow As Date, ByRef sBillNum As String, ByRef lFrmhWnd As Integer, Optional ByRef bCancelBillExist As Boolean = False, Optional ByVal bCancelBillMsgOn As Boolean = True, Optional ByVal bCancelBillMsgDtl As Boolean = True, Optional ByRef bCannotBillExist As Boolean = False, Optional ByVal bCannotBillMsgOn As Boolean = True, Optional ByRef sFormID As String = "") As Short

        Dim nRet As Short '戻り値
        Dim nRetButton As Short 'メッセージボックス戻り値
        Dim dtBillFrom As Date '締め日範囲（開始）
        Dim dtBillTo As Date '締め日範囲（終了）
        Dim sSQL As String = "" 'SQLステートメント
        Dim sSort As String = "" 'ソート
        Dim rsCst As ADODB.Recordset '作業用レコードセット
        Dim rsTmp As ADODB.Recordset '作業用レコードセット
        Dim rsTmp2 As ADODB.Recordset '作業用レコードセット
        Dim sBillFooter As String = "" '請求書フッター
        Dim lOutputCount As Integer '発行する請求書の数
        Dim cLastBillAmt As Decimal '前回請求額
        Dim cSlsAmt As Decimal '売上額(税込)
        Dim cTaxAmt As Decimal '内消費税
        Dim cPayAmt As Decimal '入金額
        Dim cCurBillAmt As Decimal '今回請求額
        Dim cUriCrdtAmt As Decimal '売掛クレジット
        Dim cUriOthAmt As Decimal '売掛その他
        Dim cUriTrdAmt As Decimal '売掛下取
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 S/////
        Dim cKazeiAmt As Decimal '課税対象額
        Dim cTaxFreeAmt As Decimal '非課税対象額
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 E/////
        Dim lLoopCnt As Integer
        Dim lLoopMax As Integer

        'エラー初期化
        On Error Resume Next
        Err.Clear()

        '請求期間の指定なしの場合
        If sSelBillDay = vbNullString Or sSelBillDay = "0" Then
            dtBillTo = dtBillToPr
            '請求期間の指定ありの場合
        Else
            If CShort(sSelBillDay) = 32 Then
                dtBillTo = mdtLastDay(dtBillFromPr)
            ElseIf CShort(sSelBillDay) > CShort(sBillDay) Then
                dtBillTo = CDate6(Format6(dtBillFromPr, "YYYY/MM/") & CStr(sSelBillDay))
            Else
                dtBillTo = CDate6(Format6(dtBillToPr, "YYYY/MM/") & CStr(sSelBillDay))
            End If
        End If
        'システム日付までに絞る
        If dtNow < dtBillTo Then
            dtBillTo = CDate6(Format6(dtNow, "YYYY/MM/DD"))
        End If
        'システム日付で絞った結果、発行期間がなくなる場合
        If dtBillTo < CDate6(dtBillFromPr) Then
            If bCannotBillMsgOn = True Then
                '発行済みメッセージ
                Call ZZ00_Com.com_showMessage("UK12I06", lFrmhWnd, nRetButton)
                '発行済みメッセージ
                If sFormID = "UK01" Then
                    Call ZZ00_Com.com_showMessage("UK01I17", lFrmhWnd, nRetButton, Format6(dtBillTo, "YYYY/MM/DD"))
                Else
                    Call ZZ00_Com.com_showMessage("UK12I06", lFrmhWnd, nRetButton)
                End If
                bCannotBillExist = True
                Exit Function
            End If
        Else

            '同締め月内の最後の発行期間を取得（単体発行分は除く）
            sSQL = "SELECT TOP 1 bill_no, cst_cd, bill_day, open_date, close_date, target_month, bft_billamt, sls_amt, tax_amt, pmt_amt, cre_amt, oth_amt, tht_billamt, bill_date, print_flg, report_flg, bill_footer, del_flg, last_update FROM TTB_BILLMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & " AND Format$(target_month, 'YYYY/MM') = '" & Format6(dtBillToPr, "YYYY/MM") & "' " & " AND report_flg = '0' " & " AND del_flg = 0 " & "ORDER BY close_date DESC "
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
            'エラー処理
            If nRet = 3 Then
                rsTmp = Nothing
                Return nRet
            End If

            '月度内に随時請求を発行している場合
            If rsTmp.RecordCount > 0 Then
                'すでに請求期間分すべて出力している場合
                If rsTmp.Fields("close_date").Value >= dtBillTo Then
                    If bCannotBillExist = False Then
                        '発行済みメッセージ
                        If sFormID = "UK01" Then
                            Call ZZ00_Com.com_showMessage("UK01I17", lFrmhWnd, nRetButton, Format6(dtBillTo, "YYYY/MM/DD"))
                        Else
                            '///// 2002/03/07 追加-S /////
                            '請求書作成中メッセージのアンロード
                            Unload6(WaitForm)
                            '///// 2002/03/07 追加-E /////
                            Call ZZ00_Com.com_showMessage("UK12I06", lFrmhWnd, nRetButton)
                        End If
                        bCannotBillExist = True
                    End If
                    rsTmp.Close()
                    rsTmp = Nothing
                    Exit Function

                    '請求期間の一部が出力されていない場合
                Else
                    '今回の請求期間（開始）を取得
                    dtBillFrom = DateAdd6("d", 1, rsTmp.Fields("close_date").Value)
                End If

                '月度内に随時請求を発行していない場合
            Else
                '今回の請求期間（開始）を取得　…月度のはじめから
                dtBillFrom = CDate6(dtBillFromPr)
            End If
        End If

        '印刷可能な期間がある場合
        '期間に含まれる請求書の無効化
        nRet = pnKillBillCheck(sCstCd, dtBillFrom, dtBillTo, dtBillToPr, sBillFooter, bCancelBillMsgOn, bCancelBillMsgDtl, bCancelBillExist, lFrmhWnd)
        If nRet = 3 Then
            rsTmp = Nothing
            Return 3
        ElseIf nRet = 4 Then
            rsTmp = Nothing
            Return 4
        End If

        '前回請求額の取得
        nRet = pnLastBillAmtGet(sCstCd, DateAdd6("d", -1, dtBillFrom), cLastBillAmt)
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            Return nRet
        End If

        '今回売上額／入金額の取得
        nRet = pnSlsPayGet(sCstCd, dtBillFrom, dtBillTo, cSlsAmt, cTaxAmt, cPayAmt, cUriCrdtAmt, cUriOthAmt, cUriTrdAmt, cKazeiAmt, cTaxFreeAmt)

        'エラー処理
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            Return nRet
        End If

        '新規請求書番号の取得
        nRet = pnNewBillNoGet(sBillNum)

        'エラー処理
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            Return nRet
        End If

        '請求情報作成（新たに採番、今回売上入金あり）
        If sBillFooter <> vbNullString Then
            sBillFooter = "" & ZZ00_Com.com_convSQL(sBillFooter) & ""
        Else
            sBillFooter = "Null"
        End If
        '/////修正 2023/08/15 河内 Ver5.00 新規帳票項目追加 S/////
        sSQL = "INSERT INTO TTB_BILLMNG (bill_no, cst_cd, bill_day, open_date, close_date, target_month, bft_billamt, sls_amt, tax_amt, pmt_amt, cre_amt, oth_amt, car_amt, tht_billamt, bill_date, print_flg, dtl_print_flg, report_flg, bill_footer, del_flg, last_update, kazei_amt, taxfree_amt) " & "VALUES('" & sBillNum & "', '" & sCstCd & "', '" & sBillDay & "', #" & Format6(dtBillFrom, "YYYY/MM/DD") & "#, #" & Format6(dtBillTo, "YYYY/MM/DD") & "#, #" & Format6(dtBillToPr, "YYYY/MM") & "#, " & CStr(cLastBillAmt) & ", " & CStr(cSlsAmt) & ", " & CStr(cTaxAmt) & ", " & CStr(cPayAmt) & ", " & CStr(cUriCrdtAmt) & ", " & CStr(cUriOthAmt) & ", " & CStr(cUriTrdAmt) & ", " & CStr(cLastBillAmt - cPayAmt + cKazeiAmt + cTaxAmt + cTaxFreeAmt) & ", #" & Format6(dtNow, "YYYY/MM/DD") & "#, 1, '" & CStr(nDtlPrint) & "', 0, " & sBillFooter & ", 0, #" & Format6(dtNow, "YYYY/MM/DD HH:MM:SS") & "#, " & CStr(cKazeiAmt) & "," & CStr(cTaxFreeAmt) & " ) "
        '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加 E/////
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp2)
        'エラー処理
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            rsTmp2 = Nothing
            Return nRet
        End If

        rsTmp2 = Nothing

        '請求発行売上入金テーブル追加
        nRet = pnPrintUriageNyukinInsert(sBillNum, sCstCd, dtBillFrom, dtBillTo)

        'エラー処理
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            Return nRet
        End If

        '請求書明細テーブル追加
        nRet = pnUriageNyukinMeisaiInsert(sBillNum)

        'エラー処理
        If nRet <> 0 Then
            rsTmp.Close()
            rsTmp = Nothing
            Return nRet
        End If

        rsTmp.Close()
        rsTmp = Nothing

    End Function

	'--------------------------------------
	'概要
	'　請求月間内の印刷完了未／済の判定
	'　　・お客様に対して、請求期間月内の売上／入金情報がすべて印刷されているかをチェック
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sCstCd               , I , お客様コード
	'　dtBillFrom           , I , 請求期間（１ヵ月）の開始日
	'　dtBillTo             , I , 請求期間（１ヵ月）の終了日
    '　bOutput              , O , Tr        ue : 印刷済
	'　                           False: 印刷未
	'　戻り値               , O , 0: 成功
	'　                           3: その他エラー
	'履歴
	'　2001/12/14     新規
	'--------------------------------------
	Public Function pnChkSelAndPayYetOutput(ByVal sCstCd As String, ByVal dtBillFrom As Date, ByVal dtBillTo As Date, ByRef bOutput As Boolean) As Short
		
		Dim nRet As Short
		Dim sSQL As String = ""
		Dim rsTmp As ADODB.RecordSet
		Dim lOccCount As Integer '期間内の売上／入金件数
		Dim lPrtCount As Integer '期間内の売上／入金の印刷済件数
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'期間内の売上／入金がすべて印刷済かをチェック
		'期間内の売上／入金数を取得
		sSQL = "SELECT COUNT(*) AS cnt FROM (" & " SELECT DISTINCT chk_no FROM TTB_TRDINFMNG WHERE cst_cd = '" & sCstCd & "' AND trd_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND spr1 = '0' " & " UNION " & " SELECT DISTINCT paymng_cd FROM TTB_PAYMNG WHERE cst_cd = '" & sCstCd & "' AND NOT bsn_cd Is Null AND pay_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND del_flg = 0 " & ") "
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
		'エラー処理
		If nRet = 3 Then
			rsTmp = Nothing
			Return 3
		End If
		If rsTmp.RecordCount > 0 Then
			lOccCount = rsTmp.Fields("cnt").Value
		Else
			lOccCount = 0
		End If
		rsTmp.Close()
		
		'期間内の売上／入金印刷数を取得
		sSQL = "SELECT COUNT(*) AS cnt FROM (" & "SELECT DISTINCT bus_code FROM TTB_BILLORDER INNER JOIN TTB_BILLMNG ON TTB_BILLORDER.bill_no = TTB_BILLMNG.bill_no " & "WHERE cst_cd = '" & sCstCd & "' AND occr_date BETWEEN #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND print_flg = '1' AND del_flg = 0 " & ") "
		'ＳＱＬ実行
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
		'エラー処理
		If nRet = 3 Then
			rsTmp = Nothing
			Return 3
		End If
		If rsTmp.RecordCount > 0 Then
			lPrtCount = rsTmp.Fields("cnt").Value
		Else
			lPrtCount = 0
		End If
		
		'期間内の売上／入金をすべて印刷していれば「済」
		If lOccCount = lPrtCount Then
			bOutput = True
		Else
			bOutput = False
		End If
		
	End Function

	'--------------------------------------
	'概要
	'　重複期間の請求の無効化
	'担当者
	'　佐藤
	'ﾊﾟﾗﾒｰﾀ
	'　sCstCd               , I , お客様コード
	'　dtBillFrom           , I , 請求期間の開始日
	'　dtBillTo             , I , 請求期間の終了日
	'　dtBillToPr           , I , 月単位の請求期間の終了日
	'　sBillFooter          , O , 無効になる請求書番号
	'  bCancelBillMsgOn     , O ,
	'　戻り値               , O , 0: 成功
	'　                           3: その他エラー
	'　                           4: キャンセル
	'履歴
	'　2001/12/14     新規
	'--------------------------------------
	Public Function pnKillBillCheck(ByRef sCstCd As String, ByRef dtBillFrom As Date, ByRef dtBillTo As Date, ByRef dtBillToPr As Date, ByRef sBillFooter As String, ByRef bCancelBillMsgOn As Boolean, ByRef bCancelBillMsgDtl As Boolean, ByRef bCancelBillExist As Boolean, ByRef lFrmhWnd As Integer) As Object
		
		Dim nRet As Short '戻り値
		Dim nRetButton As Short 'メッセージボックス戻り値
		Dim sSQL As String = "" 'SQLステートメント
		Dim sSort As String = "" 'ソート
		Dim rsCst As ADODB.RecordSet '作業用レコードセット
		Dim rsTmp As ADODB.RecordSet '作業用レコードセット
		Dim rsTmp2 As ADODB.RecordSet '作業用レコードセット
		Dim lLoopCnt As Integer
		
		'エラー初期化
		On Error Resume Next
		Err.Clear()
		
		'重複期間および、同締め月内の以降の期間に請求書がある場合は無効にする
		'無効になる請求書を取得
		sSQL = "SELECT DISTINCT bill_no FROM TTB_BILLMNG " & " WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "    AND NOT ((open_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND close_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "#) " & "     OR (open_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND close_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "#)) " & " AND del_flg = 0"
		sSort = "bill_no"
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, sSort, rsTmp)
		'エラー処理
		If nRet = 3 Then
			rsTmp = Nothing
			Return 3
		End If
		
		'請求書のフッター設定
		sBillFooter = vbNullString
		'無効になる請求書がある場合
		If rsTmp.RecordCount > 0 Then
			rsTmp.MoveFirst()
			For lLoopCnt = 1 To 7
				If rsTmp.EOF Then
					Exit For
				Else
					sBillFooter = sBillFooter & rsTmp.Fields("bill_no").Value & ","
					rsTmp.CancelUpdate()
					rsTmp.MoveNext()
				End If
			Next
			sBillFooter = VB.Left(sBillFooter, Len6(sBillFooter) - 1)
			If rsTmp.RecordCount > 7 Then
				sBillFooter = sBillFooter & ",他" & CStr(rsTmp.RecordCount - 7) & "件"
			End If
			
			'「無効になります」メッセージ
			If bCancelBillMsgOn = True Then
				If bCancelBillMsgDtl = True Then
					Call ZZ00_Com.com_showMessage("UK12Q07", lFrmhWnd, nRetButton, "(請求書番号 " & sBillFooter & ")")
				Else
					Call ZZ00_Com.com_showMessage("UK12Q07", lFrmhWnd, nRetButton, vbNullString)
				End If
				'無効になる請求書「有り」
				bCancelBillExist = True
				'キャンセル時は終了
				If nRetButton = MsgBoxResult.Cancel Then
					rsTmp.Close()
					rsTmp = Nothing
					Return 4
				End If
			End If
			
			'オブジェクト開放
			rsTmp.Close()
			rsTmp = Nothing
			
			'請求書の無効化（売上管理テーブル）
			sSQL = "UPDATE TTB_SELLMNG SET dept_all = Null, dept_date = Null " & "WHERE dept_all In " & "  (SELECT bill_no FROM TTB_BILLMNG " & "   WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "    AND NOT ((open_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND close_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "#) " & "     OR (open_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND close_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "#)) " & "    AND del_flg = 0)"
			nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
			'エラー処理
			If nRet <> 0 Then
				rsTmp = Nothing
				Return nRet
			End If
			'オブジェクト開放
			rsTmp = Nothing
			
			'請求書の無効化（請求管理テーブル）
			sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(sCstCd) & " " & "    AND NOT ((open_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "# AND close_date < #" & Format6(dtBillFrom, "YYYY/MM/DD") & "#) " & "     OR (open_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "# AND close_date > #" & Format6(dtBillTo, "YYYY/MM/DD") & "#)) " & " AND del_flg = 0"
			nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
			'エラー処理
			If nRet <> 0 Then
				rsTmp = Nothing
				Return nRet
			End If
			'オブジェクト開放
			rsTmp = Nothing
		Else
			'オブジェクト開放
			rsTmp = Nothing
		End If
	End Function

End Module
