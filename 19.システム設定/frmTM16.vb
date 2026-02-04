' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM16

	Private Const MDLNM As String = "TM16"
	
	Private Const CALTYPE_CODE As Short = 0
	'保険区分コード
	Private Const CALTYPE_NAME As Short = 1
	'保険区分名
	Private Const CALTYPE_FROM As Short = 2
	'排気量(FROM)
	Private Const CALTYPE_TO As Short = 3
	'排気量(TO)
	Private Const CALTYPE_DISPNUM As Short = 4
	'表示順番
	Private Const CALTYPE_DELFG As Short = 5
	'削除フラグ 0:未削除(デフォルト) 1:削除済
	Private Const CALTYPE_UPDATETIME As Short = 6
	'最終更新日時
	
	Private Const CALAMT_CALCD As Short = 0
	Private Const CALAMT_CALPER As Short = 1
	'保険期間(月数)
	Private Const CALAMT_CALPRC As Short = 2
	'金額
	Private Const CALAMT_LASTUPDATE As Short = 3
	'最終更新日時
	
	Friend Enum enum_RetVal
		'関数戻り値
		enum_RetVal_OK = 0 '正常
		enum_RetVal_NG = -1 '異常
		enum_Retval_Chkerr = 1 'チェックエラー
		enum_RetVal_Lock = 2 'ロックエラー
	End Enum

	Friend Enum enum_Trans
		'トランザクション決定
		enum_Trans_ForceCommit = 0 '強制コミット
		enum_Trans_ForceRollback = 1 '強制ロールバック
	End Enum

	Private Const BTN_DEL As String = "btn_DelRec"
	Private Const BTN_REG As String = "btn_Regist"
	Private Const BTN_MAINMENU As String = "btn_BackMenu"
	Private Const BTN_SUBMENU As String = "btn_AplMenu"
	
	Private rstMtbCaltype As ADODB.RecordSet 'レコードセットオブジェクト（自賠責保険区分マスタ）
	Private rstMtbCalamt As ADODB.RecordSet 'レコードセットオブジェクト（自賠責保険料マスタ）
	Private PushBtn As Short 'メッセージボックスで押下されたボタンの返り値
	Private mMax_CalType_Cd As Integer
	Private mMax_CalAmt_Cd As Integer
	Private mDeleteGrid2 As Collection
	Private mAllGrid2 As Collection
	Private mBeforeCellData As String = ""
	Private mDisplayItem(2) As Object '初期表示時画面情報
	Private Event_Active As Boolean

	'--------------------------------------
	'概要
	'メニューボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,メニューボタンインデックス
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim RetVal As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		RetVal = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM16", Index, NextScreenId)
		If Err.Number <> 0 Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM16", "btn_AplMenu_Click", CStr(Err.Number), Err.Description)
			Call set_ContEnable()
			Exit Sub
		End If
		
		If Index > 1 Then '左右ボタン以外がクリックされた場合
			'変更がある場合
			If PopDisplayItem() = True Then
				'遷移先画面名を取得する
				Call get_ProcJpNm(NextScreenId)
				
				'保存確認メッセージを表示する
				RetVal = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, NextScreenJpNm)
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If PushBtn = MsgBoxResult.Cancel Then
					Exit Sub
				End If
			End If
			
			'アンロード処理を呼び出す
			Unload6(Me)
		Else '左右ボタンがクリックされた場合
			MenuOffset = ZZ00_Com.MenuBtnIndex
			If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
				btn_AplMenu(2).Enabled = True
				btn_AplMenu(3).Enabled = True
				btn_AplMenu(4).Enabled = True
				btn_AplMenu(5).Enabled = True
				btn_AplMenu(6).Enabled = True
				btn_AplMenu(7).Enabled = True
			End If
			If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
			If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
			If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
			If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
			If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
			If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'保険料追加ボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btnAddCalAmt_Click() Handles btnAddCalAmt.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdCalAmt
			mMax_CalAmt_Cd += 1
			
			'グリッドにデータを追加する
			.AddItem(grdCalType.TextMatrix(grdCalType.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & mMax_CalAmt_Cd)
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
            'TODO: CELL TEST OK
			mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew)
			
			'追加した行のログインIDを編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 1
            .EditCell()
			
			'削除ボタン活性化
			btnDelCalAmt.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険区分名追加ボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btnAddCalType_Click() Handles btnAddCalType.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdCalType
			mMax_CalType_Cd += 1
			
			'ログイン情報グリッドにデータを追加する
			.AddItem(mMax_CalType_Cd & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "1" & ControlChars.Tab & "0" & ControlChars.Tab & "0" & ControlChars.Tab & False & ControlChars.Tab & "")
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'追加した行のログインIDを編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 1
            .EditCell()
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,メニューボタンインデックス
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btnBacktoMenu_Click() Handles btnBacktoMenu.Click
		
		Dim RetVal As Short
		
		On Error Resume Next
		Err.Clear()
		
		'変更がある場合
		If PopDisplayItem() = True Then
			'保存確認メッセージを表示する
			RetVal = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メインメニュー")
			
			'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
			If PushBtn = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If
		
		'遷移先にメインメニュー画面をセットする
		NextScreenId = "KN01"
		
		'アンロード処理を呼び出す
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'保険料削除ボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub btnDelCalAmt_Click() Handles btnDelCalAmt.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim PushBtn As Short '押下ボタン格納用
		Dim cnt As Integer
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdCalAmt
			RetVal = ZZ00_Com.com_showMessage("TM16Q07", Me.hWnd, PushBtn) '(?)選択された保険料を削除してもよろしいですか？(OK,Cancel)
			If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
                    'TODO: CELL TEST OK
					mDeleteGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				For cnt = 1 To mAllGrid2.Count()
					If CInt(Split6(mAllGrid2(cnt), ControlChars.Tab)(4)) = CInt(.TextMatrix(.Row, 4)) Then
						mAllGrid2.Remove(cnt)
						Exit For
					End If
				Next
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					btnDelCalAmt.Enabled = False '削除ボタンを非活性化
				End If
				
				.SetFocus()
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'画面をキャプチャーし、印刷する
		Call ZZ00_Com.com_prtScreenImage '画面をキャプチャーし、印刷する
		
	End Sub

	'--------------------------------------
	'概要
	'登録ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btnRegist_Click() Handles btnRegist.Click
		
		Dim RetVal As frmTM16.enum_RetVal '関数戻り値格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'親グリッドの入力チェック
		RetVal = CheckAll() '全チェック（保険区分名）
		If RetVal = enum_RetVal.enum_Retval_Chkerr Then 'チェックエラーの場合
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		RetVal = ZZ00_Com.com_showMessage("TM16Q01", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		
		'データベーストランザクション開始
		SysDb.BeginTrans()
		
		'作業用ＤＢをシステムＤＢに反映する
		Call db_Update()
		If Err.Number <> 0 Then
			'システムＤＢのトランザクションをロールバックする
			SysDb.RollbackTrans()
			
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM16", "btnRegist_Click", Err.Number, Err.Description)
			Exit Sub
		End If
		
		'システムＤＢのトランザクションをコミット
		SysDb.CommitTrans()
		
		Call GetMaxCode()
		
		'自賠責保険区分マスタオープン
		RetVal = OpenMtbCaltype()
		If (Err.Number <> 0) Or (RetVal <> enum_RetVal.enum_RetVal_OK) Then
			Exit Sub
		End If
		
		'自賠責保険区分子オープン
		RetVal = OpenMtbCalamt()
		If (Err.Number <> 0) Or (RetVal <> enum_RetVal.enum_RetVal_OK) Then
			Exit Sub
		End If
		
		Call set_Grid2Data()
		
		Call PushDisplayItem()
		ZZ00_Com.com_showMessage("K000I31", Me.hWnd, PushBtn, "自賠責保険料情報")
		
	End Sub

	'--------------------------------------
	'概要
	'フォーム読み込み時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim RetVal As frmTM16.enum_RetVal '関数戻り値格納用
		Dim BtRetVal As Short
		Const FUNCNM As String = "Form_Load"

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM16", MenuOffset)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.com_initMenuBtn", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'FlexGridの初期化を行う
        Call ZZ00_Com.com_initFlexGrid(grdCalType, 10, 1, 0, 1) '保険区分名グリッド
		Call ZZ00_Com.com_initFlexGrid(grdCalAmt, 5, 1, 0, 1) '保険料グリッド
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.com_initFlexGrid", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'指定された番号の画像オブジェクトを返却する
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(btnAddCalType, 3001, "新しいレコードを追加します。") '保険区分名追加ボタン
		Call ZZ00_Com.com_initSSCommand(btnAddCalAmt, 3001, "新しいレコードを追加します。") '保険名追加ボタン
		Call ZZ00_Com.com_initSSCommand(btnDelCalAmt, 3002, "選択されたレコードを削除します。") '保険名削除ボタン
		Call ZZ00_Com.com_initSSCommand(btnRegist, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(btnBacktoMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call GetMaxCode()
		
		'自賠責保険区分マスタオープン
		RetVal = OpenMtbCaltype()
		If (Err.Number <> 0) Or (RetVal <> enum_RetVal.enum_RetVal_OK) Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.OpenMtbCaltype", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'自賠責保険区分子オープン
		RetVal = OpenMtbCalamt()
		If (Err.Number <> 0) Or (RetVal <> enum_RetVal.enum_RetVal_OK) Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM16", "Form_Load.OpenMtbCaltype", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
			btn_AplMenu(2).Enabled = True
			btn_AplMenu(3).Enabled = True
			btn_AplMenu(4).Enabled = True
			btn_AplMenu(5).Enabled = True
			btn_AplMenu(6).Enabled = True
			btn_AplMenu(7).Enabled = True
		End If
		If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
		If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
		If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
		If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
		If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
		If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False
		
		Call set_Grid2Data()
		
		Call PushDisplayItem()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim RetVal As Short
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'変更がある場合
			If PopDisplayItem() = True Then
				'保存確認メッセージを表示する
				RetVal = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メインメニュー")
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If PushBtn = MsgBoxResult.Cancel Then
					Cancel = 1
					Exit Sub
				End If
			End If
			
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KN01"
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'フォーム破棄時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel     ,O,フォーム破棄キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		mDeleteGrid2 = Nothing
		mAllGrid2 = Nothing
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'保険料カラム変更後
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex   ,I,保険料カラムインデックス
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalAmt_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdCalAmt.AfterEdit
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		With grdCalAmt
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			'データを変更する
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			'追加行ではない行を変更した場合
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
				If Col = 1 Then
					mDeleteGrid2.Add(.TextMatrix(Row, 0) & ControlChars.Tab & Trim(mBeforeCellData) & ControlChars.Tab & .TextMatrix(Row, 2) & ControlChars.Tab & .TextMatrix(Row, 3) & ControlChars.Tab & .TextMatrix(Row, 4))
					.RowData(Row) = VSFlex7.RowStatusSettings.flexrsNew
				End If
			End If
			
			For cnt = 1 To mAllGrid2.Count()
				If CInt(Split6(mAllGrid2(cnt), ControlChars.Tab)(4)) = CInt(.TextMatrix(Row, 4)) Then
					mAllGrid2.Remove(cnt)
					Exit For
				End If
			Next
            'TODO: CELL TEST OK
			mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row))
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険料カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex   ,I,保険料カラムインデックス
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalAmt_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdCalAmt.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdCalAmt
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'IME設定
            .ImeMode = Windows.Forms.ImeMode.Off
            'modified yukuta end

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki
            '.EditMaxLength = CInt(.ColData(Col)(1))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(2))
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'グリッド編集中の処理
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grdCalAmt_ChangeEdit() Handles grdCalAmt.ChangeEdit

		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdCalAmt
			' MODIFIED esaki	
			If .ColData(.Col)(3) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(3), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(1)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(1)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end

        End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険料エラー時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'DataError  ,I,発生したエラー内容
	'Response   ,O,エラーメッセージを表示するかどうかを指定
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalAmt_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grdCalAmt.Error
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		ShowMsgBox = False
		
	End Sub

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalAmt_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdCalAmt.KeyDown6
		
		Dim cnt As Integer
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalAmt
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdCalAmt)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(2)) = False Then
						'追加行ではない行を変更した場合
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
							If .Col = 1 Then
								mDeleteGrid2.Add(.TextMatrix(.Row, 0) & ControlChars.Tab & .TextMatrix(.Row, 1) & ControlChars.Tab & .TextMatrix(.Row, 2) & ControlChars.Tab & .TextMatrix(.Row, 3) & ControlChars.Tab & .TextMatrix(.Row, 4))
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsNew
							End If
						End If

						.TextMatrix(.Row, .Col) = ""

						For cnt = 1 To mAllGrid2.Count()
							If CInt(Split6(mAllGrid2(cnt), ControlChars.Tab)(4)) = CInt(.TextMatrix(.Row, 4)) Then
								mAllGrid2.Remove(cnt)
								Exit For
							End If
						Next
                        'TODO: CELL TEST OK
						mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row))
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   エディット中キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , エディット中Row
	'   Col             , I , エディット中Col
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalAmt_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdCalAmt.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalAmt
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdCalAmt)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーカス喪失時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalAmt_LostFocus() Handles grdCalAmt.LostFocus
		
		Dim cnt As Integer
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalAmt
			If .EditWindow <> 0 Then '編集モードの場合
				Call grdCalAmt_AfterEdit(.Row, .Col)
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険料行カラム変更時
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdCalAmt_RowColChange() Handles grdCalAmt.RowColChange
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdCalAmt.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        'modified yukuta astart
        'IME制御はBeforeEditへ移動
        'With grdCalAmt
        '	.ShowCell(.Row, .Col)
        '	Select Case .Col
        '		Case 1, 2
        '			'半角モードにする
        '			Call ZZ00_Com.com_FepSet(.hWnd, 3)
        '	End Select
        '          'modified yukuta start
        '          '最初にカーソルがあるセルのデータが消えるので削除
        '          'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
        '          '    .EditCell()
        '          'End If
        '          'modified yukuta end
        '      End With
        'modified yukuta end
		
	End Sub

	'--------------------------------------
	'概要
	'保険区分名変更後時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex   ,I,保険区分名カラムインデックス
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalType_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdCalType.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdCalType
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			'追加行ではない行を変更した場合
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
			End If
		End With
		
	End Sub

	Private Sub grdCalType_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdCalType.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'保険区分名変更前時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex   ,I,保険区分名カラムインデックス
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalType_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdCalType.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdCalType
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'IME設定
            Select Case Col
                Case CALTYPE_NAME
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(1))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(2))
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'グリッド編集中の処理
	'担当者
	'橋本真矢
	'パラメータ
	'ColIndex       ,I,変更のあったカラムのIndex
	'履歴
	'       新規作成    2001/08/25
	'--------------------------------------
	Private Sub grdCalType_ChangeEdit() Handles grdCalType.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdCalType
			' MODIFIED esaki	
			If .ColData(.Col)(3) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(3), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(1)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(1)))
                Dim tbWork As TextBox = .Editor
                tbWork.SelectionStart = tbWork.TextLength
                '「.EditText = ...」でこのイベントが再度実行される
                '以降の処理が２重に実行されるのを防ぐためにExitする
                Exit Sub
            End If
            'modified yukuta end
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険区分名エラー時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'DataError  ,I,発生したエラー内容
	'Response   ,O,エラーメッセージを表示するかどうかを指定
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalType_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grdCalType.Error
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		ShowMsgBox = False
		
	End Sub

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalType_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdCalType.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalType
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdCalType)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(2)) = False Then
						Select Case .Col
							Case 8
								.CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
							Case Else
								.TextMatrix(.Row, .Col) = ""
						End Select
						'追加行ではない行を変更した場合
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
						End If
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   エディット中キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   Row             , I , エディット中Row
	'   Col             , I , エディット中Col
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalType_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdCalType.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalType
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdCalType)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   フォーカス喪失時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub grdCalType_LostFocus() Handles grdCalType.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdCalType
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdCalType_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'保険区分名行変更時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow    ,I,前回カレント行インデックス
	'LastCol    ,I,前回カレントカラムインデックス
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdCalType_RowColChange() Handles grdCalType.RowColChange
		
		Dim RetVal As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdCalType.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        'modified yukuta start
        'IME制御はBeforeEditへ移動
        'With grdCalType
        '	.ShowCell(.Row, .Col)
        '	Select Case .Col
        '		Case CALTYPE_NAME
        '			'日本語モードにする
        '			Call ZZ00_Com.com_FepSet(.hWnd, 1)
        '		Case CALTYPE_FROM, CALTYPE_TO, CALTYPE_DISPNUM
        '			'半角モードにする
        '			Call ZZ00_Com.com_FepSet(.hWnd, 3)
        '	End Select
        '          'modified yukuta start
        '          '最初にカーソルがあるセルのデータが消えるので削除
        '          'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
        '          '    .EditCell()
        '          'End If
        '          'modified yukuta end
        '      End With
        'modified yukuta end

	End Sub

	'--------------------------------------
	'概要
	'全チェック
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function CheckAll() As frmTM16.enum_RetVal
		
		Dim RetVal As frmTM16.enum_RetVal '関数戻り値格納用
		Dim GridItem As Object = Nothing
		Dim cnt As Short 'カウンタ
		Dim Row As Short 'カウンタ
		Dim Row2 As Short 'カウンタ
		Dim clmFrom As Short
		Dim clmTO As Short
		Dim clmFrom2 As Short
		Dim clmTO2 As Short
		Dim colCollection As Collection
		Dim ChkdFg As Boolean
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'保険区分チェック
		With grdCalType
			'単項目チェック
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) = 0 And Len6(Trim(.TextMatrix(Row, 2))) = 0 And Len6(Trim(.TextMatrix(Row, 3))) = 0 And Len6(Trim(.TextMatrix(Row, 4))) = 0 And CBool(.TextMatrix(Row, 8)) = False And .RowData(Row) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", Me.hWnd, PushBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(.TextMatrix(Row, 1))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM16E02", Me.hWnd, PushBtn) '(!)保険区分名に入力された値が不正です。(OK)
						.Row = Row
						.Col = 1
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
					
					If Len6(Trim(.TextMatrix(Row, 2))) = 0 Then '排気量Fromが未入力
						ZZ00_Com.com_showMessage("TM16E06", Me.hWnd, PushBtn) '(!)排気量が指定されていません。(OK)
						.Row = Row
						.Col = 2
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
					
					If Len6(Trim(.TextMatrix(Row, 3))) = 0 Then '排気量Toが未入力
						ZZ00_Com.com_showMessage("TM16E06", Me.hWnd, PushBtn) '(!)排気量が指定されていません。(OK)
						.Row = Row
						.Col = 3
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
					
					If Len6(Trim(.TextMatrix(Row, 4))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM16E03", Me.hWnd, PushBtn) '(!)表示順に入力された値が不正です。(OK)
						.Row = Row
						.Col = 4
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
				End If
			Next
			
			'相関チェック
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) > 0 Or Len6(Trim(.TextMatrix(Row, 2))) > 0 Or Len6(Trim(.TextMatrix(Row, 3))) > 0 Or Len6(Trim(.TextMatrix(Row, 4))) > 0 Or CBool(.TextMatrix(Row, 8)) = True Then
					clmFrom = CShort(IIf(CShort(Len6(Trim(.TextMatrix(Row, 2))) = 0), "0", .TextMatrix(Row, 2)))
					clmTO = CShort(IIf(CShort(Len6(Trim(.TextMatrix(Row, 3))) = 0), "0", .TextMatrix(Row, 3)))
					
					If clmFrom > clmTO Then 'FROMとTOの順序が逆の場合
						ZZ00_Com.com_showMessage("TM16E10", Me.hWnd, PushBtn) '(!)排気量のFromとToの指定に誤りがあります。(OK)
						.Row = Row
						.Col = 2
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
				End If
			Next
		End With
		
		'保険料チェック
		With grdCalAmt
			For Each GridItem In mAllGrid2
				If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1))) = 0 And Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(5) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", Me.hWnd, PushBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(1))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM16E04", Me.hWnd, PushBtn) '(!)保険期間に入力された値が不正です。(OK)
						grdCalType.Row = grdCalType.FindRow(CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Row = .FindRow(CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(4)), 0, 4)
						.Col = 1
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
					
					If Len6(Trim(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM16E05", Me.hWnd, PushBtn) '(!)保険料に入力された値が不正です。(OK)
						grdCalType.Row = grdCalType.FindRow(CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Row = .FindRow(CInt(Split6(GridItem, ControlChars.Tab, -1, CompareMethod.Binary)(4)), 0, 4)
						.Col = 2
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
				End If
			Next
			
			colCollection = New Collection()
			For Row = 1 To mAllGrid2.Count()
				If Len6(Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(1))) > 0 Or Len6(Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Then
					colCollection.Add("1", "#" & Format6(CInt(Split6(mAllGrid2(Row), ControlChars.Tab)(0)), "0000") & Format6(CInt(Split6(mAllGrid2(Row), ControlChars.Tab)(1)), "00"))
					
					If Err.Number <> 0 Then
						Call ZZ00_Com.com_showMessage("TM16E09", Me.hWnd, PushBtn)
						grdCalType.Row = grdCalType.FindRow(CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Row = .FindRow(CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(4)), 0, 4)
						.Col = 1
                        '.EditCell()
						Return enum_RetVal.enum_Retval_Chkerr
					End If
				End If
			Next
			colCollection = Nothing
		End With
		
	End Function

	'--------------------------------------
	'概要
	'ＤＢ更新処理
	'業務制限情報をレコードセットに反映する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	Private Sub db_Update()
		
		Dim sSql As String = ""
		Dim nRet As Short
		Dim nIndex As Short
		Dim sProcId As String = ""
		Dim UpdFlg As Boolean
		Dim nRow As Integer
		Dim objRecSet As ADODB.RecordSet
		Dim objRecSet2 As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_CALTYPE"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To grdCalType.Rows - 1
				Select Case grdCalType.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(grdCalType.TextMatrix(nRow, 1))) > 0 Or Len6(Trim(grdCalType.TextMatrix(nRow, 2))) > 0 Or Len6(Trim(grdCalType.TextMatrix(nRow, 3))) > 0 Or Len6(Trim(grdCalType.TextMatrix(nRow, 4))) > 0 Or CBool(grdCalType.TextMatrix(nRow, 8)) = True Then
							.AddNew()
							.Fields("caltype_cd").Value = CInt(grdCalType.TextMatrix(nRow, 0))
							.Fields("caltype_nm").Value = Trim(grdCalType.TextMatrix(nRow, 1))
							.Fields("cal_tedfrom").Value = CInt(grdCalType.TextMatrix(nRow, 2))
							.Fields("cal_tedto").Value = CInt(grdCalType.TextMatrix(nRow, 3))
							.Fields("dsp_num").Value = CInt(grdCalType.TextMatrix(nRow, 4))
							.Fields("del_flg").Value = -CBool(grdCalType.TextMatrix(nRow, 8))
							.Fields("last_update").Value = Now
							.Fields("Last_Day").Value = CInt(grdCalType.TextMatrix(nRow, 5)) '1:月末日付を使用する　2:同日を使用する
							.Fields("Inv_Last_Day").Value = CInt(grdCalType.TextMatrix(nRow, 6)) '0:未設定 1:前日を使用する　2;翌日を使用する
							.Fields("Leap_Day").Value = CInt(grdCalType.TextMatrix(nRow, 7)) '0:制御なし　1:翌月１日まで　2:同月末日まで
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("caltype_cd = " & CInt(grdCalType.TextMatrix(nRow, 0)))
						.Fields("caltype_cd").Value = CInt(grdCalType.TextMatrix(nRow, 0))
						.Fields("caltype_nm").Value = Trim(grdCalType.TextMatrix(nRow, 1))
						.Fields("cal_tedfrom").Value = CInt(grdCalType.TextMatrix(nRow, 2))
						.Fields("cal_tedto").Value = CInt(grdCalType.TextMatrix(nRow, 3))
						.Fields("dsp_num").Value = CInt(grdCalType.TextMatrix(nRow, 4))
						.Fields("del_flg").Value = -CBool(grdCalType.TextMatrix(nRow, 8))
						.Fields("last_update").Value = Now
						.Fields("Last_Day").Value = CInt(grdCalType.TextMatrix(nRow, 5)) '1:月末日付を使用する　2:同日を使用する
						.Fields("Inv_Last_Day").Value = CInt(grdCalType.TextMatrix(nRow, 6)) '0:未設定 1:前日を使用する　2;翌日を使用する
						.Fields("Leap_Day").Value = CInt(grdCalType.TextMatrix(nRow, 7)) '0:制御なし　1:翌月１日まで　2:同月末日まで
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_CALAMT"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To mDeleteGrid2.Count()
				.MoveFirst()
				
				.Find("caltype_cd = " & Split6(mDeleteGrid2(nRow), ControlChars.Tab)(0))
				.Find("cal_per = " & Split6(mDeleteGrid2(nRow), ControlChars.Tab)(1))
				If Err.Number = 0 Then
					.Delete()
				End If
				
				Err.Clear()
			Next
			
			For nRow = 1 To mAllGrid2.Count()
				Select Case CInt(Split6(mAllGrid2(nRow), ControlChars.Tab)(5))
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(mAllGrid2(nRow), ControlChars.Tab, -1, CompareMethod.Binary)(1))) > 0 Or Len6(Trim(Split6(mAllGrid2(nRow), ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Then
							'2002/03/20 ↓追加 日立INS 松本 故障表番号S-034のため
							sSql = "SELECT * FROM MTB_CALTYPE WHERE caltype_cd = " & Split6(mAllGrid2(nRow), ControlChars.Tab)(0)
							nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet2)
							objRecSet2.Close()
							objRecSet2 = Nothing
							If nRet > 1 Then 'ロック失敗、その他のエラーの場合
								Exit Sub
							End If
							
							If nRet = 0 Then 'データが存在した場合
								'2002/03/20 ↑追加 日立INS 松本 故障表番号S-034のため
								.AddNew()
								.Fields("caltype_cd").Value = CInt(Split6(mAllGrid2(nRow), ControlChars.Tab)(0))
								.Fields("cal_per").Value = CInt(Split6(mAllGrid2(nRow), ControlChars.Tab)(1))
								.Fields("cal_prc").Value = CDec(Split6(mAllGrid2(nRow), ControlChars.Tab)(2))
								.Fields("last_update").Value = Now
								.Update()
							End If '2002/03/20 追加 日立INS 松本 故障表番号S-034のため
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("caltype_cd = " & Split6(mAllGrid2(nRow), ControlChars.Tab)(0))
						.Find("cal_per = " & Split6(mAllGrid2(nRow), ControlChars.Tab)(1))
						.Fields("caltype_cd").Value = CInt(Split6(mAllGrid2(nRow), ControlChars.Tab)(0))
						.Fields("cal_per").Value = CInt(Split6(mAllGrid2(nRow), ControlChars.Tab)(1))
						.Fields("cal_prc").Value = CDec(Split6(mAllGrid2(nRow), ControlChars.Tab)(2))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'最大コード取得
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub GetMaxCode()
		
		Dim RetVal As Short
		Dim SQLString As String = "SELECT Max(caltype_cd) as max_data FROM MTB_CALTYPE"
		Dim rstRecordset As ADODB.RecordSet
		
		'テーブルオープン（その他項目内容(個人)マスタ）
		
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal <> 0 Then
			Exit Sub
		End If
		
		mMax_CalType_Cd = IIf(CShort(IsNull6(rstRecordset.Fields("max_data").Value)), 0, rstRecordset.Fields("max_data").Value)
		mMax_CalAmt_Cd = 0
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'グリッド書式設定（保険料）
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function InitMtbCalamt() As Object
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdCalAmt
			.TextMatrix(0, 1) = "保険期間"
			.TextMatrix(0, 2) = "保険料"
			
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColWidth(1) = 2495
			.ColWidth(2) = 4410
			.ColHidden(3) = True
			.ColHidden(4) = True
			.AutoResize = False
			
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(2) = "#,##0"
			
			.ColData(0) = Array6("caltype_cd", "0", True, "")
			.ColData(1) = Array6("cal_per", "2", False, "0123456789")
			.ColData(2) = Array6("cal_prc", "6", False, "0123456789")
			.ColData(3) = Array6("last_update", "0", True, "")
		End With
		
		Call MoveFirstCell(grdCalAmt)
		
	End Function

	'--------------------------------------
	'概要
	'グリッド書式設定（保険区分名）
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function InitMtbCalType() As Object
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdCalType
			.TextMatrix(0, 0) = "コード"
			.TextMatrix(0, 1) = "保険区分名"
			.TextMatrix(0, 2) = "排気量(From)"
			.TextMatrix(0, 3) = "排気量(To)"
			.TextMatrix(0, 4) = "表示順"
			.TextMatrix(0, 8) = "削除"
			
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColWidth(1) = 3435
			.ColWidth(2) = 1245
			.ColWidth(3) = 1050
			.ColWidth(4) = 735
			.ColHidden(5) = True
			.ColHidden(6) = True
			.ColHidden(7) = True
			.ColWidth(8) = 540
			.ColHidden(9) = True
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 9) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColFormat(0) = "0###"
			.ColDataType(8) = VSFlex7.DataTypeSettings.flexDTBoolean
			
			.ColData(0) = Array6("caltype_cd", 4, True, "")
			.ColData(1) = Array6("caltype_nm", 30, False, "")
			.ColData(2) = Array6("cal_tedfrom", 4, False, "0123456789")
			.ColData(3) = Array6("cal_tedto", 4, False, "0123456789")
			.ColData(4) = Array6("dsp_num", 4, False, "0123456789")
			.ColData(8) = Array6("del_flg", 0, False, "")
			.ColData(9) = Array6("last_update", 0, True, "")
			.ColData(5) = Array6("last_day", 0, False, "")
			.ColData(6) = Array6("inv_last_day", 0, False, "")
			.ColData(7) = Array6("leap_day", 0, False, "")
			
		End With
		
		Call MoveFirstCell(grdCalType)
		
	End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定（保険料）
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'CalTypeCd  ,I,保険区分コード
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Function OpenMtbCalamt() As frmTM16.enum_RetVal
		
		Dim SQLString As String = "" 'SQL文字列編集用
		Dim RetVal As Short
		Dim cnt As Integer
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'レコードセットオープン（自賠責保険料マスタ）
		SQLString = "SELECT * FROM mtb_calamt"
		
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "cal_per", rstMtbCalamt)
		If RetVal > 1 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		With rstMtbCalamt
			Do While Not .EOF
				mMax_CalAmt_Cd += 1
				
				mAllGrid2.Add(.Fields(0).Value & ControlChars.Tab & .Fields(1).Value & ControlChars.Tab & .Fields(2).Value & ControlChars.Tab & .Fields(3).Value & ControlChars.Tab & mMax_CalAmt_Cd & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated)
				
				rstMtbCalamt.MoveNext()
			Loop
		End With
		
		Call InitMtbCalamt()
		
		If rstMtbCalamt.EOF = True And rstMtbCalamt.BOF = True Then
			btnDelCalAmt.Enabled = False
		Else
			btnDelCalAmt.Enabled = True
		End If
		
	End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定（保険区分名）
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Function OpenMtbCaltype() As frmTM16.enum_RetVal
		
		Dim SQLString As String = "" 'SQL文字列編集用
		Dim RetVal As Short
		Dim nRow As Integer
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'レコードセットオープン（自賠責保険料マスタ）
		SQLString = "SELECT * FROM mtb_caltype"
		
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "dsp_num", rstMtbCaltype)
		If RetVal > 1 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		'グリッド設定
		If rstMtbCaltype.RecordCount > 100 Then '100件以上データが存在する場合
			grdCalType.VirtualData = False '全てのデータを取得する
		End If
        grdCalType.DataSource = rstMtbCaltype 'データソース設定
        grdCalType.DataSource = Nothing
        'ZZ00_Com.SetGridVB6VSFlex(grdCalType, rstMtbCaltype)	'データソース設定(ラッパー用)
		mAllGrid2 = Nothing
		mAllGrid2 = New Collection()
		mDeleteGrid2 = Nothing
		mDeleteGrid2 = New Collection()
		
		'全ての読み込んだ行に"読込"マークをつける
		For nRow = 1 To grdCalType.Rows - 1
			grdCalType.RowData(nRow) = VSFlex7.RowStatusSettings.flexrsUpdated
		Next
		
		Call InitMtbCalType()
		
	End Function

	'--------------------------------------
	'概要
	'コントロール抑止処理
	'エラー発生時に各コントロールを抑止する
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub set_ContEnable()
		
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'自賠責保険区分グリッドの抑止
		grdCalType.Enabled = False
		
		'自賠責保険料グリッドの抑止
		grdCalAmt.Enabled = False
		
		'追加/削除ボタンの抑止
		btnAddCalType.Enabled = False
		btnAddCalAmt.Enabled = False
		btnDelCalAmt.Enabled = False
		
		'登録ボタンの抑止
		btnRegist.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'設定処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Sub set_Grid2Data()
		
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next
		Err.Clear()
		
		With grdCalAmt
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Rows = 1
			
			If mAllGrid2 Is Nothing Then
				Exit Sub
			End If
			
			For Each Grid2Item In mAllGrid2
				If Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CStr(CInt(grdCalType.TextMatrix(grdCalType.Row, 0))) Then
					.AddItem(Grid2Item)
				End If
				.RowData(.Rows - 1) = CInt(Split6(Grid2Item, ControlChars.Tab)(5))
			Next
			
			If .Rows - 1 > 0 Then
				btnDelCalAmt.Enabled = True
			Else
				btnDelCalAmt.Enabled = False
			End If
			
		End With
		
		Event_Active = False
        'MODIFID yamano  CELL->TEXTMATRIX
        'If grdCalType.Cell(VSFlex7.CellPropertySettings.flexcpText, grdCalType.Row, 5) = 1 Then
        If grdCalType.TextMatrix(grdCalType.Row, 5) = "1" Then
            LastDay(0).Value = True
            lblType1(1).Enabled = False
            Non_Day(0).Enabled = False
            Non_Day(1).Enabled = False

        Else
            LastDay(1).Value = True
            lblType1(1).Enabled = True
            Non_Day(0).Enabled = True
            Non_Day(1).Enabled = True
        End If
        'MODIFID yamano  CELL->TEXTMATRIX
        'If grdCalType.Cell(VSFlex7.CellPropertySettings.flexcpText, grdCalType.Row, 6) = 2 Then
        If grdCalType.TextMatrix(grdCalType.Row, 6) = "2" Then
            Non_Day(1).Value = True
        Else
            Non_Day(0).Value = True
        End If
        'MODIFID yamano  CELL->TEXTMATRIX
        'Select Case grdCalType.Cell(VSFlex7.CellPropertySettings.flexcpText, grdCalType.Row, 7)
        Select Case grdCalType.TextMatrix(grdCalType.Row, 7)
            Case "0"
                Leap_Ctl(0).Value = True
            Case "1"
                Leap_Ctl(1).Value = True
            Case "2"
                Leap_Ctl(2).Value = True
        End Select
        Event_Active = True

        grdCalAmt.Redraw = VSFlex7.RedrawSettings.flexRDDirect

        Call MoveFirstCell(grdCalAmt)

    End Sub

	'--------------------------------------
	'概要
	'バリアント→文字列変換
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'VarValue    ,I,変換対象データ
	'DefaultValue,I,デフォルト値
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function Variant2String(ByVal VarValue As Object, Optional ByVal DefaultValue As String = "") As String
		
		On Error Resume Next 'エラー保留
		Err.Clear()

		If IsObject6(VarValue) = True Then
			Return DefaultValue
		ElseIf IsEmpty6(VarValue) = True Then
			Return DefaultValue
		ElseIf IsNull6(VarValue) = True Then
			Return DefaultValue
		ElseIf Len6(CStr(VarValue)) = 0 Then
			Return DefaultValue
		Else
			Return CStr(VarValue)
		End If
		
	End Function

	'-------------------------------------
	'概要
	'   画面情報退避
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Sub PushDisplayItem()
		
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next
		Err.Clear()

		With grdCalType
			If .Rows - 1 = 0 Then
				mDisplayItem(1) = ""
			Else
                'TODO: CELL TEST OK
				mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		mDisplayItem(2) = ""
		For Each Grid2Item In mAllGrid2
			mDisplayItem(2) = mDisplayItem(2) & Grid2Item & ControlChars.NewLine
		Next
		
		Err.Clear()
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報変更通知
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , False:変更なし True:変更あり
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		Dim DisplayItem As String = ""
		Dim Grid2Item As Object = Nothing
		Dim ChangeFg As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		ChangeFg = True
		
		With grdCalType
			If .Rows - 1 = 0 Then
				ChangeFg = ChangeFg And mDisplayItem(1) = ""
			Else
                'TODO: CELL TEST OK
				ChangeFg = ChangeFg And mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		DisplayItem = ""
		For Each Grid2Item In mAllGrid2
			DisplayItem = DisplayItem & Grid2Item & ControlChars.NewLine
		Next
		
		ChangeFg = ChangeFg And mDisplayItem(2) = DisplayItem
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

	Private Sub LastDay_Click(ByRef Index As Short)
		'--------------------------------------
		'概要
		'開始日が月末ボタン押下時
		'担当者
		'橋本真矢
		'ﾊﾟﾗﾒｰﾀ
		'なし
		'履歴
		'       新規作成    2001/09/14
		'--------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		If Event_Active = True Then
			grdCalType.TextMatrix(grdCalType.Row, 5) = Index + 1
			Call grdCalType_AfterEdit(grdCalType.Row, 6)
			
			Select Case Index
				Case 0
					lblType1(1).Enabled = False
					Non_Day(0).Enabled = False
					Non_Day(1).Enabled = False
                    grdCalType.TextMatrix(grdCalType.Row, 6) = "0"
					Call grdCalType_AfterEdit(grdCalType.Row, 6)
				Case 1
					lblType1(1).Enabled = True
					Non_Day(0).Enabled = True
					Non_Day(1).Enabled = True
			End Select
		End If
		Err.Clear()
		
	End Sub

	Private Sub Leap_Ctl_Click(ByRef Index As Short)
		'--------------------------------------
		'概要
		'うるう日の設定
		'担当者
		'鶴長政則
		'ﾊﾟﾗﾒｰﾀ
		'なし
		'履歴
		'       新規作成    2001/09/14
		'--------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		If Event_Active = True Then
			grdCalType.TextMatrix(grdCalType.Row, 7) = Index
			Call grdCalType_AfterEdit(grdCalType.Row, 7)
		End If
		Err.Clear()
		
	End Sub

	Private Sub Non_Day_Click(ByRef Index As Short)
		'--------------------------------------
		'概要
		'その日
		'担当者
		'鶴長政則
		'ﾊﾟﾗﾒｰﾀ
		'なし
		'履歴
		'       新規作成    2001/09/14
		'--------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		If Event_Active = True Then
			grdCalType.TextMatrix(grdCalType.Row, 6) = Index + 1
			Call grdCalType_AfterEdit(grdCalType.Row, 6)
		End If
		Err.Clear()
		
	End Sub

End Class
