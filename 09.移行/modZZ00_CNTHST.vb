' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_CNTHST

	'--------------------------------------
	'概要
	'CNTHSTファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/27 新規作成
	'--------------------------------------

	Private Const BYTELEN_CNTHSTCD As Short = 10
	'接触履歴番号のデータ型サイズ
	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_CSTCNTDATE As Short = 8
	'接触年月日のデータ型サイズ
	Private Const BYTELEN_CNTCAUSECD As Short = 4
	'接触事由コードのデータ型サイズ
	Private Const BYTELEN_CNTCAUSE As Short = 60
	'接触内容のデータ型サイズ
	Private Const BYTELEN_BSNCD As Short = 10
	'ご商談番号のデータ型サイズ
	Private Const BYTELEN_BSNSTATCD As Short = 2
	'商談ステータスコードのデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ
	Private Const BYTELEN_CNTRGTTYPECD As Short = 1
	'登録区分のデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_CNTHSTST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cnthst_cd As String '接触履歴番号
		Public ik_cst_cd As String 'お客様コード
		Public ik_cst_cntdate As String '接触年月日
		Public ik_cntcause_cd As String '接触事由コード
		Public ik_cntcause As String '接触内容
		Public ik_bsn_cd As String 'ご商談番号
		Public ik_bsn_statcd As String '商談ステータスコード
		Public ik_del_flg As String '削除フラグ
		Public ik_cntrgt_typecd As String '登録区分コード
		Public ik_last_update As String '最終更新日時
	End Structure

	Private CNTHST_struct As modZZ00_CNTHST.IKO_CNTHSTST 'CNTHSTST型の変数宣言

	'--------------------------------------
	'概要
	'CNTHST.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Public Function iko_Cnthst() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getCnthst As Short 'getCnthst関数のチェック
		Dim chkErr_chkCnthst As Short 'chkCnthst関数のチェック
		Dim chkErr_rgsCnthst As Short 'rgsCnthst関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージ表示用
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ

		'CNTHST.csvファイルがない時は呼び出し元に戻る
		If strCsvCNTHST = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount

		'CNTHST.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvCNTHST, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvCNTHST
		
		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()

		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvCNTHST, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_CNTHSTST型変数にデータを格納する
			chkErr_getCnthst = getCnthst(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getCnthst <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkCnthst = chkCnthst(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkCnthst <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsCnthst = rgsCnthst(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsCnthst <> 0 Then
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
			iko_Cnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Cnthst = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'CNTHST_struct型の各メンバにＣＳＶファイルのレコードを読み込む
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I ,ファイル番号
	'ErrFileNo    , I ,エラーファイル番号
	'chkFlg       , O ,項目数チェック結果を格納するフラグ
	'返り値　　　　, O ,処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function getCnthst(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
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
			getCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)
		
		'レコードの読み込み処理
		CNTHST_struct.ik_record_id = strRec(0)
		CNTHST_struct.ik_cnthst_cd = strRec(1)
		CNTHST_struct.ik_cst_cd = strRec(2)
		CNTHST_struct.ik_cst_cntdate = strRec(3)
		CNTHST_struct.ik_cntcause_cd = strRec(4)
		CNTHST_struct.ik_cntcause = strRec(5)
		CNTHST_struct.ik_bsn_cd = strRec(6)
		CNTHST_struct.ik_bsn_statcd = strRec(7)
		CNTHST_struct.ik_del_flg = strRec(8)
		CNTHST_struct.ik_cntrgt_typecd = strRec(9)
		CNTHST_struct.ik_last_update = strRec(10)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()
		
		'項目数チェック：ＣＳＶファイルのレコードの項目数が１１以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 10 Then
			intRtn = outErrCnthst(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			getCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getCnthst = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'ＣＳＶファイルにエラーがあるとき該当レコードおよびエラー内容をエラーファイルに出力する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイルオープン時に取得したファイル番号
	'ErrComment   , I , エラーファイルに出力するコメント
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function outErrCnthst(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, CNTHST_struct.ik_record_id & "," & CNTHST_struct.ik_cnthst_cd & "," & CNTHST_struct.ik_cst_cd & "," & CNTHST_struct.ik_cst_cntdate & "," & CNTHST_struct.ik_cntcause_cd & "," & CNTHST_struct.ik_cntcause & "," & CNTHST_struct.ik_bsn_cd & "," & CNTHST_struct.ik_bsn_statcd & "," & CNTHST_struct.ik_del_flg & "," & CNTHST_struct.ik_cntrgt_typecd & "," & CNTHST_struct.ik_last_update & ErrComment) 'エラー内容
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrCnthst = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CNTHST_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function chkCnthst(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrCnthst As Short 'outErrCnthst関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(9) As Short '半角全角チェックの結果を格納
		Dim NumChk(6) As Boolean 'ニューメリックチェックの結果を格納
		
		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkCnthst = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(CNTHST_struct.ik_cnthst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_cst_cd, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_cst_cntdate, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_cntcause_cd, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_bsn_cd, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_bsn_statcd, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_del_flg, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CNTHST_struct.ik_cntrgt_typecd, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCnthst = outErrCnthst(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrCnthst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cnthst_cd) > BYTELEN_CNTHSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cst_cntdate) > BYTELEN_CSTCNTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cntcause_cd) > BYTELEN_CNTCAUSECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cntcause) > BYTELEN_CNTCAUSE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_bsn_cd) > BYTELEN_BSNCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_bsn_statcd) > BYTELEN_BSNSTATCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_del_flg) > BYTELEN_DELFLG Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CNTHST_struct.ik_cntrgt_typecd) > BYTELEN_CNTRGTTYPECD Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCnthst = outErrCnthst(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrCnthst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'入力データの属性チェック
		intRtn = com_chkNumeric(CNTHST_struct.ik_cnthst_cd, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CNTHST_struct.ik_cst_cntdate, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CNTHST_struct.ik_cntcause_cd, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CNTHST_struct.ik_bsn_statcd, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CNTHST_struct.ik_del_flg, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CNTHST_struct.ik_cntrgt_typecd, NumChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCnthst = outErrCnthst(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrCnthst <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'各チェックが正常ならOKを返す
		chkFlg = OK
		
		'エラー処理
		If Err.Number <> 0 Then
			chkCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkCnthst = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのHTB_CNTHSTテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function rgsCnthst(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrCnthst As Short 'outErrCnthst関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim chk As String = "" 'メッセージを格納
		Dim strField(9) As String '空白チェック後の値をチェック
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'空白があればNULLに変換する
		If CNTHST_struct.ik_cnthst_cd <> "" Then
			strField(1) = "'" & CNTHST_struct.ik_cnthst_cd & "'"
		Else
			strField(1) = "NULL"
		End If
		
		If CNTHST_struct.ik_cst_cd <> "" Then
			strField(2) = "'0" & com_ik_convSQL(CNTHST_struct.ik_cst_cd) & "'"
		Else
			strField(2) = "NULL"
		End If
		
		If CNTHST_struct.ik_cst_cntdate <> "" Then
			strField(3) = "#" & Mid(CNTHST_struct.ik_cst_cntdate, 1, 4) & "/" & Mid(CNTHST_struct.ik_cst_cntdate, 5, 2) & "/" & Mid(CNTHST_struct.ik_cst_cntdate, 7, 2) & "#"
		Else
			strField(3) = "NULL"
		End If
		
		If CNTHST_struct.ik_cntcause_cd <> "" Then
			strField(4) = CNTHST_struct.ik_cntcause_cd
		Else
			strField(4) = "NULL"
		End If
		
		If CNTHST_struct.ik_cntcause <> "" Then
			strField(5) = "'" & com_ik_convSQL(CNTHST_struct.ik_cntcause) & "'"
		Else
			strField(5) = "NULL"
		End If
		
		If CNTHST_struct.ik_bsn_cd <> "" Then
			strField(6) = "'" & com_ik_convSQL(CNTHST_struct.ik_bsn_cd) & "'"
		Else
			strField(6) = "NULL"
		End If
		
		If CNTHST_struct.ik_bsn_statcd <> "" Then
			strField(7) = "'" & CNTHST_struct.ik_bsn_statcd & "'"
		Else
			strField(7) = "NULL"
		End If
		
		If CNTHST_struct.ik_del_flg <> "" Then
			strField(8) = "'" & CNTHST_struct.ik_del_flg & "'"
		Else
			strField(8) = "NULL"
		End If
		
		If CNTHST_struct.ik_cntrgt_typecd <> "" Then
			strField(9) = "'" & CNTHST_struct.ik_cntrgt_typecd & "'"
		Else
			strField(9) = "NULL"
		End If
		
		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO HTB_CNTHST" & "(cnthst_cd,cst_cd,cst_cntdate,cntcause_cd,cntcause,bsn_cd,bsn_statcd,del_flg,cntrgt_typecd,last_update) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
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
			
			'キー重複エラーが出たときの処理
			If cnn.Errors(0).SQLState = 3022 Then
				chk = ("---キー重複のレコードです")
				chkErr_outErrCnthst = outErrCnthst(FileNo, chk)
				If chkErr_outErrCnthst <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラーが出たら処理を抜け出す
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrCnthst = outErrCnthst(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrCnthst <> SUCCESS Then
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
			rgsCnthst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsCnthst = SUCCESS
		End If

		Err.Clear()
		
	End Function

End Module
