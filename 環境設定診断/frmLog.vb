' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"

' UPGRADE_INFO (#06E1): Current project references the 'imText6' COM type library.
' UPGRADE_INFO (#06E1): Current project references the 'Shell32' COM type library.
' UPGRADE_INFO (#06E1): Current project references the 'VSFlex7' COM type library.
' UPGRADE_INFO (#07F1): The 'imText6' type library is never used in current project. Consider deleting it from VB6 project references.

#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmLog

	'--------------------------------------
	'概要
	'   フォームロード
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim nIndex As Short
		Dim iRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'グリッド初期化
		iRet = com_initFlexGrid(VSFlexGrid1, 2, 1, 0, 1)
		iRet = InitFlexGrid(VSFlexGrid1)
		
		For nIndex = 1 To 14
			'システムＤＢ有無
			If arr_DIR_CHECK(nIndex).blnMDB_EXIST = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_MDB_EXIST)
			End If
			
			'レジストリ登録
			If arr_DIR_CHECK(nIndex).blnREG_ENTRY = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_REG_ENTRY)
			End If
			
			'レジストリ整合性
			If arr_DIR_CHECK(nIndex).blnREG_CONSIST = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_REG_CONSIST1 & ERRMSG_REG_CONSIST2)
			End If
			
			'フォルダ有無
			If arr_DIR_CHECK(nIndex).blnDIR_EXIST = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_DIR_EXIST1 & ERRMSG_DIR_EXIST2)
			End If
			
			'隠し属性
			If arr_DIR_CHECK(nIndex).blnDIR_HIDDEN = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_DIR_HIDDEN1 & ERRMSG_DIR_HIDDEN2)
			End If
			
			'書込み権限有無
			If arr_DIR_CHECK(nIndex).blnDIR_WRITE = False Then
				VSFlexGrid1.AddItem(DirNm(nIndex) & ControlChars.Tab & ERRMSG_DIR_WRITE1 & ERRMSG_DIR_WRITE2)
			End If
		Next
		
	End Sub

	'###################################
	'FlexGrid設定
	'###################################
	Public Function InitFlexGrid(ByVal myFlexGrid As Object) As Short
		
		On Error Resume Next
		Err.Clear()
		
		With myFlexGrid
			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

			.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 0) = "項目名"
			.Cell(VSFlex7.CellPropertySettings.flexcpText, 0, 1) = "問題の詳細"
			
			.ColWidth(0) = 3500
			.ColWidth(1) = 10000
			
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'***----- 行全体の表示位置
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			
		End With
		
	End Function

	'--------------------------------------
	'概要
	'   ファイル出力押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btnFileOut_Click() Handles btnFileOut.Click
		
		Dim strFileName As String = ""
		Dim intFileNo As Short
		Dim strTmpText As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'ファイルパス取得
		strFileName = fileSaveDialog("テキストファイル(*.txt)" & ControlChars.NullChar & "*.txt")
		If strFileName = "" Then
			Exit Sub
		End If
		
		'一応拡張子を照合してからSAVE
		If StrComp(VB.Right(strFileName, 4), ".txt", 1) <> 0 Then
			strFileName &= ".txt"
		End If
		'上書きだったらとりあえず消してみる
		If Dir6(strFileName) <> vbNullString Then
			Kill((strFileName))
		End If
		'テキストファイルをバイナリモードで書込み
		intFileNo = FreeFile6()
		'ファイルをバイナリモードで開く
		FileOpen6(intFileNo, strFileName, OpenMode.Binary, OpenAccess.Write, OpenShare.Default, -1)
		'ファイルに書き込む内容を作成する
		strTmpText = makFileText()
		'テキストファイルを丸ごと書込み
		FilePut6(intFileNo, strTmpText)
		FileClose6(intFileNo)
		
		If Dir6(strFileName) = vbNullString Then
			MsgBox6("ファイル出力に失敗した可能性があります。" & ControlChars.CrLf & "エクスプローラでファイルが作成されているか確認してください。", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MSGTITLE)
		Else
			MsgBox6("ファイル出力しました。", MsgBoxStyle.Information + MsgBoxStyle.DefaultButton1, MSGTITLE)
		End If

	End Sub

	'--------------------------------------
	'概要
	'   クローズキー押下
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub btn_Close_Click() Handles btn_Close.Click
		
		On Error Resume Next
		Err.Clear()
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmLog' was converted to Me keyword.
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード
	'担当者
	'   江崎泰光
	'履歴
	'   2007/3/20   新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmLog' was converted to Me keyword.
		' UPGRADE_INFO (#0311): Next statement was commented out because it would be invalid in VB.NET.
		'EXCLUDED: Me = Nothing
		
	End Sub

End Class
