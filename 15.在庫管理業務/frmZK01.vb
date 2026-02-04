' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmZK01

	'--------------------------------------
	'概要
	'ZK01 仕入管理画面
	'仕入管理業務を行う。
	'担当者
	'橋本真矢
	'履歴
	'       新規作成    2001/10/19
	'--------------------------------------
	
	'*****変数宣言
	'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
	Private BeforeChgArrey(42) As String '画面入力項目変更確認に使用（変更前データ取得用）
	Private AfterChgArrey(42) As String '画面入力項目変更確認に使用（変更後データ取得用）
	'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
	Private Tax_Rate As Decimal '消費税率
	Private GotBuyPrice As String = "" '仕入価格フォーカス取得時のText格納用
	Private GotPrcMod As String = "" '仕切修正フォーカス取得時のText格納用
	'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
	Private GotCombo(5) As String 'xComboフォーカス取得時のText格納用
	'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
	Private GotDrop(7) As String 'xDropフォーカス取得時のText格納用
    'Private m_StrCtgcd() As String '自店カテゴリコード格納配列
    'Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
    Private m_StrCtgcd As Object '自店カテゴリコード格納配列
    Private m_ClgCtgcd As Object 'カタログカテゴリコード格納配列

    Private Before_Kubun As String = "" '商品情報自動表示用退避データ格納領域（商品区分）
	Private Before_Maker As String = "" '商品情報自動表示用退避データ格納領域（メーカー）
	Private Before_Kishu As String = "" '商品情報自動表示用退避データ格納領域（機種）
	Private Before_Type As String = "" '商品情報自動表示用退避データ格納領域（タイプ）
	Private Before_Color As String = "" '商品情報自動表示用退避データ格納領域（カラー）
	Private Before_Year As String = "" '商品情報自動表示用退避データ格納領域（年式）
	Private FormLoadFlg As Short 'フォームロード中フラグ
	Private m_SelStates As Short '売上状態格納用
	'********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
	Private m_SellDate As String = "" '売上年月日取得用
	'********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
	
	'*****定数宣言
	Private Const CHG_NASI As Short = 0
	'画面入力項目に変更なし
	Private Const CHG_ARI As Short = 1
	'画面入力項目に変更あり
	Private Const IPT_NASI As Short = 2
	'画面入力項目に入力なし
	Private Const ZAIKO As Short = 0
	'在庫
	Private Const URIAGE As Short = 1
	'売上済
	Private Const SEIYAKU As Short = 2
	'成約中
	Private Const LOADING As Short = 1
	'フォームロード中
	Private Const NOTLOAD As Short = 0
	'フォームロード中でない
	
	'*****エラーメッセージ出力用
	Private Myhwnd As Integer 'ウインドウハンドル
	Private MyId As String = "" '業務ＩＤ
	Private ErrMod As String = "" 'エラー発生関数名
	Private ErrNum As String = "" 'エラーナンバー
	Private ErrDes As String = "" 'エラーメッセージ

    'Modified yukuta Start
    ' MODIFIED tada start
    Private cboDrop As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private cboCboBox As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private imtxtText As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    Private imdateDate As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)
    ' MODIFIED tada end
    'Modified yukuta End
    ' MODIFIED yamano
    Public imnumNumber As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)

    Private Sub frmZK01_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

    '--------------------------------------
    '概要
    'フォームロード処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'なし
    '履歴
    '       新規作成    2001/10/20
    '       修正        2004/12/24    SAGARA Ver4.0対応(調整項目15)
    '--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load

		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用

		'Modified yukuta Start
		Me.cboDrop.Add(cboDrop_000)
		Me.cboDrop.Add(cboDrop_001)
		Me.cboDrop.Add(cboDrop_002)
		Me.cboDrop.Add(cboDrop_003)
		Me.cboDrop.Add(cboDrop_004)
		Me.cboDrop.Add(cboDrop_005)
		'Modified yukuta End

		'Modified yukuta Start
        Me.cboCboBox.Add(cboCboBox_000)
        Me.cboCboBox.Add(cboCboBox_001)
        Me.cboCboBox.Add(cboCboBox_002)
        Me.cboCboBox.Add(cboCboBox_003)
        Me.cboCboBox.Add(cboCboBox_004)
		'Modified yukuta End
        'キー入力イベント登録(cboCboBox)
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cboCboBox, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboCboBox_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(cboCboBox, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboCboBox_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(cboCboBox, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboCboBox_LostFocus))
        'キー入力イベント登録(cboDrop)
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cboDrop, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboDrop_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(cboDrop, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboDrop_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(cboDrop, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboDrop_LostFocus))

        ' MODIFIED tada start
		Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {imtxtText_000, imtxtText_001, imtxtText_002, imtxtText_003, imtxtText_004, imtxtText_005, imtxtText_006, imtxtText_007, imtxtText_008, imtxtText_009}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imtxtText.Add(cb)
        Next
        ' MODIFIED yamano start
		Dim arrayT2 As GrapeCity.Win.Editors.GcDate() = {imdateDate_000, imdateDate_001, imdateDate_002, imdateDate_003, imdateDate_004, imdateDate_005, imdateDate_006}
        For Each cb As GrapeCity.Win.Editors.GcDate In arrayT2
            imdateDate.Add(cb)
        Next
        Dim arrayT3 As GrapeCity.Win.Editors.GcNumber() = {imnumNumber_000, imnumNumber_001, imnumNumber_002, imnumNumber_003, imnumNumber_004, imnumNumber_005, imnumNumber_006, imnumNumber_007, imnumNumber_008}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayT3
            imnumNumber.Add(cb)
        Next
		ZZ00_Com.hitoscom_GcNumberList_KeyPress_register(imnumNumber, New hitoscom.Common.hitoscom_GcNumberList_KeyPress_vb6(AddressOf Me.imnumNumber_KeyPress))
		ZZ00_Com.hitoscom_GcNumberList_Change_register(imnumNumber, New hitoscom.Common.hitoscom_GcNumberList_Change_vb6(AddressOf Me.imnumNumber_Change))
		ZZ00_Com.hitoscom_GcNumberList_Gotfocus_register(imnumNumber, New hitoscom.Common.hitoscom_GcNumberList_Gotfocus_vb6(AddressOf Me.imnumNumber_GotFocus))
		ZZ00_Com.hitoscom_GcNumberList_Lostfocus_register(imnumNumber, New hitoscom.Common.hitoscom_GcNumberList_Lostfocus_vb6(AddressOf Me.imnumNumber_LostFocus))
		' MODIFIED yamano end

        'キー入力イベント登録(imtxt)
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(imtxtText, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxtText_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(imtxtText, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imtxtText_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(imtxtText, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imtxtText_LostFocus))
		' MODIFIED tada end

		On Error Resume Next
		Err.Clear()
		
		FormLoadFlg = LOADING
		
		'ウインドハンドル取得
		Myhwnd = Me.hWnd
		
		'業務ＩＤ取得
		MyId = "ZK01"

        'modified yukuta stsrt
        'メニューボタン初期化
        nRet = ZZ00_Com.com_initMenuBtn(btnAplMenu, "ZK01", 0)
        If nRet <> SUCCESS Then
            'エラーメッセージの表示
            nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
            '遷移先に在庫管理メニュー画面をセット
            g_NextScreenId = "ZK31"
            Unload6(Me)
            Exit Sub
        End If
        'modified yukuta end

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'****************************************
		'*     フォームの表示状態
		'****************************************
		Me.WindowState = ZZ00_Com.com_GetWindowState("ZK01")
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'Picture取得
		picHondaLogo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		imgPochi.Picture = ZZ00_Com.com_getPicture(9004) '機能説明アイコン
		
		If Err.Number <> 0 Then
			'エラーメッセージの表示
			nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
			'遷移先に在庫管理メニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(btnHdCopy, 9002, "表示中の画面を印刷します。")
		'商品選択ボタン
		Call ZZ00_Com.com_initSSCommand(btnGdsSelect, 3006, "商品を選択します。")
		'車両選択ボタン
		Call ZZ00_Com.com_initSSCommand(btnCarSelect, 3400, "車両を選択します。")
		'加修登録ボタン
		Call ZZ00_Com.com_initSSCommand(btnRepReg, 3402, "加修登録を行います。")
		'仕入検索ボタン
		Call ZZ00_Com.com_initSSCommand(btnStcSearch, 400, "仕入情報を検索します。")
		'仕入情報登録／修正登録ボタン（初期表示は仕入情報登録ボタン）
		Call ZZ00_Com.com_initSSCommand(btnStcReg, 401, "仕入情報を登録します。")
		'仕入情報削除ボタン
		Call ZZ00_Com.com_initSSCommand(btnStcDel, 403, "仕入情報を削除します。")
		'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 9, "メニューへ戻ります。")
		
		'**** << 2003/12/11 NAGAI-EDIT-START (VER 3.00) >> ****
		Call ZZ00_Com.com_initSSCommand(btnCstSelect, 3005, "お客様を選択します。")
		'**** << 2003/12/11 NAGAI-EDIT-START (VER 3.00) >> ****
		
		'** 新規・クリアボタンについては、新規画面表示処理、修正画面表示処理にて行う
		
		If Err.Number <> 0 Then
			'エラーメッセージの表示
			nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
			'遷移先に在庫管理メニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
        '##修正_S 2001/12/13 橋本 他業務からの引継データがある場合の初期表示処理の切り分けを追加
		'##修正_S 2001/12/14 橋本 故障処理票IT12-031対応
		'仕入管理画面の初期設定
        If g_ArgvCstCd <> vbNullString And Len6(g_ArgvCstCd) = 11 And g_ArgvFrmHed <> vbNullString And g_ArgvFrmNo <> vbNullString Then
            '車両情報を設定
            nRet = makNewScreen_CarInf(g_ArgvFrmHed, g_ArgvFrmNo)
            If nRet <> SUCCESS Then
                '新規画面を設定
                nRet = makNewScreen()
                If nRet <> SUCCESS Then
                    'エラーメッセージの表示
                    nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                    '遷移先に在庫管理メニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            End If
            '保証IDを設定
            nRet = makNewScreen_HsyoId(g_ArgvFrmHed, g_ArgvFrmNo)
            If nRet <> SUCCESS Then
                '新規画面を設定
                nRet = makNewScreen()
                If nRet <> SUCCESS Then
                    'エラーメッセージの表示
                    nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                    '遷移先に在庫管理メニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            End If
            '変更前データクリア処理を呼び出す。
            Call setClrDataChg()
        ElseIf g_ArgvBsnCd <> vbNullString And Len6(g_ArgvBsnCd) = 10 Then
            '商談の希望車の情報を設定
            nRet = makNewScreen_BsnInf(g_ArgvBsnCd)
            If nRet <> SUCCESS Then
                '新規画面を設定
                nRet = makNewScreen()
                If nRet <> SUCCESS Then
                    'エラーメッセージの表示
                    nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                    '遷移先に在庫管理メニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            End If
            '保証IDを設定
            nRet = makNewScreen_HsyoId(imtxtText(4).Text, imtxtText(5).Text)
            If nRet <> SUCCESS Then
                '新規画面を設定
                nRet = makNewScreen()
                If nRet <> SUCCESS Then
                    'エラーメッセージの表示
                    nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                    '遷移先に在庫管理メニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            End If
            '********<< 2004/12/24 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
        ElseIf g_ZK02FormID = "ZK02" And g_ZK02SprstcCd <> vbNullString Then
            '在庫情報から引き継いだ仕入情報を設定
            nRet = makNewScreen_SPRSTCInf(g_ZK02SprstcCd)
            '遷移もとの画面ID(在庫検索｢ZK02｣)と仕入在庫管理番号をクリアする
            g_ZK02FormID = vbNullString
            g_ZK02SprstcCd = vbNullString
            If nRet <> SUCCESS Then
                '新規画面を設定
                nRet = makNewScreen()
                If nRet <> SUCCESS Then
                    'エラーメッセージの表示
                    nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                    '遷移先に在庫管理メニュー画面をセット
                    g_NextScreenId = "ZK31"
                    Unload6(Me)
                    Exit Sub
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            End If
            '********<< 2004/12/24 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
        Else
            '新規画面を設定
            nRet = makNewScreen()
            If nRet <> SUCCESS Then
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
                '遷移先に在庫管理メニュー画面をセット
                g_NextScreenId = "ZK31"
                Unload6(Me)
                Exit Sub
            End If
            '変更前データ取得処理を呼び出す。
            Call setBefDataChg()
        End If
		'##修正_E 2001/12/14 橋本 故障処理票IT12-031対応
		'##修正_E 2001/12/13 橋本
		
		'店舗情報マスタTBLより、消費税率を取得する
		
		'SQL文の作成
		strSQL = "SELECT csm_tax FROM MTB_STOREINF"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		'レコードセット作成処理の返り値を判定
		Select Case nRet
			Case 0 '条件に合致するデータが存在する場合
				If IsNull6(rs.Fields(0).Value) = False Then
					Tax_Rate = rs.Fields("csm_tax").Value '取得した消費税率を変数に保存
					rs.Close() 'レコードセットをクローズする
					rs = Nothing
				Else
					'取得したデータがNULLの場合
					nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
					rs.Close()
					rs = Nothing
					g_NextScreenId = "ZK31" '遷移先に在庫管理メニュー画面をセット
					Unload6(Me)
					Exit Sub
				End If
			Case Else '正常以外の場合
				'該当レコードなしの場合
				If nRet = 1 Then
					rs.Close()
					rs = Nothing
				End If
				'エラーメッセージの表示
				nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
				'遷移先に在庫管理メニュー画面をセット
				g_NextScreenId = "ZK31"
				Unload6(Me)
				Exit Sub
		End Select
		
		If Err.Number <> 0 Then
			'エラーメッセージの表示
			nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, get_ProcJpNm("ZK01"))
			'遷移先に在庫管理メニュー画面をセット
			g_NextScreenId = "ZK31"
			Unload6(Me)
			Exit Sub
		End If
		
		'自動表示のキー項目の設定
		If cboDrop(0).SelectedIndex = -1 Then
			Before_Kubun = vbNullString
		Else
			Before_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
		End If
		If cboDrop(2).SelectedIndex = -1 Then
			Before_Maker = vbNullString
		Else
			Before_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
		End If
		Before_Kishu = cboCboBox(0).Text
		Before_Type = cboCboBox(1).Text
		Before_Color = cboCboBox(2).Text
		Before_Year = cboCboBox(3).Text
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
		FormLoadFlg = NOTLOAD
		
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S /////
		'自動計算処理を呼び出す
		Call autCalc()
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E /////
		
		'/////追加 2004/01/14 江崎 Ver3.00 対応_S /////
		Call Combo_Size(Me)
		'/////追加 2004/01/14 江崎 Ver3.00 対応_E /////
		SSAT.SelectedIndex = 0
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end

    End Sub

	'--------------------------------------
	'概要
	'新規画面表示処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ ：なし
	'返値   ：SUCCESS           正常
	'       ：FAILURE           異常
	'履歴
	'       新規作成    2001/10/19
	'       修正　　    2004/12/28      SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function makNewScreen() As Short
		
		Dim nRet As Short '処理結果コード
		Dim cnt As Short 'カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'仕入情報登録ボタンにする
		Call ZZ00_Com.com_initSSCommand(btnStcReg, 401, "仕入情報を登録します。")
		'クリアボタンにする
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "入力内容をクリアします。")
		'仕入情報登録を抑止解除する
		Me.btnStcReg.Enabled = True
		'商品選択ボタンを抑止解除する
		Me.btnGdsSelect.Enabled = True
		'車両選択ボタンを抑止解除する
		Me.btnCarSelect.Enabled = True
		
		'仕入情報削除ボタンを抑止する
		Me.btnStcDel.Enabled = False
		
		'加修登録ボタンを抑止する
		Me.btnRepReg.Enabled = False
		
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		'お客様選択ボタンを抑止する
		Me.btnCstSelect.Enabled = False
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		'各入力項目をクリアする
		
		'imTextコントロールボックスのクリア
		For cnt = 0 To 9
			imtxtText(cnt).Text = ""
			'社内機種、社内タイプ、HES名、登録番号（かな）、登録番号（番号）は非活性とする
			If cnt = 0 Or cnt = 1 Or cnt = 2 Or cnt = 3 Or cnt = 8 Or cnt = 9 Then
                imtxtText(cnt).Enabled = False
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Else
				imtxtText(cnt).Enabled = True
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			End If
		Next

        ' MODIFIED yukuta start
        '保障ＩＤ
        imtxtTextGds_asrid.Text = ""
        imtxtTextGds_asrid.Enabled = True
        imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        ' MODIFIED yukuta end

		'imNumberコントロールボックスのクリア
		'排気量、走行距離の初期値はNULL、金額は0とする
        imnumNumber(0).Text = ""
		imnumNumber(0).Enabled = True
		imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		'走行距離は非活性とする
        imnumNumber(1).Text = ""
		imnumNumber(1).Enabled = False
        imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		
		For cnt = 2 To 8
			imnumNumber(cnt).Value = 0
			If cnt = 3 Or cnt = 4 Or cnt = 6 Or cnt = 7 Then
				imnumNumber(cnt).Enabled = False
                imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Else
				imnumNumber(cnt).Enabled = True
				imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			End If
		Next
		
		'imDateコントロールボックスのクリア
		For cnt = 0 To 2
            imdateDate(cnt).Text = "____/__/__"
			imdateDate(cnt).Enabled = True
			imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		Next
		'初年度登録年月日、登録年月日、車検期限、自賠責期限は非活性とする
		For cnt = 3 To 6
            imdateDate(cnt).Text = "____/__/__"
			imdateDate(cnt).Enabled = False
            imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		Next
		
		'仕入年月日にシステム日付を設定
		Me.imdateDate(0).Value = Format6(Now, "YYYY/MM/DD")
		
		'新規画面コンボ作成処理を呼び出す
		nRet = makCboNewScreen()
		
		If nRet <> SUCCESS Then
			Return nRet
		End If
		
		'xCombo、xDropの抑止を解除
		'xCombo
		For cnt = 0 To 3
            cboCboBox(cnt).Enabled = True
            ' MODIFIED tada start
			cboCboBox(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(cnt).KillClickFocus = False
            ' MODIFIED tada end
		Next
		
		'xDrop
		For cnt = 0 To 5
            cboDrop(cnt).Enabled = True
            ' MODIFIED tada start
            cboDrop(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(cnt).KillClickFocus = False
            ' MODIFIED tada start
		Next
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
		'登録番号（地区）を非活性とする
        cboCboBox(4).Enabled = False
        ' MODIFIED tada start
        cboCboBox(4).FlatStyle = FlatStyle.Flat
        'TODO:cboCboBox(4).KillClickFocus = True
        ' MODIFIED tada end
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'オプションボタンの初期値設定
        Me.optBuyingDiv(0).Enabled = True '仕入区分（買取を活性化）
        Me.optBuyingDiv(1).Enabled = True '仕入区分（委託を活性化）
        Me.optBuyingDiv(2).Enabled = False '仕入区分（下取を非活性化）
        Me.optBuyingDiv(0).Value = True '仕入区分（買取を選択）

        Me.optTaxDiv(0).Enabled = True '税区分（税込を活性化）
        Me.optTaxDiv(1).Enabled = True '税区分（税抜を活性化）
        '*****追加_S 2001/12/11 橋本
        Me.optTaxDiv(2).Enabled = True '税区分（非課税を活性化）
        '*****追加_E 2001/12/11 橋本
        Me.optTaxDiv(1).Value = True '税区分（税抜を選択）

        Me.optUsedDiv(0).Enabled = True '新中区分（新車を活性化）
        Me.optUsedDiv(1).Enabled = True '新中区分（中古車を活性化）
        Me.optUsedDiv(0).Value = True '新中区分（新車を選択）

        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        Label_stdprc.Caption = "標準小売価格(税抜)*" '標準小売価格(税抜)を入力必須にする
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '最終更新日時受け渡し用構造体のクリア
        g_ZkLstUpd.lstupd_carinf = ""
        g_ZkLstUpd.lstupd_stockinf = ""

        '自動表示のキー項目のクリア
        Before_Kubun = vbNullString
        Before_Maker = vbNullString
        Before_Kishu = cboCboBox(0).Text
        Before_Type = cboCboBox(1).Text
        Before_Color = cboCboBox(2).Text
        Before_Year = cboCboBox(3).Text

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        optShiiresaki(0).Enabled = True '仕入先区分（「仕入先」を活性化）
        optShiiresaki(1).Enabled = True '仕入先区分（「お客様」を活性化）
        optShiiresaki(0).Value = True '仕入先区分は「仕入先」を選択
        imtxtCust.Text = "" 'お客様名はクリア
        imtxtCustCd.Text = "" 'お客様コードはクリア
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        Me.optBuyingDiv(0).SetFocus()

        '処理結果にSUCCESSを設定する
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '新規画面コンボ作成処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：SUCCESS           正常
    '       ：FAILURE           異常
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Function makCboNewScreen() As Short

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '処理結果をFAILUREで初期化する
        makCboNewScreen = FAILURE

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        'xComboオブジェクトの設定（クリア）
        '初期はリストの設定なし。オペレーション時に絞込みでデータをセットする。
        For cnt = 0 To 4
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
            cboCboBox(cnt).Text = ""
        Next

        For cnt = 0 To 5
            cboDrop(cnt).Items.Clear()
        Next

        '登録番号（地区）設定
        nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'xDropオブジェクトの設定
        '（在庫共通）コンボボックス作成処理を呼び出し、全て削除データなしでデータを設定する。
        For cnt = 0 To 5
            ' MODIFIED tada
            cboDrop(cnt).Items.Clear()
            Select Case cnt
                Case 0 '商品区分
                    nRet = ZK_makCboGdsType(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                Case 1 '仕入先
                    nRet = ZK_makCboSpr(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                Case 2 'メーカー
                    nRet = ZK_makCboMaker(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                Case 3 '自店カテゴリ
                    nRet = ZK_makCboShopCtg(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                Case 4 'カタログカテゴリ
                    nRet = ZK_makCboCatCtg(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                Case 5 '置場所
                    nRet = ZK_makCboWh(cboDrop(cnt), enumCboDelData.enumCboDelData_NASI)
                    If nRet <> SUCCESS Then
                        Exit Function
                    End If
                    '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                    '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            End Select
        Next

        '処理結果にSUCCESSを設定する
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '変更前データ取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub setBefDataChg()

        Dim cntArrey As Short 'カウンタ
        Dim cntCtrl As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'BeforeChgArrey(1～10）…imTextコントロールのtextプロパティ値
        'BeforeChgArrey(11～14,37）…xComboコントロールのtextプロパティ値
        'BeforeChgArrey(15～23）…imNumberコントロールのtextプロパティ値
        'BeforeChgArrey(24～30）…imDateコントロールのtextプロパティ値
        'BeforeChgArrey(31～36）…xDropコントロールのtextプロパティ値
        'BeforeChgArrey(38～40）…オプションボタンコントロールのvalue値
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        'BeforeChgArrey(41）…仕入先区分のvalue値
        'BeforeChgArrey(42）…imTxtCstCdのtextプロパティ値
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        'imTextコントロールのtextプロパティ値を取得
        cntArrey = 1
        For cntCtrl = 0 To 9
            BeforeChgArrey(cntArrey) = Me.imtxtText(cntCtrl).Text
            cntArrey += 1
        Next

        'xComboコントロールのtextプロパティ値を取得
        cntArrey = 11
        For cntCtrl = 0 To 3
            BeforeChgArrey(cntArrey) = Me.cboCboBox(cntCtrl).Text
            cntArrey += 1
        Next

        'imNumberコントロールの値を取得
        'modified yukuta DBNullの評価方法変更
        If Me.imnumNumber(0).Text = vbNullString Or IsDBNull(Me.imnumNumber(0).Value) Then
            BeforeChgArrey(15) = vbNullString
        Else
            BeforeChgArrey(15) = Me.imnumNumber(0).Value
        End If

        'modified yukuta DBNullの評価方法変更
        If Me.imnumNumber(1).Text = vbNullString Or IsDBNull(Me.imnumNumber(1).Value) Then
            BeforeChgArrey(16) = vbNullString
        Else
            BeforeChgArrey(16) = Me.imnumNumber(1).Value
        End If

        cntArrey = 17
        For cntCtrl = 2 To 8
            'modified yukuta DBNullの評価方法変更
            If Me.imnumNumber(cntCtrl).Text = vbNullString Or IsDBNull(Me.imnumNumber(cntCtrl).Value) Then
                BeforeChgArrey(cntArrey) = 0
            Else
                BeforeChgArrey(cntArrey) = Me.imnumNumber(cntCtrl).Value
            End If
            cntArrey += 1
        Next

        'imDateコントロールのtextプロパティ値を取得
        cntArrey = 24
        For cntCtrl = 0 To 6
            BeforeChgArrey(cntArrey) = Me.imdateDate(cntCtrl).Text
            cntArrey += 1
        Next

        'xDropコントロールの値を取得
        cntArrey = 31
        For cntCtrl = 0 To 5
            Select Case cntCtrl
                Case 0, 1, 2, 5
                    If Me.cboDrop(cntCtrl).SelectedIndex = -1 Or Me.cboDrop(cntCtrl).Text = vbNullString Then
                        BeforeChgArrey(cntArrey) = vbNullString
                    Else
                        BeforeChgArrey(cntArrey) = Me.cboDrop(cntCtrl).Tag(Me.cboDrop(cntCtrl).SelectedIndex)
                    End If
                    cntArrey += 1
            End Select
        Next

        If Me.cboDrop(3).SelectedIndex = -1 Or Me.cboDrop(3).Text = vbNullString Then
            BeforeChgArrey(35) = vbNullString
        Else
            BeforeChgArrey(35) = m_StrCtgcd(Me.cboDrop(3).SelectedIndex + 1)
        End If

        If Me.cboDrop(4).SelectedIndex = -1 Or Me.cboDrop(4).Text = vbNullString Then
            BeforeChgArrey(36) = vbNullString
        Else
            BeforeChgArrey(36) = m_ClgCtgcd(Me.cboDrop(4).SelectedIndex + 1)
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        If Me.cboCboBox(4).SelectedIndex = -1 Or Me.cboCboBox(4).Text = vbNullString Then
            BeforeChgArrey(37) = vbNullString
        Else
            BeforeChgArrey(37) = Me.cboCboBox(4).Text
        End If
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'オプションボタンコントロールのvalue値を取得
        If Me.optBuyingDiv(0).Value = True Then
            BeforeChgArrey(38) = "0"
        ElseIf Me.optBuyingDiv(1).Value = True Then
            BeforeChgArrey(38) = "1"
        Else
            BeforeChgArrey(38) = "2"
        End If

        If Me.optUsedDiv(0).Value = True Then
            BeforeChgArrey(39) = "0"
        Else
            BeforeChgArrey(39) = "1"
        End If

        If Me.optTaxDiv(0).Value = True Then
            BeforeChgArrey(40) = "0"
        ElseIf Me.optTaxDiv(1).Value = True Then
            BeforeChgArrey(40) = "1"
        Else
            BeforeChgArrey(40) = "2"
        End If

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        If Me.optShiiresaki(0).Value = True Then
            BeforeChgArrey(41) = "0"
        Else
            BeforeChgArrey(41) = "1"
        End If

        BeforeChgArrey(42) = imtxtCustCd.Text
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

    End Sub

    '--------------------------------------
    '概要
    '変更前データクリア処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：なし
    '履歴
    '       新規作成    2001/11/05
    '--------------------------------------
    Private Sub setClrDataChg()

        Dim cntArrey As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'BeforeChgArrey(1～10）…imTextコントロール
        'BeforeChgArrey(11～14）…xComboコントロール
        'BeforeChgArrey(15～23）…imNumberコントロール
        'BeforeChgArrey(24～30）…imDateコントロール
        'BeforeChgArrey(31～37）…xDropコントロール
        'BeforeChgArrey(38～40）…オプションボタンコントロール
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        'BeforeChgArrey(41）…仕入先区分のvalue値
        'BeforeChgArrey(42）…imTxtCstCdのtextプロパティ値
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        For cntArrey = 1 To 42
            BeforeChgArrey(cntArrey) = ""
        Next

    End Sub

    '--------------------------------------
    '概要
    '変更後データ取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub setAftDataChg()

        Dim cntArrey As Short 'カウンタ
        Dim cntCtrl As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'AfterChgArrey(1～10）…imTextコントロールのtextプロパティ値
        'AfterChgArrey(11～14,37）…xComboコントロールのtextプロパティ値
        'AfterChgArrey(15～23）…imNumberコントロールのtextプロパティ値
        'AfterChgArrey(24～30）…imDateコントロールのtextプロパティ値
        'AfterChgArrey(31～36）…xDropコントロールのtextプロパティ値
        'AfterChgArrey(38～40）…オプションボタンコントロールのvalue値
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        'BeforeChgArrey(41）…仕入先区分のvalue値
        'BeforeChgArrey(42）…imTxtCstCdのtextプロパティ値
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        'imTextコントロールのtextプロパティ値を取得
        cntArrey = 1
        For cntCtrl = 0 To 9
            AfterChgArrey(cntArrey) = Me.imtxtText(cntCtrl).Text
            cntArrey += 1
        Next

        'xComboコントロールのtextプロパティ値を取得
        cntArrey = 11
        For cntCtrl = 0 To 3
            AfterChgArrey(cntArrey) = Me.cboCboBox(cntCtrl).Text
            cntArrey += 1
        Next

        'imNumberコントロールの値を取得
        'modified yukuta DBNullの評価方法変更
        If Me.imnumNumber(0).Text = vbNullString Or IsDBNull(Me.imnumNumber(0).Value) Then
            AfterChgArrey(15) = vbNullString
        Else
            AfterChgArrey(15) = Me.imnumNumber(0).Value
        End If

        'modified yukuta DBNullの評価方法変更
        If Me.imnumNumber(1).Text = vbNullString Or IsDBNull(Me.imnumNumber(1).Value) Then
            AfterChgArrey(16) = vbNullString
        Else
            AfterChgArrey(16) = Me.imnumNumber(1).Value
        End If

        cntArrey = 17
        For cntCtrl = 2 To 8
            'modified yukuta DBNullの評価方法変更
            If Me.imnumNumber(cntCtrl).Text = vbNullString Or IsDBNull(Me.imnumNumber(cntCtrl).Value) Then
                AfterChgArrey(cntArrey) = 0
            Else
                AfterChgArrey(cntArrey) = Me.imnumNumber(cntCtrl).Value
            End If
            cntArrey += 1
        Next

        'imDateコントロールのtextプロパティ値を取得
        cntArrey = 24
        For cntCtrl = 0 To 6
            AfterChgArrey(cntArrey) = Me.imdateDate(cntCtrl).Text
            cntArrey += 1
        Next

        'xDropコントロールの値を取得
        cntArrey = 31
        For cntCtrl = 0 To 5
            Select Case cntCtrl
                Case 0, 1, 2, 5
                    If Me.cboDrop(cntCtrl).SelectedIndex = -1 Or Me.cboDrop(cntCtrl).Text = vbNullString Then
                        AfterChgArrey(cntArrey) = vbNullString
                    Else
                        AfterChgArrey(cntArrey) = Me.cboDrop(cntCtrl).Tag(Me.cboDrop(cntCtrl).SelectedIndex)
                    End If
                    cntArrey += 1
            End Select
        Next

        If Me.cboDrop(3).SelectedIndex = -1 Or Me.cboDrop(3).Text = vbNullString Then
            AfterChgArrey(35) = vbNullString
        Else
            AfterChgArrey(35) = m_StrCtgcd(Me.cboDrop(3).SelectedIndex + 1)
        End If

        If Me.cboDrop(4).SelectedIndex = -1 Or Me.cboDrop(4).Text = vbNullString Then
            AfterChgArrey(36) = vbNullString
        Else
            AfterChgArrey(36) = m_ClgCtgcd(Me.cboDrop(4).SelectedIndex + 1)
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        If Me.cboCboBox(4).SelectedIndex = -1 Or Me.cboCboBox(4).Text = vbNullString Then
            AfterChgArrey(37) = vbNullString
        Else
            AfterChgArrey(37) = Me.cboCboBox(4).Text
        End If
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'オプションボタンコントロールのvalue値を取得
        If Me.optBuyingDiv(0).Value = True Then
            AfterChgArrey(38) = "0"
        ElseIf Me.optBuyingDiv(1).Value = True Then
            AfterChgArrey(38) = "1"
        Else
            AfterChgArrey(38) = "2"
        End If

        If Me.optUsedDiv(0).Value = True Then
            AfterChgArrey(39) = "0"
        Else
            AfterChgArrey(39) = "1"
        End If

        If Me.optTaxDiv(0).Value = True Then
            AfterChgArrey(40) = "0"
        ElseIf Me.optTaxDiv(1).Value = True Then
            AfterChgArrey(40) = "1"
        Else
            AfterChgArrey(40) = "2"
        End If

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        If Me.optShiiresaki(0).Value = True Then
            AfterChgArrey(41) = "0"
        Else
            AfterChgArrey(41) = "1"
        End If

        AfterChgArrey(42) = imtxtCustCd.Text
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

    End Sub

    '--------------------------------------
    '概要
    '変更データ比較処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：なし
    '返値   ：比較結果（CHG_NASI：変更なし、CHG_ARI：変更あり）
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Function cmpDataChg() As Short

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '比較結果を変更なしで初期化
        cmpDataChg = CHG_NASI

        '変更後データ取得処理を呼び出す
        Call setAftDataChg()

        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        For cnt = 1 To 42
            If StrComp(AfterChgArrey(cnt), BeforeChgArrey(cnt), CompareMethod.Binary) <> 0 Then
                cmpDataChg = CHG_ARI
                Exit For
            End If
        Next
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

    End Function

    '--------------------------------------
    '概要
    '画面遷移確認メッセージ表示処理
    'メニューボタン、メニューへ戻るボタン、×ボタンがクリックされた時の確認メッセージ表示処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ ：NextScreenNm ,I,　遷移先画面名
    '返値   ：画面遷移の可否（vbOk：遷移する、vbCancel：遷移しない）
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Function askMoveNext(ByRef NextScreenNm As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン

        On Error Resume Next
        Err.Clear()

        '変更データ比較処理を呼び出す
        nRet = cmpDataChg()

        '変更ありの場合
        If nRet = CHG_ARI Then
            '確認メッセージを表示する
            nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, NextScreenNm)

            If RetErrBtn = MsgBoxResult.Cancel Then
                Return MsgBoxResult.Cancel
            End If
        End If

        '変更なしの場合、または確認ＯＫの場合、遷移可を返り値に設定する
        Return MsgBoxResult.Ok

    End Function

    '--------------------------------------
    '概要
    'メニューボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, コントロール配列のインデックス
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/23
    '--------------------------------------
    Private Sub btnAplMenu_Click(ByRef Index As Short)

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim AplID As String = "" 'クリックされたボタンの業務ＩＤ受け取り用
        Dim NextScreenNm As String = "" '遷移先画面日本語名

        On Error Resume Next
        Err.Clear()

        '（共通）メニューボタン押下処理を呼び出す
        nRet = ZZ00_Com.com_MenuBtnClick(btnAplMenu, "ZK01", Index, AplID)

        'システムエラーメッセージを表示し、処理を終了する（仕入管理画面に戻る）
        If nRet <> SUCCESS Then
            ErrMod = "btnAplMenu_Click.ZZ00_Com.com_MenuBtnClick"
            ErrNum = CStr(Err.Number)
            ErrDes = Err.Description
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            Exit Sub
        End If

        '矢印ボタンがクリックされた場合はここで処理を抜ける。
        If Index = 0 Or Index = 1 Then
            Exit Sub
        End If

        'クリックされた業務名を取得し、画面遷移確認メッセージ表示処理を呼び出す
        nRet = askMoveNext(get_ProcJpNm(AplID))

        '遷移不可の場合、処理を抜ける
        If nRet <> MsgBoxResult.Ok Then
            Exit Sub
        End If

        '遷移先業務の規制をチェックする
        '（共通）業務起動チェック関数を呼び出す
        nRet = ZZ00_Com.com_chkAplExec(SysDb, WorkDb, AplID, Myhwnd)

        '認証結果がＯＫ以外の場合
        If nRet <> SUCCESS Then
            '認証失敗のメッセージを表示し、処理を終了する。
            nRet = ZZ00_Com.com_showMessage("K000E15", Myhwnd, RetErrBtn)
            Exit Sub
        End If

        '遷移先画面ＩＤをグローバル変数にセット
        g_NextScreenId = AplID

        '##修正_S 2001/12/15 橋本 故障処理票IT12-038、058対応

        Select Case AplID
            '製品商談
            Case "SH01"
                If g_ArgvPreFrmId <> vbNullString Then
                    '前画面に戻る場合
                    nRet = ZZ00_Com.com_SetARGVEx(WorkDb, gPrevFrmID, "ZK01", AplID, RESTSTED, gPrevFrmData, "", imtxtText(4).Text, imtxtText(5).Text, "", "", "", imtxtText(0).Text)
                Else
                    nRet = ZZ00_Com.com_SetARGVEx(WorkDb, "", "ZK01", AplID, RESTSTED, gPrevFrmData)
                End If
                'お客様情報登録
            Case "KJ01"
                If (g_ArgvPreFrmId <> vbNullString) And (imtxtCust.Text = vbNullString) Then
                    '前画面に戻る場合
                    nRet = ZZ00_Com.com_SetARGVEx(WorkDb, gPrevFrmID, "ZK01", AplID, RESTSTED, gPrevFrmData, imtxtCustCd.Text, imtxtText(4).Text, imtxtText(5).Text)
                Else
                    '/////修正 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
                    nRet = ZZ00_Com.com_SetARGVEx(WorkDb, "", "ZK01", AplID, RESTSTED, gPrevFrmData, imtxtCustCd.Text)
                    '/////修正 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
                End If
            Case Else
        End Select

        '##修正_E 2001/12/15 橋本 故障処理票IT12-038、058対応

        If nRet <> 0 Then
            '遷移先画面ＩＤにメインメニューをセットする
            g_NextScreenId = "MN02"
            '終了コードを設定する
            iExitCode = genumExitCode.genumExitCode_SetArgvNG
        End If

        DoEvents6()
        Unload6(Me)

    End Sub

    '--------------------------------------
    '概要
    '新規ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub btnNewRec_Click() Handles btnNewRec.Click

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '確認メッセージを表示する
        nRet = ZZ00_Com.com_showMessage("ZK01Q24", Myhwnd, RetErrBtn)

        'キャンセルされた場合、画面表示はそのままで処理を抜ける
        If RetErrBtn = MsgBoxResult.Cancel Then
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '新規画面表示処理を呼び出す。
        nRet = makNewScreen()

        'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
        If nRet <> SUCCESS Then
            ErrMod = "btnNewRec_Click.makNewScreen"
            ErrNum = CStr(Err.Number)
            ErrDes = "新規画面表示失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '変更前データ取得処理を呼び出す。
        Call setBefDataChg()

        '仕入管理画面抑止を解除する
        Me.Enabled = True

    End Sub

    '--------------------------------------
    '概要
    'ハードコピーアイコンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub btnHdCopy_Click() Handles btnHdCopy.Click

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '共通ハードコピー関数呼出
        nRet = ZZ00_Com.com_prtScreenImage

    End Sub

    '--------------------------------------
    '概要
    '仕入区分クリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, クリックされたオプションボタンのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub optBuyingDiv_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '「下取」が選択されている場合
        If optBuyingDiv(2).Value = True Then
            '新中区分を「中古車」が選択された状態にする
            optUsedDiv(1).Value = True
            '「新車」は選択不可にする
            optUsedDiv(0).Enabled = False
        Else
            '「新車」を選択可にする
            optUsedDiv(0).Enabled = True
        End If

        '*****追加_S 2001/12/11 橋本
        '「委託」が選択されている場合
        If optBuyingDiv(1).Value = True Then
            '仕入年月日をクリアし、使用不可にする
            imdateDate(0).Text = "____/__/__"
            imdateDate(0).Enabled = False
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Label_sprdate.Caption = "仕入年月日"
            '入庫年月日を入力必須にする
            Label_whdate.Caption = "入庫年月日*"
        Else
            '仕入年月日にシステム日付を表示し、使用可にする
            imdateDate(0).Value = Format6(Now, "YYYY/MM/DD")
            imdateDate(0).Enabled = True
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Label_sprdate.Caption = "仕入年月日*"
            '入庫年月日を未入力可にする
            Label_whdate.Caption = "入庫年月日"
        End If
        '*****追加_S 2001/12/11 橋本

        '***「下取」以外が選択された場合、新中区分は変更しない。

    End Sub

    '**** << 2003/12/11 NAGAI-EDIT-START (VER 3.00) >> ****
    Private Sub optShiiresaki_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '/////追加 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
        Select Case True
            Case optShiiresaki(0).Value
                Label(4).Caption = "仕入先*"
                Label(5).Caption = "お客様名"
            Case optShiiresaki(1).Value
                Label(4).Caption = "仕入先"
                Label(5).Caption = "お客様名*"
        End Select
        Frame(0).Refresh()
        '/////追加 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////

        '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_S /////
        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If
        '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_E /////

        Select Case Index

            Case 0
                With cboDrop(1)
                    .Enabled = True
                    ' MODIFIED tada start
                    .FlatStyle = FlatStyle.Standard
					' MODIFIED tada end
                End With
                btnCstSelect.Enabled = False
                Label(4).Caption = "仕入先*"
                Label(5).Caption = "お客様名"
                '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_S /////
                If optUsedDiv(0).Enabled = True Then
                    optUsedDiv(0).Value = True
                End If
                '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_E /////
            Case 1
                With cboDrop(1)
                    .Enabled = False
                    ' MODIFIED tada start
                    .FlatStyle = FlatStyle.Flat
                    'TODO:.KillClickFocus = True
                    ' MODIFIED tada end
                End With
                btnCstSelect.Enabled = True
                Label(4).Caption = "仕入先"
                Label(5).Caption = "お客様名*"
                '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_S /////
                If optUsedDiv(1).Enabled = True Then
                    optUsedDiv(1).Value = True
                End If
                '/////修正 2004/03/15 江崎 Ver3.00 HMJ要望 対応_E /////
        End Select

    End Sub

    '**** << 2003/12/11 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '新中区分クリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, クリックされたオプションボタンのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '       修正　　    2004/12/28    SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Sub optUsedDiv_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '「新車」が選択されている場合
        If optUsedDiv(0).Value = True Then
            '仕入区分の「下取」を選択不可にする
            optBuyingDiv(2).Enabled = False
            '登録地区情報を使用不可にする
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = False
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxtText(9).Enabled = False
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '車検期限情報を使用不可にする
            imdateDate(5).Enabled = False
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '初年度登録年月日情報を使用不可にする
            imdateDate(3).Enabled = False
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '自賠責期限年月日情報を使用不可にする
            imdateDate(6).Enabled = False
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '登録年月日情報を使用不可にする
            imdateDate(4).Enabled = False
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '走行距離情報を使用不可にする
            imnumNumber(1).Enabled = False
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '        '標準小売価格を入力必須にする
            '標準小売価格(税抜)を入力必須にする
            Label_stdprc.Caption = "標準小売価格(税抜)*"
            '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '*****追加_S 2001/12/11 橋本
            '税区分のデフォルト値を「税抜」にする
            optTaxDiv(1).Value = True
            '完検証有効期限情報を使用可にする
            imdateDate(1).Enabled = True
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '*****追加_E 2001/12/11 橋本
        Else
            '仕入区分の「下取」を選択可にする
            optBuyingDiv(2).Enabled = True
            '登録地区情報を使用可にする
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = True
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxtText(9).Enabled = True
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '車検期限情報を使用可にする
            imdateDate(5).Enabled = True
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '初年度登録年月日情報を使用可にする
            imdateDate(3).Enabled = True
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '自賠責期限年月日情報を使用可にする
            imdateDate(6).Enabled = True
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '登録年月日情報を使用可にする
            imdateDate(4).Enabled = True
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '走行距離情報を使用可にする
            imnumNumber(1).Enabled = True
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '        '標準小売価格を未入力可にする
            '        Label_stdprc.Caption = "標準小売価格"
            '標準小売価格(税抜)を未入力可にする
            Label_stdprc.Caption = "標準小売価格(税抜)"
            '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '*****追加_S 2001/12/11 橋本
            '税区分のデフォルト値を「税込」にする
            optTaxDiv(0).Value = True
            '完検証有効期限情報を使用不可にする
            imdateDate(1).Enabled = False
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '*****追加_E 2001/12/11 橋本
        End If

    End Sub

    '--------------------------------------
    '概要
    '商品選択ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub btnGdsSelect_Click() Handles btnGdsSelect.Click

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim ClassOBJ As Object = Nothing 'クラスオブジェクト
        Dim GetGdsCd As String = "" '商品選択画面から返される商品コード受け取り用

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '共通関数クラスオブジェクトの生成
        ' MODIFIED nagano START
        ' TODO: ClassOBJ = CreateObject6("HITOSSUB.sh05001")
        asmCom = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassOBJ = asmCom.CreateInstance("hitossub.Sh05001")
        ' MODIFIED nagano END

        'クラスオブジェクトの生成に失敗した場合
        If Err.Number <> 0 Then
            'エラーメッセージの表示
            nRet = ZZ00_Com.com_showMessage("K000E26", Myhwnd, RetErrBtn, "商品選択")
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Exit Sub '処理を終了する
        End If

        '（共通画面）商品選択画面のパラメータ引継関数を呼び出す
        nRet = ClassOBJ.SH05_FormOpen(ZZ00_Com, SysDb, WorkDb, "ZK01", "", "", "", "", "")

        '（共通画面）商品選択画面表示が失敗した場合
        If nRet <> SUCCESS Then
            ClassOBJ = Nothing '共通関数クラスオブジェクトの解放
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        'プロパティより商品コードを取得
        GetGdsCd = ClassOBJ.o_Syohin_cd

        '共通関数クラスオブジェクトの解放
        ClassOBJ = Nothing

        '商品選択画面からデータが引き継がれなかった場合、画面表示はそのままで処理を終了する
        If Len6(GetGdsCd) = 0 Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '商品選択データ表示処理を呼び出す
        nRet = dspGdsSelect(GetGdsCd)

        If nRet <> SUCCESS Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '仕入管理画面の抑止解除
        Me.Enabled = True

        '自動計算処理を呼び出す
        Call autCalc()

        '自動表示のキー項目の設定
        If cboDrop(0).SelectedIndex = -1 Then
            Before_Kubun = vbNullString
        Else
            Before_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
        End If
        If cboDrop(2).SelectedIndex = -1 Then
            Before_Maker = vbNullString
        Else
            Before_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
        End If
        Before_Kishu = cboCboBox(0).Text
        Before_Type = cboCboBox(1).Text
        Before_Color = cboCboBox(2).Text
        Before_Year = cboCboBox(3).Text

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    '商品選択データ表示処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：GetGdsCd        ,I, 商品コード
    '返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Function dspGdsSelect(ByRef GetGdsCd As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim WkString As String = "" '作業用領域（String用）
        Dim WkMsg As String = "" 'メッセージボックス出力用文字列編集領域

        On Error Resume Next
        Err.Clear()

        'パラメータの商品コードをキーに、商品情報TBLから商品情報を検索する。
        'SQL文の作成
        strSQL = "SELECT gds_typecd,maker_cd,store_ctgcd,cat_ctgcd,"
        strSQL &= "gds_model,gds_type,gds_clr,gds_year,hm_model,"
        strSQL &= "hm_type,hm_hes,gds_frmhed,gds_enghed,gds_ted,"
        strSQL &= "std_wsprc,std_prc "
        strSQL &= "FROM MTB_GDSINF "
        strSQL = strSQL & "WHERE gds_cd = " & GetGdsCd

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '引継ぎ情報取得失敗
                nRet = ZZ00_Com.com_showMessage("K000E23", Myhwnd, RetErrBtn)
                rs.Close()
                rs = Nothing
                Return FAILURE
                '       Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合（システムエラーとし、画面遷移ボタン以外を抑止する）
                ErrMod = "btnGdsSelect_Click.dspGdsSelect"
                ErrNum = CStr(Err.Number)
                ErrDes = "商品情報取得失敗"
                nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
                'システムエラー用画面抑止処理を呼び出す
                Call set_ContEnable()
                Return FAILURE
        End Select

        '商品選択画面からの引継データと画面上の入力項目を比較する
        nRet = cmpSelectDataGds(rs)

        If nRet = CHG_ARI Then

        ElseIf nRet = CHG_NASI Then
            '##修正_S 2001/12/15 橋本
            '新中区分が「中古」の場合は、仕入価格と標準小売価格をクリアする
            If optUsedDiv(1).Value = True Then
                imnumNumber(2).Value = 0
                imnumNumber(8).Value = 0
            End If
            '##修正_E 2001/12/15 橋本
            Me.Enabled = True
            Exit Function
        End If

        '元の画面が空白であった場合、もしくは確認メッセージで「はい」が選択された場合
        '商品情報マスタより取得したデータを仕入管理画面に表示する。

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '商品選択画面コンボ作成処理を呼び出す
        nRet = makCboGdsSelect(rs)

        If nRet <> SUCCESS Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "btnGdsSelect_Click.makCboGdsSelect"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            rs.Close()
            rs = Nothing
            Return FAILURE
        End If

        'コンボ以外のデータを仕入管理画面に反映する
        '変更のあった項目のみ画面に上書きする

        '社内機種
        If IsNull6(rs.Fields("hm_model").Value) = False Then
            WkString = rs.Fields("hm_model").Value
        Else
            WkString = ""
        End If
        If StrComp(imtxtText(1).Text, WkString, CompareMethod.Binary) <> 0 Then
            imtxtText(1).Text = WkString
        End If

        '社内タイプ
        If IsNull6(rs.Fields("hm_type").Value) = False Then
            WkString = rs.Fields("hm_type").Value
        Else
            WkString = ""
        End If
        If StrComp(imtxtText(2).Text, WkString, CompareMethod.Binary) <> 0 Then
            imtxtText(2).Text = WkString
        End If

        'HES名
        If IsNull6(rs.Fields("hm_hes").Value) = False Then
            WkString = rs.Fields("hm_hes").Value
        Else
            WkString = ""
        End If
        If StrComp(imtxtText(3).Text, WkString, CompareMethod.Binary) <> 0 Then
            imtxtText(3).Text = WkString
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_frmhed").Value) = False Then
            WkString = rs.Fields("gds_frmhed").Value
        Else
            WkString = ""
        End If
        If StrComp(imtxtText(4).Text, WkString, CompareMethod.Binary) <> 0 Then
            imtxtText(4).Text = WkString
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_enghed").Value) = False Then
            WkString = rs.Fields("gds_enghed").Value
        Else
            WkString = ""
        End If
        If StrComp(imtxtText(6).Text, WkString, CompareMethod.Binary) <> 0 Then
            imtxtText(6).Text = WkString
        End If

        '排気量
        If IsNull6(rs.Fields("gds_ted").Value) = False Then
            WkString = rs.Fields("gds_ted").Value
        Else
            WkString = ""
        End If
        If imnumNumber(0).Value Is Nothing Then
            If Len6(WkString) <> 0 Then
                imnumNumber(0).Value = CInt(WkString)
            End If
        Else
            If Len6(WkString) = 0 Then
                imnumNumber(0).Text = WkString
            Else
                imnumNumber(0).Value = CInt(WkString)
            End If
        End If

        '以下は新中区分が「新車」の場合のみ反映する
        If optUsedDiv(0).Value = True Then
            '仕入価格
            If IsNull6(rs.Fields("std_wsprc").Value) = False Then
                WkString = rs.Fields("std_wsprc").Value
            Else
                WkString = 0
            End If
            If imnumNumber(2).Value <> CInt(WkString) Then
                imnumNumber(2).Value = CInt(WkString)
            End If

            '標準小売価格
            If IsNull6(rs.Fields("std_prc").Value) = False Then
                WkString = rs.Fields("std_prc").Value
            Else
                WkString = 0
            End If
            If imnumNumber(8).Value <> CInt(WkString) Then
                imnumNumber(8).Value = CInt(WkString)
            End If
        Else
            '##修正_S 2001/12/15 橋本
            '仕入価格
            imnumNumber(2).Value = 0

            '標準小売価格
            imnumNumber(8).Value = 0
            '##修正_E 2001/12/15 橋本
        End If

        'レコードセットを開放する
        rs.Close()
        rs = Nothing

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '商品選択画面コンボ作成処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：rs            ,I, 商品情報レコードセットオブジェクト
    '返り値   ：処理結果       ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Function makCboGdsSelect(ByRef rs As ADODB.Recordset) As Short

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '処理結果をFAILUREで初期化する
        makCboGdsSelect = FAILURE

        'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next

        '手入力部分に引継ぎデータを設定する
        If IsNull6(rs.Fields("gds_model").Value) = True Then
            cboCboBox(0).Text = ""
        Else
            cboCboBox(0).Text = rs.Fields("gds_model").Value
        End If

        If IsNull6(rs.Fields("gds_type").Value) = True Then
            cboCboBox(1).Text = ""
        Else
            cboCboBox(1).Text = rs.Fields("gds_type").Value
        End If

        If IsNull6(rs.Fields("gds_clr").Value) = True Then
            cboCboBox(2).Text = ""
        Else
            cboCboBox(2).Text = rs.Fields("gds_clr").Value
        End If

        If IsNull6(rs.Fields("gds_year").Value) = True Then
            cboCboBox(3).Text = ""
        Else
            cboCboBox(3).Text = rs.Fields("gds_year").Value
        End If

        'xDropオブジェクトの設定
        '（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
        '引継ぎデータが選択された状態にする。

        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
        If IsNull6(rs.Fields("gds_typecd").Value) = False Then
            nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
        Else
            nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
        If IsNull6(rs.Fields("maker_cd").Value) = False Then
            nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("maker_cd").Value))
        Else
            nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
        If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
            nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("store_ctgcd").Value))
        Else
            nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
        If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
            nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("cat_ctgcd").Value))
        Else
            nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'xComboのリストに絞込んだ内容をセットする
        If cboDrop(2).Text <> vbNullString Then
            '（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
            nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
            '（在庫共通）タイプコンボボックス作成処理を呼び出す
            nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then

            '（在庫共通）カラーコンボボックス作成処理を呼び出す
            nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then

            '（在庫共通）年式コンボボックス作成処理を呼び出す
            nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
        End If

        'コンボボックスの文字サイズを調整する
        Call Combo_Size(Me)

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    'システムエラー用画面抑止処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub set_ContEnable()

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '各ボタンの抑止
        Me.btnNewRec.Enabled = False '新規ボタンを抑止する
        Me.btnGdsSelect.Enabled = False '商品選択ボタンを抑止する
        Me.btnCarSelect.Enabled = False '車両選択ボタンを抑止する
        Me.btnRepReg.Enabled = False '加修登録ボタンを抑止する
        Me.btnStcSearch.Enabled = False '仕入検索ボタンを抑止する
        Me.btnStcReg.Enabled = False '仕入情報登録／修正登録ボタンを抑止する
        Me.btnStcDel.Enabled = False '仕入情報削除ボタンを抑止する
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        Me.btnCstSelect.Enabled = False 'お客様選択ボタンを抑止する
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        'オプションボタンの抑止
        Me.optBuyingDiv(0).Enabled = False '仕入区分
        Me.optBuyingDiv(1).Enabled = False '仕入区分
        Me.optBuyingDiv(2).Enabled = False '仕入区分
        Me.optUsedDiv(0).Enabled = False '新中区分
        Me.optUsedDiv(1).Enabled = False '新中区分
        Me.optTaxDiv(0).Enabled = False '税区分
        Me.optTaxDiv(1).Enabled = False '税区分
        Me.optTaxDiv(2).Enabled = False '税区分

        '各入力項目の抑止
        'imTextコントロールボックスの抑止
        For cnt = 0 To 9
            imtxtText(cnt).Enabled = False
        Next

        'imNumberコントロールボックスの抑止
        For cnt = 0 To 8
            imnumNumber(cnt).Enabled = False
        Next

        'imDateコントロールボックスの抑止
        For cnt = 0 To 6
            imdateDate(cnt).Enabled = False
        Next

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        'xComboコントロールボックスの抑止
        For cnt = 0 To 4
            cboCboBox(cnt).Enabled = False
        Next

        'xDropコントロールボックスの抑止
        For cnt = 0 To 5
            cboDrop(cnt).Enabled = False
        Next
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        '変更前データ取得処理を呼び出す
        Call setBefDataChg()

    End Sub

    '--------------------------------------
    '概要
    'xDropクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, クリックされたリストのIndex値
    '         ：Cancel      ,O, コントロールがフォーカスを失うかどうかを決定する
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub cboDrop_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        Select Case Index
            Case 0
                '商品区分、もしくはメーカーが未選択の場合絞込みは行わない
                If ((cboDrop(0).SelectedIndex >= 0) And (Len6(cboDrop(0).Text)) > 0) And ((cboDrop(2).SelectedIndex >= 0) And (Len6(cboDrop(2).Text)) > 0) Then

                    'xComboオブジェクトの設定
                    '（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
                    nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
                End If

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

            Case 2
                'xComboオブジェクトの設定
                '（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
                nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

        End Select

        '***エラーが発生した場合でも、処理を続行する。

    End Sub

    '--------------------------------------
    '概要
    'コンボクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, クリックされたリストのIndex値
    '         ：Cancel      ,O, コントロールがフォーカスを失うかどうかを決定する
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/19
    '--------------------------------------
    Private Sub cboCboBox_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)

        Dim nRet As Short '処理結果コード
        Dim FrmNoHed As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰ絞込み処理用

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        'xComboオブジェクトの設定
        Select Case Index
            Case 0 '機種コンボボックスクリック時
                '（在庫共通）タイプコンボボックス作成処理を呼び出す
                nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

            Case 1 'タイプコンボボックスクリック時
                '（在庫共通）カラーコンボボックス作成処理を呼び出す
                nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

            Case 2 'カラーコンボボックスクリック時
                '（在庫共通）年式コンボボックス作成処理を呼び出す
                nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

            Case 3 '年式コンボボックスクリック時
                '入力内容が変更されていない場合は処理を終了する
                If cboCboBox(Index).Text = GotCombo(Index + 1) Then
                    Exit Sub
                End If

        End Select

        '***エラーが発生した場合でも、処理を続行する。

    End Sub

    '--------------------------------------
    '概要
    '車両選択ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub btnCarSelect_Click() Handles btnCarSelect.Click

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '車両選択画面を表示する。
        frmZK21.Show((1))

        '***車両選択画面より処理が返るのを待機

        '車両選択画面からデータが引き継がれなかった場合、画面表示はそのままで処理を終了する
        If Len6(g_CarInf.frmhed) = 0 Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Call ZK_clrCarInf() '車両情報構造体をクリアする
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '車両選択データ表示処理を呼び出す
        nRet = dspCarSelect()

        If nRet <> SUCCESS Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Call ZK_clrCarInf() '車両情報構造体をクリアする
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '車両情報TBLの最終更新日時を更新
        g_ZkLstUpd.lstupd_carinf = Format6(g_CarInf.Lastupdate, "YYYY/MM/DD hh:nn:ss")

        '車両情報構造体をクリアする
        Call ZK_clrCarInf()

        '自動表示のキー項目の設定
        If cboDrop(0).SelectedIndex = -1 Then
            Before_Kubun = vbNullString
        Else
            Before_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
        End If
        If cboDrop(2).SelectedIndex = -1 Then
            Before_Maker = vbNullString
        Else
            Before_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
        End If
        Before_Kishu = cboCboBox(0).Text
        Before_Type = cboCboBox(1).Text
        Before_Color = cboCboBox(2).Text
        Before_Year = cboCboBox(3).Text

        '仕入管理画面の設定調整
        With Me
            .Enabled = True
        End With
        DoEvents6()

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    '車両選択データ表示処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/20
    '       修正　　    2004/12/28    SAGARA Ver4.0対応(調整項目a1)
    '       修正　　    2004/12/28    SAGARA Ver4.0対応(調整項目24)
    '--------------------------------------
    Private Function dspCarSelect() As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim WkMsg As String = "" 'メッセージボックス出力用文字列編集領域
        Dim strSQL As String 'SQL文格納用
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '車両選択画面コンボ作成処理を呼び出す
        nRet = makCboCarSelect()

        If nRet <> SUCCESS Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "btnCarSelect_Click.dspGdsSelect"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            Return FAILURE
        End If

        'コンボ以外のデータを仕入管理画面に反映する
        '変更のあった項目のみ画面に上書きする

        '社内機種
        If imtxtText(1).Text <> g_CarInf.hmmodel Then
            imtxtText(1).Text = g_CarInf.hmmodel
        End If

        '社内タイプ
        If imtxtText(2).Text <> g_CarInf.hmtypenm Then
            imtxtText(2).Text = g_CarInf.hmtypenm
        End If

        'HES名
        If imtxtText(3).Text <> g_CarInf.hmhes Then
            imtxtText(3).Text = g_CarInf.hmhes
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If imtxtText(4).Text <> g_CarInf.frmhed Then
            imtxtText(4).Text = g_CarInf.frmhed
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        If imtxtText(5).Text <> g_CarInf.frmno Then
            imtxtText(5).Text = g_CarInf.frmno
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If imtxtText(6).Text <> g_CarInf.enghed Then
            imtxtText(6).Text = g_CarInf.enghed
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        If imtxtText(7).Text <> g_CarInf.engno Then
            imtxtText(7).Text = g_CarInf.engno
        End If

        '排気量
        If g_CarInf.gdstedARI = True Then
            If imnumNumber(0).Value Is Nothing Then
                imnumNumber(0).Value = g_CarInf.gdsted
            Else
                If imnumNumber(0).Value <> g_CarInf.gdsted Then
                    imnumNumber(0).Value = g_CarInf.gdsted
                End If
            End If
        End If

        '走行距離
        If g_CarInf.mileageARI = True Then
            If imnumNumber(1).Value Is Nothing Then
                imnumNumber(1).Value = g_CarInf.mileage
            Else
                If imnumNumber(1).Value <> g_CarInf.mileage Then
                    imnumNumber(1).Value = g_CarInf.mileage
                End If
            End If
        End If

        '登録番号（かな）
        If imtxtText(8).Text <> g_CarInf.regkana Then
            imtxtText(8).Text = g_CarInf.regkana
        End If

        '登録番号（番号）
        If imtxtText(9).Text <> g_CarInf.regno Then
            imtxtText(9).Text = g_CarInf.regno
        End If

        '初年度登録年月日
        If g_CarInf.fstregdateARI = True Then
            If imdateDate(3).Value Is Nothing Then
                imdateDate(3).Value = g_CarInf.fstregdate
            Else
                If imdateDate(3).Value <> g_CarInf.fstregdate Then
                    imdateDate(3).Value = g_CarInf.fstregdate
                End If
            End If
        End If

        '登録年月日
        If g_CarInf.regdateARI = True Then
            If IsNull6(imdateDate(4).Value) = True Then
                imdateDate(4).Value = g_CarInf.regdate
            Else
                If imdateDate(4).Value <> g_CarInf.regdate Then
                    imdateDate(4).Value = g_CarInf.regdate
                End If
            End If
        End If

        '車検期限
        If g_CarInf.motlimitARI = True Then
            If IsNull6(imdateDate(5).Value) = True Then
                imdateDate(5).Value = g_CarInf.motlimit
            Else
                If imdateDate(5).Value <> g_CarInf.motlimit Then
                    imdateDate(5).Value = g_CarInf.motlimit
                End If
            End If
        End If

        '自賠責期限
        If g_CarInf.callimitARI = True Then
            If imdateDate(6).Value Is Nothing Then
                imdateDate(6).Value = g_CarInf.callimit
            Else
                If imdateDate(6).Value <> g_CarInf.callimit Then
                    imdateDate(6).Value = g_CarInf.callimit
                End If
            End If
        End If

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        'お客様名
        If g_CarInf.cstcd <> "" Then
            cboDrop(1).SelectedIndex = -1
            optShiiresaki(1).Value = True
        End If
        imtxtCustCd.Text = g_CarInf.cstcd
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目25：新車中古車区分の設定） >>********
        '新中区分
        '車両選択時は、｢新中区分｣を｢中古車｣に固定する。
        optUsedDiv(1).Value = True
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目25：新車中古車区分の設定） >>********
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '標準小売価格(税抜)を未入力可にする
        Label_stdprc.Caption = "標準小売価格(税抜)"
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '保証ID
        strSQL = "SELECT gds_asrid "
        strSQL = strSQL & "FROM TTB_WRRID "
        strSQL = strSQL & "WHERE gds_frmhed = " & "'" & g_CarInf.frmhed & "'" & " And "
        strSQL = strSQL & "gds_frmno = " & "" & "'" & g_CarInf.frmno & "'" & " AND "
        strSQL = strSQL & "del_flg = 0"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        If imtxtTextGds_asrid.Text <> rs.Fields("gds_asrid").Value Then
            imtxtTextGds_asrid.Text = rs.Fields("gds_asrid").Value
        End If

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '車両選択画面コンボ作成処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：処理結果       ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Function makCboCarSelect() As Short

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '処理結果をFAILUREで初期化する
        makCboCarSelect = FAILURE

        'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next
        '手入力部分に引継ぎデータを設定する
        cboCboBox(0).Text = g_CarInf.gdsmodel
        cboCboBox(1).Text = g_CarInf.gdstypenm
        cboCboBox(2).Text = g_CarInf.gdscolor
        cboCboBox(3).Text = g_CarInf.gdsyear
        cboCboBox(4).Text = g_CarInf.regarea

        'xDropオブジェクトの設定
        '（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
        '引継ぎデータが選択された状態にする。

        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
        nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, g_CarInf.gdstypecd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
        nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, g_CarInf.makercd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
        nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, g_CarInf.strctgcd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
        nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, g_CarInf.catctgcd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'xComboのリストに絞込んだ内容をセットする
        If cboDrop(2).Text <> vbNullString Then
            '（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
            nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
            '（在庫共通）タイプコンボボックス作成処理を呼び出す
            nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then

            '（在庫共通）カラーコンボボックス作成処理を呼び出す
            nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then

            '（在庫共通）年式コンボボックス作成処理を呼び出す
            nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
        End If

        'コンボボックスの文字サイズを調整する
        Call Combo_Size(Me)

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    'imNumberコントロール編集処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, 編集されたimNumberコントロールのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub imnumNumber_Change(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '仕入価格…クリアされた場合、自動計算される以下の項目もクリアする
        If Index = 2 And imnumNumber(2).Value = 0 Then
            '消費税、仕入価格（税抜）、商品原価
            imnumNumber(3).Value = 0
            imnumNumber(4).Value = 0
            imnumNumber(7).Value = 0
        End If

    End Sub

    '--------------------------------------
    '概要
    'imNumberコントロールフォーカス取得処理
    '仕入価格、仕切修正がフォーカスを取得した場合、そのときのTextの値を保存する。
    '（自動計算処理実行の判定に用いるため。）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, フォーカスを取得したimNumberコントロールのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub imnumNumber_GotFocus(ByRef Index As Short)

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        If Index = 2 Then
            GotBuyPrice = imnumNumber(2).Text
        ElseIf Index = 5 Then
            GotPrcMod = imnumNumber(5).Text
        End If

        '値が0の場合はNULLに置き換え
        Select Case Index
            Case 2
                If imnumNumber(2).Value = 0 Then
                    imnumNumber(2).Value = vbNullString
                End If
            Case 5
                If imnumNumber(5).Value = 0 Then
                    imnumNumber(5).Value = vbNullString
                End If
            Case 8
                If imnumNumber(8).Value = 0 Then
                    imnumNumber(8).Value = vbNullString
                End If
        End Select

    End Sub

    '--------------------------------------
    '概要
    'imNumberコントロールフォーカス喪失処理
    '仕入価格、仕切修正がフォーカスを喪失した場合、仕入価格が未入力でなければ自動計算を実行する
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, フォーカスを取得したimNumberコントロールのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub imnumNumber_LostFocus(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '値がNULLの場合は０に置き換える
        Select Case Index
            Case 2
                If imnumNumber(2).Value = vbNullString Then
                    imnumNumber(2).Value = 0
                End If
            Case 5
                If imnumNumber(5).Value = vbNullString Then
                    imnumNumber(5).Value = 0
                End If
            Case 8
                If imnumNumber(8).Value = vbNullString Then
                    imnumNumber(8).Value = 0
                End If
        End Select

        If Index = 2 Or Index = 5 Then
            '入力値に変更がない場合、処理を終了する
            Select Case Index
                Case 2
                    If GotBuyPrice = imnumNumber(2).Text Then
                        Exit Sub
                    End If
                Case 5
                    If GotPrcMod = imnumNumber(5).Text Then
                        Exit Sub
                    End If
            End Select

            '自動計算処理を呼び出す
            Call autCalc()
        End If

    End Sub

    '--------------------------------------
    '概要
    '税区分クリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：Index       ,I, クリックされたオプションボタンのIndex
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub optTaxDiv_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '「税込」「税抜」「非課税」いずれがクリックされても、自動計算処理を呼び出す
        Call autCalc()

    End Sub

    '--------------------------------------
    '概要
    '自動計算処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20（初期リリース）
    '       修正        2001/11/09
    '       修正        2001/12/11（税区分「非課税」追加に対応）
    '--------------------------------------
    Private Sub autCalc()

        Dim BuyPrc As Decimal '画面上の仕入価格格納用
        Dim ModPrc As Decimal '画面上の仕切修正格納用
        Dim AddRepPrc As Decimal '画面上の加修費格納用

        Dim TaxRate As Decimal '消費税率
        Dim tax As Decimal '消費税算出用作業領域
        Dim Sabun As Decimal '差分算出用作業領域
        Dim calc_Tax As Decimal '計算後の消費税
        Dim calc_NoTaxPrc As Decimal '計算後の仕入価格（税抜）
        Dim calc_GdsPrc As Decimal '計算後の商品原価

        On Error Resume Next
        Err.Clear()

        '仕入管理画面が抑止されている場合は、システムによる画面再表示中と判断し、
        '自動計算処理は実行しない
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        '画面上の仕入価格、仕切修正、加修費を変数に格納
        '仕入価格
        If Len6(imnumNumber(2).Text) = 0 Then
            BuyPrc = 0
        Else
            BuyPrc = imnumNumber(2).Value
        End If

        '仕切修正
        If Len6(imnumNumber(5).Text) = 0 Then
            ModPrc = 0
        Else
            ModPrc = imnumNumber(5).Value
        End If

        '加修費
        If Len6(imnumNumber(6).Text) = 0 Then
            AddRepPrc = 0
        Else
            AddRepPrc = imnumNumber(6).Value
        End If

        '消費税率を変数に格納
        TaxRate = Tax_Rate / 100

        '/////修正 2002/11/12 橋本 Ver2.01 調整項目No111対応_S /////
        '仕入価格（税抜）、消費税の算出
        '税区分が「税込」の場合
        If optTaxDiv(1).Value = True Then

            '仕入価格（税抜）=仕入価格-仕切修正
            calc_NoTaxPrc = BuyPrc - ModPrc

            '消費税=（仕入価格-仕切修正）×税率（端数は切り捨て）
            calc_Tax = Fix((BuyPrc - ModPrc) * TaxRate)

            '税区分が「税込」の場合
        ElseIf optTaxDiv(0).Value = True Then

            '仕入価格（税抜）=（仕入価格-仕切修正）÷（1+税率）（端数は切り上げ）
            If Fix((BuyPrc - ModPrc) / (1 + TaxRate)) = (BuyPrc - ModPrc) / (1 + TaxRate) Then
                '切り上げる必要なし
                calc_NoTaxPrc = (BuyPrc - ModPrc) / (1 + TaxRate)
            Else
                '端数を切り上げる
                calc_NoTaxPrc = Fix((BuyPrc - ModPrc) / (1 + TaxRate)) + 1
            End If

            '消費税=仕入価格-仕切修正-仕入価格（税抜）
            calc_Tax = BuyPrc - ModPrc - calc_NoTaxPrc

            '税区分が「非課税」の場合
        Else

            '仕入価格（税抜）=仕入価格-仕切修正
            calc_NoTaxPrc = BuyPrc - ModPrc

            '消費税は０円固定
            calc_Tax = 0

        End If

        '原価の算出
        '商品原価=仕入価格（税抜）+加修費
        calc_GdsPrc = calc_NoTaxPrc + AddRepPrc

        '/////修正 2002/11/12 橋本 Ver2.01 調整項目No111対応_E /////

        '仕入管理画面への表示
        '変更のあった場合のみ画面表示を上書きする
        '消費税
        If imnumNumber(3).Value Is Nothing Then
            imnumNumber(3).Value = calc_Tax
        Else
            If imnumNumber(3).Value <> calc_Tax Then
                imnumNumber(3).Value = calc_Tax
            End If
        End If

        '仕入価格（税抜）
        If imnumNumber(4).Value Is Nothing Then
            imnumNumber(4).Value = calc_NoTaxPrc
        Else
            If imnumNumber(4).Value <> calc_NoTaxPrc Then
                imnumNumber(4).Value = calc_NoTaxPrc
            End If
        End If

        '商品原価
        '*****修正_S 2001/11/09 橋本
        If calc_GdsPrc > 99999999 Then
            imnumNumber(7).Value = Null6
        Else
            If imnumNumber(7).Value Is Nothing Then
                '/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S /////
                '            imnumNumber(7).Value = vbNullString
                imnumNumber(7).Value = calc_GdsPrc
                '/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E /////
            Else
                If imnumNumber(7).Value <> calc_GdsPrc Then
                    imnumNumber(7).Value = calc_GdsPrc
                End If
            End If
        End If
        '*****修正_E 2001/11/09 橋本
    End Sub

    '--------------------------------------
    '概要
    '加修登録ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub btnRepReg_Click() Handles btnRepReg.Click

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '変更データ比較処理を呼び出す
        nRet = cmpDataChg()

        '変更が未登録の場合はメッセージを表示し、加修登録画面は表示しない
        If nRet = CHG_ARI Then
            nRet = ZZ00_Com.com_showMessage("ZK01E28", Myhwnd, RetErrBtn)
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '加修登録画面への引継ぎ情報を設定する
        g_stcno = imtxtText(0).Text '仕入在庫情報番号
        '*****追加_S 2001/12/13 橋本 故障処理票IT12-018対応、IT12-009の横並び修正
        g_sprtypecd = BeforeChgArrey(38) '仕入区分
        g_sprdate = BeforeChgArrey(24) '仕入年月日
        g_sprwhdate = BeforeChgArrey(26) '入庫年月日
        '*****追加_E 2001/12/13 橋本 故障処理票IT12-018対応、IT12-009の横並び修正
        g_CarInf.frmhed = imtxtText(4).Text 'ﾌﾚｰﾑﾅﾝﾊﾞｰＨＥＡＤ
        g_CarInf.frmno = imtxtText(5).Text 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        g_CarInf.makercd = cboDrop(2).Tag(cboDrop(2).SelectedIndex) 'メーカーコード
        g_CarInf.makernm = cboDrop(2).Text 'メーカー名
        g_CarInf.gdsmodel = cboCboBox(0).Text '商品機種
        g_CarInf.gdstypenm = cboCboBox(1).Text '商品タイプ
        g_CarInf.gdscolor = cboCboBox(2).Text '商品カラー
        g_CarInf.gdsyear = cboCboBox(3).Text '年式

        If Len6(imnumNumber(1).Text) <> 0 Then '走行距離
            g_CarInf.mileageARI = True
            g_CarInf.mileage = imnumNumber(1).Value
        End If

        '加修登録画面を表示する。
        frmZK10.Show((1))

        '***加修登録画面より処理が返るのを待機

        '加修登録画面からデータが引き継がれなかった場合、画面表示はそのままで処理を終了する
        If g_RepInfRecalc.recalcARI = False Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Call ZK_clrRepInfRecalc() '加修費合計再計算構造体をクリアする
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '引き継いだデータを仕入管理画面に表示する
        '加修費の表示
        If imnumNumber(6).Value Is Nothing Then
            imnumNumber(6).Value = g_RepInfRecalc.sumaddrep
        Else
            If imnumNumber(6).Value <> g_RepInfRecalc.sumaddrep Then
                imnumNumber(6).Value = g_RepInfRecalc.sumaddrep
            End If
        End If

        '商品原価の表示
        If imnumNumber(7).Value Is Nothing Then
            imnumNumber(7).Value = g_RepInfRecalc.prcgds
        Else
            If imnumNumber(7).Value <> g_RepInfRecalc.prcgds Then
                imnumNumber(7).Value = g_RepInfRecalc.prcgds
            End If
        End If

        '*****修正_S 2001/12/13 橋本 故障処理票IT12-018対応
        '仕入区分に変更があった場合、オプションボタンの位置に反映する
        If g_RepInfRecalc.KubunHenkouARI = True Then
            optBuyingDiv(0).Value = True
            '*****修正_S 2001/12/19 橋本
            '仕入区分変更に伴う画面の抑止設定変更
            '仕入年月日の表示
            imdateDate(0).Value = g_rprdate
            '*****修正_S 2001/12/19 橋本
            imdateDate(0).Enabled = True
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Label_sprdate.Caption = "仕入年月日*"
            '入庫年月日を未入力可にする
            Label_whdate.Caption = "入庫年月日"
        End If
        '*****修正_E 2001/12/13 橋本 故障処理票IT12-018対応

        '自動計算処理を呼び出す
        Call autCalc()

        '仕入在庫情報TBLの最終更新日時を更新
        g_ZkLstUpd.lstupd_stockinf = Format6(g_RepInfRecalc.Lastupdate, "YYYY/MM/DD hh:nn:ss")

        '変更前データ取得処理を呼び出す。
        Call setBefDataChg()

        '加修情報構造体をクリアする
        Call ZK_clrRepInfRecalc()

        '仕入管理画面の設定調整
        With Me
            .Enabled = True
        End With

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    '仕入検索ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/20
    '       修正        2004/12/27     SAGARA Ver4.0対応(調整項目6)
    '--------------------------------------
    Private Sub btnStcSearch_Click() Handles btnStcSearch.Click

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ
        Dim DspFlg As Short '修正画面の表示形式
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '*****追加_S 2001/11/29 橋本

        '変更データ比較処理を呼び出す
        nRet = cmpDataChg()

        '未登録データがある場合、画面遷移するか否かオペレータに確認する
        If nRet = CHG_ARI Then
            '確認メッセージを表示する
            nRet = ZZ00_Com.com_showMessage("K000Q25", Myhwnd, RetErrBtn, "仕入検索")

            If RetErrBtn = MsgBoxResult.Cancel Then
                Me.Enabled = True
                Exit Sub
            End If
        End If

        '*****追加_E 2001/11/29 橋本

        '仕入検索画面を表示する。
        frmZK05.Show(1)

        '***仕入検索画面より処理が返るのを待機

        '仕入検索画面からデータが引き継がれなかった場合、画面表示はそのままで処理を終了する
        If Len6(g_StockInf.stcno) = 0 Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Call ZK_clrStockInf() '仕入情報構造体をクリアする
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '修正画面表示処理を呼び出す（引き継いだ情報の表示のみ行う）
        nRet = dspRepScreen()

        If nRet <> SUCCESS Then
            With Me '仕入管理画面の設定調整
                .Enabled = True
            End With
            Call ZK_clrStockInf() '仕入情報構造体をクリアする
            Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
            Exit Sub '処理を終了する
        End If

        '引継情報より、修正画面の表示形式を切り分ける（各コントロールの活性/非活性を設定する）
        If g_StockInf.sellstatus = 2 Then '売上済データの場合
            DspFlg = URIAGE
        ElseIf g_StockInf.sellstatus = 1 Then '成約中データの場合
            DspFlg = SEIYAKU
        Else 'それ以外（在庫）の場合
            DspFlg = ZAIKO
        End If

        '各ボタンの抑止（共通）
        '仕入情報修正登録ボタンにする
        Call ZZ00_Com.com_initSSCommand(btnStcReg, 402, "仕入情報を修正登録します。")
        '新規仕入ボタンにする
        Call ZZ00_Com.com_initSSCommand(btnNewRec, 3403, "新規登録画面にします。")
        '商品選択、車両選択ボタンの抑止
        Me.btnGdsSelect.Enabled = False '商品選択ボタンを抑止する
        Me.btnCarSelect.Enabled = False '車両選択ボタンを抑止する

        '引継データの仕入区分が「委託」の場合
        If optBuyingDiv(1).Value = True Then
            Call setRepScreen_Itaku(DspFlg)
            '引継データの仕入区分が「下取」の場合
        ElseIf optBuyingDiv(2).Value = True Then
            Call setRepScreen_Shitadori(DspFlg)
        Else
            '引継データの仕入区分が「買取」の場合
            If optUsedDiv(0).Value = True Then
                If imdateDate(0).Value >= CDate6(g_CtlDate) Then
                    '新車/月締未の場合
                    Call setRepScreen_Kaitori_1(DspFlg)
                Else
                    '新車/月締済の場合
                    Call setRepScreen_Kaitori_3(DspFlg)
                End If
            Else
                '中古/月締未の場合
                If imdateDate(0).Value >= CDate6(g_CtlDate) Then '*****修正 2001/12/13 橋本 故障処理票IT12-017対応
                    Call setRepScreen_Kaitori_2(DspFlg)
                Else
                    '中古/月締済の場合
                    Call setRepScreen_Kaitori_4(DspFlg)
                End If
            End If
        End If

        '********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
        '月締日以前に売り上げた車両に対して抑止を行う
        If optBuyingDiv(1).Value = False And DspFlg = URIAGE Then
            If CDate6(m_SellDate) >= CDate6(g_CtlDate) Then
                btnRepReg.Enabled = True '加修登録ボタン(活性)
            Else
                btnRepReg.Enabled = False '加修登録ボタン(非活性)
            End If
        Else
            btnRepReg.Enabled = True '加修登録ボタン(活性)
        End If
        '********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********

        '変更前データ取得処理を呼び出す
        Call setBefDataChg()

        '仕入在庫情報TBLと車両情報TBLの最終更新日時を更新
        g_ZkLstUpd.lstupd_stockinf = Format6(g_StockInf.Lastupdate, "YYYY/MM/DD hh:nn:ss")
        g_ZkLstUpd.lstupd_carinf = Format6(g_CarInf.Lastupdate, "YYYY/MM/DD hh:nn:ss")

        '仕入管理画面の設定調整

        '仕入情報構造体をクリアする
        Call ZK_clrStockInf()

        '車両情報構造体をクリアする
        Call ZK_clrCarInf()

        '自動表示のキー項目の設定
        If cboDrop(0).SelectedIndex = -1 Then
            Before_Kubun = vbNullString
        Else
            Before_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
        End If
        If cboDrop(2).SelectedIndex = -1 Then
            Before_Maker = vbNullString
        Else
            Before_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
        End If
        Before_Kishu = cboCboBox(0).Text
        Before_Type = cboCboBox(1).Text
        Before_Color = cboCboBox(2).Text
        Before_Year = cboCboBox(3).Text

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        ' MODIFIED esaki
        SSAT.SelectedTab = SSAT.TabPages(0)
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '*****修正_S 2001/12/19 江崎
        '全ての処理が終わってからフォームを活性にする
        With Me
            .Enabled = True
            DoEvents6()
        End With
        '*****修正_E 2001/12/19 江崎

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

    '--------------------------------------
    '概要
    '修正画面表示処理
    '担当者
    '橋本真矢
    '返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/20
    '       修正        2004/12/27     SAGARA Ver4.0対応(調整項目6)
    '       修正        2004/12/28     SAGARA Ver4.0対応(調整項目a1)
    '--------------------------------------
    Private Function dspRepScreen() As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String 'SQL文格納用
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '仕入検索画面より引き継がれた情報を仕入管理画面に表示する。

        '仕入検索画面コンボ作成処理を呼び出す
        nRet = makCboRepScreen()

        If nRet <> SUCCESS Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "btnStcSearch_Click.makCboRepScreen"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            Return FAILURE
        End If

        'コンボ以外のデータを仕入管理画面に反映する
        '変更のあった項目のみ画面に上書きする

        '仕入在庫情報番号
        If imtxtText(0).Text <> g_StockInf.stcno Then
            imtxtText(0).Text = g_StockInf.stcno
        End If

        '仕入区分（必須）
        optBuyingDiv(g_StockInf.buytypecd).Value = True

        '新中区分（必須）
        optUsedDiv(g_StockInf.UsedCd).Value = True
        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '新中区分によって、｢標準小売価格｣のラベル名を設定する。
        If optUsedDiv(0).Value = True Then
            '｢新車｣の場合、標準小売価格(税抜)を入力必須にする
            Label_stdprc.Caption = "標準小売価格(税抜)*"
        Else
            '｢中古車｣の場合、標準小売価格(税抜)を未入力可にする
            Label_stdprc.Caption = "標準小売価格(税抜)"
        End If
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        '##修正_S 2001/12/13 橋本 委託の場合、仕入年月日は必須でない
        '仕入年月日
        If g_StockInf.buydateARI = True Then
            If imdateDate(0).Value Is Nothing Then
                imdateDate(0).Value = g_StockInf.buydate
            Else
                If imdateDate(0).Value <> g_StockInf.buydate Then
                    imdateDate(0).Value = g_StockInf.buydate
                End If
            End If
        Else
            imdateDate(0).Text = "____/__/__"
        End If
        '##修正_E 2001/12/13 橋本

        '社内機種（必須）
        If imtxtText(1).Text <> g_CarInf.hmmodel Then
            imtxtText(1).Text = g_CarInf.hmmodel
        End If

        '社内タイプ
        If imtxtText(2).Text <> g_CarInf.hmtypenm Then
            imtxtText(2).Text = g_CarInf.hmtypenm
        End If

        'HES名
        If imtxtText(3).Text <> g_CarInf.hmhes Then
            imtxtText(3).Text = g_CarInf.hmhes
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If imtxtText(4).Text <> g_StockInf.frmhed Then
            imtxtText(4).Text = g_StockInf.frmhed
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        If imtxtText(5).Text <> g_StockInf.frmno Then
            imtxtText(5).Text = g_StockInf.frmno
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If imtxtText(6).Text <> g_CarInf.enghed Then
            imtxtText(6).Text = g_CarInf.enghed
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        If imtxtText(7).Text <> g_CarInf.engno Then
            imtxtText(7).Text = g_CarInf.engno
        End If

        '##修正_S 2001/12/14 橋本 故障処理票IT12-023対応

        '排気量
        If g_CarInf.gdstedARI = True Then
            If imnumNumber(0).Value Is Nothing Or imnumNumber(0).Text = vbNullString Then
                imnumNumber(0).Value = g_CarInf.gdsted
            Else
                If imnumNumber(0).Value <> g_CarInf.gdsted Then
                    imnumNumber(0).Value = g_CarInf.gdsted
                End If
            End If
        Else
            imnumNumber(0).Value = Null6
        End If

        '走行距離
        If g_StockInf.mileageARI = True Then
            If imnumNumber(1).Value Is Nothing Or imnumNumber(1).Text = vbNullString Then
                imnumNumber(1).Value = g_StockInf.mileage
            Else
                If imnumNumber(1).Value <> g_StockInf.mileage Then
                    imnumNumber(1).Value = g_StockInf.mileage
                End If
            End If
        Else
            imnumNumber(1).Value = Null6
        End If

        '仕入価格
        If imnumNumber(2).Value Is Nothing Or imnumNumber(2).Text = vbNullString Then
            imnumNumber(2).Value = g_StockInf.buyprice
        Else
            If imnumNumber(2).Value <> g_StockInf.buyprice Then
                imnumNumber(2).Value = g_StockInf.buyprice
            End If
        End If

        '税込税抜区分コード
        optTaxDiv(g_StockInf.taxcd).Value = True

        '消費税額
        If imnumNumber(3).Value Is Nothing Or imnumNumber(3).Text = vbNullString Then
            imnumNumber(3).Value = g_StockInf.prctax
        Else
            If imnumNumber(3).Value <> g_StockInf.prctax Then
                imnumNumber(3).Value = g_StockInf.prctax
            End If
        End If

        '仕入価格 (税抜額)
        If imnumNumber(4).Value Is Nothing Or imnumNumber(3).Text = vbNullString Then
            imnumNumber(4).Value = g_StockInf.prcnotax
        Else
            If imnumNumber(4).Value <> g_StockInf.prcnotax Then
                imnumNumber(4).Value = g_StockInf.prcnotax
            End If
        End If

        '仕切修正
        If g_StockInf.prcmodARI = True Then
            If imnumNumber(5).Value Is Nothing Or imnumNumber(5).Text = vbNullString Then
                imnumNumber(5).Value = g_StockInf.prcmod
            Else
                If imnumNumber(5).Value <> g_StockInf.prcmod Then
                    imnumNumber(5).Value = g_StockInf.prcmod
                End If
            End If
        Else
            imnumNumber(5).Value = 0
        End If

        '加修費
        If g_StockInf.prcaddrepARI = True Then
            If imnumNumber(6).Value Is Nothing Or imnumNumber(6).Text = vbNullString Then
                imnumNumber(6).Value = g_StockInf.prcaddrep
            Else
                If imnumNumber(6).Value <> g_StockInf.prcaddrep Then
                    imnumNumber(6).Value = g_StockInf.prcaddrep
                End If
            End If
        Else
            imnumNumber(6).Value = 0
        End If

        '商品原価
        If imnumNumber(7).Value Is Nothing Or imnumNumber(7).Text = vbNullString Then
            imnumNumber(7).Value = g_StockInf.prcgds
        Else
            If imnumNumber(7).Value <> g_StockInf.prcgds Then
                imnumNumber(7).Value = g_StockInf.prcgds
            End If
        End If

        '標準小売価格
        If g_StockInf.prcstdARI = True Then
            If imnumNumber(8).Value Is Nothing Or imnumNumber(8).Text = vbNullString Then
                imnumNumber(8).Value = g_StockInf.prcstd
            Else
                If imnumNumber(8).Value <> g_StockInf.prcstd Then
                    imnumNumber(8).Value = g_StockInf.prcstd
                End If
            End If
        Else
            imnumNumber(8).Value = 0
        End If

        '##修正_E 2001/12/14 橋本 故障処理票IT12-023対応

        '完検証有効期限
        If g_StockInf.verifylimitARI = True Then
            If imdateDate(1).Value Is Nothing Then
                imdateDate(1).Value = g_StockInf.verifylimit
            Else
                If imdateDate(1).Value <> g_StockInf.verifylimit Then
                    imdateDate(1).Value = g_StockInf.verifylimit
                End If
            End If
        Else
            imdateDate(1).Text = "____/__/__"
        End If

        '入庫年月日
        If g_StockInf.inwhdateARI = True Then
            If imdateDate(2).Value Is Nothing Then
                imdateDate(2).Value = g_StockInf.inwhdate
            Else
                If imdateDate(2).Value <> g_StockInf.inwhdate Then
                    imdateDate(2).Value = g_StockInf.inwhdate
                End If
            End If
        Else
            imdateDate(2).Text = "____/__/__"
        End If

        '登録番号 (かな)
        If imtxtText(8).Text <> g_CarInf.regkana Then
            imtxtText(8).Text = g_CarInf.regkana
        End If

        '登録番号 (番号)
        If imtxtText(9).Text <> g_CarInf.regno Then
            imtxtText(9).Text = g_CarInf.regno
        End If

        '初年度登録年月日
        If g_CarInf.fstregdateARI = True Then
            If imdateDate(3).Value Is Nothing Then
                imdateDate(3).Value = g_CarInf.fstregdate
            Else
                If imdateDate(3).Value <> g_CarInf.fstregdate Then
                    imdateDate(3).Value = g_CarInf.fstregdate
                End If
            End If
        Else
            imdateDate(3).Text = "____/__/__"
        End If

        '登録年月日
        If g_CarInf.regdateARI = True Then
            If imdateDate(4).Value Is Nothing Then
                imdateDate(4).Value = g_CarInf.regdate
            Else
                If imdateDate(4).Value <> g_CarInf.regdate Then
                    imdateDate(4).Value = g_CarInf.regdate
                End If
            End If
        Else
            imdateDate(4).Text = "____/__/__"
        End If

        '車検期限
        If g_CarInf.motlimitARI = True Then
            If imdateDate(5).Value Is Nothing Then
                imdateDate(5).Value = g_CarInf.motlimit
            Else
                If imdateDate(5).Value <> g_CarInf.motlimit Then
                    imdateDate(5).Value = g_CarInf.motlimit
                End If
            End If
        Else
            imdateDate(5).Text = "____/__/__"
        End If

        '自賠責期限
        If g_CarInf.callimitARI = True Then
            If imdateDate(6).Value Is Nothing Then
                imdateDate(6).Value = g_CarInf.callimit
            Else
                If imdateDate(6).Value <> g_CarInf.callimit Then
                    imdateDate(6).Value = g_CarInf.callimit
                End If
            End If
        Else
            imdateDate(6).Text = "____/__/__"
        End If

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        'お客様名
        If g_StockInf.buyertypecd = "0" Then
            optShiiresaki(1).Value = True
            optShiiresaki(0).Value = True
            imtxtCust.Text = ""
            imtxtCustCd.Text = ""
        Else
            optShiiresaki(0).Value = True
            optShiiresaki(1).Value = True
            imtxtCustCd.Text = g_StockInf.cstcd
        End If
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '###---2002/01/24　追加_S---###
        '売上済新車の修正登録時に、引き継いだ登録番号等をDBから消してしまう事象を修正
        '売上状態を退避する
        If g_StockInf.sellstatus = 2 Then '売上済データの場合
            m_SelStates = URIAGE
        Else
            m_SelStates = -1
        End If
        '###---2002/01/24　追加_E---###

        '********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
        '売上年月日
        If g_StockInf.salesdateARI = True Then
            m_SellDate = Format6(g_StockInf.salesdate, "YYYY/MM/DD")
        Else
            m_SellDate = vbNullString
        End If
        '********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********

        'modified yuktua start
        '保証IDを設定
        nRet = makNewScreen_HsyoId(imtxtText(4).Text, imtxtText(5).Text)
        'modified yuktua end

        ''保証ID
        'strSQL = "SELECT gds_asrid "
        'strSQL = strSQL & "FROM TTB_WRRID "
        'strSQL = strSQL & "WHERE gds_frmhed = " & "'" & g_CarInf.frmhed & "'" & " And "
        'strSQL = strSQL & "gds_frmno = " & "" & "'" & g_CarInf.frmno & "'" & " AND "
        'strSQL = strSQL & "del_flg = 0"

        ''（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        'nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'If imtxtTextGds_asrid.Text <> rs.Fields("gds_asrid").Value Then
        '    imtxtTextGds_asrid.Text = rs.Fields("gds_asrid").Value
        'End If

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '修正画面コンボ作成処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：処理結果       ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/20S
    '--------------------------------------
    Private Function makCboRepScreen() As Short

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        '処理結果をFAILUREで初期化する
        makCboRepScreen = FAILURE

        'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next
        '手入力部分に引継ぎデータを設定する
        cboCboBox(0).Text = g_CarInf.gdsmodel
        cboCboBox(1).Text = g_CarInf.gdstypenm
        cboCboBox(2).Text = g_CarInf.gdscolor
        cboCboBox(3).Text = g_CarInf.gdsyear
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No300 対応_S /////
        cboCboBox(4).Text = g_CarInf.regarea
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No300 対応_E /////

        'xDropオブジェクトの設定
        '（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
        '引継ぎデータが選択された状態にする。

        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
        nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, g_CarInf.gdstypecd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        '仕入先
        If g_StockInf.buyertypecd = 0 Then
            ' MODIFIED tada
            cboDrop(1).Items.Clear()
            nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI, g_StockInf.buyercd)
            If nRet <> SUCCESS Then
                Exit Function
            End If
        Else
            ' MODIFIED tada
            cboDrop(1).Items.Clear()
            nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI, "-1")
            If nRet <> SUCCESS Then
                Exit Function
            End If
        End If
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
        nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, g_CarInf.makercd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
        nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, g_CarInf.strctgcd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
        nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, g_CarInf.catctgcd)
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '置場所
        ' MODIFIED tada
        cboDrop(5).Items.Clear()
        If g_StockInf.whcdARI = True Then
            nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI, g_StockInf.whcd)
        Else
            nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        'xComboのリストに絞込んだ内容をセットする
        If cboDrop(2).Text <> vbNullString Then
            '（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
            nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
            '（在庫共通）タイプコンボボックス作成処理を呼び出す
            nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then

            '（在庫共通）カラーコンボボックス作成処理を呼び出す
            nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
        End If

        If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then

            '（在庫共通）年式コンボボックス作成処理を呼び出す
            nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
        End If

        'コンボボックスの文字サイズを調整する
        Call Combo_Size(Me)

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '仕入情報登録・修正登録ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：処理結果       ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/21（初期リリース）
    '       修正        2001/11/09
    '--------------------------------------
    Private Sub btnStcReg_Click() Handles btnStcReg.Click

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim ClassOBJ As Object = Nothing 'クラスオブジェクト
        Dim stZkRegData As hitosbuy.strZKREGDATA '仕入情報登録時受け渡し用
        Dim ErrInf As String = "" 'エラー情報受け渡し用
        Dim StcCd As String = "" '仕入在庫情報番号受け渡し用

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        On Error Resume Next
        Err.Clear()

        '商品マスタ情報取得処理を呼び出す
        If (Me.ActiveControl Is cboDrop(0)) Or (Me.ActiveControl Is cboDrop(2)) Or (Me.ActiveControl Is cboCboBox(0)) Or (Me.ActiveControl Is cboCboBox(1)) Or (Me.ActiveControl Is cboCboBox(2)) Or (Me.ActiveControl Is cboCboBox(3)) Then
            nRet = getHmInf()
            If nRet <> SUCCESS Then
                Exit Sub
            End If
        End If

        '自動計算処理を呼び出す
        Call autCalc()

        '*****追加_S 2001/11/09 橋本
        '商品原価が８桁を超えている場合、エラーメッセージを表示し処理を終了する
        If imnumNumber(7).Value Is Nothing Then
            'エラーメッセージの表示
            nRet = ZZ00_Com.com_showMessage("ZK01E29", Myhwnd, RetErrBtn)
            Exit Sub
        End If
        '*****追加_E 2001/11/09 橋本

        '仕入管理画面を抑止する
        Me.Enabled = False

        '*****追加_S 2001/12/14 橋本 故障処理票IT12-034対応
        '対象車両が売上済の場合は、入力不可項目をクリアしない
        If m_SelStates <> URIAGE Then
            '新中区分に従い、入力不可項目をあらかじめクリアする
            If optUsedDiv(0).Value = True Then
                '新車の場合
                imnumNumber(1).Text = vbNullString '走行距離
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                cboCboBox(4).Text = vbNullString '登録番号（地区）
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                imtxtText(8).Text = vbNullString '登録番号（かな）
                imtxtText(9).Text = vbNullString '登録番号（番号）
                imdateDate(3).Text = "____/__/__" '初年度登録年月日
                imdateDate(4).Text = "____/__/__" '登録年月日
                imdateDate(5).Text = "____/__/__" '車検期限
                imdateDate(6).Text = "____/__/__" '自賠責期限
            Else
                '中古車の場合
                imdateDate(1).Text = "____/__/__" '完検証有効期限
            End If
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            '仕入先区分に従い、入力不可項目をあらかじめクリアする
            If optShiiresaki(0).Value = True Then
                imtxtCust.Text = vbNullString 'お客様名
            Else
                cboDrop(1).SelectedIndex = -1 '仕入先名
                cboDrop(1).Text = ""
            End If
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
        End If

        '/////追加 2004/01/08 江崎 Ver3.00 調整項目No300 対応_S /////
        nRet = chkRgtArea()
        If nRet = GRETVAL_CHKERR Then
            'エラーメッセージ出力処理を呼び出す
            Call dspErrMsg(46, "")
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            ' MODIFIED esaki
            SSAT.SelectedTab = SSAT.TabPages(1)
            cboCboBox(4).Focus()
            Exit Sub '処理を終了する
        ElseIf nRet = GRETVAL_NG Then
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub '処理を終了する
        ElseIf nRet = GRETVAL_CANCEL Then
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            ' MODIFIED esaki
            SSAT.SelectedTab = SSAT.TabPages(1)
            cboCboBox(4).Focus()
            Exit Sub '処理を終了する
        End If
        '/////追加 2004/01/08 江崎 Ver3.00 調整項目No300 対応_E /////

        '*****追加_E 2001/12/14 橋本 故障処理票IT12-034対応

        '共通処理（仕入・下取）への引継ぎデータ設定処理を呼び出す
        Call setZKREGDATA(stZkRegData)

        'クラスオブジェクトの生成
        ' MODIFIED nagano START
        ' TODO: ClassOBJ = CreateObject6("HITOSBUY.clsZK01")
        asmCom = System.Reflection.Assembly.LoadFrom("hitosbuy.dll")
        ClassOBJ = asmCom.CreateInstance("hitosbuy.clsZK01")
        ' MODIFIED nagano END

        'クラスオブジェクトの生成に失敗した場合
        If Err.Number <> 0 Then
            'エラーメッセージの表示
            nRet = ZZ00_Com.com_showMessage("ZK01E15", Myhwnd, RetErrBtn, "クラスオブジェクト(HITOSBUY.clsZK01)の生成失敗")
            Call clearZKREGDATA(stZkRegData) '共通処理（仕入・下取）への引継データクリア処理
            Me.Enabled = True '仕入管理画面抑止を解除する
            Exit Sub '処理を終了する
        End If

        '共通処理（仕入・下取）を呼び出す
        nRet = ClassOBJ.ZK01_Start(stZkRegData, g_ZkLstUpd, SysDb, ZZ00_Com, g_CtlDate, m_SelStates)

        '処理後の値をプロパティより取得
        g_ZkLstUpd.lstupd_carinf = ClassOBJ.CarInfUpdDate
        g_ZkLstUpd.lstupd_stockinf = ClassOBJ.StcInfUpdDate
        ErrInf = ClassOBJ.ErrInf
        StcCd = ClassOBJ.SprStcCd

        '処理結果が正常以外の場合
        If nRet <> SUCCESS Then
            Me.Enabled = True '仕入管理画面抑止を解除する
            '処理結果がキャンセル以外の（エラーが発生している）場合
            If nRet <> 99 Then
                'エラーメッセージ出力処理を呼び出す
                Call dspErrMsg(nRet, ErrInf)
            End If
            ClassOBJ = Nothing 'クラスオブジェクトを解放する
            Call clearZKREGDATA(stZkRegData) '共通処理（仕入・下取）への引継データクリア処理
            Exit Sub '処理を終了する
        End If

        '新規登録の場合
        If Len6(Me.imtxtText(0).Text) = 0 Then

            '引き継がれた仕入在庫情報番号を画面に表示する
            Me.imtxtText(0).Text = StcCd

            '同じ車両の登録を続けて行うか確認するメッセージを表示する
            nRet = ZZ00_Com.com_showMessage("ZK01Q18", Myhwnd, RetErrBtn)

            '同じ車両を続けて投入する場合
            If RetErrBtn = MsgBoxResult.Yes Then

                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

                '連続投入画面表示処理を呼び出す
                nRet = makNextScreen()

                If nRet <> SUCCESS Then
                    ClassOBJ = Nothing 'クラスオブジェクトを解放する
                    Call clearZKREGDATA(stZkRegData) '共通処理（仕入・下取）への引継データクリア処理
                    With Me '仕入管理画面の設定調整
                        .Enabled = True
                    End With
                    Exit Sub '処理を終了する
                End If

                '変更前データクリア処理を呼び出す。
                Call setClrDataChg()

                '仕入管理画面抑止を解除する
                Me.Enabled = True

                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

                'フレームナンバーにフォーカスをあてる
                Me.imtxtText(5).Focus()

            Else
                '同じ車両を続けて投入しない場合、新規登録画面を表示する

                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

                nRet = makNewScreen()

                'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
                If nRet <> SUCCESS Then
                    ErrMod = "btnStcReg_Click.makNewScreen"
                    ErrNum = CStr(Err.Number)
                    ErrDes = "新規画面表示失敗"
                    nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
                    'システムエラー用画面抑止処理を呼び出す
                    Call set_ContEnable()
                    '仕入管理画面抑止を解除する
                    Me.Enabled = True
                    Exit Sub
                End If

                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()

                '仕入管理画面抑止を解除する
                Me.Enabled = True

            End If
        Else
            '修正登録の場合
            nRet = ZZ00_Com.com_showMessage("K000I31", Myhwnd, RetErrBtn, "仕入情報")
            '変更前データ取得処理を呼び出す。
            Call setBefDataChg()

            '仕入管理画面抑止を解除する
            Me.Enabled = True

        End If

        ClassOBJ = Nothing 'クラスオブジェクトを解放する
        Call clearZKREGDATA(stZkRegData) '共通処理（仕入・下取）への引継データクリア処理

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '--------------------------------------
    '概要
    '連続投入画面表示処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/21
    '--------------------------------------
    Private Function makNextScreen() As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン

        On Error Resume Next
        Err.Clear()

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録番号（地区）コンボを、削除データなしで再作成する
        ' MODIFIED tada
        cboCboBox(4).Items.Clear()
        nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI)
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
        If nRet <> SUCCESS Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "makNextScreen.ZK_makCboRgtArea"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            Return FAILURE
        End If

        '登録ごとに変化する項目をクリアする
        imtxtText(0).Text = "" '仕入在庫情報番号
        imtxtText(5).Text = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        imtxtText(7).Text = "" 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        imnumNumber(1).Value = "" '走行距離
        imtxtText(8).Text = "" '登録番号 (かな)
        imtxtText(9).Text = "" '登録番号 (番号)
        imdateDate(3).Text = "____/__/__" '初年度登録年月日
        imdateDate(4).Text = "____/__/__" '登録年月日
        imdateDate(5).Text = "____/__/__" '車検期限
        imdateDate(6).Text = "____/__/__" '自賠責期限
        'modified yukuta start
        imtxtTextGds_asrid.Text = "" '保証ID
        'modified yuktua end
        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '共通処理（仕入・下取）への引継ぎデータ設定処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：stZkRegData     ,O, 共通処理（仕入・下取））への引継ぎデータ
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/21
    '--------------------------------------
    Private Sub setZKREGDATA(ByRef stZkRegData As hitosbuy.strZKREGDATA)

        Dim Index As Short '配列用インデックス

        On Error Resume Next
        Err.Clear()

        With stZkRegData
            .str_sprstc_cd = imtxtText(0).Text '仕入在庫情報番号

            If optBuyingDiv(0).Value = True Then '仕入区分
                .str_spr_typecd = "0"
            ElseIf optBuyingDiv(1).Value = True Then
                .str_spr_typecd = "1"
            Else
                .str_spr_typecd = "2"
            End If

            If Len6(cboDrop(0).Text) = 0 Then '商品区分
                .str_gds_typecd = ""
            Else
                .str_gds_typecd = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
            End If

            If optUsedDiv(0).Value = True Then '新中区分
                .str_spr_usedcd = "0"
            Else
                .str_spr_usedcd = "1"
            End If

            If Len6(cboDrop(1).Text) = 0 Then '仕入先
                .str_buyer_cd = ""
            Else
                .str_buyer_cd = cboDrop(1).Tag(cboDrop(1).SelectedIndex)
            End If

            If imdateDate(0).Text = "____/__/__" Then '仕入年月日
                .str_spr_date = ""
            Else
                .str_spr_date = imdateDate(0).Text
            End If

            If Len6(cboDrop(2).Text) = 0 Then 'メーカー
                .str_maker_cd = ""
            Else
                .str_maker_cd = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
            End If

            If Len6(cboDrop(3).Text) = 0 Then '自店カテゴリ
                .str_store_ctgcd = ""
            Else
                .str_store_ctgcd = m_StrCtgcd(cboDrop(3).SelectedIndex + 1)
            End If

            If Len6(cboDrop(4).Text) = 0 Then 'カタログカテゴリ
                .str_cat_ctgcd = ""
            Else
                .str_cat_ctgcd = m_ClgCtgcd(cboDrop(4).SelectedIndex + 1)
            End If

            .str_gds_model = cboCboBox(0).Text '機種
            .str_gds_typenm = cboCboBox(1).Text 'タイプ
            .str_gds_clr = cboCboBox(2).Text 'カラー
            .str_gds_year = cboCboBox(3).Text '年式
            .str_hm_model = imtxtText(1).Text '社内機種
            .str_hm_type = imtxtText(2).Text '社内タイプ
            .str_hm_hes = imtxtText(3).Text 'ＨＥＳ名
            .str_spr_frmhed = imtxtText(4).Text 'フレームナンバーＨＥＡＤ
            .str_spr_frmno = imtxtText(5).Text 'フレームナンバー
            .str_gds_enghed = imtxtText(6).Text 'エンジンナンバーＨＥＡＤ
            .str_gds_engno = imtxtText(7).Text 'エンジンナンバー

            If Len6(imnumNumber(0).Text) = 0 Then '排気量
                .str_gds_ted = ""
            Else
                .str_gds_ted = imnumNumber(0).Value
            End If

            If Len6(imnumNumber(1).Text) = 0 Then '走行距離
                .str_spr_dist = ""
            Else
                .str_spr_dist = imnumNumber(1).Value
            End If

            If optTaxDiv(0).Value = True Then '税込・税抜区分コード
                .str_spr_prctypecd = "0"
            ElseIf optTaxDiv(1).Value = True Then
                .str_spr_prctypecd = "1"
            Else
                .str_spr_prctypecd = "2"
            End If

            '11/28追加S(江崎)----------------------------
            For Index = 2 To 8
                If imnumNumber(Index).Value Is Nothing = True Then
                    imnumNumber(Index).Value = 0
                End If
            Next
            '11/28追加E(江崎)----------------------------

            .str_spr_prc = imnumNumber(2).Value '仕入価格
            .str_spr_tax = imnumNumber(3).Value '消費税
            .str_spr_prctaxfree = imnumNumber(4).Value '仕入価格（税抜）
            .str_spr_prcmod = imnumNumber(5).Value '仕切修正
            .str_spr_rprprc = imnumNumber(6).Value '加修費
            .str_spr_stcprc = imnumNumber(7).Value '商品原価
            .str_std_prc = imnumNumber(8).Value '標準小売価格

            If Len6(cboDrop(5).Text) = 0 Then '置場所
                .str_wh_cd = ""
            Else
                .str_wh_cd = cboDrop(5).Tag(cboDrop(5).SelectedIndex)
            End If

            If imdateDate(1).Text = "____/__/__" Then '完検証有効期限
                .str_spr_exaper = ""
            Else
                .str_spr_exaper = imdateDate(1).Text
            End If

            If imdateDate(2).Text = "____/__/__" Then '入庫年月日
                .str_spr_whdate = ""
            Else
                .str_spr_whdate = imdateDate(2).Text
            End If

            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            .str_gds_rgtarea = cboCboBox(4).Text '登録番号（地区）
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            .str_gds_rgtkana = imtxtText(8).Text '登録番号（かな）
            .str_gds_rgtno = imtxtText(9).Text '登録番号（番号）

            If imdateDate(3).Text = "____/__/__" Then '初年度登録年月日
                .str_gds_rgtfstdate = ""
            Else
                .str_gds_rgtfstdate = imdateDate(3).Text
            End If

            If imdateDate(4).Text = "____/__/__" Then '登録年月日
                .str_gds_rgtdate = ""
            Else
                .str_gds_rgtdate = imdateDate(4).Text
            End If

            If imdateDate(5).Text = "____/__/__" Then '車検期限
                .str_gds_motlmt = ""
            Else
                .str_gds_motlmt = imdateDate(5).Text
            End If

            If imdateDate(6).Text = "____/__/__" Then '自賠責期限
                .str_gds_callmt = ""
            Else
                .str_gds_callmt = imdateDate(6).Text
            End If

            'modified yukuta start
            .str_WRRID = imtxtTextGds_asrid.Text
            'modified yukuta end

            .str_frmhwnd = Myhwnd
            .str_AplId = "ZK01"

            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            If optShiiresaki(0).Value = True Then '仕入先区分
                .str_buyertypecd = "0"
            Else
                .str_buyertypecd = "1"
            End If

            .str_cstcd = imtxtCustCd.Text 'お客様コード
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

            '## 追加_S 2001/12/12 橋本
            Me.Enabled = True
            If imdateDate(0).Enabled = True Then
                .sprdateEnabled = CShort(True)
            Else
                .sprdateEnabled = CShort(False)
            End If
            If imdateDate(2).Enabled = True Then
                .sprwhdateEnabled = CShort(True)
            Else
                .sprwhdateEnabled = CShort(False)
            End If
            Me.Enabled = False
            '## 追加_E 2001/12/12 橋本
        End With

    End Sub

    '--------------------------------------
    '概要
    'エラーメッセージ出力処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：EndCd     ,I, 終了コード
    '           ErrInf    ,I, エラー情報
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/21
    '       修正        2001/12/13　故障票IT12-008対応
    '       修正　　    2004/12/28  SAGARA Ver4.0対応(調整項目21)
    '--------------------------------------
    Private Sub dspErrMsg(ByRef EndCd As Short, ByRef ErrInf As String)

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim MsgId As String = "" '終了コードに対応するエラーメッセージＩＤ

        On Error Resume Next
        Err.Clear()

        Select Case EndCd
            Case 1
                MsgId = "ZK01E15"
            Case 2
                MsgId = "K000E28"
            Case 3
                MsgId = "ZK01E21"
            Case 4
                MsgId = "K000E12"
            Case 5
                MsgId = "ZK01E34"
            Case 6
                MsgId = "ZK01E35"
            Case 7
                MsgId = "ZK01E36"
            Case 8
                MsgId = "ZK01E37"
            Case 9
                MsgId = "ZK01E42"
            Case 10
                MsgId = "ZK01E48"
            Case 21
                MsgId = "ZK01E01"
                Me.cboDrop(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 22
                MsgId = "ZK01E02"
                Me.cboDrop(1).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 23
                MsgId = "ZK01E03"
                Me.imdateDate(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 24
                MsgId = "ZK01E04"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboDrop(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 25
                MsgId = "ZK01E05"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboDrop(3).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 26
                MsgId = "ZK01E06"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 27
                MsgId = "ZK01E07"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 28
                MsgId = "ZK01E08"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(1).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 29
                MsgId = "ZK01E09"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 30
                MsgId = "ZK01E10"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(3).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 31
                MsgId = "ZK01E11"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.imtxtText(4).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 32
                MsgId = "ZK01E11"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.imtxtText(5).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 33
                MsgId = "ZK01E13"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                Me.imnumNumber(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 34
                MsgId = "ZK01E14"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                Me.imnumNumber(8).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 35
                MsgId = "ZK01E32"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(1).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 36
                MsgId = "ZK01E33"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(0)
                Me.cboCboBox(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 37
                MsgId = "ZK01E43"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                Me.imdateDate(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 38
                MsgId = "ZK01E39"
                ErrInf = "仕入年月日"
                Me.imdateDate(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 39
                MsgId = "ZK01E40"
                ErrInf = "仕入年月日"
                Me.imdateDate(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 40
                MsgId = "ZK01E39"
                ErrInf = "入庫年月日"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                Me.imdateDate(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 41
                MsgId = "ZK01E40"
                ErrInf = "入庫年月日"
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                Me.imdateDate(2).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 42
                MsgId = "ZK01E44"
                Me.imdateDate(0).Focus()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case 43
                MsgId = "ZK01E45"
                Select Case True
                    Case optBuyingDiv(0).Value
                        optBuyingDiv(0).Value = True
                        optBuyingDiv(1).Value = False
                        optBuyingDiv(2).Value = False
                        optUsedDiv(0).Enabled = True
                        optBuyingDiv(0).SetFocus()
                    Case optBuyingDiv(1).Value
                        optBuyingDiv(0).Value = False
                        optBuyingDiv(1).Value = True
                        optBuyingDiv(2).Value = False
                        optUsedDiv(0).Enabled = True
                        optBuyingDiv(1).SetFocus()
                    Case optBuyingDiv(2).Value
                        optBuyingDiv(0).Value = False
                        optBuyingDiv(1).Value = False
                        optBuyingDiv(2).Value = True
                        optUsedDiv(0).Enabled = False
                        optBuyingDiv(2).SetFocus()
                End Select
                Frame(0).Refresh()
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                '基本仕切り価格を0円で登録しない場合
            Case 44
                MsgId = vbNullString
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumNumber(2).Focus()
                '標準小売価格を0円で登録しない場合
            Case 45
                MsgId = vbNullString
                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imnumNumber(8).Focus()
                '/////追加 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                '登録番号（地区）レングスチェックエラー
            Case 46
                MsgId = "K000E43"
                ' MODIFIED esaki
                SSAT.SelectedTab = SSAT.TabPages(1)
                cboCboBox(4).Focus()
                '/////追加 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
                'お客様未選択
            Case 47
                MsgId = "ZK01E52"
                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
                '下取車日付ﾁｪｯｸ　下取り仕入日 < 成約日
            Case 48
                MsgId = "ZK01E54"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
        End Select

        'エラーメッセージを表示
        If MsgId = "ZK01E15" Or MsgId = "ZK01E39" Or MsgId = "ZK01E40" Then
            nRet = ZZ00_Com.com_showMessage(MsgId, Myhwnd, RetErrBtn, ErrInf)
        ElseIf MsgId <> vbNullString Then
            nRet = ZZ00_Com.com_showMessage(MsgId, Myhwnd, RetErrBtn)
        End If

    End Sub

    '--------------------------------------
    '概要
    '共通処理（仕入・下取））への引継データクリア処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：stZkRegData     ,I, クリア対象の構造体
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/21
    '--------------------------------------
    Private Sub clearZKREGDATA(ByRef stZkRegData As hitosbuy.strZKREGDATA)

        On Error Resume Next
        Err.Clear()

        With stZkRegData
            .str_sprstc_cd = ""
            .str_spr_typecd = ""
            .str_gds_typecd = ""
            .str_spr_usedcd = ""
            .str_buyer_cd = ""
            .str_spr_date = ""
            .str_maker_cd = ""
            .str_store_ctgcd = ""
            .str_cat_ctgcd = ""
            .str_gds_model = ""
            .str_gds_typenm = ""
            .str_gds_clr = ""
            .str_gds_year = ""
            .str_hm_model = ""
            .str_hm_type = ""
            .str_hm_hes = ""
            .str_spr_frmhed = ""
            .str_spr_frmno = ""
            .str_gds_enghed = ""
            .str_gds_engno = ""
            .str_gds_ted = ""
            .str_spr_dist = ""
            .str_spr_prc = ""
            .str_spr_prctypecd = ""
            .str_spr_tax = ""
            .str_spr_prctaxfree = ""
            .str_spr_prcmod = ""
            .str_spr_rprprc = ""
            .str_spr_stcprc = ""
            .str_std_prc = ""
            .str_wh_cd = ""
            .str_spr_whdate = ""
            .str_spr_exaper = ""
            .str_gds_rgtarea = ""
            .str_gds_rgtkana = ""
            .str_gds_rgtno = ""
            .str_gds_rgtfstdate = ""
            .str_gds_rgtdate = ""
            .str_gds_motlmt = ""
            .str_gds_callmt = ""
            .str_frmhwnd = 0
            '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
            .str_buyertypecd = ""
            .str_cstcd = ""
            '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
        End With

    End Sub

    '--------------------------------------
    '概要
    '仕入情報削除ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/21
    '       修正        2001/12/11　削除年月日を指定できるよう修正
    '       修正        2001/12/13　故障処理票IT12-009対応
    '       修正        2001/12/17　削除対象車両が加修済の場合に対応
    '       修正        2002/11/01　Ver2.01　HST20-0013対応
    '--------------------------------------
    Private Sub btnStcDel_Click() Handles btnStcDel.Click

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim SysDate As String = "" '今回使用するシステム日時
        Dim deldate As String = "" 'ポップアップで入力された削除年月日

        On Error Resume Next
        Err.Clear()

        '仕入管理画面を抑止する
        Me.Enabled = False

        '*****追加_S 2001/12/17 橋本
        '加修情報存在確認処理を呼び出す
        nRet = chkAddRepExist()
        If nRet <> SUCCESS Then
            Me.Enabled = True
            Exit Sub
        End If
        '*****追加_E 2001/12/17 橋本

        '削除確認のメッセージを表示する
        nRet = ZZ00_Com.com_showMessage("ZK01Q22", Myhwnd, RetErrBtn)

        'キャンセルされた場合、画面表示はそのままで処理を抜ける
        If RetErrBtn = MsgBoxResult.Cancel Then
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '*****修正_S 2001/12/11 橋本

        '削除年月日入力ダイアログを出力し削除年月日を取得
        deldate = getDate()

        '削除年月日が妥当な範囲内にない場合、チェックエラーとする
        '月締め済みの日付にかかっている場合
        If CDate6(deldate) < g_CtlDate Then
            nRet = ZZ00_Com.com_showMessage("ZK01E39", Myhwnd, RetErrBtn, "削除年月日")
            Me.Enabled = True
            Exit Sub
        End If
        '未来日の場合
        If CDate6(deldate) >= CDate6(Format6(DateAdd6("m", 1, Now), "YYYY/MM/01")) Then
            nRet = ZZ00_Com.com_showMessage("ZK01E40", Myhwnd, RetErrBtn, "削除年月日")
            Me.Enabled = True
            Exit Sub
        End If

        '*****修正_S 2001/12/13 橋本 故障処理票IT12-009対応
        If BeforeChgArrey(38) = "1" Then
            '委託車両の場合、入庫年月日より過去日付は設定不可
            '/////修正 2002/11/01 橋本 Ver2.01 HST20-0013対応_S /////
            If CDate6(deldate) < CDate6(BeforeChgArrey(26)) Then
                '/////修正 2002/11/01 橋本 Ver2.01 HST20-0013対応_E /////
                nRet = ZZ00_Com.com_showMessage("ZK01E46", Myhwnd, RetErrBtn, "入庫年月日")
                Me.Enabled = True
                Exit Sub
            End If
        Else
            '買取、下取車両の場合、仕入年月日より過去日付は設定不可
            '/////修正 2002/11/01 橋本 Ver2.01 HST20-0013対応_S /////
            If CDate6(deldate) < CDate6(BeforeChgArrey(24)) Then
                '/////修正 2002/11/01 橋本 Ver2.01 HST20-0013対応_E /////
                nRet = ZZ00_Com.com_showMessage("ZK01E46", Myhwnd, RetErrBtn, "仕入年月日")
                Me.Enabled = True
                Exit Sub
            End If
        End If
        '*****修正_E 2001/12/13 橋本 故障処理票IT12-009対応

        'トランザクションを開始する
        SysDb.BeginTrans()

        '今回使用するシステム日時を保存する
        SysDate = Format6(Now, "YYYY/MM/DD hh:nn:ss")

        '仕入在庫情報TBL削除フラグ更新処理を呼び出す
        nRet = updStockDelFlg(SysDate, deldate)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '仕入在庫情報TBLマイナス入庫登録処理を呼び出す
        nRet = insStockMinusData(SysDate, deldate)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '車両履歴TBL削除フラグ更新処理を呼び出す
        nRet = updCarHstDelFlg(SysDate)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '車両情報TBL削除フラグ更新処理を呼び出す
        nRet = updCarDelFlg(SysDate)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '保証IDTBL削除フラグ更新処理を呼び出す
        nRet = updHsyoDelFlg(SysDate)

        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '削除対象の仕入在庫情報が「中古／下取」の場合、下取車管理TBLを下取登録前の状態に戻す
        If BeforeChgArrey(38) = "2" And BeforeChgArrey(39) = "1" Then
            nRet = updUsedCarDelFlg(SysDate)

            If nRet <> SUCCESS Then
                'トランザクションをロールバックする
                SysDb.RollbackTrans()
                '仕入管理画面抑止を解除する
                Me.Enabled = True
                Exit Sub
            End If
        End If
        '*****修正_E 2001/12/11 橋本

        '仕入管理画面をクリアする(新規画面表示処理を呼び出す)
        nRet = makNewScreen()

        'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
        If nRet <> SUCCESS Then
            'トランザクションをロールバックする
            SysDb.RollbackTrans()
            'エラーメッセージを表示する
            ErrMod = "btnStcDel_Click.makNewScreen"
            ErrNum = CStr(Err.Number)
            ErrDes = "画面クリア失敗"
            nRet = ZZ00_Com.com_showMessage("K000W01", Myhwnd, RetErrBtn, MyId, ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call set_ContEnable()
            '仕入管理画面抑止を解除する
            Me.Enabled = True
            Exit Sub
        End If

        '変更前データ取得処理を呼び出す。
        Call setBefDataChg()

        'トランザクションをコミットする
        SysDb.CommitTrans()

        '削除完了のメッセージを表示する
        nRet = ZZ00_Com.com_showMessage("K000I32", Myhwnd, RetErrBtn, "仕入情報")

        '仕入管理画面の抑止を解除する
        Me.Enabled = True

    End Sub

    '--------------------------------------
    '概要
    '仕入在庫情報TBL削除フラグ更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '         ：DelDate     ,I, 削除年月日
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/21
    '       修正　　    2001/12/11　削除年月日の更新を追加
    '--------------------------------------
    Private Function updStockDelFlg(ByRef SysDate As String, ByRef deldate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        updStockDelFlg = FAILURE

        'SQL文の作成
        strSQL = "SELECT del_flg,last_update,del_date FROM TTB_SPRSTCINF WHERE "
        strSQL = strSQL & "sprstc_cd = " & ZZ00_Com.com_convSQL(Me.imtxtText(0).Text) & " AND "
        strSQL = strSQL & "last_update = #" & g_ZkLstUpd.lstupd_stockinf & "#"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '他端末更新エラーとし、エラーメッセージを表示して処理を終了する
                nRet = ZZ00_Com.com_showMessage("K000E12", Myhwnd, RetErrBtn)
                rs.Close()
                rs = Nothing
                Exit Function
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "仕入・在庫情報更新")
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveFirst()
        rs.Fields("del_flg").Value = -1
        rs.Fields("last_update").Value = CDate6(SysDate)
        rs.Fields("del_date").Value = CDate6(deldate)

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "仕入・在庫情報更新")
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
    '仕入在庫情報TBLマイナス入庫登録処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '         ：iptDelDate  ,I, 削除年月日
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/21
    '       修正　　    2001/12/11　削除年月日を追加
    '--------------------------------------
    Private Function insStockMinusData(ByRef SysDate As String, ByRef iptDelDate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim NewStcCd As String = "" '   仕入在庫情報番号
        Dim wk As Integer '   仕入在庫情報番号取得用作業領域

        Dim frmhed As String = "" '   フレームナンバーHEAD
        Dim frmno As String = "" '   フレームナンバー
        Dim UsedCd As String = "" '   新中区分コード
        Dim typecd As String = "" '   仕入区分コード
        Dim sellstat As String = "" '   売上状態コード
        Dim buyercd As String = "" '   仕入先コード
        Dim sprdate As String = "" '   仕入年月日
        Dim sprdist As String = "" '   走行距離
        Dim sprprc As String = "" '   仕入価格
        Dim prctypecd As String = "" '   税込税抜区分コード
        Dim prcmod As String = "" '   仕切修正
        Dim rprprc As String = "" '   加修費
        Dim stcprc As String = "" '   商品原価
        Dim prc As String = "" '   標準小売価格
        Dim prctaxfree As String = "" '   仕入価格(税抜額)
        Dim tax As String = "" '   消費税額
        Dim whcd As String = "" '   置場所コード
        Dim whdate As String = "" '   入庫年月日
        Dim exaper As String = "" '   完検証有効期限
        Dim selldate As String = "" '   売上年月日
        Dim delflg As String = "" '   削除フラグ
        Dim lastupd As String = "" '   最終更新日時
        Dim deldate As String = "" '   削除年月日
        Dim targetCd As String = "" '   削除対象仕入在庫情報番号
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        Dim buyertypecd As String = "" '   仕入先区分番号
        Dim cstcd As String = "" '   お客様コード
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        On Error Resume Next
        Err.Clear()

        'SQL文作成用に、入力項目を変数に格納する
        targetCd = ZZ00_Com.com_convSQL(imtxtText(0).Text)
        frmhed = ZZ00_Com.com_convSQL(imtxtText(4).Text)
        frmno = ZZ00_Com.com_convSQL(imtxtText(5).Text)

        UsedCd = "" & ZZ00_Com.com_convSQL(BeforeChgArrey(39)) & ""
        typecd = "" & ZZ00_Com.com_convSQL(BeforeChgArrey(38)) & ""
        sellstat = "'0'"

        If BeforeChgArrey(32) = vbNullString Then
            buyercd = "NULL"
        Else
            buyercd = BeforeChgArrey(32)
        End If

        If BeforeChgArrey(16) = vbNullString Then
            sprdist = "NULL"
        Else
            '/////修正 2004/08/25 江崎 問合せNo.52.53 対応_S /////
            sprdist = CInt(BeforeChgArrey(16))
            '/////修正 2004/08/25 江崎 問合せNo.52.53 対応_E /////
        End If

        prctypecd = "" & ZZ00_Com.com_convSQL(BeforeChgArrey(40)) & ""

        sprprc = CStr(CInt(BeforeChgArrey(17)) * -1) '仕入価格（必須）
        tax = CStr(CInt(BeforeChgArrey(18)) * -1) '消費税（必須）
        prctaxfree = CStr(CInt(BeforeChgArrey(19)) * -1) '仕入価格税抜（必須）
        prcmod = CStr(CInt(BeforeChgArrey(20)) * -1) '仕切修正（必須でない）
        rprprc = CStr(CInt(BeforeChgArrey(21)) * -1) '加修費（必須でない）
        stcprc = CStr(CInt(BeforeChgArrey(22)) * -1) '商品原価（必須）
        prc = CStr(BeforeChgArrey(23)) '標準小売価格（必須でない）

        If BeforeChgArrey(34) = vbNullString Then '置場所
            whcd = "NULL"
        Else
            whcd = BeforeChgArrey(34)
        End If

        If BeforeChgArrey(26) = "____/__/__" Then '入庫年月日
            whdate = "NULL"
        Else
            whdate = "#" & Format6(BeforeChgArrey(26), "YYYY/MM/DD hh:nn:ss") & "#"
        End If

        If BeforeChgArrey(25) = "____/__/__" Then '完検証有効期限
            exaper = "NULL"
        Else
            exaper = "#" & Format6(BeforeChgArrey(25), "YYYY/MM/DD hh:nn:ss") & "#"
        End If

        selldate = "NULL" '売上年月日
        delflg = "-1" '削除フラグ
        lastupd = "#" & SysDate & "#" '最終更新日時
        deldate = "#" & Format6(iptDelDate, "YYYY/MM/DD hh:nn:ss") & "#" '削除年月日

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        buyertypecd = "" & ZZ00_Com.com_convSQL(BeforeChgArrey(41)) & ""
        If BeforeChgArrey(42) = vbNullString Then
            cstcd = "NULL"
        Else
            cstcd = "" & ZZ00_Com.com_convSQL(BeforeChgArrey(42)) & ""
        End If
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '仕入在庫情報番号を採番する
        'SQL文の作成
        strSQL = "SELECT MAX(sprstc_cd) FROM TTB_SPRSTCINF"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                If IsNull6(rs.Fields(0).Value) = True Then
                    NewStcCd = "S000000000"
                Else
                    NewStcCd = rs.Fields(0).Value
                End If
                rs.Close()
                rs = Nothing
                ''      Case 1      '該当レコードなしの場合（ありえない）
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "マイナス入庫情報登録")
                Return FAILURE
        End Select

        wk = CInt(VB.Right(NewStcCd, 9)) + 1
        NewStcCd = "'" & "S" & Format6(wk, "000000000") & "'"

        '仕入在庫情報TBLにマイナス入庫情報を登録する
        'SQL文の作成
        strSQL = "INSERT INTO TTB_SPRSTCINF ("
        strSQL &= "sprstc_cd,spr_frmhed,spr_frmno,spr_usedcd,spr_typecd,"
        strSQL &= "sell_statcd,buyer_cd,spr_date,spr_dist,spr_prc,spr_prctypecd,"
        strSQL &= "spr_prcmod,spr_rprprc,spr_stcprc,std_prc,spr_prctaxfree,spr_tax,"
        strSQL &= "wh_cd,spr_whdate,spr_exaper,spr_selldate,del_flg,last_update,"
        '/////修正 2004/02/09 江崎 Ver3.00 調整項目No109 対応_S /////
        strSQL &= "del_date,target_cd,buyer_type_cd,cst_cd"
        '/////修正 2004/02/09 江崎 Ver3.00 調整項目No109 対応_E /////
        strSQL &= " ) VALUES ( "
        strSQL = strSQL & NewStcCd & "," & frmhed & "," & frmno & "," & UsedCd & ","
        strSQL = strSQL & typecd & "," & sellstat & "," & buyercd & "," & deldate & ","
        strSQL = strSQL & sprdist & "," & sprprc & "," & prctypecd & "," & prcmod & ","
        strSQL = strSQL & rprprc & "," & stcprc & "," & prc & "," & prctaxfree & ","
        strSQL = strSQL & tax & "," & whcd & "," & whdate & "," & exaper & "," & selldate & ","
        strSQL = strSQL & delflg & "," & lastupd & ","
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        strSQL = strSQL & deldate & "," & targetCd & "," & buyertypecd & "," & cstcd & ")"
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////

        '（共通）レコードセット作成処理にて、SQL文を実行（INSERT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '処理が正常に終了した場合
                rs.Close()
                rs = Nothing
                ''      Case 1      '該当レコードなしの場合（ありえない）
            Case 2 'ロックエラーの場合
                nRet = ZZ00_Com.com_showMessage("K000E28", Myhwnd, RetErrBtn)
                rs.Close()
                rs = Nothing
                Return FAILURE
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "マイナス入庫情報登録")
                Return FAILURE
        End Select

        '返り値にSUCCESSをセット
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '車両履歴TBL削除フラグ更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/22
    '--------------------------------------
    Private Function updCarHstDelFlg(ByRef SysDate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim cnt As Short 'カウンタ
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        Dim NewStcCd As String = "" '仕入在庫情報番号
        Dim frmhed As String = "" 'フレームナンバーHEAD
        Dim frmno As String = "" 'フレームナンバー

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        updCarHstDelFlg = FAILURE

        'SQL文作成用に、画面入力項目を変数に格納する
        NewStcCd = "" & ZZ00_Com.com_convSQL(imtxtText(0).Text) & ""
        frmhed = ZZ00_Com.com_convSQL(imtxtText(4).Text)
        frmno = ZZ00_Com.com_convSQL(imtxtText(5).Text)

        'SQL文の作成
        strSQL = "SELECT gds_hstcd,del_flg,last_update FROM HTB_GDSHST WHERE "
        strSQL = strSQL & "gds_frmhed = " & frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & frmno & " AND "
        strSQL = strSQL & "bsn_cd = " & NewStcCd

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行
            Case 1 '該当レコードなしの場合
                '履歴が存在しないので、削除処理必要なし
                rs.Close()
                rs = Nothing
                Return SUCCESS
                ''      Case 2      'ロックエラーの場合（ありえない）
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "車両履歴削除")
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveLast()
        rs.MoveFirst()
        For cnt = 0 To rs.RecordCount - 1
            rs.Fields("del_flg").Value = -1
            rs.Fields("last_update").Value = CDate6(SysDate)
            rs.Update()
            rs.MoveNext()
        Next

        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "車両履歴削除")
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
    '車両情報TBL削除フラグ更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/22
    '--------------------------------------
    Private Function updCarDelFlg(ByRef SysDate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim cnt As Short 'カウンタ
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim rsOwn As ADODB.Recordset '（共通）レコードセット作成処理で使用

        Dim NewStcCd As String = "" '仕入在庫情報番号
        Dim frmhed As String = "" 'フレームナンバーHEAD
        Dim frmno As String = "" 'フレームナンバー
        Dim GetCstCd As String = "" 'お客様コード

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        updCarDelFlg = FAILURE

        'SQL文作成用に、画面入力項目を変数に格納する
        frmhed = ZZ00_Com.com_convSQL(imtxtText(4).Text)
        frmno = ZZ00_Com.com_convSQL(imtxtText(5).Text)

        'SQL文の作成
        strSQL = "SELECT * FROM TTB_GDSINF WHERE "
        strSQL = strSQL & "gds_frmhed = " & frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & frmno '& " AND "

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '他端末更新エラーとし、エラーメッセージを表示して処理を終了する
                nRet = ZZ00_Com.com_showMessage("K000E12", Myhwnd, RetErrBtn)
                rs.Close()
                rs = Nothing
                Exit Function
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "車両情報削除")
                Exit Function
        End Select

        If rs.Fields("del_flg").Value <> 0 Or rs.Fields("last_update").Value <> CDate6(g_ZkLstUpd.lstupd_carinf) Then
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        '*****追加_S　2001/12/18　橋本
        '削除対象の仕入在庫情報が「中古／買取・委託」の場合、所有者履歴TBLを仕入登録前の状態に戻す
        If (BeforeChgArrey(38) = "0" Or BeforeChgArrey(38) = "1") And BeforeChgArrey(39) = "1" Then
            'SQL文を作成
            strSQL = "SELECT * FROM HST_OWNHST WHERE "
            strSQL = strSQL & "own_frmhed = " & frmhed & " AND "
            strSQL = strSQL & "own_frmno  = " & frmno & " AND "
            strSQL &= "del_flg    = 0 AND "
            strSQL = strSQL & "own_hstcd  = (" & "SELECT MAX(own_hstcd) FROM HST_OWNHST WHERE " & "own_frmhed = " & frmhed & " AND " & "own_frmno  = " & frmno & " AND " & "del_flg = 0)"

            'レコードセット作成処理にて、SQL文を実行（SELECT）
            nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rsOwn)

            Select Case nRet
                Case 0 '該当レコードありの場合、保有を復活させる

                    '保有終了年月日を削除する
                    If IsNull6(rsOwn.Fields("own_enddate").Value) = False Then
                        rsOwn.Fields("own_enddate").Value = Null6
                        rsOwn.Fields("last_update").Value = CDate6(SysDate)
                        Err.Clear()
                        rsOwn.Update()
                        If Err.Number <> 0 Then
                            nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "所有者履歴情報更新")
                            Exit Function
                        End If
                    End If

                    '該当のお客様コードを取得
                    If IsNull6(rsOwn.Fields("cst_cd").Value) = True Then
                        GetCstCd = vbNullString
                    Else
                        GetCstCd = rsOwn.Fields("cst_cd").Value
                    End If

                Case 1 '該当レコードなしの場合
                    '処理必要なし
                Case Else 'その他のエラーの場合
                    If nRet <> 3 Then
                        rsOwn.Close()
                        rsOwn = Nothing
                    End If
                    nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "所有者履歴情報更新")
                    Exit Function
            End Select

            rsOwn.Close()
            rsOwn = Nothing

        End If

        'レコードセットに更新データを代入する
        rs.MoveFirst()

        '*****修正_S 2001/12/18 橋本

        '削除対象の仕入在庫情報が中古の場合、削除は未削除で更新する
        If BeforeChgArrey(39) = "1" Then
            rs.Fields("del_flg").Value = 0
        Else
            rs.Fields("del_flg").Value = -1
        End If

        '削除対象の仕入在庫情報が「中古／買取・委託」の場合、お客様コードを復活させる
        If (BeforeChgArrey(38) = "0" Or BeforeChgArrey(38) = "1") And BeforeChgArrey(39) = "1" And GetCstCd <> vbNullString Then
            rs.Fields("cst_cd").Value = GetCstCd
        End If

        '*****修正_E 2001/12/18 橋本

        rs.Fields("last_update").Value = CDate6(SysDate)

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "車両情報削除")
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
    'メニューへ戻るボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/22
    '--------------------------------------
    Private Sub btnBackMenu_Click() Handles btnBackMenu.Click

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '画面遷移確認メッセージ表示処理を呼び出す
        nRet = askMoveNext("在庫管理メニュー画面")

        '遷移不可の場合、処理を抜ける
        If nRet <> MsgBoxResult.Ok Then
            Exit Sub
        End If

        '遷移先にメインメニュー画面をセット
        g_NextScreenId = "ZK31"

        Unload6(Me)

    End Sub

    '--------------------------------------
    '概要
    '×ボタンクリック処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：なし
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/22
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '閉じるボタンがクリックされた場合、処理を実行する
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then

            '画面遷移確認メッセージ表示処理を呼び出す
            nRet = askMoveNext("在庫管理メニュー画面")

            '遷移不可の場合、処理を抜ける
            If nRet <> MsgBoxResult.Ok Then
                'アンロードをキャンセルする（0以外をセット）
                Cancel = 1
                Exit Sub
            End If

            '遷移先にメインメニュー画面をセット
            g_NextScreenId = "ZK31"

        End If

        '##修正_S 2001/12/14 橋本 故障処理票IT12-038対応
        '前画面から引き継いだ情報をクリアする
        g_ArgvPreFrmId = vbNullString
        g_ArgvCstCd = vbNullString
        g_ArgvFrmHed = vbNullString
        g_ArgvFrmNo = vbNullString
        g_ArgvBsnCd = vbNullString
        '##修正_E 2001/12/14 橋本 故障処理票IT12-038対応

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        nRet = ZZ00_Com.com_PutWindowState("ZK01", Me.WindowState)
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        'EXCLUDED: Me = Nothing

    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
    ' MODIFIED esaki
    Private Sub SSAT_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SSAT.SelectedIndexChanged
        'TODO :Private Sub SSAT_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles SSAT.TabClick

        On Error Resume Next
        Err.Clear()

        Dim i As Integer

        For i = 0 To CInt(SSAT.TabCount) - 1
            SSAT.TabPages(i).Image = hitosstk.My.Resources.Resources.bmp9004
        Next

        SSAT.SelectedTab.Image = hitosstk.My.Resources.Resources.bmp9007

    End Sub

    '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    'xComboコントロールフォーカス取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：フォーカスを取得したコントロールのインデックス
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/23
    '--------------------------------------
    Private Sub cboCboBox_GotFocus(ByRef Index As Short)
        Dim nRet As Short
        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        Select Case Index
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            Case 0, 1, 2, 3, 4
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                GotCombo(Index + 1) = cboCboBox(Index).SelectedIndex
            Case Else
                GotCombo(Index + 1) = cboCboBox(Index).Text
        End Select

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '--------------------------------------
    '概要
    'xDropコントロールフォーカス取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：フォーカスを取得したコントロールのインデックス
    '返り値   ：なし
    '履歴
    '       新規作成    2001/10/23
    '--------------------------------------
    Private Sub cboDrop_GotFocus(ByRef Index As Short)
        Dim nRet As Short
        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        Select Case Index
            Case 0, 2
                GotDrop(Index + 1) = cboDrop(Index).SelectedIndex
            Case Else
                GotDrop(Index + 1) = cboDrop(Index).Text
        End Select

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '商品マスタ情報取得処理
    '担当者
    '橋本真矢
    '返り値：処理結果    正常：SUCCESS
    '                   異常：FAILURE
    '履歴
    '       新規作成    2001/10/25
    '       修正        2001/11/12　新車、中古車の場合で自動表示対象項目を切り替える
    '       修正        2001/11/30　ＯＴ故障対応（自動表示確認契機の統一）
    '--------------------------------------
    Private Function getHmInf() As Short

        Dim nRet As Short '処理結果コード
        Dim cnt As Short 'カウンタ
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim d_hmModel As String = "" '社内機種
        Dim d_hmType As String = "" '社内タイプ
        Dim d_hmHes As String = "" 'HES名
        Dim d_GdsTed As Integer '排気量
        Dim d_StdPrc As Decimal '標準小売価格
        Dim d_StdWsPrc As Decimal '基本仕切価格
        Dim d_FrmHed As String = "" 'フレームナンバーHEAD
        Dim d_EngHed As String = "" 'エンジンナンバーHEAD
        Dim Wk_Kubun As String = "" '商品情報自動表示用退避データ格納領域（商品区分）
        Dim Wk_Maker As String = "" '商品情報自動表示用退避データ格納領域（メーカー）
        Dim Wk_Kishu As String = "" '商品情報自動表示用退避データ格納領域（機種）
        Dim Wk_Type As String = "" '商品情報自動表示用退避データ格納領域（タイプ）
        Dim Wk_Color As String = "" '商品情報自動表示用退避データ格納領域（カラー）
        Dim Wk_Year As String = "" '商品情報自動表示用退避データ格納領域（年式）
        Dim WkMsg As String = "" 'メッセージ編集用一時領域

        On Error Resume Next
        Err.Clear()

        '仕入管理画面が抑止されている場合は、システムによる画面再表示中と判断し、
        '本処理は実行しない
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Return SUCCESS
        End If

        '検索前のキー項目の状態を退避しておく
        Wk_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
        Wk_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
        Wk_Kishu = cboCboBox(0).Text
        Wk_Type = cboCboBox(1).Text
        Wk_Color = cboCboBox(2).Text
        Wk_Year = cboCboBox(3).Text

        '処理必要性判定
        If Before_Kubun = Wk_Kubun And Before_Maker = Wk_Maker And Before_Kishu = Wk_Kishu And Before_Type = Wk_Type And Before_Color = Wk_Color And Before_Year = Wk_Year Then
            Return SUCCESS
        End If

        '確認メッセージ出力必要性判定
        '確認メッセージ必要で初期化
        WkMsg = "HITSUYOU"
        'フレームナンバー活性時
        If imtxtText(4).Enabled = True Then
            '新中区分が新車の場合
            If optUsedDiv(0).Value = True Then
                If imtxtText(1).Text = vbNullString And imtxtText(2).Text = vbNullString And imtxtText(3).Text = vbNullString And imtxtText(4).Text = vbNullString And imtxtText(6).Text = vbNullString And String.IsNullOrEmpty(imnumNumber(0).Value) = True And String.IsNullOrEmpty(imnumNumber(1).Value) = True And cboDrop(3).SelectedIndex = -1 And cboDrop(4).SelectedIndex = -1 And (String.IsNullOrEmpty(imnumNumber(2).Value) = True Or imnumNumber(2).Value = 0) And (String.IsNullOrEmpty(imnumNumber(8).Value) = True Or imnumNumber(8).Value = 0) Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
            Else
                '新中区分が中古車の場合
                If imtxtText(1).Text = vbNullString And imtxtText(2).Text = vbNullString And imtxtText(3).Text = vbNullString And imtxtText(4).Text = vbNullString And imtxtText(6).Text = vbNullString And String.IsNullOrEmpty(imnumNumber(0).Value) = True And String.IsNullOrEmpty(imnumNumber(1).Value) = True And cboDrop(3).SelectedIndex = -1 And cboDrop(4).SelectedIndex = -1 Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
            End If
            'フレームナンバー非活性時
        Else
            '新中区分が新車の場合
            If optUsedDiv(0).Value = True Then
                If imtxtText(1).Text = vbNullString And imtxtText(2).Text = vbNullString And imtxtText(3).Text = vbNullString And imtxtText(6).Text = vbNullString And String.IsNullOrEmpty(imnumNumber(0).Value) = True And String.IsNullOrEmpty(imnumNumber(1).Value) = True And cboDrop(3).SelectedIndex = -1 And cboDrop(4).SelectedIndex = -1 And (String.IsNullOrEmpty(imnumNumber(2).Value) = True Or imnumNumber(2).Value = 0) And (String.IsNullOrEmpty(imnumNumber(8).Value) = True Or imnumNumber(8).Value = 0) Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
            Else
                '新中区分が中古車の場合
                If imtxtText(1).Text = vbNullString And imtxtText(2).Text = vbNullString And imtxtText(3).Text = vbNullString And imtxtText(6).Text = vbNullString And String.IsNullOrEmpty(imnumNumber(0).Value) = True And String.IsNullOrEmpty(imnumNumber(1).Value) = True And cboDrop(3).SelectedIndex = -1 And cboDrop(4).SelectedIndex = -1 Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
            End If
        End If

        '画面に入力された商品区分、メーカー、商品機種、商品タイプ、カラー、年式をキーにSQL文を作成
        strSQL = "SELECT hm_model,hm_type,hm_hes,gds_frmhed,gds_enghed,"
        strSQL &= "gds_ted,std_prc,std_wsprc,cat_ctgcd,store_ctgcd "
        strSQL &= "FROM MTB_GDSINF WHERE "
        strSQL = strSQL & "gds_typecd = " & Wk_Kubun & " AND "
        strSQL = strSQL & "maker_cd = " & Wk_Maker & " AND "
        strSQL = strSQL & "gds_model = " & ZZ00_Com.com_convSQL(Wk_Kishu) & " AND "
        strSQL = strSQL & "gds_type = " & ZZ00_Com.com_convSQL(Wk_Type) & " AND "
        strSQL = strSQL & "gds_clr = " & ZZ00_Com.com_convSQL(Wk_Color) & " AND "
        If cboCboBox(3).Text = vbNullString Then
            strSQL &= "gds_year IS NULL"
        Else
            strSQL = strSQL & "gds_year = " & ZZ00_Com.com_convSQL(Wk_Year)
        End If

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0
                '社内機種
                If IsNull6(rs.Fields("hm_model").Value) = True Then
                    d_hmModel = vbNullString
                Else
                    d_hmModel = rs.Fields("hm_model").Value
                End If
                If imtxtText(1).Text <> d_hmModel Then
                    imtxtText(1).Text = d_hmModel
                End If

                '社内タイプ
                If IsNull6(rs.Fields("hm_type").Value) = True Then
                    d_hmType = vbNullString
                Else
                    d_hmType = rs.Fields("hm_type").Value
                End If
                If imtxtText(2).Text <> d_hmType Then
                    imtxtText(2).Text = d_hmType
                End If

                'HES名
                If IsNull6(rs.Fields("hm_hes").Value) = True Then
                    d_hmHes = vbNullString
                Else
                    d_hmHes = rs.Fields("hm_hes").Value
                End If
                If imtxtText(3).Text <> d_hmHes Then
                    imtxtText(3).Text = d_hmHes
                End If

                'フレームナンバーＨＥＡＤ
                'フレームナンバーの入力域が活性の場合のみ自動表示する
                If imtxtText(4).Enabled = True Then
                    If IsNull6(rs.Fields("gds_frmhed").Value) = True Then
                        d_FrmHed = vbNullString
                    Else
                        d_FrmHed = rs.Fields("gds_frmhed").Value
                    End If
                    If imtxtText(4).Text <> d_FrmHed And imtxtText(4).Enabled = True And d_FrmHed <> vbNullString Then
                        imtxtText(4).Text = d_FrmHed
                    End If
                End If

                'エンジンナンバーＨＥＡＤ
                If IsNull6(rs.Fields("gds_enghed").Value) = True Then
                    d_EngHed = vbNullString
                Else
                    d_EngHed = rs.Fields("gds_enghed").Value
                End If
                If imtxtText(6).Text <> d_EngHed And d_EngHed <> vbNullString Then
                    imtxtText(6).Text = d_EngHed
                End If

                '排気量
                If IsNull6(rs.Fields("gds_ted").Value) = True Then
                    If imnumNumber(0).Value Is Nothing Then
                        imnumNumber(0).Text = vbNullString
                    End If
                Else
                    If imnumNumber(0).Value Is Nothing Then
                        'modified yukuta start
                        imnumNumber(0).Value = CDec(rs.Fields("gds_ted").Value)
                    Else
                        If imnumNumber(0).Value <> CDec(rs.Fields("gds_ted").Value) Then
                            imnumNumber(0).Value = CDec(rs.Fields("gds_ted").Value)
                        End If
                        'modified yukuta end
                    End If
                End If

                '自店カテゴリ
                If IsNull6(rs.Fields("store_ctgcd").Value) = True Then
                    cboDrop(3).SelectedIndex = -1
                Else
                    Call ZK_seekCboItem(cboDrop(3), rs.Fields("store_ctgcd").Value, m_StrCtgcd)
                End If

                'カタログカテゴリ
                If IsNull6(rs.Fields("cat_ctgcd").Value) = True Then
                    cboDrop(4).SelectedIndex = -1
                Else
                    Call ZK_seekCboItem(cboDrop(4), rs.Fields("cat_ctgcd").Value, m_ClgCtgcd)
                End If

                '新中区分に新車が選択されている場合のみ反映する項目
                If optUsedDiv(0).Value = True Then
                    '基本仕切価格→仕入価格へ反映
                    If IsNull6(rs.Fields("std_wsprc").Value) = False And rs.Fields("std_wsprc").Value <> 0 Then
                        imnumNumber(2).Value = rs.Fields("std_wsprc").Value
                    End If
                    '標準小売価格→標準小売価格に反映
                    If IsNull6(rs.Fields("std_prc").Value) = False And rs.Fields("std_prc").Value <> 0 Then
                        imnumNumber(8).Value = rs.Fields("std_prc").Value
                    End If
                Else
                End If
                rs.Close()
                rs = Nothing
            Case Else
                '正常以外の場合、自動表示は行わない
                '該当レコードなしの場合
                If nRet = 1 Then
                    rs.Close()
                    rs = Nothing
                End If
                If WkMsg = "HITSUYOU" Then
                    '社内機種
                    imtxtText(1).Text = vbNullString
                    '社内タイプ
                    imtxtText(2).Text = vbNullString
                    'HES名
                    imtxtText(3).Text = vbNullString
                End If

        End Select

        '検索後のキー項目の状態を退避しておく
        Before_Kubun = Wk_Kubun
        Before_Maker = Wk_Maker
        Before_Kishu = Wk_Kishu
        Before_Type = Wk_Type
        Before_Color = Wk_Color
        Before_Year = Wk_Year

        '返り値にSUCCESSを設定
        Return SUCCESS

        '***エラーが発生した場合でも、処理を続行する。

    End Function

    '--------------------------------------
    '概要
    'imDateコントロール編集処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：編集されコントロールのIndex
    '返り値：なし
    '履歴
    '       新規作成    2001/11/01
    '--------------------------------------
    Private Sub imdateDate_Change(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        If IsDate6(imdateDate(Index).Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '--------------------------------------
    '概要
    'imDateコントロールキープレス処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：対象のコントロールのIndex
    '      ：押下されたキーのアスキーコード
    '返り値：なし
    '履歴
    '       新規作成    2001/11/01
    '--------------------------------------
    Private Sub imdateDate_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)

        On Error Resume Next
        Err.Clear()

        '自動表示中はイベントを退避する
        If Me.Enabled = False Or FormLoadFlg = LOADING Then
            Exit Sub
        End If

        If IsDate6(imdateDate(Index).Text) Then
            If KeyAscii <> VBRUN.KeyCodeConstants.vbKeyDelete And KeyAscii <> VBRUN.KeyCodeConstants.vbKeyBack Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '--------------------------------------
    '概要
    'imNumberコントロールキープレス処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：対象のコントロールのIndex
    '      ：押下されたキーのアスキーコード
    '返り値：なし
	'履歴
    '       新規作成    2001/11/01
    '--------------------------------------
    Private Sub imnumNumber_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)

        On Error Resume Next
        Err.Clear()

        If VB.Left(imnumNumber(Index).Text, 1) = "-" And Len6(imnumNumber(Index).Text) = 2 And (KeyAscii = 8 Or KeyAscii = 46) Then

            imnumNumber(Index).Clear()

        End If

    End Sub

    '--------------------------------------
    '概要
    '自動表示実行確認処理（商品選択からの引継データ）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：rs         ,I,選択画面より引き継いだ情報
    '返り値：処理結果    CHG_ARI（変更あり）、CHG_NASI（変更なし）、IPT_NASI（入力なし）
    '履歴
    '       新規作成    2001/11/29
    '--------------------------------------
    Private Function cmpSelectDataGds(ByRef rs As ADODB.Recordset) As Short

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '返り値を変更無しで初期化する
        cmpSelectDataGds = CHG_NASI

        '画面上の更新対象項目が全て未入力の場合は変更なしと判断する
        nRet = chkEmpty("GDS")
        If nRet = IPT_NASI Then
            Return IPT_NASI
        End If

        'xComboの選択内容と引継ぎデータを比較する
        '機種
        If IsNull6(rs.Fields("gds_model").Value) = True Then
            If cboCboBox(0).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboCboBox(0).Text <> rs.Fields("gds_model").Value Then
                Return CHG_ARI
            End If
        End If

        'タイプ
        If IsNull6(rs.Fields("gds_type").Value) = True Then
            If cboCboBox(1).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboCboBox(1).Text <> rs.Fields("gds_type").Value Then
                Return CHG_ARI
            End If
        End If

        'カラー
        If IsNull6(rs.Fields("gds_clr").Value) = True Then
            If cboCboBox(2).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboCboBox(2).Text <> rs.Fields("gds_clr").Value Then
                Return CHG_ARI
            End If
        End If

        '年式
        If IsNull6(rs.Fields("gds_year").Value) = True Then
            If cboCboBox(3).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboCboBox(3).Text <> rs.Fields("gds_year").Value Then
                Return CHG_ARI
            End If
        End If

        'xComboの選択内容と引継ぎデータを比較する
        '商品区分
        If rs.Fields("gds_typecd").Value <> cboDrop(0).Tag(cboDrop(0).SelectedIndex) Then
            Return CHG_ARI
        End If

        'メーカー
        If rs.Fields("maker_cd").Value <> cboDrop(2).Tag(cboDrop(2).SelectedIndex) Then
            Return CHG_ARI
        End If

        '自店カテゴリ
        If rs.Fields("store_ctgcd").Value <> m_StrCtgcd(cboDrop(3).SelectedIndex + 1) Then
            Return CHG_ARI
        End If

        'カタログカテゴリ
        If IsNull6(rs.Fields("cat_ctgcd").Value) = True Then
            If cboDrop(4).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboDrop(4).SelectedIndex = -1 Then
                Return CHG_ARI
            Else
                If m_ClgCtgcd(cboDrop(4).SelectedIndex + 1) <> rs.Fields("cat_ctgcd").Value Then
                    Return CHG_ARI
                End If
            End If
        End If

        '社内機種
        If IsNull6(rs.Fields("hm_model").Value) = True Then
            If imtxtText(1).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(1).Text <> rs.Fields("hm_model").Value Then
                Return CHG_ARI
            End If
        End If

        '社内タイプ
        If IsNull6(rs.Fields("hm_type").Value) = True Then
            If imtxtText(2).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(2).Text <> rs.Fields("hm_type").Value Then
                Return CHG_ARI
            End If
        End If

        'HES名
        If IsNull6(rs.Fields("hm_hes").Value) = True Then
            If imtxtText(3).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(3).Text <> rs.Fields("hm_hes").Value Then
                Return CHG_ARI
            End If
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_frmhed").Value) = True Then
            If imtxtText(4).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(4).Text <> rs.Fields("gds_frmhed").Value Then
                Return CHG_ARI
            End If
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_enghed").Value) = True Then
            If imtxtText(6).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(6).Text <> rs.Fields("gds_enghed").Value Then
                Return CHG_ARI
            End If
        End If

        '排気量
        If IsNull6(rs.Fields("gds_ted").Value) = True Then
            If imnumNumber(0).Value <> Null6 Then
                Return CHG_ARI
            End If
        Else
            If imnumNumber(0).Value <> rs.Fields("gds_ted").Value Then
                Return CHG_ARI
            End If
        End If

        '以下は新中区分が「新車」の場合のみ反映する
        If optUsedDiv(0).Value = True Then
            '仕入価格
            If IsNull6(rs.Fields("std_wsprc").Value) = True Then
                If imnumNumber(2).Value <> Null6 Then
                    Return CHG_ARI
                End If
            Else
                If imnumNumber(2).Value <> rs.Fields("std_wsprc").Value Then
                    Return CHG_ARI
                End If
            End If

            '標準小売価格
            If IsNull6(rs.Fields("std_prc").Value) = True Then
                If imnumNumber(8).Value <> Null6 Then
                    Return CHG_ARI
                End If
            Else
                If imnumNumber(8).Value <> rs.Fields("std_prc").Value Then
                    Return CHG_ARI
                End If
            End If
        End If

    End Function

    '--------------------------------------
    '概要
    '更新対象項目未入力チェック
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：DataId     ,I,GDS（商品選択）、CAR(車両選択)
    '返り値：処理結果    CHG_ARI（入力あり）、IPT_NASI（入力なし）
    '履歴
    '       新規作成    2001/11/30
    '--------------------------------------
    Private Function chkEmpty(ByRef DataId As String) As Short

        Dim cnt As Short 'カウンタ
        Dim InputAri As Boolean '入力ありなしを確認するフラグ（true：入力あり、false：入力なし）

        On Error Resume Next
        Err.Clear()

        '返り値を入力なしで初期化
        chkEmpty = IPT_NASI

        '機種、タイプ、カラー、年式
        For cnt = 0 To 3
            If cboCboBox(cnt).Text <> "" Then
                Return CHG_ARI
            End If
        Next

        '商品区分、メーカー、自店カテゴリ、カタログカテゴリ
        If InputAri = False Then
            For cnt = 0 To 4
                If cnt <> 1 Then
                    If cboDrop(cnt).Text <> "" Then
                        Return CHG_ARI
                    End If
                End If
            Next
        End If

        '社内機種、社内タイプ、HES名、フレームナンバーHEAD、エンジンナンバーHEAD
        If InputAri = False Then
            For cnt = 1 To 6
                If cnt <> 5 Then
                    If imtxtText(cnt).Text <> "" Then
                        Return CHG_ARI
                    End If
                End If
            Next
        End If

        If DataId = "CAR" And InputAri = False Then
            'フレームナンバーNO、エンジンナンバーNO
            If imtxtText(5).Text <> "" Then
                Return CHG_ARI
            ElseIf imtxtText(7).Text <> "" Then
                Return CHG_ARI
            End If
        End If

        '排気量
        If InputAri = False Then
            If imnumNumber(0).Text <> "" Then
                Return CHG_ARI
            End If
        End If

        If DataId = "CAR" And InputAri = False Then
            '走行距離
            If imnumNumber(1).Text <> "" Then
                Return CHG_ARI
            End If
        End If

        '以下は商品選択で、かつ新中区分が「新車」の場合のみチェックする
        If DataId = "GDS" And optUsedDiv(0).Value = True Then

            '仕入価格、標準小売価格
            If InputAri = False Then
                If imnumNumber(2).Value <> Null6 Or imnumNumber(2).Value <> 0 Then
                    Return CHG_ARI
                ElseIf imnumNumber(8).Value <> Null6 Or imnumNumber(8).Value <> 0 Then
                    Return CHG_ARI
                End If
            End If

        End If

        '以下は車両選択の場合のみチェックする
        If DataId = "CAR" Then

            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            '登録番号（地区）
            If InputAri = False Then
                If cboCboBox(4).Text <> "" Then
                    Return CHG_ARI
                End If
            End If
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

            '登録番号（かな、番号）
            If InputAri = False Then
                If imtxtText(8).Text <> "" Then
                    Return CHG_ARI
                ElseIf imtxtText(9).Text <> "" Then
                    Return CHG_ARI
                End If
            End If

            '初年度登録年月日、登録年月日、車検期限、自賠責期限
            If InputAri = False Then
                For cnt = 3 To 6
                    If imdateDate(cnt).Text <> "____/__/__" Then
                        Return CHG_ARI
                    End If
                Next
            End If
        End If

    End Function

    '--------------------------------------
    '概要
    '自動表示実行確認処理（車両選択からの引継データ）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ：なし
    '返り値：処理結果    CHG_ARI（変更あり）、CHG_NASI（変更なし）
    '履歴
    '       新規作成    2001/11/30
    '--------------------------------------
    Private Function cmpSelectDataCar() As Short

        Dim nRet As Short '処理結果コード

        On Error Resume Next
        Err.Clear()

        '返り値を変更無しで初期化する
        cmpSelectDataCar = CHG_NASI

        '画面上の更新対象項目が全て未入力の場合は変更なしと判断する
        nRet = chkEmpty("CAR")
        If nRet = IPT_NASI Then
            Return IPT_NASI
        End If

        'xComboの選択内容と引継ぎデータを比較する
        '機種
        If cboCboBox(0).Text <> g_CarInf.gdsmodel Then
            Return CHG_ARI
        End If

        'タイプ
        If cboCboBox(1).Text <> g_CarInf.gdstypenm Then
            Return CHG_ARI
        End If

        'カラー
        If cboCboBox(2).Text <> g_CarInf.gdscolor Then
            Return CHG_ARI
        End If

        '年式
        If cboCboBox(3).Text <> g_CarInf.gdsyear Then
            Return CHG_ARI
        End If

        'xComboの選択内容と引継ぎデータを比較する
        '商品区分
        If g_CarInf.gdstypecd <> cboDrop(0).Tag(cboDrop(0).SelectedIndex) Then
            Return CHG_ARI
        End If

        'メーカー
        If g_CarInf.makercd <> cboDrop(2).Tag(cboDrop(2).SelectedIndex) Then
            Return CHG_ARI
        End If

        '自店カテゴリ
        If g_CarInf.strctgcd <> m_StrCtgcd(cboDrop(3).SelectedIndex + 1) Then
            Return CHG_ARI
        End If

        'カタログカテゴリ
        If g_CarInf.catctgcd = "" Then
            If cboDrop(4).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If cboDrop(4).SelectedIndex = -1 Then
                Return CHG_ARI
            Else
                If m_ClgCtgcd(cboDrop(4).SelectedIndex + 1) <> g_CarInf.catctgcd Then
                    Return CHG_ARI
                End If
            End If
        End If

        '社内機種
        If g_CarInf.hmmodel = "" Then
            If imtxtText(1).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(1).Text <> g_CarInf.hmmodel Then
                Return CHG_ARI
            End If
        End If

        '社内タイプ
        If g_CarInf.hmtypenm = "" Then
            If imtxtText(2).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(2).Text <> g_CarInf.hmtypenm Then
                Return CHG_ARI
            End If
        End If

        'HES名
        If g_CarInf.hmhes = "" Then
            If imtxtText(3).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(3).Text <> g_CarInf.hmhes Then
                Return CHG_ARI
            End If
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If g_CarInf.frmhed <> imtxtText(4).Text Then
            Return CHG_ARI
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        If g_CarInf.frmno <> imtxtText(5).Text Then
            Return CHG_ARI
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If g_CarInf.enghed = "" Then
            If imtxtText(6).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(6).Text <> g_CarInf.enghed Then
                Return CHG_ARI
            End If
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        If g_CarInf.engno = "" Then
            If imtxtText(7).Text <> "" Then
                Return CHG_ARI
            End If
        Else
            If imtxtText(7).Text <> g_CarInf.engno Then
                Return CHG_ARI
            End If
        End If

        '排気量
        If g_CarInf.gdstedARI = False Then
            If imnumNumber(0).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imnumNumber(0).Value <> g_CarInf.gdsted Then
                    Return CHG_ARI
                End If
            End If
        End If

        '走行距離
        If g_CarInf.mileageARI = False Then
            If imnumNumber(1).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imnumNumber(1).Value <> g_CarInf.mileage Then
                    Return CHG_ARI
                End If
            End If
        End If

        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録番号（地区）
        If cboCboBox(4).Text <> g_CarInf.regarea Then
            Return CHG_ARI
        End If
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////

        '登録番号（かな）
        If imtxtText(8).Text <> g_CarInf.regkana Then
            Return CHG_ARI
        End If

        '登録番号（番号）
        If imtxtText(9).Text <> g_CarInf.regno Then
            Return CHG_ARI
        End If

        '初年度登録年月日
        If g_CarInf.fstregdateARI = False Then
            If Not imdateDate(3).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imdateDate(3).Value <> g_CarInf.fstregdate Then
                    Return CHG_ARI
                End If
            End If
        End If

        '登録年月日
        If g_CarInf.regdateARI = False Then
            If Not imdateDate(4).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imdateDate(4).Value <> g_CarInf.regdate Then
                    Return CHG_ARI
                End If
            End If
        End If

        '車検期限
        If g_CarInf.motlimitARI = False Then
            If Not imdateDate(5).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imdateDate(5).Value <> g_CarInf.motlimit Then
                    Return CHG_ARI
                End If
            End If
        End If

        '自賠責期限
        If g_CarInf.callimitARI = False Then
            If Not imdateDate(6).Value Is Nothing Then
                Return CHG_ARI
            Else
                If imdateDate(6).Value <> g_CarInf.callimit Then
                    Return CHG_ARI
                End If
            End If
        End If

    End Function

    '--------------------------------------
    '概要
    'xDropコントロールフォーカス喪失処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：フォーカスを喪失したコントロールのインデックス
    '返り値   ：なし
    '履歴
    '       新規作成    2001/11/30
    '--------------------------------------
    Private Sub cboDrop_LostFocus(ByRef Index As Short)

        Dim nRet As Short '処理結果コード

        Err.Clear()
        On Error Resume Next

        '商品区分、メーカー以外のxDropの場合は処理を行わない
        If Index <> 0 And Index <> 2 Then
            Exit Sub
        End If

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)

        '遷移先が、商品情報検索条件となるコントロール、もしくはメニューへ戻るボタン、メニューボタン
        'もしくはクリア（新規仕入）ボタン以外の場合、商品マスタ情報取得処理を呼び出す
        'If (Me.ActiveControl IsNot cboDrop(0)) And (Me.ActiveControl IsNot cboDrop(2)) And (Me.ActiveControl IsNot cboCboBox(0)) And (Me.ActiveControl IsNot cboCboBox(1)) And (Me.ActiveControl IsNot cboCboBox(2)) And (Me.ActiveControl IsNot cboCboBox(3)) Then

        nRet = getHmInf()

        'End If

        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    'xComboコントロールフォーカス喪失処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：フォーカスを喪失したコントロールのインデックス
    '返り値   ：なし
    '履歴
    '       新規作成    2001/11/30
    '--------------------------------------
    Private Sub cboCboBox_LostFocus(ByRef Index As Short)

        Dim nRet As Short '処理結果コード

        Err.Clear()
        On Error Resume Next

        Select Case Index
            Case 0, 1, 2, 3
            Case Else
                Exit Sub
        End Select

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)

        '遷移先が、商品情報検索条件となるコントロール、もしくはメニューへ戻るボタン、メニューボタン
        'もしくはクリア（新規仕入）ボタン以外の場合、商品マスタ情報取得処理を呼び出す
        'If (Me.ActiveControl IsNot cboDrop(0)) And (Me.ActiveControl IsNot cboDrop(2)) And (Me.ActiveControl IsNot cboCboBox(0)) And (Me.ActiveControl IsNot cboCboBox(1)) And (Me.ActiveControl IsNot cboCboBox(2)) And (Me.ActiveControl IsNot cboCboBox(3)) Then

        nRet = getHmInf()

        'End If
        'modified yuktua end

    End Sub

    '--------------------------------------
    '概要
    '日付取得ダイアログを表示し、オペレータが入力した日付を取得する。
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    '返り値     , O ,       取得日付“YYYY/MM/DD”
    '履歴
    '           2001/12/11  新規作成
    '--------------------------------------
    Public Function getDate() As String

        On Error Resume Next
        Err.Clear()

        'グローバル領域の削除年月日を初期化
        g_ZK01DelDate = vbNullString

        '削除年月日入力ダイアログの表示
        frmGetDate.Show(VBRUN.FormShowConstants.vbModal)

        '返り値をセット
        getDate = g_ZK01DelDate

        'グローバル領域の削除年月日を初期化
        g_ZK01DelDate = vbNullString

    End Function

    '--------------------------------------
    '概要
    '下取車管理TBL削除フラグ更新処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/12/11
    '--------------------------------------
    Private Function updUsedCarDelFlg(ByRef SysDate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim frmhed As String = "" 'フレームナンバーHEAD
        Dim frmno As String = "" 'フレームナンバー

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        updUsedCarDelFlg = FAILURE

        'SQL文作成用に、画面入力項目を変数に格納する
        frmhed = ZZ00_Com.com_convSQL(imtxtText(4).Text)
        frmno = ZZ00_Com.com_convSQL(imtxtText(5).Text)

        'SQL文の作成
        strSQL = "SELECT * "
        strSQL &= "FROM TTB_USEDCAR WHERE "
        strSQL = strSQL & "gds_frmhed = " & frmhed & " AND "
        strSQL = strSQL & "gds_frm = " & frmno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "last_update", rs)

        'レコードセット作成処理の返り値を判定
        Select Case nRet
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '下取車両の取消不可のエラーメッセージを表示して処理を終了する
                nRet = ZZ00_Com.com_showMessage("ZK01E41", Myhwnd, RetErrBtn)
                rs.Close()
                rs = Nothing
                Exit Function
            Case Else 'その他のエラーの場合
                'エラーメッセージの表示
                nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "下取車管理情報更新")
                Exit Function
        End Select

        'レコードセットに更新データを代入する
        rs.MoveLast()
        rs.Fields("del_flg").Value = 0
        rs.Fields("last_update").Value = CDate6(SysDate)

        'レコードセットを更新する
        rs.Update()

        If Err.Number <> 0 Then
            nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "下取車管理情報更新")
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
    '修正画面用画面抑止処理（委託）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Itaku(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日"
        Label_whdate.Caption = "入庫年月日*"

        '税区分オプションボタンの抑止はしない
        For cnt = 0 To 2
            Me.optTaxDiv(cnt).Enabled = True
        Next

        'フレームナンバー、フレームナンバーＨＥＡＤの抑止
        For cnt = 4 To 5
            imtxtText(cnt).Enabled = False
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Next

        'エンジンナンバー、エンジンナンバーＨＥＡＤの抑止はしない
        For cnt = 6 To 7
            imtxtText(cnt).Enabled = True
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Next

        '排気量、仕入価格、標準小売価格の抑止はしない
        imnumNumber(0).Enabled = True '排気量
        imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        imnumNumber(2).Enabled = True '仕入価格
        imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        imnumNumber(8).Enabled = True '標準小売価格
        imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

        '機種、タイプ、カラー､年式の抑止はしない
        For cnt = 0 To 3
            cboCboBox(cnt).Enabled = True
            ' MODIFIED tada start
            cboCboBox(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(cnt).KillClickFocus = False
            ' MODIFIED tada end
        Next

        '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所の抑止はしない
        For cnt = 0 To 5
            cboDrop(cnt).Enabled = True
            ' MODIFIED tada start
            cboDrop(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(cnt).KillClickFocus = False
            ' MODIFIED tada end
        Next

        '仕入年月日を抑止する
        imdateDate(0).Enabled = False '仕入年月日
        imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '月締未／済によって、仕切修正、入庫年月日を抑止する
        '月締済の場合
        If imdateDate(2).Value < g_CtlDate Then
            imnumNumber(5).Enabled = False '仕切修正
            imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(2).Enabled = False '入庫年月日
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '月締未の場合
        Else
            imnumNumber(5).Enabled = True '仕切修正
            imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(2).Enabled = True '入庫年月日
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        End If

        '新中区分によって、走行距離、登録番号（地区）（かな）（番号）、
        '初年度登録年月日、登録年月日、車検期限、自賠責期限、完検証有効期限を制御する
        If optUsedDiv(0).Value = True Then
            imnumNumber(1).Enabled = False '走行距離（非活性）
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada start
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = False '登録番号（かな）（非活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxtText(9).Enabled = False '登録番号（番号）（非活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(3).Enabled = False '初年度登録年月日（非活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(4).Enabled = False '登録年月日（非活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(5).Enabled = False '車検期限（非活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(6).Enabled = False '自賠責期限（非活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(1).Enabled = True '完検証有効期限（活性）
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imnumNumber(1).Enabled = True '走行距離（活性）
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True '登録番号（地区）（活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = True '登録番号（かな）（活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxtText(9).Enabled = True '登録番号（番号）（活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(3).Enabled = True '初年度登録年月日（活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(4).Enabled = True '登録年月日（活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(5).Enabled = True '車検期限（活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(6).Enabled = True '自賠責期限（活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(1).Enabled = False '完検証有効期限（非活性）
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If

        '月締未/済に関わらず、保証IDは抑止しない
        imtxtTextGds_asrid.Enabled = True
        imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D

        '月締未/済に関わらず、加修登録ボタンは抑止しない
        Me.btnRepReg.Enabled = True

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        '新中区分／仕入区分オプションボタンの抑止整理
        Select Case True
            Case optUsedDiv(0).Value
                optUsedDiv(0).Value = True
                optUsedDiv(1).Value = False
                optBuyingDiv(2).Enabled = False
                optUsedDiv(0).SetFocus()

            Case optUsedDiv(1).Value
                optUsedDiv(0).Value = False
                optUsedDiv(1).Value = True
                optBuyingDiv(2).Enabled = True
                optUsedDiv(1).SetFocus()

        End Select
        Frame(0).Refresh()

        Select Case True
            Case optBuyingDiv(0).Value
                optBuyingDiv(0).Value = True
                optBuyingDiv(1).Value = False
                optBuyingDiv(2).Value = False
                optUsedDiv(0).Enabled = True
                optBuyingDiv(0).SetFocus()

            Case optBuyingDiv(1).Value
                optBuyingDiv(0).Value = False
                optBuyingDiv(1).Value = True
                optBuyingDiv(2).Value = False
                optUsedDiv(0).Enabled = True
                optBuyingDiv(1).SetFocus()

            Case optBuyingDiv(2).Value
                optBuyingDiv(0).Value = False
                optBuyingDiv(1).Value = False
                optBuyingDiv(2).Value = True
                optUsedDiv(0).Enabled = False
                optBuyingDiv(2).SetFocus()
        End Select
        Frame(0).Refresh()

        '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
        For cnt = 0 To 1
            Me.optShiiresaki(cnt).Enabled = True
        Next
        Select Case True
            Case optShiiresaki(0).Value
                With cboDrop(1)
                    .Enabled = True
                    ' MODIFIED tada start
                    .FlatStyle = FlatStyle.Standard
                    'TODO:.KillClickFocus = False
                    ' MODIFIED tada end
                End With
                btnCstSelect.Enabled = False
                Label(4).Caption = "仕入先*"
                Label(5).Caption = "お客様名"
            Case optShiiresaki(1).Value
                With cboDrop(1)
                    .Enabled = False
                    ' MODIFIED tada start
                    .FlatStyle = FlatStyle.Flat
                    'TODO:.KillClickFocus = True
                    ' MODIFIED tada end
                End With
                btnCstSelect.Enabled = True
                Label(4).Caption = "仕入先"
                Label(5).Caption = "お客様名*"
        End Select
        Frame(0).Refresh()
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
        '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////

    End Sub

    '--------------------------------------
    '概要
    '修正画面用画面抑止処理（下取）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Shitadori(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日*"
        Label_whdate.Caption = "入庫年月日"

        '月締済の場合
        If imdateDate(0).Value < g_CtlDate Then

            '税区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optTaxDiv(cnt).Enabled = False
            Next

            '仕入区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optBuyingDiv(cnt).Enabled = False
            Next

            '新中区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optUsedDiv(cnt).Enabled = False
            Next

            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            '仕入先区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optShiiresaki(cnt).Enabled = False
            Next
            'お客様選択ボタンの抑止を制御する
            Me.btnCstSelect.Enabled = False
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

            'フレームナンバー、フレームナンバーＨＥＡＤ、エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
            For cnt = 4 To 7
                imtxtText(cnt).Enabled = False
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next

            '排気量、仕入価格、仕切修正、入庫年月日を抑止する
            imnumNumber(0).Enabled = False '排気量
            imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(2).Enabled = False '仕入価格
            imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(5).Enabled = False '仕切修正
            imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(2).Enabled = False '入庫年月日
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '機種、タイプ、カラー､年式を抑止する
            For cnt = 0 To 3
                cboCboBox(cnt).Enabled = False
                ' MODIFIED tada start
                cboCboBox(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboCboBox(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

            '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリを抑止する
            For cnt = 0 To 4
                cboDrop(cnt).Enabled = False
                ' MODIFIED tada start
                cboDrop(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboDrop(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

            '仕入年月日を抑止する
            imdateDate(0).Enabled = False '仕入年月日
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '売上状態コードによって、走行距離、標準小売価格、置場所、登録番号（地区）（かな）（番号）、
            '初年度登録年月日、登録年月日、車検期限、自賠責期限、加修登録ボタンを制御する
            If DspFlg = URIAGE Then
                imnumNumber(1).Enabled = False '走行距離（非活性）
                imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imnumNumber(8).Enabled = False '標準小売価格（非活性）
                imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                cboDrop(5).Enabled = False '置場所（非活性）
                ' MODIFIED tada start
                cboDrop(5).FlatStyle = FlatStyle.Flat
                'TODO:cboDrop(5).KillClickFocus = True
                ' MODIFIED tada end
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
                ' MODIFIED tada start
                cboCboBox(4).FlatStyle = FlatStyle.Flat
                'TODO:cboCboBox(4).KillClickFocus = True
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                imtxtText(8).Enabled = False '登録番号（かな）（非活性）
                imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imtxtText(9).Enabled = False '登録番号（番号）（非活性）
                imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(3).Enabled = False '初年度登録年月日（非活性）
                imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(4).Enabled = False '登録年月日（非活性）
                imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(5).Enabled = False '車検期限（非活性）
                imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(6).Enabled = False '自賠責期限（非活性）
                imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                Me.btnRepReg.Enabled = False '加修登録ボタン（非活性）
            Else
                imnumNumber(1).Enabled = True '走行距離（活性）
                imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imnumNumber(8).Enabled = True '標準小売価格（活性）
                imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                cboDrop(5).Enabled = True '置場所（活性）
                ' MODIFIED tada start
                cboDrop(5).FlatStyle = FlatStyle.Standard
                'TODO:cboDrop(5).KillClickFocus = False
                ' MODIFIED tada end
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                cboCboBox(4).Enabled = True '登録番号（地区）（活性）
                ' MODIFIED tada start
                cboCboBox(4).FlatStyle = FlatStyle.Standard
                'TODO:cboCboBox(4).KillClickFocus = False
                ' MODIFIED tada end
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                imtxtText(8).Enabled = True '登録番号（かな）（活性）
                imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imtxtText(9).Enabled = True '登録番号（番号）（活性）
                imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(3).Enabled = True '初年度登録年月日（活性）
                imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(4).Enabled = True '登録年月日（活性）
                imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(5).Enabled = True '車検期限（活性）
                imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(6).Enabled = True '自賠責期限（活性）
                imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                Me.btnRepReg.Enabled = True '加修登録ボタン（活性）

            End If

            '完検証有効期限は入力不可（中古車のため）
            imdateDate(1).Enabled = False
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '売上状態コードによって仕入情報削除ボタンの抑止を制御する
            If DspFlg <> ZAIKO Then
                Me.btnStcDel.Enabled = False
            Else
                Me.btnStcDel.Enabled = True
            End If

            '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
            'お客様選択ボタンの抑止を制御する
            Me.btnCstSelect.Enabled = False
            '/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////

            '月締未の場合
        Else
            'フレームナンバー、フレームナンバーＨＥＡＤの抑止
            For cnt = 4 To 5
                imtxtText(cnt).Enabled = False
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next

            '仕切修正は抑止しない
            imnumNumber(5).Enabled = True
            imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            '完検証有効期限は入力不可（中古車のため）
            imdateDate(1).Enabled = False
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '売上状態コードによって制御する
            '売上済の場合
            If DspFlg = URIAGE Then

                '税区分オプションボタンを抑止する
                For cnt = 0 To 2
                    Me.optTaxDiv(cnt).Enabled = False
                Next

                '仕入区分オプションボタンを抑止する
                For cnt = 0 To 2
                    Me.optBuyingDiv(cnt).Enabled = False
                Next

                '新中区分オプションボタンを抑止する
                For cnt = 0 To 1
                    Me.optUsedDiv(cnt).Enabled = False
                Next

                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
                '仕入先区分オプションボタンを抑止する
                For cnt = 0 To 1
                    Me.optShiiresaki(cnt).Enabled = False
                Next
                'お客様選択ボタンの抑止を制御する
                Me.btnCstSelect.Enabled = False
                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

                'エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
                For cnt = 6 To 7
                    imtxtText(cnt).Enabled = False
                    imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                Next

                '機種、タイプ、カラー､年式を抑止する
                For cnt = 0 To 3
                    cboCboBox(cnt).Enabled = False
                    ' MODIFIED tada start
                    cboCboBox(cnt).FlatStyle = FlatStyle.Flat
                    'TODO:cboCboBox(cnt).KillClickFocus = True
                    ' MODIFIED tada end
                Next

                '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所を抑止する
                For cnt = 0 To 5
                    cboDrop(cnt).Enabled = False
                    ' MODIFIED tada start
                    cboDrop(cnt).FlatStyle = FlatStyle.Flat
                    'TODO:cboDrop(cnt).KillClickFocus = True
                    ' MODIFIED tada end
                Next

                imnumNumber(0).Enabled = False '排気量（非活性）
                imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imnumNumber(1).Enabled = False '走行距離（非活性）
                imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imnumNumber(2).Enabled = False '仕入価格（非活性）
                imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imnumNumber(8).Enabled = False '標準小売価格（非活性）
                imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(0).Enabled = False '仕入年月日（非活性）
                imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(2).Enabled = False '入庫年月日（非活性）
                imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
                ' MODIFIED tada start
                cboCboBox(4).FlatStyle = FlatStyle.Flat
                'TODO:cboCboBox(4).KillClickFocus = True
                ' MODIFIED tada end
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                imtxtText(8).Enabled = False '登録番号（かな）（非活性）
                imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imtxtText(9).Enabled = False '登録番号（番号）（非活性）
                imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(3).Enabled = False '初年度登録年月日（非活性）
                imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(4).Enabled = False '登録年月日（非活性）
                imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(5).Enabled = False '車検期限（非活性）
                imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                imdateDate(6).Enabled = False '自賠責期限（非活性）
                imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                Me.btnRepReg.Enabled = True '加修登録ボタン（活性） '## 一行修正　2001/12/19　橋本

            Else
                '売上未の場合

                '税区分オプションボタンは抑止しない
                For cnt = 0 To 2
                    Me.optTaxDiv(cnt).Enabled = True
                Next

                '新中区分／仕入区分オプションボタンの抑止整理
                Select Case True
                    Case optUsedDiv(0).Value
                        optUsedDiv(0).Value = True
                        optUsedDiv(1).Value = False
                        optBuyingDiv(2).Enabled = False
                        optUsedDiv(0).SetFocus()

                    Case optUsedDiv(1).Value
                        optUsedDiv(0).Value = False
                        optUsedDiv(1).Value = True
                        optBuyingDiv(2).Enabled = True
                        optUsedDiv(1).SetFocus()

                End Select
                Frame(0).Refresh()

                Select Case True
                    Case optBuyingDiv(0).Value
                        optBuyingDiv(0).Value = True
                        optBuyingDiv(1).Value = False
                        optBuyingDiv(2).Value = False
                        optUsedDiv(0).Enabled = True
                        optBuyingDiv(0).SetFocus()

                    Case optBuyingDiv(1).Value
                        optBuyingDiv(0).Value = False
                        optBuyingDiv(1).Value = True
                        optBuyingDiv(2).Value = False
                        optUsedDiv(0).Enabled = True
                        optBuyingDiv(1).SetFocus()

                    Case optBuyingDiv(2).Value
                        optBuyingDiv(0).Value = False
                        optBuyingDiv(1).Value = False
                        optBuyingDiv(2).Value = True
                        optUsedDiv(0).Enabled = False
                        optBuyingDiv(2).SetFocus()
                End Select
                Frame(0).Refresh()

                'エンジンナンバー、エンジンナンバーＨＥＡＤは抑止しない
                For cnt = 6 To 7
                    imtxtText(cnt).Enabled = True
                    imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                Next

                '機種、タイプ、カラー､年式は抑止しない
                For cnt = 0 To 3
                    cboCboBox(cnt).Enabled = True
                    ' MODIFIED tada start
                    cboCboBox(cnt).FlatStyle = FlatStyle.Standard
                    'TODO:cboCboBox(cnt).KillClickFocus = False
                    ' MODIFIED tada end
                Next

                '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所は抑止しない
                For cnt = 0 To 5
                    cboDrop(cnt).Enabled = True
                    ' MODIFIED tada start
                    cboDrop(cnt).FlatStyle = FlatStyle.Standard
                    'TODO:cboDrop(cnt).KillClickFocus = False
                    ' MODIFIED tada end
                Next

                '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
                For cnt = 0 To 1
                    Me.optShiiresaki(cnt).Enabled = True
                Next
                Select Case True
                    Case optShiiresaki(0).Value
                        With cboDrop(1)
                            .Enabled = True
                            ' MODIFIED tada start
                            .FlatStyle = FlatStyle.Standard
                            'TODO:.KillClickFocus = False
                            ' MODIFIED tada end
                        End With
                        btnCstSelect.Enabled = False
                        Label(4).Caption = "仕入先*"
                        Label(5).Caption = "お客様名"
                    Case optShiiresaki(1).Value
                        With cboDrop(1)
                            .Enabled = False
                            ' MODIFIED tada start
                            .FlatStyle = FlatStyle.Flat
                            'TODO:.KillClickFocus = True
                            ' MODIFIED tada end
                        End With
                        btnCstSelect.Enabled = True
                        Label(4).Caption = "仕入先"
                        Label(5).Caption = "お客様名*"
                End Select
                Frame(0).Refresh()
                '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
                '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////

                imnumNumber(0).Enabled = True '排気量（活性）
                imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imnumNumber(1).Enabled = True '走行距離（活性）
                imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imnumNumber(2).Enabled = True '仕入価格（活性）
                imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imnumNumber(8).Enabled = True '標準小売価格（活性）
                imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(0).Enabled = True '仕入年月日（活性）
                imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(2).Enabled = True '入庫年月日（活性）
                imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
                cboCboBox(4).Enabled = True '登録番号（地区）（活性）
                ' MODIFIED tada start
                cboCboBox(4).FlatStyle = FlatStyle.Standard
                'TODO:cboCboBox(4).KillClickFocus = False
                ' MODIFIED tada end
                '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
                imtxtText(8).Enabled = True '登録番号（かな）（活性）
                imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imtxtText(9).Enabled = True '登録番号（番号）（活性）
                imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(3).Enabled = True '初年度登録年月日（活性）
                imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(4).Enabled = True '登録年月日（活性）
                imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(5).Enabled = True '車検期限（活性）
                imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                imdateDate(6).Enabled = True '自賠責期限（活性）
                imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
                Me.btnRepReg.Enabled = True '加修登録ボタン（活性）

            End If

        End If

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        'modified yukuta start
        '保証ＩＤは在庫であれば入力可
        If DspFlg = ZAIKO Then
            imtxtTextGds_asrid.Enabled = True
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imtxtTextGds_asrid.Enabled = False
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '修正画面用画面抑止処理（買取①新車/月締未）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Kaitori_1(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日*"
        Label_whdate.Caption = "入庫年月日"

        'フレームナンバー、フレームナンバーＨＥＡＤの抑止
        For cnt = 4 To 5
            imtxtText(cnt).Enabled = False
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Next

        imnumNumber(1).Enabled = False '走行距離
        imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
        ' MODIFIED tada start
        cboCboBox(4).FlatStyle = FlatStyle.Flat
        'TODO:cboCboBox(4).KillClickFocus = True
        ' MODIFIED tada end
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
        imtxtText(8).Enabled = False '登録番号（かな）（非活性）
        imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imtxtText(9).Enabled = False '登録番号（番号）（非活性）
        imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(3).Enabled = False '初年度登録年月日（非活性）
        imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(4).Enabled = False '登録年月日（非活性）
        imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(5).Enabled = False '車検期限（非活性）
        imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(6).Enabled = False '自賠責期限（非活性）
        imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '仕切修正は抑止しない
        imnumNumber(5).Enabled = True
        imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

        '加修登録ボタンは抑止しない              '## 追加　2001/12/19　橋本
        Me.btnRepReg.Enabled = True '加修登録ボタン（活性）

        '売上状態コードによって制御する
        '売上済の場合
        If DspFlg = URIAGE Then
            '税区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optTaxDiv(cnt).Enabled = False
            Next

            '仕入区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optBuyingDiv(cnt).Enabled = False
            Next

            '新中区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optUsedDiv(cnt).Enabled = False
            Next

            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            '仕入先区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optShiiresaki(cnt).Enabled = False
            Next
            'お客様選択ボタンを抑止する
            Me.btnCstSelect.Enabled = False
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

            'エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
            For cnt = 6 To 7
                imtxtText(cnt).Enabled = False
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next

            '排気量、仕入価格、標準小売価格、仕入年月日、完検証有効期限、入庫年月日を抑止する
            imnumNumber(0).Enabled = False '排気量（非活性）
            imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(2).Enabled = False '仕入価格（非活性）
            imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(8).Enabled = False '標準小売価格（非活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(0).Enabled = False '仕入年月日（非活性）
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(1).Enabled = False '完検証有効期限（非活性）
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(2).Enabled = False '入庫年月日（非活性）
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '機種、タイプ、カラー､年式を抑止する
            For cnt = 0 To 3
                cboCboBox(cnt).Enabled = False
                ' MODIFIED tada start
                cboCboBox(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboCboBox(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

            '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所を抑止する
            For cnt = 0 To 5
                cboDrop(cnt).Enabled = False
                ' MODIFIED tada start
                cboDrop(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboDrop(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

        Else
            '売上未の場合
            '税区分オプションボタンは抑止しない
            For cnt = 0 To 2
                Me.optTaxDiv(cnt).Enabled = True
            Next

            '新中区分／仕入区分オプションボタンの抑止整理
            Select Case True
                Case optUsedDiv(0).Value
                    optUsedDiv(0).Value = True
                    optUsedDiv(1).Value = False
                    optBuyingDiv(2).Enabled = False
                    optUsedDiv(0).SetFocus()

                Case optUsedDiv(1).Value
                    optUsedDiv(0).Value = False
                    optUsedDiv(1).Value = True
                    optBuyingDiv(2).Enabled = True
                    optUsedDiv(1).SetFocus()

            End Select
            Frame(0).Refresh()

            Select Case True
                Case optBuyingDiv(0).Value
                    optBuyingDiv(0).Value = True
                    optBuyingDiv(1).Value = False
                    optBuyingDiv(2).Value = False
                    optUsedDiv(0).Enabled = True
                    optBuyingDiv(0).SetFocus()

                Case optBuyingDiv(1).Value
                    optBuyingDiv(0).Value = False
                    optBuyingDiv(1).Value = True
                    optBuyingDiv(2).Value = False
                    optUsedDiv(0).Enabled = True
                    optBuyingDiv(1).SetFocus()

                Case optBuyingDiv(2).Value
                    optBuyingDiv(0).Value = False
                    optBuyingDiv(1).Value = False
                    optBuyingDiv(2).Value = True
                    optUsedDiv(0).Enabled = False
                    optBuyingDiv(2).SetFocus()
            End Select
            Frame(0).Refresh()

            'エンジンナンバー、エンジンナンバーＨＥＡＤは抑止しない
            For cnt = 6 To 7
                imtxtText(cnt).Enabled = True
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Next

            '排気量、仕入価格、標準小売価格、仕入年月日、完検証有効期限、入庫年月日は抑止しない
            imnumNumber(0).Enabled = True '排気量（活性）
            imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumNumber(2).Enabled = True '仕入価格（活性）
            imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumNumber(8).Enabled = True '標準小売価格（活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(0).Enabled = True '仕入年月日（活性）
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(1).Enabled = True '完検証有効期限（活性）
            imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(2).Enabled = True '入庫年月日（活性）
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            '機種、タイプ、カラー､年式は抑止しない
            For cnt = 0 To 3
                cboCboBox(cnt).Enabled = True
                ' MODIFIED tada start
                cboCboBox(cnt).FlatStyle = FlatStyle.Standard
                'TODO:cboCboBox(cnt).KillClickFocus = False
                ' MODIFIED tada end
            Next

            '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所を抑止しない
            For cnt = 0 To 5
                cboDrop(cnt).Enabled = True
                ' MODIFIED tada start
                cboDrop(cnt).FlatStyle = FlatStyle.Standard
                'TODO:cboDrop(cnt).KillClickFocus = False
                ' MODIFIED tada end
            Next

            '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            For cnt = 0 To 1
                Me.optShiiresaki(cnt).Enabled = True
            Next
            Select Case True
                Case optShiiresaki(0).Value
                    With cboDrop(1)
                        .Enabled = True
                        ' MODIFIED tada start
                        .FlatStyle = FlatStyle.Standard
                        'TODO:.KillClickFocus = False
                        ' MODIFIED tada end
                    End With
                    btnCstSelect.Enabled = False
                    Label(4).Caption = "仕入先*"
                    Label(5).Caption = "お客様名"
                Case optShiiresaki(1).Value
                    With cboDrop(1)
                        .Enabled = False
                        ' MODIFIED tada start
                        .FlatStyle = FlatStyle.Flat
                        'TODO:.KillClickFocus = True
                        ' MODIFIED tada end
                    End With
                    btnCstSelect.Enabled = True
                    Label(4).Caption = "仕入先"
                    Label(5).Caption = "お客様名*"
            End Select
            Frame(0).Refresh()
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
            '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////

        End If

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        'modified yukuta start
        '保証ＩＤは在庫であれば入力可
        If DspFlg = ZAIKO Then
            imtxtTextGds_asrid.Enabled = True
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imtxtTextGds_asrid.Enabled = False
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '修正画面用画面抑止処理（買取②中古/月締未）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Kaitori_2(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日*"
        Label_whdate.Caption = "入庫年月日"

        'フレームナンバー、フレームナンバーＨＥＡＤの抑止
        For cnt = 4 To 5
            imtxtText(cnt).Enabled = False
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Next

        '仕切修正は抑止しない
        imnumNumber(5).Enabled = True
        imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

        '完検証有効期限は抑止する（中古車のため）
        imdateDate(1).Enabled = False
        imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '加修登録ボタンは抑止しない              '##　追加　2001/12/19　橋本
        Me.btnRepReg.Enabled = True '加修登録ボタン（活性）

        '売上状態コードによって制御する
        '売上済の場合
        If DspFlg = URIAGE Then

            imnumNumber(1).Enabled = False '走行距離
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = False '登録番号（かな）（非活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxtText(9).Enabled = False '登録番号（番号）（非活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(3).Enabled = False '初年度登録年月日（非活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(4).Enabled = False '登録年月日（非活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(5).Enabled = False '車検期限（非活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(6).Enabled = False '自賠責期限（非活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '税区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optTaxDiv(cnt).Enabled = False
            Next

            '仕入区分オプションボタンを抑止する
            For cnt = 0 To 2
                Me.optBuyingDiv(cnt).Enabled = False
            Next

            '新中区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optUsedDiv(cnt).Enabled = False
            Next

            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            '仕入先区分オプションボタンを抑止する
            For cnt = 0 To 1
                Me.optShiiresaki(cnt).Enabled = False
            Next
            'お客様選択ボタンを抑止する
            Me.btnCstSelect.Enabled = False
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

            'エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
            For cnt = 6 To 7
                imtxtText(cnt).Enabled = False
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Next

            '排気量、仕入価格、標準小売価格、仕入年月日、完検証有効期限、入庫年月日を抑止する
            imnumNumber(0).Enabled = False '排気量（非活性）
            imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(2).Enabled = False '仕入価格（非活性）
            imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(8).Enabled = False '標準小売価格（非活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(0).Enabled = False '仕入年月日（非活性）
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(2).Enabled = False '入庫年月日（非活性）
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

            '機種、タイプ、カラー､年式を抑止する
            For cnt = 0 To 3
                cboCboBox(cnt).Enabled = False
                ' MODIFIED tada start
                cboCboBox(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboCboBox(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

            '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所を抑止する
            For cnt = 0 To 5
                cboDrop(cnt).Enabled = False
                ' MODIFIED tada start
                cboDrop(cnt).FlatStyle = FlatStyle.Flat
                'TODO:cboDrop(cnt).KillClickFocus = True
                ' MODIFIED tada end
            Next

        Else
            '売上未の場合

            imnumNumber(1).Enabled = True '走行距離
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True '登録番号（地区）（非活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = True '登録番号（かな）（非活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxtText(9).Enabled = True '登録番号（番号）（非活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(3).Enabled = True '初年度登録年月日（非活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(4).Enabled = True '登録年月日（非活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(5).Enabled = True '車検期限（非活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(6).Enabled = True '自賠責期限（非活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            '税区分オプションボタンは抑止しない
            For cnt = 0 To 2
                Me.optTaxDiv(cnt).Enabled = True
            Next

            '新中区分／仕入区分オプションボタンの抑止整理
            Select Case True
                Case optUsedDiv(0).Value
                    optUsedDiv(0).Value = True
                    optUsedDiv(1).Value = False
                    optBuyingDiv(2).Enabled = False
                    optUsedDiv(0).SetFocus()

                Case optUsedDiv(1).Value
                    optUsedDiv(0).Value = False
                    optUsedDiv(1).Value = True
                    optBuyingDiv(2).Enabled = True
                    optUsedDiv(1).SetFocus()

            End Select
            Frame(0).Refresh()

            Select Case True
                Case optBuyingDiv(0).Value
                    optBuyingDiv(0).Value = True
                    optBuyingDiv(1).Value = False
                    optBuyingDiv(2).Value = False
                    optUsedDiv(0).Enabled = True
                    optBuyingDiv(0).SetFocus()

                Case optBuyingDiv(1).Value
                    optBuyingDiv(0).Value = False
                    optBuyingDiv(1).Value = True
                    optBuyingDiv(2).Value = False
                    optUsedDiv(0).Enabled = True
                    optBuyingDiv(1).SetFocus()

                Case optBuyingDiv(2).Value
                    optBuyingDiv(0).Value = False
                    optBuyingDiv(1).Value = False
                    optBuyingDiv(2).Value = True
                    optUsedDiv(0).Enabled = False
                    optBuyingDiv(2).SetFocus()
            End Select
            Frame(0).Refresh()

            'エンジンナンバー、エンジンナンバーＨＥＡＤは抑止しない
            For cnt = 6 To 7
                imtxtText(cnt).Enabled = True
                imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Next

            '排気量、仕入価格、標準小売価格、仕入年月日、完検証有効期限、入庫年月日は抑止しない
            imnumNumber(0).Enabled = True '排気量（活性）
            imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumNumber(2).Enabled = True '仕入価格（活性）
            imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumNumber(8).Enabled = True '標準小売価格（活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(0).Enabled = True '仕入年月日（活性）
            imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(2).Enabled = True '入庫年月日（活性）
            imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D

            '機種、タイプ、カラー､年式は抑止しない
            For cnt = 0 To 3
                cboCboBox(cnt).Enabled = True
                ' MODIFIED tada start
                cboCboBox(cnt).FlatStyle = FlatStyle.Standard
                'TODO:cboCboBox(cnt).KillClickFocus = False
                ' MODIFIED tada end
            Next

            '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリ、置場所を抑止しない
            For cnt = 0 To 5
                cboDrop(cnt).Enabled = True
                ' MODIFIED tada start
                cboDrop(cnt).FlatStyle = FlatStyle.Standard
                'TODO:cboDrop(cnt).KillClickFocus = False
                ' MODIFIED tada end
            Next

            '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            For cnt = 0 To 1
                Me.optShiiresaki(cnt).Enabled = True
            Next
            Select Case True
                Case optShiiresaki(0).Value
                    With cboDrop(1)
                        .Enabled = True
                        ' MODIFIED tada start
                        .FlatStyle = FlatStyle.Standard
                        '.TODO:.KillClickFocus = False
                        ' MODIFIED tada end
                    End With
                    btnCstSelect.Enabled = False
                    Label(4).Caption = "仕入先*"
                    Label(5).Caption = "お客様名"
                Case optShiiresaki(1).Value
                    With cboDrop(1)
                        .Enabled = False
                        ' MODIFIED tada start
                        .FlatStyle = FlatStyle.Flat
                        'TODO:.KillClickFocus = True
                        ' MODIFIED tada end
                    End With
                    btnCstSelect.Enabled = True
                    Label(4).Caption = "仕入先"
                    Label(5).Caption = "お客様名*"
            End Select
            Frame(0).Refresh()
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
            '/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////

        End If

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        'modified yukuta start
        '保証ＩＤは在庫であれば入力可
        If DspFlg = ZAIKO Then
            imtxtTextGds_asrid.Enabled = True
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imtxtTextGds_asrid.Enabled = False
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '修正画面用画面抑止処理（買取③新車/月締済）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Kaitori_3(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日*"
        Label_whdate.Caption = "入庫年月日"

        '税区分オプションボタンを抑止する
        For cnt = 0 To 2
            Me.optTaxDiv(cnt).Enabled = False
        Next

        '仕入区分オプションボタンを抑止する
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = False
        Next

        '新中区分オプションボタンを抑止する
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = False
        Next

        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
        '仕入先区分オプションボタンを抑止する
        For cnt = 0 To 1
            Me.optShiiresaki(cnt).Enabled = False
        Next
        'お客様選択ボタンの抑止を制御する
        Me.btnCstSelect.Enabled = False
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

        '機種、タイプ、カラー､年式を抑止する
        For cnt = 0 To 3
            cboCboBox(cnt).Enabled = False
            ' MODIFIED tada start
            cboCboBox(cnt).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(cnt).KillClickFocus = True
            ' MODIFIED tada end
        Next

        '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリを抑止する
        For cnt = 0 To 4
            cboDrop(cnt).Enabled = False
            ' MODIFIED tada start
            cboDrop(cnt).FlatStyle = FlatStyle.Flat
            'TODO:cboDrop(cnt).KillClickFocus = True
            ' MODIFIED tada end
        Next

        'フレームナンバー、フレームナンバーＨＥＡＤ、エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
        For cnt = 4 To 7
            imtxtText(cnt).Enabled = False
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Next

        imnumNumber(0).Enabled = False '排気量（非活性）
        imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imnumNumber(2).Enabled = False '仕入価格（非活性）
        imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imnumNumber(5).Enabled = False '仕切修正（非活性）
        imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imnumNumber(8).Enabled = False '標準小売価格（非活性）
        imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(0).Enabled = False '仕入年月日（非活性）
        imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(1).Enabled = False '完検証有効期限（非活性）
        imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(2).Enabled = False '入庫年月日（非活性）
        imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '新車のため抑止する項目
        imnumNumber(1).Enabled = False '走行距離（非活性）
        imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
        ' MODIFIED tada start
        cboCboBox(4).FlatStyle = FlatStyle.Flat
        'TODO:cboCboBox(4).KillClickFocus = True
        ' MODIFIED tada end
        '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
        imtxtText(8).Enabled = False '登録番号（かな）（非活性）
        imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imtxtText(9).Enabled = False '登録番号（番号）（非活性）
        imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(3).Enabled = False '初年度登録年月日（非活性）
        imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(4).Enabled = False '登録年月日（非活性）
        imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(5).Enabled = False '車検期限（非活性）
        imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(6).Enabled = False '自賠責期限（非活性）
        imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '売上状態コードによって制御する
        '売上済の場合
        If DspFlg = URIAGE Then
            cboDrop(5).Enabled = False '置場所（非活性）
            ' MODIFIED tada start
            cboDrop(5).FlatStyle = FlatStyle.Flat
            'TODO:cboDrop(5).KillClickFocus = True
            ' MODIFIED tada end
            Me.btnRepReg.Enabled = False '加修登録ボタン（非活性）
        Else
            '売上未の場合
            cboDrop(5).Enabled = True '置場所（活性）
            ' MODIFIED tada start
            cboDrop(5).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(5).KillClickFocus = False
            ' MODIFIED tada end
            Me.btnRepReg.Enabled = True '加修登録ボタン（活性）
        End If

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        'modified yukuta start
        '保証ＩＤは在庫であれば入力可
        If DspFlg = ZAIKO Then
            imtxtTextGds_asrid.Enabled = True
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imtxtTextGds_asrid.Enabled = False
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If
        'modified yukuta end

    End Sub

    '--------------------------------------
    '概要
    '修正画面用画面抑止処理（買取④中古/月締済）
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ   ：DspFlg      ,I, 画面表示形式フラグ(0：在庫、1：売上済、2：成約中）
    '返り値   ：なし
    '履歴
    '       新規作成    2001/12/12
    '--------------------------------------
    Private Sub setRepScreen_Kaitori_4(ByRef DspFlg As Short)

        Dim cnt As Short 'カウンタ

        On Error Resume Next
        Err.Clear()

        'オプションボタン初期化
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = True
            Me.optTaxDiv(cnt).Enabled = True
        Next
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = True
        Next

        'ラベルを切り替える
        Label_sprdate.Caption = "仕入年月日*"
        Label_whdate.Caption = "入庫年月日"

        '税区分オプションボタンを抑止する
        For cnt = 0 To 2
            Me.optTaxDiv(cnt).Enabled = False
        Next

        '仕入区分オプションボタンを抑止する
        For cnt = 0 To 2
            Me.optBuyingDiv(cnt).Enabled = False
        Next

        '新中区分オプションボタンを抑止する
        For cnt = 0 To 1
            Me.optUsedDiv(cnt).Enabled = False
        Next

        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
        '仕入先区分オプションボタンを抑止する
        For cnt = 0 To 1
            Me.optShiiresaki(cnt).Enabled = False
        Next
        'お客様選択ボタンの抑止を制御する
        Me.btnCstSelect.Enabled = False
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

        '機種、タイプ、カラー､年式を抑止する
        For cnt = 0 To 3
            cboCboBox(cnt).Enabled = False
            ' MODIFIED tada start
            cboCboBox(cnt).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(cnt).KillClickFocus = True
            ' MODIFIED tada end
        Next

        '商品区分、仕入先、メーカー、自店カテゴリ、カタログカテゴリを抑止する
        For cnt = 0 To 4
            cboDrop(cnt).Enabled = False
            ' MODIFIED tada start
            cboDrop(cnt).FlatStyle = FlatStyle.Flat
            'TODO:cboDrop(cnt).KillClickFocus = True
            ' MODIFIED tada end
        Next

        'フレームナンバー、フレームナンバーＨＥＡＤ、エンジンナンバー、エンジンナンバーＨＥＡＤの抑止
        For cnt = 4 To 7
            imtxtText(cnt).Enabled = False
            imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        Next

        imnumNumber(0).Enabled = False '排気量（非活性）
        imnumNumber(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imnumNumber(2).Enabled = False '仕入価格（非活性）
        imnumNumber(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imnumNumber(5).Enabled = False '仕切修正（非活性）
        imnumNumber(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(0).Enabled = False '仕入年月日（非活性）
        imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        imdateDate(2).Enabled = False '入庫年月日（非活性）
        imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '中古車のため抑止する項目
        imdateDate(1).Enabled = False '完検証有効期限（非活性）
        imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '売上状態コードによって制御する
        '売上済の場合
        If DspFlg = URIAGE Then
            imnumNumber(1).Enabled = False '走行距離（非活性）
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imnumNumber(8).Enabled = False '標準小売価格（非活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            cboDrop(5).Enabled = False '置場所（非活性）
            ' MODIFIED tada start
            cboDrop(5).FlatStyle = FlatStyle.Flat
            'TODO:cboDrop(5).KillClickFocus = True
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False '登録番号（地区）（非活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = False '登録番号（かな）（非活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxtText(9).Enabled = False '登録番号（番号）（非活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(3).Enabled = False '初年度登録年月日（非活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(4).Enabled = False '登録年月日（非活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(5).Enabled = False '車検期限（非活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imdateDate(6).Enabled = False '自賠責期限（非活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Me.btnRepReg.Enabled = False '加修登録ボタン（非活性）
        Else
            '売上未の場合
            imnumNumber(1).Enabled = True '走行距離（活性）
            imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imnumNumber(8).Enabled = True '標準小売価格（活性）
            imnumNumber(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            cboDrop(5).Enabled = True '置場所（活性）
            ' MODIFIED tada start
            cboDrop(5).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(5).KillClickFocus = False
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True '登録番号（地区）（活性）
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
            '/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtText(8).Enabled = True '登録番号（かな）（活性）
            imtxtText(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxtText(9).Enabled = True '登録番号（番号）（活性）
            imtxtText(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(3).Enabled = True '初年度登録年月日（活性）
            imdateDate(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(4).Enabled = True '登録年月日（活性）
            imdateDate(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(5).Enabled = True '車検期限（活性）
            imdateDate(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imdateDate(6).Enabled = True '自賠責期限（活性）
            imdateDate(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Me.btnRepReg.Enabled = True '加修登録ボタン（活性）
        End If

        '売上状態コードによって仕入情報削除ボタンの抑止を制御する
        If DspFlg <> ZAIKO Then
            Me.btnStcDel.Enabled = False
        Else
            Me.btnStcDel.Enabled = True
        End If

        'modified yukuta start
        '保証ＩＤは在庫であれば入力可
        If DspFlg = ZAIKO Then
            imtxtTextGds_asrid.Enabled = True
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        Else
            imtxtTextGds_asrid.Enabled = False
            imtxtTextGds_asrid.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
        End If
        'modified yukuta end
    End Sub

	'--------------------------------------
	'概要
	'初期画面表示（商談コードから取得したデータの設定）
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：ArgvBsnCd       ,I, 商談コード
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/13
	'--------------------------------------
	Private Function makNewScreen_BsnInf(ByRef ArgvBsnCd As String) As Short
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim cnt As Short 'カウンタ
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makNewScreen_BsnInf = FAILURE
		
		'パラメータの商談コードをキーに、製品商談TBLから希望車の車両情報を検索する。
		'SQL文の作成
		strSQL = "SELECT gds_typecd,gds_usedcd,gds_cat_ctgcd,gds_store_ctgcd,"
		strSQL &= "gds_make_cd,gds_gds_model,gds_gds_type,gds_gds_clr,"
		strSQL &= "gds_gds_year,gds_hm_model,gds_hm_type,gds_hm_hes,"
		strSQL &= "gds_gds_ted,gds_gds_mirage,gds_gds_rgtarea,gds_gds_rgtkana,"
		strSQL &= "gds_gds_rgtno,gds_gds_frmhed,gds_gds_frmno,gds_gds_enghed,"
		'/////修正 2004/02/05 江崎 Ver3.00 調整項目No1021-1 対応_S /////
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S /////
		strSQL &= "gds_gds_engno,gds_gds_rgtfstdate,gds_gds_motlmt,gds_mainprc,gds_gds_rgtdate "
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E /////
		'/////修正 2004/02/05 江崎 Ver3.00 調整項目No1021-1 対応_E /////
		strSQL &= "FROM TTB_BSNSTD "
		strSQL = strSQL & "WHERE bsn_cd = " & "" & ZZ00_Com.com_convSQL(ArgvBsnCd) & " AND "
		strSQL &= "del_flg = 0"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		'レコードセット作成処理の返り値を判定
		If nRet <> SUCCESS Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Exit Function
		End If
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'フレームナンバーが設定されている場合、在庫に存在するか確認する
        'If rs.Fields("gds_gds_frmhed").Value <> vbNullString And rs.Fields("gds_gds_frmno").Value <> vbNullString Then
        If Not IsDBNull(rs.Fields("gds_gds_frmhed").Value) And Not IsDBNull(rs.Fields("gds_gds_frmno").Value) Then

            nRet = chkZaikoExist(ByVal6(rs.Fields("gds_gds_frmhed").Value), ByVal6(rs.Fields("gds_gds_frmno").Value))
            If nRet = SUCCESS Then
                '在庫に存在する場合
                nRet = makNewScreen_BsnInf_zaiko(ByVal6(rs.Fields("gds_gds_frmhed").Value), ByVal6(rs.Fields("gds_gds_frmno").Value))
                rs.Close()
                rs = Nothing
                If nRet <> SUCCESS Then
                    Exit Function
                End If
                '変更前データ取得処理を呼び出す。
                Call setBefDataChg()
            Else
                '在庫に存在しない場合、取得した商談情報を「買取」対象データとして表示する
                nRet = makNewScreen_BsnInf_kaitori(rs)
                If nRet <> SUCCESS Then
                    rs.Close()
                    rs = Nothing
                    Exit Function
                End If
                '変更前データクリア処理を呼び出す。
                Call setClrDataChg()
            End If
        Else
            'フレームナンバーが設定されていない場合、取得した商談情報を「買取」対象データとして表示する
            nRet = makNewScreen_BsnInf_kaitori(rs)
            If nRet <> SUCCESS Then
                rs.Close()
                rs = Nothing
                Exit Function
            End If
            '変更前データクリア処理を呼び出す。
            Call setClrDataChg()
        End If

        '返り値に正常を設定
        Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'新規画面コンボ作成処理（商談情報の引継ありの場合）
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：rs         　   ,I, レコードセット
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/13
	'--------------------------------------
	Private Function makCboNewScreenBsn(ByRef rs As ADODB.RecordSet) As Short
		
		Dim nRet As Short '処理結果コード
		Dim cnt As Short 'カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makCboNewScreenBsn = FAILURE
		
		'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next
		'手入力部分に引継ぎデータを設定する
		If IsNull6(rs.Fields("gds_gds_model").Value) = True Then
			cboCboBox(0).Text = vbNullString
		Else
			cboCboBox(0).Text = rs.Fields("gds_gds_model").Value
		End If
		If IsNull6(rs.Fields("gds_gds_type").Value) = True Then
			cboCboBox(1).Text = vbNullString
		Else
			cboCboBox(1).Text = rs.Fields("gds_gds_type").Value
		End If
		If IsNull6(rs.Fields("gds_gds_clr").Value) = True Then
			cboCboBox(2).Text = vbNullString
		Else
			cboCboBox(2).Text = rs.Fields("gds_gds_clr").Value
		End If
		If IsNull6(rs.Fields("gds_gds_year").Value) = True Then
			cboCboBox(3).Text = vbNullString
		Else
			cboCboBox(3).Text = rs.Fields("gds_gds_year").Value
		End If
		
		'xDropオブジェクトの設定
		'（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
		'引継ぎデータが選択された状態にする。
		
        '仕入先
        ' MODIFIED tada
        cboDrop(1).Items.Clear()
		nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI)
		If nRet <> SUCCESS Then
			Exit Function
		End If
        '置場所
        ' MODIFIED tada
        cboDrop(5).Items.Clear()
		nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI)
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
		If IsNull6(rs.Fields("gds_typecd").Value) = False Then
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
		Else
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
		If IsNull6(rs.Fields("gds_make_cd").Value) = False Then
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_make_cd").Value))
		Else
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
		If IsNull6(rs.Fields("gds_store_ctgcd").Value) = False Then
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("gds_store_ctgcd").Value))
		Else
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
		If IsNull6(rs.Fields("gds_cat_ctgcd").Value) = False Then
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("gds_cat_ctgcd").Value))
		Else
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録地区
        ' MODIFIED tada
        cboCboBox(4).Items.Clear()
		If IsNull6(rs.Fields("gds_gds_rgtarea").Value) = False Then
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_gds_rgtarea").Value))
		Else
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI)
		End If
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'xComboのリストに絞込んだ内容をセットする
		If cboDrop(2).Text <> vbNullString Then
			'（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
			nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
			'（在庫共通）タイプコンボボックス作成処理を呼び出す
			nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then
			
			'（在庫共通）カラーコンボボックス作成処理を呼び出す
			nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then
			
			'（在庫共通）年式コンボボックス作成処理を呼び出す
			nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
		End If
		
		'コンボボックスの文字サイズを調整する
		Call Combo_Size(Me)
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'初期画面表示（車両情報の設定）
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：ArgvFrmHed      ,I, フレームナンバーＨＥＡＤ
	'         ：ArgvFrmNo    　 ,I, フレームナンバー
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/13
	'       修正　　    2004/12/28    SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function makNewScreen_CarInf(ByRef ArgvFrmHed As String, ByRef ArgvFrmNo As String) As Short
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim cnt As Short 'カウンタ
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makNewScreen_CarInf = FAILURE
		
		'パラメータのフレームナンバーをキーに、車両情報TBLから車両情報を検索する。
		'SQL文の作成
		strSQL = "SELECT gds_usedcd,gds_typecd,maker_cd,cat_ctgcd,store_ctgcd,"
		strSQL &= "gds_model,gds_type,gds_clr,gds_year,"
		strSQL &= "hm_model,hm_type,hm_hes,gds_enghed,gds_engno,"
		strSQL &= "gds_ted,gds_rgtarea,gds_rgtkana,gds_rgtno,"
		strSQL &= "gds_rgtdate,gds_rgtfstdate,gds_motlmt,gds_milarge,"
		'/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
		strSQL &= "gds_callmt,cst_cd "
		'/////修正 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
		strSQL &= "FROM TTB_GDSINF "
		strSQL = strSQL & "WHERE gds_frmhed = " & "" & ZZ00_Com.com_convSQL(ArgvFrmHed) & " AND "
		strSQL = strSQL & "gds_frmno = " & "" & ZZ00_Com.com_convSQL(ArgvFrmNo) & " AND "
		strSQL &= "del_flg = 0"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		'レコードセット作成処理の返り値を判定
		If nRet <> SUCCESS Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Exit Function
		End If
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'新規画面コンボ作成処理（お客様からの引継データありの場合）を呼び出す
		nRet = makCboNewScreenCst(rs)
		If nRet <> SUCCESS Then
			rs.Close()
			rs = Nothing
			Exit Function
		End If
		
		'コンボ以外のデータを仕入管理画面に反映する
		
		'##修正_S 2001/12/16 橋本 故障処理票IT12-070対応
		'仕入区分/新中区分は買取/中古とする
		optBuyingDiv(0).Value = True
		optUsedDiv(1).Value = True
		'##修正_E 2001/12/16 橋本 故障処理票IT12-070対応
		
		'社内機種
		If IsNull6(rs.Fields("hm_model").Value) = False Then
			imtxtText(1).Text = rs.Fields("hm_model").Value
		End If
		
		'社内タイプ
		If IsNull6(rs.Fields("hm_type").Value) = False Then
			imtxtText(2).Text = rs.Fields("hm_type").Value
		End If
		
		'HES名
		If IsNull6(rs.Fields("hm_hes").Value) = False Then
			imtxtText(3).Text = rs.Fields("hm_hes").Value
		End If
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		imtxtText(4).Text = ArgvFrmHed
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰ
		imtxtText(5).Text = ArgvFrmNo
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
		If IsNull6(rs.Fields("gds_enghed").Value) = False Then
			imtxtText(6).Text = rs.Fields("gds_enghed").Value
		End If
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
		If IsNull6(rs.Fields("gds_engno").Value) = False Then
			imtxtText(7).Text = rs.Fields("gds_engno").Value
		End If
		
		'排気量
		If IsNull6(rs.Fields("gds_ted").Value) = True Then
            imnumNumber(0).Text = vbNullString
        Else
            'modified yukuta
            imnumNumber(0).Value = CDec(rs.Fields("gds_ted").Value)
		End If
		
		'走行距離
		If IsNull6(rs.Fields("gds_milarge").Value) = True Then
            imnumNumber(1).Text = vbNullString
		Else
            'modified yukuta
            imnumNumber(1).Value = CDec(rs.Fields("gds_milarge").Value)
		End If
		
        '登録番号（かな）
        If IsNull6(rs.Fields("gds_rgtkana").Value) = False Then
            imtxtText(8).Text = rs.Fields("gds_rgtkana").Value
        End If
		
		'登録番号（番号）
		If IsNull6(rs.Fields("gds_rgtno").Value) = False Then
			imtxtText(9).Text = rs.Fields("gds_rgtno").Value
		End If
		
		'初年度登録年月日
		If IsNull6(rs.Fields("gds_rgtfstdate").Value) = True Then
            imdateDate(3).Text = "____/__/__"
		Else
			imdateDate(3).Value = Format6(rs.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
		End If
		
		'登録年月日
		If IsNull6(rs.Fields("gds_rgtdate").Value) = True Then
            imdateDate(4).Text = "____/__/__"
		Else
			imdateDate(4).Value = Format6(rs.Fields("gds_rgtdate").Value, "YYYY/MM/DD")
		End If
		
		'車検期限
		If IsNull6(rs.Fields("gds_motlmt").Value) = True Then
            imdateDate(5).Text = "____/__/__"
		Else
			imdateDate(5).Value = Format6(rs.Fields("gds_motlmt").Value, "YYYY/MM/DD")
		End If
		
		'自賠責期限
		If IsNull6(rs.Fields("gds_callmt").Value) = True Then
            imdateDate(6).Text = "____/__/__"
		Else
			imdateDate(6).Value = Format6(rs.Fields("gds_callmt").Value, "YYYY/MM/DD")
		End If
		
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		optShiiresaki(0).Enabled = True '仕入先区分（「仕入先」を活性化）
		optShiiresaki(1).Enabled = True '仕入先区分（「お客様」を活性化）
		optShiiresaki(0).Value = True '仕入先区分は「仕入先」を選択
		imtxtCust.Text = "" 'お客様名はクリア
		If IsNull6(rs.Fields("cst_cd").Value) = False Then
			imtxtCust.Text = rs.Fields("cst_cd").Value
		End If
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		'レコードセットを開放する
		rs.Close()
		rs = Nothing
		
		'各コントロールの活性/非活性設定
		'仕入情報登録ボタンにする
		Call ZZ00_Com.com_initSSCommand(btnStcReg, 401, "仕入情報を登録します。")
		'クリアボタンにする
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "入力内容をクリアします。")
		'仕入情報登録を抑止解除する
		Me.btnStcReg.Enabled = True
		'商品選択ボタンを抑止解除する
		Me.btnGdsSelect.Enabled = True
		'車両選択ボタンを抑止解除する
		Me.btnCarSelect.Enabled = True
		'仕入情報削除ボタンを抑止する
		Me.btnStcDel.Enabled = False
		'加修登録ボタンを抑止する
		Me.btnRepReg.Enabled = False
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		'お客様選択ボタンを抑止する
		Me.btnCstSelect.Enabled = False
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		imtxtText(0).Text = vbNullString
		For cnt = 0 To 3
			imtxtText(cnt).Enabled = False
			imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		Next
		
		For cnt = 0 To 5
            cboDrop(cnt).Enabled = True
            ' MODIFIED tada start
			cboDrop(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(cnt).KillClickFocus = False
            ' MODIFIED tada end
		Next
		
		For cnt = 2 To 8
			imnumNumber(cnt).Value = 0
			If cnt = 3 Or cnt = 4 Or cnt = 6 Or cnt = 7 Then
				imnumNumber(cnt).Enabled = False
				imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Else
				imnumNumber(cnt).Enabled = True
				imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			End If
		Next
		
		imdateDate(0).Value = Null6
		imdateDate(0).Enabled = True
		imdateDate(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		imdateDate(1).Value = Null6
		imdateDate(1).Enabled = False
		imdateDate(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		imdateDate(2).Value = Null6
		imdateDate(2).Enabled = True
		imdateDate(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		
		'仕入年月日にシステム日付を設定
		Me.imdateDate(0).Value = Format6(Now, "YYYY/MM/DD")
		
		'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
		imtxtCustCd.Text = g_ArgvCstCd
		'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
		
		'新中区分による切り分け
		If optUsedDiv(0).Value = True Then
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada end
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
			imnumNumber(1).Enabled = False
			imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			For cnt = 8 To 9
				imtxtText(cnt).Enabled = False
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Next
			For cnt = 3 To 6
				imdateDate(cnt).Enabled = False
				imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Next
			'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			'標準小売価格(税抜)を入力必須にする
			Label_stdprc.Caption = "標準小売価格(税抜)*"
			'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			optTaxDiv(1).Value = True
		Else
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
			imnumNumber(1).Enabled = True
			imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			For cnt = 8 To 9
				imtxtText(cnt).Enabled = True
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			For cnt = 3 To 6
				imdateDate(cnt).Enabled = True
				imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			'標準小売価格(税抜)を未入力可にする
			Label_stdprc.Caption = "標準小売価格(税抜)"
			'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			optTaxDiv(0).Value = True
		End If

		'返り値にSUCCESSを設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'新規画面コンボ作成処理（お客様からの引継データありの場合）
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：rs         　   ,I, レコードセット
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/13
	'--------------------------------------
	Private Function makCboNewScreenCst(ByRef rs As ADODB.RecordSet) As Short
		
		Dim nRet As Short '処理結果コード
		Dim cnt As Short 'カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makCboNewScreenCst = FAILURE
		
		'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next
		'手入力部分に引継ぎデータを設定する
		If IsNull6(rs.Fields("gds_model").Value) = True Then
			cboCboBox(0).Text = vbNullString
		Else
			cboCboBox(0).Text = rs.Fields("gds_model").Value
		End If
		If IsNull6(rs.Fields("gds_type").Value) = True Then
			cboCboBox(1).Text = vbNullString
		Else
			cboCboBox(1).Text = rs.Fields("gds_type").Value
		End If
		If IsNull6(rs.Fields("gds_clr").Value) = True Then
			cboCboBox(2).Text = vbNullString
		Else
			cboCboBox(2).Text = rs.Fields("gds_clr").Value
		End If
		If IsNull6(rs.Fields("gds_year").Value) = True Then
			cboCboBox(3).Text = vbNullString
		Else
			cboCboBox(3).Text = rs.Fields("gds_year").Value
		End If
		
		'xDropオブジェクトの設定
		'（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
		'引継ぎデータが選択された状態にする。
		
        '仕入先
        ' MODIFIED tada
        cboDrop(1).Items.Clear()
		nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI)
		If nRet <> SUCCESS Then
			Exit Function
		End If
        '置場所
        ' MODIFIED tada
        cboDrop(5).Items.Clear()
		nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI)
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
		If IsNull6(rs.Fields("gds_typecd").Value) = False Then
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
		Else
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
		If IsNull6(rs.Fields("maker_cd").Value) = False Then
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("maker_cd").Value))
		Else
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
		If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("store_ctgcd").Value))
		Else
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
		If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("cat_ctgcd").Value))
		Else
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録地区
        ' MODIFIED tada
        cboCboBox(4).Items.Clear()
		If IsNull6(rs.Fields("gds_rgtarea").Value) = False Then
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_rgtarea").Value))
		Else
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI)
		End If
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'xComboのリストに絞込んだ内容をセットする
		If cboDrop(2).Text <> vbNullString Then
			'（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
			nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
			'（在庫共通）タイプコンボボックス作成処理を呼び出す
			nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then
			
			'（在庫共通）カラーコンボボックス作成処理を呼び出す
			nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then
			
			'（在庫共通）年式コンボボックス作成処理を呼び出す
			nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
		End If
		
		'コンボボックスの文字サイズを調整する
		Call Combo_Size(Me)
		
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'既存在庫チェック
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ ：FrmNoHed             ,I,    フレームナンバーＨＥＡＤ
	'       ：FrmNo                ,I,    フレームナンバー
	'返り値  :SUCCESS               存在する
	'       ：FAILURE               存在しない
	'履歴
	'       新規作成    2001/12/14
	'--------------------------------------
	Public Function chkZaikoExist(ByRef FrmNoHed As String, ByRef frmno As String) As Short
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'SQL文の作成
		strSQL = "SELECT sprstc_cd FROM TTB_SPRSTCINF WHERE "
		strSQL = strSQL & "spr_frmhed = " & ZZ00_Com.com_convSQL(FrmNoHed) & " AND "
		strSQL = strSQL & "spr_frmno = " & ZZ00_Com.com_convSQL(frmno) & " AND "
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S 条件復活 /////
		strSQL &= "(sell_statcd = '0' OR sell_statcd = '1') AND "
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E 条件復活 /////
		strSQL &= "del_flg = 0"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		rs.Close()
		rs = Nothing
		
		'レコードセット作成処理の返り値を判定
		Select Case nRet
			Case 0 '条件に合致するデータが存在する場合
				Return SUCCESS
			Case Else
				Return FAILURE
		End Select
		
		'返り値にSUCCESSを設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'商談からの買取対象データ表示処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：rs              ,I, 取得した商談情報
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/14
	'       修正　　    2004/12/28   SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------
	Private Function makNewScreen_BsnInf_kaitori(ByRef rs As ADODB.RecordSet) As Short
		
		Dim nRet As Short '処理結果コード
		Dim cnt As Short 'カウンタ
		Dim GetStdPrc As Decimal '標準小売価格格納用
		Dim GetStdWsprc As Decimal '基本仕切価格格納用
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makNewScreen_BsnInf_kaitori = FAILURE
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'新規画面コンボ作成処理（商談からの引継データありの場合）を呼び出す
		nRet = makCboNewScreenBsn(rs)
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'コンボ以外のデータを仕入管理画面に反映する
		
		'新中区分
		optUsedDiv(rs.Fields("gds_usedcd").Value).Value = True
		
		'社内機種
		If IsNull6(rs.Fields("gds_hm_model").Value) = False Then
			imtxtText(1).Text = rs.Fields("gds_hm_model").Value
		End If
		
		'社内タイプ
		If IsNull6(rs.Fields("gds_hm_type").Value) = False Then
			imtxtText(2).Text = rs.Fields("gds_hm_type").Value
		End If
		
		'HES名
		If IsNull6(rs.Fields("gds_hm_hes").Value) = False Then
			imtxtText(3).Text = rs.Fields("gds_hm_hes").Value
		End If
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		If IsNull6(rs.Fields("gds_gds_frmhed").Value) = False Then
			imtxtText(4).Text = rs.Fields("gds_gds_frmhed").Value
		End If
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰ
		If IsNull6(rs.Fields("gds_gds_frmno").Value) = False Then
			imtxtText(5).Text = rs.Fields("gds_gds_frmno").Value
		End If
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
		If IsNull6(rs.Fields("gds_gds_enghed").Value) = False Then
			imtxtText(6).Text = rs.Fields("gds_gds_enghed").Value
		End If
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
		If IsNull6(rs.Fields("gds_gds_engno").Value) = False Then
			imtxtText(7).Text = rs.Fields("gds_gds_engno").Value
		End If
		
		'排気量
		If IsNull6(rs.Fields("gds_gds_ted").Value) = True Then
            imnumNumber(0).Text = vbNullString
        Else
            'modified yukuta
            imnumNumber(0).Value = CDec(rs.Fields("gds_gds_ted").Value)
		End If
		
		'走行距離
		If IsNull6(rs.Fields("gds_gds_mirage").Value) = True Then
            imnumNumber(1).Text = vbNullString
		Else
            'modified yukuta
            imnumNumber(1).Value = CDec(rs.Fields("gds_gds_mirage").Value)
		End If
		
		'登録番号（かな）
		If IsNull6(rs.Fields("gds_gds_rgtkana").Value) = False Then
			imtxtText(8).Text = rs.Fields("gds_gds_rgtkana").Value
		End If
		
		'登録番号（番号）
		If IsNull6(rs.Fields("gds_gds_rgtno").Value) = False Then
			imtxtText(9).Text = rs.Fields("gds_gds_rgtno").Value
		End If
		
		'初年度登録年月日
		If IsNull6(rs.Fields("gds_gds_rgtfstdate").Value) = True Then
            imdateDate(3).Text = "____/__/__"
		Else
			imdateDate(3).Value = Format6(rs.Fields("gds_gds_rgtfstdate").Value, "YYYY/MM/DD")
		End If
		
		'/////追加 2004/02/05 江崎 Ver3.00 調整項目No1021-1 対応_S /////
		'登録年月日
		If IsNull6(rs.Fields("gds_gds_rgtdate").Value) = True Then
            imdateDate(4).Text = "____/__/__"
		Else
			imdateDate(4).Value = Format6(rs.Fields("gds_gds_rgtdate").Value, "YYYY/MM/DD")
		End If
		'/////追加 2004/02/05 江崎 Ver3.00 調整項目No1021-1 対応_E /////
		
		'車検期限
		If IsNull6(rs.Fields("gds_gds_motlmt").Value) = True Then
            imdateDate(5).Text = "____/__/__"
		Else
			imdateDate(5).Value = Format6(rs.Fields("gds_gds_motlmt").Value, "YYYY/MM/DD")
		End If
		
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S /////
		
		'仕入価格、標準小売価格の表示
		nRet = getPrcInf(rs, GetStdPrc, GetStdWsprc)
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'仕入価格
		imnumNumber(2).Value = GetStdWsprc
		'標準小売価格
		imnumNumber(8).Value = GetStdPrc
		
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E /////
		
		'レコードセットを開放する
		rs.Close()
		rs = Nothing
		
		'各コントロールの活性/非活性設定
		'仕入情報登録ボタンにする
		Call ZZ00_Com.com_initSSCommand(btnStcReg, 401, "仕入情報を登録します。")
		'クリアボタンにする
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3000, "入力内容をクリアします。")
		'仕入情報登録を抑止解除する
		Me.btnStcReg.Enabled = True
		'商品選択ボタンを抑止解除する
		Me.btnGdsSelect.Enabled = True
		'車両選択ボタンを抑止解除する
		Me.btnCarSelect.Enabled = True
		'仕入情報削除ボタンを抑止する
		Me.btnStcDel.Enabled = False
		'加修登録ボタンを抑止する
		Me.btnRepReg.Enabled = False
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		'お客様選択ボタンを抑止する
		Me.btnCstSelect.Enabled = False
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		imtxtText(0).Text = vbNullString
		For cnt = 0 To 3
			imtxtText(cnt).Enabled = False
			imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
		Next
		
		For cnt = 0 To 5
            cboDrop(cnt).Enabled = True
            ' MODIFIED tada start
			cboDrop(cnt).FlatStyle = FlatStyle.Standard
            'TODO:cboDrop(cnt).KillClickFocus = False
            ' MODIFIED tada end
		Next
		
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S /////
		For cnt = 2 To 8
			'        imnumNumber(cnt).Value = 0
			If cnt = 3 Or cnt = 4 Or cnt = 6 Or cnt = 7 Then
				imnumNumber(cnt).Enabled = False
				imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Else
				imnumNumber(cnt).Enabled = True
				imnumNumber(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			End If
		Next
		imnumNumber(6).Value = 0
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_E /////
		
		For cnt = 0 To 2
			imdateDate(cnt).Value = Null6
			imdateDate(cnt).Enabled = True
			imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		Next
		
		'仕入年月日にシステム日付を設定
		Me.imdateDate(0).Value = Format6(Now, "YYYY/MM/DD")
		
		'新中区分による切り分け
		If optUsedDiv(0).Value = True Then
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = False
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Flat
            'TODO:cboCboBox(4).KillClickFocus = True
            ' MODIFIED tada end
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
			imnumNumber(1).Enabled = False
			imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			For cnt = 8 To 9
				imtxtText(cnt).Enabled = False
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Next
			For cnt = 3 To 6
				imdateDate(cnt).Enabled = False
				imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
			Next
			'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			'標準小売価格(税抜)を入力必須にする
			Label_stdprc.Caption = "標準小売価格(税抜)*"
			'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			optTaxDiv(1).Value = True
		Else
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
            cboCboBox(4).Enabled = True
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            'TODO:cboCboBox(4).KillClickFocus = False
            ' MODIFIED tada end
			'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
			For cnt = 8 To 9
				imtxtText(cnt).Enabled = True
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			For cnt = 3 To 6
				imdateDate(cnt).Enabled = True
				imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			'標準小売価格(税抜)を未入力可にする
			Label_stdprc.Caption = "標準小売価格(税抜)"
			'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			optTaxDiv(0).Value = True
		End If
		
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		optShiiresaki(0).Enabled = True '仕入先区分（「仕入先」を活性化）
		optShiiresaki(1).Enabled = True '仕入先区分（「お客様」を活性化）
		optShiiresaki(0).Value = True '仕入先区分は「仕入先」を選択
		imtxtCust.Text = "" 'お客様名はクリア
		imtxtCustCd.Text = "" 'お客様コードはクリア
		'/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		
		'返り値にSUCCESSを設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'仕入からの修正対象データ表示処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ ：FrmNoHed             ,I,    フレームナンバーＨＥＡＤ
	'       ：FrmNo                ,I,    フレームナンバー
	'返り値  ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/14
	'       修正　　    2004/12/27     SAGARA Ver4.0対応(調整項目6)
	'       修正        2004/12/28     SAGARA Ver4.0対応(調整項目a1)
	'       修正        2005/01/21     SAGARA Ver4.0対応(調整項目15)
	'--------------------------------------
	Public Function makNewScreen_BsnInf_zaiko(ByRef FrmNoHed As String, ByRef frmno As String) As Short
		
		Dim nRet As Short '処理結果コード
		Dim DspFlg As Short '画面表示切りかえ判定用
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化する
		makNewScreen_BsnInf_zaiko = FAILURE
		
		'仕入情報を取得するＳＱＬ文を作成
		strSQL = ""
		strSQL &= "SELECT "
		strSQL &= "STC.sprstc_cd, "
		strSQL &= "STC.spr_typecd, "
		strSQL &= "GDS.gds_typecd, "
		strSQL &= "STC.spr_usedcd, "
		strSQL &= "STC.spr_date, "
		strSQL &= "GDS.hm_model, "
		strSQL &= "GDS.hm_type, "
		strSQL &= "GDS.hm_hes, "
		strSQL &= "STC.spr_frmhed, "
		strSQL &= "STC.spr_frmno, "
		strSQL &= "GDS.gds_enghed, "
		strSQL &= "GDS.gds_engno, "
		strSQL &= "GDS.gds_ted, "
		strSQL &= "STC.spr_dist, "
		strSQL &= "STC.spr_prc, "
		strSQL &= "STC.spr_tax, "
		strSQL &= "STC.spr_prctaxfree, "
		strSQL &= "STC.spr_prctypecd, "
		strSQL &= "STC.spr_prcmod, "
		strSQL &= "STC.spr_rprprc, "
		strSQL &= "STC.spr_stcprc, "
		strSQL &= "STC.std_prc, "
		strSQL &= "STC.spr_exaper, "
		strSQL &= "STC.spr_whdate, "
		strSQL &= "GDS.gds_rgtkana, "
		strSQL &= "GDS.gds_rgtno, "
		strSQL &= "GDS.gds_rgtfstdate, "
		strSQL &= "GDS.gds_rgtdate, "
		strSQL &= "GDS.gds_motlmt, "
		strSQL &= "GDS.gds_callmt, "
		strSQL &= "STC.buyer_cd, "
		strSQL &= "GDS.maker_cd, "
		strSQL &= "GDS.store_ctgcd, "
		strSQL &= "GDS.cat_ctgcd, "
		strSQL &= "STC.wh_cd, "
		strSQL &= "GDS.gds_rgtarea, "
		strSQL &= "GDS.gds_model, "
		strSQL &= "GDS.gds_type, "
		strSQL &= "GDS.gds_clr, "
		strSQL &= "GDS.gds_year, "
		strSQL &= "STC.sell_statcd, "
		strSQL &= "STC.last_update AS stc_last_update, "
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
		strSQL &= "GDS.last_update AS gds_last_update, "
		strSQL &= "STC.buyer_type_cd, "
		strSQL &= "STC.cst_cd "
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////
		'********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		strSQL &= ", "
		strSQL &= "STC.spr_selldate "
		'********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		strSQL &= "FROM"
		strSQL &= "      (TTB_GDSINF AS GDS "
		strSQL &= "        INNER JOIN "
		strSQL &= "       TTB_SPRSTCINF AS STC "
		strSQL &= "         ON GDS.gds_frmhed = STC.spr_frmhed AND "
		strSQL &= "            GDS.gds_frmno  = STC.spr_frmno "
		strSQL &= "      )"
		strSQL &= "WHERE "
		strSQL = strSQL & "STC.spr_frmhed =" & ZZ00_Com.com_convSQL(FrmNoHed) & " AND "
		strSQL = strSQL & "STC.spr_frmno =" & ZZ00_Com.com_convSQL(frmno) & " AND "
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S 条件復活 /////
		'********<< 2005/01/21 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
		'｢在庫検索(ZK01)｣から画面遷移した場合は、｢売上状態ｺｰﾄﾞ｣を検索条件に含めない
		If g_ZK02FormID <> "ZK02" Then
			'｢売上状態ｺｰﾄﾞ｣="0:在庫/1:成約"のﾚｺｰﾄﾞを検索する
			strSQL &= "(STC.sell_statcd = '0' OR STC.sell_statcd = '1') AND "
		End If
		'********<< 2005/01/21 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
		'/////修正 2002/11/01 橋本 Ver2.01 調整項目No126、127対応_S 条件復活 /////
		strSQL &= "(STC.del_flg = 0 AND GDS.del_flg = 0)"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		If nRet <> SUCCESS Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Exit Function
		End If
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'新規画面コンボ作成処理（仕入データ）を呼び出す
		nRet = makCboNewScreenStr(rs)
		If nRet <> SUCCESS Then
			rs.Close()
			rs = Nothing
			Exit Function
		End If
		
		'コンボ以外のデータを仕入管理画面に反映する
		
		'仕入在庫情報番号
		imtxtText(0).Text = rs.Fields("sprstc_cd").Value
		
		'仕入区分（必須）
		optBuyingDiv(rs.Fields("spr_typecd").Value).Value = True
		
		'新中区分（必須）
		optUsedDiv(rs.Fields("spr_usedcd").Value).Value = True
		'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		'新中区分によって、｢標準小売価格｣のラベル名を設定する。
		If optUsedDiv(0).Value = True Then
			'｢新車｣の場合、標準小売価格(税抜)を入力必須にする
			Label_stdprc.Caption = "標準小売価格(税抜)*"
		Else
			'｢中古車｣の場合、標準小売価格(税抜)を未入力可にする
			Label_stdprc.Caption = "標準小売価格(税抜)"
		End If
		'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
		
		'/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
		'/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_S /////
		'仕入先区分（必須）
		optShiiresaki(rs.Fields("buyer_type_cd").Value).Value = True
		'お客様名
		If IsNull6(rs.Fields("cst_cd").Value) = False Then
			imtxtCustCd.Text = rs.Fields("cst_cd").Value
			imtxtCust.Text = GetCstName(ByVal6(rs.Fields("cst_cd").Value))
		End If
		'/////追加 2004/01/16 江崎 Ver3.00 調整項目No109 対応_E /////
		'/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////
		
		'仕入年月日
		If IsNull6(rs.Fields("spr_date").Value) = True Then
            imdateDate(0).Text = "____/__/__"
		Else
			imdateDate(0).Value = Format6(rs.Fields("spr_date").Value, "YYYY/MM/DD")
		End If
		
		'社内機種
		If IsNull6(rs.Fields("hm_model").Value) = False Then
			imtxtText(1).Text = rs.Fields("hm_model").Value
		End If
		
		'社内タイプ
		If IsNull6(rs.Fields("hm_type").Value) = False Then
			imtxtText(2).Text = rs.Fields("hm_type").Value
		End If
		
		'HES名
		If IsNull6(rs.Fields("hm_hes").Value) = False Then
			imtxtText(3).Text = rs.Fields("hm_hes").Value
		End If
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		If IsNull6(rs.Fields("spr_frmhed").Value) = False Then
			imtxtText(4).Text = rs.Fields("spr_frmhed").Value
		End If
		
		'ﾌﾚｰﾑﾅﾝﾊﾞｰ
		If IsNull6(rs.Fields("spr_frmno").Value) = False Then
			imtxtText(5).Text = rs.Fields("spr_frmno").Value
		End If
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
		If IsNull6(rs.Fields("gds_enghed").Value) = False Then
			imtxtText(6).Text = rs.Fields("gds_enghed").Value
		End If
		
		'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
		If IsNull6(rs.Fields("gds_engno").Value) = False Then
			imtxtText(7).Text = rs.Fields("gds_engno").Value
		End If
		
		'排気量
		If IsNull6(rs.Fields("gds_ted").Value) = True Then
            imnumNumber(0).Text = vbNullString
		Else
            'modified yukuta
            imnumNumber(0).Value = CDec(rs.Fields("gds_ted").Value)
		End If
		
		'走行距離
		If IsNull6(rs.Fields("spr_dist").Value) = True Then
            imnumNumber(1).Text = vbNullString
		Else
            'modified yukuta
            imnumNumber(1).Value = CDec(rs.Fields("spr_dist").Value)
		End If
		
		'仕入価格
		If IsNull6(rs.Fields("spr_prc").Value) = True Then
			imnumNumber(2).Value = 0
		Else
			imnumNumber(2).Value = rs.Fields("spr_prc").Value
		End If
		
		'税込税抜区分コード
		optTaxDiv(rs.Fields("spr_prctypecd").Value).Value = True
		
		'消費税額
		If IsNull6(rs.Fields("spr_tax").Value) = True Then
			imnumNumber(3).Value = 0
		Else
			imnumNumber(3).Value = rs.Fields("spr_tax").Value
		End If
		
		'仕入価格 (税抜額)
		If IsNull6(rs.Fields("spr_prctaxfree").Value) = True Then
			imnumNumber(4).Value = 0
		Else
			imnumNumber(4).Value = rs.Fields("spr_prctaxfree").Value
		End If
		
		'仕切修正
		If IsNull6(rs.Fields("spr_prcmod").Value) = True Then
			imnumNumber(5).Value = 0
		Else
			imnumNumber(5).Value = rs.Fields("spr_prcmod").Value
		End If
		
		'加修費
		If IsNull6(rs.Fields("spr_rprprc").Value) = True Then
			imnumNumber(6).Value = 0
		Else
			imnumNumber(6).Value = rs.Fields("spr_rprprc").Value
		End If
		
		'商品原価
		If IsNull6(rs.Fields("spr_stcprc").Value) = True Then
			imnumNumber(7).Value = 0
		Else
			imnumNumber(7).Value = rs.Fields("spr_stcprc").Value
		End If
		
		'標準小売価格
		If IsNull6(rs.Fields("std_prc").Value) = True Then
			imnumNumber(8).Value = 0
		Else
			imnumNumber(8).Value = rs.Fields("std_prc").Value
		End If
		
		'完検証有効期限
		If IsNull6(rs.Fields("spr_exaper").Value) = True Then
            imdateDate(1).Text = "____/__/__"
		Else
			imdateDate(1).Value = Format6(rs.Fields("spr_exaper").Value, "YYYY/MM/DD")
		End If
		
		'入庫年月日
		If IsNull6(rs.Fields("spr_whdate").Value) = True Then
            imdateDate(2).Text = "____/__/__"
		Else
			imdateDate(2).Value = Format6(rs.Fields("spr_whdate").Value, "YYYY/MM/DD")
		End If
		
		'登録番号 (かな)
		If IsNull6(rs.Fields("gds_rgtkana").Value) = False Then
			imtxtText(8).Text = rs.Fields("gds_rgtkana").Value
		End If
		
		'登録番号 (番号)
		If IsNull6(rs.Fields("gds_rgtno").Value) = False Then
			imtxtText(9).Text = rs.Fields("gds_rgtno").Value
		End If
		
		'初年度登録年月日
		If IsNull6(rs.Fields("gds_rgtfstdate").Value) = True Then
            imdateDate(3).Text = "____/__/__"
		Else
			imdateDate(3).Value = Format6(rs.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
		End If
		
		'登録年月日
		If IsNull6(rs.Fields("gds_rgtdate").Value) = True Then
            imdateDate(4).Text = "____/__/__"
		Else
			imdateDate(4).Value = Format6(rs.Fields("gds_rgtdate").Value, "YYYY/MM/DD")
		End If
		
		'車検期限
		If IsNull6(rs.Fields("gds_motlmt").Value) = True Then
            imdateDate(5).Text = "____/__/__"
		Else
			imdateDate(5).Value = Format6(rs.Fields("gds_motlmt").Value, "YYYY/MM/DD")
		End If
		
		'自賠責期限
		If IsNull6(rs.Fields("gds_callmt").Value) = True Then
            imdateDate(6).Text = "____/__/__"
		Else
			imdateDate(6).Value = Format6(rs.Fields("gds_callmt").Value, "YYYY/MM/DD")
		End If
		
		'********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		'売上年月日
		If IsNull6(rs.Fields("spr_selldate").Value) = True Then
			m_SellDate = vbNullString
		Else
			m_SellDate = Format6(rs.Fields("spr_selldate").Value, "YYYY/MM/DD")
		End If
		'********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		
		'/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_S /////
		'/////修正 2005/01/07 江崎 Ver4.00 故障管理簿（Ver300以降）No.13 対応_E /////
		
		'仕入在庫情報TBLと車両情報TBLの最終更新日時を更新
		g_ZkLstUpd.lstupd_stockinf = Format6(rs.Fields("stc_last_update").Value, "YYYY/MM/DD hh:nn:ss")
		g_ZkLstUpd.lstupd_carinf = Format6(rs.Fields("gds_last_update").Value, "YYYY/MM/DD hh:nn:ss")
		
		'###---2002/01/24　修正_S---###
		'売上済新車の修正登録時に、引き継いだ登録番号等をDBから消してしまう事象を修正
		'売上状態を退避する
		'取得したデータにより、修正画面の表示形式を切り分ける（各コントロールの活性/非活性を設定する）
		If rs.Fields("sell_statcd").Value = 2 Then '売上済データの場合
			DspFlg = URIAGE
			m_SelStates = URIAGE
		ElseIf rs.Fields("sell_statcd").Value = 1 Then '成約中データの場合
			DspFlg = SEIYAKU
			m_SelStates = -1
		Else 'それ以外（在庫）の場合
			DspFlg = ZAIKO
			m_SelStates = -1
		End If
		'###---2002/01/24　修正_E---###
		
		rs.Close()
		rs = Nothing
		
		'各ボタンの抑止（共通）
		'仕入情報修正登録ボタンにする
		Call ZZ00_Com.com_initSSCommand(btnStcReg, 402, "仕入情報を修正登録します。")
		'新規仕入ボタンにする
		Call ZZ00_Com.com_initSSCommand(btnNewRec, 3403, "新規登録画面にします。")
		'商品選択、車両選択ボタンの抑止
		Me.btnGdsSelect.Enabled = False '商品選択ボタンを抑止する
		Me.btnCarSelect.Enabled = False '車両選択ボタンを抑止する
		
		'引継データの仕入区分が「委託」の場合
		If optBuyingDiv(1).Value = True Then
			Call setRepScreen_Itaku(DspFlg)
			'引継データの仕入区分が「下取」の場合
		ElseIf optBuyingDiv(2).Value = True Then
			Call setRepScreen_Shitadori(DspFlg)
		Else
			'引継データの仕入区分が「買取」の場合
			If optUsedDiv(0).Value = True Then
				If imdateDate(0).Value >= CDate6(g_CtlDate) Then
					'新車/月締未の場合
					Call setRepScreen_Kaitori_1(DspFlg)
				Else
					'新車/月締済の場合
					Call setRepScreen_Kaitori_3(DspFlg)
				End If
			Else
				'中古/月締未の場合
				If imdateDate(0).Value >= CDate6(g_CtlDate) Then
					Call setRepScreen_Kaitori_2(DspFlg)
				Else
					'中古/月締済の場合
					Call setRepScreen_Kaitori_4(DspFlg)
				End If
			End If
		End If
		
		'********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		'月締日以前に売り上げた車両に対して抑止を行う
		If optBuyingDiv(1).Value = False And DspFlg = URIAGE Then
			If CDate6(m_SellDate) >= CDate6(g_CtlDate) Then
				btnRepReg.Enabled = True '加修登録ボタン(活性)
			Else
				btnRepReg.Enabled = False '加修登録ボタン(非活性)
			End If
		Else
			btnRepReg.Enabled = True '加修登録ボタン(活性)
		End If
		'********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目６：売上済車両の加修可否判定） >>********
		
		'返り値に正常を設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'新規画面コンボ作成処理（仕入データ）
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ   ：rs            ,I, 取得した仕入情報
	'返り値   ：処理結果       ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2001/12/14
	'--------------------------------------
	Private Function makCboNewScreenStr(ByRef rs As ADODB.RecordSet) As Short
		
		Dim nRet As Short '処理結果コード
		Dim cnt As Short 'カウンタ
		
		On Error Resume Next
		Err.Clear()
		
		'処理結果をFAILUREで初期化する
		makCboNewScreenStr = FAILURE
		
		'xComboオブジェクトの設定
        For cnt = 0 To 3
            ' MODIFIED tada
            cboCboBox(cnt).Items.Clear()
        Next
		'手入力部分に引継ぎデータを設定する
		'手入力部分に引継ぎデータを設定する
		If IsNull6(rs.Fields("gds_model").Value) = True Then
			cboCboBox(0).Text = vbNullString
		Else
			cboCboBox(0).Text = rs.Fields("gds_model").Value
		End If
		If IsNull6(rs.Fields("gds_type").Value) = True Then
			cboCboBox(1).Text = vbNullString
		Else
			cboCboBox(1).Text = rs.Fields("gds_type").Value
		End If
		If IsNull6(rs.Fields("gds_clr").Value) = True Then
			cboCboBox(2).Text = vbNullString
		Else
			cboCboBox(2).Text = rs.Fields("gds_clr").Value
		End If
		If IsNull6(rs.Fields("gds_year").Value) = True Then
			cboCboBox(3).Text = vbNullString
		Else
			cboCboBox(3).Text = rs.Fields("gds_year").Value
		End If
		
		'xDropオブジェクトの設定
		'（在庫共通）コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
		'引継ぎデータが選択された状態にする。
		
        '商品区分
        ' MODIFIED tada
        cboDrop(0).Items.Clear()
		If IsNull6(rs.Fields("gds_typecd").Value) = False Then
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
		Else
			nRet = ZK_makCboGdsType(cboDrop(0), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '仕入先
        ' MODIFIED tada
        cboDrop(1).Items.Clear()
		If IsNull6(rs.Fields("buyer_cd").Value) = False Then
			nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("buyer_cd").Value))
		Else
			nRet = ZK_makCboSpr(cboDrop(1), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'メーカー
        ' MODIFIED tada
        cboDrop(2).Items.Clear()
		If IsNull6(rs.Fields("maker_cd").Value) = False Then
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("maker_cd").Value))
		Else
			nRet = ZK_makCboMaker(cboDrop(2), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '自店カテゴリ
        ' MODIFIED tada
        cboDrop(3).Items.Clear()
		If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("store_ctgcd").Value))
		Else
			nRet = ZK_makCboShopCtg(cboDrop(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        'カタログカテゴリ
        ' MODIFIED tada
        cboDrop(4).Items.Clear()
		If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("cat_ctgcd").Value))
		Else
			nRet = ZK_makCboCatCtg(cboDrop(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
        '置場所
        ' MODIFIED tada
        cboDrop(5).Items.Clear()
		If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
			nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("wh_cd").Value))
		Else
			nRet = ZK_makCboWh(cboDrop(5), enumCboDelData.enumCboDelData_NASI)
		End If
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録地区
        ' MODIFIED tada
        cboCboBox(4).Items.Clear()
		If IsNull6(rs.Fields("gds_rgtarea").Value) = False Then
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_rgtarea").Value))
		Else
			nRet = ZK_makCboRgtArea(cboCboBox(4), enumCboDelData.enumCboDelData_NASI)
		End If
		'/////修正 2004/01/09 江崎 Ver3.00 調整項目No300 対応_E /////
		If nRet <> SUCCESS Then
			Exit Function
		End If
		
		'xComboのリストに絞込んだ内容をセットする
		If cboDrop(2).Text <> vbNullString Then
			'（在庫共通）機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
			nRet = ZK_makCboModel(cboCboBox(0), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString Then
			'（在庫共通）タイプコンボボックス作成処理を呼び出す
			nRet = ZK_makCboType(cboCboBox(1), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString Then
			
			'（在庫共通）カラーコンボボックス作成処理を呼び出す
			nRet = ZK_makCboClr(cboCboBox(2), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text))
		End If
		
		If cboDrop(2).Text <> vbNullString And cboCboBox(0).Text <> vbNullString And cboCboBox(1).Text <> vbNullString And cboCboBox(2).Text <> vbNullString Then
			
			'（在庫共通）年式コンボボックス作成処理を呼び出す
			nRet = ZK_makCboYear(cboCboBox(3), ByVal6(cboDrop(2).Tag(cboDrop(2).SelectedIndex)), ByVal6(cboDrop(0).Tag(cboDrop(0).SelectedIndex)), ByVal6(cboCboBox(0).Text), ByVal6(cboCboBox(1).Text), ByVal6(cboCboBox(2).Text))
		End If
		
		'コンボボックスの文字サイズを調整する
		Call Combo_Size(Me)
		
		'返り値にSUCCESSを設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'加修情報存在確認処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ ：なし
	'返り値  :SUCCESS               存在しない（削除可能）
	'       ：FAILURE               存在する（削除不可）
	'履歴
	'       新規作成    2001/12/17
	'       修正        2002/11/01 橋本 Ver2.01 調整項目No120対応
	'                              加修費の有無を、合計額が０円か否かでチェックするよう修正
	'--------------------------------------
	Public Function chkAddRepExist() As Short
		
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'SQL文の作成
		strSQL = "SELECT IIF(ISNULL(SUM(rpr_amt)),0,SUM(rpr_amt)) as sumrpramt FROM HTB_STCRPRINF WHERE "
		strSQL = strSQL & "sprstc_cd = " & ZZ00_Com.com_convSQL(imtxtText(0).Text) & " AND "
		strSQL &= "del_flg = 0"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		Select Case nRet
			Case 0 '加修情報が存在する場合
				If rs.Fields("sumrpramt").Value <> 0 Then
					nRet = ZZ00_Com.com_showMessage("ZK01E47", Myhwnd, RetErrBtn)
					chkAddRepExist = FAILURE '返り値にFAILUREを設定
				Else
					chkAddRepExist = SUCCESS '返り値にSUCCESSを設定
				End If
			Case 1 '加修情報が存在しない場合
				
			Case Else
				nRet = ZZ00_Com.com_showMessage("ZK01E23", Myhwnd, RetErrBtn, "加修情報存在確認")
				chkAddRepExist = FAILURE '返り値にFAILUREを設定
		End Select
		
		rs.Close()
		rs = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'仕入価格・標準小売価格取得処理
	'   希望車の情報が商品マスタに存在する場合は、商品情報情報マスタの標準小売価格・仕入価格を
	'   商品情報マスタに存在しない場合は、製品商談から取得した情報を返す。
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ         ：rs             商談のデータ
	'返り値         ：GetStdPrc      標準小売価格
	'               ：GetStdWsprc    基本仕切価格
	'処理結果   正常：SUCCESS
	'           異常：FAILURE
	'履歴
	'       新規作成    2002/11/01　橋本 Ver2.01 調整項目No126、127対応
	'--------------------------------------
	Private Function getPrcInf(ByRef BsnRs As ADODB.RecordSet, ByRef GetStdPrc As Decimal, ByRef GetStdWsprc As Decimal) As Short
		
		Dim nRet As Short '処理結果コード
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()

		'商談の希望車に設定された商品区分、メーカー、商品機種、商品タイプ、カラー、年式をキーにSQL文を作成
		strSQL = "SELECT std_prc, std_wsprc FROM MTB_GDSINF WHERE "
		
		If IsNull6(BsnRs.Fields("gds_typecd").Value) = True Then
			strSQL &= "gds_typecd IS NULL AND "
		Else
			strSQL = strSQL & "gds_typecd = " & BsnRs.Fields("gds_typecd").Value & " AND "
		End If
		If IsNull6(BsnRs.Fields("gds_make_cd").Value) = True Then
			strSQL &= "maker_cd IS NULL And "
		Else
			strSQL = strSQL & "maker_cd = " & BsnRs.Fields("gds_make_cd").Value & " AND "
		End If
		If IsNull6(BsnRs.Fields("gds_gds_model").Value) = True Then
			strSQL &= "gds_model IS NULL AND "
		Else
			strSQL = strSQL & "gds_model = " & ZZ00_Com.com_convSQL(BsnRs.Fields("gds_gds_model").Value) & " AND "
		End If
		If IsNull6(BsnRs.Fields("gds_gds_type").Value) = True Then
			strSQL &= "gds_type IS NULL AND "
		Else
			strSQL = strSQL & "gds_type = " & ZZ00_Com.com_convSQL(BsnRs.Fields("gds_gds_type").Value) & " AND "
		End If
		If IsNull6(BsnRs.Fields("gds_gds_clr").Value) = True Then
			strSQL &= "gds_clr IS NULL AND "
		Else
			strSQL = strSQL & "gds_clr = " & ZZ00_Com.com_convSQL(BsnRs.Fields("gds_gds_clr").Value) & " AND "
		End If
		If IsNull6(BsnRs.Fields("gds_gds_year").Value) = True Then
			strSQL &= "gds_year IS NULL"
		Else
			strSQL = strSQL & "gds_year = " & ZZ00_Com.com_convSQL(BsnRs.Fields("gds_gds_year").Value)
		End If
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
		nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		'レコードセット作成処理の返り値を判定
		Select Case nRet
			Case 0
				If IsNull6(rs.Fields("std_prc").Value) = True Then
					GetStdPrc = 0
				Else
					GetStdPrc = rs.Fields("std_prc").Value
				End If
				If IsNull6(rs.Fields("std_wsprc").Value) = True Then
					GetStdWsprc = 0
				Else
					GetStdWsprc = rs.Fields("std_wsprc").Value
				End If
				rs.Close()
				rs = Nothing
			Case 1 '該当レコードなしの場合
				If IsNull6(BsnRs.Fields("gds_mainprc").Value) = True Then
					GetStdPrc = 0
				Else
					GetStdPrc = BsnRs.Fields("gds_mainprc").Value
				End If
				GetStdWsprc = 0
				rs.Close()
				rs = Nothing
			Case Else 'その他のエラーの場合
				rs.Close()
				rs = Nothing
				Return FAILURE
		End Select
		
		'返り値にSUCCESSを設定
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'登録番号チェック
	'   登録番号のレングスチェックおよび
	'   登録番号未登録の場合はマスタに登録する
	'担当者
	'江崎泰光
	'ﾊﾟﾗﾒｰﾀ
	'処理結果   正常：GRETVAL_OK
	'           異常：GRETVAL_NG
	' チェックエラー：GRETVAL_CHKERR
	'     キャンセル：GRETVAL_CANCEL
	'履歴
	'       新規作成    2004/01/09　 江崎 Ver3.00 調整項目No300 対応
	'--------------------------------------
	Private Function chkRgtArea() As Short
		
		Dim nRet As Short '処理結果コード
		
		On Error Resume Next
		Err.Clear()
		
		chkRgtArea = GRETVAL_NG
		
		'登録番号（地区）レングスチェック
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboCboBox(4).Text)) > 16 Then
            Return GRETVAL_CHKERR
        End If

        '登録番号（地区）登録チェック
        nRet = ZZ00_Com.com_setRgtArea(SysDb, cboCboBox(4), Myhwnd)
        If nRet = GRETVAL_NG Then
            Exit Function
        ElseIf nRet = GRETVAL_CANCEL Then
            Return GRETVAL_CANCEL
        End If

        Return GRETVAL_OK
		
	End Function

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub SSResizer1_ResizeComplete() Handles SSResizer1.ResizeComplete
		
		On Error Resume Next
		Err.Clear()
		
		optBuyingDiv(0).Refresh()
		optBuyingDiv(1).Refresh()
		optBuyingDiv(2).Refresh()
		optUsedDiv(0).Refresh()
		optUsedDiv(1).Refresh()
		optShiiresaki(0).Refresh()
		optShiiresaki(1).Refresh()
		
	End Sub
	
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_S /////
	Private Sub imtxtText_Change(ByRef Index As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'************************************************************
		'*      テキスト項目に入力した文字がIME確定後に消えるバグの対応
		'************************************************************
		DoEvents6()
		imtxtText(Index).Refresh()
		
	End Sub
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_E /////
	
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
    Private Sub imtxtCustCd_Change() Handles imtxtCustCd.TextChanged

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        If imtxtCustCd.Text <> "" Then
            optShiiresaki(1).Value = True
            imtxtCust.Text = CStr(GetCstName(ByVal6(imtxtCustCd.Text)))
        Else
            imtxtCust.Text = ""
        End If

    End Sub
	
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
	
	'--------------------------------------------------------------
	'概要
	'　　お客様検索ボタン押下
	'担当者
	'　　江崎泰光
	'履歴
	'　  新規作成：2004/01/15
	'    修正　　：2004/12/28     SAGARA Ver4.0対応(調整項目a1)
	'--------------------------------------------------------------
	Private Sub btnCstSelect_Click() Handles btnCstSelect.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim strRetCstCd As String = "" 'お客様コード
		Dim strRetFnoHd As String = "" 'フレームナンバーヘッド
		Dim strRetFnoNo As String = "" 'フレームナンバーナンバー
		Dim nRet As Short
		Dim ErrMsg As String = ""
		Dim errno As Integer
		Dim Getbtn As Short '押下ボタン
		Dim cnt As Short

		Me.Enabled = False '遷移元となる画面を非活性にする
		
		nRet = KJInf_com.KJ02_FormOpen(ZZ00_Com, SysDb, WorkDb, "ZK01") 'お客様子画面からお客様コード取得
		strRetCstCd = KJInf_com.cst_cd
		strRetFnoHd = KJInf_com.gds_frmhed
		strRetFnoNo = KJInf_com.gds_frmno
		If nRet <> 0 Then
			Call ZZ00_Com.com_showMessage("K000E26", Me.hWnd, Getbtn, "お客様情報選択")
			Me.Enabled = True '遷移元となる画面を活性にする
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'お客様コード取得時
		If strRetCstCd <> "" Then
			imtxtCustCd.Text = strRetCstCd
			imtxtCust.Text = GetCstName(strRetCstCd)
		End If
		
		'画面のフレームナンバーが抑止されていたら以降の処理中止
		If (imtxtText(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle) And (imtxtText(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle) Then
			Me.Enabled = True
			DoEvents6()
			' MODIFIED esaki
			SSAT.SelectedTab = SSAT.TabPages(0)
			Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
			Exit Sub
		End If
		
		'フレームナンバー取得時
		If strRetFnoHd <> "" And strRetFnoNo <> "" Then
			
			'お客様保有車の情報取得
			nRet = GetCarInf(strRetFnoHd, strRetFnoNo, errno, ErrMsg)
			If nRet = GRETVAL_CHKERR Then
				Call ZZ00_Com.com_showMessage(ErrMsg, Me.hWnd, Getbtn)
				Me.Enabled = True '遷移元となる画面を活性にする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			ElseIf nRet <> 0 Then
				Call ZZ00_Com.com_showMessage("K000W01", Me.hWnd, Getbtn, "ZK01", "", CStr(Err.Number), "KJCar_Select")
				Me.Enabled = True '遷移元となる画面を活性にする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub
			End If
			
			'保有車データ表示処理を呼び出す
			nRet = dspCarSelect()
			
			If nRet <> SUCCESS Then
				Me.Enabled = True
				Call ZK_clrCarInf() '車両情報構造体をクリアする
				Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
				Exit Sub '処理を終了する
			End If
			'車両情報TBLの最終更新日時を更新
			g_ZkLstUpd.lstupd_carinf = Format6(g_CarInf.Lastupdate, "YYYY/MM/DD hh:nn:ss")
			
			'車両情報構造体をクリアする
			Call ZK_clrCarInf()
			
			'自動表示のキー項目の設定
			If cboDrop(0).SelectedIndex = -1 Then
				Before_Kubun = vbNullString
			Else
				Before_Kubun = cboDrop(0).Tag(cboDrop(0).SelectedIndex)
			End If
			If cboDrop(2).SelectedIndex = -1 Then
				Before_Maker = vbNullString
			Else
				Before_Maker = cboDrop(2).Tag(cboDrop(2).SelectedIndex)
			End If
			Before_Kishu = cboCboBox(0).Text
			Before_Type = cboCboBox(1).Text
			Before_Color = cboCboBox(2).Text
			Before_Year = cboCboBox(3).Text
			
			'画面表示設定
			optUsedDiv(1).Value = True
            cboCboBox(4).Enabled = True
            ' MODIFIED tada start
            cboCboBox(4).FlatStyle = FlatStyle.Standard
            cboCboBox(4).Enabled = False
            ' MODIFIED tada end
			For cnt = 8 To 9
				imtxtText(cnt).Enabled = True
				imtxtText(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			For cnt = 3 To 6
				imdateDate(cnt).Enabled = True
				imdateDate(cnt).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
			Next
			'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			'標準小売価格(税抜)を未入力可にする
			Label_stdprc.Caption = "標準小売価格(税抜)"
			'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
			optTaxDiv(0).Value = True
			imnumNumber(1).Enabled = True
			imnumNumber(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
		End If
		
		Me.Enabled = True
		DoEvents6()
		' MODIFIED esaki
		SSAT.SelectedTab = SSAT.TabPages(0)

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'********<< 2004/12/24 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
	'--------------------------------------
	'概要
	'初期画面表示（在庫検索から取得した在庫コードの設定）
	'担当者
	'   相良
	'ﾊﾟﾗﾒｰﾀ   ：ArgvSprstcCd    ,I, 仕入在庫情報番号
	'返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
	'履歴
	'       新規作成    2004/12/24
	'--------------------------------------
	Private Function makNewScreen_SPRSTCInf(ByVal ArgvSprstcCd As String) As Short
		
		Dim nRet As Short '処理結果コード
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
		
		On Error Resume Next
		Err.Clear()
		
		'返り値を異常で初期化
		makNewScreen_SPRSTCInf = FAILURE
		
		'パラメータの仕入在庫情報コードをキーに、仕入・在庫情報TBLからフレーム№を検索する。
		'SQL文の作成
		strSQL = "SELECT sprstc_cd,spr_frmhed,spr_frmno FROM TTB_SPRSTCINF WHERE "
		strSQL = strSQL & "sprstc_cd = " & ZZ00_Com.com_convSQL(ArgvSprstcCd) & " AND "
		strSQL &= "del_flg = 0"
		
		'（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)
		
		'レコードセット作成処理の返り値を判定
		If nRet <> SUCCESS Then
			If nRet <> 3 Then
				rs.Close()
				rs = Nothing
			End If
			Exit Function
		End If
		
		'仕入・在庫情報テーブルに該当データが存在する場合、在庫情報を取得する
		If rs.Fields("spr_frmhed").Value <> vbNullString And rs.Fields("spr_frmno").Value <> vbNullString Then
			nRet = makNewScreen_BsnInf_zaiko(ByVal6(rs.Fields("spr_frmhed").Value), ByVal6(rs.Fields("spr_frmno").Value))
            'modified yuktua start
            If nRet <> SUCCESS Then
                Exit Function
            End If
            '保証IDを設定
            nRet = makNewScreen_HsyoId(ByVal6(rs.Fields("spr_frmhed").Value), ByVal6(rs.Fields("spr_frmno").Value))
            If nRet <> SUCCESS Then
                Exit Function
            End If
            'modified yuktua end
            rs.Close()
			rs = Nothing
            '変更前データ取得処理を呼び出す。
			Call setBefDataChg()
		Else
			'仕入れ・在庫テーブルの該当レコードにフレームナンバーが無い場合
			rs.Close()
			rs = Nothing
			Exit Function
		End If
		
		'返り値に正常を設定
		Return SUCCESS
		
	End Function

	'********<< 2004/12/24 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
	Private Sub imnumNumber_000_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumNumber_000.LostFocus
		If imnumNumber_000.Text = "" Then
			imnumNumber_000.Value = Nothing
		End If
	End Sub

	Private Sub imnumNumber_001_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imnumNumber_001.LostFocus
		If imnumNumber_001.Text = "" Then
			imnumNumber_001.Value = Nothing
		End If
	End Sub

    '--------------------------------------
    '概要
    '初期画面表示（保証IDの設定）
    '担当者
    '原田泰造
    'ﾊﾟﾗﾒｰﾀ   ：ArgvFrmHed      ,I, フレームナンバーＨＥＡＤ
    '         ：ArgvFrmNo    　 ,I, フレームナンバー
    '返り値   ：処理結果         ,O, 正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2011/04/23
    '--------------------------------------
    Private Function makNewScreen_HsyoId(ByRef ArgvFrmHed As String, ByRef ArgvFrmNo As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim cnt As Short 'カウンタ
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用

        On Error Resume Next
        Err.Clear()

        '返り値を異常で初期化
        makNewScreen_HsyoId = FAILURE

        '画面上の保証IDをクリア
        imtxtTextGds_asrid.Text = ""

        'パラメータのフレームナンバーをキーに、車両情報TBLから車両情報を検索する。
        'SQL文の作成
        strSQL = "SELECT gds_asrid "
        strSQL &= "FROM TTB_WRRID "
        strSQL = strSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(ArgvFrmHed) & " AND "
        strSQL = strSQL & "gds_frmno = " & ZZ00_Com.com_convSQL(ArgvFrmNo) & " AND "
        strSQL &= "del_flg = 0"

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        If nRet <> SUCCESS Then
            If nRet <> 3 Then
                rs.Close()
                rs = Nothing
            End If
            If nRet = 1 Then
                Return SUCCESS
            End If
            Exit Function
        End If

        '保証ID
        If IsNull6(rs.Fields("gds_asrid").Value) = False Then
            imtxtTextGds_asrid.Text = rs.Fields("gds_asrid").Value
        End If

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '保証IDTBL削除フラグ更新処理
    '担当者
    '原田泰造
    'ﾊﾟﾗﾒｰﾀ   ：SysDate     ,I, 最終更新日時更新用システム日時
    '返り値   ：処理結果    正常：SUCCESS、異常：FAILURE
    '履歴
    '       新規作成    2001/10/22
    '--------------------------------------
    Private Function updHsyoDelFlg(ByRef SysDate As String) As Short

        Dim nRet As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim cnt As Short 'カウンタ
        Dim strSQL As String = "" 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim rsOwn As ADODB.Recordset '（共通）レコードセット作成処理で使用

        Dim NewStcCd As String = "" '仕入在庫情報番号
        Dim frmhed As String = "" 'フレームナンバーHEAD
        Dim frmno As String = "" 'フレームナンバー
        Dim GetCstCd As String = "" 'お客様コード

        On Error Resume Next
        Err.Clear()

        '返り値をFAILUREで初期化
        updHsyoDelFlg = FAILURE

        'SQL文作成用に、画面入力項目を変数に格納する
        frmhed = ZZ00_Com.com_convSQL(imtxtText(4).Text)
        frmno = ZZ00_Com.com_convSQL(imtxtText(5).Text)

        'SQL文の作成
        strSQL = "SELECT COUNT(*) FROM TTB_WRRID WHERE "
        strSQL = strSQL & "gds_frmhed = " & frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & frmno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        If nRet <> SUCCESS Then
            If nRet <> 3 Then
                rs.Close()
                rs = Nothing
            End If
            Exit Function
        End If

        '保証IDTBLよりレコード取得時、保証IDTBL削除フラグ更新処理
        'SQL文の作成
        strSQL = "UPDATE TTB_WRRID SET "
        strSQL = strSQL & "del_flg = -1 "
        strSQL = strSQL & "WHERE gds_frmhed = " & frmhed & " AND "
        strSQL = strSQL & "gds_frmno = " & frmno

        '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        nRet = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        '返り値にSUCCESSをセット
        Return SUCCESS

    End Function

End Class
