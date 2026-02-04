' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmInfo
    Private ParentfrmSH05 As frmSH05
    '--------------------------------------
    '概要
    '【処理中ダイアログ】フォーム表示：親オブジェクト引数
    '担当者
    '   XXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   親オブジェクト
    '戻り値
    '   無し
    '履歴
    '       2011/03/09 　新規作成
    '--------------------------------------
    Public Sub ModalShow(ByVal _parent As frmSH05)
        ParentfrmSH05 = _parent
        Me.Show(VBRUN.FormShowConstants.vbModal)
    End Sub

    '--------------------------------------
    '概要
    '【処理中ダイアログ】フォームロード時
    '担当者
    '   松原　優
    'ﾊﾟﾗﾒｰﾀ
    '   無し
    '戻り値
    '   無し
    '履歴
    '       2001/10/31 　新規作成
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Label1(0).Caption = "商品情報を読み込んでいます"

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
        timTimer.Enabled = True
    End Sub

    Private Sub timTimer_Timer() Handles timTimer.Timer

        On Error Resume Next
        Err.Clear()

        Dim sqlCommand As String = ""
        Dim Ret As Short
        Dim PushBtn As Short
        Dim rstRecordset As ADODB.Recordset

        timTimer.Enabled = False
        With ParentfrmSH05
            '=== SQL作成 ===
            '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
            ' 2016/11/18 START
            sqlCommand = "SELECT" & " (SELECT gds_grpnm FROM MTB_GDSTYPE WHERE MTB_GDSTYPE.gds_grpcd = MTB_GDSINF.gds_typecd AND MTB_GDSTYPE.del_flg = 0) as gds_grpnm," & " (SELECT maker_name FROM MTB_MAKER WHERE MTB_MAKER.maker_cd = MTB_GDSINF.maker_cd AND MTB_MAKER.del_flg = 0) as maker_name," & " MTB_GDSINF.gds_model," & " MTB_GDSINF.gds_type," & " MTB_GDSINF.gds_clr," & " MTB_GDSINF.gds_year," & " MTB_GDSINF.gds_frmhed," & " MTB_GDSINF.gds_ted," & " (SELECT ctg_nm FROM MTB_CTG WHERE MTB_CTG.ctg_cd = MTB_GDSINF.store_ctgcd AND MTB_CTG.del_flg = 0) as ctg_nm," & " MTB_GDSINF.gds_cd," & " MTB_GDSINF.hm_model," & " MTB_GDSINF.hm_type," & " MTB_GDSINF.hm_hes," & " MTB_GDSINF.std_prc" & " FROM ((MTB_GDSINF " & " LEFT JOIN MTB_MAKER ON MTB_GDSINF.maker_cd = MTB_MAKER.maker_cd) " & " LEFT JOIN MTB_GDSTYPE ON MTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd) " & " LEFT JOIN MTB_CTG ON MTB_GDSINF.store_ctgcd = MTB_CTG.ctg_cd " & " WHERE" & " MTB_GDSINF.gds_cd is not null"
            ' 2016/11/18 END
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////
            '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********

            '=== 条件作成 ===
            '商品区分
			If .cboGdsType.Items(.cboGdsType.SelectedIndex).ToString <> "" Then
                sqlCommand = sqlCommand & " AND (MTB_GDSTYPE.gds_grpcd= " & CStr(.cboGdsType.Tag(.cboGdsType.SelectedIndex)) & ") "
			End If

			'メーカー
			If .cboMaker.Items(.cboMaker.SelectedIndex).ToString() <> "" Then
                sqlCommand = sqlCommand & " AND MTB_MAKER.maker_name = " & .ZZ00_Com.com_convSQL(.cboMaker.Items(.cboMaker.SelectedIndex).ToString())
			End If

			'機種
			If .cboGdsKind.Text <> "" Then
				sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_model LIKE " & .ZZ00_Com.com_convSQL(.cboGdsKind.Text, True)
			End If

			'タイプ
			If .cboGroup.Text <> "" Then
				sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_type LIKE " & .ZZ00_Com.com_convSQL(.cboGroup.Text, True)
			End If

			'カラー
			If .cboColor.Text <> "" Then
				sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_clr LIKE " & .ZZ00_Com.com_convSQL(.cboColor.Text, True)
			End If

			'年式
			If .cboMdy.Text <> "" Then
				sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_year LIKE " & .ZZ00_Com.com_convSQL(.cboMdy.Text, True)
			End If

			'排気量
			If ((.imnumSTed.Value <> 0) And (.imnumLted.Value <> 0)) Then
				sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_ted BETWEEN " & CInt(.imnumSTed.Value) & " AND " & CInt(.imnumLted.Value)
			Else
				If ((.imnumSTed.Value <> 0) Or (.imnumLted.Value <> 0)) Then
					If .imnumSTed.Value = 0 Or .imnumSTed.Value Is Nothing = True Then
						sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_ted <= " & CInt(.imnumLted.Value)
					ElseIf .imnumLted.Value = 0 Or .imnumLted.Value Is Nothing = True Then
						sqlCommand = sqlCommand & " AND MTB_GDSINF.gds_ted >= " & CInt(.imnumSTed.Value)
					End If
				End If
			End If

            If .cboStore.Text <> "" Then
                sqlCommand = sqlCommand & " AND (MTB_GDSINF.store_ctgcd = '" & Format6(.cboStore.Tag(.cboStore.SelectedIndex).ToString(), "0000") & "') "
            End If

            If .cboCatalog.Text <> "" Then
                sqlCommand = sqlCommand & " AND (MTB_GDSINF.cat_ctgcd = '" & Format6(.cboCatalog.Tag(.cboCatalog.SelectedIndex).ToString(), "0000") & "') "
            End If

            '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
            '社内機種
            If .imtxtSyanaiKisyu.Text <> vbNullString Then
                sqlCommand = sqlCommand & " AND (MTB_GDSINF.hm_model LIKE " & .ZZ00_Com.com_convSQL(.imtxtSyanaiKisyu.Text, True) & ") "
            End If

            '社内タイプ
            If .imtxtSyanaiType.Text <> vbNullString Then
                sqlCommand = sqlCommand & " AND (MTB_GDSINF.hm_type  LIKE " & .ZZ00_Com.com_convSQL(.imtxtSyanaiType.Text, True) & ") "
            End If
            '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********

            ' 2016/11/18 START
            'フレームナンバーHEAD
            If .imtxtFrmHead.Text <> vbNullString Then
                sqlCommand = sqlCommand & " AND (MTB_GDSINF.gds_frmhed LIKE " & .ZZ00_Com.com_convSQL(.imtxtFrmHead.Text, True) & ") "
            End If
            ' 2016/11/18 END

            'レコードセットのオープン
            Ret = .ZZ00_Com.com_makNewRecordset(.gdbSysConnection, sqlCommand, "", rstRecordset)

            'エラーの判定
            If Ret = 2 Or Ret = 3 Then
                gErrNum = FAILURE
                .ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SH05", "Form_Load", Err.Number, "レコードセットオープン" & Ret)
                Unload6(Me)
                Unload6(Me)
            End If

            '取得データ０件
            If Ret = 1 Then
                Me.Enabled = True

                .cmdSelect.Enabled = False
            Else
                .m_CloseFlg = 1
                .Enabled = True
                .cmdSelect.Enabled = True
            End If

            .Recordset = rstRecordset
            rstRecordset = Nothing
            Call .setFlexGrid()

            .lblCount(0).Caption = Format6(.Recordset.RecordCount, "#,##0") & " 件"

            If Not (.Recordset Is Nothing) Then
                If .Recordset.RecordCount > 0 Then
                    .grdGds.Row = 1
                End If
            End If
        End With

        Me.Close()
        'Unload6(Me)
    End Sub

End Class
