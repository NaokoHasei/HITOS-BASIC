' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Module mdlBY01

	'--------------------------------------
	'概要
	'   DBから取得した情報がNullの場合、vbNullStringに変換する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   sFields        , O ,         Field
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Public Function ChangeString(ByRef sFields As Object) As String
		
		Err.Clear()
		On Error Resume Next
		
		' If IsNull6(sFields) = True Then
		If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields)) Then
			Return String.Empty
        ElseIf TypeOf sFields Is System.DBNull Then
            Return String.Empty
        Else
            Return CStr(sFields)
		End If

	End Function

	'--------------------------------------
	'概要
	'   DBから取得した情報がNullの場合、0に変換する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   sFields        , O ,         Field
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Public Function ChangeNumber(ByRef sFields As Object) As Decimal
		
		Err.Clear()
		On Error Resume Next
		
		'If sFields = "" Or IsNull6(sFields) = True Then
		If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields)) Then
			Return 0
		Else
			Return sFields
		End If

	End Function

	'--------------------------------------
	'概要
	'   コンボボックスの指定されたレコードを探しだして
	'   カレントレコードに設定する
	'   文字列ItemData配列が指定された場合は、その中を検索する。
	'担当者
	'   河野　慎司
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   検索するレコードのキー
	'   strItemData , I ,   文字列ItemData配列(オプション）
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'--------------------------------------
	Public Sub SeekCmbItem(ByRef myCbo As Object, ByRef key_cd As Object, Optional ByRef strItemData As Object = MissingValue6)
		FixOptionalParameter6(strItemData)
		
		Dim iRet As Short 'コンボボックス作成共通関数の戻り値
		Dim i As Short 'ループ要変数
		Dim isDataString As Boolean 'データが文字列かどうか
		
		On Error Resume Next
		Err.Clear()
		
		If IsMissing6(strItemData) Then
			isDataString = False
		Else
			isDataString = True
		End If
		
		For i = 0 To myCbo.Items.Count - 1
			If isDataString Then
				If strItemData(i + 1) = key_cd Then
					myCbo.SelectedIndex = i
					Exit For
				End If
			Else
				If myCbo.tag(i) = key_cd Then
					myCbo.SelectedIndex = i
					Exit For
				End If
			End If
		Next
		
	End Sub

	'--------------------------------------
	'概要
	'   コンボボックスフォントサイズ設定(コントロールの動作不定のため)
	'担当者
	'   橋本
	'ﾊﾟﾗﾒｰﾀ
	'   frmForm         , I , 対象フォーム
	'履歴
	'   2001/11/07  新規作成
	'--------------------------------------
	Public Sub Combo_Size(ByVal frmForm As VB6Form)
		
		Dim cboCombo As Object = Nothing 'コンボボックスオブジェクト
		Dim Cnt As Short '汎用カウンタ
		
		Err.Clear()
		On Error Resume Next
		
		For Each cboCombo In frmForm.Controls6
			With cboCombo
				If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then 'コントロールがxCombo Or xDropの場合
					.Font.Size = 9 'フォントのサイズを9ptに変更
					.CaptionFont.Size = 9 'キャプションフォントのサイズを9ptに変更
					
					For Cnt = 0 To .ListCount - 1
						.ItemFont(Cnt) = .Font
					Next
				End If
			End With
		Next
		
		Err.Clear()
		
	End Sub

End Module
