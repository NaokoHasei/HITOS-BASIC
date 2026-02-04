' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmTM29

	'--------------------------------------
	'概要
	'TM29 商品情報登録
	'商品情報の登録・修正・削除を行う
	'担当者
	'横山欽一
	'履歴
	'       新規作成    2001/09/12
	'--------------------------------------
	
	Private Const MDLNM As String = "TM29"
	
	Private Const SUCCESS As Short = 0
	'関数戻り値：成功
	Private Const FAILURE As Short = 1
	'関数戻り値：失敗
	Private Const CHECKERR As Short = 2
	'関数戻り値：チェックエラー
	
	Private Const GDSINFGDS_CODE As Short = 0
	'商品情報マスタ:項目名:商品コード
	Private Const GDSINFGDS_TYPECODE As Short = 15
	'商品情報マスタ:項目名:商品区分コード
	Private Const GDSINFGDS_TYPENAME As Short = 1
	'商品情報マスタ:項目名:商品名称
	Private Const GDSINFMAKER_CODE As Short = 16
	'商品情報マスタ:項目名:メーカーコード
	Private Const GDSINFMAKER_NAME As Short = 2
	'商品情報マスタ:項目名:メーカー名称
	Private Const GDSINFGDS_MODEL As Short = 5
	'商品情報マスタ:項目名:商品機種
	Private Const GDSINFGDS_TYPE As Short = 6
	'商品情報マスタ:項目名:商品タイプ
	Private Const GDSINFGDS_CLR As Short = 7
	'商品情報マスタ:項目名:商品カラー
	Private Const GDSINFGDS_YEAR As Short = 8
	'商品情報マスタ:項目名:年式
	Private Const GDSINFHM_MODEL As Short = 9
	'商品情報マスタ:項目名:社内機種
	Private Const GDSINFHM_TYPE As Short = 10
	'商品情報マスタ:項目名:社内タイプ
	Private Const GDSINFHM_HES As Short = 11
	'商品情報マスタ:項目名:HES名
	Private Const GDSINFGDS_FRMHED As Short = 17
	'商品情報マスタ:項目名:フレームナンバー
	Private Const GDSINFGDS_ENGHED As Short = 18
	'商品情報マスタ:項目名:エンジンナンバー
	Private Const GDSINFGDS_TED As Short = 12
	'商品情報マスタ:項目名:排気量
	Private Const GDSINFSTD_PRC As Short = 13
	'商品情報マスタ:項目名:標準小売価格
	Private Const GDSINFSTD_WSPRC As Short = 14
	'商品情報マスタ:項目名:基本小売価格
	Private Const GDSINFCAT_CTGCODE As Short = 19
	'商品情報マスタ:項目名:カタログカテゴリーコード
	Private Const GDSINFCAT_CTGNAME As Short = 3
	'商品情報マスタ:項目名:カタログカテゴリー名称
	Private Const GDSINFSTORE_CTGCODE As Short = 20
	'商品情報マスタ:項目名:自店カテゴリーコード
	Private Const GDSINFSTORE_CTGNAME As Short = 4
	'商品情報マスタ:項目名:自店カテゴリー名称
	Private Const GDSINFGDSRGT_TYPECODE As Short = 21
	'商品情報マスタ:項目名:登録区分コード
	Private Const GDSINFLAST_UPDATE As Short = 22
	'商品情報マスタ:項目名:最終更新日時
	
	Private Const LAST As Short = 0
	'グリッドMoveLast
	Private Const FIRST As Short = 1
	'グリッドMoveFirst
	
	Friend Enum enum_RetVal
		'関数戻り値
		enum_RetVal_OK = 0 '正常
		enum_RetVal_NG = -1 '異常
		enum_Retval_Chkerr = 1 'チェックエラー
		enum_RetVal_Lock = 2 'ロックエラー
	End Enum

	Friend Enum enum_Trans
		'トランザクション決定
		enum_Trans_ForceCommit = 0 '強制コミット
		enum_Trans_ForceRollback = 1 '強制ロールバック
	End Enum

	Private Const BTN_DEL As String = "btn_DelRec"
	Private Const BTN_REG As String = "btn_Regist"
	Private Const BTN_MAINMENU As String = "btn_BackMenu"
	Private Const BTN_SUBMENU As String = "btn_AplMenu"
	
	Private Rgt_type As String = "" '登録区分
	Private Cat_Ctg() As String 'カテゴリー
	Private Store_Ctg() As String '自社カテゴリー
	Private rstMtbgrdgdsinf As ADODB.RecordSet 'レコードセットオブジェクト（その他項目名(登録書類)マスタ）
	Private rstMtbgrdgdsinf2 As ADODB.RecordSet
	Private mDisplayItem(16) As Object '初期表示時画面情報
	
	Private mGdsCd As String = ""
	Private mGdsTypeCd As Integer
	Private mMakerCd As Integer
	Private mGdsModel As String = ""
	Private mGdsType As String = ""
	Private mGdsClr As String = ""
	Private mGdsYear As String = ""
	Private mHmModel As String = ""
	Private mHmType As String = ""
	Private mHmHes As String = ""
	Private mGdsFrmHed As String = ""
	Private mGdsEngHed As String = ""
	Private mGdsTed As Integer
	Private mStdPrc As Decimal
	Private mStdWsPrc As Decimal
	Private mCatCtgCd As String = ""
	Private mStoreCtgCd As String = ""
	Private mGdsRgtTypeCd As String = ""

    'MODIFID yamano
    'Private mCatCtgCdArray() As String
    'Private mStoreCtgCdArray() As String
    Private mCatCtgCdArray As Object
    Private mStoreCtgCdArray As Object

    ' 2016/11/18 START
    ''' <summary>grdGdsグリッドカラム番号</summary>
    Public Enum grdGdsCols As Long
        ''' <summary>商品コード</summary>
        gds_cd = 0
        '''<summary>商品区分名</summary>
        gds_grpnm = 1
        '''<summary>メーカー名</summary>
        maker_name = 2
        '''<summary>カタログカテゴリ</summary>
        cat_ctg_nm = 3
        '''<summary>自店カタログカテゴリ</summary>
        stor_ctg_nm = 4
        '''<summary>商品機種</summary>
        gds_model = 5
        '''<summary>表品タイプ</summary>
        gds_type = 6
        '''<summary>表品カラー</summary>
        gds_clr = 7
        '''<summary>年式</summary>
        gds_year = 8
        '''<summary>フレームナンバーHEAD</summary>
        gds_frmhed = 9
        '''<summary>排気量</summary>
        gds_ted = 10
        '''<summary>社内機種</summary>
        hm_model = 11
        '''<summary>社内タイプ</summary>
        hm_type = 12
        '''<summary>HES名</summary>
        hm_hes = 13
        '''<summary>標準小売価格</summary>
        std_prc = 14
        '''<summary>基本仕切価格</summary>
        std_wsprc = 15
        '''<summary>商品区分コード</summary>
        gds_typecd = 16
        '''<summary>メーカーコード</summary>
        maker_cd = 17
        '''<summary>エンジンナンバーHEAD</summary>
        gds_enghed = 18
        '''<summary>カタログカテゴリコード</summary>
        cat_ctgcd = 19
        '''<summary>自店カテゴリコード</summary>
        store_ctgcd = 20
        '''<summary>登録区分コード</summary>
        gdsrgt_typecd = 21
        '''<summary>最終更新日時</summary>
        last_update = 22
    End Enum
    ' 2016/11/18 END

    '--------------------------------------
    '概要
    'メニューボタンクリック処理
    '担当者
    '横山欽一
    'ﾊﾟﾗﾒｰﾀ
    'Index      ,I,クリックされたメニューボタンコントロール配列のIndex
    '履歴
    '       新規作成    2001/08/20
    '--------------------------------------
    Private Sub btn_AplMenu_Click(ByRef Index As Short)

        Dim nRet As Short
        Dim BtnRet As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '共通メニューボタン押下関数を呼び出す
        nRet = ZZ00_Com.com_MenuBtnClick(btn_AplMenu, "TM29", Index, NextScreenId)
        If nRet <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, RetErrBtn, "TM29", "btn_AplMenu_Click", CStr(Err.Number), Err.Description)
            Call set_ContEnable()
            Exit Sub
        End If

        '左右ボタン以外がクリックされた場合、フォームアンロード処理を呼び出す
        If Index > 1 Then
            Call get_ProcJpNm(NextScreenId)
            '画面をアンロードする
            Unload6(Me)
        Else '左右ボタンがクリックされた場合
            MenuOffset = ZZ00_Com.MenuBtnIndex
            If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
                btn_AplMenu(2).Enabled = True
                btn_AplMenu(3).Enabled = True
                btn_AplMenu(4).Enabled = True
                btn_AplMenu(5).Enabled = True
                btn_AplMenu(6).Enabled = True
                btn_AplMenu(7).Enabled = True
            End If
            If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
            If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
            If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
            If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
            If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
            If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False
        End If

    End Sub

    '--------------------------------------
    '概要
    '追加ボタンクリック処理
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub cmdAdd_Click() Handles cmdAdd.Click

        On Error Resume Next 'エラー保留
        Err.Clear()

        Dim lTmp As Integer
        Dim GetBtn As Short
        Dim ret As Short
        Dim ErrMsg As String = ""
        Dim ErrNo As Integer
        Dim MAXCD As Integer
        Dim StrSQL As String = ""

        Me.Enabled = False

        With frmTM30
            mGdsCd = ""
            mGdsTypeCd = 0
            mMakerCd = 0
            mGdsModel = ""
            mGdsType = ""
            mGdsClr = ""
            mGdsYear = ""
            mHmModel = ""
            mHmType = ""
            mHmHes = ""
            mGdsFrmHed = ""
            mGdsEngHed = ""
            mGdsTed = 0
            mStdPrc = 0
            mStdWsPrc = 0
            mCatCtgCd = ""
            mStoreCtgCd = ""
            mGdsRgtTypeCd = "0"

            Load6(frmTM30)

            ret = .SetGoodsInfo(mGdsCd, mGdsTypeCd, mMakerCd, mGdsModel, mGdsType, mGdsClr, mGdsYear, mHmModel, mHmType, mHmHes, mGdsFrmHed, mGdsEngHed, mGdsTed, mStdPrc, mStdWsPrc, mCatCtgCd, mStoreCtgCd, mGdsRgtTypeCd)
            If ret <> SUCCESS Then
                Me.Enabled = True
                Call set_ContEnable()
                Exit Sub
            End If

            .Show(VBRUN.FormShowConstants.vbModal)

            Select Case .Tag
                Case "Regist"

                Case Else
                    .Tag = "Unload"
                    Unload6(frmTM30)
                    Me.Enabled = True
                    Exit Sub
            End Select

            ret = .GetGoodsInfo(mGdsCd, mGdsTypeCd, mMakerCd, mGdsModel, mGdsType, mGdsClr, mGdsYear, mHmModel, mHmType, mHmHes, mGdsFrmHed, mGdsEngHed, mGdsTed, mStdPrc, mStdWsPrc, mCatCtgCd, mStoreCtgCd, mGdsRgtTypeCd)
            .Tag = "Unload"
            Unload6(frmTM30)
        End With

        '存在ﾁｪｯｸ
        ret = Rgt_Check(1, ErrNo, ErrMsg)
        If ret = CHECKERR Then
            Call ZZ00_Com.com_showMessage(ErrMsg, Me.hWnd, GetBtn, "TM29", "Rgt_Check", CStr(ErrNo), "cmdAdd_Click")
            Me.Enabled = True
            Exit Sub
        ElseIf ret = FAILURE Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "Rgt_Check", CStr(ErrNo), "cmdAdd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If

        ret = Select_GdsCDMax(MAXCD, ErrNo, ErrMsg) '商品コードのMAX値を取得
        If ret <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "Select_GdsCDMax", CStr(ErrNo), "cmdAdd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If
        MAXCD += 1 '最大品番+1

        '商品情報追加
        ret = Rgt_MTB_GDSINF(MAXCD, ErrNo, ErrMsg)
        If ret <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "UPDate_MTB_GDSINF", CStr(ErrNo), "cmdAdd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If

        rstMtbgrdgdsinf.MoveFirst()
        Do While rstMtbgrdgdsinf.EOF = False
            If rstMtbgrdgdsinf.Fields("gds_cd").Value = MAXCD Then
                Exit Do
            End If
            lTmp += 1
            rstMtbgrdgdsinf.MoveNext()
        Loop

        'グリッドデータ追加
        rstMtbgrdgdsinf2.Requery()
        Do While rstMtbgrdgdsinf2.EOF = False
            If rstMtbgrdgdsinf2.Fields("gds_cd").Value = MAXCD Then
                Exit Do
            End If
            lTmp += 1
            rstMtbgrdgdsinf2.MoveNext()
        Loop
        With rstMtbgrdgdsinf2
            ' 2016/11/18 START
            grdGdsinf.AddItem(.Fields("gds_cd").Value & ControlChars.Tab & _
                              .Fields("gds_grpnm").Value & ControlChars.Tab & _
                              .Fields("maker_name").Value & ControlChars.Tab & _
                              .Fields("MTB_CTG_CAT.ctg_nm").Value & ControlChars.Tab & _
                              .Fields("MTB_CTG_STORE.ctg_nm").Value & ControlChars.Tab & _
                              .Fields("gds_model").Value & ControlChars.Tab & _
                              .Fields("gds_type").Value & ControlChars.Tab & _
                              .Fields("gds_clr").Value & ControlChars.Tab & _
                              .Fields("gds_year").Value & ControlChars.Tab & _
                              .Fields("gds_frmhed").Value & ControlChars.Tab & _
                              .Fields("gds_ted").Value & ControlChars.Tab & _
                              .Fields("hm_model").Value & ControlChars.Tab & _
                              .Fields("hm_type").Value & ControlChars.Tab & _
                              .Fields("hm_hes").Value & ControlChars.Tab & _
                              .Fields("std_prc").Value & ControlChars.Tab & _
                              .Fields("std_wsprc").Value & ControlChars.Tab & _
                              .Fields("gds_typecd").Value & ControlChars.Tab & _
                              .Fields("maker_cd").Value & ControlChars.Tab & _
                              .Fields("gds_enghed").Value & ControlChars.Tab & _
                              .Fields("cat_ctgcd").Value & ControlChars.Tab & _
                              .Fields("store_ctgcd").Value & ControlChars.Tab & _
                              .Fields("gdsrgt_typecd").Value & ControlChars.Tab & _
                              .Fields("last_update").Value)
            ' 2016/11/18 END
            grdGdsinf.Row = grdGdsinf.Rows - 1
        End With

        cmdEdit.Enabled = True
        cmdDelete.Enabled = True
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
        cmdPrint.Enabled = True
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////

        Call ZZ00_Com.com_showMessage("K000I31", Me.hWnd, GetBtn, "商品情報")

        '///// 2002/02/13 追加-S /////
        lblCount(0).Caption = Format6(grdGdsinf.Rows - 1, "#,##0") & " 件"

        If (grdGdsinf.Rows - 1) > 0 Then
            cmdEdit.Enabled = True
            cmdDelete.Enabled = True
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
            cmdPrint.Enabled = True
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
        End If
        '///// 2002/02/13 追加-E /////

        Me.Enabled = True

    End Sub

    '--------------------------------------
    '概要
    'メニューへ戻るボタンクリック処理
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub cmdBacktoMenu_Click() Handles cmdBacktoMenu.Click

        On Error Resume Next
        Err.Clear()

        Dim ret As Short
        Dim BtnRet As Short

        '遷移先にメインメニュー画面をセットする
        NextScreenId = "KN01"

        Unload6(Me)

    End Sub

    '--------------------------------------
    '概要
    '削除ボタンクリック処理
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub cmdDelete_Click() Handles cmdDelete.Click

        On Error Resume Next 'エラー保留
        Err.Clear()

        Dim GetBtn As Short
        Dim ret As Short
        Dim ErrMsg As String = ""
        Dim ErrNo As Integer
        Dim MAXCD As Integer
        Dim StrSQL As String = ""

        Me.Enabled = False

        If grdGdsinf.Row < 1 Then
            Me.Enabled = True
            Exit Sub
        End If

        '2002/05/17 ↓削除 日立INS 松本 自動取込した商品情報データを削除する
        '2002/05/17 ↑削除 日立INS 松本 自動取込した商品情報データを削除する

        '確認メッセージを表示
        '2002/05/17 ↓変更 日立INS 松本 自動取込した商品情報データを削除する
        If grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDSRGT_TYPECODE) = "1" Then
            Call ZZ00_Com.com_showMessage("TM29Q26", Me.hWnd, GetBtn)
        Else
            Call ZZ00_Com.com_showMessage("TM29Q24", Me.hWnd, GetBtn)
        End If
        '2002/05/17 ↑変更 日立INS 松本 自動取込した商品情報データを削除する
        If GetBtn <> MsgBoxResult.Ok Then
            Me.Enabled = True
            Exit Sub
        End If

        '商品情報追加
        ret = DEL_MTB_GDSINF(ErrNo, ErrMsg)
        If ret <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "UPDate_MTB_GDSINF", CStr(ErrNo), "cmdupd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If

        'グリッド修正
        grdGdsinf.RemoveItem(grdGdsinf.Row)

        Call ZZ00_Com.com_showMessage("K000I32", Me.hWnd, GetBtn, "商品情報")

        '///// 2002/02/13 追加-S /////
        lblCount(0).Caption = Format6(grdGdsinf.Rows - 1, "#,##0") & " 件"

        If (grdGdsinf.Rows - 1) = 0 Then
            cmdEdit.Enabled = False
            cmdDelete.Enabled = False
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
            cmdPrint.Enabled = False
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
        End If
        '///// 2002/02/13 追加-E /////

        Me.Enabled = True

    End Sub

    '--------------------------------------
    '概要
    '修正ボタンクリック処理
    '担当者
    '横山欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/30
    '--------------------------------------
    Private Sub cmdEdit_Click() Handles cmdEdit.Click

        On Error Resume Next 'エラー保留
        Err.Clear()

        Dim GetBtn As Short
        Dim ret As Short
        Dim ErrMsg As String = ""
        Dim ErrNo As Integer
        Dim StrSQL As String = ""
        Dim lTmp As Integer

        Me.Enabled = False

        If grdGdsinf.Row < 1 Then
            Me.Enabled = True
            Exit Sub
        End If

        With frmTM30
            ' 2016/11/18 START
            'mGdsCd = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_CODE)
            'mGdsTypeCd = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_TYPECODE))
            'mMakerCd = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFMAKER_CODE))
            'mGdsModel = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_MODEL)
            'mGdsType = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_TYPE)
            'mGdsClr = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_CLR)
            'mGdsYear = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_YEAR)
            'mHmModel = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFHM_MODEL)
            'mHmType = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFHM_TYPE)
            'mHmHes = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFHM_HES)
            'mGdsFrmHed = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_FRMHED)
            'mGdsEngHed = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_ENGHED)
            'mGdsTed = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_TED))
            'mStdPrc = CDec(grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFSTD_PRC))
            'mStdWsPrc = CDec(grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFSTD_WSPRC))
            'mCatCtgCd = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFCAT_CTGCODE)
            'mStoreCtgCd = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFSTORE_CTGCODE)
            'mGdsRgtTypeCd = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDSRGT_TYPECODE)
            mGdsCd = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_cd)
            mGdsTypeCd = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_typecd))
            mMakerCd = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.maker_cd))
            mGdsModel = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_model)
            mGdsType = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_type)
            mGdsClr = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_clr)
            mGdsYear = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_year)
            mHmModel = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.hm_model)
            mHmType = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.hm_type)
            mHmHes = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.hm_hes)
            mGdsFrmHed = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_frmhed)
            mGdsEngHed = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_enghed)
            mGdsTed = CInt(grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gds_ted))
            mStdPrc = CDec(grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.std_prc))
            mStdWsPrc = CDec(grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.std_wsprc))
            mCatCtgCd = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.cat_ctgcd)
            mStoreCtgCd = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.store_ctgcd)
            mGdsRgtTypeCd = grdGdsinf.TextMatrix(grdGdsinf.Row, frmTM29.grdGdsCols.gdsrgt_typecd)
            ' 2016/11/18 END

            Load6(frmTM30)

            ret = .SetGoodsInfo(mGdsCd, mGdsTypeCd, mMakerCd, mGdsModel, mGdsType, mGdsClr, mGdsYear, mHmModel, mHmType, mHmHes, mGdsFrmHed, mGdsEngHed, mGdsTed, mStdPrc, mStdWsPrc, mCatCtgCd, mStoreCtgCd, mGdsRgtTypeCd)
            If ret <> SUCCESS Then
                Me.Enabled = True
                Call set_ContEnable()
                Exit Sub
            End If

            .Show(VBRUN.FormShowConstants.vbModal)

            Select Case .Tag
                Case "Regist"

                Case Else
                    .Tag = "Unload"
                    Unload6(frmTM30)
                    Me.Enabled = True
                    Exit Sub
            End Select

            ret = .GetGoodsInfo(mGdsCd, mGdsTypeCd, mMakerCd, mGdsModel, mGdsType, mGdsClr, mGdsYear, mHmModel, mHmType, mHmHes, mGdsFrmHed, mGdsEngHed, mGdsTed, mStdPrc, mStdWsPrc, mCatCtgCd, mStoreCtgCd, mGdsRgtTypeCd)
            .Tag = "Unload"
            Unload6(frmTM30)
        End With

        '存在ﾁｪｯｸ
        ret = Rgt_Check(0, ErrNo, ErrMsg)
        If ret = CHECKERR Then
            Call ZZ00_Com.com_showMessage(ErrMsg, Me.hWnd, GetBtn, "TM29", "Rgt_Check", CStr(ErrNo), "cmdupd_Click")
            Me.Enabled = True
            Exit Sub
        ElseIf ret = FAILURE Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "Rgt_Check", CStr(ErrNo), "cmdUpd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If

        '商品情報更新
        ret = UPDate_MTB_GDSINF(ErrNo, ErrMsg)
        If ret <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "UPDate_MTB_GDSINF", CStr(ErrNo), "cmdupd_Click")
            Call set_ContEnable()
            Me.Enabled = True
            Exit Sub
        End If

        'グリッドデータ追加
        rstMtbgrdgdsinf2.Requery()
        Do While rstMtbgrdgdsinf2.EOF = False
            If rstMtbgrdgdsinf2.Fields("gds_cd").Value = CInt(mGdsCd) Then
                Exit Do
            End If
            lTmp += 1
            rstMtbgrdgdsinf2.MoveNext()
        Loop
        With rstMtbgrdgdsinf2
            grdGdsinf.Row = grdGdsinf.FindRow(.Fields("gds_cd").Value, 0, GDSINFGDS_CODE)
            grdGdsinf.TextMatrix(grdGdsinf.Row, 0) = .Fields("gds_cd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 1) = .Fields("gds_grpnm").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 2) = .Fields("maker_name").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 3) = .Fields("MTB_CTG_CAT.ctg_nm").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 4) = .Fields("MTB_CTG_STORE.ctg_nm").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 5) = .Fields("gds_model").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 6) = .Fields("gds_type").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 7) = .Fields("gds_clr").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, 8) = .Fields("gds_year").Value
            ' 2016/11/18 START
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.gds_frmhed) = .Fields("gds_frmhed").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.gds_ted) = .Fields("gds_ted").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.hm_model) = .Fields("hm_model").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.hm_type) = .Fields("hm_type").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.hm_hes) = .Fields("hm_hes").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.std_prc) = .Fields("std_prc").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.std_wsprc) = .Fields("std_wsprc").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.gds_typecd) = .Fields("gds_typecd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.maker_cd) = .Fields("maker_cd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.gds_enghed) = .Fields("gds_enghed").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.cat_ctgcd) = .Fields("cat_ctgcd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.store_ctgcd) = .Fields("store_ctgcd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.gdsrgt_typecd) = .Fields("gdsrgt_typecd").Value
            grdGdsinf.TextMatrix(grdGdsinf.Row, grdGdsCols.last_update) = .Fields("last_update").Value
            ' 2016/11/18 START
        End With

        Call ZZ00_Com.com_showMessage("K000I31", Me.hWnd, GetBtn, "商品情報")

        Me.Enabled = True

    End Sub

    '--------------------------------------
    '概要
    'ハードコピーボタンクリック処理
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click

        On Error Resume Next 'エラー保留
        Err.Clear()

        '画面をキャプチャーし、印刷する
        Call ZZ00_Com.com_prtScreenImage() '画面をキャプチャーし、印刷する

    End Sub

    '--------------------------------------
    '概要
    '検索ボタンクリック時
    '担当者
    '横山欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub cmdSearch_Click() Handles cmdSearch.Click

        Dim GetBtn As Short

        On Error Resume Next 'エラー保留
        Err.Clear()

        Me.Enabled = False
        Screen6.MousePointer = VBRUN.MousePointerConstants.vbHourglass

        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No125対応_S /////
        '入力チェック処理関数をCallする
        If chkInput() = FAILURE Then
            Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.Enabled = True
            Exit Sub
        End If
        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No125対応_S /////

        'グリッド修正
        rstMtbgrdgdsinf.Close()
        rstMtbgrdgdsinf = Nothing
        Call OpenRecordset()
        'エラー処理
        If Err.Number <> 0 Then
            Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
            Me.Enabled = True
            Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", "cmdSearch_Click", Err.Number, Err.Description)
            Call set_ContEnable()
            Exit Sub
        End If
        '2002/06/11 ↓追加 日立INS 松本 HSY2-0007により
        If grdGdsinf.Rows = 1 Then
            Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, GetBtn)
        End If
        '2002/06/11 ↑追加 日立INS 松本 HSY2-0007により

        Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
        Me.Enabled = True
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    'フォーム読み込み時
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim RetVal As frmTM29.enum_RetVal '関数戻り値格納用
        Dim StrSQL As String = ""
        Dim ret As Short
        Dim GetBtn As Short
        Const FUNCNM As String = "Form_Load"

        On Error Resume Next 'エラー保留
        Err.Clear()

        '各業務のメニューボタンを初期化する
        Call ZZ00_Com.com_initMenuBtn(btn_AplMenu, "TM29", MenuOffset)

        'FlexGridの初期化を行う
        Call ZZ00_Com.com_initFlexGrid(grdGdsinf, 23, 1, 0, 1) '項目設定:商品情報

        '指定された番号の画像オブジェクトを返却する
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004) '○のイメージをセットする
        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAのロゴをセットする

        '各業務のSSCommandオブジェクトを初期化する
        Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーボタン
        Call ZZ00_Com.com_initSSCommand(cmdSearch, 2, "商品情報の検索を実行します。") '商品情報:検索ボタン
        Call ZZ00_Com.com_initSSCommand(cmdEdit, 12, "表示されているレコードを修正します。") '修正ボタン
        Call ZZ00_Com.com_initSSCommand(cmdAdd, 13, "新しいレコードを追加します。") '追加ボタン
        Call ZZ00_Com.com_initSSCommand(cmdDelete, 6, "選択されたレコードを削除します。") '削除ボタン
        Call ZZ00_Com.com_initSSCommand(cmdBacktoMenu, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
        Call ZZ00_Com.com_initSSCommand(cmdPrint, 500, "商品情報一覧を出力します。") '商品情報一覧印刷ボタン
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W02", Me.hWnd, GetBtn, MDLNM, FUNCNM, Err.Number, "画像初期化異常")
            Call set_ContEnable()
            NextScreenId = "KN01"
            Unload6(Me)
            Exit Sub
        End If

        Call InitGrid()

        'コンボボックス作成処理をCALL
        ret = SetComboData()
        If ret <> 0 Then
            NextScreenId = "KN01"
            Unload6(Me)
            Exit Sub
        End If

        Call OpenRecordset2()

        cmdEdit.Enabled = False
        cmdDelete.Enabled = False
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
        cmdPrint.Enabled = False
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////

        If ZZ00_Com.com_RegCheck(SysDb) = 1 Then
            btn_AplMenu(2).Enabled = True
            btn_AplMenu(3).Enabled = True
            btn_AplMenu(4).Enabled = True
            btn_AplMenu(5).Enabled = True
            btn_AplMenu(6).Enabled = True
            btn_AplMenu(7).Enabled = True
        End If
        If btn_AplMenu(2).Tag = MDLNM Then btn_AplMenu(2).Enabled = False
        If btn_AplMenu(3).Tag = MDLNM Then btn_AplMenu(3).Enabled = False
        If btn_AplMenu(4).Tag = MDLNM Then btn_AplMenu(4).Enabled = False
        If btn_AplMenu(5).Tag = MDLNM Then btn_AplMenu(5).Enabled = False
        If btn_AplMenu(6).Tag = MDLNM Then btn_AplMenu(6).Enabled = False
        If btn_AplMenu(7).Tag = MDLNM Then btn_AplMenu(7).Enabled = False

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    'フォーム破棄前処理
    '担当者
    '太田 知克
    'ﾊﾟﾗﾒｰﾀ
    'Cancel     ,O,フォーム破棄キャンセルフラグ
    'UnloadMode ,I,アンロードモード
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        Dim ret As Short
        Dim BtnRet As Short

        On Error Resume Next
        Err.Clear()

        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            '遷移先にメインメニュー画面をセットする
            NextScreenId = "KN01"
        End If

    End Sub

    '--------------------------------------
    '概要
    'フォーム破棄時
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'Cancel     ,O,フォーム破棄キャンセルフラグ
    '履歴
    '       新規作成    2001/08/23
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next 'エラー保留
        Err.Clear()

        rstMtbgrdgdsinf.Close()
        rstMtbgrdgdsinf = Nothing
        'EXCLUDED: Me = Nothing

    End Sub

    '--------------------------------------------------------------
    '概要       ：  商品情報削除
    '担当者     ：　　横山　欽一
    '製造担当者名
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '履歴       ：　 新規作成：2001/08/28
    '--------------------------------------------------------------
    Private Function DEL_MTB_GDSINF(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim StrSQL As String = "DELETE * FROM MTB_GDSINF "
        Dim GdsCd As String = grdGdsinf.TextMatrix(grdGdsinf.Row, GDSINFGDS_CODE)

        StrSQL = StrSQL & "Where gds_cd = " & CInt(GdsCd)

        SysDb.Execute((StrSQL)) 'ＳＱＬ実行

        '実行時エラー発生時
        If Err.Number <> 0 Then
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Return -1
        End If

    End Function

    '--------------------------------------
    '概要
    'グリッド書式設定
    '担当者
    '横山欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/29
    '--------------------------------------
    Private Function InitGrid() As Object

        On Error Resume Next 'エラー保留
        Err.Clear()

        With grdGdsinf
            '列見出し設定
            .TextMatrix(0, 0) = "コード"
            .TextMatrix(0, 1) = "商品区分"
            .TextMatrix(0, 2) = "メーカー"
            .TextMatrix(0, 3) = "カタログ"
            .TextMatrix(0, 4) = "自店カテゴリ"
            .TextMatrix(0, 5) = "機種"
            .TextMatrix(0, 6) = "タイプ"
            .TextMatrix(0, 7) = "カラー"
            .TextMatrix(0, 8) = "年式"
            ' 2016/11/18 START
            ' 2016/11/21 START
            .TextMatrix(0, grdGdsCols.gds_frmhed) = "HEAD"
            ' 2016/11/21 END
            .TextMatrix(0, grdGdsCols.gds_ted) = "排気量"
            .TextMatrix(0, grdGdsCols.hm_model) = "社内機種"
            .TextMatrix(0, grdGdsCols.hm_type) = "社内タイプ"
            .TextMatrix(0, grdGdsCols.hm_hes) = "HES名"
            .TextMatrix(0, grdGdsCols.std_prc) = "標準小売価格"
            .TextMatrix(0, grdGdsCols.std_wsprc) = "基本仕切価格"
            ' 2016/11/18 END

            '表示形式設定
            .Editable = VSFlex7.EditableSettings.flexEDNone
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
            ' 2016/11/21 START
            .ColWidth(0) = 620
            .ColWidth(1) = 620
            .ColWidth(2) = 620
            ' 2016/11/21 END
            .ColWidth(3) = 720
            .ColWidth(4) = 720
            .ColWidth(5) = 720
            .ColWidth(6) = 720
            .ColWidth(7) = 720
            ' 2016/11/21 START
            .ColWidth(8) = 620
            '2016/12/12 START
            .ColWidth(grdGdsCols.gds_frmhed) = 700
            .ColWidth(grdGdsCols.gds_ted) = 540
            '2016/12/12 END
            '2016/12/08 START
            .ColWidth(11) = 770
            '2016/12/08 END
            .ColWidth(12) = 720
            .ColWidth(13) = 720
            '2016/12/08 START
            .ColWidth(grdGdsCols.std_prc) = 770
            '2016/12/08 END
            ' 2016/11/18 START
            .ColWidth(grdGdsCols.std_wsprc) = 720
            ' 2016/11/18 END
            .ColHidden(16) = True
            .ColHidden(17) = True
            .ColHidden(18) = True
            .ColHidden(19) = True
            .ColHidden(20) = True
            .ColHidden(21) = True
            .ColHidden(22) = True

            .ColAlignment(0) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(3) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(5) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(6) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(7) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(8) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            .ColAlignment(9) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            ' 2016/12/08 START
            .ColAlignment(grdGdsCols.gds_ted) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            ' 2016/12/08 END
            '/////修正 2002/10/31 橋本 Ver2.01 調整項目No125対応_S /////
            '        .ColAlignment(11) = flexAlignRightCenter
            .ColAlignment(11) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            '/////修正 2002/10/31 橋本 Ver2.01 調整項目No125対応_E /////
            ' 2016/11/18 START
            .ColAlignment(grdGdsCols.hm_type) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            ' 2016/11/18 END
            ' 2016/12/08 START
            .ColAlignment(grdGdsCols.hm_hes) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            ' 2016/12/08 END
            .ColAlignment(14) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            ' 2016/11/18 START
            .ColAlignment(grdGdsCols.std_wsprc) = VSFlex7.AlignmentSettings.flexAlignRightCenter
            ' 2016/11/18 END
            .Cell(VSFlex7.CellPropertySettings.flexcpAlignment, 0, 0, 0, 22) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            .ColData(0) = Array6("5", False)
            .ColData(1) = Array6("10", False)
            .ColData(2) = Array6("20", False)
            .ColData(3) = Array6("32", False)
            .ColData(4) = Array6("32", False)
            .ColData(5) = Array6("30", False)
            .ColData(6) = Array6("30", False)
            .ColData(7) = Array6("30", False)
            .ColData(8) = Array6("8", False)
            ' 2016/11/18 START
            .ColData(grdGdsCols.gds_frmhed) = Array6("20", False)
            .ColData(grdGdsCols.gds_ted) = Array6("4", False)
            .ColData(grdGdsCols.hm_model) = Array6("7", False)
            .ColData(grdGdsCols.hm_type) = Array6("5", False)
            .ColData(grdGdsCols.hm_hes) = Array6("10", False)
            .ColData(grdGdsCols.std_prc) = Array6("8", False)
            .ColData(grdGdsCols.std_wsprc) = Array6("8", False)
            ' 2016/11/18 END

            .ColFormat(0) = "0####"
            ' 2016/11/18 START
            .ColFormat(grdGdsCols.std_prc) = "#,##0"
            .ColFormat(grdGdsCols.std_wsprc) = "#,##0"
            ' 2016/11/18 END
        End With

        Call MoveFirstCell(grdGdsinf)

    End Function

    '--------------------------------------
    '概要
    'グリッドデータ設定
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/24
    '--------------------------------------
    Private Function OpenRecordset() As frmTM29.enum_RetVal

        Dim RetVal As Short
        Dim GetBtn As Short
        Dim StrSQL As String = ""

        On Error Resume Next 'エラー保留
        Err.Clear()

        WaitForm.Label1(0).Caption = "商品情報を読み込んでいます"
        WaitForm.Show()
        DoEvents6()

        'レコードセットオープン
        ' 2016/11/18 START
        StrSQL = "SELECT MTB_GDSINF.gds_cd, MTB_GDSTYPE.gds_grpnm, MTB_MAKER.maker_name, MTB_CTG_CAT.ctg_nm, " & "MTB_CTG_STORE.ctg_nm, MTB_GDSINF.gds_model, MTB_GDSINF.gds_type, MTB_GDSINF.gds_clr, " & "MTB_GDSINF.gds_year, MTB_GDSINF.gds_frmhed, MTB_GDSINF.gds_ted, MTB_GDSINF.hm_model, MTB_GDSINF.hm_type, MTB_GDSINF.hm_hes, " & "MTB_GDSINF.std_prc, MTB_GDSINF.std_wsprc, MTB_GDSINF.gds_typecd, " & "MTB_GDSINF.maker_cd,  MTB_GDSINF.gds_enghed, MTB_GDSINF.cat_ctgcd, " & "MTB_GDSINF.store_ctgcd, MTB_GDSINF.gdsrgt_typecd, MTB_GDSINF.last_update " & "FROM (((MTB_GDSINF " & "LEFT JOIN MTB_MAKER ON MTB_GDSINF.maker_cd = MTB_MAKER.maker_cd) " & "LEFT JOIN MTB_GDSTYPE ON MTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd) " & "LEFT JOIN MTB_CTG AS MTB_CTG_CAT ON MTB_GDSINF.cat_ctgcd = MTB_CTG_CAT.ctg_cd) " & "LEFT JOIN MTB_CTG AS MTB_CTG_STORE ON MTB_GDSINF.store_ctgcd = MTB_CTG_STORE.ctg_cd " & "WHERE True AND "
        ' 2016/11/18 END

        ' MODIFIED esaki start
        If cboGdsTypeCd.SelectedIndex > 0 Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_typecd = " & cboGdsTypeCd.Tag(cboGdsTypeCd.SelectedIndex).ToString & " AND "
        End If
        If cboMakerCd.SelectedIndex > 0 Then
            StrSQL = StrSQL & "MTB_GDSINF.maker_cd = " & cboMakerCd.Tag(cboMakerCd.SelectedIndex).ToString & " AND "
        End If
        ' MODIFIED esaki end
        If cboGdsModel.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_model LIKE " & ZZ00_Com.com_convSQL(cboGdsModel.Text, True) & " AND "
        End If
        If cboGdsType.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_type LIKE " & ZZ00_Com.com_convSQL(cboGdsType.Text, True) & " AND "
        End If
        If cboGdsClr.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_clr LIKE " & ZZ00_Com.com_convSQL(cboGdsClr.Text, True) & " AND "
        End If
        If cboGdsYear.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_year LIKE " & ZZ00_Com.com_convSQL(cboGdsYear.Text, True) & " AND "
        End If
        If txtGdsTedFrom.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_ted >= " & txtGdsTedFrom.Value & " AND "
        End If
        If txtGdsTedTo.Text <> "" Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_ted <= " & txtGdsTedTo.Value & " AND "
        End If
        ' MODIFIED esaki start
        If cboCatCtgCd.SelectedIndex > 0 Then
            StrSQL = StrSQL & "MTB_GDSINF.cat_ctgcd = " & ZZ00_Com.com_convSQL(mCatCtgCdArray(cboCatCtgCd.SelectedIndex + 1)) & " AND "
        End If
        If cboStoreCtgCd.SelectedIndex > 0 Then
            StrSQL = StrSQL & "MTB_GDSINF.store_ctgcd = " & ZZ00_Com.com_convSQL(mStoreCtgCdArray(cboStoreCtgCd.SelectedIndex + 1)) & " AND "
        End If
        ' MODIFIED esaki end

        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No125対応_S /////
        '///// 社内機種・タイプで検索可能に
        '社内機種
        If imtxtSyanaiKisyu.Text <> vbNullString Then
            StrSQL = StrSQL & "MTB_GDSINF.hm_model LIKE " & ZZ00_Com.com_convSQL(imtxtSyanaiKisyu.Text, True) & " AND "
        End If
        '社内タイプ
        If imtxtSyanaiType.Text <> vbNullString Then
            StrSQL = StrSQL & "MTB_GDSINF.hm_type LIKE " & ZZ00_Com.com_convSQL(imtxtSyanaiType.Text, True) & " AND "
        End If
        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No125対応_E /////

        ' 2016/11/18 START
        If imtxtFrmHead.Text <> vbNullString Then
            StrSQL = StrSQL & "MTB_GDSINF.gds_frmhed LIKE " & ZZ00_Com.com_convSQL(imtxtFrmHead.Text, True) & " AND "
        End If
        ' 2016/11/18 END

        Select Case True
            Case optGdsRgtTypeCd(0).Value
                StrSQL &= "MTB_GDSINF.gdsrgt_typecd = '1' AND "
            Case optGdsRgtTypeCd(1).Value
                StrSQL &= "MTB_GDSINF.gdsrgt_typecd = '0' AND "
        End Select
        StrSQL = VB.Left(StrSQL, Len6(StrSQL) - 5)

        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "gds_cd", rstMtbgrdgdsinf)
        If RetVal > 1 Then
            Unload6(WaitForm)
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, , "TM29", "OpenRecordset", Err.Number, Err.Description)
            Call set_ContEnable()
            rstMtbgrdgdsinf = Nothing
            Exit Function
        End If

        'グリッド設定
        If rstMtbgrdgdsinf.RecordCount > 100 Then '100件以上データが存在する場合
            grdGdsinf.VirtualData = False '全てのデータを取得する
        End If
        'MODIFIED yamano
        'grdGdsinf.DataSource = rstMtbgrdgdsinf 'データソース設定
        'grdGdsinf.DataSource = Nothing
        ' 2014/01/29 Ver5.00 速度改善 Start
        If rstMtbgrdgdsinf.RecordCount = 0 Then
            cmdEdit.Enabled = False
            cmdDelete.Enabled = False
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
            cmdPrint.Enabled = False
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
        Else
            cmdEdit.Enabled = True
            cmdDelete.Enabled = True
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
            cmdPrint.Enabled = True
            '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////
        End If
        lblCount(0).Caption = Format6(rstMtbgrdgdsinf.RecordCount, "#,##0") & " 件"
        grdGdsinf.BeginUpdate()
        ZZ00_Com.SetGridManyData(grdGdsinf, rstMtbgrdgdsinf)
        grdGdsinf.EndUpdate()
        'ZZ00_Com.SetGridVB6VSFlex(grdGdsinf, rstMtbgrdgdsinf)	'データソース設定(ラッパー用)
        ' 2014/01/29 Ver5.00 速度改善 End

        Unload6(WaitForm)

        grdGdsinf.Redraw = VSFlex7.RedrawSettings.flexRDNone
        Call InitGrid()
        grdGdsinf.Redraw = VSFlex7.RedrawSettings.flexRDDirect

    End Function

    '--------------------------------------
    '概要
    'レコードセットオープン
    '担当者
    '横山　欽一
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/08/24
    '--------------------------------------
    Private Function OpenRecordset2() As frmTM29.enum_RetVal

        Dim RetVal As Short
        Dim GetBtn As Short
        Dim StrSQL As String = ""

        On Error Resume Next 'エラー保留
        Err.Clear()

        'レコードセットオープン
        StrSQL = "SELECT MTB_GDSINF.gds_cd, MTB_GDSTYPE.gds_grpnm, MTB_MAKER.maker_name, MTB_CTG_CAT.ctg_nm, " & "MTB_CTG_STORE.ctg_nm, MTB_GDSINF.gds_model, MTB_GDSINF.gds_type, MTB_GDSINF.gds_clr, " & "MTB_GDSINF.gds_year, MTB_GDSINF.hm_model, MTB_GDSINF.hm_type, MTB_GDSINF.hm_hes, " & "MTB_GDSINF.gds_ted, MTB_GDSINF.std_prc, MTB_GDSINF.std_wsprc, MTB_GDSINF.gds_typecd, " & "MTB_GDSINF.maker_cd, MTB_GDSINF.gds_frmhed, MTB_GDSINF.gds_enghed, MTB_GDSINF.cat_ctgcd, " & "MTB_GDSINF.store_ctgcd, MTB_GDSINF.gdsrgt_typecd, MTB_GDSINF.last_update " & "FROM (((MTB_GDSINF " & "LEFT JOIN MTB_MAKER ON MTB_GDSINF.maker_cd = MTB_MAKER.maker_cd) " & "LEFT JOIN MTB_GDSTYPE ON MTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd) " & "LEFT JOIN MTB_CTG AS MTB_CTG_CAT ON MTB_GDSINF.cat_ctgcd = MTB_CTG_CAT.ctg_cd) " & "LEFT JOIN MTB_CTG AS MTB_CTG_STORE ON MTB_GDSINF.store_ctgcd = MTB_CTG_STORE.ctg_cd"

        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "gds_cd", rstMtbgrdgdsinf2)
        If RetVal > 1 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, , "TM29", "OpenRecordset", Err.Number, Err.Description)
            Call set_ContEnable()
            rstMtbgrdgdsinf2 = Nothing
            Exit Function
        End If

    End Function

    '--------------------------------------------------------------
    '概要       ：　　存在チェック関数
    '担当者     ：　　横山　欽一
    '製造担当者名
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '履歴       ：　 新規作成：2001/08/30
    '--------------------------------------------------------------
    Private Function Rgt_Check(ByVal ChkNo As Short, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim StrSQL As String = "Select gds_cd from MTB_GDSINF Where gds_typecd = " & mGdsTypeCd & " and maker_cd = " & mMakerCd & " And gds_model = " & ZZ00_Com.com_convSQL(mGdsModel) & " And gds_type = " & ZZ00_Com.com_convSQL(mGdsType) & " AND gds_clr = " & ZZ00_Com.com_convSQL(mGdsClr) & " AND gds_year = " & ZZ00_Com.com_convSQL(mGdsYear)
        Dim RsCnt As Short
        Dim Rs As ADODB.Recordset
        Dim ret As Short

        If ChkNo = 0 Then
            StrSQL = StrSQL & " AND gds_cd <> " & CInt(mGdsCd)
        End If

        'レコードセットのオープン
        ret = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "", Rs)
        If ret > 1 Then '実行時エラー発生時
            Rgt_Check = FAILURE '異常を返す
            Rs.Close()
            Rs = Nothing
            Exit Function
        End If

        'レコードセットが1件以上存在する時
        If ret = 0 Then
            ErrMsg = "TM29E19"
            Rgt_Check = CHECKERR '異常を返す
            Rs.Close()
            Rs = Nothing
            Exit Function
        End If

        If Err.Number <> 0 Then '実行時エラー発生時
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Rgt_Check = FAILURE '異常を返す
        End If
        Rs.Close()
        Rs = Nothing

        Return SUCCESS

    End Function

    '--------------------------------------------------------------
    '概要       ：　　商品情報マスタTBL登録関数
    '担当者     ：　　横山　欽一
    '製造担当者名
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '履歴       ：　 新規作成：2001/08/30
    '--------------------------------------------------------------
    Private Function Rgt_MTB_GDSINF(ByVal MAXCD As Integer, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim StrSQL As String = "INSERT INTO MTB_GDSINF " & " (gds_cd,gds_typecd,maker_cd," & "gds_model,gds_type,gds_clr," & "gds_year,hm_model,hm_type," & "hm_hes,gds_frmhed,gds_enghed," & "gds_ted,std_prc,std_wsprc,cat_ctgcd,store_ctgcd,gdsrgt_typecd,last_update" & ") "
        Dim Strmodel As String = ZZ00_Com.com_convSQL(mGdsModel)
        Dim strType As String = ZZ00_Com.com_convSQL(mGdsType)
        Dim StrColor As String = ZZ00_Com.com_convSQL(mGdsClr)
        Dim StrYear As String = ZZ00_Com.com_convSQL(mGdsYear)
        Dim StrHm_model As String = ZZ00_Com.com_convSQL(mHmModel)
        Dim StrHm_type As String = ZZ00_Com.com_convSQL(mHmType)
        Dim StrHm_hes As String = ZZ00_Com.com_convSQL(mHmHes)
        Dim StrFrmhed As String = ZZ00_Com.com_convSQL(mGdsFrmHed)
        Dim StrEnghed As String = ZZ00_Com.com_convSQL(mGdsEngHed)

        '商品機種
        '商品タイプ
        '商品カラー
        '年式
        '社内機種
        '社内タイプ
        'HES名
        'フレームナンバー
        'エンジンナンバー

        'SQL文
        StrSQL = StrSQL & "VALUES(" & MAXCD & "," & mGdsTypeCd & "," & mMakerCd & ","
        StrSQL = StrSQL & Strmodel & "," & strType & "," & StrColor & ","
        StrSQL = StrSQL & StrYear & "," & StrHm_model & "," & StrHm_type & "," & StrHm_hes & ","
        StrSQL = StrSQL & StrFrmhed & "," & StrEnghed & "," & mGdsTed & ","
        StrSQL = StrSQL & mStdPrc & "," & mStdWsPrc & ","
        If mCatCtgCd <> "" Then
            StrSQL = StrSQL & "'" & Format6(mCatCtgCd, "0000") & "',"
        Else
            StrSQL = StrSQL & "NULL" & ","
        End If
        If mStoreCtgCd <> "" Then
            StrSQL = StrSQL & "'" & Format6(mStoreCtgCd, "0000") & "',"
        Else
            StrSQL = StrSQL & "NULL" & ","
        End If
        StrSQL = StrSQL & "'0',#" & Format6(Now, "YYYY/MM/DD hh:nn:ss") & "#)"

        SysDb.Execute((StrSQL)) 'ＳＱＬ実行
        '実行時エラー発生時
        If Err.Number <> 0 Then
            Rgt_MTB_GDSINF = -1
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Exit Function
        End If

    End Function

    '--------------------------------------------------------------
    '概要       ：　　商品コードMAX値取得関数
    '担当者     ：
    '製造担当者名　　　横山　欽一
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '履歴       ：　 新規作成：2001/08/19
    '--------------------------------------------------------------
    Private Function Select_GdsCDMax(ByRef MAXCD As Integer, ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim StrSQL As String = "Select Max(gds_cd) as MaxNo from MTB_GDSINF"
        Dim RsCnt As Short
        Dim Rs As ADODB.Recordset

        'レコードセットのオープン
        RsCnt = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "", Rs)
        If RsCnt < 2 Then
            Select_GdsCDMax = 0
        Else
            Select_GdsCDMax = -1
            Rs.Close()
            Rs = Nothing
            Exit Function
        End If

        If IsNull6(Rs.Fields("MaxNo").Value) Then
            MAXCD = 0
        Else
            MAXCD = Rs.Fields("MaxNo").Value 'お客様コードよりお客様情報
        End If

        'レコードセットをクローズ
        Rs.Close()
        Rs = Nothing

        '実行時エラー発生時
        If Err.Number = 0 Then
            Return 0
        Else
            Select_GdsCDMax = -1
            ErrNo = Err.Number
            ErrMsg = Err.Description
        End If

    End Function

    '--------------------------------------
    '概要
    'コントロール抑止処理
    'エラー発生時に各コントロールを抑止する
    '担当者
    '太田知克
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/09/14
    '--------------------------------------
    Private Sub set_ContEnable()

        On Error Resume Next
        Err.Clear()

        '商品情報グリッドの抑止
        grdGdsinf.Enabled = False

        'ボタンの抑止
        cmdSearch.Enabled = False
        cmdEdit.Enabled = False
        cmdAdd.Enabled = False
        cmdDelete.Enabled = False
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_S /////
        cmdPrint.Enabled = False
        '/////追加 2004/01/27 江崎 Ver3.00 調整項目NoC20 対応_E /////

    End Sub

    '--------------------------------------------------------------
    '概要       ：  商品情報更新
    '担当者     ：　　横山　欽一
    '製造担当者名
    'ﾊﾟﾗﾒｰﾀ     ：　　なし
    '引数名,I/O,引数型,コメント
    '戻り値     ：　　なし
    '履歴       ：　 新規作成：2001/08/28
    '--------------------------------------------------------------
    Private Function UPDate_MTB_GDSINF(ByRef ErrNo As Integer, ByRef ErrMsg As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim StrSQL As String = "Update MTB_GDSINF "
        Dim Strmodel As String = ZZ00_Com.com_convSQL(mGdsModel)
        Dim strType As String = ZZ00_Com.com_convSQL(mGdsType)
        Dim StrColor As String = ZZ00_Com.com_convSQL(mGdsClr)
        Dim StrYear As String = ZZ00_Com.com_convSQL(mGdsYear)
        Dim StrHm_model As String = ZZ00_Com.com_convSQL(mHmModel)
        Dim StrHm_type As String = ZZ00_Com.com_convSQL(mHmType)
        Dim StrHm_hes As String = ZZ00_Com.com_convSQL(mHmHes)
        Dim StrFrmhed As String = ZZ00_Com.com_convSQL(mGdsFrmHed)
        Dim StrEnghed As String = ZZ00_Com.com_convSQL(mGdsEngHed)

        '商品機種
        '商品タイプ
        '商品カラー
        '年式
        '社内機種
        '社内タイプ
        'HES名
        'フレームナンバー
        'エンジンナンバー

        StrSQL = StrSQL & " SET last_update= #" & Format6(Now, "YYYY/MM/DD hh:nn:ss") & "#,"
        StrSQL = StrSQL & " gds_typecd = " & mGdsTypeCd & "," '商品区分
        StrSQL = StrSQL & " maker_cd = " & mMakerCd & "," 'メーカー
        StrSQL = StrSQL & " gds_model = " & Strmodel & "," '機種
        StrSQL = StrSQL & " gds_type = " & strType & "," 'タイプ
        StrSQL = StrSQL & " gds_clr = " & StrColor & "," 'カラー
        StrSQL = StrSQL & " gds_year = " & StrYear & "," '年度
        StrSQL = StrSQL & " hm_model = " & StrHm_model & "," '社内機種
        StrSQL = StrSQL & " hm_type = " & StrHm_type & "," '社内タイプ
        StrSQL = StrSQL & " hm_hes = " & StrHm_hes & "," 'HES
        StrSQL = StrSQL & " gds_frmhed = " & StrFrmhed & "," 'フレームナンバー
        StrSQL = StrSQL & " gds_enghed = " & StrEnghed & "," 'エンジンナンバー
        StrSQL = StrSQL & " gds_ted = " & mGdsTed & "," '排気量
        StrSQL = StrSQL & " std_prc = " & mStdPrc & "," '標準小売価格
        StrSQL = StrSQL & " std_wsprc = " & mStdWsPrc & "," '基本仕切価格
        StrSQL = StrSQL & " store_ctgcd = '" & Format6(mStoreCtgCd, "0000") & "'" '自社カテゴリー
        StrSQL = StrSQL & " Where gds_cd = " & CInt(mGdsCd)

        SysDb.Execute((StrSQL)) 'ＳＱＬ実行
        '実行時エラー発生時
        If Err.Number <> 0 Then
            ErrNo = Err.Number
            ErrMsg = Err.Description
            Return -1
        End If

    End Function

    Private Sub grdGdsinf_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdGdsinf.KeyDown6

        If IsLastCell(Me) = True Then
            Call MoveFirstCell(grdGdsinf)
            KeyCode = 0
        End If

    End Sub

    Private Sub grdGdsinf_RowColChange() Handles grdGdsinf.RowColChange

        On Error Resume Next
        Err.Clear()

        With grdGdsinf
            .ShowCell(.Row, .Col)
        End With

    End Sub

    Private Function SetComboData() As Short

        On Error Resume Next
        Err.Clear()

        Dim RetVal As Short
        Dim GetBtn As Short
        Dim SQLString(6) As String
        Dim cboCombo(6) As Object
        Dim SpaceFg(6) As Boolean
        Const FUNCNM As String = "Form_Load"

        SQLString(1) = "SELECT gds_grpcd, gds_grpnm FROM MTB_GDSTYPE ORDER BY dsp_num"
        SQLString(2) = "SELECT maker_cd, maker_name FROM MTB_MAKER ORDER BY dsp_num"
        SQLString(3) = "SELECT Count(*), gds_model FROM MTB_GDSINF GROUP BY gds_model"
        SQLString(4) = "SELECT Count(*), gds_type FROM MTB_GDSINF GROUP BY gds_type"
        SQLString(5) = "SELECT Count(*), gds_clr FROM MTB_GDSINF where gds_clr <> '' GROUP BY gds_clr"
        SQLString(6) = "SELECT Count(*), gds_year FROM MTB_GDSINF where gds_year <> '' GROUP BY gds_year"
        cboCombo(1) = cboGdsTypeCd
        cboCombo(2) = cboMakerCd
        cboCombo(3) = cboGdsModel
        cboCombo(4) = cboGdsType
        cboCombo(5) = cboGdsClr
        cboCombo(6) = cboGdsYear
        SpaceFg(1) = True
        SpaceFg(2) = True
        SpaceFg(3) = True
        SpaceFg(4) = True
        SpaceFg(5) = True
        SpaceFg(6) = True
        RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString, cboCombo, , SpaceFg)
        If RetVal <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", FUNCNM, CStr(RetVal), "コンボ作成異常:" & Err.Description & ":" & SysDb.Errors(1).Description)
            Return FAILURE
        End If

        SQLString(1) = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE ctg_cd Like '0%' ORDER BY dsp_num"
        RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString(1), cboCatCtgCd, mCatCtgCdArray, True)
        If RetVal <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", FUNCNM, CStr(RetVal), "カタログカテゴリコンボ作成異常:" & Err.Description & ":" & SysDb.Errors(1).Description)
            Return FAILURE
        End If

        SQLString(1) = "SELECT ctg_cd, ctg_nm FROM MTB_CTG WHERE ctg_cd Like '1%' ORDER BY dsp_num"
        RetVal = ZZ00_Com.com_setComboData(SysDb, SQLString(1), cboStoreCtgCd, mStoreCtgCdArray, True)
        If RetVal <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", Me.hWnd, GetBtn, "TM29", FUNCNM, CStr(RetVal), "自店カテゴリコンボ作成異常:" & Err.Description & ":" & SysDb.Errors(1).Description)
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 入力チェック
    ' 担当者
    ' 橋本
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値  ,O,  処理結果（０：正常、１：異常）
    ' 履歴
    '       2002/10/30  新規作成　Ver2.01　調整項目No125対応
    '--------------------------------------
    Private Function chkInput() As Short

        On Error Resume Next
        Err.Clear()

        Dim PushBtn As Short '押下ボタン番号

        chkInput = FAILURE

        '=== フル桁チェック ===
        '商品機種
        If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboGdsModel.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("TM29E27", Me.hWnd, PushBtn)
            Me.Enabled = True
            ' MODIFIED esaki
            cboGdsModel.Focus()
            Exit Function
        End If

        '商品タイプ
        If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboGdsType.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("TM29E28", Me.hWnd, PushBtn)
            Me.Enabled = True
            ' MODIFIED esaki
            cboGdsType.Focus()
            Exit Function
        End If

        '商品カラー
        If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboGdsClr.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("TM29E29", Me.hWnd, PushBtn)
            Me.Enabled = True
            ' MODIFIED esaki
            cboGdsClr.Focus()
            Exit Function
        End If

        '年式
        If System.Text.Encoding.GetEncoding("SHIFT_JIS").GetByteCount(cboGdsYear.Text) > 8 Then
            Call ZZ00_Com.com_showMessage("TM29E30", Me.hWnd, PushBtn)
            Me.Enabled = True
            ' MODIFIED esaki
            cboGdsYear.Focus()
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 商品情報一覧印刷処理
    ' 担当者
    ' 江崎
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値  ,O,  処理結果（０：正常、１：異常）
    ' 履歴
    '       2004/01/26  新規作成
    '--------------------------------------
    Private Sub cmdPrint_Click() Handles cmdPrint.Click

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim Report As Object = Nothing 'オブジェクト
        ' MODIFIED nagano START
        ' TODO: Dim KJ10 As Object = CreateObject6("hitossub.Kj10001") 'オブジェクト
        Dim asmCom As System.Reflection.Assembly
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        Dim KJ10 As Object = asmCom.CreateInstance("hitossub.Kj10001") 'オブジェクト
        ' MODIFIED nagano END

        Dim File_nm As String = "" 'ファイル名(フルパス)
        Dim Store_nm As String = "" '販売店名(販売店コード"-"店舗名)
        Dim CSVflg As Short '印刷ファイルタイプ

        Dim btnID As String = "GDS" 'プリントボタンID
        Dim ret As Short '返り値
        Dim lngErr As Integer 'ｴﾗｰ番号
        Dim strErr As String = "" 'ｴﾗｰﾒｯｾｰｼﾞ

        Me.Enabled = False
        File_nm = vbNullString

        '【ファイル名取得関数】
        'クラスオブジェクト作成

        KJ10.KJ10_FormOpen(ZZ00_Com, btnID)
        File_nm = KJ10.o_Print_nm
        CSVflg = KJ10.o_Csv_flg

        KJ10 = Nothing

        If File_nm = vbNullString Then
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '【販売店名取得関数】
        ret = GetStoreName(Store_nm)
        If ret <> SUCCESS Or Err.Number <> 0 Then
            ret = ZZ00_Com.com_showMessage("ZK02E01", Me.hWnd)
            '自画面抑止解除
            Me.Enabled = True
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub
        End If

        '帳票出力関数

        ' MODIFIED nagano START
        ' TODO: Report = CreateObject6("hitossub.Report") 'クラスオブジェクト作成
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        Report = asmCom.CreateInstance("hitossub.Report") 'クラスオブジェクト作成
        ' MODIFIED nagano END

        Report.GDS_Print(ZZ00_Com, File_nm, Store_nm, rstMtbgrdgdsinf)

        Report = Nothing 'クラスオブジェクト解放

        '自画面抑止解除
        Me.Enabled = True
        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '------------------------------------
    '概要
    ' 販売店名を取得
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　販売店名
    '履歴
    '　新規作成：2004/01/26
    '------------------------------------

    Public Function GetStoreName(ByRef StoreName As String) As Short

        Dim StrSQL As String = "" '販売店名取得SQL
        Dim objRec As ADODB.Recordset '販売店名レコードセット
        Dim ret As Short '返り値

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        StrSQL = "SELECT store_cd,store_nm FROM MTB_STOREINF"

        'レコードセットのオープン
        ret = ZZ00_Com.com_makNewRecordset(SysDb, StrSQL, "", objRec)

        If ret <> 0 Then
            If ret <> 3 Then
                objRec.Close()
                objRec = Nothing
            End If
            Return FAILURE
        End If

        StoreName = Trim(objRec.Fields("STORE_cd").Value) & "-" & Trim(objRec.Fields("Store_nm").Value)

        'レコードセットのクローズ
        objRec.Close()
        objRec = Nothing

    End Function

    Private Sub txtGdsTedFrom_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGdsTedFrom.LostFocus
        If txtGdsTedFrom.Text = "" Then
            txtGdsTedFrom.Value = Nothing
        End If
    End Sub

    Private Sub txtGdsTedTo_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtGdsTedTo.LostFocus
        If txtGdsTedTo.Text = "" Then
            txtGdsTedTo.Value = Nothing
        End If
    End Sub

End Class
