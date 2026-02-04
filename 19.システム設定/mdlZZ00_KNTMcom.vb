' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports System.Reflection
Imports hitoscom.C1FlexGrid.OvrFlxGrd

Friend Module mdlZZ00_KNTMcom

    '---------------------------------------------------------------------------------------------------
    '概要
    '   システム設定ＥＸＥの共通モジュール
    '担当者
    '   太田知克
    '履歴
    '   2001/09/16   新規作成
    '---------------------------------------------------------------------------------------------------

    Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)

    '定数
    Public Const MDL_NAME As String = "mdlZZ00_KNTM"
    ' MODIFIED NINOMIYA
    'Public Const COM_OBJ_NAME As String = "HITOSCOM.Common"
    Public Const COM_OBJ_NAME As String = "hitoscom.Common"
    '共通関数名
    Public Const SYSTEM_DB_ID As Short = 0
    'システムＤＢ識別子
    Public Const WORK_DB_ID As Short = 1
    'ワークＤＢ識別子
    Public Const EXCLUSIVE_MODE As Short = 1
    'オープンモード
    Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
    '起動パラメータ
    Public Const SET_ARGV As Short = 0
    'パラメータ設定識別子
    Public Const GET_ARGV As Short = 1
    'パラメータ取得識別子

    '外部変数
    Public ZZ00_Com As Object '共通関数
    Public SysDb As ADODB.Connection 'システムＤＢコネクション
    Public WorkDb As ADODB.Connection '作業ＤＢコネクション
    Public NextScreenId As String = "" '遷移先画面ＩＤ受け渡し用
    Public NextScreenJpNm As String = "" '遷移先業務日本語名
    Public MenuOffset As Short 'メニューボタンのオフセット位置
    Public gStore_Cd As String = ""
    Public gStore_Nm As String = ""
    Public gID As String = ""
    Public Err_Line() As Integer
    Public Err_Data() As String
    Public Err_Msg() As String
    Public Err_Cnt As Integer
    Public nRecCnt As Short '処理件数

    '---------------------------------------------------------------------------------------------------
    '概要
    '   システム設定ＥＸＥ実行時に呼ばれる関数。
    '   メニューＥＸＥより実行される。
    '   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/09/16   新規作成
    '---------------------------------------------------------------------------------------------------

