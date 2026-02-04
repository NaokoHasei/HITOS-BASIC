' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmTM02

	'--------------------------------------
	'概要
	'TM02 店舗情報登録
	'自店情報の登録／更新を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Public RetErrBtn As Short
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	
	Public objRecSet1 As ADODB.RecordSet '店舗情報用レコードセット
	
	Public dLastDate As Date '業務制限情報の最終更新日時格納用配列
	'/////変更 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
	'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Private mDisplayItem(31) As Object
	'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
	'/////変更 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
	
	Private Const CHG_ON As Short = 1
	'変更あり
	Private Const CHG_OFF As Short = 0
	'変更なし
	Private Const CHK_OK As Short = 0
	'チェックＯＫ
	Private Const CHK_NG As Short = 1
	'チェックＮＧ
	Private Const PROC_OK As Short = 0
	'正常終了
	Private Const PROC_NG As Short = 1
	'異常終了
	
	Private Const BILL_ON As Short = 1
	'請求書発行する
	Private Const BILL_OFF As Short = 0
	'請求書発行しない
	
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
	Private Const eJIBAI_ON As Short = 2
	'e-JIBAI接続する
	Private Const eJIBAI_OFF As Short = 0
	'e-JIBAI接続しない
	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
    ' MODIFIED NINOMIYA
	Public imtxt_ShopInf As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
	Public imNum_ShopInf As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()

        ' Me.imtxt_ShopInf = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
        '(imtxt_ShopInf_014, imtxt_ShopInf_015, imtxt_ShopInf_004, imtxt_ShopInf_005, imtxt_ShopInf_006, imtxt_ShopInf_007, imtxt_ShopInf_008, imtxt_ShopInf_009, imtxt_ShopInf_010, imtxt_ShopInf_011, imtxt_ShopInf_012, imtxt_ShopInf_013, imtxt_ShopInf_001, imtxt_ShopInf_002, imtxt_ShopInf_003, imtxt_ShopInf_016)
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {Nothing, _
            imtxt_ShopInf_001, imtxt_ShopInf_002, imtxt_ShopInf_003, imtxt_ShopInf_004, imtxt_ShopInf_005, _
            imtxt_ShopInf_006, imtxt_ShopInf_007, imtxt_ShopInf_008, imtxt_ShopInf_009, imtxt_ShopInf_010, _
            imtxt_ShopInf_011, imtxt_ShopInf_012, imtxt_ShopInf_013, imtxt_ShopInf_014, imtxt_ShopInf_015, _
            imtxt_ShopInf_016, imtxt_ShopInf_017}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imtxt_ShopInf.Add(cb)
        Next
        'キー入力イベント登録(imtxt_ShopInf)
        ZZ00_Com.hitoscom_GcTextBoxList_Change_register(imtxt_ShopInf, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxt_ShopInf_Change))
        'ZZ00_Com.hitoscom_GcTextBoxList_Gotfocus_register(imtxt_ShopInf, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imtxt_ShopInf_GotFocus))
        'ZZ00_Com.hitoscom_GcTextBoxList_Lostfocus_register(imtxt_ShopInf, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imtxt_ShopInf_LostFocus))

		'(imnum_ShopInf_002, imnum_ShopInf_004, imnum_ShopInf_005, imnum_ShopInf_006, imnum_ShopInf_007, imnum_ShopInf_008, imnum_ShopInf_001, imnum_ShopInf_003, imnum_ShopInf_000)
		Dim arrayN As GrapeCity.Win.Editors.GcNumber() = {imnum_ShopInf_000, _
		 imnum_ShopInf_001, imnum_ShopInf_002, imnum_ShopInf_003, imnum_ShopInf_004, imnum_ShopInf_005, _
		 imnum_ShopInf_006, imnum_ShopInf_007, imnum_ShopInf_008}

		For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN
			imNum_ShopInf.Add(cb)
		Next
		'キー入力イベント登録(imnum_ShopInf)
		ZZ00_Com.hitoscom_GcNumberList_Change_register(imNum_ShopInf, New hitoscom.Common.hitoscom_GcNumberList_Change_vb6(AddressOf Me.imnum_ShopInf_Change))
		ZZ00_Com.hitoscom_GcNumberList_Gotfocus_register(imNum_ShopInf, New hitoscom.Common.hitoscom_GcNumberList_Gotfocus_vb6(AddressOf Me.imnum_ShopInf_GotFocus))
		ZZ00_Com.hitoscom_GcNumberList_Lostfocus_register(imNum_ShopInf, New hitoscom.Common.hitoscom_GcNumberList_Lostfocus_vb6(AddressOf Me.imnum_ShopInf_LostFocus))

		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "TM02" '業務ＩＤ取得

		' Picture取得
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_getPicture"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM02", MenuOffset)
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initMenuBtn"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' コマンドボタン初期化
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_Regist, 4, "変更を登録します。") '登録ボタン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initSSCommand"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'各コントロールの入力規制設定
		Call set_InputLimit()
		
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		'コンボボックス作成処理をCALL
		nRet = SetComboData()
		If nRet <> 0 Then
			NextScreenId = "KN01"
			Unload6(Me)
			Exit Sub
		End If
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		'店舗情報レコードセットオープン処理を呼び出す
		nRet = OpenRecSet_Shop()
		
		If nRet <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load." & ErrMod
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'店舗情報初期画面設定処理を呼び出す
		Call set_ShopInf()
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.set_ShopInf"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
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
		If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
		If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
		If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
		If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
		If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
		If btn_AplMenu(7).Tag = MyId Then btn_AplMenu(7).Enabled = False
		
		Call PushDisplayItem()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index      ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM02", Index, NextScreenId)
		
		If nRet <> 0 Then
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		If Index > 1 Then '左右ボタン以外がクリックされた場合
			
			'変更がある場合
			If PopDisplayItem() = True Then
				
				'遷移先画面名を取得する
				Call get_ProcJpNm(NextScreenId)
				
				'保存確認メッセージを表示する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, NextScreenJpNm)
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If RetErrBtn = MsgBoxResult.Cancel Then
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
			If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
			If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
			If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
			If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
			If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
			If btn_AplMenu(7).Tag = MyId Then btn_AplMenu(7).Enabled = False
		End If
	End Sub

	'--------------------------------------
	'概要
	'メニューへ戻るボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'変更がある場合
		If PopDisplayItem() = True Then
			
			'保存確認メッセージを表示する
			nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, "メインメニュー")
			
			'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
			If RetErrBtn = MsgBoxResult.Cancel Then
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
	'ハードコピーアイコンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short '処理の戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub
	
	'--------------------------------------
	'概要
	'レバレートフォーカス取得時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub imnum_ShopInf_GotFocus(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		If Index = 8 Then
			If imnum_ShopInf(8).Value = 0 Then
				imnum_ShopInf(8).Value = vbNullString
			End If
		End If
		
	End Sub
	
	'--------------------------------------
	'概要
	'レバレートフォーカス喪失時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub imnum_ShopInf_LostFocus(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		If Index = 8 Then
			If imnum_ShopInf(8).Value = vbNullString Then
				imnum_ShopInf(8).Value = 0
			End If
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'テキストボックス（imPostal）入力時のタブ遷移
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	Private Sub impst_ShopInf_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles impst_ShopInf.KeyPress

		Dim Post As String = ""	'郵便番号のValue値格納

		On Error Resume Next
		Err.Clear()

		Post = impst_ShopInf.Value

		'７桁フル入力されていない場合は処理を抜ける
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If
		If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
			e.KeyChar = Chr(0)
			My.Computer.Keyboard.SendKeys("{TAB}")
		End If

	End Sub

	'--------------------------------------
	'概要
	'テキストボックス（imText）編集時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,編集されたテキストボックスのIndex
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub imtxt_ShopInf_Change(ByRef Index As Short)
		
		Dim UpdDate As String = ""
		Dim UpdTime As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")
		
		DoEvents6()
		imtxt_ShopInf(Index).Refresh()
		
		UpdDate = UpdDate & " " & UpdTime
		
		dLastDate = CDate6(UpdDate)
		
	End Sub

	'--------------------------------------
	'概要
	'テキストボックス（imNumber）編集時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,編集されたテキストボックスのIndex
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub imnum_ShopInf_Change(ByRef Index As Short)
		
		Dim UpdDate As String = ""
		Dim UpdTime As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")
		
		UpdDate = UpdDate & " " & UpdTime
		
		dLastDate = CDate6(UpdDate)
		
	End Sub

	'--------------------------------------
	'概要
	'テキストボックス（imPostal）編集時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	Private Sub impst_ShopInf_Change() Handles impst_ShopInf.TextChanged

		Dim nRet As String = ""	'処理結果
		Dim sCstAddr As String = ""	'共通関数で取得した住所情報格納用
		Dim Post As String = ""	'郵便番号のValue値格納
		Dim UpdDate As String = ""
		Dim UpdTime As String = ""

		On Error Resume Next
		Err.Clear()

		' MODIFIED sugisawa not run.if unvisible.
		If Me.Visible = False Then
			Exit Sub
		End If


		Post = impst_ShopInf.Value

		'７桁フル入力されていない場合は処理を抜ける
		If Len6(Post) <> 7 Then
			Exit Sub
		Else
			If InStr(Post, " ") <> 0 Then
				Exit Sub
			End If
		End If

		'共通住所取得関数を呼び出す
		sCstAddr = ""
		Post = Mid(Post, 1, 3) & "-" & Mid(Post, 4)
		nRet = ZZ00_Com.com_getAddr(Post, sCstAddr)

		'取得した住所を画面へ表示する
		imtxt_ShopInf(5).Text = sCstAddr

		'最終更新日時の取得
		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")
		UpdDate = UpdDate & " " & UpdTime
		dLastDate = CDate6(UpdDate)

		'フォームがロードされている場合、住所にフォーカスをあてる
		If Me.Visible = True Then
			imtxt_ShopInf(5).Focus()
		End If

	End Sub

	'--------------------------------------
	'概要
	'e-JIBAIオプションボタンクリック時の処理
	'担当者
	'江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックしたオプションボタンのIndex
	'履歴
	'       新規作成    2004/12/21  Ver4.00 調整項目No.a5
	'--------------------------------------
	Private Sub opt_eJIBAI_Click(ByRef Index As Short)
		
		Dim UpdDate As String = ""
		Dim UpdTime As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'最終更新日時の取得？
		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")
		UpdDate = UpdDate & " " & UpdTime
		dLastDate = CDate6(UpdDate)
		
		'e-JIBAI接続しない場合
		If Index = 0 Then
			lbl_Label(26).Visible = False
			cbo_GW.Visible = False
			'e-JIBAI接続する場合
		Else
			lbl_Label(26).Visible = True
			cbo_GW.Visible = True
			' MODIFIED esaki start
			If cbo_GW.Text = vbNullString And cbo_GW.Items.Count > 0 Then
				cbo_GW.SelectedIndex = 0
			End If
			' MODIFIED esaki end
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'オプションボタンクリック時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックしたオプションボタンのIndex
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub opt_Opt_Click(ByRef Index As Short)
		
		Dim UpdDate As String = ""
		Dim UpdTime As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")
		
		UpdDate = UpdDate & " " & UpdTime
		
		dLastDate = CDate6(UpdDate)
		
	End Sub

	'--------------------------------------
	'概要
	'コンボボックスクリック時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックしたコンボボックスのIndex
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub cbo_Cbo_Click() Handles cbo_Cbo.Click

		Dim UpdDate As String = ""
		Dim UpdTime As String = ""

		On Error Resume Next
		Err.Clear()

		UpdDate = Format6(Today, "YYYY/MM/DD")
		UpdTime = Format6(TimeOfDay, "hh:mm:ss")

		UpdDate = UpdDate & " " & UpdTime

		dLastDate = CDate6(UpdDate)

	End Sub

	'--------------------------------------
	'概要
	'登録ボタンクリック処理
	'変更ありの場合、入力チェック処理を呼び出す。チェックＯＫなら変更を確定する。
	'変更なしの場合は何も行わない。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Sub btn_Regist_Click() Handles btn_Regist.Click
		
		Dim nRet As Short
		
        ' TODO: On Error Resume Next
		Err.Clear()
		
		nRet = chk_Input()
		'入力チェックＮＧの場合、処理を抜ける
		If nRet <> CHK_OK Then
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		nRet = ZZ00_Com.com_showMessage("TM02Q18", Me.hWnd, RetErrBtn)
		If RetErrBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Exit Sub
		End If
		
		'システムＤＢのトランザクションを開始する
		SysDb.BeginTrans()
		
		'ＤＢ更新処理を呼び出す
        Call db_Update()
		
		If Err.Number <> 0 Then
			'各コントロールを抑止する
			Call set_ContEnable()
			
			'店舗情報のレコードセットをクローズする
			objRecSet1.Close()
			objRecSet1 = Nothing
			
			'エラーメッセージを表示し処理を終了する
			ErrMod = "btn_Regist_Click.db_Update"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		'トランザクションをコミットする
		SysDb.CommitTrans()
		
		'変更フラグをＯＦＦに
		Call PushDisplayItem()
		nRet = ZZ00_Com.com_showMessage("K000I31", Me.hWnd, RetErrBtn, "店舗情報")
		
	End Sub


    '--------------------------------------
    '概要
    '   適格事業者登録番号の属性チェック
    '担当者
    '   河内健成
    'ﾊﾟﾗﾒｰﾀ
    '   Telno           , I , 適格事業者登録番号
    '   戻り値          , O , 処理結果(0:チェック正常、1:チェックエラー、2:異常)
    '履歴
    '   2023/8/07   新規作成
    '--------------------------------------
    Public Function chkEligibleNo(ByVal EligibleNo As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short 'ループ用変数
        Dim c As String = "" 'チェック文字

        If Len6(EligibleNo) = 0 Then '未入力の場合
            chkEligibleNo = 0 '処理結果を正常に設定し処理終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        If Len6(EligibleNo) <> HITOS_DEF.eTekikaku_Index Then '入力された文字数が14文字でない場合
            chkEligibleNo = 1 '処理結果チェックエラーに設定し処理終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        For i = 1 To Len6(EligibleNo) '文字数文だけループ
            c = Mid(EligibleNo, i, 1) '1文字取り出し

            '最初の1文字目のみ実行
            If i = 1 Then

                '最初の文字が'T'以外の場合はチェックエラー
                If c <> "T" Then
                    chkEligibleNo = 1 '処理結果をチェックエラーとし処理終了
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If

                '2文字目以降
            Else
                If InStr(1, "0123456789", c, CompareMethod.Binary) = 0 Then '文字が数字でない場合
                    chkEligibleNo = 1 '処理結果をチェックエラーとし処理終了
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If
            End If
        Next

        If Err.Number <> 0 Then '実行時エラー発生時
            chkEligibleNo = 2 '処理結果その他異常で処理終了
        Else
            chkEligibleNo = 0 '処理結果を処理正常とし処理終了
        End If

        Err.Clear() 'エラーを初期化する

    End Function

	'--------------------------------------
	'概要
	'入力チェック処理
	'各入力項目の入力チェックを行う
	'チェックエラーの場合、発生した項目にフォーカスをあてる。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'--------------------------------------
	Private Function chk_Input() As Short
		
		Dim nRet As Short
		Dim nIndex As Short
		Dim sMsgId As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'入力必須項目の未入力チェック
		'imText項目の入力チェック
		nIndex = 0
		For nIndex = 1 To 15
			Select Case nIndex
				Case 1, 2, 3, 5, 6
					If imtxt_ShopInf(nIndex).Text = "" Then
						Select Case nIndex
							Case 1
								sMsgId = "TM02E01"
							Case 2
								sMsgId = "TM02E02"
							Case 3
								sMsgId = "TM02E03"
							Case 5
								sMsgId = "TM02E14"
							Case 6
								sMsgId = "TM02E15"
						End Select
						nRet = ZZ00_Com.com_showMessage(sMsgId, Me.hWnd, RetErrBtn)
                        imtxt_ShopInf(nIndex).Focus()
						Return CHK_NG
					End If
				Case Else
					'入力チェック対象外
			End Select
		Next
		
		'電話番号の入力チェック
		sMsgId = ""
		nRet = ZZ00_Com.com_chkTelNo(imtxt_ShopInf(4).Text)
		If nRet = 1 Then
			sMsgId = "TM02E12"
		ElseIf nRet = 2 Then
			sMsgId = "TM02E16"
		End If
		
		If sMsgId <> "" Then
			nRet = ZZ00_Com.com_showMessage(sMsgId, Me.hWnd, RetErrBtn)
            imtxt_ShopInf(4).Focus()
			Return CHK_NG
		End If
		
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		nRet = ZZ00_Com.com_chkTelNo(imtxt_ShopInf(16).Text)
		If nRet = 2 Then
			sMsgId = "TM02E20"
		End If
		
		If sMsgId <> "" Then
			nRet = ZZ00_Com.com_showMessage(sMsgId, Me.hWnd, RetErrBtn)
            imtxt_ShopInf(16).Focus()
			Return CHK_NG
        End If

        '******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******


        '******< 2023/08/04 河内-START (VER5.0 3.店舗情報入力項目追加) >******
        '適格事業者登録番号の入力をチェック
        nRet = chkEligibleNo(imtxt_ShopInf(17).Text)

        'エラーの場合は指定したメッセージIDを入れる
        If nRet <> 0 Then
            sMsgId = "TM02E21"
        End If

        'メッセージIDが入っている場合はメッセージとエラーを返す
        If sMsgId <> "" Then
            nRet = ZZ00_Com.com_showMessage(sMsgId, Me.hWnd, RetErrBtn)
            imtxt_ShopInf(17).Focus()
            Return CHK_NG
        End If
        '******< 2023/08/04 河内-E N D (VER5.0 3.店舗情報入力項目追加) >******
		
		'imNumber項目の入力チェック
		nIndex = 0
		For nIndex = 1 To 8
			If imnum_ShopInf(nIndex).Value Is Nothing Then
				Select Case nIndex
					Case 1
						sMsgId = "TM02E04"
					Case 2
						sMsgId = "TM02E05"
					Case 3
						sMsgId = "TM02E06"
					Case 4
						sMsgId = "TM02E07"
					Case 5
						sMsgId = "TM02E08"
					Case 6
						sMsgId = "TM02E09"
					Case 7
						sMsgId = "TM02E10"
					Case 8
						sMsgId = "TM02E11"
				End Select
				nRet = ZZ00_Com.com_showMessage(sMsgId, Me.hWnd, RetErrBtn)
				imNum_ShopInf(nIndex).Focus()
				Return CHK_NG
			End If
		Next
		
		'imPostal項目の入力チェック
		If impst_ShopInf.Value Is Nothing Then
			nRet = ZZ00_Com.com_showMessage("TM02E13", Me.hWnd, RetErrBtn)
			impst_ShopInf.Focus()
			Return CHK_NG
		End If
		
		'/////追加 2005/01/05 江崎 Ver4.00 調整項目No.a5対応_S /////
		'xDrop項目の入力チェック
		' MODIFIED esaki
		If opt_eJIBAI(1).Value = True And cbo_GW.SelectedIndex = -1 Then
			nRet = ZZ00_Com.com_showMessage("TM02E19", Me.hWnd, RetErrBtn)
			' MODIFIED esaki
			cbo_GW.Focus()
			Return CHK_NG
		End If
		'/////追加 2005/01/05 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'ＤＢ更新処理
	'店舗情報をレコードセットに反映する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/29
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'--------------------------------------
	Private Sub db_Update()
		
		Dim nIndex As Short
		Dim sProcId As String = ""
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'店舗情報の反映
		objRecSet1.Fields("saveest_lmt").Value = imNum_ShopInf(0).Text
		objRecSet1.Fields("store_cd").Value = imtxt_ShopInf(1).Text
		objRecSet1.Fields("store_nm").Value = imtxt_ShopInf(2).Text
        objRecSet1.Fields("mngbase_cd").Value = imtxt_ShopInf(3).Text
		
		objRecSet1.Fields("salesest_lmt").Value = imnum_ShopInf(1).Value
		objRecSet1.Fields("rprest_lmt").Value = imnum_ShopInf(2).Value
		objRecSet1.Fields("auxs_cstrate").Value = imnum_ShopInf(3).Value
		objRecSet1.Fields("item_cstrate").Value = imnum_ShopInf(4).Value
		objRecSet1.Fields("prt_cstrate").Value = imnum_ShopInf(5).Value
		objRecSet1.Fields("oil_cstrate").Value = imnum_ShopInf(6).Value
		objRecSet1.Fields("csm_tax").Value = imnum_ShopInf(7).Value
		objRecSet1.Fields("rev_rate").Value = imnum_ShopInf(8).Value
		
		If opt_Opt(0).Value = True Then
			objRecSet1.Fields("strnam_prtcd").Value = 1
		Else
			objRecSet1.Fields("strnam_prtcd").Value = 0
		End If
		
		objRecSet1.Fields("str_tel").Value = imtxt_ShopInf(4).Text
		objRecSet1.Fields("str_zip").Value = impst_ShopInf.Value
		
		objRecSet1.Fields("str_addr1").Value = imtxt_ShopInf(5).Text
		objRecSet1.Fields("str_addr2").Value = imtxt_ShopInf(6).Text
		
		If imtxt_ShopInf(7).Text = "" Then
			objRecSet1.Fields("str_email1").Value = Null6
		Else
			objRecSet1.Fields("str_email1").Value = imtxt_ShopInf(7).Text
		End If
		
		If imtxt_ShopInf(8).Text = "" Then
			objRecSet1.Fields("str_email2").Value = Null6
		Else
			objRecSet1.Fields("str_email2").Value = imtxt_ShopInf(8).Text
		End If
		
		If imtxt_ShopInf(9).Text = "" Then
			objRecSet1.Fields("str_URL").Value = Null6
		Else
			objRecSet1.Fields("str_URL").Value = imtxt_ShopInf(9).Text
		End If
		
		If imtxt_ShopInf(10).Text = "" Then
			objRecSet1.Fields("str_fnc").Value = Null6
		Else
			objRecSet1.Fields("str_fnc").Value = imtxt_ShopInf(10).Text
		End If
		
		If imtxt_ShopInf(11).Text = "" Then
			objRecSet1.Fields("str_fncbrn").Value = Null6
		Else
			objRecSet1.Fields("str_fncbrn").Value = imtxt_ShopInf(11).Text
		End If
		
		If cbo_Cbo.Text = "" Then
			objRecSet1.Fields("str_acctcd").Value = "0"
			' MODIFIED esaki
		ElseIf cbo_Cbo.SelectedIndex = 1 Then
			objRecSet1.Fields("str_acctcd").Value = 1
		Else
			objRecSet1.Fields("str_acctcd").Value = 2
		End If
		
		If imtxt_ShopInf(12).Text = "" Then
			objRecSet1.Fields("str_acctno").Value = Null6
		Else
			objRecSet1.Fields("str_acctno").Value = imtxt_ShopInf(12).Text
		End If
		
		If imtxt_ShopInf(13).Text = "" Then
			objRecSet1.Fields("str_acctnm").Value = Null6
		Else
			objRecSet1.Fields("str_acctnm").Value = imtxt_ShopInf(13).Text
		End If
		
		If imtxt_ShopInf(14).Text = "" Then
			objRecSet1.Fields("sales_msg1").Value = Null6
		Else
			objRecSet1.Fields("sales_msg1").Value = imtxt_ShopInf(14).Text
		End If
		
		If imtxt_ShopInf(15).Text = "" Then
			objRecSet1.Fields("sales_msg2").Value = Null6
		Else
			objRecSet1.Fields("sales_msg2").Value = imtxt_ShopInf(15).Text
        End If
		
		'最終更新日時も取得
		objRecSet1.Fields("last_update").Value = dLastDate
		
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_S /////
		If opt_bill(0).Value = True Then
			objRecSet1.Fields("bill_flg").Value = BILL_OFF
		Else
			objRecSet1.Fields("bill_flg").Value = BILL_ON
		End If
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_E /////
		
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		If opt_eJIBAI(0).Value = True Then
			objRecSet1.Fields("eJIBAI_cd").Value = eJIBAI_OFF
			objRecSet1.Fields("eJIBAI_GW_cd").Value = Null6
		Else
			objRecSet1.Fields("eJIBAI_cd").Value = eJIBAI_ON
			objRecSet1.Fields("eJIBAI_GW_cd").Value = cbo_GW.Tag(cbo_GW.SelectedIndex).ToString
		End If
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		If imtxt_ShopInf(16).Text = "" Then
			objRecSet1.Fields("str_fax").Value = Null6
		Else
			objRecSet1.Fields("str_fax").Value = imtxt_ShopInf(16).Text
		End If
        '******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******


        ''20230804 kawachi 適格事業者登録番号の追加

        If imtxt_ShopInf(17).Text = "" Then
            objRecSet1.Fields("tekikaku_cd").Value = Null6
        Else
            objRecSet1.Fields("tekikaku_cd").Value = imtxt_ShopInf(17).Text
        End If
		
		objRecSet1.Update()
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'店舗情報グリッドのレコードセットをクローズする
		objRecSet1.Close()
		objRecSet1 = Nothing
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'各コントロールの入力規制設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/29
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'--------------------------------------
	Private Sub set_InputLimit()
		
		Dim nIndex As Short
		Dim nMaxLen As Short
		Dim sFormat As String = ""
		Dim sDisFormat As String = ""
		Dim nIMEmode As Short
		
		On Error Resume Next
		Err.Clear()
		
		'imPostalの共通入力規制
		'impst_ShopInf.Key.Clear = ""

		'imTextの共通入力規制
		nIndex = 0
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		For nIndex = 1 To 16
			'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
			With imtxt_ShopInf(nIndex)
                .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
                ' $TODO: .Key.Clear = ""
                ' $TODO: .Key.DropDown = ""
			End With
		Next
		
		'imTextの項目ごとの入力規制
		nIndex = 0
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		For nIndex = 1 To 16
			'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
			Select Case nIndex
				Case 1 '販売店コード
					nMaxLen = 10
					sFormat = "9Aa"
					nIMEmode = imDate6.imIMEModeConst.imIMEOff
				Case 3 '拠点コード
					nMaxLen = 5
					sFormat = "9Aa"
					nIMEmode = imDate6.imIMEModeConst.imIMEOff
				Case 2 '販売店名
					nMaxLen = 40
					sFormat = "Ｚ"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
					'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
				Case 4, 16 '電話番号とFAX番号
					'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
					nMaxLen = 15
					sFormat = "9@"
					nIMEmode = imDate6.imIMEModeConst.imIMEOff
				Case 5, 6 '住所（県市区郡町村）と住所（番地）
					nMaxLen = 60
					sFormat = "Ｚ"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
				Case 7, 8, 9 'E-mailアドレス１、２とホームページアドレス
					nMaxLen = 100
					sFormat = "ＺH"
					nIMEmode = imDate6.imIMEModeConst.imIMEOff
				Case 14, 15 'メッセージ１、２
					nMaxLen = 100
					sFormat = "ＺH"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
				Case 10, 11 '口座（金融機関名）と口座（支店名）
					nMaxLen = 30
					sFormat = "Ｚ"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
				Case 12 '口座（番号）
					nMaxLen = 8
					sFormat = "9"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
				Case 13 '口座（名義）
					nMaxLen = 40
					sFormat = "Ｚ"
					nIMEmode = imDate6.imIMEModeConst.imIMEOn
			End Select
			
			With imtxt_ShopInf(nIndex)
				.MaxLength = nMaxLen
				.Format = sFormat
				.ImeMode = nIMEmode
			End With
		Next
		
	End Sub

	'--------------------------------------
	'概要
	'店舗情報レコードセットオープン
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値         ,O,処理結果（0：正常、1：異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function OpenRecSet_Shop() As Short
		
		Dim sSql As String = "" 'ＳＱＬ文
		Dim nRet As Short '処理結果
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		'ＳＱＬ文を作成する
		sSql = "SELECT * FROM MTB_STOREINF"
		'/////修正 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		'共通Recordset作成処理を呼び出す
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet1)
		
		If nRet <> 0 Then '対象レコードなし、ロック失敗、その他のエラーの場合
			'店舗情報グリッドのレコードセットをクローズする
			objRecSet1.Close()
			objRecSet1 = Nothing '
			
			'エラー発生モジュールをセットし、処理を異常終了する
			ErrMod = "OpenRecSet_Shop.com_makNewRecordset"
			Return PROC_NG
		End If
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'店舗情報初期画面設定
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/29
    '                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'--------------------------------------
	Private Sub set_ShopInf()
		
		Dim cnt As Short
		
        ' TODO: On Error Resume Next
		Err.Clear()
		
		'口座（種類）コンボボックスのリスト設定
		' MODIFIED esaki start
		cbo_Cbo.Items.Insert(0, "")
		cbo_Cbo.Items.Insert(1, "普通")
		cbo_Cbo.Items.Insert(2, "当座")
        'cbo_Cbo.AddItem(0, "")
        'cbo_Cbo.AddItem(1, "普通")
        'cbo_Cbo.AddItem(2, "当座")
		' MODIFIED esaki end

		'各入力項目へデータ設定
		If IsNull6(objRecSet1.Fields("store_cd").Value) = True Then
			imtxt_ShopInf(1).Text = ""
		Else
			imtxt_ShopInf(1).Text = objRecSet1.Fields("store_cd").Value
		End If
		
		If IsNull6(objRecSet1.Fields("saveest_lmt").Value) = True Then
			imNum_ShopInf(0).Text = "1"
		Else
			imNum_ShopInf(0).Text = objRecSet1.Fields("saveest_lmt").Value
		End If
		
		If IsNull6(objRecSet1.Fields("store_nm").Value) = True Then
			imtxt_ShopInf(2).Text = ""
		Else
			imtxt_ShopInf(2).Text = objRecSet1.Fields("store_nm").Value
		End If
		
		If IsNull6(objRecSet1.Fields("mngbase_cd").Value) = True Then
			imtxt_ShopInf(3).Text = ""
		Else
			imtxt_ShopInf(3).Text = objRecSet1.Fields("mngbase_cd").Value
		End If

		If IsNull6(objRecSet1.Fields("salesest_lmt").Value) = True Then
			imNum_ShopInf(1).Value = Nothing
		Else
			imNum_ShopInf(1).Value = CDec(objRecSet1.Fields("salesest_lmt").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("rprest_lmt").Value) = True Then
			imNum_ShopInf(2).Value = Nothing
		Else
			imNum_ShopInf(2).Value = CDec(objRecSet1.Fields("rprest_lmt").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("auxs_cstrate").Value) = True Then
			imNum_ShopInf(3).Value = Nothing
		Else
			imNum_ShopInf(3).Value = CDec(objRecSet1.Fields("auxs_cstrate").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("item_cstrate").Value) = True Then
			imNum_ShopInf(4).Value = Nothing
		Else
			imNum_ShopInf(4).Value = CDec(objRecSet1.Fields("item_cstrate").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("prt_cstrate").Value) = True Then
			imNum_ShopInf(5).Value = Nothing
		Else
			imNum_ShopInf(5).Value = CDec(objRecSet1.Fields("prt_cstrate").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("oil_cstrate").Value) = True Then
			imNum_ShopInf(6).Value = Nothing
		Else
			imNum_ShopInf(6).Value = CDec(objRecSet1.Fields("oil_cstrate").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("csm_tax").Value) = True Then
			imNum_ShopInf(7).Value = Nothing
		Else
			imNum_ShopInf(7).Value = CDec(objRecSet1.Fields("csm_tax").Value)
		End If
		
		If IsNull6(objRecSet1.Fields("rev_rate").Value) = True Then
			imNum_ShopInf(8).Value = Nothing
		Else
			imNum_ShopInf(8).Value = CDec(objRecSet1.Fields("rev_rate").Value)
		End If
		
		If objRecSet1.Fields("strnam_prtcd").Value = 0 Then
			opt_Opt(1).Value = True
		Else
			opt_Opt(0).Value = True
		End If

		If IsNull6(objRecSet1.Fields("str_tel").Value) = True Then
			imtxt_ShopInf(4).Text = ""
		Else
			imtxt_ShopInf(4).Text = objRecSet1.Fields("str_tel").Value
		End If

		If IsNull6(objRecSet1.Fields("str_zip").Value) = True Then
			impst_ShopInf.Value = ""
		Else
            ' TODO: ダイアログが表示される
			impst_ShopInf.Value = objRecSet1.Fields("str_zip").Value
		End If

		If IsNull6(objRecSet1.Fields("str_addr1").Value) = True Then
			imtxt_ShopInf(5).Text = ""
		Else
			imtxt_ShopInf(5).Text = objRecSet1.Fields("str_addr1").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_addr2").Value) = True Then
			imtxt_ShopInf(6).Text = ""
		Else
			imtxt_ShopInf(6).Text = objRecSet1.Fields("str_addr2").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_email1").Value) = True Then
			imtxt_ShopInf(7).Text = ""
		Else
			imtxt_ShopInf(7).Text = objRecSet1.Fields("str_email1").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_email2").Value) = True Then
			imtxt_ShopInf(8).Text = ""
		Else
			imtxt_ShopInf(8).Text = objRecSet1.Fields("str_email2").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_URL").Value) = True Then
			imtxt_ShopInf(9).Text = ""
		Else
			imtxt_ShopInf(9).Text = objRecSet1.Fields("str_URL").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_fnc").Value) = True Then
			imtxt_ShopInf(10).Text = ""
		Else
			imtxt_ShopInf(10).Text = objRecSet1.Fields("str_fnc").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_fncbrn").Value) = True Then
			imtxt_ShopInf(11).Text = ""
		Else
			imtxt_ShopInf(11).Text = objRecSet1.Fields("str_fncbrn").Value
		End If

		' MODIFIED esaki start
		Select Case objRecSet1.Fields("str_acctcd").Value
			Case 0 '空白：テーブル上のコードは０、リストインデックスは－１
				cbo_Cbo.SelectedIndex = 0
			Case 1 '普通：テーブル上のコードは１、リストインデックスは０
				cbo_Cbo.SelectedIndex = 1
			Case 2 '当座：テーブル上のコードは２、リストインデックスは１
				cbo_Cbo.SelectedIndex = 2
		End Select
		' MODIFIED esaki end

		If IsNull6(objRecSet1.Fields("str_acctno").Value) = True Then
			imtxt_ShopInf(12).Text = ""
		Else
			imtxt_ShopInf(12).Text = objRecSet1.Fields("str_acctno").Value
		End If
		
		If IsNull6(objRecSet1.Fields("str_acctnm").Value) = True Then
			imtxt_ShopInf(13).Text = ""
		Else
			imtxt_ShopInf(13).Text = objRecSet1.Fields("str_acctnm").Value
		End If
		
		If IsNull6(objRecSet1.Fields("sales_msg1").Value) = True Then
			imtxt_ShopInf(14).Text = ""
		Else
			imtxt_ShopInf(14).Text = objRecSet1.Fields("sales_msg1").Value
		End If
		
		If IsNull6(objRecSet1.Fields("sales_msg2").Value) = True Then
			imtxt_ShopInf(15).Text = ""
		Else
			imtxt_ShopInf(15).Text = objRecSet1.Fields("sales_msg2").Value
		End If
		
		'最終更新日時も取得
		dLastDate = objRecSet1.Fields("last_update").Value
		
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_S /////
		If objRecSet1.Fields("bill_flg").Value = BILL_ON Then
			opt_bill(1).Value = True
		Else
			opt_bill(0).Value = True
		End If
		'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_E /////
		
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		If objRecSet1.Fields("eJIBAI_cd").Value = eJIBAI_ON Then
			opt_eJIBAI(1).Value = True
			lbl_Label(26).Visible = True
			cbo_GW.Visible = True
		Else
			opt_eJIBAI(0).Value = True
			lbl_Label(26).Visible = False
			cbo_GW.Visible = False
		End If
        ' e-JIBAIコンボボックス表示設定
        ' TODO: System.DBNullとの比較にてエラー13 e-JIBAIコンボボックス表示設定にてcbo_GW.ItemData(0)が未設定 Common側修正予定
		' MODIFIED esaki start
		For cnt = 0 To cbo_GW.Items.Count - 1
			If cbo_GW.Tag(cnt) = _
			  CInt(IIf(IsNull6(objRecSet1.Fields("eJIBAI_GW_cd").Value), "0", objRecSet1.Fields("eJIBAI_GW_cd").Value)) Then
				cbo_GW.SelectedIndex = cnt
				Exit For
			End If
		Next
		' MODIFIED esaki end

		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		If IsNull6(objRecSet1.Fields("str_fax").Value) = True Then
			imtxt_ShopInf(16).Text = ""
		Else
			imtxt_ShopInf(16).Text = objRecSet1.Fields("str_fax").Value
		End If
        '******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

        '/////追加 2023/08/07 河内 Ver5.90 適格事業者登録番号 /////
        If IsNull6(objRecSet1.Fields("tekikaku_cd").Value) = True Then
            imtxt_ShopInf(17).Text = ""
        Else
            imtxt_ShopInf(17).Text = objRecSet1.Fields("tekikaku_cd").Value
        End If
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			'変更がある場合
			If PopDisplayItem() = True Then
				
				'保存確認メッセージを表示する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, "メインメニュー")
				
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If RetErrBtn = MsgBoxResult.Cancel Then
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
	'コントロール抑止処理
	'エラー発生時に各コントロールを抑止する
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/05
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'--------------------------------------
	Private Sub set_ContEnable()
		
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'テキストボックス（数値）の抑止
		For nIndex = 1 To 8
			imnum_ShopInf(nIndex).Enabled = False
		Next
		
		'テキストボックス（文字列）の抑止
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		For nIndex = 1 To 16
			'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
			imtxt_ShopInf(nIndex).Enabled = False
		Next
		
		'郵便番号抑止
		impst_ShopInf.Enabled = False
		
		'口座（種類）コンボボックスの抑止
		cbo_Cbo.Enabled = False
		
		'販売店名印刷オプションボタンの抑止
		opt_Opt(0).Enabled = False
		opt_Opt(1).Enabled = False
		
		'登録ボタンの抑止
		btn_Regist.Enabled = False
		
		'オプションボタンの抑止
		opt_bill(0).Enabled = False
		opt_bill(1).Enabled = False
		
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		opt_eJIBAI(0).Enabled = False
		opt_eJIBAI(1).Enabled = False
		
		'e-JIBAIコンボボックスの抑止
		cbo_GW.Enabled = False
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報退避
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'                   2001/10/20  新規作成
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'-------------------------------------
	Private Sub PushDisplayItem()
		
		Dim nIndex As Integer
		
		On Error Resume Next
		Err.Clear()
		
		mDisplayItem(27) = imNum_ShopInf(0).Text
		mDisplayItem(1) = imNum_ShopInf(1).Text
		mDisplayItem(2) = imNum_ShopInf(2).Text
		mDisplayItem(3) = imNum_ShopInf(3).Text
		mDisplayItem(4) = imNum_ShopInf(4).Text
		mDisplayItem(5) = imNum_ShopInf(5).Text
		mDisplayItem(6) = imNum_ShopInf(6).Text
		mDisplayItem(7) = imNum_ShopInf(7).Text
		mDisplayItem(8) = imNum_ShopInf(8).Text
		mDisplayItem(9) = impst_ShopInf.Text
		mDisplayItem(10) = imtxt_ShopInf(1).Text
		mDisplayItem(11) = imtxt_ShopInf(2).Text
		mDisplayItem(12) = imtxt_ShopInf(3).Text
		mDisplayItem(13) = imtxt_ShopInf(4).Text
		mDisplayItem(14) = imtxt_ShopInf(5).Text
		mDisplayItem(15) = imtxt_ShopInf(6).Text
		mDisplayItem(16) = imtxt_ShopInf(7).Text
		mDisplayItem(17) = imtxt_ShopInf(8).Text
		mDisplayItem(18) = imtxt_ShopInf(9).Text
		mDisplayItem(19) = imtxt_ShopInf(10).Text
		mDisplayItem(20) = imtxt_ShopInf(11).Text
		mDisplayItem(21) = imtxt_ShopInf(12).Text
		mDisplayItem(22) = imtxt_ShopInf(13).Text
		mDisplayItem(23) = imtxt_ShopInf(14).Text
		mDisplayItem(24) = imtxt_ShopInf(15).Text
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		mDisplayItem(31) = imtxt_ShopInf(16).Text
		'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
		mDisplayItem(25) = opt_Opt(0).Value
		mDisplayItem(26) = cbo_Cbo.Text
		mDisplayItem(28) = opt_bill(0).Value
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		mDisplayItem(29) = opt_eJIBAI(0).Value
		mDisplayItem(30) = cbo_GW.Text
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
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
	'                   2001/10/20  新規作成
	'                   2009/02/04  Ver5.0 3.店舗情報入力項目追加
	'-------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		Dim nIndex As Integer
		Dim ChangeFg As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		ChangeFg = True
		
		ChangeFg = ChangeFg And mDisplayItem(27) = imNum_ShopInf(0).Text
		ChangeFg = ChangeFg And mDisplayItem(1) = imNum_ShopInf(1).Text
		ChangeFg = ChangeFg And mDisplayItem(2) = imnum_ShopInf(2).Text
		ChangeFg = ChangeFg And mDisplayItem(3) = imNum_ShopInf(3).Text
		ChangeFg = ChangeFg And mDisplayItem(4) = imNum_ShopInf(4).Text
		ChangeFg = ChangeFg And mDisplayItem(5) = imNum_ShopInf(5).Text
		ChangeFg = ChangeFg And mDisplayItem(6) = imNum_ShopInf(6).Text
		ChangeFg = ChangeFg And mDisplayItem(7) = imNum_ShopInf(7).Text
		ChangeFg = ChangeFg And mDisplayItem(8) = imNum_ShopInf(8).Text
		ChangeFg = ChangeFg And mDisplayItem(9) = impst_ShopInf.Text
		ChangeFg = ChangeFg And mDisplayItem(10) = imtxt_ShopInf(1).Text
		ChangeFg = ChangeFg And mDisplayItem(11) = imtxt_ShopInf(2).Text
		ChangeFg = ChangeFg And mDisplayItem(12) = imtxt_ShopInf(3).Text
		ChangeFg = ChangeFg And mDisplayItem(13) = imtxt_ShopInf(4).Text
		ChangeFg = ChangeFg And mDisplayItem(14) = imtxt_ShopInf(5).Text
		ChangeFg = ChangeFg And mDisplayItem(15) = imtxt_ShopInf(6).Text
		ChangeFg = ChangeFg And mDisplayItem(16) = imtxt_ShopInf(7).Text
		ChangeFg = ChangeFg And mDisplayItem(17) = imtxt_ShopInf(8).Text
		ChangeFg = ChangeFg And mDisplayItem(18) = imtxt_ShopInf(9).Text
		ChangeFg = ChangeFg And mDisplayItem(19) = imtxt_ShopInf(10).Text
		ChangeFg = ChangeFg And mDisplayItem(20) = imtxt_ShopInf(11).Text
		ChangeFg = ChangeFg And mDisplayItem(21) = imtxt_ShopInf(12).Text
		ChangeFg = ChangeFg And mDisplayItem(22) = imtxt_ShopInf(13).Text
		ChangeFg = ChangeFg And mDisplayItem(23) = imtxt_ShopInf(14).Text
		ChangeFg = ChangeFg And mDisplayItem(24) = imtxt_ShopInf(15).Text
		'******< 2009/02/04 持田-START (VER5.0 3.店舗情報入力項目追加) >******
		ChangeFg = ChangeFg And mDisplayItem(31) = imtxt_ShopInf(16).Text
		'******< 2009/02/04 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
		ChangeFg = ChangeFg And mDisplayItem(25) = opt_Opt(0).Value
		ChangeFg = ChangeFg And mDisplayItem(26) = cbo_Cbo.Text
		ChangeFg = ChangeFg And mDisplayItem(28) = opt_bill(0).Value
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		ChangeFg = ChangeFg And mDisplayItem(29) = opt_eJIBAI(0).Value
		ChangeFg = ChangeFg And mDisplayItem(30) = cbo_GW.Text
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

	'-------------------------------------
	'概要
	'   コンボボックス設定
	'担当者
	'   江崎
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , SUCCESS:成功　FAILURE:失敗
	'履歴
	'   2004/12/21  新規作成 Ver4.00 調整項目No.a5
	'-------------------------------------
	Private Function SetComboData() As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim GetBtn As Short
		Dim SQLString As String = "SELECT gw_cd, gw_name FROM MTB_CALGW WHERE del_flg = 0 ORDER BY dsp_num"
		Dim cboCombo As Object = cbo_GW
		Dim SpaceFg As Boolean = False
		Const FUNCNM As String = "Form_Load"
		
        RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboCombo, , SpaceFg)
        If RetVal <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM02", FUNCNM, CStr(RetVal), "コンボ作成異常:" & Err.Description & ":" & SysDb.Errors(1).Description)
            Return FAILURE
        End If
		
		Return SUCCESS
		
	End Function

End Class
