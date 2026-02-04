' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmUK11A

	Private gRecRow As Integer 'ソート前の選択行番号

	'------------------------------------
	'概要:画面表示処理
	'　　フォームロード時
	'ロゴ設定、ボタン設定、その他コンボ設定、テキストの値設定とフォームロード時テキスト内容取得処理を行
	'う
	'担当者
	'　　大沼広志'
	'ﾊﾟﾗﾒｰﾀｰ
	'返り値：なし
	'履歴
	'　 新規作成：2001/10/18
	'------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		
		'フォームオブジェクト
		gobjFormname = Me
		
		'グリッドオブジェクト生成
		gobjGrd = GrdUK11
		
		'グリッド合計オブジェクト生成
		gobjGrdTotal = GrdTotalUK11
		
		'自画面ＩＤ設定
		gScrnID = "UK11A"
		
		'フォームハンドル取得
		MFormID = Me.hWnd
		
		'初期画面設定
		imgHonda.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダタイトル
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
			Unload6(Me)
			Exit Sub
		End If

		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '機能説明
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーボタン表示
		Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		
		'検索ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSearch, 2, "入金一覧情報を検索します。")
		
		'閉じるボタン
		Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "この画面を閉じます。")
		
		'選択ボタン
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "入金情報を選択します。")
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
			Unload6(Me)
			Exit Sub
		End If

		'グリッド設定関数呼出
		'データ部グリッド
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		Ret = ZZ00_Com.com_initFlexGrid(gobjGrd, 16, 1, 0, 1)
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
		If Ret <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'合計欄グリッド
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_S /////
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		Ret = ZZ00_Com.com_initFlexGrid(gobjGrdTotal, 20, 1, 0, 0)
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		'/////修正 2004/12/27 田仲 Ver4.00 調整項目No13 対応_E /////
		If Ret <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
			Unload6(Me)
			Exit Sub
		End If
		
		'グリッドを入金一覧表仕様に設定
		Call GridSet()
		
		'画面制御関数呼出
		BtnCtl = 20
		ScrnMode = 1
		Call ScrnCtl(BtnCtl, ScrnMode)
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			'売掛業務終了コード設定関数呼出
			Call SetENDPrm(gScrnID)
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
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub cmdSearch_Click() Handles cmdSearch.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim NyukinNum As String = "" '入金番号
		Dim RyoshuNum As String = "" '領収書番号
		Dim cstcode As String = "" 'お客様コード
		Dim CstKName As String = "" 'お客様名カナ 追加 2002/10/31 橋本 Ver2.01 調整項目No43対応
		Dim CstName As String = "" 'お客様名
		Dim Uesama As Short '上様
		Dim strSQL As String = "" 'ＳＱＬ
		Dim Total_SQL As String = "" 'WHERE句
		Dim RecCheck As String = "" 'グリッド表示チェック変数
		Dim RecCnt As Integer 'データ件数
		
		'検索期間の初期化
		DateFrom = ""
		DateTo = ""
		
		'画面非活性
		BtnCtl = 40
		ScrnMode = 2
		Call ScrnCtl(BtnCtl, ScrnMode)
		
		'コントロール入力値を変数に格納
		NyukinNum = imtxtNyukinNum.Text
		RyoshuNum = imtxtRyoushuNum.Text
		cstcode = imtxtCstCode.Text
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No43対応_S /////
		CstKName = imtxtCstNMKana.Text
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No43対応_E /////
		CstName = imtxtCstName.Text
		
        If imDateFrom.Text = "____/__/__" Then
            DateFrom = ""
        Else
            DateFrom = imDateFrom.Text
        End If
		
        If imDateTo.Text = "____/__/__" Then
            DateTo = ""
        Else
            DateTo = imDateTo.Text
        End If
		
		Uesama = CShort(Uesama1.Value)

		'ＳＱＬ作成関数の呼出
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No43対応 パラメータ追加/////
        Ret = MakeSQL(NyukinNum, RyoshuNum, cstcode, CstKName, CstName, DateFrom, DateTo, Uesama, strSQL, Total_SQL)
        If Ret <> SUCCESS Then
            ProcName = "MakeSQL"
            MmsgID = "K000W01"
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)

            '画面制御関数呼出
            BtnCtl = 10
            ScrnMode = 1
            Call ScrnCtl(BtnCtl, ScrnMode)

            Exit Sub
        End If

		'ＳＱＬ実行関数の呼出
		
		Ret = ExcSQL(strSQL, Total_SQL)
		If Ret <> SUCCESS Then
			'返り値チェック
			'Ret=1　or　3は共通関数エラー、その他はシステムエラー
			'エラーナンバーはRet=1　or　3は1,3をエラーナンバーとする
			Select Case Ret
				Case 1 '対象データ無し
					
					'データ件数ゼロ件を表示
					lblDataCnt.Caption = 0
					
					'データソースを切断しグリッドの初期化を行う
					gobjGrd.DataSource = Nothing
					gobjGrdTotal.DataSource = Nothing
					
					'データ部グリッド
                    '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
                    ' 2014/01/29 Ver5.00 Bug Fix Start
                    CType(gobjGrd, C1.Win.C1FlexGrid.C1FlexGrid).BeginUpdate()
                    Ret = ZZ00_Com.com_initFlexGrid(gobjGrd, 16, 1, 0, 1)
                    CType(gobjGrd, C1.Win.C1FlexGrid.C1FlexGrid).EndUpdate()
                    ' 2014/01/29 Ver5.00 Bug Fix End
                    '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
					If Ret <> 0 Then
						ProcName = "com_initFlexGrid"
						MmsgID = "K000W01"
						ErrNo = CStr(Ret)
						ErrMsg = "グリッド設定エラー"
						Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
						
						'画面制御関数呼出
						BtnCtl = 10
						ScrnMode = 1
						Call ScrnCtl(BtnCtl, ScrnMode)
						Exit Sub
					End If
					
					'合計欄のグリッド
                    '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
                    ' 2014/01/29 Ver5.00 Bug Fix Start
                    CType(gobjGrdTotal, C1.Win.C1FlexGrid.C1FlexGrid).BeginUpdate()
                    Ret = ZZ00_Com.com_initFlexGrid(gobjGrdTotal, 20, 1, 0, 0)
                    CType(gobjGrdTotal, C1.Win.C1FlexGrid.C1FlexGrid).EndUpdate()
                    ' 2014/01/29 Ver5.00 Bug Fix End
                    '/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
					If Ret <> 0 Then
						ProcName = "com_initFlexGrid"
						MmsgID = "K000W01"
						ErrNo = CStr(Ret)
						ErrMsg = "グリッド設定エラー"
						Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
						
						'画面制御関数呼出
						BtnCtl = 10
						ScrnMode = 1
						Call ScrnCtl(BtnCtl, ScrnMode)
						Exit Sub
					End If
					
					'グリッドを入金一覧表仕様に設定
					Call GridSet()
					
					'画面制御関数呼出
					BtnCtl = 20
					ScrnMode = 1
					Call ScrnCtl(BtnCtl, ScrnMode)
					
					'メッセージ出力
					MmsgID = "K000I04"
					Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn)
					
				Case 3 'ＤＢエラー
					MmsgID = "K000W02"
					ProcName = "ExcSQL"
					ErrNo = CStr(Ret)
					ErrMsg = "入金管理テーブルアクセスエラー"
					Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
					
					'画面制御関数呼出
					BtnCtl = 10
					ScrnMode = 1
					Call ScrnCtl(BtnCtl, ScrnMode)
					
				Case Else
					MmsgID = "K000W01"
					ProcName = "ExcSQL"
					ErrNo = Err.Number
					ErrMsg = Err.Description
					Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
					
					'画面制御関数呼出
					BtnCtl = 10
					ScrnMode = 1
					Call ScrnCtl(BtnCtl, ScrnMode)
					
			End Select
			
			Exit Sub
		End If

		'取得データの表示
		gMDataRecordset.MoveLast()
		gMDataRecordset.MoveFirst()
		
		'レコード件数の取得
		RecCnt = gMDataRecordset.RecordCount
		
		'横スクロールバー表示させないため、一時的にスクロールバーの表示を抑止する
		gobjGrd.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone
		
		'レコード件数の表示
		lblDataCnt.Caption = Format6(RecCnt, "###,###,##0")
		
		'レコードセットの接続
        'MODIFIED yamano
        'gobjGrd.DataSource = gMDataRecordset
        'modified yukuta 
        gobjGrdTotal.DataSource = gMTotalRecordset
        ZZ00_Com.SetGridManyData(gobjGrd, gMDataRecordset)
        'ZZ00_Com.SetGridVB6VSFlex(gobjGrd, gMDataRecordset) 'データソース設定(ラッパー用)
        'ZZ00_Com.SetGridVB6VSFlex(gobjGrdTotal, gMTotalRecordset) 'データソース設定(ラッパー用)

		'グリッドを入金一覧表仕様に設定
		Call GridSet()
		
		'スクロールバー抑止の解除
		gobjGrd.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth
		
		'先頭から表示する
		GrdUK11.Row = 1
		GrdUK11.ShowCell(1, 0)
		
		'画面制御関数呼出
		BtnCtl = 30
		ScrnMode = 1
		Call ScrnCtl(BtnCtl, ScrnMode)
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			ProcName = "cmdSearch_Click"
			MmsgID = "K000W01"
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
			
			'画面制御関数呼出
			BtnCtl = 10
			ScrnMode = 1
			Call ScrnCtl(BtnCtl, ScrnMode)
			
		End If
	End Sub
	
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		'--------------------------------------
		'概要
		'選択ボタン押下時
		'選択されたグリッドデータを入金処理画面へ引き渡す
		'担当者
		'   大沼広志
		'ﾊﾟﾗﾒｰﾀｰ
		'   無し
		'戻り値
		'   無し
		'履歴
		'           2001/10/18                 新規作成
		'--------------------------------------
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim MNyukinNum As String = "" '入金番号
		Dim MCstCode As String = "" 'お客様コード
		Dim MNyukinDate As String = "" '入金日
		Dim MShodanNum As String = "" 'ご商談番号
		Dim MDelFlg As String = "" '削除フラグ
		Dim TenpoInf As TYP_STOREINF '構造体定義
		Dim NextScrnID As String = "" '遷移先画面ＩＤ
		Dim Kanridate As String = "" '管理年月

		'クイック売上データチェック
		'ご商談番号取得
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		GrdUK11.Col = 13
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		MShodanNum = GrdUK11.Text
		'画面非表示項目ご商談番号フィールドにデータが存在していたらＮＧ
		If MShodanNum <> "" Then
			MmsgID = "UK11E01"
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn)
			Exit Sub
		End If
		
		'削除済みデータチェック
		'削除フラグ取得
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		GrdUK11.Col = 14
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		MDelFlg = GrdUK11.Text
		'画面非表示項目削除フラグが-1だったらＮＧ
		If MDelFlg = "-1" Then
			MmsgID = "UK11E03"
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn)
			Exit Sub
		End If
		
		'月次締上げチェック
		'店舗情報取得関数より管理年月を取得
		Ret = Get_StoreInf(TenpoInf)
		If Ret <> SUCCESS Then
			ProcName = "Get_StoreInf"
			MmsgID = "K000W02"
			ProcName = "Get_StoreInf"
			ErrNo = CStr(Ret)
			ErrMsg = "店舗情報取得エラー"
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
			
			'画面制御関数呼出
			BtnCtl = 10
			ScrnMode = 1
			Call ScrnCtl(BtnCtl, ScrnMode)
			
			Exit Sub
		End If
		
		Kanridate = Format6(TenpoInf.prCtldate, "0000/00")
		
		' 入金日取得
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
		GrdUK11.Col = 4
		'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
		MNyukinDate = Format6(GrdUK11.Text, "yyyy/mm")
		
		'締上げ済みデータはＮＧ
		If Kanridate > MNyukinDate Then
			MmsgID = "UK11E02"
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn)
			Exit Sub
		End If
		
		'システムエラーチェック
		If Err.Number <> 0 Then
			ProcName = "cmdSelect_Click"
			MmsgID = "K000W01"
			ErrNo = Err.Number
			ErrMsg = Err.Description
			Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn, gScrnID, ProcName, ErrNo, ErrMsg)
			
			'画面制御関数呼出
			BtnCtl = 10
			ScrnMode = 1
			Call ScrnCtl(BtnCtl, ScrnMode)
			Exit Sub
		End If

		'確認メッセージ出力
		MmsgID = "K000Q05"
		Call ZZ00_Com.com_showMessage(MmsgID, MFormID, MPushBtn)
		
		Select Case MPushBtn
				
			Case 6 'はい選択
				'引継ぎ情報設定
				'画面ＩＤ
				NextScrnID = "UK01"
				'お客様コード取得
				'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
				GrdUK11.Col = 12
				'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////
				MCstCode = GrdUK11.Text
				'入金番号取得
				GrdUK11.Col = 0
				MNyukinNum = GrdUK11.Text
				Call SetPrm(NextScrnID, MCstCode, MNyukinNum)
				'画面を閉じる
				Unload6(Me)
				
			Case 7 'いいえ選択
				'画面を閉じる
				Unload6(Me)
				
			Case 2 'キャンセル選択
				Exit Sub
				
		End Select

	End Sub

	'--------------------------------------
	'概要
	'データ部のスクロールにあわせて合計欄もスクロール
	'担当者
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀｰ
	'   配列インデックス
	'戻り値
	'   無し
	'履歴
	'           2001/10/31                 新規作成
	'--------------------------------------
	
	Private Sub GrdUK11_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles GrdUK11.AfterScroll
		
		On Error Resume Next
		Err.Clear()
		
		GrdTotalUK11.LeftCol = GrdUK11.LeftCol
		
	End Sub

	'--------------------------------------
	'概要
	'列幅の変更をデータ欄と合計欄同時リンクさせる
	'担当者
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀｰ
	'   配列インデックス
	'戻り値
	'   無し
	'履歴
	'           2001/10/25                 新規作成
	'--------------------------------------
	
	Private Sub GrdUK11_AfterUserResize(ByVal Row As Integer, ByVal Col As Integer) Handles GrdUK11.AfterUserResize
		
		On Error Resume Next
		Err.Clear()
		
		'/////故障管理簿(Ver300以降) No.17 2005/12/15 対応_S/////
		If Col = -1 Then
			Exit Sub
		ElseIf Col = 15 Then
			GrdTotalUK11.ColWidth(19) = GrdUK11.ColWidth(Col)
		Else
			GrdTotalUK11.ColWidth(Col) = GrdUK11.ColWidth(Col)
		End If
		'/////故障管理簿(Ver300以降) No.17 2005/12/15 対応_E/////
		
	End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   'ヘッダークリック前の一意キーソート
    '   '
    '   '担当者
    '   '   大沼広志
    '   'ﾊﾟﾗﾒｰﾀｰ
    '   '   Byval Col As Long       (O)
    '   '   Byval Order As Integer  (O)
    '   '戻り値
    '   '   無し
    '   '履歴
    '   '           2001/10/24                 新規作成
    '   '--------------------------------------

    'Private Sub GrdUK11_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles GrdUK11.BeforeSort

    '	On Error Resume Next
    '	Err.Clear()

    '	'選択されている行番号の取得
    '	gRecRow = GrdUK11.Row

    '	'最初に一意な項目（入金番号）にてソートする
    '	GrdUK11.Select(0, 0)
    '	GrdUK11.Sort = VSFlex7.SortSettings.flexSortGenericDescending

    '	'ソート実行中を画面に表示しない
    '	GrdUK11.Redraw = VSFlex7.RedrawSettings.flexRDNone

    'End Sub

    ''--------------------------------------
    ''概要
    ''レコードセットのソート
    ''グリッドソート実行時にレコードセットも同様のソートを行う
    ''担当者
    ''   大沼広志
    ''ﾊﾟﾗﾒｰﾀｰ
    ''   Byval Col As Long       (O)
    ''   Byval Order As Integer  (O)
    ''戻り値
    ''   無し
    ''履歴
    ''           2001/10/24                 新規作成
    ''--------------------------------------
    'Private Sub GrdUK11_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles GrdUK11.AfterSort

    '	On Error Resume Next
    '	Err.Clear()

    '	Dim strSORT As String = "" '昇順、降順

    '	'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_S /////
    '	Select Case Col
    '		Case 0
    '			If Order = 1 Then
    '				strSORT = "PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAYMNG_CD desc"
    '			End If

    '		Case 1
    '			If Order = 1 Then
    '				strSORT = "CHECK_NO asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "CHECK_NO desc, PAYMNG_CD asc"
    '			End If

    '		Case 2
    '			If Order = 1 Then
    '				strSORT = "FULLNAME asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "FULLNAME desc, PAYMNG_CD asc"
    '			End If

    '		Case 3
    '			If Order = 1 Then
    '				strSORT = "KANANAME asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "KANANAME desc, PAYMNG_CD asc"
    '			End If

    '		Case 4
    '			If Order = 1 Then
    '				strSORT = "PAY_DATE asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_DATE desc, PAYMNG_CD asc"
    '			End If

    '		Case 5
    '			If Order = 1 Then
    '				strSORT = "PAY_CASH asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_CASH desc, PAYMNG_CD asc"
    '			End If

    '		Case 6
    '			If Order = 1 Then
    '				strSORT = "PAY_CRDT asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_CRDT desc, PAYMNG_CD asc"
    '			End If

    '		Case 7
    '			If Order = 1 Then
    '				strSORT = "PAY_OTH asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_OTH desc, PAYMNG_CD asc"
    '			End If

    '		Case 8
    '			If Order = 1 Then
    '				strSORT = "PAY_TRD asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_TRD desc,PAYMNG_CD asc"
    '			End If

    '		Case 9
    '			If Order = 1 Then
    '				strSORT = "PAY_ADV asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_ADV desc,PAYMNG_CD asc"
    '			End If

    '		Case 10
    '			If Order = 1 Then
    '				strSORT = "PAY_DISC asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_DISC desc, PAYMNG_CD asc"
    '			End If

    '		Case 11
    '			If Order = 1 Then
    '				strSORT = "PAY_SUMAMT asc, PAYMNG_CD asc"
    '			Else
    '				strSORT = "PAY_SUMAMT desc,PAYMNG_CD asc"
    '			End If

    '	End Select
    '	'/////修正 2003/12/22 江崎 Ver3.00 調整項目NoC22 対応_E /////

    '	'レコードセットのソート
    '	If (gMDataRecordset Is Nothing) = False Then
    '		gMDataRecordset.Sort = strSORT
    '	End If

    '	'ソート前に選択されていた行を選択状態に戻す
    '	GrdUK11.Row = gRecRow

    '	'ソート完了後画面を表示する
    '	GrdUK11.Redraw = CShort(True)

    'End Sub
    'modified yukuta end

	'--------------------------------------
	'概要
	'ハードコピーボタン押下時
	'共通ハードコピー関数を呼び出し画面のハードコピーを印刷する
	'担当者
	'   大沼広志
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
	'   大沼広志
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
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀｰ
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/10/18                 新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        Dim Ret As Integer

		On Error Resume Next
		Err.Clear()
		
		'オブジェクトの開放
		'オブジェクトの有無を確認
		If (gobjFormname Is Nothing) = False Then
			gobjFormname = Nothing
		End If
		If (gobjGrd Is Nothing) = False Then
			gobjGrd = Nothing
		End If
		If (gobjGrdTotal Is Nothing) = False Then
			gobjGrdTotal = Nothing
		End If
		If (gMDataRecordset Is Nothing) = False Then
			gMDataRecordset = Nothing
		End If
		If (gMTotalRecordset Is Nothing) = False Then
			gMTotalRecordset = Nothing
		End If
		
		'グローバル変数初期化
		gRecCount = 0
		gScrnID = ""
		MmsgID = ""
		MFormID = 0
		MPushBtn = 0
		ProcName = ""
		BtnCtl = 0
		ScrnMode = 0
		ErrNo = 0
		ErrMsg = ""

        'modified yukuta start
        'フォームを閉じてもセッションが完全に切れてなくロックファイル(ldb)が残ったままになり
        'UK01へ戻って排他モードセッションを再生成する際に生成エラーが発生する
        'そのためここで一旦セッションをクリアして共有モードで再生成する
        SysDb.Close() : SysDb = Nothing
        Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, SHARE_MODE)
        If Ret = 1 Then
            ZZ00_Com = Nothing
            SysDb = Nothing
            Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
        ElseIf Ret = 2 Then
            ZZ00_Com = Nothing
            SysDb = Nothing
            Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
        End If
        'modified yukuta end

	End Sub

	'--------------------------------------
	'概要
	'入金処理画面Ａを制御する
	'
	'担当者
	'大沼
	'ﾊﾟﾗﾒｰﾀ
	'BtnCtl   as Byte　：(I)ボタン制御選択
	'ScrnMode  as Byte　：(I)画面制御選択
	'返り値
	'無し
	'履歴
	'       2001/10/18　新規作成
	'--------------------------------------
	Public Sub ScrnCtl(ByRef BtnCtl As Byte, ByRef ScrnMode As Byte)
		
		On Error Resume Next
		Err.Clear()
		
		'ボタンの制御
		Select Case BtnCtl
			Case 10 'エラー発生時
				'選択ボタン設定
				cmdSelect.Enabled = False
				
				'検索ボタン設定
				cmdSearch.Enabled = False
				
				'閉じるボタン設定
				cmdClose.Enabled = True
				
			Case 20 'データ０件時
				cmdSelect.Enabled = False
				
				cmdSearch.Enabled = True
				
				cmdClose.Enabled = True
				
			Case 30 'データ存在時
				cmdSelect.Enabled = True
				
				cmdSearch.Enabled = True
				
				cmdClose.Enabled = True
				
			Case 40
				cmdSelect.Enabled = False
				
				cmdSearch.Enabled = False
				
				cmdClose.Enabled = False
		End Select
		
		'画面の制御
		Select Case ScrnMode
			Case 1
				Me.Enabled = True
			Case 2
				Me.Enabled = False
		End Select

	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード
	'担当者
	'   大沼広志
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
	Private Sub GrdUk11_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles GrdUK11.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With GrdUK11
			
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(GrdUK11)
						KeyCode = 0
					End If
                    'modified yukuta start
                Case VBRUN.KeyCodeConstants.vbKeyReturn
                    If .Row > 0 Then
                        'Enterキーで選択ボタン押下処理
                        Call cmdSelect_Click()
                    End If
                    'modified yukuta end
            End Select
			
		End With
		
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
    Private Sub imDateFrom_Change() Handles imDateFrom.TextChanged

        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateFrom.Text) Then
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
    Private Sub imDateFrom_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateFrom.KeyPress
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateFrom.Text) Then
            If AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyDelete And AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyBack Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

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
    Private Sub imDateTo_Change() Handles imDateTo.TextChanged

        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateTo.Text) Then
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
    Private Sub imDateTo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imDateTo.KeyPress
        On Error Resume Next
        Err.Clear()

        If IsDate6(imDateTo.Text) Then
            If AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyDelete And AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyBack Then
                e.KeyChar = Chr(0)
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

End Class
