' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmUK01

	'計算処理用変数
	Private curMaeZan As Decimal '前受金残高
	Private curUriZan As Decimal '売掛金合計

	'引継ぎ変数
	Private strNkCstcd As String = "" '入金処理で引き継ぐお客様コード
	Private strNkPaymng As String = "" '入金処理で引き継ぐ入金管理番号
	Private strNkRyoshu As String = "" '入金一覧照会に引き継ぐ領収書番号

	'最終更新日時取得変数
	Private datNyukinLastupdate As Date '入金管理テーブル
	Private datMaeukeLastupdate As Date '前受金テーブル
	
	Private lngFrm_PaymngRecCount As Integer '入金管理テーブルのレコード数を格納する

	'状態画面を表す変数
	Private intScnMode As Short '画面の状態（TOUROKUまたはSAKUJO)
	
	Private Const MY_FORM_ID As String = "UK01"
	'自画面ID
	Private ptSeikyu As hitossub.TYPE_UK12_SEIKYU '請求書出力用構造体
	Private msErrProc As String = "" 'エラー発生プロシージャ
	Private mlErrNumber As Integer 'エラー番号
	Private msErrNumber As String = "" 'エラー番号
	Private msErrDescription As String = "" 'エラー内容
	'///// 2002/02/18 追加-S /////
	'請求書明細出力
	Private Const PRI_SYOUSAI As Short = 1
	'請求書詳細印刷　0:印刷しない　1：印刷する
	'///// 2002/02/18 追加-E /////
	
    ' $TODO: MODIFIED NINOMIYA
    Public imNumIn As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Public imNumOut As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)

    '--------------------------------------
    '概要
    '入金処理：再計算関数（フォーカス取得時）
    '担当者
    '石田
    'ﾊﾟﾗﾒｰﾀ
    'Index     , I ,
    '履歴
    '  2001/10/19 新規作成
    '--------------------------------------
	Private Sub imNumIn_GotFocus(ByRef Index As Short)

		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 0
				If imNumIn(0).Value = 0 Then
					imNumIn(0).Value = vbNullString
				End If
			Case 1
				If imNumIn(1).Value = 0 Then
					imNumIn(1).Value = vbNullString
				End If
			Case 2
				If imNumIn(2).Value = 0 Then
					imNumIn(2).Value = vbNullString
				End If
			Case 3
				If imNumIn(3).Value = 0 Then
					imNumIn(3).Value = vbNullString
				End If
			Case 4
				If imNumIn(4).Value = 0 Then
					imNumIn(4).Value = vbNullString
				End If
			Case 5
				If imNumIn(5).Value = 0 Then
					imNumIn(5).Value = vbNullString
				End If
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：再計算関数（ロストフォーカス時）
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'Index     , I ,
	'履歴
	'  2001/10/19 新規作成
	'--------------------------------------
	Public Sub imNumIn_LostFocus(ByRef Index As Short)

		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'前受金充当額入力欄が入力不可の場合は、イベント処理を行わない
		If imNumIn(0).Enabled = False Then
			Exit Sub
		End If
		
		Select Case Index
			Case 0
                If imNumIn(0).Value = vbNullString Or imNumIn(0).Value Is Nothing Then
                    imNumIn(0).Value = 0
                End If
			Case 1
                If imNumIn(1).Value = vbNullString Or imNumIn(1).Value Is Nothing Then
                    imNumIn(1).Value = 0
                End If
			Case 2
                If imNumIn(2).Value = vbNullString Or imNumIn(2).Value Is Nothing Then
                    imNumIn(2).Value = 0
                End If
			Case 3
                If imNumIn(3).Value = vbNullString Or imNumIn(3).Value Is Nothing Then
                    imNumIn(3).Value = 0
                End If
			Case 4
                If imNumIn(4).Value = vbNullString Or imNumIn(4).Value Is Nothing Then
                    imNumIn(4).Value = 0
                End If
			Case 5
                If imNumIn(5).Value = vbNullString Or imNumIn(5).Value Is Nothing Then
                    imNumIn(5).Value = 0
                End If
		End Select
		
		Call Auto_Calc() '自動計算処理の呼出

	End Sub

	'--------------------------------------
	'概要
	'入金処理：ImNumberコントロールのマイナス記号をとる関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'Index       , I ,
	'KeyCode     , I ,
	'Shift       , I ,
	'履歴
	'  2001/10/25 新規作成
	'--------------------------------------
	Public Sub imNumIn_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)

		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()

        If VB.Left(imNumIn(Index).Text, 1) = "-" And Len6(imNumIn(Index).Text) = 2 And (KeyCode = 8 Or KeyCode = 46) Then
            imNumIn(Index).Clear()

        End If
		
    End Sub

    Private Sub frmUK01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

	'--------------------------------------
	'概要
	'入金処理：フォームロード
	'担当者
	'石田
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	
	Private Sub Form_Load() Handles MyBase.Load
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
        'GcNumberコントロール追加: Me.imNumOut = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imNumOut_000, imNumOut_001, imNumOut_002, imNumOut_003, imNumOut_004, imNumOut_005, imNumOut_006, imNumOut_007)
        Dim arrayN As GrapeCity.Win.Editors.GcNumber() = { _
            imNumOut_000, imNumOut_001, imNumOut_002, imNumOut_003, imNumOut_004, imNumOut_005, _
            imNumOut_006, imNumOut_007}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN
            imNumOut.Add(cb)
        Next
        'Me.imNumIn = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imNumIn_001, imNumIn_002, imNumIn_003, imNumIn_004, imNumIn_005, imNumIn_000)
        Dim arrayNi As GrapeCity.Win.Editors.GcNumber() = { _
            imNumIn_000, imNumIn_001, imNumIn_002, imNumIn_003, imNumIn_004, imNumIn_005}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayNi
            imNumIn.Add(cb)
        Next
        'キー入力イベント登録(imNumIn)
        ZZ00_Com.hitoscom_GcNumberList_KeyDown_register(imNumIn, New hitoscom.Common.hitoscom_GcNumberList_KeyDown_vb6(AddressOf Me.imNumIn_KeyDown))
        ZZ00_Com.hitoscom_GcNumberList_Gotfocus_register(imNumIn, New hitoscom.Common.hitoscom_GcNumberList_Gotfocus_vb6(AddressOf Me.imNumIn_GotFocus))
        ZZ00_Com.hitoscom_GcNumberList_Lostfocus_register(imNumIn, New hitoscom.Common.hitoscom_GcNumberList_Lostfocus_vb6(AddressOf Me.imNumIn_LostFocus))

        Dim Ret As Short 'リターンコード
		Dim blnFormOrOtherChk As Boolean = True 'フォームロード中か否かのチェック
		
		Dim i As Short 'ループ変数
		
		Dim strScnID As String = "" '画面遷移先IDを格納する
		Dim strErrScnID As String = "UK21" 'エラー時の画面遷移先IDを格納する
		Dim strSetENDPrmScn As String = "UK01" 'SetENDPrmの画面遷移先IDを格納する
		Dim blnScnChk As Boolean '入金処理画面の呼び出し元の識別(GetPrm関数)
		Dim IntBtn As Short

		'フォームロード内なのでTrueで初期化

		'引継ぎ情報より売掛業務内のパラメータ取得を行う：お客様コードと呼び出し元を取得
		Call GetPrm(strScnID, strNkCstcd, , , , , , blnScnChk)

		'遷移先画面を売掛管理メニューに設定
		'売掛管理メニュー
		
		'入金処理画面を呼び出す

		'遷移先IDをチェックし、Trueなら遷移先をメニュー画面に替える
		If blnScnChk = True Then
			
			'メインメニューに遷移
			strErrScnID = "MN02"
			
			'SetENDPrmの終了コードが７
			strSetENDPrmScn = "7"
			
		End If

		'オブジェクトの画像の取得
		
		'ホンダタイトル
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(strSetENDPrmScn)
			Call SetPrm(strErrScnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'機能説明アイコン
		For i = 0 To 3
			
			picInfo(i).Picture = ZZ00_Com.com_getPicture(9004)
			
		Next
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(strSetENDPrmScn)
			Call SetPrm(strErrScnID)
			Unload6(Me)
			Exit Sub
		End If

		'お客様選択ボタン
		Call ZZ00_Com.com_initSSCommand(cmdCusSel, 3005, "お客様情報を検索します。")
		
		'下取車入荷ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSita, 3700, "下取車入荷画面を表示します。")
		
		'前受金ボタン
		Call ZZ00_Com.com_initSSCommand(cmdMae, 3701, "前受金残高を表示します。")
		
		'ハードコピーボタン表示
		Call ZZ00_Com.com_initSSCommand(cmdHc, 9002, "表示中の画面を印刷します。")
		
		'入金情報検索ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSel, 700, "入金情報を検索します。")
		
		'請求明細照会ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSeimei, 701, "請求明細を照会します。")
		
		'入金情報登録ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSet, 702, "入金情報を登録します。")
		
		'入金情報削除ボタン
		Call ZZ00_Com.com_initSSCommand(cmdDel, 703, "入金情報を削除します。")
		
		'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(cmdReMenu, 9, "メニューへ戻ります。")

		'共通メニューボタン設定（共通関数）
		Call ZZ00_Com.com_initMenuBtn(cmdMenu, "UK01")
		
		'エラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(strSetENDPrmScn)
			Call SetPrm(strErrScnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'店舗情報の取得
		Ret = Get_StoreInf(nyStoreInf)
		
		'エラーチェック
		If Ret <> 0 Then
			Call SetENDPrm(strSetENDPrmScn)
			Call SetPrm(strErrScnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'///// 2002/1/31 追加-S /////
		'管理年月設定の確認
		If nyStoreInf.prCtldate = "" Then
			Call ZZ00_Com.com_showMessage("UK21E01", Me.hWnd, IntBtn)
			Call SetENDPrm("UK01")
			Call SetPrm(strErrScnID)
			Unload6(Me)
			Exit Sub
		End If
		'///// 2002/1/31 追加-E/////
		
		'引継情報にお客様コードがないとき、またはお客様コードが「上様」のとき
		If strNkCstcd = "" Or strNkCstcd = "99999999999" Then
			
			'ボタン非活性の設定
			Call BtnMode(NOCUST)
			
			'お客様情報表示の初期化
			Ret = CustSet(INITCUST, strNkCstcd, blnFormOrOtherChk)
			
			'入金管理番号を空白にする
			lblNyukin.Caption = ""
			
			'領収書番号を空白にする
			txtRyoshu.Text = ""
			
			'回収日を空白にする
			imKaishuDate.Value = ""
			
			'引継情報がお客様コードのみのとき
		Else
			
			'お客様情報の表示
			Ret = CustSet(OUTCUST, strNkCstcd, blnFormOrOtherChk)
			
			'エラー処理
			Select Case Ret
					
					'画面遷移中に他端末によりお客様基本テーブルの対象レコードが削除されたとき
				Case NORECORD
					
					'ボタン非活性の設定
					Call BtnMode(NOCUST)
					
					Exit Sub
					
					'システムエラー時
				Case FAILURE
					
					Call SetENDPrm(strSetENDPrmScn)
					Call SetPrm(strErrScnID)
					Unload6(Me)
					Exit Sub
					
			End Select

			'ボタン非活性の設定
			Call BtnMode(ONLYCUST)
			
			'表示項目の初期化
			Call initNumOut()
			
			'入力項目の初期化
			Call initNumIn()
			
			'入金管理番号を空白にする
			lblNyukin.Caption = ""
			
			'領収書番号を空白にする
			txtRyoshu.Text = ""
			
			'回収日を空白にする
			imKaishuDate.Value = ""
			
			'領収書番号にフォーカスを合せる
			'        txtRyoshu.SetFocus

			'前受金残高の取得と表示
			Ret = getMaeZan(strNkCstcd, curMaeZan, datMaeukeLastupdate, blnFormOrOtherChk)
			
			'エラー処理
			If Ret = FAILURE Then
				
				Call SetENDPrm(strSetENDPrmScn)
				Call SetPrm(strErrScnID)
				Unload6(Me)
				Exit Sub
				
			End If

			'各売掛金残高の取得と表示
			Ret = getUriZan(strNkCstcd, curUriZan, blnFormOrOtherChk)
			
			'エラー処理
			If Ret = FAILURE Then
				
				Call SetENDPrm(strSetENDPrmScn)
				Call SetPrm(strErrScnID)
				Unload6(Me)
				Exit Sub
				
			End If
			
			'入金管理テーブルレコード数取得関数を呼び出し、レコード数を格納する
			Ret = PaymngRcdCnt(strNkCstcd, lngFrm_PaymngRecCount)
			
			'10/31修正
			'エラー処理
			If Ret = FAILURE Then
				
				Call SetENDPrm(strSetENDPrmScn)
				Call SetPrm(strErrScnID)
				Unload6(Me)
				Exit Sub
				
			End If
			
		End If

		'表示データの取得
		gFrmUK01Data = Get_FrmUK01Data()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end

	End Sub

	'--------------------------------------
	'概要
	'入金処理：フォームアンロード
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'Cancel     , I ,
	'履歴
	'  2001/10/25 新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'-----オブジェクトのの解放-----
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：メニューボタンクリック
	'   画面内容の変更を確認してから選択された業務フォームに遷移する
	'   お客様情報管理が選択された場合は、業務規制を確認する
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'Index     , I ,
	'履歴
	'  2001/10/25 新規作成
	'--------------------------------------
	Private Sub cmdMenu_Click(ByRef Index As Short)
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim NextFormID As String = "" '遷移先画面ID
		Dim Myhwnd As Integer = Me.hWnd 'フォームハンドル
		Dim IntBtn As Short 'メッセージボタン返却値
		Dim chkflg As Short '入力チェックの結果を格納
		Dim NextFornNm As String = "" '遷移先画面名称
		
		'フォームハンドル取得
		
		'押下ボタン識別関数
		Ret = ZZ00_Com.com_MenuBtnClick(cmdMenu, "UK01", Index, NextFormID)
		
		If Ret <> SUCCESS Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK01", "cmdMenu_Click", CStr(Ret), "メニューボタン識別処理エラー")
			Exit Sub
		End If

		'登録ボタンが活性の状態なら各メニューボタン押下ごとにメニューチェックを行う（削除ボタン活性ならチェックは行わない）
		
		'/////業務間遷移変更に伴う遷移チェック変更 2001/12/15 修正-S/////
		
		'遷移先画面名称の取得
		Select Case NextFormID
			Case "KJ01"
				NextFornNm = "お客様情報設定画面"
			Case "SH01"
				NextFornNm = "製品商談画面"
			Case "SY01"
				NextFornNm = "修理商談画面"
			Case "BY01"
				NextFornNm = "部品用品クイックサービス画面"
		End Select
		
		'入力チェック関数を呼び出す
		Call InputChk(chkflg)
		
		'チェックで未登録情報があればメッセージを出す。
		
		If chkflg = OFF Then
			
			Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, IntBtn, NextFornNm)
			
			'押下された確認ボタンがキャンセルなら戻る
			If IntBtn = MsgBoxResult.Cancel Then
				
				Exit Sub
				
			End If
			
		End If

		'業務規制チェックを行い、業務認証されているかチェックする。
		Ret = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, NextFormID, Myhwnd)
		
		'認証ＮＧの場合、業務規制のメッセージを表示する。
		If Ret <> SUCCESS Then
			
			Call ZZ00_Com.com_showMessage("K000E15", Myhwnd, IntBtn)
			
			Exit Sub
			
		End If
		
		'お客様コードを引継パラメータとして渡す
		Call SetPrm(NextFormID, strNkCstcd, strNkPaymng)
		
		'/////業務間遷移変更に伴う遷移チェック変更 2001/12/15 修正-S/////
		
		'フォームのアンロード
		Unload6(Me)

	End Sub

	'--------------------------------------
	'概要
	'入金処理：メニューへ戻るボタンクリック
	'   画面内容の変更を確認してからフォームを閉じる
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	Private Sub cmdReMenu_Click() Handles cmdReMenu.Click
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim chkflg As Short '入力チェックの結果を格納
		Dim btnnum As Short '押下ボタン番号
		
		Call InputChk(chkflg)
		
		'チェックで未登録情報があればメッセージを出す。
		If chkflg = OFF Then
			
			Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, btnnum, "売掛管理メニュー")
			
			'押下された確認ボタンがキャンセルなら戻る
			If btnnum = MsgBoxResult.Cancel Then
				
				Exit Sub
				
			End If
			
		End If
		
		'売掛管理メニューへ戻る
		Call SetPrm("UK21")
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   [×]ボタンクリック処理
	'   パラメータ引継情報関数に売掛管理メニュー画面ＩＤを設定する。
	'担当者
	'   石田
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim chkflg As Short '入力チェックの結果を格納
		Dim btnnum As Short '押下ボタン番号

		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			
			Call InputChk(chkflg)
			
			If chkflg = OFF Then
				
				Call ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, btnnum, "売掛管理メニュー")
				
				'押下された確認ボタンがキャンセルなら戻る
				If btnnum = MsgBoxResult.Cancel Then
					Cancel = 1
					Exit Sub
				End If
				
			End If
			
			Call SetPrm("UK21")
			
		End If
		
	End Sub

	'------------------------------------
	'概要
	'   ハードコピーアイコンクリック処理
	'担当者
	'   石田
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/18   新規作成
	'------------------------------------
	Private Sub cmdHc_Click() Handles cmdHc.Click
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'変数定義
		Dim Ret As Short = ZZ00_Com.com_prtScreenImage
		
		'-----共通ハードコピー関数呼出-----

	End Sub

	'--------------------------------------
	'概要
	'入金処理：入金情報検索ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/23 新規作成
	'--------------------------------------
	
	Private Sub cmdSel_Click() Handles cmdSel.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号
		Dim strRtnChn As String = "" '入金一覧照会画面から返される値を格納する
		Dim strCmdSel_cstcd As String = "" '一時保持するお客様コード
		Dim wkFormId As String = "" '入金一覧照会画面から返されるフォームＩＤ
		
		'呼出元画面を非活性にする
		Me.Enabled = False
		
		'パラメータ設定関数を呼び出し、遷移先画面をセットする
		Call SetPrm("UK11A")
		
		'入金一覧照会画面を表示する
		frmUK11A.Show(1)
		
		'呼出元画面を活性にする
		Me.Enabled = True
		
		'遷移が成功したか否かを確認する
		Call GetENDPrm(strRtnChn)
		
		'遷移に失敗したらメッセージを出す
		If strRtnChn <> "" Then
			
			Call ZZ00_Com.com_showMessage("K000E26", Me.hWnd, btnnum, "入金一覧照会画面")
			Exit Sub
			
		End If
		
		'パラメータ取得関数を呼び出し、お客様コード、入金管理番号を取得する
		Call GetPrm(wkFormId, strCmdSel_cstcd, strNkPaymng)
		
		'お客様コードがなければ処理を抜ける（10/31修正）
		If strCmdSel_cstcd = "" Then
			
			Exit Sub
			
		Else
			
			strNkCstcd = strCmdSel_cstcd
			
		End If

		'お客様コードが「上様」のとき
		If strNkCstcd = "99999999999" Then
			
			'コントロール状態設定関数を呼び出す（お客様情報なしの状態）
			Call BtnMode(NOCUST)
			
			'お客様情報表示の初期化
			Ret = CustSet(INITCUST, strNkCstcd)
			
			'入金管理番号を空白にする
			lblNyukin.Caption = ""
			
			'領収書番号を空白にする
			txtRyoshu.Text = ""
			
			'回収日を空白にする
			imKaishuDate.Value = ""
			
			'前画面に戻らない
			gPrevFrmID = ""
			
			Exit Sub
			
		End If

		'お客様情報を再検索し画面に表示
		Ret = CustSet(OUTCUST, strNkCstcd)
		
		If Ret = NORECORD Then
			'お客様情報が無いときは処理を抜けて元の画面に戻る
			Exit Sub
			
		End If
		
		'エラー処理
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'入金情報を画面に表示する
		Ret = NyukinSet(strNkPaymng, datNyukinLastupdate)
		
		'遷移中に入金管理テーブルの表示対象レコードに削除フラグが立ったとき
		If Ret = PESSIMISTIC Then
			'
			Exit Sub
			
		End If
		
		'システムエラー時
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'前受金残高を表示する
		Ret = getMaeZan(strNkCstcd, curMaeZan, datMaeukeLastupdate)
		
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'各売掛金残高を表示する
		Ret = getUriZan(strNkCstcd, curUriZan)
		
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'入金管理テーブルレコード数取得関数を呼び出し、レコード数を格納する
		Ret = PaymngRcdCnt(strNkCstcd, lngFrm_PaymngRecCount)
		
		'エラー処理
		If Ret = FAILURE Then
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'コントロール状態設定関数を呼び出す（お客様コードあり、入金管理番号あり）
		Call BtnMode(CUSTANDNUM)

		'入金後差引き売掛金額を初期化する
		Me.imNumOut(7).Value = 0
		
		'入金管理番号のクリア
		strNkPaymng = ""
		
		'前画面に戻らない
		gPrevFrmID = ""
		
		'表示データの取得
		gFrmUK01Data = Get_FrmUK01Data()
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：請求明細照会ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/23 新規作成
	'--------------------------------------
	
	Private Sub cmdSeimei_Click() Handles cmdSeimei.Click
		
		Dim Ret As Short 'リターンコード
		Dim strRtnChn As String = "" '請求明細照会画面から返される値を格納する
		Dim btnnum As Short '押下ボタン番号
		Dim rsTmp As ADODB.RecordSet 'お客様情報取得用レコードセット
		Dim sSQL As String = ""
		Dim dtNow As Date 'システム日付
		Dim bIsLastDay As Boolean '末日であるかどうか
		Dim dtBillFrom As Date '請求期間（１ヵ月）の開始日
		Dim dtBillTo As Date '請求期間（１ヵ月）の終了日
		Dim nCstBillDay As Short 'お客様の請求書締め日
		Dim sBillNum As String = "" '請求書番号
		Dim nRet As Short
		Dim nRetButton As Short
		Dim sSeikyuDate As String = "" '請求日
		Dim oClassObj As Object = Nothing 'プレビュー画面参照用オブジェクト
		Dim sPrintName As String = "" '印刷ファイル名
		Dim oReportObj As Object = Nothing 'プレビュー画面参照用オブジェクト
		Dim rsCst As ADODB.RecordSet '作業用レコードセット
		Dim rsUriageNyukinMeisai As ADODB.RecordSet '請求売上入金明細
		Dim rsSeikyuMeisai As ADODB.RecordSet 'ご請求明細
		Dim nPrintFlg As Short '印刷有無
		Dim bCannotBillExist As Boolean '請求期間が無効の請求書の有無
		Dim cLastBillAmt As Decimal '前回請求額
		Dim cSlsAmt As Decimal '売上額(税込)
		Dim cTaxAmt As Decimal '内消費税
		Dim cPayAmt As Decimal '入金額
		Dim cCurBillAmt As Decimal '前回請求額
		Dim cUriCrdtAmt As Decimal '売掛クレジット
		Dim cUriOthAmt As Decimal '売掛その他
        Dim cUriTrdAmt As Decimal '売掛下取
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 S/////
        Dim cKazeiAmt As Decimal '課税対象額
        Dim cTaxFreeAmt As Decimal '非課税対象額
        '/////追加 2023/08/15 河内 Ver5.00 新規項目追加 E/////
        Dim lTrdCnt As Integer '取引レコード件数
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly

        'エラーのトラップと初期化
        On Error Resume Next
        Err.Clear()

        '呼出元画面を非活性にする
        Me.Enabled = False

        'システム日付取得
        dtNow = Now

        'ＤＢのセションを排他で接続し直す（請求書作成業務の規制のため）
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
            nRet = ZZ00_Com.com_showMessage("K000E20", Me.hWnd, nRetButton, "請求書プレビュー")
            Me.Enabled = True
            Exit Sub

        ElseIf nRet = 2 Then
            Call SetENDPrm(genumExitCode.genumExitCode_DBSessionOtherNG)
            Call SetPrm("MN02")
            Unload6(Me)
            Exit Sub
        End If

        'お客様情報の取得
        sSQL = "SELECT cst_cd, cst_billday, cst_billflg FROM TTB_CSTSTD " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(strNkCstcd) & " "
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, sSQL, vbNullString, rsTmp)
        'エラー処理
        Select Case Ret
            Case 1
                rsTmp.Close()
                rsTmp = Nothing
                'メッセージ「条件に合致するデータは存在しません。」
                Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, btnnum)
                Me.Enabled = True
                GoTo ExitProc
            Case 3
                rsTmp = Nothing
                'メッセージ
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnnum, "UK01", "cmdSeimei_Click", CStr(Err.Number), Err.Description)
                'ボタン制御
                Call BtnMode(SYSTEMERR)
                Me.Enabled = True
                GoTo ExitProc
        End Select

        '請求発行対象外のお客様の場合はメッセージ
        If rsTmp.Fields("cst_billflg").Value = "0" Then
            rsTmp.Close()
            rsTmp = Nothing
            'メッセージ「請求書発行対象外のお客様です。」
            Call ZZ00_Com.com_showMessage("UK13E02", Me.hWnd, btnnum)
            Me.Enabled = True
            GoTo ExitProc
        End If

        '直近の請求書締め日を取得
        nCstBillDay = CShort(rsTmp.Fields("cst_billday").Value)
        If nCstBillDay = 32 Then
            Call mdtLastDay(dtNow, bIsLastDay)
            If bIsLastDay Then
                dtBillTo = dtNow
            Else
                dtBillTo = mdtLastDay(DateAdd6("m", -1, dtNow))
            End If
        Else
            If nCstBillDay > CShort(Format6(dtNow, "DD")) Then
                dtBillTo = CDate6(Format6(DateAdd6("m", -1, dtNow), "YYYY/MM") & "/" & CStr(nCstBillDay))
            Else
                dtBillTo = CDate6(Format6(dtNow, "YYYY/MM") & "/" & CStr(nCstBillDay))
            End If
        End If
        dtBillFrom = mdtGetBillFrom(dtBillTo)

        '前回請求額の取得
        nRet = pnLastBillAmtGet(rsTmp.Fields("cst_cd").Value, DateAdd6("d", -1, dtBillFrom), cLastBillAmt)
        'エラー処理
        Select Case nRet
            'その他エラー
            Case 3
                rsTmp = Nothing
                'メッセージ
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnnum, "UK01", "cmdSeimei_Click", CStr(Err.Number), Err.Description)
                'ボタン制御
                Call BtnMode(SYSTEMERR)
                Me.Enabled = True
                GoTo ExitProc
        End Select
        '今回売上額／入金額の取得
        '/////修正 2023/08/16 河内 Ver5.00 インボイス対応変更 S/////
        nRet = pnSlsPayGet(rsTmp.Fields("cst_cd").Value, dtBillFrom, dtBillTo, cSlsAmt, cTaxAmt, cPayAmt, cUriCrdtAmt, cUriOthAmt, cUriTrdAmt, cKazeiAmt, cTaxFreeAmt, , , , lTrdCnt)
        '/////修正 2023/08/16 河内 Ver5.00 インボイス対応変更 E/////
        'エラー処理
        Select Case nRet
            'その他エラー
            Case 3
                rsTmp = Nothing
                'メッセージ
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnnum, "UK01", "cmdSeimei_Click", CStr(Err.Number), Err.Description)
                'ボタン制御
                Call BtnMode(SYSTEMERR)
                Me.Enabled = True
                GoTo ExitProc
        End Select
        '請求額がなく、取引もない場合は終了
        cCurBillAmt = cLastBillAmt + cSlsAmt - cPayAmt
		If cCurBillAmt = 0 And lTrdCnt = 0 Then
			rsTmp.Close()
			rsTmp = Nothing
			'メッセージ
			Call ZZ00_Com.com_showMessage("UK13E03", Me.hWnd, btnnum, "UK01")
			'ボタン制御
			Me.Enabled = True
			GoTo ExitProc
		End If
		
		'トランザクション開始
		SysDb.BeginTrans()
		
		'請求書作成
		Ret = pmMakeSeikyusyo(strNkCstcd, dtBillFrom, dtBillTo, ByVal6(rsTmp.Fields("cst_billday").Value), vbNullString, PRI_SYOUSAI, dtNow, sBillNum, Me.hWnd, , False, False, bCannotBillExist, False, MY_FORM_ID)
		'エラー処理
		Select Case Ret
				'ロックエラー
			Case 2
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000E28", Me.hWnd, btnnum)
				Me.Enabled = True
				
				GoTo ExitProc
				
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				rsTmp = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnnum, "UK01", "cmdMeisei_Click", Err.Number, Err.Description)
				'ボタン制御
				Call BtnMode(SYSTEMERR)
				Me.Enabled = True
				
				GoTo ExitProc
				
				Exit Sub
		End Select
		
		rsTmp.Close()
		rsTmp = Nothing
		
		'発行する情報がない場合は終了
		If bCannotBillExist = True Then
			SysDb.RollbackTrans()
			Me.Enabled = True
			GoTo ExitProc
			Exit Sub
		End If
		
		'請求日
		sSeikyuDate = Format6(Now, "YYYY/MM/DD")
		
		'印刷ファイル選択画面への引継ぎ
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oClassObj = asm.CreateInstance("hitossub.Kj10001")
		'oClassObj = CreateObject6("hitossub.Kj10001")
        ' MODIFIED yamano END

		'印刷ファイル選択画面呼出
		nRet = oClassObj.KJ10_FormOpen(ZZ00_Com, "UKS")
		'エラーチェック
		If nRet <> 0 Then
			SysDb.RollbackTrans()
			nRet = ZZ00_Com.com_showMessage("K000E26", MY_FORM_ID, nRetButton, "印刷ファイル選択画面")
			Call BtnMode(SYSTEMERR)
			oClassObj = Nothing
			Me.Enabled = True
			GoTo ExitProc
			Exit Sub
		End If
		
		'ファイル名取得
		sPrintName = oClassObj.o_Print_nm
		oClassObj = Nothing
		asm = Nothing

		'選択されていない場合は処理を抜ける
		If Len6(sPrintName) = 0 Then
			SysDb.RollbackTrans()
			'フォーム活性化
			Me.Enabled = True
			GoTo ExitProc
			Exit Sub
		End If
		Err.Clear()
		DoEvents6()
		
		'共通画面オブジェクト生成
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        oReportObj = asm.CreateInstance("hitossub.Report")
		'oReportObj = CreateObject6("hitossub.Report")
        ' MODIFIED yamano END
		'エラー処理
		If Err.Number <> 0 Then
			SysDb.RollbackTrans()
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, "cmdSeikyusho_Click", , "請求書発行エラー")
			Call BtnMode(SYSTEMERR)
			oReportObj = Nothing
			asm = Nothing
			'フォーム活性化
			Me.Enabled = True
			GoTo ExitProc
			Exit Sub
		End If
		
		'店舗情報設定
		With ptSeikyu
			.demand_dat = sSeikyuDate
			.SHOPNM = nyStoreInf.prStorNM
			.shopadr1 = nyStoreInf.prAdd1
			.shopadr2 = nyStoreInf.prAdd2
			.SHOPTEL = nyStoreInf.prTel
			.b_a_cnm = nyStoreInf.prFnc
			.b_a_snm = nyStoreInf.prFncbrn
			Select Case nyStoreInf.prAcctcd
				Case "1"
					.KOUZAINF_SYURUI = "普通"
				Case "2"
					.KOUZAINF_SYURUI = "当座"
			End Select
			.b_a_no = nyStoreInf.prAcctno
			.KOUZAINF_MEIGI = nyStoreInf.prAcctnm
		End With
		
		'請求書発行対象お客様情報取得
		nRet = pnSeikyuCstGet(rsCst, rsUriageNyukinMeisai, rsSeikyuMeisai, , True, msErrProc, mlErrNumber, msErrDescription, dtNow)
		'エラー処理
		Select Case nRet
				'レコード0件
			Case 1
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsCst = Nothing
				rsUriageNyukinMeisai = Nothing
				rsSeikyuMeisai = Nothing
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, nRetButton)
				'画面活性化
				Me.Enabled = True
				GoTo ExitProc
				Exit Sub
				'その他エラー
			Case 3
				SysDb.RollbackTrans()
				'オブジェクト開放
				rsCst = Nothing
				rsUriageNyukinMeisai = Nothing
				rsSeikyuMeisai = Nothing
				'メッセージ表示
				msErrProc = "cmdSeikyusyo_Click"
				msErrNumber = CStr(mlErrNumber)
				msErrDescription = "請求書情報取得エラー"
				Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, msErrNumber, msErrDescription)
				'ボタン制御
				Call BtnMode(SYSTEMERR)
				'画面活性化
				Me.Enabled = True
				GoTo ExitProc
				Exit Sub
		End Select
		
		'プレビュー画面
		nRet = oReportObj.UKS_Print(ZZ00_Com, sPrintName, rsCst, ptSeikyu, rsUriageNyukinMeisai, rsSeikyuMeisai)
		nPrintFlg = oReportObj.Print_Flg
		'オブジェクトの解放
		oReportObj = Nothing
		'エラー処理
		If nRet <> 1 Then
			SysDb.RollbackTrans()
			'オブジェクト開放
			rsCst.Close()
			rsCst = Nothing
			rsUriageNyukinMeisai.Close()
			rsUriageNyukinMeisai = Nothing
			rsSeikyuMeisai.Close()
			rsSeikyuMeisai = Nothing
			'メッセージ表示
			msErrProc = "cmdSearch_Click pnTmpTableInit"
			mlErrNumber = CStr(mlErrNumber)
			msErrDescription = "印刷時エラー"
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, nRetButton, MY_FORM_ID, msErrProc, mlErrNumber, msErrDescription)
			
			'ボタン制御
			Call BtnMode(SYSTEMERR)
			'フォーム活性化
			Me.Enabled = True
			GoTo ExitProc
			Exit Sub
		End If
		
		rsUriageNyukinMeisai.Close()
		rsUriageNyukinMeisai = Nothing
		rsSeikyuMeisai.Close()
		rsSeikyuMeisai = Nothing
		
		'印刷が実行された場合
		If nPrintFlg = 1 Then
			'コミット（作成した請求書情報を保存）
			SysDb.CommitTrans()
			'印刷されなかった場合
		Else
			SysDb.RollbackTrans()
		End If
		
		'オブジェクト開放
		rsCst.Close()
		rsCst = Nothing

		Me.Enabled = True
		Me.SetFocus()
		
