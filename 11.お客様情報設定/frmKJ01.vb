' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic
Imports hitoscom.C1FlexGrid.OvrFlxGrd
Friend Class frmKJ01

	'----- ＡＰＩ -----
	Private Declare Function shellExecute Lib "Shell32.dll" Alias "ShellExecuteA" (ByVal hWnd As Integer, ByVal lpVerb As String, ByVal lpFile As String, ByVal lpParameters As String, ByVal lpDirectory As String, ByVal nShowcmd As Integer) As Integer
	
	Private Const SW_SHOWNORMAL As Short = 1
	
	Private m_SearchObj As imPostalSearchX6Lib.imPostalSearchX
	Public m_SearchMode As imPostalSearchX6Lib.imSearchModeConst
	
	Private mBeforeCellData2 As String = ""
	Private mBeforeCellData3 As String = ""
	Private mDeletedGridData As Collection
	Private mDeletedGridData2 As Collection
	Private mDeletedGridData3 As Collection
	Private mObjTmpRec As ADODB.RecordSet 'ＡＤＯレコードセット（作業用）
	
	'----- 環境変数 -----
	Private objRec As ADODB.RecordSet 'ＡＤＯレコードセット
	Private objRecTmp As ADODB.RecordSet 'ＡＤＯレコードセット(作業用)
	Private mApp_Path As String = "" 'Ａｐｐパス
	Private mImagePath As String = "" 'ダイヤログファイル名
	Private mWk_Path As String = "" '写真ファイル格納パス
	Private Const CurID As String = "KJ01"
	'自画面ID
	Private Const SelPsn As Short = 0
	'個人区分
	Private Const SelCo As Short = 1
	'法人区分
	Private Const LOCKERR As Integer = -2147467259
	'重複エラーコード
	'各マスタの名称コード
	Private mPic_CD As Integer '担当者コード
	Private mCst_Lcstypecd As Integer '免許種別コード
	'オプション・チェックボックスのコード指定
	Public S_CstCo As String = "" '個人法人区分コード
	Public S_CstType As String = "" '見込既納区分コード
	Public S_DM As String = "" 'DM区分
	Public S_Sdcd As String = "" '性別コード
	Public S_Mrgcd As String = "" '結婚区分コード
	Public S_GroupcdT As String = "" '家族グループコード(本採番）
	Public S_GroupcdF As String = "" '家族グループコード(仮採番）
	
	'更新日時
	Public mdtBeforeDate As Date 'フォームロード時の最新更新日時
	Public D_NewDate As Date '登録時の更新日時
	Private mE_Address As String = "" 'Ｅメールアドレス
	'グリッドデータ格納変数
	Public ComboMbrGP As String = "" '会員種類名
	Public ComboMbrCD As String = "" '会員区分名
	Public ComboJiyuu As String = "" '接触事由
	Public ComboKiType As String = "" '機種タイプ
	Public Combokazoku As String = "" '家族タイプ
	
	'グリッド会員配列
	Private L_MbrGP(5) As Integer '会員種類コード１～５
	Private L_MbrCD(5) As Integer '会員区分コード１～５
	'グリッド事由コード配列
	Private L_JiyuuCD(150) As Integer '事由コード
	
	'秦追加分(開始)
	Private Text_Before(150) As String 'ロード時テキストデータ内容配列
	Private Text_After(150) As String 'ボタン押下時テキストデータ内容配列
	Private pOldValue As String = "" 'グリッドデータ退避用領域
	Private cOldValue As String = "" 'グリッドデータ退避用領域
	Private mOldValue As String = "" 'グリッドデータ退避用領域
	Private T2OldValue As String = "" 'グリッドデータ退避用領域
	Private T3OldValue As String = "" 'グリッドデータ退避用領域
	Private T4OldValue As String = "" 'グリッドデータ退避用領域
	
	Private T5OldValue As String = "" 'グリッドデータ件数カウンタ
	
	Private ComboFNoHEAD(1000) As String 'フレームナンバーHEAD配列
	Private ComboFNo(1000) As String 'フレームナンバー配列
    Private Const KANACHG As Integer = 1
	'ＩＭＥ制御（全角かな変換あり）
    Private Const KANANOTCHG As Integer = 2
	'ＩＭＥ制御（全角かな変換なし）
    Private Const NUMALP As Integer = 3
	'ＩＭＥ制御（半角英数変換なし）
	Private Const CHECKERR As Short = 2
	Private billchg_Flg As Boolean '請求書締め日変更フラグ
	Private ChkdFg As Boolean
	'秦追加分(終了)
	
	'太田追加分(開始)
	Private objOwnCarRst As ADODB.RecordSet '保有車情報グリッド用レコードセット
	Private objCntHstCstRst As ADODB.RecordSet '接触履歴(お客様)グリッド用レコードセット
	Private objCntHstCarRst As ADODB.RecordSet '接触履歴(車両)グリッド用レコードセット
	Private objFmlGrpRst As ADODB.RecordSet '家族グループグリッド用レコードセット
	Private objOwnCarBefRst As ADODB.RecordSet '前有車一覧グループグリッド用レコードセット
	Private objCntCusRst As ADODB.RecordSet '接触事由レコードセット
	
	'保有車一覧のグリッドカラム番号(Columnsに対応）
	'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
	Private Const GRDOWNCAR_BUYDATE As Short = 0
	'お買上日
	Private Const GRDOWNCAR_MAKER As Short = 1
	'メーカー
	Private Const GRDOWNCAR_MODEL As Short = 2
	'商品機種
	Private Const GRDOWNCAR_TYPE As Short = 3
	'商品タイプ
	Private Const GRDOWNCAR_CLR As Short = 4
	'商品カラー
	Private Const GRDOWNCAR_YEAR As Short = 5
	'年式
	Private Const GRDOWNCAR_FRM As Short = 6
	'フレームナンバー
	Private Const GRDOWNCAR_REGNO As Short = 7
	'登録番号
	Private Const GRDOWNCAR_MOTLMT As Short = 8
	'車検期限
	Private Const GRDOWNCAR_CALLMT As Short = 9
	'自賠責期限
	Private Const GRDOWNCAR_FRMHED As Short = 10
	'フレームナンバーHEAD(非表示)
	Private Const GRDOWNCAR_FRMNO As Short = 11
	'フレームナンバー(非表示)
	Private Const GRDOWNCAR_LUPDATE As Short = 12
	'最終更新日付(非表示)
	'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
	
	'接触履歴お客様のグリッドカラム番号(Columnsに対応）
	Private Const GRDCNTCST_CD As Short = 0
	Private Const GRDCNTCST_DATE As Short = 1
	Private Const GRDCNTCST_CAUSCD As Short = 2
	Private Const GRDCNTCST_CAUS As Short = 3
	Private Const GRDCNTCST_BSNCD As Short = 4
	Private Const GRDCNTCST_BSNSTAT As Short = 5
	
	'接触履歴車両のグリッドカラム番号(Columnsに対応）
	Private Const GRDCNTCAR_CD As Short = 0
	Private Const GRDCNTCAR_DATE As Short = 1
	Private Const GRDCNTCAR_TYPENM As Short = 2
	Private Const GRDCNTCAR_FRMHED As Short = 3
	Private Const GRDCNTCAR_FRMNO As Short = 4
	Private Const GRDCNTCAR_MIL As Short = 5
	Private Const GRDCNTCAR_HSTTYPE As Short = 6
	Private Const GRDCNTCAR_HST As Short = 7
	Private Const GRDCNTCAR_BSNCD As Short = 8
	Private Const GRDCNTCAR_BSNSTAT As Short = 9
	
	'家族グループのグリッドカラム番号(Columnsに対応）
	Private Const GRDFMLGRP_CD As Short = 0
	Private Const GRDFMLGRP_CSTNM1 As Short = 1
	Private Const GRDFMLGRP_CSTNM2 As Short = 2
	
	'前有車のグリッドカラム番号(Columnsに対応）
	Private Const GRDCARBEF_STADATE As Short = 0
	Private Const GRDCARBEF_ENDDATE As Short = 1
	Private Const GRDCARBEF_MAKER As Short = 2
	Private Const GRDCARBEF_MODEL As Short = 3
	Private Const GRDCARBEF_TYPE As Short = 4
	Private Const GRDCARBEF_CLR As Short = 5
	Private Const GRDCARBEF_YEAR As Short = 6
	Private Const GRDCARBEF_FRMHEDNO As Short = 7
	'太田追加分(終了)
	
	'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_S /////
	Private Billchk_flg As Short
	Private Const BILL_OFF As Short = 0
	Private Const BILL_ON As Short = 1
	'/////修正 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_E /////
	'///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
	Private blnMnuLoading As Boolean
	'///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////
	'/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
	Private blnKJ02Loading As Boolean
	'/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////
	
	Private BeforeData As String = ""

	' MODIFIED esaki start コントロール配列用Collection作成
	Private cboCstPsn As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
	Private cboBillDay As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
	Private cboCstCo As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)

	Private txtCstCo As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
	Private txtCstPsn As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
	Private txtCststd As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	Private imDate As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)

	' MODIFIED esaki end

    'modified yukuta star
    '画面サイズの保持
    Private lngBeforeScreenSizeWidth As Long
    Private lngBeforeWindowState As Integer
    'modified yukuta end

    'modified yukuta start
    'KeyPressイベントを追加することで、上記全てのコンボボックスについて、文字入力してカーソル移動時に一部の文字が消える不具合が発生
    'KeyPressイベント内の処理は無くても問題ないためイベントを削除
    ''----------------------------------------------------------
    '' 概要          職業欄入力規制
    '' 担当者        鶴長政則
    '' 製造担当者名
    '' ﾊﾟﾗﾒｰﾀ        なし
    '' 引数名     I/O     引数型      コメント
    '' 戻値          なし
    '' 履歴          新規作成：2001/08/21
    ''----------------------------------------------------------
    'Private Sub cboCstPsn_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)

    '    On Error Resume Next
    '    If Index = 0 And Len6(cboCstPsn(0).Text) > 14 Then
    '        KeyAscii = 0
    '    End If

    'End Sub
    'modified yukuta end

    '----------------------------------------------------------
    ' 概要          和暦表示切り替え
    ' 担当者        江崎泰光
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2003/12/05
    '----------------------------------------------------------
    Private Sub chkBirthday_Click() Handles chkBirthday.Click
        Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
        Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
        Dim DateEraDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
        Dim DateEraField1 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
        Dim DateEraYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
        Dim DateEraYearField1 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
        Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
        Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
        Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
        Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
        Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
        Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
        Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField

        If chkBirthday.Value = 1 Then
            DateEraYearDisplayField1.ShowLeadingZero = True
            DateLiteralDisplayField1.Text = "年"
            DateMonthDisplayField2.ShowLeadingZero = True
            DateLiteralDisplayField2.Text = "月"
            DateDayDisplayField2.ShowLeadingZero = True
            DateLiteralDisplayField3.Text = "日"
            Me.imBirthday.DisplayFields.Clear()
            Me.imBirthday.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField1, DateLiteralDisplayField4, DateEraYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField2, DateLiteralDisplayField2, DateDayDisplayField2, DateLiteralDisplayField3})
            Me.imBirthday.DropDownCalendar.HeaderFormat = "ggg e年 M月"
            Me.imBirthday.DropDownCalendar.UseHeaderFormat = True
            DateLiteralField2.Text = "年"
            DateLiteralField3.Text = "月"
            DateLiteralField4.Text = "日"
            Me.imBirthday.Fields.Clear()
            Me.imBirthday.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField1, DateLiteralField1, DateEraYearField1, DateLiteralField2, DateMonthField2, DateLiteralField3, DateDayField2, DateLiteralField4})
            'imBirthday.DisplayFormat = "ggg ee年mm月dd日"
            'imBirthday.Format = "ggg ee年mm月dd日"
            'imBirthday.Calendar.TitleFormat = "ggg ee 年 mm 月"
            '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
            Label1(21).Caption = "（1：明、2：大、3：昭、4：平、5：令）"
            '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
        Else
            DateYearDisplayField1.ShowLeadingZero = True
            DateLiteralDisplayField1.Text = "/"
            DateMonthDisplayField1.ShowLeadingZero = True
            DateLiteralDisplayField2.Text = "/"
            DateDayDisplayField1.ShowLeadingZero = True
            Me.imBirthday.DisplayFields.Clear()
            Me.imBirthday.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField1, DateLiteralDisplayField2, DateDayDisplayField1})
            Me.imBirthday.DropDownCalendar.UseHeaderFormat = False
            DateLiteralField2.Text = "/"
            DateLiteralField3.Text = "/"
            Me.imBirthday.Fields.Clear()
            Me.imBirthday.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateYearField1, DateLiteralField2, DateMonthField1, DateLiteralField3, DateDayField1})
            'imBirthday.DisplayFormat = "yyyy/mm/dd"
            'imBirthday.Format = "yyyy/mm/dd"
            'imBirthday.Calendar.TitleFormat = "yyyy 年 mm 月"
            '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
            Label1(21).Caption = ""
            '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
        End If

    End Sub

    '----------------------------------------------------------
    ' 概要          前有車情報削除
    ' 担当者        大沼広志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' コメント      削除ボタンにてグリッドより対象レコードを削除
    '               ＤＢの書き換えは行わない。
    ' 履歴          新規作成：2002/02/19
    '----------------------------------------------------------
    Private Sub cmddel_Click() Handles cmddel.Click
        On Error Resume Next
        Err.Clear()

        Dim ret As Short 'リターンコード
        Dim Btn As Short 'ボタン番号
        Dim strSQL As String = "SELECT " 'ＳＱＬ格納変数
        '///// 2002/5/28 HIT2故障対応-S /////
        Dim StrRirekiNo As String = "" '所有者履歴番号
        Dim strCstcd As String = "" 'お客様コード
        Dim StrFrmh As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        Dim StrFrmn As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        Dim StrEndday As String = "" '保有終了年月日
        Dim wkRec As ADODB.Recordset 'レコードセット
        Dim wkDate As String = "" 'ワーク領域
        Dim i As Short 'カウンタ変数
        '///// 2002/5/28 HIT2故障対応-E /////

        '画面抑止開始
        Me.Enabled = False

        '///// 2002/5/28 HIT2故障対応-S /////
        '-----前有車削除可能チェック-----
        '①該当お客様であること
        '②該当車両であること
        '③保有終了日＝商談売上日であること
        '④①～③で商談データが一意になること
        '⑤月締め済の商談売上であること
        '上記条件を満たした場合、前有車の削除を可能とする

        '-----所有者履歴番号取得-----
        StrRirekiNo = TDBGrid5.TextMatrix(TDBGrid5.Row, 8)

        '-----所有者履歴データ取得ＳＱＬ生成-----
        '所有者履歴テーブルよりフレームナンバー、お客様コード、保有終了年月の取得
        strSQL &= "HST_OWNHST.own_frmhed, "
        strSQL &= "HST_OWNHST.own_frmno, "
        strSQL &= "HST_OWNHST.cst_cd, "
        strSQL &= "HST_OWNHST.own_enddate "
        strSQL &= "FROM HST_OWNHST "
        strSQL &= "WHERE "
        strSQL = strSQL & "HST_OWNHST.own_hstcd = " & ZZ00_com.com_convSQL(StrRirekiNo) & ""

        '-----所有者履歴データＳＱＬ発行-----
        ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", wkRec)

        '実行結果の判定
        If ret <> 0 Then
            Call Errset_btn()
            Call Err_Res()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Btn, "frmKJ01", "cmddel_Click", CStr(ret), "前有車削除チェック")
            wkRec = Nothing
            Exit Sub
        End If

        'データの取得
        StrFrmh = wkRec.Fields("own_frmhed").Value
        StrFrmn = wkRec.Fields("own_frmno").Value
        strCstcd = wkRec.Fields("cst_cd").Value
        StrEndday = Format6(wkRec.Fields("own_enddate").Value, "YYYY/MM/DD")

        'レコードセット解放
        wkRec = Nothing

        '-----商談データ取得ＳＱＬ生成-----
        '商談テーブルより月締め日の取得
        strSQL = "SELECT "
        strSQL &= "TTB_BSNSTD.gds_totaldate "
        strSQL &= "FROM TTB_BSNSTD "
        strSQL &= "WHERE "
        strSQL = strSQL & "TTB_BSNSTD.cst_cd = " & ZZ00_com.com_convSQL(strCstcd) & " AND "
        strSQL = strSQL & "TTB_BSNSTD.used_gds_frmhed = " & ZZ00_com.com_convSQL(StrFrmh) & " AND "
        strSQL = strSQL & "TTB_BSNSTD.used_gds_frmno = " & ZZ00_com.com_convSQL(StrFrmn) & " AND "
        strSQL = strSQL & "TTB_BSNSTD.gds_selldate = #" & StrEndday & "#"

        '-----商談データＳＱＬ発行-----
        ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", wkRec)

        '実行結果の判定
        If ret = 3 Then
            Call Errset_btn()
            Call Err_Res()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Btn, "frmKJ01", "cmddel_Click", CStr(ret), "前有車削除チェック２")
            wkRec = Nothing
            Exit Sub
        End If

        '件数取得チェック
        '複数件データが返された場合は、商談特定不可
        'ただし、複数件のデータがすべて月締め済みの場合は削除可能
        'ゼロ件の場合は、保有車削除等で発生した前有車
        '月締め済みチェック
        If wkRec.RecordCount <> 0 Then
            wkRec.MoveFirst()

            '１件のデータの場合は、月締め前は月締めエラーとして戻す
            If wkRec.RecordCount = 1 Then
                If IsNull6(wkRec.Fields("gds_totaldate").Value) = True Then
                    Call Err_Res()
                    Call ZZ00_com.com_showMessage("KJ01E54", Me.hWnd, Btn)
                    wkRec = Nothing
                    Exit Sub
                End If
                '複数件のデータの場合は、不特定エラーとして戻す
            Else
                For i = 1 To wkRec.RecordCount
                    If IsNull6(wkRec.Fields("gds_totaldate").Value) = True Then
                        Call Err_Res()
                        Call ZZ00_com.com_showMessage("KJ01E53", Me.hWnd, Btn)
                        wkRec = Nothing
                        Exit Sub
                    End If
                Next
            End If
        End If
        'レコードセット解放
        wkRec = Nothing

        '-----システムエラーチェック-----
        If Err.Number <> 0 Then
            Call Errset_btn()
            Call Err_Res()
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, Btn, "frmKJ01", "cmddel_Click", CStr(Err.Number), "前有車削除チェック３")
            wkRec = Nothing
            Exit Sub
        End If
        '///// 2002/5/28 HIT2故障対応-E /////

        '削除確認メッセージ
        ret = ZZ00_com.com_showMessage("KJ01Q52", Me.hWnd, Btn) '削除確認メッセージＩＤ

        If Btn = MsgBoxResult.Ok Then
            '選択行データの保存
            With TDBGrid5
                ' TODO: CELL_TEST OK
                mDeletedGridData3.Add(.Cell(VSFlex7L.CellPropertySettings.flexcpText, .Row, 0, .Row, .Cols - 1))

            End With
        Else
            Me.Enabled = True '画面抑止解除
            Exit Sub
        End If

        'グリッドの再表示
        With TDBGrid5
            'データを削除する
            .RemoveItem(.Row)
            If .Rows - 1 < 1 Then
                '削除ボタンを非活性化
                cmddel.Enabled = False
            End If
        End With

        'グリッドの再設定
        Call Set_DbgridData5()

        Me.Enabled = True '画面抑止解除

    End Sub

    '----------------------------------------------------------
    ' 概要          前有車情報削除
    ' 担当者        大沼広志
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' コメント      削除ボタン押下により削除されたレコードの所有者
    '               履歴TBLの削除フラグを削除済みに更新する。
    ' 戻値          正常：True　異常：False
    ' 履歴          新規作成：2002/02/19
    '----------------------------------------------------------
    Private Function TDB5_Delete() As Object
        On Error Resume Next
        Err.Clear()

        Dim ret As Short 'リターンコード
        Dim Btn As Short 'ボタン番号
        Dim i As Short = 1 'カウンタ変数
        Dim Own_Hstcd As String = "" '所有者履歴番号格納変数
        Dim strSQL As String = "" 'ＳＱＬ格納変数
        Dim RecSel As ADODB.Recordset 'レコードセット
        Dim RecUpd As ADODB.Recordset 'レコードセット

        TDB5_Delete = False

        With TDBGrid5
            If mDeletedGridData3.Count() > 0 Then
                For i = 1 To mDeletedGridData3.Count()
                    '削除された所有者履歴番号を取得
                    Own_Hstcd = Split6(mDeletedGridData3(i), ControlChars.Tab)(8)

                    'ＳＱＬ文作成
                    strSQL = "SELECT * FROM HST_OWNHST WHERE own_hstcd=" & ZZ00_com.com_convSQL(Own_Hstcd) & " AND del_flg=0 "

                    'ＳＱＬ実行
                    'ＳＥＬＥＣＴ文にて対象データの有無を確認
                    ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", RecSel)
                    '実行結果の判定
                    Select Case ret
                        Case 1 '対象データ無し時(他端末エラーとする）
                            Call Err_Res()
                            Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, Btn)
                            RecSel.Close()
                            RecSel = Nothing 'レコードセット開放
                            Exit Function
                        Case 3 'ＤＢエラー発生時
                            Call Errset_btn() 'ボタン制御
                            Call Err_Res()
                            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Btn, "frmKJ01", "TDB5_Delete", CStr(ret), "所有者履歴情報更新エラー")
                            RecSel.Close()
                            RecSel = Nothing 'レコードセット開放
                            Exit Function
                    End Select

                    'ＳＱＬ文作成
                    strSQL = "UPDATE HST_OWNHST SET del_flg=-1,last_update=#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "# "
                    strSQL = strSQL & "WHERE own_hstcd=" & ZZ00_com.com_convSQL(Own_Hstcd) & " AND del_flg=0 "

                    'ＳＱＬ実行
                    ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", RecUpd)
                    '実行結果の判定
                    Select Case ret
                        Case 2 'ロックエラー発生時
                            Call Err_Res()
                            Call ZZ00_com.com_showMessage("K000E28", Me.hWnd, Btn)
                            RecUpd.Close()
                            RecUpd = Nothing 'レコードセット開放
                            Exit Function
                        Case 3 'ＤＢエラー発生時
                            Call Errset_btn() 'ボタン制御
                            Call Err_Res()
                            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, Btn, "frmKJ01", "TDB5_Delete", CStr(ret), "所有者履歴情報更新エラー")
                            RecUpd.Close()
                            RecUpd = Nothing 'レコードセット開放
                            Exit Function
                    End Select
                Next

                RecSel.Close()
                RecSel = Nothing 'レコードセット開放
            End If
        End With

        'システムエラーチェック
        If Err.Number <> 0 Then
            Call Errset_btn() 'ボタン制御
            Call Err_Res()
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, Btn, "frmKJ01", "TDB5_Delete", CStr(Err.Number), "所有者履歴情報更新エラー")
        Else
            Return True
        End If

    End Function

    '----------------------------------------------------------
    ' 概要          エラー処理
    ' 担当者        大沼広志
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' コメント      エラー発生時の画面制御
    '
    ' 戻値          なし
    ' 履歴          新規作成：2002/02/19
    '----------------------------------------------------------
    Private Sub Err_Res()
        On Error Resume Next
        Err.Clear()

        '画面制御
        Me.Enabled = True
        TDBGrid1.Visible = True
        TDBGrid2.Visible = True
        TDBGrid3.Visible = True
        TDBGrid4.Visible = True
        TDBGrid5.Visible = True

        'ロールバック
        objCon.RollbackTrans()
        '更新日の保存
        D_NewDate = mdtBeforeDate

    End Sub

    'Private Sub frmKJ01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
    '    'modified yukuta start
    '    ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
    '    'Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
    '    'modified yuktua end
    'End Sub

    '----------------------------------------------------------
    ' 概要          フォームロード処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/21
    '----------------------------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        On Error Resume Next
        Err.Clear()

        Dim Index As Short '配列
        Dim ret As Short '処理結果格納用
        Dim btnret As Short '押下ボタン番号格納用
        Dim SDay As Short '請求書締め日
        Dim i As Short
        ' Modified esaki Start
        Dim dayListsPsn As New DataTable()
        Dim dayListsCo As New DataTable()
        Dim row As DataRow
        Dim TagArray As New System.Collections.ArrayList
        ' Modified esaki End

        ' MODIFIED esaki start コントロール配列用Collection作成
        'Me.cboCstPsn = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboCstPsn_003, cboCstPsn_004, cboCstPsn_005, cboCstPsn_006, cboCstPsn_000, cboCstPsn_002)
        Me.cboCstPsn.Add(cboCstPsn_000)
        Me.cboCstPsn.Add(Nothing)
        Me.cboCstPsn.Add(cboCstPsn_002)
        Me.cboCstPsn.Add(cboCstPsn_003)
        Me.cboCstPsn.Add(cboCstPsn_004)
        Me.cboCstPsn.Add(cboCstPsn_005)
        Me.cboCstPsn.Add(cboCstPsn_006)
        'modified yukuta start
        'KeyPressイベントを追加することで、上記全てのコンボボックスについて、文字入力してカーソル移動時に一部の文字が消える不具合が発生
        'KeyPressイベント内の処理は無くても問題ないためイベントを削除
        ''キー入力イベント登録
        'ZZ00_com.hitoscom_CombboxList_KeyPress_register(cboCstPsn, New hitoscom.Common.hitoscom_CombboxList_KeyPress_vb6(AddressOf Me.cboCstPsn_KeyPress))
        'modified yukuta end

        'Me.cboBillDay = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(cboBillDay_000, cboBillDay_001)
        Me.cboBillDay.Add(cboBillDay_000)
        Me.cboBillDay.Add(cboBillDay_001)
        'Me.cboCstCo = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboCstCo_000, cboCstCo_001, cboCstCo_002, cboCstCo_003)
        Me.cboCstCo.Add(cboCstCo_000)
        Me.cboCstCo.Add(cboCstCo_001)
        Me.cboCstCo.Add(cboCstCo_002)
        Me.cboCstCo.Add(cboCstCo_003)

        'Me.txtCststd = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCststd_003, txtCststd_002, txtCststd_001, txtCststd_000)
        Me.txtCststd.Add(txtCststd_000)
        Me.txtCststd.Add(txtCststd_001)
        Me.txtCststd.Add(txtCststd_002)
        Me.txtCststd.Add(txtCststd_003)
        'Me.txtCstPsn = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCstPsn_008, txtCstPsn_009, txtCstPsn_010, txtCstPsn_000, txtCstPsn_001, txtCstPsn_002, txtCstPsn_003, txtCstPsn_004, txtCstPsn_005, txtCstPsn_006, txtCstPsn_007)
        Me.txtCstPsn.Add(txtCstPsn_000)
        Me.txtCstPsn.Add(txtCstPsn_001)
        Me.txtCstPsn.Add(txtCstPsn_002)
        Me.txtCstPsn.Add(txtCstPsn_003)
        Me.txtCstPsn.Add(txtCstPsn_004)
        Me.txtCstPsn.Add(txtCstPsn_005)
        Me.txtCstPsn.Add(txtCstPsn_006)
        Me.txtCstPsn.Add(txtCstPsn_007)
        Me.txtCstPsn.Add(txtCstPsn_008)
        Me.txtCstPsn.Add(txtCstPsn_009)
        Me.txtCstPsn.Add(txtCstPsn_010)
        ''キー入力イベント登録
        ZZ00_com.hitoscom_GcTextBoxList_KeyDown_register(txtCstPsn, New hitoscom.Common.hitoscom_GcTextBoxList_KeyDown_vb6(AddressOf Me.txtCstPsn_KeyDown))
        'Me.txtCstCo = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(txtCstCo_001, txtCstCo_002, txtCstCo_003, txtCstCo_004, txtCstCo_000)
        Me.txtCstCo.Add(txtCstCo_000)
        Me.txtCstCo.Add(txtCstCo_001)
        Me.txtCstCo.Add(txtCstCo_002)
        Me.txtCstCo.Add(txtCstCo_003)
        Me.txtCstCo.Add(txtCstCo_004)
        ''キー入力イベント登録
        ZZ00_com.hitoscom_GcTextBoxList_KeyDown_register(txtCstCo, New hitoscom.Common.hitoscom_GcTextBoxList_KeyDown_vb6(AddressOf Me.txtCstCo_KeyDown))
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(txtCstCo, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.txtCstCo_Change))
        '(imDate_011, imDate_010, imDate_009, imDate_008)
        Dim arrayD As GrapeCity.Win.Editors.GcDate() = {Nothing, Nothing, Nothing, Nothing, _
         Nothing, Nothing, Nothing, Nothing, imDate_008, imDate_009, imDate_010, imDate_011}
        For Each dt As GrapeCity.Win.Editors.GcDate In arrayD
            imDate.Add(dt)
        Next

        ' MODIFIED esaki end

        Me.Enabled = False

        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
        blnKJ02Loading = False
        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////

        'フォームの表示プロパティの設定をする
        picCstpsn.Visible = True
        picCstco.Visible = False

        'modified yukuta start
        'メニューボタンを設定
        Call ZZ00_com.com_initMenuBtn(cmdFrm, "KJ01")

        ''**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
        ''****************************************
        ''*     フォームの表示状態
        ''****************************************
        'Me.WindowState = ZZ00_com.com_GetWindowState(CurID)
        ''**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'modified yukuta end

        'イメージファイルの格納先パスを設定する
        Call ZZ00_com.com_getEnvParam("PATH_SYSMDB", mImagePath)
        If mImagePath = ".\" Then
            mImagePath = App6.Path
        End If

        If VB.Right(mImagePath, 1) = "\" Then
            mImagePath &= "Image"
        Else
            mImagePath = mImagePath & "\Image"
        End If

        'ワークファイル格納先を指定
        mWk_Path = App6.Path

        If VB.Right(mWk_Path, 1) = "\" Then
            mWk_Path &= "TEMP"
        Else
            mWk_Path = mWk_Path & "\TEMP"
        End If

        '画像ファイルの初期化
        If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> "" Then
            Kill((mWk_Path & "\TempCst"))
        End If

        'メニューボタンおよびアクションボタンの設定をする
        Call KJ01_SetPicture()
        'レジスト済み
        If pRegFlg = Regist Then
            cmdFrm(2).Enabled = True
            cmdFrm(3).Enabled = True
            cmdFrm(4).Enabled = True
            cmdFrm(5).Enabled = True
            cmdFrm(6).Enabled = True
            cmdMenuSub(1).Enabled = True '補助ボタン（クイック）活性
            cmdMenuSub(7).Enabled = True '補助ボタン（仕入）活性
        Else
            cmdFrm(4).Enabled = False
            cmdFrm(5).Enabled = False
            cmdMenuSub(1).Enabled = False '補助ボタン（クイック）非活性
            cmdMenuSub(7).Enabled = False '補助ボタン（仕入）非活性
        End If
        '請求書締め日を設定をする
        ' 修正方法.AddItem ⇒AddItemTextData MODIFIED esaki START
        ' cboBillDay(0).Items.Insert(0, " ", 0)
        ' For SDay = 1 To 28
        ' 	cboBillDay(0).Items.Insert(SDay, SDay & "日", SDay)
        ' Next
        ' cboBillDay(0).Items.Insert(29, "末日", 32)

        ' cboBillDay(1).Items.Insert(0, " ", 0)
        ' For SDay = 1 To 28
        ' 	cboBillDay(1).Items.Insert(SDay, SDay & "日", SDay)
        ' Next
        ' cboBillDay(1).Items.Insert(29, "末日", 32)
        ' MODIFIED esaki start
        With cboBillDay(0)
            dayListsPsn.Columns.Add("ID", GetType(Integer))
            dayListsPsn.Columns.Add("DAY", GetType(String))

            row = dayListsPsn.NewRow()
            row("ID") = 0
            row("DAY") = vbNullString
            dayListsPsn.Rows.Add(row)
            TagArray.Add(-1)

            For SDay = 1 To 28
                row = dayListsPsn.NewRow()
                row("ID") = SDay
                row("DAY") = CStr(SDay) & "日"
                dayListsPsn.Rows.Add(row)
                TagArray.Add(SDay)
            Next

            row = dayListsPsn.NewRow()
            row("ID") = 29
            row("DAY") = "末日"
            dayListsPsn.Rows.Add(row)
            TagArray.Add(32)

            dayListsPsn.AcceptChanges()

            .DataSource = dayListsPsn
            .DisplayMember = "DAY"
            .ValueMember = "ID"
            .Tag = TagArray

            .SelectedIndex = 1
        End With

        With cboBillDay(1)
            dayListsCo.Columns.Add("ID", GetType(Integer))
            dayListsCo.Columns.Add("DAY", GetType(String))

            row = dayListsCo.NewRow()
            row("ID") = 0
            row("DAY") = vbNullString
            dayListsCo.Rows.Add(row)
            TagArray.Add(-1)

            For SDay = 1 To 28
                row = dayListsCo.NewRow()
                row("ID") = SDay
                row("DAY") = CStr(SDay) & "日"
                dayListsCo.Rows.Add(row)
                TagArray.Add(SDay)
            Next

            row = dayListsCo.NewRow()
            row("ID") = 29
            row("DAY") = "末日"
            dayListsCo.Rows.Add(row)
            TagArray.Add(32)

            dayListsCo.AcceptChanges()

            .DataSource = dayListsCo
            .DisplayMember = "DAY"
            .ValueMember = "ID"
            .Tag = TagArray

            .SelectedIndex = 1
        End With

        ' MODIFIED esaki END

        'クリア処理を行う（ＡＬＬクリア）
        ret = KJ01_setDataClear(1)
        If ret <> SUCCESS Then
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        'フォームオブジェクトの初期設定およびお客様コードが設定されている場合
        'お客様情報を各オブジェクトに設定する
        Call InitializeForm()

        'お客様コードを画面に設定する。
        txtCstID.Text = gCstCd

        If chkBill(0).Value = 0 Then
            cboBillDay(0).Enabled = False
        End If
        If chkBill(1).Value = 0 Then
            cboBillDay(1).Enabled = False
        End If

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        '****************************************
        If g02Flg = "MN02" Then
            blnMnuLoading = True
            Me.Visible = True
            Unload6(WaitForm)
            '検索画面[KJ02]表示
            Call cmdFind_Click()
            Load6(WaitForm)
        End If
        '****************************************
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****

        '休日の設定
        'imBirthday.Calendar.Holidays = ""

        Unload6(WaitForm)

        Call TextBefore_Get()

        With grdPsnMbr
            If .Rows - .FixedRows < 1 Then
                pOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With
        With grdCoPic
            If .Rows - .FixedRows < 1 Then
                cOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With
        With grdCoMbr
            If .Rows - .FixedRows < 1 Then
                mOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With

        If blnMnuLoading = False Then
            If gCstCd = "" Then
                With TDBGrid2
                    T2OldValue = ""
                End With
                With TDBGrid3
                    T3OldValue = ""
                End With
                With TDBGrid4
                    T4OldValue = ""
                End With
                With TDBGrid5
                    T5OldValue = ""
                End With
            Else
                With TDBGrid2
                    If .Rows - .FixedRows < 1 Then
                        T2OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid3
                    If .Rows - .FixedRows < 1 Then
                        T3OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid4
                    If .Rows - .FixedRows < 1 Then
                        T4OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid5
                    If .Rows - .FixedRows < 1 Then
                        T5OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
        End If

        Call Combo_Size(Me)

        Call TextBefore_Get()

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

        SSGridTag.SelectedTab = SSGridTag.TabPages(0)
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        picCstpsn.SelectedTab = picCstpsn.TabPages(0)
        picCstco.SelectedTab = picCstco.TabPages(0)
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
        chkBirthday.Value = 1

        '商談番号がある場合のみ
        If gBsnCd <> "" Then
            'パラメータの１０個目で遷移元タブを区別する
            Select Case gPrevFrmData(9)
                'お客様履歴
                Case "2"
                    If TDBGrid2.Rows > 1 Then
                        For i = 2 To TDBGrid2.Rows + 1
                            If TDBGrid2.TextMatrix(i, 4) = gBsnCd Then
                                TDBGrid2.Row = i
                                TDBGrid2.TopRow = i
                                SSGridTag.SelectedTab = SSGridTag.TabPages(1)
                                Exit For
                            End If
                        Next
                    End If
                    '車両履歴
                Case "3"
                    If TDBGrid3.Rows > 1 Then
                        For i = 2 To TDBGrid3.Rows + 1
                            If TDBGrid3.TextMatrix(i, 8) = gBsnCd Then
                                TDBGrid3.TopRow = i
                                TDBGrid3.Row = i
                                SSGridTag.SelectedTab = SSGridTag.TabPages(2)
                                Exit For
                            End If
                        Next
                    End If
            End Select
        End If

        If txtCststd(1).Text = "" Then
            GcIme1.SetReadingStringOutput(txtCststd(1), New GrapeCity.Win.Editors.ReadingStringOutput(txtCststd(0), GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
        End If
        If txtCststd(3).Text = "" Then
            GcIme1.SetReadingStringOutput(txtCststd(3), New GrapeCity.Win.Editors.ReadingStringOutput(txtCststd(2), GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
        End If

        Err.Clear()

        Call RedrawWindow(Me)

        'modified yukuta start
        ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        'Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)

        '画面サイズの保持
        lngBeforeScreenSizeWidth = Me.ClientSize.Width

        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_com.com_GetWindowState(CurID)
        'modified yuktua end
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Me.Enabled = True

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        DoEvents6()

        System.Threading.Thread.Sleep((1000))

        Call RedrawWindow(Me)
        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        Call Combo_Size(Me)
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
        picCstpsn.SelectedIndex = 0
        picCstco.SelectedIndex = 0
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        blnMnuLoading = False
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

    End Sub

    '----------------------------------------------------------
    ' 概要          お客様情報設定
    ' 担当者        小岩　貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/14
    '----------------------------------------------------------
    Private Function KJ01_SetCstAllData() As Boolean
        On Error Resume Next
        Err.Clear()

        Dim ret As Short '返値
        Dim W_CstID As String = txtCstID.Text 'お客様コード

        'お客様コード取得

        '************************************************************************
        ''お客様情報設定
        '************************************************************************
        Call ZZ00_com.com_initSSCommand(cmdClear, 3012, "新規登録画面にします。")
        cmdDelete.Enabled = True

        If KJ01_setCstData(W_CstID) = False Then
            If W_CstID = "" Then
                KJ01_SetCstAllData = True
                txtCstID.Text = ""
                gCstCd = ""
                Exit Function
            End If
            Return False
        End If

        If KJ01_Deldata_SetComboBox() = FAILURE Then '削除データの追加
            Return False
        End If

        '************************************************************************
        'グリッドの初期化 作業用TBLの作成
        '************************************************************************
        ret = makeWkTbl(W_CstID)
        If ret = FAILURE Then
            Return False
        End If

        '************************************************************************
        ''各グリッド設定
        '************************************************************************
        ret = initGridRst(W_CstID)
        If ret = FAILURE Then
            Return False
        End If

        '************************************************************************
        'グリット属性及びグリッド見出し部設定
        '************************************************************************
        Call setGridAttr()

        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          画面移行ボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '               修正   ：2004/12/22    SAGARA Ver4.0対応(調整項目7)
    '----------------------------------------------------------
    Private Sub cmdFrm_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim intRtn As Short 'リターンコード
        Dim intPushBtn As Short '押下ボタン番号
        Dim strGyoumuID As String = "" '業務ＩＤ
        Dim strGyoumuName As String = "" '業務名
        Dim S_CstCD As String = "" 'お客様コード
        Dim S_FrmHed As String = "" 'フレームヘッド
        Dim S_FrmNo As String = "" 'フレームナンバー
        Dim Change_Flg As Boolean '変更フラグ

        '************************************************************************
        ''メッセージパラメータ設定
        '************************************************************************
        intRtn = ZZ00_com.com_MenuBtnClick(cmdFrm, "KJ01", Index, strGyoumuID)
        If intRtn <> 0 Then
            ZZ00_com.com_showMessage("K000W02", Me.hWnd, intPushBtn, "KJ01", "cmdFrm_Click", CStr(intRtn), "com_MenuBtnClickエラー")
            Exit Sub
        End If

        Select Case strGyoumuID
            Case "SH01" '製品商談業務
                strGyoumuName = "製品商談業務"
            Case "SY01" '修理商談業務
                strGyoumuName = "修理商談業務"
            Case "BY01" 'クイックサービス業務
                strGyoumuName = "クイックサービス業務"
            Case "UK01" '売掛管理業務
                strGyoumuName = "売掛管理業務"
            Case "TR01" '登録書類発行業務
                strGyoumuName = "登録書類発行業務"
            Case "JB01" '自賠責保険証発行業務
                strGyoumuName = "自賠責保険証発行業務"
        End Select

        '************************************************************************
        ''入力変更確認処理
        '************************************************************************

        '現在のテキスト内容を取得
        Call TextAfter_Get()
        'フォームロード時と比較
        Call Text_Check(Change_Flg)
        'フォームロード時と変更がなければグリッドに変更がないかチェック

        If Change_Flg = False Then
            With grdPsnMbr
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = pOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With grdCoPic
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = cOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With grdCoMbr
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = mOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid2
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T2OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid3
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T3OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid4
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T4OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If

        If Change_Flg = False Then
            With TDBGrid5
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T5OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If

        '変更されているとTRUE
        If Change_Flg = True Then
            '確認メッセージ
            Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, strGyoumuName)
            '「キャンセル」を押下時
            If intPushBtn = MsgBoxResult.Cancel Then
                Exit Sub
            End If
        End If

        '********************************************************************
        ''業務規制チェック
        '********************************************************************

        'お客様コード取得
        S_CstCD = IIf(CShort(txtCstID.Text = vbNullString), "", txtCstID.Text)

        Select Case strGyoumuID
            Case "SH01" '製品商談業務
                'フレームナンバーは引き継がない
                S_FrmHed = ""
                S_FrmNo = ""

            Case "SY01" '修理商談業務
                '現行フレームナンバー取得
                If TDBGrid1.Row = 0 Then
                    S_FrmHed = ""
                    S_FrmNo = ""
                Else
                    '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                    S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                    S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
                    '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                End If

            Case "BY01" 'クイックサービス業務
                '現行フレームナンバー取得
                If TDBGrid1.Row = 0 Then
                    S_FrmHed = ""
                    S_FrmNo = ""
                Else
                    '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                    S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                    S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
                    '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                End If

            Case "UK01" '売掛管理業務
                '売掛管理遷移時はフレームナンバーは設定しない
                S_FrmHed = ""
                S_FrmNo = ""

            Case "TR01" '登録書類発行業務
                If TDBGrid1.Row = 0 Then
                    S_FrmHed = ""
                    S_FrmNo = ""
                Else
                    '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                    S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                    S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
                    '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                End If

            Case "JB01" '自賠責保険証発行業務
                If TDBGrid1.Row = 0 Then
                    S_FrmHed = ""
                    S_FrmNo = ""
                Else
                    '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                    S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                    S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
                    '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                End If
        End Select

        '業務規制チェック関数呼び出し
        intRtn = ZZ00_com.com_chkAplExec(objCon, objConTmp, strGyoumuID, Me.hWnd)
        If Err.Number = 0 Then
            If intRtn <> 0 Then
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000E15", Me.hWnd, intPushBtn, CurID, "cmdFrm_Click", CStr(Err.Number))
                'エラー発生時のボタン設定
                Call Errset_btn()
                Exit Sub
            End If
        Else
            'エラーメッセージ表示
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFrm_Click", CStr(Err.Number))
            'エラー発生時のボタン設定
            Call Errset_btn()
            Exit Sub
        End If

        '********************************************************************
        ''業務間画面遷移
        '********************************************************************
        Select Case strGyoumuID
            Case "SH01", "SY01", "BY01", "UK01" '製品商談業務,修理商談業務,クイックサービス業務,売掛管理業務
                intRtn = ZZ00_com.com_SetARGVEx(objConTmp, gPrevFrmID, "KJ01", strGyoumuID, pRegFlg, gPrevFrmData, S_CstCD)
            Case "TR01", "JB01" '登録書類発行業務,自賠責保険証発行業務
                intRtn = ZZ00_com.com_SetARGVEx(objConTmp, gPrevFrmID, "KJ01", strGyoumuID, pRegFlg, gPrevFrmData, S_CstCD)
        End Select

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "cmdFrm_Click", CStr(Err.Number))
            'エラー発生時のボタン設定
            Call Errset_btn()
        Else
            If intRtn <> 0 Then
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000E23", Me.hWnd, intRtn, CurID, "cmdFrm_Click", CStr(Err.Number))
            End If
        End If

        '********************************************************************
        ''画像ファイルを削除する
        '********************************************************************
        If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> vbNullString Then
            Kill((mWk_Path & "\TempCst"))
        End If

        '**********************************************************************************
        ' 画面を閉じる
        '**********************************************************************************
        Unload6(Me)

    End Sub

    '----------------------------------------------------------
    ' 概要          お客様情報検索ボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/24
    '               修正    :2004/12/22   SAGARA Ver4.0対応(調整項目7)
    '----------------------------------------------------------
    Private Sub cmdFind_Click() Handles cmdFind.Click

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim objKj02 As Object = Nothing 'お客様情報検索オブジェクト
        Dim objKJ07 As Object = Nothing
        Dim intPushBtn As Short '押下ボタン番号
        Dim intRtn As Short 'リターンコード
        Dim getCstID As String = ""
        Dim getFrmhed As String = ""
        Dim getFrmNo As String = ""
        Dim strGrdFrmhed As String = ""
        Dim strGrdFrmno As String = ""
        Dim rstChkCstCd As ADODB.Recordset
        Dim Change_Flg As Boolean '変更フラグ
        '///// 2002/06/13 HIT2故障対応-S
        Dim i As Integer 'カウンタ変数
        '///// 2002/06/13 HIT2故障対応-E
        '///// 2003/01/23 HOT21-0005故障対応_S /////
        Dim S_SQL As String = "" 'SQL格納変数
        Dim rstGetLastupdate As ADODB.Recordset '最終更新日時取得レコードセット
        '///// 2003/01/23 HOT21-0005故障対応_E /////

        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly

        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
        blnKJ02Loading = True
        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////

        '************************************************************************
        ''入力変更確認処理
        '************************************************************************

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        If blnMnuLoading = False Then 'フォームロード中はキャンセル・・・①
            '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

            '現在のテキスト内容を取得
            Call TextAfter_Get()
            'フォームロード時と比較
            Call Text_Check(Change_Flg)
            'フォームロード時と変更がなければグリッドに変更がないかチェック

            If Change_Flg = False Then
                With grdPsnMbr
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = pOldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With grdCoPic
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = cOldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With grdCoMbr
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = mOldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid2
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T2OldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid3
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T3OldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid4
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T4OldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If

            If Change_Flg = False Then
                With TDBGrid5
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T5OldValue <> ""
                    Else
                        ' TODO: CELL_TEST 初期OK クリア後OK
                        Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If

            '変更されているとTRUE
            If Change_Flg = True Then

                '確認メッセージ
                Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, "お客様情報検索画面")
                '「キャンセル」を押下時
                If intPushBtn = MsgBoxResult.Cancel Then
                    '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
                    blnKJ02Loading = False
                    '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////
                    Exit Sub
                End If
            End If
            '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        End If '・・・①ロード中キャンセルここまで
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_E/////

        '************************************************************************
        ''お客様情報検索画面呼び出し
        '************************************************************************
        Me.Enabled = False

        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        objKj02 = asm.CreateInstance("hitossub.Kj02001")
        'objKj02 = CreateObject6("HITOSSUB.kj02001")
        ' MODIFIED yamano END
        DoEvents6()
        intRtn = objKj02.KJ02_FormOpen(ZZ00_com, objCon, objConTmp, CurID)
        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
        blnKJ02Loading = False
        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////
        getCstID = objKj02.cst_cd
        getFrmhed = objKj02.gds_frmhed
        getFrmNo = objKj02.gds_frmno
        DoEvents6()
        '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
        '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
        objKj02.Close()
        objKj02 = Nothing
        asm = Nothing
        DoEvents6()
        If intRtn <> 0 Then
            Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, intPushBtn, "お客様情報検索画面")
            objKj02 = Nothing
            asm = Nothing
            Me.Enabled = True
            Me.SetFocus()
            Exit Sub
        End If
        Err.Clear()
        If StrComp(getCstID, CSTID) = 0 Then
            getCstID = ""
        End If
        If getCstID = "" And getFrmhed = "" And getFrmNo = "" Then
            Me.Enabled = True
            Exit Sub
        End If
        If getCstID <> vbNullString Then

            'お客様コード削除チェックを行う
            intRtn = ZZ00_com.com_makNewRecordset(objCon, "SELECT del_flg FROM ttb_cststd WHERE cst_cd = " & ZZ00_com.com_convSQL(getCstID) & "", "", rstChkCstCd)
            'システムエラー時
            If intRtn > 1 Then
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFind_Click", Err.Number, "お客様コードチェック異常: " & intRtn)
                rstChkCstCd.Close()
                rstChkCstCd = Nothing
                Me.Enabled = True
                Me.SetFocus()
                'エラー発生時のボタン設定
                Call Errset_btn()
                Exit Sub
                '選択されたお客様コードが存在しない場合
            ElseIf intRtn = 1 Then
                Call ZZ00_com.com_showMessage("K000E23", Me.hWnd, intPushBtn)
                rstChkCstCd.Close()
                rstChkCstCd = Nothing
                Me.Enabled = True
                Me.SetFocus()
                Exit Sub
            End If

            '選択されたお客様が削除されている場合
            If rstChkCstCd.Fields("del_flg").Value = -1 Then
                Call ZZ00_com.com_showMessage("KJ01E42", Me.hWnd, intPushBtn)
                rstChkCstCd.Close()
                rstChkCstCd = Nothing
                Me.Enabled = True
                Me.SetFocus()
                Exit Sub
            End If

            rstChkCstCd.Close()
            rstChkCstCd = Nothing

            'クリア処理
            '///// 2002/06/18 HSY2-0009 故障対応-S /////
            S_GroupcdT = ""
            S_GroupcdF = ""
            '///// 2002/06/18 HSY2-0009 故障対応-E /////
            Call KJ01_setDataClear(1)

            'お客様コードを渡す
            txtCstID.Text = getCstID
            gPrevFrmID = ""

            DoEvents6()

            'モードを照会・更新モードにする
            Call KJ01_SetCstAllData()

            DoEvents6()

            '***** フレームナンバーが返却された場合は、保有車情報設定画面に遷移する
            If getFrmhed <> vbNullString Then
                '選択した車両がお客様コードの現有車だった場合
                If chkIsOwnCar(getCstID, getFrmhed, getFrmNo) = 0 Then
                    ' MODIFIED yamano CreateObject -> assembly Load
                    asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
                    objKJ07 = asm.CreateInstance("hitossub.Kj07001")
                    'objKJ07 = CreateObject6("HITOSSUB.KJ07001")
                    ' MODIFIED yamano END
                    '保有車情報設定画面を表示
                    intRtn = objKJ07.KJ07_FormOpen(ZZ00_com, objCon, objConTmp, CurID, txtCstID.Text, getFrmhed, getFrmNo, vbNullString)
                    getCstID = objKJ07.cst_cd
                    getFrmhed = objKJ07.Frm_hed
                    getFrmNo = objKJ07.frm_no
                    objKJ07 = Nothing
                    asm = Nothing
                    '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_S /////
                    Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
                    '/////追加 2004/02/26 江崎 Ver3.00 0225HMJ様要望対応_E /////
                    If Err.Number = 0 And intRtn = 0 Then
                    Else
                        'エラーメッセージ表示
                        Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, intPushBtn, CurID, "cmdFinde_Click", CStr(Err.Number), "保有車情報画面遷移異常")
                        Me.Enabled = True
                        Me.SetFocus()
                        'エラー発生時のボタン設定
                        Call Errset_btn()
                        Exit Sub
                    End If
                End If

                '///// 2003/01/23 HOT21-0005故障対応_S /////
                '************************************************************************
                ''お客様基本テーブル最終更新日時取得（車両情報登録でお客様基本を更新しているため）
                '************************************************************************
                S_SQL = "SELECT last_update "
                S_SQL &= " FROM TTB_CSTSTD "
                S_SQL = S_SQL & " WHERE cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "

                'レコードセットのオープン
                intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, rstGetLastupdate)
                If intRtn <> 0 Then
                    rstGetLastupdate.Close()
                    rstGetLastupdate = Nothing
                    'エラーメッセージ表示
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFind_Click", CStr(Err.Number), "車両登録後更新日時取得異常")
                    'エラー発生時のボタン設定
                    Call Errset_btn()
                    Exit Sub
                End If
                D_NewDate = rstGetLastupdate.Fields("last_update").Value
                rstGetLastupdate.Close()
                rstGetLastupdate = Nothing
                '登録後グリッドを再表示する
                '************************************************************************
                'グリッドの初期化 作業用TBLの作成
                '************************************************************************
                intRtn = makeWkTbl(ByVal6(txtCstID.Text))
                If intRtn = FAILURE Then
                    'エラーメッセージ表示
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFind_Click", CStr(Err.Number), "作業用テーブル再作成異常")
                    Me.Enabled = True
                    'エラー発生時のボタン設定
                    Call Errset_btn()
                    Exit Sub
                End If
                '************************************************************************
                ''各グリッド用レコードセット設定
                '************************************************************************
                intRtn = initGridRst(ByVal6(txtCstID.Text))
                If intRtn = FAILURE Then
                    'エラーメッセージ表示
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFind_Click", CStr(Err.Number), "グリッド初期化異常")
                    Me.Enabled = True
                    'エラー発生時のボタン設定
                    Call Errset_btn()
                    Exit Sub
                End If
                '************************************************************************
                'グリット属性及びグリッド見出し部設定
                '************************************************************************
                Call setGridAttr()
                '///// 2003/01/23 HOT21-0005故障対応_E /////

                '************************************************************************
                '登録した車両にカーソルを移動する
                '************************************************************************
                '///// 2002/06/13 HIT2-0036故障対応-S /////
                'グリッドを画面と同期モードにする
                TDBGrid1.Redraw = VSFlex7L.RedrawSettings.flexRDNone
                TDBGrid1.DataMode = VSFlex7L.DataModeSettings.flexDMBound
                DoEvents6()
                '///// 2002/06/13 HIT2-0036故障対応-E /////
                With objOwnCarRst
                    If .RecordCount > 0 Then
                        .MoveFirst()
                        Do While Not .EOF
                            '///// 2002/06/13 HIT2-0036故障対応-S /////
                            '登録車両の検索方法をグリッドのデータから検索するように変更
                            i += 1
                            '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                            If TDBGrid1.TextMatrix(i, GRDOWNCAR_FRMHED) = getFrmhed And TDBGrid1.TextMatrix(i, GRDOWNCAR_FRMNO) = getFrmNo Then
                                '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                                Exit Do
                            End If
                            '///// 2002/06/13 HIT2-0036故障対応-E /////

                            .MoveNext()
                        Loop
                    End If
                End With

                '///// 2002/06/13 HIT2-0036故障対応-S /////
                'グリッドの幅の再調整
                With TDBGrid1
                    '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                    .ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
                    .ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
                    .ColWidth(GRDOWNCAR_MODEL) = .Width / 10 'タイプ
                    .ColWidth(GRDOWNCAR_TYPE) = .Width / 10 'カラー
                    .ColWidth(GRDOWNCAR_CLR) = .Width / 10 '機種
                    .ColWidth(GRDOWNCAR_YEAR) = .Width / 15 '年式
                    .ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
                    .ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
                    .ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
                    .ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
                    '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                    .DataMode = VSFlex7L.DataModeSettings.flexDMFree
                    .Redraw = VSFlex7L.RedrawSettings.flexRDDirect
                    .Appearance = VSFlex7L.AppearanceSettings.flex3D
                End With
                DoEvents6()
                '///// 2002/06/13 HIT2-0036故障対応-E /////
            End If
        End If

        Me.Enabled = True

        Call TextBefore_Get()

        With grdPsnMbr
            If .Rows - .FixedRows < 1 Then
                pOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With
        With grdCoPic
            If .Rows - .FixedRows < 1 Then
                cOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With
        With grdCoMbr
            If .Rows - .FixedRows < 1 Then
                mOldValue = ""
            Else
                ' TODO: CELL_TEST OK
                mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            End If
        End With

        If txtCstID.Text = "" Then
            With TDBGrid2
                T2OldValue = ""
            End With
            With TDBGrid3
                T3OldValue = ""
            End With
            With TDBGrid4
                T4OldValue = ""
            End With
            With TDBGrid5
                T5OldValue = ""
            End With
        Else
            With TDBGrid2
                If .Rows - .FixedRows < 1 Then
                    T2OldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
            With TDBGrid3
                If .Rows - .FixedRows < 1 Then
                    T3OldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
            With TDBGrid4
                If .Rows - .FixedRows < 1 Then
                    T4OldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
            With TDBGrid5
                If .Rows - .FixedRows < 1 Then
                    T5OldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With

        End If

        SSGridTag.SelectedTab = SSGridTag.TabPages(0)
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        picCstpsn.SelectedTab = picCstpsn.TabPages(0)
        picCstco.SelectedTab = picCstco.TabPages(0)
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
        chkBirthday.Value = 1

        Me.SetFocus()

    End Sub

    '----------------------------------------------------------
    ' 概要          登録ボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/23
    '----------------------------------------------------------

    Private Sub cmdReg_Click() Handles cmdReg.Click

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim intRtn As Short 'リターンコード
        Dim intPushBtn As Short '押下ボタン番号
        Dim cst_cd As String = "" 'お客様コード
        Dim ret As Short '返値
        Dim rstSysCstHst As ADODB.Recordset
        Dim rstSysCarHst As ADODB.Recordset
        Dim myRstSrc As ADODB.Recordset
        Dim ErrNo As Integer 'エラーナンバー
        Dim ErrMsg As String = "" 'エラーメッセージ
        Dim i As Short 'カウンタ
        Dim StrSelSql As String = ""
        Dim PushBtn As Short
        Dim rstWk As ADODB.Recordset
        '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_S /////
        Dim KakuninMsgId As String = "" '登録確認メッセージのＩＤ
        '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_E /////

        If Me.ActiveControl Is txtPsnZip Then
            Call txtPsnZip_LostFocus()
        End If
        If Me.ActiveControl Is txtCoZip Then
            Call txtCoZip_LostFocus()
        End If

        '入力チェック処理
        If KJ01_chkInputData() Then
            ChkdFg = False
            If objCntHstCstRst.RecordCount > 0 Then
                objCntHstCstRst.MoveFirst()
            End If
            Me.Enabled = False

            '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_S /////

            '新規登録の場合、同姓同名チェックを行う
            If Len6(txtCstID.Text) = 0 Then

                intRtn = Chk_SameName(ByVal6(txtCststd(1).Text), ByVal6(txtCststd(3).Text))
                Select Case intRtn
                    Case SUCCESS
                        KakuninMsgId = "KJ01Q19"
                    Case CHECKERR
                        KakuninMsgId = "KJ01Q56"
                    Case Else
                        'エラー処理
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdReg", Err.Number, "同姓同名チェック異常")
                        '抑止制御終了
                        Me.Enabled = True
                        D_NewDate = mdtBeforeDate
                        'エラー発生時のボタン設定
                        Call Errset_btn()
                        Me.Enabled = True
                        TDBGrid1.Visible = True
                        TDBGrid2.Visible = True
                        TDBGrid3.Visible = True
                        TDBGrid4.Visible = True
                        TDBGrid5.Visible = True
                        Exit Sub
                End Select

                '修正登録の場合、接触履歴（お客様）の空行の扱いを確認する
            Else
                With rstWk
                    For i = 1 To TDBGrid2.Rows - 1
                        If Len6(TDBGrid2.TextMatrix(i, 4)) < 1 Then
                            If (TDBGrid2.TextMatrix(i, 1) = Format6(Now, "YYYY/MM/DD") And ((TDBGrid2.TextMatrix(i, 2) = "" Or TDBGrid2.TextMatrix(i, 2) = "-1" Or TDBGrid2.TextMatrix(i, 2) = "1") And TDBGrid2.TextMatrix(i, 3) = "")) Then
                                If ChkdFg = False Then
                                    '空行としてよみとばしますか？
                                    Call ZZ00_com.com_showMessage("K000Q34", Me.hWnd, PushBtn)
                                    '空行としてよみとばさないが選択された場合
                                    If PushBtn = MsgBoxResult.No Then
                                        Me.Enabled = True
                                        Exit Sub
                                        '空行としてよみとばす
                                    Else
                                        ChkdFg = True
                                        Exit For
                                    End If
                                End If
                            End If
                        End If
                    Next
                End With
                KakuninMsgId = "KJ01Q19"
            End If

            Err.Clear()
            Call ZZ00_com.com_showMessage(KakuninMsgId, Me.hWnd, intPushBtn)

            '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_E /////

            If intPushBtn = MsgBoxResult.Ok Then

                '個人法人区分＝個人
                If optCstCo(0).Value = True Then
                    '請求書締め日が変更されていたら
                    If Trim(Text_Before(29)) <> Trim(cboBillDay(0).Text) Then
                        'チェックオフからオンに変更されていた場合は変更可能
                        If Text_Before(27) <> chkBill(0).Value And chkBill(0).Value = 1 Then
                            billchg_Flg = False
                        Else
                            billchg_Flg = True
                        End If
                    End If
                    '個人法人区分＝法人
                Else
                    '請求書締め日が変更されていたら
                    If Trim(Text_Before(30)) <> Trim(cboBillDay(1).Text) Then
                        'チェックオフからオンに変更されていた場合は変更可能
                        '' ///// 2002/06/25 故障対応-S /////
                        ''          請求書締め日が変更できない故障
                        If Text_Before(28) <> chkBill(1).Value And chkBill(1).Value = 1 Then
                            '' ///// 2002/06/25 故障対応-E /////
                            billchg_Flg = False
                        Else
                            billchg_Flg = True
                        End If
                    End If
                End If

                If billchg_Flg = True Then
                    '取引管理テーブルチェック
                    ret = chk_TRDINFMNG(ErrNo, ErrMsg)
                    If ret = CHECKERR Then
                        '###---2002/07/11 修正_S---###
                        '任意に請求書締め日を変更できるよう修正
                        Call ZZ00_com.com_showMessage("KJ01Q55", Me.hWnd, intPushBtn)
                        If intPushBtn = MsgBoxResult.No Then
                            Me.Enabled = True
                            billchg_Flg = False
                            Exit Sub
                        End If
                        '###---2002/07/11 修正_E---###
                        Me.Enabled = True
                        billchg_Flg = False
                    ElseIf ret <> 0 Then
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, "JB01", "cmdReg_Click", CStr(ErrNo), "chk_TRDINFMNG")
                        Call Errset_btn()
                        Me.Enabled = True
                        billchg_Flg = False
                        Exit Sub
                    End If
                End If

                '抑止制御開始
                Me.Enabled = False
                TDBGrid1.Visible = False
                TDBGrid2.Visible = False
                TDBGrid3.Visible = False
                TDBGrid4.Visible = False
                TDBGrid5.Visible = False
                'トランザクション開始
                objCon.BeginTrans()

                '新規登録・変更判定処理
                If Insert_Update() Then

                    'グリッドのデータをシステムデータベースに反映する
                    'レコードセットを明示的にUPDATEする
                    If objCntHstCstRst.RecordCount > 0 Then
                        objCntHstCstRst.MoveFirst()
                    End If

                    '接触履歴のシステムデータベースへの更新
                    If TDB2_Insert() = False Then
                        'エラー処理
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdReg", Err.Number, "接触履歴更新異常")
                        '抑止制御終了
                        Me.Enabled = True
                        objCon.RollbackTrans()
                        D_NewDate = mdtBeforeDate
                        'エラー発生時のボタン設定
                        Call Errset_btn()
                        Me.Enabled = True
                        TDBGrid1.Visible = True
                        TDBGrid2.Visible = True
                        TDBGrid3.Visible = True
                        TDBGrid4.Visible = True
                        TDBGrid5.Visible = True
                        Exit Sub
                    End If

                    'レコードセットを明示的にUPDATEする
                    If objCntHstCarRst.RecordCount > 0 Then
                        objCntHstCarRst.MoveFirst()
                    End If

                    '車両履歴のシステムデータベースへの更新
                    intRtn = TDB3_Insert()
                    If intRtn = 1 Then
                        Me.Enabled = True
                        objCon.RollbackTrans()
                        D_NewDate = mdtBeforeDate
                        Me.Enabled = True
                        TDBGrid1.Visible = True
                        TDBGrid2.Visible = True
                        TDBGrid3.Visible = True
                        TDBGrid4.Visible = True
                        TDBGrid5.Visible = True
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdReg", Err.Number, "車両履歴更新異常")
                        Exit Sub
                    End If

                    '//////////////////////////////////2002/02/19//////////////////////////////////////
                    '大沼広志
                    '車両履歴TBLシステムデータベース更新 (削除)
                    intRtn = TDB5_Delete()
                    If intRtn = False Then
                        Exit Sub
                    End If
                    '//////////////////////////////////////////////////////////////////////////////////

                    '************************************************************************
                    ''お客様情報設定処理
                    '************************************************************************

                    'トランザクション終了
                    objCon.CommitTrans()
                    Call Grid_Recordset_Close()

                    Call KJ01_SetCstAllData()
                    '終了メッセージ
                    TDBGrid1.Visible = True
                    TDBGrid2.Visible = True
                    TDBGrid3.Visible = True
                    TDBGrid4.Visible = True
                    TDBGrid5.Visible = True
                    gPrevFrmID = ""
                    Call ZZ00_com.com_showMessage("KJ01I44", Me.hWnd, intPushBtn)

                Else
                    'ロールバック
                    objCon.RollbackTrans()
                    D_NewDate = mdtBeforeDate
                    objCon.BeginTrans()
                End If

                With grdPsnMbr
                    If .Rows - .FixedRows < 1 Then
                        pOldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With grdCoPic
                    If .Rows - .FixedRows < 1 Then
                        cOldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With grdCoMbr
                    If .Rows - .FixedRows < 1 Then
                        mOldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With

                With TDBGrid2
                    If .Rows - .FixedRows < 1 Then
                        T2OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid3
                    If .Rows - .FixedRows < 1 Then
                        T3OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid4
                    If .Rows - .FixedRows < 1 Then
                        T4OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid5
                    If .Rows - .FixedRows < 1 Then
                        T5OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With

                Call TextBefore_Get()

                '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_S /////
                'キャンセルされた場合
            Else
                '同姓同名のお客様登録をキャンセルされた場合
                If KakuninMsgId = "KJ01Q56" Then
                    Me.Enabled = True
                    txtCststd(1).Focus()
                End If
                '/////修正 2002/11/25 橋本 Ver2.01 同姓同名チェック追加対応_E /////
            End If

        End If
        Me.Enabled = True

    End Sub

    '----------------------------------------------------------
    ' 概要          新規登録・更新判断処理
    ' 担当者        小岩　貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/07
    '----------------------------------------------------------
    Private Function Insert_Update() As Boolean
        On Error Resume Next
        Err.Clear()

        If Len6(txtCstID.Text) = 0 Then
            '登録処理
            If KJ01_SetInsert() Then
                Return True
            Else
                Return False
            End If
        Else
            '排他制御
            If KJ01_chkTranUpdate() Then
                '更新処理
                If KJ01_SetUpdate() Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        End If

    End Function

    '----------------------------------------------------------
    ' 概要          削除ボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/23
    '----------------------------------------------------------
    Private Sub cmdDelete_Click() Handles cmdDelete.Click

        On Error Resume Next
        Err.Clear()

        Dim intPushBtn As Short '押下ボタン番号
        Dim ret As Short '返り値
        Dim ErrNo As Integer 'エラー番号
        Dim ErrMsg As String = "" 'エラーメッセージ

        '取引管理テーブルチェック
        ret = chk_TRDINFMNG(ErrNo, ErrMsg)
        If ret = CHECKERR Then
            Call ZZ00_com.com_showMessage("KJ01E48", Me.hWnd, intPushBtn)
            Exit Sub
        ElseIf ret <> 0 Then
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, "JB01", "cmdDelete_Click", CStr(ErrNo), "chk_TRDINFMNG")
            Call Errset_btn()
            Exit Sub
        End If

        '取引中商談存在チェック
        ret = chk_OnBsn(ErrNo, ErrMsg)
        If ret = CHECKERR Then
            Call ZZ00_com.com_showMessage("KJ01E49", Me.hWnd, intPushBtn)
            Exit Sub
        ElseIf ret <> 0 Then
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, "JB01", "cmdDelete_Click", CStr(ErrNo), "chk_OnBsn")
            Call Errset_btn()
            Exit Sub
        End If

        '///// 2002/11/29 HUT21-20故障対応-S /////
        '有効入金存在チェック
        ret = chk_OnPayMng(ErrNo, ErrMsg)
        If ret = CHECKERR Then
            Call ZZ00_com.com_showMessage("KJ01E57", Me.hWnd, intPushBtn)
            Exit Sub
        ElseIf ret <> 0 Then
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, "JB01", "cmdDelete_Click", CStr(ErrNo), "chk_OnBsn")
            Call Errset_btn()
            Exit Sub
        End If
        '///// 2002/11/29 HUT21-20故障対応-S /////

        '確認MSG
        Call ZZ00_com.com_showMessage("KJ01Q15", Me.hWnd, intPushBtn)
        If intPushBtn = MsgBoxResult.Ok Then '「OK」ボタンクリック
            'トランザクション開始
            objCon.BeginTrans()
            '排他制御
            If KJ01_chkTranUpdate() Then
                '削除実行処理
                If KJ01_SetDelete() Then
                    'トランザクション終了
                    objCon.CommitTrans()
                    '画面クリア処理
                    '///// 2002/06/18 HSY2-0009 故障対応-S /////
                    S_GroupcdT = ""
                    S_GroupcdF = ""
                    '///// 2002/06/18 HSY2-0009 故障対応-E /////
                    Call KJ01_setDataClear(1)
                    '終了メッセージ

                    With grdPsnMbr
                        If .Rows - .FixedRows < 1 Then
                            pOldValue = ""
                        Else
                            ' TODO: CELL_TEST OK
                            pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                        End If
                    End With
                    With grdCoPic
                        If .Rows - .FixedRows < 1 Then
                            cOldValue = ""
                        Else
                            ' TODO: CELL_TEST OK
                            cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                        End If
                    End With
                    With grdCoMbr
                        If .Rows - .FixedRows < 1 Then
                            mOldValue = ""
                        Else
                            ' TODO: CELL_TEST OK
                            mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                        End If
                    End With

                    If gCstCd = "" Then
                        With TDBGrid2
                            T2OldValue = ""
                        End With
                        With TDBGrid3
                            T3OldValue = ""
                        End With
                        With TDBGrid4
                            T4OldValue = ""
                        End With
                        With TDBGrid5
                            T5OldValue = ""
                        End With
                    Else
                        With TDBGrid2
                            If .Rows - .FixedRows < 1 Then
                                T2OldValue = ""
                            Else
                                ' TODO: CELL_TEST OK
                                T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            End If
                        End With
                        With TDBGrid3
                            If .Rows - .FixedRows < 1 Then
                                T3OldValue = ""
                            Else
                                ' TODO: CELL_TEST OK
                                T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            End If
                        End With
                        With TDBGrid4
                            If .Rows - .FixedRows < 1 Then
                                T4OldValue = ""
                            Else
                                ' TODO: CELL_TEST OK
                                T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            End If
                        End With
                        With TDBGrid5
                            If .Rows - .FixedRows < 1 Then
                                T5OldValue = ""
                            Else
                                ' TODO: CELL_TEST OK
                                T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            End If
                        End With
                    End If
                    Call TextBefore_Get()

                    gPrevFrmID = ""
                    Call ZZ00_com.com_showMessage("KJ01I30", Me.hWnd, intPushBtn)
                Else
                    D_NewDate = mdtBeforeDate
                    objCon.RollbackTrans()
                End If
            Else
                D_NewDate = mdtBeforeDate
                objCon.RollbackTrans()
            End If
        End If

        Call TextBefore_Get()

        '///// 2002/06/18 HIT2-0042故障対応-S ////
        '///// 2002/06/18 HIT2-0042故障対応-E ////

        Call Combo_Size(Me)
        Call TextBefore_Get()

    End Sub

    '----------------------------------------------------------
    ' 概要          メニューへ戻るボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/24
    '----------------------------------------------------------
    Private Sub cmdBackMenu_Click() Handles cmdBackMenu.Click

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim intRtn As Short 'リターンコード
        Dim intPushBtn As Short '押下ボタン番号
        Dim Change_Flg As Boolean '変更フラグ

        '************************************************************************
        ''入力変更確認メッセージ
        '************************************************************************
        '現在のテキスト内容を取得
        Call TextAfter_Get()
        'フォームロード時と比較
        Call Text_Check(Change_Flg)
        'フォームロード時と変更がなければグリッドに変更がないかチェック
        If Change_Flg = False Then
            With grdPsnMbr
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = pOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With grdCoPic
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = cOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With grdCoMbr
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = mOldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid2
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T2OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid3
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T3OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If
        If Change_Flg = False Then
            With TDBGrid4
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T4OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If

        If Change_Flg = False Then
            With TDBGrid5
                If .Rows - .FixedRows < 1 Then
                    Change_Flg = T5OldValue <> ""
                Else
                    ' TODO: CELL_TEST OK
                    Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
        End If

        '変更されているとTRUE
        If Change_Flg = True Then

            '確認メッセージ
            Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, "メニュー")
            '「キャンセル」を押下時
            If intPushBtn = MsgBoxResult.Cancel Then
                Exit Sub
            End If
        End If

        '********************************************************************
        ''メニュー画面遷移処理
        '********************************************************************

        intRtn = ZZ00_com.com_SetARGV(0, "MN02", objConTmp, pRegFlg)

        Unload6(Me)

    End Sub

    '----------------------------------------------------------
    ' 概要          クリアボタン押下時処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/23
    '----------------------------------------------------------
    Private Sub cmdClear_Click() Handles cmdClear.Click

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim intPushBtn As Short '押下ボタン番号

        '************************************************************************
        ''確認メッセージ
        '************************************************************************
        Call ZZ00_com.com_showMessage("KJ01Q12", Me.hWnd, intPushBtn)

        '************************************************************************
        ''画面を非活性化
        '************************************************************************
        Me.Enabled = False

        '************************************************************************
        ''データクリア処理実行
        '************************************************************************
        '「ＯＫ」の時
        If intPushBtn = MsgBoxResult.Ok Then
            gPrevFrmID = ""

            'データクリア処理
            S_GroupcdT = ""
            '/////2002/06/18 HSY2-0009故障対応-S /////
            S_GroupcdF = ""
            '/////2002/06/18 HSY2-0009故障対応-E /////

            'modified yukuta start
            '個人法人切替可能にしたため区分がどちらの場合でも画面項目を全てクリアする
            'If cmdDelete.Enabled = False Then
            '    Call KJ01_setDataClear(0)
            'Else
            Call KJ01_setDataClear(1)
            'End If
            'modified yukuta end

            Call TextBefore_Get()

            With grdPsnMbr
                If .Rows - .FixedRows < 1 Then
                    pOldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
            With grdCoPic
                If .Rows - .FixedRows < 1 Then
                    cOldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With
            With grdCoMbr
                If .Rows - .FixedRows < 1 Then
                    mOldValue = ""
                Else
                    ' TODO: CELL_TEST OK
                    mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                End If
            End With

            If gCstCd = "" Then
                With TDBGrid2
                    T2OldValue = ""
                End With
                With TDBGrid3
                    T3OldValue = ""
                End With
                With TDBGrid4
                    T4OldValue = ""
                End With
                With TDBGrid5
                    T5OldValue = ""
                End With
            Else
                With TDBGrid2
                    If .Rows - .FixedRows < 1 Then
                        T2OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid3
                    If .Rows - .FixedRows < 1 Then
                        T3OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid4
                    If .Rows - .FixedRows < 1 Then
                        T4OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
                With TDBGrid5
                    If .Rows - .FixedRows < 1 Then
                        T5OldValue = ""
                    Else
                        ' TODO: CELL_TEST OK
                        T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If

            SSGridTag.SelectedTab = SSGridTag.TabPages(0)
            '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
            picCstpsn.SelectedTab = picCstpsn.TabPages(0)
            picCstco.SelectedTab = picCstco.TabPages(0)
            '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
            chkBirthday.Value = 1

            'タブを最初の項目に遷移
            optCstCo(0).SetFocus()
            'フォームのリフレッシュを行う
            Call RedrawWindow(Me)
        End If

        '************************************************************************
        ''画面を活性化
        '************************************************************************
        Me.Enabled = True

    End Sub

    '----------------------------------------------------------
    ' 概要          個人法人区分設定
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/22
    '----------------------------------------------------------
    Private Sub KJ01_SetPsnCo()

        On Error Resume Next
        Err.Clear()

        '個人法人区分＝個人
        If optCstCo(0).Value = True Then
            picCstpsn.Visible = True
            picCstco.Visible = False

            'modified yukuta start
            '個人法人共通項目のうち法人情報が入力されている場合は個人情報へ内容をコピー
            If Not txtCoZip.Value = vbNullString Then
                txtPsnZip.Value = txtCoZip.Value        '郵便番号
            End If
            If Not txtCstCo(0).Text = vbNullString Then
                txtCstPsn(0).Text = txtCstCo(0).Text    '住所１
            End If
            If Not txtCstCo(1).Text = vbNullString Then
                txtCstPsn(1).Text = txtCstCo(1).Text    '住所２
            End If
            If Not txtCstCo(2).Text = vbNullString Then
                txtCstPsn(2).Text = txtCstCo(2).Text    '住所３
            End If
            If Not txtCstCo(3).Text = vbNullString Then
                txtCstPsn(3).Text = txtCstCo(3).Text    '電話番号
            End If
            If Not txtCstCo(4).Text = vbNullString Then
                txtCstPsn(7).Text = txtCstCo(4).Text    'ホームページアドレス
            End If
            If optCstType2(0).Value = True Then         '既納見込客区分コード
                optCstType1(0).Value = True
            Else
                optCstType1(1).Value = True
            End If
            If Not txtCoMemo.Text = vbNullString Then
                txtMemo1.Text = txtCoMemo.Text          '文章メモ欄
            End If
            chkDM1.Value = chkDM2.Value                 'ＤＭ区分
            cboBillDay(0).SelectedIndex = cboBillDay(1).SelectedIndex   '請求書締切日
            chkBill(0).Value = chkBill(1).Value         '請求書発行フラグ
            'modified yukuta end

        End If

        '個人法人区分＝法人
        If optCstCo(1).Value = True Then
            picCstpsn.Visible = False
            picCstco.Visible = True

            'modified yukuta start
            '個人法人共通項目のうち個人情報が入力されている場合は法人情報へ内容をコピー
            If Not txtPsnZip.Value = vbNullString Then
                txtCoZip.Value = txtPsnZip.Value        '郵便番号
            End If
            If Not txtCstPsn(0).Text = vbNullString Then
                txtCstCo(0).Text = txtCstPsn(0).Text    '住所１
            End If
            If Not txtCstPsn(1).Text = vbNullString Then
                txtCstCo(1).Text = txtCstPsn(1).Text    '住所２
            End If
            If Not txtCstPsn(2).Text = vbNullString Then
                txtCstCo(2).Text = txtCstPsn(2).Text    '住所３
            End If
            If Not txtCstPsn(3).Text = vbNullString Then
                txtCstCo(3).Text = txtCstPsn(3).Text    '電話番号
            End If
            If Not txtCstPsn(7).Text = vbNullString Then
                txtCstCo(4).Text = txtCstPsn(7).Text    'ホームページアドレス
            End If
            If optCstType1(0).Value = True Then         '既納見込客区分コード
                optCstType2(0).Value = True
            Else
                optCstType2(1).Value = True
            End If
            If Not txtMemo1.Text = vbNullString Then
                txtCoMemo.Text = txtMemo1.Text          '文章メモ欄
            End If
            chkDM2.Value = chkDM1.Value                 'ＤＭ区分
            cboBillDay(1).SelectedIndex = cboBillDay(0).SelectedIndex   '請求書締切日
            chkBill(1).Value = chkBill(0).Value         '請求書発行フラグ
        End If

        '個人・法人区分選択
        S_CstCo = IIf(CShort(optCstCo(0).Value = True), SelPsn, SelCo)

        '会員情報取得
        Call KJ01_setMbrData(ByVal6(txtCstID.Text))
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '×ボタン押下時
    '担当者
    '小岩　貴志
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/09/15
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim intRtn As Short 'リターンコード
        Dim intPushBtn As Short '押下ボタン番号
        Dim Change_Flg As Boolean '変更フラグ

        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_S /////
        'フォームロード中および検索中はキャンセルにする
        If blnKJ02Loading = True Or blnMnuLoading = True Then
            Cancel = CShort(True)
            Exit Sub
        End If
        '/////修正 2004/10/27 江崎 Ver4.00 調整項目No18対応_E /////

        '************************************************************************
        ''入力変更確認メッセージ
        '************************************************************************
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then

            '現在のテキスト内容を取得
            Call TextAfter_Get()
            'フォームロード時と比較
            Call Text_Check(Change_Flg)
            'フォームロード時と変更がなければグリッドに変更がないかチェック
            If Change_Flg = False Then
                With grdPsnMbr
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = pOldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With grdCoPic
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = cOldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With grdCoMbr
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = mOldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid2
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T2OldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid3
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T3OldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If
            If Change_Flg = False Then
                With TDBGrid4
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T4OldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If

            If Change_Flg = False Then
                With TDBGrid5
                    If .Rows - .FixedRows < 1 Then
                        Change_Flg = T5OldValue <> ""
                    Else
                        ' TODO: CELL_TEST OK
                        Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    End If
                End With
            End If

            '変更されているとTRUE
            If Change_Flg = True Then

                '確認メッセージ
                Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, "メニュー")

                '***************************************************************
                ''アンロード解除
                '***************************************************************
                If intPushBtn = MsgBoxResult.Cancel Then

                    Cancel = 1
                    Exit Sub

                End If

            End If

            '********************************************************************
            ''メニュー画面遷移処理
            '********************************************************************

            intRtn = ZZ00_com.com_SetARGV(0, "MN02", objConTmp, CurID)

        End If

        '**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
        intRtn = ZZ00_com.com_PutWindowState(CurID, Me.WindowState)
        '**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '********************************************************************
        ''画像ファイルを削除する
        '********************************************************************
        If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> vbNullString Then
            Kill((mWk_Path & "\TempCst"))
        End If

        '********************************************************************
        ''レコードセット開放,その他のオブジェクト開放
        '********************************************************************
        Call Grid_Recordset_Close()
        objRec.Close()
        objRec = Nothing
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
        picPicture = Nothing
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'EXCLUDED: Me = Nothing

    End Sub

    Private Sub frmKJ01_Resize() Handles Me.Resize
        'modified yukuta start
        Dim d As Double

        'リサイズ後画面サイズがリサイズ前と変わりない場合
        'かつ最小化状態からの復帰でなければ終了()
        If Me.ClientSize.Width = lngBeforeScreenSizeWidth And _
           lngBeforeWindowState <> FormWindowState.Minimized Then Exit Sub

        'リサイズ前の画面サイズが設定されていなければ終了
        If lngBeforeScreenSizeWidth = 0 Then Exit Sub

        'Grid列幅伸縮率の算出
        If Me.WindowState = FormWindowState.Normal Then
            d = (Me.ClientSize.Width) / lngBeforeScreenSizeWidth
        ElseIf Me.WindowState = FormWindowState.Maximized Then
            d = (Me.ClientSize.Width) / lngBeforeScreenSizeWidth
        Else
            d = 1
        End If

        'Grid列幅調整

        With TDBGrid1
            '列幅設定
            .ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
            .ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
            .ColWidth(GRDOWNCAR_MODEL) = .Width / 10 '機種
            .ColWidth(GRDOWNCAR_TYPE) = .Width / 10 'タイプ
            .ColWidth(GRDOWNCAR_CLR) = .Width / 10 'カラー
            .ColWidth(GRDOWNCAR_YEAR) = .Width / 15 '年式
            .ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
            .ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
            .ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
            .ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
        End With

        With TDBGrid2
            .ColWidth(1) = .ColWidth(1) * d
            .ColWidth(2) = .ColWidth(2) * d
            .ColWidth(3) = .ColWidth(3) * d
            .ColWidth(4) = .ColWidth(4) * d
            .ColWidth(9) = .ColWidth(9) * d
        End With

        With TDBGrid3
            .ColWidth(1) = .ColWidth(1) * d
            .ColWidth(2) = .ColWidth(2) * d
            .ColWidth(5) = .ColWidth(5) * d
            .ColWidth(6) = .ColWidth(6) * d
            .ColWidth(7) = .ColWidth(7) * d
            .ColWidth(8) = .ColWidth(8) * d
            .ColWidth(13) = .ColWidth(13) * d
        End With

        With TDBGrid4
            .ColWidth(0) = .ColWidth(0) * d
            .ColWidth(5) = .ColWidth(5) * d
            .ColWidth(6) = .ColWidth(6) * d
        End With

        With TDBGrid5
            .ColWidth(0) = .Width / 8.3
            .ColWidth(1) = .Width / 8.3
            .ColWidth(2) = .Width / 8.3
            .ColWidth(3) = .Width / 8.3
            .ColWidth(4) = .Width / 8.3
            .ColWidth(5) = .Width / 8.3
            .ColWidth(6) = .Width / 8.3
            .ColWidth(7) = .Width / 8.3
        End With

        With grdPsnMbr
            .ColWidth(0) = .ColWidth(0) * d
            .ColWidth(1) = .ColWidth(1) * d
            .ColWidth(2) = .ColWidth(2) * d
            .ColWidth(3) = .ColWidth(3) * d
            .ColWidth(4) = .ColWidth(4) * d
            .ColWidth(5) = .ColWidth(5) * d
        End With

        With grdCoPic
            .ColWidth(0) = .ColWidth(0) * d
            .ColWidth(1) = .ColWidth(1) * d
            .ColWidth(2) = .ColWidth(2) * d
            .ColWidth(3) = .ColWidth(3) * d
        End With

        With grdCoMbr
            .ColWidth(0) = .ColWidth(0) * d
            .ColWidth(1) = .ColWidth(1) * d
            .ColWidth(2) = .ColWidth(2) * d
            .ColWidth(3) = .ColWidth(3) * d
            .ColWidth(4) = .ColWidth(4) * d
            .ColWidth(5) = .ColWidth(5) * d
        End With

        '画面サイズの保存
        If Me.WindowState <> FormWindowState.Minimized Then
            lngBeforeScreenSizeWidth = Me.ClientSize.Width
        End If

        'ウィンドウ状態の保存
        lngBeforeWindowState = Me.WindowState

        'modified yukuta end
    End Sub

    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
        '--------------------------------------
        '概要           フォームアンロード時
        '担当者         鶴長
        '製造担当者名   鶴長
        'ﾊﾟﾗﾒｰﾀ
        '戻値           なし
        '履歴           新規作成：2001/11/15
        '--------------------------------------
        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'EXCLUDED: Me = Nothing

    End Sub

    Private Sub grdCoMbr_GotFocus() Handles grdCoMbr.GotFocus
        'Call grdCoMbr_BeforeEdit(grdCoMbr.Row, grdCoMbr.Col, False)
    End Sub

	Private Sub grdCoMbr_RowColChange() Handles grdCoMbr.RowColChange

		On Error Resume Next
		Err.Clear()

		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdCoMbr.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

		With grdCoMbr
			If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7L.DataTypeSettings.flexDTBoolean Then
				.EditCell()
			End If
		End With

	End Sub

	Private Sub grdCoPic_RowColChange() Handles grdCoPic.RowColChange

		On Error Resume Next
		Err.Clear()

		With grdCoPic
			If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7L.DataTypeSettings.flexDTBoolean Then
				.EditCell()
			End If
		End With

    End Sub

    Private Sub grdPsnMbr_RowColChange() Handles grdPsnMbr.RowColChange

        On Error Resume Next
        Err.Clear()

        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
        'ヘッダクリック時は処理キャンセル
        If grdPsnMbr.MouseRow = 0 Then
            Exit Sub
        End If
        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        With grdPsnMbr
            If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7L.DataTypeSettings.flexDTBoolean Then
                .EditCell()
            End If
        End With

    End Sub

	Private Sub grdPsnMbr_StartEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdPsnMbr.StartEdit
		'--------------------------------------
		' 概要          個人で会員区分も入力時のチェック
		' 担当者        小岩　貴志
		' 製造担当者名
		'ﾊﾟﾗﾒｰﾀ
		' 戻値          なし
		' 履歴          新規作成：2001/09/16
		'--------------------------------------
		On Error Resume Next

		With grdPsnMbr
			Select Case .Row
				'会員区分
				Case 2
                    If .TextMatrix(1, Col) = vbNullString OrElse .TextMatrix(1, Col) = "Null" Then
                        Cancel = True
                    End If
			End Select
		End With

	End Sub

	Private Sub grdCoMbr_StartEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdCoMbr.StartEdit
		'--------------------------------------
		' 概要          法人で会員区分も入力時のチェック
		' 担当者        小岩　貴志
		' 製造担当者名
		'ﾊﾟﾗﾒｰﾀ
		' 戻値          なし
		' 履歴          新規作成：2001/09/16
		'--------------------------------------
		On Error Resume Next

		With grdCoMbr
			Select Case .Row
				'会員区分
				Case 2
                    If .TextMatrix(1, Col) = vbNullString OrElse .TextMatrix(1, Col) = "Null" Then
                        Cancel = True
                    End If
            End Select
		End With

	End Sub

	'----------------------------------------------------------
	' 概要          個人法人区分選択時の画面表示
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/22
	'----------------------------------------------------------
	Private Sub optCstCo_Click(ByRef Index As Short)

		On Error Resume Next
		Err.Clear()

        Call KJ01_SetPsnCo()

	End Sub

	'----------------------------------------------------------
	' 概要          個人法人区分オプションボタンゴットフォーカス
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/22
	'----------------------------------------------------------
	Private Sub optCstCo_GotFocus(ByRef Index As Short)

		On Error Resume Next
		Err.Clear()

	End Sub

	'----------------------------------------------------------
	' 概要          メール起動ボタン押下時処理
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/12
	'----------------------------------------------------------
	Private Sub cmdCstcoEmail_Click() Handles cmdCstcoEmail.Click

		On Error Resume Next
		Err.Clear()

		Dim lngReturn As Integer

		If LCase(VB.Left(mE_Address, 7)) <> "mailto:" Then
			mE_Address = "mailto:" & mE_Address
		End If

		lngReturn = shellExecute(Me.hWnd, "open", mE_Address, ControlChars.NullChar, ControlChars.NullChar, SW_SHOWNORMAL)

	End Sub

	'----------------------------------------------------------
	' 概要          メール起動ボタン押下時処理
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/12
	'----------------------------------------------------------
	Private Sub cmdCstpsnEmail_Click(ByRef Index As Short)

		On Error Resume Next
		Err.Clear()

		Dim lngReturn As Integer
		Dim strCommand As String = IIf(CShort(Index = 0), txtCstPsn(5).Text, txtCstPsn(6).Text)

		If LCase(VB.Left(strCommand, 7)) <> "mailto:" Then
			strCommand = "mailto:" & strCommand
		End If

		lngReturn = shellExecute(Me.hWnd, "open", strCommand, ControlChars.NullChar, ControlChars.NullChar, SW_SHOWNORMAL)

	End Sub

	'----------------------------------------------------------
	' 概要          ＵＲＬボタン（個人）押下時処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'   2001/10/04    URLが空の時と、http://以外のときに対応
	'----------------------------------------------------------
	Private Sub cmdUrl1_Click() Handles cmdUrl1.Click

		On Error Resume Next
		Err.Clear()

		Dim lngReturn As Integer
		Dim URL As String = txtCstPsn(7).Text
		If Len6(URL) = 0 Then
			URL = "about:blank"
		Else
			If Mid(URL, 1, 7) <> "http://" Then
				URL = "http://" & URL
			End If
		End If
		lngReturn = shellExecute(Me.hWnd, "open", URL, ControlChars.NullChar, ControlChars.NullChar, SW_SHOWNORMAL)

	End Sub

	'----------------------------------------------------------
	' 概要          ＵＲＬボタン（法人）押下時処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'   2001/10/04    URLが空の時と、http://以外のときに対応
	'----------------------------------------------------------
	Private Sub cmdUrl2_Click() Handles cmdUrl2.Click
		On Error Resume Next
		Err.Clear()

		Dim lngReturn As Integer
		Dim URL As String = txtCstCo(4).Text
		If Len6(URL) = 0 Then
			URL = "about:blank"
		Else
			If Mid(URL, 1, 7) <> "http://" Then
				URL = "http://" & URL
			End If
		End If
		lngReturn = shellExecute(Me.hWnd, "open", URL, ControlChars.NullChar, ControlChars.NullChar, SW_SHOWNORMAL)
	End Sub

	'----------------------------------------------------------
	' 概要          拡大ボタン押下時処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdLarge_Click() Handles cmdLarge.Click

		On Error Resume Next
		Err.Clear()

		frmKJ01_Picture.Show(1)

	End Sub

	'----------------------------------------------------------
	' 概要          参照ボタン押下時処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click

		On Error Resume Next
		Err.Clear()

		Dim ret As Short
		Dim PshBtn As Short

		On Error GoTo ErrHandler

		' CancelError プロパティをTrueに設定します。
		CommonDialog1.CancelError = True

		' Flags プロパティを設定します。
		CommonDialog1.Flags = MSComDlg.FileOpenConstants.cdlOFNHideReadOnly

		' リスト ボックスに表示されるフィルタを設定します。
		CommonDialog1.Filter = "画像ファイル (すべて)||"

		' [ファイルを開く] ダイアログ ボックスを表示します。
		CommonDialog1.ShowOpen()

		'TEMPフォルダの存在チェック（ない場合は作成する）
		If Dir6(mWk_Path, FileAttribute.Directory) = vbNullString Then
			MkDir((mWk_Path))
		End If

		'メッセージ出力必要性判定処理
		PshBtn = MsgBoxResult.No
		If GetPictureHandle6(picPicture.Picture) = 0 Or UCase(picPicture.Tag) = UCase(CommonDialog1.FileName) Then
			PshBtn = MsgBoxResult.Yes
		End If

		'TEMPファイルのコピー
		FileCopy(CommonDialog1.FileName, mWk_Path & "\TempCst")

		'画像はTempのものを表示（コピーしたファイルを表示）
		picPicture.Picture = LoadPicture6(mWk_Path & "\TempCst")
		picPicture.Tag = CommonDialog1.FileName

		cmdDelpicture.Enabled = True

ErrHandler:

	End Sub

	'----------------------------------------------------------
	' 概要          画面ハードコピー処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click

		On Error Resume Next
		Err.Clear()

		Dim I_Ret As Short = ZZ00_com.com_prtScreenImage '処理の戻り値

		'共通ハードコピー関数を呼び出す

	End Sub

	'----------------------------------------------------------
	' 概要
	'   保有車一覧登録ボタンクリック
	' 担当者
	'   太田　知克
	' ﾊﾟﾗﾒｰﾀ
	'   なし
	' 履歴
	'   新規作成：2001/08/25
	'   修正    ：2004/12/22     SAGARA Ver4.0対応(調整項目7)
	'----------------------------------------------------------
	Private Sub cmdCarInsert_Click() Handles cmdCarInsert.Click

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim objKJ07 As Object = Nothing	'保有車情報登録画面オープン
		Dim intRtn As Short	'リターンコード
		Dim intPushBtn As Short	'ボタン押下時番号
		Dim rstGetLastupdate As ADODB.RecordSet
		Dim S_SQL As String = ""
		Dim strGrdFrmhed As String = ""
		Dim strGrdFrmno As String = ""
		'///// 2002/06/13 HIT2故障対応-S
		Dim i As Integer 'カウンタ変数
		'///// 2002/06/13 HIT2故障対応-E
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly


		If cmdDelete.Enabled = True Then

			'*************************************************************************************
			''保有車情報登録画面呼び出し
			'*************************************************************************************
			Me.Enabled = False

            ' MODIFIED yamano CreateObject -> assembly Load
            asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
            objKJ07 = asm.CreateInstance("hitossub.Kj07001")
            'objKJ07 = CreateObject6("HITOSSUB.kj07001")
            ' MODIFIED yamano END
			intRtn = objKJ07.KJ07_FormOpen(ZZ00_com, objCon, objConTmp, CurID, txtCstID.Text, "", "", vbNullString)
			gCstCd = objKJ07.cst_cd
			gFrmNoH = objKJ07.Frm_hed
			gFrmNoL = objKJ07.frm_no
			objKJ07 = Nothing
            asm = Nothing

			Me.Enabled = True
			Me.SetFocus()

			If intRtn = 0 And Err.Number = 0 Then
			Else
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, intPushBtn, CurID, "cmdCarInsert_Click", CStr(Err.Number))
				Exit Sub

			End If

			'************************************************************************
			''お客様基本テーブル最終更新日時取得（車両情報登録でお客様基本を更新しているため）
			'************************************************************************
			S_SQL = "SELECT last_update "
			S_SQL &= " FROM TTB_CSTSTD "
			S_SQL = S_SQL & " WHERE cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "

			'レコードセットのオープン
			intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, rstGetLastupdate)
			If intRtn <> 0 Then
				rstGetLastupdate.Close()
				rstGetLastupdate = Nothing
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarInsert_Click", CStr(Err.Number), "車両登録後更新日時取得異常")
				'エラー発生時のボタン設定
				Call Errset_btn()
				Exit Sub
			End If
			D_NewDate = rstGetLastupdate.Fields("last_update").Value
			rstGetLastupdate.Close()
			rstGetLastupdate = Nothing

			'太田追加分（登録後グリッドを再表示する）
			'************************************************************************
			'グリッドの初期化 作業用TBLの作成
			'************************************************************************
			intRtn = makeWkTbl(ByVal6(txtCstID.Text))
			If intRtn = FAILURE Then
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number), "作業用テーブル再作成異常")
				Me.Enabled = True
				'エラー発生時のボタン設定
				Call Errset_btn()
				Exit Sub
			End If
			'************************************************************************
			''各グリッド用レコードセット設定
			'************************************************************************
			intRtn = initGridRst(ByVal6(txtCstID.Text))
			If intRtn = FAILURE Then
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number), "グリッド初期化異常")
				Me.Enabled = True
				'エラー発生時のボタン設定
				Call Errset_btn()
				Exit Sub
			End If
			'************************************************************************
			'グリット属性及びグリッド見出し部設定
			'************************************************************************
			Call setGridAttr()

			'************************************************************************
			'登録した車両にカーソルを移動する
			'************************************************************************
			'///// 2002/06/13 HIT2-0036故障対応-S /////
			'グリッドと画面を同期モードにする
			TDBGrid1.Redraw = VSFlex7L.RedrawSettings.flexRDNone
			TDBGrid1.DataMode = VSFlex7L.DataModeSettings.flexDMBound
			DoEvents6()
			'///// 2002/06/13 HIT2-0036故障対応-E /////

			With objOwnCarRst
				If .RecordCount > 0 Then
					.MoveFirst()
					'///// 2002/06/13 HIT2-0036故障対応-S /////
					'フレームナンバーがない場合は、未登録として検索しない
					If gFrmNoH = "" And gFrmNoL = "" Then
						'検索処理をしない
					Else
						'///// 2002/06/13 HIT2-0036故障対応-E /////
						Do While Not .EOF

							'///// 2002/06/13 HIT2-0036故障対応-S /////
							'登録車両の検索方法をグリッドのデータから検索するように変更

							i += 1
							'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
							If TDBGrid1.TextMatrix(i, GRDOWNCAR_FRMHED) = gFrmNoH And TDBGrid1.TextMatrix(i, GRDOWNCAR_FRMNO) = gFrmNoL Then
								'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
                                TDBGrid1.Row = i
                                Exit Do
							End If

							.MoveNext()
						Loop

						If .EOF = True Then
							.MoveFirst()
						End If
						'///// 2002/06/13 HIT2-0036故障対応-E /////
					End If
				End If
			End With

			'///// 2002/06/13 HIT2-0036故障対応-S /////
			'グリッドの幅の再調整
			With TDBGrid1
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
				.ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
				.ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
				.ColWidth(GRDOWNCAR_MODEL) = .Width / 10 '機種
				.ColWidth(GRDOWNCAR_TYPE) = .Width / 10	'タイプ
				.ColWidth(GRDOWNCAR_CLR) = .Width / 10 'カラー
				.ColWidth(GRDOWNCAR_YEAR) = .Width / 15	'年式
				.ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
				.ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
				.ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
				.ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********

				.DataMode = VSFlex7L.DataModeSettings.flexDMFree
				.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
				.Appearance = VSFlex7L.AppearanceSettings.flex3D
			End With
			DoEvents6()
			'///// 2002/06/13 HIT2-0036故障対応-E /////

			Call TextBefore_Get()

			With grdPsnMbr
				If .Rows - .FixedRows < 1 Then
					pOldValue = ""
				Else
					' TODO: CELL_TEST OK
					pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With grdCoPic
				If .Rows - .FixedRows < 1 Then
					cOldValue = ""
				Else
					' TODO: CELL_TEST OK
					cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With grdCoMbr
				If .Rows - .FixedRows < 1 Then
					mOldValue = ""
				Else
					' TODO: CELL_TEST OK
					mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With

			If gCstCd = "" Then
				With TDBGrid2
					T2OldValue = ""
				End With
				With TDBGrid3
					T3OldValue = ""
				End With
				With TDBGrid4
					T4OldValue = ""
				End With
				With TDBGrid5
					T5OldValue = ""
				End With
			Else
				With TDBGrid2
					If .Rows - .FixedRows < 1 Then
						T2OldValue = ""
					Else
						' TODO: CELL_TEST OK
						T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
					End If
				End With
				With TDBGrid3
					If .Rows - .FixedRows < 1 Then
						T3OldValue = ""
					Else
						' TODO: CELL_TEST OK
						T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
					End If
				End With
				With TDBGrid4
					If .Rows - .FixedRows < 1 Then
						T4OldValue = ""
					Else
						' TODO: CELL_TEST OK
						T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
					End If
				End With
				With TDBGrid5
					If .Rows - .FixedRows < 1 Then
						T5OldValue = ""
					Else
						' TODO: CELL_TEST OK
						T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
					End If
				End With
			End If

		Else
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("KJ01E31", Me.hWnd, intPushBtn, CurID, "cmdCarInsert_Click", CStr(Err.Number))
		End If

    End Sub

	'----------------------------------------------------------
	' 概要
	'   保有車一覧詳細ボタンクリック
	' 担当者
	'   太田　知克
	' ﾊﾟﾗﾒｰﾀ
	'   なし
	' 履歴
	'   新規作成：2001/08/25
	'   修正    :2004/12/22          SAGARA Ver4.0対応(調整項目7)
	'----------------------------------------------------------
	Private Sub cmdCarUpdate_Click() Handles cmdCarUpdate.Click

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim objKJ07 As Object = Nothing	'保有車情報登録画面オープン
		Dim intRtn As Short	'リターンコード
		Dim intPushBtn As Short	'ボタン押下時番号
		Dim rstGetLastupdate As ADODB.RecordSet
		Dim S_SQL As String = ""
		Dim Change_Flg As Boolean '変更フラグ
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly

		If TDBGrid1.Row = -1 Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("KJ01I39", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number))
			Exit Sub
		Else
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
            gFrmNoH = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
            gFrmNoL = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		End If

		'************************************************************************
		' 保有車情報登録画面呼び出し
		'************************************************************************
		Me.Enabled = False
        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        objKJ07 = asm.CreateInstance("hitossub.Kj07001")
        'objKJ07 = CreateObject6("HITOSSUB.kj07001")
        ' MODIFIED yamano END
		intRtn = objKJ07.KJ07_FormOpen(ZZ00_com, objCon, objConTmp, CurID, txtCstID.Text, gFrmNoH, gFrmNoL, vbNullString)
		gCstCd = objKJ07.cst_cd
		gFrmNoH = objKJ07.Frm_hed
		gFrmNoL = objKJ07.frm_no
        objKJ07 = Nothing
        asm = Nothing
        If Err.Number = 0 And intRtn = 0 Then
        Else
            'エラーメッセージ表示
            Call ZZ00_com.com_showMessage("K000E26", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number))
            Me.Enabled = True
            Me.SetFocus()
            Exit Sub

        End If

		'************************************************************************
		''お客様基本テーブル最終更新日時取得（車両情報登録でお客様基本を更新しているため）
		'************************************************************************
		S_SQL = "SELECT last_update "
		S_SQL &= " FROM TTB_CSTSTD "
		S_SQL = S_SQL & " WHERE cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "

		'レコードセットのオープン
		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, rstGetLastupdate)
		If intRtn <> 0 Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarInsert_Click", CStr(Err.Number), "車両登録後更新日時取得異常")
			rstGetLastupdate.Close()
			rstGetLastupdate = Nothing
			Me.Enabled = True
			Me.SetFocus()
			'エラー発生時のボタン設定
			Call Errset_btn()
			Exit Sub
		End If
		D_NewDate = rstGetLastupdate.Fields("last_update").Value
		rstGetLastupdate.Close()
		rstGetLastupdate = Nothing

		'太田追加分（登録後グリッドを再表示する）
		'************************************************************************
		'グリッドの初期化 作業用TBLの作成
		'************************************************************************
		intRtn = makeWkTbl(ByVal6(txtCstID.Text))
		If intRtn = FAILURE Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number), "作業用テーブル再作成異常")
			Me.Enabled = True
			Me.SetFocus()
			'エラー発生時のボタン設定
			Call Errset_btn()
			Exit Sub
		End If
		'************************************************************************
		''各グリッド用レコードセット設定
		'************************************************************************
		intRtn = initGridRst(ByVal6(txtCstID.Text))
		If intRtn = FAILURE Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdCarUpdate_Click", CStr(Err.Number), "グリッド初期化異常")
			Me.Enabled = True
			Me.SetFocus()
			'エラー発生時のボタン設定
			Call Errset_btn()
			Exit Sub
		End If
		'************************************************************************
		'グリット属性及びグリッド見出し部設定
		'************************************************************************
		Call setGridAttr()
		'///// 2002/06/13 HIT2-0036故障対応-S /////
		'グリッドの幅再調整
		With TDBGrid1
			.DataMode = VSFlex7L.DataModeSettings.flexDMBound
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			.ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
			.ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
			.ColWidth(GRDOWNCAR_MODEL) = .Width / 10 '機種
			.ColWidth(GRDOWNCAR_TYPE) = .Width / 10	'タイプ
			.ColWidth(GRDOWNCAR_CLR) = .Width / 10 'カラー
			.ColWidth(GRDOWNCAR_YEAR) = .Width / 15	'年式
			.ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
			.ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
			.ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
			.ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			.Appearance = VSFlex7L.AppearanceSettings.flex3D
		End With
		DoEvents6()
		'///// 2002/06/13 HIT2-0036故障対応-E /////

		'************************************************************************
		''正常終了
		'************************************************************************
		Call TextBefore_Get()
		With grdPsnMbr
			If .Rows - .FixedRows < 1 Then
				pOldValue = ""
			Else
				' TODO: CELL_TEST OK
				pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		With grdCoPic
			If .Rows - .FixedRows < 1 Then
				cOldValue = ""
			Else
				' TODO: CELL_TEST OK
				cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		With grdCoMbr
			If .Rows - .FixedRows < 1 Then
				mOldValue = ""
			Else
				' TODO: CELL_TEST OK
				mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With

		If gCstCd = "" Then
			With TDBGrid2
				T2OldValue = ""
			End With
			With TDBGrid3
				T3OldValue = ""
			End With
			With TDBGrid4
				T4OldValue = ""
			End With
			With TDBGrid5
				T5OldValue = ""
			End With
		Else
			With TDBGrid2
				If .Rows - .FixedRows < 1 Then
					T2OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid3
				If .Rows - .FixedRows < 1 Then
					T3OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid4
				If .Rows - .FixedRows < 1 Then
					T4OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid5
				If .Rows - .FixedRows < 1 Then
					T5OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If

		Me.Enabled = True
		Me.SetFocus()

	End Sub

	'----------------------------------------------------------
	'概要
	'   お客様接触履歴追加
	'担当者
	'   太田 知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成：2001/08/25
	'----------------------------------------------------------
	Private Sub cmdCstIns_Click() Handles cmdCstIns.Click

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim ret As Short 'リターンコード
		Dim btnret As Short	'押下時ボタン番号
		Dim strMax_cnthst_cd As String = ""	'ＭＡＸ履歴番号
        Dim myCom As ADODB.Command 'ＡＤＯコマンド
        Dim AdoRec As ADODB.Recordset 'レコードセット
        '************************************************************************
        ''接触履歴（お客様）テーブル最大履歴番号取得
        '************************************************************************

        'お客様が確定しているかどうかをチェック□
        If txtCstID.Text = "" Then
            Call ZZ00_com.com_showMessage("KJ01E31", Me.hWnd, btnret)
            Exit Sub
        End If

        myCom = New ADODB.Command()
        'myCom.ActiveConnection = objConTmp.ConnectionString
        myCom.ActiveConnection = objConTmp
        myCom.CommandText = "SELECT max(clng(cnthst_cd)) AS cnthst_cd FROM htb_cnthst"
        AdoRec = myCom.Execute()

		'strMax_cnthst_cd = IIf(CShort(IsNull6(AdoRec.Fields("cnthst_cd").Value)), "0000000001", CStr(Format6(AdoRec.Fields("cnthst_cd").Value + 1, "0000000000")))
		If IsDBNull(AdoRec.Fields("cnthst_cd").Value) Then
			strMax_cnthst_cd = "0000000001"
		Else
			strMax_cnthst_cd = CStr(Format6(AdoRec.Fields("cnthst_cd").Value + 1, "0000000000"))
		End If
        AdoRec = Nothing
        myCom = Nothing

        Dim iRtn As Short 'リターンコード
        Dim wk_RirekiCntNo As Integer '仮履歴通番
        Dim strNewRec As String = ""

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        TDBGrid2.Redraw = VSFlex7L.RedrawSettings.flexRDNone
        DoEvents6()
        With TDBGrid2
            strNewRec = ""
            strNewRec = strNewRec & strMax_cnthst_cd & ControlChars.Tab '接触履歴番号
            strNewRec = strNewRec & Format6(Today, "yyyy/mm/dd") & ControlChars.Tab '履歴日付
            strNewRec = strNewRec & -1 & ControlChars.Tab '接触事由
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '接触内容
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ご商談番号
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ｽﾃｰﾀｽ
            strNewRec = strNewRec & "0" & ControlChars.Tab '削除フラグ（０固定）
            strNewRec = strNewRec & "0" & ControlChars.Tab '登録区分コード（「手動」固定）
            strNewRec = strNewRec & txtCstID.Text & ControlChars.Tab 'お客様コード
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '表示用ｽﾃｰﾀｽ

            .AddItem(strNewRec, 1)
            .Row = 1
            .RowData(.Row) = VSFlex7L.RowStatusSettings.flexrsNew
            .ColSort(0) = VSFlex7L.SortSettings.flexSortNumericDescending

            If Err.Number <> 0 Then
                'エラーメッセージ表示
                ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, btnret, CurID, "cmdCstIns_Click", CStr(Err.Number))
                'グリッドのレコードセットをクローズする
                AdoRec.Close()
                AdoRec = Nothing
                myCom = Nothing
                TDBGrid2.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
                Me.Enabled = True
                Exit Sub
            End If

            'グリッド項目設定
            Call Set_DbgridData2()
            .Redraw = VSFlex7L.RedrawSettings.flexRDDirect

        End With

        '削除ボタン抑止解除
        cmdCstDel.Enabled = True

        Me.Enabled = True
        TDBGrid2.SetFocus()

    End Sub

    '----------------------------------------------------------
    ' 概要
    '   車両接触履歴追加
    ' 担当者
    '   太田　知克
    ' ﾊﾟﾗﾒｰﾀ
    '   なし
    ' 履歴
    '   新規作成：2001/08/25
    '----------------------------------------------------------
    Private Sub cmdCarIns_Click() Handles cmdCarIns.Click

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim ret As Short 'リターンコード
        Dim btnret As Short 'ボタン押下時コード
        Dim strMax_gds_hstcd As String = "" 'ＭＡＸ車両履歴番号
        Dim myCom As ADODB.Command 'ＡＤＯコマンド
        Dim AdoRec As ADODB.Recordset 'レコードセット
        Dim i As Short
        Dim Row As Short
        Dim status_nm As String = ""
        Dim status_cd As String = ""
        Dim Jiyuu_nm As String = ""
        Dim iRtn As Short 'リターンコード
        Dim wk_RirekiCntNo As Integer '仮履歴通番
        Dim strNewRec As String = ""

        'お客様が確定しているかどうかをチェック□
        If txtCstID.Text = "" Then
            Call ZZ00_com.com_showMessage("KJ01E31", Me.hWnd, btnret)
            Exit Sub
        End If

        '保有車が存在することのチェック□
        If objOwnCarRst.RecordCount = 0 Then
            Call ZZ00_com.com_showMessage("KJ01E40", Me.hWnd, btnret)
            Exit Sub
        End If

        If Err.Number <> 0 Then
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, Err.Number, "cmdCarIns_Click", "履歴追加チェック異常")
            'エラー発生時のボタン設定
            Call Errset_btn()
            Exit Sub
        End If

        '************************************************************************
        ''車両履歴テーブル最大履歴番号取得
        '************************************************************************
        myCom = New ADODB.Command()
        'myCom.ActiveConnection = objConTmp.ConnectionString
        myCom.ActiveConnection = objConTmp
        myCom.CommandText = "SELECT max(clng(gds_hstcd)) AS gds_hstcd FROM htb_gdshst"
        AdoRec = myCom.Execute()

        strMax_gds_hstcd = IIf(CShort(IsNull6(AdoRec.Fields("gds_hstcd").Value)), "0000000001", CStr(Format6(AdoRec.Fields("gds_hstcd").Value + 1, "0000000000")))

        '************************************************************************
        ''ＤＢグリット再表示
        '************************************************************************
        objCntHstCarRst.Sort = "gds_hstdate DESC,gds_hstcd DESC"
        TDBGrid3.Visible = False
        Err.Clear()
        TDBGrid3.Redraw = VSFlex7L.RedrawSettings.flexRDNone
        DoEvents6()

        With TDBGrid3
            strNewRec = ""
            strNewRec = strNewRec & strMax_gds_hstcd & ControlChars.Tab '車両履歴番号
            strNewRec = strNewRec & Format6(Today, "yyyy/mm/dd") & ControlChars.Tab '履歴日付
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '商品機種-ﾀｲﾌﾟ
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'フレームナンバーHEAD
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'フレームナンバー
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '走行距離(km)
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '履歴区分内容
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '内容
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ご商談番号
            strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ステータス
            strNewRec = strNewRec & "0" & ControlChars.Tab '登録区分コード
            strNewRec = strNewRec & "0" & ControlChars.Tab '履歴区分コード
            strNewRec = strNewRec & "0" & ControlChars.Tab '削除フラグ
            strNewRec = strNewRec & vbNullString & ControlChars.Tab '表示用ステータス
            .AddItem(strNewRec, 1)
            .Row = 1
            .RowData(.Row) = VSFlex7L.RowStatusSettings.flexrsNew
            .ColSort(0) = VSFlex7L.SortSettings.flexSortNumericDescending

            If Err.Number <> 0 Then
                'エラーメッセージ表示
                ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, btnret, CurID, "cmdCstIns_Click", CStr(Err.Number))
                'グリッドのレコードセットをクローズする
                AdoRec.Close()
                AdoRec = Nothing
                myCom = Nothing
                TDBGrid3.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
                Me.Enabled = True
                Exit Sub
            End If

            'グリッド項目設定
            Call Set_DbgridData3()
            .Redraw = VSFlex7L.RedrawSettings.flexRDDirect

        End With

        TDBGrid3.Visible = True

        '削除ボタン抑止解除
        cmdCarDel.Enabled = True

        Me.Enabled = True
        TDBGrid3.SetFocus()

        'レコードセット開放
        AdoRec.Close()
        AdoRec = Nothing
        myCom = Nothing

    End Sub

	'--------------------------------------
	' 概要
	' 家族グループの削除
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Sub cmdFmyDel_Click() Handles cmdFmyDel.Click

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim ret As Short 'リターンコード
		Dim btnret As Short	'押下時ボタン番号

		ret = ZZ00_com.com_showMessage("KJ01Q17", Me.hWnd, btnret)

		'「ＯＫ」の時
		If btnret = MsgBoxResult.Ok Then

			If Set_DbgridData() Then

				Call setGridAttr()

			End If

		End If

	End Sub

	'--------------------------------------
	' 概要
	' 家族グループの編集
	' 担当者
	' 小岩　貴志
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	' 履歴
	'         2001/09/10 新規作成
	'--------------------------------------
	Private Function Set_DbgridData() As Boolean

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim SQLString As String = "" 'ＳＱＬ文
		Dim intRtn As Short	'リターンコード
		Dim PushBtn As Short 'ボタン押下時番号

		Select Case objFmlGrpRst.RecordCount

			'レコードカウントが１件の時
			Case 1
				'///// 2002/06/13 HIT2-0036故障対応-S /////
				If TDBGrid4.TextMatrix(TDBGrid4.Row, 0) = txtCstID.Text Then
					'///// 2002/06/13 HIT2-0036故障対応-E /////

					'自分自身をグループを削除しようとした時のエラーメッセージ表示
					Call ZZ00_com.com_showMessage("KJ01E26", Me.hWnd, intRtn, CurID, "Set_DbgridData", CStr(Err.Number))
					Return False
				Else
					'レコードセット削除
                    '///// 2002/06/13 HIT2-0036故障対応-S ///// 
					objFmlGrpRst.MoveFirst()
					objFmlGrpRst.Find("cst_cd =" & ZZ00_com.com_convSQL(TDBGrid4.TextMatrix(TDBGrid4.Row, 0)) & "")
					'///// 2002/06/13 HIT2-0036故障対応-E /////
					objFmlGrpRst.Delete()
				End If

				'レコードカウントが２件の時
			Case 2

				'************************************************************************
				''作業用ＤＢお客様基本テーブルのＵｐｄａｔｅ
				'************************************************************************
				SQLString = "UPDATE TTB_CSTSTD SET cst_groupcd = Null "
				SQLString &= "WHERE cst_groupcd = "
				SQLString &= "( SELECT cst_groupcd  FROM ttb_cststd "
				SQLString = SQLString & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
				SQLString &= "AND del_flg = 0)"
				'ＳＱＬ実行
				objConTmp.Execute((SQLString))
				S_GroupcdT = ""

				If Err.Number <> 0 Then
					If Err.Number = LOCKERR Then
						Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
						Return False
					Else
						'エラーメッセージ表示
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "Set_DbgridData", CStr(Err.Number))
						Return False
					End If
				End If

				SQLString = "SELECT  * "
				SQLString &= "FROM  ttb_cststd "
				SQLString = SQLString & "WHERE  cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "

				'レコードカウントが３件以上の時
			Case Is >= 3
				'///// 2002/06/13 HIT2-0036故障対応-S /////
				If TDBGrid4.TextMatrix(TDBGrid4.Row, 0) = txtCstID.Text Then
					'///// 2002/06/13 HIT2-0036故障対応-E /////

					'************************************************************************
					''表示お客様コードのお客様基本テーブルのＵｐｄａｔｅ
					'************************************************************************
					SQLString = "UPDATE TTB_CSTSTD SET cst_groupcd = Null "
					SQLString = SQLString & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
					SQLString &= "AND del_flg = 0"
					'ＳＱＬ実行
					objConTmp.Execute((SQLString))
					S_GroupcdT = ""
					If Err.Number <> 0 Then
						If Err.Number = LOCKERR Then
							Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
							Return False
						Else
							'エラーメッセージ表示
							Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "Set_DbgridData", CStr(Err.Number))
							Return False
						End If
					End If

					SQLString = "SELECT * "
					SQLString &= "FROM  ttb_cststd "
					SQLString = SQLString & "WHERE  cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "

				Else
					'************************************************************************
					''表示以外のお客様コードのお客様基本テーブルのＵｐｄａｔｅ
					'************************************************************************
					SQLString = "UPDATE TTB_CSTSTD SET cst_groupcd = Null "
					'///// 2002/06/13 HIT2-0036故障対応-S /////
					SQLString = SQLString & "WHERE cst_cd = " & ZZ00_com.com_convSQL(TDBGrid4.TextMatrix(TDBGrid4.Row, 0), False) & " "
					'///// 2002/06/13 HIT2-0036故障対応-E /////
					SQLString &= "AND del_flg = 0"
					'ＳＱＬ実行
					objConTmp.Execute((SQLString))

					If Err.Number <> 0 Then
						If Err.Number = LOCKERR Then
							Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
							Return False
						Else
							'エラーメッセージ表示
							Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "Set_DbgridData", CStr(Err.Number))
							Return False
						End If
					End If

					SQLString = "SELECT * "
					SQLString &= "FROM  ttb_cststd "
					SQLString &= "WHERE  cst_groupcd = "
					SQLString &= " ( SELECT cst_groupcd FROM ttb_cststd "
					SQLString = SQLString & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
					SQLString &= " AND del_flg = 0)"

				End If

			Case Else

				Return True

		End Select

		intRtn = ZZ00_com.com_makNewRecordset(objConTmp, SQLString, vbNullString, objFmlGrpRst)

		If intRtn = 0 Or intRtn = 1 Then
			Return True
		Else
			If intRtn = 2 Then
				Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
				Return False
			Else
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "Set_DbgridData", CStr(Err.Number))
				Return False
			End If
		End If

	End Function

	'--------------------------------------
	' 概要
	' 家族グループの追加
	' 担当者
	' 吉川
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'         2001/09/10 新規作成
	'--------------------------------------
	Private Sub cmdFmyIns_Click() Handles cmdFmyIns.Click

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim objKj02 As Object = Nothing	'お客様情報検索画面オープン
		Dim S_SQL As String = "" 'ＳＱＬ文
		Dim strCst_cd As String = "" 'お客様コード
		Dim intRtn As Short	'リターンコード
		Dim wkcst_fstnsme1 As String = "" 'お客様姓
		Dim wkcst_fstnsme2 As String = "" 'お客様名
		Dim wkcst_groupcd As String = "" '家族グループコード
		Dim wk_name As String = "" 'お客様氏名
		Dim wk_FmlGrp As String = "" 'UPDATE時の家族グループコード
		Dim wk_SQL As String = "" 'ＳＱＬ分文
		Dim wk_cst_ID As String = ""
		Dim j As Integer 'カウンタ変数
		Dim rstChkTmpCstCd As ADODB.RecordSet '作業用DBのお客様コードの存在チェック用
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly

		'************************************************************************
		''お客様登録の確認
		'************************************************************************
		'お客様登録後でなければ、家族追加はできないのでエラーを表示
		If txtCstID.Text = "" Then
			Call ZZ00_com.com_showMessage("KJ01E31", Me.hWnd, intRtn, CurID, "cmdCarInsert_Click", CStr(Err.Number))
			Exit Sub
		End If

		'************************************************************************
		''お客様情報検索画面呼び出し
		'************************************************************************
		Me.Enabled = False
        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        objKj02 = asm.CreateInstance("hitossub.Kj02001")
        'objKj02 = CreateObject6("HITOSSUB.kj02001")
        ' MODIFIED yamano END

		'検索画面の表示
		intRtn = objKj02.KJ02_FormOpen(ZZ00_com, objCon, objConTmp, CurID)
		strCst_cd = objKj02.cst_cd
		gFrmNoH = objKj02.gds_frmhed
		gFrmNoL = objKj02.gds_frmno

		wk_cst_ID = strCst_cd
		objKj02 = Nothing
        asm = Nothing
		Me.Enabled = True
		Me.SetFocus()

		If intRtn <> 0 Then

			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000E23", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number))
			Exit Sub
		End If

		'************************************************************************
		''選択相手のデータ確認をする
		'************************************************************************

		'データが選択されていない場合は処理しない
		If wk_cst_ID = "" Then
			Exit Sub
		End If

		'検索結果が自分自身を選択していた場合はエラーとする。
		If wk_cst_ID = txtCstID.Text Then
			Call ZZ00_com.com_showMessage("KJ01E24", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number))
			Exit Sub
		End If

		'上様を選択した場合はエラーとする。
		If wk_cst_ID = "99999999999" Then
			Call ZZ00_com.com_showMessage("KJ01E37", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number))
			Exit Sub
		End If

		'************************************************************************
		''すでにグリッド内に表示されているかどうかを確認する
		'************************************************************************
		'グリッド内に表示されていた場合は、エラーとする
		If objFmlGrpRst.EOF <> True Then
			objFmlGrpRst.MoveFirst()
			For j = 0 To objFmlGrpRst.RecordCount
				If wk_cst_ID = objFmlGrpRst.Fields("cst_cd").Value Then
					Call ZZ00_com.com_showMessage("KJ01E38", Me.hWnd, intRtn, wk_cst_ID)
					Exit Sub
				End If
			Next
		End If
		'************************************************************************
		''選択相手の情報取得をする
		'************************************************************************
		'************************************************************************
		''レコードセットオープン
		'************************************************************************
		S_SQL = "SELECT * FROM ttb_cststd "
		S_SQL = S_SQL & "WHERE cst_cd =   " & ZZ00_com.com_convSQL(Trim(wk_cst_ID), False) & " AND del_flg = 0"

		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRecTmp)

		'戻り値のよるエラー判定
		If intRtn <> 0 Then

			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number))
			'エラー発生時のボタン設定
			Call Errset_btn()
			Exit Sub
		End If

		'************************************************************************
		''取得データの取得
		'************************************************************************
		wkcst_fstnsme1 = IIf(CShort(IsNull6(objRecTmp.Fields("cst_fstname1").Value)), vbNullString, objRecTmp.Fields("cst_fstname1").Value)
		wkcst_fstnsme2 = IIf(CShort(IsNull6(objRecTmp.Fields("cst_lstname1").Value)), vbNullString, objRecTmp.Fields("cst_lstname1").Value)
		wkcst_groupcd = IIf(CShort(IsNull6(objRecTmp.Fields("cst_groupcd").Value)), vbNullString, objRecTmp.Fields("cst_groupcd").Value)

		'選択データが未所属の場合
		If wkcst_groupcd = "" Then
			If S_GroupcdT = "" Then
				'仮採番でUPDATE処理
				wk_FmlGrp = S_GroupcdF
				S_GroupcdT = S_GroupcdF
			Else
				'本採番でUPDATE処理
				wk_FmlGrp = S_GroupcdT
			End If

			'選択データが所属済の場合
		Else
			If S_GroupcdT = "" Then
				'相手のコードでUPDATE処理
				wk_FmlGrp = wkcst_groupcd
				S_GroupcdT = wkcst_groupcd
			Else
				'ともに所属済みのためエラー
				Call ZZ00_com.com_showMessage("KJ01E25", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number))
				objRecTmp.Close()
				objRecTmp = Nothing
				Exit Sub
			End If
		End If

		'選択したお客様コードが作業用ＤＢにあるかどうかを見る
		'（一回家族に追加して削除した後にまた追加した場合の対応）
		wk_SQL = "SELECT * FROM ttb_cststd WHERE cst_cd = " & ZZ00_com.com_convSQL(strCst_cd) & ""
		intRtn = ZZ00_com.com_makNewRecordset(objConTmp, wk_SQL, "", rstChkTmpCstCd)
		'システムエラー
		If intRtn > 1 Then
			Call ZZ00_com.com_showMessage("KJ01E02", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number), "作業DBチェックエラー")
			rstChkTmpCstCd.Close()
			rstChkTmpCstCd = Nothing
			objRecTmp.Close()
			objRecTmp = Nothing
			Exit Sub
		End If

		rstChkTmpCstCd.Close()
		rstChkTmpCstCd = Nothing

		'選択したお客様コードが作業用ＤＢにある場合
		If intRtn = 0 Then
			'既にあるデータをワークから削除する
			wk_SQL = "DELETE FROM ttb_cststd WHERE cst_cd = " & ZZ00_com.com_convSQL(strCst_cd) & ""
			objConTmp.Execute((wk_SQL))
			If Err.Number <> 0 Then
				Call ZZ00_com.com_showMessage("KJ01E02", Me.hWnd, intRtn, CurID, "cmdFmyIns_Click", CStr(Err.Number), "重複データ削除異常")
				objRecTmp.Close()
				objRecTmp = Nothing
				Exit Sub
			End If
		End If

		'更新処理
		With objFmlGrpRst
			.AddNew()
			.Fields("cst_cd").Value = objRecTmp.Fields("cst_cd").Value 'お客様コード
			.Fields("csttype_cd").Value = objRecTmp.Fields("csttype_cd").Value
			.Fields("cstpsnco_cd").Value = objRecTmp.Fields("cstpsnco_cd").Value
			.Fields("pic_cd").Value = objRecTmp.Fields("pic_cd").Value
			.Fields("mngbase_cd").Value = objRecTmp.Fields("mngbase_cd").Value
			.Fields("cst_fstname1").Value = objRecTmp.Fields("cst_fstname1").Value
			.Fields("cst_lstname1").Value = objRecTmp.Fields("cst_lstname1").Value
			.Fields("cst_fstname2").Value = objRecTmp.Fields("cst_fstname2").Value
			.Fields("cst_lstname2").Value = objRecTmp.Fields("cst_lstname2").Value
			.Fields("cst_zip").Value = objRecTmp.Fields("cst_zip").Value
			.Fields("cst_addr1").Value = objRecTmp.Fields("cst_addr1").Value
			.Fields("cst_addr2").Value = objRecTmp.Fields("cst_addr2").Value
			.Fields("cst_addr3").Value = objRecTmp.Fields("cst_addr3").Value
			.Fields("CST_TEL").Value = objRecTmp.Fields("cst_tel").Value
			.Fields("cst_URL").Value = objRecTmp.Fields("cst_URL").Value
			.Fields("cst_date").Value = objRecTmp.Fields("cst_date").Value
			.Fields("cst_memo").Value = objRecTmp.Fields("cst_memo").Value
			.Fields("cst_dm").Value = objRecTmp.Fields("cst_dm").Value
			.Fields("cst_groupcd").Value = wk_FmlGrp
			.Fields("cst_billday").Value = objRecTmp.Fields("cst_billday").Value
			.Fields("cst_billflg").Value = objRecTmp.Fields("cst_billflg").Value
			.Fields("cst_lstcntdate").Value = objRecTmp.Fields("cst_lstcntdate").Value
			.Fields("Del_Flg").Value = objRecTmp.Fields("del_flg").Value
			.Fields("last_update").Value = objRecTmp.Fields("last_update").Value
			.Update()
		End With

		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "cmdFmyIns", CStr(Err.Number))
			'エラー発生時のボタン設定
			Call Errset_btn()
			Exit Sub
		End If

		TDBGrid4.Visible = False
		Call setGridAttr()
		TDBGrid4.Visible = True

	End Sub

	'--------------------------------------
	' 概要
	' 家族・グループの選択
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Sub cmdFmySel_Click() Handles cmdFmySel.Click

		Dim rstChkCstCd As ADODB.RecordSet
		Dim intRtn As Short
		On Error Resume Next
		Err.Clear()
		'***********************************************************************
		''変数定義
		'***********************************************************************
		Dim strCst_cd As String = "" 'お客様コード
		Dim intPushBtn As Short
		Dim Change_Flg As Boolean '変更フラグ
		'************************************************************************
		''入力変更確認処理
		'************************************************************************

		'現在のテキスト内容を取得
		Call TextAfter_Get()
		'選択時と比較
		Call Text_Check(Change_Flg)
		'選択時と変更がなければグリッドに変更がないかチェック
		If Change_Flg = False Then
			With grdPsnMbr
				If .Rows - .FixedRows < 1 Then
					Change_Flg = pOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With grdCoPic
				If .Rows - .FixedRows < 1 Then
					Change_Flg = cOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With grdCoMbr
				If .Rows - .FixedRows < 1 Then
					Change_Flg = mOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid2
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T2OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid3
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T3OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid4
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T4OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid5
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T5OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If

		'変更されているとTRUE
		If Change_Flg = True Then

			'確認メッセージ
			Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, "お客様情報設定画面")
			'「キャンセル」を押下時
			If intPushBtn = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If

		'***********************************************************************
		''レコードセット開放
		'***********************************************************************
		'///// 2002/06/13 HIT2-0036 故障対応-S /////
		strCst_cd = TDBGrid4.TextMatrix(TDBGrid4.Row, 0)
		'///// 2002/06/13 HIT2-0036 故障対応-S /////
		Call Grid_Recordset_Close()
		S_GroupcdT = ""
		S_GroupcdF = ""

		txtCstID.Text = strCst_cd
		WaitForm.Label1(0).Caption = "家族情報を読み込んでいます"
		WaitForm.Show()
		gCstCd = strCst_cd
		gFrmNoH = vbNullString
		gFrmNoL = vbNullString

		If strCst_cd <> vbNullString Then

			'お客様コード削除チェックを行う
			intRtn = ZZ00_com.com_makNewRecordset(objCon, "SELECT del_flg FROM ttb_cststd WHERE cst_cd = " & ZZ00_com.com_convSQL(strCst_cd) & "", "", rstChkCstCd)
			'システムエラー時
			If intRtn > 1 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdFind_Click", Err.Number, "お客様コードチェック異常: " & intRtn)
				rstChkCstCd.Close()
				rstChkCstCd = Nothing
				Me.Enabled = True
				Me.SetFocus()
				'エラー発生時のボタン設定
				Call Errset_btn()
				Exit Sub
				'選択されたお客様コードが存在しない場合
			ElseIf intRtn = 1 Then
				Call ZZ00_com.com_showMessage("K000E23", Me.hWnd, intPushBtn)
				rstChkCstCd.Close()
				rstChkCstCd = Nothing
				Me.Enabled = True
				Me.SetFocus()
				Exit Sub
			End If

			'選択されたお客様が削除されている場合
			If rstChkCstCd.Fields("del_flg").Value = -1 Then
				Call ZZ00_com.com_showMessage("KJ01E42", Me.hWnd, intPushBtn)
				rstChkCstCd.Close()
				rstChkCstCd = Nothing
				Me.Enabled = True
				Me.SetFocus()
				Exit Sub
			End If

			rstChkCstCd.Close()
			rstChkCstCd = Nothing

			'クリア処理
			Call KJ01_setDataClear(1)

			'お客様コードを渡す
			txtCstID.Text = strCst_cd

			DoEvents6()

			'モードを照会・更新モードにする
			Call KJ01_SetCstAllData()

			DoEvents6()
		End If
		Me.Enabled = True
		Me.SetFocus()

		Call TextBefore_Get()

		With grdPsnMbr
			If .Rows - .FixedRows < 1 Then
				pOldValue = ""
			Else
				' TODO: CELL_TEST OK
				pOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		With grdCoPic
			If .Rows - .FixedRows < 1 Then
				cOldValue = ""
			Else
				' TODO: CELL_TEST OK
				cOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		With grdCoMbr
			If .Rows - .FixedRows < 1 Then
				mOldValue = ""
			Else
				' TODO: CELL_TEST OK
				mOldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With

		If gCstCd = "" Then
			With TDBGrid2
				T2OldValue = ""
			End With
			With TDBGrid3
				T3OldValue = ""
			End With
			With TDBGrid4
				T4OldValue = ""
			End With
			With TDBGrid5
				T5OldValue = ""
			End With
		Else
			With TDBGrid2
				If .Rows - .FixedRows < 1 Then
					T2OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T2OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid3
				If .Rows - .FixedRows < 1 Then
					T3OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid4
				If .Rows - .FixedRows < 1 Then
					T4OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T4OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
			With TDBGrid5
				If .Rows - .FixedRows < 1 Then
					T5OldValue = ""
				Else
					' TODO: CELL_TEST OK
					T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If

		SSGridTag.SelectedTab = SSGridTag.TabPages(0)
		picCstpsn.SelectedTab = picCstpsn.TabPages(0)
		picCstco.SelectedTab = picCstco.TabPages(0)
		chkBirthday.Value = 1

		Unload6(WaitForm)

	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'///// 2002/06/13 HIT2-0036故障対応-E　/////

	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub picCstco_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles picCstco.SelectedIndexChanged

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(picCstco.TabCount) - 1
			picCstco.TabPages(i).Image = hitoscst.My.Resources.Resources.bmp9004
		Next

		picCstco.SelectedTab.Image = hitoscst.My.Resources.Resources.bmp9007


		'Call RedrawWindow(Me)
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'Call Combo_Size(Me)
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub

	'Private Sub picCstco_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles picCstco.TabClick

	'    On Error Resume Next
	'    Err.Clear()

	'    Dim objTab As Object = Nothing

	'    For Each objTab In picCstco.TabPages
	'        objTab.CaptionImage = 1
	'    Next

	'    NewTab.CaptionImage = 2

	'    Call RedrawWindow(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'    Call Combo_Size(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub picCstpsn_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles picCstpsn.SelectedIndexChanged

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(picCstpsn.TabCount) - 1
			picCstpsn.TabPages(i).Image = hitoscst.My.Resources.Resources.bmp9004
		Next

		picCstpsn.SelectedTab.Image = hitoscst.My.Resources.Resources.bmp9007

		'Call RedrawWindow(Me)
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'Call Combo_Size(Me)
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub
	'Private Sub picCstpsn_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles picCstpsn.TabClick

	'    On Error Resume Next
	'    Err.Clear()

	'    Dim objTab As Object = Nothing

	'    For Each objTab In picCstpsn.TabPages
	'        objTab.CaptionImage = 1
	'    Next

	'    NewTab.CaptionImage = 2

	'    Call RedrawWindow(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'    Call Combo_Size(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub SSGridTag_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SSGridTag.SelectedIndexChanged

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(SSGridTag.TabCount) - 1
			SSGridTag.TabPages(i).Image = hitoscst.My.Resources.Resources.bmp9004
		Next

		SSGridTag.SelectedTab.Image = hitoscst.My.Resources.Resources.bmp9007

		'Call RedrawWindow(Me)
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'Call Combo_Size(Me)
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub
	'Private Sub SSGridTag_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles SSGridTag.TabClick

	'    On Error Resume Next
	'    Err.Clear()

	'    Dim objTab As Object = Nothing

	'    For Each objTab In SSGridTag.TabPages
	'        objTab.CaptionImage = 1
	'    Next

	'    NewTab.CaptionImage = 2

	'    Call RedrawWindow(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'    Call Combo_Size(Me)
	'    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub SSResizer1_ResizeComplete() Handles SSResizer1.ResizeComplete

		On Error Resume Next
		Err.Clear()

		optCstCo(0).Refresh()
		optCstCo(1).Refresh()

	End Sub

	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'----------------------------------------------------------
	' 概要          郵便番号ゴットフォーカスイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/10
	'----------------------------------------------------------
	Private Sub txtCoZip_GotFocus() Handles txtCoZip.GotFocus

		'エラー抑止
		On Error Resume Next
		Err.Clear()

		BeforeData = txtCoZip.Text

		'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub

	Private Sub txtCoZip_LostFocus() Handles txtCoZip.LostFocus

		On Error Resume Next

		Dim intRtn As Short	'リターンコード
		Dim strAddress As String = "" '住所

		If BeforeData = txtCoZip.Text Then
			Exit Sub
		End If

		'画面表示中は自動表示をしない
		If Me.Enabled = False Then
			Exit Sub
		End If

		'スペース検索
		If InStr(txtCoZip.Value, Space(1)) <> 0 Then
			Exit Sub
		End If

		'住所取得処理
		If Len6(txtCoZip.Value) = 7 Then
			intRtn = ZZ00_com.com_getAddr(txtCoZip.Value, strAddress)
			If intRtn = 0 And Err.Number = 0 Then
				txtCstCo(0).Text = strAddress
			Else
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "com_getAddr", CStr(Err.Number))
			End If
		End If

	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	Private Sub txtCstCo_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)

		On Error Resume Next
		Err.Clear()

		DoEvents6()
		txtCstCo(Index).Refresh()

	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'----------------------------------------------------------
	' 概要          生年月日チェンジイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/14
	'----------------------------------------------------------
	Private Sub imBirthday_Change(ByVal sender As Object, ByVal e As System.EventArgs) Handles imBirthday.TextChanged

		On Error Resume Next
		Err.Clear()

        'modified yukuta 
        If Me.Visible = False Then Exit Sub

		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
		If IsDate6(imBirthday.Value) Then
			'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////

			My.Computer.Keyboard.SendKeys("{TAB}")

		End If

	End Sub

	'----------------------------------------------------------
	' 概要          生年月日キープレスイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/15
	'----------------------------------------------------------
	Private Sub imBirthday_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imBirthday.KeyPress

		On Error Resume Next
		Err.Clear()


		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
		If IsDate6(imBirthday.Value) Then
			'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////

			If AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyDelete And AscW(e.KeyChar) <> VBRUN.KeyCodeConstants.vbKeyBack Then

				e.KeyChar = Chr(0)
				txtCstPsn(3).Focus()

			End If

		End If

	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	Private Sub txtCstPsn_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)

		On Error Resume Next
		Err.Clear()

		DoEvents6()
		txtCstPsn(Index).Refresh()

	End Sub

	'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	'----------------------------------------------------------
	' 概要          個人郵便番号処理の変更フラグ更新処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub txtPsnZip_Change() Handles txtPsnZip.TextChanged

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim intRtn As Short	'リターンコード
		Dim strAddress As String = "" '住所

		'画面表示中は自動表示をしない
		If Me.Enabled = False Then
			Exit Sub
		End If

		'************************************************************************
		''スペース検索
		'************************************************************************
		If InStr(txtPsnZip.Value, Space(1)) <> 0 Then
			Exit Sub
		End If

		'************************************************************************
		''住所取得処理
		'************************************************************************
		If Len6(txtPsnZip.Value) = 7 Then
			If Len6(txtCstPsn(0).Text) <> 0 Or Len6(txtCstPsn(1).Text) <> 0 Then
				Exit Sub
			End If
		My.Computer.Keyboard.SendKeys("{TAB}")
		End If

	End Sub

	'----------------------------------------------------------
	' 概要          個人郵便ゴットフォーカスイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/10
	'----------------------------------------------------------
	Private Sub txtPsnZip_GotFocus() Handles txtPsnZip.GotFocus

		On Error Resume Next
		Err.Clear()

		BeforeData = txtPsnZip.Text

		'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

	End Sub

	'----------------------------------------------------------
	' 概要          法人情報処理の変更フラグ更新処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' Index        I    Integer     各フィールドインデックス
	' 戻値
	' なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Private Sub txtCstCo_Change(ByRef Index As Short)

		On Error Resume Next
		Err.Clear()
		DoEvents6()
		txtCstCo(Index).Refresh()

	End Sub

	'----------------------------------------------------------
	' 概要          法人郵便番号処理の変更フラグ更新処理
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/08/21
	'----------------------------------------------------------
	Private Sub txtCoZip_Change() Handles txtCoZip.TextChanged

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim intRtn As Short	'リターンコード
		Dim strAddress As String = "" '住所

		'画面表示中は自動表示をしない
		If Me.Enabled = False Then
			Exit Sub
		End If

		'************************************************************************
		''スペース検索
		'************************************************************************
		If InStr(txtCoZip.Value, Space(1)) <> 0 Then

			Exit Sub

		End If

		'************************************************************************
		''住所取得処理
		'************************************************************************
		If Len6(txtCoZip.Value) = 7 Then

			If Len6(txtCstCo(0).Text) <> 0 Or Len6(txtCstCo(1).Text) <> 0 Then
				Exit Sub
			End If
			My.Computer.Keyboard.SendKeys("{TAB}")
		End If

	End Sub

	'----------------------------------------------------------
	' 概要          テキストボックス日キーダウンイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/16
	'----------------------------------------------------------
	'Private Sub txtCoZip_KeyPress(ByRef KeyAscii As Short) Handles txtCoZip.KeyPress6

	'	On Error Resume Next
	'	Err.Clear()

	'	'************************************************************************
	'	''変数定義
	'	'************************************************************************
	'	Dim intRtn As Short	'リターンコード
	'	Dim strAddress As String = "" '住所

	'	'************************************************************************
	'	''スペース検索
	'	'************************************************************************
	'	If InStr(txtCoZip.Value, Space(1)) <> "0" Then

	'		Exit Sub

	'	End If

	'End Sub

	'----------------------------------------------------------
	' 概要          生年月日より年齢の算出
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/25
	'----------------------------------------------------------
	Private Sub imBirthday_LostFocus() Handles imBirthday.LostFocus

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim intPushBtn As Short	'押下ボタン番号

		'************************************************************************
		''年齢計算
		'************************************************************************

		If Not imBirthday.Value Is Nothing Then
			'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
			If Format6(imBirthday.Value, "yyyy/mm/dd") <= Format6(Today, "yyyy/mm/dd") Then
				txtAge.Text = IIf(CShort((IsDate6(imBirthday.Value))), Set_Age(ByVal6(imBirthday.Value)), vbNullString)
				'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////
			Else
				'エラーメッセージ表示
				Call ZZ00_com.com_showMessage("KJ01E13", Me.hWnd, intPushBtn, CurID, "imBirthday_LostFocus", CStr(Err.Number))
				imBirthday.Text = vbNullString
				txtAge.Text = vbNullString
				imBirthday.Focus()
			End If
		Else
			'日付以外の時は年齢をクリアする。
			txtAge.Text = ""
		End If

	End Sub

	'----------------------------------------------------------
	' 概要          ボタン等の画像貼付け
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/21
	'           　　修正　　：2004/12/22   SAGARA Ver4.0対応(調整項目7)
	'----------------------------------------------------------
	Public Sub KJ01_SetPicture()

		On Error Resume Next
		Err.Clear()

        imgHonda.Picture = ZZ00_com.com_getPicture(9000)
		imgLogo.Picture = ZZ00_com.com_getPicture(9004)

		Call ZZ00_com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_com.com_initSSCommand(cmdCstpsnEmail(0), 9105, "メールを送信します。")
		Call ZZ00_com.com_initSSCommand(cmdCstpsnEmail(1), 9105, "メールを送信します。")
		Call ZZ00_com.com_initSSCommand(cmdCstcoEmail, 9105, "メールを送信します。")
		Call ZZ00_com.com_initSSCommand(cmdUrl1, 9106, "インターネットに接続します。")
		Call ZZ00_com.com_initSSCommand(cmdUrl2, 9106, "インターネットに接続します。")

		Call ZZ00_com.com_initSSCommand(cmdSelect, 3009, "登録する写真を選択します。")
		Call ZZ00_com.com_initSSCommand(cmdLarge, 3102, "写真を拡大して表示します。")
		Call ZZ00_com.com_initSSCommand(cmdDelpicture, 3020, "表示中の写真を取消します。")
		Call ZZ00_com.com_initSSCommand(cmdClear, 3000, "入力内容をクリアします。")

		Call ZZ00_com.com_initSSCommand(cmdFind, 100, "お客様の検索を行います。")
		Call ZZ00_com.com_initSSCommand(cmdReg, 103, "お客様の登録を行います。")
		Call ZZ00_com.com_initSSCommand(cmdDelete, 104, "お客様の削除を行います。")
		Call ZZ00_com.com_initSSCommand(cmdBackMenu, 9, "メニューへ戻ります。")

		'Tag各ボタン
		Call ZZ00_com.com_initSSCommand(cmdCarInsert, 3100, "車両情報の登録を行います。")
		Call ZZ00_com.com_initSSCommand(cmdCarUpdate, 3101, "車両情報の詳細を表示します。")
		'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
		Call ZZ00_com.com_initSSCommand(cmdCarDelete, 3103, "車両情報の削除を行います。")
		'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		Call ZZ00_com.com_initSSCommand(cmdCstIns, 3001, "接触内容を追加します。")
		Call ZZ00_com.com_initSSCommand(cmdCstDel, 3002, "接触内容を削除します。")
		Call ZZ00_com.com_initSSCommand(cmdCarIns, 3001, "接触内容を追加します。")
		Call ZZ00_com.com_initSSCommand(cmdCarDel, 3002, "接触内容を削除します。")
		Call ZZ00_com.com_initSSCommand(cmdFmyIns, 3001, "家族・グループに追加します。")
		Call ZZ00_com.com_initSSCommand(cmdFmyDel, 3002, "家族・グループから削除します。")
		Call ZZ00_com.com_initSSCommand(cmdFmySel, 3003, "家族の詳細を表示します。")
		Call ZZ00_com.com_initSSCommand(cmdRePreview(0), 3031, "指定された期間の履歴を再表示します。")
		Call ZZ00_com.com_initSSCommand(cmdRePreview(1), 3031, "指定された期間の履歴を再表示します。")

		'補助ボタン
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(0), 3021, "修理商談画面を開きます。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(1), 3022, "部品用品ｸｲｯｸｻｰﾋﾞｽ画面を開きます。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(2), 3023, "登録書類発行画面を開きます。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(3), 3024, "自賠責保険証発行画面を開きます。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(4), 3025, "商談番号の詳細情報を表示します。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(5), 3025, "商談番号の詳細情報を表示します。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(6), 3027, "製品商談画面を開きます。")
		Call ZZ00_com.com_initSSCommand(cmdMenuSub(7), 3029, "仕入管理画面を開きます。")
		'///////////////////////////////////2002/2/13//////////////////////////////////
		'削除ボタンの追加
		'大沼広志
		Call ZZ00_com.com_initSSCommand(cmddel, 3002, "保有車情報の削除を行います。")
		'//////////////////////////////////////////////////////////////////////////////
	End Sub

	'----------------------------------------------------------
	' 概要          コンボボックスの設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ     Cst_kbn ：　個人法人区分（0:個人　1:法人　2:共通）
	' 引数名     I/O     引数型      コメント
	' 戻値          True:正常終了 False:異常終了
	' 履歴          新規作成：2001/08/22
	'----------------------------------------------------------
	Public Function KJ01_SetComboBox(ByRef Cst_kbn As Short) As Boolean

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim recSet_Combo As ADODB.RecordSet 'レコードセット
		Dim S_SQL As String = "" 'ＳＱＬ文
		Dim Index As Short '配列
		Dim intRtn As Short	'コンボ設定フラグ

		If Cst_kbn = 0 Then	'個人時
			'************************************************************************
			''職業コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT occ_cd, occ_nm FROM MTB_OCCNM ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(0))
			cboCstPsn(0).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''免許種別コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT lcstype_cd,lcstype FROM MTB_LCSTYPE "
			S_SQL &= "WHERE del_flg = 0 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsnL, , True)
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''趣味コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT hob_cd, hob_nm FROM MTB_HOBNM ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(2))
			cboCstPsn(2).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他１コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_psn FROM MTB_OPTHEDCONTPSN "
			S_SQL &= "WHERE opthed_psncd = 1 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(3))
			cboCstPsn(3).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他２コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_psn FROM MTB_OPTHEDCONTPSN "
			S_SQL &= "WHERE opthed_psncd = 2 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(4))
			cboCstPsn(4).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他３コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_psn FROM MTB_OPTHEDCONTPSN "
			S_SQL &= "WHERE opthed_psncd = 3 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(5))
			cboCstPsn(5).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他４コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_psn FROM MTB_OPTHEDCONTPSN "
			S_SQL &= "WHERE opthed_psncd = 4 ORDER BY dsp_num"
			'その他４取得データをコンボに設定
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsn(6))
			cboCstPsn(6).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他（個人）名称表示設定
			'************************************************************************
			S_SQL = "SELECT opthed_psncd,opthed_psnnm "
			S_SQL &= "FROM  MTB_OPTHEDPSN "

			'レコードセット
			intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, "opthed_psncd", recSet_Combo)

			'ＤＢエラーチェック
			If intRtn = 2 Or intRtn = 3 Then
				Return False
			End If

			If intRtn = 0 Then 'データ読込み正常時
				'ラベル名を変更
				Do Until recSet_Combo.EOF = True

					lblCstpsn(Index).Caption = recSet_Combo.Fields("opthed_psnnm").Value 'その他（個人）名をラベルにセット
					Index += 1
					recSet_Combo.MoveNext()
				Loop

				recSet_Combo.Close()
				recSet_Combo = Nothing
			End If

		ElseIf Cst_kbn = 1 Then	'法人時

			'************************************************************************
			''その他１コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_co FROM MTB_OPTHEDCONTCO "
			S_SQL &= "WHERE opthed_cocd = 1 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstCo(0))
			cboCstCo(0).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他２コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_co FROM MTB_OPTHEDCONTCO "
			S_SQL &= "WHERE opthed_cocd = 2 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstCo(1))
			cboCstCo(1).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他３コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_co FROM MTB_OPTHEDCONTCO "
			S_SQL &= "WHERE opthed_cocd = 3 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstCo(2))
			cboCstCo(2).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他４コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT dsp_num,opthedcont_co FROM MTB_OPTHEDCONTCO "
			S_SQL &= "WHERE opthed_cocd = 4 ORDER BY dsp_num"
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstCo(3))
			cboCstCo(3).Text = ""
			If intRtn <> 0 Then
				Return False
			End If

			'************************************************************************
			''その他（法人）名称表示設定
			'************************************************************************
			S_SQL = "SELECT opthed_cocd,opthed_conm "
			S_SQL &= "FROM MTB_OPTHEDCO "

			'レコードセット
			intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, "opthed_cocd", recSet_Combo)

			'ＤＢエラーチェック
			If intRtn = 2 Or intRtn = 3 Then
				Return False
			End If

			If intRtn = 0 Then 'データ読込み正常時
				'ラベル名を変更
				Index = 0
				Do Until recSet_Combo.EOF = True

					lblCstco(Index).Caption = recSet_Combo.Fields("opthed_conm").Value 'その他（法人）名をラベルにセット
					Index += 1
					recSet_Combo.MoveNext()
				Loop

				recSet_Combo.Close()
				recSet_Combo = Nothing
			End If

		ElseIf Cst_kbn = 2 Then	'共通時
			'************************************************************************
			'担当者コンボボックス設定
			'************************************************************************
			S_SQL = "SELECT  pic_cd, pic_nm "
			S_SQL &= " FROM MTB_PICNM "
			S_SQL &= "WHERE del_flg = 0 "
			S_SQL &= "ORDER BY dsp_num"

			'担当者取得データをコンボに設定
			intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboPicnm)
			If intRtn <> 0 Then
				Return False
			End If
		End If

		'************************************************************************
		''正常終了
		'************************************************************************
		Return True

	End Function

	'----------------------------------------------------------
	' 概要          データクリア
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ     Clear_kbn ：　クリア区分（0:個別クリア　1:ＡＬＬクリア）
	' 引数名     I/O     引数型      コメント
	' 戻値        O　　　Integer  　　正常：SUCCESS
	' 戻値        O　　　Integer  　　異常：FAILURE
	' 履歴          新規作成：2001/08/22
	'               修正   ：2004/12/22   SAGARA Ver4.0対応(調整項目7)
	'----------------------------------------------------------
	Public Function KJ01_setDataClear(ByRef Clear_kbn As Short) As Short

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		''変数定義
		'************************************************************************
		Dim Index As Short 'インデックス番号
		Dim ret As Short '返値
		Dim cst_cd As String = "" 'お客様コード
		Dim Cst_kbn As Short = 2 '個人法人区分（０：個人　１：法人　２：共通）
		Dim strSQL As String = ""
		Dim TableNm As Object = Nothing
		Dim i As Short
		Dim PushBtn As Short

		Dim DateDayDisplayField1 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
		Dim DateDayDisplayField2 As GrapeCity.Win.Editors.Fields.DateDayDisplayField = New GrapeCity.Win.Editors.Fields.DateDayDisplayField
		Dim DateDayField1 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
		Dim DateDayField2 As GrapeCity.Win.Editors.Fields.DateDayField = New GrapeCity.Win.Editors.Fields.DateDayField
		Dim DateEraDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraDisplayField = New GrapeCity.Win.Editors.Fields.DateEraDisplayField
		Dim DateEraField1 As GrapeCity.Win.Editors.Fields.DateEraField = New GrapeCity.Win.Editors.Fields.DateEraField
		Dim DateEraYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateEraYearDisplayField = New GrapeCity.Win.Editors.Fields.DateEraYearDisplayField
		Dim DateEraYearField1 As GrapeCity.Win.Editors.Fields.DateEraYearField = New GrapeCity.Win.Editors.Fields.DateEraYearField
		Dim DateLiteralDisplayField1 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField2 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField3 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralDisplayField4 As GrapeCity.Win.Editors.Fields.DateLiteralDisplayField = New GrapeCity.Win.Editors.Fields.DateLiteralDisplayField
		Dim DateLiteralField1 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField2 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField3 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateLiteralField4 As GrapeCity.Win.Editors.Fields.DateLiteralField = New GrapeCity.Win.Editors.Fields.DateLiteralField
		Dim DateMonthDisplayField1 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
		Dim DateMonthDisplayField2 As GrapeCity.Win.Editors.Fields.DateMonthDisplayField = New GrapeCity.Win.Editors.Fields.DateMonthDisplayField
		Dim DateMonthField1 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
		Dim DateMonthField2 As GrapeCity.Win.Editors.Fields.DateMonthField = New GrapeCity.Win.Editors.Fields.DateMonthField
		Dim DateYearDisplayField1 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
		Dim DateYearDisplayField2 As GrapeCity.Win.Editors.Fields.DateYearDisplayField = New GrapeCity.Win.Editors.Fields.DateYearDisplayField
		Dim DateYearField1 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField
		Dim DateYearField2 As GrapeCity.Win.Editors.Fields.DateYearField = New GrapeCity.Win.Editors.Fields.DateYearField

		'画面スクロール表示処理
		'**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

		'----- 基本情報 -----

		'共通指定
		optCstCo(0).Enabled = True '個人
		optCstCo(1).Enabled = True '法人
		txtCstID.Text = vbNullString 'お客様コード初期化
		txtRegDate.Text = Format6(Today, "yyyy/mm/dd") '登録年月日をシステム日付
		For Index = 0 To 3 'フリガナ、お客様名
			txtCststd(Index).Text = vbNullString
		Next

		If Clear_kbn = 1 Then 'クリア区分がＡＬＬの場合
			optCstCo(0).Value = True
		End If

		billchg_Flg = False

		'/////追加 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_S /////
		'請求書発行の初期値を設定する
		KJ01_getBillDefault()
		chkBill(0).Value = Billchk_flg
		chkBill(1).Value = Billchk_flg
		'/////追加 2004/01/06 江崎 Ver3.00 調整項目NoC25 対応_E /////

		'************************************************************************
		'コンボボックスの設定
		'************************************************************************
		If KJ01_SetComboBox(Cst_kbn) = False Then
			Return FAILURE
		End If

		cboBillDay(0).SelectedIndex = 0
		cboBillDay(1).SelectedIndex = 0

		'クリア区分がＡＬＬまたは、個人法人区分が個人の場合
		If Clear_kbn = 1 Or optCstCo(0).Value = True Then
			'----- 個人情報 -----
			Cst_kbn = 0	'個人指定
			optSdCD(2).Value = True	'性別（不明）
			optMrgType(2).Value = True '結婚区分（不明）
			optCstType1(0).Value = True	'見込区分（見込）
			chkDM1.Value = 1 'ＤＭ（オン）
			'/////修正 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
			imBirthday.Value = Nothing '生年月日
			'/////修正 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
			'imBirthday.DisplayFormat = "ggg ee年mm月dd日"
			'imBirthday.Format = "ggg ee年mm月dd日"
			'imBirthday.Calendar.TitleFormat = "ggg ee 年 mm 月"
			DateEraYearDisplayField1.ShowLeadingZero = True
			DateLiteralDisplayField1.Text = "年"
			DateMonthDisplayField2.ShowLeadingZero = True
			DateLiteralDisplayField2.Text = "月"
			DateDayDisplayField2.ShowLeadingZero = True
			DateLiteralDisplayField3.Text = "日"
			Me.imBirthday.DisplayFields.Clear()
			Me.imBirthday.DisplayFields.AddRange(New GrapeCity.Win.Editors.Fields.DateDisplayField() {DateEraDisplayField1, DateLiteralDisplayField4, DateEraYearDisplayField1, DateLiteralDisplayField1, DateMonthDisplayField2, DateLiteralDisplayField2, DateDayDisplayField2, DateLiteralDisplayField3})
			Me.imBirthday.DropDownCalendar.HeaderFormat = "ggg e年 M月"
			Me.imBirthday.DropDownCalendar.UseHeaderFormat = True
			DateLiteralField2.Text = "年"
			DateLiteralField3.Text = "月"
			DateLiteralField4.Text = "日"
			Me.imBirthday.Fields.Clear()
			Me.imBirthday.Fields.AddRange(New GrapeCity.Win.Editors.Fields.DateField() {DateEraField1, DateLiteralField1, DateEraYearField1, DateLiteralField2, DateMonthField2, DateLiteralField3, DateDayField2, DateLiteralField4})
            Label1(21).Caption = "（1：明、2：大、3：昭、4：平、5：令）"
			txtAge.Text = vbNullString '年齢
			txtPsnZip.Text = vbNullString '郵便番号
			picPicture.Picture = LoadPicture6()	'写真
			picPicture.Tag = ""
			cmdDelpicture.Enabled = False
			chkBill(0).Enabled = True
			cboBillDay(0).Enabled = True
			For Index = 0 To 10	'個人情報のテキスト群
				txtCstPsn(Index).Text = vbNullString
			Next
			txtMemo1.Text = vbNullString 'メモ

			For Index = 1 To 5 '個人会員フレキシブルグリッド初期化
                grdPsnMbr.TextMatrix(1, Index) = vbNullString
                grdPsnMbr.TextMatrix(2, Index) = vbNullString
                grdPsnMbr.TextMatrix(3, Index) = vbNullString
                grdPsnMbr.TextMatrix(4, Index) = vbNullString
                grdPsnMbr.TextMatrix(5, Index) = vbNullString
			Next

			'************************************************************************
			'会員フレキシブルグリッド書式設定
			'************************************************************************
			Call KJ01_setPsnCombr(SelPsn) '個人会員書式設定

			'************************************************************************
			'フレキシブルグリッド使用コンボ設定
			'************************************************************************
			If KJ01_setGrdCombo() = False Then
				Return FAILURE
			End If

			'************************************************************************
			'コンボボックスの設定
			'************************************************************************
			If KJ01_SetComboBox(Cst_kbn) = False Then
				Return FAILURE
			End If

		End If

		'クリア区分がＡＬＬまたは、個人法人区分が法人の場合
		If Clear_kbn = 1 Or optCstCo(1).Value = True Then
			'----- 法人情報 -----
			Cst_kbn = 1	'法人指定
			txtCoZip.Text = vbNullString	'郵便番号
			txtCoMemo.Text = vbNullString 'メモ
			optCstType2(0).Value = True	'見込区分（見込）
			chkDM2.Value = 1 'ＤＭ（オン）
			chkBill(1).Enabled = True
			cboBillDay(1).Enabled = True
			For Index = 0 To 4 '法人情報のテキスト群
				txtCstCo(Index).Text = vbNullString
			Next
			For Index = 1 To 3 '法人担当者フレキシブルグリッド初期化
                grdCoPic.TextMatrix(1, Index) = vbNullString
                grdCoPic.TextMatrix(2, Index) = vbNullString
                grdCoPic.TextMatrix(3, Index) = vbNullString
                grdCoPic.TextMatrix(4, Index) = vbNullString
                grdCoPic.TextMatrix(5, Index) = vbNullString
                grdCoPic.TextMatrix(6, Index) = vbNullString
			Next
			For Index = 1 To 5 '法人会員フレキシブルグリッド初期化
                grdCoMbr.TextMatrix(1, Index) = vbNullString
                grdCoMbr.TextMatrix(2, Index) = vbNullString
                grdCoMbr.TextMatrix(3, Index) = vbNullString
                grdCoMbr.TextMatrix(4, Index) = vbNullString
                grdCoMbr.TextMatrix(5, Index) = vbNullString
			Next

			'************************************************************************
			'会員・担当者フレキシブルグリッド書式設定
			'************************************************************************
			Call KJ01_setPsnCombr(SelCo) '法人会員書式設定
			Call KJ01_setCoPic() '担当者書式設定

			'************************************************************************
			'フレキシブルグリッド使用コンボ設定
			'************************************************************************
			If KJ01_setGrdCombo() = False Then
				Return FAILURE
			End If

			'************************************************************************
			'コンボボックスの設定
			'************************************************************************
			If KJ01_SetComboBox(Cst_kbn) = False Then
				Return FAILURE
			End If

		End If

		'ＤＢグリッド用レコードセットクリア
		Call Grid_Recordset_Close()

		'画像ファイルの初期化
		If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> "" Then
			Kill((mWk_Path & "\TempCst"))
		End If

		'作業用データベースクリア
		TableNm = Array6("ttb_cststd", "htb_cnthst", "htb_gdshst", "ttb_gdsinf")
		' MODIFIED tada
		For i = 0 To UBound6(TableNm)
			strSQL = "DELETE FROM " & TableNm(i)
			objConTmp.Execute(strSQL)
			If Err.Number <> 0 Then
				Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "KJ01_setDataClear", Err.Number, "作業用テーブル初期化異常:" & TableNm(i))
				Return CShort(False)
			End If
		Next

		'************************************************************************
		''各グリッド設定
		'************************************************************************
		cst_cd = ""	'空データ作成
		ret = initGridRst(cst_cd)
		If ret = FAILURE Then
			Return FAILURE
		End If

		'************************************************************************
		'グリット属性及びグリッド見出し部設定
		'************************************************************************
		Call setGridAttr()

		cmdDelete.Enabled = False

		'保有車一覧の車両情報詳細ボタンを非活性にする
		cmdCarUpdate.Enabled = False
		'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
		'保有車一覧の車両情報削除ボタンを非活性にする
		cmdCarDelete.Enabled = False
		'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		'接触履歴（お客様）の削除ボタンを非活性にする
		cmdCstDel.Enabled = False
		'接触履歴（車両）の削除ボタンを非活性にする
		cmdCarDel.Enabled = False
		'家族・グループの削除ボタン、選択ボタンを非活性にする
		cmdFmyDel.Enabled = False
		cmdFmySel.Enabled = False
		'表示範囲年月日のクリア
		imDate(8).Text = ""
		imDate(9).Text = ""
		imDate(10).Text = ""
		imDate(11).Text = ""

		'アクションボタン（クリア）設定
		Call ZZ00_com.com_initSSCommand(cmdClear, 3000, "入力内容をクリアします。")

		For Index = 1 To 5
			L_MbrGP(Index) = 0
			L_MbrCD(Index) = 0
		Next

		Return SUCCESS

	End Function

	'----------------------------------------------------------
	' 概要          新規登録以外の初期データ設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               CstCD   :   お客様コード
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/23
	' 　　          STEP2対応：2001/10/15　（請求書締め日、請求書発行フラグ追加）
	'----------------------------------------------------------
	Public Function KJ01_setCstData(ByRef cstcd As String) As Boolean

		Dim S_SQL As String = "" 'SQL文
		Dim strPic_Nm As String = "" '担当者名L
		Dim intRtn As Short	'リターンコード
		Dim i As Short
		Dim Cnt As Short

		On Error Resume Next
		Err.Clear()

		'----- お客様基本情報 -----
		S_SQL = "SELECT TTB_CSTSTD.cst_cd," & "MTB_PICNM.pic_nm," & "TTB_CSTSTD.pic_cd," & "TTB_CSTSTD.cst_fstname1," & "TTB_CSTSTD.cst_lstname1," & "TTB_CSTSTD.cst_fstname2," & "TTB_CSTSTD.cst_lstname2," & "TTB_CSTSTD.csttype_cd," & "TTB_CSTSTD.cstpsnco_cd," & "TTB_CSTSTD.cst_zip," & "TTB_CSTSTD.cst_addr1," & "TTB_CSTSTD.cst_addr2," & "TTB_CSTSTD.cst_addr3," & "TTB_CSTSTD.cst_tel," & "TTB_CSTSTD.cst_URL," & "TTB_CSTSTD.cst_date," & "TTB_CSTSTD.cst_memo," & "TTB_CSTSTD.cst_dm," & "TTB_CSTSTD.cst_groupcd," & "TTB_CSTSTD.cst_billday," & "TTB_CSTSTD.cst_billday_chg," & "TTB_CSTSTD.cst_billflg," & "TTB_CSTSTD.last_update " & "FROM (TTB_CSTSTD LEFT JOIN MTB_PICNM " & "ON TTB_CSTSTD.pic_cd  = MTB_PICNM.pic_cd) "
		S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "

		'Recordset呼び出し
		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)

		'ＤＢエラーチェック
		If intRtn = 1 Then
			cstcd = ""
			Exit Function
		ElseIf intRtn <> 0 Then
			Return False
		End If

		optCstCo(0).Enabled = True '個人オプションボタン活性
		optCstCo(1).Enabled = True '法人オプションボタン活性

		'担当者コード
		mPic_CD = objRec.Fields("pic_cd").Value
		'担当者名
		strPic_Nm = IIf(CShort(IsNull6(objRec.Fields("pic_nm").Value)), vbNullString, objRec.Fields("pic_nm").Value)
		'お客様姓
		txtCststd(1).Text = IIf(CShort(IsNull6(objRec.Fields("cst_fstname1").Value)), vbNullString, objRec.Fields("cst_fstname1").Value)
		'お客様名
		txtCststd(3).Text = IIf(CShort(IsNull6(objRec.Fields("cst_lstname1").Value)), vbNullString, objRec.Fields("cst_lstname1").Value)
		'お客様姓フリガナ
		txtCststd(0).Text = IIf(CShort(IsNull6(objRec.Fields("cst_fstname2").Value)), vbNullString, objRec.Fields("cst_fstname2").Value)
		'お客様名フリガナ
		txtCststd(2).Text = IIf(CShort(IsNull6(objRec.Fields("cst_lstname2").Value)), vbNullString, objRec.Fields("cst_lstname2").Value)
		'お客様登録年月日
		txtRegDate.Value = objRec.Fields("cst_date").Value
		'家族グループコード'
		S_GroupcdT = IIf(CShort(IsNull6(objRec.Fields("cst_groupcd").Value)), vbNullString, objRec.Fields("cst_groupcd").Value)
		D_NewDate = objRec.Fields("last_update").Value '最終更新日時
		mdtBeforeDate = D_NewDate

		'個人法人区分コード
		If objRec.Fields("cstpsnco_cd").Value = 0 Then
			'個人の時
			S_CstCo = 0
			optCstCo(0).Value = True '個人オプションボタン活性
            'modified yukuta start
            'optCstCo(1).Enabled = False '法人オプションボタン非活性
            'modified yukuta end
            '住所１
			txtCstPsn(0).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr1").Value)), vbNullString, objRec.Fields("cst_addr1").Value)
			'住所２
			txtCstPsn(1).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr2").Value)), vbNullString, objRec.Fields("cst_addr2").Value)
			'住所３
			txtCstPsn(2).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr3").Value)), vbNullString, objRec.Fields("cst_addr3").Value)
			'郵便番号
			txtPsnZip.Value = IIf(CShort(IsNull6(objRec.Fields("cst_zip").Value)), vbNullString, objRec.Fields("cst_zip").Value)
			'電話番号
			txtCstPsn(3).Text = IIf(CShort(IsNull6(objRec.Fields("cst_tel").Value)), vbNullString, objRec.Fields("cst_tel").Value)
			'ホームページアドレス
			txtCstPsn(7).Text = IIf(CShort(IsNull6(objRec.Fields("cst_URL").Value)), vbNullString, objRec.Fields("cst_URL").Value)
			'ＤＭ発行
			chkDM1.Value = CInt(IIf(CShort(objRec.Fields("cst_dm").Value = 0), 0, 1))
			'既納見込客区分
			'見込客
			If objRec.Fields("csttype_cd").Value = "0" Then
				optCstType1(0).Value = True
			Else '既納客
				optCstType1(1).Value = True
			End If
			'請求書発行不要
			If objRec.Fields("cst_billflg").Value = 0 Then
				chkBill(0).Value = 0
				cboBillDay(0).SelectedIndex = -1
				cboBillDay(0).Enabled = False
			Else '請求書発行要
				chkBill(0).Value = 1
				cboBillDay(0).Enabled = True
				For Cnt = 0 To 29
					If cboBillDay(0).tag(Cnt) = CInt(objRec.Fields("cst_billday").Value) Then
							cboBillDay(0).SelectedIndex = Cnt
					End If
				Next
			End If
			'請求書締切日変更日
			'NULLの場合は請求書締切日変更可能
			'###---2002/07/11修正_S---###
			'###---2002/07/11修正_E---###

			'テキストメモ
			txtMemo1.Text = IIf(CShort(IsNull6(objRec.Fields("cst_memo").Value)), vbNullString, objRec.Fields("cst_memo").Value)
			Call Recordset_Close()

            'modified yukuta start
            ''----- お客様個人情報設定 -----
            'If KJ01_setPsnData(cstcd) = FAILURE Then
            '	Return False
            'End If
            'modified yukuta end

		Else '法人の時
			S_CstCo = 1
			optCstCo(1).Value = True '法人オプションボタン活性
            'modified yukuta start
            'optCstCo(0).Enabled = False	'個人オプションボタン非活性
            'modified yukuta end
			'郵便番号
			txtCoZip.Value = IIf(CShort(IsNull6(objRec.Fields("cst_zip").Value)), vbNullString, objRec.Fields("cst_zip").Value)
			'住所１
            txtCstCo(0).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr1").Value)), vbNullString, objRec.Fields("cst_addr1").Value)
			'住所２
			txtCstCo(1).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr2").Value)), vbNullString, objRec.Fields("cst_addr2").Value)
			'住所３
			txtCstCo(2).Text = IIf(CShort(IsNull6(objRec.Fields("cst_addr3").Value)), vbNullString, objRec.Fields("cst_addr3").Value)
			'電話番号
			txtCstCo(3).Text = IIf(CShort(IsNull6(objRec.Fields("cst_tel").Value)), vbNullString, objRec.Fields("cst_tel").Value)
			'ホームページアドレス
			txtCstCo(4).Text = IIf(CShort(IsNull6(objRec.Fields("cst_URL").Value)), vbNullString, objRec.Fields("cst_URL").Value)
			'ＤＭ発行
			chkDM2.Value = CInt(IIf(CShort(objRec.Fields("cst_dm").Value = 0), 0, 1))
			'既納見込客区分
			'見込客
			If objRec.Fields("csttype_cd").Value = "0" Then
				optCstType2(0).Value = True
			Else '既納客
				optCstType2(1).Value = True
			End If
			'請求書発行不要
			If objRec.Fields("cst_billflg").Value = 0 Then
				chkBill(1).Value = 0
				cboBillDay(1).SelectedIndex = -1
				cboBillDay(1).Enabled = False
			Else '請求書発行要
				chkBill(1).Value = 1
				cboBillDay(1).Enabled = True
				For Cnt = 0 To 29
					If cboBillDay(1).tag(Cnt) = CInt(objRec.Fields("cst_billday").Value) Then
						cboBillDay(1).SelectedIndex = Cnt
					End If
				Next
			End If
			'請求書締切日変更日
			'NULLの場合は請求書締切日変更可能
			'###---2002/07/11修正_S---###
			'###---2002/07/11修正_E---###

			'テキストメモ
			txtCoMemo.Text = IIf(CShort(IsNull6(objRec.Fields("cst_memo").Value)), vbNullString, objRec.Fields("cst_memo").Value)

			Call Recordset_Close()

            'modified yukuta start
            '         '----- お客様法人情報設定 -----
            'If KJ01_setCoData(cstcd) = FAILURE Then
            '	Return False
            'End If
            'modified yukuta end

		End If

        'modified yukuta start
        '個人法人切り替え可能にするため
        '個人法人に関わらず保持データは全て取得＆表示する
        '----- お客様個人情報設定 -----
        If KJ01_setPsnData(cstcd) = FAILURE Then
            Return False
        End If
        '----- お客様法人情報設定 -----
        If KJ01_setCoData(cstcd) = FAILURE Then
            Return False
        End If
        'modified yukuta end

        '対象データの担当者を設定する
	' MODIFIED esaki start
		For i = 0 To Me.cboPicnm.Items.Count - 1
			If Me.cboPicnm.Tag(i) = mPic_CD Then
				cboPicnm.SelectedIndex = i
			End If
		Next
	' MODIFIED esaki end

		'----- お客様会員情報設定 -----
		If KJ01_setMbrData(cstcd) = FAILURE Then
			Return False
		End If

		Return True

	End Function

	'----------------------------------------------------------
	' 概要          お客様個人情報設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               CstCD   :   お客様コード
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/23
	'----------------------------------------------------------
	Public Function KJ01_setPsnData(ByRef cstcd As String) As Short

		Dim S_SQL As String = "" 'SQL文
		Dim intRtn As Short	'リターンコード

		On Error Resume Next
		Err.Clear()

		'----- お客様個人情報 -----
        S_SQL = "SELECT "
        S_SQL &= "TTB_CSTSTD.cstpsnco_cd,"
		S_SQL &= "TTB_CSTPSN.cst_sdcd,"
		S_SQL &= "TTB_CSTPSN.cst_birthday,"
		S_SQL &= "TTB_CSTPSN.cst_wrk,"
		S_SQL &= "TTB_CSTPSN.cst_conm,"
		S_SQL &= "TTB_CSTPSN.cst_cotel,"
		S_SQL &= "TTB_CSTPSN.cst_mobile,"
		S_SQL &= "TTB_CSTPSN.cst_email1,"
		S_SQL &= "TTB_CSTPSN.cst_email2,"
		S_SQL &= "TTB_CSTPSN.cst_cnttype,"
		S_SQL &= "MTB_LCSTYPE.lcstype,"
		S_SQL &= "MTB_LCSTYPE.lcstype_cd,"
		S_SQL &= "TTB_CSTPSN.cst_mrgtypecd,"
		S_SQL &= "TTB_CSTPSN.cst_hob,"
		S_SQL &= "TTB_CSTPSN.cst_pict,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psncd1,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psn1,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psncd2,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psn2,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psncd3,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psn3,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psncd3,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psn3,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psncd4,"
		S_SQL &= "TTB_CSTPSN.opthedcont_psn4 "
		S_SQL &= "FROM  TTB_CSTSTD,TTB_CSTPSN,MTB_LCSTYPE "
		S_SQL &= "WHERE TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd "
		S_SQL = S_SQL & "AND   TTB_CSTSTD.cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "
		S_SQL = S_SQL & "AND   TTB_CSTPSN.cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "
		S_SQL &= "AND  (TTB_CSTPSN.cst_lcstypecd = MTB_LCSTYPE.lcstype_cd "
		S_SQL &= "OR   TTB_CSTPSN.cst_lcstypecd Is null) "

		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)
		'ＤＢエラーチェック

		If intRtn = 2 Or intRtn = 3 Then
			Return FAILURE
		End If
		If intRtn = 0 Then 'お客様個人情報読込み正常時

			'性別
			Select Case objRec.Fields("cst_sdcd").Value

				'男性
				Case "1"
					optSdCD(0).Value = True

					'女性
				Case "2"
					optSdCD(1).Value = True

					'不明
				Case Else
					optSdCD(2).Value = True

			End Select

			'結婚区分
			Select Case objRec.Fields("cst_mrgtypecd").Value

				'未婚
				Case "1"
					optMrgType(1).Value = True

					'結婚
				Case "2"
					optMrgType(0).Value = True

					'不明
				Case Else
					optMrgType(2).Value = True

			End Select

			mCst_Lcstypecd = IIf(CShort(objRec.RecordCount = 1), objRec.Fields("lcstype_cd").Value, 0) '免許種別コード

			imBirthday.Value = objRec.Fields("cst_birthday").Value '生年月日□
			If imBirthday.Value Is Nothing Then	'年齢
				txtAge.Text = vbNullString
			Else
				txtAge.Text = Set_Age(ByVal6(imBirthday.Value))
			End If

			txtCstPsn(4).Text = IIf(CShort(IsNull6(objRec.Fields("cst_mobile").Value)), vbNullString, objRec.Fields("cst_mobile").Value) '携帯電話番号
			txtCstPsn(5).Text = IIf(CShort(IsNull6(objRec.Fields("cst_email1").Value)), vbNullString, objRec.Fields("cst_email1").Value) 'Ｅメールアドレス１
			txtCstPsn(6).Text = IIf(CShort(IsNull6(objRec.Fields("cst_email2").Value)), vbNullString, objRec.Fields("cst_email2").Value) 'Ｅメールアドレス２
			txtCstPsn(8).Text = IIf(CShort(IsNull6(objRec.Fields("cst_conm").Value)), vbNullString, objRec.Fields("cst_conm").Value) '会社名
			cboCstPsn(0).Text = IIf(CShort(IsNull6(objRec.Fields("cst_wrk").Value)), vbNullString, objRec.Fields("cst_wrk").Value) '職業
			txtCstPsn(9).Text = IIf(CShort(IsNull6(objRec.Fields("cst_cotel").Value)), vbNullString, objRec.Fields("cst_cotel").Value) '勤務先電話番号
			'        cboCstPsn(1).Text = IIf(IsNull(objRec("lcstype")), vbNullString, objRec("lcstype"))           '免許種別
			If IsNull6(objRec.Fields("lcstype").Value) = True Then
				cboCstPsnL.Text = vbNullString
			Else
				cboCstPsnL.Text = objRec.Fields("lcstype").Value
			End If
			cboCstPsn(2).Text = IIf(CShort(IsNull6(objRec.Fields("cst_hob").Value)), vbNullString, objRec.Fields("cst_hob").Value) '趣味
			txtCstPsn(10).Text = IIf(CShort(IsNull6(objRec.Fields("cst_cnttype").Value)), vbNullString, objRec.Fields("cst_cnttype").Value)	'連絡先区分
			cboCstPsn(3).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_psn1").Value)), vbNullString, objRec.Fields("opthedcont_psn1").Value) 'その他１内容
			cboCstPsn(4).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_psn2").Value)), vbNullString, objRec.Fields("opthedcont_psn2").Value) 'その他２内容
			cboCstPsn(5).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_psn3").Value)), vbNullString, objRec.Fields("opthedcont_psn3").Value) 'その他３内容
			cboCstPsn(6).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_psn4").Value)), vbNullString, objRec.Fields("opthedcont_psn4").Value) 'その他４内容
			'写真貼付け

			'画像ファイルの存在チェック
			If Dir6(mImagePath & "\" & objRec.Fields("cst_pict").Value) <> vbNullString And Not IsNull6(objRec.Fields("cst_pict").Value) Then

				'イメージコントロールのﾌﾟﾛﾊﾟﾃｨのstrechをtrueにして画像をロードする
				picPicture.Stretch = True '写真

				'画像ファイルをTEMPにコピー
				'TEMPフォルダの存在チェック（ない場合は作成する）
				If Dir6(mWk_Path, FileAttribute.Directory) = vbNullString Then
					MkDir((mWk_Path))
				End If

				'ファイルのコピー
				FileCopy(mImagePath & "\" & objRec.Fields("cst_pict").Value, mWk_Path & "\TempCst")

				'画像の表示
				picPicture.Picture = LoadPicture6(mWk_Path & "\TempCst")
				picPicture.Tag = mImagePath & "\" & objRec.Fields("cst_pict").Value

				cmdDelpicture.Enabled = True

			End If

        Else 'お客様個人情報データがない場合
            'modified yukuta start
            '個人区分にも関わらず個人データがない場合
            If objRec.Fields("cstpsnco_cd").Value = 0 Then
                optSdCD(2).Value = True '性別(不明）
                optMrgType(2).Value = True '結婚区分（不明）
            End If
            'modified yukuta end
        End If

        Call Recordset_Close()

        Return SUCCESS

    End Function

	'----------------------------------------------------------
	' 概要          お客様法人情報設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               CstCD   :   お客様コード
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/23
	'----------------------------------------------------------
	Public Function KJ01_setCoData(ByRef cstcd As String) As Short

		Dim S_SQL As String = "" 'SQL文
		Dim intRtn As Short	'リターンコード

		On Error Resume Next
		Err.Clear()

		'----- お客様法人情報 -----
		S_SQL = "SELECT " & "cst_pic1_secnm, " & "cst_pic1_nm, " & "cst_pic1_tel1, " & "cst_pic1_tel2, " & "cst_pic1_email, " & "cst_pic1_memo, "
		S_SQL = S_SQL & "cst_pic2_secnm, " & "cst_pic2_nm, " & "cst_pic2_tel1, " & "cst_pic2_tel2, " & "cst_pic2_email, " & "cst_pic2_memo, "
		S_SQL = S_SQL & "cst_pic3_secnm, " & "cst_pic3_nm, " & "cst_pic3_tel1, " & "cst_pic3_tel2, " & "cst_pic3_email, " & "cst_pic3_memo, "
		S_SQL = S_SQL & "opthedcont_cocd1, " & "opthedcont_co1, " & "opthedcont_cocd2, " & "opthedcont_co2, " & "opthedcont_cocd3, " & "opthedcont_co3, " & "opthedcont_cocd4, " & "opthedcont_co4 "
		S_SQL &= "FROM TTB_CSTCO "
		S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "

		'レコードセットし
		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)

		'ＤＢエラーチェック
		If intRtn = 2 Or intRtn = 3 Then
			Return FAILURE
		End If

		If intRtn = 0 Then 'お客様法人情報読込み正常時

			cboCstCo(0).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_co1").Value)), vbNullString, objRec.Fields("opthedcont_co1").Value)
			cboCstCo(1).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_co2").Value)), vbNullString, objRec.Fields("opthedcont_co2").Value)
			cboCstCo(2).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_co3").Value)), vbNullString, objRec.Fields("opthedcont_co3").Value)
			cboCstCo(3).Text = IIf(CShort(IsNull6(objRec.Fields("opthedcont_co4").Value)), vbNullString, objRec.Fields("opthedcont_co4").Value)
			With grdCoPic
				.TextMatrix(1, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_secnm").Value)), vbNullString, objRec.Fields("cst_pic1_secnm").Value)
				.TextMatrix(2, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_nm").Value)), vbNullString, objRec.Fields("cst_pic1_nm").Value)
				.TextMatrix(3, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_tel1").Value)), vbNullString, objRec.Fields("cst_pic1_tel1").Value)
				.TextMatrix(4, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_tel2").Value)), vbNullString, objRec.Fields("cst_pic1_tel2").Value)
				.TextMatrix(5, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_email").Value)), vbNullString, objRec.Fields("cst_pic1_email").Value)
				.TextMatrix(6, 1) = IIf(CShort(IsNull6(objRec.Fields("cst_pic1_memo").Value)), vbNullString, objRec.Fields("cst_pic1_memo").Value)
				.TextMatrix(1, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_secnm").Value)), vbNullString, objRec.Fields("cst_pic2_secnm").Value)
				.TextMatrix(2, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_nm").Value)), vbNullString, objRec.Fields("cst_pic2_nm").Value)
				.TextMatrix(3, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_tel1").Value)), vbNullString, objRec.Fields("cst_pic2_tel1").Value)
				.TextMatrix(4, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_tel2").Value)), vbNullString, objRec.Fields("cst_pic2_tel2").Value)
				.TextMatrix(5, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_email").Value)), vbNullString, objRec.Fields("cst_pic2_email").Value)
				.TextMatrix(6, 2) = IIf(CShort(IsNull6(objRec.Fields("cst_pic2_memo").Value)), vbNullString, objRec.Fields("cst_pic2_memo").Value)
				.TextMatrix(1, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_secnm").Value)), vbNullString, objRec.Fields("cst_pic3_secnm").Value)
				.TextMatrix(2, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_nm").Value)), vbNullString, objRec.Fields("cst_pic3_nm").Value)
				.TextMatrix(3, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_tel1").Value)), vbNullString, objRec.Fields("cst_pic3_tel1").Value)
				.TextMatrix(4, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_tel2").Value)), vbNullString, objRec.Fields("cst_pic3_tel2").Value)
				.TextMatrix(5, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_email").Value)), vbNullString, objRec.Fields("cst_pic3_email").Value)
				.TextMatrix(6, 3) = IIf(CShort(IsNull6(objRec.Fields("cst_pic3_memo").Value)), vbNullString, objRec.Fields("cst_pic3_memo").Value)

			End With

			Call Recordset_Close()

			Call MoveFirstCell(grdCoPic)

		End If
		Return SUCCESS

	End Function

	'----------------------------------------------------------
	' 概要          お客様会員情報設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               CstCD   :   お客様コード
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Public Function KJ01_setMbrData(ByRef cstcd As String) As Short

        Dim vsfGrid As OvrFlxGrd    'フレキシブルグリット
        Dim S_SQL As String = "" 'SQL文
        Dim intRtn As Short 'リターンコード
        Dim I_Cnt As Short 'インデックス番号
        Dim objRecMbrData As ADODB.Recordset 'ＡＤＯレコードセット

        On Error Resume Next
        Err.Clear()

        vsfGrid = IIf(CShort(S_CstCo = 0), grdPsnMbr, grdCoMbr)

        '----- お客様法人情報 -----
        S_SQL = "SELECT "
        S_SQL &= "TTB_CSTMBR.cst_cd, "
        S_SQL &= "TTB_CSTMBR.cst_mbrcrdno, "
        S_SQL &= "TTB_CSTMBR.cst_mbrrgtdate, "
        S_SQL &= "TTB_CSTMBR.cst_mbrlmt, "
        S_SQL &= "TTB_CSTMBR.cst_mbrgroupcd, "
        S_SQL &= "TTB_CSTMBR.cst_mbrtypecd, "
        S_SQL &= "TTB_CSTMBR.dsp_num,"
        S_SQL &= "MTB_MBRKND.mbrknd_nm, "
        S_SQL &= "MTB_MBRTYPE.mbrtype_nm "
        S_SQL &= "FROM (TTB_CSTMBR LEFT JOIN MTB_MBRKND "
        S_SQL &= "ON TTB_CSTMBR.cst_mbrgroupcd = MTB_MBRKND.mbrknd_cd) "
        S_SQL &= "LEFT JOIN MTB_MBRTYPE "
        S_SQL &= "ON (TTB_CSTMBR.cst_mbrtypecd = MTB_MBRTYPE.mbrtype_cd) "
        S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "

        'Recordset呼び出し◆
        intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRecMbrData)
        'ＤＢエラーチェック
        If intRtn = 2 Or intRtn = 3 Then
            objRecMbrData = Nothing
            vsfGrid = Nothing
            Return FAILURE
        End If
        If intRtn = 0 Then
            I_Cnt = 1
            objRecMbrData.MoveFirst()
            Do While Not objRecMbrData.EOF

                With vsfGrid
                    .TextMatrix(1, Integer.Parse(objRecMbrData.Fields("dsp_num").Value)) = IIf(CShort(IsNull6(objRecMbrData.Fields("mbrknd_nm").Value)), vbNullString, objRecMbrData.Fields("mbrknd_nm").Value)
                    .TextMatrix(2, Integer.Parse(objRecMbrData.Fields("dsp_num").Value)) = IIf(CShort(IsNull6(objRecMbrData.Fields("mbrtype_nm").Value)), vbNullString, objRecMbrData.Fields("mbrtype_nm").Value)
                    .TextMatrix(3, Integer.Parse(objRecMbrData.Fields("dsp_num").Value)) = IIf(CShort(IsNull6(objRecMbrData.Fields("cst_mbrcrdno").Value)), vbNullString, objRecMbrData.Fields("cst_mbrcrdno").Value)
                    .TextMatrix(4, Integer.Parse(objRecMbrData.Fields("dsp_num").Value)) = IIf(CShort(IsNull6(objRecMbrData.Fields("cst_mbrrgtdate").Value)), vbNullString, Format6(objRecMbrData.Fields("cst_mbrrgtdate").Value, "yyyy/mm/dd"))
                    .TextMatrix(5, Integer.Parse(objRecMbrData.Fields("dsp_num").Value)) = IIf(CShort(IsNull6(objRecMbrData.Fields("cst_mbrlmt").Value)), vbNullString, Format6(objRecMbrData.Fields("cst_mbrlmt").Value, "yyyy/mm/dd"))
                End With
                L_MbrGP(objRecMbrData.Fields("dsp_num").Value) = IIf(CShort(IsNull6(objRecMbrData.Fields("cst_mbrgroupcd").Value)), 0, objRecMbrData.Fields("cst_mbrgroupcd").Value)
                L_MbrCD(objRecMbrData.Fields("dsp_num").Value) = IIf(CShort(IsNull6(objRecMbrData.Fields("cst_mbrtypecd").Value)), 0, objRecMbrData.Fields("cst_mbrtypecd").Value)
                objRecMbrData.MoveNext()
                I_Cnt += 1
            Loop
            objRecMbrData.Close() : objRecMbrData = Nothing
        End If

        Call MoveFirstCell(grdPsnMbr)
        Call MoveFirstCell(grdCoMbr)

        vsfGrid = Nothing
        Return SUCCESS

    End Function

    '----------------------------------------------------------
    ' 概要          必須項目チェック
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/21
    '----------------------------------------------------------
    Public Function KJ01_chkInputData() As Boolean

        On Error Resume Next
        Err.Clear()

        Dim PushBtn As Short 'ボタン押下時
        Dim i As Object = Nothing
        Dim j As Short

        '担当者必須チェック
        If cboPicnm.Text = "" Then
            Call ZZ00_com.com_showMessage("KJ01E11", Me.hWnd, PushBtn, CurID)
            ' MODIFIED esaki 
            cboPicnm.Focus()
            Return False
        End If

        'フリガナ必須チェック
        If txtCststd(0).Text = vbNullString Then
            Call ZZ00_com.com_showMessage("KJ01E02", Me.hWnd, PushBtn, CurID)
            txtCststd(0).Focus()
            Return False
        End If

        'お客様名（姓）必須チェック
        If txtCststd(1).Text = "" Or txtCststd(1).Text Is Nothing Then
            Call ZZ00_com.com_showMessage("KJ01E01", Me.hWnd, PushBtn, CurID)
            txtCststd(1).Focus()
            Return False
        End If

        If optCstCo(0).Value = True Then
            '住所（県市区郡町村）必須チェック
            If txtCstPsn(0).Text = "" Then
                Call ZZ00_com.com_showMessage("KJ01E03", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstPsn(0).Focus()
                Return False
            End If
            '住所（番地）必須チェック
            If txtCstPsn(1).Text = "" Then
                Call ZZ00_com.com_showMessage("KJ01E04", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstPsn(1).Focus()
                Return False
            End If

            '職業入力文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(0).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E32", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(1)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(0).Focus()
                Return False
            End If

            '趣味入力文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(2).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E33", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(1)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(2).Focus()
                Return False
            End If

            '請求書締め日チェック
            If chkBill(0).Value = 1 Then '請求書発行のチェックボックスがオンの時
                If cboBillDay(0).SelectedIndex = 0 Or cboBillDay(0).SelectedIndex = -1 Then '請求書締め日が空白または未選択の時
                    Call ZZ00_com.com_showMessage("KJ01E43", Me.hWnd, PushBtn, CurID)
                    '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                    picCstpsn.SelectedTab = picCstpsn.TabPages(0)
                    '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    cboBillDay(0).Focus() 'フォーカスを移動する
                    Return False
                End If
            End If

            'その他１文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(3).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "その他１")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(3).Focus()
                Return False
            End If
            'その他２文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(4).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "その他２")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(4).Focus()
                Return False
            End If
            'その他３文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(5).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "その他３")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(5).Focus()
                Return False
            End If
            'その他４文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstPsn(6).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "その他４")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstPsn(6).Focus()
                Return False
            End If

            '電話番号チェック
            If ZZ00_com.com_chkTelNo(txtCstPsn(3).Text) = 2 Then
                Call ZZ00_com.com_showMessage("KJ01E20", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstPsn(3).Focus()
                Return False
            End If

            '携帯電話番号チェック
            If ZZ00_com.com_chkTelNo(txtCstPsn(4).Text) = 2 Then
                Call ZZ00_com.com_showMessage("KJ01E20", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstPsn(4).Focus()
                Return False
            End If

            '勤務先電話番号チェック
            If ZZ00_com.com_chkTelNo(txtCstPsn(9).Text) = 2 Then
                Call ZZ00_com.com_showMessage("KJ01E20", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstpsn.SelectedTab = picCstpsn.TabPages(1)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstPsn(9).Focus()
                Return False
            End If

        Else
            '住所（県市区郡町村）必須チェック
            If txtCstCo(0).Text = "" Then
                Call ZZ00_com.com_showMessage("KJ01E03", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstCo(0).Focus()
                Return False
            End If
            '住所（番地）必須チェック
            If txtCstCo(1).Text = "" Then
                Call ZZ00_com.com_showMessage("KJ01E04", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstCo(1).Focus()
                Return False
            End If

            '電話番号チェック
            If ZZ00_com.com_chkTelNo(txtCstCo(3).Text) = 2 Then
                Call ZZ00_com.com_showMessage("KJ01E20", Me.hWnd, PushBtn, CurID)
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(0)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                txtCstCo(3).Focus()
                Return False
            End If

            '請求書締め日チェック
            If chkBill(1).Value = 1 Then '請求書発行のチェックボックスがオンの時
                If cboBillDay(1).SelectedIndex = 0 Or cboBillDay(1).SelectedIndex = -1 Then '請求書締め日が空白または未選択の時
                    Call ZZ00_com.com_showMessage("KJ01E43", Me.hWnd, PushBtn, CurID)
                    '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                    picCstco.SelectedTab = picCstco.TabPages(0)
                    '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    cboBillDay(1).Focus() 'フォーカスを移動する
                    Return False
                End If
            End If

            'その他１文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstCo(0).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "会員項目名１")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstCo(0).Focus()
                Return False
            End If

            'その他２文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstCo(1).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "会員項目名２")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstCo(1).Focus()
                Return False
            End If

            'その他３文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstCo(2).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "会員項目名３")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstCo(2).Focus()
                Return False
            End If

            'その他４文字数チェック
            If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboCstCo(3).Text) > 30 Then
                Call ZZ00_com.com_showMessage("KJ01E34", Me.hWnd, PushBtn, "会員項目名３")
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                picCstco.SelectedTab = picCstco.TabPages(2)
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboCstCo(3).Focus()
                Return False
            End If

        End If

        For i = 1 To TDBGrid3.Rows - 1
            'フレームナンバーがない場合はメッセージ表示
            If TDBGrid3.TextMatrix(i, 2) = "" Or TDBGrid3.TextMatrix(i, 3) = "" Then
                '///// 2002/07/04 HSY20-0002 故障対応-S /////
                '自動登録（登録区分=1）の時は、機種・タイプの入力チェックを行わない
                If TDBGrid3.TextMatrix(i, 10) <> "1" Then
                    '///// 2002/07/04 HSY20-0002 故障対応-E /////
                    Call ZZ00_com.com_showMessage("KJ01E35", Me.hWnd, PushBtn)
                    For j = 1 To TDBGrid3.Rows
                        If TDBGrid3.TextMatrix(j, 2) = "" Then
                            TDBGrid3.Row = j
                            Exit For
                        End If
                    Next
                    Return False
                    '///// 2002/07/04 HSY20-0002 故障対応-S /////
                End If
                '///// 2002/07/04 HSY20-0002 故障対応-E /////
            End If
        Next

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          削除実行処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/24
    '----------------------------------------------------------
    Private Function KJ01_SetDelete() As Boolean

        On Error Resume Next
        Err.Clear()

        '************************************************************************
        ''変数定義
        '************************************************************************
        Dim S_SQL As String = S_SQL & "SELECT * FROM TTB_CSTSTD " 'ＳＱＬ文
        Dim PushBtn As Short '押下ボタン番号
        Dim intCnt As Short 'カウント
        Dim intRtn As Short 'リターンコード

        KJ01_SetDelete = False
        D_NewDate = Format6(Now, "yyyy/mm/dd hh:mm:ss")

        '************************************************************************
        ''お客様基本テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL &= "WHERE  cst_groupcd = "
        S_SQL &= "( SELECT cst_groupcd  FROM ttb_cststd "
        S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
        S_SQL &= "and del_flg = 0) "

        intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)
        'ＤＢエラーチェック
        If intRtn = 2 Or intRtn = 3 Then

            Call Recordset_Close()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
            Exit Function
        End If

        '************************************************************************
        ''削除該当お客様コードのお客様基本テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL = "UPDATE TTB_CSTSTD SET "
        S_SQL = S_SQL & "del_flg = -1," '削除フラグ
        S_SQL &= "cst_groupcd = NULL," '家族グループコード
        S_SQL = S_SQL & "cst_lstcntdate = '" & D_NewDate & "', " '最終接触履歴
        S_SQL = S_SQL & "last_update = '" & D_NewDate & "', " '最終更新日時
        S_SQL = S_SQL & "cst_update = '" & D_NewDate & "' " '顧客情報更新日時
        S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " " 'お客様コード
        S_SQL &= "AND del_flg = 0 " '削除フラグ

        'ＳＱＬ文実行
        objCon.Execute((S_SQL))

        If Err.Number <> 0 Then
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                Call Recordset_Close()
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                Return False
            End If
        End If

        '削除該当するお客様コードに対しての家族コードが２件あった時
        If objRec.RecordCount = 2 Then

            For intCnt = 0 To 1

                '該当お客様コードと違う家族コードの時
                If objRec.Fields("cst_cd").Value <> txtCstID.Text Then

                    '************************************************************************
                    ''削除該当お客様コードに対しての家族コードのお客様基本テーブルＵｐｄａｔｅ
                    '************************************************************************
                    S_SQL = "UPDATE TTB_CSTSTD SET "
                    S_SQL &= "cst_groupcd = NULL, " '家族グループコード
                    S_SQL = S_SQL & "last_update = '" & D_NewDate & "' " '最終更新日時
                    S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(objRec.Fields("cst_cd").Value, False) & " "

                    'ＳＱＬ文実行
                    objCon.Execute((S_SQL))

                    If Err.Number <> 0 Then
                        If Err.Number = LOCKERR Then
                            Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                            Return False
                        Else
                            'エラーメッセージ表示
                            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                            Return False
                        End If
                    End If

                End If
                objRec.MoveNext()
            Next

        End If

        Call Recordset_Close()

        '************************************************************************
        ''お客様個人テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL = "UPDATE TTB_CSTPSN "
        S_SQL = S_SQL & "SET del_flg = -1 "
        S_SQL = S_SQL & " WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " " 'お客様コード
        S_SQL &= " AND del_flg = 0 " '削除フラグ

        'ＳＱＬ文実行
        objCon.Execute((S_SQL))

        If Err.Number <> 0 Then
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                Return False
            End If
        End If

        '************************************************************************
        ''お客様法人テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL = "UPDATE TTB_CSTCO "
        S_SQL = S_SQL & "SET del_flg = -1 " '削除フラグ
        S_SQL = S_SQL & " WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " " 'お客様コード
        S_SQL &= " AND del_flg = 0 " '削除フラグ

        'ＳＱＬ文実行
        objCon.Execute((S_SQL))

        If Err.Number <> 0 Then
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                Return False
            End If
        End If

        '************************************************************************
        ''お客様会員テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL = "UPDATE TTB_CSTMBR "
        S_SQL = S_SQL & "SET del_flg = -1 " '削除フラグ
        S_SQL = S_SQL & " WHERE cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " " 'お客様コード
        S_SQL &= " AND del_flg = 0 " '削除フラグ

        'ＳＱＬ文実行
        objCon.Execute((S_SQL))

        If Err.Number <> 0 Then
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                Return False
            End If
        End If

        '************************************************************************
        ''接触履歴テーブルＵｐｄａｔｅ
        '************************************************************************
        S_SQL = "UPDATE HTB_CNTHST "
        S_SQL = S_SQL & "SET del_flg = -1," '削除フラグ
        S_SQL = S_SQL & "last_update = '" & D_NewDate & "' " '最終更新日時
        S_SQL = S_SQL & " WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " " 'お客様コード
        S_SQL &= " AND cntrgt_typecd = '0' " '登録区分コード（手動登録）
        S_SQL &= " AND del_flg = 0 " '削除フラグ

        'ＳＱＬ文実行
        objCon.Execute((S_SQL))

        If Err.Number = 0 Then

            '正常終了
            Return True
        Else
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetDelete", CStr(Err.Number))
                Return False
            End If
        End If

    End Function

    '----------------------------------------------------------
    ' 概要          お客様コード採番
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/25
    '----------------------------------------------------------
    Private Function KJ01_getCstID() As Boolean

        Dim S_SQL As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim intRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        'お客様コード採番
        S_SQL = "SELECT cstcd  FROM MTB_MNGNO "

        'レコードセットのオープン
        intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)

        If intRtn = 2 Or intRtn = 3 Then

            'エラーメッセージ表示
            Call Recordset_Close()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_getCstID", CStr(Err.Number))
            Return False
        End If

        '採番後のお客様コードを加算する
        gCstCd = IIf(CShort(intRtn = 1), "00000000001", CStr(Format6(objRec.Fields("cstcd").Value + 1, "00000000000")))
        txtCstID.Text = gCstCd

        S_SQL = "UPDATE MTB_MNGNO SET cstcd = " & ZZ00_com.com_convSQL(Trim(gCstCd), False) & " "
        S_SQL = S_SQL & ",cstcd_date = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "

        'SQLの実行（UPDATE）
        objCon.Execute((S_SQL))
        Call Recordset_Close()

        If Err.Number = 0 Then

            '正常終了
            Return True
        Else
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_getCstID", CStr(Err.Number))
                Return False
            End If

        End If

    End Function

    '----------------------------------------------------------
    ' 概要          オプションキーのコード設定
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        P_CstCo :   0:個人 1:法人
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/25
    '----------------------------------------------------------
    Private Sub KJ01_setOptCD(ByRef P_CstCo As Short)

        On Error Resume Next
        Err.Clear()

        If P_CstCo = SelPsn Then

            '見込既納区分
            S_CstType = IIf(CShort(optCstType1(0).Value), "0", "1")

            'ＤＭ区分
            S_DM = IIf(CShort(chkDM1.Value = "1"), "1", "0")

            '性別区分
            Select Case True

                '男性
                Case optSdCD(0).Value
                    S_Sdcd = "1"

                    '女性
                Case optSdCD(1).Value
                    S_Sdcd = "2"

                    '不明
                Case Else
                    S_Sdcd = "0"

            End Select

            '結婚区分
            Select Case True

                '既婚
                Case optMrgType(0).Value
                    S_Mrgcd = "2"

                    '未婚
                Case optMrgType(1).Value
                    S_Mrgcd = "1"

                    '不明
                Case Else
                    S_Mrgcd = "0"

            End Select

        Else

            '見込既納区分
            S_CstType = IIf(CShort(optCstType2(0).Value), "0", "1")

            'ＤＭ区分
            S_DM = IIf(CShort(chkDM2.Value = "1"), "1", "0")
        End If

    End Sub

    '----------------------------------------------------------
    ' 概要          登録実行処理（新規登録）
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '----------------------------------------------------------
    Private Function KJ01_SetInsert() As Boolean

        On Error Resume Next
        Err.Clear()

        Const I_Ins As Short = 0
        '追加フラグ

        D_NewDate = Format6(Now, "yyyy/mm/dd hh:mm:ss") '更新日時取得

        KJ01_SetInsert = False

        '個人・法人区分選択
        S_CstCo = IIf(CShort(optCstCo(0).Value = True), SelPsn, SelCo)

        '----- お客様採番処理 -----
        If KJ01_getCstID() = False Then
            Call Recordset_Close()
            Exit Function
        End If
        '----- 基本情報追加処理 -----
        If KJ01_SetCststd(I_Ins) = False Then
            Exit Function
        End If

        If S_CstCo = SelPsn Then
            '----- 個人情報より追加処理 -----
            If KJ01_SetCstPsn(I_Ins) = False Then
                Exit Function
            End If
        Else
            '----- 法人情報より追加処理 -----
            If KJ01_SetCstCo(I_Ins) = False Then
                Exit Function
            End If
        End If
        '----- グリッドデータの更新 -----
        If KJ01_SetGridReg() = False Then
            Exit Function
        End If

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          登録実行処理（更新登録）
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '----------------------------------------------------------
    Private Function KJ01_SetUpdate() As Boolean

        On Error Resume Next
        Err.Clear()

        Const I_Up As Short = 1
        '更新フラグ

        KJ01_SetUpdate = False

        '個人・法人区分選択
        S_CstCo = IIf(CShort(optCstCo(0).Value), SelPsn, SelCo)

        '----- 基本情報更新処理 -----
        If KJ01_SetCststd(I_Up) = False Then
            Return False
        End If

        If S_CstCo = SelPsn Then
            '----- 個人情報からの更新処理 -----
            If KJ01_SetCstPsn(I_Up) = False Then
                Return False
            End If
        Else
            '----- 法人情報からの更新処理 -----
            If KJ01_SetCstCo(I_Up) = False Then
                Return False
            End If
        End If
        '----- グリッドデータの更新処理 -----
        If KJ01_SetGridReg() = False Then
            Return False
        End If

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          基本情報登録処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' P_InsUpFlg   I   Integer   0:追加 1:更新
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '               STEP2対応：2001/10/15 (請求書発行フラグ、請求書締め日対応)
    '----------------------------------------------------------
    Private Function KJ01_SetCststd(ByRef P_InsUpFlg As Short) As Boolean

        On Error Resume Next
        Err.Clear()

        Dim S_SQL As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim PsnCoIndx As Short '個人法人別

        If P_InsUpFlg = 0 Then

            '************************************************************************
            ''新規登録の時
            '************************************************************************
            '個人法人区分コードチェック
            If S_CstCo = SelPsn Then

                '個人オプションボタンキーコード設定
                Call KJ01_setOptCD(0)
                PsnCoIndx = 0
            Else
                '法人オプションボタンキーコード設定
                Call KJ01_setOptCD(1)
                PsnCoIndx = 1
            End If

            'お客様基本テーブルＩｎｓｅｒｔ
            S_SQL = "INSERT INTO TTB_CSTSTD "
            S_SQL &= "(cst_cd,csttype_cd,cstpsnco_cd,pic_cd,mngbase_cd,cst_fstname1,cst_lstname1,cst_fstname2,cst_lstname2,"
            S_SQL &= "cst_zip,cst_addr1,cst_addr2,cst_addr3,cst_tel,cst_URL,cst_date,cst_memo,"
            S_SQL &= "cst_dm,cst_groupcd,cst_billday,cst_billflg,cst_lstcntdate,del_flg,last_update,cst_update) "
            S_SQL = S_SQL & "VALUES(" & ZZ00_com.com_convSQL(Trim(gCstCd), False) & ", " 'お客様コード
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(S_CstType) & "," '既納見込客区分コード
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(S_CstCo) & "," '個人法人区分コード
            ' MODIFIED esaki start
            S_SQL = S_SQL & cboPicnm.Tag(cboPicnm.SelectedIndex) & ","  '担当者コード
            S_SQL &= "NULL," '管理拠点コード
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCststd(1).Text), False) & ", " 'お客様性
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCststd(3).Text), False) & ", " 'お客様名
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCststd(0).Text), False) & ", " 'お客様性フリガナ
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCststd(2).Text), False) & ", " 'お客様名フリガナ

            '個人法人区分コードチェック
            If S_CstCo = SelPsn Then

                '********************************************************************
                ''個人の時
                '********************************************************************
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtPsnZip.Value), False) & "," '郵便番号
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(0).Text), False) & "," '住所１
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(1).Text), False) & "," '住所２
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(2).Text), False) & "," '住所３
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(3).Text), False) & "," '電話番号
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(7).Text), False) & "," 'ホームページアドレス
                If txtRegDate.Value Is Nothing Then '◆
                    S_SQL &= "null,"
                Else
                    S_SQL = S_SQL & "'" & Format6(txtRegDate.Value, "yyyy/mm/dd hh:nn:ss") & "',"
                End If
                S_SQL = S_SQL & ZZ00_com.com_convSQL(txtMemo1.Text, False) & "," '文章メモ欄"
            Else
                '********************************************************************
                ''法人の時
                '********************************************************************
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCoZip.Value), False) & ", " '郵便番号
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstCo(0).Text), False) & ", " '住所１
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstCo(1).Text), False) & ", " '住所２
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstCo(2).Text), False) & ", " '住所３
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstCo(3).Text), False) & ", " '電話番号
                S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstCo(4).Text), False) & ", " 'ホームページアドレス
                If txtRegDate.Value Is Nothing Then '◆
                    S_SQL &= "null,"
                Else
                    S_SQL = S_SQL & "'" & Format6(txtRegDate.Value, "yyyy/mm/dd hh:nn:ss") & "',"
                End If
                S_SQL = S_SQL & ZZ00_com.com_convSQL(txtCoMemo.Text) & "," '文章メモ欄
            End If
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(S_DM) & "," 'ＤＭ発行区分コード
            S_SQL &= "Null," '家族グループコード
            If cboBillDay(PsnCoIndx).SelectedIndex = -1 Then
                S_SQL &= "'00'," '請求書締切日
            ElseIf cboBillDay(PsnCoIndx).SelectedIndex = 29 Then
                S_SQL &= "'32'," '請求書締切日
            Else
                S_SQL = S_SQL & "'" & Format6(cboBillDay(PsnCoIndx).SelectedIndex, "00") & "'," '請求書締切日
            End If
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(chkBill(PsnCoIndx).Value) & "," '請求書発行フラグ
            S_SQL = S_SQL & "'" & D_NewDate & "'," '最終接触履歴日時
            S_SQL &= "0," '削除フラグ
            S_SQL = S_SQL & "'" & D_NewDate & "',"
            S_SQL = S_SQL & "'" & D_NewDate & "') "
        Else

            If S_CstCo = SelPsn Then

                '個人オプションボタンキーコード設定
                PsnCoIndx = 0
            Else
                '法人オプションボタンキーコード設定
                PsnCoIndx = 1
            End If
            '************************************************************************
            ''更新処理の時
            '************************************************************************
            S_SQL = "UPDATE TTB_CSTSTD SET "
            ' modified yukuta start
            S_SQL = S_SQL & "cstpsnco_cd = " & ZZ00_com.com_convSQL(S_CstCo) & ", " '個人法人区分コード
            ' modified yukuta end
            ' MODIFIED esaki start
            S_SQL = S_SQL & "pic_cd = " & cboPicnm.Tag(cboPicnm.SelectedIndex) & ", " '担当者コード
            S_SQL = S_SQL & "cst_fstname1 = " & ZZ00_com.com_convSQL(Trim(txtCststd(1).Text), False) & ", " 'お客様性
            S_SQL = S_SQL & "cst_lstname1 = " & ZZ00_com.com_convSQL(Trim(txtCststd(3).Text), False) & ", " 'お客様名
            S_SQL = S_SQL & "cst_fstname2 = " & ZZ00_com.com_convSQL(Trim(txtCststd(0).Text), False) & ", " 'お客様性フリガナ
            S_SQL = S_SQL & "cst_lstname2 = " & ZZ00_com.com_convSQL(Trim(txtCststd(2).Text), False) & ", " 'お客様名フリガナ
            If txtRegDate.Value Is Nothing Then '◆
                S_SQL &= "cst_date = null,"
            Else
                S_SQL = S_SQL & "cst_date = '" & Format6(txtRegDate.Value, "yyyy/mm/dd hh:nn:ss") & "',"
            End If

            '個人法人区分コード
            If S_CstCo = SelPsn Then

                '********************************************************************
                ''個人の時
                '********************************************************************
                Call KJ01_setOptCD(0)
                S_SQL = S_SQL & "cst_zip = " & ZZ00_com.com_convSQL(Trim(txtPsnZip.Value), False) & ", " '郵便番号
                S_SQL = S_SQL & "cst_addr1 = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(0).Text), False) & ", " '住所１
                S_SQL = S_SQL & "cst_addr2 = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(1).Text), False) & ", " '住所２
                S_SQL = S_SQL & "cst_addr3 = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(2).Text), False) & ", " '住所３
                S_SQL = S_SQL & "cst_tel = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(3).Text), False) & ", " '電話番号
                S_SQL = S_SQL & "cst_URL = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(7).Text), False) & ", " 'ホームページアドレス
                S_SQL = S_SQL & "csttype_cd = " & "" & ZZ00_com.com_convSQL(S_CstType) & "," '既納見込客区分コード
                S_SQL = S_SQL & "cst_memo = " & ZZ00_com.com_convSQL(txtMemo1.Text, False) & "," '文章メモ欄
            Else

                '********************************************************************
                ''法人の時
                '********************************************************************
                Call KJ01_setOptCD(1)
                S_SQL = S_SQL & "cst_zip = " & ZZ00_com.com_convSQL(Trim(txtCoZip.Value), False) & ", " '郵便番号
                S_SQL = S_SQL & "cst_addr1 = " & ZZ00_com.com_convSQL(Trim(txtCstCo(0).Text), False) & ", " '住所１
                S_SQL = S_SQL & "cst_addr2 = " & ZZ00_com.com_convSQL(Trim(txtCstCo(1).Text), False) & ", " '住所２
                S_SQL = S_SQL & "cst_addr3 = " & ZZ00_com.com_convSQL(Trim(txtCstCo(2).Text), False) & ", " '住所３
                S_SQL = S_SQL & "cst_tel = " & ZZ00_com.com_convSQL(Trim(txtCstCo(3).Text), False) & ", " '電話番号
                S_SQL = S_SQL & "cst_URL = " & ZZ00_com.com_convSQL(Trim(txtCstCo(4).Text), False) & ", " 'ホームページアドレス
                S_SQL = S_SQL & "csttype_cd = " & "" & ZZ00_com.com_convSQL(S_CstType) & "," '既納見込客区分コード
                S_SQL = S_SQL & "cst_memo = " & ZZ00_com.com_convSQL(txtCoMemo.Text) & "," '文章メモ欄
            End If
            S_SQL = S_SQL & "cst_dm = " & "" & ZZ00_com.com_convSQL(S_DM) & "," 'ＤＭ発行区分コード
            S_SQL = S_SQL & "cst_groupcd = " & ZZ00_com.com_convSQL(S_GroupcdT) & "," '家族グループコード

            If cboBillDay(PsnCoIndx).SelectedIndex = -1 Then
                S_SQL &= "cst_billday = '00'," '請求書締切日
            ElseIf cboBillDay(PsnCoIndx).SelectedIndex = 29 Then
                S_SQL &= "cst_billday = '32'," '請求書締切日
            Else
                S_SQL = S_SQL & "cst_billday = '" & Format6(cboBillDay(PsnCoIndx).SelectedIndex, "00") & "'," '請求書締切日
            End If
            If billchg_Flg = True Then
                S_SQL = S_SQL & "cst_billday_chg = '" & D_NewDate & "'," '請求書締切日変更日
            End If
            S_SQL = S_SQL & "cst_billflg = " & ZZ00_com.com_convSQL(chkBill(PsnCoIndx).Value) & "," '請求書発行フラグ
            S_SQL = S_SQL & "cst_lstcntdate = " & "'" & D_NewDate & "', " '最終接触履歴日時
            S_SQL = S_SQL & "last_update = " & "'" & D_NewDate & "', " '最終更新日時
            S_SQL = S_SQL & "cst_update = " & "'" & D_NewDate & "' " '顧客情報更新日時
            S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(txtCstID.Text) & " "
            S_SQL &= "AND   del_flg = 0 "
        End If

        'SQLの実行
        objCon.Execute((S_SQL))

        If Err.Number = 0 Then
            Return True
        Else
            If Err.Number = LOCKERR Then
                'エラーメッセージ
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetCststd", CStr(Err.Number))
                Return False
            End If
        End If

    End Function

    '----------------------------------------------------------
    ' 概要          お客様個人情報登録処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' P_InsUpFlg   I   Integer   0:追加 1:更新
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '----------------------------------------------------------
    Private Function KJ01_SetCstPsn(ByRef P_InsUpFlg As Short) As Boolean

        Dim S_SQL As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim intRtn As Integer

        On Error Resume Next
        Err.Clear()

        '格納フォルダの存在チェック
        If Dir6(mImagePath, FileAttribute.Directory) = vbNullString Then
            'フォルダ作成
            MkDir((mImagePath))
        End If

        'modified yukuta start
        'レコード存在チェック
        S_SQL = "SELECT cst_cd from TTB_CSTPSN "
        S_SQL = S_SQL & "where cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False)

        'レコードセットのオープン
        intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)

        '異常時は処理終了
        If intRtn = 2 Or intRtn = 3 Then
            'レコードセット開放
            Call Recordset_Close()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetCstPsn", CStr(Err.Number))
            Return False
        End If
        If intRtn = 1 Then
            '該当なしなら新規追加処理
            P_InsUpFlg = 0
        Else
            '該当ありなら更新処理
            P_InsUpFlg = 1
        End If
        Call Recordset_Close()
        'modified yukuta end

        If P_InsUpFlg = 0 Then

            '画像ファイルが存在していたらイメージファイルのコピー
            If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> vbNullString Then
                FileCopy(mWk_Path & "\TempCst", mImagePath & "\" & txtCstID.Text)
            Else
                'ImageをKILL
                Kill((mImagePath & "\" & txtCstID.Text))
            End If
            Err.Clear()
            '************************************************************************
            ''お客様個人テーブルＩｎｓｅｒｔ
            '************************************************************************
            S_SQL = "INSERT INTO TTB_CSTPSN VALUES("
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & ", " 'お客様コード
            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(S_Sdcd) & "," '性別コード

            '/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
            If imBirthday.Value Is Nothing Then '生年月日
                '/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////
                S_SQL &= "NULL,"
            Else
                S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(imBirthday.Value) & ","
            End If
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(0).Text), False) & ", " '職業
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(8).Text), False) & ", " '会社名
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(9).Text), False) & ", " '勤務先電話番号
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(4).Text), False) & ", " '携帯電話番号
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(5).Text), False) & ", " 'Ｅメールアドレス１
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(6).Text), False) & ", " 'Ｅメールアドレス２
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstPsn(10).Text), False) & ", " '連絡先区分

            ' MODIFIED esaki start
            If cboCstPsnL.SelectedIndex = -1 Or Trim(cboCstPsnL.Text) = "" Then '免許種別                                                    '免許種別コード
                S_SQL &= "NULL,"
            Else
                ' MODIFIED esaki start
                S_SQL = S_SQL & "" & cboCstPsnL.Tag(cboCstPsnL.SelectedIndex) & ", "
            End If

            S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(S_Mrgcd) & "," '結婚区分コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(2).Text), False) & ", " '趣味
            If GetPictureHandle6(picPicture.Picture) = 0 Then '写真

                S_SQL &= "NULL,"
            Else

                S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & ", "
            End If
            S_SQL &= "1, " 'その他１項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(3).Text), False) & ", " 'その他１内容
            S_SQL &= "2, " 'その他２項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(4).Text), False) & ", " 'その他２内容
            S_SQL &= "3, " 'その他３項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(5).Text), False) & ", " 'その他３内容
            S_SQL &= "4, " 'その他４項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstPsn(6).Text), False) & ", " 'その他４内容
            S_SQL &= "0) " '削除フラグ

        Else
            '************************************************************************
            ''お客様個人テーブルＵｐｄａｔｅ
            '************************************************************************
            '画像ファイルが存在していたらイメージファイルのコピー
            If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> vbNullString Then
                FileCopy(mWk_Path & "\TempCst", mImagePath & "\" & txtCstID.Text)
            End If

            S_SQL = "UPDATE TTB_CSTPSN SET "
            S_SQL = S_SQL & "cst_sdcd = " & "" & ZZ00_com.com_convSQL(S_Sdcd) & "," '性別コード
            '/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
            If imBirthday.Value Is Nothing Then '生年月日
                '/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////

                S_SQL &= "cst_birthday =  Null,"
            Else

                S_SQL = S_SQL & "cst_birthday =" & "" & ZZ00_com.com_convSQL(imBirthday.Value) & ","
            End If

            S_SQL = S_SQL & "cst_wrk = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(0).Text), False) & "," '職業
            S_SQL = S_SQL & "cst_conm = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(8).Text), False) & "," '会社名
            S_SQL = S_SQL & "cst_cotel = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(9).Text), False) & "," '勤務先電話番号
            S_SQL = S_SQL & "cst_mobile = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(4).Text), False) & "," '携帯電話番号
            S_SQL = S_SQL & "cst_email1 = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(5).Text), False) & "," 'Ｅメールアドレス１
            S_SQL = S_SQL & "cst_email2 = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(6).Text), False) & "," 'Ｅメールアドレス２
            S_SQL = S_SQL & "cst_cnttype = " & ZZ00_com.com_convSQL(Trim(txtCstPsn(10).Text), False) & "," '連絡先区分

            ' MODIFIED esaki start
            If cboCstPsnL.SelectedIndex = -1 Or Trim(cboCstPsnL.Text) = "" Then '免許種別                                                    '免許種別コード
                S_SQL = S_SQL & "cst_lcstypecd = " & "NULL,"
            Else
                ' MODIFIED esaki start
                S_SQL = S_SQL & "cst_lcstypecd = " & "" & cboCstPsnL.Tag(cboCstPsnL.SelectedIndex) & ","
            End If

            S_SQL = S_SQL & "cst_mrgtypecd = " & "" & ZZ00_com.com_convSQL(S_Mrgcd) & "," '結婚区分コード
            S_SQL = S_SQL & "cst_hob = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(2).Text), False) & "," '趣味
            If GetPictureHandle6(picPicture.Picture) = 0 Then '写真

                S_SQL &= "cst_pict = Null,"
            Else

                S_SQL = S_SQL & "cst_pict =" & "" & ZZ00_com.com_convSQL(Trim(txtCstID.Text)) & ","
            End If

            S_SQL = S_SQL & "opthedcont_psn1 = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(3).Text), False) & ", " 'その他１内容
            S_SQL = S_SQL & "opthedcont_psn2 = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(4).Text), False) & ", " 'その他２内容
            S_SQL = S_SQL & "opthedcont_psn3 = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(5).Text), False) & ", " 'その他３内容
            S_SQL = S_SQL & "opthedcont_psn4 = " & ZZ00_com.com_convSQL(Trim(cboCstPsn(6).Text), False) 'その他４内容
            S_SQL = S_SQL & " WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
            S_SQL &= " AND  del_flg = 0"
        End If

        'SQLの実行
        objCon.Execute((S_SQL))

        If Err.Number <> 0 Then
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetCstPsn", CStr(Err.Number))
                Return False
            End If
        End If

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          お客様法人情報登録処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' P_InsUpFlg   I   Integer   0:追加 1:更新
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '----------------------------------------------------------
    Private Function KJ01_SetCstCo(ByRef P_InsUpFlg As Short) As Boolean

        On Error Resume Next
        Err.Clear()

        Dim S_SQL As String = "" 'ＳＱＬ文
        Dim PushBtn As Short '押下ボタン番号
        Dim intRtn As Integer

        'modified yukuta start
        'レコード存在チェック
        S_SQL = "SELECT cst_cd from TTB_CSTCO "
        S_SQL = S_SQL & "where cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False)

        'レコードセットのオープン
        intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)

        '異常時は処理終了
        If intRtn = 2 Or intRtn = 3 Then
            'レコードセット開放
            Call Recordset_Close()
            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetCstCo", CStr(Err.Number))
            Return False
        End If
        If intRtn = 1 Then
            '該当なしなら新規追加処理
            P_InsUpFlg = 0
        Else
            '該当ありなら更新処理
            P_InsUpFlg = 1
        End If
        Call Recordset_Close()
        'modified yukuta end

        If P_InsUpFlg = 0 Then

            '************************************************************************
            ''お客様法人テーブルＩｎｓｅｒｔ
            '************************************************************************
            S_SQL = "INSERT INTO TTB_CSTCO VALUES("
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & ", " 'お客様コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 1), False) & ", " '担当１部門名
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 1), False) & ", " '担当１担当者
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 1), False) & ", " '担当１電話番号１
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 1), False) & ", " '担当１電話番号２
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 1), False) & ", " '担当１Ｅメールアドレス
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 1), False) & ", " '担当１メモ
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 2), False) & ", " '担当２部門名
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 2), False) & ", " '担当２担当者
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 2), False) & ", " '担当２電話番号１
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 2), False) & ", " '担当２電話番号２
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 2), False) & ", " '担当２Ｅメールアドレス
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 2), False) & ", " '担当２メモ
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 3), False) & ", " '担当３部門名
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 3), False) & ", " '担当３担当者
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 3), False) & ", " '担当３電話番号１
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 3), False) & ", " '担当３電話番号２
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 3), False) & ", " '担当３Ｅメールアドレス
            S_SQL = S_SQL & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 3), False) & ", " '担当３メモ
            S_SQL &= "1," 'その他１項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstCo(0).Text), False) & "," 'その他１内容
            S_SQL &= "2," 'その他２項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstCo(1).Text), False) & "," 'その他２内容
            S_SQL &= "3," 'その他３項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstCo(2).Text), False) & "," 'その他３内容
            S_SQL &= "4," 'その他４項目名コード
            S_SQL = S_SQL & ZZ00_com.com_convSQL(Trim(cboCstCo(3).Text), False) & "," 'その他４内容
            S_SQL &= "0) " '削除フラグ
        Else

            '************************************************************************
            ''お客様法人テーブルＵｐｄａｔｅ
            '************************************************************************
            S_SQL = "UPDATE TTB_CSTCO SET "
            S_SQL = S_SQL & "cst_pic1_secnm = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 1), False) & "," '担当１部門名
            S_SQL = S_SQL & "cst_pic1_nm = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 1), False) & "," '担当１担当者
            S_SQL = S_SQL & "cst_pic1_tel1 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 1), False) & "," '担当１電話番号１
            S_SQL = S_SQL & "cst_pic1_tel2 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 1), False) & "," '担当１電話番号２
            S_SQL = S_SQL & "cst_pic1_email = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 1), False) & "," '担当１Ｅメールアドレス
            S_SQL = S_SQL & "cst_pic1_memo = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 1), False) & "," '担当１メモ
            S_SQL = S_SQL & "cst_pic2_secnm =  " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 2), False) & "," '担当２部門名
            S_SQL = S_SQL & "cst_pic2_nm = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 2), False) & "," '担当２担当者
            S_SQL = S_SQL & "cst_pic2_tel1 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 2), False) & "," '担当２電話番号１
            S_SQL = S_SQL & "cst_pic2_tel2 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 2), False) & "," '担当２電話番号２
            S_SQL = S_SQL & "cst_pic2_email = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 2), False) & "," '担当２Ｅメールアドレス
            S_SQL = S_SQL & "cst_pic2_memo = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 2), False) & "," '担当２メモ
            S_SQL = S_SQL & "cst_pic3_secnm = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(1, 3), False) & "," '担当３部門名
            S_SQL = S_SQL & "cst_pic3_nm = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(2, 3), False) & "," '担当３担当者
            S_SQL = S_SQL & "cst_pic3_tel1 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(3, 3), False) & "," '担当３電話番号１
            S_SQL = S_SQL & "cst_pic3_tel2 = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(4, 3), False) & "," '担当３電話番号２
            S_SQL = S_SQL & "cst_pic3_email = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(5, 3), False) & "," '担当３Ｅメールアドレス
            S_SQL = S_SQL & "cst_pic3_memo = " & ZZ00_com.com_convSQL(grdCoPic.TextMatrix(6, 3), False) & "," '担当３メモ
            S_SQL = S_SQL & "opthedcont_co1 = " & ZZ00_com.com_convSQL(Trim(cboCstCo(0).Text), False) & ", " 'その他１内容
            S_SQL = S_SQL & "opthedcont_co2 = " & ZZ00_com.com_convSQL(Trim(cboCstCo(1).Text), False) & ", " 'その他２内容
            S_SQL = S_SQL & "opthedcont_co3 = " & ZZ00_com.com_convSQL(Trim(cboCstCo(2).Text), False) & ", " 'その他３内容
            S_SQL = S_SQL & "opthedcont_co4 = " & ZZ00_com.com_convSQL(Trim(cboCstCo(3).Text), False) & ", " 'その他４内容
            S_SQL &= "del_flg = 0 " '削除フラグ"
            S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
        End If

        'ＳＱＬの実行
        objCon.Execute((S_SQL))

        If Err.Number = 0 Then

            '正常終了
            Return True
        Else
            If Err.Number = LOCKERR Then
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                Return False
            Else
                'エラーメッセージ表示
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetCstCo", CStr(Err.Number))
                Return False
            End If
        End If

    End Function

    '----------------------------------------------------------
    ' 概要          グリッドデータ登録処理
    ' 担当者        山本　将人
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '----------------------------------------------------------
    Private Function KJ01_SetGridReg() As Boolean
        On Error Resume Next
        Err.Clear()

        Dim S_SQL As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン番号
        Dim S_CstCD As String = IIf(CShort(Len6(txtCstID.Text) = 0), gCstCd, txtCstID.Text) 'お客様コード
        Dim I_Cnt As Short 'インデックス番号
        Dim vsfGrid As OvrFlxGrd 'フレキシブルグリット

        '************************************************************************
        ''新規登録・変更処理呼び出しフラグ
        '************************************************************************

        '************************************************************************
        ''システムＤＢお客様会員テーブルＤｅｌｅｔｅ
        '************************************************************************
        If Len6(txtCstID.Text) <> 0 Then
            S_SQL = "DELETE FROM TTB_CSTMBR "
            S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(S_CstCD), False) & " "
            'ＳＱＬ実行
            objCon.Execute((S_SQL))
            If Err.Number <> 0 Then
                If Err.Number = LOCKERR Then
                    Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                    Return False
                Else
                    'エラーメッセージ表示
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetGridReg", CStr(Err.Number))
                    Return False
                End If
            End If
        End If

        '************************************************************************
        ''個人法人フレキシブルグリッド設定
        '************************************************************************
        vsfGrid = IIf(CShort(S_CstCo = SelPsn), grdPsnMbr, grdCoMbr)

        I_Cnt = 0
        For I_Cnt = 1 To 5

            If L_MbrGP(I_Cnt) <> 0 Or L_MbrCD(I_Cnt) <> 0 Or vsfGrid.TextMatrix(3, I_Cnt) <> vbNullString Or vsfGrid.TextMatrix(4, I_Cnt) <> vbNullString Or vsfGrid.TextMatrix(5, I_Cnt) <> vbNullString Then

                S_SQL = "INSERT INTO TTB_CSTMBR VALUES("
                S_SQL = S_SQL & "" & ZZ00_com.com_convSQL(Trim(S_CstCD), False) & ", " 'お客様コード
                S_SQL = S_SQL & "" & IIf(CShort(L_MbrGP(I_Cnt) = 0), "Null", L_MbrGP(I_Cnt)) & "," '会員種類コード
                S_SQL = S_SQL & "" & IIf(CShort(L_MbrCD(I_Cnt) = 0), "Null", L_MbrCD(I_Cnt)) & "," '会員区分コード
                S_SQL &= set_vsGridCell(ByVal6(vsfGrid.TextMatrix(3, I_Cnt))) 'カードナンバー
                S_SQL &= set_vsGridCell(ByVal6(vsfGrid.TextMatrix(4, I_Cnt))) '登録日
                S_SQL &= set_vsGridCell(ByVal6(vsfGrid.TextMatrix(5, I_Cnt))) '有効期限
                S_SQL = S_SQL & "" & I_Cnt & ",0) " '表示順番、削除フラグ

                'ＳＱＬの実行(INSERT)
                objCon.Execute((S_SQL))

                If Err.Number <> 0 Then
                    If Err.Number = LOCKERR Then
                        Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
                        Return False
                    Else
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_SetGridReg", CStr(Err.Number))
                        Return False
                    End If
                End If
            End If

        Next

        vsfGrid = Nothing
        '**********************************************************************************
        '太田追加
        'ここで作業用DBの、ttb_gdsinf、htb_cnthst、htb_gdshst、ttb_cststd をシステムDBに
        '更新する処理
        'システムDBの同一お客様コードのレコードを全て削除して
        '作業用MDの同一お客様コードのレコードをInsertする
        '2001.08.31 By M.Yamamoto修正
        '********************************************

        '----- 家族・グループ登録 -----
        If setFmlGrpUpd(S_CstCD) = 0 Then

            Return True
        Else
            Call Recordset_Close()
            Return False
        End If
        '**********************************************************************************

    End Function

	'----------------------------------------------------------
	' 概要          排他制御チェック（更新）
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/28
	'----------------------------------------------------------
	Private Function KJ01_chkTranUpdate() As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		'************************************************************************
		''変数定義
		'************************************************************************
		Dim S_SQL As String = "SELECT last_update " 'ＳＱＬ文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short 'Err.no
		Dim D_LstDate As Date '現行最終更新日付

		'************************************************************************
		''お客様基本テーブル最終更新日時取得
		'************************************************************************
		S_SQL &= " FROM TTB_CSTSTD "
		S_SQL = S_SQL & " WHERE cst_cd =  " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
		
		'レコードセットのオープン
		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)
		
		If intRtn = 2 Or intRtn = 3 Then
			'レコードセット開放
			Call Recordset_Close()
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_chkTranUpdate", CStr(Err.Number))
			Return False
		End If
		
		'************************************************************************
		''最終更新日排他チェック
		'************************************************************************
		If D_NewDate = objRec.Fields("last_update").Value Then

			If Len6(txtCstID.Text) <> 0 Then
				
				D_NewDate = Format6(Now, "yyyy/mm/dd hh:mm:ss")
				
				S_SQL = "UPDATE  TTB_CSTSTD SET last_update = '" & D_NewDate & "' "
				S_SQL = S_SQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " "
				S_SQL &= "AND  del_flg = 0 "
				objCon.Execute((S_SQL))
				
				If Err.Number = LOCKERR Then
					
					'エラーメッセージ
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
					'レコードセット開放
					Call Recordset_Close()
					Return False
				Else
					If Err.Number = 0 Then
						
						'正常終了
						KJ01_chkTranUpdate = True
					Else
						
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_chkTranUpdate")
						'レコードセット開放
						Call Recordset_Close()
						Return False
					End If
					
				End If
				
			End If
			
		Else
			TDBGrid1.Visible = True
			TDBGrid2.Visible = True
			TDBGrid3.Visible = True
			TDBGrid4.Visible = True
			TDBGrid5.Visible = True
			'エラーメッセージ
			Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "KJ01_chkTranUpdate")
			Return False
		End If
		
		'レコードセット開放
		Call Recordset_Close()
		'正常終了
		Return True
		
	End Function

	'--------------------------------------
	' 概要
	' グリッド表示用レコードセットの作成
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Function initGridRst(ByRef cstcd As String) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short = setOwnCarRst(cstcd)
		
		'保有車一覧用レコードセット設定
		If ret <> 0 Then
			Return FAILURE
		End If
		'接触履歴(お客様）用レコードセット設定
		ret = setCntHstCstRst(cstcd)
		If ret <> 0 Then
			initGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			Exit Function
		End If
		'接触履歴（車両)用レコードセット設定
		ret = setCntHstCarRst(cstcd)
		If ret <> 0 Then
			initGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			objCntHstCstRst.Close() '接触履歴(お客様)グリッド用レコードセット解放
			objCntHstCstRst = Nothing
			Exit Function
		End If
		'家族・グループ用レコードセット設定
		ret = setFmlGrpRst(cstcd)
		If ret <> 0 Then
			initGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			objCntHstCstRst.Close() '接触履歴(お客様)グリッド用レコードセット解放
			objCntHstCstRst = Nothing
			objCntHstCarRst.Close() '接触履歴(車両)グリッド用レコードセット解放
			objCntHstCarRst = Nothing
			Exit Function
		End If
		'前有車一覧用レコードセット設定
		ret = setOwnCarBefRst(cstcd)
		If ret <> 0 Then
			initGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			objCntHstCstRst.Close() '接触履歴(お客様)グリッド用レコードセット解放
			objCntHstCstRst = Nothing
			objCntHstCarRst.Close() '接触履歴(車両)グリッド用レコードセット解放
			objCntHstCarRst = Nothing
			objFmlGrpRst.Close() '家族グループグリッド用レコードセット解放
			objFmlGrpRst = Nothing
			Exit Function
		End If
		'接触履歴レコードセット設定
		ret = setCntCus()
		If ret <> 0 Then
			initGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			objCntHstCstRst.Close() '接触履歴(お客様)グリッド用レコードセット解放
			objCntHstCstRst = Nothing
			objCntHstCarRst.Close() '接触履歴(車両)グリッド用レコードセット解放
			objCntHstCarRst = Nothing
			objFmlGrpRst.Close() '家族グループグリッド用レコードセット解放
			objFmlGrpRst = Nothing
			objOwnCarBefRst.Close()
			objOwnCarBefRst = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	' 概要
	' 保有車一覧用レコードセットのデータをセット
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'         2004/12/22 修正 SAGARA Ver4.0対応(調整項目7)
	'--------------------------------------
	Private Function setOwnCarRst(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim SQLString As String = " SELECT GDS.gds_salesdate, " & "MKR.maker_name, " & "GDS.gds_model, " & "GDS.gds_type, " & "GDS.gds_clr, " & "GDS.gds_year, " & "GDS.gds_frmhed & '-' & GDS.gds_frmno as frmhedno, " & "GDS.gds_rgtarea & gds_rgtkana & gds_rgtno as rgt, " & "GDS.gds_motlmt, " & "GDS.gds_callmt, " & "GDS.gds_frmhed, " & "GDS.gds_frmno, " & "GDS.last_update " & " FROM   ttb_gdsinf as GDS " & "LEFT JOIN mtb_maker as MKR " & "ON GDS.maker_cd = MKR.maker_cd " & " WHERE  cst_cd =   " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " and " & "GDS.del_flg = 0"
		Dim sortstring As String = "frmhedno ASC"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, SQLString, sortstring, objOwnCarRst)
		
		'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
		'----保有車一覧用レコードセットの作成SQL文
		'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		
		'レコードセット作成(システムデータベースから）
		If ret = 2 Or ret = 3 Then
			Return 1
		End If

		'************************************************************************
		''保有車一覧グリット選択設定
		'************************************************************************
		'呼び出しフラグ設定
		If Len6(txtCstID.Text) <> 0 And objOwnCarRst.RecordCount > 0 Then
			objOwnCarRst.MoveFirst()
			
			'//// 2002/06/11 HIT2-0030故障対応 修正-S/////
			objOwnCarRst.Find("frmhedno = " & ZZ00_com.com_convSQL(gFrmNoH & ControlChars.Tab & gFrmNoL) & "")
			'//// 2002/06/11 HIT2-0030故障対応 修正-E/////
			
		End If
		
		Return 0
		
	End Function
	
	'--------------------------------------
	' 概要
	' 接触履歴（お客様）用レコードセットのセット
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'         2005/01/06 SQL修正
	'--------------------------------------
	Private Function setCntHstCstRst(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim SQLString As String = " SELECT TOP 50 cnthst_cd, " & "cst_cntdate, " & "cntcause_cd, " & "cntcause, " & "bsn_cd, " & "bsn_statcd," & "del_flg," & "cntrgt_typecd," & "cst_cd ,bsn_statcd" & " FROM   htb_cnthst " & " WHERE  cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " and del_flg = 0" & " ORDER BY cst_cntdate DESC, cnthst_cd DESC"
		Dim sortstring As String = "cst_cntdate DESC,cnthst_cd DESC"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, SQLString, sortstring, objCntHstCstRst)

		'----接触履歴（お客様）用レコードセットの作成SQL文
		'/////修正 2005/01/06 江崎 Ver4.00 HSY4-0001対応_S /////
		'/////修正 2005/01/06 江崎 Ver4.00 HSY4-0001対応_E /////

		'レコードセット作成(システムDBから）
		'エラー処理
		If ret = 2 Or ret = 3 Then
			Return 1
		End If
		
		objCntHstCstRst.Filter = "del_flg = 0"

	End Function

	'--------------------------------------
	' 概要
	' 接触履歴（車両）用レコードセットのセット
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'         2005/01/06 SQL修正
	'--------------------------------------
	Private Function setCntHstCarRst(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim SQLString As String = "SELECT TOP 50 a.gds_hstcd, " & "a.gds_hstdate, " & "a.gds_mdltypenm, " & "a.gds_frmhed, " & "a.gds_frmno, " & "a.gds_milarge, " & "a.gds_hsttype, " & "a.gds_hst, " & "a.bsn_cd, " & "a.bsn_statcd," & "a.cntrgt_typecd," & "a.hstrgt_typecd," & "a.del_flg,a.bsn_statcd,a.last_update " & "FROM    htb_gdshst as a , ttb_gdsinf as b , ttb_cststd as c " & "WHERE   b.cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " and " & "a.gds_frmhed = b.gds_frmhed and " & "a.gds_frmno = b.gds_frmno and " & "b.cst_cd = c.cst_cd and " & "a.del_flg = 0 and " & "b.del_flg = 0 and " & "c.del_flg = 0" & " ORDER BY a.gds_hstdate DESC, a.gds_hstcd DESC"
		Dim sortstring As String = "gds_hstdate DESC,gds_hstcd DESC"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, SQLString, sortstring, objCntHstCarRst)
		Dim D As String = ""
		Dim n As Integer
		
		'----接触履歴（車両）用レコードセットの作成SQL文
		'/////修正 2005/01/06 江崎 Ver4.00 HSY4-0001対応_S /////
		'/////修正 2005/01/06 江崎 Ver4.00 HSY4-0001対応_E /////

		'レコードセット作成(システムDBから）
		
		'エラー処理
		If ret = 2 Or ret = 3 Then
			Return 1
		End If
		
		objCntHstCarRst.Filter = "del_flg = 0"
		
		Return 0
		
	End Function

	'--------------------------------------
	' 概要
	' 家族・グループ用レコードセットのセット
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Function setFmlGrpRst(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim SQLString As String = ""
		Dim sortstring As String = ""
		Dim ret As Short
		
		If S_GroupcdT = "" Then
			
			If S_GroupcdF = "" Then
				ret = KJ01_getCstGrpCD(S_GroupcdF) '仮採番の処理
				If ret <> 0 Then
					Return -1
				End If
			End If
			
			'自分自身の表示ＳＱＬ
			SQLString = "SELECT  * "
			SQLString &= "FROM  ttb_cststd "
			SQLString = SQLString & "WHERE  cst_cd =  " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " "
		Else
			SQLString = "SELECT  * "
			SQLString &= "FROM  ttb_cststd "
			SQLString = SQLString & "WHERE  cst_groupcd =  " & ZZ00_com.com_convSQL(S_GroupcdT) & ""
		End If
		
		sortstring = "cst_cd"
		
		'レコードセット作成（TEMPDBから）
		ret = ZZ00_com.com_makNewRecordset(objConTmp, SQLString, sortstring, objFmlGrpRst)
		
		'エラー処理
		If ret = 2 Or ret = 3 Then
			Return 1
		End If
		
		Return 0
		
	End Function

	'--------------------------------------
	' 概要
	' 前有車一覧用レコードセットの作成
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Function setOwnCarBefRst(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim SQLString As String = "SELECT HST_OWNHST.own_strdate, " & "HST_OWNHST.own_enddate, " & "MTB_MAKER.maker_name, " & "TTB_GDSINF.gds_model, " & "TTB_GDSINF.gds_type, " & "TTB_GDSINF.gds_clr, " & "TTB_GDSINF.gds_year, " & "TTB_GDSINF.gds_frmhed & '-' & TTB_GDSINF.gds_frmno as frmhedno," & "HST_OWNHST.own_hstcd," & "HST_OWNHST.last_update " & "FROM   MTB_MAKER " & "RIGHT JOIN " & "(TTB_GDSINF " & " RIGHT JOIN " & " HST_OWNHST " & " ON     (TTB_GDSINF.gds_frmno = HST_OWNHST.own_frmno) " & "    AND (TTB_GDSINF.gds_frmhed = HST_OWNHST.own_frmhed) " & ") " & "ON (MTB_MAKER.maker_cd = TTB_GDSINF.maker_cd) " & "WHERE HST_OWNHST.cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " and " & "HST_OWNHST.del_flg <> -1 and " & "HST_OWNHST.own_enddate Is Not Null "
		Dim sortstring As String = "own_enddate DESC"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, SQLString, sortstring, objOwnCarBefRst)
		
		'前有車一覧用レコードセットの作成SQL文

		'レコードセット作成(システムDBから）
		'エラー処理
		If ret = 2 Or ret = 3 Then
			Return 1
		End If
		
		Return 0
		
	End Function

	'--------------------------------------
	' 概要
	' 接触事由レコードセットの作成
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Function setCntCus() As Short
		
		On Error Resume Next
		Err.Clear()

		Dim s As String = ""
		Dim SQLString As String = "SELECT  cntcause_cd, " & "cntcause " & " FROM   mtb_cntcause " & " WHERE  del_flg=0 " & " ORDER BY dsp_num"
		Dim sortstring As String = ""
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objConTmp, SQLString, sortstring, objCntCusRst)

		'前有車一覧用レコードセットの作成SQL文
		'レコードセット作成
		'    'エラー処理
		If ret = 2 Or ret = 3 Then
			Return 1
		End If
		
		objCntCusRst = New ADODB.RecordSet()
		With objCntCusRst
            .CursorType = ADODB.CursorTypeEnum.adOpenKeyset
            .CursorLocation = ADODB.CursorLocationEnum.adUseClient
            .Open(SQLString, objCon, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic)
		End With
		Return 0
		
	End Function
	
	'--------------------------------------
	' 概要
	' 商談ステータスコードと名称の変換
	' 担当者
	' 秦　浩子
	' ﾊﾟﾗﾒｰﾀ
	' 履歴
	'         2001/10/19 新規作成
	'--------------------------------------
	Private Sub setValItmBusSts(ByRef status_cd As String, ByRef status_nm As String)
		
		On Error Resume Next
		Err.Clear()
		
		Select Case status_cd
			Case "10"
				status_nm = "見積"
			Case "11"
				status_nm = "成約"
			Case "12"
				status_nm = "売上"
			Case "20"
				status_nm = "見積"
			Case "21"
				status_nm = "受付"
			Case "22"
				status_nm = "売上"
			Case "32"
				status_nm = "クイック"
			Case "42"
				status_nm = "自賠責"
			Case "13"
				status_nm = "見積取消"
			Case "14"
				status_nm = "成約取消"
			Case "15"
				status_nm = "売上取消"
			Case "23"
				status_nm = "見積取消"
			Case "24"
				status_nm = "受付取消"
			Case "25"
				status_nm = "売上取消"
			Case Else
				status_nm = status_cd
		End Select
	End Sub
	
	'--------------------------------------
	' 概要
	' 事由コードと名称の変換
	' 担当者
	' 秦　浩子
	' ﾊﾟﾗﾒｰﾀ
	' 履歴
	'         2001/10/19 新規作成
	'--------------------------------------
	Private Sub setValItmJiyuu(ByRef Jiyuu_cd As Integer, ByRef Jiyuu_nm As String)
		
		On Error Resume Next
		Err.Clear()
		
		Dim code As Integer = CInt(Jiyuu_cd)
		
		If Err.Number <> 0 Then
			Exit Sub
		End If
		
		Do While Not objCntCusRst.EOF
			If Jiyuu_cd = objCntCusRst.Fields("cntcause_cd").Value Then
				Jiyuu_nm = objCntCusRst.Fields("cntcause").Value
				Exit Do
			End If
			objCntCusRst.MoveNext()
		Loop
		
	End Sub

	'--------------------------------------
	' 概要
	' 保有車機種タイプフレームナンバーコンボボックス作成
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' vitems        , I , 設定するＧｒｉｄのValueitemsオブジェクト
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/25 新規作成
	'--------------------------------------
	Private Sub setValItmMdlTypFrm(ByVal Col As Integer)
		
		On Error Resume Next
		Err.Clear()
		
		Dim i As Short = 1 'ループ用変数
		Dim S_SQL As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short 'リターンコード

		'レコードセットの件数が０件以下の場合
		If objOwnCarRst.RecordCount < 1 Then
			'処理を終了する
			Exit Sub
		End If
		
		objOwnCarRst.MoveFirst()
		
        ComboKiType = "#" & "　" & "|"
		
		Do While Not objOwnCarRst.EOF
			'//// 2002/06/11 HIT2-0030故障対応 修正-S/////
			ComboKiType = ComboKiType & objOwnCarRst.Fields("gds_model").Value & "-" & objOwnCarRst.Fields("gds_type").Value & ControlChars.Tab & objOwnCarRst.Fields("gds_frmhed").Value & ControlChars.Tab & objOwnCarRst.Fields("gds_frmno").Value & "|"
			'//// 2002/06/11 HIT2-0030故障対応 修正-E/////

			ComboFNoHEAD(i) = objOwnCarRst.Fields("gds_frmhed").Value
			ComboFNo(i) = objOwnCarRst.Fields("gds_frmno").Value
			i += 1
			
			objOwnCarRst.MoveNext()
		Loop
		objOwnCarRst.MoveFirst()
		
	End Sub

	'--------------------------------------
	' 概要
	' グリッドの属性のみの初期化
	' 担当者
	' 太田　知克
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'       2001/08/25 新規作成
	'       2001/09/07 DB設定時にNULLに変換するオプションを追加
	'                  車両履歴の「機種－タイプ」をコンボボックスに変更
	'       2004/12/22 修正 SAGARA Ver4.0対応(調整項目7)
	'--------------------------------------
	Private Sub setGridAttr()
		
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		Dim i As Short
		Dim Row As Short
		Dim status_nm As String = ""
		Dim status_cd As String = ""
		Dim Jiyuu_nm As String = ""
		
		'保有車一覧ＤＢグリット設定
		'///// 2002/06/13 HIT2-0036故障対応-S /////
		'画面実行処理表示の抑止
		TDBGrid1.Redraw = VSFlex7L.RedrawSettings.flexRDNone
		'///// 2002/06/13 HIT2-0036故障対応-E /////
		
		If objOwnCarRst.RecordCount > 0 Then
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			ret = ZZ00_com.com_initFlexGrid(TDBGrid1, 13, objOwnCarRst.RecordCount + 1, 0, 1)
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			TDBGrid1.DataSource = objOwnCarRst
		Else
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			ret = ZZ00_com.com_initFlexGrid(TDBGrid1, 13, 1, 0, 1)
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			TDBGrid1.DataSource = objOwnCarRst
		End If

		DoEvents6()
		'車両情報詳細ボタン設定
		cmdCarUpdate.Enabled = IIf(CShort(objOwnCarRst.RecordCount = 0), False, True)
		'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
		'車両情報削除ボタン設定
		cmdCarDelete.Enabled = IIf(CShort(objOwnCarRst.RecordCount = 0), False, True)
		'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		With TDBGrid1
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			'///// 2002/06/13 HIT2-0036故障対応-S /////
			'ソート処理の許可および画面の非同期設定
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			'///// 2002/06/13 HIT2-0036故障対応-E /////
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'表示形式の設定
			.ColFormat(GRDOWNCAR_BUYDATE) = "yyyy/mm/dd" 'お買上日(日付型)
			.ColFormat(GRDOWNCAR_MOTLMT) = "yyyy/mm/dd" '車検期限(日付型)
			.ColFormat(GRDOWNCAR_CALLMT) = "yyyy/mm/dd" '自賠責期限(日付型)
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'列幅の指定
			.ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
			.ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
			.ColWidth(GRDOWNCAR_MODEL) = .Width / 10 '機種
			.ColWidth(GRDOWNCAR_TYPE) = .Width / 10 'タイプ
			.ColWidth(GRDOWNCAR_CLR) = .Width / 10 'カラー
			.ColWidth(GRDOWNCAR_YEAR) = .Width / 15 '年式
			.ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
			.ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
			.ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
			.ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'テキスト表示位置
			.FixedAlignment(GRDOWNCAR_BUYDATE) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'お買上日
			.FixedAlignment(GRDOWNCAR_MAKER) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'メーカー
			.FixedAlignment(GRDOWNCAR_MODEL) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '機種
			.FixedAlignment(GRDOWNCAR_TYPE) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'タイプ
			.FixedAlignment(GRDOWNCAR_CLR) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'カラー
			.FixedAlignment(GRDOWNCAR_YEAR) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '年式
			.FixedAlignment(GRDOWNCAR_FRM) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'フレームナンバー
			.FixedAlignment(GRDOWNCAR_REGNO) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '登録番号
			.FixedAlignment(GRDOWNCAR_MOTLMT) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '車検期限
			.FixedAlignment(GRDOWNCAR_CALLMT) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '自賠責期限
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'テキスト表示位置(列単位)
			.ColAlignment(GRDOWNCAR_BUYDATE) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'お買上日
			.ColAlignment(GRDOWNCAR_MAKER) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'メーカー
			.ColAlignment(GRDOWNCAR_MODEL) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '機種
			.ColAlignment(GRDOWNCAR_TYPE) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'タイプ
			.ColAlignment(GRDOWNCAR_CLR) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'カラー
			.ColAlignment(GRDOWNCAR_YEAR) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '年式
			.ColAlignment(GRDOWNCAR_FRM) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'フレームナンバー
			.ColAlignment(GRDOWNCAR_REGNO) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '登録番号
			.ColAlignment(GRDOWNCAR_MOTLMT) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '車検期限
			.ColAlignment(GRDOWNCAR_CALLMT) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '自賠責期限
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'カラムタイトル設定
            .TextMatrix(0, GRDOWNCAR_BUYDATE) = "お買上日" 'お買上日
            .TextMatrix(0, GRDOWNCAR_MAKER) = "メーカー" 'メーカー
            .TextMatrix(0, GRDOWNCAR_MODEL) = "機種" '機種
            .TextMatrix(0, GRDOWNCAR_TYPE) = "タイプ" 'タイプ
            .TextMatrix(0, GRDOWNCAR_CLR) = "カラー" 'カラー
            .TextMatrix(0, GRDOWNCAR_YEAR) = "年式" '年式
            .TextMatrix(0, GRDOWNCAR_FRM) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ" 'フレームナンバー
            .TextMatrix(0, GRDOWNCAR_REGNO) = "登録番号" '登録番号
            .TextMatrix(0, GRDOWNCAR_MOTLMT) = "車検期限" '車検期限
            .TextMatrix(0, GRDOWNCAR_CALLMT) = "自賠責期限" '自賠責期限
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
			'非表示項目の設定(True=非表示)
			.ColHidden(GRDOWNCAR_FRMHED) = True
			.ColHidden(GRDOWNCAR_FRMNO) = True
			.ColHidden(GRDOWNCAR_LUPDATE) = True
			'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
			Call MoveFirstCell(TDBGrid1)
			
		End With
		
		'接触履歴（お客様）ＤＢグリット設定
		
		If objCntHstCstRst.RecordCount > 0 Then
			ret = ZZ00_com.com_initFlexGrid(TDBGrid2, 10, objCntHstCstRst.RecordCount + 1, 0, 1)
			TDBGrid2.VirtualData = False
			TDBGrid2.DataSource = objCntHstCstRst
			TDBGrid2.DataSource = Nothing
			
			'全ての読み込んだ行に"読込"マークをつける
			
			For i = 1 To TDBGrid2.Rows - 1
				TDBGrid2.RowData(i) = VSFlex7L.RowStatusSettings.flexrsUpdated
			Next
			
			Call setSesyokuJiyu(2)
			TDBGrid2.ColComboList(2) = ComboJiyuu
			TDBGrid2.ShowComboButton = True
			TDBGrid2.ColDataType(9) = VSFlex7L.DataTypeSettings.flexDTString
			TDBGrid2.ColComboList(9) = "#" & "10" & ";" & "見積" & "|" & "#" & "11" & ";" & "成約" & "|" & "#" & "12" & ";" & "売上" & "|" & "#" & "20" & ";" & "見積" & "|" & "#" & "21" & ";" & "受付" & "|" & "#" & "22" & ";" & "売上" & "|" & "#" & "32" & ";" & "クイック" & "|" & "#" & "42" & ";" & "自賠責" & "|" & "#" & "13" & ";" & "見積取消" & "|" & "#" & "14" & ";" & "成約取消" & "|" & "#" & "15" & ";" & "売上取消" & "|" & "#" & "23" & ";" & "見積取消" & "|" & "#" & "24" & ";" & "受付取消" & "|" & "#" & "25" & ";" & "売上取消" & "|"
			objCntHstCstRst.MoveFirst()
			
			For i = 1 To objCntHstCstRst.RecordCount
				'商談ステータスの設定
				If objCntHstCstRst.Fields("bsn_statcd").Value <> "" Or IsNull6(objCntHstCstRst.Fields("bsn_statcd").Value) = False Then
					status_cd = objCntHstCstRst.Fields("bsn_statcd").Value
					Call setValItmBusSts(status_cd, status_nm)
					If status_nm = "" Then
						
					Else
                        TDBGrid2.TextMatrix(i, 9) = status_nm
					End If
				Else
					
				End If
				
				'接触事由の設定
                TDBGrid2.TextMatrix(i, 2) = objCntHstCstRst.Fields("cntcause_cd").Value.ToString
				
				objCntHstCstRst.MoveNext()
			Next
			
			cmdCstDel.Enabled = True
		Else
			ret = ZZ00_com.com_initFlexGrid(TDBGrid2, 10, 1, 0, 1)
			TDBGrid2.VirtualData = False
			TDBGrid2.DataSource = objCntHstCstRst
			TDBGrid2.DataSource = Nothing
			Call setSesyokuJiyu(2)
			TDBGrid2.ColComboList(2) = ComboJiyuu
			cmdCstDel.Enabled = False
		End If
		With TDBGrid2
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7L.EditableSettings.flexEDKbdMouse
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(1) = "yyyy/mm/dd"
            '.ColWidth(1) = 1200
            '.ColWidth(2) = 1500
            '.ColWidth(3) = 6100
            '.ColWidth(4) = 1100
            '.ColWidth(9) = 800
            .ColWidth(1) = .Width * (10 / 103)
            .ColWidth(2) = .Width * (15 / 103)
            .ColWidth(3) = .Width * (56 / 103)
            .ColWidth(4) = .Width * (11 / 103)
            .ColWidth(9) = .Width * (8 / 103)

			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(9) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(9) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "接触事由"
            .TextMatrix(0, 3) = "接触内容"
            .TextMatrix(0, 4) = "ご商談番号"
            .TextMatrix(0, 9) = "ｽﾃｰﾀｽ"
			
			.ColHidden(0) = True '接触履歴番号
			.ColHidden(6) = True '削除フラグ
			.ColHidden(7) = True '登録区分コード
			.ColHidden(8) = True 'お客様コード
			.ColHidden(5) = True 'ｽﾃｰﾀｽ
			
			Call MoveFirstCell(TDBGrid2)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
		
		'接触履歴（車両）ＤＢグリット設定
		
		If objCntHstCarRst.RecordCount > 0 Then
			
			ret = ZZ00_com.com_initFlexGrid(TDBGrid3, 15, objCntHstCarRst.RecordCount + 1, 0, 1)
			TDBGrid3.VirtualData = False
			TDBGrid3.DataSource = objCntHstCarRst
			TDBGrid3.DataSource = Nothing
			
			'全ての読み込んだ行に"読込"マークをつける
			For i = 1 To TDBGrid3.Rows - 1
				TDBGrid3.RowData(i) = VSFlex7L.RowStatusSettings.flexrsUpdated
			Next
			
			Call setValItmMdlTypFrm(2)
			TDBGrid3.ColComboList(2) = ComboKiType
			TDBGrid3.ColDataType(13) = VSFlex7L.DataTypeSettings.flexDTString
			TDBGrid3.ColComboList(13) = "#" & "10" & ";" & "見積" & "|" & "#" & "11" & ";" & "成約" & "|" & "#" & "12" & ";" & "売上" & "|" & "#" & "20" & ";" & "見積" & "|" & "#" & "21" & ";" & "受付" & "|" & "#" & "22" & ";" & "売上" & "|" & "#" & "32" & ";" & "クイック" & "|" & "#" & "42" & ";" & "自賠責" & "|" & "#" & "13" & ";" & "見積取消" & "|" & "#" & "14" & ";" & "成約取消" & "|" & "#" & "15" & ";" & "売上取消" & "|" & "#" & "23" & ";" & "見積取消" & "|" & "#" & "24" & ";" & "受付取消" & "|" & "#" & "25" & ";" & "売上取消" & "|"
			
			objCntHstCarRst.MoveFirst()
			For i = 1 To objCntHstCarRst.RecordCount
				If objCntHstCarRst.Fields("bsn_statcd").Value <> "" Or IsNull6(objCntHstCarRst.Fields("bsn_statcd").Value) = False Then
					status_cd = objCntHstCarRst.Fields("bsn_statcd").Value
					Call setValItmBusSts(status_cd, status_nm)
					If status_nm = "" Then
						
					Else
                        TDBGrid3.TextMatrix(i, 13) = status_nm
					End If
				Else
					
				End If
				'機種タイプの設定
                TDBGrid3.TextMatrix(i, 2) = objCntHstCarRst.Fields("gds_mdltypenm").Value
				objCntHstCarRst.MoveNext()
			Next
			
			cmdCarDel.Enabled = True
		Else
			ret = ZZ00_com.com_initFlexGrid(TDBGrid3, 14, 1, 0, 1)
			TDBGrid3.VirtualData = False
			TDBGrid3.DataSource = objCntHstCarRst
			TDBGrid3.DataSource = Nothing
			Call setValItmMdlTypFrm(2)
			TDBGrid3.ColComboList(2) = ComboKiType
			'削除ボタン設定
			cmdCarDel.Enabled = False
		End If
		With TDBGrid3
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7L.EditableSettings.flexEDKbdMouse
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(1) = "yyyy/mm/dd"
			
            '.ColWidth(1) = 1200
            '.ColWidth(2) = 1600
            '.ColWidth(5) = 1200
            '.ColWidth(6) = 700
            '.ColWidth(7) = 4100
            '.ColWidth(8) = 1100
            '.ColWidth(13) = 800
            .ColWidth(1) = .Width * (10 / 103)
            .ColWidth(2) = .Width * (18 / 103)
            .ColWidth(5) = .Width * (12 / 103)
            .ColWidth(6) = .Width * (7 / 103)
            .ColWidth(7) = .Width * (34 / 103)
            .ColWidth(8) = .Width * (11 / 103)
            .ColWidth(13) = .Width * (8 / 103)

			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '表示用ステータス
			
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "商品機種-ﾀｲﾌﾟ"
            .TextMatrix(0, 5) = "走行距離(km)"
            .TextMatrix(0, 6) = "区分"
            .TextMatrix(0, 7) = "内容"
            .TextMatrix(0, 8) = "ご商談番号"
            .TextMatrix(0, 13) = "ｽﾃｰﾀｽ"
			
			.ColHidden(0) = True '番号
			.ColHidden(3) = True 'フレームナンバーHEAD
			.ColHidden(4) = True 'フレームナンバー
			.ColHidden(10) = True '登録区分コード
			.ColHidden(11) = True '履歴区分コード
			.ColHidden(12) = True '削除フラグ
			.ColHidden(9) = True 'ステータス
			.ColHidden(14) = True 'ステータス
			
			Call MoveFirstCell(TDBGrid3)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
		
		'家族・グループＤＢグリット設定
		If objFmlGrpRst.RecordCount > 0 Then
            ret = ZZ00_com.com_initFlexGrid(TDBGrid4, 27, objFmlGrpRst.RecordCount + 1, 0, 1)
			TDBGrid4.DataSource = objFmlGrpRst
			
			cmdFmyDel.Enabled = True
			cmdFmySel.Enabled = True
		Else
			ret = ZZ00_com.com_initFlexGrid(TDBGrid4, 26, 1, 0, 1)
			cmdFmyDel.Enabled = False
			cmdFmySel.Enabled = False
		End If
		With TDBGrid4
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			'///// 2002/06/13 HIT2-0036故障対応-S /////
			'ソート処理の許可および画面の非同期設定
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			'///// 2002/06/13 HIT2-0036故障対応-E /////
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			
            '.ColWidth(0) = 2800
            '.ColWidth(5) = 4000
            '.ColWidth(6) = 3900
            .ColWidth(0) = .Width * (27 / 103)
            .ColWidth(5) = .Width * (37 / 103)
            .ColWidth(6) = .Width * (36 / 103)

			.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 0) = "お客様コード"
            .TextMatrix(0, 5) = "お客様姓"
            .TextMatrix(0, 6) = "お客様名"
			
			.ColHidden(1) = True
			.ColHidden(2) = True
			.ColHidden(3) = True
			.ColHidden(4) = True
			.ColHidden(7) = True
			.ColHidden(8) = True
			.ColHidden(9) = True
			.ColHidden(10) = True
			.ColHidden(11) = True
			.ColHidden(12) = True
			.ColHidden(13) = True
			.ColHidden(14) = True
			.ColHidden(15) = True
			.ColHidden(16) = True
			.ColHidden(17) = True
			.ColHidden(18) = True
			.ColHidden(19) = True
			.ColHidden(20) = True
			.ColHidden(21) = True
			.ColHidden(22) = True
			.ColHidden(23) = True
			.ColHidden(24) = True
			.ColHidden(25) = True
            .ColHidden(26) = True

			Call MoveFirstCell(TDBGrid4)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
		
		'/////////////////////////2002/02/12修正////////////////////////////
		'所有者履歴番号を削除対象データのキーとするため非表示項目として追加する
		'排他チェックのため最終更新日時を非表示項目として追加する
		'大沼広志
		
		'前有車一覧ＤＢグリット設定
		If objOwnCarBefRst.RecordCount > 0 Then
            ret = ZZ00_com.com_initFlexGrid(TDBGrid5, 10, objOwnCarBefRst.RecordCount + 1, 0, 1)
			TDBGrid5.DataSource = objOwnCarBefRst
			'削除ボタンの制御
			cmddel.Enabled = True
		Else
            ret = ZZ00_com.com_initFlexGrid(TDBGrid5, 10, 1, 0, 1)
			'削除ボタンの制御
			cmddel.Enabled = False
		End If
		With TDBGrid5
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			'///// 2002/06/13 HIT2-0036故障対応-S /////
			'ソート処理の許可および画面の非同期設定
			'        .ExplorerBar = flexExNone
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			'///// 2002/06/13 HIT2-0036故障対応-E /////
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(0) = "yyyy/mm/dd"
			.ColFormat(1) = "yyyy/mm/dd"
			
			.ColWidth(0) = .Width / 8.3
			.ColWidth(1) = .Width / 8.3
			.ColWidth(2) = .Width / 8.3
			.ColWidth(3) = .Width / 8.3
			.ColWidth(4) = .Width / 8.3
			.ColWidth(5) = .Width / 8.3
			.ColWidth(6) = .Width / 8.3
			.ColWidth(7) = .Width / 8.3
			.ColHidden(8) = True '所有者履歴番号
			.ColHidden(9) = True '最終更新日時
			
			'///////////////////////////////////////////////////////////////////
			
			.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 0) = "保有開始年月日"
            .TextMatrix(0, 1) = "保有終了年月日"
            .TextMatrix(0, 2) = "メーカー"
            .TextMatrix(0, 3) = "機種"
            .TextMatrix(0, 4) = "タイプ"
            .TextMatrix(0, 5) = "カラー"
            .TextMatrix(0, 6) = "年式"
            .TextMatrix(0, 7) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
			
			Call MoveFirstCell(TDBGrid5)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
		
		mDeletedGridData = Nothing
		mDeletedGridData = New Collection()
		mDeletedGridData2 = Nothing
		mDeletedGridData2 = New Collection()
		mDeletedGridData3 = Nothing
		mDeletedGridData3 = New Collection()
		
	End Sub

	'----------------------------------------------------------
	' 概要          会員情報初期設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' P_PsnCoFlg    I     Integer      0:個人会員 1:法人会員
	' 戻値          なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Private Sub KJ01_setPsnCombr(ByRef P_PsnCoFlg As Short)
		
		On Error Resume Next
		Err.Clear()

		If P_PsnCoFlg = 0 Then
			With grdPsnMbr
				.Col = 1
				.Row = 1
				.Cols = 6
				.FixedCols = 1
				.Rows = 6
				.FixedRows = 1
				.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridExplorer
				.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
				.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExNone
				.ForeColorSel = Color.Black 
				.BackColor = Color.White 
				.BackColorSel = FromOleColor6(&HE0E0E0)
				.BackColorAlternate = FromOleColor6(&HFFC0C0)
				.GridLines = VSFlex7L.GridStyleSettings.flexGridFlatVert
				.GridColor = Color.Blue 
				.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridFlat
				.GridColorFixed = Color.Blue 
				.AllowSelection = False
                '.ColWidth(0) = 880
                '.ColWidth(1) = 1900
                '.ColWidth(2) = 1900
                '.ColWidth(3) = 1900
                '.ColWidth(4) = 1900
                '.ColWidth(5) = 1900
                .ColWidth(0) = .Width * (10 / 103)
                .ColWidth(1) = .Width * (18 / 103)
                .ColWidth(2) = .Width * (18 / 103)
                .ColWidth(3) = .Width * (18 / 103)
                .ColWidth(4) = .Width * (18 / 103)
                .ColWidth(5) = .Width * (18 / 103)
                '行高が画面サイズ変更時に更新されないことがあるため、常にTDBGrid1に合わせる
                CType(grdPsnMbr, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize = _
                    CType(TDBGrid1, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize

				.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				
                .TextMatrix(0, 1) = "１"
                .TextMatrix(0, 2) = "２"
                .TextMatrix(0, 3) = "３"
                .TextMatrix(0, 4) = "４"
                .TextMatrix(0, 5) = "５"

                .TextMatrix(1, 0) = "会員種類"
                .TextMatrix(2, 0) = "会員区分"
                .TextMatrix(3, 0) = "会員番号"
                .TextMatrix(4, 0) = "登録日"
                .TextMatrix(5, 0) = "有効期限"
				
			End With
			
			Call MoveFirstCell(grdPsnMbr)
		Else
			With grdCoMbr
				.Col = 1
				.Row = 1
				.Cols = 6
				.FixedCols = 1
				.Rows = 6
				.FixedRows = 1
				.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridExplorer
				.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
				.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExNone
				.ForeColorSel = Color.Black 
				.BackColor = Color.White 
				.BackColorSel = FromOleColor6(&HE0E0E0)
				.BackColorAlternate = FromOleColor6(&HFFC0C0)
				.GridLines = VSFlex7L.GridStyleSettings.flexGridFlatVert
				.GridColor = Color.Blue 
				.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridFlat
				.GridColorFixed = Color.Blue 
				.AllowSelection = False
                '.ColWidth(0) = 880
                '.ColWidth(1) = 1900
                '.ColWidth(2) = 1900
                '.ColWidth(3) = 1900
                '.ColWidth(4) = 1900
                '.ColWidth(5) = 1900
                .ColWidth(0) = .Width * (10 / 103)
                .ColWidth(1) = .Width * (18 / 103)
                .ColWidth(2) = .Width * (18 / 103)
                .ColWidth(3) = .Width * (18 / 103)
                .ColWidth(4) = .Width * (18 / 103)
                .ColWidth(5) = .Width * (18 / 103)
                '行高が画面サイズ変更時に更新されないことがあるため、常にTDBGrid1に合わせる
                CType(grdCoMbr, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize = _
                    CType(TDBGrid1, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize

				.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
				.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
				
                .TextMatrix(0, 1) = "１"
                .TextMatrix(0, 2) = "２"
                .TextMatrix(0, 3) = "３"
                .TextMatrix(0, 4) = "４"
                .TextMatrix(0, 5) = "５"

                .TextMatrix(1, 0) = "会員種類"
                .TextMatrix(2, 0) = "会員区分"
                .TextMatrix(3, 0) = "会員番号"
                .TextMatrix(4, 0) = "登録日"
                .TextMatrix(5, 0) = "有効期限"
				
				Call MoveFirstCell(grdCoMbr)
				
			End With
		End If
		
	End Sub

	'----------------------------------------------------------
	' 概要          法人担当者情報初期設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Private Sub KJ01_setCoPic()
		
		On Error Resume Next
		Err.Clear()

		With grdCoPic
			.AllowSelection = False
			.Col = 1
			.Row = 1
			.Cols = 4
			.FixedCols = 1
			.Rows = 7
			.FixedRows = 1
			.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridExplorer
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExNone
			.ForeColorSel = Color.Black 
			.BackColor = Color.White 
			.BackColorSel = FromOleColor6(&HE0E0E0)
			.BackColorAlternate = FromOleColor6(&HFFC0C0)
			.GridLines = VSFlex7L.GridStyleSettings.flexGridFlatVert
			.GridColor = Color.Blue 
			.GridLinesFixed = VSFlex7L.GridStyleSettings.flexGridFlat
			.GridColorFixed = Color.Blue 
			'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            '.ColWidth(0) = 1100
			'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            '.ColWidth(1) = 3000
            '.ColWidth(2) = 3000
            '.ColWidth(3) = 3000
            .ColWidth(0) = .Width * (10 / 103)
            .ColWidth(1) = .Width * (30 / 103)
            .ColWidth(2) = .Width * (30 / 103)
            .ColWidth(3) = .Width * (30 / 103)
            '行高が画面サイズ変更時に更新されないことがあるため、常にTDBGrid1に合わせる
            CType(grdCoPic, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize = _
                CType(TDBGrid1, C1.Win.C1FlexGrid.C1FlexGrid).Rows.DefaultSize

			.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
            .TextMatrix(0, 1) = "担当者１"
            .TextMatrix(0, 2) = "担当者２"
            .TextMatrix(0, 3) = "担当者３"

            .TextMatrix(1, 0) = "部門名"
            .TextMatrix(2, 0) = "担当者名"
            .TextMatrix(3, 0) = "電話番号１"
            .TextMatrix(4, 0) = "電話番号２"
            .TextMatrix(5, 0) = "E-mail"
            .TextMatrix(6, 0) = "メモ"
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
			Call MoveFirstCell(grdCoPic)
			
		End With
		
	End Sub

	'----------------------------------------------------------
	' 概要          法人会員コンボ修正前設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Private Sub grdCoMbr_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdCoMbr.BeforeEdit

		On Error Resume Next
		Err.Clear()

		With grdCoMbr
			
			'ＥｄｉｔＭａｓｋの初期化
			.EditMask = vbNullString
			
			'列
			Select Case Row
					
					'会員種類
                Case 1
                    If .ComboList(Row, Col) <> ComboMbrGP Then
                        .ComboList(Row, Col) = ComboMbrGP
                    End If
                    '.EditMaxLength = 30

                    '会員区分
				Case 2
                    '.EditMaxLength = 30
                    If .Item(1, Col) = vbNullString OrElse .Item(1, Col) = "Null" Then
                        If .ComboList(Row, Col) <> vbNullString Then
                            .ComboList(Row, Col) = vbNullString
                        End If

                        If Not .TextMatrix(2, Col) = vbNullString Then
                            .TextMatrix(2, Col) = vbNullString
                        End If
                        Cancel = True
                    Else

                        '会員区分テーブルグリッドコンボ設定
                        Call KJ01_setGrdMbrType(Col)
                        If .ComboList(Row, Col) Is vbNullString OrElse .ComboList(Row, Col) <> ComboMbrCD Then
                            .ComboList(Row, Col) = ComboMbrCD
                        End If
                    End If

                    '会員番号
                Case 3
                    '.ComboList = vbNullString
                    '.EditMaxLength = 20

                    '登録日,有効期限
                Case 4 To 5
                    '.ComboList = vbNullString
                    .EditMask = "9999/99/99"

            End Select
			
            'IMEオフ
            .ImeMode = Windows.Forms.ImeMode.Off

        End With

	End Sub

	'----------------------------------------------------------
	' 概要          法人会員コンボ修正後設定
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/15
	'----------------------------------------------------------
	Private Sub grdCoMbr_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdCoMbr.AfterEdit

		On Error Resume Next
		Err.Clear()

		With grdCoMbr
			
			'列
			Select Case Row
					
					'会員種類
				Case 1
					
					'選択された時
                    If Not .Item(Row, Col) Is vbNullString Then

                        '会員区分テーブルグリッドコンボ設定
                        If .Item(Row, Col) = "Null" Then
                            L_MbrGP(Col) = 0
                        Else
                            L_MbrGP(Col) = .Item(Row, Col)
                        End If
                        L_MbrCD(Col) = 0
                        .Item(2, Col) = vbNullString
                    End If
					
					'会員区分
				Case 2
					If .ComboList(Row,Col) = vbNullString Then
						
                        '.TextMatrix(Row, Col) = 0
					Else
                        If .Item(Row, Col) = "Null" Then
                            L_MbrCD(Col) = 0
                        Else
                            L_MbrCD(Col) = .Item(Row, Col)
                        End If
						
					End If

                    '会員番号
                Case 3
                    If LenB(.Item(Row, Col).ToString) > 20 Then
                        .Item(Row, Col) = LeftB(.Item(Row, Col).ToString, 20)
                    End If

                    '登録日,有効期限
                Case 4 To 5

                    If IsDate6(Format6(.TextMatrix(Row, Col), "yyyy/mm/dd")) = False Then
                        .TextMatrix(Row, Col) = vbNullString
                    End If

                Case Else

            End Select
			
		End With
		
	End Sub

    'modified yukuta start
    'グリッドのソート機能を使用するため削除
    ''--------------------------------------
    ''概要
    ''   接触履歴一覧ＨｅａｄＣｌｉｃｋイベント
    ''担当者
    ''   小岩　貴志
    ''ﾊﾟﾗﾒｰﾀ
    ''   なし
    '' 戻値          なし
    ''履歴
    ''   2001/09/13  新規作成
    ''--------------------------------------
    'Private Sub TDBGrid2_Click() Handles TDBGrid2.Click6

    '	On Error Resume Next
    '	Err.Clear()

    '	If TDBGrid2.MouseRow <> 0 Then
    '		Exit Sub
    '	End If

    '	'************************************************************************
    '	''ＤＢグリットソート処理
    '	'************************************************************************
    '	TDBGrid2.Visible = False
    '	With objCntHstCstRst
    '		If .RecordCount <> 0 Then

    '			Select Case TDBGrid2.Col

    '					'日付
    '				Case 1
    '					.Sort = IIf(CShort(.Sort = "cst_cntdate ASC"), "cst_cntdate DESC", "cst_cntdate ASC")

    '					'接触事由
    '				Case 2
    '					.Sort = IIf(CShort(.Sort = "cntcause_cd ASC"), "cntcause_cd DESC", "cntcause_cd ASC")

    '					'接触内容
    '				Case 3
    '					.Sort = IIf(CShort(.Sort = "cntcause ASC"), "cntcause DESC", "cntcause ASC")

    '					'ご商談番号
    '				Case 4
    '					.Sort = IIf(CShort(.Sort = "bsn_cd ASC"), "bsn_cd DESC", "bsn_cd ASC")

    '					'ステータス
    '				Case 5
    '					.Sort = IIf(CShort(.Sort = "bsn_statcd ASC"), "bsn_statcd DESC", "bsn_statcd ASC")

    '			End Select

    '			TDBGrid2.ColWidth(1) = 1000
    '			TDBGrid2.ColWidth(2) = 3300
    '			TDBGrid2.ColWidth(3) = 4500
    '			TDBGrid2.ColWidth(4) = 1200
    '			TDBGrid2.ColWidth(9) = 700
    '			TDBGrid2.Visible = True

    '			.MoveFirst()

    '		End If
    '	End With
    '	TDBGrid2.Visible = True

    'End Sub

    '   '--------------------------------------
    '   '概要
    '   '   接触履歴一覧（車両）ＨｅａｄＣｌｉｃｋイベント
    '   '担当者
    '   '   小岩　貴志
    '   'ﾊﾟﾗﾒｰﾀ
    '   '   なし
    '   ' 戻値          なし
    '   '履歴
    '   '   2001/09/14  新規作成
    '   '--------------------------------------
    'Private Sub TDBGrid3_Click() Handles TDBGrid3.Click6

    '	On Error Resume Next
    '	Err.Clear()

    '	If TDBGrid3.MouseRow <> 0 Then
    '		Exit Sub
    '	End If

    '	'************************************************************************
    '	''ＤＢグリットソート処理
    '	'************************************************************************
    '	TDBGrid3.Visible = False
    '	With objCntHstCarRst
    '		If .RecordCount <> 0 Then

    '			Select Case TDBGrid3.Col

    '					'日付
    '				Case 1
    '					.Sort = IIf(CShort(.Sort = "gds_hstdate ASC"), "gds_hstdate DESC", "gds_hstdate ASC")

    '					'商品機種－タイプ
    '				Case 2
    '					.Sort = IIf(CShort(.Sort = "gds_mdltypenm ASC"), "gds_mdltypenm DESC", "gds_mdltypenm ASC")

    '					'走行距離
    '				Case 5
    '					.Sort = IIf(CShort(.Sort = "gds_milarge ASC"), "gds_milarge DESC", "gds_milarge ASC")

    '					'履歴区分内容
    '				Case 6
    '					.Sort = IIf(CShort(.Sort = "gds_hsttype ASC"), "gds_hsttype DESC", "gds_hsttype ASC")

    '					'履歴内容
    '				Case 7
    '					.Sort = IIf(CShort(.Sort = "gds_hst ASC"), "gds_hst DESC", "gds_hst ASC")

    '					'ご商談番号
    '				Case 8
    '					.Sort = IIf(CShort(.Sort = "bsn_cd ASC"), "bsn_cd DESC", "bsn_cd ASC")

    '					'ステータス
    '				Case 9
    '					.Sort = IIf(CShort(.Sort = "bsn_statcd ASC"), "bsn_statcd DESC", "bsn_statcd ASC")

    '			End Select

    '			TDBGrid3.ColWidth(1) = 1200
    '			TDBGrid3.ColWidth(2) = 1600
    '			TDBGrid3.ColWidth(5) = 1200
    '			TDBGrid3.ColWidth(6) = 700
    '			TDBGrid3.ColWidth(7) = 4100
    '			TDBGrid3.ColWidth(8) = 1200
    '			TDBGrid3.ColWidth(13) = 700
    '			TDBGrid3.Visible = True
    '			.MoveFirst()
    '		End If
    '	End With
    '	TDBGrid3.Visible = True

    'End Sub
    'modified yukuta end

	'----------------------------------------------------------
	' 概要          法人会員フレキシブルグリットキーダウンエディットイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/12
	'----------------------------------------------------------
	Private Sub grdCoMbr_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdCoMbr.KeyDownEdit
		
		On Error Resume Next
		Err.Clear()

		If KeyCode = VBRUN.KeyCodeConstants.vbKeyDelete Then
			
            grdCoMbr.TextMatrix(Row, Col) = Null6
			
		End If
		
	End Sub

	'----------------------------------------------------------
	' 概要          個人会員コンボ修正前設定
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Sub grdPsnMbr_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdPsnMbr.BeforeEdit
		
		On Error Resume Next
		Err.Clear()

		With grdPsnMbr
			
			'ＥｄｉｔＭａｓｋの初期化
			.EditMask = vbNullString
			
			'列
			Select Case Row
					
				Case 1
                    '.EditMaxLength = 30
                    If .ComboList(Row, Col) <> ComboMbrGP Then
                        .ComboList(Row, Col) = ComboMbrGP
                    End If

					'会員区分
				Case 2
                    '.EditMaxLength = 30
                    If .Item(1, Col) = vbNullString OrElse .Item(1, Col) = "Null" Then
                        If .ComboList(Row, Col) <> vbNullString Then
                            .ComboList(Row, Col) = vbNullString
                        End If

                        If Not .TextMatrix(2, Col) = vbNullString Then
                            .TextMatrix(2, Col) = vbNullString
                        End If
                        Cancel = True
                    Else
                        '会員区分テーブルグリッドコンボ設定
                        Call KJ01_setGrdMbrType(Col)
                        If .ComboList(Row, Col) Is vbNullString OrElse .ComboList(Row, Col) <> ComboMbrCD Then
                            .ComboList(Row, Col) = ComboMbrCD
                        End If
                    End If

                    '会員番号
				Case 3
                    '.ComboList = vbNullString
                    '.EditMaxLength = 20

					'登録日,有効期限
				Case 4 To 5
                    '.ComboList = vbNullString
					.EditMask = "9999/99/99"
					
			End Select
			
            'IMEオフ
            .ImeMode = Windows.Forms.ImeMode.Off

        End With
		
	End Sub

	'----------------------------------------------------------
	' 概要          担当者フレキシブルグリットＢｅｆｏｒｅＥｄｉｔイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/11
	'----------------------------------------------------------
	Private Sub grdCoPic_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdCoPic.BeforeEdit

		On Error Resume Next
		Err.Clear()

		With grdCoPic
			
			'ＥｄｉｔＭａｓｋの初期化
			.EditMask = vbNullString
			
			'列
			Select Case Row
					
					'部門名、担当者
				Case 1 To 2
                    '.EditMaxLength = 40
					'日本語モードにする
                    'Call ZZ00_com.com_FepSet(grdCoPic.hWnd, 1)
                    .ImeMode = Windows.Forms.ImeMode.Hiragana

					'電話番号１、電話番号２
				Case 3 To 4
                    '.EditMaxLength = 15
					.EditMask = "###############"
					'日本語モードにする
                    'Call ZZ00_com.com_FepSet(grdCoPic.hWnd, 3)
                    .ImeMode = Windows.Forms.ImeMode.Off
					
					'Ｅメールアドレス
				Case 5
                    '.EditMaxLength = 100
					'日本語モードにする
                    'Call ZZ00_com.com_FepSet(grdCoPic.hWnd, 3)
                    .ImeMode = Windows.Forms.ImeMode.Off
					
					'メモ
				Case 6
                    '.EditMaxLength = 60
					'日本語モードにする
                    'Call ZZ00_com.com_FepSet(grdCoPic.hWnd, 1)
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
					
			End Select

        End With
		
	End Sub

	'----------------------------------------------------------
	' 概要          担当者フレキシブルグリットアフターエディットイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/14
	'----------------------------------------------------------
	Private Sub grdCoPic_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdCoPic.AfterEdit

		On Error Resume Next
		Err.Clear()
		
		Dim strTelNum As String = "" '電話番号

        Select Case Row

            '部門名、担当者
            Case 1, 2
                If LenB(grdCoPic.Item(Row, Col).ToString) > 40 Then
                    grdCoPic.Item(Row, Col) = LeftB(grdCoPic.Item(Row, Col).ToString, 40)
                End If

                '電話番号
            Case 3, 4

                strTelNum = Trim(grdCoPic.TextMatrix(Row, Col))
                If ZZ00_com.com_chkTelNo(strTelNum) = 2 Then
                    grdCoPic.TextMatrix(Row, Col) = vbNullString
                Else
                    grdCoPic.TextMatrix(Row, Col) = strTelNum
                End If

                If LenB(grdCoPic.Item(Row, Col).ToString) > 15 Then
                    grdCoPic.Item(Row, Col) = LeftB(grdCoPic.Item(Row, Col).ToString, 15)
                End If

                'Ｅメールアドレス
            Case 5
                If LenB(grdCoPic.Item(Row, Col).ToString) > 100 Then
                    grdCoPic.Item(Row, Col) = LeftB(grdCoPic.Item(Row, Col).ToString, 100)
                End If

                'メモ
            Case 6
                If LenB(grdCoPic.Item(Row, Col).ToString) > 60 Then
                    grdCoPic.Item(Row, Col) = LeftB(grdCoPic.Item(Row, Col).ToString, 60)
                End If

        End Select

    End Sub

	'----------------------------------------------------------
	' 概要          担当者フレキシブルグリットアフターローカラムチェンジイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/14
	'----------------------------------------------------------
	Private Sub grdCoPic_AfterRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer) Handles grdCoPic.AfterRowColChange
		
        mE_Address = Trim(grdCoPic.TextMatrix(5, NewCol))
		
	End Sub

	'----------------------------------------------------------
	' 概要          担当者フレキシブルグリットキーダウンエディットイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/12
	'----------------------------------------------------------
	Private Sub grdCoPic_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdCoPic.KeyDownEdit
		
		On Error Resume Next
		Err.Clear()

		If KeyCode = VBRUN.KeyCodeConstants.vbKeyDelete Then
			
            grdCoPic.TextMatrix(Row, Col) = Null6
			
		End If
		
	End Sub

	'----------------------------------------------------------
	' 概要          個人会員コンボ修正後設定
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
    Private Sub grdPsnMbr_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdPsnMbr.AfterEdit

        On Error Resume Next
        Err.Clear()

        With grdPsnMbr

            '列
            Select Case Row

                '会員種類
                Case 1

                    '選択された時
                    If Not .Item(Row, Col) Is vbNullString Then

                        '会員区分テーブルグリッドコンボ設定
                        If .Item(Row, Col) = "Null" Then
                            L_MbrGP(Col) = 0
                        Else
                            L_MbrGP(Col) = .Item(Row, Col)
                        End If
                        L_MbrCD(Col) = 0
                        .Item(2, Col) = vbNullString
                    End If

                    '会員区分
                Case 2
                    If .ComboList(Row, Col) = vbNullString Then

                        '.TextMatrix(Row, Col) = 0
                    Else
                        If .Item(Row, Col) = "Null" Then
                            L_MbrCD(Col) = 0
                        Else
                            L_MbrCD(Col) = .Item(Row, Col)
                        End If

                    End If

                    '会員番号
                Case 3
                    If LenB(.Item(Row, Col).ToString) > 20 Then
                        .Item(Row, Col) = LeftB(.Item(Row, Col).ToString, 20)
                    End If

                    '登録日,有効期限
                Case 4 To 5

                    If IsDate6(Format6(.TextMatrix(Row, Col), "yyyy/mm/dd")) = False Then
                        .TextMatrix(Row, Col) = vbNullString

                    End If

                Case Else

            End Select

        End With

    End Sub

	'----------------------------------------------------------
	' 概要          個人会員フレキシブルグリットキーダウンエディットイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Sub grdPsnMbr_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdPsnMbr.KeyDownEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdPsnMbr
			
			'ＥｄｉｔＭａｓｋの初期化
			
			'列
			Select Case Row
					
					'会員種類
				Case 1
                    '.EditMaxLength = 30
                    If .ComboList(Row, Col) <> ComboMbrGP Then
                        .ComboList(Row, Col) = ComboMbrGP
                    End If
                    '会員区分
                Case 2
                    '.EditMaxLength = 30
                    If .Item(1, Col) = vbNullString Then
                        If Not .ComboList(Row, Col) = vbNullString Then
                            .ComboList(Row, Col) = vbNullString
                        End If
                        If Not .TextMatrix(2, Col) = vbNullString Then
                            .TextMatrix(2, Col) = vbNullString
                        End If
                        KeyCode = 0
                    Else
                        '会員区分テーブルグリッドコンボ設定
                        Call KJ01_setGrdMbrType(Col)
                        If Not .ComboList(Row, Col) = ComboMbrCD Then
                            .ComboList(Row, Col) = ComboMbrCD
                        End If
                    End If

            End Select
			
		End With
		
	End Sub

	'----------------------------------------------------------
	' 概要          グリッドコンボ設定
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               CstCD   :   お客様コード
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/29
	'----------------------------------------------------------
	Private Function KJ01_setGrdCombo() As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "SELECT mbrknd_cd, mbrknd_nm FROM MTB_MBRKND WHERE del_flg = 0 ORDER BY dsp_num" 'SQL文
		Dim intRtn As Short = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec) 'Err.no

		'----- 会員種類情報 -----
		'Recordset呼び出し
		
		'ＤＢエラーチェック
		If intRtn = 2 Or intRtn = 3 Then
			Return False
		End If
		
		ComboMbrGP = "#Null;" & "　" & "|"
		'会員種類名（グローバル）を初期化する。
		If intRtn = 0 Then
			objRec.MoveFirst()
			Do While Not objRec.EOF
				ComboMbrGP = ComboMbrGP & "#" & objRec.Fields("mbrknd_cd").Value & ";" & objRec.Fields("mbrknd_nm").Value & "|"
				objRec.MoveNext()
			Loop
			Call Recordset_Close()
		End If
		
		Return True
		
	End Function

	'----------------------------------------------------------
	' 概要          グリッドコンボ設定（会員区分）
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               Col   :   Colum
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/30
	'----------------------------------------------------------
	Public Function KJ01_setGrdMbrType(ByVal Col As Integer) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "SELECT mbrtype_cd, mbrtype_nm FROM MTB_MBRTYPE " 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short 'リターンコード

		'----- 会員区分情報 -----
		
		S_SQL = S_SQL & "WHERE mbrknd_cd = " & L_MbrGP(Col) & " AND del_flg = 0 ORDER BY dsp_num"
		
		'レコードセット
		intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)
		
		'ＤＢエラーチェック
		If intRtn = 2 Or intRtn = 3 Then
			Call Recordset_Close()
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "grdcoMbr_BeforeEdit", CStr(Err.Number))
			Exit Function
		End If
		
		ComboMbrCD = "#Null;" & "　" & "|"
		If intRtn <> 1 Then
			objRec.MoveFirst()
			Do While Not objRec.EOF
				ComboMbrCD = ComboMbrCD & "#" & objRec.Fields("mbrtype_cd").Value & ";" & objRec.Fields("mbrtype_nm").Value & "|"
				objRec.MoveNext()
				
			Loop
		End If
		
		Call Recordset_Close()
		
	End Function
	
	'----------------------------------------------------------
	' 概要          グリッドコンボ設定（接触事由）
	' 担当者        秦　浩子
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               Col   :   Colum
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/10/19
	'----------------------------------------------------------
	Public Sub setSesyokuJiyu(ByRef Row As Integer)
		
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short 'リターンコード
		
		If objCntCusRst.RecordCount < 1 Then
			
			ComboJiyuu = "#-1;" & "　" & "|"
			Exit Sub
		End If
		
		objCntCusRst.MoveFirst()
		
		ComboJiyuu = "#-1;" & "　" & "|"
		
		Do While Not objCntCusRst.EOF
			ComboJiyuu = ComboJiyuu & "#" & objCntCusRst.Fields("cntcause_cd").Value & ";" & objCntCusRst.Fields("cntcause").Value & "|"

			objCntCusRst.MoveNext()
		Loop
		
	End Sub
	
	'----------------------------------------------------------
	' 概要          グリッドコンボ設定（機種タイプ）
	' 担当者        秦　浩子
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'               Col   :   Colum
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/10/19
	'----------------------------------------------------------
	Public Sub setkisyutype(ByVal Col As Integer)
		
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short 'リターンコード

		If objCntCusRst.RecordCount < 1 Then
			Exit Sub
		End If
		objCntCusRst.MoveFirst()
		
		ComboKiType = ""
		
		Do While Not objCntCusRst.EOF
			ComboKiType = ComboKiType & "#" & objCntCusRst.Fields("cntcause_cd").Value & ";" & objCntCusRst.Fields("cntcause").Value & "|"
			objCntCusRst.MoveNext()
		Loop

	End Sub

	'--------------------------------------
	' 概要
	' 家族・グループ登録
	' 担当者
	' 山本　将人
	' ﾊﾟﾗﾒｰﾀ
	' CstCd     , I , お客様コード
	' 戻値
	' 0:正常、1:異常
	' 履歴
	'         2001/08/31 新規作成
	'--------------------------------------
	Private Function setFmlGrpUpd(ByRef cstcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		'************************************************************************
		''変数定義
		'************************************************************************
		Dim FmlGrpCd As String = "" '家族・グループコード
		Dim myRst As ADODB.RecordSet
		Dim strSQL As String = "SELECT * FROM ttb_cststd"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objConTmp, strSQL, "", myRst)
		
		setFmlGrpUpd = 1
		
		If ret > 1 Then
			setFmlGrpUpd = 1
			myRst.Close()
			myRst = Nothing
		End If
		
		If myRst.RecordCount > 1 Then
			
			'家族グループコード排他チェック
			If Group_Lastdate_Check(myRst) = False Then
				Call Recordset_Close()
				Return 1
				
			End If
			
		End If

		'正常終了
		Return 0
		
	End Function

	'--------------------------------------
	' 概要
	' 家族・グループ排他チェック処理
	' 担当者
	' 小岩　貴志
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' True:正常、False:異常
	' 履歴
	'         2001/08/31 新規作成
	'--------------------------------------
	Private Function Group_Lastdate_Check(ByRef myRst As ADODB.RecordSet) As Boolean

		On Error Resume Next
		Err.Clear()
		
		'**********************************************************************************
		''変数定義
		'**********************************************************************************
		Dim S_SQL As String = "" 'ＳＱＬ文
		Dim intRtn As Short 'リターンコード
		Dim intPushBtn As Short 'ボタン押下時番号
		Dim cstgrpcd As String = ""
		
		'お客様コード昇順でソート
		myRst.Sort = "cst_cd ASC"

		If myRst.RecordCount > 0 Then
			myRst.Update()
			myRst.MoveFirst()
		End If
		
		With myRst
			
			'ＴＭＰレコードセットループ
			Do Until .EOF
				If .Fields("cst_cd").Value <> txtCstID.Text Then
					
					'****************************************************************************
					''システムＤＢお客様基本テーブルレコードセット
					'****************************************************************************
					S_SQL = "SELECT * FROM TTB_CSTSTD "
					S_SQL = S_SQL & "WHERE  cst_cd = " & ZZ00_com.com_convSQL(.Fields("cst_cd").Value, False) & " " 'お客様コード
					S_SQL = S_SQL & "AND  last_update =  #" & Format6(.Fields("last_update").Value, "yyyy/mm/dd hh:nn:ss") & "# " '最終更新日時
					S_SQL &= "AND del_flg = 0 " '削除フラグ
					
					'レコードセットのオープン
					intRtn = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec)
					
					If intRtn = 2 Or intRtn = 3 Then
						
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "Group_Lastdate_Check", CStr(Err.Number))
						Return False
					End If
					
					'****************************************************************************
					''お客様基本テーブル排他チェック
					'****************************************************************************
					objRec.MoveLast()
					objRec.MoveFirst()
					If objRec.RecordCount = 1 Then
						If IsNull6(.Fields("cst_groupcd").Value) Then
							cstgrpcd = "NULL"
						Else
							cstgrpcd = "" & ZZ00_com.com_convSQL(.Fields("cst_groupcd").Value) & ""
						End If
						'************************************************************************
						''お客様基本テーブルＵｐｄａｔｅ
						'************************************************************************
						S_SQL = "UPDATE TTB_CSTSTD SET "
						S_SQL = S_SQL & "cst_groupcd = " & cstgrpcd & "," '家族グループコード
						S_SQL = S_SQL & "last_update =   '" & D_NewDate & "' " '最終更新日時
						S_SQL = S_SQL & "WHERE cst_cd =  " & ZZ00_com.com_convSQL(.Fields("cst_cd").Value, False) & " " 'お客様コード
						S_SQL &= "AND del_flg = 0 " '削除フラグ
						S_SQL = S_SQL & "AND last_update = #" & Format6(.Fields("last_update").Value, "yyyy/mm/dd hh:nn:ss") & "# " '最終更新日時
						
					Else
						'************************************************************************
						''排他チェックエラー
						'************************************************************************
						Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, intPushBtn, CurID, "Group_Lastdate_Check", CStr(Err.Number))
						Return False
					End If
					
					'ＳＱＬ実行
					objCon.Execute((S_SQL))
					
					If Err.Number <> 0 Then
						If Err.Number = LOCKERR Then
							Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, intPushBtn)
							Return False
						Else
							Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "Group_Lastdate_Check", CStr(Err.Number))
							Return False
						End If
					End If
					
				End If
				.MoveNext()
			Loop
			
		End With
		
		Call Recordset_Close()
		'正常終了
		Return True
		
	End Function

	'----------------------------------------------------------
	' 家族グループコード採番
	' 担当者
	' 吉川
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' FmlGrpCd     O     String      採番された家族・グループコード
	' 戻値
	' 0:正常、1:異常
	' 履歴          新規作成：2001/08/31
	'----------------------------------------------------------
	Private Function KJ01_getCstGrpCD(ByRef FmlGrpCd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim S_SQL As String = "SELECT max(cst_groupcd) as max_cst_groupcd FROM MTB_MNGNO " 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim intRtn As Short = ZZ00_com.com_makNewRecordset(objCon, S_SQL, vbNullString, objRec) 'リターンコード
		Dim S_FmlGrpCd As String = "" '採番後家族グループコード
		
		KJ01_getCstGrpCD = 1

		'----- 家族グループコード採番 -----
		
		'レコードセットのオープン
		If intRtn = 2 Or intRtn = 3 Then
			
			Call Recordset_Close()
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_getCstGrpCD", CStr(Err.Number))
			Return 1
		End If
		
		S_FmlGrpCd = Format6(objRec.Fields("max_cst_groupcd").Value, "0000000000")
		
		If VB.Left(S_FmlGrpCd, 6) = Format6(Now, "yymmdd") Then
			S_FmlGrpCd = Format6(S_FmlGrpCd + 1, "0000000000")
		Else
			S_FmlGrpCd = Format6(Format6(Now, "yymmdd") & "0001", "0000000000")
		End If
		
		FmlGrpCd = S_FmlGrpCd
		
		S_SQL = "UPDATE MTB_MNGNO SET cst_groupcd = '" & S_FmlGrpCd & "',"
		S_SQL = S_SQL & "cstcd_date = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' "
		
		'SQLの実行（UPDATE）
		objCon.Execute((S_SQL))
		
		If Err.Number = 0 Then
			
			'正常終了
			KJ01_getCstGrpCD = 0
		Else
			If Err.Number = LOCKERR Then
				Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
				Return CShort(False)
			Else
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "KJ01_getCstGrpCD", CStr(Err.Number))
				Return 1
			End If
		End If

		Call Recordset_Close()
		
	End Function
	
	'----------------------------------------------------------
	' 概要          年齢計算処理
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' strBirthday   I     String      誕生日
	' 戻値
	' 年齢
	' 履歴          新規作成：2001/09/14
	'----------------------------------------------------------
	Private Function Set_Age(ByRef strBirthday As String) As Short
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'************************************************************************
		''変数定義
		'************************************************************************
		Dim intDateYear As Short = CShort(Format6(Today, "yyyy")) 'システム日付（年）
		Dim intDateMouth As Short = CShort(Format6(Today, "mm")) 'システム日付（月）
		Dim intDateDay As Short = CShort(Format6(Today, "dd")) 'システム日付（日）
		Dim intBirthYear As Short = CShort(Format6(strBirthday, "yyyy")) '誕生日（年）
		Dim intBirthMouth As Short = CShort(Format6(strBirthday, "mm")) '誕生日（月）
		Dim intBirthDay As Short = CShort(Format6(strBirthday, "dd")) '誕生日（日）

		'************************************************************************
		''数値型に変換
		'************************************************************************

		'************************************************************************
		''年齢計算処理
		'************************************************************************
		
		'本日 － 誕生日計算
		Set_Age = intDateYear - intBirthYear
		
		'今月
		Select Case intDateMouth
				
				'今月 < 誕生月の時
			Case Is < intBirthMouth
				
				'－１計算
				Return Set_Age - 1
				
				'今月 ＝ 誕生月の時
			Case Is = intBirthMouth

				'本日 ＜ 誕生日の時
				If intDateDay < intBirthDay Then
					
					'－１計算
					Return Set_Age - 1
					
				End If
				
			Case Else
				
		End Select

	End Function

	'-------------------------------------
	' 概要          レコードセット編集処理
	' 担当者        小岩　貴志
	' 製造担当者名
	'ﾊﾟﾗﾒｰﾀ
	'   Rec_Field         ,I,     データフィールド
	' 引数名     I/O     引数型      コメント
	' 戻値          編集されたＳＱＬ文
	' 履歴          新規作成：2001/08/30
	'-------------------------------------
    Private Function Set_Rec_Field(ByRef Rec_Field As ADODB.Field) As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

		If IsNull6(Rec_Field.Value) Or Rec_Field.Value = vbNullString Then

			'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
			Return "Null,"

		Else
			'それ以外の時,配列のコードを編集
			Return "" & ZZ00_com.com_convSQL(Trim(Rec_Field.Value), False) & ","

		End If

    End Function

    '-------------------------------------
    ' 概要          レコードセット編集処理
    ' 担当者        小岩　貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   Rec_Field         ,I,     データフィールド
    ' 引数名     I/O     引数型      コメント
    ' 戻値          編集されたＳＱＬ文
    ' 履歴          新規作成：2001/08/30
    '-------------------------------------
    Private Function set_vsGridCell(ByRef vsGridString As String) As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

		If vsGridString Is Nothing Or vsGridString = vbNullString Then

			'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
			Return "Null,"

		Else
			'それ以外の時,配列のコードを編集
			Return "" & ZZ00_com.com_convSQL(Trim(vsGridString), False) & ","

		End If

    End Function

    '-------------------------------------
    ' 概要          レコードセット開放
    ' 担当者        小岩　貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/24
    '-------------------------------------
    Private Sub Recordset_Close()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        objRec.Close()
        objRec = Nothing

    End Sub

    '-------------------------------------
    ' 概要          グリッド用レコードセット開放
    ' 担当者        小岩　貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/12
    '-------------------------------------
    Private Sub Grid_Recordset_Close()

        On Error Resume Next
        Err.Clear()

        '****************************************************************************
        ''グリッド用レコードセット開放
        '****************************************************************************

        objOwnCarRst.Close() '保有車情報グリッド用レコードセット
        objOwnCarRst = Nothing

        objCntHstCstRst.Close() '接触履歴(お客様)グリッド用レコードセット
        objCntHstCstRst = Nothing

        objCntHstCarRst.Close() '接触履歴(車両)グリッド用レコードセット
        objCntHstCarRst = Nothing

        objFmlGrpRst.Close() '家族グループグリッド用レコードセット
        objFmlGrpRst = Nothing

        objOwnCarBefRst.Close() '前有車一覧グループグリッド用レコードセット
        objOwnCarBefRst = Nothing

        objCntCusRst.Close() '接触事由レコードセット
        objCntCusRst = Nothing

        Err.Clear()

    End Sub

    '-------------------------------------
    ' 概要          ＴＭＰ用レコードセット開放
    ' 担当者        小岩　貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/07
    '-------------------------------------
    Private Sub TmpRecordset_Close()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        objRecTmp.Close()
        objRecTmp = Nothing

    End Sub

    Private Sub TDBGrid2_ChangeEdit(ByVal sender As Object, ByVal e As System.EventArgs) Handles TDBGrid2.ChangeEdit
        Dim t As String = ""

        On Error Resume Next

        With TDBGrid2

            Select Case .Col
                Case 3  '接触事由
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 60 Then
                        Dim tbWork As TextBox = TDBGrid2.Editor
                        .EditText = ZZ00_com.MidB(t, 1, 60)
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If

            End Select
        End With

    End Sub

    '----------------------------------------------------------
    ' 概要          IME制御
    ' 担当者        秦　浩子
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------
    Private Sub TDBGrid2_RowColChange() Handles TDBGrid2.RowColChange

        Dim nRet As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
        'ヘッダクリック時は処理キャンセル
        If TDBGrid2.MouseRow = 0 Then
            Exit Sub
        End If
        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        With TDBGrid2
            If Me.Visible = False Or Me.Enabled = False Or .Visible = False Or .Enabled = False Then
                Exit Sub
            End If

            ''列
            'Select Case TDBGrid2.Col
            '    '日付
            '    Case 1 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid2.hWnd, NUMALP)
            '        DoEvents6()
            '        .EditCell()
            '        '接触内容
            '    Case 3 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid2.hWnd, KANACHG)
            '        DoEvents6()
            '        .EditCell()
            'End Select
        End With

    End Sub

    '----------------------------------------------------------
    ' 概要          接触履歴修正前設定
    ' 担当者        秦　浩子
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------
    Private Sub TDBGrid2_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles TDBGrid2.BeforeEdit

        On Error Resume Next
        Err.Clear()

        '一件もない場合は編集しない
        If TDBGrid2.Rows - 1 < 1 Then
            Cancel = 1
        End If

        '登録区分コードが０以外の時は全て編集不可
        If TDBGrid2.TextMatrix(Row, 7) <> "0" Then '手動登録行以外
            Cancel = True
            Exit Sub
        End If

        With TDBGrid2
            '列
            Select Case Col

                '日付
                Case 1 '編集可
                    If IsDate6(Format6(.TextMatrix(Row, Col), "yyyy/mm/dd")) = False Then
                        .TextMatrix(Row, Col) = vbNullString
                    End If
                    '接触事由
                Case 2 '接触事由
                    '.EditMaxLength = 50
                    '接触内容
                Case 3 '編集可
                    '.EditMaxLength = 60
                    'ご商談番号
                Case 4 '編集不可
                    Cancel = 1
                    'ｽﾃｰﾀｽ
                Case 9 '編集不可
                    Cancel = 1
            End Select

            'modified yukuta start
            Select Case .Col
                Case 3      '接触内容
                    'ひらがな入力
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else   '上記以外
                    'IMEオフ
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end

        End With

    End Sub

    '----------------------------------------------------------
    ' 概要          接触履歴修正後設定
    ' 担当者        秦　浩子
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------

    Private Sub TDBGrid2_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles TDBGrid2.AfterEdit

        On Error Resume Next
        Err.Clear()

        With TDBGrid2
            '列
            Select Case Col

                '日付
                Case 1 '編集可
                    If IsDate6(Format6(.TextMatrix(Row, Col), "yyyy/mm/dd")) = False Then
                        .TextMatrix(Row, Col) = vbNullString
                    End If
                Case 2 '接触事由
                    If .Cell(VSFlex7L.CellPropertySettings.flexcpValue, Row, Col) = -1 Then
                        .TextMatrix(Row, Col) = "　"
                        .TextMatrix(Row, Col) = Null6
                    End If
            End Select

        End With

        With TDBGrid2
            '入力に変更がない場合
            If mBeforeCellData2 = .TextMatrix(Row, Col) Then
                Exit Sub
            End If

            .TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))

            '入力に変更がない場合(スペースの考慮なし)
            If Trim(T2OldValue) = Trim(.TextMatrix(Row, Col)) Then
                Exit Sub
            End If

            '追加行ではない行を変更した場合
            If .RowData(Row) <> VSFlex7L.RowStatusSettings.flexrsNew Then
                .RowData(Row) = VSFlex7L.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
            End If
        End With

    End Sub

    Private Sub TDBGrid3_ChangeEdit(ByVal sender As Object, ByVal e As System.EventArgs) Handles TDBGrid3.ChangeEdit
        Dim t As String = ""

        On Error Resume Next

        With TDBGrid3

            Select Case .Col
                Case 5  '走行距離
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 6 Then
                        Dim tbWork As TextBox = TDBGrid3.Editor
                        .EditText = ZZ00_com.MidB(t, 1, 6)
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                Case 6  '区分
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 16 Then
                        Dim tbWork As TextBox = TDBGrid3.Editor
                        .EditText = ZZ00_com.MidB(t, 1, 16)
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                Case 7  '接触事由
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 60 Then
                        Dim tbWork As TextBox = TDBGrid3.Editor
                        .EditText = ZZ00_com.MidB(t, 1, 60)
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If

            End Select
        End With


    End Sub

    '----------------------------------------------------------
    ' 概要          IME制御
    ' 担当者        秦　浩子
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------
    Private Sub TDBGrid3_RowColChange() Handles TDBGrid3.RowColChange

        Dim nRet As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
        'ヘッダクリック時は処理キャンセル
        If TDBGrid3.MouseRow = 0 Then
            Exit Sub
        End If
        '/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////

        With TDBGrid3
            If Me.Visible = False Or Me.Enabled = False Or .Visible = False Or .Enabled = False Then
                Exit Sub
            End If

            '列
            'Select Case TDBGrid3.Col

            '    '接触内容
            '    Case 1 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid3.hWnd, NUMALP)
            '        DoEvents6()
            '        .EditCell()
            '    Case 5 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid3.hWnd, NUMALP)
            '        DoEvents6()
            '        .EditCell()
            '    Case 6 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid3.hWnd, KANACHG)
            '        DoEvents6()
            '        .EditCell()
            '    Case 7 '編集可
            '        DoEvents6()
            '        nRet = ZZ00_com.com_FepSet(TDBGrid3.hWnd, KANACHG)
            '        DoEvents6()
            '        .EditCell()
            'End Select

        End With

    End Sub

    '----------------------------------------------------------
    ' 概要          接触履歴修正前設定
    ' 担当者        秦　浩子
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------
    Private Sub TDBGrid3_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles TDBGrid3.BeforeEdit

        On Error Resume Next
        Err.Clear()

        '登録区分コードが0以外の時は全て編集不可
        If TDBGrid3.TextMatrix(TDBGrid3.Row, 10) <> "0" Then
            Cancel = True
        End If

        With TDBGrid3
            '列
            Select Case Col
                Case 5 '走行距離
                    '.EditMaxLength = 6
                Case 6 '区分
                    '.EditMaxLength = 16
                Case 7
                    '.EditMaxLength = 60
                    'ご商談番号
                Case 8 '編集不可
                    Cancel = 1
                    'ｽﾃｰﾀｽ
                Case 13 '編集不可
                    Cancel = 1
            End Select

            'modified yukuta start
            Select Case .Col
                Case 6, 7   '接触内容
                    'ひらがな入力
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else   '上記以外
                    'IMEオフ
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end

        End With

    End Sub

    '----------------------------------------------------------
    ' 概要          接触履歴修正後設定
    ' 担当者        秦　浩子
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 戻値
    ' なし
    ' 履歴          新規作成：2001/10/19
    '----------------------------------------------------------

    Private Sub TDBGrid3_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles TDBGrid3.AfterEdit

        On Error Resume Next
        Err.Clear()

        Dim frmhed As String = vbNullString 'フレームナンバーHEAD
        Dim frmno As String = vbNullString 'フレームナンバー
        Dim i As Short 'ループ用変数
        Dim poshifun As Short = 0 'ハイフン位置
        Dim posSpc As Short = 0 '空白位置
        Dim posStrt As Short '開始位置
        Dim posEnd As Short '終了位置
        Dim posTab As Short 'タブ位置
        Dim StrKTFNo As String = ""
        '初期化

        Select Case TDBGrid3.Col
            '///// 2002/07/12 HSY20-0008故障対応-S /////
            Case 1 '日付の存在チェック
                If IsDate6(Format6(TDBGrid3.TextMatrix(Row, Col), "yyyy/mm/dd")) = False Then
                    TDBGrid3.TextMatrix(Row, Col) = vbNullString
                End If
                '///// 2002/07/12 HSY20-0008故障対応-E /////
            Case 2

                If TDBGrid3.TextMatrix(TDBGrid3.Row, 2) = "" Then
                    TDBGrid3.TextMatrix(TDBGrid3.Row, 3) = ""
                    TDBGrid3.TextMatrix(TDBGrid3.Row, 4) = ""
                Else

                    '開始位置
                    posStrt = InStr(TDBGrid3.ColComboList(2), TDBGrid3.TextMatrix(TDBGrid3.Row, 2))
                    '終了位置
                    posEnd = InStr(posStrt, TDBGrid3.ColComboList(2), "|")

                    '機種タイプからフレームナンバーまでをぬきだし
                    StrKTFNo = Mid(TDBGrid3.ColComboList(2), posStrt, (posEnd - posStrt))
                    'タブ位置検索
                    posTab = InStr(StrKTFNo, ControlChars.Tab)
                    'フレームナンバーぬきだし
                    StrKTFNo = VB.Right((Mid(TDBGrid3.ColComboList(2), posStrt, (posEnd - posStrt))), (Len6((Mid(TDBGrid3.ColComboList(2), posStrt, (posEnd - posStrt)))) - posTab))
                    'フレームナンバー設定
                    '//// 2002/06/11 HIT2-0030故障対応 修正-S/////
                    frmhed = VB.Left(StrKTFNo, InStr(StrKTFNo, ControlChars.Tab) - 1)
                    frmno = VB.Right(StrKTFNo, Len6(StrKTFNo) - (InStr(StrKTFNo, ControlChars.Tab)))
                    '//// 2002/06/11 HIT2-0030故障対応 修正-E/////

                    'スペースが無かった場合、フレームナンバーが無かった場合、フレームナンバーHEADが無かった場合
                    If frmno = "" Or frmhed = "" Then
                        'ユーザーの入力データのエラーとする
                        Exit Sub
                    End If

                    '隠し項目にフレームナンバーを設定
                    TDBGrid3.TextMatrix(TDBGrid3.Row, 3) = frmhed
                    TDBGrid3.TextMatrix(TDBGrid3.Row, 4) = frmno
                End If
        End Select

        With TDBGrid3
            '入力に変更がない場合
            If mBeforeCellData3 = .TextMatrix(Row, Col) Then
                Exit Sub
            End If

            .TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))

            '入力に変更がない場合(スペースの考慮なし)
            If Trim(T3OldValue) = Trim(.TextMatrix(Row, Col)) Then
                Exit Sub
            End If

            '追加行ではない行を変更した場合
            If .RowData(Row) <> VSFlex7L.RowStatusSettings.flexrsNew Then
                .RowData(Row) = VSFlex7L.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
            End If
        End With

    End Sub

    '----------------------------------------------------------
    '概要
    '   車両履歴グリッドキー押下時
    '   機種タイプのカラムだった場合、編集モードをFALSEにして、無理やり編集を抜ける
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ
    ' KeyAscii      , I , 押下キー
    ' 戻値
    ' なし
    '履歴
    '   新規作成：2001/09/5
    '----------------------------------------------------------
    'Private Sub TDBGrid3_KeyPress(KeyAscii As Integer)
    '
    '    On Error Resume Next
    '    Err.Clear
    '
    '
    '    If TDBGrid3.Col = GRDCNTCAR_TYPENM Then
    '        TDBGrid3.EditActive = False
    '    End If
    '
    'End Sub

    '--------------------------------------
    '概要
    '   車両履歴テーブルのコピーを行う
    'ﾊﾟﾗﾒｰﾀ
    '   SrcConn     , I , コピー元データベース
    '   DestConn    , I , コピー先データベース
    '   戻り値      , O , 処理結果(0:正常、1:更新日付不一致またはロックエラー、2:異常､3：チェックエラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/8/24   新規作成
    '--------------------------------------
    Public Function cpyCntHstGdsTbltoSys(ByRef SrcConn As ADODB.Connection, ByRef DestConn As ADODB.Connection) As Short

        On Error Resume Next
        Err.Clear()

        Dim myRstSrc As ADODB.Recordset = New ADODB.Recordset() '
        Dim myRstDest As ADODB.Recordset '
        Dim ret As Short '処理結果返り値
        Dim i As Short 'ループ変数
        Dim StrSelSql As String = "SELECT " & "gds_hstcd, " & "gds_frmhed, " & "gds_frmno, " & "gds_hstdate, " & "gds_mdltypenm, " & "gds_milarge, " & "gds_hsttype, " & "gds_hst, " & "bsn_cd, " & "bsn_statcd, " & "cntrgt_typecd, " & "hstrgt_typecd, " & "del_flg, " & "last_update " & "FROM htb_gdshst " 'データ取得用SQL文
        Dim mode As Short '処理モード
        Const INSERT As Short = 1
        Const UPDATE As Short = 2

        'ソースデータベースの取得用レコードセットを作成
        '（高速にするために共通関数は使わない）
        With myRstSrc
            'サーバ側カーソルを使い処理を軽減
            .CursorLocation = ADODB.CursorLocationEnum.adUseServer
            'ReadOnly、前方スクロールタイプカーソルでなるべく早くする
            .Open(StrSelSql, SrcConn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly, ADODB.CommandTypeEnum.adCmdText)
        End With

        'エラー発生時
        If Err.Number <> 0 Then
            Return 2
        End If

        'ソースデータベースのテーブルを全件読み込むまで繰り返し
        Do While Not myRstSrc.EOF

            '----- 更新日付のチェック -----
            '更新日付がNULL（＝新規追加レコード）の場合
            If IsNull6(myRstSrc.Fields("last_update").Value) Then
                mode = INSERT
                '更新用にシステムデータベースを検索
                ret = ZZ00_com.com_makNewRecordset(DestConn, StrSelSql, "", myRstDest)
            Else
                '作業用データベースのコードをキーにシステムデータベースを検索
                ret = ZZ00_com.com_makNewRecordset(DestConn, StrSelSql & "WHERE gds_hstcd = " & ZZ00_com.com_convSQL(CStr(myRstSrc.Fields("gds_hstcd").Value)) & "", "", myRstDest)
                '処理結果がエラーのとき
                If ret > 1 Or Err.Number <> 0 Then
                    cpyCntHstGdsTbltoSys = 2
                    myRstDest = Nothing
                    myRstSrc = Nothing
                    Exit Function
                    '処理結果がレコードありの時
                ElseIf ret = 0 Then
                    '更新日付が不一致の場合
                    If myRstDest.Fields("last_update").Value <> myRstSrc.Fields("last_update").Value Then
                        cpyCntHstGdsTbltoSys = 1
                        myRstDest = Nothing
                        myRstSrc = Nothing
                        Exit Function
                    Else
                        mode = UPDATE
                    End If
                    '処理結果がレコードなしのとき（誰かが該当キーのレコードを削除した）
                ElseIf ret = 1 Then
                    cpyCntHstGdsTbltoSys = 1
                    myRstDest = Nothing
                    myRstSrc = Nothing
                    Exit Function
                End If
            End If

            '----- 更新を行う -----
            Select Case mode
                Case INSERT
                    'フレームナンバー
                    If myRstSrc.Fields("gds_frmhed").Value = "" Or IsNull6(myRstSrc.Fields("gds_frmhed").Value) = True Then
                        cpyCntHstGdsTbltoSys = 3
                        myRstSrc = Nothing
                        myRstDest = Nothing
                        Exit Function
                    End If

                    If myRstSrc.Fields("del_flg").Value = 0 Then
                        '接触履歴データINSERT処理を実行
                        ret = insGdsHst(myRstSrc, myRstDest)
                        'ロックエラー発生時
                        If ret = 1 Then
                            cpyCntHstGdsTbltoSys = 1
                            myRstSrc = Nothing
                            myRstDest = Nothing
                            Exit Function
                            'エラー発生時
                        ElseIf ret > 1 Or Err.Number <> 0 Then
                            cpyCntHstGdsTbltoSys = 2
                            myRstSrc = Nothing
                            myRstDest = Nothing
                            Exit Function
                        End If
                    End If
                Case UPDATE
                    '接触履歴データUPDATE処理を実行
                    ret = updGdsHst(myRstSrc, myRstDest)
                    'ロックエラー発生時
                    If ret = 1 Then
                        cpyCntHstGdsTbltoSys = 1
                        myRstSrc = Nothing
                        myRstDest = Nothing
                        Exit Function
                        'エラー発生時
                    ElseIf ret > 1 Or Err.Number <> 0 Then
                        cpyCntHstGdsTbltoSys = 2
                        myRstSrc = Nothing
                        myRstDest = Nothing
                        Exit Function
                    End If
            End Select

            '1行進める
            myRstSrc.MoveNext()

        Loop

        myRstSrc.Close()
        myRstSrc = Nothing

        '処理結果異常時
        If Err.Number <> 0 Then
            Return 1
        End If

        Return 0

    End Function

    '--------------------------------------
    '概要
    '   作業用テーブルのお客様基本TBLの内容をシステムデータベースに1行UPDATEする
    '   RecordsetのMoveは行わない
    '
    'ﾊﾟﾗﾒｰﾀ
    '   rstSrc      , I , コピー元レコードセット
    '   rstDest     , I , コピー先レコードセット
    '   戻り値      , O , 処理結果(0:正常、1:ロックエラー、2:その他エラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function updCstStd(ByRef rstSrc As ADODB.Recordset, ByRef rstDest As ADODB.Recordset) As Short

        On Error Resume Next
        Err.Clear()

        Dim fldCstStd As ADODB.Field
        Dim strUpdSQL As String = ""
        Dim ret As Short

        Const LOCKERR As Integer = -2147467259

        With rstDest
            '全てのフィールドに対して処理を行う
            .Fields("cst_groupcd").Value = rstSrc.Fields("cst_groupcd").Value
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
            'レコードセットの更新を行う
            .Update()
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
        End With

        Return 0

    End Function

    '--------------------------------------
    '概要
    '   お客様基本テーブルへのコピーを行う(家族グループ情報のみ）
    'ﾊﾟﾗﾒｰﾀ
    '   SrcConn     , I , コピー元データベース
    '   DestConn    , I , コピー先データベース
    '   戻り値      , O , 処理結果(0:正常、1:更新日付不一致またはロックエラー、2:異常)
    '担当者
    '   太田知克
    '履歴
    '   2001/8/24   新規作成
    '--------------------------------------
    Public Function cpyCstStdTbltoSys(ByRef SrcConn As ADODB.Connection, ByRef DestConn As ADODB.Connection) As Short

        On Error Resume Next
        Err.Clear()

        Dim myRstSrc As ADODB.Recordset = New ADODB.Recordset() 'システムデータベース用コネクション
        Dim myRstDest As ADODB.Recordset '作業用データベース用コネクション
        Dim ret As Short '処理結果返り値
        Dim i As Short 'ループ変数
        Dim StrSelSql As String = "SELECT " & "cst_cd, " & "cst_groupcd " & "FROM ttb_cststd " 'データ取得用SQL文

        'ソースデータベースの取得用レコードセットを作成
        '（高速にするために共通関数は使わない）
        With myRstSrc
            'サーバ側カーソルを使い処理を軽減
            .CursorLocation = ADODB.CursorLocationEnum.adUseServer
            'ReadOnly、前方スクロールタイプカーソルでなるべく早くする
            .Open(StrSelSql, SrcConn, ADODB.CursorTypeEnum.adOpenForwardOnly, ADODB.LockTypeEnum.adLockReadOnly, ADODB.CommandTypeEnum.adCmdText)
        End With

        'エラー発生時
        If Err.Number <> 0 Then
            Return 2
        End If

        'ソースデータベースのテーブルを全件読み込むまで繰り返し
        Do While Not myRstSrc.EOF

            '----- 更新日付のチェック -----
            '更新日付がNULL（＝新規追加レコード）の場合
            '作業用データベースのコードをキーにシステムデータベースを検索
            ret = ZZ00_com.com_makNewRecordset(DestConn, StrSelSql & " WHERE cst_cd = " & ZZ00_com.com_convSQL(myRstSrc.Fields("cst_cd").Value, False) & " ", "", myRstDest)
            '処理結果がエラーのとき
            If ret > 1 Or Err.Number <> 0 Then
                cpyCstStdTbltoSys = 2
                myRstDest = Nothing
                myRstSrc = Nothing
                Exit Function
                '処理結果がレコードなしのとき（誰かが該当キーのレコードを削除した）
            ElseIf ret = 1 Then
                cpyCstStdTbltoSys = 1
                myRstDest = Nothing
                myRstSrc = Nothing
                Exit Function
            End If

            '----- 更新を行う -----
            '接触履歴データUPDATE処理を実行
            ret = updCstStd(myRstSrc, myRstDest)
            'エラー発生時
            If ret > 1 Or Err.Number <> 0 Then
                cpyCstStdTbltoSys = 2
                myRstSrc = Nothing
                myRstDest = Nothing
                Exit Function
                'ロックエラー発生時
            ElseIf ret = 1 Then
                cpyCstStdTbltoSys = 1
                myRstSrc = Nothing
                myRstDest = Nothing
                Exit Function
            End If

            '1行進める
            myRstSrc.MoveNext()

            myRstDest.Close()
            myRstDest = Nothing

        Loop

        myRstSrc.Close()
        myRstSrc = Nothing

        '処理結果異常時
        If Err.Number <> 0 Then
            Return 1
        End If

        Return 0

    End Function

    '--------------------------------------
    '概要
    '   作業用テーブルの作成を行う
    'ﾊﾟﾗﾒｰﾀ
    '   CstCd       , I , 検索条件となるお客様コード
    '   戻り値      , O , 処理結果(0:正常、1:異常)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function makeWkTbl(ByRef cstcd As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim Carobj As ADODB.Recordset '車両情報レコードセット
        Dim w_Frmhed As String = "" '取得フレームヘッダ
        Dim w_Frmno As String = "" '取得フレームＮＯ
        Dim StrSelSql As String = "cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " AND del_flg = 0" 'データ取得用SQL文
        Dim strDelSQL As String = "" 'データ削除用SQL文
        Dim ret As Short = ZZ00_com.com_dbMakeWkTbl(objCon, objConTmp, "htb_cnthst", StrSelSql)
        Dim btnret As Short
        Dim rstUpdTmpCarHst As ADODB.Recordset

        Const FUNCNM As String = "makeWkTbl"

        '-----システムデータベースの内容を作業用データベースにコピーする-----
        '接触履歴テーブルを取得する
        If ret <> 0 Then
            Return FAILURE
        End If

        '車両情報TBLを取得する
        StrSelSql = "cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " AND del_flg = 0"
        ret = ZZ00_com.com_dbMakeWkTbl(objCon, objConTmp, "ttb_gdsinf", StrSelSql)
        If ret <> 0 Then
            Return FAILURE
        End If

        '車両履歴TBLを取得する
        objConTmp.Execute(("DELETE FROM htb_gdshst"))
        If Err.Number <> 0 Then
            Return FAILURE
        End If
        StrSelSql = "SELECT HST.* FROM ttb_gdsinf as GDS , htb_gdshst as HST " & "WHERE GDS.cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " AND " & "HST.gds_frmhed = GDS.gds_frmhed AND HST.gds_frmno = GDS.gds_frmno AND " & "GDS.del_flg = 0 AND HST.del_flg = 0"
        ret = ZZ00_com.com_makNewRecordset(objCon, StrSelSql, "", Carobj)
        'エラー発生時
        If ret > 1 Then
            makeWkTbl = FAILURE
            Carobj.Close()
            Carobj = Nothing
            Exit Function
        ElseIf ret = 1 Then
        ElseIf ret = 0 Then
            '
            ret = ZZ00_com.com_makNewRecordset(objConTmp, "SELECT * FROM htb_gdshst", "", rstUpdTmpCarHst)
            If ret > 1 Then
                Carobj.Close()
                Carobj = Nothing
                rstUpdTmpCarHst.Close()
                rstUpdTmpCarHst = Nothing
                Return FAILURE
            End If
            With Carobj
                .MoveFirst()
                Do While .EOF = False
                    rstUpdTmpCarHst.AddNew()
                    rstUpdTmpCarHst.Fields("gds_hstcd").Value = .Fields("gds_hstcd").Value
                    rstUpdTmpCarHst.Fields("gds_frmhed").Value = .Fields("gds_frmhed").Value
                    rstUpdTmpCarHst.Fields("gds_frmno").Value = .Fields("gds_frmno").Value
                    rstUpdTmpCarHst.Fields("gds_hstdate").Value = .Fields("gds_hstdate").Value
                    rstUpdTmpCarHst.Fields("gds_mdltypenm").Value = .Fields("gds_mdltypenm").Value
                    rstUpdTmpCarHst.Fields("gds_milarge").Value = .Fields("gds_milarge").Value
                    rstUpdTmpCarHst.Fields("gds_hsttype").Value = .Fields("gds_hsttype").Value
                    rstUpdTmpCarHst.Fields("gds_hst").Value = .Fields("gds_hst").Value
                    rstUpdTmpCarHst.Fields("bsn_cd").Value = .Fields("bsn_cd").Value
                    rstUpdTmpCarHst.Fields("bsn_statcd").Value = .Fields("bsn_statcd").Value
                    rstUpdTmpCarHst.Fields("hstrgt_typecd").Value = .Fields("hstrgt_typecd").Value
                    rstUpdTmpCarHst.Fields("cntrgt_typecd").Value = .Fields("cntrgt_typecd").Value
                    rstUpdTmpCarHst.Fields("del_flg").Value = .Fields("Del_Flg").Value
                    rstUpdTmpCarHst.Fields("last_update").Value = .Fields("last_update").Value
                    rstUpdTmpCarHst.Update()
                    .MoveNext()
                Loop
            End With
        End If

        'お客様基本TBLを取得する
        If S_GroupcdT = "" Then
            StrSelSql = "cst_cd = " & ZZ00_com.com_convSQL(Trim(cstcd), False) & " AND del_flg = 0"
        Else
            StrSelSql = "cst_groupcd = " & ZZ00_com.com_convSQL(S_GroupcdT) & " AND del_flg = 0"
        End If
        ret = ZZ00_com.com_dbMakeWkTbl(objCon, objConTmp, "ttb_cststd", StrSelSql)
        If ret <> 0 Then
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   作業用テーブルの接触履歴TBLの内容をシステムデータベースに1行INSERTする
    '   RecordsetのMoveは行わない
    'ﾊﾟﾗﾒｰﾀ
    '   rstSrc      , I , コピー元レコードセット
    '   rstDest     , I , コピー先レコードセット
    '   戻り値      , O , 処理結果(0:正常、1:ロックエラー、2:その他エラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function insCntHst(ByRef rstSrc As ADODB.Recordset, ByRef rstDest As ADODB.Recordset) As Short

        On Error Resume Next
        Err.Clear()

        Dim rstGetMaxCd As ADODB.Recordset 'コードの最大値取得用レコードセット
        Dim strGetMaxCdSQL As String = "SELECT max(cnthst_cd) as maxcd " & "FROM htb_cnthst "
        Dim myCnthst_cd As String = ""
        Dim fldCntHst As ADODB.Field
        Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, strGetMaxCdSQL, "", rstGetMaxCd)

        Const LOCKERR As Integer = -2147467259

        '接触履歴番号の最大値を取得する
        'エラー発生時
        If ret <> 0 Or Err.Number <> 0 Then
            insCntHst = 2
            rstGetMaxCd = Nothing
            Exit Function
        End If

        '文字列型に変換
        If IsNull6(rstGetMaxCd.Fields("maxcd").Value) Then
            myCnthst_cd = "0000000001"
        Else
            myCnthst_cd = CStr(Format6(CInt(rstGetMaxCd.Fields("maxcd").Value + 1), "0000000000"))
        End If
        'レコードセットをクローズ
        rstGetMaxCd = Nothing

        With rstDest
            'レコードセットに1行追加
            .AddNew()
            '全てのフィールドに対して処理を行う
            For Each fldCntHst In .Fields
                'フィールドが接触履歴番号の場合
                If fldCntHst.Name = "cnthst_cd" Then
                    '取得した最大接触履歴番号を設定
                    rstDest.Fields(fldCntHst.Name).Value = myCnthst_cd
                    '接触履歴番号以外のフィールドの場合
                ElseIf fldCntHst.Name = "last_update" Then
                    '更新日付に現在日付を設定
                    rstDest.Fields(fldCntHst.Name).Value = Today & " " & TimeOfDay
                Else
                    'そのフィールドのデータを設定
                    rstDest.Fields(fldCntHst.Name).Value = rstSrc.Fields(fldCntHst.Name).Value
                End If
            Next
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
            'レコードセットの更新を行う
            .Update()
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
        End With

    End Function

    '--------------------------------------
    '概要
    '   作業用テーブルの接触履歴TBLの内容をシステムデータベースに1行UPDATEする
    '   RecordsetのMoveは行わない
    '
    'ﾊﾟﾗﾒｰﾀ
    '   rstSrc      , I , コピー元レコードセット
    '   rstDest     , I , コピー先レコードセット
    '   戻り値      , O , 処理結果(0:正常、1:ロックエラー、2:その他エラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function updCntHst(ByRef rstSrc As ADODB.Recordset, ByRef rstDest As ADODB.Recordset, Optional ByRef Del_Flg As Short = 0) As Short

        On Error Resume Next
        Err.Clear()

        Dim fldCntHst As ADODB.Field
        Dim strUpdSQL As String = ""
        Dim ret As Short

        Const LOCKERR As Integer = -2147467259
        If Del_Flg = 0 Then
            With rstDest
                '全てのフィールドに対して処理を行う
                For Each fldCntHst In .Fields
                    'フィールドが接触履歴番号の場合
                    If fldCntHst.Name = "cnthst_cd" Then
                        '更新は行わない
                        'フィールドが商談ステータスコードの場合
                    ElseIf fldCntHst.Name = "bsn_statcd" Then
                        '更新は行わない
                    ElseIf fldCntHst.Name = "last_update" Then
                        '更新日付に現在日付を設定
                        rstDest.Fields(fldCntHst.Name).Value = Today & " " & TimeOfDay
                        '接触履歴番号以外のフィールドの場合
                    Else
                        'そのフィールドのデータを設定
                        rstDest.Fields(fldCntHst.Name).Value = rstSrc.Fields(fldCntHst.Name).Value
                    End If
                Next
                'ロックエラーが発生している場合
                If Err.Number = LOCKERR Then
                    '更新をキャンセルして処理を終了
                    .CancelUpdate()
                    Return 1
                    'その他のエラーが発生している場合
                ElseIf Err.Number <> 0 Then
                    '更新をキャンセルして処理終了
                    .CancelUpdate()
                    Return 2
                End If
                'レコードセットの更新を行う
                .Update()
                'ロックエラーが発生している場合
                If Err.Number = LOCKERR Then
                    '更新をキャンセルして処理を終了
                    .CancelUpdate()
                    Return 1
                    'その他のエラーが発生している場合
                ElseIf Err.Number <> 0 Then
                    '更新をキャンセルして処理終了
                    .CancelUpdate()
                    Return 2
                End If
            End With
        Else
            With rstDest
                rstDest.Fields("del_flg").Value = -1
                'ロックエラーが発生している場合
                If Err.Number = LOCKERR Then
                    '更新をキャンセルして処理を終了
                    .CancelUpdate()
                    Return 1
                    'その他のエラーが発生している場合
                ElseIf Err.Number <> 0 Then
                    '更新をキャンセルして処理終了
                    .CancelUpdate()
                    Return 2
                End If
                'レコードセットの更新を行う
                .Update()
                'ロックエラーが発生している場合
                If Err.Number = LOCKERR Then
                    '更新をキャンセルして処理を終了
                    .CancelUpdate()
                    Return 1
                    'その他のエラーが発生している場合
                ElseIf Err.Number <> 0 Then
                    '更新をキャンセルして処理終了
                    .CancelUpdate()
                    Return 2
                End If
            End With
        End If
        Return 0

    End Function

    '--------------------------------------
    '概要
    '   車両履歴テーブルに1行レコードをINSERTする
    '   RecordsetのMoveは行わない
    'ﾊﾟﾗﾒｰﾀ
    '   rstSrc      , I , コピー元レコードセット
    '   rstDest     , I , コピー先レコードセット
    '   戻り値      , O , 処理結果(0:正常、1:ロックエラー、2:その他エラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function insGdsHst(ByRef rstSrc As ADODB.Recordset, ByRef rstDest As ADODB.Recordset) As Short

        On Error Resume Next
        Err.Clear()

        Dim rstGetMaxCd As ADODB.Recordset 'コードの最大値取得用レコードセット
        Dim strGetMaxCdSQL As String = "SELECT max(gds_hstcd) as maxcd " & "FROM htb_gdshst "
        Dim myCnthst_cd As String = ""
        Dim fldCntHst As ADODB.Field
        Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, strGetMaxCdSQL, "", rstGetMaxCd)

        Const LOCKERR As Integer = -2147467259

        '接触履歴番号の最大値を取得する
        'エラー発生時
        If ret <> 0 Or Err.Number <> 0 Then
            insGdsHst = 2
            rstGetMaxCd = Nothing
            Exit Function
        End If

        '文字列型に変換
        If IsNull6(rstGetMaxCd.Fields("maxcd").Value) Then
            myCnthst_cd = "0000000001"
        Else
            myCnthst_cd = CStr(Format6(CInt(rstGetMaxCd.Fields("maxcd").Value + 1), "0000000000"))
        End If
        'レコードセットをクローズ
        rstGetMaxCd = Nothing

        With rstDest
            'レコードセットに1行追加
            .AddNew()
            '全てのフィールドに対して処理を行う
            For Each fldCntHst In .Fields
                'フィールドが接触履歴番号の場合
                If fldCntHst.Name = "gds_hstcd" Then
                    '取得した最大接触履歴番号を設定
                    rstDest.Fields(fldCntHst.Name).Value = myCnthst_cd
                    '接触履歴番号以外のフィールドの場合
                ElseIf fldCntHst.Name = "last_update" Then
                    '更新日付に現在日付を設定
                    rstDest.Fields(fldCntHst.Name).Value = Today & " " & TimeOfDay
                Else
                    'そのフィールドのデータを設定
                    rstDest.Fields(fldCntHst.Name).Value = rstSrc.Fields(fldCntHst.Name).Value
                End If
            Next
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
            'レコードセットの更新を行う
            .Update()
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
        End With

        Return 0

    End Function

    '--------------------------------------
    '概要
    '   作業用テーブルの接触履歴TBLの内容をシステムデータベースに1行UPDATEする
    '   RecordsetのMoveは行わない
    '
    'ﾊﾟﾗﾒｰﾀ
    '   rstSrc      , I , コピー元レコードセット
    '   rstDest     , I , コピー先レコードセット
    '   戻り値      , O , 処理結果(0:正常、1:ロックエラー、2:その他エラー)
    '担当者
    '   太田知克
    '履歴
    '   2001/9/14   新規作成
    '--------------------------------------
    Private Function updGdsHst(ByRef rstSrc As ADODB.Recordset, ByRef rstDest As ADODB.Recordset) As Short

        On Error Resume Next
        Err.Clear()

        Dim fldCntHst As ADODB.Field
        Dim strUpdSQL As String = ""
        Dim ret As Short

        Const LOCKERR As Integer = -2147467259

        With rstDest
            '全てのフィールドに対して処理を行う
            For Each fldCntHst In .Fields
                'フィールドが接触履歴番号の場合
                If fldCntHst.Name = "gds_hstcd" Then
                    '更新は行わない
                    'フィールドが商談ステータスコードの場合
                ElseIf fldCntHst.Name = "bsn_statcd" Then
                    '更新は行わない
                ElseIf fldCntHst.Name = "last_update" Then
                    '更新日付に現在日付を設定
                    rstDest.Fields(fldCntHst.Name).Value = Today & " " & TimeOfDay
                    '接触履歴番号以外のフィールドの場合
                Else
                    'そのフィールドのデータを設定
                    rstDest.Fields(fldCntHst.Name).Value = rstSrc.Fields(fldCntHst.Name).Value
                End If
            Next
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
            'レコードセットの更新を行う
            .Update()
            'ロックエラーが発生している場合
            If Err.Number = LOCKERR Then
                '更新をキャンセルして処理を終了
                .CancelUpdate()
                Return 1
                'その他のエラーが発生している場合
            ElseIf Err.Number <> 0 Then
                '更新をキャンセルして処理終了
                .CancelUpdate()
                Return 2
            End If
        End With

        Return 0

    End Function

	'----------------------------------------------------------
	' 概要          郵便番号テキストボックスキープレスイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	'   KeyCode     ,I,　   キーコード
	'   Shift　     ,I,　   シフト
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/16
	'----------------------------------------------------------
	'Private Sub txtPsnZip_KeyPress(ByRef KeyAscii As Short) Handles txtPsnZip.KeyPress6

	'	On Error Resume Next
	'	Err.Clear()

	'	Dim iRtn As Short
	'	Dim strAddress As String = ""

	'	'************************************************************************
	'	''スペース検索
	'	'************************************************************************
	'	If txtPsnZip.Value <> "7" Then

	'		Exit Sub
	'	Else

	'		If InStr(txtPsnZip.Value, Space(1)) <> 0 Then

	'			Exit Sub

	'		End If

	'	End If

	'End Sub
	
	'----------------------------------------------------------
	' 概要          コンボボックスの設定（削除データ追加）
	' 担当者        山本　将人
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' 引数名     I/O     引数型      コメント
	' 戻値          SUCCESS:正常終了 FAILURE:異常終了
	' 履歴          新規作成：2001/08/22
	'----------------------------------------------------------
	Public Function KJ01_Deldata_SetComboBox() As Short
		
		'************************************************************************
		'変数定義
		'************************************************************************
		Dim S_SQL As String = "" 'ＳＱＬ文
		Dim intRtn As Short 'コンボ設定フラグ
		Dim i As Integer 'カウンタ
		Dim Work As String = "" '現在表示中のコンボボックス値

		On Error Resume Next
		Err.Clear()

		'************************************************************************
		'担当者コンボボックス設定
		'************************************************************************
		S_SQL = "SELECT  pic_cd, pic_nm "
		S_SQL &= " FROM MTB_PICNM "
		S_SQL &= "WHERE del_flg = 0 "
		S_SQL = S_SQL & "OR  pic_cd = " & mPic_CD & " "
		S_SQL &= "ORDER BY dsp_num"
		
		'担当者取得データをコンボに設定
		intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboPicnm)
		If intRtn <> 0 Then '異常時
			Return FAILURE
		End If
		'対象データの担当者を設定する
	' MODIFIED esaki start
		For i = 0 To Me.cboPicnm.Items.Count - 1
			If Me.cboPicnm.Tag(i) = mPic_CD Then
				cboPicnm.SelectedIndex = i
			End If
		Next
	' MODIFIED esaki end
		
		'************************************************************************
		'免許種別コンボボックス設定
		'************************************************************************
		S_SQL = "SELECT lcstype_cd,lcstype FROM MTB_LCSTYPE "
		S_SQL &= "WHERE del_flg = 0 "
		S_SQL = S_SQL & "OR lcstype_cd = " & mCst_Lcstypecd & " ORDER BY dsp_num"
		intRtn = ZZ00_com.com_setComboData(objCon, S_SQL, cboCstPsnL, , True)
		If intRtn <> 0 Then '異常時
			Return FAILURE
		End If
		'対象データの免許種別を設定する
	' MODIFIED esaki start
		For i = 0 To Me.cboCstPsnL.Items.Count - 1
			If StrComp(Me.cboCstPsnL.Tag(i), mCst_Lcstypecd) = 0 Then
				Me.cboCstPsnL.SelectedIndex = i
			End If
		Next
	' MODIFIED esaki end
		
		Return SUCCESS '正常を返す。
		
	End Function
	
	'----------------------------------------------------------
	' 概要          法人会員フレキシブルグリットキーダウンイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Sub grdCoMbr_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdCoMbr.KeyDown6
		
		On Error Resume Next
		Err.Clear()
		
		Dim Wk_Col As Short
		Dim Wk_Row As Short
		
		If KeyCode = VBRUN.KeyCodeConstants.vbKeyDelete Then 'ＤＥＬＥＴＥキーが応化された場合
			Wk_Col = grdCoMbr.Col
			Wk_Row = grdCoMbr.Row
			If Wk_Row = 1 Then
				' TODO: CELL_TEST 共通関数 OK
				grdCoMbr.Cell(VSFlex7L.CellPropertySettings.flexcpText, 1, Wk_Col, 5, Wk_Col) = ""
				L_MbrGP(Wk_Col) = 0
				L_MbrCD(Wk_Col) = 0
			ElseIf Wk_Row = 2 Then
                grdCoMbr.TextMatrix(Wk_Row, Wk_Col) = ""
				L_MbrCD(Wk_Col) = 0
			End If
		End If
		
	End Sub

	'----------------------------------------------------------
	' 概要          個人会員フレキシブルグリットキーダウンイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Sub grdPsnMbr_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdPsnMbr.KeyDown6
		
		On Error Resume Next
		Err.Clear()
		
		Dim Wk_Col As Short
		Dim Wk_Row As Short
		
		If KeyCode = VBRUN.KeyCodeConstants.vbKeyDelete Then 'ＤＥＬＥＴＥキーが応化された場合
			Wk_Col = grdPsnMbr.Col
			Wk_Row = grdPsnMbr.Row
			If Wk_Row = 1 Then
				' TODO: CELL_TEST 共通関数 OK
				grdPsnMbr.Cell(VSFlex7L.CellPropertySettings.flexcpText, 1, Wk_Col, 5, Wk_Col) = ""
				L_MbrGP(Wk_Col) = 0
				L_MbrCD(Wk_Col) = 0
			ElseIf Wk_Row = 2 Then
                grdPsnMbr.TextMatrix(Wk_Row, Wk_Col) = ""
				L_MbrCD(Wk_Col) = 0
			End If
			
		End If
		
	End Sub

	'----------------------------------------------------------
	'概要
	'       新規登録で、お客様接触履歴を登録する場合に、
	'       レコードセットに対して採番されたお客様コードを設定する
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 処理結果(SUCCESS:正常、FAILURE:異常)
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Function setCstCdtoCntHst(ByRef cstcd As String, ByRef rstCntHst As ADODB.RecordSet) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Do While Not rstCntHst.EOF
			If IsNull6(rstCntHst.Fields("cst_cd").Value) = True Then
				rstCntHst.Fields("cst_cd").Value = cstcd
			End If
			rstCntHst.MoveNext()
		Loop
		
		If Err.Number <> 0 Then
			Return FAILURE
		Else
			Return SUCCESS
		End If
		
	End Function

	'----------------------------------------------------------
	' 概要          担当者フレキシブルグリットキーダウンイベント
	' 担当者        小岩　貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/05
	'----------------------------------------------------------
	Private Sub grdCoPic_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdCoPic.KeyDown6
		
		On Error Resume Next
		Err.Clear()
		
		Dim Wk_Col As Short
		Dim Wk_Row As Short
		
		If KeyCode = VBRUN.KeyCodeConstants.vbKeyDelete Then 'ＤＥＬＥＴＥキーが応化された場合
			Wk_Col = grdCoPic.Col
			Wk_Row = grdCoPic.Row
			If Wk_Row = 1 Then
				
				' TODO: CELL_TEST 共通関数 OK
				grdCoPic.Cell(VSFlex7L.CellPropertySettings.flexcpText, 1, Wk_Col, 6, Wk_Col) = ""
				
			End If
			
		End If
		
	End Sub

	'----------------------------------------------------------
	'概要
	'   ある車両があるお客様の現有車かどうかを調べる
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   CstCD       , I , お客様コード
	'   FrmHed      , I , 車両フレームナンバーHEAD
	'   Frmno       , I , 車両フレームナンバー
	'   戻り値      , O , 処理結果(0:現有車である、1:現有車でない、2:システムエラー)
	'履歴
	'   新規作成：2001/08/23
	'----------------------------------------------------------
	Private Function chkIsOwnCar(ByRef cstcd As String, ByRef frmhed As String, ByRef frmno As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim rstChkOwncar As ADODB.RecordSet
		Dim strSQL As String = "SELECT * FROM ttb_gdsinf WHERE Cst_cd = " & ZZ00_com.com_convSQL(cstcd) & " AND gds_frmhed =" & ZZ00_com.com_convSQL(frmhed) & ""
		Dim ret As Short
		Dim btnret As Short
		
		If frmno <> "" Then
			strSQL = strSQL & " AND gds_frmno =" & ZZ00_com.com_convSQL(frmno) & ""
		Else
			strSQL &= " AND gds_frmno IS NULL "
		End If
		strSQL &= " AND del_flg = 0"
		
		'SQL実行
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", rstChkOwncar)
		rstChkOwncar.Close()
		rstChkOwncar = Nothing
		'システムエラー
		If ret > 1 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, CurID, "chkIsOwnCar", Err.Number, "保有車チェック処理異常")
			
			Return 2
		End If
		
		'処理結果判定
		'レコードが存在した場合
		If ret = 0 Then
			'現有車であるとして処理終了
			Return 0
			'レコードが存在しない場合
		ElseIf ret = 1 Then
			'現有車でないとして処理終了
			Return 1
		End If
		
	End Function

	'--------------------------------------
	'概要
	'   コンボボックス フォントサイズ設定 (コントロールの動作不定のため)
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻り値
	'  なし
	'履歴
	'2001/10/01  新規作成
	'--------------------------------------
	Private Sub Combo_Size(ByVal frmForm As VB6Form)
		
		Err.Clear()
		On Error Resume Next
		
		Dim cboCombo As Object = Nothing 'コンボボックスオブジェクト
		Dim Cnt As Short '汎用カウンタ
		
		Err.Clear()
		On Error Resume Next
		
		For Each cboCombo In frmForm.Controls6
			With cboCombo
				If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then 'コントロールがxCombo Or xDropの場合
					.Font.Size = 9 'フォントのサイズを9ptに変更
					.CaptionFont.Size = 9 'キャプションフォントのサイズを9ptに変更
					
					For Cnt = 0 To .ListCount - 1
						.ItemFont(Cnt) = .Font
					Next
				End If
			End With
		Next
		
		Err.Clear()

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　請求書発行チェックボックスクリック
	'担当者
	'　　秦　浩子
	'戻り値     ：　　なし
	'履歴       ：　 新規作成　STEP2対応：2001/10/15
	'--------------------------------------------------------------
	Private Sub chkBill_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		'請求書発行の場合
		If Index = 0 Then
			If chkBill(0).Value = 0 Then
				cboBillDay(0).Enabled = False
				cboBillDay(0).SelectedIndex = 0
			Else
				cboBillDay(0).Enabled = True
			End If
			'請求書発行しない場合
		Else
			If chkBill(1).Value = 0 Then
				cboBillDay(1).Enabled = False
				cboBillDay(1).SelectedIndex = 0
			Else
				cboBillDay(1).Enabled = True
			End If
		End If
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　フォームロード時、検索後画面入力内容配列取得関数
	'担当者
	'　　秦　浩子
	'戻り値
	'　　なし
	'履歴
	'　 新規作成：2001/10/17
	'--------------------------------------------------------------
	Private Sub TextBefore_Get()
		
		On Error Resume Next
		Err.Clear()
		
		Text_Before(1) = cboPicnm.Text
		Text_Before(2) = txtCststd(0).Text
		Text_Before(3) = txtCststd(1).Text
		Text_Before(4) = txtCststd(2).Text
		Text_Before(5) = txtCststd(3).Text
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
		If imBirthday.Value Is Nothing Then
			Text_Before(6) = vbNullString
		Else
			Text_Before(6) = imBirthday.Value
		End If
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////
		Text_Before(7) = txtPsnZip.Text
		Text_Before(8) = txtCstPsn(0).Text
		Text_Before(9) = txtCstPsn(1).Text
		Text_Before(10) = txtCstPsn(2).Text
		Text_Before(11) = txtCstPsn(3).Text
		Text_Before(12) = txtCstPsn(4).Text
		Text_Before(13) = txtCstPsn(5).Text
		Text_Before(14) = txtCstPsn(6).Text
		Text_Before(15) = txtCstPsn(7).Text
		Text_Before(16) = txtCstPsn(8).Text
		Text_Before(17) = txtCstPsn(9).Text
		Text_Before(18) = txtCstPsn(10).Text
		Text_Before(19) = cboCstPsn(0).Text
		Text_Before(20) = cboCstPsn(2).Text
		Text_Before(21) = cboCstPsn(3).Text
		Text_Before(22) = cboCstPsn(4).Text
		Text_Before(23) = cboCstPsn(5).Text
		Text_Before(24) = cboCstPsn(6).Text
		Text_Before(25) = cboCstPsnL.Text
		Text_Before(26) = chkDM1.Value
		Text_Before(27) = chkBill(0).Value
		Text_Before(28) = chkBill(1).Value
		Text_Before(29) = cboBillDay(0).Text
		Text_Before(30) = cboBillDay(1).Text
		Text_Before(31) = txtMemo1.Text
		Text_Before(32) = txtCoZip.Text
		Text_Before(33) = txtCstCo(0).Text
		Text_Before(34) = txtCstCo(1).Text
		Text_Before(35) = txtCstCo(2).Text
		Text_Before(36) = txtCstCo(3).Text
		Text_Before(37) = txtCstCo(4).Text
		Text_Before(38) = chkDM2.Value
		Text_Before(39) = cboCstCo(0).Text
		Text_Before(40) = cboCstCo(1).Text
		Text_Before(41) = cboCstCo(2).Text
		Text_Before(42) = cboCstCo(3).Text
		Text_Before(43) = txtCoMemo.Text
		Text_Before(44) = picPicture.Handle

	End Sub
	
	'--------------------------------------------------------------
	'概要
	'　　ボタン押下時画面入力内容配列取得関数
	'担当者
	'　　秦　浩子
	'戻り値
	'　　なし
	'履歴
	'　 新規作成：2001/10/17
	'--------------------------------------------------------------
	Private Sub TextAfter_Get()
		
		On Error Resume Next
		Err.Clear()
		
		Text_After(1) = cboPicnm.Text
		Text_After(2) = txtCststd(0).Text
		Text_After(3) = txtCststd(1).Text
		Text_After(4) = txtCststd(2).Text
		Text_After(5) = txtCststd(3).Text
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_S /////
		If imBirthday.Value Is Nothing Then
			Text_After(6) = vbNullString
		Else
			Text_After(6) = imBirthday.Value
		End If
		'/////修正 2003/12/08 江崎 Ver3.00 調整項目No204対応_E /////
		Text_After(7) = txtPsnZip.Text
		Text_After(8) = txtCstPsn(0).Text
		Text_After(9) = txtCstPsn(1).Text
		Text_After(10) = txtCstPsn(2).Text
		Text_After(11) = txtCstPsn(3).Text
		Text_After(12) = txtCstPsn(4).Text
		Text_After(13) = txtCstPsn(5).Text
		Text_After(14) = txtCstPsn(6).Text
		Text_After(15) = txtCstPsn(7).Text
		Text_After(16) = txtCstPsn(8).Text
		Text_After(17) = txtCstPsn(9).Text
		Text_After(18) = txtCstPsn(10).Text
		Text_After(19) = cboCstPsn(0).Text
		Text_After(20) = cboCstPsn(2).Text
		Text_After(21) = cboCstPsn(3).Text
		Text_After(22) = cboCstPsn(4).Text
		Text_After(23) = cboCstPsn(5).Text
		Text_After(24) = cboCstPsn(6).Text
		Text_After(25) = cboCstPsnL.Text
		Text_After(26) = chkDM1.Value
		Text_After(27) = chkBill(0).Value
		Text_After(28) = chkBill(1).Value
		Text_After(29) = cboBillDay(0).Text
		Text_After(30) = cboBillDay(1).Text
		Text_After(31) = txtMemo1.Text
		Text_After(32) = txtCoZip.Text
		Text_After(33) = txtCstCo(0).Text
		Text_After(34) = txtCstCo(1).Text
		Text_After(35) = txtCstCo(2).Text
		Text_After(36) = txtCstCo(3).Text
		Text_After(37) = txtCstCo(4).Text
		Text_After(38) = chkDM2.Value
		Text_After(39) = cboCstCo(0).Text
		Text_After(40) = cboCstCo(1).Text
		Text_After(41) = cboCstCo(2).Text
		Text_After(42) = cboCstCo(3).Text
		Text_After(43) = txtCoMemo.Text
		Text_After(44) = picPicture.Handle

	End Sub

	'--------------------------------------------------------------
	'概要
	'　　画面入力内容配列チェック関数
	'　　フォームロード時と比較し変更されている場合はTRUEを返す
	'担当者
	'　　秦　浩子
	'戻り値
	'　　なし
	'履歴
	'　 新規作成：2001/10/17
	'--------------------------------------------------------------
	Private Sub Text_Check(ByRef Change_Flg As Boolean)
		
		On Error Resume Next
		Err.Clear()
		
		Dim Cnt As Short
		For Cnt = 1 To 44
			If Trim(Text_Before(Cnt)) <> Trim(Text_After(Cnt)) Then
				Change_Flg = True
				Exit For
			Else
				Change_Flg = False
			End If
		Next
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　システムエラー発生時のボタン全て非活性
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/10/18
	'    修正    : 2004/12/22      SAGARA Ver4.0対応(調整項目7)
	'--------------------------------------------------------------
	Private Sub Errset_btn()
		
		On Error Resume Next
		Err.Clear()
		
		cmdFind.Enabled = False
		cmdReg.Enabled = False
		cmdDelete.Enabled = False
		cmdSelect.Enabled = False
		cmdLarge.Enabled = False
		cmdClear.Enabled = False
		cmdCarInsert.Enabled = False
		cmdCarUpdate.Enabled = False
		'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
		cmdCarDelete.Enabled = False
		'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
		cmdCstIns.Enabled = False
		cmdCstDel.Enabled = False
		cmdCarIns.Enabled = False
		cmdCarDel.Enabled = False
		cmdFmyIns.Enabled = False
		cmdFmyDel.Enabled = False
		cmdFmySel.Enabled = False
		cmdMenuSub(0).Enabled = False
		cmdMenuSub(1).Enabled = False
		cmdMenuSub(2).Enabled = False
		cmdMenuSub(3).Enabled = False
		cmdMenuSub(4).Enabled = False
		cmdMenuSub(5).Enabled = False
		cmdMenuSub(6).Enabled = False
		cmdMenuSub(7).Enabled = False
		cmdRePreview(0).Enabled = False
		cmdRePreview(1).Enabled = False
		cmddel.Enabled = False
		
	End Sub

	'----------------------------------------------------------
	' 概要          グリッドで更新不可能のエラーが起こったとき
	' 　　          VBのメッセージを表示しない
	' 担当者        秦　浩子
	' 履歴          新規作成：2001/10/23
	'----------------------------------------------------------
	Private Sub TDBGrid2_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles TDBGrid2.Error
		
		ShowMsgBox = False
		
	End Sub
	
	'----------------------------------------------------------
	' 概要          グリッドで更新不可能のエラーが起こったとき
	' 　　          VBのメッセージを表示しない
	' 担当者        秦　浩子
	' 履歴          新規作成：2001/10/23
	'----------------------------------------------------------
	Private Sub TDBGrid3_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles TDBGrid3.Error
		
		ShowMsgBox = False
		
	End Sub

	'--------------------------------------
	'概要
	'   コンボボックス 削除
	'担当者
	'      秦　浩子
	'履歴
	'2001/10/27  新規作成
	'--------------------------------------
    'Private Sub Combo_Del()

    '	Err.Clear()
    '	On Error Resume Next

    '	cboPicnm = Nothing
    '       cboCstPsn(0).Clear()
    '	cboCstPsn(2) = Nothing
    '	cboCstPsn(3) = Nothing
    '	cboCstPsn(4) = Nothing
    '	cboCstPsn(5) = Nothing
    '	cboCstPsn(6) = Nothing
    '	cboBillDay(0) = Nothing
    '	cboCstPsnL = Nothing
    '	cboCstCo(0) = Nothing
    '	cboCstCo(1) = Nothing
    '	cboCstCo(2) = Nothing
    '	cboCstCo(3) = Nothing
    '	cboBillDay(1) = Nothing

    '	Err.Clear()

    'End Sub
	
	'--------------------------------------------------------------
	'概要
	'　　読み仮名自動入力
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/11/09
	'--------------------------------------------------------------
	' 漢字変換に使用された読み仮名をｶﾅのｺﾝﾄﾛｰﾙに設定
	' MODIFIED esaki start
	'Private Sub txtCststd_Furigana(ByRef Index As Short, ByRef Yomi As String)

	'	Err.Clear()
	'	On Error Resume Next

	'	Select Case Index
	'		Case 1, 3
	'			txtCststd(Index - 1).Text = txtCststd(Index - 1).Text & Yomi
	'	End Select
	'End Sub
	Private Sub txtCststd_Furigana(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtCststd_000.TextChanged, txtCststd_001.TextChanged, txtCststd_002.TextChanged, txtCststd_003.TextChanged
		If sender.Equals(txtCststd_001) Then
			GcIme1.SetReadingStringOutput(txtCststd_001, New GrapeCity.Win.Editors.ReadingStringOutput(txtCststd_000, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
		Else
			GcIme1.SetReadingStringOutput(txtCststd_003, New GrapeCity.Win.Editors.ReadingStringOutput(txtCststd_002, GrapeCity.Win.Editors.ReadingStringOutputMode.Append))
		End If
	End Sub
	' MODIFIED esaki end

	'--------------------------------------------------------------
	'概要
	'　　写真削除ボタン押下時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/11/12
	'--------------------------------------------------------------
	Private Sub cmdDelpicture_Click() Handles cmdDelpicture.Click
		
		Err.Clear()
		On Error Resume Next
		
		Dim intPushBtn As Short
		
		'確認メッセージ表示
		Call ZZ00_com.com_showMessage("K000Q35", Me.hWnd, intPushBtn)
		If intPushBtn = MsgBoxResult.No Then
			Exit Sub
		End If
		
		'画面上の画像を削除
		picPicture.Picture = LoadPicture6()
		picPicture.Tag = ""
		
		cmdDelpicture.Enabled = False
		
		'TempのImageをKILL
		Kill((mWk_Path & "\TempCst"))
		Err.Clear()
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　補助ボタン押下時
	'担当者
	'　　秦　浩子
	'履歴
	'　  新規作成：2001/11/14
	'    修正    :2004/12/22     SAGARA Ver4.0対応(調整項目7)
	'--------------------------------------------------------------
	Private Sub cmdMenuSub_Click(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		Dim ret As Short 'リターンコード
		Dim intPushBtn As Short '押下ボタン番号
		Dim strGyoumuID As String = "" '業務ＩＤ
		Dim strGyoumuNM As String = "" 'メッセージ用遷移先画面名
		Dim S_CstCD As String = "" 'お客様コード
		Dim S_FrmHed As String = "" 'フレームヘッド
		Dim S_FrmNo As String = "" 'フレームナンバー
		Dim Change_Flg As Boolean '変更フラグ
		Dim BsnCd As String = "" '商談番号
		
		'********************************************************************
		''お客様コード、グリッド選択行チェック
		'********************************************************************
		'お客様コードがない場合
		If txtCstID.Text = "" Then
			'お客様登録されていませんのメッセージ表示
			Call ZZ00_com.com_showMessage("KJ01E31", Me.hWnd, intPushBtn)
			Exit Sub
		End If
		'グリッドの選択行がない場合
		Select Case Index
				'グリッドの選択行がありませんのメッセージ表示
			Case 0, 1, 2, 3, 6, 7
				If TDBGrid1.Row < 1 Then
					Call ZZ00_com.com_showMessage("KJ01E44", Me.hWnd, intPushBtn)
					Exit Sub
				End If
			Case 4
				If TDBGrid2.Row < 1 Then
					Call ZZ00_com.com_showMessage("KJ01E45", Me.hWnd, intPushBtn)
					Exit Sub
				End If
			Case 5
				If TDBGrid3.Row < 1 Then
					Call ZZ00_com.com_showMessage("KJ01E45", Me.hWnd, intPushBtn)
					Exit Sub
				End If
		End Select
		
		'********************************************************************
		''変更チェック
		'********************************************************************
		'現在のテキスト内容を取得
		Call TextAfter_Get()
		'フォームロード時と比較
		Call Text_Check(Change_Flg)
		'フォームロード時と変更がなければグリッドに変更がないかチェック
		
		If Change_Flg = False Then
			With grdPsnMbr
				If .Rows - .FixedRows < 1 Then
					Change_Flg = pOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = pOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With grdCoPic
				If .Rows - .FixedRows < 1 Then
					Change_Flg = cOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = cOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With grdCoMbr
				If .Rows - .FixedRows < 1 Then
					Change_Flg = mOldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = mOldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid2
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T2OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T2OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid3
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T3OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T3OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		If Change_Flg = False Then
			With TDBGrid4
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T4OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T4OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		
		If Change_Flg = False Then
			With TDBGrid5
				If .Rows - .FixedRows < 1 Then
					Change_Flg = T5OldValue <> ""
				Else
					' TODO: CELL_TEST OK
					Change_Flg = T5OldValue <> .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				End If
			End With
		End If
		
		Select Case Index
				
				'修理商談
			Case 0
				strGyoumuNM = "修理商談業務"
				'クイック
			Case 1
				strGyoumuNM = "クイックサービス業務"
				'登録書類
			Case 2
				strGyoumuNM = "登録書類発行業務"
				'自賠責
			Case 3
				strGyoumuNM = "自賠責保険証発行業務"
				'製品商談
			Case 6
				strGyoumuNM = "製品商談業務"
				'仕入管理
			Case 7
				strGyoumuNM = "仕入管理業務"
				'商談表示(お客様)
			Case 4
                BsnCd = TDBGrid2.TextMatrix(TDBGrid2.Row, 4)
				'商談番号の上1桁で業務を区別する
				Select Case VB.Left(BsnCd, 1)
						'製品商談
					Case "G"
						strGyoumuNM = "製品商談業務"
						'修理商談
					Case "R"
						strGyoumuNM = "修理商談業務"
						'クイック
					Case "Q"
						strGyoumuNM = "クイックサービス業務"
				End Select
				'商談表示(商談)
			Case 5
                BsnCd = TDBGrid3.TextMatrix(TDBGrid3.Row, 8)
				'商談番号の上1桁で業務を区別する
				Select Case VB.Left(BsnCd, 1)
						'製品商談
					Case "G"
						strGyoumuNM = "製品商談業務"
						'修理商談
					Case "R"
						strGyoumuNM = "修理商談業務"
						'クイック
					Case "Q"
						strGyoumuNM = "クイックサービス業務"
				End Select
		End Select
		
		'変更されているとTRUE
		If Change_Flg = True Then
			'確認メッセージ
			Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, intPushBtn, strGyoumuNM)
			'「キャンセル」を押下時
			If intPushBtn = MsgBoxResult.Cancel Then
				Exit Sub
			End If
		End If
		
		'********************************************************************
		''引継ぎパラメータ変数を初期化
		'********************************************************************
		S_CstCD = "" 'お客様コード
		S_FrmHed = "" 'フレームヘッド
		S_FrmNo = "" 'フレームナンバー
		BsnCd = "" '商談番号
		'/////追加_S 2004/01/16 江崎 Ver3.00 /////
		'補助ボタン押下時は現在表示している情報を遷移先に渡す
		gPrevFrmID = ""
		'/////追加_E 2004/01/16 江崎 Ver3.00 ////
		
		'********************************************************************
		''業務間画面遷移
		'********************************************************************
		Select Case Index
				
				'修理商談
			Case 0
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "SY01"
				'クイック
			Case 1
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "BY01"
				'登録書類
			Case 2
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "TR01"
				'自賠責
			Case 3
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "JB01"
				'製品商談
			Case 6
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "SH01"
				'仕入管理
			Case 7
				S_CstCD = txtCstID.Text
				'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
                S_FrmHed = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
                S_FrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
				'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
				strGyoumuID = "ZK01"
				'商談表示(お客様)
			Case 4
				'商談番号が存在するかチェック
				ret = chk_BsnCd(Index, BsnCd, strGyoumuID, strGyoumuNM)
				If ret = 0 Then
					
				ElseIf ret = 2 Then
					Exit Sub
				Else
					'エラーメッセージ表示
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, ret, CurID, "cmdFrm_Click", CStr(Err.Number))
					'エラー発生時のボタン設定
					Call Errset_btn()
					Exit Sub
				End If
				
				'商談表示(商談)
			Case 5
				'商談番号が存在するかチェック
				ret = chk_BsnCd(Index, BsnCd, strGyoumuID, strGyoumuNM)
				If ret = 0 Then
					
				ElseIf ret = 2 Then
					Exit Sub
				Else
					'エラーメッセージ表示
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, ret, CurID, "cmdFrm_Click", CStr(Err.Number))
					'エラー発生時のボタン設定
					Call Errset_btn()
					Exit Sub
				End If
				
		End Select
		
		'業務規制チェック関数呼び出し
		ret = ZZ00_com.com_chkAplExec(objCon, objConTmp, strGyoumuID, Me.hWnd)
		If ret <> 0 Then
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000E15", Me.hWnd, intPushBtn)
			Exit Sub
		End If
		
		'********************************************************************
		''業務間画面遷移
		'********************************************************************
        ret = ZZ00_com.com_SetARGVEx(objConTmp, gPrevFrmID, "KJ01", strGyoumuID, pRegFlg, gPrevFrmData, S_CstCD, S_FrmHed, S_FrmNo, BsnCd, , , , , SSGridTag.SelectedIndex)
		
		'********************************************************************
		''画像ファイルを削除する
		'********************************************************************
		If Dir6(mWk_Path & "\TempCst", FileAttribute.Normal) <> vbNullString Then
			Kill((mWk_Path & "\TempCst"))
			Err.Clear()
		End If
		
		'********************************************************************
		' 画面を閉じる
		'********************************************************************
		Unload6(Me)
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　商談番号存在チェック
	'担当者
	'　　秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'   btn_no       , I , 商談表示(お客様:4,車両:5)
	'   BsnCd        , O , 商談番号
	'履歴
	'　  新規作成：2001/11/14
	'--------------------------------------------------------------
	Private Function chk_BsnCd(ByRef btn_no As Short, ByRef BsnCd As String, ByRef strGyoumuID As String, ByRef strGyoumuNM As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Rs As ADODB.RecordSet
		Dim strSQL As String = ""
		Dim Gyoumu As String = ""
		Dim ret As Short
		Dim btnret As Short
		Dim BSNstatus As String = ""
		
		'商談番号,ステータスを取得
		'商談表示(お客様)の場合
		If btn_no = 4 Then
            BsnCd = TDBGrid2.TextMatrix(TDBGrid2.Row, 4)
            BSNstatus = TDBGrid2.TextMatrix(TDBGrid2.Row, 5)
			'商談表示(車両)の場合
		Else
            BsnCd = TDBGrid3.TextMatrix(TDBGrid3.Row, 8)
            BSNstatus = TDBGrid3.TextMatrix(TDBGrid3.Row, 9)
		End If
		
		'商談番号の上1桁で業務を区別する
		Gyoumu = VB.Left(BsnCd, 1)
		
		'商談、修理、クイックの商談番号でない場合はメッセージ表示し、処理を抜ける
		Select Case Gyoumu
				'クイックでレジスト登録されていない場合はメッセージ表示し、処理を抜ける
			Case "Q"
				If pRegFlg <> Regist Then
					'該当商談は存在しませんのメッセージ表示
					Call ZZ00_com.com_showMessage("KJ01E46", Me.hWnd, btnret)
					Return 2
				End If
			Case "G"
				If pRegFlg <> Regist Then
					If BSNstatus <> "10" Then
						'該当商談は存在しませんのメッセージ表示
						Call ZZ00_com.com_showMessage("KJ01E46", Me.hWnd, btnret)
						Return 2
					End If
				End If
			Case "R"
				If pRegFlg <> Regist Then
					If BSNstatus <> "20" Then
						'該当商談は存在しませんのメッセージ表示
						Call ZZ00_com.com_showMessage("KJ01E46", Me.hWnd, btnret)
						Return 2
					End If
				End If
			Case Else
				'該当商談は存在しませんのメッセージ表示
				Call ZZ00_com.com_showMessage("KJ01E46", Me.hWnd, btnret)
				Return 2
		End Select
		
		'商談番号があるかチェック
		Select Case Gyoumu
				'製品商談
			Case "G"
				strGyoumuID = "SH01"
				strSQL = "SELECT * FROM TTB_BSNSTD WHERE bsn_cd = " & ZZ00_com.com_convSQL(BsnCd) & " AND del_flg = 0"
				'修理商談
			Case "R"
				strGyoumuID = "SY01"
				strSQL = "SELECT * FROM TTB_RPRSTD WHERE bsn_cd = " & ZZ00_com.com_convSQL(BsnCd) & " AND rpr_qcktypecd = '0' AND del_flg = 0"
				'クイック
			Case "Q"
				strGyoumuID = "BY01"
				strSQL = "SELECT * FROM TTB_RPRSTD WHERE bsn_cd = " & ZZ00_com.com_convSQL(BsnCd) & " AND rpr_qcktypecd IN('1','2') AND del_flg = 0"
		End Select
		
		'SQL実行
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs)
		If ret = 0 Then
			Return SUCCESS
		ElseIf ret = 1 Then
			'該当商談は存在しませんのメッセージ表示
			Call ZZ00_com.com_showMessage("KJ01E46", Me.hWnd, btnret)
			Return 2
		Else
			'エラーメッセージ表示
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, btnret, CurID, "chk_BsnCd", Err.Number, "商談番号チェック処理異常")
			Return FAILURE
		End If
		
	End Function
	
	'--------------------------------------
	'概要
	'  グリッドにてDELキー押下時、カラムをクリアする
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub TDBGrid2_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles TDBGrid2.KeyDown6
		
		' エラー抑止
        On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		
		With TDBGrid2
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col = 5 And .Row + 1 = .Rows Then 'セルが最右下である場合
						.Col = .FixedCols 'セルを最左端に移動する
						.Row = .FixedRows 'セルを最上段に移動する
						
						KeyCode = 0 '本来のTabキーを無効にする
					End If
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Deleteキー
					If .Col <> 2 Then
						Exit Sub
					End If
                    .TextMatrix(.Row, .Col) = vbNullString
			End Select
		End With
		
	End Sub
	
	'--------------------------------------
	'概要
	'  グリッドにてDELキー押下時、カラムをクリアする
	'
	'担当者
	'   太田
	'パラメータ
	'   戻り値          , O , 処理結果
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub TDBGrid3_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles TDBGrid3.KeyDown6
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short
		
		With TDBGrid3
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col = 8 And .Row + 1 = .Rows Then 'セルが最右下である場合
						.Col = .FixedCols 'セルを最左端に移動する
						.Row = .FixedRows 'セルを最上段に移動する
						
						KeyCode = 0 '本来のTabキーを無効にする
					End If
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Deleteキー
					If .Col <> 2 Then
						Exit Sub
					End If
					'///// 2002/07/04 HSY20-0002 故障対応-S /////
					'///// 2002/07/04 HSY20-0002 故障対応-E /////
			End Select
		End With
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　取引管理テーブルチェック
	'担当者
	'　　秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　  新規作成：2001/11/15
	'--------------------------------------------------------------
	Private Function chk_TRDINFMNG(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		''  ///// 2002/06/25 故障対応-S /////
		
		'変数定義
		Dim ret As Short 'リターンコード
		Dim strSQL As String = "SELECT * " 'ＳＱＬ文
		Dim wkrsObj As ADODB.RecordSet 'レコードセットオブジェクト
		Dim UriKanriNo As String = "" '取引管理番号（売掛残高テーブル）
		Dim curUrikakeZan As Decimal '前月残高（売掛残高テーブル）
		Dim sumKASI As Decimal '貸方合計
		Dim sumKARI As Decimal '借方合計
		Dim wkZankin As Decimal '作業用売掛残高
		
		'**************************************************
		'*  初期化
		'**************************************************
		'----戻り値初期化
		chk_TRDINFMNG = FAILURE
		
		'**************************************************
		'*  売掛残高管理テーブルよりデータ取得
		'**************************************************
		'----売掛残高管理テーブルより売掛残高を取得
		strSQL &= "FROM TTB_DEPTALL "
		strSQL &= "WHERE "
		strSQL = strSQL & "cst_cd = " & ZZ00_com.com_convSQL(txtCstID.Text) & " "
		
		'----売掛金残高取得ＳＱＬの発行
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", wkrsObj)
		
		'ＤＢエラーチェック処理
		Select Case ret
			Case 0 '正常処理
				UriKanriNo = wkrsObj.Fields("bus_code").Value
				curUrikakeZan = wkrsObj.Fields("dept_all").Value
			Case 1 'データゼロ件時
				UriKanriNo = ""
				curUrikakeZan = 0
			Case 2, 3 'データベースエラー発生時
				ErrNo = Err.Number
                ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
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
		strSQL = strSQL & "WHERE cst_cd =" & ZZ00_com.com_convSQL(txtCstID.Text) & " AND "
		strSQL &= "((buycrd_cd IN (1031,1032,1033,1039)) OR "
		strSQL &= "(slscrd_cd IN (1031,1032,1033,1039))) "
		
		'売掛残高管理テーブルにデータが存在した場合、売掛残高を管理している
		'取引番号以降の売掛金残高を算出する
		If UriKanriNo <> "" Then
			'///// 2002/11/27 江崎 Ver2.01 売掛故障 対応_S/////
			strSQL = strSQL & "AND FORMAT$(trd_date,'YYYYMMDD') & trdmng_cd > '" & UriKanriNo & "'"
			'///// 2002/11/27 江崎 Ver2.01 売掛故障 対応_E/////
		End If
		
		'-----前月残高データ取得ＳＱＬ発行-----
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, vbNullString, wkrsObj)
		
		'エラーチェック処理
		Select Case ret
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
				ErrNo = Err.Number
                ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
				wkrsObj = Nothing
				Exit Function
		End Select
		
		wkrsObj = Nothing
		
		'----残高の計算
		wkZankin = (sumKARI - sumKASI) + curUrikakeZan
		
		'----残高判定
		If wkZankin = 0 Then
			Return SUCCESS
		Else
			Return CHECKERR
		End If
		''  ///// 2002/06/25 故障対応-E /////
		
	End Function

	'--------------------------------------------------------------
	'概要
	'　　有効商談存在チェック
	'担当者
	'　　秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　  新規作成：2001/11/15
	'--------------------------------------------------------------
	Private Function chk_OnBsn(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Rs As ADODB.RecordSet
		Dim strSQL As String = "SELECT * FROM TTB_BSNSTD WHERE cst_cd ='" & txtCstID.Text & "'AND ISNULL(gds_totaldate) = TRUE AND del_flg=0"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs, ErrNo)
		Dim btnret As Short
		
		'製品商談
		'///// 2002/11/18 江崎 Ver2.01 故障票HSY20-0015 対応_S/////
		'///// 2002/11/18 江崎 Ver2.01 故障票HSY20-0015 対応_E/////
		'レコードセットのオープン

		'0件は正常
		If ret = 1 Then
			'1件以上はチェックエラー
		ElseIf ret = 0 Then
			chk_OnBsn = CHECKERR
			Rs.Close()
			Rs = Nothing
			Exit Function
			'エラーが発生した場合は処理を抜ける
		Else
			ErrNo = Err.Number
            ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
			chk_OnBsn = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Rs.Close()
		Rs = Nothing
		
		'修理商談、クイック商談
		'///// 2002/11/18 江崎 Ver2.01 故障票HSY20-0015 対応_S/////
		strSQL = "SELECT * FROM TTB_RPRSTD WHERE cst_cd = '" & txtCstID.Text & "' AND ISNULL(rpr_totaldate) = TRUE AND del_flg = 0"
		'///// 2002/11/18 江崎 Ver2.01 故障票HSY20-0015 対応_E/////
		'レコードセットのオープン
		
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs, ErrNo)
		
		'0件は正常
		If ret = 1 Then
			chk_OnBsn = SUCCESS
			'1件以上はチェックエラー
		ElseIf ret = 0 Then
			chk_OnBsn = CHECKERR
			Rs.Close()
			Rs = Nothing
			Exit Function
			'エラーが発生した場合は処理を抜ける
		Else
			ErrNo = Err.Number
            ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
			chk_OnBsn = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Rs.Close()
		Rs = Nothing

	End Function

	'--------------------------------------------------------------
	'概要
	'　　有効入金存在チェック
	'担当者
	'　　江崎　泰光
	'ﾊﾟﾗﾒｰﾀ
	'履歴
	'　  新規作成：2002/11/29
	'--------------------------------------------------------------
	Private Function chk_OnPayMng(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Rs As ADODB.RecordSet
		Dim strSQL As String = "SELECT ctl_date FROM MTB_STOREINF"
		Dim ret As Short = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs, ErrNo)
		Dim btnret As Short
		Dim ctl_date As String = ""
		
		'管理年月取得
		'レコードセットのオープン

		'管理年月取得
		If ret = 0 Then
			ctl_date = Rs.Fields("ctl_date").Value
			'0件なら管理年月未設定
		ElseIf ret = 1 Then
			chk_OnPayMng = SUCCESS
			Rs.Close()
			Rs = Nothing
			Exit Function
			'エラーが発生した場合は処理を抜ける
		Else
			ErrNo = Err.Number
            ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
			chk_OnPayMng = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Rs.Close()
		Rs = Nothing

		'月締め未入金チェック
		strSQL = "SELECT * FROM TTB_PAYMNG WHERE cst_cd ='" & txtCstID.Text & "'AND FORMAT(pay_date,'YYYYMM') >= '" & ctl_date & "' AND del_flg=0"
		'レコードセットのオープン
		
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs, ErrNo)
		
		'0件は正常
		If ret = 1 Then
			'1件以上はチェックエラー
		ElseIf ret = 0 Then
			chk_OnPayMng = CHECKERR
			Rs.Close()
			Rs = Nothing
			Exit Function
			'エラーが発生した場合は処理を抜ける
		Else
			ErrNo = Err.Number
            ErrMsg = Err.Description & " : " & objCon.Errors(0).SQLState
			chk_OnPayMng = FAILURE
			Rs.Close()
			Rs = Nothing
			Exit Function
		End If
		
		Rs.Close()
		Rs = Nothing
		
		Return SUCCESS
		
	End Function

	Private Sub txtPsnZip_LostFocus() Handles txtPsnZip.LostFocus
		
		On Error Resume Next
		
		Dim intRtn As Short
		Dim strAddress As String = ""
		
		If BeforeData = txtPsnZip.Text Then
			Exit Sub
		End If
		
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		'スペース検索
		If InStr(txtPsnZip.Value, Space(1)) <> 0 Then
			Exit Sub
		End If
		
		'住所取得処理
		If Len6(txtPsnZip.Value) = 7 Then
			intRtn = ZZ00_com.com_getAddr(txtPsnZip.Value, strAddress)
			If intRtn = 0 And Err.Number = 0 Then
				txtCstPsn(0).Text = strAddress
			Else
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, CurID, "com_getAddr", CStr(Err.Number))
			End If
		End If
		
	End Sub

	Private Sub InitializeForm()
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		Dim objRecordset As ADODB.RecordSet
		
		Select Case gPrevFrmID
			Case "TR01"
			Case "KJ01"
				'商談番号が引き継がれた場合
				If gBsnCd <> "" Then
					SQLString = "SELECT TTB_BSNSTD.cst_cd " & "FROM TTB_BSNSTD " & "WHERE TTB_BSNSTD.bsn_cd = " & ZZ00_com.com_convSQL(gBsnCd) & " " & "UNION ALL " & "SELECT TTB_RPRSTD.cst_cd " & "FROM TTB_RPRSTD " & "WHERE TTB_RPRSTD.bsn_cd = " & ZZ00_com.com_convSQL(gBsnCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "商談番号変換:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						If rstRecordset.Fields("cst_cd").Value <> CSTID Then
							gCstCd = rstRecordset.Fields("cst_cd").Value
						End If
					End If
					
					If gPrevFrmData(9) <> "" Then
                        SSGridTag.SelectedTab = SSGridTag.TabPages(CShort(gPrevFrmData(9)))
					End If
				End If
				'自賠責発行番号が引き継がれた場合
				If gCalCd <> "" Then
					SQLString = "SELECT cst_cd " & "FROM HTB_CALPUB " & "WHERE cal_cd = " & ZZ00_com.com_convSQL(gCalCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "自賠責発行番号:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						gCstCd = rstRecordset.Fields("cst_cd").Value
					End If
				End If
				'入金管理番号が引き継がれた場合
				If gPaymngCd <> "" Then
					SQLString = "SELECT cst_cd " & "FROM TTB_PAYMNG " & "WHERE paymng_cd = " & ZZ00_com.com_convSQL(gPaymngCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "入金管理番号:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						gCstCd = rstRecordset.Fields("cst_cd").Value
					End If
				End If
			Case "SH01", "SY01", "BY01", "NM01"
				'商談番号が引き継がれた場合
				If gBsnCd <> "" Then
					SQLString = "SELECT TTB_BSNSTD.cst_cd " & "FROM TTB_BSNSTD " & "WHERE TTB_BSNSTD.bsn_cd = " & ZZ00_com.com_convSQL(gBsnCd) & " " & "UNION ALL " & "SELECT TTB_RPRSTD.cst_cd " & "FROM TTB_RPRSTD " & "WHERE TTB_RPRSTD.bsn_cd = " & ZZ00_com.com_convSQL(gBsnCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "商談番号変換:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						If rstRecordset.Fields("cst_cd").Value <> CSTID Then
							gCstCd = rstRecordset.Fields("cst_cd").Value
						End If
					End If
					
					If gPrevFrmData(9) <> "" Then
                        SSGridTag.SelectedTab = SSGridTag.TabPages(CShort(gPrevFrmData(9)))
					End If
				End If
				
			Case "UK01"
				'入金管理番号が引き継がれた場合
				If gPaymngCd <> "" Then
					SQLString = "SELECT cst_cd " & "FROM TTB_PAYMNG " & "WHERE paymng_cd = " & ZZ00_com.com_convSQL(gPaymngCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "入金管理番号:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						gCstCd = rstRecordset.Fields("cst_cd").Value
					End If
				End If
				
			Case "JB01"
				'自賠責発行番号が引き継がれた場合
				If gCalCd <> "" Then
					SQLString = "SELECT cst_cd " & "FROM HTB_CALPUB " & "WHERE cal_cd = " & ZZ00_com.com_convSQL(gCalCd) & ""
					RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstRecordset)
					If RetVal > 1 Then 'システムエラー時
						Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "自賠責発行番号:" & CStr(RetVal))
						Call Errset_btn()
						rstRecordset.Close()
						rstRecordset = Nothing
						Exit Sub
					End If
					
					If rstRecordset.EOF = False Then
						gCstCd = rstRecordset.Fields("cst_cd").Value
					End If
				End If
				
			Case "ZK01"
				gFrmNoH = ""
				gFrmNoL = ""
				gSprstcCd = ""
		End Select
		
		'お客様コードが引き継がれた場合
		If gCstCd <> "" Then
			
			'/// 2002/12/18 江崎 HPT21-0004対応 追加_S///
			'他業務より引き継いだお客様の削除チェック
			SQLString = "SELECT cst_cd " & "FROM TTB_CSTSTD " & "WHERE cst_cd = " & ZZ00_com.com_convSQL(gCstCd) & " AND del_flg = 0"
			RetVal = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", objRecordset)
			If RetVal = 1 Then '0件時はお客様情報の表示なし
				Call ZZ00_com.com_showMessage("KJ01I58", Me.hWnd, PshBtn)
				gCstCd = ""
				objRecordset.Close()
				objRecordset = Nothing
				Err.Clear()
				Exit Sub
			ElseIf RetVal > 1 Then 'システムエラー時
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PshBtn, CurID, "InitializeForm", CStr(Err.Number), "自賠責発行番号:" & CStr(RetVal))
				rstRecordset.Close()
				rstRecordset = Nothing
				Exit Sub
			End If
			'/// 2002/12/18 江崎 HPT21-0004対応 追加_E///
			
			txtCstID.Text = gCstCd
			
			RetVal = CShort(KJ01_SetCstAllData())
			If RetVal = False Then
				Exit Sub
			End If
		End If
		
		'フレーム番号が引き継がれた場合
		If gFrmNoH <> "" And gFrmNoL <> "" Then
			RetVal = TDBGrid1.FindRow(gFrmNoH & "-" & gFrmNoL, 0, 5)
			
			If RetVal > 0 Then
                SSGridTag.SelectedTab = SSGridTag.TabPages(0)
				TDBGrid1.Row = RetVal
			End If
		End If
		
	End Sub
	
	'--------------------------------------
	'概要
	'   グリットコントロール項目設定
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/09/05  新規作成
	'--------------------------------------
	Private Sub Set_DbgridData2()
		
		Dim Index As Short '配列カウント
		Dim Rst As ADODB.RecordSet
		Dim ret As Short
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()

		Call setSesyokuJiyu(2)
		TDBGrid2.ColComboList(2) = ComboJiyuu
		TDBGrid2.ShowComboButton = True
		TDBGrid2.ColComboList(9) = "#" & "10" & ";" & "見積" & "|" & "#" & "11" & ";" & "成約" & "|" & "#" & "12" & ";" & "売上" & "|" & "#" & "20" & ";" & "見積" & "|" & "#" & "21" & ";" & "受付" & "|" & "#" & "22" & ";" & "売上" & "|" & "#" & "32" & ";" & "クイック" & "|" & "#" & "42" & ";" & "自賠責" & "|" & "#" & "13" & ";" & "見積取消" & "|" & "#" & "14" & ";" & "成約取消" & "|" & "#" & "15" & ";" & "売上取消" & "|" & "#" & "23" & ";" & "見積取消" & "|" & "#" & "24" & ";" & "受付取消" & "|" & "#" & "25" & ";" & "売上取消" & "|"
		
		objCntHstCstRst.MoveFirst()
		
		With TDBGrid2
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7L.EditableSettings.flexEDKbdMouse
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(1) = "yyyy/mm/dd"
            '.ColWidth(1) = 1000
            '.ColWidth(2) = 3300
            '.ColWidth(3) = 4500
            '.ColWidth(4) = 1200
            '.ColWidth(9) = 700
            .ColWidth(1) = .Width * (10 / 103)
            .ColWidth(2) = .Width * (15 / 103)
            .ColWidth(3) = .Width * (56 / 103)
            .ColWidth(4) = .Width * (11 / 103)
            .ColWidth(9) = .Width * (8 / 103)

			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(9) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(9) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "接触事由"
            .TextMatrix(0, 3) = "接触内容"
            .TextMatrix(0, 4) = "ご商談番号"
            .TextMatrix(0, 9) = "ｽﾃｰﾀｽ"
			
			.ColHidden(0) = True '接触履歴番号
			.ColHidden(6) = True '削除フラグ
			.ColHidden(7) = True '登録区分コード
			.ColHidden(8) = True 'お客様コード
			.ColHidden(5) = True 'ｽﾃｰﾀｽ
			
			Call MoveFirstCell(TDBGrid2)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With

	End Sub

	'--------------------------------------
	'概要
	'   グリットコントロール項目設定
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/09/05  新規作成
	'--------------------------------------
	Private Sub Set_DbgridData3()
		
		Dim Index As Short '配列カウント
		Dim Rst As ADODB.RecordSet
		Dim ret As Short
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		Call setValItmMdlTypFrm(2)
		TDBGrid3.ColComboList(2) = ComboKiType
		TDBGrid3.ShowComboButton = True
		TDBGrid3.ColComboList(13) = "#" & "10" & ";" & "見積" & "|" & "#" & "11" & ";" & "成約" & "|" & "#" & "12" & ";" & "売上" & "|" & "#" & "20" & ";" & "見積" & "|" & "#" & "21" & ";" & "受付" & "|" & "#" & "22" & ";" & "売上" & "|" & "#" & "32" & ";" & "クイック" & "|" & "#" & "42" & ";" & "自賠責" & "|" & "#" & "13" & ";" & "見積取消" & "|" & "#" & "14" & ";" & "成約取消" & "|" & "#" & "15" & ";" & "売上取消" & "|" & "#" & "23" & ";" & "見積取消" & "|" & "#" & "24" & ";" & "受付取消" & "|" & "#" & "25" & ";" & "売上取消" & "|"
		
		With TDBGrid3
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7L.EditableSettings.flexEDKbdMouse
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(1) = "yyyy/mm/dd"
			
            '.ColWidth(1) = 1200
            '.ColWidth(2) = 1600
            '.ColWidth(5) = 1200
            '.ColWidth(6) = 700
            '.ColWidth(7) = 4100
            '.ColWidth(8) = 1200
            '.ColWidth(13) = 700
            .ColWidth(1) = .Width * (10 / 103)
            .ColWidth(2) = .Width * (18 / 103)
            .ColWidth(5) = .Width * (12 / 103)
            .ColWidth(6) = .Width * (7 / 103)
            .ColWidth(7) = .Width * (34 / 103)
            .ColWidth(8) = .Width * (11 / 103)
            .ColWidth(13) = .Width * (8 / 103)

			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '表示用ステータス
			
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "商品機種-ﾀｲﾌﾟ"
            .TextMatrix(0, 5) = "走行距離(km)"
            .TextMatrix(0, 6) = "区分"
            .TextMatrix(0, 7) = "内容"
            .TextMatrix(0, 8) = "ご商談番号"
            .TextMatrix(0, 13) = "ｽﾃｰﾀｽ"
			
			.ColHidden(0) = True '番号
			.ColHidden(3) = True 'フレームナンバーHEAD
			.ColHidden(4) = True 'フレームナンバー
			.ColHidden(10) = True '登録区分コード
			.ColHidden(11) = True '履歴区分コード
			.ColHidden(12) = True '削除フラグ
			.ColHidden(9) = True 'ステータス
			.ColHidden(14) = True 'ステータス
			
			Call MoveFirstCell(TDBGrid3)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With

	End Sub
	
	'--------------------------------------
	'概要
	'   前有車グリットコントロール項目設定
	'担当者
	'   大沼　広志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2002/02/19  新規作成
	'--------------------------------------
	Private Sub Set_DbgridData5()
		On Error Resume Next
		Err.Clear()
		
		'前有車一覧ＤＢグリット設定
		With TDBGrid5
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExNone
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(0) = "yyyy/mm/dd"
			.ColFormat(1) = "yyyy/mm/dd"
			
			.ColWidth(0) = .Width / 8.3
			.ColWidth(1) = .Width / 8.3
			.ColWidth(2) = .Width / 8.3
			.ColWidth(3) = .Width / 8.3
			.ColWidth(4) = .Width / 8.3
			.ColWidth(5) = .Width / 8.3
			.ColWidth(6) = .Width / 8.3
			.ColWidth(7) = .Width / 8.3
			.ColHidden(8) = True '所有者履歴番号
			.ColHidden(9) = True '最終更新日時
			
			.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 0) = "保有開始年月日"
            .TextMatrix(0, 1) = "保有終了年月日"
            .TextMatrix(0, 2) = "メーカー"
            .TextMatrix(0, 3) = "機種"
            .TextMatrix(0, 4) = "タイプ"
            .TextMatrix(0, 5) = "カラー"
            .TextMatrix(0, 6) = "年式"
            .TextMatrix(0, 7) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
			
			Call MoveFirstCell(TDBGrid5)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
	End Sub
	
	'-------------------------------------
	'概要
	'   車両履歴システムデータベース更新処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/09/04  新規作成
	'-------------------------------------
	Private Function TDB3_Insert() As Short
		
		Dim iRtn As Short 'リターンコード
		Dim strMaxgds_hstcd As String = "" 'ＭＡＸ車両履歴番号
		Dim AdoRec As ADODB.RecordSet 'レコードセット
		Dim Wk_TypeNm As String = "" '商品機種－タイプ名
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim i As Short
		Dim intPushBtn As Short
		Dim SQLString As String = ""
		Dim Wk_Del() As Integer
		Dim j As Short
		
		On Error Resume Next
		Err.Clear()
		
		TDB3_Insert = 1
		'----接触履歴（車両）用レコードセットの作成SQL文
		SQLString = "SELECT a.gds_hstcd, " & "a.gds_hstdate, " & "a.gds_mdltypenm, " & "a.gds_frmhed, " & "a.gds_frmno, " & "a.gds_milarge, " & "a.gds_hsttype, " & "a.gds_hst, " & "a.bsn_cd, " & "a.bsn_statcd," & "a.cntrgt_typecd," & "a.hstrgt_typecd," & "a.del_flg,a.bsn_statcd,a.last_update " & "FROM    htb_gdshst as a , ttb_gdsinf as b , ttb_cststd as c " & "WHERE   b.cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " and " & "a.gds_frmhed = b.gds_frmhed and " & "a.gds_frmno = b.gds_frmno and " & "b.cst_cd = c.cst_cd and " & "a.del_flg = 0 and " & "b.del_flg = 0 and " & "c.del_flg = 0"
		
		'レコードセット作成(システムDBから）
		iRtn = ZZ00_com.com_makNewRecordset(objCon, SQLString, "", rstWk)
		
		If iRtn > 1 Then
			iRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "Htb_Gdshst_Insert", CStr(Err.Number), "車両履歴取得")
			Exit Function
		End If
		Err.Clear()
		'SELECTしたレコードセットに対して登録削除処理
		j = 0
		With rstWk
			'車両履歴の空行は削除
			For i = 1 To TDBGrid3.Rows - 1
				Select Case TDBGrid3.RowData(i)
					Case VSFlex7L.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						.AddNew()
						'ＭＡＸ車両履歴番号取得
						iRtn = ZZ00_com.com_makNewRecordset(objCon, "SELECT MAX(gds_hstcd) AS gds_hstcd FROM HTB_GDSHST", "", AdoRec)
						If iRtn <> 0 And iRtn <> 1 Then
							iRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "Htb_Gdshst_Insert", CStr(Err.Number), "ＭＡＸ履歴番号取得")
							TDB3_Insert = 2
							AdoRec = Nothing
							Exit Function
						End If
						If IsNull6(AdoRec.Fields("gds_hstcd").Value) Then
							strMaxgds_hstcd = "0000000001"
						Else
							strMaxgds_hstcd = Format6(CInt(AdoRec.Fields("gds_hstcd").Value) + 1, "0000000000")
						End If
						'レコードセット開放
						AdoRec.Close()
						AdoRec = Nothing
						
						'追加レコード設定
						.Fields("gds_hstcd").Value = strMaxgds_hstcd '車両履歴番号
						.Fields("gds_hstdate").Value = TDBGrid3.TextMatrix(i, 1) '履歴年月日
						.Fields("gds_mdltypenm").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 2))) '商品機種タイプ名
						.Fields("gds_frmhed").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 3))) 'フレームナンバーHEAD
						.Fields("gds_frmno").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 4))) 'フレームナンバー
						.Fields("gds_milarge").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 5))) '走行距離
						.Fields("gds_hsttype").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 6))) '履歴区分内容
						.Fields("gds_hst").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 7))) '履歴内容
						.Fields("bsn_cd").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 8))) 'ご商談番号(または証明書番号)
						.Fields("bsn_statcd").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 9))) '商談ステータスコード
						.Fields("cntrgt_typecd").Value = TDBGrid3.TextMatrix(i, 10) '登録区分コード
						.Fields("hstrgt_typecd").Value = TDBGrid3.TextMatrix(i, 11) '履歴区分コード
						.Fields("del_flg").Value = TDBGrid3.TextMatrix(i, 12) '削除フラグ   0:未削除(デフォルト)　-1:削除済
						.Fields("last_update").Value = Now '最終更新日時
						.Update()
					Case VSFlex7L.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						.Find("gds_hstcd = " & TDBGrid3.TextMatrix(i, 0))
						If Err.Number <> 0 Then
							'他端末更新エラー？
						End If
						
						.Fields("gds_hstdate").Value = TDBGrid3.TextMatrix(i, 1) '履歴年月日
						.Fields("gds_mdltypenm").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 2))) '商品機種タイプ名
						.Fields("gds_frmhed").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 3))) 'フレームナンバーHEAD
						.Fields("gds_frmno").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 4))) 'フレームナンバー
						.Fields("gds_milarge").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 5))) '走行距離
						.Fields("gds_hsttype").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 6))) '履歴区分内容
						.Fields("gds_hst").Value = convStr2Val(ByVal6(TDBGrid3.TextMatrix(i, 7))) '履歴内容
						.Fields("last_update").Value = Now '最終更新日時
						.Update()
				End Select
			Next
			
			For i = 1 To mDeletedGridData2.Count()
				.MoveFirst()
				.Find("gds_hstcd = " & Split6(mDeletedGridData2(i), ControlChars.Tab)(0))
				If Err.Number = 0 Then
					.Delete()
				End If
				Err.Clear()
			Next
			
		End With
		For i = j To 0 Step -1
			If i = 0 Then
				Exit For
			End If
			TDBGrid3.RemoveItem(Wk_Del(i))
		Next
		'正常終了
		Return 0
		
	End Function

	'-------------------------------------
	'概要
	'   お客様履歴システムデータベース更新処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/09/04  新規作成
	'-------------------------------------
	Private Function TDB2_Insert() As Boolean
		
		Dim iRtn As Short 'リターンコード
		Dim strMaxgds_hstcd As String = "" 'ＭＡＸ車両履歴番号
		Dim AdoRec As ADODB.RecordSet 'レコードセット
		Dim Wk_TypeNm As String = "" '商品機種－タイプ名
		Dim strSQL As String = ""
		Dim rstWk As ADODB.RecordSet
		Dim i As Short
		Dim intPushBtn As Short
		Dim Wk_Del() As Integer
		Dim j As Short
		On Error Resume Next
		Err.Clear()
		
		TDB2_Insert = False
		
		'お客様履歴をSELECT
		strSQL = " SELECT cnthst_cd, " & "cst_cntdate, " & "cntcause_cd, " & "cntcause, " & "bsn_cd, " & "bsn_statcd," & "del_flg," & "cntrgt_typecd," & "cst_cd ,bsn_statcd,last_update" & " FROM   htb_cnthst " & " WHERE  cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " and del_flg = 0"
		iRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", rstWk)
		
		If iRtn > 1 Then
			iRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "Htb_Gdshst_Insert", CStr(Err.Number), "車両履歴取得")
			Exit Function
		End If
		j = 0
		'SELECTしたレコードセットに対して登録削除処理
		With rstWk
			'接触履歴の空行は削除
			For i = 1 To TDBGrid2.Rows - 1
				If Len6(TDBGrid2.TextMatrix(i, 4)) < 1 Then
					If (TDBGrid2.TextMatrix(i, 1) = Format6(Now, "YYYY/MM/DD") And ((TDBGrid2.TextMatrix(i, 2) = "" Or TDBGrid2.TextMatrix(i, 2) = "-1" Or TDBGrid2.TextMatrix(i, 2) = "1") And TDBGrid2.TextMatrix(i, 3) = "")) Then
						If TDBGrid2.RowData(i) <> VSFlex7L.RowStatusSettings.flexrsNew Then
							' TODO: CELL_TEST OK
							mDeletedGridData.Add(TDBGrid2.Cell(VSFlex7L.CellPropertySettings.flexcpText, i, 0, i, TDBGrid2.Cols - 1))
							j += 1
							ReDim Preserve Wk_Del(j)
							Wk_Del(j) = i
						End If
						TDBGrid2.RowData(i) = VSFlex7L.RowStatusSettings.flexrsDeleted
					End If
				End If
				
				Select Case TDBGrid2.RowData(i)
					Case VSFlex7L.RowStatusSettings.flexrsNew '"追加"マークがついている場合
						'ＭＡＸ接触履歴番号取得
						iRtn = ZZ00_com.com_makNewRecordset(objCon, "SELECT MAX(cnthst_cd) AS cnthst_cd FROM HTB_CNTHST", "", AdoRec)
						If iRtn <> 0 And iRtn <> 1 Then
							iRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "Htb_Gdshst_Insert", CStr(Err.Number), "ＭＡＸ履歴番号取得")
							TDB2_Insert = FAILURE
							AdoRec = Nothing
							Exit Function
						End If
						If IsNull6(AdoRec.Fields("cnthst_cd").Value) Then
							strMaxgds_hstcd = "0000000001"
						Else
							strMaxgds_hstcd = Format6(CInt(AdoRec.Fields("cnthst_cd").Value) + 1, "0000000000")
						End If
						'レコードセット開放
						AdoRec.Close()
						AdoRec = Nothing
						
						'追加レコード設定
						.AddNew()
						.Fields("cnthst_cd").Value = strMaxgds_hstcd
						.Fields("cst_cd").Value = TDBGrid2.TextMatrix(i, 8) 'お客様コード
						.Fields("cst_cntdate").Value = TDBGrid2.TextMatrix(i, 1)
						.Fields("cntcause_cd").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 2)))
						.Fields("cntcause").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 3)))
						.Fields("bsn_cd").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 4))) 'ご商談番号
						.Fields("bsn_statcd").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 5))) 'ｽﾃｰﾀｽ
						.Fields("del_flg").Value = TDBGrid2.TextMatrix(i, 6) '削除フラグ
						.Fields("cntrgt_typecd").Value = TDBGrid2.TextMatrix(i, 7) '登録区分コード
						.Fields("last_update").Value = Now
						.Update()
					Case VSFlex7L.RowStatusSettings.flexrsModified '"変更"マークがついている場合
						.MoveFirst()
						.Find("cnthst_cd = " & TDBGrid2.TextMatrix(i, 0))
						If Err.Number <> 0 Then
							'他端末更新エラー？
						End If
						
						.Fields("cst_cntdate").Value = TDBGrid2.TextMatrix(i, 1)
						.Fields("cntcause_cd").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 2)))
						.Fields("cntcause").Value = convStr2Val(ByVal6(TDBGrid2.TextMatrix(i, 3)))
						.Fields("last_update").Value = Now
						.Update()
				End Select
			Next
			For i = 1 To mDeletedGridData.Count()
				.MoveFirst()
				.Find("cnthst_cd = " & Split6(mDeletedGridData(i), ControlChars.Tab)(0))
				If Err.Number = 0 Then
					.Delete()
				End If
				Err.Clear()
			Next
			
		End With
		For i = j To 0 Step -1
			If i = 0 Then
				Exit For
			End If
			TDBGrid2.RemoveItem(Wk_Del(i))
		Next
		'正常終了
		Return True
		
	End Function

	'--------------------------------------
	'概要
	'       文字列→Variant変換
	'担当者
	'       太田
	'ﾊﾟﾗﾒｰﾀ
	'   strValue    , I , 変換対象文字列
	'   戻り値      , O , 変換後のField型変数
	'履歴
	'   新規作成：2001/08/24
	'--------------------------------------
	Private Function convStr2Val(ByRef strValue As String) As Object
		
		On Error Resume Next
		Err.Clear()
		
		If strValue = vbNullString Then
			Return Null6
		Else
			Return strValue
		End If
		
	End Function
	
	'----------------------------------------------------------
	'概要
	'   お客様接触履歴削除
	'担当者
	'   太田 知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成：2001/08/25
	'----------------------------------------------------------
	Private Sub cmdCstDel_Click() Handles cmdCstDel.Click
		
		Dim iRtn As Short 'リターンコード
		Dim btnret As Short
		Dim ret As Short
		Dim i As Short
		
		On Error Resume Next
		Err.Clear()
		
		'画面抑止開始
		Me.Enabled = False
		
		'削除確認メッセージ
		ret = ZZ00_com.com_showMessage("KJ01Q16", Me.hWnd, btnret)
		
		If btnret = MsgBoxResult.Ok Then
			With TDBGrid2
				'手動設定履歴の場合、削除する
				If .TextMatrix(.Row, 7) = "0" Then
					If .RowData(.Row) <> VSFlex7L.RowStatusSettings.flexrsNew Then
						' TODO: CELL_TEST OK
						mDeletedGridData.Add(.Cell(VSFlex7L.CellPropertySettings.flexcpText, .Row, 0, .Row, .Cols - 1))
					End If
					
					'データを削除する
					.RemoveItem(.Row)
					
					If .Rows - 1 < 1 Then
						cmdCstDel.Enabled = False '削除ボタンを非活性化
					End If
					
					If Err.Number <> 0 Then
						'エラーメッセージ表示
						ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdGrddel_Click", CStr(Err.Number), "修理履歴削除", "")
						'画面抑止終了
						Me.Enabled = True
						Exit Sub
					End If
					
					Call Set_DbgridData2() 'グリッド項目設定
				Else
					'手動登録の時
					'エラーメッセージ表示
					Call ZZ00_com.com_showMessage("KJ01E28", Me.hWnd, btnret)
				End If
				
				TDBGrid2.Enabled = True
				
			End With
		End If
		
		Me.Enabled = True
		
		'グリッドにフォーカスをあてる
		TDBGrid2.SetFocus()
		
	End Sub

	'----------------------------------------------------------
	'概要
	'   車両接触履歴削除
	'担当者
	'   太田 知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成：2001/08/25
	'----------------------------------------------------------
	Private Sub cmdCarDel_Click() Handles cmdCarDel.Click
		
		Dim iRtn As Short 'リターンコード
		Dim btnret As Short
		Dim ret As Short
		Dim i As Short
		
		On Error Resume Next
		Err.Clear()
		
		'画面抑止開始
		Me.Enabled = False
		
		'削除確認メッセージ
		ret = ZZ00_com.com_showMessage("KJ01Q16", Me.hWnd, btnret)
		
		If btnret = MsgBoxResult.Ok Then
			With TDBGrid3
				'手動設定履歴の場合、削除する
				'登録区分
				'///// 2002/07/04 HSY20-0003 故障対応-E /////
				If .TextMatrix(.Row, 10) = "0" Then
					'///// 2002/07/04 HSY20-0003 故障対応-E /////
					If .RowData(.Row) <> VSFlex7L.RowStatusSettings.flexrsNew Then
						' TODO: CELL_TEST OK
						mDeletedGridData2.Add(.Cell(VSFlex7L.CellPropertySettings.flexcpText, .Row, 0, .Row, .Cols - 1))
					End If
					
					'データを削除する
					.RemoveItem(.Row)
					
					If .Rows - 1 < 1 Then
						cmdCarDel.Enabled = False '削除ボタンを非活性化
					End If
					
					If Err.Number <> 0 Then
						'エラーメッセージ表示
						ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdCarDel_Click", CStr(Err.Number), "車両履歴削除", "")
						'画面抑止終了
						Me.Enabled = True
						Exit Sub
					End If
					
					Call Set_DbgridData3() 'グリッド項目設定
				Else
					'手動登録の時
					'エラーメッセージ表示
					Call ZZ00_com.com_showMessage("KJ01E28", Me.hWnd, btnret)
					TDBGrid3.Enabled = True
					Me.Enabled = True
				End If
				
				TDBGrid3.Enabled = True
				Me.Enabled = True
			End With
		End If
		
		Me.Enabled = True
		
		'グリッドにフォーカスをあてる
		TDBGrid3.SetFocus()
		
	End Sub

	'--------------------------------------
	'概要
	'   履歴再表示ボタン押下時
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/12/13  新規作成
	'--------------------------------------
	Private Sub cmdRePreview_Click(ByRef Index As Short)
		
		Dim iRtn As Short 'リターンコード
		Dim i As Short
		Dim W_Str As String = ""
		Dim mStrSQL As String = ""
        Dim status_cd As String
        Dim status_nm As String

		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 0
				'履歴表示条件の開始日が終了日より前のとき
				If DateDiff6("d", imDate(8).Value, imDate(9).Value) < 0 Then
					'メッセージ表示
					Call ZZ00_com.com_showMessage("KJ07E27", CurID, iRtn)
					Exit Sub
				End If
				
				'条件句作成
				If imDate(8).Value Is Nothing = True And imDate(9).Value Is Nothing = True Then
					W_Str = " "
				ElseIf imDate(9).Value Is Nothing = True Then
					W_Str = " AND cst_cntdate >= #" & Format6(CDate6(imDate(8).Text), "YYYY/MM/DD") & "# "
				ElseIf imDate(8).Value Is Nothing Then
					W_Str = " AND cst_cntdate <= #" & Format6(CDate6(imDate(9).Text), "YYYY/MM/DD") & "# "
				Else
					W_Str = " AND cst_cntdate >= #" & Format6(CDate6(imDate(8).Text), "YYYY/MM/DD") & "#" & " AND cst_cntdate <= #" & Format6(CDate6(imDate(9).Text), "YYYY/MM/DD") & "# "
				End If
				
				'ＳＱＬ文作成
				mStrSQL = " SELECT cnthst_cd, " & "cst_cntdate, " & "cntcause_cd, " & "cntcause, " & "bsn_cd, " & "bsn_statcd," & "del_flg," & "cntrgt_typecd," & "cst_cd ,bsn_statcd" & " FROM   htb_cnthst " & " WHERE  cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " and del_flg = 0 "
				
				mStrSQL &= W_Str
				
				'レコードセット取得
				iRtn = ZZ00_com.com_makNewRecordset(objCon, mStrSQL, "cst_cntdate DESC,cnthst_cd DESC", mObjTmpRec)
				
				If iRtn = 0 Or iRtn = 1 Then
					'グリッドのデータソースにレコードセットを設定
					TDBGrid2.VirtualData = False
					TDBGrid2.DataSource = mObjTmpRec
					TDBGrid2.DataSource = Nothing
				Else
					'エラーメッセージ表示
					ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdRePreview_Click", CStr(Err.Number), "履歴テーブルセレクト", "")
					Exit Sub
				End If
				
				'全ての読み込んだ行に"読込"マークをつける
				For i = 1 To TDBGrid2.Rows - 1
					TDBGrid2.RowData(i) = VSFlex7L.RowStatusSettings.flexrsUpdated
				Next
				
				If TDBGrid2.Rows - 1 < 1 Then
					cmdCstDel.Enabled = False
				Else
					cmdCstDel.Enabled = True
				End If
				
				'グリッドの書式設定処理を呼び出す
				Call Set_DbgridData2()
				If Err.Number <> 0 Then
					ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdRePreview_Click", CStr(Err.Number), "履歴テーブルセレクト", "")
					Exit Sub
				End If

                'コードに対応するコンボボックス内の名称を表示
                If objCntHstCstRst.RecordCount > 0 Then
                    For i = 1 To objCntHstCstRst.RecordCount
                        '商談ステータスの設定
                        If objCntHstCstRst.Fields("bsn_statcd").Value <> "" Or IsNull6(objCntHstCstRst.Fields("bsn_statcd").Value) = False Then
                            status_cd = objCntHstCstRst.Fields("bsn_statcd").Value
                            Call setValItmBusSts(status_cd, status_nm)
                            If status_nm <> "" Then
                                TDBGrid2.TextMatrix(i, 9) = status_nm
                            End If
                        End If
                        '接触事由の設定(コードをStringでTextMatrixへ渡して接触事由名を表示できるように)
                        TDBGrid2.TextMatrix(i, 2) = objCntHstCstRst.Fields("cntcause_cd").Value.ToString
                        objCntHstCstRst.MoveNext()
                    Next
                End If

                mDeletedGridData = Nothing
				mDeletedGridData = New Collection()
				
			Case 1
				'履歴表示条件の開始日が終了日より前のとき
				If DateDiff6("d", imDate(10).Value, imDate(11).Value) < 0 Then
					'メッセージ表示
					Call ZZ00_com.com_showMessage("KJ07E27", Me.hWnd, iRtn)
					Exit Sub
				End If
				'条件句作成
				If imDate(10).Value Is Nothing = True And imDate(11).Value Is Nothing = True Then
					W_Str = " "
				ElseIf imDate(11).Value Is Nothing Then
					W_Str = " AND gds_hstdate >= #" & Format6(CDate6(imDate(10).Text), "YYYY/MM/DD") & "# "
				ElseIf imDate(10).Value Is Nothing Then
					W_Str = " AND gds_hstdate <= #" & Format6(CDate6(imDate(11).Text), "YYYY/MM/DD") & "# "
				Else
					W_Str = " AND gds_hstdate >= #" & Format6(CDate6(imDate(10).Text), "YYYY/MM/DD") & "#" & " AND gds_hstdate <= #" & Format6(CDate6(imDate(11).Text), "YYYY/MM/DD") & "# "
				End If
				
				mStrSQL = "SELECT a.gds_hstcd, " & "a.gds_hstdate, " & "a.gds_mdltypenm, " & "a.gds_frmhed, " & "a.gds_frmno, " & "a.gds_milarge, " & "a.gds_hsttype, " & "a.gds_hst, " & "a.bsn_cd, " & "a.bsn_statcd," & "a.cntrgt_typecd," & "a.hstrgt_typecd," & "a.del_flg,a.bsn_statcd,a.last_update " & "FROM    htb_gdshst as a , ttb_gdsinf as b , ttb_cststd as c " & "WHERE   b.cst_cd = " & ZZ00_com.com_convSQL(Trim(txtCstID.Text), False) & " and " & "a.gds_frmhed = b.gds_frmhed and " & "a.gds_frmno = b.gds_frmno and " & "b.cst_cd = c.cst_cd and " & "a.del_flg = 0 and " & "b.del_flg = 0 and " & "c.del_flg = 0"
				
				mStrSQL &= W_Str
				
				'レコードセット取得
				iRtn = ZZ00_com.com_makNewRecordset(objCon, mStrSQL, "gds_hstdate DESC,gds_hstcd DESC", mObjTmpRec)
				
				If iRtn = 0 Or iRtn = 1 Then
					'グリッドのデータソースにレコードセットを設定
					TDBGrid3.VirtualData = False
					TDBGrid3.DataSource = mObjTmpRec
					TDBGrid3.DataSource = Nothing
				Else
					'エラーメッセージ表示
					ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdRePreview_Click", CStr(Err.Number), "履歴テーブルセレクト", "")
					Exit Sub
				End If
				
				'全ての読み込んだ行に"読込"マークをつける
				For i = 1 To TDBGrid3.Rows - 1
					TDBGrid3.RowData(i) = VSFlex7L.RowStatusSettings.flexrsUpdated
				Next
				
				If TDBGrid3.Rows - 1 < 1 Then
					cmdCarDel.Enabled = False
				Else
					cmdCarDel.Enabled = True
				End If
				
				'グリッドの書式設定処理を呼び出す
				Call Set_DbgridData3()
				If Err.Number <> 0 Then
					ZZ00_com.com_showMessage("K000W01", Me.hWnd, iRtn, CurID, "cmdRePreview_Click", CStr(Err.Number), "履歴テーブルセレクト", "")
					Exit Sub
				End If
				
				mDeletedGridData2 = Nothing
				mDeletedGridData2 = New Collection()

		End Select
		
	End Sub

	'--------------------------------------------------------------
	'概要
	'　　同姓同名チェック
	'担当者
	'　　橋本　真矢
	'ﾊﾟﾗﾒｰﾀ
	'   Fam_Name       , I , お客様名（姓）
	'   Lst_Name       , I , お客様名（名）
	' 戻値              SUCCESS     同姓同名なし
	'                   CHECKERR    同姓同名あり
	'                   FAILURE     エラー発生時
	'履歴
	'　  新規作成：2002/11/25   Ver2.01対応
	'--------------------------------------------------------------
	Private Function Chk_SameName(ByRef Fam_Name As String, ByRef Fst_Name As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim Rs As ADODB.RecordSet
		Dim strSQL As String = "SELECT cst_fstname1,cst_lstname1 FROM TTB_CSTSTD WHERE "
		Dim ret As Short
		Dim i As Short
		Dim db_fst_name As String = ""
		
		strSQL = strSQL & "cst_fstname1 = " & ZZ00_com.com_convSQL(Fam_Name, False) & " AND "
		'/////修正 2003/02/12 Ver2.01 HOT21-026対応_S /////
		If ZZ00_com.com_convSQL(Fst_Name, False) = "NULL" Then
			strSQL = strSQL & "cst_lstname1 " & "is "
		Else
			strSQL = strSQL & "cst_lstname1 " & "= "
		End If
		strSQL = strSQL & ZZ00_com.com_convSQL(Fst_Name, False) & " AND "
		strSQL &= "del_flg = 0"
		
		'SQL実行
		ret = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs)
		
		If ret = 0 Then
			
			If IsNull6(Rs.Fields("cst_lstname1").Value) = True Then
				db_fst_name = ""
			Else
				db_fst_name = Rs.Fields("cst_lstname1").Value
			End If
			
			Rs.MoveFirst()
			
			For i = 0 To Rs.RecordCount - 1
				
				If StrComp(Rs.Fields("cst_fstname1").Value, Trim(Fam_Name), CompareMethod.Binary) = 0 And StrComp(db_fst_name, Trim(Fst_Name), CompareMethod.Binary) = 0 Then
					Chk_SameName = CHECKERR
					Rs = Nothing
					Exit Function
				End If
				'/////修正 2003/02/12 Ver2.01 HOT21-026対応_E /////
				'/////修正 2002/11/26 橋本 Ver2.01 HUT21-018対応_S /////
				Rs.MoveNext()
				'/////修正 2002/11/26 橋本 Ver2.01 HUT21-018対応_E /////
			Next
			
			Chk_SameName = SUCCESS
			
		ElseIf ret = 1 Then
			Chk_SameName = SUCCESS
		Else
			Chk_SameName = FAILURE
		End If
		
		Rs = Nothing
		
	End Function

	'--------------------------------------------------------------
	'概要
	'　　請求書発行の初期値取得
	'担当者
	'　　江崎　泰光
	'ﾊﾟﾗﾒｰﾀ なし
	'戻値   なし
	'履歴
	'　  新規作成：2004/01/06   Ver3.00対応
	'--------------------------------------------------------------
	Private Function KJ01_getBillDefault() As Object
		
		On Error Resume Next
		Err.Clear()
		
		Dim Rs As ADODB.RecordSet
		Dim strSQL As String = "SELECT bill_flg FROM MTB_STOREINF"
		Dim nRet As Short = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", Rs)
		
		'SQL作成
		
		'共通Recordset作成処理を呼び出す
		
		If nRet <> 0 Then '対象レコードなし、ロック失敗、その他のエラーの場合
			'店舗情報のレコードセットをクローズする
			Rs.Close()
			Rs = Nothing
			Billchk_flg = BILL_ON '取得失敗したら請求書発行の初期値は「発行する」にセット
			Exit Function
		End If
		
		If Rs.Fields("bill_flg").Value = BILL_OFF Then
			'請求書発行の初期値は「発行しない」
			Billchk_flg = BILL_OFF
		Else
			'請求書発行の初期値は「発行する」
			Billchk_flg = BILL_ON
		End If
		
		Rs.Close()
		Rs = Nothing
		
	End Function

	'**** << 2004/05/18 問合せNo.110対応_S (VER 3.02) >> ****
	
	'Private Sub txtMemo1_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles txtMemo1.KeyDown6

	'	On Error Resume Next
	'	Err.Clear()

	'	DoEvents6()
	'	txtMemo1.Refresh()

	'End Sub

	'Private Sub txtCoMemo_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles txtCoMemo.KeyDown6

	'	On Error Resume Next
	'	Err.Clear()

	'	DoEvents6()
	'	txtCoMemo.Refresh()

	'End Sub
	
	'**** << 2004/05/18 問合せNo.110対応_E (VER 3.02) >> ****
	
	'********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
	'-------------------------------------
	' 概要          車両情報削除ボタンクリック
	' 担当者        相良
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名        なし
	' 戻値          なし
	' 履歴          新規作成：2004/12/22
	'-------------------------------------
	Private Sub cmdCarDelete_Click() Handles cmdCarDelete.Click
		Dim intPushBtn As Short 'ﾒｯｾｰｼﾞﾎﾞｯｸｽﾘﾀｰﾝｺｰﾄﾞ
		Dim intRtnCd As Short '返却値
		Dim lngLoopCnt As Integer 'ループカウンタ
		Dim strFrmHead As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		Dim strFrmNo As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
		Dim strCarLastUpd As String = "" '最終更新日付(車両)
		Dim strCstLastUpd As String = "" '最終更新日付(お客様)
		
		On Error Resume Next
		Err.Clear()
		
		'削除確認MSG
		Call ZZ00_com.com_showMessage("KJ01Q59", Me.hWnd, intPushBtn)
		'押下したﾎﾞﾀﾝが｢OK｣以外の場合は、処理を終了する。
		If intPushBtn <> MsgBoxResult.Ok Then
			Exit Sub
		End If
		
		'削除対象の保有車のﾌﾚｰﾑﾅﾝﾊﾞｰと最終更新日付を保持する
        strFrmHead = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMHED)
        strFrmNo = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_FRMNO)
        strCarLastUpd = TDBGrid1.TextMatrix(TDBGrid1.Row, GRDOWNCAR_LUPDATE)
		strCstLastUpd = vbNullString
		
		'最終更新日付(お客様)を取得する。
		If Get_CstLustUpDate(ByVal6(txtCstID.Text), strCstLastUpd) = False Then
			Exit Sub
		End If
		
		'車両履歴未入力ﾁｪｯｸ
		For lngLoopCnt = 1 To TDBGrid3.Rows - 1
			'自動登録（登録区分=1）の時は、機種・タイプの入力チェックを行わない
			If TDBGrid3.TextMatrix(lngLoopCnt, 10) <> "1" Then
				'フレームナンバーがない場合はメッセージ表示
				If TDBGrid3.TextMatrix(lngLoopCnt, 2) = "" Or TDBGrid3.TextMatrix(lngLoopCnt, 3) = "" Then
					Call ZZ00_com.com_showMessage("KJ01E35", Me.hWnd, intPushBtn)
					'該当箇所にカーソルをあわせる
					TDBGrid3.Row = lngLoopCnt
					Exit Sub
				End If
			End If
		Next
		
		'修理/製品商談有無チェック
		If CarOrder_Check(ByVal6(txtCstID.Text), strFrmHead, strFrmNo) = False Then
			Exit Sub
		End If
		
		'最終更新日時チェック
		If CarLastUpd_Check(strFrmHead, strFrmNo, strCarLastUpd) = False Then
			Exit Sub
		End If
		
		'抑止制御開始
		Me.Enabled = False
		
		'トランザクション開始
		objCon.BeginTrans()
		
		'車両履歴のシステムデータベースへの更新
		intRtnCd = TDB3_Insert()
		If intRtnCd = 1 Then
			objCon.RollbackTrans()
			'抑止制御終了
			Me.Enabled = True
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, intPushBtn, CurID, "cmdReg", Err.Number, "車両履歴更新異常")
			Exit Sub
		End If
		
		'所有者履歴更新処理
		If UpdateRec_Ownhst(ByVal6(txtCstID.Text), strFrmHead, strFrmNo) = False Then
			objCon.RollbackTrans() 'トランザクションをロールバックする
			'抑止制御終了
			Me.Enabled = True
			Exit Sub
		End If
		
		'車両情報削除処理
		If DeleteRac_Gdsinf(strFrmHead, strFrmNo) = False Then
			objCon.RollbackTrans() 'トランザクションをロールバックする
			'抑止制御終了
			Me.Enabled = True
			Exit Sub
		End If
		
		'お客様基本情報更新処理
		If UpdateRec_Cststd(ByVal6(txtCstID.Text), strCstLastUpd) = False Then
			objCon.RollbackTrans() 'トランザクションをロールバックする
			'抑止制御終了
			Me.Enabled = True
			Exit Sub
		End If
		
		'最新更新日時の設定
		D_NewDate = strCstLastUpd
		mdtBeforeDate = D_NewDate
		
		'トランザクションをコミットする
		objCon.CommitTrans()
		
		'各グリッド設定
		intRtnCd = CarDelGridRst(ByVal6(txtCstID.Text))
		If intRtnCd = FAILURE Then
			'抑止制御終了
			Me.Enabled = True
			Exit Sub
		End If
		
		'グリット属性及びグリッド見出し部設定
		Call setDelCarGridAttr()
		
		'グリッド｢接触履歴(車両)｣｢前有車一覧｣の情報を更新する
		With TDBGrid3
			If .Rows - .FixedRows < 1 Then
				T3OldValue = ""
			Else
				' TODO: CELL_TEST OK
				T3OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		With TDBGrid5
			If .Rows - .FixedRows < 1 Then
				T5OldValue = ""
			Else
				' TODO: CELL_TEST OK
				T5OldValue = .Cell(VSFlex7L.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
			End If
		End With
		
		'抑止制御終了
		Me.Enabled = True
		
		'削除完了メッセージ表示
		Call ZZ00_com.com_showMessage("K000I32", Me.hWnd, intPushBtn, "保有車情報")
		
	End Sub

	'-------------------------------------
	' 概要          修理/製品商談有無チェック処理
	' 担当者        相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strCst_cd      , I ,    文字列型  , お客様ｺｰﾄﾞ
	' strFreamHead   , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
	' strFreamNo     , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰ
	' 戻値          True：成功　False：失敗
	' 履歴          新規作成：2004/12/22
	'               修正    :2005/02/07  SAGARA Ver4.0対応(調整項目3)
	'-------------------------------------
	Private Function CarOrder_Check(ByRef strCst_cd As String, ByRef strFreamHead As String, ByRef strFreamNo As String) As Short
		
		Dim intRtn As Short '返却値
		Dim strSQL As String = "" 'SQL文作成用
		Dim objRec As ADODB.RecordSet 'ﾚｺｰﾄﾞｾｯﾄ
		
		On Error Resume Next
		Err.Clear()
		CarOrder_Check = CShort(False)
		
		'修理商談
		strSQL = "SELECT COUNT(*) AS Rec_Cnt "
		strSQL &= "FROM TTB_RPRSTD "
		strSQL = strSQL & "Where cst_cd = " & ZZ00_com.com_convSQL(txtCstID.Text)
		strSQL = strSQL & "     and gds_frmhed = " & ZZ00_com.com_convSQL(strFreamHead, False)
		strSQL = strSQL & "     and gds_frmno = " & ZZ00_com.com_convSQL(strFreamNo, False)
		strSQL &= "     and del_flg = 0 "
		strSQL = strSQL & "     and cst_cd = " & ZZ00_com.com_convSQL(strCst_cd) & " "
		'********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'｢商談ｽﾃｰﾀｽ＝見積｣かつ｢見積有効期限>=ｼｽﾃﾑ日付｣または｢商談ｽﾃｰﾀｽ＝受付｣の場合は保有車削除は行わない
		strSQL = strSQL & "     and ((bsn_statcd = '20' and rpr_estlmt >= #" & Format6(Now, "YYYY/MM/DD") & "# ) or bsn_statcd = '21')"
		'********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		intRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", objRec)
		If intRtn > 1 Then
			intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Last_Update_Check RPR", CStr(Err.Number), "修理商談有無チェック " & intRtn)
			objRec.Close()
			objRec = Nothing
			'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
			Call Errset_btn()
			Exit Function
		Else
			If objRec.Fields("Rec_Cnt").Value > 0 Then
				CarOrder_Check = CShort(False)
				intRtn = ZZ00_com.com_showMessage("KJ01E60", Me.hWnd, intRtn, "修理商談に")
				objRec.Close()
				objRec = Nothing
				Exit Function
			End If
		End If
		
		'製品商談
		strSQL = "SELECT COUNT(*) AS Rec_Cnt "
		strSQL &= " FROM TTB_BSNSTD "
		strSQL = strSQL & " where used_gds_frmhed = " & ZZ00_com.com_convSQL(strFreamHead, False)
		strSQL = strSQL & "      and used_gds_frmno = " & ZZ00_com.com_convSQL(strFreamNo, False)
		strSQL &= "      and del_flg = 0 "
		strSQL = strSQL & "      and cst_cd = " & ZZ00_com.com_convSQL(strCst_cd) & " "
		'********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'｢商談ｽﾃｰﾀｽ＝見積｣かつ｢見積有効期限>=ｼｽﾃﾑ日付｣または｢商談ｽﾃｰﾀｽ＝受付｣の場合は保有車削除は行わない
		strSQL = strSQL & "      and ((bsn_statcd = '10' and gds_estlmt >= #" & Format6(Now, "YYYY/MM/DD") & "# ) or bsn_statcd = '11')"
		'********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		intRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", objRec)
		If intRtn > 1 Then
			intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Last_Update_Check RPR", CStr(Err.Number), "修理商談有無チェック " & intRtn)
			objRec.Close()
			objRec = Nothing
			'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
			Call Errset_btn()
			Exit Function
		Else
			If objRec.Fields("Rec_Cnt").Value > 0 Then
				intRtn = ZZ00_com.com_showMessage("KJ01E60", Me.hWnd, intRtn, "該当車両は製品商談の下取車として")
				objRec.Close()
				objRec = Nothing
				Exit Function
			End If
		End If
		
		Return CShort(True)
		
	End Function

	'-------------------------------------
	' 概要          最終更新日時チェック処理
	' 担当者        相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strFreamHead   , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
	' strFreamNo     , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰ
	' strLastUpDate  , I ,    文字列型  , 最終更新日付
	' 戻値          True：成功　False：失敗
	' 履歴          新規作成：2004/12/22
	'-------------------------------------
	Private Function CarLastUpd_Check(ByRef strFreamHead As String, ByRef strFreamNo As String, ByRef strLastUpDate As String) As Boolean
		
		Dim intRtn As Short '返却値
		Dim strSQL As String = "" 'SQL文作成用
		Dim objRec As ADODB.RecordSet 'ﾚｺｰﾄﾞｾｯﾄ
		
		On Error Resume Next
		Err.Clear()
		
		'返り値の初期化
		CarLastUpd_Check = False
		
		'車両情報ＳＱＬ文作成
		strSQL = "SELECT COUNT(*) AS ChkDateNum FROM TTB_GDSINF"
		strSQL &= " WHERE gds_frmhed = "
		strSQL &= ZZ00_com.com_convSQL(strFreamHead, False) 'フレームナンバーHEAD
		strSQL &= " AND gds_frmno = "
		strSQL &= ZZ00_com.com_convSQL(strFreamNo, False) 'フレームナンバー
		strSQL = strSQL & " AND last_update = #" & Format6(strLastUpDate, "YYYY/MM/DD hh:nn:ss") & "#"
		
		'共通レコードセット作成処理を呼び出す
		intRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", objRec)
		
		'処理結果の判定
		If intRtn = 0 Then
			If objRec.Fields("ChkDateNum").Value = 0 Then
				'他端末更新エラー
				intRtn = ZZ00_com.com_showMessage("K000E12", Me.hWnd, intRtn, "KJ01", "Last_Update_Check")
				Exit Function
			ElseIf objRec.Fields("ChkDateNum").Value > 1 Then
				'エラーメッセージ表示
				intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Last_Update_Check", CStr(Err.Number), "車両情報最終更新日時チェック " & intRtn)
				'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
				Call Errset_btn()
				Exit Function
			End If
		Else
			'エラーメッセージ表示
			intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Last_Update_Check RPR", CStr(Err.Number), "車両情報最終更新日時チェック " & intRtn)
			'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
			Call Errset_btn()
			Exit Function
		End If
		
		'レコードセット開放
		objRec.Close()
		objRec = Nothing
		
		'返り値の設定
		Return True
		
	End Function

	'-------------------------------------
	' 概要
	'   所有者履歴更新処理
	' 担当者
	'   相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strCst_cd      , I ,    文字列型  , お客様番号
	' strFreamHead   , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
	' strFreamNo     , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰ
	' 戻値          True：成功　False：失敗
	' 履歴
	'   2004/12/22  新規作成
	'-------------------------------------
	Private Function UpdateRec_Ownhst(ByRef strCst_cd As String, ByRef strFreamHead As String, ByRef strFreamNo As String) As Boolean
		
		Dim intRtn As Short '返却値
		Dim strSQL As String = "" 'SQL文作成用
		
		On Error Resume Next
		Err.Clear()
		
		UpdateRec_Ownhst = False
		
		'所有者履歴のＵＰＤＡＴＥ文作成
		strSQL = "UPDATE  HST_OWNHST SET "
		strSQL = strSQL & "own_enddate = '" & Format6(Today, "yyyy/mm/dd") & "'," '所有終了日
		strSQL = strSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "'  " '最終更新日時
		strSQL &= "WHERE own_frmhed = " 'フレームナンバーHEAD
		strSQL = strSQL & "" & ZZ00_com.com_convSQL(strFreamHead, False) & " "
		strSQL &= "AND   own_frmno  = " 'フレームナンバー
		strSQL = strSQL & "" & ZZ00_com.com_convSQL(strFreamNo, False) & " "
		strSQL = strSQL & "AND   cst_cd  =  " & ZZ00_com.com_convSQL(strCst_cd, False) & " " 'お客様コード
		strSQL &= "AND   own_enddate Is  Null " '所有終了日
		strSQL &= "AND del_flg = 0 " '削除フラグ
		
		'ＵＰＤＡＴＥ文を実行
        objCon.Execute(strSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number <> 0 Then
            intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Hst_Ownhst_Update", CStr(Err.Number), "所有者履歴テーブル更新 " & intRtn)
            '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
            Call Errset_btn()
            Exit Function
        End If

        '正常終了
        Return True

    End Function

    '-------------------------------------
    ' 概要
    '   車両情報削除処理
    ' 担当者
    '   相良
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名          I/O     引数型      コメント
    ' strFreamHead   , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
    ' strFreamNo     , I ,    文字列型  , ﾌﾚｰﾑﾅﾝﾊﾞｰ
    ' 戻値          True：成功　False：失敗
    ' 履歴
    '   2004/12/22  新規作成
    '-------------------------------------
    Private Function DeleteRac_Gdsinf(ByRef strFreamHead As String, ByRef strFreamNo As String) As Boolean

        Dim intRtn As Short '返却値
        Dim strSQL As String = "" 'SQL文作成用
        Dim objRec As ADODB.Recordset 'ﾚｺｰﾄﾞｾｯﾄ

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        DeleteRac_Gdsinf = False

        '車両情報のＵＰＤＡＴＥ文作成
        strSQL = "UPDATE  TTB_GDSINF SET "
        strSQL &= "cst_cd = Null, " 'お客様コード
        strSQL = strSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
        strSQL &= "WHERE gds_frmhed = "
        strSQL = strSQL & ZZ00_com.com_convSQL(strFreamHead, False) & " " 'フレームナンバーHEAD
        strSQL &= "AND gds_frmno = "
        strSQL = strSQL & ZZ00_com.com_convSQL(strFreamNo, False) & " " 'フレームナンバー
        strSQL &= "AND del_flg = 0" '削除フラグ

        'ＵＰＤＡＴＥ文を実行
        objCon.Execute(strSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number <> 0 Then
            intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Ttb_Gdsinf_Delete", CStr(Err.Number), "車両情報テーブル削除 " & intRtn)
            '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
            Call Errset_btn()
            Exit Function
        End If

        '表示写真の削除(システムファイルから)
        If Dir6(mImagePath & "\" & Trim(strFreamHead) & Trim(strFreamNo), FileAttribute.Normal) <> "" Then
            Kill((mImagePath & "\" & Trim(strFreamHead) & Trim(strFreamNo)))
        End If

        '正常終了の返り値をセット
        Return True

    End Function

	'-------------------------------------
	' 概要
	'   お客様基本情報更新処理
	' 担当者
	'   相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strCst_cd      , I ,    文字列型  , お客様番号
	' strLastUpd     , I ,    文字列型  , 最終更新日付
	' 戻値          True：成功　False：失敗
	' 履歴
	'   2004/12/22  新規作成
	'-------------------------------------
	Private Function UpdateRec_Cststd(ByRef strCst_cd As String, ByRef strLastUpd As String) As Boolean
		
		Dim intRtn As Short 'リターンコード
		Dim strSQL As String = "" 'SQL作成用
		Dim objRec As ADODB.RecordSet 'ﾚｺｰﾄﾞｾｯﾄ
		
		On Error Resume Next
		Err.Clear()
		
		'返却値の初期化
		UpdateRec_Cststd = False
		
		'お客様基本情報のＳＥＬＥＣＴ文作成
		strSQL = "SELECT last_update FROM TTB_CSTSTD "
		strSQL = strSQL & "WHERE cst_cd  =  " & ZZ00_com.com_convSQL(Trim(strCst_cd)) & "  " 'お客様コード
		strSQL &= "AND del_flg = 0 " '削除フラグ
		intRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", objRec)
		If intRtn <> 0 Then
			intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Ttb_Cststd_Update", CStr(Err.Number), "お客様基本情報テーブルセレクト " & intRtn)
			Call Recordset_Close()
			'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
			Call Errset_btn()
			Exit Function
		End If
		
		'************************************************************************
		''最終更新日排他チェック
		'************************************************************************
		If strLastUpd = Format6(objRec.Fields("last_update").Value, "YYYY/MM/DD hh:nn:ss") Then
			
			'最終更新日付を変更する為、ｼｽﾃﾑ日付を取得
			strLastUpd = Format6(Now, "yyyy/mm/dd hh:nn:ss")
			
			strSQL = "UPDATE  TTB_CSTSTD SET last_update = '" & strLastUpd & "' "
			strSQL = strSQL & ",cst_lstcntdate = '" & Format6(Now, "yyyy/mm/dd hh:nn:ss") & "' "
			strSQL = strSQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(strCst_cd)) & " "
			strSQL &= "AND  del_flg = 0 "
			objCon.Execute((strSQL))
			
			If Err.Number <> 0 Then
				If Err.Number = -2147467259 Then
					'エラーメッセージ
					intRtn = ZZ00_com.com_showMessage("K000E12", Me.hWnd, intRtn, "KJ01", "Ttb_Cststd_Update")
				Else
					intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Ttb_Cststd_Update", CStr(Err.Number), "お客様基本情報テーブルセレクト " & intRtn)
					'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
					Call Errset_btn()
				End If
				'レコードセット開放
				Call Recordset_Close()
				Exit Function
			End If
		Else
			'エラーメッセージ
			intRtn = ZZ00_com.com_showMessage("K000E12", Me.hWnd, intRtn, "KJ01", "Ttb_Cststd_Update")
			'レコードセット開放
			Call Recordset_Close()
			Exit Function
		End If
		
		'レコードセット開放
		Call Recordset_Close()
		
		'返却値の設定
		Return True
		
	End Function

	'--------------------------------------
	' 概要
	'   お客様最終更新日付取得
	' 担当者
	'   相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strCst_cd      , I ,    文字列型  , お客様番号
	' strLastUpd     , I ,    文字列型  , 最終更新日付
	' 戻値          True：成功　False：失敗
	' 履歴
	'   2004/12/22  新規作成
	'--------------------------------------
	Private Function Get_CstLustUpDate(ByRef strCst_cd As String, ByRef strLastUpd As String) As Boolean
		
		Dim intRtn As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim objRec As ADODB.RecordSet
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を初期化
		Get_CstLustUpDate = False
		
		strSQL = "SELECT last_update "
		strSQL &= "FROM ttb_cststd "
		strSQL = strSQL & "WHERE cst_cd = " & ZZ00_com.com_convSQL(Trim(strCst_cd)) & " AND "
		strSQL &= "del_flg = 0"
		
		'レコードセット
		intRtn = ZZ00_com.com_makNewRecordset(objCon, strSQL, "", objRec)
		
		If intRtn = 0 Then
			'お客様情報の最終更新日時を保存する
			strLastUpd = Format6(objRec.Fields("last_update").Value, "YYYY/MM/DD hh:nn:ss")
		Else
			'お客様情報が存在しない、もしくは何らかのエラーが発生した場合
			'エラーメッセージ表示
			intRtn = ZZ00_com.com_showMessage("K000W01", Me.hWnd, intRtn, "KJ01", "Set_FormData", CStr(Err.Number), "お客様情報セレクト " & intRtn)
			objRec.Close()
			objRec = Nothing
			'閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
			Call Errset_btn()
			Exit Function
		End If
		
		'レコードセットを開放する
		objRec.Close()
		objRec = Nothing
		
		'返り値を初期化
		Return True
		
	End Function

	'--------------------------------------
	' 概要
	' グリッド表示用レコードセットの作成(保有車削除時)
	' 担当者
	'   相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	' strCst_cd      , I ,    文字列型  , お客様番号
	' 戻値          SUCCESS：成功　FAILURE：失敗
	' 履歴
	'   2004/12/22  新規作成
	'--------------------------------------
	Private Function CarDelGridRst(ByRef cstcd As String) As Short
		Dim ret As Short 'ﾘﾀｰﾝｺｰﾄﾞ
		
		On Error Resume Next
		Err.Clear()
		
		CarDelGridRst = FAILURE
		
		'保有車一覧用レコードセット設定
		ret = setOwnCarRst(cstcd)
		If ret <> 0 Then
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			Return FAILURE
		End If
		'接触履歴（車両)用レコードセット設定
		ret = setCntHstCarRst(cstcd)
		If ret <> 0 Then
			CarDelGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			Exit Function
		End If
		'前有車一覧用レコードセット設定
		ret = setOwnCarBefRst(cstcd)
		If ret <> 0 Then
			CarDelGridRst = FAILURE
			objOwnCarRst.Close() '保有車情報グリッド用レコードセット解放
			objOwnCarRst = Nothing
			objCntHstCarRst.Close() '接触履歴(車両)グリッド用レコードセット解放
			objCntHstCarRst = Nothing
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	' 概要
	' 各グリッドの設定(保有車削除時)
	' 担当者
	'   相良
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名          I/O     引数型      コメント
	'   なし
	' 戻値
	'   なし
	' 履歴
	'   2004/12/22  新規作成
	'--------------------------------------
	Private Sub setDelCarGridAttr()
		
		On Error Resume Next
		Err.Clear()
		
		Dim intRet As Short '返却値
		Dim intCount As Short 'ループカウンタ
		Dim status_nm As String = "" '商談ｽﾃｰﾀｽ名称
		Dim status_cd As String = "" '商談ｽﾃｰﾀｽ番号
		
		'保有車一覧ＤＢグリット設定
		'画面実行処理表示の抑止
		TDBGrid1.Redraw = VSFlex7L.RedrawSettings.flexRDNone
		
		If objOwnCarRst.RecordCount > 0 Then
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid1, 13, objOwnCarRst.RecordCount + 1, 0, 1)
			TDBGrid1.DataSource = objOwnCarRst
		Else
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid1, 13, 1, 0, 1)
			TDBGrid1.DataSource = objOwnCarRst
		End If

		DoEvents6()
		'車両情報詳細ボタン設定
		cmdCarUpdate.Enabled = IIf(CShort(objOwnCarRst.RecordCount = 0), False, True)
		'車両情報削除ボタン設定
		cmdCarDelete.Enabled = IIf(CShort(objOwnCarRst.RecordCount = 0), False, True)
		
		With TDBGrid1
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			'ソート処理の許可および画面の非同期設定
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			
			'表示形式の設定
			.ColFormat(GRDOWNCAR_BUYDATE) = "yyyy/mm/dd" 'お買上日(日付型)
			.ColFormat(GRDOWNCAR_MOTLMT) = "yyyy/mm/dd" '車検期限(日付型)
			.ColFormat(GRDOWNCAR_CALLMT) = "yyyy/mm/dd" '自賠責期限(日付型)
			
			'列幅の指定
			.ColWidth(GRDOWNCAR_BUYDATE) = .Width / 10 'お買上日
			.ColWidth(GRDOWNCAR_MAKER) = .Width / 10 'メーカー
			.ColWidth(GRDOWNCAR_MODEL) = .Width / 10 '機種
			.ColWidth(GRDOWNCAR_TYPE) = .Width / 10 'タイプ
			.ColWidth(GRDOWNCAR_CLR) = .Width / 10 'カラー
			.ColWidth(GRDOWNCAR_YEAR) = .Width / 15 '年式
			.ColWidth(GRDOWNCAR_FRM) = .Width / 10 'フレームナンバー
			.ColWidth(GRDOWNCAR_REGNO) = .Width / 10 '登録番号
			.ColWidth(GRDOWNCAR_MOTLMT) = .Width / 10 '車検期限
			.ColWidth(GRDOWNCAR_CALLMT) = .Width / 10 '自賠責期限
			
			'テキスト表示位置
			.FixedAlignment(GRDOWNCAR_BUYDATE) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'お買上日
			.FixedAlignment(GRDOWNCAR_MAKER) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'メーカー
			.FixedAlignment(GRDOWNCAR_MODEL) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '機種
			.FixedAlignment(GRDOWNCAR_TYPE) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'タイプ
			.FixedAlignment(GRDOWNCAR_CLR) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'カラー
			.FixedAlignment(GRDOWNCAR_YEAR) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '年式
			.FixedAlignment(GRDOWNCAR_FRM) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter 'フレームナンバー
			.FixedAlignment(GRDOWNCAR_REGNO) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '登録番号
			.FixedAlignment(GRDOWNCAR_MOTLMT) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '車検期限
			.FixedAlignment(GRDOWNCAR_CALLMT) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter '自賠責期限
			
			'テキスト表示位置(列単位)
			.ColAlignment(GRDOWNCAR_BUYDATE) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'お買上日
			.ColAlignment(GRDOWNCAR_MAKER) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'メーカー
			.ColAlignment(GRDOWNCAR_MODEL) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '機種
			.ColAlignment(GRDOWNCAR_TYPE) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'タイプ
			.ColAlignment(GRDOWNCAR_CLR) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'カラー
			.ColAlignment(GRDOWNCAR_YEAR) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '年式
			.ColAlignment(GRDOWNCAR_FRM) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter 'フレームナンバー
			.ColAlignment(GRDOWNCAR_REGNO) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '登録番号
			.ColAlignment(GRDOWNCAR_MOTLMT) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '車検期限
			.ColAlignment(GRDOWNCAR_CALLMT) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '自賠責期限
			
			'カラムタイトル設定
            .TextMatrix(0, GRDOWNCAR_BUYDATE) = "お買上日" 'お買上日
            .TextMatrix(0, GRDOWNCAR_MAKER) = "メーカー" 'メーカー
            .TextMatrix(0, GRDOWNCAR_MODEL) = "機種" '機種
            .TextMatrix(0, GRDOWNCAR_TYPE) = "タイプ" 'タイプ
            .TextMatrix(0, GRDOWNCAR_CLR) = "カラー" 'カラー
            .TextMatrix(0, GRDOWNCAR_YEAR) = "年式" '年式
            .TextMatrix(0, GRDOWNCAR_FRM) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ" 'フレームナンバー
            .TextMatrix(0, GRDOWNCAR_REGNO) = "登録番号" '登録番号
            .TextMatrix(0, GRDOWNCAR_MOTLMT) = "車検期限" '車検期限
            .TextMatrix(0, GRDOWNCAR_CALLMT) = "自賠責期限" '自賠責期限
			
			'非表示項目の設定(True=非表示)
			.ColHidden(GRDOWNCAR_FRMHED) = True
			.ColHidden(GRDOWNCAR_FRMNO) = True
			.ColHidden(GRDOWNCAR_LUPDATE) = True
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
			Call MoveFirstCell(TDBGrid1)
			
		End With
		
		'接触履歴（車両）ＤＢグリット設定
		
		If objCntHstCarRst.RecordCount > 0 Then
			
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid3, 15, objCntHstCarRst.RecordCount + 1, 0, 1)
			TDBGrid3.VirtualData = False
			TDBGrid3.DataSource = objCntHstCarRst
			TDBGrid3.DataSource = Nothing
			
			'全ての読み込んだ行に"読込"マークをつける
			For intCount = 1 To TDBGrid3.Rows - 1
				TDBGrid3.RowData(intCount) = VSFlex7L.RowStatusSettings.flexrsUpdated
			Next
			
			Call setValItmMdlTypFrm(2)
			TDBGrid3.ColComboList(2) = ComboKiType
			TDBGrid3.ColDataType(13) = VSFlex7L.DataTypeSettings.flexDTString
			TDBGrid3.ColComboList(13) = "#" & "10" & ";" & "見積" & "|" & "#" & "11" & ";" & "成約" & "|" & "#" & "12" & ";" & "売上" & "|" & "#" & "20" & ";" & "見積" & "|" & "#" & "21" & ";" & "受付" & "|" & "#" & "22" & ";" & "売上" & "|" & "#" & "32" & ";" & "クイック" & "|" & "#" & "42" & ";" & "自賠責" & "|" & "#" & "13" & ";" & "見積取消" & "|" & "#" & "14" & ";" & "成約取消" & "|" & "#" & "15" & ";" & "売上取消" & "|" & "#" & "23" & ";" & "見積取消" & "|" & "#" & "24" & ";" & "受付取消" & "|" & "#" & "25" & ";" & "売上取消" & "|"
			
			objCntHstCarRst.MoveFirst()
			For intCount = 1 To objCntHstCarRst.RecordCount
				If objCntHstCarRst.Fields("bsn_statcd").Value <> "" Or IsNull6(objCntHstCarRst.Fields("bsn_statcd").Value) = False Then
					status_cd = objCntHstCarRst.Fields("bsn_statcd").Value
					Call setValItmBusSts(status_cd, status_nm)
					If status_nm = "" Then
						
					Else
                        TDBGrid3.TextMatrix(intCount, 13) = status_nm
					End If
				Else
					
				End If
				'機種タイプの設定
                TDBGrid3.TextMatrix(intCount, 2) = objCntHstCarRst.Fields("gds_mdltypenm").Value
				objCntHstCarRst.MoveNext()
			Next
			
			cmdCarDel.Enabled = True
		Else
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid3, 14, 1, 0, 1)
			TDBGrid3.VirtualData = False
			TDBGrid3.DataSource = objCntHstCarRst
			TDBGrid3.DataSource = Nothing
			Call setValItmMdlTypFrm(2)
			TDBGrid3.ColComboList(2) = ComboKiType
			'削除ボタン設定
			cmdCarDel.Enabled = False
		End If
		With TDBGrid3
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.Editable = VSFlex7L.EditableSettings.flexEDKbdMouse
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(1) = "yyyy/mm/dd"
			
            '.ColWidth(1) = 1200
            '.ColWidth(2) = 1600
            '.ColWidth(5) = 1200
            '.ColWidth(6) = 700
            '.ColWidth(7) = 4100
            '.ColWidth(8) = 1200
            '.ColWidth(13) = 700
            .ColWidth(1) = .Width * (10 / 103)
            .ColWidth(2) = .Width * (18 / 103)
            .ColWidth(5) = .Width * (12 / 103)
            .ColWidth(6) = .Width * (7 / 103)
            .ColWidth(7) = .Width * (34 / 103)
            .ColWidth(8) = .Width * (11 / 103)
            .ColWidth(13) = .Width * (8 / 103)

			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignRightCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(8) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(13) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter '表示用ステータス
			
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "商品機種-ﾀｲﾌﾟ"
            .TextMatrix(0, 5) = "走行距離(km)"
            .TextMatrix(0, 6) = "区分"
            .TextMatrix(0, 7) = "内容"
            .TextMatrix(0, 8) = "ご商談番号"
            .TextMatrix(0, 13) = "ｽﾃｰﾀｽ"
			
			.ColHidden(0) = True '番号
			.ColHidden(3) = True 'フレームナンバーHEAD
			.ColHidden(4) = True 'フレームナンバー
			.ColHidden(10) = True '登録区分コード
			.ColHidden(11) = True '履歴区分コード
			.ColHidden(12) = True '削除フラグ
			.ColHidden(9) = True 'ステータス
			.ColHidden(14) = True 'ステータス
			
			Call MoveFirstCell(TDBGrid3)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With
		
		'前有車一覧ＤＢグリット設定
		If objOwnCarBefRst.RecordCount > 0 Then
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid5, 11, objOwnCarBefRst.RecordCount + 1, 0, 1)
			TDBGrid5.DataSource = objOwnCarBefRst
			'削除ボタンの制御
			cmddel.Enabled = True
		Else
			intRet = ZZ00_com.com_initFlexGrid(TDBGrid5, 10, 1, 0, 1)
			'削除ボタンの制御
			cmddel.Enabled = False
		End If
		With TDBGrid5
			.SelectionMode = VSFlex7L.SelModeSettings.flexSelectionByRow
			'ソート処理の許可および画面の非同期設定
			.ExplorerBar = VSFlex7L.ExplorerBarSettings.flexExSort
			.DataMode = VSFlex7L.DataModeSettings.flexDMFree
			.Editable = VSFlex7L.EditableSettings.flexEDNone
			.AllowUserResizing = VSFlex7L.AllowUserResizeSettings.flexResizeBoth
			.ColFormat(0) = "yyyy/mm/dd"
			.ColFormat(1) = "yyyy/mm/dd"
			
			.ColWidth(0) = .Width / 8.3
			.ColWidth(1) = .Width / 8.3
			.ColWidth(2) = .Width / 8.3
			.ColWidth(3) = .Width / 8.3
			.ColWidth(4) = .Width / 8.3
			.ColWidth(5) = .Width / 8.3
			.ColWidth(6) = .Width / 8.3
			.ColWidth(7) = .Width / 8.3
			.ColHidden(8) = True '所有者履歴番号
			.ColHidden(9) = True '最終更新日時
			
			.FixedAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignCenterCenter
			
			.ColAlignment(0) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(1) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(2) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(3) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(5) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(6) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(7) = VSFlex7L.AlignmentSettings.flexAlignLeftCenter
			
            .TextMatrix(0, 0) = "保有開始年月日"
            .TextMatrix(0, 1) = "保有終了年月日"
            .TextMatrix(0, 2) = "メーカー"
            .TextMatrix(0, 3) = "機種"
            .TextMatrix(0, 4) = "タイプ"
            .TextMatrix(0, 5) = "カラー"
            .TextMatrix(0, 6) = "年式"
            .TextMatrix(0, 7) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
			
			Call MoveFirstCell(TDBGrid5)
			
			.Redraw = VSFlex7L.RedrawSettings.flexRDDirect
			
		End With

		mDeletedGridData = Nothing
		mDeletedGridData = New Collection()
		mDeletedGridData2 = Nothing
		mDeletedGridData2 = New Collection()
		mDeletedGridData3 = Nothing
		mDeletedGridData3 = New Collection()
		
	End Sub

	'********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********

    'modified yukuta start
    Public Shared Function MidB _
    (ByVal stTarget As String, ByVal iStart As Integer, ByVal iByteSize As Integer) As String
        Dim hEncoding As System.Text.Encoding = System.Text.Encoding.GetEncoding("Shift_JIS")
        Dim btBytes As Byte() = hEncoding.GetBytes(stTarget)

        Return hEncoding.GetString(btBytes, iStart - 1, iByteSize)
    End Function

    Public Shared Function LeftB(ByVal stTarget As String, ByVal iByteSize As Integer) As String
        Return MidB(stTarget, 1, iByteSize)
    End Function

    Public Shared Function LenB(ByVal stTarget As String) As Integer
        Return System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(stTarget)
    End Function
    'modified yukuta end

End Class
