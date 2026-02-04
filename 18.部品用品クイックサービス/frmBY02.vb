' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmBY02

	'フラグ(グリッド)
	Private Const NewBsn As Short = 0
	'新規商談
	Private Const OldBsn As Short = 1
	'過去商談
	Private Const OldBsnP As Short = 2
	'過去商談(パターン)

	'--------------------------------------
	'概要
	'選択ボタンクリック処理
	'担当者
	'三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'        2001/10/13 新規作成
	'        2004/12/14 修正　SAGARA Ver4.00対応(調整項目5)
	'        2004/12/16 修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
	'        2005/01/12 修正　SAGARA Ver4.00対応(調整項目a1)
	'        2005/01/18 修正  SAGARA Ver4.0対応(調整項目a1)
	'        2005/02/01 修正  SAGARA Ver4.0対応(調整項目5)
	'--------------------------------------
	Private Sub cmdChoice_Click() Handles cmdChoice.Click
		
		'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		Dim UpdatePtn As Boolean '車両情報上書きフラグ(True=上書き登録 False=上書きなし)
		'********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		Dim PushBtn As Short '押下ボタン番号
		Dim Index As Short 'グリッド列用
		Dim Ret As Short '戻り値
		Dim i As Short 'カウンタ
		Dim j As Short 'カウンタ
		Dim SqlCommand As String = "" 'SQL
		Dim PtnNo As String = "" 'ぱたーんばんごう
        Dim SSum As String = "" '小計
        Dim taxDsct As Decimal
        Dim CurTax As Decimal = 1 + (gInfo.csm_tax / 100)
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False 'ボタンの２重起動抑止
		
		'--------
		'上書確認
		'--------
		'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		
		'車両情報上書き確認
		Ret = ZZ00_Com.com_showMessage("BY02Q05", Me.hWnd, PushBtn)
		Select Case PushBtn
			Case MsgBoxResult.Yes
				UpdatePtn = True '車両情報の上書きを行う
			Case MsgBoxResult.No
				UpdatePtn = False '車両情報の上書きを行わない
		End Select
		'********<< 2004/12/14 SAGARA EDIT-END Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
		
        PtnNo = grdPtnCall.TextMatrix(grdPtnCall.RowSel, 0) 'パターン番号を設定
        '********<< 2005/02/01 SAGARA EDIT-START Ver4.0対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
        'パターン番号が取得できない場合は処理を終了する
        If IsNumeric6(PtnNo) = False Then
            Unload6(Me) '画面をアンロードする
            Exit Sub
        End If
        '********<< 2005/02/01 SAGARA EDIT-END   Ver4.0対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********

        '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
        '********<< 2006/07/23 ESAKI EDIT-START （VER4.04対応） >>********
        '********<< 2006/07/23 ESAKI EDIT-E N D （VER4.04対応） >>********

        '------------
        '登録番号取得
        '------------
        Ret = frmBY01.getRgtArea(OldBsnP, 0)
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02")
            Me.Enabled = True
            Exit Sub
        End If

        '------------
        '修理区分取得
        '------------
        Ret = frmBY01.getRprTyp(OldBsnP, 0)
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02")
            Me.Enabled = True
            Exit Sub
        End If

        '------------
        '修理内容取得
        '------------
        Ret = frmBY01.getRprCont()
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02")
            Me.Enabled = True
            Exit Sub
        End If

        '--------
        '親画面グリッド設定
        '--------
        Call frmBY01.setFlexgrd(OldBsnP)

        '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********

        '-----------------
        '見積パタンSQL作成
        '-----------------
        SqlCommand = "SELECT * FROM TTB_RPRPTNSTD WHERE rprptn_no=" & PtnNo & ""

        '-------
        'SQL実行
        '-------
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
        Select Case Ret
            Case cNODATA
                Ret = ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "売上パターンの表示")
                Unload6(Me) '画面をアンロードする
                Exit Sub

            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02")
                Me.Enabled = True
                Exit Sub

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY02", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                Me.Enabled = True
                Exit Sub
        End Select

        '--------
        '画面設定
        '--------
        gInfo.uriage_day = Format6(Today, "YYYY/MM/DD") '売上日
        With rs
            '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
            '------------
            '修理区分取得
            '------------
            Ret = frmBY01.getRprTyp(OldBsnP, CInt(.Fields("rprest_typecd").Value))
            If Ret <> SUCCESS Then
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY02", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                Me.Enabled = True
                Exit Sub
            End If
            '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********
            If IsNull6(.Fields("rprest_typecd").Value) = True Then
                frmBY01.drpSyriKbn.SelectedIndex = -1
            Else
                Call SeekCmbItem(frmBY01.drpSyriKbn, CInt(.Fields("rprest_typecd").Value)) '修理区分
            End If

            frmBY01.cmbSyriNaiyo.Text = ChangeString(ByVal6(.Fields("rprest_usedcd").Value)) '修理内容

            '********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            If UpdatePtn = True Then '車両情報の上書き判定
                '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
                '------------
                '商品区分取得
                '------------
                Ret = frmBY01.getGdsType(OldBsnP, CInt(.Fields("gds_typecd").Value))
                If Ret <> SUCCESS Then
                    Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY02", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                    Me.Enabled = True
                    Exit Sub
                End If

                '------------
                'メーカー取得
                '------------
                Ret = frmBY01.getMakerNM(OldBsnP, CInt(.Fields("maker_cd").Value))
                If Ret <> SUCCESS Then
                    Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY02", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                    Me.Enabled = True
                    Exit Sub
                End If
                '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********
                If IsNull6(.Fields("gds_typecd").Value) = True Then
                    frmBY01.drpSyohin.SelectedIndex = -1
                Else
                    Call SeekCmbItem(frmBY01.drpSyohin, CInt(.Fields("gds_typecd").Value)) '商品区分コード
                End If

                If IsNull6(.Fields("maker_cd").Value) = True Then
                    frmBY01.drpMaker.SelectedIndex = -1
                Else
                    Call SeekCmbItem(frmBY01.drpMaker, CInt(.Fields("maker_cd").Value)) 'メーカーコード
                End If

                frmBY01.cmbKisyu.Text = ChangeString(ByVal6(.Fields("gds_model").Value)) '機種
                frmBY01.cmbType.Text = ChangeString(ByVal6(.Fields("gds_type").Value)) 'タイプ
                frmBY01.cmbColor.Text = ChangeString(ByVal6(.Fields("gds_clr").Value)) 'カラー
                frmBY01.cmbNensiki.Text = ChangeString(ByVal6(.Fields("gds_year").Value)) '年式
                frmBY01.imnumHaiki.Text = ChangeString(ByVal6(.Fields("gds_ted").Value)) '排気量
                gWK_hmModel = ChangeString(ByVal6(.Fields("rprest_hm_model").Value)) '社内機種
                gWK_hmType = ChangeString(ByVal6(.Fields("rprest_hm_type").Value)) '社内タイプ
                gWK_hmHES = ChangeString(ByVal6(.Fields("rprest_hm_hes").Value)) 'HES名
            End If
            '********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********

            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '
            ''/////修正 2002/12/04 橋本 Ver2.01 HIT21-0004対応_S /////
            ''/////修正 2002/12/04 橋本 Ver2.01 HIT21-0004対応_E /////

            frmBY01.imnumMoney01.Value = ChangeNumber(ByVal6(.Fields("rpr_partsamt").Value)) + ChangeNumber(ByVal6(.Fields("tax_rpr_partsamt").Value)) '部品代(税込)
            frmBY01.imnumNotTaxMoney01.Value = ChangeNumber(ByVal6(.Fields("rpr_partsamt").Value)) '部品代(税抜)

            frmBY01.imnumMoney02.Value = ChangeNumber(ByVal6(.Fields("rpr_itemamt").Value)) + ChangeNumber(ByVal6(.Fields("tax_rpr_itemamt").Value)) '用品代(税込)
            frmBY01.imnumNotTaxMoney02.Value = ChangeNumber(ByVal6(.Fields("rpr_itemamt").Value)) '用品代(税抜)

            frmBY01.imnumMoney03.Value = ChangeNumber(ByVal6(.Fields("rpr_oilamt").Value)) + ChangeNumber(ByVal6(.Fields("tax_rpr_oilamt").Value)) '油脂代(税込)
            frmBY01.imnumNotTaxMoney03.Value = ChangeNumber(ByVal6(.Fields("rpr_oilamt").Value)) '油脂代(税抜)

            frmBY01.imnumMoney04.Value = ChangeNumber(ByVal6(.Fields("rpr_lchargeamt").Value)) + ChangeNumber(ByVal6(.Fields("tax_rpr_lchargeamt").Value)) '工賃(税込)
            frmBY01.imnumNotTaxMoney04.Value = ChangeNumber(ByVal6(.Fields("rpr_lchargeamt").Value)) '工賃(税抜)

            frmBY01.imnumMoney05.Value = ChangeNumber(ByVal6(.Fields("parts_tax").Value)) + ChangeNumber(ByVal6(.Fields("tax_parts_tax").Value)) '部用品合計(課税)(税込)
            frmBY01.imnumNotTaxMoney05.Value = ChangeNumber(ByVal6(.Fields("parts_tax").Value)) '部用品合計(課税)(税抜)

            frmBY01.imnumMoney06.Value = ChangeNumber(ByVal6(.Fields("gds_expstx_tax").Value)) + ChangeNumber(ByVal6(.Fields("tax_gds_expstx_tax").Value)) '登録諸費用(課税)(税込)
            frmBY01.imnumNotTaxMoney06.Value = ChangeNumber(ByVal6(.Fields("gds_expstx_tax").Value)) '登録諸費用(課税)(税抜)

            '******< 2023/08/24 WATANABE-START (インボイス対応) >******
            '画面下部の調整額は税抜で表示するために修正する
            frmBY01.imnumChousei.Value = ChangeNumber(ByVal6(.Fields("gds_dsct_tax").Value)) + ChangeNumber(ByVal6(.Fields("tax_gds_dsct_tax").Value)) '【金額情報ﾀﾌﾞ】調整額(課税)(税込)
            'taxDsct = CDbl(ChangeNumber(Fix(ByVal6(.Fields("gds_dsct_tax").Value * CurTax))))
            'frmBY01.imnumChousei.Value = taxDsct
            frmBY01.imnumNotTaxChousei.Value = ChangeNumber(ByVal6(.Fields("gds_dsct_tax").Value)) '【金額情報ﾀﾌﾞ】調整額(課税)(税抜)

            frmBY01.imnumKazeiSum.Value = ChangeNumber(ByVal6(.Fields("tax_amt").Value)) + ChangeNumber(ByVal6(.Fields("tax_tax_amt").Value)) '【金額情報ﾀﾌﾞ】課税対象合計(税込)
            frmBY01.imnumNotTaxKazeiSum.Value = ChangeNumber(ByVal6(.Fields("tax_amt").Value)) '【金額情報ﾀﾌﾞ】課税対象合計(税抜)
            frmBY01.imnumMoney12.Value = ChangeNumber(ByVal6(.Fields("gds_tax").Value)) '【金額情報ﾀﾌﾞ】課税対象合計(内消費税)

            frmBY01.imnumMoney08.Value = ChangeNumber(ByVal6(.Fields("parts_notx").Value)) '部用品合計(非課税)
            frmBY01.imnumMoney09.Value = ChangeNumber(ByVal6(.Fields("gds_expstx_notx").Value)) '登録諸費用(非課税)
            frmBY01.imnumHiKazeiSum.Value = ChangeNumber(ByVal6(.Fields("notx_amt").Value)) '非課税対象合計

            'frmBY01.imnumMoney07.Value = ChangeNumber(ByVal6(.Fields("gds_dsct_tax").Value)) '【計算式(下段)】調整額(課税)(税抜)
            frmBY01.imnumMoney07.Value = ChangeNumber(ByVal6(.Fields("gds_dsct_tax").Value)) + ChangeNumber(ByVal6(.Fields("tax_gds_dsct_tax").Value)) '【計算式(下段)】調整額(課税)
            '******< 2023/08/24 WATANABE-E N D (インボイス対応) >******

            frmBY01.imnumMoneyTotal.Value = ChangeString(ByVal6(.Fields("bill_amt").Value)) '【計算式(下段)】請求額
            '******< 2023/08/21 WATANABE-START (インボイス対応) >******
            'パターン呼び出しを行った場合、課税対象合計は税抜で表示し、新しく消費税項目が増えたので設定する
            'frmBY01.imnumMoney10.Value = ChangeNumber(ByVal6(.Fields("tax_amt").Value)) + ChangeNumber(ByVal6(.Fields("tax_tax_amt").Value)) '【計算式(下段)】課税対象合計
            frmBY01.imnumMoney10.Value = ChangeNumber(ByVal6(.Fields("tax_amt").Value))
            frmBY01.imnumMoney13.Value = ChangeNumber(ByVal6(.Fields("gds_tax").Value)) '【金額情報ﾀﾌﾞ】課税対象合計(内消費税)
            '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
            frmBY01.imnumMoney11.Value = ChangeNumber(ByVal6(.Fields("notx_amt").Value)) '【計算式(下段)】非課税対象合計

            '消費税額
            m_curTaxTaxAmt = ChangeNumber(.Fields("tax_tax_amt").Value) '課税対象合計
            m_curTaxParts = ChangeNumber(.Fields("tax_rpr_partsamt").Value) '部品代
            m_curTaxItem = ChangeNumber(.Fields("tax_rpr_itemamt").Value) '用品代
            m_curTaxOil = ChangeNumber(.Fields("tax_rpr_oilamt").Value) '油脂代
            m_curTaxLcharge = ChangeNumber(.Fields("tax_rpr_lchargeamt").Value) '工賃計
            m_curTaxPartsItem = ChangeNumber(.Fields("tax_parts_tax").Value) '部用品合計
            m_curTaxGdsExpstx = ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '登録諸費用
            m_curTaxRprDsct = ChangeNumber(.Fields("tax_gds_dsct_tax").Value) '調整額
            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            frmBY01.imtxtMemo.Text = ChangeString(ByVal6(.Fields("rprbsnest_memo").Value)) 'メモ

            '********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            '********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********

            gWK_SyuriKbn = ChangeString(ByVal6(.Fields("rprest_typecd").Value)) '修理区分

            '********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********

            Call frmBY01.setBY01Title(ChangeString(ByVal6(.Fields("rprptn_nm").Value))) 'frmBY01のタイトル設定

            '********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

        End With

        '---------------------
        '見積明細パタンSQL生成
        '---------------------
        SqlCommand = "SELECT * FROM DTB_RPRPTNDTL WHERE rprptn_no=" & PtnNo & " ORDER BY dsp_num" 'SQL文(修理商談パターン明細TBL)

        '-------
        'SQL実行
        '-------
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
        Select Case Ret
            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02")
                Me.Enabled = True
                Exit Sub

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY02", "getRprPtn", CStr(Ret), "パターンデータ取得エラー")
                Me.Enabled = True
                Exit Sub

            Case cNODATA
                Unload6(Me)

                '**********<<↓↓ 修正開始　2001/11/28　三戸　↓↓>>**********
                ' MODIFIED NINOMIYA
                ' frmBY01.grdMeisai.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable)
                frmBY01.grdMeisai.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                With frmBY01.grdMeisai 'グリッドのフォーカスをトップに設定
                    .TopRow = 1
                    .Row = 1
                    .Col = 0
                End With

                '**********<<↑↑ 修正終了　2001/11/28　三戸　↑↑>>**********

                '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********
                '**************************
                '非課税チェックに初期値０投入
                '**************************
                For i = 1 To frmBY01.grdMeisai.Rows - 1
                    If frmBY01.grdMeisai.TextMatrix(i, cKAZEI) <> -1 Then
                        frmBY01.grdMeisai.TextMatrix(i, cKAZEI) = 0
                    End If
                Next
                '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********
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
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
            .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
            ' MODIFIED NINOMIYA
            .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
            For i = 0 To rs.RecordCount - 1
                .TextMatrix(i + 1, cSEIBI_NAIYOU) = rs.Fields("parts_wrknm").Value
                .TextMatrix(i + 1, cBUHIN_NO) = rs.Fields("parts_no").Value
                .TextMatrix(i + 1, cBUNRUI) = rs.Fields("group_cd").Value
                .TextMatrix(i + 1, cSAGYOU) = rs.Fields("wrktype_cd").Value
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .TextMatrix(i + 1, cTANKA) = rs.Fields("prc").Value + rs.Fields("tax_prc").Value '単価(税込)
                .TextMatrix(i + 1, cNTAX_TANKA) = rs.Fields("prc").Value '単価(税抜)
                .TextMatrix(i + 1, cCOUNT) = rs.Fields("cnt").Value '数量
                .TextMatrix(i + 1, cKOUSU) = rs.Fields("hour").Value '工数
                .TextMatrix(i + 1, cKOUTIN) = rs.Fields("rpr_lcharge").Value + rs.Fields("tax_rpr_lcharge").Value '工賃(税込)
                .TextMatrix(i + 1, cKAZEI) = rs.Fields("tax_typecd").Value '非課税
                .TextMatrix(i + 1, cNTAX_KOUTIN) = rs.Fields("rpr_lcharge").Value '工賃(税抜)
                .TextMatrix(i + 1, cSYOHI_TANKA) = rs.Fields("tax_prc").Value '消費税(単価)
                .TextMatrix(i + 1, cSYOHI_KOUTIN) = rs.Fields("tax_rpr_lcharge").Value '消費税(工賃)
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                Call frmBY01.CalcSmallSum(ByVal6(.TextMatrix(i + 1, cTANKA)), ByVal6(.TextMatrix(i + 1, cCOUNT)), ByVal6(.TextMatrix(i + 1, cKOUSU)), ByVal6(.TextMatrix(i + 1, cKOUTIN)), SSum)
                .TextMatrix(i + 1, cSMALL_SUM) = SSum
                rs.MoveNext()
            Next
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

        '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********
        '**************************
        '非課税チェックに初期値０投入
        '**************************
        For i = 1 To frmBY01.grdMeisai.Rows - 1
            If frmBY01.grdMeisai.TextMatrix(i, cKAZEI) <> -1 Then
                frmBY01.grdMeisai.TextMatrix(i, cKAZEI) = 0
            End If
        Next
        '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********

        '**********<<↓↓ 新規追加開始 2001/11/28 三戸 ↓↓>>**********

        With frmBY01.grdMeisai 'グリッドのフォーカスをトップに設定
            .TopRow = 1
            .Row = 1
            .Col = 0
        End With

        '**********<<↑↑ 新規追加終了 2001/11/28 三戸 ↑↑>>**********

        '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '自動計算可能にする
        m_blnCalcFlg = True
        '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        gReCalcMode = cRECALC_NOTHING
        Unload6(Me) '画面をアンロードする

    End Sub

    '--------------------------------------
    '概要
    '閉じるボタンクリック
    'フォームをアンロードする
    '担当者
    '三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '        2001/10/13　新規作成
    '--------------------------------------
    Private Sub cmdClose_Click() Handles cmdClose.Click

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False 'ボタンの２重起動抑止

        Unload6(Me) '画面をアンロードする

    End Sub

    '--------------------------------------
    '概要
    '削除ボタンクリック処理
    '削除処理関数をCallする
    '担当者
    '三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '        2001/10/13 新規作成
    '--------------------------------------
    Private Sub cmdDelete_Click() Handles cmdDelete.Click

        Dim SqlCommand As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim Ret As Short 'エラー処理結果返り値
        Dim PtnNo As Integer 'ぱたーん
        Dim rs_wk As ADODB.Recordset

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False 'ボタンの２重起動抑止

        '-----------
        'パターン0件
        '-----------
        If grdPtnCall.Rows = 1 Then
            Me.Enabled = True
            Exit Sub
        End If

        '--------
        '確認MSG
        '--------
        Ret = ZZ00_Com.com_showMessage("BY03Q01", Me.hWnd, PushBtn)
        If PushBtn <> MsgBoxResult.Ok Then
            Me.Enabled = True
            Exit Sub
        End If

        PtnNo = grdPtnCall.Cell(VSFlex7.CellPropertySettings.flexcpValue, grdPtnCall.RowSel, 0) '売上パターン番号取得

        '-------------------
        'トランザクション開始
        '-------------------
        SysDB.BeginTrans()

        '---------------
        'パターン明細削除
        '---------------
        SqlCommand = "DELETE FROM DTB_RPRPTNDTL WHERE rprptn_no = " & PtnNo
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
        Select Case Ret
            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02") 'メッセージ呼出
                SysDB.RollbackTrans()
                Me.Enabled = True
                Exit Sub '処理終了

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "delMPtnDB", "BY02", "パターン明細削除エラー") 'メッセージ呼出
                SysDB.RollbackTrans()
                Me.Enabled = True
                Exit Sub '処理終了
        End Select

        '------------
        'パターン削除
        '------------
        SqlCommand = "DELETE FROM TTB_RPRPTNSTD WHERE rprptn_no = " & PtnNo
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
        Select Case Ret
            Case cLOCK
                Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delPtnDB", "BY02") 'メッセージ呼出
                SysDB.RollbackTrans()
                Me.Enabled = True
                Exit Sub

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "delPtnDB", "BY02", "パターン削除エラー") 'メッセージ呼出
                cmdDelete.Enabled = False
                cmdChoice.Enabled = False
                SysDB.RollbackTrans()
                Me.Enabled = True
                Exit Sub
        End Select

        '-----------
        'コミット行う
        '-----------
        SysDB.CommitTrans()

        '------------
        'GRIDから削除
        '------------
        grdPtnCall.RemoveItem(grdPtnCall.Row)

        '------------
        'ボタンの抑止
        '------------
        With grdPtnCall
            If .Rows = .FixedRows Then
                cmdDelete.Enabled = False
                cmdChoice.Enabled = False
            End If
        End With

        '--------
        '列幅設定
        '--------
        grdPtnCall.ColWidth(1) = 5000
        grdPtnCall.ColWidth(2) = 1500
        grdPtnCall.ColWidth(3) = 1500
        grdPtnCall.ColWidth(4) = 1500
        grdPtnCall.ColWidth(5) = 1500

        Me.Enabled = True '画面の抑止解除

    End Sub

    '--------------------------------------
    '概要
    'フォームロード処理
    '担当者
    '三戸　佑介
    'パラメータ
    'なし
    '履歴
    '        2001/10/13 新規作成
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim SqlCommand As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim Ret As Short '処理結果返り値
        Dim i As Short 'カウンタ

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004) 'Picture設定

        'ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(cmdChoice, 5, "売上パターンを選択します。")
        Call ZZ00_Com.com_initSSCommand(cmdDelete, 6, "売上パターンを削除します。")
        Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "売上パターン呼出を終了します。")

        'グリッドの設定
        Ret = ZZ00_Com.com_initFlexGrid(grdPtnCall, 6, 1, 0, 1)
        'MODIFIED yamano
        grdPtnCall.DataSource = rs 'GRIDのデータソースをRecordsetに接続する
        'ZZ00_Com.SetGridVB6VSFlex(grdPtnCall, rs) 'データソース設定(ラッパー用)

        Call GridSet()

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    'ハードコピーアイコンクリック処理
    '担当者
    '三戸　佑介
    'パラメータ
    'なし
    '履歴
    '        2001/10/13 新規作成
    '--------------------------------------

    Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click

        Dim nRet As Short '処理の戻り値

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False 'ハードコピーアイコン２重起動抑止

        nRet = ZZ00_Com.com_prtScreenImage '共通ハードコピー関数を呼び出す

        Me.Enabled = True '画面抑止解除

    End Sub

    '--------------------------------------
    '概要
    'フォームクローズ時の処理
    '担当者
    '三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '        2001/10/13 新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next
        Err.Clear()

        'EXCLUDED: Me = Nothing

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

        With grdPtnCall
            '***-----ソートの許可
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            '***-----編集不可
            .Editable = VSFlex7.EditableSettings.flexEDNone

            '***-----選択範囲を行単位
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            '***-----データソース非同期
            .DataMode = VSFlex7.DataModeSettings.flexDMFree

            '***-----列幅設定
            .ColWidth(1) = 5000
            .ColWidth(2) = 1500
            .ColWidth(3) = 1500
            .ColWidth(4) = 1500
            .ColWidth(5) = 1500

            '***-----テキスト表示位置
            .FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            '***-----テキスト設定
            .TextMatrix(0, 1) = "クイック売上パターン名"
            .TextMatrix(0, 2) = "修理区分"
            .TextMatrix(0, 3) = "機種"
            .TextMatrix(0, 4) = "タイプ"
            .TextMatrix(0, 5) = "排気量"

            '***----- セル内のデータ表示位置設定
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '***-----隠し項目
            .ColHidden(0) = True

        End With

    End Sub

    ''--------------------------------------
    ''概要
    ''グリッドのソート時の画面抑止解除
    ''履歴
    ''       2001/10/18　新規作成
    ''--------------------------------------
    'Private Sub grdPtnCall_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdPtnCall.AfterSort

    '	On Error Resume Next
    '	Err.Clear()

    '	grdPtnCall.Redraw = VSFlex7.RedrawSettings.flexRDDirect

    'End Sub

    ''--------------------------------------
    ''概要
    ''グリッドのソート時の画面抑止
    ''履歴
    ''       2001/10/18　新規作成
    ''--------------------------------------
    'Private Sub grdPtnCall_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdPtnCall.BeforeSort

    '	On Error Resume Next
    '	Err.Clear()

    '	grdPtnCall.Redraw = VSFlex7.RedrawSettings.flexRDNone

    'End Sub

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
	Private Sub grdPtnCall_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdPtnCall.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdPtnCall
			
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdPtnCall)
						KeyCode = 0
					End If
			End Select
			
		End With
		
	End Sub

End Class
