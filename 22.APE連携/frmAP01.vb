' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports System
Imports System.Text
Imports System.IO

Friend Class frmAP01

    Private objRecordset As ADODB.Recordset 'ＡＤＯレコードセット
    Private objRec_TOU As ADODB.Recordset 'ＡＤＯレコードセット 当月データ
    Private objRec_RUI As ADODB.Recordset 'ＡＤＯレコードセット 累計データ
    Private objRec_ZNT As ADODB.Recordset 'ＡＤＯレコードセット 前年当月データ
    Private objRec_ZNR As ADODB.Recordset 'ＡＤＯレコードセット 前年累計データ
    Private mFrm_id As Integer      '出力フォームハンドル
    Private FormID As String = ""   '画面ID
    Private PrmDate As String = ""  'グローバル「管理年月」
    Private TPrmDate As String = "" 'グローバル「管理年月」退避
    Private StrDateF As String = "" '集計年月From
    Private StrDateT As String = "" '集計年月To
    Private LngNewC As Integer      '新車当月台数合計
    Private LngOldC As Integer      '中古車当月台数合計
    Private LngRNewC As Integer     '新車累計台数合計
    Private LngROldC As Integer     '中古車累計台数合計
    Private Prt_com As Object       '印刷ファイル共通画面オブジェクト
    Private LastMakeFileNm As String    '最後に作成したバックアップファイル名
    Private LastMakeFileDt As String    '最後に作成したバックアップファイルの作成日時
    Private RetErrBtn As Integer
    Private Myhwnd As Long             'ウインドウハンドル
    Private MyId As String             '業務ＩＤ
    Private ErrMod As String           'エラー発生関数名
    Private ErrNum As String           'エラーナンバー
    Private ErrDes As String           'エラーメッセージ
    Private wIntBtn As Short           '押下ボタン返り値
    '2021/03/17 START
    Private ApeFileErr As Boolean      'APEファイルエラーレコード有無
    Private ApeChkName As String
    '2021/03/17 END


    '--------------------------------------
    '概要
    '【APE連携ファイル出力】×ボタン押下時
    '担当者
    '   宇根 一博
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       2011/03/17 　新規作成
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
        On Error Resume Next
        Err.Clear()

        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            '遷移先にメインメニュー画面をセットする
            NextScreenId = "KK21"
        End If

    End Sub

    '--------------------------------------
    '概要
    '【APE連携ファイル出力】フォームアンロード時
    '担当者
    '   宇根 一博
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       2011/03/17 　新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        On Error Resume Next
        Err.Clear()

        'EXCLUDED: Me = Nothing

    End Sub


    '--------------------------------------
    '概要
    ' APE連携ファイル出力
    '担当者
    '   宇根 一博
    '履歴
    '       2011/03/17 　新規作成
    '--------------------------------------
    Private Function Print_Main(ByRef PrintFLG As Short) As Short
        Dim wStrSQL As String = ""       'ＳＱＬ格納
        Dim wIntBtn As Short             '返り値
        Dim wIntRtn As Short             '押下ボタン返り値
        Dim wIntZtn As String            '全角・半角数字チェック返り値
        Dim wStrStore As String = ""     '店舗情報　販売店
        Dim lngNullCNT As Integer        'NULLチェックカウンター
        Dim MyRadioButton As RadioButton 'ラジオボタンのチェック
        Dim hankakuChkFlg As Short
        Dim file As System.IO.FileStream
        Dim writer As IO.StreamWriter
        Dim listWriter As IO.StreamWriter
        Dim file_name As String
        Dim NG_file_name As String
        Dim out As String = ""
        Dim output As IO.StreamWriter
        Dim output_NG As IO.StreamWriter
        Dim listFile As System.IO.FileStream
        Dim enc As System.Text.Encoding = System.Text.Encoding.GetEncoding("shift_jis")    '文字コード設定(Shift JIS) 
        Dim fileNo As Integer = FreeFile()    'FileOpen記述時に必要なﾌｧｲﾙNo
        Dim file_cnt As Integer = 1    'ファイルカウント
        Dim out_cnt As Integer = 0     '出力済みレコードカウント
        Dim rc_cnt As Integer          '１ファイル内のレコードカウント
        Dim file_nm As String          'ファイル名変数宣言
        Dim km_out As String           'APE連携ファイル用項目名
        Dim listKm_out As String = ""  'APE連携データ一覧用項目名
        Dim work As String
        Dim work2 As String
        Dim work3 As String
        Dim work4 As String
        Dim work5 As String
        Dim FilePath As String         'ファイルパス

        Dim Ret As Short
        Dim nowTime As String          '現在時刻
        '2021/02/08 START
        Dim workPref As String         '都道府県分割用ワーク(都道府県)
        Dim workcities As String       '都道府県分割用ワーク(市区町村)
        '2021/02/08 END

        '2021/03/17 START
        Dim fileList As New List(Of String)
        ApeFileErr = False
        '2021/03/17 END

        On Error Resume Next
        Err.Clear()

        Print_Main = FAILURE

        errflg = 0

        'レジストリ取得設定
        Ret = ZZ00_Com.com_getEnvParam("PATH_PRTFMT_APEDIR", FilePath)
        If FilePath = "" Then
            Call ZZ00_Com.com_showMessage("AP01E05", mFrm_id, wIntBtn)
            errflg = 1
            Exit Function
        End If

        '抽出条件チェック
        '保証IDTBL・お客様基本TBL・お客様個人TBL・所有者履歴TBL・車両情報TBL・メーカーマスタTBLより取得するデータ

        wStrSQL = ""
        wStrSQL &= "SELECT TTB_WRRID_EX.gds_asrid, "
        wStrSQL &= "TTB_CSTSTD_EX.cst_fstname1, TTB_CSTSTD_EX.cst_lstname1, TTB_CSTSTD_EX.cst_zip, TTB_CSTSTD_EX.cst_addr1, TTB_CSTSTD_EX.cst_addr2, TTB_CSTSTD_EX.cst_addr3, TTB_CSTSTD_EX.cst_tel, TTB_CSTSTD_EX.cst_update, "
        wStrSQL &= "TTB_CSTPSN_EX.cst_mobile, "
        wStrSQL &= "HST_OWNHST_EX.own_strdate, "
        wStrSQL &= "TTB_GDSINF_EX.gds_frmhed, TTB_GDSINF_EX.gds_frmno, TTB_GDSINF_EX.gds_salesdate, TTB_GDSINF_EX.gds_rgtdate, TTB_GDSINF_EX.gds_rgtfstdate, TTB_GDSINF_EX.gds_rgtkana, TTB_GDSINF_EX.gds_rgtarea, TTB_GDSINF_EX.gds_rgtno, "
        wStrSQL &= "MTB_MAKER.maker_cd "
        wStrSQL &= "FROM ((((MTB_MAKER LEFT JOIN (select cst_cd, maker_cd, gds_frmhed, gds_frmno, gds_salesdate, gds_rgtdate, gds_rgtfstdate, gds_rgtkana, gds_rgtarea, gds_rgtno from TTB_GDSINF where cst_cd <> null and del_flg = False) as TTB_GDSINF_EX ON TTB_GDSINF_EX.maker_cd = MTB_MAKER.maker_cd) "
        wStrSQL &= "LEFT JOIN (select cst_cd, cst_fstname1, cst_lstname1, cst_zip, cst_addr1, cst_addr2, cst_addr3, cst_tel, del_flg, cst_update from TTB_CSTSTD) as TTB_CSTSTD_EX ON TTB_CSTSTD_EX.cst_cd = TTB_GDSINF_EX.cst_cd) "
        wStrSQL &= "LEFT JOIN (select cst_cd, cst_mobile from TTB_CSTPSN where del_flg = False) as TTB_CSTPSN_EX ON TTB_CSTPSN_EX.cst_cd = TTB_GDSINF_EX.cst_cd) "
        wStrSQL &= "LEFT JOIN (select cst_cd, gds_frmhed, gds_frmno, gds_asrid, del_flg from TTB_WRRID where del_flg = False) as TTB_WRRID_EX ON TTB_WRRID_EX.cst_cd = TTB_GDSINF_EX.cst_cd	AND TTB_WRRID_EX.gds_frmhed = TTB_GDSINF_EX.gds_frmhed AND TTB_WRRID_EX.gds_frmno = TTB_GDSINF_EX.gds_frmno) "
        wStrSQL &= "LEFT JOIN (select cst_cd, own_frmhed, own_frmno, own_strdate, own_enddate from HST_OWNHST where own_enddate Is null and del_flg = false) as HST_OWNHST_EX ON HST_OWNHST_EX.cst_cd = TTB_GDSINF_EX.cst_cd AND HST_OWNHST_EX.own_frmhed = TTB_GDSINF_EX.gds_frmhed AND HST_OWNHST_EX.own_frmno = TTB_GDSINF_EX.gds_frmno "
        wStrSQL &= ""

        For Each MyRadioButton In MyRadioButon.Controls
            If (MyRadioButton.Checked) Then

                Select Case MyRadioButton.Text
                    Case "H"
                        wStrSQL &= "WHERE MTB_MAKER.maker_cd = " & MAKER_H
                    Case "Y"
                        wStrSQL &= "WHERE MTB_MAKER.maker_cd = " & MAKER_Y
                    Case "S"
                        wStrSQL &= "WHERE MTB_MAKER.maker_cd = " & MAKER_S
                    Case "K"
                        wStrSQL &= "WHERE MTB_MAKER.maker_cd = " & MAKER_K
                End Select

            End If
        Next

        wStrSQL &= " AND MTB_MAKER.del_flg = false"
        wStrSQL &= " AND TTB_CSTSTD_EX.del_flg = false"
        wStrSQL &= " AND ((TTB_GDSINF.gds_rgtdate >= #" & GcDate1.Text & "#"
        wStrSQL &= " AND TTB_GDSINF.gds_rgtdate <= #" & GcDate2.Text & "#)"
        wStrSQL &= " OR (TTB_GDSINF.gds_salesdate >= #" & GcDate1.Text & "#"
        wStrSQL &= " AND TTB_GDSINF.gds_salesdate <= #" & GcDate2.Text & "#)"
        wStrSQL &= " OR (HST_OWNHST.own_strdate >= #" & GcDate1.Text & "#"
        wStrSQL &= " AND HST_OWNHST.own_strdate <= #" & GcDate2.Text & "#)"
        wStrSQL &= " OR (TTB_GDSINF.gds_rgtfstdate >= #" & GcDate1.Text & "#"
        wStrSQL &= " AND TTB_GDSINF.gds_rgtfstdate <= #" & GcDate2.Text & "#)"
        wStrSQL &= " OR (TTB_CSTSTD.cst_update >= #" & GcDate1.Text & " 00:00:00#"
        wStrSQL &= " AND TTB_CSTSTD.cst_update <= #" & GcDate2.Text & " 23:59:59#)) "


        wIntRtn = ZZ00_Com.com_makNewRecordset(SysDb, wStrSQL, "", objRecordset)

        '出力データが1件も存在しない時、メッセージ表示
        If objRecordset.RecordCount = 0 Then
            'メッセージ出力
            Call ZZ00_Com.com_showMessage("AP01E02", mFrm_id, wIntBtn)
            'レコードセット開放
            objRecordset = Nothing
            errflg = 1

            Exit Function
        End If

        'レコード最大数チェック
        If objRecordset.RecordCount > MAX_RECORD_COUNT Then
            'メッセージ出力
            Call ZZ00_Com.com_showMessage("AP01E08", mFrm_id, wIntBtn)
            'レコードセット開放
            objRecordset = Nothing
            errflg = 1

            Exit Function
        End If


        'APE連携ファイル・APE連携データ一覧表へ出力する

        'APE連携ファイル作成処理////////////////////////////////////////////////////////////////////////////////////////////////////

        'ファイル名設定
        file_nm = "APE_" & DateTime.Now.ToString("yyyyMMdd_HHmmss_0") & file_cnt & ".csv"

        nowTime = DateTime.Now.ToString("yyyyMMdd_HHmmss_0")

        'ファイル作成、文字コード指定
        writer = New IO.StreamWriter(FilePath & file_nm, True, System.Text.Encoding.GetEncoding("Shift-JIS"))
        '2021/03/17 START
        fileList.Add(FilePath & file_nm)
        '2021/03/17 END
        '項目行用変数 

        '「顧客名」をセット
        km_out = km_cus & ","
        '「自宅郵便番号」をセット 
        km_out = km_out & km_addnum & ","
        '「自宅住所１」をセット 
        km_out = km_out & km_add1 & ","
        '「自宅住所２」をセット 
        km_out = km_out & km_add2 & ","
        '2021/02/08 START
        '「自宅住所３」をセット 
        km_out = km_out & km_add3 & ","
        '「自宅住所４」をセット 
        km_out = km_out & km_add4 & ","
        '2021/02/08 END
        '「自宅」をセット 
        km_out = km_out & km_jita & ","
        '「電話」をセット 
        km_out = km_out & km_jita_de & ","
        '「番号」をセット 
        km_out = km_out & km_jita_ba & ","
        '「携帯」をセット 
        km_out = km_out & km_kei & ","
        '「電話」をセット 
        km_out = km_out & km_kei_de & ","
        '「番号」をセット 
        km_out = km_out & km_kei_ba & ","
        '「登録地」をセット 
        km_out = km_out & km_regare & ","
        '「登録番号」をセット 
        km_out = km_out & km_regnum & ","
        '「車台番号」をセット 
        km_out = km_out & km_frmnum & ","
        '「型式」をセット 
        km_out = km_out & km_frmhed & ","
        '「最終お買上日」をセット 
        km_out = km_out & km_buydt & ","
        '「納車日」をセット 
        km_out = km_out & km_nosdt

        '「保証ID」有りの時 
        If CheckBox1.Checked Then
            '「保証ID」をセット 
            km_out = km_out & "," & km_hosyoid
        End If

        '項目行出力 
        writer.Write(km_out)

        '改行 
        writer.Write(vbCrLf)


        'APE連携データ一覧表作成処理/////////////////////////////////////////////////////////////////////////////////////////////

        'ファイル名設定
        file_name = "APEチェックリスト_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".txt"

        '「チェック」が"NG"時の出力ファイル名設定
        NG_file_name = "temp.txt"

        '「チェック」が"OK"時の出力先設定
        output = New System.IO.StreamWriter(FilePath & file_name, True, enc)
        '2021/03/17 START
        ApeChkName = FilePath & file_name
        '2021/03/17 END
        'チェック」が"NG"時の出力先設定 //
        output_NG = New System.IO.StreamWriter(FilePath & NG_file_name, True, enc)


        '// 項目名のみ出力する //
        listKm_out = km_hosyoid                     '保証ID
        listKm_out = listKm_out & Space(5)
        listKm_out = listKm_out & km_cus            '顧客名
        listKm_out = listKm_out & Space(9)
        listKm_out = listKm_out & km_jitaku_addnum  '郵便
        listKm_out = listKm_out & Space(4)
        '2021/02/17 START
        '        listKm_out = listKm_out & km_add            '住所
        listKm_out = listKm_out & km_add1           '住所１
        listKm_out = listKm_out & Space(37)
        listKm_out = listKm_out & km_add2           '住所２
        listKm_out = listKm_out & Space(37)
        listKm_out = listKm_out & km_add3           '住所３
        listKm_out = listKm_out & Space(37)
        listKm_out = listKm_out & km_add4           '住所４
        '2021/02/17 END
        listKm_out = listKm_out & Space(37)
        listKm_out = listKm_out & km_frmhed         '型式
        listKm_out = listKm_out & Space(3)
        listKm_out = listKm_out & km_syadai_No      '車台No
        listKm_out = listKm_out & Space(2)
        listKm_out = listKm_out & km_lastbuydt      '最終買上日
        listKm_out = listKm_out & Space(1)
        listKm_out = listKm_out & km_nosdt          '納車日
        listKm_out = listKm_out & vbCrLf
        listKm_out = listKm_out & Space(4)
        listKm_out = listKm_out & km_ck             'CK
        listKm_out = listKm_out & Space(1)
        listKm_out = listKm_out & km_error_Con      'エラー内容
        listKm_out = listKm_out & vbCrLf

        output.Write(listKm_out)                    '出力


        '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        Do Until objRecordset.EOF

            '初期化
            strCheck = "OK"
            strErr_con = ""
            strCus_nm = ""
            strAddr_num = ""
            strAddr1 = ""
            strAddr2 = ""
            '2021/02/08 START
            strAddr3 = ""
            strAddr4 = ""
            '2021/02/08 END
            strPhn_num_ban = ""
            strPhn_num_den = ""
            strPhn_num_jita = ""
            intKei_num_ban = ""
            intKei_num_den = ""
            strKei_num_kei = ""
            strReg_area = ""
            strReg_num = ""
            strFrm_num = ""
            strFrm_hed = ""
            datNosya_dt = ""
            datBuy_dt = ""
            strHosyo_id = ""
            '2021/02/18 START
            workPref = ""
            workcities = ""
            '2021/02/18 END


            '必須チェック/////////////////////////////////////////////////////////////////////////////////////////////////////////

            '顧客名
            If IsDBNull(objRecordset.Fields("cst_fstname1").Value) And IsDBNull(objRecordset.Fields("cst_lstname1").Value) Then
                strCheck = "NG"
                strErr_con = "顧客名は必須です。／"
            End If

            '自宅郵便番号
            If IsDBNull(objRecordset.Fields("cst_zip").Value) Then
                strCheck = "NG"
                strErr_con = strErr_con & "自宅郵便番号は必須です。／"
            End If

            '自宅住所
            '2021/02/08 START
            'If IsDBNull(objRecordset.Fields("cst_addr1").Value) And IsDBNull(objRecordset.Fields("cst_addr2").Value) And IsDBNull(objRecordset.Fields("cst_addr3").Value) Then
            '    strCheck = "NG"
            '    strErr_con = strErr_con & "自宅住所１は必須です。／"
            'End If
            If IsDBNull(objRecordset.Fields("cst_addr1").Value) Then
                strCheck = "NG"
                '2021/05/18 START
                strErr_con = strErr_con & "自宅住所１（都道府県）は必須です。／"
                strErr_con = strErr_con & "自宅住所２（市町村）は必須です。／"
                '                strErr_con = strErr_con & "自宅住所１は必須です。／"
                '               strErr_con = strErr_con & "自宅住所２は必須です。／"
                '2021/05/18 END
            Else
                '都道府県分割
                workPref = funcPrefSplit(StrConv(nullChk(objRecordset.Fields("cst_addr1").Value), VbStrConv.Wide), workcities)
                If workPref.Length = 0 Then
                    strCheck = "NG"
                    '2021/05/18 START
                    strErr_con = strErr_con & "自宅住所１（都道府県）は必須です。／"
                    '                    strErr_con = strErr_con & "自宅住所１は必須です。／"
                    '2021/05/18 END
                End If
                If workcities.Length = 0 Then
                    strCheck = "NG"
                    '2021/05/18 START
                    strErr_con = strErr_con & "自宅住所２（市町村）は必須です。／"
                    '                    strErr_con = strErr_con & "自宅住所２は必須です。／"
                    '2021/05/18 END
                End If
            End If
            If IsDBNull(objRecordset.Fields("cst_addr2").Value) Then
                strCheck = "NG"
                '2021/05/18 START
                strErr_con = strErr_con & "自宅住所３（番地）は必須です。／"
                '                strErr_con = strErr_con & "自宅住所３は必須です。／"
                '2021/05/18 END
            End If
            '2021/02/08 END

            '//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '取得したレコードセット

            '顧客名///////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '全角変換
            work = StrConv(nullChk(objRecordset.Fields("cst_fstname1").Value) + nullChk(objRecordset.Fields("cst_lstname1").Value), VbStrConv.Wide)
            '空白削除
            work2 = work.Replace("　", "")

            '2013/02/19 upd start
            'If work2.Length > 21 Then
            '    strCus_nm = Strings.Left(work2, 21)
            'Else
            '    strCus_nm = work2
            'End If
            ''桁数チェック
            'If (objRecordset.Fields("cst_fstname1").Value.ToString + objRecordset.Fields("cst_lstname1").Value.ToString).Length > 21 Then
            '    strErr_con = strErr_con & "顧客名は先頭全角２１文字まで出力しています。／"
            'End If

            strCus_nm = work2

            '2013/02/19 upd end

            '自宅郵便番号//////////////////////////////////////////////////////////////////////////////////////////////////////////

            '半角変換
            work = StrConv(objRecordset.Fields("cst_zip").Value.ToString, VbStrConv.Narrow)
            '空白削除
            work2 = work.Replace(" ", "")

            If objRecordset.Fields("cst_zip").Value.ToString.Length > 7 Then
                strAddr_num = Strings.Left(work2, 7)
            Else
                strAddr_num = work2
            End If

            '桁数チェック
            If objRecordset.Fields("cst_zip").Value.ToString.Length > 7 Then
                strErr_con = strErr_con & "自宅郵便番号は先頭半角数字７文字まで出力しています。／"
            End If

            '自宅住所１///////////////////////////////////////////////////////////////////////////////////////////////////////////

            '全角変換
            '2021/02/08 START
            strAddr1 = workPref
            strAddr2 = Strings.Left(workcities.Replace("　", ""), 40)
            strAddr3 = Strings.Left(StrConv(nullChk(objRecordset.Fields("cst_addr2").Value), VbStrConv.Wide).Replace("　", ""), 40)
            strAddr4 = Strings.Left(StrConv(nullChk(objRecordset.Fields("cst_addr3").Value), VbStrConv.Wide).Replace("　", ""), 40)

            'work = StrConv(nullChk(objRecordset.Fields("cst_addr1").Value) + nullChk(objRecordset.Fields("cst_addr2").Value) + nullChk(objRecordset.Fields("cst_addr3").Value), VbStrConv.Wide)
            ''空白削除
            'work2 = work.Replace("　", "")

            ''2013/02/19 upd start
            ''If work2.Length > 20 Then
            ''    strAddr1 = Strings.Left(work2, 20)
            'If work2.Length > 40 Then
            '    strAddr1 = Strings.Left(work2, 40)
            '    '2013/02/19 upd start
            'Else
            '    strAddr1 = work2
            'End If

            ''自宅住所２//////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ''2013/02/19 upd start
            ''If work2.Length > 20 Then
            ''    If work2.Length < 41 Then
            ''        strAddr2 = Mid(work2, 21, work2.Length - 19)
            ''    ElseIf work2.Length > 40 Then
            ''        strAddr2 = Mid(work2, 21, 20)
            ''    End If
            ''End If

            'If work2.Length > 40 Then
            '    If work2.Length < 81 Then
            '        strAddr2 = Mid(work2, 41, work2.Length - 39)
            '    ElseIf work2.Length > 80 Then
            '        strAddr2 = Mid(work2, 41, 40)
            '    End If
            'End If
            ''2013/02/19 upd end

            ''桁数チェック
            ''2013/02/19 upd start
            ''If work2.Length > 40 Then
            ''    strErr_con = strErr_con & "自宅住所は先頭全角４０文字まで出力しています。／"
            ''End If
            'If work2.Length > 80 Then
            '    strErr_con = strErr_con & "自宅住所は先頭全角８０文字まで出力しています。／"
            'End If
            ''2013/02/19 upd end
            '2021/02/08 END


            '自宅
            '電話
            '番号//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            'nullチェック
            work = nullChk(objRecordset.Fields("cst_tel").Value)
            '空白削除
            work2 = work.Replace(" ", "").Replace("　", "").Replace("-", "")

            '半角数字チェック
            wIntZtn = hankakuSuujiChk(work2, hankakuChkFlg)

            If hankakuChkFlg = 1 Then
                strErr_con = strErr_con & "自宅電話番号に半角数字以外が存在します。／"
            End If

            'modified yukuta start
            If wIntZtn.Length < 4 Then
                strPhn_num_ban = ""
                strPhn_num_den = ""
                strPhn_num_jita = ""
            ElseIf wIntZtn.Length = 4 Then
                'modified yukuta end
                strPhn_num_ban = Format6(wIntZtn, "0000")
                strPhn_num_den = "0000"
                strPhn_num_jita = "00"
            ElseIf wIntZtn.Length > 4 And wIntZtn.Length <= 8 Then
                strPhn_num_ban = Strings.Right(wIntZtn, 4)
                strPhn_num_den = Format6(wIntZtn.Substring(0, wIntZtn.Length - 4), "0000")
                strPhn_num_jita = "00"
            ElseIf wIntZtn.Length = 9 Then
                strPhn_num_ban = Strings.Right(wIntZtn, 4)
                strPhn_num_den = Strings.Mid(wIntZtn, wIntZtn.Length - 7, 4)
                strPhn_num_jita = Format6(Strings.Left(wIntZtn, wIntZtn.Length - 8), "00")
            ElseIf wIntZtn.Length = 10 Then
                strPhn_num_ban = Strings.Right(wIntZtn, 4)
                strPhn_num_den = Strings.Left(wIntZtn, Len(wIntZtn) - 4).Substring(2)
                strPhn_num_jita = Strings.Left(wIntZtn, 2)
                '2013/02/19 upd start
                'ElseIf wIntZtn.Length = 11 Then
                '    strPhn_num_ban = Strings.Right(wIntZtn, 4)
                '    strPhn_num_den = Strings.Left(wIntZtn, Len(wIntZtn) - 4).Substring(3)
                '    strPhn_num_jita = Strings.Left(wIntZtn, 3)
                'ElseIf wIntZtn.Length > 11 Then
                '    strPhn_num_ban = Strings.Right(wIntZtn, 4)
                '    strPhn_num_den = Strings.Mid(wIntZtn, wIntZtn.Length - 7, 4)
                '    strPhn_num_jita = Strings.Mid(wIntZtn, wIntZtn.Length - 10, 3)
                'End If
            ElseIf wIntZtn.Length > 10 Then
                strPhn_num_ban = Strings.Right(wIntZtn, 4)
                strPhn_num_den = Strings.Mid(wIntZtn, wIntZtn.Length - 7, 4)
                strPhn_num_jita = Strings.Mid(wIntZtn, wIntZtn.Length - 9, 2)
            End If
            '2013/02/19 upd end

            '桁数チェック
            '2013/02/19 upd start
            'If wIntZtn.Length > 11 Then
            '    strErr_con = strErr_con & "自宅電話番号は先頭半角数字１１文字まで出力しています。／"
            'End If
            If wIntZtn.Length > 10 Then
                strErr_con = strErr_con & "自宅電話番号は先頭半角数字１０文字まで出力しています。／"
            End If
            '2013/02/19 upd end


            '携帯
            '電話
            '番号///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            'nullチェック
            work = nullChk(objRecordset.Fields("cst_mobile").Value)
            '空白削除
            work2 = work.Replace(" ", "").Replace("　", "").Replace("-", "")

            '半角数字チェック
            wIntZtn = hankakuSuujiChk(work2, hankakuChkFlg)

            If hankakuChkFlg = 1 Then
                strErr_con = strErr_con & "携帯電話番号に半角数字以外が存在します。／"
            End If

            If wIntZtn.Length < 11 Then
                intKei_num_ban = ""
                intKei_num_den = ""
                strKei_num_kei = ""
            ElseIf wIntZtn.Length = 11 Then
                intKei_num_ban = Strings.Right(wIntZtn, 4)
                intKei_num_den = Strings.Left(wIntZtn, Len(wIntZtn) - 4).Substring(3)
                strKei_num_kei = Strings.Left(wIntZtn, 3)
            ElseIf wIntZtn.Length > 11 Then
                intKei_num_ban = ""
                intKei_num_den = ""
                strKei_num_kei = ""
            End If


            '登録地///////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '全角変換
            work = StrConv(nullChk(objRecordset.Fields("gds_rgtarea").Value), VbStrConv.Wide)
            work2 = StrConv(nullChk(objRecordset.Fields("gds_rgtkana").Value), VbStrConv.Wide)
            '空白削除
            work3 = work.Replace("　", "")
            work4 = work2.Replace("　", "")

            '2013/02/19 upd start
            'If (work3 + work4).Length > 5 Then
            '    strReg_area = Strings.Left((work3 + work4), 5)
            'Else
            strReg_area = (work3 + work4)
            'End If

            ''桁数チェック
            'If (work3 + work4).Length > 5 Then
            '    strErr_con = strErr_con & "登録地は先頭全角５文字まで出力しています。／"
            'End If
            '2013/02/19 upd end


            '登録番号//////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            'nullチェック
            work = nullChk(objRecordset.Fields("gds_rgtno").Value)
            '空白削除
            work2 = work.Replace(" ", "").Replace("　", "")

            '半角数字チェック
            wIntZtn = hankakuSuujiChk(work2, hankakuChkFlg)

            If hankakuChkFlg = 1 Then
                strErr_con = strErr_con & "登録番号に半角数字以外が存在します。／"
            End If

            '2013/02/19 upd start
            'If wIntZtn.Length > 6 Then
            '    strReg_num = Strings.Left(wIntZtn, 6)
            'Else
            strReg_num = wIntZtn
            'End If

            ''桁数チェック
            'If wIntZtn.Length > 6 Then
            '    strErr_con = strErr_con & "登録番号は先頭半角数字６文字まで出力しています。／"
            'End If
            '2013/02/19 upd end


            '車台番号///////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            'nullチェック
            work = nullChk(objRecordset.Fields("gds_frmno").Value)
            '空白削除
            work2 = work.Replace(" ", "").Replace("　", "")

            '半角数字チェック
            wIntZtn = hankakuSuujiChk(work2, hankakuChkFlg)

            If hankakuChkFlg = 1 Then
                strErr_con = strErr_con & "車台番号に半角数字以外が存在します。／"
            End If

            If wIntZtn.Length > 7 Then
                strFrm_num = Strings.Left(wIntZtn, 7)
            Else
                strFrm_num = wIntZtn
            End If

            '桁数チェック
            If wIntZtn.Length > 7 Then
                strErr_con = strErr_con & "車台番号は先頭半角数字７文字まで出力しています。／"
            End If

            '型式/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '半角変換
            work = StrConv(nullChk(objRecordset.Fields("gds_frmhed").Value), VbStrConv.Narrow)
            '空白
            work2 = work.Replace(" ", "")

            '2013/02/19 upd start
            'If work2.Length > 6 Then
            '    strFrm_hed = Strings.Left(work2, 6)
            If work2.Length > 4 Then
                strFrm_hed = Strings.Left(work2, 4)
            Else
                strFrm_hed = work2
            End If

            '桁数チェック
            'If work2.Length > 6 Then
            '    strErr_con = strErr_con & "型式は先頭半角英数字６文字まで出力しています。／"
            'End If
            If work2.Length > 4 Then
                strErr_con = strErr_con & "型式は先頭半角英数字４文字まで出力しています。／"
            End If
            '2013/02/19 upd end

            '納車日
            '最終お買上年月日
            '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            work = Format6(nullChk(objRecordset.Fields("gds_rgtdate").Value), "YYYY/MM/DD")
            work2 = Format6(nullChk(objRecordset.Fields("gds_salesdate").Value), "YYYY/MM/DD")
            work3 = Format6(nullChk(objRecordset.Fields("own_strdate").Value), "YYYY/MM/DD")
            work4 = Format6(nullChk(objRecordset.Fields("gds_rgtfstdate").Value), "YYYY/MM/DD")
            work5 = Format6(nullChk(objRecordset.Fields("cst_update").Value), "YYYY/MM/DD")


            '登録年月日の判定 
            If work >= GcDate1.Text And work <= GcDate2.Text Then
                '納車日
                datNosya_dt = work
                '最終お買上年月日
                If work2 = "" Then
                    datBuy_dt = work
                Else
                    datBuy_dt = work2
                End If

                'お買上年月日の判定
            ElseIf work2 >= GcDate1.Text And work2 <= GcDate2.Text Then
                '納車日
                If work4 <> "" Then
                    datNosya_dt = work4
                ElseIf work4 = "" And work = "" Then
                    datNosya_dt = work2
                ElseIf work < GcDate1.Text Then
                    datNosya_dt = work
                End If
                '最終お買上年月日
                datBuy_dt = work2

                '所有開始年月日の判定
            ElseIf work3 >= GcDate1.Text And work3 <= GcDate2.Text Then
                '納車日
                If work <> "" Then
                    datNosya_dt = work
                ElseIf work4 <> "" Then
                    datNosya_dt = work4
                ElseIf work = "" And work4 = "" Then
                    datNosya_dt = work3
                End If
                '最終お買上年月日
                If work2 = "" Then
                    datBuy_dt = work3
                ElseIf work2 < GcDate1.Text Then
                    datBuy_dt = work2
                End If

                '初年度登録年月日の判定
            ElseIf work4 >= GcDate1.Text And work4 <= GcDate2.Text Then
                '納車日
                If work <> "" Then
                    datNosya_dt = work
                ElseIf work = "" Then
                    datNosya_dt = work4
                End If
                '最終お買上年月日
                If work2 <> "" Then
                    datBuy_dt = work2
                ElseIf work2 = "" Then
                    datBuy_dt = work4
                End If

                '最終更新日時の判定
            ElseIf work5 >= GcDate1.Text And work5 <= GcDate2.Text Then
                '納車日
                If work <> "" Then
                    datNosya_dt = work
                ElseIf work2 <> "" Then
                    datNosya_dt = work4
                ElseIf work3 <> "" Then
                    datNosya_dt = work3
                ElseIf work4 <> "" Then
                    datNosya_dt = work4
                Else
                    datNosya_dt = work5
                End If
                '最終お買上年月日
                If work2 <> "" Then
                    datBuy_dt = work2
                ElseIf work3 <> "" Then
                    datBuy_dt = work3
                ElseIf work <> "" Then
                    datBuy_dt = work
                ElseIf work4 <> "" Then
                    datBuy_dt = work4
                Else
                    datBuy_dt = work5
                End If

            End If

            '保有車注意エラー条件
            '最終お買上日////////////////////////////////////////////////////////////////////////////////////////////////////////

            work = Trim(Format6(datBuy_dt, "YYYY/MM/DD"))
            work2 = Trim(Format6(datNosya_dt, "YYYY/MM/DD"))

            If work.Length > 10 Then
                strErr_con = strErr_con & "最終お買上日は先頭半角数字１０文字まで出力しています。／"
            End If
            If work > Format6(Now, "YYYY/MM/DD") Then
                strErr_con = strErr_con & "最終お買上日は未来日は指定できません。／"
            End If

            '納車日//////////////////////////////////////////////////////////////////////////////////////////////////////////////

            If work2.Length > 10 Then
                strErr_con = strErr_con & "納車日は半角数字１０文字まで出力しています／"
            End If
            If work2 <> "" Then
                If work2 > Format6(Now, "YYYY/MM/DD") Then
                    strErr_con = strErr_con & "納車日は未来日は指定できません。／"
                End If
            End If

            '保証ID////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '半角変換
            work = StrConv(nullChk(objRecordset.Fields("gds_asrid").Value), VbStrConv.Narrow)
            '空白
            work2 = work.Replace(" ", "")

            '半角数字チェック
            wIntZtn = hankakuSuujiChk(work2, hankakuChkFlg)

            If hankakuChkFlg = 1 Then
                strErr_con = strErr_con & "保証IDに半角数字以外が存在します。／"
            End If

            If wIntZtn.Length > 10 Then
                strHosyo_id = Strings.Left(wIntZtn, 10)
            Else
                strHosyo_id = wIntZtn
            End If

            '桁数チェック
            If wIntZtn.Length > 10 Then
                strErr_con = strErr_con & "保証IDは先頭半角数字１０文字まで出力しています。／"
            End If

            'APE連携ファイル/////////////////////////////////////////////////////////////////////////////////////////

            '出力済み総レコードカウント
            out_cnt = out_cnt + 1

            'ファイル名設定
            'APE連携ファイル
            If file_cnt < 10 Then
                '9ファイル目までのファイル名命名
                file_nm = "APE_" & DateTime.Now.ToString("yyyyMMdd_HHmmss_0") & file_cnt & ".csv"
            Else
                '10ファイル目以降のファイル名命名
                file_nm = "APE_" & DateTime.Now.ToString("yyyyMMdd_HHmmss_") & file_cnt & ".csv"
            End If

            Call APEfile(writer)
            '2021/03/17 START
            If strCheck.Equals("NG") Then
                ApeFileErr = True
            End If
            '2021/03/17 END
            'APE連携データ一覧表////////////////////////////////////////////////////////////////////////////////


            'APE連携データ一覧表出力処理
            '「チェック」が"OK"か"NG"かの判定と、 ﾓｼﾞｭｰﾙ「APE_Output_List」の呼び出し
            If strCheck = "OK" Then
                Call APE_Output_List(output)
            Else
                '「チェック」が"NG"時の一時的な出力先設定 
                Call APE_Output_List(output_NG)
            End If

            '/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            '2021/02/18 START
            '次のレコードを読み込む
            objRecordset.MoveNext()

            '出力レコード40以上ならファイル作成
            If out_cnt > 39 And Not objRecordset.EOF Then
                'If out_cnt > 40 Then
                '2021/02/18 END

                'APE連携ファイル書き込みを閉じる
                writer.Close()

                'ファイルカウントアップ
                file_cnt = file_cnt + 1

                'ファイル名設定
                file_nm = "APE_" & nowTime & file_cnt & ".csv"

                'ファイル作成、文字コード指定
                writer = New IO.StreamWriter(FilePath & file_nm, True, System.Text.Encoding.GetEncoding("Shift-JIS"))

                '2021/03/17 START
                fileList.Add(FilePath & file_nm)
                '2021/03/17 END

                '項目行用変数 

                '「顧客名」をセット
                km_out = km_cus & ","
                '「自宅郵便番号」をセット 
                km_out = km_out & km_addnum & ","
                '「自宅住所１」をセット 
                km_out = km_out & km_add1 & ","
                '「自宅住所２」をセット 
                km_out = km_out & km_add2 & ","
                '2021/02/08 START
                '「自宅住所３」をセット 
                km_out = km_out & km_add3 & ","
                '「自宅住所４」をセット 
                km_out = km_out & km_add4 & ","
                '2021/02/08 END
                '「自宅」をセット 
                km_out = km_out & km_jita & ","
                '「電話」をセット 
                km_out = km_out & km_jita_de & ","
                '「番号」をセット 
                km_out = km_out & km_jita_ba & ","
                '「携帯」をセット 
                km_out = km_out & km_kei & ","
                '「電話」をセット 
                km_out = km_out & km_kei_de & ","
                '「番号」をセット 
                km_out = km_out & km_kei_ba & ","
                '「登録地」をセット 
                km_out = km_out & km_regare & ","
                '「登録番号」をセット 
                km_out = km_out & km_regnum & ","
                '「車台番号」をセット 
                km_out = km_out & km_frmnum & ","
                '「型式」をセット 
                km_out = km_out & km_frmhed & ","
                '「最終お買上日」をセット 
                km_out = km_out & km_buydt & ","
                '「納車日」をセット 
                km_out = km_out & km_nosdt

                '「保証ID」有りの時 
                If CheckBox1.Checked Then
                    '「保証ID」をセット 
                    km_out = km_out & "," & km_hosyoid
                End If

                '項目行出力 
                writer.Write(km_out)

                '改行 
                writer.Write(vbCrLf)

                out_cnt = 0

            End If

            '2021/02/18 START
            '次のレコードを読み込む
            'objRecordset.MoveNext()
            '2021/02/18 END

        Loop

        'APE連携ファイル書き込みを閉じる
        writer.Close()

        'APE連携ファイルデータ一覧表書き込みを閉じる
        output.Close()
        output_NG.Close()


        '「チェック」が"NG"出力分を追記モードで「チェック」が"OK"出力分へ出力 
        listWriter = New StreamWriter(FilePath & file_name, True, enc)      'OK"ﾌｧｲﾙへ書き込み(追記)させる宣言
        FileOpen(fileNo, FilePath & NG_file_name, OpenMode.Input)           'NGﾌｧｲﾙをオープン

        While Not EOF(fileNo)
            listWriter.WriteLine(LineInput(fileNo).ToString())  'LineInputで1行読み込みString型で受け取り、それをwriterへ改行しながら書き込む
        End While

        listWriter.Close()
        FileClose(fileNo)

        '「チェック」が"NG"時の一時的な出力先「NG_file」の削除 
        System.IO.File.Delete(FilePath & NG_file_name)
        '2021/03/17 START
        If ApeFileErr Then
            fileList.Add(FilePath & file_nm)
            For Each fName As String In fileList
                System.IO.File.Delete(fName)
            Next
        End If
        '2021/03/17 END

        'レコードセット開放
        objRecordset = Nothing


    End Function



    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        Me.CheckBox1.Enabled = True
    End Sub


    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        Me.CheckBox1.Enabled = False

        If Me.CheckBox1.Checked = True Then
            Me.CheckBox1.Checked = False
        End If

    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged

        Me.CheckBox1.Enabled = False

        If Me.CheckBox1.Checked = True Then
            Me.CheckBox1.Checked = False
        End If

    End Sub

    Private Sub RadioButton4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton4.CheckedChanged
        Me.CheckBox1.Enabled = False

        If Me.CheckBox1.Checked = True Then
            Me.CheckBox1.Checked = False
        End If

    End Sub

    '--------------------------------------
    '概要
    '【APE連携】フォームロード時
    '担当者
    '   宇根 一博
    'ﾊﾟﾗﾒｰﾀ
    '   無し
    '戻り値
    '   無し
    '履歴
    '       2011/03/10 　新規作成
    '--------------------------------------
    Private Sub frmAP01_Load() Handles MyBase.Load
        Dim wIntRtn As Short '返り値
        Dim wIntBtn As Short '押下ボタン返り値

        '2011/03/10 宇根
        Dim nRet As Integer                  '処理の戻り値
        Dim i As Integer                     '汎用カウンタ
        Dim Param_Value As String            '汎用変数
        Dim outObjDateF As String            '出力対象年月日FROM
        Dim outObjDateT As String            '出力対象年月日TO

        On Error Resume Next
        Err.Clear()

        'Myhwnd = frmKK04.hWnd                'ウインドハンドル取得
        MyId = "AP01"                         '業務ＩＤ取得


        GcDate1.Value = Now.Date
        GcDate2.Value = Now.Date

        PrmDate = Format6("" & g_mng_date & "", "0000/00") 'グローバル「管理年月」取得
        mFrm_id = Me.hWnd 'フォームハンドル取得
        FormID = "AP01" '画面ID

        'メニューボタン初期化
        Call ZZ00_Com.com_initMenuBtn(btnAplMenu, "AP01", MenuOffset)

        'ボタン・画像設定
        imgHonda.Picture = ZZ00_Com.com_getPicture(9000)
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
        Call ZZ00_Com.com_initSSCommand(cmdMenuBack, 9, "メニューへ戻ります。")
        Call ZZ00_Com.com_initSSCommand(cmdOutFile, 501, "ＡＰＥ連携ファイルを出力します。")

        'ハードコピーボタン表示
        Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, "9002", "表示中の画面を印刷します。")

        If Err.Number <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, wIntBtn, "" & FormID & "", "Form_Load", "" & Err.Number & "", "画像取得時")
            Err.Clear()
            NextScreenId = "MN02"
            Unload6(Me)
            Exit Sub
        End If

        If wIntRtn <> 0 Then
            NextScreenId = "MN02"
            Unload6(Me)
            Exit Sub
        End If


        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    Private Sub cmdMenuBack_Click() Handles cmdMenuBack.Click
        Me.Close()
    End Sub

    Private Sub cmdOutFile_Click() Handles cmdOutFile.Click

        Dim wIntRtn As Short             '返り値
        Dim wStrSQL As String = ""       'ＳＱＬ格納
        Dim wIntBtn As Short             '返り値
        Dim wStrStore As String = ""     '店舗情報　販売店
        Dim lngNullCNT As Integer        'NULLチェックカウンター
        Dim MyRadioButton As RadioButton 'ラジオボタンのチェック
        Dim strWorkErrMsg As String      'チェックエラーメッセージ

        On Error Resume Next
        Err.Clear()

        '出力対象年月日(FROM)未入力の時、エラーメッセージを出力する
        If GcDate1.Text = "____/__/__" Then
            Call ZZ00_Com.com_showMessage("AP01E01", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '出力対象年月日(TO)未入力の時、エラーメッセージを出力する
        If GcDate2.Text = "____/__/__" Then
            Call ZZ00_Com.com_showMessage("AP01E01", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '出力対象年月日(FROM)が未来日であった時、エラーメッセージを出力する
        If GcDate1.Text > Format6(Now, "YYYY/MM/DD") Then
            Call ZZ00_Com.com_showMessage("AP01E09", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '出力対象年月日(TO)が未来日であった時、エラーメッセージを出力する
        If GcDate2.Text > Format6(Now, "YYYY/MM/DD") Then
            Call ZZ00_Com.com_showMessage("AP01E09", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '出力対象年月日(FROM)がシステム日付より41日以上前であった時、エラーメッセージを出力する
        If GcDate1.Text < Now.AddDays(-40).ToString("yyyy/MM/dd") Then
            Call ZZ00_Com.com_showMessage("AP01E10", mFrm_id, wIntBtn)
            Exit Sub
        End If

        '出力年月日(FROM) > 出力年月日(TO)の時、エラーメッセージを出力する
        If GcDate1.Text > GcDate2.Text Then
            Call ZZ00_Com.com_showMessage("AP01E11", mFrm_id, wIntBtn)
            Exit Sub
        End If

        'エラーがなければ、　0：APE連携ファイル・APE連携データ一覧表へセットするためのデータ抽出　
        wIntRtn = Print_Main(0)

        'エラーがなければ正常終了
        If errflg <> 1 Then

            '2021/03/17 START
            If ApeFileErr Then
                '正常終了メッセージ
                Call ZZ00_Com.com_showMessage("AP01E12", mFrm_id, wIntBtn, ApeChkName)
            Else
                '正常終了メッセージ
                Call ZZ00_Com.com_showMessage("AP01E06", mFrm_id, wIntBtn)
            End If
            '2021/03/17 END

        End If

    End Sub

    '--------------------------------------
    '概要
    'APE連携ファイルの出力処理を行う。
    '担当者
    '原田隆貴
    '履歴
    '        2011/3/10  新規作成
    '--------------------------------------

    Public Function APEfile(ByVal writer As IO.StreamWriter) As Integer

        'チェックを取得し、OKであればAPE連携ファイル出力
        'NGであればAPE連携一覧表出力処理へ
        If strCheck = "OK" Then     'CK

            'データ出力
            Dim file_out As String
            '「顧客名」をセット
            file_out = strCus_nm & ","
            '「自宅郵便番号」をセット
            file_out = file_out & strAddr_num & ","
            '「自宅住所１」をセット
            file_out = file_out & strAddr1 & ","
            '「自宅住所２」をセット
            file_out = file_out & strAddr2 & ","
            '2021/02/08 START
            '「自宅住所３」をセット
            file_out = file_out & strAddr3 & ","
            '「自宅住所４」をセット
            file_out = file_out & strAddr4 & ","
            '2021/02/08 END
            '「自宅」をセット
            file_out = file_out & strPhn_num_jita & ","
            '「電話」をセット
            file_out = file_out & strPhn_num_den & ","
            '「番号」をセット
            file_out = file_out & strPhn_num_ban & ","
            '「携帯」をセット
            file_out = file_out & strKei_num_kei & ","
            '「電話」をセット
            file_out = file_out & intKei_num_den & ","
            '「番号」をセット
            file_out = file_out & intKei_num_ban & ","
            '「登録地」をセット
            file_out = file_out & strReg_area & ","
            '「登録番号」をセット
            file_out = file_out & strReg_num & ","
            '「車台番号」をセット
            file_out = file_out & strFrm_num & ","
            '「型式」をセット
            file_out = file_out & strFrm_hed & ","
            '「最終お買上日」をセット
            file_out = file_out & datBuy_dt & ","
            '「納車日」をセット
            file_out = file_out & datNosya_dt

            If CheckBox1.Checked Then
                '「保証ID」をセット
                file_out = file_out & "," & strHosyo_id
            End If

            '項目行出力
            writer.Write(file_out)
            '改行
            writer.Write(vbCrLf)

        End If

    End Function

    '-----------------------------------------
    '履歴　：　ver.5にて新規作成
    '処理　：　APE連携データ一覧表出力処理
    '担当者：　三前裕輔
    '作成日：　2011/3/10
    '-----------------------------------------

    Public Function APE_Output_List(ByVal output As IO.StreamWriter) As Integer

        'APE連携データ一覧表出力処理
        Dim out As String = ""

        ' // 保証ＩＤがnullなら、""(空白)を挿入する + 10桁未満なら差分0を左へ埋める //
        If strHosyo_id = Nothing Then
            strHosyo_id = ""
            out = out & StrConv(strHosyo_id.PadLeft(10, Space(1)), VbStrConv.Narrow)   '保証ＩＤ（空白）
        Else
            out = out & StrConv(strHosyo_id.PadRight(10, Space(1)), VbStrConv.Narrow)        '保証ＩＤ
        End If

        'out = strHosyo_id                                                             '保証ID

        out = out & Space(1)

        If strCus_nm = Nothing Then
            strCus_nm = ""
            out = out & StrConv(strCus_nm.PadRight(7, Space(1)), VbStrConv.Wide)       '顧客名（空白）
        Else
            strCus_nm = Strings.Left(strCus_nm, 7)
            out = out & StrConv(strCus_nm.PadRight(7, Space(1)), VbStrConv.Wide)       '顧客名

            'out = out & StrConv(strCus_nm.PadRight(7, Space(1)), VbStrConv.Wide)      '顧客名
        End If

        out = out & Space(1)

        If strAddr_num = Nothing Then
            strAddr_num = ""
            out = out & StrConv(strAddr_num.PadRight(7, Space(1)), VbStrConv.Narrow)   '郵便(空白)
        Else
            out = out & StrConv(strAddr_num.PadRight(7, Space(1)), VbStrConv.Narrow)   '郵便
        End If
        out = out & Space(1)

        If strAddr1 = Nothing Then
            strAddr1 = ""
            out = out & StrConv(strAddr1.PadRight(20, Space(1)), VbStrConv.Wide)         '住所(空白)
        Else
            out = out & StrConv(strAddr1.PadRight(20, Space(1)), VbStrConv.Wide)         '住所１(都道府県)
        End If
        out = out & Space(1)

        '2021/02/17 START
        If strAddr2 = Nothing Then
            strAddr2 = ""
            out = out & StrConv(strAddr2.PadRight(20, Space(1)), VbStrConv.Wide)         '住所(空白)
        Else
            out = out & StrConv(strAddr2.PadRight(20, Space(1)), VbStrConv.Wide)         '住所１(市区町村)
        End If
        out = out & Space(1)

        If strAddr3 = Nothing Then
            strAddr3 = ""
            out = out & StrConv(strAddr3.PadRight(20, Space(1)), VbStrConv.Wide)         '住所(空白)
        Else
            out = out & StrConv(strAddr3.PadRight(20, Space(1)), VbStrConv.Wide)         '住所２
        End If
        out = out & Space(1)

        If strAddr4 = Nothing Then
            strAddr4 = ""
            out = out & StrConv(strAddr4.PadRight(20, Space(1)), VbStrConv.Wide)         '住所(空白)
        Else
            out = out & StrConv(strAddr4.PadRight(20, Space(1)), VbStrConv.Wide)         '住所３
        End If
        out = out & Space(1)
        '2021/02/17 END

        If strFrm_hed = Nothing Then
            strFrm_hed = ""
            out = out & StrConv(strFrm_hed.PadRight(6, Space(1)), VbStrConv.Narrow)    '型式(空白)
        Else
            out = out & StrConv(strFrm_hed.PadRight(6, Space(1)), VbStrConv.Narrow)    '型式
        End If
        out = out & Space(1)


        If strFrm_num = Nothing Then
            strFrm_num = ""
            out = out & StrConv(strFrm_num.PadRight(7, Space(1)), VbStrConv.Narrow)    '車台No（空白）
        Else
            out = out & StrConv(strFrm_num.PadRight(7, Space(1)), VbStrConv.Narrow)    '車台No
        End If

        out = out & Space(1)
        out = out & datBuy_dt                                                     '最終買上日
        out = out & Space(1)
        out = out & datNosya_dt                                                   '納車日
        out = out & vbCrLf
        out = out & Space(4)
        out = out & strCheck                                                      'CK
        out = out & Space(1)
        out = out & strErr_con                                                    'エラー内容
        out = out & vbCrLf
        output.Write(out)

    End Function

    '--------------------------------------------------------------
    '概要       ：　　ハードコピーアイコンクリック処理
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '--------------------------------------------------------------
    Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click

        Dim nRet As Short '処理の戻り値

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        nRet = ZZ00_Com.com_prtScreenImage

    End Sub
End Class

