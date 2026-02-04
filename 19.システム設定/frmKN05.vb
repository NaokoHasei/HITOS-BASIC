' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKN05

	'--------------------------------------
	'概要
	'KN05 環境設定
	'システムが使用するディレクトリなどの環境設定を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/21
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	
	'2002/05/24 ↓追加 日立INS 松本 バグ修正
	Private Declare Function RegOpenKeyEx Lib "advapi32.dll" Alias "RegOpenKeyExA" (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer, ByVal samDesired As Integer, ByRef phkResult As Integer) As Integer
	
	Private Declare Function RegCloseKey Lib "advapi32.dll" (ByVal hKey As Integer) As Integer
	
	Private Declare Function RegEnumValue Lib "advapi32.dll" Alias "RegEnumValueA" (ByVal hKey As Integer, ByVal dwIndex As Integer, ByVal lpValueName As String, ByRef lpcbValueName As Integer, ByVal lpReserved As Integer, ByRef lpType As Integer, ByVal lpData As String, ByRef lpcbData As Integer) As Integer
	
	Private Const ERROR_SUCCESS As Integer = 0&
	Private Const ERROR_NO_MORE_ITEMS As Integer = 259&
	Private Const HKEY_LOCAL_MACHINE As Integer = &H80000002I
	Private Const KEY_READ As Integer = &H20019I
	
	Private BackupRegKey() As String
	Private BackupRegData() As String
	'2002/05/24 ↑追加 日立INS 松本 バグ修正
	
	Public RetErrBtn As Short
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ

	'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
	
	Private KeyNm(15) As String 'レジストリのキー項目
	Private KeyNm_AutoBackup As String = "" 'レジストリのキー項目
	
	Private ChgFlg(15) As Short
	Private ChgFlg_AutoBackup As Short
	
	Private Bef_Data(15) As String '変更前情報格納用
	Private Bef_AutoBkUp As Short '変更前情報格納用（自動バックアップフラグ）
	
	Private InputData(15) As String '画面入力項目格納用
	Private InputAutoBkUp As String = "" '画面入力項目格納用（Integer）
	
	Private mDisplayItem(16) As Object '初期表示時画面情報
	
	'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
	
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
	Private Const PROC_CAN As Short = 2
	'キャンセル

    ' MODIFIED NINOMIYA
    Public imtxt_Folder As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/16
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short
		Dim nIndex As Short
		Dim Param_Value As String = "" '環境設定ファイルより取得したデータ格納用
		
		On Error Resume Next
		Err.Clear()

        ' Me.imtxt_Folder = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
        '(imtxt_Folder_001, imtxt_Folder_002, imtxt_Folder_003, imtxt_Folder_004, imtxt_Folder_006, imtxt_Folder_007, imtxt_Folder_008, imtxt_Folder_009, imtxt_Folder_010, imtxt_Folder_011, imtxt_Folder_012, imtxt_Folder_005, imtxt_Folder_013, imtxt_Folder_014, imtxt_Folder_015)
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {Nothing, _
            imtxt_Folder_001, imtxt_Folder_002, imtxt_Folder_003, imtxt_Folder_004, imtxt_Folder_005, _
            imtxt_Folder_006, imtxt_Folder_007, imtxt_Folder_008, imtxt_Folder_009, Nothing, Nothing, _
            imtxt_Folder_012, imtxt_Folder_013, imtxt_Folder_014, imtxt_Folder_015}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imtxt_Folder.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        ZZ00_Com.hitoscom_GcTextBoxList_Change_register(imtxt_Folder, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxt_Folder_Change))
        'ZZ00_Com.hitoscom_GcTextBoxList_Gotfocus_register(imtxt_Folder, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imtxt_Folder_GotFocus))
        'ZZ00_Com.hitoscom_GcTextBoxList_Lostfocus_register(imtxt_Folder, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imtxt_Folder_LostFocus))

		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "KN05" '業務ＩＤ取得
		
		' Picture取得
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		If Err.Number <> 0 Then
			Myhwnd = "0"
			ErrMod = "Form_Load.com_getPicture"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "KN05", MenuOffset)
		If Err.Number <> 0 Then
			Myhwnd = "0"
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
		nIndex = 0 '参照ボタン
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			Call ZZ00_Com.com_initSSCommand(btn_CfFolder(nIndex), 3009, "フォルダを参照します。")
		Next
		
		If Err.Number <> 0 Then
			Myhwnd = "0"
			ErrMod = "Form_Load.com_initSSCommand"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'2002/05/24 ↓追加 日立INS 松本 バグ修正
		'レジストリのバックアップ
		nRet = BackupRegistory()
		If nRet <> 0 Then
			Myhwnd = "0"
			ErrMod = "Form_Load.BackupRegistory"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		'2002/05/24 ↑追加 日立INS 松本 バグ修正
		
		'レジストリのキー項目設定
		KeyNm(1) = "@PATH_SYSMDB" 'データベースのフォルダ
		KeyNm(2) = "@PATH_BACKUPAUTO1" 'バックアップフォルダ１
		KeyNm(3) = "@PATH_BACKUPAUTO2" 'バックアップフォルダ２
		KeyNm(4) = "@PATH_HOPSDATA" 'ＨＯＰＳデータ取込フォルダ
		KeyNm(5) = "@PATH_PRTFMT_DMLBL" '帳票－ＤＭラベル
		KeyNm(6) = "@PATH_PRTFMT_CSTLST" '帳票－お客様情報一覧
		KeyNm(7) = "@PATH_PRTFMT_CARLST" '帳票－車両情報一覧
		KeyNm(8) = "@PATH_PRTFMT_BSNMEM" '帳票－ご商談メモ
		KeyNm(9) = "@PATH_PRTFMT_RPREST" '帳票－修理見積書
		KeyNm(10) = "@PATH_PRTFMT_CALASR" '帳票－自賠責保険証
		KeyNm(11) = "@PATH_PRTFMT_CALTTL" '帳票－自賠責集計表
		KeyNm(12) = "@PATH_PRTFMT_RGTDOC" '帳票－登録書類
		KeyNm(13) = "@PATH_PRTFMT_BYQUIK" '帳票－部品用品クイック売上表
		KeyNm(14) = "@PATH_PRTFMT_UKBILL" '帳票－ご請求書
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		KeyNm(15) = "@PATH_PRTFMT_APEDIR" 'APE連携ファイル出力フォルダ
		'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
		KeyNm_AutoBackup = "AUTOBACKUP" '自動バックアップオプション（０：しない、１：する）
		
		'フォルダ名テキストボックスの入力規制設定
		nIndex = 0
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		'' '    For nIndex = 1 To 14
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			With imtxt_Folder(nIndex)
                .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
				.MaxLength = 255
				.Format = "ＺH"
                .ImeMode = Windows.Forms.ImeMode.NoControl
                ' $TODO: .Key.Clear = ""
                ' $TODO: .Key.DropDown = ""
			End With
		Next
		
		'各項目内容をレジストリより取得して表示
		'取得に失敗した場合、キーワードが存在しない場合は空白を表示する
		nIndex = 0
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			Param_Value = ZZ00_Com.Get_Key_Value(KeyNm(nIndex))
			imtxt_Folder(nIndex).Text = Param_Value
			Bef_Data(nIndex) = Param_Value
		Next
		
		'自動バックアップオプションの取得に失敗した場合、キーワードが存在しない場合は「する」を選択する
		Param_Value = ZZ00_Com.Get_Key_Value(KeyNm_AutoBackup)
		
		If Param_Value = 0 Then 'レジストリの値が０の場合、自動バックアップしない
			opt_AutoBackup(1).Value = True
			Bef_AutoBkUp = 0
			Me.imtxt_Folder(2).Enabled = False
			Me.imtxt_Folder(3).Enabled = False
            Me.imtxt_Folder(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Me.imtxt_Folder(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Me.btn_CfFolder(2).Enabled = False
			Me.btn_CfFolder(3).Enabled = False
		Else 'それ以外の場合、自動バックアップする
			opt_AutoBackup(0).Value = True
			Bef_AutoBkUp = 1
			Me.imtxt_Folder(2).Enabled = True
			Me.imtxt_Folder(3).Enabled = True
            Me.imtxt_Folder(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Me.imtxt_Folder(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Me.btn_CfFolder(2).Enabled = True
			Me.btn_CfFolder(3).Enabled = True
		End If
		
		'変更フラグの初期化
		ChgFlg_AutoBackup = CHG_OFF
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			ChgFlg(nIndex) = CHG_OFF
		Next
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
	'参照ボタンクリック処理
	'フォルダ選択ダイアログボックスを表示するＡＰＩ関数を呼び出す
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされた参照ボタンのIndex値
	'履歴
	'       新規作成    2001/09/03
	'--------------------------------------
	Private Sub btn_CfFolder_Click(ByRef Index As Short)
		
		Dim nRet As Integer 'ファンクションの戻り値
		Dim udtBrows As BROWSEINFO
		Dim StrPath As String = ""
		Dim sReturnPath As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'元画面抑止
		Me.Enabled = False
		
		' 構造体の設定
		With udtBrows
			.hwndOwner = Me.hWnd ' ダイアログベースウィンドウ設定
			.ulFlags = BIF_RETURNONLYFSDIRS ' フォルダ以外選択できない
			.lpszTitle = "フォルダを選択してください" ' ダイアログタイトル設定
			.pszDisplayName = ""
			.pidlRoot = 0 ' ルート設定
		End With
		
		' ダイアログ表示
		nRet = SHBrowseForFolder(udtBrows)
		
		StrPath = String6(255, ControlChars.NullChar)
		
		If nRet <> 0 Then
			'システムパスを取得
			Call SHGetPathFromIDList(nRet, StrPath)
			sReturnPath = set_PathNmEdit(VB.Left(StrPath, InStr(1, StrPath, ControlChars.NullChar) - 1))
			
			'選択されたフォルダ名を環境設定画面の各項目に表示する
			imtxt_Folder(Index).Text = sReturnPath
		End If
		
		'元画面抑止解除
		Me.Enabled = True
		
		Me.SetFocus()
		
	End Sub

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'各フォルダ名テキストボックス編集時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,編集されたテキストボックスのIndex値
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub imtxt_Folder_Change(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		'変更フラグをＯＮに
		ChgFlg(Index) = CHG_ON
		
	End Sub

	'--------------------------------------
	'概要
	'自動バックアップオプションボタンクリック時の処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,選択されたオプションのIndex値
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub opt_AutoBackup_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		If Index = 0 Then
			imtxt_Folder(2).Enabled = True
			imtxt_Folder(3).Enabled = True
            imtxt_Folder(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxt_Folder(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			btn_CfFolder(2).Enabled = True
			btn_CfFolder(3).Enabled = True
		Else
			imtxt_Folder(2).Enabled = False
			imtxt_Folder(3).Enabled = False
            imtxt_Folder(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxt_Folder(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			btn_CfFolder(2).Enabled = False
			btn_CfFolder(3).Enabled = False
		End If
		If opt_AutoBackup(0).Value = True Then
			Bef_AutoBkUp = 1
		Else
			Bef_AutoBkUp = 0
		End If
		'変更フラグをＯＮに
		ChgFlg_AutoBackup = CHG_ON
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/09/12
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		Dim nCount As Short
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "KN05", Index, NextScreenId)
		If nRet <> 0 Then
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		'左右ボタン以外がクリックされた場合
		If Index > 1 Then
			'１項目でも変更があった場合、保存確認メッセージを呼び出す
			If PopDisplayItem() = True Then
				Call get_ProcJpNm(NextScreenId)
				'保存確認メッセージを表示する
				nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, NextScreenJpNm)
				'メッセージボックスで「キャンセル」が押下された場合、処理を抜ける
				If RetErrBtn = MsgBoxResult.Cancel Then
					Exit Sub
				End If
			End If
			
			'変更フラグをクリアする
			ChgFlg_AutoBackup = CHG_OFF
			'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
			For nIndex = 1 To 15
				'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
				ChgFlg(nIndex) = CHG_OFF
			Next
			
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
	'       新規作成    2001/09/12
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		Dim nCount As Short
		Dim nRet As Short
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'１項目でも変更があった場合、保存確認メッセージを呼び出す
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
		
		'変更フラグをクリアする
		ChgFlg_AutoBackup = CHG_OFF
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			ChgFlg(nIndex) = CHG_OFF
		Next
		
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
	'登録ボタンクリック処理
	'レジストリ書き込み処理を呼び出す
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/23
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Sub btn_Regist_Click() Handles btn_Regist.Click
		
		Dim nRet As Short '処理の戻り値
		Dim nIndex As Short '変更フラグのインデックス
		Dim RetErrMsg As String = "" 'エラー発生個所
		Dim nCount As Short '変更あり項目数カウント用
		
		On Error Resume Next
		Err.Clear()

		'元画面を抑止
		Me.Enabled = False
		
		'画面へ入力された項目を変数に格納する
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			InputData(nIndex) = imtxt_Folder(nIndex).Text
		Next
		If opt_AutoBackup(0).Value = True Then
			InputAutoBkUp = 1
		Else
			InputAutoBkUp = 0
		End If
		
		'入力チェック処理を呼び出す
		nRet = chk_Input()
		If nRet <> CHK_OK Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'登録確認のメッセージを表示
		nRet = ZZ00_Com.com_showMessage("KN05Q16", Me.hWnd, RetErrBtn)
		If RetErrBtn <> MsgBoxResult.Ok Then 'ＯＫでない場合は登録を行わず、処理を抜ける
			Me.Enabled = True
			Exit Sub
		End If
		
		'マウスポインタを砂時計にする
		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		
		'レジストリ書き込み処理を呼び出す
		nRet = rgs_RgsWrite()
		If nRet <> PROC_OK Then
			
			'変更済みの情報を元の状態に戻す
			'2002/05/24 ↓変更 日立INS 松本 バグ修正
			nRet = RestoreRegistory()
			'2002/05/24 ↑変更 日立INS 松本 バグ修正
			
			Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
			Me.Enabled = True
			Exit Sub
		End If
		
		'全変更フラグを初期化
		ChgFlg_AutoBackup = CHG_OFF
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			ChgFlg(nIndex) = CHG_OFF
		Next
		Call PushDisplayItem()
		
		'マウスポインタを元に戻す
		Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
		
		'元画面抑止を解除
		Me.Enabled = True
		nRet = ZZ00_Com.com_showMessage("K000I31", Me.hWnd, RetErrBtn, "環境情報")
		
	End Sub

	'--------------------------------------
	'概要
	'入力チェック処理
	'各入力項目の未入力チェック、及びフォルダの存在チェックを行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/21
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Function chk_Input() As Short
		
		Dim nRet As Short '処理結果
		Dim ErrMsgId As String = "" 'メッセージＩＤ
		Dim Index As Short
		Dim ChkCnt As Short
		Dim DrvAttrChkStr As String = ""
		On Error Resume Next
		Err.Clear()
		
		ErrMsgId = ""
		
		'必須項目に対する入力チェック
        '未入力チェック
        '******< 2011/04/21 宇根-START (VER5.0 1.APE連携対応) >******
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
        For Index = 1 To 15
            Select Case Index
                Case 1, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15
                    '******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
                    If ChgFlg(Index) = CHG_ON And InputData(Index) = "" Then
                        Select Case Index
                            Case 1 'データベースのフォルダ
                                ErrMsgId = "KN05E01"
                            Case 4 'ＨＯＰＳデータ取込フォルダ
                                ErrMsgId = "KN05E04"
                            Case 5 '帳票－ＤＭラベル
                                ErrMsgId = "KN05E05"
                            Case 6 '帳票－お客様情報一覧
                                ErrMsgId = "KN05E06"
                            Case 7 '帳票－車両情報一覧
                                ErrMsgId = "KN05E07"
                            Case 8 '帳票－ご商談メモ
                                ErrMsgId = "KN05E08"
                            Case 9 '帳票－修理見積書
                                ErrMsgId = "KN05E09"
                            Case 10 '帳票－自賠責保険証
                                ErrMsgId = "KN05E10"
                            Case 11 '帳票－自賠責集計表
                                ErrMsgId = "KN05E11"
                            Case 12 '帳票－登録書類
                                ErrMsgId = "KN05E12"
                            Case 13 '帳票－部品用品クイック売上表
                                ErrMsgId = "KN05E20"
                            Case 14 '帳票－ご請求書
                                ErrMsgId = "KN05E21"
                                '******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
                            Case 15 'APE連携ファイル出力フォルダ
                                ErrMsgId = "KN05E24"
                                '******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
                                '******< 2009/04/21 宇根-E N D (VER5.0 1.APE連携対応) >******
                        End Select
                        nRet = ZZ00_Com.com_showMessage(ErrMsgId, Me.hWnd, RetErrBtn)
                        Me.imtxt_Folder(Index).Focus()
                        Return CHK_NG
                    End If
            End Select
        Next
		
		'フォルダ存在チェック
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For Index = 1 To 15
			Select Case Index
				Case 1, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15
					'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
					If ChgFlg(Index) = CHG_ON And Mid(InputData(Index), 2, 2) <> ":\" Then
						Select Case Index
							Case 1
								ErrMsgId = "データベースのフォルダ"
							Case 4
								ErrMsgId = "ＨＯＰＳデータ取込フォルダ"
							Case 5
								ErrMsgId = "帳票－ＤＭラベル"
							Case 6
								ErrMsgId = "帳票－お客様情報一覧"
							Case 7
								ErrMsgId = "帳票－車両情報一覧"
							Case 8
								ErrMsgId = "帳票－ご商談メモ"
							Case 9
								ErrMsgId = "帳票－修理見積書"
							Case 10
								ErrMsgId = "帳票－自賠責保険証"
							Case 11
								ErrMsgId = "帳票－自賠責集計表"
							Case 12
								ErrMsgId = "帳票－登録書類"
							Case 13
								ErrMsgId = "帳票－部品用品クイック売上表"
							Case 14
								ErrMsgId = "帳票－ご請求書"
								'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
							Case 15
								ErrMsgId = "APE連携ファイル出力フォルダ"
								'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
						End Select
						nRet = ZZ00_Com.com_showMessage("KN05E13", Me.hWnd, RetErrBtn, ErrMsgId)
                        Me.imtxt_Folder(Index).Focus()
						Return CHK_NG
					End If
			End Select
		Next
		
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For Index = 1 To 15
			Select Case Index
				Case 1, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15
					'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
					If ChgFlg(Index) = CHG_ON And (GetAttr(set_PathNmEdit(InputData(Index))) And FileAttribute.Directory) <> FileAttribute.Directory Then
						Select Case Index
							Case 1
								ErrMsgId = "データベースのフォルダ"
							Case 4
								ErrMsgId = "ＨＯＰＳデータ取込フォルダ"
							Case 5
								ErrMsgId = "帳票－ＤＭラベル"
							Case 6
								ErrMsgId = "帳票－お客様情報一覧"
							Case 7
								ErrMsgId = "帳票－車両情報一覧"
							Case 8
								ErrMsgId = "帳票－ご商談メモ"
							Case 9
								ErrMsgId = "帳票－修理見積書"
							Case 10
								ErrMsgId = "帳票－自賠責保険証"
							Case 11
								ErrMsgId = "帳票－自賠責集計表"
							Case 12
								ErrMsgId = "帳票－登録書類"
							Case 13
								ErrMsgId = "帳票－部品用品クイック売上表"
							Case 14
								ErrMsgId = "帳票－ご請求書"
								'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
							Case 15
								ErrMsgId = "APE連携ファイル出力フォルダ"
								'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
						End Select
						nRet = ZZ00_Com.com_showMessage("KN05E13", Me.hWnd, RetErrBtn, ErrMsgId)
                        Me.imtxt_Folder(Index).Focus()
						Return CHK_NG
					End If
			End Select
		Next
		
		'バックアップフォルダに対する入力チェック
		
		'未入力チェック
		ChkCnt = 0
		If opt_AutoBackup(0).Value = True Then '自動バックアップするが選択されている場合
			
			'バックアップフォルダ１のチェック
			If InputData(2) = "" Then
				ChkCnt += 1
			End If
			
			'バックアップフォルダ２のチェック
			If InputData(3) = "" Then
				ChkCnt += 1
			End If
			
			If ChkCnt = 2 Then 'バックアップフォルダ１・２が両方未入力の場合
				nRet = ZZ00_Com.com_showMessage("KN05E02", Me.hWnd, RetErrBtn)
				Return CHK_NG
			End If
			
		End If
		
		'ドライブ妥当性チェック
		ChkCnt = 0
		If opt_AutoBackup(0).Value = True Then '自動バックアップするが選択されている場合
			
			'バックアップフォルダ１のチェック
			If Len6(InputData(2)) = 0 Then
				DrvAttrChkStr = ""
			Else
				DrvAttrChkStr = set_PathNmEdit(InputData(2))
			End If
			If (GetAttr(DrvAttrChkStr) And FileAttribute.Directory) <> FileAttribute.Directory Then
				ChkCnt += 1
			End If
			If Mid(InputData(2), 2, 2) <> ":\" Then
				ChkCnt += 1
			End If
			
			'バックアップフォルダ２のチェック
			If Len6(InputData(3)) = 0 Then
				DrvAttrChkStr = ""
			Else
				DrvAttrChkStr = set_PathNmEdit(InputData(3))
			End If
			If (GetAttr(DrvAttrChkStr) And FileAttribute.Directory) <> FileAttribute.Directory Then
				ChkCnt += 1
			End If
			If Mid(InputData(3), 2, 2) <> ":\" Then
				ChkCnt += 1
			End If
			
			If ChkCnt > 0 Then 'バックアップフォルダ１・２が両方フォルダとして存在しない場合
				nRet = ZZ00_Com.com_showMessage("KN05E15", Me.hWnd, RetErrBtn)
				Return CHK_NG
			End If
			
		End If
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'レジストリ書き込み処理
	'変更された項目のレジストリ情報を更新する
	'システムデータベースのフォルダが変更された場合、ＭＤＢと画像データをコピーする
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'       新規作成    2001/09/16
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'--------------------------------------
	Private Function rgs_RgsWrite() As Short
		
		Dim nRet As Short '処理の戻り値
		Dim TgtFlg As Boolean
		Dim nIndex As Short
		Dim ParamValue As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		KeyNm(1) = "@PATH_SYSMDB" 'データベースのフォルダ
		KeyNm(2) = "@PATH_BACKUPAUTO1" 'バックアップフォルダ１
		KeyNm(3) = "@PATH_BACKUPAUTO2" 'バックアップフォルダ２
		KeyNm(4) = "@PATH_HOPSDATA" 'ＨＯＰＳデータ取込フォルダ
		KeyNm(5) = "@PATH_PRTFMT_DMLBL" '帳票－ＤＭラベル
		KeyNm(6) = "@PATH_PRTFMT_CSTLST" '帳票－お客様情報一覧
		KeyNm(7) = "@PATH_PRTFMT_CARLST" '帳票－車両情報一覧
		KeyNm(8) = "@PATH_PRTFMT_BSNMEM" '帳票－ご商談メモ
		KeyNm(9) = "@PATH_PRTFMT_RPREST" '帳票－修理見積書
		KeyNm(10) = "@PATH_PRTFMT_CALASR" '帳票－自賠責保険証
		KeyNm(11) = "@PATH_PRTFMT_CALTTL" '帳票－自賠責集計表
		KeyNm(12) = "@PATH_PRTFMT_RGTDOC" '帳票－登録書類
		KeyNm(13) = "@PATH_PRTFMT_BYQUIK" '帳票－部品用品クイック売上表
		KeyNm(14) = "@PATH_PRTFMT_UKBILL" '帳票－ご請求書
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		KeyNm(15) = "@PATH_PRTFMT_APEDIR" 'APE連携ファイル出力フォルダ
		'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
		KeyNm_AutoBackup = "AUTOBACKUP" '自動バックアップオプション（０：しない、１：する）
		'自動バックアップオプションボタンが変更された場合
		If ChgFlg_AutoBackup = CHG_ON Then
			
			If opt_AutoBackup(0).Value = True Then
				ParamValue = "1"
			Else
				ParamValue = "0"
			End If
			
			'レジストリ書き込み関数を呼び出し、レジストリを更新
			nRet = ZZ00_Com.Put_Key_Value(KeyNm_AutoBackup, ParamValue)
			If nRet <> PROC_OK Then
				Return PROC_NG
			End If
		End If
		
		'変更のあった項目に対してレジストリの更新を行う。
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			If ChgFlg(nIndex) = CHG_ON Then
				
				TgtFlg = True
				
				If nIndex = 2 Or nIndex = 3 Then
					If opt_AutoBackup(1).Value = True Then
						TgtFlg = False
					End If
				End If
				
				If TgtFlg = True Then
					'共通レジストリ書き込み関数を呼び出し、レジストリを更新
					nRet = ZZ00_Com.Put_Key_Value(KeyNm(nIndex), InputData(nIndex))
					
					If nRet <> PROC_OK Then
						Return PROC_NG
					End If
				End If
			End If
		Next
		
		'データベースのフォルダが変更された場合、ＭＤＢと画像ファイルのコピーを作成する
		If ChgFlg(1) = CHG_ON Then
			nRet = mak_CopyMDB()
			If nRet = PROC_OK Then
				Return PROC_OK
			Else
				Return nRet
			End If
		End If
	End Function

	'--------------------------------------
	'概要
	'入力フォルダ名編集
	'入力のパス名の最後に￥をつける
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'TargetPathNm       ,I,編集対象フォルダパス名
	'返り値             ,O,編集後フォルダパス名
	'履歴
	'       新規作成    2001/09/06
	'--------------------------------------
	Private Function set_PathNmEdit(ByRef TargetPathNm As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		If VB.Right(TargetPathNm, 1) <> "\" Then
			Return TargetPathNm & "\"
		Else
			Return TargetPathNm
		End If
		
	End Function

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
		
		Dim nCount As Short
		Dim nRet As Short
		Dim nIndex As Short
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'１項目でも変更があった場合、保存確認メッセージを呼び出す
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
			
			'変更フラグをクリアする
			ChgFlg_AutoBackup = CHG_OFF
			For nIndex = 1 To 14
				ChgFlg(nIndex) = CHG_OFF
			Next
			
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'システムＭＤＢコピー処理
	'HITOS.mdbと画像ファイルのコピーを作成する
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果(0:正常、1:異常、2：ＭＤＢファイルはコピーしない）
	'履歴
	'       新規作成    2001/09/22
	'--------------------------------------
	Private Function mak_CopyMDB() As Short
		
		Dim nRet As Short '処理結果
		Dim i As Integer '汎用カウンタ
		Dim cnt As Integer 'ループカウンタ
		Dim Cnt2 As Integer 'ループカウンタ
		
		Dim MDBExist As Boolean 'ＭＤＢ存在フラグ
		Dim ImageExist As Boolean 'imageフォルダ存在フラグ
		
		Dim bef_MDBFile As String = "" '変更前のＭＤＢファイル名
		Dim bef_ImagePath As String = "" '変更前の画像ファイルのパス
		
		Dim new_MDBFile As String = "" '変更前のＭＤＢファイル名
		Dim new_ImagePath As String = "" '変更後の画像ファイルのパス
		Dim ImgFileNm As String = "" '画像ファイル名
		Dim OrgImgFiles() As String '画像ファイル名リスト（コピー元）
		Dim ImgFiles() As String '画像ファイル名リスト（重複ファイルリスト）
		
		Dim ImgFileCnt As Integer '重複する画像ファイル数
		Dim OrgImgFileCnt As Integer 'コピー元画像ファイル数
		
		On Error Resume Next
		Err.Clear()
		
		'変数を初期化
		MDBExist = False
		ImageExist = False
		i = 0
		ImgFileCnt = 0
		
		'変更前／変更後のファイルのパス、ファイル名を変数に取得
		'2002/05/24 ↓変更 日立INS 松本 バグ修正
		If VB.Right(Bef_Data(1), 1) = "\" Then
			bef_MDBFile = Bef_Data(1) & "HITOS.MDB"
			bef_ImagePath = Bef_Data(1) & "image\"
		Else
			bef_MDBFile = Bef_Data(1) & "\HITOS.MDB"
			bef_ImagePath = Bef_Data(1) & "\image\"
		End If
		If VB.Right(InputData(1), 1) = "\" Then
			new_MDBFile = InputData(1) & "HITOS.MDB"
			new_ImagePath = InputData(1) & "image\"
		Else
			new_MDBFile = InputData(1) & "\HITOS.MDB"
			new_ImagePath = InputData(1) & "\image\"
		End If
		'2002/05/24 ↑変更 日立INS 松本 バグ修正
		
		'コピー元の画像ファイルのリストを取得する
		OrgImgFileCnt = 0
		ImgFileNm = Dir6(bef_ImagePath & "*.*", FileAttribute.Normal)
		Do While ImgFileNm <> ""
			'ファイル名を配列に取得する
			OrgImgFileCnt += 1
			ReDim Preserve OrgImgFiles(OrgImgFileCnt)
			OrgImgFiles(OrgImgFileCnt) = ImgFileNm
			ImgFileNm = Dir6()
		Loop
		
		'コピー先にＭＤＢファイルが存在するかを確認する
		If Len6(Dir6(new_MDBFile)) <> 0 Then
			'ＭＤＢファイル存在フラグを立てる
			MDBExist = True
		End If
		
		'コピー先にimageフォルダ存在するかを確認する
		If Len6(Dir6(new_ImagePath, FileAttribute.Directory)) <> 0 Then
			'イメージフォルダファイル存在フラグを立てる
			ImageExist = True
		End If
		
		'imageフォルダが存在する場合、コピー先に画像ファイルが存在するかを確認する
		If ImageExist = True Then
			ImgFileCnt = 0
			For cnt = 1 To OrgImgFileCnt
				
				'同名のファイルが存在するか確認
				If Len6(Dir6(new_ImagePath & OrgImgFiles(cnt), FileAttribute.Normal)) <> 0 Then
					'重複する画像ファイル数をカウントアップする
					ImgFileCnt += 1
					'配列のサイズを再定義し、ファイル名を取得する
					ReDim Preserve ImgFiles(ImgFileCnt)
					ImgFiles(ImgFileCnt) = OrgImgFiles(cnt)
				End If
			Next
		End If
		
		'新しいフォルダにＭＤＢファイル、もしくは画像ファイルが１つ以上存在する場合
		'上書き確認のメッセージを表示する
		
		If MDBExist = True Or ImageExist = True Then
			'(I)指定されたデータベースのフォルダには既にデータベースがあります。&既存のデータベースのコピーは行いません。(OK)
			nRet = ZZ00_Com.com_showMessage("KN05I22", Myhwnd, RetErrBtn)
			
			'システムデータベースのセッションを終了する（ＭＤＢファイルをコピーする間）
			SysDb.Close()
			SysDb = Nothing
			'システムデータベースのセッションを復帰する
			nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
			If nRet <> 0 Then
				'2002/05/24 ↓変更 日立INS 松本 バグ修正
				nRet = RestoreRegistory()
				'2002/05/24 ↑変更 日立INS 松本 バグ修正
				'システムデータベースのセッションを復帰する
				nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
				'2002/05/24 ↓変更 日立INS 松本 バグ修正
				If nRet <> 0 Then
					nRet = ZZ00_Com.com_showMessage("KN05E23", Me.hWnd, RetErrBtn)
				Else
					nRet = ZZ00_Com.com_showMessage("KN05E13", Me.hWnd, RetErrBtn, "データベースのフォルダ")
				End If
				'2002/05/24 ↑変更 日立INS 松本 バグ修正
				Return PROC_NG
			End If
			Exit Function
		End If
		
		'ＭＤＢファイルと画像ファイルのコピーを行う
		
		'2002/05/24 ↓削除 日立INS 松本 バグ修正
		'2002/05/24 ↑削除 日立INS 松本 バグ修正
		
		'コピー先にimageフォルダが存在しない場合、作成する
		'2002/05/24 ↓変更 日立INS 松本 バグ修正
		MkDir(new_ImagePath)
		If Err.Number <> 0 Then
			Return PROC_NG
		End If
		'2002/05/24 ↑変更 日立INS 松本 バグ修正
		
		'ＭＤＢファイルと画像ファイルを新しいフォルダにコピーする
		
		'システムデータベースのセッションを終了する（ＭＤＢファイルをコピーする間）
		SysDb.Close()
		SysDb = Nothing

		'ＭＤＢファイルをコピーする
		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass '元に戻すのは上位モジュールで行っている
		FileCopy(bef_MDBFile, new_MDBFile)
		If Err.Number <> 0 Then
			'2002/05/24 ↓削除 日立INS 松本 バグ修正
			'2002/05/24 ↑削除 日立INS 松本 バグ修正
			
			'システムデータベースのセッションを復帰する
			nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
			
			Return PROC_NG
		End If
		
		'システムデータベースのセッションを復帰する
		nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
		If nRet <> PROC_OK Or Err.Number <> 0 Then
			'2002/05/24 ↓削除 日立INS 松本 バグ修正
			'2002/05/24 ↑削除 日立INS 松本 バグ修正
			
			Return PROC_NG
		End If
		
		'イメージファイルをコピーする
		For cnt = 1 To OrgImgFileCnt
			Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass '元に戻すのは上位モジュールで行っている
			FileCopy(bef_ImagePath & OrgImgFiles(cnt), new_ImagePath & OrgImgFiles(cnt))
			If Err.Number <> 0 Then
				'2002/05/24 ↓削除 日立INS 松本 バグ修正
				'2002/05/24 ↑削除 日立INS 松本 バグ修正
				
				'システムデータベースのセッションを復帰する
				nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
				
				If cnt > 1 Then
					For Cnt2 = 1 To cnt - 1
						Kill(new_ImagePath & OrgImgFiles(cnt))
					Next
				End If
				If ImgFileCnt > 0 Then
					For Cnt2 = 1 To ImgFileCnt
						VB.Rename(new_ImagePath & ImgFiles(Cnt2) & "_BAK", new_ImagePath & ImgFiles(Cnt2))
					Next
				End If
				
				Return PROC_NG
			End If
		Next
		
		'2002/05/24 ↓削除 日立INS 松本 バグ修正
		'2002/05/24 ↑削除 日立INS 松本 バグ修正
		
		Return PROC_OK
		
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
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'-------------------------------------
	Private Sub PushDisplayItem()
		
		Dim nIndex As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			mDisplayItem(nIndex) = imtxt_Folder(nIndex).Text
		Next
		
		mDisplayItem(16) = opt_AutoBackup(0).Value
		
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
	'                   2009/02/02  Ver5.0 1.APE連携対応
	'-------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		Dim nIndex As Integer
		Dim ChangeFg As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		ChangeFg = True
		
		'******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
		For nIndex = 1 To 15
			'******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
			ChangeFg = ChangeFg And mDisplayItem(nIndex) = imtxt_Folder(nIndex).Text
		Next
		
		ChangeFg = ChangeFg And mDisplayItem(16) = opt_AutoBackup(0).Value
		
		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function

	'-------------------------------------
	'概要
	'   レジストリのデータをバックアップする
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   返り値          , O , 処理結果(0:正常,1:異常)
	'履歴
	'   2002/05/24  新規作成
	'-------------------------------------
	Public Function BackupRegistory() As Integer
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Integer
		Dim hKey As Integer
		Dim dwIndex As Integer
		Dim lpValueName As New VB6FixedString(1024)
		Dim lpcbValueName As Integer
		Dim lpData As New VB6FixedString(1024)
		Dim lpcbData As Integer
		
		BackupRegistory = 1
		
		'レジストリのバックアップデータを削除
		Erase6(BackupRegKey)
		Erase6(BackupRegData)
		
		'HITOS関連のレジストリキーをオープンする
		RetVal = RegOpenKeyEx(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS", 0%, KEY_READ, hKey)
		If RetVal <> ERROR_SUCCESS Or hKey = 0 Then
			Exit Function
		End If
		
		'キーとデータの列挙
		dwIndex = 0
		RetVal = 0
		Do
			lpValueName.Value = String6(Len6(lpValueName.Value), 0)
			lpData.Value = String6(Len6(lpData.Value), 0)
			lpcbValueName = Len6(lpValueName.Value)
			lpcbData = Len6(lpData.Value)
			
			RetVal = RegEnumValue(hKey, dwIndex, lpValueName.Value, lpcbValueName, 0%, 0%, lpData.Value, lpcbData)
			Select Case RetVal
				Case ERROR_SUCCESS
					
				Case ERROR_NO_MORE_ITEMS
					Exit Do
					
				Case Else
					Call RegCloseKey(hKey)
					Exit Function
			End Select
			
			ReDim Preserve BackupRegKey((dwIndex + 1))
			ReDim Preserve BackupRegData((dwIndex + 1))
			
			BackupRegKey(dwIndex + 1) = VB.Left(lpValueName.Value, InStr(1, lpValueName.Value, ControlChars.NullChar, CompareMethod.Binary) - 1)
			BackupRegData(dwIndex + 1) = VB.Left(lpData.Value, InStr(1, lpData.Value, ControlChars.NullChar, CompareMethod.Binary) - 1)
			
			dwIndex += 1
		Loop
		
		Call RegCloseKey(hKey)
		
		Return 0
		
	End Function

	'-------------------------------------
	'概要
	'   レジストリのデータをリストアする
	'担当者
	'   日立INS 松本
	'ﾊﾟﾗﾒｰﾀ
	'   返り値          , O , 処理結果(0:正常,1:異常)
	'履歴
	'   2002/05/24  新規作成
	'-------------------------------------
	Public Function RestoreRegistory() As Integer
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim cnt As Integer
		
		RestoreRegistory = 1
		
		'HITOS関連のレジストリキーをオープンする
		' MODIFIED tada
		For cnt = LBound6(BackupRegKey) + 1 To UBound6(BackupRegKey)
			RetVal = ZZ00_Com.Put_Key_Value(BackupRegKey(cnt), BackupRegData(cnt))
			If RetVal <> 0 Then
				Exit Function
			End If
		Next
		
		Return 0
		
	End Function

End Class
