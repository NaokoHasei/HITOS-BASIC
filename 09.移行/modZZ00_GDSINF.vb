' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_GDSINF

	'--------------------------------------
	'概要
	'GDSINFファイルの移行処理モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/27 新規作成
	'--------------------------------------

	Private Const BYTELEN_CSTCD As Short = 10
	'お客様コードのデータ型サイズ
	Private Const BYTELEN_GDSUSEDCD As Short = 1
	'新中区分コードのデータ型サイズ
	Private Const BYTELEN_GDSTYPECD As Short = 4
	'商品区分コードのデータ型サイズ
	Private Const BYTELEN_GDSSALESTYPECD As Short = 1
	'自店他店区分コードのデータ型サイズ
	Private Const BYTELEN_MAKERCD As Short = 4
	'メーカーコードのデータ型サイズ
	Private Const BYTELEN_CATCTGCD As Short = 4
	'カタログカテゴリコードのデータ型サイズ
	Private Const BYTELEN_STORECTGCD As Short = 4
	'自店カテゴリコードのデータ型サイズ
	Private Const BYTELEN_GDSMODEL As Short = 30
	'商品機種のデータ型サイズ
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
	'フレームナンバーHEDのデータ型サイズ
	Private Const BYTELEN_GDSFRMNO As Short = 20
	'フレームナンバーのデータ型サイズ
	Private Const BYTELEN_GDSENGHED As Short = 20
	'エンジンナンバーHEDのデータ型サイズ
	Private Const BYTELEN_GDSENGNO As Short = 20
	'エンジンナンバーのデータ型サイズ
	Private Const BYTELEN_GDSTED As Short = 4
	'排気量のデータ型サイズ
	Private Const BYTELEN_GDSRGTAREA As Short = 16
	'登録番号（地区）のデータ型サイズ
	'///// 2002/4/13 修正-調整項目76-S /////
	Private Const BYTELEN_GDSRGTKANA As Short = 6
	'登録番号（かな）のデータ型サイズ
	Private Const BYTELEN_GDSRGTNO As Short = 8
	'登録番号（番号）のデータ型サイズ
	'///// 2002/4/13 修正-調整項目76-E /////
	Private Const BYTELEN_GDSSALESDATE As Short = 8
	'お買上年月日のデータ型サイズ
	Private Const BYTELEN_GDSSALESAMT As Short = 8
	'お買上金額のデータ型サイズ
	Private Const BYTELEN_GDSRGTDATE As Short = 8
	'登録年月日のデータ型サイズ
	Private Const BYTELEN_GDSRGTFSTDATE As Short = 8
	'初年度登録年月日のデータ型サイズ
	Private Const BYTELEN_GDSMOTLMT As Short = 8
	'車検期限のデータ型サイズ
	Private Const BYTELEN_GDSMILARGE As Short = 6
	'走行距離のデータ型サイズ
	Private Const BYTELEN_GDSCHKDATE As Short = 8
	'次回点検年月日のデータ型サイズ
	Private Const BYTELEN_GDSCALLMT As Short = 8
	'自賠責期限のデータ型サイズ
	Private Const BYTELEN_GDSCALFNCCO As Short = 4
	'自賠責保険会社のデータ型サイズ
	Private Const BYTELEN_GDSCALNO As Short = 15
	'自賠責証明書番号のデータ型サイズ
	Private Const BYTELEN_GDSOPTLMT As Short = 8
	'任意保険期限のデータ型サイズ
	Private Const BYTELEN_GDSOPTFNCCO As Short = 4
	'任意保険会社のデータ型サイズ
	Private Const BYTELEN_GDSOPTNO As Short = 15
	'任意保険証明書番号のデータ型サイズ
	Private Const BYTELEN_GDSTHFTLMT As Short = 8
	'盗難保険期限のデータ型サイズ
	Private Const BYTELEN_GDSTHFTFNCCO As Short = 4
	'盗難保険会社のデータ型サイズ
	Private Const BYTELEN_GDSTHFTNO As Short = 15
	'盗難保険証明書番号のデータ型サイズ
	Private Const BYTELEN_GDSCRMRGTNO As Short = 15
	'Ｇ防犯登録ナンバーのデータ型サイズ
	Private Const BYTELEN_GDSPICT As Short = 64
	'写真のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDSCD1 As Short = 4
	'その他１項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDS1 As Short = 30
	'その他１内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDSCD2 As Short = 4
	'その他２項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDS2 As Short = 30
	'その他２内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDSCD3 As Short = 4
	'その他３項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDS3 As Short = 30
	'その他３内容のデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDSCD4 As Short = 4
	'その他４項目名コードのデータ型サイズ
	Private Const BYTELEN_OPTHEDCONTGDS4 As Short = 30
	'その他４内容のデータ型サイズ
	Private Const BYTELEN_DELFLG As Short = 2
	'削除フラグのデータ型サイズ

	Private lngCsvFileNo As Integer 'ＣＳＶファイルオープン時のファイル番号
	Private lngErrFileNo As Integer 'エラーファイルオープン時のファイル番号
	Private strErrFileNm As String = "" 'エラーファイルのフルパス
	
	Private lngRecordCount As Integer '処理されたレコードの件数
	Private lngOKRecordCount As Integer '正常にMDBに格納されたレコード数
	Private lngErrRecordCount As Integer 'エラーレコードの総数
	
	Private lngOwnNm As Integer
	Private intClmNumChk As Short '項目チェック終了のフラグ
	
	Friend Structure IKO_GDSINFST
	
		Public ik_record_id As String 'レコード識別
		Public ik_cst_cd As String 'お客様コード
		Public ik_gds_usedcd As String '新中区分コード
		Public ik_gds_typecd As String '商品区分コード
		Public ik_gds_salestypecd As String '自店他店区分コード
		Public ik_maker_cd As String 'メーカーコード
		Public ik_cat_ctgcd As String 'カタログカテゴリコード
		Public ik_store_ctgcd As String '自店カテゴリコード
		Public ik_gds_model As String '商品機種
		Public ik_gds_type As String '商品タイプ
		Public ik_gds_clr As String '商品カラー
		Public ik_gds_year As String '年式
		Public ik_hm_model As String '社内機種
		Public ik_hm_type As String '社内タイプ
		Public ik_hm_hes As String 'HES名
		Public ik_gds_frmhed As String 'フレームナンバーHED
		Public ik_gds_frmno As String 'フレームナンバー
		Public ik_gds_enghed As String 'エンジンナンバーHED
		Public ik_gds_engno As String 'エンジンナンバー
		Public ik_gds_ted As String '排気量
		Public ik_gds_rgtarea As String '登録番号（地区）
		Public ik_gds_rgtkana As String '登録番号（かな）
		Public ik_gds_rgtno As String '登録番号（番号）
		Public ik_gds_salesdate As String 'お買上年月日
		Public ik_gds_salesamt As String 'お買上金額
		Public ik_gds_rgtdate As String '登録年月日
		Public ik_gds_rgtfstdate As String '初年度登録年月日
		Public ik_gds_motlmt As String '車検期限
		Public ik_gds_milarge As String '走行距離
		Public ik_gds_chkdate As String '次回点検年月日
		Public ik_gds_callmt As String '自賠責期限
		Public ik_gds_calfncco As String '自賠責保険会社
		Public ik_gds_calno As String '自賠責証明書番号
		Public ik_gds_optlmt As String '任意保険期限
		Public ik_gds_optfncco As String '任意保険会社
		Public ik_gds_optno As String '任意保険証明書番号
		Public ik_gds_thftlmt As String '盗難保険期限
		Public ik_gds_thftfncco As String '盗難保険会社
		Public ik_gds_thftno As String '盗難保険証明書番号
		Public ik_gds_crmrgtno As String 'Ｇ防犯登録ナンバー
		Public ik_gds_pict As String '写真
		Public ik_opthedcont_gdscd1 As String 'その他１項目名コード
		Public ik_opthedcont_gds1 As String 'その他１内容
		Public ik_opthedcont_gdscd2 As String 'その他２項目名コード
		Public ik_opthedcont_gds2 As String 'その他２内容
		Public ik_opthedcont_gdscd3 As String 'その他３項目名コード
		Public ik_opthedcont_gds3 As String 'その他３内容
		Public ik_opthedcont_gdscd4 As String 'その他４項目名コード
		Public ik_opthedcont_gds4 As String 'その他４内容
		Public ik_del_flg As String '削除フラグ
		Public ik_last_update As String '最終更新日時
	End Structure

	Private GDSINF_struct As modZZ00_GDSINF.IKO_GDSINFST 'GDSINFST型の変数宣言
	
	Private strSalesdate As String = "" 'お買い上げ年月日
	Private strRgtdate As String = "" '登録年月日

	'--------------------------------------
	'概要
	'GDSINF.CSVファイルの移行に関する主処理を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/27 新規作成
	'--------------------------------------
	
	Public Function iko_Gdsinf() As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim chkErr_opnCsvFile As Short 'opnCsvFile関数のチェック
		Dim chkErr_opnErrFile As Short 'opnErrFile関数のチェック
		Dim chkErr_CsvHeader As Short 'CsvHeader関数のチェック
		Dim chkErr_getGDSINF As Short 'getGdsinf関数のチェック
		Dim chkErr_chkGdsinf As Short 'chkGdsinf関数のチェック
		Dim chkErr_rgsGdsinf As Short 'rgsGdsinf関数のチェック
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim chkErr_chkGdsinfRe As Short 'chkGdsinfRe関数のチェック
		Dim chkErr_com_ReErrFile As Short 'com_ReErrFile関数のチェック
		
		Dim rst As ADODB.RecordSet = New ADODB.RecordSet() 'Recordsetオブジェクト
		Dim str As String = "" 'メッセージを格納する
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intHeaderChkFlg As Short 'ヘッダーの読み込みをチェックするフラグ
		Dim intAdoChkflg As Short 'ADOエラーをチェックするフラグ
		Dim intDataChkFlg As Short 'データチェック用フラグ
		Dim strSql As String = "SELECT Max(own_hstcd) AS OwnhstcdMax FROM HST_OWNHST" 'ＳＱＬ文を格納する

		'********** 11/09 追加 **********
		'Recordsetオブジェクトの作成
		
		'所有者履歴テーブルの最大値を取得するＳＱＬ文
		
		'Recordsetオブジェクトのパラメータの設定
		With rst
			.CursorLocation = ADODB.CursorLocationEnum.adUseClient
			.Open(strSql, cnn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, ADODB.CommandTypeEnum.adCmdText)
		End With

		'エラー処理
		If Err.Number <> 0 Then

			'オブジェクトのクローズと解放
			rst.Close()
			rst = Nothing

			iko_Gdsinf = FAILURE

			strErr = "エラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)

			Exit Function

		End If

		'所有者履歴番号の初期化
		If IsNull6(rst.Fields("OwnhstcdMax").Value) = False Then

			lngOwnNm = CInt(rst.Fields("OwnhstcdMax").Value) + 1

		Else

			lngOwnNm = 1

		End If

		'オブジェクトのクローズと解放
		rst.Close()
		rst = Nothing

		'******************************

		'GDSINF.csvファイルがない時は呼び出し元に戻る
		If strCsvGDSINF = "" Then
			Exit Function
		End If

		'レコードの正常終了件数と異常件数の初期化する
		lngOKRecordCount = 0
		lngErrRecordCount = 0

		'フォームに初期化したレコード正常処理件数を表示する
		frmIKO.Label1(10).Caption = lngOKRecordCount

		'GDSINF.csvをオープンする
		chkErr_opnCsvFile = com_opnFile(strCsvPath & "\" & strCsvGDSINF, lngCsvFileNo)
		If chkErr_opnCsvFile <> 0 Then
			Exit Function
		End If

		'フォームに現在処理しているファイル名を表示する
		frmIKO.Label1(2).Caption = strCsvGDSINF

		'処理に入ったファイル数に１を加算する
		intOkFileCnt += 1
		'画面に表示する
		frmIKO.Label1(3).Caption = intOkFileCnt
		DoEvents6()

		'エラーファイルをオープンする
		chkErr_opnErrFile = com_opnErrFile(strErrPath, strCsvGDSINF, lngErrFileNo, strErrFileNm)
		If chkErr_opnErrFile = FAILURE Then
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

			'ＣＳＶファイルからIKO_GDSINFST型変数にデータを格納する
			chkErr_getGDSINF = getGdsinf(lngCsvFileNo, lngErrFileNo, intClmNumChk)
			If chkErr_getGDSINF <> 0 Then
				Exit Function
			End If

			'各入力データのチェック
			If chkErr_chkGdsinf = chkGdsinf(lngErrFileNo, intDataChkFlg) Then
				If chkErr_chkGdsinf <> 0 Then
					Exit Function
				End If

				'項目数チェックのフラグを初期化
				intClmNumChk = 0

				If intDataChkFlg <> OFF Then
					'入力データのチェックがOKならデータをHITOSに格納する
					chkErr_rgsGdsinf = rgsGdsinf(lngErrFileNo, intAdoChkflg)
					If chkErr_rgsGdsinf <> 0 Then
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

		'********** 11/09 追加 **********
		'MTB_RGTAREAテーブルにINSERTする
		intRtn = rgsRgtarea()

		If intRtn = FAILURE Then

			strErr = "エラーが発生しました。" & ControlChars.Cr & "エラー内容：" & Err.Description

			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)

			Return FAILURE

		End If

		'********************************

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
			iko_Gdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			iko_Gdsinf = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'GDSINF_struct型の各メンバにＣＳＶファイルのレコードを読み込む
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

	Private Function getGdsinf(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef chkFlg As Short) As Short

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
			getGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		'格納された文字列を配列の各要素に振り分ける
		strRec = Split6(strRecData, ",", -1, CompareMethod.Binary)

		'レコードの読み込み処理
		GDSINF_struct.ik_record_id = strRec(0)
		GDSINF_struct.ik_cst_cd = strRec(1)
		GDSINF_struct.ik_gds_usedcd = strRec(2)
		GDSINF_struct.ik_gds_typecd = strRec(3)
		GDSINF_struct.ik_gds_salestypecd = strRec(4)
		GDSINF_struct.ik_maker_cd = strRec(5)
		GDSINF_struct.ik_cat_ctgcd = strRec(6)
		GDSINF_struct.ik_store_ctgcd = strRec(7)
		GDSINF_struct.ik_gds_model = strRec(8)
		GDSINF_struct.ik_gds_type = strRec(9)
		GDSINF_struct.ik_gds_clr = strRec(10)
		GDSINF_struct.ik_gds_year = strRec(11)
		GDSINF_struct.ik_hm_model = strRec(12)
		GDSINF_struct.ik_hm_type = strRec(13)
		GDSINF_struct.ik_hm_hes = strRec(14)
		GDSINF_struct.ik_gds_frmhed = strRec(15)
		GDSINF_struct.ik_gds_frmno = strRec(16)
		GDSINF_struct.ik_gds_enghed = strRec(17)
		GDSINF_struct.ik_gds_engno = strRec(18)
		GDSINF_struct.ik_gds_ted = strRec(19)
		GDSINF_struct.ik_gds_rgtarea = strRec(20)
		GDSINF_struct.ik_gds_rgtkana = strRec(21)
		GDSINF_struct.ik_gds_rgtno = strRec(22)
		GDSINF_struct.ik_gds_salesdate = strRec(23)
		GDSINF_struct.ik_gds_salesamt = strRec(24)
		GDSINF_struct.ik_gds_rgtdate = strRec(25)
		GDSINF_struct.ik_gds_rgtfstdate = strRec(26)
		GDSINF_struct.ik_gds_motlmt = strRec(27)
		GDSINF_struct.ik_gds_milarge = strRec(28)
		GDSINF_struct.ik_gds_chkdate = strRec(29)
		GDSINF_struct.ik_gds_callmt = strRec(30)
		GDSINF_struct.ik_gds_calfncco = strRec(31)
		GDSINF_struct.ik_gds_calno = strRec(32)
		GDSINF_struct.ik_gds_optlmt = strRec(33)
		GDSINF_struct.ik_gds_optfncco = strRec(34)
		GDSINF_struct.ik_gds_optno = strRec(35)
		GDSINF_struct.ik_gds_thftlmt = strRec(36)
		GDSINF_struct.ik_gds_thftfncco = strRec(37)
		GDSINF_struct.ik_gds_thftno = strRec(38)
		GDSINF_struct.ik_gds_crmrgtno = strRec(39)
		GDSINF_struct.ik_gds_pict = strRec(40)
		GDSINF_struct.ik_opthedcont_gdscd1 = strRec(41)
		GDSINF_struct.ik_opthedcont_gds1 = strRec(42)
		GDSINF_struct.ik_opthedcont_gdscd2 = strRec(43)
		GDSINF_struct.ik_opthedcont_gds2 = strRec(44)
		GDSINF_struct.ik_opthedcont_gdscd3 = strRec(45)
		GDSINF_struct.ik_opthedcont_gds3 = strRec(46)
		GDSINF_struct.ik_opthedcont_gdscd4 = strRec(47)
		GDSINF_struct.ik_opthedcont_gds4 = strRec(48)
		GDSINF_struct.ik_del_flg = strRec(49)
		GDSINF_struct.ik_last_update = strRec(50)

		'読み込んだ時点で処理件数に１を加える
		lngRecordCount += 1
		frmIKO.Label1(10).Caption = lngRecordCount
		DoEvents6()

		'項目数チェック：ＣＳＶファイルのレコードの項目数が５１以外の場合はエラーファイルに出力する
		If UBound6(strRec) <> 50 Then
			intRtn = outErrGdsinf(ErrFileNo, "---項目数に誤りがあります")
			chkFlg = OFF
			If intRtn <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'エラー処理
		If Err.Number <> 0 Then
			getGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			getGdsinf = SUCCESS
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

	Private Function outErrGdsinf(ByRef FileNo As Integer, ByRef ErrComment As String) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'エラーファイルに出力
		FilePrintLine6(FileNo, GDSINF_struct.ik_record_id & "," & GDSINF_struct.ik_cst_cd & "," & GDSINF_struct.ik_gds_usedcd & "," & GDSINF_struct.ik_gds_typecd & "," & GDSINF_struct.ik_gds_salestypecd & "," & GDSINF_struct.ik_maker_cd & "," & GDSINF_struct.ik_cat_ctgcd & "," & GDSINF_struct.ik_store_ctgcd & "," & GDSINF_struct.ik_gds_model & "," & GDSINF_struct.ik_gds_type & "," & GDSINF_struct.ik_gds_clr & "," & GDSINF_struct.ik_gds_year & "," & GDSINF_struct.ik_hm_model & "," & GDSINF_struct.ik_hm_type & "," & GDSINF_struct.ik_hm_hes & "," & GDSINF_struct.ik_gds_frmhed & "," & GDSINF_struct.ik_gds_frmno & "," & GDSINF_struct.ik_gds_enghed & "," & GDSINF_struct.ik_gds_engno & "," & GDSINF_struct.ik_gds_ted & "," & GDSINF_struct.ik_gds_rgtarea & "," & GDSINF_struct.ik_gds_rgtkana & "," & GDSINF_struct.ik_gds_rgtno & "," & GDSINF_struct.ik_gds_salesdate & "," & GDSINF_struct.ik_gds_salesamt & "," & GDSINF_struct.ik_gds_rgtdate & "," & GDSINF_struct.ik_gds_rgtfstdate & "," & GDSINF_struct.ik_gds_motlmt & "," & GDSINF_struct.ik_gds_milarge & "," & GDSINF_struct.ik_gds_chkdate & "," & GDSINF_struct.ik_gds_callmt & "," & GDSINF_struct.ik_gds_calfncco & "," & GDSINF_struct.ik_gds_calno & "," & GDSINF_struct.ik_gds_optlmt & "," & GDSINF_struct.ik_gds_optfncco & "," & GDSINF_struct.ik_gds_optno & "," & GDSINF_struct.ik_gds_thftlmt & "," & GDSINF_struct.ik_gds_thftfncco & "," & GDSINF_struct.ik_gds_thftno & "," & GDSINF_struct.ik_gds_crmrgtno & "," & GDSINF_struct.ik_gds_pict & "," & GDSINF_struct.ik_opthedcont_gdscd1 & "," & GDSINF_struct.ik_opthedcont_gds1 & "," & GDSINF_struct.ik_opthedcont_gdscd2 & "," & GDSINF_struct.ik_opthedcont_gds2 & "," & GDSINF_struct.ik_opthedcont_gdscd3 & "," & GDSINF_struct.ik_opthedcont_gds3 & "," & GDSINF_struct.ik_opthedcont_gdscd4 & "," & GDSINF_struct.ik_opthedcont_gds4 & "," & GDSINF_struct.ik_del_flg & "," & GDSINF_struct.ik_last_update & ErrComment) 'エラー内容

		'エラー処理
		If Err.Number <> 0 Then
			outErrGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		lngErrRecordCount += 1

		'エラー処理
		If Err.Number <> 0 Then
			outErrGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			outErrGdsinf = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'GDSINF_struct型の各メンバに読み込まれたデータの、全角/半角チェック、
	'レングスチェック（バイト単位）、属性チェック（ニューメリック）を行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイルオープン時に取得したファイル番号
	'chkFlg       , O , チェック結果を格納する
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/28 新規作成
	'--------------------------------------

	Private Function chkGdsinf(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim chkErr_outErrGdsinf As Short 'outErrGdsinf関数のチェック
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		Dim intHanZenChk(30) As Short '半角全角チェックの結果を格納
		Dim NumChk(21) As Boolean 'ニューメリックチェックの結果を格納

		'項目数チェックに異常があれば他のチェックは必要ないので関数を抜ける
		If intClmNumChk = OFF Then
			chkGdsinf = SUCCESS
			'チェックが異常であればOFFを返す
			chkFlg = OFF
			Exit Function
		End If

		'入力データの全角/半角チェック
		intRtn = com_chkStrCode(GDSINF_struct.ik_cst_cd, intHanZenChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_usedcd, intHanZenChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_typecd, intHanZenChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_salestypecd, intHanZenChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_maker_cd, intHanZenChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_frmhed, intHanZenChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_frmno, intHanZenChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_enghed, intHanZenChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_engno, intHanZenChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_ted, intHanZenChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_rgtno, intHanZenChk(11))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_salesdate, intHanZenChk(12))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_salesamt, intHanZenChk(13))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_rgtdate, intHanZenChk(14))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_rgtfstdate, intHanZenChk(15))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_motlmt, intHanZenChk(16))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_milarge, intHanZenChk(17))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_chkdate, intHanZenChk(18))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_callmt, intHanZenChk(19))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_calno, intHanZenChk(20))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_optlmt, intHanZenChk(21))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_optno, intHanZenChk(22))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_thftlmt, intHanZenChk(23))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_thftno, intHanZenChk(24))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_gds_crmrgtno, intHanZenChk(25))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_opthedcont_gdscd1, intHanZenChk(26))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_opthedcont_gdscd2, intHanZenChk(27))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_opthedcont_gdscd3, intHanZenChk(28))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_opthedcont_gdscd4, intHanZenChk(29))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkStrCode(GDSINF_struct.ik_del_flg, intHanZenChk(30))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		If intHanZenChk(1) <> HANKAKU Or intHanZenChk(2) <> HANKAKU Or intHanZenChk(3) <> HANKAKU Or intHanZenChk(4) <> HANKAKU Or intHanZenChk(5) <> HANKAKU Or intHanZenChk(6) <> HANKAKU Or intHanZenChk(7) <> HANKAKU Or intHanZenChk(8) <> HANKAKU Or intHanZenChk(9) <> HANKAKU Or intHanZenChk(10) <> HANKAKU Or intHanZenChk(11) <> HANKAKU Or intHanZenChk(12) <> HANKAKU Or intHanZenChk(13) <> HANKAKU Or intHanZenChk(14) <> HANKAKU Or intHanZenChk(15) <> HANKAKU Or intHanZenChk(16) <> HANKAKU Or intHanZenChk(17) <> HANKAKU Or intHanZenChk(18) <> HANKAKU Or intHanZenChk(19) <> HANKAKU Or intHanZenChk(20) <> HANKAKU Or intHanZenChk(21) <> HANKAKU Or intHanZenChk(22) <> HANKAKU Or intHanZenChk(23) <> HANKAKU Or intHanZenChk(24) <> HANKAKU Or intHanZenChk(25) <> HANKAKU Or intHanZenChk(26) <> HANKAKU Or intHanZenChk(27) <> HANKAKU Or intHanZenChk(28) <> HANKAKU Or intHanZenChk(29) <> HANKAKU Or intHanZenChk(30) <> HANKAKU Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF
			chkErr_outErrGdsinf = outErrGdsinf(FileNo, "---半角全角チェックで誤りのあるデータがあります")
			If chkErr_outErrGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'レングスチェック：入力データバイト数＞テーブルのカラムバイト数
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_cst_cd) > BYTELEN_CSTCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_usedcd) > BYTELEN_GDSUSEDCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_typecd) > BYTELEN_GDSTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_salestypecd) > BYTELEN_GDSSALESTYPECD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_maker_cd) > BYTELEN_MAKERCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_cat_ctgcd) > BYTELEN_CATCTGCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_store_ctgcd) > BYTELEN_STORECTGCD Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_model) > BYTELEN_GDSMODEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_type) > BYTELEN_GDSTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_clr) > BYTELEN_GDSCLR Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_year) > BYTELEN_GDSYEAR Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_hm_model) > BYTELEN_HMMODEL Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_hm_type) > BYTELEN_HMTYPE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_hm_hes) > BYTELEN_HMHES Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_frmhed) > BYTELEN_GDSFRMHED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_frmno) > BYTELEN_GDSFRMNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_enghed) > BYTELEN_GDSENGHED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_engno) > BYTELEN_GDSENGNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_ted) > BYTELEN_GDSTED Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_rgtarea) > BYTELEN_GDSRGTAREA Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_rgtkana) > BYTELEN_GDSRGTKANA Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_rgtno) > BYTELEN_GDSRGTNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_salesdate) > BYTELEN_GDSSALESDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_salesamt) > BYTELEN_GDSSALESAMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_rgtdate) > BYTELEN_GDSRGTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_rgtfstdate) > BYTELEN_GDSRGTFSTDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_motlmt) > BYTELEN_GDSMOTLMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_milarge) > BYTELEN_GDSMILARGE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_chkdate) > BYTELEN_GDSCHKDATE Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_callmt) > BYTELEN_GDSCALLMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_calfncco) > BYTELEN_GDSCALFNCCO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_calno) > BYTELEN_GDSCALNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_optlmt) > BYTELEN_GDSOPTLMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_optfncco) > BYTELEN_GDSOPTFNCCO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_optno) > BYTELEN_GDSOPTNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_thftlmt) > BYTELEN_GDSTHFTLMT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_thftfncco) > BYTELEN_GDSTHFTFNCCO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_thftno) > BYTELEN_GDSTHFTNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_crmrgtno) > BYTELEN_GDSCRMRGTNO Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_gds_pict) > BYTELEN_GDSPICT Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gdscd1) > BYTELEN_OPTHEDCONTGDSCD1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gds1) > BYTELEN_OPTHEDCONTGDS1 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gdscd2) > BYTELEN_OPTHEDCONTGDSCD2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gds2) > BYTELEN_OPTHEDCONTGDS2 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gdscd3) > BYTELEN_OPTHEDCONTGDSCD3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gds3) > BYTELEN_OPTHEDCONTGDS3 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gdscd4) > BYTELEN_OPTHEDCONTGDSCD4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_opthedcont_gds4) > BYTELEN_OPTHEDCONTGDS4 Or System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(GDSINF_struct.ik_del_flg) > BYTELEN_DELFLG Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF

			chkErr_outErrGdsinf = outErrGdsinf(FileNo, "---レコード長に誤りのあるデータがあります")
			If chkErr_outErrGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'入力データの属性チェック
		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_usedcd, NumChk(1))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_typecd, NumChk(2))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_salestypecd, NumChk(3))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_ted, NumChk(4))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_rgtno, NumChk(5))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_salesdate, NumChk(6))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_salesamt, NumChk(7))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_rgtdate, NumChk(8))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_rgtfstdate, NumChk(9))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_motlmt, NumChk(10))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_milarge, NumChk(11))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_chkdate, NumChk(12))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_callmt, NumChk(13))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_optlmt, NumChk(14))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_gds_thftlmt, NumChk(15))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_opthedcont_gdscd1, NumChk(16))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_opthedcont_gdscd2, NumChk(17))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_opthedcont_gdscd3, NumChk(18))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_opthedcont_gdscd4, NumChk(19))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_del_flg, NumChk(20))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		intRtn = com_chkNumeric(GDSINF_struct.ik_maker_cd, NumChk(21))
		If intRtn <> SUCCESS Then
			Return FAILURE
		End If

		If NumChk(1) = False Or NumChk(2) = False Or NumChk(3) = False Or NumChk(4) = False Or NumChk(5) = False Or NumChk(6) = False Or NumChk(7) = False Or NumChk(8) = False Or NumChk(9) = False Or NumChk(10) = False Or NumChk(11) = False Or NumChk(12) = False Or NumChk(13) = False Or NumChk(14) = False Or NumChk(15) = False Or NumChk(16) = False Or NumChk(17) = False Or NumChk(18) = False Or NumChk(19) = False Or NumChk(20) = False Or NumChk(21) = False Then

			'チェックが異常であればOFFを返す
			chkFlg = OFF

			chkErr_outErrGdsinf = outErrGdsinf(FileNo, "---数値項目に誤りのあるデータがあります")
			If chkErr_outErrGdsinf <> SUCCESS Then
				Return FAILURE
			End If
			Return SUCCESS
		End If

		'各チェックが正常ならOKを返す
		chkFlg = OK

		'エラー処理
		If Err.Number <> 0 Then
			chkGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			chkGdsinf = SUCCESS
		End If

		Err.Clear()
	End Function

	'--------------------------------------
	'概要
	'データをHITOSのTTB_GDSINFテーブルに格納する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I , ファイル番号
	'chkFlg       , O , チェック結果を格納するフラグ
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/28 新規作成
	'--------------------------------------

	Private Function rgsGdsinf(ByRef FileNo As Integer, ByRef chkFlg As Short) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim cmd As New ADODB.Command 'Commandオブジェクト
		Dim strSql As String = "" 'SQL文を格納する
		Dim chkErr_outErrGdsinf As Short 'outErrGdsinf関数のチェック
		Dim chkErr_rgsOwnhst As Short 'rgsOwnhst関数のチェック
		Dim chk As String = "" 'メッセージを格納する
		Dim intRtn As Short	'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		Dim strField(49) As String 'GDSINF_struct型の各メンバを格納する配列

		'空白があればNULLに変換する
		If GDSINF_struct.ik_cst_cd <> "" Then
			strField(1) = "'0" & com_ik_convSQL(GDSINF_struct.ik_cst_cd) & "'"
		Else
			strField(1) = "NULL"
		End If

		If GDSINF_struct.ik_gds_usedcd <> "" Then
			strField(2) = "'" & GDSINF_struct.ik_gds_usedcd & "'"
		Else
			strField(2) = "NULL"
		End If

		If GDSINF_struct.ik_gds_typecd <> "" Then
			strField(3) = GDSINF_struct.ik_gds_typecd
		Else
			strField(3) = "NULL"
		End If

		If GDSINF_struct.ik_gds_salestypecd <> "" Then
			strField(4) = "'" & GDSINF_struct.ik_gds_salestypecd & "'"
		Else
			strField(4) = "NULL"
		End If

		If GDSINF_struct.ik_maker_cd <> "" Then
			strField(5) = GDSINF_struct.ik_maker_cd
		Else
			strField(5) = "NULL"
		End If

		If GDSINF_struct.ik_cat_ctgcd <> "" Then
			strField(6) = "'" & com_ik_convSQL(GDSINF_struct.ik_cat_ctgcd) & "'"
		Else
			strField(6) = "NULL"
		End If

		If GDSINF_struct.ik_store_ctgcd <> "" Then
			strField(7) = "'" & com_ik_convSQL(GDSINF_struct.ik_store_ctgcd) & "'"
		Else
			strField(7) = "NULL"
		End If

		If GDSINF_struct.ik_gds_model <> "" Then
			strField(8) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_model) & "'"
		Else
			strField(8) = "NULL"
		End If

		If GDSINF_struct.ik_gds_type <> "" Then
			strField(9) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_type) & "'"
		Else
			strField(9) = "NULL"
		End If

		If GDSINF_struct.ik_gds_clr <> "" Then
			strField(10) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_clr) & "'"
		Else
			strField(10) = "NULL"
		End If

		If GDSINF_struct.ik_gds_year <> "" Then
			strField(11) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_year) & "'"
		Else
			strField(11) = "NULL"
		End If

		If GDSINF_struct.ik_hm_model <> "" Then
			strField(12) = "'" & com_ik_convSQL(GDSINF_struct.ik_hm_model) & "'"
		Else
			strField(12) = "NULL"
		End If

		If GDSINF_struct.ik_hm_type <> "" Then
			strField(13) = "'" & com_ik_convSQL(GDSINF_struct.ik_hm_type) & "'"
		Else
			strField(13) = "NULL"
		End If

		If GDSINF_struct.ik_hm_hes <> "" Then
			strField(14) = "'" & com_ik_convSQL(GDSINF_struct.ik_hm_hes) & "'"
		Else
			strField(14) = "NULL"
		End If

		If GDSINF_struct.ik_gds_frmhed <> "" Then
			strField(15) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_frmhed) & "'"
		Else
			strField(15) = "NULL"
		End If

		If GDSINF_struct.ik_gds_frmno <> "" Then
			strField(16) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_frmno) & "'"
		Else
			strField(16) = "NULL"
		End If

		If GDSINF_struct.ik_gds_enghed <> "" Then
			strField(17) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_enghed) & "'"
		Else
			strField(17) = "NULL"
		End If

		If GDSINF_struct.ik_gds_engno <> "" Then
			strField(18) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_engno) & "'"
		Else
			strField(18) = "NULL"
		End If

		If GDSINF_struct.ik_gds_ted <> "" Then
			strField(19) = GDSINF_struct.ik_gds_ted
		Else
			strField(19) = "NULL"
		End If

		If GDSINF_struct.ik_gds_rgtarea <> "" Then
			strField(20) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_rgtarea) & "'"
		Else
			strField(20) = "NULL"
		End If

		If GDSINF_struct.ik_gds_rgtkana <> "" Then
			strField(21) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_rgtkana) & "'"
		Else
			strField(21) = "NULL"
		End If

		If GDSINF_struct.ik_gds_rgtno <> "" Then
			strField(22) = "'" & GDSINF_struct.ik_gds_rgtno & "'"
		Else
			strField(22) = "NULL"
		End If

		If GDSINF_struct.ik_gds_salesdate <> "" Then
			strField(23) = "#" & Mid(GDSINF_struct.ik_gds_salesdate, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_salesdate, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_salesdate, 7, 2) & "#"
			strSalesdate = strField(23)
		Else
			strField(23) = "NULL"
			strSalesdate = strField(23)
		End If

		If GDSINF_struct.ik_gds_salesamt <> "" Then
			strField(24) = GDSINF_struct.ik_gds_salesamt
		Else
			strField(24) = "NULL"
		End If

		If GDSINF_struct.ik_gds_rgtdate <> "" Then
			strField(25) = "#" & Mid(GDSINF_struct.ik_gds_rgtdate, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_rgtdate, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_rgtdate, 7, 2) & "#"
			strRgtdate = strField(25)
		Else
			strField(25) = "NULL"
			strRgtdate = strField(25)
		End If

		If GDSINF_struct.ik_gds_rgtfstdate <> "" Then
			strField(26) = "#" & Mid(GDSINF_struct.ik_gds_rgtfstdate, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_rgtfstdate, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_rgtfstdate, 7, 2) & "#"
		Else
			strField(26) = "NULL"
		End If

		If GDSINF_struct.ik_gds_motlmt <> "" Then
			strField(27) = "#" & Mid(GDSINF_struct.ik_gds_motlmt, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_motlmt, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_motlmt, 7, 2) & "#"
		Else
			strField(27) = "NULL"
		End If

		If GDSINF_struct.ik_gds_milarge <> "" Then
			strField(28) = "'" & GDSINF_struct.ik_gds_milarge & "'"
		Else
			strField(28) = "NULL"
		End If

		If GDSINF_struct.ik_gds_chkdate <> "" Then
			strField(29) = "#" & Mid(GDSINF_struct.ik_gds_chkdate, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_chkdate, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_chkdate, 7, 2) & "#"
		Else
			strField(29) = "NULL"
		End If

		If GDSINF_struct.ik_gds_callmt <> "" Then
			strField(30) = "#" & Mid(GDSINF_struct.ik_gds_callmt, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_callmt, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_callmt, 7, 2) & "#"
		Else
			strField(30) = "NULL"
		End If

		If GDSINF_struct.ik_gds_calfncco <> "" Then
			strField(31) = com_ik_convSQL(GDSINF_struct.ik_gds_calfncco)
		Else
			strField(31) = "NULL"
		End If

		If GDSINF_struct.ik_gds_calno <> "" Then
			strField(32) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_calno) & "'"
		Else
			strField(32) = "NULL"
		End If

		If GDSINF_struct.ik_gds_optlmt <> "" Then
			strField(33) = "#" & Mid(GDSINF_struct.ik_gds_optlmt, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_optlmt, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_optlmt, 7, 2) & "#"
		Else
			strField(33) = "NULL"
		End If

		If GDSINF_struct.ik_gds_optfncco <> "" Then
			strField(34) = com_ik_convSQL(GDSINF_struct.ik_gds_optfncco)
		Else
			strField(34) = "NULL"
		End If

		If GDSINF_struct.ik_gds_optno <> "" Then
			strField(35) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_optno) & "'"
		Else
			strField(35) = "NULL"
		End If

		If GDSINF_struct.ik_gds_thftlmt <> "" Then
			strField(36) = "#" & Mid(GDSINF_struct.ik_gds_thftlmt, 1, 4) & "/" & Mid(GDSINF_struct.ik_gds_thftlmt, 5, 2) & "/" & Mid(GDSINF_struct.ik_gds_thftlmt, 7, 2) & "#"
		Else
			strField(36) = "NULL"
		End If

		If GDSINF_struct.ik_gds_thftfncco <> "" Then
			strField(37) = com_ik_convSQL(GDSINF_struct.ik_gds_thftfncco)
		Else
			strField(37) = "NULL"
		End If

		If GDSINF_struct.ik_gds_thftno <> "" Then
			strField(38) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_thftno) & "'"
		Else
			strField(38) = "NULL"
		End If

		If GDSINF_struct.ik_gds_crmrgtno <> "" Then
			strField(39) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_crmrgtno) & "'"
		Else
			strField(39) = "NULL"
		End If

		If GDSINF_struct.ik_gds_pict <> "" Then
			strField(40) = "'" & com_ik_convSQL(GDSINF_struct.ik_gds_pict) & "'"
		Else
			strField(40) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gdscd1 <> "" Then
			strField(41) = GDSINF_struct.ik_opthedcont_gdscd1
		Else
			strField(41) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gds1 <> "" Then
			strField(42) = "'" & com_ik_convSQL(GDSINF_struct.ik_opthedcont_gds1) & "'"
		Else
			strField(42) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gdscd2 <> "" Then
			strField(43) = GDSINF_struct.ik_opthedcont_gdscd2
		Else
			strField(43) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gds2 <> "" Then
			strField(44) = "'" & com_ik_convSQL(GDSINF_struct.ik_opthedcont_gds2) & "'"
		Else
			strField(44) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gdscd3 <> "" Then
			strField(45) = GDSINF_struct.ik_opthedcont_gdscd3
		Else
			strField(45) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gds3 <> "" Then
			strField(46) = "'" & com_ik_convSQL(GDSINF_struct.ik_opthedcont_gds3) & "'"
		Else
			strField(46) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gdscd4 <> "" Then
			strField(47) = GDSINF_struct.ik_opthedcont_gdscd4
		Else
			strField(47) = "NULL"
		End If

		If GDSINF_struct.ik_opthedcont_gds4 <> "" Then
			strField(48) = "'" & com_ik_convSQL(GDSINF_struct.ik_opthedcont_gds4) & "'"
		Else
			strField(48) = "NULL"
		End If

		If GDSINF_struct.ik_del_flg <> "" Then
			strField(49) = "'" & GDSINF_struct.ik_del_flg & "'"
		Else
			strField(49) = "NULL"
		End If

		'///// 2002/02/21 修正-S /////
		strSql = "INSERT INTO TTB_GDSINF" & "(cst_cd,gds_usedcd,gds_typecd,gds_salestypecd,maker_cd,cat_ctgcd,store_ctgcd,gds_model,gds_type,gds_clr,gds_year," & "hm_model,hm_type,hm_hes,gds_frmhed,gds_frmno,gds_enghed,gds_engno,gds_ted,gds_rgtarea,gds_rgtkana,gds_rgtno," & "gds_salesdate,gds_salesamt,gds_rgtdate,gds_rgtfstdate,gds_motlmt,gds_milarge,gds_chkdate,gds_callmt,gds_calfncco," & "gds_calno,gds_optlmt,gds_optfncco,gds_optno,gds_thftlmt,gds_thftfncco,gds_thftno,gds_crmrgtno,gds_pict," & "opthedcont_gdscd1,opthedcont_gds1,opthedcont_gdscd2,opthedcont_gds2," & "opthedcont_gdscd3,opthedcont_gds3,opthedcont_gdscd4,opthedcont_gds4,del_flg,last_update) " & "VALUES(" & strField(1) & "," & strField(2) & "," & strField(3) & "," & strField(4) & "," & strField(5) & "," & strField(6) & "," & strField(7) & "," & strField(8) & "," & strField(9) & "," & strField(10) & "," & strField(11) & "," & strField(12) & "," & strField(13) & "," & strField(14) & "," & strField(15) & "," & strField(16) & "," & strField(17) & "," & strField(18) & "," & strField(19) & "," & strField(20) & "," & strField(21) & "," & strField(22) & "," & strField(23) & "," & strField(24) & "," & strField(25) & "," & strField(26) & "," & strField(27) & "," & strField(28) & "," & strField(29) & "," & strField(30) & "," & strField(31) & "," & strField(32) & "," & strField(33) & "," & strField(34) & "," & strField(35) & "," & strField(36) & "," & strField(37) & "," & strField(38) & "," & strField(39) & "," & strField(40) & "," & strField(41) & "," & strField(42) & "," & strField(43) & "," & strField(44) & "," & strField(45) & "," & strField(46) & "," & strField(47) & "," & strField(48) & "," & strField(49) & "," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
		'///// 2002/02/21 修正-E /////

		'Commandオブジェクトの作成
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
				chkErr_outErrGdsinf = outErrGdsinf(FileNo, chk)
				If chkErr_outErrGdsinf <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
			End If
			'キー重複エラーが出たときの処理
			If cnn.Errors(0).SQLState = 3022 Then
				chk = ("---キー重複のレコードです")
				'エラーファイルに出力する
				chkErr_outErrGdsinf = outErrGdsinf(FileNo, chk)
				If chkErr_outErrGdsinf <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
			Else
				'その他のADOのエラーが出たときはエラーの内容をエラーファイルのレコードの後に出力する
				chkErr_outErrGdsinf = outErrGdsinf(FileNo, "---" & cnn.Errors(0).Description)
				If chkErr_outErrGdsinf <> SUCCESS Then
					Return FAILURE
				End If
				Return SUCCESS
				'キー重複エラー以外のADOエラーが出ても処理を抜け出す
			End If
		End If

		'ADOエラーが出なければOKを返す
		chkFlg = OK

		'車両情報より所有者履歴テーブルを1レコード作成する
		chkErr_rgsOwnhst = rgsOwnhst()
		If chkErr_rgsOwnhst <> 0 Then
			Return FAILURE
		End If

		'エラー処理
		If Err.Number <> 0 Then
			rgsGdsinf = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsGdsinf = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'車両情報より所有者履歴テーブルを１レコード作成する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/09/03 新規作成
	'--------------------------------------

	Private Function rgsOwnhst() As Short

		Dim cmdOwnhst As New ADODB.Command '所有者履歴のINSERTのためのCommandオブジェクト
		Dim rst As ADODB.Recordset 'Recordsetオブジェクト

		Dim strCstcd As String = ""	'お客様コードを格納する
		Dim strCst As String = "" 'お客様姓とお客様名の値を取得するためのSQL文
		Dim strOwnhstSql As String = ""	'HST_OWNHSTテーブルにデータをINSERTするSQL文を格納する

		Dim strOwnhstcd As String = "" '所有者履歴番号

		Dim strFst As String = "" 'お客様姓
		Dim strLst As String = "" 'お客様名

		Dim intRtn As Short	'リターンコード
		Dim chk As String = "" 'メッセージを格納する
		Dim strErr As String = "" 'システムエラーのメッセージ内容

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		'お客様コードが空白かどうかのチェック
		If GDSINF_struct.ik_cst_cd <> "" Or GDSINF_struct.ik_cst_cd <> Null6 Then
			'お客様コードの取得
			strCstcd = "0" & GDSINF_struct.ik_cst_cd
		Else
			Return SUCCESS
		End If

		'Recordsetオブジェクトの作成
		rst = New ADODB.Recordset()

		'TTB_CSTSTDテーブルからお客様姓とお客様名の値を取得する｡
		strCst = "SELECT cst_fstname1,cst_lstname1 FROM TTB_CSTSTD WHERE TTB_CSTSTD.cst_cd ='" & strCstcd & "'"

		'Recordsetオブジェクトのパラメータの設定
		With rst
			.CursorLocation = ADODB.CursorLocationEnum.adUseClient
			.Open(strCst, cnn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, ADODB.CommandTypeEnum.adCmdText)
		End With

		'TTB_CSTSTDテーブルに該当するレコードがない時は処理を抜ける
		If rst.EOF Then
			rst.Close()
			Return SUCCESS
		End If

		'お客様姓、お客様名をレコードセットから変数に格納する
		If IsNull6(rst.Fields("cst_fstname1").Value) Or rst.Fields("cst_fstname1").Value = "" Then
			strFst = "NULL"
		Else
			strFst = "'" & com_ik_convSQL(ByVal6(rst.Fields("cst_fstname1").Value)) & "'"
		End If

		If IsNull6(rst.Fields("cst_lstname1").Value) Or rst.Fields("cst_lstname1").Value = "" Then
			strLst = "NULL"
		Else
			strLst = "'" & com_ik_convSQL(ByVal6(rst.Fields("cst_lstname1").Value)) & "'"
		End If

		'所有者履歴番号を０詰めで格納する
		strOwnhstcd = CStr(Format6(lngOwnNm, "0000000000"))

		'HST_OWNHSTテーブルの所有開始年月日の条件判定
		If GDSINF_struct.ik_gds_salesdate <> "" Then
			'///// 2002/02/21 修正-S /////
			strOwnhstSql = "INSERT INTO HST_OWNHST" & "(own_hstcd,own_frmhed,own_frmno,cst_cd,cst_fstname1,cst_lstname1," & "own_strdate,own_enddate,del_flg,last_update) " & "VALUES('" & strOwnhstcd & "','" & GDSINF_struct.ik_gds_frmhed & "','" & GDSINF_struct.ik_gds_frmno & "','" & strCstcd & "'," & strFst & "," & strLst & "," & strSalesdate & ",NULL,'" & "0" & "'," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
			'///// 2002/02/21 修正-E /////

			'車両情報のお買上日が空白の時は車両情報の登録年月日をINSERTする
		ElseIf GDSINF_struct.ik_gds_rgtdate <> "" Then
			'///// 2002/02/21 修正-S /////
			strOwnhstSql = "INSERT INTO HST_OWNHST" & "(own_hstcd,own_frmhed,own_frmno,cst_cd,cst_fstname1,cst_lstname1," & "own_strdate,own_enddate,del_flg,last_update) " & "VALUES('" & strOwnhstcd & "','" & GDSINF_struct.ik_gds_frmhed & "','" & GDSINF_struct.ik_gds_frmno & "','" & strCstcd & "'," & strFst & "," & strLst & "," & strRgtdate & ",NULL,'" & "0" & "'," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
			'///// 2002/02/21 修正-E /////

		Else
			'///// 2002/02/21 修正-S /////
			strOwnhstSql = "INSERT INTO HST_OWNHST" & "(own_hstcd,own_frmhed,own_frmno,cst_cd,cst_fstname1,cst_lstname1," & "own_strdate,own_enddate,del_flg,last_update) " & "VALUES('" & strOwnhstcd & "','" & GDSINF_struct.ik_gds_frmhed & "','" & GDSINF_struct.ik_gds_frmno & "','" & strCstcd & "'," & strFst & "," & strLst & "," & "#1900/01/01#" & ",NULL,'" & "0" & "'," & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#" & ")"
			'///// 2002/02/21 修正-E /////
		End If
		'Commandオブジェクトの作成
		cmdOwnhst.ActiveConnection = cnn

		'Commandオブジェクトのパラメータの設定
		cmdOwnhst.CommandText = strOwnhstSql
		cmdOwnhst.CommandType = ADODB.CommandTypeEnum.adCmdText
		'ＳＱＬ文の実行
		cmdOwnhst.Execute()

		'エラー処理
		If Err.Number <> 0 Then
			rgsOwnhst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		cmdOwnhst = Nothing

		'所有者履歴番号を１進める
		lngOwnNm += 1

		'エラー処理
		If Err.Number <> 0 Then
			rgsOwnhst = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			rgsOwnhst = SUCCESS
		End If

		Err.Clear()

	End Function

	'--------------------------------------
	'概要
	'データをHITOSのMTB_RGTAREAテーブルに格納する関数
	'担当者
	'石田
	'返り値　　　　, I , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/11/09 新規作成
	'--------------------------------------
	Private Function rgsRgtarea() As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim cmdRgtarea As New ADODB.Command	'MTB_RGTAREAテーブルINSERT用Commandオブジェクト
		Dim cmdRgtareaDel As New ADODB.Command 'MTB_RGTAREAテーブルDELETE用Commandオブジェクト
		Dim rst As ADODB.Recordset 'Recordsetオブジェクト

		Dim strSql As String = "DELETE FROM MTB_RGTAREA" 'ＳＱＬ文を格納する
		Dim lngRgtareaCdCnt As Integer = 0 'MTB_RGTAREAテーブルのrgtarea_cdフィールドの採番を格納する
		Dim lngDspnumCnt As Integer = 0	'MTB_RGTAREAテーブルのdsp_numフィールドの採番を格納する

		'エラー処理の戻り値
		rgsRgtarea = FAILURE

		'採番変数の初期化

		'Commandオブジェクトの作成
		cmdRgtareaDel.ActiveConnection = cnn

		'テーブルから全レコードを削除するＳＱＬ文

		'Commandオブジェクトのパラメータの設定
		cmdRgtareaDel.CommandText = strSql
		cmdRgtareaDel.CommandType = ADODB.CommandTypeEnum.adCmdText

		'ＳＱＬ文の実行
		cmdRgtareaDel.Execute()

		'エラー処理
		If Err.Number <> 0 Then

			'Commandオブジェクトのクローズと解放
			cmdRgtareaDel = Nothing

			'FAILUREを返す
			Exit Function

		End If

		'Commandオブジェクトのクローズと解放
		cmdRgtareaDel = Nothing

		'Recordsetオブジェクトの作成
		rst = New ADODB.Recordset()

		'登録地区を重複を排除して出力するＳＱＬ文
		strSql = "SELECT gds_rgtarea FROM TTB_GDSINF where gds_rgtarea <> NULL GROUP BY gds_rgtarea "

		'Recordsetオブジェクトのパラメータの設定
		With rst
			.CursorLocation = ADODB.CursorLocationEnum.adUseClient
			.Open(strSql, cnn, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, ADODB.CommandTypeEnum.adCmdText)
		End With

		'エラー処理
		If Err.Number <> 0 Then

			'オブジェクトのクローズと解放
			rst.Close()
			rst = Nothing

			'FAILUREを返す
			Exit Function

		End If

		'Commandオブジェクトの作成
		cmdRgtarea.ActiveConnection = cnn

		Do While rst.EOF = False

			'rgtarea_cdフィールドの採番
			lngRgtareaCdCnt += 1

			'dsp_numフィールドの採番
			lngDspnumCnt += 10

			'///// 2002/02/21 修正-S /////
			strSql = "INSERT INTO MTB_RGTAREA"
			strSql &= "("
			strSql &= "rgtarea_cd,"
			strSql &= "rgtarea,"
			strSql &= "dsp_num,"
			strSql &= "del_flg,"
			strSql &= "last_update) "
			strSql &= "VALUES("
			strSql = strSql & lngRgtareaCdCnt & ","
			strSql = strSql & "'" & com_ik_convSQL(ByVal6(rst.Fields("gds_rgtarea").Value)) & "',"
			strSql = strSql & lngDspnumCnt & ",0,"
			strSql = strSql & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#)"
			'///// 2002/02/21 修正-E /////

			'Commandオブジェクトのパラメータの設定
			cmdRgtarea.CommandText = strSql
			cmdRgtarea.CommandType = ADODB.CommandTypeEnum.adCmdText

			'ＳＱＬ文の実行
			cmdRgtarea.Execute()

			'エラー処理
			If Err.Number <> 0 Then

				'オブジェクトのクローズと解放
				cmdRgtarea = Nothing

				rst.Close()
				rst = Nothing

				'FAILUREを返す
				Exit Function

			End If

			'次のレコードへ処理を移す
			rst.MoveNext()

		Loop

		'オブジェクトのクローズと解放
		rst.Close()
		rst = Nothing

		cmdRgtarea = Nothing

		'終了処理
		Return SUCCESS

	End Function

End Module
