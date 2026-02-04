' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZZ00_AdrSearch

	'--------------------------------------
	'概要
	'   住所検索画面
	'担当者
	'   太田知克
	'履歴
	'   2001/8/22   流用
	'--------------------------------------
	
	Public m_SearchMode As imPostalSearchX6Lib.imSearchModeConst
	Public m_SearchObj As imPostalSearchX6Lib.imPostalSearchX
	Public m_Select As Boolean
	Public m_Value As String = ""
	Public ZZ00_com As Object
    ' MODIFIED yamano Dll Load
    Public asm As System.Reflection.Assembly

	Private m_FirstTime As Boolean
	
	'検索処理
	Private Sub Search(ByVal DspMsg As Boolean)
		
		Dim strResult As String = ""
		
		lstResult.Clear()
		m_SearchObj.Search(m_Value, imPostalSearchX6Lib.imSearchModeConst.imZip)
		
		With m_SearchObj.Recordset
			If .RecordCount = 0 Then '該当するデータが無い場合
				cmdSelect.Enabled = False
				If DspMsg Then MsgBox6("該当するデータがありません")
				Exit Sub
			End If
			While .IsEOF = False '該当するデータをリストボックスに追加する
				If m_SearchMode = imPostalSearchX6Lib.imSearchModeConst.imZip Then
					strResult = .Zip
				Else
					strResult = .CityCode
				End If
				strResult = strResult & " " & .FullAddress.Kanji & .AreaExtension.Kanji
				lstResult.AddItem(.FullAddress.Kanji & .AreaExtension.Kanji)
				.MoveNext()
			End While
		End With
		
		lstResult.ListIndex = 0
		lstResult.SetFocus()
		cmdSelect.Enabled = True
		
	End Sub

	'キャンセルボタン
	Private Sub cmdCancel_Click()
		
		Unload6(Me)
		
	End Sub

	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Unload6(Me)
		
	End Sub

	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next 'エラートラップ保留
		Call ZZ00_com.com_prtScreenImage
		
	End Sub

	'選択ボタン
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		On Error Resume Next
		m_SearchObj.Recordset.Move(lstResult.ListIndex, imPostalSearchX6Lib.imStartFromConst.imStartFromFirst)
		m_Select = True
		Unload6(Me)
		
	End Sub

	Private Sub Form_Load() Handles MyBase.Load

		Dim wIntRsRtn As Short 'レコードセットエラーチェック
		Dim wIntRtn As Short 'エラーチェック
		Dim wIntBtn As Short

		On Error Resume Next
		Err.Clear()
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ZZ00_com = asm.CreateInstance("hitoscom.Common")
        'ZZ00_com = CreateObject6("hitoscom.Common") '共通関数インスタンス作成
		
		imgHonda.Picture = ZZ00_com.com_getPicture(9000)
		imgLogo.Picture = ZZ00_com.com_getPicture(9004)
		Call ZZ00_com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_com.com_initSSCommand(cmdSelect, 5, "住所を選択します。")
		Call ZZ00_com.com_initSSCommand(cmdClose, 7, "住所一覧画面を閉じます。")
		
		'画像取得
		
		Err.Clear()
		m_FirstTime = True
		m_Select = False
		Call Search(False)
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
        ZZ00_com = Nothing
        asm = Nothing
        m_SearchObj = Nothing
		
	End Sub

End Class
