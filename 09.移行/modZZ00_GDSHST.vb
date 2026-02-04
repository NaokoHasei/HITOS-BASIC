' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_GDSHST

	'--------------------------------------
	'概要
	'GDSHSTファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/27 新規作成
	'--------------------------------------

	Private Const BYTELEN_GDSHSTCD As Short = 10
	'車両履歴番号のデータ型サイズ
	Private Const BYTELEN_GDSFRMHED As Short = 20
	'フレームナンバーHEADのデータ型サイズ
	Private Const BYTELEN_GDSFRMNO As Short = 20
	'フレームナンバーのデータ型サイズ
	Private Const BYTELEN_GDSHSTDATE As Short = 8
	'履歴年月日のデータ型サイズ
	Private Const BYTELEN_GDSMDLTYPENM As Short = 62
	'商品機種タイプ名のデータ型サイズ
	Private Const BYTELEN_GDSMILARGE As Short = 6
	'走行距離のデータ型サイズ
	Private Const BYTELEN_GDSHSTTYPE As Short = 16
	'履歴区分内容のデータ型サイズ
	Private Const BYTELEN_GDSHST As Short = 60
	'履歴内容のデータ型サイズ
	Private Const BYTELEN_BSNCD As Short = 10
	'ご商談番号のデータ型サイズ
	Private Const BYTELEN_BSNSTATCD As Short = 2
	'商談ステータスコードのデータ型サイズ
	Private Const BYTELEN_HSTRGTTYPECD As Short = 1
	'履歴区分コードのデータ型サイズ
	Private Const BYTELEN_CNTRGTTYPECD As Short = 1
	'登録区分コードのデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_GDSHSTST
	
		Public ik_record_id As String 'レコード識別
		Public ik_gds_hstcd As String '車両履歴番号
		Public ik_gds_frmhed As String 'フレームナンバーHEAD
		Public ik_gds_frmno As String 'フレームナンバー
		Public ik_gds_hstdate As String '履歴年月日
		Public ik_gds_mdltypenm As String '商品機種タイプ名
		Public ik_gds_milarge As String '走行距離
		Public ik_gds_hsttype As String '履歴区分内容
		Public ik_gds_hst As String '履歴内容
		Public ik_bsn_cd As String 'ご商談番号
		Public ik_bsn_statcd As String '商談ステータスコード
		Public ik_hstrgt_typecd As String '履歴区分コード
		Public ik_cntrgt_typecd As String '登録区分コード
		Public ik_del_flg As String '削除フラグ
		Public ik_last_update As String '最終更新日時
	End Structure

	Private GDSHST_struct As modZZ00_GDSHST.IKO_GDSHSTST 'GDSHSTST型の変数宣言

	'--------------------------------------
	'概要
	'GDSHST.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Public Function iko_Gdshst() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getGdshst As Short 'getGdshst関数のチェック
		Dim chkErr_chkGdshst As Short 'chkGdshst関数のチェック
		Dim chkErr_rgsGdshst As Short 'rgsGdshst関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ

		'GDSHST.csvファイルがない時は呼び出し元に戻る
		If strCsvGDSHST = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount

		'GDSHST.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvGDSHST, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvGDSHST

		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()
		
		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvGDSHST, lngErrFileNo, strErrFileNm)
		If chkErr_opnErrFile <> 0 Then
			Exit Function
		End If

		'ＣＳＶファイルのヘッダー部のデータをIKO_HEADER型変数に格納する
		chkErr_CsvHeader = com_CsvHeader(lngCsvFileNo, lngErrFileNo, intHeaderChkFlg)
		If intHeaderChkFlg = OFF Then 'ヘッダー部のファイル識別番号が違い、または項目数が違うときは処理が次のファイルに移る
			Exit Function
		End If
		
		If chkErr_CsvHeader <> 0 Then
			Exit Function
		End If

		'フォームの処理件数の分母に抽出データ総件数を表示する
		frmIKO.Label1(9).Caption = CInt(header_struct.ik_output_all)

		'データ部のチェックとHITOSへの格納処理のループ　****************************
		Do Until EOF6(lngCsvFileNo)
			
			'ＣＳＶファイルからIKO_GDSHSTST型変数にデータを格納する
			chkErr_getGdshst = getGdshst(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getGdshst <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkGdshst = chkGdshst(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkGdshst <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsGdshst = rgsGdshst(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsGdshst <> 0 Then
						Exit Function
					End If
					If intAdoChkflg = OK Then
						'重複エラーなどのADOエラーがでなければ、正常終了件数に1を加える
						lngOKRecordCount += 1
					End If
				End If
			End If
			
		Loop 'ループ終了  **********************************************************
		
		'エラーファイルをクローズする
		chkErr_com_cloFile = com_cloFile(lngErrFileNo)
		If chkErr_com_cloFile <> 0 Then
			Exit Function
		End If
		
		'エラーファイルの先頭行にヘッダ部を付加する
		chkErr_com_ReErrFile = com_ReErrFile(lngErrRecordCount, strErrFileNm)
		If chkErr_com_ReErrFile <> 0 Then
			Exit Function
		End If
		
		'ＣＳＶファイルをクローズする
		chkErr_com_cloFile = com_cloFile(lngCsvFileNo)
		If chkErr_com_cloFile <> 0 Then
			Exit Function
		End If

		'エラーメッセージが存在した場合、異常件数をメッセージに表示する
		If lngErrRecordCount <> 0 Then
			str = lngErrRecordCount & "件のレコードに異常がありました。"
			intRtn = MsgBox6(str, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
		End If
		
		'ファイルヘッダの抽出総件数と処理件数が一致するかの判断
		If header_struct.ik_output_all <> lngRecordCount Then
			'一致しなかったらメッセージを表示する
			str = "ファイルヘッダの抽出データ総件数と処理件数が一致しません。" & ControlChars.Cr & "ファイルの内容を確認して下さい。" & ControlChars.Cr & ControlChars.Cr & "抽出データ総件数  ： " & CInt(header_struct.ik_output_all) & "件" & ControlChars.Cr & "データ処理件数     ： " & lngRecordCount & "件"
			intRtn = MsgBox6(str, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
		End If
		
		'エラーレコードが存在するかの判断
		If lngErrRecordCount = 0 Then
			'エラーファイルを削除する
			Kill(strErrFileNm)
		End If

		'エラー処理
		If Err.Number <> 0 Then
			iko_Gdshst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Gdshst = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'GDSHST_struct型の各メンバにＣＳＶファイルのレコードを読み込む
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I ,ファイル番号
	'ErrFileNo    , I ,エラーファイル番号
	'chkFlg       , O ,項目数チェック結果を格納するフラグ
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function getGdshst(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim strRecData As String = "" 'ＣＳＶファイルの１レコードを格納する
		Dim strRec() As String 'データを格納する配列
		
		'ＣＳＶファイルのレコードを一行ずつ文字列変数に格納する
		strRecData = FileLineInput6(FileNo)
		
		'エラー処理
		If Err.Number <> 0 Then
			getGdshst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)
		
		'レコードの読み込み処理
		GDSHST_struct.ik_record_id = strRec(0)
		GDSHST_struct.ik_gds_hstcd = strRec(1)
		GDSHST_struct.ik_gds_frmhed = strRec(2)
		GDSHST_struct.ik_gds_frmno = strRec(3)
		GDSHST_struct.ik_gds_hstdate = strRec(4)
		GDSHST_struct.ik_gds_mdltypenm = strRec(5)
		GDSHST_struct.ik_gds_milarge = strRec(6)
		GDSHST_struct.ik_gds_hsttype = strRec(7)
		GDSHST_struct.ik_gds_hst = strRec(8)
		GDSHST_struct.ik_bsn_cd = strRec(9)
		GDSHST_struct.ik_bsn_statcd = strRec(10)
		GDSHST_struct.ik_hstrgt_typecd = strRec(11)
		GDSHST_struct.ik_cntrgt_typecd = strRec(12)
		GDSHST_struct.ik_del_flg = strRec(13)
		GDSHST_struct.ik_last_update = strRec(14)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()
		
		'項目数チェック：ＣＳＶファイルのレコードの項目数が１５以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 14 Then
			intRtn = outErrGdshst(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			getGdshst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getGdshst = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'ＣＳＶファイルにエラーがあるとき該当レコードおよびエラー内容をエラーファイルに出力する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ErrComment   , I , エラーファイルに出力するコメント
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function outErrGdshst(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, GDSHST_struct.ik_record_id & "," & GDSHST_struct.ik_gds_hstcd & "," & GDSHST_struct.ik_gds_frmhed & "," & GDSHST_struct.ik_gds_frmno & "," & GDSHST_struct.ik_gds_hstdate & "," & GDSHST_struct.ik_gds_mdltypenm & "," & GDSHST_struct.ik_gds_milarge & "," & GDSHST_struct.ik_gds_hsttype & "," & GDSHST_struct.ik_gds_hst & "," & GDSHST_struct.ik_bsn_cd & "," & GDSHST_struct.ik_bsn_statcd & "," & GDSHST_struct.ik_hstrgt_typecd & "," & GDSHST_struct.ik_cntrgt_typecd & "," & GDSHST_struct.ik_del_flg & "," & GDSHST_struct.ik_last_update & ErrComment) 'エラー内容
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrGdshst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrGdshst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrGdshst = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'GDSHST_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function chkGdshst(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrGdshst As Short 'outErrGdshst関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(10) As Short '半角全角チェックの結果を格納
		Dim NumChk(6) As Boolean 'ニューメリックチェックの結果を格納
		
		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkGdshst = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If
		
		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(GDSHST_struct.ik_gds_hstcd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_gds_frmhed, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_gds_frmno, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_gds_hstdate, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_gds_milarge, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_bsn_cd, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSHST_struct.ik_bsn_statcd, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_hstrgt_typecd, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_cntrgt_typecd, intHanZenChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(GDSHST_struct.ik_del_flg, intHanZenChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Or intHanZenChk(9) <> HANKAKU Or intHanZenChk(10) <> HANKAKU Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrGdshst = outErrGdshst(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrGdshst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_hstcd) > BYTELEN_GDSHSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_frmhed) > BYTELEN_GDSFRMHED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_frmno) > BYTELEN_GDSFRMNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_hstdate) > BYTELEN_GDSHSTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_mdltypenm) > BYTELEN_GDSMDLTYPENM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_milarge) > BYTELEN_GDSMILARGE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_hsttype) > BYTELEN_GDSHSTTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_gds_hst) > BYTELEN_GDSHST Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_bsn_cd) > BYTELEN_BSNCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_bsn_statcd) > BYTELEN_BSNSTATCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_hstrgt_typecd) > BYTELEN_HSTRGTTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_cntrgt_typecd) > BYTELEN_CNTRGTTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSHST_struct.ik_del_flg) > BYTELEN_DELFLG Then 
		
		'チェックが異常であればOFFを返す
		chkFlg = OFF
		
		chkErr_outErrGdshst = outErrGdshst(FileNo, "---レコード長に誤りのあるデータがあります")
		If chkErr_outErrGdshst <> SUCCESS Then
			Return FAILURE
		End If
		Return SUCCESS
	End If

	'入力データの属性チェック
	intRtn = com_chkNumeric(GDSHST_struct.ik_gds_hstdate, NumChk(1))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	intRtn = com_chkNumeric(GDSHST_struct.ik_gds_milarge, NumChk(2))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	intRtn = com_chkNumeric(GDSHST_struct.ik_bsn_statcd, NumChk(3))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	intRtn = com_chkNumeric(GDSHST_struct.ik_hstrgt_typecd, NumChk(4))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	intRtn = com_chkNumeric(GDSHST_struct.ik_cntrgt_typecd, NumChk(5))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	intRtn = com_chkNumeric(GDSHST_struct.ik_del_flg, NumChk(6))
	If intRtn <> SUCCESS Then
		Exit Function
	End If
	
	If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Then
		
		'チェックが異常であればOFFを返す
		chkFlg = OFF
		
		chkErr_outErrGdshst = outErrGdshst(FileNo, "---数値項目に誤りのあるデータがあります")
		If chkErr_outErrGdshst <> 0 Then
			Return FAILURE
		End If
		Return SUCCESS
	End If
	
	'///// 2002/06/24 故障対応-S /////
	'正常値の戻し忘れ対応
	'各チェックが正常ならOKを返す
	chkFlg = OK
	'///// 2002/06/24 故障対応-E /////
	
	'エラー処理
	If Err.Number <> 0 Then
		chkGdshst = FAILURE
		strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
		intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
		Exit Function
	Else
		chkGdshst = SUCCESS
	End If
	
	Err.Clear()
