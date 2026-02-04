' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmZK11

	'--------------------------------------
	' 概要
	' ZK11　加修履歴
	' 担当者
	' 江崎
	'履歴
	'　新規作成：2001/10/17
	'------------------------------------
	
	'定数宣言
	'関数戻り値
	Private Const MyFrmId As String = "ZK11"
	'自画面ＩＤ
	
	Private PshBtnNo As Short '押下ボタン番号
	Private Myhwnd As Integer '自画面ハンドル

	' MODIFIED tada
    Private txtStcRpr As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

	'--------------------------------------
	' 概要
	' フォームロード処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/21 新規作成
	'
	' エラー処理
	' フォームアンロード
	' メッセージID(K000E26)：「#が開けませんでした。」
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		Dim Ret As Short '返り値
		Myhwnd = Me.hWnd
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()

        ' MODIFIED tada start
        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {txtStcRpr_000, txtStcRpr_001, txtStcRpr_002, txtStcRpr_003, txtStcRpr_004, txtStcRpr_005, txtStcRpr_006}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            txtStcRpr.Add(cb)
        Next
        ' MODIFIED tada end

		'ホンダロゴ設定
		imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		'Picture設定
		imgPoint.Picture = ZZ00_Com.com_getPicture(9004)
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		'アクションボタン初期化
		Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
		Call ZZ00_Com.com_initSSCommand(btnSelect, 5, "加修履歴を選択します。")
		Call ZZ00_Com.com_initSSCommand(btnBackMenu, 7, "この画面を閉じます。")
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		'画面上のコントロールを初期化
		Call initControll()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		'履歴グリッド初期化（共通）
		Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 12, 1, 0, 1)
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		'合計グリッド初期化（共通）
		Ret = ZZ00_Com.com_initFlexGrid(FgrdTotal, 12, 1, 0, 1)
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))

			Unload6(Me)
			Exit Sub
		End If
		
		'データ検索して画面表示
		Ret = getStcRpr()
		
		If Ret = FAILURE Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If
		
		'フレックスグリッド設定(各業務)
		DoEvents6()
		Call setFlexGrid()
		
		If Err.Number <> 0 Then
			'エラーメッセージ表示
			Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK11"))
			Unload6(Me)
			Exit Sub
		End If

		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'------------------------------------
	'概要
	' フォームロード時の画面初期化
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/21
	'------------------------------------
	Private Sub initControll()
		
		Dim i As Short
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'textboxを初期化
		For i = 0 To 6
			txtStcRpr(i).Text = ""
			txtStcRpr(i).Enabled = False
		Next
		
		'加修登録画面からの引継ぎ情報を画面各項目に表示
		With g_CarInf
			txtStcRpr(0).Text = .frmhed
			txtStcRpr(1).Text = .frmno
			txtStcRpr(2).Text = .makernm
			txtStcRpr(3).Text = .gdsmodel
			txtStcRpr(4).Text = .gdstypenm
			txtStcRpr(5).Text = .gdscolor
			txtStcRpr(6).Text = .gdsyear
		End With
		
		'    'グリッドを非活性
		'    FgrdList.Enabled = False
		
	End Sub

	'------------------------------------
	'概要
	' FlexGrid初期設定処理
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　なし
	'履歴
	'　新規作成：2001/10/22
	'------------------------------------
	Private Sub setFlexGrid()
		Dim Index As Short 'カラム配列用
		Dim i As Short

		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'######-------------------加修履歴グリッド設定---------------------######
		
		With FgrdList
			
			'履歴グリッド内データの表示位置設定
			For i = 0 To 11
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
			Next
			.ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			.ColAlignment(4) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
			For i = 5 To 9
				.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			Next
			
			'履歴グリッドのカラム非表示
			
			.ColHidden(0) = True
			.ColHidden(1) = True
			.ColHidden(3) = True
			.ColHidden(10) = True
			.ColHidden(11) = True
			
			'履歴グリッドのカラム幅設定
			.ColWidth(2) = 1150
			.ColWidth(4) = 3700
			.ColWidth(5) = 1200
			.ColWidth(6) = 1200
			.ColWidth(7) = 1200
			.ColWidth(8) = 1200
			.ColWidth(9) = 1200

			'履歴グリッドヘッダのキャプション設定
            .TextMatrix(0, 2) = "加修日"
            .TextMatrix(0, 4) = "加修内容"
            .TextMatrix(0, 5) = "部品"
            .TextMatrix(0, 6) = "用品"
            .TextMatrix(0, 7) = "油脂"
            .TextMatrix(0, 8) = "工賃"
            .TextMatrix(0, 9) = "加修費"
			
			'グリッドをRow単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'履歴グリッドを編集不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'表示フォーマットを設定
			.ColFormat(2) = "yyyy/mm/dd"
			For i = 4 To 9
				.ColFormat(i) = "###,###,###;;;0"
			Next
			
		End With

		'######-------------------------加修合計グリッド設定-------------------------######
		
		With FgrdTotal

			'合計グリッドのカラム幅設定
			.ColWidth(0) = 0
			.ColWidth(1) = 0
			.ColWidth(2) = 1150
			.ColWidth(3) = 0
			.ColWidth(4) = 3700
			.ColWidth(5) = 1200
			.ColWidth(6) = 1200
			.ColWidth(7) = 1200
			.ColWidth(8) = 1200
			.ColWidth(9) = 1200
			.ColWidth(10) = 0
			.ColWidth(11) = 0
			
			'合計グリッドのキャプション設定
            .TextMatrix(0, 2) = "合計"
			
			'総行数を一行にする
			.Rows = 1
			
			'合計グリッドを編集不可にする
			.Editable = VSFlex7.EditableSettings.flexEDNone
			
			'グリッドをRow単位で選択
			.SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
			
			'合計グリッド内データの表示位置設定
			For i = 5 To 9
				.FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignRightCenter
			Next
			
			'表示フォーマットを設定
			For i = 4 To 9
                .ColFormat(i) = "#,##0"
			Next
			
			'カラム幅を手で変更できないようにする
			.AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeNone
			
			'セルを選択不可にする
			.AllowSelection = False
			
			'グリッドの色を白にする
			.BackColorFixed = Color.White 
			
		End With
		
	End Sub

	'------------------------------------
	'概要
	' 上のグリッドの幅が変更されたら下も合わせる
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/21
	'------------------------------------
	Private Sub FgrdList_afteruserresize(ByVal Row As Integer, ByVal Col As Integer) Handles FgrdList.afteruserresize
		If Col = -1 Then
			Exit Sub
		End If
		
		FgrdTotal.ColWidth(Col) = FgrdList.ColWidth(Col)
	End Sub

	'------------------------------------
	'概要
	' グリッドAfterScrollイベント処理
	' ・上下のグリッドの位置を合わせる
	'担当者
	' 江崎
	'引数名           I/O           コメント
	' OldTopRow      , I　,         未使用
	' OldLeftCol     , I　,　　　　　未使用
	' NewTopRow      , I  ,　　　　　未使用
	' NewLeftCol     , I  ,         スクロール後の左端に表示している列番号
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/31
	'------------------------------------
	Private Sub Fgrdlist_AfterScroll(ByVal OldTopRow As Integer, ByVal OldLeftCol As Integer, ByVal NewTopRow As Integer, ByVal NewLeftCol As Integer) Handles FgrdList.AfterScroll
		'上下のグリッドの左端列をあわせる
		
		FgrdTotal.LeftCol = NewLeftCol
		
	End Sub

	'------------------------------------
	'概要
	' 加修登録から引き継いだレコードセットをグリッドに接続し、
	' 画面に表示する
	' また、カラムごとの金額の合計を計算し、下のグリッドに表示する
	'担当者
	' 江崎
	'引数名     I/O           コメント
	' 無し
	'戻値
	'　処理結果
	'履歴
	'　新規作成：2001/10/21
	'------------------------------------
	Private Function getStcRpr() As Short
		
		'Dim Rpr_RecSet As ADODB.Recordset     ' レコードセット
		Dim Ret As Short
		Dim i As Short
		Dim j As Short
		Dim colnum As Short
		Dim rownum As Short
		Dim sum(5) As Decimal
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'getStcRprを処理失敗で初期化
		getStcRpr = FAILURE
		
		'GRIDのデータソースをRecordsetに接続する
		FgrdList.DataSource = g_rstZK11RprHst
		
		If Err.Number <> 0 Then
			Exit Function
		End If
		
		j = 1
		
		For colnum = 5 To 9
			sum(j) = 0
			For rownum = 1 To FgrdList.Rows - 1
                sum(j) += CInt(FgrdList.TextMatrix(rownum, colnum))
			Next
			j += 1
		Next
		
		'    FgrdTotal.Cols = 10
		For i = 5 To 9
            FgrdTotal.TextMatrix(0, i) = sum(i - 4)
			FgrdTotal.ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignRightCenter
		Next
		
		DoEvents6()
		Call setFlexGrid()
		
		Return SUCCESS

	End Function

	'--------------------------------------
	' 概要
	' 加修履歴選択処理
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/23　新規作成
	'
	'--------------------------------------
	
	Private Sub btnSelect_Click() Handles btnSelect.Click
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim i As Short
		Dim Index As Short
		Dim Ret As Short
		
		Me.Enabled = False
		
		'選択されている行番号を取得する
		Index = FgrdList.Row
		'何も選択されてなかったら選択を促すメッセージを出して、選択処理を終了
		If Index = 0 Then
			Ret = ZZ00_Com.com_showMessage("ZK11E01", Myhwnd, PshBtnNo)
			Me.Enabled = True
			Exit Sub
		End If

		'確認メッセージを表示して、押されたボタンにより処理を振り分ける
		Ret = ZZ00_Com.com_showMessage("K000Q05", Myhwnd, PshBtnNo)
		Select Case PshBtnNo
				
			Case MsgBoxResult.Cancel
				Me.Enabled = True
				Exit Sub
				
			Case MsgBoxResult.No
				
				g_NextScreenId = "ZK10"
				Unload6(Me)
				Exit Sub
				
			Case MsgBoxResult.Yes
				
		End Select
		
		'グローバル変数に選択された情報を入れる
		With FgrdList
            g_AddRepInf.addrepno = .TextMatrix(Index, 0) '加修情報番号
            If .TextMatrix(Index, 2) <> "" Then
                g_AddRepInf.addrepdateARI = True
                g_AddRepInf.addrepdate = CDate6(.TextMatrix(Index, 2)) '加修日
            Else
                g_AddRepInf.addrepdateARI = False
            End If
            If .TextMatrix(Index, 3) <> "" Then
                g_AddRepInf.piccdARI = True
                g_AddRepInf.piccd = CInt(.TextMatrix(Index, 3)) '担当者コード
            Else
                g_AddRepInf.piccdARI = False
            End If
            g_AddRepInf.repcontents = .TextMatrix(Index, 4) '加修内容
            If .TextMatrix(Index, 5) <> "" Then
                g_AddRepInf.prcparts = CDec(.TextMatrix(Index, 5)) '部品代
            End If
            If .TextMatrix(Index, 6) <> "" Then
                g_AddRepInf.prcsupplies = CDec(.TextMatrix(Index, 6)) '用品代
            End If
            If .TextMatrix(Index, 7) <> "" Then
                g_AddRepInf.prcoils = CDec(.TextMatrix(Index, 7)) '油脂代
            End If
            If .TextMatrix(Index, 8) <> "" Then
                g_AddRepInf.prcwages = CDec(.TextMatrix(Index, 8)) '工賃
            End If
            If .TextMatrix(Index, 9) <> "" Then
                g_AddRepInf.prcaddrep = CDec(.TextMatrix(Index, 9)) '加修費
            End If
            g_AddRepInf.Lastupdate = CDate6(.TextMatrix(Index, 11)) '最終更新日時
		End With
		
		'遷移先画面IDに親画面を設定して選択処理を終了する
		g_NextScreenId = "ZK10"
		DoEvents6()
		System.Threading.Thread.Sleep((1000))
		DoEvents6()
		Unload6(Me)
		
	End Sub

    'modified yukuta start
    'グリッドのソート機能を使用するため削除
    '   '--------------------------------------
    '   '概要
    '   'FlexGridソート処理
    '   '担当者
    '   '　江崎
    '   'ﾊﾟﾗﾒｰﾀ
    '   '　なし
    '   '履歴
    '   '        2001/10/24 新規作成
    '   '--------------------------------------
    'Private Sub Fgrdlist_Click() Handles FgrdList.Click6
    '	Dim strSortKey As String = "" 'ソートキー格納変数

    '	'エラー抑止
    '	On Error Resume Next
    '	Err.Clear()

    '	Me.Enabled = False

    '	With FgrdList
    '		If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
    '			Me.Enabled = True
    '			Call setFlexGrid()
    '			Exit Sub '処理終了
    '		ElseIf .Rows = 1 Then
    '			Me.Enabled = True
    '			Call setFlexGrid()
    '			Exit Sub
    '		End If
    '	End With

    '	'どの列をクリックしたか
    '	Select Case FgrdList.ColSel
    '		Case 2 '加修日
    '			strSortKey = "rpr_date"
    '		Case 4 '加修内容
    '			strSortKey = "cause"
    '		Case 5 '部品
    '			strSortKey = "parts"
    '		Case 6 '用品
    '			strSortKey = "item"
    '		Case 7 '油脂
    '			strSortKey = "oil"
    '		Case 8 '工賃
    '			strSortKey = "lcharge"
    '		Case 9 '加修費
    '			strSortKey = "rpr_amt"
    '	End Select

    '	If g_rstZK11RprHst.Sort = strSortKey & " ,rpr_rprno" Then '*一度ソートをしている場合*
    '		g_rstZK11RprHst.Sort = strSortKey & " DESC" & " ,rpr_rprno" '降順でソートを行う
    '	Else
    '		g_rstZK11RprHst.Sort = strSortKey & " ,rpr_rprno" 'デフォルトは昇順
    '	End If

    '	DoEvents6()
    '	'    Call setFlexGrid
    '	Me.Enabled = True

    '	With FgrdList
    '		.ColWidth(2) = 1150
    '		.ColWidth(4) = 3700
    '		.ColWidth(5) = 1200
    '		.ColWidth(6) = 1200
    '		.ColWidth(7) = 1200
    '		.ColWidth(8) = 1200
    '		.ColWidth(9) = 1200
    '	End With

    'End Sub
    'modified yukuta end

	'--------------------------------------------------------------
	' 概要
	' ハードコピーボタンクリック
	' ハードコピーを行う
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'       2001/10/17　新規作成
	'--------------------------------------------------------------
	Private Sub btnHrdCpy_Click() Handles btnHrdCpy.Click
		
		'エラー抑止
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short '----- 戻り値
		
		Me.Enabled = False
		
		RetVal = ZZ00_Com.com_prtScreenImage '----- ハードコピー関数呼び出し
		
		DoEvents6()
		Me.Enabled = True
		
	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時
	'担当者
	'   江崎
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'返り値
	'   なし
	'履歴
	'   2001/10/17
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		'メニューの閉じるボタンが押されたか判断
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call btnBackMenu_Click()
		End If
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	' 概要
	' 閉じるボタンクリック時、フォームをアンロードする
	' 担当者
	' 江崎
	' パラメータ      なし
	' 返り値  　      なし
	' 履歴
	'　　　2001/10/17　新規作成
	'--------------------------------------
	Private Sub btnBackMenu_Click() Handles btnBackMenu.Click
		
		' エラー抑止
		On Error Resume Next
		Err.Clear()
		
		g_NextScreenId = "ZK10"
		
		Unload6(Me)
		
	End Sub

    Private Sub frmZK11_Unload(ByRef value As Short) Handles Me.Unload
        'modified yukuta start
        If Not g_rstZK11RprHst Is Nothing Then
            '加修履歴一覧レコードセットの開放
            g_rstZK11RprHst.Close()
            g_rstZK11RprHst = Nothing
        End If
        'modified yukuta end 
    End Sub
End Class
