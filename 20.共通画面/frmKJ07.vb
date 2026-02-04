' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmKJ07

	'--------------------------------------
	' 概要
	' お客様保有者情報の設定を行う。
	' 担当者
	' 小岩  貴志
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴
	'         2001/08/24 新規作成
	'--------------------------------------
	
	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Private mObjRec As ADODB.RecordSet 'ＡＤＯレコードセット（システム）
	Private mObjTmpRec As ADODB.RecordSet 'ＡＤＯレコードセット（作業用）
	Private mStrSQL As String = "" 'ＳＱＬ文
	Private mCstLast_Update As String = "" 'お客様基本最終更新日付
	Private mHSTLast_Update As String = "" '所有者履歴最終更新日付
	Private mNOW_Update As String = "" 'ＴＢＬ更新時の最終更新日付
	Private mImagePath As String = "" '写真ファイル格納パス
	Private mWk_Path As String = "" 'ワークファイル格納パス
	Private mCtg_CD() As String 'カタログテゴリコード
	Private mJtnCtg_CD() As String '自店カテゴリコード
	Private mCst_fstname1 As String = "" 'お客様名（性）
	Private mCst_lstname1 As String = "" 'お客様名（名）
	Private mBeforeComboData As String = ""
	Private mBeforeCellData As String = ""
	Private mDisplayItem(42) As Object '初期表示時画面情報
	Private mDeletedGridData As Collection

	Private kizon_flg As String = "" '既存データがＤＢにある場合はこのフラグにyesがはいる
	
	Private m_ComboData As String = "" 'コンボボックス絞込み時退避用（汎用）
	
	Private Const Form_Id As String = "KJ07"
	'フォームＩＤ
	
    Private Const KANACHG As Integer = 1
	'ＩＭＥ制御（全角かな変換あり）
    Private Const KANANOTCHG As Integer = 2
	'ＩＭＥ制御（全角かな変換なし）
    Private Const NUMALP As Integer = 3
	'ＩＭＥ制御（半角英数変換なし）
	
	Private mFrm_id As Integer '表示フォームハンドル
	
	Private Before_Kubun As String = ""
	Private Before_Maker As String = ""
	Private Before_Kishu As String = ""
	Private Before_Type As String = ""
	Private Before_Color As String = ""
	Private Before_Year As String = ""

    'modified yukuta start
    '画面サイズの保持
    Private lngBeforeScreenSizeWidth As Long
    Private lngBeforeWindowState As Integer
    'modified yukuta end

    ' Modified yukuta Start
	Private cboBox As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
	Private cboBoxD As New System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox)
	' Modified yukuta End
	' MODIFIED tada
	Public imText As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)
    Public imNum As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber)
    Public imdate As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate)

    'modified yukuta start
    Dim strFrmHead_upd As String = ""   '登録済みフレームHEADの不正文字除去後の文字列
    Dim strFrmNo_upd As String = ""     '登録済みフレームナンバーの不正文字除去後の文字列
    'modified yukuta end

    '--------------------------------------
    '概要
    '   コンボボックステキスト変更時
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   Index           , I , コントロール配列の番号
    '戻り値
    '   なし
    '履歴
    '   新規作成    2001/10/20
    '--------------------------------------
	Private Sub cboBox_ChangeText(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
		
		If Index = 11 Then '排気量の場合
			With cboBox(Index)
				Pos = .SelectionStart
				.Text = PickUpChr(StrConv6(.Text, VBA.VbStrConv.vbNarrow), "1234567890", Pos) '入力されたデータより数字のみを摘出する
				.SelectionStart = Pos
			End With
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス移動時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBox_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)
		
		On Error Resume Next
		
		If mBeforeComboData = cboBox(Index).SelectedIndex Then
			Exit Sub
		End If
		
		'コンボボックス絞込み関数をCall
		Select Case Index
			Case 4
				Call SqueezeCmb(5)
			Case 5
				Call SqueezeCmb(6)
			Case 6
				Call SqueezeCmb(7)
			Case 7
				'Call SqueezeCmb(7)
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス取得時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBox_GotFocus(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		mBeforeComboData = cboBox(Index).SelectedIndex
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス喪失時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBox_LostFocus(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		If Index <> 4 And Index <> 5 And Index <> 6 And Index <> 7 Then
			Exit Sub
		End If
		
        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)

		'商品情報取得関数をCall
		'If (Me.ActiveControl IsNot cboBoxD(0)) And (Me.ActiveControl IsNot cboBoxD(1)) And (Me.ActiveControl IsNot cboBox(4)) And (Me.ActiveControl IsNot cboBox(5)) And (Me.ActiveControl IsNot cboBox(6)) And (Me.ActiveControl IsNot cboBox(7)) And (Me.ActiveControl IsNot cmdClose) Then
			Call Gds_Value_Get()
		'End If
        'modified yuktua end

	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス移動時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBoxD_FocusMove(ByRef Index As Short, ByRef Cancel As Boolean)
		
		On Error Resume Next
		
		If mBeforeComboData = cboBoxD(Index).SelectedIndex Then
			Exit Sub
		End If
		
		'コンボボックス絞込み関数をCall
		Select Case Index
			Case 0, 1
				Call SqueezeCmb(4)
		End Select
		
	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス取得時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBoxD_GotFocus(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		mBeforeComboData = cboBoxD(Index).SelectedIndex
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		Err.Clear()
		
	End Sub

	'--------------------------------------
	'概要
	'  コンボボックスフォーカス喪失時
	'担当者
	'   橋本  真矢
	'ﾊﾟﾗﾒｰﾀ
	'引数名     [I/O]     引数型      コメント
	'   無し
	'戻り値
	'   無し
	'履歴
	'           2001/09/21          新規作成
	'--------------------------------------
	Private Sub cboBoxD_LostFocus(ByRef Index As Short)
		
		Err.Clear()
		On Error Resume Next
		
		If Index <> 0 And Index <> 1 Then
			Exit Sub
		End If
		
        'modified yukuta start
        'Me.ActiveControlの取得値がTab移動時と他コントロールのクリックによる移動とで
        '異なるためコメント化(レスポンスに影響ないことが前提)

		'商品情報取得関数をCall
		'If (Me.ActiveControl IsNot cboBoxD(0)) And (Me.ActiveControl IsNot cboBoxD(1)) And (Me.ActiveControl IsNot cboBox(4)) And (Me.ActiveControl IsNot cboBox(5)) And (Me.ActiveControl IsNot cboBox(6)) And (Me.ActiveControl IsNot cboBox(7)) And (Me.ActiveControl IsNot cmdClose) Then
			Call Gds_Value_Get()
		'End If
		'modified yukuta end
		
	End Sub

	'-------------------------------------
	' 概要          閉じるボタンクリックイベント
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/24
	'-------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		Unload6(Me)
		
	End Sub

	'-------------------------------------
	' 概要          商品選択ボタンクリック
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/05
	'-------------------------------------
	Private Sub cmdCstSel_Click() Handles cmdCstSel.Click
		
		Dim iRtn As Short 'リターンコード
		Dim PshBtn As Short
		Dim sGds_typeCD As String = "" '商品区分コード
		Dim sGds_Kind As String = "" '商品機種
		Dim sGds_Color As String = "" 'カラー
		Dim sGds_Group As String = "" 'タイプ
		Dim sGds_Mdy As String = "" '年式
		Dim sMaker_CD As String = "" 'メーカーコード
		Dim sGds_Ted As String = "" '排気量
		
		Dim o_Syohin_cd As String = "" '商品コード
		Dim ClassOBJ As Sh05001 'クラスオブジェクト
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'商品区分コードパラメータ設定
		If cboBoxD(0).Text <> "" Then
			sGds_typeCD = cboBoxD(0).Tag(cboBoxD(0).SelectedIndex)
		Else
			sGds_typeCD = ""
		End If

        '商品機種
		If cboBox(4).Text = "" Then
			sGds_Kind = ""
		Else
			sGds_Kind = Trim(cboBox(4).Text)
		End If
		
		'カラー
		If cboBox(6).Text = "" Then
			sGds_Color = ""
		Else
			sGds_Color = Trim(cboBox(6).Text)
		End If
		
		'タイプ
		If cboBox(5).Text = "" Then
			sGds_Group = ""
		Else
			sGds_Group = Trim(cboBox(5).Text)
		End If
		
		'年式
		If cboBox(7).Text = "" Then
			sGds_Mdy = ""
		Else
			sGds_Mdy = Trim(cboBox(7).Text)
		End If
		
		'メーカーコードパラメータ設定
		If cboBoxD(1).Text <> "" Then
			sMaker_CD = cboBoxD(1).Tag(cboBoxD(1).SelectedIndex)
		Else
			sMaker_CD = ""
		End If
		
		'排気量
		If imNum(2).Value Is Nothing Then
			sGds_Ted = ""
		Else
			sGds_Ted = CStr(imNum(2).Value)
		End If
		
		'共通関数クラスオブジェクトの設定
		ClassOBJ = New Sh05001()
		
		iRtn = ClassOBJ.SH05_FormOpen(ZZ00_Com, gdbSysConnection, gdbTmpConnection, Form_Id, sGds_typeCD, sGds_Kind, sGds_Color, sGds_Group, sGds_Mdy, sMaker_CD, sGds_Ted)
		o_Syohin_cd = ClassOBJ.o_Syohin_cd
		
		gErrNum = SUCCESS
		
		If iRtn <> SUCCESS Then
			gErrNum = FAILURE
			Unload6(Me)
			Exit Sub
		End If
		
		ClassOBJ = Nothing
		
		'商品選択画面から遷移処理
		If o_Syohin_cd <> "" Then
			iRtn = Get_SYOUHIN_DATA(o_Syohin_cd)
		End If
		
	End Sub

    '-------------------------------------
    ' 概要          車両情報削除ボタンクリック
    ' 担当者        小岩  貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/04
    '-------------------------------------
	Private Sub cmdDel_Click() Handles cmdDel.Click
		
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		'抑止制御開始
		Me.Enabled = False
		
		'削除確認メッセージ表示
		ZZ00_Com.com_showMessage("KJ07Q06", mFrm_id, iRtn)
		
        'modified yukuta start
        'Ver4.12以前の記号入りフレームワーク対応(不正文字含む文字列をセット)
        If gStrGds_FrmH <> "" And gStrGds_FrmN <> "" Then
            imText(1).Text = gStrGds_FrmH 'フレームＨＡＥＤ
            imText(2).Text = gStrGds_FrmN 'フレームナンバー
        End If
        'modified yukuta end

        If iRtn = MsgBoxResult.Ok Then
            'ＯＫの時

            'オーダチェック
            If Order_Check() = False Then
                Me.Enabled = True '抑止制御終了
                Exit Sub
            End If
            '最終更新日時チェック
            If Last_Update_Check() = False Then
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If

            'トランザクション開始
            gdbSysConnection.BeginTrans()

            '修理履歴システムデータベース更新処理
            If Htb_Gdshst_Insert() = False Then
                gdbSysConnection.RollbackTrans() 'トランザクションをロールバックする
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If

            '所有者履歴更新処理
            If Hst_Ownhst_Update(ByVal6(imText(0).Text), 1) = False Then
                gdbSysConnection.RollbackTrans() 'トランザクションをロールバックする
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If

            '車両情報削除処理
            If Ttb_Gdsinf_Delete() = False Then
                gdbSysConnection.RollbackTrans() 'トランザクションをロールバックする
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If

            'お客様基本情報更新処理
            If Ttb_Cststd_Update() = False Then
                gdbSysConnection.RollbackTrans() 'トランザクションをロールバックする
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If

            '******< 2009/03/02 持田-START (VER5.0 1.APE連携対応) >******
            iRtn = updWrrID(-1)
            If iRtn = FAILURE Then
                gdbSysConnection.RollbackTrans() 'トランザクションをロールバックする
                Me.Enabled = True '抑止制御終了
                Call set_ContNotUse() '閉じるボタン以外のｺﾝﾄﾛｰﾙ抑止処理
                Exit Sub
            End If
            '******< 2009/03/02 持田-E N D (VER5.0 1.APE連携対応) >******

            'トランザクションをコミットする
            gdbSysConnection.CommitTrans()
            gStrGds_FrmH = ""
            gStrGds_FrmN = ""
            'メッセージ表示
            Call ZZ00_Com.com_showMessage("K000I32", mFrm_id, iRtn, "保有車情報")
            '「閉じる」ボタン以外を抑止
            Call set_ContNotUse()
            Unload6(Me)
        Else
            'modified yukuta start
            If strFrmHead_upd <> "" And strFrmNo_upd <> "" Then
                'Ver4.12以前の記号入りフレームワーク対応(不正文字抜きに戻す)
                imText(1).Text = strFrmHead_upd 'フレームＨＡＥＤ
                imText(2).Text = strFrmNo_upd   'フレームナンバー
            End If
            'modified yukuta end
        End If

        '抑止制御解除
        Me.Enabled = True

    End Sub

	'--------------------------------------
	'概要
	'   削除ボタンクリックイベント
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdDeletePicture_Click() Handles cmdDeletePicture.Click
		
		Dim Ret As Short
		Dim iRtn As Short
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		Ret = ZZ00_Com.com_showMessage("K000Q35", Me.hWnd, iRtn)
		If iRtn = MsgBoxResult.No Then
			Me.Enabled = True
			'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
			'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			Exit Sub
		End If
		
		imgPhoto.Picture = LoadPicture6()
		imgPhoto.Tag = ""
		
		cmdDeletePicture.Enabled = False
		
		Me.Enabled = True
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
	End Sub

	'--------------------------------------
	'概要
	'   削除ボタンクリックイベント
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdGrddel_Click() Handles cmdGrddel.Click
		
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		'画面抑止開始
		Me.Enabled = False
		
		'削除確認メッセージ
		ZZ00_Com.com_showMessage("KJ07Q20", mFrm_id, iRtn, "", "", "", "", "")
		
		If iRtn = MsgBoxResult.Ok Then
			With grdRireki
				'手動設定履歴の場合、削除する
				If .TextMatrix(.Row, 11) = "0" Then
                    mDeletedGridData.Add(.Cell(VSFlex7.CellPropertySettings.flexcpText, .Row, 0, .Row, .Cols - 1))
					'データを削除する
					.RemoveItem(.Row)
					
					If .Rows - 1 < 1 Then
						cmdGrddel.Enabled = False '削除ボタンを非活性化
					End If
					
					If Err.Number <> 0 Then
						'エラーメッセージ表示
						ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "cmdGrddel_Click", CStr(Err.Number), "修理履歴削除", "")
						'画面抑止終了
						Me.Enabled = True
						Exit Sub
					End If
					
					Call Set_DbgridData() 'グリッド項目設定
				Else
					'自動設定履歴の場合、エラーメッセージを表示する
					ZZ00_Com.com_showMessage("KJ07E17", mFrm_id, iRtn, "", "", "", "", "")
					'画面抑止終了
					Me.Enabled = True
					Exit Sub
				End If
			End With
		End If
		
		'画面抑止終了
		Me.Enabled = True
		
		'グリッドにフォーカスをあてる
		grdRireki.SetFocus()
		
	End Sub

	'--------------------------------------
	'概要
	'   追加ボタンクリックイベント
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdGrdreg_Click() Handles cmdGrdreg.Click
		
		Dim iRtn As Short 'リターンコード
		Dim wk_RirekiCntNo As Integer '仮履歴通番
		Dim AdoRec As ADODB.RecordSet 'レコードセット
		Dim strNewRec As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		grdRireki.Redraw = VSFlex7.RedrawSettings.flexRDNone
		DoEvents6()
		With grdRireki
			strNewRec = ""
			strNewRec = strNewRec & Format6(Today, "yyyy/mm/dd") & ControlChars.Tab '履歴日付
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '走行距離
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '区分
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '内容
			strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ご商談番号
			strNewRec = strNewRec & vbNullString & ControlChars.Tab 'ステータス
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '車両履歴番号
			strNewRec = strNewRec & imText(1).Text & ControlChars.Tab 'フレームナンバーHEAD
			strNewRec = strNewRec & imText(2).Text & ControlChars.Tab 'フレームナンバー
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '商品機種タイプ名
			strNewRec = strNewRec & "1" & ControlChars.Tab '履歴区分コード(「修理」固定）
			strNewRec = strNewRec & "0" & ControlChars.Tab '登録区分コード（「手動」固定）
			strNewRec = strNewRec & "0" & ControlChars.Tab '削除フラグ（０固定）
			strNewRec = strNewRec & vbNullString & ControlChars.Tab '更新日付（まだ設定しない）
			
			.AddItem(strNewRec, 1)
			.Row = 1
			.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsNew
			
			.ColSort(0) = VSFlex7.SortSettings.flexSortNumericDescending
            .ColSort(1) = VSFlex7.SortSettings.flexSortNumericDescending

			If Err.Number <> 0 Then
				'エラーメッセージ表示
				ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "cmdGrdreg_Click", CStr(Err.Number), "修理履歴追加", "")
				'修理履歴グリッドのレコードセットをクローズする
				mObjTmpRec.Close()
				grdRireki.Redraw = VSFlex7.RedrawSettings.flexRDDirect
				Me.Enabled = True
				mObjTmpRec = Nothing
				Exit Sub
			End If
			
			'グリッド項目設定
			Call Set_DbgridData()
			grdRireki.Redraw = VSFlex7.RedrawSettings.flexRDDirect
			
		End With
		
		'削除ボタン抑止解除
		cmdGrddel.Enabled = True
		
		Me.Enabled = True
		grdRireki.SetFocus()
		
	End Sub

	'-------------------------------------
	' 概要          ハードコピーボタンクリックイベント
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/24
	'-------------------------------------
	Private Sub cmdHardCpy_Click() Handles cmdHardCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'画面ハードコピー処理（共通）
		ZZ00_Com.com_prtScreenImage()
		
	End Sub

	'--------------------------------------
	'概要
	'   拡大ボタンクリックイベント
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdLarge_Click() Handles cmdLarge.Click
		
		On Error Resume Next
		Err.Clear()
		
		cboBox(19).Focus()
		
		frmKJ07_Picture.Show(VBRUN.FormShowConstants.vbModal)
		
	End Sub

	'-------------------------------------
	' 概要          登録ボタンクリック
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/29
	'-------------------------------------
	Private Sub cmdReg_Click() Handles cmdReg.Click
		
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		'既存フラグの初期化
		kizon_flg = ""
		
		iRtn = Gds_Value_Get()
		If iRtn <> SUCCESS Then
			Exit Sub
		End If
		
		'Formの抑止を開始
		Me.Enabled = False

        'modified yukuta start
        If gStrGds_FrmH <> "" And gStrGds_FrmN <> "" Then
            'Ver4.12以前の記号入りフレームワーク対応(不正文字含む文字列をセット)
            imText(1).Text = gStrGds_FrmH 'フレームＨＡＥＤ
            imText(2).Text = gStrGds_FrmN 'フレームナンバー
        End If
        'modified yukuta end

        '入力項目チェック処理の呼出
        If InputCheck() Then

            'チェックＯＫの場合、登録確認メッセージを表示
            ZZ00_Com.com_showMessage("KJ07Q05", mFrm_id, iRtn, "", "", "", "", "")
            'ＯＫの時
            If iRtn = MsgBoxResult.Cancel Then
                'modified yukuta start
                If gStrGds_FrmH <> "" And gStrGds_FrmN <> "" Then
                    'Ver4.12以前の記号入りフレームワーク対応(不正文字抜きに戻す)
                    imText(1).Text = strFrmHead_upd 'フレームＨＡＥＤ
                    imText(2).Text = strFrmNo_upd   'フレームナンバー
                End If
                'modified yukuta end

                '抑止制御解除
                Me.Enabled = True
                Exit Sub
            ElseIf iRtn = MsgBoxResult.Ok Then
                'トランザクションの開始
                gdbSysConnection.BeginTrans()
                '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_S /////
                '登録番号（地区）登録チェック(修理車)
                iRtn = ZZ00_Com.com_setRgtArea(gdbSysConnection, cboBox(20), Me.hWnd)
                If iRtn = GRETVAL_NG Then
                    gdbSysConnection.RollbackTrans()
                    '抑止制御解除
                    Me.Enabled = True
                    Call set_ContNotUse()
                    Exit Sub
                ElseIf iRtn = GRETVAL_CANCEL Then
                    gdbSysConnection.RollbackTrans()
                    '抑止制御解除
                    Me.Enabled = True
                    '**** << 2004/01/15 NAGAI-EDIT-START (VER 3.00) >> ****
                    ' MODIFIED esaki
                    ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(1)
                    cboBox(20).Focus()
                    '**** << 2004/01/15 NAGAI-EDIT-E N D (VER 3.00) >> ****
                    Exit Sub
                End If
                '/////修正 2004/01/13 江崎 Ver3.00 調整項目No300 対応_E /////

                'お客様基本情報更新処理（新規／詳細時）
                If Ttb_Cststd_Update() = False Then
                    '異常終了
                    gdbSysConnection.RollbackTrans()
                    '抑止制御解除
                    Me.Enabled = True
                    Exit Sub
                End If

                '新規登録／更新 判定処理を呼び出す
                If InUp_Hantei() = False Then
                    '異常終了
                    gdbSysConnection.RollbackTrans()
                    '抑止制御解除
                    Me.Enabled = True
                    Exit Sub
                End If

                '******< 2009/03/02 持田-START (VER5.0 1.APE連携対応) >******
                If regWrrId() = False Then
                    '異常終了
                    gdbSysConnection.RollbackTrans()
                    '抑止制御解除
                    Me.Enabled = True
                    Exit Sub
                End If
                '******< 2009/03/02 持田-E N D (VER5.0 1.APE連携対応) >******

                '正常終了
                gdbSysConnection.CommitTrans()

                'グローバル変数に登録済みﾌﾚｰﾑﾅﾝﾊﾞｰをセット
                gStrGds_FrmH = imText(1).Text
                gStrGds_FrmN = imText(2).Text

                '画面の再表示
                '画面項目設定処理を呼び出す（入力項目部分の再表示）
                If Set_FormData() = False Then
                    '抑止制御解除
                    Me.Enabled = True
                    Exit Sub
                End If

                'グリッドコントロール項目設定処理を呼び出す
                '既存データを新規登録した場合の処理
                If kizon_flg = "yes" Then
                    If Set_Dbgrid_Recordset() = False Then
                        '抑止制御解除
                        Me.Enabled = True
                        Exit Sub
                    End If
                Else
                    '新規ＩＮＳＥＲＴで登録した場合の処理
                    Call Set_DbgridData()
                    If Err.Number <> 0 Then
                        '抑止制御解除
                        Me.Enabled = True
                        Exit Sub
                    End If
                End If

                '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

                '画面項目初期化処理を呼び出す
                If Set_KJ07_FormInit() = False Then
                    Me.Enabled = True
                    Call set_ContNotUse()
                    Exit Sub
                End If

                '入力変更フラグを変更なしで初期化
                Call PushDisplayItem()

                '登録しましたメッセージの表示
                Call ZZ00_Com.com_showMessage("K000I31", mFrm_id, iRtn, "保有車情報")
            End If
        End If

        'modified yukuta start
        'Ver4.12以前の記号入りフレームワーク対応(不正文字抜きに戻す)
        If strFrmHead_upd <> "" And strFrmNo_upd <> "" Then
            imText(1).Text = strFrmHead_upd 'フレームＨＡＥＤ
            imText(2).Text = strFrmNo_upd   'フレームナンバー
        End If
        'modified yukuta end

        '抑止制御解除
        Me.Enabled = True

    End Sub

	'--------------------------------------
	'概要
	'   参照ボタンクリックイベント
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub cmdSelect_Click() Handles cmdSelect.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short
		Dim PshBtn As Short
		
		On Error GoTo ErrHandler
		
		Me.Enabled = False
		
		'CancelError プロパティをTrueに設定します。
		comDialog.CancelError = True
		
		'Flags プロパティを設定します。
		comDialog.Flags = MSComDlg.FileOpenConstants.cdlOFNHideReadOnly
		
		'リスト ボックスに表示されるフィルタを設定します。
		comDialog.Filter = "画像ファイル (すべて)||"
		
		'[ファイルを開く] ダイアログ ボックスを表示します。
		comDialog.ShowOpen()
		
		'TEMPフォルダの存在チェック（ない場合は作成する）
		If Dir6(mWk_Path, FileAttribute.Directory) = "" Then
			MkDir((mWk_Path))
		End If
		
		'メッセージ出力必要性判定処理
		PshBtn = MsgBoxResult.No
		If GetPictureHandle6(imgPhoto.Picture) = 0 Or UCase(imgPhoto.Tag) = UCase(comDialog.FileName) Then
			PshBtn = MsgBoxResult.Yes
		End If
		
		'TEMPファイルのコピー
		FileCopy(comDialog.FileName, mWk_Path & "\TempGds")
		
		'画像はTempのものを表示（コピーしたファイルを表示）
		imgPhoto.Picture = LoadPicture6(mWk_Path & "\TempGds")
		imgPhoto.Tag = comDialog.FileName
		
		cmdDeletePicture.Enabled = True
		
