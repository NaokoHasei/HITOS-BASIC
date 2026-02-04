' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

'##############################################################################
'                      ＨＩＴＯＳシステム
'
'##############################################################################

'####################
'製品商談データ部構造体
'2001/12/7
'####################
<VB6Object("hitossub.SEIHIN")> _
Public Structure SEIHIN

	'*タイトル
	Public TITLE_NAME As String 'タイトル
	Public TARGET_DATE As String '日付
	Public NEN As String '文字“年”
	Public TUKI As String '文字“月”
	Public HI As String '文字“日”
	'/////仕様変更 2005/03/15 江崎 Ver4.00 HMJ検証0315-01対応_S /////
	Public HEAD_SHOPNM As String '販売店名（ヘッダ用）
	Public HEAD_KOU As String '文字“（甲）”
	Public HEAD_OTU As String '文字“（乙）”
	Public HEAD_ONCHU As String '文字“御中”
	Public HEAD_IN As String '文字“印”
	Public HEAD_COMMENT As String '文字“ ※裏面(又は別紙)記載の契約条項に基づき、乙は甲に対し以下の通り注文いたします。”
	'/////仕様変更 2005/03/15 江崎 Ver4.00 HMJ検証0315-01対応_E /////
	
	'*お客様情報
	Public CSTNM As String 'お客様名
	Public BUSNO As String 'ご商談番号
	Public CSTADR As String 'おところ
	Public CSTCAMNM As String 'お勤め先
	Public ESTDAT_Y As String 'ご商談日(年）
	Public ESTDAT_M As String 'ご商談日(月）
	Public ESTDAT_D As String 'ご商談日(日）
	Public VALID_TERM As String '見積有効期限
	Public ESTVLDDAY_Y As String '見積有効期限(年）
	Public ESTVLDAT_M As String '見積有効期限(月）
	Public ESTVLDDAT_D As String '見積有効期限(日）
	Public CSTZIP As String '郵便番号
	Public CSTTEL1 As String '電話番号
	Public CSTTEL_HANDY1 As String '携帯電話番号
	Public CSTTEL2 As String '電話番号(勤務先
	
	'*車両情報：希望車
	Public PRO_GDSDIV As String '商品区分
	Public PRO_OLDNEWDIV As String '新中区分（新車）
	Public PRO_MAKER As String 'メーカー
	Public PRO_KISYU As String '機種
	Public PRO_TYPE As String 'タイプ
	Public PRO_COLOR As String 'カラー
	Public PRO_NENSIKI As String '年式
	Public HAIKIRYO As String '排気量
	Public PRO_RGTNO As String '登録番号
	Public PRO_NOUSYADAT_Y As String '納車予定日(年
	Public PRO_NOUSYADAT_M As String '納車予定日(月
	Public PRO_NOUSYADAT_D As String '納車予定日(日
	Public PRO_FRMNO As String 'フレームナンバー
	Public PRO_ENGNO As String 'エンジンナンバー
	Public PRO_MILAGE As String '走行距離
	Public PRO_MOTTERM_Y As String '車検期限(年
	Public PRO_MOTTERM_M As String '車検期限(月
	Public PRO_MOTTERM_D As String '車検期限(日
	Public PRO_G_NO As String 'G防犯登録No
	Public PRO_J_NO As String '自賠責証明書No
	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	Public PRO_REGPLANDAY_Y As String '登録予定日（年
	Public PRO_REGPLANDAY_M As String '登録予定日（月
	Public PRO_REGPLANDAY_D As String '登録予定日（日
	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'*車両情報：下取車
	Public TRADE As String '下取車有無：有り
	Public TRADE_GDSDIV As String '商品区分
	Public TRADE_MAKER As String 'メーカー
	Public TRADE_KISYU As String '機種
	Public TRADE_TYPE As String 'タイプ
	Public TRADE_COLOR As String 'カラー
	Public TRADE_NENSIKI As String '年式
	Public TRADE_HAIKIRYO As String '排気量
	Public TRADE_REGNUM As String '登録番号
	Public TRADE_FRMNUM As String 'フレームナンバー
	Public TRADE_ENGNO As String 'エンジンナンバー
	Public TRADE_MILAGE As String '走行距離
	Public TRADE_MOTTERM_Y As String '車検期限(年
	Public TRADE_MOTTERM_M As String '車検期限(月
	Public TRADE_MOTTERM_D As String '車検期限(日
	Public TRADE_REGDAT_Y As String '初年度登録(年
	Public TRADE_REGDAT_M As String '初年度登録(月
	
	'*金額項目
	Public SUM_ESTVAL As Decimal 'お支払合計額
	Public SUM_PROPRICE As Decimal '車両販売価格⑥
	Public SUM_REGCOST As Decimal '諸費用合計⑦
	Public SUM_DISCOUNT As Decimal '調整額⑧
	Public SUM_CONSUMTAX As Decimal '消費税等合計
	Public SUM_TRD_PRICE As Decimal '下取車価格⑪

    '*お支払金額明細
	Public PROPRICE1 As Decimal '車両本体価格①
	Public PROPRICE2 As Decimal '車両本体値引
	Public PROPRICE3 As Decimal '車両本体非課税対象額
	Public PROPRICE4 As Decimal '車両本体課税対象額
	Public PROPRICE5 As Decimal '付属品価格
	Public PROPRICE6 As Decimal '車両販売価格
	Public REGCOST As Decimal '諸費用合計
	Public SUM_DISCOUNT_MARK As String '調整額の値のプラス・マイナスを判定する
	Public DISICOUNT As Decimal '調整額
	Public CONSUMAX As Decimal '消費税等合計
	Public ESTVAL As Decimal '合計
	Public TRD_PRICE As Decimal '下取車価格
	Public DEPOSIT As Decimal '頭金(残金）
	Public SURPLUS As Decimal '残金
	Public TAXRATE As Decimal '消費税率
	
	'*諸費用明細(非課税)
	Public MEISAI_REGCOST_B1 As Decimal '重量税
	Public MEISAI_JIBAISEKI_KIKAN As String '自賠責保険期間
	Public MEISAI_REGCOST_B2 As Decimal '自賠責保険料
	Public MEISAI_REGCOST_B3 As Decimal '任意保険料
	Public MEISAI_KOUMOKU1 As String '自由設定項目1名称
	Public MEISAI_REGCOST_B4 As Decimal '自由設定項目1金額
	Public MEISAI_KOUMOKU2 As String '自由設定項目2名称
	Public MEISAI_REGCOST_B5 As Decimal '自由設定項目2金額
	Public MEISAI_REGCOST_B As Decimal '計
	
	'*諸費用明細(課税)
	Public MEISAI_REGCOST_A1 As Decimal '手続代行費用
	Public MEISAI_REGCOST_A2 As Decimal '下取車諸手続
	Public MEISAI_REGCOST_A3 As Decimal '納車費用
	Public MEISAI_REGCOST_A4 As Decimal 'G防犯登録
	Public MEISAI_KOUMOKU3 As String '自由設定項目1名称
	Public REG_MEISAI_REGCOST_A5 As Decimal '自由設定項目1金額
	Public MEISAI_KOUMOKU4 As String '自由設定項目2名称
	Public REG_MEISAI_REGCOST_A6 As Decimal '自由設定項目2金額
	Public REG_MEISAI_REGCOST_A7 As Decimal '計
    Public REG_MEISAI_REGCOST_A As Decimal '諸費用合計

    '*お支払方法
    '******< 2005/01/05 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	Public PAY_CASH_AMT As Decimal 'お支払金額（現金）有り
	Public PAY_SONOTA_AMT As Decimal 'お支払金額（その他）有り
	Public PAY_CREDIT_AMT As Decimal 'お支払金額（クレジット）有り
	'******< 2005/01/05 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
	Public PAY_CASH As String 'お支払方法（現金）有り
	Public PAY_CREDIT As String 'お支払方法（クレジット）有り
	Public PAY_SONOTA As String 'お支払方法（その他）有り
	Public PAY_SONOTA_METH As String 'お支払内容（その他）名称
	
	'*お支払プラン
	'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	Public CREDIT_PAYFIRST As Decimal '初回
	Public CREDIT_PAYBNS1 As Decimal 'ボーナス月金額
	Public CREDIT_PAYSECOND As Decimal '2回目以降金額
	Public CREDIT_FEE As Decimal '分割手数料
	'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
	Public CREDIT_NM As String 'クレジット会社名
	Public CREDIT_NUM As String '支払回数
	Public CREDIT_PAYSECOND_NUM As String '2回目以降回数
	Public CREDIT_PAYBNS_NUM1 As String 'ボーナス月回数
	Public CREDIT_INT As String '利率
	Public CREDIT_RIRITSU As String '利率区分
	
	'*口座情報
	Public KOUZAINF_BANK As String '銀行名
	Public KOUZAINF_SHITEN As String '支店名
	Public KOUZAINF_SYURUI As String '口座種類
	Public KOUZAINF_NO As String '口座番号
	Public KOUZAINF_MEIGI As String '口座名義
	
	'*メモ情報
	Public TENPO_MSG1 As String '商談メモ1
	Public TENPO_MSG2 As String '商談メモ2
	Public SHOPMEMO As String 'メモ
	
	'*店舗情報
	Public TENMEI As String 'ラベル：販売店名
	Public JYUSHO As String 'ラベル：住所
	Public DENWA As String 'ラベル：電話番号
	Public E_MAIL As String 'ラベル：Ｅ－ＭＡＩＬ
	Public URL As String 'ラベル：ＵＲＬ
	Public TANTOU As String 'ラベル：担当者名
	Public SHOPNM As String '情報　：販売店名
	Public POST As String '情報　：郵便番号（全体）
	Public SHOPADR As String '情報　：住所
	Public SHOPTEL As String '情報　：電話番号
	Public SHOPMAIL1 As String '情報　：Email1
	Public SHOPMAIL2 As String '情報　：Email2
	Public SHOPURL As String '情報　：URL
	Public SHOPCHARGE As String '情報　：担当者名
	Public MEISAI_ACCSP_AMT As Decimal '付属品計
	Public MEISAI_ACCSP_AMT_TAX As Decimal '課税品計
	Public MEISAI_ACCSP_AMT_NOTAX As Decimal '非課税品計
	'******< 2004/12/22 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	Public TRADE_REGDAT_D As String '下取車_初年度登録（日）
	Public PROPRICE1_TAX As Decimal '車両本体現金販売価格（税込）
	Public PROPRICE2_TAX As Decimal '車両本体値引（税込）
	Public PROPRICE4_TAX As Decimal '差引車両本体現金販売価格
	Public SUM_DISCOUNT_TAX As Decimal '調整額（税込）
	Public SIHARAI_GOKEI_TAX As Decimal 'お支払合計（税込）
	Public SIHARAI_GOKEI_NTAX As Decimal 'お支払合計（税抜）
	Public MEISAI_REGCOST_A1_TAX As Decimal '手続代行費用（税込）
	Public MEISAI_REGCOST_A2_TAX As Decimal '下取車代行（税込）
	Public MEISAI_REGCOST_A3_TAX As Decimal '納車費用（税込）
	Public MEISAI_REGCOST_A4_TAX As Decimal 'Ｇ防犯登録（税込）
	Public REG_MEISAI_REGCOST_A5_TAX As Decimal '諸費用_予備１（税込）
	Public REG_MEISAI_REGCOST_A6_TAX As Decimal '諸費用_予備２（税込）
	Public REG_MEISAI_REGCOST_A7_TAX As Decimal '課税　諸費用合計（税込）
	'******< 2004/12/22 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
	'******< 2009/01/27 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public FAX As String 'ラベル：FAX番号
	Public SHOPFAX As String '情報　：FAX番号
    '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
    '******< 2023/08/08 WATANABE-START (インボイス対応) >******
    Public REG_MEISAI_REGCOST As Decimal         '諸費用合計
    Public TAX_RATE As Decimal                   '消費税率
    Public TAX_TAISHO_AMT As Decimal             '課税対象合計
    Public TAX_AMT As Decimal                    '消費税額
    Public TAX_FREE_AMT As Decimal               '非課税対象合計
    Public TEKIKAKU_TITLE As String              '登録番号タイトル
    Public TEKIKAKU_CD As String                 '登録番号
    '******< 2023/08/08 WATANABE-END (インボイス対応) >******

	
