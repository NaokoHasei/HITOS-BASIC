' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"


#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic
Imports System.IO
Imports System.Text

Friend Class frmBY01

    Private MeisaiAtRecalc As String = "" '明細にフォーカスが遷移した時の明細内容
    Private DSyohin As String = "" 'FocusMove時の比較対象(商品区分)
    Private DMaker As String = "" 'FocusMove時の比較対象(メーカー)
    Private CKisyu As String = "" 'FocusMove時の比較対象(機種)
    Private [CType] As String = "" 'FocusMove時の比較対象(タイプ)
    Private CColor As String = "" 'FocusMove時の比較対象(カラー)
    Private CNensiki As String = "" 'FocusMove時の比較対象(年式)

    Private m_HideData_Flm As String = "" '一時退避データ（フレームナンバー）

    'modified yukuta
    Private grdOldVal As String = "" 'グリッド内容退避

    Private Const cCHANGED As Short = 0
    '定数：変更あり
    Private Const cNOCHANGE As Short = 1
    '定数：変更なし

    'フラグ(グリッド)
    Private Const NewBsn As Short = 0
    '新規商談
    Private Const OldBsn As Short = 1
    '過去商談
    Private Const OldBsnP As Short = 2
    '過去商談(パターン)

    Private StrINF As String = "" '退避データ

    'modified yukuta start
    '画面サイズの保持
    Private lngBeforeScreenSizeWidth As Long
    Private lngBeforeWindowState As Integer
    'グリッドソート時に除外した空白行数
    Private intDelRecCNT As Integer

    'チェック時文字列
    Public Const GCHECKCHAR_NUMBER As String = "0123456789"
    Public Const GCHECKCHAR_ALPHABET As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"
    Public Const GCHECKCHAR_MARK As String = "!#$%&()=-~^|\[{@`]}:*;+\_/?.><"
    Public Const GCHECKCHAR_DBBANNED As String = """',"
    'modified yukuta end

    '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
    Friend Enum enmCalcType
        enmCalcType_GOUKEI = 1 '----- 合計額計算
        enmCalcType_CHOSEI = 2 '----- 調整額計算
    End Enum

    '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

    '********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
    Private Const FORM_DEF_TITLE As String = "部品用品クイックサービス"
    'frmBY01キャプション
    '********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
    Private m_StreJibaiFlg As String = "" 'e-JIBAI接続区分
    Private m_StreJibaiGW As String = "" 'e-JIBAI接続先GWのURL
    Private str_eJIBAI As hitoscom.str_EJIBAI_PARAM 'e-JIBAIデータ構造体
    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbColor_ChangeText() Handles cmbColor.TextChanged

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbColor_Click() Handles cmbColor.Click

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   絞り込み用の値の退避とスクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbColor_GotFocus() Handles cmbColor.GotFocus

        On Error Resume Next
        Err.Clear()

        CColor = cmbColor.Text 'フォーカス取得時の値を退避

    End Sub

    Private Sub cmbColor_LostFocus() Handles cmbColor.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yuktua end

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbKisyu_ChangeText() Handles cmbKisyu.TextChanged

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbKisyu_Click() Handles cmbKisyu.Click

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   絞り込み用の値の退避とスクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbKisyu_GotFocus() Handles cmbKisyu.GotFocus

        On Error Resume Next
        Err.Clear()

        CKisyu = cmbKisyu.Text 'フォーカス取得時の値を退避

    End Sub

    Private Sub cmbKisyu_LostFocus() Handles cmbKisyu.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yukuta end

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbNensiki_ChangeText() Handles cmbNensiki.TextChanged

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbNensiki_Click() Handles cmbNensiki.Click

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbNensiki_GotFocus() Handles cmbNensiki.GotFocus

        On Error Resume Next
        Err.Clear()

        CNensiki = cmbNensiki.Text

    End Sub

    Private Sub cmbNensiki_LostFocus() Handles cmbNensiki.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yukuta end

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbType_ChangeText() Handles cmbType.TextChanged

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub cmbType_Click() Handles cmbType.Click

        On Error Resume Next
        Err.Clear()

        Call setBuyCarMTCY()

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   絞込み用の値の退避とスクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbType_GotFocus() Handles cmbType.GotFocus

        On Error Resume Next
        Err.Clear()

        [CType] = cmbType.Text 'フォーカス取得時の値を退避

    End Sub

    Private Sub cmbType_LostFocus() Handles cmbType.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '   絞込み用の値の退避とスクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub drpMaker_GotFocus() Handles drpMaker.GotFocus

        On Error Resume Next
        Err.Clear()

        DMaker = drpMaker.Text 'フォーカス取得時の値を退避

    End Sub

    Private Sub drpMaker_LostFocus() Handles drpMaker.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '   絞込み用の値の退避とスクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub drpSyohin_GotFocus() Handles drpSyohin.GotFocus

        On Error Resume Next
        Err.Clear()

        DSyohin = drpSyohin.Text 'フォーカス取得時の値を退避

    End Sub

    Private Sub drpSyohin_LostFocus() Handles drpSyohin.LostFocus

        On Error Resume Next
        Err.Clear()

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim Ret As Short '戻り値

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        '--------
        '自動表示
        '--------
        'If (Me.ActiveControl IsNot drpSyohin) And (Me.ActiveControl IsNot drpMaker) And (Me.ActiveControl IsNot cmbKisyu) And (Me.ActiveControl IsNot cmbType) And (Me.ActiveControl IsNot cmbColor) And (Me.ActiveControl IsNot cmbNensiki) Then
        Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
        'End If
        'modified yukuta end

    End Sub

    Private Sub frmBY01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        'Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

    '--------------------------------------
    '概要
    '   フォームロード処理を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '   2005/01/18     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim i As Short 'カウンタ
        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL文字列
        Dim iPshBtn As Short 'メッセージ押下ボタン番号
        Dim str As String = "" '作業用
        Dim InDat() As String
        Dim Cnt As Integer
        Dim FileName As String = ""

        'modified yukuta start
        '遷移元からのテキストファイル読み込み用
        Dim strBunrui() As String           '分類コンボボックスの内容
        Dim strSagyo() As String            '作業コンボボックスの内容
        Dim strTextLine As String = ""      'テキストファイルの１行格納用
        Dim alTextArray As New ArrayList    'テキストファイルの全データ格納用
        Dim strColVal() As String           'カラムごとの値格納用
        Dim intCount As Integer             'カウント変数
        Dim SSum As String                  '合計計算用
        Dim htSagyo As Hashtable = New Hashtable    '作業区分取得用ハッシュテーブル
        'modified yukuta end

        ' $TODO: On Error Resume Next
        Err.Clear()

        '------------
        '起動処理開始
        '------------
        Load6(WaitForm)

        '--------
        '初期処理
        '--------

        '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '自動計算可能にする
        m_blnCalcFlg = True
        '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        'メニューボタン設定
        Call ZZ00_Com.com_initMenuBtn(btnMenus, "BY01")

        'modified yukuta start
        ''**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
        ''****************************************
        ''*     フォームの表示状態
        ''****************************************
        'Me.WindowState = ZZ00_Com.com_GetWindowState("BY01")
        ''**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'modified yukuta end

        'イメージ
        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
        ' $TODO: INDEX値修正 ' For i = 0 To 4
        For i = 1 To imgPoint.Count
            imgPoint(i).Picture = ZZ00_Com.com_getPicture(9004)
        Next

        'Tip設定
        Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnCstSelect, 3005, "お客様を選択します。")
        Call ZZ00_Com.com_initSSCommand(btnClear, 3000, "画面をクリアします。")
        Call ZZ00_Com.com_initSSCommand(btnGdsSelect, 3006, "商品を選択します。")
        Call ZZ00_Com.com_initSSCommand(btnGenSelect, 3008, "現有車を選択します。")
        'modified yukuta start
        Call ZZ00_Com.com_initSSCommand(btnGetEst, 3200, "売上内容明細を取り込みます。")
        'modified yukuta end
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
        Call ZZ00_Com.com_initSSCommand(btnDelMeisai, 3203, "選択された売上内容明細を削除します。")
        Call ZZ00_Com.com_initSSCommand(btnAllDelMeisai, 3204, "売上内容明細を全行削除します。")
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
        '/////修正 2014/10/22 中村 2014年度改善対応_S /////
        Call ZZ00_Com.com_initSSCommand(btnAddRow, 3205, "売上内容明細に一行追加します。")
        '/////修正 2014/10/22 中村 2014年度改善対応_E /////
        Call ZZ00_Com.com_initSSCommand(btnPtnYobidasi, 226, "売上パターンを呼び出します。")
        Call ZZ00_Com.com_initSSCommand(btnPtnTouroku, 227, "売上パターンを登録します。")
        Call ZZ00_Com.com_initSSCommand(btnQukKensaku, 228, "クイック売上を検索します。")
        Call ZZ00_Com.com_initSSCommand(btnUriageTouroku, 229, "クイック売上を登録します。")
        Call ZZ00_Com.com_initSSCommand(btnDelUriage, 218, "クイック売上を削除します。")
        Call ZZ00_Com.com_initSSCommand(btnDenpyou, 217, "売上伝票を印刷します。")
        '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        Call ZZ00_Com.com_initSSCommand(btnReCalc(1), 3201, "合計金額を計算します。") '----- 合計計算ボタン
        Call ZZ00_Com.com_initSSCommand(btnReCalc(2), 3202, "調整額を計算します。") '----- 調整額計算ボタン
        '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        Call ZZ00_Com.com_initSSCommand(btnMenuBack, 9, "メニューへ戻ります。")
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
        Call ZZ00_Com.com_initSSCommand(btneJIBAI_MENU, 233, "e-JIBAI総合メニューを起動します。") '----- e-JIBAI起動ボタン
        Call ZZ00_Com.com_initSSCommand(btneJIBAI_JIBAI, 234, "e-JIBAIへ商談内容を引継ぎます。") '----- e-JIBAI接続ボタン
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

        '-------------
        '退避情報初期化
        '-------------
        Call InitInfo()

        '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
        '--------------
        'グリッド初期化
        '--------------
        Call setFlexgrd(NewBsn)
        '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********

        '------------
        '画面初期設定
        '------------
        Call ScreenInit()

        '------------
        '店舗情報取得
        '------------
        sSql = "SELECT * FROM MTB_STOREINF"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        '店舗情報退避
        '------------
        With rs
            gInfo.tekikaku_cd = ChangeString(.Fields("tekikaku_cd").Value)
            gInfo.Store_nm = ChangeString(.Fields("store_nm").Value)
            gInfo.csm_tax = ChangeNumber(.Fields("csm_tax").Value)
            gInfo.rev_rate = ChangeNumber(.Fields("rev_rate").Value)
            gInfo.strnam_prtcd = ChangeString(.Fields("strnam_prtcd").Value)
            gInfo.str_tel = ChangeString(.Fields("str_tel").Value)
            gInfo.str_zip = ChangeString(.Fields("str_zip").Value)
            gInfo.str_addr1 = ChangeString(.Fields("str_addr1").Value)
            gInfo.str_addr2 = ChangeString(.Fields("str_addr2").Value)
            gInfo.str_fnc = ChangeString(.Fields("str_fnc").Value)
            gInfo.str_fncbrn = ChangeString(.Fields("str_fncbrn").Value)
            gInfo.str_acctcd = ChangeString(.Fields("str_acctcd").Value)
            gInfo.str_acctno = ChangeString(.Fields("str_acctno").Value)
            gInfo.str_acctnm = ChangeString(.Fields("str_acctnm").Value)
            gInfo.sales_msg1 = ChangeString(.Fields("sales_msg1").Value)
            gInfo.sales_msg2 = ChangeString(.Fields("sales_msg2").Value)
            gInfo.str_email1 = ChangeString(.Fields("str_email1").Value)
            gInfo.str_email2 = ChangeString(.Fields("str_email2").Value)
            gInfo.str_URL = ChangeString(.Fields("str_URL").Value)
            gInfo.ctl_date = ChangeString(.Fields("ctl_date").Value)
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
            gInfo.str_eJibaiFlg = ChangeString(.Fields("eJIBAI_cd").Value) '----- e-JIBAI接続区分
            If gInfo.str_eJibaiFlg = "2" Then
                gInfo.str_eJibaiGW = ZZ00_Com.com_getGW_URL(SysDB, ChangeString(.Fields("eJIBAI_GW_cd").Value)) '----- e-JIBAI接続先GW
            End If
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
            '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
            gInfo.str_fax = ChangeString(.Fields("str_fax").Value)
            '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
        End With

        '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
        '----------
        '担当者取得
        '----------
        Ret = getPicNM(NewBsn, 0)
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        '商品区分取得
        '------------
        Ret = getGdsType(NewBsn, 0)
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        'メーカー取得
        '------------
        Ret = getMakerNM(NewBsn, 0)
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        '登録番号取得
        '------------
        Ret = getRgtArea(NewBsn, 0)
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        '修理区分取得
        '------------
        Ret = getRprTyp(NewBsn, 0)
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        '------------
        '修理内容取得
        '------------
        Ret = getRprCont()
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If
        '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********

        '------------
        'パラメータ表示
        '------------
        If gParam.Param1 = "SY01" Then
            '--------------
            'お客様情報取得
            '--------------
            If gParam.Param2 <> "" Then
                Ret = GetCstInf(gParam.Param2, cGINFO)
                If Ret <> SUCCESS Then
                    gExitCode = 7
                    Unload6(WaitForm)
                    Unload6(Me)
                    Exit Sub
                End If

                Ret = GetCstInf(gParam.Param2, cGAMEN)
                If Ret <> SUCCESS Then
                    gExitCode = 7
                    Unload6(WaitForm)
                    Unload6(Me)
                    Exit Sub
                End If
            End If

            '売上日、担当者名
            InDat = Split6(gParam.Param3, ControlChars.Tab)
            imdatUriage.Text = InDat(0)
            drpTantou.SelectedIndex = InDat(1)

            '商品区分、メーカー、機種、タイプ、カラー、年式
            InDat = Split6(gParam.Param4, ControlChars.Tab)
            For Cnt = 0 To drpSyohin.Items.Count - 1
                ' MODIFIED esaki
                If CStr(drpSyohin.Tag(Cnt)) = InDat(0) Then
                    drpSyohin.SelectedIndex = Cnt
                    Exit For
                End If
            Next
            For Cnt = 0 To drpMaker.Items.Count - 1
                If CStr(drpMaker.Tag(Cnt)) = InDat(1) Then
                    drpMaker.SelectedIndex = Cnt
                    Exit For
                End If
            Next
            cmbKisyu.Text = InDat(2)
            cmbType.Text = InDat(3)
            cmbColor.Text = InDat(4)
            cmbNensiki.Text = InDat(5)

            '排気量、登録番号、走行距離、フレームナンバー
            InDat = Split6(gParam.Param5, ControlChars.Tab)
            imnumHaiki.Text = InDat(0)
            For Cnt = 0 To cmbTrkNoTiku.Items.Count - 1
                ' MODIFIED esaki
                If CStr(cmbTrkNoTiku.Tag(Cnt)) = InDat(1) Then
                    cmbTrkNoTiku.SelectedIndex = Cnt
                    Exit For
                End If
            Next
            imtxtTrkNoKana.Text = InDat(2)
            imtxtTrkNoNum.Text = InDat(3)
            imnumSkKyori.Text = InDat(4)
            imtxtFNoHead.Text = InDat(5)
            imtxtFNoTail.Text = InDat(6)

            '修理区分、修理内容、初年度登録、車検期限、次回点検
            InDat = Split6(gParam.Param6, ControlChars.Tab)
            For Cnt = 0 To drpSyriKbn.Items.Count - 1
                ' MODIFIED esaki
                If CStr(drpSyriKbn.Tag(Cnt)) = InDat(0) Then
                    drpSyriKbn.SelectedIndex = Cnt
                    Exit For
                End If
            Next
            cmbSyriNaiyo.Text = InDat(1)
            imdatSyonendo.Text = InDat(2)
            imdatSyaken.Text = InDat(3)
            imdatJkTenken.Text = InDat(4)

            'メモ
            imtxtMemo.Text = gParam.Param7

            '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '自動計算不可にする
            m_blnCalcFlg = False
            '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            'グリッドデータ
            If VB.Right(App6.Path, 1) = "\" Then
                FileName = App6.Path & "temp\GridData.tmp"
            Else
                FileName = App6.Path & "\temp\GridData.tmp"
            End If

            'modified yukuta start
            '新グリッドは従来のLoadGridメソッドだと不十分のため、使用しないで手書きする
            'grdMeisai.LoadGrid(FileName, VSFlex7.SaveLoadSettings.flexFileData, False)
            'grdMeisai.Rows = cMEISAI_LINE + 1

            '分類コンボボックスの内容を配列として取得
            strBunrui = Split(grdMeisai.ColComboList(cBUNRUI), "|")
            'strSagyo = Split(grdMeisai.ColComboList(cSAGYOU), "|")
            '作業区分取得用ハッシュテーブルを作成
            htSagyo = MakeHashtableSagyo(True)

            'テキストファイル読み込み
            Using sr As StreamReader = New StreamReader( _
              FileName, Encoding.GetEncoding("Shift_JIS"))
                strTextLine = sr.ReadLine()
                Do Until strTextLine Is Nothing
                    'ArrayListへ格納
                    alTextArray.Add(strTextLine)
                    strTextLine = sr.ReadLine()
                Loop
            End Using

            'テキストファイルから受け継いだ明細情報をグリッドへ表示
            With Me.grdMeisai
                .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
                .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)

                For intCount = 0 To alTextArray.Count - 1

                    '最大行まで書き込んだら処理終了
                    If intCount = cMEISAI_LINE Then Exit For
                    'カラムごとに分解
                    strColVal = Split(alTextArray(intCount), vbTab)

                    '必要項目へ値が入っている行のみ対象
                    If strColVal(cSEIBI_NAIYOU) & strColVal(cBUHIN_NO) & strColVal(cBUNRUI) & _
                       strColVal(cSAGYOU) & strColVal(cTANKA) & strColVal(cNTAX_TANKA) & _
                       strColVal(cCOUNT) & strColVal(cKOUSU) & strColVal(cKOUTIN) <> vbNullString Then

                        .TextMatrix(intCount + 1, cSEIBI_NAIYOU) = strColVal(cSEIBI_NAIYOU)     '内容
                        .TextMatrix(intCount + 1, cBUHIN_NO) = strColVal(cBUHIN_NO)             '部品番号
                        .TextMatrix(intCount + 1, cBUNRUI) = CStr(SerchStringArray(strBunrui, strColVal(cBUNRUI)) - 1)  '分類
                        .TextMatrix(intCount + 1, cSAGYOU) = CType(htSagyo(strColVal(cSAGYOU)), Integer)             '作業
                        If strColVal(cTANKA) <> "" Then
                            .TextMatrix(intCount + 1, cTANKA) = CStrToDec(strColVal(cTANKA))        '単価(税込)
                        End If
                        If strColVal(cNTAX_TANKA) <> "" Then
                            .TextMatrix(intCount + 1, cNTAX_TANKA) = CStrToDec(strColVal(cNTAX_TANKA)) '単価(税抜)
                        End If
                        If strColVal(cCOUNT) <> "" Then
                            .TextMatrix(intCount + 1, cCOUNT) = CStrToDec(strColVal(cCOUNT))        '数量
                        End If
                        If strColVal(cKOUSU) <> "" Then
                            .TextMatrix(intCount + 1, cKOUSU) = CStrToDec(strColVal(cKOUSU))        '工数
                        End If
                        If strColVal(cKOUTIN) <> "" Then
                            .TextMatrix(intCount + 1, cKOUTIN) = CStrToDec(strColVal(cKOUTIN))      '工賃(税込)
                        End If
                        .TextMatrix(intCount + 1, cKAZEI) = CBool(strColVal(cKAZEI))            '非課税
                        .TextMatrix(intCount + 1, cNTAX_KOUTIN) = CStrToDec(strColVal(cNTAX_KOUTIN))    '工賃(税抜)
                        .TextMatrix(intCount + 1, cSYOHI_TANKA) = CStrToDec(strColVal(cSYOHI_TANKA))    '消費税(単価)
                        .TextMatrix(intCount + 1, cSYOHI_KOUTIN) = CStrToDec(strColVal(cSYOHI_KOUTIN))  '消費税(工賃)
                        '小計算出
                        Call Me.CalcSmallSum(ByVal6(.TextMatrix(intCount + 1, cTANKA)), _
                                             ByVal6(.TextMatrix(intCount + 1, cCOUNT)), _
                                             ByVal6(.TextMatrix(intCount + 1, cKOUSU)), _
                                             ByVal6(.TextMatrix(intCount + 1, cKOUTIN)), _
                                             SSum)
                        .TextMatrix(intCount + 1, cSMALL_SUM) = SSum

                    End If

                Next intCount

                .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

                '再計算用構造体（明細グリッド）
                gMoneyInfo.mny_meisai = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

            End With
            'modified yukuta end

            '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '自動計算可能にする
            m_blnCalcFlg = True
            '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '/////追加 2004/12/20 江崎 Ver4.00 HPT4-0007 対応_S /////
            If gInfo.str_eJibaiFlg = "2" Then
                btneJIBAI_MENU.Visible = True 'e-JIBAI起動ボタン
                btneJIBAI_JIBAI.Visible = True 'e-JIBAI接続ボタン
            End If
            '/////追加 2004/12/20 江崎 Ver4.00 HPT4-0007 対応_E /////

            Err.Clear()

        Else
            '--------------
            '入金管理情報取得
            '--------------
            If gParam.Param6 <> "" Then
                gParam.Param2 = getPayMng(SysDB, gParam.Param6)
            End If

            '--------------
            'お客様情報取得
            '--------------
            If gParam.Param2 <> "" Then
                Ret = GetCstInf(gParam.Param2, cGINFO)
                If Ret <> SUCCESS Then
                    gExitCode = 7
                    Unload6(WaitForm)
                    Unload6(Me)
                    Exit Sub
                End If
            End If

            '------------
            '車両情報取得
            '------------
            If gParam.Param3 <> "" Or gParam.Param4 <> "" Then
                Ret = GetCarInf(gParam.Param3, gParam.Param4, cGINFO)
                If Ret <> SUCCESS Then
                    gExitCode = 7
                    Unload6(WaitForm)
                    Unload6(Me)
                    Exit Sub
                End If
            End If

            '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '自動計算不可にする
            m_blnCalcFlg = False
            '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '/////追加 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_S /////
            Call ScreenSet()
            '/////追加 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_E /////

            '------------
            '商談情報取得
            '------------
            If gParam.Param5 <> "" Then
                Ret = ScreenSet_Bsn(gParam.Param5)
                If Ret <> SUCCESS Then
                    gExitCode = 7
                    Unload6(WaitForm)
                    Unload6(Me)
                    Exit Sub
                End If
            End If

            '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '自動計算可能にする
            m_blnCalcFlg = True
            '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '/////削除 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_S /////
            '/////削除 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_E /////

        End If
		
		Call Combo_Size(Me)
		Call RedrawWindow(Me)

		m_HideData_Flm = ControlChars.NullChar '退避エリアのクリア
		
        'modified yukuta start
        '画面サイズの保持
        lngBeforeScreenSizeWidth = Me.ClientSize.Width

        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_Com.com_GetWindowState("BY01")
        'modified yukuta end
		
		'modified yukuta start
		'フォームの表示状態取得処理後、
		'optSiharai(0).Valueへ勝手にTrueが入る事象の対応
        'ただし、新規登録時のみ
        If lblSyoudanNo.Caption = "" Then
            optSiharai(0).Value = False
            optSiharai(1).Value = False
        End If
        'modified yukuta end
		
        '-------------------
		'起動中メッセージ消去
		'-------------------
		Unload6(WaitForm)
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
        'modified yukuta start
        ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        'Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end

    End Sub

	'--------------------------------------
	'概要
	'   退避情報(gInfo)の初期化を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Sub InitInfo()
		
		On Error Resume Next
		Err.Clear()
		
		gInfo.siharai_genkin = False '支払方法(現金)
		gInfo.siharai_urikake = False '支払方法(売掛)
		gInfo.cst_cd = vbNullString '基本．お客様コード
		gInfo.cstpsnco_cd = vbNullString '基本．個人法人区分コード
		gInfo.pic_cd = vbNullString '基本．担当者コード
		gInfo.cst_fstname = vbNullString '基本．お客様姓
		gInfo.cst_lstname = vbNullString '基本．お客様名
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		gInfo.cst_fstkana = vbNullString 'お客様姓カナ
		gInfo.cst_lstkana = vbNullString 'お客様名カナ
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		gInfo.cst_zip = vbNullString '基本．郵便番号
		gInfo.cst_addr1 = vbNullString '基本．住所１（県市区町村
		gInfo.cst_addr2 = vbNullString '基本．住所２（番地）
		gInfo.cst_addr3 = vbNullString '基本．住所３（マンション）
		gInfo.cst_tel = vbNullString '基本．電話番号
		gInfo.cst_conm = vbNullString '個人．会社名
		
		gInfo.cst_cotel = vbNullString '個人．勤務先電話番号
		gInfo.cst_mobile = vbNullString '個人．携帯電話番号
		
		gInfo.gds_kbn = vbNullString '商品コード
		gInfo.gds_maker_cd = vbNullString 'メーカーコード
		gInfo.gds_maker_nm = vbNullString 'メーカー名
		gInfo.gds_model = vbNullString '商品機種
		gInfo.gds_type = vbNullString '商品タイプ
		gInfo.gds_clr = vbNullString '商品カラー
		gInfo.gds_year = vbNullString '年式
		gInfo.syuri_kbn_cd = vbNullString '修理区分コード
		gInfo.syuri_naiyou = vbNullString '修理内容
		gInfo.hm_model = vbNullString '社内機種
		gInfo.hm_type = vbNullString '社内タイプ
		gInfo.hm_hes = vbNullString 'HES名
		gInfo.gds_frmhed = vbNullString 'フレームナンバーHEAD
		gInfo.gds_frmno = vbNullString 'フレームナンバー
		gInfo.gds_ted = vbNullString '排気量
		gInfo.gds_milarge = vbNullString '走行距離
		gInfo.gds_rgtarea = vbNullString '登録番号(地区)
		gInfo.gds_rgtkana = vbNullString '登録番号(かな)
		gInfo.gds_rgtno = vbNullString '登録番号(番号)
		gInfo.gds_rgtfstdate = vbNullString '初年度登録年月日
		gInfo.gds_motlmt = vbNullString '車検期限
		gInfo.gds_chkdate = vbNullString '次回点検年月日
		
		gInfo.status = vbNullString 'ステータス
		gInfo.syodan_no = vbNullString '商談番号
		gInfo.uriage_day = Format6(Today, "YYYY/MM/DD") '売上日
		gInfo.mny_total = vbNullString 'ご請求金額
		gInfo.mny_kazei_sum = 0 '課税対象合計
		gInfo.mny_hikazei_sum = 0 '非課税対象合計
		gInfo.mny_syouhi_zei = 0 '消費税
		gInfo.mny_buhin = 0 '部品代
		gInfo.mny_youhin = 0 '用品代
		gInfo.mny_yusi = 0 '油脂代
		gInfo.mny_koutin = 0 '工賃
		gInfo.mny_A_buyouhin = 0 '部用品合計(課税)
		gInfo.mny_A_touroku = 0 '登録諸費用(課税)
		gInfo.mny_A_tyousei = 0 '調整額(課税)
		gInfo.mny_B_buyouhin = 0 '部用品合計(非課税)
		gInfo.mny_B_touroku = 0 '登録諸費用(非課税)
		gInfo.memo = vbNullString 'メモ
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		gInfo.mny_NTaxBuhin = 0 '部品代(税抜)
		gInfo.mny_NTaxYouhin = 0 '用品代(税抜)
		gInfo.mny_NTaxYusi = 0 '油脂代(税抜)
		gInfo.mny_NTaxKoutin = 0 '工賃(税抜)
		gInfo.mny_NTaxA_buyouhin = 0 '部用品合計(課税)(税抜)
		gInfo.mny_NTaxA_touroku = 0 '登録諸費用(課税)(税抜)
		gInfo.mny_NTaxA_tyousei = 0 '調整額(課税)(税抜)
		gInfo.mny_NTaxKazei_sum = 0 '課税対象合計(税抜)
		
		gInfo.mny_TaxTaxAmt = 0 '消費税(課税対象合計)
		gInfo.mny_TaxParts = 0 '消費税(部品代)
		gInfo.mny_TaxItem = 0 '消費税(用品代)
		gInfo.mny_TaxOil = 0 '消費税(油脂代)
		gInfo.mny_TaxLcharge = 0 '消費税(工賃計)
		gInfo.mny_TaxPartsItem = 0 '消費税(部用品合計)
		gInfo.mny_TaxGdsExpstx = 0 '消費税(登録諸費用)
		gInfo.mny_TaxRprDsct = 0 '消費税(調整額)
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		gWK_CstCD = vbNullString 'お客様コード
		gWK_PicCD = vbNullString '担当者コード
		gWK_SyuriKbn = vbNullString '修理区分コード
		gWK_hmModel = vbNullString '社内機種
		gWK_hmType = vbNullString '社内タイプ
		gWK_hmHES = vbNullString 'HES名
		gWK_CtlgCtglyCD = vbNullString 'カタログカテゴリコード
		gWK_StorCtglyCD = vbNullString '自店カテゴリコード
		
		With gMoneyInfo
			.mny_total = vbNullString '----- ご請求金額
			.mny_buhin = 0 '----- 部品代
			.mny_youhin = 0 '----- 用品代
			.mny_yusi = 0 '----- 油脂代
			.mny_koutin = 0 '----- 工賃
			.mny_A_buyouhin = 0 '----- 部用品合計（課税）
			.mny_A_touroku = 0 '----- 登録諸費用（課税）
			.mny_A_tyousei = 0 '----- 調整額（課税）
			.mny_B_buyouhin = 0 '----- 部用品合計（非課税）
			.mny_B_touroku = 0 '----- 登録諸費用（非課税）
			.mny_kazei_sum = 0 '----- 課税対象合計
			.mny_hikazei_sum = 0 '----- 非課税対象合計
			.mny_syouhi_zei = 0 '----- 消費税
			.mny_meisai = vbNullString '----- 明細グリッド
			'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			.mny_NTaxBuhin = 0 '----- 部品代(税抜)
			.mny_NTaxYouhin = 0 '----- 用品代(税抜)
			.mny_NTaxYusi = 0 '----- 油脂代(税抜)
			.mny_NTaxKoutin = 0 '----- 工賃(税抜)
			.mny_NTaxA_buyouhin = 0 '----- 部用品合計(課税)(税抜)
			.mny_NTaxA_touroku = 0 '----- 登録諸費用(課税)(税抜)
			.mny_NTaxA_tyousei = 0 '----- 調整額(課税)(税抜)
			.mny_NTaxKazei_sum = 0 '----- 課税対象合計(税抜)
			
			.mny_TaxTaxAmt = 0 '----- 消費税(課税対象合計)
			.mny_TaxParts = 0 '----- 消費税(部品代)
			.mny_TaxItem = 0 '----- 消費税(用品代)
			.mny_TaxOil = 0 '----- 消費税(油脂代)
			.mny_TaxLcharge = 0 '----- 消費税(工賃計)
			.mny_TaxPartsItem = 0 '----- 消費税(部用品合計)
			.mny_TaxGdsExpstx = 0 '----- 消費税(登録諸費用)
			.mny_TaxRprDsct = 0 '----- 消費税(調整額)
			'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   初期表示およびクリアボタン押下時のフォームの設定を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Sub ScreenInit()
		
		Dim i As Short 'グリッドの非課税チェックの初期値投入用カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
		
		'********************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>********************
		btnCstSelect.Enabled = True 'お客様情報取得ボタン
		btnGdsSelect.Enabled = True '商品選択ボタン
		btnGenSelect.Enabled = True '現有車選択ボタン
		btnClear.Enabled = True 'クリアボタン
        'modified yukuta start
        btnGetEst.Enabled = True '見積取込ボタン
        'modified yukuta end
        '/////修正 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = True '一行追加ボタン
        '/////修正 2014/10/22 中村 2014年度改善対応_E /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
		btnDelMeisai.Enabled = True '売上明細一行削除ボタン
		btnAllDelMeisai.Enabled = True '売上明細全行削除ボタン
		'/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
		btnPtnYobidasi.Enabled = True '売上パターン呼出ボタン
		btnPtnTouroku.Enabled = True '売上パターン登録ボタン
		btnQukKensaku.Enabled = True 'クイック売上検索ボタン
		btnDenpyou.Enabled = True '売上伝票印刷ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		If gInfo.str_eJibaiFlg = "2" Then
			btneJIBAI_MENU.Visible = True 'e-JIBAI起動ボタン
			btneJIBAI_JIBAI.Visible = True 'e-JIBAI接続ボタン
		End If
		btneJIBAI_MENU.Enabled = True 'e-JIBAI起動ボタン
		btneJIBAI_JIBAI.Enabled = True 'e-JIBAI接続ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnReCalc(0).Enabled = True '再計算ボタン
		btnReCalc(1).Enabled = True '合計計算ボタン
		btnReCalc(2).Enabled = True '調整額計算ボタン
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnDelUriage.Visible = False '売上削除ボタン
		btnMenuBack.Enabled = True 'メニューに戻るボタン
		btnDelUriage.Enabled = True '売上削除ボタン
		btnUriageTouroku.Enabled = True '売上登録ボタン
		
		optSiharai(0).Enabled = True 'オプションボタン(現金)
		optSiharai(1).Enabled = True 'オプションボタン(売掛)
		imdatUriage.Enabled = True '売上日
		drpTantou.Enabled = True '担当者
		drpSyohin.Enabled = True '商品区分
		drpMaker.Enabled = True 'メーカー
		cmbKisyu.Enabled = True '機種
		cmbType.Enabled = True 'タイプ
		cmbColor.Enabled = True 'カラー
		cmbNensiki.Enabled = True '年式
		imnumHaiki.Enabled = True '排気量
		imnumSkKyori.Enabled = True '走行距離
		imtxtFNoHead.Enabled = True 'フレームナンバーヘッド
		imtxtFNoTail.Enabled = True 'フレームナンバー
		cmbTrkNoTiku.Enabled = True '登録番号(地区)
		imtxtTrkNoKana.Enabled = True '登録番号(カナ)
		imtxtTrkNoNum.Enabled = True '登録番号(番号)
		drpSyriKbn.Enabled = True '修理区分
		cmbSyriNaiyo.Enabled = True '修理内容
		imdatSyonendo.Enabled = True '初年度登録
		imdatSyaken.Enabled = True '車検期限
		imdatJkTenken.Enabled = True '次回点検
		imnumMoneyTotal.Enabled = True 'ご請求金額
		imnumKazeiSum.Enabled = False '課税対象合計
		imnumHiKazeiSum.Enabled = False '非課税対象合計
		imnumMoney01.Enabled = False '部品代①
		imnumMoney02.Enabled = False '用品代②
		imnumMoney03.Enabled = False '油脂代③
		imnumMoney04.Enabled = False '工賃④
		imnumMoney05.Enabled = False '課税　部用品合計⑤
		imnumMoney06.Enabled = False '課税　登録諸費用⑥
		imnumMoney07.Enabled = True '課税　調整額⑦
		imnumMoney08.Enabled = False '非課税　部用品合計⑧
		imnumMoney09.Enabled = False '非課税　登録諸費用⑨
		imnumMoney10.Enabled = False '課税対象合計⑩
		imnumMoney11.Enabled = False '課税対象合計⑪
		imnumMoney12.Enabled = False '消費税⑫
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		imnumNotTaxMoney01.Enabled = False '部品代①(税抜)
		imnumNotTaxMoney02.Enabled = False '用品代②(税抜)
		imnumNotTaxMoney03.Enabled = False '油脂代③(税抜)
		imnumNotTaxMoney04.Enabled = False '工賃④(税抜)
		imnumNotTaxMoney05.Enabled = False '部用品合計⑤(税抜)
		imnumNotTaxMoney06.Enabled = False '登録諸費用⑥(税抜)
		imnumChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税込)
		imnumNotTaxChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
		imnumNotTaxKazeiSum.Enabled = False '課税対象合計⑩(税抜)
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		grdMeisai.Editable = VSFlex7.EditableSettings.flexEDKbd
		grdMeisai.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
		imtxtMemo.Enabled = True 'メモ欄
		
		'********
		'3Dの設定
		'********
        imdatUriage.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '売上日
        drpTantou.FlatStyle = FlatStyle.Standard '担当者
        drpSyohin.FlatStyle = FlatStyle.Standard '商品区分
        drpMaker.FlatStyle = FlatStyle.Standard 'メーカー
        cmbKisyu.FlatStyle = FlatStyle.Standard '機種
        cmbType.FlatStyle = FlatStyle.Standard 'タイプ
        cmbColor.FlatStyle = FlatStyle.Standard 'カラー
        cmbNensiki.FlatStyle = FlatStyle.Standard '年式
        imnumHaiki.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '排気量
        imnumSkKyori.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '走行距離
        imtxtFNoHead.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバーヘッド
        imtxtFNoTail.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバー
        cmbTrkNoTiku.FlatStyle = FlatStyle.Standard '登録番号(地区)
        imtxtTrkNoKana.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '登録番号(カナ)
        imtxtTrkNoNum.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '登録番号(番号)
        drpSyriKbn.FlatStyle = FlatStyle.Standard '修理区分
        cmbSyriNaiyo.FlatStyle = FlatStyle.Standard '修理内容
        imdatSyonendo.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '初年度登録
        imdatSyaken.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '車検期限
        imdatJkTenken.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '次回点検
        imnumMoneyTotal.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'ご請求金額
        imnumMoney07.BorderStyle = Windows.Forms.BorderStyle.Fixed3D '課税　調整額⑦
        imtxtMemo.BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'メモ欄
		'********************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>********************
		
		lblCstName.Text = "" 'お客様名
		lblSyoudanNo.Caption = vbNullString 'ご商談番号
		optSiharai(0).Value = False 'オプションボタン(現金)
		optSiharai(1).Value = False 'オプションボタン(売掛)
        imdatUriage.Text = Format6(Today, "YYYY/MM/DD") '売上日
        drpTantou.SelectedIndex = cNO_SELECTED '担当者
		impstPostNo.Value = vbNullString '郵便番号
		lblAdress1.Text = vbNullString '住所(県市区郡町村)
		lblAdress2.Text = vbNullString '住所(番地)
		lblAdress3.Text = vbNullString '住所(マンション名等)
		lblTel.Caption = vbNullString '電話番号
		lblMobileTel.Caption = vbNullString '携帯電話番号
		lblCorpName.Text = vbNullString '会社名
		lblCorpTel.Caption = vbNullString '会社電話番号
        drpSyohin.SelectedIndex = cNO_SELECTED '商品区分
        drpMaker.SelectedIndex = cNO_SELECTED 'メーカー
		cmbKisyu.Text = vbNullString '機種
		
		'*****コンボ初期化*****
        cmbKisyu.Items.Clear()
        '*********************
		
		cmbType.Text = vbNullString 'タイプ
		
		'*****コンボ初期化*****
        cmbType.Items.Clear()
		'*********************
		
		cmbColor.Text = vbNullString 'カラー
		
		'*****コンボ初期化*****
        cmbColor.Items.Clear()
		'*********************
		
		cmbNensiki.Text = vbNullString '年式
        imnumHaiki.Text = vbNullString '排気量
        imnumSkKyori.Text = vbNullString '走行距離
		'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
		cmbTrkNoTiku.Text = vbNullString
		'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
		imtxtTrkNoKana.Text = vbNullString '登録番号(カナ)
		imtxtTrkNoNum.Text = vbNullString '登録番号(番号)
        drpSyriKbn.SelectedIndex = cNO_SELECTED '修理区分
		cmbSyriNaiyo.Text = vbNullString '修理内容
        imdatSyonendo.Value = Nothing '初年度登録
        imdatSyaken.Value = Nothing '車検期限
        imdatJkTenken.Value = Nothing '次回点検
		imtxtFNoHead.Text = vbNullString 'フレームナンバーヘッド
		imtxtFNoTail.Text = vbNullString 'フレームナンバー
		imnumMoneyTotal.Value = vbNullString 'ご請求金額
		imnumKazeiSum.Value = 0 '課税対象合計
		imnumHiKazeiSum.Value = 0 '非課税対象合計
		imnumMoney01.Value = 0 '部品代①
		imnumMoney02.Value = 0 '用品代②
		imnumMoney03.Value = 0 '油脂代③
		imnumMoney04.Value = 0 '工賃④
		imnumMoney05.Value = 0 '課税　部用品合計⑤
		imnumMoney06.Value = 0 '課税　登録諸費用⑥
		imnumMoney07.Value = 0 '課税　調整額⑦
		imnumMoney08.Value = 0 '非課税　部用品合計⑧
		imnumMoney09.Value = 0 '非課税　登録諸費用⑨
		imnumMoney10.Value = 0 '課税対象合計⑩
		imnumMoney11.Value = 0 '課税対象合計⑪
        imnumMoney12.Value = 0 '消費税⑪
        imnumMoney13.Value = 0 '消費税⑪(下部)
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		imnumNotTaxMoney01.Value = 0 '部品代①(税抜)
		imnumNotTaxMoney02.Value = 0 '用品代②(税抜)
		imnumNotTaxMoney03.Value = 0 '油脂代③(税抜)
		imnumNotTaxMoney04.Value = 0 '工賃④(税抜)
		imnumNotTaxMoney05.Value = 0 '部用品合計⑤(税抜)
		imnumNotTaxMoney06.Value = 0 '登録諸費用⑥(税抜)
		imnumChousei.Value = 0 '【金額情報ﾀﾌﾞ】調整額⑦(税込)
		imnumNotTaxChousei.Value = 0 '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
		imnumNotTaxKazeiSum.Value = 0 '課税対象合計⑩(税抜)
		
		'変数初期化(消費税額)
		m_curTaxTaxAmt = 0 '課税対象合計
		m_curTaxParts = 0 '部品代
		m_curTaxItem = 0 '用品代
		m_curTaxOil = 0 '油脂代
		m_curTaxLcharge = 0 '工賃計
		m_curTaxPartsItem = 0 '部用品合計
		m_curTaxGdsExpstx = 0 '登録諸費用
		m_curTaxRprDsct = 0 '調整額
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		imtxtMemo.Text = vbNullString
		
		Call ZZ00_Com.com_initSSCommand(btnUriageTouroku, 229, "クイック売上を登録します。")
		Call ZZ00_Com.com_initSSCommand(btnClear, 3000, "画面をクリアします。")
		'********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************
		
		'-------------------
		'グリッド設定内容退避
		'-------------------
		With grdMeisai
            ' MODIFIED NINOMIYA
			.Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
			'**************************
			'非課税チェックに初期値０投入
			'**************************
			For i = 1 To .Rows - 1
                If fncN2DZ(.TextMatrix(i, cKAZEI)) <> -1 Then
                    .TextMatrix(i, cKAZEI) = 0
                End If
			Next

            ' $TODO: CELL->TEXTMATRIX: gGrdOldVal: ' gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

		End With
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
		' MODIFIED esaki
		ssatBY01.SelectedTab = ssatBY01.TabPages(0)
		'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
	End Sub

	'--------------------------------------
	'概要
	'   gInfoを元に画面の設定を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Public Sub ScreenSet()
		
		On Error Resume Next
		Err.Clear()

        ' $TODO: 以下のコードはOnErrorResumeにより動作する。
		lblCstName.Text = gInfo.cst_fstname & cZSPC & gInfo.cst_lstname	'お客様名
		lblSyoudanNo.Caption = gInfo.syodan_no 'ご商談番号
		
		optSiharai(0).Value = gInfo.siharai_genkin 'オプションボタン(現金)
		optSiharai(1).Value = gInfo.siharai_urikake 'オプションボタン(売掛)
		
        imdatUriage.Text = Format6(gInfo.uriage_day, "YYYY/MM/DD")
		If gInfo.pic_cd = vbNullString Then
            drpTantou.SelectedIndex = cNO_SELECTED '担当者(未選択)
		Else
			Call SeekCmbItem(drpTantou, CInt(gInfo.pic_cd)) '担当者
		End If
		impstPostNo.Value = gInfo.cst_zip '郵便番号
		lblAdress1.Text = gInfo.cst_addr1 '住所(県市区郡町村)
		lblAdress2.Text = gInfo.cst_addr2 '住所(番地)
		lblAdress3.Text = gInfo.cst_addr3 '住所(マンション名等)
		lblTel.Caption = gInfo.cst_tel '電話番号
		lblMobileTel.Caption = gInfo.cst_mobile '携帯電話番号
		lblCorpName.Text = gInfo.cst_conm '会社名
		lblCorpTel.Caption = gInfo.cst_cotel '会社電話番号
		If gInfo.gds_kbn = vbNullString Then
            drpSyohin.SelectedIndex = cNO_SELECTED '商品区分(未選択)
		Else
			Call SeekCmbItem(drpSyohin, CInt(gInfo.gds_kbn)) '商品区分
		End If
		If gInfo.gds_maker_cd = vbNullString Then
            drpMaker.SelectedIndex = cNO_SELECTED 'メーカー(未選択)
		Else
			Call SeekCmbItem(drpMaker, CInt(gInfo.gds_maker_cd)) 'メーカー
		End If
		cmbKisyu.Text = gInfo.gds_model '機種
		cmbType.Text = gInfo.gds_type 'タイプ
		cmbColor.Text = gInfo.gds_clr 'カラー
		cmbNensiki.Text = gInfo.gds_year '年式
        imnumHaiki.Text = gInfo.gds_ted '排気量
        imnumSkKyori.Text = gInfo.gds_milarge '走行距離
		'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
		cmbTrkNoTiku.Text = gInfo.gds_rgtarea
		'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
		imtxtTrkNoKana.Text = gInfo.gds_rgtkana '登録番号(カナ)
		imtxtTrkNoNum.Text = gInfo.gds_rgtno '登録番号(番号)
		imtxtFNoHead.Text = gInfo.gds_frmhed 'フレームナンバー　HEAD
		imtxtFNoTail.Text = gInfo.gds_frmno 'フレームナンバー
		If gInfo.syuri_kbn_cd = vbNullString Then
            drpSyriKbn.SelectedIndex = cNO_SELECTED '修理区分(未選択)
		Else
			Call SeekCmbItem(drpSyriKbn, CInt(gInfo.syuri_kbn_cd)) '修理区分
		End If
		cmbSyriNaiyo.Text = gInfo.syuri_naiyou '修理内容
		If gInfo.gds_rgtfstdate = vbNullString Then
            imdatSyonendo.Value = Nothing
		Else
			imdatSyonendo.Value = Format6(gInfo.gds_rgtfstdate, "YYYY/MM/DD")
		End If
		'///// 2003/06/06 故障管理No.003 対応_S/////
		If gInfo.gds_motlmt = vbNullString Then
			'///// 2003/06/06 故障管理No.003 対応_E/////
            imdatSyaken.Value = Nothing
		Else
			imdatSyaken.Value = Format6(gInfo.gds_motlmt, "YYYY/MM/DD")
		End If
		If gInfo.gds_chkdate = vbNullString Then
            imdatJkTenken.Value = Nothing '次回点検
		Else
			imdatJkTenken.Value = Format6(gInfo.gds_chkdate, "YYYY/MM/DD")
		End If
		
		imnumMoneyTotal.Value = gInfo.mny_total 'ご請求金額
		imnumKazeiSum.Value = gInfo.mny_kazei_sum '課税対象合計
		imnumHiKazeiSum.Value = gInfo.mny_hikazei_sum '非課税対象合計
		imnumMoney01.Value = gInfo.mny_buhin '部品代①
		imnumMoney02.Value = gInfo.mny_youhin '用品代②
		imnumMoney03.Value = gInfo.mny_yusi '油脂代③
		imnumMoney04.Value = gInfo.mny_koutin '工賃④
		imnumMoney05.Value = gInfo.mny_A_buyouhin '課税　部用品合計⑤
		imnumMoney06.Value = gInfo.mny_A_touroku '課税　登録諸費用⑥
		imnumMoney07.Value = gInfo.mny_A_tyousei '課税　調整額⑦
		imnumMoney08.Value = gInfo.mny_B_buyouhin '非課税　部用品合計⑧
        imnumMoney09.Value = gInfo.mny_B_touroku '非課税　登録諸費用⑨
        imnumMoney10.Value = gInfo.mny_NTaxKazei_sum '課税対象合計⑩
        imnumMoney12.Value = gInfo.mny_syouhi_zei '消費税⑪
        imnumMoney13.Value = gInfo.mny_syouhi_zei '消費税⑪(下部)
        imnumMoney11.Value = gInfo.mny_hikazei_sum '非課税対象合計⑫
        imtxtMemo.Text = gInfo.memo 'メモ
		
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		imnumNotTaxMoney01.Value = gInfo.mny_NTaxBuhin '部品代①(税抜)
		imnumNotTaxMoney02.Value = gInfo.mny_NTaxYouhin '用品代②(税抜)
		imnumNotTaxMoney03.Value = gInfo.mny_NTaxYusi '油脂代③(税抜)
		imnumNotTaxMoney04.Value = gInfo.mny_NTaxKoutin '工賃④(税抜)
		imnumNotTaxMoney05.Value = gInfo.mny_NTaxA_buyouhin '部用品合計⑤(税抜)
		imnumNotTaxMoney06.Value = gInfo.mny_NTaxA_touroku '登録諸費用⑥(税抜)
		imnumChousei.Value = gInfo.mny_A_tyousei '【金額情報ﾀﾌﾞ】調整額⑦(税込)
		imnumNotTaxChousei.Value = gInfo.mny_NTaxA_tyousei '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
		imnumNotTaxKazeiSum.Value = gInfo.mny_NTaxKazei_sum '課税対象合計⑩(税抜)
		
		m_curTaxTaxAmt = gInfo.mny_TaxTaxAmt '消費税(課税対象合計)
		m_curTaxParts = gInfo.mny_TaxParts '消費税(部品代)
		m_curTaxItem = gInfo.mny_TaxItem '消費税(用品代)
		m_curTaxOil = gInfo.mny_TaxOil '消費税(油脂代)
		m_curTaxLcharge = gInfo.mny_TaxLcharge '消費税(工賃計)
		m_curTaxPartsItem = gInfo.mny_TaxPartsItem '消費税(部用品合計)
		m_curTaxGdsExpstx = gInfo.mny_TaxGdsExpstx '消費税(登録諸費用)
		m_curTaxRprDsct = gInfo.mny_TaxRprDsct '消費税(調整額)
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		btnCstSelect.Enabled = True 'お客様情報取得ボタン
		btnGdsSelect.Enabled = True '商品選択ボタン
		btnGenSelect.Enabled = True '現有車選択ボタン
		btnClear.Enabled = True 'クリアボタン
        'modified yukuta start
        btnGetEst.Enabled = True '見積取込ボタン
        'modified yukuta end
        '/////修正 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = True '一行追加ボタン
        '/////修正 2014/10/22 中村 2014年度改善対応_E /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
		btnDelMeisai.Enabled = True '売上明細一行削除ボタン
		btnAllDelMeisai.Enabled = True '売上明細全行削除ボタン
		'/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
		btnPtnYobidasi.Enabled = True '売上パターン呼出ボタン
		btnPtnTouroku.Enabled = True '売上パターン登録ボタン
		btnQukKensaku.Enabled = True 'クイック売上検索ボタン
		btnDenpyou.Enabled = True '売上伝票印刷ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		If gInfo.str_eJibaiFlg = "2" Then
			btneJIBAI_MENU.Visible = True 'e-JIBAI起動ボタン
			btneJIBAI_JIBAI.Visible = True 'e-JIBAI接続ボタン
		End If
		btneJIBAI_MENU.Enabled = True 'e-JIBAI起動ボタン
		btneJIBAI_JIBAI.Enabled = True 'e-JIBAI接続ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnReCalc(0).Enabled = True '再計算ボタン
		btnReCalc(1).Enabled = True '合計計算ボタン
		btnReCalc(2).Enabled = True '調整額計算ボタン
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnMenuBack.Enabled = True 'メニューに戻るボタン
		
		If gInfo.status = cSTATUS_URIAGE Then
			
			'********************<<↓↓修正開始　2001/12/25　三戸↓↓>>********************
			Call ZZ00_Com.com_initSSCommand(btnUriageTouroku, 223, "売上修正を登録します。")
			Call ZZ00_Com.com_initSSCommand(btnClear, 3011, "新規登録画面を表示します。")
			'********************<<↑↑修正終了　2001/12/25　三戸↑↑>>********************
			
			btnDelUriage.Visible = True
			btnDelUriage.Enabled = True '売上削除ボタン
		Else
			btnDelUriage.Visible = False
			btnDelUriage.Enabled = False '売上削除ボタン
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   エラー時の画面設定を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Sub ScreenErr()
		
		On Error Resume Next
		Err.Clear()
		'********<< 2001/12/25 EDIT-START NAGAI システムエラー時は各項目も抑止する >>********
		'********************<<↓↓修正開始　2001/12/05　三戸↓↓>>********************
		optSiharai(0).Enabled = False 'オプションボタン(現金)
		optSiharai(1).Enabled = False 'オプションボタン(売掛)
		imdatUriage.Enabled = False '売上日
		drpTantou.Enabled = False '担当者
		drpSyohin.Enabled = False '商品区分
		drpMaker.Enabled = False 'メーカー
		cmbKisyu.Enabled = False '機種
		cmbType.Enabled = False 'タイプ
		cmbColor.Enabled = False 'カラー
		cmbNensiki.Enabled = False '年式
		imnumHaiki.Enabled = False '排気量
		imnumSkKyori.Enabled = False '走行距離
		imtxtFNoHead.Enabled = False 'フレームナンバーヘッド
		imtxtFNoTail.Enabled = False 'フレームナンバー
		cmbTrkNoTiku.Enabled = False '登録番号(地区)
		imtxtTrkNoKana.Enabled = False '登録番号(カナ)
		imtxtTrkNoNum.Enabled = False '登録番号(番号)
		drpSyriKbn.Enabled = False '修理区分
		cmbSyriNaiyo.Enabled = False '修理内容
		imdatSyonendo.Enabled = False '初年度登録
		imdatSyaken.Enabled = False '車検期限
		imdatJkTenken.Enabled = False '次回点検
		imnumMoneyTotal.Enabled = False 'ご請求金額
		imnumKazeiSum.Enabled = False '課税対象合計
		imnumHiKazeiSum.Enabled = False '非課税対象合計
		imnumMoney01.Enabled = False '部品代①
		imnumMoney02.Enabled = False '用品代②
		imnumMoney03.Enabled = False '油脂代③
		imnumMoney04.Enabled = False '工賃④
		imnumMoney05.Enabled = False '課税　部用品合計⑤
		imnumMoney06.Enabled = False '課税　登録諸費用⑥
		imnumMoney07.Enabled = False '課税　調整額⑦
		imnumMoney08.Enabled = False '非課税　部用品合計⑧
		imnumMoney09.Enabled = False '非課税　登録諸費用⑨
		imnumMoney10.Enabled = False '課税対象合計⑩
		imnumMoney11.Enabled = False '課税対象合計⑪
		imnumMoney12.Enabled = False '消費税⑫
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		imnumNotTaxMoney01.Enabled = False '部品代①(税抜)
		imnumNotTaxMoney02.Enabled = False '用品代②(税抜)
		imnumNotTaxMoney03.Enabled = False '油脂代③(税抜)
		imnumNotTaxMoney04.Enabled = False '工賃④(税抜)
		imnumNotTaxMoney05.Enabled = False '部用品合計⑤(税抜)
		imnumNotTaxMoney06.Enabled = False '登録諸費用⑥(税抜)
		imnumChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税込)
		imnumNotTaxChousei.Enabled = False '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
		imnumNotTaxKazeiSum.Enabled = False '課税対象合計⑩(税抜)
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		grdMeisai.Editable = VSFlex7.EditableSettings.flexEDNone
		grdMeisai.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
		
		imtxtMemo.Enabled = False 'メモ欄
		
		btnCstSelect.Enabled = False 'お客様情報取得ボタン
		btnGdsSelect.Enabled = False '商品選択ボタン
		btnGenSelect.Enabled = False '現有車選択ボタン
		btnClear.Enabled = False 'クリアボタン
        'modified yukuta start
        btnGetEst.Enabled = False '見積取込ボタン
        'modified yukuta end
        '/////修正 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = False '一行追加ボタン
        '/////修正 2014/10/22 中村 2014年度改善対応_E /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
		btnDelMeisai.Enabled = False '売上明細一行削除ボタン
		btnAllDelMeisai.Enabled = False '売上明細全行削除ボタン
		'/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
		btnPtnYobidasi.Enabled = False '売上パターン呼出ボタン
		btnPtnTouroku.Enabled = False '売上パターン登録ボタン
		btnQukKensaku.Enabled = False 'クイック売上検索ボタン
		btnDenpyou.Enabled = False '売上伝票印刷ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
		btneJIBAI_MENU.Enabled = False 'e-JIBAI起動ボタン
		btneJIBAI_JIBAI.Enabled = False 'e-JIBAI接続ボタン
		'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnReCalc(0).Enabled = False '再計算ボタン
		btnReCalc(1).Enabled = False '合計計算ボタン
		btnReCalc(2).Enabled = False '調整額計算ボタン
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		btnDelUriage.Enabled = False '売上削除ボタン
		btnUriageTouroku.Enabled = False '売上登録ボタン
		btnMenuBack.Enabled = True 'メニューに戻るボタン
		btnMenus(2).Enabled = True 'お客様情報設定ボタン
		btnMenus(3).Enabled = True '修理商談ボタン
		btnMenus(4).Enabled = True '売掛管理ボタン
		'********
		'3Dの設定
		'********
		optSiharai(0).Appearance = 0 'オプションボタン(現金)
		optSiharai(1).Appearance = 0 'オプションボタン(売掛)
        imdatUriage.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '売上日
        drpTantou.FlatStyle = FlatStyle.Flat '担当者
        drpSyohin.FlatStyle = FlatStyle.Flat '商品区分
        drpMaker.FlatStyle = FlatStyle.Flat 'メーカー
        cmbKisyu.FlatStyle = FlatStyle.Flat '機種
        cmbType.FlatStyle = FlatStyle.Flat 'タイプ
        cmbColor.FlatStyle = FlatStyle.Flat 'カラー
        cmbNensiki.FlatStyle = FlatStyle.Flat '年式
        imnumHaiki.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '排気量
        imnumSkKyori.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '走行距離
        imtxtFNoHead.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバーヘッド
        imtxtFNoTail.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバー
        cmbTrkNoTiku.FlatStyle = FlatStyle.Flat '登録番号(地区)
        imtxtTrkNoKana.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '登録番号(カナ)
        imtxtTrkNoNum.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '登録番号(番号)
        drpSyriKbn.FlatStyle = FlatStyle.Flat '修理区分
        cmbSyriNaiyo.FlatStyle = FlatStyle.Flat '修理内容
        imdatSyonendo.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '初年度登録
        imdatSyaken.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '車検期限
        imdatJkTenken.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '次回点検
        imnumMoneyTotal.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'ご請求金額
        imnumMoney07.BorderStyle = Windows.Forms.BorderStyle.FixedSingle '課税　調整額⑦
        imtxtMemo.BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'メモ欄
		'********************<<↑↑修正終了　2001/12/05　三戸↑↑>>********************
		'********<< 2001/12/25 EDIT-E N D NAGAI システムエラー時は各項目も抑止する >>********
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
		' MODIFIED esaki
		ssatBY01.SelectedTab = ssatBY01.TabPages(0)
		'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
	End Sub

	'--------------------------------------
	'概要
    ' TODO: memo  画面より情報を取得し、gInfoに設定する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function ScreenGet() As Short
		
		On Error Resume Next
		Err.Clear()
		
		gInfo.siharai_genkin = optSiharai(0).Value
		gInfo.siharai_urikake = optSiharai(1).Value
		
        If imdatUriage.Value Is Nothing Then
            gInfo.uriage_day = vbNullString
        Else
            gInfo.uriage_day = Format6(imdatUriage.Value, "YYYY/MM/DD") '売上日
        End If
		
        If drpTantou.SelectedIndex = cNO_SELECTED Then
            gInfo.pic_cd = vbNullString '担当者コード(未選択)
        Else
            gInfo.pic_cd = CStr(drpTantou.Tag(drpTantou.SelectedIndex)) '担当者コード
        End If
		
		gInfo.cst_zip = impstPostNo.Value '郵便番号
		
		If drpSyohin.Text = "" Then
			gInfo.gds_kbn = vbNullString '商品区分(未選択)
		Else
            gInfo.gds_kbn = CStr(drpSyohin.Tag(drpSyohin.SelectedIndex)) '商品区分
		End If
		
		If drpMaker.Text = "" Then
			gInfo.gds_maker_cd = vbNullString 'メーカー(未選択)
		Else
            gInfo.gds_maker_cd = CStr(drpMaker.Tag(drpMaker.SelectedIndex)) 'メーカー
		End If
		
		gInfo.gds_model = cmbKisyu.Text '機種
		gInfo.gds_type = cmbType.Text 'タイプ
		gInfo.gds_clr = cmbColor.Text 'カラー
		gInfo.gds_year = cmbNensiki.Text '年式
        If imnumHaiki.Value Is Nothing Then
            gInfo.gds_ted = vbNullString
        Else
            gInfo.gds_ted = imnumHaiki.Text '排気量
        End If
		gInfo.gds_rgtarea = cmbTrkNoTiku.Text '登録番号(地区)
		gInfo.gds_rgtkana = imtxtTrkNoKana.Text '登録番号(カナ)
		gInfo.gds_rgtno = imtxtTrkNoNum.Text '登録番号(番号)
		
		If IsNull6(gInfo.gds_milarge) = True Then
			gInfo.gds_milarge = vbNullString
		Else
            gInfo.gds_milarge = imnumSkKyori.Text '走行距離
		End If
		
		gInfo.gds_frmhed = imtxtFNoHead.Text 'フレームナンバーヘッド
		gInfo.gds_frmno = imtxtFNoTail.Text 'フレームナンバー
		
		If drpSyriKbn.Text = "" Then
			gInfo.syuri_kbn_cd = vbNullString '修理区分(未選択)
		Else
            gInfo.syuri_kbn_cd = CStr(drpSyriKbn.Tag(drpSyriKbn.SelectedIndex)) '修理区分
		End If
		
		gInfo.syuri_naiyou = cmbSyriNaiyo.Text '修理内容
		gInfo.gds_rgtfstdate = Format6(imdatSyonendo.Value, "YYYY/MM/DD") '初年度登録
		gInfo.gds_motlmt = Format6(imdatSyaken.Value, "YYYY/MM/DD") '車検期限
		gInfo.gds_chkdate = Format6(imdatJkTenken.Value, "YYYY/MM/DD") '次回点検
		gInfo.mny_total = ChangeString(ByVal6(imnumMoneyTotal.Value)) 'ご請求金額
		gInfo.mny_buhin = imnumMoney01.Value '部品代①
		gInfo.mny_youhin = imnumMoney02.Value '用品代②
		gInfo.mny_yusi = imnumMoney03.Value '油脂代③
		gInfo.mny_koutin = imnumMoney04.Value '工賃④
		gInfo.mny_A_buyouhin = imnumMoney05.Value '課税　部用品合計⑤
		gInfo.mny_A_touroku = imnumMoney06.Value '課税　登録諸費用⑥
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		gInfo.mny_B_buyouhin = imnumMoney08.Value '非課税　部用品合計⑧
		gInfo.mny_B_touroku = imnumMoney09.Value '非課税　登録諸費用⑨
		gInfo.mny_kazei_sum = imnumKazeiSum.Value '課税対象合計⑩
		gInfo.mny_hikazei_sum = imnumHiKazeiSum.Value '非課税対象合計⑪
		gInfo.mny_syouhi_zei = imnumMoney12.Value '消費税⑫
		gInfo.memo = imtxtMemo.Text 'メモ
		'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		gInfo.mny_NTaxBuhin = imnumNotTaxMoney01.Value '部品代①(税抜)
		gInfo.mny_NTaxYouhin = imnumNotTaxMoney02.Value '用品代②(税抜)
		gInfo.mny_NTaxYusi = imnumNotTaxMoney03.Value '油脂代③(税抜)
		gInfo.mny_NTaxKoutin = imnumNotTaxMoney04.Value '工賃④(税抜)
		gInfo.mny_NTaxA_buyouhin = imnumNotTaxMoney05.Value '部用品合計⑤(税抜)
		gInfo.mny_NTaxA_touroku = imnumNotTaxMoney06.Value '登録諸費用⑥(税抜)
		gInfo.mny_A_tyousei = imnumChousei.Value '【金額情報ﾀﾌﾞ】調整額⑦(税込)
		gInfo.mny_NTaxA_tyousei = imnumNotTaxChousei.Value '【金額情報ﾀﾌﾞ】調整額⑦(税抜)
		gInfo.mny_NTaxKazei_sum = imnumNotTaxKazeiSum.Value '課税対象合計⑩(税抜)
		
		gInfo.mny_TaxTaxAmt = m_curTaxTaxAmt '消費税(課税対象合計)
		gInfo.mny_TaxParts = m_curTaxParts '消費税(部品代)
		gInfo.mny_TaxItem = m_curTaxItem '消費税(用品代)
		gInfo.mny_TaxOil = m_curTaxOil '消費税(油脂代)
		gInfo.mny_TaxLcharge = m_curTaxLcharge '消費税(工賃計)
		gInfo.mny_TaxPartsItem = m_curTaxPartsItem '消費税(部用品合計)
		gInfo.mny_TaxGdsExpstx = m_curTaxGdsExpstx '消費税(登録諸費用)
		gInfo.mny_TaxRprDsct = m_curTaxRprDsct '消費税(調整額)
		'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

		gInfo.cst_cd = gWK_CstCD 'お客様コード
		gInfo.hm_model = gWK_hmModel '社内機種
		gInfo.hm_type = gWK_hmType '社内タイプ
		gInfo.hm_hes = gWK_hmHES 'HES名
		gInfo.cat_ctgcd = gWK_CtlgCtglyCD 'カタログカテゴリコード
		gInfo.store_ctgcd = gWK_StorCtglyCD '自店カテゴリコード
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   確認メッセージを表示し、ＯＫであれば画面の初期化を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25      新規作成
	'   2004/12/16      修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub btnClear_Click() Handles btnClear.Click
		
		Dim PushBtn As Short '押下ボタン
		Dim Ret As Short
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '自画面抑止
		
		Call ZZ00_Com.com_showMessage("BY01Q19", Me.hWnd, PushBtn)
		If PushBtn = MsgBoxResult.Ok Then 'OKボタンクリック
			
			Call InitInfo() '初期化
			Call ScreenInit() '画面表示
			
			'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
			
			Call setBY01Title() 'frmBY01のタイトル設定
			
			'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

			Call ZZ00_Com.com_initSSCommand(btnClear, 3000, "画面をクリアします。") '----- 新規見積ボタン
			
			'**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********
			
			Me.Enabled = True
            imdatUriage.Focus()
			Me.Enabled = False
			gPrevFrmID = ""
			
			'********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
			'--------------
			'グリッド初期化
			'--------------
			Call setFlexgrd(NewBsn)
			
			'----------
			'担当者取得
			'----------
			Ret = getPicNM(NewBsn, 0)
			
			'------------
			'商品区分取得
			'------------
			Ret = getGdsType(NewBsn, 0)
			
			'------------
			'メーカー取得
			'------------
			Ret = getMakerNM(NewBsn, 0)
			
			'------------
			'登録番号取得
			'------------
			Ret = getRgtArea(NewBsn, 0)
			
			'------------
			'修理区分取得
			'------------
			Ret = getRprTyp(NewBsn, 0)
			
			'------------
			'修理内容取得
			'------------
			Ret = getRprCont()
			'********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********
			
		End If
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
		Call RedrawWindow(Me)
		
		'**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーを行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short '戻り値
		
		Me.Enabled = False
		Ret = ZZ00_Com.com_prtScreenImage
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'   お客様選択ボタン押下
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnCstSelect_Click() Handles btnCstSelect.Click
		
		Dim sCstCode As String = "" 'お客様コード
		Dim FNoHead As String = "" 'フレームナンバーHEAD
		Dim FNoTail As String = "" 'フレームナンバー
		Dim Ret As Short '戻り値
		Dim objHitosSub As Object = Nothing 'オブジェクト
		Dim i As Short 'カウンタ

		' MODIFiED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'--------
		'画面抑止
		'--------
		Me.Enabled = False
		
		'***************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>***************
		'お客様選択後は変更できないようにする
		If (gInfo.cst_cd <> vbNullString) And (gInfo.cst_cd <> "99999999999") Then
			
			Call ZZ00_Com.com_showMessage("BY01E71", Me.hWnd, Ret)
			DoEvents6()
			Me.Enabled = True
			Exit Sub
			
		End If
		'***************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>***************
		
		'----------
		'Object取得
		'----------
		' MODIFIED nagano START
		' TODO: objHitosSub = CreateObject6(cSUB_OBJ_NAME1)
		asmCom = System.Reflection.Assembly.LoadFrom(AP_NAME_SUB_Name)
		objHitosSub = asmCom.CreateInstance(cSUB_OBJ_NAME1)
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnCstSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Exit Sub
		End If
		
		'----------
		'子画面表示
		'----------
		Ret = objHitosSub.KJ02_FormOpen(ZZ00_Com, SysDB, WorkDB, "BY01")
		sCstCode = objHitosSub.cst_cd
		FNoHead = objHitosSub.gds_frmhed
		FNoTail = objHitosSub.gds_frmno
		
		If Ret <> SUCCESS Then
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnCstSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'----------
		'Object開放
		'----------
		objHitosSub = Nothing
		
		'--------------
		'お客様情報取得
		'--------------
		If sCstCode <> "" Then
			Ret = GetCstInf(sCstCode, cGAMEN)
			If Ret <> SUCCESS Then
				Call ScreenErr()
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
		End If
		
		'------------
		'車両情報取得
		'------------
		If FNoHead <> "" And FNoTail <> "" Then
			Ret = GetCarInf(FNoHead, FNoTail, cGAMEN)
			If Ret <> SUCCESS Then
				Call ScreenErr()
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
		End If
		
		'***<<↓新規追加 2001/11/27 三戸↓>>***
		DoEvents6() 'イベントのクリア
		'***<<↑追加終了 2001/11/27 三戸↑>>***
		
		'----------
		'画面非抑止
		'----------
		Me.Enabled = True
		
		'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		gPrevFrmID = ""
		
	End Sub

	'--------------------------------------
	'概要
	'   商品選択ボタン押下
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnGdsSelect_Click() Handles btnGdsSelect.Click
		
		Dim sGdsCD As String = "" '商品コード
		Dim Ret As Short '戻り値
		Dim objHitosSub As Object = Nothing 'オブジェクト
		Dim i As Short 'カウンタ

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'--------
		'画面抑止
		'--------
		Me.Enabled = False
		
		'----------
		'Object取得
		'----------
		' MODIFIED nagano START
		' TODO: objHitosSub = CreateObject6(cSUB_OBJ_NAME2)
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		objHitosSub = asmCom.CreateInstance(cSUB_OBJ_NAME2)
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnGdsSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Exit Sub
		End If
		
		'----------
		'子画面表示
		'----------
		Ret = objHitosSub.SH05_FormOpen(ZZ00_Com, SysDB, WorkDB, "BY01", "", "", "", "", "")
		sGdsCD = objHitosSub.o_Syohin_cd
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnGdsSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'----------
		'Object開放
		'----------
		objHitosSub = Nothing
		
		'------------
		'商品情報取得
		'------------
		If sGdsCD <> "" Then
			Ret = GetGdsInf(sGdsCD, cGAMEN)
			If Ret <> SUCCESS Then
				Me.Enabled = True
				Call ScreenErr()
				Me.Enabled = True
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
		End If
		
		'***<<↓新規追加 2001/11/27 三戸↓>>***
		DoEvents6() 'イベントのクリア
		'***<<↑追加終了 2001/11/27 三戸↑>>***
		
		'----------
		'画面非抑止
		'----------
		Me.Enabled = True
		
		'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'   現有車選択ボタン押下
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnGenSelect_Click() Handles btnGenSelect.Click
		
		Dim sFNoHead As String = "" 'フレームナンバーヘッド
		Dim sFNoTail As String = "" 'フレームナンバー
		Dim Ret As Short '戻り値
		Dim objHitosSub As Object = Nothing 'オブジェクト
		Dim i As Short 'カウンタ
		Dim PushBtn As Short 'ボタン戻り値
		Dim sSql As String = "" 'SQL
		Dim Errmsg As String = "" 'エラーメッセージ

		' MODIFIED nagano
		Dim asmCom As System.Reflection.Assembly
		' MODIFIED nagano

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'--------
		'画面抑止
		'--------
		Me.Enabled = False
		
		'--------
		'チェック
		'--------
		If gWK_CstCD = cUESAMA Or gWK_CstCD = vbNullString Then
			Ret = ZZ00_Com.com_showMessage("BY01E47", Me.hWnd, PushBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'--------------
		'所有車チェック
		'--------------
		sSql = "SELECT * FROM TTB_GDSINF WHERE cst_cd=" & ZZ00_Com.com_convSQL(gWK_CstCD) & ""
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
		If Ret = cNODATA Then
			Call ZZ00_Com.com_showMessage("BY01I11", Me.hWnd, Ret)
			Me.Enabled = True
			Exit Sub
		End If

		'----------
		'Object取得
		'----------
		' MODIFIED nagano START
		' TODO: objHitosSub = CreateObject6(cSUB_OBJ_NAME3)
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
		objHitosSub = asmCom.CreateInstance(cSUB_OBJ_NAME3)
		' MODIFIED nagano END
		If Err.Number <> 0 Then
			Call objHitosSub.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnCarSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Exit Sub
		End If
		
		'----------
		'子画面表示
		'----------
		Ret = objHitosSub.SH07_FormOpen(ZZ00_Com, SysDB, WorkDB, "BY01", gWK_CstCD)
		sFNoHead = objHitosSub.o_gds_frmhed
		sFNoTail = objHitosSub.o_gds_frmno
		If Ret <> SUCCESS Then
			Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Ret, "frmBY01", "btnCarSelect_Click", CStr(Err.Number))
			objHitosSub = Nothing
			Me.Enabled = True
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'----------
		'Object開放
		'----------
		objHitosSub = Nothing
		
		'------------
		'車両情報取得
		'------------
		
		'ドロップダウンの抑止
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = "Change"
        ' $TODO: (要)妥当性確認: drpMaker.Tag = "Change"

		If sFNoHead <> vbNullString And sFNoTail <> vbNullString Then
			Ret = HaritukeKakunin(sFNoHead, sFNoTail)
			Select Case Ret
				Case 1
					'データ無
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
                    ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
				Case 2
					'ロックエラー
					Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "BY01", "btnGenSelect_Click")
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
                    ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
				Case 3
					'その他エラー
					Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnGenSelect_Click", CStr(Ret), "ERROR OF RECORDSET")
					''                 Call ScreenErr
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
                    ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub
			End Select
		End If
		
		'ドロップダウンの抑止解除
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
        ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString

		DoEvents6()
		'----------
		'画面非抑止
		'----------
		Me.Enabled = True
		
		'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'売上明細削除ボタンが押下された場合、売上明細より1行削除する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   s
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnDelMeisai_Click() Handles btnDelMeisai.Click
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short '押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '自画面抑止
		
		With grdMeisai
			If .TextMatrix(.Row, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(.Row, cBUHIN_NO) <> vbNullString Or .TextMatrix(.Row, cBUNRUI) <> vbNullString Or .TextMatrix(.Row, cSAGYOU) <> vbNullString Or .TextMatrix(.Row, cTANKA) <> vbNullString Or .TextMatrix(.Row, cCOUNT) <> vbNullString Or .TextMatrix(.Row, cKOUSU) <> vbNullString Or .TextMatrix(.Row, cKOUTIN) <> vbNullString Or .TextMatrix(.Row, cKAZEI) = -1 Then
				
				Ret = ZZ00_Com.com_showMessage("BY01Q48", Me.hWnd, PushBtn)
				If PushBtn = MsgBoxResult.Ok Then
					.RemoveItem((.Row))
					.Rows += 1
					'********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-040） >>********
					'非課税チェックに初期値０を入れる
					.TextMatrix(.Rows - 1, cKAZEI) = 0
					'********<< 2002/03/19 NAGAI EDIT-E N D 故障対応（故障番号：S-040） >>********
				End If
			End If
		End With
		
		Me.Enabled = True '抑止解除
		
	End Sub
	
	'--------------------------------------
	'概要
	'   メニューボタンが押下された場合の処理を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   s
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnMenus_Click(ByRef Index As Short)
		
		Dim sGmnID As String = "" '遷移先画面ID
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'ボタン戻り値
		Dim sAplName As String = "" '遷移先業務ID
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '自画面抑止
		
		Select Case Index
			Case 2
				sGmnID = "KJ01" 'お客様情報
				sAplName = "お客様情報設定画面"
			Case 3
				'********************<<↓↓ EDIT-START 2001/11/15 三戸 ↓↓>>********************
				sGmnID = "UK01" '売掛管理
				'********************<<↑↑ EDIT-E N D 2001/11/15 三戸 ↑↑>>********************
				sAplName = "売掛管理画面"
		End Select
		
		'変更有無チェック
		Ret = HenkouCheck()
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, sAplName)
			If PushBtn <> MsgBoxResult.Ok Then
				Me.Enabled = True
				Exit Sub
			End If
		End If
		
		'共通の業務規制チェック関数をCALL
		Ret = ZZ00_Com.com_chkAplExec(SysDB, WorkDB, sGmnID, Me.hWnd)
		'戻り値の判定
		If Ret <> 0 Then
			'業務規制エラー
			'エラー通知ダイアログ出力
			Call ZZ00_Com.com_showMessage("K000E15", Me.hWnd, PushBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		'パラメータ書込
		
		Ret = ZZ00_Com.com_SetARGVEx(WorkDB, gPrevFrmID, "BY01", sGmnID, gParam.reg, gPrevFrmData, "", "", "", lblSyoudanNo.Caption)
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		Unload6(Me)
		
	End Sub
	
	'--------------------------------------
	'概要
	'   お客様コードからお客様情報を取得する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   sCstID
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Public Function GetCstInf(ByRef sCstID As String, ByRef Mode As Short) As Short
		
		Dim sSql As String = "" 'SQL文字列
		Dim Ret As Short '戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'-----------------
		'お客様基本TBL読込
		'-----------------
		sSql = "SELECT * "
		sSql &= "FROM TTB_CSTSTD LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd=TTB_CSTPSN.cst_cd WHERE "
		sSql = sSql & "TTB_CSTSTD.cst_cd=" & ZZ00_Com.com_convSQL(sCstID)
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
		If Ret <> SUCCESS Then
			Return FAILURE
		End If
		
		'--------------------
		'お客様基本TBL情報退避
		'--------------------
		Select Case Mode
			Case cGINFO
				With rs
					'--------
					'情報退避
					'--------
					gInfo.cst_cd = ChangeString(.Fields("TTB_CSTSTD.cst_cd").Value) 'お客様コード
					gInfo.cstpsnco_cd = ChangeString(.Fields("cstpsnco_cd").Value) '法人個人区分コード
					gInfo.pic_cd = ChangeString(.Fields("pic_cd").Value) '担当者コード
					gInfo.cst_fstname = ChangeString(.Fields("cst_fstname1").Value) 'お客様名姓
					gInfo.cst_lstname = ChangeString(.Fields("cst_lstname1").Value) 'お客様名名
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
					gInfo.cst_fstkana = ChangeString(.Fields("cst_fstname2").Value) 'お客様名姓
					gInfo.cst_lstkana = ChangeString(.Fields("cst_lstname2").Value) 'お客様名名
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
					gInfo.cst_zip = ChangeString(.Fields("cst_zip").Value) '郵便番号
					gInfo.cst_addr1 = ChangeString(.Fields("cst_addr1").Value) '住所１
					gInfo.cst_addr2 = ChangeString(.Fields("cst_addr2").Value) '住所２
					gInfo.cst_addr3 = ChangeString(.Fields("cst_addr3").Value) '住所３
					gInfo.cst_tel = ChangeString(.Fields("cst_tel").Value) '電話番号
					gInfo.cst_conm = ChangeString(.Fields("cst_conm").Value) '会社名
					gInfo.cst_cotel = ChangeString(.Fields("cst_cotel").Value) '会社電話番号
					gInfo.cst_mobile = ChangeString(.Fields("cst_mobile").Value) '携帯電話番号
					gWK_CstCD = gInfo.cst_cd 'お客様コード
					gWK_PicCD = gInfo.pic_cd '担当者コード
				End With
				
			Case cGAMEN
				With rs
					'--------
					'情報退避
					'--------
					gWK_CstCD = ChangeString(.Fields("TTB_CSTSTD.cst_cd").Value) 'お客様コード
					gWK_PicCD = ChangeString(.Fields("pic_cd").Value) '担当者コード
					
					'--------
					'画面設定
					'--------
					lblCstName.Text = ChangeString(.Fields("cst_fstname1").Value) & cZSPC & ChangeString(.Fields("cst_lstname1").Value) 'お客様名
					impstPostNo.Value = ChangeString(.Fields("cst_zip").Value) '郵便番号
					lblAdress1.Text = ChangeString(.Fields("cst_addr1").Value) '住所１
					lblAdress2.Text = ChangeString(.Fields("cst_addr2").Value) '住所２
					lblAdress3.Text = ChangeString(.Fields("cst_addr3").Value) '住所３
					lblTel.Caption = ChangeString(.Fields("cst_tel").Value) '電話番号
					lblCorpName.Text = ChangeString(.Fields("cst_conm").Value) '会社名
					lblCorpTel.Caption = ChangeString(.Fields("cst_cotel").Value) '会社電話番号
					lblMobileTel.Caption = ChangeString(.Fields("cst_mobile").Value) '携帯電話番号
					Call SeekCmbItem(drpTantou, CInt(gWK_PicCD))
					
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
					gInfo.cst_fstname = ChangeString(.Fields("cst_fstname1").Value) 'お客様名姓
					gInfo.cst_lstname = ChangeString(.Fields("cst_lstname1").Value) 'お客様名名
					gInfo.cst_fstkana = ChangeString(.Fields("cst_fstname2").Value) 'お客様名姓
					gInfo.cst_lstkana = ChangeString(.Fields("cst_lstname2").Value) 'お客様名名
					'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
					
				End With
		End Select
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   商品コードから商品情報を取得する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   sCstID
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Public Function GetGdsInf(ByRef sGdsCD As String, ByRef Mode As Short) As Short
		
		Dim sSql As String = "" 'SQL文字列
		Dim Ret As Short '戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'---------------
		'商品情報TBL読込
		'---------------
		sSql = "SELECT * FROM MTB_GDSINF WHERE gds_cd=" & sGdsCD
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
		If Ret <> SUCCESS Then
			Return FAILURE
		End If
		
		'--------------------
		'商品情報TBL情報退避
		'--------------------
		Select Case Mode
			Case cGINFO
				With rs
					'--------
					'情報退避
					'--------
					gInfo.gds_kbn = ChangeNumber(.Fields("gds_typecd").Value) '商品区分
					gInfo.gds_maker_cd = ChangeNumber(.Fields("maker_cd").Value) 'メーカーコード
					gInfo.gds_model = ChangeString(.Fields("gds_model").Value) '機種
					gInfo.gds_type = ChangeString(.Fields("gds_type").Value) 'タイプ
					gInfo.gds_clr = ChangeString(.Fields("gds_clr").Value) 'カラー
					gInfo.gds_year = ChangeString(.Fields("gds_year").Value) '年式
					gInfo.hm_model = ChangeString(.Fields("hm_model").Value) '社内機種
					gInfo.hm_type = ChangeString(.Fields("hm_type").Value) '社内タイプ
					gInfo.hm_hes = ChangeString(.Fields("hm_hes").Value) 'HES名
					gInfo.gds_frmhed = ChangeString(.Fields("gds_frmhed").Value) 'フレームナンバーHEAD
					gInfo.gds_ted = ChangeString(.Fields("gds_ted").Value) '排気量
					gInfo.cat_ctgcd = ChangeString(.Fields("cat_ctgcd").Value) 'カタログカテゴリコード
					gInfo.store_ctgcd = ChangeString(.Fields("stre_ctgcd").Value) '自店カテゴリコード
				End With
			Case cGAMEN
				With rs
					'--------
					'情報退避
					'--------
					gWK_hmModel = ChangeString(.Fields("hm_model").Value) '社内機種
					gWK_hmType = ChangeString(.Fields("hm_type").Value) '社内タイプ
					gWK_hmHES = ChangeString(.Fields("hm_hes").Value) 'HES名
					gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) 'カタログカテゴリコード
					gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '自店カテゴリコード

					'--------
					'画面表示
					'--------
					If IsNull6(.Fields("gds_typecd").Value) = True Then
                        drpSyohin.SelectedIndex = cNO_SELECTED '商品区分(未選択)
					Else
						Call SeekCmbItem(drpSyohin, CInt(.Fields("gds_typecd").Value)) '商品区分
					End If
					
					If IsNull6(.Fields("maker_cd").Value) = True Then
                        drpMaker.SelectedIndex = cNO_SELECTED 'メーカーコード(未選択)
					Else
						Call SeekCmbItem(drpMaker, CInt(.Fields("maker_cd").Value)) 'メーカーコード
					End If
					cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '機種
					cmbType.Text = ChangeString(.Fields("gds_type").Value) 'タイプ
					cmbColor.Text = ChangeString(.Fields("gds_clr").Value) 'カラー
					cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '年式
					imtxtFNoHead.Text = ChangeString(.Fields("gds_frmhed").Value) 'フレームナンバーHEAD
                    imnumHaiki.Text = ChangeNumber(.Fields("gds_ted").Value) '排気量
					
				End With
		End Select
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   フレーム番号から車両情報を取得する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   sCstID
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Public Function GetCarInf(ByRef sFNoHead As String, ByRef sFNoTail As String, ByRef Mode As Short) As Short
		
		Dim sSql As String = "" 'SQL文字列
		Dim Ret As Short '戻り値
		
		On Error Resume Next
		Err.Clear()
		
		'---------------
		'車両情報TBL読込
		'---------------
		sSql = "SELECT * FROM TTB_GDSINF WHERE gds_frmhed=" & ZZ00_Com.com_convSQL(sFNoHead) & " AND gds_frmno=" & ZZ00_Com.com_convSQL(sFNoTail) & " AND del_flg=0"
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
		If Ret = cERROTHER Then
			Return FAILURE
		End If
		
		'--------------------
		'車両情報TBL情報退避
		'--------------------
		Select Case Mode
			Case cGINFO
				With rs
					'--------
					'情報退避
					'--------
					If IsNull6(.Fields("gds_typecd").Value) = True Then
						gInfo.gds_kbn = CStr(cNO_SELECTED) '商品区分
					Else
						gInfo.gds_kbn = ChangeNumber(.Fields("gds_typecd").Value) '商品区分
					End If
					gInfo.cat_ctgcd = ChangeString(.Fields("cat_ctgcd").Value) 'カタログカテゴリコード
					gInfo.store_ctgcd = ChangeString(.Fields("store_ctgcd").Value) '自店カテゴリコード
					If IsNull6(.Fields("maker_cd").Value) = True Then
						gInfo.gds_maker_cd = cNO_SELECTED 'メーカーコード
					Else
						gInfo.gds_maker_cd = CStr(ChangeString(.Fields("maker_cd").Value)) 'メーカーコード
					End If
					gInfo.gds_model = ChangeString(.Fields("gds_model").Value) '機種
					gInfo.gds_type = ChangeString(.Fields("gds_type").Value) 'タイプ
					gInfo.gds_clr = ChangeString(.Fields("gds_clr").Value) 'カラー
					gInfo.gds_year = ChangeString(.Fields("gds_year").Value) '年式
					gInfo.hm_model = ChangeString(.Fields("hm_model").Value) '社内機種
					gInfo.hm_type = ChangeString(.Fields("hm_type").Value) '社内タイプ
					gInfo.hm_hes = ChangeString(.Fields("hm_hes").Value) 'HES名
					gInfo.gds_frmhed = ChangeString(.Fields("gds_frmhed").Value) 'フレームナンバーHEAD
					gInfo.gds_frmno = ChangeString(.Fields("gds_frmno").Value) 'フレームナンバーTAIL
					gInfo.gds_ted = ChangeString(.Fields("gds_ted").Value) '排気量
					gInfo.gds_rgtarea = ChangeString(.Fields("gds_rgtarea").Value) 'ナンバー地区
					gInfo.gds_rgtkana = ChangeString(.Fields("gds_rgtkana").Value) 'ナンバーかな
					gInfo.gds_rgtno = ChangeString(.Fields("gds_rgtno").Value) 'ナンバー数字
					If IsNull6(.Fields("gds_rgtfstdate").Value) = True Then
						gInfo.gds_rgtfstdate = vbNullString
					Else
						gInfo.gds_rgtfstdate = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '初回登録年月日
					End If
					If IsNull6(.Fields("gds_motlmt").Value) = True Then
						gInfo.gds_motlmt = vbNullString
					Else
						gInfo.gds_motlmt = .Fields("gds_motlmt").Value '車検期限
					End If
					gInfo.gds_milarge = ChangeString(.Fields("gds_milarge").Value) '走行距離
					If IsNull6(.Fields("gds_chkdate").Value) = True Then
						gInfo.gds_chkdate = vbNullString
					Else
						gInfo.gds_chkdate = .Fields("gds_chkdate").Value '次回点検年月
					End If
				End With
				
			Case cGAMEN
				With rs
					
					'--------
					'情報退避
					'--------
					gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) 'カタログカテゴリコード
					gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '自店カテゴリコード
					gWK_hmModel = ChangeString(.Fields("hm_model").Value) '社内機種
					gWK_hmType = ChangeString(.Fields("hm_type").Value) '社内タイプ
					gWK_hmHES = ChangeString(.Fields("hm_hes").Value) 'HES名
					
					'--------
					'画面表示
					'--------
					If IsNull6(.Fields("gds_typecd").Value) = True Then
                        drpSyohin.SelectedIndex = cNO_SELECTED '商品区分(未選択)
					Else
						Call SeekCmbItem(drpSyohin, CInt(.Fields("gds_typecd").Value)) '商品区分
					End If
					If IsNull6(.Fields("maker_cd").Value) = True Then
                        drpMaker.SelectedIndex = cNO_SELECTED 'メーカー(未選択)
					Else
						Call SeekCmbItem(drpMaker, CInt(.Fields("maker_cd").Value)) 'メーカー
					End If
					cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '機種
					cmbType.Text = ChangeString(.Fields("gds_type").Value) 'タイプ
					cmbColor.Text = ChangeString(.Fields("gds_clr").Value) 'カラー
					cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '年式
					imtxtFNoHead.Text = ChangeString(.Fields("gds_frmhed").Value) 'フレームナンバーHEAD
					imtxtFNoTail.Text = ChangeString(.Fields("gds_frmno").Value) 'フレームナンバーTAIL
                    imnumHaiki.Text = ChangeString(.Fields("gds_ted").Value) '排気量
					
					'******** << ↓↓EDIT-START 修正 2001/11/13 三戸 >> ************************
					'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
					cmbTrkNoTiku.Text = ChangeString(.Fields("gds_rgtarea").Value)
					'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
					'******** << ↑↑EDIT-E N D 修正 2001/11/13 三戸 >> ************************
					
					imtxtTrkNoKana.Text = ChangeString(.Fields("gds_rgtkana").Value) 'ナンバーかな
					imtxtTrkNoNum.Text = ChangeString(.Fields("gds_rgtno").Value) 'ナンバー数字
                    imnumSkKyori.Text = ChangeString(.Fields("gds_milarge").Value) '走行距離
					If IsNull6(.Fields("gds_rgtfstdate").Value) = True Then
						imdatSyonendo.Value = vbNullString '初年度登録年月日
					Else
						imdatSyonendo.Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '初年度登録年月日
					End If
					If IsNull6(.Fields("gds_motlmt").Value) = True Then
						imdatSyaken.Value = vbNullString
					Else
						imdatSyaken.Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '車検期限
					End If
					If IsNull6(.Fields("gds_chkdate").Value) = True Then
						imdatJkTenken.Value = vbNullString
					Else
						imdatJkTenken.Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '次回点検年月
					End If
				End With
		End Select
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   売上パターン登録画面を表示する
	'担当者
	'   三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnPtnTouroku_Click() Handles btnPtnTouroku.Click
		
		Dim Ret As Short
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '自画面抑止
		'------------
		'入力チェック
		'------------
		Ret = PtnInputCheck()
		If Ret <> SUCCESS Then
			Me.Enabled = True
			Exit Sub
		End If
		
		frmBY03.Show(VBRUN.FormShowConstants.vbModal) '自フォーム抑止
		
		DoEvents6()
		Me.Enabled = True '抑止解除
		
		Me.SetFocus()
		
	End Sub

	'--------------------------------------
	'概要
	'   売上パターン呼出画面を表示する
	'担当者
	'   三戸　佑介
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnPtnYobidasi_Click() Handles btnPtnYobidasi.Click
		
		Dim Ret As Short '戻り値
		Dim SqlCommand As String = "" 'SQL
		Dim PushBtn As Short '押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'--------
		'SQL作成
		'--------
		SqlCommand = "SELECT TTB_RPRPTNSTD.rprptn_no," & "TTB_RPRPTNSTD.rprptn_nm," & "MTB_RPRTYPE.rprtype," & "TTB_RPRPTNSTD.gds_model," & "TTB_RPRPTNSTD.gds_type," & "TTB_RPRPTNSTD.gds_ted" & " FROM TTB_RPRPTNSTD LEFT JOIN MTB_RPRTYPE" & " ON TTB_RPRPTNSTD.rprest_typecd = MTB_RPRTYPE.rprtype_cd" & " WHERE TTB_RPRPTNSTD.rprptn_typecd = '1'" '' &
		' '************************ << ↓↓EDIT-START 2001/11/14 三戸 >> ************************
		'************************ << ↑↑EDIT-E N D 2001/11/14 三戸 >> ************************
		Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", rs)
		Select Case Ret
			Case cNODATA
				Ret = ZZ00_Com.com_showMessage("BY01I10", Me.hWnd, PushBtn)
				Me.Enabled = True
				Exit Sub
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "delMPtnDB", "BY02") 'メッセージ呼出
				Me.Enabled = True
				Exit Sub
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnPtnTobidasi")
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		
		frmBY02.Show(VBRUN.FormShowConstants.vbModal) '自フォーム抑止
		
		DoEvents6()
		Me.Enabled = True
		
		Me.SetFocus()
		gPrevFrmID = ""
		
	End Sub

	'--------------------------------------
	'概要
	'   クイック売上検索画面を表示する
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnQukKensaku_Click() Handles btnQukKensaku.Click
		
		Dim Ret As Short '処理の返り値
		Dim PushBtn As Short '押下ボタンの値
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'変更有無チェック
		Ret = HenkouCheck()
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "クイック売上検索画面")
			If PushBtn <> MsgBoxResult.Ok Then
				Me.Enabled = True
				Exit Sub
			End If
		End If
		
		frmBY04.Show(VBRUN.FormShowConstants.vbModal) '自フォーム抑止
		
		DoEvents6()
		Me.Enabled = True
		
		Me.SetFocus()
		
		imnumKazeiSum.Enabled = False '課税対象合計
		imnumHiKazeiSum.Enabled = False '非課税対象合計
		imnumMoney01.Enabled = False '部品代①
		imnumMoney02.Enabled = False '用品代②
		imnumMoney03.Enabled = False '油脂代③
		imnumMoney04.Enabled = False '工賃④
		imnumMoney05.Enabled = False '課税　部用品合計⑤
		imnumMoney06.Enabled = False '課税　登録諸費用⑥
		imnumMoney08.Enabled = False '非課税　部用品合計⑧
		imnumMoney09.Enabled = False '非課税　登録諸費用⑨
		imnumMoney10.Enabled = False '課税対象合計⑩
		imnumMoney11.Enabled = False '課税対象合計⑪
		imnumMoney12.Enabled = False '消費税⑫
		
		'**********<<↓↓　故障修正開始　2001/12/03　三戸　↓↓>>**********
		'**********************************************************************
		'検索後Tabキーでオプションボタンの値が変わってしまう事象対応 絶対消さないで！
		'**********************************************************************
		Select Case True
			Case optSiharai(0).Value
				optSiharai(0).Value = True
				optSiharai(1).Value = False
			Case optSiharai(1).Value
				optSiharai(0).Value = False
				optSiharai(1).Value = True
		End Select
		'**********<<↑↑　故障修正終了　2001/12/03　三戸　↑↑>>**********
		gPrevFrmID = ""
	End Sub

	'--------------------------------------
	'概要
	'金額の変更チェック
	'担当者
	'永井
	'履歴
	'   2001/12/15     新規作成
	'   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function Money_Comp() As Short
		
		On Error Resume Next
		Err.Clear()
		
		Money_Comp = cCHANGED
		
		With gMoneyInfo
			'***************<<↓↓故障修正開始　2002/01/28　三戸↓↓>>***************
			'ご請求金額が空文字のときは０に変換してから比較する。
            If ChangeNumber(.mny_total) <> ChangeNumber(ByVal6(imnumMoneyTotal.Text)) Then
                Exit Function
            End If
			'***************<<↑↑故障修正終了　2002/01/28　三戸↑↑>>***************
			If .mny_buhin <> ChangeNumber(ByVal6(imnumMoney01.Value)) Then '----- 部品代
				Exit Function
			End If
			If .mny_youhin <> ChangeNumber(ByVal6(imnumMoney02.Value)) Then '----- 用品代
				Exit Function
			End If
			If .mny_yusi <> ChangeNumber(ByVal6(imnumMoney03.Value)) Then '----- 油脂代
				Exit Function
			End If
			If .mny_koutin <> ChangeNumber(ByVal6(imnumMoney04.Value)) Then '----- 工賃
				Exit Function
			End If
			If .mny_A_buyouhin <> ChangeNumber(ByVal6(imnumMoney05.Value)) Then '----- 部用品合計（課税）
				Exit Function
			End If
			If .mny_A_touroku <> ChangeNumber(ByVal6(imnumMoney06.Value)) Then '----- 登録諸費用（課税）
				Exit Function
            End If
            '********<< 2023/09/07 KAWACHI EDIT-START Ver5.9対応（インボイス対応） >>********
            If .mny_A_tyousei <> ChangeNumber(ByVal6(imnumMoney07.Value)) Then '----- 調整額
                Exit Function
            End If
            '********<< 2023/09/07 KAWACHI EDIT-END Ver5.9対応（インボイス対応） >>********
			If .mny_B_buyouhin <> ChangeNumber(ByVal6(imnumMoney08.Value)) Then '----- 部用品合計（非課税）
				Exit Function
			End If
			If .mny_B_touroku <> ChangeNumber(ByVal6(imnumMoney09.Value)) Then '----- 登録諸費用（非課税）
				Exit Function
			End If
			If .mny_kazei_sum <> ChangeNumber(ByVal6(imnumMoney10.Value)) Then '----- 課税対象合計
				Exit Function
			End If
			If .mny_hikazei_sum <> ChangeNumber(ByVal6(imnumMoney11.Value)) Then '----- 非課税対象合計
				Exit Function
			End If
			If .mny_syouhi_zei <> ChangeNumber(ByVal6(imnumMoney12.Value)) Then '----- 消費税
				Exit Function
			End If
			'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			If .mny_NTaxBuhin <> ChangeNumber(ByVal6(imnumNotTaxMoney01.Value)) Then '----- 部品代(税抜)
				Exit Function
			End If
			If .mny_NTaxYouhin <> ChangeNumber(ByVal6(imnumNotTaxMoney02.Value)) Then '----- 用品代(税抜)
				Exit Function
			End If
			If .mny_NTaxYusi <> ChangeNumber(ByVal6(imnumNotTaxMoney03.Value)) Then '----- 油脂代(税抜)
				Exit Function
			End If
			If .mny_NTaxKoutin <> ChangeNumber(ByVal6(imnumNotTaxMoney04.Value)) Then '----- 工賃(税抜)
				Exit Function
			End If
			If .mny_NTaxA_buyouhin <> ChangeNumber(ByVal6(imnumNotTaxMoney05.Value)) Then '----- 部用品合計(税抜)
				Exit Function
			End If
			If .mny_NTaxA_touroku <> ChangeNumber(ByVal6(imnumNotTaxMoney06.Value)) Then '----- 登録諸費用(税抜)
				Exit Function
			End If
			If .mny_A_tyousei <> ChangeNumber(ByVal6(imnumChousei.Value)) Then '----- 調整額(税込)
				Exit Function
			End If
			If .mny_NTaxA_tyousei <> ChangeNumber(ByVal6(imnumNotTaxChousei.Value)) Then '----- 調整額(税抜)
				Exit Function
			End If
			If .mny_NTaxKazei_sum <> ChangeNumber(ByVal6(imnumNotTaxKazeiSum.Value)) Then '----- 課税対象合計(税抜)
				Exit Function
			End If
			
			If .mny_TaxTaxAmt <> ChangeNumber(m_curTaxTaxAmt) Then '----- 消費税(課税対象合計)
				Exit Function
			End If
			If .mny_TaxParts <> ChangeNumber(m_curTaxParts) Then '----- 消費税(部品代)
				Exit Function
			End If
			If .mny_TaxItem <> ChangeNumber(m_curTaxItem) Then '----- 消費税(用品代)
				Exit Function
			End If
			If .mny_TaxOil <> ChangeNumber(m_curTaxOil) Then '----- 消費税(油脂代)
				Exit Function
			End If
			If .mny_TaxLcharge <> ChangeNumber(m_curTaxLcharge) Then '----- 消費税(工賃計)
				Exit Function
			End If
			If .mny_TaxPartsItem <> ChangeNumber(m_curTaxPartsItem) Then '----- 消費税(部用品合計)
				Exit Function
			End If
			If .mny_TaxGdsExpstx <> ChangeNumber(m_curTaxGdsExpstx) Then '----- 消費税(登録諸費用)
				Exit Function
			End If
			If .mny_TaxRprDsct <> ChangeNumber(m_curTaxRprDsct) Then '----- 消費税(調整額)
				Exit Function
			End If
			'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            ' $TODO: CELL->TEXTMATRIX: If .mny_meisai <> grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) Then '----- 明細グリッド
            If .mny_meisai <> grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) Then '----- 明細グリッド
                Exit Function
            End If
			
		End With
		
		Return cNOCHANGE
		
	End Function

	'--------------------------------------
	'概要
	'   クイック売上の登録または修正を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25      新規作成
	'   2004/12/16      修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub btnUriageTouroku_Click() Handles btnUriageTouroku.Click
		
		Dim Ret As Short '戻り値
		Dim sSyodanNo As String = "" '商談番号
		Dim PushBtn As Short 'メッセージ戻り値
		Dim i As Integer 'カウンタ
		Dim iInput As Integer '入力行数
		Dim sNaiyou As String = "" '整備内容
		Dim sBuhinno As String = "" '部品番号
		Dim sBunrui As String = "" '分類
		Dim sSagyou As String = "" '作業
		Dim sTanka As String = "" '単価
		Dim sCount As String = "" '数量
		Dim sKousu As String = "" '工数
		Dim sKoutin As String = "" '工賃
		Dim iKazei As Short
		Dim ginfowk As ALL_INFOMATION '情報退避領域
		Dim lSyohin As Integer '商品区分コード
		Dim lMaker As Integer 'メーカーコード
		Dim sKisyu As String = "" '機種
		Dim sType As String = "" 'タイプ
		Dim sColor As String = "" 'カラー
		Dim sNensiki As String = "" '年式
		Dim sUriage As String = ""
		Dim SeikyuId As String = ""
		Dim nRtn As Short
		Dim nPushBtn As Short
		
		Me.Enabled = False
		gUpdateTime = Now
		
		On Error Resume Next
		Err.Clear()
		
		'--------
		'自動表示
		'--------
		If (Me.ActiveControl Is drpSyohin) Or (Me.ActiveControl Is drpMaker) Or (Me.ActiveControl Is cmbKisyu) Or (Me.ActiveControl Is cmbType) Or (Me.ActiveControl Is cmbColor) Or (Me.ActiveControl Is cmbNensiki) Then
			'--------
			'値の退避
			'--------
            lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
            lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
			sKisyu = cmbKisyu.Text
			sType = cmbType.Text
			sColor = cmbColor.Text
			sNensiki = cmbNensiki.Text
			
			Ret = GdsAutoDisp(lSyohin, lMaker, sKisyu, sType, sColor, sNensiki, "")
		End If
		
		'------------
		'初期状態退避
		'------------
		ginfowk = gInfo
		
		'--------------
		'再計算チェック
		'--------------
		If Money_Comp() = cCHANGED Then
			'********<< 2002/03/20 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			'' ''********************<<↓↓修正開始　2001/12/06　三戸↓↓>>********************
			'' ''********************<<↑↑修正終了　2001/12/06　三戸↑↑>>********************
			Ret = ZZ00_Com.com_showMessage("BY01I72", Me.hWnd, PushBtn) 'vbExclamation→vbInformationへ
			'********<< 2002/03/20 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			gInfo = ginfowk
			Me.Enabled = True
			Exit Sub
		End If
		
		'----------------
		'明細件数チェック
		'----------------
		iInput = 0
		With grdMeisai
			For i = .FixedRows To .Rows - 1
				
				sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
				sBuhinno = .TextMatrix(i, cBUHIN_NO)
				sBunrui = .TextMatrix(i, cBUNRUI)
				sSagyou = .TextMatrix(i, cSAGYOU)
				sTanka = .TextMatrix(i, cTANKA)
				sCount = .TextMatrix(i, cCOUNT)
				sKousu = .TextMatrix(i, cKOUSU)
				sKoutin = .TextMatrix(i, cKOUTIN)
				iKazei = .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI)
				
				If sNaiyou <> vbNullString Or sBuhinno <> vbNullString Or sBunrui <> vbNullString Or sSagyou <> vbNullString Or sTanka <> vbNullString Or sCount <> vbNullString Or sKousu <> vbNullString Or sKoutin <> vbNullString Or iKazei = -1 Then
					iInput += 1
				End If
			Next
		End With
		If iInput = 0 Then
			Ret = ZZ00_Com.com_showMessage("BY01E33", Me.hWnd, PushBtn)
			gInfo = ginfowk
			Me.Enabled = True
			
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(2)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			
			'**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********
			With grdMeisai
				.TopRow = 1 '1行目を表示上の最上段にセットする
				.Row = 1 '1行目をカレントレコードにする
				.Col = cSEIBI_NAIYOU '整備内容をカレントカラムにする
				.ShowCell(1, cSEIBI_NAIYOU) '明細の整備内容を表示する
				Me.Enabled = True '画面の抑止解除
                .SetFocus() '明細にフォーカスをセットする
                'modified yukuta 
                'Enterイベントで２行目フォーカスになっているため()
                .Row = 1
            End With
			'**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********
			
			Exit Sub
		End If
		
		'------------
		'入力チェック
		'------------
		Ret = InputCheck()
		If Ret <> SUCCESS Then
			gInfo = ginfowk
			Me.Enabled = True 'InputCheckの中に移動
			Exit Sub
		End If
		
		'******** << ↓↓EDIT-START KOSYOU_NO-251 2001/11/13 三戸 >> ************************
		'-------------
		'売上日未設定時
		'-------------
        If IsDate6(imdatUriage.Text) = False Then
            Ret = ZZ00_Com.com_showMessage("BY01E64", Me.hWnd, PushBtn)
            gInfo = ginfowk
            Me.Enabled = True
            imdatUriage.Focus()
            Exit Sub
        End If
		
		'***************<<↓↓　新規追加開始　2001/12/11　三戸　↓↓>>***************
		'-----------------------------------------
		'売上日が現在の日付よりも未来に設定されたとき
		'-----------------------------------------
        If Format(CDate(imdatUriage.Value), "yyyy/MM/dd") > Format(Today, "yyyy/MM/dd") Then
            Ret = ZZ00_Com.com_showMessage("BY01E68", Me.hWnd, PushBtn)
            gInfo = ginfowk
            Me.Enabled = True
            imdatUriage.Focus()
            Exit Sub
        End If
		
		'***************<<↑↑　新規追加終了　2001/12/11　三戸　↑↑>>***************
		
		'--------------------------
		'売上日が管理年月より前のとき
		'--------------------------
		If gInfo.ctl_date <> vbNullString Then
            If CInt(Format6(imdatUriage.Text, "YYYYMM")) < CInt(gInfo.ctl_date) Then
                Ret = ZZ00_Com.com_showMessage("SH01E64", Me.hWnd, PushBtn)
                gInfo = ginfowk
                Me.Enabled = True
                imdatUriage.Focus()
                Exit Sub
            End If
		End If
		
		'******** << ↑↑EDIT-E N D KOSYOU_NO-251 2001/11/13 三戸 >> ************************
		
		'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
		'フレームNoが入力されていたら車両情報ＴＢＬチェック
		If Trim(imtxtFNoHead.Text) <> "" And Trim(imtxtFNoTail.Text) <> "" Then
			If SyaryoInf_Check(ByVal6(imtxtFNoHead.Text), ByVal6(imtxtFNoTail.Text)) = FAILURE Then
				DoEvents6()
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatBY01.SelectedTab = ssatBY01.TabPages(1)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				Exit Sub
			End If
		End If
		'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********
		
		'--------------
		'確認メッセージ
		'--------------
		Ret = ZZ00_Com.com_showMessage("BY01Q12", Me.hWnd, PushBtn)
		If PushBtn <> MsgBoxResult.Yes And PushBtn <> MsgBoxResult.Ok Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'-------------
		'お客=上様確認
		'-------------
		If gWK_CstCD = vbNullString Then
			Ret = ZZ00_Com.com_showMessage("BY01Q18", Me.hWnd, PushBtn)
			If PushBtn = MsgBoxResult.Cancel Or PushBtn = MsgBoxResult.No Then
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatBY01.SelectedTab = ssatBY01.TabPages(0)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				Exit Sub
			Else
				gWK_CstCD = cUESAMA
			End If
		End If
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）登録チェック(修理車)
		Ret = ZZ00_Com.com_setRgtArea(SysDB, cmbTrkNoTiku, Me.hWnd)
		If Ret = 1 Then
			gInfo = ginfowk
			Call ScreenErr()
			Me.Enabled = True
			Exit Sub
		ElseIf Ret = GRETVAL_CANCEL Then
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
            cmbTrkNoTiku.Focus()
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Sub
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'---------------------
		'上様×支払区分チェック
		'---------------------
		If gWK_CstCD = cUESAMA And optSiharai(1).Value = True Then
			Ret = ZZ00_Com.com_showMessage("BY01E56", Me.hWnd, PushBtn)
			gInfo = ginfowk
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(0)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Sub
		End If
		
		'------------
		'画面情報取得
		'------------
		Ret = ScreenGet()
		If Ret <> SUCCESS Then
			gInfo = ginfowk
			Me.Enabled = True
			Exit Sub
		End If
		
		'-------------------
		'トランザクション開始
		'-------------------
		SysDB.BeginTrans()
		
		'登録処理
		If gInfo.status = "" Then
			
			'------------
			'通番管理処理
			'------------
			Ret = TubanTBLProcess(sSyodanNo)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'-----------
			'商談TBL処理
			'-----------
			Ret = SyodanTBLProcess(cINSERT, sSyodanNo)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'商談明細TBL処理
			'---------------
			Ret = SyodanMeisaiTBLProcess(cINSERT, sSyodanNo)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'履歴関連TBL処理
			'---------------
			Ret = RirekiTBLProcess(cINSERT, sSyodanNo)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'-------------
			'金関連TBL処理
			'-------------
			Ret = MoneyTBLProcess(cINSERT, sSyodanNo)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'顧客関連TBL処理
			'---------------
			If gInfo.cst_cd <> cUESAMA Then
				Ret = CstTBLProcess()
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			
			'********************<<↓↓新規追加開始　2001/12/11　三戸↓↓>>********************
			'------------------------------------------------
			'車両情報TBL処理(ﾌﾚｰﾑﾅﾝﾊﾞｰが入力されているときのみ）
			'------------------------------------------------
			If Trim(gInfo.gds_frmhed) <> "" And Trim(gInfo.gds_frmno) <> "" Then
				Ret = GDSTBLProcess(sSyodanNo)
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			'********************<<↑↑新規追加終了　2001/12/11　三戸↑↑>>********************

			'********<< 2001/12/25 EDIT-START NAGAI 請求書無効処理の共通関数化 >>********
			'無効請求書の有無チェック（登録時の売上日）
			sUriage = Format6(gInfo.uriage_day, "YYYY/MM/DD")
			nRtn = ZZ00_Com.com_SeikyuCheck(SysDB, gInfo.cst_cd, CDate6(sUriage), Me.hWnd, SeikyuId)
			Select Case nRtn
				Case 2
					'ロックエラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
					
				Case 3
					'その他エラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
					
			End Select
			'********<< 2001/12/25 EDIT-E N D NAGAI 請求書無効処理の共通関数化 >>********

			'********************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>********************
			'----------------------------------------
			'売上管理TBL処理（上様以外の場合）
			'----------------------------------------
			If gWK_CstCD <> cUESAMA Then
				Ret = SELLMNGTBLProcess(sSyodanNo)
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			'********************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>********************

			'修正処理
		Else
			
			'-----------
			'商談TBL処理
			'-----------
			Ret = SyodanTBLProcess(cUPDATE, gInfo.syodan_no)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'商談明細TBL処理
			'---------------
			Ret = SyodanMeisaiTBLProcess(cUPDATE, gInfo.syodan_no)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'履歴関連TBL処理
			'---------------
			Ret = RirekiTBLProcess(cUPDATE, gInfo.syodan_no)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'-------------
			'金関連TBL処理
			'-------------
			Ret = MoneyTBLProcess(cUPDATE, gInfo.syodan_no)
			Select Case Ret
				Case cLOCK
					Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
				Case cNODATA
				Case cERROTHER
					Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
			End Select
			
			'---------------
			'顧客関連TBL処理
			'---------------
			If gInfo.cst_cd <> cUESAMA Then
				Ret = CstTBLProcess()
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			
			'********************<<↓↓新規追加開始　2001/12/11　三戸↓↓>>********************
			'------------------------------------------------
			'車両情報TBL処理(ﾌﾚｰﾑﾅﾝﾊﾞｰが入力されているときのみ）
			'------------------------------------------------
			If Trim(gInfo.gds_frmhed) <> "" And Trim(gInfo.gds_frmno) <> "" Then
				Ret = GDSTBLProcess(gInfo.syodan_no)
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			'********************<<↑↑新規追加終了　2001/12/11　三戸↑↑>>********************

			'********<< 2001/12/25 EDIT-START NAGAI 請求書無効処理の共通関数化 >>********
			'無効請求書の有無チェック（修正前の売上日）
			sUriage = Format6(ginfowk.uriage_day, "YYYY/MM/DD")
			nRtn = ZZ00_Com.com_SeikyuCheck(SysDB, ginfowk.cst_cd, CDate6(sUriage), Me.hWnd, SeikyuId, ginfowk.syodan_no)
			Select Case nRtn
				Case 2
					'ロックエラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
					
				Case 3
					'その他エラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
					
			End Select
			
			'無効請求書の有無チェック（修正後の売上日）
			sUriage = Format6(gInfo.uriage_day, "YYYY/MM/DD")
			nRtn = ZZ00_Com.com_SeikyuCheck(SysDB, gInfo.cst_cd, CDate6(sUriage), Me.hWnd, SeikyuId)
			Select Case nRtn
				Case 2
					'ロックエラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Me.Enabled = True
					Exit Sub
					
				Case 3
					'その他エラー
					'メッセージは呼び先で表示
					SysDB.RollbackTrans()
					gInfo = ginfowk
					Call ScreenErr()
					Me.Enabled = True
					Exit Sub
					
			End Select
			'********<< 2001/12/25 EDIT-E N D NAGAI 請求書無効処理の共通関数化 >>********

			'********************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>********************
			If gWK_CstCD <> cUESAMA Then
				Ret = SELLMNGTBLProcess(gInfo.syodan_no)
				Select Case Ret
					Case cLOCK
						Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Me.Enabled = True
						Exit Sub
					Case cNODATA
					Case cERROTHER
						Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
						SysDB.RollbackTrans()
						gInfo = ginfowk
						Call ScreenErr()
						Me.Enabled = True
						Exit Sub
				End Select
			End If
			'********************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>********************
			
		End If
		
		'-------------------
		'トランザクション終了
		'-------------------
		SysDB.CommitTrans()
		
		'--------
		'画面設定
		'--------
		
		'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		
		Call setBY01Title() 'frmBY01のタイトル設定
		
		'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********
		
		Ret = ZZ00_Com.com_showMessage("K000I31", Me.hWnd, PushBtn, "売上")
		If gInfo.cst_cd = cUESAMA Then
			lblCstName.Text = cUESAMA_NM
		End If
		
		If gInfo.status = "" Then
			gInfo.status = cSTATUS_URIAGE
			gInfo.syodan_no = sSyodanNo '取得商談番号を退避
			lblSyoudanNo.Caption = gInfo.syodan_no
			gInfo.cst_cd = gWK_CstCD
		End If
		btnDelUriage.Visible = True '
		btnDelUriage.Enabled = True
		
		'********************<<↓↓　新規追加開始 2001/11/19 三戸　↓↓>>********************
		
		With Me.grdMeisai 'グリッドのフォーカスをトップに設定
			.TopRow = 1
			.Row = 1
			.Col = 0
		End With
		
		'********************<<↑↑　新規追加終了 2001/11/19 三戸　↑↑>>********************
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
        Unload6(frmBY04)
		
        ' $TODO: CELL->TEXTMATRIX: gGrdOldVal: ' gGrdOldVal = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1)
        gGrdOldVal = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1)

		'********************<<↓↓修正開始　2001/12/25　三戸↓↓>>********************
		Call ZZ00_Com.com_initSSCommand(btnUriageTouroku, 216, "売上修正を登録します。")
		Call ZZ00_Com.com_initSSCommand(btnClear, 3011, "新規登録画面を表示します。")
		'********************<<↑↑修正終了　2001/12/25　三戸↑↑>>********************
		
		DoEvents6()
		Me.Enabled = True
		gPrevFrmID = ""

        ' MODIFIED esaki
        ssatBY01.SelectedTab = ssatBY01.TabPages(0)

		Call RedrawWindow(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   売上登録時のチェックを行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Function InputCheck() As Object
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'メッセージ押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		'担当者名
		If drpTantou.Text = vbNullString Then
			Ret = ZZ00_Com.com_showMessage("BY01E66", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
            drpTantou.Focus()
			Exit Function
		End If
		
		'支払方法
		If optSiharai(0).Value = False And optSiharai(1).Value = False Then
			Ret = ZZ00_Com.com_showMessage("BY01E55", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'********************<<↓↓ EDIT-START 2001/11/15 三戸 ↓↓ >>********************
			optSiharai(0).SetFocus()
			optSiharai(0).Value = False
			'********************<<↑↑ EDIT-E N D 2001/11/15 三戸 ↑↑ >>********************
			Exit Function
		End If
		
		'商品機種
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbKisyu.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E01", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbKisyu.Focus()
			Exit Function
		End If
		
		'商品タイプ
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbType.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E02", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbType.Focus()
			Exit Function
		End If
		
		'商品カラー
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbColor.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E03", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbColor.Focus()
			Exit Function
		End If
		
		'年式
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbNensiki.Text)) > 8 Then
			Ret = ZZ00_Com.com_showMessage("BY01E04", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbNensiki.Focus()
			Exit Function
		End If
		
		'修理内容
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbSyriNaiyo.Text)) > 80 Then
			Ret = ZZ00_Com.com_showMessage("BY01E06", Me.hWnd, PushBtn)
			InputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbSyriNaiyo.Focus()
			Exit Function
		End If
		
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(Trim(cmbTrkNoTiku.Text)) > 16 Then
			Call ZZ00_Com.com_showMessage("K000E43", Me.hWnd, PushBtn) '----- メッセージ出力
			InputCheck = FAILURE
			Me.Enabled = True
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
            cmbTrkNoTiku.Focus()    '----- フォーカスセット
			Exit Function '----- 処理終了
		End If
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'********************<<↓↓ 新規追加 2001/11/16 三戸 ↓↓>>********************
		
		'初年度登録年月が入っているとき、車検期限、次回点検がそれ以前だったらエラー
        If Not imdatSyonendo.Value Is Nothing Then
            If IsDate6(imdatSyaken.Value) = True Then '車検期限が入力されているとき
                If CInt(Format6(imdatSyaken.Value, "YYYYMMDD")) < CInt(Format6(imdatSyonendo.Value, "YYYYMMDD")) Then
                    Ret = ZZ00_Com.com_showMessage("K000Q36", Me.hWnd, PushBtn, "車検期限")

                    If PushBtn <> MsgBoxResult.Ok Then
                        InputCheck = FAILURE
                        Me.Enabled = True
                        '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatBY01.SelectedTab = ssatBY01.TabPages(1)
                        '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatSyaken.Focus()
                        Exit Function
                    End If

                End If
            End If

            If IsDate6(imdatJkTenken.Value) = True Then '車検期限が入力されているとき
                If CInt(Format6(imdatJkTenken.Value, "YYYYMMDD")) < CInt(Format6(imdatSyonendo.Value, "YYYYMMDD")) Then
                    Ret = ZZ00_Com.com_showMessage("K000Q36", Me.hWnd, PushBtn, "次回点検")

                    If PushBtn <> MsgBoxResult.Ok Then
                        InputCheck = FAILURE
                        Me.Enabled = True
                        '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatBY01.SelectedTab = ssatBY01.TabPages(1)
                        '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatJkTenken.Focus()
                        Exit Function
                    End If

                End If
            End If
        End If
		
		'********************<<↑↑ 新規追加 2001/11/16 三戸 ↑↑>>********************
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   売上パターン登録時のチェックを行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Function PtnInputCheck() As Object
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'メッセージ押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		'商品機種
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbKisyu.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E01", Me.hWnd, PushBtn)
			PtnInputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbKisyu.Focus()
			Exit Function
		End If
		
		'商品タイプ
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbType.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E02", Me.hWnd, PushBtn)
			PtnInputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbType.Focus()
			Exit Function
		End If
		
		'商品カラー
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbColor.Text)) > 30 Then
			Ret = ZZ00_Com.com_showMessage("BY01E03", Me.hWnd, PushBtn)
			PtnInputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbColor.Focus()
			Exit Function
		End If
		
		'年式
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbNensiki.Text)) > 8 Then
			Ret = ZZ00_Com.com_showMessage("BY01E04", Me.hWnd, PushBtn)
			PtnInputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbNensiki.Focus()
			Exit Function
		End If
		
		'修理内容
		' MODIFIED tada
		If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(CStr(cmbSyriNaiyo.Text)) > 80 Then
			Ret = ZZ00_Com.com_showMessage("BY01E06", Me.hWnd, PushBtn)
			PtnInputCheck = FAILURE
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatBY01.SelectedTab = ssatBY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cmbSyriNaiyo.Focus()
			Exit Function
		End If
		
	End Function

	'--------------------------------------
	'概要
	'   売上削除処理を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25      新規作成
	'   2005/01/04      修正 FUJISAKU HITOS Ver4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub btnDelUriage_Click() Handles btnDelUriage.Click
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'ぼたん
		Dim nPushBtn As Short
		Dim nRtn As Short
		Dim sUriage As String = ""
		Dim SeikyuId As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'--------------
		'確認メッセージ
		'--------------
		Ret = ZZ00_Com.com_showMessage("BY01Q15", Me.hWnd, PushBtn)
		If PushBtn = MsgBoxResult.Cancel Or PushBtn = MsgBoxResult.No Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'-------------------
		'トランザクション開始
		'-------------------
		SysDB.BeginTrans()
		
		'-----------
		'商談TBL処理
		'-----------
		Ret = SyodanTBLProcess(cDELETE, gInfo.syodan_no)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		
		'---------------
		'商談明細TBL処理
		'---------------
		Ret = SyodanMeisaiTBLProcess(cDELETE, gInfo.syodan_no)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		
		'---------------
		'履歴関連TBL処理
		'---------------
		Ret = RirekiTBLProcess(cDELETE, gInfo.syodan_no)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		
		'-------------
		'金関連TBL処理
		'-------------
		Ret = MoneyTBLProcess(cDELETE, gInfo.syodan_no)
		Select Case Ret
			Case cLOCK
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		
		'---------------
		'顧客関連TBL処理
		'---------------
		Ret = CstTBLProcess()
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnUriageTouroku")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select

		'********<< 2001/12/25 EDIT-START NAGAI 請求書無効処理の共通関数化 >>********
		
		'無効請求書の有無チェック（削除時の売上日）
		sUriage = Format6(gInfo.uriage_day, "YYYY/MM/DD")
		nRtn = ZZ00_Com.com_SeikyuCheck(SysDB, gInfo.cst_cd, CDate6(sUriage), Me.hWnd, SeikyuId, gInfo.syodan_no)
		Select Case nRtn
			Case 2
				'ロックエラー
				'メッセージは呼び先で表示
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
				
			Case 3
				'その他エラー
				'メッセージは呼び先で表示
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
				
		End Select
		'********<< 2001/12/25 EDIT-E N D NAGAI 請求書無効処理の共通関数化 >>********

		'********************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>********************
		'---------------
		'売上管理TBL削除処理
		'---------------
		Ret = DelSELLMNGTBL(gInfo.syodan_no)
		Select Case Ret
			Case cLOCK
				Ret = ZZ00_Com.com_showMessage("K000E28", Me.hWnd, PushBtn)
				SysDB.RollbackTrans()
				Me.Enabled = True
				Exit Sub
			Case cNODATA
			Case cERROTHER
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnDelUriage")
				SysDB.RollbackTrans()
				Call ScreenErr()
				Me.Enabled = True
				Exit Sub
		End Select
		'********************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>********************
		
		'-------------------
		'トランザクション終了
		'-------------------
		SysDB.CommitTrans()
		
		'--------
		'画面表示
		'--------
		Call ScreenInit()
		
		'********<< 2005/01/04 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		Call setBY01Title() 'frmBY01のタイトル設定
		'********<< 2005/01/04 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********
		
		'-------------
		'退避情報初期化
		'-------------
		Call InitInfo()
		
        Ret = ZZ00_Com.com_showMessage("K000I32", Me.hWnd, PushBtn, "売上")
		
		DoEvents6()
		Me.Enabled = True
		impstPostNo.Enabled = True '----- 郵便番号の活性化
		impstPostNo.Refresh() '----- 郵便番号の再描画
		impstPostNo.Enabled = False '----- 郵便番号の非活性
		
        ' MODIFIED yukuta
        ssatBY01.SelectedTab = ssatBY01.TabPages(0)

        imdatUriage.Focus()
		gPrevFrmID = ""
		
    End Sub

	'--------------------------------------
	'概要
	'   メニューに戻るボタン押下
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub btnMenuBack_Click() Handles btnMenuBack.Click
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'メッセージ押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = True '自画面抑止
		
		Ret = HenkouCheck()
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メニュー")
			If PushBtn <> MsgBoxResult.Ok Then
				'            optSiharai(0).SetFocus
				Me.Enabled = True
				Exit Sub
			End If
		End If
		
		'-------------
		'パラメータ書込
		'-------------
		Ret = ZZ00_Com.com_SetARGV(cSET_ARGV, "MN02", WorkDB, gParam.reg)
		If Ret <> SUCCESS Then
			Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn)
			Me.Enabled = True
			Exit Sub
		End If
		
		Unload6(Me)
	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時に終了処理を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short 'メッセージ押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		'********<< 2001/12/18 EDIT-START NAGAI ホイールマウスの解除は最後 >>********
		'' '    'ホイールマウスの動き監視終了
		'' '    Call W32_StopHook   'メッセージフックを終了する
		'********<< 2001/12/18 EDIT-E N D NAGAI ホイールマウスの解除は最後 >>********
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'------------
			'変更チェック
			'------------
			Ret = HenkouCheck()
			If Ret <> SUCCESS Then
				Ret = ZZ00_Com.com_showMessage("K000Q25", Me.hWnd, PushBtn, "メニュー")
				If PushBtn <> MsgBoxResult.Ok Then
					Cancel = CShort(True)
					Exit Sub
				End If
			End If
			
			'-------------
			'パラメータ書込
			'-------------
			Ret = ZZ00_Com.com_SetARGV(cSET_ARGV, "MN02", WorkDB, gParam.reg)
			If Ret <> SUCCESS Then
				Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn)
				Exit Sub
			End If
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   画面の入力情報が変更されているかどうかチェックを行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   0:変更無
	'   1:変更有
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Function HenkouCheck() As Short
		
		Dim i As Integer '作業用
		Dim sWkStr As Object = Nothing '作業用
		
		On Error Resume Next
		Err.Clear()
		
		'お客様名
		If gInfo.cst_cd <> gWK_CstCD Then
			Return FAILURE
		End If
		
		'商談番号
		If lblSyoudanNo.Caption <> gInfo.syodan_no Then
			Return FAILURE
		End If
		
		'支払区分現金
		If optSiharai(0).Value <> gInfo.siharai_genkin Then
			Return FAILURE
		End If
		
		'支払区分売掛
		If optSiharai(1).Value <> gInfo.siharai_urikake Then
			Return FAILURE
		End If
		
		'売上日
        If imdatUriage.Value Is Nothing Then
            Return FAILURE
        ElseIf Format6(imdatUriage.Value, "YYYY/MM/DD") <> Format6(gInfo.uriage_day, "YYYY/MM/DD") Then
            Return FAILURE
        End If
		
		'担当者
        If drpTantou.SelectedIndex < 0 Then
            If gInfo.pic_cd <> "" Then
                Return FAILURE
            End If
        Else
            If CStr(drpTantou.Tag(drpTantou.SelectedIndex)) <> gInfo.pic_cd Then
                Return FAILURE
            End If
        End If
		
		'商品区分コード
        If drpSyohin.SelectedIndex <= 0 Then
            If gInfo.gds_kbn <> vbNullString Then
                Return FAILURE
            End If
        Else
            If CStr(drpSyohin.Tag(drpSyohin.SelectedIndex)) <> gInfo.gds_kbn Then
                Return FAILURE
            End If
        End If
		
		'メーカー
        If drpMaker.SelectedIndex <= 0 Then
            If gInfo.gds_maker_cd <> vbNullString Then
                Return FAILURE
            End If
        Else
            If CStr(drpMaker.Tag(drpMaker.SelectedIndex)) <> gInfo.gds_maker_cd Then
                Return FAILURE
            End If
        End If
		
		'機種
		If cmbKisyu.Text <> gInfo.gds_model Then
			Return FAILURE
		End If
		
		'タイプ
		If cmbType.Text <> gInfo.gds_type Then
			Return FAILURE
		End If
		
		'カラー
		If cmbColor.Text <> gInfo.gds_clr Then
			Return FAILURE
		End If
		
		'年式
		If cmbNensiki.Text <> gInfo.gds_year Then
			Return FAILURE
		End If
		
		'排気量
        If imnumHaiki.Text <> gInfo.gds_ted Then
            Return FAILURE
        End If
		
		'走行距離
        If imnumSkKyori.Text <> gInfo.gds_milarge Then
            Return FAILURE
        End If
		
		'フレームナンバーH
		If imtxtFNoHead.Text <> gInfo.gds_frmhed Then
			Return FAILURE
		End If
		
		'フレームナンバー
		If imtxtFNoTail.Text <> gInfo.gds_frmno Then
			Return FAILURE
		End If
		
		'登録番号地区
		If cmbTrkNoTiku.Text <> gInfo.gds_rgtarea Then
			Return FAILURE
		End If
		
		'登録番号かな
		If imtxtTrkNoKana.Text <> gInfo.gds_rgtkana Then
			Return FAILURE
		End If
		
		'登録番号ナンバー
		If imtxtTrkNoNum.Text <> gInfo.gds_rgtno Then
			Return FAILURE
		End If
		
		'修理区分
        If drpSyriKbn.SelectedIndex <= 0 Then
            If gInfo.syuri_kbn_cd <> vbNullString Then
                Return FAILURE
            End If
        Else
            If CStr(drpSyriKbn.Tag(drpSyriKbn.SelectedIndex)) <> gInfo.syuri_kbn_cd Then
                Return FAILURE
            End If
        End If
		
		'修理内容
		If cmbSyriNaiyo.Text <> gInfo.syuri_naiyou Then
			Return FAILURE
		End If
		
		'初年度登録
        If imdatSyonendo.Value Is Nothing Then
            sWkStr = vbNullString
        Else
            sWkStr = Format6(imdatSyonendo.Value, "YYYYMMDD")
        End If
		If sWkStr <> Format6(gInfo.gds_rgtfstdate, "YYYYMMDD") Then
			Return FAILURE
		End If
		
		'車検期限
        If imdatSyaken.Value Is Nothing Then
            sWkStr = vbNullString
        Else
            sWkStr = Format6(imdatSyaken.Value, "YYYY/MM/DD")
        End If
		If sWkStr <> gInfo.gds_motlmt Then
			Return FAILURE
		End If
		
		'次回点検
        If imdatJkTenken.Value Is Nothing Then
            sWkStr = vbNullString
        Else
            sWkStr = Format6(imdatJkTenken.Value, "YYYY/MM/DD")
        End If
		If sWkStr <> gInfo.gds_chkdate Then
			Return FAILURE
		End If
		
		'ご請求額
		'***************<<↓↓故障修正開始　2002/01/28　三戸↓↓>>***************
		
		If ChangeNumber(ByVal6(imnumMoneyTotal.Value)) <> ChangeNumber(gInfo.mny_total) Then '空文字のときは０に変換して比較
			Return FAILURE
		End If
		'***************<<↑↑故障修正終了　2002/01/28　三戸↑↑>>***************
		
		'調整額
		If ChangeNumber(ByVal6(imnumMoney07.Value)) <> gInfo.mny_A_tyousei Then
			Return FAILURE
		End If
		
		'メモ
		If imtxtMemo.Text <> gInfo.memo Then
			Return FAILURE
		End If
		
		'明細部
		With grdMeisai
            ' $TODO: CELL->TEXTMATRIX: gGrdOldVal: ' If gGrdOldVal <> .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1) Then
            If gGrdOldVal <> .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1) Then
                Return FAILURE
            End If
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   再計算を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Sub btnReCalc_Click(ByRef Index As Short)
		
		Dim Ret As Short '戻り値
		Dim lCount As Integer '
		Dim curCalcSum As Decimal
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		Dim CalcType As frmBY01.enmCalcType '計算タイプ
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '自画面抑止
		
		'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		'明細部の再計算(税抜き金額、消費税、小計)
		Call Sub_ReCalc_Grid()
		'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		'----------------
		'明細内容チェック
		'----------------
		Ret = chkMeisai()
		If Ret <> SUCCESS Then
			'**********<<↓↓新規追加　2001/12/07　三戸↓↓>>**********
            Call grdMeisai_RowColChange()
			'**********<<↑↑新規追加　2001/12/07　三戸↑↑>>**********
			Me.Enabled = True
			Exit Sub
		End If
		
		'------
		'再計算
		'------
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		'計算タイプ判定
		Select Case Index
			Case 1 '***** 合計計算ボタンの場合
				CalcType = enmCalcType.enmCalcType_GOUKEI '----- 合計計算
			Case 2 '***** 調整額計算ボタンの場合
				CalcType = enmCalcType.enmCalcType_CHOSEI '----- 調整額計算
		End Select
		Ret = Calculation(CalcType)
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		If Ret <> SUCCESS Then
			Me.Enabled = True
			Exit Sub
		End If
		
		'-------------------
		'再計算直後の値を退避
		'-------------------
		With grdMeisai
            ' $TODO: CELL->TEXTMATRIX: MeisaiAtRecalc = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            MeisaiAtRecalc = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
		End With
		
		With gMoneyInfo
            .mny_total = imnumMoneyTotal.Text '----- ご請求金額
			.mny_buhin = ChangeNumber(ByVal6(imnumMoney01.Value)) '----- 部品代
			.mny_youhin = ChangeNumber(ByVal6(imnumMoney02.Value)) '----- 用品代
			.mny_yusi = ChangeNumber(ByVal6(imnumMoney03.Value)) '----- 油脂代
			.mny_koutin = ChangeNumber(ByVal6(imnumMoney04.Value)) '----- 工賃
			.mny_A_buyouhin = ChangeNumber(ByVal6(imnumMoney05.Value)) '----- 部用品合計（課税）
			.mny_A_touroku = ChangeNumber(ByVal6(imnumMoney06.Value)) '----- 登録諸費用（課税）
            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .mny_A_tyousei = ChangeNumber(ByVal6(imnumChousei.Value)) '----- 調整額(税込)
			'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			.mny_B_buyouhin = ChangeNumber(ByVal6(imnumMoney08.Value)) '----- 部用品合計（非課税）
			.mny_B_touroku = ChangeNumber(ByVal6(imnumMoney09.Value)) '----- 登録諸費用（非課税）
			.mny_kazei_sum = ChangeNumber(ByVal6(imnumMoney10.Value)) '----- 課税対象合計
			.mny_hikazei_sum = ChangeNumber(ByVal6(imnumMoney11.Value)) '----- 非課税対象合計
			.mny_syouhi_zei = ChangeNumber(ByVal6(imnumMoney12.Value)) '----- 消費税
			'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			.mny_NTaxBuhin = ChangeNumber(ByVal6(imnumNotTaxMoney01.Value)) '----- 部品代(税抜)
			.mny_NTaxYouhin = ChangeNumber(ByVal6(imnumNotTaxMoney02.Value)) '----- 用品代(税抜)
			.mny_NTaxYusi = ChangeNumber(ByVal6(imnumNotTaxMoney03.Value)) '----- 油脂代(税抜)
			.mny_NTaxKoutin = ChangeNumber(ByVal6(imnumNotTaxMoney04.Value)) '----- 工賃(税抜)
			.mny_NTaxA_buyouhin = ChangeNumber(ByVal6(imnumNotTaxMoney05.Value)) '----- 部用品合計(課税)(税抜)
			.mny_NTaxA_touroku = ChangeNumber(ByVal6(imnumNotTaxMoney06.Value)) '----- 登録諸費用(課税)(税抜)
			.mny_NTaxA_tyousei = ChangeNumber(ByVal6(imnumNotTaxChousei.Value)) '----- 調整額(税抜)
			.mny_NTaxKazei_sum = ChangeNumber(ByVal6(imnumNotTaxKazeiSum.Value)) '----- 課税対象合計(税抜)
			
			.mny_TaxTaxAmt = m_curTaxTaxAmt '消費税(課税対象合計)
			.mny_TaxParts = m_curTaxParts '消費税(部品代)
			.mny_TaxItem = m_curTaxItem '消費税(用品代)
			.mny_TaxOil = m_curTaxOil '消費税(油脂代)
			.mny_TaxLcharge = m_curTaxLcharge '消費税(工賃計)
			.mny_TaxPartsItem = m_curTaxPartsItem '消費税(部用品合計)
			.mny_TaxGdsExpstx = m_curTaxGdsExpstx '消費税(登録諸費用)
			.mny_TaxRprDsct = m_curTaxRprDsct '消費税(調整額)
			'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			
            ' $TODO: CELL->TEXTMATRIX: .mny_meisai = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) '----- 明細グリッド
            .mny_meisai = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpText, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) '----- 明細グリッド
		End With

		DoEvents6()
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'  修理明細内容のチェックを行う
	'担当者
	'   河野　慎司
	'パラメータ
	'   戻り値          , O , 処理結果（enumChkRslt:OK,Chkerr,NG)
	'履歴
	'   2001/10/25     新規作成
	'--------------------------------------
	Private Function chkMeisai() As Short
		
		Dim Ret As Short '戻り値
		Dim BtnRet As Short '押下ボタン
		Dim i As Short 'カウンタ
		Dim sNaiyou As String = "" '整備内容
		Dim sBuhinno As String = "" '部品番号
		Dim sBunrui As String = "" '分類
		Dim sSagyou As String = "" '作業区分
		Dim sTanka As String = "" '単価
		Dim sCount As String = "" '数量
		Dim sKousu As String = "" '工数
		Dim sKoutin As String = "" '工賃
		Dim iKazei As Short '課税/非課税
		Dim iRecCnt As Short 'データが入力されているレコードの数
		
		On Error Resume Next
		Err.Clear()
		
		iRecCnt = 0
		
		With grdMeisai
			
			For i = .FixedRows To .Rows - 1
				sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
				sBuhinno = .TextMatrix(i, cBUHIN_NO)
				sBunrui = .TextMatrix(i, cBUNRUI)
				sSagyou = .TextMatrix(i, cSAGYOU)
				sTanka = .TextMatrix(i, cTANKA)
				sCount = .TextMatrix(i, cCOUNT)
				sKousu = .TextMatrix(i, cKOUSU)
				sKoutin = .TextMatrix(i, cKOUTIN)
				iKazei = .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI)

				'1行のどこかに入力があること
				If sNaiyou <> vbNullString Or sBuhinno <> vbNullString Or sBunrui <> vbNullString Or sSagyou <> vbNullString Or sTanka <> vbNullString Or sCount <> vbNullString Or sKousu <> vbNullString Or sKoutin <> vbNullString Or iKazei = -1 Then
					
					'レコード数をインクリメント
					iRecCnt += 1
					
					'--------
					'整備内容
					'--------
					If sNaiyou = vbNullString Then
						Ret = ZZ00_Com.com_showMessage("BY01E33", Me.hWnd, BtnRet)
						.TopRow = i
						.Row = i
						.Col = cSEIBI_NAIYOU
						.ShowCell(i, cSEIBI_NAIYOU)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatBY01.SelectedTab = ssatBY01.TabPages(2)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
						.SetFocus()
						Return FAILURE
					End If
					
					'----
					'分類
					'----
					If sBunrui = vbNullString Then
						Ret = ZZ00_Com.com_showMessage("BY01E34", Me.hWnd, BtnRet)
						.TopRow = i
						.Row = i
						.Col = cBUNRUI
						.ShowCell(i, cBUNRUI)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatBY01.SelectedTab = ssatBY01.TabPages(2)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
						.SetFocus()
						Return FAILURE
					End If
					
					'-------------------
					'分類=部品/用品/油脂
					'-------------------
					If sBunrui = cBUNRUI_BUHIN Or sBunrui = cBUNRUI_YOUHIN Or sBunrui = cBUNRUI_YUSI Then
						'----
						'単価
						'----
						If sTanka = vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E36", Me.hWnd, BtnRet)
							.TopRow = i
                            .Row = i
                            ' 2015/12/08 START
                            .Col = cNTAX_TANKA
                            ' 2015/12/08 END
                            .ShowCell(i, cTANKA)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						'----
						'数量
						'----
						If sCount = vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E37", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cCOUNT
							.ShowCell(i, cCOUNT)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
					End If
					
					'----------
					'単価×数量
					'----------
					If IsNull6(.TextMatrix(i, cTANKA)) = True And IsNull6(.TextMatrix(i, cCOUNT)) = True Then
						If Len6(Format6(CInt(sTanka) * CInt(sCount), 0)) >= 9 Then
							Ret = ZZ00_Com.com_showMessage("BY01E38", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = sCount
							.ShowCell(i, cCOUNT)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
					End If
					
					'---------
					'分類=工賃
					'---------
					'************************ << ↓↓EDIT-START 2001/11/14 三戸 >> ************************
					
					If sBunrui = CStr(cBUNRUI_KOUTIN) Then
						
						'単価が入力されている場合
						If sTanka <> vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E58", Me.hWnd, BtnRet)
							.TopRow = i
                            .Row = i
                            ' 2015/12/08 START
                            .Col = cNTAX_TANKA
                            ' 2015/12/08 END
                            .ShowCell(i, cTANKA)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						'数量が入力されている場合
						If sCount <> vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E59", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cCOUNT
							.ShowCell(i, cCOUNT)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						'工賃が未入力の場合
						If sKoutin = vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E39", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cKOUTIN
							.ShowCell(i, cKOUTIN)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
					End If

					'----------------
					'分類=登録A/登録B
					'----------------
					If (sBunrui = CStr(cBUNRUI_SYOHIYOU_A) Or sBunrui = CStr(cBUNRUI_SYOHIYOU_B)) Then
						
						'単価未入力時
						If sTanka = vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E40", Me.hWnd, BtnRet)
							.TopRow = i
                            .Row = i
                            '2015/12/08 START
                            .Col = cNTAX_TANKA
                            '2015/12/08 END
                            .ShowCell(i, cTANKA)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						'数量未入力時
						If sCount = vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E37", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cCOUNT
							.ShowCell(i, cCOUNT)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
							'数量が1以外のとき
						ElseIf sCount <> 1 Then
							Ret = ZZ00_Com.com_showMessage("BY01E60", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cCOUNT
							.ShowCell(i, cCOUNT)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						'工数が入力されている場合
						If sKousu <> vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E61", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cKOUSU
							.ShowCell(i, cKOUSU)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						'工賃が入力されている場合
						If sKoutin <> vbNullString Then
							Ret = ZZ00_Com.com_showMessage("BY01E62", Me.hWnd, BtnRet)
							.TopRow = i
							.Row = i
							.Col = cKOUTIN
							.ShowCell(i, cKOUTIN)
							Me.Enabled = True
							'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
							' MODIFIED esaki
							ssatBY01.SelectedTab = ssatBY01.TabPages(2)
							'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
							.SetFocus()
							Return FAILURE
						End If
						
						Select Case sBunrui
								'非課税がチェックされている場合(登録Ａ)
							Case CStr(cBUNRUI_SYOHIYOU_A)
								If .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI) = True Then
									Ret = ZZ00_Com.com_showMessage("BY01E63", Me.hWnd, BtnRet)
									.TopRow = i
									.Row = i
									.Col = cKAZEI
									.ShowCell(i, cKAZEI)
									Me.Enabled = True
									'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
									' MODIFIED esaki
									ssatBY01.SelectedTab = ssatBY01.TabPages(2)
									'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
									.SetFocus()
									Return FAILURE
								End If
							Case CStr(cBUNRUI_SYOHIYOU_B)
								'非課税がチェックされていない場合(登録Ｂ)
								If .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI) = False Then
									Ret = ZZ00_Com.com_showMessage("BY01E65", Me.hWnd, BtnRet)
									.TopRow = i
									.Row = i
									.Col = cKAZEI
									.ShowCell(i, cKAZEI)
									Me.Enabled = True
									'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
									' MODIFIED esaki
									ssatBY01.SelectedTab = ssatBY01.TabPages(2)
									'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
									.SetFocus()
									Return FAILURE
								End If
						End Select
					End If
				End If
			Next
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'   各合計金額の算出を行う
	'担当者
	'   河野　慎司
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/25     新規作成
	'   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	Private Function Calculation(ByRef CalcType As frmBY01.enmCalcType) As Short
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		
		Dim sBunrui As String = "" '分類
		Dim crTanka As Decimal '単価
		Dim crCount As Decimal '数量
		Dim crKousu As Decimal '工数
		Dim crKoutin As Decimal '工賃
		Dim bKazei As Boolean '課税/非課税
		Dim Kingaku As Decimal '単価×数量
		Dim SumBuhin As Decimal '部品合計
		Dim SumYouhin As Decimal '用品合計
		Dim SumYusi As Decimal '油脂合計
		Dim SumKoutin As Decimal '工賃合計
		Dim SumSyohiyou_K As Decimal '登録諸費用計（課税）
		Dim SumSyohiyou_H As Decimal '登録諸費用計（非課税）
		Dim SumBuyouhin_K As Decimal '部用品合計(課税)
		Dim SumBuyouhin_H As Decimal '部用品合計(非課税)
		Dim SumTax_K As Decimal '課税対象合計
        Dim SumTax_H As Decimal '非課税対象合計
        '******< 2023/09/11 kawachi-S (インボイス対応) >******
        Dim SumTaxFreeExcept As Decimal '非課税対象合計を除外した支払合計
        '******< 2023/09/11 kawachi-E (インボイス対応) >******
		Dim SeikyuGaku As Decimal 'ご請求金額
		Dim tax As Decimal '消費税額
        Dim TyouseiGaku As Decimal '調整額
        Dim TyouseiGaku_Zei As Decimal '調整額(消費税)
		Dim Minus As Decimal '引き算値
		Dim TaxationTotalValue As Decimal '調整額以外の課税対象合計
		Dim NonTaxationTotalValue As Decimal
		Dim SyouhiZei As Decimal '消費税率
		Dim PushBtn As Short '押下ボタン
		Dim i As Short 'カウンタ
		Dim Ret As Short 'もどりち
		
		'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		Dim curNTax_Tanka As Decimal '単価(税抜)
		Dim curNTax_Koutin As Decimal '工賃(税抜)
		Dim curNTax_Kingaku As Decimal '単価×数量(税抜)
		Dim SumNTax_Buhin As Decimal '部品合計(税抜)
		Dim SumNTax_Youhin As Decimal '用品合計(税抜)
		Dim SumNTax_Yusi As Decimal '油脂合計(税抜)
		Dim SumNTax_Koutin As Decimal '工賃合計(税抜)
		Dim SumNTax_Syohiyou_K As Decimal '登録諸費用計（課税）(税抜)
		Dim SumNTax_Buyouhin_K As Decimal '部用品合計(課税)(税抜)
		Dim SumNTax_Tax_K As Decimal '課税対象合計(税抜)
		Dim curNTax_Tyousei As Decimal '調整額(税抜)
		
		'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		On Error Resume Next
		Err.Clear()
		
		'------
		'初期化
		'------
		SumBuhin = 0
		SumYouhin = 0
		SumYusi = 0
		SumKoutin = 0
		SumSyohiyou_K = 0
		SumSyohiyou_H = 0
		SumBuyouhin_K = 0
		SumBuyouhin_H = 0
		SumTax_K = 0
		SumTax_H = 0
		SeikyuGaku = 0
		tax = 0
		TyouseiGaku = 0
		Kingaku = 0
		'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		curNTax_Tanka = 0 '単価(税抜)
		curNTax_Koutin = 0 '工賃(税抜)
		curNTax_Kingaku = 0 '単価×数量(税抜)
		SumNTax_Buhin = 0 '部品合計(税抜)
		SumNTax_Youhin = 0 '用品合計(税抜)
		SumNTax_Yusi = 0 '油脂合計(税抜)
		SumNTax_Koutin = 0 '工賃合計(税抜)
		SumNTax_Syohiyou_K = 0 '登録諸費用計（課税）(税抜)
		SumNTax_Buyouhin_K = 0 '部用品合計(課税)(税抜)
		SumNTax_Tax_K = 0 '課税対象合計(税抜)
		curNTax_Tyousei = 0 '調整額(税抜)
		
		'------------
		'サマリー計算
		'------------
		With grdMeisai
			
			For i = .FixedRows To .Rows - 1
				'明細情報の取得
				sBunrui = ChangeNumber(ByVal6(.TextMatrix(i, cBUNRUI))) '分類
				crTanka = CDec(ChangeNumber(ByVal6(.TextMatrix(i, cTANKA)))) '単価(税込)
				curNTax_Tanka = CDec(ChangeNumber(ByVal6(.TextMatrix(i, cNTAX_TANKA)))) '単価(税抜)
				crCount = ChangeNumber(ByVal6(.TextMatrix(i, cCOUNT))) '数量
				crKousu = ChangeNumber(ByVal6(.TextMatrix(i, cKOUSU))) '工数
				crKoutin = CDec(ChangeNumber(ByVal6(.TextMatrix(i, cKOUTIN)))) '工賃(税込)
				curNTax_Koutin = CDec(ChangeNumber(ByVal6(.TextMatrix(i, cNTAX_KOUTIN)))) '工賃(税抜)
				bKazei = .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI) '非課税
				Kingaku = Fix(CDec(ChangeNumber(ByVal6(.TextMatrix(i, cTANKA))) * ChangeNumber(ByVal6(.TextMatrix(i, cCOUNT))))) '単価×数量(税込)※小数点切捨て
				curNTax_Kingaku = Fix(CDec(ChangeNumber(ByVal6(.TextMatrix(i, cNTAX_TANKA))) * ChangeNumber(ByVal6(.TextMatrix(i, cCOUNT))))) '単価×数量(税抜)※小数点切捨て
				
				'-------------
				'分類により分岐
				'-------------
				Select Case sBunrui
						'部品/用品/油脂/工賃の場合
					Case cBUNRUI_BUHIN, cBUNRUI_YOUHIN, cBUNRUI_YUSI, cBUNRUI_KOUTIN
						
						'選択された｢分類｣によって合計額を振り分ける
						If sBunrui = cBUNRUI_BUHIN Then
							'部品の場合
							SumBuhin += Kingaku '部品合計(税込)足し込み
							SumNTax_Buhin += curNTax_Kingaku '部品合計(税抜)足し込み
							
							'部品代合計が1億(9桁)以上ある場合はメッセージを出力する。
							If Len6(CStr(SumBuhin)) > 8 Then
								Unload6(WaitForm)
								Call ZZ00_Com.com_showMessage("SY01E38", Me.hWnd, PushBtn)
								Return FAILURE
							End If
						ElseIf sBunrui = cBUNRUI_YOUHIN Then
							'用品の場合
							SumYouhin += Kingaku '用品合計(税込)足し込み
							SumNTax_Youhin += curNTax_Kingaku '用品合計(税抜)足し込み
						ElseIf sBunrui = cBUNRUI_YUSI Then
							'油脂の場合
							SumYusi += Kingaku '油脂合計(税込)足し込み
							SumNTax_Yusi += curNTax_Kingaku '油脂合計(税抜)足し込み
						ElseIf sBunrui = cBUNRUI_KOUTIN Then
							'工賃の場合
							Kingaku = 0 '単価×数量(税込)クリア
							curNTax_Kingaku = 0 '単価×数量(税抜)クリア
						End If
						
						SumKoutin += crKoutin '工賃合計(税込)足し込み
						SumNTax_Koutin += curNTax_Koutin '工賃合計(税抜)足し込み
						
						'課税/非課税の判断
						If bKazei = True Then
							'非課税の場合
							SumBuyouhin_H = SumBuyouhin_H + Kingaku + crKoutin '部用品合計(非課税)足し込み
						Else
							'課税の場合
							SumBuyouhin_K = SumBuyouhin_K + Kingaku + crKoutin '部用品合計(課税)(税込)足し込み
							SumNTax_Buyouhin_K = SumNTax_Buyouhin_K + curNTax_Kingaku + curNTax_Koutin '部用品合計(課税)(税抜)足し込み
						End If
						
						'登録諸費用Aの場合
					Case cBUNRUI_SYOHIYOU_A
						
						SumSyohiyou_K += crTanka '登録諸費用A合計(税込)足し込み
						SumNTax_Syohiyou_K += curNTax_Tanka '登録諸費用A合計(税抜)足し込み
						
						'登録諸費用Bの場合
					Case cBUNRUI_SYOHIYOU_B
						
						SumSyohiyou_H += crTanka '登録諸費用B合計足し込み
						
				End Select
			Next
			
		End With
		
		'非課税対象合計 = 部用品合計(非課税) + 登録諸費用(非課税)
		SumTax_H = SumBuyouhin_H + SumSyohiyou_H


		If CalcType = enmCalcType.enmCalcType_GOUKEI Then
			'----------
			'合計計算
			'----------
            '******< 2023/09/04 kawachi-S (インボイス対応) >******
            '画面下部の調整額は税抜で入力できるように修正する
            '画面に入力されている調整額(税込)を取得
            TyouseiGaku = ChangeNumber(ByVal6(imnumMoney07.Value)) '調整額(税抜)

            '調整額を抜いた課税対象合計(税抜)を算出し、消費税額を算出する
            SumNTax_Tax_K = SumNTax_Buyouhin_K + SumNTax_Syohiyou_K
            m_curTaxTaxAmt = Fix(Decimal.ToInt32(SumNTax_Tax_K) * (gInfo.csm_tax / 100))
            '******< 2023/09/04 kawachi-E (インボイス対応) >******
		Else
			'----------
			'調整額計算
			'----------
            '******< 2023/09/01 kawachi-S (インボイス対応) >******
            '入力された請求額を画面から取得する
            SeikyuGaku = ChangeNumber(ByVal6(imnumMoneyTotal.Value))

            '調整額を抜いた課税対象合計(税抜)を算出し、消費税額を算出する
            SumNTax_Tax_K = SumNTax_Buyouhin_K + SumNTax_Syohiyou_K
            m_curTaxTaxAmt = Fix(Decimal.ToInt32(SumNTax_Tax_K) * (gInfo.csm_tax / 100))

            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
            '画面下部の調整額は税抜で入力できるように修正する
            '調整額(税込) = ご請求金額 - 課税部用品合計(税抜) - 登録諸費用(税抜) - 消費税 - 非課税対象合計
            TyouseiGaku = SeikyuGaku - SumNTax_Buyouhin_K - SumNTax_Syohiyou_K - m_curTaxTaxAmt - SumTax_H
            '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
            '******< 2023/09/01 kawachi-E (インボイス対応) >******
        End If


        '課税対象合計(税込) = 部用品合計(課税)(税込) + 登録諸費用合計(課税)(税込)
        SumTax_K = SumBuyouhin_K + SumSyohiyou_K

        '課税対象合計(税抜) = 部用品合計(課税)(税抜) + 登録諸費用合計(課税)(税抜)
        SumNTax_Tax_K = SumNTax_Buyouhin_K + SumNTax_Syohiyou_K

        '******< 2023/08/21 WATANABE-START (インボイス対応) >******
        '請求額の計算は税抜を使い、消費税を加算する方法に変更
        SeikyuGaku = SumNTax_Tax_K + m_curTaxTaxAmt + SumTax_H + TyouseiGaku
        '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
		
		'消費税額計算
		m_curTaxParts = SumBuhin - SumNTax_Buhin '部品代
		m_curTaxItem = SumYouhin - SumNTax_Youhin '用品代
		m_curTaxOil = SumYusi - SumNTax_Yusi '油脂代
		m_curTaxLcharge = SumKoutin - SumNTax_Koutin '工賃計
		m_curTaxPartsItem = SumBuyouhin_K - SumNTax_Buyouhin_K '部用品合計
        m_curTaxGdsExpstx = SumSyohiyou_K - SumNTax_Syohiyou_K '登録諸費用
        'm_curTaxTaxAmt = SumTax_K - SumNTax_Tax_K '課税対象合計
		
        '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '調整額に値が入っていた場合
        If TyouseiGaku <> 0 Then
            '支払合計金額(税込)から非課税対象合計を除く
            SumTaxFreeExcept = SeikyuGaku - SumTax_H
            '除外後支払合計金額(税込)から消費税を算出
            m_curTaxTaxAmt = SumTaxFreeExcept - Tax_Change(1, ByVal6(SumTaxFreeExcept))
            '除外後支払合計金額(税込)から消費税を減算し、調整後課税対象合計を算出
            SumNTax_Tax_K = SumTaxFreeExcept - m_curTaxTaxAmt
            '課税対象合計(税込)を調整額(税込)を含めて再計算する
            SumTax_K = SumBuyouhin_K + SumSyohiyou_K + TyouseiGaku
            '調整後課税対象合計から調整前課税対象合計を減算し、調整額(税抜)を算出
            curNTax_Tyousei = SumNTax_Tax_K - (SumNTax_Buyouhin_K + SumNTax_Syohiyou_K)
        Else
            '調整額(税抜)に0を入れる
            curNTax_Tyousei = 0
        End If
		
		'-------------------
		'請求金額桁数チェック
		'-------------------
		'**** << 2004/01/05 NAGAI-EDIT-START (VER 3.00) >> ****
		'' '    If Len(CStr(Abs(SeikyuGaku))) > 8 Then
		If Len6(CStr(Round6(Abs6(SeikyuGaku)))) > 8 Then
			'**** << 2004/01/05 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Ret = ZZ00_Com.com_showMessage("BY01E50", Me.hWnd, PushBtn)
			Return FAILURE
		End If
		
		'-----------------
		'調整額桁数チェック
		'-----------------
		If Len6(CStr(Abs6(TyouseiGaku))) > 8 Then
			imnumMoney07.Value = 0 '調整額
			Ret = ZZ00_Com.com_showMessage("BY01E51", Me.hWnd, PushBtn)
			Return FAILURE
        End If

        m_curTaxRprDsct = TyouseiGaku - curNTax_Tyousei '調整額
		
		'--------
		'画面設定
		'--------
		'********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		''**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
		''**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'課税(税込)
		imnumMoney01.Value = SumBuhin '部品合計(税込)
		imnumMoney02.Value = SumYouhin '用品合計(税込)
		imnumMoney03.Value = SumYusi '油脂合計(税込)
		imnumMoney04.Value = SumKoutin '工賃合計(税込)
		imnumMoney05.Value = SumBuyouhin_K '部用品合計(税込)
		imnumMoney06.Value = SumSyohiyou_K '登録諸費用(税込)
		imnumChousei.Value = TyouseiGaku '調整額(税込)
		imnumKazeiSum.Value = SumTax_K '課税対象合計(税込)
        imnumMoney12.Value = m_curTaxTaxAmt '課税対象合計(消費税)
		
		'課税(税抜)
		imnumNotTaxMoney01.Value = SumNTax_Buhin '部品合計(税抜)
		imnumNotTaxMoney02.Value = SumNTax_Youhin '用品合計(税抜)
		imnumNotTaxMoney03.Value = SumNTax_Yusi '油脂合計(税抜)
		imnumNotTaxMoney04.Value = SumNTax_Koutin '工賃合計(税抜)
		imnumNotTaxMoney05.Value = SumNTax_Buyouhin_K '部用品合計(税抜)
		imnumNotTaxMoney06.Value = SumNTax_Syohiyou_K '登録諸費用(税抜)
		imnumNotTaxChousei.Value = curNTax_Tyousei '調整額(税抜)
		imnumNotTaxKazeiSum.Value = SumNTax_Tax_K '課税対象合計(税抜)
		
		'非課税
		imnumMoney08.Value = SumBuyouhin_H '部用品合計
		imnumMoney09.Value = SumSyohiyou_H '登録諸費用
		imnumHiKazeiSum.Value = SumTax_H '非課税対象合計
		
        '計算式(下段)
        '******< 2023/08/21 WATANABE-START (インボイス対応) >******
        imnumMoney07.Value = TyouseiGaku '調整額(税込)
        imnumMoneyTotal.Value = SeikyuGaku 'ご請求額(税込)
        imnumMoney10.Value = SumNTax_Tax_K '課税対象合計(税抜)
        imnumMoney11.Value = SumTax_H '非課税対象合計
        imnumMoney13.Value = m_curTaxTaxAmt '消費税
        '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
		'********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'丸め計算処理
	'手入力された全合計から調整額・消費税を丸め計算する。
	'
	'担当者
	'永井
	'
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型                    コメント
	'消費税率    I          Currency            消費税率
	'全合計      I          Currency            手入力された全合計
	'引き算値    I          Currency            引き算値
	'                                               製品商談：車両販売価格 + 諸費用合計 - 下取車価格
	'                                               修理商談：非課税対象合計 + 課税部用品合計 + 課税登録諸費用
	'課税合計    I          Currency            調整額以外の課税対象合計
	'                                               製品商談：(1)車両本体課税対象額 + (2)諸費用明細（課税） + (3)付属品明細（課税）
	'                                               修理商談：課税部用品合計 + 課税登録諸費用
	'非課税合計  I          Currency            非課税対象合計
	'                                               製品商談：
	'                                               修理商談：
	'調整額        O        Currency            丸め計算した結果の調整額
	'消費税        O        Currency            丸め計算した結果の消費税
	'
	'戻り値        なし
	'
	'履歴
	'           2001/09/07              新規作成
	'--------------------------------------
	Public Sub CoaxCalc(ByRef TaxRate As Decimal, ByRef AllTotalValue As Decimal, ByRef SubtractionValue As Decimal, ByRef TaxationTotalValue As Decimal, ByRef NonTaxationTotalValue As Decimal, ByRef AdjustValue As Decimal, ByRef ConsumptionTaxValue As Decimal)
		
		Dim wkAdjustValue As Decimal '----- 作業用調整額
		Dim wkConsumptionTaxValue As Decimal '----- 作業用消費税
		Dim wkAllTotalValue As Decimal '----- 作業用全合計
		Dim wkDifferenceValue As Decimal '----- 作業用誤差額
		Dim wkTaxationTotalValue As Decimal '----- 作業用課税合計
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'******** << 2001/11/28 EDIT-START NAGAI >> ****************************************
		'************************ << ↓↓EDIT-START 2001/11/14 三戸 >> ************************
		'************************ << ↑↑EDIT-E N D 2001/11/14 三戸 >> ************************
		
		'丸め計算
		wkConsumptionTaxValue = Fix((AllTotalValue - NonTaxationTotalValue) * (TaxRate / (1 + TaxRate))) '----- ①消費税を計算
		wkAdjustValue = AllTotalValue - SubtractionValue - wkConsumptionTaxValue '----- ②調整額を計算
		wkAllTotalValue = SubtractionValue + wkAdjustValue + wkConsumptionTaxValue '----- ③全合計を計算
		
		'誤差判定
		If AllTotalValue = wkAllTotalValue Then
			'誤差なし
			
		Else
			'誤差有り
			
		End If

		AdjustValue = wkAdjustValue '----- 引数：調整額をセット
		ConsumptionTaxValue = wkConsumptionTaxValue '----- 引数：消費税をセット
		'******** << 2001/11/28 EDIT-E N D NAGAI >> ****************************************
		
    End Sub

    Private Sub frmBY01_Resize() Handles Me.Resize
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
        With grdMeisai
            .ColWidth(cSEIBI_NAIYOU) = .ColWidth(cSEIBI_NAIYOU) * d     '整備内容
            .ColWidth(cBUHIN_NO) = .ColWidth(cBUHIN_NO) * d             '部品番号
            .ColWidth(cBUNRUI) = .ColWidth(cBUNRUI) * d                 '分類
            .ColWidth(cSAGYOU) = .ColWidth(cSAGYOU) * d                 '作業
            .ColWidth(cTANKA) = .ColWidth(cTANKA) * d                   '単価(税込)
            .ColWidth(cNTAX_TANKA) = .ColWidth(cNTAX_TANKA) * d         '単価(税抜)
            .ColWidth(cCOUNT) = .ColWidth(cCOUNT) * d                   '数量
            .ColWidth(cKOUSU) = .ColWidth(cKOUSU) * d                   '工数
            .ColWidth(cKOUTIN) = .ColWidth(cKOUTIN) * d                 '工賃
            .ColWidth(cSMALL_SUM) = .ColWidth(cSMALL_SUM) * d           '小計
            .ColWidth(cKAZEI) = .ColWidth(cKAZEI) * d                   '非課税
        End With

        '画面サイズの保存
        If Me.WindowState <> FormWindowState.Minimized Then
            lngBeforeScreenSizeWidth = Me.ClientSize.Width
        End If

        'ウィンドウ状態の保存
        lngBeforeWindowState = Me.WindowState

        'modified yukuta end
    End Sub

    '--------------------------------------
    '概要
    'フォームクローズ時の共通処理を行う
    '担当者
    '   河野　慎司
    'パラメータ
    '   戻り値          , O , 処理結果
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next
        Err.Clear()

        '**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
        Dim nRtn As Short = ZZ00_Com.com_PutWindowState("BY01", Me.WindowState)
        '**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****

        'EXCLUDED: Me = Nothing

    End Sub

    'modified yukuta start
    Private Sub grdMeisai_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMeisai.AfterSort
        '最下行に一時的に除外していた未入力レコードを追加
        grdMeisai.Rows = grdMeisai.Rows + intDelRecCNT
    End Sub

    Private Sub grdMeisai_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdMeisai.BeforeSort
        Dim i As Integer

        i = 1
        intDelRecCNT = 0

        Do Until i = grdMeisai.Rows

            '未入力レコードの除外
            If grdMeisai.TextMatrix(i, cSEIBI_NAIYOU) = "" And _
               grdMeisai.TextMatrix(i, cBUHIN_NO) = "" And _
               grdMeisai.TextMatrix(i, cBUNRUI) = "" And _
               CStr(grdMeisai.TextMatrix(i, cSAGYOU)) = "" And _
               CStr(grdMeisai.TextMatrix(i, cTANKA)) = "" And _
               CStr(grdMeisai.TextMatrix(i, cCOUNT)) = "" And _
               CStr(grdMeisai.TextMatrix(i, cKOUTIN)) = "" And _
               CStr(grdMeisai.TextMatrix(i, cKOUSU)) = "" And _
               CStr(grdMeisai.TextMatrix(i, cSMALL_SUM)) = "" Then

                grdMeisai.RemoveItem((i))
                i = i - 1

                '除外したレコード数
                intDelRecCNT = intDelRecCNT + 1

            End If

            i += 1

        Loop

    End Sub
    'modified yukuta end

    '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-041） >>********
    '********<< 2002/03/19 NAGAI EDIT-E N D 故障対応（故障番号：S-041） >>********

    '--------------------------------------
    '概要
    '工数より工賃の自動計算を行う
    '担当者
    '   三戸　佑介
    'パラメータ
    '   なし
    '履歴
    '   2001/12/11     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '   2005/01/18     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub grdMeisai_CellChanged(ByVal Row As Integer, ByVal Col As Integer) Handles grdMeisai.CellChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim curCalcSum As Decimal
        '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        Dim curNTaxRev As Decimal 'レバレート(税抜)

        '2017/03/01 START
        If Not GrdMeisai.IsCellCursor(Row, Col) Then
            Exit Sub
        End If
        '2017/03/01 END

        '********<< 2005/01/18 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '自動計算を行わない場合は処理を終了する
        If m_blnCalcFlg = False Then
            Exit Sub
        End If
        '********<< 2005/01/18 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        'ヘッダ部を除く
        If Row = 0 Then Exit Sub

        With grdMeisai
            Select Case Col
                Case cTANKA
                    '単価(税込)より単価(税抜)を自動計算する
                    If .TextMatrix(Row, cTANKA) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            .TextMatrix(Row, cNTAX_TANKA) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cTANKA)), gInfo.csm_tax) '単価(税抜)
                            .TextMatrix(Row, cSYOHI_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cNTAX_TANKA) '消費税(単価)
                        Else
                            '非課税の場合
                            .TextMatrix(Row, cNTAX_TANKA) = .TextMatrix(Row, cTANKA) '単価(税抜)
                            .TextMatrix(Row, cSYOHI_TANKA) = 0 '消費税(単価)
                        End If
                    Else
                        '未入力の場合
                        .TextMatrix(Row, cNTAX_TANKA) = vbNullString '単価(税抜)
                        .TextMatrix(Row, cSYOHI_TANKA) = vbNullString '消費税(単価)
                    End If
                    '********<< 2006/09/09 ESAKI EDIT-START （VER4.05対応） >>********

                    ' 2015/12/08 START
                Case cNTAX_TANKA
                    '単価(税抜き)より単価(税込み)を自動計算する
                    If .TextMatrix(Row, cNTAX_TANKA) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            .TextMatrix(Row, cTANKA) = Tax_Change(0, ByVal6(.TextMatrix(Row, cNTAX_TANKA))) '単価(税込み)
                            .TextMatrix(Row, cSYOHI_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cNTAX_TANKA) '消費税(単価)
                        Else
                            '非課税の場合
                            .TextMatrix(Row, cTANKA) = .TextMatrix(Row, cNTAX_TANKA) '単価(税込み)
                            .TextMatrix(Row, cSYOHI_TANKA) = 0 '消費税(単価)
                        End If
                    Else
                        '未入力の場合
                        .TextMatrix(Row, cTANKA) = vbNullString '単価(税込み)
                        .TextMatrix(Row, cSYOHI_TANKA) = vbNullString '消費税(単価)
                    End If
                    ' 2015/12/08 END

                Case cKOUSU
                    '工数より工賃(税込)を自動計算する
                    If .TextMatrix(Row, cKOUSU) <> vbNullString Then
                        '税抜レバレートの計算
                        curNTaxRev = fnc_ZeinukiKingaku(gInfo.rev_rate, gInfo.csm_tax)
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            '税込工賃の計算
                            curCalcSum = Fix(CDec(.TextMatrix(Row, cKOUSU)) * gInfo.rev_rate)
                            If curCalcSum > 99999999 Then
                                .TextMatrix(Row, cKOUTIN) = vbNullString '工賃(税込)
                                .TextMatrix(Row, cNTAX_KOUTIN) = vbNullString '工賃(税抜)
                                .TextMatrix(Row, cSYOHI_KOUTIN) = vbNullString '消費税(工賃)
                            Else
                                .TextMatrix(Row, cKOUTIN) = curCalcSum '工賃(税込)
                                .TextMatrix(Row, cNTAX_KOUTIN) = Fix(CDec(.TextMatrix(Row, cKOUSU)) * curNTaxRev) '工賃(税抜)
                                .TextMatrix(Row, cSYOHI_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cNTAX_KOUTIN) '消費税(工賃)
                            End If
                        Else
                            '非課税の場合
                            '税抜工賃の計算
                            curCalcSum = Fix(CDec(.TextMatrix(Row, cKOUSU)) * curNTaxRev)
                            If curCalcSum > 99999999 Then
                                .TextMatrix(Row, cKOUTIN) = vbNullString '工賃(税込)
                                .TextMatrix(Row, cNTAX_KOUTIN) = vbNullString '工賃(税抜)
                                .TextMatrix(Row, cSYOHI_KOUTIN) = vbNullString '消費税(工賃)
                            Else
                                .TextMatrix(Row, cKOUTIN) = curCalcSum '工賃(税込)
                                .TextMatrix(Row, cNTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) '工賃(税抜)
                                .TextMatrix(Row, cSYOHI_KOUTIN) = 0 '消費税(工賃)
                            End If
                        End If
                    End If
                    '********<< 2006/09/09 ESAKI EDIT-E N D （VER4.05対応） >>********
                Case cKOUTIN
                    '税込工賃より税抜き工賃を自動計算する
                    '工賃(税込)の入力判定
                    If .TextMatrix(Row, cKOUTIN) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            .TextMatrix(Row, cNTAX_KOUTIN) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cKOUTIN)), gInfo.csm_tax) '工賃(税抜)
                            .TextMatrix(Row, cSYOHI_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cNTAX_KOUTIN) '消費税(工賃)
                        Else
                            '非課税の場合
                            .TextMatrix(Row, cNTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) '工賃(税抜)
                            .TextMatrix(Row, cSYOHI_KOUTIN) = 0 '消費税(工賃)
                        End If

                    Else
                        '未入力の場合
                        .TextMatrix(Row, cNTAX_KOUTIN) = vbNullString '工賃(税抜)
                        .TextMatrix(Row, cSYOHI_KOUTIN) = vbNullString '消費税(工賃)
                    End If
                Case cKAZEI
                    '課税区分変更時に税抜き金額、消費税を算出する
                    '単価(税込)の入力判定
                    If .TextMatrix(Row, cTANKA) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            ' 2015/12/08 START
                            '.TextMatrix(Row, cNTAX_TANKA) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cTANKA)), gInfo.csm_tax) '単価(税抜)
                            .TextMatrix(Row, cTANKA) = Tax_Change(0, ByVal6(.TextMatrix(Row, cNTAX_TANKA)))
                            ' 2015/12/08 END
                            .TextMatrix(Row, cSYOHI_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cNTAX_TANKA) '消費税(単価)
                        Else
                            '非課税の場合
                            ' 2015/12/08 START
                            .TextMatrix(Row, cTANKA) = .TextMatrix(Row, cNTAX_TANKA) '単価(税抜)
                            ' 2015/12/08 END
                            .TextMatrix(Row, cSYOHI_TANKA) = 0 '消費税(単価)
                        End If
                    Else
                        '未入力の場合
                        .TextMatrix(Row, cNTAX_TANKA) = vbNullString '単価(税抜)
                        .TextMatrix(Row, cSYOHI_TANKA) = vbNullString '消費税(単価)
                    End If

                    '工賃(税込)の入力判定
                    If .TextMatrix(Row, cKOUTIN) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                            '課税の場合
                            .TextMatrix(Row, cNTAX_KOUTIN) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cKOUTIN)), gInfo.csm_tax) '工賃(税抜)
                            .TextMatrix(Row, cSYOHI_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cNTAX_KOUTIN) '消費税(工賃)
                        Else
                            '非課税の場合
                            .TextMatrix(Row, cNTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) '工賃(税抜)
                            .TextMatrix(Row, cSYOHI_KOUTIN) = 0 '消費税(工賃)
                        End If
                    Else
                        '未入力の場合
                        .TextMatrix(Row, cNTAX_KOUTIN) = vbNullString '工賃(税抜)
                        .TextMatrix(Row, cSYOHI_KOUTIN) = vbNullString '消費税(工賃)
                    End If
                    ' 2015/12/10 START
                    Call grdMeisai_BeforeRowColChange(Row, Col, 0, 0, False)
                    ' 2015/12/10 END
            End Select
        End With
        '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   '   グリッドにおけるソート処理を行う
    '   '担当者
    '   '   河野　慎司
    '   'パラメータ
    '   '   戻り値          , O , 処理結果
    '   '履歴
    '   '   2001/10/25     新規作成
    '   '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '   '--------------------------------------
    'Private Sub grdMeisai_Click() Handles grdMeisai.Click6
    '	'
    '	'********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-041） >>********
    '	Dim i As Short 'カウンタ
    '	Dim DelRecCNT As Short 'ソートしないレコードの数(一時的に削除し、ソート後に追加する）

    '	'グリッドが編集不可の時は処理をしない
    '	If grdMeisai.Editable = VSFlex7.EditableSettings.flexEDNone Then
    '		Exit Sub
    '	End If

    '	With grdMeisai
    '		If .MouseRow = 0 Then

    '			.Redraw = VSFlex7.RedrawSettings.flexRDNone 'グリッドの再描画を一時中止する

    '			i = 1

    '			Do Until i = .Rows

    '				'未入力レコードの判定
    '				If .TextMatrix(i, cSEIBI_NAIYOU) = "" And .TextMatrix(i, cBUHIN_NO) = "" And .TextMatrix(i, cBUNRUI) = "" And .TextMatrix(i, cSAGYOU) = "" And .TextMatrix(i, cTANKA) = "" And .TextMatrix(i, cCOUNT) = "" And .TextMatrix(i, cKOUTIN) = "" And .TextMatrix(i, cKOUSU) = "" And .TextMatrix(i, cSMALL_SUM) = "" And .TextMatrix(i, cKAZEI) = "0" Then

    '					.RemoveItem((i)) '未入力レコードは一時的に削除しておく
    '					i -= 1 'レコードが減ったのでカウンタも減らす
    '					DelRecCNT += 1 'あとで追加するレコード数に１を加算

    '				End If

    '				i += 1

    '			Loop

    '			.Enabled = False

    '			'ソートキーの判定
    '			Select Case gSortCol
    '					'数値項目の場合
    '					'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '				Case cTANKA, cNTAX_TANKA, cCOUNT, cKOUTIN, cKOUSU, cSMALL_SUM, cKAZEI
    '					'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '					If gSortCol = .MouseCol Then
    '						If gSortOrder = cSORT_ASC Then
    '							gSortOrder = cSORT_DESC
    '							.Sort = VSFlex7.SortSettings.flexSortGenericDescending
    '						Else
    '							gSortOrder = cSORT_ASC
    '							.Sort = VSFlex7.SortSettings.flexSortNumericAscending
    '						End If
    '						'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '					ElseIf .MouseCol >= 0 And .MouseCol <= 10 Then
    '						'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '						gSortCol = .MouseCol
    '						gSortOrder = cSORT_ASC
    '						.Sort = VSFlex7.SortSettings.flexSortNumericAscending
    '					End If

    '					'文字列の場合
    '				Case cSEIBI_NAIYOU, cBUHIN_NO, cBUNRUI, cSAGYOU
    '					If gSortCol = .MouseCol Then
    '						If gSortOrder = cSORT_ASC Then
    '							gSortOrder = cSORT_DESC
    '							.Sort = VSFlex7.SortSettings.flexSortStringDescending
    '						Else
    '							gSortOrder = cSORT_ASC
    '							.Sort = VSFlex7.SortSettings.flexSortStringAscending
    '						End If
    '						'********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '					ElseIf .MouseCol >= 0 And .MouseCol <= 10 Then
    '						'********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '						gSortCol = .MouseCol
    '						gSortOrder = cSORT_ASC
    '						.Sort = VSFlex7.SortSettings.flexSortStringAscending
    '					End If

    '			End Select

    '			.Rows += DelRecCNT 'グリッドの下部に一時的に削除していたレコードの数だけレコードを追加する

    '			.Row = 1

    '			For i = .Rows - DelRecCNT To 25
    '				'非課税チェックに初期値０を入れる
    '				.TextMatrix(i, cKAZEI) = 0
    '			Next

    '			.ShowCell(.Row, gSortCol)
    '			.Redraw = CShort(True) 'グリッドの再描画を開始する

    '			DoEvents6()
    '			.Enabled = True

    '		End If

    '	End With

    '	'********<< 2002/03/19 NAGAI EDIT-E N D 故障対応（故障番号：S-041） >>********

    '	''**********<<↓↓新規追加開始　2001/12/06　三戸↓↓>>**********
    '	''**********<<↑↑新規追加終了　2001/12/06　三戸↑↑>>**********
    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '   グリッドの編集時に入力長の制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub grdMeisai_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdMeisai.BeforeEdit

        On Error Resume Next
        Err.Clear()

        If Row = 0 Then
            Cancel = True
            Exit Sub
        End If

        'modified yukuta start
        'EditMaxLengthはChangeEditイベントで処理
        ''///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
        'Select Case Col
        '    Case cSEIBI_NAIYOU
        '        grdMeisai.EditMaxLength = 100 '整備内容
        '    Case cBUHIN_NO
        '        grdMeisai.EditMaxLength = 15 '部品番号
        '    Case cTANKA
        '        grdMeisai.EditMaxLength = 8 '単価
        '    Case cCOUNT
        '        grdMeisai.EditMaxLength = 5 '数量
        '    Case cKOUSU
        '        grdMeisai.EditMaxLength = 5 '工数
        '    Case cKOUTIN
        '        grdMeisai.EditMaxLength = 8 '工賃
        '        'modified yukuta start
        '        '入力不可項目はグリッド初期設定時に定義
        '        'Case cSMALL_SUM
        '        '    Cancel = True
        '        '    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '        'Case cNTAX_TANKA
        '        '    Cancel = True '単価(税抜)
        '        '    '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '        'modified yukuta end
        'End Select
        ''///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
        'modified yukuta end

        'modified yukuta start
        With grdMeisai
            Select Case .Col
                Case cSEIBI_NAIYOU '***** 品名の場合
                    'ひらがな入力
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else '***** 品名以外の場合
                    'IMEオフ
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
        End With
        'modified yukuta end

    End Sub

    'modified yukuta start
    '新グリッド置き換えにより不要
    ''modified yukuta start
    'Private Sub grdrprbsnd_AfterRowColChange(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer) Handles grdMeisai.AfterRowColChange
    '    On Error Resume Next
    '    Err.Clear()

    '    'BeforeEditでは初期表示時にIME変換が機能しないためここに移動
    '    With grdMeisai
    '        Select Case .Col
    '            Case cSEIBI_NAIYOU
    '                '日本語モードにする
    '                Call ZZ00_Com.com_FepSet(.hWnd, 1)
    '            Case Else
    '                '半角モードにする
    '                Call ZZ00_Com.com_FepSet(.hWnd, 3)
    '        End Select
    '    End With
    'End Sub
    ''modified yuktua end
    'modified yukuta end

    'modified yukuta start
    '新グリッド置き換えにより不要
    '   '--------------------------------------
    '   '概要
    '   '   グリッドの編集後に０サプレス等の処理を行なう
    '   '担当者
    '   '   河野　慎司
    '   'ﾊﾟﾗﾒｰﾀ
    '   '   なし
    '   '返り値
    '   '   なし
    '   '履歴
    '   '   2001/10/25     新規作成
    '   '--------------------------------------
    'Private Sub grdMeisai_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdMeisai.AfterEdit

    '	Dim zeroSuppliedVal As String = ""
    '	Dim Ret As Short

    '	' エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '       With grdMeisai
    '           Select Case .Col
    '               '数値の項目に対して行なう
    '               Case cTANKA, cCOUNT, cKOUSU, cKOUTIN
    '                   '入力値がある場合
    '                   If Len6(.TextMatrix(Row, Col)) > 0 Then
    '                       'セルの値を取得し、左端、右端が小数点のときに０を付与する
    '                       zeroSuppliedVal = .TextMatrix(Row, Col)
    '                       If VB.Right(.TextMatrix(Row, Col), 1) = "." Then
    '                           zeroSuppliedVal = .TextMatrix(Row, Col) & "0"
    '                       End If
    '                       If VB.Left(.TextMatrix(Row, Col), 1) = "." Then
    '                           zeroSuppliedVal = "0" & .TextMatrix(Row, Col)
    '                       End If
    '                   End If

    '                   '一度数値に変換した値を設定する。（０サプレス）
    '                   'クリップボード経由で小数点以下２位以降を入れられた場合を考慮し
    '                   '小数点以下２位以降は切り捨てる（１０倍して切り捨てて１０で割る）
    '                   If IsNumeric6(zeroSuppliedVal) Then
    '                       .TextMatrix(Row, Col) = CStr(Fix(CDbl(CDbl(zeroSuppliedVal) * 10)) / 10)
    '                   End If
    '                   '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
    '                   '入力がマイナス記号のみの場合はNullStringに変換
    '                   If Trim(.TextMatrix(Row, Col)) = "-" Then
    '                       .TextMatrix(Row, Col) = ""
    '                   End If
    '                   '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////

    '           End Select

    '       End With

    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '  グリッドにてキー押下時の処理
    '
    '担当者
    '   河野　慎司
    'パラメータ
    '   戻り値          , O , 処理結果
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub grdMeisai_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdMeisai.KeyDown6

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdMeisai
            If .Row < .FixedRows Then '
                Exit Sub
            End If

            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                    If .Col = cKAZEI And .Row + 1 = .Rows Then 'セルが最右下である場合(非表示セルを除く)
                        '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        .Col = .FixedCols 'セルを最左端に移動する
                        .Row = .FixedRows 'セルを最上段に移動する

                        '*****************************<<↓↓ EDIT-START 2001/11/15 三戸 ↓↓>>******************************
                        '*****************************<<↑↑ EDIT-E N D 2001/11/15 三戸 ↑↑>>******************************

                        KeyCode = 0 '本来のTabキーを無効にする
                    End If
                Case VBRUN.KeyCodeConstants.vbKeyDelete 'Deleteキー
                    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                    '月締め後など、ｸﾞﾘｯﾄﾞが編集不可の場合はテキストをクリアしない
                    If .Editable <> VSFlex7.EditableSettings.flexEDNone Then
                        If .Col <> cSMALL_SUM And .Col <> cNTAX_TANKA Then
                            .Text = ""
                        End If
                    End If
                    '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                    'modified yukuta start
                Case VBRUN.KeyCodeConstants.vbKeyReturn 'Returnキー
                    If .Col = cKAZEI And .Row + 1 = .Rows Then 'セルが最右下である場合
                        .Col = .FixedCols 'セルを最左端に移動する
                        .Row = .FixedRows 'セルを最上段に移動する
                        KeyCode = 0 '本来のTabキーを無効にする
                    ElseIf .Col = cKAZEI Then
                        .Col = .FixedCols 'セルを最左端に移動する
                        .Row = .Row + 1 'セルを１行下へ移動する
                        KeyCode = 0 '本来のTabキーを無効にする
                    End If
                    'modified yukuta end
            End Select
        End With

    End Sub

    '--------------------------------------
    '概要
    '   グリッドからロストフォーカスした時に明細の変更有無をチェックする
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/14     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub grdMeisai_LostFocus() Handles grdMeisai.LostFocus

        Dim Ret As Short

        'エラーを抑止
        On Error Resume Next
        Err.Clear()

        '********<< 2005/01/14 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '小計計算
        Call grdMeisai_BeforeRowColChange(grdMeisai.Row, grdMeisai.Col, 0, 0, False)
        '********<< 2005/01/14 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        'modified yukuta start
        ''全角ひらがな、変換ありにする
        '      Ret = ZZ00_Com.com_FepSet(Me.hWnd, 1)
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '   次コントロールフォーカス移動処理
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , True:編集可能 False:編集不可能
    '履歴
    '   2001/10/10  新規作成
    '--------------------------------------
    Private Function MoveNextControl() As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim NowTabIndex As Integer = Me.ActiveControl.TabIndex '現在のタブインデックス

        Dim NxtTabIndex As Integer = Me.Controls6.Count '次回のタブインデックス
        Dim NxtControl As Object = Nothing '次回のコントロール

        Dim TmpTabIndex As Integer '汎用タブインデックス
        Dim TmpTabStop As Boolean '汎用タブストップ
        Dim TmpEnabled As Boolean '汎用活性状況
        Dim TmpVisible As Boolean '汎用表示状況
        Dim TmpControl As Object = Nothing '汎用コントロール

        '現在のタブインデックスを取得
        '次回のタブインデックスを取得

        Do
            For Each TmpControl In Me.Controls6
                TmpTabIndex = -2 'タブインデックスを無効な数で初期化
                TmpTabIndex = TmpControl.TabIndex 'タブインデックスを取得

                If TmpTabIndex > NowTabIndex Then '取得されたタブインデックスが現在のタブインデックスより大きい場合
                    If TmpTabIndex < NxtTabIndex Then '取得されたタブインデックスが次回のタブインデックスより小さい場合
                        TmpTabStop = False 'タブストップを初期化
                        TmpEnabled = False '活性状況を初期化
                        TmpVisible = False '表示状況を初期化
                        TmpTabStop = TmpControl.TabStop 'タブストップを取得
                        TmpEnabled = TmpControl.Enabled '活性状況を取得
                        TmpVisible = TmpControl.Visible '表示状況を取得

                        If TmpTabStop = True And TmpEnabled = True And TmpVisible = True Then 'コントロールがフォーカスを得ることができる場合
                            NxtTabIndex = TmpTabIndex 'タブインデックスを退避する
                            NxtControl = TmpControl 'コントロールを退避する
                        End If
                    End If
                End If
            Next

            NowTabIndex = -1
        Loop While NxtControl Is Nothing

        NxtControl.SetFocus()
        NxtControl = Nothing

        Err.Clear() 'エラーを初期化する

    End Function

    'modified yukuta start
    'Enterキーによる移動はグリッドに依存する
    '   '--------------------------------------
    ''概要
    ''   エディット中キー押下時
    ''担当者
    ''   河野　慎司
    ''ﾊﾟﾗﾒｰﾀ
    ''   Row             , I , エディット中Row
    ''   Col             , I , エディット中Col
    ''   KeyCode         , I , 入力されたキー
    ''   Shift           , I , Shift,Ctrl,Altキー
    ''履歴
    ''   2001/10/10  新規作成
    ''--------------------------------------
    'Private Sub grdMeisai_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdMeisai.KeyDownEdit

    '	On Error Resume Next 'エラートラップ保留
    '	Err.Clear() 'エラーを初期化する

    '	With grdMeisai

    '		If .Row < .FixedRows Then '編集不可能セルの場合
    '			Exit Sub
    '		End If

    '		Select Case KeyCode '入力されたキー
    '			Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
    '				If Col + 1 = .Cols Then 'セルが最右端である場合
    '					.Col = .FixedCols 'セルを最左端に移動する

    '					If Row + 1 = .Rows Then 'セルが最下段である場合
    '						.Row = .FixedRows 'セルを最上段に移動する

    '                           .Tag = "MoveNextControl" 'フォーカスを次のコントロールに送るフラグを立てる
    '						Call MoveNextControl() 'フォーカスを次のコントロールに送る
    '                           If Me.ActiveControl Is grdMeisai Then 'フォーカスが移動していない場合
    '                               .Tag = "" 'フォーカスを次のコントロールに移動しない
    '                           End If
    '                       Else 'セルが最下段ではない場合
    '                           .Row += 1 'セルを下段に移動する
    '                       End If
    '                   Else 'セルが最右端ではない場合
    '                       .Col += 1 'セルを右に移動する
    '                       .EditCell()
    '                   End If
    '           End Select
    '	End With

    'End Sub
    'modified yukuta end

    '--------------------------------------
    '概要
    '  グリッドのフォーカス取得時にＩＭＥの設定を行なう
    '
    '担当者
    '   河野　慎司
    'パラメータ
    '   戻り値          , なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub grdMeisai_GotFocus() Handles grdMeisai.GotFocus

        'エラーを抑止
        On Error Resume Next
        Err.Clear()

        ' $TODO: GRIDイベント暫定措置: GotFocus無処理化: Call grdMeisai_RowColChange()

    End Sub

    '--------------------------------------
    '概要
    '   グリッドのカラム移動時に工賃を自動計算（既に値がある場合はキャンセル）←既に値がある時でも自動計算とする（2001/12/11　三戸）
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub grdMeisai_BeforeRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer, ByRef Cancel As Boolean) Handles grdMeisai.BeforeRowColChange

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim curCalcSum As Decimal
        Dim Ret As Short
        Dim Tanka As Decimal
        Dim Count As Decimal
        Dim Koutin As Decimal

        With grdMeisai

            ''********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
            ''********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************

            '単価、数量いずれか一方のみ入力の場合
            If (.TextMatrix(OldRow, cTANKA) = vbNullString And .TextMatrix(OldRow, cCOUNT) <> vbNullString) Or (.TextMatrix(OldRow, cTANKA) <> vbNullString And .TextMatrix(OldRow, cCOUNT) = vbNullString) Then
                .TextMatrix(OldRow, cSMALL_SUM) = vbNullString
                Exit Sub
            End If

            '単価、数量、工賃全て未入力の場合
            If .TextMatrix(OldRow, cTANKA) = vbNullString And .TextMatrix(OldRow, cCOUNT) = vbNullString And .TextMatrix(OldRow, cKOUTIN) = vbNullString Then
                .TextMatrix(OldRow, cSMALL_SUM) = vbNullString
                Exit Sub
            End If

            '値有りの場合
            If .TextMatrix(OldRow, cTANKA) = vbNullString And .TextMatrix(OldRow, cCOUNT) = vbNullString And .TextMatrix(OldRow, cKOUTIN) <> vbNullString Then

                Tanka = 0
                Count = 0
                Koutin = .TextMatrix(OldRow, cKOUTIN)

            ElseIf .TextMatrix(OldRow, cTANKA) <> vbNullString And .TextMatrix(OldRow, cCOUNT) <> vbNullString And .TextMatrix(OldRow, cKOUTIN) = vbNullString Then
                Tanka = .TextMatrix(OldRow, cTANKA)
                Count = .TextMatrix(OldRow, cCOUNT)
                Koutin = 0

            ElseIf .TextMatrix(OldRow, cTANKA) <> vbNullString And .TextMatrix(OldRow, cCOUNT) <> vbNullString And .TextMatrix(OldRow, cKOUTIN) <> vbNullString Then
                Tanka = .TextMatrix(OldRow, cTANKA)
                Count = .TextMatrix(OldRow, cCOUNT)
                Koutin = .TextMatrix(OldRow, cKOUTIN)
            End If

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '修理内容明細小計の計算式、小数点切捨て
            .TextMatrix(OldRow, cSMALL_SUM) = CStr(Fix(Tanka * Count) + Koutin)
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        End With

    End Sub

    '--------------------------------------
    '概要
    '   ソート処理の後処理
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    ' TODO: エラー	13	メソッド 'Private Sub grdMeisai_MouseUp(ByRef Button As Short, ByRef Shift As Short, ByRef X As Single, ByRef Y As Single)' でイベント 'Public Event MouseUp6(Button As Short, Shift As Short, X As Single, Y As Single)' を処理できません。シグネチャに互換性がありません。	H:\18.部品用品クイックサービス\frmBY01.vb	6516	133	hitosquk
    'Private Sub grdMeisai_MouseUp(ByRef Button As Short, ByRef Shift As Short, ByRef X As Single, ByRef Y As Single) Handles grdMeisai.MouseUp6

    '	On Error Resume Next
    '	Err.Clear()

    '	grdMeisai.Tag = ""

    'End Sub

    '--------------------------------------
    '概要
    '   ＩＭＥモードを設定する
    '担当者
    '　河野　慎司
    'パラメータ
    '   なし
    '履歴
    '　　　2001/10/16　新規作成
    '--------------------------------------
    Private Sub grdMeisai_RowColChange() Handles grdMeisai.RowColChange

        On Error Resume Next
        Err.Clear()

        With grdMeisai
            'modified yukuta start
            'Select Case .Col
            '    Case cSEIBI_NAIYOU
            '        '日本語モードにする
            '        Call ZZ00_Com.com_FepSet(.hWnd, 1)
            '    Case Else
            '        '半角モードにする
            '        Call ZZ00_Com.com_FepSet(.hWnd, 3)
            'End Select
            'modified yukuta end
            If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean And .Editable = VSFlex7.EditableSettings.flexEDKbd And .Tag <> "Sorted" Then
                .EditCell()
            End If
            If .Tag = "Sorted" Then
                .Tag = ""
            End If
        End With
    End Sub

    '--------------------------------------
    '概要
    '   文字入力時にカラムごとの属性チェック・数値チェックを行なう
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub grdMeisai_ChangeEdit() Handles grdMeisai.ChangeEdit

        Dim strCheckChar As String = ""
        Dim i As Short
        Dim t As String = ""
        Dim flgGotPeriod As Boolean
        Dim dPeriod2Val As Double
        Dim zeroSuppliedVal As String = ""

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdMeisai

            Select Case .Col

                Case cSEIBI_NAIYOU

                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 100 Then
                        .EditText = ZZ00_Com.MidB(t, 1, 100)
                        Dim tbWork As TextBox = grdMeisai.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end

                Case cBUHIN_NO

                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 15 Then
                        .EditText = ZZ00_Com.MidB(t, 1, 15)
                        Dim tbWork As TextBox = grdMeisai.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end

                    '部品番号は英数字と記号のみ
                    For i = 1 To Len6(t)
                        strCheckChar = Mid(t, i, 1)
                        If Asc(strCheckChar) < 32 Or Asc(strCheckChar) > 127 Then
                            Mid(t, i, 1) = ControlChars.NullChar
                        End If
                    Next
                    'Null文字を削除する
                    t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                    .EditText = t

                Case cKOUSU, cCOUNT
                    '********************<<↓↓　故障修正開始　2001/12/03　三戸↓↓>>********************
                    t = .EditText
                    '工数、数量の場合はピリオド付き数値のみ
                    If (IsNumeric6(t) = False) And (t <> ".") Then
                        flgGotPeriod = False
                        For i = 1 To Len6(t)
                            strCheckChar = Mid(t, i, 1)
                            'チェックしている文字が数値でなく、ピリオドでもない
                            '（ただしピリオド２つを防ぐためピリオド取得済みの時はエラー）のとき
                            If (IsNumeric6(strCheckChar) = False) And (strCheckChar <> "." Or flgGotPeriod = True) Then

                                Mid(t, i, 1) = ControlChars.NullChar

                            End If
                            If strCheckChar = "." Then
                                flgGotPeriod = True
                            End If
                        Next
                        'Null文字を削除する
                        t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                        .EditText = t
                        Exit Sub
                    End If
                    zeroSuppliedVal = .EditText
                    If Len6(zeroSuppliedVal) > 0 Then
                        If VB.Right(zeroSuppliedVal, 1) = "." Then
                            zeroSuppliedVal &= "0"
                        End If
                        If VB.Left(zeroSuppliedVal, 1) = "." Then
                            zeroSuppliedVal = "0" & zeroSuppliedVal
                        End If
                    Else
                        Exit Sub
                    End If
                    dPeriod2Val = Abs6(CDbl(Fix(CDbl(CDbl(zeroSuppliedVal) * 10)) / 10))
                    '値が1000以上のときは10で割っていく
                    Do While dPeriod2Val >= 1000
                        dPeriod2Val = CDbl(Fix(CDbl(dPeriod2Val / 10)))
                    Loop
                    If dPeriod2Val <> CDbl(zeroSuppliedVal) Then
                        .EditText = CStr(dPeriod2Val)
                    End If
                    ''                 End If
                    '********************<<↑↑　故障修正終了　2001/12/03　三戸↑↑>>********************
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////

                    ' 2015/12/08 START
                Case cTANKA, cKOUTIN, cNTAX_TANKA
                    ' 2015/12/08 END
                    t = .EditText
                    If t <> "" Then
                        'modified yukuta start
                        ' 最大文字数を超える場合はカットする（マイナスは除く）
                        If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(Replace(t, "-", "")) > 7 Then
                            If Mid(t, 1, 1) = "-" Then
                                .EditText = Mid(t, 1, 8)
                            Else
                                .EditText = Mid(t, 1, 7)
                            End If
                            Dim tbWork As TextBox = grdMeisai.Editor
                            tbWork.SelectionStart = tbWork.TextLength
                            '「.EditText = ...」でこのイベントが再度実行される
                            '以降の処理が２重に実行されるのを防ぐためにExitする
                            Exit Sub
                        End If
                        'modified yukuta end
                    End If
                    '単価、工賃は小数点なしの数値＆マイナス記号のみでチェックを行なう
                    For i = 1 To Len6(t)
                        strCheckChar = Mid(t, i, 1)
                        'チェックしている文字が数値でない場合、その文字を除去
                        If Not IsNumeric6(strCheckChar) Then
                            If i <> 1 And Not IsNumeric6(strCheckChar) Then
                                Mid(t, i, 1) = ControlChars.NullChar
                            ElseIf i = 1 And strCheckChar <> "-" Then
                                Mid(t, i, 1) = ControlChars.NullChar
                            End If
                        End If
                    Next
                    t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                    ''単価と工賃は桁数制限にマイナス値を考慮
                    'If CDec(t) < 0 And Len6(t) > 8 Then
                    '    Mid(t, 9, 1) = ControlChars.NullChar
                    'ElseIf CDec(t) > 0 And Len6(t) > 7 Then
                    '    Mid(t, 8, 1) = ControlChars.NullChar
                    'End If
                    'Null文字を削除する()
                    t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                    .EditText = t
                    ''///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
            End Select
        End With

    End Sub

    '********<< 2002/03/19 NAGAI EDIT-START 故障対応（故障番号：S-041） >>********
    '********<< 2002/03/19 NAGAI EDIT-E N D 故障対応（故障番号：S-041） >>********

    '--------------------------------------
    '概要
    '   通番管理TBLから商談番号を取得する
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Public Function TubanTBLProcess(ByRef sSyodanNo As String) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim no As Integer '商談番号(番号部分)

        On Error Resume Next
        Err.Clear()

        '-------
        'SQL生成
        '-------
        sSql = "SELECT bsncd FROM MTB_MNGNO"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Return Ret
        End If

        no = CInt(rs.Fields(0).Value) + 1

        sSql = "UPDATE MTB_MNGNO SET"
        sSql = sSql & " bsncd='" & Format6(no, "000000000") & "',"
        sSql = sSql & " bsncd_date=#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Return Ret
        End If

        sSyodanNo = "Q" & Format6(no, "000000000")

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   修理商談TBLの追加・更新・削除を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   mode    ,   I   ,cINSERT:追加　cUPDATE:更新　cDELETE:削除
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Public Function SyodanTBLProcess(ByRef Mode As Short, ByRef sSyodanNo As String) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL

        On Error Resume Next
        Err.Clear()

        Select Case Mode
            '------------
            'INSERT文生成
            '------------
            Case cINSERT
                sSql = "INSERT INTO TTB_RPRSTD("
                sSql &= "bsn_cd," 'ご商談番号
                sSql &= "rpr_qcktypecd," '修理クイック区分コード
                sSql &= "bsn_statcd," '商談ステータスコード
                sSql &= "rpr_sbcdate," '受付年月日
                sSql &= "rpr_selldate," '売上年月日
                sSql &= "pic_cd," '担当者コード
                sSql &= "cst_cd," 'お客様コード
                sSql &= "rpr_typecd," '修理区分コード
                sSql &= "rpr_usedcd," '修理内容
                sSql &= "gds_grpcd," '商品区分コード
                sSql &= "make_cd," 'メーカーコード
                sSql &= "gds_model," '商品機種
                sSql &= "gds_type," '商品タイプ
                sSql &= "gds_clr," '商品カラー
                sSql &= "gds_year," '年式
                sSql &= "hm_model," '社内機種
                sSql &= "hm_type," '社内タイプ
                sSql &= "hm_hes," 'HES名
                sSql &= "gds_ted," '排気量
                sSql &= "gds_rgtarea," '登録番号(地区)
                sSql &= "gds_rgtkana," '登録番号(かな)
                sSql &= "gds_rgtno," '登録番号(番号)
                sSql &= "gds_frmhed," 'フレームナンバーHEAD
                sSql &= "gds_frmno," 'フレームナンバー
                sSql &= "gds_rgtfstdate," '初年度登録年月日
                sSql &= "gds_mirage," '走行距離
                sSql &= "gds_motlmt," '車検期限
                sSql &= "gds_chkdate," '次回点検年月日
                sSql &= "bill_amt," '請求額
                sSql &= "tax_amt," '課税対象合計
                sSql &= "notx_amt," '非課税対象合計
                sSql &= "tax," '消費税
                sSql &= "parts," '部品代
                sSql &= "item," '用品代
                sSql &= "oil," '油脂代
                sSql &= "lcharge," '工賃計
                sSql &= "parts_tax," '部用品合計(課税)
                sSql &= "gds_expstx_tax," '登録諸費用(課税)
                sSql &= "rpr_dsct," '調整額(課税)
                sSql &= "parts_notx," '部用品合計(非課税)
                sSql &= "gds_expstx_notx," '登録諸費用(非課税)
                sSql &= "gds_memo," 'メモ
                sSql &= "del_flg," '削除フラグ
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql &= "last_update," '最終更新日付
                sSql &= "tax_tax_amt," '消費税額(課税対象合計)
                sSql &= "tax_parts," '消費税額(部品代)
                sSql &= "tax_item," '消費税額(用品代)
                sSql &= "tax_oil," '消費税額(油脂代)
                sSql &= "tax_lcharge," '消費税額(工賃計)
                sSql &= "tax_parts_tax," '消費税額(部用品合計)
                sSql &= "tax_gds_expstx_tax," '消費税額(登録諸費用)
                sSql &= "tax_rpr_dsct)" '消費税額(調整額)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql &= " VALUES("
                sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & "," '商談番号
                If gInfo.siharai_genkin = True Then '修理クイック区分コード
                    sSql = sSql & "2" & ","
                Else
                    sSql = sSql & "1" & ","
                End If
                sSql = sSql & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & "," '商談ステータスコード
                sSql = sSql & "#" & gInfo.uriage_day & "#," '受付年月日
                sSql = sSql & "#" & gInfo.uriage_day & "#," '売上年月日
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.pic_cd) & "," '担当者コード
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.cst_cd) & "," 'お客様コード
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.syuri_kbn_cd) & "," '修理区分コード
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.syuri_naiyou) & "," '修理内容
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_kbn) & "," '商品区分コード
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_maker_cd) & "," 'メーカーコード
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_model) & "," '商品機種
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_type) & "," '商品タイプ
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_clr) & "," '商品カラー
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_year) & "," '年式
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.hm_model) & "," '社内機種
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.hm_type) & "," '社内タイプ
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.hm_hes) & "," 'HES名
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_ted) & "," '排気量
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_rgtarea) & "," '登録番号(地区)
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_rgtkana) & "," '登録番号(かな)
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_rgtno) & "," '登録番号(番号)
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & "," 'フレームナンバーHEAD
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_frmno) & "," 'フレームナンバー
                If gInfo.gds_rgtfstdate = vbNullString Then
                    sSql &= "NULL,"
                Else
                    sSql = sSql & "#" & Format6(gInfo.gds_rgtfstdate, "YYYY/MM/DD") & "#," '初年度登録年月日
                End If
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_milarge) & "," '走行距離
                If gInfo.gds_motlmt = vbNullString Then
                    sSql &= "NULL,"
                Else
                    sSql = sSql & "#" & Format6(gInfo.gds_motlmt, "YYYY/MM/DD") & "#," '車検期限
                End If
                If gInfo.gds_chkdate = vbNullString Then
                    sSql &= "NULL,"
                Else
                    sSql = sSql & "#" & Format6(gInfo.gds_chkdate, "YYYY/MM/DD") & "#," '次回点検年月日
                End If

                sSql = sSql & CDec(gInfo.mny_total) & "," '請求額
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql = sSql & gInfo.mny_NTaxKazei_sum & "," '課税対象合計(税抜)
                sSql = sSql & gInfo.mny_hikazei_sum & "," '非課税対象合計
                sSql = sSql & gInfo.mny_syouhi_zei & "," '消費税
                sSql = sSql & gInfo.mny_NTaxBuhin & "," '部品代(税抜)
                sSql = sSql & gInfo.mny_NTaxYouhin & "," '用品代(税抜)
                sSql = sSql & gInfo.mny_NTaxYusi & "," '油脂代(税抜)
                sSql = sSql & gInfo.mny_NTaxKoutin & "," '工賃計(税抜)
                sSql = sSql & gInfo.mny_NTaxA_buyouhin & "," '部用品合計(課税)(税抜)
                sSql = sSql & gInfo.mny_NTaxA_touroku & "," '登録諸費用(課税)(税抜)
                sSql = sSql & gInfo.mny_NTaxA_tyousei & "," '調整額(課税)(税抜)
                sSql = sSql & gInfo.mny_B_buyouhin & "," '部用品合計(非課税)
                sSql = sSql & gInfo.mny_B_touroku & "," '登録諸費用(非課税)
                sSql = sSql & ZZ00_Com.com_convSQL(gInfo.memo) & "," 'メモ
                sSql &= "0," '削除フラグ
                sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#," '最終更新日付
                sSql = sSql & gInfo.mny_TaxTaxAmt & "," '消費税(課税対象合計)
                sSql = sSql & gInfo.mny_TaxParts & "," '消費税(部品代)
                sSql = sSql & gInfo.mny_TaxItem & "," '消費税(用品代)
                sSql = sSql & gInfo.mny_TaxOil & "," '消費税(油脂代)
                sSql = sSql & gInfo.mny_TaxLcharge & "," '消費税(工賃計)
                sSql = sSql & gInfo.mny_TaxPartsItem & "," '消費税(部用品合計)
                sSql = sSql & gInfo.mny_TaxGdsExpstx & "," '消費税(登録諸費用)
                sSql &= gInfo.mny_TaxRprDsct '消費税(調整額)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql &= ")"
                '------------
                'UPDATE文生成
                '------------
            Case cUPDATE
                sSql = "UPDATE TTB_RPRSTD SET "
                If gInfo.siharai_genkin = True Then
                    sSql &= "rpr_qcktypecd='2',"
                Else
                    sSql &= "rpr_qcktypecd='1',"
                End If
                sSql = sSql & "bsn_statcd=" & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & "," '商談ステータスコード
                sSql = sSql & "rpr_sbcdate=#" & gInfo.uriage_day & "#," '受付年月日
                sSql = sSql & "rpr_selldate=#" & gInfo.uriage_day & "#," '売上年月日
                sSql = sSql & "pic_cd=" & ZZ00_Com.com_convSQL(gInfo.pic_cd) & "," '担当者コード
                sSql = sSql & "cst_cd=" & ZZ00_Com.com_convSQL(gInfo.cst_cd) & "," 'お客様コード
                sSql = sSql & "rpr_typecd=" & ZZ00_Com.com_convSQL(gInfo.syuri_kbn_cd) & "," '修理区分コード
                sSql = sSql & "rpr_usedcd=" & ZZ00_Com.com_convSQL(gInfo.syuri_naiyou) & "," '修理内容
                sSql = sSql & "gds_grpcd=" & ZZ00_Com.com_convSQL(gInfo.gds_kbn) & "," '商品区分コード
                sSql = sSql & "make_cd=" & ZZ00_Com.com_convSQL(gInfo.gds_maker_cd) & "," 'メーカーコード
                sSql = sSql & "gds_model=" & ZZ00_Com.com_convSQL(gInfo.gds_model) & "," '商品機種
                sSql = sSql & "gds_type=" & ZZ00_Com.com_convSQL(gInfo.gds_type) & "," '商品タイプ
                sSql = sSql & "gds_clr=" & ZZ00_Com.com_convSQL(gInfo.gds_clr) & "," '商品カラー
                sSql = sSql & "gds_year=" & ZZ00_Com.com_convSQL(gInfo.gds_year) & "," '年式
                sSql = sSql & "hm_model=" & ZZ00_Com.com_convSQL(gInfo.hm_model) & "," '社内機種
                sSql = sSql & "hm_type=" & ZZ00_Com.com_convSQL(gInfo.hm_type) & "," '社内タイプ
                sSql = sSql & "hm_hes=" & ZZ00_Com.com_convSQL(gInfo.hm_hes) & "," 'HES名
                sSql = sSql & "gds_ted=" & ZZ00_Com.com_convSQL(gInfo.gds_ted) & "," '排気量
                sSql = sSql & "gds_rgtarea=" & ZZ00_Com.com_convSQL(gInfo.gds_rgtarea) & "," '登録番号(地区)
                sSql = sSql & "gds_rgtkana=" & ZZ00_Com.com_convSQL(gInfo.gds_rgtkana) & "," '登録番号(かな)
                sSql = sSql & "gds_rgtno=" & ZZ00_Com.com_convSQL(gInfo.gds_rgtno) & "," '登録番号(番号)
                sSql = sSql & "gds_frmhed=" & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & "," 'フレームナンバーHEAD
                sSql = sSql & "gds_frmno=" & ZZ00_Com.com_convSQL(gInfo.gds_frmno) & "," 'フレームナンバー
                If gInfo.gds_rgtfstdate = vbNullString Then
                    sSql &= "gds_rgtfstdate=NULL," '初年度登録年月日
                Else
                    sSql = sSql & "gds_rgtfstdate=#" & Format6(gInfo.gds_rgtfstdate, "YYYY/MM/DD") & "#," '初年度登録年月日
                End If
                sSql = sSql & "gds_mirage=" & ZZ00_Com.com_convSQL(gInfo.gds_milarge) & "," '走行距離
                If gInfo.gds_motlmt = vbNullString Then
                    sSql &= "gds_motlmt=NULL," '車検期限
                Else
                    sSql = sSql & "gds_motlmt=#" & Format6(gInfo.gds_motlmt, "YYYY/MM/DD") & "#," '車検期限
                End If
                If gInfo.gds_chkdate = vbNullString Then
                    sSql &= "gds_chkdate=NULL," '次回点検年月日
                Else
                    sSql = sSql & "gds_chkdate=#" & Format6(gInfo.gds_chkdate, "YYYY/MM/DD") & "#," '次回点検年月日
                End If

                sSql = sSql & "bill_amt=" & CDec(gInfo.mny_total) & "," '請求額
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql = sSql & "tax_amt=" & gInfo.mny_NTaxKazei_sum & "," '課税対象合計(税抜)
                sSql = sSql & "notx_amt=" & gInfo.mny_hikazei_sum & "," '非課税対象合計
                sSql = sSql & "tax=" & gInfo.mny_syouhi_zei & "," '消費税
                sSql = sSql & "parts=" & gInfo.mny_NTaxBuhin & "," '部品代(税抜)
                sSql = sSql & "item=" & gInfo.mny_NTaxYouhin & "," '用品代(税抜)
                sSql = sSql & "oil=" & gInfo.mny_NTaxYusi & "," '油脂代(税抜)
                sSql = sSql & "lcharge=" & gInfo.mny_NTaxKoutin & "," '工賃計(税抜)
                sSql = sSql & "parts_tax=" & gInfo.mny_NTaxA_buyouhin & "," '部用品合計(課税)(税抜)
                sSql = sSql & "gds_expstx_tax=" & gInfo.mny_NTaxA_touroku & "," '登録諸費用(課税)(税抜)
                sSql = sSql & "rpr_dsct=" & gInfo.mny_NTaxA_tyousei & "," '調整額(課税)(税抜)
                sSql = sSql & "parts_notx=" & gInfo.mny_B_buyouhin & "," '部用品合計(非課税)
                sSql = sSql & "gds_expstx_notx=" & gInfo.mny_B_touroku & "," '登録諸費用(非課税)
                sSql = sSql & "gds_memo=" & ZZ00_Com.com_convSQL(gInfo.memo) & "," 'メモ
                sSql &= "del_flg='0'," '削除フラグ
                sSql = sSql & "last_update=#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#," '最終更新日付
                sSql = sSql & "tax_tax_amt=" & gInfo.mny_TaxTaxAmt & "," '消費税額(課税対象合計)
                sSql = sSql & "tax_parts=" & gInfo.mny_TaxParts & "," '消費税額(部品代)
                sSql = sSql & "tax_item=" & gInfo.mny_TaxItem & "," '消費税額(用品代)
                sSql = sSql & "tax_oil=" & gInfo.mny_TaxOil & "," '消費税額(油脂代)
                sSql = sSql & "tax_lcharge=" & gInfo.mny_TaxLcharge & "," '消費税額(工賃計)
                sSql = sSql & "tax_parts_tax=" & gInfo.mny_TaxPartsItem & "," '消費税額(部用品合計)
                sSql = sSql & "tax_gds_expstx_tax=" & gInfo.mny_TaxGdsExpstx & "," '消費税額(登録諸費用)
                sSql = sSql & "tax_rpr_dsct=" & gInfo.mny_TaxRprDsct '消費税額(調整額)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                sSql = sSql & " WHERE bsn_cd =" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Case cDELETE
                sSql = "DELETE FROM TTB_RPRSTD WHERE bsn_cd = " & ZZ00_Com.com_convSQL(sSyodanNo) & ""
        End Select

        '-------
        'SQL実行
        '-------
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   修理商談明細TBLへのインサート処理
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Public Function SyodanMeisaiTBLProcess(ByRef Mode As Short, ByRef sSyodanNo As String) As Object

        Dim Ret As Short '戻り値
        Dim i As Short 'カウンタ
        Dim sSql As String = "" 'SQL
        Dim sNaiyou As String = "" '整備内容
        Dim sBuhinno As String = "" '部品番号
        Dim sBunrui As String = "" '分類
        Dim sSagyou As String = "" '作業
        Dim sTanka As String = "" '単価
        Dim sCount As String = "" '数量
        Dim sKousu As String = "" '工数
        Dim sKoutin As String = "" '工賃
        Dim sKazei As String = "" '課税非課税区分
        '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        Dim sNTax_Tanka As String = "" '単価(税抜)
        Dim sNTax_Koutin As String = "" '工賃(税抜)
        Dim sSyohi_Tanka As String = "" '消費税(単価)
        Dim sSyohi_Koutin As String = "" '消費税(工賃)
        '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        On Error Resume Next
        Err.Clear()

        Select Case Mode
            Case cINSERT
                With grdMeisai
                    For i = 1 To .Rows - 1
                        '-------
                        'SQL生成
                        '-------
                        If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString Then

                            sSql = "INSERT INTO DTB_RPRSTDDTL("
                            sSql &= "bsn_cd,"
                            sSql &= "group_cd,"
                            sSql &= "wrktype_cd,"
                            sSql &= "parts_wrknm,"
                            sSql &= "parts_no,"
                            sSql &= "prc,"
                            sSql &= "cnt,"
                            sSql &= "rpr_amt,"
                            sSql &= "[hour],"
                            sSql &= "lcharge,"
                            sSql &= "tax_typecd,"
                            sSql &= "dsp_num,"
                            sSql &= "del_flg,"
                            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            sSql &= "last_update," '最終更新日付
                            sSql &= "tax_prc," '消費税(単価)
                            sSql &= "tax_lcharge)" '消費税(工賃)
                            sSql &= " VALUES("
                            sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & "," '商談番号
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cBUNRUI)) & "," '分類
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cSAGYOU)) & "," '作業
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cSEIBI_NAIYOU)) & "," '整備内容
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cBUHIN_NO)) & "," '部品番号
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cNTAX_TANKA)) & "," '単価(税抜)
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cCOUNT)) & "," '数量
                            If .TextMatrix(i, cNTAX_TANKA) = vbNullString Or .TextMatrix(i, cCOUNT) = vbNullString Then '小計(税抜)
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(.TextMatrix(i, cNTAX_TANKA)) * CDec(.TextMatrix(i, cCOUNT))) & ","
                            End If
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cKOUSU)) & "," '工数
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cNTAX_KOUTIN)) & "," '工賃(税抜)
                            If .TextMatrix(i, cKAZEI) = "" Then '非課税
                                sSql &= "0,"
                            Else
                                sSql = sSql & .TextMatrix(i, cKAZEI) & ","
                            End If
                            sSql = sSql & i & ","
                            sSql &= "0,"
                            sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#," '最終更新日付
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cSYOHI_TANKA)) & "," '消費税(単価)
                            sSql = sSql & ZZ00_Com.com_convSQL(.TextMatrix(i, cSYOHI_KOUTIN)) & ")" '消費税(工賃)
                            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            '-------
                            'SQL実行
                            '-------
                            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                            If Ret <> SUCCESS Then
                                Return Ret
                            End If
                        End If
                    Next
                End With

            Case cUPDATE
                '-------
                'SQL生成
                '-------
                sSql = "DELETE FROM DTB_RPRSTDDTL WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""

                '-------
                'SQL実行
                '-------
                Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If Ret <> SUCCESS Then
                    Return Ret
                End If

                With grdMeisai

                    For i = .FixedRows To .Rows - 1

                        sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
                        sBuhinno = .TextMatrix(i, cBUHIN_NO)
                        sBunrui = .TextMatrix(i, cBUNRUI)
                        sSagyou = .TextMatrix(i, cSAGYOU)
                        sTanka = .TextMatrix(i, cTANKA)
                        sCount = .TextMatrix(i, cCOUNT)
                        sKousu = .TextMatrix(i, cKOUSU)
                        sKoutin = .TextMatrix(i, cKOUTIN)
                        sKazei = CStr(.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI))
                        '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        sNTax_Tanka = .TextMatrix(i, cNTAX_TANKA) '単価(税抜)
                        sNTax_Koutin = .TextMatrix(i, cNTAX_KOUTIN) '工賃(税抜)
                        sSyohi_Tanka = .TextMatrix(i, cSYOHI_TANKA) '消費税(単価)
                        sSyohi_Koutin = .TextMatrix(i, cSYOHI_KOUTIN) '消費税(工賃)
                        '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                        If sNaiyou <> vbNullString Or sBuhinno <> vbNullString Or sBunrui <> vbNullString Or sSagyou <> vbNullString Or sTanka <> vbNullString Or sCount <> vbNullString Or sKousu <> vbNullString Or sKoutin <> vbNullString Then

                            '-------
                            'SQL生成
                            '-------
                            sSql = "INSERT INTO DTB_RPRSTDDTL("
                            sSql &= "bsn_cd,"
                            sSql &= "group_cd,"
                            sSql &= "wrktype_cd,"
                            sSql &= "parts_wrknm,"
                            sSql &= "parts_no,"
                            sSql &= "prc,"
                            sSql &= "cnt,"
                            sSql &= "rpr_amt,"
                            sSql &= "[hour],"
                            sSql &= "lcharge,"
                            sSql &= "tax_typecd,"
                            sSql &= "dsp_num,"
                            sSql &= "del_flg,"
                            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            '                        sSql = sSql & "last_update)"
                            sSql &= "last_update," '最終更新日付
                            sSql &= "tax_prc," '消費税(単価)
                            sSql &= "tax_lcharge)" '消費税(工賃)
                            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            sSql &= " VALUES("
                            sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & ","
                            sSql = sSql & ZZ00_Com.com_convSQL(sBunrui) & ","
                            sSql = sSql & ZZ00_Com.com_convSQL(sSagyou) & ","
                            sSql = sSql & ZZ00_Com.com_convSQL(sNaiyou) & ","
                            sSql = sSql & ZZ00_Com.com_convSQL(sBuhinno) & ","
                            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            '単価(税抜)
                            If sNTax_Tanka = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sNTax_Tanka)) & ","
                            End If
                            '数量
                            If sCount = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sCount)) & ","
                            End If
                            '小計(税抜)
                            If sNTax_Tanka = vbNullString Or sCount = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & CDec(sNTax_Tanka) * CDec(sCount) & ","
                            End If
                            '工数
                            If sKousu = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sKousu)) & ","
                            End If
                            '工賃(税抜)
                            If sNTax_Koutin = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sNTax_Koutin)) & ","
                            End If
                            '非課税
                            If .TextMatrix(i, cKAZEI) = "" Then
                                sSql &= "0,"
                            Else
                                sSql = sSql & .TextMatrix(i, cKAZEI) & ","
                            End If
                            sSql = sSql & i & ","
                            sSql &= "0,"
                            '最終更新日付
                            sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#,"
                            '消費税(単価)
                            If sSyohi_Tanka = vbNullString Then
                                sSql &= "NULL,"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sSyohi_Tanka)) & ","
                            End If
                            '消費税(工賃)
                            If sSyohi_Koutin = vbNullString Then
                                sSql &= "NULL)"
                            Else
                                sSql = sSql & ZZ00_Com.com_convSQL(CDec(sSyohi_Koutin)) & ")"
                            End If
                            '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                            '-------
                            'SQL実行
                            '-------
                            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                            If Ret <> SUCCESS Then
                                Return Ret
                            End If
                        End If
                    Next
                End With

            Case cDELETE
                '-------
                'SQL生成
                '-------
                sSql = "DELETE FROM DTB_RPRSTDDTL WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""

                '-------
                'SQL実行
                '-------
                Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If Ret <> SUCCESS Then
                    Return Ret
                End If

        End Select

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   接触履歴TBLおよび車両履歴TBLの更新を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2004/12/17     修正 SAGARA Ver4.0対応(調整項目3)
    '   2005/01/13     修正 SAGARA Ver4.0対応(調整項目a1)
    '   2005/01/28     修正 SAGARA Ver4.0対応(調整項目3)
    '--------------------------------------
    Public Function RirekiTBLProcess(ByRef Mode As Short, ByRef sSyodanNo As String) As Short

        Dim Ret As Short '戻り値
        Dim ret1 As Short '戻り値
        Dim ret2 As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim SessyokuRNo As String = "" '接触履歴番号
        Dim SyaryouRno As String = "" '車両履歴番号
        Dim str As String = "" '接触内容と履歴内容の格納用

        On Error Resume Next
        Err.Clear()

        Select Case Mode
            Case cINSERT

                '------------
                '車両情報検索
                '------------
                '********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
                sSql = "SELECT * FROM TTB_GDSINF WHERE"
                sSql = sSql & " gds_frmhed=" & ZZ00_Com.com_convSQL(gInfo.gds_frmhed)
                sSql = sSql & " AND gds_frmno=" & ZZ00_Com.com_convSQL(gInfo.gds_frmno)
                '********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
                Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If Ret = cERROTHER Or ret2 = cLOCK Then
                    Return Ret
                End If

                If Ret = cNODATA Then
                    If gWK_CstCD <> "99999999999" Then
                        '--------------
                        '接触履歴INSERT
                        '--------------
                        Ret = SessyokuRirekiTBLInsert(sSyodanNo, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If
                    End If
                Else
                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    'お客様ｺｰﾄﾞが｢上様｣以外の場合、接触履歴を作成する。
                    If gWK_CstCD <> "99999999999" Then
                        '--------------
                        '接触履歴INSERT
                        '--------------
                        Ret = SessyokuRirekiTBLInsert(sSyodanNo, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If
                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '--------------
                    '車両履歴INSERT
                    '--------------
                    Ret = SyaryouRirekiTBLInsert(sSyodanNo, Mode)
                    If Ret <> SUCCESS Then
                        Return Ret
                    End If
                End If
            Case cUPDATE
                '------------
                '車両履歴検索
                '------------
                sSql = "SELECT * FROM HTB_GDSHST WHERE"
                sSql = sSql & " bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
                sSql = sSql & " AND bsn_statcd=" & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & ""
                ret1 = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If ret1 = cERROTHER Or ret1 = cLOCK Then
                    Return Ret
                End If

                '------------
                '車両情報検索
                '------------
                sSql = "SELECT * FROM TTB_GDSINF WHERE"
                sSql = sSql & " gds_frmhed=" & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & ""
                sSql = sSql & " AND gds_frmno=" & ZZ00_Com.com_convSQL(gInfo.gds_frmno) & ""
                ret2 = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If ret2 = cERROTHER Or ret2 = cLOCK Then
                    Return Ret
                End If

                '----------------
                '対象テーブル判定
                '----------------
                If ret1 = cNODATA And ret2 = cNODATA Then '車両履歴:無 車両情報:無
                    '--------------
                    '接触履歴UPDATE
                    '--------------
                    If gWK_CstCD <> "99999999999" Then

                        '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        str = "クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
                        '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                        '履歴内容が60桁以上であれば60桁にする
                        If Len6(str) > 60 Then
                            str = Mid(str, 1, 60)
                        End If

                        '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                        '接触履歴TBL追加・更新選択処理
                        Ret = makRecordCntHst(sSyodanNo, str, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If

                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                ElseIf ret1 = cNODATA And ret2 = SUCCESS Then '車両履歴:無 車両情報:有
                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    ''******************************<<↓↓ EDIT-START 2001/11/15 三戸 ↓↓>>******************************
                    ''******************************<<↑↑ EDIT-E N D 2001/11/15 三戸 ↑↑>>******************************

                    '--------------
                    '接触履歴UPDATE
                    '--------------
                    If gWK_CstCD <> "99999999999" Then

                        '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        str = "クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
                        '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                        '履歴内容が60桁以上であれば60桁にする
                        If Len6(str) > 60 Then
                            str = Mid(str, 1, 60)
                        End If

                        '接触履歴TBL追加・更新選択処理
                        Ret = makRecordCntHst(sSyodanNo, str, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If

                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END Ver4.0対応（調整項目３：最終接触日検索） >>********

                    '--------------
                    '車両履歴INSERT
                    '--------------
                    '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>**********
                    Ret = SyaryouRirekiTBLInsert(sSyodanNo, cINSERT)
                    '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>**********

                    If Ret <> SUCCESS Then
                        Return Ret
                    End If

                ElseIf ret1 = SUCCESS And ret2 = cNODATA Then '車両履歴:有 車両情報:無
                    '--------------
                    '車両履歴DELETE
                    '--------------
                    sSql = "DELETE FROM HTB_GDSHST WHERE"
                    '******************************<<↓↓ EDIT-START 2001/11/15 三戸 ↓↓>>******************************

                    sSql = sSql & " bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & " AND "
                    '******************************<<↑↑ EDIT-E N D 2001/11/15 三戸 ↑↑>>******************************
                    sSql = sSql & " bsn_statcd=" & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & ""
                    Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                    If Ret <> SUCCESS Then
                        Return Ret
                    End If

                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********

                    '--------------
                    '接触履歴UPDATE
                    '--------------
                    If gWK_CstCD <> "99999999999" Then

                        '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        str = "クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
                        '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                        '履歴内容が60桁以上であれば60桁にする
                        If Len6(str) > 60 Then
                            str = Mid(str, 1, 60)
                        End If

                        '接触履歴TBL追加・更新選択処理
                        Ret = makRecordCntHst(sSyodanNo, str, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If

                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END Ver4.0対応（調整項目３：最終接触日検索） >>********

                ElseIf ret1 = SUCCESS And ret2 = SUCCESS Then '車両履歴:有 車両情報:有
                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '--------------
                    '接触履歴UPDATE
                    '--------------
                    If gWK_CstCD <> "99999999999" Then

                        '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                        str = "クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
                        '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                        '履歴内容が60桁以上であれば60桁にする
                        If Len6(str) > 60 Then
                            str = Mid(str, 1, 60)
                        End If

                        '接触履歴TBL追加・更新選択処理
                        Ret = makRecordCntHst(sSyodanNo, str, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If

                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END Ver4.0対応（調整項目３：最終接触日検索） >>********

                    '--------------
                    '車両履歴UPDATE
                    '--------------
                    '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                    str = grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
                    '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

                    '履歴内容が60桁以上であれば60桁にする
                    If Len6(str) > 60 Then
                        str = Mid(str, 1, 60)
                    End If

                    '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>**********
                    sSql = "UPDATE HTB_GDSHST SET gds_frmhed=" & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & ","
                    sSql = sSql & "gds_frmno=" & ZZ00_Com.com_convSQL(gInfo.gds_frmno) & ","
                    sSql = sSql & "gds_hstdate=#" & Format6(gInfo.uriage_day, "YYYY/MM/DD") & "#,"
                    sSql = sSql & "gds_mdltypenm=" & ZZ00_Com.com_convSQL(gInfo.gds_model & " " & gInfo.gds_type) & ","
                    sSql = sSql & "gds_milarge=" & ZZ00_Com.com_convSQL(gInfo.gds_milarge) & ","
                    sSql = sSql & "gds_hsttype=" & ZZ00_Com.com_convSQL(drpSyriKbn.Text) & ","
                    sSql = sSql & "gds_hst=" & ZZ00_Com.com_convSQL(str) & ","
                    sSql = sSql & "last_update =#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#"
                    '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>**********

                    sSql = sSql & " WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
                    Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                    If Ret = cERROTHER Or ret2 = cLOCK Then
                        Return Ret
                    End If
                Else
                    Return Ret
                End If

            Case cDELETE
                '------------
                '車両履歴検索
                '------------
                sSql = "SELECT * FROM HTB_GDSHST WHERE"
                sSql = sSql & " bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
                sSql = sSql & " AND bsn_statcd=" & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & ""
                Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                If Ret = cERROTHER Or Ret = cLOCK Then
                    Return Ret
                End If

                If Ret = cNODATA Then
                    '********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '--------------
                    '接触履歴INSERT
                    '--------------
                    If gWK_CstCD <> "99999999999" Then
                        Ret = SessyokuRirekiTBLInsert(sSyodanNo, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If
                    End If
                    '********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                Else
                    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
                    '--------------
                    '接触履歴INSERT
                    '--------------
                    If gWK_CstCD <> "99999999999" Then
                        Ret = SessyokuRirekiTBLInsert(sSyodanNo, Mode)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If
                    End If
                    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

                    '--------------
                    '車両履歴INSERT
                    '--------------
                    Ret = SyaryouRirekiTBLInsert(sSyodanNo, Mode)
                    If Ret <> SUCCESS Then
                        Return Ret
                    End If
                End If
        End Select

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   接触履歴TBLの追加を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/13     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Function SessyokuRirekiTBLInsert(ByRef sSyodanNo As String, ByRef Mode As Short) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim str As Object = Nothing '接触履歴内容
        Dim SessyokuRNo As String = "" '接触履歴番号

        On Error Resume Next
        Err.Clear()

        '-------------------
        '最大接触履歴番号取得
        '-------------------
        sSql = "SELECT MAX(cnthst_cd) FROM HTB_CNTHST"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        If IsNull6(rs.Fields(0).Value) = True Then
            SessyokuRNo = "0000000000"
        Else
            SessyokuRNo = Format6(ChangeNumber(ByVal6(rs.Fields(0).Value)) + 1, "0000000000")
        End If

        '------------
        '履歴内容設定
        '------------
        If Mode = cINSERT Or Mode = cUPDATE Then
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            str = "クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        Else

            '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>**********
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            str = "売上取消 クイック " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>**********

        End If

        '**********<<↓↓　新規追加開始　2001/11/30　三戸　↓↓>>**********
        '履歴内容が60桁以上であれば60桁にする
        If Len6(str) > 60 Then
            str = Mid(str, 1, 60)
        End If
        '**********<<↑↑　新規追加終了　2001/11/30　三戸　↑↑>>**********

        '------------
        '接触履歴追加
        '------------
        sSql = "INSERT INTO HTB_CNTHST("
        sSql &= "cnthst_cd,"
        sSql &= "cst_cd,"
        sSql &= "cst_cntdate,"
        sSql &= "cntcause,"
        sSql &= "bsn_cd,"
        sSql &= "bsn_statcd,"
        sSql &= "del_flg,"
        sSql &= "cntrgt_typecd,"
        sSql &= "last_update)"
        sSql &= " VALUES("
        sSql = sSql & ZZ00_Com.com_convSQL(SessyokuRNo) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(gInfo.cst_cd) & ","
        sSql = sSql & "#" & gInfo.uriage_day & "#,"
        sSql = sSql & ZZ00_Com.com_convSQL(str) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & ","
        sSql &= "0,"
        sSql &= "'1',"
        sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#)"

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   車両履歴TBLの追加を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Function SyaryouRirekiTBLInsert(ByRef sSyodanNo As String, ByRef Mode As Short) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim str As Object = Nothing '車両履歴内容
        Dim SyaryouRno As String = "" '車両履歴番号

        On Error Resume Next
        Err.Clear()

        '-------------------
        '最大車両履歴番号取得
        '-------------------
        sSql = "SELECT MAX(gds_hstcd) FROM HTB_GDSHST"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        If IsNull6(rs.Fields(0).Value) = True Then
            SyaryouRno = "0000000000"
        Else

            '***************<<↓↓修正開始　2001/12/11　三戸↓↓>>***************
            SyaryouRno = Format6(CDec(rs.Fields(0).Value) + 1, "0000000000")
            '***************<<↑↑修正終了　2001/12/11　三戸↑↑>>***************

        End If

        '------------
        '履歴内容設定
        '------------
        If Mode = cINSERT Then
            str = grdMeisai.TextMatrix(1, 0)
        Else

            '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>**********
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            str = "売上取消 " & grdMeisai.TextMatrix(1, cSEIBI_NAIYOU)
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>**********

        End If

        '**********<<↓↓　新規追加開始　2001/11/30　三戸　↓↓>>**********
        '履歴内容が60桁以上であれば60桁にする
        If Len6(str) > 60 Then
            str = Mid(str, 1, 60)
        End If
        '**********<<↑↑　新規追加終了　2001/11/30　三戸　↑↑>>**********

        '------------
        '車両履歴追加
        '------------
        sSql = "INSERT INTO HTB_GDSHST("
        sSql &= "gds_hstcd,"
        sSql &= "gds_frmhed,"
        sSql &= "gds_frmno,"
        sSql &= "gds_hstdate,"
        sSql &= "gds_mdltypenm,"
        sSql &= "gds_milarge,"
        sSql &= "gds_hsttype,"
        sSql &= "gds_hst,"
        sSql &= "bsn_cd,"
        sSql &= "bsn_statcd,"
        sSql &= "hstrgt_typecd,"
        sSql &= "cntrgt_typecd,"
        sSql &= "del_flg,"
        sSql &= "last_update)"
        sSql &= " VALUES("
        sSql = sSql & ZZ00_Com.com_convSQL(SyaryouRno) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_frmno) & ","
        sSql = sSql & "#" & gInfo.uriage_day & "#,"
        '********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
        '' ''**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>*********
        '' ''**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>*********
        sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_model & " " & gInfo.gds_type) & ","
        '********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********

        sSql = sSql & ZZ00_Com.com_convSQL(gInfo.gds_milarge) & ","

        '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>*********
        sSql = sSql & ZZ00_Com.com_convSQL(drpSyriKbn.Text) & ","
        '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>*********

        sSql = sSql & ZZ00_Com.com_convSQL(str) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & ","
        sSql = sSql & ZZ00_Com.com_convSQL(cSTATUS_URIAGE) & ","

        '**********<<↓↓　故障修正開始　2001/11/30　三戸　↓↓>>*********
        sSql &= "'0'," '-----履歴区分コードは0(その他)に設定する。
        '**********<<↑↑　故障修正終了　2001/11/30　三戸　↑↑>>*********
        sSql &= "'1',"
        sSql &= "0,"
        sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#)"

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   取引管理TBL、預り金ＢTBL、入金管理TBLの追加・更新・削除を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2005/01/12     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Public Function MoneyTBLProcess(ByRef Mode As Short, ByRef sSyodanNo As String) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim iKidou As Short 'TrdInfプロセス呼出回数
        Dim status As String = "" '現在のステータス
        Dim str As String = "" '作業用
        Dim i As Short 'かうんた
        Dim meisai As String = "" 'さぎょうめいさい１ぎょうめ
        Dim Tanka As Decimal 'たんか

        On Error Resume Next
        Err.Clear()

        iKidou = 0

        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_S /////
        '--------------
        '取引管理TBL処理
        '--------------
        '削除
        If Mode = cUPDATE Or Mode = cDELETE Then
            sSql = "DELETE FROM TTB_TRDINFMNG WHERE chk_no=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> SUCCESS Then
                Return Ret 'FAILURE返却
            End If
        End If

        '追加
        If Mode = cINSERT Or Mode = cUPDATE Then

            If Mode = cUPDATE Then
                status = cSTATUS_URIAGE
            Else
                status = "0"
            End If

            '消費税有
            '********<< 2023/08/31 kawachi S（インボイス対応） >>********
            Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 2111, gInfo.mny_syouhi_zei, iKidou)
            If Ret <> SUCCESS Then
                Return Ret
            End If
            iKidou += 1
            '********<< 2023/08/31 kawachi E（インボイス対応） >>********
            '部品売上/用品売上有
            If gInfo.mny_buhin <> 0 Or gInfo.mny_youhin <> 0 Then

                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4041, (gInfo.mny_NTaxBuhin + gInfo.mny_NTaxYouhin), iKidou)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '油脂売上有
            If gInfo.mny_yusi <> 0 Then
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4051, gInfo.mny_NTaxYusi, iKidou)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '工賃売上有
            If gInfo.mny_koutin <> 0 Then
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4061, gInfo.mny_NTaxKoutin, iKidou)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '登録諸費用Ａ有
            '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            If gInfo.mny_A_touroku <> 0 Then
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4071, gInfo.mny_NTaxA_touroku, iKidou)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '登録諸費用Ｂ有
            If gInfo.mny_B_touroku <> 0 Then
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4072, gInfo.mny_B_touroku, iKidou)
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '調整額有
            If gInfo.mny_A_tyousei <> 0 Then
                '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 4212, gInfo.mny_NTaxA_tyousei, iKidou)
                '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '請求金額有
            If gInfo.mny_total <> 0 Then
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 1031, CDec(gInfo.mny_total), 0, 0, iKidou)
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '借方：請求金額有 and 現金売上
            If gInfo.mny_total <> 0 And gInfo.siharai_genkin = True Then
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 0, 0, 1031, CDec(gInfo.mny_total), iKidou)
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
            '借方：請求金額有 and 現金売上
            If gInfo.mny_total <> 0 And gInfo.siharai_genkin = True Then
                Ret = TrdInfProcess(SysDB, ZZ00_Com, CDate6(gInfo.uriage_day), gInfo.cst_cd, gInfo.pic_cd, sSyodanNo, status, cSTATUS_URIAGE, gUpdateTime, 1011, CDec(gInfo.mny_total), 0, 0, iKidou)
                If Ret <> SUCCESS Then
                    Return Ret
                End If
                iKidou += 1
            End If
        End If
        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_E /////

        '-----------
        '預り金ＢTBL
        '-----------
        '削除
        If Mode = cUPDATE Or Mode = cDELETE Then
            sSql = "DELETE FROM TTB_DPTMNG WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> SUCCESS Then
                Return Ret
            End If
        End If

        '追加
        If (Mode = cINSERT Or Mode = cUPDATE) And gInfo.mny_B_touroku <> 0 Then

            With grdMeisai

                For i = 1 To .Rows - 1
                    If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString AndAlso .TextMatrix(i, cBUNRUI) = cBUNRUI_SYOHIYOU_B Then

                        meisai = CStr(.TextMatrix(i, cSEIBI_NAIYOU))
                        Tanka = CDec(.TextMatrix(i, cTANKA))

                        '----------------
                        '最大管理番号取得
                        '----------------
                        sSql = "SELECT MAX(dptmng_cd) FROM TTB_DPTMNG"
                        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                        Select Case Ret
                            Case cLOCK, cERROTHER
                                Return Ret
                        End Select
                        If IsNull6(rs.Fields(0).Value) = True Then
                            str = "0000000000"
                        Else

                            '********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
                            str = Format6(CDec(rs.Fields(0).Value) + 1, "0000000000")
                            '********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************

                        End If

                        '-------
                        'INSERT
                        '-------
                        sSql = "INSERT INTO TTB_DPTMNG"
                        sSql &= "(dptmng_cd,cst_cd,dpt_date,bsn_cd,dpt_nm,dpt_amt,del_flg,last_update) VALUES( "
                        sSql = sSql & "" & ZZ00_Com.com_convSQL(str) & ","
                        sSql = sSql & "" & ZZ00_Com.com_convSQL(gInfo.cst_cd) & ","
                        sSql = sSql & "#" & Format6(gInfo.uriage_day, "YYYY/MM/DD") & "#,"
                        sSql = sSql & "" & ZZ00_Com.com_convSQL(sSyodanNo) & ","
                        sSql = sSql & "" & ZZ00_Com.com_convSQL(meisai) & ","
                        sSql = sSql & Tanka & ","
                        sSql &= "0,"
                        sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#)"
                        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
                        If Ret <> SUCCESS Then
                            Return Ret
                        End If
                    End If
                Next

            End With
        End If

        '--------
        '入金管理
        '--------
        '削除
        If Mode = cUPDATE Or Mode = cDELETE Then
            sSql = "DELETE FROM TTB_PAYMNG WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> SUCCESS Then
                Return Ret
            End If
        End If

        '追加
        If (Mode = cINSERT Or Mode = cUPDATE) And gInfo.siharai_genkin = True Then

            '----------------
            '最大管理番号取得
            '----------------
            sSql = "SELECT MAX(paymng_cd) FROM TTB_PAYMNG"
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            Select Case Ret
                Case cLOCK, cERROTHER
                    Return Ret
            End Select
            If IsNull6(rs.Fields(0).Value) = True Then
                str = "N000000010"
            Else

                '********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
                str = Format6(Fix(CDec(Mid(CStr(rs.Fields(0).Value), 2, 10)) / 10) * 10 + 10, "000000000")
                '********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************

                str = "N" & str
            End If

            '-------
            'INSERT
            '-------
            sSql = "INSERT INTO TTB_PAYMNG"
            sSql &= "(paymng_cd,cst_cd,check_no,bsn_cd,pay_date,pay_adv,pay_cash,"
            sSql &= "pay_crdt,pay_trd,pay_oth,pay_disc,pay_sumamt,del_flg,last_update) VALUES( "
            sSql = sSql & "" & ZZ00_Com.com_convSQL(str) & ","
            sSql = sSql & "" & ZZ00_Com.com_convSQL(gInfo.cst_cd) & ","
            sSql &= "NULL,"
            sSql = sSql & "" & ZZ00_Com.com_convSQL(sSyodanNo) & ","
            sSql = sSql & "#" & Format6(gInfo.uriage_day, "YYYY/MM/DD") & "#,"
            sSql &= "0,"
            sSql = sSql & gInfo.mny_total & ","
            sSql &= "0,"
            sSql &= "0,"
            sSql &= "0,"
            sSql &= "0,"
            sSql = sSql & gInfo.mny_total & ","
            sSql &= "0,"
            sSql = sSql & "#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#)"
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> SUCCESS Then
                Return Ret
            End If
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   お客様情報基本TBLの更新を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Public Function CstTBLProcess() As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL
        Dim sSeikyuYM As String = "" '請求済年月
        Dim sSeikyuD As String = "" '請求済日
        Dim sUriageYM As String = "" '売上年月
        Dim sUriageD As String = "" '売上日
        Dim sSeikyuYMD As Object = Nothing '請求済年月日

        On Error Resume Next
        Err.Clear()

        '---------------
        '請求済年月日取得
        '---------------
        sSql = "SELECT bill_out,cst_billday FROM TTB_CSTSTD WHERE cst_cd=" & ZZ00_Com.com_convSQL(gInfo.cst_cd) & ""
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        If IsNull6(rs.Fields(0).Value) = True Then
            sSeikyuYMD = "999999"
        Else
            sSeikyuYMD = CStr(rs.Fields(0).Value)
        End If
        '--------------
        '請求年月日編集
        '--------------
        If IsNull6(rs.Fields(0).Value) Then
            sSeikyuYM = "999999"
        Else
            sSeikyuYM = CStr(rs.Fields(0).Value)
        End If

        '---------------
        '請求書締切日編集
        '---------------
        If IsNull6(rs.Fields(1).Value) Then
            sSeikyuD = "00"
        Else
            sSeikyuD = CStr(Format6(CShort(rs.Fields(1).Value), "00"))
        End If

        '--------------
        '売上日設定編集
        '--------------
        sUriageYM = Format6(CDate6(gInfo.uriage_day), "YYYYMM")
        sUriageD = Format6(CDate6(gInfo.uriage_day), "DD")

        '-------------
        '請求書締切変更
        '-------------
        If sSeikyuYM > sUriageYM And sSeikyuD >= sUriageD Then
            sSeikyuYMD = CStr(VB.Left(gInfo.uriage_day, 4)) & CStr(Mid(gInfo.uriage_day, 6, 2) - 1)
        End If

        If sSeikyuYM > sUriageYM And sSeikyuD < sUriageD Then
            sSeikyuYMD = Format6(CDate6(gInfo.uriage_day), "YYYYMM")
        End If

        '-----------------
        'お客様基本TBL更新
        '-----------------
        sSql = "UPDATE TTB_CSTSTD SET"
        sSql = sSql & " bill_out=" & ZZ00_Com.com_convSQL(sSeikyuYMD) & ","
        sSql = sSql & " last_update=#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret <> SUCCESS Then
            Return Ret
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   取引管理TBLの書き込みおよび削除を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   SysDB       システムDBコネクションオブジェクト
    '   com         共通関数オブジェクト
    '   dUriage     売上日
    '   sCstCD      お客様コード
    '   lPicCD      担当者コード
    '   sBsbCD      商談番号
    '   sStatusNow  現在ステータス
    '   sStatusNxt  遷移先ステータス
    '   dLstUpDate  最終更新日時
    '   lBuyCrdCD   借方勘定項目コード
    '   lBuyCrdAmt  借方金額
    '   lSlsCrdCD   貸方勘定項目コード
    '   lSlsCrdAmt  貸方金額
    '   iKidou      起動回数：初回(0) 初回以外(0以外)
    '返り値
    '   0：成功 or レコード無
    '   2：Lock失敗
    '   3：その他エラー
    '履歴
    '   2001/10/25     新規作成
    '   2023/ 8/24     取引管理TBLに課税対象合計と非課税対象合計を追加したのでそれに応じて修正
    '--------------------------------------
    Private Function TrdInfProcess(ByRef SysDB As ADODB.Connection, ByRef zz00com As Object, ByRef dUriage As Date, ByRef sCstCD As String, ByRef sPicCD As String, ByRef sBsbCD As String, ByRef sStatusNow As String, ByRef sStatusNxt As String, ByRef dlstupdate As Date, ByRef lBuyCrdCD As Integer, ByRef lBuyCrdAmt As Decimal, ByRef lSlsCrdCD As Integer, ByRef lSlsCrdAmt As Decimal, ByRef iKidou As Short) As Short

        Dim Ret As Short '戻り値
        Dim sSql As String = "" 'SQL文字列
        Dim rs As ADODB.Recordset 'レコードセット
        Dim trdmng_cd As String = "" '取引管理番号
        Dim strMyBuyCrdCd As String = "" '借方勘定科目コード
        Dim strMyBuyCrdAmt As String = "" '借方金額
        Dim strMySlsCrdCd As String = "" '貸方勘定科目コード
        Dim strMySlsCrdAmt As String = "" '貸方金額

        On Error Resume Next
        Err.Clear()

        'ＤＢに更新する勘定科目コード、金額を設定する（設定しない項目にはＮＵＬＬを設定する）
        If lBuyCrdCD = 0 Then
            strMyBuyCrdCd = "NULL"
            strMyBuyCrdAmt = "NULL"
            strMySlsCrdCd = ZZ00_Com.com_convSQL(lSlsCrdCD)
            strMySlsCrdAmt = ZZ00_Com.com_convSQL(lSlsCrdAmt)
        Else
            strMyBuyCrdCd = ZZ00_Com.com_convSQL(lBuyCrdCD)
            strMyBuyCrdAmt = ZZ00_Com.com_convSQL(lBuyCrdAmt)
            strMySlsCrdCd = "NULL"
            strMySlsCrdAmt = "NULL"
        End If

        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_S /////
        '/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_E /////

        '-------------------
        '最大取引管理番号取得
        '-------------------
        If CInt(sStatusNxt) - CInt(sStatusNow) >= 0 Then
            sSql = "SELECT MAX(CLNG(trdmng_cd)) FROM TTB_TRDINFMNG"
            Ret = zz00com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> 0 Then
                Return Ret 'FAILURE返却
            End If

            If IsNull6(rs.Fields(0).Value) = True Then
                trdmng_cd = "0000000000"
            Else

                '********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
                trdmng_cd = Format6(Fix(CDec(rs.Fields(0).Value) / 10) * 10 + 10, "0000000000")
                '********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************

            End If

            sSql = "INSERT INTO TTB_TRDINFMNG"

            '************************ << ↓↓EDIT-START 2001/11/14 三戸 >> ************************

            sSql &= "(trdmng_cd,trd_date,cst_cd,buycrd_cd,buycrd_amt,slscrd_cd,slscrd_amt,chk_no,mng_date,spr1,last_update, kazei_amt, taxfree_amt)"

            sSql &= " VALUES("
            sSql = sSql & "" & ZZ00_Com.com_convSQL(trdmng_cd) & ","
            sSql = sSql & "#" & Format6(dUriage, "YYYY/MM/DD") & "#,"
            sSql = sSql & ZZ00_Com.com_convSQL(sCstCD) & ","
            sSql = sSql & strMyBuyCrdCd & ","
            sSql = sSql & strMyBuyCrdAmt & ","
            sSql = sSql & strMySlsCrdCd & ","
            sSql = sSql & strMySlsCrdAmt & ","
            sSql = sSql & ZZ00_Com.com_convSQL(sBsbCD) & ","
            sSql = sSql & "'" & Format6(dUriage, "YYYYMM") & "',"

            sSql &= "'0'," '-----予備項目１

            '************************ << ↑↑EDIT-E N D 2001/11/14 三戸 >> ************************

            '******< 2023/08/24 WATANABE-START (インボイス対応) >******
            '貸方勘定項目コードが2111の場合のみSQLの最後に課税対象合計と非課税対象合計を設定できるように修正
            sSql = sSql & "#" & Format6(dlstupdate, "YYYY/MM/DD HH:NN:SS") & "#,"
            If ChangeNumber(ByVal6(lSlsCrdCD)) = 2111 Then

                sSql = sSql & ChangeNumber(ByVal6(imnumMoney10.Value)) & ","
                sSql = sSql & ChangeNumber(ByVal6(imnumMoney11.Value)) & ")"
            Else
                sSql &= "0,"
                sSql &= "0)"
            End If
            '******< 2023/08/24 WATANABE-START (インボイス対応) >******

            Ret = zz00com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> 0 Then
                Return Ret 'FAILURE返却
            End If

        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatJKTenken_Change() Handles imdatJkTenken.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '日付入力後は次の項目へフォーカスを移す
        If imdatJkTenken.Tag <> "" Then
            If IsDate6(imdatJkTenken.Text) Then
                My.Computer.Keyboard.SendKeys("{TAB}")
                imdatJkTenken.Tag = ""
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imdatJkTenken_GotFocus() Handles imdatJkTenken.GotFocus

        On Error Resume Next
        Err.Clear()

        imdatJkTenken.Tag = "Next"

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatJkTenken_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatJkTenken.KeyPress

        On Error Resume Next
        Err.Clear()

        If imdatJkTenken.Tag <> "" Then
            If IsDate6(imdatJkTenken.Text) Then
                If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                    e.KeyChar = Chr(0)
                    My.Computer.Keyboard.SendKeys("{TAB}")
                    imdatJkTenken.Tag = ""
                End If
            End If
        End If

    End Sub

    Private Sub imdatJkTenken_LostFocus() Handles imdatJkTenken.LostFocus

        On Error Resume Next
        Err.Clear()

        imdatJkTenken.Tag = ""

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatSyaken_Change() Handles imdatSyaken.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '日付入力後は次の項目へフォーカスを移す
        If imdatSyaken.Tag <> "" Then
            If IsDate6(imdatSyaken.Text) Then
                My.Computer.Keyboard.SendKeys("{TAB}")
                imdatSyaken.Tag = ""
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imdatSyaken_GotFocus() Handles imdatSyaken.GotFocus

        On Error Resume Next
        Err.Clear()

        imdatSyaken.Tag = "Next"

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatSyaken_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatSyaken.KeyPress

        On Error Resume Next
        Err.Clear()

        If imdatSyaken.Tag <> "" Then
            If IsDate6(imdatSyaken.Text) Then
                If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                    e.KeyChar = Chr(0)
                    My.Computer.Keyboard.SendKeys("{TAB}")
                    imdatSyaken.Tag = ""
                End If
            End If
        End If

    End Sub

    Private Sub imdatSyaken_LostFocus() Handles imdatSyaken.LostFocus

        On Error Resume Next
        Err.Clear()

        imdatSyaken.Tag = ""

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatSyonendo_Change() Handles imdatSyonendo.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '日付入力後は次の項目へフォーカスを移す
        If imdatSyonendo.Tag <> "" Then
            If IsDate6(imdatSyonendo.Text) Then
                My.Computer.Keyboard.SendKeys("{TAB}")
                imdatSyonendo.Tag = ""
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imdatSyonendo_GotFocus() Handles imdatSyonendo.GotFocus

        On Error Resume Next
        Err.Clear()

        imdatSyonendo.Tag = "Next"

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatSyonendo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatSyonendo.KeyPress

        On Error Resume Next
        Err.Clear()

        If imdatSyonendo.Tag <> "" Then
            If IsDate6(imdatSyonendo.Text) Then
                If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                    e.KeyChar = Chr(0)
                    My.Computer.Keyboard.SendKeys("{TAB}")
                    imdatSyonendo.Tag = ""
                End If
            End If
        End If

    End Sub

    Private Sub imdatSyonendo_LostFocus() Handles imdatSyonendo.LostFocus

        On Error Resume Next
        Err.Clear()

        imdatSyonendo.Tag = ""

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatUriage_Change() Handles imdatUriage.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '日付入力後は次の項目へフォーカスを移す
        If imdatUriage.Tag <> "" Then
            If IsDate6(imdatUriage.Text) Then
                My.Computer.Keyboard.SendKeys("{TAB}")
                imdatUriage.Tag = ""
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imdatUriage_GotFocus() Handles imdatUriage.GotFocus

        On Error Resume Next
        Err.Clear()

        imdatUriage.Tag = "Next"

    End Sub

    '--------------------------------------
    '概要
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Sub imdatUriage_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles imdatUriage.KeyPress

        On Error Resume Next
        Err.Clear()

        If imdatUriage.Tag <> "" Then
            If IsDate6(imdatUriage.Text) Then
                If AscW(e.KeyChar) <> 46 And AscW(e.KeyChar) <> 8 Then
                    e.KeyChar = Chr(0)
                    My.Computer.Keyboard.SendKeys("{TAB}")
                    imdatUriage.Tag = ""
                End If
            End If
        End If

    End Sub

    Private Sub imdatUriage_LostFocus() Handles imdatUriage.LostFocus
        On Error Resume Next
        Err.Clear()

        imdatUriage.Tag = ""

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imnumHaiki_GotFocus() Handles imnumHaiki.GotFocus

        On Error Resume Next
        Err.Clear()

    End Sub

    Private Sub imnumMoney07_GotFocus() Handles imnumMoney07.GotFocus

        On Error Resume Next
        Err.Clear()

        '-------------
        '請求金額を算出
        '-------------
        If imnumMoney07.Value = 0 Then

            imnumMoney07.Value = Null6

        End If

    End Sub

    Private Sub imnumMoney07_LostFocus() Handles imnumMoney07.LostFocus

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If imnumMoney07.Value Is Nothing Then

            imnumMoney07.Value = 0

        End If

        '' ''**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
        '' ''**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

    End Sub

    Private Sub imnumMoneyTotal_GotFocus() Handles imnumMoneyTotal.GotFocus

        On Error Resume Next
        Err.Clear()

        '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        If imnumMoneyTotal.Value = 0 Then

            imnumMoneyTotal.Value = Null6

        End If
        '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

    End Sub

    Private Sub imnumMoneyTotal_LostFocus() Handles imnumMoneyTotal.LostFocus

        On Error Resume Next
        Err.Clear()

        '' ''**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
        '' ''**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

        '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        If imnumMoneyTotal.Value Is Nothing Then

            imnumMoneyTotal.Value = 0

        End If
        '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

    End Sub

    Private Sub imtxtFNoHead_Change() Handles imtxtFNoHead.TextChanged

        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの２バイト文字が消える対処 >>********
        DoEvents6()
        imtxtFNoHead.Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの２バイト文字が消える対処 >>********

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imtxtFNoHead_GotFocus() Handles imtxtFNoHead.GotFocus

        On Error Resume Next
        Err.Clear()

        StrINF = imtxtFNoHead.Text

        'フレ番がアクティブな場合
        If m_HideData_Flm = ControlChars.NullChar Then
            m_HideData_Flm = Trim(imtxtFNoHead.Text) & "-" & Trim(imtxtFNoTail.Text)
        End If

    End Sub

    Private Sub imtxtFNoHead_LostFocus() Handles imtxtFNoHead.LostFocus

        Dim sKyori As String = "" '走行距離
        Dim sHaiki As String = "" '標準小売価格
        Dim RowCnt As Short '対象件数
        Dim NotEqual As Short '表示と異なる項目数
        Dim str As String = "" '項目名
        Dim Ret As Short '戻り値
        Dim PushBtn As Short '押下ボタン

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '希望車のフレ番がアクティブな場合は処理終了
        If (Me.ActiveControl Is imtxtFNoHead) Or (Me.ActiveControl Is imtxtFNoTail) Then
            Exit Sub
        End If

        '退避した値と同じ場合は処理終了（退避エリアをクリア）
        If Trim(imtxtFNoHead.Text) & "-" & Trim(imtxtFNoTail.Text) = m_HideData_Flm Then
            m_HideData_Flm = ControlChars.NullChar
            Exit Sub
        End If

        Ret = SyaryoHikaku(ZZ00_Com, SysDB, ByVal6(imtxtFNoHead.Text), ByVal6(imtxtFNoTail.Text), sHaiki)

        Select Case Ret
            Case 1
                '' '            'ヒットしない場合はクリア
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                gWK_hmModel = vbNullString '----- 社内機種
                gWK_hmType = vbNullString '----- 社内タイプ
                gWK_hmHES = vbNullString '----- ＨＥＳ名
                gWK_CtlgCtglyCD = vbNullString '----- カタログカテゴリ
                gWK_StorCtglyCD = vbNullString '----- 自店カテゴリ
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

                m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア
                Exit Sub
            Case 2
                'ロックエラー
                Call ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "車両情報の表示")
                rs.Close()
                Exit Sub
            Case 3
                'その他エラー
                ' TODO: Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoHead_LostFocus", CStr(Ret), SysDB.Errors(0).Description)
                ' Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoHead_LostFocus", CStr(Ret), SysDB.Errors(0).Description)
                Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoHead_LostFocus", CStr(Ret), New String() {SysDB.Errors(0).Description})
                Call ScreenErr()
                Exit Sub
        End Select

        'イベント抑止
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = "change"
        ' $TODO: (要)妥当性確認: drpMaker.Tag = "change"

        Call SetSyaryou_Auto()

        '抑止解除
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
        ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString

        m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア

    End Sub

    Private Sub imtxtFNoTail_Change() Handles imtxtFNoTail.TextChanged

        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの２バイト文字が消える対処 >>********
        DoEvents6()
        imtxtFNoTail.Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの２バイト文字が消える対処 >>********

    End Sub

    '--------------------------------------
    '概要
    '   スクロール制御を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imtxtFNoTail_GotFocus() Handles imtxtFNoTail.GotFocus

        On Error Resume Next
        Err.Clear()

        StrINF = imtxtFNoTail.Text

        'フレ番がアクティブな場合
        If m_HideData_Flm = ControlChars.NullChar Then
            m_HideData_Flm = Trim(imtxtFNoHead.Text) & "-" & Trim(imtxtFNoTail.Text)
        End If

    End Sub

    Private Sub imtxtFNoTail_LostFocus() Handles imtxtFNoTail.LostFocus

        Dim sKyori As String = "" '走行距離
        Dim sHaiki As String = "" '標準小売価格
        Dim RowCnt As Short '対象件数
        Dim NotEqual As Short '表示と異なる項目数
        Dim str As String = "" '項目名
        Dim Ret As Short '戻り値
        Dim PushBtn As Short '押下ボタン

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '希望車のフレ番がアクティブな場合は処理終了
        If (Me.ActiveControl Is imtxtFNoHead) Or (Me.ActiveControl Is imtxtFNoTail) Then
            Exit Sub
        End If

        '退避した値と同じ場合は処理終了（退避エリアをクリア）
        If Trim(imtxtFNoHead.Text) & "-" & Trim(imtxtFNoTail.Text) = m_HideData_Flm Then
            m_HideData_Flm = ControlChars.NullChar
            Exit Sub
        End If

        Ret = SyaryoHikaku(ZZ00_Com, SysDB, ByVal6(imtxtFNoHead.Text), ByVal6(imtxtFNoTail.Text), sHaiki)

        Select Case Ret
            Case 1
                '' '            'ヒットしない場合はクリア
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                gWK_hmModel = vbNullString '----- 社内機種
                gWK_hmType = vbNullString '----- 社内タイプ
                gWK_hmHES = vbNullString '----- ＨＥＳ名
                gWK_CtlgCtglyCD = vbNullString '----- カタログカテゴリ
                gWK_StorCtglyCD = vbNullString '----- 自店カテゴリ
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

                m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア
                Exit Sub
            Case 2
                'ロックエラー
                Call ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "車両情報の表示")
                rs.Close()
                Exit Sub
            Case 3
                'その他エラー
                ' TODO: Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoTail_LostFocus", CStr(Ret), SysDB.Errors(0).Description)
                ' Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoTail_LostFocus", CStr(Ret), SysDB.Errors(0).Description)
                Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "imtxtFNoTail_LostFocus", CStr(Ret), New String() {SysDB.Errors(0).Description})
                Call ScreenErr()
                Exit Sub
        End Select

        'イベント抑止
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = "change"
        ' $TODO: (要)妥当性確認: drpMaker.Tag = "change"

        Call SetSyaryou_Auto()

        '抑止解除
        ' $TODO: (要)妥当性確認: drpSyohin.Tag = vbNullString
        ' $TODO: (要)妥当性確認: drpMaker.Tag = vbNullString

        m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア

    End Sub

    Private Sub imtxtMemo_Change() Handles imtxtMemo.TextChanged

        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの２バイト文字が消える対処 >>********
        DoEvents6()
        imtxtMemo.Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの２バイト文字が消える対処 >>********

    End Sub

    '--------------------------------------
    '概要
    'imtxtTrkNoKanaチェンジ
    '担当者
    '永井
    '履歴
    '   2001/12/15     新規作成
    '--------------------------------------
    Private Sub imtxtTrkNoKana_Change() Handles imtxtTrkNoKana.TextChanged

        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの２バイト文字が消える対処 >>********
        '************************************************************
        '*      登録番号（かな）に入力した文字が消えるバグの対応
        '************************************************************
        DoEvents6()
        imtxtTrkNoKana.Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの２バイト文字が消える対処 >>********

    End Sub

    Private Sub imtxtTrkNoNum_Change() Handles imtxtTrkNoNum.TextChanged

        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの２バイト文字が消える対処 >>********
        DoEvents6()
        imtxtTrkNoNum.Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの２バイト文字が消える対処 >>********

    End Sub

    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   商品区分/メーカー/機種/タイプ/カラー/年式を元に排気量・フレームナンバーを自動表示する
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Function GdsAutoDisp(ByRef lSyohin As Integer, ByRef lMaker As Integer, ByRef sKisyu As String, ByRef sType As String, ByRef sColor As String, ByRef sNensiki As String, ByRef DifPtn As String) As Object

        Dim SqlCommand As String = ""
        Dim Ret As Short
        Dim wk_rs As ADODB.Recordset 'ＡＤＯレコードセット
        Dim PushBtn As Short
        Dim Ted As String = "" 'TBLから取得した排気量
        Dim FNoHead As String = "" 'TBLから取得したフレームナンバーHED
        Dim str As String = "" 'メッセージ用文字列

        On Error Resume Next
        Err.Clear()

        GdsAutoDisp = FAILURE

        wk_rs = New ADODB.Recordset()

        SqlCommand = "SELECT * FROM MTB_GDSINF"

        '商品区分
        If drpSyohin.Text = "" Then
            SqlCommand &= " WHERE (gds_typecd IS NULL)"
        Else
            SqlCommand = SqlCommand & " WHERE (gds_typecd=" & drpSyohin.Tag(drpSyohin.SelectedIndex) & ")"
        End If

        'メーカー
        If drpMaker.Text = "" Then
            SqlCommand &= " AND (maker_cd IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (maker_cd=" & drpMaker.Tag(drpMaker.SelectedIndex) & ")"
        End If

        '機種
        If cmbKisyu.Text = "" Then
            SqlCommand &= " AND (gds_model IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_model=" & ZZ00_Com.com_convSQL(cmbKisyu.Text) & ")"
        End If
        'タイプ
        If cmbType.Text = "" Then
            SqlCommand &= " AND (gds_type IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_type=" & ZZ00_Com.com_convSQL(cmbType.Text) & ")"
        End If
        'カラー
        If cmbColor.Text = "" Then
            SqlCommand &= " AND (gds_clr IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_clr=" & ZZ00_Com.com_convSQL(cmbColor.Text) & ")"
        End If
        '年式
        If Trim(cmbNensiki.Text) = "" Then
            SqlCommand &= " AND (gds_year IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_year=" & ZZ00_Com.com_convSQL(cmbNensiki.Text) & ")"
        End If

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", wk_rs)
        Select Case Ret
            Case 0
                '***張り替え処理***
                With wk_rs
                    If IsNull6(.Fields("gds_typecd").Value) = True Then
                        drpSyohin.SelectedIndex = cNO_SELECTED '----- 商品区分(未選択)
                    Else
                        Call SeekCmbItem(drpSyohin, CInt(.Fields("gds_typecd").Value)) '----- 商品区分
                    End If
                    If IsNull6(.Fields("maker_cd").Value) = True Then
                        drpMaker.SelectedIndex = cNO_SELECTED '----- メーカーコード(未選択)
                    Else
                        Call SeekCmbItem(drpMaker, CInt(.Fields("maker_cd").Value)) '----- メーカーコード
                    End If
                    cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '----- 機種
                    cmbType.Text = ChangeString(.Fields("gds_type").Value) '----- タイプ
                    cmbColor.Text = ChangeString(.Fields("gds_clr").Value) '----- カラー
                    cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '----- 年式

                    imnumHaiki.Text = ChangeString(.Fields("gds_ted").Value) '----- 排気量
                    imtxtFNoHead.Text = ChangeString(.Fields("gds_frmhed").Value) '----- フレームナンバーＨＥＡＤ

                    gWK_hmModel = ChangeString(.Fields("hm_model").Value) '----- 社内機種
                    gWK_hmType = ChangeString(.Fields("hm_type").Value) '----- 社内タイプ
                    gWK_hmHES = ChangeString(.Fields("hm_hes").Value) '----- HES名
                    gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) '----- カタログカテゴリコード
                    gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '----- 自店カテゴリコード
                End With

            Case 1
                'ゼロ件時は値をクリア
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

                gWK_hmModel = vbNullString '----- 社内機種
                gWK_hmType = vbNullString '----- 社内タイプ
                gWK_hmHES = vbNullString '----- HES名
                gWK_CtlgCtglyCD = vbNullString '----- カタログカテゴリコード
                gWK_StorCtglyCD = vbNullString '----- 自店カテゴリコード

            Case 2, 3
                ' TODO: Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "GdsAutoDisp", "車両情報ＴＢＬ検索エラー 戻り値=" & CStr(Ret), WorkDB.Errors(0).Description)
                ' Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "GdsAutoDisp", "車両情報ＴＢＬ検索エラー 戻り値=" & CStr(Ret), WorkDB.Errors(0).Description)
                Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "GdsAutoDisp", "車両情報ＴＢＬ検索エラー 戻り値=" & CStr(Ret), New String() {WorkDB.Errors(0).Description})
                wk_rs.Close()
                wk_rs = Nothing
                Call ScreenErr()
                Exit Function

        End Select

        wk_rs.Close()
        wk_rs = Nothing

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   商品区分の確定時、設定された情報を元に機種の絞込みを行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub drpSyohin_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles drpSyohin.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        'メーカー未入力は何もしない
        '----------------------------------
        If drpMaker.SelectedIndex <= 0 Then
            Exit Sub
        End If

        '------------------------------------------
        '入力内容が変更されていない場合は処理を終了する
        '------------------------------------------
        If drpSyohin.Text = DSyohin Then
            Exit Sub
        End If

        '--------
        '抑止判断
        '--------
        ' $TODO: (要)妥当性確認: If drpSyohin.Tag <> vbNullString Then
        '    Exit Sub
        'End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = cmbKisyu.Text
        sType = cmbType.Text
        sColor = cmbColor.Text
        sNensiki = cmbNensiki.Text

        '--------------
        '機種コンボ設定
        '--------------
        sSql = "SELECT 1,gds_model FROM MTB_GDSINF" '1はDUMMY
        sSql = sSql & " WHERE gds_typecd=" & lSyohin & " AND maker_cd=" & lMaker
        sSql &= " GROUP BY gds_model"
        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbKisyu, , False)

        cmbKisyu.Text = sKisyu

    End Sub

    '--------------------------------------
    '概要
    '   メーカーの確定時、設定された情報を元に機種の絞込みを行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub drpMaker_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles drpMaker.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        'メーカー未入力は何もしない
        '----------------------------------
        If drpMaker.SelectedIndex <= 0 Then
            Exit Sub
        End If

        '------------------------------------------
        '入力内容が変更されていない場合は処理を終了する
        '------------------------------------------
        If drpMaker.Text = DMaker Then
            Exit Sub
        End If

        '--------
        '抑止判断
        '--------
        ' $TODO: (要)妥当性確認: If drpMaker.Tag <> vbNullString Then
        '    Exit Sub
        'End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = cmbKisyu.Text
        sType = cmbType.Text
        sColor = cmbColor.Text
        sNensiki = cmbNensiki.Text

        '--------------
        '機種コンボ設定
        '--------------
        sSql = "SELECT 1,gds_model FROM MTB_GDSINF" '1はDUMMY
        sSql = sSql & " WHERE gds_typecd=" & lSyohin
        sSql = sSql & " AND maker_cd=" & lMaker
        sSql &= " GROUP BY gds_model"
        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbKisyu, , False)

        cmbKisyu.Text = sKisyu

    End Sub

    '--------------------------------------
    '概要
    '   機種の確定時、設定された情報を元にタイプの絞込みを行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbKisyu_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbKisyu.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        'メーカーor機種未入力は何もしない
        '----------------------------------
        If drpMaker.SelectedIndex <= 0 Or cmbKisyu.Text = "" Then

            Exit Sub
        End If

        '------------------------------------------
        '入力内容が変更されていない場合は処理を終了する
        '------------------------------------------
        If cmbKisyu.Text = CKisyu Then
            Exit Sub
        End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = cmbKisyu.Text
        sType = cmbType.Text
        sColor = cmbColor.Text
        sNensiki = cmbNensiki.Text

        '----------------
        'タイプコンボ設定
        '----------------
        sSql = "SELECT 1,gds_type FROM MTB_GDSINF" '1はDUMMY
        sSql &= " WHERE"
        sSql = sSql & " gds_typecd=" & lSyohin
        sSql = sSql & " AND maker_cd=" & lMaker
        sSql = sSql & " AND gds_model=" & ZZ00_Com.com_convSQL(sKisyu)
        sSql &= " GROUP BY gds_type"
        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbType, , False)

        cmbType.Text = sType

    End Sub

    '--------------------------------------
    '概要
    '   タイプの確定時、設定された情報を元にカラーの絞込みを行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbType_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbType.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        'メーカーor機種orタイプ未入力は何もしない
        '----------------------------------
        If drpMaker.SelectedIndex <= 0 Or cmbKisyu.Text = "" Or cmbType.Text = "" Then

            Exit Sub
        End If

        '------------------------------------------
        '入力内容が変更されていない場合は処理を終了する
        '------------------------------------------
        If cmbType.Text = [CType] Then
            Exit Sub
        End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = ChangeString(ByVal6(cmbKisyu.Text))
        sType = ChangeString(ByVal6(cmbType.Text))
        sColor = ChangeString(ByVal6(cmbColor.Text))
        sNensiki = ChangeString(ByVal6(cmbNensiki.Text))

        '----------------
        'カラーコンボ設定
        '----------------
        sSql = "SELECT 1,gds_clr FROM MTB_GDSINF" '1はDUMMY
        sSql &= " WHERE"
        sSql = sSql & " gds_typecd=" & lSyohin
        sSql = sSql & " AND maker_cd=" & lMaker
        sSql = sSql & " AND gds_model=" & ZZ00_Com.com_convSQL(sKisyu)
        sSql = sSql & " AND gds_type=" & ZZ00_Com.com_convSQL(sType)
        sSql &= " GROUP BY gds_clr"
        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbColor, , False)

        cmbType.Text = sType

    End Sub

    '--------------------------------------
    '概要
    '   カラーの確定時、設定された情報を元に年式の絞込みを行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbColor_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbColor.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        'メーカーor機種orタイプorカラー未入力は何もしない
        '----------------------------------
        If drpMaker.SelectedIndex <= 0 Or cmbKisyu.Text = "" Or cmbType.Text = "" Or cmbColor.Text = "" Then

            Exit Sub
        End If

        '------------------------------------------
        '入力内容が変更されていない場合は処理を終了する
        '------------------------------------------
        If cmbColor.Text = CColor Then
            Exit Sub
        End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = ChangeString(ByVal6(cmbKisyu.Text))
        sType = ChangeString(ByVal6(cmbType.Text))
        sColor = ChangeString(ByVal6(cmbColor.Text))
        sNensiki = ChangeString(ByVal6(cmbNensiki.Text))

        '----------------
        '年式コンボ設定
        '----------------
        sSql = "SELECT 1,gds_year FROM MTB_GDSINF" '1はDUMMY
        sSql &= " WHERE"
        sSql = sSql & " gds_typecd=" & lSyohin
        sSql = sSql & " AND maker_cd=" & lMaker
        sSql = sSql & " AND gds_model=" & ZZ00_Com.com_convSQL(sKisyu)
        sSql = sSql & " AND gds_type=" & ZZ00_Com.com_convSQL(sType)
        sSql = sSql & " AND gds_clr=" & ZZ00_Com.com_convSQL(sColor)
        sSql &= " GROUP BY gds_year"
        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbNensiki, , False)

        cmbType.Text = sType

    End Sub

    '--------------------------------------
    '概要
    '   年式の確定時、設定された情報を商品情報を検索する
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub cmbNensiki_FocusMove(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbNensiki.Leave

        Dim lSyohin As Integer '商品区分コード
        Dim lMaker As Integer 'メーカーコード
        Dim sKisyu As String = "" '機種
        Dim sType As String = "" 'タイプ
        Dim sColor As String = "" 'カラー
        Dim sNensiki As String = "" '年式
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '----------------------------------
        '商品区分orメーカー未入力は何もしない
        '----------------------------------
        If drpSyohin.SelectedIndex <= 0 Or drpMaker.SelectedIndex <= 0 Then
            Exit Sub
        End If
        '----------------------------------
        '値が変わっていないときはなにもしない
        '----------------------------------
        If cmbNensiki.Text = CNensiki Then
            Exit Sub
        End If

        '--------
        '値の退避
        '--------
        lSyohin = drpSyohin.Tag(drpSyohin.SelectedIndex)
        lMaker = drpMaker.Tag(drpMaker.SelectedIndex)
        sKisyu = ChangeString(ByVal6(cmbKisyu.Text))
        sType = ChangeString(ByVal6(cmbType.Text))
        sColor = ChangeString(ByVal6(cmbColor.Text))
        sNensiki = ChangeString(ByVal6(cmbNensiki.Text))

    End Sub

    '--------------------------------------
    '概要
    '   売上伝票の印刷を行う
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '   2001/12/07     印刷処理の変更（VBレポート機能から共通画面の機能へ変更）
    '                       エクセルシートへのデータ設定から構造体へのデータ格納に変更
    '   2005/01/13     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub btnDenpyou_Click() Handles btnDenpyou.Click

        Dim Report As Object = Nothing 'オブジェクト
        Dim KJ10 As Object = Nothing 'オブジェクト
        Dim XLS As Object = Nothing 'オブジェクト
        Dim PostNo As String = ""
        Dim Index As Short 'カウンタ
        Dim File_nm As String = "" 'ファイル名(フルパス)

        Dim btnID As Short 'プリントボタンID
        Dim Ret As Short '返り値
        Dim lngErr As Integer 'ｴﾗｰ番号
        Dim c As String = ""
        Dim Hifn1 As String = ""
        Dim Hifn2 As String = ""
        Dim PushBtn As Short '押下ボタン番号
        Dim PrintData1 As hitossub.QUICK '印刷データ構造体
        Dim PrintData2() As hitossub.QUICKMEISAI '印刷データ構造体
        Dim ClassObj As Object = Nothing '印刷オブジェクト
        '********<< 2005/01/14 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ格納用変数
        Dim strEngineNoHead As String = "" 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        Dim strEngineNo As String = "" 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        '********<< 2005/01/14 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False 'フォームの抑止

        '変更有無チェック
        Ret = HenkouCheck()
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("SH01E89", Me.hWnd, PushBtn)
            Me.Enabled = True '抑止解除
            Exit Sub
        End If

        'フォームロード時と新規見積(クリア)時の対処
        If lblSyoudanNo.Caption = "" Then
            Ret = ZZ00_Com.com_showMessage("SH01E89", Me.hWnd, PushBtn)
            Me.Enabled = True '抑止解除
            Exit Sub
        End If

        '********<< 2005/01/14 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰの取得
        Ret = GetEngineNo(ByVal6(imtxtFNoHead.Text), ByVal6(imtxtFNoTail.Text), strEngineNoHead, strEngineNo)
        Select Case Ret
            Case cNODATA
            Case cLOCK
                Call ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "ｴﾝｼﾞﾝﾅﾝﾊﾞｰの取得")
            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "BY01", "btnDenpyou_Click")
                Call ScreenErr()
                Me.Enabled = True '抑止解除
                Exit Sub
        End Select
        '********<< 2005/01/14 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '【ファイル名取得関数】
        ' MODIFIED nagano START
        ' TODO: KJ10 = CreateObject6("hitossub.Kj10001") 'クラスオブジェクト作成
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        KJ10 = asmCom.CreateInstance("hitossub.Kj10001") 'クラスオブジェクト作成
        ' MODIFIED nagano END

        KJ10.KJ10_FormOpen(ZZ00_Com, "BYQ")
        File_nm = KJ10.o_Print_nm

        KJ10 = Nothing

        If File_nm = vbNullString Then
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '****************************************
        '*     １ページ目
        '****************************************

        '****************************************
        '*     印刷データの取得（データ部）
        '****************************************
        With PrintData1

            If gInfo.cst_cd = cUESAMA Then
                .CSTNM = "上"
            Else
                .CSTNM = lblCstName.Text '----- お客様名
            End If
            .BUSNO = lblSyoudanNo.Caption '----- 商談番号
            .CSTADR = lblAdress1.Text & lblAdress2.Text & lblAdress3.Text
            .CSTCAMNM = lblCorpName.Text '----- 勤務先
            .ESTDAT_Y = VB.Left(Format6(imdatUriage.Value, "YYYY/MM/DD"), 4) '----- 商談年
            .ESTDAT_M = Mid(Format6(imdatUriage.Value, "YYYY/MM/DD"), 6, 2) '----- 商談月
            .ESTDAT_D = VB.Right(Format6(imdatUriage.Value, "YYYY/MM/DD"), 2) '----- 商談日
            '郵便番号の"_"を" "に変換
            PostNo = ""
            For Index = 1 To 8
                '1文字取得
                c = Mid(impstPostNo.Text, Index, 1)
                Select Case c
                    '取得した文字がアンダーバー
                    Case "_"
                        '空文字をくっつけて、返却文字変数に格納
                        PostNo &= " "
                    Case Else
                        '該当文字をそのまま返却文字変数に格納
                        PostNo &= c
                End Select
            Next
            .CSTZIP = PostNo '----- 郵便番号
            .CSTTEL1 = lblTel.Caption '----- 電話番号
            .CSTTEL_HANDY1 = lblMobileTel.Caption '----- 携帯番号
            .CSTTEL2 = lblCorpTel.Caption '----- 勤務先番号

            .PRO_MAKER = drpMaker.Text '----- メーカー
            .PRO_KISYU = cmbKisyu.Text '----- 機種
            .PRO_TYPE = cmbType.Text '----- タイプ
            .PRO_COLOR = cmbColor.Text '----- カラー
            .PRO_NENSIKI = cmbNensiki.Text '----- 年式
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .PRO_GDSDIV = drpSyohin.Text '----- 商品区分
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            If imnumHaiki.Value Is Nothing Then
                .HAIKIRYO = "" '----- 排気量
            Else
                .HAIKIRYO = imnumHaiki.Value
            End If

            '登録番号のハイフン設定
            If cmbTrkNoTiku.Text = "" Then
                Hifn1 = ""
            Else
                Hifn1 = "-"
            End If
            '登録番号のハイフン設定
            If (imtxtTrkNoKana.Text = "") Or (imtxtTrkNoNum.Text = "") Then
                Hifn2 = ""
            Else
                Hifn2 = "-"
            End If
            .RGTNO = cmbTrkNoTiku.Text & Hifn1 & imtxtTrkNoKana.Text & Hifn2 & imtxtTrkNoNum.Text '----- 登録番号
            If (Trim(imtxtFNoHead.Text) = vbNullString) And (Trim(imtxtFNoTail.Text) = vbNullString) Then
                .F_NO = vbNullString
            Else
                .F_NO = imtxtFNoHead.Text & "-" & imtxtFNoTail.Text '----- フレームナンバー
            End If
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '
            ''********************<<↓↓故障修正開始　2002/01/28　三戸↓↓>>********************
            ''**** << 2004/01/20 NAGAI-EDIT-START (VER 3.00) >> ****
            '            '######## 注　意 ########
            '            '課税対象合計は画面と帳票とで値が異なる。
            '            '   画面　：　ご請求金額＝課税対象合計＋非課税対象合計＋調整額＋消費税
            '            '   帳票　：　ご請求金額＝課税対象合計＋非課税対象合計＋消費税
            '            '帳票の課税対象合計には調整額を含めるように計算する
            ''**** << 2004/01/20 NAGAI-EDIT-E N D (VER 3.00) >> ****
            ''**** << 2004/01/20 NAGAI-EDIT-START (VER 3.00) >> ****
            ''**** << 2004/01/20 NAGAI-EDIT-E N D (VER 3.00) >> ****
            If (Trim(strEngineNoHead) = vbNullString) And (Trim(strEngineNo) = vbNullString) Then
                .E_NO = vbNullString
            Else
                .E_NO = strEngineNoHead & "-" & strEngineNo '----- ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
            End If

            .RGTDAT_Y = VB.Left(ZZ00_Com.com_cnvDateToGengo(imdatSyonendo.Value, "EE/MM/DD"), 2) '----- 初年度年
            .RGTDAT_M = Mid(Format6(imdatSyonendo.Value, "YYYY/MM/DD"), 6, 2) '----- 初年度月
            .RGTDAT_D = VB.Right(Format6(imdatSyonendo.Value, "YYYY/MM/DD"), 2) '----- 初年度日
            .MILAGE = imnumSkKyori.Text '----- 走行距離
            .REPTYPE = drpSyriKbn.Text '----- 修理区分
            .REPCON = cmbSyriNaiyo.Text '----- 修理内容
            .MOT_TERM_Y = VB.Left(ZZ00_Com.com_cnvDateToGengo(imdatSyaken.Value, "EE/MM/DD"), 2) '----- 車検期限年
            .MOT_TERM_M = Mid(Format6(imdatSyaken.Value, "YYYY/MM/DD"), 6, 2) '----- 車検期限月
            .MOT_TERM_D = VB.Right(Format6(imdatSyaken.Value, "YYYY/MM/DD"), 2) '----- 車検期限日
            .NXTDAT_Y = VB.Left(ZZ00_Com.com_cnvDateToGengo(imdatJkTenken.Value, "EE/MM/DD"), 2) '----- 次回点検年
            .NXTDAT_M = Mid(Format6(imdatJkTenken.Value, "YYYY/MM/DD"), 6, 2) '----- 次回点検月
            .NXTDAT_D = VB.Right(Format6(imdatJkTenken.Value, "YYYY/MM/DD"), 2) '----- 次回点検日

            '課税(税込)
            .SEIKYU_AMT_TAX = ChangeNumber(ByVal6(imnumMoneyTotal.Value)) '----- 請求金額
            .BUHIN_TAX = ChangeNumber(ByVal6(imnumMoney01.Value)) '----- 部品代
            .YOUHIN_TAX = ChangeNumber(ByVal6(imnumMoney02.Value)) '----- 用品代
            .YUSI_TAX = ChangeNumber(ByVal6(imnumMoney03.Value)) '----- 油脂代
            .KOUTIN_TAX = ChangeNumber(ByVal6(imnumMoney04.Value)) '----- 工賃
            .K_TOROKU_AMT_TAX = ChangeNumber(ByVal6(imnumMoney06.Value)) '----- 登録諸費用
            .DISCOUNT_TAX = ChangeNumber(ByVal6(imnumChousei.Value)) '----- 調整額

            '課税(税抜）
            .SEIKYU_AMT = ChangeNumber(ByVal6(imnumMoneyTotal.Value)) - ChangeNumber(ByVal6(imnumMoney12.Value)) '----- 請求金額
            .BUHIN = ChangeNumber(ByVal6(imnumNotTaxMoney01.Value)) '----- 部品代
            .YOUHIN = ChangeNumber(ByVal6(imnumNotTaxMoney02.Value)) '----- 用品代
            .YUSI = ChangeNumber(ByVal6(imnumNotTaxMoney03.Value)) '----- 油脂代
            .KOUTIN = ChangeNumber(ByVal6(imnumNotTaxMoney04.Value)) '----- 工賃
            .K_TOROKU_AMT = ChangeNumber(ByVal6(imnumNotTaxMoney06.Value)) '----- 登録諸費用
            .DISCOUNT = ChangeNumber(ByVal6(imnumNotTaxChousei.Value)) '----- 調整額

            '非課税
            .H_TOROKU_AMT = ChangeNumber(ByVal6(imnumMoney09.Value)) '----- 登録諸費用

            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
            '登録諸費用は登録諸費用(税抜)と登録諸費用(非課税)を加算する
            .TOROKU_AMT_ZEINUKI = ChangeNumber(ByVal6(imnumNotTaxMoney06.Value)) + ChangeNumber(ByVal6(imnumMoney09.Value))

            .TAX_RATE = ChangeNumber(ByVal6(gInfo.csm_tax)) '----- 消費税率
            .TAX_TAISHO_AMT = ChangeNumber(ByVal6(imnumMoney10.Value)) '----- 課税対象合計
            .TAX_AMT = ChangeNumber(ByVal6(imnumMoney13.Value)) '----- 消費税額
            .TAX_FREE_AMT = ChangeNumber(ByVal6(imnumMoney11.Value)) '----- 非課税対象合計

            '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******

            .MEMO = imtxtMemo.Text '----- メモ
            If optSiharai(0).Value = True Then
                .PAYMENT = ChangeNumber(ByVal6(imnumMoneyTotal.Value)) '----- ご入金額
            End If
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '===　販売店情報　===
            If gInfo.strnam_prtcd = 1 Then
                '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                '印刷する
                .SHOPNM = gInfo.Store_nm '----- 販売店情報：店名
                '********<< 2005/01/18 TAKAHASHI EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .POST = " 〒 " & VB.Left(gInfo.str_zip, 3) & " - " & VB.Right(gInfo.str_zip, 4) '----- 販売店情報：店名"
                .SHOPADR = gInfo.str_addr1 & gInfo.str_addr2 '----- 販売店情報：住所
                '********<< 2005/01/18 TAKAHASHI EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .SHOPTEL = gInfo.str_tel '----- 販売店情報：電話番号
                .SHOPMAIL1 = gInfo.str_email1 '----- 販売店情報：E-MAIL１
                .SHOPMAIL2 = gInfo.str_email2 '----- 販売店情報：E-MAIL２
                .SHOPURL = gInfo.str_URL '----- 販売店情報；URL
                .SHOPCHARGE = drpTantou.Text '----- 販売店情報：担当者名
                .TENMEI = "店名" '----- 店名
                .JYUSHO = "住所" '----- 住所
                .DENWA = "TEL" '----- TEL
                .E_MAIL = "E-MAIL" '----- E-MAIL
                .URL = "URL" '----- URL
                .TANTOU = "担当者" '----- 担当者
                '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
                .SHOPFAX = gInfo.str_fax '----- 販売店情報：FAX番号
                .FAX = "FAX" '----- FAX
                '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******

                '******< 2023/08/23 WATANABE-START (インボイス対応) >******
                ' 適格事業者番号がNullまたは空白の場合、帳票の画面の適格事業者登録番号とタイトルを空白として設定する
                If gInfo.tekikaku_cd = vbNullString Then
                    .TEKIKAKU_TITLE = ""
                    .TEKIKAKU_CD = ""
                Else
                    .TEKIKAKU_TITLE = "登録番号"
                    .TEKIKAKU_CD = gInfo.tekikaku_cd
                End If
                '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
            Else
                '印刷しない
                .SHOPNM = "" '----- 販売店情報：店名
                .POST = "" '----- 販売店情報：郵便番号
                .SHOPADR = "" '----- 販売店情報：住所
                .SHOPTEL = "" '----- 販売店情報：電話番号
                .SHOPMAIL1 = "" '----- 販売店情報：E-MAIL１
                .SHOPMAIL2 = "" '----- 販売店情報：E-MAIL２
                .SHOPURL = "" '----- 販売店情報；URL
                .SHOPCHARGE = "" '----- 販売店情報：担当者名
                .TENMEI = ""
                .JYUSHO = ""
                .DENWA = ""
                .E_MAIL = ""
                .URL = ""
                .TANTOU = ""
                '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
                .SHOPFAX = "" '----- 販売店情報：FAX番号
                .FAX = ""
                '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
                '******< 2023/08/23 WATANABE-START (インボイス対応) >******
                .TEKIKAKU_TITLE = ""
                .TEKIKAKU_CD = ""
                '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
            End If
            '********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .KOUZAINF_BANK = gInfo.str_fnc '----- 販売店情報：銀行
            .KOUZAINF_SHITEN = gInfo.str_fncbrn '----- 販売店情報：支店
            If gInfo.str_acctcd = "1" Then '----- 販売店情報：種類
                .KOUZAINF_SYURUI = "普通"
            ElseIf gInfo.str_acctcd = "2" Then
                .KOUZAINF_SYURUI = "当座"
            Else
                .KOUZAINF_SYURUI = vbNullString
            End If
            .KOUZAINF_NO = gInfo.str_acctno '----- 販売店情報：口座番号
            .KOUZAINF_MEIGI = gInfo.str_acctnm '----- 販売店情報：名義
            '********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        End With

        '****************************************
        '*     印刷データの取得（明細部）
        '****************************************
        For Index = grdMeisai.FixedRows To grdMeisai.Rows - 1
            ' MODIFIED tada start
            ' modified yukuta start
            '未入力レコードの除外
            If Not grdMeisai.TextMatrix(Index, cSEIBI_NAIYOU) = "" Or _
               Not grdMeisai.TextMatrix(Index, cBUHIN_NO) = "" Or _
               Not grdMeisai.TextMatrix(Index, cBUNRUI) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cSAGYOU)) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cTANKA)) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cCOUNT)) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cKOUTIN)) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cKOUSU)) = "" Or _
               Not CStr(grdMeisai.TextMatrix(Index, cSMALL_SUM)) = "" Then
                ReDim Preserve PrintData2(Index - 1) '配列の再定義
                'modified yukuta end
                With PrintData2(Index - 1)
                    .MEISAI_TUUBAN = Index '----- 通番"
                    .MEISAI_NAIYO = grdMeisai.TextMatrix(Index, cSEIBI_NAIYOU) '----- 整備内容"
                    .MEISAI_BUHINNO = grdMeisai.TextMatrix(Index, cBUHIN_NO) '----- 部品番号"
                    .MEISAI_BUNRUI = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpTextDisplay, Index, cBUNRUI)
                    .MEISAI_SAGYO = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpTextDisplay, Index, cSAGYOU)

                    If grdMeisai.TextMatrix(Index, cTANKA) Is Nothing OrElse _
                        String.Empty.Equals(grdMeisai.TextMatrix(Index, cTANKA)) Then '----- 単価(税込)
                        .MEISAI_TANKA_TAX = String.Empty 'grdMeisai.TextMatrix(Index, cTANKA)
                    Else
                        .MEISAI_TANKA_TAX = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cTANKA)
                    End If

                    If grdMeisai.TextMatrix(Index, cNTAX_TANKA) Is Nothing OrElse _
                        String.Empty.Equals(grdMeisai.TextMatrix(Index, cNTAX_TANKA)) Then '----- 単価(税抜)
                        .MEISAI_TANKA = String.Empty 'grdMeisai.TextMatrix(Index, cNTAX_TANKA)
                    Else
                        .MEISAI_TANKA = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cNTAX_TANKA)
                    End If

                    If grdMeisai.TextMatrix(Index, cCOUNT) Is Nothing OrElse _
                        String.Empty.Equals(grdMeisai.TextMatrix(Index, cCOUNT)) Then
                        .MEISAI_SURYO = String.Empty
                    Else
                        .MEISAI_SURYO = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cCOUNT)
                    End If

                    '******< 2023/08/23 WATANABE-START (インボイス対応) >******
                    '工賃を税抜で設定するように修正する
                    If grdMeisai.TextMatrix(Index, cKOUTIN) Is Nothing OrElse _
                        String.Empty.Equals(grdMeisai.TextMatrix(Index, cNTAX_KOUTIN)) Then
                        .MEISAI_KOUTIN = String.Empty 'grdMeisai.TextMatrix(Index, cKOUTIN)
                    Else
                        .MEISAI_KOUTIN = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cNTAX_KOUTIN)
                    End If

                    If grdMeisai.TextMatrix(Index, cSMALL_SUM) Is Nothing OrElse String.Empty.Equals(grdMeisai.TextMatrix(Index, cSMALL_SUM)) Then
                        .MEISAI_SHOUKEI = String.Empty 'grdMeisai.TextMatrix(Index, cSMALL_SUM) '----- 小計"
                    Else
                        '小計も税抜で表示するため計算をここで行う
                        '小計(税抜) = 単価(税抜)×数量＋工賃(税抜)　※端数切捨
                        Dim tanka As Decimal = 0
                        Dim kazu As Decimal = 0
                        Dim koutin As Decimal = 0

                        tanka = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cNTAX_TANKA)
                        kazu = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cCOUNT)
                        'DBNullがあるとエラーで落ちてしまったのでここでチェックを入れている
                        If grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cNTAX_KOUTIN) Is DBNull.Value Then
                            koutin = 0
                        Else
                            koutin = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cNTAX_KOUTIN)
                        End If
                        .MEISAI_SHOUKEI = Fix(tanka * kazu) + koutin
                        '.MEISAI_SHOUKEI = grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cSMALL_SUM) '----- 小計"
                    End If
                    '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******

                    If grdMeisai.TextMatrix(Index, cSEIBI_NAIYOU) <> "" Then
                        If grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cKAZEI) = "-1" Then
                            .MEISAI_TAXDIV = "非課税" '----- 非課税
                        ElseIf grdMeisai.Cell(VSFlex7.CellPropertySettings.flexcpValue, Index, cKAZEI) = "0" Then
                            .MEISAI_TAXDIV = "課税" '----- 課税
                        End If
                    End If
                End With
            End If
        Next

        '****************************************
        '*     印刷関数の呼出
        '****************************************
        '印刷オブジェクトの生成
        ' MODIFIED nagano
        ' TODO: ClassObj = CreateObject6("hitossub.Report")
        ClassObj = asmCom.CreateInstance("hitossub.Report")
        ' MODIFIED nagano

        'エラーチェック(エラーの場合は、処理を終了する。)
        If Err.Number <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, btnID, "BY01", "btnDenpyou_Click", CStr(Err.Number), "印刷ファイルオブジェクト生成エラー")
            ClassObj = Nothing
            Me.Enabled = True '抑止解除
            Call ScreenErr()
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '印刷ファイル出力関数呼出
        '出力パラメタ（共通関数オブジェクト,ファイル名,データ部,明細部
        Ret = ClassObj.BYQ_Print(ZZ00_Com, File_nm, PrintData1, PrintData2)

        'オブジェクトの解放/変数の初期化
        ClassObj = Nothing
        Erase6(PrintData2)

        Err.Clear()
        DoEvents6()
        Me.Enabled = True

        Me.SetFocus()

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
    End Sub

    '--------------------------------------
    '概要
    '   マイナス入力時、BSキー押下で「-」をクリアする
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub imnumMoney07_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles imnumMoney07.KeyDown

        On Error Resume Next
        Err.Clear()

        If VB.Left(CStr(imnumMoney07.Text), 1) = "-" And Len6(CStr(imnumMoney07.Text)) = 2 And (e.KeyCode = 8 Or e.KeyCode = 46) Then
            imnumMoney07.Clear()
        End If
    End Sub

    '--------------------------------------
    '概要
    '明細欄の小計を算出する
    '担当者
    '河野
    'ﾊﾟﾗﾒｰﾀ
    '   nBsnCd          I   商談コード
    '   nUketsuke       I   入力の受付日
    '戻り値
    'チェックOK：SUCCESS  チェックNG：FAILURE
    '履歴
    '           2001/11/15                  新規作成
    '           2005/01/12                  修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Public Sub CalcSmallSum(ByRef sTanka As String, ByRef sCount As String, ByRef sKousu As String, ByRef sKoutin As String, ByRef SSum As String)

        Dim Tanka As Decimal '単価
        Dim Count As Decimal '数量
        Dim Kousu As Decimal '工数
        Dim Koutin As Decimal '工賃

        On Error Resume Next
        Err.Clear()

        'チェック

        '単価、数量いずれか一方のみ入力の場合
        If sTanka = vbNullString And sCount <> vbNullString Or sTanka <> vbNullString And sCount = vbNullString Then
            SSum = vbNullString
            Exit Sub
        End If

        '全部NULLの場合
        If sTanka = vbNullString And sCount = vbNullString And sKousu = vbNullString And sKoutin = vbNullString Then
            SSum = vbNullString
            Exit Sub
        End If

        '単価
        If sTanka <> vbNullString Then
            Tanka = CDec(sTanka)
        Else
            Tanka = 0
        End If

        '数量
        If sCount <> vbNullString Then
            Count = CDec(sCount)
        Else
            Count = 0
        End If

        '工数
        If sKousu <> vbNullString Then
            Kousu = CDec(sKousu)
        Else
            Kousu = 0
        End If

        '工賃
        If sKoutin <> vbNullString Then
            Koutin = CDec(sKoutin)
        Else
            Koutin = 0
        End If

        '小計計算
        '*****<<↓↓　故障修正開始 2001/11/28 三戸 ↓↓>>*****

        '********<< 2005/01/12 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '修理内容明細小計の計算式、小数点切捨て
        SSum = CStr(Fix(Tanka * Count) + Koutin)
        '********<< 2005/01/12 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '*****<<↑↑　故障修正終了 2001/11/28 三戸 ↑↑>>*****

    End Sub

    '--------------------------------------
    '概要
    'フレームナンバーを元に取得した情報を貼り付ける
    '担当者
    '河野
    'ﾊﾟﾗﾒｰﾀ
    '戻り値
    '
    '履歴
    '           2001/08/21                  新規作成
    '--------------------------------------
    Private Sub SetSyaryou_Auto()

        Dim NotEqual As Short
        Dim str As String = ""
        Dim PushBtn As Short
        Dim Ret As Short
        Dim i As Short
        Dim sCash As String = ""

        On Error Resume Next
        Err.Clear()

        NotEqual = 0
        With rs

            '********************<<↓↓条件分岐修正開始　2001/12/04　三戸↓↓>>*******************

            If Not imdatJkTenken.Value Is Nothing Then
                If Format6(imdatJkTenken.Value, "YYYYMMDD") <> Format6(.Fields("gds_chkdate").Value, "YYYYMMDD") Then
                    str = "次回点検"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatJkTenken.Value, "YYYYMMDD") <> Format6(.Fields("gds_chkdate").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If Not imdatSyonendo.Value Is Nothing Then
                If Format6(imdatSyonendo.Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    str = "初年度登録"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatSyonendo.Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If Not imdatSyaken.Value Is Nothing Then
                If Format6(imdatSyaken.Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    str = "車検期限"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatSyaken.Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If imnumSkKyori.Text <> vbNullString Then
                If imnumSkKyori.Text <> ChangeString(.Fields("gds_milarge").Value) Then
                    str = "走行距離"
                    NotEqual += 1
                End If
            Else
                If imnumSkKyori.Text <> ChangeString(.Fields("gds_milarge").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtTrkNoNum.Text <> vbNullString Then
                If imtxtTrkNoNum.Text <> ChangeString(.Fields("gds_rgtno").Value) Then
                    str = "登録（番号）"
                    NotEqual += 1
                End If
            Else
                If imtxtTrkNoNum.Text <> ChangeString(.Fields("gds_rgtno").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtTrkNoKana.Text <> vbNullString Then
                If imtxtTrkNoKana.Text <> ChangeString(.Fields("gds_rgtkana").Value) Then
                    str = "登録番号（かな）"
                    NotEqual += 1
                End If
            Else
                If imtxtTrkNoKana.Text <> ChangeString(.Fields("gds_rgtkana").Value) Then
                    NotEqual += 1
                End If
            End If

            If cmbTrkNoTiku.Text <> vbNullString Then
                If cmbTrkNoTiku.Text <> ChangeString(.Fields("gds_rgtarea").Value) Then
                    str = "登録番号（地区）"
                    NotEqual += 1
                End If
            Else
                If cmbTrkNoTiku.Text <> ChangeString(.Fields("gds_rgtarea").Value) Then
                    NotEqual += 1
                End If
            End If

            If imnumHaiki.Text <> vbNullString Then
                If imnumHaiki.Text <> ChangeString(.Fields("gds_ted").Value) Then
                    str = "排気量"
                    NotEqual += 1
                End If
            Else
                If imnumHaiki.Text <> ChangeString(.Fields("gds_ted").Value) Then
                    NotEqual += 1
                End If
            End If

            If NotEqual > 1 Then
                str = "車両情報"
            End If

            Call SeekCmbItem(drpSyohin, .Fields("gds_typecd").Value) '----- 商品区分
            Call SeekCmbItem(drpMaker, .Fields("maker_cd").Value) '----- メーカー
            cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '----- 商品機種
            cmbType.Text = ChangeString(.Fields("gds_type").Value) '----- 商品タイプ
            cmbColor.Text = ChangeString(.Fields("gds_clr").Value) '----- 商品カラー
            cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '----- 年式
            imnumHaiki.Text = ChangeString(.Fields("gds_ted").Value) '----- 排気量

            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            cmbTrkNoTiku.Text = ChangeString(.Fields("gds_rgtarea").Value)

            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****

            imtxtTrkNoKana.Text = ChangeString(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
            imtxtTrkNoNum.Text = ChangeString(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
            imnumSkKyori.Text = ChangeString(.Fields("gds_milarge").Value) '----- 走行距離
            imtxtFNoHead.Text = ChangeString(.Fields("gds_frmhed").Value) '-----フレームナンバーHEAD
            imtxtFNoTail.Text = ChangeString(.Fields("gds_frmno").Value) '-----フレームナンバー
            imdatSyonendo.Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
            imdatSyaken.Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限年月日
            imdatJkTenken.Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日
            gWK_hmModel = ChangeString(.Fields("hm_model").Value) '----- 社内機種
            gWK_hmType = ChangeString(.Fields("hm_type").Value) '----- 社内タイプ
            gWK_hmHES = ChangeString(.Fields("hm_hes").Value) '----- HES名
            gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) '----- カタログカテゴリコード
            gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '----- 自店カテゴリコード
        End With
        '********************<<↑↑条件分岐修正終了　2001/12/04　三戸↑↑>>*******************

    End Sub

    '--------------------------------------
    '概要
    '車両テーブルを読み込み、排気量を取得する
    '担当者
    '河野
    'ﾊﾟﾗﾒｰﾀ
    'com       , I ,共通関数DLLオブジェクト
    'DB        , I ,システムDBコネクション
    'FNoHead   , I ,フレームナンバーヘッド
    'FNoTail   , I ,フレームナンバー
    'sKyori    , O ,走行距離
    'sKakaku   , O ,標準小売価格
    '戻り値
    '
    '履歴
    '           2001/08/21                  新規作成
    '--------------------------------------
    Public Function SyaryoHikaku(ByRef com As Object, ByRef DB As ADODB.Connection, ByRef FNoHead As String, ByRef FNoTail As String, ByRef sHaiki As String) As Short

        Dim Ret As Short '戻り値
        Dim PushBtn As Short '押下ボタン
        Dim SQL As String = "" 'ＳＱＬ文字列

        On Error Resume Next
        Err.Clear()

        SQL = "SELECT * FROM TTB_GDSINF WHERE"
        '********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
        SQL = SQL & " gds_frmhed=" & ZZ00_Com.com_convSQL(FNoHead) & " AND gds_frmno=" & ZZ00_Com.com_convSQL(FNoTail) & " AND del_flg=0"
        '********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********

        Ret = ZZ00_Com.com_makNewRecordset(DB, SQL, "", rs)
        If Ret = SUCCESS Then
            With rs
                If IsNull6(.Fields("gds_ted").Value) = True Then
                    sHaiki = vbNullString '走行距離の設定なし
                Else
                    sHaiki = CStr(.Fields("gds_ted").Value) '走行距離
                End If

            End With
        End If

        Return Ret

    End Function

    '--------------------------------------
    '概要
    '画面遷移時の引継データにより車両TBLを検索し、画面に表示する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'FlmNoH         , I , フレームナンバーHEAD
    'FlmNo          , I , フレームナンバー
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Function setSharyouInfo(ByRef FrmNoH As String, ByRef frmno As String, ByRef Errmsg As String) As Short

        Dim sCash As String = "" '作業用
        Dim lCount As Integer 'カウンタ
        Dim Ret As Short '戻り値

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        setSharyouInfo = FAILURE

        If getSyarouInfo(SysDB, rs, FrmNoH, frmno) = FAILURE Then
            Exit Function
        End If

        With rs
            If .RecordCount <> 0 Then
                cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '----- 商品機種
                cmbType.Text = ChangeString(.Fields("gds_type").Value) '----- 商品タイプ
                cmbColor.Text = ChangeString(.Fields("gds_clr").Value) '----- 商品カラー
                cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '----- 年式

                imnumHaiki.Text = ChangeString(.Fields("gds_ted").Value) '----- 排気量
                imtxtTrkNoKana.Text = ChangeString(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
                imtxtTrkNoNum.Text = ChangeString(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
                imdatSyaken.Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限
                imnumSkKyori.Text = ChangeString(.Fields("gds_milarge").Value) '----- 走行距離
                imdatSyonendo.Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
                imdatJkTenken.Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日

                gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) 'カタログカテゴリコード
                gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '自店カテゴリコード
                gWK_hmModel = ChangeString(.Fields("hm_model").Value) '社内機種
                gWK_hmType = ChangeString(.Fields("hm_type").Value) '社内タイプ
                gWK_hmHES = ChangeString(.Fields("hm_hes").Value) 'HES名
                Call SeekCmbItem(drpMaker, .Fields("maker_cd").Value) '----- メーカーコンボ設定
                Call SeekCmbItem(drpSyohin, .Fields("gds_typecd").Value) '----- 商品区分コンボ設定

                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****

                cmbTrkNoTiku.Text = ChangeString(.Fields("gds_rgtarea").Value)

                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            End If
        End With

        'レコードセットクローズ
        rs = Nothing

        imtxtFNoHead.Text = FrmNoH '----- フレームナンバーHEAD
        imtxtFNoTail.Text = frmno '----- フレームナンバー

        Return SUCCESS '----- 戻り値設定

    End Function

    '--------------------------------------
    '概要
    '現有車選択からフレームナンバーが返却された時、DBアクセス後に貼り付け確認メッセージを出力する
    'データを取得し、グリッド上に出力する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Function HaritukeKakunin(ByRef FNoHed As String, ByRef FNoTail As String) As Object

        Dim Ret As Short '変数
        Dim SqlCommand As String = "" 'SQL文
        Dim PushBtn As Short '押下ボタン
        Dim str As String = "" 'メッセージ設定文字列
        Dim NotEqual As Short
        Dim i As Integer 'カウンタ
        Dim wk_rs As ADODB.Recordset

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        HaritukeKakunin = FAILURE

        SqlCommand = "SELECT * FROM TTB_GDSINF " & "WHERE (gds_frmhed = " & ZZ00_Com.com_convSQL(FNoHed) & ") AND " & "(gds_frmno = " & ZZ00_Com.com_convSQL(FNoTail) & ") AND (del_flg = 0)"
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, "", wk_rs)
        Select Case Ret
            Case 2
                Call ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "HaritukeKakunin")
                HaritukeKakunin = cERROTHER '----- 戻り値設定：警告
                Call ScreenErr()
                Exit Function '----- 処理終了
            Case 3
                ' TODO: Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "getSyarouInfo", "車両情報取得エラー ", SysDB.Errors(0).Description)
                ' Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "getSyarouInfo", "車両情報取得エラー ", SysDB.Errors(0).Description)
                Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "getSyarouInfo", "車両情報取得エラー ", New String() {SysDB.Errors(0).Description})
                Call ScreenErr()
                Exit Function '----- 処理終了
        End Select

        With wk_rs
            '********************<<↓↓　条件分岐修正開始　2001/12/04　三戸　↓↓>>********************
            If imtxtFNoHead.Text <> vbNullString Then
                If imtxtFNoHead.Text <> ChangeString(.Fields("gds_frmhed").Value) Then
                    str = "フレームナンバーヘッド"
                    NotEqual += 1
                End If
            Else
                If imtxtFNoHead.Text <> ChangeString(.Fields("gds_frmhed").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtFNoTail.Text <> vbNullString Then
                If imtxtFNoTail.Text <> ChangeString(.Fields("gds_frmno").Value) Then
                    str = "フレームナンバー"
                    NotEqual += 1
                End If
            Else
                If imtxtFNoTail.Text <> ChangeString(.Fields("gds_frmno").Value) Then
                    NotEqual += 1
                End If
            End If

            If Not imdatJkTenken.Value Is Nothing Then
                If Format6(imdatJkTenken.Value, "YYYYMMDD") <> Format6(.Fields("gds_chkdate").Value, "YYYYMMDD") Then
                    str = "次回点検"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatJkTenken.Value, "YYYYMMDD") <> Format6(.Fields("gds_chkdate").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If Not imdatSyonendo.Value Is Nothing Then
                If Format6(imdatSyonendo.Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    str = "初年度登録"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatSyonendo.Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If Not imdatSyaken.Value Is Nothing Then
                If Format6(imdatSyaken.Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    str = "車検期限"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatSyaken.Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If imnumSkKyori.Text <> vbNullString Then
                If imnumSkKyori.Text <> ChangeString(.Fields("gds_milarge").Value) Then
                    str = "走行距離"
                    NotEqual += 1
                End If
            Else
                If imnumSkKyori.Text <> ChangeString(.Fields("gds_milarge").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtTrkNoNum.Text <> vbNullString Then
                If imtxtTrkNoNum.Text <> ChangeString(.Fields("gds_rgtno").Value) Then
                    str = "登録（番号）"
                    NotEqual += 1
                End If
            Else
                If imtxtTrkNoNum.Text <> ChangeString(.Fields("gds_rgtno").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtTrkNoKana.Text <> vbNullString Then
                If imtxtTrkNoKana.Text <> ChangeString(.Fields("gds_rgtkana").Value) Then
                    str = "登録番号（かな）"
                    NotEqual += 1
                End If
            Else
                If imtxtTrkNoKana.Text <> ChangeString(.Fields("gds_rgtkana").Value) Then
                    NotEqual += 1
                End If
            End If

            If cmbTrkNoTiku.Text <> vbNullString Then
                If cmbTrkNoTiku.Text <> ChangeString(.Fields("gds_rgtarea").Value) Then
                    str = "登録番号（地区）"
                    NotEqual += 1
                End If
            Else
                If cmbTrkNoTiku.Text <> ChangeString(.Fields("gds_rgtarea").Value) Then
                    NotEqual += 1
                End If
            End If

            If imnumHaiki.Text <> vbNullString Then
                If imnumHaiki.Text <> ChangeString(.Fields("gds_ted").Value) Then
                    str = "排気量"
                    NotEqual += 1
                End If
            Else
                If imnumHaiki.Text <> ChangeString(.Fields("gds_ted").Value) Then
                    NotEqual += 1
                End If
            End If
            '********************<<↑↑　条件分岐修正終了　2001/12/04　三戸　↑↑>>********************

            If NotEqual > 1 Then
                str = "車両情報"
            End If

            If .RecordCount <> 0 Then
                Call SeekCmbItem(drpSyohin, .Fields("gds_typecd").Value) '----- 商品区分
                Call SeekCmbItem(drpMaker, .Fields("maker_cd").Value) '----- メーカー
                cmbKisyu.Text = ChangeString(.Fields("gds_model").Value) '----- 商品機種
                cmbType.Text = ChangeString(.Fields("gds_type").Value) '----- 商品タイプ
                cmbColor.Text = ChangeString(.Fields("gds_clr").Value) '----- 商品カラー
                cmbNensiki.Text = ChangeString(.Fields("gds_year").Value) '----- 年式
                imnumHaiki.Text = ChangeString(.Fields("gds_ted").Value) '----- 排気量

                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****

                cmbTrkNoTiku.Text = ChangeString(.Fields("gds_rgtarea").Value)

                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtTrkNoKana.Text = ChangeString(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
                imtxtTrkNoNum.Text = ChangeString(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
                imnumSkKyori.Text = ChangeString(.Fields("gds_milarge").Value) '----- 走行距離
                imtxtFNoHead.Text = ChangeString(.Fields("gds_frmhed").Value) '-----フレームナンバーHEAD
                imtxtFNoTail.Text = ChangeString(.Fields("gds_frmno").Value) '-----フレームナンバー
                imdatSyonendo.Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
                imdatSyaken.Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限年月日
                imdatJkTenken.Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日
                gWK_hmModel = ChangeString(.Fields("hm_model").Value) '----- 社内機種
                gWK_hmType = ChangeString(.Fields("hm_type").Value) '----- 社内タイプ
                gWK_hmHES = ChangeString(.Fields("hm_hes").Value) '----- HES名
                gWK_CtlgCtglyCD = ChangeString(.Fields("cat_ctgcd").Value) '----- カタログカテゴリコード
                gWK_StorCtglyCD = ChangeString(.Fields("store_ctgcd").Value) '----- 自店カテゴリコード

            End If

        End With

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '車両情報TBLより項目を取得し、
    'レコードセットを返却する。
    '担当者
    '高沢
    'ﾊﾟﾗﾒｰﾀ
    'con        , I ,       コネクション
    'rec         , I/O ,     レコードセット
    'FlmNoH     , I ,       フレームナンバーHEAD
    'FlmNo      , I ,       フレームナンバー
    '返り値 　　 , O ,       0:成功    1：失敗
    '履歴
    '           新規作成　　2001/08/21
    '--------------------------------------
    Public Function getSyarouInfo(ByRef con As ADODB.Connection, ByRef rec As ADODB.Recordset, ByRef FlmNoH As String, ByRef FlmNo As String) As Short

        Dim SqlCommand As String = "" '----- SQL文
        Dim Ret As Short '----- エラー処理結果返り値
        Dim PushBtn As Short '----- 押下ボタン

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        getSyarouInfo = FAILURE '----- 戻り値設定：異常

        SqlCommand = "SELECT * FROM TTB_GDSINF " & "WHERE (gds_frmhed = " & ZZ00_Com.com_convSQL(FlmNoH) & ") AND " & "(gds_frmno = " & ZZ00_Com.com_convSQL(FlmNo) & ") AND (del_flg = 0)"

        '-レコードセットのオープン-
        Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, "", rec)

        'エラー処理
        If Ret = 2 Then
            'ロックエラー
            Call ZZ00_Com.com_showMessage("SH01E75", 0, PushBtn, "参照")
            rec = Nothing '----- レコードセット開放
            Return cERROTHER '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            ' TODO: Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "getSyarouInfo", "車両情報取得エラー 戻り値=" & CStr(Ret), con.Errors(0).Description)
            ' Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "getSyarouInfo", "車両情報取得エラー 戻り値=" & CStr(Ret), con.Errors(0).Description)
            Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "getSyarouInfo", "車両情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
            rec = Nothing '----- レコードセット開放
            Call ScreenErr()
            Exit Function '----- 処理終了
        End If

        Return SUCCESS '----- 戻り値設定：正常

    End Function

    '--------------------------------------
    '概要
    'レコードセットを返却する。
    '担当者
    '鶴長
    'ﾊﾟﾗﾒｰﾀ
    'con        , I , コネクション
    'Rs         , O , レコードセット
    'PaymngCd   , I , 入金管理番号
    '返り値     , O , 0:成功    1：失敗
    '履歴
    '           新規作成　　2001/08/21
    '--------------------------------------
    Private Function getPayMng(ByRef con As ADODB.Connection, ByRef PaymngCd As String) As String

        Dim SqlCommand As String = "" '----- SQL文
        Dim Ret As Short '----- エラー処理結果返り値
        Dim PushBtn As Short '----- 押下ボタン
        Dim rs As ADODB.Recordset

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        getPayMng = "" '----- 戻り値設定：異常

        'SQL文
        SqlCommand = "SELECT cst_cd " & "FROM TTB_PAYMNG " & "WHERE paymng_cd = " & ZZ00_Com.com_convSQL(PaymngCd) & ""

        'レコードセットのオープン
        Ret = ZZ00_Com.com_makNewRecordset(con, SqlCommand, vbNullString, rs)

        'エラー処理
        If Ret = 1 Then
            'データなしエラー
            Call ZZ00_Com.com_showMessage("SH01E75", 0, PushBtn, "参照")
            rs = Nothing '----- レコードセット開放
            Return "" '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf Ret = 2 Then
            'ロックエラー
            Call ZZ00_Com.com_showMessage("SH01E75", 0, PushBtn, "参照")
            rs = Nothing '----- レコードセット開放
            Return "" '----- 戻り値設定：警告
            '----- 処理終了
        ElseIf Ret = 3 Then
            'その他エラー
            ' TODO: Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "frmBY01", "getPayMng", "入金管理情報取得エラー 戻り値=" & CStr(Ret), con.Errors(0).Description)
            'Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "frmBY01", "getPayMng", "入金管理情報取得エラー 戻り値=" & CStr(Ret), con.Errors(0).Description)
            Call ZZ00_Com.com_showMessage("K000W01", 0, PushBtn, "frmBY01", "getPayMng", "入金管理情報取得エラー 戻り値=" & CStr(Ret), New String() {con.Errors(0).Description})
            rs = Nothing '----- レコードセット開放
            Exit Function '----- 処理終了
        End If

        getPayMng = rs.Fields("cst_cd").Value

        rs = Nothing '----- レコードセット開放

    End Function

    '--------------------------------------
    '概要
    '入力されたフレームNoとお客様コードを比較する
    '担当者
    '三戸
    'ﾊﾟﾗﾒｰﾀ
    '   chkFNoHead         I   フレームナンバーHEAD
    '   chkFNoTail         I   フレームナンバー
    '戻り値
    'チェックOK：SUCCESS  チェックNG：FAILURE
    '履歴
    '           2001/12/11                  新規作成
    '--------------------------------------
    Private Function SyaryoInf_Check(ByRef chkFNoHead As String, ByRef chkFNoTail As String) As Short

        Dim SqlCommand As String = ""
        Dim rs As ADODB.Recordset
        Dim Ret As Short
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        SyaryoInf_Check = FAILURE

        '車両情報を取得するSQL文の発行
        SqlCommand = "SELECT * FROM TTB_GDSINF WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(chkFNoHead) & " AND gds_frmno = " & ZZ00_Com.com_convSQL(chkFNoTail)

        'レコードセットのオープン
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, SqlCommand, vbNullString, rs)

        '返り値の判定
        Select Case Ret
            '対象レコード有り
            Case 0
                'お客様コードが一致しない場合はエラーメッセージを出す
                If gWK_CstCD <> ChangeString(rs.Fields("cst_cd").Value) Then
                    Call ZZ00_Com.com_showMessage("BY01E69", Me.hWnd, PushBtn)
                    rs.Close() 'レコードセットクローズ
                    rs = Nothing 'レコードセット解放
                    Me.Enabled = True '画面抑止解除
                    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                    ' MODIFIED esaki
                    ssatBY01.SelectedTab = ssatBY01.TabPages(1)
                    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imtxtFNoHead.Focus() 'フレームナンバーHEADにフォーカス設定
                    Exit Function
                End If
                '対象レコード無し
            Case 1

                'ロックエラー時
            Case 2
                Call ZZ00_Com.com_showMessage("K000E12", Me.hWnd, PushBtn, "BY01", "SyaryoInf_Check")
                rs.Close() 'レコードセットクローズ
                rs = Nothing 'レコードセット解放
                Me.Enabled = True '画面抑止解除
                imtxtFNoHead.Focus() 'フレームナンバーHEADにフォーカス設定
                Exit Function
                'その他エラー時
            Case 3
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "BY01", "SyaryoInf_Check", CStr(SysDB.Errors(0).Number), CStr(SysDB.Errors(0).Description))
                rs = Nothing 'レコードセット解放
                Call ScreenErr() '自画面抑止
                Exit Function
        End Select

        rs.Close() 'レコードセットクローズ
        rs = Nothing 'レコードセット解放

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   車両情報TBLの更新を行う
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/12/11     新規作成
    '--------------------------------------
    Private Function GDSTBLProcess(ByRef sSyodanNo As String) As Short

        Dim sSql As String = "" 'SQL文
        Dim Ret As Short '返り値

        On Error Resume Next
        Err.Clear()

        sSql = "UPDATE TTB_GDSINF SET gds_motlmt="

        If gInfo.gds_motlmt = vbNullString Then
            sSql &= "NULL," '未入力ならNULL
        Else
            sSql = sSql & "#" & Format6(gInfo.gds_motlmt, "YYYY/MM/DD") & "#," '車検期限
        End If

        sSql = sSql & "gds_milarge=" & ZZ00_Com.com_convSQL(gInfo.gds_milarge) & "," '走行距離

        sSql &= "gds_chkdate=" '次回点検

        If gInfo.gds_chkdate = vbNullString Then
            sSql &= "NULL," '未入力ならNULL
        Else
            sSql = sSql & "#" & Format6(gInfo.gds_chkdate, "YYYY/MM/DD") & "#,"
        End If

        sSql = sSql & "last_update=#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "# "

        sSql = sSql & "WHERE gds_frmhed=" & ZZ00_Com.com_convSQL(gInfo.gds_frmhed) & " AND "

        sSql = sSql & "gds_frmno=" & ZZ00_Com.com_convSQL(gInfo.gds_frmno)

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret = cERROTHER Or Ret = cLOCK Then
            GDSTBLProcess = Ret
            rs = Nothing
            Exit Function
        End If

        rs = Nothing

    End Function

    '--------------------------------------
    '概要
    '   売上管理TBLの更新を行う
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/12/12     新規作成
    '--------------------------------------
    Private Function SELLMNGTBLProcess(ByRef sSyodanNo As String) As Short

        Dim sSql As String = "" 'SQL文
        Dim Ret As Short '返り値
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        '売上管理TBLにデータがあるかどうか確認する
        sSql = "SELECT * FROM TTB_SELLMNG WHERE bus_code=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)

        'システムエラー、ロックエラー時
        If Ret = cERROTHER Or Ret = cLOCK Then
            SELLMNGTBLProcess = Ret
            rs = Nothing
            Exit Function

            '該当データ有り
        ElseIf Ret = 0 Then

            'データの削除
            sSql = "DELETE FROM TTB_SELLMNG WHERE bus_code = " & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret = cERROTHER Or Ret = cLOCK Then
                SELLMNGTBLProcess = Ret
                rs = Nothing
                Exit Function
            End If

        End If

        '新規にデータを追加する
        sSql = "INSERT INTO TTB_SELLMNG("
        sSql &= "bus_code," '取引番号
        sSql &= "cst_cd," 'お客様コード
        sSql &= "dept_all," '請求書番号
        sSql &= "dept_date)" '請求日
        sSql &= " VALUES("
        sSql = sSql & ZZ00_Com.com_convSQL(sSyodanNo) & "," '取引番号
        sSql = sSql & ZZ00_Com.com_convSQL(gWK_CstCD) & "," 'お客様コード
        sSql &= "NULL," '請求書番号
        sSql &= "NULL)" '請求日

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
        If Ret = cERROTHER Or Ret = cLOCK Then
            SELLMNGTBLProcess = Ret
            rs = Nothing
            Exit Function
        End If

        SELLMNGTBLProcess = Ret
        rs = Nothing

    End Function

    '--------------------------------------
    '概要
    '   売上管理TBLの削除を行う
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2001/12/12     新規作成
    '--------------------------------------
    Private Function DelSELLMNGTBL(ByRef sSyodanNo As String) As Short

        Dim sSql As String = "" 'SQL文
        Dim Ret As Short '返り値
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        '売上管理TBLにデータがあるかどうか確認する
        sSql = "SELECT * FROM TTB_SELLMNG WHERE bus_code=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""

        Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)

        'システムエラー、ロックエラー時
        If Ret = cERROTHER Or Ret = cLOCK Then
            DelSELLMNGTBL = Ret
            rs = Nothing
            Exit Function

            '該当データ有り
        ElseIf Ret = 0 Then
            'データの削除
            sSql = "DELETE FROM TTB_SELLMNG WHERE bus_code = " & ZZ00_Com.com_convSQL(sSyodanNo) & ""
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret = cERROTHER Or Ret = cLOCK Then
                DelSELLMNGTBL = Ret
                rs = Nothing
                Exit Function
            End If

        End If

        DelSELLMNGTBL = Ret
        rs = Nothing

    End Function

    '--------------------------------------
    '概要
    '商談の画面設定
    '担当者
    '永井
    '履歴
    '   2001/12/16     新規作成
    '   2005/01/11     修正 SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Function ScreenSet_Bsn(ByRef in_SyodanNo As String) As Short

        Dim PushBtn As Short '押下ボタン番号
        Dim sSyodanNo As String = "" '商談番号
        Dim sSql As String = "" 'SQL
        Dim Ret As Short '戻り値
        Dim i As Short 'カウンタ
        Dim str As String = "" '月締年月日
        Dim SSum As String = "" '小計

        On Error Resume Next
        Err.Clear()

        ScreenSet_Bsn = FAILURE

        '--------
        'グリッド設定
        '--------
        Call setFlexgrd(OldBsn)

        '--------
        '情報取得
        '--------
        sSyodanNo = in_SyodanNo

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
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
                Exit Function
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
            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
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
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            gInfo.mny_B_buyouhin = ChangeNumber(.Fields("parts_notx").Value) '部用品合計(非課税)
            gInfo.mny_B_touroku = ChangeNumber(.Fields("gds_expstx_notx").Value) '登録諸費用(非課税)
            gInfo.memo = ChangeString(.Fields("gds_memo").Value) 'メモ

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '消費税額
            gInfo.mny_TaxTaxAmt = ChangeNumber(.Fields("tax_tax_amt").Value) '課税対象合計
            gInfo.mny_TaxParts = ChangeNumber(.Fields("tax_parts").Value) '部品代
            gInfo.mny_TaxItem = ChangeNumber(.Fields("tax_item").Value) '用品代
            gInfo.mny_TaxOil = ChangeNumber(.Fields("tax_oil").Value) '油脂代
            gInfo.mny_TaxLcharge = ChangeNumber(.Fields("tax_lcharge").Value) '工賃計
            gInfo.mny_TaxPartsItem = ChangeNumber(.Fields("tax_parts_tax").Value) '部用品合計
            gInfo.mny_TaxGdsExpstx = ChangeNumber(.Fields("tax_gds_expstx_tax").Value) '登録諸費用
            gInfo.mny_TaxRprDsct = ChangeNumber(.Fields("tax_rpr_dsct").Value) '調整額
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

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
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            gMoneyInfo.mny_hikazei_sum = ChangeNumber(.Fields("notx_amt").Value) '----- 非課税対象合計
            gMoneyInfo.mny_syouhi_zei = ChangeNumber(.Fields("tax").Value) '----- 消費税

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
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

        End With

        '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
        '----------
        '担当者取得
        '----------
        Ret = getPicNM(OldBsn, ChangeNumber(ByVal6(rs.Fields("TTB_RPRSTD.pic_cd").Value)))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

        '------------
        '商品区分取得
        '------------
        Ret = getGdsType(OldBsn, ChangeString(rs.Fields("gds_grpcd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

        '------------
        'メーカー取得
        '------------
        Ret = getMakerNM(OldBsn, ChangeString(rs.Fields("make_cd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

        '------------
        '登録番号取得
        '------------
        Ret = getRgtArea(OldBsn, ChangeString(rs.Fields("gds_rgtarea").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

        '------------
        '修理区分取得
        '------------
        Ret = getRprTyp(OldBsn, ChangeString(rs.Fields("rpr_typecd").Value))
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

        '------------
        '修理内容取得
        '------------
        Ret = getRprCont()
        If Ret <> SUCCESS Then
            Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
            Exit Function
        End If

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
                Ret = ZZ00_Com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "商談情報の表示")
                Exit Function

            Case cERROTHER
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
                Exit Function

            Case cNODATA
                Ret = ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PushBtn, "ScreenSet_Bsn")
                Exit Function

        End Select

        '--------
        '画面設定
        '--------
        rs.MoveFirst()

        With Me.grdMeisai
            .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
            ' MODIFIED NINOMIYA
            ' .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable)
            .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
            For i = 0 To rs.RecordCount - 1
                .TextMatrix(i + 1, cSEIBI_NAIYOU) = rs.Fields("parts_wrknm").Value
                .TextMatrix(i + 1, cBUHIN_NO) = rs.Fields("parts_no").Value
                .TextMatrix(i + 1, cBUNRUI) = rs.Fields("group_cd").Value
                .TextMatrix(i + 1, cSAGYOU) = rs.Fields("wrktype_cd").Value
                '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                .TextMatrix(i + 1, cTANKA) = rs.Fields("prc").Value + rs.Fields("tax_prc").Value '単価(税込)
                .TextMatrix(i + 1, cNTAX_TANKA) = rs.Fields("prc").Value '単価(税抜)
                .TextMatrix(i + 1, cCOUNT) = rs.Fields("cnt").Value '数量
                .TextMatrix(i + 1, cKOUSU) = rs.Fields("hour").Value '工数
                .TextMatrix(i + 1, cKOUTIN) = rs.Fields("lcharge").Value + rs.Fields("tax_lcharge").Value '工賃(税込)
                .TextMatrix(i + 1, cKAZEI) = rs.Fields("tax_typecd").Value '非課税
                .TextMatrix(i + 1, cNTAX_KOUTIN) = rs.Fields("lcharge").Value '工賃(税抜)
                .TextMatrix(i + 1, cSYOHI_TANKA) = rs.Fields("tax_prc").Value '消費税(単価)
                .TextMatrix(i + 1, cSYOHI_KOUTIN) = rs.Fields("tax_lcharge").Value '消費税(工賃)
                '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                Call Me.CalcSmallSum(ByVal6(.TextMatrix(i + 1, cTANKA)), ByVal6(.TextMatrix(i + 1, cCOUNT)), ByVal6(.TextMatrix(i + 1, cKOUSU)), ByVal6(.TextMatrix(i + 1, cKOUTIN)), SSum)
                .TextMatrix(i + 1, cSMALL_SUM) = SSum
                rs.MoveNext()
            Next
            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
            ' $TODO: CELL->TEXTMATRIX: gGrdOldVal: ' gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            gGrdOldVal = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

            '再計算用構造体（明細グリッド）
            ' $TODO: CELL->TEXTMATRIX: gMoneyInfo.mny_meisai = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
            gMoneyInfo.mny_meisai = .Cell(VSFlex7.CellPropertySettings.flexcpText, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)

        End With

        '----------
        '親画面表示
        '----------
        Call Me.ScreenSet()

        If str = vbNullString Then
            With Me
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
                'modified yukuta start
                .btnGetEst.Enabled = True '見積取込ボタン
                'modified yukuta end
                '/////修正 2014/10/22 中村 2014年度改善対応_S /////
                .btnAddRow.Enabled = True '一行追加ボタン
                '/////修正 2014/10/22 中村 2014年度改善対応_E /////
                '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
                .btnDelMeisai.Enabled = True '売上明細一行削除ボタン
                .btnAllDelMeisai.Enabled = True '売上明細全行削除ボタン
                '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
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
            With Me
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
                'modified yukuta start
                .btnGetEst.Enabled = False '見積取込ボタン
                'modified yukuta end
                '/////修正 2014/10/22 中村 2014年度改善対応_S /////
                .btnAddRow.Enabled = False '一行追加ボタン
                '/////修正 2014/10/22 中村 2014年度改善対応_E /////
                '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
                .btnDelMeisai.Enabled = False '売上明細一行削除ボタン
                .btnAllDelMeisai.Enabled = False '売上明細全行削除ボタン
                '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
                .btnPtnYobidasi.Enabled = False '売上パターン呼出ボタン
                .btnPtnTouroku.Enabled = False '売上パターン登録ボタン
                .btnQukKensaku.Enabled = True 'クイック売上検索ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_S /////
                .btnDenpyou.Enabled = True '売上伝票印刷ボタン
                '/////追加 2004/12/21 江崎 Ver4.00 HPT4-0008 対応_E /////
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

        With Me.grdMeisai 'グリッドのフォーカスをトップに設定
            .TopRow = 1
            .Row = 1
            .Col = 0
        End With

        '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
        ' MODIFIED esaki
        ssatBY01.SelectedTab = ssatBY01.TabPages(0)
        '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '  無効請求書の有無チェック
    '担当者
    '  佐藤
    'パラメータ
    '　oDBConn          , I ,   ADODB.Connection
    '　sCstCd           , I ,   お客様コード
    '　dtRegDate        , I ,   登録日／削除日
    '　sChkStr          , O ,   無効になる請求書番号
    '　                         無効になる請求書がない場合は vbNullStringを返す
    '　戻り値           , O ,   0: 成功
    '　                         3: その他エラー
    '履歴
    '  新規作成    2001/12/16
    '---------------------------------------------------------------------------------------------------
    Public Function mnSeikyuCheck(ByRef oDBConn As ADODB.Connection, ByRef sCstCD As String, ByRef dtRegDate As Date, ByRef sChkStr As String) As Short

        Dim nRet As Short
        Dim sSql As String = ""
        Dim sSort As String = ""
        Dim rsTmp As ADODB.Recordset
        Dim nRetButton As Short

        On Error Resume Next
        Err.Clear()

        mnSeikyuCheck = 0

        '無効になる請求書番号を取得
        sSql = "SELECT DISTINCT dept_all FROM TTB_SELLMNG " & "WHERE cst_cd = '" & sCstCD & "' AND IIf(IsNull(dept_date), False, dept_date >= #" & Format6(dtRegDate, "YYYY/MM/DD") & "#) "
        sSort = "dept_all ASC "
        nRet = ZZ00_Com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
        'エラー処理
        Select Case nRet
            Case 3
                rsTmp = Nothing
                Return 3
        End Select

        '無効になる請求書番号の文字列を作成
        sChkStr = vbNullString
        If rsTmp.RecordCount > 0 Then
            rsTmp.MoveFirst()
            Do Until rsTmp.EOF
                sChkStr = sChkStr & rsTmp.Fields("dept_all").Value & ","
                rsTmp.MoveNext()
            Loop
            sChkStr = VB.Left(sChkStr, Len6(sChkStr) - 1)
        End If

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '  請求書の無効化（売上管理テーブル／請求管理テーブル）
    '担当者
    '  佐藤
    'パラメータ
    '　oDBConn          , I ,   ADODB.Connection
    '　sCstCd           , I ,   お客様コード
    '　dtRegDate        , I ,   登録日／削除日
    '　戻り値           , O ,   0: 成功
    '                           2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '  新規作成    2001/12/16
    '---------------------------------------------------------------------------------------------------
    Public Function mnSellMng_SeikyuKill(ByRef oDBConn As ADODB.Connection, ByRef sCstCD As String, ByRef dtRegDate As Date) As Short

        Dim nRet As Short
        Dim sSql As String = ""
        Dim sSort As String = ""
        Dim rsTmp As ADODB.Recordset
        Dim nRetButton As Short

        On Error Resume Next
        Err.Clear()

        mnSellMng_SeikyuKill = 0

        '請求書の無効化（請求管理テーブル）
        sSql = "UPDATE TTB_BILLMNG SET del_flg = -1 " & "WHERE bill_no IN " & " (SELECT dept_all FROM TTB_SELLMNG " & "  WHERE cst_cd = '" & sCstCD & "' AND IIf(IsNull(dept_date), False, dept_date >= #" & Format6(dtRegDate, "YYYY/MM/DD") & "#) " & " )"
        sSort = vbNullString
        nRet = ZZ00_Com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
        'エラー処理
        Select Case nRet
            Case 2
                rsTmp = Nothing
                Return 2
            Case 3
                rsTmp = Nothing
                Return 3
        End Select

        '請求書の無効化（売上管理テーブル）
        sSql = "UPDATE TTB_SELLMNG SET dept_all = Null, dept_date = Null " & "WHERE cst_cd = '" & sCstCD & "' AND dept_date >= #" & Format6(dtRegDate, "YYYY/MM/DD") & "# "
        sSort = vbNullString
        nRet = ZZ00_Com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
        'エラー処理
        Select Case nRet
            Case 2
                rsTmp = Nothing
                Return 2
            Case 3
                rsTmp = Nothing
                Return 3
        End Select

        rsTmp = Nothing
    End Function

    '--------------------------------------
    '概要
    '   WaitFormを表示する
    '担当者
    '   高沢
    'パラメータ
    '   引数名       I/O    コメント
    '   sMsg    　　, I ,   WaitFormに表示するメッセージ
    '   戻り値　なし
    '履歴
    '   2001/10/30  新規作成
    '--------------------------------------
    Public Sub ShowWaitingForm(ByVal sMsg As String)

        With WaitForm
            .Label1(0).Caption = sMsg '----- WaitFormのラベルを修正する
            .Show() '----- WaitFormをモードレス表示する
            DoEvents6() '----- 制御を戻す
            .Visible = True '----- WaitFormを見せる
        End With

    End Sub

    '--------------------------------------
    '概要
    '全行削除ボタン押下時、確認メッセージを出力し、ＯＫであれば
    'グリッド上の全レコードを削除する
    '担当者
    '橋本
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2002/11/05  新規作成    Ver2.01 調整項目No302対応
    '--------------------------------------
    Private Sub btnAllDelMeisai_Click() Handles btnAllDelMeisai.Click

        Dim Ret As Short '戻り値
        Dim Cnt As Short 'カウンタ
        Dim Cnt2 As Short 'カウンタ
        Dim PushBtn As Short '押下ボタン

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        For Cnt = 1 To 25

            With grdMeisai

                If .TextMatrix(Cnt, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(Cnt, cBUHIN_NO) <> vbNullString Or .TextMatrix(Cnt, cBUNRUI) <> vbNullString Or .TextMatrix(Cnt, cSAGYOU) <> vbNullString Or .TextMatrix(Cnt, cTANKA) <> vbNullString Or .TextMatrix(Cnt, cCOUNT) <> vbNullString Or .TextMatrix(Cnt, cKOUSU) <> vbNullString Or .TextMatrix(Cnt, cKOUTIN) <> vbNullString Or .TextMatrix(Cnt, cKAZEI) = -1 Then

                    Ret = ZZ00_Com.com_showMessage("BY01Q73", Me.hWnd, PushBtn)
                    If PushBtn = MsgBoxResult.Ok Then
                        'グリッドの固定行以外をクリアする
                        ' MODIFIED NINOMIYA
                        .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                        '非課税チェックに初期値０を入れる
                        For Cnt2 = 1 To 25
                            .TextMatrix(Cnt2, cKAZEI) = 0
                        Next
                        'グリッドの先頭左上のセルにフォーカスを当てる
                        .TopRow = 1
                        .Row = 1
                        .Col = 1
                    End If
                    'ループを抜ける
                    Exit For
                End If
            End With
        Next

        Me.Enabled = True

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub lblCstName_Change() Handles lblCstName.TextChanged

        On Error Resume Next
        Err.Clear()

        txtCust.Text = lblCstName.Text

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub ssatBY01_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatBY01.SelectedIndexChanged
        'TODO :Private Sub ssatBY01_BeforeTabClick(ByVal NewTab As ActiveTabs.SSTab, ByVal Cancel As ActiveTabs.SSReturnBoolean) Handles ssatBY01.BeforeTabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(ssatBY01.TabCount) - 1
            ssatBY01.TabPages(i).Image = hitosquk.My.Resources.Resources.bmp9004
        Next

        ssatBY01.SelectedTab.Image = hitosquk.My.Resources.Resources.bmp9007

    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub setBuyCarMTCY()

        On Error Resume Next
        Err.Clear()

        txtMTCY.Text = Trim(cmbKisyu.Text) & " / " & Trim(cmbType.Text) & " / " & Trim(cmbColor.Text) & " / " & Trim(cmbNensiki.Text)

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
    '--------------------------------------
    '概要
    'frmBY01のタイトルを設定する
    '担当者
    'FUJISAKU
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   sAddTitle   , I ,   frmBY01のCaptionに追加する文字列
    '返り値
    '   なし
    '履歴
    '           2004/12/16  新規作成    VER4.00対応(調整項目2:パターン名表示)
    '--------------------------------------
    Public Sub setBY01Title(Optional ByVal sAddTitle As String = "")

        On Error Resume Next
        Err.Clear()

        '引数が無い場合は業務名のみを設定する
        If Trim(sAddTitle) = "" Then
            Me.Caption = FORM_DEF_TITLE
        Else
            Me.Caption = FORM_DEF_TITLE & "　～" & sAddTitle & "～"
        End If

    End Sub

    '********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

    '********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
    '--------------------------------------
    '概要
    '   接触履歴TBLの検索を行い、レコードが存在する場合は更新
    '   レコードが存在しない場合は追加を行う。
    '担当者
    '   相良
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   sSyodanNo   , I ,   商談番号
    '   cntCause    , I ,   接触内容
    '   mode        , I ,   処理モード
    '                       (0:追加処理, 1:更新処理, 2:削除処理)
    '返り値          , O ,  処理結果
    '                       (0:正常, 1:対象データ無,
    '                       2:ロック失敗, 3:その他エラー)
    '履歴
    '   2004/12/17     新規作成
    '--------------------------------------
    Private Function makRecordCntHst(ByRef sSyodanNo As String, ByRef CntCause As String, ByRef Mode As Short) As Object

        Dim RtnCode As Short '返却値
        Dim SqlString As String = "SELECT * FROM HTB_CNTHST WHERE " & "(bsn_cd     = " & ZZ00_Com.com_convSQL(sSyodanNo) & ") AND " & "(bsn_statcd = '32')" 'SQL文作成用

        '接触履歴存在チェック

        RtnCode = ZZ00_Com.com_makNewRecordset(SysDB, SqlString, vbNullString, rs)

        Select Case RtnCode
            Case 0
                '接触履歴更新
                SqlString = "UPDATE HTB_CNTHST SET cst_cd='" & gWK_CstCD & "',"
                SqlString = SqlString & "cst_cntdate=#" & gInfo.uriage_day & "#,"
                SqlString = SqlString & "cntcause= " & ZZ00_Com.com_convSQL(CntCause) & ","
                SqlString = SqlString & "last_update =#" & Format6(gUpdateTime, "YYYY/MM/DD HH:NN:SS") & "#"

                SqlString = SqlString & " WHERE bsn_cd=" & ZZ00_Com.com_convSQL(sSyodanNo) & ""
                RtnCode = ZZ00_Com.com_makNewRecordset(SysDB, SqlString, vbNullString, rs)
                If RtnCode = cERROTHER Or RtnCode = cLOCK Then
                    Return RtnCode
                End If

            Case 1
                '接触履歴追加

                RtnCode = SessyokuRirekiTBLInsert(sSyodanNo, Mode)
                If RtnCode <> SUCCESS Then
                    Return RtnCode
                End If

            Case Else
                'ロックエラー、あるいはその他のエラー
                Return RtnCode

        End Select

    End Function

    '********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********

    '--------------------------------------
    '概要
    '   e-JIBAI総合メニュー起動
    '担当者
    '   江崎
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2004/12/21     新規作成
    '--------------------------------------
    Private Sub btneJIBAI_Menu_Click() Handles btneJIBAI_MENU.Click

        Dim Ret As Short

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '自画面抑止

        'e-JIBAIメインメニュー起動
        Ret = ZZ00_Com.com_kick_eJIBAI(eJIBAI_MMenu, gInfo.str_eJibaiGW, str_eJIBAI)

        DoEvents6()
        Me.Enabled = True '抑止解除

        Me.SetFocus()

    End Sub

    '--------------------------------------
    '概要
    '   e-JIBAI前契約引き込み起動
    '担当者
    '   江崎
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2004/12/21     新規作成
    '--------------------------------------
    Private Sub btneJIBAI_JIBAI_Click() Handles btneJIBAI_JIBAI.Click

        Dim Ret As Short

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False '自画面抑止

        Call Sub_eJIBAI_Clear() '----- 構造体（eJIBAI）クリア
        Call Sub_eJIBAI_Kakunou() '----- 構造体（eJIBAI）セット

        'e-JIBAI証明書作成画面起動
        Ret = ZZ00_Com.com_kick_eJIBAI(eJIBAI_RData, gInfo.str_eJibaiGW, str_eJIBAI)

        DoEvents6()
        Me.Enabled = True '抑止解除

        Me.SetFocus()

    End Sub

    '--------------------------------------
    '概要
    'e-JBIAI構造体をクリア
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '返り値
    '無し
    '履歴
    '       新規作成    2004/12/20
    '--------------------------------------
    Private Sub Sub_eJIBAI_Clear()

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        With str_eJIBAI
            .regkana = vbNullString '   登録番号（かな）
            .regno = vbNullString '   登録番号（番号）
            .bsn_date = vbNullString '   成約日（受付日）（売上日）
            .f_no = vbNullString '   フレームナンバー(Fhead-Fno)
            .cal_term = vbNullString '   保険期間（製品商談のみ設定）
            .md_kbn = vbNullString '   MD区分（製品商談のみ設定）
            .motlmt = vbNullString '   車検期限
            .zip_no_1 = vbNullString '   郵便番号1
            .zip_no_2 = vbNullString '   郵便番号2
            .add_1 = vbNullString '   住所1
            .add_2 = vbNullString '   住所2
            .add_3 = vbNullString '   住所3
            .cst_nm1 = vbNullString '   お客様漢字1
            .cst_nm2 = vbNullString '   お客様漢字2
            .cst_nmkn1 = vbNullString '   お客様カナ1
            .cst_nmkn2 = vbNullString '   お客様カナ2
            .tel_no = vbNullString '   電話番号
            .car_cd = vbNullString '   自動車種別区分（製品商談のみ設定）
        End With

    End Sub

    '--------------------------------------
    '概要
    'e-JBIAI構造体に画面表示項目を格納
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '返り値
    '無し
    '履歴
    '       新規作成    2004/12/20
    '--------------------------------------
    Private Sub Sub_eJIBAI_Kakunou()

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        With str_eJIBAI
            .regkana = imtxtTrkNoKana.Text '   登録番号（かな）
            .regno = imtxtTrkNoNum.Text '   登録番号（番号）
            .bsn_date = Format6(imdatUriage.Text, "yyyymmdd") '   成約日（受付日）（売上日）
            .f_head = imtxtFNoHead.Text '   フレームナンバー(Fhead)
            .f_no = imtxtFNoTail.Text '   フレームナンバー(Fno)
            .cal_term = vbNullString '   保険期間（製品商談のみ設定）
            .md_kbn = vbNullString '   MD区分（製品商談のみ設定）
            If IsDate6(Format6(imdatSyaken.Text, "yyyy/mm/dd")) Then '   車検期限
                .motlmt = Format6(imdatSyaken.Text, "yyyymmdd")
            Else
                .motlmt = vbNullString
            End If
            .zip_no_1 = VB.Left(impstPostNo.Value, 3) '   郵便番号1
            .zip_no_2 = Mid(impstPostNo.Value, 4) '   郵便番号2
            .add_1 = lblAdress1.Text '   住所1
            .add_2 = lblAdress2.Text '   住所2
            .add_3 = lblAdress3.Text '   住所3
            .cst_nm1 = gInfo.cst_fstname '   お客様漢字1
            .cst_nm2 = gInfo.cst_lstname '   お客様漢字2
            .cst_nmkn1 = gInfo.cst_fstkana '   お客様カナ1
            .cst_nmkn2 = gInfo.cst_lstkana '   お客様カナ2
            If lblTel.Caption <> vbNullString Then '   電話番号
                .tel_no = lblTel.Caption '------電話番号が入っている場合
            ElseIf lblMobileTel.Caption <> vbNullString Then
                .tel_no = lblMobileTel.Caption '------携帯番号だけが入っている場合
            Else
                .tel_no = vbNullString '------電話番号なし
            End If
            .car_cd = vbNullString '   自動車種別区分（製品商談のみ設定）
        End With

    End Sub

    '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
    '--------------------------------------
    '概要
    '税込金額と税率より税抜き金額を算出する
    '担当者
    '相良
    'ﾊﾟﾗﾒｰﾀ
    '   curKingaku      ,I      ,税込金額
    '   strTax          ,I      ,税率(店舗マスタより取得した文字列)
    '   戻り値          ,O      ,税抜き金額
    '履歴
    '       新規作成    2005/01/11
    '--------------------------------------
    Private Function fnc_ZeinukiKingaku(ByVal curKingaku As Decimal, ByVal strTax As Decimal) As Decimal

        Dim wkTax As Decimal
        Dim wkCalc As Decimal

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '税率チェック
        If IsNull6(strTax) = True Or strTax = 0 Then
            '設定されていない場合(又は消費税率なし)は税込金額を税抜き金額として終了
            Return curKingaku
        Else
            wkTax = (CDbl(strTax) / 100) + 1
        End If

        '税抜き計算
        wkCalc = curKingaku / wkTax
        '切り上げ
        Return Int(Abs6(wkCalc) * -1) * (Math.Sign(wkCalc) * -1)

    End Function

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
    Private Function Tax_Change(ByRef Param As Short, ByRef Tax As Decimal) As Decimal

        On Error Resume Next
        Err.Clear()

        Dim CurTax As Decimal = 1 + (gInfo.csm_tax / 100)

        Select Case Param
            Case 0
                Return CDbl(NumChang(Fix(Tax * CurTax)))
            Case 1
                Dim change As Decimal = NumChang(Tax / CurTax)
                Return CDbl(NumChang(Int(Abs6(change) * -1) * (Math.Sign(change) * -1)))
        End Select

    End Function

    '--------------------------------------
    '概要
    '引数で渡されたデータが空文字だった場合0をいれて返却する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'sFields        , O ,         Field
    '返り値
    '履歴
    '           新規作成          2001/08/23
    '--------------------------------------
    Public Function NumChang(ByRef sFields As Object) As Decimal

        '-エラーオブジェクトの初期化-
        On Error Resume Next
        Err.Clear()

        If TypeOf sFields Is String AndAlso (sFields Is Nothing OrElse String.Empty.Equals(sFields) OrElse IsNull6(sFields)) Then
            Return 0
        Else
            Return CType(sFields, Decimal)
        End If

    End Function

    '--------------------------------------
    '概要
    '明細行の税抜き金額、消費税、小計を算出する。合計計算・調整額計算用。
    '担当者
    '相良
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       新規作成    2005/01/12
    '--------------------------------------
    Private Sub Sub_ReCalc_Grid()

        Dim curCalcSum As Decimal
        Dim curCalcRevrate As Decimal
        Dim nRowIdx As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        With grdMeisai
            For nRowIdx = .FixedRows To .Rows - 1
                '税込単価より税抜き単価を自動計算する
                If .TextMatrix(nRowIdx, cTANKA) <> vbNullString Then
                    '税区分
                    If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, nRowIdx, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                        '課税の場合
                        .TextMatrix(nRowIdx, cNTAX_TANKA) = fnc_ZeinukiKingaku(CDec(.TextMatrix(nRowIdx, cTANKA)), gInfo.csm_tax) '単価(税抜)
                        .TextMatrix(nRowIdx, cSYOHI_TANKA) = .TextMatrix(nRowIdx, cTANKA) - .TextMatrix(nRowIdx, cNTAX_TANKA) '消費税額(単価)
                    Else
                        '非課税の場合
                        .TextMatrix(nRowIdx, cNTAX_TANKA) = .TextMatrix(nRowIdx, cTANKA) '単価(税抜)
                        .TextMatrix(nRowIdx, cSYOHI_TANKA) = 0 '消費税額(単価)
                    End If
                Else
                    .TextMatrix(nRowIdx, cNTAX_TANKA) = vbNullString '単価(税抜)
                    .TextMatrix(nRowIdx, cSYOHI_TANKA) = vbNullString '消費税額(単価)
                End If

                '税込工賃より税抜き工賃を自動計算する
                If .TextMatrix(nRowIdx, cKOUTIN) <> vbNullString Then
                    '税区分
                    If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, nRowIdx, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then
                        '課税の場合
                        .TextMatrix(nRowIdx, cNTAX_KOUTIN) = fnc_ZeinukiKingaku(CDec(.TextMatrix(nRowIdx, cKOUTIN)), gInfo.csm_tax) '工賃(税抜)
                        .TextMatrix(nRowIdx, cSYOHI_KOUTIN) = .TextMatrix(nRowIdx, cKOUTIN) - .TextMatrix(nRowIdx, cNTAX_KOUTIN) '消費税額(工賃)算出
                    Else
                        '非課税の場合
                        .TextMatrix(nRowIdx, cNTAX_KOUTIN) = .TextMatrix(nRowIdx, cKOUTIN) '工賃(税抜)
                        .TextMatrix(nRowIdx, cSYOHI_KOUTIN) = 0 '消費税額(工賃)算出
                    End If
                Else
                    .TextMatrix(nRowIdx, cNTAX_KOUTIN) = vbNullString '工賃(税抜)
                    .TextMatrix(nRowIdx, cSYOHI_KOUTIN) = vbNullString '消費税額(工賃)算出
                End If

                '小計計算
                Call grdMeisai_BeforeRowColChange(nRowIdx, cTANKA, 0, 0, False)
            Next
        End With

    End Sub

    '--------------------------------------
    '概要
    'ﾌﾚｰﾑﾅﾝﾊﾞｰから車両テーブルを読み込み、
    'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEADとｴﾝｼﾞﾝﾅﾝﾊﾞｰを取得する。
    '担当者
    '   相良
    'ﾊﾟﾗﾒｰﾀ
    'FNoHead   , I ,フレームナンバーヘッド
    'FNoTail   , I ,フレームナンバー
    'ENoHead   , O ,エンジンナンバーヘッド
    'ENoTail   , O ,エンジンナンバー
    '戻り値    , O ,処理結果
    '   成功        ：SUCCESS=0
    '   検索ﾚｺｰﾄﾞ0件：cNODATA = 1
    '   ロック失敗  ：cLOCK=2
    '   その他エラー：cERROTHER=3
    '履歴
    '           2005/01/14                  新規作成
    '--------------------------------------
    Public Function GetEngineNo(ByRef FNoHead As String, ByRef FNoTail As String, ByRef ENoHead As String, ByRef ENoTail As String) As Short

        Dim intRet As Short '戻り値
        Dim strSQL As String = "" 'ＳＱＬ文字列
        Dim objRec As ADODB.Recordset 'ﾚｺｰﾄﾞｾｯﾄ

        On Error Resume Next
        Err.Clear()

        '返却値設定(その他のｴﾗｰ)
        GetEngineNo = cERROTHER

        'SQL作成
        strSQL = "SELECT "
        strSQL &= " gds_enghed, "
        strSQL &= " gds_engno "
        strSQL &= " FROM "
        strSQL &= " TTB_GDSINF "
        strSQL &= " WHERE "
        strSQL = strSQL & " gds_frmhed=" & ZZ00_Com.com_convSQL(FNoHead)
        strSQL = strSQL & " AND gds_frmno=" & ZZ00_Com.com_convSQL(FNoTail)
        strSQL &= " AND del_flg=0"

        intRet = ZZ00_Com.com_makNewRecordset(SysDB, strSQL, "", objRec)
        'クエリの結果によって格納する値を変更する。
        If intRet = SUCCESS Then
            'DBからｴﾝｼﾞﾝﾅﾝﾊﾞｰを設定
            ENoHead = ChangeString(ByVal6(objRec.Fields("gds_enghed").Value))
            ENoTail = ChangeString(ByVal6(objRec.Fields("gds_engno").Value))
        Else
            ENoHead = vbNullString
            ENoTail = vbNullString
        End If

        objRec = Nothing
        '返却値設定
        Return intRet

    End Function

    '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

    '--------------------------------------
    '概要
    'グリッドの設定を行う
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Sub setFlexgrd(ByRef Flg As Short)

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short = ZZ00_Com.com_initFlexGrid(grdMeisai, 14, cMEISAI_LINE + 1, 0, 1) '戻り値
        Ret = 0 ' $TODO: Ret = 0 '上記ZZ00_Com.com_initFlexGrid共通修正待ち
        Dim sSql As String = "" 'SQL文字列
        Dim str As String = "" '作業用

        '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        If Ret <> SUCCESS Then
            gExitCode = 7
            Unload6(WaitForm)
            Unload6(Me)
            Exit Sub
        End If

        With grdMeisai
            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            ''**** << 2004/01/29 NAGAI-EDIT-START (VER 3.00) >> ****
            ''**** << 2004/01/29 NAGAI-EDIT-E N D (VER 3.00) >> ****
            '列幅の設定
            '.ColWidth(cSEIBI_NAIYOU) = 2600 '整備内容
            '.ColWidth(cBUHIN_NO) = 1500 '部品番号
            '.ColWidth(cBUNRUI) = 590 '分類
            '.ColWidth(cSAGYOU) = 590 '作業
            '.ColWidth(cTANKA) = 790 '単価(税込)
            '.ColWidth(cNTAX_TANKA) = 790 '単価(税抜)
            '.ColWidth(cCOUNT) = 790 '数量
            '.ColWidth(cKOUSU) = 790 '工数
            '.ColWidth(cKOUTIN) = 790 '工賃
            '.ColWidth(cSMALL_SUM) = 790 '小計
            '.ColWidth(cKAZEI) = 750 '非課税
            .ColWidth(cSEIBI_NAIYOU) = .Width * (28 / 103)
            .ColWidth(cBUHIN_NO) = .Width * (14 / 103)
            .ColWidth(cBUNRUI) = .Width * (6 / 103)
            .ColWidth(cSAGYOU) = .Width * (6 / 103)
            .ColWidth(cTANKA) = .Width * (7 / 103)
            .ColWidth(cNTAX_TANKA) = .Width * (7 / 103)
            .ColWidth(cCOUNT) = .Width * (6 / 103)
            .ColWidth(cKOUSU) = .Width * (6 / 103)
            .ColWidth(cKOUTIN) = .Width * (7 / 103)
            .ColWidth(cSMALL_SUM) = .Width * (7 / 103)
            .ColWidth(cKAZEI) = .Width * (6 / 103)
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '列名の設定
            .TextMatrix(0, cSEIBI_NAIYOU) = "整備内容（部品名又は作業名）"
            .TextMatrix(0, cBUHIN_NO) = "部品番号"
            .TextMatrix(0, cBUNRUI) = "分類"
            .TextMatrix(0, cSAGYOU) = "作業"
            .TextMatrix(0, cTANKA) = "単価(込)"
            .TextMatrix(0, cNTAX_TANKA) = "単価(抜)"
            .TextMatrix(0, cCOUNT) = "数量"
            .TextMatrix(0, cKOUSU) = "工数"
            .TextMatrix(0, cKOUTIN) = "工賃"
            .TextMatrix(0, cSMALL_SUM) = "小計"
            .TextMatrix(0, cKAZEI) = "非課税"
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '列名の表示位置設定
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cSEIBI_NAIYOU) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '整備内容
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cBUHIN_NO) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '部品番号
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cBUNRUI) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '分類
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cSAGYOU) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '作業
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cTANKA) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '単価(税込)
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cNTAX_TANKA) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '単価(税抜)
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cCOUNT) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '数量
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cKOUSU) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '工数
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cKOUTIN) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '工賃
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cSMALL_SUM) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '小計
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, cKAZEI) = VSFlex7.AlignmentSettings.flexAlignCenterCenter '非課税
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '列名の表示位置設定
            .ColAlignment(cTANKA) = VSFlex7.AlignmentSettings.flexAlignRightCenter '単価(税込)
            .ColAlignment(cNTAX_TANKA) = VSFlex7.AlignmentSettings.flexAlignRightCenter '単価(税抜)
            .ColAlignment(cCOUNT) = VSFlex7.AlignmentSettings.flexAlignRightCenter '数量
            .ColAlignment(cKOUSU) = VSFlex7.AlignmentSettings.flexAlignRightCenter '工数
            .ColAlignment(cKOUTIN) = VSFlex7.AlignmentSettings.flexAlignRightCenter '工賃
            .ColAlignment(cSMALL_SUM) = VSFlex7.AlignmentSettings.flexAlignRightCenter '小計
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            .ColDataType(cKAZEI) = VSFlex7.DataTypeSettings.flexDTBoolean 'チェックボックス設定

            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            'ｺﾝﾎﾞﾎﾞｯｸｽ設定
            .ColComboList(cBUNRUI) = "#;|" & "#0;部品|" & "#1;用品|" & "#2;油脂|" & "#3;工賃|" & "#4;登録A|" & "#5;登録B"
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            .Editable = VSFlex7.EditableSettings.flexEDKbd

            '----------------------
            '修理明細作業区分TBL読込
            '----------------------
            '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
            If Flg = OldBsn Then
                sSql = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE ORDER BY dsp_num"
            Else
                sSql = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE WHERE del_flg=0 ORDER BY dsp_num"
            End If
            '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********
            Ret = ZZ00_Com.com_makNewRecordset(SysDB, sSql, vbNullString, rs)
            If Ret <> SUCCESS Then
                rs.Close()
                rs = Nothing
                gExitCode = 7
                Unload6(WaitForm)
                Unload6(Me)
                Exit Sub
            End If
            ' $TODO: str = .BuildComboList(rs, "*wrktype_nm", "wrktype_cd")
            ' str = .BuildComboList(rs, "*wrktype_nm", "wrktype_cd")
            str = .BuildComboList(rs, FieldList:="*wrktype_nm", KeyField:="wrktype_cd", BackColor:="")
            .ColComboList(3) = "#;|" & str

            '---------------
            'ソート情報初期化
            '---------------
            gSortCol = cSEIBI_NAIYOU
            gSortOrder = cSORT_ASC

            '入力規制
            '********<< 2005/01/11 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            .ColFormat(cTANKA) = "#,###,##0" '単価(税込)
            .ColFormat(cNTAX_TANKA) = "#,###,##0" '単価(税抜)
            ' 2015/12/08 START
            'CType(grdMeisai, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cNTAX_TANKA).AllowEditing = False
            ' 2015/12/08 END
            .ColFormat(cCOUNT) = "##0.0" '数量
            .ColFormat(cKOUSU) = "##0.0" '工数
            .ColFormat(cKOUTIN) = "#,###,##0" '工賃
            .ColFormat(cSMALL_SUM) = "###,###,###,##0" '小計

            '非表示カラム設定
            .ColHidden(cNTAX_KOUTIN) = True '工賃(税抜)
            .ColHidden(cSYOHI_TANKA) = True '消費税額(単価)
            .ColHidden(cSYOHI_KOUTIN) = True '消費税額(工賃)
            '********<< 2005/01/11 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

            'modified yukuta start
            '入力不可（イベント制御ではなく初期設定で定義）
            ' 2015/12/08 START
            'CType(grdMeisai, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cNTAX_TANKA).AllowEditing = False   '単価（税込）
            ' 2015/12/08 END
            CType(grdMeisai, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cSMALL_SUM).AllowEditing = False    '小計
            'modified yukuta end
            '********<< 2023/09/05 KAWACHI-START   Ver5.90対応（インボイス対応） >>********
            CType(grdMeisai, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cTANKA).AllowEditing = False    '単価(税込)
            '********<< 2023/09/05 KAWACHI-END   Ver5.90対応（インボイス対応） >>********

        End With

    End Sub

    '--------------------------------------
    '概要
    '担当者プルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getPicNM(ByRef Flg As Short, ByRef Item As Short) As Short

        ' $TODO: On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT pic_cd, pic_nm " 'SQL文字列

        getPicNM = FAILURE

        '----------
        '担当者取得
        '----------
        '担当者コンボのSQL文
        sSql &= " FROM MTB_PICNM "
        sSql &= " WHERE del_flg=0 "
        If Flg = 1 Then
            sSql = sSql & " OR  pic_cd = " & Item
        End If
        sSql &= " ORDER BY dsp_num"

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, drpTantou, , False)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '商品区分プルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getGdsType(ByRef Flg As Short, ByRef Item As Short) As Short

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT gds_grpcd, gds_grpnm " 'SQL文字列

        getGdsType = FAILURE

        '------------
        '商品区分取得
        '------------
        '商品区分コンボのSQL文
        sSql &= " FROM MTB_GDSTYPE "
        sSql &= " WHERE del_flg=0 "
        If Flg = 1 Then
            sSql = sSql & " OR  gds_grpcd = " & Item
        End If
        sSql &= " ORDER BY dsp_num"

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, drpSyohin, , True)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    'メーカープルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getMakerNM(ByRef Flg As Short, ByRef Item As Short) As Short

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT maker_cd, maker_name " 'SQL文字列

        getMakerNM = FAILURE

        '------------
        'メーカー取得
        '------------
        'メーカー名コンボのSQL文
        sSql &= " FROM MTB_MAKER "
        sSql &= " WHERE del_flg=0 "
        If Flg = 1 Then
            sSql = sSql & " OR  maker_cd = " & Item
        End If
        sSql &= " ORDER BY dsp_num"

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, drpMaker, , True)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '登録番号(地区)プルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getRgtArea(ByRef Flg As Short, ByRef Item As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT rgtarea_cd, rgtarea " 'SQL文字列

        getRgtArea = FAILURE

        '------------
        '登録番号取得
        '------------
        '登録地区コンボのSQL文
        sSql &= " FROM MTB_RGTAREA "
        sSql &= " WHERE del_flg=0 "
        If Flg = 1 Then
            sSql = sSql & " OR  rgtarea = " & ZZ00_Com.com_convSQL(Item)
        End If
        sSql &= " ORDER BY dsp_num"

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbTrkNoTiku, , True)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '修理区分プルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getRprTyp(ByRef Flg As Short, ByRef Item As Short) As Short

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT rprtype_cd, rprtype " 'SQL文字列

        getRprTyp = FAILURE

        '------------
        '修理区分取得
        '------------
        '修理区分コンボのSQL文
        sSql &= " FROM MTB_RPRTYPE "
        sSql &= " WHERE del_flg=0 "
        If Flg = 1 Then
            sSql = sSql & " OR  rprtype_cd = " & Item
        End If
        sSql &= " ORDER BY dsp_num"

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, drpSyriKbn, , True)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '修理内容プルダウン作成
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
    '返り値
    '履歴
    '           2006/02/13                  新規作成(VER4.03対応)
    '--------------------------------------
    Public Function getRprCont() As Short

        On Error Resume Next
        Err.Clear()

        Dim Ret As Short '戻り値
        Dim sSql As String = "SELECT rprcont_cd, rprcont " & " FROM MTB_RPRCONT " & " ORDER BY dsp_num" 'SQL文字列

        getRprCont = FAILURE

        '------------
        '修理内容取得
        '------------
        '修理内容コンボのSQL文

        Ret = ZZ00_Com.com_setComboData(SysDB, sSql, cmbSyriNaiyo, , False)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        Return SUCCESS

    End Function

    Private Sub imnumHaiki_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumHaiki.LostFocus
        If imnumHaiki.Text = "" Then
            imnumHaiki.Value = Nothing
        End If
    End Sub

    Private Sub imnumSkKyori_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumSkKyori.LostFocus
        If imnumSkKyori.Text = "" Then
            imnumSkKyori.Value = Nothing
        End If
    End Sub

    'modified yukuta start
    '新グリッドへ置き換えによって事象発生しないため削除
    'Private Sub grdMeisai_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMeisai.Enter
    '    If grdMeisai.Row = 1 Then
    '        '初期起動時に１行目をクリックしても入力モードにならない・ＩＭＥが変わらない不具合の対応
    '        '２行目を指定しているが、この後クリックイベントにより１行目へ移動する
    '        grdMeisai.Row = 2
    '    End If
    'End Sub
    'modified yukuta end

    'modified yukuta start
    '--------------------------------------
    '概要
    'String型の数字をDecimal型に変換する
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    'strValue   変換対象
    '返り値
    'CStrToDec  Decimal型の数値
    '--------------------------------------
    Private Function CStrToDec(ByVal strValue As String) As Decimal
        On Error GoTo CStrToDec_Err
        If strValue = vbNullString Then
            CStrToDec = 0
        Else
            CStrToDec = CDec(strValue)
        End If
        Exit Function
CStrToDec_Err:
        CStrToDec = 0
    End Function

    '--------------------------------------
    '概要
    'String配列から対象文字列を検索し配列番号を取得する
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    'strArray()         String配列
    'strRef             検索対象文字列
    '返り値
    'SerchStringArray   検索対象の配列番号
    '--------------------------------------
    Private Function SerchStringArray(ByVal strArray() As String, ByVal strRef As String) As Integer
        Dim i As Integer
        For i = 0 To strArray.Count - 1
            If strArray(i) = strRef Then
                SerchStringArray = i
                Exit Function
            End If
        Next
        '該当なし
        SerchStringArray = 0
    End Function

    '--------------------------------------
    '概要
    '作業区分マスタをもとに名称からキーを取得するためのハッシュテーブルを作成する
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    'ht         ハッシュテーブル
    'OldFlg     削除レコード表示切替
    '--------------------------------------
    Private Function MakeHashtableSagyo(Optional ByVal OldFlg As Boolean = False) As Hashtable
        Dim strSQL As String
        Dim Ret As Integer

        '修理明細作業区分マスタ読込
        If OldFlg = True Then
            strSQL = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE ORDER BY dsp_num"
        Else
            strSQL = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE WHERE del_flg = 0 ORDER BY dsp_num"
        End If
        Ret = ZZ00_Com.com_makNewRecordset(SysDB, strSQL, vbNullString, rs)
        If Ret <> SUCCESS Then
            rs.Close()
            rs = Nothing
            gExitCode = 7
            Unload6(Me)
            Exit Function
        End If

        'ハッシュテーブル作成
        MakeHashtableSagyo = New Hashtable
        Do Until rs.EOF
            MakeHashtableSagyo.Add(rs.Fields("wrktype_nm").Value, rs.Fields("wrktype_cd").Value)
            rs.MoveNext()
        Loop

        'レコードセットクローズ
        rs.Close()
        rs = Nothing

    End Function

    '--------------------------------------
    '概要
    '見積内容取込ボタン押下時、ＣＳＶファイルより
    'データを取得し、グリッド上に追加出力する
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2013/11/18 新規作成（修理商談参照）
    '--------------------------------------
    Private Sub btnGetEst_Click() Handles btnGetEst.Click

        Dim PushBtn As Short '押下ボタン番号
        Dim Flg As Short 'データ有無フラグ
        Dim grdOldVal As String = "" 'データ退避領域

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Flg = 0

        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_S /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_E /////

        '自画面抑止
        DoEvents6()
        Me.Enabled = False

        'CSVデータ取得
        If getCsvData() = FAILURE Then
            '自画面抑止解除
            DoEvents6()
            Me.Enabled = True

            Exit Sub
        End If

        'm_ChgNum_Flg = CHANGED

        '自画面抑止解除
        DoEvents6()
        Me.Enabled = True

        grdMeisai.TopRow = 1
        grdMeisai.Row = 1
        grdMeisai.Col = 0

    End Sub

    '--------------------------------------
    '概要
    'CSVファイルよりデータを取得し、データのチェックを行う
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2013/11/18 新規作成（修理商談参照）
    '--------------------------------------
    Private Function getCsvData() As Short

        Dim Cnt As Integer ' 汎用カウンタ
        Dim nlnFileNum As Short ' 読込ファイルのファイルナンバー
        Dim FileLineNo As Integer 'ファイル行数
        Dim FilePath As String = "" ' ファイルパス
        Dim FileLine As String = "" ' ファイル内容
        Dim SpltData2() As String ' ファイル内容分割データ：データ部
        Dim CntList As Integer ' 作業リストのリストカウント
        Dim Index As Integer ' インデックス
        Dim Flg As Short ' 判定用フラグ
        Dim Group As String = "" ' 分類
        Dim TaxType As Short ' 税区分
        Dim PushBtn As Short ' 押下ボタン番号
        Dim Ret As Short ' 戻り値
        Dim SqlCommand As String = "" ' SQL文
        Dim Sagyou As String = "" '作業区分コード
        Dim smallsum As String = "" '小計
        Dim i As Short 'カウンタ 2002/11/05追加
        Dim nCntCom As Short 'カンマ数 2002/11/05追加
        Dim nHopsVerFlg As Short 'HOPSファイルバージョンフラグ 2002/11/05追加
        Dim dlgResult As DialogResult

        Dim wkCalcTax As Decimal '作業用消費税率(税率 / 100 + 1)

        Const HOPSVER2 As String = "HOPS200"
        Const HOPSVER3 As String = "HOPS300"

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        getCsvData = FAILURE ' 戻り値設定

        Dim HOPSDir As String = "" 'HOPSファイルの格納ディレクトリ名

        'ファイルパス取得
        Ret = ZZ00_Com.com_getEnvParam("PATH_HOPSDATA", HOPSDir)
        Select Case Ret
            Case 1
                'ファイル無しエラー
                Call ZZ00_Com.com_showMessage("SY01E44", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
                Exit Function ' 処理終了

            Case 2, 3
                'その他エラー
                Call ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PushBtn, "", "getCsvData", CStr(Ret), "CSVファイルパス取得エラー") ' メッセージ出力（エラー）
                Exit Function ' 処理終了

        End Select

        'CancelError プロパティをTrueに設定
        'OpenFileDialog1.CancelError = True

        'Flags プロパティ設定
        OpenFileDialog1.ShowReadOnly = False

        'リスト ボックスに表示されるフィルタ設定
        OpenFileDialog1.Filter = "ＣＳＶファイル(*.csv)|*.csv"

        'デフォルトのディレクトリ設定
        OpenFileDialog1.InitialDirectory = HOPSDir

        ' デフォルトの選択ファイル名
        OpenFileDialog1.FileName = ""

        ' [ファイルを開く] ダイアログ ボックス表示
        dlgResult = OpenFileDialog1.ShowDialog()

        'キャンセル押下時、処理を抜ける
        If dlgResult = Windows.Forms.DialogResult.Cancel Then
            Exit Function
        End If

        FilePath = OpenFileDialog1.FileName

        nlnFileNum = FreeFile6()
        FileOpen6(nlnFileNum, FilePath, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)

        If Err.Number <> 0 Then
            'ファイルオープンエラー
            Call ZZ00_Com.com_showMessage("SY01E44", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
            Exit Function ' 処理終了
        End If

        FileLineNo = 0
        Cnt = 0

        '明細行の最終入力行取得
        With grdMeisai
            For i = .FixedRows To .Rows - 1
                If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(i, cBUHIN_NO) <> vbNullString Or .TextMatrix(i, cBUNRUI) <> vbNullString Or .TextMatrix(i, cSAGYOU) <> vbNullString Or .TextMatrix(i, cTANKA) <> vbNullString Or .TextMatrix(i, cCOUNT) <> vbNullString Or .TextMatrix(i, cKOUSU) <> vbNullString Or .TextMatrix(i, cKOUTIN) <> vbNullString Or .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, cKAZEI) = VSFlex7.CellCheckedSettings.flexChecked Then
                    Cnt = i
                End If
            Next
        End With

        '退避
        With grdMeisai
            grdOldVal = ZZ00_Com.GetGridCellRangeVB6VSFlex(grdMeisai, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
        End With
        grdMeisai.Redraw = VSFlex7.RedrawSettings.flexRDNone

        '作業用消費税率(税率 / 100 + 1)
        If gInfo.csm_tax = 0 Then
            wkCalcTax = 1
        Else
            wkCalcTax = CDec(gInfo.csm_tax) / 100 + 1
        End If

        Do While Not EOF6(nlnFileNum)

            FileLine = FileLineInput6(nlnFileNum) ' ファイル読み込み

            '************************************************************
            '*      ＨＯＰＳファイルのヘッダ部チェック
            '************************************************************
            If FileLineNo = 0 Then

                '１レコード目のカンマ数取得
                nCntCom = 0
                For i = 1 To Len6(FileLine)
                    If Mid(FileLine, i, 1) = "," Then
                        nCntCom += 1
                    End If
                Next

                '１レコード目のカンマ数により、対象ファイルのバージョンを判定
                Select Case nCntCom
                    Case 2 'Ver2以降のHOPSファイルとみなす
                        nHopsVerFlg = 2
                    Case 9 'Ver1のHOPSファイルとみなす
                        nHopsVerFlg = 1 'このフラグは使用しないが、念のため代入
                    Case Else 'ファイルフォーマットエラー
                        '退避情報の復活
                        With grdMeisai
                            ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                        End With

                        Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, "ヘッダ行") ' メッセージ出力（エラー）
                        FileClose6(nlnFileNum) ' ファイルクローズ
                        Exit Function
                End Select

                '対象ファイルがVer2以降の場合、バージョン識別をチェック
                '*** HITOS改造Ver2.01では、HOPSVer2ファイルのみ固定で対応します ***
                If nHopsVerFlg = 2 Then

                    If VB.Left(FileLine, 7) = HOPSVER2 Then
                        'Ver2の場合、なにもしない
                    ElseIf VB.Left(FileLine, 7) = HOPSVER3 Then
                        'HITOS改造Ver4.00で、HOPSVer3に対応します。
                        nHopsVerFlg = 3
                    Else
                        '退避情報の復活
                        With grdMeisai
                            ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) '----- 明細グリッド
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                        End With
                        Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, "ヘッダ行") ' メッセージ出力（エラー）
                        FileClose6(nlnFileNum) ' ファイルクローズ
                        Exit Function
                    End If

                    '対象ファイルがVer2以降の場合、ファイルの２行目からがデータ行
                    If nHopsVerFlg >= 2 Then
                        FileLine = FileLineInput6(nlnFileNum) ' ファイル読み込み
                    End If
                End If
            End If

            '************************************************************
            '*      グリッドの行数チェック
            '************************************************************
            If Cnt > 119 Then '***** 明細グリッドが１２０件を超えてしまう場合

                '退避情報の復活
                With grdMeisai
                    ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, grdMeisai.FixedRows, grdMeisai.FixedCols, grdMeisai.Rows - 1, grdMeisai.Cols - 1) '----- 明細グリッド
                    .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                End With

                Call ZZ00_Com.com_showMessage("SY01E98", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
                FileClose6(nlnFileNum) ' ファイルクローズ
                Exit Function ' 処理終了
            End If

            '************************************************************
            '*      件数チェック
            '************************************************************
            If FileLineNo > 119 Then '***** データが１２０件以上あった場合

                '退避情報の復活
                With grdMeisai
                    ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                End With

                Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, FileLineNo) ' メッセージ出力（エラー）
                FileClose6(nlnFileNum) ' ファイルクローズ
                Exit Function ' 処理終了
            End If

            FileLineNo += 1 ' カウントアップ

            '************************************************************
            '*      単項目チェック
            '************************************************************
            If CheckData(FileLine, FileLineNo, SpltData2, nHopsVerFlg) = FAILURE Then '***** チェックエラー時
                'エラーメッセージは呼び先で表示
                '退避情報の復活も呼び先で実行
                FileClose6(nlnFileNum) ' ファイルクローズ
                Exit Function ' 処理終了
            End If

            '************************************************************
            '*      部品名の「*」を「半角スペース」に変換
            '************************************************************
            SpltData2(1) = Replace(SpltData2(1), "*", " ")

            '************************************************************
            '*      フォーマットチェック
            '************************************************************
            '数量に対するフォーマットチェックは、Ver2以降の場合のみ行う
            If nHopsVerFlg >= 2 Then
                If SpltData2(IIf(CShort(nHopsVerFlg = 2), 6, 7)) <> "" Then
                    If Mid(SpltData2(IIf(CShort(nHopsVerFlg = 2), 6, 7)), 4, 1) <> "." Then '***** 数量の４桁目が小数点固定ではない場合
                        '退避情報の復活
                        With grdMeisai
                            ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                        End With

                        Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
                        FileClose6(nlnFileNum) ' ファイルクローズ
                        Exit Function ' 処理終了
                    End If
                End If
            End If

            If nHopsVerFlg <= 2 Then
                If SpltData2(7) <> "" Then
                    If Mid(SpltData2(7), 4, 1) <> "." Then '***** 工数の４桁目が小数点固定ではない場合

                        '退避情報の復活
                        With grdMeisai
                            ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                        End With

                        Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
                        FileClose6(nlnFileNum) ' ファイルクローズ
                        Exit Function ' 処理終了
                    End If
                End If
            ElseIf nHopsVerFlg = 3 Then
                If SpltData2(8) <> "" Then
                    If Mid(SpltData2(8), 4, 1) <> "." Then '***** 工数の４桁目が小数点固定ではない場合

                        '退避情報の復活
                        With grdMeisai
                            ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
                        End With

                        Call ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
                        FileClose6(nlnFileNum) ' ファイルクローズ
                        Exit Function ' 処理終了
                    End If
                End If
            End If

            '************************************************************
            '*      分類区分の変換
            '************************************************************
            If SpltData2(3) <> "" Then
                Select Case CInt(SpltData2(3))
                    Case 1, 2, 3, 4, 5, 6
                        Group = CStr(CInt(SpltData2(3)) - 1)
                    Case Else ' 上記以外
                        Group = ""
                End Select
            Else
                Group = ""
            End If

            '************************************************************
            '*      作業区分の変換
            '************************************************************
            If SpltData2(4) <> "" Then
                Select Case CInt(SpltData2(4))
                    Case 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12
                        Sagyou = CStr(CInt(SpltData2(4)))
                    Case Else
                        Sagyou = ""
                End Select
            Else
                Sagyou = ""
            End If

            '************************************************************
            '*      グリッド表示
            '************************************************************
            With grdMeisai
                .TextMatrix(Cnt + 1, cSEIBI_NAIYOU) = SpltData2(1) '作業内容
                .TextMatrix(Cnt + 1, cBUHIN_NO) = SpltData2(2) '部品番号
                .TextMatrix(Cnt + 1, cBUNRUI) = Group '分類
                .TextMatrix(Cnt + 1, cSAGYOU) = Sagyou '作業

                'Ver識別
                If nHopsVerFlg <= 2 Then 'Ver1・Ver2の場合、税抜き金額より税込金額を計算する
                    '単価(税込)、単価(税抜)、消費税額(単価)を設定
                    If SpltData2(5) = "" Then '単価未入力
                        .TextMatrix(Cnt + 1, cTANKA) = SpltData2(5)
                        .TextMatrix(Cnt + 1, cNTAX_TANKA) = SpltData2(5)
                        .TextMatrix(Cnt + 1, cSYOHI_TANKA) = SpltData2(5)
                    Else
                        '課税区分
                        If SpltData2(9) = "1" Then '課税区分：課税
                            .TextMatrix(Cnt + 1, cTANKA) = CStr(Fix(CInt(SpltData2(5)) * wkCalcTax))
                            .TextMatrix(Cnt + 1, cNTAX_TANKA) = CStr(CInt(SpltData2(5)))
                            .TextMatrix(Cnt + 1, cSYOHI_TANKA) = .TextMatrix(Cnt + 1, cTANKA) - .TextMatrix(Cnt + 1, cNTAX_TANKA)
                        Else '課税区分：非課税
                            .TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(5)))
                            .TextMatrix(Cnt + 1, cNTAX_TANKA) = CStr(CInt(SpltData2(5)))
                            .TextMatrix(Cnt + 1, cSYOHI_TANKA) = "0"
                        End If
                    End If
                ElseIf nHopsVerFlg = 3 Then 'Ver3の場合、税込金額より税抜き金額を計算する
                    '単価(税込)、単価(税抜)、消費税額(単価)を設定
                    If SpltData2(6) = "" Then '単価(税込)未入力
                        .TextMatrix(Cnt + 1, cTANKA) = SpltData2(6)
                        .TextMatrix(Cnt + 1, cNTAX_TANKA) = SpltData2(6)
                        .TextMatrix(Cnt + 1, cSYOHI_TANKA) = SpltData2(6)
                    Else
                        '課税区分
                        If SpltData2(11) = "1" Then '課税区分：課税
                            .TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(6)))
                            .TextMatrix(Cnt + 1, cNTAX_TANKA) = CStr(fnc_ZeinukiKingaku(CDec(SpltData2(6)), gInfo.csm_tax))
                            .TextMatrix(Cnt + 1, cSYOHI_TANKA) = .TextMatrix(Cnt + 1, cTANKA) - .TextMatrix(Cnt + 1, cNTAX_TANKA)
                        Else '課税区分：非課税
                            .TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(6)))
                            .TextMatrix(Cnt + 1, cNTAX_TANKA) = CStr(CInt(SpltData2(6)))
                            .TextMatrix(Cnt + 1, cSYOHI_TANKA) = "0"
                        End If
                    End If

                End If

                If nHopsVerFlg <= 2 Then
                    If SpltData2(6) = "" Then
                        .TextMatrix(Cnt + 1, cCOUNT) = SpltData2(6)
                    Else
                        .TextMatrix(Cnt + 1, cCOUNT) = CStr(CDec(SpltData2(6))) '数量
                    End If
                ElseIf nHopsVerFlg = 3 Then
                    If SpltData2(7) = "" Then
                        .TextMatrix(Cnt + 1, cCOUNT) = SpltData2(7)
                    Else
                        .TextMatrix(Cnt + 1, cCOUNT) = CStr(CDec(SpltData2(7))) '数量
                    End If
                End If

                If nHopsVerFlg <= 2 Then
                    If SpltData2(7) = "" Then
                        .TextMatrix(Cnt + 1, cKOUSU) = SpltData2(7)
                    Else
                        .TextMatrix(Cnt + 1, cKOUSU) = CStr(CDec(SpltData2(7))) '工数
                    End If
                ElseIf nHopsVerFlg = 3 Then
                    If SpltData2(8) = "" Then
                        .TextMatrix(Cnt + 1, cKOUSU) = SpltData2(8)
                    Else
                        .TextMatrix(Cnt + 1, cKOUSU) = CStr(CDec(SpltData2(8))) '工数
                    End If
                End If

                'Ver識別
                If nHopsVerFlg <= 2 Then 'Ver1・Ver2の場合、税抜き金額より税込金額を計算する
                    '工賃(税込)、工賃(税抜)、消費税額(工賃)を設定
                    If SpltData2(8) = "" Then '工賃未入力
                        .TextMatrix(Cnt + 1, cKOUTIN) = SpltData2(8)
                        .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = SpltData2(8)
                        .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = SpltData2(8)
                    Else
                        '課税区分
                        If SpltData2(9) = "1" Then '課税区分：課税
                            .TextMatrix(Cnt + 1, cKOUTIN) = CStr(Fix(CInt(SpltData2(8)) * wkCalcTax))
                            .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = CStr(CInt(SpltData2(8)))
                            .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = .TextMatrix(Cnt + 1, cKOUTIN) - .TextMatrix(Cnt + 1, cNTAX_KOUTIN)
                        Else '課税区分：非課税
                            .TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(8)))
                            .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = CStr(CInt(SpltData2(8)))
                            .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = "0"
                        End If
                    End If
                ElseIf nHopsVerFlg = 3 Then 'Ver3の場合、税込金額より税抜き金額を計算する
                    '工賃(税込)、工賃(税抜)、消費税額(工賃)を設定
                    If SpltData2(10) = "" Then '工賃(税込)未入力
                        .TextMatrix(Cnt + 1, cKOUTIN) = SpltData2(10)
                        .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = SpltData2(10)
                        .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = SpltData2(10)
                    Else
                        '課税区分
                        If SpltData2(11) = "1" Then '課税区分：課税
                            .TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(10)))
                            .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = CStr(fnc_ZeinukiKingaku(CDec(SpltData2(10)), gInfo.csm_tax))
                            .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = .TextMatrix(Cnt + 1, cKOUTIN) - .TextMatrix(Cnt + 1, cNTAX_KOUTIN)
                        Else '課税区分：非課税
                            .TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(10)))
                            .TextMatrix(Cnt + 1, cNTAX_KOUTIN) = CStr(CInt(SpltData2(10)))
                            .TextMatrix(Cnt + 1, cSYOHI_KOUTIN) = "0"
                        End If
                    End If

                End If

                .Row = Cnt + 1
                .Col = cKAZEI
                If nHopsVerFlg <= 2 Then
                    If SpltData2(9) = "1" Then
                        .CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked '課税区分：課税
                    Else
                        .CellChecked = VSFlex7.CellCheckedSettings.flexChecked '課税区分：非課税
                    End If
                ElseIf nHopsVerFlg = 3 Then
                    If SpltData2(11) = "1" Then
                        .CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked '課税区分：課税
                    Else
                        .CellChecked = VSFlex7.CellCheckedSettings.flexChecked '課税区分：非課税
                    End If
                End If

                Call CalcSmallSum(ByVal6(.TextMatrix(Cnt + 1, cTANKA)), ByVal6(.TextMatrix(Cnt + 1, cCOUNT)), ByVal6(.TextMatrix(Cnt + 1, cKOUSU)), ByVal6(.TextMatrix(Cnt + 1, cKOUTIN)), smallsum)
                .TextMatrix(Cnt + 1, cSMALL_SUM) = smallsum
            End With

            Cnt += 1 ' カウントアップ

        Loop
        grdMeisai.Redraw = VSFlex7.RedrawSettings.flexRDDirect

        FileClose6(nlnFileNum) ' ファイルクローズ

        Return SUCCESS ' 戻り値設定

    End Function

    '--------------------------------------
    '概要
    ' CSVデータに対するチェック設定を行い、単項目毎のチェックを行う
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2013/11/18 新規作成（修理商談参照）
    '--------------------------------------
    Private Function CheckData(ByVal FileLine As String, ByVal FileLineNo As Integer, ByRef SpltData() As String, ByVal nVerNo As Short) As Short
        Dim CheckContent As gtypCheckContent '単項目チェック方法
        Dim PushBtn As Short '押下ボタン番号

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        CheckData = FAILURE

        'HOPSバージョン識別
        If nVerNo <= 2 Then 'HOPS Ver1 or 2
            '----- 単項目チェックデータ用意
            ReDim CheckContent.CheckDetail(10) 'メモリ確保

            '全体
            CheckContent.ItemNo = 10 '項目数
            CheckContent.Delimiter = "," 'デリミタ

            '使用可能文字
            CheckContent.CheckDetail(1).AbleChar = GCHECKCHAR_NUMBER 'ソートNo
            CheckContent.CheckDetail(2).AbleChar = "" '部品名
            CheckContent.CheckDetail(3).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET & GCHECKCHAR_MARK '部品番号
            CheckContent.CheckDetail(4).AbleChar = GCHECKCHAR_NUMBER '分類
            CheckContent.CheckDetail(5).AbleChar = GCHECKCHAR_NUMBER '作業
            CheckContent.CheckDetail(6).AbleChar = GCHECKCHAR_NUMBER '単価
            CheckContent.CheckDetail(7).AbleChar = GCHECKCHAR_NUMBER & "." '数量
            CheckContent.CheckDetail(8).AbleChar = GCHECKCHAR_NUMBER & "." '工数
            CheckContent.CheckDetail(9).AbleChar = GCHECKCHAR_NUMBER '工賃
            CheckContent.CheckDetail(10).AbleChar = "1" '税区分

            '使用不可能文字
            CheckContent.CheckDetail(1).NotAbleChar = "" 'ソートNo
            CheckContent.CheckDetail(2).NotAbleChar = GCHECKCHAR_DBBANNED & "," '部品名
            CheckContent.CheckDetail(3).NotAbleChar = GCHECKCHAR_DBBANNED & "," '部品番号
            CheckContent.CheckDetail(4).NotAbleChar = "" '分類
            CheckContent.CheckDetail(5).NotAbleChar = "" '作業
            CheckContent.CheckDetail(6).NotAbleChar = GCHECKCHAR_MARK & "," '単価
            CheckContent.CheckDetail(7).NotAbleChar = "" '数量
            CheckContent.CheckDetail(8).NotAbleChar = "" '工数
            CheckContent.CheckDetail(9).NotAbleChar = "" '工賃
            CheckContent.CheckDetail(10).NotAbleChar = "" '税区分

            '最大項目長
            CheckContent.CheckDetail(1).MaxLength = 3 'ソートNo
            CheckContent.CheckDetail(2).MaxLength = 100 '部品名
            CheckContent.CheckDetail(3).MaxLength = 15 '部品番号
            CheckContent.CheckDetail(4).MaxLength = 4 '分類
            CheckContent.CheckDetail(5).MaxLength = 4 '作業
            CheckContent.CheckDetail(6).MaxLength = 7 '単価
            CheckContent.CheckDetail(7).MaxLength = 5 '数量
            CheckContent.CheckDetail(8).MaxLength = 5 '工数
            CheckContent.CheckDetail(9).MaxLength = 7 '工賃
            CheckContent.CheckDetail(10).MaxLength = 1 '税区分
            '可変長固定長
            CheckContent.CheckDetail(1).FixLength = genmFixLength.genmFixLengthVariable 'ソートNo
            CheckContent.CheckDetail(2).FixLength = genmFixLength.genmFixLengthVariable '部品名
            CheckContent.CheckDetail(3).FixLength = genmFixLength.genmFixLengthVariable '部品番号
            CheckContent.CheckDetail(4).FixLength = genmFixLength.genmFixLengthVariable '分類
            CheckContent.CheckDetail(5).FixLength = genmFixLength.genmFixLengthVariable '作業
            CheckContent.CheckDetail(6).FixLength = genmFixLength.genmFixLengthVariable '単価
            CheckContent.CheckDetail(7).FixLength = genmFixLength.genmFixLengthVariable '数量
            CheckContent.CheckDetail(8).FixLength = genmFixLength.genmFixLengthVariable '工数
            CheckContent.CheckDetail(9).FixLength = genmFixLength.genmFixLengthVariable '工賃
            CheckContent.CheckDetail(10).FixLength = genmFixLength.genmFixLengthVariable '税区分
            '必須項目
            CheckContent.CheckDetail(1).Essential = False 'ソートNo
            CheckContent.CheckDetail(2).Essential = False '部品名
            CheckContent.CheckDetail(3).Essential = False '部品番号
            CheckContent.CheckDetail(4).Essential = False '分類
            CheckContent.CheckDetail(5).Essential = False '作業
            CheckContent.CheckDetail(6).Essential = False '単価
            CheckContent.CheckDetail(7).Essential = False '数量
            CheckContent.CheckDetail(8).Essential = False '工数
            CheckContent.CheckDetail(9).Essential = False '工賃
            CheckContent.CheckDetail(10).Essential = False '税区分
        ElseIf nVerNo = 3 Then 'HOPS Ver1 or 2
            '----- 単項目チェックデータ用意
            ReDim CheckContent.CheckDetail(12) 'メモリ確保

            '全体
            CheckContent.ItemNo = 12 '項目数
            CheckContent.Delimiter = "," 'デリミタ

            '使用可能文字
            CheckContent.CheckDetail(1).AbleChar = GCHECKCHAR_NUMBER 'ソートNo
            CheckContent.CheckDetail(2).AbleChar = "" '部品名
            CheckContent.CheckDetail(3).AbleChar = GCHECKCHAR_NUMBER & GCHECKCHAR_ALPHABET & GCHECKCHAR_MARK '部品番号
            CheckContent.CheckDetail(4).AbleChar = GCHECKCHAR_NUMBER '分類
            CheckContent.CheckDetail(5).AbleChar = GCHECKCHAR_NUMBER '作業
            CheckContent.CheckDetail(6).AbleChar = GCHECKCHAR_NUMBER '単価(税抜)
            CheckContent.CheckDetail(7).AbleChar = GCHECKCHAR_NUMBER '単価(税込)
            CheckContent.CheckDetail(8).AbleChar = GCHECKCHAR_NUMBER & "." '数量
            CheckContent.CheckDetail(9).AbleChar = GCHECKCHAR_NUMBER & "." '工数
            CheckContent.CheckDetail(10).AbleChar = GCHECKCHAR_NUMBER '工賃(税抜)
            CheckContent.CheckDetail(11).AbleChar = GCHECKCHAR_NUMBER '工賃(税込)
            CheckContent.CheckDetail(12).AbleChar = "1" '税区分

            '使用不可能文字
            CheckContent.CheckDetail(1).NotAbleChar = "" 'ソートNo
            CheckContent.CheckDetail(2).NotAbleChar = GCHECKCHAR_DBBANNED & "," '部品名
            CheckContent.CheckDetail(3).NotAbleChar = GCHECKCHAR_DBBANNED & "," '部品番号
            CheckContent.CheckDetail(4).NotAbleChar = "" '分類
            CheckContent.CheckDetail(5).NotAbleChar = "" '作業
            CheckContent.CheckDetail(6).NotAbleChar = GCHECKCHAR_MARK & "," '単価(税抜)
            CheckContent.CheckDetail(7).NotAbleChar = GCHECKCHAR_MARK & "," '単価(税込)
            CheckContent.CheckDetail(8).NotAbleChar = "" '数量
            CheckContent.CheckDetail(9).NotAbleChar = "" '工数
            CheckContent.CheckDetail(10).NotAbleChar = "" '工賃(税抜)
            CheckContent.CheckDetail(11).NotAbleChar = "" '工賃(税込)
            CheckContent.CheckDetail(12).NotAbleChar = "" '税区分

            '最大項目長
            CheckContent.CheckDetail(1).MaxLength = 3 'ソートNo
            CheckContent.CheckDetail(2).MaxLength = 100 '部品名
            CheckContent.CheckDetail(3).MaxLength = 15 '部品番号
            CheckContent.CheckDetail(4).MaxLength = 4 '分類
            CheckContent.CheckDetail(5).MaxLength = 4 '作業
            CheckContent.CheckDetail(6).MaxLength = 7 '単価(税抜)
            CheckContent.CheckDetail(7).MaxLength = 7 '単価(税込)
            CheckContent.CheckDetail(8).MaxLength = 5 '数量
            CheckContent.CheckDetail(9).MaxLength = 5 '工数
            CheckContent.CheckDetail(10).MaxLength = 7 '工賃(税抜)
            CheckContent.CheckDetail(11).MaxLength = 7 '工賃(税込)
            CheckContent.CheckDetail(12).MaxLength = 1 '税区分
            '可変長固定長
            CheckContent.CheckDetail(1).FixLength = genmFixLength.genmFixLengthVariable 'ソートNo
            CheckContent.CheckDetail(2).FixLength = genmFixLength.genmFixLengthVariable '部品名
            CheckContent.CheckDetail(3).FixLength = genmFixLength.genmFixLengthVariable '部品番号
            CheckContent.CheckDetail(4).FixLength = genmFixLength.genmFixLengthVariable '分類
            CheckContent.CheckDetail(5).FixLength = genmFixLength.genmFixLengthVariable '作業
            CheckContent.CheckDetail(6).FixLength = genmFixLength.genmFixLengthVariable '単価(税抜)
            CheckContent.CheckDetail(7).FixLength = genmFixLength.genmFixLengthVariable '単価(税込)
            CheckContent.CheckDetail(8).FixLength = genmFixLength.genmFixLengthVariable '数量
            CheckContent.CheckDetail(9).FixLength = genmFixLength.genmFixLengthVariable '工数
            CheckContent.CheckDetail(10).FixLength = genmFixLength.genmFixLengthVariable '工賃(税抜)
            CheckContent.CheckDetail(11).FixLength = genmFixLength.genmFixLengthVariable '工賃(税込)
            CheckContent.CheckDetail(12).FixLength = genmFixLength.genmFixLengthVariable '税区分
            '必須項目
            CheckContent.CheckDetail(1).Essential = False 'ソートNo
            CheckContent.CheckDetail(2).Essential = False '部品名
            CheckContent.CheckDetail(3).Essential = False '部品番号
            CheckContent.CheckDetail(4).Essential = False '分類
            CheckContent.CheckDetail(5).Essential = False '作業
            CheckContent.CheckDetail(6).Essential = False '単価(税抜)
            CheckContent.CheckDetail(7).Essential = False '単価(税込)
            CheckContent.CheckDetail(8).Essential = False '数量
            CheckContent.CheckDetail(9).Essential = False '工数
            CheckContent.CheckDetail(10).Essential = False '工賃(税抜)
            CheckContent.CheckDetail(11).Essential = False '工賃(税込)
            CheckContent.CheckDetail(12).Essential = False '税区分
        End If

        '----- 単項目チェック
        If gCheckSingleItem(FileLine, FileLineNo, CheckContent, SpltData) = FAILURE Then

            With grdMeisai
                ' TODO: CELL TEST OK
                ZZ00_Com.SetGridCellRangeVB6VSFlex(grdMeisai, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                .Redraw = VSFlex7.RedrawSettings.flexRDDirect
            End With

            If ZZ00_Com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) = FAILURE Then
                Exit Function
            End If
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '単項目チェック
    '指定された文字列より項目を取り出し、個々に単項目チェックを行う。
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    'InDat          , I ,      チェック対象文字列
    'CheckContent   , O ,      チェック方法
    'SpltData       , O ,      項目別情報
    '返り値         , O ,       処理結果（GRETVAL_OK：正常、GRETVAL_NG：異常、GRETVAL_CHKERR：チェックエラー）
    '履歴
    '            新規作成    2013/11/15（修理商談を参考）
    '--------------------------------------
    Public Function gCheckSingleItem(ByVal InDat As String, ByVal FileLineNo As Integer, ByRef CheckContent As gtypCheckContent, ByRef SpltData() As String) As Short

        Dim Cnt As Integer

        '-エラーオブジェクトの初期化-
        Err.Clear()
        On Error Resume Next

        '----- 項目分割
        SpltData = Split6(InDat, CheckContent.Delimiter, -1, CompareMethod.Binary)

        '----- 項目数チェック
        If UBound6(SpltData) <> CheckContent.ItemNo - 1 Then
            Return GRETVAL_CHKERR
        End If

        '----- 使用文字チェック
        For Cnt = 0 To UBound6(SpltData)
            If gCheckString(SpltData(Cnt), CheckContent.CheckDetail(Cnt + 1).AbleChar, CheckContent.CheckDetail(Cnt + 1).NotAbleChar) <> GRETVAL_OK Then
                Return GRETVAL_CHKERR
            End If
        Next

        '----- 項目長チェック
        For Cnt = 0 To UBound6(SpltData)
            '設定が固定長のデータの場合
            If CheckContent.CheckDetail(Cnt + 1).FixLength = genmFixLength.genmFixLengthFixed Then
                ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
                If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(SpltData(Cnt)) <> CheckContent.CheckDetail(Cnt + 1).MaxLength Then
                    Return GRETVAL_CHKERR
                End If
                '設定が可変長のデータの場合
            Else
                ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
                If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(SpltData(Cnt)) > CheckContent.CheckDetail(Cnt + 1).MaxLength Then
                    Return GRETVAL_CHKERR
                End If
            End If
        Next

        '----- 必須チェック
        For Cnt = 0 To UBound6(SpltData)
            If CheckContent.CheckDetail(Cnt + 1).Essential = True Then
                If Trim(SpltData(Cnt)) = "" Then
                    Return GRETVAL_CHKERR
                End If
            End If
        Next

        Return GRETVAL_OK

    End Function

    '--------------------------------------
    '概要
    '文字列チェック
    '指定された文字列のチェックを行う
    '担当者
    '徃田
    'ﾊﾟﾗﾒｰﾀ
    'CheckStr          , I ,     　チェック対象文字列
    'AbleChar          , I ,       使用可能文字
    'NotAbleChar       , I ,       使用不可能文字
    '返り値            , O ,        処理結果（GRETVAL_OK：正常、GRETVAL_CHKERR：チェックエラー）
    '履歴
    '                 新規作成    2013/11/15（修理商談を参考）
    '--------------------------------------
    Public Function gCheckString(ByVal CheckStr As String, Optional ByVal AbleChar As String = "", Optional ByVal NotAbleChar As String = "") As Short

        Dim Cnt As Integer

        '-エラーオブジェクトの初期化-
        Err.Clear()
        On Error Resume Next

        '使用可能文字チェック
        If AbleChar <> "" Then
            For Cnt = 1 To Len6(CheckStr)
                If InStr(1, AbleChar, Mid(CheckStr, Cnt, 1), CompareMethod.Binary) = 0 Then
                    Return GRETVAL_CHKERR
                End If
            Next
        End If

        '使用不可能文字チェック
        If NotAbleChar <> "" Then
            For Cnt = 1 To Len6(CheckStr)
                If InStr(1, NotAbleChar, Mid(CheckStr, Cnt, 1), CompareMethod.Binary) <> 0 Then
                    Return GRETVAL_CHKERR
                End If
            Next
        End If

        Return GRETVAL_OK

    End Function

    Public Function fncN2DZ(ByVal Target As Object) As Object
        If Target.ToString = "" Then
            Return 0
        Else
            Return Target
        End If
    End Function
    'modified yukuta end

    'add nakamura start
    '--------------------------------------
    '概要
    '一行追加ボタン押下時、グリッドの行数が上限値でない場合は、
    '新規行を一行追加する
    '担当者
    '中村祐貴
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2014/10/16  新規作成
    '--------------------------------------
    Private Sub btnAddRow_Click() Handles btnAddRow.Click

        Dim cnt As Integer 'ループ用カウンタ
        Dim noInput As Boolean '行の入力有無判定フラグ（true:入力なし、false：入力あり）
        Dim nPushBtn As Short 'メッセージウィンドウでの押下ボタン
        Dim selRow As Integer '選択行保存用変数

        With grdMeisai
            '.Row=0である場合、ヘッダの上に行が追加されてしまうため、.Row=1に変更する
            If .Row = 0 Then
                .Row = 1
            End If
            '選択行を保存する
            selRow = .Row
            'グリッドの最終行に値が入力されているか判定する
            noInput = True
            '一列目から「非課税」列までのセルに入力があるかチェックする
            For cnt = 0 To cKAZEI
                '「非課税」列以外の場合、空文字かどうかを判定する
                If cnt <> cKAZEI Then
                    If .TextMatrix(cMEISAI_LINE, cnt) <> "" Then
                        '空文字でない場合、フラグをfalseにする
                        noInput = False
                    End If
                    '「非課税」列(セルの内容がチェックボックス)の場合、値が0かどうかを判定する
                Else
                    If .ValueMatrix(cMEISAI_LINE, cnt) <> 0 Then
                        noInput = False
                    End If
                End If
            Next
            '最終行に入力がない場合、行の追加を行う
            If noInput Then
                '選択していた行の一つ上に行を挿入する
                .AddItem(Nothing, .Row)
                '/////修正 2014/12/16 中村 2014年度改善_インシデント002対応_S /////
                '追加行の「非課税」列に0を設定する
                .TextMatrix(selRow, cKAZEI) = 0
                '/////修正 2014/12/16 中村 2014年度改善_インシデント002対応_E /////
                '行を追加した分、最終行(空行)を削除する
                .RemoveItem()
                'フォーカスを追加した行の一列目に設定する
                .Row = selRow
                .Col = 0
            Else
                '最終行に入力がある場合、行を追加できない旨のエラーメッセージを出力する
                Call ZZ00_Com.com_showMessage("K000E41", Me.hWnd, nPushBtn, cMEISAI_LINE) 'メッセージ表示
            End If
        End With
    End Sub

    'add nakamura end

End Class
