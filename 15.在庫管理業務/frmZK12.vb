' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off

Friend Class frmZK12

    '--------------------------------------
    ' 概要
    ' ZK12　在庫車両履歴
    ' 担当者
    ' 江崎
    '履歴
    '　新規作成：2013/1/19
    '------------------------------------

    '定数宣言
    '関数戻り値
    Private Const MyFrmId As String = "ZK12"
    '自画面ＩＤ

    Private PshBtnNo As Short '押下ボタン番号
    Private Myhwnd As Integer '自画面ハンドル

    Private txtStcRpr As New System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox)

    '--------------------------------------
    ' 概要
    ' フォームロード処理
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2013/1/19 新規作成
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

        Dim arrayT As GrapeCity.Win.Editors.GcTextBox() = {txtStcRpr_000, txtStcRpr_001}
        For Each cb As GrapeCity.Win.Editors.GcTextBox In arrayT
            txtStcRpr.Add(cb)
        Next

        'ホンダロゴ設定
        imgHondalogo.Picture = ZZ00_Com.com_getPicture(9000)

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
            Unload6(Me)
            Exit Sub
        End If

        'アクションボタン初期化
        Call ZZ00_Com.com_initSSCommand(btnHrdCpy, 9002, "表示中の画面を印刷します。")
        Call ZZ00_Com.com_initSSCommand(btnBackMenu, 7, "この画面を閉じます。")

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
            Unload6(Me)
            Exit Sub
        End If

        '画面上のコントロールを初期化
        Call initControll()

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
            Unload6(Me)
            Exit Sub
        End If

        '履歴グリッド初期化（共通）
        Ret = ZZ00_Com.com_initFlexGrid(FgrdList, 8, 1, 0, 1)

        If Ret = FAILURE Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
            Unload6(Me)
            Exit Sub
        End If

        'データ検索して画面表示
        Ret = getGdsHst()

        If Ret = FAILURE Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
            Unload6(Me)
            Exit Sub
        End If

        'フレックスグリッド設定(各業務)
        DoEvents6()
        Call setFlexGrid()

        If Err.Number <> 0 Then
            'エラーメッセージ表示
            Ret = ZZ00_Com.com_showMessage("K000E26", Myhwnd, PshBtnNo, get_ProcJpNm("ZK12"))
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
    '　　　2013/1/19 新規作成
    '------------------------------------
    Private Sub initControll()

        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'textboxを初期化
        For i = 0 To 1
            txtStcRpr(i).Text = ""
            txtStcRpr(i).Enabled = False
        Next

        '在庫検索画面からの引継ぎ情報を画面各項目に表示
        With g_CarInf
            txtStcRpr(0).Text = .gdsmodel & " - " & .gdstypenm
            txtStcRpr(1).Text = .frmhed & "-" & .frmno
        End With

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
    '　　　2013/1/19 新規作成
    '------------------------------------
    Private Sub setFlexGrid()
        Dim Index As Short 'カラム配列用
        Dim i As Short

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        '######-------------------在庫車両履歴グリッド設定---------------------######

        With FgrdList

            '履歴グリッド内データの表示位置設定
            For i = 0 To 7
                .FixedAlignment(i) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                .ColAlignment(i) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
            Next
            .ColAlignment(2) = VSFlex7.AlignmentSettings.flexAlignRightCenter

            '履歴グリッドのカラム非表示

            .ColHidden(0) = True
            .ColHidden(6) = True

            '履歴グリッドのカラム幅設定
            .ColWidth(1) = 1150
            .ColWidth(2) = 1200
            .ColWidth(3) = 1100
            .ColWidth(4) = 5000
            .ColWidth(5) = 1200
            .ColWidth(7) = 1200

            '履歴グリッドヘッダのキャプション設定
            .TextMatrix(0, 1) = "日付"
            .TextMatrix(0, 2) = "走行距離(km)"
            .TextMatrix(0, 3) = "区分"
            .TextMatrix(0, 4) = "内容"
            .TextMatrix(0, 5) = "ご商談番号"
            .TextMatrix(0, 7) = "ｽﾃｰﾀｽ"

            'グリッドをRow単位で選択
            .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow

            'グリッドを編集不可にする
            .Editable = VSFlex7.EditableSettings.flexEDNone

            'グリッドをソートしかできないようにする
            '.ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
            .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExSort

            'カラム幅の自動調節を抑止
            .AutoResize = False

            '表示フォーマットを設定
            .ColFormat(1) = "yyyy/mm/dd"
            .ColFormat(2) = "###,###,###;;;0"

        End With

    End Sub

    '------------------------------------
    '概要
    ' 在庫検索から引き継いだフレームナンバーで車両履歴を検索し、
    ' 画面に表示する
    '担当者
    ' 江崎
    '引数名     I/O           コメント
    ' 無し
    '戻値
    '　処理結果
    '履歴
    '　　　2013/1/19 新規作成
    '------------------------------------
    Private Function getGdsHst() As Short

        'Dim Rpr_RecSet As ADODB.Recordset     ' レコードセット
        Dim Ret As Short
        Dim i As Short
        Dim j As Short
        Dim colnum As Short
        Dim rownum As Short
        Dim status_nm As String = vbEmpty
        Dim status_cd As String = vbEmpty

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'getGdsHstを処理失敗で初期化
        getGdsHst = FAILURE

        '在庫車両履歴用レコードセット設定
        Ret = setCntHstCarRst()
        If Ret <> SUCCESS Then
            Exit Function
        End If

        'GRIDのデータソースをRecordsetに接続する
        FgrdList.DataSource = g_rstZK12GdsHst
        FgrdList.DataSource = Nothing

        If Err.Number <> 0 Then
            Exit Function
        End If

        g_rstZK12GdsHst.MoveLast()
        g_rstZK12GdsHst.MoveFirst()
        For i = 1 To g_rstZK12GdsHst.RecordCount
            status_nm = String.Empty
            status_cd = String.Empty
            '商談ステータスの設定
            If g_rstZK12GdsHst.Fields("bsn_statcd").Value.ToString() <> "" And g_rstZK12GdsHst.Fields("bsn_statcd").Value.ToString() <> "0" Then
                status_cd = g_rstZK12GdsHst.Fields("bsn_statcd").Value.ToString()
                Call setValItmBusSts(status_cd, status_nm)
                If status_nm <> "" Then
                    FgrdList.TextMatrix(i, 7) = status_nm
                End If
            Else
                FgrdList.TextMatrix(i, 7) = String.Empty
            End If

            g_rstZK12GdsHst.MoveNext()
        Next

        DoEvents6()
        Call setFlexGrid()

        Return SUCCESS

    End Function

    '--------------------------------------
    ' 概要
    ' 商談ステータスコードと名称の変換
    ' 担当者
    ' 江崎
    ' ﾊﾟﾗﾒｰﾀ
    ' 履歴
    '　　　2013/1/19 新規作成
    '--------------------------------------
    Private Sub setValItmBusSts(ByRef status_cd As String, ByRef status_nm As String)

        On Error Resume Next
        Err.Clear()

        Select Case status_cd
            Case "10"
                status_nm = "見積"
            Case "11"
                status_nm = "成約"
            Case "12"
                status_nm = "売上"
            Case "20"
                status_nm = "見積"
            Case "21"
                status_nm = "受付"
            Case "22"
                status_nm = "売上"
            Case "32"
                status_nm = "クイック"
            Case "42"
                status_nm = "自賠責"
            Case "13"
                status_nm = "見積取消"
            Case "14"
                status_nm = "成約取消"
            Case "15"
                status_nm = "売上取消"
            Case "23"
                status_nm = "見積取消"
            Case "24"
                status_nm = "受付取消"
            Case "25"
                status_nm = "売上取消"
            Case Else
                status_nm = ""
        End Select
    End Sub

    '--------------------------------------
    ' 概要
    ' 在庫車両履歴用レコードセットのセット
    ' 担当者
    '　江崎
    ' ﾊﾟﾗﾒｰﾀ
    '　なし
    ' 戻値
    ' 0:正常、1:異常
    ' 履歴
    '　　　2013/1/19 新規作成
    '--------------------------------------
    Private Function setCntHstCarRst() As Short

        On Error Resume Next
        Err.Clear()

        'Dim SQLString As String = "SELECT a.gds_hstcd,a.gds_hstdate, a.gds_hsttype, a.gds_hst, a.gds_milarge, a.bsn_cd, switch(a.bsn_statcd= '10','見積',a.bsn_statcd= '11','成約',a.bsn_statcd= '12','売上',a.bsn_statcd= '20','見積',a.bsn_statcd= '21','受付',a.bsn_statcd= '22','売上',a.bsn_statcd= '32','クイック',switch(a.bsn_statcd= '42','自賠責',a.bsn_statcd= '13','見積取消',a.bsn_statcd= '14','成約取消',a.bsn_statcd= '15','売上取消',a.bsn_statcd= '23','見積取消',a.bsn_statcd= '24','受付取消',a.bsn_statcd= '25','売上取消',true,'')) as bsn_statcd FROM htb_gdshst as a WHERE a.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(g_CarInf.frmhed), False) & " and " & "a.gds_frmno = " & ZZ00_Com.com_convSQL(Trim(g_CarInf.frmno), False) & " and a.del_flg = 0 "
        Dim SQLString As String = "SELECT a.gds_hstcd,a.gds_hstdate, a.gds_milarge, a.gds_hsttype, a.gds_hst, a.bsn_cd, a.bsn_statcd, '' as bsn_statnm FROM htb_gdshst as a WHERE a.gds_frmhed = " & ZZ00_Com.com_convSQL(Trim(g_CarInf.frmhed), False) & " and " & "a.gds_frmno = " & ZZ00_Com.com_convSQL(Trim(g_CarInf.frmno), False) & " and a.del_flg = 0 "
        Dim sortstring As String = "gds_hstdate DESC,gds_hstcd DESC"
        Dim ret As Short = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, sortstring, g_rstZK12GdsHst)

        'エラー処理
        If ret = 2 Or ret = 3 Then
            Return FAILURE
        End If

        Return SUCCESS

    End Function

    'yukuta modified start
    'グリッドのソート機能を使用するため削除
    ''--------------------------------------
    ''概要
    ''FlexGridソート処理
    ''担当者
    ''　江崎
    ''ﾊﾟﾗﾒｰﾀ
    ''　なし
    ''履歴
    ''　　　2013/1/19 新規作成
    ''--------------------------------------
    'Private Sub FgrdList_BeforeMouseDown(ByVal Button As Short, ByVal Shift As Short, ByVal X As Single, ByVal Y As Single, ByRef Cancel As Boolean) Handles FgrdList.BeforeMouseDown

    '    Dim strSortKey As String = "" 'ソートキー格納変数

    '    'エラー抑止
    '    On Error Resume Next
    '    Err.Clear()

    '    Me.Enabled = False

    '    With FgrdList
    '        If .MouseRow <> 0 Then '*一番上の行以外をクリックした場合*
    '            Me.Enabled = True
    '            ''Call setFlexGrid()
    '            Exit Sub '処理終了
    '        ElseIf .Rows = 1 Then
    '            Me.Enabled = True
    '            ''Call setFlexGrid()
    '            Exit Sub
    '        End If
    '    End With

    '    'どの列をクリックしたか
    '    Select Case FgrdList.ColSel
    '        Case 1 '日付
    '            strSortKey = "gds_hstdate"
    '        Case 2 '走行距離
    '            strSortKey = "gds_milarge"
    '        Case 3 '区分
    '            strSortKey = "gds_hsttype"
    '        Case 4 '内容
    '            strSortKey = "gds_hst"
    '        Case 5 'ご商談番号
    '            strSortKey = "bsn_cd"
    '        Case 7 'ｽﾃｰﾀｽ
    '            strSortKey = "bsn_statcd"
    '    End Select

    '    If g_rstZK12GdsHst.Sort = strSortKey & " ,gds_hstdate DESC" Then '*一度ソートをしている場合*
    '        g_rstZK12GdsHst.Sort = strSortKey & " DESC" & " ,gds_hstdate DESC" '降順でソートを行う
    '    Else
    '        g_rstZK12GdsHst.Sort = strSortKey & " ,gds_hstdate DESC" 'デフォルトは昇順
    '    End If

    '    DoEvents6()
    '    '    Call setFlexGrid
    '    Me.Enabled = True

    '    With FgrdList
    '        .ColWidth(1) = 1150
    '        .ColWidth(2) = 1200
    '        .ColWidth(3) = 1100
    '        .ColWidth(4) = 5000
    '        .ColWidth(5) = 1200
    '        .ColWidth(7) = 1200
    '    End With

    'End Sub
    'yukuta modified end

    '--------------------------------------------------------------
    ' 概要
    ' ハードコピーボタンクリック
    ' ハードコピーを行う
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2013/1/19 新規作成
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
    '　　　2013/1/19 新規作成
    '--------------------------------------
    Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        'メニューの閉じるボタンが押されたか判断
        If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
            Call btnBackMenu_Click()
        End If

    End Sub

    '--------------------------------------
    ' 概要
    ' 閉じるボタンクリック時、フォームをアンロードする
    ' 担当者
    ' 江崎
    ' パラメータ      なし
    ' 返り値  　      なし
    ' 履歴
    '　　　2013/1/19 新規作成
    '--------------------------------------
    Private Sub btnBackMenu_Click() Handles btnBackMenu.Click

        ' エラー抑止
        On Error Resume Next
        Err.Clear()

        g_NextScreenId = "ZK02"

        Unload6(Me)

    End Sub

    Private Sub frmZK12_Unload(ByRef value As Short) Handles Me.Unload
        '' グリッドデータソースをリリース
        FgrdList.DataSource = Nothing
        If Not g_rstZK12GdsHst Is Nothing Then
            '在庫車両履歴一覧レコードセットの開放
            g_rstZK12GdsHst.Close()
            g_rstZK12GdsHst = Nothing
        End If
    End Sub
End Class