End Structure

'###################
'製品商談明細部構造体
'###################
<VB6Object("hitossub.SEIHINMEISAI")> _
Public Structure SEIHINMEISAI

	Public MEISAI_ACCNM As String '品名
	Public MEISAI_ACC_AMT As String '金額
	Public MEISAI_ACC_NOTAX As String '非課税区分
	'******< 2004/12/22 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	'******< 2005/01/18 MOCHIZUKI-START (VER4.0 総額消費税対応) >******
	Public MEISAI_TUUBAN As String '項番
	'******< 2005/01/18 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
	Public MEISAI_BUHIN_NO As String '品番
	Public MEISAI_ACC_AMT_TAX As String '税込単価
	Public MEISAI_KAZU As String '数量
	Public MEISAI_KOTN As String '工賃
	Public MEISAI_SHOKEI As String '付属品明細＿小計
	'******< 2004/12/22 MOCHIZUKI-E N D (VER4.0 総額消費税対応) >******
	
End Structure

'================================修理商談　START===================================================
'修理商談データ部構造体
<VB6Object("hitossub.SYURI")> _
Public Structure SYURI

	Public TITLE_NAME As String '-----項目文言設定：タイトル
	Public TARGET_DATE As String '-----項目文言設定：日付
	Public VALID_TERM As String '-----項目文言設定：期限
	Public NEN As String '-----文字“年”
	Public TUKI As String '-----文字“月”
	Public HI As String '-----文字“日”
	Public ESTDAT_Y As String '-----商談年
	Public ESTDAT_M As String '-----商談月
	Public ESTDAT_D As String '-----商談日
	Public ESTVLDDAY_Y As String '-----期限年
	Public ESTVLDAT_M As String '-----期限月
	Public ESTVLDDAT_D As String '-----期限日
	Public CSTNM As String '-----お客様名（上様）
	Public BUSNO As String '-----商談番号
	Public CSTADR As String '-----住所
	Public CSTCAMNM As String '-----勤務先
	Public CSTZIP As String '-----郵便番号
	Public CSTTEL1 As String '-----電話番号
	Public CSTTEL_HANDY1 As String '-----携帯番号
	Public CSTTEL2 As String '-----勤務先番号
	Public PRO_MAKER As String '-----メーカー
	Public PRO_KISYU As String '-----機種
	Public PRO_TYPE As String '-----タイプ
	Public PRO_COLOR As String '-----カラー
	Public PRO_NENSIKI As String '-----年式
	Public HAIKIRYO As String '-----排気量
	Public RGTNO As String '-----登録番号
	Public F_NO As String '-----フレームナンバー
	Public RGTDAT_Y As String '-----初年度年
	Public RGTDAT_M As String '-----初年度月
	Public MILAGE As String '-----走行距離
	Public REPTYPE As String '-----修理区分
	Public REPCON As String '-----修理内容
	Public MOT_TERM_Y As String '-----車検期限年
	Public MOT_TERM_M As String '-----車検期限月
	Public MOT_TERM_D As String '-----車検期限日
	Public COMPDAT_Y As String '-----納車予定年
	Public COMPDAT_M As String '-----納車予定月
	Public COMPDAT_D As String '-----納車予定日
	Public NXTDAT_Y As String '-----次回点検年
	Public NXTDAT_M As String '-----次回点検月
	Public NXTDAT_D As String '-----次回点検日
	Public S_TAX_RATE As String '-----消費税率
	Public SEIKYU_AMT As String '-----請求金額
	Public KAZEI_AMT As String '-----課税対象合計
	Public HIUKAZEI_AMT As String '-----非課税対象合計
	Public S_TAX As String '-----消費税
	Public BUHIN As String '-----部品代
	Public YOUHIN As String '-----用品代
	Public YUSI As String '-----油脂代
	Public KOUTIN As String '-----工賃
	Public K_BUYOHIN_AMT As String '-----部用品合計（課税）
	Public K_TOROKU_AMT As String '-----登録諸費用（課税）
	Public DISCOUNT As String '-----調整額
	Public H_BUYOHIN_AMT As String '-----部用品合計（非課税）
	Public H_TOROKU_AMT As String '-----登録諸費用（非課税）
	Public PAY_CASH As String '-----現金区分
	Public PAY_CASH_AMT As String '-----現金金額
	Public PAY_CREDIT As String '-----クレジット区分
	Public PAY_CREDIT_AMT As String '-----クレジット金額
	Public PAY_SONOTA As String '-----その他区分
	Public PAY_SONOTA_AMT As String '-----その他金額
	Public PAY_SONOTA_METH As String '-----その他内容
	Public CREDIT_NM As String '-----クレジット会社名
	Public CREDIT_NUM As String '-----クレジット回数
	Public CREDIT_FEE As String '-----分割手数料
	Public CREDIT_PAYFIRST As String '-----初回
	Public CREDIT_PAYSECOND As String '-----２回目以降金額
	Public CREDIT_PAYSECOND_NUM As String '-----２回目以降回数
	Public CREDIT_PAYBNS1 As String '-----ボーナス金額
	Public CREDIT_PAYBNS_NUM1 As String '-----ボーナス回数
	Public CREDIT_INT As String '-----利息
	Public KOUZAINF_BANK As String '-----銀行
	Public KOUZAINF_SHITEN As String '-----支店
	Public KOUZAINF_SYURUI As String '-----種類
	Public KOUZAINF_NO As String '-----口座番号
	Public KOUZAINF_MEIGI As String '-----名義
	Public TENPO_MSG1 As String '-----店舗MSG1
	Public TENPO_MSG2 As String '-----店舗MSG2
	Public S_UMU As String '-----車検証預かり有り
	Public I_UMU As String '-----保険書預かり有り
	Public H_UMU As String '-----ヘルメット預かり無し
	Public A1_UMU As String '-----自由設定１預かり有り
	Public AZUKARI1 As String '-----自由設定１内容
	Public A2_UMU As String '-----自由設定２預かり有り
	Public AZUKARI2 As String '-----自由設定２内容
	Public MEMO As String '-----メモ
	Public TENMEI As String '-----ラベル：販売店名
	Public JYUSHO As String '-----ラベル：住所
	Public DENWA As String '-----ラベル：電話番号
	Public E_MAIL As String '-----ラベル：Ｅ－ＭＡＩＬ
	Public URL As String '-----ラベル：ＵＲＬ
	Public TANTOU As String '-----ラベル：担当者名
	Public SHOPNM As String '-----販売店情報：店名
	Public POST As String '-----販売店情報：郵便番号
	Public SHOPADR As String '-----販売店情報：住所
	Public SHOPTEL As String '-----販売店情報：電話番号
	Public SHOPMAIL1 As String '-----販売店情報：E-MAIL１
	Public SHOPMAIL2 As String '-----販売店情報：E-MAIL２
	Public SHOPURL As String '-----販売店情報；URL
	Public SHOPCHARGE As String '-----販売店情報：担当者名
	
	'********<< 2004/12/27 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	Public PRO_GDSDIV As String '-----商品区分
	Public E_NO As String '-----エンジンナンバー
	Public RGTDAT_D As String '-----初年度日
	Public SEIKYU_AMT_ZEIKOMI As String '-----請求金額(税込)
	Public BUHIN_ZEIKOMI As String '-----部品代(税込)
	Public YOUHIN_ZEIKOMI As String '-----用品代(税込)
	Public YUSI_ZEIKOMI As String '-----油脂代(税込)
	Public KOUTIN_ZEIKOMI As String '-----工賃(税込)
	Public K_TOROKU_AMT_ZEIKOMI As String '-----登録諸費用（課税）(税込)
	Public DISCOUNT_ZEIKOMI As String '-----調整額(税込)
	'********<< 2004/12/27 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
	'******< 2009/01/27 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public FAX As String '-----ラベル：FAX番号
	Public SHOPFAX As String '-----販売店情報：FAX番号
    '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
    '******< 2023/08/22 WATANABE-START (インボイス対応) >******
    Public TOROKU As Decimal                     '諸費用合計
    Public TEKIKAKU_TITLE As String              '登録番号タイトル
    Public TEKIKAKU_CD As String                 '登録番号
    '******< 2023/08/22 WATANABE-END (インボイス対応) >******
	
