' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSH05

	'--------------------------------------
	'概要
	'       商品選択
	'担当者
	'       鈴木
	'履歴
	'       2001/08/20  新規作成
	'--------------------------------------
	
    Public ZZ00_Asm As System.Reflection.Assembly   'HITOS共通関数モジュールAssembly	
    Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Public Recordset As ADODB.RecordSet 'ＡＤＯレコードセット
	Public m_CloseFlg As Short 'クローズフラグ
	
	'モジュール内規定値
	Private Const MeID As String = "SH05"
	'自画面ID
	Private Const MDLNM As String = "frmSH05"
	'自画面モジュール名
	
	Private m_rtnfrmID As String = "" '遷移元画面のフォームID
	Private Gdscd As String = "" '商品コード
	
	Private mFrm_id As Integer '表示フォームハンドル

    ' 2016/11/18 START
    ''' <summary>grdGdsグリッドカラム番号</summary>
    Public Enum grdGdsCols As Long
        '''<summary>商品区分名</summary>
        gds_grpnm = 0
        '''<summary>メーカー名</summary>
        maker_name = 1
        '''<summary>商品機種</summary>
        gds_model = 2
        '''<summary>表品タイプ</summary>
        gds_type = 3
        '''<summary>表品カラー</summary>
        gds_clr = 4
        '''<summary>年式</summary>
        gds_year = 5
        '''<summary>フレームナンバーHEAD</summary>
        gds_frmhed = 6
        '''<summary>排気量</summary>
        gds_ted = 7
        '''<summary>カテゴリ名</summary>
        ctg_nm = 8
        '''<summary>商品コード</summary>
        gds_cd = 9
        '''<summary>社内機種</summary>
        hm_model = 10
        '''<summary>社内タイプ</summary>
        hm_type = 11
        '''<summary>HES名</summary>
        hm_hes = 12
        '''<summary>標準小売価格</summary>
        std_prc = 13
    End Enum
    ' 2016/11/18 END

    '--------------------------------------
    '概要
    'コードからコンボボックスの値を検索する。
    'この関数の呼び元は、特に戻り値を見なくても動く。
    '検索有りの場合：コンボボックスの設定を行う
    '検索なしの場合：なにもしない
    '担当者
    '永井裕一
    'ﾊﾟﾗﾒｰﾀ
    'objcombobox    ,I/O, 対象コンボボックス
    'code           , I , 対象コード
    '返り値         , O , 処理結果(0:正常、1:異常)
    '履歴
    '   新規作成    2001/8/29
    '--------------------------------------
    'modified yukuta
    Public Function getCmbItem(ByVal objComboBox As Object, ByVal Code As Integer) As Short

        'エラーを初期化
        On Error Resume Next
        Err.Clear()

        Dim i As Integer '----- ループカウンタ
        Dim j As Integer '----- リスト数の退避

        'modified yukuta
        If IsDBNull(Code) Then '***** 引数が無かった場合
            Return FAILURE '  *** 戻り値を設定
            '  *** 処理終了
        Else

            j = objComboBox.Items.Count '----- コンボボックスのリスト数を取得

            For i = 0 To j - 1 '----- リスト全部を検索
                If objComboBox.Tag(i) = Code Then '***** アイテムと引数が一致する？
                    objComboBox.SelectedIndex = i '  *** リストインデックスを設定
                    Return SUCCESS '  *** 戻り値を設定
                    '----- 処理終了
                End If
            Next
        End If

        Return FAILURE '----- 検索出来なかった場合

    End Function

    '--------------------------------------
    ' 概要
    ' クリアボタンクリック処理
    ' 担当者
    ' 江崎
    ' パラメータ    なし
    ' 返り値        なし
    ' 履歴
    '       2003/12/09  新規作成
    '--------------------------------------
    Private Sub btnClear_Click() Handles btnClear.Click

        Dim PushBtn As Short '押下ボタン番号
        Dim Ret As Short '戻り値
        Const FUNCNM As String = "btnClear_Click"

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        '確認MSG
        Ret = ZZ00_Com.com_showMessage("SH05Q05", mFrm_id, PushBtn)
        If Ret <> SUCCESS Then
            gErrNum = FAILURE
            ZZ00_Com.com_showMessage("K000W01", MeID, PushBtn, MDLNM, FUNCNM, Err.Number, "メッセージ出力" & Ret)
            Unload6(Me)
        End If

        '「キャンセル」ボタンクリック
        If PushBtn = MsgBoxResult.Cancel Then
            Exit Sub
        End If

        'リストボックスクリア
        cboGdsType.SelectedIndex = -1 '商品区分
        cboMaker.SelectedIndex = -1 'メーカ
        cboCatalog.SelectedIndex = -1 'カタログカテゴリ
        cboStore.SelectedIndex = -1 '自店カテゴリ
        'コンボボックスクリア
        cboGdsKind.Text = ""    '機種
        cboGroup.Text = "" 'タイプ
        cboColor.Text = "" 'カラー
        cboMdy.Text = ""    '年式


        '数値項目クリア
        imnumSTed.Value = 0 '排気量From
        imnumLted.Value = 0 '排気量To
        'テキスト項目クリア
        imtxtSyanaiKisyu.Text = "" '社内機種
        imtxtSyanaiType.Text = "" '社内タイプ
        ' 2016/11/21 START
        imtxtFrmHead.Text = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        ' 2016/11/21 END

    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(商品区分)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------
    Private Sub cboGdsType_LostFocus() Handles cboGdsType.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Call Gds_Value_Get(1)
    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(年式)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------

    Private Sub cboMdy_LostFocus() Handles cboMdy.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Call Gds_Value_Get(6)

    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(カラー)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------

    Private Sub cboColor_LostFocus() Handles cboColor.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Call Gds_Value_Get(5)
    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(タイプ)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------

    Private Sub cboGroup_LostFocus() Handles cboGroup.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Call Gds_Value_Get(4)
    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(機種)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------

    Private Sub cboGdsKind_LostFocus() Handles cboGdsKind.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()
        Call Gds_Value_Get(3)

    End Sub

    '--------------------------------------
    '概要
    '商品情報絞込表示(メーカー)
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '--------------------------------------

    Private Sub cboMaker_LostFocus() Handles cboMaker.LostFocus
        'エラー抑止
        On Error Resume Next
        Err.Clear()
        Call Gds_Value_Get(2)
    End Sub

    '--------------------------------------
    '概要
    '閉じるボタンクリック
    'フォームをアンロードする
    '担当者
    '鈴木
    'ﾊﾟﾗﾒｰﾀ
    '無し
    '返り値
    '無し
    '履歴
    '       2001/8/28  新規作成
    '--------------------------------------
    Private Sub cmdClose_Click() Handles cmdClose.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        Unload6(Me)

    End Sub

    '--------------------------------------
    ' 概要
    ' ハードコピーアイコンクリック処理
    ' 担当者
    ' 鈴木
    ' パラメータ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '        2001/08/20  新規作成
    '--------------------------------------
    Private Sub cmdHrdCpy_Click() Handles cmdHrdCpy.Click

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        '共通ハードコピー関数を呼び出す
        ZZ00_Com.com_prtScreenImage()

        Me.Enabled = True

    End Sub

    '--------------------------------------
    ' 概要
    ' 選択ボタンクリック処理
    ' 担当者
    ' 鈴木
    ' パラメータ    なし
    ' 返り値        なし
    ' 履歴
    '       2001/08/21  新規作成
    '--------------------------------------
    Private Sub cmdSelect_Click() Handles cmdSelect.Click

        Dim PushBtn As Short '押下ボタン番号
        Dim Ret As Short
        Const FUNCNM As String = "cmdSelect_Click"

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'グリッドに１件もデータがない場合
        If grdGds.Rows = 1 Then
            Me.Enabled = True
            Exit Sub
        End If

        '上書確認MSG
        Ret = ZZ00_Com.com_showMessage("K000Q05", mFrm_id, PushBtn)
        If Ret <> SUCCESS Then
            gErrNum = FAILURE
            ZZ00_Com.com_showMessage("K000W01", MeID, PushBtn, MDLNM, FUNCNM, Err.Number, "メッセージ出力" & Ret)
            Unload6(Me)
        End If

        If PushBtn = MsgBoxResult.Yes Then '「はい」ボタンクリック
            ' 2016/11/18 START
            Gdscd = grdGds.TextMatrix(grdGds.Row, grdGdsCols.gds_cd)
            ' 2016/11/18 END
        ElseIf PushBtn = MsgBoxResult.No Then '「いいえ」ボタンクリック
            Gdscd = ""
        ElseIf PushBtn = MsgBoxResult.Cancel Then '「ｷｬﾝｾﾙ」ボタンクリック
            Me.Enabled = True
            Exit Sub
        End If

        gOut_Syohincd = Gdscd

        Unload6(Me) '自画面を閉じる

    End Sub

    '--------------------------------------
    ' 概要
    ' 検索ボタンクリック処理
    ' 担当者
    ' 鈴木
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '        2001/08/20  新規作成
    '--------------------------------------
    Private Sub cmdSerch_Click() Handles cmdSerch.Click

        Dim sqlCommand As String = "" 'SQL文
        Dim cstcd As String = "" 'お客様コード
        Dim PushBtn As Short '押下ボタン番号
        Dim ErrCD As Integer 'Err.no
        Dim msg As String = "" 'Err.Msg
        Dim Ret As Short '処理結果返り値
        Const FUNCNM As String = "cmdSerch_Click"

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        m_CloseFlg = 0

        '入力チェック処理関数をCallする
        If chkInput() = FAILURE Then
            Exit Sub
        End If

        ' MODIFIED sugisawa Tacit allocate Instance -> specification alloc.
        Dim _frmInfo As New frmInfo
        _frmInfo.ModalShow(Me)

        'frmInfo.Show(VBRUN.FormShowConstants.vbModal)
        'Unload6(frmInfo)
        If cmdSelect.Enabled = False Then
            Call ZZ00_Com.com_showMessage("K000I04", Me.hWnd, PushBtn)
        End If
        _frmInfo = Nothing


        Me.Enabled = True

    End Sub

    '--------------------------------------
    ' 概要
    ' フォームロード処理
    ' 担当者
    ' 鈴木
    ' パラメータ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '        2001/08/21  新規作成
    '--------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        Dim Index As Short 'DBグリッド列用
        Dim sqlCommand As String = "" 'SQL文
        Dim Ret As Short '結果値
        Dim PushBtn As Short '押下ボタン番号

        ' エラー抑止
        On Error Resume Next
        Err.Clear()
        ' MODIFIED sugisawa load hitoscom
        ZZ00_Asm = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ZZ00_Com = ZZ00_Asm.CreateInstance("hitoscom.Common")

        mFrm_id = Me.hWnd 'フォームハンドル取得

        If gGdsType <> "" Then
            Call getCmbItem(cboGdsType, CInt(gGdsType)) '商品区分名
        End If

        If gMakerNM <> "" Then
            Call getCmbItem(cboMaker, CInt(gMakerNM)) 'メーカー名
        End If

        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004) 'Picture設定

        'ボタン初期化
        Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(cmdSerch, 2, "商品の検索を行います。")
        Call ZZ00_Com.com_initSSCommand(cmdSelect, 5, "商品を選択します。")
        Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "商品選択を終了します。")
        '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoCC45対応_S /////
        '補助ボタン初期化
        Call ZZ00_Com.com_initSSCommand(btnClear, 3000, "検索条件をクリアします。") '----- クリアボタン
        '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoCC45対応_E /////

        'グリッド初期化
        '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
        ' 2016/11/18 START
        ZZ00_Com.com_initFlexGrid(grdGds, 14, 1, 0, 1)
        ' 2016/11/18 END
        '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////
        '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********

        'グリッド設定（各業務）
        Call setFlexGrid()

        lblCount(0).Caption = "0 件"

        'ショートカットキー初期化
        'imnumSTed.Key.Clear = ""
        'imnumSTed.Key.DropDown = ""

        'imnumLted.Key.Clear = ""
        'imnumLted.Key.DropDown = ""

        'コンボボックス作成
        If makeComboBox() <> 0 Then
            gErrNum = FAILURE
            Call ZZ00_Com.com_showMessage("K000W02", mFrm_id, PushBtn, MeID, "makeComboBox", CStr(Err.Number))
            Unload6(Me)
        End If

        '遷移元画面より項目を取得し、自画面に設定する。
        If gGdsType <> "" Then
            Call getCmbItem(cboGdsType, CInt(gGdsType)) '商品区分名
        End If

        If gMakerNM <> "" Then
            Call getCmbItem(cboMaker, CInt(gMakerNM)) 'メーカー名
        End If

        'modified yukuta
        If gMakerNM <> "" Then
            '機種コンボボックスのデータセット
            Call Gds_Value_Get(2)
        End If

        'コンボボックスクリア
        cboGdsKind.Text = ""    '機種
        cboGroup.Text = "" 'タイプ
        cboColor.Text = "" 'カラー
        cboMdy.Text = ""    '年式

        cboGdsKind.Text = gGdsKindNM    '商品機種名
        cboGroup.Text = gGroupNM    '商品タイプ
        cboColor.Text = gColorNM    '商品カラー名
        cboMdy.Text = gMdy '年式
        ' MODIFIED sugisawa Object -> Integer
        If gTed.Length = 0 Then
            'modified yukuta
            imnumSTed.Value = Nothing
        Else
            imnumSTed.Value = CInt(gTed) '排気量(小）
        End If
        If gTed.Length = 0 Then
            'modified yukuta
            imnumLted.Value = Nothing
        Else
            imnumLted.Value = CInt(gTed) '排気量(大）
        End If

        '画面IDの判定
        Select Case gFrmID
            Case "SH01"
                Me.Caption = "製品商談 - 商品選択"
            Case "SH02"
                Me.Caption = "製品商談検索 - 商品選択"
            Case "SY01"
                Me.Caption = "修理商談 - 商品選択"
            Case "KJ07"
                Me.Caption = "保有車選択 - 商品選択"
        End Select

        cmdSelect.Enabled = False

        Call Combo_Size(Me)

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    ' 概要
    ' フォームアンロード処理
    ' 担当者
    ' 鈴木  麻季代
    ' パラメータ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '          2001/08/20  新規作成
    '--------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        Dim PushBtn As Short '押下ボタン

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Me.Enabled = False

        'レコードセットの開放
        If m_CloseFlg = 1 Then
            Recordset.Close()
            Recordset = Nothing
        End If

        'EXCLUDED: Me = Nothing

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   フォーカス取得時
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/10  新規作成
    '--------------------------------------
    Private Sub grdGds_GotFocus() Handles grdGds.GotFocus

        If grdGds.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
            Call MoveNextControl(Me) '次のコントロールに移動する
            grdGds.Tag = "" 'コントロール移動を終了する
        End If

    End Sub

    '--------------------------------------
    '概要
    '   キー押下時
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   KeyCode         , I , 入力されたキー
    '   Shift           , I , Shift,Ctrl,Altキー
    '履歴
    '   2001/10/10  新規作成
    '--------------------------------------
    Private Sub grdGds_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdGds.KeyDown6

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        With grdGds
            If .EditWindow <> 0 Then '編集モードの場合
                Exit Sub '処理しない
            End If

            Select Case KeyCode '入力されたキー
                Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
                    If .Col + 2 = .Cols And .Row + 1 = .Rows Then 'セルが最右下である場合
                        .Col = .FixedCols 'セルを最左端に移動する
                        .Row = .FixedRows 'セルを最上段に移動する

                        Call MoveNextControl(Me) 'フォーカスを次のコントロールに移動する

                        KeyCode = 0 '本来のTabキーを無効にする
                    End If
            End Select
        End With

    End Sub

    '--------------------------------------
    ' 概要
    ' 入力チェック
    ' 担当者
    ' 鈴木
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値  ,O,  処理結果（０：正常、１：異常）
    ' 履歴
    '       2001/08/24  新規作成
    '--------------------------------------
    Private Function chkInput() As Short

        Dim PushBtn As Short '押下ボタン番号

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        chkInput = FAILURE

        '=== フル桁チェック ===
        '商品機種
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboGdsKind.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("SH05E01", mFrm_id, PushBtn)
            Me.Enabled = True
            cboGdsKind.Focus()
            Exit Function
        End If

        '商品タイプ
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboGroup.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("SH05E02", mFrm_id, PushBtn)
            Me.Enabled = True
            cboGroup.Focus()
            Exit Function
        End If

        '商品カラー
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboColor.Text) > 30 Then
            Call ZZ00_Com.com_showMessage("SH05E03", mFrm_id, PushBtn)
            Me.Enabled = True
            cboColor.Focus()
            Exit Function
        End If

        '年式
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(cboMdy.Text) > 8 Then
            Call ZZ00_Com.com_showMessage("SH05E04", mFrm_id, PushBtn)
            Me.Enabled = True
            cboMdy.Focus()
            Exit Function
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   コンボボックス作成
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '   返り値          , O , com_setComboData準拠
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Private Function makeComboBox() As Short

        Dim RetVal As Short
        Dim sqlCommand(8) As String
        Dim cboComboBox(8) As Object
        Dim SpaceFg(8) As Boolean

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        'コンボボックスに設定するデータを取得するためのSQLを設定する
        sqlCommand(1) = "SELECT gds_grpcd, gds_grpnm FROM mtb_gdstype WHERE del_flg = 0 ORDER BY dsp_num"
        sqlCommand(2) = "SELECT maker_cd, maker_name FROM mtb_maker WHERE del_flg = 0 ORDER BY dsp_num"
        sqlCommand(3) = "SELECT COUNT(*), gds_model FROM mtb_gdsinf GROUP BY gds_model"
        sqlCommand(4) = "SELECT COUNT(*), gds_type FROM mtb_gdsinf GROUP BY gds_type"
        sqlCommand(5) = "SELECT COUNT(*), gds_clr FROM mtb_gdsinf GROUP BY gds_clr"
        sqlCommand(6) = "SELECT COUNT(*), gds_year FROM mtb_gdsinf GROUP BY gds_year"
        sqlCommand(7) = "SELECT ctg_cd, ctg_nm FROM mtb_ctg WHERE del_flg = 0 AND LEFT(ctg_cd, 1) = '0' ORDER BY dsp_num"
        sqlCommand(8) = "SELECT ctg_cd, ctg_nm FROM mtb_ctg WHERE del_flg = 0 AND ctg_cd >= '1001' ORDER BY dsp_num"

        'SQLに対してコンボボックスを設定する
        cboComboBox(1) = cboGdsType
        cboComboBox(2) = cboMaker
        cboComboBox(3) = cboGdsKind
        cboComboBox(4) = cboGroup
        cboComboBox(5) = cboColor
        cboComboBox(6) = cboMdy
        cboComboBox(7) = cboCatalog
        cboComboBox(8) = cboStore

        'コンボボックスに空白行を作成するか
        SpaceFg(1) = True
        SpaceFg(2) = True
        SpaceFg(3) = False
        SpaceFg(4) = False
        SpaceFg(5) = False
        SpaceFg(6) = False
        SpaceFg(7) = True
        SpaceFg(8) = True

        'コンボボックスを作成する
        RetVal = ZZ00_Com.com_setComboData(gdbSysConnection, sqlCommand, cboComboBox, , SpaceFg)

        Return RetVal

    End Function

    '--------------------------------------
    ' 概要
    ' DBグリッド初期設定処理
    ' 担当者
    ' 鈴木
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '       2001/08/22  新規作成
    '--------------------------------------
    Public Sub setFlexGrid()

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        With grdGds
            .Redraw = VSFlex7.RedrawSettings.flexRDNone
            .Clear()

            If Recordset.RecordCount > 100 Then
                .VirtualData = False
            End If
            .DataSource = Recordset 'GRIDのデータソースをRecordsetに接続する
            'ZZ00_Com.SetGridVB6VSFlex(grdGds, Recordset) 'GRIDのデータソースをRecordsetに接続する
            .DataSource = Nothing 'GRIDのデータソースをRecordsetに接続する

            .Editable = VSFlex7.EditableSettings.flexEDNone
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            '列名設定
            .TextMatrix(0, 0) = "商品区分"
            .TextMatrix(0, 1) = "メーカー"
            .TextMatrix(0, 2) = "機種"
            .TextMatrix(0, 3) = "タイプ"
            .TextMatrix(0, 4) = "カラー"
            .TextMatrix(0, 5) = "年式"
            ' 2016/11/18 START
            .TextMatrix(0, grdGdsCols.gds_frmhed) = "HEAD"
            .TextMatrix(0, grdGdsCols.gds_ted) = "排気量"
            .TextMatrix(0, grdGdsCols.ctg_nm) = "自店ｶﾃｺﾞﾘ"
            .TextMatrix(0, grdGdsCols.gds_cd) = "商品コード"
            '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
            .TextMatrix(0, grdGdsCols.hm_model) = "社内機種"
            .TextMatrix(0, grdGdsCols.hm_type) = "社内タイプ"
            .TextMatrix(0, grdGdsCols.hm_hes) = "ＨＥＳ名"
            '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
            .TextMatrix(0, grdGdsCols.std_prc) = "標準小売価格"
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////
            ' 2016/11/18 END
            '列幅設定
            '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
            .ColWidth(0) = 900
            ' 2016/11/21 START
            .ColWidth(1) = 600
            ' 2016/11/21 END
            ' 2016/12/12 START
            .ColWidth(grdGdsCols.gds_model) = 1100
            ' 2016/12/12 END
            .ColWidth(3) = 900
            .ColWidth(4) = 900
            ' 2016/11/21 START
            .ColWidth(5) = 600
            ' 2016/11/21 END
            ' 2016/11/18 START
            ' 2016/12/12 START
            .ColWidth(grdGdsCols.gds_frmhed) = 700
            ' 2016/12/12 END
            ' 2016/11/21 START
            .ColWidth(grdGdsCols.gds_ted) = 600
            ' 2016/11/21 END
            .ColWidth(grdGdsCols.ctg_nm) = 1000
            .ColWidth(grdGdsCols.hm_model) = 900
            .ColWidth(grdGdsCols.hm_type) = 900
            .ColWidth(grdGdsCols.hm_hes) = 900
            .ColWidth(grdGdsCols.std_prc) = 1200
            ' 2016/11/18 END
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////
            '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********
            .FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            ' 2016/11/18 START
            .FixedAlignment(grdGdsCols.gds_frmhed) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(grdGdsCols.gds_ted) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(grdGdsCols.ctg_nm) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            '********<< 2002/03/12 NAGAI EDIT-START ３末対応（項番７２：社内機種・タイプで検索） >>********
            .FixedAlignment(grdGdsCols.hm_model) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(grdGdsCols.hm_type) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(grdGdsCols.hm_hes) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            '********<< 2002/03/12 NAGAI EDIT-E N D ３末対応（項番７２：社内機種・タイプで検索） >>********
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
            .FixedAlignment(grdGdsCols.std_prc) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////
            '隠しアイテム
            .ColHidden(grdGdsCols.gds_cd) = True

            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_S /////
            'グリッドに表示する数値のフォーマットを設定
            .ColFormat(grdGdsCols.std_prc) = "##,###,###;;;0"
            ' 2016/11/18 END
            '/////修正 2002/10/30 橋本 Ver2.01 調整項目No129対応_E /////

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

    End Sub

    '--------------------------------------
    ' 概要
    ' DBグリッド初期設定処理
    ' 担当者
    ' 鈴木
    ' ﾊﾟﾗﾒｰﾀ
    ' なし
    ' 返り値
    ' なし
    ' 履歴
    '       2001/08/22  新規作成
    '--------------------------------------
    Public Sub Gds_Value_Get(ByRef Target_Col As Short)

        Dim Wk_Gds As String = ""
        Dim Wk_Maker As String = ""
        Dim Wk_Kind As String = ""
        Dim Wk_Type As String = ""
        Dim Wk_Color As String = ""
        Dim Wk_Year As String = ""
        Dim RS As ADODB.Recordset
        Dim mStrSQL As String = ""
        Dim iRtn As String = ""

        On Error Resume Next

        '入力値を取得する
        Wk_Gds = cboGdsType.Tag(cboGdsType.SelectedIndex)
        Wk_Maker = cboMaker.Tag(cboMaker.SelectedIndex)
        Wk_Kind = cboGdsKind.Text
        Wk_Type = cboGroup.Text
        Wk_Color = cboColor.Text
        Wk_Year = cboMdy.Text
        '対象商品を検索する
        Select Case Target_Col
            Case 1 '商品区分 → 機種
                mStrSQL = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF WHERE "
                If Wk_Gds <> "" Then
                    mStrSQL = mStrSQL & "gds_typecd = " & Wk_Gds & " "
                End If
                If Wk_Maker <> "" And Wk_Gds <> "" Then
                    mStrSQL &= " and "
                End If
                If Wk_Maker <> "" Then
                    mStrSQL = mStrSQL & "maker_cd = " & Wk_Maker & " "
                End If
                mStrSQL &= " GROUP BY gds_model"
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboGdsKind)
            Case 2 'メーカ → 機種
                mStrSQL = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF WHERE "
                If Wk_Gds <> "" Then
                    mStrSQL = mStrSQL & "gds_typecd = " & Wk_Gds & " "
                End If
                If Wk_Maker <> "" And Wk_Gds <> "" Then
                    mStrSQL &= " and "
                End If
                If Wk_Maker <> "" Then
                    mStrSQL = mStrSQL & "maker_cd = " & Wk_Maker & " "
                End If
                mStrSQL &= " GROUP BY gds_model"
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboGdsKind)
            Case 3 '機種
                mStrSQL = "SELECT COUNT(gds_cd),gds_type FROM MTB_GDSINF WHERE "
                '条件句を作成
                'メーカー
                If Wk_Gds <> "" Then
                    mStrSQL = mStrSQL & "gds_typecd = " & Wk_Gds & " "
                End If
                If Wk_Maker <> "" And Wk_Gds <> "" Then
                    mStrSQL &= " and "
                End If
                If Wk_Maker <> "" Then
                    mStrSQL = mStrSQL & "maker_cd = " & Wk_Maker & " and"
                End If
                If Wk_Kind = "" Then
                    mStrSQL &= " gds_model IS NULL  "
                Else
                    mStrSQL = mStrSQL & " gds_model = " & ZZ00_Com.com_convSQL(Wk_Kind) & "  "
                End If

                mStrSQL &= " GROUP BY gds_type "

                'タイプコンボボックスの設定
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboGroup)

            Case 4 'タイプ
                mStrSQL = "SELECT COUNT(gds_cd),gds_clr FROM MTB_GDSINF WHERE "
                '条件句を作成
                'メーカー
                If Wk_Gds <> "" Then
                    mStrSQL = mStrSQL & "gds_typecd = " & Wk_Gds & " "
                End If
                If Wk_Maker <> "" And Wk_Gds <> "" Then
                    mStrSQL &= " and "
                End If
                If Wk_Maker <> "" Then
                    mStrSQL = mStrSQL & "maker_cd = " & Wk_Maker & " and"
                End If
                If Wk_Kind = "" Then
                    mStrSQL &= " gds_model IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_model = " & ZZ00_Com.com_convSQL(Wk_Kind) & " AND "
                End If

                If Wk_Type = "" Then
                    mStrSQL &= " gds_type IS NULL "
                Else
                    mStrSQL = mStrSQL & " gds_type = " & ZZ00_Com.com_convSQL(Wk_Type) & "  "
                End If

                mStrSQL &= " GROUP BY gds_clr "
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboColor)
            Case 5 'カラー
                mStrSQL = "SELECT COUNT(gds_cd),gds_year FROM MTB_GDSINF WHERE "
                '条件句を作成
                'メーカー
                If Wk_Gds <> "" Then
                    mStrSQL = mStrSQL & "gds_typecd = " & Wk_Gds & " "
                End If
                If Wk_Maker <> "" And Wk_Gds <> "" Then
                    mStrSQL &= " and "
                End If
                If Wk_Maker <> "" Then
                    mStrSQL = mStrSQL & "maker_cd = " & Wk_Maker & " and"
                End If
                If Wk_Kind = "" Then
                    mStrSQL &= " gds_model IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_model = " & ZZ00_Com.com_convSQL(Wk_Kind) & " AND "
                End If

                If Wk_Type = "" Then
                    mStrSQL &= " gds_type IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_type = " & ZZ00_Com.com_convSQL(Wk_Type) & " AND "
                End If
                If Wk_Color = "" Then
                    mStrSQL &= " gds_clr IS NULL "
                Else
                    mStrSQL = mStrSQL & " gds_clr = " & ZZ00_Com.com_convSQL(Wk_Color) & ""
                End If

                mStrSQL &= " GROUP BY gds_year "
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboMdy)
        End Select

    End Sub

    Private Sub imnumSTed_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumSTed.LostFocus
        If imnumSTed.Text = "" Then
            imnumSTed.Value = Nothing
        End If
    End Sub

    Private Sub imnumLted_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumLted.LostFocus
        If imnumLted.Text = "" Then
            imnumLted.Value = Nothing
        End If
    End Sub

    Private Sub imnumSTed_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imnumSTed.ValueChanged

    End Sub
End Class
