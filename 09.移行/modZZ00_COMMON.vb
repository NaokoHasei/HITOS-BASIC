' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module modZZ00_COMMON

	'--------------------------------------
	'概要
	'移行処理用：共通関数モジュール
	'担当者
	'石田
	'履歴
	'  2001/8/23 新規作成
	'--------------------------------------

	Public Const SUCCESS As Short = 0
	'正常処理時の戻り値
	Public Const FAILURE As Short = 1
	'異常処理時の戻り値
	Public Const PESSIMISTIC As Short = 10
	'11/17追加
	
	Public Const HANKAKU As Short = 2
	'全角/半角チェックで半角
	Public Const ZENKAKU As Short = 3
	'全角/半角チェックで全角
	Public Const KONZAI As Short = 4
	'全角/半角チェックで混在
	
	Public Const OK As Short = 5
	'データチェック正常時
	Public Const OFF As Short = 6
	'データチェック異常時
	
	Public Const Lock_Fault As Integer = -2147467259
	'排他ロックのエラー番号　11/17追加
	
	Public Const MsgTitle As String = "H.I.T.O.S.販売管理"
	'Msgboxのタイトルバー表示
	
	Public header_struct As modZZ00_COMMON.IKO_HEADER 'ヘッダー部データ格納用
	
	Public intCsvAllDataCnt As Short 'ＣＳＶファイルのデータ抽出総件数
	Public intCsvFileDataCnt As Short 'ＣＳＶファイル格納データ件数
	Public intOkCsvDataCnt As Short '処理に入ったのデータ件数
	
	Public intOkFileCnt As Short '処理が完了したファイル数
	Public intFileCnt As Short '処理すべきファイル数

	Public strCsvFileNm As String = "" 'ＣＳＶファイルのフルパス名
	Public strErrFileNm As String = "" 'エラーファイルのフルパス名
	
	Public strCsvPath As String = "" 'ＣＳＶファイルの存在するフォルダのパス（参照ボタンで指定）
	Public strErrPath As String = "" 'エラーファイルを作成するフォルダのパス（参照ボタンで指定）
	
	Public strCsvMPICNM As String = "" 'M-PICNM.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMGDSTYP As String = "" 'M-GDSTYP.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMMAKER As String = "" 'M-MAKER.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMCNTCAU As String = "" 'M-CNTCAU.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMMBRKND As String = "" 'M-MBRKND.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMMBRTYP As String = "" 'M-MBRTYP.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMSTOREC As String = "" 'M-STOREC.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvMGDSINF As String = "" 'M-GDSINF.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvCSTSTD As String = "" 'CSTSTD.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvCSTPSN As String = "" 'CSTPSN.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvCSTCO As String = "" 'CSTCO.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvCSTMBR As String = "" 'CSTMBR.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvCNTHST As String = "" 'CNTHST.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvGDSINF As String = "" 'GDSINF.CSVのファイル名（拡張子付き：パスは除く）
	Public strCsvGDSHST As String = "" 'GDSHST.CSVのファイル名（拡張子付き：パスは除く）
	
	Public cnn As ADODB.Connection 'Connectionオブジェクト

	Friend Structure IKO_HEADER
	
		'ＣＳＶファイルのヘッダー部のデータ格納のためのユーザー定義型
		Public ik_record_id As String 'レコード識別ＩＤ
		Public ik_file_nm As String 'ファイル名
		Public ik_output_dat As String 'データ抽出日
		Public ik_file_no As String 'ファイル通番
		Public ik_output_all As String '抽出データ総件数
		Public ik_file_in_all As String 'ファイル格納データ件数
	End Structure

	'--------------------------------------
	'概要
	'移行処理の入力データファイルを読取モードでオープンする。
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileName 　  , I , オープンするファイル名（フルパス）
	'FileNo       , O , ファイルオープン時に取得したファイル番号
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_opnFile(ByRef FileName As String, ByRef FileNo As Integer) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim File_Number As Short = FreeFile6() 'ファイル番号
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ

		'ファイル番号の取得
		
		'読み取りモードでファイルをオープンする
		FileOpen6(File_Number, FileName, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)
		
		'戻り値に代入する
		FileNo = File_Number
		
		'エラー処理
		If Err.Number <> 0 Then
			com_opnFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			FileClose6(FileNo) 'ファイルクローズ
			Exit Function '関数を抜け出す
		Else
			com_opnFile = SUCCESS
		End If

		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'エラーファイルを新規作成モードでオープンする。
	'担当者
	'石田智之
	'ﾊﾟﾗﾒｰﾀ
	'FilePath      , I , エラーファイルの作成先に選択されたフォルダのパス
	'FileName      , I , ＣＳＶファイル名
	'FileNo        , O , ファイルオープン時に取得したファイル番号
	'errFileName   , O , エラーファイルのフルパスを格納する
	'返り値　　　　 , O , 処理結果(0:正常、1:異常)
	'履歴
	'2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_opnErrFile(ByRef FilePath As String, ByRef FileName As String, ByRef FileNo As Integer, ByRef errFileName As String) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim File_Number As Short 'ファイル番号
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'エラーファイル用のフォルダと現在の時刻からファイル名を付け、エラーファイルを作成する
		FileName = VB.Left(FileName, Len6(FileName) - 4)
		strErrFileNm = FilePath & "\" & FileName & "_ERR" & Format6(Now, "mmddhhnnss") & ".csv"
		errFileName = strErrFileNm
		
		'ファイル番号の取得
		File_Number = FreeFile6()
		
		'新規作成モードでファイルをオープンする
		FileOpen6(File_Number, strErrFileNm, OpenMode.Append, OpenAccess.Default, OpenShare.Default, -1)
		
		FileNo = File_Number '戻り値に代入する
		
		'ファイルオープンのエラー処理
		If Err.Number <> 0 Then
			com_opnErrFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			FileClose6(FileNo) 'ファイルクローズ
			Exit Function '関数を抜ける
		Else
			com_opnErrFile = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'移行処理のＣＳＶファイル、またはエラーファイルをクローズする。
	'担当者
	'石田智之
	'ﾊﾟﾗﾒｰﾀ
	'FileNo       , I ,   ファイルオープン時に取得したファイル番号
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_cloFile(ByRef FileNo As Integer) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ

		'ファイルをクローズする
		FileClose6(FileNo)
		
		'エラー処理
		If Err.Number <> 0 Then
			com_cloFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			FileClose6(FileNo) 'ファイルクローズ
			Exit Function '関数を抜け出す
		Else
			com_cloFile = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'ＣＳＶファイルのヘッダー部のデータを構造体に格納する
	'担当者
	'石田智之
	'ﾊﾟﾗﾒｰﾀ
	'FileNo      , I , ファイル番号
	'ErrFileNo   , I , エラーファイルのファイル番号
	'返り値　     , O , 処理結果(0:正常、1:異常)
	'履歴
	'2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_CsvHeader(ByRef FileNo As Integer, ByRef ErrFileNo As Integer, ByRef intChkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		Dim strRecHead As String = "" 'ＣＳＶファイルの１レコードを格納する
		Dim strHead() As String 'データを格納する配列
		Dim chkErr_com_ErrHeader As Short 'CsvHeader関数のチェック
		Dim strMsg As String = ""
		Dim chkErr_com_cloFile As Short
		
		'ヘッダ部を文字列変数に格納する
		strRecHead = FileLineInput6(FileNo)
		
		'エラー処理
		If Err.Number <> 0 Then
			com_CsvHeader = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If

		'格納された文字列を配列の各要素に振り分ける
		strHead = Split6(strRecHead, ",", -1, CompareMethod.Binary)
		
		'項目数チェック：ＣＳＶファイルのヘッダ部の項目数が６以外の場合は関数を抜け出し、処理を次のファイルに移す
		If UBound6(strHead) <> 5 Then
			strMsg = "ＣＳＶファイルのヘッダ部の項目数に誤りがあります。"
			intRtn = MsgBox6(strMsg, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			chkErr_com_ErrHeader = com_ErrHeader(ErrFileNo, strMsg)
			If chkErr_com_ErrHeader <> 0 Then
				Return FAILURE
			End If
			chkErr_com_cloFile = com_cloFile(FileNo)
			If chkErr_com_cloFile <> 0 Then
				Return FAILURE
			End If
			
			com_CsvHeader = SUCCESS
			intChkFlg = OFF
			
			Exit Function
		End If
		
		'ＣＳＶファイルのヘッダー部の読み込み
		header_struct.ik_record_id = strHead(0)
		header_struct.ik_file_nm = strHead(1)
		header_struct.ik_output_dat = strHead(2)
		header_struct.ik_file_no = strHead(3)
		header_struct.ik_output_all = strHead(4)
		header_struct.ik_file_in_all = strHead(5)

		'ヘッダー部の先頭レコードが "00" ではない場合の処理
		If header_struct.ik_record_id <> "00" Then
			strMsg = "ヘッダー部のレコード識別番号が 00 ではありません。"
			intRtn = MsgBox6(strMsg, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
			chkErr_com_ErrHeader = com_ErrHeader(ErrFileNo, strMsg)
			If chkErr_com_ErrHeader <> 0 Then
				Return FAILURE
			End If
			chkErr_com_cloFile = com_cloFile(FileNo)
			If chkErr_com_cloFile <> 0 Then
				Return FAILURE
			End If
			
			intChkFlg = OFF
			Return SUCCESS
		End If
		
		'抽出データ総件数をグローバル変数に格納する
		intCsvAllDataCnt = header_struct.ik_output_all
		intCsvFileDataCnt = header_struct.ik_file_in_all
		
		'エラー処理
		If Err.Number <> 0 Then
			com_CsvHeader = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			FileClose6(FileNo)
			Exit Function
		Else
			com_CsvHeader = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'MDBとのセッションを開き、ADODB.Connectionオブジェクトを取得する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'DBConnection , I , Connectionオブジェクト
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_dbStartSession(ByRef DBConnection As ADODB.Connection) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'コネクションの確立
		DBConnection = New ADODB.Connection()
		DBConnection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Persist Security Info=False;" & "Data Source=" & App6.Path & "\HITOS.mdb"
		'ＤＢ接続のパスワードの設定
		DBConnection.Properties("Jet OLEDB:Database Password").Value = "hitospass01"
		
		'**********↓ 11/17修正 **********
		
		'排他モードに設定
		DBConnection.Mode = ADODB.ConnectModeEnum.adModeShareExclusive
		DBConnection.Open()

		'エラー処理
		If Err.Number <> 0 Then
			
			'排他ロックエラーを検出したときの処理
			If Err.Number = Lock_Fault Then
				
				strErr = "H.I.T.O.S.が起動中です。移行処理は続行できません。"
				
				'メッセージを表示
				intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
				
				'Connectionオブジェクトのクローズと解放
				DBConnection.Close()
				DBConnection = Nothing
				
				'排他エラーを返す
				Return PESSIMISTIC

				'そのほかのエラーの処理
			Else
				
				'異常終了を返す
				com_dbStartSession = FAILURE
				
			End If
			'**********↑ 11/17修正 **********
			
			'正常終了を返す
			com_dbStartSession = SUCCESS
			
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'文字列が全角か半角か混在かをチェックする。
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strChk 　     , I , チェックする文字列
	'intChkFlg     , I , チェックの結果を格納
	'返り値　 　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Public Function com_chkStrCode(ByRef strChk As String, ByRef intChkFlg As Short) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intStrUniLength As Short = LenB6(strChk) 'Unicodeでのバイト数
		Dim intStrAnsiLength As Short = System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(strChk) 'ANSI形式でのバイト数
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'Unicodeでのバイト数
		'ANSI形式でのバイト数
		
		If strChk = "" Then
			intChkFlg = HANKAKU
			Return SUCCESS
			
			'全て全角の場合
		ElseIf intStrUniLength = intStrAnsiLength Then
			intChkFlg = ZENKAKU
			Return SUCCESS
			'全て半角の場合
		ElseIf intStrUniLength = intStrAnsiLength * 2 Then
			intChkFlg = HANKAKU
			Return SUCCESS
			'混在の場合
		Else
			intChkFlg = KONZAI
			Return SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			com_chkStrCode = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			com_chkStrCode = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'エラーファイルの先頭行にヘッダ部を付加する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'lngErrRecordCount　, O ,　エラーレコードの総数
	'strErrFileNm　　 　, O ,　エラーファイルのフルパス
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/08/31 新規作成
	'--------------------------------------
	Public Function com_ReErrFile(ByRef lngErrRecordCount As Object, ByRef strErrFileNm As Object) As Short

		'エラーの初期化
		Err.Clear()
		On Error Resume Next

		Dim strTmp As String = "" '一時的に作成するファイル名
		Dim tmpFileNo As Integer = FreeFile6() '一時的に作成するファイルのファイル番号
		Dim ErrFileNo As Integer 'エラーファイルをオープンするためのファイル番号
		Dim strLine As String = "" 'ファイルから読みこみに使うバッファ
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'ファイル番号の取得
		
		'一時的に作成するファイルのパスの設定
		strTmp = strErrPath & "\ikoErrTmp.csv"
		
		'新規作成モードでファイルをオープンする
		FileOpen6(tmpFileNo, strTmp, OpenMode.Append, OpenAccess.Default, OpenShare.Default, -1)
		
		'一時的に作成したファイルにヘッダ部を付加する処理
		FilePrintLine6(tmpFileNo, header_struct.ik_record_id & "," & header_struct.ik_file_nm & "," & header_struct.ik_output_dat & "," & header_struct.ik_file_no & "," & lngErrRecordCount & "," & lngErrRecordCount)
		
		'エラー処理
		If Err.Number <> 0 Then
			com_ReErrFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'ファイル番号の取得
		ErrFileNo = FreeFile6()
		
		'エラーファイルをオープンする
		FileOpen6(ErrFileNo, strErrFileNm, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)

		Do Until EOF6(ErrFileNo)
			'エラーファイルから一行読み込む
			strLine = FileLineInput6(ErrFileNo)
			'読み込んだ行を一時的に作成したファイルに書き込む
			FilePrintLine6(tmpFileNo, strLine)
		Loop
		
		'エラー処理
		If Err.Number <> 0 Then
			com_ReErrFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
		'一時的に作成したファイルをクローズする。
		chkErr_com_cloFile = com_cloFile(tmpFileNo)
		If chkErr_com_cloFile <> SUCCESS Then
			Return FAILURE
		End If

		'エラーファイルをクローズする
		chkErr_com_cloFile = com_cloFile(ErrFileNo)
		If chkErr_com_cloFile <> SUCCESS Then
			Return FAILURE
		End If

		'既存のエラーファイルを削除する｡
		Kill(strErrFileNm)
		
		'一時的に作成したファイルにエラーファイルのファイル名をつける
		VB.Rename(strErrPath & "\ikoerrtmp.csv", strErrFileNm)
		
		'エラー処理
		If Err.Number <> 0 Then
			com_ReErrFile = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		Else
			com_ReErrFile = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'文字列にニューメリックチェックを行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strChk       , I , チェックする文字列
	'chkFlg       , I , チェック結果を格納する
	'返り値　　　　, O , 処理結果(0:正常、1:異常)
	'履歴
	'　　　　　　2001/09/04 新規作成
	'--------------------------------------
	Public Function com_chkNumeric(ByRef strChk As String, ByRef chkFlg As Boolean) As Short
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'ＣＳＶファイルデータの空白チェック
		If strChk = "" Then
			chkFlg = True
			Exit Function
		End If
		
		'ニューメリックチェック
		If IsNumeric6(strChk) = False Then
			'エラーのときはFalseを返す
			chkFlg = False
			Return SUCCESS
		Else
			chkFlg = True
			com_chkNumeric = SUCCESS
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			com_chkNumeric = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
		Else
			com_chkNumeric = SUCCESS
		End If
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'ＳＱＬに埋め込むパラメータ中の、シングルクォート、ダブルクォートを２文字に置換する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strVariable  , I , 置換するＳＱＬ文字列
	'履歴
	'　　　　　　2001/09/15 新規作成
	'--------------------------------------
	Public Function com_ik_convSQL(ByRef strVariable As String) As String
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim i As Short 'ループ変数
		Dim c As String = "" '処理する文字
		Dim strAnswer As String = "" '一時的に文字列を格納する
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'エラーメッセージ
		
		'返り値の初期化
		
		'入力文字列の長さだけループ
		For i = 1 To Len6(strVariable)
			
			'１文字取得
			c = Mid(strVariable, i, 1)
			
			Select Case c
				Case "'"
					'該当文字を2文字並べて､返却文字変数に格納
					strAnswer = strAnswer & c & c
					
				Case Else
					'該当文字をそのまま返却文字変数に格納
					strAnswer &= c
			End Select
		Next
		
		com_ik_convSQL = strAnswer

		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'ヘッダ部に異常があるとき、エラーファイルに異常があることを伝えるメッセージを出力し閉じる
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'FileNo      , I , ファイル番号
	'strMessage  , I , 出力するメッセージ
	'履歴
	'　　　　　　2001/09/15 新規作成
	'--------------------------------------
	Public Function com_ErrHeader(ByRef FileNo As Integer, ByRef strMessage As String) As String
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim chkErr_com_cloFile As Short 'com_cloFile関数のチェック変数
		
		'エラーファイルに出力
		FilePrintLine6(FileNo, strMessage)
		
		'エラーファイルをクローズする。
		chkErr_com_cloFile = com_cloFile(FileNo)
		If chkErr_com_cloFile <> SUCCESS Then
			Return FAILURE
		End If
		
		FileClose6(FileNo)
		
		'エラー処理
		If Err.Number <> 0 Then
			com_ErrHeader = FAILURE
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Function
		End If
		
	End Function

End Module
