' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module modZK01

	'--------------------------------------
	'概要
	'共通処理（仕入・下取）　業務処理
	'担当者
	'橋本真矢
	'履歴
	'          新規作成2001/10/17
	'--------------------------------------
	
	'*****変数宣言
	
    Public ZZ00_com As Object 'HITOS共通関数オブジェクト
    Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト

    Public g_EndCd As Short '終了コード
    Public g_ErrInf As String = "" 'エラー情報
    Public g_SprStcCd As String = "" '仕入在庫情報番号
    Public g_LstUpdDate As String = "" '今回使用する最終更新日時
    Public g_CtlDate As Date '管理年月
    Public prop_Car_LstUpdDate As String = "" 'プロパティで返す最終更新日時（車両）
    Public prop_Stock_LstUpdDate As String = "" 'プロパティで返す最終更新日時（仕入）

    '*****エラーメッセージ出力用
    Private Myhwnd As Integer 'ウインドウハンドル
    Private Myld As String = "" '業務ID
    Private ErrMod As String = "" 'エラー発生関数名
    Private ErrNum As String = "" 'エラーナンバー
    Private ErrDes As String = "" 'エラーメッセージ

    '***定数宣言
    Public Const PGCANCEL As Short = 99
    'キャンセル
    Public Const DUPLICATE1 As Integer = -2147467259
    '重複エラー
    Public Const DUPLICATE2 As Integer = -2147217887
    '重複エラー

    '*****SQL文作成用構造体定義
    Friend Structure stSQL

        Public stcno As String '仕入在庫番号
        Public buydiv As String '仕入区分コード
        Public gdsdiv As String '商品区分コード
        Public useddiv As String '新中区分コード
        Public buyercd As String '仕入先コード
        Public buydate As String '仕入年月日
        Public makercd As String 'メーカーコード
        Public strctgcd As String '自店カテゴリコード
        Public strcatcd As String 'カタログカテゴリコード
        Public gdsmodel As String '機種
        Public gdstype As String 'タイプ
        Public gdsclr As String 'カラー
        Public gdsyear As String '年式
        Public hmmodel As String '社内機種
        Public hmtype As String '社内タイプ
        Public hmhes As String 'HES名
        Public frmhed As String 'フレームナンバーHEAD
        Public frmno As String 'フレームナンバー
        Public enghed As String 'エンジンナンバーHEAD
        Public engno As String 'エンジンナンバー
        Public gdsted As String '排気量
        Public gdsdist As String '走行距離
        Public buyprc As String '仕入価格
        Public taxcd As String '税込・税抜区分コード
        Public tax As String '消費税
        Public buyprcnotax As String '仕入価格（税抜）
        Public prcmod As String '仕切修正
        Public rprprc As String '加修費
        Public stcprc As String '商品原価
        Public stdprc As String '標準小売価格
        Public whcd As String '置場所コード
        Public whdate As String '入庫年月日
        Public exaper As String '完検証有効期限
        Public rgtarea As String '登録番号（地区）
        Public rgtkana As String '登録番号（かな）
        Public rgtno As String '登録番号（番号）
        Public rgtfstdate As String '初年度登録年月日
        Public rgtdate As String '登録年月日
        Public motlmt As String '車検期限
        Public callmt As String '自賠責期限
        Public sellstatus As String '売上ステータス
        Public delflg As String '削除フラグ
        Public selldate As String '売上年月日
        Public totaldate As String '月締年月日
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        Public buyertypecd As String '仕入先区分コード
        Public cstcd As String 'お客様コード
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
        Public WRRID As String '保証ID
    End Structure

    '--------------------------------------
    '概要
    'main処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:なし
    '返り値  :なし
    '履歴
    '          新規作成2001/12/12
    '--------------------------------------

