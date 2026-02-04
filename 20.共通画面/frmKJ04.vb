' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ04

    '--------------------------------------
    '概要
    '       検索パターン登録
    '担当者
    '       竹村 友美
    '履歴
    '       2001/08/24   新規作成
    '--------------------------------------

    Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
    Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
    Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト

	Private objRecordset As ADODB.RecordSet 'ＡＤＯレコードセット

    Private mFrm_id As Integer '表示フォームハンドル

    '--------------------------------------
    '概要
    '   閉じるボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdClose_Click() Handles cmdClose.Click

        Dim wIntBtn As Short

        Err.Clear()
        On Error Resume Next
        Me.Enabled = False
        '***----- 終了時登録確認
        If Trim(txtSptnNm.Text) <> "" Then
            '***----- 登録確認メッセージ出力
            ZZ00_Com.com_showMessage("K000Q25", mFrm_id, wIntBtn, "お客様情報検索")

            '***----- キャンセル！
            If wIntBtn = 2 Then
                Me.Enabled = True
                Exit Sub
            End If
        End If

        Unload6(Me)

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   ハードコピーボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click

        Err.Clear()
        On Error Resume Next

		ZZ00_Com.com_prtScreenImage

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   登録ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '   2004/12/20             修正 SAGARA Ver4.0対応(調整項目2)
    '--------------------------------------
    Private Sub cmdInsert_Click() Handles cmdInsert.Click

        Dim wBlnRet As Boolean
        Dim wIntBtn As Short

        Err.Clear()
        On Error Resume Next

        '***----- 更新前チェック
        If ErrCheck() = False Then
            Exit Sub
        End If

        '***----- 登録確認メッセージ出力
        ZZ00_Com.com_showMessage("KJ04Q02", mFrm_id, wIntBtn)

        '***----- ＹＥＳ！
        If wIntBtn = 1 Then
            Call Make_InsSQL(wBlnRet)

            If wBlnRet = False Then
                Exit Sub
            End If

            '********<< 2004/12/20 SAGARA EDIT-START Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********
            '検索パターンのクリア
            gStrKJ_Ptn = vbNullString
            '********<< 2004/12/20 SAGARA EDIT-END   Ver4.0対応（調整項目２：検索・商談パターン名表示） >>********

            Unload6(Me)
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   フォームロード時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/4
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim wIntRtn As Short 'エラーチェック用
        Dim wIntBtn As Short

        Err.Clear()
        On Error Resume Next

        mFrm_id = Me.hWnd 'フォームハンドル取得

        '***----- 画像取得
        imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
        Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(cmdInsert, 106, "検索パターンを登録します。")
        Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "検索パターン登録画面を閉じます。")

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   ×ボタン押下時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/14
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        Dim wIntBtn As Short

        On Error Resume Next
        Err.Clear()

        '***----- メニューの閉じるボタンが押されたか判断
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            '***----- 終了時登録確認
            If Trim(txtSptnNm.Text) <> "" Then
                '***----- 登録確認メッセージ出力
                ZZ00_Com.com_showMessage("K000Q25", mFrm_id, wIntBtn, "お客様情報検索")

                '***----- キャンセル！
                If wIntBtn = 2 Then
                    Cancel = 1
                    Exit Sub
                End If
            End If
        End If

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   フォームアンロード時
    '担当者
    '   竹村  友美
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/09/11
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        On Error Resume Next
        Err.Clear()

        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------
    '概要
    '   更新前チェック
    '担当者
    '   竹村 友美
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '履歴
    '   2001/08/24  新規作成
    '--------------------------------------
    Private Function ErrCheck() As Boolean

        Dim wStrSQL As String = ""
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値
        Dim Cnt As Short 'パターン名文字数カウント
        Dim strast As String = "" '*チェック用文字列格納領域

        Err.Clear()
        On Error Resume Next

        ErrCheck = False

        '***----- パターン名が未入力
        If Trim(txtSptnNm.Text) = "" Then
            ZZ00_Com.com_showMessage("KJ04E01", mFrm_id, wIntBtn, "KJ04", "ErrCheck", "" & Err.Number & "")
            ' MODIFIED tada
            txtSptnNm.Focus()
            Exit Function
        End If

        '***----- パターン名に*が含まれる場合
        For Cnt = 1 To Len6(Trim(txtSptnNm.Text))
            strast = Mid(Trim(txtSptnNm.Text), Cnt, 1)
            If strast = "*" Then
                ZZ00_Com.com_showMessage("KJ04E06", mFrm_id, wIntBtn, "KJ04", "ErrCheck", "" & Err.Number & "")
                ' MODIFIED tada
                txtSptnNm.Focus()
                Exit Function
            End If
        Next

        '***----- 入力したパターン名登録済み
        wStrSQL = ""
        wStrSQL &= "SELECT "
        wStrSQL &= "   TTB_CSTSRCPSN.sptn_no "
        wStrSQL &= "FROM "
        wStrSQL &= "   TTB_CSTSRCPSN "
        wStrSQL &= "WHERE "
        wStrSQL = wStrSQL & "   TTB_CSTSRCPSN.sptn_nm = " & ZZ00_Com.com_convSQL(Trim(txtSptnNm.Text))

        '***----- レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "", objRecordset)

        '***----- ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ04", "ErrCheck", "" & Err.Number & "")
            gErrNum = FAILURE
            Unload6(Me)
            Exit Function
        End If

        If wIntRsRtn = 0 Then
            ZZ00_Com.com_showMessage("KJ04E03", mFrm_id, wIntBtn, "KJ04", "ErrCheck", "" & Err.Number & "")
            ' MODIFIED tada
            txtSptnNm.Focus()
            objRecordset.Close()
            objRecordset = Nothing
            Exit Function
        End If

        ErrCheck = True

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   検索条件を登録する。
    '担当者
    '   竹村 友美
    'パラメータ
    '   なし
    '返り値
    '   TRUE：正常    FALSE：異常
    '履歴
    '   2001/08/24  新規作成
    '   2005/02/07  修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Private Sub Make_InsSQL(ByRef BlnRet As Boolean)

        Dim cmdSQL As ADODB.Command
        Dim wStrSQL As String = ""
        Dim wStrSQL2 As String = ""
        Dim wIntMaxNo As Short 'パターン番号の最大値
        Dim wIntBtn As Short 'メッセージの押下ボタン番号
        Dim wIntRsRtn As Short 'レコードセット返り値

        Err.Clear()
        On Error Resume Next

        BlnRet = False

        '***----- パターン番号の最大値取得
        wStrSQL = ""
        wStrSQL &= "SELECT Max(sptn_no) AS maxno "
        wStrSQL &= "FROM TTB_CSTSRCPSN "

        '***----- レコードセット
        wIntRsRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, wStrSQL, "", objRecordset)

        '***----- ＤＢエラーチェック
        If (wIntRsRtn = 2) Or (wIntRsRtn = 3) Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ04", "Make_InsSQL", "" & Err.Number & "")
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        'レコードがあった場合
        If wIntRsRtn = 0 Then
            If IsNull6(objRecordset.Fields("maxno").Value) = True Then
                wIntMaxNo = 1
            Else
                wIntMaxNo = objRecordset.Fields("maxno").Value
                wIntMaxNo += 1
            End If
            objRecordset.Close()
            objRecordset = Nothing
        ElseIf wIntRsRtn = 1 Then
            wIntMaxNo = 1
        End If

        '***----- トランザクション開始
        gdbSysConnection.BeginTrans()

        '***----- お客様検索（お客様別）登録
        wStrSQL = ""
        wStrSQL &= "INSERT INTO TTB_CSTSRCPSN "
        wStrSQL &= "( "
        wStrSQL &= "   sptn_no, "
        wStrSQL &= "   sptn_nm, "
        wStrSQL &= "   slt_type, "
        wStrSQL &= "   cst_type, "
        wStrSQL &= "   cst_cd, "
        wStrSQL &= "   cst_fstname1, "
        wStrSQL &= "   cst_fstname2, "
        wStrSQL &= "   cst_lstname1, "
        wStrSQL &= "   cst_lstname2, "
        wStrSQL &= "   cst_tel, "
        wStrSQL &= "   cst_mobile, "
        wStrSQL &= "   cst_zip, "
        wStrSQL &= "   cst_pic1_cd, "
        wStrSQL &= "   cst_pic2_cd, "
        wStrSQL &= "   cst_pic3_cd, "
        wStrSQL &= "   cst_sdcd, "
        wStrSQL &= "   cst_birthday, "
        wStrSQL &= "   cst_birthday_f, "
        wStrSQL &= "   cst_birthday_t, "
        wStrSQL &= "   cst_lcstypecd1, "
        wStrSQL &= "   cst_lcstypecd2, "
        wStrSQL &= "   cst_lcstypecd3, "
        wStrSQL &= "   cst_wrk1, "
        wStrSQL &= "   cst_wrk2, "
        wStrSQL &= "   cst_wrk3, "
        wStrSQL &= "   cst_hob1, "
        wStrSQL &= "   cst_hob2, "
        wStrSQL &= "   cst_hob3, "
        wStrSQL &= "   cst_addr1, "
        wStrSQL &= "   cst_addr2, "
        wStrSQL &= "   cst_addr3, "
        wStrSQL &= "   optpsnco_cd, "
        wStrSQL &= "   opthedcont_psncd1, "
        wStrSQL &= "   opthedcont_psn11, "
        wStrSQL &= "   opthedcont_psn12, "
        wStrSQL &= "   opthedcont_psn13, "
        wStrSQL &= "   opthedcont_psncd2, "
        wStrSQL &= "   opthedcont_psn21, "
        wStrSQL &= "   opthedcont_psn22, "
        wStrSQL &= "   opthedcont_psn23, "
        wStrSQL &= "   opthedcont_psncd3, "
        wStrSQL &= "   opthedcont_psn31, "
        wStrSQL &= "   opthedcont_psn32, "
        wStrSQL &= "   opthedcont_psn33, "
        wStrSQL &= "   opthedcont_psncd4, "
        wStrSQL &= "   opthedcont_psn41, "
        wStrSQL &= "   opthedcont_psn42, "
        wStrSQL &= "   opthedcont_psn43, "
        wStrSQL &= "   cst_dm, "
        wStrSQL &= "   cst_lstcntdate_f, "
        wStrSQL &= "   cst_lstcntdate_t, "
        wStrSQL &= "   cst_mbrgroupcd, "
        wStrSQL &= "   cst_mbrtypecd1, "
        wStrSQL &= "   cst_mbrtypecd2, "
        wStrSQL &= "   cst_mbrtypecd3, "
        wStrSQL &= "   cst_mbrlmt_f, "
        wStrSQL &= "   cst_mbrlmt_t, "
        wStrSQL &= "   last_update "
        wStrSQL &= ") "
        wStrSQL &= "VALUES "
        wStrSQL &= "( "
        wStrSQL = wStrSQL & "    " & wIntMaxNo & ", "
        wStrSQL = wStrSQL & "   " & ZZ00_Com.com_convSQL(Trim(txtSptnNm.Text), False) & ", "
        wStrSQL &= gStrCstSQL
        wStrSQL &= ") "

        cmdSQL = New ADODB.Command()
        cmdSQL.ActiveConnection = gdbSysConnection
        'cmdSQL.ActiveConnection = gdbSysConnection.ConnectionString
        cmdSQL.CommandText = wStrSQL
        cmdSQL.Execute()

        '***----- 登録エラーチェック
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ04", "Make_InsSQL", "" & Err.Number & "", "登録１")
            gdbSysConnection.RollbackTrans()
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        '***----- お客様検索（車両別）登録
        wStrSQL2 = ""
        wStrSQL2 &= "INSERT INTO TTB_CSTSRCGDS "
        wStrSQL2 &= "( "
        wStrSQL2 &= " sptn_no, "
        wStrSQL2 &= " cst_pic_cd, "
        wStrSQL2 &= " gds_usedcd, "
        wStrSQL2 &= " gds_typecd1, "
        wStrSQL2 &= " gds_typecd2, "
        wStrSQL2 &= " gds_typecd3, "
        wStrSQL2 &= " maker_cd1, "
        wStrSQL2 &= " maker_cd2, "
        wStrSQL2 &= " maker_cd3, "
        wStrSQL2 &= " cat_ctgcd1, "
        wStrSQL2 &= " cat_ctgcd2, "
        wStrSQL2 &= " cat_ctgcd3, "
        wStrSQL2 &= " store_ctgcd1, "
        wStrSQL2 &= " store_ctgcd2, "
        wStrSQL2 &= " store_ctgcd3, "
        wStrSQL2 &= " gds_model1, "
        wStrSQL2 &= " gds_model2, "
        wStrSQL2 &= " gds_model3, "
        wStrSQL2 &= " gds_type1, "
        wStrSQL2 &= " gds_type2, "
        wStrSQL2 &= " gds_type3, "
        wStrSQL2 &= " gds_clr1, "
        wStrSQL2 &= " gds_clr2, "
        wStrSQL2 &= " gds_clr3, "
        wStrSQL2 &= " gds_year, "
        wStrSQL2 &= " gds_frmhed, "
        wStrSQL2 &= " gds_frm_f, "
        wStrSQL2 &= " gds_frm_t, "
        wStrSQL2 &= " gds_enghed, "
        wStrSQL2 &= " gds_eng_f, "
        wStrSQL2 &= " gds_eng_t, "
        wStrSQL2 &= " gds_ted_f, "
        wStrSQL2 &= " gds_ted_t, "
        wStrSQL2 &= " gds_rgtarea, "
        wStrSQL2 &= " gds_rgtkana, "
        wStrSQL2 &= " gds_rgtno, "
        wStrSQL2 &= " gds_salesdate_f, "
        wStrSQL2 &= " gds_salesdate_t, "
        wStrSQL2 &= " gds_rgtdate_f, "
        wStrSQL2 &= " gds_rgtdate_t, "
        wStrSQL2 &= " gds_rgtfstdate_f, "
        wStrSQL2 &= " gds_rgtfstdate_t, "
        wStrSQL2 &= " gds_motlmt_f, "
        wStrSQL2 &= " gds_motlmt_t, "
        wStrSQL2 &= " gds_chkdate_f, "
        wStrSQL2 &= " gds_chkdate_t, "
        wStrSQL2 &= " callmt_f, "
        wStrSQL2 &= " callmt_t, "
        wStrSQL2 &= " cal_insco, "
        wStrSQL2 &= " opt_inslmt_f, "
        wStrSQL2 &= " opt_inslmt_t, "
        wStrSQL2 &= " opt_insco, "
        wStrSQL2 &= " thftlmt_f, "
        wStrSQL2 &= " thftlmt_t, "
        wStrSQL2 &= " thft_insco, "
        wStrSQL2 &= " gds_crmrgtno, "
        wStrSQL2 &= " opthedcont_psncd1, "
        wStrSQL2 &= " opthedcont_psn11, "
        wStrSQL2 &= " opthedcont_psn12, "
        wStrSQL2 &= " opthedcont_psn13, "
        wStrSQL2 &= " opthedcont_psncd2, "
        wStrSQL2 &= " opthedcont_psn21, "
        wStrSQL2 &= " opthedcont_psn22, "
        wStrSQL2 &= " opthedcont_psn23, "
        wStrSQL2 &= " opthedcont_psncd3, "
        wStrSQL2 &= " opthedcont_psn31, "
        wStrSQL2 &= " opthedcont_psn32, "
        wStrSQL2 &= " opthedcont_psn33, "
        wStrSQL2 &= " opthedcont_psncd4, "
        wStrSQL2 &= " opthedcont_psn41, "
        wStrSQL2 &= " opthedcont_psn42, "
        wStrSQL2 &= " opthedcont_psn43, "
        wStrSQL2 &= " last_update, "
        wStrSQL2 &= " car_ins_type, "
        wStrSQL2 &= " chk_yusen, "
        '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
        wStrSQL2 &= " mod_yusen, "
        wStrSQL2 &= " rpr_typecd, " '修理区分
        '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_S /////
        wStrSQL2 &= " rpr_salesdate_f, " '修理売上日(FROM)
        wStrSQL2 &= " rpr_salesdate_t, " '修理売上日(TO)
        '/////追加 2005/03/18 江崎 Ver4.00 HMJ検証[0317-02]対応_E /////
        '///// 2014/11/06 追加 中村 2014年度改善対応_S/////
        wStrSQL2 &= " gds_salestypecd "
        '///// 2014/11/06 追加 中村 2014年度改善対応_E/////
        wStrSQL2 &= ") "
        wStrSQL2 &= "VALUES "
        wStrSQL2 &= "( "
        wStrSQL2 = wStrSQL2 & "    " & wIntMaxNo & ", "
        wStrSQL2 &= gStrGdsSQL
        wStrSQL2 &= ") "

        cmdSQL = New ADODB.Command()
        cmdSQL.ActiveConnection = gdbSysConnection
        'cmdSQL.ActiveConnection = gdbSysConnection.ConnectionString
        cmdSQL.CommandText = wStrSQL2
        cmdSQL.Execute()

        '***----- 登録エラーチェック
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, wIntBtn, "KJ04", "Make_InsSQL", "" & Err.Number & "", "登録２")
            gdbSysConnection.RollbackTrans()
            gErrNum = FAILURE
            Unload6(Me)
            Exit Sub
        End If

        '***----- トランザクション終了
        gdbSysConnection.CommitTrans()

        BlnRet = True

        Err.Clear()

    End Sub

End Class
