' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_MGDSINF

	'--------------------------------------
	'概要
	'M-GDSINFファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/23 新規作成
	'--------------------------------------

	Private Const BYTELEN_GDSCD As Short = 5
	'商品コードのデータ型サイズ
	Private Const BYTELEN_GDSTYPEDCD As Short = 4
	'商品区分コードのデータ型サイズ
	Private Const BYTELEN_MAKERCD As Short = 4
	'メーカーコードのデータ型サイズ
	Private Const BYTELEN_GDSMODEL As Short = 30
	'商品機種コードのデータ型サイズ
	Private Const BYTELEN_GDSTYPE As Short = 30
	'商品タイプのデータ型サイズ
	Private Const BYTELEN_GDSCLR As Short = 30
	'商品カラーのデータ型サイズ
	Private Const BYTELEN_GDSYEAR As Short = 8
	'年式のデータ型サイズ
	Private Const BYTELEN_HMMODEL As Short = 7
	'社内機種のデータ型サイズ
	Private Const BYTELEN_HMTYPE As Short = 5
	'社内タイプのデータ型サイズ
	Private Const BYTELEN_HMHES As Short = 10
	'HES名のデータ型サイズ
	Private Const BYTELEN_GDSFRMHED As Short = 20
	'フレームナンバーHEADのデータ型サイズ
	Private Const BYTELEN_GDSENGHED As Short = 20
	'エンジンナンバーHEADのデータ型サイズ
	Private Const BYTELEN_GDSTED As Short = 4
	'排気量のデータ型サイズ
	Private Const BYTELEN_STDPRC As Short = 8
	'標準小売価格のデータ型サイズ
	Private Const BYTELEN_STDWSPRC As Short = 8
	'基本仕切価格のデータ型サイズ
	Private Const BYTELEN_CATCTGCD As Short = 4
	'カタログカテゴリコードのデータ型サイズ
	Private Const BYTELEN_STOEWCTGCD As Short = 4
	'自店カテゴリコードのデータ型サイズ
	Private Const BYTELEN_GDSRGTTYPECD As Short = 1
	'登録区分コードのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコードの総数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_MGDSINFST
	
		Public ik_record_id As String 'レコード識別
		Public ik_gds_cd As String '商品コード
		Public ik_gds_typecd As String '商品区分コード
		Public ik_maker_cd As String 'メーカーコード
		Public ik_gds_model As String '商品機種コード
		Public ik_gds_type As String '商品タイプ
		Public ik_gds_clr As String '商品カラー
		Public ik_gds_year As String '年式
		Public ik_hm_model As String '社内機種
		Public ik_hm_type As String '社内タイプ
		Public ik_hm_hes As String 'HES名
		Public ik_gds_frmhed As String 'フレームナンバーHEAD
		Public ik_gds_enghed As String 'エンジンナンバーHEAD
		Public ik_gds_ted As String '排気量
		Public ik_std_prc As String '電話番号
		Public ik_std_wsprc As String '標準小売価格
		Public ik_cat_ctgcd As String '基本仕切価格
		Public ik_store_ctgcd As String 'カタログカテゴリコード
		Public ik_gdsrgt_typecd As String '自店カテゴリコード
		Public ik_last_update As String '最終更新日時
	End Structure

	Private MGDSINF_struct As modZZ00_MGDSINF.IKO_MGDSINFST 'MGDSINFST型の変数宣言

	'--------------------------------------
	'概要
	'MGDSINF.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Public Function iko_MGdsinf() As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getMgdsinf As Short 'getMGdsinf関数のチェック
		Dim chkErr_chkMGdsinf As Short 'chkMGdsinf関数のチェック
		Dim chkErr_rgsMGdsinf As Short 'rgsMGdsinf関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim str As String = "" 'メッセージを格納
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ
		
		'MGDSINF.csvファイルがない時は呼び出し元に戻る
		If strCsvMGDSINF = "" Then
			Exit Function
		End If
		
		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0
		
		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount
		
		'MGDSINF.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvMGDSINF, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If
		
		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvMGDSINF
		
		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()
		
		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvMGDSINF, lngErrFileNo, strErrFileNm)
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
			
			'ＣＳＶファイルからIKO_MGDSINFST型変数にデータを格納する
			chkErr_getMgdsinf = getMGdsinf(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getMgdsinf <> 0 Then
				Exit Function
			End If
			
			'各入力データのチェック
			If chkErr_chkMGdsinf = chkMGdsinf(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkMGdsinf <> 0 Then
					Exit Function
				End If
				
				'項目数チェックのフラグを初期化
				intClmNumChk = 0
				
				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsMGdsinf = rgsMGdsinf(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsMGdsinf <> 0 Then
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
			iko_MGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_MGdsinf = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'MGDSINF_struct型の各メンバにＣＳＶファイルのレコードを読み込む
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
	
	Private Function getMGdsinf(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short
		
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
			getMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)

		'レコードの読み込み
		MGDSINF_struct.ik_record_id = strRec(0)
		MGDSINF_struct.ik_gds_cd = strRec(1)
		MGDSINF_struct.ik_gds_typecd = strRec(2)
		MGDSINF_struct.ik_maker_cd = strRec(3)
		MGDSINF_struct.ik_gds_model = strRec(4)
		MGDSINF_struct.ik_gds_type = strRec(5)
		MGDSINF_struct.ik_gds_clr = strRec(6)
		MGDSINF_struct.ik_gds_year = strRec(7)
		MGDSINF_struct.ik_hm_model = strRec(8)
		MGDSINF_struct.ik_hm_type = strRec(9)
		MGDSINF_struct.ik_hm_hes = strRec(10)
		MGDSINF_struct.ik_gds_frmhed = strRec(11)
		MGDSINF_struct.ik_gds_enghed = strRec(12)
		MGDSINF_struct.ik_gds_ted = strRec(13)
		MGDSINF_struct.ik_std_prc = strRec(14)
		MGDSINF_struct.ik_std_wsprc = strRec(15)
		MGDSINF_struct.ik_cat_ctgcd = strRec(16)
		MGDSINF_struct.ik_store_ctgcd = strRec(17)
		MGDSINF_struct.ik_gdsrgt_typecd = strRec(18)
		MGDSINF_struct.ik_last_update = strRec(19)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()

		'項目数チェック：ＣＳＶファイルのレコードの項目数が２０以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 19 Then
			intRtn = outErrMGdsinf(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			getMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getMGdsinf = SUCCESS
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
	
	Private Function outErrMGdsinf(ByRef FileNo As Integer, ByRef ErrComment As String) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'エラーファイルに出力
		FilePrintLine6(FileNo, MGDSINF_struct.ik_record_id & "," & MGDSINF_struct.ik_gds_cd & "," & MGDSINF_struct.ik_gds_typecd & "," & MGDSINF_struct.ik_maker_cd & "," & MGDSINF_struct.ik_gds_model & "," & MGDSINF_struct.ik_gds_type & "," & MGDSINF_struct.ik_gds_clr & "," & MGDSINF_struct.ik_gds_year & "," & MGDSINF_struct.ik_hm_model & "," & MGDSINF_struct.ik_hm_type & "," & MGDSINF_struct.ik_hm_hes & "," & MGDSINF_struct.ik_gds_frmhed & "," & MGDSINF_struct.ik_gds_enghed & "," & MGDSINF_struct.ik_gds_ted & "," & MGDSINF_struct.ik_std_prc & "," & MGDSINF_struct.ik_std_wsprc & "," & MGDSINF_struct.ik_cat_ctgcd & "," & MGDSINF_struct.ik_store_ctgcd & "," & MGDSINF_struct.ik_gdsrgt_typecd & "," & MGDSINF_struct.ik_last_update & ErrComment) 'エラー内容
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		lngErrRecordCount += 1
		
		'エラー処理
		If Err.Number <> 0 Then
			outErrMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrMGdsinf = SUCCESS
		End If
		
		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'MGDSINF_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'ChkFlg       , O , チェック結果の判定フラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function chkMGdsinf(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_outErrMGdsinf As Short 'outErrMGdsinf関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim intHanZenChk(6) As Short '半角全角チェックの結果を格納
		Dim NumChk(6) As Boolean 'ニューメリックチェックの結果を格納

		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkMGdsinf = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If
		
		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(MGDSINF_struct.ik_gds_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(MGDSINF_struct.ik_gds_typecd, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(MGDSINF_struct.ik_maker_cd, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(MGDSINF_struct.ik_gds_ted, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(MGDSINF_struct.ik_std_prc, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkStrCode(MGDSINF_struct.ik_std_wsprc, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrMGdsinf = outErrMGdsinf(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrMGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_cd) > BYTELEN_GDSCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_typecd) > BYTELEN_GDSTYPEDCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_maker_cd) > BYTELEN_MAKERCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_model) > BYTELEN_GDSMODEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_type) > BYTELEN_GDSTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_clr) > BYTELEN_GDSCLR Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_year) > BYTELEN_GDSYEAR Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_hm_model) > BYTELEN_HMMODEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_hm_type) > BYTELEN_HMTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_hm_hes) > BYTELEN_HMHES Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_frmhed) > BYTELEN_GDSFRMHED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_enghed) > BYTELEN_GDSENGHED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gds_ted) > BYTELEN_GDSTED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_std_prc) > BYTELEN_STDPRC Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_std_wsprc) > BYTELEN_STDWSPRC Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_cat_ctgcd) > BYTELEN_CATCTGCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_store_ctgcd) > BYTELEN_STOEWCTGCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(MGDSINF_struct.ik_gdsrgt_typecd) > BYTELEN_GDSRGTTYPECD Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrMGdsinf = outErrMGdsinf(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrMGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'入力データの属性チェック
		intRtn = com_chkNumeric(MGDSINF_struct.ik_gds_cd, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(MGDSINF_struct.ik_gds_typecd, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(MGDSINF_struct.ik_maker_cd, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(MGDSINF_struct.ik_gds_ted, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(MGDSINF_struct.ik_std_prc, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		intRtn = com_chkNumeric(MGDSINF_struct.ik_std_wsprc, NumChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If
		
		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Then
			
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			
			chkErr_outErrMGdsinf = outErrMGdsinf(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrMGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If
		
		'各チェックが正常ならOKを返す
		chkFlg = OK
		
		'エラー処理
		If Err.Number <> 0 Then
			chkMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkMGdsinf = SUCCESS
		End If
		
		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのMTB_MGDSINFテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'chkflg       , O , チェック結果を格納するフラグ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/23 新規作成
	'--------------------------------------
	
	Private Function rgsMGdsinf(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrMGdsinf As Short 'outErrMGdsinf関数のチェック
		Dim chk As String = "" 'キー重複エラーのコメント
		Dim strField(19) As String '空白チェック後の値を格納するための配列
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'空白があればNULLに変換する
		If MGDSINF_struct.ik_gds_cd <> "" Then
			strField(1) = MGDSINF_struct.ik_gds_cd
		Else
			strField(1) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_typecd <> "" Then
			strField(2) = MGDSINF_struct.ik_gds_typecd
		Else
			strField(2) = "NULL"
		End If

		If MGDSINF_struct.ik_maker_cd <> "" Then
			strField(3) = MGDSINF_struct.ik_maker_cd
		Else
			strField(3) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_model <> "" Then
			strField(4) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_model) & "'"
		Else
			strField(4) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_type <> "" Then
			strField(5) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_type) & "'"
		Else
			strField(5) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_clr <> "" Then
			strField(6) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_clr) & "'"
		Else
			strField(6) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_year <> "" Then
			strField(7) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_year) & "'"
		Else
			strField(7) = "NULL"
		End If

		If MGDSINF_struct.ik_hm_model <> "" Then
			strField(8) = "'" & com_ik_convSQL(MGDSINF_struct.ik_hm_model) & "'"
		Else
			strField(8) = "NULL"
		End If

		If MGDSINF_struct.ik_hm_type <> "" Then
			strField(9) = "'" & com_ik_convSQL(MGDSINF_struct.ik_hm_type) & "'"
		Else
			strField(9) = "NULL"
		End If

		If MGDSINF_struct.ik_hm_hes <> "" Then
			strField(10) = "'" & com_ik_convSQL(MGDSINF_struct.ik_hm_hes) & "'"
		Else
			strField(10) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_frmhed <> "" Then
			strField(11) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_frmhed) & "'"
		Else
			strField(11) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_enghed <> "" Then
			strField(12) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gds_enghed) & "'"
		Else
			strField(12) = "NULL"
		End If

		If MGDSINF_struct.ik_gds_ted <> "" Then
			strField(13) = MGDSINF_struct.ik_gds_ted
		Else
			strField(13) = "NULL"
		End If

		If MGDSINF_struct.ik_std_prc <> "" Then
			strField(14) = MGDSINF_struct.ik_std_prc
		Else
			strField(14) = "0"
		End If

		If MGDSINF_struct.ik_std_wsprc <> "" Then
			strField(15) = MGDSINF_struct.ik_std_wsprc
		Else
			strField(15) = "0"
		End If

		If MGDSINF_struct.ik_cat_ctgcd <> "" Then
			strField(16) = "'" & com_ik_convSQL(MGDSINF_struct.ik_cat_ctgcd) & "'"
		Else
			strField(16) = "NULL"
		End If

		If MGDSINF_struct.ik_store_ctgcd <> "" Then
			strField(17) = "'" & com_ik_convSQL(MGDSINF_struct.ik_store_ctgcd) & "'"
		Else
			strField(17) = "NULL"
		End If

		If MGDSINF_struct.ik_gdsrgt_typecd <> "" Then
			strField(18) = "'" & com_ik_convSQL(MGDSINF_struct.ik_gdsrgt_typecd) & "'"
		Else
			strField(18) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO MTB_GDSINF " & "(gds_cd,gds_typecd,maker_cd,gds_model,gds_type,gds_clr,gds_year,hm_model,hm_type,hm_hes," & "gds_frmhed,gds_enghed,gds_ted,std_prc,std_wsprc,cat_ctgcd,store_ctgcd,gdsrgt_typecd,last_update) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & strField(14) & "," & strField(15) & "," & strField(16) & "," & strField(17) & "," & strField(18) & "," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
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
				chkErr_outErrMGdsinf = outErrMGdsinf(FileNo, chk)
				If chkErr_outErrMGdsinf <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラーが出たら処理を抜け出す
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrMGdsinf = outErrMGdsinf(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrMGdsinf <> SUCCESS Then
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
			rgsMGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsMGdsinf = SUCCESS
		End If

		Err.Clear()
		
	End Function

End Module
