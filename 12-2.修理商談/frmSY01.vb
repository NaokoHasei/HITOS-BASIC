' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

'0：登録前　1:パターン登録前　2:受付前(1015追加) 3:受付修正
Public Enum enmYobidasiFlg
	'***** レジストフラグ内容（列挙型）
	enmYobidasiFlg_MitumoriChk = 0 '----- 見積
	enmYobidasiFlg_PtnTourokuChk = 1 '----- パターン登録
	enmYobidasiFlg_UketukeChk = 2 '----- 受付
	enmYobidasiFlg_UketukeSSChk = 3 '----- 受付修正
End Enum

Friend Class frmSY01

	Private Const WorkDB As Short = 1
	'作業用DB
	Private Const SystemDB As Short = 0
	'本DB
	Private Const CurID As String = "SY01"
	'自画面ID
	Private Const GYOUM_NM As String = "修理商談"
	'業務名
	
	'関数戻り値
	Private Const SUCCESS As Short = 0
	'関数戻り値：成功
	Private Const FAILURE As Short = 1
	'関数戻り値：失敗
	Private Const WARNING As Short = 2
	'関数戻り値：警告
	'フラグ
	Private Const CHANGED As Short = 1
	'変更有り
	Private Const NOCHANGED As Short = 0
	'変更無し
	'フラグ(グリッド)
	Private Const NewBsn As Short = 0
	'新規商談
	Private Const OldBsn As Short = 1
	'過去商談
	Private Const OldBsnP As Short = 2
	'過去商談(パターン)
	
	'ロストフォーカス対応一時退退避データ
	Private m_HideData As String = "" '一時退避データ
	Private m_HideData_Flm As String = "" '一時退避データ（フレームナンバー）
	
	Private Const ARI As String = "有"
	Private Const NASI As String = "無"
	
	Private Const NOFILE As Integer = -1610612735
	'ファイルなし
	Private Const NOSHEET As Integer = -1610612531
	'シートなし
	Private Const NOITEM As Integer = -1610612702
	'変数なし
	
	Private Const mCnsMitumori As Short = 1
	Private Const mCnsUketuke As Short = 2
	Private Const mCnsUriage As Short = 3
	Private Const mCnsTukijime As Short = 4
	Private Const mCnsRejisuto As Short = 5
	Private Const mCnsYokusi As Short = 6
	Private m_intSts As Short '元商談擬似ステータス
	
	'CSV
	Private Const FileName As String = "HOPS.csv"
	'CSVファイル名
	'帳票名
	Public SY01_File_NM As String = ""
	
	Private Recordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Private wk_Recordset As ADODB.RecordSet 'ＡＤＯレコードセット(作業用)
	
	'********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
	'********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

	Private m_LoadFlg As Short 'フォームロード済フラグ
	Private m_ChgText_Flg As Short '項目変更フラグ
	Private m_ChgNum_Flg As Short '数値項目変更フラグ
	Private m_NextFrm_Id As String = "" '遷移先画面の画面ID
	Private m_GdsUmuFlg As Short '車両情報存在フラグ
	Private m_GdsHstUmuFlg As Short '車両履歴存在フラグ
	Private m_Bkup_SortKey As String = "" 'ソートキー
	
	Private m_BsnStatus As String = "" '商談ステータスコード
	Private m_CstCD As String = "" 'お客様コード
	Private m_CstKn As String = "" 'お客様名フリガナ
	'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_S /////
	Private m_CstFstKn As String = "" 'お客様名フリガナ（姓）
	Private m_CstLstKn As String = "" 'お客様名フリガナ（名）
	'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_E /////
	Private m_FrmnoHed As String = "" 'フレームナンバーHEAD
	Private m_Frmno As String = "" 'フレームナンバー
	Private m_EngnoHed As String = "" 'エンジンナンバーHEAD
	Private m_Engno As String = "" 'エンジンナンバー
	Private m_Revrate As String = "" 'レバレート
	Private m_Tax As String = "" '消費税
	Private m_Bsncd As String = "" '商談番号
	Private m_CstFstNM As String = "" 'お客様名（姓）
	Private m_CstLstNM As String = "" 'お客様名（名）
	Private m_UpdDate As String = "" '更新日付
	Private m_Ptncd As String = "" 'パターン番号
	Private m_BsnLmt As String = "" '有効期限
	
    '店舗情報
    '******< 2023/08/23 WATANABE-START (インボイス対応) >******
    Private m_tekikaku_cd As String = "" '適格事業者登録番号
    '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
	Private m_StoreNm As String = "" '店名
	Private m_StrZip As String = "" '郵便番号
	Private m_StrAddr1 As String = "" '住所１
	Private m_StrAddr2 As String = "" '住所２
	Private m_StrTel As String = "" '電話番号
	Private m_StrEmail1 As String = "" 'E-MAIL1
	Private m_StrEmail2 As String = "" 'E-MAIL2
	Private m_StrURL As String = "" 'URL
	Private m_StrFnc As String = "" '振込金融機関名
	Private m_StrFncBrn As String = "" '振込支店名
	Private m_StrAcctcd As String = "" '振込口座種類
	Private m_StrAcctNo As String = "" '振込口座番号
	Private m_StrAcctNm As String = "" '口座名義
	Private m_Strmsg1 As String = "" 'メモMSG１
	Private m_Strmsg2 As String = "" 'メモMSG２
	Private m_KanriNengetu As String = "" '管理年月
	'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
	Private m_StreJibaiFlg As String = "" 'e-JIBAI接続区分
	Private m_StreJibaiGW As String = "" 'e-JIBAI接続先GWのURL
	'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
	'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Private m_str_fax As String = "" 'FAX番号
	'******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
	'受付日ダイアログ用変数
	Private m_StrUketuke As String = ""
	'売上日ダイアログ用変数
	Private m_StrUriage As String = ""
	
	Private m_curCyousei As Decimal
	Private m_curSeikyu As Decimal
	Private m_Rejist As Short
    Private udtNum As frmSY01._udtNum
    Private udtStrTxt As frmSY01._udtStrTxt
	Private m_intWK As Short
	
	'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
	Private str_eJIBAI As hitoscom.str_EJIBAI_PARAM
	'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

    'modified yukuta start
    '画面サイズの保持
    Private lngBeforeScreenSizeWidth As Long
    Private lngBeforeWindowState As Integer
    'グリッドソート時に除外した空白行数
    Private intDelRecCNT As Integer
    'modified yukuta end

    '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '金額情報消費税額用変数
	Public m_curTaxTaxAmt As Decimal '課税対象合計
	Public m_curTaxParts As Decimal '部品代
	Public m_curTaxItem As Decimal '用品代
	Public m_curTaxOil As Decimal '油脂代
	Public m_curTaxLcharge As Decimal '工賃計
	Public m_curTaxPartsItem As Decimal '部用品合計
	Public m_curTaxGdsExpstx As Decimal '登録諸費用
	Public m_curTaxRprDsct As Decimal '調整額
	
	'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

	'***************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>***************
    Private AfterCalcNum As frmSY01._AfterCalcNum

    ' $TODO: MODIFIED NINOMIYA
    Public cboArrayD As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Public cboArrayC As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Public imtxtArray As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    Public immskArray As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcMask)
    Public imnumArray1 As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Public imnumArray2 As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Public imdatArray As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)

    '再計算判定数値項目保存構造体
    Friend Structure _AfterCalcNum

        Public Seikyugaku As Decimal '請求額
        Public Cyouseigaku As Decimal '調整額
        Public Genkin As Decimal '現金
        Public Kurejitto As Decimal 'クレジット
        Public Sonota As Decimal 'その他
        Public Riritu As Double 'クレジット利率
        Public Siharai As String '支払回数
        Public Bornus As Decimal 'ボーナス金額
        Public Bkaisu As Short 'ボーナス回数
        Public GrdVal As String 'グリッドの値
        Public ChkGenkin As Short '現金(チェックボックス)
        Public ChkCrdt As Short 'クレジット(チェックボックス）
        Public ChkOther As Short 'その他(チェックボックス)

        '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
        Public Cyouseigaku_Zeinuki As Decimal '税抜調整額
        '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

    End Structure
	
	'***************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>***************

	'数値項目保存構造体-----------------------------------------------
    Friend Structure _udtNum

        Public Seikyugaku As Decimal '請求額
        Public Cyouseigaku As Decimal '調整額
        Public Genkin As Decimal '現金
        Public Kurejitto As Decimal 'クレジット
        Public Sonota As Decimal 'その他
        Public Riritu As Double 'クレジット利率
        Public Siharai As String '支払回数
        Public Bornus As Decimal 'ボーナス金額
        Public Bkaisu As Short 'ボーナス回数

        '***************<<↓↓　新規追加開始　2001/12/01　三戸　↓↓>>***************
        Public GrdVal As String 'グリッドの値
        Public ChkGenkin As Short '現金(チェックボックス)
        Public ChkCrdt As Short 'クレジット(チェックボックス）
        Public ChkOther As Short 'その他(チェックボックス)
        '***************<<↑↑　新規追加終了　2001/12/01　三戸　↑↑>>***************

        '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
        Public Cyouseigaku_Zeinuki As Decimal '税抜調整額
        '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

    End Structure

	'テキスト項目(≠数値項目)保存構造体-----------------------------------------------
    Friend Structure _udtStrTxt

        Public CstName As String 'お客様コード
        Public SyoudanNB As String 'ご商談番号
        Public SDDate As Object 'ご商談日/受付日/売上日
        Public Yukou As Object '見積有効期限
        Public tantou As String '担当者名
        Public SKB As String '商品区分
        Public maker As String 'メーカー
        Public Taipu As String 'タイプ
        Public YearTP As String '年式
        Public Kisyu As String '機種
        Public Color As String 'カラー
        Public Haiki As String '排気量
        Public Touroku1 As String '登録番号左
        Public Touroku2 As String '登録番号中
        Public Touroku3 As String '登録番号右
        Public SKKyori As String '走行距離
        Public FrmNBH As String 'フレームヘッド
        Public FrmNB As String 'フレームNO
        Public SyuriKB As String '修理区分
        Public sNaiyou As String '修理内容
        Public SyoNendo As Object '初年度登録日
        Public Suketukebi As Object '修理受付日
        Public SKigen As Object '車検期限
        Public NYotei As Object '納車予定日
        Public NextTK As Object '次回点検日
        Public Gchk As Integer '現金チェック
        Public Kchk As Integer 'クレジットチェック
        Public Schk As Integer 'その他チェック
        Public Sonota As String 'その他
        Public Company As String 'クレジット会社
        Public Free1 As Integer '車検チェック
        Public Free2 As Integer '保険証チェック
        Public Free3 As Integer 'メットチェック
        Public Free4 As Integer '自由1チェック
        Public Free5 As Integer '自由2チェック
        Public Jiyu1 As String '自由設定項目1
        Public Jiyu2 As String '自由設定項目2
        Public Memo As String 'メモ
    End Structure

	Private flgShopDataPrint As frmSY01.enmflgShopDataPrint '----- 店舗情報印刷フラグ
	Friend Enum enmflgShopDataPrint
		'***** 店舗情報印刷フラグ内容（列挙型）
		enmflgShopDataPrint_TRUE = 1 '----- 店舗情報印刷有り
		enmflgShopDataPrint_FALSE = 0 '----- 店舗情報印刷無し
	End Enum

	'絞込用退避領域
	Private SQE_SyouhinKBN As String = "" '商品区分
	Private SQE_Maker As String = "" 'メーカー
	Private SQE_Kisyu As String = "" '機種
	Private SQE_Type As String = "" 'タイプ
	Private SQE_Color As String = "" 'カラー
	Private FileLineNo As Integer 'ファイル行数
	Private s As String = "" 'グリッドデータ退避用
	Private sDrpBunruiString As String = "" '分類ドロップ文字列
	Private sDrpSagyouString As String = "" '作業ドロップ文字列

	'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	Friend Enum enmCalcType
		enmCalcType_GOUKEI = 1 '----- 合計額計算
		enmCalcType_CHOSEI = 2 '----- 調整額計算
	End Enum
	
	'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	
	'/////追加 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
	Private Const HOPSVER2 As String = "HOPS200"
	'HOPSファイルのバージョン識別（Ver2）
	'/////追加 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
	
	'********<< 2004/12/27 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	Private Const HOPSVER3 As String = "HOPS300"
	'HOPSファイルのバージョン識別（Ver3）
	'********<< 2004/12/27 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
	
	'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
	Private Const FORM_DEF_TITLE As String = "修理商談 - 修理商談"
	'frmSY01キャプション
	'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

    '--------------------------------------
    '概要
    '構造体に初期画面表示項目(数値)を格納
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '返り値
    '無し
    '履歴
    '       新規作成    2001/10/21
    '       2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
    '--------------------------------------
	Private Sub Sub_Num_Kakunou()
		Dim i As Short 'グリッドの非課税チェックの初期値投入用カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'**************************
		'非課税チェックに初期値０投入
		'**************************
		For i = 1 To grdRprBsnD.Rows - 1
            If fncN2DZ(grdRprBsnD.TextMatrix(i, cKAZEI)) <> -1 Then
                grdRprBsnD.TextMatrix(i, cKAZEI) = 0
            End If
		Next
		
		'数値項目保存構造体-----------------------------------------------
		With udtNum
			.Seikyugaku = Gfnc_Null_Chg(imnumArray2(0).Value) '請求額
			.Cyouseigaku = Gfnc_Null_Chg(imnumArray2(10).Value) '調整額
			.Genkin = Gfnc_Null_Chg(imnumArray2(15).Value) '現金
			.Kurejitto = Gfnc_Null_Chg(imnumArray2(16).Value) 'クレジット
			.Sonota = Gfnc_Null_Chg(imnumArray2(17).Value) 'その他
			.Riritu = Gfnc_Null_Chg(imnumArray2(18).Value) 'クレジット利率
			.Siharai = cboArrayD(11).Text '支払回数
			.Bornus = Gfnc_Null_Chg(imnumArray2(23).Value) 'ボーナス金額
			.Bkaisu = Gfnc_Null_Chg(imnumArray2(24).Value) 'ボーナス回数
			
			'***************<<↓↓　新規追加開始　2001/12/01　三戸　↓↓>>***************
            ' TODO: CELL TEST OK
            .GrdVal = ZZ00_com.GetGridCellRangeVB6VSFlex(grdRprBsnD, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) 'グリッドの値
            .ChkGenkin = Gfnc_Null_Chg(chkArray(0).Value) '現金(チェック)
			.ChkCrdt = Gfnc_Null_Chg(chkArray(1).Value) 'クレジット(チェック）
			.ChkOther = Gfnc_Null_Chg(chkArray(2).Value) 'その他(チェック)
			'***************<<↑↑　新規追加終了　2001/12/01　三戸　↑↑>>***************
			
			'********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
			.Cyouseigaku_Zeinuki = Gfnc_Null_Chg(imnumArray2(35).Value) '税抜調整額
			'********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********
			
		End With

	End Sub
	
	'--------------------------------------
	'概要
	'Nullを0に格納
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'valWkctl 　　　I/O　　コントロール値
	'返り値
	'無し
	'履歴
	'       新規作成    2001/10/21
	'--------------------------------------
	Private Function Gfnc_Null_Chg(ByVal valWkctl As Object) As Decimal
		On Error Resume Next
		Err.Clear()

		'値がNULLのときに0に変換
		If IsNull6(valWkctl) = True Then
			Return 0
		Else
			Return valWkctl
		End If
		
	End Function
	
	'--------------------------------------
	'概要
	'Nullを""に格納
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'valWkctl 　　　I/O　　コントロール値
	'返り値
	'無し
	'履歴
	'       新規作成    2001/10/21
	'--------------------------------------
	Private Function Gfnc_Kara_Chg(ByVal valWkctl As Object) As String
		On Error Resume Next
		Err.Clear()
		
		'値がNULLのときに""に変換
		If IsNull6(valWkctl) = True Then
			Return ""
		Else
			Return valWkctl
		End If
		
	End Function
	
	'--------------------------------------
	'概要
	'構造体に初期画面表示項目(数値)を格納
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'無し
	'履歴
	'       新規作成    2001/10/21
	'       2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
	'--------------------------------------
	Private Sub Sub_Num_Clear()
		
		On Error Resume Next
		Err.Clear()

		'数値項目保存構造体-----------------------------------------------
		With udtNum
			.Seikyugaku = 0 '請求額
			.Cyouseigaku = 0 '調整額
			.Genkin = 0 '現金
			.Kurejitto = 0 'クレジット
			.Sonota = 0 'その他
			.Riritu = 0# 'クレジット利率
			.Siharai = "" '支払回数
			.Bornus = 0 'ボーナス金額
			.Bkaisu = 0 'ボーナス回数
			
			'***************<<↓↓　新規追加開始　2001/12/01　三戸　↓↓>>***************
			.GrdVal = "" '明細の値
			.ChkGenkin = 0 '現金(チェック)
			.ChkCrdt = 0 'クレジット(チェック)
			.ChkOther = 0 'その他(チェック)
			'***************<<↑↑　新規追加終了　2001/12/01　三戸　↑↑>>***************
			
			'********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
			.Cyouseigaku_Zeinuki = 0 '税抜調整額
			'********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********
			
		End With
		
		m_ChgNum_Flg = NOCHANGED
	End Sub
	
	'--------------------------------------
	'概要
	'画面数値項目に変更があったかを判定
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　FALSE　変更有り/TRUE　変更なし
	'無し
	'履歴
	'       新規作成    2001/10/21
	'       2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
	'--------------------------------------
	Private Function fnc_Num_Change() As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Num_Change = False
		
		'**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********
		'比較-----------------------------------------------
		With udtNum
			If .Seikyugaku <> NumChang(ByVal6(imnumArray2(0).Value)) Then '請求額
				Exit Function
			End If
			
			If .Cyouseigaku <> NumChang(ByVal6(imnumArray2(10).Value)) Then '調整額
				Exit Function
			End If
			
			If .Genkin <> NumChang(ByVal6(imnumArray2(15).Value)) Then '現金
				Exit Function
			End If
			
			If .Kurejitto <> NumChang(ByVal6(imnumArray2(16).Value)) Then 'クレジット
				Exit Function
			End If
			
			If .Sonota <> NumChang(ByVal6(imnumArray2(17).Value)) Then 'その他
				Exit Function
			End If
			
			If .Riritu <> CDbl(NumChang(ByVal6(imnumArray2(18).Value))) Then 'クレジット利率
				Exit Function
			End If
			
			If .Siharai <> cboArrayD(11).Text Then '支払回数
				Exit Function
			End If
			
			If .Bornus <> NumChang(ByVal6(imnumArray2(23).Value)) Then 'ボーナス金額
				Exit Function
			End If
			
			If .Bkaisu <> CShort(NumChang(ByVal6(imnumArray2(24).Value))) Then 'ボーナス回数
				Exit Function
			End If
			'**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********
			
			'***************<<↓↓　新規追加開始　2001/12/01　三戸　↓↓>>***************
            ' TODO: CELL TEST OK
            If .GrdVal <> ZZ00_com.GetGridCellRangeVB6VSFlex(grdRprBsnD, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) Then
                Exit Function
            End If

            If .ChkGenkin <> chkArray(0).Value Then '現金(チェック)
                Exit Function
            End If

            If .ChkCrdt <> chkArray(1).Value Then 'クレジット(チェック)
                Exit Function
            End If

            If .ChkOther <> chkArray(2).Value Then 'その他(チェック)
                Exit Function
            End If
            '***************<<↑↑　新規追加終了　2001/12/01　三戸　↑↑>>***************

            '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
            If .Cyouseigaku_Zeinuki <> NumChang(ByVal6(imnumArray2(35).Value)) Then '税抜調整額
                Exit Function
            End If
            '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

        End With
		
		Return True
		
	End Function
	
	'--------------------------------------
	'概要
	'画面テキスト項目に変更があったかを判定
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　FALSE　変更有り/TRUE　変更なし
	'無し
	'履歴
	'       新規作成    2001/10/21
	'--------------------------------------
	Private Function fnc_Text_Change() As Boolean
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Text_Change = False
		
		With udtStrTxt
			If .CstName <> txtArray(0).Text Then 'お客様コード
				Exit Function
			End If
			
            If .SyoudanNB <> immskArray(0).Text Then '商談番号
                Exit Function
            End If
			
            If .SDDate <> Format6(imdatArray(0).Text, "yyyy/mm/dd") Then 'ご商談日/受付日/売上日
                Exit Function
            End If
			
            If .Yukou <> imdatArray(1).Text Then
                Exit Function
            End If
			
			If .tantou <> cboArrayD(0).Text Then '担当者名
				Exit Function
			End If
			If .SKB <> cboArrayD(1).Text Then '商品区分
				Exit Function
			End If
			If .maker <> cboArrayD(2).Text Then 'メーカー
				Exit Function
			End If
			If .Taipu <> cboArrayC(4).Text Then 'タイプ
				Exit Function
			End If
			If .YearTP <> cboArrayC(6).Text Then '年式
				Exit Function
			End If
			If .Kisyu <> cboArrayC(3).Text Then '機種
				Exit Function
			End If
			If .Color <> cboArrayC(5).Text Then 'カラー
				Exit Function
			End If
            If .Haiki <> imnumArray1(0).Text Then '排気量
                Exit Function
            End If
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
			If .Touroku1 <> cboArrayC(12).Text Then '登録番号左
				Exit Function
			End If
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
			If .Touroku2 <> imtxtArray(6).Text Then '登録番号中
				Exit Function
			End If
			If .Touroku3 <> imtxtArray(7).Text Then '登録番号右
				Exit Function
			End If
            If .SKKyori <> imnumArray1(2).Text Then '走行距離
                Exit Function
            End If
			If .FrmNBH <> imtxtArray(0).Text Then 'フレームヘッド
				Exit Function
			End If
			If .FrmNB <> imtxtArray(1).Text Then 'フレームNO
				Exit Function
			End If
			If .SyuriKB <> cboArrayD(8).Text Then '修理区分
				Exit Function
			End If
			If .sNaiyou <> cboArrayC(9).Text Then '修理内容
				Exit Function
			End If
            If .SyoNendo <> imdatArray(2).Text Then '初年度登録日
                Exit Function
            End If
            If .SKigen <> imdatArray(4).Text Then '車検期限
                Exit Function
            End If
            If .NYotei <> imdatArray(5).Text Then '納車予定日
                Exit Function
            End If
            If .NextTK <> imdatArray(6).Text Then '次回点検日
                Exit Function
            End If
			If .Gchk <> chkArray(0).Value Then '現金チェック
				Exit Function
			End If
			If .Kchk <> chkArray(1).Value Then 'クレジットチェック
				Exit Function
			End If
			If .Schk <> chkArray(2).Value Then 'その他チェック
				Exit Function
			End If
			If .Sonota <> imtxtArray(2).Text Then 'その他
				Exit Function
			End If
			If .Company <> cboArrayD(10).Text Then 'クレジット会社
				Exit Function
			End If
			If .Free1 <> chkArray(3).Value Then '車検チェック
				Exit Function
			End If
			If .Free2 <> chkArray(4).Value Then '保険証チェック
				Exit Function
			End If
			If .Free3 <> chkArray(5).Value Then 'メットチェック
				Exit Function
			End If
			If .Free4 <> chkArray(6).Value Then '自由1チェック
				Exit Function
			End If
			If .Free5 <> chkArray(7).Value Then '自由2チェック
				Exit Function
			End If
			If .Jiyu1 <> imtxtArray(3).Text Then '自由設定項目1
				Exit Function
			End If
			If .Jiyu2 <> imtxtArray(4).Text Then '自由設定項目2
				Exit Function
			End If
			If .Memo <> imtxtArray(5).Text Then 'メモ
				Exit Function
			End If
		End With
		
		Return True
		
	End Function

	'--------------------------------------
	'概要
	'構造体に初期画面表示項目(文字)を格納
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'無し
	'履歴
	'       新規作成    2001/10/21
	'--------------------------------------
	Private Sub Sub_Txt_Kakunou()
		
		On Error Resume Next
		Err.Clear()
		
		'テキスト項目(≠数値項目)保存構造体-----------------------------------------------
		With udtStrTxt
			.CstName = Trim(txtArray(0).Text) 'お客様名
            .SyoudanNB = immskArray(0).Text '商談番号
            .SDDate = Format6(imdatArray(0).Text, "yyyy/mm/dd") 'ご商談日/受付日/売上日
            .Yukou = imdatArray(1).Text
			.tantou = cboArrayD(0).Text '担当者名
			.SKB = cboArrayD(1).Text '商品区分
			.maker = cboArrayD(2).Text 'メーカー
			.Taipu = cboArrayC(4).Text 'タイプ
			.YearTP = cboArrayC(6).Text '年式
			.Kisyu = cboArrayC(3).Text '機種
			.Color = cboArrayC(5).Text 'カラー
            .Haiki = imnumArray1(0).Text '排気量
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
			.Touroku1 = cboArrayC(12).Text '登録番号左
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
			.Touroku2 = imtxtArray(6).Text '登録番号中
			.Touroku3 = imtxtArray(7).Text '登録番号右
            .SKKyori = imnumArray1(2).Text '走行距離
			.FrmNBH = imtxtArray(0).Text 'フレームヘッド
			.FrmNB = imtxtArray(1).Text 'フレームNO
			.SyuriKB = cboArrayD(8).Text '修理区分
			.sNaiyou = cboArrayC(9).Text '修理内容
            .SyoNendo = imdatArray(2).Text '初年度登録日
            .Suketukebi = imdatArray(3).Text '修理受付日
            .SKigen = imdatArray(4).Text '車検期限
            .NYotei = imdatArray(5).Text '納車予定日
            .NextTK = imdatArray(6).Text '次回点検日
			.Gchk = chkArray(0).Value '現金チェック
			.Kchk = chkArray(1).Value 'クレジットチェック
			.Schk = chkArray(2).Value 'その他チェック
			.Sonota = imtxtArray(2).Text 'その他
			.Company = cboArrayD(10).Text 'クレジット会社
			.Free1 = chkArray(3).Value '車検チェック
			.Free2 = chkArray(4).Value '保険証チェック
			.Free3 = chkArray(5).Value 'メットチェック
			.Free4 = chkArray(6).Value '自由1チェック
			.Free5 = chkArray(7).Value '自由2チェック
			.Jiyu1 = imtxtArray(3).Text '自由設定項目1
			.Jiyu2 = imtxtArray(4).Text '自由設定項目2
			.Memo = imtxtArray(5).Text 'メモ
		End With

	End Sub

	'--------------------------------------
	'概要
	'構造体をクリア
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'無し
	'履歴
	'       新規作成    2001/10/21
	'--------------------------------------
	Private Sub Sub_Txt_Clear()
		
		On Error Resume Next
		Err.Clear()
		
		'テキスト項目(≠数値項目)保存構造体-----------------------------------------------
		With udtStrTxt
			.CstName = "" 'お客様コード
			.SyoudanNB = "" '商談番号
			.SDDate = "" 'ご商談日/受付日/売上日
			.Yukou = ""
			.tantou = "" '担当者名
			.SKB = "" '商品区分
			.maker = "" 'メーカー
			.Taipu = "" 'タイプ
			.YearTP = "" '年式
			.Kisyu = "" '機種
			.Color = "" 'カラー
			.Haiki = "0" '排気量
			.Touroku1 = "" '登録番号左
			.Touroku2 = "" '登録番号中
			.Touroku3 = "" '登録番号右
			.SKKyori = "0" '走行距離
			.FrmNBH = "" 'フレームヘッド
			.FrmNB = "" 'フレームNO
			.SyuriKB = "" '修理区分
			.sNaiyou = "" '修理内容
			.SyoNendo = "" '初年度登録日
			.Suketukebi = "" '修理受付日
			.SKigen = "" '車検期限
			.NYotei = "" '納車予定日
			.NextTK = "" '次回点検日
			.Gchk = 0 '現金チェック
			.Kchk = 0 'クレジットチェック
			.Schk = 0 'その他チェック
			.Sonota = "0" 'その他
			.Company = "0" 'クレジット会社
			.Free1 = 0 '車検チェック
			.Free2 = 0 '保険証チェック
			.Free3 = 0 'メットチェック
			.Free4 = 0 '自由1チェック
			.Free5 = 0 '自由2チェック
			.Jiyu1 = "" '自由設定項目1
			.Jiyu2 = "" '自由設定項目2
			.Memo = "" 'メモ
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'メニューボタンクリック処理
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Index          , I , クリックされたメニューボタンコントロール配列のIndex
	'返り値
	'無し
	'履歴
	'       新規作成    2001/08/20
	'--------------------------------------
	Private Sub btnAplMenu_Click(ByRef Index As Short)
		
		Dim Ret As Short
		Dim PushBtn As Short 'ボタン押下番号
		
		Dim Para01 As String = ""
		Dim Para02 As String = ""
		Dim Para03 As String = ""
		Dim Para04 As String = ""
		Dim Para05 As String = ""
		Dim Para06 As String = ""
		Dim Para07 As String = ""
		Dim Para08 As String = ""
		Dim FileName As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'画面遷移先の変数初期化
		m_NextFrm_Id = vbNullString

		'################################################################################
		'#      遷移先画面ＩＤ取得
		'################################################################################
		Select Case Index
				
			Case 2
				'****************************
				'*      お客様情報
				'****************************
				m_NextFrm_Id = "KJ01"
				
			Case 3
				'****************************
				'*      クイック
				'****************************
				m_NextFrm_Id = "BY01"
				
			Case 4
				'****************************
				'*      売掛管理
				'****************************
				m_NextFrm_Id = "UK01"
				
			Case 5
				'****************************
				'*      登録書類発行
				'****************************
				m_NextFrm_Id = "TR01"
				
			Case 6
				'****************************
				'*      自賠責登録証発行
				'****************************
				m_NextFrm_Id = "JB01"
				
			Case 7
				'****************************
				'*      納車待ち管理
				'****************************
				m_NextFrm_Id = "NM01"
				
		End Select

		'################################################################################
		'#      保存確認
		'################################################################################
		Call chkSave(m_NextFrm_Id, PushBtn) '----- メッセージ表示
		If PushBtn = MsgBoxResult.Cancel Then '***** キャンセルボタン押下の場合
			Exit Sub '----- 処理終了
		End If

		'################################################################################
		'#      業務規制チェック
		'################################################################################
		Ret = ZZ00_com.com_chkAplExec(G_SysDb, G_WorkDb, VB.Left(m_NextFrm_Id, 2), Me.hWnd) '***** 業務規制チェック処理
		If Ret <> 0 Then '***** エラー時
			Call ZZ00_com.com_showMessage("K000E15", Me.hWnd, PushBtn) '----- メッセージ表示
			Exit Sub '----- 処理終了
		End If

		'業務毎に引継設定関数CALL
		Select Case m_NextFrm_Id
				
			Case "KJ01"
				'********************************************************************************
				'*      お客様情報設定画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, "", "", "", m_Bsncd)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "お客様情報遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

			Case "TR01"
				'********************************************************************************
				'*      登録書類発行画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, "", "", "", m_Bsncd)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "登録書類遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

			Case "JB01"
				'********************************************************************************
				'*      自賠責証明書発行画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, "", "", "", m_Bsncd)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "自賠責遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

			Case "BY01"
				'********************************************************************************
				'*      部品用品クイックサービス画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				
				Para01 = m_CstCD
                Para02 = imdatArray(0).Text & ControlChars.Tab & cboArrayD(0).SelectedIndex
                If cboArrayD(1).SelectedIndex = -1 Then
                    Para03 = ControlChars.Tab
                Else
                    Para03 = cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ControlChars.Tab
                End If
                If cboArrayD(2).SelectedIndex = -1 Then
                    Para03 &= ControlChars.Tab
                Else
                    Para03 = Para03 & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ControlChars.Tab
                End If
				Para03 = Para03 & cboArrayC(3).Text & ControlChars.Tab & cboArrayC(4).Text & ControlChars.Tab & cboArrayC(5).Text & ControlChars.Tab & cboArrayC(6).Text
                Para04 = imnumArray1(0).Text & ControlChars.Tab
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
                If cboArrayC(12).SelectedIndex = -1 Then
                    Para04 &= ControlChars.Tab
                Else
                    Para04 = Para04 & cboArrayC(12).Tag(cboArrayC(12).SelectedIndex) & ControlChars.Tab
                End If
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
                Para04 = Para04 & imtxtArray(6).Text & ControlChars.Tab & imtxtArray(7).Text & ControlChars.Tab & imnumArray1(2).Text & ControlChars.Tab & imtxtArray(0).Text & ControlChars.Tab & imtxtArray(1).Text
                If cboArrayD(8).SelectedIndex = -1 Then
                    Para05 = ControlChars.Tab
                Else
                    Para05 = cboArrayD(8).Tag(cboArrayD(8).SelectedIndex) & ControlChars.Tab
                End If
				'********<< 2002/01/23 EDIT-START NAGAI 故障対応（修理内容が引き継がれない） >>********
				Para05 = Para05 & cboArrayC(9).Text & ControlChars.Tab
				'********<< 2002/01/23 EDIT-E N D NAGAI 故障対応（修理内容が引き継がれない） >>********
                Para05 = Para05 & imdatArray(2).Text & ControlChars.Tab & imdatArray(4).Text & ControlChars.Tab & imdatArray(6).Text
				Para06 = imtxtArray(5).Text
				If VB.Right(App6.Path, 1) = "\" Then
					FileName = App6.Path & "temp\GridData.tmp"
				Else
					FileName = App6.Path & "\temp\GridData.tmp"
				End If
				If Len6(Dir6(FileName, FileAttribute.Normal + FileAttribute.Hidden + FileAttribute.ReadOnly + FileAttribute.System)) > 0 Then
					Kill(FileName)
				End If
				grdRprBsnD.SaveGrid(FileName, VSFlex7.SaveLoadSettings.flexFileData, False)
				Err.Clear()
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, Para01, Para02, Para03, Para04, Para05, Para06)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "部品用品クイック遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

			Case "UK01"
				'********************************************************************************
				'*      売掛管理画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, "", "", "", m_Bsncd)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "売掛管理遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

			Case "NM01"
				'********************************************************************************
				'*      納車待ち管理画面
				'********************************************************************************
				G_WorkDb.BeginTrans() '----- トランザクション開始
				'----- 引数を設定する
				Ret = ZZ00_com.com_SetARGVEx(G_WorkDb, gPrevFrmID, "SY01", m_NextFrm_Id, m_Rejist, gPrevFrmData, "", "", "", m_Bsncd)
				If Ret <> 0 Then
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnAplMenu_Click", m_NextFrm_Id, CStr(Err.Number), "納車待ち管理遷移エラー")
					G_WorkDb.RollbackTrans() '----- ロールバック
					Unload6(Me) '----- 画面のアンロード
				End If
				
				G_WorkDb.CommitTrans() '----- コミット

		End Select
		
		Unload6(Me) '----- 画面のアンロード
		
	End Sub

	'--------------------------------------
	'概要
	'保存確認関数
	'保存確認メッセージを出力し、ＯＫボタンクリック時は、登録処理を行う
	'キャンセルボタンクリック時は、処理を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'NextId          , I , 次画面ID
	'PushBtn         , O , 押下ボタン番号
	'返り値
	'履歴
	'           2001/08/21                  新規作成
	'--------------------------------------
	Public Sub chkSave(ByRef NextId As String, ByRef PushBtn As Short)
		
		Dim NextNm As String = "" '次画面名
		
		On Error Resume Next
		Err.Clear()
		
		'次画面名設定
		Select Case NextId
			Case "MN02" '***** メニューへ戻るボタン押下時
				NextNm = "メインメニュー"
			Case "KJ01" '***** メニューボタン押下時（お客様情報）
				NextNm = "お客様情報"
			Case "TR01" '***** メニューボタン押下時（登録書類発行）
				NextNm = "登録書類発行"
			Case "JB01" '***** メニューボタン押下時（自賠責保険証発行）
				NextNm = "自賠責保険証発行"
			Case "BY01" '***** メニューボタン押下時（部品用品クイックサービス）
				NextNm = "部品用品クイックサービス"
			Case "UK01" '***** メニューボタン押下時（売掛管理）
				NextNm = "売掛管理"
			Case "NM01" '***** メニューボタン押下時（納車待ち管理）
				NextNm = "納車待ち管理"
			Case "SY02" '***** 修理商談検索ボタン押下時
				NextNm = "修理商談検索"
		End Select
		
		'' '　10/22　修正追加　城田
		If (fnc_Text_Change() = False) Or (fnc_Num_Change() = False) Then
			
			Call ZZ00_com.com_showMessage("K000Q25", Me.hWnd, PushBtn, NextNm) '----- メッセージ表示（保存確認）
			
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'画面遷移時の引継データを受け取る関数
	'画面IDにより処理分岐
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'FrmID          , I , フォームID
	'RejistID
	'Cstcd          , I , お客様コード
	'FlmNoH         , I , フレームナンバーHEAD
	'FlmNo          , I , フレームナンバー
	'Gdscd          , I , 商品コード
	'BsnNo          , I , ご商談番号
	'RprBsnPtncd    , I , 商談パターンNo
	'返り値
	'履歴
	'           2001/08/21                  新規作成
	'           2001/10/03 高沢             故障対応【検索画面から遷移した際にフラグが初期化されない】
	'                                       修正個所　修理商談パターン呼出/修理商談検索画面
	'           2001/12/10                  業務間インターフェース変更に基づく改造
	'           2004/12/16                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Public Function SY01_SetParam(ByRef FrmID As String, Optional ByRef cstcd As String = vbNullString, Optional ByRef FrmNoH As String = vbNullString, Optional ByRef frmno As String = vbNullString, Optional ByRef Gdscd As String = vbNullString, Optional ByRef Bsncd As String = vbNullString, Optional ByRef RprBsnPtncd As String = vbNullString, Optional ByRef RejistID As Short = 0, Optional ByRef PaymngCd As String = vbNullString, Optional ByRef CalCd As String = vbNullString) As Short
		
		Dim Errmsg As String = "" '----- エラーメッセージ
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim intTkjm As Short '----- 月締め判定
		Dim RecSet As ADODB.RecordSet
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'########################################
		'#     初期処理
		'########################################
		SY01_SetParam = FAILURE '----- 戻り値設定
		
		m_LoadFlg = 1

		'****************************************
		'*     フレームナンバーが引き継がれた場合
		'****************************************
		If (FrmNoH <> "") And (frmno <> "") Then
			'車両情報を設定
			If setSharyouInfo(FrmNoH, frmno, Errmsg) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
		End If
		
		'****************************************
		'*     入金管理番号が引き継がれた場合
		'****************************************
		If PaymngCd <> "" Then
			If getPayMng(G_SysDb, RecSet, PaymngCd) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			If RecSet.EOF = False Then
				cstcd = RecSet.Fields("cst_cd").Value '----- お客様コードをモジュール変数に設定
			End If
			
			RecSet.Close()
			RecSet = Nothing
		End If
		
		'****************************************
		'*     自賠責発行番号が引き継がれた場合
		'****************************************
		If CalCd <> "" Then
			If getCalPub(G_SysDb, RecSet, CalCd) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			If RecSet.EOF = False Then
				cstcd = RecSet.Fields("cst_cd").Value '----- お客様コードをモジュール変数に設定
			End If
			
			RecSet.Close()
			RecSet = Nothing
		End If
		
		'****************************************
		'*     お客様コードが引き継がれた場合
		'****************************************
		If (cstcd <> "") And (Len6(cstcd) = 11) Then
			m_CstCD = cstcd '----- お客様コードをモジュール変数に設定
			
			'お客様情報を設定
			If SetCstInfo(cstcd, Errmsg) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
		End If

		'****************************************
		'*     商品コードが引き継がれた場合
		'****************************************
		If Gdscd <> "" Then
			'商品情報を設定
			If setGdsInfo(Gdscd) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
		End If

		'****************************************
		'*     パターン番号が引き継がれた場合
		'****************************************
		If RprBsnPtncd <> "" Then
			'引継パラメータ取得
			m_Ptncd = RprBsnPtncd
			
			'グリッド設定
			If setTDBG(OldBsnP) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			'商談パターンを設定
			If setBsnPtn(RprBsnPtncd) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
		End If

		'****************************************
		'*     商談番号が引き継がれた場合
		'****************************************
		If Bsncd <> "" Then
			'引継パラメータ取得
			m_Bsncd = Bsncd
			
			'新規登録ボタン表示
			btnClear.Visible = False
			btnNewRgs.Visible = True
			
			'画面クリア
			If clrDisp(0) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
			
			Me.Caption = FORM_DEF_TITLE '----- フォームタイトル設定
			
			'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

			'グリッド設定
			If setTDBG(OldBsn) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			'修理商談表示
			If setRprBsn(Bsncd, Errmsg) = FAILURE Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			'前画面ステータスがなければ、全画面を見積とする。
			If m_intSts = 0 Then
				m_intSts = mCnsMitumori
			End If
			
			'月締め判定
			If chkBsn(G_SysDb, m_Bsncd, intTkjm) = FAILURE Then '***** エラー時
				Call Sub_Status_Chenge(mCnsYokusi, m_intSts) '----- 画面の抑止
				Exit Function '----- 処理終了
			End If
			
			Select Case intTkjm
				Case 1 '月締め                                               '***** 月締めされている場合
					Call Sub_Status_Chenge(mCnsTukijime, m_intSts) '----- 画面の抑止
					
				Case 0 '正常
					'遷移先商談ステータスの判定
					Select Case m_BsnStatus
						Case 20
							If m_Rejist <> 2 Then
								Call Sub_Status_Chenge(mCnsMitumori, m_intSts)
							End If
						Case 21
							Call Sub_Status_Chenge(mCnsUketuke, m_intSts)
						Case 22
							Call Sub_Status_Chenge(mCnsUriage, m_intSts)
					End Select
			End Select
			
			Call Sub_Txt_Clear() '----- 構造体（項目）クリア
			Call Sub_Num_Clear() '----- 構造体（数値）クリア
			
			Call Sub_Num_Kakunou() '----- 構造体（項目）セット
			Call Sub_Txt_Kakunou() '----- 構造体（数値）セット
			
			'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
			Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
			Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
			'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
			
			'********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
			'********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********
			
		End If
		
		'未レジスト状態であれば、Step1機能のみに設定。
		If RejistID = 1 Then '***** レジスト済の場合
			m_Rejist = 1 '----- レジストフラグを退避（レジスト済）
			
		ElseIf RejistID = 2 Then '***** レジスト未の場合
			m_Rejist = 2 '----- レジストフラグを退避（レジスト未）
			Call Sub_Status_Chenge(mCnsRejisuto, m_intSts) '----- 画面の設定　　　　　（レジスト未）
		End If
		
		'フォームロードフラグを未にする
		m_LoadFlg = 0
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'画面遷移時の引継データによりお客様基本TBL・お客様個人TBL
	'を検索し、画面に表示する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Cstcd          , I , お客様コード
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'--------------------------------------
	Private Function SetCstInfo(ByRef cstcd As String, ByRef Errmsg As String) As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		SetCstInfo = FAILURE
		
		If getCstInfo(G_SysDb, Recordset, cstcd) = FAILURE Then
			Exit Function
		End If
		
		With Recordset
			If .RecordCount = 0 Then
				m_CstCD = ""
				Errmsg = "K000E23"
			Else
				'お客様名フリガナ
				If IsNull6(.Fields("cst_fstname2").Value) = True Then '姓がNULLの場合
					m_CstKn = NullChang(.Fields("cst_lstname2").Value)
				ElseIf IsNull6(.Fields("cst_lstname2").Value) = True Then '名がNULLの場合
					m_CstKn = NullChang(.Fields("cst_fstname2").Value)
				Else '両方NULLでない場合
					m_CstKn = NullChang(.Fields("cst_fstname2").Value) & " " & NullChang(.Fields("cst_lstname2").Value) 'お客様名フリガナ
				End If
				m_CstFstNM = NullChang(.Fields("cst_fstname1").Value) 'お客様名（姓）
				m_CstLstNM = NullChang(.Fields("cst_lstname1").Value) 'お客様名（名）
				'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_S /////
				m_CstFstKn = NullChang(.Fields("cst_fstname2").Value) 'お客様名フリガナ（姓）
				m_CstLstKn = NullChang(.Fields("cst_lstname2").Value) 'お客様名フリガナ（名）
				'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_E /////
				
				'お客様名
				If IsNull6(.Fields("cst_fstname1").Value) = True Then '姓がNULLの場合
					txtArray(0).Text = NullChang(.Fields("cst_lstname1").Value)
				ElseIf IsNull6(.Fields("cst_lstname1").Value) = True Then '名がNULLの場合
					txtArray(0).Text = NullChang(.Fields("cst_fstname1").Value)
				Else '両方NULLでない場合
					txtArray(0).Text = NullChang(.Fields("cst_fstname1").Value) & "　" & NullChang(.Fields("cst_lstname1").Value) 'お客様名
				End If
				impstPostNo.Value = NullChang(.Fields("cst_zip").Value) '郵便番号
				txtArray(1).Text = NullChang(.Fields("cst_addr1").Value) '住所１
				txtArray(2).Text = NullChang(.Fields("cst_addr2").Value) '住所２
				txtArray(3).Text = NullChang(.Fields("cst_addr3").Value) '住所３
				immskArray(1).Value = NullChang(.Fields("cst_tel").Value) '電話番号
				immskArray(2).Value = NullChang(.Fields("cst_mobile").Value) '携帯電話番号
				immskArray(3).Value = NullChang(.Fields("cst_cotel").Value) '勤務先電話番号
				txtArray(4).Text = NullChang(.Fields("cst_conm").Value) '会社名
				Call getCmbItem(cboArrayD(0), .Fields("pic_cd").Value) '担当者コンボ設定
				
			End If
		End With
		
		'レコードセットクローズ
		Call Rs_Close()
		
		Return SUCCESS
		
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
		
		If getSyarouInfo(G_SysDb, Recordset, FrmNoH, frmno) = FAILURE Then
			Exit Function
		End If
		
		With Recordset
			If .RecordCount <> 0 Then
				cboArrayC(3).Text = NullChang(.Fields("gds_model").Value) '----- 商品機種
				cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- 商品タイプ
				cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- 商品カラー
				cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 年式
				
                imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 排気量
				imtxtArray(6).Text = NullChang(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
				imtxtArray(7).Text = NullChang(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
				imdatArray(4).Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限
                imnumArray1(2).Text = NullChang(.Fields("gds_milarge").Value) '----- 走行距離
				imdatArray(2).Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
				imdatArray(6).Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日
				txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 社内機種
				txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 社内タイプ
				txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- HES名
				m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- エンジンナンバーHEAD
				m_Engno = NullChang(.Fields("gds_engno").Value) '----- エンジンナンバー
				Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value) '----- メーカーコンボ設定
				Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value) '----- 商品区分コンボ設定
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
				cboArrayC(12).Text = NullChang(.Fields("gds_rgtarea").Value) '----- 登録番号（地区)
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
			End If
		End With
		
		'レコードセットクローズ
		Call Rs_Close()
		
		imtxtArray(0).Text = FrmNoH '----- フレームナンバーHEAD
		imtxtArray(1).Text = frmno '----- フレームナンバー
		
		Return SUCCESS '----- 戻り値設定
		
	End Function

	'--------------------------------------
	'概要
	'画面遷移時の引継データにより商品TBLを検索し、画面に表示する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Gdscd          , I , 商品コード
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'--------------------------------------
	Private Function setGdsInfo(ByRef Gdscd As String) As Short
		
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setGdsInfo = FAILURE
		
		If getGdsInfo(G_SysDb, Recordset, Gdscd) = FAILURE Then
			Exit Function
		End If
		
		With Recordset
			If .RecordCount = 0 Then
				Call ZZ00_com.com_showMessage("K000E23", Me.hWnd, PushBtn)
			Else
				
				'********************<<↓↓故障修正開始　2002/01/29　三戸↓↓>>********************
				Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value) '----- 商品区分
				Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value) '----- メーカー
				'********************<<↑↑故障修正終了　2002/01/29　三戸↑↑>>********************
				
				cboArrayC(3).Text = NullChang(.Fields("gds_model").Value) '----- 商品機種
				cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- 商品タイプ
				cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- 商品カラー
				cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 年式
				
				imtxtArray(0).Text = NullChang(.Fields("gds_frmhed").Value) '----- フレームナンバーHEAD
                imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 排気量
				
				txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 社内機種
				txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 社内タイプ
				txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- HES名
				m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- エンジンナンバーHEAD
			End If
		End With
		
		'レコードセットクローズ
		Call Rs_Close()
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'画面遷移時の引継データにより修理商談パターンTBLを
	'検索し、画面に表示する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'RprBsnPtncd    , I , 商談パターンNo
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'           2004/12/14                  修正 SAGARA HITOS Ver4.00対応(調整項目5)
	'           2004/12/16                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示)
	'           2004/12/21                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function setBsnPtn(ByRef RprBsnPtncd As String) As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim SQL As String = "" 'SQL
		Dim Ret As Short '戻り値
		Dim i As Short 'カウンタ
		Dim smallsum As String = "" '小計
		Dim lCode As Integer
		Dim lCode2 As Integer
		Dim lCode3 As Integer
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setBsnPtn = FAILURE
		
		'修理商談パターン取得
		If getRprBsnPtn(G_SysDb, Recordset, RprBsnPtncd) = FAILURE Then
			Exit Function
		End If

		With Recordset
			If .RecordCount = 0 Then
				Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "商談パターンの表示")
				Exit Function
			Else
				cboArrayC(9).Text = NullChang(.Fields("rprest_usedcd").Value) '修理内容
				'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
				If glngUpdatePtn = True Then '車両情報上書き確認
					cboArrayC(3).Text = NullChang(.Fields("gds_model").Value) '商品機種
					cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '商品タイプ
					cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '商品カラー
					cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '年式
					txtSyanai(0).Text = NullChang(.Fields("rprest_hm_model").Value) '社内機種
					txtSyanai(1).Text = NullChang(.Fields("rprest_hm_type").Value) '社内タイプ
					txtSyanai(2).Text = NullChang(.Fields("rprest_hm_hes").Value) 'HES名
                    imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '排気量
				End If
				'********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********

				'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
				''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********
				
                imnumArray2(0).Value = NumChang(.Fields("bill_amt").Value) '請求額
                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                'imnumArray2(1).Value = NumChang(.Fields("tax_amt").Value) + NumChang(.Fields("tax_tax_amt").Value) '課税対象合計(税込)(下段計算部)
                imnumArray2(1).Value = NullChang(.Fields("tax_amt").Value)
                '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******

				imnumArray2(11).Value = NumChang(.Fields("tax_amt").Value) '課税対象合計(税抜)
				imnumArray2(37).Value = NumChang(.Fields("tax_amt").Value) + NumChang(.Fields("tax_tax_amt").Value) '課税対象合計(税込)
				
				imnumArray2(2).Value = NumChang(.Fields("notx_amt").Value) '非課税対象合計(下段計算部)
				imnumArray2(14).Value = NumChang(.Fields("notx_amt").Value) '非課税対象合計
				imnumArray2(3).Value = NumChang(.Fields("gds_tax").Value) '消費税
				
				imnumArray2(4).Value = NumChang(.Fields("rpr_partsamt").Value) '部品代(税抜)
				imnumArray2(29).Value = NumChang(.Fields("rpr_partsamt").Value) + NumChang(.Fields("tax_rpr_partsamt").Value) '部品代(税込)
				
				imnumArray2(5).Value = NumChang(.Fields("rpr_itemamt").Value) '用品代(税抜)
				imnumArray2(30).Value = NumChang(.Fields("rpr_itemamt").Value) + NumChang(.Fields("tax_rpr_itemamt").Value) '用品代(税込)
				
				imnumArray2(6).Value = NumChang(.Fields("rpr_oilamt").Value) '油脂代(税抜)
				imnumArray2(31).Value = NumChang(.Fields("rpr_oilamt").Value) + NumChang(.Fields("tax_rpr_oilamt").Value) '油脂代(税込)
				
				imnumArray2(7).Value = NumChang(.Fields("rpr_lchargeamt").Value) '工賃計(税抜)
				imnumArray2(32).Value = NumChang(.Fields("rpr_lchargeamt").Value) + NumChang(.Fields("tax_rpr_lchargeamt").Value) '工賃計(税込)
				
				imnumArray2(8).Value = NumChang(.Fields("parts_tax").Value) '部用合計（課税）(税抜)
				imnumArray2(33).Value = NumChang(.Fields("parts_tax").Value) + NumChang(.Fields("tax_parts_tax").Value) '部用合計（課税）(税込)
				
				imnumArray2(9).Value = NumChang(.Fields("gds_expstx_tax").Value) '登録諸費用（課税）(税抜)
				imnumArray2(34).Value = NumChang(.Fields("gds_expstx_tax").Value) + NumChang(.Fields("tax_gds_expstx_tax").Value) '登録諸費用（課税）(税込)

                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                '画面下部の調整額は税抜表記にする
                imnumArray2(10).Value = NumChang(.Fields("gds_dsct_tax").Value) + NumChang(.Fields("tax_gds_dsct_tax").Value) '調整額(税込)(下段計算部)
                'imnumArray2(10).Value = NumChang(.Fields("gds_dsct_tax").Value) '調整額(税抜)(下段計算部)
                imnumArray2(35).Value = NumChang(.Fields("gds_dsct_tax").Value) '調整額(税抜)
                'imnumArray2(36).Value = Tax_Change(0, NumChang(.Fields("gds_dsct_tax").Value))
                imnumArray2(36).Value = NumChang(.Fields("gds_dsct_tax").Value) + NumChang(.Fields("tax_gds_dsct_tax").Value) '調整額(税込)

                '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
				
				imnumArray2(12).Value = NumChang(.Fields("parts_notx").Value) '部用合計（非課税）
				imnumArray2(13).Value = NumChang(.Fields("gds_expstx_notx").Value) '登録諸費用（非課税）
				
				chkArray(0).Value = NumChang(.Fields("rpr_moptype_cash").Value) '現金区分コード
				imnumArray2(15).Value = NumChang(.Fields("rpr_mopamt_cash").Value) '現金金額
				chkArray(1).Value = NumChang(.Fields("rpr_moptype_crdt").Value) 'クレジット区分コード
				imnumArray2(16).Value = NumChang(.Fields("rpr_mopamt_crdt").Value) 'クレジット金額
				chkArray(2).Value = NumChang(.Fields("rpr_moptype_oth").Value) 'その他区分コード
				imtxtArray(2).Text = NullChang(.Fields("rpr_mopcont_oth").Value) 'その他内容
				imnumArray2(17).Value = NumChang(.Fields("rpr_mopamt_oth").Value) 'その他金額
				imnumArray2(18).Value = NumChang(.Fields("cddt_rate").Value) 'クレジット利率
				imnumArray2(19).Value = NumChang(.Fields("rpr_payfee").Value) '分割手数料
				imnumArray2(20).Value = NumChang(.Fields("rpr_payfst_amt").Value) '初回金額
				imnumArray2(21).Value = NumChang(.Fields("rpr_payrst_amt").Value) '２回以降金額
				imnumArray2(22).Value = NumChang(.Fields("rpr_paycnt_rst").Value) '２回以降回数
				imnumArray2(23).Value = NumChang(.Fields("rpr_paybns").Value) 'ボーナス金額
				imnumArray2(24).Value = NumChang(.Fields("rpr_paycnt_bns").Value) 'ボーナス回数
				imtxtArray(5).Text = NullChang(.Fields("rprbsnest_memo").Value) 'メモ
				
				imnumArray2(25).Value = NumChang(.Fields("bill_amt").Value) '下段：請求額
				imnumArray2(26).Value = NumChang(.Fields("tax_amt").Value) + NumChang(.Fields("tax_tax_amt").Value) '下段：課税対象合計
				imnumArray2(27).Value = NumChang(.Fields("notx_amt").Value) '下段：非課税対象合計
                imnumArray2(28).Value = NumChang(.Fields("gds_tax").Value) '下段：消費税
                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                imnumArray2(38).Value = NullChang(.Fields("gds_tax").Value) '----- 37 下段：消費税
                '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
				
				'消費税額(非表示項目)を保存
				m_curTaxTaxAmt = NumChang(.Fields("tax_tax_amt").Value) '----- 課税対象合計
				m_curTaxParts = NumChang(.Fields("tax_rpr_partsamt").Value) '----- 部品代
				m_curTaxItem = NumChang(.Fields("tax_rpr_itemamt").Value) '----- 用品代
				m_curTaxOil = NumChang(.Fields("tax_rpr_oilamt").Value) '----- 油脂代
				m_curTaxLcharge = NumChang(.Fields("tax_rpr_lchargeamt").Value) '----- 工賃計
				m_curTaxPartsItem = NumChang(.Fields("tax_parts_tax").Value) '----- 部用品合計
				m_curTaxGdsExpstx = NumChang(.Fields("tax_gds_expstx_tax").Value) '----- 登録諸費用
				m_curTaxRprDsct = NumChang(.Fields("tax_gds_dsct_tax").Value) '----- 調整額

				'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'修理区分コンボボックス作成
				If IsNull6(.Fields("rprest_typecd").Value) = False Then
					If getRprTyp(1, ByVal6(.Fields("rprest_typecd").Value)) = FAILURE Then
						Exit Function
					End If
					Call getCmbItem(cboArrayD(8), .Fields("rprest_typecd").Value)
					'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
				Else
					Call getCmbItem(cboArrayD(8), NullChang(.Fields("rprest_typecd").Value))
					'********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
				End If
				
				'商品区分コンボボックス作成
				If IsNull6(.Fields("gds_typecd").Value) = False Then
					'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
					If glngUpdatePtn = True Then '車両情報上書き確認
						If getGdsType(1, ByVal6(.Fields("gds_typecd").Value)) = FAILURE Then
							Exit Function
						End If
						Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value)
					End If
				Else
					If glngUpdatePtn = True Then '車両情報上書き確認
						Call getCmbItem(cboArrayD(1), NullChang(.Fields("gds_typecd").Value))
					End If
					'********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
				End If
				
				'メーカー名コンボボックス作成
				If IsNull6(.Fields("maker_cd").Value) = False Then
					'********<< 2004/12/14 SAGARA EDIT-START Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
					If glngUpdatePtn = True Then '車両情報上書き確認
						If getMakerNM(1, ByVal6(.Fields("maker_cd").Value)) = FAILURE Then
							Exit Function
						End If
						Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value)
					End If
				Else
					If glngUpdatePtn = True Then '車両情報上書き確認
						Call getCmbItem(cboArrayD(2), NullChang(.Fields("maker_cd").Value))
					End If
					'********<< 2004/12/14 SAGARA EDIT-END   Ver4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
				End If
				
				'************************************************************
				'*      クレジット会社名コンボ作成
				'************************************************************
				
				'クレジット会社に何か入っていて、お支払方法（クレジット）にチェックがついていたらクレジット会社のコンボ作成
				If IsNull6(.Fields("rpr_paycrdt_cocd").Value) = False Then
					If getCrdtCo(1, ByVal6(.Fields("rpr_paycrdt_cocd").Value)) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtCo", CStr(Err.Number), "クレジット会社名コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
					
					'支払方法（クレジット）にチェックがついていれば利率区分を活性化
					If chkArray(1).Value = 1 Then
						'利率区分活性化
						cboArrayD(3).Enabled = True
                        cboArrayD(3).FlatStyle = FlatStyle.Standard
						cboArrayD(3).TabStop = True
					Else
						'利率区分抑止
						cboArrayD(3).Enabled = False
                        cboArrayD(3).FlatStyle = FlatStyle.Flat
						cboArrayD(3).TabStop = False
					End If
				Else
					'利率区分抑止
					cboArrayD(3).Enabled = False
                    cboArrayD(3).FlatStyle = FlatStyle.Flat
					cboArrayD(3).TabStop = False
				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = "EVENT_STOP" '***** イベント抑止
				Call getCmbItem(cboArrayD(10), ByVal6(.Fields("rpr_paycrdt_cocd").Value)) '----- 65 クレジット会社コード
                ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = vbNullString '***** イベント抑止解除

				'************************************************************
				'*      クレジット利率区分コンボ作成
				'************************************************************
				If IsNull6(.Fields("rpr_paycrdt_cocd").Value) = False Then
					lCode = .Fields("rpr_paycrdt_cocd").Value '----- クレジット会社コード
					If IsNull6(.Fields("crdt_typecd").Value) = False Then '----- クレジット利率区分コード
						lCode2 = .Fields("crdt_typecd").Value
					Else
						lCode2 = -1
					End If
					If getCrdtRiritsu(lCode, lCode2) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtRiritsu", CStr(Err.Number), "クレジット会社名コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
					
					'支払方法（クレジット）にチェックがついていれば支払回数を活性化
					If chkArray(1).Value = 1 Then
						'支払回数活性化
						cboArrayD(11).Enabled = True
                        cboArrayD(11).FlatStyle = FlatStyle.Standard
						cboArrayD(11).TabStop = True
					Else
						'支払回数抑止
						cboArrayD(11).Enabled = False
                        cboArrayD(11).FlatStyle = FlatStyle.Flat
						cboArrayD(11).TabStop = False
					End If
				Else
					'支払回数抑止
					cboArrayD(11).Enabled = False
                    cboArrayD(11).FlatStyle = FlatStyle.Flat
					cboArrayD(11).TabStop = False
				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = "EVENT_STOP" '***** イベント抑止
				Call getCmbItem(cboArrayD(3), ByVal6(.Fields("crdt_typecd").Value)) '----- 利率区分
                ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = vbNullString '***** イベント抑止解除
				
				'************************************************************
				'*      クレジット支払回数コンボ作成
				'************************************************************
				
				If IsNull6(.Fields("crdt_typecd").Value) = False Then
					lCode = .Fields("rpr_paycrdt_cocd").Value
					lCode2 = .Fields("crdt_typecd").Value
					If IsNull6(.Fields("rpr_paycnt").Value) = False Then
						lCode3 = .Fields("rpr_paycnt").Value
					Else
						lCode3 = -1
					End If
					If getCrdTurn(lCode, lCode2, lCode3) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdTurn", CStr(Err.Number), "クレジット支払回数コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
					
					If chkArray(1).Value = 1 Then
						imnumArray2(23).Enabled = True
                        imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
						
						imnumArray2(24).Enabled = True
                        imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
					Else
						imnumArray2(23).Enabled = False
                        imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
						
						imnumArray2(24).Enabled = False
                        imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
					End If

				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = "EVENT_STOP"
				Call setCmbText(cboArrayD(11), NullChang(.Fields("rpr_paycnt").Value)) '----- 支払回数
                ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = vbNullString
				
				'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
				
				Me.Caption = FORM_DEF_TITLE & "　～" & NullChang(.Fields("rprptn_nm").Value) & "～" '----- フォームタイトル
				
				'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

			End If
		End With
		
        '明細取得
        '2021/09/24 START
        SQL = "SELECT * FROM DTB_RPRPTNDTL WHERE rprptn_no=" & RprBsnPtncd & " ORDER BY dsp_num"
        'SQL = "SELECT * FROM DTB_RPRPTNDTL WHERE rprptn_no=" & RprBsnPtncd
        '2021/09/24 END
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SQL, vbNullString, Recordset)
		Select Case Ret
			Case 2 'ロックエラー
				Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "fnc_Ss_Torikesi")
				Recordset.Close()
				Recordset = Nothing
				Exit Function
			Case 3 'その他エラー
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "fnc_Ss_Torikesi", CStr(Ret), "更新レコードセット作成エラー")
				Call Sub_Yokusi_Change(False)
				Recordset.Close()
				Recordset = Nothing
				Call Sub_Yokusi_Change(False)
				Exit Function
		End Select
		
        With grdRprBsnD
            .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
            .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
            For i = 0 To Recordset.RecordCount - 1
                .TextMatrix(i + 1, cSEIBI_NAIYOU) = NullChang(Recordset.Fields("parts_wrknm").Value)
                .TextMatrix(i + 1, cBUHIN_NO) = NullChang(Recordset.Fields("parts_no").Value)
                .TextMatrix(i + 1, cBUNRUI) = NullChang(Recordset.Fields("group_cd").Value)
                .TextMatrix(i + 1, cSAGYOU) = NullChang(Recordset.Fields("wrktype_cd").Value)

                '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********

                '単価(税込)
                If IsNull6(Recordset.Fields("prc").Value) = True Or IsNull6(Recordset.Fields("tax_prc").Value) = True Then
                    .TextMatrix(i + 1, cTANKA) = vbNullString
                Else
                    .TextMatrix(i + 1, cTANKA) = NumChang(Recordset.Fields("prc").Value) + NumChang(Recordset.Fields("tax_prc").Value)
                End If
                .TextMatrix(i + 1, cTANKA_ZEINUKI) = NullChang(Recordset.Fields("prc").Value) '単価(税抜)

                .TextMatrix(i + 1, cCOUNT) = NullChang(Recordset.Fields("cnt").Value) '数量
                .TextMatrix(i + 1, cKOUSU) = NullChang(Recordset.Fields("hour").Value) '工数

                '工賃(税込)
                If IsNull6(Recordset.Fields("rpr_lcharge").Value) = True Or IsNull6(Recordset.Fields("tax_rpr_lcharge").Value) = True Then
                    .TextMatrix(i + 1, cKOUTIN) = vbNullString
                Else
                    .TextMatrix(i + 1, cKOUTIN) = NumChang(Recordset.Fields("rpr_lcharge").Value) + NumChang(Recordset.Fields("tax_rpr_lcharge").Value)
                End If
                .TextMatrix(i + 1, cKOUTIN_ZEINUKI) = NullChang(Recordset.Fields("rpr_lcharge").Value) '工賃(税抜)

                .TextMatrix(i + 1, cTAX_TANKA) = NullChang(Recordset.Fields("tax_prc").Value) '消費税額(単価)
                .TextMatrix(i + 1, cTAX_KOUTIN) = NullChang(Recordset.Fields("tax_rpr_lcharge").Value) '消費税額(工賃)

                '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

				.Row = i + 1
				.Col = cKAZEI
                '***************<<↓↓　故障修正開始　2001/12/01　三戸　↓↓>>***************
                If NullChang(Recordset.Fields("tax_typecd").Value) = -1 Then
					.CellChecked = VSFlex7.CellCheckedSettings.flexChecked
                Else
					.CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
                End If
                '***************<<↑↑　故障修正終了　2001/12/01　三戸　↑↑>>***************

                Call CalcSmallSum(ByVal6(.TextMatrix(i + 1, cTANKA)), ByVal6(.TextMatrix(i + 1, cCOUNT)), ByVal6(.TextMatrix(i + 1, cKOUSU)), ByVal6(.TextMatrix(i + 1, cKOUTIN)), smallsum)
                .TextMatrix(i + 1, cSMALL_SUM) = smallsum
                Recordset.MoveNext()
            Next

            '***************<<↓↓故障修正開始　2002/02/01　三戸↓↓>>***************
            '**************************
            '非課税チェックに初期値０投入
            '**************************
            For i = 1 To .Rows - 1
                If .TextMatrix(i, cKAZEI) <> -1 Then
                    .TextMatrix(i, cKAZEI) = 0
                End If
            Next
            '***************<<↑↑故障修正終了　2002/02/01　三戸↑↑>>***************

            'modified yukuta start
            '.Redraw = VSFlex7.RedrawSettings.flexRDDirect
            'modified yukuta end

        End With
		
        'modified yukuta start
        '先頭行へ移動
        grdRprBsnD.Row = 1
        grdRprBsnD.Col = 0
        'modified yukuta end

        Recordset = Nothing
		
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'画面遷移時の引継データにより修理商談TBLを
	'検索し、画面に表示する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Bsncd          , I , 商談番号
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'           2004/12/21                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Public Function setRprBsn(ByRef Bsncd As String, ByRef Errmsg As String) As Short
		
		Dim SQLWhere As String = "" 'WHERE文
		Dim chkflg As Short 'データ有無チェック
		Dim SQL As String = "" 'SQL
		Dim rs As ADODB.RecordSet 'レコードセット
		Dim i As Short 'カウンタ
		Dim Ret As Short '戻り値
		Dim PushBtn As Short '押下ボタン
		Dim smallsum As String = "" '小計
		Dim lCode As Integer
		Dim lCode2 As Integer
		Dim lCode3 As Integer

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setRprBsn = FAILURE
		
		'修理商談取得
		If getRprBsn(G_SysDb, Recordset, Bsncd) = FAILURE Then
			Exit Function
		End If
		
		With Recordset
			
			If .RecordCount = 0 Then
				'**************************
				'*     対象データ無し     *
				'**************************
				'Errmsg = "K000E23"
				Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "商談の表示") '----- メッセージ出力（エラー）
				Exit Function '----- 処理終了

			Else
				'**************************
				'*     対象データ有り     *
				'**************************
				immskArray(0).Value = Bsncd '----- 01 ご商談番号
				m_BsnStatus = NullChang(.Fields("bsn_statcd").Value) '----- 03 商談ステータスコード
				
				'********************<<↓↓故障修正開始　2001/12/19　三戸　↓↓>>********************
				Select Case m_BsnStatus
						
						'ステータスが見積
					Case "20"
                        imdatArray(0).Text = Format6(.Fields("rpr_estdate").Value, "YYYY/MM/DD") '----- 見積年月日
						
						'ステータスが受付
					Case "21"
                        imdatArray(0).Text = Format6(.Fields("rpr_sbcdate").Value, "YYYY/MM/DD") '----- 受付年月日
						
						'ステータスが売上
					Case "22"
                        imdatArray(0).Text = Format6(.Fields("rpr_selldate").Value, "YYYY/MM/DD") '----- 売上年月日
						
				End Select
				'********************<<↑↑故障修正終了　2001/12/19　三戸　↑↑>>********************
				
                imdatArray(1).Text = Format6(.Fields("rpr_estlmt").Value, "YYYY/MM/DD") '----- 05 有効期限
				
				'お客様情報の設定
				m_CstCD = NullChang(.Fields("cst_cd").Value) '----- 10 お客様コード
				If m_CstCD <> "" Then
					If SetCstInfo(m_CstCD, Errmsg) = FAILURE Then '***** エラー時
						Exit Function '----- 処理終了
					End If
				End If
				
				'担当者
				If NullChang(.Fields("pic_cd").Value) <> "" Then '***** 担当者がある場合
					If getPicNM(1, ByVal6(.Fields("pic_cd").Value)) = FAILURE Then '***** 担当者コンボボックス作成
						Exit Function
					End If
				End If
				Call getCmbItem(cboArrayD(0), ByVal6(.Fields("pic_cd").Value)) '----- 09 担当者
				
				'修理区分
				If NullChang(.Fields("rpr_typecd").Value) <> "" Then '***** 修理区分がある場合
					If getRprTyp(1, ByVal6(.Fields("rpr_typecd").Value)) = FAILURE Then	'***** 修理区分コンボボックス作成
						Exit Function
					End If
				End If
				Call getCmbItem(cboArrayD(8), ByVal6(.Fields("rpr_typecd").Value)) '----- 11 修理区分
				
				'修理内容
				cboArrayC(9).Text = NullChang(.Fields("rpr_usedcd").Value) '----- 12 修理内容
				
				'商品区分コンボ
				If NullChang(.Fields("gds_grpcd").Value) <> "" Then
					If getGdsType(1, ByVal6(.Fields("gds_grpcd").Value)) = FAILURE Then
						Exit Function
					End If
				End If
				Call getCmbItem(cboArrayD(1), ByVal6(.Fields("gds_grpcd").Value))
				
				'メーカー
				If NullChang(.Fields("make_cd").Value) <> "" Then '***** メーカーがある場合
					If getMakerNM(1, ByVal6(.Fields("make_cd").Value)) = FAILURE Then '***** メーカー名コンボボックス作成
						Exit Function
					End If
				End If
				Call getCmbItem(cboArrayD(2), ByVal6(.Fields("make_cd").Value))
				
				cboArrayC(3).Text = NullChang(.Fields("gds_model").Value) '----- 14 商品機種
				cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- 15 商品タイプ
				cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- 16 商品カラー
				cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 17 年式
				txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 18 社内機種
				txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 19 社内タイプ
				txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- 20 HES名
                imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 21 排気量
				
				If NullChang(.Fields("gds_rgtarea").Value) <> "" Then '***** 登録番号（地区）がある場合
					If getRgtArea(1, ByVal6(.Fields("gds_rgtarea").Value)) = FAILURE Then '***** 登録番号（地区）コンボボックス作成
						Exit Function
					End If
					'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
					cboArrayC(12).Text = NullChang(.Fields("gds_rgtarea").Value)
					'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
				End If
				
				imtxtArray(6).Text = NullChang(.Fields("gds_rgtkana").Value) '----- 23 登録番号（かな）
				imtxtArray(7).Text = NullChang(.Fields("gds_rgtno").Value) '----- 24 登録番号(番号）
				imtxtArray(0).Text = NullChang(.Fields("gds_frmhed").Value) '----- 25 フレームナンバーＨＥＡＤ
				imtxtArray(1).Text = NullChang(.Fields("gds_frmno").Value) '----- 26 フレームナンバー
                imdatArray(2).Text = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 29 初年度登録年月日
                imnumArray1(2).Text = NullChang(.Fields("gds_mirage").Value) '----- 30 走行距離
                imdatArray(3).Text = Format6(.Fields("rpr_sbcdate").Value, "YYYY/MM/DD") '10/29　ツイカ
                imdatArray(5).Text = Format6(.Fields("dlvdate").Value, "YYYY/MM/DD") '----- 31 納車予定日
                imdatArray(4).Text = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 32 車検期限
                imdatArray(6).Text = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 33 次回点検年月日
				
				'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
				''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

				imnumArray2(0).Value = NullChang(.Fields("bill_amt").Value) '----- 34 請求額（下段計算部）
                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                'imnumArray2(1).Value = CDec(NullChang(.Fields("tax_amt").Value)) + CDec(NullChang(.Fields("tax_tax_amt").Value)) '----- 35 課税対象合計(税込)（下段計算部）
                imnumArray2(1).Value = NullChang(.Fields("tax_amt").Value)
                '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
				imnumArray2(11).Value = NullChang(.Fields("tax_amt").Value) '----- 35 課税対象合計(税抜)
				imnumArray2(37).Value = CDec(NullChang(.Fields("tax_amt").Value)) + CDec(NullChang(.Fields("tax_tax_amt").Value)) '----- 35 課税対象合計(税込)
				
				imnumArray2(2).Value = NullChang(.Fields("notx_amt").Value) '----- 36 非課税対象合計（下段計算部）
				imnumArray2(14).Value = NullChang(.Fields("notx_amt").Value) '----- 36 非課税対象合計
				imnumArray2(3).Value = NullChang(.Fields("tax").Value) '----- 37 消費税
				
				imnumArray2(4).Value = NullChang(.Fields("parts").Value) '----- 38 部品代(税抜)
				imnumArray2(29).Value = CDec(NullChang(.Fields("parts").Value)) + CDec(NullChang(.Fields("tax_parts").Value)) '----- 38 部品代(税込)
				
				imnumArray2(5).Value = NullChang(.Fields("item").Value) '----- 39 用品代(税抜)
				imnumArray2(30).Value = CDec(NullChang(.Fields("item").Value)) + CDec(NullChang(.Fields("tax_item").Value)) '----- 39 用品代(税込)
				
				imnumArray2(6).Value = NullChang(.Fields("oil").Value) '----- 40 油脂代(税抜)
				imnumArray2(31).Value = CDec(NullChang(.Fields("oil").Value)) + CDec(NullChang(.Fields("tax_oil").Value)) '----- 40 油脂代(税込)
				
				imnumArray2(7).Value = NullChang(.Fields("lcharge").Value) '----- 41 工賃計(税抜)
				imnumArray2(32).Value = CDec(NullChang(.Fields("lcharge").Value)) + CDec(NullChang(.Fields("tax_lcharge").Value)) '----- 41 工賃計(税込)
				
				imnumArray2(8).Value = NullChang(.Fields("parts_tax").Value) '----- 42 部用品合計（課税）(税抜)
				imnumArray2(33).Value = CDec(NullChang(.Fields("parts_tax").Value)) + CDec(NullChang(.Fields("tax_parts_tax").Value)) '----- 42 部用品合計（課税）(税込)
				
				imnumArray2(9).Value = NullChang(.Fields("gds_expstx_tax").Value) '----- 43 登録諸費用（課税）(税抜)
				imnumArray2(34).Value = CDec(NullChang(.Fields("gds_expstx_tax").Value)) + CDec(NullChang(.Fields("tax_gds_expstx_tax").Value)) '----- 43 登録諸費用（課税）(税込)

                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                '画面下部の調整額は税抜表記にする
                imnumArray2(10).Value = CDec(NullChang(.Fields("rpr_dsct").Value)) + CDec(NullChang(.Fields("tax_rpr_dsct").Value)) '----- 44 調整額（課税）(税込)（下段計算部）
                'imnumArray2(10).Value = CDec(NullChang(.Fields("rpr_dsct").Value))  '----- 44 調整額（課税）(税抜)（下段計算部）
				imnumArray2(35).Value = NullChang(.Fields("rpr_dsct").Value) '----- 44 調整額（課税）(税抜)
				imnumArray2(36).Value = CDec(NullChang(.Fields("rpr_dsct").Value)) + CDec(NullChang(.Fields("tax_rpr_dsct").Value)) '----- 44 調整額（課税）(税込)
                '******< 2023/08/21 WATANABE-START (インボイス対応) >******

				imnumArray2(12).Value = NullChang(.Fields("parts_notx").Value) '----- 45 部用品合計（非課税）
				imnumArray2(13).Value = NullChang(.Fields("gds_expstx_notx").Value) '----- 46 登録諸費用（非課税）

				imnumArray2(25).Value = NullChang(.Fields("bill_amt").Value) '----- 34 下段：請求額
				imnumArray2(26).Value = CDec(NullChang(.Fields("tax_amt").Value)) + CDec(NullChang(.Fields("tax_tax_amt").Value)) '----- 35 下段：課税対象合計
                imnumArray2(27).Value = NullChang(.Fields("notx_amt").Value) '----- 36 下段：非課税対象合計
                '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                imnumArray2(38).Value = NullChang(.Fields("tax").Value) '----- 37 下段：消費税
                '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
				'消費税額(非表示項目)を保存
				m_curTaxTaxAmt = NumChang(.Fields("tax_tax_amt").Value) '----- 課税対象合計
				m_curTaxParts = NumChang(.Fields("tax_parts").Value) '----- 部品代
				m_curTaxItem = NumChang(.Fields("tax_item").Value) '----- 用品代
				m_curTaxOil = NumChang(.Fields("tax_oil").Value) '----- 油脂代
				m_curTaxLcharge = NumChang(.Fields("tax_lcharge").Value) '----- 工賃計
				m_curTaxPartsItem = NumChang(.Fields("tax_parts_tax").Value) '----- 部用品合計
				m_curTaxGdsExpstx = NumChang(.Fields("tax_gds_expstx_tax").Value) '----- 登録諸費用
				m_curTaxRprDsct = NumChang(.Fields("tax_rpr_dsct").Value) '----- 調整額
				
				'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				If .Fields("taketype_mot").Value = 0 Then
					chkArray(3).Value = 0 '----- 47 お預り区分（車検証）
				Else
					chkArray(3).Value = 1 '----- 47 お預り区分（車検証）
				End If
				
				If .Fields("taketype_asr").Value = 0 Then
					chkArray(4).Value = 0 '----- 48 お預り区分（保険書）
				Else
					chkArray(4).Value = 1 '----- 48 お預り区分（保険書）
				End If
				
				If .Fields("taketype_met").Value = 0 Then
					chkArray(5).Value = 0 '----- 49 お預り区分（ヘルメット）
				Else
					chkArray(5).Value = 1 '----- 49 お預り区分（ヘルメット）
				End If
				
				If .Fields("taketype1").Value = 0 Then
					chkArray(6).Value = 0 '----- 50 お預り区分（自由設定１）
				Else
					chkArray(6).Value = 1 '----- 50 お預り区分（自由設定１）
				End If
				
				imtxtArray(3).Text = NullChang(.Fields("takecause1").Value) '----- 51 お預り内容（自由設定１）
				
				If .Fields("taketype2").Value = 0 Then
					chkArray(7).Value = 0 '----- 52 お預り区分（自由設定２）
				Else
					chkArray(7).Value = 1 '----- 52 お預り区分（自由設定２）
				End If
				
				imtxtArray(4).Text = NullChang(.Fields("takecause2").Value) '----- 53 お預り内容（自由設定２）
				
				If .Fields("rpr_moptype_cash").Value = 0 Then
					chkArray(0).Value = 0 '----- 58 支払方法区分（現金）
				Else
					chkArray(0).Value = 1 '----- 58 支払方法区分（現金）
				End If
				
				imnumArray2(15).Value = NullChang(.Fields("rpr_mopamt_cash").Value) '----- 59 支払方法金額（現金）
				
				If .Fields("rpr_moptype_crdt").Value = 0 Then
					chkArray(1).Value = 0 '----- 60 支払方法区分（クレジット）
				Else
					chkArray(1).Value = 1 '----- 60 支払方法区分（クレジット）
				End If
				
				imnumArray2(16).Value = NullChang(.Fields("rpr_mopamt_crdt").Value) '----- 61 支払方法金額（クレジット）
				
				If .Fields("rpr_moptype_oth").Value = 0 Then
					chkArray(2).Value = 0 '----- 62 支払方法区分（その他）
				Else
					chkArray(2).Value = 1 '----- 62 支払方法区分（その他）
				End If
				
				imtxtArray(2).Text = NullChang(.Fields("rpr_mopcont_oth").Value) '----- 63 支払方法内容（その他）
				imnumArray2(17).Value = NullChang(.Fields("rpr_mopamt_oth").Value) '----- 64 支払方法金額（その他）

				'************************************************************
				'*      クレジット会社名コンボ作成
				'************************************************************
				If IsNull6(.Fields("rpr_paycrdt_cocd").Value) = False Then
					If getCrdtCo(1, ByVal6(.Fields("rpr_paycrdt_cocd").Value)) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtCo", CStr(Err.Number), "クレジット会社名コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
					'利率区分活性化
					cboArrayD(3).Enabled = True
                    cboArrayD(3).FlatStyle = FlatStyle.Standard
					cboArrayD(3).TabStop = True
				Else
					'利率区分抑止
					cboArrayD(3).Enabled = False
                    cboArrayD(3).FlatStyle = FlatStyle.Flat
					cboArrayD(3).TabStop = False
				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = "EVENT_STOP" '***** イベント抑止
				Call getCmbItem(cboArrayD(10), ByVal6(.Fields("rpr_paycrdt_cocd").Value)) '----- 65 クレジット会社コード
                ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = vbNullString '***** イベント抑止解除

				'************************************************************
				'*      クレジット利率区分コンボ作成
				'************************************************************
				If IsNull6(.Fields("rpr_paycrdt_cocd").Value) = False Then
					lCode = .Fields("rpr_paycrdt_cocd").Value '----- クレジット会社コード
					If IsNull6(.Fields("crdt_typecd").Value) = False Then '----- クレジット利率区分コード
						lCode2 = .Fields("crdt_typecd").Value
					Else
						lCode2 = -1
					End If
					If getCrdtRiritsu(lCode, lCode2) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtRiritsu", CStr(Err.Number), "クレジット会社名コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
					'支払回数活性化
					cboArrayD(11).Enabled = True
                    cboArrayD(11).FlatStyle = FlatStyle.Standard
					cboArrayD(11).TabStop = True
				Else
					'支払回数抑止
					cboArrayD(11).Enabled = False
                    cboArrayD(11).FlatStyle = FlatStyle.Flat
					cboArrayD(11).TabStop = False
				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = "EVENT_STOP" '***** イベント抑止
				Call getCmbItem(cboArrayD(3), ByVal6(.Fields("crdt_typecd").Value)) '----- 65 利率区分
                ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = vbNullString '***** イベント抑止解除

				'************************************************************
				'*      クレジット支払回数コンボ作成
				'************************************************************
				If IsNull6(.Fields("crdt_typecd").Value) = False Then
					lCode = .Fields("rpr_paycrdt_cocd").Value
					lCode2 = .Fields("crdt_typecd").Value
					If IsNull6(.Fields("rpr_paycnt").Value) = False Then
						lCode3 = .Fields("rpr_paycnt").Value
					Else
						lCode3 = -1
					End If
					If getCrdTurn(lCode, lCode2, lCode3) = FAILURE Then '***** エラー時
						Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdTurn", CStr(Err.Number), "クレジット支払回数コンボ作成エラー") '----- メッセージ出力（エラー）
						Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
						Exit Function '----- 処理終了
					End If
				End If
				
                ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = "EVENT_STOP"
				Call setCmbText(cboArrayD(11), NullChang(.Fields("rpr_paycnt").Value)) '----- 65 支払回数
                ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = vbNullString
				
				imnumArray2(18).Value = NumChang(.Fields("cddt_rate").Value) '----- クレジット利率
				imnumArray2(19).Value = NumChang(.Fields("rpr_payfee").Value) '----- 67 分割手数料
				imnumArray2(20).Value = NumChang(.Fields("rpr_payfst_amt").Value) '----- 68 初回金額
				imnumArray2(21).Value = NumChang(.Fields("rpr_payrst_amt").Value) '----- 69 ２回以降金額
				imnumArray2(22).Value = NumChang(.Fields("rpr_paycnt_rst").Value) '----- 70 ２回以降回数
				imnumArray2(23).Value = NumChang(.Fields("rpr_paybns").Value) '----- 71 ボーナス金額
				imnumArray2(24).Value = NumChang(.Fields("rpr_paycnt_bns").Value) '----- 72 ボーナス回数
				imtxtArray(5).Text = NullChang(.Fields("gds_memo").Value) '----- 73 メモ
				
				m_curCyousei = NumChang(.Fields("bill_amt").Value) '----- 34 請求額
				m_UpdDate = Format6(.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") '----- 75 最終更新日時
				
				'登録時の履歴TBL更新判定のために保持
				m_FrmnoHed = NullChang(.Fields("gds_frmhed").Value) '----- 25 フレームナンバーＨＥＡＤ
				m_Frmno = NullChang(.Fields("gds_frmno").Value) '----- 26 フレームナンバー
				m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- 27 エンジンナンバーＨＥＡＤ
				m_Engno = NullChang(.Fields("gds_engno").Value) '----- 28 エンジンナンバー

			End If
			
		End With
		
		'明細取得
		'********************<<↓↓故障修正開始　2001/12/19　三戸↓↓>>********************
		'**************************
		'非課税チェックに初期値０投入
		'**************************
		For i = 1 To grdRprBsnD.Rows - 1
			If grdRprBsnD.TextMatrix(i, cKAZEI) <> -1 Then
				grdRprBsnD.TextMatrix(i, cKAZEI) = 0
			End If
		Next
		'********************<<↑↑故障修正終了　2001/12/19　三戸↑↑>>********************
		
		SQL = "SELECT * FROM DTB_RPRSTDDTL WHERE bsn_cd=" & ZZ00_com.com_convSQL(Bsncd) & ""
        Ret = getRprBsnD(G_SysDb, rs, Bsncd)
        If Ret <> SUCCESS Then Exit Function

        With grdRprBsnD
            .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
            .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
            For i = 0 To rs.RecordCount - 1
                .TextMatrix(i + 1, cSEIBI_NAIYOU) = rs.Fields("parts_wrknm").Value
                .TextMatrix(i + 1, cBUHIN_NO) = rs.Fields("parts_no").Value
                .TextMatrix(i + 1, cBUNRUI) = rs.Fields("group_cd").Value
                .TextMatrix(i + 1, cSAGYOU) = rs.Fields("wrktype_cd").Value

                '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********

                '単価(税込)
                If IsNull6(rs.Fields("prc").Value) = True Or IsNull6(rs.Fields("tax_prc").Value) = True Then
                    .TextMatrix(i + 1, cTANKA) = vbNullString
                Else
                    .TextMatrix(i + 1, cTANKA) = rs.Fields("prc").Value + rs.Fields("tax_prc").Value
                End If

                .TextMatrix(i + 1, cTANKA_ZEINUKI) = rs.Fields("prc").Value '単価(税抜)
                .TextMatrix(i + 1, cCOUNT) = rs.Fields("cnt").Value '数量
                .TextMatrix(i + 1, cKOUSU) = rs.Fields("hour").Value '工数

                '工賃(税込)
                If IsNull6(rs.Fields("lcharge").Value) = True Or IsNull6(rs.Fields("tax_lcharge").Value) = True Then
                    .TextMatrix(i + 1, cKOUTIN) = vbNullString
                Else
                    .TextMatrix(i + 1, cKOUTIN) = rs.Fields("lcharge").Value + rs.Fields("tax_lcharge").Value
                End If

                .TextMatrix(i + 1, cKOUTIN_ZEINUKI) = rs.Fields("lcharge").Value '工賃(税抜)

                .TextMatrix(i + 1, cTAX_TANKA) = rs.Fields("tax_prc").Value '消費税額(単価)
                .TextMatrix(i + 1, cTAX_KOUTIN) = rs.Fields("tax_lcharge").Value '消費税額(工賃)

                '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

                .Row = i + 1
                .Col = cKAZEI
                '***************<<↓↓　故障修正開始　2001/12/01　三戸　↓↓>>****************
                If rs.Fields("tax_typecd").Value = -1 Then
                    .CellChecked = VSFlex7.CellCheckedSettings.flexChecked
                Else
                    .CellChecked = VSFlex7.CellCheckedSettings.flexUnchecked
                End If
                '***************<<↑↑　故障修正終了　2001/12/01　三戸　↑↑>>****************

                Call CalcSmallSum(ByVal6(.TextMatrix(i + 1, cTANKA)), ByVal6(.TextMatrix(i + 1, cCOUNT)), ByVal6(.TextMatrix(i + 1, cKOUSU)), ByVal6(.TextMatrix(i + 1, cKOUTIN)), smallsum)
                .TextMatrix(i + 1, cSMALL_SUM) = smallsum
                rs.MoveNext()
            Next

            '********************<<↓↓故障修正開始　2001/12/19　三戸↓↓>>********************
            '**************************
            '非課税チェックに初期値０投入
            '**************************
            For i = 1 To grdRprBsnD.Rows - 1
                If grdRprBsnD.TextMatrix(i, cKAZEI) <> -1 Then
                    grdRprBsnD.TextMatrix(i, cKAZEI) = 0
                End If
            Next
            '********************<<↑↑故障修正終了　2001/12/19　三戸↑↑>>********************

            'modified yukuta start
            '.Redraw = VSFlex7.RedrawSettings.flexRDDirect
            '先頭行へ移動
            grdRprBsnD.Row = 1
            grdRprBsnD.Col = 0
            'modified yukuta end
        End With

        '履歴存在チェック(車両履歴)
        SQLWhere = "bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value) & " AND " & "bsn_statcd  = " & ZZ00_com.com_convSQL(m_BsnStatus) & " AND " & "del_flg = 0 "

        m_intWK = chkTbl(G_SysDb, Recordset, "HTB_GDSHST", SQLWhere, chkflg)
        If m_intWK = FAILURE Then
            Call Sub_Yokusi_Change(False)
            Exit Function
        ElseIf m_intWK = WARNING Then
            Exit Function
        End If

        m_GdsHstUmuFlg = chkflg

        'レコードセットクローズ
        Call Rs_Close()
        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'クレジット利率区分取得関数
	'クレジット利率区分コンボボックスを作成する
	'担当者
	'   高沢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'nCardCorp    I         long        クレジット会社コード
	'nCardType    I         long        クレジット利率区分コード
	'履歴
	'           2001/08/23                  新規作成
	'--------------------------------------
	Private Function getCrdtRiritsu(Optional ByRef nCardCorp As Integer = -1, Optional ByRef nCardType As Integer = -1) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		getCrdtRiritsu = FAILURE
		
		'クレジット会社コンボのSQL文
		SqlCommand = "SELECT crdt_typecd, crdt_type FROM MTB_CRDTTYPE "
		SqlCommand = SqlCommand & "WHERE ((crdtco_cd = " & nCardCorp & ") AND " & "(del_flg   = 0))"
		If nCardType <> -1 Then
			SqlCommand = SqlCommand & " OR ((crdtco_cd   = " & nCardCorp & ") AND " & "(crdt_typecd = " & nCardType & "))"
		End If

		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		getCrdtRiritsu = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(3), , True)
		
		'戻り値の判定（デバッグ用）
		If getCrdtRiritsu <> SUCCESS Then
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'クレジット支払回数のコンボボックスを作成する。
	'
	'担当者
	'   高沢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'nCrdCd    I        Integer      保険区分コード
	'lCrdCount　I       Long        　期間
	'戻り値
	'   無し
	'履歴
	'           2001/09/02                  新規作成
	'--------------------------------------
	Private Function getCrdTurn(ByRef nCrdtCorp As Integer, ByRef nCrdtType As Integer, Optional ByRef nCrdtCont As Integer = -1) As Short
		
		Dim SqlCommand As String = "" 'ＳＱＬ文
		Dim nFlg As Short 'フラグ
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getCrdTurn = FAILURE
		
		'SQL文
		SqlCommand = "SELECT "
		SqlCommand &= "crdt_cnt,crdt_cnt "
		SqlCommand &= "FROM MTB_CRDTRATE "
		SqlCommand = SqlCommand & "WHERE ((crdtco_cd   = " & nCrdtCorp & ") AND " & "(crdt_typecd = " & nCrdtType & "))"
		If nCrdtCont <> -1 Then
			SqlCommand = SqlCommand & " OR ((crdtco_cd   = " & nCrdtCorp & ") AND " & "(crdt_typecd = " & nCrdtType & ") AND " & "(crdt_cnt    = " & nCrdtCont & "))"
		End If

		'取得データをコンボに設定
		nFlg = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(11), , True)
		
		'戻り値の判定（デバッグ用）
		Select Case nFlg
			Case 0
			Case Else
				'エラー
				Exit Function
		End Select
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'押下されたボタン番号により処理分岐
	'修理商談パターン呼出、修理商談パターン登録、修理商談検索、印刷
	'メニューに遷移する　または　修理商談登録、再計算を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Index          , I , 押下されたボタン番号
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'           2004/12/16                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示)
	'           2004/12/24                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示_追加修正)
	'--------------------------------------
	Private Sub btnArray_Click(ByRef Index As Short)
		
		Dim Ret As Short '関数の戻値
		Dim chkflg As Short 'TBLデータチェック結果
		Dim PushBtn As Short '押下ボタン番号
		Dim NextId As String = "" '次画面ID
		Dim Errmsg As String = ""
		Dim intWKpoint As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止

		'############################
		'#     項目変更チェック     #
		'############################
		If Index = 2 Or Index = 8 Then '***** 「修理商談検索」「メニューへ戻る」の場合
			
			'次画面ＩＤ設定
			Select Case Index
				Case 2
					NextId = "SY02" '----- 画面ＩＤ設定（修理商談検索）
				Case 8
					NextId = "MN02" '----- 画面ＩＤ設定（メニューへ戻る）
			End Select
			
			'保存確認
			Call chkSave(NextId, PushBtn) '***** 保存確認処理
			If PushBtn = MsgBoxResult.Cancel Then '***** キャンセルボタン押下時
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 処理終了
			End If
		End If
		
		'########################
		'#     ボタンの判定     #
		'########################
		Select Case Index
				
			Case 0
				'********************************
				'*     修理商談パターン呼出     *
				'********************************
				Me.Enabled = False '----- 画面の抑止

                '件数チェック
                'modified yukuta
                m_intWK = chkTbl(G_SysDb, Recordset, "TTB_RPRPTNSTD", "rprptn_typecd = '0'", chkflg)
				If m_intWK = FAILURE Then '***** 異常時
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
					
				ElseIf m_intWK = WARNING Then '***** 警告時
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
					
				End If
				
				If chkflg = 0 Then '***** 件数チェックゼロ件の場合
					Call ZZ00_com.com_showMessage("SY01I10", Me.hWnd, PushBtn) '----- メッセージ表示
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				
				Call frmSY03.SY03_SetParam(CurID) '***** 修理商談パターン呼出画面

				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus() '----- フォーカスセット
                imdatArray(0).Focus()
				gPrevFrmID = "" '----- 前画面に戻ることはできない
				
			Case 1
				'********************************
				'*     修理商談パターン登録     *
				'********************************
				Me.Enabled = False '----- 画面の抑止

				'入力チェック
				Ret = fnc_ChkPatternTouroku()
				If Ret = FAILURE Then '***** 入力チェックＮＧの場合
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				
				frmSY04.Show(VBRUN.FormShowConstants.vbModal) '***** 修理商談パターン登録画面の表示

				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus() '----- フォーカスセット

			Case 2
				'************************
				'*     修理商談検索     *
				'************************
				Me.Enabled = False '----- 画面の抑止

                Call frmSY02.SY02_SetParam(CurID, m_CstCD, m_CstKn, m_BsnStatus, m_Rejist) '***** 修理商談検索画面呼出

                DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus() '----- フォーカスセット
				If imdatArray(0).Enabled = True Then
                    imdatArray(0).Focus()
				End If
				
			Case 3
				'********************************
				'*     修理商談登録/修正登録     *
				'********************************
				If (Me.ActiveControl Is cboArrayD(1)) Or (Me.ActiveControl Is cboArrayD(2)) Or (Me.ActiveControl Is cboArrayC(3)) Or (Me.ActiveControl Is cboArrayC(4)) Or (Me.ActiveControl Is cboArrayC(5)) Or (Me.ActiveControl Is cboArrayC(6)) Then
					Ret = SetHaikiryou("商品区分")
					If Ret <> SUCCESS Then
						'エラーメッセージは呼び先で表示している
						Exit Sub
					End If
				End If
				
				Me.Enabled = False '----- 画面の抑止
				
				'******** << 2001/11/27 EDIT-START NAGAI >> ****************************************

				'登録処理
				Ret = rgsRpr()
				
				'戻り値判定
				Select Case Ret
					Case SUCCESS
						Call RefreshForm()
						
						Call Sub_Num_Clear() '----- 構造体（数値）クリア
						Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
						Call Sub_Num_Kakunou() '----- 構造体（数値）セット
						Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
						
						'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
						Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
						Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
						'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
						
						'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
						
						Me.Caption = FORM_DEF_TITLE '----- フォームタイトル設定
						
						'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********
						
						If m_Rejist <> 2 Then
							Call Sub_Status_Chenge(mCnsMitumori, mCnsMitumori)
						End If
						
						Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "見積登録")
						
						gPrevFrmID = "" '----- 前画面に戻ることはできない
						
					Case FAILURE
						
						Unload6(WaitForm)
						DoEvents6() '----- イベントのクリア
						Me.Enabled = True '----- 画面の抑止解除
						Exit Sub '----- 処理終了

					Case WARNING
						
						Unload6(WaitForm)
						DoEvents6() '----- イベントのクリア
						Me.Enabled = True '----- 画面の抑止解除
						Exit Sub '----- 処理終了

				End Select
				
				Unload6(WaitForm)
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus()
                imdatArray(0).Focus()
				'******** << 2001/11/27 EDIT-E N D NAGAI >> ****************************************

                'modified yukuta
                ssatSY01.SelectedIndex = 0

			Case 4
				'**********************
				'*     見積書印刷     *
				'**********************
				'変更フラグが”済”の場合、メッセージ出力
                If (fnc_Text_Change() = False) Or (fnc_Num_Change() = False) Or (immskArray(0).Text = "") Then '***** 変更されている場合
                    Ret = ZZ00_com.com_showMessage("SH01E89", Me.hWnd, PushBtn) '----- メッセージ表示
                    Me.Enabled = True
                    Exit Sub
                End If
				
				Call SY01_F_NM_Get() '***** ファイル名取得関数
				
				Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
				Call Sub_Num_Clear() '----- 構造体（数値）クリア
				
				Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
				Call Sub_Num_Kakunou() '----- 構造体（数値）セット
				
				'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
				Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
				Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
				'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
				
				m_ChgNum_Flg = NOCHANGED
				
				Unload6(WaitForm)
				
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus()

			Case 5
				'****************************
				'*     受付ボタン押下時     *
				'****************************
				'登録関数
				intWKpoint = rgsRprUke()
				If intWKpoint = FAILURE Then '***** 受付登録ＮＧの場合
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
					
				ElseIf intWKpoint = WARNING Then
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				
				If m_Rejist <> 2 Then
					'画面の受付にする
					Call Sub_Status_Chenge(mCnsUketuke, mCnsMitumori)
					
					imdatArray(0).Value = Format6(m_StrUketuke, "yyyy/mm/dd") '受付日にダイアログで入力された日付をセット
				End If
				
				'********<< 2004/12/24 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
				Me.Caption = FORM_DEF_TITLE '----- フォームタイトル設定
				'********<< 2004/12/24 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********
				
				Call RefreshForm()
				
				Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
				Call Sub_Num_Clear() '----- 構造体（数値）クリア
				
				Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
				Call Sub_Num_Kakunou() '----- 構造体（数値）セット
				
				'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
				Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
				Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
				'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
				
				Unload6(WaitForm)
				
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "受付登録")
				gPrevFrmID = "" '----- 前画面に戻ることはできない
				Me.SetFocus()
                imdatArray(0).Focus()

				'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
				'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

                'modified yukuta
                ssatSY01.SelectedIndex = 0

            Case 7
                '**************************
                '*     受付取消ボタン     *
                '**************************

                '********************<<↓↓故障修正開始　2001/12/19　三戸↓↓>>********************
                '取消関数
                If rgsRprUkeTK() = FAILURE Then '***** 受付取消処理ＮＧの場合
                    DoEvents6() '----- イベントのクリア
                    Me.Enabled = True '----- 画面の抑止解除
                    Exit Sub '----- 処理終了
                End If

                Call RefreshForm()

                '画面を見積に戻す。
                Call Sub_Status_Chenge(mCnsMitumori, mCnsUketuke)

                'リロード追加
                If setRprBsn(Trim(immskArray(0).Value), Errmsg) = FAILURE Then '***** 修理商談設定
                    Unload6(Me) '----- 画面のアンロード
                    Exit Sub '----- 処理終了
                End If

                Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
                Call Sub_Num_Clear() '----- 構造体（数値）クリア

                Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
                Call Sub_Num_Kakunou() '----- 構造体（数値）セット

                '********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
                Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
                Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
                '********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************

                m_BsnStatus = "20"
                '画面抑止解除

                Unload6(WaitForm)

                DoEvents6() '----- イベントのクリア
                Me.Enabled = True '----- 画面の抑止解除
                Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "受付取消")
                gPrevFrmID = "" '----- 前画面に戻ることはできない
                Me.SetFocus()
                imdatArray(0).Focus()
                '********************<<↑↑故障修正終了　2001/12/19　三戸↑↑>>********************

                'modified yukuta
                ssatSY01.SelectedIndex = 0

            Case 8
                '**************************
                '*     メニューへ戻る     *
                '**************************
                G_WorkDb.BeginTrans() '----- トランザクション開始

                '引数設定関数
                If ZZ00_com.com_SetARGV(0, "MN02", G_WorkDb, m_Rejist) <> 0 Then '***** 引数設定ＮＧの場合
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "btnArray_Click", CStr(Ret), "メニュー画面遷移エラー")
                    G_WorkDb.RollbackTrans() '----- ロールバック
                    DoEvents6() '----- イベントのクリア
                    Me.Enabled = True '----- 画面の抑止解除
                    Exit Sub '----- 処理終了
                End If

                G_WorkDb.CommitTrans() '----- コミット

                Unload6(Me) '----- 画面のアンロード

                '********<< 2001/12/18 EDIT-START NAGAI アンロード後は何もしないように修正 >>********
                Exit Sub
                '********<< 2001/12/18 EDIT-E N D NAGAI アンロード後は何もしないように修正 >>********
				
			Case 9
				'**************************
				'*     受付修正ボタン     *
				'**************************
				If (Me.ActiveControl Is cboArrayD(1)) Or (Me.ActiveControl Is cboArrayD(2)) Or (Me.ActiveControl Is cboArrayC(3)) Or (Me.ActiveControl Is cboArrayC(4)) Or (Me.ActiveControl Is cboArrayC(5)) Or (Me.ActiveControl Is cboArrayC(6)) Then
					Ret = SetHaikiryou("商品区分")
					If Ret <> SUCCESS Then
						'エラーメッセージは呼び先で表示している
						Exit Sub
					End If
				End If
				
				If fnc_ALLUketuke_Syusei() = False Then '----- 受付修正処理
					Exit Sub
				End If

				Call RefreshForm()
				
				Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
				Call Sub_Num_Clear() '----- 構造体（数値）クリア
				Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
				Call Sub_Num_Kakunou() '----- 構造体（数値）セット
				
				'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
				Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
				Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
				'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
				
				Unload6(WaitForm)
				
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				
				Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "受付登録")
				
				gPrevFrmID = "" '----- 前画面に戻ることはできない
				Me.SetFocus()
                imdatArray(0).Focus()

                'modified yukuta
                ssatSY01.SelectedIndex = 0

            Case 10
                '***************************
                '*     '売上取消ボタン     *
                '***************************
                '画面項目が変更されている時と、されていない時でメッセージを分岐
                Call ZZ00_com.com_showMessage("SY01Q17", Me.hWnd, PushBtn, "売上", "受付") '----- メッセージ表示（画面変更なし）

                '********************<<↓↓故障修正開始　2001/12/19　三戸↓↓>>********************

                If PushBtn = MsgBoxResult.Cancel Then '***** キャンセルボタン押下の場合
                    DoEvents6() '----- イベントのクリア
                    Me.Enabled = True '----- 画面の抑止解除
                    Exit Sub '----- 処理終了
                End If

                m_StrUriage = Format6(Trim(imdatArray(0).Text), "yyyy/mm/dd")
                m_Bsncd = Trim(immskArray(0).Text)

                '取消関数
                If fnc_Uriage_Torikesi() = FAILURE Then '***** 取消処理ＮＧの場合
                    DoEvents6() '----- イベントのクリア
                    Me.Enabled = True '----- 画面の抑止解除
                    Exit Sub '----- 処理終了
                End If

                Call RefreshForm()

                Call Sub_Status_Chenge(mCnsUketuke, mCnsUriage)

                'リロード追加
                If setRprBsn(Trim(immskArray(0).Value), Errmsg) = FAILURE Then '***** 修理商談設定
                    Unload6(Me) '----- 画面のアンロード
                    Exit Sub '----- 処理終了
                End If

                Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
                Call Sub_Num_Clear() '----- 構造体（数値）クリア

                Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
                Call Sub_Num_Kakunou() '----- 構造体（数値）セット

                '********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
                Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
                Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
                '********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************

                m_BsnStatus = "21"

                Unload6(WaitForm)

                DoEvents6() '----- イベントのクリア
                Me.Enabled = True '----- 画面の抑止解除
                Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "売上取消")
                gPrevFrmID = "" '----- 前画面に戻ることはできない
                Me.SetFocus()
                imdatArray(0).Focus()
                '********************<<↑↑故障修正開始　2001/12/19　三戸↑↑>>********************

                'modified yukuta
                ssatSY01.SelectedIndex = 0

            Case 11
                '******************************
                '*     売上修正登録ボタン     *
                '******************************
                '※※削除※※

			Case 12
				'**********************
				'*     売上ボタン     *
				'**********************
				'********************<<↓↓　修正開始　2002/02/21　三戸　↓↓>>********************
				
				'再計算実施チェック
				If fnc_CalcNum_Change() = False Then '***** 再計算未実施の場合
					'********<< 2002/03/20 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
					Call ZZ00_com.com_showMessage("SY01I99", Me.hWnd, PushBtn) '----- メッセージ表示
					'********<< 2002/03/20 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				'********************<<↑↑　修正終了　2002/02/21　三戸　↑↑>>********************
				
				'売上明細データ存在Check
				If fnc_Meisai_Check() = False Then '***** 売上明細データ存在チェックＮＧの場合
					Call ZZ00_com.com_showMessage("SY01E57", Me.hWnd, PushBtn) '----- メッセージ表示
					DoEvents6() '----- イベントのクリア
					
					'********************<<↓↓修正開始　2001/12/19　三戸↓↓>>********************
					With grdRprBsnD
						.TopRow = 1
						.Row = 1
						.Col = cSEIBI_NAIYOU
						Me.Enabled = True '----- 画面の抑止解除
						.ShowCell(1, .Col)
						.SetFocus()
					End With
					
					Call grdrprbsnd_RowColChange()
					'********************<<↑↑修正修正　2001/12/19　三戸↑↑>>********************
					
					Exit Sub '----- 処理終了
				End If
				
				'入力CHECK
				If fnc_ChkUriageTouroku() = FAILURE Then '***** 入力チェックＮＧの場合
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				
				'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
				'フレームNoが入力されていたら車両情報ＴＢＬチェック
				If Trim(imtxtArray(0).Text) <> "" And Trim(imtxtArray(1).Text) <> "" Then
					If fnc_SyaryoInf_Check(ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text)) = FAILURE Then
						DoEvents6()
						Me.Enabled = True
						Exit Sub
					End If
				End If
				'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********
				
				'売上確認Msg
				Call ZZ00_com.com_showMessage("SY01Q16", Me.hWnd, PushBtn)
				If PushBtn = MsgBoxResult.Cancel Then '***** キャンセルボタン押下の場合
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If
				
				Me.Enabled = True
				btnHrdCpy.SetFocus()
				Me.Enabled = False
				
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
				'登録番号（地区）登録チェック(修理車)
				Ret = ZZ00_com.com_setRgtArea(G_SysDb, cboArrayC(12), Me.hWnd)
				If Ret = 1 Then
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub '----- 処理終了
				ElseIf Ret = GRETVAL_CANCEL Then
					DoEvents6() '----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
					' MODIFIED esaki
					ssatSY01.SelectedTab = ssatSY01.TabPages(1)
                    cboArrayC(12).Focus()
					'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
					Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
					Exit Sub '----- 処理終了
				End If
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
				
				'売上日の取得...2001/11/15 mindateの指定を削除
				m_StrUriage = getDate("売上日")
				
				'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
				'売上日が未来日のときはエラーメッセージを出す
				If Format(CDate(m_StrUriage), "yyyy/MM/dd") > Format(Today, "yyyy/MM/dd") Then
					Call ZZ00_com.com_showMessage("SY01E93", Me.hWnd, PushBtn)
					DoEvents6()
					Me.Enabled = True
					Exit Sub
				End If
				'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

				'売上日と成約日、管理年月の相関チェックを行う
				Ret = Chk_UriageUketsukeDate(ByVal6(immskArray(0).Text), CDate6(m_StrUriage))
				Select Case Ret
					Case 1
						Call ZZ00_com.com_showMessage("SY01E75", Me.hWnd, PushBtn)
						DoEvents6()
						Me.Enabled = True
						Exit Sub
					Case 2
						Call ZZ00_com.com_showMessage("SY01E76", Me.hWnd, PushBtn)
						DoEvents6()
						Me.Enabled = True
						Exit Sub
				End Select

				'売上日の取得
				m_StrUriage = Format6(m_StrUriage, "yyyy/mm/dd")
				m_Bsncd = Trim(immskArray(0).Text)
				m_BsnStatus = "22" '----- 商談ステータスを22に上げる

				'登録関数
				If fnc_New_Uriage() = FAILURE Then '***** 登録処理ＮＧの場合
					Unload6(WaitForm)
					DoEvents6()	'----- イベントのクリア
					Me.Enabled = True '----- 画面の抑止解除
					Exit Sub '----- 処理終了
				End If

				Call RefreshForm()

				Call Sub_Status_Chenge(mCnsUriage, mCnsUketuke)
				imdatArray(0).Value = Format6(m_StrUriage, "yyyy/mm/dd")

				Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
				Call Sub_Num_Clear() '----- 構造体（数値）クリア

				Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
				Call Sub_Num_Kakunou() '----- 構造体（数値）セット

				'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
				Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
				Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
				'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************

				Unload6(WaitForm)

				DoEvents6()	'----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Call ZZ00_com.com_showMessage("SY01I88", Me.hWnd, PushBtn, "売上登録")
				gPrevFrmID = ""	'----- 前画面に戻ることはできない
				Me.SetFocus()
				btnHrdCpy.SetFocus()

                'modified yukuta
                ssatSY01.SelectedIndex = 0

                '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
			Case 13
				'**********************
				'*     e-JIBAI起動    *
				'**********************
				'e-JIBAIメインメニュー起動
				Ret = ZZ00_com.com_kick_eJIBAI(eJIBAI_MMenu, m_StreJibaiGW, str_eJIBAI)

				Me.Enabled = True '----- 画面の抑止解除

			Case 14
				'**********************
				'*     e-JIBAI接続    *
				'**********************
				'変更フラグが”済”の場合、メッセージ出力
				If (fnc_Text_Change() = False) Or (fnc_Num_Change() = False) Or (immskArray(0).Text = "") Then '***** 変更されている場合
					Ret = ZZ00_com.com_showMessage("K000E45", Me.hWnd, PushBtn)	'----- メッセージ表示
					Me.Enabled = True
					Exit Sub
				End If

				Call Sub_eJIBAI_Clear()	'----- 構造体（eJIBAI）クリア
				Call Sub_eJIBAI_Kakunou() '----- 構造体（eJIBAI）セット

				'e-JIBAI証明書作成画面起動
				Ret = ZZ00_com.com_kick_eJIBAI(eJIBAI_RData, m_StreJibaiGW, str_eJIBAI)

				Unload6(WaitForm)

				DoEvents6()	'----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Me.SetFocus()

				'/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
		End Select
		
		Call RedrawWindow(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'受付修正全体を格納
	'エラーの場合、メッセージを出力しないで処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/21                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function fnc_ALLUketuke_Syusei() As Boolean
		
		Dim PushBtn As Short
		Dim Ret As Short
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim chkflg As Short 'データ有無チェック
		Dim SQLWhere As String = "" 'WHERE文
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		On Error Resume Next
		Err.Clear()

		fnc_ALLUketuke_Syusei = False
		
		'********************<<↓↓　修正開始　2002/02/21　三戸　↓↓>>********************
		'再計算実施チェック
		If fnc_CalcNum_Change() = False Then '***** 再計算未実施の場合
			'********<< 2002/03/20 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			Call ZZ00_com.com_showMessage("SY01I99", Me.hWnd, PushBtn) '----- メッセージ表示
			'********<< 2002/03/20 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Function '----- 処理終了
		End If
		'********************<<↑↑　修正終了　2002/02/21　三戸　↑↑>>********************
		
		'入力チェック
		Ret = fnc_ChkUketukeSyusei()
		If Ret = FAILURE Then
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Function '----- 処理終了
		End If

		'受付日とご商談日の相関チェックを行う
        If Chk_UketsukeMitsumoriDate(ByVal6(immskArray(0).Text), ByVal6(imdatArray(0).Value)) = FAILURE Then
            Call ZZ00_com.com_showMessage("SY01E74", Me.hWnd, PushBtn)
            Me.Enabled = True
            Exit Function
        End If
		
		'受付修正確認Msg
		Call ZZ00_com.com_showMessage("SY01Q12", Me.hWnd, PushBtn) '----- メッセージ表示
		If PushBtn = MsgBoxResult.Cancel Then '***** キャンセルボタン押下の場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Function '----- 処理終了
		End If
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'車両情報存在チェック
		SQLWhere = "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND " & "gds_frmno  = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & " AND " & "del_flg = 0 "
		
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf m_intWK = WARNING Then
			Exit Function
		End If
		
		'レコードセットクローズ
		Call Rs_Close()
		m_GdsUmuFlg = chkflg
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）登録チェック(修理車)
		Ret = ZZ00_com.com_setRgtArea(G_SysDb, cboArrayC(12), Me.hWnd)
		If Ret = 1 Then
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		ElseIf Ret = GRETVAL_CANCEL Then
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus()
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		m_BsnStatus = "21" '商談ステータスを21
        m_Bsncd = Trim(immskArray(0).Text)
        m_StrUketuke = Format6(Trim(imdatArray(0).Text), "yyyy/mm/dd")
		
		Call ShowWaitingForm("登録中です")
		
		G_SysDb.BeginTrans()
		
		'受付修正関数
		If fnc_Uketuke_Syusei() = FAILURE Then '***** 受付修正処理ＮＧの場合
			
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		G_SysDb.CommitTrans()
		
		Unload6(WaitForm)
		
		'********************<<↓↓　修正開始　2002/02/14　三戸　↓↓>>********************
		Call Sub_Status_Chenge(mCnsUketuke, mCnsUketuke)
		'********************<<↑↑　修正終了　2002/02/14　三戸　↑↑>>********************
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Return True
		
	End Function
	
	'--------------------------------------
	'概要
	'受付の修正に必要な関数を呼び出す
	'エラーの場合、メッセージを出力しないで処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/21                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function fnc_Uketuke_Syusei() As Short
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim Sysdate As String = "" 'システム日付
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Uketuke_Syusei = FAILURE
		
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")

		'修理商談更新
		If updRprBsn(Sysdate) = FAILURE Then
			Exit Function
		End If
		'修理商談明細更新
		If rgsRprBsnD(m_Bsncd, Sysdate) = FAILURE Then
			Exit Function
		End If
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'商談日の設定
        If imdatArray(0).Value Is Nothing Then
            BsnDate = 0
        Else
            BsnDate = Format6(imdatArray(0).Value, "yyyy/mm/dd")
        End If
		
		'接触内容の設定
		If cboArrayD(8).Text = "" Then '修理区分が""の場合は"　"をいれない
			CntCause = cboArrayC(9).Text
		ElseIf cboArrayC(9).Text = "" Then '修理内容が""の場合は"　"をいれない
			CntCause = cboArrayD(8).Text
		Else
			CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
		End If
		
		'機種－タイプの設定
		If cboArrayC(3).Text = "" Then '機種が""の場合は"-"をいれない
			Mdltypnm = cboArrayC(4).Text
		ElseIf cboArrayC(4).Text = "" Then 'タイプが""の場合は"-"をいれない
			Mdltypnm = cboArrayC(3).Text
		Else
			'機種とタイプのあいだを半角スペースで結合する
			Mdltypnm = cboArrayC(3).Text & " " & cboArrayC(4).Text
		End If
		
		'シングルクォートを空文字に変換
		CntCause = Replace(CntCause, "'", "")
		Mdltypnm = Replace(Mdltypnm, "'", "")
		GdsHst = Replace(cboArrayC(9).Text, "'", "")
		
		'車両履歴と車両情報の有無で更新するTBLを判別する
		If (m_GdsHstUmuFlg = 0) And (m_GdsUmuFlg = 0) Then '車両履歴なし　→　車両情報なし
			
			'接触履歴レコード作成／更新
			If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
			
		ElseIf (m_GdsHstUmuFlg = 0) And (m_GdsUmuFlg <> 0) Then '車両履歴なし　→　車両情報あり
			'接触履歴レコード作成／更新
			If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
			
			'車両履歴追加
            If rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
			
		ElseIf (m_GdsHstUmuFlg <> 0) And (m_GdsUmuFlg = 0) Then '車両履歴あり　→　車両情報なし
			'接触履歴レコード作成／更新
			If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
			
			'車両履歴削除
			If delTBL(G_SysDb, "HTB_GDSHST") = FAILURE Then
				Exit Function
			End If
			
			m_GdsUmuFlg = 0
			m_GdsHstUmuFlg = 0
			
		ElseIf (m_GdsHstUmuFlg <> 0) And (m_GdsUmuFlg <> 0) Then '車両履歴あり　→　車両情報あり
			'接触履歴レコード作成／更新
			If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
			
			'車両履歴更新
            If updGdsHst(G_SysDb, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
			
		End If
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'更新日付
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'売上の取消に必要な関数を呼び出す
	'エラーの場合、メッセージを出力しないで処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/21                  新規作成
	'--------------------------------------
	Private Function fnc_Uriage_Torikesi() As Short
		
		Dim intJudge As Short
		Dim Sysdate As String = "" 'システム日付
		Dim nPushBtn As Short
		Dim nRtn As Short
		Dim SeikyuId As String = ""
		
		'
		On Error Resume Next
		Err.Clear()
		
		fnc_Uriage_Torikesi = FAILURE
		
		'システム日付の取得
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")

		'################################
		'#     トランザクション開始     #
		'################################
		G_SysDb.BeginTrans() '----- トランザクション開始

		'修理商談ＴＢＬの更新
		If fnc_Ss_Torikesi(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		'履歴判定関数
		If fnc_Judge_History(1, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		'履歴ＴＢＬのキャンセル履歴追加
		If fnc_Cancel_History(Sysdate, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		
		'取引管理テーブルの物理削除
		m_intWK = Del_TRDINFMNG(G_SysDb, m_Bsncd)
		If m_intWK = FAILURE Then '***** 異常時
			Call Sub_Status_Chenge(mCnsYokusi, mCnsUriage) '----- 画面の抑止（エラー）
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
			
		ElseIf m_intWK = WARNING Then '***** 警告時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
			
		End If
		
		'預り金B管理テーブルに物理削除
		m_intWK = Del_DPTMNG(G_SysDb, m_Bsncd)
		If m_intWK = FAILURE Then '***** 異常時
			Call Sub_Status_Chenge(mCnsYokusi, mCnsUriage) '----- 画面の抑止（エラー）
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
			
		ElseIf m_intWK = WARNING Then '***** 警告時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If

		'********<< 2001/12/21 EDIT-START NAGAI 請求書無効処理の共通関数化 >>********
		'無効請求書の有無チェック
        nRtn = ZZ00_com.com_SeikyuCheck(G_SysDb, m_CstCD, CDate6(imdatArray(0).Text), Me.hWnd, SeikyuId, immskArray(0).Text)
		Select Case nRtn
			Case 2
				'ロックエラー
				'メッセージは呼び先で表示
				G_SysDb.RollbackTrans() '----- ロールバック
				Exit Function '----- 処理終了
				
			Case 3
				'その他エラー
				'メッセージは呼び先で表示
				G_SysDb.RollbackTrans() '----- ロールバック
				Call Sub_Yokusi_Change(False)
				Exit Function '----- 処理終了
				
		End Select
		'********<< 2001/12/21 EDIT-E N D NAGAI 請求書無効処理の共通関数化 >>********

		'********************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>********************
		'売上管理TBLの物理削除
		If SELLMNGTBLProcess() = FAILURE Then '***** 異常時
			G_SysDb.RollbackTrans() '----- ロールバック
			Exit Function '----- 処理終了
		End If
		'********************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>********************

		m_UpdDate = Sysdate
		
		G_SysDb.CommitTrans() '----- コミット
		'################################
		'#     トランザクション終了     #
		'################################
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談TBLに売上の取消する関数
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/19                  新規作成
	'--------------------------------------
	Private Function fnc_Ss_Torikesi(ByRef Sysdate As String) As Short
		
		Dim SqlCommand As String = ""
		Dim Ret As Short '戻り値
		Dim PushBtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Ss_Torikesi = FAILURE
		
		'SQL作成
		SqlCommand = "UPDATE TTB_RPRSTD SET "
		SqlCommand &= "bsn_statcd   = '21', " '----- 商談ステータス
		SqlCommand &= "rpr_selldate = Null, " '----- 売上年月日
		SqlCommand = SqlCommand & "last_update  = '" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "' " '----- 最終更新日時
		SqlCommand = SqlCommand & "WHERE bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value)
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'ロックエラー
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "fnc_Ss_Torikesi")
				Case 3 'その他エラー
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "fnc_Ss_Torikesi", CStr(Ret), "更新レコードセット作成エラー")
					Call Sub_Yokusi_Change(False)
			End Select
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'売上の修正登録をする関数を呼び出す
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/19                  新規作成
	'--------------------------------------
	Private Function fnc_Uriage_Syusei() As Short
		
		Dim intJudge As Short
		Dim Sysdate As String = "" 'システム日付
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Uriage_Syusei = FAILURE
		
		'システム日付の取得
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")

		'################################
		'#     トランザクション開始     #
		'################################
		
		Call ShowWaitingForm("登録中です")
		
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		'修理商談TBLに更新
		If fnc_Ss_Upd(Sysdate, 1) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'履歴判定関数
		If fnc_Judge_History(0, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'履歴テーブルに新規追加
		If fnc_DbAccess_History(Sysdate, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'取引管理テーブルに物理削除
		m_intWK = Del_TRDINFMNG(G_SysDb, m_Bsncd) '***** 処理ＮＧの場合
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		ElseIf m_intWK = WARNING Then
			G_SysDb.RollbackTrans()
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		'取引管理テーブルに新規追加
		If fnc_NKanri_INS(Sysdate, "22", "22") = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'預り金B管理テーブルに物理削除
		m_intWK = Del_DPTMNG(G_SysDb, m_Bsncd) '***** 処理ＮＧの場合
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		ElseIf m_intWK = WARNING Then
			G_SysDb.RollbackTrans()
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If

		'預り金B管理テーブルに新規追加を呼ぶ関数
		If fnc_ABKanri_INS(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		m_UpdDate = Sysdate
		
		G_SysDb.CommitTrans() '----- コミット
		
		Unload6(WaitForm)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		'################################
		'#     トランザクション終了     #
		'################################
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'履歴テーブルに更新処理(売上修正/売上取消時)
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'SysDate　　　'I'　　システム日付
	'intJudge　　'I'　　　DBアクセス審査　1：車両履歴テーブル追加　　/　2:接触履歴テーブル追加/　3:車両を削除後接触追加
	'                        /4：接触削除後に車両追加　/5：車両履歴テーブル更新/　6:接触履歴テーブル更新
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/18                  新規作成
	'--------------------------------------
	Private Function fnc_DbAccess_History(ByRef Sysdate As String, ByRef intJudge As Short) As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Errcd As Integer 'Err.no
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		
		On Error Resume Next
		Err.Clear()
		
		fnc_DbAccess_History = FAILURE
		
        If imdatArray(0).Value Is Nothing Then
            BsnDate = 0
        Else
            BsnDate = Format6(imdatArray(0).Value, "YYYY/MM/DD")
        End If
		
		If cboArrayD(8).Text = "" Then '修理区分が""の場合は"　"をいれない
			CntCause = cboArrayC(9).Text
		ElseIf cboArrayD(9).Text = "" Then '修理内容が""の場合は"　"をいれない
			CntCause = cboArrayC(8).Text
		Else
			CntCause = cboArrayC(8).Text & "　" & cboArrayC(9).Text
		End If
		
		If cboArrayC(3).Text = "" Then '機種が""の場合は"-"をいれない
			Mdltypnm = cboArrayC(4).Text
		ElseIf cboArrayC(4).Text = "" Then 'タイプが""の場合は"-"をいれない
			Mdltypnm = cboArrayC(3).Text
		Else
			Mdltypnm = cboArrayC(3).Text & "-" & cboArrayC(4).Text
		End If
		
		'シングルクォートを空文字に変換
		Mdltypnm = Replace(Mdltypnm, "'", "")
		GdsHst = Replace(cboArrayC(9).Text, "'", "")
		CntCause = Replace(CntCause, "'", "")
		
		'履歴判定結果
		Select Case intJudge
				
			Case 1
				'車両履歴削除
				If delTBL(G_SysDb, "HTB_GDSHST") = FAILURE Then
					Exit Function
				End If
			Case 2
				'接触履歴削除
				If delTBL(G_SysDb, "HTB_CNTHST") = FAILURE Then
					Exit Function
				End If
			Case 3
				'車両履歴削除
				If delTBL(G_SysDb, "HTB_GDSHST") = FAILURE Then
					Exit Function
				End If
				
				'接触履歴追加
				m_intWK = rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate))
				
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
			Case 4
				'接触履歴削除
				If delTBL(G_SysDb, "HTB_CNTHST") = FAILURE Then
					Exit Function
				End If
				'車両履歴追加
                m_intWK = rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate))
				
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
				
				m_FrmnoHed = imtxtArray(0).Text
				m_Frmno = imtxtArray(1).Text
			Case 5
				'車両履歴更新
                m_intWK = updGdsHst(G_SysDb, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate))
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
				m_FrmnoHed = imtxtArray(0).Text
				m_Frmno = imtxtArray(1).Text
				
			Case 6
				'接触履歴更新
				m_intWK = updCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate))
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
		End Select
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'履歴テーブルに更新処理(キャンセル時)
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'SysDate　　　'I'　　システム日付
	'intJudge　　'I'　　　1：車両　　　2：接触
	'返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/18                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function fnc_Cancel_History(ByRef Sysdate As String, ByRef intJudge As Short) As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Errcd As Integer 'Err.no
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim CancelSts As String = "" '商談ｽﾃｰﾀｽ(取消時)
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Cancel_History = FAILURE
		
        If imdatArray(0).Value Is Nothing Then
            BsnDate = 0
        Else
            BsnDate = Format6(imdatArray(0).Value, "yyyy/mm/dd")
        End If
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'接触事由の設定
		CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
		CntCause = Replace(CntCause, "'", "")
		
		'取消前の商談ｽﾃｰﾀｽの値で、履歴TBLに出力する接触事由と商談ｽﾃｰﾀｽを設定する
		Select Case m_BsnStatus
			Case 21 '取消前の商談ｽﾃｰﾀｽ＝受付
				CancelSts = "24"
			Case 22 '取消前の商談ｽﾃｰﾀｽ＝売上
				CancelSts = "25"
		End Select
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'履歴判定結果
		Select Case intJudge
				
			Case 1
				'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'接触履歴追加
				m_intWK = rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), CancelSts, CDate6(Sysdate))
				'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
				Mdltypnm = cboArrayC(3).Text & " " & cboArrayC(4).Text & " "
				'シングルクォートを空文字に変換
				Mdltypnm = Replace(Mdltypnm, "'", "")
				
				'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'車両履歴追加
                m_intWK = rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), ByVal6(cboArrayC(9).Text), ByVal6(immskArray(0).Value), "1", CancelSts, CDate6(Sysdate))
				'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
				m_FrmnoHed = imtxtArray(0).Text
				m_Frmno = imtxtArray(1).Text

			Case 2
				'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'接触履歴追加
				m_intWK = rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), CancelSts, CDate6(Sysdate))
				'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
				If m_intWK = 2 Then
					Exit Function
				ElseIf m_intWK = 3 Then
					Call Sub_Yokusi_Change(False)
					Exit Function
				End If
		End Select
		
		Return SUCCESS
	End Function
	
	'--------------------------------------
	'概要
	'更新する履歴テーブルを判定
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'intZenKonFlg　　　'I'　　0：前回と今回履歴を判定/　1:今回履歴のみ判定
	'intHistTBL　　　　'O'　　1：車両履歴テーブル追加　　/　2:接触履歴テーブル追加/　3:車両を削除後接触追加
	'                        /4：接触削除後に車両追加　/5：車両履歴テーブル更新/　6:接触履歴テーブル更新
	''返り値　　　　　0　成功/　1　成功/
	'履歴
	'           2001/10/18                  新規作成
	'--------------------------------------
	Private Function fnc_Judge_History(ByVal intZenKonFlg As Short, ByRef intHistTBL As Object) As Short
		
		Dim chkflg As Short
		Dim strWhere As String = ""
		Dim strZenHist As String = "" '前回の履歴テーブル
		Dim strGoHist As String = "" '今回の履歴テーブル
		Dim SQLWhere As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		fnc_Judge_History = FAILURE
		
		'前回と今回の履歴判定をする場合
		If intZenKonFlg = 0 Then
			'----------------'車両履歴を検索して前回履歴を判定-----------------------
			SQLWhere = "bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value) & " AND " & "bsn_statcd  = " & ZZ00_com.com_convSQL(m_BsnStatus) & " AND " & "del_flg = 0 "
			'初期化
			chkflg = 0
			m_intWK = chkTbl(G_SysDb, Recordset, "HTB_GDSHST", SQLWhere, chkflg)
			If m_intWK = FAILURE Then
				Call Sub_Yokusi_Change(False)
				Exit Function
			ElseIf m_intWK = WARNING Then
				Exit Function
			End If

			If chkflg > 0 Then
				'前回履歴が車両履歴
				strZenHist = "A"
			Else
				'今回履歴が接触履歴
				strZenHist = "B"
			End If
			
			'レコードセットクローズ
			Call Rs_Close()
			'----------------------------------------------------------------------
		End If
		
		'-----------------------車両情報を検索し、今回履歴判定-----------------------
		chkflg = 0
		'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
		SQLWhere = "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND " & "gds_frmno  = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & " AND " & "del_flg = 0 "
		'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
		
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf m_intWK = WARNING Then
			Exit Function
		End If
		
		If chkflg > 0 Then
			'前回履歴が車両履歴
			strGoHist = "A"
		Else
			'今回履歴が接触履歴
			strGoHist = "B"
		End If
		
		'レコードセットクローズ
		Call Rs_Close()
		'----------------------------------------------------------------------
		
		If intZenKonFlg = 1 Then '今回履歴判定のみの場合
			'今回履歴が車両履歴
			If strGoHist = "A" Then
				'車両履歴が対象
				intHistTBL = 1
			ElseIf strGoHist = "B" Then
				'接触履歴が対象
				intHistTBL = 2
			End If
		ElseIf intZenKonFlg = 0 Then '今回と前回履歴判定の場合
			'前回の履歴が車両履歴の場合
			If strZenHist = "A" Then
				If strGoHist = "A" Then '今回履歴も車両履歴の場合
					intHistTBL = 5
				ElseIf strGoHist = "B" Then '今回履歴が接触履歴の場合
					intHistTBL = 3
				End If
				'前回の履歴が接触履歴の場合
			ElseIf strZenHist = "B" Then
				If strGoHist = "A" Then '今回履歴も車両履歴の場合
					intHistTBL = 4
				ElseIf strGoHist = "B" Then '今回履歴も接触履歴の場合
					'削除関数を呼ぶ
					intHistTBL = 6
				End If
			End If
		End If
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'売上の登録をする関数を呼び出す
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/  3　警告
	'履歴
	'           2001/10/18                  新規作成
	'--------------------------------------
	Private Function fnc_New_Uriage() As Short
		
		Dim PushBtn As Short
		Dim Sysdate As String = "" 'システム日付
		Dim nPushBtn As Short
		Dim nRtn As Short
		Dim SeikyuId As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		fnc_New_Uriage = FAILURE
		
		'システム日付の取得
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")
		
		'################################
		'#     トランザクション開始     #
		'################################
		
		Call ShowWaitingForm("登録中です")
		
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		'修理商談TBLに更新
		If fnc_Ss_Upd(Sysdate, 0) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'修理商談明細TBLに更新
		If rgsRprBsnD(m_Bsncd, Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'履歴テーブルに新規追加
		If fnc_History_INS(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'取引管理管理テーブルに新規追加
		If fnc_NKanri_INS(Sysdate, "21", "22") = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'預り金B管理テーブルに新規追加を呼ぶ関数
		If fnc_ABKanri_INS(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			G_SysDb.RollbackTrans() '----- ロールバック
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function '----- 処理終了
		End If
		
		'********************<<↓↓新規追加開始　2001/12/11　三戸↓↓>>********************
		'車両情報TBLの更新
		If Trim(imtxtArray(0).Text) <> "" And Trim(imtxtArray(1).Text) <> "" Then
			If GDSTBLProcess(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
				G_SysDb.RollbackTrans() '----- ロールバック
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
			End If
		End If
		'********************<<↑↑新規追加終了　2001/12/11　三戸↑↑>>********************

		'********<< 2001/12/21 EDIT-START NAGAI 請求書無効処理の共通関数化 >>********
		'無効請求書の有無チェック
		nRtn = ZZ00_com.com_SeikyuCheck(G_SysDb, m_CstCD, CDate6(m_StrUriage), WaitForm.hWnd, SeikyuId)
		Select Case nRtn
			Case 2
				'ロックエラー
				'メッセージは呼び先で表示
				Unload6(WaitForm)
				G_SysDb.RollbackTrans() '----- ロールバック
				Exit Function '----- 処理終了
				
			Case 3
				'その他エラー
				'メッセージは呼び先で表示
				Unload6(WaitForm)
				G_SysDb.RollbackTrans() '----- ロールバック
				Call Sub_Yokusi_Change(False)
				Exit Function '----- 処理終了
				
		End Select
		'********<< 2001/12/21 EDIT-E N D NAGAI 請求書無効処理の共通関数化 >>********

		'********************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>********************
		'売上管理TBLに新規追加
		If SELLMNGTBLProcess() = FAILURE Then
			G_SysDb.RollbackTrans()
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		'********************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>********************
		
		G_SysDb.CommitTrans() '----- コミット
		
		Unload6(WaitForm)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		'################################
		'#     トランザクション終了     #
		'################################
		
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'預り金B管理テーブルに追加する関数を呼ぶ
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'SysDate　　　　'システム日付
	'なし
	'返り値　　　　　0　成功/　1　成功/  3　警告
	'履歴
	'           2001/10/18                  新規作成
	'--------------------------------------
	Private Function fnc_ABKanri_INS(ByRef Sysdate As String) As Short
		
		Dim i As Integer
		
		On Error Resume Next
		Err.Clear()
		
		fnc_ABKanri_INS = FAILURE
		
		'レコードを120件をcheckして登録Bがあればインサート処理。
		With grdRprBsnD
			For i = .FixedRows To .Rows - 1
                If .TextMatrix(i, cBUNRUI) = "5" Then
                    If rgsDptmng(G_SysDb, m_CstCD, CDate6(m_StrUriage), m_Bsncd, ByVal6(.TextMatrix(i, cSEIBI_NAIYOU)), CDbl(.TextMatrix(i, cTANKA)), CDate6(Sysdate)) = FAILURE Then
                        Exit Function
                    End If
                End If
			Next
		End With
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'取引管理テーブルに追加する関数を呼ぶ
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'SysDate 　　　 'I'　　システム日付
	'StrUriagebi　  'I'　　売上日
	'strMaeSts　　　'I'　前のステータス
	'strGosts　　　 'I'　　あとのステータス
	'なし
	'返り値　　　　　0　成功/　1　成功/  3　警告
	'履歴
	'           2001/10/18                  新規作成
	'           2005/01/07                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function fnc_NKanri_INS(ByRef Sysdate As String, ByRef strMaeSts As String, ByRef strGosts As String) As Short
		
		Dim rs As ADODB.RecordSet '----- レコードセット
		Dim sSql As String = ""
		Dim intModori As Short
		Dim StrUriagebi As String = ""
		Dim lngPic As Integer
		Dim intHT As Short
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_NKanri_INS = FAILURE
		
		StrUriagebi = Format6(m_StrUriage, "yyyy/mm/dd")

        If cboArrayD(0).SelectedIndex = -1 Then
            lngPic = 0
        Else
            lngPic = CInt(cboArrayD(0).Tag(cboArrayD(0).SelectedIndex))
        End If
		intModori = 0
		intHT = 0
		
		'/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_S /////
		'--------
		'物理削除
		'--------
		If CShort(strGosts) - CShort(strMaeSts) <= 0 Then
			sSql = "DELETE FROM TTB_TRDINFMNG WHERE chk_no=" & ZZ00_com.com_convSQL(m_Bsncd) & ""
			intModori = ZZ00_com.com_makNewRecordset(G_SysDb, sSql, vbNullString, rs)
		End If

        '/////修正 2023/09/08 KAWACHI Ver5.90 インボイス対応_S /////
		'********************<<↓↓修正開始　2001/12/11　三戸↓↓>>********************
		If intModori = 0 Then
			'支払方法現金が存在する時
			If chkArray(0).Value = 1 And NumChang(ByVal6(imnumArray2(15).Value)) <> 0 Then
				
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 1031, NumChang(ByVal6(imnumArray2(15).Value)), 0, 0, intHT, 0, 0)
				intHT = 1
			End If
		End If
		
		If intModori = 0 Then
			'支払方法クレジットが存在する時
			If chkArray(1).Value = 1 And NumChang(ByVal6(imnumArray2(16).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 1032, NumChang(ByVal6(imnumArray2(16).Value)), 0, 0, intHT, 0, 0)
				
				intHT = 1
			End If
		End If
		
		'支払方法その他が存在する時
		If intModori = 0 Then
			If chkArray(2).Value = 1 And NumChang(ByVal6(imnumArray2(17).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 1039, NumChang(ByVal6(imnumArray2(17).Value)), 0, 0, intHT, 0, 0)
				intHT = 1
			End If
		End If
		'/////修正 2007/07/09 ESAKI Ver4.11 問合票031-070705_E /////
		
		'消費税が存在する時
        If intModori = 0 Then
            '/////修正 2023/08/31 kawachi S インボイス対応 /////
            intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 2111, NumChang(ByVal6(imnumArray2(3).Value)), intHT, NumChang(ByVal6(imnumArray2(1).Value)), NumChang(ByVal6(imnumArray2(2).Value)))
            intHT = 1
            '/////修正 2023/08/31 kawachi E インボイス対応 /////
        End If
		
		'部品または用品が存在する時
		If intModori = 0 Then
			If (NumChang(ByVal6(imnumArray2(4).Value)) <> 0 Or NumChang(ByVal6(imnumArray2(5).Value)) > 0) Or (NumChang(ByVal6(imnumArray2(4).Value)) > 0 And NumChang(ByVal6(imnumArray2(5).Value)) > 0) Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4041, NumChang(ByVal6(imnumArray2(4).Value)) + NumChang(ByVal6(imnumArray2(5).Value)), intHT, 0, 0)
				intHT = 1
			End If
		End If

		'油脂が存在する時
		If intModori = 0 Then
			If NumChang(ByVal6(imnumArray2(6).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4051, NumChang(ByVal6(imnumArray2(6).Value)), intHT, 0, 0)
				intHT = 1
			End If
		End If
		
		'工賃が存在する時
		If intModori = 0 Then
			If NumChang(ByVal6(imnumArray2(7).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4061, NumChang(ByVal6(imnumArray2(7).Value)), intHT, 0, 0)
				intHT = 1
			End If
		End If

		'登録諸費用Aが存在する時
		If intModori = 0 Then
			If NumChang(ByVal6(imnumArray2(9).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4071, NumChang(ByVal6(imnumArray2(9).Value)), intHT, 0, 0)
				intHT = 1
			End If
		End If
		
		If intModori = 0 Then
			'登録諸費用Bが存在する時
			If NumChang(ByVal6(imnumArray2(13).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4072, NumChang(ByVal6(imnumArray2(13).Value)), intHT, 0, 0)
				intHT = 1
			End If
		End If
		
		If intModori = 0 Then
			'調整額が存在する時
			'********<< 2005/01/07 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If NumChang(ByVal6(imnumArray2(35).Value)) <> 0 Then
                intModori = TrdInfProcess(G_SysDb, CDate6(StrUriagebi), m_CstCD, lngPic, m_Bsncd, strMaeSts, strGosts, CDate6(Sysdate), 0, 0, 4212, NumChang(ByVal6(imnumArray2(35).Value)), intHT, 0, 0)
			End If
			'********<< 2005/01/07 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		End If
		
		'********************<<↑↑修正終了　2001/12/11　三戸↑↑>>********************
        '/////修正 2023/09/08 KAWACHI Ver5.90 インボイス対応_E /////

		Select Case intModori
			Case 0
				Return SUCCESS
			Case 2 'ロックエラー
				Return FAILURE
			Case 3 'その他エラー
				Return FAILURE
		End Select

	End Function

	'--------------------------------------
	'概要
	'履歴判定を行い新規追加(売上ボタン押下用)
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　0　成功/　1　成功/  3　警告
	'履歴
	'           2001/10/18                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'           2005/01/28                  修正 SAGARA Ver4.00対応(調整項目3)
	'--------------------------------------
	Private Function fnc_History_INS(ByRef Sysdate As String) As Short
		
		Dim SQLWhere As String = ""
		Dim PushBtn As Short '押下ボタン番号
		Dim Errcd As Integer 'Err.no
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		Dim chkflg As Short 'データ有無チェック
		Dim NewBsn_cd As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_History_INS = FAILURE
		
        NewBsn_cd = Trim(immskArray(0).Text)
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'商談ｽﾃｰﾀｽの値によって、各履歴TBLに出力するご商談日を選択する
		Select Case m_BsnStatus
			Case 21 '商談ｽﾃｰﾀｽ＝受付
				BsnDate = m_StrUketuke
			Case 22 '商談ｽﾃｰﾀｽ＝売上
				BsnDate = m_StrUriage
		End Select
		
		'接触内容の作成
		CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
		'シングルクォートを空文字に変換
		CntCause = Replace(CntCause, "'", "")
		'********<< 2004/12/17 SAGARA EDIT-END　 Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
		SQLWhere = "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND " & "gds_frmno  = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & " AND " & "del_flg = 0 "
		'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
		
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf m_intWK = WARNING Then
			Exit Function
		End If
		
		'レコードセットクローズ
		Call Rs_Close()
		
		m_GdsUmuFlg = chkflg
		
		If m_GdsUmuFlg = 0 Then 'データなし
			
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			'接触履歴追加
			If rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, NewBsn_cd, CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
		Else 'データあり
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'接触履歴追加
			If rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, NewBsn_cd, CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
				Exit Function
			End If
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			If cboArrayC(3).Text = "" Then '機種が""の場合は"-"をいれない
				Mdltypnm = cboArrayC(4).Text
			ElseIf cboArrayC(4).Text = "" Then 'タイプが""の場合は"-"をいれない
				Mdltypnm = cboArrayC(3).Text
			Else
				'********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'機種とタイプのあいだを半角スペースで結合する
				Mdltypnm = cboArrayC(3).Text & " " & cboArrayC(4).Text
				'********<< 2005/01/28 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
			End If
			
			'シングルクォートを空文字に変換
			Mdltypnm = Replace(Mdltypnm, "'", "")
			GdsHst = Replace(cboArrayC(9).Text, "'", "")
			
			'車両履歴追加
            If rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, NewBsn_cd, "1", CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
			
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'修理商談TBlに売上の登録をする
	'エラーの場合、メッセージを出力し処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'SysDate As string       システム日図毛
	'intSta As Integer　　　押下されたボタン(0：売上/1：売上修正)
	'返り値　　　　　0　成功/　1　成功
	'履歴
	'           2001/10/18                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function fnc_Ss_Upd(ByRef Sysdate As String, ByRef intSta As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Errcd As Integer 'Err.no
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_Ss_Upd = FAILURE
		
		'SQL作成
		SqlCommand = "UPDATE TTB_RPRSTD SET "
		SqlCommand &= "rpr_qcktypecd = '0', " '----- 02 修理クイック区分コード
		SqlCommand &= "bsn_statcd = '22', " '----- 03 商談ステータスコード
		SqlCommand = SqlCommand & "rpr_selldate = '" & Format6(m_StrUriage, "YYYY/MM/DD") & "', " '----- 07 売上年月日
		If cboArrayD(0).Text = "" Then
			SqlCommand &= "pic_cd = NULL, " '----- 09 担当者コード（Null）
		Else
            SqlCommand = SqlCommand & "pic_cd = " & cboArrayD(0).Tag(cboArrayD(0).SelectedIndex) & ", " '----- 09 担当者コード
		End If
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_com.com_convSQL(m_CstCD) & ", " '----- 10 お客様コード
		If cboArrayD(8).Text = "" Then
			SqlCommand &= "rpr_typecd = NULL, " '----- 11 修理区分コード（Null）
		Else
            SqlCommand = SqlCommand & "rpr_typecd = " & cboArrayD(8).Tag(cboArrayD(8).SelectedIndex) & ", " '----- 11 修理区分コード
		End If
		SqlCommand = SqlCommand & "rpr_usedcd = " & ZZ00_com.com_convSQL(cboArrayC(9).Text) & ", " '----- 12 修理内容
		'商品区分CD
		With cboArrayD(1)
			SqlCommand &= "gds_grpcd="
			If .Text = "" Then
				SqlCommand &= "NULL,"
			Else
                SqlCommand = SqlCommand & .Tag(.SelectedIndex) & ","
			End If
		End With
		If cboArrayD(2).Text = "" Then
			SqlCommand &= "make_cd = NULL," '----- 13 メーカーコード（Null）
		Else
            SqlCommand = SqlCommand & "make_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ", " '----- 13 メーカーコード
		End If
		SqlCommand = SqlCommand & "gds_model = " & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ", " '----- 14 商品機種
		SqlCommand = SqlCommand & "gds_type = " & ZZ00_com.com_convSQL(cboArrayC(4).Text) & ", " '----- 15 商品タイプ
		SqlCommand = SqlCommand & "gds_clr = " & ZZ00_com.com_convSQL(cboArrayC(5).Text) & ", " '----- 16 商品カラー
		SqlCommand = SqlCommand & "gds_year = " & ZZ00_com.com_convSQL(cboArrayC(6).Text) & ", " '----- 17 年式
		SqlCommand = SqlCommand & "hm_model = " & ZZ00_com.com_convSQL(txtSyanai(0).Text) & ", " '----- 18 社内機種
		SqlCommand = SqlCommand & "hm_type = " & ZZ00_com.com_convSQL(txtSyanai(1).Text) & ", " '----- 19 社内タイプ
		SqlCommand = SqlCommand & "hm_hes = " & ZZ00_com.com_convSQL(txtSyanai(2).Text) & ", " '----- 20 ＨＥＳ名
        If imnumArray1(0).Text = "" Then
            SqlCommand &= "gds_ted = Null, " '----- 21 排気量（Null）
        Else
            SqlCommand = SqlCommand & "gds_ted = " & imnumArray1(0).Value & ", " '----- 21 排気量
        End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		If cboArrayC(12).Text = "" Then
			SqlCommand &= "gds_rgtarea = NULL, " '----- 22 登録番号（地区）（Null）
		Else
			SqlCommand = SqlCommand & "gds_rgtarea = " & ZZ00_com.com_convSQL(cboArrayC(12).Text) & ", " '----- 22 登録番号（地区）
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		SqlCommand = SqlCommand & "gds_rgtkana = " & ZZ00_com.com_convSQL(imtxtArray(6).Text) & ", " '----- 23 登録番号（かな）
		SqlCommand = SqlCommand & "gds_rgtno = " & ZZ00_com.com_convSQL(imtxtArray(7).Text) & ", " '----- 24 登録番号（番号）
		SqlCommand = SqlCommand & "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & ", " '----- 25 フレームナンバーＨＥＡＤ
		SqlCommand = SqlCommand & "gds_frmno = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & ", " '----- 26 フレームナンバー
		SqlCommand = SqlCommand & "gds_enghed = " & ZZ00_com.com_convSQL(m_EngnoHed) & ", " '----- 27 エンジンナンバーＨＥＡＤ
		SqlCommand = SqlCommand & "gds_engno = " & ZZ00_com.com_convSQL(m_Engno) & ", " '----- 28 エンジンナンバー
        If imdatArray(2).Value Is Nothing Then
            SqlCommand &= "gds_rgtfstdate = Null, " '----- 29 初年度登録年月日（Null）
        Else
            SqlCommand = SqlCommand & "gds_rgtfstdate = '" & Format6(imdatArray(2).Value, "YYYY/MM/DD") & "', " '----- 29 初年度登録年月日
        End If
        If imnumArray1(2).Text = "" Then
            SqlCommand &= "gds_mirage = Null, " '----- 30 走行距離（Null）
        Else
            SqlCommand = SqlCommand & "gds_mirage = " & imnumArray1(2).Value & ", " '----- 30 走行距離
        End If
        If imdatArray(5).Value Is Nothing Then
            SqlCommand &= "dlvdate = Null, " '----- 31 納車予定年月日（Null）
        Else
            SqlCommand = SqlCommand & "dlvdate = '" & Format6(imdatArray(5).Value, "YYYY/MM/DD") & "', " '----- 31 納車予定年月日
        End If
        If imdatArray(4).Value Is Nothing Then
            SqlCommand &= "gds_motlmt = Null, " '----- 32 車検期限（Null）
        Else
            SqlCommand = SqlCommand & "gds_motlmt = '" & Format6(imdatArray(4).Value, "YYYY/MM/DD") & "', " '----- 32 車検期限
        End If
        If imdatArray(6).Value Is Nothing Then
            SqlCommand &= "gds_chkdate = Null, " '----- 33 次回点検日（Null）
        Else
            SqlCommand = SqlCommand & "gds_chkdate = '" & Format6(imdatArray(6).Value, "YYYY/MM/DD") & "', " '----- 33 次回点検日
        End If
        SqlCommand = SqlCommand & "bill_amt = " & NumChang(ByVal6(imnumArray2(0).Value)) & ", " '----- 34 請求額
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        SqlCommand = SqlCommand & "tax_amt = " & NumChang(ByVal6(imnumArray2(11).Value)) & ", " '----- 35 課税対象合計
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
        SqlCommand = SqlCommand & "notx_amt = " & NumChang(ByVal6(imnumArray2(2).Value)) & ", " '----- 36 非課税対象合計
        SqlCommand = SqlCommand & "tax = " & NumChang(ByVal6(imnumArray2(3).Value)) & ", " '----- 37 消費税
        SqlCommand = SqlCommand & "parts = " & NumChang(ByVal6(imnumArray2(4).Value)) & ", " '----- 38 部品代
        SqlCommand = SqlCommand & "item = " & NumChang(ByVal6(imnumArray2(5).Value)) & ", " '----- 39 用品代
        SqlCommand = SqlCommand & "oil = " & NumChang(ByVal6(imnumArray2(6).Value)) & ", " '----- 40 油脂代
        SqlCommand = SqlCommand & "lcharge = " & NumChang(ByVal6(imnumArray2(7).Value)) & ", " '----- 41 工賃計
        SqlCommand = SqlCommand & "parts_tax = " & NumChang(ByVal6(imnumArray2(8).Value)) & ", " '----- 42 部用品合計（課税）
        SqlCommand = SqlCommand & "gds_expstx_tax = " & NumChang(ByVal6(imnumArray2(9).Value)) & ", " '----- 43 登録諸費用（課税）
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        SqlCommand = SqlCommand & "rpr_dsct = " & NumChang(ByVal6(imnumArray2(35).Value)) & ", " '----- 44 調整額（課税）
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
        SqlCommand = SqlCommand & "parts_notx = " & NumChang(ByVal6(imnumArray2(12).Value)) & ", " '----- 45 部用品合計（非課税）
        SqlCommand = SqlCommand & "gds_expstx_notx = " & NumChang(ByVal6(imnumArray2(13).Value)) & ", " '----- 46 登録諸費用（非課税）
		SqlCommand = SqlCommand & "taketype_mot = " & ZZ00_com.com_convSQL(chkArray(3).Value) & ", " '----- 47 車検証区分
		SqlCommand = SqlCommand & "taketype_asr = " & ZZ00_com.com_convSQL(chkArray(4).Value) & ", " '----- 48 保険証区分
		SqlCommand = SqlCommand & "taketype_met = " & ZZ00_com.com_convSQL(chkArray(5).Value) & ", " '----- 49 ヘルメット区分
		SqlCommand = SqlCommand & "taketype1 = " & ZZ00_com.com_convSQL(chkArray(6).Value) & ", " '----- 50 自由設定１区分
		If chkArray(6).Value = 1 Then
			SqlCommand = SqlCommand & "takecause1 = " & ZZ00_com.com_convSQL(imtxtArray(3).Text) & ", " '----- 51 自由設定１内容
		Else
			SqlCommand &= "takecause1=NULL,"
		End If
		SqlCommand = SqlCommand & "taketype2 = " & ZZ00_com.com_convSQL(chkArray(7).Value) & ", " '----- 52 自由設定２区分
		If chkArray(7).Value = 1 Then
			SqlCommand = SqlCommand & "takecause2 = " & ZZ00_com.com_convSQL(imtxtArray(4).Text) & ", " '----- 53 自由設定２内容
		Else
			SqlCommand &= "takecause2=NULL,"
		End If
		SqlCommand = SqlCommand & "rpr_moptype_cash = " & ZZ00_com.com_convSQL(chkArray(0).Value) & ", " '----- 58 現金区分
		If chkArray(0).Value = 1 Then
            SqlCommand = SqlCommand & "rpr_mopamt_cash = " & NumChang(ByVal6(imnumArray2(15).Value)) & ", " '----- 59 現金金額
		Else
			SqlCommand &= "rpr_mopamt_cash=NULL,"
		End If
		SqlCommand = SqlCommand & "rpr_moptype_crdt = " & ZZ00_com.com_convSQL(chkArray(1).Value) & ", " '----- 60 クレジット区分
		If chkArray(1).Value = 1 Then
            SqlCommand = SqlCommand & "rpr_mopamt_crdt = " & NumChang(ByVal6(imnumArray2(16).Value)) & ", " '----- 61 クレジット金額
		Else
			SqlCommand &= "rpr_mopamt_crdt = NULL,"
		End If
		SqlCommand = SqlCommand & "rpr_moptype_oth = " & ZZ00_com.com_convSQL(chkArray(2).Value) & ", " '----- 62 その他区分
		If chkArray(2).Value = 1 Then
            SqlCommand = SqlCommand & "rpr_mopcont_oth = " & ZZ00_com.com_convSQL(imtxtArray(2).Text) & ", " '----- 63 その他内容
            SqlCommand = SqlCommand & "rpr_mopamt_oth = " & NumChang(ByVal6(imnumArray2(17).Value)) & ", " '----- 64 その他金額
		Else
			SqlCommand &= "rpr_mopcont_oth =NULL, "
			SqlCommand &= "rpr_mopamt_oth =NULL, "
		End If
		If chkArray(1).Value = 1 Then
			If cboArrayD(10).Text = "" Then
				SqlCommand &= "rpr_paycrdt_cocd = NULL, " '----- 65 クレジット会社コード（Null）
			Else
                SqlCommand = SqlCommand & "rpr_paycrdt_cocd = " & cboArrayD(10).Tag(cboArrayD(10).SelectedIndex) & ", " '----- 65 クレジット会社コード
			End If
			'利率区分
			If cboArrayD(3).Text = "" Then
				SqlCommand &= "crdt_typecd=NULL,"
			Else
                SqlCommand = SqlCommand & "crdt_typecd=" & cboArrayD(3).Tag(cboArrayD(3).SelectedIndex) & "," '----- 77 利率区分
			End If
			If cboArrayD(11).Text = "" Then
				SqlCommand &= "rpr_paycnt = NULL, " '----- 66 支払回数（Null）
			Else
                SqlCommand = SqlCommand & "rpr_paycnt = " & cboArrayD(11).Tag(cboArrayD(11).SelectedIndex) & ", " '----- 66 支払回数
			End If
            SqlCommand = SqlCommand & "cddt_rate = " & NumChang(ByVal6(imnumArray2(18).Value)) & ", " '----- 76 クレジット利率
            SqlCommand = SqlCommand & "rpr_payfee = " & NumChang(ByVal6(imnumArray2(19).Value)) & ", " '----- 67 分割払手数料
            SqlCommand = SqlCommand & "rpr_payfst_amt = " & NumChang(ByVal6(imnumArray2(20).Value)) & ", " '----- 68 初回金額
            SqlCommand = SqlCommand & "rpr_payrst_amt = " & NumChang(ByVal6(imnumArray2(21).Value)) & ", " '----- 69 ２回目以降金額
            SqlCommand = SqlCommand & "rpr_paycnt_rst = " & NumChang(ByVal6(imnumArray2(22).Value)) & ", " '----- 70 ２回目以降回数
            SqlCommand = SqlCommand & "rpr_paybns = " & NumChang(ByVal6(imnumArray2(23).Value)) & ", " '----- 71 ボーナス金額
            SqlCommand = SqlCommand & "rpr_paycnt_bns = " & NumChang(ByVal6(imnumArray2(24).Value)) & ", " '----- 72 ボーナス回数
		Else
			SqlCommand &= "rpr_paycrdt_cocd = NULL, "
			SqlCommand &= "crdt_typecd=NULL,"
			SqlCommand &= "rpr_paycnt = NULL, "
			SqlCommand &= "cddt_rate = NULL,"
			SqlCommand &= "rpr_payfee =NULL,"
			SqlCommand &= "rpr_payfst_amt = NULL,"
			SqlCommand &= "rpr_payrst_amt = NULL,"
			SqlCommand &= "rpr_paycnt_rst = NULL,"
			SqlCommand &= "rpr_paybns = NULL,"
			SqlCommand &= "rpr_paycnt_bns = NULL,"
		End If
		
		SqlCommand = SqlCommand & "gds_memo = " & ZZ00_com.com_convSQL(imtxtArray(5).Text) & ", " '----- 73 メモ
		SqlCommand &= "del_flg = 0, " '----- 74 削除フラグ
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		SqlCommand = SqlCommand & "last_update =#" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "#, " '----- 75 最終更新日時
		
		SqlCommand = SqlCommand & "tax_tax_amt=" & m_curTaxTaxAmt & "," '----- 76 消費税額(課税対象合計)
		SqlCommand = SqlCommand & "tax_parts=" & m_curTaxParts & "," '----- 77 消費税額(部品代)
		SqlCommand = SqlCommand & "tax_item=" & m_curTaxItem & "," '----- 78 消費税額(用品代)
		SqlCommand = SqlCommand & "tax_oil=" & m_curTaxOil & "," '----- 79 消費税額(油脂代)
		SqlCommand = SqlCommand & "tax_lcharge=" & m_curTaxLcharge & "," '----- 80 消費税額(工賃計)
		SqlCommand = SqlCommand & "tax_parts_tax=" & m_curTaxPartsItem & "," '----- 81 消費税額(部用品合計)
		SqlCommand = SqlCommand & "tax_gds_expstx_tax=" & m_curTaxGdsExpstx & "," '----- 82 消費税額(登録諸費用)
		SqlCommand = SqlCommand & "tax_rpr_dsct=" & m_curTaxRprDsct & " " '----- 83 消費税額(調整額)
		
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		SqlCommand = SqlCommand & "WHERE (bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value) & ")"
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If Ret = 2 Then
			Unload6(WaitForm)
			'ロックエラー
			Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "fnc_Ss_Upd")
			Recordset = Nothing '----- レコードセット開放
			Exit Function '----- 処理終了
			
		ElseIf Ret = 3 Then
			Unload6(WaitForm)
			'その他エラー
			Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "fnc_Ss_Upd", CStr(Ret), "更新レコードセット作成エラー")
			Recordset = Nothing '----- レコードセット開放
			Call Sub_Yokusi_Change(False) '----- 画面の抑止
			Exit Function '----- 処理終了
			
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'グリッドにデータが存在するか調査を行う
	'エラーの場合、処理を抜ける
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値　　　　　false　明細部にレコードなし/　True　明細レコード有り
	'履歴
	'           2001/10/18                  新規作成
	'--------------------------------------
	Private Function fnc_Meisai_Check() As Boolean
		
		Dim i As Short 'カウンタ
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_Meisai_Check = False
		
		'レコードを120件nullをcheckしてレコードがあれば抜ける。
		With grdRprBsnD
			For i = .FixedRows To .Rows - 1
				If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString Then
					Return True
				End If
			Next
		End With
		
	End Function

	'--------------------------------------
	'概要
	'入力チェックを行う
	'エラーの場合、当関数内でエラーメッセージを出力し、処理を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function fnc_ChkUriageTouroku() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		Dim lngGenK As Integer 'お支払方法現金
		Dim lngCredit As Integer 'お支払方法クレジット
		Dim lngSonota As Integer 'お支払方法その他
		Dim fstregdate As String = ""
		Dim Cnt As Integer
		Dim erritem As String = ""
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_ChkUriageTouroku = FAILURE
		
		'担当者チェック
		If Trim(cboArrayD(0).Text = vbNullString) Then
			Call ZZ00_com.com_showMessage("SY01E87", Me.hWnd, PushBtn)
			Me.Enabled = True
            cboArrayD(0).Focus()
			Exit Function
		End If
		
		'必須チェック(商品区分)
		If (IsNull6(cboArrayD(1).Text) = True) Or (cboArrayD(1).Text = "") Then
			Call ZZ00_com.com_showMessage("SY02E70", Me.hWnd, PushBtn) '----- メッセージ表示
			Me.Enabled = True '----- 画面の抑止解除
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayD(1).Focus() '----- フォーカスセット
			Exit Function '----- 処理終了
		End If
		
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(3).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(4).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(5).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
            Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(6).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '必須チェック(修理区分)
        If (IsNull6(cboArrayD(8).Text) = True) Or (cboArrayD(8).Text = "") Then
            Call ZZ00_com.com_showMessage("SY02E71", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayD(8).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '修理内容
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
            Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(9).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If

        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録番号（地区）
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboArrayC(12).Text)) > 16 Then
            Call ZZ00_com.com_showMessage("K000E43", Me.hWnd, PushBtn) '----- メッセージ出力
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

        '自由設定１チェック
        If chkArray(6).Value = 1 Then
            If imtxtArray(3).Text = "" Then
                Call ZZ00_com.com_showMessage("SY01E41", Me.hWnd, PushBtn) '----- メッセージ表示
                Me.Enabled = True '----- 画面の抑止解除
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(5)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(3).Focus() '----- フォーカスセット
                Exit Function '----- 処理終了
            End If
        End If

        '自由設定２チェック
        If chkArray(7).Value = 1 Then
            If imtxtArray(4).Text = "" Then
                Call ZZ00_com.com_showMessage("SY01E42", Me.hWnd, PushBtn) '----- メッセージ表示
                Me.Enabled = True '----- 画面の抑止解除
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(5)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(4).Focus() '----- フォーカスセット
                Exit Function '----- 処理終了
            End If
        End If

        '**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********

        '支払方法現金
        If chkArray(0).Value = 1 Then
            lngGenK = CInt(NumChang(ByVal6(imnumArray2(15).Value)))
        End If

        'クレジット
        lngCredit = 0
        If chkArray(1).Value = 1 Then
            lngCredit = CInt(NumChang(ByVal6(imnumArray2(16).Value)))
        End If

        '支払方法その他
        lngSonota = 0
        If chkArray(2).Value = 1 Then
            lngSonota = CInt(NumChang(ByVal6(imnumArray2(17).Value)))
        End If

        '********************<<↓↓修正開始　2001/12/12　三戸↓↓>>********************
        '相関チェック（お支払方法）
        If (chkArray(0).Value = 0) And (chkArray(1).Value = 0) And (chkArray(2).Value = 0) Then
            Call ZZ00_com.com_showMessage("SY01E55", Me.hWnd, PushBtn) '----- メッセージ表示

            Me.Enabled = True '----- 画面の抑止解除
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(4)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            chkArray(0).SetFocus() '----- フォーカス設定　お支払方法（現金）
            Exit Function '----- 処理終了

        End If
        '********************<<↑↑修正終了　2001/12/12　三戸↑↑>>********************

        'クレジット支払有
        If chkArray(1).Value = 1 Then

            '請求額とのチェック
            If NumChang(ByVal6(imnumArray2(0).Value)) < 0 Then
                Ret = ZZ00_com.com_showMessage("SY01E77", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                chkArray(1).SetFocus()
                Exit Function
            End If

            'クレジット会社入力チェック
            If Trim(cboArrayD(10).Text) = "" Then
                Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "クレジット会社")
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(10).Focus()
                Exit Function
            End If

            '利率区分チェック
            If Trim(cboArrayD(3).Text) = "" Then
                Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "利率区分名")
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(3).Focus()
                Exit Function
            End If

            '支払回数チェック
            If Trim(cboArrayD(11).Text) = "" Then
                Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "支払回数")
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(11).Focus()
                Exit Function
            End If

            'ボーナス支払金額入力
            If imnumArray2(23).Text <> "0" And imnumArray2(24).Text = "0" Then
                Call ZZ00_com.com_showMessage("SY01E28", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(23).Focus()
                Exit Function
            End If

            'ボーナス支払回数入力
            If imnumArray2(23).Text = "0" And imnumArray2(24).Text <> "0" Then
                Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(24).Focus()
                Exit Function
            End If
        End If

        'ご請求金額 ≠ お支払方法合計の場合
        If CInt(NumChang(ByVal6(imnumArray2(0).Value))) <> lngGenK + lngCredit + lngSonota Then
            Call ZZ00_com.com_showMessage("SH01E61", Me.hWnd, PushBtn) '----- メッセージ表示
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(4)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Exit Function '----- 処理終了
        End If
        '**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********

        '相関チェック（日付）
        If IsDate6(imdatArray(2).Value) = True Then
            fstregdate = Format6(imdatArray(2).Value, "YYYY/MM/DD")
            For Cnt = 3 To 6
                If IsDate6(imdatArray(Cnt).Value) = True Then
                    If CDate6(imdatArray(Cnt).Value) < CDate6(fstregdate) Then
                        Select Case Cnt
                            Case 3
                                erritem = "修理受付日"
                            Case 4
                                erritem = "車検期限"
                            Case 5
                                erritem = "納車予定日"
                            Case 6
                                erritem = "次回点検"
                        End Select
                        Call ZZ00_com.com_showMessage("SY01E73", Me.hWnd, PushBtn, erritem)
                        Me.Enabled = True
                        '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatSY01.SelectedTab = ssatSY01.TabPages(1)
                        '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatArray(Cnt).Focus()
                        Exit Function
                    End If
                End If
            Next
        End If

        Return SUCCESS

    End Function
	
	'--------------------------------------
	'概要
	'印刷ファイル名を取得する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'F_NM          , I , 印刷するファイル名
	'返り値
	'履歴
	'           2001/08/25                  新規作成
	'--------------------------------------
	Public Sub SY01_F_NM_Get()
		
		Dim Ret As Short '----- 関数戻値
		Dim ErrNo As Integer '----- Err.no
		Dim Errmsg As String = "" '----- エラーMSG
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim ClassOBJ1 As Object = Nothing '----- クラスオブジェクト１
		Dim ClassOBJ2 As Object = Nothing '----- クラスオブジェクト２
		
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly
        ' MODIFIED yamano END

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ClassOBJ1 = asm.CreateInstance("hitoscom.Common")

        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ2 = asm1.CreateInstance("hitossub.Kj10001")

		'ClassOBJ1 = CreateObject6("HITOSCOM.common") '----- オブジェクトの生成（クラスモジュール：共通関数）
		
		'ClassOBJ2 = CreateObject6("HITOSSUB.kj10001") '----- オブジェクトの生成（クラスモジュール：画面呼出）
        ' MODIFIED yamano END
		
		'共通印刷ファイル選択画面を表示
		Ret = ClassOBJ2.KJ10_FormOpen(ClassOBJ1, "SYM")
		
		'戻り値を判定
		If Ret = SUCCESS Then '***** 正常時
			SY01_File_NM = ClassOBJ2.o_Print_nm '----- 印刷ファイル名を取得
			
		Else '***** エラー時
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, CStr(Ret), "印刷画面遷移エラー")
			ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
			ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Sub '----- 処理終了
		End If
		
		ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
		ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
        ' MODIFIED yamano cleanup
        asm = Nothing
        asm1 = Nothing

		If SY01_File_NM = "" Then
			'ファイル名がなかったら何もしない
			Exit Sub '----- 処理終了
			
		Else
			'ファイル名があったらVBReport出力関数呼出
			Ret = Report_Out(ErrNo, Errmsg) '***** 帳票出力
			If Ret = WARNING Then '----- 警告時
				Call ZZ00_com.com_showMessage(Errmsg, Me.hWnd, PushBtn) '----- メッセージ出力
				Exit Sub '----- 処理終了
				
			ElseIf Ret = FAILURE Then '***** 異常時
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "SY01_F_NM_Get", CStr(Ret), "帳票出力エラー")
				Exit Sub '----- 処理終了
				
			End If
			
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'帳票へ出力する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'ErrNo          , O , エラー番号
	'ErrMsg         , O , エラーメッセージ
	'返り値
	'履歴
	'           2001/08/25     新規作成
	'           2001/12/07     印刷処理の変更（VBレポート機能から共通画面の機能へ変更）
	'                               エクセルシートへのデータ設定から構造体へのデータ格納に変更
	'           2004/12/27      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'           2009/02/05      Ver5.0 3.店舗情報入力項目追加 持田
	'--------------------------------------
	Private Function Report_Out(ByRef ErrNo As Integer, ByRef Errmsg As String) As Short
		
		Dim xls As Object = Nothing '----- ＶＢレポート
        Dim nRow As Short '----- 明細行数カウンタ
		Dim Hifn1 As String = "" '----- ハイフン1
		Dim Hifn2 As String = "" '----- ハイフン2
		Dim c As String = ""
		Dim Index As Short '----- インデックス
		Dim PostNo As String = "" '----- 郵便番号
		Dim StorePost As String = "" '----- 店舗郵便番号
		Dim Addr As String = "" '----- 住所
		Dim AllPage As String = "" '----- 総頁数
		Dim i As Short
		Dim grdline As Short '対象グリッド行数
		Const PageMSG As String = "次ページに続きます。"
		'----- 次ページメッセージ
		
		Dim PrintData1 As hitossub.SYURI '印刷データ構造体
		Dim PrintData2() As hitossub.SYURIMEISAI '印刷データ構造体
		Dim ClassObj As Object = Nothing '印刷オブジェクト
		Dim Ret As Short 'リターンコード
		Dim btnid As Short 'ボタンＩＤ

        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
        grdline = 1
		Report_Out = FAILURE '----- 戻り値設定
		
        '店舗情報郵便番号編集
		StorePost = Mid(m_StrZip, 1, 3) & "-" & Mid(m_StrZip, 4, 4)
		
		'****************************************
		'*     印刷データの取得（データ部）
		'****************************************
		With PrintData1
			
			Select Case m_BsnStatus
				Case "20" '***** 見積の場合
					'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					.TITLE_NAME = "修理お見積書" '----- 項目文言設定：タイトル
					.TARGET_DATE = "■お見積日" '----- 項目文言設定：日付
					.VALID_TERM = "■見積有効期限" '----- 項目文言設定：期限
					'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					.NEN = "年" '----- 文字“年”
					.TUKI = "月" '----- 文字“月”
					.HI = "日" '----- 文字“日”
					.ESTDAT_Y = VB.Left(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 4) '----- 商談年
					.ESTDAT_M = Mid(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 6, 2) '----- 商談月
					.ESTDAT_D = VB.Right(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 2) '----- 商談日
					.ESTVLDDAY_Y = VB.Left(Format6(imdatArray(1).Value, "YYYY/MM/DD"), 4) '----- 期限年
					.ESTVLDAT_M = Mid(Format6(imdatArray(1).Value, "YYYY/MM/DD"), 6, 2) '----- 期限月
					.ESTVLDDAT_D = VB.Right(Format6(imdatArray(1).Value, "YYYY/MM/DD"), 2) '----- 期限日
					
				Case "21" '***** 受付の場合
					'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					.TITLE_NAME = "修理お預かり書" '----- 項目文言設定：タイトル
					.TARGET_DATE = "■受付日" '----- 項目文言設定：日付
					'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					.VALID_TERM = "" '----- 項目文言設定：期限"
					.NEN = "" '----- 文字“年”
					.TUKI = "" '----- 文字“月”
					.HI = "" '----- 文字“日”
					.ESTDAT_Y = VB.Left(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 4) '----- 商談年
					.ESTDAT_M = Mid(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 6, 2) '----- 商談月
					.ESTDAT_D = VB.Right(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 2) '----- 商談日
					.ESTVLDDAY_Y = "" '----- 期限年"
					.ESTVLDAT_M = "" '----- 期限月"
					.ESTVLDDAT_D = "" '----- 期限日"
					
				Case "22" '***** 売上の場合
					'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                    .TITLE_NAME = "請求書　兼　修理納品書（分解整備記録簿）" '----- 項目文言設定：タイトル
					.TARGET_DATE = "■売上日" '----- 項目文言設定：日付
					'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					.VALID_TERM = "" '----- 項目文言設定：期限"
					.NEN = "" '----- 文字“年”
					.TUKI = "" '----- 文字“月”
					.HI = "" '----- 文字“日”
					.ESTDAT_Y = VB.Left(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 4) '----- 商談年
					.ESTDAT_M = Mid(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 6, 2) '----- 商談月
					.ESTDAT_D = VB.Right(Format6(imdatArray(0).Value, "YYYY/MM/DD"), 2) '----- 商談日
					.ESTVLDDAY_Y = "" '----- 期限年"
					.ESTVLDAT_M = "" '----- 期限月"
					.ESTVLDDAT_D = "" '----- 期限日"
			End Select
			
			If m_CstCD = "99999999999" Then '***** 上様の場合
				.CSTNM = "上" '----- お客様名（上様）
			Else '***** 上様以外の場合
				.CSTNM = txtArray(0).Text '----- お客様名"
			End If
            .BUSNO = immskArray(0).Text '----- 商談番号"
			.CSTADR = txtArray(1).Text & txtArray(2).Text & txtArray(3).Text '----- 住所"
			.CSTCAMNM = txtArray(4).Text '----- 勤務先"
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
			.CSTZIP = PostNo '----- 郵便番号"
			.CSTTEL1 = immskArray(1).Value '----- 電話番号"
			.CSTTEL_HANDY1 = immskArray(2).Value '----- 携帯番号"
			.CSTTEL2 = immskArray(3).Value '----- 勤務先番号"
			
			.PRO_MAKER = cboArrayD(2).Text '----- メーカー"
			'********<< 2004/12/28 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			.PRO_GDSDIV = cboArrayD(1).Text '----- 商品区分"
			'********<< 2004/12/28 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			.PRO_KISYU = cboArrayC(3).Text '----- 機種"
			.PRO_TYPE = cboArrayC(4).Text '----- タイプ"
			.PRO_COLOR = cboArrayC(5).Text '----- カラー"
			.PRO_NENSIKI = cboArrayC(6).Text '----- 年式"
            .HAIKIRYO = CStr(imnumArray1(0).Value) '----- 排気量"
            '登録番号のハイフン設定
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
			If cboArrayC(12).Text = "" Then
				Hifn1 = ""
			Else
				Hifn1 = "-"
			End If
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
			'登録番号のハイフン設定
			If (imtxtArray(6).Text = "") Or (imtxtArray(7).Text = "") Then
				Hifn2 = ""
			Else
				Hifn2 = "-"
			End If
			
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
			.RGTNO = cboArrayC(12).Text & Hifn1 & imtxtArray(6).Text & Hifn2 & imtxtArray(7).Text '----- 登録番号"
			'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
			
			'********<< 2004/12/28 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If (Trim(imtxtArray(0).Text) = vbNullString) And (Trim(imtxtArray(1).Text) = vbNullString) Then
				.F_NO = vbNullString
			Else
				.F_NO = imtxtArray(0).Text & "-" & imtxtArray(1).Text '----- フレームナンバー"
			End If
			If (Trim(m_EngnoHed) = vbNullString) And (Trim(m_Engno) = vbNullString) Then
				.E_NO = vbNullString
			Else
				.E_NO = m_EngnoHed & "-" & m_Engno '----- エンジンナンバー"
			End If
			
            .RGTDAT_Y = VB.Left(ZZ00_com.com_cnvDateToGengo(imdatArray(2).Value, "EE/MM/DD"), 2) '----- 初年度年
			.RGTDAT_M = Mid(Format6(imdatArray(2).Value, "YYYY/MM/DD"), 6, 2) '----- 初年度月
			.RGTDAT_D = VB.Right(Format6(imdatArray(2).Value, "YYYY/MM/DD"), 2) '----- 初年度月
            .MILAGE = Format(imnumArray1(2).Value, "#,##0") '----- 走行距離"
            .REPTYPE = cboArrayD(8).Text '----- 修理区分"
			.REPCON = cboArrayC(9).Text '----- 修理内容"
            .MOT_TERM_Y = VB.Left(ZZ00_com.com_cnvDateToGengo(imdatArray(4).Value, "EE/MM/DD"), 2) '----- 車検期限年
			.MOT_TERM_M = Mid(Format6(imdatArray(4).Value, "YYYY/MM/DD"), 6, 2) '----- 車検期限月
			.MOT_TERM_D = VB.Right(Format6(imdatArray(4).Value, "YYYY/MM/DD"), 2) '----- 車検期限日
			.COMPDAT_Y = VB.Left(Format6(imdatArray(5).Value, "YYYY/MM/DD"), 4) '----- 納車予定年
			.COMPDAT_M = Mid(Format6(imdatArray(5).Value, "YYYY/MM/DD"), 6, 2) '----- 納車予定月
			.COMPDAT_D = VB.Right(Format6(imdatArray(5).Value, "YYYY/MM/DD"), 2) '----- 納車予定日
            .NXTDAT_Y = VB.Left(ZZ00_com.com_cnvDateToGengo(imdatArray(6).Value, "EE/MM/DD"), 2) '----- 次回点検年
			.NXTDAT_M = Mid(Format6(imdatArray(6).Value, "YYYY/MM/DD"), 6, 2) '----- 次回点検月
			.NXTDAT_D = VB.Right(Format6(imdatArray(6).Value, "YYYY/MM/DD"), 2) '----- 次回点検日
			
            If imnumArray2(0).Text <> vbNullString Then
                .SEIKYU_AMT_ZEIKOMI = "\" & Format6(NumChang(ByVal6(imnumArray2(0).Value)), "###,###,###") '----- 請求金額(税込)"
            Else
                .SEIKYU_AMT_ZEIKOMI = "\0" '----- 請求金額(税込)"
            End If
            .SEIKYU_AMT = "\" & Format6(NumChang(ByVal6(imnumArray2(0).Value)) - NumChang(ByVal6(imnumArray2(3).Value)), "###,###,##0") '----- 請求金額(税抜)"

            If imnumArray2(4).Text <> vbNullString Then
                .BUHIN = "\" & Format(imnumArray2(4).Value, "#,##0") '----- 部品代(税抜)"
                .BUHIN_ZEIKOMI = "\" & Format(imnumArray2(29).Value, "#,##0") '----- 部品代(税込)"
            Else
                .BUHIN = "\0" '----- 部品代(税抜)"
                .BUHIN_ZEIKOMI = "\0" '----- 部品代(税込)"
            End If
			
            If imnumArray2(5).Text <> vbNullString Then
                .YOUHIN = "\" & Format(imnumArray2(5).Value, "#,##0") '----- 用品代(税抜)"
                .YOUHIN_ZEIKOMI = "\" & Format(imnumArray2(30).Value, "#,##0") '----- 用品代(税込)"
            Else
                .YOUHIN = "\0" '----- 用品代(税抜)"
                .YOUHIN_ZEIKOMI = "\0" '----- 用品代(税込)"
            End If
			
            If imnumArray2(6).Text <> vbNullString Then
                .YUSI = "\" & Format(imnumArray2(6).Value, "#,##0") '----- 油脂代(税抜)"
                .YUSI_ZEIKOMI = "\" & Format(imnumArray2(31).Value, "#,##0") '----- 油脂代(税込)"
            Else
                .YUSI = "\0" '----- 油脂代(税抜)"
                .YUSI_ZEIKOMI = "\0" '----- 油脂代(税込)"
            End If
			
            If imnumArray2(7).Text <> vbNullString Then
                .KOUTIN = "\" & Format(imnumArray2(7).Value, "#,##0") '----- 工賃(税抜)"
                .KOUTIN_ZEIKOMI = "\" & Format(imnumArray2(32).Value, "#,##0") '----- 工賃(税込)"
            Else
                .KOUTIN = "\0" '----- 工賃(税抜)"
                .KOUTIN_ZEIKOMI = "\0" '----- 工賃(税込)"
            End If
			
            If imnumArray2(9).Text <> vbNullString Then
                .K_TOROKU_AMT = "\" & Format(imnumArray2(9).Value, "#,##0") '----- 登録諸費用（課税）(税抜)"
                .K_TOROKU_AMT_ZEIKOMI = "\" & Format(imnumArray2(34).Value, "#,##0") '----- 登録諸費用（課税）(税込)"
            Else
                .K_TOROKU_AMT = "\0" '----- 登録諸費用（課税）(税抜)"
                .K_TOROKU_AMT_ZEIKOMI = "\0" '----- 登録諸費用（課税）(税込)"
            End If
            '******< 2023/08/21 WATANABE-START (インボイス対応) >******
            '******< 2023/09/06 KAWACHI-START (インボイス対応) >******
            '登録諸費用の値を表示する項目を変更
            '登録諸費用 ＝ 登録諸費用(税抜) ＋ 登録諸費用(非課税)
            If imnumArray2(9).Text <> vbNullString Or imnumArray2(13).Text <> vbNullString Then
                '.H_TOROKU_AMT = "\" & Format(imnumArray2(13).Value, "#,##0") '----- 登録諸費用（非課税）
                .TOROKU = "\" & Format6(NumChang(ByVal6(imnumArray2(9).Value)) + NumChang(ByVal6(imnumArray2(13).Value)), "#,##0")
            Else
                '.H_TOROKU_AMT = "\0" '----- 登録諸費用（非課税）(税抜)
                .TOROKU = "\0" '----- 登録諸費用（非課税）(税抜)
            End If
            '******< 2023/09/06 KAWACHI-E N D (インボイス対応) >******

            If imnumArray2(1).Text <> vbNullString Then
                .KAZEI_AMT = "\" & Format(imnumArray2(1).Value, "#,##0") '----- 課税対象合計(税抜)"
            Else
                .KAZEI_AMT = "\0" '----- 課税対象合計(税抜)"
            End If

            If imnumArray2(38).Text <> vbNullString Then
                .S_TAX = "\" & Format(imnumArray2(38).Value, "#,##0") '----- 消費税額"
            Else
                .S_TAX = "\0" '----- 消費税額"
            End If

            If imnumArray2(2).Text <> vbNullString Then
                .HIUKAZEI_AMT = "\" & Format(imnumArray2(2).Value, "#,##0") '----- 非課税対象合計"
            Else
                .HIUKAZEI_AMT = "\0" '----- 非課税対象合計"
            End If

            .S_TAX_RATE = NumChang(ByVal6(m_Tax)) '----- 消費税率

            '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******

            If imnumArray2(35).Text <> vbNullString Then
                .DISCOUNT = "\" & Format(imnumArray2(35).Value, "#,##0") '----- 調整額(税抜)"
                .DISCOUNT_ZEIKOMI = "\" & Format(imnumArray2(36).Value, "#,##0") '----- 調整額(税込)"
            Else
                .DISCOUNT = "\0" '----- 調整額(税抜)"
                .DISCOUNT_ZEIKOMI = "\0" '----- 調整額(税込)"
            End If

			'********<< 2004/12/28 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

			'********<< 2004/12/28 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If chkArray(0).Value = 1 Then
                If imnumArray2(15).Text <> vbNullString Then
                    .PAY_CASH_AMT = "\" & Format(imnumArray2(15).Value, "#,##0") '----- 現金金額"
                Else
                    .PAY_CASH_AMT = "\0" '----- 現金金額"
                End If
			Else
				.PAY_CASH_AMT = "\0" '----- 現金金額"
			End If
			
			If chkArray(1).Value = 1 Then
                If imnumArray2(16).Text <> vbNullString Then
                    .PAY_CREDIT_AMT = "\" & Format(imnumArray2(16).Value, "#,##0") '----- クレジット金額"
                Else
                    .PAY_CREDIT_AMT = "\0" '----- クレジット金額"
                End If
			Else
				.PAY_CREDIT_AMT = "\0" '----- クレジット金額"
			End If
			If chkArray(2).Value = 1 Then
                If imnumArray2(17).Text <> vbNullString Then
                    .PAY_SONOTA_AMT = "\" & Format(imnumArray2(17).Value, "#,##0") '----- その他金額"
                Else
                    .PAY_SONOTA_AMT = "\0" '----- その他金額"
                End If
				.PAY_SONOTA_METH = imtxtArray(2).Text '----- その他内容"
			Else
				.PAY_SONOTA_AMT = "\0" '----- その他金額"
				.PAY_SONOTA_METH = "" '----- その他内容"
			End If
			If chkArray(1).Value = 1 Then
				.CREDIT_NM = cboArrayD(10).Text '----- クレジット会社名"
				.CREDIT_NUM = cboArrayD(11).Text '----- クレジット回数"
				
                If imnumArray2(19).Text <> vbNullString Then
                    .CREDIT_FEE = "\" & Format(imnumArray2(19).Value, "#,##0") '----- 分割手数料"
                Else
                    .CREDIT_FEE = vbNullString '----- 分割手数料"
                End If
				
                If imnumArray2(20).Text <> vbNullString Then
                    .CREDIT_PAYFIRST = "\" & Format(imnumArray2(20).Value, "#,##0") '----- 初回"
                Else
                    .CREDIT_PAYFIRST = vbNullString '----- 初回"
                End If
				
                If imnumArray2(21).Text <> vbNullString Then
                    .CREDIT_PAYSECOND = "\" & Format(imnumArray2(21).Value, "#,##0") '----- ２回目以降金額"
                Else
                    .CREDIT_PAYSECOND = vbNullString '----- ２回目以降金額"
                End If
				
                If imnumArray2(23).Text <> vbNullString Then
                    .CREDIT_PAYBNS1 = "\" & Format(imnumArray2(23).Value, "#,##0") '----- ボーナス金額"
                Else
                    .CREDIT_PAYBNS1 = vbNullString '----- ボーナス金額"
                End If
				'********<< 2004/12/28 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
                .CREDIT_PAYBNS_NUM1 = imnumArray2(24).Text '----- ボーナス回数"
				If cboArrayD(3).Text <> "" Then
					.CREDIT_INT = "(" & cboArrayD(3).Text & ")"
				Else
					.CREDIT_INT = "        " '----- 利息
				End If
			Else
				.CREDIT_NM = "" '----- クレジット会社名"
				.CREDIT_NUM = "" '----- クレジット回数"
				.CREDIT_FEE = "" '----- 分割手数料"
				.CREDIT_PAYFIRST = "" '----- 初回"
				.CREDIT_PAYSECOND = "" '----- ２回目以降金額"
				.CREDIT_PAYSECOND_NUM = "" '----- ２回目以降回数"
				.CREDIT_PAYBNS1 = "" '----- ボーナス金額"
				.CREDIT_PAYBNS_NUM1 = "" '----- ボーナス回数"
				.CREDIT_INT = "        " '----- 利息
			End If
			
			.KOUZAINF_BANK = txtArray(7).Text '----- 銀行"
			.KOUZAINF_SHITEN = txtArray(8).Text '----- 支店"
			.KOUZAINF_SYURUI = txtArray(9).Text '----- 種類"
			.KOUZAINF_NO = txtArray(10).Text '----- 口座番号"
			.KOUZAINF_MEIGI = txtArray(11).Text '----- 名義"
			.TENPO_MSG1 = m_Strmsg1 '----- 店舗MSG1"
			.TENPO_MSG2 = m_Strmsg2 '----- 店舗MSG2"
			
			If chkArray(3).Value = 1 Then
				.S_UMU = ARI '----- 車検証預かり有り"
			Else
				.S_UMU = NASI '----- 車検証預かり無し"
			End If
			If chkArray(4).Value = 1 Then
				.I_UMU = ARI '----- 保険書預かり有り"
			Else
				.I_UMU = NASI '----- 保険書預かり無し"
			End If
			If chkArray(5).Value = 1 Then
				.H_UMU = ARI '----- ヘルメット預かり有り"
			Else
				.H_UMU = NASI '----- ヘルメット預かり無し"
			End If
			If chkArray(6).Value = 1 Then
				.A1_UMU = ARI '----- 自由設定１預かり有り"
				.AZUKARI1 = imtxtArray(3).Text '----- 自由設定１内容"
			Else
				.A1_UMU = "" '----- 自由設定１預かり無し"
				.AZUKARI1 = "" '----- 自由設定１内容"
			End If
			If chkArray(7).Value = 1 Then
				.A2_UMU = ARI '----- 自由設定２預かり有り"
				.AZUKARI2 = imtxtArray(4).Text '----- 自由設定２内容"
			Else
				.A2_UMU = "" '----- 自由設定２預かり無し"
				.AZUKARI2 = "" '----- 自由設定２内容"
			End If
			
            .MEMO = imtxtArray(5).Text '----- メモ"

			'===　販売店情報　===
			If flgShopDataPrint = enmflgShopDataPrint.enmflgShopDataPrint_TRUE Then
				
				'印刷する
				
				'********<< 2004/12/28 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				.TENMEI = "店名" '----- ラベル：販売店名
				.JYUSHO = "住所" '----- ラベル：住所
				.DENWA = "TEL" '----- ラベル：電話番号
				.E_MAIL = "E-MAIL" '----- ラベル：Ｅ－ＭＡＩＬ
				.URL = "URL" '----- ラベル：ＵＲＬ
				.TANTOU = "担当者" '----- ラベル：担当者名
				
				.SHOPNM = m_StoreNm '----- 販売店情報：店名
				'********<< 2005/01/19 TAKAHASHI EDIT-START （VER4.00 製品･修理･クイック帳票レイアウト統一する為修正） >>********
				.POST = " 〒 " & StorePost '----- 販売店情報：郵便番号"
				.SHOPADR = m_StrAddr1 & m_StrAddr2 '----- 販売店情報：住所
				'********<< 2005/01/19 TAKAHASHI EDIT-E N D （VER4.00 製品･修理･クイック帳票レイアウト統一する為修正） >>********
				.SHOPTEL = m_StrTel '----- 販売店情報：電話番号
				.SHOPMAIL1 = m_StrEmail1 '----- 販売店情報：E-MAIL１
				.SHOPMAIL2 = m_StrEmail2 '----- 販売店情報：E-MAIL２
				.SHOPURL = m_StrURL '----- 販売店情報；URL
				.SHOPCHARGE = cboArrayD(0).Text '----- 販売店情報：担当者名
				'********<< 2004/12/28 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
				.FAX = "FAX" '----- ラベル：FAX番号
				.SHOPFAX = m_str_fax '----- 販売店情報　：FAX番号
                '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
                '******< 2023/08/23 WATANABE-START (インボイス対応) >******
                ' 適格事業者番号がNullまたは空白の場合、帳票の画面の適格事業者登録番号とタイトルを空白として設定する
                If m_tekikaku_cd = vbNullString Then
                    .TEKIKAKU_TITLE = ""
                    .TEKIKAKU_CD = ""
                Else
                    .TEKIKAKU_TITLE = "登録番号"
                    .TEKIKAKU_CD = m_tekikaku_cd
                End If
                '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******
				
			Else
				'印刷しない
				.TENMEI = "" '----- ラベル：販売店名"
				.JYUSHO = "" '----- ラベル：住所"
				.DENWA = "" '----- ラベル：電話番号"
				.E_MAIL = "" '----- ラベル：Ｅ－ＭＡＩＬ"
				.URL = "" '----- ラベル：ＵＲＬ"
				.TANTOU = "" '----- ラベル：担当者名"
				
				.SHOPNM = "" '----- 販売店情報：店名"
				.POST = "" '----- 販売店情報：郵便番号"
				.SHOPADR = "" '----- 販売店情報：住所"
				.SHOPTEL = "" '----- 販売店情報：電話番号"
				.SHOPMAIL1 = "" '----- 販売店情報：E-MAIL１"
				.SHOPMAIL2 = "" '----- 販売店情報：E-MAIL２"
				.SHOPURL = "" '----- 販売店情報；URL"
				.SHOPCHARGE = "" '----- 販売店情報：担当者名"
				'******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
				.FAX = "" '----- ラベル：FAX番号
				.SHOPFAX = "" '----- 販売店情報　：FAX番号
				'******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
			End If
			
		End With

		nRow = 0
		For i = grdline To grdRprBsnD.Rows - 1
            If Not (grdRprBsnD.TextMatrix(i, cSEIBI_NAIYOU) Is Nothing OrElse String.Empty.Equals(grdRprBsnD.TextMatrix(i, cSEIBI_NAIYOU))) Then
                ReDim Preserve PrintData2(nRow) '配列の再定義
                With PrintData2(nRow)
                    .MEISAI_TUUBAN = nRow + 1 '----- 通番"
                    .MEISAI_NAIYO = grdRprBsnD.TextMatrix(i, cSEIBI_NAIYOU) '----- 整備内容"
                    .MEISAI_BUHINNO = grdRprBsnD.TextMatrix(i, cBUHIN_NO) '----- 部品番号"
                    .MEISAI_BUNRUI = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpTextDisplay, i, cBUNRUI) '----- 分類"
                    .MEISAI_SAGYO = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpTextDisplay, i, cSAGYOU) '----- 作業"

                    If grdRprBsnD.TextMatrix(i, cTANKA_ZEINUKI) Is Nothing OrElse _
                       String.Empty.Equals(grdRprBsnD.TextMatrix(i, cTANKA_ZEINUKI)) Then
                        .MEISAI_TANKA = String.Empty '----- 単価(税抜)"
                    Else
                        .MEISAI_TANKA = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cTANKA_ZEINUKI) '----- 単価(税抜)"
                    End If

                    If grdRprBsnD.TextMatrix(i, cTANKA) Is Nothing OrElse _
                       String.Empty.Equals(grdRprBsnD.TextMatrix(i, cTANKA)) Then
                        .MEISAI_TANKA_ZEIKOMI = String.Empty '----- 単価(税込)"
                    Else
                        .MEISAI_TANKA_ZEIKOMI = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cTANKA) '----- 単価(税込)"
                    End If

                    If grdRprBsnD.TextMatrix(i, cCOUNT) Is Nothing OrElse _
                       String.Empty.Equals(grdRprBsnD.TextMatrix(i, cCOUNT)) Then
                        .MEISAI_SURYO = String.Empty '----- 数量"
                    Else
                        .MEISAI_SURYO = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cCOUNT) '----- 数量"
                    End If
                    '******< 2023/08/21 WATANABE-START (インボイス対応) >******
                    '工賃にセットする値を税込から税抜に変更
                    If grdRprBsnD.TextMatrix(i, cKOUTIN_ZEINUKI) Is Nothing OrElse _
                       String.Empty.Equals(grdRprBsnD.TextMatrix(i, cKOUTIN_ZEINUKI)) Then
                        .MEISAI_KOUTIN = String.Empty '----- 工賃"
                    Else
                        .MEISAI_KOUTIN = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKOUTIN_ZEINUKI) '----- 工賃"
                    End If

                    If grdRprBsnD.TextMatrix(i, cSMALL_SUM) Is Nothing OrElse _
                       String.Empty.Equals(grdRprBsnD.TextMatrix(i, cSMALL_SUM)) Then
                        .MEISAI_SHOUKEI = String.Empty '----- 小計"
                    Else
                        '小計も税抜で表示するため計算をここで行う
                        '小計(税抜) = 単価(税抜)×数量＋工賃(税抜)　※端数切捨
                        Dim tanka As Decimal = 0
                        Dim kazu As Decimal = 0
                        Dim koutin As Decimal = 0

                        tanka = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cTANKA_ZEINUKI)
                        kazu = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cCOUNT)
                        'DBNullがあるとエラーで落ちてしまったのでここでチェックを入れている
                        If grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKOUTIN_ZEINUKI) Is DBNull.Value Then
                            koutin = 0
                        Else
                            koutin = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKOUTIN_ZEINUKI)
                        End If
                        .MEISAI_SHOUKEI = Fix(tanka * kazu) + koutin

                        '.MEISAI_SHOUKEI = grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cSMALL_SUM) '----- 小計"
                    End If

                    If grdRprBsnD.Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI) = "-1" Then
                        .MEISAI_TAXDIV = "非課税" '----- 非課税
                    Else
                        .MEISAI_TAXDIV = "課税" '----- 課税
                    End If
                    nRow += 1 '***** 通番カウントアップ
                End With
            End If
		Next
		
		'****************************************
		'*     印刷関数の呼出
		'****************************************
		'印刷オブジェクトの生成
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ = asm.CreateInstance("hitossub.Report")
		'ClassObj = CreateObject6("hitossub.Report")
        ' MODIFIED yamano END
		
		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			ClassObj = Nothing
			Me.Enabled = True '抑止解除
			Call CntEnabled()
			Exit Function
		End If
		
		'印刷ファイル出力関数呼出
		'出力パラメタ（共通関数オブジェクト,ファイル名,データ部,明細部
		Ret = ClassObj.SYM_Print(ZZ00_com, SY01_File_NM, PrintData1, PrintData2)
		
		'オブジェクトの解放/変数の初期化
		ClassObj = Nothing
        ' MODIFIED yamano cleanup
        asm = Nothing
		Erase6(PrintData2)
		
		If Err.Number <> 0 Then '***** エラーの場合
			ErrNo = Err.Number '----- エラー番号設定
			Errmsg = Err.Description '----- エラー内容設定
			Exit Function '----- 処理終了
		End If
		
		Return SUCCESS '----- 戻り値設定
		
	End Function

	'--------------------------------------
	'概要
	'再計算ボタン押下時の処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/26                  新規作成
	'           2004/12/27                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	'' 'Private Function setReAmt() As Integer
	Private Function setReAmt(ByRef CalcType As frmSY01.enmCalcType) As Short
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		
		setReAmt = FAILURE
		
		'********<< 2004/12/27 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'明細部の再計算(税抜き金額、消費税、小計)
		Call Sub_ReCalc_Grid()
		
		'********<< 2004/12/27 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

		'必須チェック
		If chkHissu() = FAILURE Then
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If

		'金額算出
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		Ret = setAmt(CalcType)
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		If Ret = FAILURE Then
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If
		
		'クレジットがチェックされている場合のみ
		If chkArray(1).Value = 1 Then
			'クレジット算出
			If setCrdt() = FAILURE Then
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function
			End If
			'妥当性チェック
			If chkItem() = FAILURE Then
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function
			End If
		End If
		'金額算出で請求金額と、調整額が８桁以上だった場合
		If Ret = WARNING Then
			m_ChgNum_Flg = CHANGED
		Else
			m_ChgNum_Flg = NOCHANGED
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'各合計金額の算出を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/26                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	Private Function setAmt(ByRef CalcType As frmSY01.enmCalcType) As Short
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Dim AmtParts As Decimal '部品合計
		Dim AmtItem As Decimal '用品合計
		Dim AmtOil As Decimal '油脂合計
		Dim AmtLcharge As Decimal '工賃合計
		Dim AmtExp_tax As Decimal '登録諸費用計（課税）
		Dim AmtParts_Tax As Decimal '部用品合計(課税)
		Dim Amt_tax As Decimal '課税対象合計
        Dim Dsct As Decimal '調整額
        Dim Amt_TaxFreeExcept As Decimal '非課税対象合計を除外した支払合計額
		
		Dim AmtExp_Ntax As Decimal '登録諸費用計（非課税）
		Dim AmtParts_Notax As Decimal '部用品合計(非課税)
		Dim Amt_Notax As Decimal '非課税対象合計
		
		Dim Amt_Seikyu As Decimal 'ご請求金額
		Dim PushBtn As Short '押下ボタン番号
		Dim Bunrui As Object = Nothing '分類
		Dim i As Short 'カウンタ
		
		Dim AmtParts_Zeinuki As Decimal '部品合計(税抜)
		Dim AmtItem_Zeinuki As Decimal '用品合計(税抜)
		Dim AmtOil_Zeinuki As Decimal '油脂合計(税抜)
		Dim AmtLcharge_Zeinuki As Decimal '工賃合計(税抜)
		Dim AmtExp_tax_Zeinuki As Decimal '登録諸費用計（課税）(税抜)
		Dim AmtParts_Tax_Zeinuki As Decimal '部用品合計(課税)(税抜)
		Dim Amt_tax_Zeinuki As Decimal '課税対象合計(税抜)
        Dim Dsct_Zeikomi As Decimal '調整額(税込)
		
		Dim wkSubtotal As Decimal '小計（単価(税込)＊数量）
		Dim wkSubtotal_Zeinuki As Decimal '小計税抜き（単価(税抜)＊数量）
		Dim wkKoutin As Decimal '税込工賃
		Dim wkKoutin_Zeinuki As Decimal '税抜き工賃
		Dim wkKazei As Boolean '課税区分(True:非課税　False:課税)

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setAmt = SUCCESS
		
		With grdRprBsnD
			For i = .FixedRows To .Rows - 1
				Bunrui = .TextMatrix(i, cBUNRUI)
				
				'明細より金額取得
				wkSubtotal = Fix(CDec(NumChang(ByVal6(.TextMatrix(i, cTANKA)))) * CDec(NumChang(ByVal6(.TextMatrix(i, cCOUNT))))) '小計（単価(税込)＊数量）
				wkSubtotal_Zeinuki = Fix(CDec(NumChang(ByVal6(.TextMatrix(i, cTANKA_ZEINUKI)))) * CDec(NumChang(ByVal6(.TextMatrix(i, cCOUNT))))) '小計税抜き（単価(税抜)＊数量）
				wkKoutin = CDec(NumChang(ByVal6(.TextMatrix(i, cKOUTIN)))) '税込工賃
				wkKoutin_Zeinuki = CDec(NumChang(ByVal6(.TextMatrix(i, cKOUTIN_ZEINUKI)))) '税抜き工賃
				
				wkKazei = .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI) '課税区分
				
				'金額桁数チェック
				If Len6(CStr(wkSubtotal)) > 8 Then
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("SY01E38", Me.hWnd, PushBtn)
					Return FAILURE
				End If
				
				Select Case Bunrui
					Case 0, 1, 2, 3 '分類＝部品・用品・油脂・工賃の場合
						
						'===各合計算出===
						If Bunrui = 0 Then '分類＝部品の場合
							AmtParts += wkSubtotal
							'税抜き金額
							AmtParts_Zeinuki += wkSubtotal_Zeinuki
						End If
						
						If Bunrui = 1 Then '分類＝用品の場合
							AmtItem += wkSubtotal
							'税抜き金額
							AmtItem_Zeinuki += wkSubtotal_Zeinuki
						End If
						
						If Bunrui = 2 Then '分類＝油脂の場合
							AmtOil += wkSubtotal
							'税抜き金額
							AmtOil_Zeinuki += wkSubtotal_Zeinuki
						End If
						
						If Bunrui = 3 Then '分類＝工賃の場合
							'単価*金額クリア
							wkSubtotal = 0
							wkSubtotal_Zeinuki = 0
						End If

						'===工賃合計算出===
						'税込工賃
						AmtLcharge += wkKoutin
						'税抜き工賃
						AmtLcharge_Zeinuki += wkKoutin_Zeinuki

						'===部用品合計算出===
						If wkKazei = True Then '非課税
							'部用品合計(非課税)算出
							AmtParts_Notax = AmtParts_Notax + wkSubtotal + wkKoutin
						Else '課税
							'部用品合計(課税)算出
							AmtParts_Tax = AmtParts_Tax + wkSubtotal + wkKoutin
							'税抜き金額
							'部用品合計(課税)算出
							AmtParts_Tax_Zeinuki = AmtParts_Tax_Zeinuki + wkSubtotal_Zeinuki + wkKoutin_Zeinuki
						End If
					Case 4 '分類＝登録諸費用Aの場合
						'登録諸費用計（課税）算出
						AmtExp_tax += wkSubtotal
						'税抜き金額
						AmtExp_tax_Zeinuki += wkSubtotal_Zeinuki
					Case 5 '分類＝登録諸費用Bの場合
						'登録諸費用計（非課税）算出
						AmtExp_Ntax += wkSubtotal
				End Select
				
			Next
		End With

		'消費税額計算(課税対象合計、調整額以外)
		m_curTaxParts = AmtParts - AmtParts_Zeinuki '部品代
		m_curTaxItem = AmtItem - AmtItem_Zeinuki '用品代
		m_curTaxOil = AmtOil - AmtOil_Zeinuki '油脂代
		m_curTaxLcharge = AmtLcharge - AmtLcharge_Zeinuki '工賃計
		m_curTaxPartsItem = AmtParts_Tax - AmtParts_Tax_Zeinuki '部用品合計
		m_curTaxGdsExpstx = AmtExp_tax - AmtExp_tax_Zeinuki '登録諸費用

		'非課税対象合計
		Amt_Notax = AmtParts_Notax + AmtExp_Ntax

        '******< 2023/09/04 kawachi-S (インボイス対応) >******
        If CalcType = enmCalcType.enmCalcType_GOUKEI Then
            '********************************************************************************
            '*      合計計算 
            '********************************************************************************
            '調整額(税抜)を画面から取得
            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
            '画面下部の調整額は税込で入力できるように修正する
            Dsct_Zeikomi = NumChang(ByVal6(imnumArray2(10).Value))
            '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******

            '調整額を抜いた課税対象合計(税抜)を算出し、消費税額を算出する
            Amt_tax_Zeinuki = AmtParts_Tax_Zeinuki + AmtExp_tax_Zeinuki
            m_curTaxTaxAmt = Fix(Int(Amt_tax_Zeinuki) * (m_Tax / 100))

        Else '***** 調整額計算ボタンを押した場合
            '********************************************************************************
            '*      調整額計算　
            '********************************************************************************
            'ご請求金額を画面から取得
            Amt_Seikyu = NumChang(ByVal6(imnumArray2(0).Value))

            '調整額を抜いた課税対象合計(税抜)を算出し、消費税額を算出する
            Amt_tax_Zeinuki = AmtParts_Tax_Zeinuki + AmtExp_tax_Zeinuki
            m_curTaxTaxAmt = Fix(Int(Amt_tax_Zeinuki) * (m_Tax / 100))

            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
            '画面下部の調整額は税抜で入力できるように修正する
            '消費税の計算は下のほうでしてるが、調整額でも使いたいので画面から直接設定している
            '調整額(税込) = ご請求金額 - 課税部用品合計(税抜) - 登録諸費用(税抜) - 消費税 - 非課税対象合計
            Dsct_Zeikomi = Amt_Seikyu - AmtParts_Tax_Zeinuki - AmtExp_tax_Zeinuki - m_curTaxTaxAmt - Amt_Notax
            '******< 2023/08/23 WATANABE-E N D (インボイス対応) >******

        End If

        '課税対象合計(税込) = 部用品合計(課税）(税込) ＋ 登録諸費用合計（課税）(税込)
        Amt_tax = AmtParts_Tax + AmtExp_tax

        '課税対象合計(税抜) = 部用品合計(課税）(税抜) ＋ 登録諸費用合計（課税）(税抜)
        Amt_tax_Zeinuki = AmtParts_Tax_Zeinuki + AmtExp_tax_Zeinuki
        '******< 2023/08/21 WATANABE-START (インボイス対応) >******
        '請求額 = 課税対象合計(税抜) ＋ 消費税 ＋ 非課税対象合計 + 調整額(税込)
        Amt_Seikyu = Amt_tax_Zeinuki + m_curTaxTaxAmt + Amt_Notax + Dsct_Zeikomi
        '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******

        '調整額に値が入っていた場合
        If Dsct_Zeikomi <> 0 Then
            '支払合計金額(税込)から非課税対象合計を除く
            Amt_TaxFreeExcept = Amt_Seikyu - Amt_Notax
            '除外後支払合計金額(税込)から消費税を算出
            m_curTaxTaxAmt = Amt_TaxFreeExcept - Tax_Change(1, ByVal6(Amt_TaxFreeExcept))
            '除外後支払合計金額(税込)から消費税を減算し、調整後課税対象合計を算出
            Amt_tax_Zeinuki = Amt_TaxFreeExcept - m_curTaxTaxAmt
            '課税対象合計(税込)を調整額(税込)を含めて再計算する
            Amt_tax = AmtParts_Tax + AmtExp_tax + Dsct_Zeikomi
            '調整後課税対象合計から調整前課税対象合計を減算し、調整額(税抜)を算出
            Dsct = Amt_tax_Zeinuki - (AmtParts_Tax_Zeinuki + AmtExp_tax_Zeinuki)
        Else
            '調整額(税抜)に0を入れる
            Dsct = 0
        End If
        '******< 2023/09/04 kawachi-E (インボイス対応) >******

        '消費税(調整額)を算出する
        m_curTaxRprDsct = Dsct_Zeikomi - Dsct

        '請求金額の桁数が８桁より大きかった場合、エラー
        If Len6(CStr(Round6(Abs6(Amt_Seikyu)))) > 8 Then
            imnumArray2(0).Value = 0 '請求金額
            imnumArray2(25).Value = 0 '請求金額（下段）
            setAmt = WARNING
            Unload6(WaitForm)
            Call ZZ00_com.com_showMessage("SY01E50", Me.hWnd, PushBtn)
        Else
            imnumArray2(0).Value = Amt_Seikyu '請求金額
            imnumArray2(25).Value = Amt_Seikyu '請求金額（下段）
        End If

        '調整額の桁数が８桁より大きかった場合、エラー
        If Len6(CStr(Abs6(Dsct))) > 8 Then
            imnumArray2(10).Value = 0 '調整額
            setAmt = WARNING
            Unload6(WaitForm)
            Call ZZ00_com.com_showMessage("SY01E51", Me.hWnd, PushBtn)
        Else
            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
            ' 画面下部にある調整額は税抜表記と合わせる
            imnumArray2(10).Value = Dsct_Zeikomi '調整額(画面下部)
            '******< 2023/08/23 WATANABE-START (インボイス対応) >******
        End If

        '******< 2023/08/21 WATANABE-START (インボイス対応) >******
        ' インボイス対応により、税込だった表示を税抜に変更して新しく消費税項目を増やす
        'imnumArray2(1).Value = Amt_tax '課税対象合計(税込)
        imnumArray2(1).Value = Amt_tax_Zeinuki '課税対象合計(税抜)
        imnumArray2(2).Value = Amt_Notax '非課税対象合計
        imnumArray2(3).Value = m_curTaxTaxAmt '消費税
        imnumArray2(4).Value = AmtParts_Zeinuki '部品合計(税抜)
        imnumArray2(5).Value = AmtItem_Zeinuki '用品合計(税抜)
        imnumArray2(6).Value = AmtOil_Zeinuki '油脂合計(税抜)
        imnumArray2(7).Value = AmtLcharge_Zeinuki '工賃合計(税抜)
        imnumArray2(8).Value = AmtParts_Tax_Zeinuki '部用品合計（課税）(税抜)
        imnumArray2(9).Value = AmtExp_tax_Zeinuki '登録諸費用計（課税）(税抜)
        imnumArray2(11).Value = Amt_tax_Zeinuki '課税対象合計(税抜)
        imnumArray2(12).Value = AmtParts_Notax '部用品合計（非課税）
        imnumArray2(13).Value = AmtExp_Ntax '登録諸費用計（非課税）
        imnumArray2(14).Value = Amt_Notax '非課税対象合計
        imnumArray2(26).Value = Amt_tax '課税対象合計（下段）(税込)
        imnumArray2(27).Value = Amt_Notax '非課税対象合計（下段）
        imnumArray2(28).Value = m_curTaxTaxAmt '消費税（下段）

        imnumArray2(29).Value = AmtParts '部品合計(税込)
        imnumArray2(30).Value = AmtItem '用品合計(税込)
        imnumArray2(31).Value = AmtOil '油脂合計(税込)
        imnumArray2(32).Value = AmtLcharge '工賃合計(税込)
        imnumArray2(33).Value = AmtParts_Tax '部用品合計(税込)
        imnumArray2(34).Value = AmtExp_tax '登録諸費用合計(税込)
        '******< 2023/09/01 kawachi-S (インボイス対応) >******
        imnumArray2(35).Value = Dsct '調整額(税抜)
        imnumArray2(36).Value = Dsct_Zeikomi '調整額(税込)
        '******< 2023/09/01 kawachi-E (インボイス対応) >******
        imnumArray2(37).Value = Amt_tax '課税対象合計(税込)
        imnumArray2(38).Value = m_curTaxTaxAmt '課税対象合計(税込)
        '******< 2023/08/21 WATANABE-E N D (インボイス対応) >******
        '********<< 2004/12/22 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

    End Function

	'--------------------------------------
	'概要
	'クレジット金額の算出を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/29                  新規作成
	'--------------------------------------
	Public Function setCrdt() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim CredtFee As Decimal '分割払手数料
		Dim CreditMoney As Decimal 'クレジット金額
		Dim CreditPer As Decimal 'クレジット利率
		Dim Sum As Decimal 'クレジット支払総額
		Dim PayTurn As Integer '支払回数
		Dim Bounus As Decimal 'ボーナス支払金額
		Dim BounusTurn As Decimal 'ボーナス支払回数
		Dim FirstPay As Decimal '初回支払金額
		Dim SecondPay As Decimal '2回目以降の支払金額
		Dim SecondTurn As Decimal '2回目以降の支払回数
		Dim Num As Decimal '計算用
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setCrdt = FAILURE
		
		'===============================================
		'       クレジット計算
		'===============================================
		'計算に必要な項目を変数にセットする
		CreditMoney = imnumArray2(16).Value 'クレジット金額
		CreditPer = imnumArray2(18).Value 'クレジット利率
		PayTurn = CInt(cboArrayD(11).Text) '支払回数
		Bounus = imnumArray2(23).Value 'ボーナス支払金額
		BounusTurn = imnumArray2(24).Value '支払回数(ボーナス)
		FirstPay = imnumArray2(20).Value '初回支払金額
		SecondTurn = imnumArray2(22).Value '2回目以降の支払回数
		
		'-①分割払手数料-
		'クレジット金額　*　クレジット利率
		CredtFee = CreditMoney * (CreditPer / 100)
		'======================
		'少数点以下は切り捨てる
		'======================
		imnumArray2(19).Value = Fix(CredtFee)
		
		'-②クレジット支払総額-
		Sum = CreditMoney + CredtFee
		
		'-③2回目以降の支払回数-
		If PayTurn = 0 Or PayTurn = 1 Then
			SecondTurn = 0
			imnumArray2(22).Value = SecondTurn
			'-④2回目以降の支払金額-
			imnumArray2(21).Value = 0
		Else
			SecondTurn = PayTurn - 1
			imnumArray2(22).Value = SecondTurn
			'-④2回目以降の支払金額-
			SecondPay = (Sum - (Bounus * BounusTurn)) / PayTurn
			'======================
			'少数点以下は切り捨てる
			'======================
			SecondPay = Fix(SecondPay)
			'======================
			'100円未満は切り捨てる
			'======================
			SecondPay -= VB.Right(SecondPay, 2)
			
			imnumArray2(21).Value = SecondPay
		End If
		
		'-⑤初回支払金額-
		If PayTurn > 0 Then
			FirstPay = Sum - (SecondTurn * SecondPay) - (Bounus * BounusTurn)
			'======================
			'少数点以下は切り捨てる
			'======================
			imnumArray2(20).Value = Fix(FirstPay)
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'必須チェックを行う
	'未入力の項目があった場合、この関数内でエラーメッセージを
	'出力し、関数を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/26                  新規作成
	'--------------------------------------
	Private Function chkHissu() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkHissu = FAILURE
		
		'その他金額チェック
		
		'**********<<↓↓修正開始　2001/12/19　三戸↓↓>>**********
		'**********<<↑↑修正終了　2001/12/19　三戸↑↑>>**********
		
		'その他項目名チェック
		If chkArray(2).Value = 1 Then
			If imtxtArray(2).Text = "" Then
				Unload6(WaitForm)
				Call ZZ00_com.com_showMessage("SY01E30", Me.hWnd, PushBtn)
				'自画面活性
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(2).Focus()
				Exit Function
			End If
		End If
		
		'クレジット会社チェック
		If chkArray(1).Value = 1 Then
			
			'クレジット会社入力チェック
			If Trim(cboArrayD(10).Text) = "" Then
				Unload6(WaitForm)
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "クレジット会社")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(10).Focus()
				Exit Function
			End If
			
			'利率区分チェック
			If Trim(cboArrayD(3).Text) = "" Then
				Unload6(WaitForm)
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "利率区分名")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(3).Focus()
				Exit Function
			End If
			
			'支払回数チェック
			If Trim(cboArrayD(11).Text) = "" Then
				Unload6(WaitForm)
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "支払回数")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(11).Focus()
				Exit Function
			End If
			
			'ボーナス支払回数チェック
            If imnumArray2(23).Text <> vbNullString Then
                If NumChang(ByVal6(imnumArray2(24).Value)) <= 0 Then
                    Unload6(WaitForm)
                    Call ZZ00_com.com_showMessage("SY01E28", Me.hWnd, PushBtn)
                    '自画面活性
                    Me.Enabled = True
                    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                    ' MODIFIED esaki
                    ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imnumArray2(24).Focus()
                    Exit Function
                End If
            End If
			
			'ボーナス支払金額チェック
            If imnumArray2(24).Text <> vbNullString Then
                If NumChang(ByVal6(imnumArray2(23).Value)) <= 0 Then
                    Unload6(WaitForm)
                    Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
                    '自画面活性
                    Me.Enabled = True
                    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                    ' MODIFIED esaki
                    ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imnumArray2(23).Focus()
                    Exit Function
                End If
            End If
		End If
		
		'明細チェック
		If chkDetail() = FAILURE Then
			'**********<<↓↓新規追加　2001/12/07　三戸↓↓>>**********
			Call grdrprbsnd_RowColChange()
			'**********<<↑↑新規追加　2001/12/07　三戸↑↑>>**********
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'明細の必須チェックを行う
	'未入力の項目があった場合、この関数内でエラーメッセージを
	'出力し、関数を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/28                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function chkDetail() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim sNaiyou As String = "" '整備内容
		Dim sBuhinno As String = "" '部品番号
		Dim sBunrui As String = "" '分類
		Dim sSagyou As String = "" '作業
		Dim sTanka As String = "" '単価
		Dim sCount As String = "" '数量
		Dim sKousu As String = "" '工数
		Dim sKoutin As String = "" '工賃
        Dim bKazei As Boolean '課税非課税区分
		Dim i As Short 'カウンタ
		'********<< 2004/12/22 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Dim sTanka_Zeinuki As String = "" '単価(税抜)
		Dim sKoutin_Zeinuki As String = "" '工賃(税抜)
		Dim sTax_Tanka As String = "" '消費税額(単価)
		Dim sTax_Koutin As String = "" '消費税額(工賃)
		'********<< 2004/12/22 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkDetail = FAILURE
		'=== 明細入力チェック ===
		With grdRprBsnD
			For i = .FixedRows To .Rows - 1
				sNaiyou = .TextMatrix(i, cSEIBI_NAIYOU)
				sBuhinno = .TextMatrix(i, cBUHIN_NO)
				sBunrui = .TextMatrix(i, cBUNRUI)
				sSagyou = .TextMatrix(i, cSAGYOU)
				sTanka = .TextMatrix(i, cTANKA)
				sCount = .TextMatrix(i, cCOUNT)
				sKousu = .TextMatrix(i, cKOUSU)
				sKoutin = .TextMatrix(i, cKOUTIN)
                bKazei = .Cell(VSFlex7.CellPropertySettings.flexcpValue, i, cKAZEI)
				'********<< 2004/12/22 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				sTanka_Zeinuki = .TextMatrix(i, cTANKA_ZEINUKI) '単価(税抜)
				sKoutin_Zeinuki = .TextMatrix(i, cKOUTIN_ZEINUKI) '工賃(税抜)
				sTax_Tanka = .TextMatrix(i, cTAX_TANKA) '消費税額(単価)
				sTax_Koutin = .TextMatrix(i, cTAX_KOUTIN) '消費税額(工賃)
				'********<< 2004/12/22 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'************************
				'行の項目に入力があった場合
				'************************
                If sNaiyou <> vbNullString Or sBuhinno <> vbNullString Or sBunrui <> vbNullString Or sSagyou <> vbNullString Or sTanka <> vbNullString Or sCount <> vbNullString Or sKousu <> vbNullString Or sKoutin <> vbNullString Or bKazei = True Then

                    '********************<<↓↓新規追加開始　2001/12/06　三戸↓↓>>********************
                    '整備内容チェック
                    If sNaiyou = vbNullString Then
                        Unload6(WaitForm)
                        Call ZZ00_com.com_showMessage("SY01E33", Me.hWnd, PushBtn)
                        .TopRow = i
                        .Row = i
                        .Col = cSEIBI_NAIYOU
                        .ShowCell(i, .Col)
                        Me.Enabled = True
                        '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                        '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        .SetFocus()
                        Exit Function
                    End If
                    '分類チェック
                    If sBunrui = vbNullString Then
                        Unload6(WaitForm)
                        Call ZZ00_com.com_showMessage("SY01E34", Me.hWnd, PushBtn)
                        .TopRow = i
                        .Row = i
                        .Col = cBUNRUI
                        .ShowCell(i, .Col)
                        Me.Enabled = True
                        '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                        '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        .SetFocus()
                        Exit Function
                    End If

                    If sBunrui = "0" Or sBunrui = "1" Or sBunrui = "2" Then
                        '単価チェック
                        '********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        If sTanka = vbNullString Or sTanka_Zeinuki = vbNullString Or sTax_Tanka = vbNullString Then
                            '********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E36", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cTANKA
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        '数量チェック
                        If sCount = vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E37", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cCOUNT
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                    End If

                    '工賃チェック
                    If sBunrui = "3" Then
                        '********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        If sKoutin = vbNullString Or sKoutin_Zeinuki = vbNullString Or sTax_Koutin = vbNullString Then
                            '********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E39", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cKOUTIN
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        '単価が入力されている場合
                        '********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        If sTanka <> vbNullString Or sTanka_Zeinuki <> vbNullString Or sTax_Tanka <> vbNullString Then
                            '********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E89", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cTANKA
                            .ShowCell(i, cTANKA)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If

                        '数量が入力されている場合
                        If sCount <> vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E90", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cCOUNT
                            .ShowCell(i, cCOUNT)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If

                        'チェックロジック確認用(暫定でｸｲｯｸのメッセージを流用)
                        '単価が入力されている場合
                        If sTanka <> vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("BY01E58", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cTANKA
                            .ShowCell(i, cTANKA)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If

                        '数量が入力されている場合
                        If sCount <> vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("BY01E59", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cCOUNT
                            .ShowCell(i, cCOUNT)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                    End If

                    '登録ABチェック
                    If sBunrui = "4" Or sBunrui = "5" Then
                        '********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        If sTanka = vbNullString Or sTanka_Zeinuki = vbNullString Or sTax_Tanka = vbNullString Then
                            '********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E40", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cTANKA
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        '***************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>***************
                        '数量チェック
                        If sCount = vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E37", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cCOUNT
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        '***************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>***************

                        If sCount <> "1" Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E81", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cCOUNT
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        If sKousu <> vbNullString Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E82", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cKOUSU
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        '********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        If sKoutin <> vbNullString Or sKoutin_Zeinuki <> vbNullString Or sTax_Koutin <> vbNullString Then
                            '********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E83", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cKOUTIN
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        If bKazei = True And sBunrui = "4" Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E84", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cKAZEI
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                        If bKazei = False And sBunrui = "5" Then
                            Unload6(WaitForm)
                            Call ZZ00_com.com_showMessage("SY01E85", Me.hWnd, PushBtn)
                            .TopRow = i
                            .Row = i
                            .Col = cKAZEI
                            .ShowCell(i, .Col)
                            Me.Enabled = True
                            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                            ' MODIFIED esaki
                            ssatSY01.SelectedTab = ssatSY01.TabPages(2)
                            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                            .SetFocus()
                            Exit Function
                        End If
                    End If
                    '********************<<↑↑新規追加終了　2001/12/06　三戸↑↑>>********************
                End If
			Next
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'妥当性チェックを行う
	'不正な項目があった場合、この関数内でエラーメッセージを
	'出力し、関数を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/26                  新規作成
	'--------------------------------------
	Private Function chkItem() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim SaveNum As Decimal '一時退避用（金額／単位）
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		chkItem = FAILURE
		
		If cboArrayD(11).Text = 1 Then
			'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
			'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		ElseIf cboArrayD(11).Text > 1 Then
			'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
			'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		ElseIf cboArrayD(11).Text < 1 Then
			'クレジット支払総額がボーナス支払金額未満の場合、エラーメッセージ
			If imnumArray2(16).Value + imnumArray2(19).Value < (imnumArray2(23).Value * imnumArray2(24).Value) Then
				Unload6(WaitForm)
				Call ZZ00_com.com_showMessage("SY01E49", Me.hWnd, PushBtn)
				'自画面活性
				
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				'imnumArray2(16).SetFocus
				Exit Function
			End If
		End If
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談登録ボタン押下時の処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function rgsRpr() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim SQLWhere As String = "" 'WHERE文
		Dim chkflg As Short 'データ有無チェック
		Dim UpdFlg As Short '更新日付チェックフラグ
		Dim Ret As Short '戻り値

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRpr = FAILURE
		
		'入力チェック
		Ret = fnc_ChkMitumoriTouroku()
		If Ret = FAILURE Then
			Exit Function
		End If
		
		'********************<<↓↓　修正開始　2002/02/21　三戸　↓↓>>********************
		'再計算が行われていない場合、WarningMsg
		If fnc_CalcNum_Change() = False Then
			'********<< 2002/03/20 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			Call ZZ00_com.com_showMessage("SY01I99", Me.hWnd, PushBtn) '----- メッセージ表示
			'********<< 2002/03/20 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			Return WARNING
		End If
		'********************<<↑↑　修正終了　2002/02/21　三戸　↑↑>>********************
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
		
		'登録確認Msg
        If immskArray(0).Text = vbNullString Then '***** ご商談番号が採番されていない場合
            '#### 新規商談登録時 ####
            Call ZZ00_com.com_showMessage("SY01Q12", Me.hWnd, PushBtn) '----- メッセージ出力（確認）
            If PushBtn <> MsgBoxResult.Ok Then '***** ＯＫボタン以外押下時
                Exit Function '----- 処理キャンセル
            End If
        Else '***** ご商談番号が採番されている場合
            '#### 既存商談修正時 ####
            Call ZZ00_com.com_showMessage("SY01QA0", Me.hWnd, PushBtn) '----- メッセージ出力（確認）
            Select Case PushBtn '***** 押下ボタン判定
                Case MsgBoxResult.Yes '***** [はい]・・・・・・現在の見積りを上書きします。
                    '----- 処理続行
                Case MsgBoxResult.No '***** [いいえ]・・・・・新規に見積りを作成します。
                    immskArray(0).Text = vbNullString '----- ご商談番号をクリア
                Case Else '***** [キャンセル]・・・登録を行いません。
                    Exit Function '----- 処理キャンセル
            End Select
        End If

		'上様確認Msg
		If m_CstCD = "" Then '***** お客様が選択されていない場合
			Call ZZ00_com.com_showMessage("SY01Q18", Me.hWnd, PushBtn) '----- メッセージ出力（確認）
			If PushBtn = MsgBoxResult.Ok Then '***** ＯＫボタン押下時
				m_CstCD = "99999999999" '----- お客様コード【上様】
				txtArray(0).Text = "上様" '----- お客様名　　【上様】
			Else '***** ＯＫボタン以外押下時
				Exit Function '----- 処理キャンセル
			End If
		End If
		'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'履歴存在チェック(車両情報)
		'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
		SQLWhere = "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND " & "gds_frmno  = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & " AND " & "del_flg = 0 "
		'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
		
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf m_intWK = WARNING Then
			Exit Function
		End If
		
		'レコードセットクローズ
		Call Rs_Close()
		
		m_GdsUmuFlg = chkflg
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）登録チェック(修理車)
		Ret = ZZ00_com.com_setRgtArea(G_SysDb, cboArrayC(12), Me.hWnd)
		If Ret = 1 Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf Ret = GRETVAL_CANCEL Then
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			Me.Enabled = True '----- 画面の抑止解除
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus()
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Function
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

		'################################
		'#     トランザクション開始      #
		'################################
		Call ShowWaitingForm("登録中です")
		
		G_SysDb.BeginTrans() '----- トランザクション開始
		
		m_BsnStatus = 20
		
		'新規登録／修正の判定
		If immskArray(0).Value = "" Then
			
			'************************
			'*     新規登録処理     *
			'************************
			If rgsAddBsn() = FAILURE Then
				G_SysDb.RollbackTrans() '----- ロールバック
				Unload6(WaitForm)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
			End If
			
		Else
			
			'************************
			'*     既存更新処理     *
			'************************
			'更新日付チェック
			If chkDate(G_SysDb, Recordset, UpdFlg, "TTB_RPRSTD", ByVal6(immskArray(0).Value), m_UpdDate) = FAILURE Then
				G_SysDb.RollbackTrans() '----- ロールバック
				Unload6(WaitForm)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
				
			End If
			If UpdFlg = 1 Then
				Unload6(WaitForm) '----- 実行待ち画面の開放
				Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn) '----- メッセージ表示
				G_SysDb.RollbackTrans() '----- ロールバック
				rgsRpr = WARNING '----- 戻り値設定
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
				
			ElseIf UpdFlg = 2 Then
				Unload6(WaitForm) '----- 実行待ち画面の開放
				Call ZZ00_com.com_showMessage("SY01E72", Me.hWnd, PushBtn) '----- メッセージ表示
				G_SysDb.RollbackTrans() '----- ロールバック
				rgsRpr = WARNING '----- 戻り値設定
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
				
			End If
			
			'レコードセットクローズ
			Call Rs_Close()
			
			'修正処理
			If rgsUPDBsn() = FAILURE Then
				G_SysDb.RollbackTrans() '----- ロールバック
				Unload6(WaitForm)
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Function '----- 処理終了
			End If
			
		End If
		
		G_SysDb.CommitTrans() '----- コミット
		Unload6(WaitForm)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		'################################
		'#     トランザクション終了     #
		'################################
		
		'ボタン設定
		btnNewRgs.Visible = True '----- 新規見積ボタン表示
		btnClear.Visible = False '----- クリアボタン非表示
		
		If m_Rejist <> 2 Then
			Call Sub_Status_Chenge(mCnsMitumori, mCnsMitumori)
		End If
		
		m_ChgText_Flg = NOCHANGED
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'受付押下時の処理を行う
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function rgsRprUke() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim SQLWhere As String = "" 'WHERE文
		Dim chkflg As Short 'データ有無チェック
		Dim UpdFlg As Short '更新日付チェックフラグ
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprUke = FAILURE
		
		'********************<<↓↓　修正開始　2002/02/21　三戸　↓↓>>********************
		'再計算が行われていない場合、WarningMsg
		If fnc_CalcNum_Change() = False Then
			rgsRprUke = WARNING
			'********<< 2002/03/20 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			Call ZZ00_com.com_showMessage("SY01I99", Me.hWnd, PushBtn) '----- メッセージ表示
			'********<< 2002/03/20 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
			Exit Function
		End If
		'********************<<↑↑　修正終了　2002/02/21　三戸　↑↑>>********************
		
		'入力チェック
		Ret = fnc_ChkUketukeTouroku()
		If Ret = FAILURE Then
			Return WARNING
		End If
		
		'受付確認Msg
		Call ZZ00_com.com_showMessage("SY01Q15", Me.hWnd, PushBtn)
		
		If PushBtn = MsgBoxResult.Cancel Then
			Return WARNING
		End If
		
		'履歴存在チェック(車両情報)
		'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
		SQLWhere = "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND " & "gds_frmno  = " & ZZ00_com.com_convSQL(imtxtArray(1).Text) & " AND " & "del_flg = 0 "
		'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
		
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		
		If m_intWK = FAILURE Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf m_intWK = WARNING Then
			Exit Function
		End If
		
		'レコードセットクローズ
		Call Rs_Close()
		
		m_GdsUmuFlg = chkflg
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）登録チェック(修理車)
		Ret = ZZ00_com.com_setRgtArea(G_SysDb, cboArrayC(12), Me.hWnd)
		If Ret = 1 Then
			Call Sub_Yokusi_Change(False)
			Exit Function
		ElseIf Ret = GRETVAL_CANCEL Then
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			Me.Enabled = True '----- 画面の抑止解除
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus()
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Function
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'受付日の入力を促すダイアログ出力...2001/11/15 mindateの指定を削除
		m_StrUketuke = getDate("受付日")
		
		'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
		'受付日が未来日のときはエラーメッセージを出す
		If Format(CDate(m_StrUketuke), "yyyy/MM/dd") > Format(Today, "yyyy/MM/dd") Then
			Call ZZ00_com.com_showMessage("SY01E92", Me.hWnd, PushBtn)
			Exit Function
		End If
		'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

		'受付日とご商談日の相関チェックを行う
		If Chk_UketsukeMitsumoriDate(ByVal6(immskArray(0).Text), CDate6(m_StrUketuke)) = FAILURE Then
			Call ZZ00_com.com_showMessage("SY01E74", Me.hWnd, PushBtn)
			Exit Function
		End If

		'更新日付チェック
		If chkDate(G_SysDb, Recordset, UpdFlg, "TTB_RPRSTD", ByVal6(immskArray(0).Value), m_UpdDate) = FAILURE Then

			Return WARNING
		End If

		If UpdFlg = 1 Then
			rgsRprUke = WARNING
			Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
			Exit Function

		ElseIf UpdFlg = 2 Then
			rgsRprUke = WARNING
			Call ZZ00_com.com_showMessage("SY01E72", Me.hWnd, PushBtn)
			Exit Function

		End If

		Call ShowWaitingForm("登録中です")

		'トランザクション開始
		G_SysDb.BeginTrans()

		m_BsnStatus = 21

		'修正処理
		If fnc_Call_uketuke() = FAILURE Then
			Unload6(WaitForm)
			G_SysDb.RollbackTrans()
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Function
		End If

		'コミットを行う
		G_SysDb.CommitTrans()

		Unload6(WaitForm)

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

		'新規見積ボタンを表示する
		btnNewRgs.Visible = True
		btnClear.Visible = False
		If m_Rejist <> 2 Then
			Call Sub_Status_Chenge(mCnsUketuke, mCnsMitumori)
		End If
		m_ChgText_Flg = NOCHANGED

		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'受付取消時の処理を行う
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'返り値　　　　成功：1　失敗：0
	'履歴
	'           2001/10/16                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function rgsRprUkeTK() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim SQLWhere As String = "" 'WHERE文
		Dim chkflg As Short 'データ有無チェック
		Dim UpdFlg As Short '更新日付チェックフラグ
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprUkeTK = FAILURE
		
		'変更がない時、MSG
		If (fnc_Num_Change() = True) And (fnc_Text_Change() = True) Then
			Call ZZ00_com.com_showMessage("SY01Q17", Me.hWnd, PushBtn, "受付", "見積")

			'変更あるとき、MSG
		Else
			Call ZZ00_com.com_showMessage("SY01Q59", Me.hWnd, PushBtn, "見積")
			
		End If
		'取消確認Msg

		If PushBtn = MsgBoxResult.Cancel Then '「ｷｬﾝｾﾙ」ボタンクリック
			Exit Function
		End If

		'更新日付チェック
		If chkDate(G_SysDb, Recordset, UpdFlg, "TTB_RPRSTD", ByVal6(immskArray(0).Value), m_UpdDate) = FAILURE Then
			G_SysDb.RollbackTrans()
			Exit Function
		End If
		If UpdFlg <> 0 Then
			G_SysDb.RollbackTrans()
			Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn)
			Exit Function
		End If

		'トランザクション開始
		G_SysDb.BeginTrans()
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'修正処理
		If fnc_UkeTukeT() = FAILURE Then
			G_SysDb.RollbackTrans()
			Exit Function
		End If

		'コミットを行う
		G_SysDb.CommitTrans()
		
		'新規見積ボタンを表示する
		btnNewRgs.Visible = True
		btnClear.Visible = False

		m_ChgText_Flg = NOCHANGED
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談登録で新規登録の場合の処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.00対応(調整項目3)
	'           2005/01/28                  修正 SAGARA Ver4.00対応(調整項目3)
	'--------------------------------------
	Private Function rgsAddBsn() As Short
		
		Dim NewBsn_cd As String = "" '通番された商談番号
		Dim Sysdate As String = "" 'システム日付
		Dim PushBtn As Short '押下ボタン番号
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsAddBsn = FAILURE
		
		'システム日付取得
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")
		
		'通番管理更新関数
		If updMngNo(G_SysDb, NewBsn_cd, CDate6(Sysdate)) = FAILURE Then
			Exit Function
		End If
		
		NewBsn_cd = "R" & NewBsn_cd
		
		'********************<<↓↓　新規追加開始　2002/02/19　三戸↓↓>>********************
		'ご商談番号出力
        immskArray(0).Text = NewBsn_cd
		'********************<<↑↑　新規追加終了　2002/02/19　三戸↑↑>>********************
		
		'修理商談追加
		If rgsRprBsn(NewBsn_cd, Sysdate) = FAILURE Then
			Exit Function
		End If
		'修理商談明細追加
		If rgsRprBsnD(NewBsn_cd, Sysdate) = FAILURE Then
			Exit Function
		End If
		
        If imdatArray(0).Value Is Nothing Then
            BsnDate = 0
        Else
            BsnDate = Format6(imdatArray(0).Value, "yyyy/mm/dd")
        End If
		
		If m_GdsUmuFlg = 0 Then 'データなし
			
			If m_CstCD <> "99999999999" Then
				
				'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'接触内容作成
				CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
				'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
				'シングルクォートを空文字に変換
				CntCause = Replace(CntCause, "'", "")
				
				'接触履歴追加
				If rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, NewBsn_cd, CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
			End If
			
		Else 'データあり
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'お客様ｺｰﾄﾞが｢上様｣の場合は接触履歴を作成しない
			If m_CstCD <> "99999999999" Then
				
				CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
				
				'シングルクォートを空文字に変換
				CntCause = Replace(CntCause, "'", "")
				
				'接触履歴追加
				If rgsCntHst(G_SysDb, Recordset, m_CstCD, CDate6(BsnDate), CntCause, NewBsn_cd, CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
			End If
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			If cboArrayC(3).Text = "" Then '機種が""の場合は"-"をいれない
				Mdltypnm = cboArrayC(4).Text
			ElseIf cboArrayC(4).Text = "" Then 'タイプが""の場合は"-"をいれない
				Mdltypnm = cboArrayC(3).Text
			Else
				'********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				'機種とタイプのあいだを半角スペースで結合する
				Mdltypnm = cboArrayC(3).Text & " " & cboArrayC(4).Text
				'********<< 2005/01/28 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			End If
			
			'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
			'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
			'********<< 2002/07/11 NAGAI EDIT-START 故障対応（故障番号：HSY20-0004） >>********
			GdsHst = Trim(cboArrayC(9).Text)
			'********<< 2002/07/11 NAGAI EDIT-E N D 故障対応（故障番号：HSY20-0004） >>********
			
			'車両履歴追加
            If rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, NewBsn_cd, "1", CStr(m_BsnStatus), CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
			
		End If
		
		'ご商談番号出力
        immskArray(0).Text = NewBsn_cd
		m_Bsncd = NewBsn_cd
		
		'更新日付
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談ＴＢＬへのＩＮＳＥＲＴ処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/23                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function rgsRprBsn(ByRef NewBsncd As String, ByRef Sysdate As String) As Short
		
		Dim SqlCommand As String = "" '----- SQL文
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- 戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprBsn = FAILURE
		
		'SQL作成
		SqlCommand = "INSERT INTO TTB_RPRSTD VALUES ("
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(NewBsncd) & "," '----- 01 ご商談番号
		SqlCommand &= "'0'," '----- 02 クイックコード
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(20) & "," '----- 03 ステータスコード
        If imdatArray(0).Value Is Nothing Then
            SqlCommand &= "Null, " '----- 04 見積日（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(0).Value, "YYYY/MM/DD") & "', " '----- 04 見積日
        End If
        If imdatArray(1).Value Is Nothing Then
            SqlCommand &= "Null, " '----- 05 有効期限（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(1).Value, "YYYY/MM/DD") & "', " '----- 05 有効期限
        End If
		SqlCommand &= "NULL," '----- 06 受付年月日
		SqlCommand &= "NULL," '----- 07 売上年月日
		SqlCommand &= "NULL," '----- 08 月締年月日
		If cboArrayD(0).Text = "" Then
			SqlCommand &= "NULL," '----- 09 担当者コード（Null）
		Else
            SqlCommand = SqlCommand & cboArrayD(0).Tag(cboArrayD(0).SelectedIndex) & "," '----- 09 担当者コード
		End If
		SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(m_CstCD) & "," '----- 10 お客様コード
		If cboArrayD(8).Text = "" Then
			SqlCommand &= "NULL," '----- 11 修理区分コード（Null）
		Else
            SqlCommand = SqlCommand & cboArrayD(8).Tag(cboArrayD(8).SelectedIndex) & "," '----- 11 修理区分コード
		End If
		If cboArrayC(9).Text = vbNullString Then
			SqlCommand &= "Null," '----- 12 修理内容（Null）
		Else
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(9).Text) & "," '----- 12 修理内容
		End If
		'商品区分CD
		With cboArrayD(1)
			If .Text = "" Then
				SqlCommand &= "NULL,"
			Else
                SqlCommand = SqlCommand & .Tag(.SelectedIndex) & ","
			End If
		End With
		If cboArrayD(2).Text = "" Then
			SqlCommand &= "NULL," '----- 13 メーカーコード（Null）
		Else
            SqlCommand = SqlCommand & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & "," '----- 13 メーカーコード
		End If
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(3).Text) & "," '----- 14 機種
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(4).Text) & "," '----- 15 タイプ
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(5).Text) & "," '----- 16 カラー
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(6).Text) & "," '----- 17 年式
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(txtSyanai(0).Text) & "," '----- 18 社内機種
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(txtSyanai(1).Text) & "," '----- 19 社内タイプ
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(txtSyanai(2).Text) & "," '----- 20 ＨＥＳ名
        If imnumArray1(0).Text = "" Then
            SqlCommand &= "Null, " '----- 21 排気量（Null）
        Else
            SqlCommand = SqlCommand & imnumArray1(0).Value & ", " '----- 21 排気量
        End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		If cboArrayC(12).Text = "" Then
			SqlCommand &= "NULL," '----- 22 登録地区（地区）（Null）
		Else
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(cboArrayC(12).Text) & "," '----- 22 登録地区（地区）
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(6).Text) & "," '----- 23 登録地区（かな）
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(7).Text) & "," '----- 24 登録地区（番号）
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(0).Text) & "," '----- 25 フレームナンバーＨＥＡＤ
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(1).Text) & "," '----- 26 フレームナンバー
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(m_EngnoHed) & "," '----- 27 エンジンナンバーＨＥＡＤ
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(m_Engno) & "," '----- 28 エンジンナンバー
        If imdatArray(2).Value Is Nothing Then
            SqlCommand &= "NULL," '----- 29 初年度登録年月日（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(2).Value, "YYYY/MM/DD") & "', " '----- 29 初年度登録年月日
        End If
        If imnumArray1(2).Text = "" Then
            SqlCommand &= "Null, " '----- 30 走行距離（Null）
        Else
            SqlCommand = SqlCommand & imnumArray1(2).Value & ", " '----- 30 走行距離
        End If
        If imdatArray(5).Value Is Nothing Then
            SqlCommand &= "NULL," '----- 31 納車予定日（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(5).Value, "YYYY/MM/DD") & "', " '----- 31 納車予定日
        End If
        If imdatArray(4).Value Is Nothing Then
            SqlCommand &= "NULL," '----- 32 車検期限（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(4).Value, "YYYY/MM/DD") & "', " '----- 32 車検期限
        End If
        If imdatArray(6).Value Is Nothing Then
            SqlCommand &= "NULL," '----- 33 次回点検日（Null）
        Else
            SqlCommand = SqlCommand & "'" & Format6(imdatArray(6).Value, "YYYY/MM/DD") & "', " '----- 33 次回点検日
        End If
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(0).Value)) & "," '----- 34 請求額
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(11).Value)) & "," '----- 35 課税合計(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(2).Value)) & "," '----- 36 非課税合計
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(3).Value)) & "," '----- 37 消費税
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(4).Value)) & "," '----- 38 部品代(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(5).Value)) & "," '----- 39 用品代(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(6).Value)) & "," '----- 40 油脂代(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(7).Value)) & "," '----- 41 工賃(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(8).Value)) & "," '----- 42 部用品合計（課税）(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(9).Value)) & "," '----- 43 登録諸費用（課税）(税抜)
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(35).Value)) & "," '----- 44 調整額(税抜)
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(12).Value)) & "," '----- 45 部用品合計（非課税）
        SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(13).Value)) & "," '----- 46 登録諸費用（非課税）
		SqlCommand = SqlCommand & chkArray(3).Value & "," '----- 47 車検証
		SqlCommand = SqlCommand & chkArray(4).Value & "," '----- 48 保証書
		SqlCommand = SqlCommand & chkArray(5).Value & "," '----- 49 ヘルメット
		
		SqlCommand = SqlCommand & chkArray(6).Value & "," '----- 50 自由設定１区分
		If chkArray(6).Value = 1 Then
            SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(3).Text) & "," '----- 51 自由設定１内容
		Else
			SqlCommand &= "NULL,"
		End If
		
		SqlCommand = SqlCommand & chkArray(7).Value & "," '----- 52 自由設定２区分
		
		If chkArray(7).Value = 1 Then
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(4).Text) & "," '----- 53 自由設定２内容
		Else
			SqlCommand &= "NULL,"
		End If
		
		SqlCommand &= "0," '----- 54 決済＿現金
		SqlCommand &= "0," '----- 55 決済＿下取車
		SqlCommand &= "0," '----- 56 決済＿カード
		SqlCommand &= "0," '----- 57 決済＿分割手数料
		SqlCommand = SqlCommand & chkArray(0).Value & "," '----- 58 現金区分
		
		'********<< 2005/01/07 FUJISAKU EDIT-START 既存バグ対応 >>********
		If chkArray(0).Value = 1 Then
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(15).Value)) & "," '----- 59 現金金額
		Else
			SqlCommand &= "0," '----- 59 現金金額
		End If
		
		SqlCommand = SqlCommand & chkArray(1).Value & "," '----- 60 クレジット区分
		If chkArray(1).Value = 1 Then
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(16).Value)) & "," '----- 61 クレジット金額
		Else
			SqlCommand &= "0," '----- 61 クレジット金額
		End If
		
		SqlCommand = SqlCommand & chkArray(2).Value & "," '----- 62 その他区分
		If chkArray(2).Value = 1 Then
			SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(2).Text) & "," '----- 63 その他内容
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(17).Value)) & "," '----- 64 その他金額
		Else
			SqlCommand &= "NULL," '----- 63 その他内容
			SqlCommand &= "0," '----- 64 その他金額
		End If
		
		'********<< 2005/01/07 FUJISAKU EDIT-E N D             >>********
		
		If chkArray(1).Value = 1 Then
			If cboArrayD(10).Text = "" Then
				SqlCommand &= "NULL," '----- 65 クレジット会社コード（Null）
			Else
                SqlCommand = SqlCommand & cboArrayD(10).Tag(cboArrayD(10).SelectedIndex) & "," '----- 65 クレジット会社コード
			End If
			If cboArrayD(11).Text = "" Then
				SqlCommand &= "NULL," '----- 66 支払回数（Null）
			Else
				SqlCommand = SqlCommand & cboArrayD(11).Text & "," '----- 66 支払回数
			End If
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(19).Value)) & "," '----- 67 分割手数料
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(20).Value)) & "," '----- 68 初回金額
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(21).Value)) & "," '----- 69 ２回以降金額
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(22).Value)) & "," '----- 70 ２回以降回数
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(23).Value)) & "," '----- 71 ボーナス金額
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(24).Value)) & "," '----- 72 ボーナス回数
		Else
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
		End If
		SqlCommand = SqlCommand & ZZ00_com.com_convSQL(imtxtArray(5).Text) & "," '----- 73 メモ
		SqlCommand &= "0," '----- 74 削除フラグ
		SqlCommand = SqlCommand & "#" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "#, " '----- 75 最終更新日時
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		If chkArray(1).Value = 1 Then
            SqlCommand = SqlCommand & NumChang(ByVal6(imnumArray2(18).Value)) & ", " '----- 76 クレジット利率
            If cboArrayD(3).SelectedIndex <= 0 Then
                SqlCommand &= "NULL,"
            Else
                SqlCommand = SqlCommand & cboArrayD(3).Tag(cboArrayD(3).SelectedIndex) & "," '----- 77 利率区分
            End If
		Else
			SqlCommand &= "NULL,"
			SqlCommand &= "NULL,"
		End If

		SqlCommand = SqlCommand & m_curTaxTaxAmt & "," '----- 78 消費税額(課税対象合計)
		SqlCommand = SqlCommand & m_curTaxParts & "," '----- 79 消費税額(部品代)
		SqlCommand = SqlCommand & m_curTaxItem & "," '----- 80 消費税額(用品代)
		SqlCommand = SqlCommand & m_curTaxOil & "," '----- 81 消費税額(油脂代)
		SqlCommand = SqlCommand & m_curTaxLcharge & "," '----- 82 消費税額(工賃計)
		SqlCommand = SqlCommand & m_curTaxPartsItem & "," '----- 83 消費税額(部用品合計(課税))
		SqlCommand = SqlCommand & m_curTaxGdsExpstx & "," '----- 84 消費税額(登録諸費用(課税))
		SqlCommand = SqlCommand & m_curTaxRprDsct & ")" '----- 85 消費税額(調整額(課税))

		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		'エラー判定
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn, CurID, "rgsRprBsn", CStr(Ret), "新規登録レコードセット作成エラー")
				Case 3 'その他エラー
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "rgsRprBsn", CStr(Ret), "新規登録レコードセット作成エラー")
					Call Sub_Status_Chenge(mCnsYokusi, mCnsMitumori)
					Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			End Select
			
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談ＴＢＬへのＵＰＤＡＴＥ処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'--------------------------------------
	Private Function rgsRprBsnD(ByRef NewBsncd As String, ByRef Sysdate As String) As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsRprBsnD = FAILURE
		
		If immskArray(0).Value <> "" Then
			'=== 本DB物理削除 ===
			If delSysDB() = FAILURE Then
				Exit Function
			End If
		End If
		'=== 本DBへ新規追加 ===
		If rgsSysDb(NewBsncd, Sysdate) = FAILURE Then
			Exit Function
		End If
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'システムＤＢの修理商談明細ＴＢＬから対象商談に紐付く
	'明細を物理削除する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/24                  新規作成
	'--------------------------------------
	Private Function delSysDB() As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Errcd As Integer 'Err.no
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		delSysDB = FAILURE
		
		SqlCommand = "DELETE FROM DTB_RPRSTDDTL " & "WHERE bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value) & ""
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'ロックエラー
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "delSysDB")
				Case 3 'その他エラー
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delSysDB", CStr(Ret), "システムDB削除レコードセット作成エラー")
					Call Sub_Yokusi_Change(False)
			End Select
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'システムＤＢの修理商談明細ＴＢＬに作業ＤＢの修理商談
	'明細ＴＢＬ上の登録対象となるデータを全てＩＮＳＥＲＴする
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/24                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function rgsSysDb(ByRef NewBsncd As String, ByRef Sysdate As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Cnt As Integer '表示順番用
		Dim Ret As Short '戻り値
		Dim i As Short 'カウンタ
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsSysDb = FAILURE
		
		With grdRprBsnD
			
			For i = .FixedRows To .Rows - 1
				
				If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString Then
					
					SqlCommand = "INSERT INTO DTB_RPRSTDDTL  VALUES("
					SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(NewBsncd) & "," '----- 01 ご商談番号
					SqlCommand = SqlCommand & "" & ZZ00_com.com_convSQL(NumChang(ByVal6(.TextMatrix(i, cBUNRUI)))) & "," '----- 02 分類コード
					
					'作業区分コード
					If .TextMatrix(i, cSAGYOU) = vbNullString Then '----- 04 整備内容                                             '----- 05 部品番号
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cSAGYOU) & ", "
					End If
					
					'整備内容
					'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
					If .TextMatrix(i, cSEIBI_NAIYOU) = vbNullString Then '----- 04 整備内容
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.TextMatrix(i, cSEIBI_NAIYOU)) & ", "
					End If
					'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
					
					'部品番号
					'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
					If .TextMatrix(i, cBUHIN_NO) = vbNullString Then '----- 05 部品番号
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & ZZ00_com.com_convSQL(.TextMatrix(i, cBUHIN_NO)) & ", "
					End If
					'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********

					'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					'単価                                                                                          '----- 06 単価
					If .TextMatrix(i, cTANKA_ZEINUKI) = vbNullString Then '----- 06 単価
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cTANKA_ZEINUKI) & ", "
					End If
					
					'数量
					If .TextMatrix(i, cCOUNT) = vbNullString Then '----- 07 数量
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cCOUNT) & ", " '----- 07 数量
					End If
					
					'金額
					If .TextMatrix(i, cTANKA_ZEINUKI) = vbNullString Or .TextMatrix(i, cCOUNT) = vbNullString Then '----- 08 金額
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & CStr(Fix(CDec(.TextMatrix(i, cTANKA_ZEINUKI)) * CDec(.TextMatrix(i, cCOUNT)))) & ", " '----- 08 金額（Null）
					End If
					
					'工数
					If .TextMatrix(i, cKOUSU) = vbNullString Then '----- 09 工数（Null）
						SqlCommand &= "NULL, "
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cKOUSU) & ", " '----- 09 工数
					End If
					
					'工賃
					If .TextMatrix(i, cKOUTIN_ZEINUKI) = vbNullString Then
						SqlCommand &= "NULL, " '----- 10 工賃（Null）
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cKOUTIN_ZEINUKI) & ", " '----- 10 工賃
					End If

					'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					
					'***************<<↓↓　故障修正開始　2001/12/01　三戸　↓↓>>***************
					'課税非課税区分コード
					If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, cKAZEI) = VSFlex7.CellCheckedSettings.flexChecked Then
						SqlCommand = SqlCommand & "-1," '----- 11 非課税
					Else
						SqlCommand &= "0," '----- 11 課税
					End If
					'***************<<↑↑　故障修正終了　2001/12/01　三戸　↑↑>>***************
					
					SqlCommand = SqlCommand & i & "," '----- 12 表示順番
					SqlCommand &= "0," '----- 13 削除フラグ

					'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					
					SqlCommand = SqlCommand & "'" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "'," '----- 14 最終更新日時
					
					'消費税額(単価)
					If .TextMatrix(i, cTAX_TANKA) = vbNullString Then
						SqlCommand &= "NULL, " '----- 15 消費税額(単価)（Null）
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cTAX_TANKA) & ", " '----- 15 消費税額(単価)
					End If
					'消費税額(工賃)
					If .TextMatrix(i, cTAX_KOUTIN) = vbNullString Then
						SqlCommand &= "NULL) " '----- 16 消費税額(工賃)（Null）
					Else
						SqlCommand = SqlCommand & .TextMatrix(i, cTAX_KOUTIN) & ") " '----- 16 消費税額(工賃)
					End If

					'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
					
					'レコードセットのオープン
					Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
					
					If (Ret <> 0) And (Ret <> 1) Then
						Select Case Ret
							Case 2
								Unload6(WaitForm)
								Call ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn, CurID, "rgsSysDB", CStr(Ret), "明細登録レコードセット作成エラー")
							Case 3 'その他エラー
								Unload6(WaitForm)
								Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "rgsSysDB", CStr(Ret), "明細登録レコードセット作成エラー")
								Call Sub_Yokusi_Change(False)
						End Select
						Exit Function
					End If
				End If
			Next
		End With
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談登録で修正の場合の処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2004/12/17                  SAGARA Ver4.0対応(調整項目3)
	'           2005/01/28                  修正 SAGARA Ver4.00対応(調整項目3)
	'--------------------------------------
	Private Function rgsUPDBsn() As Short
		
		Dim Sysdate As String = "" 'システム日付
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		Dim SqlString As String = ""
		Dim objRecordset As ADODB.RecordSet
		Dim RetVal As Short
		Dim PushBtn As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		rgsUPDBsn = FAILURE
		
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")
        m_Bsncd = immskArray(0).Text
		
		'修理商談更新
		If updRprBsn(Sysdate) = FAILURE Then
			Exit Function
		End If
		'修理商談明細更新
		If rgsRprBsnD(m_Bsncd, Sysdate) = FAILURE Then
			Exit Function
		End If
		
        If imdatArray(0).Value Is Nothing Then
            BsnDate = 0
        Else
            BsnDate = Format6(imdatArray(0).Value, "yyyy/mm/dd")
        End If
		
		If cboArrayD(8).Text = "" Then '修理区分が""の場合は"　"をいれない
			CntCause = cboArrayC(9).Text
		ElseIf cboArrayC(9).Text = "" Then '修理内容が""の場合は"　"をいれない
			CntCause = cboArrayD(8).Text
		Else
			CntCause = cboArrayD(8).Text & "　" & cboArrayC(9).Text
		End If
		
		If cboArrayC(3).Text = "" Then '機種が""の場合は"-"をいれない
			Mdltypnm = cboArrayC(4).Text
		ElseIf cboArrayC(4).Text = "" Then 'タイプが""の場合は"-"をいれない
			Mdltypnm = cboArrayC(3).Text
		Else
			'********<< 2005/01/28 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'機種とタイプのあいだを半角スペースで結合する
			Mdltypnm = cboArrayC(3).Text & " " & cboArrayC(4).Text
			'********<< 2005/01/28 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
		End If
		
		'シングルクォートを空文字に変換
		CntCause = Replace(CntCause, "'", "")
		Mdltypnm = Replace(Mdltypnm, "'", "")
		GdsHst = Replace(cboArrayC(9).Text, "'", "")
		
		If (m_GdsHstUmuFlg = 0) And (m_GdsUmuFlg = 0) Then '車両なし　→　車両なし
			
			'お客様が上様以外のときは接触履歴を更新
			If m_CstCD <> "99999999999" Then
				'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
				
				'接触履歴レコード作成／更新
				If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
				'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
				
			End If
			
		ElseIf (m_GdsHstUmuFlg = 0) And (m_GdsUmuFlg <> 0) Then '車両なし　→　車両あり
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'お客様が上様以外のときは接触履歴を更新
			If m_CstCD <> "99999999999" Then
				'接触履歴レコード作成／更新
				If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
			End If
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			'車両履歴追加
            If rgsGdsHst(G_SysDb, Recordset, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
		ElseIf (m_GdsHstUmuFlg <> 0) And (m_GdsUmuFlg = 0) Then '車両あり　→　車両なし
			'車両履歴削除
			If delTBL(G_SysDb, "HTB_GDSHST") = FAILURE Then
				Exit Function
			End If
			
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'お客様が上様以外のときは接触履歴を更新
			If m_CstCD <> "99999999999" Then
				'接触履歴レコード作成／更新
				If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
			End If
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			m_GdsUmuFlg = 0
			m_GdsHstUmuFlg = 0
			
		ElseIf (m_GdsHstUmuFlg <> 0) And (m_GdsUmuFlg <> 0) Then '車両あり　→　車両あり
			'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
			'お客様が上様以外のときは接触履歴を更新
			If m_CstCD <> "99999999999" Then
				'接触履歴レコード作成／更新
				If MakeRecCntHst(G_SysDb, m_CstCD, CDate6(BsnDate), CntCause, ByVal6(immskArray(0).Value), m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
					Exit Function
				End If
			End If
			'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
			
			'車両履歴更新
            If updGdsHst(G_SysDb, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), CDate6(BsnDate), Mdltypnm, CInt(NumChang(ByVal6(imnumArray1(2).Text))), ByVal6(cboArrayD(8).Text), GdsHst, ByVal6(immskArray(0).Value), "1", m_BsnStatus, CDate6(Sysdate)) = FAILURE Then
                Exit Function
            End If
			m_FrmnoHed = imtxtArray(0).Text
			m_Frmno = imtxtArray(1).Text
			m_GdsHstUmuFlg = 1
		End If
		
		'更新日付
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談受付のDB更新処理を呼ぶ
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function fnc_Call_uketuke() As Short
		
		Dim Sysdate As String = "" 'システム日付
		Dim BsnDate As String = "" 'ご商談日
		Dim CntCause As String = "" '接触内容
		Dim Mdltypnm As String = "" '機種タイプ名
		Dim GdsHst As String = "" '履歴内容
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_Call_uketuke = FAILURE
		
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")
		
		'修理商談更新
		If updRprBsn(Sysdate) = FAILURE Then
			Exit Function
		End If
		'修理商談明細更新
		If rgsRprBsnD(m_Bsncd, Sysdate) = FAILURE Then
			Exit Function
		End If
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'履歴テーブルに新規追加
		If fnc_History_INS(Sysdate) = FAILURE Then '***** 処理ＮＧの場合
			Exit Function '----- 処理終了
		End If
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'更新日付
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談登録で取消修正の処理を呼ぶ。
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2004/12/17                  修正 SAGARA Ver4.0対応(調整項目3)
	'--------------------------------------
	Private Function fnc_UkeTukeT() As Short
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim intJudge As Short '更新する履歴TBL判断
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		Dim Sysdate As String = "" 'システム日付
		Dim BsnDate As String = "" 'ご商談日
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_UkeTukeT = FAILURE
		
		Sysdate = Format6(Now, "YYYY/MM/DD hh:mm:ss")
		
		'修理商談更新
		If fnc_TKsyori(Sysdate) = FAILURE Then
			Exit Function
		End If
		
		'********<< 2004/12/17 SAGARA EDIT-START Ver4.0対応（調整項目３：最終接触日検索） >>********
		'履歴判定関数
		If fnc_Judge_History(1, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			Exit Function '----- 処理終了
		End If
		
		'履歴ＴＢＬのキャンセル履歴追加
		If fnc_Cancel_History(Sysdate, intJudge) = FAILURE Then '***** 処理ＮＧの場合
			Exit Function '----- 処理終了
		End If
		'********<< 2004/12/17 SAGARA EDIT-END   Ver4.0対応（調整項目３：最終接触日検索） >>********
		
		'更新日付
		m_UpdDate = Sysdate
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'修理商談ＴＢＬＵＰＤＡＴＥ処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function updRprBsn(ByRef Sysdate As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Errcd As Integer 'Err.no
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		updRprBsn = FAILURE
		
		If m_BsnStatus = "20" Then
			'SQL作成
			SqlCommand = "UPDATE TTB_RPRSTD SET "
			SqlCommand &= "rpr_qcktypecd = '0', " '----- 02 修理クイック区分コード
			SqlCommand &= "bsn_statcd = '20', " '----- 03 商談ステータスコード
		ElseIf m_BsnStatus = "21" Then
			'SQL作成
			SqlCommand = "UPDATE TTB_RPRSTD SET "
			SqlCommand &= "rpr_qcktypecd = '0', " '----- 02 修理クイック区分コード
			SqlCommand &= "bsn_statcd = '21', " '----- 03 商談ステータスコード
		End If
		If m_BsnStatus = "20" Then
            If imdatArray(0).Value Is Nothing Then
                SqlCommand &= "rpr_estdate = Null, " '----- 04 見積年月日（Null）
            Else
                SqlCommand = SqlCommand & "rpr_estdate = #" & Format6(imdatArray(0).Value, "YYYY/MM/DD") & "#, " '----- 04 見積年月日（Null）
            End If
			SqlCommand &= "rpr_sbcdate = Null, " '----- 06 受付年月日
			
		ElseIf m_BsnStatus = "21" Then
			If IsNull6(m_StrUketuke) = True Then
				SqlCommand &= "rpr_sbcdate = Null, " '----- 06 受付年月日（Null）
			Else
				SqlCommand = SqlCommand & "rpr_sbcdate = #" & Format6(m_StrUketuke, "YYYY/MM/DD") & "#, " '----- 06 受付年月日
			End If
			
		End If
        If imdatArray(1).Value Is Nothing Then
            SqlCommand &= "rpr_estlmt = Null, " '----- 05 見積有効期限（Null）
        Else
            SqlCommand = SqlCommand & "rpr_estlmt = #" & Format6(imdatArray(1).Value, "YYYY/MM/DD") & "#, " '----- 05 見積有効期限
        End If
		SqlCommand &= "rpr_selldate = NULL, " '----- 07 売上年月日（Null）
		SqlCommand &= "rpr_totaldate = NULL, " '----- 08 月締年月日（Null）
		If cboArrayD(0).Text = "" Then
			SqlCommand &= "pic_cd = NULL, " '----- 09 担当者コード（Null）
		Else
            SqlCommand = SqlCommand & "pic_cd = " & cboArrayD(0).Tag(cboArrayD(0).SelectedIndex) & ", " '----- 09 担当者コード
		End If
		SqlCommand = SqlCommand & "cst_cd = " & ZZ00_com.com_convSQL(m_CstCD) & ", " '----- 10 お客様コード
		If cboArrayD(8).Text = "" Then
			SqlCommand &= "rpr_typecd = NULL, " '----- 11 修理区分コード（Null）
		Else
            SqlCommand = SqlCommand & "rpr_typecd = " & cboArrayD(8).Tag(cboArrayD(8).SelectedIndex) & ", " '----- 11 修理区分コード
		End If
		SqlCommand = SqlCommand & "rpr_usedcd = " & ZZ00_com.com_convSQL(cboArrayC(9).Text) & ", " '----- 12 修理内容
		'商品区分CD
		If cboArrayD(1).Text = "" Then
			SqlCommand &= "gds_grpcd = NULL, "
		Else
            SqlCommand = SqlCommand & "gds_grpcd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ", "
		End If
		If cboArrayD(2).Text = "" Then
			SqlCommand &= "make_cd = NULL, " '----- 13 メーカーコード（Null）
		Else
            SqlCommand = SqlCommand & "make_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ", " '----- 13 メーカーコード
		End If
		SqlCommand = SqlCommand & "gds_model = " & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ", " '----- 14 商品機種
		SqlCommand = SqlCommand & "gds_type = " & ZZ00_com.com_convSQL(cboArrayC(4).Text) & ", " '----- 15 商品タイプ
		SqlCommand = SqlCommand & "gds_clr = " & ZZ00_com.com_convSQL(cboArrayC(5).Text) & ", " '----- 16 商品カラー
		SqlCommand = SqlCommand & "gds_year = " & ZZ00_com.com_convSQL(cboArrayC(6).Text) & ", " '----- 17 年式
		SqlCommand = SqlCommand & "hm_model = " & ZZ00_com.com_convSQL(txtSyanai(0).Text) & ", " '----- 18 社内機種
		SqlCommand = SqlCommand & "hm_type = " & ZZ00_com.com_convSQL(txtSyanai(1).Text) & ", " '----- 19 社内タイプ
		SqlCommand = SqlCommand & "hm_hes = " & ZZ00_com.com_convSQL(txtSyanai(2).Text) & ", " '----- 20 ＨＥＳ名
        If imnumArray1(0).Text = "" Then
            SqlCommand &= "gds_ted = Null, " '----- 21 排気量（Null）
        Else
            SqlCommand = SqlCommand & "gds_ted = " & imnumArray1(0).Value & ", " '----- 21 排気量
        End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		If cboArrayC(12).Text = "" Then
			SqlCommand &= "gds_rgtarea = NULL, " '----- 22 登録番号（地区）（Null）
		Else
			SqlCommand = SqlCommand & "gds_rgtarea = " & ZZ00_com.com_convSQL(cboArrayC(12).Text) & ", " '----- 22 登録番号（地区）
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		SqlCommand = SqlCommand & "gds_rgtkana = " & ZZ00_com.com_convSQL(imtxtArray(6).Text) & ", " '----- 23 登録番号（かな）
		SqlCommand = SqlCommand & "gds_rgtno = " & ZZ00_com.com_convSQL(imtxtArray(7).Text) & ", " '----- 24 登録番号（番号）
		
		'フレームNoHEAD
		SqlCommand = SqlCommand & "gds_frmhed = " & ZZ00_com.com_convSQL(imtxtArray(0).Text) & ", " '----- 25 フレームナンバーＨＥＡＤ
		'フレームNo
		SqlCommand = SqlCommand & "gds_frmno=" & ZZ00_com.com_convSQL(imtxtArray(1).Text) & ","
		'エンジンNoHEAD
		SqlCommand = SqlCommand & "gds_enghed=" & ZZ00_com.com_convSQL(m_EngnoHed) & ","
		'エンジンNo
		SqlCommand = SqlCommand & "gds_engno=" & ZZ00_com.com_convSQL(m_Engno) & ","
		'初年度年月日
        SqlCommand = SqlCommand & "gds_rgtfstdate=" & IIf(CShort(imdatArray(2).Value Is Nothing), "Null", "'" & Format6(imdatArray(2).Value, "YYYY/MM/DD") & "'") & ","
		'走行距離
        If imnumArray1(2).Text = "" Then
            SqlCommand &= "gds_mirage = Null, " '----- 走行距離（Null）
        Else
            SqlCommand = SqlCommand & "gds_mirage = " & imnumArray1(2).Value & ", " '----- 走行距離
        End If
		'納車予定日
        SqlCommand = SqlCommand & "dlvdate=" & IIf(CShort(imdatArray(5).Value Is Nothing), "Null", "'" & Format6(imdatArray(5).Value, "YYYY/MM/DD") & "'") & ","
		'車検期限
        SqlCommand = SqlCommand & "gds_motlmt=" & IIf(CShort(imdatArray(4).Value Is Nothing), "Null", "'" & Format6(imdatArray(4).Value, "YYYY/MM/DD") & "'") & ","
		'次回点検日
        SqlCommand = SqlCommand & "gds_chkdate=" & IIf(CShort(imdatArray(6).Value Is Nothing), "Null", "'" & Format6(imdatArray(6).Value, "YYYY/MM/DD") & "'") & ","
		'請求額
        SqlCommand = SqlCommand & "bill_amt=" & NumChang(ByVal6(imnumArray2(0).Value)) & ","
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'課税対象合計(税抜)
        SqlCommand = SqlCommand & "tax_amt=" & NumChang(ByVal6(imnumArray2(11).Value)) & ","
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'非課税対象合計
        SqlCommand = SqlCommand & "notx_amt=" & NumChang(ByVal6(imnumArray2(2).Value)) & ","
		'消費税
        SqlCommand = SqlCommand & "tax=" & NumChang(ByVal6(imnumArray2(3).Value)) & ","
		'部品代
        SqlCommand = SqlCommand & "parts=" & NumChang(ByVal6(imnumArray2(4).Value)) & ","
		'用品代
        SqlCommand = SqlCommand & "item=" & NumChang(ByVal6(imnumArray2(5).Value)) & ","
		'油脂代
        SqlCommand = SqlCommand & "oil=" & NumChang(ByVal6(imnumArray2(6).Value)) & ","
		'工賃
        SqlCommand = SqlCommand & "lcharge=" & NumChang(ByVal6(imnumArray2(7).Value)) & ","
		'部用品合計（課税）
        SqlCommand = SqlCommand & "parts_tax=" & NumChang(ByVal6(imnumArray2(8).Value)) & ","
		'登録諸費用（課税）
        SqlCommand = SqlCommand & "gds_expstx_tax=" & NumChang(ByVal6(imnumArray2(9).Value)) & ","
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'調整額(税抜)
        SqlCommand = SqlCommand & "rpr_dsct=" & NumChang(ByVal6(imnumArray2(35).Value)) & ","
		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'部用品合計（非課税）
        SqlCommand = SqlCommand & "parts_notx=" & NumChang(ByVal6(imnumArray2(12).Value)) & ","
		'登録諸費用（非課税）
        SqlCommand = SqlCommand & "gds_expstx_notx=" & NumChang(ByVal6(imnumArray2(13).Value)) & ","
		'車検証
		SqlCommand = SqlCommand & "taketype_mot=" & ZZ00_com.com_convSQL(chkArray(3).Value) & ","
		'保証書
		SqlCommand = SqlCommand & "taketype_asr=" & ZZ00_com.com_convSQL(chkArray(4).Value) & ","
		'ヘルメット
		SqlCommand = SqlCommand & "taketype_met=" & ZZ00_com.com_convSQL(chkArray(5).Value) & ","
		'自由１区分
		SqlCommand = SqlCommand & "taketype1=" & ZZ00_com.com_convSQL(chkArray(6).Value) & ","
		'自由１内容
		If chkArray(6).Value = 1 Then
			SqlCommand = SqlCommand & "takecause1=" & ZZ00_com.com_convSQL(imtxtArray(3).Text) & ","
		Else
			SqlCommand &= "takecause1=NULL,"
		End If
		'自由２区分
		SqlCommand = SqlCommand & "taketype2=" & ZZ00_com.com_convSQL(chkArray(7).Value) & ","
		'自由２内容
		If chkArray(7).Value = 1 Then
			SqlCommand = SqlCommand & "takecause2=" & ZZ00_com.com_convSQL(imtxtArray(4).Text) & ","
		Else
			SqlCommand &= "takecause2=NULL,"
		End If
		'現金区分
		SqlCommand = SqlCommand & "rpr_moptype_cash=" & ZZ00_com.com_convSQL(chkArray(0).Value) & ","
		'現金金額
		If chkArray(0).Value = 1 Then
            SqlCommand = SqlCommand & "rpr_mopamt_cash=" & NumChang(ByVal6(imnumArray2(15).Value)) & ","
		Else
			SqlCommand &= "rpr_mopamt_cash=NULL,"
		End If
		'クレジット区分
		SqlCommand = SqlCommand & "rpr_moptype_crdt=" & ZZ00_com.com_convSQL(chkArray(1).Value) & ","
		'クレジット金額
		If chkArray(1).Value = 1 Then
            SqlCommand = SqlCommand & "rpr_mopamt_crdt=" & NumChang(ByVal6(imnumArray2(16).Value)) & ","
		Else
			SqlCommand &= "rpr_mopamt_crdt=NULL,"
		End If
		'その他区分
		SqlCommand = SqlCommand & "rpr_moptype_oth=" & ZZ00_com.com_convSQL(chkArray(2).Value) & ","
		If chkArray(2).Value = 1 Then
			'その他内容
			SqlCommand = SqlCommand & "rpr_mopcont_oth=" & ZZ00_com.com_convSQL(imtxtArray(2).Text) & ","
			'その他金額
            SqlCommand = SqlCommand & "rpr_mopamt_oth=" & NumChang(ByVal6(imnumArray2(17).Value)) & ","
		Else
			SqlCommand &= "rpr_mopcont_oth=NULL,"
			SqlCommand &= "rpr_mopamt_oth=NULL,"
		End If
		
		If chkArray(1).Value = 1 Then
			'クレジット会社
			With cboArrayD(10)
				SqlCommand &= "rpr_paycrdt_cocd="
				If .Text = "" Then
					SqlCommand &= "NULL,"
				Else
                    SqlCommand = SqlCommand & .Tag(.SelectedIndex) & ","
				End If
			End With
			'支払回数
			With cboArrayD(11)
				SqlCommand &= "rpr_paycnt="
				If .Text = "" Then
					SqlCommand &= "NULL,"
				Else
					SqlCommand = SqlCommand & .Text & ","
				End If
			End With
			'利率区分
            If cboArrayD(3).SelectedIndex <= 0 Then
                SqlCommand &= "crdt_typecd=NULL,"
            Else
                SqlCommand = SqlCommand & "crdt_typecd=" & cboArrayD(3).Tag(cboArrayD(3).SelectedIndex) & "," '----- 77 利率区分
            End If
			'クレジット利率
            SqlCommand = SqlCommand & "cddt_rate=" & NumChang(ByVal6(imnumArray2(18).Value)) & ","
			'分割手数料
            SqlCommand = SqlCommand & "rpr_payfee=" & NumChang(ByVal6(imnumArray2(19).Value)) & ","
			'初回金額
            SqlCommand = SqlCommand & "rpr_payfst_amt=" & NumChang(ByVal6(imnumArray2(20).Value)) & ","
			'２回目以降金額
            SqlCommand = SqlCommand & "rpr_payrst_amt=" & NumChang(ByVal6(imnumArray2(21).Value)) & ","
			'２回目以降回数
            SqlCommand = SqlCommand & "rpr_paycnt_rst=" & NumChang(ByVal6(imnumArray2(22).Value)) & ","
			'ボーナス金額
            SqlCommand = SqlCommand & "rpr_paybns=" & NumChang(ByVal6(imnumArray2(23).Value)) & ","
			'ボーナス回数
            SqlCommand = SqlCommand & "rpr_paycnt_bns=" & NumChang(ByVal6(imnumArray2(24).Value)) & ","
		Else
			'クレジット会社
			SqlCommand &= "rpr_paycrdt_cocd=NULL,"
			'支払回数
			SqlCommand &= "rpr_paycnt=NULL,"
			'利率区分
			SqlCommand &= "crdt_typecd=NULL,"
			'クレジット利率
			SqlCommand &= "cddt_rate=NULL,"
			'分割手数料
			SqlCommand &= "rpr_payfee=NULL,"
			'初回金額
			SqlCommand &= "rpr_payfst_amt=NULL,"
			'２回目以降金額
			SqlCommand &= "rpr_payrst_amt=NULL,"
			'２回目以降回数
			SqlCommand &= "rpr_paycnt_rst=NULL,"
			'ボーナス金額
			SqlCommand &= "rpr_paybns=NULL,"
			'ボーナス回数
			SqlCommand &= "rpr_paycnt_bns=NULL,"
		End If
		
		'メモ
		SqlCommand = SqlCommand & "gds_memo=" & ZZ00_com.com_convSQL(imtxtArray(5).Text) & ","
		'削除フラグ
		SqlCommand &= "del_flg=0,"
		
		'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'更新日時
		SqlCommand = SqlCommand & "last_update = #" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "#,"

		'消費税額(課税対象合計)
		SqlCommand = SqlCommand & "tax_tax_amt=" & m_curTaxTaxAmt & ","
		'消費税額(部品代)
		SqlCommand = SqlCommand & "tax_parts=" & m_curTaxParts & ","
		'消費税額(用品代)
		SqlCommand = SqlCommand & "tax_item=" & m_curTaxItem & ","
		'消費税額(油脂代)
		SqlCommand = SqlCommand & "tax_oil=" & m_curTaxOil & ","
		'消費税額(工賃計)
		SqlCommand = SqlCommand & "tax_lcharge=" & m_curTaxLcharge & ","
		'消費税額(部用品合計)
		SqlCommand = SqlCommand & "tax_parts_tax=" & m_curTaxPartsItem & ","
		'消費税額(登録諸費用)
		SqlCommand = SqlCommand & "tax_gds_expstx_tax=" & m_curTaxGdsExpstx & ","
		'消費税額(調整額)
		SqlCommand = SqlCommand & "tax_rpr_dsct=" & m_curTaxRprDsct

		'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		SqlCommand = SqlCommand & " WHERE bsn_cd=" & ZZ00_com.com_convSQL(immskArray(0).Value)
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'ロックエラー
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "updRprBsn")
				Case 3 'その他エラー
					Unload6(WaitForm)
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "updRprBsn", CStr(Ret), "更新レコードセット作成エラー")
					Call Sub_Yokusi_Change(False)
			End Select
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'修理商談ＴＢＬ更新処理(取消用)を行う
	'担当者
	'城田
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/10/16                  新規作成
	'--------------------------------------
	Private Function fnc_TKsyori(ByRef Sysdate As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Errcd As Integer 'Err.no
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_TKsyori = FAILURE

		'SQL作成
		SqlCommand = "UPDATE TTB_RPRSTD SET "
		SqlCommand &= "rpr_qcktypecd = '0', "
		SqlCommand &= "bsn_statcd = '20', "
		SqlCommand &= "rpr_sbcdate = Null, "
		SqlCommand = SqlCommand & "last_update = '" & Format6(Sysdate, "YYYY/MM/DD hh:mm:ss") & "' "
		SqlCommand = SqlCommand & "WHERE bsn_cd = " & ZZ00_com.com_convSQL(immskArray(0).Value)
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If (Ret <> 0) And (Ret <> 1) Then
			Select Case Ret
				Case 2 'ロックエラー
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "fnc_TKsyori")
				Case 3 'その他エラー
					Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "fnc_TKsyori", CStr(Ret), "更新レコードセット作成エラー")
					Call Sub_Status_Chenge(mCnsYokusi, mCnsUketuke)
			End Select
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'接触履歴ＴＢＬまたは車両履歴ＴＢＬの物理削除を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/27                  新規作成
	'--------------------------------------
	Private Function delTBL(ByRef G_SysDb As ADODB.Connection, ByRef TBLName As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		delTBL = FAILURE
		
		SqlCommand = "DELETE FROM " & TBLName
		If TBLName = "HTB_CNTHST" Then
			SqlCommand = SqlCommand & " WHERE  cst_cd = " & ZZ00_com.com_convSQL(m_CstCD) & " AND " & "       bsn_cd = " & ZZ00_com.com_convSQL(m_Bsncd) & ""
		ElseIf TBLName = "HTB_GDSHST" Then
			'********<< 2002/03/26 NAGAI EDIT-START 故障対応（故障番号：S-046） >>********
			SqlCommand = SqlCommand & " WHERE gds_frmhed = " & ZZ00_com.com_convSQL(m_FrmnoHed) & " AND"
			SqlCommand = SqlCommand & "       gds_frmno  = " & ZZ00_com.com_convSQL(m_Frmno) & " AND"
			SqlCommand = SqlCommand & "       bsn_cd = " & ZZ00_com.com_convSQL(m_Bsncd) & " "
			'********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********
		End If
		
		'レコードセットのオープン
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
		
		If (Ret <> 0) And (Ret <> 1) Then
			If Ret = 2 Then 'ロックエラー
				Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, CurID, "delTBL")
			ElseIf Ret = 3 Then 'その他エラー
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "delTBL", CStr(Ret), "履歴削除レコードセット作成エラー")
				Call Sub_Yokusi_Change(False)
			End If
			Recordset = Nothing
			Exit Function
		End If
		
		Recordset = Nothing
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'入力チェックを行う
	'見積登録/修正時の入力チェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function fnc_ChkMitumoriTouroku() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		Dim fstregdate As String = "" '初回登録年月編集用
		Dim Cnt As Short 'カウンタ
		Dim erritem As String = "" 'ﾁｪｯｸｴﾗｰとなった項目名
		Dim lngGenK As Integer 'お支払方法現金
		Dim lngCredit As Integer 'お支払方法クレジット
		Dim lngSonota As Integer 'お支払方法その他
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_ChkMitumoriTouroku = FAILURE
		
		'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
		'ご商談日が未来日のときはエラーメッセージを出す
		If Format(CDate(imdatArray(0).Value), "yyyy/MM/dd") > Format(Today, "yyyy/MM/dd") Then
			Call ZZ00_com.com_showMessage("SY01E91", Me.hWnd, PushBtn)
			Me.Enabled = True
			imdatArray(0).Focus()
			Exit Function
		End If
		'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

		'登録前の場合のみ日付のチェックを行う
		'=== 日付チェック ===
		If imdatArray(0).Text > imdatArray(1).Text Then
			Call ZZ00_com.com_showMessage("SY01E46", Me.hWnd, PushBtn)
			Me.Enabled = True
			imdatArray(0).Focus()
			Exit Function
		End If

		'=== フル桁チェック ===
		'商品機種
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
			Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboArrayC(3).Focus()
			Exit Function
		End If

		'商品タイプ
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
			Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboArrayC(4).Focus()
			Exit Function
		End If

		'商品カラー
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
			Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboArrayC(5).Focus()
			Exit Function
		End If

		'年式
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
			Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboArrayC(6).Focus()
			Exit Function
		End If

		'修理内容
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
			Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboArrayC(9).Focus()
			Exit Function
		End If

		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）
		' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
		If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboArrayC(12).Text)) > 16 Then
			Call ZZ00_com.com_showMessage("K000E43", Me.hWnd, PushBtn) '----- メッセージ出力
			DoEvents6()	'----- イベントのクリア
			Me.Enabled = True
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
			cboArrayC(12).Focus() '----- フォーカスセット
			Exit Function '----- 処理終了
		End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

		'自由設定１チェック
		If chkArray(6).Value = 1 Then
			If imtxtArray(3).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E41", Me.hWnd, PushBtn, "", "", "", "", "")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imtxtArray(3).Focus()
				Exit Function
			End If
		End If

		'自由設定２チェック
		If chkArray(7).Value = 1 Then
			If imtxtArray(4).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E42", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imtxtArray(4).Focus()
				Exit Function
			End If
		End If

		'クレジット払い有
		If chkArray(1).Value = 1 Then

			'請求額とのチェック
			If imnumArray2(0).Value < 0 Then
				Ret = ZZ00_com.com_showMessage("SY01E77", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				chkArray(1).SetFocus()
				Exit Function
			End If

			'クレジット会社入力チェック
			If Trim(cboArrayD(10).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "クレジット会社")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				cboArrayD(10).Focus()
				Exit Function
			End If

			'利率区分チェック
			If Trim(cboArrayD(3).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "利率区分名")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				cboArrayD(3).Focus()
				Exit Function
			End If

			'支払回数チェック
			If Trim(cboArrayD(11).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "支払回数")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				cboArrayD(11).Focus()
				Exit Function
			End If

			'ボーナス支払金額入力
			If imnumArray2(23).Text <> "0" And imnumArray2(24).Text = "0" Then
				Call ZZ00_com.com_showMessage("SY01E28", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imnumArray2(23).Focus()
				Exit Function
			End If

			'ボーナス支払回数入力
			If imnumArray2(23).Text = "0" And imnumArray2(24).Text <> "0" Then
				Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imnumArray2(24).Focus()
				Exit Function
			End If

		End If

		'日付相関チェック
		If IsDate6(imdatArray(2).Value) = True Then
			fstregdate = Format6(imdatArray(2).Value, "YYYY/MM/DD")
			For Cnt = 3 To 6
				If IsDate6(imdatArray(Cnt).Value) = True Then
					If CDate6(imdatArray(Cnt).Value) < CDate6(fstregdate) Then
						Select Case Cnt
							Case 3
								erritem = "修理受付日"
							Case 4
								erritem = "車検期限"
							Case 5
								erritem = "納車予定日"
							Case 6
								erritem = "次回点検"
						End Select
						Call ZZ00_com.com_showMessage("SY01E73", Me.hWnd, PushBtn, erritem)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatSY01.SelectedTab = ssatSY01.TabPages(1)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
						imdatArray(Cnt).Focus()
						Exit Function
					End If
				End If
			Next
		End If
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入力チェックを行う
	'受付登録時の入力チェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function fnc_ChkUketukeTouroku() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		Dim fstregdate As String = "" '初回登録年月編集用
		Dim Cnt As Short 'カウンタ
		Dim erritem As String = "" 'ﾁｪｯｸｴﾗｰとなった項目名
		Dim lngGenK As Integer 'お支払方法現金
		Dim lngCredit As Integer 'お支払方法クレジット
		Dim lngSonota As Integer 'お支払方法その他
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_ChkUketukeTouroku = FAILURE
		
		'登録前の場合のみ日付のチェックを行う
		'=== 日付チェック ===
        If imdatArray(0).Text > imdatArray(1).Text Then

            '***************<<↓↓　故障修正開始　2001/11/29　三戸　↓↓>>***************
            Call ZZ00_com.com_showMessage("SY01E46", Me.hWnd, PushBtn)
            '***************<<↑↑　故障修正終了　2001/11/29　三戸　↑↑>>***************

            Me.Enabled = True
            imdatArray(0).Focus()
            Exit Function
        End If
		
		'担当者チェック
		If Trim(cboArrayD(0).Text = vbNullString) Then
			Call ZZ00_com.com_showMessage("SY01E87", Me.hWnd, PushBtn)
			Me.Enabled = True
            cboArrayD(0).Focus()
			Exit Function
		End If
		
		'=== フル桁チェック ===
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(3).Focus()
            Exit Function
        End If
		
		'商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(4).Focus()
            Exit Function
        End If
		
		'商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(5).Focus()
            Exit Function
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
            Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(6).Focus()
            Exit Function
        End If
		
		'修理内容
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
            Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(9).Focus()
            Exit Function
        End If
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboArrayC(12).Text)) > 16 Then
            Call ZZ00_com.com_showMessage("K000E43", Me.hWnd, PushBtn) '----- メッセージ出力
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'登録前の場合のみ自由設定のチェックを行う
		'自由設定１チェック
		If chkArray(6).Value = 1 Then
			If imtxtArray(3).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E41", Me.hWnd, PushBtn, "", "", "", "", "")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(3).Focus()
				Exit Function
			End If
		End If
		
		'自由設定２チェック
		If chkArray(7).Value = 1 Then
			If imtxtArray(4).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E42", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(4).Focus()
				Exit Function
			End If
		End If
		
		'上様チェック
		If Trim(txtArray(0).Text) = "" Or Trim(txtArray(0).Text) = "上様" Then
			Call ZZ00_com.com_showMessage("SY01E58", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(0)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            imdatArray(1).Focus()
			Exit Function
		End If
		
		'**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********
		
		'支払方法現金
		If chkArray(0).Value = 1 Then
			lngGenK = CInt(NumChang(ByVal6(imnumArray2(15).Value)))
		End If
		
		'クレジット
		lngCredit = 0
		If chkArray(1).Value = 1 Then
			lngCredit = CInt(NumChang(ByVal6(imnumArray2(16).Value)))
		End If
		
		'支払方法その他
		lngSonota = 0
		If chkArray(2).Value = 1 Then
			lngSonota = CInt(NumChang(ByVal6(imnumArray2(17).Value)))
		End If
		
		'相関チェック（お支払方法）
		'お支払方法が何もチェックされていなかったらエラーメッセージを出し、お支払方法（現金）にフォーカスをセットする
		If (chkArray(0).Value = 0) And (chkArray(1).Value = 0) And (chkArray(2).Value = 0) Then
			Call ZZ00_com.com_showMessage("SY01E55", Me.hWnd, PushBtn) '----- メッセージ表示
			Me.Enabled = True '----- 画面の抑止解除
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(4)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			chkArray(0).SetFocus()
			Exit Function
		End If
		
		'クレジット支払有
		If chkArray(1).Value = 1 Then
			
			'請求額とのチェック
			If NumChang(ByVal6(imnumArray2(0).Value)) < 0 Then
				Ret = ZZ00_com.com_showMessage("SY01E77", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				chkArray(1).SetFocus()
				Exit Function
			End If
			
			'クレジット会社入力チェック
			If Trim(cboArrayD(10).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "クレジット会社")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(10).Focus()
				Exit Function
			End If
			
			'利率区分チェック
			If Trim(cboArrayD(3).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "利率区分名")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(3).Focus()
				Exit Function
			End If
			
			'支払回数チェック
			If Trim(cboArrayD(11).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "支払回数")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(11).Focus()
				Exit Function
			End If
			
			'ボーナス支払金額入力
            If imnumArray2(23).Text <> "0" And imnumArray2(24).Text = "0" Then
                Call ZZ00_com.com_showMessage("SY01E28", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(23).Focus()
                Exit Function
            End If
			
			'ボーナス支払回数入力
            If imnumArray2(23).Text = "0" And imnumArray2(24).Text <> "0" Then
                Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(24).Focus()
                Exit Function
            End If
		End If
		
		'ご請求金額 ≠ お支払方法合計の場合
		If CInt(NumChang(ByVal6(imnumArray2(0).Value))) <> lngGenK + lngCredit + lngSonota Then
			Call ZZ00_com.com_showMessage("SH01E61", Me.hWnd, PushBtn) '----- メッセージ表示
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(4)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Function '----- 処理終了
		End If
		
		'**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********
		
		'日付相関チェック
		If IsDate6(imdatArray(2).Value) = True Then
			fstregdate = Format6(imdatArray(2).Value, "YYYY/MM/DD")
			For Cnt = 3 To 6
				If IsDate6(imdatArray(Cnt).Value) = True Then
					If CDate6(imdatArray(Cnt).Value) < CDate6(fstregdate) Then
						Select Case Cnt
							Case 3
								erritem = "修理受付日"
							Case 4
								erritem = "車検期限"
							Case 5
								erritem = "納車予定日"
							Case 6
								erritem = "次回点検"
						End Select
						Call ZZ00_com.com_showMessage("SY01E73", Me.hWnd, PushBtn, erritem)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatSY01.SelectedTab = ssatSY01.TabPages(1)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatArray(Cnt).Focus()
						Exit Function
					End If
				End If
			Next
		End If
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'入力チェックを行う
	'受付修正登録時の入力チェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function fnc_ChkUketukeSyusei() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		Dim fstregdate As String = "" '初回登録年月編集用
		Dim Cnt As Short 'カウンタ
		Dim erritem As String = "" 'ﾁｪｯｸｴﾗｰとなった項目名
		Dim lngGenK As Integer 'お支払方法現金
		Dim lngCredit As Integer 'お支払方法クレジット
		Dim lngSonota As Integer 'お支払方法その他
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_ChkUketukeSyusei = FAILURE
		
		'***************<<↓↓ 故障修正開始　2001/11/29　三戸↓↓>>****************
		'***************<<↑↑ 故障修正終了　2001/11/29　三戸↑↑>>****************
		
		'**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
		'受付日が未来日のときはエラーメッセージを出す
        If Format(imdatArray(0).Value, "yyyy/MM/dd") > Format(Today, "yyyy/MM/dd") Then
            Call ZZ00_com.com_showMessage("SY01E92", Me.hWnd, PushBtn)
            Me.Enabled = True
            imdatArray(0).Focus()
            Exit Function
        End If
		'**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********
		
		'=== フル桁チェック ===
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(3).Focus()
            Exit Function
        End If
		
		'商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(4).Focus()
            Exit Function
        End If
		
		'商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(5).Focus()
            Exit Function
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
            Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(6).Focus()
            Exit Function
        End If
		
		'修理内容
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
            Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(9).Focus()
            Exit Function
        End If
		
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboArrayC(12).Text)) > 16 Then
            Call ZZ00_com.com_showMessage("K000E43", Me.hWnd, PushBtn) '----- メッセージ出力
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            cboArrayC(12).Focus() '----- フォーカスセット
            Exit Function '----- 処理終了
        End If
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'自由設定１チェック
		If chkArray(6).Value = 1 Then
			If imtxtArray(3).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E41", Me.hWnd, PushBtn, "", "", "", "", "")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(3).Focus()
				Exit Function
			End If
		End If
		
		'自由設定２チェック
		If chkArray(7).Value = 1 Then
			If imtxtArray(4).Text = "" Then
				Call ZZ00_com.com_showMessage("SY01E42", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(5)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imtxtArray(4).Focus()
				Exit Function
			End If
		End If
		
		'上様チェック
		If Trim(txtArray(0).Text) = "" Or Trim(txtArray(0).Text) = "上様" Then
			Call ZZ00_com.com_showMessage("SY01E58", Me.hWnd, PushBtn)
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(0)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            imdatArray(1).Focus()
			Exit Function
		End If
		
		'**********<<↓↓修正開始　2001/12/11　三戸↓↓>>**********
		
		'支払方法現金
		If chkArray(0).Value = 1 Then
			lngGenK = CInt(NumChang(ByVal6(imnumArray2(15).Value)))
		End If
		
		'クレジット
		lngCredit = 0
		If chkArray(1).Value = 1 Then
			lngCredit = CInt(NumChang(ByVal6(imnumArray2(16).Value)))
		End If
		
		'支払方法その他
		lngSonota = 0
		If chkArray(2).Value = 1 Then
			lngSonota = CInt(NumChang(ByVal6(imnumArray2(17).Value)))
		End If
		
		'相関チェック（お支払方法）
		If (chkArray(0).Value = 0) And (chkArray(1).Value = 0) And (chkArray(2).Value = 0) Then
			Call ZZ00_com.com_showMessage("SY01E55", Me.hWnd, PushBtn) '----- メッセージ表示
			Me.Enabled = True '----- 画面の抑止解除
			If imnumArray2(15).Enabled = True Then
                imnumArray2(15).Focus()
			ElseIf imnumArray2(16).Enabled = True Then
                imnumArray2(16).Focus()
			ElseIf imnumArray2(17).EditMode = True Then
                imnumArray2(17).Focus()
			Else
                imnumArray2(0).Focus()
			End If
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(4)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Function '----- 処理終了
		End If
		
		'クレジット払い有
		If chkArray(1).Value = 1 Then
			
			'請求額とのチェック
			If NumChang(ByVal6(imnumArray2(0).Value)) < 0 Then
				Ret = ZZ00_com.com_showMessage("SY01E77", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
				chkArray(1).SetFocus()
				Exit Function
			End If
			
			'クレジット会社入力チェック
			If Trim(cboArrayD(10).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "クレジット会社")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(10).Focus()
				Exit Function
			End If
			
			'利率区分チェック
			If Trim(cboArrayD(3).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "利率区分名")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(3).Focus()
				Exit Function
			End If
			
			'支払回数チェック
			If Trim(cboArrayD(11).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E78", Me.hWnd, PushBtn, "支払回数")
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(11).Focus()
				Exit Function
			End If
			
			'ボーナス支払金額入力
            If imnumArray2(23).Text <> "0" And imnumArray2(24).Text = "0" Then
                Call ZZ00_com.com_showMessage("SY01E28", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(23).Focus()
                Exit Function
            End If
			
			'ボーナス支払回数入力
            If imnumArray2(23).Text = "0" And imnumArray2(24).Text <> "0" Then
                Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(24).Focus()
                Exit Function
            End If
		End If

		'ご請求金額 ≠ お支払方法合計の場合
		If CInt(NumChang(ByVal6(imnumArray2(0).Value))) <> lngGenK + lngCredit + lngSonota Then
			Call ZZ00_com.com_showMessage("SH01E61", Me.hWnd, PushBtn) '----- メッセージ表示
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(4)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Function '----- 処理終了
		End If
		
		'**********<<↑↑修正終了　2001/12/11　三戸↑↑>>**********
		
		'日付相関チェック
		If IsDate6(imdatArray(2).Value) = True Then
			fstregdate = Format6(imdatArray(2).Value, "YYYY/MM/DD")
			For Cnt = 3 To 6
				If IsDate6(imdatArray(Cnt).Value) = True Then
					If CDate6(imdatArray(Cnt).Value) < CDate6(fstregdate) Then
						Select Case Cnt
							Case 3
								erritem = "修理受付日"
							Case 4
								erritem = "車検期限"
							Case 5
								erritem = "納車予定日"
							Case 6
								erritem = "次回点検"
						End Select
						Call ZZ00_com.com_showMessage("SY01E73", Me.hWnd, PushBtn, erritem)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatSY01.SelectedTab = ssatSY01.TabPages(1)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatArray(Cnt).Focus()
						Exit Function
					End If
				End If
			Next
		End If
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'入力チェックを行う
	'パターン登録時のチェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function fnc_ChkPatternTouroku() As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		Dim fstregdate As String = "" '初回登録年月編集用
		Dim Cnt As Short 'カウンタ
		Dim erritem As String = "" 'ﾁｪｯｸｴﾗｰとなった項目名
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_ChkPatternTouroku = FAILURE
		
		'=== フル桁チェック ===
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(3).Focus()
            Exit Function
        End If
		
		'商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(4).Focus()
            Exit Function
        End If
		
		'商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(5).Focus()
            Exit Function
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
            Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(6).Focus()
            Exit Function
        End If
		
		'修理内容
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
            Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn)
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(9).Focus()
            Exit Function
        End If
		
		'クレジット払い有
		If chkArray(1).Value = 1 Then
			
			'クレジット会社入力チェック
			If Trim(cboArrayD(10).Text) = "" Then
				Call ZZ00_com.com_showMessage("SY01E25", Me.hWnd, PushBtn)
				Me.Enabled = True
				'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				ssatSY01.SelectedTab = ssatSY01.TabPages(4)
				'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboArrayD(10).Focus()
				Exit Function
			End If
			
			'ボーナス支払金額入力
            If Trim(imnumArray2(23).Text) = "" Then
                Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn)
                Me.Enabled = True
                '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                ssatSY01.SelectedTab = ssatSY01.TabPages(4)
                '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumArray2(23).Focus()
                Exit Function
            End If
			
		End If
		
		'日付相関チェック
		If IsDate6(imdatArray(2).Value) = True Then
			fstregdate = Format6(imdatArray(2).Value, "YYYY/MM/DD")
			For Cnt = 3 To 6
				If IsDate6(imdatArray(Cnt).Value) = True Then
					If CDate6(imdatArray(Cnt).Value) < CDate6(fstregdate) Then
						Select Case Cnt
							Case 3
								erritem = "修理受付日"
							Case 4
								erritem = "車検期限"
							Case 5
								erritem = "納車予定日"
							Case 6
								erritem = "次回点検"
						End Select
						Call ZZ00_com.com_showMessage("SY01E73", Me.hWnd, PushBtn, erritem)
						Me.Enabled = True
						'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
						' MODIFIED esaki
						ssatSY01.SelectedTab = ssatSY01.TabPages(1)
						'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdatArray(Cnt).Focus()
						Exit Function
					End If
				End If
			Next
		End If
		
		Return SUCCESS
		
	End Function
	
	'--------------------------------------
	'概要
	'受付取消入力チェックを行う
	'エラーの場合、当関数内でエラーメッセージを出力し、処理を抜ける
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg          , I , 呼出元の判定　0：受付取消
	'返り値
	'履歴
	'           2001/10/01                  新規作成
	'--------------------------------------
	Private Function fnc_Inp_Chk(ByRef Flg As Short) As Short
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '関数戻値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		fnc_Inp_Chk = FAILURE

		'登録前の場合のみ日付のチェックを行う
		If Flg = 0 Or Flg = 2 Then
			'=== 日付チェック ===
            If imdatArray(0).Text > imdatArray(1).Text Then
                Call ZZ00_com.com_showMessage("SY01E46", Me.hWnd, PushBtn, "", "", "", "", "")
                Me.Enabled = True
                imdatArray(0).Focus()
                Exit Function
            End If
		End If

		'=== フル桁チェック ===
		'商品機種
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(3).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E01", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(3).Focus()
            Exit Function
        End If
		
		'商品タイプ
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(4).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E02", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(4).Focus()
            Exit Function
        End If
		
		'商品カラー
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(5).Text) > 30 Then
            Call ZZ00_com.com_showMessage("SY01E03", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(5).Focus()
            Exit Function
        End If
		
		'年式
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(6).Text) > 8 Then
            Call ZZ00_com.com_showMessage("SY01E04", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(6).Focus()
            Exit Function
        End If
		
		'修理内容
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboArrayC(9).Text) > 80 Then
            Call ZZ00_com.com_showMessage("SY01E06", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(1)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayC(9).Focus()
            Exit Function
        End If

		'登録前の場合のみ自由設定のチェックを行う
		If Flg = 0 Then
			'自由設定１チェック
			If chkArray(6).Value = 1 Then
				If imtxtArray(3).Text = "" Then
					Call ZZ00_com.com_showMessage("SY01E41", Me.hWnd, PushBtn, "", "", "", "", "")
					Me.Enabled = True
					'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
					' MODIFIED esaki
					ssatSY01.SelectedTab = ssatSY01.TabPages(5)
					'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imtxtArray(3).Focus()
					Exit Function
				End If
			End If
			
			'自由設定２チェック
			If chkArray(7).Value = 1 Then
				If imtxtArray(4).Text = "" Then
					Call ZZ00_com.com_showMessage("SY01E42", Me.hWnd, PushBtn, "", "", "", "", "")
					Me.Enabled = True
					'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
					' MODIFIED esaki
					ssatSY01.SelectedTab = ssatSY01.TabPages(5)
					'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imtxtArray(4).Focus()
					Exit Function
				End If
			End If
		End If

		If chkArray(1).Value = 1 And Trim(cboArrayD(10).Text) = "" Then
			Call ZZ00_com.com_showMessage("SY01E25", Me.hWnd, PushBtn, "", "", "", "", "")
			Me.Enabled = True
			'**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
			' MODIFIED esaki
			ssatSY01.SelectedTab = ssatSY01.TabPages(4)
			'**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            cboArrayD(10).Focus()
			Exit Function
		End If
		
        If chkArray(1).Value = 1 And Trim(imnumArray2(23).Text) = "" Then
            Call ZZ00_com.com_showMessage("SY01E27", Me.hWnd, PushBtn, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(4)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            imnumArray2(23).Focus()
            Exit Function
        End If

		Return SUCCESS
		
	End Function

	'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	'--------------------------------------
	'概要
	'合計計算・調整額計算ボタン押下イベント
	'担当者
	'永井
	'ﾊﾟﾗﾒｰﾀ
	'引数名     I/O             コメント
	'index       I              ボタンのインデックス
	'                               0:合計計算（上段）
	'                               1:合計計算（下段）
	'                               2:調整額計算
	'履歴
	'           2002/03/14          新規作成
	'--------------------------------------
	Private Sub btnCalc_Click(ByRef Index As Short)
		
		Dim RetVal As Short '----- 戻り値
		Dim CalcType As frmSY01.enmCalcType '----- 計算タイプ
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()

		'########################################
		'#     初期処理
		'########################################
		Me.Enabled = False '----- 画面抑止
		
		Call ShowWaitingForm("計算中です") '----- 実行待ち画面表示

		'########################################
		'#     メイン処理
		'########################################
		'計算タイプ判定
		Select Case Index
			Case 0, 1 '***** 合計計算ボタン（上段・下段）の場合
				CalcType = enmCalcType.enmCalcType_GOUKEI '----- 合計計算
			Case 2 '***** 調整額計算ボタンの場合
				CalcType = enmCalcType.enmCalcType_CHOSEI '----- 調整額計算
		End Select
		
		'計算
		If setReAmt(CalcType) = FAILURE Then '***** 再計算処理ＮＧの場合
			grdRprBsnD.Enabled = True
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
		Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
		
		m_ChgNum_Flg = NOCHANGED

		'########################################
		'#     終了処理
		'########################################
		Unload6(WaitForm) '----- 実行待ち画面開放
		
		DoEvents6() '----- イベントクリア
		Me.Enabled = True '----- 画面抑止解除
		Me.SetFocus() '----- フォーカスセット
		
	End Sub
	
	'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
	
	'--------------------------------------
	'概要
	'お客様選択ボタン押下時、お客様選択画面のパラメータ引継関数を
	'呼び出す
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/27                  新規作成
	'           2001/10/03      お客様検索インターフェース変更
	'--------------------------------------
	Private Sub btnCstSelect_Click() Handles btnCstSelect.Click
		
		Dim cst_cd As String = "" '----- お客様コード
		Dim Frm_No_H As String = "" '----- フレームナンバーHEAD
		Dim Frm_No As String = "" '----- フレームナンバー
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Ret As Short '----- 戻り値
		Dim ClassOBJ1 As Object = Nothing '----- クラスモジュール：共通関数
		Dim ClassOBJ2 As Object = Nothing '----- クラスモジュール：画面呼出
		
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly
        ' MODIFIED yamano END

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'########################################
		'#     初期処理
		'########################################
		Me.Enabled = False '----- 画面の抑止
		
		'***************<<↓↓新規追加開始　2001/12/12　三戸↓↓>>***************
		'お客様選択後は変更できないようにする
		If (udtStrTxt.CstName <> vbNullString) And (udtStrTxt.CstName <> "上様") Then
			
			Call ZZ00_com.com_showMessage("SY01E96", Me.hWnd, PushBtn)
			DoEvents6()
			Me.Enabled = True
			Exit Sub
			
		End If
		'***************<<↑↑新規追加終了　2001/12/12　三戸↑↑>>***************
		
		'共通クラスオブジェクトの設定
        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ClassOBJ1 = asm.CreateInstance("hitoscom.Common")
        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ2 = asm1.CreateInstance("hitossub.Kj02001")

		'ClassOBJ1 = CreateObject6("HITOSCOM.common") '----- オブジェクトの生成（クラスモジュール：共通関数）
		
		'ClassOBJ2 = CreateObject6("HITOSSUB.kj02001") '----- オブジェクトの生成（ｋラスモジュール：画面呼出）
        ' MODIFIED yamano END
		
		'お客様名は空文字で渡す
		m_CstFstNM = ""
		m_CstLstNM = ""
		
		'子画面表示
		Ret = ClassOBJ2.KJ02_FormOpen(ClassOBJ1, G_SysDb, G_WorkDb, CurID)
		If Ret = SUCCESS Then '***** 正常時
			cst_cd = ClassOBJ2.cst_cd '----- お客様コードを取得
			Frm_No_H = ClassOBJ2.gds_frmhed '----- フレームナンバーＨＥＡＤを取得
			Frm_No = ClassOBJ2.gds_frmno '----- フレームナンバーを取得
			
		Else '***** エラー時
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "btnCstSelect_Click", CStr(Ret), "お客様選択遷移エラー")
			ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
			ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		'自画面引継関数CALL
		Ret = SY01_SetParam("KJ02", cst_cd, Frm_No_H, Frm_No, "", "", "")
		If Ret <> SUCCESS Then '***** エラー時
			ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
			ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If

		'########################################
		'#     終了処理
		'########################################
		ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
		ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
        ' MODIFIED yamano cleanup
        asm = Nothing
        asm1 = Nothing
		gPrevFrmID = "" '----- 前画面に戻ることはできない
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'商品選択ボタン押下時、商品選択画面のパラメータ引継関数を
	'呼び出す
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/27                  新規作成
	'--------------------------------------
	Private Sub btnGdsSelect_Click() Handles btnGdsSelect.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		Dim Gdscd As String = "" '----- 商品コード
		Dim Ret As Short '----- 戻り値
		Dim ClassOBJ1 As Object = Nothing '----- クラスモジュール：共通関数
		Dim ClassOBJ2 As Object = Nothing '----- クラスモジュール：画面呼出
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly
        Dim asm1 As System.Reflection.Assembly
        ' MODIFIED yamano END
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'########################################
		'#     初期処理
		'########################################
		Me.Enabled = False '----- 画面の抑止
		
		'共通クラスオブジェクトの設定
        ' MODIFIED yamano CreateObject -> assembly Load
        asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ClassOBJ1 = asm.CreateInstance("hitoscom.common")
        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ2 = asm1.CreateInstance("hitossub.Sh05001")
		'ClassOBJ1 = CreateObject6("HITOSCOM.common") '***** オブジェクトの生成（クラスモジュール：共通関数）
		
		'ClassOBJ2 = CreateObject6("HITOSSUB.sh05001") '***** オブジェクトの生成（クラスモジュール：画面呼出）
        ' MODIFIED END
		
		'子画面表示
		Ret = ClassOBJ2.SH05_FormOpen(ClassOBJ1, G_SysDb, G_WorkDb, CurID, "", "", "", "", "", "", "")
		
		'戻り値判定
		If Ret = SUCCESS Then '***** 正常時
			Gdscd = ClassOBJ2.o_Syohin_cd '----- 商品コードを取得
			
		Else '***** エラー時
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "btnGdsSelect_Click", CStr(Ret), "商品選択遷移エラー")
			ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
			ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		If Gdscd <> "" Then
			'自画面引継関数CALL
			Ret = SY01_SetParam("SH05", "", "", "", Gdscd, "", "")
			If Ret <> SUCCESS Then '***** エラー時
				ClassOBJ1 = Nothing '----- オブジェクトの開放（クラスモジュール：共通関数）
				ClassOBJ2 = Nothing '----- オブジェクトの開放（クラスモジュール：画面呼出）
				DoEvents6() '----- イベントのクリア
				Me.Enabled = True '----- 画面の抑止解除
				Exit Sub '----- 処理終了
			End If
		End If

		'########################################
		'#     終了処理
		'########################################
		ClassOBJ1 = Nothing '----- 共通関数クラスオブジェクト１開放
		ClassOBJ2 = Nothing '----- 共通関数クラスオブジェクト２開放
		
	    asm = Nothing
	    asm1 = Nothing

		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'ハードコピーを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/31                  新規作成
	'--------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short '----- 戻り値
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_prtScreenImage '***** ハードコピー関数
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
		
	End Sub

	'--------------------------------------
	'概要
	'新規見積ボタン押下
	'確認メッセージを表示し、ＯＫであれば画面の初期化を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'           2004/12/16                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub btnNewRgs_Click() Handles btnNewRgs.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_showMessage("SY01Q43", Me.hWnd, PushBtn) '----- メッセージ表示
		If PushBtn <> MsgBoxResult.Ok Then '***** ＯＫボタン以外押下の場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
        If clrDisp(0) = FAILURE Then '***** クリア処理
            DoEvents6() '----- イベントのクリア
            Me.Enabled = True '----- 画面の抑止解除
            Exit Sub '----- 処理終了
        End If
		
		btnNewRgs.Visible = False '----- 新規見積ボタン非表示
		btnClear.Visible = True '----- クリアボタン表示
		
		Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
		Call Sub_Num_Clear() '----- 構造体（数値）クリア
		
		Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
		Call Sub_Num_Kakunou() '----- 構造体（数値）セット
		
		'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
		Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
		Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
		'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
		
		'********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
		'********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

		'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		
		Me.Caption = FORM_DEF_TITLE '----- フォームタイトル設定
		
		'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

		If m_Rejist <> 2 Then
			Call Sub_Status_Chenge(mCnsMitumori, m_intSts)
		End If
		
		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
        imdatArray(0).Focus() '----- フォーカス移動
		gPrevFrmID = "" '----- 前画面に戻ることはできない
		
		Call RedrawWindow(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'コンボボックスのチェンジイベント。
	'項目変更フラグをONにする。
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'Index       , I ,クリックされたコンボボックスのIndex
	'戻り値
	'無し
	'履歴
	'           2001/09/13                  新規作成
	'--------------------------------------
	Private Sub cboArray_Change(ByRef Index As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'項目チェンジフラグを”済”にする
		'm_ChgText_Flg = CHANGED
	End Sub

	'--------------------------------------
	'概要
	'コンボボックス上でDELキー押下時、コンボボックスの内容を初期化する。
	'ボーナス金額・回数をDELキー押下でクリアされた場合
	'金額・回数を非活性にする
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'KeyCode            ,I,押下されたキーのコード
	'Shift              .I.Shiftキー、CtrlキーおよびAltキーの状態を示す整数値
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Sub cboArray_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'クリアボタン押下
	'確認メッセージを表示し、ＯＫであれば画面の初期化を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'           2004/12/16                  修正 FUJISAKU VER4.00対応(調整項目2:パターン名表示)
	'--------------------------------------
	Private Sub btnClear_Click() Handles btnClear.Click
		
		Dim PushBtn As Short '----- 押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False '----- 画面の抑止
		
		Call ZZ00_com.com_showMessage("SY01Q19", Me.hWnd, PushBtn) '----- メッセージ表示
		If PushBtn <> MsgBoxResult.Ok Then '***** ＯＫボタン以外押下の場合
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		If clrDisp(0) = FAILURE Then '***** クリア処理
			DoEvents6() '----- イベントのクリア
			Me.Enabled = True '----- 画面の抑止解除
			Exit Sub '----- 処理終了
		End If
		
		Call Sub_Txt_Clear() '----- 構造体（ﾃｷｽﾄ）クリア
		Call Sub_Num_Clear() '----- 構造体（数値）クリア
		
		Call Sub_Txt_Kakunou() '----- 構造体（ﾃｷｽﾄ）セット
		Call Sub_Num_Kakunou() '----- 構造体（数値）セット
		
		'********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
		Call Sub_CalcNum_Clear() '----- 再計算判定用構造体クリア
		Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
		'********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************
		
		'********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
		'********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

		'********<< 2004/12/16 FUJISAKU ADD-START （VER4.00 項番2：パターン名表示対応） >>********
		
		Me.Caption = FORM_DEF_TITLE '----- フォームタイトル設定
		
		'********<< 2004/12/16 FUJISAKU ADD-E N D （VER4.00 項番2：パターン名表示対応） >>********

		DoEvents6() '----- イベントのクリア
		Me.Enabled = True '----- 画面の抑止解除
        imdatArray(0).Focus() '----- フォーカス移動
		
		With grdRprBsnD
			grdRprBsnD.TopRow = 1
			grdRprBsnD.Row = 1
			grdRprBsnD.Col = 0
		End With
		
		'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
		' MODIFIED esaki
		ssatSY01.SelectedTab = ssatSY01.TabPages(0)
		'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Call RedrawWindow(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'クリアボタン押下時、画面上の全ての項目を初期化する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：パターン呼出以外　1:パターン呼出）
	'返り値
	'履歴
	'           2001/08/20   新規作成
	'           2001/09/27   パターン呼出時の画面クリアはお客様情報はクリアしないように修正
	'           2004/12/21   修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function clrDisp(ByRef Flg As Short) As Short
		
		Dim Index As Short 'コントロール用配列
		Dim RetVal As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		    clrDisp = FAILURE '----- 戻り値設定
		
		'########################################
		'#     パターン呼出以外の場合
		'########################################
		If Flg = 0 Then
			
			'テキストボックスクリア
			For Index = 0 To 4
				txtArray(Index).Text = vbNullString
			Next
			
			'郵便番号コントロールクリア
			impstPostNo.Value = vbNullString
			
			'マスクコントロールクリア
			For Index = 1 To 3
				immskArray(Index).Value = vbNullString
			Next
			
			'デフォルト日付設定
            imdatArray(0).Text = Format6(Today, "YYYY/MM/DD") '----- ご商談日
            imdatArray(1).Text = Format6(DateAdd6("d", CInt(m_BsnLmt), imdatArray(0).Value), "YYYY/MM/DD") '----- 商談有効期限
			
			'担当者コンボボックス作成
            cboArrayD(0).SelectedIndex = -1 '----- 担当者コンボボックスクリア
			RetVal = getPicNM(0, 0) '----- 担当者コンボボックス作成
			If RetVal <> SUCCESS Then '***** エラー時
				Exit Function '----- 処理終了
			End If
			
			'変数クリア
			m_CstCD = vbNullString '----- お客様コード
			m_CstKn = vbNullString '----- お客様名フリガナ
			m_CstFstNM = vbNullString '----- お客様名（姓）
			m_CstLstNM = vbNullString '----- お客様名（名）
			'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_S /////
			m_CstFstKn = vbNullString '----- お客様名フリガナ（姓）
			m_CstLstKn = vbNullString '----- お客様名フリガナ（名）
			'/////追加 2005/01/20 江崎 Ver4.00 調整項目No.a5対応_E /////
			
		End If
		
		'マスクコントロールクリア
		immskArray(0).Value = vbNullString
		
		'社内情報
		For Index = 0 To 2
			txtSyanai(Index).Text = vbNullString
		Next
		
		'日付コントロールクリア
		For Index = 2 To 6
            imdatArray(Index).Value = Nothing
		Next
		
		'数値コントロール１クリア
        imnumArray1(0).Text = vbNullString
        imnumArray1(2).Text = vbNullString
		
		'数値コントロール２クリア
		'********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		'' ''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
		'' ''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

		'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'    For Index = 0 To 28
		'        imnumArray2(Index).Value = 0
		'    Next
        For Index = 0 To 38
            imnumArray2(Index).Value = 0
        Next
		'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
		
		'imtextクリア
		For Index = 0 To 7
			imtxtArray(Index).Text = vbNullString
		Next
		
		'チェックボックスクリア
		For Index = 0 To 7
			chkArray(Index).Value = 0
		Next
		
		'コンボボックスクリア
        cboArrayC(3).Items.Clear()
		cboArrayC(3).Text = vbNullString
        cboArrayC(4).Items.Clear()
		cboArrayC(4).Text = vbNullString
        cboArrayC(5).Items.Clear()
		cboArrayC(5).Text = vbNullString
        cboArrayC(6).Items.Clear()
		cboArrayC(6).Text = vbNullString
		cboArrayC(9).Text = vbNullString
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        cboArrayC(12).Items.Clear()
		cboArrayC(12).Text = vbNullString
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		
		'リストボックスクリア
		cboArrayD(0).Text = vbNullString
        cboArrayD(1).Items.Clear()
        cboArrayD(1).Text = vbNullString
        cboArrayD(2).Items.Clear()
        cboArrayD(2).Text = vbNullString
		cboArrayD(3).Text = vbNullString
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		'' '    cboArrayD(7).Text = vbNullString
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		cboArrayD(8).Text = vbNullString
		cboArrayD(10).Text = vbNullString
		cboArrayD(11).Text = vbNullString
		
		'活性／非活性初期設定
		For Index = 15 To 24
            ' TODO: imnumArray2(Index).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imnumArray2(Index).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			imnumArray2(Index).Enabled = False
			imnumArray2(Index).TabStop = False
		Next
		
		'********<< 2004/12/21 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'活性／非活性初期設定(追加金額タブ税込項目)
		For Index = 29 To 37
            ' TODO: imnumArray2(Index).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
            imnumArray2(Index).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			imnumArray2(Index).Enabled = False
			imnumArray2(Index).TabStop = False
		Next
		'********<< 2004/12/21 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

		'クレジット会社
		cboArrayD(10).Enabled = False
        cboArrayD(10).FlatStyle = FlatStyle.Flat
		cboArrayD(10).TabStop = False
		'利率区分
		cboArrayD(3).Enabled = False
        cboArrayD(3).FlatStyle = FlatStyle.Flat
		cboArrayD(3).TabStop = False
		'支払回数
		cboArrayD(11).Enabled = False
        cboArrayD(11).FlatStyle = FlatStyle.Flat
		cboArrayD(11).TabStop = False
		'その他名称
		imtxtArray(2).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
        ' TODO: imtxtArray(2).Appearance = imMask6.imAppearanceConst.imFlat
        imtxtArray(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

		imtxtArray(2).Enabled = False
		imtxtArray(2).TabStop = False
		'自由設定１内容
        'imtxtArray(3).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
        ' TODO: imtxtArray(3).Appearance = imMask6.imAppearanceConst.imFlat
        imtxtArray(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		imtxtArray(3).Enabled = False
		imtxtArray(3).TabStop = False
		'自由設定２内容
        'imtxtArray(4).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
        ' TODO: imtxtArray(4).Appearance = imMask6.imAppearanceConst.imFlat
        imtxtArray(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		imtxtArray(4).Enabled = False
		imtxtArray(4).TabStop = False
		
		'########################################
		'#     コンボボックス作成
		'########################################
		'商品区分コンボボックス作成
		If getGdsType(0, 0) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'メーカー名コンボボックス作成
		If getMakerNM(0, 0) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'登録地区コンボボックス作成
		If getRgtArea(0, 0) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'修理区分コンボボックス作成
		If getRprTyp(0, 0) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'修理内容コンボボックス作成
		If getRprCont() = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'クレジット会社コンボボックス作成
		If getCrdtCo(0, 0) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'グリッド初期化
		If setTDBG(NewBsn) = FAILURE Then '***** エラー時
			Exit Function '----- 処理終了
		End If
		
		'変数初期化
		m_BsnStatus = vbNullString '----- 商談ステータスコード
		m_FrmnoHed = vbNullString '----- フレームナンバーHEAD
		m_Frmno = vbNullString '----- フレームナンバー
		m_EngnoHed = vbNullString '----- エンジンナンバーHEAD
		m_Engno = vbNullString '----- エンジンナンバー
		m_UpdDate = vbNullString '----- 更新日付
		m_GdsHstUmuFlg = 0 '----- 車両履歴有無フラグ
		m_GdsUmuFlg = 0 '----- 車両情報有無フラグ
		
		m_ChgText_Flg = NOCHANGED '----- 項目変更フラグの初期化
		m_ChgNum_Flg = NOCHANGED '----- 数値変更フラグの初期化

		'********<< 2004/12/21 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'変数初期化(消費税額)
		m_curTaxTaxAmt = 0 '----- 課税対象合計
		m_curTaxParts = 0 '----- 部品代
		m_curTaxItem = 0 '----- 用品代
		m_curTaxOil = 0 '----- 油脂代
		m_curTaxLcharge = 0 '----- 工賃計
		m_curTaxPartsItem = 0 '----- 部用品合計
		m_curTaxGdsExpstx = 0 '----- 登録諸費用
		m_curTaxRprDsct = 0 '----- 調整額
		'********<< 2004/12/21 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

		Return SUCCESS '----- 戻り値設定
		
	End Function

	'--------------------------------------
	'概要
	'削除ボタン押下時、確認メッセージを出力し、ＯＫであれば
	'グリッド上の選択されたレコードを削除する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/24                  新規作成
	'--------------------------------------
	Private Sub btnDelGrd_Click() Handles btnDelGrd.Click
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short '押下ボタン
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		With grdRprBsnD
			If .TextMatrix(.Row, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(.Row, cBUHIN_NO) <> vbNullString Or .TextMatrix(.Row, cBUNRUI) <> vbNullString Or .TextMatrix(.Row, cSAGYOU) <> vbNullString Or .TextMatrix(.Row, cTANKA) <> vbNullString Or .TextMatrix(.Row, cCOUNT) <> vbNullString Or .TextMatrix(.Row, cKOUSU) <> vbNullString Or .TextMatrix(.Row, cKOUTIN) <> vbNullString Or .Cell(VSFlex7.CellPropertySettings.flexcpChecked, .Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexUnchecked Then
				
				Ret = ZZ00_com.com_showMessage("SY01Q48", Me.hWnd, PushBtn)
				If PushBtn = MsgBoxResult.Ok Then
					.RemoveItem((.Row))
					.Rows += 1
					
					'********************<<↓↓新規追加開始　2002/02/01　三戸↓↓>>********************
					'非課税チェックに初期値０を入れる
					.TextMatrix(.Rows - 1, cKAZEI) = 0
					'********************<<↑↑新規追加終了　2002/02/01　三戸↑↑>>********************
					
				End If
			End If
		End With
		
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'現有車選択ボタン押下時、現有車選択画面のパラメータ引継関数を
	'呼び出す
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/26                  新規作成
	'--------------------------------------
	Private Sub btnGenSelect_Click() Handles btnGenSelect.Click
		
		Dim PushBtn As Short ' 押下ボタン番号
		Dim chkflg As Short ' データ有無フラグ
		Dim FrnNoH As String = "" ' フレームナンバーHEAD
		Dim FrnNo As String = "" ' フレームナンバー
		Dim Ret As Short ' 戻り値
		Dim SQLWhere As String = "" ' WHERE句
		Dim ClassOBJ1 As Object = Nothing ' クラスモジュール：共通関数
		Dim ClassOBJ2 As Object = Nothing ' クラスモジュール：画面呼出
		Dim Ted As String = "" '現有車選択時の排気量
		Dim EngenHed As String = "" '現有車選択時のエンジンヘッド
		Dim Errmsg As String = "" 'エラーメッセージ
		Dim str As String = "" 'メッセージ埋め込み
		Dim sHaiki As String = "" '排気量
        ' MODIFIED yamano 
        Dim asm1 As System.Reflection.Assembly
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'########################################
		'#     初期処理
		'########################################
		Me.Enabled = False ' 画面の抑止
		
		'お客様コードのチェック
		If m_CstCD = "" Then '***** お客様コードが設定されていない場合
			Call ZZ00_com.com_showMessage("SY01E47", Me.hWnd, PushBtn) ' メッセージ表示
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
			
		ElseIf m_CstCD = "99999999999" Then '***** お客様コードが“上様”の場合
			Call ZZ00_com.com_showMessage("SY01E47", Me.hWnd, PushBtn) ' メッセージ表示
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
			
		End If
		
        ' MODIFIED yamano CreateObject -> assembly Load
        asm1 = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ2 = asm1.CreateInstance("hitossub.Sh07001")
		'ClassOBJ2 = CreateObject6("HITOSSUB.sh07001") ' オブジェクトの生成（クラスモジュール：画面呼出）
        ' MODIFIED yamano END
		
		SQLWhere = "(cst_cd = " & ZZ00_com.com_convSQL(m_CstCD) & ") AND (del_flg = 0) "
		m_intWK = chkTbl(G_SysDb, Recordset, "TTB_GDSINF", SQLWhere, chkflg)
		'戻り値の判定
		If m_intWK = FAILURE Then '***** 異常時
			Call Sub_Yokusi_Change(False) ' 画面の抑止（エラー）
			ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
			
		ElseIf m_intWK = WARNING Then '***** 警告時
			ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
		End If
		
		If chkflg = 0 Then '***** ゼロ件の場合
			Call ZZ00_com.com_showMessage("SY01I11", Me.hWnd, PushBtn) ' メッセージ表示
			ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
		End If
		
		Call Rs_Close() ' レコードセットクローズ

		'現有車選択画面表示
		Ret = ClassOBJ2.SH07_FormOpen(ZZ00_com, G_SysDb, G_WorkDb, CurID, m_CstCD)
		
		'戻り値判定
		If Ret = SUCCESS Then '***** 正常時
			FrnNoH = ClassOBJ2.o_gds_frmhed ' フレームナンバーＨＥＡＤを取得
			FrnNo = ClassOBJ2.o_gds_frmno ' フレームナンバーを取得
		Else '***** エラー時
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "btnGenSelect_Click", CStr(Ret), "現有車遷移エラー")
			ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
			DoEvents6() ' イベントのクリア
			Me.Enabled = True ' 画面の抑止解除
			Exit Sub ' 処理終了
		End If

		'ドロップダウンの抑止
        ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = "Change"
        ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = "Change"

		If FrnNoH <> vbNullString And FrnNo <> vbNullString Then
			Ret = HaritukeKakunin(FrnNoH, FrnNo)
			Select Case Ret
				Case 1
					'データ無
					ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = vbNullString 'ドロップダウンの抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = vbNullString 'ドロップダウンの抑止解除
					Exit Sub '処理終了
				Case 2
					'ロックエラー
					Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, "SY01", "imtxtArray-LostFocus")
					ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = vbNullString 'ドロップダウンの抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = vbNullString 'ドロップダウンの抑止解除
					Exit Sub '処理終了
				Case 3
					'その他エラー
                    Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "imtxtArray_LostFocus", CStr(Ret), New String() {G_SysDb.Errors(0).Description})
					Call Sub_Yokusi_Change(False) '画面の抑止（エラー）
					ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
					DoEvents6() ' イベントのクリア
					Me.Enabled = True ' 画面の抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = vbNullString 'ドロップダウンの抑止解除
                    ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = vbNullString 'ドロップダウンの抑止解除
					Exit Sub '処理終了
			End Select
		End If
		
		'ドロップダウンの抑止解除
        ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = vbNullString
        ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = vbNullString
		
		ClassOBJ2 = Nothing ' オブジェクトの開放（クラスモジュール：画面呼出）
        ' MODIFIED yamano cleanup
        asm1 = Nothing
		
		DoEvents6() ' イベントのクリア
		Me.Enabled = True ' 画面の抑止解除
		
	End Sub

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
		Dim NotEqual As Short '上書き情報の数
		Dim i As Integer 'カウンタ
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		HaritukeKakunin = FAILURE
		
		SqlCommand = "SELECT * FROM TTB_GDSINF " & "WHERE (gds_frmhed = " & ZZ00_com.com_convSQL(FNoHed) & ") AND " & "(gds_frmno = " & ZZ00_com.com_convSQL(FNoTail) & ") AND (del_flg = 0)"
		Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", wk_Recordset)
		Select Case Ret
			Case 2
				Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "車両情報の取得")
				Return WARNING '----- 戻り値設定：警告
				'----- 処理終了
			Case 3
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "HaritukeKakunin", "車両情報取得エラー ", New String() {G_SysDb.Errors(0).Description})
				Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
				Exit Function '----- 処理終了
		End Select
		
		With wk_Recordset
			'********************<<↓↓　条件分岐修正開始　2001/12/04　三戸　↓↓>>********************
			If imtxtArray(0).Text <> vbNullString Then
				If imtxtArray(0).Text <> NullChang(.Fields("gds_frmhed").Value) Then
					str = "フレームナンバーヘッド"
					NotEqual += 1
				End If
			Else
				If imtxtArray(0).Text <> NullChang(.Fields("gds_frmhed").Value) Then
					NotEqual += 1
				End If
			End If
			
			If imtxtArray(1).Text <> vbNullString Then
				If imtxtArray(1).Text <> NullChang(.Fields("gds_frmno").Value) Then
					str = "フレームナンバー"
					NotEqual += 1
				End If
			Else
				If imtxtArray(1).Text <> NullChang(.Fields("gds_frmno").Value) Then
					NotEqual += 1
				End If
			End If
			
            If Not imdatArray(6).Value Is Nothing Then
                If imdatArray(6).Value <> .Fields("gds_chkdate").Value Then
                    str = "次回点検"
                    NotEqual += 1
                End If
            Else
                If imdatArray(6).Value <> .Fields("gds_chkdate").Value Then
                    NotEqual += 1
                End If
            End If
			
            If Not imdatArray(2).Value Is Nothing Then
                If Format6(imdatArray(2).Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    str = "初年度登録"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatArray(2).Value, "YYYYMMDD") <> Format6(.Fields("gds_rgtfstdate").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If
			
            If Not imdatArray(4).Value Is Nothing Then
                If Format6(imdatArray(4).Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    str = "車検期限"
                    NotEqual += 1
                End If
            Else
                If Format6(imdatArray(4).Value, "YYYYMMDD") <> Format6(.Fields("gds_motlmt").Value, "YYYYMMDD") Then
                    NotEqual += 1
                End If
            End If

            If imnumArray1(2).Text <> vbNullString Then
                If imnumArray1(2).Text <> NullChang(.Fields("gds_milarge").Value) Then
                    str = "走行距離"
                    NotEqual += 1
                End If
            Else
                If imnumArray1(2).Text <> NullChang(.Fields("gds_milarge").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtArray(7).Text <> vbNullString Then
                If imtxtArray(7).Text <> NullChang(.Fields("gds_rgtno").Value) Then
                    str = "登録（番号）"
                    NotEqual += 1
                End If
            Else
                If imtxtArray(7).Text <> NullChang(.Fields("gds_rgtno").Value) Then
                    NotEqual += 1
                End If
            End If

            If imtxtArray(6).Text <> vbNullString Then
                If imtxtArray(6).Text <> NullChang(.Fields("gds_rgtkana").Value) Then
                    str = "登録番号（かな）"
                    NotEqual += 1
                End If
            Else
                If imtxtArray(6).Text <> NullChang(.Fields("gds_rgtkana").Value) Then
                    NotEqual += 1
                End If
            End If

            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            If cboArrayC(12).Text <> vbNullString Then
                If cboArrayC(12).Text <> NullChang(.Fields("gds_rgtarea").Value) Then
                    str = "登録番号（地区）"
                    NotEqual += 1
                End If
            Else
                If cboArrayC(12).Text <> NullChang(.Fields("gds_rgtarea").Value) Then
                    NotEqual += 1
                End If
            End If
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

            If imnumArray1(0).Text <> vbNullString Then
                If imnumArray1(0).Text <> NullChang(.Fields("gds_ted").Value) Then
                    str = "排気量"
                    NotEqual += 1
                End If
            Else
                If imnumArray1(0).Text <> NullChang(.Fields("gds_ted").Value) Then
                    NotEqual += 1
                End If
            End If
            '********************<<↑↑　条件分岐修正終了　2001/12/04　三戸　↑↑>>********************

            '
            If NotEqual > 1 Then
                str = "車両情報"
            End If

            If .RecordCount <> 0 Then
                Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value) '----- 商品区分
                Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value) '----- メーカー
                cboArrayC(3).Text = NullChang(.Fields("gds_model").Value) '----- 商品機種
                cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- 商品タイプ
                cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- 商品カラー
                cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 年式
                imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 排気量

                '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
                cboArrayC(12).Text = NullChang(.Fields("gds_rgtarea").Value) '----- 登録番号（地区)
                '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

                imtxtArray(6).Text = NullChang(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
                imtxtArray(7).Text = NullChang(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
                imnumArray1(2).Text = NullChang(.Fields("gds_milarge").Value) '----- 走行距離
                imtxtArray(0).Text = NullChang(.Fields("gds_frmhed").Value) '-----フレームナンバーHEAD
                imtxtArray(1).Text = NullChang(.Fields("gds_frmno").Value) '-----フレームナンバー
                imdatArray(2).Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
                imdatArray(4).Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限年月日
                imdatArray(6).Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日
                txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 社内機種
                txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 社内タイプ
                txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- HES名
                m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- エンジンナンバーHEAD
                m_Engno = NullChang(.Fields("gds_engno").Value) '----- エンジンナンバー
            End If

        End With

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '見積内容取込ボタン押下時、ＣＳＶファイルより
    'データを取得し、グリッド上に追加出力する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '返り値
    '履歴
    '           2001/08/20                  新規作成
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

        m_ChgNum_Flg = CHANGED

        '自画面抑止解除
        DoEvents6()
        Me.Enabled = True
        With grdRprBsnD
            grdRprBsnD.TopRow = 1
            grdRprBsnD.Row = 1
            grdRprBsnD.Col = 0
        End With
    End Sub

    '--------------------------------------
    '概要
    'グリッド上にデータが存在するかチェックを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    '返り値　   , O , チェック結果（SUCCESS：データなし　FAILURE：データ有り）
    '履歴
    '           2001/08/23                  新規作成
    '--------------------------------------
    Private Function chkGDataUmu() As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        chkGDataUmu = FAILURE

        With wk_Recordset

            If IsNull6(.Fields("parts_wrknm").Value) = False Then '----- 整備内容
                Exit Function
            End If

            If IsNull6(.Fields("parts_no").Value) = False Then '----- 部品番号
                Exit Function
            End If

            If IsNull6(.Fields("group_cd").Value) = False Then '----- 分類
                Exit Function
            End If

            If IsNull6(.Fields("wrktype_cd").Value) = False Then '----- 作業
                Exit Function
            End If

            If IsNull6(.Fields("prc").Value) = False Then '----- 単価
                Exit Function
            End If

            If IsNull6(.Fields("cnt").Value) = False Then '----- 数量
                Exit Function
            End If

            If IsNull6(.Fields("hour").Value) = False Then '----- 工数
                Exit Function
            End If

            If IsNull6(.Fields("lcharge").Value) = False Then '----- 工賃
                Exit Function
            End If

        End With

        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'CSVファイルよりデータを取得し、データのチェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/09/01                  新規作成
	'           2004/12/22                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function getCsvData() As Short
		
		Dim Cnt As Integer ' 汎用カウンタ
		Dim nlnFileNum As Short ' 読込ファイルのファイルナンバー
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
		
		'********<< 2004/12/22 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Dim wkCalcTax As Decimal '作業用消費税率(税率 / 100 + 1)
		'********<< 2004/12/22 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getCsvData = FAILURE ' 戻り値設定
		
		'********************<<↓↓新規追加開始　2001/12/11　三戸↓↓>>********************
		Dim HOPSDir As String = "" 'HOPSファイルの格納ディレクトリ名
		
		'ファイルパス取得
		Ret = ZZ00_com.com_getEnvParam("PATH_HOPSDATA", HOPSDir)
		Select Case Ret
			Case 1
				'ファイル無しエラー
				Call ZZ00_com.com_showMessage("SY01E44", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
				Exit Function ' 処理終了
				
			Case 2, 3
				'その他エラー
				Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCsvData", CStr(Ret), "CSVファイルパス取得エラー") ' メッセージ出力（エラー）
				Exit Function ' 処理終了
				
		End Select
		
		'CancelError プロパティをTrueに設定
		CommonDialog1.CancelError = True
		
		'Flags プロパティ設定
		CommonDialog1.Flags = MSComDlg.FileOpenConstants.cdlOFNHideReadOnly
		
		'リスト ボックスに表示されるフィルタ設定
		CommonDialog1.Filter = "ＣＳＶファイル(*.csv)|*.csv|"
		
		'デフォルトのディレクトリ設定
		CommonDialog1.InitDir = HOPSDir
		
		' [ファイルを開く] ダイアログ ボックス表示
		CommonDialog1.ShowOpen()
		
		'キャンセル押下時、処理を抜ける
		If Err.Number = 32755 Then
			Exit Function
		End If
		
		FilePath = CommonDialog1.FileName
		
		'********************<<↑↑新規追加終了　2001/12/11　三戸↑↑>>********************
		
		nlnFileNum = FreeFile6()
		FileOpen6(nlnFileNum, FilePath, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1)
		
		If Err.Number <> 0 Then
			'ファイルオープンエラー
			Call ZZ00_com.com_showMessage("SY01E44", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
			Exit Function ' 処理終了
		End If
		
		FileLineNo = 0
		
		Cnt = 0
		
		'/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_S /////
		'明細行の最終入力行取得
		With grdRprBsnD
			For i = .FixedRows To .Rows - 1
                If .TextMatrix(i, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(i, cBUHIN_NO) <> vbNullString Or .TextMatrix(i, cBUNRUI) <> vbNullString Or .TextMatrix(i, cSAGYOU) <> vbNullString Or .TextMatrix(i, cTANKA) <> vbNullString Or .TextMatrix(i, cCOUNT) <> vbNullString Or .TextMatrix(i, cKOUSU) <> vbNullString Or .TextMatrix(i, cKOUTIN) <> vbNullString Or .Cell(VSFlex7.CellPropertySettings.flexcpChecked, i, cKAZEI) = VSFlex7.CellCheckedSettings.flexChecked Then
                    Cnt = i
                End If
			Next
		End With
		'/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_E /////
		
		'退避
		With grdRprBsnD
            ' TODO: CELL TEST OK
            grdOldVal = ZZ00_com.GetGridCellRangeVB6VSFlex(grdRprBsnD, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
        End With
		grdRprBsnD.Redraw = VSFlex7.RedrawSettings.flexRDNone

		'********<< 2004/12/22 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		'作業用消費税率(税率 / 100 + 1)
		If m_Tax = "" Then
			wkCalcTax = 1
		Else
			wkCalcTax = CDec(m_Tax) / 100 + 1
		End If
		'********<< 2004/12/22 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

		Do While Not EOF6(nlnFileNum)
			
			FileLine = FileLineInput6(nlnFileNum) ' ファイル読み込み
			
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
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
						With grdRprBsnD
                            ' TODO: CELL TEST みなしOK
                            ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
						End With
						
						Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, "ヘッダ行") ' メッセージ出力（エラー）
						FileClose6(nlnFileNum) ' ファイルクローズ
						Exit Function
				End Select
				
				'対象ファイルがVer2以降の場合、バージョン識別をチェック
				'*** HITOS改造Ver2.01では、HOPSVer2ファイルのみ固定で対応します ***
				If nHopsVerFlg = 2 Then
					
					'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					If VB.Left(FileLine, 7) = HOPSVER2 Then
						'Ver2の場合、なにもしない
					ElseIf VB.Left(FileLine, 7) = HOPSVER3 Then
						'HITOS改造Ver4.00で、HOPSVer3に対応します。
						nHopsVerFlg = 3
					Else
						'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
						'退避情報の復活
						With grdRprBsnD
                            ' TODO: CELL TEST みなしOK
                            ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) '----- 明細グリッド
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
						End With
						Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, "ヘッダ行") ' メッセージ出力（エラー）
						FileClose6(nlnFileNum) ' ファイルクローズ
						Exit Function
					End If
					
					'対象ファイルがVer2以降の場合、ファイルの２行目からがデータ行
					'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
					If nHopsVerFlg >= 2 Then
						FileLine = FileLineInput6(nlnFileNum) ' ファイル読み込み
					End If
					'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				End If
			End If
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
			
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_S /////
			'************************************************************
			'*      グリッドの行数チェック
			'************************************************************
			If Cnt > 119 Then '***** 明細グリッドが１２０件を超えてしまう場合
				
				'退避情報の復活
				With grdRprBsnD
                    ' TODO: CELL TEST みなしOK
                    ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) '----- 明細グリッド
                    .Redraw = VSFlex7.RedrawSettings.flexRDDirect
				End With
				
				Call ZZ00_com.com_showMessage("SY01E98", Me.hWnd, PushBtn) ' メッセージ出力（エラー）
				FileClose6(nlnFileNum) ' ファイルクローズ
				Exit Function ' 処理終了
			End If
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No210対応_E /////
			
			'************************************************************
			'*      件数チェック
			'************************************************************
			'/////修正 2002/11/11 橋本 Ver2.01 調整項目No210対応_S /////
			If FileLineNo > 119 Then '***** データが１２０件以上あった場合
				'/////修正 2002/11/11 橋本 Ver2.01 調整項目No210対応_E /////
				
				'退避情報の復活
				With grdRprBsnD
                    ' TODO: CELL TEST みなしOK
                    ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                    .Redraw = VSFlex7.RedrawSettings.flexRDDirect
				End With
				
				Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, FileLineNo) ' メッセージ出力（エラー）
				FileClose6(nlnFileNum) ' ファイルクローズ
				Exit Function ' 処理終了
			End If
			
			FileLineNo += 1 ' カウントアップ
			
			'************************************************************
			'*      単項目チェック
			'************************************************************
			'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If CheckData(FileLine, FileLineNo, SpltData2, nHopsVerFlg) = FAILURE Then '***** チェックエラー時
				'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				'エラーメッセージは呼び先で表示
				'退避情報の復活も呼び先で実行
				FileClose6(nlnFileNum) ' ファイルクローズ
				Exit Function ' 処理終了
			End If
			
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No1024-1対応_S /////
			'************************************************************
			'*      部品名の「*」を「半角スペース」に変換
			'************************************************************
			SpltData2(1) = Replace(SpltData2(1), "*", " ")
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No1024-1対応_E /////
			
			'************************************************************
			'*      フォーマットチェック
			'************************************************************
			'/////修正 2002/11/08 橋本 Ver2.01 調整項目No115対応_S /////
			'/////修正 2002/11/21 橋本 Ver2.01 HUT21-008対応_S /////
			'数量に対するフォーマットチェックは、Ver2以降の場合のみ行う
			'********<< 2004/12/27 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If nHopsVerFlg >= 2 Then
				If SpltData2(IIf(CShort(nHopsVerFlg = 2), 6, 7)) <> "" Then
					If Mid(SpltData2(IIf(CShort(nHopsVerFlg = 2), 6, 7)), 4, 1) <> "." Then '***** 数量の４桁目が小数点固定ではない場合
						'********<< 2004/12/27 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
						'退避情報の復活
						With grdRprBsnD
                            ' TODO: CELL TEST みなしOK
                            ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
						End With
						
						Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
						FileClose6(nlnFileNum) ' ファイルクローズ
						Exit Function ' 処理終了
					End If
				End If
			End If
			'/////修正 2002/11/21 橋本 Ver2.01 HUT21-008対応_E /////
			'/////修正 2002/11/08 橋本 Ver2.01 調整項目No115対応_E /////
			
			'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			If nHopsVerFlg <= 2 Then
				If SpltData2(7) <> "" Then
					If Mid(SpltData2(7), 4, 1) <> "." Then '***** 工数の４桁目が小数点固定ではない場合
						
						'退避情報の復活
						With grdRprBsnD
                            ' TODO: CELL TEST みなしOK
                            ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
						End With
						
						Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
						FileClose6(nlnFileNum) ' ファイルクローズ
						Exit Function ' 処理終了
					End If
				End If
			ElseIf nHopsVerFlg = 3 Then
				If SpltData2(8) <> "" Then
					If Mid(SpltData2(8), 4, 1) <> "." Then '***** 工数の４桁目が小数点固定ではない場合
						
						'退避情報の復活
						With grdRprBsnD
                            ' TODO: CELL TEST みなしOK
                            ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
                            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
						End With
						
						Call ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) ' メッセージ出力（エラー）
						FileClose6(nlnFileNum) ' ファイルクローズ
						Exit Function ' 処理終了
					End If
				End If
			End If
			'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			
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
			With grdRprBsnD
				.TextMatrix(Cnt + 1, cSEIBI_NAIYOU) = SpltData2(1) '作業内容
				.TextMatrix(Cnt + 1, cBUHIN_NO) = SpltData2(2) '部品番号
				.TextMatrix(Cnt + 1, cBUNRUI) = Group '分類
				.TextMatrix(Cnt + 1, cSAGYOU) = Sagyou '作業
				
				'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'Ver識別
				If nHopsVerFlg <= 2 Then 'Ver1・Ver2の場合、税抜き金額より税込金額を計算する
					'単価(税込)、単価(税抜)、消費税額(単価)を設定
					If SpltData2(5) = "" Then '単価未入力
						.TextMatrix(Cnt + 1, cTANKA) = SpltData2(5)
						.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = SpltData2(5)
						.TextMatrix(Cnt + 1, cTAX_TANKA) = SpltData2(5)
					Else
						'課税区分
						If SpltData2(9) = "1" Then '課税区分：課税
							.TextMatrix(Cnt + 1, cTANKA) = CStr(Fix(CInt(SpltData2(5)) * wkCalcTax))
							.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = CStr(CInt(SpltData2(5)))
							.TextMatrix(Cnt + 1, cTAX_TANKA) = .TextMatrix(Cnt + 1, cTANKA) - .TextMatrix(Cnt + 1, cTANKA_ZEINUKI)
						Else '課税区分：非課税
							.TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(5)))
							.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = CStr(CInt(SpltData2(5)))
							.TextMatrix(Cnt + 1, cTAX_TANKA) = "0"
						End If
					End If
				ElseIf nHopsVerFlg = 3 Then 'Ver3の場合、税込金額より税抜き金額を計算する
					'単価(税込)、単価(税抜)、消費税額(単価)を設定
					If SpltData2(6) = "" Then '単価(税込)未入力
						.TextMatrix(Cnt + 1, cTANKA) = SpltData2(6)
						.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = SpltData2(6)
						.TextMatrix(Cnt + 1, cTAX_TANKA) = SpltData2(6)
					Else
						'課税区分
						If SpltData2(11) = "1" Then '課税区分：課税
							.TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(6)))
							.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = CStr(fnc_ZeinukiKingaku(CDec(SpltData2(6)), m_Tax))
							.TextMatrix(Cnt + 1, cTAX_TANKA) = .TextMatrix(Cnt + 1, cTANKA) - .TextMatrix(Cnt + 1, cTANKA_ZEINUKI)
						Else '課税区分：非課税
							.TextMatrix(Cnt + 1, cTANKA) = CStr(CInt(SpltData2(6)))
							.TextMatrix(Cnt + 1, cTANKA_ZEINUKI) = CStr(CInt(SpltData2(6)))
							.TextMatrix(Cnt + 1, cTAX_TANKA) = "0"
						End If
					End If
					
				End If
				
				'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				''/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
				''/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
				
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
				'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				''/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
				''/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
				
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
				
				'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'********<< 2004/12/22 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				'Ver識別
				If nHopsVerFlg <= 2 Then 'Ver1・Ver2の場合、税抜き金額より税込金額を計算する
					'工賃(税込)、工賃(税抜)、消費税額(工賃)を設定
					If SpltData2(8) = "" Then '工賃未入力
						.TextMatrix(Cnt + 1, cKOUTIN) = SpltData2(8)
						.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = SpltData2(8)
						.TextMatrix(Cnt + 1, cTAX_KOUTIN) = SpltData2(8)
					Else
						'課税区分
						If SpltData2(9) = "1" Then '課税区分：課税
							.TextMatrix(Cnt + 1, cKOUTIN) = CStr(Fix(CInt(SpltData2(8)) * wkCalcTax))
							.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = CStr(CInt(SpltData2(8)))
							.TextMatrix(Cnt + 1, cTAX_KOUTIN) = .TextMatrix(Cnt + 1, cKOUTIN) - .TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI)
						Else '課税区分：非課税
							.TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(8)))
							.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = CStr(CInt(SpltData2(8)))
							.TextMatrix(Cnt + 1, cTAX_KOUTIN) = "0"
						End If
					End If
				ElseIf nHopsVerFlg = 3 Then 'Ver3の場合、税込金額より税抜き金額を計算する
					'工賃(税込)、工賃(税抜)、消費税額(工賃)を設定
					If SpltData2(10) = "" Then '工賃(税込)未入力
						.TextMatrix(Cnt + 1, cKOUTIN) = SpltData2(10)
						.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = SpltData2(10)
						.TextMatrix(Cnt + 1, cTAX_KOUTIN) = SpltData2(10)
					Else
						'課税区分
						If SpltData2(11) = "1" Then '課税区分：課税
							.TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(10)))
							.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = CStr(fnc_ZeinukiKingaku(CDec(SpltData2(10)), m_Tax))
							.TextMatrix(Cnt + 1, cTAX_KOUTIN) = .TextMatrix(Cnt + 1, cKOUTIN) - .TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI)
						Else '課税区分：非課税
							.TextMatrix(Cnt + 1, cKOUTIN) = CStr(CInt(SpltData2(10)))
							.TextMatrix(Cnt + 1, cKOUTIN_ZEINUKI) = CStr(CInt(SpltData2(10)))
							.TextMatrix(Cnt + 1, cTAX_KOUTIN) = "0"
						End If
					End If
					
				End If
				'********<< 2004/12/22 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

				.Row = Cnt + 1
				.Col = cKAZEI
				'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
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
				'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
				
				Call CalcSmallSum(ByVal6(.TextMatrix(Cnt + 1, cTANKA)), ByVal6(.TextMatrix(Cnt + 1, cCOUNT)), ByVal6(.TextMatrix(Cnt + 1, cKOUSU)), ByVal6(.TextMatrix(Cnt + 1, cKOUTIN)), smallsum)
				.TextMatrix(Cnt + 1, cSMALL_SUM) = smallsum
			End With
			
			Cnt += 1 ' カウントアップ
			
		Loop
		grdRprBsnD.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		
		FileClose6(nlnFileNum) ' ファイルクローズ
		
		Return SUCCESS ' 戻り値設定
		
	End Function

	'--------------------------------------
	'概要
	' CSVデータに対するチェック設定を行い、単項目毎のチェックを行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/28                  新規作成
	'           2005/01/04                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	Private Function CheckData(ByVal FileLine As String, ByVal FileLineNo As Integer, ByRef SpltData() As String, ByVal nVerNo As Short) As Short
		'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Dim CheckContent As gtypCheckContent '単項目チェック方法
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		CheckData = FAILURE

		'********<< 2005/01/04 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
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
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
			CheckContent.CheckDetail(7).AbleChar = GCHECKCHAR_NUMBER & "." '数量
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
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
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
			CheckContent.CheckDetail(7).MaxLength = 5 '数量
			'/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////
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
		
		'********<< 2005/01/04 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		'----- 単項目チェック
		If gCheckSingleItem(FileLine, FileLineNo, CheckContent, SpltData) = FAILURE Then
			
			With grdRprBsnD
                ' TODO: CELL TEST OK
                ZZ00_com.SetGridCellRangeVB6VSFlex(grdRprBsnD, grdOldVal, .FixedRows, .FixedCols, .Rows - 1, .Cols - 1)
				.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			End With
			
			If ZZ00_com.com_showMessage("SY01E45", Me.hWnd, PushBtn, CStr(FileLineNo)) = FAILURE Then
				Exit Function
			End If
			Exit Function
		End If
		
		Return SUCCESS
		
	End Function

	'**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub cboArrayC_ChangeText(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 3, 4, 5, 6
				Call setBuyCarMTCY()
		End Select
		
	End Sub
	
	'**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub cboArrayC_Click(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 3, 4, 5, 6
				Call setBuyCarMTCY()
		End Select
		
	End Sub
	
	'**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'--------------------------------------
	'概要
	'コンボボックスの絞りこみを行う
	'Got_Focusで格納した退避データとLostFocus発生後のデータを比較
	'同一の場合は変更なしと判断し、処理を終了する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'Index       , I ,クリックされたコンボボックスのIndex
	'戻り値
	'無し
	'履歴
	'           2001/09/14          新規作成
	'--------------------------------------
	Private Sub cboArrayC_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)
		
		Dim str As String = "" '値退避用
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 3, 4, 5, 6
				'データが変更されていない場合
                If m_HideData = cboArrayC(Index).SelectedIndex Then
                    Exit Sub
                End If
			Case Else
				'データが変更されていない場合
				If m_HideData = cboArrayC(Index).Text Then
					Exit Sub
				End If
		End Select
		
		'コンボボックス絞込み関数をCALL
		If SqueezeCmb(Index) = FAILURE Then
			'エラー
			Exit Sub
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'IMEモードの設定をおこなう
	'担当者
	'河野
	'ﾊﾟﾗﾒｰﾀ
	'引数名
	'Index       , I ,クリックされたコンボボックスのIndex
	'戻り値
	'無し
	'履歴
	'           2001/09/14          新規作成
	'--------------------------------------
	Private Sub cboArrayC_LostFocus(ByRef Index As Short)
		On Error Resume Next
		Err.Clear()
		Dim str As String = ""
		Dim nRtn As Integer
		
		'半角モードにセット
        ' TODO: Call ZZ00_com.com_FepSet(cboArrayC(Index).hWnd, 1)
		
		If Index <> 3 And Index <> 4 And Index <> 5 And Index <> 6 Then
			Exit Sub
		End If
		
        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)

        'If (Me.ActiveControl IsNot cboArrayD(1)) And (Me.ActiveControl IsNot cboArrayD(2)) And (Me.ActiveControl IsNot cboArrayC(3)) And (Me.ActiveControl IsNot cboArrayC(4)) And (Me.ActiveControl IsNot cboArrayC(5)) And (Me.ActiveControl IsNot cboArrayC(6)) Then
        '絞込み時に表示する文字列設定
        Select Case Index
            Case 1
                str = "商品区分"
            Case 2
                str = "メーカー"
            Case 3
                str = "機種"
            Case 4
                str = "タイプ"
            Case 5
                str = "カラー"
            Case 6
                str = "年式"
        End Select
        '排気量・フレームナンバーの取得

        nRtn = SetHaikiryou(str)

        If nRtn <> SUCCESS Then
            'エラーメッセージは呼び先で表示している
            Exit Sub
        End If
        'End If
        'modified yukuta end

	End Sub

	Private Sub cboArrayD_Click(ByRef Index As Short)
		
		Dim Ret As Short '戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 1, 2
				Exit Sub
		End Select
		
		'抑止判断
        ' $TODO: (要)妥当性確認: If cboArrayD(Index).Tag <> vbNullString Then
        '      Exit Sub
        'End If

        'ロード中のイベント回避
        ' $TODO: (要)妥当性確認: If cboArrayD(Index).Tag <> "" Then '***** "Tag"に値が入っていた場合
        'Exit Sub '----- 処理終了
        'End If

        'データが変更されていない場合何もしない
        If m_HideData = cboArrayD(Index).Text Then
            Exit Sub
        End If

        '対象コンボボックスの判定
        '   Index = 2 : メーカー
        '   Index = 3 : 機種
        '   Index = 4 : タイプ
        '   Index = 5 : カラー
        Select Case Index
            Case 1, 2
                'メーカーが指定されていない場合、何もしない
                If cboArrayD(2).Text = vbNullString Then
                    Exit Sub
                End If
            Case 10, 11, 3
                'クレジット会社関連処理
                Ret = SetCredit(Index)
                Exit Sub
            Case Else
                Exit Sub
        End Select

        'コンボボックス絞込み関数をCALL
        If SqueezeCmb(Index) = FAILURE Then
            'エラー
            Exit Sub
        End If
		
	End Sub

	'--------------------------------------
	'概要
	'コンボボックスの絞りこみを行う
	'Got_Focusで格納した退避データとLostFocus発生後のデータを比較
	'同一の場合は変更なしと判断し、処理を終了する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'Index       , I ,クリックされたコンボボックスのIndex
	'戻り値
	'無し
	'履歴
	'           2001/09/14          新規作成
	'--------------------------------------
	Private Sub cboArrayD_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)
		
		Dim Ret As Short '戻り値
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Select Case Index
			Case 1, 2
			Case Else
				Exit Sub
		End Select
		
		'抑止判断
        ' $TODO: (要)妥当性確認: If cboArrayD(Index).Tag <> vbNullString Then
        '      Exit Sub
        'End If

        'ロード中のイベント回避
        ' $TODO: (要)妥当性確認: If cboArrayD(Index).Tag <> "" Then '***** "Tag"に値が入っていた場合
        'Exit Sub '----- 処理終了
        'End If

        'データが変更されていない場合何もしない
        If m_HideData = cboArrayD(Index).SelectedIndex Then
            Exit Sub
        End If

        'コンボボックス絞込み関数をCALL
        If SqueezeCmb(Index) = FAILURE Then
            'エラー
            Exit Sub
        End If
		
	End Sub

	Private Sub cboArrayD_LostFocus(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		Dim str As String = ""
		Dim nRtn As Integer
		
		If Index <> 1 And Index <> 2 Then
			Exit Sub
		End If
		
		'商品情報取得関数をCall
		
		If (Me.ActiveControl IsNot cboArrayD(1)) And (Me.ActiveControl IsNot cboArrayD(2)) And (Me.ActiveControl IsNot cboArrayC(3)) And (Me.ActiveControl IsNot cboArrayC(4)) And (Me.ActiveControl IsNot cboArrayC(5)) And (Me.ActiveControl IsNot cboArrayC(6)) Then
			'絞込み時に表示する文字列設定
			Select Case Index
				Case 1
					str = "商品区分"
				Case 2
					str = "メーカー"
				Case 3
					str = "機種"
				Case 4
					str = "タイプ"
				Case 5
					str = "カラー"
				Case 6
					str = "年式"
			End Select
			'排気量・フレームナンバーの取得
			
			nRtn = SetHaikiryou(str)
			
			If nRtn <> SUCCESS Then
				'エラーメッセージは呼び先で表示している
				Exit Sub
			End If
		End If
		
    End Sub

    'Private Sub frmSY01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
    '    'modified yukuta start
    '    'IME制御（アクティブ時にＩＭＥが「無変換」になるのを防ぐための処理）
    '    Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
    '    'modified yuktua end
    'End Sub


	'--------------------------------------
	'概要
	'フォームロード処理を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/20      新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim Index As Short '----- Imageコントロール配列用
		Dim Ret As Short '----- 戻り値
		Dim PushBtn As Short '----- 押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'########################################
		'#     初期処理
        '########################################

        'Me.cboArrayDコレクションの初期化
        Dim arrayD As System.Windows.Forms.ComboBox() = {cboArrayD_000, cboArrayD_001, cboArrayD_002, cboArrayD_003, _
            Nothing, Nothing, Nothing, cboArrayD_007, cboArrayD_008, Nothing, cboArrayD_010, cboArrayD_011}
        For Each cb As System.Windows.Forms.ComboBox In arrayD
            cboArrayD.Add(cb)
        Next
        'Me.cboArrayCコレクションの初期化
        Dim arrayC As System.Windows.Forms.ComboBox() = {Nothing, Nothing, Nothing, cboArrayC_003, _
            cboArrayC_004, cboArrayC_005, cboArrayC_006, Nothing, Nothing, cboArrayC_009, Nothing, Nothing, _
            cboArrayC_012}
        For Each cb As System.Windows.Forms.ComboBox In arrayC
            cboArrayC.Add(cb)
        Next
        'キー入力イベント登録(cboArrayC)
        ZZ00_com.hitoscom_CombboxList_Changetext_register(cboArrayC, New hitoscom.Common.hitoscom_CombboxList_Changetext_vb6(AddressOf Me.cboArrayC_ChangeText))
        ZZ00_com.hitoscom_CombboxList_Click_register(cboArrayC, New hitoscom.Common.hitoscom_CombboxList_Click_vb6(AddressOf Me.cboArrayC_Click))
        ZZ00_com.hitoscom_CombboxList_Focusmove_register(cboArrayC, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboArrayC_FocusMove))
        ZZ00_com.hitoscom_CombboxList_Gotfocus_register(cboArrayC, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboArrayC_GotFocus))
        ZZ00_com.hitoscom_CombboxList_Lostfocus_register(cboArrayC, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboArrayC_LostFocus))
        'キー入力イベント登録(cboArrayD)
        ZZ00_com.hitoscom_CombboxList_Click_register(cboArrayD, New hitoscom.Common.hitoscom_CombboxList_Click_vb6(AddressOf Me.cboArrayD_Click))
        ZZ00_com.hitoscom_CombboxList_Focusmove_register(cboArrayD, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboArrayD_FocusMove))
        ZZ00_com.hitoscom_CombboxList_Gotfocus_register(cboArrayD, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboArrayD_GotFocus))
        ZZ00_com.hitoscom_CombboxList_Lostfocus_register(cboArrayD, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboArrayD_LostFocus))
        '  Me.imtxtArray = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)
        '   (imtxtArray_003, imtxtArray_004, imtxtArray_005, imtxtArray_002, imtxtArray_006, imtxtArray_007, imtxtArray_000, imtxtArray_001)
        'Me.imtxtArray_004コレクションの初期化
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {imtxtArray_000, imtxtArray_001, imtxtArray_002, _
            imtxtArray_003, imtxtArray_004, imtxtArray_005, imtxtArray_006, imtxtArray_007}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imtxtArray.Add(cb)
        Next
        'キー入力イベント登録(imtxtArray)
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(imtxtArray, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxtArray_Change))
        ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(imtxtArray, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imtxtArray_GotFocus))
        ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(imtxtArray, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imtxtArray_LostFocus))
        'Me.immskArray = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcMask)(immskArray_001, immskArray_003, immskArray_002, immskArray_000)
        Me.immskArray.Add(immskArray_000)
        Me.immskArray.Add(immskArray_001)
        Me.immskArray.Add(immskArray_002)
        Me.immskArray.Add(immskArray_003)
        'Me.imnumArray1 = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnumArray1_002, imnumArray1_000)
        Dim arrayN As GrapeCity.Win.Editors.GcNumber() = {imnumArray1_000, Nothing, imnumArray1_002}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN
            imnumArray1.Add(cb)
        Next
        'キー入力イベント登録(imnumArray1)
        ZZ00_com.hitoscom_GcNumberList_KeyDown_register(imnumArray1, New hitoscom.Common.hitoscom_GcNumberList_KeyDown_vb6(AddressOf Me.imnumArray1_KeyDown))
        'Me.imnumArray2 = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnumArray2_010, imnumArray2_015, imnumArray2_016, imnumArray2_017, imnumArray2_018, imnumArray2_019, imnumArray2_020, imnumArray2_021, imnumArray2_022, imnumArray2_023, imnumArray2_024, imnumArray2_004, imnumArray2_005, imnumArray2_007, imnumArray2_006, imnumArray2_008, imnumArray2_009, imnumArray2_011, imnumArray2_012, imnumArray2_014, imnumArray2_013, imnumArray2_003, imnumArray2_029, imnumArray2_030, imnumArray2_031, imnumArray2_032, imnumArray2_033, imnumArray2_034, imnumArray2_035, imnumArray2_036, imnumArray2_037, imnumArray2_000, imnumArray2_001, imnumArray2_002, imnumArray2_025, imnumArray2_026, imnumArray2_027, imnumArray2_028)
        Dim arrayN2 As GrapeCity.Win.Editors.GcNumber() = { _
            imnumArray2_000, imnumArray2_001, imnumArray2_002, imnumArray2_003, imnumArray2_004, _
            imnumArray2_005, imnumArray2_006, imnumArray2_007, imnumArray2_008, imnumArray2_009, _
            imnumArray2_010, imnumArray2_011, imnumArray2_012, imnumArray2_013, imnumArray2_014, _
            imnumArray2_015, imnumArray2_016, imnumArray2_017, imnumArray2_018, imnumArray2_019, _
            imnumArray2_020, imnumArray2_021, imnumArray2_022, imnumArray2_023, imnumArray2_024, _
            imnumArray2_025, imnumArray2_026, imnumArray2_027, imnumArray2_028, imnumArray2_029, _
            imnumArray2_030, imnumArray2_031, imnumArray2_032, imnumArray2_033, imnumArray2_034, _
            imnumArray2_035, imnumArray2_036, imnumArray2_037, imnumArray2_038}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN2
            imnumArray2.Add(cb)
        Next
        'キー入力イベント登録(imnumArray2)
        ZZ00_com.hitoscom_GcNumberList_KeyDown_register(imnumArray2, New hitoscom.Common.hitoscom_GcNumberList_KeyDown_vb6(AddressOf Me.imnumArray2_KeyDown))
        ZZ00_com.hitoscom_GcNumberList_Change_register(imnumArray2, New hitoscom.Common.hitoscom_GcNumberList_Change_vb6(AddressOf Me.imnumArray2_Change))
        ZZ00_com.hitoscom_GcNumberList_Gotfocus_register(imnumArray2, New hitoscom.Common.hitoscom_GcNumberList_Gotfocus_vb6(AddressOf Me.imnumArray2_GotFocus))
        ZZ00_com.hitoscom_GcNumberList_Lostfocus_register(imnumArray2, New hitoscom.Common.hitoscom_GcNumberList_Lostfocus_vb6(AddressOf Me.imnumArray2_LostFocus))
        'Me.imdatArray = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdatArray_003, imdatArray_004, imdatArray_005, imdatArray_006, imdatArray_002, imdatArray_000, imdatArray_001)
        Dim arrayDa As GrapeCity.Win.Editors.GcDate() = {imdatArray_000, imdatArray_001, imdatArray_002, imdatArray_003, imdatArray_004, imdatArray_005, imdatArray_006}
        For Each cb As GrapeCity.Win.Editors.GcDate In arrayDa
            imdatArray.Add(cb)
        Next
        ' EventDelegateの追加(imdatArray)
        ZZ00_com.hitoscom_GcDateList_KeyPress_register(imdatArray, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdatArray_KeyPress))
        ZZ00_com.hitoscom_GcDateList_Change_register(imdatArray, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdatArray_Change))
        'Me.btnAplMenu = New CodeArchitects.VB6Library.VB6ControlArray(Of CodeArchitects.VB6Library.VB6SSCommand)(btnAplMenu_000, btnAplMenu_001, btnAplMenu_002, btnAplMenu_003, btnAplMenu_004, btnAplMenu_005, btnAplMenu_007)

        gflgformload_SY01 = genmRetVal.genmRetVal_FAILURE '----- フォームロードフラグ設定

        m_LoadFlg = 1

        '****************************************
        '*     メニューボタンの設定
        '****************************************
        Ret = ZZ00_com.com_initMenuBtn(btnAplMenu, CurID) '***** メニューボタン初期化
        If Ret = FAILURE Then
            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "Form_Load", CStr(Err.Number), "メニューボタン初期化エラー")
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Unload6(Me) '----- 画面のアンロード
            Exit Sub
        End If

        'modified yukuta start
        '自賠責ボタン廃止に伴う措置（配列崩すと影響大のため、ボタンはダミーで残す）
        btnAplMenu_006.Visible = False
        btnAplMenu_006.Enabled = False
        'modified yukuta end

        If gFormLoadParam.gFormLoadParam_RGTFLG = REGISTED Then '***** レジスト済の場合
            btnAplMenu(3).Enabled = True '----- メニューボタン抑止解除（クイック）
            btnAplMenu(4).Enabled = True '----- メニューボタン抑止解除（売掛管理）
            btnAplMenu(7).Enabled = True '----- メニューボタン抑止解除（納車待ち管理）
        Else
            btnAplMenu(3).Enabled = False '----- メニューボタン抑止（クイック）
            btnAplMenu(4).Enabled = False '----- メニューボタン抑止（売掛管理）
            btnAplMenu(7).Enabled = False '----- メニューボタン抑止（納車待ち管理）
        End If

        'modified yukuta start
        ''**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
        ''****************************************
        ''*     フォームの表示状態
        ''****************************************
        'Me.WindowState = ZZ00_com.com_GetWindowState(CurID)
        ''**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'modified yukuta end

        '****************************************
        '*     イメージの設定
        '****************************************
        imgHondalogo.Picture = ZZ00_com.com_getPicture(9000)
        imgStatus.Picture = ZZ00_com.com_getPicture(9203)
        StatusImage(1).Picture = ZZ00_com.com_getPicture(9204)
        StatusImage(2).Picture = ZZ00_com.com_getPicture(9205)

        Dim pointBmp As System.Drawing.Bitmap = ZZ00_com.com_getPicture(9004)
        For Each img As CodeArchitects.VB6Library.VB6Image In imgPoint.ToArray
            img.Picture = pointBmp
        Next

        '****************************************
        '*     アクションボタンの設定
        '****************************************
        Call ZZ00_com.com_initSSCommand(btnArray(0), 210, "商談パターンを呼び出します。") '----- 商談パターン呼出ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(1), 211, "商談パターンを登録します。") '----- 商談パターン登録ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(2), 206, "修理商談を検索します。") '----- 修理商談検索ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(3), 207, "修理商談を登録します。") '----- 修理商談登録ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(4), 208, "修理見積書を印刷します。") '----- 修理見積書印刷ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(5), 209, "商談の受付を行います。") '----- 受付ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(6), 200, "金額の再計算を行います。") '----- 再計算ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(7), 222, "現在の受付状態を取り消します。") '----- 受付取消ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(8), 9, "メニューへ戻ります。") '----- メニューへ戻るボタン
        Call ZZ00_com.com_initSSCommand(btnArray(9), 219, "受付修正を登録します。") '----- 受付修正登録ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(10), 218, "現在の売上状態を取り消します。") '----- 売上取消ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(11), 223, "売上修正を登録します。") '----- 売上修正登録ボタン
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
        Call ZZ00_com.com_initSSCommand(btnArray(13), 233, "e-JIBAI総合メニューを起動します。") '----- e-JIBAI起動ボタン
        Call ZZ00_com.com_initSSCommand(btnArray(14), 234, "e-JIBAIへ商談内容を引継ぎます") '----- e-JIBAI接続ボタン
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

        '********************<<↓↓修正開始　2001/12/25　三戸↓↓>>********************
        Call ZZ00_com.com_initSSCommand(btnArray(12), 214, "現在の売上状態を登録します。") '----- 売上ボタン
        '********************<<↑↑修正終了　2001/12/25　三戸↑↑>>********************

        '****************************************
        '*     補助ボタンの設定
        '****************************************
        Call ZZ00_com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。") '----- ハードコピーボタン
        Call ZZ00_com.com_initSSCommand(btnCstSelect, 3005, "お客様を選択します。") '----- お客様選択ボタン
        Call ZZ00_com.com_initSSCommand(btnClear, 3000, "画面をクリアします。") '----- クリアボタン
        Call ZZ00_com.com_initSSCommand(btnNewRgs, 3011, "新規見積画面を表示します。") '----- 新規見積ボタン
        Call ZZ00_com.com_initSSCommand(btnGdsSelect, 3006, "商品を選択します。") '----- 商品選択ボタン
        Call ZZ00_com.com_initSSCommand(btnGenSelect, 3008, "現有車を選択します。") '----- 現有車選択ボタン
        Call ZZ00_com.com_initSSCommand(btnGetEst, 3200, "修理内容を取り込みます。") '----- 修理内容取込ボタン
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
        Call ZZ00_com.com_initSSCommand(btnDelGrd, 3203, "選択された修理内容明細を削除します。") '----- 一行削除ボタン
        Call ZZ00_com.com_initSSCommand(btnAllDelGrd, 3204, "修理内容明細を全行削除します。") '----- 全行削除ボタン
        '********<< 2014/10/22 Nakamura ADD-START 2014年度改善対応 >>********
        Call ZZ00_com.com_initSSCommand(btnAddRow, 3205, "付属品明細に一行追加します。") '----- 一行追加ボタン
        '********<< 2014/10/22 Nakamura ADD-END   2014年度改善対応 >>********
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
        '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        Call ZZ00_com.com_initSSCommand(btnCalc(0), 3201, "合計金額を計算します。") '----- 合計計算ボタン（上段）
        Call ZZ00_com.com_initSSCommand(btnCalc(1), 3201, "合計金額を計算します。") '----- 合計計算ボタン（下段）
        Call ZZ00_com.com_initSSCommand(btnCalc(2), 3202, "調整額を計算します。") '----- 調整額計算ボタン
        '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

        '****************************************
        '*     画面項目の初期設定
        '****************************************
        '社内情報を非表示にする
        txtSyanai(0).Visible = False '----- 非表示設定：社内機種
        txtSyanai(1).Visible = False '----- 非表示設定：社内タイプ
        txtSyanai(2).Visible = False '----- 非表示設定：ＨＥＳ名
        btnNewRgs.Visible = False '----- 非表示設定：新規見積ボタン
        btnClear.Visible = True '----- 表示設定　：クリアボタン

        '未使用ボタン非活性(受付・取消)
        btnArray(5).Enabled = False '----- 受付ボタン
        btnArray(7).Visible = False '----- 受付取消ボタン
        btnArray(9).Visible = False '----- 受付修正登録ボタン
        btnArray(10).Visible = False '----- 売上取消ボタン
        btnArray(11).Visible = False '----- 売上修正登録ボタン
        btnArray(12).Visible = False '----- 売上ボタン
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
        btnArray(13).Visible = False '----- e-JIBAI起動ボタン
        btnArray(14).Visible = False '----- e-JIBAI接続ボタン
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
        StatusImage(1).Visible = False '----- ステータス画像：受付
        StatusImage(2).Visible = False '----- ステータス画像：売上

        m_Rejist = gFormLoadParam.gFormLoadParam_RGTFLG

        Label2.Visible = False '----- 入力必須を促すラベル

        '店舗情報よりデータ取得
        If getStoreInfo(G_SysDb, Recordset) = SUCCESS Then '***** 正常時
            With Recordset
                '******< 2023/08/05 WATANABE-START (インボイス対応) >******
                m_tekikaku_cd = NullChang(.Fields("tekikaku_cd").Value) '----- 適格事業者登録番号
                '******< 2023/08/05 WATANABE-E N D (インボイス対応) >******
                m_BsnLmt = NumChang(.Fields("rprest_lmt").Value) '----- 商談有効期限
                m_Revrate = NullChang(.Fields("rev_rate").Value) '----- レバレート
                m_Tax = NullChang(.Fields("csm_tax").Value) '----- 消費税率
                m_StoreNm = NullChang(.Fields("store_nm").Value) '----- 店名
                m_StrZip = NullChang(.Fields("str_zip").Value) '----- 郵便番号
                m_StrAddr1 = NullChang(.Fields("str_addr1").Value) '----- 住所１
                m_StrAddr2 = NullChang(.Fields("str_addr2").Value) '----- 住所２
                m_StrTel = NullChang(.Fields("str_tel").Value) '----- 電話番号
                m_StrEmail1 = NullChang(.Fields("str_email1").Value) '----- メルアド１
                m_StrEmail2 = NullChang(.Fields("str_email2").Value) '----- メルアド２
                m_StrURL = NullChang(.Fields("str_URL").Value) '----- HPアドレス
                m_StrFnc = NullChang(.Fields("str_fnc").Value) '----- 振込金融機関名
                m_StrFncBrn = NullChang(.Fields("str_fncbrn").Value) '----- 振込支店名
                m_StrAcctcd = NullChang(.Fields("str_acctcd").Value) '----- 口座種類
                m_StrAcctNo = NullChang(.Fields("str_acctno").Value) '----- 口座番号
                m_StrAcctNm = NullChang(.Fields("str_acctnm").Value) '----- 口座名義
                m_Strmsg1 = NullChang(.Fields("sales_msg1").Value) '----- 商談MSG１
                m_Strmsg2 = NullChang(.Fields("sales_msg2").Value) '----- 商談MSG２
                '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
                m_StreJibaiFlg = NullChang(.Fields("eJIBAI_cd").Value) '----- e-JIBAI接続区分
                If m_StreJibaiFlg = "2" Then
                    m_StreJibaiGW = ZZ00_com.com_getGW_URL(G_SysDb, NullChang(.Fields("eJIBAI_GW_cd").Value)) '----- e-JIBAI接続先GW
                End If
                '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
                '******< 2009/02/05 持田-START (VER5.0 3.店舗情報入力項目追加) >******
                m_str_fax = NullChang(.Fields("str_fax").Value) '----- 販売店情報　：FAX番号
                '******< 2009/02/05 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
                If IsNull6(.Fields("ctl_date").Value) = True Then
                    m_KanriNengetu = "" '----- 管理年月（無し）
                Else
                    m_KanriNengetu = Format6(.Fields("ctl_date").Value, "&&&&/&&") & "/01" '----- 管理年月（有り）
                End If
                If .Fields("strnam_prtcd").Value = 1 Then
                    flgShopDataPrint = enmflgShopDataPrint.enmflgShopDataPrint_TRUE '----- 店舗情報印刷有り
                Else
                    flgShopDataPrint = enmflgShopDataPrint.enmflgShopDataPrint_FALSE '----- 店舗情報印刷無し
                End If
                .CancelUpdate()
                .Close() '----- レコードセットクローズ
            End With
        Else '***** 異常時
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Unload6(Me) '----- 画面のアンロード
            Exit Sub '----- 処理終了

        End If

        'フォントサイズ設定（コンボ）=勝手にフォントが変わるバグ対応
        Call SetFont()
        Call RedrawWindow(Me)
        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        Call Combo_Size(Me)
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '画面クリア関数
        If clrDisp(0) <> SUCCESS Then '***** 異常時
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Unload6(Me) '----- 画面のアンロード
            Exit Sub '----- 処理終了
        End If

        '店舗情報設定
        txtArray(7).Text = m_StrFnc '----- 振込金融機関名
        txtArray(8).Text = m_StrFncBrn '----- 振込支店名
        If m_StrAcctcd = "1" Then
            txtArray(9).Text = "普通" '----- 口座種類（普通）
        ElseIf m_StrAcctcd = "2" Then
            txtArray(9).Text = "当座" '----- 口座種類（当座）
        End If
        txtArray(10).Text = m_StrAcctNo '----- 口座番号
        txtArray(11).Text = m_StrAcctNm '----- 口座名義

        '****************************************
        '*     パラメータの引継ぎ
        '*          ・パラメータ０１----お客様コード
        '*          ・パラメータ０２----フレームナンバーＨＥＡＤ
        '*          ・パラメータ０３----フレームナンバー
        '*          ・パラメータ０４----ご商談番号
        '****************************************
        With gFormLoadParam
            Ret = SY01_SetParam("", .gFormLoadParam_PARA02, .gFormLoadParam_PARA03, .gFormLoadParam_PARA04, "", .gFormLoadParam_PARA05, "", .gFormLoadParam_RGTFLG, .gFormLoadParam_PARA06, .gFormLoadParam_PARA07) '----- パラメータ引き継ぎ関数をＣＡＬＬ
        End With
        If Ret <> SUCCESS Then '***** 異常時
            Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Unload6(Me) '----- 画面のアンロード
            Exit Sub '----- 処理終了
        End If

        '構造体に格納
        Call Sub_Txt_Kakunou() '----- 構造体（項目）セット
        Call Sub_Num_Kakunou() '----- 構造体（数値）セット

        '********************<<↓↓　新規追加開始　2002/02/21　三戸　↓↓>>********************
        Call Sub_CalcNum_Kakunou() '----- 再計算判定用構造体セット
        '********************<<↑↑　新規追加終了　2002/02/21　三戸　↑↑>>********************

        ssatSY01.SelectedIndex = 0

        ''modified yukuta start
        ''IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        'Call ZZ00_com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        ''modified yuktua end

        '########################################
        '#     終了処理
        '########################################

        m_LoadFlg = 0

        '********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        '********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        m_HideData_Flm = ControlChars.NullChar '----- 退避エリアをクリア

        'modified yukuta start
        '画面サイズの保持
        lngBeforeScreenSizeWidth = Me.ClientSize.Width

        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_com.com_GetWindowState(CurID)
        'modified yukuta end

        Unload6(WaitForm) '----- 実行待ち画面のアンロード

        gflgformload_SY01 = genmRetVal.genmRetVal_SUCCESS '----- フォームロードフラグ設定

    End Sub

	'--------------------------------------
	'概要
	'担当者コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getPicNM(ByRef Flg As Short, ByRef Item As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getPicNM = FAILURE
		
		'担当者コンボのSQL文
		SqlCommand = "SELECT pic_cd, pic_nm "
		SqlCommand &= " FROM MTB_PICNM "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR  pic_cd = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(0), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getPicNM", CStr(Ret), "担当者コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'商品区分コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getGdsType(ByRef Flg As Short, ByRef Item As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getGdsType = FAILURE
		
		'商品区分コンボのSQL文
		SqlCommand = "SELECT gds_grpcd, gds_grpnm "
		SqlCommand &= " FROM MTB_GDSTYPE "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR  gds_grpcd = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(1), , True)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getGdsType", CStr(Ret), "商品区分コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'メーカー名コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getMakerNM(ByRef Flg As Short, ByRef Item As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getMakerNM = FAILURE
		
		'メーカー名コンボのSQL文
		SqlCommand = "SELECT maker_cd, maker_name "
		SqlCommand &= " FROM MTB_MAKER "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR  maker_cd = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(2), , True)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getMakerNM", CStr(Ret), "メーカーコンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'機種・タイプ・カラー・年式コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getGdsCmb() As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getGdsCmb = FAILURE
		
		'=== 機種 ===
		SqlCommand = "SELECT COUNT(*), gds_model " & " FROM  MTB_GDSINF " & " GROUP BY gds_model"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(3), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getGdsCmb", CStr(Ret), "機種コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		'=== タイプ ===
		SqlCommand = "SELECT COUNT(*), gds_type " & " FROM  MTB_GDSINF " & " GROUP BY gds_type"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(4), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getGdsCmb", CStr(Ret), "タイプコンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		'=== カラー ===
		SqlCommand = ""
		SqlCommand = "SELECT COUNT(*), gds_clr " & " FROM  MTB_GDSINF " & " GROUP BY gds_clr"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(5), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getGdsCmb", CStr(Ret), "カラーコンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		'=== 年式 ===
		SqlCommand = ""
		SqlCommand = "SELECT COUNT(*), gds_year " & " FROM  MTB_GDSINF " & " GROUP BY gds_year"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(6), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getGdsCmb", CStr(Ret), "年式コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'登録地区コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getRgtArea(ByRef Flg As Short, ByRef Item As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRgtArea = FAILURE
		
		'登録地区コンボのSQL文
		SqlCommand = "SELECT rgtarea_cd, rgtarea "
		SqlCommand &= " FROM MTB_RGTAREA "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR  rgtarea = " & ZZ00_com.com_convSQL(Item)
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(12), , True)
		'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getRgtArea", CStr(Ret), "登録地区コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'修理区分コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getRprTyp(ByRef Flg As Short, ByRef Item As String) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprTyp = FAILURE
		
		'修理区分コンボのSQL文
		SqlCommand = "SELECT rprtype_cd, rprtype "
		SqlCommand &= " FROM MTB_RPRTYPE "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR  rprtype_cd = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(8), , True)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getRprTyp", CStr(Ret), "修理区分コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'修理内容コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getRprCont() As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		getRprCont = FAILURE
		
		SqlCommand = "SELECT rprcont_cd, rprcont " & " FROM MTB_RPRCONT " & " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(9), , False)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getRprCont", CStr(Ret), "修理内容コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'クレジット会社コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getCrdtCo(ByRef Flg As Short, ByRef Item As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		On Error Resume Next
		Err.Clear()
		
		getCrdtCo = FAILURE
		
		'クレジット会社コンボのSQL文
		SqlCommand = "SELECT crdtco_cd, crdtco "
		SqlCommand &= " FROM MTB_CRDTCO "
		SqlCommand &= " WHERE del_flg=0 "
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR crdtco_cd = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(10), , True)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtCo", CStr(Ret), "クレジット会社コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'クレジット利率区分コンボボックスを作成する
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:修正）
	'Item           , I ,条件項目
	'返り値     　　 , O , チェック結果（0:成功 1：失敗）
	'履歴
	'           2001/08/22                  新規作成
	'--------------------------------------
	Private Function getCrdtKbn(ByRef Flg As Short, ByRef Item As Short) As Short
		
		Dim SqlCommand As String = "" 'SQL文
		Dim Ret As Short '戻値
		Dim Errcd As Integer 'Err.no
		Dim Errmsg As String = "" 'Err.Description
		Dim PushBtn As Short '押下ボタン番号
		
		On Error Resume Next
		Err.Clear()
		
		getCrdtKbn = FAILURE
		
		'クレジット利率区分コンボのSQL文
		SqlCommand = "SELECT "
		SqlCommand &= "crdt_cnt,crdt_cnt "
		SqlCommand &= "FROM MTB_CRDTRATE "
		SqlCommand &= "WHERE "
		SqlCommand = SqlCommand & "crdtco_cd=" & Item
		If Flg = 1 Then
			SqlCommand = SqlCommand & " OR crdtcnt = " & Item
		End If
		SqlCommand &= " ORDER BY dsp_num"
		
		'取得データをコンボに設定
		Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(10), , True)
		If Ret <> 0 Then
			Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "getCrdtCo", CStr(Ret), "クレジット会社コンボ作成エラー")
			Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
			Exit Function
		End If
		
		Return SUCCESS
	End Function

	'--------------------------------------
	'概要
	'グリッドの設定を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Flg            , I ,呼出元判定フラグ（0：新規登録　1:商談呼出　2：パターン）
	'返り値
	'履歴
	'           2001/08/22                  新規作成
	'           2001/10/4                   数量を小数点1位まで入力可能に変更(太田)
	'           2001/10/4                   工数の入力書式を"&&&&&"に変更(小数点以下の入力がしづらい為)(太田)
	'           2004/12/21                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Function setTDBG(ByRef Flg As Short) As Short
		
		Dim Index As Short 'カラム配列用
		Dim Cnt As Short '表示順番用
		Dim rs As ADODB.RecordSet '作業用DB（TDBドロップダウン用）
		Dim SqlCommand As String = "" 'SQL文
		Dim PushBtn As Short 'ボタン押下番号
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		setTDBG = FAILURE

		'グリッド初期化（共通）
		'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
		Ret = ZZ00_com.com_initFlexGrid(grdRprBsnD, 14, 120 + 1, 0, 1)
		
		'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
		
		If Ret <> SUCCESS Then
			Unload6(WaitForm)
			Unload6(Me)
			Exit Function
		End If
		With grdRprBsnD
			
			'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			''**** << 2004/01/29 NAGAI-EDIT-START (VER 3.00) >> ****
			''**** << 2004/01/29 NAGAI-EDIT-E N D (VER 3.00) >> ****
			
			'列幅設定
            '.ColWidth(cSEIBI_NAIYOU) = 2600 '整備内容
            '.ColWidth(cBUHIN_NO) = 1500 '部品番号
            '.ColWidth(cBUNRUI) = 590 '分類
            '.ColWidth(cSAGYOU) = 590 '作業
            '.ColWidth(cTANKA) = 790 '単価(税込)
            '.ColWidth(cTANKA_ZEINUKI) = 790 '単価(税抜)
            '.ColWidth(cCOUNT) = 790 '数量
            '.ColWidth(cKOUSU) = 790 '工数
            '.ColWidth(cKOUTIN) = 790 '工賃
            '.ColWidth(cSMALL_SUM) = 790 '小計
            '.ColWidth(cKAZEI) = 750 '非課税
			
            .ColWidth(cSEIBI_NAIYOU) = .Width * (28 / 103)  '整備内容
            .ColWidth(cBUHIN_NO) = .Width * (14 / 103)      '部品番号
            .ColWidth(cBUNRUI) = .Width * (6 / 103)         '分類
            .ColWidth(cSAGYOU) = .Width * (6 / 103)         '作業
            .ColWidth(cTANKA) = .Width * (7 / 103)          '単価(税込)
            .ColWidth(cTANKA_ZEINUKI) = .Width * (7 / 103)  '単価(税抜)
            .ColWidth(cCOUNT) = .Width * (6 / 103)          '数量
            .ColWidth(cKOUSU) = .Width * (6 / 103)          '工数
            .ColWidth(cKOUTIN) = .Width * (7 / 103)         '工賃
            .ColWidth(cSMALL_SUM) = .Width * (7 / 103)      '小計
            .ColWidth(cKAZEI) = .Width * (6 / 103)          '非課税
            '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

			.TextMatrix(0, cSEIBI_NAIYOU) = "整備内容(部品名又は作業名)"
			.TextMatrix(0, cBUHIN_NO) = "部品番号"
			.TextMatrix(0, cBUNRUI) = "分類"
			.TextMatrix(0, cSAGYOU) = "作業"
			
			'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
			.TextMatrix(0, cTANKA) = "単価(込)"
			.TextMatrix(0, cTANKA_ZEINUKI) = "単価(抜)"
			'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
			
			.TextMatrix(0, cCOUNT) = "数量"
			.TextMatrix(0, cKOUSU) = "工数"
			.TextMatrix(0, cKOUTIN) = "工賃"
			.TextMatrix(0, cSMALL_SUM) = "小計"
			.TextMatrix(0, cKAZEI) = "非課税"

            .Row = 0
            For i As Integer = cSEIBI_NAIYOU To cKAZEI
                .Col = i
                .CellAlignment = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            Next

            .ColAlignment(cTANKA) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(cCOUNT) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(cKOUSU) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(cKOUTIN) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(cSMALL_SUM) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            .ColAlignment(cTANKA_ZEINUKI) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '非表示カラム設定
            .ColHidden(cKOUTIN_ZEINUKI) = True '工賃(税抜)
            .ColHidden(cTAX_TANKA) = True '消費税額(単価)
            .ColHidden(cTAX_KOUTIN) = True '消費税額(工賃)

            sDrpBunruiString = "#;|#0;部品|#1;用品|#2;油脂|#3;工賃|#4;登録A|#5;登録B"
            .ColComboList(2) = sDrpBunruiString

            .ColDataType(cKAZEI) = VSFlex7.DataTypeSettings.flexDTBoolean

            '----------------------
            '修理明細作業区分TBL読込
            '----------------------
            '********<< 2006/02/13 ESAKI EDIT-START （VER4.03対応） >>********
            If Flg = 1 Then
                SqlCommand = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE ORDER BY dsp_num"
            Else
                SqlCommand = "SELECT wrktype_cd,wrktype_nm FROM MTB_WRKTYPE WHERE del_flg=0 ORDER BY dsp_num"
            End If
            '********<< 2006/02/13 ESAKI EDIT-E N D （VER4.03対応） >>********
            Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, vbNullString, rs)
            If Ret <> SUCCESS Then
                rs.Close()
                rs = Nothing
                Unload6(WaitForm)
                Unload6(Me)
                Exit Function
            End If
            sDrpSagyouString = "#;|" & .BuildComboList(rs, _
                fieldList:="*wrktype_nm", _
                keyField:="wrktype_cd", _
                backColor:="") 'System.Drawing.Color.Gray)
            .ColComboList(3) = sDrpSagyouString

            '---------------
            'ソート情報初期化
            '---------------
            gSortCol = cSEIBI_NAIYOU
            gSortOrder = cSORT_ASC

            '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            '入力規制
            .ColFormat(4) = "#,###,##0"
            .ColFormat(5) = "#,###,##0"
            .ColFormat(6) = "##0.0"
            .ColFormat(7) = "##0.0"
            .ColFormat(8) = "#,###,##0"
            .ColFormat(9) = "###,###,###,##0"
            '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

            'modified yukuta start
            '入力不可（イベント制御ではなく初期設定で定義）
            ' 2015/12/10 START
            'CType(grdRprBsnD, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cTANKA_ZEINUKI).AllowEditing = False   '単価（税込）
            ' 2015/12/10 END
            CType(grdRprBsnD, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cSMALL_SUM).AllowEditing = False       '小計
            'modified yukuta end
            '********<< 2023/09/06 KAWACHI EDIT-START （VER5.90 インボイス対応） >>********
            'インボイス対応として税込単価入力不可に変更
            CType(grdRprBsnD, C1.Win.C1FlexGrid.C1FlexGrid).Cols(cTANKA).AllowEditing = False       '単価(税込)
            '********<< 2023/09/06 KAWACHI EDIT-END （VER5.90 インボイス対応） >>********

        End With

		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'チェックボックスクリック時、チェックボックスに付属する項目の
	'活性化を行う
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'Index          , I , クリックされたチェックボックスのインデックス
	'返り値
	'履歴
	'           2001/08/20                  新規作成
	'--------------------------------------
	Private Sub chkArray_Click(ByRef Index As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

		'項目チェンジフラグを”済”にする
		m_ChgText_Flg = CHANGED
		
		'活性／非活性設定
		With chkArray(Index)
			'現金チェックボックス
			If Index = 0 Then
				'現金金額の設定
				If .Value = 0 Then
                    imnumArray2(15).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    ' TODO: imnumArray2(15).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(15).Enabled = False
					imnumArray2(15).TabStop = False
				Else
                    imnumArray2(15).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    ' TODO: imnumArray2(15).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(15).Enabled = True
					imnumArray2(15).TabStop = True
				End If
			End If
			
			'クレジットチェックボックス
			If Index = 1 Then
				'クレジット金額・クレジット会社の設定
				If .Value = 0 Then
					
					'クレジット金額非活性
                    imnumArray2(16).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    ' TODO: imnumArray2(16).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(16).Enabled = False
					imnumArray2(16).TabStop = False
					
					'クレジット会社非活性
					cboArrayD(10).Enabled = False
                    cboArrayD(10).FlatStyle = FlatStyle.Flat
					cboArrayD(10).TabStop = False
					
					'利率区分費活性
					cboArrayD(3).Enabled = False
                    cboArrayD(3).FlatStyle = FlatStyle.Flat
					cboArrayD(3).TabStop = False
					
					'支払回数非活性
					cboArrayD(11).Enabled = False
                    cboArrayD(11).FlatStyle = FlatStyle.Flat
					cboArrayD(11).TabStop = False
					
					'ボーナス金額非活性
                    imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    ' TODO: imnumArray2(23).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(23).Enabled = False
					imnumArray2(23).TabStop = False
					
					'ボーナス回数非活性
                    imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    ' TODO: imnumArray2(24).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(24).Enabled = False
					imnumArray2(24).TabStop = False
				Else
					'クレジット会社活性
					cboArrayD(10).Enabled = True
                    cboArrayD(10).FlatStyle = FlatStyle.Standard
					cboArrayD(10).TabStop = True
					'利率区分
					If Trim(cboArrayD(10).Text) <> "" Then
						cboArrayD(3).Enabled = True
                        cboArrayD(3).FlatStyle = FlatStyle.Standard
						cboArrayD(3).TabStop = True
					Else
						cboArrayD(3).Enabled = False
                        cboArrayD(3).FlatStyle = FlatStyle.Flat
						cboArrayD(3).TabStop = False
					End If
					'支払回数
					If Trim(cboArrayD(3).Text) <> "" Then
						cboArrayD(11).Enabled = True
                        cboArrayD(11).FlatStyle = FlatStyle.Standard
						cboArrayD(11).TabStop = True
					Else
						cboArrayD(11).Enabled = False
                        cboArrayD(11).FlatStyle = FlatStyle.Flat
						cboArrayD(11).TabStop = False
					End If
					
					'クレジット金額活性
                    imnumArray2(16).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    ' TODO: imnumArray2(16).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(16).Enabled = True
					imnumArray2(16).TabStop = True
					
					'支払い回数が入力済みのとき、ボーナス金額と回数を活性にする。
					If cboArrayD(11).Text <> "" Then
						'ボーナス金額非活性
                        imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                        ' TODO: imnumArray2(23).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
						imnumArray2(23).Enabled = True
						imnumArray2(23).TabStop = True
						
						'ボーナス回数非活性
                        imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                        ' TODO: imnumArray2(24).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
						imnumArray2(24).Enabled = True
						imnumArray2(24).TabStop = True
					End If
				End If
			End If
			
			'その他チェックボックス
			If Index = 2 Then
				'その他金額・その他名称の設定
				If .Value = 0 Then
                    imnumArray2(17).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    ' TODO: imnumArray2(17).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(17).Enabled = False
					imnumArray2(17).TabStop = False
					
                    ' TODO: imtxtArray(2).Appearance = imMask6.imAppearanceConst.imFlat
                    imtxtArray(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    'imtxtArray(2).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(2).Enabled = False
					imtxtArray(2).TabStop = False
				Else
                    imnumArray2(17).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    ' TODO: imnumArray2(17).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imnumArray2(17).Enabled = True
					imnumArray2(17).TabStop = True
					
                    ' TODO: imtxtArray(2).Appearance = imMask6.imAppearanceConst.im3D
                    imtxtArray(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    'imtxtArray(2).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(2).Enabled = True
					imtxtArray(2).TabStop = True
				End If
			End If
			
			'自由設定１チェックボックス
			If Index = 6 Then
				'自由設定内容１の設定
				If .Value = 0 Then
                    ' TODO: imtxtArray(3).Appearance = imMask6.imAppearanceConst.imFlat
                    imtxtArray(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    'imtxtArray(3).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(3).Enabled = False
					imtxtArray(3).TabStop = False
				Else
                    ' TODO: imtxtArray(3).Appearance = imMask6.imAppearanceConst.im3D
                    imtxtArray(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    'imtxtArray(3).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(3).Enabled = True
					imtxtArray(3).TabStop = True
				End If
			End If
			
			'自由設定２チェックボックス
			If Index = 7 Then
				'自由設定内容１の設定
				If .Value = 0 Then
                    ' TODO: imtxtArray(4).Appearance = imMask6.imAppearanceConst.imFlat
                    imtxtArray(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    'imtxtArray(4).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(4).Enabled = False
					imtxtArray(4).TabStop = False
				Else
                    ' TODO: imtxtArray(4).Appearance = imMask6.imAppearanceConst.im3D
                    imtxtArray(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                    'imtxtArray(4).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
					imtxtArray(4).Enabled = True
					imtxtArray(4).TabStop = True
				End If
			End If
			
		End With
	End Sub

	'--------------------------------------
	' 概要
	' ×ボタンクリック処理
	' 担当者
	' 藤本
	' パラメータ
	' SysDate   , I , システム日付
	' bsnNo     , I , 商談番号
	' 返り値  　      なし
	' 履歴
	'　　　2001/09/11　新規作成
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		Dim Ret As Short '戻り値
		Dim PushBtn As Short '押下ボタン番号
		Dim NextId As String = "" '次画面ID
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'次画面ID設定
		NextId = "MN02"
		
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			'保存確認
			Call chkSave(NextId, PushBtn)
			'キャンセルボタンクリック時は、処理終了
			If PushBtn = MsgBoxResult.Cancel Then
				Cancel = 1
				Exit Sub
			End If
			
			'トランザクション開始
			G_WorkDb.BeginTrans()
			
			'引数設定関数
			Ret = ZZ00_com.com_SetARGV(0, "MN02", G_WorkDb, m_Rejist)
			If Ret <> 0 Then
				Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "Form_QueryUnload", "メニュー画面遷移エラー")
				Exit Sub
			End If
			
			'コミット
			G_WorkDb.CommitTrans()
			
		End If
		
		Unload6(Me)
		
		Err.Clear()
	End Sub

	'--------------------------------------
	'概要
	'END前処理
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/09/15                  新規作成
	'--------------------------------------
	Private Sub endBefore()
		
		Dim PushBtn As Short '押下ボタン番号
		Dim ErrNo As Integer 'Err.no
		Dim Ret As Short '戻り値
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Unload6(WaitForm)
		WaitForm = Nothing
		
		'********<< 2001/12/18 EDIT-START NAGAI フォームの開放は"Form_Unload"で行う >>********
		'********<< 2001/12/18 EDIT-E N D NAGAI フォームの開放は"Form_Unload"で行う >>********
		
    End Sub

    Private Sub frmSY01_Resize() Handles Me.Resize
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
        With grdRprBsnD
            .ColWidth(cSEIBI_NAIYOU) = .ColWidth(cSEIBI_NAIYOU) * d     '整備内容
            .ColWidth(cBUHIN_NO) = .ColWidth(cBUHIN_NO) * d             '部品番号
            .ColWidth(cBUNRUI) = .ColWidth(cBUNRUI) * d                 '分類
            .ColWidth(cSAGYOU) = .ColWidth(cSAGYOU) * d                 '作業
            .ColWidth(cTANKA) = .ColWidth(cTANKA) * d                   '単価(税込)
            .ColWidth(cTANKA_ZEINUKI) = .ColWidth(cTANKA_ZEINUKI) * d   '単価(税抜)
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
	'フォームアンロード時の処理
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'           2001/08/21   新規作成
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
		Dim nRtn As Short = ZZ00_com.com_PutWindowState(CurID, Me.WindowState)
		'**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Call endBefore()
		
		'EXCLUDED: Me = Nothing
		
    End Sub

    'modified yukuta start
    Private Sub grdRprBsnD_AfterSort(ByVal Col As Integer, ByRef Order As Short) Handles grdRprBsnD.AfterSort
        '最下行に一時的に除外していた未入力レコードを追加
        grdRprBsnD.Rows = grdRprBsnD.Rows + intDelRecCNT
    End Sub

    Private Sub grdRprBsnD_BeforeSort(ByVal Col As Integer, ByRef Order As Short) Handles grdRprBsnD.BeforeSort
        Dim i As Integer

        i = 1
        intDelRecCNT = 0

        Do Until i = grdRprBsnD.Rows

            '未入力レコードの除外
            If grdRprBsnD.TextMatrix(i, cSEIBI_NAIYOU) = "" And _
               grdRprBsnD.TextMatrix(i, cBUHIN_NO) = "" And _
               grdRprBsnD.TextMatrix(i, cBUNRUI) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cSAGYOU)) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cTANKA)) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cCOUNT)) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cKOUTIN)) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cKOUSU)) = "" And _
               CStr(grdRprBsnD.TextMatrix(i, cSMALL_SUM)) = "" Then

                grdRprBsnD.RemoveItem((i))
                i = i - 1

                '除外したレコード数
                intDelRecCNT = intDelRecCNT + 1

            End If

            i += 1

        Loop
    End Sub

	'--------------------------------------
	'概要
	'工数より工賃の自動計算を行う
	'担当者
	'   三戸　佑介
	'パラメータ
	'   なし
	'履歴
	'   2001/12/11      新規作成
	'   2004/12/21      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Sub grdRprBsnD_CellChanged(ByVal Row As Integer, ByVal Col As Integer) Handles grdRprBsnD.CellChanged
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim curCalcSum As Decimal
		'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        Dim curCalcRevrate As Decimal

        '2017/03/01 START
        If Not grdRprBsnD.IsCellCursor(Row, Col) Then
            Exit Sub
        End If
        '2017/03/01 END

        '商談呼び出しなどデータより表示している場合は処理終了
        If m_LoadFlg = 1 Then Exit Sub

        With grdRprBsnD
            Select Case Col
                Case cTANKA
                    '税込単価より税抜き単価を自動計算する
                    If .TextMatrix(Row, cTANKA) <> vbNullString Then
                        '税区分
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            '税抜き単価算出
                            .TextMatrix(Row, cTANKA_ZEINUKI) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cTANKA)), m_Tax)
                            '消費税額(単価)算出
                            .TextMatrix(Row, cTAX_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cTANKA_ZEINUKI)
                        Else '非課税
                            .TextMatrix(Row, cTANKA_ZEINUKI) = .TextMatrix(Row, cTANKA)
                            .TextMatrix(Row, cTAX_TANKA) = 0
                        End If
                    Else
                        .TextMatrix(Row, cTANKA_ZEINUKI) = vbNullString
                        .TextMatrix(Row, cTAX_TANKA) = vbNullString
                    End If

                    ' 2015/12/10 START
                Case cTANKA_ZEINUKI
                    '税抜き単価より税込み単価を自動計算する
                    If .TextMatrix(Row, cTANKA_ZEINUKI) <> vbNullString Then
                        '税区分
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            '税込み単価算出
                            .TextMatrix(Row, cTANKA) = Tax_Change(0, ByVal6(.TextMatrix(Row, cTANKA_ZEINUKI)))
                            '消費税額(単価)算出
                            .TextMatrix(Row, cTAX_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cTANKA_ZEINUKI)
                        Else '非課税
                            .TextMatrix(Row, cTANKA) = .TextMatrix(Row, cTANKA_ZEINUKI)
                            .TextMatrix(Row, cTAX_TANKA) = 0
                        End If
                    Else
                        .TextMatrix(Row, cTANKA) = vbNullString
                        .TextMatrix(Row, cTAX_TANKA) = vbNullString
                    End If
                    ' 2015/12/10 END

                Case cKAZEI
                    '課税区分変更時に税抜き金額、消費税を算出する
                    '単価
                    If .TextMatrix(Row, cTANKA) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            ' 2015/12/10 START
                            '税込み単価算出
                            .TextMatrix(Row, cTANKA) = Tax_Change(0, ByVal6(.TextMatrix(Row, cTANKA_ZEINUKI)))
                            '2015/12/10 END
                            .TextMatrix(Row, cTAX_TANKA) = .TextMatrix(Row, cTANKA) - .TextMatrix(Row, cTANKA_ZEINUKI)
                        Else '非課税
                            ' 2015/12/10 START
                            .TextMatrix(Row, cTANKA) = .TextMatrix(Row, cTANKA_ZEINUKI)
                            ' 2015/12/10 END
                            .TextMatrix(Row, cTAX_TANKA) = 0
                        End If
                    Else '単価未入力
                        .TextMatrix(Row, cTANKA_ZEINUKI) = vbNullString
                        .TextMatrix(Row, cTAX_TANKA) = vbNullString
                    End If
                    '工賃
                    If .TextMatrix(Row, cKOUTIN) <> vbNullString Then
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            .TextMatrix(Row, cKOUTIN_ZEINUKI) = fnc_ZeinukiKingaku(.TextMatrix(Row, cKOUTIN), m_Tax)
                            .TextMatrix(Row, cTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cKOUTIN_ZEINUKI)
                        Else '非課税
                            .TextMatrix(Row, cKOUTIN_ZEINUKI) = .TextMatrix(Row, cKOUTIN)
                            .TextMatrix(Row, cTAX_KOUTIN) = 0
                        End If
                    Else '工賃未入力
                        .TextMatrix(Row, cKOUTIN_ZEINUKI) = vbNullString
                        .TextMatrix(Row, cTAX_KOUTIN) = vbNullString
                    End If

                    '********<< 2006/09/09 ESAKI EDIT-START （VER4.05対応） >>********
                Case cKOUSU
                    '工数より工賃を自動計算する
                    If .TextMatrix(Row, cKOUSU) <> vbNullString Then
                        curCalcRevrate = fnc_ZeinukiKingaku(m_Revrate, m_Tax) '税抜きレバレート
                        '税区分
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            curCalcSum = Fix(CDec(.TextMatrix(Row, cKOUSU)) * CDec(m_Revrate))
                            If curCalcSum > 99999999 Then
                                .TextMatrix(Row, cKOUTIN) = vbNullString
                                .TextMatrix(Row, cKOUTIN_ZEINUKI) = vbNullString
                                .TextMatrix(Row, cTAX_KOUTIN) = vbNullString
                            Else
                                .TextMatrix(Row, cKOUTIN) = curCalcSum
                                curCalcSum = Fix(CDec(.TextMatrix(Row, cKOUSU)) * curCalcRevrate)
                                .TextMatrix(Row, cKOUTIN_ZEINUKI) = curCalcSum
                                .TextMatrix(Row, cTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cKOUTIN_ZEINUKI)
                            End If
                        Else '非課税
                            curCalcSum = Fix(CDec(.TextMatrix(Row, cKOUSU)) * curCalcRevrate)
                            If curCalcSum > 99999999 Then
                                .TextMatrix(Row, cKOUTIN) = vbNullString
                                .TextMatrix(Row, cKOUTIN_ZEINUKI) = vbNullString
                                .TextMatrix(Row, cTAX_KOUTIN) = vbNullString
                            Else
                                .TextMatrix(Row, cKOUTIN) = curCalcSum
                                .TextMatrix(Row, cKOUTIN_ZEINUKI) = curCalcSum
                                .TextMatrix(Row, cTAX_KOUTIN) = 0
                            End If
                        End If
                    End If

                Case cKOUTIN
                    '税込工賃より税抜き工賃を自動計算する
                    If .TextMatrix(Row, cKOUTIN) <> vbNullString Then
                        '税区分
                        If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Row, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                            '税抜き工賃算出
                            .TextMatrix(Row, cKOUTIN_ZEINUKI) = fnc_ZeinukiKingaku(CDec(.TextMatrix(Row, cKOUTIN)), m_Tax)
                            '消費税額(工賃)算出
                            .TextMatrix(Row, cTAX_KOUTIN) = .TextMatrix(Row, cKOUTIN) - .TextMatrix(Row, cKOUTIN_ZEINUKI)
                        Else '非課税
                            .TextMatrix(Row, cKOUTIN_ZEINUKI) = .TextMatrix(Row, cKOUTIN)
                            .TextMatrix(Row, cTAX_KOUTIN) = 0
                        End If
                    Else
                        .TextMatrix(Row, cKOUTIN_ZEINUKI) = vbNullString
                        .TextMatrix(Row, cTAX_KOUTIN) = vbNullString
                    End If
            End Select
            '********<< 2006/09/09 ESAKI EDIT-E N D （VER4.05対応） >>********

        End With

        '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
    End Sub

    'modified yukuta start
    'ソートはグリッドの機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   '  グリッドにおけるソート処理を行う
    '   '担当者
    '   '   河野　慎司
    '   'パラメータ
    '   '   戻り値          , O , 処理結果
    '   '履歴
    '   '   2001/10/25      新規作成
    '   '   2004/12/21      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '   '--------------------------------------
    'Private Sub grdrprbsnd_Click() Handles grdRprBsnD.Click6

    '	On Error Resume Next
    '	Err.Clear()

    '	'********************<<↓↓修正開始　2002/02/20　三戸↓↓>>********************

    '	Dim i As Short 'カウンタ
    '	Dim DelRecCNT As Short 'ソートしないレコードの数(一時的に削除し、ソート後に追加する）

    '	'**********<<↓↓新規追加開始　2001/12/06　三戸↓↓>>**********
    '	'グリッドが編集不可の時は処理をしない
    '	If grdRprBsnD.Editable = VSFlex7.EditableSettings.flexEDNone Then
    '		Exit Sub
    '	End If
    '	'**********<<↑↑新規追加終了　2001/12/06　三戸↑↑>>**********

    '	With grdRprBsnD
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
    '					'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '				Case cTANKA, cTANKA_ZEINUKI, cCOUNT, cKOUTIN, cKOUSU, cSMALL_SUM, cKAZEI
    '					'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '					If gSortCol = .MouseCol Then
    '						If gSortOrder = cSORT_ASC Then
    '							gSortOrder = cSORT_DESC
    '							.Sort = VSFlex7.SortSettings.flexSortNumericDescending
    '						Else
    '							gSortOrder = cSORT_ASC
    '							.Sort = VSFlex7.SortSettings.flexSortNumericAscending
    '						End If
    '						'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '					ElseIf .MouseCol >= 0 And .MouseCol <= 10 Then
    '						'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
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
    '						'********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '					ElseIf .MouseCol >= 0 And .MouseCol <= 10 Then
    '						'********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
    '						gSortCol = .MouseCol
    '						gSortOrder = cSORT_ASC
    '						.Sort = VSFlex7.SortSettings.flexSortStringAscending
    '					End If

    '			End Select

    '			.Rows += DelRecCNT 'グリッドの下部に一時的に削除していたレコードの数だけレコードを追加する

    '			.Row = 1

    '			For i = .Rows - DelRecCNT To 120
    '				'非課税チェックに初期値０を入れる
    '				.TextMatrix(i, cKAZEI) = 0
    '			Next

    '			.ShowCell(.Row, gSortCol)
    '			.Redraw = CShort(True) 'グリッドの再描画を開始する

    '			DoEvents6()
    '			.Enabled = True

    '		End If

    '	End With
    '	'********************<<↑↑修正終了　2002/02/20　三戸↑↑>>********************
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
	'   2001/10/25      新規作成
	'   2004/12/21      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
	'--------------------------------------
	Private Sub grdrprbsnd_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdRprBsnD.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		If Row = 0 Then
			Exit Sub
		End If
		
        'modified yukuta start
        'EditMaxLengthはChangeEditイベントで処理
        '      '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
        'Select Case Col
        '	Case cSEIBI_NAIYOU
        '		grdRprBsnD.EditMaxLength = 100 '整備内容
        '	Case cBUHIN_NO
        '		grdRprBsnD.EditMaxLength = 15 '部品番号
        '	Case cTANKA
        '		grdRprBsnD.EditMaxLength = 8 '単価
        '	Case cCOUNT
        '		grdRprBsnD.EditMaxLength = 5 '数量
        '	Case cKOUSU
        '		grdRprBsnD.EditMaxLength = 5 '工数
        '	Case cKOUTIN
        '		grdRprBsnD.EditMaxLength = 8 '工賃
        '              'modified yukuta start
        '              '入力不可項目はグリッド初期設定時に定義
        '              'Case cSMALL_SUM
        '              '	Cancel = True
        '              '	'********<< 2004/12/21 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
        '              'Case cTANKA_ZEINUKI '単価(税抜)
        '              '	Cancel = True
        '              '	'********<< 2004/12/21 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
        '              'modified yukuta end
        '      End Select
        ''///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
        'modified yukuta end

        'modified yukuta start
        With grdRprBsnD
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
    'Private Sub grdrprbsnd_AfterRowColChange(ByVal oldRow As Integer, ByVal oldCol As Integer, ByVal newRow As Integer, ByVal newCol As Integer) Handles grdRprBsnD.AfterRowColChange
    '    On Error Resume Next
    '    Err.Clear()

    '    'BeforeEditでは初期表示時にIME変換が機能しないためここに移動
    '    With grdRprBsnD
    '        Select Case .Col
    '            Case cSEIBI_NAIYOU
    '                '日本語モードにする
    '                Call ZZ00_com.com_FepSet(.hWnd, 1)
    '            Case Else
    '                '半角モードにする
    '                Call ZZ00_com.com_FepSet(.hWnd, 3)
    '        End Select
    '    End With
    'End Sub
    'modified yuktua end

    '--------------------------------------
    '概要
    '   グリッドの編集後に０サプレス等の処理を行なう
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25     新規作成
    '--------------------------------------
    Private Sub grdrprbsnd_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdRprBsnD.AfterEdit

        Dim zeroSuppliedVal As String = ""
        Dim Ret As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdRprBsnD
            Select Case .Col
                '数値の項目に対して行なう
                Case cTANKA, cCOUNT, cKOUSU, cKOUTIN
                    '入力値がある場合
                    If Len6(.TextMatrix(Row, Col)) > 0 Then
                        'セルの値を取得し、左端、右端が小数点のときに０を付与する
                        zeroSuppliedVal = .TextMatrix(Row, Col)
                        If VB.Right(.TextMatrix(Row, Col), 1) = "." Then
                            zeroSuppliedVal = .TextMatrix(Row, Col) & "0"
                        End If
                        If VB.Left(.TextMatrix(Row, Col), 1) = "." Then
                            zeroSuppliedVal = "0" & .TextMatrix(Row, Col)
                        End If
                    End If

                    '一度数値に変換した値を設定する。（０サプレス）
                    'クリップボード経由で小数点以下２位以降を入れられた場合を考慮し
                    '小数点以下２位以降は切り捨てる（１０倍して切り捨てて１０で割る）
                    If IsNumeric6(zeroSuppliedVal) Then
                        .TextMatrix(Row, Col) = CStr(Fix(CDbl(CDbl(zeroSuppliedVal) * 10)) / 10)
                    End If
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////
                    '入力がマイナス記号のみの場合はNullStringに変換
                    If Trim(.TextMatrix(Row, Col)) = "-" Then
                        .TextMatrix(Row, Col) = ""
                    End If
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
            End Select

            ' 2015/12/10 START
            Call grdrprbsnd_BeforeRowColChange(Row, Col, 0, 0, False)
            ' 2015/12/10 END
        End With

    End Sub

    '--------------------------------------
    '概要
    '  グリッドにてキー押下時の処理
    '
    '担当者
    '   河野　慎司
    'パラメータ
    '   戻り値          , O , 処理結果
    '履歴
    '   2001/10/25      新規作成
    '   2004/12/21      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '--------------------------------------
    Private Sub grdrprbsnd_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdRprBsnD.KeyDown6

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdRprBsnD
            If .Row < .FixedRows Then '
                Exit Sub
            End If

            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    '********<< 2005/01/18 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
                    If .Col = cKAZEI And .Row + 1 = .Rows Then 'セルが最右下である場合
                        '********<< 2005/01/18 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
                        .Col = .FixedCols 'セルを最左端に移動する
                        .Row = .FixedRows 'セルを最上段に移動する
                        KeyCode = 0 '本来のTabキーを無効にする
                    End If
                Case VBRUN.KeyCodeConstants.vbKeyDelete 'Deleteキー
                    '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********

                    '売上など編集不可の場合はテキストをクリアしない
                    If grdRprBsnD.Editable <> VSFlex7.EditableSettings.flexEDNone Then
                        If .Col <> cSMALL_SUM And .Col <> cTANKA_ZEINUKI Then
                            .Text = ""
                        End If
                    End If
                    '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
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
    '   2001/10/25      新規作成
    '   2005/01/06      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '--------------------------------------
    Private Sub grdrprbsnd_LostFocus() Handles grdRprBsnD.LostFocus

        Dim Ret As Short

        'エラーを抑止
        On Error Resume Next
        Err.Clear()

        With grdRprBsnD

            '********<< 2005/01/06 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            '小計計算
            Call grdrprbsnd_BeforeRowColChange(.Row, .Col, 0, 0, False)
            '********<< 2005/01/06 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

        End With

        'modified yukuta start
        ''全角ひらがな、変換ありにする
        'Ret = ZZ00_com.com_FepSet(Me.hWnd, 1)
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
    ''--------------------------------------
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
    'Private Sub grdrprbsnd_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdRprBsnD.KeyDownEdit

    '    On Error Resume Next 'エラートラップ保留
    '    Err.Clear() 'エラーを初期化する

    '    With grdRprBsnD

    '        If .Row < .FixedRows Then '編集不可能セルの場合
    '            Exit Sub
    '        End If

    '        Select Case KeyCode '入力されたキー
    '            Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
    '                If Col + 1 = .Cols Then 'セルが最右端である場合
    '                    .Col = .FixedCols 'セルを最左端に移動する

    '                    If Row + 1 = .Rows Then 'セルが最下段である場合
    '                        .Row = .FixedRows 'セルを最上段に移動する

    '                        .Tag = "MoveNextControl" 'フォーカスを次のコントロールに送るフラグを立てる
    '                        Call MoveNextControl() 'フォーカスを次のコントロールに送る
    '                        If Me.ActiveControl Is grdRprBsnD Then 'フォーカスが移動していない場合
    '                            .Tag = "" 'フォーカスを次のコントロールに移動しない
    '                        End If
    '                    Else 'セルが最下段ではない場合
    '                        .Row += 1 'セルを下段に移動する
    '                    End If
    '                Else 'セルが最右端ではない場合
    '                    .Col += 1 'セルを右に移動する
    '                    .EditCell()
    '                End If
    '        End Select
    '    End With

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
    Private Sub grdrprbsnd_GotFocus() Handles grdRprBsnD.GotFocus

        'エラーを抑止
        On Error Resume Next
        Err.Clear()

        ' $TODO: GRIDイベント暫定措置: GotFocus無処理化: 'Call grdrprbsnd_RowColChange()

    End Sub

    '--------------------------------------
    '概要
    '   グリッドのカラム移動時に工賃を自動計算（既に値がある場合はキャンセル）
    '担当者
    '   河野　慎司
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   なし
    '履歴
    '   2001/10/25      新規作成
    '   2004/12/21      修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '--------------------------------------
    Private Sub grdrprbsnd_BeforeRowColChange(ByVal OldRow As Integer, ByVal OldCol As Integer, ByVal NewRow As Integer, ByVal NewCol As Integer, ByRef Cancel As Boolean) Handles grdRprBsnD.BeforeRowColChange

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim curCalcSum As Decimal
        Dim Ret As Short
        Dim Tanka As Decimal
        Dim Count As Decimal
        Dim Koutin As Decimal

        With grdRprBsnD

            '********************<<↓↓修正開始　2001/12/11　三戸　↓↓>>********************
            '********************<<↑↑修正終了　2001/12/11　三戸　↑↑>>********************

            '********************<<↓↓新規追加開始　2002/02/20　三戸　↓↓>>********************
            If OldRow <= 0 Or OldRow > 121 Then
                Exit Sub
            End If

            '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            If OldCol < 0 Or OldCol > 10 Then
                Exit Sub
            End If
            '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

            '********************<<↑↑新規追加終了　2001/02/20　三戸　↑↑>>********************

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

            '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            ''/////修正 2002/12/03 橋本 Ver2.01 結合試験故障票HIT21-0007対応_S /////
            ''/////修正 2002/12/03 橋本 Ver2.01 結合試験故障票HIT21-0007対応_E /////

            '修理内容明細小計の計算式、小数点切捨て
            .TextMatrix(OldRow, cSMALL_SUM) = CStr(Fix(Tanka * Count) + Koutin)

            '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

        End With

    End Sub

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
    Private Sub grdrprbsnd_RowColChange() Handles grdRprBsnD.RowColChange

        On Error Resume Next
        Err.Clear()

        With grdRprBsnD
            'modified yukuta start
            'BeforeEditで処理しているため削除
            'Select Case .Col
            '    Case cSEIBI_NAIYOU
            '        '日本語モードにする
            '        Call ZZ00_com.com_FepSet(.hWnd, 1)
            '    Case Else
            '        '半角モードにする
            '        Call ZZ00_com.com_FepSet(.hWnd, 3)
            'End Select
            'modified yukuta end
            If Me.Visible = True AndAlso Me.Enabled = True _
            AndAlso .Visible = True AndAlso .Enabled = True _
            AndAlso .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean _
            AndAlso .Editable <> VSFlex7.EditableSettings.flexEDNone _
            Then
                If .Row > 0 Then
                    .EditCell()
                End If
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
    Private Sub grdrprbsnd_ChangeEdit() Handles grdRprBsnD.ChangeEdit

        Dim strCheckChar As String = ""
        Dim i As Short
        Dim t As String = ""
        Dim flgGotPeriod As Boolean
        Dim dPeriod2Val As Double
        Dim zeroSuppliedVal As String = ""

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdRprBsnD

            Select Case .Col

                Case cSEIBI_NAIYOU
                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 100 Then
                        .EditText = ZZ00_com.MidB(t, 1, 100)
                        Dim tbWork As TextBox = grdRprBsnD.Editor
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
                        .EditText = ZZ00_com.MidB(t, 1, 15)
                        Dim tbWork As TextBox = grdRprBsnD.Editor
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
                    '********************<<↑↑　故障修正終了　2001/12/03　三戸↑↑>>********************
                    '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_S/////

                    ' 2015/12/10 START
                Case cTANKA, cKOUTIN, cTANKA_ZEINUKI
                    ' 2015/12/10 END
                    t = .EditText
                    If t <> "" Then
                        'modified yukuta start
                        ' 最大文字数を超える場合はカットする（マイナスは除く）
                        If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(Replace(t, "-", "")) > 7 Then
                            If Mid(t, 1, 1) = "-" Then
                                t = Mid(t, 1, 8)
                            Else
                                t = Mid(t, 1, 7)
                            End If
                            .EditText = t
                            Dim tbWork As TextBox = grdRprBsnD.Editor
                            tbWork.SelectionStart = tbWork.TextLength
                            '「.EditText = ...」でこのイベントが再度実行される
                            '以降の処理が２重に実行されるのを防ぐためにExitする
                            Exit Sub
                        End If
                        'modified yukuta end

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
                        '単価と工賃は桁数制限にマイナス値を考慮
                        If CDec(t) < 0 And Len6(t) > 8 Then
                            Mid(t, 9, 1) = ControlChars.NullChar
                        ElseIf CDec(t) > 0 And Len6(t) > 7 Then
                            Mid(t, 8, 1) = ControlChars.NullChar
                        End If
                        'Null文字を削除する
                        t = Replace(t, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
                        .EditText = t
                        '///// 2002/11/07 江崎 Ver2.01 調整項目No119対応_E/////
                    End If

                Case cSMALL_SUM
                    .EditText = vbNullString

            End Select
        End With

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
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatArray_Change(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If m_LoadFlg <> 1 Then
            If IsDate6(imdatArray(Index).Text) Then
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    '日付コントロールクリック時、項目チェンジフラグを”済”にし、
    '正常に日付が入力された場合には次のコントロールにセットフォーカスを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    'KeyAscii    , I ,クリックされたボタン
    '返り値
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Sub imdatArray_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If m_LoadFlg <> 1 Then
            If IsDate6(imdatArray(Index).Text) Then
                If KeyAscii <> 46 And KeyAscii <> 8 Then
                    KeyAscii = 0
                    My.Computer.Keyboard.SendKeys("{TAB}")
                End If
            End If
        End If

        '項目チェンジフラグを”済”にする
        m_ChgText_Flg = CHANGED

    End Sub

    '--------------------------------------
    '概要
    'コンボボックスクリック時、項目チェンジフラグを”済”にする
    'クレジット会社がクリックされた場合は、支払回数コンボボックスを作成し、
    '支払回数コンボボックスがクリックされた場合は、利率を表示する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Function SetCredit(ByRef Index As Short) As Object

        On Error Resume Next
        Err.Clear()

        ' $TODO: (要)妥当性確認: If cboArrayD(Index).Tag <> vbNullString Then
        '	Exit Function
        'End If

        Dim SqlCommand As String = "" 'SQL文
        Dim Ret As Short '戻り値
        Dim CrdCd As Short 'クレジット会社コード
        Dim CrdKbn As Integer 'クレジット利率区分
        Dim CrdCount As Integer '支払回数
        Dim Risoku As Decimal '利息
        Dim PushBtn As Short '押下ボタン番号
        Dim ErrNo As Integer 'Err.no
        Dim Errmsg As String = "" 'Err.description

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '項目チェンジフラグを”済”にする
        m_ChgText_Flg = CHANGED
        m_HideData = cboArrayD(Index).Text

        Select Case Index
            Case 10
                imnumArray2(18).Value = 0
                If cboArrayD(10).SelectedIndex <= 0 Then
                    ClearBonusCombo(cboArrayD(3))
                    ClearBonusCombo(cboArrayD(11))
                    Exit Function
                End If
                '利率区分コンボ作成
                '********<< 2001/12/26 EDIT-START NAGAI 故障対応:HS2-0002 >>********
                SqlCommand = "SELECT "
                SqlCommand &= "crdt_typecd, crdt_type "
                SqlCommand &= "FROM MTB_CRDTTYPE "
                SqlCommand &= "WHERE "
                SqlCommand = SqlCommand & "(crdtco_cd=" & cboArrayD(10).Tag(cboArrayD(10).SelectedIndex) & ") AND (del_flg = 0)"
                SqlCommand &= " ORDER BY dsp_num"
                '********<< 2001/12/26 EDIT-E N D NAGAI 故障対応:HS2-0002 >>********
                Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(3), , True)
                If Ret <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "cboArrayD_Click", CStr(Ret), "利率区分コンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                'クレジット支払無
                If chkArray(1).Value = 0 Then
                    imnumArray2(18).Value = 0
                    '利率区分
                    ActivateBonusCombo(cboArrayD(3), False)
                    '支払回数
                    ActivateBonusCombo(cboArrayD(11), False)
                    'ボーナス金額/回数非活性化
                    ActivateBonusDataImNumber(False)
                Else
                    '利率区分活性化
                    ActivateBonusCombo(cboArrayD(3), cboArrayD(10).Text <> "")
                    '支払回数非活性化
                    ActivateBonusCombo(cboArrayD(11), False)
                    'ボーナス金額/回数非活性化
                    ActivateBonusDataImNumber(False)
                End If
            Case 3
                imnumArray2(18).Value = 0
                If cboArrayD(10).SelectedIndex <= 0 Then
                    ClearBonusCombo(cboArrayD(3))
                    ClearBonusCombo(cboArrayD(11))
                    Exit Function
                ElseIf cboArrayD(3).SelectedIndex <= 0 Then
                    ClearBonusCombo(cboArrayD(11))
                    Exit Function
                End If
                '支払回数コンボ作成
                SqlCommand = "SELECT "
                SqlCommand &= "crdt_cnt,crdt_cnt "
                SqlCommand &= "FROM MTB_CRDTRATE "
                SqlCommand &= "WHERE "
                SqlCommand = SqlCommand & "crdtco_cd=" & cboArrayD(10).Tag(cboArrayD(10).SelectedIndex)
                SqlCommand &= " AND "
                SqlCommand = SqlCommand & "crdt_typecd=" & cboArrayD(3).Tag(cboArrayD(3).SelectedIndex)
                SqlCommand &= " ORDER BY crdt_cnt"
                Ret = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayD(11), , True)
                If Ret <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "cboArrayD_Click", CStr(Ret), "支払回数コンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                'クレジット支払無
                If chkArray(1).Value = 0 Then
                    imnumArray2(18).Value = 0
                    '利率区分
                    ActivateBonusCombo(cboArrayD(3), False)
                    '支払回数
                    ActivateBonusCombo(cboArrayD(11), False)

                    'ボーナス金額/回数非活性化
                    ActivateBonusDataImNumber(False)
                Else
                    '利率区分活性化
                    ActivateBonusCombo(cboArrayD(3), True)
                    '支払回数活性化
                    If cboArrayD(3).Text <> "" Then
                        ActivateBonusCombo(cboArrayD(11), True)
                        ' TODO: cboArrayD(3).KillClickFocus = False
                    End If
                    'ボーナス金額/回数非活性化
                    ActivateBonusDataImNumber(False)
                End If

            Case 11
                If cboArrayD(10).SelectedIndex <= 0 Then
                    ClearBonusCombo(cboArrayD(3))
                    ClearBonusCombo(cboArrayD(11))
                    Exit Function
                ElseIf cboArrayD(3).SelectedIndex <= 0 Then
                    ClearBonusCombo(cboArrayD(11))
                    Exit Function
                End If
                '利息非活性化
                imnumArray2(18).Value = 0
                imnumArray2(18).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                ' TODO: imnumArray2(18).BorderStyle = imMask6.imBorderStyleConst.imFixedSingle
                If cboArrayD(3).Text <> vbNullString And cboArrayD(3).Text <> vbNullString And cboArrayD(11).Text <> vbNullString Then

                    CrdCd = cboArrayD(10).Tag(cboArrayD(10).SelectedIndex) 'クレジット会社コード
                    CrdKbn = cboArrayD(3).Tag(cboArrayD(3).SelectedIndex) '利率区分
                    CrdCount = cboArrayD(11).Tag(cboArrayD(11).SelectedIndex) '支払回数

                    'SQL文
                    SqlCommand = "SELECT "
                    SqlCommand &= "cddt_rate "
                    SqlCommand &= "FROM MTB_CRDTRATE "
                    SqlCommand &= "WHERE"
                    SqlCommand = SqlCommand & " crdtco_cd=" & CrdCd
                    SqlCommand &= " AND"
                    SqlCommand = SqlCommand & " crdt_typecd=" & CrdKbn
                    SqlCommand &= " AND"
                    SqlCommand = SqlCommand & " crdt_cnt=" & CrdCount
                    'レコードセットのオープン
                    Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", Recordset)
                    Select Case Ret
                        Case 2
                            Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "cboArrayD_Click", CStr(Ret), "利息作成エラー")
                            Recordset = Nothing
                            Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                            Exit Function
                        Case 3
                            Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "cboArrayD_Click", CStr(Ret), "利息作成エラー")
                            Call Sub_Yokusi_Change(False)
                            Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                            Recordset = Nothing
                            Exit Function
                    End Select

                    '利息設定
                    If Recordset.RecordCount <> 0 Then
                        Risoku = NumChang(Recordset.Fields("cddt_rate").Value)
                    End If
                    imnumArray2(18).Value = Risoku
                    'レコードセットクローズ
                    Call Rs_Close()

                    ActivateBonusDataImNumber(chkArray(1).Value = 1)
                End If
        End Select

    End Function

    Private Sub ClearBonusCombo(ByRef combo As System.Windows.Forms.ComboBox)
        combo.Items.Clear()
        combo.Enabled = False
    End Sub

    Private Sub ActivateBonusCombo(ByRef combo As System.Windows.Forms.ComboBox, ByVal flg As Boolean)
        If flg Then
            combo.Enabled = True
            combo.FlatStyle = FlatStyle.Standard
            combo.TabStop = True
        Else
            combo.Enabled = False
            combo.FlatStyle = FlatStyle.Flat
            combo.TabStop = False
        End If
    End Sub

    Private Sub ActivateBonusDataImNumber(ByVal flg As Boolean)
        If flg Then
            'ボーナス金額活性化
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumArray2(23).Enabled = True
            imnumArray2(23).TabStop = True
            'ボーナス回数活性化
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumArray2(24).Enabled = True
            imnumArray2(24).TabStop = True
        Else
            'ボーナス金額非活性化
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumArray2(23).Enabled = False
            imnumArray2(23).TabStop = False
            'ボーナス回数非活性化
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumArray2(24).Enabled = False
            imnumArray2(24).TabStop = False
        End If
    End Sub

    '--------------------------------------
    '概要
    '-の消えない数値コントロールのKEYDOWNイベント関数
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Sub imnumArray1_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)

        If VB.Left(imnumArray1(Index).Text, 1) = "-" And Len6(imnumArray1(Index).Text) = 2 And (KeyCode = 8 Or KeyCode = 46) Then
            imnumArray1(Index).Clear()
        End If

    End Sub

    '--------------------------------------
    '概要
    '金額の数値コントロールクリック時、数値項目チェンジフラグを”済”にする
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Sub imnumArray2_Change(ByRef Index As Short)

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If Index = 18 Then
            imnumArray2(18).Text = Format6(imnumArray2(18).Value, "##.####")
        End If

    End Sub

    '--------------------------------------
    '概要
    'Imnumコントロールの"-"が消えない対応関数
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Sub imnumArray2_KeyDown(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)
        On Error Resume Next
        Err.Clear()

        If VB.Left(imnumArray2(Index).Text, 1) = "-" And Len6(imnumArray2(Index).Text) = 2 And (KeyCode = 8 Or KeyCode = 46) Then
            imnumArray2(Index).Clear()
        End If
    End Sub

    '--------------------------------------
    '概要
    '金額項目のロストフォーカス処理
    '担当者
    '永井
    'ﾊﾟﾗﾒｰﾀ
    'Index      , I ,       クリックされたコントロールのIndex
    '履歴
    '           2001/08/20  新規作成
    '--------------------------------------
    Private Sub imnumArray2_LostFocus(ByRef Index As Short)

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        If imnumArray2(Index).Value Is Nothing Then
            imnumArray2(Index).Value = 0
        End If

        Select Case Index
            Case 0
                imnumArray2(25).Value = imnumArray2(0).Value '----- ご請求金額（上段→下段）

            Case 25
                imnumArray2(0).Value = imnumArray2(25).Value '----- ご請求金額（下段→上段）
        End Select
        '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

    End Sub

    '--------------------------------------
    '概要
    'ImTextArrayチェンジ
    '担当者
    '永井
    '履歴
    '       2001/12/15      新規作成
    '--------------------------------------
    Private Sub imtxtArray_Change(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '********<< 2001/12/18 EDIT-START NAGAI テキストボックスの文字が消える対処 >>********
        '************************************************************
        '*      登録番号（かな）に入力した文字が消えるバグの対応
        '************************************************************
        DoEvents6()
        imtxtArray(Index).Refresh()
        '********<< 2001/12/18 EDIT-E N D NAGAI テキストボックスの文字が消える対処 >>********

    End Sub

    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    'コンボボックスのフォントサイズ設定
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Sub SetFont()

        Dim i As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        With cboArrayC(3)
            FontChangeSize6(.Font, 9)
            ' TODO: FontChangeSize6(.CaptionFont, 9)
            For i = 0 To .Items.Count - 1
                .Items(9).Font = .Font
            Next
        End With
        With cboArrayC(4)
            ' TODO: FontChangeSize6(.Font, 9)
            ' TODO: FontChangeSize6(.CaptionFont, 9)
            For i = 0 To .Items.Count - 1
                .Items(9).Font = .Font
            Next
        End With
        With cboArrayC(5)
            FontChangeSize6(.Font, 9)
            ' TODO: FontChangeSize6(.CaptionFont, 9)
            For i = 0 To .Items.Count - 1
                .Items(9).Font = .Font
            Next
        End With
        With cboArrayC(6)
            FontChangeSize6(.Font, 9)
            ' TODO: FontChangeSize6(.CaptionFont, 9)
            For i = 0 To .Items.Count - 1
                .Items(9).Font = .Font
            Next
        End With
        With cboArrayC(9)
            FontChangeSize6(.Font, 9)
            ' TODO: FontChangeSize6(.CaptionFont, 9)
            For i = 0 To .Items.Count - 1
                .Items(9).Font = .Font
            Next
        End With
    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub ssatSY01_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatSY01.SelectedIndexChanged
        ' TODO :Private Sub ssatSY01_BeforeTabClick(ByVal NewTab As ActiveTabs.SSTab, ByVal Cancel As ActiveTabs.SSReturnBoolean) Handles ssatSY01.BeforeTabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(ssatSY01.TabCount) - 1
            ssatSY01.TabPages(i).Image = hitosrep.My.Resources.Resources.bmp9004
        Next

        ssatSY01.SelectedTab.Image = hitosrep.My.Resources.Resources.bmp9007


    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    'テキストボックスクリック時、項目チェンジフラグを”済”にする
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '返り値
    '履歴
    '           2001/08/20                  新規作成
    '--------------------------------------
    Private Sub txtArray_Change(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '項目チェンジフラグを”済”にする
        m_ChgText_Flg = CHANGED

        '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****
        'お客様名が変更された場合
        If Index = 0 Then

            'タブ上のお客様名も変更する
            txtCust.Text = txtArray(0).Text

        End If
        '**** << 2003/12/26 NAGAI-EDIT-START (VER 3.00) >> ****

    End Sub

    '--------------------------------------
    '概要
    'テキストフィールドがフォーカスを得た時に行う処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/09/02                  新規作成
    '--------------------------------------
    Private Sub imtxtArray_GotFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        m_HideData = imtxtArray(Index).Text

        Select Case Index
            Case 0, 1
                'フレ番がアクティブな場合
                If m_HideData_Flm = ControlChars.NullChar Then
                    m_HideData_Flm = Trim(imtxtArray(0).Text) & "-" & Trim(imtxtArray(1).Text)
                End If
        End Select


    End Sub

    '--------------------------------------
    '概要
    'テキストフィールドがフォーカスを失った時に行う処理
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/09/02                  新規作成
    '--------------------------------------
    Private Sub imtxtArray_LostFocus(ByRef Index As Short)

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

        '処理の対象項目
        Select Case Index
            Case 0, 1
                '************************************************************
                '*      フレームナンバーの場合
                '************************************************************
                '希望車のフレ番がアクティブな場合は処理終了
                If (Me.ActiveControl Is imtxtArray(0)) Or (Me.ActiveControl Is imtxtArray(1)) Then
                    Exit Sub
                End If

                '退避した値と同じ場合は処理終了（退避エリアをクリア）
                If Trim(imtxtArray(0).Text) & "-" & Trim(imtxtArray(1).Text) = m_HideData_Flm Then
                    m_HideData_Flm = ControlChars.NullChar
                    Exit Sub
                End If

                Ret = SyaryoHikaku(ZZ00_com, G_SysDb, ByVal6(imtxtArray(0).Text), ByVal6(imtxtArray(1).Text), sHaiki)

                Select Case Ret
                    Case 1
                        '' '                    'ヒットしない場合はクリア
                        '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                        txtSyanai(0).Text = vbNullString '----- 社内機種
                        txtSyanai(1).Text = vbNullString '----- 社内タイプ
                        txtSyanai(2).Text = vbNullString '----- ＨＥＳ名
                        m_EngnoHed = vbNullString '----- エンジンナンバーＨＥＡＤ
                        m_Engno = vbNullString '----- エンジンナンバー
                        '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

                        m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア
                        Exit Sub
                    Case 2
                        'ロックエラー
                        Call ZZ00_com.com_showMessage("SH01E75", Me.hWnd, PushBtn, "車両情報の表示")
                        Recordset.Close()
                        Exit Sub
                    Case 3
                        'その他エラー
                        Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "imtxtArray_LostFocus", CStr(Ret), New String() {G_SysDb.Errors(0).Description})
                        Call Sub_Yokusi_Change(False)
                        Exit Sub
                End Select

                'イベントの抑止
                ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = "change"
                ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = "change"

                Call SetSyaryou_Auto() '値の設定

                '抑止解除
                ' $TODO: (要)妥当性確認: cboArrayD(1).Tag = vbNullString
                ' $TODO: (要)妥当性確認: cboArrayD(2).Tag = vbNullString

                m_HideData_Flm = ControlChars.NullChar '----- 退避エリアのクリア

            Case Else
                Exit Sub

        End Select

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
        Dim i As Integer

        On Error Resume Next
        Err.Clear()

        NotEqual = 0
        With wk_Recordset

            '********************<<↓↓条件分岐修正開始　2001/12/04　三戸↓↓>>*******************
            Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value) '----- 商品区分
            Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value) '----- メーカー
            cboArrayC(3).Text = NullChang(.Fields("gds_model").Value)   '----- 商品機種
            cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- 商品タイプ
            cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- 商品カラー
            cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 年式
            imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 排気量

            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            cboArrayC(12).Text = NullChang(.Fields("gds_rgtarea").Value)
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

            imtxtArray(6).Text = NullChang(.Fields("gds_rgtkana").Value) '----- 登録番号（かな）
            imtxtArray(7).Text = NullChang(.Fields("gds_rgtno").Value) '----- 登録番号（番号）
            imnumArray1(2).Text = NullChang(.Fields("gds_milarge").Value) '----- 走行距離
            imtxtArray(0).Text = NullChang(.Fields("gds_frmhed").Value) '-----フレームナンバーHEAD
            imtxtArray(1).Text = NullChang(.Fields("gds_frmno").Value) '-----フレームナンバー
            imdatArray(2).Value = Format6(.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD") '----- 初年度登録年月日
            imdatArray(4).Value = Format6(.Fields("gds_motlmt").Value, "YYYY/MM/DD") '----- 車検期限年月日
            imdatArray(6).Value = Format6(.Fields("gds_chkdate").Value, "YYYY/MM/DD") '----- 次回点検年月日
            txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 社内機種
            txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 社内タイプ
            txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- HES名
            m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- エンジンナンバーHEAD
            m_Engno = NullChang(.Fields("gds_engno").Value) '----- エンジンナンバー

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
        SQL = SQL & " gds_frmhed=" & ZZ00_com.com_convSQL(FNoHead) & " AND gds_frmno=" & ZZ00_com.com_convSQL(FNoTail) & " AND del_flg=0"
        '********<< 2002/03/26 NAGAI EDIT-E N D 故障対応（故障番号：S-046） >>********

        Ret = ZZ00_com.com_makNewRecordset(DB, SQL, "", wk_Recordset)
        If Ret = SUCCESS Then
            With wk_Recordset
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
    'ＳＳスクロールの制御（数値コントロール）
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/08/21                  新規作成
    '--------------------------------------
    Private Sub imnumArray2_GotFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '********<< 2002/03/14 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        '' ''********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        If imnumArray2(Index).Value = 0 Then
            imnumArray2(Index).Value = Null6
        End If
        '********<< 2002/03/14 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

    End Sub

    '--------------------------------------
    '概要
    'ＳＳスクロールの制御（コンボボックス）
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/08/21                  新規作成
    '--------------------------------------
    Private Sub cboArrayC_GotFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Select Case Index
            Case 3, 4, 5, 6
                m_HideData = Trim(cboArrayC(Index).SelectedIndex)
            Case Else
                m_HideData = Trim(cboArrayC(Index).Text)
        End Select

    End Sub

    '--------------------------------------
    '概要
    'ドロップダウンリスト選択時に値を退避する
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコントロールのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/08/21                  新規作成
    '--------------------------------------
    Private Sub cboArrayD_GotFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Select Case Index
            Case 1, 2
                m_HideData = cboArrayD(Index).SelectedIndex
            Case Else
                m_HideData = cboArrayD(Index).Text
        End Select

    End Sub

    '--------------------------------------
    '概要
    'ＳＳスクロールの制御（チェックボックス）
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたボタンのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/09/05                  新規作成
    '--------------------------------------
    Private Sub chkArray_GotFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'IME設定
        Call ZZ00_com.com_FepSet(chkArray(Index).hWnd, 3)

    End Sub

    '--------------------------------------
    '概要
    'FEPの制御（チェックボックス）
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたボタンのIndex
    '戻り値
    '   無し
    '履歴
    '           2001/09/05                  新規作成
    '--------------------------------------
    Private Sub chkArray_LostFocus(ByRef Index As Short)

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'IME設定
        Call ZZ00_com.com_FepSet(chkArray(Index).hWnd, 1)

    End Sub

    '--------------------------------------
    '概要
    'システムDB用レコードセットのクリアを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '戻り値
    '   無し
    '履歴
    '           2001/09/10                  新規作成
    '--------------------------------------
    Private Sub Rs_Close()

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'Recordset.Close
        Recordset = Nothing

    End Sub

    '--------------------------------------
    '概要
    'コンボボックスの絞りこみを行う
    '担当者
    '藤本
    'ﾊﾟﾗﾒｰﾀ
    'Index       , I ,クリックされたコンボボックスのIndex
    '戻り値
    '   異常終了なら、1
    '   正常終了なら、0
    '無し
    '履歴
    '           2001/09/14                  新規作成
    '--------------------------------------
    Private Function SqueezeCmb(ByRef Index As Short) As Short

        Dim SqlCommand As String = "" 'SQL文
        Dim nRtn As Short '関数戻り値
        Dim sName As String = "" '一時退避用文字列
        Dim PushBtn As Short '押下ボタン番号
        Dim str As String = "" '変更されたカラム名

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        SqueezeCmb = FAILURE

        Select Case Index

            Case 1
                '値の退避
                If cboArrayC(3).Text <> "" Then
                    sName = cboArrayC(3).Text
                End If

                'メーカー選択-機種のコンボを絞り込む
                'SQL文
                SqlCommand = "SELECT COUNT(gds_cd),gds_model FROM MTB_GDSINF "
                If cboArrayD(1).Text <> "" And cboArrayD(2).Text <> "" Then
                    SqlCommand = SqlCommand & "WHERE (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ") AND (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ")"
                ElseIf (cboArrayD(1).Text <> "") Then
                    SqlCommand = SqlCommand & "WHERE (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ")"
                ElseIf (cboArrayD(2).Text <> "") Then
                    SqlCommand = SqlCommand & "WHERE (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ")"
                End If
                SqlCommand &= " GROUP BY gds_model"
                '機種
                nRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(3), , False)
                '戻り値の判定
                If nRtn <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "SqueezeCmb", CStr(nRtn), "機種コンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                '退避データの設定
                cboArrayC(3).Text = sName

            Case 2
                '値の退避
                If cboArrayC(3).Text <> "" Then
                    sName = cboArrayC(3).Text
                End If

                'メーカー選択-機種のコンボを絞り込む
                'SQL文
                SqlCommand = "SELECT COUNT(gds_cd),gds_model FROM MTB_GDSINF "
                If (cboArrayD(1).Text <> "") And (cboArrayD(2).Text <> "") Then
                    SqlCommand = SqlCommand & "WHERE (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ") AND (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ")"
                ElseIf (cboArrayD(1).Text <> "") Then
                    SqlCommand = SqlCommand & "WHERE (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ")"
                ElseIf (cboArrayD(2).Text <> "") Then
                    SqlCommand = SqlCommand & "WHERE (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ")"
                End If
                SqlCommand &= " GROUP BY gds_model"
                '機種
                nRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(3), , False)
                '戻り値の判定
                If nRtn <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "SqueezeCmb", CStr(nRtn), "機種コンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                '退避データの設定
                cboArrayC(3).Text = sName

            Case 3
                '値の退避
                If cboArrayC(4).Text <> "" Then
                    sName = cboArrayC(4).Text
                End If

                '機種を選択-タイプのコンボを絞り込む
                'SQL文
                SqlCommand = "SELECT COUNT(gds_cd),gds_type FROM MTB_GDSINF WHERE "
                '条件を作成
                '商品区分
                If cboArrayD(1).Text <> "" Then
                    SqlCommand = SqlCommand & " (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ") AND "
                End If
                'メーカー
                If cboArrayD(2).Text <> "" Then
                    SqlCommand = SqlCommand & " (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ") AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboArrayC(3).Text = "" Then
                    SqlCommand &= " (gds_model IS NULL) "
                Else
                    SqlCommand = SqlCommand & " (gds_model = " & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ") "
                End If
                SqlCommand &= " GROUP BY gds_type"
                'タイプ
                nRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(4), , False)
                '戻り値の判定
                If nRtn <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "SqueezeCmb", CStr(nRtn), "タイプコンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                '退避データの設定
                cboArrayC(4).Text = sName

            Case 4
                '値の退避
                If cboArrayC(5).Text <> "" Then
                    sName = cboArrayC(5).Text
                End If

                'タイプを選択-商品カラーを絞り込む
                'SQL文
                SqlCommand = "SELECT COUNT(gds_cd),gds_clr FROM MTB_GDSINF WHERE "
                '条件を作成
                '商品区分
                If cboArrayD(1).Text <> "" Then
                    SqlCommand = SqlCommand & " (gds_typecd = " & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ") AND "
                End If
                'メーカー
                If cboArrayD(2).Text <> "" Then
                    SqlCommand = SqlCommand & " (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ") AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboArrayC(3).Text = "" Then
                    SqlCommand &= " (gds_model IS NULL) AND "
                Else
                    SqlCommand = SqlCommand & " (gds_model =" & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ") AND "
                End If
                'タイプ(空文字はNULLに読み替える)
                If cboArrayC(4).Text = "" Then
                    SqlCommand &= " (gds_type IS NULL) "
                Else
                    SqlCommand = SqlCommand & " (gds_type = " & ZZ00_com.com_convSQL(cboArrayC(4).Text) & ") "
                End If
                SqlCommand &= " GROUP BY gds_clr"
                'カラー
                nRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(5), , False)
                '戻り値の判定
                If nRtn <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "SqueezeCmb", CStr(nRtn), "カラーコンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                '退避データの設定
                cboArrayC(5).Text = sName

            Case 5
                '値の退避
                If cboArrayC(6).Text <> "" Then
                    sName = cboArrayC(6).Text
                End If
                'カラーを選択-年式を絞り込む
                'SQL文
                SqlCommand = "SELECT COUNT(gds_cd),gds_year FROM MTB_GDSINF WHERE "
                '条件を作成
                '商品区分
                If cboArrayD(1).Text <> "" Then
                    SqlCommand = SqlCommand & " (gds_typecd =" & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ") AND "
                End If
                'メーカー
                If cboArrayD(2).Text <> "" Then
                    SqlCommand = SqlCommand & " (maker_cd = " & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ") AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboArrayC(3).Text = "" Then
                    SqlCommand &= " (gds_model IS NULL) AND "
                Else
                    SqlCommand = SqlCommand & " (gds_model = " & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ") AND "
                End If
                'タイプ(空文字はNULLに読み替える)
                If cboArrayC(4).Text = "" Then
                    SqlCommand &= " (gds_type IS NULL) AND "
                Else
                    SqlCommand = SqlCommand & " (gds_type = " & ZZ00_com.com_convSQL(cboArrayC(4).Text) & ") AND "
                End If
                'カラー(空文字はNULLに読み替える)
                If cboArrayC(5).Text = "" Then
                    SqlCommand &= " (gds_clr IS NULL) "
                Else
                    SqlCommand = SqlCommand & " (gds_clr = " & ZZ00_com.com_convSQL(cboArrayC(5).Text) & ") "
                End If
                SqlCommand &= " GROUP BY gds_year"
                '年式
                nRtn = ZZ00_com.com_setComboData(G_SysDb, SqlCommand, cboArrayC(6), , False)

                '戻り値の判定
                If nRtn <> 0 Then
                    Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "SqueezeCmb", CStr(nRtn), "年式コンボ作成エラー")
                    Call Sub_Yokusi_Change(False) '----- 画面項目の抑止
                    Exit Function
                End If

                '退避データの設定
                cboArrayC(6).Text = sName

        End Select

        'フォントサイズ設定（コンボ）=勝手にフォントが変わるバグ対応
        Call SetFont()
        Call RedrawWindow(Me)

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '画面項目を一旦見積状態に戻す関数を呼び、受付/売上状態にする関数を呼ぶ。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'intGoStatusMD       , I ,　変更先商談ステータス(1＝見積、2、受付　3、売上
    '                         4、月締め後　5、未レジスト　6、エラー時)
    'intZenStatus       , I ,　変更元商談ステータス(1＝見積、2、受付　3、売上)
    '                           4、月締め後　5、未レジスト　6、エラー時)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Status_Chenge(ByRef intGoStatus As Short, ByRef intZenStatus As Short)

        Const CnsGoSts As Boolean = False
        Const CnsBackSts As Boolean = True

        On Error Resume Next
        Err.Clear()

        '***********************
        '元の商談ステータスの判定
        '***********************
        Select Case intZenStatus

            Case mCnsMitumori '見積の場合
                '商談ステータス見積を見積前に戻す
                Call Sub_Mitumori_Change(CnsBackSts)
            Case mCnsUketuke '受付の場合
                '商談ステータス受付を見積前に戻す
                Call Sub_Uketuke_Change(CnsBackSts)
            Case mCnsUriage '売上の場合
                '商談ステータス売上を見積前に戻す
                Call Sub_Uriage_Change(CnsBackSts)
            Case mCnsTukijime '月締めの場合
                '月締めを見積前に戻す
                Call Sub_Tukijime_Change(CnsBackSts)
            Case mCnsRejisuto '未レジストの場合
                '未レジストを見積前に戻す
                Call Sub_Rejisuto_Change(CnsBackSts)
            Case mCnsYokusi '抑止の場合
                '抑止を見積前に戻す
                Call Sub_Yokusi_Change(CnsBackSts)
        End Select

        '***********************
        '次の商談ステータスの判定
        '***********************
        Select Case intGoStatus

            Case mCnsMitumori '見積の場合
                '商談ステータス見積前を見積にする
                Call Sub_Mitumori_Change(CnsGoSts)
            Case mCnsUketuke '受付の場合
                '商談ステータス見積前を受付にする
                Call Sub_Uketuke_Change(CnsGoSts)
            Case mCnsUriage '売上の場合
                '商談ステータス見積前を売上にする
                Call Sub_Uriage_Change(CnsGoSts)
            Case mCnsTukijime '月締めの場合
                '商談ステータス見積前を見積に戻す
                Call Sub_Tukijime_Change(CnsGoSts)
            Case mCnsRejisuto '未レジストの場合
                '商談ステータス見積前を見積に戻す
                Call Sub_Rejisuto_Change(CnsGoSts)
            Case mCnsYokusi '抑止の場合
                '商談ステータス見積前を見積に戻す
                Call Sub_Yokusi_Change(CnsGoSts)
        End Select

        '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
        ' MODIFIED esaki
        ssatSY01.SelectedTab = ssatSY01.TabPages(0)
        '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '--------------------------------------
    '概要
    '未レジスト状態の画面項目を見積前状態に戻す。/見積前状態の画面項目を未レジスト状態にする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もり前にする、false=見積もり)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Rejisuto_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer

        On Error Resume Next
        Err.Clear()

        'アクションボタン
        btnArray(5).Enabled = False

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsRejisuto
        End If

    End Sub

    '--------------------------------------
    '概要
    '見積状態の画面項目を見積前状態に戻す。/見積前状態の画面項目を見積にする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もり前にする、false=見積もり)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Mitumori_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer

        On Error Resume Next
        Err.Clear()

        'default
        btnArray(3).Default = True

        If immskArray(0).Text = "" Then

            btnArray(5).Enabled = False '受付ボタン
        Else
            btnArray(5).Enabled = True '受付ボタン
        End If

        lCnt = 0
        'チェックボックス(chkArray)を非活性にする
        For lCnt = 0 To 7
            chkArray(lCnt).BackColor = Color.White
        Next

        '********************<<↓↓新規追加開始　2001/12/19　三戸↓↓>>********************
        'クレジット項目がチェックされていなければクレジット会社を抑止
        If chkArray(1).Value = 0 Then
            cboArrayD(10).Enabled = False
            cboArrayD(10).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(10).Enabled = True
            cboArrayD(10).FlatStyle = FlatStyle.Standard
        End If

        'クレジット会社に何も入っていなければ利率区分名を抑止
        If cboArrayD(10).Text = vbNullString Then
            cboArrayD(3).Enabled = False
            cboArrayD(3).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(3).Enabled = True
            cboArrayD(3).FlatStyle = FlatStyle.Standard
        End If

        '利率区分名に何も入っていなければ支払い回数を抑止
        If cboArrayD(3).Text = vbNullString Then
            cboArrayD(11).Enabled = False
            cboArrayD(11).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(11).Enabled = True
            cboArrayD(11).FlatStyle = FlatStyle.Standard
        End If

        '支払回数に何も入っていなければボーナス金額とボーナス支払回数を抑止
        If cboArrayD(11).Text = vbNullString Then
            imnumArray2(23).Enabled = False
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            imnumArray2(24).Enabled = False
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Else
            imnumArray2(23).Enabled = True
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            imnumArray2(24).Enabled = True
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        End If
        '********************<<↑↑修正終了　2001/12/19　三戸↑↑>>********************

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsMitumori
        End If
    End Sub

    '--------------------------------------
    '概要
    '受付状態の画面項目を見積状態に戻す。/見積状態の画面項目を受付にする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もりにする、false=受付にする)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Uketuke_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer

        On Error Resume Next
        Err.Clear()

        '*********************
        '（ボタンやラベルの）
        'Captionを変える
        '*********************
        If blnGoStatus = False Then 'ステータスを受付にする場合
            Label1(7).Caption = "SY11"
            Label1(11).Caption = "受付日"
            imdatArray(0).Enabled = True
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Label1(8).Caption = "商品区分*"
            Label1(0).Caption = "修理区分*"
            Label1(34).Caption = "担当者*"
            Label2.Visible = True
            btnArray(9).Visible = True '受付修正登録ボタン
            btnArray(7).Visible = True '受付取消ボタン
            btnArray(12).Visible = True '売上ボタン
            btnArray(5).Visible = False
            StatusImage(1).Visible = True
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
            If m_StreJibaiFlg = "2" Then
                btnArray(13).Visible = True 'e-JIBAI起動ボタン
                btnArray(14).Visible = True 'e-JIBAI接続ボタン
            End If
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
            'default
            btnArray(3).Default = False
            btnArray(9).Default = True

            '見積書印刷(受付版)のイメージを貼り付ける処理
            Call ZZ00_com.com_initSSCommand(btnArray(4), 220, "修理受付票を印刷します。")
        Else 'ステータスを見積もりに戻す場合
            Label1(7).Caption = "SY01"
            Label1(11).Caption = "ご商談日"
            imdatArray(0).Enabled = True
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            btnArray(9).Visible = False '受付修正登録ボタン
            btnArray(7).Visible = False '受付取消ボタン
            btnArray(12).Visible = False '売上ボタン
            btnArray(5).Visible = True '受付ボタン
            btnArray(5).Enabled = True '受付ボタン
            Label1(8).Caption = "商品区分"
            Label1(0).Caption = "修理区分"
            Label1(34).Caption = "担当者"
            Label2.Visible = False
            StatusImage(1).Visible = False
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
            btnArray(13).Visible = False 'e-JIBAI起動ボタン
            btnArray(14).Visible = False 'e-JIBAI接続ボタン
            '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
            'default
            btnArray(9).Default = False
            btnArray(3).Default = True

            '見積書印刷(見積版)のイメージを貼り付ける処理
            Call ZZ00_com.com_initSSCommand(btnArray(4), 208, "修理見積書を印刷します。")
        End If

        '********************<<↓↓新規追加開始　2001/12/19　三戸↓↓>>********************

        'クレジット項目がチェックされていなければクレジット会社を抑止
        If chkArray(1).Value = 0 Then
            cboArrayD(10).Enabled = False
            cboArrayD(10).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(10).Enabled = True
            cboArrayD(10).FlatStyle = FlatStyle.Standard
        End If

        'クレジット会社に何も入っていなければ利率区分名を抑止
        If cboArrayD(10).Text = vbNullString Then
            cboArrayD(3).Enabled = False
            cboArrayD(3).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(3).Enabled = True
            cboArrayD(3).FlatStyle = FlatStyle.Standard
        End If

        '利率区分名に何も入っていなければ支払い回数を抑止
        If cboArrayD(3).Text = vbNullString Then
            cboArrayD(11).Enabled = False
            cboArrayD(11).FlatStyle = FlatStyle.Flat
        Else
            cboArrayD(11).Enabled = True
            cboArrayD(11).FlatStyle = FlatStyle.Standard
        End If

        '支払回数に何も入っていなければボーナス金額とボーナス支払回数を抑止
        If cboArrayD(11).Text = vbNullString Then
            imnumArray2(23).Enabled = False
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            imnumArray2(24).Enabled = False
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Else
            imnumArray2(23).Enabled = True
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            imnumArray2(24).Enabled = True
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        End If
        '********************<<↑↑新規追加終了　2001/12/19　三戸↑↑>>********************

        '************************
        '受付時にFalseになる項目
        '************************

        imgStatus.Visible = blnGoStatus
        btnArray(0).Visible = blnGoStatus 'パターン呼び出し
        btnArray(1).Visible = blnGoStatus 'パターン登録
        btnArray(3).Visible = blnGoStatus '見積修正登録
        btnCstSelect.Visible = blnGoStatus 'お客様選択
        imdatArray(1).Visible = blnGoStatus '見積有効期限
        Label1(17).Visible = blnGoStatus '見積有効期限(ラベル)

        lCnt = 0
        'チェックボックス(chkArray)を非活性にする
        For lCnt = 0 To 7
            chkArray(lCnt).BackColor = Color.White
        Next

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsUketuke
        End If
    End Sub

    '--------------------------------------
    '概要
    '売上状態の画面項目を見積状態に戻す。/見積状態の画面項目を売上にする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もりにする、false=売上にする)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Uriage_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer
        Dim intRittai As Short '表示項目の立体(0)/平面を決める(1)
        Dim intRittaiCbo As Short

        On Error Resume Next
        Err.Clear()

        '*******************************
        '（ボタンやラベルの）Captionを
        '変えるものと、売上時にtrue
        'となり、見積時にFalseとなる項目。
        '*******************************
        If blnGoStatus = False Then 'ステータスを売上にする場合
            Label1(7).Caption = "SY21"
            btnArray(10).Visible = True '売上取消ボタン
            btnArray(5).Visible = False '受付ボタン
            'default
            btnArray(3).Default = False

            ' $TODO: BorderStyle変数設定: intRittai = 0
            intRittai = Windows.Forms.BorderStyle.FixedSingle
            intRittaiCbo = Windows.Forms.FlatStyle.Flat
            Label1(11).Caption = "売上日*"
            imdatArray(0).Enabled = False
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Label2.Visible = True
            StatusImage(2).Visible = True
            '見積書印刷(売上版)のイメージを貼り付ける処理
            Call ZZ00_com.com_initSSCommand(btnArray(4), 217, "売上伝票を印刷します。")

            '***************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>***************
            grdRprBsnD.Editable = VSFlex7.EditableSettings.flexEDNone '編集不可にする
            'modified yuktua 
            'grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
            grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
            '***************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>***************

            '/////仕様変更 2005/03/04 江崎 Ver4.00 HMJ検証0304-02対応_S /////
            If m_StreJibaiFlg = "2" Then
                btnArray(13).Visible = True 'e-JIBAI起動ボタン
                btnArray(14).Visible = True 'e-JIBAI接続ボタン
            End If
            '/////仕様変更 2005/03/04 江崎 Ver4.00 HMJ検証0304-02対応_E /////

        Else 'ステータスを見積もりに戻す場合
            Label1(7).Caption = "SY01"
            Label1(11).Caption = "ご商談日"
            imdatArray(0).Enabled = True
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Label2.Visible = False
            btnArray(10).Visible = False '売上取消ボタン
            btnArray(5).Visible = True '受付ボタン
            btnArray(5).Enabled = True '受付ボタン
            ' $TODO: BorderStyle変数設定: intRittai = 1
            intRittai = Windows.Forms.BorderStyle.Fixed3D
            intRittaiCbo = Windows.Forms.FlatStyle.Standard
            'default
            btnArray(3).Default = True

            StatusImage(2).Visible = False
            '見積書印刷(見積版)のイメージを貼り付ける処理
            Call ZZ00_com.com_initSSCommand(btnArray(4), 208, "修理見積書を印刷します。")

            '***************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>***************
            grdRprBsnD.Editable = VSFlex7.EditableSettings.flexEDKbdMouse '編集可にする
            grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
            '***************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>***************

            '/////仕様変更 2005/03/04 江崎 Ver4.00 HMJ検証0304-02対応_S /////
            btnArray(13).Visible = False 'e-JIBAI起動ボタン
            btnArray(14).Visible = False 'e-JIBAI接続ボタン
            '/////仕様変更 2005/03/04 江崎 Ver4.00 HMJ検証0304-02対応_E /////

        End If

        imgStatus.Visible = blnGoStatus
        '*********************************
        '売上時にFalse/見積時にtrueなる項目
        '*********************************

        '補助ボタン
        btnCstSelect.Visible = blnGoStatus 'お客様選択ボタン
        '/////修正 2014/10/22 中村 2014年度改善対応_S /////
        '売上時、明細取込ボタンは非表示ではなく非活性になるように修正
        'btnGetEst.Visible = blnGoStatus '修理明細取込ボタン
        btnGetEst.Enabled = blnGoStatus '修理明細取込ボタン
        '/////修正 2014/10/22 中村 2014年度改善対応_E /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
        btnDelGrd.Enabled = blnGoStatus '一行削除ボタン
        btnAllDelGrd.Enabled = blnGoStatus '全行削除ボタン
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
        '/////追加 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = blnGoStatus '一行追加ボタン
        '/////追加 2014/10/22 中村 2014年度改善対応_E /////

        btnGdsSelect.Enabled = blnGoStatus
        btnGenSelect.Enabled = blnGoStatus
        '********<< 2002/03/19 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        btnCalc(0).Enabled = blnGoStatus '----- 合計計算ボタン（上）
        btnCalc(1).Enabled = blnGoStatus '----- 合計計算ボタン（下）
        btnCalc(2).Enabled = blnGoStatus '----- 調整額計算ボタン
        '********<< 2002/03/19 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

        'その他(ラベルやテキスト)
        imdatArray(1).Visible = blnGoStatus '見積有効期限
        Label1(17).Visible = blnGoStatus '見積有効期限(ラベル)

        imnumArray1(0).Enabled = blnGoStatus '排気量
        imnumArray1(2).Enabled = blnGoStatus '走行距離
        imnumArray2(0).Enabled = blnGoStatus 'ご請求金額
        imnumArray2(10).Enabled = blnGoStatus '調整額
        imnumArray1(0).BorderStyle = intRittai '排気量
        imnumArray1(2).BorderStyle = intRittai '走行距離
        imnumArray2(0).BorderStyle = intRittai 'ご請求金額
        imnumArray2(10).BorderStyle = intRittai '調整額
        '********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        imnumArray2(25).Enabled = blnGoStatus 'ご請求金額（下段）
        imnumArray2(25).BorderStyle = intRittai 'ご請求金額（下段）
        '********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        '自由設定1にチェックがついていたら、自由設定1テキストを非活性
        If chkArray(6).Value = 1 Then
            imtxtArray(3).Enabled = blnGoStatus
            ' TODO: imtxtArray(3).Appearance = intRittai
            imtxtArray(3).BorderStyle = intRittai
        End If

        '自由設定2にチェックがついていたら、自由設定2テキストを非活性
        If chkArray(7).Value = 1 Then
            imtxtArray(4).Enabled = blnGoStatus
            ' TODO: imtxtArray(4).Appearance = intRittai
            imtxtArray(4).BorderStyle = intRittai
        End If

        'チェックボックス(chkArray)を非活性にする
        For lCnt = 3 To 7
            chkArray(lCnt).BackColor = Color.White
            chkArray(lCnt).Enabled = blnGoStatus
            chkArray(lCnt).Appearance = intRittai - 1
        Next

        '**********<<↓↓新規修正開始　2001/12/05　三戸↓↓>>**********

        'コンボボックス(cboArray)を非活性にする
        cboArrayD(0).Enabled = blnGoStatus
        cboArrayD(0).FlatStyle = intRittaiCbo
        cboArrayD(1).Enabled = blnGoStatus
        cboArrayD(1).FlatStyle = intRittaiCbo
        cboArrayD(2).Enabled = blnGoStatus
        cboArrayD(2).FlatStyle = intRittaiCbo
        cboArrayC(3).Enabled = blnGoStatus
        cboArrayC(3).FlatStyle = intRittaiCbo
        cboArrayC(4).Enabled = blnGoStatus
        cboArrayC(4).FlatStyle = intRittaiCbo
        cboArrayC(5).Enabled = blnGoStatus
        cboArrayC(5).FlatStyle = intRittaiCbo
        cboArrayC(6).Enabled = blnGoStatus
        cboArrayC(6).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        cboArrayC(12).Enabled = blnGoStatus
        cboArrayC(12).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
        cboArrayD(8).Enabled = blnGoStatus
        cboArrayD(8).FlatStyle = intRittaiCbo
        cboArrayC(9).Enabled = blnGoStatus
        cboArrayC(9).FlatStyle = intRittaiCbo
        '**********<<↑↑新規修正終了　2001/12/05　三戸↑↑>>**********

        'コンボボックス(imdatArray)を非活性にする
        For lCnt = 1 To 6
            imdatArray(lCnt).Enabled = blnGoStatus
            imdatArray(lCnt).BorderStyle = intRittai
        Next

        imtxtArray(0).Enabled = blnGoStatus 'フレームNO　head
        imtxtArray(1).Enabled = blnGoStatus 'フレームNO
        imtxtArray(5).Enabled = blnGoStatus 'メモ
        imtxtArray(6).Enabled = blnGoStatus '登録番号上
        imtxtArray(7).Enabled = blnGoStatus '登録番号下
        ' TODO: imtxtArray(0).Appearance = intRittai 'フレームNO　head
        ' TODO: imtxtArray(1).Appearance = intRittai 'フレームNO
        ' TODO: imtxtArray(5).Appearance = intRittai 'メモ
        ' TODO: imtxtArray(6).Appearance = intRittai '登録番号上
        ' TODO: imtxtArray(7).Appearance = intRittai '登録番号下
        imtxtArray(0).BorderStyle = intRittai 'フレームNO　head
        imtxtArray(1).BorderStyle = intRittai 'フレームNO
        imtxtArray(5).BorderStyle = intRittai 'メモ
        imtxtArray(6).BorderStyle = intRittai '登録番号上
        imtxtArray(7).BorderStyle = intRittai '登録番号下

        '**********<<↓↓新規追加開始　2001/12/11　三戸↓↓>>**********
        chkArray(0).Enabled = blnGoStatus '現金チェック
        chkArray(0).Appearance = intRittai
        chkArray(1).Enabled = blnGoStatus 'クレジットチェック
        chkArray(1).Appearance = intRittai
        chkArray(2).Enabled = blnGoStatus 'その他チェック
        chkArray(2).Appearance = intRittai

        '現金にチェックがついていたら、現金項目を非活性
        If chkArray(0).Value = 1 Then
            imnumArray2(15).Enabled = blnGoStatus
            imnumArray2(15).BorderStyle = intRittai
        End If

        'クレジットにチェックがついていたら、クレジット項目を非活性
        If chkArray(1).Value = 1 Then
            imnumArray2(16).Enabled = blnGoStatus
            imnumArray2(16).BorderStyle = intRittai
        End If

        'その他にチェックがついていたら、その他項目を非活性
        If chkArray(2).Value = 1 Then
            imnumArray2(17).Enabled = blnGoStatus
            imtxtArray(2).Enabled = blnGoStatus
            imnumArray2(17).BorderStyle = intRittai
            ' TODO: imtxtArray(2).Appearance = intRittai
            imtxtArray(2).BorderStyle = intRittai
        End If

        '********************<<↓↓修正開始　2001/12/19　三戸↓↓>>********************
        'intRittai = 0 なら無条件にクレジット項目を抑止
        If intRittai = 0 Then
            cboArrayD(10).Enabled = False 'クレジット会社
            cboArrayD(10).FlatStyle = FlatStyle.Flat
            cboArrayD(3).Enabled = False '利率区分名
            cboArrayD(3).FlatStyle = FlatStyle.Flat
            cboArrayD(11).Enabled = False '支払回数
            cboArrayD(11).FlatStyle = FlatStyle.Flat
            imnumArray2(23).Enabled = False 'ボーナス金額
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumArray2(24).Enabled = False 'ボーナス支払回数
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        Else

            'クレジット項目がチェックされていなければクレジット会社を抑止
            If chkArray(1).Value = 0 Then
                cboArrayD(10).Enabled = False
                cboArrayD(10).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(10).Enabled = True
                cboArrayD(10).FlatStyle = FlatStyle.Standard
            End If

            'クレジット会社に何も入っていなければ利率区分名を抑止
            If cboArrayD(10).Text = vbNullString Then
                cboArrayD(3).Enabled = False
                cboArrayD(3).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(3).Enabled = True
                cboArrayD(3).FlatStyle = FlatStyle.Standard
            End If

            '利率区分名に何も入っていなければ支払い回数を抑止
            If cboArrayD(3).Text = vbNullString Then
                cboArrayD(11).Enabled = False
                cboArrayD(11).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(11).Enabled = True
                cboArrayD(11).FlatStyle = FlatStyle.Standard
            End If

            '支払回数に何も入っていなければボーナス金額とボーナス支払回数を抑止
            If cboArrayD(11).Text = vbNullString Then
                imnumArray2(23).Enabled = False
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

                imnumArray2(24).Enabled = False
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Else
                imnumArray2(23).Enabled = True
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

                imnumArray2(24).Enabled = True
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            End If

        End If

        btnArray(6).Enabled = blnGoStatus '再計算ボタン

        '**********<<↑↑新規追加終了　2001/12/11　三戸↑↑>>**********

        '********************<<↑↑修正終了　2001/12/19　三戸↑↑>>********************

        'アクションボタン
        btnArray(0).Visible = blnGoStatus 'パターン呼び出し
        btnArray(1).Visible = blnGoStatus 'パターン登録
        btnArray(3).Visible = blnGoStatus '見積修正登録

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsUriage
        End If
    End Sub

    '--------------------------------------
    '概要
    '月締め状態の画面項目を見積状態に戻す。/見積状態の画面項目を月締めにする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もりにする、false=売上にする)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '           2005/02/09                  修正 MOCHIZUKI (故障対応：HPT4-0010)
    '--------------------------------------
    Private Sub Sub_Tukijime_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer
        Dim intRittai As Short '表示項目の立体(1)/平面を決める(0)
        Dim intRittaiCbo As Short

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '*******************************
        '（ボタンやラベルの）Captionを
        '変えるものと、売上時にtrue
        'となり、見積時にFalseとなる項目。
        '*******************************
        If blnGoStatus = False Then
            'ステータスを月締めにする場合
            Label1(11).Caption = "売上日"
            Label1(7).Caption = "SY21"

            btnArray(10).Visible = True '----- 表示：売上取消ボタン
            btnArray(11).Visible = False

            btnArray(10).Enabled = False '----- 非活性：売上取消ボタン
            btnArray(11).Enabled = False '----- 非活性：売上修正登録ボタン

            btnArray(5).Visible = False '----- 非表示：受付ボタン
            btnArray(6).Enabled = False '----- 再計算

            intRittai = Windows.Forms.BorderStyle.FixedSingle
            intRittaiCbo = Windows.Forms.FlatStyle.Flat

            Label2.Visible = True
            '******< 2005/02/09 MOCHIZUKI-START (故障対応：HPT4-0010) >******
            '******< 2005/02/09 MOCHIZUKI-E N D (故障対応：HPT4-0010) >******
            imdatArray(0).Enabled = False
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            StatusImage(2).Visible = True

            Call ZZ00_com.com_initSSCommand(btnArray(4), 217, "売上伝票を印刷します。") '***** 印刷ボタンの張り替え

            '***************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>***************
            grdRprBsnD.Editable = VSFlex7.EditableSettings.flexEDNone '編集不可にする
            'modified yukuta
            'grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
            grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
            '***************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>***************

        Else
            'ステータスを見積もりに戻す場合
            Label1(7).Caption = "SY01"
            Label1(11).Caption = "ご商談日"
            imdatArray(0).Enabled = True
            imdatArray(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            Label2.Visible = False
            btnArray(5).Visible = True '----- 受付ボタン
            btnArray(10).Visible = False '----- 売上取消ボタン
            btnArray(11).Visible = False '----- 売上修正登録ボタン

            btnArray(5).Enabled = True '----- 受付ボタン
            btnArray(6).Enabled = True '----- 再計算
            btnArray(10).Enabled = True '----- 売上取消ボタン
            btnArray(11).Enabled = True '----- 売上修正登録ボタン

            intRittai = Windows.Forms.BorderStyle.Fixed3D
            intRittaiCbo = Windows.Forms.FlatStyle.Standard

            StatusImage(2).Visible = False

            Call ZZ00_com.com_initSSCommand(btnArray(4), 208, "修理見積書を印刷します。") '***** 印刷ボタンの張り替え

            '***************<<↓↓新規追加開始　2001/12/05　三戸↓↓>>***************
            grdRprBsnD.Editable = VSFlex7.EditableSettings.flexEDKbdMouse '編集可にする
            grdRprBsnD.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
            '***************<<↑↑新規追加終了　2001/12/05　三戸↑↑>>***************

        End If

        imgStatus.Visible = blnGoStatus
        '*********************************
        '売上時にFalse/見積時にtrueなる項目
        '*********************************
        'アクションボタン
        btnArray(0).Visible = blnGoStatus '----- パターン呼び出し
        btnArray(1).Visible = blnGoStatus '----- パターン登録
        btnArray(3).Visible = blnGoStatus '----- 見積修正登録

        '補助ボタン
        btnCstSelect.Visible = blnGoStatus '----- お客様選択ボタン
        '/////追加 2014/10/22 中村 2014年度改善対応_S /////
        btnGetEst.Enabled = blnGoStatus '----- 修理明細取込ボタン
        '/////追加 2014/10/22 中村 2014年度改善対応_E /////
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
        btnDelGrd.Enabled = blnGoStatus '----- 一行削除ボタン
        btnAllDelGrd.Enabled = blnGoStatus '----- 全行削除ボタン
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
        '/////追加 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = blnGoStatus '一行追加ボタン
        '/////追加 2014/10/22 中村 2014年度改善対応_E /////
        btnGdsSelect.Enabled = blnGoStatus
        btnGenSelect.Enabled = blnGoStatus
        '********<< 2002/03/19 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        btnCalc(0).Enabled = blnGoStatus '----- 合計計算ボタン（上）
        btnCalc(1).Enabled = blnGoStatus '----- 合計計算ボタン（下）
        btnCalc(2).Enabled = blnGoStatus '----- 調整額計算ボタン
        '********<< 2002/03/19 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

        'その他(ラベルやテキスト)
        imdatArray(1).Visible = blnGoStatus '----- 見積有効期限
        Label1(17).Visible = blnGoStatus '----- 見積有効期限(ラベル)

        imnumArray1(0).Enabled = blnGoStatus '----- 排気量
        imnumArray1(2).Enabled = blnGoStatus '----- 走行距離
        imnumArray2(0).Enabled = blnGoStatus '----- ご請求金額
        imnumArray2(10).Enabled = blnGoStatus '----- 調整額
        imnumArray1(0).BorderStyle = intRittai '----- 排気量
        imnumArray1(2).BorderStyle = intRittai '----- 走行距離
        imnumArray2(0).BorderStyle = intRittai '----- ご請求金額
        imnumArray2(10).BorderStyle = intRittai '----- 調整額
        '********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        imnumArray2(25).Enabled = blnGoStatus '----- ご請求金額（下段）
        imnumArray2(25).BorderStyle = intRittai '----- ご請求金額（下段）
        '********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        '現金にチェックがついていたら、現金項目を非活性
        If chkArray(0).Value = 1 Then
            imnumArray2(15).Enabled = blnGoStatus
            imnumArray2(15).BorderStyle = intRittai
        End If

        'クレジットにチェックがついていたら、クレジット金を非活性
        If chkArray(1).Value = 1 Then
            imnumArray2(16).Enabled = blnGoStatus
            imnumArray2(16).BorderStyle = intRittai
        End If

        'その他にチェックがついていたら、その他テキストを非活性
        If chkArray(2).Value = 1 Then
            imnumArray2(17).Enabled = blnGoStatus
            imtxtArray(2).Enabled = blnGoStatus
            imnumArray2(17).BorderStyle = intRittai
            ' TODO: imtxtArray(2).Appearance = intRittai
            imtxtArray(2).BorderStyle = intRittai
        End If

        '自由設定1にチェックがついていたら、自由設定1テキストを非活性
        If chkArray(6).Value = 1 Then
            imtxtArray(3).Enabled = blnGoStatus
            ' TODO: imtxtArray(3).Appearance = intRittai
            imtxtArray(3).BorderStyle = intRittai
        End If

        '自由設定2にチェックがついていたら、自由設定2テキストを非活性
        If chkArray(7).Value = 1 Then
            imtxtArray(4).Enabled = blnGoStatus
            ' TODO: imtxtArray(4).Appearance = intRittai
            imtxtArray(4).BorderStyle = intRittai
        End If

        lCnt = 0
        'チェックボックス(chkArray)を非活性にする
        For lCnt = 0 To 7
            chkArray(lCnt).BackColor = Color.White
            chkArray(lCnt).Enabled = blnGoStatus
            chkArray(lCnt).Appearance = intRittai - 1
        Next

        'コンボボックス(cboArray)を非活性にする
        '**********<<↓↓修正開始　2001/12/05　三戸↓↓>>**********
        cboArrayD(0).Enabled = blnGoStatus
        cboArrayD(0).FlatStyle = intRittaiCbo
        cboArrayD(1).Enabled = blnGoStatus
        cboArrayD(1).FlatStyle = intRittaiCbo
        cboArrayD(2).Enabled = blnGoStatus
        cboArrayD(2).FlatStyle = intRittaiCbo
        cboArrayC(3).Enabled = blnGoStatus
        cboArrayC(3).FlatStyle = intRittaiCbo
        cboArrayC(4).Enabled = blnGoStatus
        cboArrayC(4).FlatStyle = intRittaiCbo
        cboArrayC(5).Enabled = blnGoStatus
        cboArrayC(5).FlatStyle = intRittaiCbo
        cboArrayC(6).Enabled = blnGoStatus
        cboArrayC(6).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        cboArrayC(12).Enabled = blnGoStatus
        cboArrayC(12).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
        cboArrayD(8).Enabled = blnGoStatus
        cboArrayD(8).FlatStyle = intRittaiCbo
        cboArrayC(9).Enabled = blnGoStatus
        cboArrayC(9).FlatStyle = intRittaiCbo

        '********************<<↓↓修正開始　2001/12/19　三戸↓↓>>********************

        'intRittai = 0 なら無条件にクレジット項目を抑止
        If intRittai = 0 Then
            cboArrayD(10).Enabled = False 'クレジット会社
            cboArrayD(10).FlatStyle = FlatStyle.Flat
            cboArrayD(3).Enabled = False '利率区分名
            cboArrayD(3).FlatStyle = FlatStyle.Flat
            cboArrayD(11).Enabled = False '支払回数
            cboArrayD(11).FlatStyle = FlatStyle.Flat
            imnumArray2(23).Enabled = False 'ボーナス金額
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumArray2(24).Enabled = False 'ボーナス支払回数
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        Else

            'クレジット項目がチェックされていなければクレジット会社を抑止
            If chkArray(1).Value = 0 Then
                cboArrayD(10).Enabled = False
                cboArrayD(10).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(10).Enabled = True
                cboArrayD(10).FlatStyle = FlatStyle.Standard
            End If

            'クレジット会社に何も入っていなければ利率区分名を抑止
            If cboArrayD(10).Text = vbNullString Then
                cboArrayD(3).Enabled = False
                cboArrayD(3).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(3).Enabled = True
                cboArrayD(3).FlatStyle = FlatStyle.Standard
            End If

            '利率区分名に何も入っていなければ支払い回数を抑止
            If cboArrayD(3).Text = vbNullString Then
                cboArrayD(11).Enabled = False
                cboArrayD(11).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(11).Enabled = True
                cboArrayD(11).FlatStyle = FlatStyle.Standard
            End If

            '支払回数に何も入っていなければボーナス金額とボーナス支払回数を抑止
            If cboArrayD(11).Text = vbNullString Then
                imnumArray2(23).Enabled = False
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

                imnumArray2(24).Enabled = False
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Else
                imnumArray2(23).Enabled = True
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

                imnumArray2(24).Enabled = True
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            End If

        End If
        '**********<<↑↑修正終了　2001/12/05　三戸↑↑>>**********

        '********************<<↑↑修正終了　2001/12/19　三戸↑↑>>********************

        lCnt = 0
        'コンボボックス(imdatArray)を非活性にする
        For lCnt = 0 To 6
            If lCnt <> 1 Then
                imdatArray(lCnt).Enabled = blnGoStatus
                imdatArray(lCnt).BorderStyle = intRittai
            End If
        Next

        imtxtArray(0).Enabled = blnGoStatus 'フレームNO　head
        imtxtArray(1).Enabled = blnGoStatus 'フレームNO
        imtxtArray(5).Enabled = blnGoStatus 'メモ
        imtxtArray(6).Enabled = blnGoStatus '登録番号上
        imtxtArray(7).Enabled = blnGoStatus '登録番号下
        'imtxtArray(0).Appearance = intRittai 'フレームNO　head
        'imtxtArray(1).Appearance = intRittai 'フレームNO
        'imtxtArray(5).Appearance = intRittai 'メモ
        'imtxtArray(6).Appearance = intRittai '登録番号上
        'imtxtArray(7).Appearance = intRittai '登録番号下
        imtxtArray(0).BorderStyle = intRittai 'フレームNO　head
        imtxtArray(1).BorderStyle = intRittai 'フレームNO
        imtxtArray(5).BorderStyle = intRittai 'メモ
        imtxtArray(6).BorderStyle = intRittai '登録番号上
        imtxtArray(7).BorderStyle = intRittai '登録番号下

        DoEvents6()
        'お支払いプラン
        ' $TODO: If imnumArray2(24).Caption.Text = "0" Then '''START
        imnumArray2(18).Enabled = blnGoStatus
        imnumArray2(18).BorderStyle = intRittai
        'End If ''' END

        imnumArray2(23).Enabled = blnGoStatus 'ボーナス金額
        imnumArray2(24).Enabled = blnGoStatus 'ボーナス払い回数
        imnumArray2(23).BorderStyle = intRittai 'ボーナス金額
        imnumArray2(24).BorderStyle = intRittai 'ボーナス払い回数

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsTukijime
        End If

    End Sub

    '--------------------------------------
    '概要
    '抑止状態の画面項目を見積状態に戻す。/見積状態の画面項目を抑止にする。
    '担当者
    '城田
    'ﾊﾟﾗﾒｰﾀ
    'blnGoStatus       , I ,　変更先商談ステータス(true＝見積もりにする、false=抑止にする)
    '戻り値
    'なし
    '無し
    '履歴
    '           2001/10/12                  新規作成
    '--------------------------------------
    Private Sub Sub_Yokusi_Change(ByRef blnGoStatus As Boolean)

        Dim lCnt As Integer
        Dim intRittai As Short
        Dim intRittaiCbo As Short

        On Error Resume Next
        Err.Clear()
        intRittai = Windows.Forms.BorderStyle.FixedSingle
        intRittaiCbo = Windows.Forms.FlatStyle.Flat

        'アクションボタン
        btnArray(0).Enabled = blnGoStatus 'パターン呼び出し
        btnArray(1).Enabled = blnGoStatus 'パターン登録
        btnArray(2).Enabled = blnGoStatus '商談検索
        btnArray(3).Enabled = blnGoStatus '見積修正登録
        btnArray(4).Enabled = blnGoStatus '帳票印刷
        btnArray(5).Enabled = blnGoStatus '受付ボタン
        btnArray(6).Enabled = blnGoStatus '再計算ボタン

        btnArray(7).Enabled = blnGoStatus '受付取消ボタン
        btnArray(9).Enabled = blnGoStatus '受付修正ボタン
        btnArray(10).Enabled = blnGoStatus '売上取消ボタン
        btnArray(11).Enabled = blnGoStatus '売上修正登録ボタン
        btnArray(12).Enabled = blnGoStatus '売上ボタン

        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
        If m_StreJibaiFlg = "2" Then
            btnArray(13).Enabled = blnGoStatus 'e-JIBAI起動ボタン
            btnArray(14).Enabled = blnGoStatus 'e-JIBAI接続ボタン
        End If
        '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

        '補助ボタン
        btnCstSelect.Enabled = blnGoStatus 'お客様選択ボタン
        btnGetEst.Enabled = blnGoStatus '修理明細取込ボタン
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
        btnDelGrd.Enabled = blnGoStatus '一行削除ボタン
        btnAllDelGrd.Enabled = blnGoStatus '全行削除ボタン
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
        '/////追加 2014/10/22 中村 2014年度改善対応_S /////
        btnAddRow.Enabled = blnGoStatus '一行追加ボタン
        '/////追加 2014/10/22 中村 2014年度改善対応_E /////
        btnNewRgs.Enabled = blnGoStatus '新規見積ボタン
        btnClear.Enabled = blnGoStatus '新規見積ボタン
        btnGdsSelect.Enabled = blnGoStatus '商品選択ボタン
        btnGenSelect.Enabled = blnGoStatus '現有車選択ボタン
        '********<< 2002/03/19 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
        btnCalc(0).Enabled = blnGoStatus '----- 合計計算ボタン（上）
        btnCalc(1).Enabled = blnGoStatus '----- 合計計算ボタン（下）
        btnCalc(2).Enabled = blnGoStatus '----- 調整額計算ボタン
        '********<< 2002/03/19 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********

        lCnt = 0

        '遷移元ステータスの格納
        If blnGoStatus = False Then
            m_intSts = mCnsYokusi
        End If

        imdatArray(1).Visible = blnGoStatus '見積有効期限
        Label1(17).Visible = blnGoStatus '見積有効期限(ラベル)

        imnumArray1(0).Enabled = blnGoStatus '排気量
        imnumArray1(2).Enabled = blnGoStatus '走行距離
        imnumArray2(0).Enabled = blnGoStatus 'ご請求金額
        imnumArray2(10).Enabled = blnGoStatus '調整額
        imnumArray1(0).BorderStyle = intRittai '排気量
        imnumArray1(2).BorderStyle = intRittai '走行距離
        imnumArray2(0).BorderStyle = intRittai 'ご請求金額
        imnumArray2(10).BorderStyle = intRittai '調整額
        '********<< 2002/02/18 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
        imnumArray2(25).Enabled = blnGoStatus 'ご請求金額（下段）
        imnumArray2(25).BorderStyle = intRittai 'ご請求金額（下段）
        '********<< 2002/02/18 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********

        '現金にチェックがついていたら、現金項目を非活性
        If chkArray(0).Value = 1 Then
            imnumArray2(15).Enabled = blnGoStatus
            imnumArray2(15).BorderStyle = intRittai
        End If

        'クレジットにチェックがついていたら、クレジット金を非活性
        If chkArray(1).Value = 1 Then
            imnumArray2(16).Enabled = blnGoStatus
            imnumArray2(16).BorderStyle = intRittai
        End If

        'その他にチェックがついていたら、その他テキストを非活性
        If chkArray(2).Value = 1 Then
            imnumArray2(17).Enabled = blnGoStatus
            imtxtArray(2).Enabled = blnGoStatus
            imnumArray2(17).BorderStyle = intRittai
            ' TODO: imtxtArray(2).Appearance = intRittai
            imtxtArray(2).BorderStyle = intRittai
        End If

        '自由設定1にチェックがついていたら、自由設定1テキストを非活性
        If chkArray(6).Value = 1 Then
            imtxtArray(3).Enabled = blnGoStatus
            ' TODO: imtxtArray(3).Appearance = intRittai
            imtxtArray(3).BorderStyle = intRittai
        End If

        '自由設定2にチェックがついていたら、自由設定2テキストを非活性
        If chkArray(7).Value = 1 Then
            imtxtArray(4).Enabled = blnGoStatus
            ' TODO: imtxtArray(4).Appearance = intRittai
            imtxtArray(4).BorderStyle = intRittai
        End If

        lCnt = 0
        'チェックボックス(chkArray)を非活性にする
        For lCnt = 0 To 7
            chkArray(lCnt).BackColor = Color.White
            chkArray(lCnt).Enabled = blnGoStatus
            chkArray(lCnt).Appearance = intRittai - 1
        Next

        'コンボボックス(cboArray)を非活性にする
        '**********<<↓↓修正開始　2001/12/05　三戸↓↓>>**********
        cboArrayD(0).Enabled = blnGoStatus
        cboArrayD(0).FlatStyle = intRittaiCbo
        cboArrayD(1).Enabled = blnGoStatus
        cboArrayD(1).FlatStyle = intRittaiCbo
        cboArrayD(2).Enabled = blnGoStatus
        cboArrayD(2).FlatStyle = intRittaiCbo
        cboArrayC(3).Enabled = blnGoStatus
        cboArrayC(3).FlatStyle = intRittaiCbo
        cboArrayC(4).Enabled = blnGoStatus
        cboArrayC(4).FlatStyle = intRittaiCbo
        cboArrayC(5).Enabled = blnGoStatus
        cboArrayC(5).FlatStyle = intRittaiCbo
        cboArrayC(6).Enabled = blnGoStatus
        cboArrayC(6).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        cboArrayC(12).Enabled = blnGoStatus
        cboArrayC(12).FlatStyle = intRittaiCbo
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
        cboArrayD(8).Enabled = blnGoStatus
        cboArrayD(8).FlatStyle = intRittaiCbo
        cboArrayC(9).Enabled = blnGoStatus
        cboArrayC(9).FlatStyle = intRittaiCbo

        '********************<<↓↓修正開始　2001/12/19　三戸↓↓>>********************
        'intRittai = 0 なら無条件にクレジット項目を抑止
        If intRittai = 0 Then
            cboArrayD(10).Enabled = False 'クレジット会社
            cboArrayD(10).FlatStyle = FlatStyle.Flat
            cboArrayD(3).Enabled = False '利率区分名
            cboArrayD(3).FlatStyle = FlatStyle.Flat
            cboArrayD(11).Enabled = False '支払回数
            cboArrayD(11).FlatStyle = FlatStyle.Flat
            imnumArray2(23).Enabled = False 'ボーナス金額
            imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumArray2(24).Enabled = False 'ボーナス支払回数
            imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        Else

            'クレジット項目がチェックされていなければクレジット会社を抑止
            If chkArray(1).Value = 0 Then
                cboArrayD(10).Enabled = False
                cboArrayD(10).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(10).Enabled = True
                cboArrayD(10).FlatStyle = FlatStyle.Standard
            End If

            'クレジット会社に何も入っていなければ利率区分名を抑止
            If cboArrayD(10).Text = vbNullString Then
                cboArrayD(3).Enabled = False
                cboArrayD(3).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(3).Enabled = True
                cboArrayD(3).FlatStyle = FlatStyle.Standard
            End If

            '利率区分名に何も入っていなければ支払い回数を抑止
            If cboArrayD(3).Text = vbNullString Then
                cboArrayD(11).Enabled = False
                cboArrayD(11).FlatStyle = FlatStyle.Flat
            Else
                cboArrayD(11).Enabled = True
                cboArrayD(11).FlatStyle = FlatStyle.Standard
            End If

            '支払回数に何も入っていなければボーナス金額とボーナス支払回数を抑止
            If cboArrayD(11).Text = vbNullString Then
                imnumArray2(23).Enabled = False
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

                imnumArray2(24).Enabled = False
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Else
                imnumArray2(23).Enabled = True
                imnumArray2(23).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

                imnumArray2(24).Enabled = True
                imnumArray2(24).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            End If

        End If
        '**********<<↑↑修正開始　2001/12/05　三戸↑↑>>**********
        '********************<<↑↑修正終了　2001/12/19　三戸↑↑>>********************

        lCnt = 0
        '日付コントロール(imdatArray)を非活性にする
        For lCnt = 0 To 6
            If lCnt <> 1 Then
                imdatArray(lCnt).Enabled = blnGoStatus
                imdatArray(lCnt).BorderStyle = intRittai
            End If
        Next

        imtxtArray(0).Enabled = blnGoStatus 'フレームNO　head
        imtxtArray(1).Enabled = blnGoStatus 'フレームNO
        imtxtArray(5).Enabled = blnGoStatus 'メモ
        imtxtArray(6).Enabled = blnGoStatus '登録番号上
        imtxtArray(7).Enabled = blnGoStatus '登録番号下
        ' TODO: imtxtArray(0).Appearance = intRittai 'フレームNO　head
        ' TODO: imtxtArray(1).Appearance = intRittai 'フレームNO
        ' TODO: imtxtArray(5).Appearance = intRittai 'メモ
        ' TODO: imtxtArray(6).Appearance = intRittai '登録番号上
        ' TODO: imtxtArray(7).Appearance = intRittai '登録番号下
        imtxtArray(0).BorderStyle = intRittai 'フレームNO　head
        imtxtArray(1).BorderStyle = intRittai 'フレームNO
        imtxtArray(5).BorderStyle = intRittai 'メモ
        imtxtArray(6).BorderStyle = intRittai '登録番号上
        imtxtArray(7).BorderStyle = intRittai '登録番号下
        DoEvents6()
        'お支払いプラン
        ' $TODO: If imnumArray2(24).Caption.Text = "0" Then '''START
        imnumArray2(18).Enabled = blnGoStatus
        imnumArray2(18).BorderStyle = intRittai
        'End If '''END

        imnumArray2(23).Enabled = blnGoStatus 'ボーナス金額
        imnumArray2(24).Enabled = blnGoStatus 'ボーナス払い回数
        imnumArray2(23).BorderStyle = intRittai 'ボーナス金額
        imnumArray2(24).BorderStyle = intRittai 'ボーナス払い回数

    End Sub

    '--------------------------------------
    '概要
    'コンボボックス絞込みに乗じて商品情報を取得して画面に表示する
    '担当者
    '河野・永井
    'ﾊﾟﾗﾒｰﾀ
    '戻り値     , O ,       戻り値（0:正常  1:異常）
    '履歴
    '           2001/09/14  新規作成
    '--------------------------------------
    Private Function SetHaikiryou(ByRef ChgColumn As String) As Short

        Dim SqlCommand As String = ""
        Dim Ret As Short
        Dim rs As ADODB.Recordset 'ＡＤＯレコードセット
        Dim PushBtn As Short
        Dim Ted As String = "" 'TBLから取得した排気量
        Dim FNoHead As String = "" 'TBLから取得したフレームナンバーHED
        Dim str As String = "" 'メッセージ用文字列

        On Error Resume Next
        Err.Clear()

        SetHaikiryou = FAILURE

        rs = New ADODB.Recordset()

        SqlCommand = "SELECT * FROM MTB_GDSINF"

        '商品区分
        If cboArrayD(1).Text = "" Then
            SqlCommand &= " WHERE (gds_typecd IS NULL)"
        Else
            SqlCommand = SqlCommand & " WHERE (gds_typecd=" & cboArrayD(1).Tag(cboArrayD(1).SelectedIndex) & ")"
        End If

        'メーカー
        If cboArrayD(2).Text = "" Then
            SqlCommand &= " AND (maker_cd IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (maker_cd=" & cboArrayD(2).Tag(cboArrayD(2).SelectedIndex) & ")"
        End If

        '機種
        If cboArrayC(3).Text = "" Then
            SqlCommand &= " AND (gds_model IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_model=" & ZZ00_com.com_convSQL(cboArrayC(3).Text) & ")"
        End If
        'タイプ
        If cboArrayC(4).Text = "" Then
            SqlCommand &= " AND (gds_type IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_type=" & ZZ00_com.com_convSQL(cboArrayC(4).Text) & ")"
        End If
        'カラー
        If cboArrayC(5).Text = "" Then
            SqlCommand &= " AND (gds_clr IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_clr=" & ZZ00_com.com_convSQL(cboArrayC(5).Text) & ")"
        End If
        '年式
        If Trim(cboArrayC(6).Text) = "" Then
            SqlCommand &= " AND (gds_year IS NULL)"
        Else
            SqlCommand = SqlCommand & " AND (gds_year=" & ZZ00_com.com_convSQL(cboArrayC(6).Text) & ")"
        End If

        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, "", rs)
        Select Case Ret
            Case 0
                With rs

                    '********************<<↓↓故障修正開始　2002/01/29　三戸↓↓>>********************
                    Call getCmbItem(cboArrayD(1), .Fields("gds_typecd").Value) '----- 商品区分
                    Call getCmbItem(cboArrayD(2), .Fields("maker_cd").Value) '----- メーカー
                    '********************<<↑↑故障修正終了　2002/01/29　三戸↑↑>>********************

                    cboArrayC(3).Text = NullChang(.Fields("gds_model").Value)   '----- 機種
                    cboArrayC(4).Text = NullChang(.Fields("gds_type").Value) '----- タイプ
                    cboArrayC(5).Text = NullChang(.Fields("gds_clr").Value) '----- カラー
                    cboArrayC(6).Text = NullChang(.Fields("gds_year").Value) '----- 年式

                    imnumArray1(0).Text = NullChang(.Fields("gds_ted").Value) '----- 排気量
                    imtxtArray(0).Text = NullChang(.Fields("gds_frmhed").Value) '----- フレームナンバーＨＥＡＤ

                    txtSyanai(0).Text = NullChang(.Fields("hm_model").Value) '----- 社内機種
                    txtSyanai(1).Text = NullChang(.Fields("hm_type").Value) '----- 社内タイプ
                    txtSyanai(2).Text = NullChang(.Fields("hm_hes").Value) '----- HES名
                    m_EngnoHed = NullChang(.Fields("gds_enghed").Value) '----- エンジンナンバーHEAD
                End With

                rs.Close()

            Case 1
                'ゼロ件時はクリア
                '**** << 2004/01/09 NAGAI-EDIT-START (VER 3.00) >> ****
                txtSyanai(0).Text = vbNullString '----- 社内機種
                txtSyanai(1).Text = vbNullString '----- 社内タイプ
                txtSyanai(2).Text = vbNullString '----- HES名
                m_EngnoHed = vbNullString '----- エンジンナンバーHEAD
                m_Engno = vbNullString '----- エンジンナンバー
                '**** << 2004/01/09 NAGAI-EDIT-E N D (VER 3.00) >> ****

            Case 2, 3
                Call ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, CurID, "SetHaikiryou", "車両情報ＴＢＬ検索エラー 戻り値=" & CStr(Ret), New String() {G_WorkDb.Errors(0).Description})
                rs.Close()
                rs = Nothing
                Call Sub_Yokusi_Change(False)
                Exit Function

        End Select

        rs = Nothing

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '請求額がマイナスの場合にクレジットが選択されているかチェックする
    '担当者
    '河野
    'ﾊﾟﾗﾒｰﾀ     なし
    '戻り値     なし
    '履歴
    '           2001/11/13  新規作成
    '--------------------------------------
    Private Function ChkSeikyuCredit() As Short

        Dim PushBtn As Short 'メッセージ押下ボタン
        Dim Ret As Short '戻り値

        On Error Resume Next
        Err.Clear()

        '再計算後にチェックするのでNullはありえない
        If imnumArray2(0).Value < 0 And chkArray(1).Value = 1 Then
            Ret = ZZ00_com.com_showMessage("SY01E77", Me.hWnd, PushBtn)
            ChkSeikyuCredit = -1
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatSY01.SelectedTab = ssatSY01.TabPages(4)
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            chkArray(1).SetFocus()
            Exit Function
        End If

        Return 0

    End Function

    '--------------------------------------
    '概要
    'システムエラー用画面抑止処理
    '担当者
    '橋本
    'ﾊﾟﾗﾒｰﾀ     なし
    '戻り値     なし
    '履歴
    '           2001/11/13  新規作成
    '--------------------------------------
    Private Sub CntEnabled()

        Dim Cnt As Short

        On Error Resume Next
        Err.Clear()

        With Me
            .grdRprBsnD.Enabled = False
            .btnClear.Enabled = False
            .btnCstSelect.Enabled = False
            .btnDelGrd.Enabled = False
            '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_S /////
            .btnAllDelGrd.Enabled = False
            '/////修正 2002/11/05 橋本 Ver2.01 調整項目No302対応_E /////
            '/////追加 2014/10/22 中村 2014年度改善対応_S /////
            .btnAddRow.Enabled = False '一行追加ボタン
            '/////追加 2014/10/22 中村 2014年度改善対応_E /////
            .btnGdsSelect.Enabled = False
            .btnGenSelect.Enabled = False
            .btnGetEst.Enabled = False
            .btnNewRgs.Enabled = False
            '********<< 2002/03/19 NAGAI EDIT-START ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
            btnCalc(0).Enabled = False '----- 合計計算ボタン（上）
            btnCalc(1).Enabled = False '----- 合計計算ボタン（下）
            btnCalc(2).Enabled = False '----- 調整額計算ボタン
            '********<< 2002/03/19 NAGAI EDIT-E N D ３末対応（項番７１：合計計算・調整額計算ボタン対応） >>********
            For Cnt = 0 To 12
                If Cnt <> 8 Then
                    .btnArray(Cnt).Enabled = False
                End If
            Next

            .cboArrayD(0).Enabled = False
            .cboArrayD(0).FlatStyle = FlatStyle.Flat
            .cboArrayD(1).Enabled = False
            .cboArrayD(1).FlatStyle = FlatStyle.Flat
            .cboArrayD(2).Enabled = False
            .cboArrayD(2).FlatStyle = FlatStyle.Flat
            .cboArrayC(3).Enabled = False
            .cboArrayC(3).FlatStyle = FlatStyle.Flat
            .cboArrayC(4).Enabled = False
            .cboArrayC(4).FlatStyle = FlatStyle.Flat
            .cboArrayC(5).Enabled = False
            .cboArrayC(5).FlatStyle = FlatStyle.Flat
            .cboArrayC(6).Enabled = False
            .cboArrayC(6).FlatStyle = FlatStyle.Flat
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            .cboArrayC(12).Enabled = False
            .cboArrayC(12).FlatStyle = FlatStyle.Flat
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
            .cboArrayD(8).Enabled = False
            .cboArrayD(8).FlatStyle = FlatStyle.Flat
            .cboArrayC(9).Enabled = False
            .cboArrayC(9).FlatStyle = FlatStyle.Flat
            .cboArrayD(10).Enabled = False
            .cboArrayD(10).FlatStyle = FlatStyle.Flat
            .cboArrayD(11).Enabled = False
            .cboArrayD(11).FlatStyle = FlatStyle.Flat
            .cboArrayD(3).Enabled = False
            .cboArrayD(3).FlatStyle = FlatStyle.Flat

            For Cnt = 0 To 7
                .chkArray(Cnt).Enabled = False
                .chkArray(Cnt).Appearance = 0
            Next
            For Cnt = 0 To 6
                .imdatArray(Cnt).Enabled = False
                .imdatArray(Cnt).BorderStyle = imMask6.imAppearanceConst.imFlat
            Next
            For Cnt = 0 To 3
                .immskArray(Cnt).Enabled = False
                .immskArray(Cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next
            For Cnt = 0 To 2
                .imnumArray1(Cnt).Enabled = False
                .imnumArray1(Cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next
            '********<< 2002/03/19 NAGAI EDIT-START ３末対応（項番６２：計算式下段を追加） >>********
            For Cnt = 0 To 28
                .imnumArray2(Cnt).Enabled = False
                .imnumArray2(Cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next
            '********<< 2002/03/19 NAGAI EDIT-E N D ３末対応（項番６２：計算式下段を追加） >>********
            For Cnt = 0 To 7
                .imtxtArray(Cnt).Enabled = False
                ' TODO: .imtxtArray(Cnt).Appearance = imMask6.imAppearanceConst.imFlat
                .imtxtArray(Cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next

            .txtArray(0).Enabled = False
            .txtArray(0).Appearance = 0
            .txtArray(1).Enabled = False
            .txtArray(1).Appearance = 0
            .txtArray(2).Enabled = False
            .txtArray(2).Appearance = 0
            .txtArray(3).Enabled = False
            .txtArray(3).Appearance = 0
            .txtArray(4).Enabled = False
            .txtArray(4).Appearance = 0
            .txtArray(7).Enabled = False
            .txtArray(7).Appearance = 0
            .txtArray(8).Enabled = False
            .txtArray(8).Appearance = 0
            .txtArray(9).Enabled = False
            .txtArray(9).Appearance = 0
            .txtArray(10).Enabled = False
            .txtArray(10).Appearance = 0
            .txtArray(11).Enabled = False
            .txtArray(11).Appearance = 0

            For Cnt = 0 To 2
                .txtSyanai(Cnt).Enabled = False
                .txtSyanai(Cnt).Appearance = 0
            Next

            .impstPostNo.Enabled = False
            .impstPostNo.BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        End With

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '売上日と受付日、管理年月の相関チェック
    '   商談ステータスが売上になる場合の
    '   売上日と受付日、管理年月の相関チェックを行う
    '担当者
    '橋本
    'ﾊﾟﾗﾒｰﾀ
    '   nBsnCd          I   商談コード
    '   nUriageDate     I   入力の売上日
    '戻り値
    'チェックOK：SUCCESS  受付日チェックNG：1　管理年月チェックNG：2
    '履歴
    '           2001/11/15                  新規作成
    '--------------------------------------
    Private Function Chk_UriageUketsukeDate(ByRef nBsnCd As String, ByRef nUriageDate As Date) As Short

        Dim SqlCommand As String = "" 'ＳＱＬ文作成用
        Dim rs As New ADODB.Recordset 'レコードセット
        Dim nRtn As Short '関数戻り値
        Dim nUketsuke As Date 'ＤＢより取得した受付年月日

        On Error Resume Next
        Err.Clear()

        '売上日と管理年月のチェック
        If IsDate6(m_KanriNengetu) = True Then

            If Format6(nUriageDate, "YYYY/MM/DD") < Format6(m_KanriNengetu, "YYYY/MM/DD") Then
                Return 2
            End If

        End If

        '受付年月日を取得するＳＱＬ文の作成
        SqlCommand = "SELECT rpr_sbcdate FROM TTB_RPRSTD WHERE bsn_cd = '" & nBsnCd & "'"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, vbNullString, rs)

        '戻り値の判定
        Select Case nRtn
            Case 0
                If IsNull6(rs.Fields("rpr_sbcdate").Value) = True Then
                    rs.Close()
                    rs = Nothing
                    Chk_UriageUketsukeDate = 1
                Else
                    nUketsuke = rs.Fields("rpr_sbcdate").Value
                    rs.Close()
                    rs = Nothing
                End If
            Case Else
                If nRtn = 1 Then
                    rs.Close()
                    rs = Nothing
                End If
                Return 1
        End Select

        'u受付日と売上日の比較
        If CDate6(Format6(nUriageDate, "YYYY/MM/DD")) < CDate6(Format6(nUketsuke, "YYYY/MM/DD")) Then
            Return 1
        End If

        '戻り値設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '受付日とご商談日の相関チェック
    '   商談ステータスが受付になる場合の
    '   受付日とご商談日の相関チェックを行う
    '担当者
    '橋本
    'ﾊﾟﾗﾒｰﾀ
    '   nBsnCd          I   商談コード
    '   nUketsuke       I   入力の受付日
    '戻り値
    'チェックOK：SUCCESS  チェックNG：FAILURE
    '履歴
    '           2001/11/15                  新規作成
    '--------------------------------------
    Private Function Chk_UketsukeMitsumoriDate(ByRef nBsnCd As String, ByRef nUketsuke As Date) As Short

        Dim SqlCommand As String = "" 'ＳＱＬ文作成用
        Dim rs As New ADODB.Recordset 'レコードセット
        Dim nRtn As Short '関数戻り値
        Dim nMitsumori As Date 'ＤＢより取得した修理見積年月日

        On Error Resume Next
        Err.Clear()

        '修理見積年月日を取得するＳＱＬ文の作成
        SqlCommand = "SELECT rpr_estdate FROM TTB_RPRSTD WHERE bsn_cd = '" & nBsnCd & "'"

        'レコードセットのオープン
        nRtn = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, vbNullString, rs)

        '戻り値の判定
        Select Case nRtn
            Case 0
                If IsNull6(rs.Fields("rpr_estdate").Value) = True Then
                    rs.Close()
                    rs = Nothing
                    Chk_UketsukeMitsumoriDate = FAILURE
                Else
                    nMitsumori = rs.Fields("rpr_estdate").Value
                    rs.Close()
                    rs = Nothing
                End If
            Case Else
                If nRtn = 1 Then
                    rs.Close()
                    rs = Nothing
                End If
                Return FAILURE
        End Select

        '成約日と売上日の比較
        If CDate6(Format6(nUketsuke, "YYYY/MM/DD")) < CDate6(Format6(nMitsumori, "YYYY/MM/DD")) Then
            Return FAILURE
        End If

        '戻り値設定
        Return SUCCESS

    End Function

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
    '           2004/12/21                  修正 FUJISAKU VER4.00対応(項番a1:消費税個別総額表示)
    '--------------------------------------
    Private Sub CalcSmallSum(ByRef sTanka As String, ByRef sCount As String, ByRef sKousu As String, ByRef sKoutin As String, ByRef sSum As String)

        Dim Tanka As Decimal '単価
        Dim Count As Decimal '数量
        Dim Kousu As Decimal '工数
        Dim Koutin As Decimal '工賃

        On Error Resume Next
        Err.Clear()

        'チェック

        '単価、数量いずれか一方のみ入力の場合
        If sTanka = vbNullString And sCount <> vbNullString Or sTanka <> vbNullString And sCount = vbNullString Then
            sSum = vbNullString
            Exit Sub
        End If

        '全部NULLの場合
        If sTanka = vbNullString And sCount = vbNullString And sKousu = vbNullString And sKoutin = vbNullString Then
            sSum = vbNullString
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

        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_S /////
        '小計計算
        If sKoutin <> vbNullString Then
            sSum = CStr(Fix(Tanka * Count) + Koutin)
        Else

            '********<< 2004/12/21 FUJISAKU EDIT-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
            '工賃未入力時の工数からの自動計算は削除
            sSum = CStr(Fix(Tanka * Count))
            '********<< 2004/12/21 FUJISAKU EDIT-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********

        End If
        '/////修正 2002/11/05 橋本 Ver2.01 調整項目No115対応_E /////

    End Sub

    '--------------------------------------
    '概要
    '     更新後チェックボックスの内容にて
    '   画面上のデータをクリアする処理
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/12/04  新規作成
    '--------------------------------------
    Private Sub RefreshForm()

        If chkArray(0).Value = VBRUN.CheckBoxConstants.vbUnchecked Then '現金チェックボックスが未チェックの場合
            imnumArray2(15).Value = "" '現金額をクリア
        End If

        If chkArray(1).Value = VBRUN.CheckBoxConstants.vbUnchecked Then 'クレジットチェックボックスが未チェックの場合
            imnumArray2(16).Value = "" 'クレジット額をクリア
            ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = "EVENT_STOP"
            ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = "EVENT_STOP"
            ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = "EVENT_STOP"
            cboArrayD(10).SelectedIndex = -1 'クレジット会社をクリア
            cboArrayD(3).SelectedIndex = -1 '利用区分名をクリア
            cboArrayD(11).SelectedIndex = -1 '支払回数をクリア
            ' $TODO: (要)妥当性確認: cboArrayD(10).Tag = ""
            ' $TODO: (要)妥当性確認: cboArrayD(3).Tag = ""
            ' $TODO: (要)妥当性確認: cboArrayD(11).Tag = ""
            imnumArray2(18).Value = 0 '利息をクリア
            imnumArray2(19).Value = 0 '分割払い手数料をクリア
            imnumArray2(20).Value = 0 '初回支払額をクリア
            imnumArray2(21).Value = 0 '２回目以降支払額をクリア
            imnumArray2(22).Value = 0 '２回目以降支払い回数をクリア
            imnumArray2(23).Value = 0 'ボーナス月支払額をクリア
            imnumArray2(24).Value = 0 'ボーナス月支払回数をクリア
        End If

        If chkArray(2).Value = VBRUN.CheckBoxConstants.vbUnchecked Then 'その他チェックボックスが未チェックの場合
            imnumArray2(17).Value = "" 'その他額をクリア
            imtxtArray(2).Text = "" 'その他名称をクリア
        End If

    End Sub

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
    Private Function fnc_SyaryoInf_Check(ByRef chkFNoHead As String, ByRef chkFNoTail As String) As Short

        Dim SqlCommand As String = ""
        Dim rs As ADODB.Recordset
        Dim Ret As Short
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        fnc_SyaryoInf_Check = FAILURE

        '車両情報を取得するSQL文の発行
        SqlCommand = "SELECT * FROM TTB_GDSINF WHERE gds_frmhed = " & ZZ00_com.com_convSQL(chkFNoHead) & " AND gds_frmno = " & ZZ00_com.com_convSQL(chkFNoTail)

        'レコードセットのオープン
        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, SqlCommand, vbNullString, rs)

        '返り値の判定（対象レコードが無い場合は無条件でOK)
        Select Case Ret
            '対象レコード有り
            Case 0
                'お客様コードが一致しない場合はエラーメッセージを出す
                If m_CstCD <> NullChang(rs.Fields("cst_cd").Value) Then
                    Call ZZ00_com.com_showMessage("SY01E94", Me.hWnd, PushBtn)
                    rs.Close() 'レコードセットクローズ
                    rs = Nothing 'レコードセット解放
                    Me.Enabled = True '画面抑止解除
                    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                    ' MODIFIED esaki
                    ssatSY01.SelectedTab = ssatSY01.TabPages(1)
                    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    imtxtArray(0).Focus() 'フレームナンバーHEADにフォーカス設定
                    Exit Function
                End If
                'ロックエラー時
            Case 2
                Call ZZ00_com.com_showMessage("K000E12", Me.hWnd, PushBtn, "SY01", "fnc_SyaryoInf_Check")
                rs.Close() 'レコードセットクローズ
                rs = Nothing 'レコードセット解放
                Me.Enabled = True '画面抑止解除
                imtxtArray(0).Focus() 'フレームナンバーHEADにフォーカス設定
                Exit Function
                'その他エラー時
            Case 3
                Call ZZ00_com.com_showMessage("K000W02", Me.hWnd, PushBtn, CurID, "fnc_SyaryoInf_Check", CStr(G_SysDb.Errors(0).Number), CStr(G_SysDb.Errors(0).Description))
                rs = Nothing 'レコードセット解放
                Call Sub_Yokusi_Change(False) '自画面抑止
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
    Private Function GDSTBLProcess(ByRef UpdateTime As String) As Short

        Dim sSql As String = "" 'SQL文
        Dim Ret As Short '返り値
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        GDSTBLProcess = FAILURE

        sSql = "UPDATE TTB_GDSINF SET gds_motlmt=" '車検期限

        If imdatArray(4).Value Is Nothing Then
            sSql &= "NULL," '未入力ならNULL
        Else
            sSql = sSql & "#" & Format6(imdatArray(4).Value, "YYYY/MM/DD") & "#,"
        End If

        sSql = sSql & "gds_milarge=" & ZZ00_com.com_convSQL(imnumArray1(2).Text) & "," '走行距離

        sSql &= "gds_chkdate=" '次回点検

        If imdatArray(6).Value Is Nothing Then
            sSql &= "NULL," '未入力ならNULL
        Else
            sSql = sSql & "#" & Format6(imdatArray(6).Value, "YYYY/MM/DD") & "#,"
        End If

        sSql = sSql & "last_update=#" & Format6(UpdateTime, "YYYY/MM/DD HH:MM:SS") & "# " '最終更新日時
        sSql = sSql & "WHERE gds_frmhed=" & ZZ00_com.com_convSQL(imtxtArray(0).Text) & " AND "
        sSql = sSql & "gds_frmno=" & ZZ00_com.com_convSQL(imtxtArray(1).Text)

        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, sSql, vbNullString, Recordset)
        Select Case Ret
            Case 2
                Ret = ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn)
                Me.Enabled = True
                Recordset = Nothing '----- レコードセット開放
                Exit Function
            Case 1
            Case 3
                Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "GDSTBLProcess")
                Call Sub_Yokusi_Change(False)
                Recordset = Nothing '----- レコードセット開放
                Exit Function
        End Select

        Recordset = Nothing '----- レコードセット開放

        Return SUCCESS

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
    Private Function SELLMNGTBLProcess() As Short

        Dim sSql As String = "" 'SQL文
        Dim Ret As Short '返り値
        Dim PushBtn As Short

        On Error Resume Next
        Err.Clear()

        SELLMNGTBLProcess = FAILURE

        '売上管理TBLにデータがあるかどうか確認する
        sSql = "SELECT * FROM TTB_SELLMNG WHERE bus_code=" & ZZ00_com.com_convSQL(m_Bsncd) & ""

        Ret = ZZ00_com.com_makNewRecordset(G_SysDb, sSql, vbNullString, Recordset)

        Select Case Ret
            '該当データ有り
            Case 0

                'データの削除
                sSql = "DELETE FROM TTB_SELLMNG WHERE bus_code = " & ZZ00_com.com_convSQL(m_Bsncd) & ""
                Ret = ZZ00_com.com_makNewRecordset(G_SysDb, sSql, vbNullString, Recordset)
                'ロックエラー時
                If Ret = 2 Then
                    Ret = ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn)
                    Me.Enabled = True
                    Recordset = Nothing '----- レコードセット開放
                    Exit Function
                    'システムエラー時
                ElseIf Ret = 3 Then
                    Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "SELLMNGTBLProcess")
                    Call Sub_Yokusi_Change(False)
                    Recordset = Nothing '----- レコードセット開放
                    Exit Function
                End If

                '該当データ無し
            Case 1
                '新規にデータを追加する
                sSql = "INSERT INTO TTB_SELLMNG("
                sSql &= "bus_code," '取引番号
                sSql &= "cst_cd," 'お客様コード
                sSql &= "dept_all," '請求書番号
                sSql &= "dept_date)" '請求日
                sSql &= " VALUES("
                sSql = sSql & ZZ00_com.com_convSQL(m_Bsncd) & "," '取引番号
                sSql = sSql & ZZ00_com.com_convSQL(m_CstCD) & "," 'お客様コード
                sSql &= "NULL," '請求書番号
                sSql &= "NULL)" '請求日

                Ret = ZZ00_com.com_makNewRecordset(G_SysDb, sSql, vbNullString, Recordset)
                'ロックエラー時
                If Ret = 2 Then
                    Ret = ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn)
                    Me.Enabled = True
                    Recordset = Nothing '----- レコードセット開放
                    Exit Function
                    'システムエラー時
                ElseIf Ret = 3 Then
                    Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "SELLMNGTBLProcess")
                    Call Sub_Yokusi_Change(False)
                    Recordset = Nothing '----- レコードセット開放
                    Exit Function
                End If

                'ロックエラー時
            Case 2
                Ret = ZZ00_com.com_showMessage("K000E28", Me.hWnd, PushBtn)
                Me.Enabled = True
                Recordset = Nothing '----- レコードセット開放
                Exit Function

                'システムエラー時
            Case 3
                Ret = ZZ00_com.com_showMessage("K000W01", Me.hWnd, PushBtn, "SY01", "SELLMNGTBLProcess")
                Call Sub_Yokusi_Change(False)
                Recordset = Nothing '----- レコードセット開放
                Exit Function
        End Select

        Recordset = Nothing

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
        nRet = ZZ00_com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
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
        nRet = ZZ00_com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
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
        nRet = ZZ00_com.com_makNewRecordset(oDBConn, sSql, sSort, rsTmp)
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
    '   再計算判定用構造体に画面の数値項目をセット
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2002/02/21      新規作成
    '   2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
    '--------------------------------------
    Private Sub Sub_CalcNum_Kakunou()

        On Error Resume Next
        Err.Clear()

        '再計算判定数値項目保存構造体-----------------------------------------------
        With AfterCalcNum
            .Seikyugaku = Gfnc_Null_Chg(imnumArray2(0).Value) '請求額
            .Cyouseigaku = Gfnc_Null_Chg(imnumArray2(10).Value) '調整額
            .Genkin = Gfnc_Null_Chg(imnumArray2(15).Value) '現金
            .Kurejitto = Gfnc_Null_Chg(imnumArray2(16).Value) 'クレジット
            .Sonota = Gfnc_Null_Chg(imnumArray2(17).Value) 'その他
            .Riritu = Gfnc_Null_Chg(imnumArray2(18).Value) 'クレジット利率
            .Siharai = cboArrayD(11).Text '支払回数
            .Bornus = Gfnc_Null_Chg(imnumArray2(23).Value) 'ボーナス金額
            .Bkaisu = Gfnc_Null_Chg(imnumArray2(24).Value) 'ボーナス回数
            ' TODO: CELL TEST OK
            .GrdVal = ZZ00_com.GetGridCellRangeVB6VSFlex(grdRprBsnD, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) 'グリッドの値
            .ChkGenkin = Gfnc_Null_Chg(chkArray(0).Value) '現金(チェック)
            .ChkCrdt = Gfnc_Null_Chg(chkArray(1).Value) 'クレジット(チェック）
            .ChkOther = Gfnc_Null_Chg(chkArray(2).Value) 'その他(チェック)

            '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
            .Cyouseigaku_Zeinuki = Gfnc_Null_Chg(imnumArray2(35).Value) '調整額
            '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

        End With

    End Sub

    '--------------------------------------
    '概要
    '   再計算判定用構造体の数値項目をクリア
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   なし
    '履歴
    '   2002/02/21      新規作成
    '   2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
    '--------------------------------------
    Private Sub Sub_CalcNum_Clear()

        On Error Resume Next
        Err.Clear()

        '再計算判定数値項目保存構造体-----------------------------------------------
        With AfterCalcNum
            .Seikyugaku = 0 '請求額
            .Cyouseigaku = 0 '調整額
            .Genkin = 0 '現金
            .Kurejitto = 0 'クレジット
            .Sonota = 0 'その他
            .Riritu = 0.0# 'クレジット利率
            .Siharai = "" '支払回数
            .Bornus = 0 'ボーナス金額
            .Bkaisu = 0 'ボーナス回数
            .GrdVal = "" '明細の値
            .ChkGenkin = 0 '現金(チェック)
            .ChkCrdt = 0 'クレジット(チェック)
            .ChkOther = 0 'その他(チェック)

            '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
            .Cyouseigaku_Zeinuki = 0 '税抜調整額
            '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

        End With

    End Sub

    '--------------------------------------
    '概要
    '   再計算処理が行われているかどうかを判定
    '担当者
    '   三戸　佑介
    'ﾊﾟﾗﾒｰﾀ
    '
    '返り値
    '   再計算済:True   再計算未:False
    '履歴
    '   2002/02/21      新規作成
    '   2005/02/02      追加 FUJISAKU VER4.00 HIT4-0028対応
    '--------------------------------------
    Private Function fnc_CalcNum_Change() As Boolean

        On Error Resume Next
        Err.Clear()

        fnc_CalcNum_Change = False

        '比較-----------------------------------------------
        With AfterCalcNum
            If .Seikyugaku <> NumChang(ByVal6(imnumArray2(0).Value)) Then '請求額
                Exit Function
            End If

            If .Cyouseigaku <> NumChang(ByVal6(imnumArray2(10).Value)) Then '調整額
                Exit Function
            End If

            If .Genkin <> NumChang(ByVal6(imnumArray2(15).Value)) Then '現金
                Exit Function
            End If

            If .Kurejitto <> NumChang(ByVal6(imnumArray2(16).Value)) Then 'クレジット
                Exit Function
            End If

            If .Sonota <> NumChang(ByVal6(imnumArray2(17).Value)) Then 'その他
                Exit Function
            End If

            If .Riritu <> CDbl(NumChang(ByVal6(imnumArray2(18).Value))) Then 'クレジット利率
                Exit Function
            End If

            If .Siharai <> cboArrayD(11).Text Then '支払回数
                Exit Function
            End If

            If .Bornus <> NumChang(ByVal6(imnumArray2(23).Value)) Then 'ボーナス金額
                Exit Function
            End If

            If .Bkaisu <> CShort(NumChang(ByVal6(imnumArray2(24).Value))) Then 'ボーナス回数
                Exit Function
            End If

            ' TODO: CELL TEST OK
            If .GrdVal <> ZZ00_com.GetGridCellRangeVB6VSFlex(grdRprBsnD, grdRprBsnD.FixedRows, grdRprBsnD.FixedCols, grdRprBsnD.Rows - 1, grdRprBsnD.Cols - 1) Then
                Exit Function
            End If

            If .ChkGenkin <> chkArray(0).Value Then '現金(チェック)
                Exit Function
            End If

            If .ChkCrdt <> chkArray(1).Value Then 'クレジット(チェック)
                Exit Function
            End If

            If .ChkOther <> chkArray(2).Value Then 'その他(チェック)
                Exit Function
            End If

            '********<< 2005/02/02 FUJISAKU ADD-START （VER4.00 HIT4-0028対応） >>********
            If .Cyouseigaku_Zeinuki <> NumChang(ByVal6(imnumArray2(35).Value)) Then '調整額
                Exit Function
            End If
            '********<< 2005/02/02 FUJISAKU ADD-E N D （VER4.00 HIT4-0028対応） >>********

        End With

        Return True

    End Function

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
    Private Sub btnAllDelGrd_Click() Handles btnAllDelGrd.Click

        Dim Ret As Short '戻り値
        Dim Cnt As Short 'カウンタ
        Dim Cnt2 As Short 'カウンタ
        Dim PushBtn As Short '押下ボタン

        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        For Cnt = 1 To 120

            With grdRprBsnD
                If .TextMatrix(Cnt, cSEIBI_NAIYOU) <> vbNullString Or .TextMatrix(Cnt, cBUHIN_NO) <> vbNullString Or .TextMatrix(Cnt, cBUNRUI) <> vbNullString Or .TextMatrix(Cnt, cSAGYOU) <> vbNullString Or .TextMatrix(Cnt, cTANKA) <> vbNullString Or .TextMatrix(Cnt, cCOUNT) <> vbNullString Or .TextMatrix(Cnt, cKOUSU) <> vbNullString Or .TextMatrix(Cnt, cKOUTIN) <> vbNullString Or .Cell(VSFlex7.CellPropertySettings.flexcpChecked, Cnt, cKAZEI) <> VSFlex7.CellCheckedSettings.flexUnchecked Then

                    Ret = ZZ00_com.com_showMessage("SY01Q97", Me.hWnd, PushBtn)
                    If PushBtn = MsgBoxResult.Ok Then
                        'グリッドの固定行以外をクリアする
                        .Clear(VSFlex7.ClearWhereSettings.flexClearScrollable, VSFlex7.ClearWhatSettings.flexClearEverything)
                        '非課税チェックに初期値０を入れる
                        For Cnt2 = 1 To 120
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
    Private Sub setBuyCarMTCY()

        On Error Resume Next
        Err.Clear()

        txtMTCY.Text = Trim(cboArrayC(3).Text) & " / " & Trim(cboArrayC(4).Text) & " / " & Trim(cboArrayC(5).Text) & " / " & Trim(cboArrayC(6).Text)

    End Sub

    '**** << 2003/12/26 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
    '---------------------------------------------------------------------------------------------------
    '概要
    '   画面上のコンボボックスのリフレッシュを行なう
    'ﾊﾟﾗﾒｰﾀ
    '   ﾌｫｰﾑｵﾌﾞｼﾞｪｸﾄ
    '履歴
    '       新規作成    2004/01/14
    '---------------------------------------------------------------------------------------------------
    Private Sub Combo_Size(ByVal frmForm As VB6Form)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim cboCombo As Object = Nothing 'コンボオブジェクト
        Dim i As Short 'カウンター変数

        '-----xCOMBOのフォトサイズ再設定-----
        For Each cboCombo In frmForm.Controls6
            With cboCombo
                If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then
                    .Font.Size = 9
                    .CaptionFont = 9

                    For i = 0 To .ListCount - 1
                        .ItemFont(i) = .Font
                    Next

                End If
            End With
        Next

        '-----エラークリア-----
        Err.Clear()

    End Sub

    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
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
            .regkana = imtxtArray(6).Text '   登録番号（かな）
            .regno = imtxtArray(7).Text '   登録番号（番号）
            .bsn_date = Format6(imdatArray(0).Text, "yyyymmdd") '   成約日（受付日）（売上日）
            .f_head = imtxtArray(0).Text '   フレームナンバー(Fhead)
            .f_no = imtxtArray(1).Text '   フレームナンバー(Fno)
            .cal_term = vbNullString '   保険期間（製品商談のみ設定）
            .md_kbn = vbNullString '   MD区分（製品商談のみ設定）
            If IsDate6(Format6(imdatArray(4).Text, "yyyy/mm/dd")) Then '   車検期限
                .motlmt = Format6(imdatArray(4).Text, "yyyymmdd")
            Else
                .motlmt = vbNullString
            End If
            .zip_no_1 = VB.Left(impstPostNo.Value, 3) '   郵便番号1
            .zip_no_2 = Mid(impstPostNo.Value, 4) '   郵便番号2
            .add_1 = txtArray(1).Text '   住所1
            .add_2 = txtArray(2).Text '   住所2
            .add_3 = txtArray(3).Text '   住所3
            .cst_nm1 = m_CstFstNM '   お客様漢字1
            .cst_nm2 = m_CstLstNM '   お客様漢字2
            .cst_nmkn1 = m_CstFstKn '   お客様カナ1
            .cst_nmkn2 = m_CstLstKn '   お客様カナ2
            If immskArray(1).Text <> vbNullString Then '   電話番号
                .tel_no = immskArray(1).Text '------電話番号が入っている場合
            ElseIf immskArray(2).Text <> vbNullString Then
                .tel_no = immskArray(2).Text '------携帯番号だけが入っている場合
            Else
                .tel_no = vbNullString '------電話番号なし
            End If
            .car_cd = vbNullString '   自動車種別区分（製品商談のみ設定）
        End With

    End Sub

    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

    '--------------------------------------
    '概要
    '税込金額と税率より税抜き金額を算出する
    '担当者
    '藤咲
    'ﾊﾟﾗﾒｰﾀ
    '   curKingaku      ,I      ,税込金額
    '   strTax          ,I      ,税率(店舗マスタより取得した文字列)
    '   戻り値          ,O      ,税抜き金額
    '履歴
    '       新規作成    2004/12/22
    '--------------------------------------
    Private Function fnc_ZeinukiKingaku(ByVal curKingaku As Decimal, ByVal strTax As String) As Decimal

        Dim wkTax As Decimal
        Dim wkCalc As Decimal

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '税率チェック
        If strTax = "" Then '設定されていない場合は税込金額を税抜き金額として終了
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
    'frmSY01のタイトルを設定する
    '担当者
    'FUJISAKU
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   sAddTitle   , I ,   frmSY01のCaptionに追加する文字列
    '返り値
    '   なし
    '履歴
    '           2004/12/24  新規作成    VER4.00対応(調整項目2:パターン名表示)
    '--------------------------------------
    Public Sub setSY01Title(Optional ByVal sAddTitle As String = "")

        On Error Resume Next
        Err.Clear()

        '引数が無い場合は業務名のみを設定する
        If Trim(sAddTitle) = "" Then
            Me.Caption = FORM_DEF_TITLE
        Else
            Me.Caption = FORM_DEF_TITLE & "　～" & sAddTitle & "～"
        End If

    End Sub

    '--------------------------------------
    '概要
    '明細行の税抜き金額、消費税、小計を算出する。合計計算・調整額計算用。
    '担当者
    '藤咲
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       新規作成    2004/12/27
    '--------------------------------------
    Private Sub Sub_ReCalc_Grid()

        Dim curCalcSum As Decimal
        Dim curCalcRevrate As Decimal
        Dim nRowIdx As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        With grdRprBsnD
            For nRowIdx = .FixedRows To .Rows - 1
                '税込単価より税抜き単価を自動計算する
                If .TextMatrix(nRowIdx, cTANKA) <> vbNullString Then
                    '税区分
                    If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, nRowIdx, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                        '税抜き単価算出
                        .TextMatrix(nRowIdx, cTANKA_ZEINUKI) = fnc_ZeinukiKingaku(CDec(.TextMatrix(nRowIdx, cTANKA)), m_Tax)
                        '消費税額(単価)算出
                        .TextMatrix(nRowIdx, cTAX_TANKA) = .TextMatrix(nRowIdx, cTANKA) - .TextMatrix(nRowIdx, cTANKA_ZEINUKI)
                    Else '非課税
                        .TextMatrix(nRowIdx, cTANKA_ZEINUKI) = .TextMatrix(nRowIdx, cTANKA)
                        .TextMatrix(nRowIdx, cTAX_TANKA) = 0
                    End If
                Else
                    .TextMatrix(nRowIdx, cTANKA_ZEINUKI) = vbNullString
                    .TextMatrix(nRowIdx, cTAX_TANKA) = vbNullString
                End If

                '税込工賃より税抜き工賃を自動計算する
                If .TextMatrix(nRowIdx, cKOUTIN) <> vbNullString Then
                    '税区分
                    If .Cell(VSFlex7.CellPropertySettings.flexcpChecked, nRowIdx, cKAZEI) <> VSFlex7.CellCheckedSettings.flexChecked Then '課税
                        '税抜き工賃算出
                        .TextMatrix(nRowIdx, cKOUTIN_ZEINUKI) = fnc_ZeinukiKingaku(CDec(.TextMatrix(nRowIdx, cKOUTIN)), m_Tax)
                        '消費税額(工賃)算出
                        .TextMatrix(nRowIdx, cTAX_KOUTIN) = .TextMatrix(nRowIdx, cKOUTIN) - .TextMatrix(nRowIdx, cKOUTIN_ZEINUKI)
                    Else '非課税
                        .TextMatrix(nRowIdx, cKOUTIN_ZEINUKI) = .TextMatrix(nRowIdx, cKOUTIN)
                        .TextMatrix(nRowIdx, cTAX_KOUTIN) = 0
                    End If
                Else
                    .TextMatrix(nRowIdx, cKOUTIN_ZEINUKI) = vbNullString
                    .TextMatrix(nRowIdx, cTAX_KOUTIN) = vbNullString
                End If

                '小計計算
                Call grdrprbsnd_BeforeRowColChange(nRowIdx, cTANKA, 0, 0, False)
            Next
        End With

    End Sub

    '--------------------------------------
    '概要
    '調整額の入力値より、税込金額、税抜き金額、消費税額を算出する。パターン登録用。
    '担当者
    '藤咲
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       新規作成    2005/02/01
    '--------------------------------------
    Public Sub Sub_Calc_SY01Dsct()

        Dim Dsct As Decimal '調整額
        Dim Dsct_Zeinuki As Decimal '調整額(税抜)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '調整額(税抜)算出
        Dsct = NumChang(ByVal6(imnumArray2(10).Value))
        Dsct_Zeinuki = fnc_ZeinukiKingaku(Dsct, m_Tax)

        '消費税額(調整額) = 調整額(税込) - 調整額(税抜)
        m_curTaxRprDsct = Dsct - Dsct_Zeinuki

        imnumArray2(35).Value = Dsct_Zeinuki '調整額(税抜)
        imnumArray2(36).Value = Dsct '調整額(税込)

    End Sub

    Private Sub cboArrayD_003_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboArrayD_003.SelectedIndexChanged
        Call cboArrayD_Click(3)
    End Sub
    Private Sub cboArrayD_010_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboArrayD_010.SelectedIndexChanged
        Call cboArrayD_Click(10)
    End Sub
    Private Sub drp_011_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboArrayD_011.SelectedIndexChanged
        Call cboArrayD_Click(11)
    End Sub

    Private Sub imnumArray1_000_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumArray1_000.LostFocus
        If imnumArray1_000.Text = "" Then
            imnumArray1_000.Value = Nothing
        End If
    End Sub

    Private Sub imnumArray1_002_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumArray1_002.LostFocus
        If imnumArray1_002.Text = "" Then
            imnumArray1_002.Value = Nothing
        End If
    End Sub
    'modified yukuta start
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

        With grdRprBsnD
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
                    If .TextMatrix(120, cnt) <> "" Then
                        '空文字でない場合、フラグをfalseにする
                        noInput = False
                    End If
                    '「非課税」列(セルの内容がチェックボックス)の場合、値が0かどうかを判定する
                Else
                    If .ValueMatrix(120, cnt) <> 0 Then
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
                Call ZZ00_com.com_showMessage("K000E41", Me.hWnd, nPushBtn, 120) 'メッセージ表示
            End If
        End With
    End Sub

    'add nakamura end

    ' 2015/12/10 START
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

        Dim CurTax As Decimal = 1 + (m_Tax / 100)

        Select Case Param
            Case 0
                Return CDbl(NumChang(Fix(Tax * CurTax)))
            Case 1
                Dim change As Decimal = NumChang(Tax / CurTax)
                Return CDbl(NumChang(Int(Abs6(change) * -1) * (Math.Sign(change) * -1)))
        End Select

    End Function
    '2015/12/10 END
End Class
