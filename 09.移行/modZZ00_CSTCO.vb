' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_CSTCO

	'--------------------------------------
	'概要
	'CSTCOファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/27 新規作成
	'--------------------------------------

	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_CSTPIC1SECNM As Short = 40
	'担当１＿部門名のデータ型サイズ
	Private Const BYTELEN_CSTPIC1NM As Short = 40
	'担当１＿担当者のデータ型サイズ
	Private Const BYTELEN_CSTPIC1TEL1 As Short = 15
	'担当１＿電話番号１のデータ型サイズ
	Private Const BYTELEN_CSTPIC1TEL2 As Short = 15
	'担当１＿電話番号２のデータ型サイズ
	Private Const BYTELEN_CSTPIC1EMAIL As Short = 100
	'担当１＿Eメールアドレスのデータ型サイズ
	Private Const BYTELEN_CSTPIC1MEMO As Short = 60
	'担当１＿メモのデータ型サイズ
	Private Const BYTELEN_CSTPIC2SECNM As Short = 40
	'担当２＿部門名のデータ型サイズ
	Private Const BYTELEN_CSTPIC2NM As Short = 40
	'担当２＿担当者のデータ型サイズ
	Private Const BYTELEN_CSTPIC2TEL1 As Short = 15
	'担当２＿電話番号１のデータ型サイズ
	Private Const BYTELEN_CSTPIC2TEL2 As Short = 15
	'担当２＿電話番号２のデータ型サイズ
	Private Const BYTELEN_CSTPIC2EMAIL As Short = 100
	'担当２＿Eメールアドレスのデータ型サイズ
	Private Const BYTELEN_CSTPIC2MEMO As Short = 60
	'担当２＿メモのデータ型サイズ
	Private Const BYTELEN_CSTPIC3SECNM As Short = 40
	'担当３＿部門名のデータ型サイズ
	Private Const BYTELEN_CSTPIC3NM As Short = 40
	'担当３＿担当者のデータ型サイズ
	Private Const BYTELEN_CSTPIC3TEL1 As Short = 15
	'担当３＿電話番号１のデータ型サイズ
	Private Const BYTELEN_CSTPIC3TEL2 As Short = 15
	'担当３＿電話番号２のデータ型サイズ
	Private Const BYTELEN_CSTPIC3EMAIL As Short = 100
	'担当３＿Eメールアドレスのデータ型サイズ
	Private Const BYTELEN_CSTPIC3MEMO As Short = 60
	'担当３＿メモのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCOCD1 As Short = 4
	'その他１項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCO1 As Short = 30
	'その他１内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCOCD2 As Short = 4
	'その他２項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCO2 As Short = 30
	'その他２内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCOCD3 As Short = 4
	'その他３項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCO3 As Short = 30
	'その他３内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCOCD4 As Short = 4
	'その他４項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTCO4 As Short = 30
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
	
	Friend Structure IKO_CSTCOST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cst_cd As String 'お客様コード
		Public ik_cst_pic1_secnm As String '担当１＿部門名
		Public ik_cst_pic1_nm As String '担当１＿担当者
		Public ik_cst_pic1_tel1 As String '担当１＿電話番号１
		Public ik_cst_pic1_tel2 As String '担当１＿電話番号２
		Public ik_cst_pic1_email As String '担当１＿Eメールアドレス
		Public ik_cst_pic1_memo As String '担当１＿メモ
		Public ik_cst_pic2_secnm As String '担当２＿部門名
		Public ik_cst_pic2_nm As String '担当２＿担当者
		Public ik_cst_pic2_tel1 As String '担当２＿電話番号１
		Public ik_cst_pic2_tel2 As String '担当２＿電話番号２
		Public ik_cst_pic2_email As String '担当２＿Eメールアドレス
		Public ik_cst_pic2_memo As String '担当２＿メモ
		Public ik_cst_pic3_secnm As String '担当３＿部門名
		Public ik_cst_pic3_nm As String '担当３＿担当者
		Public ik_cst_pic3_tel1 As String '担当３＿電話番号１
		Public ik_cst_pic3_tel2 As String '担当３＿電話番号２
		Public ik_cst_pic3_email As String '担当３＿Eメールアドレス
		Public ik_cst_pic3_memo As String '担当３＿メモ
		Public ik_opthedcont_cocd1 As String 'その他１項目名コード
		Public ik_opthedcont_co1 As String 'その他１内容
		Public ik_opthedcont_cocd2 As String 'その他２項目名コード
		Public ik_opthedcont_co2 As String 'その他２内容
		Public ik_opthedcont_cocd3 As String 'その他３項目名コード
		Public ik_opthedcont_co3 As String 'その他３内容
		Public ik_opthedcont_cocd4 As String 'その他４項目名コード
		Public ik_opthedcont_co4 As String 'その他４内容
		Public ik_del_flg As String '削除フラグ
		
	End Structure

	Private CSTCO_struct As modZZ00_CSTCO.IKO_CSTCOST 'CSTCOST型の変数宣言

	'--------------------------------------
	'概要
	'CSTCO.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Public Function iko_Cstco() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getCstco As Short 'getCstco関数のチェック
		Dim chkErr_chkCstco As Short 'chkCstco関数のチェック
		Dim chkErr_rgsCstco As Short 'rgsCstco関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ

		'CSTCO.csvファイルがない時は呼び出し元に戻る
		If strCsvCSTCO = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount
		
		'CSTCO.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvCSTCO, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'処理済ファイル数を画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvCSTCO
		
		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvCSTCO, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_CSTCOST型変数にデータを格納する
			chkErr_getCstco = getCstco(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getCstco <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkCstco = chkCstco(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkCstco <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsCstco = rgsCstco(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsCstco <> 0 Then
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
			iko_Cstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Cstco = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'CSTCO_struct型の各メンバにＣＳＶファイルのレコードを読み込む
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
	
	Private Function getCstco(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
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
			getCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)
		
		'レコードの読み込み処理
		CSTCO_struct.ik_record_id = strRec(0)
		CSTCO_struct.ik_cst_cd = strRec(1)
		CSTCO_struct.ik_cst_pic1_secnm = strRec(2)
		CSTCO_struct.ik_cst_pic1_nm = strRec(3)
		CSTCO_struct.ik_cst_pic1_tel1 = strRec(4)
		CSTCO_struct.ik_cst_pic1_tel2 = strRec(5)
		CSTCO_struct.ik_cst_pic1_email = strRec(6)
		CSTCO_struct.ik_cst_pic1_memo = strRec(7)
		CSTCO_struct.ik_cst_pic2_secnm = strRec(8)
		CSTCO_struct.ik_cst_pic2_nm = strRec(9)
		CSTCO_struct.ik_cst_pic2_tel1 = strRec(10)
		CSTCO_struct.ik_cst_pic2_tel2 = strRec(11)
		CSTCO_struct.ik_cst_pic2_email = strRec(12)
		CSTCO_struct.ik_cst_pic2_memo = strRec(13)
		CSTCO_struct.ik_cst_pic3_secnm = strRec(14)
		CSTCO_struct.ik_cst_pic3_nm = strRec(15)
		CSTCO_struct.ik_cst_pic3_tel1 = strRec(16)
		CSTCO_struct.ik_cst_pic3_tel2 = strRec(17)
		CSTCO_struct.ik_cst_pic3_email = strRec(18)
		CSTCO_struct.ik_cst_pic3_memo = strRec(19)
		CSTCO_struct.ik_opthedcont_cocd1 = strRec(20)
		CSTCO_struct.ik_opthedcont_co1 = strRec(21)
		CSTCO_struct.ik_opthedcont_cocd2 = strRec(22)
		CSTCO_struct.ik_opthedcont_co2 = strRec(23)
		CSTCO_struct.ik_opthedcont_cocd3 = strRec(24)
		CSTCO_struct.ik_opthedcont_co3 = strRec(25)
		CSTCO_struct.ik_opthedcont_cocd4 = strRec(26)
		CSTCO_struct.ik_opthedcont_co4 = strRec(27)
		CSTCO_struct.ik_del_flg = strRec(28)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()
		
		'項目数チェック：ＣＳＶファイルのレコードの項目数が２９以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 28 Then
			intRtn = outErrCstco(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'エラー処理
		If Err.Number <> 0 Then
			getCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getCstco = SUCCESS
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
	
	Private Function outErrCstco(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, CSTCO_struct.ik_record_id & "," & CSTCO_struct.ik_cst_cd & "," & CSTCO_struct.ik_cst_pic1_secnm & "," & CSTCO_struct.ik_cst_pic1_nm & "," & CSTCO_struct.ik_cst_pic1_tel1 & "," & CSTCO_struct.ik_cst_pic1_tel2 & "," & CSTCO_struct.ik_cst_pic1_email & "," & CSTCO_struct.ik_cst_pic1_memo & "," & CSTCO_struct.ik_cst_pic2_secnm & "," & CSTCO_struct.ik_cst_pic2_nm & "," & CSTCO_struct.ik_cst_pic2_tel1 & "," & CSTCO_struct.ik_cst_pic2_tel2 & "," & CSTCO_struct.ik_cst_pic2_email & "," & CSTCO_struct.ik_cst_pic2_memo & "," & CSTCO_struct.ik_cst_pic3_secnm & "," & CSTCO_struct.ik_cst_pic3_nm & "," & CSTCO_struct.ik_cst_pic3_tel1 & "," & CSTCO_struct.ik_cst_pic3_tel2 & "," & CSTCO_struct.ik_cst_pic3_email & "," & CSTCO_struct.ik_cst_pic3_memo & "," & CSTCO_struct.ik_opthedcont_cocd1 & "," & CSTCO_struct.ik_opthedcont_co1 & "," & CSTCO_struct.ik_opthedcont_cocd2 & "," & CSTCO_struct.ik_opthedcont_co2 & "," & CSTCO_struct.ik_opthedcont_cocd3 & "," & CSTCO_struct.ik_opthedcont_co3 & "," & CSTCO_struct.ik_opthedcont_cocd4 & "," & CSTCO_struct.ik_opthedcont_co4 & "," & CSTCO_struct.ik_del_flg & ErrComment) 'エラー内容
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrCstco = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CSTCO_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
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
	
	Private Function chkCstco(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrCstco As Short 'outErrCstco関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(12) As Short '半角全角チェックの結果を格納
		Dim NumChk(5) As Boolean 'ニューメリックチェックの結果を格納
		
		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkCstco = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic1_tel1, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic1_tel2, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic2_tel1, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic2_tel2, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic3_tel1, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_cst_pic3_tel2, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_opthedcont_cocd1, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_opthedcont_cocd2, intHanZenChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_opthedcont_cocd3, intHanZenChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_opthedcont_cocd4, intHanZenChk(11))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTCO_struct.ik_del_flg, intHanZenChk(12))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Or intHanZenChk(9) <> HANKAKU Or intHanZenChk(10) <> HANKAKU Or intHanZenChk(11) <> HANKAKU Or intHanZenChk(12) <> HANKAKU Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstco = outErrCstco(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrCstco <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_secnm) > BYTELEN_CSTPIC1SECNM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_nm) > BYTELEN_CSTPIC1NM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_tel1) > BYTELEN_CSTPIC1TEL1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_tel2) > BYTELEN_CSTPIC1TEL2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_email) > BYTELEN_CSTPIC1EMAIL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic1_memo) > BYTELEN_CSTPIC1MEMO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_secnm) > BYTELEN_CSTPIC2SECNM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_nm) > BYTELEN_CSTPIC2NM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_tel1) > BYTELEN_CSTPIC2TEL1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_tel2) > BYTELEN_CSTPIC2TEL2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_email) > BYTELEN_CSTPIC2EMAIL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic2_memo) > BYTELEN_CSTPIC2MEMO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_secnm) > BYTELEN_CSTPIC3SECNM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_nm) > BYTELEN_CSTPIC2NM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_tel1) > BYTELEN_CSTPIC3TEL1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_tel2) > BYTELEN_CSTPIC3TEL2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_email) > BYTELEN_CSTPIC3EMAIL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_cst_pic3_memo) > BYTELEN_CSTPIC3MEMO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_cocd1) > BYTELEN_OPTHEDCONTCOCD1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_co1) > BYTELEN_OPTHEDCONTCO1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_cocd2) > BYTELEN_OPTHEDCONTCOCD2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_co2) > BYTELEN_OPTHEDCONTCO2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_cocd3) > BYTELEN_OPTHEDCONTCOCD3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_co3) > BYTELEN_OPTHEDCONTCO3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_cocd4) > BYTELEN_OPTHEDCONTCOCD4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_opthedcont_co4) > BYTELEN_OPTHEDCONTCO4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTCO_struct.ik_del_flg) > BYTELEN_DELFLG Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstco = outErrCstco(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrCstco <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'入力データの属性チェック
		intRtn = com_chkNumeric(CSTCO_struct.ik_opthedcont_cocd1, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTCO_struct.ik_opthedcont_cocd2, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTCO_struct.ik_opthedcont_cocd3, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTCO_struct.ik_opthedcont_cocd4, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTCO_struct.ik_del_flg, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCstco = outErrCstco(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrCstco <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'各チェックが正常ならOKを返す
		chkFlg = OK
		
		'エラー処理
		If Err.Number <> 0 Then
			chkCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkCstco = SUCCESS
		End If
		
		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのTTB_CSTCOテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Private Function rgsCstco(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラー初期化
		Err.Clear()
		On Error Resume Next
		
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrCstco As Short	'outErrCstco関数のチェック
		Dim chk As String = "" 'メッセージを格納
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim strField(28) As String '空白チェック後の値を格納

		'空白があればNULLに変換する
		If CSTCO_struct.ik_cst_cd <> "" Then
			strField(1) = "'0" & com_ik_convSQL(CSTCO_struct.ik_cst_cd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_secnm <> "" Then
			strField(2) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_secnm) & "'"
		Else
			strField(2) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_nm <> "" Then
			strField(3) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_nm) & "'"
		Else
			strField(3) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_tel1 <> "" Then
			strField(4) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_tel1) & "'"
		Else
			strField(4) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_tel2 <> "" Then
			strField(5) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_tel2) & "'"
		Else
			strField(5) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_email <> "" Then
			strField(6) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_email) & "'"
		Else
			strField(6) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic1_memo <> "" Then
			strField(7) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic1_memo) & "'"
		Else
			strField(7) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_secnm <> "" Then
			strField(8) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_secnm) & "'"
		Else
			strField(8) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_nm <> "" Then
			strField(9) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_nm) & "'"
		Else
			strField(9) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_tel1 <> "" Then
			strField(10) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_tel1) & "'"
		Else
			strField(10) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_tel2 <> "" Then
			strField(11) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_tel2) & "'"
		Else
			strField(11) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_email <> "" Then
			strField(12) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_email) & "'"
		Else
			strField(12) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic2_memo <> "" Then
			strField(13) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic2_memo) & "'"
		Else
			strField(13) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_secnm <> "" Then
			strField(14) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_secnm) & "'"
		Else
			strField(14) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_nm <> "" Then
			strField(15) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_nm) & "'"
		Else
			strField(15) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_tel1 <> "" Then
			strField(16) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_tel1) & "'"
		Else
			strField(16) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_tel2 <> "" Then
			strField(17) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_tel2) & "'"
		Else
			strField(17) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_email <> "" Then
			strField(18) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_email) & "'"
		Else
			strField(18) = "NULL"
		End If

		If CSTCO_struct.ik_cst_pic3_memo <> "" Then
			strField(19) = "'" & com_ik_convSQL(CSTCO_struct.ik_cst_pic3_memo) & "'"
		Else
			strField(19) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_cocd1 <> "" Then
			strField(20) = CSTCO_struct.ik_opthedcont_cocd1
		Else
			strField(20) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_co1 <> "" Then
			strField(21) = "'" & com_ik_convSQL(CSTCO_struct.ik_opthedcont_co1) & "'"
		Else
			strField(21) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_cocd2 <> "" Then
			strField(22) = CSTCO_struct.ik_opthedcont_cocd2
		Else
			strField(22) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_co2 <> "" Then
			strField(23) = "'" & com_ik_convSQL(CSTCO_struct.ik_opthedcont_co2) & "'"
		Else
			strField(23) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_cocd3 <> "" Then
			strField(24) = CSTCO_struct.ik_opthedcont_cocd3
		Else
			strField(24) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_co3 <> "" Then
			strField(25) = "'" & com_ik_convSQL(CSTCO_struct.ik_opthedcont_co3) & "'"
		Else
			strField(25) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_cocd4 <> "" Then
			strField(26) = CSTCO_struct.ik_opthedcont_cocd4
		Else
			strField(26) = "NULL"
		End If

		If CSTCO_struct.ik_opthedcont_co4 <> "" Then
			strField(27) = "'" & com_ik_convSQL(CSTCO_struct.ik_opthedcont_co4) & "'"
		Else
			strField(27) = "NULL"
		End If

		If CSTCO_struct.ik_del_flg <> "" Then
			strField(28) = "'" & CSTCO_struct.ik_del_flg & "'"
		Else
			strField(28) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO TTB_CSTCO" & "(cst_cd,cst_pic1_secnm,cst_pic1_nm,cst_pic1_tel1,cst_pic1_tel2,cst_pic1_email,cst_pic1_memo," & "cst_pic2_secnm,cst_pic2_nm,cst_pic2_tel1,cst_pic2_tel2,cst_pic2_email,cst_pic2_memo," & "cst_pic3_secnm,cst_pic3_nm,cst_pic3_tel1,cst_pic3_tel2,cst_pic3_email,cst_pic3_memo," & "opthedcont_cocd1,opthedcont_co1,opthedcont_cocd2,opthedcont_co2," & "opthedcont_cocd3,opthedcont_co3,opthedcont_cocd4,opthedcont_co4,del_flg) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & strField(14) & "," & strField(15) & "," & strField(16) & "," & strField(17) & "," & strField(18) & "," & strField(19) & "," & strField(20) & "," & strField(21) & "," & strField(22) & "," & strField(23) & "," & strField(24) & "," & strField(25) & "," & strField(26) & "," & strField(27) & "," & strField(28) & ")"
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
				chkErr_outErrCstco = outErrCstco(FileNo, chk)
				If chkErr_outErrCstco <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
			End If
			
			'キー重複エラーが出たときの処理
			If cnn.Errors(0).SQLState = 3022 Then
				chk = ("---キー重複のレコードです")
				chkErr_outErrCstco = outErrCstco(FileNo, chk)
				If chkErr_outErrCstco <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラーが出たら処理を抜け出す
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrCstco = outErrCstco(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrCstco <> SUCCESS Then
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
			rgsCstco = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsCstco = SUCCESS
		End If

		Err.Clear()
		
	End Function

End Module
