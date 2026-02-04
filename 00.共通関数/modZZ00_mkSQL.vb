' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module modZZ00_mkSQL

	'--------------------------------------
	'概要
	'   システムデータベース更新処理用のSQL文作成処理
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   新規作成
	'--------------------------------------
	
	'--------------------------------------
	'概要
	'   作業用データベースのテーブルを全件削除する
	'ﾊﾟﾗﾒｰﾀ
	'   tmpCon          , I , 作業用データベースへのコネクションオブジェクト
	'   TableNm         , I , 削除対象テーブル名
	'担当者
	'   太田知克
	'履歴
	'   2001/8/24   新規作成
	'--------------------------------------
	Public Function ClearTmpDB(ByVal tmpCon As ADODB.Connection, ByVal TableNm As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		ClearTmpDB = GRETVAL_NG
		
        tmpCon.Execute("DELETE FROM " & TableNm, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
		If Err.Number <> 0 Then
			Err.Clear() 'エラーを初期化する
			Exit Function
		End If
		
		ClearTmpDB = GRETVAL_OK
		Err.Clear() 'エラーを初期化する
		
	End Function

	'--------------------------------------
	'概要
	'   ＳＱＬ文のwhere句を作成する
	'ﾊﾟﾗﾒｰﾀ
	'   myFields        , I , 作成元となるレコードセットのフィールドコレクション
	'   Keyclm1         , I , where条件の対象となるキーとなる項目１
	'   Keyclm2         , I , where条件の対象となるキーとなる項目２
	'   Keyclm3         , I , where条件の対象となるキーとなる項目３
	'   Keyclm4         , I , where条件の対象となるキーとなる項目４
	'   Keyclm5         , I , where条件の対象となるキーとなる項目５
	'担当者
	'   太田知克
	'履歴
	'   2001/8/24   新規作成
	'--------------------------------------
    Public Function makeWherePhrase(ByVal myFields As ADODB.Fields, Optional ByVal Keyclm1 As String = "", Optional ByVal Keyclm2 As String = "", Optional ByVal Keyclm3 As String = "", Optional ByVal Keyclm4 As String = "", Optional ByVal Keyclm5 As String = "") As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim SQLString As String = " WHERE"

        '----- 1つ目の項目を設定
        If Keyclm1 = "" Then '引数が省略されている場合
            Exit Function
        Else '引数が省略されていない場合
            SQLString = SQLString & " " & myFields(Keyclm1).Name & " = " & getFieldVal(myFields(Keyclm1)) 'SQL文字列に "項目名 = 項目値" を追加
        End If

        '----- 2つ目の項目を設定
        If Keyclm2 = "" Then '引数が省略されている場合
            Return SQLString
        Else '引数が省略されていない場合
            SQLString = SQLString & "," & myFields(Keyclm2).Name & " = " & getFieldVal(myFields(Keyclm2)) 'SQL文字列に "項目名 = 項目値" を追加
        End If

        '----- 3つ目の項目を設定
        If Keyclm3 = "" Then '引数が省略されている場合
            Return SQLString
        Else '引数が省略されていない場合
            SQLString = SQLString & "," & myFields(Keyclm3).Name & " = " & getFieldVal(myFields(Keyclm3)) 'SQL文字列に "項目名 = 項目値" を追加
        End If

        '----- 4つ目の項目を設定
        If Keyclm4 = "" Then '引数が省略されている場合
            Return SQLString
        Else '引数が省略されていない場合
            SQLString = SQLString & "," & myFields(Keyclm4).Name & " = " & getFieldVal(myFields(Keyclm4)) 'SQL文字列に "項目名 = 項目値" を追加
        End If

        '----- 5つ目の項目を設定
        If Keyclm5 = "" Then '引数が省略されている場合
            Return SQLString
        Else '引数が省略されていない場合
            SQLString = SQLString & "," & myFields(Keyclm5).Name & " = " & getFieldVal(myFields(Keyclm5)) 'SQL文字列に "項目名 = 項目値" を追加
        End If

        makeWherePhrase = SQLString
        Err.Clear() 'エラーを初期化する

    End Function

	'--------------------------------------
	'概要
	'   フィールドの値を参照し、SQL文に埋め込める形に編集する
	'ﾊﾟﾗﾒｰﾀ
	'   myFields        , I , 作成元となるレコードセットのフィールド
	'担当者
	'   太田知克
	'履歴
	'   2001/8/24   新規作成
	'--------------------------------------
    Public Function getFieldVal(ByVal myField As ADODB.Field) As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim SQLString As String = ""

        With myField
            Select Case .Type
                Case ADODB.DataTypeEnum.adChar, ADODB.DataTypeEnum.adLongVarChar, ADODB.DataTypeEnum.adLongVarWChar, ADODB.DataTypeEnum.adVarChar, ADODB.DataTypeEnum.adVarWChar, ADODB.DataTypeEnum.adWChar
                    SQLString = "'" & .Value & "'"

                Case ADODB.DataTypeEnum.adDate, ADODB.DataTypeEnum.adDBDate, ADODB.DataTypeEnum.adDBTime, ADODB.DataTypeEnum.adDBTimeStamp
                    SQLString = "#" & .Value & "#"

                Case Else
                    SQLString = .Value
            End Select
        End With

        getFieldVal = SQLString
        Err.Clear() 'エラーを初期化する

    End Function

	'--------------------------------------
	'概要
	'   ＳＱＬ文のinsert句を作成する
	'ﾊﾟﾗﾒｰﾀ
	'   myFields        , I , 作成元となるレコードセットのフィールドコレクション
	'   OprFlgClm       , I , 処理フラグ項目名
	'   UpdYMDClm       , I , 更新日時項目名
	'担当者
	'   太田知克
	'履歴
	'   2001/8/24   新規作成
	'--------------------------------------
    Public Function makeInsertPhrase(ByVal myFields As ADODB.Fields, ByVal OprFlgClm As String, Optional ByVal UpdYMDClm As String = "") As Object

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim FieldPhrase As String = ""
        Dim ValuePhrase As String = ""
        Dim myField As ADODB.Field
        Dim i As Short

        For i = 1 To myFields.Count
            With myFields(i - 1)
                If (.Name = OprFlgClm Or .Name = UpdYMDClm) Then
                Else
                    FieldPhrase &= .Name
                    ValuePhrase = ValuePhrase & getFieldVal(myFields(i - 1))
                    If i < myFields.Count Then
                        FieldPhrase &= " , "
                        ValuePhrase &= " , "
                    End If
                End If
            End With
        Next

        If UpdYMDClm <> "" Then
            FieldPhrase &= UpdYMDClm
            ValuePhrase = ValuePhrase & "#" & Today & " " & TimeOfDay & "#"
        Else
            FieldPhrase = Mid(FieldPhrase, 1, Len6(FieldPhrase) - 2)
            ValuePhrase = Mid(ValuePhrase, 1, Len6(ValuePhrase) - 2)
        End If

        makeInsertPhrase = " (" & FieldPhrase & ") VALUES (" & ValuePhrase & ")"
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   ＳＱＬ文のset句を作成する
    'ﾊﾟﾗﾒｰﾀ
    '   myFields        , I , 作成元となるレコードセットのフィールドコレクション
    '   OprFlgClm       , I , 処理フラグ項目名
    '   UpdYMDClm       , I , 更新日時項目名
    '   KeyClm1         , I , where条件の対象となるキーとなる項目１
    '   KeyClm2         , I , where条件の対象となるキーとなる項目２
    '   KeyClm3         , I , where条件の対象となるキーとなる項目３
    '   KeyClm4         , I , where条件の対象となるキーとなる項目４
    '   KeyClm5         , I , where条件の対象となるキーとなる項目５
    '担当者
    '   太田知克
    '履歴
    '   2001/8/24   新規作成
    '--------------------------------------
    Public Function makeSetPhrase(ByVal myFields As ADODB.Fields, ByVal OprFlgClm As String, ByVal UpdYMDClm As String, ByVal Keyclm1 As String, ByVal Keyclm2 As String, ByVal Keyclm3 As String, ByVal Keyclm4 As String, ByVal Keyclm5 As String) As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short
        Dim SQLString As String = ""

        For i = 1 To myFields.Count 'フィールドの数だけUPDATEのSET句を作る
            With myFields(i - 1)
                '処理対象項目が、処理フラグ、更新日時、キー項目でない場合
                If (.Name <> OprFlgClm And .Name <> UpdYMDClm And .Name <> Keyclm1 And .Name <> Keyclm2 And .Name <> Keyclm3 And .Name <> Keyclm4 And .Name <> Keyclm5) Then
                    '該当項目のＳＥＴ句を作成
                    SQLString = SQLString & .Name & " = " & getFieldVal(myFields(i - 1)) & " , "
                End If
            End With
        Next

        If UpdYMDClm <> "" Then
            SQLString = SQLString & UpdYMDClm & " = #" & Today & " " & TimeOfDay & "#"
        Else
            '末尾のカンマを削除
            SQLString = Mid(SQLString, 1, Len6(SQLString) - 2)
        End If

        makeSetPhrase = " SET " & SQLString
        Err.Clear() 'エラーを初期化する

    End Function

	'--------------------------------------
	'概要
	'   システムデータベースより更新日付を取得し、
	'   更新されていないかをチェックする
	'ﾊﾟﾗﾒｰﾀ
	'   myCon           , I , システムデータベースコネクション
	'   old_update      , I , 更新前の日付
	'   UpdYMDClm       , I , 更新日時カラム名
	'   TableNm         , I , テーブル名
	'   wherePhrase     , I , Where句
	'   戻り値          , O , 処理結果(0:正常、1:レコードなし、2:日付が異なる、3:その他異常)
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   新規作成
	'--------------------------------------
	Public Function checkLastUpdate(ByVal myCon As ADODB.Connection, ByVal old_update As String, ByVal UpdYMDClm As String, ByVal TableNm As String, ByVal wherePhrase As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim myRst As ADODB.RecordSet = New ADODB.RecordSet() 'レコード取得用レコードセット
		Dim SQLString As String = "SELECT " & UpdYMDClm & " FROM " & TableNm & wherePhrase 'レコードセット作成用SQL文
		
		With myRst
            .CursorLocation = ADODB.CursorLocationEnum.adUseClient 'サーバ側カーソルを使い処理を軽減
            .Open(SQLString, myCon, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly, ADODB.CommandTypeEnum.adCmdText) 'ReadOnly、前方スクロールタイプカーソルでなるべく早くする
            '        .Sort = SortString                                                      '遅くなりそうだからソートはしない
        End With

        If Err.Number <> 0 Then '実行時エラー発生時
            myRst.Close()
            myRst = Nothing
            Return 3
        End If

        If myRst.RecordCount <> 1 Then '取得レコード数が1件でない場合
            myRst.Close()
            myRst = Nothing
            Return 1
        End If

        If IsNull6(myRst.Fields(UpdYMDClm).Value) Or CDate6(old_update) <> myRst.Fields(UpdYMDClm).Value Then '取得したレコードの日付が更新前日付と一致しない場合
            myRst.Close()
            myRst = Nothing
            Return 2
        End If

        myRst.Close()
        myRst = Nothing

        checkLastUpdate = 0
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   テーブル上にレコードが存在するかどうかをチェック
    'ﾊﾟﾗﾒｰﾀ
    '   myCon           , I , システムデータベースコネクション
    '   TableNm         , I , テーブル名
    '   wherePhrase     , I , Where句
    '   戻り値          , O , 処理結果(0:正常、1:レコードなし、2:日付が異なる、3:その他異常)
    '担当者
    '   太田知克
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------
    Public Function isExistRecord(ByVal myCon As ADODB.Connection, ByVal TableNm As String, ByVal wherePhrase As String) As Boolean

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim myRst As ADODB.RecordSet = New ADODB.RecordSet() 'レコード取得用レコードセット
        Dim SQLString As String = "SELECT * FROM " & TableNm & wherePhrase 'レコードセット作成用SQL文

        With myRst
            .CursorLocation = ADODB.CursorLocationEnum.adUseClient 'サーバ側カーソルを使い処理を軽減
            .Open(SQLString, myCon, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly, ADODB.CommandTypeEnum.adCmdText) 'ReadOnly、前方スクロールタイプカーソルでなるべく早くする
            '        .Sort = SortString                                                      '遅くなりそうだからソートはしない
        End With

        If Err.Number <> 0 Then '実行時エラー発生時
            myRst.Close()
            myRst = Nothing
            Return False
        End If

        If myRst.RecordCount < 1 Then 'データが存在しない場合
            myRst.Close()
            myRst = Nothing
            Return False
        End If

        myRst.Close()
        myRst = Nothing

        isExistRecord = True
        Err.Clear() 'エラーを初期化する

    End Function

End Module
