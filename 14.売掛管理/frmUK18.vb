' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK18

	'変数定義
	Private gRecRow As Integer 'ソート前の選択行番号
	Private gMyHwnd As Integer 'フォームハンドル
	Private Const gFrmId As String = "UK18"
	'フォーム名
	Private gBtnNum As Short 'ボタン番号
	
	Private rsOBJ As ADODB.RecordSet 'レコードセット
	
	'<ボタン制御識別>
	Friend Enum ButtonMode
		MODE_ALL_ACTIVE 'フォーム/コントロールの全活性
		MODE_ONLY_CLOSE '「閉じる」ボタン以外は非活性
		MODE_ONLY_SELECT '「選択」のみ非活性化
		MODE_FORM_NOACT 'フォーム自体の非活性
	End Enum

	Private imtxtdata As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    ' $TODO: MODIFIED NINOMIYA
    Public imDate As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)

	'------------------------------------
	'概要:画面表示処理
	'　　フォームロード時
	'担当者
	'　　吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'返り値：なし
	'履歴
	'　 新規作成：2001/10/18
	'------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'Me.imtxtData = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxtData_001, imtxtData_000, imtxtData_002)
		imtxtdata.Add(imtxtData_000)
		imtxtdata.Add(imtxtData_001)
		imtxtdata.Add(imtxtData_002)
        ' コントロール追加: Me.imDate = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imDate_000, imDate_001)
        Dim arrayDa As GrapeCity.Win.Editors.GcDate() = {imDate_000, imDate_001}
        For Each cb As GrapeCity.Win.Editors.GcDate In arrayDa
            imDate.Add(cb)
        Next
        ' EventDelegateの追加(imdat)
        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imDate, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imDate_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imDate, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imDate_Change))

		'変数定義
		Dim Ret As Short 'リターンコード
		
		'----初期情報の取得----
		'フォームハンドル取得
		gMyHwnd = Me.hWnd
		
		'----初期画面設定----
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダタイトル
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(gFrmId)
			Unload6(Me)
			Exit Sub
		End If
		
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '機能説明
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(gFrmId)
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン表示
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		'検索ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSearch, 2, "お客様情報を検索します。")
		'閉じるボタン
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "この画面を閉じます。")
		'選択ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "お客様を選択します。")
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			Call SetENDPrm(gFrmId)
			Unload6(Me)
			Exit Sub
		End If

		'-----グリッド設定関数呼出----
		Ret = ZZ00_Com.com_initFlexGrid(GrdUK18, 8, 1, 0, 1) 'グリッド初期設定（共通関数)
		
		If Ret <> 0 Then
			Call SetENDPrm(gFrmId)
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッドをお客様一覧表仕様に設定
		Call GrdIniSet()
		
		'-----画面設定-----
		Call Set_FormStyle(ButtonMode.MODE_ONLY_SELECT)
		
		'----システムエラーチェック----
		If Err.Number <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gFrmId)
			Unload6(Me)
			Exit Sub
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Err.Clear()
	End Sub

	'--------------------------------------
	'概要
	'検索ボタン押下時
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub cmdSearch_Click() Handles cmdSearch.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim wRet As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文の作成
		Dim strSubSQL As String = "" 'ＳＱＬ文の作成
		Dim strSORT As String = "cst_cd" 'ソートキー
		Dim RecCnt As Integer '表示件数
		Dim rsTmp As ADODB.RecordSet 'レコードセット
		
		'----画面制御----
		Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)
		
		'----ＳＱＬ作成関数呼出----
		strSQL = UK18_makeSQL(ByVal6(chkZankin.Value))
		
		'----ＳＱＬの発行----
		'お客様コード昇順でソート
		
		'検索条件対象のお客様を取得
		wRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, strSORT, rsOBJ)
		
		Select Case wRet
			Case 1
				'====================
				'対象データ無し
				'====================
				lblDataCnt.Caption = 0 'ラベルゼロ件表示
				GrdUK18.DataSource = Nothing 'グリッド切断
				
				Call ZZ00_Com.com_initFlexGrid(GrdUK18, 8, 1, 0, 1) 'グリッドの設定
				Call GrdIniSet() 'グリッドの個別設定
				Call Set_FormStyle(ButtonMode.MODE_ONLY_SELECT) '画面制御
				Call ZZ00_Com.com_showMessage("K000I04", gMyHwnd, gBtnNum) 'メッセージ出力
				Exit Sub
				
			Case 2, 3
				'====================
				'システムエラー
				'====================
				Call ZZ00_Com.com_showMessage("K000W02", gMyHwnd, gBtnNum, gFrmId, "cmdSearch_Click", wRet, "対象お客様取得エラー") 'メッセージ出力
				rsOBJ = Nothing 'オブジェクトの解放
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE) '画面制御
				Exit Sub
				
		End Select
		
		'----売掛残高有無に拘らずお客様を抽出する場合は売掛残のあるお客様を抽出----
		If chkZankin.Value = False Then
			strSubSQL = UK18_makeSQL(True)
			
			'検索条件対象のお客様を取得
			wRet = ZZ00_Com.com_makNewRecordset(SysDb, strSubSQL, strSORT, rsTmp)
			
			Select Case wRet
				Case 2, 3
					'====================
					'システムエラー
					'====================
					rsTmp = Nothing
					Call ZZ00_Com.com_showMessage("K000W02", gMyHwnd, gBtnNum, gFrmId, "cmdSearch_Click", wRet, "対象お客様取得エラー") 'メッセージ出力
					rsOBJ = Nothing 'オブジェクトの解放
					Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE) '画面制御
					Exit Sub
					
			End Select
			
			If rsTmp.RecordCount > 0 Then
				rsTmp.MoveFirst()
			End If
		End If

		'----取得データの表示----
		With GrdUK18
			.Redraw = VSFlex7.RedrawSettings.flexRDNone '画面の動きを抑止する
			
            '.DataSource = rsOBJ 'グリッドとの接続
            '            ZZ00_Com.SetGridVB6VSFlex(GrdUK18, rsOBJ) 'データソース設定(ラッパー用)
            ' 2014/01/29 Ver5.00 速度改善 Start
            ZZ00_Com.SetGridManyData(GrdUK18, rsOBJ) 'データソース設定(ラッパー用)
            ' 2014/01/29 Ver5.00 速度改善 End

			Call GrdIniSet() 'グリッドフォーマットの設定
		End With
		
		'----売掛残高の取得----
		RecCnt = rsOBJ.RecordCount
		wRet = Get_UriageZandaka(rsTmp, RecCnt) '売掛残高を取得
		If wRet <> SUCCESS Then
			If rsTmp IsNot Nothing Then
				rsTmp = Nothing
			End If
			GrdUK18.DataSource = Nothing 'グリッド切断
			GrdUK18.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			Call ZZ00_Com.com_initFlexGrid(GrdUK18, 8, 1, 0, 1) 'グリッドの設定
			Call GrdIniSet() 'グリッドの個別設定
			Exit Sub
		End If
		
		If rsTmp IsNot Nothing Then
			rsTmp = Nothing
		End If
		
		'----表示データ取得件数----
		lblDataCnt.Caption = Format6(RecCnt, "#,##0")
		
		If RecCnt = 0 Then
			
			GrdUK18.DataSource = Nothing 'グリッド切断
			GrdUK18.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
			Call ZZ00_Com.com_initFlexGrid(GrdUK18, 8, 1, 0, 1) 'グリッドの設定
			Call GrdIniSet() 'グリッドの個別設定
			Call Set_FormStyle(ButtonMode.MODE_ONLY_SELECT) '画面制御
			Call ZZ00_Com.com_showMessage("K000I04", gMyHwnd, gBtnNum) 'メッセージ出力
			Exit Sub
			
		End If
		
		'----データの表示----
		With GrdUK18
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			.Row = 1
			.ShowCell(1, 0)
		End With
		
		'----画面抑止の解除
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE) '画面制御
		
	End Sub

	'--------------------------------------
	'概要
	'選択ボタン押下時
	'選択されたグリッドデータを入金処理画面へ引き渡す
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim SelCstcd As String = "" 'お客様コード
		
		'----確認メッセージ出力
		Call ZZ00_Com.com_showMessage("K000Q05", gMyHwnd, gBtnNum)
		
		Select Case gBtnNum
			Case MsgBoxResult.Yes
				'===============
				'はい選択
				'===============
				SelCstcd = GrdUK18.TextMatrix(GrdUK18.Row, 0)
				
				Call SetPrm("UK01", SelCstcd)
				
				Unload6(Me)
				
			Case MsgBoxResult.No
				'===============
				'いいえ選択
				'===============
				SelCstcd = ""
				
				Call SetPrm("UK01", SelCstcd)
				
				Unload6(Me)
				
			Case 2
				'===============
				'キャンセル選択
				'===============
				Exit Sub
				
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーボタン押下時
	'共通ハードコピー関数を呼び出し画面のハードコピーを印刷する
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short = ZZ00_Com.com_prtScreenImage 'リターンコード
		
		'共通ハードコピー関数
		
	End Sub

	'--------------------------------------
	'概要
	'閉じるボタン押下時
	'入金一覧照会画面Ａを閉じる
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub cmdclose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		If (rsOBJ Is Nothing) = False Then
			rsOBJ = Nothing
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード
	'担当者
	'   吉川
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'フォームの解放
		'EXCLUDED: Me = Nothing
		
	End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   '   ソート時の画面の動きを抑止を解除する
    '   '担当者
    '   'ﾊﾟﾗﾒｰﾀ
    '   '履歴
    '   '   2001/10/10  新規作成
    '   '--------------------------------------
    'Private Sub GrdUK18_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles GrdUK18.AfterSort

    '	On Error Resume Next
    '	Err.Clear()

    '	GrdUK18.Redraw = VSFlex7.RedrawSettings.flexRDDirect

    'End Sub

    ''--------------------------------------
    ''概要
    ''   ソート時の画面の動きを抑止する
    ''担当者
    ''ﾊﾟﾗﾒｰﾀ
    ''履歴
    ''   2001/10/10  新規作成
    ''--------------------------------------
    'Private Sub GrdUK18_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles GrdUK18.BeforeSort

    '	On Error Resume Next
    '	Err.Clear()

    '	GrdUK18.Redraw = VSFlex7.RedrawSettings.flexRDNone

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'   キー押下時
	'担当者
	'ﾊﾟﾗﾒｰﾀ
	'   KeyCode         , I , 入力されたキー
	'   Shift           , I , Shift,Ctrl,Altキー
	'履歴
	'   2001/10/10  新規作成
	'--------------------------------------
	Private Sub GrdUk18_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles GrdUK18.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With GrdUK18
			
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(GrdUK18)
						KeyCode = 0
					End If
			End Select
			
		End With
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   グリッドの設定関数
	'担当者
	'   吉川宣彦
	'パラメータ
	'    なし
	'履歴
	'       新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
	Private Sub GrdIniSet()
		
		On Error Resume Next
		Err.Clear()
		
		With GrdUK18
			'***-----ソートの許可
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			
			'***-----編集不可
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'***-----選択範囲を行単位
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'***-----データソース非同期
			.DataMode = VSFlex7.DataModeSettings.flexDMFree
			
			'***-----列幅設定
			.ColWidth(0) = 1100
			.ColWidth(1) = 1500
			.ColWidth(2) = 2000
			.ColWidth(3) = 2670
			.ColWidth(4) = 1500
			.ColWidth(5) = 1100
			.ColWidth(6) = 1000
			.ColHidden(7) = True
			
			'***-----テキスト表示位置
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'***-----テキスト設定
            .TextMatrix(0, 0) = "お客様コード"
            .TextMatrix(0, 1) = "お客様名カナ"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "住所"
            .TextMatrix(0, 4) = "電話番号"
            .TextMatrix(0, 5) = "売掛金残高"
            .TextMatrix(0, 6) = "最終接触日"
			
			'***-----セルのフォーマット
			.ColFormat(5) = "#,###"
            .ColFormat(6) = "yyyy/mm/dd"
			
			'***----- セル内のデータ表示位置設定
			.ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			
		End With
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   画面の活性・非活性の制御を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O     コメント
	'   intID　　   , I ,    非活性・活性の種類
	'                           MODE_ALL_ACTIVE ：フォームの活性化／全ボタンの活性化
	'                           MODE_ONLY_CLOSE ：フォームの活性化／「閉じる」のみ活性化
	'                           MODE_ONLY_SELECT：フォームの活性化／「選択」のみ非活性化
	'                           MODE_FORM_NOACT ：フォームの非活性化
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub Set_FormStyle(ByRef intID As frmUK18.ButtonMode)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim i As Short 'カウンタ変数
		
		'-----非活性の種類を選択して、画面の制御を行なう-----
		Select Case intID
			Case ButtonMode.MODE_ALL_ACTIVE 'フォームの活性化／全ボタンの活性化
				Me.Enabled = True 'フォームの活性化
				For i = 0 To imtxtdata.Count - 1	'テキストボックス
					imtxtdata(i).Enabled = True
				Next
                For i = 0 To imDate.Count - 1 '日付ボックス
                    imDate(i).Enabled = True
                Next
				chkZankin.Enabled = True 'チェックボックス
				cmdSearch.Enabled = True '検索ボタン
				cmdSelect.Enabled = True '選択ボタン
				cmdClose.Enabled = True '閉じるボタン
			Case ButtonMode.MODE_ONLY_CLOSE 'フォームの活性化／「閉じる」のみ活性化
				Me.Enabled = True 'フォームの活性化
				For i = 0 To imtxtdata.Count - 1  'テキストボックス
					imtxtdata(i).Enabled = False
				Next
                For i = 0 To imDate.Count - 1 '日付ボックス
                    imDate(i).Enabled = False
                Next
				chkZankin.Enabled = False 'チェックボックス
				cmdSearch.Enabled = False '検索ボタン
				cmdSelect.Enabled = False '選択ボタン
				cmdClose.Enabled = True '閉じるボタン
			Case ButtonMode.MODE_ONLY_SELECT 'フォームの活性化／「選択」のみ非活性化
				Me.Enabled = True 'フォームの活性化
				For i = 0 To imtxtdata.Count - 1	'テキストボックス
					imtxtdata(i).Enabled = True
				Next
                For i = 0 To imDate.Count - 1 '日付ボックス
                    imDate(i).Enabled = True
                Next
				chkZankin.Enabled = True 'チェックボックス
				cmdSearch.Enabled = True '検索ボタン
				cmdSelect.Enabled = False '選択ボタン
				cmdClose.Enabled = True '閉じるボタン
			Case ButtonMode.MODE_FORM_NOACT 'フォームの非活性化
				Me.Enabled = False 'フォーム
		End Select
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   ＳＱＬ文の生成
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   bZankin      I/O     売掛残金があるお客様の抽出時は Trueを指定
	'   戻り値       'O'      ＳＱＬ文
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function UK18_makeSQL(ByRef bZankin As Boolean) As String
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim wk_CstCd As String = "" 'お客様コード
		Dim wk_CstNm As String = "" 'お客様名
		Dim wk_Add As String = "" '住所
		Dim wk_Zankin As Boolean '売掛残高ありのみ
		Dim wk_FDate As String = "" '最終接触日ＦＲＯＭ日
		Dim wk_TDate As String = "" '最終接触日ＴＯ
		Dim strSQL As String = "" 'ＳＱＬ文の作成
		Dim strWhere As String = "" 'ＷＨＥＲＥ句の作成
		'###2001/12/18 INSERT(S)###
		Dim wk_CstNmKana As String = imtxtData(0).Text 'お客様名カナ
		'###2001/12/18 INSERT(E)###

        'modified yukuta 
        Dim strWork As String

		'----入力値の取得
		'###2001/12/18 UPDATE(S)###
		'    '***お客様コード
		'        wk_CstCd = imtxtData(0).Text
		'###
		'***お客様名カナ
		'###2001/12/18 INSERT(E)###
		'***お客様名
		wk_CstNm = imtxtData(1).Text
		'***住所
		wk_Add = imtxtData(2).Text
		'***残高あり
		wk_Zankin = chkZankin.Value
		'***最終接触履歴(Ｆｒｏｍ)
        If imDate(0).Text = "____/__/__" Then
            wk_FDate = ""
        Else
            wk_FDate = imDate(0).Text
        End If
		'***最終接触履歴(Ｔｏ)
        If imDate(1).Text = "____/__/__" Then
            wk_TDate = ""
        Else
            wk_TDate = imDate(1).Text
        End If
		
		'**************************************************
		'*  ＦＲＯＭまでの作成
		'**************************************************
		'----「売掛残高ありお客様のみ」チェック時
		If bZankin = True Then
			strSQL = "SELECT "
			strSQL &= "cst_cd,"
			strSQL = strSQL & "cst_fstname2 & '　' & cst_lstname2 AS cst_name2,"
			strSQL = strSQL & "cst_fstname1 & '　' & cst_lstname1 AS cst_name1,"
			strSQL = strSQL & "cst_addr1 & cst_addr2 & cst_addr3 AS cst_addr,"
			strSQL &= "cst_tel,"
			strSQL &= "0 AS amt,"
			strSQL &= "cst_lstcntdate,"
			strSQL &= "del_flg "
			strSQL &= "FROM "
			strSQL &= "(SELECT "
			strSQL &= "TBL1.cst_cd,"
			strSQL &= "TBL2.cst_fstname1,TBL2.cst_lstname1,TBL2.cst_fstname2,TBL2.cst_lstname2,"
			strSQL &= "TBL2.cst_addr1,TBL2.cst_addr2,TBL2.cst_addr3,"
			strSQL &= "TBL2.cst_tel,"
			strSQL &= "TBL2.cst_lstcntdate,"
			strSQL &= "TBL2.del_flg "
			strSQL &= "FROM "
			strSQL &= "((SELECT cst_cd FROM "
			strSQL &= "(SELECT cst_cd FROM TTB_TRDINFMNG "
			strSQL &= "UNION "
			strSQL &= "(SELECT cst_cd FROM TTB_DEPTALL)) "
			strSQL &= "GROUP BY cst_cd) AS TBL1 "
			strSQL &= "LEFT JOIN " 'お客様コード/お客様氏名
			strSQL &= "(SELECT cst_cd,cst_fstname1,cst_lstname1,cst_fstname2,cst_lstname2,"
			strSQL &= "cst_addr1,cst_addr2,cst_addr3,cst_tel, "
			strSQL &= "cst_lstcntdate,del_flg "
			strSQL &= "FROM TTB_CSTSTD) AS TBL2 "
			strSQL &= "ON TBL1.cst_cd = TBL2.cst_cd "
			strSQL &= ")) AS TBL3 "
			
			'----「売掛残高ありお客様のみ」チェックなし時
		Else
			strSQL = "SELECT "
			strSQL &= "cst_cd,"
			strSQL = strSQL & "cst_fstname2 & '　' & cst_lstname2 AS cst_name2,"
			strSQL = strSQL & "cst_fstname1 & '　' & cst_lstname1 AS cst_name1,"
			strSQL = strSQL & "cst_addr1 & cst_addr2 & cst_addr3 AS cst_addr,"
			strSQL &= "cst_tel,"
			strSQL &= "0 AS amt,"
			strSQL &= "cst_lstcntdate,"
			strSQL &= "del_flg "
			strSQL &= "FROM "
			strSQL &= "TTB_CSTSTD "
			
		End If
		
		'**************************************************
		'*  ＷＨＥＲＥ句の作成
		'**************************************************
		'----「上様」は検索対象外とする
		
		strWhere = "WHERE (cst_cd <> '99999999999') AND (del_flg = 0)"
		
		'----お客様名カナ
		If wk_CstNmKana <> "" Then
            If AstCheck(wk_CstNmKana) = True Then
                'modified yukuta start
                'strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname2),'',cst_fstname2) " & "+ IIF(IsNull(cst_lstname2),'',cst_lstname2) " & " = " & ZZ00_Com.com_convSQL(wk_CstNmKana) & ")"
                strWork = "*" & wk_CstNmKana & "*"
                strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname2),'',cst_fstname2) " & " LIKE " & ZZ00_Com.com_convSQL(strWork) & ")"
            Else
                'strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname2),'',cst_fstname2) " & "+ IIF(IsNull(cst_lstname2),'',cst_lstname2) " & " LIKE " & ZZ00_Com.com_convSQL(wk_CstNmKana) & ")"
                strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname2),'',cst_fstname2) " & " LIKE " & ZZ00_Com.com_convSQL(wk_CstNmKana) & ")"
                'modified yukuta end
            End If
		End If
		
		'----お客様名
		If wk_CstNm <> "" Then
			If AstCheck(wk_CstNm) = True Then
                'modified yukuta start
                'strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname1),'',cst_fstname1) " & "+ IIF(IsNull(cst_lstname1),'',cst_lstname1) " & " = " & ZZ00_Com.com_convSQL(wk_CstNm) & ")"
                strWork = "*" & wk_CstNm & "*"
                strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname1),'',cst_fstname1) " & " LIKE " & ZZ00_Com.com_convSQL(strWork) & ")"
            Else
                'strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname1),'',cst_fstname1) " & "+ IIF(IsNull(cst_lstname1),'',cst_lstname1) " & " LIKE " & ZZ00_Com.com_convSQL(wk_CstNm) & ")"
                strWhere = strWhere & " AND (" & "IIF(IsNull(cst_fstname1),'',cst_fstname1) " & " LIKE " & ZZ00_Com.com_convSQL(wk_CstNm) & ")"
                'modified yukuta end
            End If
		End If
		
		'----住所
		If wk_Add <> "" Then
			If AstCheck(wk_Add) = True Then
				strWhere = strWhere & " AND (" & "IIF(IsNull(cst_addr1),'',cst_addr1) " & "+ IIF(IsNull(cst_addr2),'',cst_addr2) " & "+ IIF(IsNull(cst_addr3),'',cst_addr3) " & " = " & ZZ00_Com.com_convSQL(wk_Add) & ")"
			Else
				strWhere = strWhere & " AND (" & "IIF(IsNull(cst_addr1),'',cst_addr1) " & "+ IIF(IsNull(cst_addr2),'',cst_addr2) " & "+ IIF(IsNull(cst_addr3),'',cst_addr3) " & " LIKE " & ZZ00_Com.com_convSQL(wk_Add) & ")"
			End If
		End If
		
		'----最終接触履歴期間指定
		'*****ＦｒｏｍＴｏ指定
		If wk_FDate <> "" And wk_TDate <> "" Then
			strWhere = strWhere & " AND (Format(cst_lstcntdate,'YYYY/MM/DD') BETWEEN '" & wk_FDate & "' AND '" & wk_TDate & "')"
		Else
			'***Ｆｒｏｍのみ
			If wk_FDate <> "" Then
				strWhere = strWhere & " AND (Format(cst_lstcntdate,'YYYY/MM/DD') >= '" & wk_FDate & "')"
			End If
			
			'***Ｔｏのみ
			If wk_TDate <> "" Then
				strWhere = strWhere & " AND (Format(cst_lstcntdate,'YYYY/MM/DD') <= '" & wk_TDate & "')"
			End If
		End If
		
		Return strSQL & strWhere
		
	End Function

	'--------------------------------------
	'概要
	'   アスタリスクが入力されたか判定し、有無を返す。
	'ﾊﾟﾗﾒｰﾀ
	'   StrSelect   As   String  (I)   ＊検索文字列
	'返り値
	'   ＊があれば、FALSE
	'   ＊がなければ、TRUE
	'履歴
	'   2001/10/18  新規作成
	'--------------------------------------
	Private Function AstCheck(ByRef StrSelect As String) As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		Dim wStrOld As String = StrSelect '文字列格納用
		Dim wIntCount As Short = InStr(wStrOld, "*") 'アスタリスクの個数格納用
		
		AstCheck = True

		'***----- アスタリスクチェック
		
		If wIntCount > 0 Then
			AstCheck = False
		End If

		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'   お客様ごとの売掛金残高を取得する
	'返り値
	'   成功：SUCCESS
	'   失敗：FAILURE
	'履歴
	'   2001/10/18  新規作成
	'--------------------------------------
	Private Function Get_UriageZandaka(ByRef rsTmp As ADODB.RecordSet, ByRef lRecCnt As Integer) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim strSORT As String = "" 'ＳＯＲＴ文
		Dim strCstcd As String = "" 'お客様コード
		Dim wkrsObj As ADODB.RecordSet 'レコードセットオブジェクト
		Dim rsMak As ADODB.RecordSet '作成レコードセット
		Dim MaxKanriNo As String = "" '取引管理番号（取引管理テーブル）
		Dim curZenGetsuZan As Decimal '前月残高（取引管理テーブル）
		Dim UriKanriNo As String = "" '取引管理番号（売掛残高テーブル）
		Dim curUrikakeZan As Decimal '前月残高（売掛残高テーブル）
		Dim sumKASI As Decimal '貸方合計
		Dim sumKARI As Decimal '借方合計
		Dim wkCstName As String = "" '作業用お客様名
		'###2001/12/18 INSERT(S)###
		Dim wkCstNameKana As String = "" '作業用お客様名カナ
		'###2001/12/18 INSERT(E)###
		Dim wkAddress As String = "" '作業用住所
		Dim wkZankin As Decimal '作業用売掛残高
		Dim lLoopCnt As Integer
		Dim lLoopMax As Integer
		Dim bGetZandaka As Boolean '売掛残高取得の有無
		Dim lDelCnt As Integer '削除行数
		
		'----初期化
		Get_UriageZandaka = FAILURE
		
		'>>>>>>>>>>>>>>>>
		'繰り返し処理開始
		'>>>>>>>>>>>>>>>>
		'-----パラメータに存在するお客様分繰り返す
		With GrdUK18
			lLoopMax = .Rows - 1
			lDelCnt = 0
			For lLoopCnt = 1 To lLoopMax
				
				'お客様コードの取得
				strCstcd = .TextMatrix(lLoopCnt - lDelCnt, 0)
				
				'売掛残有無に拘らずお客様を取得する場合は、売掛のあるお客様の場合のみ残高をチェックするように修正
				If chkZankin.Value = False Then
					If rsTmp.EOF = False Then
						If rsTmp.Fields("cst_cd").Value = strCstcd Then
							bGetZandaka = True
							rsTmp.MoveNext()
						Else
							bGetZandaka = False
						End If
					Else
						bGetZandaka = False
					End If
				Else
					bGetZandaka = True
				End If
				
				If bGetZandaka = True Then
					'**************************************************
					'*  売掛残高管理テーブルよりデータ取得
					'**************************************************
					'----売掛残高管理テーブルより売掛残高を取得
					strSQL = "SELECT * "
					strSQL &= "FROM TTB_DEPTALL "
					strSQL &= "WHERE "
					strSQL = strSQL & "cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " "
					
					'----売掛金残高取得ＳＱＬの発行
					Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", wkrsObj)
					
					'ＤＢエラーチェック処理
					Select Case Ret
						Case 0 '正常処理
							UriKanriNo = wkrsObj.Fields("bus_code").Value
							curUrikakeZan = wkrsObj.Fields("dept_all").Value
						Case 1 'データゼロ件時
							UriKanriNo = ""
							curUrikakeZan = 0
						Case 2, 3 'データベースエラー発生時
							Call ZZ00_Com.com_showMessage("K000W02", gMyHwnd, gBtnNum, gFrmId, "Get_UriageZandaka", Ret, "売掛残高管理テーブルデータ取得エラー")
							Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
							rsMak = Nothing
							wkrsObj = Nothing
							Exit Function
					End Select
					
					'-----オブジェクトの解放
					wkrsObj = Nothing
					
					'**************************************************
					'*  取引管理テーブルよりデータ取得
					'**************************************************
					'----取引管理テーブルより売掛残高を取得
					strSQL = "SELECT Sum(buycrd_amt) AS buy_amt, Sum(slscrd_amt) AS sls_amt "
					strSQL &= "FROM TTB_TRDINFMNG "
					strSQL = strSQL & "WHERE cst_cd =" & ZZ00_Com.com_convSQL(strCstcd) & " AND "
					strSQL &= "((buycrd_cd IN (1031,1032,1033,1039)) OR "
					strSQL &= "(slscrd_cd IN (1031,1032,1033,1039))) "
					'///// 2006/10/13 江崎 Ver4.06 START/////
					'削除データは集計対象外とする
					strSQL &= "AND spr1='0' "
					'///// 2006/10/13 江崎 Ver4.06 E N D/////
					
					'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
					'最大管理番号を[日付]+[取引管理番号]に変更
					'売掛残高管理テーブルにデータが存在した場合、売掛残高を管理している
					'取引番号以降の売掛金残高を算出する
					If UriKanriNo <> "" Then
						strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd > '" & UriKanriNo & "'"
					End If
					'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
					
					'-----前月残高データ取得ＳＱＬ発行-----
					Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, vbNullString, wkrsObj)
					
					'エラーチェック処理
					Select Case Ret
						Case 0 '正常終了
							If IsNull6(wkrsObj.Fields("buy_amt").Value) = True Then '借方合計
								sumKARI = 0
							Else
								sumKARI = wkrsObj.Fields("buy_amt").Value
							End If
							If IsNull6(wkrsObj.Fields("sls_amt").Value) = True Then '貸方合計
								sumKASI = 0
							Else
								sumKASI = wkrsObj.Fields("sls_amt").Value
							End If
						Case 1 'データゼロ件時
							sumKARI = 0
							sumKASI = 0
						Case 2, 3 'データベースエラー発生時
							Call ZZ00_Com.com_showMessage("K000W02", gMyHwnd, gBtnNum, gFrmId, "Get_UriageZandaka", Ret, "取引管理データ取得エラー")
							Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
							rsMak = Nothing
							wkrsObj = Nothing
							Exit Function
					End Select
					
					wkrsObj = Nothing
					
					'----残高の計算
					wkZankin = (sumKARI - sumKASI) + curUrikakeZan
					
					'「売掛残高のあるお客様のみ」を選択時は、残高ゼロの時は表示しない
					If wkZankin <> 0 Or chkZankin.Value <> 1 Then
						
						.TextMatrix(lLoopCnt - lDelCnt, 5) = wkZankin
						
					Else
						'.RowHidden(lLoopCnt) = True
						.RemoveItem((lLoopCnt - lDelCnt))
						lDelCnt += 1
					End If
					
				End If
				
				If Err.Number <> 0 Then
					Call ZZ00_Com.com_showMessage("K000W01", gMyHwnd, gBtnNum, gFrmId, "Get_UriageZandaka", Ret, "表示データ設定エラー")
					Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
					Exit Function
				End If
			Next
			'>>>>>>>>>>>>>>>>
			'繰り返し処理終了
			'>>>>>>>>>>>>>>>>
		End With
		
		'件数取得
		lRecCnt -= lDelCnt
		
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   imDateコントロール編集処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   Index       , I , 編集されたDateコントロールのIndex
	'履歴
	'       新規作成    2001/12/15
	'---------------------------------------------------------------------------------------------------
	Private Sub imDate_Change(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
        If IsDate6(imDate(Index).Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   imDateコントロールキープレス処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   Index       , I , 編集されたDateコントロールのIndex
	'履歴
	'       新規作成    2001/12/15
	'---------------------------------------------------------------------------------------------------
	Private Sub imDate_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
		On Error Resume Next
		Err.Clear()
		
        If IsDate6(imDate(Index).Text) Then
            If KeyAscii <> VBRUN.KeyCodeConstants.vbKeyDelete And KeyAscii <> VBRUN.KeyCodeConstants.vbKeyBack Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If
		
	End Sub

End Class
