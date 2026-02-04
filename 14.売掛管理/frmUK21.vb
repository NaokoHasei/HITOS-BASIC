' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK21

	'---------------------------------------------------------------------------------------------------
	'概要
	'   UK21 売掛管理メニュー画面
	'   売掛管理各業務を開始する。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	'-----規定値設定-----
	
	'-----定数定義-----
	'<帳票の１ページ出力行数>
	Private Const AZUKARI_PAGE As Integer = 43
	'預り金Ｂ管理表ページ行数
	Private Const URIKAKE_PAGE As Integer = 20
	'売上・売掛金管理表ページ行数
	
	'<売上・売掛金算出識別>
	Private Const KARI As Short = 1
	'借方勘定
	Private Const KASI As Short = 2
	'貸方勘定
	Private Const KIKANNASI As Short = 0
	'期間なし
	Private Const TOUGETU As Short = 1
	'当月期間集計
	Private Const ZENGETU As Short = 2
	'前月まで期間集計
	
	'-----変数定義------
	Private IntBtn As Short 'メッセージボックスで押下されたボタン
	Private Myhwnd As Integer 'ウインドウハンドル
	
	Private gPrintFile As String = "" '印刷ファイル名
	Private gPrintFileCD As Short '印刷ファイル識別（帳票／ＣＳＶ）
	Private gPrintDate As Date '印刷実行時間
	Private strStoreINF As TYP_STOREINF '店舗情報構造体
	
	'<帳票印刷用変数定義>
	Private gStoreCD As String = "" '販売店コード
	Private gStoreNM As String = "" '販売店名
	Private gGetDate As String = "" '当月集計年月
	Private gBefDate As String = "" '前月集計年月
	
	'<売上・売掛金管理表データ取得配列>
	Private Printdata1() As hitossub.TYPE_UK21_URIAGE 'データ部格納配列
	Private Printdata2 As hitossub.TYPE_UK21_HFURIAGE 'ヘッダー部/フッター部

	' Modified yukuta
    ' MODIFIED NINOMIYA 'Private cboDate As New System.Collections.ArrayList
    Private cboDate As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

	'<ボタン制御識別>
	Friend Enum ButtonMode
		MODE_ALL_ACTIVE 'フォーム/コントロールの全活性
		MODE_ONLY_CLOSE '「閉じる」ボタン以外は非活性
		MODE_FORM_NOACT 'フォーム自体の非活性
	End Enum

	'<売掛残高管理テーブル>
	Friend Structure DEPTALL_DATA
	
		'売掛残高管理テーブル構造体
		Public m_cst_cd As String 'お客様コード
		Public m_bus_code As String '取引管理番号
		Public m_dept_cash As Decimal '現金売掛残高
		Public m_dept_crdt As Decimal 'クレジット売掛残高
		Public m_dept_trd As Decimal '下取売掛残高
		Public m_dept_oth As Decimal 'その他売掛残高
		Public m_dept_all As Decimal '売掛残高
	End Structure

	'---------------------------------------------------------------------------------------------------
	'概要
	'   メニューボタンクリック処理
	'   クリックされたボタンの業務の画面ＩＤを引継関数で設定し、画面をアンロードする。
	'   管理表印刷ボタンがクリックされた時は、印刷関数を呼び出し、画面はアンロードしない。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdFrm_Click(ByRef Index As Short)
		
		Dim nRet As Short
		Dim nRetButton As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Select Case Index
			Case 0 '入金処理
				Call SetPrm("UK01")
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
			Case 1 '請求一覧照会

				'ＤＢのセションを排他で接続し直す
				SysDb.Close()
				SysDb = Nothing

				nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 1)
				If nRet = 1 Then
					If SysDb IsNot Nothing Then
						SysDb = Nothing
					End If
					nRet = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
					If nRet = 1 Then
						Call SetENDPrm(genumExitCode.genumExitCode_DBSessionLockNG)
						Call SetPrm("MN02")
						Unload6(Me)
						Exit Sub
					ElseIf nRet = 2 Then
						Call SetENDPrm(genumExitCode.genumExitCode_DBSessionOtherNG)
						Call SetPrm("MN02")
						Unload6(Me)
						Exit Sub
					End If
					nRet = ZZ00_Com.com_showMessage("K000E20", Me.hWnd, nRetButton, "請求一覧照会画面")
					Exit Sub

				ElseIf nRet = 2 Then
					Call SetENDPrm(genumExitCode.genumExitCode_DBSessionOtherNG)
					Call SetPrm("MN02")
					Unload6(Me)
					Exit Sub
				End If

				Call SetPrm("UK12")
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
			Case 2 '前受金一覧照会
				Call SetPrm("UK14")
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
			Case 3 '入金一覧照会
				Call SetPrm("UK11")
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
			Case 4 '売上・売掛金管理表
				Call ReportOUT_URIAGE()
			Case 5 '預り金Ｂ管理表
				Call ReportOUT_AZUKARI()
			Case 6 'メニューへ戻る
				Call SetPrm("MN02")
				' MODIFIED esaki start
				'Unload6(Me)
				Me.Hide()
				' MODIFIED esaki end
		End Select
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   ハードコピーアイコンクリック処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/18   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short = ZZ00_Com.com_prtScreenImage
		
		'-----共通ハードコピー関数呼出-----

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームロード処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
        '変数定義
		Dim Ret As Short 'リターンコード
		Dim strNowMON As String = "" '集計年月（当月）
		Dim strBefMON As String = "" '集計年月（前月）
		Dim strNexMON As String = "" '集計年月（翌月）
        Dim i As Integer

		' Modified yukuta Strat
		Me.cboDate.Add(cboDate_000)
		Me.cboDate.Add(cboDate_001)
		' Modified yukuta End

		'-----ウインドウハンドルの取得-----
		Myhwnd = Me.hWnd
		
		'-----フォーム画像取得-----
		'タイトルバー
		picHONDA.Picture = ZZ00_Com.com_getPicture(9000)
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm("7")
			Call SetPrm("MN02")
			Unload6(Me)
			Exit Sub
		End If
		
		'ポイント
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm("7")
			Call SetPrm("MN02")
			Unload6(Me)
			Exit Sub
		End If

		'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		
        'modified yukuta start
        'ボタンの表示
        ''入金処理
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(0), 6700, "")
        ''請求書一覧照会
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(1), 6701, "")
        ''前受金一覧照会
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(2), 6702, "")
        ''入金一覧照会
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(3), 6703, "")
        ''売上・売掛金管理表
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(4), 6704, "")
        ''預り金Ｂ表
        'Call ZZ00_Com.com_initSSCommand(cmdFrm(5), 6705, "")
        'メニューへ戻る
        Call ZZ00_Com.com_initSSCommand(cmdFrm(6), 9, "メニューへ戻ります。")
		
        'メニューボタンの設定
        For i = 0 To 5
            Call ZZ00_Com.com_MakeMenuButton(cmdFrm(i))
        Next

        'ボタン表示名の設定
        cmdFrm(0).Text = "入金処理"
        cmdFrm(1).Text = "請求一覧" & vbCrLf & "照会"
        cmdFrm(2).Text = "前受金一覧" & vbCrLf & "照会"
        cmdFrm(3).Text = "入金一覧" & vbCrLf & "照会"
        cmdFrm(4).Text = "売上売掛金" & vbCrLf & "管理表"
        cmdFrm(5).Text = "預り金Ｂ" & vbCrLf & "管理表"
        'modified yukuta end

        'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm("7")
			Call SetPrm("MN02")
			Unload6(Me)
			Exit Sub
		End If
		
		'-----集計年月取得-----
		Ret = Get_SyukeiDate(strNowMON, strBefMON, strNexMON)
		
		'エラーチェック
		If Ret <> SUCCESS Then
			Call SetENDPrm("7")
			Call SetPrm("MN02")
			Unload6(Me)
			Exit Sub
		End If
		
		'-----集計年月コンボボックス作成-----
		If strNowMON <> "" Then '集計年月取得エラー時はコンボを作成しない
			Ret = Set_SyukeiDate(strNowMON, strBefMON, strNexMON)
			
			'エラーチェック
			If Ret <> SUCCESS Then
				Call SetENDPrm("7")
				Call SetPrm("MN02")
				Unload6(Me)
				Exit Sub
			End If
		End If
		
		'-----売掛管理他画面でのエラー発生の確認
		'他画面フォームロード時のエラーメッセージ
		Select Case ugEndCode
			Case "UK01"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "入金処理画面")
			Case "UK11A"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "入金一覧照会画面")
			Case "UK11"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "入金一覧照会画面")
			Case "UK12"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "請求一覧照会画面")
			Case "UK13"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "請求明細照会画面")
			Case "UK14"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "前受金一覧照会画面")
			Case "UK15"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "前受金明細照会画面")
			Case "UK17"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "請求書内容設定画面")
			Case "UK18"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "お客様情報検索画面")
			Case "UK20"
				Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, IntBtn, "下取車入荷画面")
		End Select
		
		'終了コードの初期化
		ugEndCode = ""

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   [×]ボタンクリック処理
	'   パラメータ引継情報関数にメインメニュー画面ＩＤを設定する。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call SetPrm("MN02")
		End If
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   フォームアンロード処理
	'   フォームオブジェクトの解放を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'-----オブジェクトのの解放-----
		'EXCLUDED: Me = Nothing
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   画面表示時の集計年月の取得を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   strNowMON   , O ,    当月集計月
	'   strBefMON   , O ,    前月集計月
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'   2002/01/21   管理年月+１ヶ月分を表示できるように修正
	'---------------------------------------------------------------------------------------------------
	Private Function Get_SyukeiDate(ByRef strNowMON As String, ByRef strBefMON As String, ByRef strNexMON As String) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short = Get_StoreInf(strStoreINF) 'リターンコード
		
		'-----初期化-----
		Get_SyukeiDate = FAILURE
		
		'-----店舗情報ＴＢＬデータの取得-----
		
		'ＤＢエラーチェック
		If Ret <> SUCCESS Then
			Exit Function
		End If
		
		'取得したデータに管理年月が設定されていない場合（画面は表示するので正常終了扱い）
		If strStoreINF.prCtldate = "" Then
			Call ZZ00_Com.com_showMessage("UK21E01", Myhwnd, IntBtn)
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Return SUCCESS
		End If
		
		'-----取得したデータを印刷用のために保持する-----
		gStoreCD = strStoreINF.prStorCD
		gStoreNM = strStoreINF.prStorNM
		
		'-----当月集計年月／前月集計年月を算出する-----
		strNowMON = strStoreINF.prCtldate
		strNowMON = Format6(strNowMON, "0000/00")
		strBefMON = DateAdd6("m", -1, strNowMON)
		strBefMON = Format6(strBefMON, "YYYY/MM")
		
		'///// 2002/01/21 追加-S /////
		strNexMON = DateAdd6("m", 1, strNowMON)
		strNexMON = Format6(strNexMON, "YYYY/MM")
		'///// 2002/01/21 追加-E /////
		
		'-----実行時エラーチェック-----
		If Err.Number <> 0 Then
			Exit Function
		End If
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   画面の活性・非活性の制御を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   intID　　   , I ,    非活性・活性の種類
	'                           MODE_ALL_ACTIVE：フォームの活性化／全ボタンの活性化
	'                           MODE_ONLY_CLOSE：フォームの活性化／「メニューへ戻る」のみ活性化
	'                           MODE_FORM_NOACT：フォームの非活性化
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Set_FormStyle(ByRef intID As frmUK21.ButtonMode)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim i As Short 'カウンタ変数
		
		'-----非活性の種類を選択して、画面の制御を行なう-----
		Select Case intID
			Case ButtonMode.MODE_ALL_ACTIVE 'フォームの活性化／全ボタンの活性化
				Me.Enabled = True 'フォーム
				cmdFrm(0).Enabled = True '入金処理
				cmdFrm(1).Enabled = True '請求書一覧照会
				cmdFrm(2).Enabled = True '前受金一覧照会
				cmdFrm(3).Enabled = True '入金一覧照会
				cmdFrm(4).Enabled = True '売上・売掛金管理表
				cmdFrm(5).Enabled = True '預り金Ｂ表
				cmdFrm(6).Enabled = True 'メニューへ戻る
			Case ButtonMode.MODE_ONLY_CLOSE 'フォームの活性化／「メニューへ戻る」のみ活性化
				Me.Enabled = True 'フォーム
				cmdFrm(0).Enabled = False '入金処理
				cmdFrm(1).Enabled = False '請求書一覧照会
				cmdFrm(2).Enabled = False '前受金一覧照会
				cmdFrm(3).Enabled = False '入金一覧照会
				cmdFrm(4).Enabled = False '売上・売掛金管理表
				cmdFrm(5).Enabled = False '預り金Ｂ表
				cmdFrm(6).Enabled = True 'メニューへ戻る
			Case ButtonMode.MODE_FORM_NOACT 'フォームの非活性化
				Me.Enabled = False 'フォーム
		End Select
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   当月・前月の集計年月からコンボボックスを作成する
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   strNowMON   , I ,    当月集計月
	'   strBefMON   , I ,    前月集計月
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'   2002/1/21    管理年月+1ヶ月が選択できるように修正
	'---------------------------------------------------------------------------------------------------
	Private Function Set_SyukeiDate(ByRef strNowMON As String, ByRef strBefMON As String, ByRef strNexMON As String) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim i As Short 'カウンター変数
		Dim j As Short 'カウンター変数
		
		'-----初期化-----
		Set_SyukeiDate = FAILURE
		
		'-----コンボボックスに値を代入-----
        '///// 2002/1/21 追加・修正-S /////
        ' MODIFIED sugisawa AddItem -> AddItemText
		For i = 0 To 1
            cboDate(i).Items.Insert(0, strNexMON)
		Next
		For i = 0 To 1
            cboDate(i).Items.Insert(1, strNowMON)
		Next
		For i = 0 To 1
            cboDate(i).Items.Insert(2, strBefMON)
		Next
		'///// 2002/1/21 追加・修正-E /////
		
		'-----コンボデフォルト表示-----
		For j = 0 To 1
			For i = 0 To cboDate(j).Items.Count - 1
				cboDate(j).SelectedIndex = i
				If cboDate(j).Text = strNowMON Then
					cboDate(j).SelectedIndex = i
					Exit For
				End If
			Next
		Next
		
		'-----実行時エラーチェック-----
		If Err.Number <> 0 Then
			Exit Function
		End If
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データの印刷の制御を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub ReportOUT_URIAGE()
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim prRec1 As ADODB.RecordSet 'レコードセットオブジェクト
		Dim prRec2 As ADODB.RecordSet 'レコードセットオブジェクト
		Dim prRec3 As ADODB.RecordSet 'レコードセットオブジェクト
		Dim prROW As Integer '出力レコード件数
		Dim ClassObj As Object = Nothing 'クラスオブジェクト
		'###2001/12/18 INSERT(S)###
		Dim prRecA As ADODB.RecordSet 'レコードセット
		'###2001/12/18 INSERT(E)###
		
		'###2002/06/03 INSERT(S)###
		'売掛売上管理集計中メッセージ
		WaitForm.Label1(0).Caption = "集計中です"
		Load6(WaitForm)
		WaitForm.Show(VBRUN.FormShowConstants.vbModeless)
		DoEvents6()
		System.Threading.Thread.Sleep((1500))
		'###2002/06/03 INSERT(E)###
		
		'-----印刷実行時間の取得-----
		gPrintDate = Format6(Now, "YYYY/MM/DD HH:NN:SS")
		
		'-----集計対象月の取得-----
		gGetDate = cboDate(0).Text
		gBefDate = DateAdd6("m", -1, gGetDate)
		gBefDate = Format6(gBefDate, "YYYY/MM")
		
		'-----印刷データ取得関数-----
		'###2001/12/18 UPDATE(S)###
		Ret = Get_UriageData(prRec1, prRec2, prRec3, prRecA)
		'###2001/12/18 UPDATE(E)###
		
		'エラーチェック
		If Ret <> SUCCESS Then
			Exit Sub
		End If
		
		'-----印刷データ編集関数-----
		'###2001/12/18 UPDATE(S)###
		Ret = Get_UriageEdit(prRec1, prRec2, prRec3, prRecA, prROW)
		'###2001/12/18 UPDATE(E)###
		
		'エラーチェック
		If Ret <> SUCCESS Then
			Exit Sub
		End If
		
		'###2002/06/03 INSERT(S)###
		'集計中メッセージのアンロード
		Unload6(WaitForm)
		'###2002/06/03 INSERT(E)###
		
		'-----印刷データ出力処理-----
		Ret = Out_UriageData(prROW)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データの取得を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec1      ,I/O,    残高算出レコードセット
	'   prRec2      ,I/O,    売上合計算出レコードセット
	'   prRec3      ,I/O,    入金合計算出レコードセット
	'   prRec4      ,I/O,    売上入金有無取得レコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	'###2001/12/18 UPDATE(S)###
	Private Function Get_UriageData(ByRef prRec1 As ADODB.RecordSet, ByRef prRec2 As ADODB.RecordSet, ByRef prRec3 As ADODB.RecordSet, ByRef prRecA As ADODB.RecordSet) As Short
		'###2001/12/18 UPDATE(S)###
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short = Get_UriageSum1(prRec1) 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim wkCode As String = "" '勘定科目コード
		
		'-----初期化-----
		Get_UriageData = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'当月残高算出
		If Ret <> SUCCESS Then
			Exit Function
		End If
		
		Ret = Get_UriageSum4(prRec1) '前月残高算出
		If Ret <> SUCCESS Then
			Exit Function
		End If
		
		Ret = Get_UriageSum2(prRec2) '当月売上額算出
		If Ret <> SUCCESS Then
			prRec1.Close()
			prRec1 = Nothing
			Exit Function
		End If
		
		Ret = Get_UriageSum3(prRec3) '当月入金額算出
		If Ret <> SUCCESS Then
			prRec1.Close()
			prRec1 = Nothing
			prRec2.Close()
			prRec2 = Nothing
			Exit Function
		End If
		
		'###2001/12/18 INSERT(S)###
		Ret = Get_UriageSumA(prRecA) '当月入金額算出
		If Ret <> SUCCESS Then
			prRec1.Close()
			prRec1 = Nothing
			prRec2.Close()
			prRec2 = Nothing
			prRec3.Close()
			prRec3 = Nothing
			Exit Function
		End If
		'###2001/12/18 INSERT(E)###
		
		'-----エラーチェック-----
		If Err.Number <> 0 Then
			'###2002/06/03 INSERT(S)###
			'集計中メッセージのアンロード
			Unload6(WaitForm)
			'###2002/06/03 INSERT(E)###
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Get_UriageData", CStr(Err.Number), "売上・売掛金データ取得エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			prRec1.Close()
			prRec1 = Nothing
			prRec2.Close()
			prRec2 = Nothing
			prRec3.Close()
			prRec3 = Nothing
			'###2001/12/18 INSERT(S)###
			prRecA.Close()
			prRecA = Nothing
			'###2001/12/18 INSERT(E)###
			Exit Function
		End If
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データの編集を行なう
	'       構造体にデータを格納
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec1      ,I/O,    残高算出レコードセット
	'   prRec2      ,I/O,    売上合計算出レコードセット
	'   prRec3      ,I/O,    入金合計算出レコードセット
	'   prRecA      ,I/O,    売上入金有無レコードセット
	'   prRow       , O ,    出力レコード数
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'   2002/02/01   出力順の変更
	'                   先月売掛残高ありのお客様のお客様カナ昇順のあとに
	'                   先月売掛残高なしのお客様のお客様カナ昇順の出力に変更
	'---------------------------------------------------------------------------------------------------
	'###2001/12/18 UPDATE(S)###
	Private Function Get_UriageEdit(ByRef prRec1 As ADODB.RecordSet, ByRef prRec2 As ADODB.RecordSet, ByRef prRec3 As ADODB.RecordSet, ByRef prRecA As ADODB.RecordSet, ByRef prROW As Integer) As Short
		'###2001/12/18 UPDATE(E)###
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim wkCnt As Integer 'データ件数格納変数
		Dim i As Integer 'カウンタ変数
		Dim RowCnt As Integer '行数カウンタ
		'###2001/12/18 INSERT(S)###
		Dim bCstChk As Boolean '出力対象のお客様かどうかのチェック
		'###2001/12/18 INSERT(E)###
		'///// 2002/2/1 修正-S /////
		Dim j As Integer 'カウンタ変数
		'///// 2002/2/1 修正-E /////

		'-----初期化-----
		Get_UriageEdit = FAILURE
		
		'///// 2002/2/1 修正-S /////
		'前月残高ありの場合と無しの場合を２回に分けて格納
		'１回目前月残高ありでお客様カナ順
		'２回目前月残高なしでお客様カナ順
		For j = 1 To 2
			i = 1
			'///// 2002/2/1 修正-E /////
			
			'-----カレントレコードを先頭にする-----
			prRec1.MoveLast()
			prRec1.MoveFirst()
			prRec2.MoveLast()
			prRec2.MoveFirst()
			prRec3.MoveLast()
			prRec3.MoveFirst()
			'###2001/12/18 INSERT(S)###
			If prRecA.RecordCount > 0 Then
				prRecA.MoveFirst()
			End If
			'###2001/12/18 INSERT(E)###
			
			'-----レコード件数の取得-----
			wkCnt = prRec1.RecordCount
			
			'-----エラーチェック-----
			If Err.Number <> 0 Then
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Get_UriageEdit", CStr(Err.Number), "売上・売掛金データ編集エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prRec1.Close()
				prRec1 = Nothing
				prRec2.Close()
				prRec2 = Nothing
				prRec3.Close()
				prRec3 = Nothing
				Exit Function
			End If
			
			'-----データ部情報の取得-----
			'///// 2002/2/1 修正-S /////
			'出力順序の変更
			prRec1.Sort = "sCSTKANA"
			'前月残高と当月残高が「ゼロ」の場合は出力しない
			For i = 1 To wkCnt
				'出力対象のお客様をカレントレコードにする
				prRec2.MoveFirst()
				prRec3.MoveFirst()
				If prRecA.RecordCount <> 0 Then
					prRecA.MoveFirst()
				End If
				
				prRec2.Find("cst_cd = " & ZZ00_Com.com_convSQL(prRec1.Fields("cst_cd").Value) & "")
				prRec3.Find("cst_cd = " & ZZ00_Com.com_convSQL(prRec1.Fields("cst_cd").Value) & "")
				prRecA.Find("cst_cd = " & ZZ00_Com.com_convSQL(prRec1.Fields("cst_cd").Value) & "")
				
				If (j = 1 And prRec1.Fields("sZZN").Value <> 0) Or (j = 2 And prRec1.Fields("sZZN").Value = 0) Then
					'///// 2002/2/1 修正-E /////
					
					'###UPDATE 2001/12/18(S)###
					'前月残高と当月残高のいずれかがあれば出力対象
					If (prRec1.Fields("sZZN").Value <> 0 Or prRec1.Fields("sTZN").Value <> 0) Then
						bCstChk = True
						
						'前月残高と当月残高がゼロの場合
					Else
						'当月に取引がなければ出力対象外
						If prRecA.EOF Then
							bCstChk = False
							'当月に取引があれば出力対象
						ElseIf prRec1.Fields("cst_cd").Value = prRecA.Fields("cst_cd").Value Then
							bCstChk = True
							'当月に取引がなければ出力対象外
						Else
							bCstChk = False
						End If
					End If
					
					If bCstChk = True Then
						'###UPDATE 2001/12/18(E)###
						RowCnt += 1
						' MODIFIED tada start
						ReDim Preserve Printdata1(RowCnt-1) '配列の再定義
						With Printdata1(RowCnt-1)
						' MODIFIED tada end
							.cst_cd = prRec1.Fields("cst_cd").Value 'お客様コード
							.cst_nm = prRec1.Fields("sCSTNM").Value 'お客様氏名
							.bef_mon = prRec1.Fields("sZZN").Value '前月残高
							.now_mon = prRec1.Fields("sTZN").Value '当月残高
							.car_uriage = prRec2.Fields("SYA").Value '車両売上額
							.god_uriage = prRec2.Fields("FUB").Value '付属品・部品売上額
							.kou_uriage = prRec2.Fields("KOU").Value '工賃
							.toa_uriage = prRec2.Fields("TOA").Value '登録諸費用Ａ
							.tob_uroage = prRec2.Fields("TOB").Value '登録諸費用Ｂ
							.cho_uriage = prRec2.Fields("sCHO").Value '調整額
							.tax_uriage = prRec2.Fields("TAX").Value '消費税
							.uriage_kei = prRec2.Fields("sUSUM").Value '売上合計
							.mny_nyukin = prRec3.Fields("GEN").Value '現金
							.cur_nyukin = prRec3.Fields("CUR").Value 'クレジット
							.etc_nyukin = prRec3.Fields("ETC").Value 'その他
							.shi_nyukin = prRec3.Fields("SHI").Value '下取
							.kai_nyukin = prRec3.Fields("KAI").Value '回収値引
							.nyukin_kei = prRec3.Fields("sNSUM").Value '入金合計
						End With
					End If
					'///// 2002/2/1 修正-S /////
					'' 
					'' '###INSERT 2001/12/18(S)###
					'' '###INSERT 2001/12/18(E)###
				End If
				prRec1.MoveNext()
			Next
		Next
		'///// 2002/2/1 修正-E /////

		'-----レコードセットの解放-----
		prRec1.Close()
		prRec1 = Nothing
		prRec2.Close()
		prRec2 = Nothing
		prRec3.Close()
		prRec3 = Nothing
		'###INSERT 2001/12/18(S)###
		prRecA.Close()
		prRecA = Nothing
		'###INSERT 2001/12/18(E)###
		
		'-----エラーチェック-----
		If Err.Number <> 0 Then
			'###2002/06/03 INSERT(S)###
			'集計中メッセージのアンロード
			Unload6(WaitForm)
			'###2002/06/03 INSERT(E)###
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Get_UriageEdit", CStr(Err.Number), "売上・売掛金データ格納１エラー")
			Erase6(Printdata1)
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Exit Function
		End If

		'-----出力レコード件数の取得-----
		prROW = RowCnt
		
		'-----出力レコード件数ゼロ時は、処理を抜ける-----
		'処理の扱いは正常終了とする。
		If prROW = 0 Then
			Return SUCCESS
		End If
		
		'-----ヘッダー部/フッター部情報の取得-----
		With Printdata2
			.HFcst_cd = "合計" 'お客様コード
			.HFstorenm = gStoreCD & "-" & gStoreNM '販売店名
			.HFyearmon = Format6(gGetDate, "YYYY/M") '集計年月
		End With
		
		'-----エラーチェック-----
		If Err.Number <> 0 Then
			'###2002/06/03 INSERT(S)###
			'集計中メッセージのアンロード
			Unload6(WaitForm)
			'###2002/06/03 INSERT(E)###
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Get_UriageEdit", CStr(Err.Number), "売上・売掛金データ格納２エラー")
			Erase6(Printdata1)
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Exit Function
		End If
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データの出力を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function Out_UriageData(ByRef prROW As Integer) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim wkCnt As Integer 'データ件数
		Dim ClassObj As Object = Nothing 'クラスオブジェクト
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly

		'-----印刷対象ファイル存在のチェック-----
		'印刷データゼロ件時は、処理を行なわずに正常終了する
		If prROW = 0 Then
			Call ZZ00_Com.com_showMessage("K000I04", Myhwnd, IntBtn)
			Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
			Return SUCCESS
		End If
		
		'-----初期化-----
		Out_UriageData = FAILURE
		
		'-----共通関数クラスオブジェクトの生成-----
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassObj = asm.CreateInstance("hitossub.Kj10001")
        'ClassObj = CreateObject6("hitossub.Kj10001")
        ' MODIFIED yamano END

		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "OUT_UriageData", CStr(Err.Number), "印刷ファイル選択画面表示エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			ClassObj = Nothing
            asm = Nothing
            Exit Function
		End If
		
		'-----印刷ファイル選択画面呼出-----
		Ret = ClassObj.KJ10_FormOpen(ZZ00_Com, "UKU") '印刷ファイル選択画面呼出
		gPrintFile = ClassObj.o_Print_nm '印刷ファイル名取得
		gPrintFileCD = ClassObj.o_Csv_flg '印刷ファイル識別取得(帳票/CSV)
		
		'オブジェクトの解放
		ClassObj = Nothing
        asm = Nothing

		'エラーチェック
		If Ret <> SUCCESS Then
			Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
			Exit Function
		End If
		
		'-----印刷ファイル選択有無の確認-----
		'印刷ファイルが選択されていなければ、画面を活性にして処理を抜ける
		If gPrintFile = "" Then
			Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
			Exit Function
		End If
		
		'-----共通関数クラスオブジェクトの生成-----
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassObj = asm.CreateInstance("hitossub.Report")
        'ClassObj = CreateObject6("hitossub.Report")
        ' MODIFIED yamano END

		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "Out_UriageData", CStr(Err.Number), "印刷ファイルオブジェクト生成エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			ClassObj = Nothing
            asm = Nothing
            Exit Function
		End If
		
		'-----印刷ファイル出力関数呼出-----
		'出力パラメタ（共通関数オブジェクト,ファイル名,ヘッダー・フッター部,
		'             データ部,ＣＳＶ識別）
		Ret = ClassObj.UKU_Print(ZZ00_Com, gPrintFile, Printdata2, Printdata1, gPrintFileCD)
		
		'-----オブジェクトの解放/変数の初期化-----
		ClassObj = Nothing
        asm = Nothing
        gPrintFile = ""
		gPrintFileCD = 0
		
		'-----配列のクリア-----
		Erase6(Printdata1)
		
		'-----エラーチェック-----
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Out_UriageData", CStr(Err.Number), "売上・売掛金データ出力エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Exit Function
		End If
		
		'-----画面の活性化-----
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   預り金Ｂ理表データの印刷の制御を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub ReportOUT_AZUKARI()
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim prREC As ADODB.RecordSet 'レコードセットオブジェクト


        '-----不要な預り金Ｂ管理表データの削除を行なう-----
        Call DataPach_AzukariData()

		'-----印刷実行時間の取得-----
		gPrintDate = Format6(Now, "YYYY/MM/DD HH:NN:SS")
		
		'-----集計対象月の取得-----
		gGetDate = cboDate(1).Text
		gBefDate = DateAdd6("m", -1, gGetDate)
		gBefDate = Format6(gBefDate, "YYYY/MM")
		
		'-----印刷データ取得関数-----
		Ret = Get_AzukariData(prREC)
		
		'エラーチェック
		If Ret <> SUCCESS Then
			Exit Sub
		End If
		
		'-----印刷データ出力処理-----
		Ret = Out_AzukariData(prREC)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   預り金Ｂ管理表データの取得を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   prGoukei    , O ,    預り金Ｂ合計値
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function Get_AzukariData(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT " 'ＳＱＬ文
		Dim strSORT As String = "sDptDate,cst_cd" 'ＳＯＲＴ文
		Dim wkRec As ADODB.RecordSet 'レコードセット
		
		'-----画面の制御（フォームの非活性）-----
		Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)
		
		'-----初期化-----
		Get_AzukariData = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'ＳＱＬパラメータ作成
		'*****自賠責発行からの預り金Ｂ管理テーブル更新の対応****************************
		'自賠責発行から預り金Ｂ管理ＴＢＬにデータが登録された場合は、
		'お客様名を自賠責発行ＴＢＬから取得する。
		'取得方法
		'  ご商談番号の先頭１文字目が,G(製品)、R(修理)、Q(ｸｲｯｸ)でないものを自賠責とする。
		
		strSQL = strSQL & "FORMAT(TTB_DPTMNG.dpt_date,'yyyy/mm/dd') AS sDptDate,"
		strSQL &= "TTB_DPTMNG.cst_cd,"
		strSQL &= "IIF(LEFT(TTB_DPTMNG.bsn_cd,1) = 'G',sName1,"
		strSQL &= "IIF(LEFT(TTB_DPTMNG.bsn_cd,1) = 'R',sName1,"
		strSQL &= "IIF(LEFT(TTB_DPTMNG.bsn_cd,1) = 'Q',sName1,sName2))) AS sName,"
		strSQL &= "TTB_DPTMNG.bsn_cd,"
		strSQL &= "TTB_DPTMNG.dpt_nm,"
		'///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_S/////
		strSQL &= "TTB_DPTMNG.dpt_amt, "
		strSQL &= "TTB_RPRSTD.rpr_qcktypecd "
		strSQL &= "FROM (((TTB_DPTMNG "
		strSQL &= "LEFT JOIN "
		strSQL = strSQL & "(SELECT cst_cd,(IIF(ISNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1)+ '　' +IIF(ISNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1)) AS sName1 "
		strSQL &= "FROM TTB_CSTSTD) AS TBL1 "
		strSQL &= "ON TTB_DPTMNG.cst_cd = TBL1.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cal_cd, cst_name AS sName2 "
		strSQL &= "FROM HTB_CALPUB) AS TBL2 "
		strSQL &= "ON TTB_DPTMNG.bsn_cd = TBL2.cal_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "TTB_RPRSTD "
		strSQL &= "ON TTB_DPTMNG.bsn_cd = TTB_RPRSTD.bsn_cd "
		strSQL &= ") "
		'///// 2002/11/12 江崎 Ver2.01 調整項目No121、122対応_E/////
		strSQL &= "WHERE "
		strSQL &= "TTB_DPTMNG.del_flg = 0 AND "
		strSQL = strSQL & "(((Format(TTB_DPTMNG.dpt_date,'yyyymm')) = Format('" & gGetDate & "','yyyymm')))"
		
		'*******************************************************************************
		
		'ＳＯＲＴパラメータ作成（預り年月日＋お客様コード）
		
		'-----印刷データ取得ＳＱＬ発行-----
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, prREC)
		
		'エラーチェック処理
		Select Case Ret
			Case 1 'データゼロ件時
				Call ZZ00_Com.com_showMessage("K000I04", Myhwnd, IntBtn)
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
				prREC = Nothing
				Exit Function
			Case 2, 3 'データベースエラー発生時
				Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_AzukariData", Ret, "預り金Ｂデータ取得ＤＢエラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prREC = Nothing
				Exit Function
		End Select
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   預り金Ｂ管理表データの取得を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       ,I/O,    預り金Ｂ管理表データレコードセット
	'   prGoukei    , I ,    預り金Ｂ合計値
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function Out_AzukariData(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim strSORT As String = "" 'ＳＯＲＴ文
		Dim wkRec As ADODB.RecordSet 'レコードセット

        ' MODIFIED yamano CreateObject -> assembly.load
        Dim asm As System.Reflection.Assembly
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        Dim ClassObj As Object = asm.CreateInstance("hitossub.Report")
        'Dim ClassObj As Object = CreateObject6("hitossub.Report") 'クラスオブジェクト

        Dim wkGetDate As String = "" 'ゼロサプレス用日付格納
		
		'-----初期化-----
		Out_AzukariData = FAILURE
		
		'-----共通関数クラスオブジェクトの生成-----
		
		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "Out_AzukariData", CStr(Err.Number), "印刷ファイルオブジェクト生成エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			ClassObj = Nothing
			Exit Function
		End If
		
		'-----集計年月のゼロサプレスを行なう-----
		wkGetDate = Format6(gGetDate, "YYYY/M")
		
		'-----印刷ファイル出力関数呼出-----
		'出力パラメタ（共通関数オブジェクト,販売店名,集計年月,印刷データ）
		Ret = ClassObj.UKA_Print(ZZ00_Com, gStoreCD & "-" & gStoreNM, wkGetDate, prREC)
		
		'-----オブジェクト/レコードセットの解放-----
		ClassObj = Nothing
		prREC.Close()
		prREC = Nothing
		
		'-----エラーチェック-----
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Out_AzukariData", CStr(Err.Number), "預り金Ｂデータ出力エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Exit Function
		End If
		
		'-----処理終了-----
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		Return SUCCESS
		
	End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   不要な預り金Ｂ管理表データの削除を行なう
    '   Ver5.31のバグ(クイック売上時に預り金Ｂを登録すると空白行も登録される)のデータパッチ
    'ﾊﾟﾗﾒｰﾀ
    '   prRec       , O ,    預り金Ｂ管理表データレコードセット
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2014/04/03   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function DataPach_AzukariData() As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim strSQL As String 'ＳＱＬ文

        '-----画面の制御（フォームの非活性）-----
        Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)

        '-----初期化-----
        DataPach_AzukariData = FAILURE

        '-----印刷データ取得ＳＱＬ作成-----
        'ＳＱＬパラメータ作成
        strSQL = "DELETE FROM TTB_DPTMNG "
        strSQL &= "WHERE dpt_date >= #2014/01/01# "
        strSQL &= "  AND LEFT(bsn_cd, 1) = 'Q' "
        strSQL &= "  AND dpt_nm Is Null "

        '-----削除実行-----
        SysDb.BeginTrans()
        SysDb.Execute(strSQL)

        'エラーチェック処理
        If Err.Number <> 0 Then
            SysDb.RollbackTrans()
            Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "DataPach_AzukariData", Err.Number, "預り金Ｂデータパッチエラー")
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Function
        End If

        'データコミット
        SysDb.CommitTrans()

        '-----処理終了-----
        Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   文字列にカンマの有無を判定する
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   strMOJI     , I ,    検索対象文字列
    '   戻り値      , O ,    True:カンマあり False：カンマなし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
	Private Function ChkComma(ByVal strMOJI As String) As Boolean
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim wkMOJI As String = strMOJI '検索文字列
		Dim wkCnt As Short = InStr(wkMOJI, ",") 'カンマの個数
		
		'-----文字列の取得-----
		
		'-----カンマチェック-----
		
		'-----戻り値-----
		If wkCnt = 0 Then
			Return False
		Else
			Return True
		End If
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データ残高算出処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'   2002/02/01   お客様カナを取得するように変更
	'---------------------------------------------------------------------------------------------------
	Private Function Get_UriageSum1(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT TBL1.cst_cd,sCSTNM,sCSTKANA, 0 AS sZZN,(TKR-TKS) AS sTZN " 'ＳＱＬ文
		Dim strSORT As String = "cst_cd" 'ＳＯＲＴ文
		
		'-----画面の制御（フォームの非活性）-----
		Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)
		
		'-----初期化-----
		Get_UriageSum1 = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'ＳＱＬパラメータ作成
		'お客様コード,お客様氏名,前月残高,当月残高
		
		'///// 2002/2/1 修正-S /////
		'お客様カナを取得するように修正
		'///// 2002/2/1 修正-E /////
		
		strSQL &= "FROM "
		strSQL &= "((((SELECT cst_cd FROM "
		strSQL &= "(SELECT cst_cd FROM TTB_TRDINFMNG "
		strSQL &= "UNION "
		strSQL &= "(SELECT cst_cd FROM TTB_DEPTALL)) "
		strSQL &= "GROUP BY cst_cd) AS TBL1 "
		strSQL &= "LEFT JOIN " 'お客様コード/お客様氏名
		'///// 2002/3/1 修正-S /////
		'お客様カナを取得するように修正
		strSQL = strSQL & "(SELECT cst_cd ,(IIF(ISNull(TTB_CSTSTD.cst_fstname1),'',TTB_CSTSTD.cst_fstname1) " & "+ '　' +" & "IIF(ISNull(TTB_CSTSTD.cst_lstname1),'',TTB_CSTSTD.cst_lstname1)) AS sCSTNM, " & "(IIF(ISNull(TTB_CSTSTD.cst_fstname2),'',TTB_CSTSTD.cst_fstname2) + " & "IIF(ISNull(TTB_CSTSTD.cst_lstname2),'',TTB_CSTSTD.cst_lstname2)) AS sCSTKANA "
		'///// 2002/2/1 修正-E /////
		strSQL &= "FROM TTB_CSTSTD) AS TBL2 "
		strSQL &= "ON TBL1.cst_cd = TBL2.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(buycrd_amt)),0,sum(buycrd_amt)) AS TKR " '当月借方合計
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE buycrd_cd IN (1031,1032,1033,1039) "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL3 "
		strSQL &= "ON TBL1.cst_cd = TBL3.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS TKS " '当月貸方合計
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE  slscrd_cd IN (1031,1032,1033,1039) "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL4 "
		strSQL &= "ON TBL1.cst_cd = TBL4.cst_cd "
		strSQL &= ")"
		
		'ＳＯＲＴパラメータ作成（お客様コード）
		
		'-----印刷データ取得ＳＱＬ発行-----
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, prREC)
		
		'エラーチェック処理
		Select Case Ret
			Case 1 'データゼロ件時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000I04", Myhwnd, IntBtn)
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
				prREC = Nothing
				Exit Function
			Case 2, 3 'データベースエラー発生時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum1", Ret, "売上・売掛金データ取得エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prREC = Nothing
				Exit Function
		End Select
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データ売上合計算出処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function Get_UriageSum2(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT " 'ＳＱＬ文
		Dim strSORT As String = "cst_cd" 'ＳＯＲＴ文
		
		'-----初期化-----
		Get_UriageSum2 = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'ＳＱＬパラメータ作成
		'車両売上額,付属品・部品売上額,工賃,登録諸費用Ａ,登録諸費用Ｂ,調整額,消費税,売上合計
		'*****注意事項*****
		'調整額と値引額は、貸方のマイナス金額として扱う
		'*****************
		
		strSQL = strSQL & "TBL1.cst_cd,SYA,FUB,KOU,TOA,TOB,(CHO+NEB) AS sCHO,"
		strSQL = strSQL & "TAX,(SYA+FUB+KOU+TOA+TOB+sCHO+TAX) AS sUSUM " '売上合計
		strSQL &= "FROM "
		strSQL &= "(((((((((SELECT cst_cd FROM"
		strSQL &= "(SELECT cst_cd FROM TTB_TRDINFMNG "
		strSQL &= "UNION "
		strSQL &= "(SELECT cst_cd FROM TTB_DEPTALL)) "
		strSQL &= "GROUP BY cst_cd) AS TBL1 "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS SYA " '車両売上額
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd IN (4011,4012,4013,4014,4015,4016,4017,4018,4019,4020) "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL2 "
		strSQL &= "ON TBL1.cst_cd = TBL2.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS FUB " '付属品・部品売上額
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd IN (4031,4041,4051) "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL3 "
		strSQL &= "ON TBL1.cst_cd = TBL3.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS KOU " '工賃
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 4061 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL4 "
		strSQL &= "ON TBL1.cst_cd = TBL4.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS TOA " '登録諸費用Ａ
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 4071 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL5 "
		strSQL &= "ON TBL1.cst_cd = TBL5.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS TOB " '登録諸費用Ｂ
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 4072 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL6 "
		strSQL &= "ON TBL1.cst_cd = TBL6.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS CHO " '調整額
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 4212 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL7 "
		strSQL &= "ON TBL1.cst_cd = TBL7.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS NEB " '車両本体値引額
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 4211 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL8 "
		strSQL &= "ON TBL1.cst_cd = TBL8.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS TAX " '消費税
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 2111 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL9 "
		strSQL &= "ON TBL1.cst_cd = TBL9.cst_cd "
		strSQL &= ") "
		
		'ＳＯＲＴパラメータ作成（お客様コード）
		
		'-----印刷データ取得ＳＱＬ発行-----
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, prREC)
		
		'エラーチェック処理
		Select Case Ret
			Case 1 'データゼロ件時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000I04", Myhwnd, IntBtn)
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
				prREC = Nothing
				Exit Function
			Case 2, 3 'データベースエラー発生時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum2", Ret, "売上・売掛金データ取得エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prREC = Nothing
				Exit Function
		End Select
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データ入金合計算出処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function Get_UriageSum3(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT " 'ＳＱＬ文
		Dim strSORT As String = "cst_cd" 'ＳＯＲＴ文
		
		'-----初期化-----
		Get_UriageSum3 = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'ＳＱＬパラメータ作成
		'現金,クレジット,その他,下取,回収値引,入金合計
		'*****注意事項*****
		'回収値引は現金入金扱いとして処理するため、入金の現金額を算出する場合は、
		'現金入金から回収値引をマイナスして算出する
		'*****************
		
		strSQL = strSQL & "TBL1.cst_cd,(GEN1-KAI) AS GEN,CUR,ETC,SHI,KAI,"
		strSQL = strSQL & "((GEN1-KAI)+CUR+ETC+SHI+KAI) AS sNSUM " '入金合計
		strSQL &= "FROM "
		strSQL &= "((((((SELECT cst_cd FROM"
		strSQL &= "(SELECT cst_cd FROM TTB_TRDINFMNG "
		strSQL &= "UNION "
		strSQL &= "(SELECT cst_cd FROM TTB_DEPTALL)) "
		strSQL &= "GROUP BY cst_cd) AS TBL1 "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS GEN1 " '現金
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 1031 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL2 "
		strSQL &= "ON TBL1.cst_cd = TBL2.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS CUR " 'クレジット
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 1032 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL3 "
		strSQL &= "ON TBL1.cst_cd = TBL3.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS ETC " 'その他
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 1039 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL4 "
		strSQL &= "ON TBL1.cst_cd = TBL4.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS SHI " '下取
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE slscrd_cd = 1033 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL5 "
		strSQL &= "ON TBL1.cst_cd = TBL5.cst_cd "
		strSQL &= ") "
		strSQL &= "LEFT JOIN "
		strSQL &= "(SELECT cst_cd, IIF(ISNULL(sum(buycrd_amt)),0,sum(buycrd_amt)) AS KAI " '回収値引
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE buycrd_cd = 5211 "
		strSQL &= "AND spr1='0' "
		strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM') "
		strSQL &= "GROUP BY cst_cd) AS TBL6 "
		strSQL &= "ON TBL1.cst_cd = TBL6.cst_cd "
		strSQL &= ") "
		
		'ＳＯＲＴパラメータ作成（お客様コード）
		
		'-----印刷データ取得ＳＱＬ発行-----
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, prREC)
		
		'エラーチェック処理
		Select Case Ret
			Case 1 'データゼロ件時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000I04", Myhwnd, IntBtn)
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
				prREC = Nothing
				Exit Function
			Case 2, 3 'データベースエラー発生時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum3", Ret, "売上・売掛金データ取得エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prREC = Nothing
				Exit Function
		End Select
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データ前月残高取得
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/12/13   新規作成
	'   2002/02/01   お客様のカナを取得するように変更
	'---------------------------------------------------------------------------------------------------
	Public Function Get_UriageSum4(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim strSORT As String = "" 'ＳＯＲＴ文
		Dim strCstcd As String = "" 'お客様コード
		Dim GetUrizanData As frmUK21.DEPTALL_DATA '売掛残高テーブル構造体
		Dim rsOBJ As ADODB.RecordSet 'レコードセットオブジェクト
		Dim rsMak As ADODB.RecordSet = New ADODB.RecordSet() '作成レコードセット
		Dim MaxKanriNo As String = "" '取引管理番号
		Dim ZenGetsuZan As Decimal '前月残高
		Dim wkKari As Decimal '前月借方
		
		'-----初期化-----
		Get_UriageSum4 = FAILURE
		
		'-----レコードセットを作成する
		
		With rsMak
            .Fields.Append("cst_cd", ADODB.DataTypeEnum.adChar, 11)
            .Fields.Append("sCSTNM", ADODB.DataTypeEnum.adVarChar, 255)
            .Fields.Append("sZZN", ADODB.DataTypeEnum.adCurrency)
            .Fields.Append("sTZN", ADODB.DataTypeEnum.adCurrency)
            '///// 2002/2/1 修正-S /////
            .Fields.Append("sCSTKANA", ADODB.DataTypeEnum.adVarChar, 255)
            .CursorLocation = ADODB.CursorLocationEnum.adUseClient
			'///// 2002/2/1 修正-E /////
			.Open()
		End With
		
		'>>>>>>>>>>>>>>>>
		'繰り返し処理開始
		'>>>>>>>>>>>>>>>>
		'-----パラメータに存在するお客様分繰り返す
		Do Until prREC.EOF = True
			DoEvents6()
			
			'お客様コードの取得
			strCstcd = prREC.Fields("cst_cd").Value
			
			'**************************************************
			'*  売掛残高管理テーブルよりデータ取得
			'**************************************************
			'----売掛残高管理テーブルより売掛残高を取得
			strSQL = "SELECT * "
			strSQL &= "FROM TTB_DEPTALL "
			strSQL &= "WHERE "
			strSQL = strSQL & "cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " "
			
			'----売掛金残高取得ＳＱＬの発行
			Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rsOBJ)
			
			'ＤＢエラーチェック処理
			Select Case Ret
				Case 0 '正常処理
					With GetUrizanData
						.m_bus_code = rsOBJ.Fields("bus_code").Value
						.m_dept_all = rsOBJ.Fields("dept_all").Value
					End With
				Case 1 'データゼロ件時
					With GetUrizanData
						.m_bus_code = ""
						.m_dept_all = 0
					End With
				Case 2, 3 'データベースエラー発生時
					'###2002/06/03 INSERT(S)###
					'集計中メッセージのアンロード
					Unload6(WaitForm)
					'###2002/06/03 INSERT(E)###
					Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum4", Ret, "売掛残高管理テーブルデータ取得エラー")
					Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
					rsMak = Nothing
					rsOBJ = Nothing
					Exit Function
			End Select
			
			'-----オブジェクトの解放
			rsOBJ = Nothing
			
			'**************************************************
			'*  取引管理ＴＢＬの最大取引管理番号を取得
			'**************************************************
			'///// 2002/1/21 修正-S 管理年月判断方法の変更 /////
			If cboDate(0).Text < Format6(strStoreINF.prCtldate, "0000/00") Then '管理年月以外を選択時
				'///// 2002/1/21 修正-E 管理年月判断方法の変更 /////
				
				'----管理年月でない集計年月が指定された場合のみ行う処理
				'管理年月でない集計年月が指定された場合、売掛残高テーブルに
				'すでに指定した月の売掛残高分が、反映されている可能性があるので、
				'取引管理番号より判断する
				
				'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
				'最大管理番号を[日付]+[管理番号]に変更
				strSQL = "SELECT MAX(FORMAT(trd_date,'YYYYMMDD') & trdmng_cd) AS MaxNo "
				strSQL &= "FROM TTB_TRDINFMNG "
				strSQL &= "WHERE "
				strSQL = strSQL & "cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " AND "
				strSQL = strSQL & "FORMAT(trd_date,'YYYYMM') = FORMAT('" & gGetDate & "','YYYYMM')"
				'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
				
				Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rsOBJ)
				
				'ＤＢエラーチェック処理
				Select Case Ret
					Case 0 '正常処理
						If IsNull6(rsOBJ.Fields("MaxNo").Value) = True Then
							MaxKanriNo = ""
							'最大管理番号[日付]+[取引管理番号]
						Else
							MaxKanriNo = rsOBJ.Fields("MaxNo").Value
						End If
					Case 1 'データゼロ件時
						MaxKanriNo = ""
					Case 2, 3 'データベースエラー発生時
						'###2002/06/03 INSERT(S)###
						'集計中メッセージのアンロード
						Unload6(WaitForm)
						'###2002/06/03 INSERT(E)###
						Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum4", Ret, "取引管理番号取得エラー")
						Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
						rsMak = Nothing
						rsOBJ = Nothing
						Exit Function
				End Select
				
				'-----オブジェクトの解放
				rsOBJ = Nothing
			End If
			
			'**************************************************
			'*  取引管理テーブルよりデータ取得
			'**************************************************
			'----取引管理テーブルより売掛残高を取得
			'取得データ＝お客様コード,前月残高
			'///// 2002/06/03 故障HIT2-0014 修正-S /////
			
			'-----前月借方合計算出ＳＱＬ生成
			strSQL = "SELECT IIF(ISNULL(sum(buycrd_amt)),0,sum(buycrd_amt)) AS ZKR " '前月借方合計
			strSQL &= "FROM TTB_TRDINFMNG "
			strSQL = strSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " "
			
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
			'最大管理番号を[日付]+[取引管理番号]に変更
			'売掛残高管理テーブルにデータが存在した場合、売掛残高を管理している
			'取引番号以降の売掛金残高を算出する
			If GetUrizanData.m_bus_code <> "" Then
				strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd > '" & GetUrizanData.m_bus_code & "' "
			End If
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
			strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') <= FORMAT('" & gBefDate & "','YYYYMM') "
			strSQL &= "AND buycrd_cd IN (1031,1032,1033,1039) "
			strSQL &= "AND spr1='0' "
			
			'-----前月借方合計データ取得ＳＱＬ発行-----
			Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsOBJ)
			
			'エラーチェック処理
			Select Case Ret
				Case 0 '正常終了
					wkKari = rsOBJ.Fields("ZKR").Value
				Case 1 'データゼロ件時
					wkKari = 0
				Case 2, 3 'データベースエラー発生時
					'###2002/06/03 INSERT(S)###
					'集計中メッセージのアンロード
					Unload6(WaitForm)
					'###2002/06/03 INSERT(E)###
					Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum4", Ret, "売上・売掛金データ取得エラー")
					Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
					rsMak = Nothing
					rsOBJ = Nothing
					Exit Function
			End Select
			
			rsOBJ = Nothing
			
			'-----前月貸方合計算出ＳＱＬ生成
			strSQL = "SELECT IIF(ISNULL(sum(slscrd_amt)),0,sum(slscrd_amt)) AS ZKS " '前月貸方合計
			strSQL &= "FROM TTB_TRDINFMNG "
			strSQL = strSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " "
			
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
			'最大管理番号を[日付]+[取引管理番号]に変更
			'売掛残高管理テーブルにデータが存在した場合、売掛残高を管理している
			'取引番号以降の売掛金残高を算出する
			If GetUrizanData.m_bus_code <> "" Then
				strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd > '" & GetUrizanData.m_bus_code & "' "
			End If
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
			strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMM') <= FORMAT('" & gBefDate & "','YYYYMM') "
			strSQL &= "AND  slscrd_cd IN (1031,1032,1033,1039) "
			strSQL &= "AND spr1='0' "
			
			'-----前月借方合計データ取得ＳＱＬ発行-----
			Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, rsOBJ)
			
			'エラーチェック処理
			Select Case Ret
				Case 0 '正常終了
					ZenGetsuZan = wkKari - rsOBJ.Fields("ZKS").Value
				Case 1 'データゼロ件時
					ZenGetsuZan = wkKari
				Case 2, 3 'データベースエラー発生時
					'###2002/06/03 INSERT(S)###
					'集計中メッセージのアンロード
					Unload6(WaitForm)
					'###2002/06/03 INSERT(E)###
					Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSum4", Ret, "売上・売掛金データ取得エラー")
					Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
					rsMak = Nothing
					rsOBJ = Nothing
					Exit Function
			End Select
			
			rsOBJ = Nothing
			
			'///// 2002/06/03 故障HIT2-0014 修正-E /////
			
			'**************************************************
			'*  印刷用レコードセットの生成
			'**************************************************
			'-----前月残高を生成レコードセットに設定する
			'-----------------------------------------------------------------
			'|      締め月までの取引管理番号と売掛残高テーブルの
			'|      取引管理番号が等しい時は、売掛残高テーブルに
			'|      指定月分の売掛残高が、反映されているので、
			'|      その分、当月分をマイナスする
			'-----------------------------------------------------------------
			With rsMak
				.AddNew()
				.Fields("cst_cd").Value = prREC.Fields("cst_cd").Value
				.Fields("sCSTNM").Value = prREC.Fields("sCSTNM").Value
				'///// 2002/2/1 修正-S /////
				.Fields("sCSTKANA").Value = prREC.Fields("sCSTKANA").Value
				'///// 2002/2/1 修正-E /////
				.Fields("sTZN").Value = prREC.Fields("sTZN").Value
				
				'                If cboDate(0).ListIndex <> 2 Then                    '管理年月または+1月を指定
				'///// 2002/1/21 修正-S 管理年月判断方法の変更 /////
				If cboDate(0).Text >= Format6(strStoreINF.prCtldate, "0000/00") Then '管理年月を指定
					.Fields("sZZN").Value = GetUrizanData.m_dept_all + ZenGetsuZan
				Else '管理年月でない方(締められた月)を指定
					'///// 2002/1/21 修正-E 管理年月判断方法の変更 /////
					If GetUrizanData.m_bus_code = MaxKanriNo Then '最大値と管理番号が等しいときは、残高計算実行済
						.Fields("sZZN").Value = GetUrizanData.m_dept_all + ZenGetsuZan - prREC.Fields("sTZN").Value
					Else '最大値と管理番号が等しくないときは、残高計算実行未
						.Fields("sZZN").Value = GetUrizanData.m_dept_all + ZenGetsuZan
					End If
				End If
				'###2001/12/18 INSERT(S)###
				'当月残に前月算を加算するように修正
				.Fields("sTZN").Value += .Fields("sZZN").Value
				'###2001/12/18 INSERT(E)###
				.Update()
			End With
			
			prREC.MoveNext()
			
			If Err.Number <> 0 Then
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK21", "Get_UriageSum4", Ret, "売上・売掛金データ設定エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				Exit Function
			End If
		Loop
		'>>>>>>>>>>>>>>>>
		'繰り返し処理終了
		'>>>>>>>>>>>>>>>>
		
		'-----作成したレコードセットをパラメータとして返す
		prREC = Nothing
		prREC = rsMak
		rsMak = Nothing
		
		'-----終了処理
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   売上・売掛金管理表データ売上入金有無取得処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   prRec       , O ,    預り金Ｂ管理表データレコードセット
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	'###2001/12/18 INSERT(S)###
	Private Function Get_UriageSumA(ByRef prREC As ADODB.RecordSet) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "SELECT DISTINCT cst_cd " & "FROM TTB_TRDINFMNG " & "WHERE FORMAT$(trd_date,'YYYYMM') = '" & Format6(gGetDate, "YYYYMM") & "' " & " AND spr1='0' " 'ＳＱＬ文
		Dim strSORT As String = "cst_cd" 'ＳＯＲＴ文
		
		'-----初期化-----
		Get_UriageSumA = FAILURE
		
		'-----印刷データ取得ＳＱＬ作成-----
		'ＳＯＲＴパラメータ作成（お客様コード）
		
		'-----印刷データ取得ＳＱＬ発行-----
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, prREC)
		
		'エラーチェック処理
		Select Case Ret
			Case 2, 3 'データベースエラー発生時
				'###2002/06/03 INSERT(S)###
				'集計中メッセージのアンロード
				Unload6(WaitForm)
				'###2002/06/03 INSERT(E)###
				Call ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK21", "Get_UriageSumA", Ret, "売上・売掛金データ取得エラー")
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
				prREC = Nothing
				Exit Function
		End Select
		
		'-----処理終了-----
		Return SUCCESS
		
	End Function
	
	'###2001/12/18 INSERT(E)###
End Class
