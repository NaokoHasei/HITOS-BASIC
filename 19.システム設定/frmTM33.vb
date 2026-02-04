' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmTM33

	'--------------------------------------
	'概要
	'TM33 APE連携ファイル出力
	'APE連携ファイルを出力する。
	'担当者
	'持田真哉
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	
	' UPGRADE_INFO (#0501): The 'LastMakeFileNm' member isn't used anywhere in current application.
	Public LastMakeFileNm As String = "" '最後に作成したバックアップファイル名
	' UPGRADE_INFO (#0501): The 'LastMakeFileDt' member isn't used anywhere in current application.
	Public LastMakeFileDt As String = "" '最後に作成したバックアップファイルの作成日時
	
	Public RetErrBtn As Short
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	Public imdat As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
	Public btn_AplMenu As New System.Collections.ObjectModel.Collection(Of AxThreed.AxSSCommand)

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2002/02/02
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short '処理の戻り値
		' UPGRADE_INFO (#0501): The 'i' member isn't used anywhere in current application.
		Dim i As Short '汎用カウンタ
		Dim Param_Value As String = "" '汎用変数
		Dim date_ape_out_from As String = "" '前回出力対象日FROM
		Dim date_ape_out_to As String = "" '前回出力対象日TO
		
		On Error Resume Next
		Err.Clear()
        Me.imdat.Add(imdat_000)
        Me.imdat.Add(imdat_001)

		Dim arrayC As AxThreed.AxSSCommand() = {btn_AplMenu_000, btn_AplMenu_001, btn_AplMenu_002, btn_AplMenu_003, btn_AplMenu_004, _
		btn_AplMenu_005, btn_AplMenu_006, btn_AplMenu_007}
		For Each cmd As AxThreed.AxSSCommand In arrayC
			btn_AplMenu.Add(cmd)
		Next

		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "TM33" '業務ＩＤ取得
		
		' Picture取得
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_getPicture"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' メニューボタン初期化
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM33", MenuOffset)
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initMenuBtn"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		' コマンドボタン初期化
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btn_Proc, 501, "APE連携ファイルを出力します。") '実行ボタン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initSSCommand"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'ファイル名テキストボックスの入力規制設定
		With imtxt_FilePath
            .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
			.MaxLength = 255
			.Format = "ＺH"
            .ImeMode = Windows.Forms.ImeMode.NoControl
            ' $TODO: .Key.Clear = ""
            ' $TODO: .Key.DropDown = ""
		End With
		
		'前回使用したバックアップファイル名を、レジストリより取得して画面へ表示
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Get_Key_Value("DATE_APE_OUT_FROM")'. Consider using the GetDefaultMember6 helper method.
		date_ape_out_from = ZZ00_Com.Get_Key_Value("DATE_APE_OUT_FROM")
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Get_Key_Value("DATE_APE_OUT_TO")'. Consider using the GetDefaultMember6 helper method.
		date_ape_out_to = ZZ00_Com.Get_Key_Value("DATE_APE_OUT_TO")
		
		'前回出力対象日FROMを設定する
		If Len6(date_ape_out_from) = 0 Then
			imdat(0).Value = "" '取得に失敗した場合は空白を表示する（エラーにしない）
		Else
			imdat(0).Value = CDate6(VB.Left(date_ape_out_from, 4) & "/" & Mid(date_ape_out_from, 5, 2) & "/" & VB.Right(date_ape_out_from, 2))
		End If
		
		'前回出力対象日TOを設定する
		If Len6(date_ape_out_to) = 0 Then
			imdat(1).Value = "" '取得に失敗した場合は空白を表示する（エラーにしない）
		Else
			imdat(1).Value = CDate6(VB.Left(date_ape_out_to, 4) & "/" & Mid(date_ape_out_to, 5, 2) & "/" & VB.Right(date_ape_out_to, 2))
		End If
		
		'システムＭＤＢのパス名を、レジストリより取得
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Get_Key_Value("PATH_SYSMDB")'. Consider using the GetDefaultMember6 helper method.
		Param_Value = ZZ00_Com.Get_Key_Value("PATH_SYSMDB")
		
		If Len6(Param_Value) = 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.Get_Key_Value"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W24", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			NextScreenId = "KN01"
			Exit Sub
		End If
		
		'フロッピーディスクドライブ名を取得し、グローバル変数に設定
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_RegCheck(SysDb)'. Consider using the GetDefaultMember6 helper method.
		If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
			btn_AplMenu(2).Enabled = True
			btn_AplMenu(3).Enabled = True
			btn_AplMenu(4).Enabled = True
			btn_AplMenu(5).Enabled = True
			btn_AplMenu(6).Enabled = True
			btn_AplMenu(7).Enabled = True
		End If
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(2).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(3).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(4).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(5).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(6).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(7).Tag'. Consider using the GetDefaultMember6 helper method.
		If btn_AplMenu(7).Tag = MyId Then btn_AplMenu(7).Enabled = False
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード時
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		' UPGRADE_INFO (#0311): Next statement was commented out because it would be invalid in VB.NET.
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/08/21
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM33", Index, NextScreenId)'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM33", Index, NextScreenId)
		
		If nRet <> SUCCESS Then
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		If Index > 1 Then '左右ボタン以外がクリックされた場合
			'アンロード処理を呼び出す
			' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
			Unload6(Me)
		Else '左右ボタンがクリックされた場合
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.MenuBtnIndex'. Consider using the GetDefaultMember6 helper method.
			MenuOffset = ZZ00_Com.MenuBtnIndex
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_RegCheck(SysDb)'. Consider using the GetDefaultMember6 helper method.
			If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
				btn_AplMenu(2).Enabled = True
				btn_AplMenu(3).Enabled = True
				btn_AplMenu(4).Enabled = True
				btn_AplMenu(5).Enabled = True
				btn_AplMenu(6).Enabled = True
				btn_AplMenu(7).Enabled = True
			End If
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(2).Tag'. Consider using the GetDefaultMember6 helper method.
			If btn_AplMenu(2).Tag = MyId Then btn_AplMenu(2).Enabled = False
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(3).Tag'. Consider using the GetDefaultMember6 helper method.
			If btn_AplMenu(3).Tag = MyId Then btn_AplMenu(3).Enabled = False
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(4).Tag'. Consider using the GetDefaultMember6 helper method.
			If btn_AplMenu(4).Tag = MyId Then btn_AplMenu(4).Enabled = False
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(5).Tag'. Consider using the GetDefaultMember6 helper method.
			If btn_AplMenu(5).Tag = MyId Then btn_AplMenu(5).Enabled = False
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(6).Tag'. Consider using the GetDefaultMember6 helper method.
			If btn_AplMenu(6).Tag = MyId Then btn_AplMenu(6).Enabled = False
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'btn_AplMenu(7).Tag'. Consider using the GetDefaultMember6 helper method.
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
	'       新規作成    2001/08/21
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		On Error Resume Next
		Err.Clear()
		
		'遷移先画面ＩＤのグローバル変数に、メインメニュー画面をセット
		NextScreenId = "KN01"
		
		'アンロード処理を呼び出す
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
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
	'       新規作成    2001/08/21
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		Dim nRet As Short '処理の戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'共通ハードコピー関数を呼び出す。エラー処理は共通関数内。
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_prtScreenImage'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.com_prtScreenImage
		
	End Sub

	'--------------------------------------
	'概要
	'実行ボタンクリック処理
	'ローカルドライブが選択された場合-ファイルパスのチェックを行い、バックアップを実行する。
	'フロッピーディスクが選択された場合-ファイル分割処理後、バックアップを実行する。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	Private Sub btn_Proc_Click() Handles btn_Proc.Click
		
		Dim nRet As Short
		' UPGRADE_INFO (#0501): The 'i' member isn't used anywhere in current application.
		Dim i As Integer
		' UPGRADE_INFO (#0501): The 'ErrFlg' member isn't used anywhere in current application.
		Dim ErrFlg As Boolean
		' UPGRADE_INFO (#0501): The 'cnt' member isn't used anywhere in current application.
		Dim cnt As Integer
		' UPGRADE_INFO (#0501): The 'DirChk' member isn't used anywhere in current application.
		Dim DirChk As String = ""
		' UPGRADE_INFO (#0501): The 'ChkFlg' member isn't used anywhere in current application.
		Dim ChkFlg As Boolean
		
		Dim sFileName As String = "" '出力ファイル名称(フルパス)
		Dim tmpFileName As String = "" '出力ファイル名称(作業用)

		' UPGRADE_INFO (#0501): The 'FilePath' member isn't used anywhere in current application.
		Dim FilePath As String = "" '汎用ファイルパス
		' UPGRADE_INFO (#0501): The 'FileName' member isn't used anywhere in current application.
		Dim FileName As String = "" '汎用ファイル名
		
		Dim RetBtn As Short 'ボタン
		
		On Error Resume Next
		Err.Clear()

		'マウスポインタを砂時計にする
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		DoEvents6()
		'フォームを使用不可にする
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		Me.Enabled = False
		
		'入力チェックを行う
		nRet = chk_Input(sFileName)
		If nRet = FAILURE Then
			' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
			With Me
				.Enabled = True
				.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
				.SetFocus()
			End With
			Unload6(frmMsgBK)
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'データを取得し、ファイルに出力する
		tmpFileName = sFileName & ".tmp"
		nRet = csv_Output(tmpFileName)
		If nRet = FAILURE Then
			' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
			With Me
				.Enabled = True
				.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
				.SetFocus()
			End With
			Unload6(frmMsgBK)
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'テンポラリーファイルを出力ファイルに変更
		nRet = chgTmpToAPEFile(tmpFileName, sFileName)
		If nRet = FAILURE Then
			Unload6(frmMsgBK)
			' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
			With Me
				.Enabled = True
				.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
				.SetFocus()
			End With
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'今回の情報をレジストリに保存する
		nRet = regOutputDate()
		If nRet = FAILURE Then
			Unload6(frmMsgBK)
			' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
			With Me
				.Enabled = True
				.MousePointer = VBRUN.MousePointerConstants.vbDefault 'マウスポインタをデフォルトに戻す
				.SetFocus()
			End With
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'フォームを使用可にする
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		Me.Enabled = True
		
		'マウスポインタをデフォルトに戻す
		' UPGRADE_INFO (#0181): Reference to default form instance 'frmTM33' was converted to Me keyword.
		Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		'完了通知
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("TM33I07", Myhwnd, RetBtn)'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.com_showMessage("TM33I07", Myhwnd, RetBtn)
		If RetBtn = MsgBoxResult.Yes Then
			Call Shell("explorer.exe " & Mid(sFileName, 1, InStrRev(sFileName, "\")), AppWinStyle.NormalFocus)
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'入力チェック処理
	'入力ファイル名称、入力日付のチェックを行う。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sNewFilePath       ,O,出力先ファイル名称
	'返り値             ,O,処理結果（0:チェックＯＫ、1:チェックＮＧ）
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	Private Function chk_Input(ByRef sNewFileName As String) As Short
		
		Dim nRet As Short '処理結果
		Dim nMsgFlg As Short 'エラーメッセージフラグ
		Dim sErrMsgId As String = "" 'エラーメッセージＩＤ
		' UPGRADE_INFO (#0501): The 'sNewDirpath' member isn't used anywhere in current application.
		Dim sNewDirpath As String = "" '作業用
		
		Dim sAPEDirPath As String = "" 'APEファイル連携出力先パス
		Dim sFileName As String = "" 'ファイル名称
		
		On Error Resume Next
		Err.Clear()
		
		nMsgFlg = 0
		
		'未入力チェック
		If Len6(imtxt_FilePath.Text) < 1 Then
			nMsgFlg = 1
		End If
		
		'入力日付のチェック
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'imdat(0).Value'. Consider using the GetDefaultMember6 helper method.
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'imdat(1).Value'. Consider using the GetDefaultMember6 helper method.
		If nMsgFlg = 0 And (Len6(Format6(imdat(0).Value, "YYYYMMDD")) < 1 Or Len6(Format6(imdat(1).Value, "YYYYMMDD")) < 1) Then
			nMsgFlg = 2
		End If
		
		'入力ファイル名称のチェック
		nRet = chkFileName(ByVal6(imtxt_FilePath.Text))
		If nRet = FAILURE Then
			nMsgFlg = 4
		End If
		
		'レジストリから出力先パス名称を取得する
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Get_Key_Value("PATH_PRTFMT_APEDIR")'. Consider using the GetDefaultMember6 helper method.
		sAPEDirPath = ZZ00_Com.Get_Key_Value("PATH_PRTFMT_APEDIR")
		If nMsgFlg = 0 And Len6(sAPEDirPath) < 1 Then
			nMsgFlg = 6
		End If
		
		'ファイル名称を設定する(.csvの有無を確認する。)
		If StrComp(".CSV", StrConv6(VB.Right(imtxt_FilePath.Text, 4), VBA.VbStrConv.vbUpperCase), CompareMethod.Text) <> 0 Then
			sFileName = imtxt_FilePath.Text & ".csv"
		Else
			sFileName = imtxt_FilePath.Text
		End If
		
		'出力先パスを設定する
		If nMsgFlg = 0 Then
			If VB.Right(sAPEDirPath, 1) = "\" Then
				sNewFileName = sAPEDirPath & sFileName
			Else
				sNewFileName = sAPEDirPath & "\" & sFileName
			End If
		End If
		
		'入力のパス・ファイル名の妥当性チェック
		If nMsgFlg = 0 Then
			If (Len6(Dir6(sNewFileName, FileAttribute.Normal)) > 0) Then
				'入力の値がディレクトリまたはファイルとして存在する場合
				nRet = GetAttr(sNewFileName)
				'入力の値がファイルの場合、上書き確認
				If (nRet And FileAttribute.Directory) = FileAttribute.Normal Then
					nMsgFlg = 5
				End If
			End If
		End If
		
		'エラーメッセージの設定
		Select Case nMsgFlg
			Case 1
				sErrMsgId = "TM33E01"
			Case 2
				sErrMsgId = "TM33E02"
			Case 4
				sErrMsgId = "TM33E04"
			Case 5
				sErrMsgId = "TM33E05"
			Case 6
				sErrMsgId = "TM33E06"
		End Select
		
		'エラーメッセージの出力と戻り値の設定
		If nMsgFlg <> 0 Then
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage(sErrMsgId, Myhwnd, RetErrBtn)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage(sErrMsgId, Myhwnd, RetErrBtn)
			If RetErrBtn <> MsgBoxResult.Ok Or nMsgFlg <> 5 Then
				Return FAILURE
			End If
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'CSVファイル出力
	'データを検索し、ファイルを出力する。
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'sNewFilePath       ,O,出力先ファイル名称
	'返り値             ,O,処理結果 SUCCESS 成功、FAILURE 失敗
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'tmpFileName' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Private Function csv_Output(ByRef tmpFileName As String) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim nRet As Short '処理結果
		Dim SQLCommand As String = createSQLCommand() 'SQL文
		Dim RecSet As ADODB.RecordSet 'レコードセット
		Dim fp As Short 'ファイルポインタ
		Dim sCsvRecord As String = "" 'CSV形式レコード
		
		'戻り値の設定
		csv_Output = FAILURE
		
		'SQL生成
		
		'レコード取得
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, "", RecSet)'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, SQLCommand, "", RecSet)
		
		'エラー処理
		If nRet > 1 Then
            'その他エラー
            ' TODO: Description.Setにアクセスできない⇒ToString
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, "TM33", "csv_Output", "APE情報取得エラー 戻り値=" & CStr(nRet), New String() {SysDb.Errors(0).Description})
			RecSet = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
			'レコード0件チェック
		ElseIf nRet = 1 Then
			Call ZZ00_Com.com_showMessage("TM33E03", Myhwnd, RetErrBtn)
			RecSet = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		'ファイルオープン
		fp = FreeFile6()
		FileOpen6(fp, tmpFileName, OpenMode.Output, OpenAccess.Default, OpenShare.Default, -1)
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("TM33E04", Myhwnd, RetErrBtn, "TM33", "csv_Output", "APE連携ファイル作成エラー 戻り値=" & CStr(Err.Number), Err.Description)
			RecSet = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
		End If
		
		'ファイル出力
		With RecSet
			.MoveFirst() '----- レコード初期位置に移動
			Do While .EOF = False '----- 全レコード出力
				nRet = getCsvRecord(sCsvRecord, RecSet)
				'その他エラー
				If nRet = FAILURE Then
					Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, "TM33", "csv_Output", "APE連携ファイル作成エラー 戻り値=" & CStr(nRet), Err.Description)
					.Close() '----- レコードセットクローズ
					RecSet = Nothing '----- レコードセット開放
					FileClose6(fp) '----- ファイルクローズ
					Exit Function '----- 処理終了
				End If
				'ファイル書き込み
				FilePrintLine6(fp, sCsvRecord)
				'レコード移動
				.MoveNext()
				'エラーチェック
				If Err.Number <> 0 Then
					Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, "TM33", "csv_Output", "APE連携ファイル作成エラー 戻り値=" & CStr(Err.Number), Err.Description)
					.Close() '----- レコードセットクローズ
					RecSet = Nothing '----- レコードセット開放
					FileClose6(fp) '----- ファイルクローズ
					Exit Function '----- 処理終了
				End If
			Loop
			.Close()
		End With
		
		'ファイルクローズ
		FileClose6(fp)
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, "TM33", "csv_Output", "APE連携ファイル作成エラー 戻り値=" & CStr(Err.Number), Err.Description)
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'SQLコマンド生成
	'APE連携ファイル出力用SQLを生成する
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値             ,O,SQLコマンド
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	Private Function createSQLCommand() As String
		On Error Resume Next
		Err.Clear()
		
		Dim SQLCommand As String = "" 'SQLコマンド
		
		SQLCommand &= "SELECT "
		SQLCommand &= "    TTB_WRRID.gds_asrid    , "
		SQLCommand &= "    TTB_CSTSTD.cst_fstname1, "
		SQLCommand &= "    TTB_CSTSTD.cst_lstname1, "
		SQLCommand &= "    TTB_CSTSTD.cst_fstname2, "
		SQLCommand &= "    TTB_CSTSTD.cst_lstname2, "
		SQLCommand &= "    TTB_GDSINF.gds_model   , "
		SQLCommand &= "    TTB_GDSINF.gds_type    , "
		SQLCommand &= "    TTB_GDSINF.gds_clr     , "
		SQLCommand &= "    TTB_GDSINF.gds_year    , "
		SQLCommand &= "    TTB_GDSINF.hm_model    , "
		SQLCommand &= "    TTB_GDSINF.hm_type     , "
		SQLCommand &= "    TTB_GDSINF.gds_frmhed  , "
		SQLCommand &= "    TTB_GDSINF.gds_frmno   , "
		SQLCommand &= "    TTB_GDSINF.gds_enghed  , "
		SQLCommand &= "    TTB_GDSINF.gds_engno   , "
		SQLCommand &= "    TTB_WRRID.gds_selldate   "
		SQLCommand &= "FROM "
		SQLCommand &= "   (TTB_WRRID "
		SQLCommand &= "    INNER JOIN TTB_CSTSTD "
		SQLCommand &= "        ON TTB_WRRID.cst_cd     = TTB_CSTSTD.cst_cd) "
		SQLCommand &= "    INNER JOIN TTB_GDSINF "
		SQLCommand &= "        ON TTB_WRRID.gds_frmno  = TTB_GDSINF.gds_frmno  AND "
		SQLCommand &= "           TTB_WRRID.gds_frmhed = TTB_GDSINF.gds_frmhed AND "
		SQLCommand &= "           TTB_WRRID.cst_cd     = TTB_GDSINF.cst_cd "
		SQLCommand &= "WHERE "
		SQLCommand &= "    TTB_WRRID.gds_selldate Is Not Null AND "
		SQLCommand &= "    TTB_WRRID.del_flg      = 0 AND "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'imdat(0).Value'. Consider using the GetDefaultMember6 helper method.
		SQLCommand = SQLCommand & "    TTB_WRRID.gds_selldate >= #" & Format6(imdat(0).Value, "YYYY/MM/DD") & "# AND "
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'imdat(1).Value'. Consider using the GetDefaultMember6 helper method.
		SQLCommand = SQLCommand & "    TTB_WRRID.gds_selldate <= #" & Format6(imdat(1).Value, "YYYY/MM/DD") & "# AND "
		SQLCommand &= "    TTB_CSTSTD.del_flg     = 0 AND "
		SQLCommand &= "    TTB_GDSINF.del_flg     = 0"
		
		Return SQLCommand
		
	End Function

	'--------------------------------------
	'概要
	'出力レコード作成
	'APE連携ファイル出力用レコードを作成する
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'sCsvRecord         ,O,CSV形式文字列
	'RecSet             ,I,レコードセット
	'返り値             ,O,SUCCESS 成功、 FAILURE 失敗
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'RecSet' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Private Function getCsvRecord(ByRef sCsvRecord As String, ByRef RecSet As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		'戻り値設定
		getCsvRecord = FAILURE
		
		'出力設定
		sCsvRecord = ""
		
		'データ取得
		With RecSet
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_asrid").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("cst_fstname1").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("cst_lstname1").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("cst_fstname2").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("cst_lstname2").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_model").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_type").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_clr").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_year").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("hm_model").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("hm_type").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_frmhed").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_frmno").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_enghed").Value) & ","
			sCsvRecord = sCsvRecord & NullChang(.Fields("gds_engno").Value) & ","
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol '.Fields("gds_selldate").Value'. Consider using the GetDefaultMember6 helper method.
			sCsvRecord = sCsvRecord & Format6(.Fields("gds_selldate").Value, "YYYY/MM/DD")
		End With
		
		'エラー判定
		If Err.Number = 0 Then
			Return SUCCESS
		End If
		
	End Function

	'--------------------------------------
	'概要
	'ファイル確定処理
	'テンポラリーファイルをAPE連携ファイルに変更する
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'sTmpFileName       ,I,テンポラリーファイル名称
	'sAPEFileName       ,I,APE連携ファイル名称
	'返り値             ,O,SUCCESS 成功、 FAILURE 失敗
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	Private Function chgTmpToAPEFile(ByVal sTmpFileName As String, ByVal sAPEFileName As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim nRet As Short = Len6(Dir6((sAPEFileName))) '処理結果
		Dim existFile As Boolean = True '上書きの場合True
		
		'戻り値設定
		chgTmpToAPEFile = FAILURE

		'既存APEファイルチェック
		
		'ファイルが存在しない場合のエラークリア
		If nRet = 0 Then
			existFile = False
		End If
		
		'既存APEファイルを退避
		If existFile Then
			VB.Rename(sAPEFileName, sAPEFileName & ".BK")
		End If
		
		'テンポラリーファイルの名称を変更
		VB.Rename(sTmpFileName, sAPEFileName)
		
		'退避APEファイルを削除
		If existFile Then
			Kill(sAPEFileName & ".BK")
		End If
		
		'エラーチェック
		If Err.Number <> 0 Then
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "chgTmpToAPEFile", CStr(Err.Number), Err.Description)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "chgTmpToAPEFile", CStr(Err.Number), Err.Description)
			Exit Function
		End If
		
		'戻り値設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'出力対象年月日レジストリ登録
	'出力対象年月日From/Toをレジストリに登録する
	'担当者
	'持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値             ,O,SUCCESS 成功、 FAILURE 失敗
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	Private Function regOutputDate() As Short
		On Error Resume Next
		Err.Clear()
		
		Dim nRet As Short '処理結果
		Dim sTmpDate As String = Format6(imdat(0).Value, "YYYYMMDD") '処理用作業文字列
		
		'戻り値設定
		regOutputDate = FAILURE
		
		'出力対象年月日Fromをレジストリ登録
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Put_Key_Value("DATE_APE_OUT_FROM", sTmpDate)'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.Put_Key_Value("DATE_APE_OUT_FROM", sTmpDate)
		'エラーチェック
		If nRet <> SUCCESS Then
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "regOutputDate", CStr(Err.Number), Err.Description)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "regOutputDate", CStr(Err.Number), Err.Description)
			Exit Function
		End If
		
		'出力対象年月日Toをレジストリ登録
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'imdat(1).Value'. Consider using the GetDefaultMember6 helper method.
		sTmpDate = Format6(imdat(1).Value, "YYYYMMDD")
		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.Put_Key_Value("DATE_APE_OUT_TO", sTmpDate)'. Consider using the GetDefaultMember6 helper method.
		nRet = ZZ00_Com.Put_Key_Value("DATE_APE_OUT_TO", sTmpDate)
		'エラーチェック
		If nRet <> SUCCESS Then
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "regOutputDate", CStr(Err.Number), Err.Description)'. Consider using the GetDefaultMember6 helper method.
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, "regOutputDate", CStr(Err.Number), Err.Description)
			Exit Function
		End If
		
		'戻り値設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'ファイル名称妥当性チェック処理
	'ファイル名称に使用不可能文字列が入っていないかチェックする。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sFileName          ,I,チェック対象ファイル名称
	'返り値             ,O,処理結果（SUCCESS : OK、FAILURE : NG）
	'履歴
	'       新規作成    2009/02/02
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'sFileName' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Private Function chkFileName(ByRef sFileName As String) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim sErrChar As String = "\ / : * ? "" < > |" '禁則文字列
		Dim errChar() As String '禁則文字
		Dim indx As Short 'カウンター
		
		'戻り値設定
		chkFileName = FAILURE
		
		'禁則文字定義
		errChar = Split6(sErrChar, " ")
		
		'文字列検索
		For indx = LBound6(errChar) To UBound6(errChar)
			If InStr(sFileName, errChar(indx)) > 0 Then
				Exit Function
			End If
		Next
		
		'戻り値設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'引数にvbNullString文字をいれて返却する
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'sFields        , O ,         Field
	'返り値
	'履歴
	'           新規作成           2001/08/23
	'--------------------------------------
	' UPGRADE_INFO (#0551): The 'sFields' parameter is neither assigned in current method nor is passed to methods that modify it. Consider changing its declaration using the ByVal keyword.
	Private Function NullChang(ByRef sFields As Object) As String

		'-エラーオブジェクトの初期化-
		On Error Resume Next
		Err.Clear()

		' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'sFields.Value'. Consider using the GetDefaultMember6 helper method.
		If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields)) Then
			Return String.Empty
		Else
			' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'sFields.Value'. Consider using the GetDefaultMember6 helper method.
			Return CStr(sFields)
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
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			'遷移先にメインメニュー画面をセットする
			NextScreenId = "KN01"
			
		End If
		
	End Sub

	Private Sub btn_AplMenu_000_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_000.ClickEvent
		Call btn_AplMenu_Click(0)
	End Sub
	Private Sub btn_AplMenu_001_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_001.ClickEvent
		Call btn_AplMenu_Click(1)
	End Sub
	Private Sub btn_AplMenu_002_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_002.ClickEvent
		Call btn_AplMenu_Click(2)
	End Sub
	Private Sub btn_AplMenu_003_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_003.ClickEvent
		Call btn_AplMenu_Click(3)
	End Sub
	Private Sub btn_AplMenu_004_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_004.ClickEvent
		Call btn_AplMenu_Click(4)
	End Sub
	Private Sub btn_AplMenu_005_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_005.ClickEvent
		Call btn_AplMenu_Click(5)
	End Sub
	Private Sub btn_AplMenu_006_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_006.ClickEvent
		Call btn_AplMenu_Click(6)
	End Sub
	Private Sub btn_AplMenu_007_ClickEvent(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_AplMenu_007.ClickEvent
		Call btn_AplMenu_Click(7)
	End Sub

End Class