ErrHandler:
		
		Me.Enabled = True
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'' '    imDate(8).SetFocus
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

    End Sub

    Private Sub frmKJ07_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end
    End Sub

	'--------------------------------------
	' 概要          フォームロード処理
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/24
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		' Modified yukuta Start
		Me.cboBoxD.Add(cboBoxD_000)
		Me.cboBoxD.Add(cboBoxD_001)
		Me.cboBoxD.Add(cboBoxD_002)
		Me.cboBoxD.Add(cboBoxD_003)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(Nothing)
		Me.cboBoxD.Add(cboBoxD_013)
		Me.cboBoxD.Add(cboBoxD_014)
		Me.cboBoxD.Add(cboBoxD_015)

		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(cboBox_004)
		Me.cboBox.Add(cboBox_005)
		Me.cboBox.Add(cboBox_006)
		Me.cboBox.Add(cboBox_007)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(Nothing)
		Me.cboBox.Add(cboBox_016)
		Me.cboBox.Add(cboBox_017)
		Me.cboBox.Add(cboBox_018)
		Me.cboBox.Add(cboBox_019)
		Me.cboBox.Add(cboBox_020)
		' Modified yukuta End

        ZZ00_Com.hitoscom_CombboxList_Changetext_register(cboBox, New hitoscom.Common.hitoscom_CombboxList_Changetext_vb6(AddressOf Me.cboBox_ChangeText))
        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cboBox, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboBox_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(cboBox, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboBox_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(cboBox, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboBox_LostFocus))

        ZZ00_Com.hitoscom_CombboxList_Focusmove_register(cboBoxD, New hitoscom.Common.hitoscom_CombboxList_Focusmove_vb6(AddressOf Me.cboBoxD_FocusMove))
        ZZ00_Com.hitoscom_CombboxList_Gotfocus_register(cboBoxD, New hitoscom.Common.hitoscom_CombboxList_Gotfocus_vb6(AddressOf Me.cboBoxD_GotFocus))
        ZZ00_Com.hitoscom_CombboxList_Lostfocus_register(cboBoxD, New hitoscom.Common.hitoscom_CombboxList_Lostfocus_vb6(AddressOf Me.cboBoxD_LostFocus))

		' MODIFIED tada start
		Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {imText_000, imText_001, imText_002, imText_003, imText_004, imText_005, imText_006, imText_007, imText_008, imText_009, imText_010, imText_011, imText_012, imText_013, imText_014, imText_015}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            imText.Add(cb)
        Next
        'キー入力イベント登録(imtxt)
        ZZ00_com.hitoscom_GcTextBoxList_Change_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Change_vb6(AddressOf Me.imText_Change))
        'ZZ00_com.hitoscom_GcTextBoxList_Gotfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Gotfocus_vb6(AddressOf Me.imText_GotFocus))
        'ZZ00_com.hitoscom_GcTextBoxList_Lostfocus_register(imText, New hitoscom.Common.hitoscom_GcTextBoxList_Lostfocus_vb6(AddressOf Me.imText_LostFocus))
		' MODIFIED tada end

		Dim arrayN As GrapeCity.Win.Editors.GcNumber() = {imNum_000, imNum_001, imNum_002}
		For Each cb As GrapeCity.Win.Editors.GcNumber In arrayN
			imNum.Add(cb)
		Next

		Dim arrayD As GrapeCity.Win.Editors.GcDate() = {imDate_000, imDate_001, imDate_002, imDate_003, imDate_004, imDate_005, imDate_006, imDate_007, imDate_008, imDate_009, imDate_010}
		For Each cd As GrapeCity.Win.Editors.GcDate In arrayD
			imdate.Add(cd)
		Next
		'キー入力イベント登録(imDate)
		ZZ00_Com.hitoscom_GcDateList_KeyPress_register(imdate, New hitoscom.Common.hitoscom_GcDateList_KeyPress_vb6(AddressOf Me.imDate_KeyPress))
		ZZ00_Com.hitoscom_GcDateList_Change_register(imdate, New hitoscom.Common.hitoscom_GcDateList_Change_vb6(AddressOf Me.imDate_Change))
		'ZZ00_Com.hitoscom_GcDateList_Lostfocus_register(imdate, New hitoscom.Common.hitoscom_GcDateList_Lostfocus_vb6(AddressOf Me.imDate_Lostfocus))

		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim iRtn As Short 'リターンコード
		Dim strSQL As String = "" 'ＳＱＬ文
        Dim AdoCom As ADODB.Command 'コマンド
		Dim AdoRec As ADODB.RecordSet 'レコードセット
		Dim ctlControl As Object = Nothing
        'modified yukuta
        Dim shtWork As Short

		mFrm_id = Me.hWnd 'フォームハンドル取得

        'modified yukuta start
        ''**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        ''****************************************
        ''*     フォームの表示状態
        ''****************************************
        'Me.WindowState = ZZ00_Com.com_GetWindowState(Form_Id)
        ''**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
        'modified yukuta end

        'modified yukuta start
        '登録済みフレームナンバーの不正文字チェック
        shtWork = ZZ00_Com.com_chkFrmNo(gStrGds_FrmH, gStrGds_FrmN, strFrmHead_upd, strFrmNo_upd)
        '不正文字が見つかった場合
        If shtWork = 2 Then
            ZZ00_Com.com_showMessage("KJ07I32", Me.hWnd, iRtn, gStrGds_FrmH & "-" & gStrGds_FrmN, strFrmHead_upd & "-" & strFrmNo_upd, "フレームナンバーの確認", CStr(Err.Number))
        End If

        '既存フレームナンバー表示時はフォーマットを変更(Ver4.12以前のデータ対応)
        If gStrGds_FrmH = "" Or gStrGds_FrmN = "" Then
            imText(1).Format = "A9"
            imText(2).Format = "A9"
            imText(1).Text = ""     'フレームＨＡＥＤ
            imText(2).Text = ""     'フレームナンバー
        Else
            imText(1).Format = ""
            imText(2).Format = ""
            imText(1).Text = strFrmHead_upd     'フレームＨＡＥＤ
            imText(2).Text = strFrmNo_upd       'フレームナンバー
        End If
        'modified yukuta end

        'パラメータを画面に表示する
        imText(0).Text = gStrCst_cd 'お客様コード   
        'modified yukuta start
        'imText(1).Text = gStrGds_FrmH 'フレームＨＡＥＤ
        'imText(2).Text = gStrGds_FrmN 'フレームナンバー
        'modified yukuta end
        imText(14).Text = GetCstName(gStrCst_cd) 'お客様名

        If gStrGds_FrmH <> "" And gStrGds_FrmN <> "" Then
            lblMidashi.Caption = "【保有車情報更新】"
        End If

        '画像取得
        Me.ClipControls = False

        'システムＤＢのパスをレジストリより取得し、画像データのパスを設定
        mImagePath = ZZ00_Com.Get_Key_Value("PATH_SYSMDB")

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
        If Dir6(mWk_Path & "\TempGds", FileAttribute.Normal) <> "" Then
            Kill((mWk_Path & "\TempGds"))
        End If

        '画像の設定
        imgHonda.Picture = ZZ00_Com.com_getPicture(9000) 'HONDAロゴ
        imgMaru.Picture = ZZ00_Com.com_getPicture(9004) '機能説明丸印
        Err.Clear()

        'コマンドボタンの設定
        Call ZZ00_Com.com_initSSCommand(cmdGrdreg, 3001, "修正履歴を追加します。") '修正履歴追加ボタン
        Call ZZ00_Com.com_initSSCommand(cmdGrddel, 3002, "修正履歴を削除します。") '修正履歴削除ボタン
        Call ZZ00_Com.com_initSSCommand(cmdHardCpy, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
        Call ZZ00_Com.com_initSSCommand(cmdCstSel, 3006, "商品の選択を行います。") '商品選択ボタン
        Call ZZ00_Com.com_initSSCommand(cmdSelect, 3009, "登録する写真を選択します。") '写真参照ボタン
        Call ZZ00_Com.com_initSSCommand(cmdDeletePicture, 3020, "表示中の写真を取消します。") '写真削除ボタン
        Call ZZ00_Com.com_initSSCommand(cmdLarge, 3102, "写真を拡大して表示します。") '写真拡大ボタン
        Call ZZ00_Com.com_initSSCommand(cmdReg, 107, "車両情報を登録します。") '車両情報登録ボタン
        Call ZZ00_Com.com_initSSCommand(cmdDel, 108, "車両情報を削除します。") '車両情報削除ボタン
        Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "保有車情報設定を終了します。") '閉じるボタン
        Call ZZ00_Com.com_initSSCommand(cmdRePreview, 3031, "指定された期間の履歴を再表示します。")
        Err.Clear()
        '休日の設定
        For Each ctlControl In Me.Controls6
            If TypeOf ctlControl Is DATE60_WPOCX.VB6imDate Then
                ctlControl.Calendar.Holidays = ""
            End If
        Next

        'グリッド初期化（共通）
        ZZ00_Com.com_initFlexGrid(grdRireki, 14, 1, 0, 1)

        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W02", 0, iRtn, Form_Id, "Form_Load.com_initTDBG", CStr(Err.Number))
            Call set_ContNotUse()
            Exit Sub
        End If

        '画面項目初期化処理を呼び出す
        If Set_KJ07_FormInit() = False Then
            Call set_ContNotUse()
            Exit Sub
        End If

        Call Combo_Size(Me)

        Call PushDisplayItem()

        'modified yukuta start
        '画面サイズの保持
        lngBeforeScreenSizeWidth = Me.ClientSize.Width

        '****************************************
        '*     フォームの表示状態
        '****************************************
        Me.WindowState = ZZ00_Com.com_GetWindowState(Form_Id)
        'modified yukuta end

        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

        '/////追加 2004/01/14 江崎 Ver3.00 対応_S /////
        Call Combo_Size(Me)
        '/////追加 2004/01/14 江崎 Ver3.00 対応_E /////

        ssatHoldCar.SelectedIndex = 0

        'modified yukuta start
        'IME制御（ＩＭＥが「無変換」になるのを防ぐための処理）
        Call ZZ00_Com.com_ChangeImeMode(Me.Handle, ImeMode.Hiragana)
        'modified yuktua end

    End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'なし
	'履歴
	'       新規作成    2001/09/15
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		'************************************************************************
		''変数定義
		'************************************************************************
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'************************************************************************
		''お客様情報設定呼び出し
		'************************************************************************
		If PopDisplayItem() Then
			ZZ00_Com.com_showMessage("K000Q25", mFrm_id, iRtn, "お客様情報設定")
			'「キャンセル」の時
			If iRtn = MsgBoxResult.Cancel Then
				Me.Enabled = True
				Cancel = CShort(True)
				Exit Sub
			End If
		End If
		
		'************************************************************************
		''パラメータ設定
		'************************************************************************
		gOut_Cst_cd = Trim(imText(0).Text)
		gOut_Frm_hed = Trim(imText(1).Text)
		gOut_Frm_no = Trim(imText(2).Text)
		
		'************************************************************************
		''画像ファイルの初期化
		'************************************************************************
		If Dir6(mWk_Path & "\TempGds", FileAttribute.Normal) <> "" Then
			Kill((mWk_Path & "\TempGds"))
		End If
		
		'************************************************************************
		''レコードセット開放
		'************************************************************************
		mObjTmpRec.Close()
		mObjTmpRec = Nothing
		
    End Sub

    Private Sub frmKJ07_Resize() Handles Me.Resize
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
        With grdRireki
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

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   竹村  友美
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/09/11
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		On Error Resume Next
		Err.Clear()
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		Dim intRtn As Short = ZZ00_Com.com_PutWindowState(Form_Id, Me.WindowState)
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
		'EXCLUDED: Me = Nothing
		
		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
	End Sub

	'--------------------------------------
	'概要
	'   グリッド編集後
	'担当者
	'   橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_AfterEdit(ByVal Row As Integer, ByVal Col As Integer) Handles grdRireki.AfterEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdRireki
			'入力に変更がない場合
			If mBeforeCellData = .TextMatrix(Row, Col) Then
				Exit Sub
			End If
			
			.TextMatrix(Row, Col) = Trim(.TextMatrix(Row, Col))
			
			'入力に変更がない場合(スペースの考慮なし)
			If Trim(mBeforeCellData) = Trim(.TextMatrix(Row, Col)) Then
				Exit Sub
			End If
			
			'追加行ではない行を変更した場合
			If .RowData(Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
				.RowData(Row) = VSFlex7.RowStatusSettings.flexrsModified '変更した行に"変更"マークをつける
			End If
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   修理履歴グリッドエディット前
	'担当者
	'   橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_BeforeEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdRireki.BeforeEdit
		
		On Error Resume Next
		Err.Clear()
		
		With grdRireki
			If Row = 0 Then
				Cancel = True
				Exit Sub
			End If
			
			If grdRireki.TextMatrix(Row, 11) <> "0" Then '手動登録行以外
				Cancel = True
				Exit Sub
			End If
			
			' MODIFIED esaki	
			If .ColData(Col)(1) = True Then
				Cancel = True
			End If
			
            'modified yukuta start
            'EditMaxLengthはChangeEditイベントで処理
            '         ' MODIFIED esaki	
            '.EditMaxLength = CInt(.ColData(Col)(0))
            'modified yukuta end

			'変更前のデータを退避する
			mBeforeCellData = .TextMatrix(Row, Col)

            'modified yukuta start
            'IME制御
            Select Case .Col
                Case 3      '内容
                    'ひらがな入力
                    .ImeMode = Windows.Forms.ImeMode.Hiragana
                Case Else   '上記以外
                    'IMEオフ
                    .ImeMode = Windows.Forms.ImeMode.Off
            End Select
            'modified yukuta end
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'   修理履歴グリッドエディット中
	'担当者
	'   橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_ChangeEdit() Handles grdRireki.ChangeEdit
		
		On Error Resume Next
		Err.Clear()
		
		Dim Pos As Integer
        Dim t As String = ""

		With grdRireki
			' MODIFIED esaki	
			If .ColData(.Col)(2) <> "" Then
				Pos = .EditSelStart
				' MODIFIED esaki	
				.EditText = PickUpChr(.EditText, .ColData(.Col)(2), Pos)
				.EditSelStart = Pos
			End If

            Select Case .Col
                Case 1  '走行距離
                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 6 Then
                        .EditText = ZZ00_Com.MidB(t, 1, 6)
                        Dim tbWork As TextBox = grdRireki.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end

                Case 3  '接触事由
                    'modified yukuta start
                    t = .EditText
                    ' 最大文字数を超える場合はカットする
                    If System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(t) > 60 Then
                        .EditText = ZZ00_Com.MidB(t, 1, 60)
                        Dim tbWork As TextBox = grdRireki.Editor
                        tbWork.SelectionStart = tbWork.TextLength
                        '「.EditText = ...」でこのイベントが再度実行される
                        '以降の処理が２重に実行されるのを防ぐためにExitする
                        Exit Sub
                    End If
                    'modified yukuta end

            End Select

        End With
		
	End Sub

	'--------------------------------------
	'概要
	'   修理履歴グリッドエラー時
	'担当者
	'   橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_Error(ByVal ErrorCode As Integer, ByRef ShowMsgBox As Boolean) Handles grdRireki.Error
		
		On Error Resume Next
		Err.Clear()
		
		If ErrorCode = 129 Then 'レコードセットを更新できないエラー
			ShowMsgBox = False 'エラーメッセージを出力しない
		End If
		
		Err.Clear()
		
	End Sub

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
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
	Private Sub grdRireki_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdRireki.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdRireki
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdRireki)
						KeyCode = 0
					End If
					
				Case VBRUN.KeyCodeConstants.vbKeyDelete 'Delキー
					Select Case .Col
						Case 0 '日付
							.TextMatrix(.Row, .Col) = Format6(Now, "YYYY/MM/DD")
							
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
						Case 1, 2, 3 'その他
							.TextMatrix(.Row, .Col) = ""
							
							If .RowData(.Row) <> VSFlex7.RowStatusSettings.flexrsNew Then
								.RowData(.Row) = VSFlex7.RowStatusSettings.flexrsModified
							End If
					End Select
					
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'   リターンキー押下時次のセルに移動する
	'担当者
	'   太田
	'パラメータ
	'   なし
	'   戻り値          , O , 処理結果（SUCCESS,FAILURE)
	'履歴
	'　　　2001/10/16　新規作成
	'--------------------------------------
	Private Sub grdRireki_KeyDownEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef KeyCode As Short, ByVal Shift As Short) Handles grdRireki.KeyDownEdit
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdRireki
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyReturn 'Enterキー
					KeyCode = VBRUN.KeyCodeConstants.vbKeyTab
					If IsLastCell(Me) = True Then
						Call MoveFirstCell(grdRireki)
						KeyCode = 0
					End If
			End Select
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'修理履歴グリッドロストフォーカス時の処理
	'担当者     橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_LostFocus() Handles grdRireki.LostFocus
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdRireki
			If .EditWindow = 0 Then '編集モードではない場合
				Exit Sub '処理しない
			End If
			
			Call grdRireki_AfterEdit(.Row, .Col)
		End With
		
	End Sub

	'--------------------------------------
	'概要
	'修理履歴グリッド行移動時の処理
	'担当者     橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'       新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_RowColChange() Handles grdRireki.RowColChange

		Dim iRtn As Short 'リターンコード
		Dim ColNum As Integer '列番号
		
		On Error Resume Next
		Err.Clear()
		
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_S /////
		'ヘッダクリック時は処理キャンセル
		If grdRireki.MouseRow = 0 Then
			Exit Sub
		End If
		'/////修正 2005/02/25 江崎 Ver4.00 問合票099-050221対応_E /////
		
        ''ＩＭＥの制御設定
        'ColNum = grdRireki.Col

        'Select Case ColNum
        '	Case 0 '日付
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, NUMALP)
        '		DoEvents6()
        '	Case 1 '走行距離(Km)
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, NUMALP)
        '		DoEvents6()
        '	Case 2 '区分
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, KANACHG)
        '		DoEvents6()
        '	Case 3 '内容
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, KANACHG)
        '		DoEvents6()
        '	Case 4 'ご商談番号
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, NUMALP)
        '		DoEvents6()
        '	Case 5 'ｽﾃｰﾀｽ
        '		DoEvents6()
        '		iRtn = ZZ00_Com.com_FepSet(grdRireki.hWnd, NUMALP)
        '		DoEvents6()
        'End Select

        With grdRireki
            If Me.Visible = True And Me.Enabled = True And .Visible = True And .Enabled = True And _
               .ColDataType(.Col) <> VSFlex7.DataTypeSettings.flexDTBoolean And _
               grdRireki.TextMatrix(.Row, 11) = "0" Then    '手動登録行以外
                .EditCell()
            End If
        End With
		
	End Sub

	'--------------------------------------
	'概要
	'   修理履歴グリッドエラー時
	'担当者
	'   橋本 真矢
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   新規作成    2001/09/16
	'--------------------------------------
	Private Sub grdRireki_ValidateEdit(ByVal Row As Integer, ByVal Col As Integer, ByRef Cancel As Boolean) Handles grdRireki.ValidateEdit
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
	End Sub

	'----------------------------------------------------------
	' 概要          ｉｍＤａｔｅチェンジイベント
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 戻値
	' なし
	' 履歴          新規作成：2001/09/14
	'----------------------------------------------------------
	Private Sub imDate_Change(ByRef Index As Short)
		
		On Error Resume Next
		Err.Clear()
		
		If Index = 8 Or 9 Then
			Exit Sub
		End If
		
        If IsDate6(imdate(Index).Text) Then
            My.Computer.Keyboard.SendKeys("{TAB}")
        End If
		
	End Sub

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'--------------------------------------
	' 概要          ｉｍＤａｔｅキープレスイベント
	' 担当者        小岩  貴志
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/14
	'--------------------------------------
	Private Sub imDate_KeyPress(ByRef Index As Short, ByRef KeyAscii As Short)
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		If Index = 8 Or 9 Then
			Exit Sub
		End If
		
        If IsDate6(imdate(Index).Text) Then
            If KeyAscii <> VBRUN.KeyCodeConstants.vbKeyDelete And KeyAscii <> VBRUN.KeyCodeConstants.vbKeyBack Then
                KeyAscii = 0
                My.Computer.Keyboard.SendKeys("{TAB}")
            End If
        End If
		
	End Sub

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
	' MODIFIED esaki
	Private Sub ssatHoldCar_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ssatHoldCar.SelectedIndexChanged
		'TODO :Private Sub ssatCar_TabClick(ByVal NewTab As ActiveTabs.SSTab) Handles ssatCar.TabClick

		On Error Resume Next
		Err.Clear()

		Dim i As Integer

		For i = 0 To CInt(ssatHoldCar.TabCount) - 1
			ssatHoldCar.TabPages(i).Image = hitossub.My.Resources.Resources.bmp9004
		Next

		ssatHoldCar.SelectedTab.Image = hitossub.My.Resources.Resources.bmp9007


	End Sub

	'**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'-------------------------------------
	' 概要          商品情報の取得
	' 担当者        吉川
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/09/04
	'-------------------------------------
	Private Function Get_SYOUHIN_DATA(ByRef o_Syohin_cd As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラークリア
		
		Dim strSQL As String = "SELECT " 'ＳＱＬ作成
		Dim strCode As String = "" 'パラメータ商品コード
		Dim iRtn As Short 'リターンコード
		Dim iBtn As Short
		Dim strMsg As String = ""
		Dim i As Short
		Dim rstWk As ADODB.RecordSet
		
		strSQL &= "MTB_GDSTYPE.gds_grpnm, " '商品区分名称
		strSQL &= "MTB_MAKER.maker_name, " 'メーカー名称
		strSQL &= "MTB_GDSINF.gds_model, " '機種
		strSQL &= "MTB_GDSINF.gds_type, " 'タイプ
		strSQL &= "MTB_GDSINF.gds_clr, " 'カラー
		strSQL &= "MTB_GDSINF.gds_year, " '年式
		strSQL &= "MTB_GDSINF.hm_model, " '社内機種
		strSQL &= "MTB_GDSINF.hm_type, " '社内タイプ
		strSQL &= "MTB_GDSINF.hm_hes, " 'HES名
		strSQL &= "MTB_GDSINF.gds_frmhed, " 'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
		strSQL &= "MTB_GDSINF.gds_enghed, " 'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
		strSQL &= "MTB_GDSINF.gds_ted, " '排気量
		strSQL &= "MTB_GDSINF.cat_ctgcd, " 'カタログカテゴリ名
		strSQL &= "MTB_GDSINF.store_ctgcd " '自店カテゴリ名
		strSQL &= "FROM (MTB_GDSINF "
		strSQL &= "LEFT JOIN MTB_GDSTYPE ON MTB_GDSINF.gds_typecd   = MTB_GDSTYPE.gds_grpcd) "
		strSQL &= "LEFT JOIN MTB_MAKER   ON MTB_GDSINF.maker_cd     = MTB_MAKER.maker_cd "
		strSQL = strSQL & "WHERE MTB_GDSINF.gds_cd = " & CInt(o_Syohin_cd)
		
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, strSQL, "", rstWk)
		If iRtn = 1 Then
			'エラーメッセージ表示
			ZZ00_Com.com_showMessage("K000I04", iRtn, Form_Id, "Get_SYOUHIN_DATA", CStr(Err.Number), "商品情報セレクト", "")
			rstWk = Nothing
			Exit Function
		ElseIf iRtn <> 0 Then
			'エラーメッセージ表示
			ZZ00_Com.com_showMessage("K000W01", iRtn, Form_Id, "Get_SYOUHIN_DATA", CStr(Err.Number), "商品情報セレクト", "")
			rstWk = Nothing
			Exit Function
		End If
		
		With rstWk
			'メッセージ出力必要性判定処理
			iBtn = MsgBoxResult.No
            'modified yukuta start
            'If imText(1).Enabled = True Then 'フレームナンバーが入力可能の場合
            If imText(1).ReadOnly = False Then 'フレームナンバーが入力可能の場合
                'modified yukuta end
                '画面上のデータが未入力の場合
                If cboBoxD(0).Text = "" And cboBoxD(1).Text = "" And cboBox(4).Text = "" And cboBox(5).Text = "" And cboBox(6).Text = "" And cboBox(7).Text = "" And imText(5).Text = "" And imText(7).Text = "" And imText(12).Text = "" And imText(1).Text = "" And imText(3).Text = "" And String.IsNullOrEmpty(imNum(2).Value) = True Then
                    iBtn = MsgBoxResult.Yes 'メッセージなしで置き換える
                End If

                '取得データと画面上のデータが同じ場合
                If cboBoxD(0).Text = IIf(CShort(IsNull6(.Fields("gds_grpnm").Value)), "", .Fields("gds_grpnm").Value) And cboBoxD(1).Text = IIf(CShort(IsNull6(.Fields("maker_name").Value)), "", .Fields("maker_name").Value) And cboBox(4).Text = IIf(CShort(IsNull6(.Fields("gds_model").Value)), "", .Fields("gds_model").Value) And cboBox(5).Text = IIf(CShort(IsNull6(.Fields("gds_type").Value)), "", .Fields("gds_type").Value) And cboBox(6).Text = IIf(CShort(IsNull6(.Fields("gds_clr").Value)), "", .Fields("gds_clr").Value) And cboBox(7).Text = IIf(CShort(IsNull6(.Fields("gds_year").Value)), "", .Fields("gds_year").Value) And imText(5).Text = IIf(CShort(IsNull6(.Fields("hm_model").Value)), "", .Fields("hm_model").Value) And imText(7).Text = IIf(CShort(IsNull6(.Fields("hm_type").Value)), "", .Fields("hm_type").Value) And imText(12).Text = IIf(CShort(IsNull6(.Fields("hm_hes").Value)), "", .Fields("hm_hes").Value) And imText(1).Text = IIf(CShort(IsNull6(.Fields("gds_frmhed").Value)), "", .Fields("gds_frmhed").Value) And imText(3).Text = IIf(CShort(IsNull6(.Fields("gds_enghed").Value)), "", .Fields("gds_enghed").Value) And imNum(2).Value = IIf(CShort(IsNull6(.Fields("gds_ted").Value)), 0, .Fields("gds_ted").Value) Then
                    iBtn = MsgBoxResult.Yes 'メッセージなしで置き換える
                End If

                strMsg = ControlChars.NewLine & "商品区分、メーカー、機種、タイプ、カラー、年式、自店カテゴリ、カタログカテゴリ" & ControlChars.NewLine & "社内機種、社内タイプ、ＨＥＳ名、フレームナンバー(HEAD)、エンジンナンバー(HEAD)、排気量"
            Else 'フレームナンバーが入力不可能の場合
                '画面上のデータが未入力の場合
                If cboBoxD(0).Text = "" And cboBoxD(1).Text = "" And cboBox(4).Text = "" And cboBox(5).Text = "" And cboBox(6).Text = "" And cboBox(7).Text = "" And imText(5).Text = "" And imText(7).Text = "" And imText(12).Text = "" And imText(3).Text = "" And String.IsNullOrEmpty(imNum(2).Value) = True Then
                    iBtn = MsgBoxResult.Yes 'メッセージなしで置き換える
                End If

                '取得データと画面上のデータが同じ場合
                If cboBoxD(0).Text = IIf(CShort(IsNull6(.Fields("gds_grpnm").Value)), "", .Fields("gds_grpnm").Value) And cboBoxD(1).Text = IIf(CShort(IsNull6(.Fields("maker_name").Value)), "", .Fields("maker_name").Value) And cboBox(4).Text = IIf(CShort(IsNull6(.Fields("gds_model").Value)), "", .Fields("gds_model").Value) And cboBox(5).Text = IIf(CShort(IsNull6(.Fields("gds_type").Value)), "", .Fields("gds_type").Value) And cboBox(6).Text = IIf(CShort(IsNull6(.Fields("gds_clr").Value)), "", .Fields("gds_clr").Value) And cboBox(7).Text = IIf(CShort(IsNull6(.Fields("gds_year").Value)), "", .Fields("gds_year").Value) And imText(5).Text = IIf(CShort(IsNull6(.Fields("hm_model").Value)), "", .Fields("hm_model").Value) And imText(7).Text = IIf(CShort(IsNull6(.Fields("hm_type").Value)), "", .Fields("hm_type").Value) And imText(12).Text = IIf(CShort(IsNull6(.Fields("hm_hes").Value)), "", .Fields("hm_hes").Value) And imText(3).Text = IIf(CShort(IsNull6(.Fields("gds_enghed").Value)), "", .Fields("gds_enghed").Value) And imNum(2).Value = IIf(CShort(IsNull6(.Fields("gds_ted").Value)), 0, .Fields("gds_ted").Value) Then
                    iBtn = MsgBoxResult.Yes 'メッセージなしで置き換える
                End If

                strMsg = ControlChars.NewLine & "商品区分、メーカー、機種、タイプ、カラー、年式、自店カテゴリ、カタログカテゴリ" & ControlChars.NewLine & "社内機種、社内タイプ、ＨＥＳ名、エンジンナンバー(HEAD)、排気量"
            End If
			
			'商品区分コード
			If IsNull6(rstWk.Fields("gds_grpnm").Value) = True Then
				cboBoxD(0).SelectedIndex = -1
			Else
				' MODIFIED esaki
				cboBoxD(0).SelectedIndex = cboBoxD(0).FindString(rstWk.Fields("gds_grpnm").Value)
			End If
			Before_Kubun = cboBoxD(0).Tag(cboBoxD(0).SelectedIndex)
			
			'メーカー名
			If IsNull6(rstWk.Fields("maker_name").Value) = True Then
				cboBoxD(1).SelectedIndex = -1
			Else
				' MODIFIED esaki
				cboBoxD(1).SelectedIndex = cboBoxD(1).FindString(rstWk.Fields("maker_name").Value)
			End If
			Before_Maker = cboBoxD(1).Tag(cboBoxD(1).SelectedIndex)
			
			'機種
			If IsNull6(rstWk.Fields("gds_model").Value) = True Then
				cboBox(4).Text = ""
			Else
				cboBox(4).Text = rstWk.Fields("gds_model").Value
			End If
			Before_Kishu = cboBox(4).Text
			
			'タイプ
			If IsNull6(rstWk.Fields("gds_type").Value) = True Then
				cboBox(5).Text = ""
			Else
				cboBox(5).Text = rstWk.Fields("gds_type").Value
			End If
			Before_Type = cboBox(5).Text
			
			'カラー
			If IsNull6(rstWk.Fields("gds_clr").Value) = True Then
				cboBox(6).Text = ""
			Else
				cboBox(6).Text = rstWk.Fields("gds_clr").Value
			End If
			Before_Color = cboBox(6).Text
			
			'年式
			If IsNull6(rstWk.Fields("gds_year").Value) = True Then
				cboBox(7).Text = ""
			Else
				cboBox(7).Text = rstWk.Fields("gds_year").Value
			End If
			Before_Year = cboBox(7).Text
			
			'社内機種
			If IsNull6(rstWk.Fields("hm_model").Value) = True Then
				imText(5).Text = ""
			Else
				imText(5).Text = rstWk.Fields("hm_model").Value
			End If
			
			'社内タイプ
			If IsNull6(rstWk.Fields("hm_type").Value) = True Then
				imText(7).Text = ""
			Else
				imText(7).Text = rstWk.Fields("hm_type").Value
			End If
			
			'HES名
			If IsNull6(rstWk.Fields("hm_hes").Value) = True Then
				imText(12).Text = ""
			Else
				imText(12).Text = CStr(rstWk.Fields("hm_hes").Value)
			End If
			
			'ﾌﾚｰﾑﾅﾝﾊﾞｰHEAD
            'modified yukuta start
            'If imText(1).Enabled = True Then
            If imText(1).ReadOnly = False Then
                'modified yukuta end
                If IsNull6(rstWk.Fields("gds_frmhed").Value) = True Then
                    imText(1).Text = ""
                Else
                    imText(1).Text = rstWk.Fields("gds_frmhed").Value
                End If
            End If
			
			'ｴﾝｼﾞﾝﾅﾝﾊﾞｰHEAD
			If IsNull6(rstWk.Fields("gds_enghed").Value) = True Then
				imText(3).Text = ""
			Else
				imText(3).Text = rstWk.Fields("gds_enghed").Value
			End If
			
			'排気量
			imNum(2).Value = CDec(rstWk.Fields("gds_ted").Value)
			
			'自店カテゴリコンボボックス作成
			'カテゴリコード判定
			If IsNull6(rstWk.Fields("store_ctgcd").Value) = False Then
				iRtn = setShopCtgCmb(ByVal6(rstWk.Fields("store_ctgcd").Value))
			Else
				iRtn = setShopCtgCmb(vbNullString)
			End If
			
			'カタログカテゴリコンボボックス作成
			'カテゴリコード判定
			If IsNull6(rstWk.Fields("cat_ctgcd").Value) = False Then
				iRtn = setCatCtgCmb(ByVal6(rstWk.Fields("cat_ctgcd").Value))
			Else
				iRtn = setCatCtgCmb(vbNullString)
			End If
		End With
		
		'オブジェクトの解放
		rstWk.Close()
		rstWk = Nothing
		
		Err.Clear()
		
	End Function

	'--------------------------------------
	'概要
	'コードからコンボボックスの値を検索する。
	'この関数の呼び元は、特に戻り値を見なくても動く。
	'検索有りの場合：コンボボックスの設定を行う
	'検索なしの場合：なにもしない
	'担当者
	'永井裕一
	'ﾊﾟﾗﾒｰﾀ
	'objcombobox    , I/O ,       対象コンボボックス
	'code           , I ,          対象コード
	'返り値         , O ,          処理結果(0:正常、1:異常)
	'履歴
	'               新規作成        2001/8/29
	'--------------------------------------
	Private Function getCmbItem(ByRef objComboBox As Object, ByRef Code As Object) As Short
		
		'エラーを初期化
		On Error Resume Next
		Err.Clear()
		
		Dim i As Integer '----- ループカウンタ
		Dim j As Integer '----- リスト数の退避
		
		If (Code = Null6) Or (Code = "") Then '***** 引数が無かった場合
			Return FAILURE '  *** 戻り値を設定
			'  *** 処理終了
		Else
			j = objComboBox.Items.Count	'----- コンボボックスのリスト数を取得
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

	'-------------------------------------
	'概要
	'   所有者履歴追加処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/08/24  新規作成
	'-------------------------------------
	Private Function Hst_Ownhst_Insert() As Boolean
		
		Dim iRtn As Short 'リターンコード
		Dim strOwn_Hstcd As String = "" '所有者履歴番号
		Dim strcst_fstname1 As String = "" 'お客様姓
		Dim strcst_lstname1 As String = "" 'お客様名
		
		On Error Resume Next
		Err.Clear()
		
		Hst_Ownhst_Insert = False
		
		'所有者履歴ＳＱＬ文作成
		mStrSQL = "SELECT max(clng(own_hstcd)) AS own_hstcd FROM HST_OWNHST "
		
		'レコードセット
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		
		If iRtn = 2 Or iRtn = 3 Then
			'レコードセット開放
			Call Recordset_Close()
			'エラーメッセージ表示
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Hst_Ownhst_Insert", CStr(Err.Number), "所有者履歴テーブルセレクト")
			Exit Function
		End If
		
		'所有者履歴番号ＭＡＸ値取得
		If IsNull6(mObjRec.Fields("own_hstcd").Value) = True Then
			strOwn_Hstcd = "0000000001"
		Else
			strOwn_Hstcd = CStr(Format6(mObjRec.Fields("own_hstcd").Value + 1, "0000000000"))
		End If
		
		'レコードセット開放
		Call Recordset_Close()
		
		'所有者履歴のＩＮＳＥＲＴ文作成
		mStrSQL = "INSERT INTO HST_OWNHST VALUES"
		mStrSQL = mStrSQL & "(" & ZZ00_Com.com_convSQL(strOwn_Hstcd, False) & "," '所有者履歴番号
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & "," 'フレームナンバーＨＥＡＤ
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & "," 'フレームナンバー
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & "," 'お客様コード
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(mCst_fstname1), False) & "," 'お客様姓
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(mCst_lstname1), False) & "," 'お客様名
		'///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_S/////
		mStrSQL = mStrSQL & "'" & Format6(imDate(10).Value, "yyyy/mm/dd") & "'," '所有開始年月日
		'///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_E/////
		mStrSQL &= "Null," '所有終了年月日
		mStrSQL &= "0," '削除フラグ
		mStrSQL = mStrSQL & "'" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "')" '最終更新日時
		
		'ＩＮＳＥＲＴ文を実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)
		
		'処理結果判定
		If Err.Number = 0 Then
			'正常終了
			Return True
		Else
			'エラーメッセージ
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Hst_Ownhst_Insert", CStr(Err.Number), "所有者履歴テーブル追加")
		End If
		
	End Function

	'-------------------------------------
	'概要
	'   所有者履歴更新処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   1.お客様番号
	'   2.更新削除フラグ　0：更新　1：削除
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/08/24  新規作成
	'-------------------------------------
	Private Function Hst_Ownhst_Update(ByRef StrCst_cd As String, ByRef UpdDelflg As Short) As Boolean
		
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		Hst_Ownhst_Update = False
		
		'所有者履歴のＵＰＤＡＴＥ文作成
		mStrSQL = "UPDATE  HST_OWNHST SET "
		'///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_S/////
		If UpdDelflg = 0 Then
			mStrSQL = mStrSQL & "own_strdate = '" & Format6(imDate(10).Value, "yyyy/mm/dd") & "'," '所有開始日
		Else
			mStrSQL = mStrSQL & "own_enddate = '" & Format6(Today, "yyyy/mm/dd") & "'," '所有終了日
		End If
		'///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_E/////
		mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "'  " '最終更新日時
		mStrSQL &= "WHERE own_frmhed = " 'フレームナンバーHEAD
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
		mStrSQL &= "AND   own_frmno  = " 'フレームナンバー
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
		mStrSQL = mStrSQL & "AND   cst_cd  =  " & ZZ00_Com.com_convSQL(StrCst_cd, False) & " " 'お客様コード
		mStrSQL &= "AND   own_enddate Is  Null " '所有終了日
		mStrSQL &= "AND del_flg = 0 " '削除フラグ
		
		'ＵＰＤＡＴＥ文を実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number = 0 Then
            '正常終了
            Return True
        Else
            'ロールバック
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Hst_Ownhst_Update", CStr(Err.Number), "所有者履歴テーブル更新 ", "")
        End If

    End Function

    '-------------------------------------
    '概要
    '   修理履歴システムデータベース更新処理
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
    Private Function Htb_Gdshst_Insert() As Boolean

        Dim iRtn As Short 'リターンコード
        Dim strMaxgds_hstcd As String = "" 'ＭＡＸ車両履歴番号
        Dim AdoRec As ADODB.RecordSet 'レコードセット
        Dim Wk_TypeNm As String = "" '商品機種－タイプ名
        Dim strSQL As String = ""
        Dim rstWk As ADODB.RecordSet
        Dim i As Short

        On Error Resume Next
        Err.Clear()

        Htb_Gdshst_Insert = False

        '車両履歴をSELECT
        '///// 2002/06/18 故障対応-S /////
        strSQL = "SELECT * FROM htb_gdshst "
        strSQL = strSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " AND "
        strSQL = strSQL & "gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False)
        '///// 2002/06/18 故障対応-E /////

        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, strSQL, "", rstWk)

        If iRtn > 1 Then
            iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Htb_Gdshst_Insert", CStr(Err.Number), "車両履歴取得")
            Exit Function
        End If

        'SELECTしたレコードセットに対して登録削除処理
        With rstWk
            '車両履歴の空行は削除
            For i = 1 To grdRireki.Rows - 1
                If grdRireki.TextMatrix(i, 1) = "" And grdRireki.TextMatrix(i, 2) = "" And grdRireki.TextMatrix(i, 3) = "" And grdRireki.RowData(i) <> VSFlex7.RowStatusSettings.flexrsNew Then
                    mDeletedGridData.Add(grdRireki.Cell(VSFlex7.CellPropertySettings.flexcpText, i, 0, i, grdRireki.Cols - 1))
                End If
            Next

            For i = 1 To mDeletedGridData.Count()
                .MoveFirst()
                .Find("gds_hstcd = " & Split6(mDeletedGridData(i), ControlChars.Tab)(6))
                If Err.Number = 0 Then
                    .Delete()
                End If
                Err.Clear()
            Next

            '車両履歴の追加変更
            For i = 1 To grdRireki.Rows - 1
                If grdRireki.TextMatrix(i, 1) <> "" Or grdRireki.TextMatrix(i, 2) <> "" Or grdRireki.TextMatrix(i, 3) <> "" Then
                    Select Case grdRireki.RowData(i)
                        Case VSFlex7.RowStatusSettings.flexrsNew '"追加"マークがついている場合
                            .AddNew()
                            'ＭＡＸ車両履歴番号取得
                            iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, "SELECT MAX(gds_hstcd) AS gds_hstcd FROM HTB_GDSHST", "", AdoRec)
                            If iRtn <> 0 And iRtn <> 1 Then
                                iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Htb_Gdshst_Insert", CStr(Err.Number), "ＭＡＸ車両履歴番号取得")
                                gErrNum = FAILURE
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
                            .Fields("gds_hstcd").Value = strMaxgds_hstcd
                            .Fields("gds_frmhed").Value = imText(1).Text
                            .Fields("gds_frmno").Value = imText(2).Text
                            .Fields("gds_hstdate").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 0)))
                            .Fields("gds_mdltypenm").Value = cboBox(4).Text & " - " & cboBox(5).Text
                            .Fields("gds_milarge").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 1)))
                            .Fields("gds_hsttype").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 2)))
                            .Fields("gds_hst").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 3)))
                            .Fields("bsn_cd").Value = Null6
                            .Fields("bsn_statcd").Value = Null6
                            .Fields("hstrgt_typecd").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 10)))
                            .Fields("cntrgt_typecd").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 11)))
                            .Fields("del_flg").Value = 0
                            .Fields("last_update").Value = Now
                            .Update()
                        Case VSFlex7.RowStatusSettings.flexrsModified '"変更"マークがついている場合
                            .MoveFirst()
                            .Find("gds_hstcd = " & grdRireki.TextMatrix(i, 6))
                            If Err.Number <> 0 Then
                                '他端末更新エラー？
                            End If

                            .Fields("gds_hstdate").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 0)))
                            .Fields("gds_milarge").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 1)))
                            .Fields("gds_hsttype").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 2)))
                            .Fields("gds_hst").Value = convStr2Val(ByVal6(grdRireki.TextMatrix(i, 3)))
                            .Fields("last_update").Value = Now
                            .Update()
                    End Select
                End If
            Next
        End With

        '正常終了
        Return True

    End Function

    '-------------------------------------
    '概要
    '   入力項目チェック
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '-------------------------------------
    Private Function InputCheck() As Boolean

        Dim iRtn As Short 'リターンコード
        Dim PshBtn As Short
        Dim Row As Integer

        On Error Resume Next
        Err.Clear()

        InputCheck = False

        '商品区分未入力チェック
        If Len6(Trim(cboBoxD(0).Text)) = 0 Then
            ZZ00_Com.com_showMessage("KJ07E01", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBoxD(0).Focus()
            Exit Function
        End If

        'メーカー名未入力チェック
        If Len6(Trim(cboBoxD(1).Text)) = 0 Then
            ZZ00_Com.com_showMessage("KJ07E02", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBoxD(1).Focus()
            Exit Function
        End If

        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_S/////
        '保有開始年月日未入力チェック
        If IsDate6(imDate(10).Value) = False Then
            ZZ00_Com.com_showMessage("KJ07E30", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            imdate(10).Focus()
            Exit Function
        End If
        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_E/////

        '商品機種名未入力チェック
        If Len6(Trim(cboBox(4).Text)) = 0 Then
            ZZ00_Com.com_showMessage("KJ07E03", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(4).Focus()
            Exit Function
        End If

        'フレームナンバーＨＥＡＤ未入力チェック
        If Len6(Trim(imText(1).Text)) = 0 Then
            ZZ00_Com.com_showMessage("KJ07E04", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            ' MODIFIED tada
            imText(1).Focus()
            Exit Function
        End If

        'フレームナンバー未入力チェック
        If Len6(Trim(imText(2).Text)) = 0 Then
            ZZ00_Com.com_showMessage("KJ07E04", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
            ' MODIFIED tada
            imText(2).Focus()
            Exit Function
        End If

        '商品機種名ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(4).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E07", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(4).Focus()
            Exit Function
        End If

        '商品タイプ名ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(5).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E08", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(5).Focus()
            Exit Function
        End If

        '商品カラー名ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(6).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E09", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(6).Focus()
            Exit Function
        End If

        '年式ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(7).Text)) > 8 Then
            ZZ00_Com.com_showMessage("KJ07E10", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(0)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(7).Focus()
            Exit Function
        End If

        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
        '登録番号（地区）
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(20).Text)) > 16 Then
            ZZ00_Com.com_showMessage("K000E43", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(1)
			cboBox(20).Focus()
            Exit Function
        End If
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////

        'その他１内容ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(16).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E12", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(2)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(16).Focus()
            Exit Function
        End If

        'その他２内容ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(17).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E13", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(2)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(17).Focus()
            Exit Function
        End If

        'その他３内容ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(18).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E14", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(2)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(18).Focus()
            Exit Function
        End If

        'その他４内容ＭＡＸレングスチェック
        ' MODIFIED sugisawa LenB -> .net Encoding
        If System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(Trim(cboBox(19).Text)) > 30 Then
            ZZ00_Com.com_showMessage("KJ07E15", mFrm_id, 0, "", "", "", "", "")
            Me.Enabled = True
            '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
            ' MODIFIED esaki
            ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(2)
            '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
			cboBox(19).Focus()
            Exit Function
        End If

        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_S/////
        '年月日単項目チェック
        If Not imdate(10).Value Is Nothing Then
            If Format6(imdate(10).Value, "YYYY/MM/DD") > Format6(Now, "YYYY/MM/DD") Then
                iRtn = ZZ00_Com.com_showMessage("KJ07E29", mFrm_id, PshBtn, "保有開始年月日")
                Me.Enabled = True
                imdate(10).Focus()
                Exit Function
            End If
        End If
        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_E/////

        '年月日相関チェック
        If Not imdate(1).Value Is Nothing Then
            If Not imdate(10).Value Is Nothing Then
                If Format6(imdate(1).Value, "YYYY/MM/DD") > Format6(imdate(10).Value, "YYYY/MM/DD") Then
                    iRtn = ZZ00_Com.com_showMessage("K000Q36", mFrm_id, PshBtn, "保有開始年月日")
                    If PshBtn = MsgBoxResult.Cancel Then
                        Me.Enabled = True
                        imdate(10).Focus()
                        Exit Function
                    End If
                End If
            End If

            If Not imdate(2).Value Is Nothing Then
                If Format6(imdate(1).Value, "YYYY/MM/DD") > Format6(imdate(2).Value, "YYYY/MM/DD") Then
                    iRtn = ZZ00_Com.com_showMessage("K000Q36", mFrm_id, PshBtn, "登録年月日")
                    If PshBtn = MsgBoxResult.Cancel Then
                        Me.Enabled = True
                        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(1)
                        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdate(2).Focus()
                        Exit Function
                    End If
                End If
            End If

            If Not imdate(3).Value Is Nothing Then
                If Format6(imdate(1).Value, "YYYY/MM/DD") > Format6(imdate(3).Value, "YYYY/MM/DD") Then
                    iRtn = ZZ00_Com.com_showMessage("K000Q36", mFrm_id, PshBtn, "車検期限")
                    If PshBtn = MsgBoxResult.Cancel Then
                        Me.Enabled = True
                        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(1)
                        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdate(3).Focus()
                        Exit Function
                    End If
                End If
            End If

            If Not imdate(4).Value Is Nothing Then
                If Format6(imdate(1).Value, "YYYY/MM/DD") > Format6(imdate(4).Value, "YYYY/MM/DD") Then
                    iRtn = ZZ00_Com.com_showMessage("K000Q36", mFrm_id, PshBtn, "次回点検日")
                    If PshBtn = MsgBoxResult.Cancel Then
                        Me.Enabled = True
                        '**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
                        ' MODIFIED esaki
                        ssatHoldCar.SelectedTab = ssatHoldCar.TabPages(1)
                        '**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
                        imdate(4).Focus()
                        Exit Function
                    End If
                End If
            End If
        End If

        'お客様コード存在チェック
        mStrSQL = "SELECT * FROM  TTB_CSTSTD "
        mStrSQL &= "WHERE "
        mStrSQL = mStrSQL & "cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text)) & " AND "
        mStrSQL &= "del_flg = 0 "

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 2 Or iRtn = 3 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "お客様コード存在チェック")
            Call Recordset_Close()
            Exit Function
        End If

        'お客様コード存在チェック
        If gStrGds_FrmH = "" And mObjRec.RecordCount = 0 Then
            ZZ00_Com.com_showMessage("KJ07I18", mFrm_id, 0, "", "", "", "", "")
            Call Recordset_Close()
            Exit Function
        End If

        'お客様名取得
        mCst_fstname1 = mObjRec.Fields("cst_fstname1").Value
        mCst_lstname1 = IIf(CShort(IsNull6(mObjRec.Fields("cst_lstname1").Value)), "", mObjRec.Fields("cst_lstname1").Value)

        'レコードセット開放
        Call Recordset_Close()

        '下取車存在チェック
        mStrSQL = "SELECT * FROM TTB_USEDCAR "
        mStrSQL &= "WHERE "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL = mStrSQL & "gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " AND "
        mStrSQL = mStrSQL & "gds_frm = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " AND "
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= "del_flg = 0 "

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 2 Or iRtn = 3 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "下取車存在チェック")
            Call Recordset_Close()
            Exit Function
        End If

        '下取車存在チェック
        If mObjRec.RecordCount > 0 Then
            ZZ00_Com.com_showMessage("KJ07E26", mFrm_id, 0)
            Call Recordset_Close()
            Exit Function
        End If

        'レコードセット開放
        Call Recordset_Close()

        '空行のあるなし検索
        With grdRireki
            For Row = 1 To .Rows - 1
                If .TextMatrix(Row, 1) = "" And .TextMatrix(Row, 2) = "" And .TextMatrix(Row, 3) = "" Then
                    ZZ00_Com.com_showMessage("K000Q34", mFrm_id, PshBtn)
                    If PshBtn = MsgBoxResult.Yes Then
                        Exit For
                    Else
                        Exit Function
                    End If
                End If
            Next
        End With

        '下取車存在チェック
        mStrSQL = "SELECT * FROM TTB_SPRSTCINF "
        mStrSQL &= "WHERE "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL = mStrSQL & "spr_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " AND "
        mStrSQL = mStrSQL & "spr_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " AND "
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= "del_flg = 0"

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "sprstc_cd desc", mObjRec)

        If iRtn = 2 Or iRtn = 3 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "InputCheck", CStr(Err.Number), "在庫有無チェック")
            Call Recordset_Close()
            Exit Function
        End If

        '下取車存在チェック
        If mObjRec.RecordCount > 0 Then
            If mObjRec.Fields("sell_statcd").Value = 0 Then
                ZZ00_Com.com_showMessage("KJ07E28", mFrm_id, 0, "在庫")
                Call Recordset_Close()
                Exit Function
            End If
        End If

        Return True

    End Function

    '-------------------------------------
    ' 概要          新規登録／更新 判定処理
    ' 担当者        小岩  貴志
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/08/29
    '-------------------------------------
    Private Function InUp_Hantei() As Boolean

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        InUp_Hantei = False

        If gStrGds_FrmH = "" Then
            '車両情報新規登録チェック
            If Ttb_GdsinfCheck() = False Then
                Exit Function
            End If

            '       ///////////////2002/02/12///////////////
            '       追加修正：大沼広志
            '       保有車情報登録時に車両接触履歴を追加する
            If Htb_Gdshst_Insert2() = False Then
                Exit Function
            End If

            '       ////////////////////////////////////////
        Else
            '最終更新日時チェック
            If Last_Update_Check() = False Then
                Exit Function
            End If

            '修理履歴システムデータベース更新処理
            If Htb_Gdshst_Insert() = False Then
                Exit Function
            End If

            '車両情報ＵＰＤＡＴＥ処理
            If Ttb_Gdsinf_Update() = False Then
                Exit Function
            End If

            '所有者履歴情報ＵＰＤＡＴＥ処理
            If Hst_Ownhst_Update(ByVal6(imText(0).Text), 0) = False Then
                Exit Function
            End If
        End If

        '画像ファイルのコピー
        If GetPictureHandle6(imgPhoto.Picture) <> 0 Then
            '格納フォルダの存在チェック
            If Dir6(mImagePath, FileAttribute.Directory) = "" Then
                'フォルダ作成
                MkDir((mImagePath))
            End If

            'イメージファイルのコピー
            FileCopy(mWk_Path & "\TEMP", mImagePath & "\" & Trim(imText(1).Text) & Trim(imText(2).Text))
        End If

        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          コンボボックスの設定（削除データ追加）
    ' 担当者        橋本  真矢
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' 引数名     I/O     引数型      コメント
    ' 戻値          true:正常終了 false:異常終了
    ' 履歴          新規作成：2001/09/22
    '----------------------------------------------------------
    Private Function KJ07_Deldata_SetComboBox() As Boolean

        Dim iRtn As Short '処理結果
        Dim i As Short '汎用カウンタ

        On Error Resume Next
        Err.Clear()

        '返り値の初期化
        KJ07_Deldata_SetComboBox = False

        With mObjRec
            '***************************************************************************
            '商品区分コンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT gds_grpcd,gds_grpnm FROM MTB_GDSTYPE "
            mStrSQL &= "WHERE del_flg = 0 OR "
            mStrSQL = mStrSQL & "gds_grpcd = " & .Fields("gds_typecd").Value & " "
            mStrSQL &= "ORDER BY dsp_num"

            '商品区分名データをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(0))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "商品区分コンボボックス設定")
                Exit Function
            End If

            '商品区分名コンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(0).Items.Count - 1
				If StrComp(cboBoxD(0).Tag(i), .Fields("gds_typecd").Value) = 0 Then
					cboBoxD(0).SelectedIndex = i
                    Exit For
                End If
            Next
			Before_Kubun = cboBoxD(0).Tag(cboBoxD(0).SelectedIndex)

            '***************************************************************************
            'メーカーコンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT maker_cd,maker_name FROM MTB_MAKER "
            mStrSQL &= "WHERE del_flg = 0 OR "
            mStrSQL = mStrSQL & "maker_cd = " & .Fields("maker_cd").Value & " "
            mStrSQL &= "ORDER BY dsp_num"

            'メーカー名をコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(1))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "メーカーコンボボックス設定")
                Exit Function
            End If

            'メーカーコンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(1).Items.Count - 1
				If StrComp(cboBoxD(1).Tag(i), .Fields("maker_cd").Value) = 0 Then
					cboBoxD(1).SelectedIndex = i
                    Exit For
                End If
            Next
			Before_Maker = cboBoxD(1).Tag(cboBoxD(1).SelectedIndex)

            '***************************************************************************
            '自店カテゴリコンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
            mStrSQL &= "WHERE ctg_cd >= '1000' AND "
            mStrSQL &= "del_flg = 0 OR "
            mStrSQL = mStrSQL & "ctg_cd = '" & .Fields("store_ctgcd").Value & "' "
            mStrSQL &= "ORDER BY dsp_num"

            '自店カテゴリをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(2), mJtnCtg_CD, True)

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "自店カテゴリコンボボックス設定")
                Exit Function
            End If

            '自店カテゴリコンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(2).Items.Count - 1
				If StrComp(cboBoxD(2).Tag(i).ToString, IIf(IsNull6(.Fields("store_ctgcd").Value), "", .Fields("store_ctgcd").Value.ToString)) = 0 Then
					cboBoxD(2).SelectedIndex = i
					Exit For
				End If
            Next

            '***************************************************************************
            'カタログカテゴリコンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
			mStrSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
            mStrSQL &= "WHERE ctg_cd < '1000' AND "
            mStrSQL &= "del_flg = 0 OR "
            mStrSQL = mStrSQL & "ctg_cd = '" & .Fields("cat_ctgcd").Value & "' "
            mStrSQL &= "ORDER BY dsp_num"

            'カタログカテゴリをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(3), mCtg_CD, True)

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "カタログカテゴリコンボボックス設定")
                Exit Function
            End If

            'カタログカテゴリコンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(3).Items.Count - 1
				If StrComp(cboBoxD(3).Tag(i).ToString, IIf(IsNull6(.Fields("cat_ctgcd").Value), "", .Fields("cat_ctgcd").Value.ToString)) = 0 Then
					cboBoxD(3).SelectedIndex = i
					Exit For
				End If
			Next

            '***************************************************************************
            '登録地区コンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT rgtarea_cd,rgtarea FROM MTB_RGTAREA "
            mStrSQL &= "WHERE del_flg = 0 OR "
            mStrSQL = mStrSQL & "rgtarea = " & IIf(CShort(IsNull6(.Fields("gds_rgtarea").Value)), "Null", "'" & .Fields("gds_rgtarea").Value & "'") & " "
            mStrSQL &= "ORDER BY dsp_num"

            '登録地区をコンボボックスに設定
            '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(20), , True)
            '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "登録地区コンボボックス設定")
                Exit Function
            End If

            '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
            '登録地区コンボボックスの選択レコードを設定
			For i = 0 To cboBox(20).Items.Count - 1
				If StrComp(cboBox(20).Items(i).ToString, IIf(IsNull6(.Fields("gds_rgtarea").Value), "", .Fields("gds_rgtarea").Value)) = 0 Then
					cboBox(20).SelectedIndex = i
					Exit For
				End If
            Next
            '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////

            '***************************************************************************
            '自賠責、任意、盗難保険会社コンボボックス作成
            '***************************************************************************
            '自賠責保険会社ＳＱＬ文作成
            mStrSQL = "SELECT insco_cd,insco_nm FROM MTB_INSCO "
            mStrSQL &= "WHERE del_flg = 0 OR "
			mStrSQL = mStrSQL & "insco_cd = " & IIf(CShort(IsNull6(.Fields("gds_calfncco").Value)), "Null", .Fields("gds_calfncco").value) & " "
            mStrSQL &= "ORDER BY dsp_num"

            '自賠責保険会社をコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(13), , True)

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "自賠責保険会社コンボボックス設定")
                Exit Function
            End If

            '自賠責保険会社コンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(13).Items.Count - 1
				If StrComp(cboBoxD(13).Tag(i), .Fields("gds_calfncco").Value) = 0 Then
					cboBoxD(13).SelectedIndex = i
                    Exit For
                End If
            Next

            '任意保険会社ＳＱＬ文作成
            mStrSQL = "SELECT insco_cd,insco_nm FROM MTB_INSCO "
            mStrSQL &= "WHERE del_flg = 0 OR "
			mStrSQL = mStrSQL & "insco_cd = " & IIf(CShort(IsNull6(.Fields("gds_optfncco").Value)), "Null", .Fields("gds_optfncco").value) & " "
            mStrSQL &= "ORDER BY dsp_num"

            '任意保険会社をコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(14), , True)

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "任意保険会社コンボボックス設定")
                Exit Function
            End If

            '自賠責保険会社コンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(14).Items.Count - 1
				If StrComp(cboBoxD(14).Tag(i), .Fields("gds_optfncco").Value) = 0 Then
					cboBoxD(14).SelectedIndex = i
                    Exit For
                End If
            Next

            '盗難保険会社ＳＱＬ文作成
            mStrSQL = "SELECT insco_cd,insco_nm FROM MTB_INSCO "
            mStrSQL &= "WHERE del_flg = 0 OR "
			mStrSQL = mStrSQL & "insco_cd = " & IIf(CShort(IsNull6(.Fields("gds_thftfncco").Value)), "Null", .Fields("gds_thftfncco").value) & " "
            mStrSQL &= "ORDER BY dsp_num"

            '盗難保険会社をコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(15), , True)

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Deldata_SetComboBox", CStr(Err.Number), "盗難保険会社コンボボックス設定")
                Exit Function
            End If

            '自賠責保険会社コンボボックスの選択レコードを設定
			For i = 0 To cboBoxD(15).Items.Count - 1
				If StrComp(cboBoxD(15).Tag(i), .Fields("gds_thftfncco").Value) = 0 Then
					cboBoxD(15).SelectedIndex = i
                    Exit For
                End If
            Next
        End With

        '正常終了の返り値をセット
        Return True

    End Function

    '----------------------------------------------------------
    ' 概要          コンボボックスの設定（手入力データ追加）
    ' 担当者        橋本  真矢
    ' 製造担当者名
    ' ﾊﾟﾗﾒｰﾀ
    ' 引数名     I/O     引数型      コメント
    ' 戻値          true:正常終了 false:異常終了
    ' 履歴          新規作成：2001/09/21
    '----------------------------------------------------------
    Private Function KJ07_Inputdata_SetComboBox() As Boolean

        Dim iRtn As Short '処理結果

        On Error Resume Next
        Err.Clear()

        '返り値の初期化
        KJ07_Inputdata_SetComboBox = False

        With mObjRec
            '***************************************************************************
            '機種コンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT COUNT(gds_cd), gds_model FROM MTB_GDSINF GROUP BY gds_model"

            '機種データをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(4))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Inputdata_SetComboBox", CStr(Err.Number), "機種コンボボックス設定")
                Exit Function
            End If

            '機種コンボボックスの選択レコードを設定
            If IsNull6(.Fields("gds_model").Value) Then
                cboBox(4).Text = ""
            Else
                cboBox(4).Text = .Fields("gds_model").Value
            End If
            Before_Kishu = cboBox(4).Text

            '***************************************************************************
            'タイプコンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT COUNT(gds_cd), gds_type FROM MTB_GDSINF GROUP BY gds_type"

            '機種データをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(5))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Inputdata_SetComboBox", CStr(Err.Number), "タイプコンボボックス設定")
                Exit Function
            End If

            '機種コンボボックスの選択レコードを設定
            If IsNull6(.Fields("gds_type").Value) Then
                cboBox(5).Text = ""
            Else
                cboBox(5).Text = .Fields("gds_type").Value
            End If
            Before_Type = cboBox(5).Text

            '***************************************************************************
            'カラーコンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT COUNT(gds_cd), gds_clr FROM MTB_GDSINF GROUP BY gds_clr"

            '機種データをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(6))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Inputdata_SetComboBox", CStr(Err.Number), "カラーコンボボックス設定")
                Exit Function
            End If

            '機種コンボボックスの選択レコードを設定
            If IsNull6(.Fields("gds_clr").Value) Then
                cboBox(6).Text = ""
            Else
                cboBox(6).Text = .Fields("gds_clr").Value
            End If
            Before_Color = cboBox(6).Text

            '***************************************************************************
            '年式コンボボックス作成
            '***************************************************************************
            'ＳＱＬ文作成
            mStrSQL = "SELECT COUNT(gds_cd), gds_year FROM MTB_GDSINF GROUP BY gds_year"

            '機種データをコンボボックスに設定
            iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(7))

            If iRtn <> 0 Then
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "KJ07_Inputdata_SetComboBox", CStr(Err.Number), "年式コンボボックス設定")
                Exit Function
            End If

            '機種コンボボックスの選択レコードを設定
            If IsNull6(.Fields("gds_year").Value) Then
                cboBox(7).Text = ""
            Else
                cboBox(7).Text = .Fields("gds_year").Value
            End If
            Before_Year = cboBox(7).Text

            '***************************************************************************
            'その他項目内容コンボボックス作成
            '***************************************************************************
            'その他項目内容１コンボボックスの選択レコードを設定
            If IsNull6(.Fields("opthedcont_gds1").Value) Then
                cboBox(16).Text = ""
            Else
                cboBox(16).Text = .Fields("opthedcont_gds1").Value
            End If

            'その他項目内容２コンボボックスの選択レコードを設定
            If IsNull6(.Fields("opthedcont_gds2").Value) Then
                cboBox(17).Text = ""
            Else
                cboBox(17).Text = .Fields("opthedcont_gds2").Value
            End If

            'その他項目内容３コンボボックスの選択レコードを設定
            If IsNull6(.Fields("opthedcont_gds3").Value) Then
                cboBox(18).Text = ""
            Else
                cboBox(18).Text = .Fields("opthedcont_gds3").Value
            End If

            'その他項目内容４コンボボックスの選択レコードを設定
            If IsNull6(.Fields("opthedcont_gds4").Value) Then
                cboBox(19).Text = ""
            Else
                cboBox(19).Text = .Fields("opthedcont_gds4").Value
            End If

            '***************************************************************************
            '排気量コンボボックス作成
            '***************************************************************************
            '排気量コンボボックスの選択レコードを設定
			imNum(2).Value = CDec(.Fields("gds_ted").Value)

        End With

        '正常終了の返り値をセット
        Return True

    End Function

    '-------------------------------------
    ' 概要          最終更新日時チェック処理
    ' 担当者        小岩  貴志
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/04
    '-------------------------------------
    Private Function Last_Update_Check() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        '返り値の初期化
        Last_Update_Check = False

        '車両情報ＳＱＬ文作成
        mStrSQL = "SELECT COUNT(*) AS ChkDateNum FROM TTB_GDSINF"
        mStrSQL &= " WHERE gds_frmhed = "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL &= ZZ00_Com.com_convSQL(imText(1).Text, False) 'フレームナンバーHEAD
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= " AND gds_frmno = "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL &= ZZ00_Com.com_convSQL(imText(2).Text, False) 'フレームナンバー
        '///// 2002/06/18 故障対応-E /////
        mStrSQL = mStrSQL & " AND last_update = #" & mHSTLast_Update & "#"

        '共通レコードセット作成処理を呼び出す
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        '処理結果の判定
        If iRtn = 0 Then
            If mObjRec.Fields("ChkDateNum").Value = 1 Then
                '１レコードヒットした場合、処理結果を正常とする
                Last_Update_Check = True
            Else
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Last_Update_Check", CStr(Err.Number), "車両情報最終更新日時チェック")
            End If
        ElseIf iRtn = 1 Then
            '他端末更新エラー
            ZZ00_Com.com_showMessage("K000E12", mFrm_id, iRtn, Form_Id, "Last_Update_Check")
        Else
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Last_Update_Check", CStr(Err.Number), "車両情報最終更新日時チェック")
        End If

        'レコードセット開放
        mObjRec.Close()
        mObjRec = Nothing

    End Function

    '-------------------------------------
    ' 概要          最終更新日時チェック処理
    ' 担当者        小岩  貴志
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/04
    '           　　修正　　：2005/02/07  SAGARA Ver4.0対応(調整項目7)
    '-------------------------------------
    Private Function Order_Check() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()
        Order_Check = True
        '修理商談
        '///// 2002/06/18 故障対応-S /////
        '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
        '｢商談ｽﾃｰﾀｽ＝見積｣かつ｢見積有効期限>=ｼｽﾃﾑ日付｣または｢商談ｽﾃｰﾀｽ＝受付｣の場合は保有車削除は行わない
        mStrSQL = "SELECT COUNT(*) AS Rec_Cnt FROM TTB_RPRSTD where cst_cd = " & ZZ00_Com.com_convSQL(imText(0).Text) & " and gds_frmhed = " & ZZ00_Com.com_convSQL(imText(1).Text, False) & " and gds_frmno = " & ZZ00_Com.com_convSQL(imText(2).Text, False) & " and del_flg = 0 and cst_cd = " & ZZ00_Com.com_convSQL(gStrCst_cd) & " and " & " ((bsn_statcd = '20' and rpr_estlmt >= #" & Format6(Now, "YYYY/MM/DD") & "# ) or bsn_statcd = '21')"
        '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
        '///// 2002/06/18 故障対応-E /////
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn > 1 Then
            iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Last_Update_Check RPR", CStr(Err.Number), "修理商談有無チェック " & iRtn)
        Else
            If mObjRec.Fields("Rec_Cnt").Value > 0 Then
                Order_Check = False
                iRtn = ZZ00_Com.com_showMessage("KJ07E24", mFrm_id, iRtn, "修理商談に")
                mObjRec.Close()
                mObjRec = Nothing
                Exit Function
            End If
        End If
        '製品商談
        '///// 2002/06/18 故障対応-S /////
        '********<< 2005/02/07 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
        '｢商談ｽﾃｰﾀｽ＝見積｣かつ｢見積有効期限>=ｼｽﾃﾑ日付｣または｢商談ｽﾃｰﾀｽ＝受付｣の場合は保有車削除は行わない
        mStrSQL = "SELECT COUNT(*) AS Rec_Cnt FROM TTB_BSNSTD where used_gds_frmhed = " & ZZ00_Com.com_convSQL(imText(1).Text, False) & " and used_gds_frmno = " & ZZ00_Com.com_convSQL(imText(2).Text, False) & " and del_flg = 0 and cst_cd = " & ZZ00_Com.com_convSQL(gStrCst_cd) & " and " & " ((bsn_statcd = '10' and gds_estlmt >= #" & Format6(Now, "YYYY/MM/DD") & "# ) or bsn_statcd = '11')"
        '********<< 2005/02/07 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
        '///// 2002/06/18 故障対応-E /////
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn > 1 Then
            iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Last_Update_Check RPR", CStr(Err.Number), "製品商談有無チェック " & iRtn)
        Else
            If mObjRec.Fields("Rec_Cnt").Value > 0 Then
                Order_Check = False
                iRtn = ZZ00_Com.com_showMessage("KJ07E24", mFrm_id, iRtn, "該当車両は製品商談の下取車として")
                mObjRec.Close()
                mObjRec = Nothing
                Exit Function
            End If
        End If
    End Function

    '-------------------------------------
    '概要
    '   お客様コード別判定処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/09/22  新規作成
    '-------------------------------------
    Private Function Recordset_Check(ByRef sCst_Cd As String) As Boolean

        Dim iRtn As Short 'リターンコード

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Recordset_Check = False

        'お客様コード判定
        If sCst_Cd = "" Then
            '車両情報変更処理
            If Ttb_Gdsinf_Update() = False Then
                Exit Function
            End If

            '所有者履歴追加処理
            If Hst_Ownhst_Insert() = False Then
                Exit Function
            End If

            '正常終了
            Return True
        Else
            If imText(0).Text = sCst_Cd Then
                '自分が所有するとき
                ZZ00_Com.com_showMessage("KJ07I19", mFrm_id, 0, "", "", "", "", "")
            Else
                '他人が所有するとき
                mStrSQL = "SELECT Del_Flg FROM TTB_CSTSTD where cst_cd =" & ZZ00_Com.com_convSQL(sCst_Cd)
                iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
                If iRtn > 1 Then
                    iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Recordset_Check TTB_CSTSTD Select", CStr(Err.Number), "旧お客様情報取得 " & iRtn)
                Else
                    If mObjRec.Fields("Del_Flg").Value <> 0 Then
                        ZZ00_Com.com_showMessage("KJ07Q21", mFrm_id, iRtn, "", "", "", "", "")
                        If iRtn = MsgBoxResult.Ok Then
                            '車両情報変更処理
                            If Ttb_Gdsinf_Update() = False Then
                                Exit Function
                            End If

                            '所有者履歴更新処理
                            If Hst_Ownhst_Update(sCst_Cd, 1) = False Then
                                Exit Function
                            End If

                            '所有者履歴追加処理
                            If Hst_Ownhst_Insert() = False Then
                                Exit Function
                            End If
                            '正常終了
                            Recordset_Check = True
                        End If
                        mObjRec.Close()
                        mObjRec = Nothing
                        Exit Function
                    Else
                        ZZ00_Com.com_showMessage("KJ07E25", mFrm_id, iRtn)
                    End If
                End If
            End If
        End If

    End Function

    '-------------------------------------
    ' 概要          レコードセット開放
    ' 担当者        小岩  貴志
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

        mObjRec.Close()
        mObjRec = Nothing

    End Sub

    '-------------------------------------
    '概要
    '   コンボボックス作成
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '-------------------------------------
    Private Function Set_ComboBox() As Boolean

        Dim recSet_Sonota As ADODB.RecordSet 'ＡＤＯレコードセット（作業用）
        Dim iRtn As Short 'リターンコード
        Dim i As Short 'カウンタ変数

        Dim strSQL(10) As String
        Dim cboCombo(10) As Object
        Dim SpaceFg(10) As Boolean

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        Set_ComboBox = False

        strSQL(1) = "SELECT gds_grpcd,gds_grpnm FROM MTB_GDSTYPE WHERE del_flg = 0 ORDER BY dsp_num "
        strSQL(2) = "SELECT maker_cd,maker_name FROM MTB_MAKER WHERE del_flg = 0 ORDER BY dsp_num"
        strSQL(3) = "SELECT rgtarea_cd,rgtarea FROM MTB_RGTAREA WHERE del_flg = 0 ORDER BY dsp_num"
        strSQL(4) = "SELECT insco_cd,insco_nm FROM MTB_INSCO WHERE del_flg = 0 ORDER BY dsp_num"
        strSQL(5) = "SELECT insco_cd,insco_nm FROM MTB_INSCO WHERE del_flg = 0 ORDER BY dsp_num"
        strSQL(6) = "SELECT insco_cd,insco_nm FROM MTB_INSCO WHERE del_flg = 0 ORDER BY dsp_num"
        strSQL(7) = "SELECT opthedcont_gdscd,opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 1 ORDER BY dsp_num"
        strSQL(8) = "SELECT opthedcont_gdscd,opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 2 ORDER BY dsp_num"
        strSQL(9) = "SELECT opthedcont_gdscd,opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 3 ORDER BY dsp_num"
        strSQL(10) = "SELECT opthedcont_gdscd,opthedcont_gds FROM MTB_OPTHEDCONTGDS WHERE opthed_gdscd = 4 ORDER BY dsp_num"

        cboCombo(1) = cboBoxD(0)
        cboCombo(2) = cboBoxD(1)
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
        cboCombo(3) = cboBox(20)
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
        cboCombo(4) = cboBoxD(13)
        cboCombo(5) = cboBoxD(14)
        cboCombo(6) = cboBoxD(15)
        cboCombo(7) = cboBox(16)
        cboCombo(8) = cboBox(17)
        cboCombo(9) = cboBox(18)
        cboCombo(10) = cboBox(19)

        SpaceFg(1) = False
        SpaceFg(2) = False
        SpaceFg(3) = True
        SpaceFg(4) = True
        SpaceFg(5) = True
        SpaceFg(6) = True
        SpaceFg(7) = False
        SpaceFg(8) = False
        SpaceFg(9) = False
        SpaceFg(10) = False

        iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, strSQL, cboCombo, , SpaceFg)
        If iRtn <> 0 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_ComboBox", CStr(Err.Number), "カタログカテゴリコンボボックス設定 ")
            Exit Function
        End If

        mStrSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG WHERE ctg_cd >= '1000' ORDER BY dsp_num"
        iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(2), mJtnCtg_CD, True)
        If iRtn <> 0 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_ComboBox", CStr(Err.Number), "カタログカテゴリコンボボックス設定 ")
            Exit Function
        End If

        mStrSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG WHERE ctg_cd < '1000' ORDER BY dsp_num"
        iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBoxD(3), mCtg_CD, True)
        If iRtn <> 0 Then
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_ComboBox", CStr(Err.Number), "カタログカテゴリコンボボックス設定 ")
            Exit Function
        End If

        mStrSQL = "SELECT opthed_gdsnm FROM MTB_OPTHEDGDS ORDER BY opthed_gdscd"

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", recSet_Sonota)

        If iRtn = 0 Then
            'その他（車両）項目名をラベルにセット
            recSet_Sonota.MoveFirst()
            For i = 9 To 12
                lblSonota1(i).Caption = recSet_Sonota.Fields("opthed_gdsnm").Value
                recSet_Sonota.MoveNext()
            Next
        ElseIf iRtn = 1 Then
            'その他項目名に空白をセット
            For i = 9 To 12
                lblSonota1(i).Caption = ""
            Next
        Else
            'エラーメッセージ表示
            iRtn = ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_ComboBox", CStr(Err.Number), "その他項目（車両）名称表示")
            'レコードセットをクローズ
            recSet_Sonota.Close()
            recSet_Sonota = Nothing
            Return False
        End If

        'レコードセットをクローズ
        recSet_Sonota.Close()
        recSet_Sonota = Nothing

        '正常終了の返り値をセット
        Return True

    End Function

    '-------------------------------------
    ' 概要          コンボボックスＬｏｎｇコード値取得処理
    ' 担当者        小岩  貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   ObjText         ,I,     コントロール
    ' 引数名     I/O     引数型      コメント
    ' 戻値          編集されたＳＱＬ文
    ' 履歴          新規作成：2001/09/05
    '-------------------------------------
    Private Function Set_ComboLngCd(ByRef ObjText As Object) As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If ObjText Is Nothing Or ObjText.Text = "" Then
            'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
            Return "Null,"
        Else
            'それ以外の時,配列のコードを編集
			Return "" & ObjText.Tag(ObjText.SelectedIndex) & ","
        End If

    End Function

    '-------------------------------------
    ' 概要          コンボボックスＬｏｎｇテキストセット
    ' 担当者        小岩  貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   ObjText         ,I,     コントロール
    '   Rec_Field       ,I,     データフィールド
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/05
    '-------------------------------------
    Private Sub Set_ComboLngList(ByRef ObjText As VB6ComboBox, ByRef Rec_Field As ADODB.Field)

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        Dim Index As Short '配列

        'Ｎｕｌｌ値以外の時
        If Not IsNull6(Rec_Field.Value) = True Then
            'コンボボックスのリストカウントで該当するデータをループする。
			For Index = 0 To ObjText.Items.Count - 1
				If ObjText.Tag(Index) = Rec_Field.Value Then
                    ObjText.Text = ZZ00_Com.com_convSQL(ObjText.List(Index), False)
                    Exit For
                End If
            Next
        End If

    End Sub

    '-------------------------------------
    ' 概要          コンボボックスＳｔｒｉｎｇコード値取得処理
    ' 担当者        小岩  貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   ObjText         ,I,     コントロール
    '   str_cd          ,I,     配列コード
    ' 引数名     I/O     引数型      コメント
    ' 戻値          編集されたＳＱＬ文
    ' 履歴          新規作成：2001/08/24
    '-------------------------------------
    Private Function Set_ComboStrCd(ByRef ObjText As Object, ByRef str_cd() As String) As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If ObjText Is Nothing Or ObjText.Text = "" Then
            'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
            Return "Null,"
        Else
            'それ以外の時,配列のコードを編集
			'Return "" & ZZ00_Com.com_convSQL(str_cd(ObjText.SelectedIndex + 1), False) & ","
			Return "" & ZZ00_Com.com_convSQL(ObjText.Tag(ObjText.SelectedIndex), False) & ","
		End If

    End Function

    '-------------------------------------
    ' 概要          コンボボックスＳｔｒｉｎｇテキストセット
    ' 担当者        小岩  貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   ObjText         ,I,     コントロール
    '   Rec_Field       ,I,     データフィールド
    '   str_cd          ,I,     配列コード
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/04
    '-------------------------------------
    Private Sub Set_ComboStrList(ByRef ObjText As VB6ComboBox, ByRef Rec_Field As ADODB.Field, ByRef str_cd() As String)

        On Error Resume Next
        Err.Clear()

        Dim Index As Short '配列

        'Ｎｕｌｌ値以外の時
        If Not IsNull6(Rec_Field.Value) = True Then
            'コンボボックスのリストカウントで該当するデータをループする。
            For Index = 1 To UBound6(str_cd)
                If str_cd(Index) = Rec_Field.Value Then
                    ObjText.Text = ZZ00_Com.com_convSQL(ObjText.List(Index - 1), False)
                    Exit For
                End If
            Next
        End If

    End Sub

    '-------------------------------------
    ' 概要          閉じるボタン以外抑止処理
    ' 担当者        橋本  真矢
    ' ﾊﾟﾗﾒｰﾀ        なし
    ' 引数名     I/O     引数型      コメント
    ' 戻値          なし
    ' 履歴          新規作成：2001/09/21
    '-------------------------------------
    Private Sub set_ContNotUse()

        Dim Index As Short
        Dim cboCombo As Object = Nothing

        On Error Resume Next
        Err.Clear()

        For Each cboCombo In cboBox
            cboCombo.Enabled = False
        Next

        For Each cboCombo In cboBoxD
            cboCombo.Enabled = False
        Next

        For Index = 0 To 9
            imDate(Index).Enabled = False
        Next

        For Index = 0 To 2
            imNum(Index).Enabled = False
        Next

        For Index = 0 To 13
            imText(Index).Enabled = False
        Next

        For Index = 0 To 3
            optButton(Index).Enabled = False
        Next

        cmdCstSel.Enabled = False
        cmdDel.Enabled = False
        cmdGrddel.Enabled = False
        cmdGrdreg.Enabled = False
        cmdLarge.Enabled = False
        cmdReg.Enabled = False
        cmdSelect.Enabled = False
        cmdRePreview.Enabled = False
        grdRireki.Enabled = False

    End Sub

    '--------------------------------------
    '概要
    '   ＤＢグリット初期設定処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/09/04  新規作成
    '--------------------------------------
    Private Function Set_Dbgrid_Recordset() As Boolean

        Dim iRtn As Short 'リターンコード
        Dim i As Short

        On Error Resume Next
        Err.Clear()

        Set_Dbgrid_Recordset = False

        'フレームナンバーがない場合はレコードセットを作らない
        If gStrGds_FrmH <> "" Then

            '作業用車両履歴ＳＱＬ文作成
            mStrSQL = "SELECT TOP 50 gds_hstdate, gds_milarge, gds_hsttype, gds_hst, bsn_cd, bsn_statcd, "
            mStrSQL &= "gds_hstcd, gds_frmhed, gds_frmno, gds_mdltypenm, hstrgt_typecd, "
            mStrSQL &= "cntrgt_typecd, del_flg, last_update "
            mStrSQL &= "FROM htb_gdshst "
            mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(gStrGds_FrmH) & " AND "
            mStrSQL = mStrSQL & "      gds_frmno  = " & ZZ00_Com.com_convSQL(gStrGds_FrmN) & " "
            mStrSQL &= "ORDER BY gds_hstdate DESC, gds_milarge DESC"

            'レコードセット取得
            iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjTmpRec)

            If iRtn = 0 Or iRtn = 1 Then

                '**** << 2004/02/03 NAGAI-EDIT-START (VER 3.00) >> ****
                'グリッド設定
                If mObjTmpRec.RecordCount > 100 Then '100件以上データが存在する場合
                    grdRireki.VirtualData = False '全てのデータを取得する
                End If
                '**** << 2004/02/03 NAGAI-EDIT-E N D (VER 3.00) >> ****

                'グリッドのデータソースにレコードセットを設定
                'MODIFIED yamano
                'grdRireki.DataSource = mObjTmpRec
                'grdRireki.DataSource = Nothing
                ZZ00_Com.SetGridVB6VSFlex(grdRireki, mObjTmpRec) 'データソース設定(ラッパー用)
            Else
                'エラーメッセージ表示
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_Dbgrid_Recordset", CStr(Err.Number), "作業用ＤＢ車両履歴テーブルセレクト", "")
                Exit Function
            End If

        End If

        '全ての読み込んだ行に"読込"マークをつける
        For i = 1 To grdRireki.Rows - 1
            grdRireki.RowData(i) = VSFlex7.RowStatusSettings.flexrsUpdated
        Next

        If grdRireki.Rows - 1 < 1 Then
            cmdGrddel.Enabled = False
        End If

        'グリッドの書式設定処理を呼び出す
        Call Set_DbgridData()
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_Dbgrid_Recordset", CStr(Err.Number), "作業用ＤＢ車両履歴テーブルセレクト", "")
            Exit Function
        End If

        mDeletedGridData = Nothing
        mDeletedGridData = New Collection()

        Return True

    End Function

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
    Private Sub Set_DbgridData()

        Dim Index As Short '配列カウント
        Dim Rst As ADODB.Recordset
        Dim Ret As Short
        Dim iRtn As Short

        On Error Resume Next
        Err.Clear()

        With grdRireki
            .Redraw = VSFlex7.RedrawSettings.flexRDNone

            DoEvents6()

            '列名設定
            .TextMatrix(0, 0) = "日付"
            .TextMatrix(0, 1) = "走行距離(Km)"
            .TextMatrix(0, 2) = "区分"
            .TextMatrix(0, 3) = "内容"
            .TextMatrix(0, 4) = "ご商談番号"
            .TextMatrix(0, 5) = "ｽﾃｰﾀｽ"

            '列幅設定
            '.ColWidth(0) = 1200
            '.ColWidth(1) = 1200
            '.ColWidth(2) = 1000
            '.ColWidth(3) = 4600
            '.ColWidth(4) = 1200
            '.ColWidth(5) = 900
            .ColWidth(0) = .Width * (11 / 103)
            .ColWidth(1) = .Width * (12 / 103)
            .ColWidth(2) = .Width * (10 / 103)
            .ColWidth(3) = .Width * (44 / 103)
            .ColWidth(4) = .Width * (12 / 103)
            .ColWidth(5) = .Width * (10 / 103)
            .ColHidden(6) = True '車両履歴番号
            .ColHidden(7) = True 'フレームナンバーHEAD
            .ColHidden(8) = True 'フレームナンバー
            .ColHidden(9) = True '商品機種タイプ名
            .ColHidden(10) = True '履歴区分コード
            .ColHidden(11) = True '登録区分コード
            .ColHidden(12) = True '削除フラグ
            .ColHidden(13) = True '最終更新日付

            .FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
            .FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter

            .ColAlignment(1) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '書式設定
            '.ColEditMask(0) = "0000/00/00"
            .ColFormat(0) = "yyyy/mm/dd"

            .ColComboList(2) = " |"
            Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, "SELECT rprtype FROM MTB_RPRTYPE ORDER BY dsp_num", "", Rst)
            If Ret > 1 Then
                ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_DbgridData", CStr(Err.Number), "コンボ作成エラー", "")
                Exit Sub
            End If
            Do While Not Rst.EOF
                .ColComboList(2) = .ColComboList(2) & Rst.Fields("rprtype").Value & "|"
                Rst.MoveNext()
            Loop
            .ColComboList(5) = "#10;見積|#11;成約|#12;売上|#20;見積|#21;受付|#22;売上|#32;クイック|#42;自賠責登録|#13;見積取消|#14;成約取消|#15;売上取消|#23;見積取消|#24;受付取消|#25;売上取消"

            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            .ColData(0) = Array6("10", False, "0123456789/_")
            .ColData(1) = Array6("6", False, "0123456789")
            .ColData(2) = Array6("16", False, "")
            .ColData(3) = Array6("60", False, "")
            .ColData(4) = Array6("0", True, "")
            .ColData(5) = Array6("0", True, "")
            .ColData(6) = Array6("0", True, "")
            .ColData(7) = Array6("0", True, "")
            .ColData(8) = Array6("0", True, "")
            .ColData(9) = Array6("0", True, "")
            .ColData(10) = Array6("0", True, "")
            .ColData(11) = Array6("0", True, "")
            .ColData(12) = Array6("0", True, "")
            .ColData(13) = Array6("0", True, "")

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect

        End With

        'modified yukuta start
        '入力不可（イベント制御ではなく初期設定で定義）
        CType(grdRireki, C1.Win.C1FlexGrid.C1FlexGrid).Cols(4).AllowEditing = False     'ご商談番号
        CType(grdRireki, C1.Win.C1FlexGrid.C1FlexGrid).Cols(5).AllowEditing = False     'ｽﾃｰﾀｽ
        'modified yukuta end
    End Sub

    '--------------------------------------
    '概要
    '   画面項目設定
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '--------------------------------------
    Private Function Set_FormData() As Boolean

        Dim iRtn As Short 'リターンコード
        Dim Index As Short '配列
        Dim i As Short '汎用カウンタ
        Dim strSQL As String = "" 'ＳＱＬ文

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        Set_FormData = False

        mStrSQL = "SELECT last_update "
        mStrSQL &= "FROM ttb_cststd "
        mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text)) & " AND "
        mStrSQL &= "del_flg = 0"

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 0 Then
            'お客様情報の最終更新日時を保存する
            mCstLast_Update = Format6(mObjRec.Fields("last_update").Value, "YYYY/MM/DD hh:nn:ss")
        Else
            'お客様情報が存在しない、もしくは何らかのエラーが発生した場合
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_FormData", CStr(Err.Number), "お客様情報セレクト")
            mObjRec = Nothing
            Exit Function
        End If

        'レコードセットを開放する
        mObjRec.Close()
        mObjRec = Nothing

        '新規データ登録の場合（引継ぎ情報にﾌﾚｰﾑﾅﾝﾊﾞｰがない場合）
        If gStrGds_FrmH = "" Then
            '画面のデザインを変更する
            ' MODIFIED tada start
            imText(1).BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバーＨＡＥＤ（３Ｄ）･･･入力可
            imText(2).BorderStyle = Windows.Forms.BorderStyle.Fixed3D 'フレームナンバー（３Ｄ）･･･入力可
            'modified yukuta start
            'imText(1).Enabled = True 'フレームナンバーＨＡＥＤ(活性)･･･入力可
            'imText(2).Enabled = True 'フレームナンバー(活性)･･･入力可
            imText(1).ReadOnly = False 'フレームナンバーＨＡＥＤ(編集可)
            imText(2).ReadOnly = False 'フレームナンバー(編集可)
            imText(1).ForeColor = Color.Black 'フレームナンバーＨＡＥＤ(テキストカラー：黒)
            imText(2).ForeColor = Color.Black 'フレームナンバー(テキストカラー：黒)
            'modified yukuta end
            cmdDel.Enabled = False '削除ボタン(非活性)
            cmdCstSel.Enabled = True '商品選択ボタン（活性）…選択可
            imdate(10).Value = Format6(Now, "YYYY/MM/DD") '保有開始年月日デフォルト(システム日付)

            '返り値を正常として処理を抜ける
            Return True
        End If

        '車両情報ＳＱＬ文作成
        mStrSQL = "SELECT * "
        mStrSQL &= "FROM ttb_gdsinf "
        '///// 2002/06/18 故障対応-S /////
        'modified yukuta start
        'mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " AND "
        'mStrSQL = mStrSQL & "gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " AND "
        mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(gStrGds_FrmH, False) & " AND "
        mStrSQL = mStrSQL & "gds_frmno = " & ZZ00_Com.com_convSQL(gStrGds_FrmN, False) & " AND "
        'modified yukuta end
        mStrSQL &= "del_flg = 0"
        '///// 2002/06/18 故障対応-E /////

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 0 Then
            'ＤＢより取得した車両情報を画面に表示する
            '削除データ追加型コンボボックスの作成を行う
            If KJ07_Deldata_SetComboBox() = False Then
                mObjRec = Nothing
                Exit Function
            End If

            '手入力データ追加型コンボボックスの作成を行う
            If KJ07_Inputdata_SetComboBox() = False Then
                mObjRec = Nothing
                Exit Function
            End If

            '残り項目（コンボボックス以外）の表示を行う
            With mObjRec
                If .Fields("gds_usedcd").Value = "0" Then '新中区分コード
                    optButton(2).Value = True
                Else
                    optButton(3).Value = True
                End If

                If .Fields("gds_salestypecd").Value = "0" Then '自店他店区分
                    optButton(0).Value = True
                Else
                    optButton(1).Value = True
                End If

				imText(5).Text = IIf(CShort(IsNull6(.Fields("hm_model").Value)), "", .Fields("hm_model").value)	'社内機種
				imText(7).Text = IIf(CShort(IsNull6(.Fields("hm_type").Value)), "", .Fields("hm_type").value) '社内タイプ
				imText(12).Text = IIf(CShort(IsNull6(.Fields("hm_hes").Value)), "", .Fields("hm_hes").value) 'ＨＥＳ名
				imText(3).Text = IIf(CShort(IsNull6(.Fields("gds_enghed").Value)), "", .Fields("gds_enghed").value)	'エンジンHAED
				imText(4).Text = IIf(CShort(IsNull6(.Fields("gds_engno").Value)), "", .Fields("gds_engno").value) 'エンジンナンバー
				imText(6).Text = IIf(CShort(IsNull6(.Fields("gds_rgtkana").Value)), "", .Fields("gds_rgtkana").value) '登録番号(かな)
				imText(13).Text = IIf(CShort(IsNull6(.Fields("gds_rgtno").Value)), "", .Fields("gds_rgtno").value) '登録番号(番号)
				imDate(0).Value = IIf(CShort(IsNull6(.Fields("gds_salesdate").Value)), "", .Fields("gds_salesdate").value) 'お買い上げ年月日
				imNum(0).Text = Format6(IIf(CShort(IsNull6(.Fields("gds_salesamt").Value)), Null6, .Fields("gds_salesamt").Value), "##,###,###")	'お買上金額
				imDate(2).Value = IIf(CShort(IsNull6(.Fields("gds_rgtdate").Value)), "", .Fields("gds_rgtdate").value) '登録年月日
				imDate(1).Value = IIf(CShort(IsNull6(.Fields("gds_rgtfstdate").Value)), "", .Fields("gds_rgtfstdate").value) '初年度登録年月日
				imDate(3).Value = IIf(CShort(IsNull6(.Fields("gds_motlmt").Value)), "", .Fields("gds_motlmt").value) '車検期限
				imNum(1).Text = IIf(CShort(IsNull6(.Fields("gds_milarge").Value)), "", .Fields("gds_milarge").Value)	'走行距離
				imDate(4).Value = IIf(CShort(IsNull6(.Fields("gds_chkdate").Value)), "", .Fields("gds_chkdate").value) '次回点検年月日
				imDate(5).Value = IIf(CShort(IsNull6(.Fields("gds_callmt").Value)), "", .Fields("gds_callmt").value) '自賠責期限
				imText(8).Text = IIf(CShort(IsNull6(.Fields("gds_calno").Value)), "", .Fields("gds_calno").value) '自賠責証明書番号
				imDate(6).Value = IIf(CShort(IsNull6(.Fields("gds_optlmt").Value)), "", .Fields("gds_optlmt").value) '任意保険期限
				imText(9).Text = IIf(CShort(IsNull6(.Fields("gds_optno").Value)), "", .Fields("gds_optno").value) '任意保険証明書番号
				imDate(7).Value = IIf(CShort(IsNull6(.Fields("gds_thftlmt").Value)), "", .Fields("gds_thftlmt").value) '盗難保険期限
				imText(10).Text = IIf(CShort(IsNull6(.Fields("gds_thftno").Value)), "", .Fields("gds_thftno").value) '盗難保険証明書番号
				imText(11).Text = IIf(CShort(IsNull6(.Fields("gds_crmrgtno").Value)), "", .Fields("gds_crmrgtno").value) 'Ｇ防犯登録ナンバー

                mHSTLast_Update = Format6(.Fields("last_update").Value, "YYYY/MM/DD hh:nn:ss") '最終更新日付

                '画像ファイルの存在チェック
                If (Dir6(mImagePath & "\" & .Fields("gds_pict").Value) <> "") And (Not IsNull6(.Fields("gds_pict").Value)) Then
                    'イメージコントロールのﾌﾟﾛﾊﾟﾃｨのstrechをtrueにして画像をロードする
                    imgPhoto.Stretch = True '写真

                    '画像ファイルをTEMPにコピー
                    'TEMPフォルダの存在チェック（ない場合は作成する）
                    If Dir6(mWk_Path, FileAttribute.Directory) = "" Then
                        MkDir((mWk_Path))
                    End If

                    'ファイルのコピー
                    FileCopy(mImagePath & "\" & .Fields("gds_pict").Value, mWk_Path & "\TempGds")

                    '画像の表示
                    imgPhoto.Picture = LoadPicture6(mWk_Path & "\TempGds")
                    imgPhoto.Tag = mImagePath & "\" & .Fields("gds_pict").Value
                    cmdDeletePicture.Enabled = True
                End If

                '画面のデザインを変更する
                cmdDel.Enabled = True '削除ボタン(活性)
                cmdCstSel.Enabled = False '商品選択ボタン（非活性）
                'modified yukuta start
                'imText(1).Enabled = False 'フレームナンバーＨＡＥＤ(非活性)
                'imText(2).Enabled = False 'フレームナンバー(非活性)
                imText(1).ReadOnly = True 'フレームナンバーＨＡＥＤ(読み取り専用)
                imText(2).ReadOnly = True 'フレームナンバー(読み取り専用)
                imText(1).ForeColor = Color.Gray 'フレームナンバーＨＡＥＤ(テキストカラー：グレー)
                imText(2).ForeColor = Color.Gray 'フレームナンバー(テキストカラー：グレー)
                'modified yukuta end
                ' MODIFIED tada start
                imText(1).BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバーＨＡＥＤ（フラット）
                imText(2).BorderStyle = Windows.Forms.BorderStyle.FixedSingle 'フレームナンバー（フラット）
                ' MODIFIED tada end
            End With
        Else
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_FormData", CStr(Err.Number), "車両情報セレクト", "")
            mObjRec = Nothing
            Exit Function
        End If

        'レコードセットを開放する
        mObjRec.Close()
        mObjRec = Nothing

        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_S/////
        '所有者情報ＳＱＬ文作成
        mStrSQL = "SELECT own_strdate "
        mStrSQL &= "FROM HST_OWNHST "
        'modified yukuta start
        'mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " AND "
        'mStrSQL = mStrSQL & "own_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " AND "
        mStrSQL = mStrSQL & "WHERE own_frmhed = " & ZZ00_Com.com_convSQL(gStrGds_FrmH, False) & " AND "
        mStrSQL = mStrSQL & "own_frmno = " & ZZ00_Com.com_convSQL(gStrGds_FrmN, False) & " AND "
        'modified yukuta end
        '///// 2003/05/27 故障管理No.001 対応_S/////
        mStrSQL &= "own_enddate IS NULL AND del_flg = 0"
        '///// 2003/05/27 故障管理No.001 対応_E/////

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 0 Then
            '保有開始年月日をセットする
            imDate(10).Value = Format6(mObjRec.Fields("own_strdate").Value, "YYYY/MM/DD")
        Else
            '保有車情報が存在しない、もしくは何らかのエラーが発生した場合
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_FormData", CStr(Err.Number), "保有車履歴セレクト")
            mObjRec = Nothing
            Exit Function
        End If

        mObjRec.Close()
        mObjRec = Nothing
        '///// 2002/11/12 江崎 Ver2.01 調整項目No306対応_E/////

        '既存の車両データを更新した場合の修理履歴表示の再設定
        If kizon_flg = "yes" Then
            'グリッドからの切断
            grdRireki.DataSource = Nothing
        End If

        '**** << 2009/01/27 YUKUTA-ADD-START (VER 5.00) >> ****
        '保証ＩＤ取得ＳＱＬ文作成
        mStrSQL = "SELECT gds_asrid "
        mStrSQL &= "FROM TTB_WRRID "
        mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        'modified yukuta start
        'mStrSQL = mStrSQL & "  AND gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        'mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
        mStrSQL = mStrSQL & "  AND gds_frmhed = " & ZZ00_Com.com_convSQL(gStrGds_FrmH, False) & " "
        mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(gStrGds_FrmN, False) & " "
        'modified yukuta end
        mStrSQL &= "  AND del_flg = 0 "

        'レコードセット
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)

        If iRtn = 0 Then
            '保証ＩＤをセットする
			imText(15).Text = IIf(CShort(IsNull6(mObjRec.Fields("gds_asrid").Value)), "", mObjRec.Fields("gds_asrid").value)
        ElseIf iRtn = 1 Then
            '保証ＩＤに空白をセットする
            imText(15).Text = ""
        Else
            '保有車情報が存在しない、もしくは何らかのエラーが発生した場合
            'エラーメッセージ表示
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Set_FormData", CStr(Err.Number), "保証ＩＤ取得")
            mObjRec = Nothing
            Exit Function
        End If

        mObjRec.Close()
        mObjRec = Nothing
        '**** << 2009/01/27 YUKUTA-ADD-E N D (VER 5.00) >> ****

        '正常終了
        Return True

    End Function

    '--------------------------------------
    '概要
    '   画面項目初期化処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/09/15  新規作成
    '--------------------------------------
    Private Function Set_KJ07_FormInit() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        Set_KJ07_FormInit = False

        'コンボボックス作成処理を呼び出す
        If Set_ComboBox() = False Then
            Exit Function
        End If

        '画面項目設定処理を呼び出す
        imgPhoto.Picture = LoadPicture6()
        If Set_FormData() = False Then
            Exit Function
        End If

        'グリッド初期設定処理を呼び出す
        If Set_Dbgrid_Recordset() = False Then
            Exit Function
        End If

        Return True

    End Function

    '-------------------------------------
    ' 概要          レングスチェック処理
    ' 担当者        小岩  貴志
    ' 製造担当者名
    'ﾊﾟﾗﾒｰﾀ
    '   ObjText         ,I,     コントロール
    ' 引数名     I/O     引数型      コメント
    ' 戻値          編集されたＳＱＬ文
    ' 履歴          新規作成：2001/08/24
    '-------------------------------------
    Private Function Set_ObjText(ByRef ObjText As Object) As String

        'エラー抑止
        On Error Resume Next
        Err.Clear()

        If TypeOf ObjText Is GrapeCity.Win.Editors.GcDate Then
            If ObjText Is Nothing Or ObjText.Value Is Nothing Then
                Return "Null,"
            Else
                Return "" & ZZ00_Com.com_convSQL(ObjText.Text, False) & ","
            End If
        ElseIf ObjText Is Nothing Or ObjText.Text = "" Then
            'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
            Return "Null,"
        Else
            'それ以外の時,コンボックスのテキストを編集
            Return "" & ZZ00_Com.com_convSQL(ObjText.Text, False) & ","
        End If

    End Function

    '-------------------------------------
    ' 概要          レコードセット編集処理
    ' 担当者        小岩  貴志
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

        If IsNull6(Rec_Field.Value) Or Rec_Field.Value = "" Then
            'オブジェクトがＮＵＬＬの時,ＮＵＬＬ値を編集
            Return "Null,"
        Else
            'それ以外の時,配列のコードを編集
            Return "" & ZZ00_Com.com_convSQL(Trim(Rec_Field.Value), False) & ","
        End If

    End Function

    '--------------------------------------
    '概要
    '  コンボボックスの絞りこみを行う
    '担当者
    '   橋本  真矢
    'ﾊﾟﾗﾒｰﾀ
    '引数名  I/O           コメント
    'index    I            コンボボックスのインデックス
    '戻り値
    '   成功：0  失敗：1
    '履歴
    '           2001/09/21          新規作成
    '--------------------------------------
    Private Function SqueezeCmb(ByRef Index As Short) As Boolean

        Dim iRtn As Short '関数戻り値
        Dim recSet_Combo_ctg As ADODB.RecordSet 'ＡＤＯレコードセット
        Dim sName As String = "" '一時退避用文字列
        Dim i As Short '汎用カウンタ

        On Error Resume Next

        '返り値を初期化
        SqueezeCmb = False

        '次のコンボと自店カテゴリ、カタログカテゴリのカレントデータを退避しておく
        Select Case Index
            Case 4
                sName = cboBox(4).Text
            Case 5
                sName = cboBox(5).Text
            Case 6
                sName = cboBox(6).Text
            Case 7
                sName = cboBox(7).Text
        End Select

        '各コンボボックスの絞込みを行う
        Select Case Index
            Case 4
                'メーカー(1)選択 → 機種(4)のコンボを絞り込む
                'SQL文作成
                mStrSQL = "SELECT COUNT(gds_cd), gds_model "
                mStrSQL &= "FROM MTB_GDSINF "
                mStrSQL &= "WHERE True "
                If cboBoxD(0).Text <> "" Then
					mStrSQL = mStrSQL & "AND gds_typecd = " & cboBoxD(0).Tag(cboBoxD(0).SelectedIndex) & " "
                End If
                If cboBoxD(1).Text <> "" Then
					mStrSQL = mStrSQL & "AND maker_cd = " & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & " "
                End If
                mStrSQL &= "GROUP BY gds_model"

                '機種コンボボックスの設定
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(4))

                '退避データの設定
                cboBox(4).Text = sName

            Case 5
                '機種(4)選択 → タイプ(5)のコンボを絞り込む
                'SQL文作成
                mStrSQL = "SELECT COUNT(gds_cd),gds_type"
                mStrSQL &= " FROM MTB_GDSINF WHERE"
                '条件句を作成
                'メーカー
                If cboBoxD(1).Text <> "" Then
					mStrSQL = mStrSQL & " maker_cd = " & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & " AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboBox(4).Text = "" Then
                    mStrSQL &= "gds_model IS NULL"
                Else
                    mStrSQL = mStrSQL & "gds_model =" & ZZ00_Com.com_convSQL(cboBox(4).Text)
                End If
                mStrSQL &= " GROUP BY gds_type "

                'タイプコンボボックスの設定
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(5))

                '退避データの設定
                cboBox(5).Text = sName

            Case 6
                'タイプ(5)選択 → カラー(6)のコンボを絞り込む
                'SQL文作成
                mStrSQL = "SELECT COUNT(gds_cd),gds_clr "
                mStrSQL &= " FROM MTB_GDSINF WHERE"
                '条件句を作成
                'メーカー
				If cboBox(5).SelectedIndex <> True Then
					mStrSQL = mStrSQL & " maker_cd = " & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & " AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboBox(4).Text = "" Then
                    mStrSQL &= " gds_model IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_model = " & ZZ00_Com.com_convSQL(cboBox(4).Text) & " AND "
                End If
                'タイプ(空文字はNULLに読み替える)
                If cboBox(5).Text = "" Then
                    mStrSQL &= " gds_type IS NULL "
                Else
                    mStrSQL = mStrSQL & " gds_type = " & ZZ00_Com.com_convSQL(cboBox(5).Text)
                End If
                mStrSQL &= " GROUP BY gds_clr"

                'カラーコンボボックスの設定
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(6))

                '退避データの設定
                cboBox(6).Text = sName

            Case 7
                'カラー(6)選択 → 年式(7)のコンボを絞り込む
                'SQL文作成
                mStrSQL = "SELECT COUNT(gds_cd),gds_year "
                mStrSQL &= " FROM MTB_GDSINF WHERE"
                '条件区を作成
                'メーカー
                If cboBoxD(1).Text <> "" Then
					mStrSQL = mStrSQL & " maker_cd = " & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & " AND "
                End If
                '機種(空文字はNULLに読み替える)
                If cboBox(4).Text = "" Then
                    mStrSQL &= " gds_model IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_model = " & ZZ00_Com.com_convSQL(cboBox(4).Text) & " AND "
                End If
                'タイプ(空文字はNULLに読み替える)
                If cboBox(5).Text = "" Then
                    mStrSQL &= " gds_type IS NULL AND "
                Else
                    mStrSQL = mStrSQL & " gds_type = " & ZZ00_Com.com_convSQL(cboBox(5).Text) & " AND "
                End If
                'カラー(空文字はNULLに読み替える)
                If cboBox(6).Text = "" Then
                    mStrSQL &= " gds_clr IS NULL "
                Else
                    mStrSQL = mStrSQL & " gds_clr = " & ZZ00_Com.com_convSQL(cboBox(6).Text)
                End If
                mStrSQL &= " GROUP BY gds_year"

                'カラーコンボボックスの設定
                iRtn = ZZ00_Com.com_setComboData(gdbSysConnection, mStrSQL, cboBox(7))

                '退避データの設定
                cboBox(7).Text = sName
        End Select

        '正常終了の返り値をセット
        Return True

    End Function

    '-------------------------------------
    '概要
    '   お客様基本情報更新処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '-------------------------------------
    Private Function Ttb_Cststd_Update() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        Ttb_Cststd_Update = False

        'お客様基本情報のＳＥＬＥＣＴ文作成
        mStrSQL = "SELECT last_update FROM TTB_CSTSTD "
        mStrSQL = mStrSQL & "WHERE cst_cd  =  " & ZZ00_Com.com_convSQL(Trim(imText(0).Text)) & "  " 'お客様コード
        mStrSQL &= "AND del_flg = 0 " '削除フラグ
        iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
        If iRtn <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Cststd_Update", CStr(Err.Number), "お客様基本情報テーブルセレクト")
            Call Recordset_Close()
            Exit Function
        End If

        '************************************************************************
        ''最終更新日排他チェック
        '************************************************************************
        If mCstLast_Update = Format6(mObjRec.Fields("last_update").Value, "YYYY/MM/DD hh:nn:ss") Then
            mStrSQL = "UPDATE  TTB_CSTSTD SET last_update = '" & Format6(Now, "yyyy/mm/dd hh:nn:ss") & "' "
            mStrSQL = mStrSQL & ",cst_lstcntdate = '" & Format6(Now, "yyyy/mm/dd hh:nn:ss") & "' "
            mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text)) & " "
            mStrSQL &= "AND  del_flg = 0 "
            gdbSysConnection.Execute((mStrSQL))

            If Err.Number = 0 Then
                '正常終了
                Ttb_Cststd_Update = True
            Else
                If Err.Number = -2147467259 Then
                    'エラーメッセージ
                    ZZ00_Com.com_showMessage("K000E12", mFrm_id, iRtn, "Ttb_Cststd_Update")
                Else
                    ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, "Ttb_Cststd_Update")
                End If
            End If
        Else
            'エラーメッセージ
            ZZ00_Com.com_showMessage("K000E12", mFrm_id, iRtn, "Ttb_Cststd_Update")
        End If

        'レコードセット開放
        Call Recordset_Close()

    End Function

    '-------------------------------------
    '概要
    '   車両情報削除処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '-------------------------------------
    Private Function Ttb_Gdsinf_Delete() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        '返り値を初期化
        Ttb_Gdsinf_Delete = False

        '車両情報のＵＰＤＡＴＥ文作成
        mStrSQL = "UPDATE  TTB_GDSINF SET "
        mStrSQL &= "cst_cd = Null, " 'お客様コード
        mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
        mStrSQL &= "WHERE gds_frmhed = "
        '///// 2002/06/18 故障対応-S /////
        '    mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(imText(1).Text) & " "                      'フレームナンバーHEAD
        mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(imText(1).Text, False) & " " 'フレームナンバーHEAD
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= "AND gds_frmno = "
        '///// 2002/06/18 故障対応-S /////
        '    mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(imText(2).Text) & " "                      'フレームナンバー
        mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(imText(2).Text, False) & " " 'フレームナンバー
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= "AND del_flg = 0" '削除フラグ

        'ＵＰＤＡＴＥ文を実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Gdsinf_Delete", CStr(Err.Number), "車両情報テーブル削除")
            Exit Function
        End If

        '表示写真の削除（画面殻からの削除）
        imgPhoto.Picture = Nothing
        cmdDeletePicture.Enabled = False

        'システムファイルからの削除
        If Dir6(mImagePath & "\" & Trim(imText(1).Text) & Trim(imText(2).Text), FileAttribute.Normal) <> "" Then
            Kill((mImagePath & "\" & Trim(imText(1).Text) & Trim(imText(2).Text)))
        End If

        '正常終了の返り値をセット
        Return True

    End Function

	'-------------------------------------
	'概要
	'   車両情報追加処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/08/24  新規作成
	'-------------------------------------
	Private Function Ttb_Gdsinf_Insert() As Boolean
		
		Dim iRtn As Short 'リターンコード
		
		On Error Resume Next
		Err.Clear()
		
		Ttb_Gdsinf_Insert = False
		
		'車両情報のＩＮＳＥＲＴ文作成
		mStrSQL = "INSERT INTO TTB_GDSINF ("
		mStrSQL &= "cst_cd,gds_usedcd,gds_typecd,gds_salestypecd,maker_cd,"
		mStrSQL &= "cat_ctgcd,store_ctgcd,gds_model,gds_type,gds_clr,"
		mStrSQL &= "gds_year,hm_model,hm_type,hm_hes,gds_frmhed,gds_frmno,"
		mStrSQL &= "gds_enghed,gds_engno,gds_ted,gds_rgtarea,gds_rgtkana,"
		mStrSQL &= "gds_rgtno,gds_salesdate,gds_salesamt,gds_rgtdate,gds_rgtfstdate,"
		mStrSQL &= "gds_motlmt,gds_milarge,gds_chkdate,gds_callmt,gds_calfncco,"
		mStrSQL &= "gds_calno,gds_optlmt,gds_optfncco,gds_optno,gds_thftlmt,"
		mStrSQL &= "gds_thftfncco,gds_thftno,gds_crmrgtno,gds_pict,opthedcont_gdscd1,"
		mStrSQL &= "opthedcont_gds1,opthedcont_gdscd2,opthedcont_gds2,opthedcont_gdscd3,"
		mStrSQL &= "opthedcont_gds3,opthedcont_gdscd4,opthedcont_gds4,del_flg,last_update"
		mStrSQL &= ") "
		mStrSQL &= "VALUES"
		mStrSQL = mStrSQL & "(" & ZZ00_Com.com_convSQL(Trim(imText(0).Text)) & "," 'お客様コード
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(IIf(CShort(optButton(2).Value), "0", "1")) & "," '新中区分コード
		mStrSQL = mStrSQL & "" & cboBoxD(0).Tag(cboBoxD(0).SelectedIndex) & ","	'商品区分コード
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(IIf(CShort(optButton(0).Value), "0", "1")) & "," '自店他店区分コード
		mStrSQL = mStrSQL & "" & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & ","	'メーカーコード
		mStrSQL &= Set_ComboStrCd(cboBoxD(3), mCtg_CD) 'カタログカテゴリコード
		mStrSQL &= Set_ComboStrCd(cboBoxD(2), mJtnCtg_CD) '自店カテゴリコード"
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(cboBox(4).Text), False) & "," '商品機種
		mStrSQL &= Set_ObjText(cboBox(5)) '商品タイプ
		mStrSQL &= Set_ObjText(cboBox(6)) '商品カラー
		mStrSQL &= Set_ObjText(cboBox(7)) '年式
		mStrSQL &= Set_ObjText(imText(5)) '社内機種
		mStrSQL &= Set_ObjText(imText(7)) '社内タイプ
		mStrSQL &= Set_ObjText(imText(12)) 'ＨＥＳ名
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & "," 'フレームナンバーHEAD
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & "," 'フレームナンバー
		mStrSQL &= Set_ObjText(imText(3)) 'エンジンナンバーHEAD
		mStrSQL &= Set_ObjText(imText(4)) 'エンジンナンバー
		If imNum(2).Value Is Nothing Then
			mStrSQL &= "Null,"
		Else
			mStrSQL = mStrSQL & CStr(imNum(2).Value) & ", " '排気量
		End If
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
		mStrSQL &= Set_ObjText(cboBox(20)) '登録番号(地区)
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
		mStrSQL &= Set_ObjText(imText(6)) '登録番号(かな)
		mStrSQL &= Set_ObjText(imText(13)) '登録番号(番号)
		mStrSQL &= Set_ObjText(imDate(0)) 'お買上年月日
		If Trim(imNum(0).Value) = "" Or imNum(0).Value Is Nothing Then
			mStrSQL &= "Null," 'お買上金額
		Else
			mStrSQL = mStrSQL & imNum(0).Value & ", " 'お買上金額
		End If
		mStrSQL &= Set_ObjText(imDate(2)) '登録年月日
		mStrSQL &= Set_ObjText(imDate(1)) '初年度登録年月日
		mStrSQL &= Set_ObjText(imDate(3)) '車検期限
		mStrSQL &= Set_ObjText(imNum(1)) '走行距離
		mStrSQL &= Set_ObjText(imDate(4)) '次回点検年月日
		mStrSQL &= Set_ObjText(imDate(5)) '自賠責期限
		mStrSQL &= Set_ComboLngCd(cboBoxD(13)) '自賠責保険会社番号
		mStrSQL &= Set_ObjText(imText(8)) '自賠責証明書番号
		mStrSQL &= Set_ObjText(imDate(6)) '任意保険期限
		mStrSQL &= Set_ComboLngCd(cboBoxD(14)) '任意保険会社番号
		mStrSQL &= Set_ObjText(imText(9)) '任意保険証明書番号
		mStrSQL &= Set_ObjText(imDate(7)) '盗難保険期限
		mStrSQL &= Set_ComboLngCd(cboBoxD(15)) '盗難保険会社番号
		mStrSQL &= Set_ObjText(imText(10)) '盗難保険証明書番号
		mStrSQL &= Set_ObjText(imText(11)) 'Ｇ防犯登録ナンバー
		'写真
		If GetPictureHandle6(imgPhoto.Picture) = 0 Then
			mStrSQL &= "Null,"
		Else
			mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text & imText(2).Text), False) & ","
		End If
		
		mStrSQL &= "1," 'その他１項目名コード
		mStrSQL &= Set_ObjText(cboBox(16)) 'その他１内容
		mStrSQL &= "2," 'その他２項目名コード
		mStrSQL &= Set_ObjText(cboBox(17)) 'その他２内容
		mStrSQL &= "3," 'その他３項目名コード
		mStrSQL &= Set_ObjText(cboBox(18)) 'その他３内容
		mStrSQL &= "4," 'その他４項目名コード
		mStrSQL &= Set_ObjText(cboBox(19)) 'その他４内容
		mStrSQL &= "0," '削除フラグ
		mStrSQL = mStrSQL & "'" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "')" '最終更新日時
		
		'ＩＮＳＥＲＴ文を実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number <> 0 Then
            'エラーメッセージ
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Gdsinf_Insert", CStr(Err.Number), "車両情報テーブル追加", "")
            Exit Function
        End If

        'ファイルの登録
        If GetPictureHandle6(imgPhoto.Picture) <> 0 Then
            FileCopy(mWk_Path & "\TempGds", mImagePath & "\" & Trim(imText(1).Text) & Trim(imText(2).Text))
        End If

        '処理結果判定
        If Err.Number = 0 Then
            '正常終了
            Return True
        Else
            'エラーメッセージ
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Gdsinf_Insert", CStr(Err.Number), "写真データ取込処理", "")
        End If

    End Function

    '-------------------------------------
    '概要
    '   車両情報更新処理
    '担当者
    '   小岩  貴志
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '返り値
    '   異常終了なら、FALSE
    '   正常終了なら、TRUE
    '履歴
    '   2001/08/24  新規作成
    '-------------------------------------
    Private Function Ttb_Gdsinf_Update() As Boolean

        Dim iRtn As Short 'リターンコード

        On Error Resume Next
        Err.Clear()

        Ttb_Gdsinf_Update = False

        '車両情報のＵＰＤＡＴＥ文作成◆
        mStrSQL = "UPDATE  TTB_GDSINF SET "
        mStrSQL = mStrSQL & "cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & "," 'お客様コード
        mStrSQL = mStrSQL & "gds_usedcd = " & IIf(CShort(optButton(2).Value), "'0'", "'1'") & "," '新中区分コード
		mStrSQL = mStrSQL & "gds_typecd = " & cboBoxD(0).Tag(cboBoxD(0).SelectedIndex) & "," '商品区分コード
        mStrSQL = mStrSQL & "gds_salestypecd =" & IIf(CShort(optButton(0).Value), "'0'", "'1'") & "," '自店他店区分コード
		mStrSQL = mStrSQL & "maker_cd = " & cboBoxD(1).Tag(cboBoxD(1).SelectedIndex) & "," 'メーカーコード
        mStrSQL = mStrSQL & "cat_ctgcd =" & Set_ComboStrCd(cboBoxD(3), mCtg_CD) 'カタログカテゴリコード
        mStrSQL = mStrSQL & "store_ctgcd =" & Set_ComboStrCd(cboBoxD(2), mJtnCtg_CD) '自店カテゴリコード
        mStrSQL = mStrSQL & "gds_model =" & Set_ObjText(cboBox(4)) '商品機種
        mStrSQL = mStrSQL & "gds_type =" & Set_ObjText(cboBox(5)) '商品タイプ
        mStrSQL = mStrSQL & "gds_clr =" & Set_ObjText(cboBox(6)) '商品カラー
        mStrSQL = mStrSQL & "gds_year =" & Set_ObjText(cboBox(7)) '年式
        mStrSQL = mStrSQL & "hm_model =" & Set_ObjText(imText(5)) '社内機種
        mStrSQL = mStrSQL & "hm_type =" & Set_ObjText(imText(7)) '社内タイプ
        mStrSQL = mStrSQL & "hm_hes =" & Set_ObjText(imText(12)) 'ＨＥＳ名
        mStrSQL = mStrSQL & "gds_enghed =" & Set_ObjText(imText(3)) 'エンジンナンバーHEAD
        mStrSQL = mStrSQL & "gds_engno =" & Set_ObjText(imText(4)) 'エンジンナンバー
        If imNum(2).Value Is Nothing Then
            mStrSQL &= "gds_ted = NULL,"
        Else
            mStrSQL = mStrSQL & "gds_ted =" & CStr(imNum(2).Value) & ", " '排気量"
        End If
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
        mStrSQL = mStrSQL & "gds_rgtarea =" & Set_ObjText(cboBox(20)) '登録番号(地区)
        '/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
        mStrSQL = mStrSQL & "gds_rgtkana =" & Set_ObjText(imText(6)) '登録番号(かな)
        mStrSQL = mStrSQL & "gds_rgtno =" & Set_ObjText(imText(13)) '登録番号(番号)
        mStrSQL = mStrSQL & "gds_salesdate =" & Set_ObjText(imDate(0)) 'お買上年月日
        If Trim(imNum(0).Value) = "" Or imNum(0).Value Is Nothing Then
            mStrSQL &= "gds_salesamt =NULL, "
        Else
            mStrSQL = mStrSQL & "gds_salesamt =" & imNum(0).Value & ", " 'お買上金額
        End If
        mStrSQL = mStrSQL & "gds_rgtdate =" & Set_ObjText(imDate(2)) '登録年月日
        mStrSQL = mStrSQL & "gds_rgtfstdate =" & Set_ObjText(imDate(1)) '初年度登録年月日
        mStrSQL = mStrSQL & "gds_motlmt =" & Set_ObjText(imDate(3)) '車検期限
        mStrSQL = mStrSQL & "gds_milarge =" & Set_ObjText(imNum(1)) '走行距離
        mStrSQL = mStrSQL & "gds_chkdate =" & Set_ObjText(imDate(4)) '次回点検年月日
        mStrSQL = mStrSQL & "gds_callmt =" & Set_ObjText(imDate(5)) '自賠責期限
        mStrSQL = mStrSQL & "gds_calfncco =" & Set_ComboLngCd(cboBoxD(13)) '自賠責保険会社番号
        mStrSQL = mStrSQL & "gds_calno =" & Set_ObjText(imText(8)) '自賠責証明書番号
        mStrSQL = mStrSQL & "gds_optlmt =" & Set_ObjText(imDate(6)) '任意保険期限
        mStrSQL = mStrSQL & "gds_optfncco =" & Set_ComboLngCd(cboBoxD(14)) '任意保険会社番号
        mStrSQL = mStrSQL & "gds_optno =" & Set_ObjText(imText(9)) '任意保険証明書番号
        mStrSQL = mStrSQL & "gds_thftlmt =" & Set_ObjText(imDate(7)) '盗難保険期限
        mStrSQL = mStrSQL & "gds_thftfncco =" & Set_ComboLngCd(cboBoxD(15)) '盗難保険会社番号
        mStrSQL = mStrSQL & "gds_thftno =" & Set_ObjText(imText(10)) '盗難保険証明書番号
        mStrSQL = mStrSQL & "gds_crmrgtno =" & Set_ObjText(imText(11)) 'Ｇ防犯登録ナンバー
        If GetPictureHandle6(imgPhoto.Picture) = 0 Then '写真
            mStrSQL &= "gds_pict = Null,"
        Else
            mStrSQL = mStrSQL & "gds_pict =" & ZZ00_Com.com_convSQL(Trim(imText(1).Text & imText(2).Text), False) & ","
        End If

        mStrSQL &= "opthedcont_gdscd1 = 1," 'その他１項目名コード
        mStrSQL = mStrSQL & "opthedcont_gds1 =" & Set_ObjText(cboBox(16)) 'その他１内容
        mStrSQL &= "opthedcont_gdscd2 = 2," 'その他２項目名コード
        mStrSQL = mStrSQL & "opthedcont_gds2 =" & Set_ObjText(cboBox(17)) 'その他２内容
        mStrSQL &= "opthedcont_gdscd3 = 3," 'その他３項目名コード
        mStrSQL = mStrSQL & "opthedcont_gds3 =" & Set_ObjText(cboBox(18)) 'その他３内容
        mStrSQL &= "opthedcont_gdscd4 = 4," 'その他４項目名コード
        mStrSQL = mStrSQL & "opthedcont_gds4 =" & Set_ObjText(cboBox(19)) 'その他４内容
        '///// 2002/5/29 HSY2-0005による修正-S /////
        mStrSQL &= "del_flg = 0," '削除フラグ
        '///// 2002/5/29 HSY2-0005による修正-E /////
        mStrSQL = mStrSQL & "last_update  =  '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
        mStrSQL &= "WHERE gds_frmhed =  "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " " 'フレームナンバーHEAD
        '///// 2002/06/18 故障対応-E /////
        mStrSQL &= "AND   gds_frmno  = "
        '///// 2002/06/18 故障対応-S /////
        mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " " 'フレームナンバー
        '///// 2002/06/18 故障対応-E /////

        '///// 2002/5/29 HSY2-0005による修正-S /////
        '///// 2002/5/29 HSY2-0005による修正-E /////

        'ＵＰＤＡＴＥ文を実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        '処理結果判定
        If Err.Number <> 0 Then
            'エラーメッセージ
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Gdsinf_Update", CStr(Err.Number), "車両情報テーブル更新", "")
            Exit Function
        End If

        'ファイルの登録
        If GetPictureHandle6(imgPhoto.Picture) <> 0 Then
            FileCopy(mWk_Path & "\TempGds", mImagePath & "\" & Trim(imText(1).Text) & Trim(imText(2).Text))
        ElseIf Len6(imgPhoto.Tag) <> 0 Then
            Kill(imgPhoto.Tag)
        End If

        '' ''**** << 2009/01/28 YUKUTA-ADD-START (VER 5.00) >> ****
        '' ''**** << 2009/01/28 YUKUTA-ADD-E N D (VER 5.00) >> ****

        '処理結果判定
        If Err.Number = 0 Then
            '正常終了
            Return True
        Else
            'エラーメッセージ
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_Gdsinf_Update", CStr(Err.Number), "車両情報更新処理", "")
        End If

    End Function

	'-------------------------------------
	'概要
	'   車両情報追加処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2001/08/24  新規作成
	'-------------------------------------
	Private Function Ttb_GdsinfCheck() As Boolean
		
		Dim iRtn As Short 'リターンコード
		Dim sCst_Cd As String = "" 'お客様コード
		
		On Error Resume Next
		Err.Clear()
		
		Ttb_GdsinfCheck = False
		
		'車両情報ＳＱＬ文作成
		mStrSQL = "SELECT cst_cd FROM  TTB_GDSINF "
		mStrSQL &= "WHERE "
		mStrSQL &= "gds_frmhed = " 'フレームナンバーＨＡＥＤ
		'///// 2002/06/18 故障対応による修正-S /////
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
		'///// 2002/06/18 故障対応による修正-E /////
		mStrSQL &= "AND  gds_frmno =  " 'フレームナンバー
		'///// 2002/06/18 故障対応による修正-S /////
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
		'///// 2002/06/18 故障対応による修正-E /////
		'///// 2002/5/29 HSY2-0005による修正-S /////
		'///// 2002/5/29 HSY2-0005による修正-E /////
		
		'レコードセット
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		
		If iRtn = 0 Then
				sCst_Cd = IIf(CShort(IsNull6(mObjRec.Fields("cst_cd").Value)), "", mObjRec.Fields("cst_cd").value)
		Else
			sCst_Cd = ""
		End If
		
		'開放
		Call Recordset_Close()
		
		If Err.Number <> 0 Or iRtn = 2 Or iRtn = 3 Then
			'エラーメッセージ表示
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "Ttb_GdsinfCheck", CStr(Err.Number), "車両情報テーブルセレクト")
			Exit Function
		End If
		
		'レコードが０件の時
		If iRtn = 1 Then
			'車両情報新規追加処理
			If Ttb_Gdsinf_Insert() = False Then
				Exit Function
			End If
			
			'所有者履歴追加処理
			If Hst_Ownhst_Insert() = False Then
				Exit Function
			End If
		Else
			kizon_flg = "yes"
			'レコードが１件の時
			'お客様コード別判定処理
			If Recordset_Check(sCst_Cd) = False Then
				Exit Function
			End If
		End If
		
		'修理履歴システムデータベース更新処理
		If Htb_Gdshst_Insert() = False Then
			Exit Function
		End If
		
		'正常終了
		Return True
		
	End Function

	'-------------------------------------
	'概要
	'   画面情報退避
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Sub PushDisplayItem()
		
		On Error Resume Next
		Err.Clear()
		
		mDisplayItem(1) = optButton(0).Value
		mDisplayItem(2) = cboBoxD(0).Text
		mDisplayItem(3) = optButton(2).Value
		mDisplayItem(4) = cboBoxD(1).Text
		mDisplayItem(5) = cboBox(4).Text
		mDisplayItem(6) = cboBox(5).Text
		mDisplayItem(7) = cboBox(6).Text
		mDisplayItem(8) = cboBox(7).Text
		mDisplayItem(9) = cboBoxD(2).Text
		mDisplayItem(10) = cboBoxD(3).Text
		mDisplayItem(11) = imText(1).Text
		mDisplayItem(12) = imText(2).Text
		mDisplayItem(13) = imText(3).Text
		mDisplayItem(14) = imText(4).Text
		mDisplayItem(15) = imNum(2).Text
		mDisplayItem(16) = imNum(1).Text
        mDisplayItem(17) = imdate(0).Text
		mDisplayItem(18) = imNum(0).Text
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
		mDisplayItem(19) = cboBox(20).Text
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
		mDisplayItem(20) = imText(6).Text
		mDisplayItem(21) = imText(13).Text
        mDisplayItem(22) = imdate(1).Text
        mDisplayItem(23) = imdate(2).Text
        mDisplayItem(24) = imdate(3).Text
        mDisplayItem(25) = imdate(4).Text
        mDisplayItem(26) = imdate(5).Text
		mDisplayItem(27) = cboBoxD(13).Text
		mDisplayItem(28) = imText(8).Text
        mDisplayItem(29) = imdate(6).Text
		mDisplayItem(30) = cboBoxD(14).Text
		mDisplayItem(31) = imText(9).Text
        mDisplayItem(32) = imdate(7).Text
		mDisplayItem(33) = cboBoxD(15).Text
		mDisplayItem(34) = imText(10).Text
		mDisplayItem(35) = imText(11).Text
		mDisplayItem(36) = cboBox(16).Text
		mDisplayItem(37) = cboBox(17).Text
		mDisplayItem(38) = cboBox(18).Text
		mDisplayItem(39) = cboBox(19).Text
		If grdRireki.Rows = 1 Then
			mDisplayItem(40) = ""
		Else
            mDisplayItem(40) = grdRireki.Cell(VSFlex7.CellPropertySettings.flexcpText, grdRireki.FixedRows, grdRireki.FixedCols, grdRireki.Rows - 1, grdRireki.Cols - 1)
		End If

        'modified yukuta strat
        'mDisplayItem(41) = GetPictureHandle6(imgPhoto.Picture)
        mDisplayItem(41) = imgPhoto.Picture
        'modified yukuta end

        '**** << 2009/01/27 YUKUTA-ADD-START (VER 5.00) >> ****
		mDisplayItem(42) = imText(15).Text
		'**** << 2009/01/27 YUKUTA-ADD-E N D (VER 5.00) >> ****
		
		Err.Clear()
		
	End Sub

	'-------------------------------------
	'概要
	'   画面情報変更通知
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   戻り値          , O , False:変更なし True:変更あり
	'履歴
	'   2001/10/20  新規作成
	'-------------------------------------
	Private Function PopDisplayItem() As Boolean
		
		On Error Resume Next
		Err.Clear()
		
        Dim ChangeFg As Boolean = (mDisplayItem(1) = optButton(0).Value) And (mDisplayItem(2) = cboBoxD(0).Text) And (mDisplayItem(3) = optButton(2).Value) And (mDisplayItem(4) = cboBoxD(1).Text) And (mDisplayItem(5) = cboBox(4).Text) And (mDisplayItem(6) = cboBox(5).Text) And (mDisplayItem(7) = cboBox(6).Text) And (mDisplayItem(8) = cboBox(7).Text) And (mDisplayItem(9) = cboBoxD(2).Text) And (mDisplayItem(10) = cboBoxD(3).Text) And (mDisplayItem(11) = imText(1).Text) And (mDisplayItem(12) = imText(2).Text) And (mDisplayItem(13) = imText(3).Text) And (mDisplayItem(14) = imText(4).Text) And (mDisplayItem(15) = imNum(2).Text) And (mDisplayItem(16) = imNum(1).Text) And (mDisplayItem(17) = imdate(0).Text) And (mDisplayItem(18) = imNum(0).Text) And (mDisplayItem(19) = cboBox(20).Text) And (mDisplayItem(20) = imText(6).Text)
		
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_S /////
		'/////修正 2004/01/14 江崎 Ver3.00 調整項目No300 対応_E /////
		
        ChangeFg = ChangeFg And mDisplayItem(21) = imText(13).Text And mDisplayItem(22) = imdate(1).Text And mDisplayItem(23) = imdate(2).Text And mDisplayItem(24) = imdate(3).Text And mDisplayItem(25) = imdate(4).Text And mDisplayItem(26) = imdate(5).Text And mDisplayItem(27) = cboBoxD(13).Text And mDisplayItem(28) = imText(8).Text And mDisplayItem(29) = imdate(6).Text And mDisplayItem(30) = cboBoxD(14).Text And mDisplayItem(31) = imText(9).Text And mDisplayItem(32) = imdate(7).Text And mDisplayItem(33) = cboBoxD(15).Text And mDisplayItem(34) = imText(10).Text And mDisplayItem(35) = imText(11).Text And mDisplayItem(36) = cboBox(16).Text And mDisplayItem(37) = cboBox(17).Text And mDisplayItem(38) = cboBox(18).Text And mDisplayItem(39) = cboBox(19).Text

		If grdRireki.Rows = 1 Then
			ChangeFg = ChangeFg And mDisplayItem(40) = ""
		Else
            ChangeFg = ChangeFg And mDisplayItem(40) = grdRireki.Cell(VSFlex7.CellPropertySettings.flexcpText, grdRireki.FixedRows, grdRireki.FixedCols, grdRireki.Rows - 1, grdRireki.Cols - 1)
		End If

        'modified yukuta start
        'ChangeFg = ChangeFg And mDisplayItem(41) = GetPictureHandle6(imgPhoto.Picture)
        ChangeFg = ChangeFg And mDisplayItem(41).Equals(imgPhoto.Picture)
        'modified yukuta end

		'**** << 2009/01/27 YUKUTA-ADD-START (VER 5.00) >> ****
		ChangeFg = ChangeFg And mDisplayItem(42) = imText(15).Text
		'**** << 2009/01/27 YUKUTA-ADD-START (VER 5.00) >> ****

		PopDisplayItem = Not ChangeFg
		
		Err.Clear()
		
	End Function
	
	'--------------------------------------
	' 概要          商品情報取得
	' 担当者        鶴長政則
	' 製造担当者名
	' ﾊﾟﾗﾒｰﾀ        なし
	' 引数名     I/O     引数型      コメント
	' 戻値          なし
	' 履歴          新規作成：2001/08/24
	'--------------------------------------
	Private Function Gds_Value_Get() As Short
		
		Dim Ret As Short '関数戻り値格納用
		Dim PshBtn As Short '押しボタン格納用
		Dim RS As ADODB.RecordSet 'ＡＤＯレコードセット
		Dim sqlCommand As String = "" 'SQL文字列編集領域
		Dim Wk_Kubun As String = ""
		Dim Wk_Maker As String = ""
		Dim Wk_Kishu As String = ""
		Dim Wk_Type As String = ""
		Dim Wk_Color As String = ""
		Dim Wk_Year As String = ""
		Dim n As Integer
		
		On Error Resume Next 'エラー抑止
		Err.Clear()
		
		Gds_Value_Get = SUCCESS
		
		'商品情報選択項目取得
		Wk_Kubun = cboBoxD(0).Tag(cboBoxD(0).SelectedIndex)
		Wk_Maker = cboBoxD(1).Tag(cboBoxD(1).SelectedIndex)
		Wk_Kishu = cboBox(4).Text
		Wk_Type = cboBox(5).Text
		Wk_Color = cboBox(6).Text
		Wk_Year = cboBox(7).Text
		Err.Clear()
		
		'処理必要性判定
		If Before_Kubun = Wk_Kubun And Before_Maker = Wk_Maker And Before_Kishu = Wk_Kishu And Before_Type = Wk_Type And Before_Color = Wk_Color And Before_Year = Wk_Year Then
			Exit Function
		End If
		
		'確認メッセージ出力必要性処理
		PshBtn = MsgBoxResult.No
        'modified yukuta start
        'If imText(1).Enabled = True Then 'フレームナンバー活性時
        If imText(1).ReadOnly = False Then 'フレームナンバー活性時
            'modified yukuta end
            If Len6(imText(5).Text) = 0 And Len6(imText(7).Text) = 0 And Len6(imText(12).Text) = 0 And Len6(imText(1).Text) = 0 And Len6(imText(3).Text) = 0 And String.IsNullOrEmpty(imNum(2).Value) = True And cboBoxD(2).SelectedIndex = -1 Then '未入力時(フレームナンバー含)
                PshBtn = MsgBoxResult.Yes
            End If
        Else 'フレームナンバー非活性時
            If Len6(imText(5).Text) = 0 And Len6(imText(7).Text) = 0 And Len6(imText(12).Text) = 0 And Len6(imText(3).Text) = 0 And String.IsNullOrEmpty(imNum(2).Value) = True And cboBoxD(2).SelectedIndex = -1 Then '未入力時(フレームナンバー未含)
                PshBtn = MsgBoxResult.Yes
            End If
        End If
		
		'商品情報取得
		sqlCommand = "SELECT * " & "FROM MTB_GDSINF " & "WHERE gds_typecd = " & Wk_Kubun & " AND " & "maker_cd = " & Wk_Maker & " AND " & "gds_model = " & ZZ00_Com.com_convSQL(Wk_Kishu) & " AND " & "gds_type = " & ZZ00_Com.com_convSQL(Wk_Type) & " AND " & "gds_clr = " & ZZ00_Com.com_convSQL(Wk_Color) & " AND "
		If Wk_Year = vbNullString Then
			sqlCommand &= "gds_year IS NULL"
		Else
			sqlCommand = sqlCommand & "gds_year = " & ZZ00_Com.com_convSQL(Wk_Year)
		End If
		
		Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, sqlCommand, "", RS)
		If Ret = 0 Then
			With RS
				imText(5).Text = IIf(CShort(IsNull6(.Fields("hm_model").Value)), "", .Fields("hm_model").Value)
				imText(7).Text = IIf(CShort(IsNull6(.Fields("hm_type").Value)), "", .Fields("hm_type").Value)
				imText(12).Text = IIf(CShort(IsNull6(.Fields("hm_hes").Value)), "", .Fields("hm_hes").Value)
				
				'/////修正 2004/01/26 江崎 Ver3.00 調整項目NoC31対応_S /////
                'modified yukuta start
                'If imText(1).Enabled = True Then
                If imText(1).ReadOnly = False Then
                    'modified yukuta end
                    imText(1).Text = IIf(CShort(IsNull6(.Fields("gds_frmhed").Value)), imText(1).Text, .Fields("gds_frmhed").Value)
                End If
                imText(3).Text = IIf(CShort(IsNull6(.Fields("gds_enghed").Value)), imText(3).Text, .Fields("gds_enghed").Value)
                imNum(2).Text = IIf(CShort(IsNull6(.Fields("gds_ted").Value)), imNum(2).Text, CDec(.Fields("gds_ted").Value))
                '/////修正 2004/01/26 江崎 Ver3.00 調整項目NoC31対応_E /////
                Ret = setShopCtgCmb(IIf(CShort(IsNull6(.Fields("store_ctgcd").Value)), "", .Fields("store_ctgcd").Value))
                Ret = setCatCtgCmb(IIf(CShort(IsNull6(.Fields("cat_ctgcd").Value)), "", .Fields("cat_ctgcd").Value))
                If IsNull6(.Fields("store_ctgcd").Value) = False Then
                    For n = 0 To cboBoxD(2).Items.Count - 1
                        If cboBoxD(2).Tag(n) = .Fields("store_ctgcd").Value Then
                            cboBoxD(2).SelectedIndex = n
                            Exit For
                        End If
                    Next
                End If
            End With
		Else
			imText(5).Text = "" '社内機種
			imText(7).Text = "" '社内タイプ
			imText(12).Text = "" 'HES
			
			'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC31対応_S /////
			'/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC31対応_E /////
		End If
		
		Before_Kubun = Wk_Kubun
		Before_Maker = Wk_Maker
		Before_Kishu = Wk_Kishu
		Before_Type = Wk_Type
		Before_Color = Wk_Color
		Before_Year = Wk_Year
		
		RS.Close()
		RS = Nothing
		
		Err.Clear()
		'**** << 2004/01/14 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/14 NAGAI-EDIT-E N D (VER 3.00) >> ****
		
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

	'--------------------------------------
	'概要
	'       自店カテゴリコンボ作成
	'担当者
	'       太田
	'ﾊﾟﾗﾒｰﾀ
	'   自店カテゴリコード   , I , 変換対象文字列
	'   戻り値              , O , 処理結果(Success.Failure)
	'履歴
	'   新規作成：2001/11/11
	'--------------------------------------
	Private Function setShopCtgCmb(ByRef strctgcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim strSQL As String = ""
		Dim i As Short
		Dim Ret As Short
		
		If strctgcd <> vbNullString Then
			strSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
			strSQL &= "WHERE ctg_cd >= '1000' AND "
			strSQL &= "(del_flg = 0 OR "
			strSQL = strSQL & "ctg_cd = '" & strctgcd & "')"
			strSQL &= "ORDER BY dsp_num"
		Else
			strSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
			strSQL &= "WHERE ctg_cd >= '1000' AND "
			strSQL &= "del_flg = 0 "
			strSQL &= "ORDER BY dsp_num"
		End If
		
		'自店カテゴリをコンボボックスに設定
		Ret = ZZ00_Com.com_setComboData(gdbSysConnection, strSQL, cboBoxD(2), mJtnCtg_CD, True)
		If Ret <> 0 Then
			Return FAILURE
		End If
		
		cboBoxD(2).SelectedIndex = -1
		'自店カテゴリコンボボックスの選択レコードを設定(Index０は空白なので飛ばす）
		If strctgcd <> vbNullString Then
			For i = 1 To cboBoxD(2).Items.Count - 1
				If cboBoxD(2).Tag(i).ToString = strctgcd Then
					cboBoxD(2).SelectedIndex = i
					Exit For
				End If
			Next
		End If
		
		If Err.Number <> 0 Then
			Return FAILURE
		Else
			Return SUCCESS
		End If
		
	End Function

	'--------------------------------------
	'概要
	'       カタログカテゴリコンボ作成
	'担当者
	'       太田
	'ﾊﾟﾗﾒｰﾀ
	'   カタログカテゴリコード   , I , 変換対象文字列
	'   戻り値                  , O , 処理結果(Success.Failure)
	'履歴
	'   新規作成：2001/11/11
	'--------------------------------------
	Private Function setCatCtgCmb(ByRef strctgcd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim strSQL As String = ""
		Dim i As Short
		Dim Ret As Short
		
		If strctgcd <> vbNullString Then
			strSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
			strSQL &= "WHERE ctg_cd < '1000' AND "
			strSQL &= "(del_flg = 0 OR "
			strSQL = strSQL & "ctg_cd = '" & strctgcd & "') "
			strSQL &= "ORDER BY dsp_num"
		Else
			strSQL = "SELECT ctg_cd,ctg_nm FROM MTB_CTG "
			strSQL &= "WHERE ctg_cd < '1000' AND "
			strSQL &= "del_flg = 0 "
			strSQL &= "ORDER BY dsp_num"
		End If
		
		'カタログカテゴリをコンボボックスに設定
		Ret = ZZ00_Com.com_setComboData(gdbSysConnection, strSQL, cboBoxD(3), mCtg_CD, True)
		If Ret <> 0 Then
			Return FAILURE
		End If
		
		cboBoxD(3).SelectedIndex = -1
		'自店カテゴリコンボボックスの選択レコードを設定(Index０は空白なので飛ばす）
		If strctgcd <> vbNullString Then
			For i = 1 To cboBoxD(3).Items.Count - 1
				If cboBoxD(3).Tag(i).ToString = strctgcd Then
					cboBoxD(3).SelectedIndex = i
					Exit For
				End If
			Next
		End If
		
		If Err.Number <> 0 Then
			Return FAILURE
		Else
			Return SUCCESS
		End If
		
	End Function

	Private Function GetCstName(ByVal cstcd As String) As String
		
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim strSQL As String = "SELECT cst_fstname1, cst_lstname1 FROM TTB_CSTSTD WHERE cst_cd = " & ZZ00_Com.com_convSQL(cstcd) & ""

		Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, strSQL, "", rstRecordset)
		
		If Ret > 1 Then
			Return ""
		End If
		
		If Ret = 1 Then
			Return ""
		End If
		
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_S /////
		If IsNull6(rstRecordset.Fields("cst_lstname1").Value) = True Then
			Return rstRecordset.Fields("cst_fstname1").Value
		Else
			Return rstRecordset.Fields("cst_fstname1").Value & "　" & rstRecordset.Fields("cst_lstname1").Value
		End If
		'/////修正 2002/10/31 橋本 Ver2.01 調整項目No212対応_E /////

	End Function

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'--------------------------------------
	'概要
	'   修理履歴再表示ボタン押下時
	'担当者
	'   秦　浩子
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	' 戻値          なし
	'履歴
	'   2001/12/13  新規作成
	'--------------------------------------
	Private Sub cmdRePreview_Click() Handles cmdRePreview.Click
		
		Dim iRtn As Short 'リターンコード
		Dim i As Short
		Dim W_Str As String = ""
		
		On Error Resume Next
		Err.Clear()
		
		'修理履歴表示条件の開始日が終了日より前のとき
		If Not imdate(8).Value Is Nothing And Not imdate(9).Value Is Nothing Then
			If DateDiff6("d", imdate(8).Value, imdate(9).Value) < 0 Then
				'メッセージ表示
				Call ZZ00_Com.com_showMessage("KJ07E27", mFrm_id, iRtn)
				Exit Sub
			End If
		End If

		'フレームナンバーがない場合はレコードセットを作らない
		If gStrGds_FrmH <> "" Then

			'条件句作成
			If imdate(8).Value Is Nothing And imdate(9).Value Is Nothing Then
				W_Str = ""
			ElseIf imdate(9).Value Is Nothing Then
				W_Str = " AND gds_hstdate >= #" & Format6(CDate6(imdate(8).Text), "YYYY/MM/DD") & "#"
			ElseIf imdate(8).Value Is Nothing Then
				W_Str = " AND gds_hstdate <= #" & Format6(CDate6(imdate(9).Text), "YYYY/MM/DD") & "#"
			Else
				W_Str = " AND gds_hstdate >= #" & Format6(CDate6(imdate(8).Text), "YYYY/MM/DD") & "#" & " AND gds_hstdate <= #" & Format6(CDate6(imdate(9).Text), "YYYY/MM/DD") & "#"
			End If

			'作業用車両履歴ＳＱＬ文作成
			mStrSQL = "SELECT gds_hstdate, gds_milarge, gds_hsttype, gds_hst, bsn_cd, bsn_statcd, "
			mStrSQL &= "gds_hstcd, gds_frmhed, gds_frmno, gds_mdltypenm, hstrgt_typecd, "
			mStrSQL &= "cntrgt_typecd, del_flg, last_update "
			mStrSQL &= "FROM htb_gdshst "
			mStrSQL = mStrSQL & "WHERE gds_frmhed = " & ZZ00_Com.com_convSQL(gStrGds_FrmH) & " AND "
			mStrSQL = mStrSQL & "      gds_frmno  = " & ZZ00_Com.com_convSQL(gStrGds_FrmN) & " "
			mStrSQL &= W_Str
			mStrSQL &= " ORDER BY gds_hstdate DESC"

			'レコードセット取得
			iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjTmpRec)

			If iRtn = 0 Or iRtn = 1 Then

				'**** << 2004/02/03 NAGAI-EDIT-START (VER 3.00) >> ****
				'グリッド設定
				If mObjTmpRec.RecordCount > 100 Then '100件以上データが存在する場合
					grdRireki.VirtualData = False '全てのデータを取得する
				End If
				'**** << 2004/02/03 NAGAI-EDIT-E N D (VER 3.00) >> ****

				'グリッドのデータソースにレコードセットを設定
				'MODIFIED yamano
				'grdRireki.DataSource = mObjTmpRec
				'grdRireki.DataSource = Nothing
				ZZ00_Com.SetGridVB6VSFlex(grdRireki, mObjTmpRec) 'データソース設定(ラッパー用)

			Else
				'エラーメッセージ表示
				ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "cmdRePreview_Click", CStr(Err.Number), "作業用ＤＢ車両履歴テーブルセレクト", "")
				Exit Sub
			End If

		End If

		'全ての読み込んだ行に"読込"マークをつける
		For i = 1 To grdRireki.Rows - 1
			grdRireki.RowData(i) = VSFlex7.RowStatusSettings.flexrsUpdated
		Next

		If grdRireki.Rows - 1 < 1 Then
			cmdGrddel.Enabled = False
		End If

		'グリッドの書式設定処理を呼び出す
		Call Set_DbgridData()
		If Err.Number <> 0 Then
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "cmdRePreview_Click", CStr(Err.Number), "作業用ＤＢ車両履歴テーブルセレクト", "")
			Exit Sub
		End If

		'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
		'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

		mDeletedGridData = Nothing
		mDeletedGridData = New Collection()

	End Sub
	
	'-------------------------------------
	'概要
	'   車両履歴ＴＢＬ更新処理
	'担当者
	'   大沼広志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   異常終了なら、FALSE
	'   正常終了なら、TRUE
	'履歴
	'   2002/02/12  新規作成
	'-------------------------------------
	Private Function Htb_Gdshst_Insert2() As Boolean
		On Error Resume Next 'エラー抑止
		Err.Clear() 'エラークリアー
		
		Dim Ret As Short 'リターンコード
		Dim RecSet As ADODB.RecordSet 'レコードセット
		Dim StrGds_Hstcd As String = "" '車両履歴番号
		Dim Btn As Short 'ボタン番号
		
		'返り値の初期化
		Htb_Gdshst_Insert2 = False
		
		'◆車両履歴ＴＢＬ、車両履歴番号の採番◆
		mStrSQL = "SELECT MAX(gds_hstcd) AS gds_hstcd FROM HTB_GDSHST "
		'ＳＱＬ文の実行
		Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", RecSet)
		If Ret <> 0 And Ret <> 1 Then
			'ＤＢエラー発生時
			Ret = ZZ00_Com.com_showMessage("K000W01", mFrm_id, Btn, Form_Id, "Htb_Gdshst_Insert2", CStr(Ret), "車両履歴番号取得エラー")
			RecSet.Close()
			RecSet = Nothing 'レコードセット開放
			Call set_ContNotUse() 'ボタン制御
			Exit Function
		End If
		
		'車両履歴番号の生成
		If IsNull6(RecSet.Fields("gds_hstcd").Value) Then
			StrGds_Hstcd = "0000000001"
		Else
			StrGds_Hstcd = Format6(CInt(RecSet.Fields("gds_hstcd").Value) + 1, "0000000000")
		End If
		
		'レコードセット開放
		RecSet.Close()
		RecSet = Nothing
		
		'◆車両履歴ＴＢＬ、ＩＮＳＥＲＴ文作成◆
		mStrSQL = "INSERT INTO HTB_GDSHST( "
		mStrSQL &= "gds_hstcd," '車両履歴番号
		mStrSQL &= "gds_frmhed," 'フレームナンバーHEAD
		mStrSQL &= "gds_frmno," 'フレームナンバー
		mStrSQL &= "gds_hstdate," '履歴年月日
		mStrSQL &= "gds_mdltypenm," '商品機種タイプ名
		mStrSQL &= "gds_milarge," '走行距離
		mStrSQL &= "gds_hsttype," '履歴区分内容
		mStrSQL &= "gds_hst," '履歴内容
		mStrSQL &= "bsn_cd," 'ご商談番号(または証明書番号)
		mStrSQL &= "bsn_statcd," '商談ステータスコード
		mStrSQL &= "hstrgt_typecd," '履歴区分コード　0:その他　1:修理
		mStrSQL &= "cntrgt_typecd," '登録区分コード　0:手動登録　1:自動登録
		mStrSQL &= "del_flg," '削除フラグ   0:未削除(デフォルト)　-1:削除済
		mStrSQL &= "last_update" '最終更新日時
		mStrSQL &= ") VALUES("
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(StrGds_Hstcd) & "," '車両履歴番号
		'///// 2002/06/18 故障対応-S /////
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & "," 'フレームナンバーHEAD
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & "," 'フレームナンバー
		'///// 2002/06/18 故障対応-E /////
		mStrSQL = mStrSQL & "#" & Format6(Now, "yyyy/mm/dd") & "#," '登録年月日
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(cboBox(4).Text) & Trim(cboBox(5).Text)) & "," '商品機種 タイプ
		If Trim(imNum(1).Text) = "" Then
			mStrSQL &= "Null," '走行距離
		Else
			mStrSQL = mStrSQL & Trim(imNum(1).Text) & "," '走行距離
		End If
		mStrSQL = mStrSQL & "" & ZZ00_Com.com_convSQL(Trim(cboBoxD(0).Text) & IIf(CShort(optButton(2).Value), "新車", "中古車")) & "," '商品区分コード 新中区分コード
		mStrSQL &= "'保有車情報登録'," '保有車情報登録固定
		mStrSQL &= "Null," 'ＮＵＬＬ固定
		mStrSQL &= "Null," 'ＮＵＬＬ固定
		mStrSQL &= "'0'," 'その他(０)固定
		mStrSQL &= "'1'," '自動登録(１)固定
		mStrSQL &= "'0'," '未削除(０)固定
		mStrSQL = mStrSQL & "#" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "#)" '最終更新日時

		'ＩＮＳＥＲＴ文を実行
		Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", RecSet)
		If Ret = 2 Then
			'ロックエラー発生時
			Ret = ZZ00_Com.com_showMessage("K000E28", mFrm_id, Btn)
			RecSet.Close()
			RecSet = Nothing 'ボタン制御
			Exit Function
		ElseIf Ret = 1 Or Ret = 3 Then
			'ＤＢエラー発生時
			Ret = ZZ00_Com.com_showMessage("K000W01", mFrm_id, Btn, Form_Id, "Htb_Gdshst_Insert2", CStr(Ret), "車両履歴テーブル更新エラー")
			RecSet.Close()
			RecSet = Nothing 'レコードセット開放
			Call set_ContNotUse() 'ボタン制御
			Exit Function
		End If
		
		'処理結果判定
		If Err.Number = 0 Then
			'正常終了時
			Return True
		Else
			'システムエラー発生時
			Ret = ZZ00_Com.com_showMessage("K000W02", mFrm_id, Btn, Form_Id, "Htb_Gdshst_Insert2", CStr(Ret), "車両履歴テーブル更新エラー")
			Call set_ContNotUse() 'ボタン制御
		End If
		
	End Function

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	Private Sub SSResizer1_ResizeComplete() Handles SSResizer1.ResizeComplete
		
		On Error Resume Next
		Err.Clear()
		
		optButton(0).Refresh()
		optButton(1).Refresh()
		optButton(2).Refresh()
		optButton(3).Refresh()
		
	End Sub
	
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_S /////
	Private Sub imText_Change(ByRef Index As Short)
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'************************************************************
		'*      テキスト項目に入力した文字がIME確定後に消えるバグの対応
		'************************************************************
		DoEvents6()
		imText(Index).Refresh()
		
	End Sub
	
	'/////追加 2004/01/14 江崎 Ver3.00 R管理簿No.18 対応_E /////
	
	'******< 2009/03/02 持田-START (VER5.0 1.APE連携対応) >******
	'-------------------------------------
	'概要
	'   保証ID登録処理
	'担当者
	'   持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   成功時          True
	'   失敗時          False
	'履歴
	'   2009/03/03  新規作成
	'-------------------------------------
	Private Function regWrrId() As Boolean
		On Error Resume Next
		Err.Clear()
		
		Dim iRtn As Short = chkExistWrrId()
		
		regWrrId = False
		
		'既存レコード有無チェック
		
		If iRtn = GRETVAL_NG Then '既存レコードなしの場合
			If imText(15).Text <> "" Then '保証ＩＤが入力されている場合
				iRtn = insWrrId()
			Else
				iRtn = 0
			End If
			
		ElseIf iRtn = GRETVAL_OK Then '既存レコードありの場合
			If imText(15).Text <> "" Then '保証ＩＤが入力されている場合
				iRtn = updWrrID(0)
			Else '保証ＩＤが入力されていない場合
				iRtn = updWrrID(-1)
			End If
			
		Else 'エラー発生時
			Exit Function
		End If
		
		'エラーチェック
		If iRtn = FAILURE Then
			Exit Function
		End If
		
		Return True
		
	End Function

	'-------------------------------------
	'概要
	'   保証ID既存レコード有無チェック処理
	'担当者
	'   持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   レコード有なら  GRETVAL_OK
	'   レコード無なら  GRETVAL_NG
	'   エラー発生時、  GRETVAL_CHKERR
	'履歴
	'   2009/03/03  新規作成
	'-------------------------------------
	Private Function chkExistWrrId() As Short
		On Error Resume Next
		Err.Clear()
		
		Dim mStrSQL As String = "SELECT gds_asrid "
		Dim iRtn As Short
		
		chkExistWrrId = GRETVAL_CHKERR
		
		mStrSQL &= "FROM TTB_WRRID "
		mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
		mStrSQL = mStrSQL & "  AND gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
		mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
		mStrSQL &= "  AND del_flg = 0 "
		
		'レコードセット
		iRtn = ZZ00_Com.com_makNewRecordset(gdbSysConnection, mStrSQL, "", mObjRec)
		
		If iRtn = 0 Then '保証ＩＤが登録さている場合
			chkExistWrrId = GRETVAL_OK
			mObjRec.Close()
		ElseIf iRtn = 1 Then '保証ＩＤが登録されていない場合
			chkExistWrrId = GRETVAL_NG
			mObjRec.Close()
		Else 'その他のエラーが発生している場合
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "chkExistWrrId", CStr(Err.Number), "保証ID有無チェック")
		End If
		
		'レコードセット開放
		mObjRec = Nothing
		
	End Function

	'-------------------------------------
	'概要
	'   保証ID新規追加処理
	'担当者
	'   持田真哉
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   成功時          SUCCESS
	'   失敗時          FAILURE
	'履歴
	'   2009/03/03  新規作成
	'-------------------------------------
	Private Function insWrrId() As Short
		On Error Resume Next
		Err.Clear()
		
		Dim mStrSQL As String = "INSERT INTO TTB_WRRID ("
		Dim iRtn As Short
		
		insWrrId = FAILURE
		
		'SQL作成
		mStrSQL &= "gds_asrid, cst_cd, gds_frmhed, "
		mStrSQL &= "gds_frmno, bsn_cd, gds_selldate, "
		mStrSQL &= "del_flg, last_update "
		mStrSQL &= ") VALUES ("
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(15).Text), False) & ", " '保証ＩＤ
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & ", " 'お客様コード
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & ", " 'フレームナンバーＨＥＡＤ
		mStrSQL = mStrSQL & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & ", " 'フレームナンバー
		mStrSQL &= "NULL, " 'ご商談番号
		mStrSQL = mStrSQL & Set_ObjText(imDate(0)) & " " 'お買い上げ年月日
		mStrSQL &= "0, " '削除フラグ
		mStrSQL = mStrSQL & "'" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "' " '最終更新日時
		mStrSQL &= ")"
		'実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        'エラーチェック
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "insWrrId", CStr(Err.Number), "保証ID新規追加処理")
            Exit Function
        End If

        Return SUCCESS

    End Function

    '-------------------------------------
    '概要
    '   保証ID更新処理
    '担当者
    '   持田真哉
    'ﾊﾟﾗﾒｰﾀ
    ' 引数名            I/O     引数型          コメント
    '   updMode         ,I,     Integer         0:更新、-1:削除
    '返り値
    '   成功時          SUCCESS
    '   失敗時          FAILURE
    '履歴
    '   2009/03/03  新規作成
    '-------------------------------------
    Private Function updWrrID(ByRef updMode As Short) As Short
        On Error Resume Next
        Err.Clear()

        Dim mStrSQL As String = "UPDATE TTB_WRRID SET "
        Dim iRtn As Short

        '初期値設定
        updWrrID = FAILURE

        'SQL作成
        mStrSQL = mStrSQL & "gds_asrid = " & ZZ00_Com.com_convSQL(Trim(imText(15).Text), False) & ", " '保証ＩＤ
        mStrSQL = mStrSQL & "gds_selldate = " & Set_ObjText(imDate(0)) 'お買い上げ年月日
        mStrSQL = mStrSQL & "last_update = '" & Format6(Now, "yyyy/mm/dd hh:mm:ss") & "', " '最終更新日時

        '削除フラグ設定
        mStrSQL = mStrSQL & "del_flg = " & IIf(CShort(updMode = 0), 0, -1) & " " '削除フラグ

        '検索条件設定
        mStrSQL = mStrSQL & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(Trim(imText(0).Text), False) & " "
        mStrSQL = mStrSQL & "  AND gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(imText(1).Text), False) & " "
        mStrSQL = mStrSQL & "  AND gds_frmno = " & ZZ00_Com.com_convSQL(Trim(imText(2).Text), False) & " "
        mStrSQL &= "  AND del_flg = 0 "
        '実行
        gdbSysConnection.Execute(mStrSQL, , ADODB.ExecuteOptionEnum.adExecuteNoRecords)

        'エラーチェック
        If Err.Number <> 0 Then
            ZZ00_Com.com_showMessage("K000W01", mFrm_id, iRtn, Form_Id, "updWrrID", CStr(Err.Number), "保証ID更新処理")
            Exit Function
        End If

        Return SUCCESS

	End Function

	'******< 2009/03/02 持田-E N D (VER5.0 1.APE連携対応) >******

	Private Sub imNum_002_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imNum_002.LostFocus
		If imNum_002.Text = "" Then
			imNum_002.Value = Nothing
		End If
	End Sub

	Private Sub imNum_001_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles imNum_001.LostFocus
		If imNum_001.Text = "" Then
			imNum_001.Value = Nothing
		End If
	End Sub

End Class