#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

    <STAThread()> _
    Public Sub Main()

        ' TODO: On Error Resume Next

        Const FUNC_NAME As String = "Main"
        Dim ret As Short '処理結果格納用
        Dim BtnRet As Short '押下ボタン番号
        Dim Num As Short 'フォームの状態
        ' MODIFIED NINOMIYA START
        Dim asmCom As Assembly

        ' MODIFIED esaki
        If InitializeFormChaining6() Then Exit Sub

        asmCom = Assembly.LoadFrom("hitoscom.dll")
        ZZ00_Com = asmCom.CreateInstance(COM_OBJ_NAME)
        'ZZ00_Com = CreateObject6(COM_OBJ_NAME)
        ' MODIFIED NINOMIYA END
        If Err.Number <> 0 Then
            Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG)
            ApplicationExit6() : End
        End If

        '起動パラメータが規定値であるか確認する
        If Command() <> ARG_VALUE Then
            Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, "H.I.T.O.S.販売管理")
            ZZ00_Com = Nothing
            Call w32_ExitProcess(genumExitCode.genumExitCode_HitosHandOverNG)
            ApplicationExit6() : End
        End If

        '作業用データベースのセッションを開始する
        ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, EXCLUSIVE_MODE)
        If ret <> 0 Then
            ZZ00_Com = Nothing
            '2013/04/19 DB開けない場合はCloseできないため削除
            'WorkDb.Close()
            WorkDb = Nothing
            Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
            ApplicationExit6() : End
        End If

        'システムデータベースのセッションを開始する
        ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
        If ret <> 0 Then
            ZZ00_Com = Nothing
            WorkDb.Close()
            '2013/04/19 DB開けない場合はCloseできないため削除
            'SysDb.Close()
            WorkDb = Nothing
            SysDb = Nothing
            '2013/04/19 ロックエラーとそれ以外を分岐
            If ret = 1 Then
                Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionLockNG)
            Else
                Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
            End If
            ApplicationExit6() : End
        End If

        'メニュー処理がセットした引継ぎ情報を取得する
        ' TODO: Reg_Flg 宣言追加 ZZ00_Com.com_SetARGV(GET_ARGV, NextScreenId, WorkDb, Reg_Flg)
        Dim Reg_Flg As Short
        ret = ZZ00_Com.com_SetARGV(GET_ARGV, NextScreenId, WorkDb, Reg_Flg)
        If ret <> 0 Or Err.Number <> 0 Then
            ZZ00_Com = Nothing
            WorkDb.Close()
            SysDb.Close()
            WorkDb = Nothing
            SysDb = Nothing
            Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
            ApplicationExit6() : End
        End If

        'メニューオフセット位置のクリア
        MenuOffset = 0

        '<<< 主処理(フォーム呼出) >>>
        '遷移指定に従い画面を呼出す。メニュー処理呼出しによりループを終了する
        Do
            gID = ""

            Select Case NextScreenId
                Case "KN01"
                    ' MODIFIED esaki start
                    If frmKN01.Visible = False Then
                        frmKN01.Visible = True
                    Else
                        frmKN01.Show(VBRUN.FormShowConstants.vbModeless)
                    End If
                    ' MODIFIED esaki end    
                Case "KN02"
                    frmKN02.Show(VBRUN.FormShowConstants.vbModeless)
                Case "KN03"
                    frmKN03.Show(VBRUN.FormShowConstants.vbModeless)
                Case "KN04"
                    frmKN04.Show(VBRUN.FormShowConstants.vbModeless)
                Case "KN05"
                    frmKN05.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM02"
                    frmTM02.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM03"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM04"
                    frmTM04.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM05"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM06"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM07"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM08"
                    frmTM08.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM09"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM10"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM11"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM12"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM13"
                    frmTM13.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM14"
                    ' MODIFIED esaki start
                    If frmKN01.Visible = False Then
                        gID = "TM14"
                        frmKN01.Visible = True
                        Call frmKN01.DEL_OVER_DATA()
                    Else
                        gID = "TM14"
                        frmKN01.Show(VBRUN.FormShowConstants.vbModeless)
                    End If
                    ' MODIFIED esaki end    
                Case "TM15"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM16"
                    frmTM16.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM17"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM18"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM19"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM20"
                    frmTM20.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM21"
                    frmTM21.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM22"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM23"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM24"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM25"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM26"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM27"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM28"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case "TM29"
                    frmTM29.Show(VBRUN.FormShowConstants.vbModeless)
                    '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_S /////
                Case "TM31"
                    frmTM31.Show(VBRUN.FormShowConstants.vbModeless)
                    '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_E /////
                    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                Case "TM32"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                    '******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
                Case "TM99"
                    frmTM99.Show(VBRUN.FormShowConstants.vbModeless)
                Case Else
                    Exit Do
            End Select

            Do
                ' MODIFIED esaki start
                DoEvents6()
                Num = System.Windows.Forms.Application.OpenForms.Count  'フォームの状態を取得
                If IIf(frmKN01.Visible = True, Num > 1, Num > 2) Then     'フォームがアンロードされた場合
                    System.Threading.Thread.Sleep((100))
                Else
                    Exit Do
                End If
                ' MODIFIED esaki end
            Loop
        Loop

        '<<< 終了処理 >>>
        'メニュー用にパラメータをセットする
        ret = ZZ00_Com.com_SetARGV(SET_ARGV, NextScreenId, WorkDb, Reg_Flg)

        'リソースを開放してプログラムを終了する
        ZZ00_Com = Nothing
        WorkDb.Close()
        WorkDb = Nothing
        SysDb.Close()
        SysDb = Nothing

        Call w32_ExitProcess(genumExitCode.genumExitCode_OK)

    End Sub

    '--------------------------------------
    '概要
    '日本語業務名取得処理
    '担当者
    '橋本真矢
    'ﾊﾟﾗﾒｰﾀ
    'NextScreenId       ,I,遷移先画面ＩＤ
    '履歴
    '       新規作成    2001/09/14
    '--------------------------------------
    Public Sub get_ProcJpNm(ByRef NextScreenId As String)

        On Error Resume Next
        Err.Clear()

        ' サブメニューボタンを初期化する
        Select Case NextScreenId
            Case "KN02"
                NextScreenJpNm = "業務使用制限設定"
            Case "KN03"
                NextScreenJpNm = "バックアップ"
            Case "KN04"
                NextScreenJpNm = "リストア"
            Case "KN05"
                NextScreenJpNm = "環境設定"
            Case "TM02"
                NextScreenJpNm = "店舗情報登録"
            Case "TM03"
                NextScreenJpNm = "担当者名登録"
            Case "TM04"
                NextScreenJpNm = "新商品情報取込"
            Case "TM05"
                NextScreenJpNm = "接触事由登録"
            Case "TM06"
                NextScreenJpNm = "メーカー登録"
            Case "TM07"
                NextScreenJpNm = "保険会社登録"
            Case "TM08"
                NextScreenJpNm = "会員種類区分登録"
            Case "TM09"
                NextScreenJpNm = "使用本拠地登録"
            Case "TM10"
                NextScreenJpNm = "修理区分登録"
            Case "TM11"
                NextScreenJpNm = "在庫置場登録"
            Case "TM12"
                NextScreenJpNm = "仕入先名登録"
            Case "TM13"
                NextScreenJpNm = "クレジット利率登録"
            Case "TM15"
                NextScreenJpNm = "修理明細作業区分登録"
            Case "TM16"
                NextScreenJpNm = "自賠責保険料登録"
            Case "TM17"
                NextScreenJpNm = "職業登録"
            Case "TM18"
                NextScreenJpNm = "免許種別登録"
            Case "TM19"
                NextScreenJpNm = "趣味登録"
            Case "TM20"
                NextScreenJpNm = "お客様その他項目登録"
            Case "TM21"
                NextScreenJpNm = "登録書類出力項目登録"
            Case "TM22"
                NextScreenJpNm = "自店カテゴリ登録"
            Case "TM23"
                NextScreenJpNm = "登録地区登録"
            Case "TM24"
                NextScreenJpNm = "商品区分登録"
            Case "TM25"
                NextScreenJpNm = "自動車種別登録"
            Case "TM26"
                NextScreenJpNm = "特殊車用途登録"
            Case "TM27"
                NextScreenJpNm = "自賠区分登録"
            Case "TM28"
                NextScreenJpNm = "修理内容登録"
            Case "TM29"
                NextScreenJpNm = "商品情報登録"
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_S /////
            Case "TM31"
                NextScreenJpNm = "住所変更"
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_E /////
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "TM32"
                NextScreenJpNm = "e-JIBAI接続設定"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                '******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
            Case "TM33"
                NextScreenJpNm = "APE連携ファイル出力"
                '******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
        End Select

    End Sub

    '--------------------------------------
    '概要
    '   コンボボックスフォントサイズ設定(コントロールの動作不定のため)
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   frmForm         , I , 対象フォーム
    '履歴
    '   2001/10/20  新規作成
    '--------------------------------------
    Public Sub Combo_Size(ByVal frmForm As VB6Form)

        Dim cboCombo As Object = Nothing 'コンボボックスオブジェクト
        Dim cnt As Short '汎用カウンタ

        Err.Clear()
        On Error Resume Next

        For Each cboCombo In frmForm.Controls6
            With cboCombo
                If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then 'コントロールがxCombo Or xDropの場合
                    .Font.Size = 9 'フォントのサイズを9ptに変更
                    .CaptionFont.Size = 9 'キャプションフォントのサイズを9ptに変更

                    For cnt = 0 To .ListCount
                        .ItemFont(cnt).Size = 9 'アイテムフォントのサイズを9ptに変更
                    Next
                End If
            End With
        Next

        Err.Clear()

    End Sub

    '--------------------------------------
    '概要
    '   最左上セルフォーカス移動処理
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   frmForm         , I , 対象フォーム
    '履歴
    '   2001/10/20  新規作成
    '--------------------------------------
    Public Sub MoveFirstCell(ByVal flexGrid As OvrFlxGrd)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Row As Integer
        Dim Col As Integer
        Dim cnt As Integer

        With flexGrid
            Col = 0
            Row = 0

            If .Rows - 1 < 1 Then
                Exit Sub
            End If

            Do While .RowHidden(Row) = True Or Row < .FixedRows Or .ColHidden(Col) = True Or Col < .FixedCols
                If Col < .Cols - 1 Then
                    Col += 1
                Else
                    Col = .FixedCols

                    If Row < .Rows - 1 Then
                        Row += 1
                    Else
                        Row = .FixedRows
                    End If
                End If

                If Col = 0 And Row = 0 Then
                    Exit Do
                End If
            Loop

            .Redraw = VSFlex7.RedrawSettings.flexRDNone

            .Row = Row
            .Col = Col
            .ShowCell(.Row, .Col)

            .Redraw = VSFlex7.RedrawSettings.flexRDDirect
        End With

    End Sub

    '--------------------------------------
    '概要
    '   最右下セル判断
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   frmForm         , I , 対象フォーム
    '履歴
    '   2001/10/20  新規作成
    '--------------------------------------
    Public Function IsLastCell(ByVal frmForm As VB6Form) As Boolean

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim flexGrid As OvrFlxGrd
        Dim Row As Integer
        Dim Col As Integer
        Dim cnt As Integer

        If Not TypeOf frmForm.ActiveControl Is OvrFlxGrd Then 'アクティブコントロールがVSFlexGridではない場合
            Exit Function
        End If

        flexGrid = frmForm.ActiveControl
        With flexGrid
            Col = .Col
            Row = .Row

            If .Rows - 1 < 1 Then
                Return True
            End If

            Do
                If Col < .Cols - 1 Then
                    Col += 1
                Else
                    Col = .FixedCols

                    If Row < .Rows - 1 Then
                        Row += 1
                    Else
                        Row = .FixedRows
                    End If
                End If

                If Col = .Col And Row = .Row Then
                    Exit Do
                End If
            Loop While .RowHidden(Row) = True Or Row < .FixedRows Or .ColHidden(Col) = True Or Col < .FixedCols

            If Row <= .Row And Col <= .Col Then
                IsLastCell = True
            Else
                IsLastCell = False
            End If
        End With

    End Function

    '--------------------------------------
    '概要
    '   文字列より指定した文字のみを摘出
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   InDat           , I , 対象文字列(Text1.Text等)
    '   PickChr         , I , 摘出する文字("1234567890"等)
    '   CursorPos       ,I/O, カーソルの位置(Text1.SelStart等)
    '   返り値          , O , 処理された文字列
    '履歴
    '   新規作成    2001/10/20
    '--------------------------------------
    Public Function PickUpChr(ByVal InDat As String, ByVal PickChr As String, Optional ByRef CursorPos As Integer = 0) As String

        Dim cnt As Integer '処理位置

        'カーソルより右側の文字列を検索する
        For cnt = CursorPos + 1 To Len6(InDat)
            If InStr(1, PickChr, Mid(InDat, cnt, 1), CompareMethod.Binary) = 0 Then '処理位置にある文字が必要ない文字である場合
                Mid(InDat, cnt, 1) = ControlChars.NullChar 'その文字をNull文字に変える
            End If
        Next

        'カーソルより左側の文字列を検索する
        For cnt = 1 To CursorPos
            If InStr(1, PickChr, Mid(InDat, cnt, 1), CompareMethod.Binary) = 0 Then '処理位置にある文字が必要ない文字である場合
                Mid(InDat, cnt, 1) = ControlChars.NullChar 'その文字をNull文字に変える
                CursorPos -= 1 'カーソル位置を左にずらす
            End If
        Next

        'Null文字を削除する
        Return Replace(InDat, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)

    End Function

End Module
