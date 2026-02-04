' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM21

	'--------------------------------------
	'概要
	'TM21 登録書類その他項目登録
	'登録書類のその他項目名・項目内用の登録を行う。
	'担当者
	'松本洋介
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	
	Private Const MDLNM As String = "TM21"
	
	Private Const OPTHEDRGT_CODE As Short = 0
	'その他項目設定:項目名  :コード
	Private Const OPTHEDRGT_NAME As Short = 1
	'その他項目設定:項目名  :項目名
	Private Const OPTHEDRGT_LAST As Short = 2
	'その他項目設定:項目名  :最終更新日時
	Private Const OPTHEDCONTRGT_CODE As Short = 0
	'その他項目設定:項目内容:項目内容
	Private Const OPTHEDCONTRGT_NAME As Short = 1
	'その他項目設定:項目内容:表示順
	Private Const OPTHEDCONTRGT_LAST As Short = 2
	'その他項目設定:項目内容:最終更新日時
	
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
	Private Const PROC_OK As Short = 0
	Private Const PROC_NG As Short = 1
	
	Private rstMtbOpthedRgt As ADODB.RecordSet 'レコードセットオブジェクト（その他項目名(登録書類)マスタ）
	Private rstMtbOpthedContRgt As ADODB.RecordSet 'レコードセットオブジェクト（その他項目内容(登録書類)マスタ）
	Private PushBtn As Short 'メッセージボックスで押下されたボタンの返り値
	Private mBeforeCellData As String = ""
	Private mDisplayItem(2) As Object '初期表示時画面情報
	Private mAllGrid2 As Collection
	Private mDeleteGrid2 As Collection
	
	Private mMaxCode1 As Integer
	Private mMaxCode2 As Integer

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
		RetVal = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM21", Index, NextScreenId)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM20", "btn_AplMenu_Click", CStr(Err.Number), Err.Description)
			Call DisableBtn()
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
	'追加ボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub cmdAdd_Click() Handles cmdAdd.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdOpthedContRgt
			'コード最大値の取得
			mMaxCode2 += 1
			
			'グリッドにデータを追加する
			.AddItem(mMaxCode2 & ControlChars.Tab & grdOpthedRgt.TextMatrix(grdOpthedRgt.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'グリッドコレクションに追加する
			'TODO: CELL TEST OK
			mAllGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew)
			
			'追加した行を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'削除ボタン活性化
			cmdDel.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub cmdBacktoMenu_Click() Handles cmdBacktoMenu.Click
		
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
	'削除ボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdDel_Click() Handles cmdDel.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim Row As Integer
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		RetVal = ZZ00_Com.com_showMessage("TM21Q05", Me.hWnd, PushBtn) '(?)選択された保険料を削除してもよろしいですか？(OK,Cancel)
		If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
			With grdOpthedContRgt 'カレントレコード削除
				'選択された行に"追加"マークがついていない場合
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'削除されたデータとして退避しておく
					'TODO: CELL TEST OK 
					mDeleteGrid2.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				For Row = 1 To mAllGrid2.Count()
					If CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(.Row, 0)) Then
						mAllGrid2.Remove(Row)
						Exit For
					End If
				Next
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					cmdDel.Enabled = False '削除ボタンを非活性化
				End If
				
				.SetFocus()
			End With
		End If
		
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
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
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
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
        Dim myCom As ADODB.Command 'コマンドオブジェクト
		Dim RetVal As frmTM21.enum_RetVal '関数戻り値格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'グリッドの全チェック
		RetVal = CheckAll()
		If RetVal = enum_RetVal.enum_Retval_Chkerr Then
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		RetVal = ZZ00_Com.com_showMessage("TM21Q06", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		Me.Enabled = False
		'データベーストランザクション開始
		SysDb.BeginTrans()
		
		Call db_Update()
		If Err.Number <> 0 Then
			SysDb.RollbackTrans() 'システムＤＢのトランザクションをロールバックする
			
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM21", "cmdRegist_Click.com_dbMakeWkTbl", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			Me.Enabled = True
			Exit Sub
		End If
		
		'システムＤＢのトランザクションをコミット
		SysDb.CommitTrans()
		Me.Enabled = True
		
		RetVal = GetMaxCode()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.GetMaxCode", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		RetVal = OpenRecordset1()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.OpenRecordset1", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		RetVal = OpenRecordset2()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.OpenRecordset2", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call set_Grid2()
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.Set_Grid2", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call PushDisplayItem()
		RetVal = ZZ00_Com.com_showMessage("K000I31", 0, PushBtn, "登録書類出力項目情報")
		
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
		
		Dim RetVal As frmTM21.enum_RetVal '関数戻り値格納用
		Dim BtnRet As Short
		Const FUNCNM As String = "Form_Load"

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM21", MenuOffset)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.com_initMenuBtn", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'FlexGridの初期化を行う
		Call ZZ00_Com.com_initFlexGrid(grdOpthedRgt, 3, 1, 0, 1) '項目設定:項目名グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedContRgt, 5, 1, 0, 1) '項目設定:項目内容グリッド
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.com_initTDBG", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'指定された番号の画像オブジェクトを返却する
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdAdd, 3001, "新しいレコードを追加します。") '個人その他項目設定:追加ボタン
		Call ZZ00_Com.com_initSSCommand(cmdDel, 3002, "選択されたレコードを削除します。") '個人その他項目設定:削除ボタン
		Call ZZ00_Com.com_initSSCommand(cmdRegist, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(cmdBacktoMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		RetVal = GetMaxCode()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.GetMaxCode", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		RetVal = OpenRecordset1()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.OpenRecordset1", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		RetVal = OpenRecordset2()
		If RetVal <> enum_RetVal.enum_RetVal_OK Or Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.OpenRecordset2", CStr(Err.Number), Err.Description)
			Call DisableBtn()
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call set_Grid2()
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM21", "Form_Load.Set_Grid2", CStr(Err.Number), Err.Description)
			Call DisableBtn()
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
		
		mAllGrid2 = Nothing
		mDeleteGrid2 = Nothing
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'グリッド編集後の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       ,I,編集された列を示す整数値
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContRgt_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedContRgt.AfterEdit
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContRgt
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
			
			For cnt = 1 To mAllGrid2.Count()
				If CInt(Split6(mAllGrid2(cnt), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(Row, 0)) Then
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
	'グリッド編集前の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       ,I,編集された列を示す整数値
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContRgt_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedContRgt.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContRgt
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

            ' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(1))
			
			'変更前のデータを退避する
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
	Private Sub grdOpthedContRgt_ChangeEdit() Handles grdOpthedContRgt.ChangeEdit

		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedContRgt
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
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
	'ログイン情報グリッド上でエラー発生時の処理
	'エラー番号を判定し、重複エラーの場合を拾う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'DataError      ,I,エラー番号
	'Response       ,O,TDBGridのエラーメッセージを出力するか否か
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContRgt_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grdOpthedContRgt.Error
		
		On Error Resume Next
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
	Private Sub grdOpthedContRgt_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedContRgt.KeyDown6
		
		Dim cnt As Integer
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContRgt
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContRgt)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""

						'追加行ではない行を変更した場合
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
						End If

						For cnt = 1 To mAllGrid2.Count()
							If CInt(Split6(mAllGrid2(cnt), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(.Row, 0)) Then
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
	Private Sub grdOpthedContRgt_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedContRgt.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContRgt
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContRgt)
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
	Private Sub grdOpthedContRgt_LostFocus() Handles grdOpthedContRgt.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContRgt
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedContRgt_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'登録書類その他項目内容グリッド行カラム移動時
	'担当者
	'太田知克
	'パラメータ
	'ColIndex       ,I,クリックされてカラムのIndex
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub grdOpthedContRgt_RowColChange() Handles grdOpthedContRgt.RowColChange
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedContRgt.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedContRgt
			.ShowCell(.Row, .Col)
			
			Select Case .Col
				Case 2
					DoEvents6()
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
					DoEvents6()
				Case 3
					DoEvents6()
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
					DoEvents6()
			End Select
            'modified yukuta start
            '最初にカーソルがあるセルのデータが消えるので削除
            'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
            '    .EditCell()
            'End If
            'modified yukuta end
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'ログイン情報グリッド編集時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       ,I,編集された列を示す整数値
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedRgt_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedRgt.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedRgt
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

	Private Sub grdOpthedRgt_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdOpthedRgt.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'ログイン情報グリッド編集時前の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       ,I,編集された列を示す整数値
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedRgt_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedRgt.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedRgt
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(1))
			
			'変更前のデータを退避する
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
	Private Sub grdOpthedRgt_ChangeEdit() Handles grdOpthedRgt.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedRgt
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If

            'modified yukuta start
            t = .EditText
            ' 最大文字数を超える場合はカットする
            If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > CInt(.ColData(.Col)(0)) Then
                .EditText = ZZ00_Com.MidB(t, 1, CInt(.ColData(.Col)(0)))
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
	'ログイン情報グリッド上でエラー発生時の処理
	'エラー番号を判定し、重複エラーの場合を拾う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'DataError      ,I,エラー番号
	'Response       ,O,TDBGridのエラーメッセージを出力するか否か
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedRgt_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grdOpthedRgt.Error
		
		On Error Resume Next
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
	Private Sub grdOpthedRgt_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedRgt.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedRgt
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedRgt)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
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
	Private Sub grdOpthedRgt_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedRgt.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedRgt
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedRgt)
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
	Private Sub grdOpthedRgt_LostFocus() Handles grdOpthedRgt.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedRgt
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedRgt_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'登録書類その他項目名グリッド行カラム変更時
	'担当者
	'松本洋介
	'パラメータ
	'LastRow        , I ,変更前の行
	'LastCol        , I ,変更前のカラム
	'履歴
	'       新規作成    2001/08/27
	'--------------------------------------
	Private Sub grdOpthedRgt_RowColChange() Handles grdOpthedRgt.RowColChange
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedRgt.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedRgt
			.ShowCell(.Row, .Col)
			Select Case .Col
				Case 0
					DoEvents6()
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
					DoEvents6()
				Case 1
					DoEvents6()
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
					DoEvents6()
			End Select
            'modified yukuta start
            '最初にカーソルがあるセルのデータが消えるので削除
            'If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
            '    .EditCell()
            'End If
            'modified yukuta end
        End With
		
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
	Private Function CheckAll() As frmTM21.enum_RetVal
		
		Dim Row As Integer
		Dim Grid2Item As Object = Nothing
		Dim ChkdFg As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedRgt
			'単項目チェック
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) = 0 Then '入力なし
					ZZ00_Com.com_showMessage("TM21E02", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
					CheckAll = enum_RetVal.enum_Retval_Chkerr
					.SetFocus()
					.Row = Row
					.Col = 1
                    '.EditCell()
					Exit Function
				End If
			Next
		End With
		
		With grdOpthedContRgt
			For Each Grid2Item In mAllGrid2
				If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(5) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						'2002/02/28 ↓変更 日立INS 松本 メッセージボックス変
						'                    ZZ00_Com.com_showMessage "K000Q34", frmTM16.hwnd, PushBtn
						ZZ00_Com.com_showMessage("K000Q34", Me.hWnd, PushBtn)
						'2002/02/28 ↑変更 日立INS 松本 メッセージボックス変
						If PushBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM21E03", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAll = enum_RetVal.enum_Retval_Chkerr
						.SetFocus()
						grdOpthedRgt.Row = grdOpthedRgt.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
						.Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 Then '入力なし
						ZZ00_Com.com_showMessage("TM21E04", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAll = enum_RetVal.enum_Retval_Chkerr
						.SetFocus()
						grdOpthedRgt.Row = grdOpthedRgt.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
						.Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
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
		
		Dim RetVal As Short
		Dim Row As Integer
		
		Dim recRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'レコードセットを作成
		SQLString = "SELECT * FROM MTB_OPTHEDRGT"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", recRecordset)
		If RetVal > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With recRecordset
			For Row = 1 To grdOpthedRgt.Rows - 1
				Select Case grdOpthedRgt.RowData(Row)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						.AddNew()
						.Fields("opthed_rgtcd").Value = CInt(grdOpthedRgt.TextMatrix(Row, 0))
						.Fields("opthed_rgtnm").Value = Trim(grdOpthedRgt.TextMatrix(Row, 1))
						.Fields("last_update").Value = Now
						.Update()
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthed_rgtcd = " & CInt(grdOpthedRgt.TextMatrix(Row, 0)))
						.Fields("opthed_rgtcd").Value = CInt(grdOpthedRgt.TextMatrix(Row, 0))
						.Fields("opthed_rgtnm").Value = Trim(grdOpthedRgt.TextMatrix(Row, 1))
						.Fields("last_update").Value = Now
						.Update()
				End Select
				
				If Err.Number <> 0 Then
					Exit Sub
				End If
			Next
		End With
		
		recRecordset.Close()
		recRecordset = Nothing
		
		'レコードセットを作成
		SQLString = "SELECT * FROM MTB_OPTHEDCONTRGT"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", recRecordset)
		If RetVal > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With recRecordset
			For Row = 1 To mDeleteGrid2.Count()
				.MoveFirst()
				
				.Find("opthedcont_rgtcd = " & CInt(Split6(mDeleteGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)))
				If Err.Number = 0 Then
					.Delete()
				End If
				
				Err.Clear()
			Next
			
			For Row = 1 To mAllGrid2.Count()
				Select Case CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(5))
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
							.AddNew()
							.Fields("opthedcont_rgtcd").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0))
							.Fields("opthed_rgtcd").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(1))
							.Fields("opthedcont_rgt").Value = Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(2))
							.Fields("dsp_num").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthedcont_rgtcd = " & CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)))
						.Fields("opthedcont_rgtcd").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0))
						.Fields("opthed_rgtcd").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(1))
						.Fields("opthedcont_rgt").Value = Trim(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(2))
						.Fields("dsp_num").Value = CInt(Split6(mAllGrid2(Row), ControlChars.Tab, -1, CompareMethod.Binary)(3))
						.Fields("last_update").Value = Now
						.Update()
				End Select
				
				If Err.Number <> 0 Then
					Exit Sub
				End If
			Next
		End With
		
		recRecordset.Close()
		recRecordset = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'システムエラー時に画面のボタン・グリッドを抑止する
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub DisableBtn()
		
		cmdAdd.Enabled = False
		cmdDel.Enabled = False
		cmdRegist.Enabled = False
		
		grdOpthedContRgt.Enabled = False
		grdOpthedRgt.Enabled = False
		
	End Sub

	'--------------------------------------
	'概要
	'最大コード取得処理
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Function GetMaxCode() As frmTM21.enum_RetVal
		
		Dim RetVal As Short
		Dim SQLString As String = "SELECT Max(opthed_rgtcd) FROM MTB_OPTHEDRGT"
		Dim recRecordset As ADODB.RecordSet
		
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", recRecordset)
		If RetVal > 0 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		If IsNull6(recRecordset.Fields(0).Value) Then
			mMaxCode1 = 0
		Else
			mMaxCode1 = recRecordset.Fields(0).Value
		End If
		
		recRecordset.Close()
		recRecordset = Nothing
		
		SQLString = "SELECT Max(opthedcont_rgtcd) FROM MTB_OPTHEDCONTRGT"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", recRecordset)
		If RetVal > 0 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		If IsNull6(recRecordset.Fields(0).Value) Then
			mMaxCode2 = 0
		Else
			mMaxCode2 = recRecordset.Fields(0).Value
		End If
		
		recRecordset.Close()
		recRecordset = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'グリッド書式設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function InitGrid1() As Object
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdOpthedRgt
			'列見出し設定
			.TextMatrix(0, 0) = "コード"
			.TextMatrix(0, 1) = "項目名"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColWidth(0) = 645
            .ColWidth(1) = 5000
			.ColHidden(2) = True
			
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("20", False, "")
			.ColData(2) = Array6("0", True, "")
			
			.ColFormat(0) = "0###"
		End With
		
		Call MoveFirstCell(grdOpthedRgt)
		
	End Function

	'--------------------------------------
	'概要
	'グリッド書式設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function InitGrid2() As Object
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdOpthedContRgt
			'列見出し設定
			.TextMatrix(0, 2) = "項目内容"
			.TextMatrix(0, 3) = "表示順"
			
			'表示形式設定
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			.ColHidden(0) = True
			.ColHidden(1) = True
			.ColWidth(2) = 4900
			.ColWidth(3) = 800
			.ColHidden(4) = True
			
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			.ColData(0) = Array6("0", True, "")
			.ColData(1) = Array6("0", True, "")
			.ColData(2) = Array6("30", False, "")
			.ColData(3) = Array6("4", False, "0123456789")
			.ColData(4) = Array6("0", True, "")
		End With
		
		Call MoveFirstCell(grdOpthedContRgt)
		
	End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Function OpenRecordset1() As frmTM21.enum_RetVal
		
		Dim RetVal As Short
		Dim Row As Integer
		Dim recRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'レコードセットオープン
		SQLString = "SELECT * FROM mtb_opthedrgt"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "opthed_rgtcd", recRecordset)
		If RetVal > 1 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		'グリッド設定
		If recRecordset.RecordCount > 100 Then '100件以上データが存在する場合
			grdOpthedRgt.VirtualData = False '全てのデータを取得する
		End If
        'MODIFIED yamano
        'grdOpthedRgt.DataSource = recRecordset 'データソース設定
		'grdOpthedRgt.DataSource = Nothing
		ZZ00_Com.SetGridVB6VSFlex(grdOpthedRgt, recRecordset)	'データソース設定(ラッパー用)
		mAllGrid2 = Nothing	'データ格納領域設定
		mAllGrid2 = New Collection()
		mDeleteGrid2 = Nothing '削除データ格納領域設定
		mDeleteGrid2 = New Collection()
		
		'全ての読み込んだ行に"読込"マークをつける
		For Row = 1 To grdOpthedRgt.Rows - 1
			grdOpthedRgt.RowData(Row) = VSFlex7.RowStatusSettings.flexrsUpdated
		Next
		
		recRecordset.Close()
		recRecordset = Nothing
		
		grdOpthedRgt.Redraw = VSFlex7.RedrawSettings.flexRDNone
		Call InitGrid1()
		grdOpthedRgt.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		
		Return enum_RetVal.enum_RetVal_OK
		
	End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Function OpenRecordset2() As frmTM21.enum_RetVal
		
		Dim RetVal As Short
		Dim recRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'レコードセットオープン
		SQLString = "SELECT * FROM mtb_opthedcontrgt"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "dsp_num", recRecordset)
		If RetVal > 1 Then
			Return enum_RetVal.enum_RetVal_NG
		End If
		
		Do While Not recRecordset.EOF
			mAllGrid2.Add(recRecordset.Fields(0).Value & ControlChars.Tab & recRecordset.Fields(1).Value & ControlChars.Tab & recRecordset.Fields(2).Value & ControlChars.Tab & recRecordset.Fields(3).Value & ControlChars.Tab & recRecordset.Fields(4).Value & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated)
			
			recRecordset.MoveNext()
		Loop
		
		recRecordset.Close()
		recRecordset = Nothing
		
		grdOpthedRgt.Redraw = VSFlex7.RedrawSettings.flexRDNone
		Call InitGrid2()
		grdOpthedRgt.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		
		Return enum_RetVal.enum_RetVal_OK
		
	End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub set_Grid2()
		
		Dim Grid2Item As Object = Nothing
		Dim Row As Integer
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContRgt
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			.Rows = 1
			
			For Each Grid2Item In mAllGrid2
				If CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)) = CInt(grdOpthedRgt.TextMatrix(grdOpthedRgt.Row, 0)) Then
					.AddItem(Grid2Item)
					.RowData(.Rows - 1) = CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(5))
				End If
			Next
			
			If .Rows - 1 < 1 Then
				cmdDel.Enabled = False
			Else
				cmdDel.Enabled = True
			End If
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
		Call MoveFirstCell(grdOpthedContRgt)
		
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
		
		With grdOpthedRgt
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
		
		Dim ChangeFg As Boolean
		Dim Grid2Item As Object = Nothing
		Dim DisplayItem As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		ChangeFg = True
		
		With grdOpthedRgt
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

End Class
