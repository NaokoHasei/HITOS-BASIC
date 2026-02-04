' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSH02

	'定数宣言
	Private Const MyFormId As String = "SH02"
	'----- 画面ＩＤ
	
	'関数戻り値
	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	Private Const WARNING As Short = 2
	'----- 関数戻り値：警告
	
	'変数宣言
	Private wkBsnCd As String = "" '----- 引継用：ご商談番号
	
	'DB関係変数宣言
	Private m_Recordset As ADODB.RecordSet '----- レコードセット
	Private com_Recordset As ADODB.RecordSet '----- レコードセット（共用）
	
	Private FormLoadFlg As frmSH02.enmFormLoadFlg '----- フォームロードフラグ
	Friend Enum enmFormLoadFlg
		'***** フォームロードフラグ内容（列挙型）
		enmFormLoadFlg_SUCCESS = 1 '----- フォームロード成功
		enmFormLoadFlg_FAILURE = 2 '----- フォームロード失敗
	End Enum

	Private SH02_Param As frmSH02.SH02_ParamType '----- パラメータ格納領域
	Friend Structure SH02_ParamType
	
		'***** パラメータ構造体
		Public SH02_Param_FrmID As String '----- 画面ＩＤ
		Public SH02_Param_Gdscd As String '----- 商品コード
		Public SH02_Param_cstcd As String '----- お客様コード
		Public SH02_Param_CstKn As String '----- お客様名フリガナ
		Public SH02_Param_StatCd As String '----- 商談ステータス
		Public SH02_Param_RegistFlg As frmSH02.enmRegistFlg '----- レジストフラグ
	End Structure
	
	Friend Enum enmRegistFlg
		'***** レジストフラグ内容（列挙型）
		enmRegistFlg_REGISTED = 1 '----- レジスト済
		enmRegistFlg_UNREGIST = 2 '----- レジスト未
	End Enum

    '--------------------------------------
    '概要
    'パラメータ引継関数
    '他画面よりパラメータを引き継ぐ
    'お客様コードが"99999999999"だった場合は、お客様情報関連の
    'コントロールを非活性に設定する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'frmID      , I ,       画面ＩＤ
    'GdsCd      , I ,       商品コード　　　（省略可能）
    'CstCd      , I ,       お客様コード　　（省略可能）
    'CstKn      , I ,       お客様名フリガナ（省略可能）
    'StatCd     , I ,       商談ステータス　（省略可能）
    'RegistFlg  , I ,       レジストフラグ　（省略可能）（1：レジスト済、2：レジスト未）
    '履歴
    '           2001/8/24   新規作成
    '--------------------------------------
	Public Sub SH02_SetParam(ByRef FrmID As String, Optional ByRef Gdscd As String = "", Optional ByRef cstcd As String = "", Optional ByRef CstKn As String = "", Optional ByRef StatCd As String = "", Optional ByRef RegistFlg As Short = 1)
		
		Dim PushBtn As Short '----- 戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With SH02_Param '***** 引継パラメータ退避
			.SH02_Param_FrmID = FrmID '----- 画面ＩＤ
			.SH02_Param_Gdscd = Gdscd '----- 商品コード
			.SH02_Param_cstcd = cstcd '----- お客様コード
			.SH02_Param_CstKn = CstKn '----- お客様名フリガナ
			.SH02_Param_StatCd = StatCd '----- 商談コード
			If RegistFlg = 1 Then
				.SH02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_REGISTED '----- レジストフラグ（レジスト済）
			Else
				.SH02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_UNREGIST '----- レジストフラグ（レジスト未）
			End If
		End With

        Load6(Me) '----- 画面のロード

        If FormLoadFlg <> enmFormLoadFlg.enmFormLoadFlg_SUCCESS Then '***** フォームロード失敗時
            Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, PushBtn, "製品商談検索") '----- メッセージ表示
            frmSH01.Enabled = True '----- 製品商談画面の抑止解除
            'EXCLUDED: Me = Nothing '----- 画面の開放
            Exit Sub '----- 処理終了
        End If

        ' $TODO: StackOverflow発生箇所:SH02
        Me.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）
		
	End Sub

	'--------------------------------------
	'概要
	'選択ボタンクリック処理
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/20  新規作成
	'--------------------------------------
	Private Sub btnChoice_Click() Handles btnChoice.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'上書確認MSG
		Call ZZ00_com.com_showMessage("K000Q05", Me.hWnd, PushBtn)
		
		Select Case PushBtn
			Case MsgBoxResult.Yes '***** はいボタン押下時
				grdKekka.Col = 0
				wkBsnCd = grdKekka.Text '----- ご商談番号を引き継ぐ
				
			Case MsgBoxResult.No '***** いいえボタン押下時
				wkBsnCd = "" '----- ご商談番号を引き継がない
				
			Case MsgBoxResult.Cancel '***** キャンセルボタン押下時
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 画面遷移を行わない
		End Select
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'閉じるボタンクリック
	'フォームをアンロードする
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/24   新規作成
	'--------------------------------------
	Private Sub btnClose_Click() Handles btnClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'削除関数呼出処理
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/22  新規作成
	'           2005/01/28  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Sub cntDataDel()
		
		Dim SysDate As Date '----- システム日付
		Dim bsnNo As String = "" '----- ご商談番号
		Dim UpdDate As String = "" '----- 最終更新日時
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Upd_Flg As Short '----- 更新日時チェック結果
		Dim sCode As String = ""
		Dim SqlString As String = ""
		Dim nRtn As Short
		Dim wk_kisyu As String = ""
		Dim wk_type As String = ""
		Dim wk_color As String = ""
		Dim wk_year As String = ""
		Dim wk_cstcd As String = ""
		Dim nPushBtn As Short
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		'グリッドのパラメータ取得
		With grdKekka
			.Col = 0
			bsnNo = .Text '----- ご商談番号
			.Col = 12
			UpdDate = Format6(.Text, "YYYY/MM/DD hh:mm:ss") '----- 最終更新日時
		End With
		
		'最終更新日時チェック
		If chkUpdDate(bsnNo, UpdDate, Upd_Flg) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			Exit Sub '----- 処理終了
		End If
		
		'他端末から商談TBLに更新があった場合、更新処理は行わない
		If Upd_Flg = FAILURE Then '***** 他端末更新エラー時
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
			Exit Sub '----- 処理終了
		End If
		
		'キャンセル履歴作成用情報取得
		SqlString = "SELECT * FROM TTB_BSNSTD WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"
		
		nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlString, vbNullString, com_Recordset)
		
		Select Case nRtn
			Case 0
				'対象レコード有り
				With com_Recordset
					If IsNull6(.Fields("cst_cd").Value) = False Then
						wk_cstcd = .Fields("cst_cd").Value
					End If
					If IsNull6(.Fields("gds_gds_model").Value) = False Then
						wk_kisyu = .Fields("gds_gds_model").Value
					End If
					If IsNull6(.Fields("gds_gds_type").Value) = False Then
						wk_type = .Fields("gds_gds_type").Value
					End If
					If IsNull6(.Fields("gds_gds_clr").Value) = False Then
						wk_color = .Fields("gds_gds_clr").Value
					End If
					If IsNull6(.Fields("gds_gds_year").Value) = False Then
						wk_year = .Fields("gds_gds_year").Value
					End If
					.Close()
				End With
				
			Case 1
				'対象レコード無し
                Call ZZ00_com.com_showMessage("K000W02", frmSH01.hWnd, nPushBtn, MyFormId, "cntDataDel", "製品商談ＴＢＬ参照エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
				Call setFormLock() '----- 画面の抑止（エラー）
				Exit Sub '----- 処理終了
				
			Case 2
				'ロックエラー
				Call ZZ00_com.com_showMessage("K000E12", frmSH01.hWnd, nPushBtn)
				Exit Sub '----- 処理終了
				
			Case 3
				'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", frmSH01.hWnd, nPushBtn, MyFormId, "cntDataDel", "製品商談ＴＢＬ参照エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
				Call setFormLock() '----- 画面の抑止（エラー）
				Exit Sub '----- 処理終了
				
		End Select

		'********************************
		'*     トランザクション開始     *
		'********************************
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		SysDate = Format6(Now, "YYYY/MM/DD hh:mm:ss") '----- システム日時取得
		
		'製品商談ＴＢＬ論理削除
		If delBsn(SysDate, bsnNo) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Sub '----- 処理終了
		End If
		
		'製品商談明細ＴＢＬ論理削除
		If delBsnD(SysDate, bsnNo) = FAILURE Then '***** エラー時
			'レコードセットオープンエラー時は呼び先でメッセージを表示する
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Sub '----- 処理終了
		End If

		'********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		If wk_cstcd <> "99999999999" Then '***** 上様以外
			'接触履歴ＴＢＬ追加（キャンセル履歴）
			'接触内容を作成
			If Trim(wk_kisyu) <> "" Then
				sCode = sCode & Trim(wk_kisyu) & " " '----- 希望車の機種を連結
			End If
			If Trim(wk_type) <> "" Then
				sCode = sCode & Trim(wk_type) & " " '----- 希望車のタイプを連結
			End If
			If Trim(wk_color) <> "" Then
				sCode = sCode & Trim(wk_color) & " " '----- 希望車のカラーを連結
			End If
			If Trim(wk_year) <> "" Then
				sCode = sCode & Trim(wk_year) & " " '----- 希望車の年式を連結
			End If
			sCode = RTrim(sCode) '----- 最後のスペースをカット
			sCode = Replace(sCode, "'", "") '----- シングルクォート対応
			
			'接触履歴TBLを追加
			nRtn = rgsCntHst(G_SysDb, com_Recordset, wk_cstcd, CDate6(SysDate), sCode, bsnNo, "13", CDate6(SysDate))
			
			Select Case nRtn
				Case FAILURE
					'その他エラー
					'実行待ち画面は呼び先で開放
					'メッセージ　は呼び先で表示
					G_SysDb.RollbackTrans() '----- ロールバック
					Exit Sub '----- 処理終了
					
				Case WARNING
					'ロックエラー
					'実行待ち画面は呼び先で開放
					'メッセージ　は呼び先で表示
					G_SysDb.RollbackTrans() '----- ロールバック
					Exit Sub '----- 処理終了
					
			End Select
		End If
		'********<< 2005/01/28 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		G_SysDb.CommitTrans() '----- コミット
		'********************************
		'*     トランザクション終了     *
		'********************************
		grdKekka.Redraw = VSFlex7.RedrawSettings.flexRDNone '----- 画面表示の停止
		grdKekka.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone '-----　横スクロールバーを表示させないため
		m_Recordset.Requery() '----- レコードセットの再接続
        'modified yukuta start
        'grdKekka.DataSource = m_Recordset
        grdKekka.BeginUpdate()
        Call ZZ00_com.SetGridManyData(grdKekka, m_Recordset)
        grdKekka.EndUpdate()
        'modified yukuta end
        lblDataCnt.Caption = Format6(m_Recordset.RecordCount, "##,###,##0") '----- データ件数の表示
		DoEvents6()
		Call setTDBG() '----- グリッドのデフォルト設定
		
		If m_Recordset.RecordCount = 0 Then '***** グリッドががゼロ件の場合
			btnChoice.Enabled = False '----- 選択ボタンを非活性
			btnDelete.Enabled = False '----- 削除ボタンを非活性
			
		Else
			btnChoice.Enabled = True '----- 選択ボタンを活性化
			btnDelete.Enabled = True '----- 削除ボタンを活性化

            'modified yukuta start
            '先頭行へ移動
            grdKekka.Row = 1
            grdKekka.Col = 0
            'modified yukuta end
        End If
		
		grdKekka.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth '-----　スクロールバー抑止の解除
		
	End Sub

	'--------------------------------------
	'概要
	'削除ボタンクリック
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/24   新規作成
	'--------------------------------------
	Private Sub btnDelete_Click() Handles btnDelete.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'ステータスのチェック
		grdKekka.Col = 11
		If grdKekka.Text <> "見積" Then '***** 見積以外の場合
			Call ZZ00_com.com_showMessage("SH02E69", Me.hWnd, PushBtn) '----- エラーメッセージ
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		'削除確認MSG
		Call ZZ00_com.com_showMessage("SH02Q08", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Ok Then '***** 「OK」以外の場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		Call cntDataDel() '***** 削除処理関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'車両履歴ＴＢＬ論理削除処理
	'車両履歴ＴＢＬから該当のデータを論理削除する
	'担当者
	'高沢
	'ﾊﾟﾗﾒｰﾀ
	'SysDate    , I ,       最終更新日時
	'bsnNo      , I ,       ご商談番号
	'戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
	'履歴
	'           2001/08/20  新規作成
	'--------------------------------------
	Private Function delCarHst(ByRef SysDate As Date, ByRef bsnNo As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim nRtn As Short '----- 関数戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		delCarHst = FAILURE '----- 戻り値
		
		'SQL作成
		SqlCommand = "UPDATE HTB_GDSHST " & "SET    del_flg = -1, last_update = #" & Format6(SysDate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"
		
		'レコードセットのオープン
		nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)
		
		'戻り値判定
		If nRtn = 2 Then
			'ロックエラー
			Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, nRtn, "削除")
			com_Recordset.Close() '----- レコードセットクローズ（共用）
			Exit Function '----- 処理終了
		ElseIf nRtn = 3 Then
			'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, nRtn, MyFormId, "delCarHst", "車両履歴ＴＢＬ論理削除エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
			Call setFormLock() '----- 画面の抑止
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値
		
	End Function

	'--------------------------------------
	'概要
	'ハードコピーボタンクリック
	'ハードコピーを行う
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/30   新規作成
	'--------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'検索ボタンクリック
	'製品商談の検索を行う
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/8/30   新規作成
	'--------------------------------------
	Private Sub btnSerch_Click() Handles btnSerch.Click
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim CarDiv As String = "" '----- 新中区分
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim nRtn As Short '----- 関数戻り値
        'modified yukuta
        Dim strWork As String

		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		'入力チェック
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding("")...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboModel.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E03", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboModel.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If
		
		'商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding("")...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboType.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E04", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboType.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If
		
		'商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding("")...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboColor.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E05", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboColor.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding("")...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboYear.Text) > 8 Then '***** ８バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E06", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboYear.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If
		
		'SQL作成
		SqlCommand = "SELECT TTB_BSNSTD.bsn_cd,        " & "MTB_PICNM.pic_nm,         " & "TTB_CSTSTD.cst_fstname1 + IIF(IsNull(TTB_CSTSTD.cst_lstname1), '', '　' + TTB_CSTSTD.cst_lstname1) AS CstName, " & "TTB_BSNSTD.gds_estdate,   " & "TTB_BSNSTD.gds_estlmt,    " & "MTB_GDSTYPE.gds_grpnm,    " & "IIF(TTB_BSNSTD.gds_usedcd = '0', '新車', '中古車') AS usedcd, " & "TTB_BSNSTD.gds_gds_model, " & "TTB_BSNSTD.gds_gds_type,  " & "TTB_BSNSTD.gds_gds_clr,   " & "TTB_BSNSTD.gds_gds_year,  " & "IIF(TTB_BSNSTD.bsn_statcd = '10', '見積', " & "IIF(TTB_BSNSTD.bsn_statcd = '11', '成約', " & "IIF(TTB_BSNSTD.bsn_statcd = '12', '売上', ''))) AS statcd, " & "TTB_BSNSTD.last_update, " & "TTB_BSNSTD.gds_totaldate " & "FROM ((TTB_BSNSTD LEFT JOIN MTB_PICNM   ON TTB_BSNSTD.pic_cd     = MTB_PICNM.pic_cd)      " & "LEFT JOIN TTB_CSTSTD  ON TTB_BSNSTD.cst_cd     = TTB_CSTSTD.cst_cd)     " & "LEFT JOIN MTB_GDSTYPE ON TTB_BSNSTD.gds_typecd = MTB_GDSTYPE.gds_grpcd  " & "WHERE (TTB_BSNSTD.del_flg = 0) "
		
		'********************
		'*     条件作成     *
		'********************
		'【ご商談番号】
		With imTxtBsnNo
			If Trim(.Text) <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.bsn_cd =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.bsn_cd LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【商談ステータス】
		With cboBsnSte
			If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_BSNSTD.bsn_statcd = " & ZZ00_com.com_convSQL(.Tag(.SelectedIndex)) & ") "
			End If
		End With
		
		'商談ステータスにより検索対象項目を選択する
        Select Case cboBsnSte.SelectedIndex
            Case -1, 0 '指定なし
                '【ご商談日】
                If Not imdatBsnDayFrom.Value Is Nothing And Not imdatBsnDayTo.Value Is Nothing Then
                    '両方有り
                    SqlCommand = SqlCommand & " AND ((TTB_BSNSTD.gds_estdate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_agrdate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_selldate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#)) "
                ElseIf Not imdatBsnDayFrom.Value Is Nothing Then
                    'fromのみ
                    SqlCommand = SqlCommand & " AND ((TTB_BSNSTD.gds_estdate >= #" & imdatBsnDayFrom.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_agrdate >= #" & imdatBsnDayFrom.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_selldate >= #" & imdatBsnDayFrom.Text & "#)) "
                ElseIf Not imdatBsnDayTo.Value Is Nothing Then
                    'toのみ
                    SqlCommand = SqlCommand & " AND ((TTB_BSNSTD.gds_estdate <= #" & imdatBsnDayTo.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_agrdate <= #" & imdatBsnDayTo.Text & "#) "
                    SqlCommand = SqlCommand & " OR (TTB_BSNSTD.gds_selldate <= #" & imdatBsnDayTo.Text & "#)) "
                End If
            Case 1 '見積指定
                '【ご商談日】
                If Not imdatBsnDayFrom.Value Is Nothing And Not imdatBsnDayTo.Value Is Nothing Then
                    '両方有り
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estdate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#) "
                ElseIf Not imdatBsnDayFrom.Value Is Nothing Then
                    'fromのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estdate >= #" & imdatBsnDayFrom.Text & "#) "
                ElseIf Not imdatBsnDayTo.Value Is Nothing Then
                    'toのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estdate <= #" & imdatBsnDayTo.Text & "#) "
                End If
            Case 2 '成約指定
                '【成約日】
                If Not imdatBsnDayFrom.Value Is Nothing And Not imdatBsnDayTo.Value Is Nothing Then
                    '両方有り
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_agrdate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#) "
                ElseIf Not imdatBsnDayFrom.Value Is Nothing Then
                    'fromのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_agrdate >= #" & imdatBsnDayFrom.Text & "#) "
                ElseIf Not imdatBsnDayTo.Value Is Nothing Then
                    'toのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_agrdate <= #" & imdatBsnDayTo.Text & "#) "
                End If
            Case 3 '売上指定
                '【売上日】
                If Not imdatBsnDayFrom.Value Is Nothing And Not imdatBsnDayTo.Value Is Nothing Then
                    '両方有り
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_selldate BETWEEN #" & imdatBsnDayFrom.Text & "# AND #" & imdatBsnDayTo.Text & "#) "
                ElseIf Not imdatBsnDayFrom.Value Is Nothing Then
                    'fromのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_selldate >= #" & imdatBsnDayFrom.Text & "#) "
                ElseIf Not imdatBsnDayTo.Value Is Nothing Then
                    'toのみ
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_selldate <= #" & imdatBsnDayTo.Text & "#) "
                End If
        End Select
		
		'【見積有効期限】
        If Not imdatEstLmtFrom.Value Is Nothing And Not imdatEstLmtTo.Value Is Nothing Then
            '両方有り
            SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estlmt BETWEEN #" & imdatEstLmtFrom.Text & "# AND #" & imdatEstLmtTo.Text & "#) "
        ElseIf Not imdatEstLmtFrom.Value Is Nothing Then
            'fromのみ
            SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estlmt >= #" & imdatEstLmtFrom.Text & "#) "
        ElseIf Not imdatEstLmtTo.Value Is Nothing Then
            'toのみ
            SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_estlmt <= #" & imdatEstLmtTo.Text & "#) "
        End If
		
		'【お客様情報】
		If chkUesama.Value = 1 Then
			'【お客様コード（上様）】
			SqlCommand &= " AND (TTB_BSNSTD.cst_cd = '99999999999') "
		Else
			'【お客様コード】
			With imTxtCstCd
				If Trim(.Text) <> "" Then
					If InStr(.Text, "*") = 0 Then
						'直値検索
						SqlCommand = SqlCommand & " AND (TTB_BSNSTD.cst_cd =    " & ZZ00_com.com_convSQL(.Text) & ") "
					Else
						'曖昧検索
						SqlCommand = SqlCommand & " AND (TTB_BSNSTD.cst_cd LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
					End If
				End If
			End With
			
			'【お客様名】
			With imtxtCstNM
				If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        '直値検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 + IIF(TTB_CSTSTD.cst_lstname1 IS NULL,'','　' + TTB_CSTSTD.cst_lstname1) =    " & ZZ00_com.com_convSQL(.Text) & ") "
                        'アスタリスクを前後に付加
                        strWork = "*" & .Text & "*"
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 LIKE " & ZZ00_com.com_convSQL(strWork) & ") "
                    Else
                        '曖昧検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 + IIF(TTB_CSTSTD.cst_lstname1 IS NULL,'','　' + TTB_CSTSTD.cst_lstname1) LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                        'modified yukuta end 
                    End If
                End If
            End With

			'【お客様名フリガナ】
			With imtxtCstNMKana
				If Trim(.Text) <> "" Then
					If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        '直値検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 + IIF(TTB_CSTSTD.cst_lstname2 IS NULL,'','　' + TTB_CSTSTD.cst_lstname2) =    " & ZZ00_com.com_convSQL(.Text) & ") "
                        'アスタリスクを前後に付加
                        strWork = "*" & .Text & "*"
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 LIKE " & ZZ00_com.com_convSQL(strWork) & ") "
                    Else
                        '曖昧検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 + IIF(TTB_CSTSTD.cst_lstname2 IS NULL,'',' ' + TTB_CSTSTD.cst_lstname2) LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                        'modified yukuta end 
                    End If
				End If
			End With
		End If
		
		'【担当者】
		With cboTantou
			If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_BSNSTD.pic_cd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With
		
		'【商品区分】
		With cboGdsType
			If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_typecd = " & .Tag(.SelectedIndex) & ") "
			End If
		End With
		
		'【新中区分】
		If Car(2).Value = False Then
			If Car(0).Value = True Then
				CarDiv = "0"
			Else
				CarDiv = "1"
			End If
			SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_usedcd = " & ZZ00_com.com_convSQL(CarDiv) & ") "
		End If
		
		'【機種】
		With cboModel
			If Trim(.Text) <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_model =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_model LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【タイプ】
		With cboType
			If Trim(.Text) <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_type =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_type LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【カラー】
		With cboColor
			If Trim(.Text) <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_clr =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_clr LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With
		
		'【年式】
		With cboYear
			If Trim(.Text) <> "" Then
				If InStr(.Text, "*") = 0 Then
					'直値検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_year =    " & ZZ00_com.com_convSQL(.Text) & ") "
				Else
					'曖昧検索
					SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_year LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
				End If
			End If
		End With

        ' 2016/11/21 START
        '【ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD】
        With imtxtFrmHed
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_frmhed =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_frmhed LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【ﾌﾚｰﾑﾅﾝﾊﾞｰ】
        With imtxtFrmNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_frmno =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_frmno LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【地区】
        With cboRgtArea
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_rgtarea = " & ZZ00_com.com_convSQL(.Text) & ") "
            End If
        End With

        '【かな】
        With imtxtRgtKana
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    'アスタリスクを前後に付加
                    strWork = "*" & .Text & "*"
                Else
                    '曖昧検索
                    strWork = .Text
                End If
                ' 2016/12/13 START
                SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_rgtkana LIKE " & ZZ00_com.com_convSQL(strWork) & ") "
                ' 2016/12/13 END
            End If
        End With

        '【番号】
        With imtxtRgtNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_rgtno =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_BSNSTD.gds_gds_rgtno LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With
        ' 2016/11/21 END

        '【商談ステータス（レジストフラグによる）】
        If SH02_Param.SH02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_UNREGIST Then '***** レジスト未の場合
            SqlCommand &= " AND (TTB_BSNSTD.bsn_statcd = '10') " '----- 見積のみ対象
        End If

        '【表示順番設定】
        SqlCommand &= "ORDER BY bsn_cd DESC"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "bsn_cd", m_Recordset)

        '戻り値の判定
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "検索")
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "cmdSerch_Click", "製品商談ＴＢＬオープンエラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        End If

        'データ件数の取得
        lblDataCnt.Caption = Format6(m_Recordset.RecordCount, "##,###,##0") '----- データ件数の表示

        '取得データ０件
        If m_Recordset.RecordCount = 0 Then '***** グリッドががゼロ件の場合
            ' 2014/01/30 Ver5.00 速度改善 Start
            grdKekka.BeginUpdate()
            grdKekka.DataSource = Nothing '----データソースの切断
            Call ZZ00_com.com_initFlexGrid(grdKekka, 14, 1, 0, 1) '----グリッドの初期設定表示
            Call setTDBG() '----- グリッドのデフォルト設定
            Call ZZ00_com.com_showMessage("K000I04", Me.hWnd, PushBtn)
            btnChoice.Enabled = False '----- 選択ボタンを非活性
            btnDelete.Enabled = False '----- 削除ボタンを非活性
            grdKekka.EndUpdate()
            ' 2014/01/30 Ver5.00 速度改善 End

        Else
            m_Recordset.MoveFirst() '-----　カレントレコードを先頭にする
            grdKekka.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone '-----　横スクロールバーを表示させないため
            '     　一時的にスクロールバーを抑止する
            ' MODIFIED NINOMIIYA
            ' 2014/01/30 Ver5.00 速度改善 Start
            'grdKekka.DataSource = m_Recordset
            grdKekka.BeginUpdate()
            Call ZZ00_com.SetGridManyData(grdKekka, m_Recordset)
            'Call ZZ00_com.SetGridVB6VSFlex(grdKekka, m_Recordset) '----- グリッドの再接続
            Call setTDBG() '----- グリッドのデフォルト設定
            grdKekka.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth '-----　スクロールバー抑止の解除
            btnChoice.Enabled = True '----- 選択ボタンを活性化
            btnDelete.Enabled = True '----- 削除ボタンを活性化
            grdKekka.Row = 1 '----- 先頭行を選択
            grdKekka.ShowCell(1, 0) '----- 先頭行から表示
            grdKekka.EndUpdate()
            ' 2014/01/30 Ver5.00 速度改善 End
        End If

        'グリッドの再表示
        DoEvents6() '----- イベントのクリア
        Me.Enabled = True '----- 画面の抑止解除

    End Sub

    '--------------------------------------
    '概要
    '商品選択ボタンクリック
    '商品選択画面へ遷移する
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/8/30   新規作成
    '           2001/9/14   画面遷移の変更対応
    '           2001/10/03  故障対応【フォームがモードレス表示になっている】
    '--------------------------------------
    Private Sub btnShohin_Click() Handles btnShohin.Click

        Dim nFlg As Short '----- 関数の戻り値
        Dim ClassOBJ As Object = Nothing '----- クラスオブジェクト
        Dim ClassOBJ1 As Object = Nothing '----- クラスオブジェクト
        Dim GdsDiv As String = "" '----- 商品区分コード
        Dim SqlCommand As String = "" '----- ＳＱＬ文字列
        Dim PushBtn As Short '----- ボタン押下番号
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        '共通関数クラスオブジェクトの設定
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ClassOBJ = asm.CreateInstance("hitoscom.Common")

        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ1 = asm1.CreateInstance("hitossub.Sh05001")
        'ClassOBJ = CreateObject6("HITOSCOM.common") '----- 共通関数
        'ClassOBJ1 = CreateObject6("HITOSSUB.sh05001") '----- 共通画面

        '===================
        '    引数の設定
        '===================
        '商品区分コード
        If cboGdsType.SelectedIndex <> -1 Then
            GdsDiv = CStr(cboGdsType.Tag(cboGdsType.SelectedIndex))
        End If
        '共通商品選択画面のパラメータ引継関数をCALL
        nFlg = ClassOBJ1.SH05_FormOpen(ClassOBJ, G_SysDb, G_WorkDb, MyFormId, "", "", "", "", "")

        '戻り値を判定
        If nFlg = SUCCESS Then
            '******************************
            '*     商品選択からの遷移     *
            '******************************
            If ClassOBJ1.o_Syohin_cd <> "" Then '***** 商品コードが引き継がれた場合
                ' 2016/11/22 START
                '商品区分・機種・タイプ・カラー・年式・ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
                SqlCommand = "SELECT gds_cd, gds_typecd, gds_model, gds_type, gds_clr, gds_year,gds_FrmHed " & "FROM MTB_GDSINF " & "WHERE (gds_cd = " & CInt(ClassOBJ1.o_Syohin_cd) & ")"
                ' 2016/11/22 END

                'レコードセットのオープン
                nFlg = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

                '戻り値の判定
                Select Case nFlg
                    Case 1
                        'ゼロ件エラー
                        Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, MyFormId, "btnShohin", "商品情報ＴＢＬオープンゼロ件エラー 戻り値=" & CStr(nFlg), New String() {G_SysDb.Errors(0).Description})
                        Call setFormLock() '----- 画面の抑止
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除
                        ' MODIFIED sugisawa Cleanup Objects
                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing
                        Exit Sub '----- 処理終了
                    Case 2
                        'ロックエラー
                        Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "参照")
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除

                        ' MODIFIED sugisawa Cleanup Objects
                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing
                        Exit Sub '----- 処理終了
                    Case 3
                        'その他エラー
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "btnShohin", "商品情報ＴＢＬオープンその他エラー 戻り値=" & CStr(nFlg), New String() {G_SysDb.Errors(0).Description})
                        Call setFormLock() '----- 画面の抑止
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除

                        ' MODIFIED sugisawa Cleanup Objects
                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing

                        Exit Sub '----- 処理終了
                End Select

                '*************************************
                '*     画面項目の設定(from SH05)     *
                '*************************************
                With com_Recordset
                    Call getCmbItem(cboGdsType, ByVal6(.Fields("gds_typecd").Value)) '----- 商品区分
                    If IsNull6(.Fields("gds_model").Value) = False Then '***** 機種がNull以外
                        cboModel.Text = .Fields("gds_model").Value '----- 機種
                    End If
                    If IsNull6(.Fields("gds_type").Value) = False Then '***** タイプがNull以外
                        cboType.Text = .Fields("gds_type").Value '----- タイプ
                    End If
                    If IsNull6(.Fields("gds_clr").Value) = False Then '***** カラーがNull以外
                        cboColor.Text = .Fields("gds_clr").Value '----- カラー
                    End If
                    If IsNull6(.Fields("gds_year").Value) = False Then '***** 年式がNull以外
                        cboYear.Text = .Fields("gds_year").Value '----- 年式
                    End If
                    ' 2016/11/22 START
                    If IsNull6(.Fields("gds_FrmHed").Value) = False Then '***** ﾌﾚｰﾑﾅﾝﾊﾞｰHEADがNull以外
                        imtxtFrmHed.Text = .Fields("gds_FrmHed").Value '----- ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
                    End If
                    ' 2016/11/22 END
                    .Close() '----- レコードセットクローズ（共用）
                End With
            End If
        End If

        '共通関数クラスオブジェクトの解放
        ClassOBJ = Nothing '----- 共通関数
        ClassOBJ1 = Nothing '----- 共通画面
        ' MODIFIED sugisawa
        asm = Nothing
        asm1 = Nothing

        DoEvents6() '----- イベントのクリア
        Me.Enabled = True '----- 画面の抑止解除

    End Sub

    '--------------------------------------
    '概要
    '「上様」チェックボックスクリック処理
    'チェックボックスがチェック済みの状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」
    'を非活性にすし、チェック未の状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」を
    '活性化する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/8/30   新規作成
    '--------------------------------------
    Private Sub chkUesama_Click() Handles chkUesama.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If chkUesama.Value = 1 Then
            'チェック無し⇒チェック有り
            imTxtCstCd.Enabled = False '----- お客様コード　　：表示属性：非活性
            imtxtCstNM.Enabled = False '----- お客様名　　　　：表示属性：非活性
            imtxtCstNMKana.Enabled = False '----- お客様名フリガナ：表示属性：非活性

        Else
            'チェック有り⇒チェック無し
            imTxtCstCd.Enabled = True '----- お客様コード　　：表示属性：活性
            imtxtCstNM.Enabled = True '----- お客様名　　　　：表示属性；活性
            imtxtCstNMKana.Enabled = True '----- お客様名フリガナ：表示属性：活性

        End If

    End Sub

    '--------------------------------------
    '概要
    'フォームロード処理
    'フォームロード時にエラーが発生した場合
    '製品商談登録画面に遷移する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/8/30   新規作成
    '
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim SqlCommand As String = "" '----- SQL文字列
        Dim nbtnFlg As Short '----- 押下ボタン
        Dim Rtn As Short '----- 戻り値格納

        'エラー抑止
        'TODO: On Error Resume Next
        Err.Clear()

        FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_FAILURE '----- フォームロードフラグ初期化

        m_Recordset = New ADODB.RecordSet() '----- レコードセット生成
        com_Recordset = New ADODB.RecordSet() '----- レコードセット生成（共用）

        wkBsnCd = "" '----- 変数のクリア

        '画像設定
        imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
        imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定

        'ボタン設定
        Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
        Call ZZ00_com.com_initSSCommand(btnShohin, 3006, "商品を選択します。") '----- 商品選択ボタン
        Call ZZ00_com.com_initSSCommand(btnSerch, 2, "製品商談の検索を行います。") '----- 検索ボタン
        Call ZZ00_com.com_initSSCommand(btnChoice, 5, "製品商談の詳細を表示します。") '----- 選択ボタン
        Call ZZ00_com.com_initSSCommand(btnClose, 7, "製品商談検索を終了します。") '----- 閉じるボタン
        Call ZZ00_com.com_initSSCommand(btnDelete, 6, "製品商談を削除します。") '----- 削除ボタン

        Call ZZ00_com.com_initFlexGrid(grdKekka, 14, 1, 0, 1) '----- グリッドの初期化（共通）

        Call setTDBG() '----- グリッドのデフォルト設定

        '==========================
        'コンボボックス作成
        '==========================
        '担当者名
        SqlCommand = "SELECT pic_cd, pic_nm FROM MTB_PICNM ORDER BY dsp_num"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboTantou, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "担当者名コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '商品区分
        SqlCommand = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE ORDER BY dsp_num"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboGdsType, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "商品区分コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '機種
        SqlCommand = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF GROUP BY gds_model"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboModel, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "機種コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        'タイプ
        SqlCommand = "SELECT COUNT(gds_cd), gds_type FROM MTB_GDSINF GROUP BY gds_type"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboType, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "タイプコンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        'カラー
        SqlCommand = "SELECT COUNT(gds_cd), gds_clr FROM MTB_GDSINF GROUP BY gds_clr"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboColor, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "カラーコンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '年式
        SqlCommand = "SELECT COUNT(gds_cd), gds_year " & "FROM MTB_GDSINF " & "GROUP BY gds_year"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboYear, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "年式コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        ' 2016/11/21 START
        '登録番号(地区）
        SqlCommand = "SELECT rgtarea_cd,rgtarea " & "FROM MTB_RGTAREA " & "WHERE (del_flg = 0)"
        Rtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboRgtArea, , True)
        '戻り値の判定
        If Rtn <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", "com_setComboData戻り値=" & CStr(Rtn), "登録番号(地区）コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If
        ' 2016/11/21 END

        '商談ステータス
        With cboBsnSte
            ' MODIFIED sugisawa combo blocks start
            .Items.Insert(0, "")
            ' TODO: .ItemData(.NewIndex) = 0
            .Items.Insert(1, "見積")
            ' TODO: .ItemData(.NewIndex) = 10
            .Items.Insert(2, "成約")
            ' TODO: .ItemData(.NewIndex) = 11
            .Items.Insert(3, "売上")
            ' TODO: .ItemData(.NewIndex) = 12
            ' MODIFIED sugisawa combo blocks end
            .Tag = New ArrayList(New Integer() {0, 10, 11, 12})
        End With

        btnChoice.Enabled = False '----- 選択ボタンを非活性
        btnDelete.Enabled = False '----- 削除ボタンを非活性

        'エラーの検出
        If Err.Number <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, nbtnFlg, MyFormId, "Form_Load", CStr(Err.Number), Err.Description)
            Call setFormLock() '----- 画面の抑止（エラー）
            m_Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        Unload6(WaitForm) '----- 実行待ち画面のアンロード

        FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_SUCCESS '----- フォームロード成功

    End Sub

    '--------------------------------------
    '概要
    'フォームアンロード
    'フォームのアンロードを行う
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'Cancel     , O ,       キャンセル
    '履歴
    '           2001/8/25   新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        Dim wkRegistFlg As Short '----- レジストフラグ

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        m_Recordset = Nothing '----- レコードセット開放
        com_Recordset = Nothing '----- レコードセット開放（共用）

        Me.Hide() '----- 画面の非表示設定

        If SH02_Param.SH02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_REGISTED Then
            wkRegistFlg = 1 '----- レジストフラグ（レジスト済）
        Else
            wkRegistFlg = 2 '----- レジストフラグ（レジスト未）
        End If

        '***** 製品商談画面のパラメータ引継関数をCALL
        Call frmSH01.SH01_SetParam(MyFormId, "", wkBsnCd, "", "", "", "", wkRegistFlg)

        'EXCLUDED: Me = Nothing '----- 画面の開放

        Err.Clear() '----- エラー値クリア

    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   'DBグリッドのソート
    '   '担当者
    '   '永井
    '   'ﾊﾟﾗﾒｰﾀ
    '   'ColIndex   , I ,       グリッドのカラム位置
    '   '履歴
    '   '           2001/08/31  新規作成
    '   '--------------------------------------
    'Private Sub grdKekka_HeadClick(ByVal ColIndex As Short)

    '	Dim sSortKey As String = "" '----- ソートキー

    '	'エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	Select Case ColIndex
    '		Case 0
    '			sSortKey = "bsn_cd" '----- ご商談番号
    '		Case 1
    '			sSortKey = "pic_nm" '----- 担当者名
    '		Case 2
    '			sSortKey = "cstname" '----- お客様名
    '		Case 3
    '			sSortKey = "gds_estdate" '----- ご商談日
    '		Case 4
    '			sSortKey = "gds_estlmt" '----- 有効期限
    '		Case 5
    '			sSortKey = "gds_grpnm" '----- 商品区分
    '		Case 6
    '			sSortKey = "usedcd" '----- 新中区分
    '		Case 7
    '			sSortKey = "gds_gds_model" '----- 機種
    '		Case 8
    '			sSortKey = "gds_gds_type" '----- タイプ
    '		Case 9
    '			sSortKey = "gds_gds_clr" '----- カラー
    '		Case 10
    '			sSortKey = "gds_gds_year" '----- 年式
    '		Case 11
    '			sSortKey = "statcd" '----- ステータス
    '	End Select

    '	If m_Recordset.Sort = sSortKey Then
    '		m_Recordset.Sort = sSortKey & " DESC" '----- 前回のソートキーと同じ場合は降順
    '	Else
    '		m_Recordset.Sort = sSortKey '----- 前回のソートキーと違う場合は昇順
    '	End If

    '	Call setTDBG() '----- グリッドのデフォルト設定

    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    'DBグリッドのキー入力
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'KeyCode    , I ,       キーコード
    'Shift      , I ,       シフトコード
    '履歴
    '           2001/08/31  新規作成
    '--------------------------------------
    Private Sub grdKekka_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdKekka.KeyDown6

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdKekka
            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grdKekka)
                        KeyCode = 0
                    End If
                    'modified yukuta start
                Case VBRUN.KeyCodeConstants.vbKeyReturn
                    If .Row > 0 Then
                        'Enterキーで選択ボタン押下処理
                        Call btnChoice_Click()
                    End If
                    'modified yukuta end
            End Select

        End With

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -ご商談日(from)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatBsnDayFrom_Change() Handles imdatBsnDayFrom.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDayFrom.Text) = True Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            '次の入力可能項目にフォーカス移動
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -ご商談日(from)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatBsnDayFrom_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBsnDayFrom.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDayFrom.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                'modified yukuta start
                '意図しないフォーカス移動発生のため削除
                'My.Computer.Keyboard.SendKeys("{TAB}")
                'modified yukuta end
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -ご商談日(to)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatBsnDayTo_Change() Handles imdatBsnDayTo.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDayTo.Text) = True Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            '次の入力可能項目にフォーカス移動
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -ご商談日(to)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatBsnDayTo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBsnDayTo.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDayTo.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                'modified yukuta start
                '意図しないフォーカス移動発生のため削除
                'My.Computer.Keyboard.SendKeys("{TAB}")
                'modified yukuta end
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -見積有効期限(from)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatEstLmtFrom_Change() Handles imdatEstLmtFrom.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatEstLmtFrom.Text) = True Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            '次の入力可能項目にフォーカス移動
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -見積有効期限(from)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatEstLmtFrom_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatEstLmtFrom.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatEstLmtFrom.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                'modified yukuta start
                '意図しないフォーカス移動発生のため削除
                'My.Computer.Keyboard.SendKeys("{TAB}")
                'modified yukuta end
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付チェンジ     -見積有効期限(to)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatEstLmtTo_Change() Handles imdatEstLmtTo.TextChanged

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatEstLmtTo.Text) = True Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            '次の入力可能項目にフォーカス移動
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付キープレス   -見積有効期限(to)-
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii   , I ,       アスキーコード
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Sub imdatEstLmtTo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatEstLmtTo.KeyPress

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatEstLmtTo.Text) = True Then
            '次の入力可能項目にフォーカス移動
            If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                e.KeyChar = Chr(0)
                'modified yukuta start
                '意図しないフォーカス移動発生のため削除
                'My.Computer.Keyboard.SendKeys("{TAB}")
                'modified yukuta end
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    'DBグリッド初期設定処理
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/22  新規作成
    '--------------------------------------
    Private Sub setTDBG()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdKekka
            'ソートの許可
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
            .Col = 0
            .Sort = VSFlex7.SortSettings.flexSortGenericDescending

            '編集不可
            .Editable = VSFlex7.EditableSettings.flexEDNone

            '選択範囲を行単位
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            'データソース非同期
            .DataMode = VSFlex7.DataModeSettings.flexDMFree

            '列幅(
            .ColWidth(0) = 1000
            .ColWidth(1) = 1000
            .ColWidth(2) = 1000
            .ColWidth(3) = 1000
            .ColWidth(4) = 1000
            .ColWidth(5) = 1000
            .ColWidth(6) = 850
            .ColWidth(7) = 850
            .ColWidth(8) = 850
            .ColWidth(9) = 850
            .ColWidth(10) = 850
            .ColWidth(11) = 800
            .ColWidth(12) = 0
            .ColWidth(13) = 0

            '隠し項目
            .ColHidden(12) = True
            .ColHidden(13) = True

            'テキスト表示位置
            .FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(7) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(8) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(9) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(10) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(11) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            'テキスト設定
            ' MODIFIED NINOMIYA START
            .TextMatrix(0, 0) = "ご商談番号"
            .TextMatrix(0, 1) = "担当者名"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "ご商談日"
            .TextMatrix(0, 4) = "有効期限"
            .TextMatrix(0, 5) = "商品区分"
            .TextMatrix(0, 6) = "新中区分"
            .TextMatrix(0, 7) = "機種"
            .TextMatrix(0, 8) = "ﾀｲﾌﾟ"
            .TextMatrix(0, 9) = "ｶﾗｰ"
            .TextMatrix(0, 10) = "年式"
            .TextMatrix(0, 11) = "ｽﾃｰﾀｽ"
            .TextMatrix(0, 12) = "最終更新日時"
            .TextMatrix(0, 13) = "月締年月日"
            ' MODIFIED NINOMIYA START

            '***-----セルのフォーマット
            .ColFormat(3) = "yyyy/mm/dd"
            .ColFormat(4) = "yyyy/mm/dd"
            .ColFormat(12) = "yyyy/mm/dd hh:mm:ss"
            .ColFormat(13) = "yyyy/mm/dd hh:mm:ss"

            '***----- セル内のデータ表示位置設定
            .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignLeftCenter

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

        End With

    End Sub

    '--------------------------------------
    '概要
    '製品商談ＴＢＬ論理削除処理
    '修理商談ＴＢＬから該当の商談を論理削除する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       最終更新日時
    'bsnNo　　　, I ,       商談番号
    '戻り値     , O ,       SUCCESS:成功      FAILURE:失敗
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delBsn(ByRef SysDate As Date, ByRef bsnNo As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim nRtn As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delBsn = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE TTB_BSNSTD " & "SET del_flg = -1, last_update = #" & Format6(SysDate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値の判定
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "delBsn", "製品商談ＴＢＬ論理削除エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '製品商談明細ＴＢＬ論理削除処理
    '製品商談明細ＴＢＬから該当の商談を物理削除する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       最終更新日時
    'bsnNo      , I ,       商談番号
    '戻り値     , O ,       SUCCESS:成功      FAILURE:失敗
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delBsnD(ByRef SysDate As Date, ByRef bsnNo As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim nRtn As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delBsnD = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE DTB_BSNAUXS " & "SET del_flg = -1, last_update = #" & Format6(SysDate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値の判定
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "delBsnD", "製品商談明細ＴＢＬ論理削除エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '接触履歴ＴＢＬ論理削除処理
    '接触履歴ＴＢＬから該当のデータを論理削除する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       最終更新日時
    'Bsn_No     , I ,       商談番号
    '戻り値     , O ,       SUCCESS:成功      FAILURE:失敗
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delCntHst(ByRef SysDate As Date, ByRef Bsn_No As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim nRtn As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delCntHst = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE HTB_CNTHST " & "SET del_flg = -1, last_update = #" & Format6(SysDate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(Bsn_No) & ")"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "delCntHst", "接触履歴ＴＢＬ論理削除エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '最終更新日時チェック処理
    '他端末から更新があったかをチェックし、更新があった場合エラーメッセージを出力する
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'BsnNumb    , I ,       ご商談番号
    'UpdDate    , I ,       最終更新日時
    'Upd_Flg    , O ,       処理結果（SUCCESS：更新なし、FAILURE：更新有り）
    '戻り値     , O ,       処理結果（SUCCESS：成功、    FAILURE：失敗　　）
    '履歴
    '           2001/08/24  新規作成
    '--------------------------------------
    Private Function chkUpdDate(ByRef BsnNumb As String, ByRef UpdDate As String, ByRef UpdFlag As Short) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim nRtn As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        chkUpdDate = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "SELECT bsn_cd, last_update " & "FROM TTB_BSNSTD " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(BsnNumb) & ") "

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If nRtn = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf nRtn = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, MyFormId, "chkUpdDate", "最終更新日時取得エラー 戻り値=" & CStr(nRtn), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面抑止
            Exit Function '----- 処理終了
        End If

        With com_Recordset
            If .RecordCount = 0 Then
                UpdFlag = FAILURE '----- データが物理削除されていた場合は他端末更新とする
            ElseIf Format6(.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") <> UpdDate Then
                UpdFlag = FAILURE '----- 最終更新日時が変更
            Else
                UpdFlag = SUCCESS '----- 最終更新日時が同じ
            End If
            .Close() '----- レコードセットクローズ（共用）
        End With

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
            .imTxtBsnNo.Enabled = False '----- ご商談番号
            .cboBsnSte.Enabled = False '----- 商談ステータス
            .imdatBsnDayFrom.Enabled = False '----- ご商談日(from)
            .imdatBsnDayTo.Enabled = False '----- ご商談日(to)
            .imdatEstLmtFrom.Enabled = False '----- 見積有効期限(from)
            .imdatEstLmtTo.Enabled = False '----- 見積有効期限(to)
            .imTxtCstCd.Enabled = False '----- お客様コード
            .chkUesama.Enabled = False '----- 上様チェック
            .imtxtCstNM.Enabled = False '----- お客様名
            .imtxtCstNMKana.Enabled = False '----- お客様名フリガナ
            .cboTantou.Enabled = False '----- 担当者名
            .cboGdsType.Enabled = False '----- 商品区分
            .Car(0).Enabled = False '----- 新中区分（新車）
            .Car(1).Enabled = False '----- 新中区分（中古車）
            .Car(2).Enabled = False '----- 新中区分（指定無し）
            .cboModel.Enabled = False '----- 機種
            .cboType.Enabled = False '----- タイプ
            .cboColor.Enabled = False '----- カラー
            .cboYear.Enabled = False '----- 年式
            ' 2016/11/21 START
            .cboRgtArea.Enabled = False '----- 地区
            .imtxtRgtKana.Enabled = False '----- かな
            .imtxtRgtNo.Enabled = False '----- 番号
            ' 2016/11/21 END

            '***** ボタン類の抑止
            .btnShohin.Enabled = False '----- 商品選択ボタン
            .btnHrdCpy.Enabled = False '----- ハードコピーボタン
            .btnSerch.Enabled = False '----- 検索ボタン
            .btnChoice.Enabled = False '----- 選択ボタン
            .btnDelete.Enabled = False '----- 削除ボタン

            '***** グリッドの抑止
            .grdKekka.Enabled = False '----- 検索結果

        End With

    End Sub

End Class
