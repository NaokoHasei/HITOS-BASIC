' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmIKO

	'--------------------------------------
	'概要
	'移行処理用：フォームモジュール
	'担当者
	'石田
	'履歴
	'  2001/8/21 新規作成
	'--------------------------------------

	Private Const MAX_PATH As Integer = 260
	Private Const BIF_RETURNONLYFSDIRS As Integer = &H1I
	'' // For finding a folder to start document searching
	Private Const BIF_DONTGOBELOWDOMAIN As Integer = &H2I
	'' // For starting the Find Computer
	Private Const BIF_STATUSTEXT As Integer = &H4I
	Private Const BIF_RETURNFSANCESTORS As Integer = &H8I
	Private Const BIF_EDITBOX As Integer = &H10I
	Private Const BIF_VALIDATE As Integer = &H20I
	'' // insist on valid result (or CANCEL)
	Private Const BIF_BROWSEFORCOMPUTER As Integer = &H1000I
	'' // Browsing for Computers.
	Private Const BIF_BROWSEFORPRINTER As Integer = &H2000I
	'' // Browsing for Printers
	Private Const BIF_BROWSEINCLUDEFILES As Integer = &H4000I
	'' // Browsing for Everything
	
	Private Const CSIDL_DESKTOP As Integer = &H0I
	Private Const CSIDL_PROGRAMS As Integer = &H2I
	Private Const CSIDL_CONTROLS As Integer = &H3I
	Private Const CSIDL_PRINTERS As Integer = &H4I
	Private Const CSIDL_PERSONAL As Integer = &H5I
	Private Const CSIDL_FAVORITES As Integer = &H6I
	Private Const CSIDL_STARTUP As Integer = &H7I
	Private Const CSIDL_RECENT As Integer = &H8I
	Private Const CSIDL_SENDTO As Integer = &H9I
	Private Const CSIDL_BITBUCKET As Integer = &HAI
	Private Const CSIDL_STARTMENU As Integer = &HBI
	Private Const CSIDL_DESKTOPDIRECTORY As Integer = &H10I
	Private Const CSIDL_DRIVES As Integer = &H11I
	Private Const CSIDL_NETWORK As Integer = &H12I
	Private Const CSIDL_NETHOOD As Integer = &H13I
	Private Const CSIDL_FONTS As Integer = &H14I
	Private Const CSIDL_TEMPLATES As Integer = &H15I
	
	'モジュール内部で使用するユーザー定義型
	Friend Structure BROWSEINFO
	
		Public hwndOwner As Integer
		Public pidlRoot As Integer
		Public pszDisplayName As String '' // Return display name of item selected.
		Public lpszTitle As String '' // text to go in the banner over the tree.
		Public ulFlags As Integer '' // Flags that control the return stuff
		Public lpfn As Integer
		Public lParam As Integer '' // extra info that's passed back in callbacks
		Public iImage As Integer '' // output var: where to return the Image index.
	End Structure

	'フォルダ指定ダイアログを表示するAPI関数
	Private Declare Function SHBrowseForFolder Lib "shell32.dll" (ByRef lpBrowseInfo As frmIKO.BROWSEINFO) As Integer
	
	'アイテム識別子のリストをシステムパスへ変換するAPI関数
	Private Declare Function SHGetPathFromIDList Lib "shell32.dll" (ByVal pidl As Integer, ByVal pszPath As String) As Integer
	
	'システムパスからアイテム識別子のリストへ変換するAPI関数
	Private Declare Function SHGetIDListFromPath Lib "shell32.dll" Alias "#162" (ByVal pszPath As String) As Integer
	
	'以下はモジュール内部で使用する変数
	Private mlngTarget As Integer
	'Private menumBrowsFlag As GENUMBROWSFOLDERFLAGS
	Private mstrTitle As String = ""
	Private mstrUseRoot As String = ""
	'Private menumRoot      As GENUMBROWSFOLDERCSIDL
	Private mbooUseRoot As Boolean
	Private mstrDisplay As String = ""
	'--------------------------------------
	'概要
	'フォームロード時の処理
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　　　　　　2001/08/31 新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim appPath As String = App6.Path 'カレントフォルダのパス
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim intRtn As Short 'リターンコード
		
		Dim strPrevInstance As String = "" '2重起動のメッセージ　11/17追加

		'フォームロード時のエラーファイルのフォルダをカレントパスに設定する。
		strErrPath = appPath
		Text2.Text = appPath
		
		'********** ↓11/17修正 **********
		
		'2重起動チェック
		If App6.PrevInstance = True Then
			
			strPrevInstance = "データ移行処理はすでに起動しています。"
			
			MsgBox6(strPrevInstance, MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, MsgTitle)
			
			'自アプリケーションの終了
			ApplicationExit6(): End

		End If
		
		'********** ↑11/17修正 **********
		
		'エラー処理
		If Err.Number <> 0 Then
			strErr = "重大なエラーが発生しました。アプリケーションを終了します。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			ApplicationExit6(): End
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'実行ボタン押下時の一連の処理
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Private Sub sscIkoRun_Click() Handles sscIkoRun.Click
		
		'エラーの初期化
		On Error Resume Next
		Err.Clear()
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim chkErr_com_dbStartSession As Short 'chkErr_com_dbStartSession関数のチェック
		Dim chkErr_iko_Mgdsinf As Short 'iko_Mgdsinf関数のチェック
		Dim chkErr_iko_Cststd As Short 'iko_Cststd関数のチェック
		Dim chkErr_iko_Cstpsn As Short 'iko_Cstpsn関数のチェック
		Dim chkErr_iko_Cstco As Short 'iko_Cstco関数のチェック
		Dim chkErr_iko_Cstmbr As Short 'iko_Cstmbr関数のチェック
		Dim chkErr_iko_Cnthst As Short 'iko_Cnthstのチェック
		Dim chkErr_iko_Gdsinf As Short 'iko_Gdsinf関数のチェック
		Dim chkErr_iko_Gdshst As Short 'iko_Gdshst関数のチェック
		
		'移行処理完了ファイル数の初期化
		intOkFileCnt = 0
		
		intFileCnt = 8
		
		'フォームのフォルダを参照するTextBoxにフォルダのパスがあるか確認する
		If Text1.Text = "" Then
			intRtn = MsgBox6("移行対象ＣＳＶファイルのあるフォルダを指定して下さい。", MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
			Exit Sub
		ElseIf Text2.Text = "" Then
			intRtn = MsgBox6("エラーファイルを格納するフォルダを指定して下さい｡", MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
			Exit Sub
		End If
		
		'移行処理を実行の確認
		intRtn = MsgBox6("移行処理を実行しますか？", MsgBoxStyle.Question + MsgBoxStyle.OkCancel, MsgTitle)
		If intRtn = MsgBoxResult.Cancel Then
			Exit Sub
		End If
		
		'10/31修正
		strCsvPath = Text1.Text
		strErrPath = Text2.Text
		
		'ＣＳＶファイルの存在確認
		strCsvMGDSINF = Dir6(strCsvPath & "\M-GDSINF.csv")
		strCsvCSTSTD = Dir6(strCsvPath & "\CSTSTD.csv")
		strCsvCSTPSN = Dir6(strCsvPath & "\CSTPSN.csv")
		strCsvCSTCO = Dir6(strCsvPath & "\CSTCO.csv")
		strCsvCSTMBR = Dir6(strCsvPath & "\CSTMBR.csv")
		strCsvCNTHST = Dir6(strCsvPath & "\CNTHST.csv")
		strCsvGDSINF = Dir6(strCsvPath & "\GDSINF.csv")
		strCsvGDSHST = Dir6(strCsvPath & "\GDSHST.csv")
		
		'フォルダに存在するファイル数の確認
		If strCsvMGDSINF = "" Then intFileCnt -= 1
		If strCsvCSTSTD = "" Then intFileCnt -= 1
		If strCsvCSTPSN = "" Then intFileCnt -= 1
		If strCsvCSTCO = "" Then intFileCnt -= 1
		If strCsvCSTMBR = "" Then intFileCnt -= 1
		If strCsvCNTHST = "" Then intFileCnt -= 1
		If strCsvGDSINF = "" Then intFileCnt -= 1
		If strCsvGDSHST = "" Then intFileCnt -= 1
		
		'処理するＣＳＶファイル数を表示
		Me.Label1(4).Caption = intFileCnt
		
		'ＣＳＶファイルがフォルダに存在しないとき。
		If intFileCnt = 0 Then
			intRtn = MsgBox6("指定のフォルダに移行対象のＣＳＶファイルがありません。", MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
			Exit Sub
		End If

		'ＤＢへのConnection開始
		chkErr_com_dbStartSession = com_dbStartSession(cnn)
		
		'**********↓ 11/17修正 **********
		
		If chkErr_com_dbStartSession = PESSIMISTIC Then
			
			'排他エラーなら処理を抜ける
			Exit Sub
			
		End If
		
		If chkErr_com_dbStartSession = FAILURE Then
			
			'異常終了なら処理を抜ける
			Exit Sub
			
		End If
		
		'処理状況に状態を表示
		Me.Label1(1).Caption = "移行処理中です。"
		
		'終了ボタン、参照ボタンの非活性
		Me.sscIkoEnd.Enabled = False
		Me.sscIkoCsv.Enabled = False
		Me.sscIkoErr.Enabled = False
		
		'**********↑ 11/17修正 **********

		'画面全体の非活性化
		Me.Enabled = False
		
		'各CSVファイルの移行処理の主関数を呼び出す
		chkErr_iko_Mgdsinf = iko_MGdsinf()
		chkErr_iko_Cststd = iko_Cststd()
		chkErr_iko_Cstpsn = iko_Cstpsn()
		chkErr_iko_Cstco = iko_Cstco()
		chkErr_iko_Cstmbr = iko_Cstmbr()
		chkErr_iko_Cnthst = iko_Cnthst()
		chkErr_iko_Gdsinf = iko_Gdsinf()
		chkErr_iko_Gdshst = iko_Gdshst()
		
		'終了メッセージ
		Me.Label1(1).Caption = "移行処理が終了しました。"
		intRtn = MsgBox6("移行処理が終了しました。", MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Information, MsgTitle)

		'Connectionオブジェクトのクローズと解放
		cnn.Close()
		cnn = Nothing
		
		'処理が終了
		ApplicationExit6(): End

		'エラー処理
		If Err.Number <> 0 Then
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Sub
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'ＣＳＶファイルのフォルダ選択
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Private Sub sscIkoCsv_Click() Handles sscIkoCsv.Click
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		Dim RET As Short
		Dim udtBrows As frmIKO.BROWSEINFO
		Dim StrPath As String = ""
		Dim lngResult As Integer
		Dim Log_Data As String = ""
		Dim trTitle As String = "移行データの入ったフォルダを選択してください。" 'ダイアログタイトルメッセージ
		
		'ダイアログタイトルに表示されるメッセージ
		
		'構造体の設定
		With udtBrows
			'ダイアログベースウィンドウ設定
			.hwndOwner = Me.hWnd
			'フラグ設定
			.ulFlags = 0 'menumBrowsFlag
			'ダイアログタイトル設定
			.lpszTitle = trTitle
			'バッファの作成
			StrPath = String6(MAX_PATH, ControlChars.NullChar)
			.pszDisplayName = StrPath
			'ルート設定
			If mbooUseRoot Then
				If mstrUseRoot <> "" Then
					'アイテム識別子のリストIDを取得
					.pidlRoot = SHGetIDListFromPath(mstrUseRoot)
				End If
			Else
				.pidlRoot = 0 'menumRoot
			End If
		End With

		'ダイアログ表示
		lngResult = SHBrowseForFolder(udtBrows)
		strCsvPath = ""
		mstrDisplay = ""
		
		If lngResult <> 0 Then
			'システムパスを取得
			Call SHGetPathFromIDList(lngResult, StrPath)
			strCsvPath = VB.Left(StrPath, InStr(1, StrPath, ControlChars.NullChar) - 1)
		End If
		
		If strCsvPath = "" Then
			'intRtn = MsgBox("ＣＳＶファイルの入ったフォルダを選択して下さい。", vbOKOnly Or vbExclamation, MsgTitle)
		Else
			Text1.Text = strCsvPath
		End If
		
		'"\"マークが表示されるときは"\"マークを省く
		If VB.Right(strCsvPath, 1) = "\" Then
			strCsvPath = VB.Left(strCsvPath, Len6(strCsvPath) - 1)
			Text1.Text = strCsvPath
		End If

		'エラー処理
		If Err.Number <> 0 Then
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Sub
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'終了ボタン押下時の処理
	'担当者
	'石田
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	
	Private Sub sscIkoEnd_Click() Handles sscIkoEnd.Click
		
		'エラーの初期化
		On Error Resume Next
		Err.Clear()
		
		Dim intRtn As Short = MsgBox6("移行処理を終了します。よろしいですか？", MsgBoxStyle.OkCancel Or MsgBoxStyle.Question, MsgTitle) 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		
		If intRtn = MsgBoxResult.Cancel Then
			Exit Sub
		Else
			'移行処理の終了
			ApplicationExit6(): End
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Sub
		End If
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'エラーファイルフォルダ選択
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　　　　　　2001/08/21 新規作成
	'--------------------------------------
	Private Sub sscIkoErr_Click() Handles sscIkoErr.Click
		
		'エラーの初期化
		Err.Clear()
		On Error Resume Next
		
		Dim intRtn As Short 'リターンコード
		Dim strErr As String = "" 'システムエラーのメッセージ内容
		Dim RET As Short
		Dim udtBrows As frmIKO.BROWSEINFO
		Dim StrPath As String = ""
		Dim lngResult As Integer
		Dim Log_Data As String = ""
		Dim trTitle As String = "エラーファイルを出力するフォルダを選択してください。"
		Dim strBufPath As String = "" '選択されたフォルダのパスを一時的に格納

		'構造体の設定
		With udtBrows
			'ダイアログベースウィンドウ設定
			.hwndOwner = Me.hWnd
			'フラグ設定
			.ulFlags = 0 'menumBrowsFlag
			'ダイアログタイトル設定
			.lpszTitle = trTitle
			'バッファの作成
			StrPath = String6(MAX_PATH, ControlChars.NullChar)
			.pszDisplayName = StrPath
			'ルート設定
			If mbooUseRoot Then
				If mstrUseRoot <> "" Then
					'アイテム識別子のリストIDを取得
					.pidlRoot = SHGetIDListFromPath(mstrUseRoot)
				End If
			Else
				.pidlRoot = 0 'menumRoot
			End If
		End With
		
		'ダイアログ表示
		lngResult = SHBrowseForFolder(udtBrows)
		'strErrPath = ""
		mstrDisplay = ""
		
		If lngResult <> 0 Then
			'システムパスを取得
			Call SHGetPathFromIDList(lngResult, StrPath)
			strErrPath = VB.Left(StrPath, InStr(1, StrPath, ControlChars.NullChar) - 1)
		End If
		
		If strErrPath = "" Then
			intRtn = MsgBox6("エラー出力先のフォルダを選択して下さい。", MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Exclamation, MsgTitle)
		Else
			Text2.Text = strErrPath
		End If
		
		'"\"マークが表示されるときは"\"マークを省く
		If VB.Right(strErrPath, 1) = "\" Then
			strErrPath = VB.Left(strErrPath, Len6(strErrPath) - 1)
			Text2.Text = strErrPath
		End If
		
		'エラー処理
		If Err.Number <> 0 Then
			strErr = "重大なエラーが発生しました。" & ControlChars.Cr & "エラーコード：" & Err.Number & ControlChars.Cr & "エラー内容：" & Err.Description
			intRtn = MsgBox6(strErr, MsgBoxStyle.DefaultButton1 Or MsgBoxStyle.Critical, MsgTitle)
			Exit Sub
		End If

		Err.Clear()
		
	End Sub

End Class
