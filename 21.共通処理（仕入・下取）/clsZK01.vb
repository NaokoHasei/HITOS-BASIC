' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"

' UPGRADE_INFO (#06E1): Current project references the 'hitoscom' COM type library.
' UPGRADE_INFO (#06E1): Current project references the 'hitossub' COM type library.
' UPGRADE_INFO (#07F1): The 'hitoscom' type library is never used in current project. Consider deleting it from VB6 project references.
' UPGRADE_INFO (#07F1): The 'hitossub' type library is never used in current project. Consider deleting it from VB6 project references.

#End Region
Option Explicit Off
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

'--------------------------------------
'概要
'共通処理（仕入・下取）　クラスモジュール
'担当者
'橋本真矢
'履歴
'       新規作成    2001/10/17
'--------------------------------------
'仕入情報登録時 データ構造体　（仕入管理と下取車入荷で使用）
<VB6Object("hitosbuy.strZKREGDATA")> _
Public Structure strZKREGDATA

	Public str_sprstc_cd As String '   仕入在庫番号
	Public str_spr_typecd As String '   仕入区分コード
	Public str_gds_typecd As String '   商品区分コード
	Public str_spr_usedcd As String '   新中区分コード
	Public str_buyer_cd As String '   仕入先コード
	Public str_spr_date As String '   仕入年月日
	Public str_maker_cd As String '   メーカーコード
	Public str_store_ctgcd As String '   自店カテゴリコード
	Public str_cat_ctgcd As String '   カタログカテゴリコード
	Public str_gds_model As String '   機種
	Public str_gds_typenm As String '   タイプ
	Public str_gds_clr As String '   カラー
	Public str_gds_year As String '   年式
	Public str_hm_model As String '   社内機種
	Public str_hm_type As String '   社内タイプ
	Public str_hm_hes As String '   ＨＥＳ名
	Public str_spr_frmhed As String '   フレームナンバーＨＥＡＤ
	Public str_spr_frmno As String '   フレームナンバー
	Public str_gds_enghed As String '   エンジンナンバーＨＥＡＤ
	Public str_gds_engno As String '   エンジンナンバー
	Public str_gds_ted As String '   排気量
	Public str_spr_dist As String '   走行距離
	Public str_spr_prc As String '   仕入価格
	Public str_spr_prctypecd As String '   税込・税抜区分コード
	Public str_spr_tax As String '   消費税
	Public str_spr_prctaxfree As String '   仕入価格（税抜）
	Public str_spr_prcmod As String '   仕切修正
	Public str_spr_rprprc As String '   加修費
	Public str_spr_stcprc As String '   商品原価
	Public str_std_prc As String '   標準小売価格
	Public str_wh_cd As String '   置場所コード
	Public str_spr_whdate As String '   入庫年月日
	Public str_spr_exaper As String '   完検証有効期限
	Public str_gds_rgtarea As String '   登録番号（地区）
	Public str_gds_rgtkana As String '   登録番号（かな）
	Public str_gds_rgtno As String '   登録番号（番号）
	Public str_gds_rgtfstdate As String '   初年度登録年月日
	Public str_gds_rgtdate As String '   登録年月日
	Public str_gds_motlmt As String '   車検期限
	Public str_gds_callmt As String '   自賠責期限
	Public str_frmhwnd As Integer '   呼出元画面のフォームハンドル
	Public str_AplId As String '   呼出元画面ＩＤ
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public sprdateEnabled As Boolean '   仕入年月日月締判定
	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.VariantBool)> _
	Public sprwhdateEnabled As Boolean '   入庫年月日月締判定
	'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
	Public str_buyertypecd As String '   仕入先区分コード
	Public str_cstcd As String '   お客様コード
    '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
    Public str_WRRID As String '   保証ID
End Structure

'最終更新日時データ構造体
<VB6Object("hitosbuy.strZKUPDATEDAT")> _
Public Structure strZKUPDATEDAT

	Public lstupd_stockinf As String
	Public lstupd_carinf As String
End Structure

