' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmUK20

	'---------------------------------------------------------------------------------------------------
	'概要
	'   UK20 下取車入荷画面
	'   売掛管理各業務を開始する。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	'-----規定値設定-----
	
	'-----変数定義------
	Private IntBtn As Short 'メッセージボックスで押下されたボタン
	Private Myhwnd As Integer 'ウインドウハンドル
	Private gCsmTax As Short '消費税率
	Private gCstCd As String = "" 'お客様コード
	Private gInitialData As String = "" '画面初期表示データ
	Private GotBuyPrice As String = "" '仕入価格フォーカス取得時のText格納用
	Private GotPrcMod As String = "" '仕入価格フォーカス取得時のText格納用
	'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
	Private GotCombo(5) As String 'xComboフォーカス取得時のText格納用
	Private GotDrop(6) As String 'xDropフォーカス取得時のText格納用
	'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
	Private SiireDate As String = "" '仕入年月日の活性状態を取得
	Private NyuukoDate As String = "" '入庫年月日の活性状態を取得
	Private Before_Kubun As String = "" '商品情報自動表示用退避データ格納領域（商品区分）
	Private Before_Maker As String = "" '商品情報自動表示用退避データ格納領域（メーカー）
	Private Before_Kishu As String = "" '商品情報自動表示用退避データ格納領域（機種）
	Private Before_Type As String = "" '商品情報自動表示用退避データ格納領域（タイプ）
	Private Before_Color As String = "" '商品情報自動表示用退避データ格納領域（カラー）
	Private Before_Year As String = "" '商品情報自動表示用退避データ格納領域（年式）
	
	Private m_StrCtgcd() As String '自店カテゴリコード格納配列
	Private m_ClgCtgcd() As String 'カタログカテゴリコード格納配列
	
	Private m_StoreInf As TYP_STOREINF '店舗情報

    ' $TODO: MODIFIED NINOMIYA
    Private drpData As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private cboData As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
    Private imNumData As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Private imdatData As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)

	'<コンボの削除データ有無>
	Friend Enum enumCboDelData
		enumCboDelData_ARI = 0 '削除データ有り
		enumCboDelData_NASI = 1 '削除データ無し
	End Enum

	'<ボタン制御識別>
	Friend Enum ButtonMode
		MODE_ALL_ACTIVE 'フォーム/コントロールの全活性
		MODE_ONLY_CLOSE '「閉じる」ボタン以外は非活性
		MODE_FORM_NOACT 'フォーム自体の非活性
	End Enum

	Private imtxtdata As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'---------------------------------------------------------------------------------------------------
	'概要
	'   機種/タイプ/カラー/年式/社内機種/社内タイプ/ＨＥＳ名の取得
	'   絞込み検索を行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cboData_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim nRet As Short '処理結果コード
		Dim FrmNoHed As String = "" 'ﾌﾚｰﾑﾅﾝﾊﾞｰ絞込み処理用

		'画面が制御されている場合は、絞り込み処理を行わない
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		'xComboオブジェクトの設定
		Select Case Index
			Case 0 '機種コンボボックスクリック時
				'タイプコンボボックス作成処理を呼び出す
                nRet = UK_makCboType(cboData(1), ByVal6(drpData(2).Tag(drpData(2).SelectedIndex)), ByVal6(drpData(0).Tag(drpData(0).SelectedIndex)), ByVal6(cboData(0).Text))
				
				'コンボボックスの文字サイズを調整する
				Call Combo_Size(Me)
				
			Case 1 'タイプコンボボックスクリック時
				'カラーコンボボックス作成処理を呼び出す
                nRet = UK_makCboClr(cboData(2), ByVal6(drpData(2).Tag(drpData(2).SelectedIndex)), ByVal6(drpData(0).Tag(drpData(0).SelectedIndex)), ByVal6(cboData(0).Text), ByVal6(cboData(1).Text))
				
				'コンボボックスの文字サイズを調整する
				Call Combo_Size(Me)
				
			Case 2 'カラーコンボボックスクリック時
				'年式コンボボックス作成処理を呼び出す
                nRet = UK_makCboYear(cboData(3), ByVal6(drpData(2).Tag(drpData(2).SelectedIndex)), ByVal6(drpData(0).Tag(drpData(0).SelectedIndex)), ByVal6(cboData(0).Text), ByVal6(cboData(1).Text), ByVal6(cboData(2).Text))
				
				'コンボボックスの文字サイズを調整する
				Call Combo_Size(Me)

			Case 3 '年式コンボボックスクリック時
				'入力内容が変更されていない場合は処理を終了する
				If cboData(Index).Text = GotCombo(Index + 1) Then
					Exit Sub
				End If
				
		End Select
		
		'***エラーが発生した場合でも、処理を続行する。
		
	End Sub

	Private Sub cboData_LostFocus(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		Dim nRet As Short
		
		Select Case Index
			Case 0, 1, 2, 3
			Case Else
				Exit Sub
		End Select
		
        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
		'If (Me.ActiveControl IsNot drpData(0)) And (Me.ActiveControl IsNot drpData(2)) And (Me.ActiveControl IsNot cboData(0)) And (Me.ActiveControl IsNot cboData(1)) And (Me.ActiveControl IsNot cboData(2)) And (Me.ActiveControl IsNot cboData(3)) Then
			nRet = getHmInf()
		'End If
		'modified yukuta end
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   閉じるボタンクリック処理
	'   画面の更新内容を確認し、遷移許可の確認メッセージを出力する。
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdBackMenu_Click() Handles cmdBackMenu.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim FinalData As String = "" '画面最終データ
		
		'-----未登録チェック確認条件チェック-----
		'登録終了時、またはシステムエラー時は未登録チェックをしない
		'登録ボタン非活性時は、登録終了後またはシステムエラー時である
		If cmdReg.Enabled = True Then
			
			'-----画面内容の更新を確認する-----
			'画面内容の取得
			FinalData = Get_FormData()
			
			'画面内容の比較
			'初期状態または登録後の状態と、現在の状態の比較
			If FinalData <> gInitialData Then
				
				'確認メッセージ
				Call ZZ00_Com.com_showMessage("K000Q25", Myhwnd, IntBtn, "入金処理")
				
				If IntBtn = MsgBoxResult.Cancel Then
					Exit Sub
				End If
			End If
			
		End If
		'-----画面の終了-----
		Unload6(Me)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   現有車選択ボタンクリック処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/18   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdCstCar_Click() Handles cmdCstCar.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim chkflg As Short 'データ有無フラグ
		Dim FrnNoH As String = "" 'フレームナンバーHEAD
		Dim FrnNo As String = "" 'フレームナンバー
		Dim Ret As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim wkRec As New ADODB.RecordSet 'レコードセット
		Dim ClassObj As Object = Nothing 'クラスオブジェクト
        ' MODIFIED yamano 
        Dim asm As System.Reflection.Assembly

		'-----呼出元画面の非活性-----
		Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)
		
		'-----現有車の存在チェック-----
		Ret = Chk_CstCar()
		If Ret <> SUCCESS Then
			Exit Sub
		End If
		
		'-----共通関数クラスオブジェクトの生成-----
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        ClassObj = asm.CreateInstance("hitossub.Sh07001")
        'ClassObj = CreateObject6("hitossub.sh07001")
        ' MODIFIED yamano END

		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			'/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_S /////
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "cmdCstCar_Click", CStr(Err.Number), "下取車選択画面表示エラー")
			'/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_E /////
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			ClassObj = Nothing
            asm = Nothing
            Exit Sub
		End If
		
		'-----現有車選択画面呼出-----
		Ret = ClassObj.SH07_FormOpen(ZZ00_Com, SysDb, WorkDb, "UK20", gCstCd) '現有車選択画面呼出
		FrnNoH = ClassObj.o_gds_frmhed 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEADの取得
		FrnNo = ClassObj.o_gds_frmno 'ﾌﾚｰﾑﾅﾝﾊﾞｰの取得
		
		ClassObj = Nothing
        asm = Nothing

		'エラーチェック
		If Ret <> SUCCESS Then
			Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
			Exit Sub
		End If
		
		'-----現有車情報の取得処理-----
		If FrnNoH <> "" Then
			Ret = Get_CstCarData(FrnNoH, FrnNo)
			If Ret <> SUCCESS Then
				Exit Sub
			End If
			
			'////2002/1/9 追加-S　/////
			'表示データの取得
            Before_Kubun = drpData(0).Tag(drpData(0).SelectedIndex)
            Before_Maker = drpData(2).Tag(drpData(2).SelectedIndex)
			Before_Kishu = cboData(0).Text
			Before_Type = cboData(1).Text
			Before_Color = cboData(2).Text
			Before_Year = cboData(3).Text
			'////2002/1/9 追加-E　/////
			
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
			
		End If
		
		'-----呼出元画面の活性化-----
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		
		'----フォーカス位置の取得----
		optSiire(2).SetFocus()
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   商品選択ボタンクリック処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/18   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdGodSel_Click() Handles cmdGodSel.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short 'リターンコード
		
		Dim oSyohin_Cd As String = "" '商品コード

        ' MODIFIED yamano CreateObject -> assembly.load
        Dim asm As System.Reflection.Assembly
        asm = System.Reflection.Assembly.LoadFrom("hitossub.dll")
        Dim ClassObj As Object = asm.CreateInstance("hitossub.Sh05001")
        'Dim ClassObj As Object = CreateObject6("hitossub.sh05001") 'クラスオブジェクト
        ' MODIFIED yamano END

		'-----呼出元画面の非活性-----
		Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)
		
		'-----共通関数クラスオブジェクトの生成-----
		
		'エラーチェック(エラーの場合は、処理を終了する。)
		If Err.Number <> 0 Then
			Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "cmdGodSel_Click", CStr(Err.Number), "商品選択画面表示エラー")
			Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			ClassObj = Nothing
			Exit Sub
		End If
		
		'-----商品選択画面の呼出-----
		Ret = ClassObj.SH05_FormOpen(ZZ00_Com, SysDb, WorkDb, "UK20", "", "", "", "", "") '商品選択画面呼出
		oSyohin_Cd = ClassObj.o_Syohin_cd '商品コードの取得
		
		'オブジェクトの解放
		ClassObj = Nothing
		
		'エラーチェック
		If Ret <> SUCCESS Then
			Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
			Exit Sub
		End If
		
		'-----商品情報の取得処理-----
		If oSyohin_Cd <> "" Then
			Ret = Get_GoodsData(oSyohin_Cd)
			If Ret <> SUCCESS Then
				Exit Sub
			End If
			
			'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
			'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		End If
		
		'-----呼出元画面の活性化-----
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   ハードコピーアイコンクリック処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/18   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim Ret As Short = ZZ00_Com.com_prtScreenImage
		
		'-----共通ハードコピー関数呼出-----

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   下取車情報登録ボタン処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/17   新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub cmdReg_Click() Handles cmdReg.Click
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim ClassObj As Object = Nothing '登録用DLLオブジェクト
        Dim prRegData As hitosbuy.strZKREGDATA '登録データ取得構造体
        Dim prLastDate As hitosbuy.strZKUPDATEDAT '最終更新年月日
        Dim ErrInf As String = "" 'エラー情報
        Dim StcCD As String = "" '仕入管理番号
        Dim Ret As Short 'リターンコード
        Dim KanriDay As Date '管理年月
        Dim wkKanriDay As String = "" '作業用管理年月
        ' MODIFIED yamano Dll Load
        Dim asm As System.Reflection.Assembly

        '商品マスタ情報取得処理を呼び出す
        If (Me.ActiveControl Is drpData(0)) Or (Me.ActiveControl Is drpData(2)) Or (Me.ActiveControl Is cboData(0)) Or (Me.ActiveControl Is cboData(1)) Or (Me.ActiveControl Is cboData(2)) Or (Me.ActiveControl Is cboData(3)) Then
            Ret = getHmInf()
            If Ret <> SUCCESS Then
                Exit Sub
            End If
        End If

        '-----仕入年月日の活性状態を取得する
        If imdatData(0).Enabled = True Then
            SiireDate = "ON"
        Else
            SiireDate = "OFF"
        End If

        '-----入庫年月日の活性状態を取得する
        If imdatData(1).Enabled = True Then
            NyuukoDate = "ON"
        Else
            NyuukoDate = "OFF"
        End If

        '-----金額の再計算処理-----
        '登録ボタン押下時は、金額を自動計算する
        Call autCalc()

        '-----呼出元画面の非活性-----
        Call Set_FormStyle(ButtonMode.MODE_FORM_NOACT)

        '/////追加_S 2001/12/14  故障処理票IT12-034対応

        '新中区分に従い、入力不可項目をあらかじめクリアする
        If optNewOld(0).Value = True Then
            '新車の場合
            imNumData(1).Text = vbNullString '走行距離
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            cboData(4).SelectedIndex = -1 '登録番号（地区）
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtdata(8).Text = vbNullString '登録番号（かな）
            imtxtdata(9).Text = vbNullString '登録番号（番号）
            imdatData(3).Text = "____/__/__" '初年度登録年月日
            imdatData(4).Text = "____/__/__" '登録年月日
            imdatData(5).Text = "____/__/__" '車検期限
            imdatData(6).Text = "____/__/__" '自賠責期限
        Else
            '中古車の場合
            imdatData(2).Text = "____/__/__" '完検証有効期限
        End If

        '/////追加_E 2001/12/14  故障処理票IT12-034対応

        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
        '仕入先区分に従い、入力不可項目をあらかじめクリアする
        If optShiiresaki(0).Value = True Then
            imtxtCust.Text = vbNullString 'お客様名
            imtxtCustCd.Text = vbNullString 'お客様コード
        Else
            drpData(1).SelectedIndex = -1 '仕入先名
            drpData(1).Text = ""
        End If
        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////

        '/////追加 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        Ret = chkRgtArea()
        If Ret = GRETVAL_CHKERR Then
            'エラーメッセージ出力処理を呼び出す
            Call Out_ErrMsg("46", "")
            '下取車入荷画面抑止を解除する
            Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
            ' MODIFIED esaki
            SSAT.SelectedTab = SSAT.TabPages(1)
            cboData(4).Focus()
            Exit Sub '処理を終了する
        ElseIf Ret = GRETVAL_NG Then
            '下取車入荷画面抑止を解除する
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Sub '処理を終了する
        ElseIf Ret = GRETVAL_CANCEL Then
            '下取車入荷画面抑止を解除する
            Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
            '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            SSAT.SelectedTab = SSAT.TabPages(1)
            cboData(4).Focus()
            '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Exit Sub '処理を終了する
        End If
        '/////追加 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

        '-----各項目データの取得(引渡情報の作成)-----
        Ret = Get_RegData(prRegData)
        If Ret <> SUCCESS Then
            Exit Sub
        End If

        '-----管理年月の作成-----
        wkKanriDay = Format6(m_StoreInf.prCtldate, "0000/00")
        wkKanriDay = wkKanriDay & "/01"
        KanriDay = CDate6(wkKanriDay)

        '-----共通関数クラスオブジェクトの生成-----
        ' MODIFIED yamano CreateObject -> assembly.load
        asm = System.Reflection.Assembly.LoadFrom("hitosbuy.dll")
        ClassObj = asm.CreateInstance("hitosbuy.clsZK01")
        'ClassObj = CreateObject6("hitosbuy.clsZK01")
        ' MODIFIED yamano END

        'エラーチェック(エラーの場合は、処理を終了する。)
        If Err.Number <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "cmdReg_Click", CStr(Err.Number), "下取車入荷オブジェクト生成エラー")
            ClassObj = Nothing
            asm = Nothing
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Sub
        End If

        '-----共通関数登録処理呼出-----
        Ret = ClassObj.ZK01_Start(prRegData, prLastDate, SysDb, ZZ00_Com, KanriDay)
        prLastDate.lstupd_carinf = ClassObj.CarInfUpdDate '車両情報ＴＢＬ更新日時
        prLastDate.lstupd_stockinf = ClassObj.StcInfUpdDate '在庫・仕入ＴＢＬ更新日時
        ErrInf = ClassObj.ErrInf 'エラー情報
        StcCD = ClassObj.SprStcCd '仕入在庫番号

        'オブジェクトの解放
        ClassObj = Nothing
        asm = Nothing

        'キャンセルボタン選択時の処理終了
        If Ret = 99 Then
            Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
            Exit Sub
        End If

        'メッセージ出力処理
        Call Out_ErrMsg(Ret, ErrInf)

        'エラーチェック／スクロールバーの位置を元の位置に表示
        If Ret <> 0 Then
            Exit Sub
        End If

        '-----仕入在庫番号の表示-----
        imtxtdata(0).Text = StcCD

        '-----正常終了時の画面制御処理-----
        'スクロールバーの位置をトップにする
        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        ' MODIFIED esaki
        SSAT.SelectedTab = SSAT.TabPages(0)
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        'フォームを非活性にする
        Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   コンボボックス絞込み処理
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub drpData_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        Dim Ret As Short 'リターンコード

        Select Case Index
            Case 0
                '商品区分、もしくはメーカーが未選択の場合絞込みは行わない
                If ((drpData(0).SelectedIndex >= 0) And (Len6(drpData(0).Text)) > 0) And ((drpData(2).SelectedIndex >= 0) And (Len6(drpData(2).Text)) > 0) Then

                    'xComboオブジェクトの設定
                    '機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
                    Ret = UK_makCboModel(cboData(0), ByVal6(drpData(2).Tag(drpData(2).SelectedIndex)), ByVal6(drpData(0).Tag(drpData(0).SelectedIndex)))
                End If

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)

            Case 2
                'xComboオブジェクトの設定
                '機種コンボボックス作成処理を呼び出し、コンボボックスにデータを設定する
                Ret = UK_makCboModel(cboData(0), ByVal6(drpData(2).Tag(drpData(2).SelectedIndex)), ByVal6(drpData(0).Tag(drpData(0).SelectedIndex)))

                'コンボボックスの文字サイズを調整する
                Call Combo_Size(Me)
        End Select

        '***エラーが発生した場合でも、処理を続行する。

    End Sub

    Private Sub drpData_LostFocus(ByRef Index As Short)

        Err.Clear()
        On Error Resume Next

        Dim nRet As Short

        If Index <> 0 And Index <> 2 Then
            Exit Sub
        End If

        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)
        'If (Me.ActiveControl IsNot drpData(0)) And (Me.ActiveControl IsNot drpData(2)) And (Me.ActiveControl IsNot cboData(0)) And (Me.ActiveControl IsNot cboData(1)) And (Me.ActiveControl IsNot cboData(2)) And (Me.ActiveControl IsNot cboData(3)) Then

        nRet = getHmInf()

        'End If
        'modified yukuta end

    End Sub

    Private Sub frmUK20_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   フォームロード処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub Form_Load() Handles MyBase.Load

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        'Me.drpData = New CodeArchitects.VB6Library.VB6ControlArray(Of xDrop_WPOCX.VB6xDrop)(drpData_005, drpData_002, drpData_003, drpData_004, drpData_000, drpData_001)
        Me.drpData.Add(drpData_000)
        Me.drpData.Add(drpData_001)
        Me.drpData.Add(drpData_002)
        Me.drpData.Add(drpData_003)
        Me.drpData.Add(drpData_004)
        Me.drpData.Add(drpData_005)
        'Me.cboData = New CodeArchitects.VB6Library.VB6ControlArray(Of xCombo_WPOCX.VB6xCombo)(cboData_004, cboData_001, cboData_003, cboData_002, cboData_000)
        Me.cboData.Add(cboData_000)
        Me.cboData.Add(cboData_001)
        Me.cboData.Add(cboData_002)
        Me.cboData.Add(cboData_003)
        Me.cboData.Add(cboData_004)
        'キー入力イベント登録(drpData)
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(drpData, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.drpData_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(drpData, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.drpData_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(drpData, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.drpData_LostFocus))
        'キー入力イベント登録(cboData)
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cboData, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboData_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(cboData, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboData_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(cboData, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboData_LostFocus))
        'Me.imtxtData = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcTextBox)(imtxtData_009, imtxtData_008, imtxtData_005, imtxtData_004, imtxtData_006, imtxtData_007, imtxtData_001, imtxtData_002, imtxtData_003, imtxtData_000)
        imtxtdata.Add(imtxtData_000)
        imtxtdata.Add(imtxtData_001)
        imtxtdata.Add(imtxtData_002)
        imtxtdata.Add(imtxtData_003)
        imtxtdata.Add(imtxtData_004)
        imtxtdata.Add(imtxtData_005)
        imtxtdata.Add(imtxtData_006)
        imtxtdata.Add(imtxtData_007)
        imtxtdata.Add(imtxtData_008)
        imtxtdata.Add(imtxtData_009)
        'キー入力イベント登録(imtxtdata)
        ZZ00_Com.hitoscom_GcTextBoxList_Change_register(imtxtdata, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imtxtData_Change))
        'Me.imnumData = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcNumber)(imnumData_002, imnumData_005, imnumData_008, imnumData_003, imnumData_004, imnumData_006, imnumData_007, imnumData_000, imnumData_001)
        Dim arrayN As GrapeCity.Win.Editors.GcNumber() = { _
            imnumData_000, imnumData_001, imnumData_002, imnumData_003, imnumData_004, _
            imnumData_005, imnumData_006, imnumData_007, imnumData_008}
        For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN
            imNumData.Add(cb)
        Next
        'キー入力イベント登録(imNumData)
        ZZ00_Com.hitoscom_GcNumberList_KeyPress_register(imNumData, New hitoscom.Common.hitoscom_GcNumberList_KeyPress_vb6(AddressOf Me.imnumData_KeyPress))
        ZZ00_Com.hitoscom_GcNumberList_Change_register(imNumData, New hitoscom.Common.hitoscom_GcNumberList_Change_vb6(AddressOf Me.imnumData_Change))
        ZZ00_Com.hitoscom_GcNumberList_Gotfocus_register(imNumData, New hitoscom.Common.hitoscom_GcNumberList_Gotfocus_vb6(AddressOf Me.imnumData_GotFocus))
        ZZ00_Com.hitoscom_GcNumberList_Lostfocus_register(imNumData, New hitoscom.Common.hitoscom_GcNumberList_Lostfocus_vb6(AddressOf Me.imnumData_LostFocus))
        ' コントロール追加: Me.imdatData = New CodeArchitects.VB6Library.VB6ControlArray(Of GrapeCity.Win.Editors.GcDate)(imdatData_004, imdatData_003, imdatData_005, imdatData_001, imdatData_006, imdatData_002, imdatData_000)
        Dim arrayDa As GrapeCity.Win.Editors.GcDate() = { _
            imdatData_000, imdatData_001, imdatData_002, imdatData_003, imdatData_004, imdatData_005, imdatData_006}
        For Each cb As GrapeCity.Win.Editors.GcDate In arrayDa
            imdatData.Add(cb)
        Next
        ' EventDelegateの追加(imdat)
        ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdatData, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imdatData_KeyPress))
        ZZ00_Com.hitoscom_GcDateList_Change_register(imdatData, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imdatData_Change))

        '変数定義
        Dim Ret As Short 'リターンコード

        '-----ウインドウハンドルの取得-----
        Myhwnd = Me.hWnd

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_Com.com_GetWindowState("UK20")
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '-----フォーム画像取得-----
        'タイトルバー
        picHONDA.Picture = ZZ00_Com.com_getPicture(9000)

        'エラーチェック
        If Err.Number <> 0 Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        'ポイント
        imgPoint.Picture = ZZ00_Com.com_getPicture(9004)

        'エラーチェック
        If Err.Number <> 0 Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        'ハードコピーアイコン
        Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。")

        'ボタンの表示
        '商品選択
        Call ZZ00_Com.com_initSSCommand(cmdGodSel, 3006, "商品を選択します。")
        '下取車選択
        Call ZZ00_Com.com_initSSCommand(cmdCstCar, 3030, "下取車を選択します。")
        '下取車情報登録
        Call ZZ00_Com.com_initSSCommand(cmdReg, 708, "下取車を登録します。")
        '閉じる
        Call ZZ00_Com.com_initSSCommand(cmdBackMenu, 7, "この画面を閉じます。")

        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////

        'エラーチェック
        If Err.Number <> 0 Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        '-----初期値の設定（IT対処：コンボボックス設定前にスクロール領域を先頭に戻す）-----
        Ret = Set_Initialize()

        If Ret <> SUCCESS Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        '-----コンボボックスの設定
        Ret = Set_ComboBox()

        If Ret <> SUCCESS Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        '-----店舗情報の取得
        Ret = Get_StoreInf(m_StoreInf)

        If Ret <> SUCCESS Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        '-----初期状態のデータ取得-----
        gInitialData = Get_FormData()

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            Call SetENDPrm("UK20")
            Unload6(Me)
            Exit Sub
        End If

        '/////修正 2004/01/14 江崎 Ver3.00 対応_S /////
        Call Combo_Size(Me)
        '/////修正 2004/01/14 江崎 Ver3.00 対応_E /////

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   画面の活性・非活性の制御を行なう
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   intID　　   , I ,    非活性・活性の種類
    '                           MODE_ALL_ACTIVE：フォームの活性化／全ボタンの活性化
    '                           MODE_ONLY_CLOSE：フォームの活性化／「メニューへ戻る」のみ活性化
    '                           MODE_FORM_NOACT：フォームの非活性化
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub Set_FormStyle(ByRef intID As frmUK20.ButtonMode)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        Dim i As Short 'カウンタ変数

        '-----非活性の種類を選択して、画面の制御を行なう-----
        Select Case intID
            Case ButtonMode.MODE_ALL_ACTIVE 'フォームの活性化／全ボタンの活性化
                Me.Enabled = True
                cmdGodSel.Enabled = True '商品選択
                cmdCstCar.Enabled = True '現有車選択
                cmdReg.Enabled = True '下取車情報登録
                cmdBackMenu.Enabled = True '閉じる
            Case ButtonMode.MODE_ONLY_CLOSE 'フォームの活性化／「閉じる」のみ活性化
                Me.Enabled = True
                cmdGodSel.Enabled = False '商品選択
                cmdCstCar.Enabled = False '現有車選択
                cmdReg.Enabled = False '下取車情報登録
                cmdBackMenu.Enabled = True '閉じる
            Case ButtonMode.MODE_FORM_NOACT 'フォームの非活性化
                Me.Enabled = False
                cmdGodSel.Enabled = False '商品選択
                cmdCstCar.Enabled = False '現有車選択
                cmdReg.Enabled = False '下取車情報登録
                cmdBackMenu.Enabled = False '閉じる
        End Select

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   初期値設定を行なう
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function Set_Initialize() As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        Dim strStoreINF As TYP_STOREINF '店舗情報構造体
        Dim wkPrc As String = "" '引継情報の仕入価格
        Dim wkRec As ADODB.Recordset 'レコードセット
        Dim strSQL As String = "" 'ＳＱＬ文
        Dim wkFormId As String = "" 'フォームＩＤ
        Dim Ret As Short 'リターンコード
        Dim i As Short 'カウンタ変数

        '-----初期化-----
        Set_Initialize = FAILURE

        '-----引継ぎ情報よりデータを取得する-----
        Call GetPrm(wkFormId, gCstCd, , , wkPrc)
        If gCstCd = "" Then
            Exit Function
        End If

        '-----お客様の存在チェック-----
        'お客様が削除されていないかをチェックする。
        '削除されている場合は、メッセージを表示し画面を表示する。
        'ボタンは、「閉じる」以外はすべて非活性にする。

        'ＳＱＬの作成
        strSQL = "SELECT "
        strSQL &= "cst_cd "
        strSQL &= "FROM TTB_CSTSTD "
        strSQL = strSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(gCstCd) & " "
        strSQL &= "AND del_Flg = 0 "

        'ＳＱＬ文の発行
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", wkRec)

        'レコードセットの解放
        wkRec.Close()
        wkRec = Nothing

        'エラーチェック処理
        If Ret <> 0 Then
            Exit Function
        End If

        '-----仕入区分-----(下取を選択)
        optSiire(2).Value = True

        '-----新中区分-----(中古車を選択)
        optNewOld(1).Value = True

        '----仕入価格-----（税込を選択)
        optZei(0).Value = True

        '----完検証有効期限（非活性状態）
        imdatData(2).Enabled = False
        imdatData(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle

        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_S /////
        optShiiresaki(1).Value = True '仕入先区分は「お客様」を選択
        imtxtCustCd.Text = gCstCd 'お客様コードセット
        '/////追加 2004/01/14 江崎 Ver3.00 調整項目No109 対応_E /////

        '-----店舗情報より消費税率を取得する-----
        Ret = Get_StoreInf(strStoreINF)

        'ＤＢエラーチェック
        If Ret <> SUCCESS Then
            Exit Function
        End If

        '取得したデータに消費税率が設定されていない場合
        If strStoreINF.prCsmTax = "" Then
            Exit Function
        End If

        '取得したデータを保持する
        gCsmTax = strStoreINF.prCsmTax

        '-----金額欄の初期表示-----
        '金額の初期表示を行なう
        For i = 2 To 8
            imNumData(i).Value = 0
        Next

        '-----仕入価格の存在チェック-----
        '仕入価格が引継情報として存在する場合は、
        '仕入価格を表示し、金額の自動計算処理を行なう。

        If CInt(wkPrc) > 0 Then
            imNumData(2).Value = CInt(wkPrc)
            Call imnumData_LostFocus(2) '金額自動算出処理呼出
        End If

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '-----タブの初期設定-----
        ' MODIFIED esaki
        SSAT.SelectedTab = SSAT.TabPages(0)
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            Exit Function
        End If

        '-----処理終了-----
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   コンボボックスの設定を行なう
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function Set_ComboBox() As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        Dim strStoreINF As TYP_STOREINF '店舗情報構造体
        Dim wkPrc As String = "" '引継情報の仕入価格
        Dim wkRec As ADODB.Recordset 'レコードセット
        Dim strSQL As String = "" 'ＳＱＬ文
        Dim i As Short 'カウンタ変数
        Dim Ret As Short

        '-----初期化-----
        Set_ComboBox = FAILURE

        '-----xComboオブジェクトの設定（クリア）-----
        '初期はリストの設定なし。オペレーション時に絞込みでデータをセットする。
        For i = 0 To cboData.Count - 1
            cboData(i).Items.Clear()
        Next

        '-----xDropオブジェクトの設定-----
        'コンボボックス作成処理を呼び出し、全て削除データなしでデータを設定する。
        For i = 0 To drpData.Count - 1
            drpData(i).Items.Clear()
            Select Case i
                Case 0 '商品区分
                    Ret = UK_makCboGdsType(drpData(i), enumCboDelData.enumCboDelData_NASI)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                Case 1 '仕入先
                    Ret = UK_makCboSpr(drpData(i), enumCboDelData.enumCboDelData_NASI)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                Case 2 'メーカー
                    Ret = UK_makCboMaker(drpData(i), enumCboDelData.enumCboDelData_NASI)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                Case 3 '自店カテゴリ
                    Ret = UK_makCboShopCtg(drpData(i), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                Case 4 'カタログカテゴリ
                    Ret = UK_makCboCatCtg(drpData(i), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                Case 5 '置場所
                    Ret = UK_makCboWh(drpData(i), enumCboDelData.enumCboDelData_NASI)
                    If Ret <> SUCCESS Then
                        Exit Function
                    End If
                    '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            End Select
        Next

        '登録地区
        Ret = UK_makCboRgtArea(cboData(4), enumCboDelData.enumCboDelData_NASI)
        If Ret <> SUCCESS Then
            Exit Function
        End If
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            Exit Function
        End If

        '-----処理終了-----
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   置場所コンボボックス作成
    '   置場所コンボボックスを作成する
    '   アイテムに空白を含む
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function UK_makCboWh(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT wh_cd,wh_nm FROM mtb_wh "

        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR wh_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , True)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call UK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   商品区分コンボボックス作成
    '   商品区分コンボボックスを作成する
    '   アイテムに空白を含むかどうかは削除レコードを含むかどうかによる
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function UK_makCboGdsType(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short

        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT gds_grpcd,gds_grpnm FROM mtb_gdstype "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR gds_grpcd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call UK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   仕入先コンボボックス作成
    '   仕入先コンボボックスを作成する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function UK_makCboSpr(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
        flgIncldSpc = True
        '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT buyer_cd,buyer FROM mtb_sprnm "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR buyer_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call UK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   メーカーコンボボックス作成
    '   メーカーコンボボックスを作成する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function UK_makCboMaker(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, Optional ByRef key_cd As Integer = -1) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT maker_cd , maker_name FROM mtb_maker "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> -1 Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR maker_cd = " & key_cd
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = -1 Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, , flgIncldSpc)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> -1 Then
            Call UK_seekCboItem(myXdrop, key_cd)
        End If

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   自店カテゴリコンボボックス作成
    '   自店カテゴリコンボボックスを作成する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function UK_makCboShopCtg(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, ByRef StoreCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値
        Dim flgIncldSpc As Boolean '空白レコードを含むか含まないか

        On Error Resume Next
        Err.Clear()

        '削除レコードを含む場合は空白行も含む
        If flgDelInclude = enumCboDelData.enumCboDelData_ARI Then
            flgIncldSpc = True
        Else
            flgIncldSpc = False
        End If

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '1%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SQLCommand &= " AND del_flg = 0 ) "
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " ) OR ctg_cd = " & ZZ00_Com.com_convSQL(key_cd, False)
        Else
            SQLCommand &= " )"
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, StoreCtgCdArray, flgIncldSpc)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> vbNullString Then
            Call UK_seekCboItem(myXdrop, key_cd, StoreCtgCdArray)
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   カタログカテゴリコンボボックス作成
    '   カタログカテゴリコンボボックスを作成する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '--------------------------------------
    Private Function UK_makCboCatCtg(ByRef myXdrop As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, ByRef CatalogCtgCdArray As Object, Optional ByRef key_cd As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT ctg_cd,ctg_nm FROM mtb_ctg WHERE ( ctg_cd LIKE '0%'"
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " AND del_flg = 0 ) OR ctg_cd = " & ZZ00_Com.com_convSQL(Format6(key_cd, "0000"), False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_cd = vbNullString Then
            SQLCommand &= " AND del_flg = 0 )"
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_ARI And key_cd <> vbNullString Then
            SQLCommand = SQLCommand & " ) OR ctg_cd = " & ZZ00_Com.com_convSQL(Format6(key_cd, "0000"), False)
        Else
            SQLCommand &= " ) "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXdrop, CatalogCtgCdArray, True)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたコードにデフォルトカーソルを当てる
        If key_cd <> vbNullString Then
            Call UK_seekCboItem(myXdrop, key_cd, CatalogCtgCdArray)
        End If

        Return SUCCESS

    End Function

    '--------------------------------------
    '概要
    '   登録地区コンボボックス作成
    '   登録地区コンボボックスを作成する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   myXdrop     , I ,   コンボ設定対象オブジェクト
    '   key_cd      , I ,   コンボボックスに必ず設定するレコード
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/16  新規作成
    '   2004/01/13  修正      江崎 Ver3.00 調整項目No300
    '--------------------------------------
    Private Function UK_makCboRgtArea(ByRef myXcombo As System.Windows.Forms.ComboBox, ByRef flgDelInclude As frmUK20.enumCboDelData, Optional ByRef key_dat As String = vbNullString) As Short
        Dim SQLCommand As String = "" 'SQL文
        Dim iRET As Short 'コンボボックス作成共通関数の戻り値
        Dim i As Short 'カウンタ変数

        On Error Resume Next
        Err.Clear()

        'コンボボックス作成ＳＱＬ
        SQLCommand = "SELECT rgtarea_cd,rgtarea FROM mtb_rgtarea "
        '削除データ、キーデータが含まれるかどうかの判定
        If flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_dat <> vbNullString Then
            SQLCommand = SQLCommand & "WHERE del_flg = 0 OR rgtarea = " & ZZ00_Com.com_convSQL(key_dat, False)
        ElseIf flgDelInclude = enumCboDelData.enumCboDelData_NASI And key_dat = vbNullString Then
            SQLCommand &= "WHERE del_flg = 0 "
        End If

        SQLCommand &= " ORDER BY dsp_num"

        '取得データをコンボに設定
        iRET = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myXcombo, , True)
        If iRET <> SUCCESS Then
            Return FAILURE
        End If

        '与えられたデータにデフォルトカーソルを当てる
        If key_dat <> vbNullString Then
            For i = 0 To myXcombo.Items.Count - 1
                myXcombo.SelectedIndex = i
                If myXcombo.Text = key_dat Then
                    myXcombo.SelectedIndex = i
                    Exit For
                End If
            Next
        End If

        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   画面上のデータを取得する
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   戻り値      , O ,    画面上のデータ取得して格納
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function Get_FormData() As String

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        Dim i As Short 'カウンタ変数
        Dim strFormData As String = "" '画面表示データ

        '-----初期化-----

        '-----テキストボックスのデータ取得-----
        '仕入在庫番号/社内機種/社内タイプ/HES名/ﾌﾚｰﾑﾅﾝﾊﾞｰ/ｴﾝｼﾞﾝﾅﾝﾊﾞｰ/登録番号(かな・番号)
        For i = 0 To imtxtdata.Count - 1    'テキストボックス
            strFormData &= imtxtdata(i).Text
        Next

        '-----数値コントロールのデータ取得-----
        '排気量/走行距離/仕入価格/消費税/仕入価格(税抜)/仕切修正/加修費
        '商品原価/標準小売価格
        For i = 0 To imNumData.Count - 1
            strFormData &= imNumData(i).Text
        Next

        '-----カレンダーコントロールのデータ取得-----
        '仕入年月日/入庫年月日/完検証有効期限/初年度登録年月日/登録年月日/車検期限/自賠責期限
        For i = 0 To imdatData.Count - 1
            strFormData &= imdatData(i).Text
        Next

        '-----ドロップダウンリストのデータ取得-----
        '商品区分/仕入先/メーカー/自店カテゴリ/カタログカテゴリ/置場所
        For i = 0 To drpData.Count - 1
            strFormData &= drpData(i).Text
        Next

        '-----コンボボックスのデータ取得-----
        '機種/タイプ/カラー/年式/登録番号(地区)
        For i = 0 To cboData.Count - 1
            strFormData &= cboData(i).Text
        Next

        '-----オプションボタンのデータ取得-----
        '仕入区分
        For i = optSiire.LBound() To optSiire.UBound()
            strFormData &= optSiire(i).Value
        Next

        '新中区分
        For i = optNewOld.LBound() To optNewOld.UBound()
            strFormData &= optNewOld(i).Value
        Next

        '仕入価格
        For i = optZei.LBound() To optZei.UBound()
            strFormData &= optZei(i).Value
        Next

        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
        '仕入先区分
        For i = optShiiresaki.LBound() To optShiiresaki.UBound()
            strFormData &= optShiiresaki(i).Value
        Next

        'お客様コード
        strFormData &= imtxtCustCd.Text
        '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////

        'modified yukuta
        '保証ＩＤ
        strFormData &= imtxtTextGds_asrid.Text

        '-----戻り値の設定-----
        Return strFormData

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   [×]ボタンクリック処理
    '   画面の更新内容を確認し、遷移許可の確認メッセージを出力する。
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim FinalData As String = "" '画面最終データ

        '-----[×]ボタンがクリックされた場合、処理を実行する-----
        If UnloadMode <> VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            Exit Sub
        End If

        '-----未登録チェック確認条件チェック-----
        '登録終了時、またはシステムエラー時は未登録チェックをしない
        '登録ボタン非活性時は、登録終了後またはシステムエラー時である
        If cmdReg.Enabled = False Then
            Exit Sub
        End If

        '-----画面内容の更新を確認する-----
        '画面内容の取得
        FinalData = Get_FormData()

        '画面内容の比較
        '初期状態または登録後の状態と、現在の表示内容を比較して、
        '状態が異なれば、遷移確認メッセージを表示する。
        If FinalData <> gInitialData Then

            '確認メッセージ
            Call ZZ00_Com.com_showMessage("K000Q25", Myhwnd, IntBtn, "入金処理")

            If IntBtn = MsgBoxResult.Cancel Then
                Cancel = 1 'アンロードキャンセル
                Exit Sub
            End If
        End If

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   フォームアンロード処理
    '   フォームオブジェクトの解放を行なう
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        Dim nRet As Short = ZZ00_Com.com_PutWindowState("UK20", Me.WindowState)

        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

        '-----オブジェクトのの解放-----
        'EXCLUDED: Me = Nothing

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   imDateコントロール編集処理
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたDateコントロールのIndex
    '履歴
    '       新規作成    2001/11/01
    '---------------------------------------------------------------------------------------------------
    Private Sub imdatData_Change(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatData(Index).Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   imDateコントロールキープレス処理
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたDateコントロールのIndex
    '履歴
    '       新規作成    2001/11/01
    '---------------------------------------------------------------------------------------------------
    Private Sub imdatData_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
        On Error Resume Next
        Err.Clear()

        If IsDate6(imdatData(Index).Text) Then
            If KeyAscii <> VBRUN.KeyCodeConstants.vbKeyDelete And KeyAscii <> VBRUN.KeyCodeConstants.vbKeyBack Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   imNumberコントロール編集処理
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたimNumberコントロールのIndex
    '履歴
    '       新規作成    2001/10/20
    '---------------------------------------------------------------------------------------------------
    Private Sub imnumData_Change(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '-----自動算出額クリア処理----
        '仕入価格…クリアされた場合、自動計算される以下の項目もクリアする
        '消費税、仕入価格（税抜）、商品原価
        If Index = 2 And imNumData(2).Value = 0 Then
            imNumData(3).Value = 0
            imNumData(4).Value = 0
            imNumData(7).Value = 0
        End If

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   imNumberコントロールキープレス処理
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたimNumberコントロールのIndex
    '履歴
    '       新規作成    2001/11/01
    '---------------------------------------------------------------------------------------------------
    Private Sub imnumData_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)

        On Error Resume Next
        Err.Clear()

        If VB.Left(imNumData(Index).Text, 1) = "-" And Len6(imNumData(Index).Text) = 2 And (KeyAscii = 8 Or KeyAscii = 46) Then

            imNumData(Index).Clear()

        End If

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   imNumberコントロールフォーカス喪失処理
    '   仕入価格、仕切修正がフォーカスを喪失した場合、仕入価格が未入力でなければ自動計算を実行する
    '担当者
    '   吉川宣彦
    'パラメータ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたimNumberコントロールのIndex
    '履歴
    '       新規作成    2001/10/20
    '---------------------------------------------------------------------------------------------------
    Private Sub imnumData_LostFocus(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '値がNULLの場合は０に置き換える
        Select Case Index
            Case 2
                If imNumData(2).Value = vbNullString Then
                    imNumData(2).Value = 0
                End If
            Case 5
                If imNumData(5).Value = vbNullString Then
                    imNumData(5).Value = 0
                End If
            Case 8
                If imNumData(8).Value = vbNullString Then
                    imNumData(8).Value = 0
                End If
        End Select

        If Index = 2 Or Index = 5 Then
            '入力値に変更がない場合、処理を終了する
            Select Case Index
                Case 2
                    If GotBuyPrice = imNumData(2).Text Then
                        Exit Sub
                    End If
                Case 5
                    If GotPrcMod = imNumData(5).Text Then
                        Exit Sub
                    End If
            End Select

            '自動計算処理を呼び出す
            Call autCalc()
        End If

    End Sub

    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '---------------------------------------------------------------------------------------------------
    '概要
    '   数値コントロールのゴットフォーカス処理
    '       フォーカスが設定された場合、スクロールバーの位置を調整する。
    '       自動金額産算出処理のため、値を保持しておく。
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub imnumData_GotFocus(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '-----自動金額算出処理のための値保持-----
        If Index = 2 Then
            GotBuyPrice = imNumData(2).Text
        ElseIf Index = 5 Then
            GotPrcMod = imNumData(5).Text
        End If

        '-----値が0の場合はNULLに置き換え-----
        Select Case Index
            Case 2
                If imNumData(2).Value = 0 Then
                    imNumData(2).Value = vbNullString
                End If
            Case 5
                If imNumData(5).Value = 0 Then
                    imNumData(5).Value = vbNullString
                End If
            Case 8
                If imNumData(8).Value = 0 Then
                    imNumData(8).Value = vbNullString
                End If
        End Select

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '---------------------------------------------------------------------------------------------------
    '概要
    '   ドロップダウンリストのゴットフォーカス処理
    '       フォーカスが設定された場合、スクロールバーの位置を調整する。
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub drpData_GotFocus(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        If Me.Enabled = False Then
            Exit Sub
        End If

        '-----変更チェックデータの取得-----
        Select Case Index
            Case 0, 2
                GotDrop(Index + 1) = drpData(Index).SelectedIndex
            Case Else
                GotDrop(Index + 1) = drpData(Index).Text
        End Select

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   コンボボックスのゴットフォーカス処理
    '       フォーカスが設定された場合、スクロールバーの位置を調整する。
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Sub cboData_GotFocus(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        If Me.Enabled = False Then
            Exit Sub
        End If

        '-----変更チェックデータの取得-----
        Select Case Index
            Case 0, 1, 2, 3
                GotCombo(Index + 1) = cboData(Index).SelectedIndex
            Case Else
                GotCombo(Index + 1) = cboData(Index).Text
        End Select

        '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '新中区分クリック処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       新規作成    2001/10/19
    '       修正  　　  2004/12/27       SAGARA Ver4.0対応(調整項目a1)
    '---------------------------------------------------------------------------------------------------
    Private Sub optNewOld_Click(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '「新車」が選択されている場合
        If optNewOld(0).Value = True Then
            '登録地区情報を使用不可にする
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            cboData(4).Enabled = False
            cboData(4).FlatStyle = FlatStyle.Flat
            ' TODO: cboData(4).KillClickFocus = True
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
            imtxtdata(8).Enabled = False
            imtxtdata(8).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            imtxtdata(9).Enabled = False
            imtxtdata(9).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '車検期限情報を使用不可にする
            imdatData(5).Enabled = False
            imdatData(5).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '初年度登録年月日情報を使用不可にする
            imdatData(3).Enabled = False
            imdatData(3).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '自賠責期限年月日情報を使用不可にする
            imdatData(6).Enabled = False
            imdatData(6).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '登録年月日情報を使用不可にする
            imdatData(4).Enabled = False
            imdatData(4).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '走行距離情報を使用不可にする
            imNumData(1).Enabled = False
            imNumData(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '標準小売価格(税抜)を入力必須にする
            lblPrice.Caption = "標準小売価格(税抜)*"
            '********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '仕入区分の「下取」を抑止する
            optSiire(2).Enabled = False
            '仕入区分の選択が下取の場合は、「買取」を選択する
            If optSiire(2).Value = True Then
                optSiire(0).Value = True
            End If
            '///// 2001/12/15　追加-S/////
            '税区分のデフォルト値を「税抜」にする
            optZei(1).Value = True
            '完検証有効期限情報を使用可にする
            imdatData(2).Enabled = True
            imdatData(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '///// 2001/12/15　追加-E/////

        Else
            '登録地区情報を使用可にする
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            cboData(4).Enabled = True
            cboData(4).FlatStyle = FlatStyle.Standard
            ' TODO: cboData(4).KillClickFocus = False
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            imtxtdata(8).Enabled = True
            imtxtdata(8).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            imtxtdata(9).Enabled = True
            imtxtdata(9).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '車検期限情報を使用可にする
            imdatData(5).Enabled = True
            imdatData(5).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '初年度登録年月日情報を使用可にする
            imdatData(3).Enabled = True
            imdatData(3).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '自賠責期限年月日情報を使用可にする
            imdatData(6).Enabled = True
            imdatData(6).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '登録年月日情報を使用可にする
            imdatData(4).Enabled = True
            imdatData(4).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '走行距離情報を使用可にする
            imNumData(1).Enabled = True
            imNumData(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            '********<< 2004/12/27 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '標準小売価格(税抜)を未入力可にする
            lblPrice.Caption = "標準小売価格(税抜)"
            '********<< 2004/12/27 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            '仕入区分の「下取」の抑止を解除する
            optSiire(2).Enabled = True
            '///// 2001/12/15　追加-S/////
            '税区分のデフォルト値を「税抜」にする
            optZei(0).Value = True
            '完検証有効期限情報を使用可にする
            imdatData(2).Enabled = False
            imdatData(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            '///// 2001/12/15　追加-E/////
        End If

    End Sub

    '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_S /////
    Private Sub optShiiresaki_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        Select Case Index

            Case 0
                With drpData(1)
                    .Enabled = True
                    .FlatStyle = FlatStyle.Standard
                    ' TODO: .KillClickFocus = False
                End With
                '' '            cmdCstSelect.Enabled = False
                Label1(45).Caption = "仕入先*"
                Label1(12).Caption = "お客様名"
            Case 1
                With drpData(1)
                    .Enabled = False
                    .FlatStyle = FlatStyle.Flat
                    ' TODO: .KillClickFocus = True
                End With
                '' '            cmdCstSelect.Enabled = True
                If imtxtCustCd.Text = vbNullString Then
                    imtxtCustCd.Text = gCstCd
                End If
                Label1(45).Caption = "仕入先"
                Label1(12).Caption = "お客様名*"
        End Select

    End Sub

    '/////追加 2004/01/19 江崎 Ver3.00 調整項目No109 対応_E /////

    '---------------------------------------------------------------------------------------------------
    '概要
    '   仕入区分クリック処理
    '       仕入区分で「下取」が選択された場合は、新中区分を「中古車」にする。
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '       新規作成    2001/10/19
    '---------------------------------------------------------------------------------------------------
    Private Sub optSiire_Click(ByRef Index As Short)

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '「買取」が選択されている場合
        If optSiire(0).Value = True Then
            '新中区分を「新車」の抑止を解除する
            optNewOld(0).Enabled = True
        End If

        '「委託」が選択されている場合
        If optSiire(1).Value = True Then
            '新中区分を「中古」が選択された状態にする
            optNewOld(0).Enabled = True
        End If

        '「下取」が選択されている場合
        If optSiire(2).Value = True Then
            '新中区分を「中古」が選択された状態にする
            optNewOld(1).Value = True
            '新中区分を「新車」の抑止をする
            optNewOld(0).Enabled = False
        End If

        If optSiire(1).Value = True Then
            '仕入年月日をクリアし、使用不可にする
            imdatData(0).Text = "____/__/__"
            imdatData(0).Enabled = False
            imdatData(0).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
            Label1(4).Caption = "仕入年月日"
            '入庫年月日を入力必須にする
            Label1(20).Caption = "入庫年月日*"
        Else
            '仕入年月日にシステム日付を表示し、使用可にする
            imdatData(0).Value = Format6(Now, "YYYY/MM/DD")
            imdatData(0).Enabled = True
            imdatData(0).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
            Label1(4).Caption = "仕入年月日*"
            '入庫年月日を未入力可にする
            Label1(20).Caption = "入庫年月日"
        End If

        '***「下取」以外が選択された場合、新中区分は変更しない。

    End Sub

    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '--------------------------------------
    '概要
    '   税区分クリック処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   Index       , I , 編集されたimNumberコントロールのIndex
    '履歴
    '       新規作成    2001/10/20
    '--------------------------------------
    Private Sub optZei_Click(ByRef Index As Short)

        On Error Resume Next
        Err.Clear()

        '「税込」「税抜」「非課税」いずれがクリックされても、自動計算処理を呼び出す
        Call autCalc()

    End Sub

    '**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
    '**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '---------------------------------------------------------------------------------------------------
    '概要
    '   商品情報選択画面より商品情報が選択された場合の処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function Get_GoodsData(ByRef strCode As String) As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim Ret As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "SELECT gds_typecd," 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim ErrMod As String = "" 'エラー発生関数
        Dim ErrNum As String = "" 'エラーナンバー
        Dim ErrDes As String = "" 'エラー情報

        '-----初期化-----
        Get_GoodsData = FAILURE

        '-----パラメータの商品コードをキーに、商品情報TBLから商品情報を検索する-----
        'SQL文の作成
        '商品区分コード
        strSQL &= "maker_cd," 'メーカーコード
        strSQL &= "store_ctgcd," '自店カテゴリコード
        strSQL &= "cat_ctgcd," 'カタログカテゴリコード
        strSQL &= "gds_model," '機種
        strSQL &= "gds_type," 'タイプ
        strSQL &= "gds_clr," 'カラー
        strSQL &= "gds_year," '年式
        strSQL &= "hm_model," '社内機種
        strSQL &= "hm_type," '社内タイプ
        strSQL &= "hm_hes," 'ＨＥＳ名
        strSQL &= "gds_frmhed," 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        strSQL &= "gds_enghed," 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        strSQL &= "gds_ted," '排気量
        strSQL &= "std_wsprc," '基本仕切修正
        strSQL &= "std_prc " '標準小売価格
        strSQL &= "FROM MTB_GDSINF "
        strSQL = strSQL & "WHERE gds_cd = " & strCode

        '-----（共通）レコードセット作成処理にて、SQL文を実行（SELECT）-----
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        'レコードセット作成処理の返り値を判定
        Select Case Ret
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '引継ぎ情報取得失敗
                Ret = ZZ00_Com.com_showMessage("K000E23", Myhwnd, IntBtn)
                rs.Close()
                rs = Nothing
                Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
                Exit Function
            Case Else 'その他のエラーの場合（システムエラーとする）
                ErrMod = "Get_GoodsData"
                ErrNum = CStr(Ret)
                ErrDes = "商品情報取得エラー"
                Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
                'システムエラー用画面抑止処理を呼び出す
                rs.Close()
                rs = Nothing
                Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
                Exit Function
        End Select

        '-----商品情報マスタより取得したデータを仕入管理画面に表示する-----
        '商品選択画面コンボ作成処理を呼び出す
        Ret = makCboGdsSelect(rs)

        If Ret <> SUCCESS Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "makCboGdsSelect"
            ErrNum = CStr(Ret)
            ErrDes = "コンボボックス作成１エラー"
            Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        '-----コンボ以外のデータを下取車入荷画面に反映する-----
        '社内機種
        If IsNull6(rs.Fields("hm_model").Value) = False Then
            imtxtdata(1).Text = rs.Fields("hm_model").Value
        Else
            imtxtdata(1).Text = ""
        End If

        '社内タイプ
        If IsNull6(rs.Fields("hm_type").Value) = False Then
            imtxtdata(2).Text = rs.Fields("hm_type").Value
        Else
            imtxtdata(2).Text = ""
        End If

        'HES名
        If IsNull6(rs.Fields("hm_hes").Value) = False Then
            imtxtdata(3).Text = rs.Fields("hm_hes").Value
        Else
            imtxtdata(3).Text = ""
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_frmhed").Value) = False Then
            imtxtdata(4).Text = rs.Fields("gds_frmhed").Value
        Else
            imtxtdata(4).Text = ""
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_enghed").Value) = False Then
            imtxtdata(6).Text = rs.Fields("gds_enghed").Value
        Else
            imtxtdata(6).Text = ""
        End If

        '排気量
        If IsNull6(rs.Fields("gds_ted").Value) = False Then
            imNumData(0).Value = CDec(rs.Fields("gds_ted").Value)
        Else
            imNumData(0).Text = ""
        End If

        '以下は新中区分が「新車」の場合のみ反映する
        If optNewOld(0).Value = True Then
            '基本仕切修正
            If IsNull6(rs.Fields("std_wsprc").Value) = False Then
                imNumData(2).Value = rs.Fields("std_wsprc").Value
            Else
                imNumData(2).Value = 0
            End If

            '標準小売価格
            If IsNull6(rs.Fields("std_prc").Value) = False Then
                imNumData(8).Value = rs.Fields("std_prc").Value
            Else
                imNumData(8).Value = 0
            End If

        End If

        'レコードセットを開放する
        rs.Close()
        rs = Nothing

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "Get_GoodsData"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成２エラー"
            Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Function
        End If

        '-----返り値にSUCCESSを設定-----
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   商品情報取得時のデータの画面反映処理
    '       機種/タイプ/カラー/年式
    '       商品区分/メーカー/自店カテゴリ/カタログカテゴリ
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   rs          , I ,   商品情報レコードセットオブジェクト
    '   返り値      , O ,   正常：SUCCESS、異常：FAILURE
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function makCboGdsSelect(ByRef rs As ADODB.Recordset) As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim nRet As Short '処理結果コード
        Dim i As Short 'カウンタ変数

        '-----処理結果をFAILUREで初期化する-----
        makCboGdsSelect = FAILURE

        '-----コンボボックスの初期化-----
        '' TODO: For i = 0 To 3
        '' TODO: 	cboData(i).Clear()
        '' TODO: Next

        '-----xComboオブジェクトの設定-----
        '手入力部分に引継ぎデータを設定する

        '機種
        If IsNull6(rs.Fields("gds_model").Value) = False Then
            cboData(0).Text = rs.Fields("gds_model").Value
        Else
            cboData(0).Text = ""
        End If

        'タイプ
        If IsNull6(rs.Fields("gds_type").Value) = False Then
            cboData(1).Text = rs.Fields("gds_type").Value
        Else
            cboData(1).Text = ""
        End If

        'カラー
        If IsNull6(rs.Fields("gds_clr").Value) = False Then
            cboData(2).Text = rs.Fields("gds_clr").Value
        Else
            cboData(2).Text = ""
        End If

        '年式
        If IsNull6(rs.Fields("gds_year").Value) = False Then
            cboData(3).Text = rs.Fields("gds_year").Value
        Else
            cboData(3).Text = ""
        End If

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            Exit Function
        End If

        '-----xDropオブジェクトの設定-----
        'コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
        '引継ぎデータが選択された状態にする。

        '商品区分
        drpData(0).Items.Clear()
        If IsNull6(rs.Fields("gds_typecd").Value) = False Then
            nRet = UK_makCboGdsType(drpData(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
        Else
            nRet = UK_makCboGdsType(drpData(0), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'メーカー
        drpData(2).Items.Clear()
        If IsNull6(rs.Fields("maker_cd").Value) = False Then
            nRet = UK_makCboMaker(drpData(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("maker_cd").Value))
        Else
            nRet = UK_makCboMaker(drpData(2), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '自店カテゴリ
        drpData(3).Items.Clear()
        If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
            nRet = UK_makCboShopCtg(drpData(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("store_ctgcd").Value))
        Else
            nRet = UK_makCboShopCtg(drpData(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'カタログカテゴリ
        drpData(4).Items.Clear()
        If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
            nRet = UK_makCboCatCtg(drpData(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("cat_ctgcd").Value))
        Else
            nRet = UK_makCboCatCtg(drpData(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        Err.Clear() 'エラーをクリア
        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   現有者情報取得時のデータの画面反映処理
    '       機種/タイプ/カラー/年式
    '       商品区分/メーカー/自店カテゴリ/カタログカテゴリ/登録番号(地区)
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O     コメント
    '   rs          , I ,   商品情報レコードセットオブジェクト
    '   返り値      , O ,   正常：SUCCESS、異常：FAILURE
    '履歴
    '   2001/10/17   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function makCboCarSelect(ByRef rs As ADODB.Recordset) As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim nRet As Short '処理結果コード
        Dim i As Short 'カウンタ変数

        '-----処理結果をFAILUREで初期化する-----
        makCboCarSelect = FAILURE

        '-----コンボボックスの初期化-----
        For i = 0 To 3
            cboData(i).Items.Clear()
        Next

        '-----xComboオブジェクトの設定-----
        '手入力部分に引継ぎデータを設定する

        '機種
        If IsNull6(rs.Fields("gds_model").Value) = False Then
            cboData(0).Text = rs.Fields("gds_model").Value
        Else
            cboData(0).Text = ""
        End If

        'タイプ
        If IsNull6(rs.Fields("gds_type").Value) = False Then
            cboData(1).Text = rs.Fields("gds_type").Value
        Else
            cboData(1).Text = ""
        End If

        'カラー
        If IsNull6(rs.Fields("gds_clr").Value) = False Then
            cboData(2).Text = rs.Fields("gds_clr").Value
        Else
            cboData(2).Text = ""
        End If

        '年式
        If IsNull6(rs.Fields("gds_year").Value) = False Then
            cboData(3).Text = rs.Fields("gds_year").Value
        Else
            cboData(3).Text = ""
        End If

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            Exit Function
        End If

        '-----xDropオブジェクトの設定-----
        'コンボボックス作成処理を呼び出し、削除データありのコンボボックスを作成する。
        '引継ぎデータが選択された状態にする。

        '商品区分
        drpData(0).Items.Clear()
        If IsNull6(rs.Fields("gds_typecd").Value) = False Then
            nRet = UK_makCboGdsType(drpData(0), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_typecd").Value))
        Else
            nRet = UK_makCboGdsType(drpData(0), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'メーカー
        drpData(2).Items.Clear()
        If IsNull6(rs.Fields("maker_cd").Value) = False Then
            nRet = UK_makCboMaker(drpData(2), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("maker_cd").Value))
        Else
            nRet = UK_makCboMaker(drpData(2), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '自店カテゴリ
        drpData(3).Items.Clear()
        If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
            nRet = UK_makCboShopCtg(drpData(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd, ByVal6(rs.Fields("store_ctgcd").Value))
        Else
            nRet = UK_makCboShopCtg(drpData(3), enumCboDelData.enumCboDelData_NASI, m_StrCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        'カタログカテゴリ
        drpData(4).Items.Clear()
        If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
            nRet = UK_makCboCatCtg(drpData(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd, ByVal6(rs.Fields("cat_ctgcd").Value))
        Else
            nRet = UK_makCboCatCtg(drpData(4), enumCboDelData.enumCboDelData_NASI, m_ClgCtgcd)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If

        '登録番号(地区)
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
        cboData(4).Items.Clear()
        If IsNull6(rs.Fields("gds_rgtarea").Value) = False Then
            nRet = UK_makCboRgtArea(cboData(4), enumCboDelData.enumCboDelData_NASI, ByVal6(rs.Fields("gds_rgtarea").Value))
        Else
            nRet = UK_makCboRgtArea(cboData(4), enumCboDelData.enumCboDelData_NASI)
        End If
        If nRet <> SUCCESS Then
            Exit Function
        End If
        '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   お客様の現有車の存在有無を確認する
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/18   新規作成
    '---------------------------------------------------------------------------------------------------
    Private Function Chk_CstCar() As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim Ret As Short 'リターンコード
        Dim strSQL As String = "SELECT cst_cd " 'ＳＱＬ文
        Dim wkRec As New ADODB.Recordset 'レコードセット
        Dim ErrMod As String = "" 'エラー発生関数
        Dim ErrNum As String = "" 'エラーナンバー
        Dim ErrDes As String = "" 'エラー情報

        '-----初期化-----
        Chk_CstCar = FAILURE

        '-----現有車の存在チェック-----
        '存在確認ＳＱＬの作成
        '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_S /////
        strSQL &= "FROM TTB_USEDCAR "
        strSQL = strSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(gCstCd) & " AND del_flg = 0 "
        '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_E /////

        'ＳＱＬの発行
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", wkRec)

        'オブジェクトの解放
        wkRec.Close()
        wkRec = Nothing

        'エラーチェック
        Select Case Ret
            Case 0 '正常処理
                '処理続行
                Return SUCCESS
            Case 1 'お客様に下取入荷可能な車両が存在しない場合はメッセージを表示し、[下取車検索]画面を呼ばない
                Call ZZ00_Com.com_showMessage("UK20I14", Myhwnd, IntBtn)
                Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
            Case Else 'ＤＢエラー発生時
                ErrMod = "Chk_CstCar"
                ErrNum = CStr(Ret)
                '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_S /////
                ErrDes = "下取車情報確認エラー"
                '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_E /////
                Ret = ZZ00_Com.com_showMessage("K000W02", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
                'システムエラー用画面抑止処理を呼び出す
                Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
        End Select

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   現有車選択画面より現有車情報が選択された場合の処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   FrnNoH      , I ,   ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
    '   FrnNo       , I ,   ﾌﾚｰﾑﾅﾝﾊﾞｰ
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '   2001/10/17   新規作成
    '   2004/12/28   修正 　　　SAGARA Ver4.0対応(調整項目a1)
    '   2004/12/28   修正 　　　SAGARA Ver4.0対応(調整項目24)
    '---------------------------------------------------------------------------------------------------
    Private Function Get_CstCarData(ByVal FrnNoH As String, ByVal FrnNo As String) As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '変数定義
        Dim Ret As Short '処理結果コード
        Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
        Dim strSQL As String = "SELECT used_typecd AS gds_typecd," 'SQL文格納領域
        Dim rs As ADODB.Recordset '（共通）レコードセット作成処理で使用
        Dim ErrMod As String = "" 'エラー発生関数
        Dim ErrNum As String = "" 'エラーナンバー
        Dim ErrDes As String = "" 'エラー情報

        '-----初期化-----
        Get_CstCarData = FAILURE

        '-----パラメータの商品コードをキーに、商品情報TBLから商品情報を検索する。
        'SQL文の作成
        '商品区分コード
        strSQL &= "used_make_cd AS maker_cd," 'メーカーコード
        strSQL &= "used_store_ctgcd AS store_ctgcd," '自店カテゴリコード
        strSQL &= "used_cat_ctgcd AS cat_ctgcd," 'カタログカテゴリコード
        strSQL &= "used_gds_model AS gds_model," '機種
        strSQL &= "used_gds_type AS gds_type," 'タイプ
        strSQL &= "used_gds_clr AS gds_clr," 'カラー
        strSQL &= "used_gds_year AS gds_year," '年式
        strSQL &= "used_hm_model AS hm_model," '社内機種
        strSQL &= "used_hm_type AS hm_type," '社内タイプ
        strSQL &= "used_hm_hes AS hm_hes," 'ＨＥＳ名
        strSQL &= "used_gds_frmhed AS gds_frmhed," 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        strSQL &= "used_gds_frmno AS gds_frmno," 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        strSQL &= "used_gds_enghed AS gds_enghed," 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        strSQL &= "used_gds_engno AS gds_engno," 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        strSQL &= "used_gds_ted AS gds_ted," '排気量
        strSQL &= "used_gds_mirage AS gds_milarge," '走行距離
        strSQL &= "used_gds_rgtarea AS gds_rgtarea," '登録番号（地区）
        strSQL &= "used_gds_rgtkana AS gds_rgtkana," '登録番号（かな）
        strSQL &= "used_gds_rgtno AS gds_rgtno," '登録番号（番号）
        strSQL &= "used_gds_rgtfstdate AS gds_rgtfstdate," '初年度登録年月日
        strSQL &= "used_gds_motlmt AS gds_motlmt " '車検期限
        strSQL &= "FROM TTB_BSNSTD " '製品商談ＴＢＬ
        strSQL &= "WHERE bsn_cd = " '商談番号
        strSQL &= "(SELECT bus_code FROM TTB_USEDCAR " '下取車管理
        strSQL = strSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(FrnNoH) & " " 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        '///// 2002/6/7 HIT2-0019対応-S /////
        '    削除フラグを見るように修正
        strSQL = strSQL & "AND gds_frm = " & ZZ00_Com.com_convSQL(FrnNo) & " " 'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        strSQL &= "AND del_flg = 0 )" '削除フラグ
        '///// 2002/6/7 HIT2-0019対応-E /////

        '-----（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
        Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

        '-----レコードセット作成処理の返り値を判定
        Select Case Ret
            Case 0 '条件に合致するデータが存在する場合
                '処理を続行。
            Case 1 '該当レコードなしの場合
                '引継ぎ情報取得失敗
                Ret = ZZ00_Com.com_showMessage("K000E23", Myhwnd, IntBtn)
                rs.Close()
                rs = Nothing
                Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
                Exit Function
            Case Else 'その他のエラーの場合（システムエラーとし、画面遷移ボタン以外を抑止する）
                ErrMod = "Get_CstCarData"
                ErrNum = CStr(Ret)
                '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_S /////
                ErrDes = "下取車情報取得エラー"
                '/////修正 2002/12/04 橋本 Ver2.01 結合試験故障票HIT21-0008対応_E /////
                Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
                'システムエラー用画面抑止処理を呼び出す
                rs.Close()
                rs = Nothing
                Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
                Exit Function
        End Select

        '-----車両情報ＴＢＬより取得したデータを下取車入荷画面に表示する。

        '商品情報コンボ作成処理を呼び出す
        Ret = makCboCarSelect(rs)

        If Ret <> SUCCESS Then
            'エラーが発生した場合、システムエラーとする
            ErrMod = "makCboCarSelect"
            ErrNum = CStr(Ret)
            ErrDes = "コンボボックス作成１エラー"
            Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            rs.Close()
            rs = Nothing
            Exit Function
        End If

        'コンボ以外のデータを下取車入荷画面に反映する

        '社内機種
        If IsNull6(rs.Fields("hm_model").Value) = False Then
            imtxtdata(1).Text = rs.Fields("hm_model").Value
        Else
            imtxtdata(1).Text = ""
        End If

        '社内タイプ
        If IsNull6(rs.Fields("hm_type").Value) = False Then
            imtxtdata(2).Text = rs.Fields("hm_type").Value
        Else
            imtxtdata(2).Text = ""
        End If

        'HES名
        If IsNull6(rs.Fields("hm_hes").Value) = False Then
            imtxtdata(3).Text = rs.Fields("hm_hes").Value
        Else
            imtxtdata(3).Text = ""
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_frmhed").Value) = False Then
            imtxtdata(4).Text = rs.Fields("gds_frmhed").Value
        Else
            imtxtdata(4).Text = ""
        End If

        'ﾌﾚｰﾑﾅﾝﾊﾞｰ
        If IsNull6(rs.Fields("gds_frmno").Value) = False Then
            imtxtdata(5).Text = rs.Fields("gds_frmno").Value
        Else
            imtxtdata(5).Text = ""
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
        If IsNull6(rs.Fields("gds_enghed").Value) = False Then
            imtxtdata(6).Text = rs.Fields("gds_enghed").Value
        Else
            imtxtdata(6).Text = ""
        End If

        'ｴﾝｼﾞﾝﾅﾝﾊﾞｰ
        If IsNull6(rs.Fields("gds_engno").Value) = False Then
            imtxtdata(7).Text = rs.Fields("gds_engno").Value
        Else
            imtxtdata(7).Text = ""
        End If

        '登録番号(かな)
        If IsNull6(rs.Fields("gds_rgtkana").Value) = False Then
            imtxtdata(8).Text = rs.Fields("gds_rgtkana").Value
        Else
            imtxtdata(8).Text = ""
        End If

        '排気量
        If IsNull6(rs.Fields("gds_ted").Value) = False Then
            imNumData(0).Value = CDec(rs.Fields("gds_ted").Value)
        Else
            imNumData(0).Text = ""
        End If

        '走行距離
        If IsNull6(rs.Fields("gds_milarge").Value) = False Then
            imNumData(1).Value = CDec(rs.Fields("gds_milarge").Value)
        Else
            imNumData(1).Text = ""
        End If

        '登録番号(番号)
        If IsNull6(rs.Fields("gds_rgtno").Value) = False Then
            imtxtdata(9).Text = rs.Fields("gds_rgtno").Value
        Else
            imtxtdata(9).Text = ""
        End If

        '初年度登録年月日
        If IsNull6(rs.Fields("gds_rgtfstdate").Value) = False Then
            imdatData(3).Value = Format6(rs.Fields("gds_rgtfstdate").Value, "YYYY/MM/DD")
        Else
            imdatData(3).Text = ""
        End If

        '車検期限
        If IsNull6(rs.Fields("gds_motlmt").Value) = False Then
            imdatData(5).Value = Format6(rs.Fields("gds_motlmt").Value, "YYYY/MM/DD")
        Else
            imdatData(5).Text = ""
        End If

        '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目24：新車/中古車区分の設定） >>********
        '新中区分は、｢中古車｣固定にする
        optNewOld(1).Value = True
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目24：新車/中古車区分の設定） >>********

        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
        '標準小売価格(税抜)を未入力可にする
        lblPrice.Caption = "標準小売価格(税抜)"
        '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********

        'レコードセットを解放する
        rs.Close()
        rs = Nothing

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "Get_CstCarData"
            ErrNum = CStr(Err.Number)
            ErrDes = "コンボボックス作成２エラー"
            Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Function
        End If

        'modified yuktua start
        If imtxtdata(4).Text <> "" Then
            '保証ID（削除フラグは条件に含めない）
            strSQL = "SELECT gds_asrid "
            strSQL = strSQL & "FROM TTB_WRRID "
            strSQL = strSQL & "WHERE gds_frmhed = " & "'" & imtxtdata(4).Text & "'" & " And "
            strSQL = strSQL & "gds_frmno = " & "" & "'" & imtxtdata(5).Text & "'" & " "

            '（共通）レコードセット作成処理にて、SQL文を実行（SELECT）
            Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rs)

            If rs.RecordCount > 0 Then
                If IsDBNull(rs.Fields("gds_asrid").Value) Then
                    imtxtTextGds_asrid.Text = ""
                Else
                    imtxtTextGds_asrid.Text = rs.Fields("gds_asrid").Value
                End If
            End If

            'レコードセットを解放する
            rs.Close()
            rs = Nothing
        End If

        '-----エラーチェック-----
        If Err.Number <> 0 Then
            'エラーが発生した場合、システムエラーとし、画面遷移ボタン以外を抑止する
            ErrMod = "Get_CstCarData"
            ErrNum = CStr(Err.Number)
            ErrDes = "保証ＩＤ取得エラー"
            Ret = ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", ErrMod, ErrNum, ErrDes)
            'システムエラー用画面抑止処理を呼び出す
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Exit Function
        End If
        'modified yuktua end

        '返り値にSUCCESSを設定
        Return SUCCESS

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   共通処理（仕入・下取））への引継ぎデータ設定処理
    '担当者
    '   吉川宣彦
    'ﾊﾟﾗﾒｰﾀ
    '   引数名       I/O    コメント
    '   prRegData   , O ,   共通処理（仕入・下取））への引継ぎデータ
    '   戻り値      , O ,    0:成功 1：失敗
    '履歴
    '       新規作成    2001/10/21
    '---------------------------------------------------------------------------------------------------
    Private Function Get_RegData(ByRef prRegData As hitosbuy.strZKREGDATA) As Short

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        '-----初期化-----
        Get_RegData = FAILURE

        '-----登録データの取得-----
        With prRegData
            .str_sprstc_cd = Trim(imtxtdata(0).Text) '**--仕入在庫情報番号

            If optSiire(0).Value = True Then '**--仕入区分
                .str_spr_typecd = "0" '買取
            ElseIf optSiire(1).Value = True Then
                .str_spr_typecd = "1" '委託
            Else
                .str_spr_typecd = "2" '下取
            End If

            If Len6(drpData(0).Text) = 0 Then '**--商品区分
                .str_gds_typecd = ""
            Else
                .str_gds_typecd = drpData(0).Tag(drpData(0).SelectedIndex)
            End If

            If optNewOld(0).Value = True Then '**--新中区分
                .str_spr_usedcd = "0" '新車
            Else
                .str_spr_usedcd = "1" '中古車
            End If

            If Len6(drpData(1).Text) = 0 Then '**--仕入先
                .str_buyer_cd = ""
            Else
                .str_buyer_cd = drpData(1).Tag(drpData(1).SelectedIndex)
            End If

            If imdatData(0).Text = "____/__/__" Then '**--仕入年月日
                .str_spr_date = ""
            Else
                .str_spr_date = imdatData(0).Text
            End If

            If Len6(drpData(2).Text) = 0 Then '**--メーカー
                .str_maker_cd = ""
            Else
                .str_maker_cd = drpData(2).Tag(drpData(2).SelectedIndex)
            End If

            If Len6(drpData(3).Text) = 0 Then '**--自店カテゴリ
                .str_store_ctgcd = ""
            Else
                .str_store_ctgcd = drpData(3).Tag(drpData(3).SelectedIndex).ToString
            End If

            If Len6(drpData(4).Text) = 0 Then '**--カタログカテゴリ
                .str_cat_ctgcd = ""
            Else
                .str_cat_ctgcd = drpData(4).Tag(drpData(4).SelectedIndex).ToString
            End If

            .str_gds_model = Trim(cboData(0).Text) '**--機種
            .str_gds_typenm = Trim(cboData(1).Text) '**--タイプ
            .str_gds_clr = Trim(cboData(2).Text) '**--カラー
            .str_gds_year = Trim(cboData(3).Text) '**--年式
            .str_hm_model = Trim(imtxtdata(1).Text) '**--社内機種
            .str_hm_type = Trim(imtxtdata(2).Text) '**--社内タイプ
            .str_hm_hes = Trim(imtxtdata(3).Text) '**--ＨＥＳ名
            .str_spr_frmhed = Trim(imtxtdata(4).Text) '**--ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
            .str_spr_frmno = Trim(imtxtdata(5).Text) '**--ﾌﾚｰﾑﾅﾝﾊﾞｰ
            .str_gds_enghed = Trim(imtxtdata(6).Text) '**--ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
            .str_gds_engno = Trim(imtxtdata(7).Text) '**--ｴﾝｼﾞﾝﾅﾝﾊﾞｰ

            If Len6(imNumData(0).Text) = 0 Then '**--排気量
                .str_gds_ted = ""
            Else
                .str_gds_ted = imNumData(0).Value
            End If

            If Len6(imNumData(1).Text) = 0 Then '**--走行距離
                .str_spr_dist = ""
            Else
                .str_spr_dist = imNumData(1).Value
            End If

            If Len6(imNumData(2).Text) = 0 Then '**--仕入価格
                .str_spr_prc = 0
            Else
                .str_spr_prc = imNumData(2).Value
            End If

            If Len6(imNumData(3).Text) = 0 Then '**--消費税
                .str_spr_tax = 0
            Else
                .str_spr_tax = imNumData(3).Value
            End If

            If optZei(0).Value = True Then '**--税込・税抜区分コード
                .str_spr_prctypecd = "0" '税込
            Else
                .str_spr_prctypecd = "1" '税抜
            End If

            If Len6(imNumData(4).Text) = 0 Then '**--仕入価格（税抜）
                .str_spr_prctaxfree = 0
            Else
                .str_spr_prctaxfree = imNumData(4).Value
            End If

            If Len6(imNumData(5).Text) = 0 Then '**--仕切修正
                .str_spr_prcmod = 0
            Else
                .str_spr_prcmod = imNumData(5).Value
            End If

            If Len6(imNumData(6).Text) = 0 Then '**--加修費
                .str_spr_rprprc = 0
            Else
                .str_spr_rprprc = imNumData(6).Value
            End If

            If Len6(imNumData(7).Text) = 0 Then '**--商品原価
                .str_spr_stcprc = 0
            Else
                .str_spr_stcprc = imNumData(7).Value
            End If

            If Len6(imNumData(8).Text) = 0 Then '**--標準小売価格
                .str_std_prc = 0
            Else
                .str_std_prc = imNumData(8).Value
            End If

            If Len6(drpData(5).Text) = 0 Then '**--置場所
                .str_wh_cd = ""
            Else
                .str_wh_cd = drpData(5).Tag(drpData(5).SelectedIndex)
            End If

            If imdatData(1).Text = "____/__/__" Then '**--入庫年月日
                .str_spr_whdate = ""
            Else
                .str_spr_whdate = imdatData(1).Text
            End If

            If imdatData(2).Text = "____/__/__" Then '**--完検証有効期限
                .str_spr_exaper = ""
            Else
                .str_spr_exaper = imdatData(2).Text
            End If

            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
            .str_gds_rgtarea = cboData(4).Text '**--登録番号(地区)
            '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
            .str_gds_rgtkana = Trim(imtxtdata(8).Text) '**--登録番号(かな)
            .str_gds_rgtno = Trim(imtxtdata(9).Text) '**--登録番号(番号)

            If imdatData(3).Text = "____/__/__" Then '**--初年度登録年月日
                .str_gds_rgtfstdate = ""
            Else
                .str_gds_rgtfstdate = imdatData(3).Text
            End If

            If imdatData(4).Text = "____/__/__" Then '**--登録年月日
                .str_gds_rgtdate = ""
            Else
                .str_gds_rgtdate = imdatData(4).Text
            End If

            If imdatData(5).Text = "____/__/__" Then '**--車検期限
                .str_gds_motlmt = ""
            Else
                .str_gds_motlmt = imdatData(5).Text
            End If

            If imdatData(6).Text = "____/__/__" Then '**--自賠責期限
                .str_gds_callmt = ""
            Else
                .str_gds_callmt = imdatData(6).Text
            End If

            'modified yukuta start
            .str_WRRID = imtxtTextGds_asrid.Text '**--保証ＩＤ
            'modified yukuta end

            .str_frmhwnd = Myhwnd '**--ﾌｫｰﾑﾊﾝﾄﾞﾙ
            .str_AplId = "UK20" '**--業務ＩＤ

            If SiireDate = "ON" Then '**--月締め判定
                .sprdateEnabled = CShort(True)
            Else
                .sprdateEnabled = CShort(False)
            End If
            If NyuukoDate = "ON" Then
                .sprwhdateEnabled = CShort(True)
            Else
                .sprwhdateEnabled = CShort(False)
            End If

            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
            If optShiiresaki(0).Value = True Then '仕入先区分
                .str_buyertypecd = "0"
            Else
                .str_buyertypecd = "1"
            End If

            .str_cstcd = imtxtCustCd.Text 'お客様コード
            '/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

        End With

        '-----処理終了エラーチェック-----
        If Err.Number <> 0 Then
            Call ZZ00_Com.com_showMessage("K000W01", Myhwnd, IntBtn, "UK20", "Get_RegData", CStr(Err.Number), "下取車入荷データ取得エラー")
            Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
            Return FAILURE
        Else
            Return SUCCESS
        End If

    End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   登録後のエラーメッセージ表示処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   引数名       I/O    コメント
	'   prRegData   , O ,   共通処理（仕入・下取））への引継ぎデータ
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'       新規作成    2001/10/21
	'       修正　　    2004/12/28    SAGARA Ver4.0対応(調整項目21)
	'---------------------------------------------------------------------------------------------------
	Private Sub Out_ErrMsg(ByRef intRtn As Short, ByRef ErrInf As String)
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		'変数定義
		Dim MsgId As String = "" 'メッセージコード
		
		'-----フォームの活性化-----
		'フォーカス遷移のを行なうため、一時的の画面を活性状態にする
		Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		
		'-----メッセージコードの取得-----
		Select Case intRtn
			Case 0 '正常終了
				MsgId = "K000I31"
				ErrInf = "下取車情報"
			Case 1 'システム・ＤＢエラー
				MsgId = "UK20E18"
				ErrInf = "下取車情報"
			Case 2 'ロックエラー
				MsgId = "K000E28"
			Case 3 '重複エラー
				MsgId = "UK20E19"
			Case 4 '他端末更新エラー
				MsgId = "K000E12"
			Case 5 '車両情報不存在エラー
				MsgId = "UK20E22"
			Case 6 '先有者存在エラー
				MsgId = "UK20E23"
			Case 7 '商談情報不存在エラー
				MsgId = "UK20E24"
			Case 8 '未売上データエラー
				MsgId = "UK20E25"
			Case 9 '下取車商談不存在
				MsgId = "UK20E26"
			Case 10 '下取予定車両
				MsgId = "UK20E32"
			Case 21 '商品区分未入力エラー
				MsgId = "UK20E01"
                drpData(0).Focus()
			Case 22 '仕入先未入力エラー
				MsgId = "UK20E08"
                drpData(1).Focus()
			Case 23 '仕入先年月日未入力エラー
				MsgId = "UK20E16"
                imdatData(0).Focus()
			Case 24 'メーカー未入力エラー
				MsgId = "UK20E02"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                drpData(2).Focus()
			Case 25 '自店カテゴリ未入力エラー
				MsgId = "UK20E04"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                drpData(3).Focus()
			Case 26 '機種未入力エラー
				MsgId = "UK20E03"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(0).Focus()
			Case 27 '機種バイト数オーバーエラー
				MsgId = "UK20E09"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(0).Focus()
			Case 28 'タイプバイト数オーバーエラー
				MsgId = "UK20E10"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(1).Focus()
			Case 29 'カラーバイト数オーバーエラー
				MsgId = "UK20E11"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(2).Focus()
			Case 30 '年式バイト数オーバーエラー
				MsgId = "UK20E12"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(3).Focus()
			Case 31 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD未入力エラー
				MsgId = "UK20E06"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imtxtdata(4).Focus()
			Case 32 'ﾌﾚｰﾑﾅﾝﾊﾞｰ未入力エラー
				MsgId = "UK20E06"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
				imtxtdata(5).Focus()
			Case 33 '仕入価格未入力エラー
				MsgId = "UK20E05"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imNumData(2).Focus()
			Case 34 '標準小売価格未入力エラー
				MsgId = "UK20E17"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imNumData(8).Focus()
			Case 35 'タイプ未入力エラー
				MsgId = "UK20E20"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(1).Focus()
			Case 36 'カラー未入力エラー
				MsgId = "UK20E21"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                cboData(2).Focus()
			Case 37 '入庫年月日未入力エラー
				MsgId = "UK20E27"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imdatData(1).Focus()
			Case 38 '仕入年月日の締め月指定エラー
				MsgId = "UK20E28"
				ErrInf = "仕入年月日"
                imdatData(0).Focus()
			Case 39 '仕入年月日の未来日指定エラー
				MsgId = "UK20E29"
				ErrInf = "仕入年月日"
                imdatData(0).Focus()
			Case 40 '入庫年月日の締め月指定エラー
				MsgId = "UK20E28"
				ErrInf = "入庫年月日"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imdatData(1).Focus()
			Case 41 '入庫年月日の未来日指定エラー
				MsgId = "UK20E29"
				ErrInf = "入庫年月日"
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
                imdatData(1).Focus()
			Case 42 '仕入年月日＜入庫年月日指定エラー
				MsgId = "UK20E30"
			Case 43 '仕入区分変更
				MsgId = "UK20E31"
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
			Case 46 '登録番号（地区）レングスチェックエラー
				MsgId = "K000E43"
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(1)
                cboData(4).Focus()
				'/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////
				'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
				'お客様未選択
			Case 47
				MsgId = "ZK01E52"
				'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////
				'********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
				'下取車日付ﾁｪｯｸ　下取り仕入日 < 成約日
			Case 48
				MsgId = "UK20E33"
				'********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
		End Select
		
		'-----メッセージの出力-----
		Call ZZ00_Com.com_showMessage(MsgId, Myhwnd, IntBtn, ErrInf)
		
		'-----フォーム状態のを選択する-----
		'エラーコードよりフォームの状態を選択する
		Select Case intRtn
			Case 0 '正常終了
				'処理続行
			Case 1 'システムエラー
				Call Set_FormStyle(ButtonMode.MODE_ONLY_CLOSE)
			Case 2, 3 'ロックエラーまたは重複エラー時はスクロールバーを上位にする
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
				'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
				' MODIFIED esaki
				SSAT.SelectedTab = SSAT.TabPages(0)
				'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Case Else 'その他入力エラー
				Call Set_FormStyle(ButtonMode.MODE_ALL_ACTIVE)
		End Select
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   コンボボックスの指定されたレコードを探しだして
	'   カレントレコードに設定する
	'   文字列ItemData配列が指定された場合は、その中を検索する。
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   key_cd      , I ,   検索するレコードのキー
	'   strItemData , I ,   文字列ItemData配列(オプション）
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Sub UK_seekCboItem(ByRef myCbo As System.Windows.Forms.ComboBox, ByRef key_cd As String, Optional ByRef strItemData As Object = MissingValue6)
		FixOptionalParameter6(strItemData)

		Dim iRET As Short 'コンボボックス作成共通関数の戻り値
		Dim i As Short 'ループ要変数
		Dim isDataString As Boolean	'データが文字列かどうか

		On Error Resume Next
		Err.Clear()

		If IsMissing6(strItemData) Then
			isDataString = False
		Else
			isDataString = True
		End If

		For i = 0 To myCbo.Items.Count - 1
			If isDataString Then
				If strItemData(i) = key_cd Then
					myCbo.SelectedIndex = i - 1
					Exit For
				End If
			Else
				If myCbo.Tag(i) = key_cd Then
					myCbo.SelectedIndex = i
					Exit For
				End If
			End If
		Next

	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'   年式コンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_model   , I ,   商品機種
	'   gds_type    , I ,   商品タイプ
	'   gds_color   , I ,   カラー
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function UK_makCboYear(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String, ByRef gds_type As String, ByRef gds_color As String) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim SQLCommand As String = "SELECT COUNT(gds_cd),gds_year "
		Dim orgValue As String = myCbo.Text
		Dim iRtn As Short
		
		'表示データを退避
		
		'カラーを選択-年式を絞り込む
		'SQL文
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種(空文字はNULLに読み替える)
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model) & " AND "
		
		'タイプ(空文字はNULLに読み替える)
		If gds_type = "" Then
			SQLCommand &= " gds_type IS NULL AND "
		Else
			SQLCommand = SQLCommand & " gds_type = " & ZZ00_Com.com_convSQL(gds_type) & " AND "
		End If
		
		'カラー(空文字はNULLに読み替える)
		If gds_color = "" Then
			SQLCommand &= " gds_clr IS NULL "
		Else
			SQLCommand = SQLCommand & " gds_clr = " & ZZ00_Com.com_convSQL(gds_color)
		End If
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_year"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   カラーコンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_model   , I ,   商品機種
	'   gds_type    , I ,   商品タイプ
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function UK_makCboClr(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String, ByRef gds_type As String) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim SQLCommand As String = "SELECT COUNT(gds_cd),gds_clr "
		Dim orgValue As String = myCbo.Text
		Dim iRtn As Short
		
		'表示データを退避
		
		'タイプを選択-カラーを絞り込む
		'SQL文
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model) & " AND "
		
		'タイプ(空文字はNULLに読み替える)
		If gds_type = "" Then
			SQLCommand &= " gds_type IS NULL "
		Else
			SQLCommand = SQLCommand & " gds_type = " & ZZ00_Com.com_convSQL(gds_type)
		End If
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_clr"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   タイプコンボを絞り込む
	'   メーカー、機種未入力時は当関数は実行しないこと
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_model   , I ,   商品機種
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function UK_makCboType(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer, ByRef gds_model As String) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim SQLCommand As String = "SELECT COUNT(gds_cd),gds_type "
		Dim orgValue As String = myCbo.Text
		Dim iRtn As Short
		
		'表示データを退避
		
		'機種を選択-タイプを絞り込む
		'SQL文
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd & " AND "
		
		'機種
		SQLCommand = SQLCommand & " gds_model = " & ZZ00_Com.com_convSQL(gds_model)
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_type"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   機種コンボを絞り込む
	'   メーカー未入力時は当関数は実行しないこと
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'   myCbo       , I ,   コンボ設定対象オブジェクト
	'   maker_cd    , I ,   メーカーコード
	'   gds_frmhed  , O ,   フレームナンバーHEAD
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'   2001/10/16  新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function UK_makCboModel(ByRef myCbo As Object, ByRef maker_cd As Integer, ByRef gds_typecd As Integer) As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラーをクリア
		
		Dim SQLCommand As String = "SELECT 1,gds_model "
		Dim orgValue As String = myCbo.Text
		Dim iRtn As Short
		
		'表示データを退避
		
		'機種を選択-タイプを絞り込む
		'SQL文
		SQLCommand &= " FROM MTB_GDSINF WHERE "
		
		'条件区を作成
		SQLCommand = SQLCommand & "maker_cd = " & maker_cd & " AND "
		SQLCommand = SQLCommand & "gds_typecd = " & gds_typecd
		
		'グループバイする
		SQLCommand &= " GROUP BY gds_model"
		
		'希望車のタイプ
		iRtn = ZZ00_Com.com_setComboData(SysDb, SQLCommand, myCbo, , False)
		
		'戻り値の判定
		If iRtn <> 0 Then
			Return FAILURE
		End If
		
		'退避データの設定
		myCbo.Text = orgValue
		
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   社内機種・社内タイプ・HES名取得処理
	'担当者
	'   吉川宣彦
	'パラメータ
	'   引数名       I/O    コメント
	'  ItemNm       , I ,   項目名
	'   戻り値      , O ,    0:成功 1：失敗
	'履歴
	'       新規作成    2001/10/23
	'---------------------------------------------------------------------------------------------------
	Private Function getHmInf() As Short
		
		Dim nRet As Short '処理結果コード
		Dim Cnt As Short 'カウンタ
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		Dim strSQL As String = "" 'SQL文格納領域
		Dim rs As ADODB.RecordSet '（共通）レコードセット作成処理で使用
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
		If Me.Enabled = False Then
			Return SUCCESS
		End If
		
		'検索前のキー項目の状態を退避しておく
        Wk_Kubun = drpData(0).Tag(drpData(0).SelectedIndex)
        Wk_Maker = drpData(2).Tag(drpData(2).SelectedIndex)
		Wk_Kishu = cboData(0).Text
		Wk_Type = cboData(1).Text
		Wk_Color = cboData(2).Text
		Wk_Year = cboData(3).Text
		
		'処理必要性判定
		If Before_Kubun = Wk_Kubun And Before_Maker = Wk_Maker And Before_Kishu = Wk_Kishu And Before_Type = Wk_Type And Before_Color = Wk_Color And Before_Year = Wk_Year Then
			Return SUCCESS
		End If
		
		'確認メッセージ出力必要性判定
		'確認メッセージ必要で初期化
		WkMsg = "HITSUYOU"
		'フレームナンバー活性時
		If imtxtData(4).Enabled = True Then
			'新中区分が新車の場合
			If optNewOld(0).Value = True Then
                If imtxtdata(1).Text = vbNullString And imtxtdata(2).Text = vbNullString And imtxtdata(3).Text = vbNullString And imtxtdata(4).Text = vbNullString And imtxtdata(6).Text = vbNullString And String.IsNullOrEmpty(imNumData(0).Value) And String.IsNullOrEmpty(imNumData(1).Value) And drpData(3).SelectedIndex = -1 And drpData(4).SelectedIndex = -1 And (String.IsNullOrEmpty(imNumData(2).Value) Or imNumData(2).Value = 0) And (String.IsNullOrEmpty(imNumData(8).Value) Or imNumData(8).Value = 0) Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
			Else
				'新中区分が中古車の場合
                If imtxtdata(1).Text = vbNullString And imtxtdata(2).Text = vbNullString And imtxtdata(3).Text = vbNullString And imtxtdata(4).Text = vbNullString And imtxtdata(6).Text = vbNullString And String.IsNullOrEmpty(imNumData(0).Value) And String.IsNullOrEmpty(imNumData(1).Value) And drpData(3).SelectedIndex = -1 And drpData(4).SelectedIndex = -1 Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
			End If
			'フレームナンバー非活性時
		Else
			'新中区分が新車の場合
			If optNewOld(0).Value = True Then
                If imtxtdata(1).Text = vbNullString And imtxtdata(2).Text = vbNullString And imtxtdata(3).Text = vbNullString And imtxtdata(6).Text = vbNullString And String.IsNullOrEmpty(imNumData(0).Value) And String.IsNullOrEmpty(imNumData(1).Value) And drpData(3).SelectedIndex = -1 And drpData(4).SelectedIndex = -1 And (String.IsNullOrEmpty(imNumData(2).Value) Or imNumData(2).Value = 0) And (String.IsNullOrEmpty(imNumData(8).Value) Or imNumData(8).Value = 0) Then
                    '確認メッセージ不要
                    WkMsg = "HUYOU"
                End If
			Else
				'新中区分が中古車の場合
                If imtxtdata(1).Text = vbNullString And imtxtdata(2).Text = vbNullString And imtxtdata(3).Text = vbNullString And imtxtdata(6).Text = vbNullString And String.IsNullOrEmpty(imNumData(0).Value) And String.IsNullOrEmpty(imNumData(1).Value) And drpData(3).SelectedIndex = -1 And drpData(4).SelectedIndex = -1 Then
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
		If cboData(3).Text = vbNullString Then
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
				If imtxtData(1).Text <> d_hmModel Then
					imtxtData(1).Text = d_hmModel
				End If
				
				'社内タイプ
				If IsNull6(rs.Fields("hm_type").Value) = True Then
					d_hmType = vbNullString
				Else
					d_hmType = rs.Fields("hm_type").Value
				End If
				If imtxtData(2).Text <> d_hmType Then
					imtxtData(2).Text = d_hmType
				End If
				
				'HES名
				If IsNull6(rs.Fields("hm_hes").Value) = True Then
					d_hmHes = vbNullString
				Else
					d_hmHes = rs.Fields("hm_hes").Value
				End If
				If imtxtData(3).Text <> d_hmHes Then
					imtxtData(3).Text = d_hmHes
				End If
				
				'フレームナンバーＨＥＡＤ
				'フレームナンバーの入力域が活性の場合のみ自動表示する
				If imtxtData(4).Enabled = True Then
					If IsNull6(rs.Fields("gds_frmhed").Value) = True Then
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
						d_FrmHed = imtxtData(4).Text
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
					Else
						d_FrmHed = rs.Fields("gds_frmhed").Value
					End If
					If imtxtData(4).Text <> d_FrmHed And imtxtData(4).Enabled = True Then
						imtxtData(4).Text = d_FrmHed
					End If
				End If
				
				'エンジンナンバーＨＥＡＤ
				If IsNull6(rs.Fields("gds_enghed").Value) = True Then
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
					d_EngHed = imtxtData(6).Text
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
				Else
					d_EngHed = rs.Fields("gds_enghed").Value
				End If
				If imtxtData(6).Text <> d_EngHed Then
					imtxtData(6).Text = d_EngHed
				End If
				
				'排気量
				If IsNull6(rs.Fields("gds_ted").Value) = True Then
                    If imNumData(0).Value Is Nothing Then
                        imNumData(0).Text = vbNullString
                    End If
				Else
                    If imNumData(0).Value Is Nothing Then
                        'modified yukuta start
                        imNumData(0).Value = CDec(rs.Fields("gds_ted").Value)
                    Else
                        '/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
                        If (imNumData(0).Value <> CDec(rs.Fields("gds_ted").Value)) And (CDec(rs.Fields("gds_ted").Value) <> 0) Then
                            '/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
                            imNumData(0).Value = CDec(rs.Fields("gds_ted").Value)
                        End If
                        'modified yukuta end
                    End If
				End If
				
				'自店カテゴリ
				'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
				If IsNull6(rs.Fields("store_ctgcd").Value) = False Then
					Call UK_seekCboItem(drpData(3), rs.Fields("store_ctgcd").Value, m_StrCtgcd)
				End If
				
				'カタログカテゴリ
				If IsNull6(rs.Fields("cat_ctgcd").Value) = False Then
					Call UK_seekCboItem(drpData(4), rs.Fields("cat_ctgcd").Value, m_ClgCtgcd)
				End If
				'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
				
				'新中区分に新車が選択されている場合のみ反映する項目
				If optNewOld(0).Value = True Then
					'基本仕切価格→仕入価格へ反映
					If IsNull6(rs.Fields("std_wsprc").Value) = True Then
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
						'' '                        d_StdWsPrc = 0
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
					Else
						d_StdWsPrc = rs.Fields("std_wsprc").Value
					End If
					If imnumData(2).Value <> d_StdWsPrc Then
						imnumData(2).Value = d_StdWsPrc
					End If
					'標準小売価格→標準小売価格に反映
					If IsNull6(rs.Fields("std_prc").Value) = True Then
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
						'' '                        d_StdPrc = 0
						'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
					Else
						d_StdPrc = rs.Fields("std_prc").Value
					End If
					If imnumData(8).Value <> d_StdPrc Then
						imnumData(8).Value = d_StdPrc
					End If
				Else
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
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
					imtxtData(1).Text = vbNullString
					'社内タイプ
					imtxtData(2).Text = vbNullString
					'HES名
					imtxtData(3).Text = vbNullString
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_S /////
					'/////修正 2004/01/09 江崎 Ver3.00 調整項目NoC31 対応_E /////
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

	'---------------------------------------------------------------------------------------------------
	'概要
	'   金額算出自動計算処理
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       新規作成    2001/10/20
	'---------------------------------------------------------------------------------------------------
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
		
		'画面抑止時は自動計算処理を行わない
		If Me.Enabled = False Then
			Exit Sub
		End If
		
		'画面上の仕入価格、仕切修正、加修費を変数に格納
        If Len6(imNumData(2).Text) = 0 Then
            BuyPrc = 0
        Else
            BuyPrc = imNumData(2).Value
        End If
		
        If Len6(imNumData(5).Text) = 0 Then
            ModPrc = 0
        Else
            ModPrc = imNumData(5).Value
        End If
		
        If Len6(imNumData(6).Text) = 0 Then
            AddRepPrc = 0
        Else
            AddRepPrc = imNumData(6).Value
        End If
		
		'消費税率を変数に格納
		TaxRate = gCsmTax / 100
		
		'/////修正 2002/11/28 橋本 Ver2.01 調整項目No111対応_S /////
		'仕入価格（税抜）、消費税の算出
		'税区分が「税込」の場合
		If optZei(1).Value = True Then
			
			'仕入価格（税抜）=仕入価格-仕切修正
			calc_NoTaxPrc = BuyPrc - ModPrc
			
			'消費税=（仕入価格-仕切修正）×税率（端数は切り捨て）
			calc_Tax = Fix((BuyPrc - ModPrc) * TaxRate)
			
			'税区分が「税込」の場合
		ElseIf optZei(0).Value = True Then
			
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
		
		'/////修正 2002/11/28 橋本 Ver2.01 調整項目No111対応_E /////
		
		'仕入管理画面への表示
		'変更のあった場合のみ画面表示を上書きする
		'消費税
        If imNumData(3).Value Is Nothing Then
            imNumData(3).Value = calc_Tax
        Else
            If imNumData(3).Value <> calc_Tax Then
                imNumData(3).Value = calc_Tax
            End If
        End If
		
		'仕入価格（税抜）
        If imNumData(4).Value Is Nothing Then
            imNumData(4).Value = calc_NoTaxPrc
        Else
            If imNumData(4).Value <> calc_NoTaxPrc Then
                imNumData(4).Value = calc_NoTaxPrc
            End If
        End If
		
		'仕入価格（商品原価）
        If imNumData(7).Value Is Nothing Then
            imNumData(7).Value = calc_GdsPrc
        Else
            If imNumData(7).Value <> calc_GdsPrc Then
                imNumData(7).Value = calc_GdsPrc
            End If
        End If
		
	End Sub

	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	' MODIFIED esaki
	Private Sub SSAT_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles SSAT.SelectedIndexChanged
		'TODO :Private Sub SSAT_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles SSAT.TabClick

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(SSAT.TabCount) - 1
			SSAT.TabPages(i).Image = hitosurk.My.Resources.Resources.bmp9004
		Next

		SSAT.SelectedTab.Image = hitosurk.My.Resources.Resources.bmp9007


	End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'---------------------------------------------------------------------------------------------------
	'概要
	'   画面上のコンボボックスのリフレッシュを行なう
	'担当者
	'   吉川宣彦
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       新規作成    2001/10/20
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
	
	'--------------------------------------
	'概要
	'自動表示実行確認処理
	'担当者
	'橋本真矢
	'ﾊﾟﾗﾒｰﾀ：ItemNm         ,I,変更された項目名
	'返り値：処理結果       SUCCESS（自動実行する）、FAILURE（自動実行しない）
	'履歴
	'       新規作成    2001/11/18
	'--------------------------------------
	Private Function chkAutDsp(ByRef ItemNm As String) As Short
		
		Dim MsgFlg As Short '確認メッセージを出力するか否か判定するフラグ
		Dim Cnt As Short 'カウンタ
		Dim nRet As Short '処理結果コード
		Dim RetErrBtn As Short 'メッセージボックスで押下されたボタン
		
		On Error Resume Next
		Err.Clear()
		
		MsgFlg = 0
		
		For Cnt = 1 To 6
			If Cnt <> 5 Then
				If imtxtData(Cnt).Text <> vbNullString Then
					MsgFlg = 1
					Exit For
				End If
			End If
		Next
		
		If MsgFlg = 0 Then
            If Not imNumData(0).Value Is Nothing Then
                MsgFlg = 1
            End If
		End If
		
		If MsgFlg = 0 Then
			For Cnt = 3 To 4
                If drpData(3).SelectedIndex <> -1 Then
                    MsgFlg = 1
                    Exit For
                End If
			Next
		End If
		
		If optNewOld(0).Value = True Then
			
			If MsgFlg = 0 Then
				If imnumData(2).Value <> 0 Then
					MsgFlg = 1
				End If
			End If
			
			If MsgFlg = 0 Then
				If imnumData(8).Value <> 0 Then
					MsgFlg = 1
				End If
			End If
			
		End If
		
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
	'       新規作成    2004/01/13　 江崎 Ver3.00 調整項目No300 対応
	'--------------------------------------
	Private Function chkRgtArea() As Short
		
		Dim nRet As Short '処理結果コード
		
		On Error Resume Next
		Err.Clear()
		
		chkRgtArea = GRETVAL_NG
		
		'登録番号（地区）レングスチェック
        ' MODIFIED sugisawa LenB6 -> GetEncoding()...GetByteCount
        If System.Text.Encoding.GetEncoding("Shift-Jis").GetByteCount(Trim(cboData(4).Text)) > 16 Then
            Return GRETVAL_CHKERR
        End If
		
		'登録番号（地区）登録チェック
		nRet = ZZ00_Com.com_setRgtArea(SysDb, cboData(4), Myhwnd)
		If nRet = GRETVAL_NG Then
			Exit Function
		ElseIf nRet = GRETVAL_CANCEL Then
			Return GRETVAL_CANCEL
		End If
		
		Return GRETVAL_OK
		
	End Function

	'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub SSResizer1_ResizeComplete() Handles SSResizer1.ResizeComplete
		
		On Error Resume Next
		Err.Clear()
		
		optSiire(0).Refresh()
		optSiire(1).Refresh()
		optSiire(2).Refresh()
		optNewOld(0).Refresh()
		optNewOld(1).Refresh()
		optShiiresaki(0).Refresh()
		optShiiresaki(1).Refresh()
		
	End Sub
	
	'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_S /////
	Private Sub imtxtData_Change(ByRef Index As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'************************************************************
		'*      テキスト項目に入力した文字がIME確定後に消えるバグの対応
		'************************************************************
		DoEvents6()
		imtxtData(Index).Refresh()
		
	End Sub
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_E /////
	
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_S /////
	Private Sub imtxtCustCd_Change() Handles imtxtCustCd.TextChanged

		' エラー抑止
		On Error Resume Next
		Err.Clear()

		If imtxtCustCd.Text <> vbNullString Then
			optShiiresaki(1).Value = True
			imtxtCust.Text = CStr(GetCstName(ByVal6(imtxtCustCd.Text)))
		Else
			imtxtCust.Text = vbNullString
		End If

	End Sub
	
	'/////追加 2004/01/15 江崎 Ver3.00 調整項目No109 対応_E /////

	Private Sub imnumData_000_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imnumData_000.LostFocus
		If imnumData_000.Text = "" Then
			imnumData_000.Value = Nothing
		End If
	End Sub

	Private Sub imnumData_001_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles imnumData_001.LostFocus
		If imnumData_001.Text = "" Then
			imnumData_001.Value = Nothing
		End If
	End Sub

End Class