End Structure

'修理商談明細部構造体
<VB6Object("hitossub.SYURIMEISAI")> _
Public Structure SYURIMEISAI

	Public MEISAI_TUUBAN As String '-----通番
	Public MEISAI_NAIYO As String '-----整備内容
	Public MEISAI_BUHINNO As String '-----部品番号
	Public MEISAI_BUNRUI As String '----分類
	Public MEISAI_SAGYO As String '-----作業
	Public MEISAI_TANKA As String '-----単価
	Public MEISAI_SURYO As String '-----数量
	Public MEISAI_KOUTIN As String '-----工賃
	'**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
	Public MEISAI_SHOUKEI As String '-----小計
	'**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****
	Public MEISAI_TAXDIV As String '-----非課税
	
	'********<< 2004/12/27 FUJISAKU ADD-START （VER4.00 項番a1：消費税個別総額表示対応） >>********
	Public MEISAI_TANKA_ZEIKOMI As String '-----単価(税込)
	'********<< 2004/12/27 FUJISAKU ADD-E N D （VER4.00 項番a1：消費税個別総額表示対応） >>********
	
End Structure

'=================================修理商談　END====================================================

'================================クイック　START===================================================
'クイック商談データ部構造体
<VB6Object("hitossub.QUICK")> _
Public Structure QUICK

	Public CSTNM As String '-----お客様名
	Public BUSNO As String '-----商談番号
	Public CSTADR As String '-----住所
	Public CSTCAMNM As String '-----勤務先
	Public ESTDAT_Y As String '-----商談年
	Public ESTDAT_M As String '-----商談月
	Public ESTDAT_D As String '-----商談日
	Public CSTZIP As String '-----郵便番号
	Public CSTTEL1 As String '-----電話番号
	Public CSTTEL_HANDY1 As String '-----携帯番号
	Public CSTTEL2 As String '-----勤務先番号
	Public PRO_MAKER As String '-----メーカー
	Public PRO_KISYU As String '-----機種
	Public PRO_TYPE As String '-----タイプ
	Public PRO_COLOR As String '-----カラー
	Public PRO_NENSIKI As String '-----年式
	Public HAIKIRYO As String '-----排気量
	Public RGTNO As String '-----登録番号
	Public F_NO As String '-----フレームナンバー
	Public RGTDAT_Y As String '-----初年度年
	Public RGTDAT_M As String '-----初年度月
	Public MILAGE As String '-----走行距離
	Public REPTYPE As String '-----修理区分
	Public REPCON As String '-----修理内容
	Public MOT_TERM_Y As String '-----車検期限年
	Public MOT_TERM_M As String '-----車検期限月
	Public MOT_TERM_D As String '-----車検期限日
	Public NXTDAT_Y As String '-----次回点検年
	Public NXTDAT_M As String '-----次回点検月
	Public NXTDAT_D As String '-----次回点検日
	Public S_TAX_RATE As String '-----消費税率
	Public SEIKYU_AMT As Decimal '-----請求金額
	Public KAZEI_AMT As Decimal '-----課税対象合計
	Public HIUKAZEI_AMT As Decimal '-----非課税対象合計
	Public S_TAX As Decimal '-----消費税
	Public BUHIN As Decimal '-----部品代
	Public YOUHIN As Decimal '-----用品代
	Public YUSI As Decimal '-----油脂代
	Public KOUTIN As Decimal '-----工賃
	Public K_BUYOHIN_AMT As Decimal '-----部用品合計（課税）
	Public K_TOROKU_AMT As Decimal '-----登録諸費用（課税）
	Public DISCOUNT As Decimal '-----調整額
	Public H_BUYOHIN_AMT As Decimal '-----部用品合計（非課税）
	Public H_TOROKU_AMT As Decimal '-----登録諸費用（非課税）
	Public MEMO As String '-----メモ
	Public PAYMENT As Decimal '-----お支払額
	Public SHOPNM As String '-----販売店情報：店名
	Public POST As String '-----販売店情報：郵便番号
	Public SHOPADR As String '-----販売店情報：住所
	Public SHOPTEL As String '-----販売店情報：電話番号
	Public SHOPMAIL1 As String '-----販売店情報：E-MAIL１
	Public SHOPMAIL2 As String '-----販売店情報：E-MAIL２
	Public SHOPURL As String '-----販売店情報；URL
	Public SHOPCHARGE As String '-----販売店情報：担当者名
	Public TENMEI As String '-----販売店名
	Public JYUSHO As String '-----販売店住所
	Public DENWA As String '-----販売店電話番号
	Public E_MAIL As String '-----販売店E_MAIL
	Public URL As String '-----販売店ＵＲＬ
	Public TANTOU As String '-----販売店担当
	'********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	Public PRO_GDSDIV As String '-----商品区分
	Public E_NO As String '-----エンジンナンバー
	Public RGTDAT_D As String '-----初年度日
	Public SEIKYU_AMT_TAX As Decimal '-----請求金額(税込)
	Public BUHIN_TAX As Decimal '-----部品代(税込)
	Public YOUHIN_TAX As Decimal '-----用品代(税込)
	Public YUSI_TAX As Decimal '-----油脂代(税込)
	Public KOUTIN_TAX As Decimal '-----工賃(税込)
	Public K_TOROKU_AMT_TAX As Decimal '-----登録諸費用（課税）(税込)
	Public DISCOUNT_TAX As Decimal '-----調整額(税込)
	
	Public KOUZAINF_BANK As String '-----販売店情報：銀行
	Public KOUZAINF_SHITEN As String '-----販売店情報：支店
	Public KOUZAINF_SYURUI As String '-----販売店情報：種類
	Public KOUZAINF_NO As String '-----販売店情報：口座番号
	Public KOUZAINF_MEIGI As String '-----販売店情報：名義
	'********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	'******< 2009/01/27 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public FAX As String '-----ラベル：FAX番号
	Public SHOPFAX As String '-----販売店情報：FAX番号
    '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
    '******< 2023/08/22 WATANABE-START (インボイス対応) >******
    Public TOROKU_AMT_ZEINUKI As Decimal         '登録諸費用
    Public TAX_RATE As Decimal                   '消費税率
    Public TAX_TAISHO_AMT As Decimal             '課税対象合計
    Public TAX_AMT As Decimal                    '消費税額
    Public TAX_FREE_AMT As Decimal               '非課税対象合計
    Public TEKIKAKU_TITLE As String              '登録番号タイトル
    Public TEKIKAKU_CD As String                 '登録番号
    '******< 2023/08/22 WATANABE-END (インボイス対応) >******

