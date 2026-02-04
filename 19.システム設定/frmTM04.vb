' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmTM04

	'--------------------------------------
	'概要
	'TM04 新商品情報取込処理
	'新商品情報ファイルを読み込み、商品情報マスタ・自店カテゴリマスタテーブルに登録する。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/09/17
	'--------------------------------------
	
	Public RetErrBtn As Short 'メッセージボックスで押下されたボタン
	Public Myhwnd As Integer 'ウインドウハンドル
	Public MyId As String = "" '業務ＩＤ
	Public ErrMod As String = "" 'エラー発生関数名
	Public ErrNum As String = "" 'エラーナンバー
	Public ErrDes As String = "" 'エラーメッセージ
	
	Public objRecSet1 As ADODB.RecordSet '商品情報マスタ用レコードセット
	Public objRecSet2 As ADODB.RecordSet 'カテゴリマスタ用レコードセット
	Public objRecCodeMax As ADODB.RecordSet 'コード最大値採番用
	
	Public RecCodeMax_GDS As Integer '商品情報マスタテーブルのコードの最大値
	Public DspNumMax_CTG As Integer 'カテゴリマスタテーブルの表示順の最大値

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim nRet As Short

		On Error Resume Next
		Err.Clear()
		
		Myhwnd = Me.hWnd 'ウインドハンドル取得
		MyId = "TM04" '業務ＩＤ取得
		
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
		Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM04", MenuOffset)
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
		Call ZZ00_Com.com_initSSCommand(btn_Proc, 1, "新商品情報取込を実行します。") '実行ボタン
		Call ZZ00_Com.com_initSSCommand(btn_BackMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(btn_CfFile, 3009, "ファイルを参照します。") '参照ボタン
		If Err.Number <> 0 Then
			Myhwnd = 0
			ErrMod = "Form_Load.com_initSSCommand"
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
		
		'ファイル名テキストボックスの入力規制設定
		With imtxt_FilePath
            .MaxLengthUnit = GrapeCity.Win.Editors.LengthUnit.Byte
			.MaxLength = 255
			.Format = "ＺH"
            .ImeMode = Windows.Forms.ImeMode.NoControl
		End With
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'参照ボタンクリック処理
	'ファイルダイアログボックスを表示するＡＰＩ関数を呼び出す
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/14
	'--------------------------------------
	Private Sub btn_CfFile_Click() Handles btn_CfFile.Click
		
		Dim ret As Short 'ファンクションの戻り値
		Dim sReturnPath As String = ""
		Dim hwnd As Integer
		Dim nGetType As Short
		Dim sTitle As String = ""
		Dim sInitialDir As String = ""
		Dim sInitialFile As String = ""
		Dim sFilter As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'元画面抑止
		Me.Enabled = False
		
		nGetType = pncGET_FILE_NAME_FULL_PATH
		sTitle = "ファイルを選択してください"
		sInitialDir = ""
		sInitialFile = ""
		sFilter = "商品情報ファイル(*.csv)" & ControlChars.NullChar & "*.csv"
		hwnd = Me.hWnd
		
		ret = plAPI_GetFileName(sReturnPath, hwnd, nGetType, sTitle, sInitialDir, sInitialFile, sFilter)
		
		If ret = 1 Then
			If Len6(sReturnPath) > 0 Then
				'選択されたファイル名を新商品情報取込画面へ表示する
				imtxt_FilePath.Text = sReturnPath
			End If
		End If
		
		'元画面抑止解除
		Me.Enabled = True
		
		'元画面へフォーカスを当てる
		Me.SetFocus()
		
		'ローカルドライブのファイル名テキストボックスにフォーカスをあてる
        imtxt_FilePath.Focus()
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'Index          ,I,クリックされたメニューボタンコントロール配列のIndex
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub btn_AplMenu_Click(ByRef Index As Short)
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'共通メニューボタン押下関数を呼び出す
		nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM04", Index, NextScreenId)
		If nRet <> 0 Then
			ErrMod = "btn_AplMenu_Click"
			ErrNum = CStr(Err.Number)
			ErrDes = Err.Description
			nRet = ZZ00_Com.com_showMessage("K000W02", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
			Exit Sub
		End If
		
		'左右ボタン以外がクリックされた場合、フォームアンロード処理を呼び出す
		If Index > 1 Then
			Unload6(Me)
		Else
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
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Sub btn_BackMenu_Click() Handles btn_BackMenu.Click
		
		On Error Resume Next
		Err.Clear()
		
		'遷移先画面ＩＤのグローバル変数に、メインメニュー画面をセット
		NextScreenId = "KN01"
		
		Unload6(Me)
		
	End Sub

	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'EXCLUDED: Me = Nothing
		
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
	'入力チェック処理
	'入力のファイル名の未入力チェック、及びファイルの存在チェックを行う
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/08/22
	'--------------------------------------
	Private Function chk_Input() As Object
		
		Dim nRet As Short
		
		On Error Resume Next
		Err.Clear()
		
		'未入力チェック
		If imtxt_FilePath.Text = "" Then
			nRet = ZZ00_Com.com_showMessage("TM04E02", Me.hWnd, RetErrBtn)
			Return CHK_NG
		End If
		
		'ファイル存在チェック
		nRet = Len6(Dir6(imtxt_FilePath.Text))
		If nRet = 0 Then
			nRet = ZZ00_Com.com_showMessage("TM04E02", Me.hWnd, RetErrBtn)
			Return CHK_NG
		End If
		
		Return CHK_OK
		
	End Function

	'--------------------------------------
	'概要
	'実行ボタンクリック処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	Private Sub btn_Proc_Click() Handles btn_Proc.Click
		
		Dim nRet As Short
		Dim sMsgId As String = ""
		Dim nErrRecCnt As Short 'エラー処理件数
		Dim nDupRecCnt As Short 'うち重複件数
		Dim DBOpenFlg As Short 'レコードセットのオープン状態を示すフラグ
		Dim wTime As Integer
		Dim PauseTime As Object = Nothing
		Dim Sub_Com As Object = Nothing
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
		Dim numRecCnt As Short 'MSG用新商品情報件数
		Dim numRgtCnt As Short 'MSG用正常件数
		Dim numErrCnt As Short 'MSG用異常件数
		Dim numDupCnt As Short 'MSG用重複件数
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly

		On Error Resume Next
		Err.Clear()
		
		'フォームを使用不可にする
		Me.Enabled = False
		
		'ファイル名入力チェック処理を呼び出す
		nRet = chk_Input()
		If nRet <> CHK_OK Then
			'フォームを使用可に戻す
			Me.Enabled = True
            imtxt_FilePath.Focus()
			Exit Sub
		End If
		
		'***----- メッセージ画面表示
		Load6(frmInfo)
		frmInfo.lbl_Info1(0).Caption = "新商品情報取込み中です。"
		frmInfo.lbl_Info1(1).Caption = "しばらくお待ちください。"
		frmInfo.Timer1.Enabled = True
		frmInfo.Show()
		
		DoEvents6()
		
		'マウスポインタを砂時計にする
		Me.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		
		DoEvents6()
		
		'トランザクションを開始
		SysDb.BeginTrans()

		'商品情報マスタＴＢＬ更新処理を呼び出す
		nRet = db_GdsMstUpd(ByVal6(imtxt_FilePath.Text), nRecCnt, nErrRecCnt, nDupRecCnt, DBOpenFlg)
		Unload6(frmInfo)
		frmInfo = Nothing
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		If nRet <> PROC_OK Then
			'トランザクションをロールバックする
			SysDb.RollbackTrans()
		Else
			'トランザクションをコミットする
			SysDb.CommitTrans()
			If nErrRecCnt <> 0 Or nDupRecCnt <> 0 Then
				'/////修正 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
				'エラー件数のカウント
				numRecCnt = nRecCnt
				numRgtCnt = nRecCnt - nErrRecCnt - nDupRecCnt
				numErrCnt = nErrRecCnt
				numDupCnt = nDupRecCnt
				nRet = ZZ00_Com.com_showMessage("TM04Q01", Me.hWnd, RetErrBtn, CShort(numRecCnt), CShort(numRgtCnt), CShort(numErrCnt), CShort(numDupCnt))
				'/////修正 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
				If RetErrBtn = MsgBoxResult.Yes Then
                    ' MODIFIED yamano CreateObject -> assembly Load
                    asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
                    Sub_Com = asm.CreateInstance("hitossub.Report")
                    'Sub_Com = CreateObject6("hitossub.Report")
                    ' MODIFIED yamano END
                    If Err.Number <> 0 Then

                    End If
					nRet = Sub_Com.GDF_Print(ZZ00_Com, CShort(Err_Cnt), Err_Line, Err_Data, Err_Msg)
					Sub_Com = Nothing
				End If
			Else
				nRet = ZZ00_Com.com_showMessage("TM04I02", Me.hWnd, RetErrBtn, CShort(nRecCnt))
			End If
			
			'正常終了メッセージの出力
		End If
		ReDim Err_Line(0)
		ReDim Err_Data(0)
		ReDim Err_Msg(0)
		Err_Cnt = 0
		'マウスポインタを元に戻す
		Me.MousePointer = VBRUN.MousePointerConstants.vbDefault
		
		'***----- メッセージ画面閉じる
		
		'フォームを使用可に戻す
		Me.Enabled = True
        imtxt_FilePath.Focus()
		
	End Sub

	'--------------------------------------
	'概要
	'商品情報マスタＴＢＬ更新処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'sInFileNm      ,I,処理対象ファイルパス名
	'nRecCnt        ,O,処理件数
	'nErrRecCnt     ,O,エラー処理件数
	'DBOpenFlg      ,O,レコードセットのオープン状態を示すフラグ
	'履歴
	'       新規作成    2001/09/06
	'--------------------------------------
	Private Function db_GdsMstUpd(ByRef sInFileNm As String, ByRef nRecCnt As Short, ByRef nErrRecCnt As Short, ByRef nDupRecCnt As Short, ByRef DBOpenFlg As Short) As Short
		Dim table_maker_cd() As Object
		
		Dim RetVal As Short '関数戻り値格納領域
		Dim cnt As Integer '汎用カウンタ
		Dim bChkFlg As Boolean '単項目チェックＯＫ／ＮＧフラグ
		Dim sSql As String = "" 'ＳＱＬ文作成用
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
		Dim bUpdFlg As Short '上書きフラグ
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////

		Dim UpdDate As String = "" 'システム日付格納用
		Dim UpdTime As String = "" 'システム時間格納用
		Dim dLastDate As Date '最終更新日時格納用
		Dim NullItem As Object = Nothing 'ＤＢに格納するNull値格納用
		Dim sCtgCd_cat As String = "" 'カタログカテゴリコード０埋め格納用
		Dim sCtgCd_str As String = "" '自店カテゴリコード０埋め格納用
		
		Dim nInFileNum As Short '読み込みファイルのファイルナンバー
		Dim FileLine As String = "" '入力ファイル内容（１行）
		
		Dim TxtDescription As String = "" 'エラー情報:テキスト形式（未使用）
		Dim ErrDescription As Collection 'エラー情報:テキスト形式（未使用）
		Dim CntDescription As Object = Nothing 'エラー情報:テキスト形式（未使用）
		Dim ErrString As String = "" 'エラーメッセージ（未使用）
		
		Dim ErrProc As String = "" 'エラー発生プロシージャ
		Dim ErrNum As String = "" 'エラーナンバー
		Dim ErrDes As String = "" 'エラーメッセージ
		
		Dim SpltData() As String 'ファイル内容分割データ
		
		Dim sGdsModel As String = ""
		Dim sGdsType As String = ""
		Dim sGdsClr As String = ""
		Dim sGdsYear As String = ""
		Dim iTmp As Short
		Dim lTmp As Integer
		Dim sTmp As String = ""
		Dim File_Cnt As Integer 'ファイル件数
		Dim Tbl_Maker_cd() As Integer
		Dim Wk_Maker_Cnt As Integer

		'##SpltDataの構造##
		'  SpltData2(0):商品区分
		'  SpltData2(1):メーカーコード
		'  SpltData2(2):機種
		'  SpltData2(3):タイプ
		'  SpltData2(4):カラー
		'  SpltData2(5):年式
		'  SpltData2(6):社内機種
		'  SpltData2(7):社内タイプ
		'  SpltData2(8):ＨＥＳ名
		'  SpltData2(9):フレームＮＯ－ＨＥＡＤ
		'  SpltData2(10):エンジンＮＯ－ＨＥＡＤ
		'  SpltData2(11):排気量
		'  SpltData2(12):標準小売価格
		'  SpltData2(13):基本仕切価格
		'  SpltData2(14):カタログカテゴリコード
		'  SpltData2(15):カタログカテゴリ名
		'  SpltData2(16):自店カテゴリコード
		'  SpltData2(17):登録区分
		
		On Error Resume Next
		Err.Clear()
		
		'初期処理
		nRecCnt = 0
		nErrRecCnt = 0
		nDupRecCnt = 0
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
		bUpdFlg = -1
		'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
		ErrDescription = New Collection()
		WORK_FILE = set_PathNmEdit(App6.Path) & "temp" & "\" & "work" & Format6(TimeOfDay, "hhmmss") & ".csv"
		
		'新商品情報ファイルを指定のフォルダから作業用フォルダへコピーする
		FileCopy(sInFileNm, WORK_FILE)
		
		If Err.Number <> 0 Then
			ErrProc = "db_GdsMstUpd"
			RetVal = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM04", ErrProc, CStr(Err.Number), Err.Description)
			Return PROC_NG
		End If
		
		'商品情報マスタのコードの最大値を取得
		RetVal = get_MaxCode_GDS()
		If RetVal <> 0 Then
			Return PROC_NG
		End If
		
		'カテゴリマスタの表示順の最大値を取得
		RetVal = get_MaxDspNum_CTG()
		If RetVal <> 0 Then
			Return PROC_NG
		End If
		
		'メーカマスタを取り込む
		Wk_Maker_Cnt = 0
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, "select * from mtb_maker", "", objRecSet1)
		If RetVal = 0 Then
			objRecSet1.MoveFirst()
			objRecSet1.MoveLast()
			Wk_Maker_Cnt = objRecSet1.RecordCount
			ReDim table_maker_cd(Wk_Maker_Cnt)
			objRecSet1.MoveFirst()
			For iTmp = 1 To Wk_Maker_Cnt Step 1
				table_maker_cd(iTmp) = objRecSet1.Fields("maker_cd").Value
				objRecSet1.MoveNext()
			Next
		End If
		Err.Clear()
		
		'コピー先の新商品情報ファイルのオープン
		nInFileNum = FreeFile6()
		FileOpen6(nInFileNum, WORK_FILE, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)
		
		If Err.Number <> 0 Then
			'ファイルオープンエラー
			RetVal = ZZ00_Com.com_showMessage("TM04E08", Me.hWnd, RetErrBtn)
			Return PROC_NG
		End If
		File_Cnt = 0
		Do
			FileLine = FileLineInput6(nInFileNum)
			If Err.Number <> 0 Then
				Err.Clear()
				Exit Do
			Else
				File_Cnt += 1
			End If
		Loop
		FileClose6(nInFileNum)
		
		frmInfo.ProgressBar1.Min = 0
		frmInfo.ProgressBar1.Max = File_Cnt
		frmInfo.ProgressBar1.Value = 0
		frmInfo.ProgressBar1.Visible = True
		DoEvents6()
		
		'コピー先の新商品情報ファイルのオープン
		nInFileNum = FreeFile6()
		FileOpen6(nInFileNum, WORK_FILE, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)
		
		If Err.Number <> 0 Then
			'ファイルオープンエラー
			RetVal = ZZ00_Com.com_showMessage("TM04E08", Me.hWnd, RetErrBtn)
			Return PROC_NG
		End If
		
		'コピー先の新商品情報ファイルのサイズ確認
		If LOF6(nInFileNum) = 0 Then
			'データなしエラー
			RetVal = ZZ00_Com.com_showMessage("TM04E11", Me.hWnd, RetErrBtn)
			db_GdsMstUpd = PROC_NG
			'ファイルのクローズ
			FileClose6(nInFileNum)
			Exit Function
		End If
		
		'処理レコード件数初期化
		nRecCnt = 0
		nErrRecCnt = 0
		Err_Cnt = 0
		'チェックフラグ初期化
		bChkFlg = True
		
		'ファイルの終わりまで以下の処理を繰り返す
		Do Until EOF6(nInFileNum)
			
			DoEvents6()
			
			'ファイルより１行読み込む
			FileLine = FileLineInput6(nInFileNum)
			
			'処理レコード件数カウントアップ
			nRecCnt += 1
			frmInfo.ProgressBar1.Value = nRecCnt
			DoEvents6()
			
			'読み込んだデータに対し、単項目チェックを行う
			RetVal = CheckData(FileLine, nRecCnt, SpltData, ErrDescription)
			
			If RetVal = GRETVAL_CHKERR Then
				'単項目チェックエラー。メッセージは出さない
				nErrRecCnt += 1
				bChkFlg = False
			End If
			
			'読み込んだデータに対し、相関チェックを行う
			
			'メーカーコードが登録値以外の場合、チェックエラー
			If bChkFlg = True Then
				lTmp = CInt(SpltData(1))
				If Err.Number <> 0 Then
					iTmp = set_Err_Data(nRecCnt, "メーカーコード:" & SpltData(1), "メーカーコードの形式が不正です")
					nErrRecCnt += 1
					bChkFlg = False
					Err.Clear()
				End If
			End If
			If bChkFlg = True Then
				For iTmp = 1 To Wk_Maker_Cnt Step 1
					If lTmp = table_maker_cd(iTmp) Then
						Exit For
					End If
				Next
				If iTmp > Wk_Maker_Cnt Then
					iTmp = set_Err_Data(nRecCnt, "メーカーコード:" & SpltData(1), "メーカーコードが登録されていません。")
					nErrRecCnt += 1
					bChkFlg = False
				End If
			End If
			
			'登録区分が「1」以外の場合、チェックエラー
			If bChkFlg = True Then
				If SpltData(17) <> "1" Then
					iTmp = set_Err_Data(nRecCnt, "登録区分:" & SpltData(17), "登録区分が誤っています。")
					nErrRecCnt += 1
					bChkFlg = False
				End If
			End If
			
			'カタログカテゴリコードと自店カテゴリコードが異なる場合、チェックエラー
			If bChkFlg = True Then
				If SpltData(14) <> SpltData(16) Then
					iTmp = set_Err_Data(nRecCnt, "カタログカテゴリ：" & SpltData(14) & " 自店カテゴリ：" & SpltData(16), "カタログカテゴリコードと自店カテゴリコードが異なっています｡ ")
					nErrRecCnt += 1
					bChkFlg = False
				End If
			End If
			
			'チェックフラグがTrueの場合、次処理へ。それ以外は次レコードの読込へ。
			If bChkFlg = True Then
				
				If SpltData(2) = vbNullString Then
					sTmp = "機種：無し"
					sGdsModel = "gds_model IS NULL and "
				Else
					sTmp = "機種：" & SpltData(2)
					sGdsModel = "gds_model = " & ZZ00_Com.com_convSQL(SpltData(2)) & " and "
				End If
				
				If SpltData(3) = vbNullString Then
					sTmp = sTmp & Space(1) & "タイプ：無し"
					sGdsType = "gds_type IS NULL and "
				Else
					sTmp = sTmp & Space(1) & "タイプ：" & SpltData(3)
					sGdsType = "gds_type = " & ZZ00_Com.com_convSQL(SpltData(3)) & " and "
				End If
				
				If SpltData(4) = vbNullString Then
					sTmp = sTmp & Space(1) & "カラー：無し"
					sGdsClr = "gds_clr IS NULL and "
				Else
					sTmp = sTmp & Space(1) & "カラー：" & SpltData(4)
					sGdsClr = "gds_clr = " & ZZ00_Com.com_convSQL(SpltData(4)) & " and "
				End If
				
				If SpltData(5) = vbNullString Then
					sTmp = sTmp & Space(1) & "年式：無し"
					sGdsYear = "gds_year IS NULL"
				Else
					sTmp = sTmp & Space(1) & "年式：" & SpltData(5)
					sGdsYear = "gds_year = " & ZZ00_Com.com_convSQL(SpltData(5)) & ""
				End If
				
				'商品情報マスタの更新
				'キーが重複したデータの存在チェック
				sSql = "SELECT gds_cd, gds_typecd, maker_cd, gds_model, gds_type," & " gds_clr, gds_year, hm_model, hm_type, hm_hes, gds_frmhed," & " gds_enghed, gds_ted, std_prc, std_wsprc, cat_ctgcd, store_ctgcd," & " gdsrgt_typecd, last_update" & " FROM MTB_GDSINF WHERE" & " gds_typecd = " & SpltData(0) & " and" & " maker_cd = " & SpltData(1) & " and " & sGdsModel & sGdsType & sGdsClr & sGdsYear
				
				'共通レコードセット作成処理を呼び出す
				RetVal = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet1)
				
				If RetVal = 0 Then
					'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_S /////
					'重複データが存在する場合、メッセージを表示し、処理を切り分ける
					If bUpdFlg = -1 Then
						'上書き確認メッセージ表示
						RetVal = ZZ00_Com.com_showMessage("TM04Q12", Myhwnd, RetErrBtn, MyId)
						Select Case RetErrBtn
							Case MsgBoxResult.Yes '上書きする場合
								bUpdFlg = 0
							Case MsgBoxResult.No '上書きしない場合
								bUpdFlg = 1
							Case MsgBoxResult.Cancel '処理キャンセル
								objRecSet1.Close()
								objRecSet1 = Nothing
								Return PROC_NG
						End Select
					End If
					
					If bUpdFlg = 0 Then
						'上書き更新処理
						sCtgCd_cat = "00" & SpltData(14)
						sCtgCd_str = "10" & SpltData(16)
						
						objRecSet1.Fields("gds_typecd").Value = CInt(SpltData(0))
						objRecSet1.Fields("maker_cd").Value = CInt(SpltData(1))
						
						NullItem = IIf(CShort(SpltData(2) = ""), Null6, SpltData(2))
						objRecSet1.Fields("gds_model").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(3) = ""), Null6, SpltData(3))
						objRecSet1.Fields("gds_type").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(4) = ""), Null6, SpltData(4))
						objRecSet1.Fields("gds_clr").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(5) = ""), Null6, SpltData(5))
						objRecSet1.Fields("gds_year").Value = NullItem
						
						objRecSet1.Fields("hm_model").Value = SpltData(6)
						objRecSet1.Fields("hm_type").Value = SpltData(7)
						objRecSet1.Fields("hm_hes").Value = SpltData(8)
						
						NullItem = IIf(CShort(SpltData(9) = ""), Null6, SpltData(9))
						objRecSet1.Fields("gds_frmhed").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(10) = ""), Null6, SpltData(10))
						objRecSet1.Fields("gds_enghed").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(11) = ""), Null6, SpltData(11))
						objRecSet1.Fields("gds_ted").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(12) = ""), 0, SpltData(12))
						objRecSet1.Fields("std_prc").Value = NullItem
						
						NullItem = IIf(CShort(SpltData(13) = ""), 0, SpltData(13))
						objRecSet1.Fields("std_wsprc").Value = NullItem
						
						objRecSet1.Fields("cat_ctgcd").Value = sCtgCd_cat
						objRecSet1.Fields("store_ctgcd").Value = sCtgCd_str
						objRecSet1.Fields("gdsrgt_typecd").Value = SpltData(17)
						
						UpdDate = Format6(Today, "YYYY/MM/DD")
						UpdTime = Format6(TimeOfDay, "hh:mm:ss")
						UpdDate = UpdDate & " " & UpdTime
						dLastDate = CDate6(UpdDate)
						objRecSet1.Fields("last_update").Value = dLastDate
						
						objRecSet1.Update()
						
						If Err.Number <> 0 Then
							ErrMod = "db_GdsMstUpd（商品情報マスタ登録）"
							ErrNum = CStr(Err.Number)
							ErrDes = Err.Description
							RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
							nErrRecCnt += 1
							objRecSet1.Close() '商品情報レコードセットを解放
							objRecSet1 = Nothing
							Return PROC_NG
						End If
						
					ElseIf bUpdFlg = 1 Then
						iTmp = set_Err_Data(nRecCnt, "商品区分：" & SpltData(0) & Space(1) & "メーカーコード：" & SpltData(1) & Space(1) & sTmp, "商品情報が既に登録されています。")
						nDupRecCnt += 1
						bChkFlg = False
					End If
					
					'/////追加 2004/01/26 江崎 Ver3.00 調整項目NoC20 対応_E /////
					
				ElseIf RetVal = 1 Then
					'重複データが存在しない場合、登録処理を行なう
					
					'商品コードを採番する
					RecCodeMax_GDS += 1
					sCtgCd_cat = "00" & SpltData(14)
					sCtgCd_str = "10" & SpltData(16)
					
					objRecSet1.AddNew()
					
					objRecSet1.Fields("gds_cd").Value = RecCodeMax_GDS
					objRecSet1.Fields("gds_typecd").Value = CInt(SpltData(0))
					objRecSet1.Fields("maker_cd").Value = CInt(SpltData(1))
					
					NullItem = IIf(CShort(SpltData(2) = ""), Null6, SpltData(2))
					objRecSet1.Fields("gds_model").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(3) = ""), Null6, SpltData(3))
					objRecSet1.Fields("gds_type").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(4) = ""), Null6, SpltData(4))
					objRecSet1.Fields("gds_clr").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(5) = ""), Null6, SpltData(5))
					objRecSet1.Fields("gds_year").Value = NullItem
					
					objRecSet1.Fields("hm_model").Value = SpltData(6)
					objRecSet1.Fields("hm_type").Value = SpltData(7)
					objRecSet1.Fields("hm_hes").Value = SpltData(8)
					
					NullItem = IIf(CShort(SpltData(9) = ""), Null6, SpltData(9))
					objRecSet1.Fields("gds_frmhed").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(10) = ""), Null6, SpltData(10))
					objRecSet1.Fields("gds_enghed").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(11) = ""), Null6, SpltData(11))
					objRecSet1.Fields("gds_ted").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(12) = ""), 0, SpltData(12))
					objRecSet1.Fields("std_prc").Value = NullItem
					
					NullItem = IIf(CShort(SpltData(13) = ""), 0, SpltData(13))
					objRecSet1.Fields("std_wsprc").Value = NullItem
					
					objRecSet1.Fields("cat_ctgcd").Value = sCtgCd_cat
					objRecSet1.Fields("store_ctgcd").Value = sCtgCd_str
					objRecSet1.Fields("gdsrgt_typecd").Value = SpltData(17)
					
					UpdDate = Format6(Today, "YYYY/MM/DD")
					UpdTime = Format6(TimeOfDay, "hh:mm:ss")
					UpdDate = UpdDate & " " & UpdTime
					dLastDate = CDate6(UpdDate)
					objRecSet1.Fields("last_update").Value = dLastDate
					
					objRecSet1.Update()
					
					If Err.Number <> 0 Then
						ErrMod = "db_GdsMstUpd（商品情報マスタ登録）"
						ErrNum = CStr(Err.Number)
						ErrDes = Err.Description
						RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
						nErrRecCnt += 1
						objRecSet1.Close() '商品情報レコードセットを解放
						objRecSet1 = Nothing
						Return PROC_NG
					End If
					
				Else
					'その他の場合、エラー処理を行う
					ErrMod = "db_GdsMstUpd.com_makNewRecordset"
					ErrNum = CStr(Err.Number)
					ErrDes = Err.Description
					RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
					nErrRecCnt += 1
					Return PROC_NG
				End If
				
				If bChkFlg = True Then
					'カテゴリマスタの更新
					'キーが重複したデータの存在チェック
					sCtgCd_cat = "00" & SpltData(14)
					
					sSql = "SELECT ctg_cd, ctg_nm, dsp_num, del_flg, last_update" & " FROM MTB_CTG WHERE" & " ctg_cd =" & ZZ00_Com.com_convSQL(sCtgCd_cat) & ""
					
					'共通レコードセット作成処理を呼び出す
					RetVal = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecSet2)
					
					If RetVal = 0 Then
						'重複データが存在する場合、UPDATE処理を行う
						objRecSet2.Fields("ctg_nm").Value = SpltData(15)
						objRecSet2.Fields("del_flg").Value = 0
						
						UpdDate = Format6(Today, "YYYY/MM/DD")
						UpdTime = Format6(TimeOfDay, "hh:mm:ss")
						UpdDate = UpdDate & " " & UpdTime
						dLastDate = CDate6(UpdDate)
						objRecSet2.Fields("last_update").Value = dLastDate
						
						objRecSet2.Update()
						
						If Err.Number <> 0 Then
							ErrMod = "db_GdsMstUpd（カテゴリマスタ更新）"
							ErrNum = CStr(Err.Number)
							ErrDes = Err.Description
							RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
							nErrRecCnt += 1
							objRecSet1.Close() '商品情報レコードセットを解放
							objRecSet1 = Nothing
							objRecSet2.Close() 'カテゴリレコードセットを解放
							objRecSet2 = Nothing
							Return PROC_NG
						End If
						
					ElseIf RetVal = 1 Then
						'重複データが存在する場合、INSERT処理を行う
						DspNumMax_CTG += 10
						objRecSet2.AddNew()
						objRecSet2.Fields("ctg_cd").Value = sCtgCd_cat
						objRecSet2.Fields("ctg_nm").Value = SpltData(15)
						objRecSet2.Fields("dsp_num").Value = DspNumMax_CTG
						objRecSet2.Fields("del_flg").Value = 0
						
						UpdDate = Format6(Today, "YYYY/MM/DD")
						UpdTime = Format6(TimeOfDay, "hh:mm:ss")
						UpdDate = UpdDate & " " & UpdTime
						dLastDate = CDate6(UpdDate)
						objRecSet2.Fields("last_update").Value = dLastDate
						
						objRecSet2.Update()
						
						If Err.Number <> 0 Then
							ErrMod = "db_GdsMstUpd（カテゴリマスタ更新）"
							ErrNum = CStr(Err.Number)
							ErrDes = Err.Description
							RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
							nErrRecCnt += 1
							objRecSet1.Close() '商品情報レコードセットを解放
							objRecSet1 = Nothing
							objRecSet2.Close() 'カテゴリレコードセットを解放
							objRecSet2 = Nothing
							Return PROC_NG
						End If
						
					Else
						'その他の場合、エラー処理を行う
						ErrMod = "db_GdsMstUpd.com_makNewRecordset"
						ErrNum = CStr(Err.Number)
						ErrDes = Err.Description
						RetVal = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
						nErrRecCnt += 1
						objRecSet1.Close() '商品情報レコードセットを解放
						objRecSet1 = Nothing
						Return PROC_NG
					End If
					
					objRecSet1.Close() '商品情報レコードセットを解放
					objRecSet1 = Nothing
					objRecSet2.Close() 'カテゴリレコードセットを解放
					objRecSet2 = Nothing
					
				End If
			End If
			'チェックフラグ初期化
			bChkFlg = True
		Loop
		
		'ファイルのクローズ
		FileClose6(nInFileNum)
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'単項目チェック
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'FileLine       ,I,ファイルから読み込んだデータ１行分
	'FileLineNo     ,I,処理データ件数
	'SpltData()     ,O,項目ごとに分割したデータの配列
	'ErrDescription ,O,エラーメッセージ
	'履歴
	'       新規作成    2001/08/23
	'--------------------------------------
	Private Function CheckData(ByVal FileLine As String, ByVal FileLineNo As Integer, ByRef SpltData() As String, ByVal ErrDescription As Collection) As Short
		
		Dim RetVal As Short '関数戻り値格納領域
		Dim CheckContent As gtypCheckContent '単項目チェック方法
		
		On Error Resume Next
		Err.Clear()
		
		CheckData = GRETVAL_OK
		
		'単項目チェックデータ用意
		ReDim CheckContent.CheckDetail(18) 'メモリ確保
		ReDim CheckContent.ItemName(18)
		
		'全体
		CheckContent.ItemNo = 18 '項目数
		CheckContent.Delimiter = "," 'デリミタ
		'項目名
		CheckContent.ItemName(1) = "商品区分"
		CheckContent.ItemName(2) = "メーカーコード"
		CheckContent.ItemName(3) = "機種"
		CheckContent.ItemName(4) = "タイプ"
		CheckContent.ItemName(5) = "カラー"
		CheckContent.ItemName(6) = "年式"
		CheckContent.ItemName(7) = "社内機種"
		CheckContent.ItemName(8) = "社内タイプ"
		CheckContent.ItemName(9) = "ＨＥＳ名"
		CheckContent.ItemName(10) = "フレームＮｏ－Ｈｅａｄ"
		CheckContent.ItemName(11) = "エンジンＮｏ－Ｈｅａｄ"
		CheckContent.ItemName(12) = "排気量"
		CheckContent.ItemName(13) = "標準小売価格"
		CheckContent.ItemName(14) = "基本仕切価格"
		CheckContent.ItemName(15) = "カタログカテゴリコード"
		CheckContent.ItemName(16) = "カタログカテゴリ名"
		CheckContent.ItemName(17) = "自店カテゴリコード"
		CheckContent.ItemName(18) = "登録区分"
		
		'使用可能文字
		CheckContent.CheckDetail(1).AbleChar = GCHECKCHAR_NUMBER '商品区分
		CheckContent.CheckDetail(2).AbleChar = GCHECKCHAR_NUMBER 'メーカーコード
		CheckContent.CheckDetail(3).AbleChar = "" '機種
		CheckContent.CheckDetail(4).AbleChar = "" 'タイプ
		CheckContent.CheckDetail(5).AbleChar = "" 'カラー
		CheckContent.CheckDetail(6).AbleChar = "" '年式
		CheckContent.CheckDetail(7).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET & GCHECKCHAR_MARK '社内機種
		CheckContent.CheckDetail(8).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET & GCHECKCHAR_MARK '社内タイプ
		CheckContent.CheckDetail(9).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET & GCHECKCHAR_MARK 'ＨＥＳ名
		CheckContent.CheckDetail(10).AbleChar = "" 'フレームＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(11).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET 'エンジンＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(12).AbleChar = GCHECKCHAR_NUMBER '排気量
		CheckContent.CheckDetail(13).AbleChar = GCHECKCHAR_NUMBER '標準小売価格
		CheckContent.CheckDetail(14).AbleChar = GCHECKCHAR_NUMBER '基本仕切価格
		CheckContent.CheckDetail(15).AbleChar = GCHECKCHAR_NUMBER 'カタログカテゴリコード
		CheckContent.CheckDetail(16).AbleChar = "" 'カタログカテゴリ名
		CheckContent.CheckDetail(17).AbleChar = GCHECKCHAR_NUMBER '自店カテゴリコード
		CheckContent.CheckDetail(18).AbleChar = GCHECKCHAR_NUMBER '登録区分
		
		'使用不可能文字
		CheckContent.CheckDetail(1).NotAbleChar = "" '商品区分
		CheckContent.CheckDetail(2).NotAbleChar = "" 'メーカーコード
		CheckContent.CheckDetail(3).NotAbleChar = GCHECKCHAR_DBBANNED '機種
		CheckContent.CheckDetail(4).NotAbleChar = GCHECKCHAR_DBBANNED 'タイプ
		CheckContent.CheckDetail(5).NotAbleChar = GCHECKCHAR_DBBANNED 'カラー
		CheckContent.CheckDetail(6).NotAbleChar = GCHECKCHAR_DBBANNED '年式
		CheckContent.CheckDetail(7).NotAbleChar = "" '社内機種
		CheckContent.CheckDetail(8).NotAbleChar = "" '社内タイプ
		CheckContent.CheckDetail(9).NotAbleChar = "" 'ＨＥＳ名
		CheckContent.CheckDetail(10).NotAbleChar = "" 'フレームＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(11).NotAbleChar = "" 'エンジンＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(12).NotAbleChar = "" '排気量
		CheckContent.CheckDetail(13).NotAbleChar = "" '標準小売価格
		CheckContent.CheckDetail(14).NotAbleChar = "" '基本仕切価格
		CheckContent.CheckDetail(15).NotAbleChar = "" 'カタログカテゴリコード
		CheckContent.CheckDetail(16).NotAbleChar = GCHECKCHAR_DBBANNED 'カタログカテゴリ名
		CheckContent.CheckDetail(17).NotAbleChar = "" '自店カテゴリコード
		CheckContent.CheckDetail(18).NotAbleChar = "" '登録区分
		
		'最大項目長
		CheckContent.CheckDetail(1).MaxLength = 4 '商品区分
		CheckContent.CheckDetail(2).MaxLength = 4 'メーカーコード
		CheckContent.CheckDetail(3).MaxLength = 30 '機種
		CheckContent.CheckDetail(4).MaxLength = 30 'タイプ
		CheckContent.CheckDetail(5).MaxLength = 30 'カラー
		CheckContent.CheckDetail(6).MaxLength = 8 '年式
		CheckContent.CheckDetail(7).MaxLength = 7 '社内機種
		CheckContent.CheckDetail(8).MaxLength = 5 '社内タイプ
		CheckContent.CheckDetail(9).MaxLength = 10 'ＨＥＳ名
		CheckContent.CheckDetail(10).MaxLength = 20 'フレームＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(11).MaxLength = 20 'エンジンＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(12).MaxLength = 4 '排気量
		CheckContent.CheckDetail(13).MaxLength = 8 '標準小売価格
		CheckContent.CheckDetail(14).MaxLength = 8 '基本仕切価格
		CheckContent.CheckDetail(15).MaxLength = 2 'カタログカテゴリコード
		CheckContent.CheckDetail(16).MaxLength = 32 'カタログカテゴリ名
		CheckContent.CheckDetail(17).MaxLength = 2 '自店カテゴリコード
		CheckContent.CheckDetail(18).MaxLength = 1 '登録区分
		
		'可変長固定長
		CheckContent.CheckDetail(1).FixLength = genmFixLength.genmFixLengthFixed '商品区分
		CheckContent.CheckDetail(2).FixLength = genmFixLength.genmFixLengthFixed 'メーカーコード
		CheckContent.CheckDetail(3).FixLength = genmFixLength.genmFixLengthVariable '機種
		CheckContent.CheckDetail(4).FixLength = genmFixLength.genmFixLengthVariable 'タイプ
		CheckContent.CheckDetail(5).FixLength = genmFixLength.genmFixLengthVariable 'カラー
		CheckContent.CheckDetail(6).FixLength = genmFixLength.genmFixLengthVariable '年式
		CheckContent.CheckDetail(7).FixLength = genmFixLength.genmFixLengthVariable '社内機種
		CheckContent.CheckDetail(8).FixLength = genmFixLength.genmFixLengthVariable '社内タイプ
		CheckContent.CheckDetail(9).FixLength = genmFixLength.genmFixLengthVariable 'ＨＥＳ名
		CheckContent.CheckDetail(10).FixLength = genmFixLength.genmFixLengthVariable 'フレームＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(11).FixLength = genmFixLength.genmFixLengthVariable 'エンジンＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(12).FixLength = genmFixLength.genmFixLengthVariable '排気量
		CheckContent.CheckDetail(13).FixLength = genmFixLength.genmFixLengthVariable '標準小売価格
		CheckContent.CheckDetail(14).FixLength = genmFixLength.genmFixLengthVariable '基本仕切価格
		CheckContent.CheckDetail(15).FixLength = genmFixLength.genmFixLengthFixed 'カタログカテゴリコード
		CheckContent.CheckDetail(16).FixLength = genmFixLength.genmFixLengthVariable 'カタログカテゴリ名
		CheckContent.CheckDetail(17).FixLength = genmFixLength.genmFixLengthFixed '自店カテゴリコード
		CheckContent.CheckDetail(18).FixLength = genmFixLength.genmFixLengthFixed '登録区分
		
		'必須項目
		CheckContent.CheckDetail(1).Essential = True '商品区分
		CheckContent.CheckDetail(2).Essential = True 'メーカーコード
		CheckContent.CheckDetail(3).Essential = False '機種
		CheckContent.CheckDetail(4).Essential = False 'タイプ
		CheckContent.CheckDetail(5).Essential = False 'カラー
		CheckContent.CheckDetail(6).Essential = False '年式
		CheckContent.CheckDetail(7).Essential = True '社内機種
		CheckContent.CheckDetail(8).Essential = True '社内タイプ
		CheckContent.CheckDetail(9).Essential = True 'ＨＥＳ名
		CheckContent.CheckDetail(10).Essential = False 'フレームＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(11).Essential = False 'エンジンＮＯ－ＨＥＡＤ
		CheckContent.CheckDetail(12).Essential = False '排気量
		CheckContent.CheckDetail(13).Essential = False '標準小売価格
		CheckContent.CheckDetail(14).Essential = False '基本仕切価格
		CheckContent.CheckDetail(15).Essential = True 'カタログカテゴリコード
		CheckContent.CheckDetail(16).Essential = True 'カタログカテゴリ名
		CheckContent.CheckDetail(17).Essential = True '自店カテゴリコード
		CheckContent.CheckDetail(18).Essential = True '登録区分
		
		'単項目チェック
		RetVal = gCheckSingleItem(FileLine, FileLineNo, CheckContent, SpltData, ErrDescription)
		If RetVal <> GRETVAL_OK Then 'チェックエラー
			Return GRETVAL_CHKERR
		End If
		
	End Function

	'--------------------------------------
	'概要
	'商品情報マスタのコードの最大値処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0:正常、1：異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function get_MaxCode_GDS() As Short
		
		Dim nRet As Short
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'コード最大取得用のレコードセットを開く
		sSql = "SELECT Max(gds_cd) FROM MTB_GDSINF"
		
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecCodeMax)
		
		Select Case nRet
			Case 0
                RecCodeMax_GDS = IIf(IsDBNull(objRecCodeMax.Fields(0).Value), 0, objRecCodeMax.Fields(0).Value)
			Case 1
				RecCodeMax_GDS = 0
			Case Else
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM04", "get_MaxCode_GDS", CStr(Err.Number), Err.Description)
				Return PROC_NG
		End Select
		
		objRecCodeMax.Close()
		objRecCodeMax = Nothing
		
		Return PROC_OK
		
	End Function

	'--------------------------------------
	'概要
	'カテゴリマスタの表示順の最大値処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ
	'返り値             ,O,処理結果（0:正常、1：異常）
	'履歴
	'       新規作成    2001/09/11
	'--------------------------------------
	Private Function get_MaxDspNum_CTG() As Short
		
		Dim nRet As Short
		Dim sSql As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'表示順最大取得用のレコードセットを開く
		sSql = "SELECT Max(dsp_num) FROM MTB_CTG"
		
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, sSql, "", objRecCodeMax)
		
		Select Case nRet
			Case 0
                DspNumMax_CTG = IIf(IsDBNull(objRecCodeMax.Fields(0).Value), 0, objRecCodeMax.Fields(0).Value)
			Case 1
				DspNumMax_CTG = 0
			Case Else
				nRet = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM04", "get_MaxDspNum_CTG", CStr(Err.Number), Err.Description)
				Return PROC_NG
		End Select
		
		objRecCodeMax.Close()
		objRecCodeMax = Nothing
		
		Return PROC_OK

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
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			'遷移先画面ＩＤのグローバル変数に、メインメニュー画面をセット
			NextScreenId = "KN01"
			
		End If
		
	End Sub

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

End Class
