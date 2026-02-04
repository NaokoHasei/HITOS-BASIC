' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Imports hitoscom.C1FlexGrid.OvrFlxGrd
Friend Class frmTM20

	'--------------------------------------
	'概要
	'TM20 お客様その他項目登録
	'お客様情報のその他項目名・項目内容の登録を行う。
	'担当者
	'松本洋介
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	
	Private Const MDLNM As String = "TM20"
	
	Private Const OPTHEDPSN_CODE As Short = 0
	'個人その他項目設定:項目名  :コード
	Private Const OPTHEDPSN_NAME As Short = 1
	'個人その他項目設定:項目名  :項目名
	Private Const OPTHEDPSN_LAST As Short = 2
	'個人その他項目設定:項目名  :最終更新日時
	Private Const OPTHEDCO_CODE As Short = 0
	'法人その他項目設定:項目名  :コード
	Private Const OPTHEDCO_NAME As Short = 1
	'法人その他項目設定:項目名  :項目名
	Private Const OPTHEDCO_LAST As Short = 2
	'法人その他項目設定:項目名  :最終更新日時
	Private Const OPTHEDGDS_CODE As Short = 0
	'車両その他項目設定:項目名  :コード
	Private Const OPTHEDGDS_NAME As Short = 1
	'車両その他項目設定:項目名  :項目名
	Private Const OPTHEDGDS_LAST As Short = 2
	'車両その他項目設定:項目名  :最終更新日時
	Private Const OPTHEDCONTPSN_CODE As Short = 2
	'個人その他項目設定:項目内容:項目内容
	Private Const OPTHEDCONTPSN_NAME As Short = 3
	'個人その他項目設定:項目内容:表示順
	Private Const OPTHEDCONTPSN_LAST As Short = 4
	'個人その他項目設定:項目内容:最終更新日時
	Private Const OPTHEDCONTCO_CODE As Short = 2
	'法人その他項目設定:項目内容:項目内容
	Private Const OPTHEDCONTCO_NAME As Short = 3
	'法人その他項目設定:項目内容:表示順
	Private Const OPTHEDCONTCO_LAST As Short = 4
	'法人その他項目設定:項目内容:最終更新日時
	Private Const OPTHEDCONTGDS_CODE As Short = 2
	'車両その他項目設定:項目内容:項目内容
	Private Const OPTHEDCONTGDS_NAME As Short = 3
	'車両その他項目設定:項目内容:表示順
	Private Const OPTHEDCONTGDS_LAST As Short = 4
	'車両その他項目設定:項目内容:最終更新日時
	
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
	
	Private mAllGrid_Co As Collection
	Private mAllGrid_Gds As Collection
	Private mAllGrid_Psn As Collection
	Private mDelGrid_Co As Collection
	Private mDelGrid_Gds As Collection
	Private mDelGrid_Psn As Collection
	Private mBeforeCellData As String = ""
	Private mDisplayItem(6) As Object '初期表示時画面情報
	Private RecCodeMax_CoCd As Integer
	Private RecCodeMax_GdsCd As Integer
	Private RecCodeMax_PsnCd As Integer
	Private PushBtn As Short 'メッセージボックスで押下されたボタンの返り値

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
		RetVal = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM20", Index, NextScreenId)
		If Err.Number <> 0 Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM20", "btn_AplMenu_Click", CStr(Err.Number), Err.Description)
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
	'追加ボタン（法人その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdAddOpthedContCo_Click() Handles cmdAddOpthedContCo.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContCo
			'コード最大値の取得
			RecCodeMax_CoCd += 1
			
			'会員区分グリッドにデータを追加する
			.AddItem(RecCodeMax_CoCd & ControlChars.Tab & grdOpthedCo.TextMatrix(grdOpthedCo.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'会員区分グリッドコレクションに追加する
			'TODO: CELL TEST 
			mAllGrid_Co.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & CStr(RecCodeMax_CoCd))
			
			'追加した行の会員区分を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'削除ボタン活性化
			cmdDelOpthedContCo.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'追加ボタン（車両その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdAddOpthedContGds_Click() Handles cmdAddOpthedContGds.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContGds
			'コード最大値の取得
			RecCodeMax_GdsCd += 1
			
			'会員区分グリッドにデータを追加する
			.AddItem(RecCodeMax_GdsCd & ControlChars.Tab & grdOpthedGds.TextMatrix(grdOpthedGds.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'会員区分グリッドコレクションに追加する
			'TODO: CELL TEST 
			mAllGrid_Gds.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & CStr(RecCodeMax_GdsCd))
			
			'追加した行の会員区分を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'削除ボタン活性化
			cmdDelOpthedContGds.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'追加ボタン（個人その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdAddOpthedContPsn_Click() Handles cmdAddOpthedContPsn.Click
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContPsn
			'コード最大値の取得
			RecCodeMax_PsnCd += 1
			
			'会員区分グリッドにデータを追加する
			.AddItem(RecCodeMax_PsnCd & ControlChars.Tab & grdOpthedPsn.TextMatrix(grdOpthedPsn.Row, 0) & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
			
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'会員区分グリッドコレクションに追加する
			'TODO: CELL TEST 
			mAllGrid_Psn.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Rows - 1, .FixedCols, .Rows - 1, .Cols - 1) & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsNew, "#" & CStr(RecCodeMax_PsnCd))
			
			'追加した行の会員区分を編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 2
			.EditCell()
			
			'削除ボタン活性化
			cmdDelOpthedContPsn.Enabled = True
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタン押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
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
	'削除ボタン（法人その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdDelOpthedContCo_Click() Handles cmdDelOpthedContCo.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim Row As Integer
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		RetVal = ZZ00_Com.com_showMessage("TM20Q10", Me.hWnd, PushBtn) '(?)選択された保険料を削除してもよろしいですか？(OK,Cancel)
		If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
			With grdOpthedContCo 'カレントレコード削除
				'選択された行に"追加"マークがついていない場合
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'削除されたデータとして退避しておく
					'TODO: CELL TEST 
					mDelGrid_Co.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				For Row = 1 To mAllGrid_Co.Count()
					If CInt(Split6(mAllGrid_Co(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(.Row, 0)) Then
						mAllGrid_Co.Remove(Row)
						Exit For
					End If
				Next
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					'削除ボタンを非活性化
					cmdDelOpthedContCo.Enabled = False
				End If
				
				.SetFocus()
			End With
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'削除ボタン（車両その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdDelOpthedContGds_Click() Handles cmdDelOpthedContGds.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim Row As Integer
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		RetVal = ZZ00_Com.com_showMessage("TM20Q10", Me.hWnd, PushBtn) '(?)選択された保険料を削除してもよろしいですか？(OK,Cancel)
		If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
			With grdOpthedContGds 'カレントレコード削除
				'選択された行に"追加"マークがついていない場合
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'削除されたデータとして退避しておく
					'TODO: CELL TEST 
					mDelGrid_Gds.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				For Row = 1 To mAllGrid_Gds.Count()
					If CInt(Split6(mAllGrid_Gds(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(.Row, 0)) Then
						mAllGrid_Gds.Remove(Row)
						Exit For
					End If
				Next
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					'削除ボタンを非活性化
					cmdDelOpthedContGds.Enabled = False
				End If
				
				.SetFocus()
			End With
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'削除ボタン（個人その他項目内容）押下時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub cmdDelOpthedContPsn_Click() Handles cmdDelOpthedContPsn.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim Row As Integer
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		RetVal = ZZ00_Com.com_showMessage("TM20Q10", Me.hWnd, PushBtn) '(?)選択された保険料を削除してもよろしいですか？(OK,Cancel)
		If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
			With grdOpthedContPsn 'カレントレコード削除
				'選択された行に"追加"マークがついていない場合
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'削除されたデータとして退避しておく
					'TODO: CELL TEST 
					mDelGrid_Psn.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1))
				End If
				
				'データを削除する
				For Row = 1 To mAllGrid_Psn.Count()
					If CInt(Split6(mAllGrid_Psn(Row), ControlChars.Tab, -1, CompareMethod.Binary)(0)) = CInt(.TextMatrix(.Row, 0)) Then
						mAllGrid_Psn.Remove(Row)
						Exit For
					End If
				Next
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					'削除ボタンを非活性化
					cmdDelOpthedContPsn.Enabled = False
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
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
		Dim RetVal As frmTM20.enum_RetVal '関数戻り値格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'全チェック
		RetVal = CheckAllItem()
		If RetVal <> enum_RetVal.enum_RetVal_OK Then
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		RetVal = ZZ00_Com.com_showMessage("TM20Q11", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		
		'データベーストランザクション開始
		SysDb.BeginTrans()
		
		'作業用ＤＢをシステムＤＢに反映する
		Call db_Update()
		If Err.Number <> 0 Then
			SysDb.RollbackTrans()
			
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'エラーメッセージを表示し処理を終了する
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "TM20", "cmdRegist_Click.db_Update", Err.Number, Err.Description)
			Exit Sub
		End If
		
		'システムＤＢのトランザクションをコミット
		SysDb.CommitTrans()
		
		'レコードセットオープン
		Call OpenRecordset1(grdOpthedPsn)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset1", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call OpenRecordset1(grdOpthedCo)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset1", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call OpenRecordset1(grdOpthedGds)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset1", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'子グリッドのレコードセットオープン
		'法人
		Call OpenRecordset2(grdOpthedContCo)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset2", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'車両
		Call OpenRecordset2(grdOpthedContGds)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset2", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'個人
		Call OpenRecordset2(grdOpthedContPsn)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "cmdRegist_Click.OpenRecordset2", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call set_Grid2Data(grdOpthedContCo)
		Call set_Grid2Data(grdOpthedContGds)
		Call set_Grid2Data(grdOpthedContPsn)
		
		Call PushDisplayItem()
		RetVal = ZZ00_Com.com_showMessage("K000I31", 0, PushBtn, "お客様その他項目情報")
		
	End Sub

	'--------------------------------------
	'概要
	'フォーム読み込み時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim RetVal As frmTM20.enum_RetVal '関数戻り値格納用
		Dim BtRetVal As Short
		Dim SQLString As String = ""
		Const FUNCNM As String = "Form_Load"

		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM20", MenuOffset)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.com_initMenuBtn", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'FlexGridの初期化を行う
		Call ZZ00_Com.com_initFlexGrid(grdOpthedPsn, 3, 1, 0, 1) '個人その他項目設定:項目名グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedContPsn, 5, 1, 0, 1) '個人その他項目設定:項目内容グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedCo, 3, 1, 0, 1) '法人その他項目設定:項目名グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedContCo, 5, 1, 0, 1) '法人その他項目設定:項目内容グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedGds, 3, 1, 0, 1) '車両その他項目設定:項目名グリッド
		Call ZZ00_Com.com_initFlexGrid(grdOpthedContGds, 5, 1, 0, 1) '車両その他項目設定:項目内容グリッド
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.com_initFlexGrid", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'指定された番号の画像オブジェクトを返却する
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(cmdAddOpthedContPsn, 3001, "新しいレコードを追加します。") '個人その他項目設定:追加ボタン
		Call ZZ00_Com.com_initSSCommand(cmdAddOpthedContCo, 3001, "新しいレコードを追加します。") '法人その他項目設定:追加ボタン
		Call ZZ00_Com.com_initSSCommand(cmdAddOpthedContGds, 3001, "新しいレコードを追加します。") '車両その他項目設定:追加ボタン
		Call ZZ00_Com.com_initSSCommand(cmdDelOpthedContPsn, 3002, "選択されたレコードを削除します。") '個人その他項目設定:削除ボタン
		Call ZZ00_Com.com_initSSCommand(cmdDelOpthedContCo, 3002, "選択されたレコードを削除します。") '法人その他項目設定:削除ボタン
		Call ZZ00_Com.com_initSSCommand(cmdDelOpthedContGds, 3002, "選択されたレコードを削除します。") '車両その他項目設定:削除ボタン
		Call ZZ00_Com.com_initSSCommand(cmdRegist, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(cmdBacktoMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.com_initSSCommand", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'レコードセットオープン
		Call OpenRecordset1(grdOpthedPsn)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call OpenRecordset1(grdOpthedCo)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call OpenRecordset1(grdOpthedGds)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'子グリッドのレコードセットオープン
		'法人
		Call OpenRecordset2(grdOpthedContCo)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'車両
		Call OpenRecordset2(grdOpthedContGds)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		'個人
		Call OpenRecordset2(grdOpthedContPsn)
		If Err.Number <> 0 Then
			'エラーメッセージを表示し処理を終了する
			RetVal = ZZ00_Com.com_showMessage("K000W24", 0, PushBtn, "TM20", "Form_Load.OpenRecordset", CStr(Err.Number), Err.Description)
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call set_Grid2Data(grdOpthedContCo)
		Call set_Grid2Data(grdOpthedContGds)
		Call set_Grid2Data(grdOpthedContPsn)
		
		Call PushDisplayItem()
		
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
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedCo.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedCo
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

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdOpthedCo.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data(grdOpthedContCo)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedCo.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedCo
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
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_ChangeEdit() Handles grdOpthedCo.ChangeEdit

		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedCo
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
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedCo.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedCo
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedCo)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
						End If
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedCo.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedCo
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedCo)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_LostFocus() Handles grdOpthedCo.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedCo
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedCo_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目名グリッド行カラム更新
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 更新前の行
	'LastCol            , I , 更新前のカラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedCo_RowColChange() Handles grdOpthedCo.RowColChange
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedCo.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedCo
			Select Case .Col
				Case OPTHEDCO_NAME
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
				Case OPTHEDCO_CODE
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedContCo.AfterEdit
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContCo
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
			End If
			
			For cnt = 1 To mAllGrid_Co.Count()
				If CInt(Split6(mAllGrid_Co(cnt), ControlChars.Tab)(0)) = CInt(.TextMatrix(Row, 0)) Then
					mAllGrid_Co.Remove(cnt)
					Exit For
				End If
			Next
			'TODO: CELL TEST 
			mAllGrid_Co.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), "#" & .TextMatrix(Row, 0))
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedContCo.BeforeEdit
		
		With grdOpthedContCo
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
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_ChangeEdit() Handles grdOpthedContCo.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedContCo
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
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedContCo.KeyDown6
		
		Dim sKey As String = ""
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContCo
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContCo)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
						End If
						sKey = "#" & CStr(CInt(.TextMatrix(.Row, 0)))
						mAllGrid_Co.Remove(sKey)
						'TODO: CELL TEST 
						mAllGrid_Co.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedContCo.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContCo
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContCo)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I/O , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContCo_LostFocus() Handles grdOpthedContCo.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContCo
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedContCo_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'法人その他項目内容グリッド行カラム変更
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex           , I , カラム番号
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContCo_RowColChange() Handles grdOpthedContCo.RowColChange
		
		DoEvents6()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedContCo.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedContCo
			Select Case .Col
					'名称部
				Case 2
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
					'表示順
				Case 3
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedContGds.AfterEdit
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'ヘッダクリック時は処理キャンセル
		If grdOpthedContGds.MouseRow = 0 Then
			Exit Sub
		End If
		
		With grdOpthedContGds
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
			End If
			
			For cnt = 1 To mAllGrid_Gds.Count()
				If CInt(Split6(mAllGrid_Gds(cnt), ControlChars.Tab)(0)) = CInt(.TextMatrix(Row, 0)) Then
					mAllGrid_Gds.Remove(cnt)
					Exit For
				End If
			Next
			'TODO: CELL TEST 
			mAllGrid_Gds.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), "#" & .TextMatrix(Row, 0))
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedContGds.BeforeEdit
		
		With grdOpthedContGds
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
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_ChangeEdit() Handles grdOpthedContGds.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedContGds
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
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedContGds.KeyDown6
		
		Dim sKey As String = ""
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContGds
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContGds)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
						End If
						sKey = "#" & CStr(CInt(.TextMatrix(.Row, 0)))
						mAllGrid_Gds.Remove(sKey)
						'TODO: CELL TEST 
						mAllGrid_Gds.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedContGds.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContGds
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContGds)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目内容グリッド行カラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContGds_LostFocus() Handles grdOpthedContGds.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContGds
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedContGds_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目内容グリッド行カラム移動時
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex           , I , カラム番号
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContGds_RowColChange() Handles grdOpthedContGds.RowColChange
		
		DoEvents6()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedContGds.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedContGds
			Select Case .Col
					'名称部
				Case 2
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
					'表示順
				Case 3
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedContPsn.AfterEdit
		
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedContPsn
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
			End If
			
			For cnt = 1 To mAllGrid_Psn.Count()
				If CInt(Split6(mAllGrid_Psn(cnt), ControlChars.Tab)(0)) = CInt(.TextMatrix(Row, 0)) Then
					mAllGrid_Psn.Remove(cnt)
					Exit For
				End If
			Next
			'TODO: CELL TEST 
			mAllGrid_Psn.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, Row, .FixedCols, Row, .Cols - 1) & ControlChars.Tab & .RowData(Row), "#" & .TextMatrix(Row, 0))
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedContPsn.BeforeEdit
		
		With grdOpthedContPsn
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			' MODIFIED esaki	
			Cancel = CBool(.ColData(Col)(1))
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_ChangeEdit() Handles grdOpthedContPsn.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedContPsn
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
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
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedContPsn.KeyDown6
		
		Dim sKey As String = ""
		Dim Grid2Item As Object = Nothing
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContPsn
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContPsn)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
						End If
						sKey = "#" & CStr(CInt(.TextMatrix(.Row, 0)))
						mAllGrid_Psn.Remove(sKey)
						'TODO: CELL TEST 
						mAllGrid_Psn.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, .FixedCols, .Row, .Cols - 1) & ControlChars.Tab & .RowData(.Row), sKey)
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedContPsn.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContPsn
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedContPsn)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目内容グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         ,I/O, キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedContPsn_LostFocus() Handles grdOpthedContPsn.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedContPsn
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedContPsn_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目内容グリッド行カラム更新時
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub grdOpthedContPsn_RowColChange() Handles grdOpthedContPsn.RowColChange
		
		DoEvents6()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedContPsn.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedContPsn
			Select Case .Col
					'名称部
				Case 2
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
					'表示順
				Case 3
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedGds.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedGds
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

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdOpthedGds.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data(grdOpthedContGds)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedGds.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedGds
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
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_ChangeEdit() Handles grdOpthedGds.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedGds
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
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
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedGds.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedGds
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedGds)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
						End If
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedGds.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedGds
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedGds)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel         , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_LostFocus() Handles grdOpthedGds.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedGds
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedGds_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'車両その他項目名グリッド行カラム変更時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 変更行
	'LastCol            , I , 変更カラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedGds_RowColChange() Handles grdOpthedGds.RowColChange
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedGds.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedGds
			Select Case .Col
				Case OPTHEDGDS_NAME
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
				Case OPTHEDGDS_CODE
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdOpthedPsn.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedPsn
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

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdOpthedPsn.AfterRowColChange
		
		On Error Resume Next
		Err.Clear()
		
		If OldRow <> NewRow Then
			Call set_Grid2Data(grdOpthedContPsn)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdOpthedPsn.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdOpthedPsn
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
			
			mBeforeCellData = .TextMatrix(Row, Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_ChangeEdit() Handles grdOpthedPsn.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String

		With grdOpthedPsn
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
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdOpthedPsn.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedPsn
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedPsn)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					' MODIFIED esaki	
					If CBool(.ColData(.Col)(1)) = False Then
						.TextMatrix(.Row, .Col) = ""
						If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
							.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
						End If
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdOpthedPsn.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedPsn
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdOpthedPsn)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel                 , I , キャンセルフラグ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_LostFocus() Handles grdOpthedPsn.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdOpthedPsn
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdOpthedPsn_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'個人その他項目名グリッド行カラム変更時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'LastRow            , I , 最終行
	'LastCol            , I , 最終カラム
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub grdOpthedPsn_RowColChange() Handles grdOpthedPsn.RowColChange
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdOpthedPsn.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
		With grdOpthedPsn
			Select Case .Col
				Case OPTHEDPSN_NAME
					'日本語モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 1)
				Case OPTHEDPSN_CODE
					'半角モードにする
					Call ZZ00_Com.com_FepSet(.hWnd, 3)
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
	'全チェック（項目名系）
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function CheckAllItem() As frmTM20.enum_RetVal
		
		Dim RetVal As frmTM20.enum_RetVal '関数戻り値格納用
		Dim Row As Short 'カウンタ
		Dim Grid2Item As Object = Nothing
		Dim ChkdFg As Boolean
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdOpthedPsn
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) = 0 Then
					RetVal = ZZ00_Com.com_showMessage("TM20E01", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
					CheckAllItem = enum_RetVal.enum_Retval_Chkerr
					.Row = Row
					.Col = 1
                    '.EditCell()
					Exit Function
				End If
			Next
		End With
		
		With grdOpthedCo
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) = 0 Then
					RetVal = ZZ00_Com.com_showMessage("TM20E04", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
					CheckAllItem = enum_RetVal.enum_Retval_Chkerr
					.Row = Row
					.Col = 1
                    '.EditCell()
					Exit Function
				End If
			Next
		End With
		
		With grdOpthedGds
			For Row = 1 To .Rows - 1
				If Len6(Trim(.TextMatrix(Row, 1))) = 0 Then
					RetVal = ZZ00_Com.com_showMessage("TM20E07", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
					CheckAllItem = enum_RetVal.enum_Retval_Chkerr
					.Row = Row
					.Col = 1
                    '.EditCell()
					Exit Function
				End If
			Next
		End With
		
		With grdOpthedContPsn
			For Each Grid2Item In mAllGrid_Psn
				If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(5) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", frmTM16.hWnd, PushBtn)
						If PushBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E02", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedPsn.Row = grdOpthedPsn.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E03", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedPsn.Row = grdOpthedPsn.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		With grdOpthedContCo
			For Each Grid2Item In mAllGrid_Co
				If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(5) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", frmTM16.hWnd, PushBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E05", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedCo.Row = grdOpthedCo.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E06", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedCo.Row = grdOpthedCo.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		With grdOpthedContGds
			For Each Grid2Item In mAllGrid_Gds
				If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 And Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 And Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(5) = VSFlex7.RowStatusSettings.flexrsNew Then
					If ChkdFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", frmTM16.hWnd, PushBtn)
						If RetErrBtn = MsgBoxResult.No Then
							Return enum_RetVal.enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E08", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedGds.Row = grdOpthedGds.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 2
                        '.EditCell()
						Exit Function
					End If
					
					If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) = 0 Then
						RetVal = ZZ00_Com.com_showMessage("TM20E09", Me.hWnd, PushBtn) '(!)項目名に入力された値が不正です。(OK)
						CheckAllItem = enum_RetVal.enum_Retval_Chkerr
                        grdOpthedGds.Row = grdOpthedGds.FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)), 0, 0)
                        .Row = .FindRow(CInt(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(0)), 0, 0)
						.Col = 3
                        '.EditCell()
						Exit Function
					End If
				End If
			Next
		End With
		
		Return enum_RetVal.enum_RetVal_OK
		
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
		Dim nRow As Integer
		Dim Grid2Item As Object = Nothing
		Dim objRecSet As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDCO"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To grdOpthedCo.Rows - 1
				Select Case grdOpthedCo.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						.AddNew()
						.Fields("opthed_cocd").Value = CInt(grdOpthedCo.TextMatrix(nRow, 0))
						.Fields("opthed_conm").Value = Trim(grdOpthedCo.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthed_cocd = " & CInt(grdOpthedCo.TextMatrix(nRow, 0)))
						.Fields("opthed_conm").Value = Trim(grdOpthedCo.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDGDS"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To grdOpthedGds.Rows - 1
				Select Case grdOpthedGds.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						.AddNew()
						.Fields("opthed_gdscd").Value = CInt(grdOpthedGds.TextMatrix(nRow, 0))
						.Fields("opthed_gdsnm").Value = Trim(grdOpthedGds.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthed_gdscd = " & CInt(grdOpthedGds.TextMatrix(nRow, 0)))
						.Fields("opthed_gdsnm").Value = Trim(grdOpthedGds.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDPSN"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			For nRow = 1 To grdOpthedPsn.Rows - 1
				Select Case grdOpthedPsn.RowData(nRow)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						.AddNew()
						.Fields("opthed_psncd").Value = CInt(grdOpthedPsn.TextMatrix(nRow, 0))
						.Fields("opthed_psnnm").Value = Trim(grdOpthedPsn.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthed_psncd = " & CInt(grdOpthedPsn.TextMatrix(nRow, 0)))
						.Fields("opthed_psnnm").Value = Trim(grdOpthedPsn.TextMatrix(nRow, 1))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDCONTCO"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'削除
			For Each Grid2Item In mDelGrid_Co
				.MoveFirst()
				.Find("opthedcont_cocd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
				If Err.Number = 0 Then
					.Delete()
				End If
			Next
			
			'追加変更
			For Each Grid2Item In mAllGrid_Co
				Select Case Split6(Grid2Item, ControlChars.Tab)(5)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
							.AddNew()
							.Fields("opthedcont_cocd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(0))
							.Fields("opthed_cocd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
							.Fields("opthedcont_co").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
							.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthedcont_cocd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
						.Fields("opthed_cocd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
						.Fields("opthedcont_co").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
						.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDCONTGDS"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'削除
			For Each Grid2Item In mDelGrid_Gds
				.MoveFirst()
				.Find("opthedcont_gdscd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
				If Err.Number = 0 Then
					.Delete()
				End If
			Next
			
			'追加変更
			For Each Grid2Item In mAllGrid_Gds
				Select Case Split6(Grid2Item, ControlChars.Tab)(5)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
							.AddNew()
							.Fields("opthedcont_gdscd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(0))
							.Fields("opthed_gdscd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
							.Fields("opthedcont_gds").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
							.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthedcont_gdscd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
						.Fields("opthed_gdscd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
						.Fields("opthedcont_gds").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
						.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
		End With
		
		objRecSet.Close()
		objRecSet = Nothing
		
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_OPTHEDCONTPSN"
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
		If nRet > 1 Then 'ロック失敗、その他のエラーの場合
			Exit Sub
		End If
		
		With objRecSet
			'削除
			For Each Grid2Item In mDelGrid_Psn
				.MoveFirst()
				.Find("opthedcont_psncd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
				If Err.Number = 0 Then
					.Delete()
				End If
			Next
			
			'追加変更
			For Each Grid2Item In mAllGrid_Psn
				Select Case Split6(Grid2Item, ControlChars.Tab)(5)
					Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						If Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(2))) > 0 Or Len6(Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(3))) > 0 Then
							.AddNew()
							.Fields("opthedcont_psncd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(0))
							.Fields("opthed_psncd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
							.Fields("opthedcont_psn").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
							.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
							.Fields("last_update").Value = Now
							.Update()
						End If
					Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						
						.Find("opthedcont_psncd = " & CInt(Split6(Grid2Item, ControlChars.Tab)(0)))
						.Fields("opthed_psncd").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(1))
						.Fields("opthedcont_psn").Value = Trim(Split6(Grid2Item, ControlChars.Tab)(2))
						.Fields("dsp_num").Value = CInt(Split6(Grid2Item, ControlChars.Tab)(3))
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
	'グリッド書式設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
    Private Function InitGrid(ByVal grdFlexGrid As OvrFlxGrd) As Object

        On Error Resume Next 'エラー保留
        Err.Clear()

        With grdFlexGrid
            Select Case .Name
                Case "grdOpthedPsn", "grdOpthedCo", "grdOpthedGds" '項目名系グリッド
                    '列見出し設定
                    .TextMatrix(0, 0) = "コード"
                    .TextMatrix(0, 1) = "項目名"

                    '表示形式設定
                    .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

                    .ColWidth(0) = 640
                    .ColWidth(1) = 2030
                    .ColHidden(2) = True

                    .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                    .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                    .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

                    .ColFormat(0) = "0###"

                    .ColData(0) = Array6("4", True, "")
                    .ColData(1) = Array6("20", False, "")
                    .ColData(2) = Array6("0", True, "")

                Case "grdOpthedContPsn", "grdOpthedContCo", "grdOpthedContGds" '項目内容系グリッド
                    '列見出し設定
                    .TextMatrix(0, 2) = "項目内容"
                    .TextMatrix(0, 3) = "表示順"

                    '表示形式設定
                    .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

                    .ColHidden(0) = True
                    .ColHidden(1) = True
                    .ColWidth(2) = 3390
                    .ColWidth(3) = 645
                    .ColHidden(4) = True

                    .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                    .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                    .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

                    .ColData(0) = Array6("0", True, "")
                    .ColData(1) = Array6("0", True, "")
                    .ColData(2) = Array6("30", False, "")
                    .ColData(3) = Array6("4", False, "0123456789")
                    .ColData(4) = Array6("0", True, "")
            End Select
        End With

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
    Private Function OpenRecordset1(ByVal grdFlexGrid As OvrFlxGrd) As frmTM20.enum_RetVal

        Dim RetVal As Short
        Dim rstRecordset As ADODB.RecordSet
        Dim SQLString As String = ""
        Dim nRow As Integer

        On Error Resume Next 'エラー保留
        Err.Clear()

        Select Case grdFlexGrid.Name
            Case "grdOpthedCo"
                SQLString = "SELECT opthed_cocd, opthed_conm, last_update FROM mtb_opthedco ORDER BY opthed_cocd"
            Case "grdOpthedGds"
                SQLString = "SELECT opthed_gdscd, opthed_gdsnm, last_update FROM mtb_opthedgds ORDER BY opthed_gdscd"
            Case "grdOpthedPsn"
                SQLString = "SELECT opthed_psncd, opthed_psnnm, last_update FROM mtb_opthedpsn ORDER BY opthed_psncd"
        End Select

        'レコードセットオープン
        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
        If RetVal > 1 Then
            Return enum_RetVal.enum_RetVal_NG
        End If

        'グリッド設定
        If rstRecordset.RecordCount > 100 Then
            grdFlexGrid.VirtualData = False
        End If
        ' TODO: MODIFIED NINOMIYA START 共通関数作成(OvrFlxGrdにADODB.RecordSetを設定する)
        ZZ00_Com.SetGridVB6VSFlex(grdFlexGrid, rstRecordset)    'データソース設定(ラッパー用)
        ' MODIFIED NINOMIYA END

        '全ての読み込んだ行に"読込"マークをつける
        For nRow = 1 To grdFlexGrid.Rows - 1
            grdFlexGrid.RowData(nRow) = VSFlex7.RowStatusSettings.flexrsUpdated
        Next

        rstRecordset.Close()
        rstRecordset = Nothing

        Call InitGrid(grdFlexGrid)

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
    Private Function OpenRecordset2(ByVal grdFlexGrid As OvrFlxGrd) As frmTM20.enum_RetVal

        Dim RetVal As Short
        Dim rstRecordset As ADODB.RecordSet
        Dim SQLString As String = ""
        Dim MaxDt As Integer
        Dim cmdCommand As VB6SSCommand
        Dim colCollection As Collection

        Select Case grdFlexGrid.Name
            Case "grdOpthedContCo"
                SQLString = "SELECT opthedcont_cocd, opthed_cocd, opthedcont_co, dsp_num, last_update FROM mtb_opthedcontco ORDER BY dsp_num"
                cmdCommand = cmdDelOpthedContCo
                colCollection = New Collection()

            Case "grdOpthedContGds"
                SQLString = "SELECT opthedcont_gdscd, opthed_gdscd, opthedcont_gds, dsp_num, last_update FROM mtb_opthedcontgds ORDER BY dsp_num"
                cmdCommand = cmdDelOpthedContGds
                colCollection = New Collection()

            Case "grdOpthedContPsn"
                SQLString = "SELECT opthedcont_psncd, opthed_psncd, opthedcont_psn, dsp_num, last_update FROM mtb_opthedcontpsn ORDER BY dsp_num"
                cmdCommand = cmdDelOpthedContPsn
                colCollection = New Collection()
        End Select

        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
        If RetVal > 1 Then
            Return enum_RetVal.enum_RetVal_NG
        End If

        MaxDt = 0
        With rstRecordset
            Do While Not .EOF
                If MaxDt < .Fields(0).Value Then
                    MaxDt = .Fields(0).Value
                End If

                colCollection.Add(.Fields(0).Value & ControlChars.Tab & .Fields(1).Value & ControlChars.Tab & .Fields(2).Value & ControlChars.Tab & .Fields(3).Value & ControlChars.Tab & .Fields(4).Value & ControlChars.Tab & VSFlex7.RowStatusSettings.flexrsUpdated, "#" & CStr(.Fields(0).Value))

                .MoveNext()
            Loop
        End With

        If rstRecordset.EOF = True And rstRecordset.BOF = True Then
            cmdCommand.Enabled = False
        Else
            cmdCommand.Enabled = True
        End If

        rstRecordset.Close()
        rstRecordset = Nothing

        Select Case grdFlexGrid.Name
            Case "grdOpthedContCo"
                mAllGrid_Co = colCollection
                mDelGrid_Co = New Collection()
                RecCodeMax_CoCd = MaxDt

            Case "grdOpthedContGds"
                mAllGrid_Gds = colCollection
                mDelGrid_Gds = New Collection()
                RecCodeMax_GdsCd = MaxDt

            Case "grdOpthedContPsn"
                mAllGrid_Psn = colCollection
                mDelGrid_Psn = New Collection()
                RecCodeMax_PsnCd = MaxDt
        End Select

        Call InitGrid(grdFlexGrid)

    End Function

    '--------------------------------------
    '概要
    'コントロール抑止処理
    'エラー発生時に各コントロールを抑止する
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/09/14
    '--------------------------------------
    Private Sub set_ContEnable()

        On Error Resume Next 'エラー保留
        Err.Clear()

        '個人その他項目名グリッドの抑止
        grdOpthedPsn.Enabled = False

        '法人その他項目名グリッドの抑止
        grdOpthedCo.Enabled = False

        '車両その他項目名グリッドの抑止
        grdOpthedGds.Enabled = False

        '個人その他項目内容グリッドの抑止
        grdOpthedContPsn.Enabled = False

        '法人その他項目内容グリッドの抑止
        grdOpthedContCo.Enabled = False

        '車両その他項目内容グリッドの抑止
        grdOpthedContGds.Enabled = False

        '個人追加/削除ボタンの抑止
        cmdAddOpthedContPsn.Enabled = False
        cmdDelOpthedContPsn.Enabled = False

        '法人追加/削除ボタンの抑止
        cmdAddOpthedContCo.Enabled = False
        cmdDelOpthedContCo.Enabled = False

        '車両追加/削除ボタンの抑止
        cmdAddOpthedContGds.Enabled = False
        cmdDelOpthedContGds.Enabled = False

        '登録ボタンの抑止
        cmdRegist.Enabled = False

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
    Private Sub set_Grid2Data(ByVal grdFlexGrid As OvrFlxGrd)

        Dim Grid2Item As Object = Nothing
        Dim grdFlexGrid2 As OvrFlxGrd
        Dim cmdCommand As VB6SSCommand
        Dim colCollection As Collection

        On Error Resume Next
        Err.Clear()

        Select Case grdFlexGrid.Name
            Case "grdOpthedContCo"
                grdFlexGrid2 = grdOpthedCo
                cmdCommand = cmdDelOpthedContCo
                colCollection = mAllGrid_Co

            Case "grdOpthedContGds"
                grdFlexGrid2 = grdOpthedGds
                cmdCommand = cmdDelOpthedContGds
                colCollection = mAllGrid_Gds

            Case "grdOpthedContPsn"
                grdFlexGrid2 = grdOpthedPsn
                cmdCommand = cmdDelOpthedContPsn
                colCollection = mAllGrid_Psn
        End Select

        With grdFlexGrid
            .Redraw = VSFlex7.RedrawSettings.flexRDNone

            .Rows = 1

            If colCollection Is Nothing Then
                .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                Exit Sub
            End If

            For Each Grid2Item In colCollection
                If Trim(Split6(Grid2Item, ControlChars.Tab, -1, CompareMethod.Binary)(1)) = CStr(CInt(grdFlexGrid2.TextMatrix(grdFlexGrid2.Row, 0))) Then
                    .AddItem(Grid2Item)
                End If
                .RowData(.Rows - 1) = CInt(Split6(Grid2Item, ControlChars.Tab)(5))
            Next

            If .Rows - 1 > 0 Then
                cmdCommand.Enabled = True
            Else
                cmdCommand.Enabled = False
            End If

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

        Call MoveFirstCell(grdFlexGrid)

    End Sub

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
		
		With grdOpthedCo
			If .Rows - 1 = 0 Then
				mDisplayItem(1) = ""
			Else
				'TODO: CELL TEST 
				mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		With grdOpthedGds
			If .Rows - 1 = 0 Then
				mDisplayItem(2) = ""
			Else
				'TODO: CELL TEST 
				mDisplayItem(2) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		With grdOpthedPsn
			If .Rows - 1 = 0 Then
				mDisplayItem(3) = ""
			Else
				'TODO: CELL TEST 
				mDisplayItem(3) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		mDisplayItem(4) = ""
		For Each Grid2Item In mAllGrid_Co
			mDisplayItem(4) = mDisplayItem(4) & Grid2Item & ControlChars.NewLine
		Next
		
		mDisplayItem(5) = ""
		For Each Grid2Item In mAllGrid_Gds
			mDisplayItem(5) = mDisplayItem(5) & Grid2Item & ControlChars.NewLine
		Next
		
		mDisplayItem(6) = ""
		For Each Grid2Item In mAllGrid_Psn
			mDisplayItem(6) = mDisplayItem(6) & Grid2Item & ControlChars.NewLine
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
		
		With grdOpthedCo
			If .Rows - 1 = 0 Then
				ChangeFg = ChangeFg And mDisplayItem(1) = ""
			Else
				'TODO: CELL TEST 
				ChangeFg = ChangeFg And mDisplayItem(1) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		With grdOpthedGds
			If .Rows - 1 = 0 Then
				ChangeFg = ChangeFg And mDisplayItem(2) = ""
			Else
				'TODO: CELL TEST 
				ChangeFg = ChangeFg And mDisplayItem(2) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		With grdOpthedPsn
			If .Rows - 1 = 0 Then
				ChangeFg = ChangeFg And mDisplayItem(3) = ""
			Else
				'TODO: CELL TEST 
				ChangeFg = ChangeFg And mDisplayItem(3) = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		DisplayItem = ""
		For Each Grid2Item In mAllGrid_Co
			DisplayItem = DisplayItem & Grid2Item & ControlChars.NewLine
		Next
		ChangeFg = ChangeFg And mDisplayItem(4) = DisplayItem
		
		DisplayItem = ""
		For Each Grid2Item In mAllGrid_Gds
			DisplayItem = DisplayItem & Grid2Item & ControlChars.NewLine
		Next
		ChangeFg = ChangeFg And mDisplayItem(5) = DisplayItem
		
		DisplayItem = ""
		For Each Grid2Item In mAllGrid_Psn
			DisplayItem = DisplayItem & Grid2Item & ControlChars.NewLine
		Next
		ChangeFg = ChangeFg And mDisplayItem(6) = DisplayItem
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

End Class
