' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_CSTSTD

	'--------------------------------------
	'概要
	'CSTSTDファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/23 新規作成
	'--------------------------------------

	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_CSTTYPECD As Short = 1
	'既納見込客区分コードのデータ型サイズ
	Private Const BYTELEN_CSTPSNCOCD As Short = 1
	'個人法人区分のデータ型サイズ
	Private Const BYTELEN_PICCD As Short = 4
	'担当者コードのデータ型サイズ
	Private Const BYTELEN_MNGBASECD As Short = 5
	'管理拠点コードのデータ型サイズ
	Private Const BYTELEN_CSTFSTNAME1 As Short = 40
	'お客様姓のデータ型サイズ
	Private Const BYTELEN_CSTLSTNAME1 As Short = 40
	'お客様名のデータ型サイズ
	Private Const BYTELEN_CSTFSTNAME2 As Short = 80
	'お客様姓フリガナのデータ型サイズ
	Private Const BYTELEN_CSTLSTNAME2 As Short = 80
	'お客様名フリガナのデータ型サイズ
	Private Const BYTELEN_CSTZIP As Short = 7
	'郵便番号のデータ型サイズ
	Private Const BYTELEN_CSTADDR1 As Short = 60
	'住所１（県市区町村）のデータ型サイズ
	Private Const BYTELEN_CSTADDR2 As Short = 60
	'住所２（番地）のデータ型サイズ
	Private Const BYTELEN_CSTADDR3 As Short = 60
	'住所３（マンション名等）のデータ型サイズ
	Private Const BYTELEN_CSTTEL As Short = 15
	'電話番号のデータ型サイズ
	Private Const BYTELEN_CSTURL As Short = 100
	'ホームページアドレスのデータ型サイズ
	Private Const BYTELEN_CSTDATE As Short = 8
	'お客様登録年月日のデータ型サイズ
	Private Const BYTELEN_CSTMEMO As Short = 400
	'文章メモ欄のデータ型サイズ
	Private Const BYTELEN_CSTDM As Short = 1
	'ＤＭ発行区分コードのデータ型サイズ
	Private Const BYTELEN_CSTGROUPCD As Short = 10
	'家族グループコードのデータ型サイズ
	Private Const BYTELEN_CSTBILLDAY As Short = 2
	'請求書締切日のデータ型サイズ
	Private Const BYTELEN_CSTBILLFLG As Short = 1
	'請求書発行フラグのデータ型サイズ
	Private Const BYTELEN_CSTLSTCNTDATE As Short = 14
	'最終接触履歴日時のデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_CSTSTDST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cst_cd As String 'お客様コード
		Public ik_csttype_cd As String '既納見込客区分コード
		Public ik_cstpsnco_cd As String '個人法人区分
		Public ik_pic_cd As String '担当者コード
		Public ik_mngbase_cd As String '管理拠点コード
		Public ik_cst_fstname1 As String 'お客様姓
		Public ik_cst_lstname1 As String 'お客様名
		Public ik_cst_fstname2 As String 'お客様姓フリガナ
		Public ik_cst_lstname2 As String 'お客様名フリガナ
		Public ik_cst_zip As String '郵便番号
		Public ik_cst_addr1 As String '住所１（県市区町村)
		Public ik_cst_addr2 As String '住所２（番地）
		Public ik_cst_addr3 As String '住所３（マンション名等）
		Public ik_cst_tel As String '電話番号
		Public ik_cst_URL As String 'ホームページアドレス
		Public ik_cst_date As String 'お客様登録年月日
		Public ik_cst_memo As String '文章メモ欄
		Public ik_cst_dm As String 'ＤＭ発行区分コード
		Public ik_cst_groupcd As String '家族グループコード
		Public ik_cst_billday As String '請求書締切日
		Public ik_cst_billflg As String '請求書発行フラグ
		Public ik_cst_lstcntdate As String '最終接触履歴日時
		Public ik_del_flg As String '削除フラグ
		Public ik_last_update As String '最終更新日時
	End Structure

	Private CSTSTD_struct As modZZ00_CSTSTD.IKO_CSTSTDST 'CSTSTDST型の変数宣言

	'--------------------------------------
	'概要
	'CSTSTD.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Public Function iko_Cststd() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getCststd As Short 'getCststd関数のチェック
		Dim chkErr_chkCststd As Short 'chkCststd関数のチェック
		Dim chkErr_rgsCststd As Short 'rgsCststd関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納する
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ
		
		'CSTSTD.csvファイルがない時は呼び出し元に戻る
		If strCsvCSTSTD = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount

		'CSTSTD.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvCSTSTD, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvCSTSTD
		
		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()
		
		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvCSTSTD, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_CSTSTDST型変数にデータを格納する
			chkErr_getCststd = getCststd(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getCststd <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェックとエラーファイルへの出力
			If chkErr_chkCststd = chkCststd(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkCststd <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsCststd = rgsCststd(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsCststd <> 0 Then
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
			iko_Cststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Cststd = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'CSTSTD_struct型の各メンバにＣＳＶファイルのレコードを読み込む
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ErrFileNo    , I ,エラーファイル番号
	'chkFlg       , O ,項目数チェック結果を格納するフラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function getCststd(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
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
			getCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)
		
		'レコードの読み込み
		CSTSTD_struct.ik_record_id = strRec(0)
		CSTSTD_struct.ik_cst_cd = strRec(1)
		CSTSTD_struct.ik_csttype_cd = strRec(2)
		CSTSTD_struct.ik_cstpsnco_cd = strRec(3)
		CSTSTD_struct.ik_pic_cd = strRec(4)
		CSTSTD_struct.ik_mngbase_cd = strRec(5)
		CSTSTD_struct.ik_cst_fstname1 = strRec(6)
		CSTSTD_struct.ik_cst_lstname1 = strRec(7)
		CSTSTD_struct.ik_cst_fstname2 = strRec(8)
		CSTSTD_struct.ik_cst_lstname2 = strRec(9)
		CSTSTD_struct.ik_cst_zip = strRec(10)
		CSTSTD_struct.ik_cst_addr1 = strRec(11)
		CSTSTD_struct.ik_cst_addr2 = strRec(12)
		CSTSTD_struct.ik_cst_addr3 = strRec(13)
		CSTSTD_struct.ik_cst_tel = strRec(14)
		CSTSTD_struct.ik_cst_URL = strRec(15)
		CSTSTD_struct.ik_cst_date = strRec(16)
		CSTSTD_struct.ik_cst_memo = strRec(17)
		CSTSTD_struct.ik_cst_dm = strRec(18)
		CSTSTD_struct.ik_cst_groupcd = strRec(19)
		CSTSTD_struct.ik_cst_billday = strRec(20)
		CSTSTD_struct.ik_cst_billflg = strRec(21)
		CSTSTD_struct.ik_cst_lstcntdate = strRec(22)
		CSTSTD_struct.ik_del_flg = strRec(23)
		CSTSTD_struct.ik_last_update = strRec(24)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()
		
		'項目数チェック：ＣＳＶファイルのレコードの項目数が２５以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 24 Then
			intRtn = outErrCststd(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			getCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getCststd = SUCCESS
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
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function outErrCststd(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, CSTSTD_struct.ik_record_id & "," & CSTSTD_struct.ik_cst_cd & "," & CSTSTD_struct.ik_csttype_cd & "," & CSTSTD_struct.ik_cstpsnco_cd & "," & CSTSTD_struct.ik_pic_cd & "," & CSTSTD_struct.ik_mngbase_cd & "," & CSTSTD_struct.ik_cst_fstname1 & "," & CSTSTD_struct.ik_cst_lstname1 & "," & CSTSTD_struct.ik_cst_fstname2 & "," & CSTSTD_struct.ik_cst_lstname2 & "," & CSTSTD_struct.ik_cst_zip & "," & CSTSTD_struct.ik_cst_addr1 & "," & CSTSTD_struct.ik_cst_addr2 & "," & CSTSTD_struct.ik_cst_addr3 & "," & CSTSTD_struct.ik_cst_tel & "," & CSTSTD_struct.ik_cst_URL & "," & CSTSTD_struct.ik_cst_date & "," & CSTSTD_struct.ik_cst_memo & "," & CSTSTD_struct.ik_cst_dm & "," & CSTSTD_struct.ik_cst_groupcd & "," & CSTSTD_struct.ik_cst_billday & "," & CSTSTD_struct.ik_cst_billflg & "," & CSTSTD_struct.ik_cst_lstcntdate & "," & CSTSTD_struct.ik_del_flg & "," & CSTSTD_struct.ik_last_update & ErrComment) 'エラー内容

		'エラー処理
		If Err.Number <> 0 Then
			outErrCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrCststd = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'CSTSTD_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function chkCststd(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrCststd As Short 'outErrCststd関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(14) As Short '半角全角チェックの結果を格納
		Dim NumChk(10) As Boolean 'ニューメリックチェックの結果を格納
		
		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkCststd = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_csttype_cd, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cstpsnco_cd, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_pic_cd, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_mngbase_cd, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_zip, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_tel, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_date, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_dm, intHanZenChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_groupcd, intHanZenChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_billday, intHanZenChk(11))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_billflg, intHanZenChk(12))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_cst_lstcntdate, intHanZenChk(13))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(CSTSTD_struct.ik_del_flg, intHanZenChk(14))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Or intHanZenChk(9) <> HANKAKU Or intHanZenChk(10) <> HANKAKU Or intHanZenChk(11) <> HANKAKU Or intHanZenChk(12) <> HANKAKU Or intHanZenChk(13) <> HANKAKU Or intHanZenChk(14) <> HANKAKU Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCststd = outErrCststd(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrCststd <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_csttype_cd) > BYTELEN_CSTTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cstpsnco_cd) > BYTELEN_CSTPSNCOCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_pic_cd) > BYTELEN_PICCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_mngbase_cd) > BYTELEN_MNGBASECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_fstname1) > BYTELEN_CSTFSTNAME1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_lstname1) > BYTELEN_CSTLSTNAME1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_fstname2) > BYTELEN_CSTFSTNAME2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_lstname2) > BYTELEN_CSTLSTNAME2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_zip) > BYTELEN_CSTZIP Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_addr1) > BYTELEN_CSTADDR1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_addr2) > BYTELEN_CSTADDR2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_addr3) > BYTELEN_CSTADDR3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_tel) > BYTELEN_CSTTEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_URL) > BYTELEN_CSTURL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_date) > BYTELEN_CSTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_memo) > BYTELEN_CSTMEMO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_dm) > BYTELEN_CSTDM Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_groupcd) > BYTELEN_CSTGROUPCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_billday) > BYTELEN_CSTBILLDAY Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_billflg) > BYTELEN_CSTBILLFLG Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_cst_lstcntdate) > BYTELEN_CSTLSTCNTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CSTSTD_struct.ik_del_flg) > BYTELEN_DELFLG Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCststd = outErrCststd(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrCststd <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'入力データの属性チェック
		intRtn = com_chkNumeric(CSTSTD_struct.ik_csttype_cd, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cstpsnco_cd, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_pic_cd, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_zip, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_date, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_dm, NumChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_billday, NumChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_billflg, NumChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_cst_lstcntdate, NumChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(CSTSTD_struct.ik_del_flg, NumChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Or NumChk(7) = False Or NumChk(8) = False Or NumChk(9) = False Or NumChk(10) = False Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrCststd = outErrCststd(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrCststd <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'各チェックが正常ならOKを返す
		chkFlg = OK
		
		'エラー処理
		If Err.Number <> 0 Then
			chkCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkCststd = SUCCESS
		End If
		
		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのTTB_CSTSTDテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'chkflg       , O , 重複エラー、ADOエラーのチェック結果を格納する
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function rgsCststd(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrCststd As Short 'outErrCststd関数のチェック
		Dim chk As String = "" 'キー重複エラーのコメント
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim strField(23) As String '空白チェック後に値を格納する配列

		'空白があればNULLに変換する
		If CSTSTD_struct.ik_cst_cd <> "" Then
			strField(1) = "'0" & com_ik_convSQL(CSTSTD_struct.ik_cst_cd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If CSTSTD_struct.ik_csttype_cd <> "" Then
			strField(2) = "'" & CSTSTD_struct.ik_csttype_cd & "'"
		Else
			strField(2) = "NULL"
		End If

		If CSTSTD_struct.ik_cstpsnco_cd <> "" Then
			strField(3) = "'" & CSTSTD_struct.ik_cstpsnco_cd & "'"
		Else
			strField(3) = "NULL"
		End If

		If CSTSTD_struct.ik_pic_cd <> "" Then
			strField(4) = CSTSTD_struct.ik_pic_cd
		Else
			strField(4) = "NULL"
		End If

		If CSTSTD_struct.ik_mngbase_cd <> "" Then
			strField(5) = "'" & com_ik_convSQL(CSTSTD_struct.ik_mngbase_cd) & "'"
		Else
			strField(5) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_fstname1 <> "" Then
			strField(6) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_fstname1) & "'"
		Else
			strField(6) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_lstname1 <> "" Then
			strField(7) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_lstname1) & "'"
		Else
			strField(7) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_fstname2 <> "" Then
			strField(8) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_fstname2) & "'"
		Else
			strField(8) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_lstname2 <> "" Then
			strField(9) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_lstname2) & "'"
		Else
			strField(9) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_zip <> "" Then
			strField(10) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_zip) & "'"
		Else
			strField(10) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_addr1 <> "" Then
			strField(11) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_addr1) & "'"
		Else
			strField(11) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_addr2 <> "" Then
			strField(12) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_addr2) & "'"
		Else
			strField(12) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_addr3 <> "" Then
			strField(13) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_addr3) & "'"
		Else
			strField(13) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_tel <> "" Then
			strField(14) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_tel) & "'"
		Else
			strField(14) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_URL <> "" Then
			strField(15) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_URL) & "'"
		Else
			strField(15) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_date <> "" Then
			strField(16) = "#" & Mid(CSTSTD_struct.ik_cst_date, 1, 4) & "/" & Mid(CSTSTD_struct.ik_cst_date, 5, 2) & "/" & Mid(CSTSTD_struct.ik_cst_date, 7, 2) & "#"
		Else
			strField(16) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_memo <> "" Then
			strField(17) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_memo) & "'"
		Else
			strField(17) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_dm <> "" Then
			strField(18) = "'" & CSTSTD_struct.ik_cst_dm & "'"
		Else
			strField(18) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_groupcd <> "" Then
			strField(19) = "'" & com_ik_convSQL(CSTSTD_struct.ik_cst_groupcd) & "'"
		Else
			strField(19) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_billday <> "" Then
			strField(20) = "'" & CSTSTD_struct.ik_cst_billday & "'"
		Else
			strField(20) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_billflg <> "" Then
			strField(21) = "'" & CSTSTD_struct.ik_cst_billflg & "'"
		Else
			strField(21) = "NULL"
		End If

		If CSTSTD_struct.ik_cst_lstcntdate <> "" Then
			strField(22) = "#" & Mid(CSTSTD_struct.ik_cst_lstcntdate, 1, 4) & "/" & Mid(CSTSTD_struct.ik_cst_lstcntdate, 5, 2) & "/" & Mid(CSTSTD_struct.ik_cst_lstcntdate, 7, 2) & "#"
		Else
			strField(22) = "NULL"
		End If

		If CSTSTD_struct.ik_del_flg <> "" Then
			strField(23) = "'" & CSTSTD_struct.ik_del_flg & "'"
		Else
			strField(23) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO TTB_CSTSTD" & "(cst_cd,csttype_cd,cstpsnco_cd,pic_cd,mngbase_cd,cst_fstname1,cst_lstname1,cst_fstname2,cst_lstname2," & "cst_zip,cst_addr1,cst_addr2,cst_addr3,cst_tel,cst_URL,cst_date,cst_memo,cst_dm,cst_groupcd," & "cst_billday,cst_billday_chg,cst_billflg,cst_lstcntdate,del_flg,last_update,bill_out) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & strField(14) & "," & strField(15) & "," & strField(16) & "," & strField(17) & "," & strField(18) & "," & strField(19) & "," & strField(20) & ",NULL," & strField(21) & "," & strField(22) & "," & strField(23) & "," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ",NULL)" '10/31 列最後にNULLを追加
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
				chkErr_outErrCststd = outErrCststd(FileNo, chk)
				If chkErr_outErrCststd <> 0 Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラーが出たら処理を抜け出す
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrCststd = outErrCststd(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrCststd <> 0 Then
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
			rgsCststd = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsCststd = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

End Module