End Structure

'クイック商談明細部構造体
<VB6Object("hitossub.QUICKMEISAI")> _
Public Structure QUICKMEISAI

	Public MEISAI_TUUBAN As String '-----通番
	Public MEISAI_NAIYO As String '-----整備内容
	Public MEISAI_BUHINNO As String '-----部品番号
	Public MEISAI_BUNRUI As String '-----分類
	Public MEISAI_SAGYO As String '-----作業
	Public MEISAI_TANKA As String '-----単価
	Public MEISAI_SURYO As String '-----数量
	Public MEISAI_KOUTIN As String '-----工賃
	'**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
	Public MEISAI_SHOUKEI As String '-----小計
	'**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****
	Public MEISAI_TAXDIV As String '-----非課税
	
	'********<< 2005/01/13 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	Public MEISAI_TANKA_TAX As String '-----単価(税込)
	'********<< 2005/01/13 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
	
End Structure

'=================================クイック　END====================================================

'================================実績管理　START===================================================

'実績管理業務 帳表見出し部分（粗利管理表） データ構造体
<VB6Object("hitossub.VR_KK00_REC1")> _
Public Structure VR_KK00_REC1

	Public store_cd_nm As String '販売店
	Public frto_date As String '集計期間
	Public gds_grpnm As String '商品区分
End Structure

'実績管理業務 帳表見出し部分（部品用品粗利管理表） データ構造体
<VB6Object("hitossub.VR_KK00_REC2")> _
Public Structure VR_KK00_REC2

	Public store_cd_nm As String '販売店
	Public YYYYMM As String '集計年月
End Structure

'実績管理業務 帳表見出し部分（売上入金集計表・担当者別売上実績表） データ構造体
<VB6Object("hitossub.VR_KK00_REC3")> _
Public Structure VR_KK00_REC3

	Public store_cd_nm As String '販売店
	Public frto_date As String '集計年月日
End Structure

'実績管理業務 帳表見出し部分（月次営業成績表） データ構造体
<VB6Object("hitossub.VR_KK00_REC4")> _
Public Structure VR_KK00_REC4

	Public store_cd_nm As String '販売店
	Public frto_yyyymm As String '集計年月
End Structure

'実績管理業務 帳表見出し部分（月次営業推移表） データ構造体
<VB6Object("hitossub.VR_KK00_REC5")> _
Public Structure VR_KK00_REC5

	Public store_cd_nm As String '販売店
	Public frto_yyyymm As String '集計年月
End Structure

'粗利管理表　データ構造体
<VB6Object("hitossub.VR_KK01_REC1")> _
Public Structure VR_KK01_REC1

	Public uriage_dat As String '売上月日
	Public cst_cd As String 'お客様コード
	Public TANTOU As String '担当者名
	Public cst_nm As String 'お客様名
	Public kojin_hojin As String '個人法人区分
	Public new_cd As String '新中区分
	Public j_ctgry As String '自店カテゴリ
	Public maker As String 'メーカー
	Public gds_model As String '機種
	Public gds_type As String 'タイプ名
	Public gds_clr As String 'カラー
	Public gds_year As String '年式
	Public frm_no As String 'フレームＮｏ
	Public main_price As Decimal '車両本体価格
	Public main_discnt As Decimal '本体値引
	Public tax_free As Decimal '車両非課税対象
	Public tax As Decimal '車両課税対象
	Public BUHIN As Decimal '付属品
	Public others1 As Decimal '登録諸費用Ａ
	Public others2 As Decimal '登録諸費用(B)      2001/12/11 改善項目
	Public adjust_price As Decimal '調整額
	Public total_buy As Decimal '売上合計
	Public tax1 As Decimal '消費税             2001/12/11 改善項目
	Public cst_price As Decimal '仕入価格
	Public part_revice As Decimal '仕切修正
	Public add_repair As Decimal '加修費
	Public goods_prime As Decimal '商品原価
	Public buhin_prime As Decimal '付属品原価
	Public goods_amt As Decimal '原価合計
	Public gamt As Decimal '粗利益
	'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_S /////
	Public lcharge As Decimal '工賃               2004/12/20 改善項目
	'/////追加 2004/12/20 田仲 Ver4.00 調整項目No10 対応_E /////
End Structure

'部品用品粗利管理表　データ構造体
<VB6Object("hitossub.VR_KK01_REC2")> _
Public Structure VR_KK01_REC2

	Public cst_cd As String 'お客様コード
	Public devision As String '個人法人区分
	Public buhin_uri As Decimal '部品売上
	Public youhin_uri As Decimal '用品売上
	Public oil_uri As Decimal '油脂売上
	Public koutin_uri As Decimal '工賃売上
	Public rgt_cost_A As Decimal '登録諸費用(A)      2001/12/11 改善項目
	Public adjust_price As Decimal '調整額
	Public total_buy As Decimal '売上合計
	Public cst_nm As String 'お客様名
	Public space1 As String '空白セル1
	Public buhin_ara As Decimal '部品粗利
	Public youhin_ara As Decimal '用品粗利
	Public oil_ara As Decimal '油脂粗利
	Public koutin_ara As Decimal '工賃粗利
	Public rgt_cost_B As Decimal '登録諸費用(B)      2001/12/11 改善項目
	Public tax As Decimal '消費税             2001/12/11 改善項目
	Public arari_price As Decimal '粗利額
	Public SELL_Date As Date '売上年月日         2002/11/11 V2.01
	Public tanto As String '担当者名           2002/11/11 V2.01
	Public rpr_type As String '修理区分           2002/11/11 V2.01
	Public rpr_used As String '修理内容           2002/11/11 V2.01
End Structure

'売上入金集計表 データ構造体
<VB6Object("hitossub.VR_KK02_REC1")> _
Public Structure VR_KK02_REC1

	Public typenm As String '商品区分
	Public slscnt As Integer '売上台数
	Public r_sell As Integer '集計日売上高
	Public r_selcst As Integer '集計日原価
	Public r_gamt As Integer '集計日粗利額
	Public gr_slscnt As Integer '累計台数
	Public gr_sell As Integer '累計売上高
	Public gr_selcst As Integer '累計原価
	Public gr_gamt As Integer '累計粗利額
End Structure

'売上入金集計表 データ構造体
<VB6Object("hitossub.VR_KK02_REC2")> _
Public Structure VR_KK02_REC2

	Public typenm As String '入金区分
	Public r_sell As Integer '当日入金額
	Public r_selcst As Integer '累計入金額
