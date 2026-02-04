' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmSH07

	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	Private Const MeID As String = "SH07"
	'自画面ID
	Private Const MDLNM As String = "frmSH07"
	'自画面モジュール名
	
	Private cstcd As String = "" 'お客様コード
	Private m_rtnfrmID As String = "" '遷移元画面のフォームID
	Private FramH As String = "" 'フレームナンバーHEAD
	Private FramN As String = "" 'フレームナンバー
	
	Private Recordset As ADODB.RecordSet 'ＡＤＯレコードセット
	
	Private mFrm_id As Integer '表示フォームハンドル
	
	'--------------------------------------
	' 概要
	' 選択ボタンクリック処理
	' 担当者
	' 鈴木
	' ﾊﾟﾗﾒｰﾀ
	' なし
	' 返り値
	' なし
	' 履歴
	'        2001/08/22 新規作成
	'--------------------------------------
	Private Sub cmdChoice_Click() Handles cmdChoice.Click
		
		Dim PushBtn As Short '押下ボタン番号
		Dim Index As Short
		Dim flag As Short
		Dim c As String = ""
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'上書確認MSG
		If ZZ00_Com.com_showMessage("K000Q05", mFrm_id, PushBtn) = SUCCESS Then
			If PushBtn = MsgBoxResult.Yes Then '「はい」ボタンクリック
				With grdGenyusha
					FramH = .TextMatrix(.Row, 11)
					FramN = .TextMatrix(.Row, 12)
				End With
				
			ElseIf PushBtn = MsgBoxResult.No Then '「いいえ」ボタンクリック
				FramH = ""
				FramN = ""
				
			ElseIf PushBtn = MsgBoxResult.Cancel Then '「ｷｬﾝｾﾙ」ボタンクリック
				Me.Enabled = True
				Exit Sub
			End If
		End If
		
		'自画面を閉じる
		Unload6(Me)
		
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
		
		FramH = ""
		FramN = ""
		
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
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'共通ハードコピー関数を呼び出す
		ZZ00_Com.com_prtScreenImage
		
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
	'       2001/08/22 新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim Index As Short 'DBグリッド列用
		Dim sqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '処理結果返り値
		Const FUNCNM As String = "Form_Load"
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		mFrm_id = Me.hWnd 'フォームハンドル取得
		
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000) 'ホンダロゴ設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004) 'Picture設定
		Err.Clear()
		'ボタン初期化
		'画面IDの判定
		Select Case gFrmID
			Case "SH01", "SY01", "JB01", "BY01"
				Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
				Call ZZ00_Com.com_initSSCommand(cmdChoice, 5, "現有車を選択します。")
				Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "現有車選択を終了します。")
			Case "UK20"
				Call ZZ00_Com.com_initSSCommand(cmdHrdCpy, 9002, "表示中の画面を印刷します。")
				Call ZZ00_Com.com_initSSCommand(cmdChoice, 5, "下取車を選択します。")
				Call ZZ00_Com.com_initSSCommand(cmdClose, 7, "下取車選択を終了します。")
		End Select
		
		ZZ00_Com.com_initFlexGrid(grdGenyusha, 13, 1, 0, 1)
		
		Call setFlexGrid()
		
		'画面IDの判定
		Select Case gFrmID
			Case "SH01"
				Me.Caption = "製品商談 - 現有車選択"
			Case "SY01"
				Me.Caption = "修理商談 - 現有車選択"
			Case "BY01"
				Me.Caption = "部品用品クイックサービス - 現有車選択"
			Case "JB01"
				Me.Caption = "自賠責保険証発行 - 現有車選択"
			Case "UK20"
				Me.Caption = "売掛管理 - 下取車検索"
				Label4.Caption = "【下取車検索】"
				lblMes(0).Caption = "下取車を選択してください。"
		End Select
		
		'引継項目取得
		cstcd = gStrCst_cd
		
		'データ取得
		If getData(cstcd) = FAILURE Then
			gErrNum = FAILURE
			ZZ00_Com.com_showMessage("K000W01", MeID, PushBtn, MDLNM, FUNCNM, Err.Number, "レコードセットオープン" & Ret)
			Unload6(Me)
		End If
		
		lblCount(0).Caption = Format6(grdGenyusha.Rows - 1, "#,##0") & " 件"

        'modified yukuta start
        If grdGenyusha.Rows > 0 Then
            grdGenyusha.Row = 1 '----- 先頭行を選択
            grdGenyusha.ShowCell(1, 0) '----- 先頭行から表示
        End If
        'modified yukuta end

        If grdGenyusha.Rows = 1 Then
            cmdChoice.Enabled = False
        End If

        Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)

    End Sub

	'--------------------------------------
	'概要
	'×ボタン押下時
	'担当者
	'藤本
	'ﾊﾟﾗﾒｰﾀ
	'返り値
	'履歴
	'   2001/09/16          '新規
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call cmdClose_Click()
		End If
		
		Err.Clear()
		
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
		
		Dim Ret As Short '処理の戻り値
		Dim PushBtn As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Me.Enabled = False
		
		'レコードセットの開放
		Recordset.Close()
		Recordset = Nothing
		
		Err.Clear()
		
		gOut_Frm_hed = FramH
		gOut_Frm_no = FramN
		
		'EXCLUDED: Me = Nothing
		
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
	Private Sub grdGenyusha_GotFocus() Handles grdGenyusha.GotFocus
		
		If grdGenyusha.Tag = "MoveNextControl" Then 'フォーカスを次のコントロールに移動する場合
			Call MoveNextControl(Me) '次のコントロールに移動する
			grdGenyusha.Tag = "" 'コントロール移動を終了する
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
	Private Sub grdGenyusha_KeyDown(ByRef KeyCode As Short, ByRef Shift As Short) Handles grdGenyusha.KeyDown6
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		With grdGenyusha
			If .EditWindow <> 0 Then '編集モードの場合
				Exit Sub '処理しない
			End If
			
			Select Case KeyCode '入力されたキー
				Case VBRUN.KeyCodeConstants.vbKeyTab 'Tabキー
					If .Col + 3 = .Cols And .Row + 1 = .Rows Then 'セルが最右下である場合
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
	' お客様コードをキーとし、データを車両情報TBLから取得し、
	' 現有車選択画面に表示する。
	' 担当者
	' 鈴木  麻季代
	' ﾊﾟﾗﾒｰﾀ
	' Cstcd   , I , お客様コード
	' 戻値
	' なし
	' 履歴
	'         2001/08/21 新規作成
	'--------------------------------------
	Private Function getData(ByRef cstcd As String) As Short
		
		Dim sqlCommand As String = "" 'SQL文
		Dim PushBtn As Short '押下ボタン番号
		Dim Ret As Short '処理結果返り値
		Dim ErrNo As Integer
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'SQL作成
		Select Case gFrmID
			Case "SH01", "SY01", "JB01", "JB01", "BY01"
				sqlCommand = "SELECT " & "TTB_GDSINF.gds_rgtarea & TTB_GDSINF.gds_rgtkana & TTB_GDSINF.gds_rgtno AS RGTNO, " & "TTB_GDSINF.gds_frmhed & '-' & TTB_GDSINF.gds_frmno AS FRNO, " & "TTB_GDSINF.gds_motlmt, " & "TTB_GDSINF.gds_callmt, " & "MTB_GDSTYPE.gds_grpnm, " & "IIf(TTB_GDSINF.gds_usedcd='0','新車','中古車') AS USE_CAR, " & "MTB_MAKER.maker_name, " & "TTB_GDSINF.gds_model, " & "TTB_GDSINF.gds_type, " & "TTB_GDSINF.gds_clr, " & "TTB_GDSINF.gds_year, " & "TTB_GDSINF.gds_frmhed, " & "TTB_GDSINF.gds_frmno " & "FROM (TTB_GDSINF LEFT JOIN MTB_GDSTYPE ON TTB_GDSINF.gds_typecd = MTB_GDSTYPE.gds_grpcd) LEFT JOIN MTB_MAKER ON TTB_GDSINF.maker_cd = MTB_MAKER.maker_cd " & "WHERE TTB_GDSINF.cst_cd = " & ZZ00_Com.com_convSQL(cstcd) & " " & "ORDER BY TTB_GDSINF.gds_rgtarea & TTB_GDSINF.gds_rgtkana & TTB_GDSINF.gds_rgtno"
			Case "UK20"
				sqlCommand = "SELECT " & "TTB_BSNSTD.used_gds_rgtarea & TTB_BSNSTD.used_gds_rgtkana & TTB_BSNSTD.used_gds_rgtno AS RGTNO, " & "TTB_BSNSTD.used_gds_frmhed & '-' & TTB_BSNSTD.used_gds_frmno AS FRNO, " & "TTB_BSNSTD.used_gds_motlmt AS gds_motlmt, " & "'' AS gds_callmt, " & "MTB_GDSTYPE.gds_grpnm, " & "'中古車' AS USE_CAR, " & "MTB_MAKER.maker_name, " & "TTB_BSNSTD.used_gds_model AS gds_model, " & "TTB_BSNSTD.used_gds_type AS gds_type, " & "TTB_BSNSTD.used_gds_clr AS gds_clr, " & "TTB_BSNSTD.used_gds_year AS gds_year, " & "TTB_BSNSTD.used_gds_frmhed AS gds_frmhed, " & "TTB_BSNSTD.used_gds_frmno AS gds_frmno " & "FROM ((TTB_USEDCAR LEFT JOIN TTB_BSNSTD ON TTB_USEDCAR.bus_code = TTB_BSNSTD.bsn_cd) LEFT JOIN MTB_GDSTYPE ON TTB_BSNSTD.used_typecd = MTB_GDSTYPE.gds_grpcd) LEFT JOIN MTB_MAKER ON TTB_BSNSTD.used_make_cd = MTB_MAKER.maker_cd " & "WHERE TTB_USEDCAR.cst_cd = " & ZZ00_Com.com_convSQL(cstcd) & " AND TTB_USEDCAR.del_flg = 0 " & "ORDER BY TTB_BSNSTD.used_gds_rgtarea & TTB_BSNSTD.used_gds_rgtkana & TTB_BSNSTD.used_gds_rgtno"
		End Select
		
		'レコードセットのオープン
		Ret = ZZ00_Com.com_makNewRecordset(gdbSysConnection, sqlCommand, "", Recordset)
		
		'エラーの判定
		If Ret = 2 Or Ret = 3 Then
			'その他エラー
			ZZ00_Com.com_showMessage("K000W01", mFrm_id, PushBtn, MeID, "getData")
			Exit Function
		End If
		
		If Ret = 0 Then
			With Recordset
				FramH = .Fields("gds_frmhed").Value
				FramN = .Fields("gds_frmno").Value
			End With
			
			'グリッド設定（各業務）
			Call setFlexGrid()
		End If
		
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
	Private Sub setFlexGrid()
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		With grdGenyusha
			.Redraw = VSFlex7.RedrawSettings.flexRDNone
			
			'**** << 2004/02/03 NAGAI-EDIT-START (VER 3.00) >> ****
			'グリッド設定
			If Recordset.RecordCount > 100 Then '100件以上データが存在する場合
				.VirtualData = False '全てのデータを取得する
			End If
			'**** << 2004/02/03 NAGAI-EDIT-E N D (VER 3.00) >> ****
			
            '.DataSource = Recordset 'GRIDのデータソースをRecordsetに接続する
            ZZ00_Com.SetGridVB6VSFlex(grdGenyusha, Recordset) 'GRIDのデータソースをRecordsetに接続する

			.Editable = VSFlex7.EditableSettings.flexEDNone
			.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			.ColFormat(2) = "yyyy/mm/dd"
			.ColFormat(3) = "yyyy/mm/dd"
			
			'列名設定
			.TextMatrix(0, 0) = "登録番号"
			.TextMatrix(0, 1) = "ﾌﾚｰﾑﾅﾝﾊﾞｰ"
			.TextMatrix(0, 2) = "車検期限"
			.TextMatrix(0, 3) = "自賠責期限"
			.TextMatrix(0, 4) = "商品区分"
			.TextMatrix(0, 5) = "新中区分"
			.TextMatrix(0, 6) = "メーカー"
			.TextMatrix(0, 7) = "機種"
			.TextMatrix(0, 8) = "タイプ"
			.TextMatrix(0, 9) = "カラー"
			.TextMatrix(0, 10) = "年式"
			
			'列幅設定
			.ColWidth(0) = 1000
			.ColWidth(1) = 1000
			.ColWidth(2) = 1000
			.ColWidth(3) = 1000
			.ColWidth(4) = 1000
			.ColWidth(5) = 1000
			.ColWidth(6) = 1000
			.ColWidth(7) = 1000
			.ColWidth(8) = 1000
			.ColWidth(9) = 1000
			.ColWidth(10) = 1000
			.FixedAlignment(0) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(1) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(2) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(3) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(4) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(5) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(6) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(7) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(8) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(9) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			.FixedAlignment(10) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			
			'隠しアイテム
			.ColHidden(11) = True
			.ColHidden(12) = True
			
			.DataSource = Nothing 'GRIDのデータソースをRecordsetに接続する
			
			.Redraw = VSFlex7.RedrawSettings.flexRDDirect
		End With
		
	End Sub

End Class