End Function

'--------------------------------------
'概要
'データをHITOSのHTB_GDSHSTテーブルに格納する
'担当者
'石田
'ﾊﾟﾗﾒｰﾀ
'FileNo       , I , ファイルオープン時に取得したファイル番号
'ChkFlg       , O , チェック結果の判定フラグ
'返り値　　　　, I , 処理結果(0:正常、1:異常)
'履歴
'　　　　　　2001/08/27 新規作成
'--------------------------------------

Private Function rgsGdshst(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
	
	Err.Clear()
	On Error Resume Next
	
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrGdshst As Short 'outErrGdshst関数のチェック
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim chk As String = "" 'メッセージ格納
		Dim strField(13) As String '空白チェック後の値を格納

		'空白があればNULLに変換する
		If GDSHST_struct.ik_gds_hstcd <> "" Then
			strField(1) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_hstcd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If GDSHST_struct.ik_gds_frmhed <> "" Then
			strField(2) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_frmhed) & "'"
		Else
			strField(2) = "NULL"
		End If

		If GDSHST_struct.ik_gds_frmno <> "" Then
			strField(3) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_frmno) & "'"
		Else
			strField(3) = "NULL"
		End If

		If GDSHST_struct.ik_gds_hstdate <> "" Then
			strField(4) = "#" & Mid(GDSHST_struct.ik_gds_hstdate, 1, 4) & "/" & Mid(GDSHST_struct.ik_gds_hstdate, 5, 2) & "/" & Mid(GDSHST_struct.ik_gds_hstdate, 7, 2) & "#"
		Else
			strField(4) = "NULL"
		End If

		If GDSHST_struct.ik_gds_mdltypenm <> "" Then
			strField(5) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_mdltypenm) & "'"
		Else
			strField(5) = "NULL"
		End If

		If GDSHST_struct.ik_gds_milarge <> "" Then
			strField(6) = GDSHST_struct.ik_gds_milarge
		Else
			strField(6) = "NULL"
		End If

		If GDSHST_struct.ik_gds_hsttype <> "" Then
			strField(7) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_hsttype) & "'"
		Else
			strField(7) = "NULL"
		End If

		If GDSHST_struct.ik_gds_hst <> "" Then
			strField(8) = "'" & com_ik_convSQL(GDSHST_struct.ik_gds_hst) & "'"
		Else
			strField(8) = "NULL"
		End If

		If GDSHST_struct.ik_bsn_cd <> "" Then
			strField(9) = "'" & com_ik_convSQL(GDSHST_struct.ik_bsn_cd) & "'"
		Else
			strField(9) = "NULL"
		End If

		If GDSHST_struct.ik_bsn_statcd <> "" Then
			strField(10) = "'" & GDSHST_struct.ik_bsn_statcd & "'"
		Else
			strField(10) = "NULL"
		End If

		If GDSHST_struct.ik_hstrgt_typecd <> "" Then
			strField(11) = "'" & GDSHST_struct.ik_hstrgt_typecd & "'"
		Else
			strField(11) = "NULL"
		End If

		If GDSHST_struct.ik_cntrgt_typecd <> "" Then
			strField(12) = "'" & GDSHST_struct.ik_cntrgt_typecd & "'"
		Else
			strField(12) = "NULL"
		End If

		If GDSHST_struct.ik_del_flg <> "" Then
			strField(13) = "'" & GDSHST_struct.ik_del_flg & "'"
		Else
			strField(13) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO HTB_GDSHST" & "(gds_hstcd,gds_frmhed,gds_frmno,gds_hstdate,gds_mdltypenm,gds_milarge,gds_hsttype," & "gds_hst,bsn_cd,bsn_statcd,hstrgt_typecd,cntrgt_typecd,del_flg,last_update) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
		'///// 2002/02/21 修正-E /////

		cmd.ActiveConnection = cnn

		'Commandオブジェクトのパラメータの設定
		cmd.CommandText = strSql
		cmd.CommandType = ADODB.CommandTypeEnum.adCmdText
	
	'ＳＱＬ文の実行
	cmd.Execute()
	
	'Commandオブジェクトの解放
	cmd = Nothing
	
	'ADOエラー処理
	If cnn.Errors.Count <> 0 Then 'Errorsコレクション内のオブジェクトが０ではない時
		'相関チェックのエラー処理
		If cnn.Errors(0).SQLState = 3201 Then
			chk = ("---親テーブルにリレーションシップが設定されたレコードがありません")
			'エラーファイルに出力する
			chkErr_outErrGdshst = outErrGdshst(FileNo, chk)
			If chkErr_outErrGdshst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		'キー重複エラーが出たときの処理
		If cnn.Errors(0).SQLState = 3022 Then
			chk = ("---キー重複のレコードです")
			'エラーファイルに出力する
			chkErr_outErrGdshst = outErrGdshst(FileNo, chk)
			If chkErr_outErrGdshst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		Else
			'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
			chkErr_outErrGdshst = outErrGdshst(FileNo, "---" & cnn.Errors(0).Description)
			If chkErr_outErrGdshst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
			'キー重複エラー以外のADOエラーが出ても処理を抜け出す
		End If
	End If
	
	'ADOエラーが出なければOKを返す
	chkFlg = OK
	
	'エラー処理
	If Err.Number <> 0 Then
		rgsGdshst = FAILURE
		strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
		intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
		Exit Function
	Else
		rgsGdshst = SUCCESS
	End If
	
	Err.Clear()
	
End Function

End Module