End Structure

'月次営業成績表　データ構造体（１ページ目）
<VB6Object("hitossub.VR_KK04_REC1")> _
Public Structure VR_KK04_REC1

	Public now_jisseki As Decimal '当月実績
	Public now_kousei As Decimal '当月構成比
	Public now_ritu As Decimal '当月粗利経費率
	Public now_zenhi As Decimal '当月前年比
	Public total_jisseki As Decimal '累計実績
	Public total_kousei As Decimal '累計構成比
	Public total_ritu As Decimal '累計粗利経費率
	Public total_dai As Decimal '累計台当り
	Public total_zenhi As Decimal '累計前年比
End Structure

'月次営業成績表　データ構造体（新車　２ページ目以降）
<VB6Object("hitossub.VR_KK04_REC2")> _
Public Structure VR_KK04_REC2

	Public j_ctgry As String 'カテゴリ名称
	Public now_jisseki As Decimal '当月実績
	Public now_kousei As Decimal '当月構成比
	Public now_zenhi As Decimal '当月前年比
	Public total_jisseki As Decimal '累計実績
	Public total_kousei As Decimal '累計構成比
	Public total_zenhi As Decimal '累計前年比
End Structure

'月次営業成績表　データ構造体（中古車　２ページ目以降）
<VB6Object("hitossub.VR_KK04_REC3")> _
Public Structure VR_KK04_REC3

	Public j_ctgry As String 'カテゴリ名称
	Public now_jisseki As Decimal '当月実績
	Public now_kousei As Decimal '当月構成比
	Public now_zenhi As Decimal '当月前年比
	Public total_jisseki As Decimal '累計実績
	Public total_kousei As Decimal '累計構成比
	Public total_zenhi As Decimal '累計前年比
End Structure

'月次営業成績表　データ構造体（販売台数合計　２ページ目以降）
<VB6Object("hitossub.VR_KK04_REC5")> _
Public Structure VR_KK04_REC5

	Public j_ctgry As String 'カテゴリ名称
	Public now_jisseki As Decimal '当月実績
	Public now_kousei As Decimal '当月構成比
	Public now_zenhi As Decimal '当月前年比
	Public total_jisseki As Decimal '累計実績
	Public total_kousei As Decimal '累計構成比
	Public total_zenhi As Decimal '累計前年比
End Structure

'月次営業推移表 データ構造体
<VB6Object("hitossub.VR_KK04_REC4")> _
Public Structure VR_KK04_REC4
	Implements ICloneable

	<System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValArray, SizeConst:=12, ArraySubType:=System.Runtime.InteropServices.UnmanagedType.Currency)> _
	Public jisseki() As Decimal '１２ヶ月の実績

#Region "Initialization"

	Public Sub New(ByVal dummyArg As Boolean)
		InitializeUDT()
	End Sub

	Public Sub InitializeUDT()
		' MODIFIED tada
		ReDim jisseki(11)
	End Sub

#End Region

#Region "Clone methods"

	Public Function Clone() As VR_KK04_REC4
		Const DeepCloning As Boolean = False
		Dim copy As VR_KK04_REC4 = Me
		copy.jisseki = CloneArray6(jisseki, DeepCloning)
		Return copy
	End Function

	Private Function Clone_() As Object Implements System.ICloneable.Clone
		Return Me.Clone()
	End Function

#End Region

End Structure

'担当者別売上実績表 データ構造体
<VB6Object("hitossub.VR_KK06_REC1")> _
Public Structure VR_KK06_REC1

	Public TANTOU As String '担当者名
	Public new_count As Integer '台数（新車）
	Public new_urikin As Decimal '売上金額（新車）
	Public new_arari As Decimal '粗利（新車）
	Public old_count As Integer '台数（中古車）
	Public old_urikin As Decimal '売上金額（中古車）
	Public old_arari As Decimal '粗利（中古車）
	Public etc_count As Integer '台数（その他）
	Public etc_urikin As Decimal '売上金額（その他）
	Public etc_arari As Decimal '粗利（その他）
	Public parts_oil As Decimal '部用品油脂（部用品・修理）
	Public parts_koutin As Decimal '工賃（部用品・修理）
	Public parts_uriage As Decimal '売上合計（部用品・修理）
	Public parts_arari As Decimal '粗利（部用品・修理）
	Public total_nebiki As Decimal '値引合計(2002/02/18 追加 日立INS 松本 実績管理 担当者別売上実績表に調整額を設ける)
	Public total_uriage As Decimal '売上合計
	Public total_arari As Decimal '粗利
	'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_S /////
	Public gds_expstx As Decimal '登録諸費用Ａ
	'/////追加 2004/12/21 田仲 Ver4.00 調整項目No20 対応_E /////
End Structure

'================================実績管理　END===================================================
'================================自賠責　START===================================================
'自賠責 データ構造体
<VB6Object("hitossub.str_JB_RPT")> _
Public Structure str_JB_RPT

	Public SBCDAT1 As String '   契約締結日（年）
	Public SBCDAT2 As String '   契約締結日（年）
	Public SBCDAT3 As String '   契約締結日（年）
	Public RGTNO As String '   登録番号
	Public frmno As String '   フレームナンバー
	Public INSTERM_START1 As String '   保険期間開始日（年）
	Public INSTERM_START2 As String '   保険期間開始日（月）
	Public INSTERM_START3 As String '   保険期間開始日（日）
	Public INSTERM_END1 As String '   保険期間開始日（年）
	Public INSTERM_END2 As String '   保険期間開始日（月）
	Public INSTERM_END3 As String '   保険期間開始日（日）
	Public INSTERM_MONTH As String '   保険期間
	Public CSTZIP As String '   郵便番号
	Public CSTADR1 As String '   住所1
	Public CSTADR2 As String '   住所2
	Public CSTADR3 As String '   住所3
	Public CSTNM As String '   お客様名
	Public NOTE As String '   メモ
	Public CARCLASS1 As String '   自動車種別
	Public USEBASE1 As String '   使用本拠地
	Public USEBASE2 As String '   使用本拠地離島の場合
	Public INSPREMIUM As String '   保険料
	Public TESURYO As String '   手数料
	Public SYOUMI As String '   正味保険料
	Public FINFAS As String '   指定金融機関名
	'///// 2002/11/08 江崎 Ver2.01 調整項目No208対応_S/////
	Public MOT_LMT1 As String '   車検満了日（年）
	Public MOT_LMT2 As String '   車検満了日（月）
	Public MOT_LMT3 As String '   車検満了日（日）
	Public CST_TEL As String '   電話番号
	'///// 2002/11/08 江崎 Ver2.01 調整項目No208対応_E/////
End Structure

'自賠責集計表 ヘッダ構造体
<VB6Object("hitossub.str_JB_HED")> _
Public Structure str_JB_HED

	Public INS_CO As String '   保険会社名
	Public TERM_FROM As String '   契約締結日（FROM）
	Public TERM_TO As String '   契約締結日（TO）
End Structure

'登録書類 データ構造体
<VB6Object("hitossub.str_TR_RPT")> _
Public Structure str_TR_RPT

	Public USEBASE As String '   使用本拠地
	Public CSTZIP As String '   郵便番号
	Public CSTADR As String '   住所ＡＬＬ
	Public CSTADR1 As String '   住所１
	Public CSTADR2 As String '   住所２
	Public CSTADR3 As String '   住所３
	Public CSTNM As String '   お客様名
	Public CSTKNM As String '   お客様カナ名
	Public CSTBIRTH_Y As String '   生年月日（年）
	Public CSTBIRTH_M As String '   生年月日（月）
	Public CSTBIRTH_D As String '   生年月日（日）
	Public CSTTEL1 As String '   電話番号
	Public CSTSETAI As String '   世帯主
	Public INSTERM_MONTH As String '   期間
	Public U_CSTZIP As String '   使用者郵便番号
	Public U_CSTADR As String '   使用者住所ＡＬＬ
	Public U_CSTADR1 As String '   使用者住所１
	Public U_CSTADR2 As String '   使用者住所２
	Public U_CSTADR3 As String '   使用者住所３
	Public U_CSTNM As String '   使用者名
	Public U_CSTKNM As String '   使用者カナ名
	Public U_CSTTEL1 As String '   使用者電話番号
	Public U_CSTSETAI As String '   使用者世帯主
	Public FORMNO As String '
	Public FORAUTHNO As String '
	Public HAIKI As String '   排気量
	Public JYURYO As String '   重量
	Public SOJYURYO As String '   総重量
	Public U_CSTBIRTH_Y As String '   使用者生年月日（年）
	Public U_CSTBIRTH_M As String '   使用者生年月日（月）
	Public U_CSTBIRTH_D As String '   使用者生年月日（日）
	Public FRAMENO As String '
	Public OKIBA As String '
	Public KOUMOKU1 As String '   その他項目１
	Public KOUMOKU2 As String '   その他項目２
	Public KOUMOKU3 As String '   その他項目３
	Public KOUMOKU4 As String '   その他項目４
	Public KOUMOKU5 As String '   その他項目５
	Public KOUMOKU6 As String '   その他項目６
	Public KOUMOKU7 As String '   その他項目７
	Public KOUMOKU8 As String '   その他項目８
	Public KOUMOKU9 As String '   その他項目９
	Public KOUMOKU10 As String '   その他項目１０
	Public TYPENO As String '   型式認定番号       '2002/03/07(二期開発追加)
