' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSH08

	Private Const MeID As String = "SH08"
	'----- 画面ＩＤ
	
	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	Private Const WARNING As Short = 2
	'----- 関数戻り値：警告
	
	Private Recordset As ADODB.RecordSet '----- レコードセット（共用）
	
	Private RegistedFlg As frmSH08.enmRegistedFlg '----- 登録済フラグ
	Friend Enum enmRegistedFlg
		'***** 登録済フラグ内容（列挙型）
		enmRegistedFlg_Before = 0 '----- 登録前
		enmRegistedFlg_After = 1 '----- 登録済
		enmRegistedFlg_Error = 2 '----- 登録エラー
	End Enum

	Private SH08_Param As frmSH08.SH08_ParamType '----- パラメータ格納領域
	Friend Structure SH08_ParamType
	
		'***** パラメータ構造体
		Public SH08_Param_FrmID As String '----- 画面ＩＤ
		Public SH08_Param_CatlgCtgCd As String '----- カタログカテゴリ
		Public SH08_Param_StoreCtgCd As String '----- 自店カテゴリ
	End Structure

	'--------------------------------------
	'概要
	'パラメータ引継ぎ関数
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'frmID      , I ,       画面ＩＤ
	'CatlgCtgCd , I ,       カタログカテゴリコード（省略可能）
	'StoreCtgCd , I ,       自店カテゴリコード　　（省略可能）
	'履歴
	'           2001/08/24  新規作成
	'           2001/10/02  故障対応【モーダル表示に変更】
	'--------------------------------------
	Public Sub SH08_SetParam(ByRef FrmID As String, Optional ByRef CatlgCtgCd As String = "", Optional ByRef StoreCtgCd As String = "")
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With SH08_Param '***** 引継パラメータ退避
			.SH08_Param_FrmID = FrmID '----- 画面ＩＤ
			.SH08_Param_CatlgCtgCd = CatlgCtgCd '----- カタログカテゴリコード
			.SH08_Param_StoreCtgCd = StoreCtgCd '----- 自店カテゴリコード
		End With
		
		Load6(Me) '----- 画面のロード
		
		Me.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）
		
	End Sub

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'フォームをアンロードする
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/24   新規作成
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'登録ボタン処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdRegist_Click() Handles cmdRegist.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'入力チェック実行
		If chkExist() = FAILURE Then '***** 入力チェックＮＧの場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
            imtPtnNM.Focus() '----- フォーカス設定（パターン名）
			Exit Sub '----- 処理終了
		End If
		
		'製品商談パターン登録処理
		If rgsBsnPtnIns() = FAILURE Then '***** 登録処理異常時
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		RegistedFlg = enmRegistedFlg.enmRegistedFlg_After '----- 登録済フラグ（登録済）
		'/////追加 2004/12/22 江崎 Ver4.00 調整項目No.2 対応_S /////
		frmSH01.Caption = SH01_TITLE '----- フォームタイトル設定
		'/////追加 2004/12/22 江崎 Ver4.00 調整項目No.2 対応_E /////
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'製品商談パターン、パターン明細ＴＢＬへのインサート処理呼出
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Function rgsBsnPtnIns() As Short
		
		Dim MAXNO As String = "" '----- パターンテーブルの最大値
		Dim PtnLastUpdate As Date '----- 更新日時
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsBsnPtnIns = FAILURE '----- 戻り値
		
		PtnLastUpdate = Format6(Now, "YYYY/MM/DD hh:mm:ss") '----- 最終更新日時
		
		'********************************
		'*     トランザクション開始     *
		'********************************
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		'製品商談パターンＴＢＬへのインサート処理
		If rgsBsnPtn(MAXNO, PtnLastUpdate) <> SUCCESS Then '***** エラー時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		'製品商談パターン明細ＴＢＬへのインサート処理
		If rgsBsnPtnD(MAXNO, PtnLastUpdate) <> SUCCESS Then '***** エラー時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		G_SysDb.CommitTrans() '----- コミット
		'********************************
		'*     トランザクション終了     *
		'********************************
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'フォームロード処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/24  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Recordset = New ADODB.RecordSet() '----- レコードセットの生成（共用）
		
		RegistedFlg = enmRegistedFlg.enmRegistedFlg_Before '----- 登録済フラグ（登録前）
		
		'画像設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定
		
		'ボタン設定
		Call ZZ00_com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
		Call ZZ00_com.com_initSSCommand(cmdRegist, 4, "商談パターンを登録します。") '----- パターン登録ボタン
		Call ZZ00_com.com_initSSCommand(cmdClose, 7, "商談パターン登録を終了します。") '----- 閉じるボタン
		
		Unload6(WaitForm) '----- 実行待ち画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'入力・存在チェック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/21  新規作成
	'--------------------------------------
	Private Function chkExist() As Short
		
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- エラー処理返り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		chkExist = FAILURE '----- 戻り値

		'パターン名有無チェック
		If Trim(imtPtnNM.Text) = "" Then '***** パターン名の入力無しの場合
			Call ZZ00_com.com_showMessage("SH08E01", Me.hWnd, PushBtn) '----- メッセージ出力（エラー）
			Exit Function '----- 処理終了
		End If

		'アスタリスクチェック
		If InStr(imtPtnNM.Text, "*") <> 0 Then '***** 半角アスタリスク有り
			Call ZZ00_com.com_showMessage("SH01E90", Me.hWnd, PushBtn) '----- メッセージ出力（エラー）
			Exit Function '----- 処理終了
		End If

		SqlCommand = "SELECT gdsptn_nm " & "FROM   TTB_GDSPTNSTD " & "WHERE (gdsptn_nm = " & ZZ00_com.com_convSQL(imtPtnNM.Text) & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録")
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "chkExist", "製品商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		If Recordset.RecordCount <> 0 Then '***** パターン名が既に登録済の場合
			Call ZZ00_com.com_showMessage("SH08E02", Me.hWnd, PushBtn) '----- エラーメッセージ出力
			Exit Function '----- 処理終了
		End If
		
		Recordset.Close() '----- レコードセットクローズ
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'ハードコピーアイコンクリック処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/20  新規作成
	'--------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'フォームアンロード処理
	'担当者
	'鈴木　麻季代
	'パラメータ
	'Cancel     , I ,       画面処理（FALSE：消去する、TRUE：消去しない）
	'履歴
	'           2001/08/20  新規作成
	'
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		Dim PushBtn As Short '----- 押下ボタン
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		If (RegistedFlg = enmRegistedFlg.enmRegistedFlg_Before) And (imtPtnNM.Text <> "") Then
			'画面遷移確認ダイアログを出力
			Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "製品商談")
			'押下ボタンの種別を判定
			If PushBtn <> MsgBoxResult.Ok Then '***** 「ＯＫ」以外の場合
				Cancel = CShort(True) '----- フォームアンロードキャンセル
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 処理終了
			End If
		End If
		
		Recordset = Nothing '----- レコードセットの開放（共用）
		
		'EXCLUDED: Me = Nothing '----- 画面の開放
		
		Err.Clear() '----- エラー値クリア
		
	End Sub

	'--------------------------------------
	'概要
	'製品商談パターンＴＢＬへのインサート処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO          , O ,   パターンテーブルの最大値
	'PtnLastUpdate  , I ,   最新更新日付
	'戻り値         , O ,   処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/8/24   新規作成
	'           2004/12/28  総額諸費税対応（Ver4.0）望月
	'--------------------------------------
	Private Function rgsBsnPtn(ByRef MAXNO As String, ByRef PtnLastUpdate As Date) As Short
		
		Dim SqlCommand As String = "" '----- ＳＱＬコマンド
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- 戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsBsnPtn = FAILURE '----- 戻り値
		
		'******************************
		'*     パターン番号の取得     *
		'******************************
		SqlCommand = "SELECT Max(gdsptn_no) as gdsptn_no FROM TTB_GDSPTNSTD"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録")
			Recordset.Close() '----- レコードセットクローズ
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsBsnPtn", "製品商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		'INSERT時のﾊﾟﾀｰﾝ番号を作成
		With Recordset
			If (.RecordCount = 0) Or (IsNull6(.Fields("gdsptn_no").Value) = True) Then
				MAXNO = 1 '***** "1"からスタート
			Else
				MAXNO = .Fields("gdsptn_no").Value + 1 '***** 最大値 + 1
			End If
			
			.Close() '----- レコードセットクローズ
		End With
		
		'********************************************
		'*     製品商談パターンＴＢＬインサート     *
		'********************************************
		SqlCommand = "SELECT * FROM TTB_GDSPTNSTD WHERE (gdsptn_no = " & MAXNO & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー処理
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録")
			Recordset.Close() '----- レコードセットクローズ
			Exit Function '----- 処理終了
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsBsnPtn", "製品商談パターンＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		With frmSH01
			
			Recordset.AddNew() '***** 製品商談パターンＴＢＬインサート開始
			
			Recordset.Fields("gdsptn_no").Value = CDec(MAXNO) '----- 01 製品商談パターン番号
			Recordset.Fields("gdsptn_nm").Value = Trim(imtPtnNM.Text) '----- 02 製品商談パターン名称
			If .drp(0).Text <> "" Then
                Recordset.Fields("cst_pic_cd").Value = .drp(0).Tag(.drp(0).SelectedIndex) '----- 03 担当者コード
			End If
			If .drp(1).Text <> "" Then
                Recordset.Fields("gds_typecd").Value = .drp(1).Tag(.drp(1).SelectedIndex) '----- 04 商品区分コード
			End If
			If .optNew.Value = True Then
				Recordset.Fields("gds_usedcd").Value = "0" '----- 05 新中区分コード（新車）
			Else
				Recordset.Fields("gds_usedcd").Value = "1" '----- 05 新中区分コード（中古）
			End If
			If SH08_Param.SH08_Param_CatlgCtgCd <> "" Then
				Recordset.Fields("gds_cat_ctgcd").Value = SH08_Param.SH08_Param_CatlgCtgCd '----- 06 カタログカテゴリコード
			End If
			If SH08_Param.SH08_Param_StoreCtgCd <> "" Then
				Recordset.Fields("gds_store_ctgcd").Value = SH08_Param.SH08_Param_StoreCtgCd '----- 07 自店カテゴリコード
			End If
			If .drp(2).Text <> "" Then
                Recordset.Fields("gds_make_cd").Value = .drp(2).Tag(.drp(2).SelectedIndex) '----- 08 メーカーコード
			End If
			If .cbo(0).Text <> "" Then
				Recordset.Fields("gds_gds_model").Value = .cbo(0).Text '----- 09 商品機種
			End If
			If .cbo(1).Text <> "" Then
				Recordset.Fields("gds_gds_type").Value = .cbo(1).Text '----- 10 商品タイプ
			End If
			If .cbo(2).Text <> "" Then
				Recordset.Fields("gds_gds_clr").Value = .cbo(2).Text '----- 11 商品カラー
			End If
			If .cbo(3).Text <> "" Then
				Recordset.Fields("gds_gds_year").Value = .cbo(3).Text '----- 12 年式
			End If
			If .txtCoMachinType.Text <> "" Then
				Recordset.Fields("gds_hm_model").Value = .txtCoMachinType.Text '----- 13 社内機種
			End If
			If .txtCoType.Text <> "" Then
				Recordset.Fields("gds_hm_type").Value = .txtCoType.Text '----- 14 社内タイプ
			End If
			If .txtHesNm.Text <> "" Then
				Recordset.Fields("gds_hm_hes").Value = .txtHesNm.Text '----- 15 ＨＥＳ名
			End If
            If .imNum(52).Text <> "" Then
                Recordset.Fields("gds_gds_ted").Value = .imNum(52).Value '----- 16 排気量
            End If
            If .imNum(0).Text <> "" Then
                Recordset.Fields("gds_payamt").Value = .imNum(0).Value '----- 17 支払金額合計
            End If
			'******< 2005/01/17 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
			''HUT4-0027対応
            If .imNum(11).Text <> "" Then
                Recordset.Fields("gds_salesprc").Value = .imNum(11).Value '----- 18 車両販売価格
            End If
			'******< 2005/01/17 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
			'******< 2004/12/28 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
			
            If .imNum(2).Text <> "" Then
                Recordset.Fields("gds_exps").Value = .imNum(12).Value '----- 19 諸費用合計
            End If
			'******< 2004/12/28 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(13).Text <> "" Then
                '******< 2023/09/14 KAWACHI-START (VER5.90 インボイス対応) >******
                '.imNum(3).Value = Tax_Change(ByVal6(.imNum(13).Value))
                '******< 2023/09/14 KAWACHI-END (VER5.90 インボイス対応) >******
                Recordset.Fields("gds_dsct").Value = .imNum(3).Value '----- 20 調整額
                .imNum(95).Value = .imNum(13).Value - .imNum(3).Value

                Recordset.Fields("tax_gds_dsct").Value = .imNum(95).Value
                .imNum(83).Value = .imNum(13).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
			'******< 2004/12/28 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
			
            If .imNum(84).Text <> "" Then
                Recordset.Fields("gds_tax").Value = .imNum(84).Value '----- 21 消費税額
            End If
			'******< 2004/12/28 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
			'******< 2005/01/31 MOCHIZUKI-START (故障対応 HIT4-0021) >******
			Recordset.Fields("used_prc").Value = .imNum(16).Value '----- 22 下取車価格
			.imNum(5).Value = .imNum(16).Value
			'******< 2005/01/31 MOCHIZUKI-E N D (故障対応 HIT4-0021) >******
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(75).Text <> "" Then
                If .chkTax.Value = 0 Then
                    '課税
                    .imNum(6).Value = Tax_Change(ByVal6(.imNum(75).Value))
                    .imNum(92).Value = .imNum(75).Value - .imNum(6).Value
                Else
                    '非課税
                    .imNum(6).Value = .imNum(75).Value
                    .imNum(92).Value = 0
                End If
                Recordset.Fields("tax_gds_mainprc").Value = .imNum(92).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(6).Text <> "" Then
                Recordset.Fields("gds_mainprc").Value = .imNum(6).Value '----- 23 車両本体価格
            End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(76).Text <> "" Then
                If .chkTax.Value = 0 Then
                    .imNum(7).Value = Tax_Change(ByVal6(.imNum(76).Value))
                    .imNum(93).Value = -(Abs6(.imNum(76).Value - .imNum(7).Value))
                Else
                    '非課税
                    .imNum(7).Value = .imNum(76).Value
                    .imNum(93).Value = 0
                End If
                Recordset.Fields("tax_gds_maindsct").Value = -(Abs6(.imNum(93).Value))
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(7).Text <> "" Then
                Recordset.Fields("gds_maindsct").Value = -(Abs6(NumChang(ByVal6(.imNum(7).Value)))) '----- 24 車両本体値引（マイナス固定）
            End If
            If .imNum(8).Text <> "" Then
                Recordset.Fields("gds_mainprc_notx").Value = .imNum(8).Value '----- 25 車両本体価格（非課税分）
            End If
            If .imNum(9).Text <> "" Then
                Recordset.Fields("gds_mainprc_tax").Value = .imNum(9).Value '----- 26 車両本体課税対象額
            End If
            If .imNum(33).Text <> "" Then
                Recordset.Fields("gds_auxsamt").Value = .imNum(33).Value '----- 27 付属品計
            End If
            If .imNum(34).Text <> "" Then
                Recordset.Fields("gds_auxsamt_tax").Value = .imNum(34).Value '----- 28 付属品計（課税）
            End If
            If .imNum(35).Text <> "" Then
                Recordset.Fields("gds_auxsamt_notx").Value = .imNum(35).Value '----- 29 付属品型（非課税）
            End If
            If .imNum(17).Text <> "" Then
                Recordset.Fields("gds_dps").Value = .imNum(17).Value '----- 30 頭金（現金）
            End If
            If .imNum(18).Text <> "" Then
                Recordset.Fields("gds_srp").Value = .imNum(18).Value '----- 31 残金（所要資金）
            End If
			
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(67).Text <> "" Then
                .imNum(25).Value = Tax_Change(ByVal6(.imNum(67).Value))
                .imNum(86).Value = .imNum(67).Value - .imNum(25).Value
                Recordset.Fields("tax_gds_expstx_rgt").Value = .imNum(86).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(25).Text <> "" Then
                Recordset.Fields("gds_expstx_rgt").Value = .imNum(25).Value '----- 32 登録諸費用Ａ（手続代行費用）
            End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(68).Text <> "" Then
                .imNum(26).Value = Tax_Change(ByVal6(.imNum(68).Value))
                .imNum(87).Value = .imNum(68).Value - .imNum(26).Value
                Recordset.Fields("tax_gds_expstx_used").Value = .imNum(87).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(26).Text <> "" Then
                Recordset.Fields("gds_expstx_used").Value = .imNum(26).Value '----- 33 登録諸費用Ａ（下取車書手続）
            End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(69).Text <> "" Then
                .imNum(28).Value = Tax_Change(ByVal6(.imNum(69).Value))
                .imNum(88).Value = .imNum(69).Value - .imNum(28).Value
                Recordset.Fields("tax_gds_expstx_dlv").Value = .imNum(88).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(28).Text <> "" Then
                Recordset.Fields("gds_expstx_dlv").Value = .imNum(28).Value '----- 34 登録諸費用Ａ（納車費用）
            End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(70).Text <> "" Then
                .imNum(27).Value = Tax_Change(ByVal6(.imNum(70).Value))
                .imNum(89).Value = .imNum(70).Value - .imNum(27).Value
                Recordset.Fields("tax_gds_expstx_crmrgt").Value = .imNum(89).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(27).Text <> "" Then
                Recordset.Fields("gds_expstx_crmrgt").Value = .imNum(27).Value '----- 35 登録諸費用Ａ（Ｇ防犯登録）
            End If
			If .imtxt(13).Text <> "" Then
				Recordset.Fields("gds_expstx_1nm").Value = .imtxt(13).Text '----- 36 登録諸費用Ａ１名称
			End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(71).Text <> "" Then
                .imNum(29).Value = Tax_Change(ByVal6(.imNum(71).Value))
                .imNum(90).Value = .imNum(71).Value - .imNum(29).Value
                Recordset.Fields("tax_gds_expstx_1amt").Value = .imNum(90).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(29).Text <> "" Then
                Recordset.Fields("gds_expstx_1amt").Value = .imNum(29).Value '----- 37 登録諸費用Ａ１金額
            End If
			If .imtxt(14).Text <> "" Then
				Recordset.Fields("gds_expstx_2nm").Value = .imtxt(14).Text '----- 38 登録諸費用Ａ２名称
			End If
			'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
            If .imNum(72).Text <> "" Then
                .imNum(30).Value = Tax_Change(ByVal6(.imNum(72).Value))
                .imNum(91).Value = .imNum(72).Value - .imNum(30).Value
                Recordset.Fields("tax_gds_expstx_2amt").Value = .imNum(91).Value
            End If
			'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
            If .imNum(30).Text <> "" Then
                Recordset.Fields("gds_expstx_2amt").Value = .imNum(30).Value '----- 39 登録諸費用Ａ２金額
            End If
            If .imNum(19).Text <> "" Then
                Recordset.Fields("gds_expsnotx_wgtx").Value = .imNum(19).Value '----- 40 登録諸費用Ｂ（重量税）
            End If
            If .imNum(20).Text <> "" Then
                Recordset.Fields("gds_expsnotx_cal").Value = .imNum(20).Value '----- 41 登録諸費用Ｂ（自賠責保険）
            End If
			If .drp(7).Text <> "" Then
                Recordset.Fields("caltype_cd").Value = .drp(7).Tag(.drp(7).SelectedIndex) '----- 42 保険区分コード
			End If
			If .drp(8).Text <> "" Then
                Recordset.Fields("gds_expsnotx_callmt").Value = .drp(8).Tag(.drp(8).SelectedIndex) '----- 43 登録諸費用Ｂ（自賠責保険_期間）
			End If
            If .imNum(21).Text <> "" Then
                Recordset.Fields("gds_expsnotx_opt").Value = .imNum(21).Value '----- 44 登録諸費用Ｂ（任意保険）
            End If
			If .imtxt(11).Text <> "" Then
				Recordset.Fields("gds_expsnotx_1nm").Value = .imtxt(11).Text '----- 45 登録諸費用Ｂ１名称
			End If
            If .imNum(22).Text <> "" Then
                Recordset.Fields("gds_expsnotx_1amt").Value = .imNum(22).Value '----- 46 登録諸費用Ｂ１金額
            End If
			If .imtxt(12).Text <> "" Then
				Recordset.Fields("gds_expsnotx_2nm").Value = .imtxt(12).Text '----- 47 登録諸費用Ｂ２名称
			End If
            If .imNum(23).Text <> "" Then
                Recordset.Fields("gds_expsnotx_2amt").Value = .imNum(23).Value '----- 48 登録諸費用Ｂ２金額
            End If
			Recordset.Fields("gds_moptype_cash").Value = .chkPay(0).Value '----- 49 支払方法（現金）区分コード
            If .imNum(42).Text <> "" Then
                Recordset.Fields("gds_mopamt_cash").Value = .imNum(42).Value '----- 50 支払方法（現金）金額
            End If
			Recordset.Fields("gds_moptype_crdt").Value = .chkPay(1).Value '----- 51 支払方法（クレジット）区分コード
            If .imNum(43).Text <> "" Then
                Recordset.Fields("gds_mopamt_crdt").Value = .imNum(43).Value '----- 52 支払方法（クレジット）金額
            End If
			Recordset.Fields("gds_moptype_oth").Value = .chkPay(2).Value '----- 53 支払方法（その他）区分コード
			If .imtxt(15).Text <> "" Then
				Recordset.Fields("gds_mopcont_oth").Value = .imtxt(15).Text '----- 54 支払方法（その他）内容
			End If
            If .imNum(44).Text <> "" Then
                Recordset.Fields("gds_mopamt_oth").Value = .imNum(44).Value '----- 55 支払方法（その他）金額
            End If
			If .drp(9).Text <> "" Then
                Recordset.Fields("gds_paycrdt_cocd").Value = .drp(9).Tag(.drp(9).SelectedIndex) '----- 56 支払＿カードクレジット会社コード
			End If
			If .drp(10).Text <> "" Then
				Recordset.Fields("gds_paycnt").Value = .drp(10).Text '----- 57 支払＿支払回数（月）
			End If
            If .imNum(46).Text <> "" Then
                Recordset.Fields("gds_payfee").Value = .imNum(46).Value '----- 58 支払＿分割手数料
            End If
            If .imNum(47).Text <> "" Then
                Recordset.Fields("gds_payfst_amt").Value = .imNum(47).Value '----- 59 支払＿初回金額
            End If
            If .imNum(48).Text <> "" Then
                Recordset.Fields("gds_payrst_amt").Value = .imNum(48).Value '----- 60 支払＿２回以降金額
            End If
            If .imNum(49).Text <> "" Then
                Recordset.Fields("gds_paycnt_rst").Value = .imNum(49).Value '----- 61 支払＿支払回数（２回以降）
            End If
            If .imNum(50).Text <> "" Then
                Recordset.Fields("gds_paybns").Value = .imNum(50).Value '----- 62 支払＿ボーナス金額
            End If
            If .imNum(51).Text <> "" Then
                Recordset.Fields("gds_paycnt_bns").Value = .imNum(51).Value '----- 63 支払＿支払回数（ボーナス）
            End If
			If .imtxt(10).Text <> "" Then
				Recordset.Fields("gds_memo").Value = .imtxt(10).Text '----- 64 メモ
			End If
			Recordset.Fields("last_update").Value = Format6(PtnLastUpdate, "YYYY/MM/DD hh:mm:ss") '----- 65 最終更新日時
            If .imNum(45).Text <> "" Then
                Recordset.Fields("cddt_rate").Value = .imNum(45).Value '----- 66 クレジット利率
            End If
			If .drp(11).Text <> "" Then
                Recordset.Fields("crdt_typecd").Value = .drp(11).Tag(.drp(11).SelectedIndex) '----- 67 利率区分
			End If
			'******< 2004/12/28 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            If .imNum(94).Text <> "" Then
                Recordset.Fields("tax_gds_salesprc").Value = .imNum(94).Value '----- 68 消費税（車両販売価格）
            End If
            If .imNum(85).Text <> "" Then
                Recordset.Fields("tax_gds_exps").Value = .imNum(85).Value '----- 69 消費税額(諸費用合計)
            End If
            If .imNum(95).Text <> "" Then
                Recordset.Fields("tax_gds_dsct").Value = .imNum(95).Value '----- 70 消費税額(調整額)
            End If
            If .imNum(92).Text <> "" Then
                Recordset.Fields("tax_gds_mainprc").Value = .imNum(92).Value '----- 71 消費税額(車両本体価格)
            End If
            If .imNum(93).Text <> "" Then
                Recordset.Fields("tax_gds_maindsct").Value = .imNum(93).Value '----- 72 消費税額(車両本体値引)
            End If
            If .imNum(96).Text <> "" Then
                Recordset.Fields("tax_gds_mainprc_tax").Value = .imNum(96).Value '----- 73 消費税額(車両本体課税対象額)
            End If
            If .imNum(97).Text <> "" Then
                Recordset.Fields("tax_gds_auxsamt_tax").Value = .imNum(97).Value '----- 74 消費税額(付属品計(課税))
            End If
            If .imNum(86).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_rgt").Value = .imNum(86).Value '----- 75 消費税額(登録諸費用Ａ(手続代行費用)
            End If
            If .imNum(87).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_used").Value = .imNum(87).Value '----- 76 消費税額(登録諸費用Ａ(下取車諸手続)
            End If
            If .imNum(88).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_dlv").Value = .imNum(88).Value '----- 77 消費税額(登録諸費用Ａ(納車費用))
            End If
            If .imNum(89).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_crmrgt").Value = .imNum(89).Value '----- 78 消費税額(登録諸費用Ａ(Ｇ防犯登録)
            End If
            If .imNum(90).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_1amt").Value = .imNum(90).Value '----- 79 消費税額(登録諸費用Ａ１金額)
            End If
            If .imNum(91).Text <> "" Then
                Recordset.Fields("tax_gds_expstx_2amt").Value = .imNum(91).Value '----- 79 消費税額(登録諸費用Ａ２金額)
            End If
			If .chkTax.Value = 0 Then
				Recordset.Fields("gds_tax_typecd").Value = 0 '----- 80 課税非課税区分コード（製品）
			Else
				Recordset.Fields("gds_tax_typecd").Value = -1
			End If
			'******< 2004/12/28 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
			
			Recordset.Update() '***** 製品商談パターンＴＢＬインサート終了
			
			'エラートラップ
			If Err.Number = Lock_Fault Then
				Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "商談パターンの登録")
				Recordset.Close() '----- レコードセットクローズ
				Return WARNING '----- 戻り値設定
				'----- 処理終了
			ElseIf Err.Number <> 0 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsBsnPtn", "製品商談パターンＴＢＬインサートエラー 戻り値=" & CStr(Err.Number), Err.Description)
				Recordset.Close() '----- レコードセットクローズ
				Call setFormLock() '----- 画面の抑止
				Exit Function '----- 処理終了
			End If
			
			Recordset.Close() '----- レコードセットクローズ
			
		End With
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'製品商談パターン明細ＴＢＬへのインサート処理
	'担当者
	'鈴木
	'ﾊﾟﾗﾒｰﾀ
	'MAXNO          , I ,   ﾊﾟﾀｰﾝテーブルの最大値
	'PtnLastUpdate  , I ,   最終更新日時
	'戻り値         , O ,   処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/8/24   新規作成
	'           2004/12/28  総額諸費税対応（Ver4.0）望月
	'--------------------------------------
	Private Function rgsBsnPtnD(ByRef MAXNO As String, ByRef PtnLastUpdate As Date) As Short
		
		Dim Ret As Short '----- 処理結果返り値
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim i As Short '----- カウンタ

		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsBsnPtnD = FAILURE '----- 戻り値

		'**********************************************************
		'*     レコードセット接続（作業用ＤＢ／システムＤＢ）     *
		'**********************************************************
		'システムDB用レコードセット作成
		SqlCommand = "SELECT * FROM DTB_GDSPTNDTL WHERE (estptn_no = " & MAXNO & ")"
		
		'レコードセットオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If Ret = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "登録") '----- メッセージ出力（エラー）
			Exit Function '----- 処理終了
			
		ElseIf Ret = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsBsnPtnD", "製品商談パターン明細ＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止（エラー）
			Exit Function '----- 処理終了
			
		End If
		
		'******< 2004/12/28 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
		'************************************************
		'*     製品商談パターン明細ＴＢＬインサート     *
		'************************************************
		With frmSH01.grdMeisai
			For i = 1 To 20
                If .TextMatrix(i, 0) <> vbNullString Or .TextMatrix(i, 1) <> vbNullString Or .TextMatrix(i, 2) <> vbNullString Or .TextMatrix(i, 3) <> vbNullString Or .TextMatrix(i, 4) <> vbNullString Or .TextMatrix(i, 5) <> vbNullString Or .TextMatrix(i, 6) <> vbNullString Or .TextMatrix(i, 7) <> vbNullString Or .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, 8) = VSFlex7.CellCheckedSettings.flexChecked Then '***** 入力が有る場合

                    Recordset.AddNew() '***** レコード追加
                    Recordset.Fields("estptn_no").Value = CDec(MAXNO) '----- 01 パターン番号
                    If .TextMatrix(i, 0) <> vbNullString Then
                        Recordset.Fields("auxs_nm").Value = .TextMatrix(i, 0) '----- 02 付属品名
                    End If
                    If .TextMatrix(i, 3) <> vbNullString Then
                        Recordset.Fields("auxs_amt").Value = CDec(.TextMatrix(i, 3)) '----- 03 付属品金額（税抜）
                    End If
                    If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, 8) = VSFlex7.CellCheckedSettings.flexUnchecked Then '***** 課税の場合
                        Recordset.Fields("tax_typecd").Value = 0 '----- 04 非課税区分：課税
                    ElseIf .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, 8) = VSFlex7.CellCheckedSettings.flexChecked Then '***** 非課税の場合
                        Recordset.Fields("tax_typecd").Value = -1 '----- 04 非課税区分：非課税
                    End If
                    Recordset.Fields("dsp_num").Value = i '----- 05 表示順番
                    Recordset.Fields("last_update").Value = Format6(PtnLastUpdate, "YYYY/MM/DD hh:mm:ss") '----- 06 最終更新日時

                    If .TextMatrix(i, 1) <> vbNullString Then
                        Recordset.Fields("parts_no").Value = .TextMatrix(i, 1) '----- 07 部品番号
                    End If
                    If .TextMatrix(i, 4) <> vbNullString Then
                        Recordset.Fields("cnt").Value = CDec(.TextMatrix(i, 4)) '----- 08 数量
                    End If
                    If .TextMatrix(i, 5) <> vbNullString Then
                        Recordset.Fields("lhour").Value = CDec(.TextMatrix(i, 5)) '----- 09 工数
                    End If
                    If .TextMatrix(i, 11) <> vbNullString Then
                        Recordset.Fields("lcharge").Value = CDec(.TextMatrix(i, 11)) '----- 10 工賃(税抜)
                    End If
                    If .TextMatrix(i, 9) <> vbNullString Then
                        Recordset.Fields("tax_auxs_amt").Value = CDec(.TextMatrix(i, 9)) '----- 11 付属品（消費税）
                    End If
                    If .TextMatrix(i, 10) <> vbNullString Then
                        Recordset.Fields("tax_lcharge").Value = CDec(.TextMatrix(i, 10)) '----- 12 工賃（消費税）
                    End If
                    Recordset.Update() '***** レコード確定
                End If
			Next
		End With
		'******< 2004/12/28 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
		
		If Err.Number <> 0 Then '***** エラー時
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MeID, "rgsBsnPtnD", "製品商談パターン明細ＴＢＬインサートエラー 戻り値=" & CStr(Err.Number), Err.Description) '----- メッセージ出力（エラー）
			Recordset.Close() '----- レコードセットクローズ（システム）
			Call setFormLock() '----- 画面の抑止（エラー）
			Exit Function '----- 処理終了
		End If

		Recordset.Close() '----- レコードセットクローズ（システム）
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'フォームロック設定処理
	'システムエラー発生時の画面抑止を行う
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/10/17  新規作成
	'--------------------------------------
	Private Sub setFormLock()
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With Me
			
			'***** 画面項目の抑止
			.imtPtnNM.Enabled = False '----- パターン名
			
			'***** ボタン類の抑止
			.cmdHrdCpy.Enabled = False '----- ハードコピーボタン
			.cmdRegist.Enabled = False '----- パターン登録ボタン
			
		End With
		
		RegistedFlg = enmRegistedFlg.enmRegistedFlg_Error '----- 登録フラグ（登録エラー）
		
	End Sub
	
	'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	'--------------------------------------
	'概要
	'税込、税抜算出関数
	'担当者
	'望月
	'ﾊﾟﾗﾒｰﾀ
	'引数名     I/O             コメント
	'index       I              パラメータ
	'            I                  0:税込計算　＊端数切捨て
	'                               1:税抜計算　＊端数切上げ
	'履歴
	'           2004/12/17          新規作成
	'--------------------------------------
	Private Function Tax_Change(ByRef Tax As Decimal) As Decimal
		
		On Error Resume Next
		Err.Clear()
		
		Dim CurTax As Decimal = 1 + (m_csm_tax / 100)

		Tax_Change = NumChang(Tax / CurTax)
		Return NumChang(Int(Abs6(Tax_Change) * -1) * (Math.Sign(Tax_Change) * -1))
		
	End Function
	
	'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******

End Class
