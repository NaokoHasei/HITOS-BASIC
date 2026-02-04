' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSY02

	'定数宣言
	Private Const CurID As String = "SY02"
	'----- 画面ＩＤ
	
	'関数戻り値
	Private Const SUCCESS As Short = 0
	'----- 関数戻り値：成功
	Private Const FAILURE As Short = 1
	'----- 関数戻り値：失敗
	
	'変数宣言
	Private m_bsnNo As String = "" '----- 引継用：ご商談番号
	
	'DB関係変数宣言
	Private Recordset As ADODB.RecordSet '----- レコードセット
	Private com_Recordset As ADODB.RecordSet '----- レコードセット（共用）
	
	Private FormLoadFlg As frmSY02.enmFormLoadFlg '----- フォームロードフラグ
	Friend Enum enmFormLoadFlg
		'***** フォームロードフラグ内容（列挙型）
		enmFormLoadFlg_SUCCESS = 1 '----- フォームロード成功
		enmFormLoadFlg_FAILURE = 2 '----- フォームロード失敗
	End Enum

	Private SY02_Param As frmSY02.SY02_ParamType '----- パラメータ格納領域
	Friend Structure SY02_ParamType
	
		'***** パラメータ構造体
		Public SY02_Param_FrmID As String '----- 画面ＩＤ
		Public SY02_Param_Cstcd As String '----- お客様コード
		Public SY02_Param_CstKn As String '----- お客様名フリガナ
		Public SY02_Param_StatCd As String '----- 商談ステータス
		Public SY02_Param_RegistFlg As frmSY02.enmRegistFlg '----- レジストフラグ
	End Structure
	
	Friend Enum enmRegistFlg
		'***** レジストフラグ内容（列挙型）
		enmRegistFlg_REGISTED = 1 '----- レジスト済
		enmRegistFlg_UNREGIST = 2 '----- レジスト未
	End Enum

	'--------------------------------------
	'概要
	'修理商談画面からデータを取得し、修理商談検索画面に表示する。
	'お客様コードが"99999999999"だった場合は、お客様情報関連の
	'コントロールを非活性に設定する
	'担当者
	'藤本　憲子
	'ﾊﾟﾗﾒｰﾀ
	'FrmID      , I ,       画面ＩＤ
	'Cstcd      , I ,       お客様コード
	'CstKn      , I ,       お客様名フリガナ
	'StatCd     , I ,       商談ステータス
	'RegistFlg  , I ,       レジストフラグ　（1：レジスト済、2：レジスト未）
	'履歴
	'           2001/08/21  新規作成
	'           2001/10/03  故障対応【フォームがモードレス表示になっている】
	'           2001/10/16  既存修正【レジストフラグ対応】
	'--------------------------------------
	Public Sub SY02_SetParam(ByRef FrmID As String, ByRef cstcd As String, ByRef CstKn As String, ByRef StatCd As String, ByRef RegistFlg As Short)
		
		Dim PushBtn As Short '----- ボタン押下番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With SY02_Param '***** 引き継ぎパラメータ退避
			.SY02_Param_FrmID = FrmID '----- 画面ＩＤ
			.SY02_Param_Cstcd = cstcd '----- お客様コード
			.SY02_Param_CstKn = CstKn '----- お客様名フリガナ
			.SY02_Param_StatCd = StatCd '----- 商談ステータスコード
			If RegistFlg = 1 Then
				.SY02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_REGISTED '----- レジストフラグ（レジスト済）
			Else
				.SY02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_UNREGIST '----- レジストフラグ（レジスト未）
			End If
		End With

		Load6(Me) '----- 画面のロード

		If FormLoadFlg <> enmFormLoadFlg.enmFormLoadFlg_SUCCESS Then '***** フォームロード失敗時
			Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, PushBtn, "修理商談検索") '----- メッセージ表示
			frmSY01.Enabled = True '----- 修理商談画面の抑止解除
			'EXCLUDED: Me = Nothing '----- 画面の開放
			Exit Sub '----- 処理終了
		End If
		
        Me.Show(VBRUN.FormShowConstants.vbModal) '----- 画面の表示（モーダル）
		
    End Sub

	'--------------------------------------
	'概要
	'閉じるボタンクリック時、フォームをアンロードする
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'無し
	'履歴
	'           2001/08/28  新規作成
	'--------------------------------------
	Private Sub cmdDispEnd_Click() Handles cmdDispEnd.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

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
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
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
    'フォームロード処理
    'フォームロード時にエラーが発生した場合
    '製品商談登録画面に遷移する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '           2001/09/27  修正
    '--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim Ret As Short '----- 結果値
		Dim PushBtn As Short '----- 押下ボタン番号
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_FAILURE '----- フォームロードフラグ初期化
		
		Recordset = New ADODB.RecordSet() '----- レコードセット生成
		com_Recordset = New ADODB.RecordSet() '----- レコードセット生成（共用）
		
		m_bsnNo = "" '----- 変数のクリア
		
		'画像設定
		imgHondalogo.Picture = ZZ00_com.com_getPicture(9000) '----- ホンダロゴ設定
		imgPoint.Picture = ZZ00_com.com_getPicture(9004) '----- Picture設定
		
		'ボタン設定
		Call ZZ00_com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
		Call ZZ00_com.com_initSSCommand(cmdSerch, 2, "修理商談の検索を行います。") '----- 検索ボタン
		Call ZZ00_com.com_initSSCommand(cmdSelect, 5, "修理商談を選択します。") '----- 選択ボタン
		Call ZZ00_com.com_initSSCommand(cmdDelete, 6, "修理商談を削除します。") '----- 削除ボタン
		Call ZZ00_com.com_initSSCommand(cmdDispEnd, 7, "修理商談検索を終了します。") '----- 閉じるボタン
        'modified yukuta start
        Call ZZ00_com.com_initSSCommand(cmdShohin, 3006, "商品を選択します。") '----- 商品選択ボタン
        'modified yukuta end

        Call ZZ00_com.com_initFlexGrid(grdSerchList, 14, 1, 0, 1) '----- グリッドの初期化（共通）

        Call setTDBG() '----- グリッドのデフォルト設定

        '==========================
        'コンボボックス作成
        '==========================
        '担当者名
        SqlCommand = "SELECT pic_cd, pic_nm FROM MTB_PICNM ORDER BY dsp_num"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboPicNm, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "担当者名コンボ作成エラー")
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '修理区分
        SqlCommand = "SELECT rprtype_cd, rprtype FROM MTB_RPRTYPE ORDER BY dsp_num"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboRprType, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "修理区分コンボ作成エラー")
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '商談ステータス
        With cboBsnStatus
            .Items.Insert(0, "")
            ' TODO: .ItemData(.NewIndex) = 0
            .Items.Insert(1, "見積")
            ' TODO: .ItemData(.NewIndex) = 20
            .Items.Insert(2, "受付")
            ' TODO: .ItemData(.NewIndex) = 21
            .Items.Insert(3, "売上")
            ' TODO: .ItemData(.NewIndex) = 22
            .Tag = New ArrayList(New Integer() {0, 20, 21, 22})
        End With

        'modified yukuta start
        '商品区分
        SqlCommand = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE ORDER BY dsp_num"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboGdsType, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "商品区分コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '機種
        SqlCommand = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF GROUP BY gds_model"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboModel, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "機種コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        'タイプ
        SqlCommand = "SELECT COUNT(gds_cd), gds_type FROM MTB_GDSINF GROUP BY gds_type"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboType, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "タイプコンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        'カラー
        SqlCommand = "SELECT COUNT(gds_cd), gds_clr FROM MTB_GDSINF GROUP BY gds_clr"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboColor, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "カラーコンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        '年式
        SqlCommand = "SELECT COUNT(gds_cd), gds_year " & "FROM MTB_GDSINF " & "GROUP BY gds_year"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboYear, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "年式コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If
        'modified yukuta end

        ' 2016/11/22 START
        '登録番号(地区）
        SqlCommand = "SELECT rgtarea_cd,rgtarea " & "FROM MTB_RGTAREA " & "WHERE (del_flg = 0)"
        Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboRgtArea, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "登録番号(地区）コンボ作成エラー")
            Call setFormLock() '----- 画面の抑止（エラー）
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If
        ' 2016/11/22 END

        cmdSelect.Enabled = False '----- 選択ボタンを非活性
        cmdDelete.Enabled = False '----- 削除ボタンを非活性

        'エラーの検出
        If Err.Number <> 0 Then
            'システムエラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "Form_Load", CStr(Err.Number), Err.Description)
            Recordset = Nothing '----- レコードセットの開放
            com_Recordset = Nothing '----- レコードセットの開放（共用）
            Exit Sub '----- 処理終了
        End If

        Unload6(WaitForm) '----- 実行待ち画面のアンロード

        FormLoadFlg = enmFormLoadFlg.enmFormLoadFlg_SUCCESS '----- フォームロード成功

    End Sub

    '--------------------------------------
    '概要
    'DBグリッド初期設定処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/22  新規作成
    '--------------------------------------
    Private Sub setTDBG()

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdSerchList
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
            .FixedAlignment(12) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(13) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            'テキスト設定
            .TextMatrix(0, 0) = "ご商談番号"
            .TextMatrix(0, 1) = "担当者名"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "ご商談日"
            .TextMatrix(0, 4) = "有効期限"
            .TextMatrix(0, 5) = "商品区分"
            .TextMatrix(0, 6) = "機種"
            .TextMatrix(0, 7) = "ﾀｲﾌﾟ"
            .TextMatrix(0, 8) = "ｶﾗｰ"
            .TextMatrix(0, 9) = "年式"
            .TextMatrix(0, 10) = "修理区分"
            .TextMatrix(0, 11) = "ｽﾃｰﾀｽ"
            .TextMatrix(0, 12) = "最終更新日時"
            .TextMatrix(0, 13) = "月締年月日"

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
            .ColAlignment(12) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(13) = VSFlex7.AlignmentSettings.flexAlignLeftCenter

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

        End With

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
    '--------------------------------------
    Private Sub cntDataDel()

        Dim Sysdate As Date '----- システム日付
        Dim bsnNo As String = "" '----- ご商談番号
        Dim UpdDate As String = "" '----- 最終更新日時
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Upd_Flg As Short '----- 更新日時チェック結果

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'グリッドのパラメータ取得
        With grdSerchList
            .Col = 0
            bsnNo = .Text '----- ご商談番号
            .Col = 12
            UpdDate = Format6(.Text, "YYYY/MM/DD hh:mm:ss") '----- 最終更新日時
        End With

        '最終更新日時チェック
        If chkUpdDate(Upd_Flg, bsnNo, UpdDate) = FAILURE Then '***** エラー時
            'レコードセットオープンエラー時は呼び先でメッセージを表示する
            Exit Sub '----- 処理終了
        End If

        '他端末から商談TBLに更新があった場合、更新処理は行わない
        If Upd_Flg = FAILURE Then '***** 他端末更新エラー時
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            Exit Sub '----- 処理終了
        End If

        '********************************
        '*     トランザクション開始     *
        '********************************
        G_SysDb.BeginTrans() '----- トランザクション開始

        Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")

        '修理商談ＴＢＬ論理削除
        If delRprBsn(Sysdate, bsnNo) = FAILURE Then '***** エラー時
            'レコードセットオープンエラー時は呼び先でメッセージを表示する
            G_SysDb.RollbackTrans() '----- ロールバック
            Exit Sub '----- 処理終了
        End If

        '修理商談明細ＴＢＬ論理削除
        If delRprBsnD(Sysdate, bsnNo) = FAILURE Then '***** エラー時
            'レコードセットオープンエラー時は呼び先でメッセージを表示する
            G_SysDb.RollbackTrans() '----- ロールバック
            Exit Sub '----- 処理終了
        End If

        '履歴追加
        If RirekiInsAtDel(bsnNo) = FAILURE Then
            G_SysDb.RollbackTrans() '----- ロールバック
            Exit Sub '----- 処理終了
        End If

        G_SysDb.CommitTrans() '----- コミット
        '********************************
        '*     トランザクション終了     *
        '********************************
        grdSerchList.Redraw = VSFlex7.RedrawSettings.flexRDNone '----- 画面表示の停止
        grdSerchList.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone '----- 横スクロールバーを表示させないため、
        Recordset.Requery() '----- レコードセットの再接続
        'modified yukuta start
        'grdSerchList.DataSource = Recordset
        grdSerchList.BeginUpdate()
        Call ZZ00_com.SetGridManyData(grdSerchList, Recordset)
        grdSerchList.EndUpdate()
        'modified yukuta end
        lblDataCnt.Caption = Format6(Recordset.RecordCount, "###,###,##0") '----- データ件数の表示
        DoEvents6()
        Call setTDBG() '----- グリッドのデフォルト設定

        'ボタンの設定
        If Recordset.RecordCount = 0 Then '***** グリッドがゼロ件の場合
            cmdSelect.Enabled = False '----- 選択ボタンを非活性
            cmdDelete.Enabled = False '----- 削除ボタンを非活性
        Else
            cmdSelect.Enabled = True '----- 選択ボタンを活性
            cmdDelete.Enabled = True '----- 削除ボタンを活性

            'modified yukuta start
            '先頭行へ移動
            grdSerchList.Row = 1
            grdSerchList.Col = 0
            'modified yukuta end
        End If

        grdSerchList.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth '----- スクロールバー抑止の解除

    End Sub

    '--------------------------------------
    '概要
    '削除時の履歴を追加する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '           2004/12/17  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Function RirekiInsAtDel(ByRef bsnNo As String) As Short

        Dim Ret As Short '戻り値
        Dim SQL As String = "" 'SQL
        Dim PushBtn As Short '押下ボタン
        Dim sFnoHead As String = "" 'フレームナンバーHED
        Dim sFnoTail As String = "" 'フレームナンバー
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sSyuriKbn As String = "" '修理区分名
        Dim sSyuriNaiyo As String = "" '修理内容
        Dim lSoukouKyori As Integer '走行距離
        Dim Sysdate As Date
        Dim sCstCode As String = ""

        On Error Resume Next
        Err.Clear()

        Sysdate = Now

        SQL = "SELECT * FROM ((TTB_RPRSTD LEFT JOIN TTB_GDSINF ON "
        SQL &= "TTB_RPRSTD.gds_frmhed=TTB_GDSINF.gds_frmhed AND TTB_RPRSTD.gds_frmno=TTB_GDSINF.gds_frmno)"
        SQL &= " LEFT JOIN MTB_RPRTYPE ON TTB_RPRSTD.rpr_typecd=MTB_RPRTYPE.rprtype_cd)"
        SQL = SQL & " WHERE bsn_cd=" & ZZ00_com.com_convSQL(bsnNo) & ""

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SQL, vbNullString, com_Recordset)

        'エラー処理
        Select Case Ret
            Case 0

                '値取得
                With com_Recordset
                    sFnoHead = NullChang(.Fields("TTB_RPRSTD.gds_frmhed").Value)
                    sFnoTail = NullChang(.Fields("TTB_RPRSTD.gds_frmno").Value)
                    sKisyu = NullChang(.Fields("TTB_RPRSTD.gds_model").Value)
                    sType = NullChang(.Fields("TTB_RPRSTD.gds_type").Value)
                    sSyuriKbn = NullChang(.Fields("rprtype").Value)
                    sSyuriNaiyo = NullChang(.Fields("rpr_usedcd").Value)
                    lSoukouKyori = NumChang(.Fields("gds_milarge").Value)
                    sCstCode = .Fields("TTB_RPRSTD.cst_cd").Value
                End With

                If IsNull6(com_Recordset.Fields("TTB_GDSINF.gds_frmhed").Value) = True Then

                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '｢お客様＝上様｣の場合は接触履歴の作成を行わない
                    If sCstCode <> "99999999999" Then
                        '接触履歴追加
                        Ret = rgsCntHst(G_SysDb, com_Recordset, sCstCode, CDate6(Sysdate), sSyuriKbn & "  " & sSyuriNaiyo, bsnNo, "23", CDate6(Sysdate))
                        If Ret <> 0 Then
                            Return FAILURE
                        End If
                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                Else
                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '｢お客様＝上様｣の場合は接触履歴の作成を行わない
                    If sCstCode <> "99999999999" Then
                        '接触履歴追加
                        Ret = rgsCntHst(G_SysDb, com_Recordset, sCstCode, CDate6(Sysdate), sSyuriKbn & "  " & sSyuriNaiyo, bsnNo, "23", CDate6(Sysdate))
                        If Ret <> 0 Then
                            Return FAILURE
                        End If
                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                    '********<< 2005/01/28 SAGARA EDIT-START   Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '車両履歴追加
                    Ret = rgsGdsHst(G_SysDb, com_Recordset, sFnoHead, sFnoTail, CDate6(Sysdate), sKisyu & " " & sType, lSoukouKyori, sSyuriKbn, sSyuriNaiyo, bsnNo, "1", "23", CDate6(Sysdate))
                    '********<< 2005/01/28 SAGARA EDIT-END     Ver4.0対応（調整項目３：最終接触日検索） >>********
                    If Ret <> 0 Then
                        Return FAILURE
                    End If

                End If

            Case 2
                'ロックエラー
                Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
                Return FAILURE
                '----- 処理終了
            Case 1, 3
                'その他エラー
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY02", "rgsGdsHst", "車両履歴追加処理エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
                Return FAILURE
                '----- 処理終了
        End Select

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '削除ボタンクリック処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Sub cmdDelete_Click() Handles cmdDelete.Click

        Dim PushBtn As Short '----- 押下ボタン番号

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        'ステータスのチェック
        grdSerchList.Col = 11
        If grdSerchList.Text <> "見積" Then '***** 見積以外の場合
            Call ZZ00_com.com_showMessage("SY02E69", Me.hWnd, PushBtn) '----- エラーメッセージ
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        End If

        '削除確認MSG
        Call ZZ00_com.com_showMessage("SY02Q04", Me.hWnd, PushBtn)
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
    '選択ボタンクリック処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Sub cmdSelect_Click() Handles cmdSelect.Click

        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short
        Dim Errmsg As String = ""

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        '上書確認MSG
        Call ZZ00_com.com_showMessage("K000Q05", Me.hWnd, PushBtn)

        If PushBtn = MsgBoxResult.Yes Then '***** 「はい」ボタンクリック
            gPrevFrmID = "" '----- 前画面に戻ることはできない
            grdSerchList.Col = 0
            m_bsnNo = grdSerchList.Text '----- ご商談番号を引き継ぐ
            With frmSY01
                .grdRprBsnD.TopRow = 1
                .grdRprBsnD.Row = 1
                .grdRprBsnD.Col = 0
            End With
        ElseIf PushBtn = MsgBoxResult.No Then '***** 「いいえ」ボタンクリック
            m_bsnNo = "" '----- ご商談番号を引き継がない
        ElseIf PushBtn = MsgBoxResult.Cancel Then '***** 「ｷｬﾝｾﾙ」ボタンクリック
            DoEvents6() '----- イベントのキャンセル
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 画面遷移を行わない
        End If

        Unload6(Me) '----- 画面のアンロード

    End Sub

    '--------------------------------------
    '概要
    '検索ボタンクリック処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Sub cmdSerch_Click() Handles cmdSerch.Click

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 戻り値
        'modified yukuta
        Dim strWork As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        'modified yukuta start
        '入力チェック
        '商品機種
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboModel.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E03", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboModel.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '商品タイプ
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboType.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E04", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboType.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '商品カラー
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboColor.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E05", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboColor.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '年式
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboYear.Text) > 8 Then '***** ８バイト以上の場合
            Call ZZ00_com.com_showMessage("SH02E06", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboYear.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        'SQL作成
        SqlCommand = "SELECT  TTB_RPRSTD.bsn_cd, "
        SqlCommand = SqlCommand & "MTB_PICNM.pic_nm, "
        SqlCommand = SqlCommand & "TTB_CSTSTD.cst_fstname1 + '  ' + IIF(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) AS CstName, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.rpr_estdate, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.rpr_estlmt, "
        SqlCommand = SqlCommand & "MTB_GDSTYPE.gds_grpnm, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.gds_model, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.gds_type, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.gds_clr, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.gds_year, "
        SqlCommand = SqlCommand & "MTB_RPRTYPE.rprtype, "
        SqlCommand = SqlCommand & "IIF(TTB_RPRSTD.bsn_statcd = '20', '見積', IIF(TTB_RPRSTD.bsn_statcd = '21', '受付', IIF(TTB_RPRSTD.bsn_statcd = '22', '売上', ''))) as statcd, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.last_update, "
        SqlCommand = SqlCommand & "TTB_RPRSTD.rpr_totaldate "
        SqlCommand = SqlCommand & "FROM  (((TTB_RPRSTD "
        SqlCommand = SqlCommand & "LEFT JOIN MTB_PICNM ON TTB_RPRSTD.pic_cd = MTB_PICNM.pic_cd) "
        SqlCommand = SqlCommand & "LEFT JOIN TTB_CSTSTD  ON TTB_RPRSTD.cst_cd = TTB_CSTSTD.cst_cd) "
        SqlCommand = SqlCommand & "LEFT JOIN MTB_RPRTYPE ON TTB_RPRSTD.rpr_typecd = MTB_RPRTYPE.rprtype_cd) "
        SqlCommand = SqlCommand & "LEFT JOIN MTB_GDSTYPE ON TTB_RPRSTD.gds_grpcd = MTB_GDSTYPE.gds_grpcd "
        SqlCommand = SqlCommand & "WHERE (TTB_RPRSTD.del_flg = 0) "
        SqlCommand = SqlCommand & "AND (TTB_RPRSTD.rpr_qcktypecd = '0') "
        'modified yukuta end

        '********************
        '*     条件作成     *
        '********************
        '【ご商談番号】
        With imtxtBsnNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.bsn_cd =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.bsn_cd LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【担当者】
        With cboPicNm
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.pic_cd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With

        '【お客様情報】
        If chkUesama.Value = 1 Then
            '【お客様コード（上様）】
            SqlCommand &= " AND (TTB_RPRSTD.cst_cd = '99999999999') "
        Else
            '【お客様コード】
            With imtxtCstcd
                If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        '直値検索
                        SqlCommand = SqlCommand & " AND (TTB_RPRSTD.cst_cd =    " & ZZ00_com.com_convSQL(.Text) & ") "
                    Else
                        '曖昧検索
                        SqlCommand = SqlCommand & " AND (TTB_RPRSTD.cst_cd LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                    End If
                End If
            End With

            '【お客様名】
            With imtxtCstNm
                If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        '直値検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 + IIF(TTB_CSTSTD.cst_lstname1 IS NULL,'','　' + TTB_CSTSTD.cst_lstname1) = " & ZZ00_com.com_convSQL(.Text) & ") "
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
            With imtxtCstKn
                If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        '直値検索
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 + IIF(TTB_CSTSTD.cst_lstname2 IS NULL,'','　' + TTB_CSTSTD.cst_lstname2) =    " & ZZ00_com.com_convSQL(.Text) & ") "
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

        '【ご商談日】
        If Not imdatBsnDataF.Value Is Nothing And Not imdatBsnDataT.Value Is Nothing Then
            '両方有り
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estdate BETWEEN #" & imdatBsnDataF.Text & "# AND #" & imdatBsnDataT.Text & "#) "
        ElseIf Not imdatBsnDataF.Value Is Nothing Then
            'fromのみ
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estdate >= #" & imdatBsnDataF.Text & "#) "
        ElseIf Not imdatBsnDataT.Value Is Nothing Then
            'toのみ
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estdate <= #" & imdatBsnDataT.Text & "#) "
        End If

        '【見積有効期限】
        If Not imdatEstVlsLmtF.Value Is Nothing And Not imdatEstVlsLmtT.Value Is Nothing Then
            '両方有り
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estlmt BETWEEN #" & imdatEstVlsLmtF.Text & "# AND #" & imdatEstVlsLmtT.Text & "#) "
        ElseIf Not imdatEstVlsLmtF.Value Is Nothing Then
            'fromのみ
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estlmt >= #" & imdatEstVlsLmtF.Text & "#) "
        ElseIf Not imdatEstVlsLmtT.Value Is Nothing Then
            'toのみ
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_estlmt <= #" & imdatEstVlsLmtT.Text & "#) "
        End If

        '【修理区分】
        With cboRprType
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_typecd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With

        '【商談ステータス】
        With cboBsnStatus
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.bsn_statcd = " & ZZ00_com.com_convSQL(.Tag(.SelectedIndex)) & ") "
            End If
        End With

        '【商談ステータス（レジストフラグによる）】
        If SY02_Param.SY02_Param_RegistFlg = enmRegistFlg.enmRegistFlg_UNREGIST Then '***** レジスト未の場合
            SqlCommand &= " AND (TTB_RPRSTD.bsn_statcd = '20') " '----- 見積のみ対象
        End If

        'modified yukuta start
        '【商品区分】
        With cboGdsType
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_grpcd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With

        '【機種】
        With cboModel
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_model =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_model LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【タイプ】
        With cboType
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_type =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_type LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【カラー】
        With cboColor
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_clr =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_clr LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【年式】
        With cboYear
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_year =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_year LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With
        'modified yukuta end

        ' 2016/11/22 START
        '【ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD】
        With imtxtFrmHed
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmhed =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmhed LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【ﾌﾚｰﾑﾅﾝﾊﾞｰ】
        With imtxtFrmNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmno =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmno LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【地区】
        With cboRgtArea
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtarea = " & ZZ00_com.com_convSQL(.Text) & ") "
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
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtkana LIKE " & ZZ00_com.com_convSQL(strWork) & ") "
            End If
        End With

        '【番号】
        With imtxtRgtNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtno =    " & ZZ00_com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtno LIKE " & ZZ00_com.com_convSQL(.Text) & ") "
                End If
            End If
        End With
        ' 2016/11/22 END

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "bsn_cd", Recordset)

        '戻り値の判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "検索")
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "cmdSerch_Click", "修理商談ＴＢＬオープンエラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            DoEvents6() '----- イベントのクリア
            Exit Sub '----- 処理終了
        End If

        'データ件数の取得
        lblDataCnt.Caption = Format6(Recordset.RecordCount, "###,###,##0")

        '取得データ０件
        If Recordset.RecordCount = 0 Then '***** グリッドがゼロ件の場合
            ' 2014/01/30 Ver5.00 速度改善
            grdSerchList.BeginUpdate()
            grdSerchList.DataSource = Nothing
            Call ZZ00_com.com_initFlexGrid(grdSerchList, 14, 1, 0, 1)
            Call setTDBG()
            Call ZZ00_com.com_showMessage("K000I04", Me.hWnd, PushBtn, CurID)
            cmdSelect.Enabled = False '----- 選択ボタンを非活性
            cmdDelete.Enabled = False '----- 削除ボタンを非活性
            grdSerchList.EndUpdate()
            ' 2014/01/30 Ver5.00 速度改善 End
        Else
            ' 2014/01/30 Ver5.00 速度改善 Start
            grdSerchList.BeginUpdate()
            Recordset.MoveFirst()
            grdSerchList.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarNone
            'MODIFIED yamano
            'grdSerchList.DataSource = Recordset
            Call ZZ00_com.SetGridManyData(grdSerchList, Recordset)
            'ZZ00_Com.SetGridVB6VSFlex(grdSerchList, Recordset) 'データソース設定(ラッパー用)
            Call setTDBG()
            grdSerchList.ScrollBars = VSFlex7.ScrollBarsSettings.flexScrollBarBoth
            cmdSelect.Enabled = True '----- 選択ボタンを活性化
            cmdDelete.Enabled = True '----- 削除ボタンを活性化
            grdSerchList.Row = 1 '----- 先頭行を選択
            grdSerchList.ShowCell(1, 0) '----- 先頭行から表示
            grdSerchList.EndUpdate()
            ' 2014/01/30 Ver5.00 速度改善 End
        End If

        'グリッドの再表示
        DoEvents6() '----- イベントのクリア
        Me.Enabled = True '----- 画面の抑止解除
        With grdSerchList
            'ソートの許可
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
            .Col = 3
            .Sort = VSFlex7.SortSettings.flexSortGenericDescending
        End With
    End Sub

    '--------------------------------------
    '概要
    '「上様」チェックボックスクリック処理
    'チェックボックスがチェック済みの状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」
    'を非活性にすし、チェック未の状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」を
    '活性化する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Sub chkUesama_Click() Handles chkUesama.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If chkUesama.Value = 1 Then
            'チェック無し⇒チェック有り
            imtxtCstcd.Enabled = False '----- お客様コード　　：表示属性：非活性
            imtxtCstNm.Enabled = False '----- お客様名　　　　：表示属性：非活性
            imtxtCstKn.Enabled = False '----- お客様名フリガナ：表示属性：非活性

        Else
            'チェック有り⇒チェック無し
            imtxtCstcd.Enabled = True '----- お客様コード　　：表示属性：活性
            imtxtCstNm.Enabled = True '----- お客様名　　　　：表示属性：活性
            imtxtCstKn.Enabled = True '----- お客様名フリガナ：表示属性：活性

        End If

    End Sub

    '--------------------------------------
    '概要
    '修理商談ＴＢＬ論理削除処理
    '修理商談ＴＢＬから該当の商談を論理削除する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       システム日付
    'bsnNo      , I ,       商談番号
    '戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delRprBsn(ByRef Sysdate As Date, ByRef bsnNo As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delRprBsn = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE TTB_RPRSTD " & "SET del_flg = -1, last_update = #" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delRprBsn", "修理商談ＴＢＬ論理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '修理商談明細ＴＢＬ論理削除処理
    '修理商談明細ＴＢＬから該当の商談を物理削除する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       システム日付
    'bsnNo      , I ,       商談番号
    '戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delRprBsnD(ByRef Sysdate As Date, ByRef bsnNo As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delRprBsnD = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE DTB_RPRSTDDTL " & "SET    del_flg = -1, last_update = #" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsnNo) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delRprBsnD", "修理商談明細ＴＢＬ論理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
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
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       システム日付
    'bsnNo      , I ,       商談番号
    '戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delCntHst(ByRef Sysdate As Date, ByRef Bsn_No As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delCntHst = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE HTB_CNTHST " & "SET del_flg = -1, last_update = #" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(Bsn_No) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delCntHst", "接触履歴ＴＢＬ論理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '車両履歴ＴＢＬ論理削除処理
    '車両履歴ＴＢＬから該当のデータを論理削除する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'SysDate    , I ,       システム日付
    'bsnNo      , I ,       商談番号
    '戻り値     , O ,       処理結果（SUCCESS：成功、FAILURE：失敗）
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Function delGdsHst(ByRef Sysdate As Date, ByRef Bsn_No As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 関数戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        delGdsHst = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "UPDATE HTB_GDSHST " & "SET del_flg = -1, last_update = #" & Format6(Sysdate, "YYYY/MM/DD hh:mm:dd") & "# " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(Bsn_No) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delGdsHst", "車両履歴ＴＢＬ論理削除エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    '最終更新日時チェック
    '他端末から更新があったかをチェックし、更新があった場合エラーメッセージを出力する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Upd_Flg    , O ,       処理結果（SUCCESS：更新無し、FAILURE：更新有り）
    'bsnNo      , I ,       商談番号
    'UpdDate    , I ,       更新日付
    '戻り値     , O ,       処理結果（SUCCESS：成功、　　FAILURE：失敗）
    '履歴
    '           2001/08/24  新規作成
    '--------------------------------------
    Private Function chkUpdDate(ByRef Upd_Flg As Short, ByRef bsn_cd As String, ByRef UpdDate As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short '----- 戻り値

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        chkUpdDate = FAILURE '----- 戻り値

        'SQL作成
        SqlCommand = "SELECT cst_cd, gds_frmhed, gds_frmno, last_update " & "FROM   TTB_RPRSTD " & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(bsn_cd) & ")"

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

        '戻り値判定
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "削除")
            com_Recordset.Close() '----- レコードセットクローズ（共用）
            Exit Function '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "chkUpdDate", "最終更新日時取得エラー 戻り値=" & CStr(Ret), New String() {G_SysDb.Errors(0).Description})
            Call setFormLock() '----- 画面の抑止
            Exit Function '----- 処理終了
        End If

        With com_Recordset
            If .RecordCount = 0 Then
                Upd_Flg = FAILURE '----- データが物理削除されていた場合は他端末更新とする
            ElseIf Format6(.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") <> UpdDate Then
                Upd_Flg = FAILURE '----- 最終更新日時が変更
            Else
                Upd_Flg = SUCCESS '----- 最終更新日時が同じ
            End If
            .Close() '----- レコードセットクローズ（共用）
        End With

        Return SUCCESS '----- 戻り値

    End Function

    '--------------------------------------
    '概要
    'フォームアンロード処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Cancel     , I ,       キャンセルコード
    '履歴
    '           2001/08/20  新規作成
    '           2001/10/03  故障対応【フォームがモードレス表示になっている】
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '----- 画面の抑止

        Recordset = Nothing '----- レコードセット開放
        com_Recordset = Nothing '----- レコードセット開放（共用）

        Me.Hide() '----- 画面の開放

        '製品商談画面のパラメータ引継関数をCALL
        Call frmSY01.SY01_SetParam(CurID, "", "", "", "", m_bsnNo, "")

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
    'Private Sub grdSerchList_HeadClick(ByVal ColIndex As Short)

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
    '			sSortKey = "rpr_estdate" '----- ご商談日
    '		Case 4
    '			sSortKey = "rpr_estlmt" '----- 有効期限
    '		Case 5
    '			sSortKey = "rprtype" '----- 修理区分
    '		Case 6
    '			sSortKey = "statcd" '----- 商談ステータス
    '		Case 7
    '			sSortKey = "last_update" '----- 最終更新日時
    '	End Select

    '	If Recordset.Sort = sSortKey Then
    '		Recordset.Sort = sSortKey & " DESC" '----- 前回のソートキーと同じ場合は降順
    '	Else
    '		Recordset.Sort = sSortKey '----- 前回のソートキーと違う場合は昇順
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
    Private Sub grdSerchList_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdSerchList.KeyDown6

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdSerchList
            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    If IsLastCell(Me) = True Then
                        Call MoveFirstCell(grdSerchList)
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

    '--------------------------------------
    '概要
    '画面起動時のエラー処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/09/11  新規作成
    '--------------------------------------
    Private Sub errLoad()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        frmSY01.Enabled = True
        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    '概要
    'フォームロック設定処理
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2001/10/18  新規作成
    '--------------------------------------
    Private Sub setFormLock()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With Me

            '***** 画面項目の抑止
            .imtxtBsnNo.Enabled = False '----- ご商談番号
            .cboPicNm.Enabled = False '----- 担当者名
            .imtxtCstcd.Enabled = False '----- お客様コード
            .chkUesama.Enabled = False '----- 上様チェック
            .imtxtCstNm.Enabled = False '----- お客様名
            .imtxtCstKn.Enabled = False '----- お客様名フリガナ
            .imdatBsnDataF.Enabled = False '----- ご商談日(from)
            .imdatBsnDataT.Enabled = False '----- ご商談日(to)
            .imdatEstVlsLmtF.Enabled = False '----- 見積有効期限(from)
            .imdatEstVlsLmtT.Enabled = False '----- 見積有効期限(to)
            .cboRprType.Enabled = False '----- 修理区分
            .cboBsnStatus.Enabled = False '----- 商談ステータス
            'modified yukuta start
            .cboModel.Enabled = False '----- 機種
            .cboType.Enabled = False '----- タイプ
            .cboColor.Enabled = False '----- カラー
            .cboYear.Enabled = False '----- 年式
            'modified yukuta end

            '***** ボタン類の抑止
            .cmdHrdCpy.Enabled = False '----- ハードコピーボタン
            .cmdSerch.Enabled = False '----- 検索ボタン
            .cmdSelect.Enabled = False '----- 選択ボタン
            .cmdDelete.Enabled = False '----- 削除ボタン
            'modified yukuta start
            .cmdShohin.Enabled = False '----- 商品選択ボタン
            'modified yukuta end

            '***** グリッドの抑止
            .grdSerchList.Enabled = False '----- 検索結果

        End With

    End Sub

    'modified yukuta start
    '--------------------------------------
    '概要
    '商品選択ボタンクリック
    '商品選択画面へ遷移する
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '履歴
    '           2013/11/26   新規作成
    '--------------------------------------
    Private Sub btnShohin_Click() Handles cmdShohin.Click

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

        '===================
        '    引数の設定
        '===================
        '商品区分コード
        If cboGdsType.SelectedIndex <> -1 Then
            GdsDiv = CStr(cboGdsType.Tag(cboGdsType.SelectedIndex))
        End If
        '共通商品選択画面のパラメータ引継関数をCALL
        nFlg = ClassOBJ1.SH05_FormOpen(ClassOBJ, G_SysDb, G_WorkDb, CurID, "", "", "", "", "")

        '戻り値を判定
        If nFlg = SUCCESS Then
            '******************************
            '*     商品選択からの遷移     *
            '******************************
            If ClassOBJ1.o_Syohin_cd <> "" Then '***** 商品コードが引き継がれた場合
                ' 2016/11/22 START
                '商品区分・機種・タイプ・カラー・年式・ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
                SqlCommand = "SELECT gds_cd, gds_typecd, gds_model, gds_type, gds_clr, gds_year, gds_frmhed " & _
                             "FROM MTB_GDSINF " & _
                             "WHERE (gds_cd = " & CInt(ClassOBJ1.o_Syohin_cd) & ")"
                ' 2016/11/22 END

                'レコードセットのオープン
                nFlg = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", com_Recordset)

                '戻り値の判定
                Select Case nFlg
                    Case 1
                        'ゼロ件エラー
                        Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "btnShohin", "商品情報ＴＢＬオープンゼロ件エラー 戻り値=" & CStr(nFlg), New String() {G_SysDb.Errors(0).Description})
                        Call setFormLock() '----- 画面の抑止
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除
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

                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing
                        Exit Sub '----- 処理終了
                    Case 3
                        'その他エラー
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnShohin", "商品情報ＴＢＬオープンその他エラー 戻り値=" & CStr(nFlg), New String() {G_SysDb.Errors(0).Description})
                        Call setFormLock() '----- 画面の抑止
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除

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
                    If IsNull6(.Fields("gds_frmhed").Value) = False Then '***** ﾌﾚｰﾑﾅﾝﾊﾞｰHEADがNull以外
                        imtxtFrmHed.Text = .Fields("gds_frmhed").Value '----- ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
                    End If
                    ' 2016/11/22 END
                    .Close() '----- レコードセットクローズ（共用）
                End With
            End If
        End If

        '共通関数クラスオブジェクトの解放
        ClassOBJ = Nothing '----- 共通関数
        ClassOBJ1 = Nothing '----- 共通画面
        asm = Nothing
        asm1 = Nothing

        DoEvents6() '----- イベントのクリア
        Me.Enabled = True '----- 画面の抑止解除

    End Sub

    'modified yukuta end
End Class