End Structure

'================================自賠責　END==========================================================
'================================お客様　START===================================================
'お客様一覧見出し
<VB6Object("hitossub.str_KJ_HEAD")> _
Public Structure str_KJ_HEAD

	Public Dairiten_cd As String '代理店コード
	Public Dairiten_nm As String '代理店名
	Public ptn_nm As String 'パターン名
End Structure

'================================お客様　END==========================================================
'================================売掛管理管理　START===================================================
'売上・売掛金管理表データ部
<VB6Object("hitossub.TYPE_UK21_URIAGE")> _
Public Structure TYPE_UK21_URIAGE

	Public cst_cd As String 'お客様コード
	Public cst_nm As String 'お客様名
	Public bef_mon As Decimal '前月残高
	Public now_mon As Decimal '当月残高
	Public car_uriage As Decimal '車両売上
	Public god_uriage As Decimal '付属品・部品売上
	Public kou_uriage As Decimal '工賃
	Public toa_uriage As Decimal '登録諸費用Ａ
	Public tob_uroage As Decimal '登録諸費用Ｂ
	Public cho_uriage As Decimal '調整額
	Public tax_uriage As Decimal '消費税
	Public mny_nyukin As Decimal '現金
	Public cur_nyukin As Decimal 'クレジット
	Public etc_nyukin As Decimal 'その他
	Public shi_nyukin As Decimal '下取
	Public kai_nyukin As Decimal '回収値引
	Public uriage_kei As Decimal '売上合計
	Public nyukin_kei As Decimal '入金合計
End Structure

'売上・売掛金管理表ヘッダー部/フッター部
<VB6Object("hitossub.TYPE_UK21_HFURIAGE")> _
Public Structure TYPE_UK21_HFURIAGE

	Public HFcst_cd As String 'お客様コード
	Public HFcst_nm As String 'お客様名
	Public HFbef_mon As Decimal '前月残高
	Public HFnow_mon As Decimal '当月残高
	Public HFcar_uriage As Decimal '車両売上
	Public HFgod_uriage As Decimal '付属品・部品売上
	Public HFkou_uriage As Decimal '工賃
	Public HFtoa_uriage As Decimal '登録諸費用Ａ
	Public HFtob_uroage As Decimal '登録諸費用Ｂ
	Public HFcho_uriage As Decimal '調整額
	Public HFtax_uriage As Decimal '消費税
	Public HFmny_nyukin As Decimal '現金
	Public HFcur_nyukin As Decimal 'クレジット
	Public HFetc_nyukin As Decimal 'その他
	Public HFshi_nyukin As Decimal '下取
	Public HFkai_nyukin As Decimal '回収値引
	Public HFuriage_kei As Decimal '売上合計
	Public HFnyukin_kei As Decimal '入金合計
	Public HFstorenm As String '販売店
	Public HFyearmon As String '集計年月
	Public HFpage As Integer '総ページ
End Structure

'ご請求書・請求明細ヘッダー部
<VB6Object("hitossub.TYPE_UK12_SEIKYU")> _
Public Structure TYPE_UK12_SEIKYU

	Public demand_dat As String 'ご請求年月日
	Public SHOPNM As String '販売店名
	Public shopadr1 As String '住所１（販売店）
	Public shopadr2 As String '住所２（販売店）
	Public SHOPTEL As String '電話番号
	Public b_a_cnm As String '口座名（会社名）
	Public b_a_snm As String '口座名（支店名）
	Public KOUZAINF_SYURUI As String '口座名（種類）
	Public b_a_no As String '口座名（口座番号）
	Public KOUZAINF_MEIGI As String '口座名（名義）
	'******< 2009/01/27 持田-START (VER5.0 3.店舗情報入力項目追加) >******
	Public SHOPFAX As String 'FAX番号
    '******< 2009/01/27 持田-E N D (VER5.0 3.店舗情報入力項目追加) >******
    '/////修正 2023/08/10 河内 Ver5.00 新規帳票項目追加/////
    Public tekikaku_title As String '適格事業者登録番号タイトル
    Public tekikaku_cd As String '適格事業者登録番号
    Public csmtax As String '消費税率
End Structure

