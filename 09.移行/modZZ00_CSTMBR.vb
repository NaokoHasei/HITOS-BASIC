' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_CSTMBR

	'--------------------------------------
	'概要
	'CSTMBRファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/23 新規作成
	'--------------------------------------

	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_CSTMBRGROUPCD As Short = 4
	'会員種類コードのデータ型サイズ
	Private Const BYTELEN_CSTMBRTYPECD As Short = 4
	'会員区分コードのデータ型サイズ
	Private Const BYTELEN_CSTMBRCRDNO As Short = 20
	'カードナンバーのデータ型サイズ
	Private Const BYTELEN_CSTMBRRGTDATE As Short = 8
	'登録日のデータ型サイズ
	Private Const BYTELEN_CSTMBRLMT As Short = 8
	'有効期限のデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private cnt As Integer '表示順番を格納する
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_CSTMBRST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cst_cd As String 'お客様コード
		Public ik_cst_mbrgroupcd As String '会員種類コード
		Public ik_cst_mbrtypecd As String '会員区分コード
		Public ik_cst_mbrcrdno As String 'カードナンバー
		Public ik_cst_mbrrgtdate As String '登録日
		Public ik_cst_mbrlmt As String '有効期限
		Public ik_del_flg As String '削除フラグ
	End Structure

	Private CSTMBR_struct As modZZ00_CSTMBR.IKO_CSTMBRST 'CSTMBRST型の変数宣言

	'--------------------------------------
	'概要
	'CSTMBR.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/24 新規作成
	'--------------------------------------
	
	Public Function iko_Cstmbr() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getCstmbr As Short 'getCstmbr関数のチェック
		Dim chkErr_chkCstmbr As Short 'chkCstmbr関数のチェック
		Dim chkErr_rgsCstmbr As Short 'rgsCstmbr関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim strSQL As String = ""
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ
		
		'表示順番の初期化
		cnt = 100 '改採番により変更
		
		'CSTMBR.csvファイルがない時は呼び出し元に戻る
		If strCsvCSTMBR = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount

		'CSTMBR.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvCSTMBR, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvCSTMBR
		
		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()

		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvCSTMBR, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_CSTMBRST型変数にデータを格納する
			chkErr_getCstmbr = getCstmbr(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getCstmbr <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkCstmbr = chkCstmbr(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkCstmbr <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsCstmbr = rgsCstmbr(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsCstmbr <> 0 Then
						Exit Function
					End If
					If intAdoChkflg = OK Then
						'重複エラーなどのADOエラーがでなければ、正常終了件数に1を加える
						lngOKRecordCount += 1
					End If
				End If
			End If
			
		Loop 'ループ終了  **********************************************************

		Dim rst As ADODB.RecordSet = New ADODB.RecordSet() 'レコードセットオブジェクト
		
		Dim BefDATA As String = "" '前レコードのお客様コード
		Dim NowDATA As String = "" '現在のレコードのお客様コード
		Dim WK_CNT As Integer '通番カウンタ
		
		'Recordsetオブジェクトのインスタンスを作成
		
		strSQL = "SELECT * From TTB_CSTMBR ORDER BY cst_cd ASC,cst_mbrgroupcd ASC, dsp_num ASC"
		'With rst
		'	'お客様コード／表示順番で昇順にソート
		'	.Source = "SELECT * From TTB_CSTMBR ORDER BY cst_cd ASC,cst_mbrgroupcd ASC, dsp_num ASC"
		'	'接続データベース
		'	.ActiveConnection = cnn.ConnectionString
		'	'カーソルタイプ
		'	.CursorType = ADODB.CursorTypeEnum.adOpenKeyset
		'	'ロックタイプ
		'	.LockType = ADODB.LockTypeEnum.adLockOptimistic
		'	'レコードセットの取得
		'	.Open()
		'End With
		With rst
			.CursorLocation = ADODB.CursorLocationEnum.adUseClient
			.Open(strSQL, cnn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, ADODB.CommandTypeEnum.adCmdText)
		End With

		'エラーチェック
		If Err.Number <> 0 Then
			iko_Cstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			rst = Nothing 'ｵﾌﾞｼﾞｪｸﾄの解放
			Exit Function
		End If

		'初期値設定
		WK_CNT = 1

		'表示順の更新処理
		Do Until rst.EOF = True

			rst.Fields("dsp_num").Value = WK_CNT '表示順番の代入
			rst.Update() '更新処理

			If IsNull6(rst.Fields("cst_cd").Value) Then
				BefDATA = ""
			Else
				BefDATA = rst.Fields("cst_cd").Value '前レコードのお客様コードの取得
			End If
			rst.MoveNext() '次のレコードへ

			If rst.EOF <> True Then
				If BefDATA = rst.Fields("cst_cd").Value Then
					WK_CNT += 1
				Else
					WK_CNT = 1
				End If
			End If

		Loop

		'オブジェクトの解放
		rst.Close()
		rst = Nothing

		'実行時エラーのチェック
		If Err.Number <> 0 Then
			iko_Cstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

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
			iko_Cstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Cstmbr = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CSTMBR_struct型の各メンバにＣＳＶファイルのレコードを読み込む
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I ,ファイル番号
	'ErrFileNo    , I ,エラーファイル番号
	'chkFlg       , O ,項目数チェック結果を格納するフラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------

	Private Function getCstmbr(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		Dim strRecData As String = "" 'ＣＳＶファイルの１レコードを格納する
		Dim strRec() As String 'データを格納する配列

		'ＣＳＶファイルのレコードを一行ずつ文字列変数に格納する
		strRecData = FileLineInput6(FileNo)

		'エラー処理
		If Err.Number <> 0 Then
			getCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)

		'レコードの読み込み処理
		CSTMBR_struct.ik_record_id = strRec(0)
		CSTMBR_struct.ik_cst_cd = strRec(1)
		CSTMBR_struct.ik_cst_mbrgroupcd = strRec(2)
		CSTMBR_struct.ik_cst_mbrtypecd = strRec(3)
		CSTMBR_struct.ik_cst_mbrcrdno = strRec(4)
		CSTMBR_struct.ik_cst_mbrrgtdate = strRec(5)
		CSTMBR_struct.ik_cst_mbrlmt = strRec(6)
		CSTMBR_struct.ik_del_flg = strRec(7)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()

		'項目数チェック：ＣＳＶファイルのレコードの項目数が８以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 7 Then
			intRtn = outErrCstmbr(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'エラー処理
		If Err.Number <> 0 Then
			getCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getCstmbr = SUCCESS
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
	'　　　　　　2001/08/24 新規作成
	'--------------------------------------

	Private Function outErrCstmbr(ByRef FileNo As Integer, ByRef ErrComment As String) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'エラーファイルに出力
		FilePrintLine6(FileNo, CSTMBR_struct.ik_record_id & "," & CSTMBR_struct.ik_cst_cd & "," & CSTMBR_struct.ik_cst_mbrgroupcd & "," & CSTMBR_struct.ik_cst_mbrtypecd & "," & CSTMBR_struct.ik_cst_mbrcrdno & "," & CSTMBR_struct.ik_cst_mbrrgtdate & "," & CSTMBR_struct.ik_cst_mbrlmt & "," & CSTMBR_struct.ik_del_flg & ErrComment) 'エラー内容

		'エラー処理
		If Err.Number <> 0 Then
			outErrCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		lngErrRecordCount += 1

		'エラー処理
		If Err.Number <> 0 Then
			outErrCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrCstmbr = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CSTMBR_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイルオープン時に取得したファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------

	Private Function chkCstmbr(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim chkErr_outErrCstmbr As Short 'outErrCstmbr関数のチェック
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		Dim intHanZenChk(7) As Short '半角全角チェックの結果を格納
		Dim NumChk(5) As Boolean 'ニューメリックチェックの結果を格納

		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkCstmbr = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_mbrgroupcd, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_mbrtypecd, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_mbrcrdno, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_mbrrgtdate, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_cst_mbrlmt, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(CSTMBR_struct.ik_del_flg, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF

			chkErr_outErrCstmbr = outErrCstmbr(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrCstmbr <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_mbrgroupcd) > BYTELEN_CSTMBRGROUPCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_mbrtypecd) > BYTELEN_CSTMBRTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_mbrcrdno) > BYTELEN_CSTMBRCRDNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_mbrrgtdate) > BYTELEN_CSTMBRRGTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_cst_mbrlmt) > BYTELEN_CSTMBRLMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTMBR_struct.ik_del_flg) > BYTELEN_DELFLG Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF

			chkErr_outErrCstmbr = outErrCstmbr(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrCstmbr <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'入力データの属性チェック
		intRtn = com_chkNumeric(CSTMBR_struct.ik_cst_mbrgroupcd, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(CSTMBR_struct.ik_cst_mbrtypecd, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(CSTMBR_struct.ik_cst_mbrrgtdate, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(CSTMBR_struct.ik_cst_mbrlmt, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(CSTMBR_struct.ik_del_flg, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF

			chkErr_outErrCstmbr = outErrCstmbr(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrCstmbr <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'各チェックが正常ならOKを返す
		chkFlg = OK

		'エラー処理
		If Err.Number <> 0 Then
			chkCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkCstmbr = SUCCESS
		End If

		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのTTB_CSTMBRテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイルオープン時に取得したファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------

	Private Function rgsCstmbr(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrCstmbr As Short 'outErrCstmbr関数のチェック
		Dim chk As String = "" 'キー重複エラーのコメント
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim strField(8) As String '空白チェック後の値を格納する

		'空白があればNULLに変換する
		If CSTMBR_struct.ik_cst_cd <> "" Then
			strField(1) = "'0" & com_ik_convSQL(CSTMBR_struct.ik_cst_cd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If CSTMBR_struct.ik_cst_mbrgroupcd <> "" Then
			strField(2) = CSTMBR_struct.ik_cst_mbrgroupcd
		Else
			strField(2) = "NULL"
		End If

		If CSTMBR_struct.ik_cst_mbrtypecd <> "" Then
			strField(3) = CSTMBR_struct.ik_cst_mbrtypecd
		Else
			strField(3) = "NULL"
		End If

		If CSTMBR_struct.ik_cst_mbrcrdno <> "" Then
			strField(4) = "'" & com_ik_convSQL(CSTMBR_struct.ik_cst_mbrcrdno) & "'"
		Else
			strField(4) = "NULL"
		End If

		If CSTMBR_struct.ik_cst_mbrrgtdate <> "" Then
			strField(5) = "#" & Mid(CSTMBR_struct.ik_cst_mbrrgtdate, 1, 4) & "/" & Mid(CSTMBR_struct.ik_cst_mbrrgtdate, 5, 2) & "/" & Mid(CSTMBR_struct.ik_cst_mbrrgtdate, 7, 2) & "#"
		Else
			strField(5) = "NULL"
		End If

		If CSTMBR_struct.ik_cst_mbrlmt <> "" Then
			strField(6) = "#" & Mid(CSTMBR_struct.ik_cst_mbrlmt, 1, 4) & "/" & Mid(CSTMBR_struct.ik_cst_mbrlmt, 5, 2) & "/" & Mid(CSTMBR_struct.ik_cst_mbrlmt, 7, 2) & "#"
		Else
			strField(6) = "NULL"
		End If

		'表示順番を格納
		strField(7) = cnt
		cnt += 1

		If CSTMBR_struct.ik_del_flg <> "" Then
			strField(8) = "'" & CSTMBR_struct.ik_del_flg & "'"
		Else
			strField(8) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO TTB_CSTMBR" & "(cst_cd,cst_mbrgroupcd,cst_mbrtypecd,cst_mbrcrdno,cst_mbrrgtdate,cst_mbrlmt,dsp_num,del_flg) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & ")"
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
				chkErr_outErrCstmbr = outErrCstmbr(FileNo, chk)
				If chkErr_outErrCstmbr <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラーが出たら処理を抜け出す
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrCstmbr = outErrCstmbr(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrCstmbr <> SUCCESS Then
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
			rgsCstmbr = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsCstmbr = SUCCESS
		End If

		Err.Clear()

	End Function

End Module
