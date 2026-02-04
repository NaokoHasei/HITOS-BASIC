' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM99

	'--------------------------------------
	'概要
	'TM99 共通テーブルメンテナンス
	'グリッドが１つしかない業務のテーブルメンテナンスを行う
	'担当者
	'松本洋介
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	
	Private Const MDLNM As String = "TM99"
	
	Private Const enum_RetVal_OK As Short = 0
	'正常
	Private Const enum_RetVal_NG As Short = -1
	'異常
	Private Const enum_Retval_Chkerr As Short = 1
	'チェックエラー
	Private Const enum_RetVal_Lock As Short = 2
	'ロックエラー
	
	Friend Enum enum_Trans
		'トランザクション決定
		enum_Trans_ForceCommit = 0 '強制コミット
		enum_Trans_ForceRollback = 1 '強制ロールバック
	End Enum

	Private ColIndex_LastUpdate As Short
	Private ScreenId As String = ""
	
	Private mDeletedGridData As Collection
	Private mBeforeCellData As String = ""
	Private mDisplayItem As Object '初期表示時画面情報
	Private mMaxCode As Integer
	Private GTitle As String = ""
	Public NextScreenFrm As Object
	
	Private Const BTN_DEL As String = "btn_DelRec"
	Private Const BTN_REG As String = "btn_Regist"
	Private Const BTN_MAINMENU As String = "btn_BackMenu"
	Private Const BTN_SUBMENU As String = "btn_AplMenu"

	'--------------------------------------
	'概要
	'メニューボタンクリック
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		Dim BtnRet As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM99", Index, NextScreenId)
		If nRet <> 0 Then
			nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM99", "btn_AplMenu_Click", CStr(Err.Number), Err.Description)
			Call set_ContEnable()
			Exit Sub
		End If
		
		'左右ボタン以外がクリックされた場合、フォームアンロード処理を呼び出す
		If Index > 1 Then
			Call get_ProcJpNm(NextScreenId)
			'変更が有る場合は確認メッセージを出力
			If PopDisplayItem() = True Then
				'保存確認メッセージを出力する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, BtnRet, NextScreenJpNm)
				'キャンセル押下時は処理を続行
				If BtnRet = MsgBoxResult.Cancel Then
					Exit Sub
				End If
			End If
			
			'アンロード処理を呼び出す
			Unload6(Me)
		Else
			If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
				btn_AplMenu(2).Enabled = True
				btn_AplMenu(3).Enabled = True
				btn_AplMenu(4).Enabled = True
				btn_AplMenu(5).Enabled = True
				btn_AplMenu(6).Enabled = True
				btn_AplMenu(7).Enabled = True
			End If
			MenuOffset = ZZ00_Com.MenuBtnIndex
			If btn_AplMenu(2).Tag = ScreenId Then btn_AplMenu(2).Enabled = False
			If btn_AplMenu(3).Tag = ScreenId Then btn_AplMenu(3).Enabled = False
			If btn_AplMenu(4).Tag = ScreenId Then btn_AplMenu(4).Enabled = False
			If btn_AplMenu(5).Tag = ScreenId Then btn_AplMenu(5).Enabled = False
			If btn_AplMenu(6).Tag = ScreenId Then btn_AplMenu(6).Enabled = False
			If btn_AplMenu(7).Tag = ScreenId Then btn_AplMenu(7).Enabled = False
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'追加ボタンクリック処理
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
	Private Sub btnAdd_Click() Handles btnAdd.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim PushBtn As Short '押下ボタン格納用
		
		Dim rstRecordset As ADODB.RecordSet 'レコードセットオブジェクト
		Dim SQLString As String = "" 'SQL文字列格納領域
		Dim KeyClm As String = ""
		
		Dim MaxDt As Integer '最大値格納領域
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		With grdTable
			mMaxCode += 1
			'テーブルオープン
			Select Case ScreenId
				Case "TM03" '担当者名登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM05" '接触事由登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM06" 'メーカー登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "" & ControlChars.Tab & "1") 'ユーザ登録データ(1)
                Case "TM07" '保険会社登録
                    'une modified
                    .AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & 0 & ControlChars.Tab & "" & ControlChars.Tab & 0 & ControlChars.Tab & "")
				Case "TM09" '使用本拠地登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM10" '修理区分登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM11" '在庫置場登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM12" '仕入先名登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM15" '修理明細作業区分登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM17" '職業登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
				Case "TM18" '免許種別登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM19" '趣味登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
				Case "TM22" '自店カテゴリ登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM23" '登録地区登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM24" '商品区分登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM25" '自動車種別登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM26" '特殊車用途登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM27" '自賠区分登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
				Case "TM28" '修理内容登録
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "")
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
				Case "TM32" 'e-JIBAI接続設定
					.AddItem(mMaxCode & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & "" & ControlChars.Tab & False & ControlChars.Tab & "")
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
			End Select
			
			'追加した行に"追加"マークをつける
			.RowData(.Rows - 1) = VSFlex7.RowStatusSettings.flexrsNew
			
			'追加した行のログインIDを編集状態にする
			.SetFocus()
			.Row = .Rows - 1
			.Col = 0
            Do While .ColData(.Col)(2)
                .Col += 1
            Loop
            .Editable = VSFlex7.EditableSettings.flexEDKbd
            .EditCell()
			
			If .Rows - 1 > 0 Then
				Me.btnDel.Enabled = True '削除ボタンを活性化
			End If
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
	Private Sub btnBackMenu_Click() Handles btnBackMenu.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Dim Ret As Short
		Dim BtnRet As Short
		
		If PopDisplayItem() = True Then
			Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, BtnRet, "メインメニュー")
			'キャンセル押下時はUnloadをキャンセルする
			If BtnRet = MsgBoxResult.Cancel Then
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
	Private Sub btnDel_Click() Handles btnDel.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Select Case ScreenId
			Case "TM17"
				RetVal = ZZ00_Com.com_showMessage("TM17Q04", Me.hWnd, PushBtn) '(?)選択されたレコードを削除します。よろしいですか？(OK,Cancel)
			Case "TM19"
				RetVal = ZZ00_Com.com_showMessage("TM19Q04", Me.hWnd, PushBtn) '(?)選択されたレコードを削除します。よろしいですか？(OK,Cancel)
			Case "TM28"
				RetVal = ZZ00_Com.com_showMessage("TM28Q04", Me.hWnd, PushBtn) '(?)選択されたレコードを削除します。よろしいですか？(OK,Cancel)
		End Select
		
		If PushBtn = MsgBoxResult.Ok Then 'OKボタン押下時
			With grdTable 'カレントレコード削除
				'選択されたログイン情報に"追加"マークがついていない場合
				If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
					'削除されたデータとして退避しておく
					mDeletedGridData.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, 0, .Row, .Cols - 1))
				End If
				
				'データを削除する
				.RemoveItem(.Row)
				
				If .Rows - 1 < 1 Then
					btnDel.Enabled = False '削除ボタンを非活性化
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
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub btnReg_Click() Handles btnReg.Click
		
		Dim RetVal As Short '関数戻り値格納用
		Dim nRet As Short
		Dim MsgID As String = ""
		Dim BtnRet As Short
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		MsgID = ScreenId & "Q01"
		
		'全チェック
		RetVal = CheckAllItem() '全チェック
		If RetVal <> 0 Then
			Exit Sub
		End If
		
		Call ZZ00_Com.com_showMessage(MsgID, Me.hWnd, BtnRet)
		'いいえ押下時
		If BtnRet = MsgBoxResult.Ok Then
			SysDb.BeginTrans()
			
			Call db_Update()
			If Err.Number <> 0 Then
				'システムＤＢのトランザクションをロールバックする
				SysDb.RollbackTrans()
				
				'各コントロールを抑止する
				Call set_ContEnable()
				
				'エラーメッセージを表示し処理を終了する
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, "TM99", "btnReg_Click", Err.Number, Err.Description)
				Exit Sub
			End If
			
			SysDb.CommitTrans()
			
			'レコードセットを作成
			RetVal = OpenRecordset()
			If (RetVal <> enum_RetVal_OK) Or (Err.Number <> 0) Then
				Exit Sub
			End If
			
			mMaxCode = GetMaxCode()
			If mMaxCode = -1 Then
				'各コントロールを抑止する
				Call set_ContEnable()
				
				'エラーメッセージを表示し処理を終了する
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, BtnRet, "TM99", "btnReg_Click", Err.Number, Err.Description)
				Exit Sub
			End If
			
			Call PushDisplayItem()
			Call ZZ00_Com.com_showMessage("K000I31", Me.hWnd, BtnRet, GTitle)
		End If
	End Sub

	'--------------------------------------
	'概要
	'フォーム読み込み時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Dim BtnRet As Short

		Const FUNCNM As String = "Form_Load"
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'各業務のメニューボタンを初期化する
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, NextScreenId, MenuOffset)
		
		'FlexGridの初期化を行う
        Call ZZ00_Com.com_initFlexGrid(grdTable, 6, 1, 0, 1) 'グリッド
		
        '指定された番号の画像オブジェクトを返却する
		ImgPochi.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
		ImgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする
		
		'各業務のSSCommandオブジェクトを初期化する
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
		Call ZZ00_Com.com_initSSCommand(btnAdd, 3001, "新しいレコードを追加します。") '追加ボタン
		Call ZZ00_Com.com_initSSCommand(btnDel, 3002, "選択されたレコードを削除します。") '削除ボタン
		Call ZZ00_Com.com_initSSCommand(btnReg, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "画像取得異常")
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		ScreenId = NextScreenId 'どこからきたのかローカルに保存
		
		'レコードセットを作成
		RetVal = OpenRecordset()
        If (RetVal <> enum_RetVal_OK) Or (Err.Number <> 0 And Err.Number <> 13) Then
            Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "レコードセット作成異常")
            NextScreenId = "KN01"
            Unload6(Me)
            Exit Sub
        End If
		
		mMaxCode = GetMaxCode()
		If mMaxCode = -1 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "最大コード取得処理")
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		
		Call PushDisplayItem()
		
		lblAplID(6).Caption = "ID：" & ScreenId
		
		Select Case ScreenId
			Case "TM03" '担当者名登録
				Me.Caption = "システム設定 - 担当者名登録"
				lblAplName.Caption = "【担当者名登録】"
				lblAplMsg(0).Caption = "担当者情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "担当者名情報"
			Case "TM05" '接触事由登録
				Me.Caption = "システム設定 - 接触事由登録"
				lblAplName.Caption = "【接触事由登録】"
				lblAplMsg(0).Caption = "接触事由情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "接触事由情報"
			Case "TM06" 'メーカー登録
				Me.Caption = "システム設定 - メーカー登録"
				lblAplName.Caption = "【メーカー登録】"
				lblAplMsg(0).Caption = "メーカー情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "メーカー情報"
			Case "TM07" '保険会社登録
				Me.Caption = "システム設定 - 保険会社登録"
				lblAplName.Caption = "【保険会社登録】"
				lblAplMsg(0).Caption = "保険会社情報を設定してください。"
				btnAdd.Move(10305, btnDel.Top)
				btnDel.Visible = False
                'grdTable.Move(660, 1920, 10545)
				GTitle = "保険会社情報"
			Case "TM09" '使用本拠地登録
				Me.Caption = "システム設定 - 使用本拠地登録"
				lblAplName.Caption = "【使用本拠地登録】"
				lblAplMsg(0).Caption = "使用本拠地情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "使用本拠地情報"
			Case "TM10" '修理区分登録
				Me.Caption = "システム設定 - 修理区分登録"
				lblAplName.Caption = "【修理区分登録】"
				lblAplMsg(0).Caption = "修理区分情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "修理区分登録情報"
			Case "TM11" '在庫置場登録
				Me.Caption = "システム設定 - 在庫置場登録"
				lblAplName.Caption = "【在庫置場登録】"
				lblAplMsg(0).Caption = "在庫置場情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "在庫置場情報"
			Case "TM12" '仕入先名登録
				Me.Caption = "システム設定 - 仕入先名登録"
				lblAplName.Caption = "【仕入先名登録】"
				lblAplMsg(0).Caption = "仕入先情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "仕入先名情報"
			Case "TM15" '修理明細作業区分登録
				Me.Caption = "システム設定 - 修理明細作業区分登録"
				lblAplName.Caption = "【修理明細作業区分登録】"
				lblAplMsg(0).Caption = "修理明細作業区分情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "修理明細作業区分情報"
			Case "TM17" '職業登録
				Me.Caption = "システム設定 - 職業登録"
				lblAplName.Caption = "【職業登録】"
				lblAplMsg(0).Caption = "職業情報を設定してください。"
				btnDel.Visible = True
				GTitle = "職業情報"
			Case "TM18" '免許種別登録
				Me.Caption = "システム設定 - 免許種別登録"
				lblAplName.Caption = "【免許種別登録】"
				lblAplMsg(0).Caption = "免許種別情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "免許種別情報"
			Case "TM19" '趣味登録
				Me.Caption = "システム設定 - 趣味登録"
				lblAplName.Caption = "【趣味登録】"
				lblAplMsg(0).Caption = "趣味情報を設定してください。"
				btnDel.Visible = True
				GTitle = "趣味情報"
			Case "TM22" '自店カテゴリ登録
				Me.Caption = "システム設定 - 自店カテゴリ登録"
				lblAplName.Caption = "【自店カテゴリ登録】"
				lblAplMsg(0).Caption = "自店カテゴリ情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "自店カテゴリ情報"
			Case "TM23" '登録地区登録
				Me.Caption = "システム設定 - 登録地区登録"
				lblAplName.Caption = "【登録地区登録】"
				lblAplMsg(0).Caption = "登録地区情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "登録地区情報"
			Case "TM24" '商品区分登録
				Me.Caption = "システム設定 - 商品区分登録"
				lblAplName.Caption = "【商品区分登録】"
				lblAplMsg(0).Caption = "商品区分情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnAdd.Visible = False
				btnDel.Visible = False
				GTitle = "商品区分情報"
			Case "TM25" '自動車種別登録
				Me.Caption = "システム設定 - 自動車種別登録"
				lblAplName.Caption = "【自動車種別登録】"
				lblAplMsg(0).Caption = "自動車種別情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "自動車種別情報"
			Case "TM26" '特殊車用途登録
				Me.Caption = "システム設定 - 特殊車用途登録"
				lblAplName.Caption = "【特殊車用途登録】"
				lblAplMsg(0).Caption = "特殊車用途情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "特殊車用途情報"
			Case "TM27" '自賠区分登録
				Me.Caption = "システム設定 - 自賠区分登録"
				lblAplName.Caption = "【自賠区分登録】"
				lblAplMsg(0).Caption = "自賠区分情報を設定してください。"
				btnAdd.Move(btnDel.Left, btnDel.Top)
				btnDel.Visible = False
				GTitle = "自賠区分情報"
			Case "TM28" '修理内容登録
				Me.Caption = "システム設定 - 修理内容登録"
				lblAplName.Caption = "【修理内容登録】"
				lblAplMsg(0).Caption = "修理内容情報を設定してください。"
				btnDel.Visible = True
				GTitle = "修理内容情報"
				'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
			Case "TM32" 'e-JIBAI接続設定
				Me.Caption = "システム設定 - e-JIBAI接続設定"
				lblAplName.Caption = "【e-JIBAI接続設定】"
				lblAplMsg(0).Caption = "e-JIBAI接続情報を設定してください。"
				lblInfoMsg.Caption = "接続先ＵＲＬは「https://～」から入力してください。"
				btnAdd.Move(10305, btnDel.Top)
				btnDel.Visible = False
				grdTable.Move(660, 1920, 10545)
				GTitle = "e-JIBAI接続設定"
				'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		End Select
		
		'画像初期化で異常時
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "画面初期化異常")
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
		If btn_AplMenu(2).Tag = ScreenId Then btn_AplMenu(2).Enabled = False
		If btn_AplMenu(3).Tag = ScreenId Then btn_AplMenu(3).Enabled = False
		If btn_AplMenu(4).Tag = ScreenId Then btn_AplMenu(4).Enabled = False
		If btn_AplMenu(5).Tag = ScreenId Then btn_AplMenu(5).Enabled = False
		If btn_AplMenu(6).Tag = ScreenId Then btn_AplMenu(6).Enabled = False
		If btn_AplMenu(7).Tag = ScreenId Then btn_AplMenu(7).Enabled = False
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'Cancel             ,I/O,キャンセルフラグ
	'UnloadMode         , I ,Unloadモード
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short
		Dim BtnRet As Short
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			If PopDisplayItem() = True Then
				Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, BtnRet, "メインメニュー")
				'キャンセル押下時はUnloadをキャンセルする
				If BtnRet = MsgBoxResult.Cancel Then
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
	'フォームアンロード時
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'Cancel             ,I/O,キャンセルフラグ
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'グリッドカラム更新後
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       , I , 更新のあったカラム
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
    Private Sub grdTable_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdTable.AfterEdit

        On Error Resume Next
        Err.Clear()

        With grdTable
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
	'グリッドカラム更新前
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex       , I , 更新のあったカラム
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
    Private Sub grdTable_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdTable.BeforeEdit

        On Error Resume Next
        Err.Clear()

        With grdTable
            If Row = 0 Then
                Cancel = True
                Exit Sub
            End If

            If CInt(.ColData(Col)(2)) <> 0 Then
                Cancel = True
            End If

            Select Case ScreenId
                Case "TM06"
                    If Col <> 2 And .TextMatrix(Row, 5) = "0" Then
                        Cancel = True
                    End If
                Case "TM24"
                    If Col <> 2 Then
                        Cancel = True
                    End If
            End Select

            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '.EditMaxLength = CInt(.ColData(Col)(1))
            'modified yukuta end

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
    Private Sub grdTable_ChangeEdit() Handles grdTable.ChangeEdit
        On Error Resume Next
        Err.Clear()

        Dim Pos As Integer
        Dim t As String

        With grdTable
            If .ColData(.Col)(3) <> "" Then
                Pos = .EditSelStart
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
	'   キー押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
    Private Sub grdTable_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdTable.KeyDown6

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grdTable
            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grdTable)
                        KeyCode = 0
                    End If

                Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
                    If CInt(.ColData(.Col)(2)) <> 0 Then
                        Exit Sub
                    End If

                    .TextMatrix(.Row, .Col) = ""

                    '追加行ではない行を変更した場合
                    If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
                        .RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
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
    Private Sub grdTable_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdTable.KeyDownEdit

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grdTable
            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
                    KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grdTable)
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
    Private Sub grdTable_LostFocus() Handles grdTable.LostFocus

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grdTable
            If .EditWindow = 0 Then '編集モードではない場合
                Exit Sub '処理しない
            End If

            Call grdTable_AfterEdit(.Row, .Col)
        End With

    End Sub

	'--------------------------------------
	'概要
	'グリッドの行カラム変更時
	'担当者
	'太田知克
	'ﾊﾟﾗﾒｰﾀ
	'LastRow        , I , 変更前の行
	'LastCOl        , I , 変更前のカラム
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
    Private Sub grdTable_RowColChange() Handles grdTable.RowColChange

        On Error Resume Next
        Dim FEPmode As Short
        DoEvents6()

        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
        'ヘッダクリック時は処理キャンセル
        If grdTable.MouseRow = 0 Then
            Exit Sub
        End If
        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        With grdTable
            .ShowCell(.Row, .Col)

            If IsEmpty6(.ColData(.Col)) = True Then
                Exit Sub
            End If
            '/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            Select Case .ColData(.Col)(0)
                '日本語入力項目
                Case "pic_nm", "cntcause", "maker_name", "insco_nm", "inscobrc_nm", "inscoagc_nm", "fnc_brn", "usearea", "buyer", "wrktype_nm", "occ_nm", "lcstype", "hob_nm", "ctg_nm", "rgtarea", "gds_grpnm", "cartype", "spltype", "calgroup", "rprcont", "rprtype", "wh_nm", "gw_name"
                    '日本語モードにする
                    Call ZZ00_Com.com_FepSet(.hWnd, 1)
                Case "inscoagc_no", "ins_crctcd", "cal_fee", "wrkyupe_sbl", "dsp_num", "del_flg", "gw_url"
                    '半角モードにする
                    Call ZZ00_Com.com_FepSet(.hWnd, 3)
            End Select
            If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean Then
                .Editable = VSFlex7.EditableSettings.flexEDKbd
                .EditCell()
            End If
            '/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
        End With

        If grdTable.Rows - 1 = 0 Then
            btnDel.Enabled = False
        Else
            btnDel.Enabled = True
        End If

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
	Private Function CheckAllItem() As Short
		
		Dim RetVal As Short
		Dim Row As Short 'カウンタ
		Dim cnt As Short 'カウンタ
		Dim ValueFg As Boolean
		Dim ChkdFg As Boolean
		Dim PushBtn As Short '押下ボタン格納用
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		CheckAllItem = enum_RetVal_OK
		
		'単項目チェック
		With grdTable
			For Row = 1 To .Rows - 1
				ValueFg = False
				If .RowData(Row) = VSFlex7.RowStatusSettings.flexrsNew Then
					For cnt = 0 To .Cols - 1
                        If CInt(.ColData(cnt)(2)) = 0 Then
                            If LCase(.ColData(cnt)(0)) = "del_flg" Then
                                If CBool(.TextMatrix(Row, cnt)) = True Then
                                    ValueFg = True
                                End If
                            Else
                                If ScreenId = "TM06" Then
                                    If cnt > 0 Then
                                        If Len6(Trim(.TextMatrix(Row, cnt))) > 0 Then
                                            ValueFg = True
                                        End If
                                    End If
                                ElseIf ScreenId = "TM07" Then '保険会社登録
                                    If cnt = 7 Then
                                        If .TextMatrix(Row, cnt) <> "0" Then
                                            ValueFg = True
                                        End If
                                    Else
                                        If Len6(Trim(.TextMatrix(Row, cnt))) > 0 Then
                                            ValueFg = True
                                        End If
                                    End If
                                Else
                                    If Len6(Trim(.TextMatrix(Row, cnt))) > 0 Then
                                        ValueFg = True
                                    End If
                                End If
                            End If
                        End If
					Next
					
					If ChkdFg = False And ValueFg = False Then
						ZZ00_Com.com_showMessage("K000Q34", Me.hWnd, PushBtn)
						If PushBtn = MsgBoxResult.No Then
							Return enum_Retval_Chkerr
						Else
							ChkdFg = True
						End If
					End If
				Else
					ValueFg = True
				End If
				
				If ValueFg = True Then
					For cnt = 0 To .Cols - 1
						RetVal = CheckSingleItem(Row, cnt) '単項目チェック
						If RetVal = enum_Retval_Chkerr Then 'チェックエラーの場合
							.SetFocus()
							.Row = Row
							.Col = cnt
							.EditCell()
							Return enum_Retval_Chkerr
						End If
					Next
				End If
			Next
		End With
		
	End Function

	'--------------------------------------
	'概要
	'単項目チェック
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'ColIndex   ,I,カラムインデックス
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function CheckSingleItem(ByVal RowIndex As Short, ByVal ColIndex As Short) As Short
		
		Dim RetVal As Short '関数戻り値格納用
		Dim PushBtn As Short '押下ボタン格納用
		
		Dim ErrMsg As String = "" 'エラーメッセージコード
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		CheckSingleItem = enum_RetVal_OK
		
		With grdTable
			If .Redraw = VSFlex7.RedrawSettings.flexRDNone Then
				Exit Function
			End If
			
			'チェック対象存在チェック
			If .Rows - 1 = 0 Then 'チェック対象が存在しなかった場合
				Exit Function
			End If
			
			'単項目チェック
			ErrMsg = ""
			Select Case ScreenId
				Case "TM03" '担当者名登録
					Select Case ColIndex
						Case 1 '内容系
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = ScreenId & "E02"
							End If
							
						Case 3 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 3))) = 0 Then
								ErrMsg = ScreenId & "E03"
							End If
					End Select
				Case "TM05", "TM09", "TM10", "TM11", "TM12", "TM18", "TM22", "TM23", "TM24", "TM25", "TM26", "TM27"
					Select Case ColIndex
						Case 1 '内容系
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = ScreenId & "E02"
							End If
							
						Case 2 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
								ErrMsg = ScreenId & "E03"
							End If
					End Select
					
				Case "TM06"
					Select Case ColIndex
						Case 0
							If Len6(Trim(.TextMatrix(RowIndex, 0))) = 0 Then
								ErrMsg = ScreenId & "E04"
							End If
						Case 1
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 And Len6(Trim(.TextMatrix(RowIndex, 2))) <> 0 Then
								ErrMsg = ScreenId & "E02"
							End If
						Case 2 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 1))) <> 0 And Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
								ErrMsg = ScreenId & "E03"
							End If
					End Select
					
				Case "TM07" '保険会社登録
					Select Case ColIndex
						Case 1 '保険会社名
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = "TM07E02"
                            End If
                            'une modified
                        Case 2 '表示順
                            If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
                                ErrMsg = "TM07E09"
                            End If
                            'Case 2 '支社名
                            '	If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
                            '		ErrMsg = "TM07E03"
                            '	End If
                            'Case 3 '代理店名
                            '	If Len6(Trim(.TextMatrix(RowIndex, 3))) = 0 Then
                            '		ErrMsg = "TM07E04"
                            '	End If
                            'Case 4 '代理店枝番
                            '	If Len6(Trim(.TextMatrix(RowIndex, 4))) = 0 Then
                            '		ErrMsg = "TM07E05"
                            '	End If
                            'Case 5 '指定金融機関
                            '	If Len6(Trim(.TextMatrix(RowIndex, 5))) = 0 Then
                            '		ErrMsg = "TM07E06"
                            '	End If
                            'Case 6 '契約者コード
                            '	If Len6(Trim(.TextMatrix(RowIndex, 6))) = 0 Then
                            '		ErrMsg = "TM07E07"
                            '	End If
                            'Case 7 '手数料
                            '	If Len6(Trim(.TextMatrix(RowIndex, 7))) = 0 Then
                            '		ErrMsg = "TM07E08"
                            '	End If
                    End Select
					
				Case "TM15" '修理明細作業区分登録
					Select Case ColIndex
						Case 1 '作業区分記号
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = "TM15E02"
							End If
						Case 2 '作業内容
							If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
								ErrMsg = "TM15E03"
							End If
						Case 3 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 3))) = 0 Then
								ErrMsg = "TM15E04"
							End If
					End Select
					
				Case "TM17", "TM19", "TM28" '職業登録,趣味登録,修理内容登録
					Select Case ColIndex
						Case 1 '内容系
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = ScreenId & "E02"
							End If
						Case 2 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
								ErrMsg = ScreenId & "E03"
							End If
					End Select
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
				Case "TM32" 'e-JIBAI接続設定
					Select Case ColIndex
						Case 1 '接続名
							If Len6(Trim(.TextMatrix(RowIndex, 1))) = 0 Then
								ErrMsg = "TM32E02"
							End If
						Case 2 '接続先URL
							If Len6(Trim(.TextMatrix(RowIndex, 2))) = 0 Then
								ErrMsg = "TM32E03"
							End If
						Case 3 '表示順
							If Len6(Trim(.TextMatrix(RowIndex, 3))) = 0 Then
								ErrMsg = "TM32E04"
							End If
					End Select
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
			End Select
			
			If ErrMsg <> "" Then
				RetVal = ZZ00_Com.com_showMessage(ErrMsg, Me.hWnd, PushBtn) 'エラーメッセージを表示する
				CheckSingleItem = enum_Retval_Chkerr
			End If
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
		Dim sKey As String = ""
		Dim nRet As Short
		Dim nRow As Integer
		Dim nCol As Integer
		Dim objRecSet As ADODB.RecordSet
        Dim fldField As ADODB.Field
        Dim ValueFg As Boolean
        Dim cnt As Integer

        On Error Resume Next
        Err.Clear()

        Select Case ScreenId
            Case "TM03" '担当者名登録
                sSql = "SELECT * FROM mtb_picnm"
                sKey = "pic_cd"
            Case "TM05" '接触事由登録
                sSql = "SELECT * FROM mtb_cntcause"
                sKey = "cntcause_cd"
            Case "TM06" 'メーカー登録
                sSql = "SELECT * FROM mtb_maker"
                sKey = "maker_cd"
            Case "TM07" '保険会社登録
                sSql = "SELECT * FROM mtb_insco"
                sKey = "insco_cd"
            Case "TM09" '使用本拠地登録
                sSql = "SELECT * FROM mtb_usearea"
                sKey = "usearea_cd"
            Case "TM10" '修理区分登録
                sSql = "SELECT * FROM mtb_rprtype"
                sKey = "rprtype_cd"
            Case "TM11" '修理区分登録
                sSql = "SELECT * FROM MTB_WH"
                sKey = "wh_cd"
            Case "TM12" '仕入先名登録
                sSql = "SELECT * FROM mtb_sprnm"
                sKey = "buyer_cd"
            Case "TM15" '修理明細作業区分登録
                sSql = "SELECT * FROM mtb_wrktype"
                sKey = "wrktype_cd"
            Case "TM17" '職業登録
                sSql = "SELECT * FROM mtb_occnm"
                sKey = "occ_cd"
            Case "TM18" '免許種別登録
                sSql = "SELECT * FROM mtb_lcstype"
                sKey = "lcstype_cd"
            Case "TM19" '趣味登録
                sSql = "SELECT * FROM mtb_hobnm"
                sKey = "hob_cd"
            Case "TM22" '自店カテゴリ登録
                sSql = "SELECT * FROM mtb_ctg"
                sKey = "ctg_cd"
            Case "TM23" '登録地区登録
                sSql = "SELECT * FROM mtb_rgtarea"
                sKey = "rgtarea_cd"
            Case "TM24" '商品区分登録
                sSql = "SELECT * FROM mtb_gdstype"
                sKey = "gds_grpcd"
            Case "TM25" '自動車種別登録
                sSql = "SELECT * FROM mtb_cartype"
                sKey = "cartype_cd"
            Case "TM26" '特殊車用途登録
                sSql = "SELECT * FROM mtb_spltype"
                sKey = "spltype_cd"
            Case "TM27" '自賠区分登録
                sSql = "SELECT * FROM mtb_calgroup"
                sKey = "calgroup_cd"
            Case "TM28" '修理内容登録
                sSql = "SELECT * FROM mtb_rprcont"
                sKey = "rprcont_cd"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "TM32" 'e-JIBAI接続設定
                sSql = "SELECT * FROM mtb_calgw"
                sKey = "gw_cd"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
        End Select

        'レコードセットオープン
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet)
        If nRet > 1 Then 'ロック失敗、その他のエラーの場合
            Exit Sub
        End If

        With objRecSet
            'ログイン情報の削除
            For nRow = 1 To mDeletedGridData.Count()
                .MoveFirst()

                .Find(sKey & " = " & ZZ00_Com.com_convSQL(Split6(mDeletedGridData(nRow), ControlChars.Tab)(0), False))
                If Err.Number = 0 Then
                    .Delete()
                End If

                Err.Clear()
            Next

            'ログイン情報の追加変更
            For nRow = 1 To grdTable.Rows - 1
                Select Case grdTable.RowData(nRow)
                    Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
                        ValueFg = False
                        For cnt = 0 To grdTable.Cols - 1
                            If ScreenId = "TM06" Then 'メーカー名登録
                                If cnt = 1 Or cnt = 2 Then
                                    If Len6(Trim(grdTable.TextMatrix(nRow, cnt))) > 0 Then
                                        ValueFg = True
                                    End If
                                End If
                            ElseIf ScreenId = "TM07" Then '保険会社登録
                                If cnt = 7 Then
                                    If (grdTable.TextMatrix(nRow, cnt)) <> 0 Then
                                        ValueFg = True
                                    End If
                                Else
                                    If cnt = 1 Or cnt = 2 Or cnt = 3 Or cnt = 4 Or cnt = 5 Or cnt = 6 Or cnt = 8 Then
                                        If Len6(Trim(grdTable.TextMatrix(nRow, cnt))) > 0 Then
                                            ValueFg = True
                                        End If
                                    End If
                                End If
                            Else
                                If grdTable.ColData(cnt)(2) = False Then
                                    If LCase(grdTable.ColData(cnt)(0)) = "del_flg" Then
                                        If CBool(grdTable.TextMatrix(nRow, cnt)) = True Then
                                            ValueFg = True
                                        End If
                                    Else
                                        If Len6(Trim(grdTable.TextMatrix(nRow, cnt))) > 0 Then
                                            ValueFg = True
                                        End If
                                    End If
                                End If
                            End If
                        Next

                        If ValueFg = True Then
                            .AddNew()
                            For nCol = 0 To grdTable.Cols - 1
                                If grdTable.ColData(nCol)(0) <> "last_update" Then
                                    If grdTable.ColData(nCol)(0) = "del_flg" Then
                                        .Fields(grdTable.ColData(nCol)(0)).Value = -CBool(grdTable.TextMatrix(nRow, nCol))
                                    Else
										Select Case .Fields(grdTable.ColData(nCol)(0)).Type
											Case ADODB.DataTypeEnum.adBigInt, ADODB.DataTypeEnum.adCurrency, ADODB.DataTypeEnum.adDecimal, ADODB.DataTypeEnum.adDouble, ADODB.DataTypeEnum.adInteger, ADODB.DataTypeEnum.adNumeric, ADODB.DataTypeEnum.adSingle, ADODB.DataTypeEnum.adSmallInt, ADODB.DataTypeEnum.adTinyInt, ADODB.DataTypeEnum.adUnsignedBigInt, ADODB.DataTypeEnum.adUnsignedInt, ADODB.DataTypeEnum.adUnsignedSmallInt, ADODB.DataTypeEnum.adUnsignedTinyInt
												.Fields(grdTable.ColData(nCol)(0)).Value = CInt(grdTable.TextMatrix(nRow, nCol))
											Case ADODB.DataTypeEnum.adChar, ADODB.DataTypeEnum.adBSTR, ADODB.DataTypeEnum.adVarChar, ADODB.DataTypeEnum.adVarWChar, ADODB.DataTypeEnum.adWChar
												.Fields(grdTable.ColData(nCol)(0)).Value = IIf(CShort(Trim(grdTable.TextMatrix(nRow, nCol)) = ""), Null6, Trim(grdTable.TextMatrix(nRow, nCol)))
											Case ADODB.DataTypeEnum.adBoolean
												.Fields(grdTable.ColData(nCol)(0)).Value = CBool(grdTable.TextMatrix(nRow, nCol))
										End Select
                                    End If
                                Else
                                    .Fields("last_update").Value = Now
                                End If
                            Next
                            .Update()
                        End If
                    Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
                        .MoveFirst()

                        .Find(sKey & " = " & ZZ00_Com.com_convSQL(grdTable.TextMatrix(nRow, 0), False))
                        For nCol = 0 To grdTable.Cols - 1
                            If grdTable.ColData(nCol)(1) <> "last_update" Then
                                If grdTable.ColData(nCol)(0) = "del_flg" Then
                                    .Fields(grdTable.ColData(nCol)(0)).Value = -CBool(grdTable.TextMatrix(nRow, nCol))
                                Else
									Select Case .Fields(grdTable.ColData(nCol)(0)).Type
										Case ADODB.DataTypeEnum.adBigInt, ADODB.DataTypeEnum.adCurrency, ADODB.DataTypeEnum.adDecimal, ADODB.DataTypeEnum.adDouble, ADODB.DataTypeEnum.adInteger, ADODB.DataTypeEnum.adNumeric, ADODB.DataTypeEnum.adSingle, ADODB.DataTypeEnum.adSmallInt, ADODB.DataTypeEnum.adTinyInt, ADODB.DataTypeEnum.adUnsignedBigInt, ADODB.DataTypeEnum.adUnsignedInt, ADODB.DataTypeEnum.adUnsignedSmallInt, ADODB.DataTypeEnum.adUnsignedTinyInt
											.Fields(grdTable.ColData(nCol)(0)).Value = CInt(grdTable.TextMatrix(nRow, nCol))
										Case ADODB.DataTypeEnum.adChar, ADODB.DataTypeEnum.adBSTR, ADODB.DataTypeEnum.adVarChar, ADODB.DataTypeEnum.adVarWChar, ADODB.DataTypeEnum.adWChar
											.Fields(grdTable.ColData(nCol)(0)).Value = IIf(CShort(Trim(grdTable.TextMatrix(nRow, nCol)) = ""), Null6, Trim(grdTable.TextMatrix(nRow, nCol)))
										Case ADODB.DataTypeEnum.adBoolean
											.Fields(grdTable.ColData(nCol)(0)).Value = CBool(grdTable.TextMatrix(nRow, nCol))
									End Select
                                End If
                            Else
                                .Fields("last_update").Value = Now
                            End If
                        Next
                        .Update()
                End Select
            Next
        End With
        Err.Clear()

        objRecSet.Close()
        objRecSet = Nothing

    End Sub

    '--------------------------------------
    '概要
    '最大コード取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/09/12
    '--------------------------------------
    Private Function GetMaxCode() As Integer

        Dim RetVal As Short
        Dim SQLString As String = ""
        Dim rstRecordset As ADODB.RecordSet

        GetMaxCode = -1

        'テーブルオープン（その他項目内容(個人)マスタ）
        Select Case ScreenId
            Case "TM03" '担当者名登録
                SQLString = "SELECT Max(pic_cd) as max_data FROM mtb_picnm"
            Case "TM05" '接触事由登録
                SQLString = "SELECT Max(cntcause_cd) as max_data FROM mtb_cntcause"
            Case "TM06" 'メーカー登録
                SQLString = "SELECT Max(maker_cd) as max_data FROM mtb_maker"
            Case "TM07" '保険会社登録
                SQLString = "SELECT Max(insco_cd) as max_data FROM mtb_insco"
            Case "TM09" '使用本拠地登録
                SQLString = "SELECT Max(usearea_cd) as max_data FROM mtb_usearea"
            Case "TM10" '修理区分登録
                SQLString = "SELECT Max(rprtype_cd) as max_data FROM mtb_rprtype"
            Case "TM11" '在庫置場
                SQLString = "SELECT Max(wh_cd) as max_data FROM MTB_WH"
            Case "TM12" '仕入先名登録
                SQLString = "SELECT Max(buyer_cd) as max_data FROM mtb_sprnm"
            Case "TM15" '修理明細作業区分登録
                SQLString = "SELECT Max(wrktype_cd) as max_data FROM mtb_wrktype"
            Case "TM17" '職業登録
                SQLString = "SELECT Max(occ_cd) as max_data FROM mtb_occnm"
            Case "TM18" '免許種別登録
                SQLString = "SELECT Max(lcstype_cd) as max_data FROM mtb_lcstype"
            Case "TM19" '趣味登録
                SQLString = "SELECT Max(hob_cd) as max_data FROM mtb_hobnm"
            Case "TM22" '自店カテゴリ登録
                SQLString = "SELECT Max(ctg_cd) as max_data FROM mtb_ctg " & "WHERE left(ctg_cd,1) <> '0'"
            Case "TM23" '登録地区登録
                SQLString = "SELECT Max(rgtarea_cd) as max_data FROM mtb_rgtarea"
            Case "TM24" '商品区分登録
                SQLString = "SELECT Max(gds_grpcd) as max_data FROM mtb_gdstype"
            Case "TM25" '自動車種別登録
                SQLString = "SELECT Max(cartype_cd) as max_data FROM mtb_cartype"
            Case "TM26" '特殊車用途登録
                SQLString = "SELECT Max(spltype_cd) as max_data FROM mtb_spltype"
            Case "TM27" '自賠区分登録
                SQLString = "SELECT Max(calgroup_cd) as max_data FROM mtb_calgroup"
            Case "TM28" '修理内容登録
                SQLString = "SELECT Max(rprcont_cd) as max_data FROM mtb_rprcont"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "TM32" 'e-JIBAI接続設定
                SQLString = "SELECT Max(gw_cd) as max_data FROM mtb_calgw"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
        End Select

        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
        If RetVal <> 0 Then
            Exit Function
        End If

        GetMaxCode = IIf(CShort(IsNull6(rstRecordset.Fields("max_data").Value)), 0, rstRecordset.Fields("max_data").Value)

        rstRecordset.Close()
        rstRecordset = Nothing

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
    Private Function InitGrid(ByVal rstMaster As ADODB.RecordSet) As Object

        Dim fldField As ADODB.Field
        Dim i As Short

        On Error Resume Next 'エラー保留
        Err.Clear()

        'modified yukuta start
        For i = 0 To grdTable.Cols - 1
            grdTable.ColHidden(i) = True
        Next
        'modified yukuta end

        i = 0
        With grdTable
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            For Each fldField In rstMaster.Fields
                .ColData(i) = Array6(fldField.Name, "0", False, "")
                .ColHidden(i) = False
                .ColEditMask(i) = ""
                .ColFormat(i) = ""
                .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                .ColWidth(i) = 5820

                Select Case fldField.Name 'フィールド名ごとに各種設定をする
                    Case "pic_nm" '担当者名
                        .ColData(i) = Array6(fldField.Name, "20", False, "")
                        .TextMatrix(0, i) = "担当者名"
                    Case "cntcause" '接触事由
                        .ColData(i) = Array6(fldField.Name, "50", False, "")
                        .TextMatrix(0, i) = "接触事由"
                    Case "maker_name" 'メーカー名
                        .ColWidth(i) = 5000
                        .ColData(i) = Array6(fldField.Name, "20", False, "")
                        .TextMatrix(0, i) = "メーカー名"
                    Case "insco_nm" '保険会社名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        '.ColWidth(i) = 5000
                        .TextMatrix(0, i) = "保険会社名"
                    Case "inscobrc_nm" '支社名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .ColWidth(i) = 1350
                        .TextMatrix(0, i) = "支社名"
                    Case "inscoagc_nm" '代理店名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .ColWidth(i) = 1350
                        .TextMatrix(0, i) = "代理店名"
                    Case "inscoagc_no" '代理店枝番
                        .ColData(i) = Array6(fldField.Name, "10", False, "")
                        .ColWidth(i) = 1095
                        .TextMatrix(0, i) = "代理店枝番"
                    Case "ins_crctcd" '契約者コード
                        .ColData(i) = Array6(fldField.Name, "2", False, "")
                        .ColWidth(i) = 1185
                        .TextMatrix(0, i) = "契約者コード"
                    Case "fnc_brn" '指定金融機関名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .ColWidth(i) = 1350
                        .TextMatrix(0, i) = "指定金融機関名"
                    Case "cal_fee" '手数料
                        .ColData(i) = Array6(fldField.Name, "5", False, "0123456789")
                        .ColFormat(i) = "#,##0"
                        .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColWidth(i) = 735
                        .TextMatrix(0, i) = "手数料"
                    Case "usearea" '使用本拠地名
                        .ColData(i) = Array6(fldField.Name, "20", False, "")
                        .TextMatrix(0, i) = "使用本拠地名"
                    Case "rprtype" '修理区分名
                        .ColData(i) = Array6(fldField.Name, "10", False, "")
                        .TextMatrix(0, i) = "修理区分"
                    Case "buyer" '仕入先名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "仕入先名"
                    Case "wh_nm" '置場所名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "置場所名"
                    Case "wrkyupe_sbl" '作業区分記号
                        .ColData(i) = Array6(fldField.Name, "1", False, "")
                        .ColWidth(i) = 1275
                        .TextMatrix(0, i) = "作業区分記号"
                    Case "wrktype_nm" '作業区分名
                        .ColData(i) = Array6(fldField.Name, "6", False, "")
                        .ColWidth(i) = 4545
                        .TextMatrix(0, i) = "作業内容"
                    Case "occ_nm" '職業名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .ColWidth(i) = 6360
                        .TextMatrix(0, i) = "職業名"
                    Case "lcstype" '免許種別名
                        .ColData(i) = Array6(fldField.Name, "20", False, "")
                        .TextMatrix(0, i) = "免許種別"
                    Case "hob_nm" '趣味名
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .ColWidth(i) = 6360
                        .TextMatrix(0, i) = "趣味"
                    Case "ctg_nm" 'カテゴリ名
                        .ColData(i) = Array6(fldField.Name, "32", False, "")
                        .TextMatrix(0, i) = "自店カテゴリ"
                    Case "rgtarea" '登録地区名
                        .ColData(i) = Array6(fldField.Name, "16", False, "")
                        .TextMatrix(0, i) = "登録地区"
                    Case "gds_grpnm" '商品区分名
                        .ColData(i) = Array6(fldField.Name, "10", True, "")
                        .TextMatrix(0, i) = "商品区分"
                    Case "cartype" '自動車種別
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "自動車種別"
                    Case "spltype" '特殊車用途
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "特殊車用途"
                    Case "calgroup" '自賠区分
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "自賠区分"
                    Case "rprcont" '修理内容
                        .ColData(i) = Array6(fldField.Name, "60", False, "")
                        .ColWidth(i) = 6360
                        .TextMatrix(0, i) = "修理内容"
                        '/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                    Case "pic_cd", "cntcause_cd", "insco_cd", "usearea_cd", "rprtype_cd", "buyer_cd", "wrktype_cd", "lcstype_cd", "ctg_cd", "rgtarea_cd", "gds_grpcd", "cartype_cd", "spltype_cd", "calgroup_cd", "wh_cd", "gw_cd"

                        '担当者コード、接触事由コード、保険会社コード、使用本拠地コード
                        '修理区分コード、仕入先コード、作業区分コード、免許種別コード、カテゴリコード
                        '登録地区コード、商品区分コード、自動車種別コード、特殊車用途コード、自賠区分コード、置場所コード、ＧＷコード

                        '/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                        .ColData(i) = Array6(fldField.Name, "4", True, "")
                        .ColFormat(i) = "0000"
                        .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                        .ColHidden(i) = True
                        .TextMatrix(0, i) = "コード"
                    Case "maker_cd"
                        .ColWidth(i) = 600
                        .ColData(i) = Array6(fldField.Name, "4", True, "")
                        .ColFormat(i) = "0000"
                        .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                        .ColHidden(i) = False
                        .TextMatrix(0, i) = "コード"
                        'modified yukuta start
                        '入力不可（イベント制御ではなく初期設定で定義）
                        CType(grdTable, C1.Win.C1FlexGrid.C1FlexGrid).Cols(i).AllowEditing = False
                        'modified yukuta end

                    Case "dsp_num" '表示順序
                        .ColData(i) = Array6(fldField.Name, "4", False, "0123456789")
                        .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignRightCenter
                        .ColWidth(i) = 645
                        .TextMatrix(0, i) = "表示順"
                    Case "del_flg" '削除フラグ
                        If ScreenId = "TM24" Then
                            .ColHidden(i) = True
                        End If
                        .ColData(i) = Array6(fldField.Name, "0", False, "")
                        .ColDataType(i) = VSFlex7.DataTypeSettings.flexDTBoolean
                        .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                        .ColWidth(i) = 540
                        .TextMatrix(0, i) = "削除"
                    Case "last_update" '最終更新日時
                        .ColData(i) = Array6(fldField.Name, "0", False, "")
                        .ColHidden(i) = True
                        ColIndex_LastUpdate = i
                        '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                    Case "gw_name" '接続先名
                        .ColWidth(i) = 2500
                        .ColData(i) = Array6(fldField.Name, "30", False, "")
                        .TextMatrix(0, i) = "接続先名"
                    Case "gw_url" '接続先ＵＲＬ
                        .ColWidth(i) = 6500
                        .ColData(i) = Array6(fldField.Name, "255", False, "")
                        .TextMatrix(0, i) = "接続先ＵＲＬ"
                        '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                    Case Else 'その他フィールド
                        .ColData(i) = Array6(fldField.Name, "0", True, "")
                        .ColHidden(i) = True
                End Select
                i += 1
            Next

            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, .Cols - 1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
        End With

        Call MoveFirstCell(grdTable)

    End Function

	'--------------------------------------
	'概要
	'グリッドデータ設定
	'担当者
	'松本洋介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/24
	'--------------------------------------
	Private Function OpenRecordset() As Short
		
		Dim RetVal As Short
		Dim SQLString As String = "" 'SQL文字列格納領域
		Dim SortString As String = ""
		Dim i As Short
		Dim rstRecordset As ADODB.RecordSet
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		Select Case ScreenId
			Case "TM03" '担当者名登録
				SQLString = "SELECT * FROM mtb_picnm"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM05" '接触事由登録
				SQLString = "SELECT * FROM mtb_cntcause"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM06" 'メーカー登録
				SQLString = "SELECT * FROM mtb_maker"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
            Case "TM07" '保険会社登録
                'une modified
                SQLString = "SELECT " & "insco_cd, insco_nm, " & "dsp_num, del_flg, last_update " & "FROM mtb_insco"
                SortString = "dsp_num"
                ColIndex_LastUpdate = 4
			Case "TM09" '使用本拠地登録
				SQLString = "SELECT * FROM mtb_usearea"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM10" '修理区分登録
				SQLString = "SELECT * FROM mtb_rprtype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM11" '在庫置場登録
				SQLString = "SELECT * FROM MTB_WH"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM12" '仕入先名登録
				SQLString = "SELECT * FROM mtb_sprnm"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM15" '修理明細作業区分登録
				SQLString = "SELECT * FROM mtb_wrktype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 5
			Case "TM17" '職業登録
				SQLString = "SELECT * FROM mtb_occnm"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 2
			Case "TM18" '免許種別登録
				SQLString = "SELECT * FROM mtb_lcstype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM19" '趣味登録
				SQLString = "SELECT * FROM mtb_hobnm"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 2
			Case "TM22" '自店カテゴリ登録
				SQLString = "SELECT * FROM mtb_ctg WHERE left(ctg_cd,1) <> '0' "
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM23" '登録地区登録
				SQLString = "SELECT * FROM mtb_rgtarea"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM24" '商品区分登録
				SQLString = "SELECT * FROM mtb_gdstype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM25" '自動車種別登録
				SQLString = "SELECT * FROM mtb_cartype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM26" '特殊車用途登録
				SQLString = "SELECT * FROM mtb_spltype"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM27" '自賠区分登録
				SQLString = "SELECT * FROM mtb_calgroup"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 4
			Case "TM28" '修理内容登録
				SQLString = "SELECT * FROM mtb_rprcont"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 2
				'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
			Case "TM32" 'e-JIBAI接続設定
				SQLString = "SELECT * FROM mtb_calgw"
				SortString = "dsp_num"
				ColIndex_LastUpdate = 5
				'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		End Select
		
		'レコードセットオープン
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, SortString, rstRecordset)
		
		'グリッド設定
		If rstRecordset.RecordCount > 100 Then '100件以上データが存在する場合
			grdTable.VirtualData = False '全てのデータを取得する
		End If
        'MODIFIED yamano
		grdTable.DataSource = rstRecordset 'データソース設定
		grdTable.DataSource = Nothing
		'ZZ00_Com.SetGridVB6VSFlex(grdTable, rstRecordset)	'データソース設定(ラッパー用)
		mDeletedGridData = Nothing
		mDeletedGridData = New Collection()
		
		'全ての読み込んだ行に"読込"マークをつける
		For i = 1 To grdTable.Rows - 1
			grdTable.RowData(i) = VSFlex7.RowStatusSettings.flexrsUpdated
		Next
		
		If grdTable.Rows - 1 < 1 Then
			btnDel.Enabled = False
		End If
		
		grdTable.Redraw = VSFlex7.RedrawSettings.flexRDNone
		Call InitGrid(rstRecordset)
		grdTable.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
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
		
		On Error Resume Next
		Err.Clear()
		
		'商品情報グリッドの抑止
		grdTable.Enabled = False
		
		'ボタンの抑止
		btnAdd.Enabled = False
		btnDel.Enabled = False
		btnReg.Enabled = False
		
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
		
		On Error Resume Next
		Err.Clear()
		
		With grdTable
			If .Rows - 1 = 0 Then
				mDisplayItem = ""
			Else
				mDisplayItem = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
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
		
		On Error Resume Next
		Err.Clear()
		
		With grdTable
			If .Rows - 1 = 0 Then
				ChangeFg = mDisplayItem = ""
			Else
				ChangeFg = mDisplayItem = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

End Class
