' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_CSTPSN

	'--------------------------------------
	'概要
	'CSTPSNファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/27 新規作成
	'--------------------------------------

	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_CSTSDCD As Short = 1
	'性別コードのデータ型サイズ
	Private Const BYTELEN_CSTBIRTHDAY As Short = 8
	'生年月日のデータ型サイズ
	Private Const BYTELEN_CSTWRK As Short = 30
	'職業のデータ型サイズ
	Private Const BYTELEN_CSTCONM As Short = 40
	'会社名のデータ型サイズ
	Private Const BYTELEN_CSTCOTEL As Short = 15
	'勤務先電話番号のデータ型サイズ
	Private Const BYTELEN_CSTMOBILE As Short = 15
	'携帯電話番号のデータ型サイズ
	Private Const BYTELEN_CSTEMAIL1 As Short = 100
	'Eメールアドレス１のデータ型サイズ
	Private Const BYTELEN_CSTEMAIL2 As Short = 100
	'Eメールアドレス２のデータ型サイズ
	Private Const BYTELEN_CSTCNTTYPE As Short = 30
	'連絡先区分のデータ型サイズ
	Private Const BYTELEN_CSTLCSTYPECD As Short = 4
	'免許種類コードのデータ型サイズ
	Private Const BYTELEN_CSTMRGTYPECD As Short = 1
	'結婚区分コードのデータ型サイズ
	Private Const BYTELEN_CSTHOB As Short = 30
	'趣味のデータ型サイズ
	Private Const BYTELEN_CSTPICT As Short = 64
	'写真のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSNCD1 As Short = 4
	'その他１項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSN1 As Short = 30
	'その他１内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSNCD2 As Short = 4
	'その他２項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSN2 As Short = 30
	'その他２内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSNCD3 As Short = 4
	'その他３項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSN3 As Short = 30
	'その他３内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSNCD4 As Short = 4
	'その他４項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTPSN4 As Short = 30
	'その他４内容のデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_CSTPSNST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cst_cd As String 'お客様コード
		Public ik_cst_sdcd As String '性別コード
		Public ik_cst_birthday As String '生年月日
		Public ik_cst_wrk As String '職業
		Public ik_cst_conm As String '会社名
		Public ik_cst_cotel As String '勤務先電話番号
		Public ik_cst_mobile As String '携帯電話番号
		Public ik_cst_email1 As String 'Eメールアドレス１
		Public ik_cst_email2 As String 'Eメールアドレス２
		Public ik_cst_cnttype As String '連絡先区分
		Public ik_cst_lcstypecd As String '免許種類コード
		Public ik_cst_mrgtypecd As String '結婚区分コード
		Public ik_cst_hob As String '趣味
		Public ik_cst_pict As String '写真
		Public ik_opthedcont_psncd1 As String 'その他１項目名コード
		Public ik_opthedcont_psn1 As String 'その他１内容
		Public ik_opthedcont_psncd2 As String 'その他２項目名コード
		Public ik_opthedcont_psn2 As String 'その他２内容
		Public ik_opthedcont_psncd3 As String 'その他３項目名コード
		Public ik_opthedcont_psn3 As String 'その他３内容
		Public ik_opthedcont_psncd4 As String 'その他４項目名コード
		Public ik_opthedcont_psn4 As String 'その他４内容
		Public ik_del_flg As String '削除フラグ
		
	End Structure

	Private CSTPSN_struct As modZZ00_CSTPSN.IKO_CSTPSNST 'CSTPSNST型の変数宣言

	'--------------------------------------
	'概要
	'CSTPSN.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Public Function iko_Cstpsn() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getCstpsn As Short 'getCstpsn関数のチェック
		Dim chkErr_chkCstpsn As Short 'chkCstpsn関数のチェック
		Dim chkErr_rgsCstpsn As Short 'rgsCstpsn関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納する
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ
		
		'CSTPSN.csvファイルがない時は呼び出し元に戻る
		If strCsvCSTPSN = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount
		
		'CSTPSN.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvCSTPSN, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'処理が終わったファイル数に１を加算する
		intOkFileCnt += 1
		'処理済ファイル数を画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()

		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvCSTPSN
		
		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvCSTPSN, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_CSTPSNST型変数にデータを格納する
			chkErr_getCstpsn = getCstpsn(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getCstpsn <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkCstpsn = chkCstpsn(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkCstpsn <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsCstpsn = rgsCstpsn(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsCstpsn <> 0 Then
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
			iko_Cstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Cstpsn = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'CSTPSN_struct型の各メンバにＣＳＶファイルのレコードを読み込む
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I ,ファイル番号
	'ErrFileNo    , I ,エラーファイル番号
	'chkFlg       , O ,項目数チェック結果を格納するフラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function getCstpsn(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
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
			getCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)
		
		'レコードの読み込み処理
		CSTPSN_struct.ik_record_id = strRec(0)
		CSTPSN_struct.ik_cst_cd = strRec(1)
		CSTPSN_struct.ik_cst_sdcd = strRec(2)
		CSTPSN_struct.ik_cst_birthday = strRec(3)
		CSTPSN_struct.ik_cst_wrk = strRec(4)
		CSTPSN_struct.ik_cst_conm = strRec(5)
		CSTPSN_struct.ik_cst_cotel = strRec(6)
		CSTPSN_struct.ik_cst_mobile = strRec(7)
		CSTPSN_struct.ik_cst_email1 = strRec(8)
		CSTPSN_struct.ik_cst_email2 = strRec(9)
		CSTPSN_struct.ik_cst_cnttype = strRec(10)
		CSTPSN_struct.ik_cst_lcstypecd = strRec(11)
		CSTPSN_struct.ik_cst_mrgtypecd = strRec(12)
		CSTPSN_struct.ik_cst_hob = strRec(13)
		CSTPSN_struct.ik_cst_pict = strRec(14)
		CSTPSN_struct.ik_opthedcont_psncd1 = strRec(15)
		CSTPSN_struct.ik_opthedcont_psn1 = strRec(16)
		CSTPSN_struct.ik_opthedcont_psncd2 = strRec(17)
		CSTPSN_struct.ik_opthedcont_psn2 = strRec(18)
		CSTPSN_struct.ik_opthedcont_psncd3 = strRec(19)
		CSTPSN_struct.ik_opthedcont_psn3 = strRec(20)
		CSTPSN_struct.ik_opthedcont_psncd4 = strRec(21)
		CSTPSN_struct.ik_opthedcont_psn4 = strRec(22)
		CSTPSN_struct.ik_del_flg = strRec(23)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()
		
		'項目数チェック：ＣＳＶファイルのレコードの項目数が２４以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 23 Then
			intRtn = outErrCstpsn(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			getCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getCstpsn = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'ＣＳＶファイルにエラーがあるとき該当レコードおよびエラー内容をエラーファイルに出力する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , O , ファイル番号
	'ErrComment   , I , エラーファイルに出力するコメント
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function outErrCstpsn(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, CSTPSN_struct.ik_record_id & "," & CSTPSN_struct.ik_cst_cd & "," & CSTPSN_struct.ik_cst_sdcd & "," & CSTPSN_struct.ik_cst_birthday & "," & CSTPSN_struct.ik_cst_wrk & "," & CSTPSN_struct.ik_cst_conm & "," & CSTPSN_struct.ik_cst_cotel & "," & CSTPSN_struct.ik_cst_mobile & "," & CSTPSN_struct.ik_cst_email1 & "," & CSTPSN_struct.ik_cst_email2 & "," & CSTPSN_struct.ik_cst_cnttype & "," & CSTPSN_struct.ik_cst_lcstypecd & "," & CSTPSN_struct.ik_cst_mrgtypecd & "," & CSTPSN_struct.ik_cst_hob & "," & CSTPSN_struct.ik_cst_pict & "," & CSTPSN_struct.ik_opthedcont_psncd1 & "," & CSTPSN_struct.ik_opthedcont_psn1 & "," & CSTPSN_struct.ik_opthedcont_psncd2 & "," & CSTPSN_struct.ik_opthedcont_psn2 & "," & CSTPSN_struct.ik_opthedcont_psncd3 & "," & CSTPSN_struct.ik_opthedcont_psn3 & "," & CSTPSN_struct.ik_opthedcont_psncd4 & "," & CSTPSN_struct.ik_opthedcont_psn4 & "," & CSTPSN_struct.ik_del_flg & ErrComment) 'エラー内容
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrCstpsn = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CSTPSN_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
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
	
	Private Function chkCstpsn(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrCstpsn As Short 'outErrCstpsn関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(11) As Short '半角全角チェックの結果を格納
		Dim NumChk(8) As Boolean 'ニューメリックチェックの結果を格納
		
		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkCstpsn = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_birthday, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_cotel, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_mobile, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_mrgtypecd, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_opthedcont_psncd1, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_opthedcont_psncd2, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_opthedcont_psncd3, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_opthedcont_psncd4, intHanZenChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_del_flg, intHanZenChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTPSN_struct.ik_cst_lcstypecd, intHanZenChk(11))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Or intHanZenChk(9) <> HANKAKU Or intHanZenChk(10) <> HANKAKU Or intHanZenChk(11) <> HANKAKU Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstpsn = outErrCstpsn(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrCstpsn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_sdcd) > BYTELEN_CSTSDCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_birthday) > BYTELEN_CSTBIRTHDAY Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_wrk) > BYTELEN_CSTWRK Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_conm) > BYTELEN_CSTCONM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_cotel) > BYTELEN_CSTCOTEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_mobile) > BYTELEN_CSTMOBILE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_email1) > BYTELEN_CSTEMAIL1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_email2) > BYTELEN_CSTEMAIL2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_cnttype) > BYTELEN_CSTCNTTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_lcstypecd) > BYTELEN_CSTLCSTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_mrgtypecd) > BYTELEN_CSTMRGTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_hob) > BYTELEN_CSTHOB Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_cst_pict) > BYTELEN_CSTPICT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psncd1) > BYTELEN_OPTHEDCONTPSNCD1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psn1) > BYTELEN_OPTHEDCONTPSN1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psncd2) > BYTELEN_OPTHEDCONTPSNCD2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psn2) > BYTELEN_OPTHEDCONTPSN2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psncd3) > BYTELEN_OPTHEDCONTPSNCD3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psn3) > BYTELEN_OPTHEDCONTPSN3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psncd4) > BYTELEN_OPTHEDCONTPSNCD4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_opthedcont_psn4) > BYTELEN_OPTHEDCONTPSN4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTPSN_struct.ik_del_flg) > BYTELEN_DELFLG Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstpsn = outErrCstpsn(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrCstpsn <> 0 Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'入力データの属性チェック
		intRtn = com_chkNumeric(CSTPSN_struct.ik_cst_birthday, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_cst_mrgtypecd, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_opthedcont_psncd1, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_opthedcont_psncd2, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_opthedcont_psncd3, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
			
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_opthedcont_psncd4, NumChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_del_flg, NumChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTPSN_struct.ik_cst_lcstypecd, NumChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Or NumChk(7) = False Or NumChk(8) = False Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstpsn = outErrCstpsn(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrCstpsn <> 0 Then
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
			chkCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkCstpsn = SUCCESS
		End If
		
		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのTTB_CSTPSNテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function rgsCstpsn(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrCstpsn As Short 'outErrCstpsn関数のチェック
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim chk As String = "" 'エラーファイルに出力するメッセージを格納
		Dim strField(23) As String '空白チェック後の値を格納

		'空白があればNULLに変換する
		If CSTPSN_struct.ik_cst_cd <> "" Then
			strField(1) = "'0" & com_ik_convSQL(CSTPSN_struct.ik_cst_cd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_sdcd <> "" Then
			strField(2) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_sdcd) & "'"
		Else
			strField(2) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_birthday <> "" Then
			strField(3) = "#" & Mid(CSTPSN_struct.ik_cst_birthday, 1, 4) & "/" & Mid(CSTPSN_struct.ik_cst_birthday, 5, 2) & "/" & Mid(CSTPSN_struct.ik_cst_birthday, 7, 2) & "#"
		Else
			strField(3) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_wrk <> "" Then
			strField(4) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_wrk) & "'"
		Else
			strField(4) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_conm <> "" Then
			strField(5) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_conm) & "'"
		Else
			strField(5) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_cotel <> "" Then
			strField(6) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_cotel) & "'"
		Else
			strField(6) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_mobile <> "" Then
			strField(7) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_mobile) & "'"
		Else
			strField(7) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_email1 <> "" Then
			strField(8) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_email1) & "'"
		Else
			strField(8) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_email2 <> "" Then
			strField(9) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_email2) & "'"
		Else
			strField(9) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_cnttype <> "" Then
			strField(10) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_cnttype) & "'"
		Else
			strField(10) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_lcstypecd <> "" Then
			strField(11) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_lcstypecd) & "'"
		Else
			strField(11) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_mrgtypecd <> "" Then
			strField(12) = "'" & CSTPSN_struct.ik_cst_mrgtypecd & "'"
		Else
			strField(12) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_hob <> "" Then
			strField(13) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_hob) & "'"
		Else
			strField(13) = "NULL"
		End If

		If CSTPSN_struct.ik_cst_pict <> "" Then
			strField(14) = "'" & com_ik_convSQL(CSTPSN_struct.ik_cst_pict) & "'"
		Else
			strField(14) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psncd1 <> "" Then
			strField(15) = CSTPSN_struct.ik_opthedcont_psncd1
		Else
			strField(15) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psn1 <> "" Then
			strField(16) = "'" & com_ik_convSQL(CSTPSN_struct.ik_opthedcont_psn1) & "'"
		Else
			strField(16) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psncd2 <> "" Then
			strField(17) = CSTPSN_struct.ik_opthedcont_psncd2
		Else
			strField(17) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psn2 <> "" Then
			strField(18) = "'" & com_ik_convSQL(CSTPSN_struct.ik_opthedcont_psn2) & "'"
		Else
			strField(18) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psncd3 <> "" Then
			strField(19) = CSTPSN_struct.ik_opthedcont_psncd3
		Else
			strField(19) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psn3 <> "" Then
			strField(20) = "'" & com_ik_convSQL(CSTPSN_struct.ik_opthedcont_psn3) & "'"
		Else
			strField(20) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psncd4 <> "" Then
			strField(21) = CSTPSN_struct.ik_opthedcont_psncd4
		Else
			strField(21) = "NULL"
		End If

		If CSTPSN_struct.ik_opthedcont_psn4 <> "" Then
			strField(22) = "'" & com_ik_convSQL(CSTPSN_struct.ik_opthedcont_psn4) & "'"
		Else
			strField(22) = "NULL"
		End If

		If CSTPSN_struct.ik_del_flg <> "" Then
			strField(23) = "'" & CSTPSN_struct.ik_del_flg & "'"
		Else
			strField(23) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO TTB_CSTPSN" & "(cst_cd,cst_sdcd,cst_birthday,cst_wrk,cst_conm,cst_cotel,cst_mobile,cst_email1,cst_email2," & "cst_cnttype,cst_lcstypecd,cst_mrgtypecd,cst_hob,cst_pict," & "opthedcont_psncd1,opthedcont_psn1,opthedcont_psncd2,opthedcont_psn2," & "opthedcont_psncd3,opthedcont_psn3,opthedcont_psncd4,opthedcont_psn4,del_flg) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & strField(14) & "," & strField(15) & "," & strField(16) & "," & strField(17) & "," & strField(18) & "," & strField(19) & "," & strField(20) & "," & strField(21) & "," & strField(22) & "," & strField(23) & ")"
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
				chkErr_outErrCstpsn = outErrCstpsn(FileNo, chk)
				If chkErr_outErrCstpsn <> SUCCESS Then
					Exit Function
					rgsCstpsn = FAILURE
				End If
				Return SUCCESS
			End If
			'キー重複エラーが出たときの処理
			If cnn.Errors(0).SQLState = 3022 Then
				chk = ("---キー重複のレコードです")
				'エラーファイルに出力する
				chkErr_outErrCstpsn = outErrCstpsn(FileNo, chk)
				If chkErr_outErrCstpsn <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrCstpsn = outErrCstpsn(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrCstpsn <> SUCCESS Then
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
			rgsCstpsn = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsCstpsn = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

End Module