#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

    <STAThread()> _
    Public Sub Main()
        'hitosbuyのクラスオブジェクト作成時に呼ばれる
    End Sub

    '--------------------------------------
    '概要
    '業務処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:ZkData            ,I,       引渡し情報
    '        :g_ZkLstUpd         ,I/O,     最終更新日時情報
    '返り値  :SUCCESS            正常
    '　　　　:FAILURE            異常
    '履歴
    '          新規作成2001/10/17
    '--------------------------------------
    Public Function ZK01_regZaikoInf(ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, Optional ByRef GdsSellStat As Short = 0) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim m_ErrInf As String = "" '下位モジュールから返されるエラー情報
        Dim MyDataNm As String = "" 'メッセージに出力するデータ名

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        ZK01_regZaikoInf = FAILURE

        '引き継がれたウインドハンドルを保存する
        Myhwnd = ZkData.str_frmhwnd

        '引き継がれた呼出元画面ＩＤから、メッセージに出力するデータ名をセットする
        If ZkData.str_AplId = "ZK01" Then
            MyDataNm = "仕入情報"
        ElseIf ZkData.str_AplId = "UK20" Then
            MyDataNm = "下取車情報"
        Else
        End If

        '入力チェック処理を呼び出す
        nRet = ZK01_chkInputData(ZkData)

        If nRet <> SUCCESS Then
            g_EndCd = nRet
            Exit Function
        End If

        '登録確認メッセージを表示する
        If Len6(ZkData.str_sprstc_cd) = 0 Then
            '新規登録の場合
            nRet = ZZ00_com.com_showMessage("ZK01Q16", Myhwnd, RetErrBtn, MyDataNm) 'OK/CANCEL
        Else
            '修正登録の場合
            nRet = ZZ00_com.com_showMessage("ZK01Q17", Myhwnd, RetErrBtn) 'OK/CANCEL
        End If

        '登録確認で、仕入在庫情報の登録／更新がキャンセルされた場合
        If RetErrBtn = MsgBoxResult.Cancel Then
            '終了コードにキャンセルを設定し、業務処理を終了する
            g_EndCd = PGCANCEL
            Exit Function
        End If

        '仕入在庫情報登録・更新処理を呼び出す

        nRet = ZK01_regInputData(ZkData, g_ZkLstUpd, m_ErrInf, GdsSellStat)

        If nRet <> SUCCESS Then
            g_EndCd = nRet
            If Len6(m_ErrInf) <> 0 Then
                g_ErrInf = m_ErrInf
            End If
            Exit Function
        End If

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '入力チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:ZkData            ,I        引渡し情報
    '返り値  :SUCCESS            チェックOK
    '　　　　:終了コード         ’チェックNG(21番～36番)
    '履歴
    '          新規作成 2001/10/17
    '          追加仕様 2001/11/17
    '                   2009/02/06  Ver5.0 5.仕入年月日の未来日規制
    '--------------------------------------
    Public Function ZK01_chkInputData(ByRef ZkData As strZKREGDATA) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '入力必須項目の未入力チェック
        '商品区分のチェック（ｴﾗｰｺｰﾄﾞ21）
        If ZkData.str_gds_typecd = vbNullString Then
            Return 21
        End If

        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        If ZkData.str_buyertypecd = "0" Then
            '仕入先のチェック（ｴﾗｰｺｰﾄﾞ22）
            If ZkData.str_buyer_cd = vbNullString Then
                Return 22
            End If
        Else
            'お客様コードのチェック（ｴﾗｰｺｰﾄﾞ47）
            If ZkData.str_cstcd = vbNullString Then
                Return 47
            End If
        End If
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '###　修正_S　2001/12/12　橋本
        '仕入年月日のチェック（ｴﾗｰｺｰﾄﾞ23） 仕入区分が委託以外の場合チェック対象とする
        If ZkData.str_spr_typecd <> "1" Then
            If ZkData.str_spr_date = vbNullString Then
                Return 23
            End If
        End If
        '###　修正_E　2001/12/12　橋本

        'メーカーのチェック（ｴﾗｰｺｰﾄﾞ24）
        If ZkData.str_maker_cd = vbNullString Then
            Return 24
        End If

        '自店カテゴリのチェック（ｴﾗｰｺｰﾄﾞ25）
        If ZkData.str_store_ctgcd = vbNullString Then
            Return 25
        End If

        '機種のチェック（ｴﾗｰｺｰﾄﾞ26、27）
        If Trim(ZkData.str_gds_model) = vbNullString Then
            Return 26
        End If
        '手入力可能なコンボボックスの入力データ長チェック
        ' MODIFIED sugisawa LenB6 -> Encoding().GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(ZkData.str_gds_model) > 30 Then
            Return 27
        End If

        '###　追加_S　2001/11/17　橋本
        '商品タイプのチェック（ｴﾗｰｺｰﾄﾞ35、28）
        If Trim(ZkData.str_gds_typenm) = vbNullString Then
            Return 35
        End If
        '###　追加_E　2001/11/17　橋本
        '手入力可能なコンボボックスの入力データ長チェック
        ' MODIFIED sugisawa LenB6 -> Encoding().GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(ZkData.str_gds_typenm) > 30 Then
            Return 28
        End If

        '###　追加_S　2001/11/17　橋本
        '商品カラー（ｴﾗｰｺｰﾄﾞ36、29）
        If Trim(ZkData.str_gds_clr) = vbNullString Then
            Return 36
        End If
        '###　追加_E　2001/11/17　橋本

        '手入力可能なコンボボックスの入力データ長チェック
        ' MODIFIED sugisawa LenB6 -> Encoding().GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(ZkData.str_gds_clr) > 30 Then
            Return 29
        End If

        '年式
        '手入力可能なコンボボックスの入力データ長チェック
        ' MODIFIED sugisawa LenB6 -> Encoding().GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(ZkData.str_gds_year) > 8 Then
            Return 30
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ(HEAD)のチェック（ｴﾗｰｺｰﾄﾞ31）
        If ZkData.str_spr_frmhed = vbNullString Then
            Return 31
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ(ﾅﾝﾊﾞｰ)のチェック（ｴﾗｰｺｰﾄﾞ32）
        If ZkData.str_spr_frmno = vbNullString Then
            Return 32
        End If

        '仕入価格のチェック（ｴﾗｰｺｰﾄﾞ33）
        If ZkData.str_spr_prc = vbNullString Then
            Return 33
        End If

        '標準小売価格のチェック（新中区分が「新車」の場合のみチェックする）（ｴﾗｰｺｰﾄﾞ34）
        If ZkData.str_spr_usedcd = "0" Then
            If ZkData.str_std_prc = vbNullString Then
                Return 34
            End If
        End If

        '###　修正_S　2001/12/12　橋本
        '入庫年月日のチェック（ｴﾗｰｺｰﾄﾞ37） 仕入区分が委託の場合チェック対象とする
        If ZkData.str_spr_typecd = "1" Then
            If ZkData.str_spr_whdate = vbNullString Then
                Return 37
            End If
        End If

        '日付の相関チェック（仕入区分が委託以外の場合）　仕入年月日が妥当な範囲内にない場合、チェックエラーとする
        '仕入年月日が月締め済みの日付にかかっている場合
        If ZkData.str_spr_typecd <> "1" Then
            If ZkData.sprdateEnabled = True Then
                If CDate6(ZkData.str_spr_date) < g_CtlDate Then
                    Return 38
                End If
            End If
            '未来日の場合
            '******< 2009/02/06 持田-START (VER5.0 5. 仕入年月日の未来日規制) >******
            If CDate6(ZkData.str_spr_date) > CDate6(Format6(Now, "YYYY/MM/DD")) Then
                '******< 2009/02/06 持田-E N D (VER5.0 5. 仕入年月日の未来日規制) >******
                Return 39
            End If
        End If

        '日付の相関チェック（入庫年月日が入力されている場合…仕入区分が委託の場合、委託以外で入力されている場合
        If ZkData.str_spr_whdate <> vbNullString Then
            '入庫年月日が月締め済みの日付にかかっている場合
            If ZkData.sprwhdateEnabled = True Then
                If CDate6(ZkData.str_spr_whdate) < g_CtlDate Then
                    Return 40
                End If
            End If
            '未来日の場合
            If CDate6(ZkData.str_spr_whdate) >= CDate6(Format6(DateAdd6("m", 1, Now), "YYYY/MM/01")) Then
                Return 41
            End If
        End If

        '日付の相関チェック（仕入年月日と入庫年月日が両方入力されている場合）
        '仕入年月日と入庫年月日の相関チェック
        If ZkData.str_spr_date <> vbNullString And ZkData.str_spr_whdate <> vbNullString Then
            If CDate6(ZkData.str_spr_date) < CDate6(ZkData.str_spr_whdate) Then
                Return 42
            End If
        End If

        '###　修正_E　2001/12/12　橋本

        '日付の相関チェック（新中区分が「中古」の場合のみチェックする）
        If ZkData.str_spr_usedcd = "1" Then

            '初年度登録年月日と登録年月日の相関チェック（両方が入力されている場合）
            If ZkData.str_gds_rgtfstdate <> vbNullString And ZkData.str_gds_rgtdate <> vbNullString Then
                If CDate6(ZkData.str_gds_rgtdate) < CDate6(ZkData.str_gds_rgtfstdate) Then
                    '処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("K000Q36", Myhwnd, RetErrBtn, "登録年月日")
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
                End If
            End If

            '初年度登録年月日と車検期限の相関チェック
            If ZkData.str_gds_rgtfstdate <> vbNullString And ZkData.str_gds_motlmt <> vbNullString Then
                If CDate6(ZkData.str_gds_motlmt) < CDate6(ZkData.str_gds_rgtfstdate) Then
                    '処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("K000Q36", Myhwnd, RetErrBtn, "車検期限")
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
                End If
            End If

        End If

        '###　修正_S　2001/12/12　橋本
        '/////修正 2002/11/01 橋本 Ver2.01 調整項目No120対応_S /////
        '/////加修費の有無を、合計額が０円か否かでチェックするよう修正

        If ZkData.str_sprstc_cd <> vbNullString And ZkData.str_spr_typecd = "1" Then

            '/////修正 2002/11/21 橋本 Ver2.01 HUT21-006対応_S /////
            strSQL = "SELECT IIF(ISNULL(SUM(rpr_amt)),0,SUM(rpr_amt)) as sumrpramt "
            strSQL &= "FROM HTB_STCRPRINF "
            strSQL = strSQL & "WHERE sprstc_cd = " & ZZ00_com.com_convSQL(ZkData.str_sprstc_cd) & " And "
            strSQL &= "del_flg = 0"
            '/////修正 2002/11/21 橋本 Ver2.01 HUT21-006対応_E /////

            nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

            Select Case nRet
                Case 0 '加修情報が存在する場合、合算値で判定
                    If rs.Fields("sumrpramt").Value <> 0 Then
                        Return 43
                    Else
                        '０円の場合は加修情報なしなので委託で登録できる
                    End If
                Case 1 '加修情報が存在しない場合
                Case Else
                    Return 1
            End Select

            rs.Close()
            rs = Nothing
        End If
        '/////修正 2002/11/01 橋本 Ver2.01 調整項目No120対応_E /////
        '###　修正_E　2001/12/12　橋本

        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
        'お客様保有車チェック(新規仕入時のみ)
        If ZkData.str_sprstc_cd = vbNullString Then
            nRet = ChkCstFno(ZkData)
            Select Case nRet
                Case GRETVAL_NG
                    Return 1
                Case GRETVAL_CHKERR
                    '処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("ZK01Q53", Myhwnd, RetErrBtn)
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
            End Select
        End If
        '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入在庫情報登録・更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:ZkData            ,I        引渡し情報
    '        :g_ZkLstUpd        ,I/O      最終更新日時情報
    '        :m_ErrInf          ,O        エラー情報
    '返り値  :SUCCESS            正常
    '　　　　:FAILURE            異常(エラーコード)
    '履歴
    '          新規作成     2001/10/17
    '          空文字(VbNullString)の時は"NULL"に置き換えるように修正(太田)
    '          修正         2001/12/12　新中区分と仕入区分の組み合わせによるチェックを修正
    '--------------------------------------
    Public Function ZK01_regInputData(ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String, Optional ByRef GdsSellStat As Short = 0) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim st As modZK01.stSQL 'SQL文作成用に（共通）SQL変換処理を通したデータを格納する領域
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        'データ引渡し構造体で渡されたデータを、SQL作成用に変換し、構造体に格納する
        If Len6(ZkData.str_sprstc_cd) <> 0 Then
            st.stcno = "" & ZZ00_com.com_convSQL(ZkData.str_sprstc_cd) & "" '仕入在庫番号
        End If
        st.buydiv = "" & ZZ00_com.com_convSQL(ZkData.str_spr_typecd) & "" '仕入区分コード
        st.gdsdiv = ZkData.str_gds_typecd '商品区分コード
        st.useddiv = "" & ZZ00_com.com_convSQL(ZkData.str_spr_usedcd) & "" '新中区分コード
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        If ZkData.str_buyertypecd = "0" Then
            st.buyercd = "" & ZZ00_com.com_convSQL(ZkData.str_buyer_cd) & "" '仕入先コード
        Else
            st.buyercd = "NULL" '仕入先コード
        End If
        st.cstcd = ZZ00_com.com_convSQL(ZkData.str_cstcd, False, "'", True) 'お客様コード
        st.buyertypecd = "" & ZZ00_com.com_convSQL(ZkData.str_buyertypecd) & "" '仕入先区分コード
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '###　追加_S　2001/12/12　橋本
        If ZkData.str_spr_date = vbNullString Then '仕入年月日
            st.buydate = "NULL"
        Else
            st.buydate = "#" & Format6(ZkData.str_spr_date, "YYYY/MM/DD") & "#"
        End If
        '###　追加_E　2001/12/12　橋本

        st.makercd = ZkData.str_maker_cd 'メーカーコード
        st.strctgcd = ZZ00_com.com_convSQL(ZkData.str_store_ctgcd, False) '自店カテゴリコード
        st.strcatcd = ZZ00_com.com_convSQL(ZkData.str_cat_ctgcd, False) 'カタログカテゴリコード
        st.gdsmodel = ZZ00_com.com_convSQL(ZkData.str_gds_model, False, "'", True) '機種
        st.gdstype = ZZ00_com.com_convSQL(ZkData.str_gds_typenm, False, "'", True) 'タイプ
        st.gdsclr = ZZ00_com.com_convSQL(ZkData.str_gds_clr, False, "'", True) 'カラー
        st.gdsyear = ZZ00_com.com_convSQL(ZkData.str_gds_year, False, "'", True) '年式
        st.hmmodel = ZZ00_com.com_convSQL(ZkData.str_hm_model, False, "'", True) '社内機種
        st.hmtype = ZZ00_com.com_convSQL(ZkData.str_hm_type, False, "'", True) '社内タイプ
        st.hmhes = ZZ00_com.com_convSQL(ZkData.str_hm_hes, False, "'", True) 'HES名
        st.frmhed = ZZ00_com.com_convSQL(ZkData.str_spr_frmhed, False, "'", True) 'フレームナンバーHEAD
        st.frmno = ZZ00_com.com_convSQL(ZkData.str_spr_frmno, False, "'", True) 'フレームナンバー
        st.enghed = ZZ00_com.com_convSQL(ZkData.str_gds_enghed, False, "'", True) 'エンジンナンバーHEAD
        st.engno = ZZ00_com.com_convSQL(ZkData.str_gds_engno, False, "'", True) 'エンジンナンバー

        If ZkData.str_gds_ted = vbNullString Then '排気量
            st.gdsted = "NULL"
        Else
            st.gdsted = ZkData.str_gds_ted
        End If

        If ZkData.str_spr_dist = vbNullString Then '走行距離
            st.gdsdist = "NULL"
        Else
            st.gdsdist = ZkData.str_spr_dist
        End If

        If ZkData.str_spr_prc = vbNullString Then '仕入価格
            st.buyprc = "NULL"
        Else
            st.buyprc = ZkData.str_spr_prc
        End If

        st.taxcd = ZZ00_com.com_convSQL(ZkData.str_spr_prctypecd, False) '税込・税抜区分コード

        If ZkData.str_spr_tax = vbNullString Then '消費税
            st.tax = "NULL"
        Else
            st.tax = ZkData.str_spr_tax
        End If

        If ZkData.str_spr_prctaxfree = vbNullString Then
            st.buyprcnotax = "NULL" '仕入価格（税抜）
        Else
            st.buyprcnotax = ZkData.str_spr_prctaxfree
        End If

        If ZkData.str_spr_stcprc = vbNullString Then
            st.stcprc = "NULL" '商品原価
        Else
            st.stcprc = ZkData.str_spr_stcprc
        End If

        If ZkData.str_spr_prcmod = vbNullString Then '仕切修正
            st.prcmod = "NULL"
        Else
            st.prcmod = ZkData.str_spr_prcmod
        End If

        If ZkData.str_spr_rprprc = vbNullString Then '加修費
            st.rprprc = "NULL"
        Else
            st.rprprc = ZkData.str_spr_rprprc
        End If

        If ZkData.str_std_prc = vbNullString Then '標準小売価格
            st.stdprc = "NULL"
        Else
            st.stdprc = ZkData.str_std_prc
        End If

        If ZkData.str_wh_cd = vbNullString Then '置場所コード
            st.whcd = "NULL"
        Else
            st.whcd = ZkData.str_wh_cd
        End If

        If ZkData.str_spr_whdate = vbNullString Then '入庫年月日
            st.whdate = "NULL"
        Else
            st.whdate = "#" & Format6(ZkData.str_spr_whdate, "YYYY/MM/DD") & "#"
        End If

        If ZkData.str_spr_exaper = vbNullString Then '完検証有効期限
            st.exaper = "NULL"
        Else
            st.exaper = "#" & Format6(ZkData.str_spr_exaper, "YYYY/MM/DD") & "#"
        End If

        st.rgtarea = ZZ00_com.com_convSQL(ZkData.str_gds_rgtarea, False, "'", True) '登録番号（地区）
        st.rgtkana = ZZ00_com.com_convSQL(ZkData.str_gds_rgtkana, False, "'", True) '登録番号（かな）
        st.rgtno = ZZ00_com.com_convSQL(ZkData.str_gds_rgtno, False, "'", True) '登録番号（番号）

        If ZkData.str_gds_rgtfstdate = vbNullString Then '初年度登録年月日
            st.rgtfstdate = "NULL"
        Else
            st.rgtfstdate = "#" & Format6(ZkData.str_gds_rgtfstdate, "YYYY/MM/DD") & "#"
        End If

        If ZkData.str_gds_rgtdate = vbNullString Then '登録年月日
            st.rgtdate = "NULL"
        Else
            st.rgtdate = "#" & Format6(ZkData.str_gds_rgtdate, "YYYY/MM/DD") & "#"
        End If

        If ZkData.str_gds_motlmt = vbNullString Then '車検期限
            st.motlmt = "NULL"
        Else
            st.motlmt = "#" & Format6(ZkData.str_gds_motlmt, "YYYY/MM/DD") & "#"
        End If

        If ZkData.str_gds_callmt = vbNullString Then '自賠責期限
            st.callmt = "NULL"
        Else
            st.callmt = "#" & Format6(ZkData.str_gds_callmt, "YYYY/MM/DD") & "#"
        End If

        If ZkData.str_WRRID = vbNullString Then '保証ＩＤ
            st.WRRID = "NULL"
        Else
            st.WRRID = ZZ00_com.com_convSQL(ZkData.str_WRRID, False, "'", True)
        End If

        '新規登録データ（仕入在庫情報番号が設定されていない）の場合、登録可能車両であるか確認する。
        If Len6(ZkData.str_sprstc_cd) = 0 Then

            '既存在庫チェック処理の呼出（該当の車両が既に在庫として登録されている場合は登録不可とする）
            nRet = ZK01_chkZaikoExist(st, m_ErrInf)
            If nRet <> SUCCESS Then
                Return nRet
            End If

            '新中区分／仕入区分による在庫状態の確認を行う
            '新車／買取・委託の場合
            If ZkData.str_spr_usedcd = "0" And (ZkData.str_spr_typecd = "0" Or ZkData.str_spr_typecd = "1") Then

                '###　修正_S　2001/12/13　橋本 故障処理票IT12-020対応
                '新車／買取・委託チェック処理を呼び出す
                nRet = ZK01_chkNewBuy(st, m_ErrInf)
                If nRet <> SUCCESS Then
                    Return nRet
                End If

                '###　追加_S　2001/12/18　橋本
                '中古／買取・委託の場合
            ElseIf ZkData.str_spr_usedcd = "1" And (ZkData.str_spr_typecd = "0" Or ZkData.str_spr_typecd = "1") Then

                '中古／買取・委託チェック処理を呼び出す
                nRet = ZK01_chkUsedBuy(st, m_ErrInf)
                If nRet <> SUCCESS Then
                    Return nRet
                End If
                '###　追加_E　2001/12/18　橋本
                '###　修正_E　2001/12/13　橋本 故障処理票IT12-020対応

                '中古／下取の場合
            ElseIf ZkData.str_spr_usedcd = "1" And ZkData.str_spr_typecd = "2" Then

                '中古／下取チェック処理を呼び出す
                nRet = ZK01_chkUsedTrade(st, m_ErrInf)
                If nRet <> SUCCESS Then
                    Return nRet
                End If
            End If

            '仕入在庫情報新規登録処理を呼び出す
            nRet = ZK01_regZaiko(st, ZkData, g_ZkLstUpd, m_ErrInf)
            If nRet <> SUCCESS Then
                Return nRet
            End If

        Else

            '修正データ（仕入在庫情報番号が設定されている）の場合、仕入在庫情報更新処理を呼び出す
            nRet = ZK01_updZaiko(st, ZkData, g_ZkLstUpd, m_ErrInf, GdsSellStat)
            If nRet <> SUCCESS Then
                Return nRet
            End If

        End If

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入在庫情報新規登録処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:st              ,I        引渡し情報（DB登録用に編集したデータ）
    '        :ZkData          ,O        引渡し情報
    '        :g_ZkLstUpd      ,I/O      最終更新日時情報
    '        :m_ErrInf        ,O        エラー情報
    '返り値  :SUCCESS          正常
    '　　　　:終了コード        異常(エラーコード)
    '履歴
    '          新規作成2001/10/17
    '          修正　　2001/12/12　下取車管理TBLの制御を追加
    '--------------------------------------
    Public Function ZK01_regZaiko(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim rs1 As ADODB.RecordSet 'レコードセットオブジェクト
        '    Dim rs2                 As ADODB.Recordset      'レコードセットオブジェクト
        Dim strSQL As String = "" 'レコードセット作成用

        On Error Resume Next
        Err.Clear()

        'トランザクションを開始する
        gdbSysConnection.BeginTrans()

        '商品情報マスタTBL存在チェック処理を呼び出す
        nRet = ZK01_chkGdsMstExist(st, m_ErrInf)
        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '車両情報登録／更新処理を判定する
        '車両情報TBLに重複するレコードがあるかどうかをチェックする
        strSQL = "SELECT last_update FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & st.frmno

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs1)
        rs1.Close()
        rs1 = Nothing

        'レコードありの場合は車両情報重複なので更新処理を行なう
        If nRet = 0 Then
            '車両情報TBL更新処理を呼び出す
            nRet = ZK01_updGdsInf(st, ZkData, g_ZkLstUpd, m_ErrInf)
            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                gdbSysConnection.RollbackTrans()
                Return nRet
            End If
        ElseIf nRet = 1 Then
            '車両情報TBL登録処理を呼び出す
            nRet = ZK01_regGdsInf(st, m_ErrInf)
            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                gdbSysConnection.RollbackTrans()
                Return nRet
            End If
        Else
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        'APE更新処理を呼び出す
        nRet = ZK01_updApeInf(st, ZkData, g_ZkLstUpd, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '/////修正 2002/11/12 橋本 Ver2.01対応_S /////
        '/////修正 2002/11/12 橋本 Ver2.01対応_E /////

        '仕入在庫情報TBL登録処理を呼び出す
        nRet = ZK01_regSprstcInf(st, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '###　追加_S　2001/12/18　橋本
        '中古／買取・委託の場合、所有者履歴TBL更新処理を呼び出す
        If ZkData.str_spr_usedcd = "1" And (ZkData.str_spr_typecd = "0" Or ZkData.str_spr_typecd = "1") Then
            nRet = ZK01_updOwnHst(st, ZkData, m_ErrInf)

            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                gdbSysConnection.RollbackTrans()
                Return nRet
            End If

        End If
        '###　追加_E　2001/12/18　橋本

        '###　追加_S　2001/12/12　橋本
        '中古／下取の場合、下取車管理TBL更新処理を呼び出す
        If ZkData.str_spr_usedcd = "1" And ZkData.str_spr_typecd = "2" Then
            nRet = ZK01_updUsedCar(st, m_ErrInf)

            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                gdbSysConnection.RollbackTrans()
                Return nRet
            End If

        End If
        '###　追加_E　2001/12/12　橋本

        'トランザクションをコミットする
        gdbSysConnection.CommitTrans()

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '車両情報TBL登録処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:st                ,I        引渡し情報（DB登録用に編集したデータ）
    '        :m_ErrInf          ,O        エラー情報
    '返り値  :SUCCESS            正常
    '　　　　:終了コード          異常(エラーコード)
    '履歴
    '          新規作成2001/10/17
    '--------------------------------------
    Public Function ZK01_regGdsInf(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
        Dim DBErrNum As Integer 'ＤＢエラーコード

        On Error Resume Next
        Err.Clear()

        '車両情報TBLに新規データを登録するSQL文作成
        strSQL = "INSERT INTO TTB_GDSINF ("
        strSQL &= "cst_cd,gds_usedcd,gds_typecd,gds_salestypecd,maker_cd,"
        strSQL &= "cat_ctgcd,store_ctgcd,gds_model,gds_type,gds_clr,"
        strSQL &= "gds_year,hm_model,hm_type,hm_hes,gds_frmhed,gds_frmno,"
        strSQL &= "gds_enghed,gds_engno,gds_ted,gds_rgtarea,gds_rgtkana,"
        strSQL &= "gds_rgtno,gds_salesdate,gds_salesamt,gds_rgtdate,gds_rgtfstdate,"
        strSQL &= "gds_motlmt,gds_milarge,gds_chkdate,gds_callmt,gds_calfncco,"
        strSQL &= "gds_calno,gds_optlmt,gds_optfncco,gds_optno,gds_thftlmt,"
        strSQL &= "gds_thftfncco,gds_thftno,gds_crmrgtno,gds_pict,opthedcont_gdscd1,"
        strSQL &= "opthedcont_gds1,opthedcont_gdscd2,opthedcont_gds2,opthedcont_gdscd3,"
        strSQL &= "opthedcont_gds3,opthedcont_gdscd4,opthedcont_gds4,del_flg,last_update"
        strSQL &= ") VALUES ("
        strSQL = strSQL & "NULL," & st.useddiv & "," & st.gdsdiv & ",'0'," & st.makercd & "," & st.strcatcd & ","
        strSQL = strSQL & st.strctgcd & "," & st.gdsmodel & "," & st.gdstype & "," & st.gdsclr & "," & st.gdsyear & ","
        strSQL = strSQL & st.hmmodel & "," & st.hmtype & "," & st.hmhes & "," & st.frmhed & "," & st.frmno & ","
        strSQL = strSQL & st.enghed & "," & st.engno & "," & st.gdsted & "," & st.rgtarea & "," & st.rgtkana & ","
        strSQL = strSQL & st.rgtno & ",NULL,NULL," & st.rgtdate & "," & st.rgtfstdate & ","
        strSQL = strSQL & st.motlmt & "," & st.gdsdist & ",NULL," & st.callmt & ",NULL,NULL,"
        strSQL &= "NULL,NULL,NULL,NULL,NULL,NULL,"
        strSQL &= "NULL,NULL,NULL,NULL,NULL,NULL,"
        strSQL = strSQL & "NULL,NULL,NULL,NULL,0," & "#" & Format6(g_LstUpdDate, "YYYY/MM/DD hh:nn:ss") & "#)"

        '（共通）レコードセット作成処理にて、SQL文を実行（INSERT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs, DBErrNum)

        'レコードセット作成処理の返り値
        Select Case nRet
            Case 0 '処理が正常に終了した場合
                '処理続行可
                rs.Close()
                rs = Nothing
            Case 1 '該当レコードなしの場合（ありえない）
            Case 2 'ロックエラーの場合、処理結果コードを返し、処理を終了する。
                ZK01_regGdsInf = 2
                rs.Close()
                rs = Nothing
                Exit Function
            Case Else 'その他のエラーの場合
                'その他のエラーの場合、処理結果コード、エラー情報を返し、処理を終了する
                ZK01_regGdsInf = 1
                m_ErrInf = "車両情報登録"
                Exit Function
        End Select

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入在庫情報TBL登録処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:st                ,I        引渡し情報（DB登録用に編集したデータ）
    '        :m_ErrInf          ,O        エラー情報
    '返り値  :SUCCESS            正常
    '　　　　:終了コード          異常(エラーコード)
    '履歴
    '          新規作成2001/10/17
    '          修正　　2001/12/12　ＤＢカラム追加（当初入荷形態）に伴う修正
    '--------------------------------------
    Public Function ZK01_regSprstcInf(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用(レコードセットオブジェクト)
        Dim DBErrNum As Integer '（共通）レコードセット作成処理で使用（ADOエラー番号）
        Dim NewSprstcCd As String = "" '新規登録する仕入在庫情報番号
        Dim Wk As Integer '通番最大値取得用作業領域

        On Error Resume Next
        Err.Clear()

        '仕入在庫情報番号を採番する
        strSQL = "SELECT MAX(sprstc_cd) from TTB_SPRSTCINF"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                If IsNull6(rs.Fields(0).Value) = True Then
                    NewSprstcCd = "S000000000"
                Else
                    NewSprstcCd = rs.Fields(0).Value
                End If
                rs.Close()
                rs = Nothing
                ''      Case 1  '該当レコードなしの場合（ありえない）
                ''      Case 2  'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_regSprstcInf = 1
                m_ErrInf = "仕入・在庫情報登録"
                Exit Function
        End Select

        Wk = CInt(VB.Right(NewSprstcCd, 9)) + 1
        NewSprstcCd = "S" & Format6(Wk, "000000000")

        '仕入在庫情報TBLに新規データを登録するSQL文作成
        strSQL = "INSERT INTO TTB_SPRSTCINF ("
        strSQL &= "sprstc_cd,spr_frmhed,spr_frmno,spr_usedcd,spr_typecd,"
        strSQL &= "sell_statcd,buyer_cd,spr_date,spr_dist,spr_prc,spr_prctypecd,"
        strSQL &= "spr_prcmod,spr_rprprc,spr_stcprc,std_prc,spr_prctaxfree,"
        strSQL &= "spr_tax,wh_cd,spr_whdate,spr_exaper,spr_selldate,del_flg,last_update,"
        strSQL &= "dflt_type,del_date,target_cd,buyer_type_cd,cst_cd"
        strSQL &= " ) VALUES ( "
        strSQL = strSQL & "" & ZZ00_com.com_convSQL(NewSprstcCd) & "," & st.frmhed & "," & st.frmno & "," & st.useddiv & ","
        strSQL = strSQL & st.buydiv & ",'0'" & "," & st.buyercd & "," & st.buydate & ","
        strSQL = strSQL & st.gdsdist & "," & st.buyprc & "," & st.taxcd & "," & st.prcmod & ","
        strSQL = strSQL & st.rprprc & "," & st.stcprc & "," & st.stdprc & "," & st.buyprcnotax & ","
        strSQL = strSQL & st.tax & "," & st.whcd & "," & st.whdate & "," & st.exaper & ",NULL,"
        strSQL = strSQL & "0,#" & Format6(g_LstUpdDate, "YYYY/MM/DD hh:nn:ss") & "#" & ","
        '/////修正 2002/11/22 橋本 Ver2.01 HUT21-012対応_S /////
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        strSQL = strSQL & "NULL,NULL,NULL," & st.buyertypecd & "," & st.cstcd & ")"
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
        '/////修正 2002/11/22 橋本 Ver2.01 HUT21-012対応_E /////

        '（共通）レコードセット作成処理にて、SQL文を実行（INSERT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs, DBErrNum)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '処理が正常に終了した場合
                '処理続行可
                rs.Close()
                rs = Nothing
                '今回採番した仕入在庫情報番号をグローバル変数に取得する
                g_SprStcCd = NewSprstcCd
                ''      Case 1  '該当レコードなしの場合（ありえない）
            Case 2 'ロックエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_regSprstcInf = 2
                rs.Close()
                rs = Nothing
                Exit Function
            Case Else 'その他のエラーの場合
                'ADOエラー番号を判定
                If DBErrNum = DUPLICATE1 Or DBErrNum = DUPLICATE2 Then
                    '重複エラーが発生している場合は、他端末更新エラーとする
                    Return 2
                Else
                    'その他のエラーの場合、処理結果コード、エラー情報を返し、処理を終了する
                    ZK01_regSprstcInf = 1
                    m_ErrInf = "仕入・在庫情報登録"
                    Exit Function
                End If
        End Select

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入在庫情報更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ　:st                ,I        引渡し情報（DB登録用に編集したデータ）
    '       :g_ZkLstUpd          ,I,       最終更新日時情報
    '        :m_ErrInf          ,O        エラー情報
    '返り値  :SUCCESS            正常
    '　　　　:終了コード          異常(エラーコード)
    '履歴
    '          新規作成2001/10/17
    '--------------------------------------
    Public Function ZK01_updZaiko(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String, Optional ByRef GdsSellStat As Short = 0) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim RegSprStcCd As String = "" '今回修正対象の仕入在庫情報番号
        Dim RegStcPrc As String = "" '今回修正対象の在庫情報の商品原価

        On Error Resume Next
        Err.Clear()

        'トランザクションを開始する
        gdbSysConnection.BeginTrans()

        '商品情報マスタTBL存在チェック処理を呼び出す
        nRet = ZK01_chkGdsMstExist(st, m_ErrInf)
        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '車両情報TBL更新処理を呼び出す
        nRet = ZK01_updGdsInf(st, ZkData, g_ZkLstUpd, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        'APE更新処理を呼び出す
        nRet = ZK01_updApeInf(st, ZkData, g_ZkLstUpd, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '仕入在庫情報TBL更新処理を呼び出す
        nRet = ZK01_updSprstcInf(st, ZkData, g_ZkLstUpd, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '製品商談TBL更新処理を呼び出す
        RegSprStcCd = st.stcno
        RegStcPrc = ZkData.str_spr_stcprc

        nRet = ZK01_updBsnStd(RegSprStcCd, RegStcPrc, m_ErrInf)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            gdbSysConnection.RollbackTrans()
            Return nRet
        End If

        '###　追加_S　2001/12/18　橋本
        '中古／買取・委託の場合、所有者履歴TBL更新処理を呼び出す
        If ZkData.str_spr_usedcd = "1" And GdsSellStat <> 1 And (ZkData.str_spr_typecd = "0" Or ZkData.str_spr_typecd = "1") Then
            nRet = ZK01_updOwnHst(st, ZkData, m_ErrInf)

            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                gdbSysConnection.RollbackTrans()
                Return nRet
            End If

        End If
        '###　追加_E　2001/12/18　橋本

        'トランザクションをコミットする
        gdbSysConnection.CommitTrans()

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '車両情報TBL更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：ZkData         ,I,    引渡し情報
    '       ：g_ZkLstUpd      ,I/O,  最終更新日時情報
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/10/18
    '--------------------------------------
    Public Function ZK01_updGdsInf(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '更新対象の車両情報TBLのデータを取得するSQL文を作成する
        'SQL文の作成
        strSQL = "SELECT cst_cd,gds_usedcd,gds_typecd,gds_salestypecd,maker_cd,"
        strSQL &= "cat_ctgcd,store_ctgcd,gds_model,gds_type,gds_clr,gds_year,"
        strSQL &= "hm_model,hm_type,hm_hes,gds_enghed,gds_engno,gds_ted,"
        strSQL &= "gds_rgtarea,gds_rgtkana,gds_rgtno,"
        strSQL &= "gds_salesdate,gds_salesamt,"
        strSQL &= "gds_rgtdate,gds_rgtfstdate,"
        strSQL &= "gds_motlmt,gds_milarge,gds_callmt,del_flg,last_update,"
        '###　修正_S　2003/08/08　江崎
        strSQL &= "gds_optlmt,gds_optfncco,gds_optno," '###---任意保険関係三項目追加
        strSQL &= "gds_frmhed,gds_frmno" '###---主キー追加
        '###　修正_E　2003/08/08　江崎
        strSQL &= " FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & st.frmno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
                If ZkData.str_sprstc_cd <> vbNullString Then
                    If rs.Fields("last_update").Value <> CDate6(g_ZkLstUpd.lstupd_carinf) Then
                        '他端末更新エラーとし、エラーメッセージを表示して処理を終了する
                        ZK01_updGdsInf = 4
                        rs.Close()
                        rs = Nothing
                        Exit Function
                    End If
                End If

            Case 1 '該当レコードなしの場合
                '他端末更新エラーを返し、処理を終了する
                ZK01_updGdsInf = 4
                rs.Close()
                rs = Nothing
                Exit Function
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する
                ZK01_updGdsInf = 1
                m_ErrInf = "車両情報更新"
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveFirst()

        '###　追加_S　2001/12/25　橋本
        If ZkData.str_sprstc_cd = vbNullString Then
            rs.Fields("cst_cd").Value = Null6 'お客様コード
        End If
        '###　追加_E　2001/12/25　橋本

        rs.Fields("gds_usedcd").Value = ZkData.str_spr_usedcd '新中区分
        rs.Fields("gds_typecd").Value = CInt(ZkData.str_gds_typecd) '商品区分（数値）
        rs.Fields("gds_salestypecd").Value = "0" '自店他店区分
        rs.Fields("maker_cd").Value = CInt(ZkData.str_maker_cd) 'メーカーコード（数値）

        If Len6(ZkData.str_cat_ctgcd) = 0 Then 'カタログカテゴリコード
            rs.Fields("cat_ctgcd").Value = Null6
        Else
            rs.Fields("cat_ctgcd").Value = ZkData.str_cat_ctgcd
        End If

        rs.Fields("store_ctgcd").Value = ZkData.str_store_ctgcd '自店カテゴリコード
        rs.Fields("gds_model").Value = ZkData.str_gds_model '機種

        If Len6(ZkData.str_gds_typenm) = 0 Then 'タイプ
            rs.Fields("gds_type").Value = Null6
        Else
            rs.Fields("gds_type").Value = ZkData.str_gds_typenm
        End If

        If Len6(ZkData.str_gds_clr) = 0 Then 'カラー
            rs.Fields("gds_clr").Value = Null6
        Else
            rs.Fields("gds_clr").Value = ZkData.str_gds_clr
        End If

        If Len6(ZkData.str_gds_year) = 0 Then '年式
            rs.Fields("gds_year").Value = Null6
        Else
            rs.Fields("gds_year").Value = ZkData.str_gds_year
        End If

        If Len6(ZkData.str_hm_model) = 0 Then '社内機種
            rs.Fields("hm_model").Value = Null6
        Else
            rs.Fields("hm_model").Value = ZkData.str_hm_model
        End If

        If Len6(ZkData.str_hm_type) = 0 Then '社内タイプ
            rs.Fields("hm_type").Value = Null6
        Else
            rs.Fields("hm_type").Value = ZkData.str_hm_type
        End If

        If Len6(ZkData.str_hm_hes) = 0 Then 'HES名
            rs.Fields("hm_hes").Value = Null6
        Else
            rs.Fields("hm_hes").Value = ZkData.str_hm_hes
        End If

        If Len6(ZkData.str_gds_enghed) = 0 Then 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
            rs.Fields("gds_enghed").Value = Null6
        Else
            rs.Fields("gds_enghed").Value = ZkData.str_gds_enghed
        End If

        If Len6(ZkData.str_gds_engno) = 0 Then 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
            rs.Fields("gds_engno").Value = Null6
        Else
            rs.Fields("gds_engno").Value = ZkData.str_gds_engno
        End If

        If Len6(ZkData.str_gds_ted) = 0 Then '排気量（数値）
            rs.Fields("gds_ted").Value = Null6
        Else
            rs.Fields("gds_ted").Value = ZkData.str_gds_ted
        End If

        If Len6(ZkData.str_gds_rgtarea) = 0 Then '登録番号（地区）
            rs.Fields("gds_rgtarea").Value = Null6
        Else
            rs.Fields("gds_rgtarea").Value = ZkData.str_gds_rgtarea
        End If

        If Len6(ZkData.str_gds_rgtkana) = 0 Then '登録番号（かな）
            rs.Fields("gds_rgtkana").Value = Null6
        Else
            rs.Fields("gds_rgtkana").Value = ZkData.str_gds_rgtkana
        End If

        If Len6(ZkData.str_gds_rgtno) = 0 Then '登録番号（番号）
            rs.Fields("gds_rgtno").Value = Null6
        Else
            rs.Fields("gds_rgtno").Value = ZkData.str_gds_rgtno
        End If

        rs.Fields("gds_rgtdate").Value = Null6 'お買上年月日
        rs.Fields("gds_rgtfstdate").Value = Null6 'お買上金額

        If Len6(ZkData.str_gds_rgtdate) = 0 Then '登録年月日
            rs.Fields("gds_rgtdate").Value = Null6
        Else
            rs.Fields("gds_rgtdate").Value = ZkData.str_gds_rgtdate
        End If

        If Len6(ZkData.str_gds_rgtfstdate) = 0 Then '初回登録年月日
            rs.Fields("gds_rgtfstdate").Value = Null6
        Else
            rs.Fields("gds_rgtfstdate").Value = CDate6(ZkData.str_gds_rgtfstdate)
        End If

        If Len6(ZkData.str_gds_motlmt) = 0 Then '車検期限
            rs.Fields("gds_motlmt").Value = Null6
        Else
            rs.Fields("gds_motlmt").Value = CDate6(ZkData.str_gds_motlmt)
        End If

        If Len6(ZkData.str_spr_dist) = 0 Then '走行距離
            rs.Fields("gds_milarge").Value = Null6
        Else
            rs.Fields("gds_milarge").Value = CInt(ZkData.str_spr_dist)
        End If

        If Len6(ZkData.str_gds_callmt) = 0 Then '自賠責期限
            rs.Fields("gds_callmt").Value = Null6
        Else
            rs.Fields("gds_callmt").Value = CDate6(ZkData.str_gds_callmt)
        End If

        rs.Fields("del_flg").Value = 0 '削除フラグ（数値）
        rs.Fields("last_update").Value = CDate6(g_LstUpdDate) '最終更新日時

        '###---2002/03/01 追加_S---###
        If IsNull6(rs.Fields("cst_cd").Value) = True Then
            rs.Fields("gds_optlmt").Value = Null6 '
            rs.Fields("gds_optfncco").Value = Null6
            rs.Fields("gds_optno").Value = Null6
        End If
        '###---2002/03/01 追加_E---###

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            '処理結果コード、エラー情報を返し、処理を終了する
            ZK01_updGdsInf = 1
            m_ErrInf = "車両情報更新"
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        'レコードセットを解放する
        rs.Close()
        rs = Nothing

        '返り値にSUCCESSをセットする
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    'APE情報TBL更新処理
    '担当者
    '原田
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：ZkData         ,I,    引渡し情報
    '       ：g_ZkLstUpd      ,I/O,  最終更新日時情報
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/10/18
    '--------------------------------------
    Public Function ZK01_updApeInf(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '更新対象の保証IDTBLのデータを取得するSQL文を作成する
        'SQL文の作成
        strSQL = "SELECT gds_asrid "
        strSQL = strSQL & "FROM TTB_WRRID WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & st.frmno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '保証IDTBL更新
                strSQL = "UPDATE TTB_WRRID SET "
                strSQL = strSQL & "gds_asrid = " & st.WRRID & ", "
                strSQL = strSQL & "cst_cd = null, "
                strSQL = strSQL & "gds_selldate = null, "
                strSQL = strSQL & "del_flg = 0, "
                strSQL = strSQL & "last_update = #" & Format6(Now, "YYYY/MM/DD hh:nn:ss") & "# "
                strSQL = strSQL & "where gds_frmhed = " & st.frmhed & "and "
                strSQL = strSQL & "gds_frmno = " & st.frmno
                gdbSysConnection.Execute(strSQL)

            Case 1 '該当レコードなしの場合
                '保証IDTBL新規登録
                strSQL = "INSERT INTO TTB_WRRID ("
                strSQL &= "gds_asrid,gds_frmhed,gds_frmno,"
                strSQL &= "del_flg,last_update) "
                strSQL &= "VALUES ("
                strSQL &= st.WRRID & "," & st.frmhed & "," & st.frmno & "," & "0" & "," & "#" & Format6(Now, "YYYY/MM/DD hh:nn:ss") & "#" & ")"
                gdbSysConnection.Execute(strSQL)

            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する
                ZK01_updApeInf = 1
                m_ErrInf = "APE情報更新"
                Exit Function
        End Select

        '返り値にSUCCESSをセットする
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入在庫情報TBL更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：ZkData         ,I,    引渡し情報
    '       ：g_ZkLstUpd      ,I,    最終更新日時情報
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/10/18
    '       修正　　    2001/12/12　下取車管理TBLの制御を追加
    '--------------------------------------
    Public Function ZK01_updSprstcInf(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef g_ZkLstUpd As strZKUPDATEDAT, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '更新対象の仕入在庫情報TBLのデータを取得するSQL文を作成する
        'SQL文の作成
        strSQL = "SELECT spr_usedcd,spr_typecd,buyer_cd,spr_date,"
        strSQL &= "spr_dist,spr_prc,spr_prctypecd,spr_prcmod,spr_rprprc,spr_stcprc,"
        strSQL &= "std_prc,spr_prctaxfree,spr_tax,wh_cd,spr_whdate,spr_exaper,"
        strSQL &= "last_update,dflt_type,buyer_type_cd,cst_cd "
        strSQL &= "FROM TTB_SPRSTCINF WHERE "
        strSQL = strSQL & "sprstc_cd = " & st.stcno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
                If rs.Fields("last_update").Value <> CDate6(g_ZkLstUpd.lstupd_stockinf) Then
                    '他端末更新エラーとし、エラーメッセージを表示して処理を終了する
                    ZK01_updSprstcInf = 4
                    rs.Close()
                    rs = Nothing
                    Exit Function
                End If

            Case 1 '該当レコードなしの場合
                '他端末更新エラーを返し、処理を終了する
                ZK01_updSprstcInf = 4
                rs.Close()
                rs = Nothing
                Exit Function
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する
                ZK01_updSprstcInf = 1
                m_ErrInf = "仕入・在庫情報更新"
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveFirst()

        rs.Fields("spr_usedcd").Value = ZkData.str_spr_usedcd '新中区分
        rs.Fields("spr_typecd").Value = ZkData.str_spr_typecd '仕入区分
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        If Len6(ZkData.str_buyer_cd) = 0 Then '仕入先
            rs.Fields("buyer_cd").Value = Null6
        Else
            rs.Fields("buyer_cd").Value = CDate6(ZkData.str_buyer_cd)
        End If
        rs.Fields("buyer_type_cd").Value = ZkData.str_buyertypecd '仕入先区分
        rs.Fields("cst_cd").Value = ZkData.str_cstcd 'お客様コード
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        If Len6(ZkData.str_spr_date) = 0 Then '仕入年月日
            rs.Fields("spr_date").Value = Null6
        Else
            rs.Fields("spr_date").Value = CDate6(ZkData.str_spr_date)
        End If

        If Len6(ZkData.str_spr_dist) = 0 Then '走行距離
            rs.Fields("spr_dist").Value = Null6
        Else
            rs.Fields("spr_dist").Value = CInt(ZkData.str_spr_dist)
        End If

        rs.Fields("spr_prc").Value = CInt(ZkData.str_spr_prc) '仕入価格
        rs.Fields("spr_prctypecd").Value = ZkData.str_spr_prctypecd '税区分
        rs.Fields("spr_prctaxfree").Value = CInt(ZkData.str_spr_prctaxfree) '仕入価格（税抜)
        rs.Fields("spr_tax").Value = CInt(ZkData.str_spr_tax) '消費税
        rs.Fields("spr_stcprc").Value = CInt(ZkData.str_spr_stcprc) '商品原価

        If Len6(ZkData.str_spr_prcmod) = 0 Then '仕切修正
            rs.Fields("spr_prcmod").Value = 0
        Else
            rs.Fields("spr_prcmod").Value = CInt(ZkData.str_spr_prcmod)
        End If

        If Len6(ZkData.str_spr_rprprc) = 0 Then '加修費
            rs.Fields("spr_rprprc").Value = 0
        Else
            rs.Fields("spr_rprprc").Value = CInt(ZkData.str_spr_rprprc)
        End If

        If Len6(ZkData.str_std_prc) = 0 Then '標準小売価格
            rs.Fields("std_prc").Value = 0
        Else
            rs.Fields("std_prc").Value = CInt(ZkData.str_std_prc)
        End If

        If Len6(ZkData.str_wh_cd) = 0 Then '置場所
            rs.Fields("wh_cd").Value = Null6
        Else
            rs.Fields("wh_cd").Value = ZkData.str_wh_cd
        End If

        If Len6(ZkData.str_spr_whdate) = 0 Then '入庫年月日
            rs.Fields("spr_whdate").Value = Null6
        Else
            rs.Fields("spr_whdate").Value = CDate6(ZkData.str_spr_whdate)
        End If

        If Len6(ZkData.str_spr_exaper) = 0 Then '完検証有効期限
            rs.Fields("spr_exaper").Value = Null6
        Else
            rs.Fields("spr_exaper").Value = CDate6(ZkData.str_spr_exaper)
        End If

        rs.Fields("last_update").Value = CDate6(g_LstUpdDate) '最終更新日時

        '/////修正 2002/11/22 橋本 Ver2.01 HUT21-012対応_S /////
        '/////修正 2002/11/22 橋本 Ver2.01 HUT21-012対応_E /////

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            '処理結果コード、エラー情報を返し、処理を終了する
            ZK01_updSprstcInf = 1
            m_ErrInf = "仕入・在庫情報更新"
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        'レコードセットを解放する
        rs.Close()
        rs = Nothing

        '返り値にSUCCESSをセットする
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '製品商談TBL更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：RegSprStcCd   ,I,  今回修正を加えた仕入在庫情報番号
    '       ：RegStcPrc     ,I,  引渡情報（DB登録用に編集したデータ）の商品原価
    '       ：m_ErrInf      ,O,  エラー情報
    '返り値  :SUCCESS       正常
    '       ：終了コード    異常（エラーコード）
    '履歴
    '       新規作成    2001/10/18
    '--------------------------------------
    Public Function ZK01_updBsnStd(ByRef RegSprStcCd As String, ByRef RegStcPrc As String, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        'SQL文の作成
        strSQL = "SELECT last_update,spr_stcprc FROM TTB_BSNSTD "
        strSQL = strSQL & "Where sprstc_cd = " & RegSprStcCd

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行
            Case 1 '該当レコードなしの場合
                '対象が存在しないので、削除処理必要なし
                rs.Close()
                rs = Nothing
                '返り値にSUCCESSをセット
                Return SUCCESS
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_updBsnStd = 1
                m_ErrInf = "製品商談更新"
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveLast()
        rs.Fields("spr_stcprc").Value = CInt(RegStcPrc)
        rs.Fields("last_update").Value = CDate6(g_LstUpdDate)

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            '処理結果コード、エラー情報を返し、処理を終了する。
            ZK01_updBsnStd = 1
            m_ErrInf = "製品商談更新"
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        'レコードセットを解放する
        rs.Close()
        rs = Nothing

        '返り値にSUCCESSをセット
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '商品情報マスタTBL存在チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/11/16
    '--------------------------------------
    Public Function ZK01_chkGdsMstExist(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
        Dim MstPrc As Short '商品マスタの仕切/小売ステータス

        On Error Resume Next
        Err.Clear()

        '商品情報マスタTBLに存在するかチェックする

        'SQL文の作成
        strSQL = "SELECT gds_cd, std_wsprc, std_prc FROM MTB_GDSINF WHERE "
        strSQL = strSQL & "gds_typecd = " & st.gdsdiv & " AND "
        strSQL = strSQL & "maker_cd = " & st.makercd & " AND "
        strSQL = strSQL & "gds_model = " & st.gdsmodel & " AND "
        strSQL = strSQL & "gds_type = " & st.gdstype & " AND "
        strSQL = strSQL & "gds_clr = " & st.gdsclr & " AND "
        If st.gdsyear = "NULL" Then
            strSQL &= "gds_year IS NULL"
        Else
            strSQL = strSQL & "gds_year = " & st.gdsyear
        End If

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '###---2002/2/13 追加_S　江崎---###
                '新車登録時、商品マスタに仕切・小売0円で登録されていたら、画面上の仕入・小売価格でマスタを更新する
                If st.useddiv = "'0'" Then
                    MstPrc = 0
                    rs.MoveFirst()

                    '###---2002/3/12 追加_S　江崎---###
                    '0円チェック処理を呼び出す
                    nRet = ZK01_chkZeroStock(st)

                    If nRet = PGCANCEL Then
                        '処理結果を返し、処理を終了する
                        ZK01_chkGdsMstExist = nRet
                        rs.Close()
                        rs = Nothing
                        Exit Function
                    End If
                    '###---2002/3/12 追加_E　江崎---###
                    If rs.Fields("std_wsprc").Value = 0 And CInt(st.buyprc) > 0 Then
                        MstPrc = 1
                    End If
                    If rs.Fields("std_prc").Value = 0 And CInt(st.stdprc) > 0 Then
                        MstPrc += 2
                    End If

                    Select Case MstPrc
                        Case 1
                            nRet = ZZ00_com.com_showMessage("ZK01Q51", Myhwnd, RetErrBtn, "仕入価格", "基本仕切価格") 'YES/NO
                            If RetErrBtn = MsgBoxResult.Yes Then
                                'レコードセットに仕入れ価格を代入する
                                rs.Fields("std_wsprc").Value = CInt(st.buyprc)
                            End If
                        Case 2
                            nRet = ZZ00_com.com_showMessage("ZK01Q51", Myhwnd, RetErrBtn, "標準小売価格", "標準小売価格") 'YES/NO
                            If RetErrBtn = MsgBoxResult.Yes Then
                                'レコードセットに標準小売価格を代入する
                                rs.Fields("std_prc").Value = CInt(st.stdprc)
                            End If
                        Case 3
                            nRet = ZZ00_com.com_showMessage("ZK01Q51", Myhwnd, RetErrBtn, "仕入価格・標準小売価格", "基本仕切価格・標準小売価格") 'YES/NO
                            If RetErrBtn = MsgBoxResult.Yes Then
                                'レコードセットに仕入れ価格・標準小売価格を代入する
                                rs.Fields("std_wsprc").Value = CInt(st.buyprc)
                                rs.Fields("std_prc").Value = CInt(st.stdprc)
                            End If
                    End Select

                    rs.Update()

                    If Err.Number <> 0 Then
                        '処理結果コード、エラー情報を返し、処理を終了する
                        ZK01_chkGdsMstExist = FAILURE
                        m_ErrInf = "商品情報マスタ存在チェック"
                        rs.Close()
                        rs = Nothing
                        Exit Function
                    End If
                End If
                '###---2002/2/13 追加_E　江崎---###
                '処理続行可。
                rs.Close()
                rs = Nothing
            Case 1 '該当レコードなしの場合
                rs.Close()
                rs = Nothing

                '商品情報マスタに登録するか確認するメッセージを表示する
                nRet = ZZ00_com.com_showMessage("ZK01Q50", Myhwnd, RetErrBtn) 'YES/NO

                If RetErrBtn = MsgBoxResult.No Then
                    '終了コードにキャンセルを設定して処理を終了する
                    Return PGCANCEL
                End If

                '###---2002/3/12 追加_S　江崎---###
                '0円チェック処理を呼び出す
                nRet = ZK01_chkZeroStock(st)

                If nRet = PGCANCEL Then
                    '処理結果を返し、処理を終了する
                    ZK01_chkGdsMstExist = nRet
                    rs.Close()
                    rs = Nothing
                    Exit Function
                End If
                '###---2002/3/12 追加_E　江崎---###

                '商品情報マスタ登録処理を呼び出す
                nRet = ZK01_regGdsMst(st, m_ErrInf)
                If nRet <> SUCCESS Then
                    Return nRet
                End If

                ''          Case 2 'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_chkGdsMstExist = 1
                m_ErrInf = "商品情報マスタ存在チェック"
                Exit Function
        End Select

        '返り値にSUCCESSをセット
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '商品情報マスタ登録処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/11/17
    '--------------------------------------
    Public Function ZK01_regGdsMst(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用(レコードセットオブジェクト)
        Dim DBErrNum As Integer '（共通）レコードセット作成処理で使用（ADOエラー番号）
        Dim NewGdsCd As Integer '新規登録する商品コード

        On Error Resume Next
        Err.Clear()

        '商品コードを採番する
        strSQL = "SELECT MAX(gds_cd) FROM MTB_GDSINF"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                If IsNull6(rs.Fields(0).Value) = True Then
                    NewGdsCd = 1
                Else
                    NewGdsCd = rs.Fields(0).Value + 1
                End If
                rs.Close()
                rs = Nothing
                ''      Case 1  '該当レコードなしの場合（ありえない）
                ''      Case 2  'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_regGdsMst = 1
                m_ErrInf = "商品情報マスタ登録"
                Exit Function
        End Select

        '商品情報マスタTBLに新規データを登録するSQL文作成
        strSQL = "INSERT INTO MTB_GDSINF ("
        strSQL &= "gds_cd,gds_typecd,maker_cd,gds_model,gds_type,gds_clr,gds_year,"
        strSQL &= "hm_model,hm_type,hm_hes,gds_frmhed,gds_enghed,gds_ted,std_prc,"
        strSQL &= "std_wsprc,cat_ctgcd,store_ctgcd,gdsrgt_typecd,last_update"
        strSQL &= ") VALUES ("
        strSQL = strSQL & NewGdsCd & "," & st.gdsdiv & "," & st.makercd & ","
        strSQL = strSQL & st.gdsmodel & "," & st.gdstype & "," & st.gdsclr & "," & st.gdsyear & ","
        strSQL = strSQL & st.hmmodel & "," & st.hmtype & "," & st.hmhes & ","
        strSQL = strSQL & st.frmhed & "," & st.enghed & "," & st.gdsted & ","

        '新中区分が「新車」の場合、入力の値を基本仕切価格（画面上は仕入価格）、標準小売価格にセットする
        '「中古」の場合は0をセットする
        If st.useddiv = "'0'" Then
            strSQL = strSQL & st.stdprc & ","
            strSQL = strSQL & st.buyprc & ","
        Else
            strSQL &= "0,"
            strSQL &= "0,"
        End If

        strSQL = strSQL & st.strcatcd & "," & st.strctgcd & ",'0',"
        strSQL = strSQL & "#" & Format6(g_LstUpdDate, "YYYY/MM/DD hh:nn:ss") & "#)"

        '（共通）レコードセット作成処理にて、SQL文を実行（INSERT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs, DBErrNum)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '処理が正常に終了した場合
                '処理続行可
                rs.Close()
                rs = Nothing
                ''      Case 1  '該当レコードなしの場合（ありえない）
            Case 2 'ロックエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_regGdsMst = 2
                rs.Close()
                rs = Nothing
                Exit Function
            Case Else 'その他のエラーの場合
                'ADOエラー番号を判定
                If DBErrNum = DUPLICATE1 Or DBErrNum = DUPLICATE2 Then
                    '重複エラーが発生している場合は、他端末更新エラーとする
                    Return 2
                Else
                    'その他のエラーの場合、処理結果コード、エラー情報を返し、処理を終了する
                    ZK01_regGdsMst = 1
                    m_ErrInf = "商品情報マスタ登録"
                    Exit Function
                End If
        End Select

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '既存在庫チェック
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/11/17
    '--------------------------------------
    Public Function ZK01_chkZaikoExist(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        'SQL文の作成
        strSQL = "SELECT sprstc_cd FROM TTB_SPRSTCINF WHERE "
        strSQL = strSQL & "spr_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "spr_frmno = " & st.frmno & " AND "
        strSQL &= "(sell_statcd = '0' OR sell_statcd = '1') AND "
        strSQL &= "del_flg = 0"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
        rs.Close()
        rs = Nothing

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                'DBへの登録は不可である旨のメッセージを返し、処理を終了する。
                Return 3
            Case 1 '該当レコードなしの場合
                Return SUCCESS
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する。
                ZK01_chkZaikoExist = 1
                m_ErrInf = "既存在庫チェック"
                Exit Function
        End Select

    End Function

    '--------------------------------------
    '概要
    '新車／買取・委託チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               チェックＯＫ
    '       ：終了コード            チェックＮＧ（エラーコード）
    '履歴
    '       新規作成    2001/11/17
    '       修正　　    2001/12/18　下取車管理ＴＢＬに存在しないことのチェックを追加
    '--------------------------------------
    Public Function ZK01_chkNewBuy(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '車両情報TBLに重複するレコードがあるかどうかをチェックする
        strSQL = "SELECT del_flg FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & st.frmno & " AND "
        strSQL &= "del_flg = 0"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
        rs.Close()
        rs = Nothing

        Select Case nRet
            Case 0 '該当レコードありの場合、所有されていた履歴が存在するか確認

                strSQL = "SELECT own_hstcd FROM HST_OWNHST WHERE "
                strSQL = strSQL & "own_frmhed = " & st.frmhed & " AND "
                strSQL = strSQL & "own_frmno = " & st.frmno & " AND "
                strSQL &= "del_flg = 0" '##条件追加　2001/12/20　橋本

                'レコードセット作成処理にて、SQL文を実行（SELECT）
                nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
                rs.Close()
                rs = Nothing

                Select Case nRet
                    Case 0 '該当レコードありの場合、チェックＮＧとする
                        Return 5
                    Case 1 '該当レコードなしの場合
                        '次のチェックに進む
                    Case Else 'その他のエラーの場合
                        ZK01_chkNewBuy = 1
                        m_ErrInf = "新車／買取・委託チェック"
                        Exit Function
                End Select

            Case 1 '該当レコードなしの場合、チェックＯＫとする
                '次のチェックに進む
            Case Else 'その他のエラーの場合
                ZK01_chkNewBuy = 1
                m_ErrInf = "新車／買取・委託チェック"
                Exit Function
        End Select

        '###　追加_S　2001/12/18　橋本

        '下取車管理TBLに該当のﾌﾚｰﾑﾅﾝﾊﾞｰが存在しないことを確認する
        strSQL = "SELECT gds_frmhed,gds_frm FROM TTB_USEDCAR WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frm = " & st.frmno & " AND "
        strSQL &= "del_flg = 0"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
        rs.Close()
        rs = Nothing

        Select Case nRet
            Case 0 '該当レコードありの場合、買取不可
                Return 10
            Case 1 '該当レコードなしの場合、買取可
                Return SUCCESS
            Case Else 'その他のエラーの場合
                ZK01_chkNewBuy = 1
                m_ErrInf = "新車／買取・委託チェック"
                Exit Function
        End Select

        '###　追加_E　2001/12/18　橋本

    End Function

    '--------------------------------------
    '概要
    '中古／買取・委託チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               チェックＯＫ
    '       ：終了コード            チェックＮＧ（エラーコード）
    '履歴
    '       新規作成    2001/12/18
    '--------------------------------------
    Public Function ZK01_chkUsedBuy(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '車両情報TBLに同一のﾌﾚｰﾑﾅﾝﾊﾞｰで保有されたレコードがあるかどうかをチェックする
        strSQL = "SELECT cst_cd FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & st.frmno & " AND "
        strSQL &= "del_flg = 0"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        Select Case nRet
            Case 0 '該当レコードありの場合、お客様コードを判定
                If IsNull6(rs.Fields(0).Value) = False Then
                    'お客様コードを持っていればチェックＯＫとする
                    ZK01_chkUsedBuy = SUCCESS
                    rs.Close()
                    rs = Nothing
                Else
                    'お客様コードを持っていない場合、下取車管理情報の有無を判定する
                    rs.Close()
                    rs = Nothing

                    '下取車管理TBLに該当のﾌﾚｰﾑﾅﾝﾊﾞｰが存在しないことを確認する
                    strSQL = "SELECT gds_frmhed,gds_frm FROM TTB_USEDCAR WHERE "
                    strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
                    strSQL = strSQL & "gds_frm = " & st.frmno & " AND "
                    strSQL &= "del_flg = 0"

                    'レコードセット作成処理にて、SQL文を実行（SELECT）
                    nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
                    rs.Close()
                    rs = Nothing

                    Select Case nRet
                        Case 0 '該当レコードありの場合、登録不可
                            Return 10
                        Case 1 '該当レコードなしの場合、登録可
                            Return SUCCESS
                        Case Else 'その他のエラーの場合
                            ZK01_chkUsedBuy = 1
                            m_ErrInf = "中古／買取・委託チェック"
                            Exit Function
                    End Select
                End If
                '/////修正 2004/02/03 江崎 Ver3.00 問合せ票068-031108 対応_S /////
            Case 1 '該当レコードなしの場合、下取車管理情報の有無を判定する
                ZK01_chkUsedBuy = SUCCESS
                rs.Close()
                rs = Nothing
                '下取車管理TBLに該当のﾌﾚｰﾑﾅﾝﾊﾞｰが存在しないことを確認する
                strSQL = "SELECT gds_frmhed,gds_frm FROM TTB_USEDCAR WHERE "
                strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
                strSQL = strSQL & "gds_frm = " & st.frmno & " AND "
                strSQL &= "del_flg = 0"

                'レコードセット作成処理にて、SQL文を実行（SELECT）
                nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
                rs.Close()
                rs = Nothing

                Select Case nRet
                    Case 0 '該当レコードありの場合、登録不可
                        Return 10
                    Case 1 '該当レコードなしの場合、登録可
                        Return SUCCESS
                    Case Else 'その他のエラーの場合
                        ZK01_chkUsedBuy = 1
                        m_ErrInf = "中古／買取・委託チェック"
                        Exit Function
                End Select
                '/////修正 2004/02/03 江崎 Ver3.00 問合せ票068-031108 対応_E /////
            Case Else 'その他のエラーの場合
                If nRet <> 3 Then
                    rs.Close()
                    rs = Nothing
                End If
                ZK01_chkUsedBuy = 1
                m_ErrInf = "中古／買取・委託チェック"
                Exit Function
        End Select

    End Function

    '--------------------------------------
    '概要
    '中古／下取チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               チェックＯＫ
    '       ：終了コード            チェックＮＧ（エラーコード）
    '履歴
    '       新規作成    2001/11/17
    '       修正　　    2001/12/01  下取車に指定された商談番号が特定不能のため、売上ステータスの
    '       　　　　                チェックを外し、保有終了のみをチェックするよう修正。
    '       修正　　    2001/12/12  下取車管理TBL上に存在することを確認するよう修正。
    '       修正　　    2004/12/28  SAGARA Ver4.0対応(調整項目21)
    '--------------------------------------
    Public Function ZK01_chkUsedTrade(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        Dim strSellDate As String = "" '成約日(日付チェック用)
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********

        On Error Resume Next
        Err.Clear()

        '下取車管理TBLに該当のﾌﾚｰﾑﾅﾝﾊﾞｰが存在することを確認する
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        'ﾌﾚｰﾑNo、ﾌﾚｰﾑNoHead、成約日を、下取車管理TBLから取り出す。
        strSQL = "SELECT gds_frmhed,gds_frm,sell_date FROM TTB_USEDCAR WHERE "
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frm = " & st.frmno & " AND "
        strSQL &= "del_flg = 0"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        '日付チェック用に成約日を退避する
        strSellDate = Format6(rs.Fields("sell_date").Value, "YYYY/MM/DD")
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        rs.Close()
        rs = Nothing

        Select Case nRet
            Case 0 '該当レコードありの場合、下取車入荷可能
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
                '下取年月日の日付ﾁｪｯｸ
                '下取り仕入日 < 成約日 の場合は登録を行わない
                If Replace(st.buydate, "#", vbNullString) < strSellDate Then
                    Return 48
                End If
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
                Return SUCCESS
            Case 1 '該当レコードなしの場合、下取車入荷不可
                Return 9
            Case Else 'その他のエラーの場合
                ZK01_chkUsedTrade = 1
                m_ErrInf = "中古／下取チェック"
                Exit Function
        End Select

    End Function

    '--------------------------------------
    '概要
    '下取車管理TBL更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Public Function ZK01_updUsedCar(ByRef st As modZK01.stSQL, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '更新対象の下取車管理TBLのデータを取得するSQL文を作成する
        'SQL文の作成
        strSQL = "SELECT gds_frmhed,gds_frm,del_flg,last_update"
        strSQL &= " FROM TTB_USEDCAR WHERE "
        strSQL = strSQL & "gds_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "gds_frm = " & st.frmno & " AND "
        strSQL &= "del_flg = 0"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合、下取車登録不可のエラーを返し、処理を終了する
                ZK01_updUsedCar = 9
                rs.Close()
                rs = Nothing
                Exit Function
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                '処理結果コード、エラー情報を返し、処理を終了する
                ZK01_updUsedCar = 1
                m_ErrInf = "下取車管理情報更新"
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveFirst()
        rs.Fields("del_flg").Value = -1 '削除フラグ（数値）
        rs.Fields("last_update").Value = CDate6(g_LstUpdDate) '最終更新日時

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            '処理結果コード、エラー情報を返し、処理を終了する
            ZK01_updUsedCar = 1
            m_ErrInf = "下取車管理情報更新"
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        'レコードセットを解放する
        rs.Close()
        rs = Nothing

        '返り値にSUCCESSをセットする
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '所有者履歴TBL更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：st             ,I,    引渡し情報（DB登録用に編集したデータ）
    '       ：ZkData         ,I,    引渡し情報
    '       ：m_ErrInf       ,O,    エラー情報
    '返り値  :SUCCESS               正常
    '       ：終了コード            異常（エラーコード）
    '履歴
    '       新規作成    2001/12/18
    '--------------------------------------
    Public Function ZK01_updOwnHst(ByRef st As modZK01.stSQL, ByRef ZkData As strZKREGDATA, ByRef m_ErrInf As String) As Short

        Dim nRet As Short '処理結果コード
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        'SQL文を作成
        strSQL = "SELECT * FROM HST_OWNHST WHERE "
        strSQL = strSQL & "own_frmhed = " & st.frmhed & " AND "
        strSQL = strSQL & "own_frmno = " & st.frmno & " AND "
        strSQL &= "del_flg = 0 AND "
        strSQL = strSQL & "own_hstcd  = (" & "SELECT MAX(own_hstcd) FROM HST_OWNHST WHERE " & "own_frmhed = " & st.frmhed & " AND " & "own_frmno = " & st.frmno & " AND " & "del_flg = 0)"

        'レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", rs)

        Select Case nRet
            Case 0 '該当レコードありの場合、保有を終了させる
                If IsNull6(rs.Fields("own_enddate").Value) = True Then

                    '委託車両の場合、保有終了年月日には入庫年月日を、それ以外の場合は仕入れ年月日を指定する
                    If ZkData.str_spr_typecd = "1" Then
                        rs.Fields("own_enddate").Value = CDate6(Format6(ZkData.str_spr_whdate, "YYYY/MM/DD"))
                    Else
                        rs.Fields("own_enddate").Value = CDate6(Format6(ZkData.str_spr_date, "YYYY/MM/DD"))
                    End If

                    rs.Fields("last_update").Value = CDate6(g_LstUpdDate)
                    Err.Clear()
                    rs.Update()
                    If Err.Number <> 0 Then
                        ZK01_updOwnHst = 1
                        m_ErrInf = "所有者履歴更新"
                        rs.Close()
                        rs = Nothing
                        Exit Function
                    End If
                End If
            Case 1 '該当レコードなしの場合
                '処理必要なし
            Case Else 'その他のエラーの場合
                If nRet <> 3 Then
                    rs.Close()
                    rs = Nothing
                End If
                ZK01_updOwnHst = 1
                m_ErrInf = "所有者履歴更新"
                Exit Function
        End Select

        rs.Close()
        rs = Nothing

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '0円仕入チェック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：ZkData         ,I,    引渡し情報
    '返り値  :SUCCESS               正常
    '　　　　:FAILURE           　  異常
    '履歴
    '       新規作成    2002/3/12
    '--------------------------------------
    Private Function ZK01_chkZeroStock(ByRef st As modZK01.stSQL) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim PrcStat As Short '仕入・小売価格ステータス

        If st.useddiv = "'0'" Then
            PrcStat = 0
            '仕切価格のチェック　　　　　　　　　※新車のみ
            If st.buyprc = "0" Then
                PrcStat = 1
            End If
            '標準小売価格のチェック　　　　　　　※新車のみ
            If st.stdprc = "0" Then
                PrcStat += 2
            End If

            Select Case PrcStat
                Case 1
                    '処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("ZK01Q49", Myhwnd, RetErrBtn, "仕入価格")
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
                Case 2
                    '                処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("ZK01Q49", Myhwnd, RetErrBtn, "標準小売価格")
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
                Case 3
                    '処理続行するか確認するメッセージの表示
                    nRet = ZZ00_com.com_showMessage("ZK01Q49", Myhwnd, RetErrBtn, "仕入価格・標準小売価格")
                    If RetErrBtn = MsgBoxResult.Cancel Then
                        Return PGCANCEL
                    End If
            End Select
        End If

        Return SUCCESS

    End Function

    '------------------------------------
    '概要
    ' お客様名*フレームナンバー比較
    '担当者
    ' 江崎泰光
    '引数名     I/O           コメント
    '   ZkData          , I , 引継ぎ情報構造体
    '戻値
    '履歴
    '　新規作成：2004/01/16
    '------------------------------------
    Public Function ChkCstFno(ByRef ZkData As strZKREGDATA) As Short

        On Error Resume Next
        Err.Clear()

        Dim strSQL As String = ""
        Dim objRec As ADODB.RecordSet = Nothing
        Dim Ret As Short
        Dim strSQL2 As String = ""
        Dim objRec2 As ADODB.RecordSet = Nothing

        ChkCstFno = GRETVAL_NG

        If (ZkData.str_cstcd = vbNullString) Or (ZkData.str_spr_frmhed = vbNullString) Or (ZkData.str_spr_frmno = vbNullString) Then
            'パラメータのどれか一つでも入っていなかったら処理抜ける
            Return GRETVAL_OK
        End If

        strSQL = ""
        strSQL &= "SELECT cst_cd FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & ZZ00_com.com_convSQL(Trim(ZkData.str_spr_frmhed)) & " AND "
        strSQL = strSQL & "gds_frmno = " & ZZ00_com.com_convSQL(Trim(ZkData.str_spr_frmno)) & ""

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL, "", objRec)

        If Ret = 1 Then
            '車両情報にない場合
            ChkCstFno = GRETVAL_OK
            objRec.Close()
            objRec = Nothing
            Exit Function
        ElseIf Ret <> 0 Then
            'その他エラー
            ChkCstFno = GRETVAL_NG
            objRec.Close()
            objRec = Nothing
            Exit Function
        End If

        objRec.MoveFirst()

        If CStr(objRec.Fields("cst_cd").Value) = vbNullString Then
            strSQL2 = ""
            strSQL2 &= "SELECT cst_cd FROM TTB_USEDCAR WHERE "
            strSQL2 = strSQL2 & "gds_frmhed = " & ZZ00_com.com_convSQL(Trim(ZkData.str_spr_frmhed)) & " AND "
            strSQL2 = strSQL2 & "gds_frm = " & ZZ00_com.com_convSQL(Trim(ZkData.str_spr_frmno)) & ""
            'レコードセットのオープン
            Ret = ZZ00_com.com_makNewRecordset(gdbSysConnection, strSQL2, "", objRec2)

            If Ret > 1 Then
                ChkCstFno = GRETVAL_NG
                objRec.Close()
                objRec = Nothing
                objRec2.Close()
                objRec2 = Nothing
                Exit Function
            End If

            If ZkData.str_cstcd = CStr(objRec2.Fields("cst_cd").Value) Then
                '仕入車両がお客様の保有車だった場合
                ChkCstFno = GRETVAL_OK
                objRec.Close()
                objRec = Nothing
                objRec2.Close()
                objRec2 = Nothing
                Exit Function
            End If
            ' MODIFIED sugisawa objRec2 dealloc
            If objRec2 IsNot Nothing Then
                objRec2.Close()
                objRec2 = Nothing
            End If

        End If

        If ZkData.str_cstcd <> CStr(objRec.Fields("cst_cd").Value) Then
            '仕入車両がお客様の保有車ではない場合
            objRec.Close()
            objRec = Nothing
            Return GRETVAL_CHKERR
        End If

        '仕入車両がお客様の保有車だった場合
        objRec.Close()
        objRec = Nothing
        Return GRETVAL_OK

    End Function

End Module
