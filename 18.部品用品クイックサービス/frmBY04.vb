' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmBY04

	'フラグ(グリッド)
	Private Const NewBsn As Short = 0
	'新規商談
	Private Const OldBsn As Short = 1
	'過去商談
	Private Const OldBsnP As Short = 2
	'過去商談(パターン)

	'--------------------------------------
	' 概要
	' 閉じるボタンクリック時、フォームをアンロードする
	' 担当者
	' 三戸
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/08/28　新規作成
	'--------------------------------------
	Private Sub cmdDispEnd_Click() Handles cmdDispEnd.Click
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Unload6(Me)
		
		DoEvents6()
	End Sub

	'--------------------------------------------------------------
	' 概要
	' ハードコピーボタンクリック
	' ハードコピーを行う
	' 担当者
	' 製造担当者名   :永井
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'       2001/8/30
	'--------------------------------------------------------------
	Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short '----- 戻り値
		
		Me.Enabled = False
		
		RetVal = ZZ00_Com.com_prtScreenImage '----- ハードコピー関数呼び出し
		
		DoEvents6()
		Me.Enabled = True
	End Sub

	'--------------------------------------
	'概要
	'フォームロード時に画像の設定、およびコンボボックスの設定を行う
	'担当者
	'三戸
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'
	' 履歴
	'　　　2001/08/20　新規作成
	'　　　2001/09/27　修正
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim Index As Short 'DBグリッド列用
		Dim Ret As Short '結果値
		Dim PushBtn As Short '押下ボタン番号
        Dim SqlCommand As String 'SQL文
        Dim objCombo As Object 'コンボオブジェクト
        Dim SpaceFlg As Boolean 'コンボのスペース行設定フラグ
		
        On Error Resume Next
		Err.Clear()
		
		'------
		'初期化
		'------
        Ret = ZZ00_Com.com_initFlexGrid(grdSerchList, 11, 1, 0, 1)
		
		Call GridSet()
		
		'----------
		'画像セット
		'----------
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(cmdSerch, 2, "クイック売上の検索を行います。")
		Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "クイック売上を選択します。")
		Call ZZ00_Com.com_initSSCommand(cmdDispEnd, 7, "クイック売上検索を終了します。")
        'modified yukuta start
        Call ZZ00_Com.com_initSSCommand(cmdShohin, 3006, "商品を選択します。")
        'modified yukuta end

        '----------
        'コンボ作成
        '----------

        '担当者名
        objCombo = cboPicNm
        SqlCommand = "SELECT pic_cd, pic_nm FROM MTB_PICNM ORDER BY dsp_num"
        SpaceFlg = True

        'modified yukuta start
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, objCombo, , SpaceFlg)
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "担当者名コンボボックス作成エラー")
            Unload6(Me)
            Exit Sub
        End If
        'modified yukuta end

        '修理区分
        objCombo = cboRprType
        SqlCommand = "SELECT rprtype_cd, rprtype FROM MTB_RPRTYPE ORDER BY dsp_num"
        SpaceFlg = True

        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, objCombo, , SpaceFlg)
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "修理区分コンボボックス作成エラー")
            Unload6(Me)
            Exit Sub
        End If

        'modified yukuta start
        '商品区分
        SqlCommand = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE ORDER BY dsp_num"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboGdsType, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "商品区分コンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If

        '機種
        SqlCommand = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF GROUP BY gds_model"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboModel, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "機種コンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If

        'タイプ
        SqlCommand = "SELECT COUNT(gds_cd), gds_type FROM MTB_GDSINF GROUP BY gds_type"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboType, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "タイプコンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If

        'カラー
        SqlCommand = "SELECT COUNT(gds_cd), gds_clr FROM MTB_GDSINF GROUP BY gds_clr"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboColor, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "カラーコンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If

        '年式
        SqlCommand = "SELECT COUNT(gds_cd), gds_year " & "FROM MTB_GDSINF " & "GROUP BY gds_year"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboYear, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "年式コンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If
        'modified yukuta end

        ' 2016/11/22 START
        '登録番号(地区）
        SqlCommand = "SELECT rgtarea_cd,rgtarea " & "FROM MTB_RGTAREA " & "WHERE (del_flg = 0)"
        Ret = ZZ00_Com.com_setComboData(SysDB, SqlCommand, cboRgtArea, , True)
        '戻り値の判定
        If Ret <> 0 Then
            'システムエラー
            Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "Form_Load", "com_setComboData戻り値=" & CStr(Ret), "登録番号(地区）コンボ作成エラー")
            Unload6(Me)
            Exit Sub '----- 処理終了
        End If
        ' 2016/11/22 END

        '----------
        'ボタン設定
        '----------
        cmdSelect.Enabled = False

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    ' 概要
    ' 選択ボタンクリック処理
    ' 担当者
    ' 三戸
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '       2001/08/20  新規作成
    '       2004/12/16  修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
    '       2005/01/12  修正 SAGARA Ver4.0対応(調整項目a1)
    '       2005/01/18  修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub cmdSelect_Click() Handles cmdSelect.Click

        Dim PushBtn As Short '押下ボタン番号
        Dim sSyodanNo As String = "" '商談番号
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値
        Dim i As Short 'カウンタ
        Dim str As String = "" '月締年月日
        Dim SSum As String = "" '小計

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '-----------
        '上書確認MSG
        '-----------
        Ret = ZZ00_Com.com_showMessage("K000Q05", Me.hWnd, PushBtn)
        Select Case PushBtn
            Case MsgBoxResult.No
                Unload6(Me)
                Exit Sub
            Case MsgBoxResult.Cancel '「ｷｬﾝｾﾙ」ボタンクリック
                Exit Sub
        End Select

        '--------
        '情報取得
        '--------
        sSyodanNo = grdSerchList.TextMatrix(grdSerchList.Row, 0)

        '-------------------
        '修理情報取得SQL生成
        '-------------------
        sSql = "SELECT * FROM "
        sSql &= "(TTB_RPRSTD LEFT JOIN TTB_CSTSTD ON TTB_RPRSTD.cst_cd = TTB_CSTSTD.cst_cd)"
        sSql &= " LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd"
        sSql = sSql & " WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        Select Case Ret
            Case cERROTHER, cNODATA
                Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
                cmdSelect.Enabled = False
                cmdSerch.Enabled = False
                cmdDispEnd.Enabled = True
                Exit Sub
        End Select

        With rs
            gInfo.cst_cd = ChangeString(ByVal6(.Fields("TTB_CSTSTD.cst_cd").Value)) 'お客様コード
            gInfo.pic_cd = ChangeNumber(ByVal6(.Fields("TTB_RPRSTD.pic_cd").Value)) '担当者コード
            gInfo.cst_fstname = ChangeString(ByVal6(.Fields("cst_fstname1").Value)) 'お客様姓
            gInfo.cst_lstname = ChangeString(ByVal6(.Fields("cst_lstname1").Value)) 'お客様名
            '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            gInfo.cst_fstkana = ChangeString(ByVal6(.Fields("cst_fstname2").Value)) 'お客様姓カナ
            gInfo.cst_lstkana = ChangeString(ByVal6(.Fields("cst_lstname2").Value)) 'お客様名カナ
            '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
            gInfo.cst_zip = ChangeString(ByVal6(.Fields("cst_zip").Value)) '郵便番号
            gInfo.cst_addr1 = ChangeString(ByVal6(.Fields("cst_addr1").Value)) '住所１（県市区町村
            gInfo.cst_addr2 = ChangeString(ByVal6(.Fields("cst_addr2").Value)) '住所２（番地）
            gInfo.cst_addr3 = ChangeString(ByVal6(.Fields("cst_addr3").Value)) '住所３（マンション）
            gInfo.cst_tel = ChangeString(ByVal6(.Fields("cst_tel").Value)) '電話番号

            gInfo.cst_conm = ChangeString(.Fields("cst_conm").Value) '会社名
            gInfo.cst_cotel = ChangeString(.Fields("cst_cotel").Value) '勤務先電話番号
            gInfo.cst_mobile = ChangeString(.Fields("cst_mobile").Value) '携帯電話番号

            gInfo.syuri_kbn_cd = ChangeString(.Fields("rpr_typecd").Value) '修理区分
            gInfo.syuri_naiyou = ChangeString(.Fields("rpr_usedcd").Value) '修理内容
            gInfo.gds_maker_cd = ChangeString(.Fields("make_cd").Value) 'メーカーコード
            gInfo.gds_kbn = ChangeString(.Fields("gds_grpcd").Value) '商品区分
            gInfo.gds_model = ChangeString(.Fields("gds_model").Value) '商品機種
            gInfo.gds_type = ChangeString(.Fields("gds_type").Value) '商品タイプ
            gInfo.gds_clr = ChangeString(.Fields("gds_clr").Value) '商品カラー
            gInfo.gds_year = ChangeString(.Fields("gds_year").Value) '年式
            gInfo.hm_model = ChangeString(.Fields("hm_model").Value) '社内機種
            gInfo.hm_type = ChangeString(.Fields("hm_type").Value) '社内タイプ
            gInfo.hm_hes = ChangeString(.Fields("hm_hes").Value) 'HES名
            gInfo.gds_frmhed = ChangeString(.Fields("gds_frmhed").Value) 'フレームナンバーHEAD
            gInfo.gds_frmno = ChangeString(.Fields("gds_frmno").Value) 'フレームナンバー
            gInfo.gds_ted = ChangeString(.Fields("gds_ted").Value) '排気量
            gInfo.gds_milarge = ChangeString(.Fields("gds_mirage").Value) '走行距離
            gInfo.gds_rgtarea = ChangeString(.Fields("gds_rgtarea").Value) '登録番号(地区)
            gInfo.gds_rgtkana = ChangeString(.Fields("gds_rgtkana").Value) '登録番号(かな)
            gInfo.gds_rgtno = ChangeString(.Fields("gds_rgtno").Value) '登録番号(番号)
            If IsNull6(.Fields("gds_rgtfstdate").Value) = True Then
                gInfo.gds_rgtfstdate = vbNullString '初年度登録年月日
            Else
                gInfo.gds_rgtfstdate = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '初年度登録年月日
            End If
            If IsNull6(.Fields("gds_motlmt").Value) = True Then
                gInfo.gds_motlmt = vbNullString '車検期限
            Else
                gInfo.gds_motlmt = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '車検期限
            End If
            If IsNull6(.Fields("gds_chkdate").Value) = True Then
                gInfo.gds_chkdate = vbNullString '次回点検年月日
            Else
                gInfo.gds_chkdate = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '次回点検年月日
            End If

            gInfo.status = ChangeString(.Fields("bsn_statcd").Value) 'ステータス
            gInfo.syodan_no = ChangeString(.Fields("bsn_cd").Value) '商談番号
            If CStr(.Fields("rpr_qcktypecd").Value) = "1" Then
                gInfo.siharai_genkin = False
                gInfo.siharai_urikake = True
            Else
                gInfo.siharai_genkin = True
                gInfo.siharai_urikake = False
            End If
            If IsNull6(.Fields("rpr_selldate").Value) = True Then
                gInfo.uriage_day = vbNullString '売上日
            Else
                gInfo.uriage_day = Format6(.Fields("rpr_selldate").Value, "YYYY/MM/DD") '売上日
            End If
            gInfo.mny_total = ChangeString(.Fields("bill_amt").Value) 'ご請求金額
            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            gInfo.mny_hikazei_sum = ChangeNumber(.Fields("notx_amt").Value) '非課税対象合計
            gInfo.mny_syouhi_zei = ChangeNumber(.Fields("tax").Value) '消費税

            gInfo.mny_kazei_sum = ChangeNumber(.Fields("tax_amt").Value) + ChangeNumber(.Fields("tax_tax_amt").Value) '課税対象合計(税込)
            gInfo.mny_NTaxKazei_sum = ChangeNumber(.Fields("tax_amt").Value) '課税対象合計(税抜)

            gInfo.mny_buhin = ChangeNumber(.Fields("parts").Value) + ChangeNumber(.Fields("tax_parts").Value) '部品代(税込)
            gInfo.mny_NTaxBuhin = ChangeNumber(.Fields("parts").Value) '部品代(税抜)

            gInfo.mny_youhin = ChangeNumber(.Fields("item").Value) + ChangeNumber(.Fields("tax_item").Value) '用品代(税込)
            gInfo.mny_NTaxYouhin = ChangeNumber(.Fields("item").Value) '用品代(税抜)

            gInfo.mny_yusi = ChangeNumber(.Fields("oil").Value) + ChangeNumber(.Fields("tax_oil").Value) '油脂代(税込)
            gInfo.mny_NTaxYusi = ChangeNumber(.Fields("oil").Value) '油脂代(税抜)

            gInfo.mny_koutin = ChangeNumber(.Fields("lcharge").Value) + ChangeNumber(.Fields("tax_lcharge").Value) '工賃(税込)
            gInfo.mny_NTaxKoutin = ChangeNumber(.Fields("lcharge").Value) '工賃(税抜)

            gInfo.mny_A_buyouhin = ChangeNumber(.Fields("parts_tax").Value) + ChangeNumber(.Fields("tax_parts_tax").Value) '部用品合計(課税)(税込)
            gInfo.mny_NTaxA_buyouhin = ChangeNumber(.Fields("parts_tax").Value) '部用品合計(課税)(税抜)

            gInfo.mny_A_touroku = ChangeNumber(.Fields("gds_expstx_tax").Value) + ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '登録諸費用(課税)(税込)
            gInfo.mny_NTaxA_touroku = ChangeNumber(.Fields("gds_expstx_tax").Value) '登録諸費用(課税)(税抜)

            gInfo.mny_A_tyousei = ChangeNumber(.Fields("rpr_dsct").Value) + ChangeNumber(.Fields("tax_rpr_dsct").Value) '調整額(課税)(税込)
            gInfo.mny_NTaxA_tyousei = ChangeNumber(.Fields("rpr_dsct").Value) '調整額(課税)(税抜)

            gInfo.mny_B_buyouhin = ChangeNumber(.Fields("parts_notx").Value) '部用品合計(非課税)
            gInfo.mny_B_touroku = ChangeNumber(.Fields("gds_expstx_notx").Value) '登録諸費用(非課税)

            '消費税額
            gInfo.mny_TaxTaxAmt = ChangeNumber(.Fields("tax_tax_amt").Value) '課税対象合計
            gInfo.mny_TaxParts = ChangeNumber(.Fields("tax_parts").Value) '部品代
            gInfo.mny_TaxItem = ChangeNumber(.Fields("tax_item").Value) '用品代
            gInfo.mny_TaxOil = ChangeNumber(.Fields("tax_oil").Value) '油脂代
            gInfo.mny_TaxLcharge = ChangeNumber(.Fields("tax_lcharge").Value) '工賃計
            gInfo.mny_TaxPartsItem = ChangeNumber(.Fields("tax_parts_tax").Value) '部用品合計
            gInfo.mny_TaxGdsExpstx = ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '登録諸費用
            gInfo.mny_TaxRprDsct = ChangeNumber(.Fields("tax_rpr_dsct").Value) '調整額

            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            gInfo.memo = ChangeString(.Fields("gds_memo").Value) 'メモ

            gWK_CstCD = gInfo.cst_cd 'お客様コード
            gWK_PicCD = gInfo.pic_cd '担当者コード
            gWK_hmModel = gInfo.hm_model '社内機種
            gWK_hmType = gInfo.hm_type '社内タイプ
            gWK_hmHES = gInfo.hm_hes 'HES名
            gWK_CtlgCtglyCD = gInfo.cat_ctgcd 'カタログカテゴリコード
            gWK_StorCtglyCD = gInfo.store_ctgcd '自店カテゴリコード

            If IsNull6(.Fields("rpr_totaldate").Value) = True Then
                str = vbNullString
            Else
                str = Format6(.Fields("rpr_totaldate").Value, "YYYYMMDD")
            End If

            '再計算用構造体
            gMoneyInfo.mny_total = ChangeString(.Fields("bill_amt").Value) '----- ご請求金額
            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            gMoneyInfo.mny_buhin = ChangeNumber(.Fields("parts").Value) + ChangeNumber(.Fields("tax_parts").Value) '----- 部品代(税込)
            gMoneyInfo.mny_NTaxBuhin = ChangeNumber(.Fields("parts").Value) '----- 部品代(税抜)

            gMoneyInfo.mny_youhin = ChangeNumber(.Fields("item").Value) + ChangeNumber(.Fields("tax_item").Value) '----- 用品代(税込)
            gMoneyInfo.mny_NTaxYouhin = ChangeNumber(.Fields("item").Value) '----- 用品代(税抜)

            gMoneyInfo.mny_yusi = ChangeNumber(.Fields("oil").Value) + ChangeNumber(.Fields("tax_oil").Value) '----- 油脂代(税込)
            gMoneyInfo.mny_NTaxYusi = ChangeNumber(.Fields("oil").Value) '----- 油脂代(税抜)

            gMoneyInfo.mny_koutin = ChangeNumber(.Fields("lcharge").Value) + ChangeNumber(.Fields("tax_lcharge").Value) '----- 工賃(税込)
            gMoneyInfo.mny_NTaxKoutin = ChangeNumber(.Fields("lcharge").Value) '----- 工賃(税抜)

            gMoneyInfo.mny_A_touroku = ChangeNumber(.Fields("gds_expstx_tax").Value) + ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '----- 登録諸費用(課税)(税込)
            gMoneyInfo.mny_NTaxA_touroku = ChangeNumber(.Fields("gds_expstx_tax").Value) '----- 登録諸費用(課税)(税抜)

            gMoneyInfo.mny_A_tyousei = ChangeNumber(.Fields("rpr_dsct").Value) + ChangeNumber(.Fields("tax_rpr_dsct").Value) '----- 調整額(課税)(税込)
            gMoneyInfo.mny_NTaxA_tyousei = ChangeNumber(.Fields("rpr_dsct").Value) '----- 調整額(課税)(税抜)

            gMoneyInfo.mny_A_buyouhin = ChangeNumber(.Fields("parts_tax").Value) + ChangeNumber(.Fields("tax_parts_tax").Value) '----- 部用品合計(課税)(税込)
            gMoneyInfo.mny_NTaxA_buyouhin = ChangeNumber(.Fields("parts_tax").Value) '----- 部用品合計(課税)(税抜)

            gMoneyInfo.mny_kazei_sum = ChangeNumber(.Fields("tax_amt").Value) + ChangeNumber(.Fields("tax_tax_amt").Value) '----- 課税対象合計(税込)
            gMoneyInfo.mny_NTaxKazei_sum = ChangeNumber(.Fields("tax_amt").Value) '----- 課税対象合計(税抜)

            gMoneyInfo.mny_B_buyouhin = ChangeNumber(.Fields("parts_notx").Value) '----- 部用品合計（非課税）
            gMoneyInfo.mny_B_touroku = ChangeNumber(.Fields("gds_expstx_notx").Value) '----- 登録諸費用（非課税）

            '消費税額
            gMoneyInfo.mny_TaxTaxAmt = ChangeNumber(.Fields("tax_tax_amt").Value) '----- 課税対象合計
            gMoneyInfo.mny_TaxParts = ChangeNumber(.Fields("tax_parts").Value) '----- 部品代
            gMoneyInfo.mny_TaxItem = ChangeNumber(.Fields("tax_item").Value) '----- 用品代
            gMoneyInfo.mny_TaxOil = ChangeNumber(.Fields("tax_oil").Value) '----- 油脂代
            gMoneyInfo.mny_TaxLcharge = ChangeNumber(.Fields("tax_lcharge").Value) '----- 工賃計
            gMoneyInfo.mny_TaxPartsItem = ChangeNumber(.Fields("tax_parts_tax").Value) '----- 部用品合計
            gMoneyInfo.mny_TaxGdsExpstx = ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '----- 登録諸費用
            gMoneyInfo.mny_TaxRprDsct = ChangeNumber(.Fields("tax_rpr_dsct").Value) '----- 調整額
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            gMoneyInfo.mny_hikazei_sum = ChangeNumber(.Fields("notx_amt").Value) '----- 非課税対象合計
            gMoneyInfo.mny_syouhi_zei = ChangeNumber(.Fields("tax").Value) '----- 消費税

        End With

        '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
        '----------
        '担当者取得
        '----------
        Ret = frmBY01.getPicNM(OldBsn, ChangeNumber(ByVal6(rs.Fields("TTB_RPRSTD.pic_cd").Value)))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '------------
        '商品区分取得
        '------------
        Ret = frmBY01.getGdsType(OldBsn, ChangeString(rs.Fields("gds_grpcd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '------------
        'メーカー取得
        '------------
        Ret = frmBY01.getMakerNM(OldBsn, ChangeString(rs.Fields("make_cd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '------------
        '登録番号取得
        '------------
        Ret = frmBY01.getRgtArea(OldBsn, ChangeString(rs.Fields("gds_rgtarea").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '------------
        '修理区分取得
        '------------
        Ret = frmBY01.getRprTyp(OldBsn, ChangeString(rs.Fields("rpr_typecd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '------------
        '修理内容取得
        '------------
        Ret = frmBY01.getRprCont()
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSelect")
            cmdSelect.Enabled = False
            cmdSerch.Enabled = False
            cmdDispEnd.Enabled = True
            Exit Sub
        End If

        '--------
        '親画面グリッド設定
        '--------
        Call frmBY01.setFlexgrd(OldBsn)
        '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********

        '-----------
        '明細SQL生成
        '-----------
        sSql = "SELECT * FROM DTB_RPRSTDDTL WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & " ORDER BY dsp_num" 'SQL文(修理商談パターン明細TBL)

        '-------
        'SQL実行
        '-------
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, "", rs)
        Select Case Ret
            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "cmdSelect", "BY04")
                Me.Enabled = True
                Exit Sub

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY04", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                Me.Enabled = True
                Exit Sub

            Case cNODATA
                Unload6(Me)
                Exit Sub
        End Select

        '--------
        '画面設定
        '--------
        rs.MoveFirst()

        '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '自動計算不可にする
        m_blnCalcFlg = False
        '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        With frmBY01.grdMeisai
            .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
            ' MODIFIED NINOMIYA
            .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
            For i = 0 To rs.RecordCount - 1
                .TextMatrix(i + 1, cSEIBI_NAIYOU) = rs.Fields("parts_wrknm").Value
                .TextMatrix(i + 1, cBUHIN_NO) = rs.Fields("parts_no").Value
                .TextMatrix(i + 1, cBUNRUI) = rs.Fields("group_cd").Value
                .TextMatrix(i + 1, cSAGYOU) = rs.Fields("wrktype_cd").Value
                '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .TextMatrix(i + 1, cTANKA) = rs.Fields("prc").Value + rs.Fields("tax_prc").Value    '単価(税込)
                .TextMatrix(i + 1, cNTAX_TANKA) = rs.Fields("prc").Value    '単価(税抜)
                .TextMatrix(i + 1, cCOUNT) = rs.Fields("cnt").Value '数量
                .TextMatrix(i + 1, cKOUSU) = rs.Fields("hour").Value    '工数
                .TextMatrix(i + 1, cKOUTIN) = rs.Fields("lcharge").Value + rs.Fields("tax_lcharge").Value '工賃(税込)
                .TextMatrix(i + 1, cKAZEI) = rs.Fields("tax_typecd").Value '非課税
                .TextMatrix(i + 1, cNTAX_KOUTIN) = rs.Fields("lcharge").Value '工賃(税抜)
                .TextMatrix(i + 1, cSYOHI_TANKA) = rs.Fields("tax_prc").Value '消費税(単価)
                .TextMatrix(i + 1, cSYOHI_KOUTIN) = rs.Fields("tax_lcharge").Value '消費税(工賃)
                '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                Call frmBY01.CalcSmallSum(ByVal6(.TextMatrix(i + 1, cTANKA)), ByVal6(.TextMatrix(i + 1, cCOUNT)), ByVal6(.TextMatrix(i + 1, cKOUSU)), ByVal6(.TextMatrix(i + 1, cKOUTIN)), SSum)
                .TextMatrix(i + 1, cSMALL_SUM) = SSum
                rs.MoveNext()
            Next
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

            '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********
            '**************************
            '非課税チェックに初期値０投入
            '**************************
            For i = 1 To .Rows - 1
                If .TextMatrix(i, cKAZEI) <> -1 Then
                    .TextMatrix(i, cKAZEI) = 0
                End If
            Next
            '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********

            ' $TODO: CELL->TEXTMATRIX: gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

            '再計算用構造体（明細グリッド）
            ' $TODO: CELL->TEXTMATRIX: gMoneyInfo.mny_meisai = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            gMoneyInfo.mny_meisai = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

        End With

        '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '自動計算可能にする
        m_blnCalcFlg = True
        '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '----------
        '親画面表示
        '----------
        Call frmBY01.ScreenSet()

        '********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********

        Call frmBY01.setBY01Title() 'frmBY01のタイトル設定

        '********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

        If str = vbNullString Then
            With frmBY01
                '********************<<↓↓修正開始　2001/12/05　三戸↓↓>>********************
                '*********
                '抑止の設定
                '*********
                .optSiharai(0).Enabled = True 'オプションボタン(現金)
                .optSiharai(1).Enabled = True 'オプションボタン(売掛)
                .imdatUriage.Enabled = True '売上日
                .drpTantou.Enabled = True '担当者
                .drpSyohin.Enabled = True '商品区分
                .drpMaker.Enabled = True 'メーカー
                .cmbKisyu.Enabled = True '機種
                .cmbType.Enabled = True 'タイプ
                .cmbColor.Enabled = True 'カラー
                .cmbNensiki.Enabled = True '年式
                .imnumHaiki.Enabled = True '排気量
                .imnumSkKyori.Enabled = True '走行距離
                .imtxtFNoHead.Enabled = True 'フレームナンバーヘッド
                .imtxtFNoTail.Enabled = True 'フレームナンバー
                .cmbTrkNoTiku.Enabled = True '登録番号(地区)
                .imtxtTrkNoKana.Enabled = True '登録番号(カナ)
                .imtxtTrkNoNum.Enabled = True '登録番号(番号)
                .drpSyriKbn.Enabled = True '修理区分
                .cmbSyriNaiyo.Enabled = True '修理内容
                .imdatSyonendo.Enabled = True '初年度登録
                .imdatSyaken.Enabled = True '車検期限
                .imdatJkTenken.Enabled = True '次回点検
                .imnumMoneyTotal.Enabled = True 'ご請求金額
                .imnumMoney07.Enabled = True '課税　調整額⑦
                .grdMeisai.Editable = VSFlex7.EditableSettings.flexEDKbd
                .grdMeisai.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
                .imtxtMemo.Enabled = True 'メモ欄

                .btnCstSelect.Enabled = True 'お客様情報取得ボタン
                .btnGdsSelect.Enabled = True '商品選択ボタン
                .btnGenSelect.Enabled = True '現有車選択ボタン
                .btnClear.Enabled = True 'クリアボタン
                .btnDelMeisai.Enabled = True '売上明細一行削除ボタン
                '/////修正 2014/11/06 中村 2014年度改善対応_S /////
                .btnGetEst.Enabled = True '見積取込ボタン
                .btnAddRow.Enabled = True '一行追加ボタン
                '/////修正 2014/11/06 中村 2014年度改善対応_E /////
                '/////修正 2002/11/08 橋本 Ver2.01 調整項目No302対応_S /////
                .btnAllDelMeisai.Enabled = True '売上明細全行削除ボタン
                '/////修正 2002/11/08 橋本 Ver2.01 調整項目No302対応_E /////
                .btnPtnYobidasi.Enabled = True '売上パターン呼出ボタン
                .btnPtnTouroku.Enabled = True '売上パターン登録ボタン
                .btnQukKensaku.Enabled = True 'クイック売上検索ボタン
                .btnDenpyou.Enabled = True '売上伝票印刷ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                If gInfo.str_eJibaiFlg = "2" Then
                    .btneJIBAI_MENU.Visible = True 'e-JIBAI起動ボタン
                    .btneJIBAI_JIBAI.Visible = True 'e-JIBAI接続ボタン
                End If
                .btneJIBAI_MENU.Enabled = True 'e-JIBAI起動ボタン
                .btneJIBAI_JIBAI.Enabled = True 'e-JIBAI接続ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
                .btnReCalc(0).Enabled = False '再計算ボタン
                .btnReCalc(0).Visible = False '再計算ボタン（非表示）
                .btnReCalc(1).Enabled = True '合計計算ボタン
                .btnReCalc(1).Visible = True '合計計算ボタン（表示）
                .btnReCalc(2).Enabled = True '調整額計算ボタン
                .btnReCalc(2).Visible = True '調整額計算ボタン（表示）
                '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
                .btnDelUriage.Enabled = True '売上削除ボタン
                .btnUriageTouroku.Enabled = True '売上登録ボタン
                .btnMenuBack.Enabled = True 'メニューに戻るボタン

                '********
                '3Dの設定
                '********
                .imdatUriage.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '売上日
                .drpTantou.FlatStyle = FlatStyle.Standard '担当者
                .drpSyohin.FlatStyle = FlatStyle.Standard '商品区分
                .drpMaker.FlatStyle = FlatStyle.Standard 'メーカー
                .cmbKisyu.FlatStyle = FlatStyle.Standard '機種
                .cmbType.FlatStyle = FlatStyle.Standard 'タイプ
                .cmbColor.FlatStyle = FlatStyle.Standard 'カラー
                .cmbNensiki.FlatStyle = FlatStyle.Standard '年式
                .imnumHaiki.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '排気量
                .imnumSkKyori.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '走行距離
                .imtxtFNoHead.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバーヘッド
                .imtxtFNoTail.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバー
                .cmbTrkNoTiku.FlatStyle = FlatStyle.Standard '登録番号(地区)
                .imtxtTrkNoKana.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '登録番号(カナ)
                .imtxtTrkNoNum.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '登録番号(番号)
                .drpSyriKbn.FlatStyle = FlatStyle.Standard '修理区分
                .cmbSyriNaiyo.FlatStyle = FlatStyle.Standard '修理内容
                .imdatSyonendo.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '初年度登録
                .imdatSyaken.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '車検期限
                .imdatJkTenken.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '次回点検
                .imnumMoneyTotal.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'ご請求金額
                .imnumMoney07.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '課税　調整額⑦
                .imtxtMemo.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'メモ欄
            End With
        Else
            With frmBY01
                '**********
                '抑止の設定
                '**********
                .optSiharai(0).Enabled = False 'オプションボタン(現金)
                .optSiharai(1).Enabled = False 'オプションボタン(売掛)
                .imdatUriage.Enabled = False '売上日
                .drpTantou.Enabled = False '担当者
                .drpSyohin.Enabled = False '商品区分
                .drpMaker.Enabled = False 'メーカー
                .cmbKisyu.Enabled = False '機種
                .cmbType.Enabled = False 'タイプ
                .cmbColor.Enabled = False 'カラー
                .cmbNensiki.Enabled = False '年式
                .imnumHaiki.Enabled = False '排気量
                .imnumSkKyori.Enabled = False '走行距離
                .imtxtFNoHead.Enabled = False 'フレームナンバーヘッド
                .imtxtFNoTail.Enabled = False 'フレームナンバー
                .cmbTrkNoTiku.Enabled = False '登録番号(地区)
                .imtxtTrkNoKana.Enabled = False '登録番号(カナ)
                .imtxtTrkNoNum.Enabled = False '登録番号(番号)
                .drpSyriKbn.Enabled = False '修理区分
                .cmbSyriNaiyo.Enabled = False '修理内容
                .imdatSyonendo.Enabled = False '初年度登録
                .imdatSyaken.Enabled = False '車検期限
                .imdatJkTenken.Enabled = False '次回点検
                .imnumMoneyTotal.Enabled = False 'ご請求金額
                .imnumKazeiSum.Enabled = False '課税対象合計
                .imnumHiKazeiSum.Enabled = False '非課税対象合計
                .imnumMoney01.Enabled = False '部品代①
                .imnumMoney02.Enabled = False '用品代②
                .imnumMoney03.Enabled = False '油脂代③
                .imnumMoney04.Enabled = False '工賃④
                .imnumMoney05.Enabled = False '課税　部用品合計⑤
                .imnumMoney06.Enabled = False '課税　登録諸費用⑥
                .imnumMoney07.Enabled = False '課税　調整額⑦
                .imnumMoney08.Enabled = False '非課税　部用品合計⑧
                .imnumMoney09.Enabled = False '非課税　登録諸費用⑨
                .imnumMoney10.Enabled = False '課税対象合計⑩
                .imnumMoney11.Enabled = False '課税対象合計⑪
                .imnumMoney12.Enabled = False '消費税⑫
                '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .imnumNotTaxMoney01.Enabled = False '部品代①(税抜)
                .imnumNotTaxMoney02.Enabled = False '用品代②(税抜)
                .imnumNotTaxMoney03.Enabled = False '油脂代③(税抜)
                .imnumNotTaxMoney04.Enabled = False '工賃④(税抜)
                .imnumNotTaxMoney05.Enabled = False '部用品合計⑤(税抜)
                .imnumNotTaxMoney06.Enabled = False '登録諸費用⑥(税抜)
                .imnumChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税込)
                .imnumNotTaxChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
                .imnumNotTaxKazeiSum.Enabled = False '課税対象合計⑩(税抜)
                '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                .grdMeisai.Editable = VSFlex7.EditableSettings.flexEDNone
                'modified yukuta
                '.grdMeisai.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
                .grdMeisai.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
                .imtxtMemo.Enabled = False 'メモ欄

                .btnCstSelect.Enabled = False 'お客様情報取得ボタン
                .btnGdsSelect.Enabled = False '商品選択ボタン
                .btnGenSelect.Enabled = False '現有車選択ボタン
                .btnClear.Enabled = True 'クリアボタン
                .btnDelMeisai.Enabled = False '売上明細一行削除ボタン
                '/////修正 2014/11/06 中村 2014年度改善対応_S /////
                .btnGetEst.Enabled = False '見積取込ボタン
                .btnAddRow.Enabled = False '一行追加ボタン
                '/////修正 2014/11/06 中村 2014年度改善対応_E /////
                '/////修正 2002/11/08 橋本 Ver2.01 調整項目No302対応_S /////
                .btnAllDelMeisai.Enabled = False '売上明細全行削除ボタン
                '/////修正 2002/11/08 橋本 Ver2.01 調整項目No302対応_E /////
                .btnPtnYobidasi.Enabled = False '売上パターン呼出ボタン
                .btnPtnTouroku.Enabled = False '売上パターン登録ボタン
                .btnQukKensaku.Enabled = True 'クイック売上検索ボタン
                .btnDenpyou.Enabled = True '売上伝票印刷ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                .btneJIBAI_MENU.Enabled = False 'e-JIBAI起動ボタン
                .btneJIBAI_JIBAI.Enabled = False 'e-JIBAI接続ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
                .btnReCalc(0).Enabled = False '再計算ボタン
                .btnReCalc(0).Visible = False '再計算ボタン（非表示）
                .btnReCalc(1).Enabled = False '合計計算ボタン
                .btnReCalc(1).Visible = True '合計計算ボタン（表示）
                .btnReCalc(2).Enabled = False '調整額計算ボタン
                .btnReCalc(2).Visible = True '調整額計算ボタン（表示）
                '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
                .btnDelUriage.Enabled = False '売上削除ボタン
                .btnUriageTouroku.Enabled = False '売上登録ボタン
                .btnMenuBack.Enabled = True 'メニューに戻るボタン

                '********
                '3Dの設定
                '********
                .imdatUriage.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '売上日
                .drpTantou.FlatStyle = FlatStyle.Flat '担当者
                .drpSyohin.FlatStyle = FlatStyle.Flat '商品区分
                .drpMaker.FlatStyle = FlatStyle.Flat 'メーカー
                .cmbKisyu.FlatStyle = FlatStyle.Flat '機種
                .cmbType.FlatStyle = FlatStyle.Flat 'タイプ
                .cmbColor.FlatStyle = FlatStyle.Flat 'カラー
                .cmbNensiki.FlatStyle = FlatStyle.Flat '年式
                .imnumHaiki.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '排気量
                .imnumSkKyori.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '走行距離
                .imtxtFNoHead.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバーヘッド
                .imtxtFNoTail.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバー
                .cmbTrkNoTiku.FlatStyle = FlatStyle.Flat '登録番号(地区)
                .imtxtTrkNoKana.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '登録番号(カナ)
                .imtxtTrkNoNum.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '登録番号(番号)
                .drpSyriKbn.FlatStyle = FlatStyle.Flat '修理区分
                .cmbSyriNaiyo.FlatStyle = FlatStyle.Flat '修理内容
                .imdatSyonendo.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '初年度登録
                .imdatSyaken.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '車検期限
                .imdatJkTenken.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '次回点検
                .imnumMoneyTotal.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'ご請求金額
                .imnumMoney07.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '課税　調整額⑦
                .imtxtMemo.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'メモ欄
                '********************<<↑↑修正開始　2001/12/05　三戸↑↑>>********************
            End With
        End If

        gReCalcMode = cRECALC_DONE 'ステータスを再計算済にする

        '********************<<↓↓　新規追加開始 2001/11/19 三戸　↓↓>>********************

        With frmBY01.grdMeisai 'グリッドのフォーカスをトップに設定
            .TopRow = 1
            .Row = 1
            .Col = 0
        End With

        '********************<<↑↑　新規追加終了 2001/11/19 三戸　↑↑>>********************

        '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
        ' MODIFIED esaki
        frmBY01.ssatBY01.SelectedTab = frmBY01.ssatBY01.TabPages(2)
        '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Unload6(Me)

    End Sub

    '--------------------------------------
    ' 概要
    ' 検索ボタンクリック処理
    ' 担当者
    ' 三戸
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/08/20　新規作成
    '--------------------------------------
    Private Sub cmdSerch_Click() Handles cmdSerch.Click

        Dim SqlCommand As String = "" 'SQL文
        Dim SqlSort As String = "" 'SORT文
        Dim cstcd As String = "" 'お客様コード
        Dim PushBtn As Short '押下ボタン番号
        Dim Errcd As Integer 'Err.no
        Dim Ret As Short '戻り値
        Dim Cnt As Integer 'カウンタ
        Dim SrcCnt As Integer '検索件数
        'modified yukuta
        Dim strWork As String

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '自画面抑止
        Me.Enabled = False

        'modified yukuta start
        '入力チェック
        '商品機種
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboModel.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_Com.com_showMessage("SH02E03", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboModel.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '商品タイプ
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboType.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_Com.com_showMessage("SH02E04", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboType.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '商品カラー
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboColor.Text) > 30 Then '***** ３０バイト以上の場合
            Call ZZ00_Com.com_showMessage("SH02E05", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboColor.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        '年式
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboYear.Text) > 8 Then '***** ８バイト以上の場合
            Call ZZ00_Com.com_showMessage("SH02E06", Me.hWnd, PushBtn) '----- メッセージ表示
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            cboYear.Focus() '----- フォーカスセット
            Exit Sub '----- 処理終了
        End If

        'SQL作成
        SqlCommand = "SELECT "
        SqlCommand &= "TTB_RPRSTD.bsn_cd,"
        SqlCommand &= "MTB_PICNM.pic_nm,"
        SqlCommand &= "TTB_CSTSTD.cst_fstname1 + '　' + IIF(IsNull(TTB_CSTSTD.cst_lstname1), '', TTB_CSTSTD.cst_lstname1) AS CstName, "
        SqlCommand &= "TTB_RPRSTD.rpr_selldate,"
        SqlCommand &= "TTB_RPRSTD.bill_amt,"
        SqlCommand &= "MTB_GDSTYPE.gds_grpnm,"
        SqlCommand &= "TTB_RPRSTD.gds_model,"
        SqlCommand &= "TTB_RPRSTD.gds_type,"
        SqlCommand &= "TTB_RPRSTD.gds_clr,"
        SqlCommand &= "TTB_RPRSTD.gds_year,"
        SqlCommand &= "MTB_RPRTYPE.rprtype "
        SqlCommand &= "FROM "
        SqlCommand &= "(((TTB_RPRSTD LEFT JOIN MTB_PICNM ON TTB_RPRSTD.pic_cd = MTB_PICNM.pic_cd)"
        SqlCommand &= " LEFT JOIN TTB_CSTSTD ON TTB_RPRSTD.cst_cd = TTB_CSTSTD.cst_cd)"
        SqlCommand &= " LEFT JOIN MTB_RPRTYPE ON TTB_RPRSTD.rpr_typecd  = MTB_RPRTYPE.rprtype_cd)"
        SqlCommand &= " LEFT JOIN MTB_GDSTYPE ON TTB_RPRSTD.gds_grpcd = MTB_GDSTYPE.gds_grpcd "
        SqlCommand &= " WHERE TTB_RPRSTD.del_flg = 0 "
        SqlCommand &= " AND TTB_RPRSTD.bsn_statcd=" & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & " "
        'modified yukuta end

        '--------
        '条件作成
        '--------

        '【ご商談番号】
        With imtxtBsnNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.bsn_cd =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.bsn_cd LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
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
                        SqlCommand = SqlCommand & " AND (TTB_RPRSTD.cst_cd =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                    Else
                        SqlCommand = SqlCommand & " AND (TTB_RPRSTD.cst_cd LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                    End If
                End If
            End With

            '【お客様名】
            With imtxtCstNm
                If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 + IIF(TTB_CSTSTD.cst_lstname1 IS NULL,'','　' + TTB_CSTSTD.cst_lstname1) = " & ZZ00_Com.com_convSQL(.Text) & ") "
                        strWork = "*" & .Text & "*"
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(strWork) & ") "
                    Else
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 + IIF(TTB_CSTSTD.cst_lstname1 IS NULL,'','　' + TTB_CSTSTD.cst_lstname1) LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname1 LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                        'modified yukuta end
                    End If
                End If
            End With

            '【お客様名フリガナ】
            With imtxttCstKn
                If Trim(.Text) <> "" Then
                    If InStr(.Text, "*") = 0 Then
                        'modified yukuta start
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 + IIF(TTB_CSTSTD.cst_lstname2 IS NULL,'','　' + TTB_CSTSTD.cst_lstname2) =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                        strWork = "*" & .Text & "*"
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 LIKE " & ZZ00_Com.com_convSQL(strWork) & ") "
                    Else
                        'SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 + IIF(TTB_CSTSTD.cst_lstname2 IS NULL,'',' ' + TTB_CSTSTD.cst_lstname2) LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                        SqlCommand = SqlCommand & " AND " & "(TTB_CSTSTD.cst_fstname2 LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                        'modified yukuta end
                    End If
                End If
            End With
        End If

        '【売上日】

        '********************<<↓↓故障修正開始　2001/12/06　三戸↓↓>>********************
        '売上日(開始)と売上日(終了)が両方とも入力されていたらその間の日付
        If (Not imdatBsnDataF.Value Is Nothing) And (Not imdatBsnDataT.Value Is Nothing) Then
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_selldate BETWEEN #" & imdatBsnDataF.Text & "# AND #" & imdatBsnDataT.Text & "#) "

            '売上日(開始)が入っていたらその日付以降
        ElseIf Not imdatBsnDataF.Value Is Nothing Then
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_selldate >= #" & imdatBsnDataF.Text & "#) "

            '売上日(終了)が入っていたらそれまでの日付を取得
        ElseIf Not imdatBsnDataT.Value Is Nothing Then
            SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_selldate <= #" & imdatBsnDataT.Text & "#) "
        End If
        '********************<<↑↑故障修正終了　2001/12/06　三戸↑↑>>********************

        '【修理区分】
        With cboRprType
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.rpr_typecd = " & .Tag(.SelectedIndex) & ") "
            End If
        End With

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
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_model =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_model LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【タイプ】
        With cboType
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_type =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_type LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【カラー】
        With cboColor
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_clr =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_clr LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【年式】
        With cboYear
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_year =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_year LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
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
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmhed =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmhed LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【ﾌﾚｰﾑﾅﾝﾊﾞｰ】
        With imtxtFrmNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmno =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_frmno LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With

        '【地区】
        With cboRgtArea
            If Trim(.Text) <> "" Then
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtarea = " & ZZ00_Com.com_convSQL(.Text) & ") "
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
                SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtkana LIKE " & ZZ00_Com.com_convSQL(strWork) & ") "
            End If
        End With

        '【番号】
        With imtxtRgtNo
            If Trim(.Text) <> "" Then
                If InStr(.Text, "*") = 0 Then
                    '直値検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtno =    " & ZZ00_Com.com_convSQL(.Text) & ") "
                Else
                    '曖昧検索
                    SqlCommand = SqlCommand & " AND (TTB_RPRSTD.gds_rgtno LIKE " & ZZ00_Com.com_convSQL(.Text) & ") "
                End If
            End If
        End With
        ' 2016/11/22 END


        '************************ << ↓↓EDIT-START 2001/11/14 三戸 >> ************************

        SqlCommand &= " ORDER BY rpr_selldate DESC , bsn_cd DESC"

        '************************ << ↑↑EDIT-E N D 2001/11/14 三戸 >> ************************

        '-------
        'SQL発行
        '-------
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)

        Select Case Ret
            Case cNODATA

                Ret = ZZ00_Com.com_showMessage("K000I04", Me.hWnd, PushBtn, "cmdSerch_Click", CStr(Errcd), "", "")
                grdSerchList.DataSource = Nothing
                grdSerchList.Redraw = VSFlex7.RedrawSettings.flexRDNone '----画面の動きを抑止
                Ret = ZZ00_Com.com_initFlexGrid(grdSerchList, 11, 1, 0, 1)
                Call GridSet()
                grdSerchList.Redraw = VSFlex7.RedrawSettings.flexRDDirect '-----画面の動きの抑止解除
                cmdSelect.Enabled = False
                Me.Enabled = True
                lblDataCnt.Caption = "0" '検索結果に０を設定
                Exit Sub

            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "cmdSerch_Click", "検索処理エラー")
                ' MODIFIED NINOMIYA
                grdSerchList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                Me.Enabled = True
                lblDataCnt.Caption = ""
                Exit Sub

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "cmdSerch_Click", "検索処理エラー")
                cmdSelect.Enabled = False
                cmdSerch.Enabled = False
                ' MODIFIED NINOMIYA
                grdSerchList.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                Me.Enabled = True
                lblDataCnt.Caption = ""
                Exit Sub
        End Select

        '------------
        'グリッド設定
        '------------

        rs.MoveLast()
        rs.MoveFirst()
        SrcCnt = rs.RecordCount '-----検索件数取得

        grdSerchList.Redraw = VSFlex7.RedrawSettings.flexRDNone '----画面の動きを抑止

        lblDataCnt.Caption = Format6(SrcCnt, "##,###,##0") '-----検索件数表示

        'MODIFIED yamano
        'grdSerchList.DataSource = rs '-----レコードセットの接続
        ' 2014/01/30 Ver5.00 速度改善 Start
        'ZZ00_Com.SetGridVB6VSFlex(grdSerchList, rs) 'データソース設定(ラッパー用)
        Call ZZ00_Com.SetGridManyData(grdSerchList, rs)
        ' 2014/01/30 Ver5.00 速度改善 End

        Call GridSet() '-----書式の整える

        grdSerchList.Redraw = VSFlex7.RedrawSettings.flexRDDirect '-----画面の動きの抑止解除

        grdSerchList.Row = 1
        grdSerchList.ShowCell(1, 0)

        '--------
        '画面設定
        '--------
        cmdSelect.Enabled = True

        Me.Enabled = True

        lblDataCnt.Caption = Format6(SrcCnt, "##,###,##0")

    End Sub

    '--------------------------------------
    ' 概要
    ' 「上様」チェックボックスクリック処理
    ' チェックボックスがチェック済みの状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」
    ' を非活性にすし、チェック未の状態であれば、「お客様コード」「お客様名」「お客様名フリガナ」を
    ' 活性化する
    ' 担当者
    ' 三戸
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2001/08/20　新規作成
    '--------------------------------------
    Private Sub chkUesama_Click() Handles chkUesama.Click

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If chkUesama.Value = 1 Then 'チェック済
            '項目の非活性設定
            'お客様コード
            ' TODO: imtxtCstcd.Appearance = imMask6.imAppearanceConst.imFlat
            imtxtCstcd.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            'imtxtCstcd.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxtCstcd.Enabled = False
            'お客様名
            ' TODO: imtxtCstNm.Appearance = imMask6.imAppearanceConst.imFlat
            imtxtCstNm.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            'imtxtCstNm.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxtCstNm.Enabled = False
            'お客様名フリガナ
            ' TODO: imtxttCstKn.Appearance = imMask6.imAppearanceConst.imFlat
            imtxttCstKn.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxttCstKn.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxttCstKn.Enabled = False
        Else '未チェック
            'お客様コード
            ' TODO: imtxtCstcd.Appearance = imMask6.imAppearanceConst.im3D
            imtxtCstcd.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            'imtxtCstcd.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxtCstcd.Enabled = True
            'お客様名
            ' TODO: imtxtCstNm.Appearance = imMask6.imAppearanceConst.im3D
            imtxtCstNm.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            'imtxtCstNm.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxtCstNm.Enabled = True
            'お客様名フリガナ
            ' TODO: imtxttCstKn.Appearance = imMask6.imAppearanceConst.im3D
            imtxttCstKn.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            'imtxttCstKn.BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imtxttCstKn.Enabled = True
        End If
        Me.Refresh()
    End Sub

    '--------------------------------------
    '概要
    '子画面が閉じられる場合の共通処理を行う
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next
        Err.Clear()

        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    '概要
    '売上日(FROM)に日付が入力された場合、次の項目にセットフォーカスする
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatBsnDataF_Change() Handles imdatBsnDataF.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDataF.Text) Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '売上日(FROM)に日付が入力された場合、次の項目にセットフォーカスする
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatBsnDataF_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBsnDataF.KeyPress

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDataF.Text) Then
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
    '売上日(TO)に日付が入力された場合、次の項目にセットフォーカスする
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatBsnDataT_Change() Handles imdatBsnDataT.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDataT.Text) Then
            'modified yukuta start
            '意図しないフォーカス移動発生のため削除
            'My.Computer.Keyboard.SendKeys("{TAB}")
            'modified yukuta end
        End If

    End Sub

    '--------------------------------------
    '概要
    '売上日(TO)に日付が入力された場合、次の項目にセットフォーカスする
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatBsnDataT_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatBsnDataT.KeyPress

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatBsnDataT.Text) Then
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
    'グリッドの表示設定を行う
    '履歴
    '       2001/10/18　新規作成
    '--------------------------------------
    Public Sub GridSet()

        On Error Resume Next
        Err.Clear()

        With grdSerchList
            '***-----ソートの許可
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            '***-----編集不可
            .Editable = VSFlex7.EditableSettings.flexEDNone

            '***-----選択範囲を行単位
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            '***-----データソース非同期
            .DataMode = VSFlex7.DataModeSettings.flexDMFree

            '***-----列幅設定
            .ColWidth(0) = 1000
            .ColWidth(1) = 1000
            .ColWidth(2) = 1500
            .ColWidth(3) = 1000
            .ColWidth(4) = 1000
            .ColWidth(5) = 850
            .ColWidth(6) = 1000
            .ColWidth(7) = 1000
            .ColWidth(8) = 1000
            .ColWidth(9) = 850
            .ColWidth(10) = 850

            '***-----テキスト表示位置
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

            '***-----テキスト設定
            .TextMatrix(0, 0) = "ご商談番号"
            .TextMatrix(0, 1) = "担当者名"
            .TextMatrix(0, 2) = "お客様名"
            .TextMatrix(0, 3) = "売上日"
            .TextMatrix(0, 4) = "売上金額"
            .TextMatrix(0, 5) = "商品区分"
            .TextMatrix(0, 6) = "機種"
            .TextMatrix(0, 7) = "ﾀｲﾌﾟ"
            .TextMatrix(0, 8) = "ｶﾗｰ"
            .TextMatrix(0, 9) = "年式"
            .TextMatrix(0, 10) = "修理区分"

            '***-----セルのフォーマット
            .ColFormat(3) = "yyyy/mm/dd"
            .ColFormat(4) = "#,##0"

            '***----- セル内のデータ表示位置設定
            .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(10) = VSFlex7.AlignmentSettings.flexAlignLeftCenter

        End With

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
    Private Sub grdSerchList_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdSerchList.KeyDown6

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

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
        nFlg = ClassOBJ1.SH05_FormOpen(ClassOBJ, SysDB, WorkDB, "BY04", "", "", "", "", "")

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
                nFlg = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)

                '戻り値の判定
                Select Case nFlg
                    Case 1
                        'ゼロ件エラー
                        Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "btnShohin", "商品情報ＴＢＬオープンゼロ件エラー 戻り値=" & CStr(nFlg), New String() {SysDB.Errors(0).Description})
                        cmdSelect.Enabled = False '----- ボタン利用不可
                        cmdSerch.Enabled = False '----- ボタン利用不可
                        cmdShohin.Enabled = False '----- ボタン利用不可
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除
                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing
                        Exit Sub '----- 処理終了
                    Case 2
                        'ロックエラー
                        Call ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "参照")
                        DoEvents6() '----- イベントのクリア
                        Me.Enabled = True '----- 画面の抑止解除
                        ClassOBJ = Nothing '----- 共通関数
                        ClassOBJ1 = Nothing '----- 共通画面
                        asm = Nothing
                        asm1 = Nothing
                        Exit Sub '----- 処理終了
                    Case 3
                        'その他エラー
                        Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "btnShohin", "商品情報ＴＢＬオープンその他エラー 戻り値=" & CStr(nFlg), New String() {SysDB.Errors(0).Description})
                        cmdSelect.Enabled = False '----- ボタン利用不可
                        cmdSerch.Enabled = False '----- ボタン利用不可
                        cmdShohin.Enabled = False '----- ボタン利用不可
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
                With rs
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