<System.Runtime.InteropServices.ProgID("hitossub.Report")> _ 
<VB6Object("hitossub.Report")> _
Public Class Report

	'================================売掛管理　END===================================================
	
	'##############################################################################
	'名称   クイック商談
	'返値   ：SUCCESS       正常
	'       ：FAILURE       異常
	'概要   ：修理商談により出力される帳票を出力する
	'履歴   ：２００１年１２月０７日    新規作成
	'##############################################################################
	Public Function BYQ_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef QuickHead As QUICK, ByRef QuickData() As QUICKMEISAI) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.gReport_Type = "BYQ"
		VbReport.ZZ00_Com = comobj
		VbReport.StrFilenm = StrFilenm
		VbReport.PosData = QuickHead
		VbReport.PosData2 = CloneArray6(QuickData)
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   お客様ＤＭ
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様ＤＭ
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function DMK_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef objRecordset As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.gReport_Type = "DMK"
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   車両ＤＭ
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様ＤＭ
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function DMS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef objRecordset As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.gReport_Type = "DMS"
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   お客様はがき
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：はがき封筒印刷
	'履歴   ：2002/04/09    新規作成
	'##############################################################################
	Public Function DHK_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef objRecordset As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.gReport_Type = "DHK"
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   車両はがき
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：はがき封筒印刷
	'履歴   ：2002/04/09    新規作成
	'##############################################################################
	Public Function DHS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef objRecordset As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.gReport_Type = "DHS"
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   自賠責保険証印刷
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function JBH_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gJBRPT As str_JB_RPT, Optional ByRef Print_Flg As Short = 0) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "JBH"
		VbReport.PosData = gJBRPT
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'正常を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   自賠責保険集計印刷
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function JBS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gJBHED As str_JB_HED, ByRef RS As ADODB.RecordSet) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "JBS"
		VbReport.PosData = gJBHED
		VbReport.StrFilenm = StrFilenm
		VbReport.RS_JB04 = RS
		VbReport.Show(1)
		
		'正常を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   画面オープン（お客様情報検索）
	'ﾊﾟﾗﾒｰﾀ ：i_frm          フォーム名
	'       ：o_Cst_Cd       お客様コード
	'       ：o_gds_frmhed   フレームナンバーHEAD
	'       ：o_gds_frmno　　フレームナンバー
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public Function KJ02_FormOpen(ByRef i_frm As String, ByRef o_Cst_Cd As String, ByRef o_gds_frmhed As String, ByRef o_gds_frmno As String) As Short

		Dim ClassOBJ As Object = Nothing 'クラスオブジェクト
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア

        '共通関数クラスオブジェクトの設定
        ' MODIFIED nagano START
        ' TODO: ClassOBJ = CreateObject6("HITOSCOM.common")
        asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ClassOBJ = asmCom.CreateInstance("hitoscom.Common")
        ' MODIFIED nagano END
        If Err.Number <> 0 Then 'クラスオブジェクトオープン失敗
            Return FAILURE '画面オープン失敗
        End If
		
		'パラメータをグローバル変数にセット
		gFrmID = i_frm
		'出力パラメータを初期化
		gOut_Cst_cd = "" '出力用お客様コード（ﾊﾟﾗﾒｰﾀ）
		gOut_Frm_hed = "" '出力用フレームナンバーHEAD（ﾊﾟﾗﾒｰﾀ）
		gOut_Frm_no = "" '出力用フレームナンバー（ﾊﾟﾗﾒｰﾀ）

		'画面を表示する
		frmKJ02.Show(1)
		If Err.Number <> 0 Then '画面オープン失敗
			'メッセージ表示
			Ret = ClassOBJ.com_showMessage("K000E26", 0, IntBtn, "お客様情報検索画面")
			KJ02_FormOpen = FAILURE '画面オープン失敗
		Else
			'出力パラメータを取得
			o_Cst_Cd = gOut_Cst_cd
			o_gds_frmhed = gOut_Frm_hed
			o_gds_frmno = gOut_Frm_no
			KJ02_FormOpen = SUCCESS '正常
		End If

		ClassOBJ = Nothing
		
		Err.Clear()
		
	End Function

	'##############################################################################
	'名称   お客様情報一覧印刷
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public Function KJ06_Report_Out(ByRef objRecordset As ADODB.RecordSet, ByRef objRecordset2 As ADODB.RecordSet, ByRef StrFilenm As String, ByRef PtnName As String, ByRef StrErrMSG As String, ByRef StrErrNo As String) As Short
		
		Dim VBReportFrm As VbReport
		On Error Resume Next
		Err.Clear()
		
		VBReportFrm.Show(1)
		
		VBReportFrm = Nothing
		
	End Function

	'##############################################################################
	'名称   お客様情報
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様ＤＭ
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KJK_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gKJHEAD As str_KJ_HEAD, ByRef objRecordset As ADODB.RecordSet, ByRef objRecordset2 As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.objRecordset2 = objRecordset2
		VbReport.gReport_Type = "KJK"
		VbReport.PosData = gKJHEAD
		VbReport.StrFilenm = StrFilenm
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   車両情報
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様ＤＭ
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KJS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gKJHEAD As str_KJ_HEAD, ByRef objRecordset As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.gReport_Type = "KJS"
		VbReport.PosData = gKJHEAD
		VbReport.StrFilenm = StrFilenm
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   粗利管理表印刷
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'パラメータ：ファイル名
	'          ：粗利管理表見出し部
	'          ：粗利管理表データ部
	'          ：CSVフラグ
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKA_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef ARARI_HEAD As VR_KK00_REC1, ByRef ARARI_DATA() As VR_KK01_REC1, ByRef Rs_ARARI As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKA"
		VbReport.PosData = ARARI_HEAD
		VbReport.PosData2 = CloneArray6(ARARI_DATA)
		VbReport.StrFilenm = StrFilenm
		VbReport.Rs_ARARI = Rs_ARARI
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)

		'正常を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   部品用品粗利管理表
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKB_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gKKB_HEAD As VR_KK00_REC2, ByRef gKKB_DATA() As VR_KK01_REC2, ByRef Csv_Flg As Short) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKB"
		VbReport.PosData = gKKB_HEAD
		VbReport.PosData2 = CloneArray6(gKKB_DATA)
		VbReport.StrFilenm = StrFilenm
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   月次営業成績表
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKM_Print(ByRef comobj As Object, ByRef gKKM_HEAD As VR_KK00_REC4, ByRef gKKM_DATA1() As VR_KK04_REC1, ByRef gKKM_DATA2() As VR_KK04_REC2, ByRef gKKM_DATA3() As VR_KK04_REC3, ByRef gKKM_DATA4 As VR_KK04_REC5) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKM"
		VbReport.PosData = gKKM_HEAD
		VbReport.PosData2 = CloneArray6(gKKM_DATA1)
		VbReport.PosData3 = CloneArray6(gKKM_DATA2)
		VbReport.PosData4 = CloneArray6(gKKM_DATA3)
		VbReport.PosData5 = gKKM_DATA4
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\月次営業成績表.xls"
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   月次営業成績推移表
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKS_Print(ByRef comobj As Object, ByRef gKKS_HEAD As VR_KK00_REC5, ByRef gKKS_DATA1() As VR_KK04_REC4) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKS"
		VbReport.PosData = gKKS_HEAD
		VbReport.PosData2 = CloneArray6(gKKS_DATA1)
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\月次営業成績推移表.xls"
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   担当者別売上実績表
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKT_Print(ByRef comobj As Object, ByRef gKKT_HEAD As VR_KK00_REC3, ByRef gKKT_DATA() As VR_KK06_REC1) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKT"
		VbReport.PosData = gKKT_HEAD
		VbReport.PosData2 = CloneArray6(gKKT_DATA)
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\担当者別売上実績表.xls"
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   売上入金集計表
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function KKU_Print(ByRef comobj As Object, ByRef gKKU_HEAD As VR_KK00_REC3, ByRef gKKU_DATA1() As VR_KK02_REC1, ByRef gKKU_DATA2() As VR_KK02_REC2) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "KKU"
		VbReport.PosData = gKKU_HEAD
		VbReport.PosData2 = CloneArray6(gKKU_DATA1)
		VbReport.PosData3 = CloneArray6(gKKU_DATA2)
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\売上入金集計表.xls"
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function
	
	'##############################################################################
	'名称       ：製品商談印刷
	'返値   ：SUCCESS       正常
	'       ：FAILURE       異常
	'パラメータ ：ファイル名
	'概要       ：製品商談書を印刷する
	'履歴       ：２００１年１２月０７日    新規作成
	'##############################################################################
	Public Function SHM_Print(ByVal objCommon As Object, ByVal StrFilenm As String, ByRef SHMData1 As SEIHIN, ByRef SHMData2() As SEIHINMEISAI) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "SHM"
		VbReport.StrFilenm = StrFilenm
		VbReport.PosData = SHMData1
		VbReport.PosData2 = CloneArray6(SHMData2)
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   修理商談
	'返値   ：SUCCESS       正常
	'       ：FAILURE       異常
	'概要   ：修理商談により出力される帳票を出力する
	'履歴   ：２００１年１２月０７日    新規作成
	'##############################################################################
	Public Function SYM_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef SyuriHead As SYURI, ByRef SyuriData() As SYURIMEISAI) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.gReport_Type = "SYM"
		VbReport.ZZ00_Com = comobj
		VbReport.StrFilenm = StrFilenm
		VbReport.PosData = SyuriHead
		VbReport.PosData2 = CloneArray6(SyuriData)
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   登録書類印刷
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function TRS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef gTRRPT As str_TR_RPT, Optional ByRef Print_Flg As Short = 0) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "TRS"
		VbReport.ZZ00_Com = comobj
		VbReport.PosData = gTRRPT
		VbReport.StrFilenm = StrFilenm
		VbReport.Show(1)
		
		'正常を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：預り金B管理表印刷
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：代理店
	'           ：集計年月日
	'           ：預り金B管理表データ部
	'概要       ：預り金B管理表を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKA_Print(ByVal objCommon As Object, ByVal Dairiten As String, ByVal SyukeiDate As String, ByVal AzukariData As ADODB.RecordSet) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKA"
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\預り金Ｂ管理表.xls"
		VbReport.Dairiten = Dairiten
		VbReport.SyukeiDate = SyukeiDate
		VbReport.Rs_UKADATA = AzukariData
		
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：請求書発行一覧
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：代理店
	'           ：期間（開始）
	'           ：期間（終了）
	'           ：請求書発行一覧
	'           ：前回請求額
	'           ：当月売上額
	'           ：当月入金額
	'           ：今回請求額
	'           ：前回金額
	'概要       ：請求書発行一覧を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKI_Print(ByVal objCommon As Object, ByVal Dairiten As String, ByVal FromDate As String, ByVal ToDate As String, ByVal SeikyuData As ADODB.RecordSet, ByVal ZenkaiMny As Decimal, ByVal Tougetsu1Mny As Decimal, ByVal Tougetsu2Mny As Decimal, ByVal KonkaiMny As Decimal, ByVal MaeukeMny As Decimal) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKI"
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\請求書発行一覧.xls"
		VbReport.Dairiten = Dairiten
		VbReport.FromDate = FromDate
		VbReport.ToDate = ToDate
		VbReport.Rs_UKIDATA = SeikyuData
		VbReport.ZenkaiMny = ZenkaiMny
		VbReport.Tougetsu1Mny = Tougetsu1Mny
		VbReport.Tougetsu2Mny = Tougetsu2Mny
		VbReport.KonkaiMny = KonkaiMny
		VbReport.MaeukeMny = MaeukeMny
		
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：前受金管理表印刷
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：代理店
	'           ：集計日
	'           ：前受金管理表データ部
	'           ：前受金額
	'           ：払出金額
	'           ：前受金残高
	'概要       ：前受金管理表を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKM_Print(ByVal objCommon As Object, ByVal Dairiten As String, ByVal SyukeiDate As String, ByVal MaeukeData As ADODB.RecordSet, ByVal MaeukeMny As Decimal, ByVal HaraidashiMny As Decimal, ByVal MaeukeZanMny As Decimal) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKM"
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\前受金管理表.xls"
		VbReport.Dairiten = Dairiten
		VbReport.SyukeiDate = SyukeiDate
		VbReport.Rs_UKMDATA = MaeukeData
		VbReport.MaeukeMny = MaeukeMny
		VbReport.HaraidashiMny = HaraidashiMny
		VbReport.MaeukeZanMny = MaeukeZanMny
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：入金一覧表印刷
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：代理店
	'           ：開始日
	'           ：終了日
	'           ：入金一覧
	'           ：入金合計
	'概要       ：入金一覧表を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKN_Print(ByVal objCommon As Object, ByVal Dairiten As String, ByVal FromDate As String, ByVal ToDate As String, ByVal NyukinData As ADODB.RecordSet, ByVal TotalData As ADODB.RecordSet) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKN"
		VbReport.StrFilenm = IIf(CShort(VB.Right(App6.Path, 1) = "\"), App6.Path, App6.Path & "\") & "Report\入金一覧表.xls"
		VbReport.Dairiten = Dairiten
		VbReport.FromDate = FromDate
		VbReport.ToDate = ToDate
		VbReport.Rs_UKNFOOT = TotalData
		VbReport.Rs_UKNDATA = NyukinData
		
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：ご請求書印刷
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：ファイル名
	'           ：ご請求書ヘッダ部
	'           ：ご請求書・請求明細データ部
	'           ：ご請求お買い上げ入金明細データ部
	'           ：ご請求明細書データ部
	'概要       ：ご請求書を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKS_Print(ByVal objCommon As Object, ByVal StrFilenm As String, ByVal SeikyuHead As ADODB.RecordSet, ByRef SeikyuHead2 As TYPE_UK12_SEIKYU, ByVal SeikyuData As ADODB.RecordSet, ByVal SeikyuSyosaiData As ADODB.RecordSet) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKS"
		VbReport.StrFilenm = StrFilenm
		VbReport.Rs_UKSHEAD = SeikyuHead
		VbReport.PosData = SeikyuHead2
		VbReport.Rs_UKSDATA = SeikyuData
		VbReport.Rs_UKSDATA2 = SeikyuSyosaiData
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称       ：売上・売掛金管理表印刷
	'返値       ：1:正常
	'           ：2:ファイルなし
	'           ：3:シートなし
	'           ：4:VBレポート操作失敗
	'           ：5:データ構成異常
	'           ：0:その他のエラー
	'パラメータ ：ファイル名
	'           ：売上・売掛金管理表ヘッダ部・フッタ部
	'           ：売上・売掛金管理表データ部
	'           ：CSVフラグ
	'概要       ：ご請求書を印刷する
	'履歴       ：２００１年１１月０１日    新規作成
	'##############################################################################
	Public Function UKU_Print(ByVal objCommon As Object, ByVal StrFilenm As String, ByRef UriageHead As TYPE_UK21_HFURIAGE, ByRef UriageData() As TYPE_UK21_URIAGE, ByVal Csv_Flg As Short) As Short
		
		On Error Resume Next
		Err.Clear()
		
		VbReport.ZZ00_Com = objCommon
		objCommon = Nothing
		
		VbReport.gReport_Type = "UKU"
		VbReport.StrFilenm = StrFilenm
		VbReport.PosData = UriageHead
		VbReport.PosData2 = CloneArray6(UriageData)
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   加修一覧
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function ZKA_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef Dairiten As String, ByRef Total_Date_STC As String, ByRef objRecordset As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "ZKA"
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.StrFilenm = StrFilenm
		VbReport.Dairiten = Dairiten
		VbReport.Total_Date_STC = Total_Date_STC
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   仕入一覧
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function ZKS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef Dairiten As String, ByRef Total_Date_STC As String, ByRef Gds_Cd As String, ByRef Used_Cd As String, ByRef objRecordset As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "ZKS"
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.StrFilenm = StrFilenm
		VbReport.Dairiten = Dairiten
		VbReport.Total_Date_STC = Total_Date_STC
		VbReport.Gds_Cd = Gds_Cd
		VbReport.Used_Cd = Used_Cd
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   在庫一覧
	'返値   ：SUCCESS         正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public Function ZKZ_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef Dairiten As String, ByRef Total_Date As Date, ByRef Gds_Cd As String, ByRef Used_Cd As String, ByRef objRecordset As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "ZKZ"
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.StrFilenm = StrFilenm
		VbReport.Dairiten = Dairiten
		VbReport.Total_Date = Total_Date
		VbReport.Gds_Cd = Gds_Cd
		VbReport.Used_Cd = Used_Cd
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function
	
	'##############################################################################
	'名称   入出庫一覧
	'返値   ：SUCCESS        正常
	'       ：FAILURE        異常
	'概要   ：お客様情報検索画面を起動する。
	'履歴   ：２００５年０１月１１日    新規作成
	'##############################################################################
	Public Function ZKN_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef Dairiten As String, ByRef SIIR_Date As String, ByRef SELL_Date As String, ByRef objRecordset As ADODB.RecordSet, ByRef Csv_Flg As Short) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "ZKN"
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.StrFilenm = StrFilenm
		VbReport.Dairiten = Dairiten
		VbReport.SIIR_Date = SIIR_Date
		VbReport.SELL_Date = SELL_Date
		VbReport.Csv_Flg = Csv_Flg
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   印刷ボタン押下識別フラグ
	'返値   ：
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public ReadOnly Property Print_Flg() As Short
		Get
			On Error Resume Next
			Err.Clear()
			
			Return gPrint_Flg
			
	 	End Get
	End Property

	'##############################################################################
	'名称   エラーフラグ
	'返値   ：
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public ReadOnly Property ErrNumber() As Short
		Get
			Return Err.Number
			
	 	End Get
	End Property

	'##############################################################################
	'名称   エラーフラグ
	'返値   ：
	'履歴   ：２００１年１０月１７日    新規作成
	'##############################################################################
	Public ReadOnly Property ErrDescription() As Short
		Get
			Return Err.Description
			
	 	End Get
	End Property

	'##############################################################################
	'名称   新商品情報取込エラーリスト
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：新商品情報取込エラーリストを出力する
	'履歴   ：２００１年１１月１１日    新規作成
	'##############################################################################
	Public Function GDF_Print(ByRef comobj As Object, ByRef Err_CNT As Short, ByRef Err_Line As Object, ByRef Err_Data As Object, ByRef Err_Msg As Object) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.ZZ00_Com = comobj
		VbReport.gReport_Type = "GDF"
		VbReport.StrFilenm = App6.Path & "\Report\新商品情報取込エラーリスト.xls"
		VbReport.PosData = Err_Line
		VbReport.PosData2 = Err_Data
		VbReport.PosData3 = Err_Msg
		VbReport.PosData4 = Err_CNT
		VbReport.Show(1)
		
		'正常を返す
		Return ErrCD
		
	End Function

	'##############################################################################
	'名称   商品情報一覧
	'返値   ：ErrCd     エラーコード
	'概要   ：商品情報一覧を出力する。
	'履歴   ：２００４年０１月２６日    新規作成
	'##############################################################################
	Public Function GDS_Print(ByRef comobj As Object, ByRef StrFilenm As String, ByRef Dairiten As String, ByRef objRecordset As ADODB.RecordSet) As Short
		On Error Resume Next
		Err.Clear()
		
		Dim VBReportFrm As VbReport = Nothing
		Dim Cnt As Short
		
		VbReport.gReport_Type = "GDS"
		VbReport.ZZ00_Com = comobj
		VbReport.objRecordset = objRecordset
		VbReport.StrFilenm = StrFilenm
		VbReport.Dairiten = Dairiten
		VbReport.Csv_Flg = 1
		VbReport.Show(1)
		
		'戻り値を返す
		Return ErrCD
		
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