ExitProc:
		
		'セションをＤＢロックから通常に戻す
		SysDb.Close()
		SysDb = Nothing
		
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
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：お客様選択ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/23 新規作成
	'--------------------------------------
	
	Private Sub cmdCusSel_Click() Handles cmdCusSel.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim chkflg As Short '入力チェック結果を格納
		Dim btnnum As Short '押下ボタン番号
		Dim strCmdCusSel_cstcd As String = "" '一時保持するお客様コード
		
		Dim strCstCode As String = "" 'お客様情報検索画面から返されるお客様コードを格納
		Dim strFrmNoH As String = "" 'お客様情報検索画面から返されるﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		Dim strFrmNo As String = "" 'お客様情報検索画面から返されるﾌﾚｰﾑﾅﾝﾊﾞｰ
		Dim ClassObj As Object = Nothing '共通画面生成オブジェクト
		Dim strRtnChn As String = "" '画面呼出時のエラー識別
		Dim wkFormId As String = "" '作業用フォームＩＤ
		Dim i As Short
		Dim sBuf As String = ""

		'呼出元画面を非活性にする
		Me.Enabled = False
		
		'お客様選択画面を呼び出す
		frmUK18.Show(1)
		
		'呼出元画面を活性にする
		Me.Enabled = True
		
		Call GetENDPrm(strRtnChn)
		
		'遷移に失敗したらメッセージを出す
		If strRtnChn <> "" Then
			
			Call ZZ00_Com.com_showMessage("K000E26", Me.hWnd, btnnum, "お客様情報検索画面")
			Exit Sub
			
		End If
		
		'パラメータ取得関数を呼び出し、お客様コードを取得する
		Call GetPrm(wkFormId, strCmdCusSel_cstcd)
		
		'お客様情報を画面に表示する
		
		'お客様選択ボタン押下で選択がなかったとき
		If strCmdCusSel_cstcd = "" Then
			
			'そのまま元の画面に戻る
			Exit Sub
			
		Else
			
			'お客様が選択されていた場合、お客様コードを保持する
			strNkCstcd = strCmdCusSel_cstcd
			
		End If
		
		'お客様コードが「上様」のとき
		If strNkCstcd = "99999999999" Then

			'お客様情報表示の初期化
			Ret = CustSet(INITCUST, strNkCstcd)

			'コントロール状態設定関数を呼び出す（お客様情報なしの状態）
			Call BtnMode(NOCUST)
			
			'入金管理番号を空白にする
			lblNyukin.Caption = ""
			
			'領収書番号を空白にする
			txtRyoshu.Text = ""
			
			'回収日を空白にする
			imKaishuDate.Value = ""
			
			'領収書番号にフォーカスを合せる
			txtRyoshu.Focus()
			
			Exit Sub
			
		End If

		'お客様情報を再検索し画面に表示
		Ret = CustSet(OUTCUST, strNkCstcd)
		
		If Ret = NORECORD Then
			
			'お客様情報が無いときは処理を抜けて元の画面に戻る
			Exit Sub
			
		End If

		'エラー処理
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'金額表示項目の初期化
		Call initNumOut()

		'前受金残高を表示する
		Ret = getMaeZan(strNkCstcd, curMaeZan, datMaeukeLastupdate)
		
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'各売掛金残高を表示する
		Ret = getUriZan(strNkCstcd, curUriZan)
		
		If Ret = FAILURE Then
			
			'コントロール状態設定関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If
		
		'入金管理テーブルレコード数取得関数を呼び出し、レコード数を格納する
		Ret = PaymngRcdCnt(strNkCstcd, lngFrm_PaymngRecCount)
		
		'エラー処理
		If Ret = FAILURE Then
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'コントロール状態設定関数を呼び出す（お客様コードあり）
		Call BtnMode(ONLYCUST)
		
		'金額入力項目を初期化
		Call initNumIn()
		
		'入金管理番号を空白にする
		lblNyukin.Caption = ""
		
		'領収書番号にフォーカスを合せる
		txtRyoshu.Focus()
		
		'入金管理番号のクリア
		strNkPaymng = ""
		
		'前画面に戻らない
		gPrevFrmID = ""
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：下取車入荷ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/23 新規作成
	'--------------------------------------
	Private Sub cmdSita_Click() Handles cmdSita.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim prSprPRC As String = "" '下取車入金額
		Dim strRtnChn As String = "" '下取車入荷画面から返される値を格納する
		Dim btnnum As Short '押下ボタン番号
		
		'呼出元画面を非活性にする
		Me.Enabled = False
		
		'下取車入金額の取得
        If imNumIn(3).Value Is Nothing Then
            prSprPRC = ""
        Else
            prSprPRC = CStr(imNumIn(3).Value)
        End If
		
		'パラメータ設定関数を呼び出し、遷移先画面、お客様コード、下取車入金額をセットする
		Call SetPrm("UK20", strNkCstcd, , , prSprPRC)
		
		'下取車入荷画面を表示する
		frmUK20.Show(1)
		
		'呼出元画面を活性にする
		Me.Enabled = True
		
		'遷移が成功したか否かを確認する
		Call GetENDPrm(strRtnChn)

		'遷移に失敗したらメッセージを出す
		If strRtnChn <> "" Then
			Call ZZ00_Com.com_showMessage("K000E26", Me.hWnd, btnnum, "下取車入荷画面")
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：前受金ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/23 新規作成
	'--------------------------------------
	
	Private Sub cmdMae_Click() Handles cmdMae.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim strRtnChn As String = "" '前受金明細照会画面から返される値を格納する
		Dim btnnum As Short '押下ボタン番号
		
		'呼出元画面を非活性にする
		Me.Enabled = False
		
		'パラメータ設定関数を呼び出し、遷移先画面、お客様コードをセットする
		Call SetPrm("UK15", strNkCstcd)
		
		'前受金明細照会画面を表示する
		frmUK15.Show(1)
		
		'呼出元画面を活性にする
		Me.Enabled = True
		
		'遷移が成功したか否かを確認する
		Call GetENDPrm(strRtnChn)
		
		'遷移に失敗したらメッセージを出す
		If strRtnChn <> "" Then
			
			Call ZZ00_Com.com_showMessage("K000E26", Me.hWnd, btnnum, "前受金明細照会画面")
			Exit Sub
			
		End If

		'パラメータ取得関数を呼び出す
		Call GetPrm("UK15", , , , , strRtnChn)

		'前受金明細照会画面で削除または登録があったかを確認する。
		If strRtnChn = 1 Then
			
			'前受金残高を表示する
			Ret = getMaeZan(strNkCstcd, curMaeZan, datMaeukeLastupdate)
			
			'システムエラーのとき
			If Ret = FAILURE Then
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
				
			End If
			
		End If

	End Sub

	'--------------------------------------
	'概要
	'入金処理：入金情報登録ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/24 新規作成
	'--------------------------------------
	Private Sub cmdSet_Click() Handles cmdSet.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim strCstcd As String = "" 'お客様コード
		Dim btnnum As Short '押下ボタン番号
		
		Dim intInputChk As Short '入力チェックの結果を格納
		Dim blnMesChk As Boolean '登録メッセージの重複回避のチェック
		Dim datKaishu As Boolean '回収日のチェック結果を格納
		Dim curSetKingaku As Decimal '取引管理テーブルに格納する金額
		
		Dim i As Short 'ループ変数
		Dim wkCnt As Short 'ループ変数
		
		Dim lngcmdSel_PaymngRcdCount As Integer '入金管理テーブルのレコード数を取得
		Dim AccountCode(6) As Integer '勘定科目コードを格納する配列
		
		'フォーカスを移動する
        imKaishuDate.Focus()
		
		'デフォルトボタンを押下された時の金額のＮＵＬＬをゼロに変換する
		For wkCnt = 0 To 5
            If imNumIn(wkCnt).Value = vbNullString Or imNumIn(wkCnt).Value Is Nothing Then
                imNumIn(wkCnt).Value = 0
            End If
		Next
		
		Call Auto_Calc() '自動計算処理の呼出
		
		'引き継いだお客様コードを格納する
		strCstcd = strNkCstcd
		
		'チェック変数の初期化
		intInputChk = OK
		datKaishu = True
		blnMesChk = False
		
		'配列に勘定科目コードを格納する
		AccountCode(1) = 1011 '現金
		AccountCode(2) = 1031 '売掛現金
		AccountCode(3) = 1032 '売掛クレジット
		AccountCode(4) = 1033 '売掛下取
		AccountCode(5) = 1039 '売掛その他
		AccountCode(6) = 5211 '回収時値引
		
		'画面を非活性にする
		Me.Enabled = False

		'/////修正 2003/12/22 江崎 Ver3.00 調整項目No1108-12 対応_S /////
		'領収書番号重複チェック
		If txtRyoshu.Text <> "" Then
			'領収書番号重複チェック関数を呼び出す
			Ret = RyoshuChk(ByVal6(Me.txtRyoshu.Text))
			'エラー処理
			Select Case Ret
				Case GRETVAL_CHKERR
					Call ZZ00_Com.com_showMessage("UK01E18", Me.hWnd, btnnum)
					'画面を活性にする
					Me.Enabled = True
					'領収書番号にフォーカスをあてる
					txtRyoshu.Focus()
					Exit Sub
				Case GRETVAL_NG
					Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, btnnum, "UK01", "cmdSet_Click", CStr(Err.Number), Err.Description)
					'画面を活性にする
					Me.Enabled = True
					'ボタン非活性関数を呼び出す（システムエラー状態）
					Call BtnMode(SYSTEMERR)
					Exit Sub
			End Select
		End If
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目No1108-12 対応_E /////
		
		'回収日（必須入力）チェック
		'回収日の入力チェック:入力がなかったときはメッセージを出して処理を抜ける
        If Me.imKaishuDate.Value Is Nothing Then

            Call ZZ00_Com.com_showMessage("UK01E08", Me.hWnd, btnnum)

            '画面を活性にする
            Me.Enabled = True

            '回収日にフォーカスをあてる
            imKaishuDate.Focus()

            Exit Sub

        End If

		'回収日チェック関数を呼び出す
		Ret = PayDateChk(ByVal6(Me.imKaishuDate.Value), datKaishu)
		
		'エラー処理
		If Ret = FAILURE Then
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If
		
		'回収日チェックで日付が管理年月より前のときはメッセージを出して処理を抜ける
		If datKaishu = False Then
			
			Call ZZ00_Com.com_showMessage("UK00E01", Me.hWnd, btnnum, "回収日")
			
			'画面を活性にする
			Me.Enabled = True
			
			'回収日にフォーカスをあてる
            imKaishuDate.Focus()
			
			Exit Sub
			
		End If
		
		'////////// 2001/12/14 追加S よしかわ //////////
		'回収日に未来日が指定された場合はメッセージを出力して処理を抜ける
		If Format6(Me.imKaishuDate.Value, "YYYYMMDD") > Format6(Today, "YYYYMMDD") Then
			
			Call ZZ00_Com.com_showMessage("UK01E13", Me.hWnd, btnnum)
			
			'画面を活性にする
			Me.Enabled = True
			
			'回収日にフォーカスをあてる
            imKaishuDate.Focus()
			
			Exit Sub
			
		End If
		'////////// 2001/12/14 追加E よしかわ //////////
		
		'金額入力チェック
		
		'金額の入力がなかったときはメッセージを出して処理を抜ける
		If imNumIn(0).Value = 0 And imNumIn(1).Value = 0 And imNumIn(2).Value = 0 And imNumIn(3).Value = 0 And imNumIn(4).Value = 0 And imNumIn(5).Value = 0 Then
			
			Call ZZ00_Com.com_showMessage("UK01E05", Me.hWnd, btnnum)
			
			'画面を活性にする
			Me.Enabled = True
			
			'現金入金額にフォーカスをあてる
            imNumIn(0).Focus()
			
			Exit Sub
			
		End If

		'前受金充当額チェック
		'前受金充当額が前受金残高より値が大きいときはエラーメッセージを出して処理を抜けだす
		If imNumIn(0).Value > curMaeZan Then
			
			Call ZZ00_Com.com_showMessage("UK01E06", Me.hWnd, btnnum)
			
			'画面を活性にする
			Me.Enabled = True
			
			'前受金残高を再表示する
			imNumOut(1).Value = curMaeZan
			
			'前受金充当額にフォーカスをあてる
            imNumIn(0).Focus()
			
			Exit Sub
		End If
		
		'入金合計チェック
		'入金合計と前受金充当額の合計が売掛金残高より値が大きいときはエラーメッセージを出す。
		If imNumOut(0).Value + imNumIn(0).Value > curUriZan Then
			
			Call ZZ00_Com.com_showMessage("UK01Q07", Me.hWnd, btnnum)
			
			'キャンセルボタン押下で処理を抜けだす
			If btnnum = MsgBoxResult.Cancel Then
				
				'画面を活性にする
				Me.Enabled = True
				
				'前受金残高を再表示する
				imNumOut(2).Value = curUriZan
				
				Exit Sub
				
			End If
			
			'後の登録メッセージの表示を無効にする。
			blnMesChk = True
			
		End If

		'売掛金残高の更新チェック：入金管理テーブルのレコード数を取得し、前回の残高計算時と違ったらメッセージを出す。
		
		'入金管理テーブルレコード数取得関数を呼び出す
		Ret = PaymngRcdCnt(strCstcd, lngcmdSel_PaymngRcdCount)
		
		'エラー処理
		If Ret = FAILURE Then
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If
		
		'売掛残高表示時と入金管理テーブルのレコード数が違えば、メッセージを出す
		If lngcmdSel_PaymngRcdCount <> lngFrm_PaymngRecCount Then
			
			Call ZZ00_Com.com_showMessage("UK01Q12", Me.hWnd, btnnum)
			
			'キャンセルボタンが押されたとき
			If btnnum = MsgBoxResult.Cancel Then
				
				'画面を活性にする
				Me.Enabled = True
				
				Exit Sub
				
			End If
			
			'後の登録メッセージの表示を無効にする
			blnMesChk = True
			
		End If

		'以前に登録のメッセージが表示されなければ、登録確認のメッセージを表示する
		If blnMesChk = False Then
			
			'登録確認のメッセージの表示
			Call ZZ00_Com.com_showMessage("UK01Q01", Me.hWnd, btnnum)
			
			'キャンセルボタンが押されたとき
			If btnnum = MsgBoxResult.Cancel Then
				
				'画面を活性にする
				Me.Enabled = True
				
				Exit Sub
				
			End If
			
		End If

		'＊＊＊＊＊　登録処理トランザクション開始　＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊

		'トランザクション開始
		SysDb.BeginTrans()

		'入金管理テーブルのレコード追加
		Ret = NyukinSetIns(strCstcd, strNkPaymng)
		
		'キー重複エラー（他端末更新済時）処理
		If Ret = PESSIMISTIC Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'登録処理を抜ける
			Exit Sub
			
		End If
		
		'エラー処理
		If Ret = FAILURE Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If
		
		'前受金テーブルのレコード更新
		
		'前受金充当額の入力があるとき
		If imNumIn(0).Value <> 0 Then
			
			Ret = MaeukeUpd(TOROKU, strCstcd, datMaeukeLastupdate)
			
			'エラー処理
			If Ret = PESSIMISTIC Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'登録ボタンを非活性にする（前受金の排他チェックのリセットのため）
				Me.cmdSet.Enabled = False
				
				'前受金ボタンを非活性にする
				Me.cmdMae.Enabled = False
				
				'下取車入荷ボタンを非活性にする
				Me.cmdSita.Enabled = False
				
				Exit Sub
				
			End If
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
			End If
		End If

		'前受金履歴テーブルのレコード追加
		'前受金充当額の入力があるとき
		If imNumIn(0).Value <> 0 Then
			
			Ret = MaeukeRirekiIns(TOROKU, strNkPaymng, strCstcd)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
			End If
			
		End If

		'取引管理テーブルのレコード追加
		'前受金充当額の入力があるとき
		If imNumIn(0).Value <> 0 Then
			
			'前受金充当額を格納
			curSetKingaku = imNumIn(0).Value

			'借方に現金
			Ret = TorihikiIns(KARIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(1), curSetKingaku)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
				
			End If

			'貸方に売掛現金
			Ret = TorihikiIns(KASHIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(2), curSetKingaku)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
				
			End If
			
		End If
		
		'回収時値引に金額があるとき
		If imNumIn(5).Value <> 0 Then
			
			curSetKingaku = imNumIn(5).Value
			
			'借方に現金
			Ret = TorihikiIns(KARIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(6), curSetKingaku)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
			End If

			'貸方に売掛現金
			Ret = TorihikiIns(KASHIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(2), curSetKingaku)
			
			'エラー処理
			If Ret = FAILURE Then
				
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
				
			End If
		End If
		
		'入金合計に金額があるとき
		If imNumIn(1).Value <> 0 Or imNumIn(2).Value <> 0 Or imNumIn(3).Value <> 0 Or imNumIn(4).Value <> 0 Then
			
			'入金合計（回収時値引は除く）
			curSetKingaku = imNumIn(1).Value + imNumIn(2).Value + imNumIn(3).Value + imNumIn(4).Value
			
			'借方に現金
			Ret = TorihikiIns(KARIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(1), curSetKingaku)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
			End If

			'貸方に売掛金
			For i = 2 To 5
				
				If imNumIn(i - 1).Value <> 0 Then
					
					curSetKingaku = imNumIn(i - 1).Value
					
					Ret = TorihikiIns(KASHIKATA, TOROKU, strNkPaymng, strCstcd, AccountCode(i), curSetKingaku)
					
					'エラー処理
					If Ret = FAILURE Then
						
						'ロールバックする
						SysDb.RollbackTrans()
						
						'画面を活性にする
						Me.Enabled = True
						
						'ボタン非活性関数を呼び出す（システムエラー状態）
						Call BtnMode(SYSTEMERR)
						
						Exit Sub
						
					End If
					
				End If
				
			Next
			
		End If
		
		'＊＊＊＊＊　登録処理トランザクション終了　＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊
		
		'トランザクション終了
		SysDb.CommitTrans()
		
		'Recordsetオブジェクトのクローズと解放
		'    rst.Close
		rst = Nothing

		'登録完了メッセージ
		Call ZZ00_Com.com_showMessage("K000I31", Me.hWnd, btnnum, "入金情報")
		
		'ボタン非活性の設定
		Call BtnMode(NOCUST)

		'画面のお客様情報を空白にする
		Call CustSet(INITCUST, strCstcd)
		
		'前受金残高のクリア／売掛金残高のクリア
		curMaeZan = 0
		curUriZan = 0
		
		'入金管理番号を空白にする
		lblNyukin.Caption = ""
		
		'領収書番号を空白にする
		txtRyoshu.Text = ""
		
		'回収日を空白にする
		imKaishuDate.Value = ""
		
		'表示データの取得
		gFrmUK01Data = Get_FrmUK01Data()
		
		'画面を活性にする
		Me.Enabled = True
		
		'領収書番号にフォーカスを合せる
		txtRyoshu.Focus()
		
		'前画面に戻らない
		gPrevFrmID = ""
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：入金情報削除ボタン押下関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'  2001/10/24 新規作成
	'--------------------------------------
	
	Private Sub cmdDel_Click() Handles cmdDel.Click
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()

		Dim Ret As Short 'リターンコード
		Dim strCstcd As String = "" 'お客様コード
		Dim curDelKingaku As Decimal '取引管理テーブルに格納する金額
		Dim NyukinLastupdate As Date '引き継がれた入金管理テーブルのレコードの最終更新日時
		Dim MaeukeLastupdate As Date '引き継がれた前受金テーブルのレコードの最終更新日時
		Dim i As Short 'ループ変数
		Dim strSQL As String = "" 'ＳＱＬ文を格納する
		Dim btnnum As Short '押下ボタン番号
		Dim WkKanriDate As String = "" '管理年月

		'削除確認のメッセージの表示
		Call ZZ00_Com.com_showMessage("UK01Q02", Me.hWnd, btnnum)
		
		'キャンセルボタンが押されたとき
		If btnnum = MsgBoxResult.Cancel Then
			
			'削除処理を抜ける
			Exit Sub
			
		End If
		
		'引き継がれた最終更新日時を格納する
		'入金情報の最終更新日時
		NyukinLastupdate = datNyukinLastupdate
		
		'前受金情報の最終更新日時
		MaeukeLastupdate = datMaeukeLastupdate

		'画面を非活性にする
		Me.Enabled = False
		
		'////////// 2001/12/14 追加S よしかわ //////////
		
		'----入金削除日入力フォーム呼出
		gRecDelName = "入金削除日"
		frmGetDate.Show(VBRUN.FormShowConstants.vbModal)
		
		'----入金削除日のチェック
		
		'入金日より以前の日付を指定した場合はエラー
        If Format6(gRecDelDate, "YYYYMMDD") < Format6(imKaishuDate.Text, "YYYYMMDD") Then
            Call ZZ00_Com.com_showMessage("UK01E15", Me.hWnd, btnnum) '-----メッセージの表示
            Me.Enabled = True '-----画面の活性化
            Exit Sub '-----処理終了
        End If
		
		'締め月を指定した場合はエラー
		WkKanriDate = nyStoreInf.prCtldate
		WkKanriDate = Format6(WkKanriDate, "0000/00")
		If Format6(gRecDelDate, "YYYYMMDD") < Format6(CDate6(WkKanriDate), "YYYYMMDD") Then
			Call ZZ00_Com.com_showMessage("UK00E01", Me.hWnd, btnnum, "入金削除日") '-----メッセージの表示
			Me.Enabled = True '-----画面の活性化
			Exit Sub '-----処理終了
		End If
		
		'未来日を指定した場合はエラー
		If Format6(gRecDelDate, "YYYYMMDD") > Format6(Today, "YYYYMMDD") Then
			Call ZZ00_Com.com_showMessage("UK01E16", Me.hWnd, btnnum) '-----メッセージの表示
			Me.Enabled = True '-----画面の活性化
			Exit Sub '-----処理終了
		End If
		
		'////////// 2001/12/14 追加E よしかわ //////////

		'＊＊＊＊＊　削除処理トランザクション開始　＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊
		
		'トランザクション開始
		SysDb.BeginTrans()

		'入金管理テーブルのレコード更新
		'Ret = NyukinUpd(strNkPaymng, strNkCstcd, NyukinLastupdate)
		Ret = NyukinUpd(ByVal6(lblNyukin.Caption), strNkCstcd, NyukinLastupdate)
		
		'エラー処理
		If Ret = PESSIMISTIC Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'削除ボタンを非活性にする
			Me.cmdDel.Enabled = False
			
			'削除処理を抜ける
			Exit Sub
			
		End If
		
		'エラー処理
		If Ret = FAILURE Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			'削除処理を抜ける
			Exit Sub
			
		End If

		'入金管理テーブルのレコード追加
		Ret = NyukinDelIns(strNkCstcd, ByVal6(lblNyukin.Caption))
		
		'エラー処理
		
		'キー重複エラー（他端末更新済時）処理
		If Ret = PESSIMISTIC Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'削除ボタンを非活性にする
			Me.cmdDel.Enabled = False
			
			'削除処理を抜ける
			Exit Sub
			
		End If
		
		If Ret = FAILURE Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			'削除処理を抜ける
			Exit Sub
			
		End If

		'前受金テーブルのレコード更新
		
		'前受金充当額の入力があるとき
		If imNumIn(0).Value <> 0 Then
			
			Ret = MaeukeUpd(SAKUJO, strNkCstcd, MaeukeLastupdate)
			
			'エラー処理
			If Ret = PESSIMISTIC Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'削除ボタンを非活性にする
				Me.cmdDel.Enabled = False
				
				'削除処理を抜ける
				Exit Sub
				
			End If
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
				
			End If
			
		End If

		'前受金履歴テーブルのレコード追加
		'前受金充当額の入力があるとき
		If imNumIn(0).Value <> 0 Then
			
			Ret = MaeukeRirekiIns(SAKUJO, ByVal6(lblNyukin.Caption), strNkCstcd)
			
			'エラー処理
			If Ret = FAILURE Then
				'ロールバックする
				SysDb.RollbackTrans()
				
				'画面を活性にする
				Me.Enabled = True
				
				'ボタン非活性関数を呼び出す（システムエラー状態）
				Call BtnMode(SYSTEMERR)
				
				Exit Sub
			End If
			
		End If
		
		'取引管理テーブルのレコード更新
		Ret = TorihikiUpd(ByVal6(lblNyukin.Caption))
		
		'エラー処理
		If Ret = PESSIMISTIC Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'削除ボタンを非活性にする
			Me.cmdDel.Enabled = False
			
			'削除処理を抜ける
			Exit Sub
			
		End If
		
		'エラー処理
		If Ret = FAILURE Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'取引管理テーブルのレコード追加
		Ret = TorihikiDelIns(ByVal6(lblNyukin.Caption))
		
		'エラー処理
		If Ret = FAILURE Then
			'ロールバックする
			SysDb.RollbackTrans()
			
			'画面を活性にする
			Me.Enabled = True
			
			'ボタン非活性関数を呼び出す（システムエラー状態）
			Call BtnMode(SYSTEMERR)
			
			Exit Sub
			
		End If

		'＊＊＊＊＊　削除処理トランザクション終了　＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊＊
		
		'トランザクション終了
		SysDb.CommitTrans()
		
		'Recordsetオブジェクトのクローズと解放
		rst = Nothing
		
		'登録完了メッセージ
		Call ZZ00_Com.com_showMessage("K000I32", Me.hWnd, btnnum, "入金情報")
		
		'入金番号を退避する
		strNkPaymng = lblNyukin.Caption
		
		'ボタン非活性の設定
		Call BtnMode(NOCUST)
		
		'画面のお客様情報を空白にする
		Call CustSet(INITCUST, strCstcd)
		
		'前受金残高のクリア／売掛金残高のクリア
		curMaeZan = 0
		curUriZan = 0
		
		'入金管理番号を空白にする
		lblNyukin.Caption = ""
		
		'領収書番号を空白にする
		txtRyoshu.Text = ""
		
		'回収日を空白にする
		imKaishuDate.Value = ""
		
		'表示データの取得
		gFrmUK01Data = Get_FrmUK01Data()
		
		'画面を活性にする
		Me.Enabled = True
		
		'領収書番号にフォーカスを合せる
		txtRyoshu.Focus()
		
		'前画面に戻らない
		gPrevFrmID = ""
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   imDateコントロール編集処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'    なし
	'履歴
	'       新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
    Private Sub imKaishuDate_Change() Handles imKaishuDate.TextChanged

        On Error Resume Next
        Err.Clear()

        If IsDate6(imKaishuDate.Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   imDateコントロールキープレス処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'    なし
	'履歴
	'       新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
    Private Sub imKaishuDate_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imKaishuDate.KeyPress
        On Error Resume Next
        Err.Clear()

        If IsDate6(imKaishuDate.Text) Then
            If AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyDelete And AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyBack Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   自動計算処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'    なし
	'履歴
	'       新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
	Private Sub Auto_Calc()
		
		On Error Resume Next
		Err.Clear()
		
		'前受金残高を計算
		Me.imNumOut(1).Value = curMaeZan - Me.imNumIn(0).Value
		
		'入金合計を計算
		Me.imNumOut(0).Value = Me.imNumIn(1).Value + Me.imNumIn(2).Value + Me.imNumIn(3).Value + Me.imNumIn(4).Value + Me.imNumIn(5).Value
		
		'入金後差引き売掛金額を計算
		Me.imNumOut(7).Value = OverSizeChk(Me.imNumOut(2).Tag - (Me.imNumOut(0).Value + Me.imNumIn(0).Value))
		
		'前受金充当額の入力後の赤文字の"0"を黒文字にする。
		Me.imNumIn(0).Value = Me.imNumIn(0).Value
		
	End Sub
End Class