<System.Runtime.InteropServices.ProgID("hitosbuy.clsZK01")> _ 
<VB6Object("hitosbuy.clsZK01")> _
Public Class clsZK01

    '--------------------------------------
    '概要
    '   車両情報更新日付プロパティ取得処理
    '   メイン処理実行後に取得すること。
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：車両情報更新日付     ,O,     文字列
    '履歴
    '       新規作成    2001/11/02
    '--------------------------------------
    Public ReadOnly Property CarInfUpdDate() As String
        Get
            'エラー抑止
            On Error Resume Next
            Err.Clear()

            'プロジェクト内共通システム日付変数の値を設定する
            Return prop_Car_LstUpdDate

        End Get
    End Property

    '--------------------------------------
    '概要
    '   仕入在庫情報更新日付プロパティ取得処理
    '   メイン処理実行後に取得すること。
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：車両情報更新日付     ,O,     文字列
    '履歴
    '       新規作成    2001/11/02
    '--------------------------------------
    Public ReadOnly Property StcInfUpdDate() As String
        Get
            'エラー抑止
            On Error Resume Next
            Err.Clear()

            'プロジェクト内共通システム日付変数の値を設定する
            Return prop_Stock_LstUpdDate

        End Get
    End Property

    '--------------------------------------
    '概要
    '   仕入在庫番号プロパティ取得処理
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：仕入在庫番号
    '履歴
    '       新規作成    2001/11/02
    '--------------------------------------
    Public ReadOnly Property SprStcCd() As String
        Get
            'エラー抑止
            On Error Resume Next
            Err.Clear()

            'プロジェクト内仕入在庫番号変数の値を設定する
            Return g_SprStcCd

        End Get
    End Property

    '--------------------------------------
    '概要
    '    エラー情報プロパティ取得処理
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：エラー情報
    '履歴
    '       新規作成    2001/11/02
    '--------------------------------------
    Public ReadOnly Property ErrInf() As String
        Get
            'エラー抑止
            On Error Resume Next
            Err.Clear()

            'プロジェクト内エラー情報変数の値を設定する
            Return g_ErrInf

        End Get
    End Property

    '--------------------------------------
    '概要
    '共通処理（仕入・下取）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：ZkData            ,I,     引渡し情報
    '       ：ZkLstUpd           ,I/O,   最終更新日時情報
    '       ：dbSysConnection   ,I,     ＤＢコネクション
    '       ：objCommon         ,I,     共通関数オブジェクト
    '返値   ：終了コード        正常：0、キャンセル：99、エラーの場合は対応のエラーコード
    '履歴
    '       新規作成    2001/10/17
    '--------------------------------------
    Public Function ZK01_Start(ByRef ZkData As strZKREGDATA, ByRef ZkLstUpd As strZKUPDATEDAT, ByVal dbSysConnection As ADODB.Connection, ByVal objCommon As Object, ByVal CtlDate As Date, Optional ByRef GdsSellStat As Short = 0) As Short

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        'グローバル変数の初期化
        g_LstUpdDate = ""
        g_CtlDate = CtlDate

        'GdsSellStatに1が入っていなかったら-1を代入
        If GdsSellStat <> 1 Then
            GdsSellStat = -1
        End If

        'パラメタのチェックを行う
        'システムＤＢコネクションのチェック
        If dbSysConnection Is Nothing Then
            ZK01_Start = 1
            o_ErrInf = "パラメータチェックエラー"
            Exit Function
        End If
        '共通関数オブジェクトのチェック
        If objCommon Is Nothing Then
            ZK01_Start = 1
            o_ErrInf = "パラメータチェックエラー"
            Exit Function
        End If

        'グローバル領域にオブジェクトを設定する
        '共通関数オブジェクト
        ZZ00_com = objCommon
        'システムＤＢコネクション
        gdbSysConnection = dbSysConnection

        'ローカルのオブジェクトを切断する
        '共通関数オブジェクト
        objCommon = Nothing
        'システムＤＢコネクション
        dbSysConnection = Nothing

        '今回使用する最終更新日時を取得し、グローバル領域に保存する。
        g_LstUpdDate = Format6(Now, "YYYY/MM/DD hh:nn:ss")

        '業務処理を実行する
        nRet = ZK01_regZaikoInf(ZkData, ZkLstUpd, GdsSellStat)
        If nRet <> SUCCESS Then
            ZK01_Start = g_EndCd
            '登録／更新処理が異常終了した場合、更新前の最終更新日時を
            'プロパティを通して呼び出し元に返す
            prop_Car_LstUpdDate = ZkLstUpd.lstupd_carinf
            prop_Stock_LstUpdDate = ZkLstUpd.lstupd_stockinf
            ZZ00_com = Nothing
            gdbSysConnection = Nothing
            Exit Function
        End If

        '登録／更新処理が正常に終了した場合、今回使用したシステム日時を
        'プロパティを通して呼び出し元に返す
        prop_Car_LstUpdDate = g_LstUpdDate
        prop_Stock_LstUpdDate = g_LstUpdDate

        'ローカルのオブジェクトを切断する
        '共通関数オブジェクト
        ZZ00_com = Nothing
        'システムＤＢコネクション
        gdbSysConnection = Nothing

        '返り値に正常をセットする
        Return SUCCESS

    End Function
	
	#Region "Constructor"
	
	'A public default constructor
	Public Sub New()
		' Add initialization code here
	End Sub
	
	#End Region

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Shared Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

End Class
