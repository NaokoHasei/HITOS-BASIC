' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

#Region "Global migration warnings"

#End Region
Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic
Imports System.Reflection
Imports System.Drawing.Drawing2D
'modified yukuta start
Imports System.Runtime.InteropServices
Imports System.Data.OleDb
Imports Microsoft.Win32
Imports System.Data

'modified yukuta end

'================================e-JIBAI　START=================================================
'e-JIBAIデータ構造体
<VB6Object("hitoscom.str_EJIBAI_PARAM")> _
Public Structure str_EJIBAI_PARAM

    Public regkana As String '   登録番号（かな）
    Public regno As String '   登録番号（番号）
    Public bsn_date As String '   成約日（受付日）（売上日）
    Public f_head As String '   フレームナンバー(Fhead)
    Public f_no As String '   フレームナンバー(Fno)
    Public cal_term As String '   保険期間（製品商談のみ設定）
    Public md_kbn As String '   MD区分（製品商談のみ設定）
    Public motlmt As String '   車検期限
    Public zip_no_1 As String '   郵便番号1
    Public zip_no_2 As String '   郵便番号2
    Public add_1 As String '   住所1
    Public add_2 As String '   住所2
    Public add_3 As String '   住所3
    Public cst_nm1 As String '   お客様名1
    Public cst_nm2 As String '   お客様名2
    Public cst_nmkn1 As String '   お客様カナ1
    Public cst_nmkn2 As String '   お客様カナ2
    Public tel_no As String '   電話番号
    Public car_cd As String '   自動車種別区分（製品商談のみ設定）
End Structure

<System.Runtime.InteropServices.ProgID("hitoscom.Common")> _
<VB6Object("hitoscom.Common")> _
Public Class Common
    Implements IDisposable

    '--------------------------------------
    '概要
    '   HITOS共通関数クラス
    '担当者
    '   太田知克
    '履歴
    '   2001/8/22   新規作成
    '--------------------------------------

    Private Const G_SYSVER As String = "5.90"   '表示用バージョン情報

    '変数宣言
    Private g_MenuBtnTotal As Short 'メニューボタンの総数
    Private g_MenuBtnIndex As Short '画面左端に表示されているボタンの番号
    Private g_MenuBtnEnabled As Object '抑止情報配列
    Private g_MenuBitMapNo As Object '画像番号情報配列
    Private g_AplIDofMenuBtn As Object '業務ＩＤ情報配列
    'modified yukuta start
    Private g_MenuBtnCaption As Object 'メニューボタンの表示名
    Private g_RowsDefaultSize As Integer '画面初期表示時のGridの行高保存
    'modified yukuta end
    Private m_SearchObj As GrapeCity.Win.Editors.GcAddress
    Private g_AplAuthStats As String = "" '業務規制処理で、認証ＯＫとなった場合、
    '認証した業務のID(２文字）をここに追加していく
    '共通関数クラスがなくなるまで（＝別サブのEXEを起動するまで）
    '有効。別EXE起動時はパラメータ引き継ぎ関数で引き継ぐ

    Private gobjgetRes As Object 'リソース取得クラス
    Private DefaultBtn As Short 'メッセージボックスのデフォルトボタン

    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
    Private ie As SHDocVw.WebBrowser_V1 'IEオブジェクト
    Private sw As New SHDocVw.ShellWindowsClass 'SHELLウィンドウオブジェクト
    'e-JIBAI関係
    Private Const EJIBAI_MMENU As String = "0"
    Private Const EJIBAI_RDATA As String = "1"
    Private Const eJIBAI_HDR As String = "eJIBAI"
    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////

    '定数宣言
    Private Const SCROLLBAR_SIZE As Single = 275
    'Scrollバーのサイズ(Scroll領域再表示処理で使用）

    Private Const PARAM_SYSMDB As String = "PATH_SYSMDB"
    'システムデータベースファイルの設定ファイル中のパラメータ名
    Private Const PARAM_REG_KEY As String = "HITOS_REG_KEY"
    'レジスト状態保持キー

    Private Const FNAME_SYSMDB As String = "HITOS.MDB"
    'システムデータベースファイル名
    Private Const FNAME_TMPMDB As String = "HITOSTMP.MDB"
    '作業用データベースファイル名

    Private Const EXENM_MNU As String = "hitos.exe"
    'メインメニュー実行ファイル
    Private Const EXENM_CST As String = "hitoscst.exe"
    'お客様管理系実行ファイル
    Private Const EXENM_BUS As String = "hitosbus.exe"
    '商談系実行ファイル
    Private Const EXENM_REP As String = "hitosrep.exe"
    '商談系実行ファイル
    Private Const EXENM_RPT As String = "hitosrpt.exe"
    '登録書類系実行ファイル
    Private Const EXENM_COM As String = "hitossub.exe"
    '共通画面系実行ファイル
    Private Const EXENM_SYS As String = "hitossys.exe"
    'システム設定系実行ファイル

    Private Const PSWD_SYSMDB As String = "hitospass01"
    'システムデータベースパスワード
    Private Const PSWD_TMPMDB As String = "hitospass01"
    '作業用データベースパスワード

    Private Const TBLNM_TMPMDB As String = "MTB_APLPARAM"
    '作業用データベースの、パラメータ引き継ぎテーブル名
    Private Const PARM_REG_KEY As String = "HITOS_REGED"
    '永久有効認証キー
    Private Const OprFlgClm As String = "_oprflg"

    Private Const PARAM_EXEC_CMDLINE As String = "HITOS_HAND_OVER"
    'ＥＸＥ実行時のコマンドライン

    Private Const EXEC_NONE As Short = 0
    Private Const EXEC_NOWAIT As Short = 1
    Private Const EXEC_WAIT As Short = 2
    Private Const NULL_ERROR As Short = 94
    Private Const GSERIALSTRING_CHAR As String = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz"

    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
    Private Const EJIBAI_DTESYS_CD As String = "S40HH"
    'e-JIBAI用送信元代理店コード
    Private Const EJIBAI_CONTROLID As String = "ShoumeishoKeiyakuHikikomiSakuseiControl"
    'e-JIBAI用送信元代理店コード
    Private Const EJIBAI_PAGEID As String = "NoPageID"
    'e-JIBAI用送信元代理店コード
    Private Const EJIBAI_ACTIONID As String = "NoActionID"
    'e-JIBAI用送信元代理店コード
    Private Const EJIBAI_REQID As String = "DH02"
    'e-JIBAI用送信元代理店コード
    '================================e-JIBAI　END===================================================
    '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////

    'modified yukuta start
    'ＩＭＥ制御関連
    ' 定数
    Private Const IME_CMODE_ALPHANUMERIC As Integer = &H0
    Private Const IME_CMODE_NATIVE As Integer = &H1
    Private Const IME_CMODE_JAPANESE As Integer = IME_CMODE_NATIVE
    Private Const IME_CMODE_KATAKANA As Integer = &H2
    Private Const IME_CMODE_LANGUAGE As Integer = &H3
    Private Const IME_CMODE_FULLSHAPE As Integer = &H8
    Private Const IME_CMODE_ROMAN As Integer = &H10
    Private Const IME_SMODE_NONE As Integer = &H0
    Private Const IME_SMODE_PLAURALCLAUSE As Integer = &H1
    Private Const IME_SMODE_SINGLECONVERT As Integer = &H2
    Private Const IME_SMODE_AUTOMATIC As Integer = &H4
    Private Const IME_SMODE_PHRASEPREDICT As Integer = &H8

    ' Declareステートメント
    Private Declare Function ImmGetContext Lib "imm32.dll" _
    (ByVal Handle As IntPtr) _
    As IntPtr

    Private Declare Function ImmSetOpenStatus Lib "imm32.dll" _
    (ByVal himc As IntPtr, <MarshalAs(UnmanagedType.Bool)> ByVal fOpen As Boolean) _
    As <MarshalAs(UnmanagedType.Bool)> Boolean

    Private Declare Function ImmGetConversionStatus Lib "imm32.dll" _
    (ByVal himc As IntPtr, ByRef lpdw As Integer, ByRef lpdw2 As Integer) _
    As <MarshalAs(UnmanagedType.Bool)> Boolean

    Private Declare Function ImmSetConversionStatus Lib "imm32.dll" _
    (ByVal himc As IntPtr, ByVal dw1 As Integer, ByVal dw2 As Integer) _
    As <MarshalAs(UnmanagedType.Bool)> Boolean

    Private Declare Function ImmReleaseContext Lib "imm32.dll" _
    (ByVal hWnd As IntPtr, ByVal hIMC As IntPtr) _
    As <MarshalAs(UnmanagedType.Bool)> Boolean
    'modified yukuta end

    ''2014/05/23 NOBUTA START
    Public Const DATA_MENBER_NAME As String = "ManyRecords"
    ''2014/05/23 NOBUTA END

    '--------------------------------------
    '概要
    '   画面をキャプチャーし、印刷する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_prtScreenImage() As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim objHCP As HCP = New HCP() 'ハードコピークラス
        Dim Ret As Short '関数戻り値格納用
        Dim btnret As Short '押下ボタン格納用

        'ハードコピークラスインスタンス作成

        objHCP.CaptureActiveWindow() '画面キャプチャー関数
        If Err.Number <> 0 Then '実行時エラー発生時
            '(x)｢画面のハードコピーに失敗しました。｣(OK)
            Ret = com_showMessage("K000E14", 0, btnret)
        End If

        objHCP = Nothing 'ハードコピークラスインスタンス破棄

        com_prtScreenImage = GRETVAL_OK '処理結果正常として処理を終了する
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   指定されたメッセージＩＤから、メッセージをメッセージファイルより取得し、
    '   メッセージを表示し、押下されたボタン番号を返却する
    '   異常発生時のメッセージ表示は当処理内で行う
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   msgID           , I , 表示するメッセージＩＤ
    '   Frm_ID          , I , 表示フォームハンドル
    '   PushBtn         , O , 押下されたボタンの番号（ＶＢのMSGBOX関数の返り値に準拠）
    '   Param           , I , 埋め込みパラメータ１～５（省略可能）
    '   返り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_showMessage(ByVal msgID As String, ByVal Frm_ID As Integer, ByRef PushBtn As Short, ByVal ParamArray Param() As Object) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim getMsg As String = "" '取得メッセージ
        Dim getBtnTyp As String = "" '取得ボタンタイプ
        Dim MsgTyp As Short 'メッセージ区分
        Dim Cnt As Integer 'ループカウント
        Dim Ret As Integer '処理結果格納

        If msgID = "K000Q05" Or msgID = "K000Q27" Then 'メッセージが「元の画面に選択したデータを反映させます。よろしいですか？」の場合
            PushBtn = MsgBoxResult.Yes 'メッセージを表示しないでYesを返す
            Return GRETVAL_OK '処理結果正常として処理を終了する
        End If
        If msgID = "JB01Q14" Or msgID = "KK02Q05" Or msgID = "KK04Q01" Or msgID = "KK06Q01" Or msgID = "TR01Q01" Or msgID = "ZK02Q06" Or msgID = "ZK03Q04" Or msgID = "ZK04Q04" Then
            PushBtn = MsgBoxResult.Ok
            Return GRETVAL_OK '処理結果正常として処理を終了する
        End If

        Const msgCantOpen As String = "メッセージファイルのオープンに失敗しました"
        Const msgNoID As String = "メッセージコードが存在しません"
        Const msgInvID As String = "メッセージＩＤが不正です"
        Const Title As String = "H.I.T.O.S.販売管理"

        com_showMessage = GRETVAL_NG '処理結果を異常で設定

        '----- メッセージ区分判定
        Select Case Mid(msgID, 5, 1) 'メッセージIDの頭5バイト目でメッセージ区分を判断
            Case "Q" '質問メッセージ
                MsgTyp = MsgBoxStyle.Question
            Case "W" 'エラーメッセージ
                MsgTyp = MsgBoxStyle.Critical
            Case "E" '注意メッセージ
                MsgTyp = MsgBoxStyle.Exclamation
            Case "I" '情報メッセージ
                MsgTyp = MsgBoxStyle.Information
            Case Else 'それ以外の文字
                '(x)｢メッセージＩＤが不正です｣(OK)
                Ret = MessageBox(Frm_ID, msgInvID & "(" & msgID & ")", Title, MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Critical + MsgBoxStyle.SystemModal)
                Err.Clear() 'エラーを初期化する
                Exit Function '処理を終了
        End Select

        '----- メッセージ文言を取得する
        Ret = getMessage(msgID, getBtnTyp, getMsg) 'メッセージ文言を取得する
        Select Case Ret '実行時エラー判定
            Case 1 'ファイルなし
                '(x)｢メッセージファイルのオープンに失敗しました｣(OK)
                Ret = MessageBox(Frm_ID, msgCantOpen & "(" & msgID & ")", Title, MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Critical + MsgBoxStyle.SystemModal)
                Err.Clear() 'エラーを初期化する
                Exit Function '処理を終了
            Case 2 'IDなし
                '(x)｢メッセージコードが存在しません｣(OK)
                Ret = MessageBox(Frm_ID, msgNoID & "(" & msgID & ")", Title, MsgBoxStyle.DefaultButton1 + MsgBoxStyle.Critical + MsgBoxStyle.SystemModal)
                Err.Clear() 'エラーを初期化する
                Exit Function '処理を終了
            Case 3 'その他エラー
        End Select

        '----- 置換文字変更処理
        getMsg = Replace(getMsg, "&", ControlChars.Cr, , , CompareMethod.Binary) '改行文字を改行コードに置き換える

        For Cnt = LBound6(Param) To UBound6(Param)
            getMsg = Replace(getMsg, "#", Param(Cnt), 1, 1, CompareMethod.Binary) '埋め込み文字の置き換え
        Next

        '----- メッセージ表示
        PushBtn = MessageBox(Frm_ID, getMsg, Title, MsgTyp Or CInt(getBtnTyp) + MsgBoxStyle.SystemModal + DefaultBtn)

        com_showMessage = GRETVAL_OK '処理結果正常として処理を終了する
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   業務の規制チェックを行い、規制中であれば認証を促す
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   dbSysConnection , I , システムデータベース接続オブジェクト
    '   dbTmpConnection , I , 作業用データベース接続オブジェクト
    '   process_ID      , I , 業務ID
    '   hWnd            , I , フォームハンドル
    '   返り値          , O , チェック結果(0:認証OK、1:認証NG)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_chkAplExec(ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal process_ID As String, ByVal hWnd As Integer) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim myRst As ADODB.RecordSet 'システムDBの業務規制テーブル用Recordset
        Dim myRstTmp As ADODB.RecordSet '作業用DBの業務規制テーブル用Recordset(認証済みフラグの取得)

        Dim i As Short 'ループ用変数
        Dim Ret As Short '処理結果格納変数

        Dim btntyp As String = "" 'メッセージ取得処理CALL用ボタンタイプ(未使用)
        Dim showmsg As String = "" 'パスワード要求画面に貼り付けるメッセージ
        Dim SubSysID As String = "" 'サブシステムID(業務ID先頭2文字)
        Dim SQLString As String = "" 'SQL文字列
        Dim flgAuth As Integer '認証済みフラグ

        com_chkAplExec = GRETVAL_NG '処理結果をシステムエラーに設定

        'エラー処理を楽にするために1回だけのループを作成
        For i = 1 To 1
            '----- サブシステムIDを取得
            SubSysID = Mid(process_ID, 1, 2) 'サブシステムIDを取得

            '----- システムデータベース業務制限マスタ読み込み
            SQLString = "SELECT limit_flg, password, process_nm FROM mtb_process WHERE process_id = '" & SubSysID & "'"
            Ret = com_makNewRecordset(dbSysConnection, SQLString, "", myRst)

            If Ret <> GRETVAL_OK Or Err.Number <> 0 Then '実行時エラー発生時
                Exit For '処理終了
            End If

            If myRst.EOF Then '業務制限マスタに該当レコード無し
                Exit For '処理終了
            End If

            If myRst.Fields("limit_flg").Value = "0" Then '制限なし
                com_chkAplExec = GRETVAL_OK '処理結果を正常として処理を終了
                Exit For '処理終了
            ElseIf myRst.Fields("limit_flg").Value <> "1" Then 'コード値異常
                Exit For '処理終了
            End If

            '----- 作業用データベース業務制限マスタ読み込み
            SQLString = "SELECT auth_flg FROM mtb_process WHERE process_id = '" & SubSysID & "'"
            Ret = com_makNewRecordset(dbTmpConnection, SQLString, "", myRstTmp)
            If Ret <> GRETVAL_OK Or Err.Number <> 0 Then '実行時エラー発生時
                Exit For '処理終了
            End If

            flgAuth = CInt(myRstTmp.Fields("auth_flg").Value)

            If flgAuth = 1 Then '認証済み
                com_chkAplExec = GRETVAL_OK '処理結果を正常として処理を終了
                Exit For '処理終了
            ElseIf flgAuth <> 0 Then 'コード値異常
                Exit For '処理終了
            End If

            '----- パスワード入力催促処理
            Load6(frmZZ00_InputPswd) 'パスワード入力画面をロード

            '｢#は業務規制中です。&規制解除パスワードを入力してください。｣
            Ret = getMessage("K000I13", btntyp, showmsg) '画面に貼りつける文言を取得
            If Ret <> GRETVAL_OK Then '実行時エラー発生時

                Exit For '処理終了
            End If

            showmsg = Replace(showmsg, "&", ControlChars.Cr, , , CompareMethod.Binary) 'メッセージ中の改行を変換
            'メッセージに業務IDを埋め込み
            showmsg = Replace(showmsg, "#", myRst.Fields("process_nm").Value, , , CompareMethod.Binary)

            frmZZ00_InputPswd.lblMessage.Caption = showmsg 'メッセージをラベルに貼り付け

            ZZ00answerPass = myRst.Fields("Password").Value 'パスワードを設定

            If Err.Number <> 0 Then '実行時エラー発生時
                Exit For '処理終了
            End If

            If SubSysID = "KN" Then 'システム設定の認証は一時パスワードを許可する
                ZZ00ODP = com_getOTP()
            Else
                ZZ00ODP = vbNullString
            End If

            frmZZ00_InputPswd.Show(VBRUN.FormShowConstants.vbModal) 'パスワード要求画面を表示

            If Err.Number <> 0 Then '実行時エラー発生時
                Exit For '処理終了
            End If

            If ZZ00isAuthorized = True Then '業務規制ありだが認証OKで処理を終了
                '作業用テーブルの認証フラグを認証済みに更新
                SQLString = "UPDATE mtb_process SET auth_flg = 1 WHERE process_id = '" & SubSysID & "'"
                dbTmpConnection.Execute(SQLString)
                If Err.Number <> 0 Then
                    Exit For '処理終了
                End If

                com_chkAplExec = GRETVAL_OK '処理結果を正常として処理を終了
                Exit For '処理終了
            Else
                Exit For '処理終了
            End If
        Next

        If Not (myRst Is Nothing) Then 'レコードセットオブジェクトがまだ有る場合
            myRst.Close() 'レコードセットオブジェクトをクローズ
            myRst = Nothing
        End If

        If Not (myRstTmp Is Nothing) Then 'レコードセットオブジェクトがまだ有る場合
            myRstTmp.Close() 'レコードセットオブジェクトをクローズ
            myRstTmp = Nothing
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   データベースとのセッションをオープンする
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   DBType          , I , セッションを張るDBのタイプ（0:システムMDB、1:作業用MDB)
    '   DBConnection    , O , 作成されたConnectionオブジェクト
    '   OpenMode        , I , ＭＤＢ排他モード(0:共有 1:排他) Ｏｐｔｉｏｎ
    '   戻り値          , O , 処理結果(0:成功 1:ロックエラー 2:その他エラー)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_dbStartSession(ByVal DBType As Short, ByRef DBConnection As ADODB.Connection, Optional ByVal OpenMode As Short = 0) As Object

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim DBFilePath As String = "" 'DBファイルのパス
        Dim Ret As Short '処理結果格納用配列
        Dim myPasswd As String = ""

        com_dbStartSession = 2 '処理結果をその他異常に設定

        '----- データベースファイル名、パスワードを取得
        Ret = getDBName(DBType, DBFilePath, myPasswd)
        If Ret <> 0 Then '実行時エラー発生時
            com_dbStartSession = Ret '処理結果を戻り値に設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        '----- コネクションの確立
        DBConnection = New ADODB.Connection()
        ' MODIFIED sugisawa not use Persist Security Info.
        'DBConnection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Persist Security Info=False;" & "Data Source=" & DBFilePath & ";" & _
        '"Jet OLEDB:Database Password=" & myPasswd & ";"
        DBConnection.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Data Source=" & DBFilePath & ";" & "Jet OLEDB:Database Password=" & myPasswd & ";"
        ' MODIFIED sugisawa not use Property
        'DBConnection.Properties("Jet OLEDB:Database Password").Value = myPasswd
        ' MODIFIED sugisawa use Client Cursor
        DBConnection.CursorLocation = ADODB.CursorLocationEnum.adUseServer
        'ADOCursorLocationEnum.adUseServer

        If OpenMode = Db_Share_Mode Then
            DBConnection.Mode = ADODB.ConnectModeEnum.adModeReadWrite
        Else
            DBConnection.Mode = ADODB.ConnectModeEnum.adModeShareExclusive
        End If
        DBConnection.Open()

        If Err.Number <> 0 Then '実行時エラー発生時
            If Err.Number = Lock_Fault Then
                com_dbStartSession = 1
            Else
                com_dbStartSession = 2
            End If
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If
        ' MODIFIED sugisawa not use Property
        ' DBConnection.Properties("Jet OLEDB:Transaction Commit Mode").Value = 1

        com_dbStartSession = 0
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   SQL文を実行し、新規にRecordsetオブジェクトを作成する
    '担当者
    '   NTT-ITN 橋本
    'ﾊﾟﾗﾒｰﾀ
    '   DBConnection    , I , 使用するDBConnectionオブジェクト
    '   SQLString       , I , 実行するSQL文字列
    '   SortString      , I , ソート文字列
    '   NewRecordset    , O , 作成したRecrordsetオブジェクト
    '   戻り値          , O , 処理結果(0:正常、1異常）
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_makNewRecordset(ByVal DBConnection As ADODB.Connection, ByVal SQLString As String, ByVal SortString As String, ByRef NewRecordset As ADODB.Recordset, Optional ByRef ERR_NUMBER As Integer = 0) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        com_makNewRecordset = 3 '返り値を異常で初期化

        '----- レコードセットのオープン
        NewRecordset = New ADODB.Recordset()
        With NewRecordset
            .CursorLocation = ADODB.CursorLocationEnum.adUseClient
            .Open(SQLString, DBConnection, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, 1)
            .Sort = SortString
        End With

        If Err.Number <> 0 Then '実行時エラー発生時
            If Err.Number = Lock_Fault Then
                com_makNewRecordset = 2
            Else
                com_makNewRecordset = 3
            End If
            ERR_NUMBER = Err.Number
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        If NewRecordset.State = 0 Then
            com_makNewRecordset = 0
        Else
            If NewRecordset.BOF = False And NewRecordset.EOF = False Then
                NewRecordset.MoveLast()
            End If

            If NewRecordset.RecordCount = 0 Then
                com_makNewRecordset = 1
            Else
                com_makNewRecordset = 0
            End If

            If NewRecordset.BOF = False And NewRecordset.EOF = False Then
                NewRecordset.MoveFirst()
            End If
        End If
        ERR_NUMBER = Err.Number
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   VSFlexGridの初期化を行う
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   myFlexGrid      , I , 初期化するVSFlexGrid
    '   Cols            , I , VSFlexGridの総列数
    '   Rows            , I , VSFlexGridの総行数
    '   FixedCols       , I , VSFlexGridの固定列数
    '   FixedRows       , I , VSFlexGridの固定行数
    '   戻り値          , O , 0:正常 1:異常
    '履歴
    '   2001/10/9   新規作成
    '--------------------------------------
    Public Function com_initFlexGrid(ByVal myFlexGrid As Object, ByVal Cols As Integer, ByVal Rows As Integer, ByVal FixedCols As Integer, ByVal FixedRows As Integer) As Short

        On Error GoTo com_initFlexGrid_Err 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Cnt As Integer '汎用カウンタ


        ' MODIFIED sugisawa start
        Dim dotnetGrid As C1.Win.C1FlexGrid.C1FlexGrid

        If TypeOf myFlexGrid Is VSFLEX7L_WPOCX.VB6VSFlexGrid Or _
                        TypeOf myFlexGrid Is VSFLEX7_WPOCX.VB6VSFlexGrid Then
            ' use for VB6. ocx wrapper grid source
            'グリッドの初期化
            With myFlexGrid
                .Clear()

                .Enabled = True

                .Cols = Cols
                .Rows = Rows

                .FixedCols = FixedCols
                .FixedRows = FixedRows

                .AllowBigSelection = False
                .AllowSelection = False
                .AllowUserFreezing = VSFlex7.AllowUserFreezeSettings.flexFreezeNone
                .AllowUserResizing = VSFlex7.AllowUserResizeSettings.flexResizeBoth
                .Appearance = VSFlex7.AppearanceSettings.flex3D
                .AutoResize = True
                .AutoSearch = VSFlex7.AutoSearchSettings.flexSearchNone
                .AutoSearchDelay = 2
                .AutoSizeMode = VSFlex7.AutoSizeSettings.flexAutoSizeColWidth
                .AutoSizeMouse = True
                .BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
                .BackColorBkg = System.Drawing.Color.FromArgb(128, 128, 128)
                .BackColorAlternate = System.Drawing.Color.FromArgb(192, 192, 255)
                .BackColorSel = System.Drawing.Color.FromArgb(128, 128, 128)
                .DataMode = VSFlex7.DataModeSettings.flexDMBoundBatch
                .Editable = VSFlex7.EditableSettings.flexEDKbdMouse
                .ExplorerBar = VSFlex7.ExplorerBarSettings.flexExNone
                .ForeColorSel = System.Drawing.Color.FromArgb(255, 255, 255)
                .FocusRect = VSFlex7.FocusRectSettings.flexFocusInset
                .GridColor = System.Drawing.Color.Blue
                .GridColorFixed = System.Drawing.Color.Blue
                .GridLines = VSFlex7.GridStyleSettings.flexGridFlatVert
                .GridLinesFixed = VSFlex7.GridStyleSettings.flexGridFlat
                .SelectionMode = VSFlex7.SelModeSettings.flexSelectionByRow
                .TabBehavior = VSFlex7.TabBehaviorSettings.flexTabCells
                .VirtualData = True

                For Cnt = 0 To Cols - 1
                    .FixedAlignment(Cnt) = VSFlex7.AlignmentSettings.flexAlignCenterCenter
                Next

                For Cnt = 0 To Cols - 1
                    .ColAlignment(Cnt) = VSFlex7.AlignmentSettings.flexAlignLeftCenter
                Next
            End With
        Else
            ' use for .net. FlexGrid for Windows Form source
            dotnetGrid = myFlexGrid
            With dotnetGrid


                'Gridクリア前の行高保存
                Dim intRowsDefaultSize As Integer
                If g_RowsDefaultSize = 0 Then
                    '画面初期表示時は行高デフォルト値取得＆行高"15"をセット
                    g_RowsDefaultSize = dotnetGrid.Rows.DefaultSize
                    intRowsDefaultSize = 15
                Else
                    If g_RowsDefaultSize = dotnetGrid.Rows.DefaultSize Then
                        '行高がデフォルト値のままなら行高を"15"に補正
                        intRowsDefaultSize = 15
                    Else
                        'Gridクリア前の行高保存
                        intRowsDefaultSize = dotnetGrid.Rows.DefaultSize
                    End If
                End If

                .Clear()
                .Enabled = True

                .Cols.Count = Cols
                .Rows.Count = Rows
                .Cols.Fixed = FixedCols
                .Rows.Fixed = FixedRows
                .Rows.DefaultSize = intRowsDefaultSize
                .SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row
                .AllowFreezing = C1.Win.C1FlexGrid.AllowFreezingEnum.None
                .AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Both
                .BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Fixed3D
                .AutoResize = True
                .AutoSearch = VSFlex7.AutoSearchSettings.flexSearchNone
                .AutoSearchDelay = 2
                .AutoSizeCols()
                .AllowResizing = C1.Win.C1FlexGrid.AllowResizingEnum.Both
                .Styles.Normal.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
                .Styles.EmptyArea.BackColor = System.Drawing.Color.FromArgb(128, 128, 128)
                .Styles.Alternate.BackColor = System.Drawing.Color.FromArgb(192, 192, 255)
                .Styles.Highlight.BackColor = System.Drawing.Color.FromArgb(128, 128, 128)
                .Styles.Focus.BackColor = System.Drawing.Color.FromArgb(128, 128, 128)
                .Styles.Editor.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
                .Styles.Editor.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0)
                ' MODIFIED sugisawa nothing property
                '.DataMode = VSFlex7.DataModeSettings.flexDMBoundBatch
                .AllowEditing = True
                .AllowDragging = C1.Win.C1FlexGrid.AllowDraggingEnum.None
                .Styles.Highlight.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
                .FocusRect = C1.Win.C1FlexGrid.FocusRectEnum.Inset
                .Styles.Normal.Border.Color = System.Drawing.Color.Blue
                .Styles.Fixed.Border.Color = System.Drawing.Color.Blue
                .Styles.Normal.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.Raised
                '.Styles.Normal.Margins.Bottom = 0
                '.Styles.Normal.Margins.Left = 0
                '.Styles.Normal.Margins.Right = 0
                '.Styles.Normal.Margins.Top = 0
                .Styles.Fixed.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.Flat
                .SelectionMode = C1.Win.C1FlexGrid.SelectionModeEnum.Row
                .KeyActionEnter = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross
                .KeyActionTab = C1.Win.C1FlexGrid.KeyActionEnum.MoveAcross

                ' MODIFIED sugisawa nothing property
                '.VirtualData = True

                For Cnt = 0 To Cols - 1
                    .Cols(Cnt).TextAlignFixed = C1.Win.C1FlexGrid.TextAlignEnum.CenterCenter
                Next
                For Cnt = 0 To Cols - 1
                    '2013/07/30 Ver5.30 START
                    .Cols(Cnt).TextAlign = C1.Win.C1FlexGrid.TextAlignEnum.LeftCenter
                    '2013/07/30 Ver5.30 END
                Next
            End With
        End If
        ' MODIFIED sugisawa end


        com_initFlexGrid = GRETVAL_OK '正常終了
        Err.Clear() 'エラーを初期化する

        Exit Function

com_initFlexGrid_Err:

        com_initFlexGrid = GRETVAL_NG '異常終了
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   各業務のメニューボタンを初期化する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   btnMenyArray    , I , 初期化するメニューボタン配列
    '   AplID           , I , 呼出元業務ＩＤ
    '   Offset_Pos      , I , 表示用位置オフセット
    '   戻り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/08/29  太田    新規作成
    '   2003/12/09  江崎(仮) 大量住所変更機能追加
    '   2004/12/24  修正 SAGARA Ver4.0対応(調整項目15)
    '--------------------------------------
    Public Function com_initMenuBtn(ByVal btnMenuArray As Object, ByVal AplID As String, Optional ByVal Offset_Pos As Short = 0) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short '汎用ループ変数

        com_initMenuBtn = GRETVAL_NG '返り値を異常に設定

        '----- メニュー用内部変数を初期化
        g_MenuBtnTotal = 0
        If Offset_Pos <> 0 Then
            g_MenuBtnIndex = Offset_Pos
        Else
            g_MenuBtnIndex = Offset_Pos + 1
        End If

        '----- メニューボタンのスタイルを設定する
        For i = 0 To 7
            Call com_initSSCommand(btnMenuArray(i), 0, "")
        Next

        '----- 業務IDによって処理を分岐
        Select Case AplID
            Case "KJ01"
                g_MenuBtnTotal = 6
                g_MenuBitMapNo = Array6(6200, 6201, 6202, 6700, 6300, 6301)
                g_MenuBtnEnabled = Array6(True, True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("SH01", "SY01", "BY01", "UK01", "TR01", "JB01")
                'modified yukuta
                g_MenuBtnCaption = Array6("製品商談", "修理商談", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ", "入金処理", "登録書類" & vbCrLf & "発行", "自賠責")

            Case "SH01"
                g_MenuBtnTotal = 6
                g_MenuBitMapNo = Array6(6100, 6700, 6300, 6301, 6404, 6203)
                g_MenuBtnEnabled = Array6(True, True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "UK01", "TR01", "JB01", "ZK01", "NM01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "入金処理", "登録書類" & vbCrLf & "発行", "自賠責", "仕入管理", "納車待ち" & vbCrLf & "管理")

            Case "SY01"
                g_MenuBtnTotal = 6
                g_MenuBitMapNo = Array6(6100, 6202, 6700, 6300, 6301, 6203)
                g_MenuBtnEnabled = Array6(True, True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "BY01", "UK01", "TR01", "JB01", "NM01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ", "入金処理", "登録書類" & vbCrLf & "発行", "自賠責", "納車待ち" & vbCrLf & "管理")

            Case "BY01"
                g_MenuBtnTotal = 2
                g_MenuBitMapNo = Array6(6100, 6700)
                g_MenuBtnEnabled = Array6(True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "UK01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "入金処理")

            Case "UK01"
                g_MenuBtnTotal = 4
                g_MenuBitMapNo = Array6(6100, 6200, 6201, 6202)
                g_MenuBtnEnabled = Array6(True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01", "BY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ")

            Case "UK12"
                g_MenuBtnTotal = 4
                g_MenuBitMapNo = Array6(6100, 6200, 6201, 6202)
                g_MenuBtnEnabled = Array6(True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01", "BY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ")

            Case "UK14"
                g_MenuBtnTotal = 4
                g_MenuBitMapNo = Array6(6100, 6200, 6201, 6202)
                g_MenuBtnEnabled = Array6(True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01", "BY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ")

            Case "UK11"
                g_MenuBtnTotal = 4
                g_MenuBitMapNo = Array6(6100, 6200, 6201, 6202)
                g_MenuBtnEnabled = Array6(True, True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01", "BY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談", "部品用品" & vbCrLf & "ｸｲｯｸｻｰﾋﾞｽ")

            Case "TR01"
                g_MenuBtnTotal = 3
                g_MenuBitMapNo = Array6(6100, 6200, 6201)
                g_MenuBtnEnabled = Array6(True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談")

            Case "JB01"
                g_MenuBtnTotal = 3
                g_MenuBitMapNo = Array6(6100, 6200, 6201)
                g_MenuBtnEnabled = Array6(True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "SY01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "修理商談")

            Case "ZK01"
                g_MenuBtnTotal = 2
                g_MenuBitMapNo = Array6(6100, 6200)
                g_MenuBtnEnabled = Array6(True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談")

            Case "ZK02"
                '********<< 2004/12/24 SAGARA EDIT-START Ver4.0対応（調整項目15：画面遷移） >>********
                '            g_MenuBtnTotal = 2
                '            g_MenuBitMapNo = Array(6100, 6200)
                '            g_MenuBtnEnabled = Array(True, True)
                '            g_AplIDofMenuBtn = Array("KJ01", "SH01")
                g_MenuBtnTotal = 3
                g_MenuBitMapNo = Array6(6100, 6200, 6404)
                g_MenuBtnEnabled = Array6(True, True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01", "ZK01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談", "仕入管理")
                '********<< 2004/12/24 SAGARA EDIT-END   Ver4.0対応（調整項目15：画面遷移） >>********
            Case "ZK04"
                g_MenuBtnTotal = 2
                g_MenuBitMapNo = Array6(6100, 6200)
                g_MenuBtnEnabled = Array6(True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談")

            Case "ZK03"
                g_MenuBtnTotal = 2
                g_MenuBitMapNo = Array6(6100, 6200)
                g_MenuBtnEnabled = Array6(True, True)
                g_AplIDofMenuBtn = Array6("KJ01", "SH01")
                'modified yukuta
                g_MenuBtnCaption = Array6("お客様情報", "製品商談")

                '/////修正 2005/01/07 高橋 Ver4.00 対応_S /////
            Case "ZK31"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6403, 6404, 6405, 6406, 6407)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("ZK02", "ZK01", "ZK04", "ZK03", "ZK06")
                '/////修正 2005/01/07 高橋 Ver4.00 対応_E /////
                'modified yukuta
                g_MenuBtnCaption = Array6("在庫検索", "仕入管理", "仕入車両一覧照会", "加修一覧照会", "入出庫一覧照会")

            Case "KK02"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6601, 6602, 6603, 6604, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK06", "KK01", "KK03", "KK04", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("担当者別" & vbCrLf & "売上実績", "粗利管理", "販管費/" & vbCrLf & "原価管理", "月次営業" & vbCrLf & "成績管理", "月次締上")

            Case "KK06"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6600, 6602, 6603, 6604, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK01", "KK03", "KK04", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "粗利管理", "販管費/" & vbCrLf & "原価管理", "月次営業" & vbCrLf & "成績管理", "月次締上")

            Case "KK01"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6600, 6601, 6603, 6604, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK06", "KK03", "KK04", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "担当者別" & vbCrLf & "売上実績", "販管費/" & vbCrLf & "原価管理", "月次営業" & vbCrLf & "成績管理", "月次締上")

            Case "KK03"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6600, 6601, 6602, 6604, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK06", "KK01", "KK04", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "担当者別" & vbCrLf & "売上実績", "粗利管理", "月次営業" & vbCrLf & "成績管理", "月次締上")

            Case "KK04"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6600, 6601, 6602, 6603, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK06", "KK01", "KK03", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "担当者別" & vbCrLf & "売上実績", "粗利管理", "販管費/" & vbCrLf & "原価管理", "月次締上")

            Case "KK05"
                g_MenuBtnTotal = 5
                g_MenuBitMapNo = Array6(6600, 6601, 6602, 6603, 6604)
                g_MenuBtnEnabled = Array6(True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK06", "KK01", "KK03", "KK04")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "担当者別" & vbCrLf & "売上実績", "粗利管理", "販管費/" & vbCrLf & "原価管理", "月次営業" & vbCrLf & "成績管理")

            Case "KK21"
                g_MenuBtnTotal = 6
                g_MenuBitMapNo = Array6(6600, 6601, 6602, 6603, 6604, 6605)
                g_MenuBtnEnabled = Array6(True, True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KK02", "KK06", "KK01", "KK03", "KK04", "KK05")
                'modified yukuta
                g_MenuBtnCaption = Array6("売上入金" & vbCrLf & "日計", "担当者別" & vbCrLf & "売上実績", "粗利管理", "販管費/" & vbCrLf & "原価管理", "月次営業" & vbCrLf & "成績管理", "月次締上")

                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_S /////
                '******< 2009/02/02 持田-START (VER5.0 1.APE連携対応) >******
            Case "KN01", "KN03", "KN04", "TM02", "TM03", "TM05", "TM08", "TM17", "TM18", "TM19", "TM20", "TM31", "TM04", "TM06", "TM11", "TM12", "TM23", "TM24", "TM29", "TM22", "TM07", "TM10", "TM28", "TM13", "TM15", "TM14", "TM33", "TM09", "TM16", "TM25", "TM26", "TM27", "TM21", "TM32", "KN05", "KN02"
                '2011/04/26 une Modified start
                g_MenuBtnTotal = 32
                g_MenuBitMapNo = Array6(6501, 6502, 6503, 6504, 6505, 6506, 6507, 6508, 6509, 6510, 6533, 6511, 6512, 6513, 6514, 6515, 6516, 6517, 6518, 6519, 6520, 6521, 6522, 6523, 6524, 6525, 6526, 6527, 6530, 6534, 6531, 6532)
                g_MenuBtnEnabled = Array6(True, True, True, True, True, True, True, True, True, True, True, True, True, False, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True)
                g_AplIDofMenuBtn = Array6("KN03", "KN04", "TM02", "TM03", "TM05", "TM08", "TM17", "TM18", "TM19", "TM20", "TM31", "TM04", "TM06", "TM11", "TM12", "TM23", "TM24", "TM29", "TM22", "TM07", "TM10", "TM28", "TM13", "TM15", "TM14", "TM09", "TM16", "TM25", "TM21", "TM32", "KN05", "KN02")
                'modified yukuta
                g_MenuBtnCaption = Array6("ﾊﾞｯｸｱｯﾌﾟ", "リストア", "店舗情報" & vbCrLf & "登録", "担当者名" & vbCrLf & "登録", "接触事由" & vbCrLf & "登録", "会員種類" & vbCrLf & "区分登録", _
                                          "職業登録", "免許種別" & vbCrLf & "登録", "趣味登録", "お客様" & vbCrLf & "その他項目", "住所変更", "新商品情報" & vbCrLf & "取込", _
                                          "メーカー" & vbCrLf & "登録", "在庫置場" & vbCrLf & "登録", "仕入先名" & vbCrLf & "登録", "登録地区" & vbCrLf & "登録", "商品区分" & vbCrLf & "登録", "商品情報" & vbCrLf & "登録", _
                                          "自店ｶﾃｺﾞﾘ" & vbCrLf & "登録", "保険会社" & vbCrLf & "登録", "修理区分" & vbCrLf & "登録", "修理内容" & vbCrLf & "登録", "クレジット" & vbCrLf & "利率登録", "修理明細" & vbCrLf & "作業区分", _
                                          "期限切れ" & vbCrLf & "データ削除", "使用" & vbCrLf & "本拠地", "自賠責" & vbCrLf & "保険料", "自動車種別" & vbCrLf & "登録", "登録種類" & vbCrLf & "出力項目", "e-JIBAI" & vbCrLf & "接続設定", _
                                          "環境設定", "業務使用" & vbCrLf & "制限設定")
                '2011/04/26 une Modified END
                '******< 2009/02/02 持田-E N D (VER5.0 1.APE連携対応) >******
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC21対応_E /////
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
            Case Else '予期しない画面ＩＤの場合
                Err.Clear() 'エラーを初期化する
                Exit Function '処理結果異常として処理を終了
        End Select

        'modified yukuta start
        ''----- 左矢印ボタンの画像を設定
        'btnMenuArray(0).Picture = com_getPicture(6001)
        'btnMenuArray(0).PictureDn = com_getPicture(7001)
        'btnMenuArray(0).PictureDisabled = com_getPicture(8001)

        ''----- 右矢印ボタンの画像を設定
        'btnMenuArray(1).Picture = com_getPicture(6000)
        'btnMenuArray(1).PictureDn = com_getPicture(7000)
        'btnMenuArray(1).PictureDisabled = com_getPicture(8000)
        'modified yukuta end

        '----- メニューボタン再表示処理をCALL
        Call showMenuBtn(btnMenuArray, AplID)

        com_initMenuBtn = GRETVAL_OK '返り値を正常に設定
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   各業務のメニューボタン押下時にボタンのスクロール、または押下ボタンの業務ＩＤを返却する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   btnMenyArray    , I , 初期化するメニューボタン配列
    '   myAplID         , I , 呼出元業務ＩＤ
    '   BtnIndex        , I , 押下ボタン番号
    '   btnAplID        , O , 押下ボタンの業務ＩＤ
    '   戻り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_MenuBtnClick(ByVal btnMenuArray As Object, ByVal myAplID As String, ByVal BtnIndex As Short, ByRef btnAplID As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        com_MenuBtnClick = GRETVAL_NG '返り値を異常に設定

        Select Case BtnIndex '押下されたボタンの種類によって条件分岐
            Case 0 '左矢印ボタンが押下された場合
                If g_MenuBtnIndex > 6 Then '現在の表示見出し番号が6より大きい場合
                    g_MenuBtnIndex -= 6 '表示見出し番号から6を減算
                End If
                Call showMenuBtn(btnMenuArray, myAplID) 'メニューボタン再表示処理をCALLする

            Case 1 '右矢印ボタンが押下された場合
                If g_MenuBtnTotal >= g_MenuBtnIndex + 6 Then '現在の表示見出し番号が+6が最大見出し番号以上の場合(右にまだ表示ボタンが有る場合)
                    g_MenuBtnIndex += 6 '表示見出し番号に6を加算
                End If
                Call showMenuBtn(btnMenuArray, myAplID) 'メニューボタン再表示処理をCALL

            Case 2, 3, 4, 5, 6, 7 '各メニューボタン押下の場合
                'MODIFIED esaki
                btnAplID = g_AplIDofMenuBtn(g_MenuBtnIndex + BtnIndex - 3) '返却パラメータに、業務ID配列より該当ボタンの業務IDを取得し設定

            Case Else '押下ボタンが予期しない番号の場合(画面にボタンが7個あるとか)
                Err.Clear() 'エラーを初期化する
                Exit Function '処理結果異常として処理を終了する
        End Select

        If Err.Number <> 0 Then '実行時エラー発生時
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        com_MenuBtnClick = GRETVAL_OK '返り値を正常に設定
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   指定された番号の画像オブジェクトを返却する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   PicIndex        , I ,画像番号
    '   戻り値          , O , Pictureオブジェクト
    '履歴
    '   2001/8/30   新規作成
    '--------------------------------------
    Public Function com_getPicture(ByVal PicIndex As Short) As Object

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        com_getPicture = objgetRes.com_getResPicture(PicIndex)

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   システム日付より一時パスワードを作成する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値          , O , 一時パスワード
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_getOTP() As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Y As String = "" 'システム日付の年
        Dim M As String = "" 'システム日付の月
        Dim D As String = "" 'システム日付の日
        Dim YMD As String = Format6(Today, "YYYYMMDD") 'システム日付の年月日

        '----- 年月日を取得する
        '年月日を取得する
        Y = Mid(YMD, 1, 4) 'システム日付の年を取得
        M = Mid(YMD, 5, 2) 'システム日付の月を取得
        D = Mid(YMD, 7, 2) 'システム日付の日を取得

        '----- 一時パスワードを計算
        com_getOTP = VB.Right(Format6((CDbl(YMD) * CDbl(Y) * CDbl(M) * (CDbl(CShort(D) Mod 10) + 1) * 319), "############0"), 8)

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   ＭＤＢファイルを最適化する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   DBType          , I , ＭＤＢタイプ（０：システムMDB、１：作業用MDB)
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:ファイル使用中、3:その他異常）
    '履歴
    '   2001/08/28  太田    新規作成
    '--------------------------------------
    Public Function com_optMDB(ByVal DBType As Short) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim lCnt As Integer 'カウンタ
        Dim sToFile As String = "" '最適化後のファイル
        Dim sLdbFile As String = "" 'データベースが使用中かのチェック用
        Dim MDBName As String = "" 'DBファイルパス
        Dim myPasswd As String = "" 'DBパスワード
        Dim Ret As Short = getDBName(DBType, MDBName, myPasswd)

        com_optMDB = 3 '返り値を｢その他異常｣で初期化

        '----- データベースファイル名、パスワードを取得
        'データベース名を取得する
        If Ret <> 0 Then '実行時エラー発生時
            com_optMDB = 3 '処理結果をDBType異常に設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        '----- MDBファイル存在確認
        If Len6(Dir6(MDBName)) = 0 Then 'MDBファイルが存在しない場合
            com_optMDB = 1 '処理結果をファイルなしに設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        '----- LDBファイル存在確認
        sLdbFile = MDBName 'ldbファイルを取得(ファイルが使用中かを確認するため)
        Mid(sLdbFile, Len6(sLdbFile) - 2, 1) = "l"
        If Len6(Dir6(sLdbFile)) > 0 Then 'ldbファイルがあるとき
            com_optMDB = 2 '処理結果をファイル使用中に設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        '----- 最適化後のファイル名を設定
        Do
            lCnt += 1 '仮のファイル名を設定
            sToFile = MDBName & CStr(lCnt)
        Loop Until Len6(Dir6(sToFile)) = 0 '仮のファイルが存在する場合は繰り返し

        '----- MDB最適化実行
        dao_DBEngine_DefInstance.CompactDatabase(MDBName, sToFile, , , ";pwd=" & myPasswd)

        If Err.Number = 3356 Then
            com_optMDB = 2 '処理結果をファイル使用中に設定
            Kill(sToFile) '作業用ファイルを削除
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        ElseIf Err.Number <> 0 Then '実行時エラー発生時
            com_optMDB = 3 '処理結果をその他異常に設定
            Kill(sToFile) '作業用ファイルを削除
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        Kill(MDBName) '元ファイルを削除
        VB.Rename(sToFile, MDBName) '最適化後のファイルに置き換え

        If Err.Number <> 0 Then '実行時エラー発生時
            com_optMDB = 3 '処理結果をその他異常に設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        com_optMDB = 0
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   ファイルを圧縮する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   srcFname        , I , 圧縮元ファイル名
    '   destFname       , I , 圧縮後ファイル名（LZHフィル）
    '   Div_Type        , I , 圧縮有無(0:無制限 1:1.4M 2:720K)
    '   hWnd            , I , 入力を抑止するウインドウのウインドハンドラ
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:その他異常）
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_compArch(ByVal srcFname As String, ByVal destFname As String, ByVal Div_Type As Short, ByVal hWnd As Integer) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim lRet As Integer '戻り値
        Dim sCommand As String = "" '圧縮コマンド
        Dim Pid As Integer 'プロセスID
        Dim PHandle As Integer 'プロセスハンドル
        Dim ExitCode As Integer '終了コード
        Dim ReturnCodeL As Integer
        Dim i As Integer
        Dim File_Handle As Integer
        Dim File_Name As String = ""
        Dim Dest_Name As String = ""
        Dim Dest_Dir As String = ""
        Dim Source_Dir As String = ""
        Dim Div_Size As String = ""
        Dim ApPath As String = ""

        com_compArch = 2

        Select Case Div_Type
            Case 0
                Div_Size = "cdrom"
            Case 1
                Div_Size = "1457664"
            Case 2
                Div_Size = "730112"
            Case Else
                Err.Clear() 'エラーを初期化する
                Exit Function
        End Select

        If Div_Type = 1 Or Div_Type = 2 Then
            i = InStr(1, destFname, "*", CompareMethod.Binary)
            If i = 0 Then
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
        End If

        If Len6(App6.Path) = 3 Then
            ApPath = App6.Path
        Else
            ApPath = App6.Path & "\"
        End If

        lRet = InStrRev(srcFname, "\")
        If lRet > 1 Then
            Source_Dir = Mid(srcFname, 1, lRet) 'パラメータキーワードを取得
        Else
            Source_Dir = srcFname
        End If

        lRet = InStrRev(destFname, "\")
        If lRet > 1 Then
            Dest_Name = Mid(destFname, lRet + 1) 'パラメータキーワードを取得
            Dest_Dir = Mid(destFname, 1, lRet - 1)
        Else
            Dest_Name = destFname
            Dest_Dir = Mid(destFname, 1, lRet - 1)
        End If

        File_Handle = FreeFile6()
        FileOpen6(File_Handle, ApPath & "cab.ddf", OpenMode.Output, OpenAccess.Default, OpenShare.Default, -1)
        If Err.Number <> 0 Then '実行時エラー発生時
            com_compArch = 2
        End If

        File_Name = Dir6(srcFname)

        '制御ファイルを出力する
        FilePrintLine6(File_Handle, ".OPTION EXPLICIT")
        FilePrintLine6(File_Handle, ".Set Cabinet=on ")
        FilePrintLine6(File_Handle, ".Set Compress=on ")
        FilePrintLine6(File_Handle, ".Set MaxDiskSize=" & Div_Size, SPC(0), "")
        FilePrintLine6(File_Handle, ".Set ReservePerCabinetSize=6144 ")
        FilePrintLine6(File_Handle, ".Set DiskDirectoryTemplate=" & Dest_Dir)
        FilePrintLine6(File_Handle, ".Set CabinetNameTemplate =" & Dest_Name)
        If Err.Number <> 0 Then '実行時エラー発生時
            com_compArch = 2
            FileClose6(File_Handle)
            Kill(ApPath & "cab.ddf")
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        Do While Len6(File_Name) <> 0
            FilePrintLine6(File_Handle, """" & Source_Dir & File_Name & """")
            If Err.Number <> 0 Then '実行時エラー発生時
                com_compArch = 2
                FileClose6(File_Handle)
                Kill(ApPath & "cab.ddf")
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
            File_Name = Dir6()
        Loop
        FileClose6(File_Handle)
        If Err.Number <> 0 Then '実行時エラー発生時
            com_compArch = 2
            Kill(ApPath & "cab.ddf")
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        DoEvents6()
        System.Threading.Thread.Sleep((1000))

        sCommand = Compress_EXE & " /F """ & ApPath & "cab.ddf""" '圧縮コマンド文字列作成（オプション a:圧縮 -n:状況ダイアログ表示なし）
        Pid = Shell(sCommand, 0) 'ファイルの圧縮を行う

        PHandle = OpenProcess(AP_Halt, CShort(False), Pid)
        Do
            Call System.Threading.Thread.Sleep(Wait_1000ms)
            ReturnCodeL = GetExitCodeProcess(PHandle, ExitCode)
            If ExitCode <> Ap_Running Then
                Exit Do
            End If
        Loop
        If Err.Number <> 0 Then '実行時エラー発生時
            com_compArch = 2
        Else
            Kill(ApPath & "cab.ddf")
            com_compArch = 0
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   ファイルを解凍する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   srcFname        ,I/O, 圧縮元ファイル名
    '   destFolder      , I , 解凍先フォルダ名
    '   hWnd            , I , 入力を抑止するウインドウのウインドハンドラ
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:その他異常）
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_uncompArch(ByRef srcFname As String, ByVal destFolder As String, ByVal hWnd As Integer) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim lRet As Integer '戻り値
        Dim sCommand As String = "" '圧縮コマンド
        Dim sMsg As String = "" '結果メッセージ
        Dim Dest_Dir As String = ""
        Dim Pid As Integer
        Dim PHandle As Integer 'プロセスハンドル
        Dim ExitCode As Integer '終了コード
        Dim ReturnCodeL As Integer

        com_uncompArch = 2 '処理結果その他異常とする

        If Len6(Dir6(srcFname)) = 0 Then '解凍元ファイルが存在しない場合
            com_uncompArch = 1 '処理結果をファイルなしに設定
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        srcFname = Replace(srcFname, "*", "1", 1, 1, CompareMethod.Binary)
        ' MODIFIED sugisawa removed.[*.*]
        'sCommand = DeCompress_EXE & Space(1) & "/A /Y /L" & Space(1) & """" & destFolder & """" & Space(1) & """" & srcFname & """ *.*"
        '2011/04/11 CHG Start
        'sCommand = DeCompress_EXE & Space(1) & "/A /Y /L" & Space(1) & """" & destFolder & """" & Space(1) & """" & srcFname & ""
        sCommand = DeCompress_EXE & Space(1) & "/A /Y /E /L" & Space(1) & """" & destFolder & """" & Space(1) & """" & srcFname & ""
        '2011/04/11 CHG End
        Pid = Shell(sCommand, 0) 'ファイルの解凍を行う

        PHandle = OpenProcess(AP_Halt, CShort(False), Pid)
        Do
            Call System.Threading.Thread.Sleep(Wait_1000ms)
            ReturnCodeL = GetExitCodeProcess(PHandle, ExitCode)
            If ExitCode <> Ap_Running Then
                Exit Do
            End If
        Loop

        If Err.Number <> 0 Then '実行時エラー発生時
            com_uncompArch = 2 '処理結果をその他異常に設定
            Err.Clear() 'エラーを初期化する
            Exit Function '処理を終了
        End If

        com_uncompArch = 0 '処理結果正常とする
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   設定ファイル（HITOS.ini）を開き、パラメータ値を取得する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   ParamName       , I , 取得するパラメータ名
    '   ParamValue      , O , 取得するパラメータ値
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:パラメータなし、3:その他異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_getEnvParam(ByVal ParamName As String, ByRef ParamValue As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim FileName As String = "" '設定ファイル用ファイル名
        Dim lv_intFN As Short '設定ファイル用ファイル番号
        Dim buff As String = "" 'ファイル値読込用バッファ
        Dim Title As String = "" 'パラメータキーワード読込用
        Dim Value As String = "" 'パラメータ値読込用
        Dim existParamater As Boolean = False 'パラメータ存在フラグ
        Dim Get_Value As String = Get_Key_Value(ParamName)

        com_getEnvParam = 1 '帰り値を初期化

        'パラメータ存在フラグを初期化

        If Len6(Get_Value) = 0 Then
            com_getEnvParam = 2
        Else
            ParamValue = Get_Value
            com_getEnvParam = 0
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   SSScroll内のオブジェクトをScroll領域ないに見えるように再表示します
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   anyControl      , I , 再表示するコントロール
    '   mySSScroll      , I , SSScrollオブジェクト
    '   返り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_showInScrollArea(ByVal anyControl As Object, ByVal mySSScroll As Object) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim iWidth As Short
        Dim iHeight As Short

        '------------------------------------------
        '垂直スクロールの処理
        '------------------------------------------
        If anyControl.Top < 0 Then
            '-------------------------------------------------------------------------------
            'スクロールコントロール上に貼り付けてある子コントロールが十分
            '見えるようにVPositionプロパティを設定します。
            '-------------------------------------------------------------------------------
            mySSScroll.VPosition += anyControl.Top
        Else
            If anyControl.Top + anyControl.Height + SCROLLBAR_SIZE > mySSScroll.Height Then
                'コントロールの高さがスクロールコントロールより長い場合の処理を行います。
                'コントロールの一番上が見えるように位置を設定します。
                If anyControl.Height > mySSScroll.Height Then
                    iHeight = mySSScroll.Height - SCROLLBAR_SIZE
                Else
                    iHeight = anyControl.Height
                End If

                mySSScroll.VPosition = mySSScroll.VPosition + SCROLLBAR_SIZE + anyControl.Top + iHeight - mySSScroll.Height
            End If
        End If

        '------------------------------------------
        '水平スクロールの処理
        '------------------------------------------
        If anyControl.Left < 0 Then
            '-------------------------------------------------------------------------------
            'スクロールコントロール上に貼り付けてある子コントロールが十分
            '見えるようにHPositionプロパティを設定します。
            '-------------------------------------------------------------------------------
            mySSScroll.HPosition += anyControl.Left
        Else
            If anyControl.Left + anyControl.Width + SCROLLBAR_SIZE > mySSScroll.Width Then
                'コントロールの幅がスクロールコントロールより広いケースの処理を行います。
                'コントロールの左側が見えるように位置を設定します。
                If anyControl.Width > mySSScroll.Width Then
                    iWidth = mySSScroll.Width - SCROLLBAR_SIZE
                Else
                    iWidth = anyControl.Width
                End If

                mySSScroll.HPosition = mySSScroll.HPosition + SCROLLBAR_SIZE + anyControl.Left + iWidth - mySSScroll.Width
            End If
        End If

        'エラー判定
        If Err.Number <> 0 Then
            com_showInScrollArea = 1
        Else
            com_showInScrollArea = 0
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   各業務のSSCommandオブジェクトを初期化する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   mySSCommand     , I , SSCommandオブジェクト
    '   PictureNo       , I , 設定する画像のリソース番号
    '   txtTips         , I , 設定するボタンのティップス
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Sub com_initSSCommand(ByVal mySSCommand As Object, ByVal PictureNo As Short, ByVal txtTips As String)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        If mySSCommand Is Nothing Then
            Exit Sub
        End If

        ' MODIFIED sugisawa start
        If TypeOf mySSCommand Is VB6SSCommand Then
            ' use for Higher Wrapper SSCommand Retain
            'ボタンを初期化
            With mySSCommand
                .BackStyle = 1
                .ButtonStyle = 4
                .Caption = ""
                .ToolTipText = txtTips
                .FlatStyle = System.Windows.Forms.FlatStyle.Flat
                .FlatAppearance.BorderSize = 0
                .BackColor = System.Drawing.Color.Transparent
                .Style = CodeArchitects.VB6Library.VBRUN.ButtonConstants.vbButtonGraphical
                .UseVisualStyleBackColor = True
                .FlatAppearance.MouseOverBackColor = System.Drawing.Color.White
                .FlatAppearance.MouseDownBackColor = System.Drawing.Color.White

                If PictureNo <> 0 Then '画像番号が0でない場合
                    Select Case Mid(Format6(PictureNo, "0000"), 1, 1)
                        Case "0", "3", "6" '画像場番号が普通ボタンの番号
                            .Picture = com_getPicture(PictureNo)
                            .DownPicture = com_getPicture(PictureNo + 1000)
                            .DisabledPicture = com_getPicture(PictureNo + 2000)
                        Case "9" '画像番号がその他画像
                            .Picture = com_getPicture(PictureNo)
                            .DownPicture = com_getPicture(PictureNo)
                            .DisabledPicture = com_getPicture(PictureNo)
                    End Select
                End If
            End With
        Else
            ' use for Lower Wrapper SSCommand Retain
            With mySSCommand
                .Caption = ""

                If PictureNo <> 0 Then '画像番号が0でない場合
                    Select Case Mid(Format6(PictureNo, "0000"), 1, 1)
                        Case "0", "3", "6" '画像場番号が普通ボタンの番号
                            .Picture = com_getPicture(PictureNo)
                            .PictureDn = com_getPicture(PictureNo + 1000)
                            .PictureDisabled = com_getPicture(PictureNo + 2000)
                        Case "9" '画像番号がその他画像
                            .Picture = com_getPicture(PictureNo)
                            .PictureDn = com_getPicture(PictureNo)
                            .PictureDisabled = com_getPicture(PictureNo)
                    End Select
                End If
            End With
        End If
        Err.Clear() 'エラーを初期化する

    End Sub

    '--------------------------------------
    '概要
    '   SQLを実行し、取得したデータをComboboxオブジェクトに設定します
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   dbSysConnection , I , システムデータベースコネクションオブジェクト
    '   SQLString       , I , テーブルを取得するSQL文字列（取得項目数が２個(コード,名称)であること）
    '   myCombo         , I , 取得内容を格納するコンボボックスオブジェクト
    '   myArray         , O , コード値を格納するための配列（省略可能）
    '   SpaceFg         , I , False:空白を作成しない True:空白を作成する
    '   戻り値          , O ,  処理結果(0:正常、1:セッションオープン異常、2:取得項目数異常、3:その他異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Public Function com_setComboData(ByVal dbSysConnection As ADODB.Connection, ByVal SQLString As Object, ByVal myCombo As Object, Optional ByRef myArray As Object = MissingValue6, Optional ByVal SpaceFg As Object = MissingValue6) As Short
        FixOptionalParameter6(myArray, SpaceFg)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Cnt As Integer '汎用カウンタ
        Dim Ret As Short '関数戻り値格納用

        If IsArray6(SQLString) = True Then 'SQL文字列が配列である場合
            ' MODIFIED tada
            For Cnt = LBound6(SQLString) + 1 To UBound6(SQLString) 'SQL文字列の配列を全て回す
                If IsMissing6(myArray) = True Then 'コード値が省略されている場合
                    If IsMissing6(SpaceFg) = True Then '空白フラグが省略されている場合
                        Ret = setComboData(dbSysConnection, SQLString(Cnt), myCombo(Cnt))
                    Else '空白フラグが省略されていない場合
                        Ret = setComboData(dbSysConnection, SQLString(Cnt), myCombo(Cnt), , SpaceFg(Cnt))
                    End If
                Else 'コード値が省略されていない場合
                    If IsMissing6(SpaceFg) = True Then '空白フラグが省略されている場合
                        Ret = setComboData(dbSysConnection, SQLString(Cnt), myCombo(Cnt), myArray(Cnt))
                    Else '空白フラグが省略されていない場合
                        Ret = setComboData(dbSysConnection, SQLString(Cnt), myCombo(Cnt), myArray(Cnt), SpaceFg(Cnt))
                    End If
                End If

                If Ret <> 0 Then '実行時エラー発生時
                    com_setComboData = Ret
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If
            Next

        Else 'SQL文字列が配列ではない場合
            If IsMissing6(myArray) = True Then 'コード値が省略されている場合
                If IsMissing6(SpaceFg) = True Then '空白フラグが省略されている場合
                    Ret = setComboData(dbSysConnection, SQLString, myCombo)
                Else '空白フラグが省略されていない場合
                    Ret = setComboData(dbSysConnection, SQLString, myCombo, , SpaceFg)
                End If
            Else 'コード値が省略されていない場合
                If IsMissing6(SpaceFg) = True Then '空白フラグが省略されている場合
                    Ret = setComboData(dbSysConnection, SQLString, myCombo, myArray)
                Else '空白フラグが省略されていない場合
                    Ret = setComboData(dbSysConnection, SQLString, myCombo, myArray, SpaceFg)
                End If
            End If

            If Ret <> 0 Then '実行時エラー発生時
                com_setComboData = Ret
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
        End If

        com_setComboData = 0
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   ＳＱＬに埋め込むパラメータ中の、シングルクオート、ダブルクオートを２文字に置換する
    '   空文字列だった場合は、NULLを設定する
    '   オプションで指定された場合は＊を％に変換する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   strVariable     , I , 置換するＳＱＬ文字列
    '   convAsta        , I , *→%変換     False:行わない True:行う (デフォルト True:行う)
    '   strQuot         , I , ｢'｣又は｢"｣                            (デフォルト ｢'｣)
    '   trimSpc         , I , スペース削除 False:行わない True:行う (デフォルト True:行う)
    '   戻り値          , O , 置換したＳＱＬ文字列
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function com_convSQL(ByVal strVariable As String, Optional ByVal convAsta As Boolean = True, Optional ByVal strQuot As String = "'", Optional ByVal trimSpc As Boolean = True) As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        '----- Trim処理
        If trimSpc = True Then 'Trimオプションが真の時
            strVariable = Trim(strVariable) '入力文字列をトリムする
        End If

        '----- Null変換
        If Len6(strVariable) = 0 Then '文字列が0文字の時はNULLに変換
            com_convSQL = "NULL"
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        '----- 区切り文字2重化
        strVariable = Replace(strVariable, strQuot, strQuot & strQuot, , , CompareMethod.Binary)

        '----- *→%変換
        If convAsta = True Then '*→%変換を行う場合
            strVariable = Replace(strVariable, "*", "%", , , CompareMethod.Binary)
        End If

        '----- 区切り文字で包む
        com_convSQL = strQuot & strVariable & strQuot

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   システムデータベースから指定のテーブルを作業用データベースにコピーする
    '   コネクションを作成する前に呼んだほうがいいかも(ロックしそう)
    'ﾊﾟﾗﾒｰﾀ
    '   myConSys        , I , コピー元ＤＢConnection
    '   myConTmp        , I , コピー元ＤＢConnection
    '   TableNm         , I , テーブル名
    '   ConSenT         , I , 絞込条件
    '   戻り値          , O , 処理結果(0:正常、1:異常)
    '担当者
    '   太田知克
    '履歴
    '   2001/8/24   新規作成
    '--------------------------------------
    Public Function com_dbMakeWkTbl(ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal TableNm As String, Optional ByVal ConSen As String = "") As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim myRstSys As ADODB.RecordSet '複写元
        Dim myRstTmp As ADODB.RecordSet '複写先
        Dim Ret As Short = ClearTmpDB(dbTmpConnection, TableNm) '処理結果返り値
        Dim i As Short 'ループ変数
        Dim sTmp As String = ""
        Dim WK_RecordCount As Short '1:対象レコード有り 2:レコード無し

        '作業用データベースの該当テーブルを全件削除する
        If Ret <> 0 Then
            com_dbMakeWkTbl = GRETVAL_NG
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        '複写元のテーブルを検索
        If ConSen = "" Then
            sTmp = "SELECT * FROM " & TableNm
        Else
            sTmp = "SELECT * FROM " & TableNm & " WHERE " & ConSen
        End If
        Ret = com_makNewRecordset(dbSysConnection, sTmp, "", myRstSys)
        If Ret = 0 Then
            WK_RecordCount = 1
        ElseIf Ret = 1 Then
            WK_RecordCount = 2
        Else
            com_dbMakeWkTbl = GRETVAL_NG
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        '複写先のレコードセットを作成する
        Ret = com_makNewRecordset(dbTmpConnection, "SELECT * FROM " & TableNm, "", myRstTmp)
        If Ret <> 0 And Ret <> 1 Then
            myRstSys.Close()
            myRstSys = Nothing
            com_dbMakeWkTbl = GRETVAL_NG
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        'レコードを複写する。
        If WK_RecordCount = 1 Then '対象レコードがある場合のみ実施
            Do While Not myRstSys.EOF
                With myRstTmp
                    .AddNew()
                    For i = 0 To myRstSys.Fields.Count - 1
                        .Fields(myRstSys.Fields(i).Name).Value = myRstSys.Fields(i).Value
                    Next
                    .Update()
                    .MoveNext()
                    myRstSys.MoveNext()
                End With
                If Err.Number <> 0 Then
                    myRstSys.Close()
                    myRstSys = Nothing
                    myRstTmp.Close()
                    myRstTmp = Nothing
                    com_dbMakeWkTbl = GRETVAL_NG
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If
            Loop
        End If

        myRstSys.Close()
        myRstSys = Nothing

        myRstTmp.Close()
        myRstTmp = Nothing

        com_dbMakeWkTbl = GRETVAL_OK
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   作業用データベースからシステムデータベースへデータを更新する
    '   日付が変更されていれば処理結果エラーとする
    'ﾊﾟﾗﾒｰﾀ
    '   TableNm         , I , テーブル名
    '   UpdYMDClm       , I , 更新日時カラム名
    '   Keyclm1         , I , テーブルのキー項目（省略可）
    '   Keyclm2         , I , テーブルのキー項目（省略可）
    '   Keyclm3         , I , テーブルのキー項目（省略可）
    '   Keyclm4         , I , テーブルのキー項目（省略可）
    '   Keyclm5         , I , テーブルのキー項目（省略可）
    '   戻り値          , O , 処理結果(0:正常、1:レコードなし、2:日付が異なる、
    '                               3:Insert前に他端末よりレコード追加、4:その他異常)
    '担当者
    '   太田知克
    '履歴
    '   2001/8/24   新規作成
    '--------------------------------------
    Public Function com_dbUpdSys(ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal TableNm As String, ByVal Keyclm1 As String, Optional ByVal Keyclm2 As String = "", Optional ByVal Keyclm3 As String = "", Optional ByVal Keyclm4 As String = "", Optional ByVal Keyclm5 As String = "", Optional ByVal UpdYMDClm As String = "", Optional ByVal ERR_NUMBER As Integer = 0) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim myConSys As ADODB.Connection 'システムデータベース用コネクションオブジェクト
        Dim myConTmp As ADODB.Connection '作業用データベース用コネクションオブジェクト
        Dim myCmdSys As ADODB.Command 'システムデータベース用コマンドオブジェクト
        Dim myRstTmp As ADODB.RecordSet '作業用データベース用レコードセット
        Dim Ret As Short '処理結果格納用
        Dim i As Short 'ループ変数
        Dim SQLString As String = "" 'SQL文字列
        Dim wherePhrase As String = "" 'where句
        Dim bRecordExist As Boolean 'レコード存在フラグ

        Dim sTmp As String = "SELECT * FROM " & TableNm

        'システムデータベースにトランザクションを開く
        dbSysConnection.BeginTrans()

        '作業用テーブル取得用レコードセットオープン
        Ret = com_makNewRecordset(dbTmpConnection, sTmp, "", myRstTmp)

        '作業用テーブルのレコードがある間ループする
        Do While Not myRstTmp.EOF
            wherePhrase = makeWherePhrase(myRstTmp.Fields, Keyclm1, Keyclm2, Keyclm3, Keyclm4, Keyclm5) 'WHERE句を作成
            If Err.Number <> 0 Then '実行時エラー発生時
                myRstTmp.Close()
                myRstTmp = Nothing
                dbSysConnection.RollbackTrans()
                com_dbUpdSys = 4
                ERR_NUMBER = Err.Number
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If

            Select Case myRstTmp.Fields(OprFlgClm).Value '取得したレコードの更新フラグによって処理を分岐
                Case "U" '更新レコードの場合
                    If Not IsMissing6(UpdYMDClm) Then '更新日付チェックを行う
                        Ret = checkLastUpdate(dbSysConnection, myRstTmp.Fields(UpdYMDClm).Value, UpdYMDClm, TableNm, wherePhrase)
                        Select Case Ret '日付チェック結果異常の時
                            Case 1, 2
                                myRstTmp.Close()
                                myRstTmp = Nothing
                                dbSysConnection.RollbackTrans()
                                com_dbUpdSys = Ret
                                ERR_NUMBER = Err.Number
                                Err.Clear() 'エラーを初期化する
                                Exit Function
                            Case 3
                                myRstTmp.Close()
                                myRstTmp = Nothing
                                dbSysConnection.RollbackTrans()
                                com_dbUpdSys = 4
                                ERR_NUMBER = Err.Number
                                Err.Clear() 'エラーを初期化する
                                Exit Function
                        End Select
                    End If

                    SQLString = "UPDATE " & TableNm 'SQL文を作成
                    SQLString &= makeSetPhrase(myRstTmp.Fields, OprFlgClm, UpdYMDClm, Keyclm1, Keyclm2, Keyclm3, Keyclm4, Keyclm5)
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    dbSysConnection.Execute(SQLString & wherePhrase) 'SQL文を実行
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                Case "D" '削除レコードの場合
                    bRecordExist = isExistRecord(dbSysConnection, TableNm, wherePhrase) 'レコード存在チェックを行う
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    If Not bRecordExist Then '削除対象レコードがない場合
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 1 '対象レコードなしを返り値に設定
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    SQLString = "DELETE FROM " & TableNm & wherePhrase 'DELETE文を作成
                    dbSysConnection.Execute(SQLString & wherePhrase) 'SQL文を実行
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                Case "I"
                    bRecordExist = isExistRecord(dbSysConnection, TableNm, wherePhrase) 'レコード存在チェックを行う
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    If bRecordExist Then '追加対象レコードが存在するある場合
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 2 '多端末よりレコード追加を返り値に設定
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    SQLString = "INSERT INTO " & TableNm 'INSERT文を作成
                    SQLString &= makeInsertPhrase(myRstTmp.Fields, OprFlgClm, UpdYMDClm)
                    dbSysConnection.Execute(SQLString & wherePhrase) 'SQL文を実行
                    If Err.Number <> 0 Then '実行時エラー発生時
                        myRstTmp.Close()
                        myRstTmp = Nothing
                        dbSysConnection.RollbackTrans()
                        com_dbUpdSys = 4
                        ERR_NUMBER = Err.Number
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If
            End Select

            myRstTmp.MoveNext() 'レコードセットを１つ進める
            If Err.Number <> 0 Then '実行時エラー発生時
                myRstTmp.Close()
                myRstTmp = Nothing
                dbSysConnection.RollbackTrans()
                com_dbUpdSys = 4
                ERR_NUMBER = Err.Number
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
        Loop

        dbSysConnection.CommitTrans() 'トランザクションをコミットする

        com_dbUpdSys = 0 '処理結果正常
        ERR_NUMBER = Err.Number
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   電話番号の属性チェック
    '担当者
    '   太田知克
    'ﾊﾟﾗﾒｰﾀ
    '   Telno           , I , 電話番号
    '   戻り値          , O , 処理結果(0:チェック正常、1:未入力、2:チェックエラー、3:異常)
    '履歴
    '   2001/8/25   新規作成
    '--------------------------------------
    Public Function com_chkTelNo(ByVal TelNo As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short 'ループ用変数
        Dim c As String = "" 'チェック文字

        If Len6(TelNo) = 0 Then '未入力の場合
            com_chkTelNo = 1 '処理結果を未入力に設定し処理終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        For i = 1 To Len6(TelNo) '文字数文だけループ
            c = Mid(TelNo, i, 1) '1文字取り出し
            If InStr(1, "0123456789-", c, CompareMethod.Binary) = 0 Then '文字が数字またはハイフンでない場合
                com_chkTelNo = 2 '処理結果をチェックエラーとし処理終了
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
        Next

        If Err.Number <> 0 Then '実行時エラー発生時
            com_chkTelNo = 3 '処理結果その他異常で処理終了
        Else
            com_chkTelNo = 0 '処理結果を処理正常とし処理終了
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   フレームHEAD・ナンバーの属性チェック
    'ﾊﾟﾗﾒｰﾀ
    '   FrmHead         , I , フレームHEAD
    '   FrmNo           , I , フレームナンバー
    '   FrmHeadNo_upd   , O , 不正文字を除去したフレームHEADとフレームナンバーの結合文字列
    '   戻り値          , O , 処理結果(0:チェック正常、1:未入力、2:チェックエラー、3:異常)
    '履歴
    '   2012/9/19   新規作成
    '--------------------------------------
    Public Function com_chkFrmNo(ByVal FrmHead As String, ByVal FrmNo As String, ByRef FrmHead_upd As String, ByRef FrmNo_upd As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short 'ループ用変数
        Dim c As String = "" 'チェック文字

        '初期化
        com_chkFrmNo = 0
        FrmHead_upd = ""
        FrmNo_upd = ""

        '未入力チェック
        If Len6(FrmHead) = 0 Then '未入力の場合
            com_chkFrmNo = 1 '処理結果を未入力に設定し処理終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If
        If Len6(FrmNo) = 0 Then '未入力の場合
            com_chkFrmNo = 1 '処理結果を未入力に設定し処理終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        'フレームヘッダ
        '半角大文字アルファベット、または半角数字でなければエラー
        For i = 1 To Len6(FrmHead) '文字数文だけループ
            c = Mid(FrmHead, i, 1) '1文字取り出し
            If c Like "[A-Z0-9]" = True Then
                '戻り値となる文字列生成
                FrmHead_upd = FrmHead_upd & c
            Else
                '処理結果をチェックエラーとする
                com_chkFrmNo = 2
            End If
        Next

        'フレームナンバー
        '半角大文字アルファベット、または半角数字でなければエラー
        For i = 1 To Len6(FrmNo) '文字数文だけループ
            c = Mid(FrmNo, i, 1) '1文字取り出し
            If c Like "[A-Z0-9]" = True Then
                '戻り値となる文字列生成
                FrmNo_upd = FrmNo_upd & c
            Else
                '処理結果をチェックエラーとする
                com_chkFrmNo = 2
            End If
        Next

        If Err.Number <> 0 Then '実行時エラー発生時
            com_chkFrmNo = 3 '処理結果その他異常で処理終了
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   郵便番号より住所を返す
    '担当者
    '   吉川
    'ﾊﾟﾗﾒｰﾀ
    '   strZIP          , I , 郵便番号
    '   strADDRESS      , O , 住所
    '   戻り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/8/23   新規作成
    '--------------------------------------
    Public Function com_getAddr(ByVal strZIP As String, ByRef strADDRESS As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim jusyo As GrapeCity.Win.Editors.GcAddress.CustomerInfo

        jusyo = New GrapeCity.Win.Editors.GcAddress.CustomerInfo()

        '----- インスタンス
        m_SearchObj = New GrapeCity.Win.Editors.GcAddress
        If m_SearchObj.GetCustomerInfoFromZipNumber(strZIP, jusyo) = False Then
            m_SearchObj = Nothing
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        '----- 取得対象住所件数の確認

        'With m_SearchObj.Recordset
        '	If .RecordCount > 1 Then '1つの郵便番号に複数の住所が存在する場合、選択画面を表示する
        '		Call SubSearch(imPostalSearchX6Lib.imSearchModeConst.imZip, strZIP, strADDRESS)
        '	Else
        '		With m_SearchObj.Recordset
        '			strADDRESS = .Prefecture.Kanji & .City.Kanji & .Area.Kanji & .AreaExtension.Kanji
        '		End With
        '	End If
        'End With
        strADDRESS = jusyo.Address.Prefecture & jusyo.Address.City & IIf(jusyo.Address.Town = "以下に掲載がない場合", "", jusyo.Address.Town)

        m_SearchObj = Nothing

        '----- 実行時エラーチェック
        If Err.Number <> 0 Then '実行時エラー発生時
            com_getAddr = GRETVAL_NG '処理結果異常として処理を終了する
        Else 'エラー番号が0の場合
            com_getAddr = GRETVAL_OK '処理結果正常として処理を終了する
        End If

        Err.Clear() 'エラーを初期化する

    End Function
    'Public Function com_getAddr(ByVal strZIP As String, ByRef strADDRESS As String) As Short

    '	On Error Resume Next 'エラートラップ保留
    '	Err.Clear() 'エラーを初期化する

    '	'----- インスタンス
    '       m_SearchObj = New imPostalSearchX6Lib.imPostalSearchX

    '	If m_SearchObj.Search(strZIP, imPostalSearchX6Lib.imSearchModeConst.imZip) = False Then
    '		m_SearchObj = Nothing
    '		Err.Clear()	'エラーを初期化する
    '		Exit Function
    '	End If

    '	'----- 取得対象住所件数の確認
    '	With m_SearchObj.Recordset
    '		If .RecordCount > 1 Then '1つの郵便番号に複数の住所が存在する場合、選択画面を表示する
    '			Call SubSearch(imPostalSearchX6Lib.imSearchModeConst.imZip, strZIP, strADDRESS)
    '		Else
    '			With m_SearchObj.Recordset
    '				strADDRESS = .Prefecture.Kanji & .City.Kanji & .Area.Kanji & .AreaExtension.Kanji
    '			End With
    '		End If
    '	End With

    '	m_SearchObj = Nothing

    '	'----- 実行時エラーチェック
    '	If Err.Number <> 0 Then '実行時エラー発生時
    '		com_getAddr = GRETVAL_NG '処理結果異常として処理を終了する
    '	Else 'エラー番号が0の場合
    '		com_getAddr = GRETVAL_OK '処理結果正常として処理を終了する
    '	End If

    '	Err.Clear() 'エラーを初期化する

    'End Function

    '--------------------------------------
    '概要
    '   ドライブ属性取得
    '   ドライブの属性を取得する
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   Fpath           , I , ドライブ名付きパス名
    '   Sector_Num      , O , 空セクタ数
    '   Sector_Size     , 0 , セクタサイズ
    '   Free_Cluster    , O , 空クラスタ数
    '   Free_SPace      , O , 空容量
    '   戻り値          , O , 0:文字列長0    1:\\で始まるネットワークパス 2:FD等リムーバブルドライブ
    '                         3:固定ディスク 4:ネットワークドライブ       5:CD-ROM
    '                         6:RAMディスク  9:判断不可能
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function com_getDriveAttr(ByVal Fpath As String, Optional ByRef Sector_Num As Double = 0, Optional ByRef Sector_Size As Double = 0, Optional ByRef Free_Cluster As Double = 0, Optional ByRef Free_Space As Double = 0) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Sector As Integer
        Dim Bytes As Integer
        Dim FreeCluster As Integer
        Dim Clusters As Integer
        Dim Ret As Boolean

        Err.Clear() 'エラーを初期化する

        Sector_Num = 0
        Sector_Size = 0
        Free_Cluster = 0
        Free_Space = 0

        If Len6(Fpath) = 0 Then '文字列長が0のとき
            com_getDriveAttr = 0
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        If Len6(Fpath) >= 2 Then '文字列長が2以上
            If VB.Left(Fpath, 2) = "\\" Then '左2文字が"\\"のとき
                com_getDriveAttr = 1
                Err.Clear() 'エラーを初期化する
                Exit Function
            End If
        End If

        If VB.Left(Fpath, 1) = "\" Then '左1文字が"\"のとき
            com_getDriveAttr = 7
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        If InStr(1, Fpath, ":") = 0 Then 'ドライブ属性取得処理をＣＡＬＬ
            com_getDriveAttr = 7
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        com_getDriveAttr = GetDriveTypeA(Mid(Fpath, 1, 2))
        If Err.Number <> 0 Or com_getDriveAttr = 0 Or com_getDriveAttr = 1 Then
            com_getDriveAttr = 7
        End If

        Ret = GetDiskFreeSpace(Mid(Fpath, 1, 3), Sector, Bytes, FreeCluster, Clusters)
        If Ret = True Then
            Sector_Num = CDbl(Sector)
            Sector_Size = CDbl(Bytes)
            Free_Cluster = CDbl(FreeCluster)
            Free_Space = Sector_Num * Sector_Size * Free_Cluster
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   引数設定
    '   業務遷移を行うときの引き継ぎパラメータを設定／取得する
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   Job_Mode            , I , 実行モード
    '   Frm_ID              ,I/O, 遷移先画面ID
    '   dbTmpConnection     , I , コネクション
    '   Para_1              ,I/O, 第1起動引数
    '   Para_2              ,I/O, 第2起動引数
    '   Para_3              ,I/O, 第3起動引数
    '   Para_4              ,I/O, 第4起動引数
    '   Para_5              ,I/O, 第5起動引数
    '   Para_6              ,I/O, 第6起動引数
    '   Para_7              ,I/O, 第7起動引数
    '   Para_8              ,I/O, 第8起動引数
    '   Para_9              ,I/O, 第9起動引数
    '   Para_10             ,I/O, 第10起動引数
    '   dbSysConnection     , I , システムデータベース接続オブジェクト
    '   戻り値              , O , 0:正常 1:異常
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function com_SetARGV(ByRef Job_Mode As Short, ByRef Frm_ID As String, ByRef dbTmpConnection As ADODB.Connection, ByRef Reg_Flg As Short, Optional ByRef Para_1 As String = "", Optional ByRef Para_2 As String = "", Optional ByRef Para_3 As String = "", Optional ByRef Para_4 As String = "", Optional ByRef Para_5 As String = "", Optional ByRef Para_6 As String = "", Optional ByRef Para_7 As String = "", Optional ByRef Para_8 As String = "", Optional ByRef Para_9 As String = "", Optional ByRef Para_10 As String = "", Optional ByVal dbSysConnection As ADODB.Connection = Nothing) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Ret As Short
        Dim delSQL As String = ""
        Dim updSQL As String = ""
        Dim SQLString As String = ""
        Dim myRst As ADODB.RecordSet

        Select Case Job_Mode
            Case 0 '設定モードの時
                If Frm_ID = "" Then '遷移先がなし（初期時）の時
                    Ret = com_dbMakeWkTbl(dbSysConnection, dbTmpConnection, "MTB_PROCESS") 'システムデータベースからログイン認証テーブルをコピーし、認証未の状態にする
                    If Ret <> GRETVAL_OK Then '実行時エラー発生時
                        com_SetARGV = GRETVAL_NG
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If

                    updSQL = "UPDATE mtb_process SET auth_flg = 0" '認証フラグを初期化する
                    dbTmpConnection.Execute(updSQL) 'SQL実行
                    If Err.Number <> 0 Then '実行時エラー発生時
                        com_SetARGV = GRETVAL_NG
                        Err.Clear() 'エラーを初期化する
                        Exit Function
                    End If
                End If

                updSQL = "UPDATE mtb_aplparam SET " & "FrmID = " & com_convSQL(Frm_ID) & " , " & "Reg_Flg = " & com_convSQL(Reg_Flg) & " , " & "para1 = " & com_convSQL(Para_1) & " , " & "para2 = " & com_convSQL(Para_2) & " , " & "para3 = " & com_convSQL(Para_3) & " , " & "para4 = " & com_convSQL(Para_4) & " , " & "para5 = " & com_convSQL(Para_5) & " , " & "para6 = " & com_convSQL(Para_6) & " , " & "para7 = " & com_convSQL(Para_7) & " , " & "para8 = " & com_convSQL(Para_8) & " , " & "para9 = " & com_convSQL(Para_9) & " , " & "para10 = " & com_convSQL(Para_10) 'パラメータ設定SQL文を作成
                dbTmpConnection.Execute(updSQL) 'SQL実行
                If Err.Number <> 0 Then '実行時エラー発生時
                    com_SetARGV = GRETVAL_NG
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If

            Case 1 '取得モードの時
                SQLString = "SELECT FrmID, Reg_Flg, para1, para2, para3, para4, para5, para6, " & "para7, para8, para9, para10 FROM mtb_aplparam" 'パラメータ取得SQL文を作成
                Ret = com_makNewRecordset(dbTmpConnection, SQLString, "", myRst) 'レコードセットを作成
                If Ret <> 0 Or Err.Number <> 0 Then
                    myRst.Close()
                    myRst = Nothing
                    com_SetARGV = GRETVAL_NG
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If

                Frm_ID = IIf(CShort(IsNull6(myRst.Fields("FrmID").Value)), "", myRst.Fields("FrmID").Value) 'レコードセットよりデータを取得
                Reg_Flg = IIf(CShort(IsNull6(myRst.Fields("Reg_Flg").Value)), "", myRst.Fields("Reg_Flg").Value)
                Para_1 = IIf(CShort(IsNull6(myRst.Fields("para1").Value)), "", myRst.Fields("para1").Value)
                Para_2 = IIf(CShort(IsNull6(myRst.Fields("para2").Value)), "", myRst.Fields("para2").Value)
                Para_3 = IIf(CShort(IsNull6(myRst.Fields("para3").Value)), "", myRst.Fields("para3").Value)
                Para_4 = IIf(CShort(IsNull6(myRst.Fields("para4").Value)), "", myRst.Fields("para4").Value)
                Para_5 = IIf(CShort(IsNull6(myRst.Fields("para5").Value)), "", myRst.Fields("para5").Value)
                Para_6 = IIf(CShort(IsNull6(myRst.Fields("para6").Value)), "", myRst.Fields("para6").Value)
                Para_7 = IIf(CShort(IsNull6(myRst.Fields("para7").Value)), "", myRst.Fields("para7").Value)
                Para_8 = IIf(CShort(IsNull6(myRst.Fields("para8").Value)), "", myRst.Fields("para8").Value)
                Para_9 = IIf(CShort(IsNull6(myRst.Fields("para9").Value)), "", myRst.Fields("para9").Value)
                Para_10 = IIf(CShort(IsNull6(myRst.Fields("para10").Value)), "", myRst.Fields("para10").Value)
                If Reg_Flg <> 1 Then
                    Reg_Flg = 2
                End If
                myRst.Close()
                myRst = Nothing
        End Select

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   引数設定
    '   業務遷移を行うときの引き継ぎパラメータを設定／取得する
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   dbTmpConnection     , I ,作業用データベースコネクション
    '   Prv_FrmID           , I ,前回画面ID
    '   Now_FrmID           , I ,今回画面ID
    '   Nxt_FrmID           , I ,次回画面ID
    '   Reg_Flg             , I ,レジストフラグ
    '   Prv_Data            , I ,前回画面データ
    '   Now_Data            , I ,今回画面データ
    '   戻り値              , O , 0:正常 1:異常
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function com_SetARGVEx(ByVal dbTmpConnection As ADODB.Connection, ByVal Prv_FrmID As String, ByVal Now_FrmID As String, ByVal Nxt_FrmID As String, ByVal Reg_Flg As Short, ByRef Prv_Data() As String, Optional ByVal Now_Data1 As String = "", Optional ByVal Now_Data2 As String = "", Optional ByVal Now_Data3 As String = "", Optional ByVal Now_Data4 As String = "", Optional ByVal Now_Data5 As String = "", Optional ByVal Now_Data6 As String = "", Optional ByVal Now_Data7 As String = "", Optional ByVal Now_Data8 As String = "", Optional ByVal Now_Data9 As String = "") As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Ret As Short

        If Prv_FrmID <> "" And Prv_FrmID = Nxt_FrmID Then '前回画面に戻る場合(情報を復活する必要がある)
            ' MODIFIED sugisawa
            Select Case UBound6(Prv_Data) - LBound6(Prv_Data)
                ' MODIFIED tada start
                Case 1 '引数が1つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1))
                Case 2 '引数が2つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2))
                Case 3 '引数が3つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3))
                Case 4 '引数が4つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4))
                Case 5 '引数が5つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4), Prv_Data(LBound6(Prv_Data) + 5))
                Case 6 '引数が6つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4), Prv_Data(LBound6(Prv_Data) + 5), Prv_Data(LBound6(Prv_Data) + 6))
                Case 7 '引数が7つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4), Prv_Data(LBound6(Prv_Data) + 5), Prv_Data(LBound6(Prv_Data) + 6), Prv_Data(LBound6(Prv_Data) + 7))
                Case 8 '引数が8つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4), Prv_Data(LBound6(Prv_Data) + 5), Prv_Data(LBound6(Prv_Data) + 6), Prv_Data(LBound6(Prv_Data) + 7), Prv_Data(LBound6(Prv_Data) + 8))
                Case 9 '引数が9つ
                    Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Prv_FrmID, Prv_Data(LBound6(Prv_Data) + 1), Prv_Data(LBound6(Prv_Data) + 2), Prv_Data(LBound6(Prv_Data) + 3), Prv_Data(LBound6(Prv_Data) + 4), Prv_Data(LBound6(Prv_Data) + 5), Prv_Data(LBound6(Prv_Data) + 6), Prv_Data(LBound6(Prv_Data) + 7), Prv_Data(LBound6(Prv_Data) + 8), Prv_Data(LBound6(Prv_Data) + 9))
                Case Else '引数が変な数
                    Ret = 1
                    ' MODIFIED tada end
            End Select
        Else '前回画面に戻らない場合(情報を復活しなくても良い)
            Ret = com_SetARGV(0, Nxt_FrmID, dbTmpConnection, Reg_Flg, Now_FrmID, Now_Data1, Now_Data2, Now_Data3, Now_Data4, Now_Data5, Now_Data6, Now_Data7, Now_Data8, Now_Data9)
        End If

        com_SetARGVEx = Ret

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   画面左端ボタン番号返却
    '   画面左端に表示されているボタンの番号を返す
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値          ' O ' 画面左端に表示されているボタンの番号
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function MenuBtnIndex() As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        MenuBtnIndex = g_MenuBtnIndex '画面左端に表示されているボタンの番号

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   FEP設定
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   Obj_hwnd        , I , ウインドウハンドル
    '   Fep_Mode        , I , FEPモード
    '   戻り値          , O , 0:正常
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function com_FepSet(ByVal Obj_hwnd As Integer, ByVal Fep_Mode As Integer) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim lngInputContextHandle As Integer
        Dim lngIMEConversionStatus As Integer
        Dim lngIMESentenceStatus As Integer
        Dim lngWin32apiResultCode As Integer

        com_FepSet = 0

        'modified yukuta start
        '変換モードを「一般」に固定（一旦無変換にするとデフォルトが無変換になってしまうため）
        Select Case Fep_Mode
            Case 1
                lngIMEConversionStatus = 25
                'lngIMESentenceStatus = 4
                lngIMESentenceStatus = IME_SMODE_SINGLECONVERT
            Case 2
                lngIMEConversionStatus = 25
                'lngIMESentenceStatus = 0
                lngIMESentenceStatus = IME_SMODE_SINGLECONVERT
            Case 3
                lngIMEConversionStatus = 16
                'lngIMESentenceStatus = 0
                lngIMESentenceStatus = IME_SMODE_SINGLECONVERT
        End Select
        'modified yukuta end

        lngInputContextHandle = ImmGetContext(Obj_hwnd) 'ウィンドウに関連付けされた入力コンテキストを取得

        If lngInputContextHandle <> 0 Then '入力コンテキストを取得できた場合は
            If ImmGetOpenStatus(lngInputContextHandle) <> Not False Then 'IMEのオープン状態でない場合は
                lngWin32apiResultCode = ImmSetOpenStatus(lngInputContextHandle, Not False) 'IMEをオープン
                lngWin32apiResultCode = ImmSetConversionStatus(lngInputContextHandle, lngIMEConversionStatus, lngIMESentenceStatus) 'IMEの初期方式を設定
            Else
                lngWin32apiResultCode = ImmSetOpenStatus(lngInputContextHandle, CShort(False)) 'IMEをクローズ
                lngWin32apiResultCode = ImmSetOpenStatus(lngInputContextHandle, Not False)
                lngWin32apiResultCode = ImmSetConversionStatus(lngInputContextHandle, lngIMEConversionStatus, lngIMESentenceStatus) 'IMEの初期方式を設定
            End If

            lngWin32apiResultCode = ImmReleaseContext(Obj_hwnd, lngInputContextHandle) '入力コンテキストを開放
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   レジストリ読み込み
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   Tag_Key         , I ,レジストリキー
    '   戻り値          , O ,レジストリ値
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function Get_Key_Value(ByRef Tag_Key As String) As String
        Dim Ret As Integer
        Dim lngKey As Integer
        Dim lngDataType As Integer
        Dim lngLen As Integer
        Dim strbuf As String = ""
        'modified yukuta start
        'レジストリキー
        Dim rKey As RegistryKey

        Try
            'modified yukuta end

            Err.Clear()
            If Mid(Tag_Key, 1, 1) = "@" Then

                'modified yukuta start
                'Ret = RegOpenKeyEx(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", 0, KEY_ALL_ACCESS, lngKey)
                'If Ret <> ERROR_SUCCESS Then
                '    Get_Key_Value = ""
                '    Err.Clear()
                '    Exit Function
                'End If
                'Ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, 0, lngLen)
                'If Ret = ERROR_SUCCESS Then
                '    strbuf = String6(lngLen, ControlChars.NullChar)
                '    Ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, strbuf, lngLen)
                '    Get_Key_Value = VB.Left(strbuf, InStr(strbuf, ControlChars.NullChar) - 1)
                '    Ret = RegCloseKey(lngKey)
                'End If
                '' MODIFIED sugisawa ハンドルリークの可能性
                'Ret = RegCloseKey(lngKey)

                'レジストリキーを開く
                rKey = Registry.LocalMachine.OpenSubKey(REG_KEY_NAME)

                'レジストリの値を取得
                Get_Key_Value = CStr(rKey.GetValue(Tag_Key))

                '開いたレジストリを閉じる
                rKey.Close()
                'modified yukuta end

                If Len6(Get_Key_Value) <> 0 Then
                    Exit Function
                Else
                    Tag_Key = Mid(Tag_Key, 2)
                End If

            End If

            'modified yukuta start
            'Ret = RegOpenKeyEx(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", 0, KEY_ALL_ACCESS, lngKey)
            'If Ret <> ERROR_SUCCESS Then
            '    Get_Key_Value = ""
            '    Err.Clear()
            '    Exit Function
            'End If
            'Ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, 0, lngLen)
            'If Ret = ERROR_SUCCESS Then
            '    strbuf = String6(lngLen, ControlChars.NullChar)
            '    Ret = RegQueryValueEx(lngKey, Tag_Key, 0, lngDataType, strbuf, lngLen)
            '    Get_Key_Value = VB.Left(strbuf, InStr(strbuf, ControlChars.NullChar) - 1)
            '    Ret = RegCloseKey(lngKey)
            '    If Len6(Get_Key_Value) = 0 Then
            '        Get_Key_Value = ""
            '        Err.Clear()
            '        Exit Function
            '    End If
            'End If
            '' MODIFIED sugisawa ハンドルリークの可能性
            'Ret = RegCloseKey(lngKey)

            'レジストリキーを開く
            rKey = Registry.LocalMachine.OpenSubKey(REG_KEY_NAME)

            'レジストリの値を取得
            Get_Key_Value = CStr(rKey.GetValue(Tag_Key))

            '開いたレジストリを閉じる
            rKey.Close()
            'modified yukuta end

            Err.Clear()

            'modified yukuta start
        Catch ex As NullReferenceException
            ' レジストリ・キーまたは値が存在しない
            Get_Key_Value = ""
            Err.Clear()
            Exit Function
        End Try
        'modified yukuta end
    End Function

    'MODIFID yamano
    'Public Function Put_Key_Value(ByRef Tag_Key As String, ByRef Key_Value As String) As Short
    Public Function Put_Key_Value(ByRef Tag_Key As String, ByVal Key_Value As String) As Short

        '--------------------------------------
        '概要
        '   レジストリ書き込み
        '担当者
        '   太田
        'ﾊﾟﾗﾒｰﾀ
        '   Tag_Key         , I ,レジストリキー
        '   Key_Value       , I ,レジストリ値
        '   戻り値          , O ,0:正常 1:異常
        '履歴
        '   2001/8/31   新規作成
        '--------------------------------------
        Dim Ret As Integer
        Dim lngKey As Integer
        'modified yukuta start
        'レジストリキー(なければ)作成
        Dim rKey As RegistryKey

        Try
            'modified yukuta end

            Err.Clear()

            'modified yukuta start
            'Ret = RegCreateKey(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", lngKey)
            'If Ret = ERROR_SUCCESS Then
            '    Ret = RegSetValueEx(lngKey, Tag_Key, 0, REG_SZ, Key_Value, System.Text.Encoding.Default.GetByteCount(Key_Value))
            '    If Ret <> ERROR_SUCCESS Then
            '        Put_Key_Value = 1
            '    Else
            '        Put_Key_Value = 0
            '    End If
            '    Ret = RegCloseKey(lngKey)
            'End If

            'レジストリキー(なければ)作成
            rKey = Registry.LocalMachine.CreateSubKey(REG_KEY_NAME)
            'レジストリの値を設定
            rKey.SetValue(Tag_Key, Key_Value)
            '開いたレジストリを閉じる
            rKey.Close()
            'modified yukuta end

            If Mid(Tag_Key, 1, 1) = "@" Then
                Tag_Key = Mid(Tag_Key, 2)
                If VB.Right(Key_Value, 1) <> "\" Then
                    Key_Value = Key_Value & "\"
                End If
                'modified yukuta start
                'Ret = RegCreateKey(HKEY_LOCAL_MACHINE, "SOFTWARE\HITOS\", lngKey)
                'If Ret = ERROR_SUCCESS Then
                '    Ret = RegSetValueEx(lngKey, Tag_Key, 0, REG_SZ, Key_Value, System.Text.Encoding.Default.GetByteCount(Key_Value))
                '    If Ret <> ERROR_SUCCESS Then
                '        Put_Key_Value = 1
                '    Else
                '        Put_Key_Value = 0
                '    End If
                '    Ret = RegCloseKey(lngKey)
                'End If
                'レジストリキー(なければ)作成
                rKey = Registry.LocalMachine.CreateSubKey(REG_KEY_NAME)
                'レジストリの値を設定
                rKey.SetValue(Tag_Key, Key_Value)
                '開いたレジストリを閉じる
                rKey.Close()
                'modified yukuta end
            End If
            Err.Clear()
            'modified yukut start
        Catch ex As Exception
            ' レジストリ・キーが存在しない
            Put_Key_Value = 1
        End Try
        'modified yukuta end
    End Function

    '--------------------------------------
    '概要
    '   ファイルバージョン取得
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   Target_Name     , I ,対象Exe名
    '   File_Ver        , O ,ファイルバージョン
    '   FIle_Miner      , O ,ファイルマイナーバージョン
    '   File_Miner2     , O ,ファイルマイナー２バージョン
    '   File_Revision   , O ,ファイルリビジョン
    '   戻り値          , O ,0:正常 1:異常
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Public Function Get_File_Ver(ByVal Target_Name As String, ByRef File_Ver As Integer, ByRef FIle_Miner As Integer, ByRef File_Miner2 As Integer, ByRef File_Revision As Integer) As Integer

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Select Case Target_Name
            Case AP_NAME_BUS_Name
                File_Ver = AP_NAME_BUS_Version
                FIle_Miner = AP_NAME_BUS_Miner
                File_Miner2 = AP_NAME_BUS_Miner2
                File_Revision = AP_NAME_BUS_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_REP_Name
                File_Ver = AP_NAME_REP_Version
                FIle_Miner = AP_NAME_REP_Miner
                File_Miner2 = AP_NAME_REP_Miner2
                File_Revision = AP_NAME_REP_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_RPT_Name
                File_Ver = AP_NAME_RPT_Version
                FIle_Miner = AP_NAME_RPT_Miner
                File_Miner2 = AP_NAME_RPT_Miner2
                File_Revision = AP_NAME_RPT_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_SYS_Name
                File_Ver = AP_NAME_SYS_Version
                FIle_Miner = AP_NAME_SYS_Miner
                File_Miner2 = AP_NAME_SYS_Miner2
                File_Revision = AP_NAME_SYS_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_RES_Name
                File_Ver = AP_NAME_RES_Version
                FIle_Miner = AP_NAME_RES_Miner
                File_Miner2 = AP_NAME_RES_Miner2
                File_Revision = AP_NAME_RES_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_COM_Name
                File_Ver = AP_NAME_COM_Version
                FIle_Miner = AP_NAME_COM_Miner
                File_Miner2 = AP_NAME_COM_Miner2
                File_Revision = AP_NAME_COM_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_SUB_Name
                File_Ver = AP_NAME_SUB_Version
                FIle_Miner = AP_NAME_SUB_Miner
                File_Miner2 = AP_NAME_SUB_Miner2
                File_Revision = AP_NAME_SUB_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_MNU_name
                File_Ver = AP_NAME_MNU_Version
                FIle_Miner = AP_NAME_MNU_Miner
                File_Miner2 = AP_NAME_MNU_Miner2
                File_Revision = AP_NAME_MNU_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_RES_Name
                File_Ver = AP_NAME_RES_Version
                FIle_Miner = AP_NAME_RES_Miner
                File_Miner2 = AP_NAME_RES_Miner2
                File_Revision = AP_NAME_RES_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_CST_Name
                File_Ver = AP_NAME_CST_Version
                FIle_Miner = AP_NAME_CST_Miner
                File_Miner2 = AP_NAME_CST_Miner2
                File_Revision = AP_NAME_CST_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_BUY_Name
                File_Ver = AP_NAME_BUY_Version
                FIle_Miner = AP_NAME_BUY_Miner
                File_Miner2 = AP_NAME_BUY_Miner2
                File_Revision = AP_NAME_BUY_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_URK_name
                File_Ver = AP_NAME_URK_Version
                FIle_Miner = AP_NAME_URK_Miner
                File_Miner2 = AP_NAME_URK_Miner2
                File_Revision = AP_NAME_URK_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_SPY_name
                File_Ver = AP_NAME_SPY_Version
                FIle_Miner = AP_NAME_SPY_Miner
                File_Miner2 = AP_NAME_SPY_Miner2
                File_Revision = AP_NAME_SPY_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_RST_name
                File_Ver = AP_NAME_RST_Version
                FIle_Miner = AP_NAME_RST_Miner
                File_Miner2 = AP_NAME_RST_Miner2
                File_Revision = AP_NAME_RST_Revision
                Get_File_Ver = GRETVAL_OK

            Case AP_NAME_QUK_name
                File_Ver = AP_NAME_QUK_Version
                FIle_Miner = AP_NAME_QUK_Miner
                File_Miner2 = AP_NAME_QUK_Miner2
                File_Revision = AP_NAME_RST_Revision
                Get_File_Ver = GRETVAL_OK

            Case FNAME_SYSMDB
                File_Ver = AP_NAME_SYSMDB_Version
                FIle_Miner = AP_NAME_SYSMDB_Miner
                File_Miner2 = AP_NAME_SYSMDB_Miner2
                File_Revision = AP_NAME_SYSMDB_Revision
                Get_File_Ver = GRETVAL_OK

            Case FNAME_TMPMDB
                File_Ver = AP_NAME_TMPMDB_Version
                FIle_Miner = AP_NAME_TMPMDB_Miner
                File_Miner2 = AP_NAME_TMPMDB_Miner2
                File_Revision = AP_NAME_TMPMDB_Revision
                Get_File_Ver = GRETVAL_OK

            Case Else
                File_Ver = 0
                FIle_Miner = 0
                File_Miner2 = 0
                File_Revision = 0
                Get_File_Ver = GRETVAL_NG
        End Select

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   システムバージョン取得
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   戻り値          , O ,システムバージョン
    '履歴
    '   2001/9/4    カンマの数によらずに取得できるように修正
    '--------------------------------------
    Public Function sysver() As String

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        sysver = G_SYSVER

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   設定ファイル（HITOS.ini）を開き、パラメータ値を設定する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   ParamName       , I , 設定するパラメータ名
    '   ParamValue      , I , 設定するパラメータ値
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:パラメータなし、3:その他異常)
    '履歴
    '   2001/9/2    新規作成
    '--------------------------------------
    Private Function com_setEnvParam(ByVal ParamName As String, ByVal ParamValue As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        com_setEnvParam = Put_Key_Value(ParamName, ParamValue)
        If com_setEnvParam = 1 Then
            com_setEnvParam = 3
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   各業務のメニューボタンを再表示する
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   btnMenyArray    , I , 再表示メニューボタン配列
    '   myAplID         , I , 呼出元業務ＩＤ
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Private Sub showMenuBtn(ByVal btnMenuArray As Object, ByVal myAplID As String)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim i As Short 'ループ変数
        'modified yukuta start
        Dim ButtonBitmap As Bitmap
        'modified yukuta end

        '----- 左矢印表示判定
        If g_MenuBtnIndex > 6 Then '表示見出し番号が6より大きい場合
            btnMenuArray(0).Visible = True '左矢印ボタンを可視にする
        Else 'それ以外の場合
            btnMenuArray(0).Visible = False '左矢印ボタンを不可視にする
        End If
        'modified yukuta start
        'メニューボタンの作成（左矢印）
        Call com_MakeMenuButton(btnMenuArray(0))
        btnMenuArray(0).caption = "＜"
        'modified yukuta end

        '----- 右矢印表示判定
        If g_MenuBtnTotal >= g_MenuBtnIndex + 6 Then '表示見出し番号+6が最大ボタン数以上の場合(まだ右にボタンが存在する)
            btnMenuArray(1).Visible = True '右矢印ボタンを可視にする
        Else 'それ以外の場合
            btnMenuArray(1).Visible = False '右矢印ボタンを不可視にする
        End If
        'modified yukuta start
        'メニューボタンの作成（右矢印）
        Call com_MakeMenuButton(btnMenuArray(1))
        btnMenuArray(1).caption = "＞"
        'modified yukuta end

        '----- ボタン表示
        For i = 1 To 6 'メニューボタン1～6までの間で以下の処理をループ
            If Not btnMenuArray(i + 1) Is Nothing Then
                If i + g_MenuBtnIndex - 1 > g_MenuBtnTotal Then '処理対象ボタン番号が、最大ボタン数を上回っている場合
                    btnMenuArray(i + 1).Visible = False 'ボタンを不可視にする
                Else 'それ以外の場合
                    btnMenuArray(i + 1).Visible = True 'ボタンを可視にする

                    'MODIFIED esaki start
                    'modified yuktua start
                    'ボタンの画像を入れ替える
                    'btnMenuArray(i + 1).Picture = com_getPicture(CShort(g_MenuBitMapNo(i + g_MenuBtnIndex - 2)))
                    'btnMenuArray(i + 1).PictureDn = com_getPicture(g_MenuBitMapNo(i + g_MenuBtnIndex - 2) + 1000)
                    'btnMenuArray(i + 1).PictureDisabled = com_getPicture(g_MenuBitMapNo(i + g_MenuBtnIndex - 2) + 2000)
                    'メニューボタンの作成
                    Call com_MakeMenuButton(btnMenuArray(i + 1))
                    'modified yuktua end

                    btnMenuArray(i + 1).caption = g_MenuBtnCaption(i + g_MenuBtnIndex - 2)
                    btnMenuArray(i + 1).Tag = g_AplIDofMenuBtn(i + g_MenuBtnIndex - 2)

                    'ボタンの抑止状態を設定する
                    btnMenuArray(i + 1).Enabled = g_MenuBtnEnabled(i + g_MenuBtnIndex - 2)

                    If g_AplIDofMenuBtn(i + g_MenuBtnIndex - 2) = myAplID Then 'ボタンの遷移先業務IDが表示元業務IDと同じ場合
                        btnMenuArray(i + 1).Enabled = False 'そのボタンを抑止する
                    End If
                    'MODIFIED esaki end
                End If
            End If
        Next

        Err.Clear() 'エラーを初期化する

    End Sub

    '--------------------------------------
    '概要
    '   SQLを実行し、取得したデータをComboboxオブジェクトに設定します２
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   dbSysConnection , I , システムデータベースコネクションオブジェクト
    '   SQLString       , I , テーブルを取得するSQL文字列（取得項目数が２個(コード,名称)であること）
    '   myCombo         , I , 取得内容を格納するコンボボックスオブジェクト
    '   myArray         , I , コード値を格納するための配列（省略可能）
    '   SpaceFg         , I , False:空白を作成しない True:空白を作成する
    '   戻り値          , O ,  処理結果(0:正常、1:セッションオープン異常、2:取得項目数異常、3:その他異常)
    '履歴
    '   2001/8/19   新規作成
    '--------------------------------------
    Private Function setComboData(ByVal dbSysConnection As ADODB.Connection, ByVal SQLString As String, ByVal myCombo As Object, Optional ByRef myArray As Object = MissingValue6, Optional ByVal SpaceFg As Boolean = False) As Short
        FixOptionalParameter6(myArray)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        setComboData = 3 '処理結果を異常に設定

        Dim myRst As ADODB.RecordSet

        Dim Ret As Short
        Dim i As Integer

        Dim RstCode1 As Object = Nothing
        Dim RstCode2 As Object = Nothing
        Dim RstValue As Object = Nothing
        ' MODIFIED sugisawa support for .net Combobox
        Dim TagArray As New System.Collections.ArrayList

        ' MODIFIED esaki start
        If TypeOf myCombo Is xCombo_WPOCX.VB6xCombo Then '指定されたコンボボックスがxCombo
            myCombo.Clear() 'コンボボックスオブジェクトを初期化
        ElseIf TypeOf myCombo Is xDrop_WPOCX.VB6xDrop Then '指定されたコンボボックスがxDrop
            myCombo.Clear() 'コンボボックスオブジェクトを初期化
        ElseIf TypeOf myCombo Is System.Windows.Forms.ComboBox Then '指定されたコンボボックスが.net Combobox
            myCombo.Items.Clear() 'コンボボックスオブジェクトを初期化
        Else '指定されたコンボボックスが上記以外
        End If
        ' MODIFIED esaki end

        If TypeOf myCombo Is xCombo_WPOCX.VB6xCombo Then 'コンボボックスの横幅を整える
            myCombo.AddColumn(, , myCombo.Width / Screen6.TwipsPerPixelX)
            myCombo.ColumnWidth(0) = myCombo.Width / Screen6.TwipsPerPixelX
        End If

        '----- レコードセットを作成
        Ret = com_makNewRecordset(dbSysConnection, SQLString, "", myRst)
        If Err.Number <> 0 Then '実行時エラー発生時
            If Ret = 1 Then
                Err.Clear() 'エラーを初期化する
            Else
                setComboData = 3
                GoTo Error_rtn 'エラー処理
            End If
        End If

        If myRst.Fields.Count <> 2 Then '取得フィールド数が2でない場合
            setComboData = 2 '取得SQL異常として処理を終了
            GoTo Error_rtn 'エラー処理
        End If

        If myRst.RecordCount < 1 Then '取得レコード数が0件の場合
            Redim6(myArray, 0, 1)
            setComboData = 0 '処理を正常終了
            Err.Clear() 'エラーを初期化する
            Exit Function
        End If

        If Not IsMissing6(myArray) Then '引数に配列が指定されている場合
            Redim6(myArray, 0, myRst.RecordCount - CInt(CShort(SpaceFg))) '配列をレコードセットの数で初期化する
        End If

        If TypeOf myCombo Is System.Windows.Forms.ComboBox Then
            TagArray.Clear()
        End If

        If Err.Number <> 0 Then
            setComboData = 3 '処理結果をその他異常に設定
            GoTo Error_rtn 'エラー処理
        End If

        myRst.MoveFirst() 'レコードセットの先頭に移動する

        '----- コンボボックスにデータを設定
        'ループ変数を初期化
        i = 1 'ループ変数を初期化

        '空行の作成
        If SpaceFg = True Then '空行作成する場合
            If TypeOf myCombo Is xCombo_WPOCX.VB6xCombo Then '指定されたコンボボックスがxCombo
                CType(myCombo, xCombo_WPOCX.VB6xCombo).AddItemText(-1, "") '空行を作成する
            ElseIf TypeOf myCombo Is xDrop_WPOCX.VB6xDrop Then '指定されたコンボボックスがxDrop
                CType(myCombo, xDrop_WPOCX.VB6xDrop).AddItemText(-1, "") '空行を作成する
            ElseIf TypeOf myCombo Is System.Windows.Forms.ComboBox Then '指定されたコンボボックスが.net Combobox
                CType(myCombo, System.Windows.Forms.ComboBox).Items.Add("") '空行を作成する
            Else '指定されたコンボボックスが上記以外
                myCombo.AddItem("") '空行を作成する
                myCombo.ItemData(myCombo.NewIndex) = -1 'コンボボックスのItemdataにコード値を格納
            End If

            If Not IsMissing6(myArray) Then
                myArray(i) = "" '配列にコード値を格納
            End If
            If TypeOf myCombo Is System.Windows.Forms.ComboBox Then '指定されたコンボボックスが.net Combobox
                TagArray.Add(-1)
            End If
            i += 1 'カウンタをインクリメント
        End If

        'データ行の作成
        With myRst.Fields
            If (TypeOf myCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf myCombo Is xDrop_WPOCX.VB6xDrop) Then '指定されたコンボボックスがxCombo Or xDrop
                Do While Not myRst.EOF 'レコードセットの最後まで繰り返し
                    RstCode1 = .Item(0).Value 'コード値を得る
                    RstCode2 = RstCode1
                    RstValue = .Item(1).Value 'データを得る

                    If IsNull6(RstCode1) Then 'コード値がNull
                        RstCode1 = -1% '数字としてのデフォルト -1 を設定
                        RstCode2 = "" '文字列としてのデフォルト "" を設定
                    End If
                    If IsNull6(RstValue) Then 'データがNull
                        RstValue = "" 'デフォルト "" を設定
                    End If
                    ' MODIFIED sugisawa cast to Real Obj
                    If TypeOf myCombo Is xCombo_WPOCX.VB6xCombo Then
                        CType(myCombo, xCombo_WPOCX.VB6xCombo).AddItemTextData(CInt(RstCode1), CStr(RstValue), CInt(RstCode1))
                    Else
                        CType(myCombo, xDrop_WPOCX.VB6xDrop).AddItemTextData(CInt(RstCode1), CStr(RstValue), CInt(RstCode1))
                    End If
                    'myCombo.AddItemText(CInt(RstCode1), CStr(RstValue)) 'コンボボックスに追加
                    'myCombo.ItemData(i - 1) = CInt(RstCode1)

                    If Not IsMissing6(myArray) Then '引数に配列が指定されている場合
                        myArray(i) = CStr(RstCode2) '配列にコード値を格納
                    End If

                    myRst.MoveNext() 'レコードセットを前方に移動
                    i += 1 'カウンタをインクリメント

                    If Err.Number <> 0 Then
                        setComboData = 3 '処理結果をその他異常に設定
                        GoTo Error_rtn 'エラー処理
                    End If
                Loop
            ElseIf TypeOf myCombo Is System.Windows.Forms.ComboBox Then 'コンボボックスが.net Combobox
                Do While Not myRst.EOF 'レコードセットの最後まで繰り返し
                    RstCode1 = .Item(0).Value 'コード値を得る
                    RstCode2 = RstCode1
                    RstValue = .Item(1).Value 'データを得る

                    If IsNull6(RstCode1) Then 'コード値がNull
                        RstCode1 = -1% '数字としてのデフォルト -1 を設定
                        RstCode2 = "" '文字列としてのデフォルト "" を設定
                    End If
                    If IsNull6(RstValue) Then 'データがNull
                        RstValue = "" 'デフォルト "" を設定
                    End If
                    CType(myCombo, System.Windows.Forms.ComboBox).Items.Add(CStr(RstValue))
                    TagArray.Add(RstCode1)
                    ' MODIFIED esaki start
                    If Not IsMissing6(myArray) Then '引数に配列が指定されている場合
                        myArray(i) = CStr(RstCode2) '配列にコード値を格納
                    End If
                    ' MODIFIED esaki end
                    myRst.MoveNext() 'レコードセットを前方に移動
                    i += 1 'カウンタをインクリメント

                    If Err.Number <> 0 Then
                        setComboData = 3 '処理結果をその他異常に設定
                        GoTo Error_rtn 'エラー処理
                    End If
                Loop
                ' Tagにコード値を設定
                CType(myCombo, System.Windows.Forms.ComboBox).Tag = TagArray
            Else 'コンボボックスがVB.ComboBox
                Do While Not myRst.EOF 'レコードセットの最後まで繰り返し
                    RstCode1 = .Item(0).Value 'コード値を得る
                    RstCode2 = RstCode1
                    RstValue = .Item(1).Value 'データを得る

                    If IsNull6(RstCode1) Then 'コード値がNull
                        RstCode1 = -1% '数字としてのデフォルト -1 を設定
                        RstCode2 = "" '文字列としてのデフォルト "" を設定
                    End If
                    If IsNull6(RstValue) Then 'データがNull
                        RstValue = "" 'デフォルト "" を設定
                    End If

                    myCombo.AddItem(CStr(RstValue)) 'コンボボックスに追加
                    myCombo.ItemData(myCombo.NewIndex) = CInt(RstCode1) 'アイテム情報を設定

                    If Not IsMissing6(myArray) Then '引数に配列が指定されている場合
                        myArray(i) = CStr(RstCode2) '配列にコード値を格納
                    End If

                    myRst.MoveNext() 'レコードセットを前方に移動
                    i += 1 'カウンタをインクリメント

                    If Err.Number <> 0 Then
                        setComboData = 3 '処理結果をその他異常に設定
                        GoTo Error_rtn 'エラー処理
                    End If
                Loop
            End If
        End With

        '----- レコードセットをクローズ
        myRst.Close()
        myRst = Nothing

        setComboData = 0 '処理結果を正常に設定
        Err.Clear() 'エラーを初期化する

        Exit Function

Error_rtn:
        'エラー処理

        If Not (myRst Is Nothing) Then 'レコードセットが存在する場合
            myRst.Close() 'レコードセットをクローズ
            myRst = Nothing
        End If

        myCombo.Clear() 'コンボボックスをクリア
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   郵便番号より複数の住所を返す場合の選択
    '担当者
    '   吉川
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '   戻り値          , O , 処理結果(0:正常、1:異常)
    '履歴
    '   2001/8/23   新規作成
    '--------------------------------------
    Private Function SubSearch(ByVal SearchMode As imPostalSearchX6Lib.imSearchModeConst, ByVal strZIP As String, ByRef strADDRESS As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        '----- 変数定義
        Dim SubFrm As frmZZ00_AdrSearch = New frmZZ00_AdrSearch()

        '----- インスタンス

        '----- 検索フォームの各プロパティの設定
        SubFrm.m_SearchMode = SearchMode

        SubFrm.m_SearchObj = m_SearchObj
        SubFrm.m_Value = strZIP
        SubFrm.Show(VBRUN.FormShowConstants.vbModal)

        '----- 検索の結果、住所が選択されていれば、画面の各項目に値を設定する
        If SubFrm.m_Select = True Then
            ' TODO
            'With m_SearchObj.Recordset
            '	strADDRESS = .Prefecture.Kanji & .City.Kanji & .Area.Kanji & .AreaExtension.Kanji
            'End With
        End If

        SubFrm = Nothing

        '----- 実行時エラーチェック
        If Err.Number <> 0 Then '実行時エラー発生時
            SubSearch = GRETVAL_NG '処理結果異常として処理を終了する
        Else 'エラー番号が0の場合
            SubSearch = GRETVAL_OK '処理結果正常として処理を終了する
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   データベース名を取得する
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   DBType          , I , セッションを張るDBのタイプ（0:システムMDB、1:作業用MDB)
    '   DBName          , O , 取得したデータベース名（パス付き）
    '   passswd         , O , 取得したパスワード
    '   戻り値          , O , 処理結果(0:正常、1:パラメータ取得異常、2:DBType異常、
    '                              3:その他異常(Err.Numberを見る事）
    '履歴
    '   2001/8/31   新規作成
    '--------------------------------------
    Private Function getDBName(ByVal DBType As Short, ByRef DBPath As String, ByRef passwd As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim Ret As Short
        Dim tbnret As Short
        Dim DBFilePath As String = ""

        Select Case DBType
            Case 0
                Ret = com_getEnvParam(PARAM_SYSMDB, DBPath) 'パラメータ取得処理を実行し、システムMDBパスを取得
                If Ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
                    getDBName = 3
                    Err.Clear() 'エラーを初期化する
                    Exit Function
                End If

                DBPath &= FNAME_SYSMDB
                passwd = PSWD_SYSMDB
                getDBName = 0

            Case 1
                DBPath = App6.Path 'DBPathをアプリケーションパスに指定
                If VB.Right(DBPath, 1) <> "\" Then 'パスの末尾に"\"がついてない場合
                    DBPath = DBPath & "\" '"\"を付与する
                End If
                DBPath &= FNAME_TMPMDB 'パスにファイル名を付与
                passwd = PSWD_TMPMDB 'パスワードを設定
                getDBName = 0

            Case Else
                getDBName = 2
                Err.Clear() 'エラーを初期化する
                Exit Function
        End Select

        If Err.Number <> 0 Then '実行時エラー発生時
            getDBName = 3
        End If

        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   メッセージ文言を取得する
    '担当者
    '   太田
    'ﾊﾟﾗﾒｰﾀ
    '   MsgID           , I , メッセ-ジＩＤ
    '   btntyp          , O , 取得したボタンタイプ
    '   msg             , O , 取得したメッセージ
    '   戻り値          , O , 処理結果(0:正常、1:ファイルなし、2:ＩＤなし、
    '                              3:その他異常(Err.Numberを見る事）
    '履歴
    '   2001/9/4    カンマの数によらずに取得できるように修正
    '   2004/12/14    修正 SAGARA HITOS Var4.00対応(調整項目5)
    '   2004/12/22    修正 SAGARA Ver4.0対応(調整項目7)
    '   2004/12/28    修正 MOCHIZUKI Ver4.0対応（調整項目a1）
    '   2004/12/28    修正 SAGARA Ver4.0対応（調整項目a1）
    '   2004/12/28    修正 SAGARA Ver4.0対応（調整項目21）
    '--------------------------------------
    '0[OK] ボタンのみを表示します。
    '1[OK] ボタンと [キャンセル] ボタンを表示します。
    '2[中止]、[再試行]、および [無視] の 3 つのボタンを表示します。
    '3[はい]、[いいえ]、 [キャンセル] の 3 つのボタンを表示します。
    '4[はい] ボタンと [いいえ] ボタンを表示します。
    '5[再試行] ボタンと [キャンセル] ボタンを表示します。
    Private Function getMessage(ByRef msgID As String, ByRef btntyp As String, ByRef msg As String) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        DefaultBtn = MsgBoxStyle.DefaultButton2 'デフォルトボタンは第二ボタンに初期化

        Select Case msgID
            Case "BY01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "BY01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "BY01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "BY01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "BY01I05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録しました。"
            Case "BY01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理内容は全角４０文字以内です。"
            Case "BY01I10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上パターンは１件も登録されていません。"
            Case "BY01I11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現有車は１件も登録されていません。"
            Case "BY01Q12"
                btntyp = MsgBoxStyle.OkCancel
                msg = "クイック売上を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "BY01E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "再計算されていません。再計算を行ってください。"
            Case "BY01Q14"
                btntyp = MsgBoxStyle.OkCancel
                msg = "クイック売上は登録されていません。登録後、印刷を行います。よろしいですか？"
            Case "BY01Q15"
                btntyp = MsgBoxStyle.OkCancel
                msg = "クイック売上を削除します。よろしいですか？"
            Case "BY01Q18"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様が選択されていません。「上様」で登録してよろしいですか？"
            Case "BY01Q19"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "BY01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の整備内容を入力してください。"
            Case "BY01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の分類を入力してください。"
            Case "BY01E35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の作業を入力してください。"
            Case "BY01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の単価を入力してください。"
            Case "BY01E37"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の数量を入力してください。"
            Case "BY01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上の合計金額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "BY01E39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の工賃を入力してください。"
            Case "BY01E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用Ａ・Ｂ」は単価を入力してください。"
            Case "BY01E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上された月より新しい日付で入力してください。"
            Case "BY01E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様が選択されていません。お客様を選択後に現有車選択を行ってください。"
            Case "BY01Q48"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された売上明細を削除します。よろしいですか？"
            Case "BY01E50"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご請求金額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "BY01E51"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "調整額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "BY01E53"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "数量を数字で入力してください。"
            Case "BY01E54"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "工数を数字で入力してください。"
            Case "BY01E55"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払い方法を選択してください。"
            Case "BY01E56"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払方法が売掛の場合、お客様選択が必要です。"
            Case "BY01E57"
                btntyp = MsgBoxStyle.OkCancel
                msg = "変更を破棄してメニューに戻ります。よろしいですか？"
            Case "BY01E58"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "分類が工賃の場合、単価は入力できません。"
            Case "BY01E59"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "分類が工賃の場合、数量は入力できません。"
            Case "BY01E60"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用A・B」の数量は「1」しか入力できません。"
            Case "BY01E61"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用A・B」の工数は入力できません。"
            Case "BY01E62"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用A・B」の工賃は入力できません。"
            Case "BY01E63"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用A」は課税対象です。"
            Case "BY01E64"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日を入力してください。"
            Case "BY01E65"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上明細の「登録諸費用B」は非課税対象です。"
            Case "BY01E66"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "担当者名を入力してください。"
            Case "BY01I67"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "再計算されていません。再計算を行ってください。"
            Case "BY01E68"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日の未来日指定はできません。"
            Case "BY01E69"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理車両に設定された車両は、お客様の保有車ではありません。"
            Case "BY01I70"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書が既に印刷されています。&請求書を再度印刷してください。&　請求書番号：#"
            Case "BY01E71"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様は既に選択されています。"
            Case "BY01I72"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "計算されていません。再度計算を行ってください。"
            Case "BY01Q73"
                btntyp = MsgBoxStyle.OkCancel
                msg = "売上明細を全行削除します。よろしいですか？"
            Case "BY02Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された売上情報を削除します。よろしいですか？"
                '********<< 2004/12/14 SAGARA HITOS Var4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            Case "BY02Q05"
                btntyp = MsgBoxStyle.YesNo
                msg = "商談の車両情報をパターン登録データで上書きします。よろしいですか？"
                '********<< 2004/12/14 SAGARA HITOS Var4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            Case "BY03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された売上パターンを削除します。よろしいですか？"
            Case "BY04E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名を入力してください。"
            Case "BY04E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力したパターン名は、既に登録されています。パターン名を変更してください。"
            Case "JB01Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "売掛金として処理しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険会社名を選択してください。"
            Case "JB01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "証明書番号を入力してください。"
            Case "JB01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "JB01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険区分を入力してください。"
            Case "JB01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険期間を入力してください。"
            Case "JB01E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（県市区郡町村）を入力してください。"
            Case "JB01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（番地）を入力してください。"
            Case "JB01E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様名を入力してください。"
            Case "JB01E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自動車種別を入力してください。"
            Case "JB01E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "使用本拠地を入力してください。"
            Case "JB01E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "離島名を入力してください。"
            Case "JB01Q13"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自賠責保険情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB01Q14"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自賠責保険情報を印刷します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB01Q15"
                btntyp = MsgBoxStyle.OkCancel
                msg = "書損登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB01Q16"
                btntyp = MsgBoxStyle.OkCancel
                msg = "この自賠責情報はすでに印刷済みです。& 再度印刷してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB01E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "選択月数と保険区分の保険料は登録されていません。選択し直してください。"
            Case "JB01E18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様情報未設定のため、現有車検索できません。"
            Case "JB01E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "既に登録済みのため、登録できません。"
            Case "JB01E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "既に書損登録済みのため、書損登録できません。"
            Case "JB01E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録されていないため、書損登録できません。"
            Case "JB01Q22"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "自賠責保険情報を登録します。よろしいですか？"
            Case "JB01E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "契約締結日を入力してください。"
            Case "JB01E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システム設定が起動中です。自賠責発行画面を表示できません。"
            Case "JB01Q25"
                btntyp = MsgBoxStyle.OkCancel
                msg = "単独保険加入として登録を行います。よろしいですか？"
            Case "JB01I26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "製品商談検索画面より検索後、自賠責登録してください。"
            Case "JB01I27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "製品商談番号が破棄されます。商談計上済みの自賠責保険証発行時は、製品商談検索画面より検索後、自賠責登録してください。"
            Case "JB01I28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責登録を行いました。"
            Case "JB01I29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責書損登録を行いました。"
            Case "JB01E31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "発行対象の商談内容が更新されています。再度検索しなおしてください。"
            Case "JB01E32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "既に発行済みですので書損登録してから発行しなおしてください。"
            Case "JB01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談でフレームナンバーを登録した後、発行してください。"
            Case "JB01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この証明書番号は発行済です。"
            Case "JB01I35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現有車は１件も登録されていません。"
            Case "JB01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "同じ車両が既に登録済みのため、登録できません。"
            Case "JB01E37"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定の車両は保有車として登録されていません。&保有車登録を行ってから自賠責発行を行ってください。"
            Case "JB01Q37"
                btntyp = MsgBoxStyle.YesNo
                msg = "この車の登録日は２月２９日ですか？"
            Case "JB01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定の車両は他のお客様が保有している車両です。&お客様もしくはフレームNoを確認してください。"
            Case "JB01Q38"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "JB01E39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上済みのため、書損できません。"
            Case "JB01E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "集計済みのため、書損できません。"
            Case "JB01E41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上済みのため、書損できません。"
            Case "JB01I42"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談計上済みとして処理します。"
            Case "JB01Q43"
                btntyp = MsgBoxStyle.OkCancel
                msg = "該当商談が存在しません。処理を続行しますか？"
            Case "JB01E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫登録されていないため、登録できません。"
            Case "JB01E45"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫登録されているため、登録できません。"
            Case "JB01E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "該当車両は売上済のため、単独発行できません。&製品商談から発行してください"
            Case "JB01I47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "製品商談の#と違います。"
            Case "JB01Q48"
                btntyp = MsgBoxStyle.OkCancel
                msg = "該当車両の自賠責が商談計上されている場合は、&預り金B管理表に重複して集計されます。&&単独保険加入として登録してもよろしいですか？"
            Case "JB01E49"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "電話番号に誤りがあります。"
            Case "JB04E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険会社名を選択してください。"
            Case "JB04I02"
                btntyp = MsgBoxStyle.OkCancel
                msg = "印刷すると集計済みとして登録されます。 &  印刷してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "JB04E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "検索してから印刷してください。"
            Case "JB04E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "終了日は開始日より後の日付を指定してください。"
            Case "K000W01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#"
            Case "K000W02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#"
            Case "K000W03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＨＩＴＯＳの実行準備中に環境の不備を検知しました。 & システムの再インストールが必要です。 & アプリケーションを終了します。&画面ＩＤ：#&関数名：#&番号：#&データ：#"
            Case "K000I04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "条件に合致するデータは存在しません。"
            Case "K000Q05"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "元の画面に選択したデータを反映させます。よろしいですか？"
            Case "K000Q06"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "メニューへ戻ります。変更を保存しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "K000Q07"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "変更を保存しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "K000Q08"
                btntyp = MsgBoxStyle.YesNo
                msg = "H.I.T.O.S.販売管理を終了します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "K000E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システムの起動にはHITOS.exeを実行してください。"
            Case "K000E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "存在しないファイルの為、帳票出力できません。"
            Case "K000E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "存在しないシートの為、帳票出力できません。"
            Case "K000E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末より更新されました。変更データは無効になります。"
            Case "K000I13"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#は業務規制中です。&規制解除パスワードを入力してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "K000E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "画面のハードコピーに失敗しました。"
            Case "K000E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "規制業務の認証に失敗しました。"
            Case "K000E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "バージョンファイルに異常があります。"
            Case "K000E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#のバージョンに差異があります。"
            Case "K000E18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#のバージョンの取得に失敗しました。"
            Case "K000E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システム設定または月締め処理が起動中です。&#は起動できません。"
            Case "K000E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他業務が起動中です。&#は起動できません。"
            Case "K000I22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "アプリケーションを起動出来ませんでした。 & メニューに戻ります。&#"
            Case "K000E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "引継ぎ情報の取得に失敗しました。"
            Case "K000W24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#"
            Case "K000Q25"
                btntyp = MsgBoxStyle.OkCancel
                msg = "未登録のデータがあります。登録せずに#へ遷移しますか？"
            Case "K000W25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "全ページ印刷に失敗しました。&#"
            Case "K000E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#が開けませんでした。"
            Case "K000W26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "単ページ印刷に失敗しました。&#"
            Case "K000E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#は月次締上された日付を指定できません。日付を修正してください。"
            Case "K000Q27"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#画面に選択したデータを反映させます。よろしいですか？"
            Case "K000E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で処理中です。もう一度登録を行ってください。"
            Case "K000Q28"
                btntyp = MsgBoxStyle.YesNo
                msg = "選択したデータを反映させます。よろしいですか？"
            Case "K000E29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上された情報は選択できません。"
            Case "K000E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額が有効桁数を超えています。"
            Case "K000I31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#を登録しました。"
            Case "K000I32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#を削除しました。"
            Case "K000Q32"
                btntyp = MsgBoxStyle.YesNo
                msg = "システムデータベースの版数が異なります。&データベースの変換を行いますか？"
            Case "K000I33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#は１件も登録されていません。"
            Case "K000Q33"
                btntyp = MsgBoxStyle.YesNo
                msg = "作業用データベースの版数が異なります。&データベースの変換を行いますか？"
            Case "K000E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースのアクセスに失敗しました。"
            Case "K000Q34"
                btntyp = MsgBoxStyle.YesNo
                msg = "空白行が存在しますが、無視して登録を行ってよろしいですか？"
            Case "K000Q35"
                btntyp = MsgBoxStyle.YesNo
                msg = "写真を削除してもよろしいですか？"
            Case "K000Q36"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#に初年度登録年月日より過去の日付が設定されています。&続行してよろしいですか？"
            Case "K000Q37"
                btntyp = MsgBoxStyle.YesNo
                msg = "#が変更されました。#を自動算出により置き換えますか？"
            Case "K000Q38"
                btntyp = MsgBoxStyle.YesNo
                msg = "選択された#は存在しません。クリアしてもよろしいですか？"
            Case "K000Q39"
                btntyp = MsgBoxStyle.YesNo
                msg = "#が選択されました。#を選択項目により置き換えますか？"
            Case "K000E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "以下のご請求書が無効となります。&ご請求書を再度印刷してください。&ご請求書番号:#"
            Case "K000W41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "プレビュー表示に失敗しました。&#"
            '**** << 2014/10/16 NAKAMURA-EDIT-START (VER 5.40) >> ****
            Case "K000E41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "明細が#行に達しているため追加できません。"
            '**** << 2014/10/16 NAKAMURA-EDIT-END (VER 5.40) >> ******
            Case "K000W42"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースの版数が不一致のため、処理を起動出来ません。&HITOS販売管理を起動するにはデータベースのアップデートを行ってください。"
            Case "K000Q43"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力された登録地区はマスタに存在しません。&登録地区マスタに登録してもよろしいですか？"
            Case "K000E43"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録番号（地区）は全角8文字以内です。"
            Case "K000E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ページ指定が誤っています。&1～#の範囲内でページ指定を行ってください。"
            Case "K000Q44"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力された登録地区はマスタに存在しません。&登録地区マスタに登録してもよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
                '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "K000E45"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談登録後にe-JIBAI接続を行ってください。"
            Case "K000E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険会社共同ＧＷのＵＲＬを設定してください。"
            Case "K000E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "e-JIBAIは既に起動しています。"
            Case "K000E48"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "引継ぎ文字列が長すぎます。"
                '/////追加 2004/12/20 江崎 Ver4.00 調整項目No.a5対応_E /////
                'modified yukuta start
            Case "K000E49"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "開始と終了の範囲指定が正しくありません。"
                'modified yukuta end
            Case "KJ01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様名（姓）を入力してください。"
            Case "KJ01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様カナ名（姓）を入力してください。"
            Case "KJ01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（県市区郡町村）を入力してください。"
            Case "KJ01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（番地）を入力してください。"
            Case "KJ01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様名（姓）は全角20文字以内です。"
            Case "KJ01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様名（名）は全角20文字以内です。"
            Case "KJ01E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様カナ名（姓）は全角20文字以内です。"
            Case "KJ01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様カナ名（名）は全角20文字以内です。"
            Case "KJ01E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（県市区郡町村）は全角30文字以内です。"
            Case "KJ01E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（番地）は全角30文字以内です。"
            Case "KJ01E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "担当者を入力してください。"
            Case "KJ01Q12"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "KJ01E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "生年月日が未来日です。"
            Case "KJ01Q14"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "お客様情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KJ01Q15"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様情報を削除します。よろしいですか？"
            Case "KJ01Q16"
                btntyp = MsgBoxStyle.OkCancel
                msg = "接触履歴を削除します。よろしいですか？"
            Case "KJ01Q17"
                btntyp = MsgBoxStyle.OkCancel
                msg = "家族・グループから削除します。よろしいですか？"
            Case "KJ01Q18"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "車両情報を特定しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KJ01Q19"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KJ01E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "電話番号に誤りがあります。"
            Case "KJ01E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保有車情報を表示できません。"
            Case "KJ01E22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接触履歴が存在しません。"
            Case "KJ01E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "家族グループが存在しません。"
            Case "KJ01E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自分自身をグループにはできません。"
            Case "KJ01E25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "すでにグループ所属済です。"
            Case "KJ01E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自分自身を削除できません。"
            Case "KJ01E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "正しい形式で日付を入力してください。"
            Case "KJ01E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除できません。"
            Case "KJ01I29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録しました。"
            Case "KJ01I30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除しました。"
            Case "KJ01E31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様を登録してください。"
            Case "KJ01E32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "職業は全角１５文字以内です。"
            Case "KJ01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "趣味は全角１５文字以内です。"
            Case "KJ01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#は全角１５文字以内です。"
            Case "KJ01E35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接触履歴（車両）の商品機種－タイプを選択してください。"
            Case "KJ01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他のグループに所属するお客様が存在します。&お客様コード：#"
            Case "KJ01E37"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "上様はグループに所属できません。"
            Case "KJ01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "すでにグループに所属するお客様です。&お客様コード：#"
            Case "KJ01I39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両を選択してください。"
            Case "KJ01E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保有車を登録してください。"
            Case "KJ01E41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接触内容を入力してください。"
            Case "KJ01E42"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "選択されたお客様は削除されています。"
            Case "KJ01E43"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書締め日を選択してください。"
            Case "KJ01E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両を選択してください。"
            Case "KJ01I44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様を登録しました。"
            Case "KJ01E45"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "履歴を選択してください。"
            Case "KJ01E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "該当商談は存在しません。&別の商談を選択してください。"
            Case "KJ01E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "製品商談、修理商談、クイックサービスの履歴を選択してください。"
            Case "KJ01E48"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在取引中のため、削除できません。"
            Case "KJ01E49"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締めされていない商談情報が存在するため、削除できません。"
            Case "KJ01E50"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書作成するまでは請求書締め日を変更できません。"
            Case "KJ01E51"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "対象車両を指定してください。"
            Case "KJ01Q52"
                btntyp = MsgBoxStyle.OkCancel
                msg = "前有車情報を削除します。よろしいですか？"
            Case "KJ01E53"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "対象車両に関連する製品商談の売上情報が特定できません。&売上取消を行い、保有車削除を行ってください。"
            Case "KJ01E54"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締め前の前有車は削除できません。&売上取消を行い保有車削除を行うか、月締め後に前有車を削除してください。"
            Case "KJ01Q55"
                btntyp = MsgBoxStyle.YesNo
                msg = "売掛残高がある状態で請求書締め日を変更すると &誤請求が生じる可能性があります。 &請求書締め日を変更して登録しますか？"
            Case "KJ01Q56"
                btntyp = MsgBoxStyle.OkCancel
                msg = "既に、同じ名前のお客様が存在します。新規に登録してよろしいですか？"
            Case "KJ01E57"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締めされていない入金情報が存在するため、削除できません。"
            Case "KJ01I58"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除済のお客様のため、お客様情報を表示できません。&新規登録画面を表示します。"
                '********<< 2004/12/22 SAGARA EDIT-START Ver4.0対応（調整項目７：保有車削除） >>********
            Case "KJ01Q59"
                btntyp = MsgBoxStyle.OkCancel
                msg = "車両情報を削除します。よろしいですか？"
            Case "KJ01E60"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在、#登録されているため削除できません。"
                '********<< 2004/12/22 SAGARA EDIT-END   Ver4.0対応（調整項目７：保有車削除） >>********
            Case "KJ02I01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "出力パターンは１件も登録されていません。"
            Case "KJ02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "コンボボックスの入力に誤りがあります。"
            Case "KJ02Q03"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "KJ02I04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "該当する検索パターンがありません。&すでに検索パターンが削除されています。"
            Case "KJ02E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#の範囲は#ヶ月未満で指定してください。"
            Case "KJ02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#を入力してください。"
            Case "KJ03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "検索パターンを削除します。よろしいですか？"
            Case "KJ04E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名を入力してください。"
            Case "KJ04Q02"
                btntyp = MsgBoxStyle.OkCancel
                msg = "検索パターンを登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KJ04E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力したパターン名は、すでに登録されています。&パターン名を変更してください。"
            Case "KJ04I04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録しました。"
            Case "KJ04Q05"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "検索パターンを登録します。よろしいですか？"
            Case "KJ04E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名に「*」が含まれています。&パターン名を変更してください。"
            Case "KJ06E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "印刷するデータがありません。"
            Case "KJ06E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "印刷対象としないデータが多すぎます。&検索条件を絞り込んで再度検索しなおしてください。"
            Case "KJ07E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分を入力してください。"
            Case "KJ07E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "メーカーを入力してください。"
            Case "KJ07E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種を入力してください。"
            Case "KJ07E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "KJ07Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "車両情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KJ07Q06"
                btntyp = MsgBoxStyle.OkCancel
                msg = "車両情報を削除します。よろしいですか？"
            Case "KJ07E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "KJ07E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "タイプは全角１５文字以内です。"
            Case "KJ07E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カラーは全角１５文字以内です。"
            Case "KJ07E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "KJ07E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "排気量は数値４文字以内です。"
            Case "KJ07E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "その他１内容は全角１５文字以内です。"
            Case "KJ07E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "その他２内容は全角１５文字以内です。"
            Case "KJ07E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "その他３内容は全角１５文字以内です。"
            Case "KJ07E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "その他４内容は全角１５文字以内です。"
            Case "KJ07E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "正しい形式で日付を入力してください。"
            Case "KJ07E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除できません。"
            Case "KJ07I18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様コードのお客様は削除されています。"
            Case "KJ07I19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "すでにお客様が所有しています。"
            Case "KJ07Q20"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理履歴を削除します。よろしいですか？"
            Case "KJ07Q21"
                btntyp = MsgBoxStyle.OkCancel
                msg = "既に削除されたお客様が所有しています。&先の所有者の所有を終了させ車両を新規登録します。&よろしいですか？"
            Case "KJ07I22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録しました。"
            Case "KJ07I23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除しました。"
            Case "KJ07E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在、#登録されているため削除できません。"
            Case "KJ07E25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他のお客様が所有しています。&先の所有者の所有を終了させてから保有車登録を行ってください。"
            Case "KJ07E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたフレームナンバーの車両は、下取車のため登録できません。"
            Case "KJ07E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理履歴表示期間終了日は開始日より後の日付を指定してください。"
            Case "KJ07E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在、#登録されているため登録できません。"
            Case "KJ07E29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に未来日は設定できません。"
            Case "KJ07E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保有開始年月日を入力してください。"
            Case "KJ07Q31"
                btntyp = MsgBoxStyle.OkCancel
                msg = "保有開始年月日を変更すると車両履歴に矛盾が生じる場合があります。&変更してもよろしいですか？"
            Case "KJ07I32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーに半角大文字アルファベット、または半角数字以外の文字が登録されています。&Ver5.00以降はこれらの文字以外は登録不可のため、不正文字は省略されます。&登録されているフレームナンバー：#&省略されたフレームナンバー：#"
            Case "KJ08E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "印刷するデータがありません。"
            Case "KJ08E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "印刷対象としないデータが多すぎます。&検索条件を絞り込んで再度検索しなおしてください。"
            Case "KJ09E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "KJ09I02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "該当するお客様情報がありません。&すでにお客様情報が削除されています。"
                '**** << 2009/01/27 YUKUTA-EDIT-START (VER 5.00) >> ****
            Case "KJ12E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "KJ12Q02"
                btntyp = MsgBoxStyle.OkCancel
                msg = "フレームナンバーを更新します。&過去に商談などの取引情報がある場合は、それらのフレームナンバーも更新されますが&よろしいですか？"
            Case "KJ12E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修正後フレームナンバーの車両は、既にお客様本人が所有しています。"
            Case "KJ12E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修正後フレームナンバーの車両は、既に他のお客様が所有しています。&（お客様コード：#）"
            Case "KJ12Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修正後フレームナンバーの車両は、既に削除されたお客様が所有しています。&削除されたお客様の所有を終了させてから処理を続行しますが&よろしいですか？"
            Case "KJ12E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修正後フレームナンバーの車両は、下取車登録されているため登録できません。&（商談番号：#）"
            Case "KJ12E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在、#登録されているため登録できません。"
            Case "KJ12Q08"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修正後フレームナンバーの車両は、過去に前有車として登録されていますが&処理を続行してもよろしいですか？&（お客様コード：#）"
            Case "KJ12E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修正前後が同じフレームナンバーでは更新できません。"
            Case "KJ12I10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーの修正が完了しました。"
            Case "KJ12E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "処理中のお客様情報が削除されています。"
            Case "KJ12E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "処理中の保有車情報が削除されているため、フレームナンバーの更新ができません。"
                '**** << 2009/01/27 YUKUTA-EDIT-E N D (VER 5.00) >> ****
            Case "KK01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#月分集計情報がありませんでした。"
            Case "KK01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額が有効桁数を超えています。"
            Case "KK01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カテゴリ別集計情報がありませんでした。"
            Case "KK01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "印刷するデータがありませんでした。"
            Case "KK01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "販管費・原価管理集計情報がありませんでした。"
            Case "KK02E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "日付が入力されていません。"
            Case "KK02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年月日が未来日です。"
            Case "KK02E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上げでデータが削除されている為指定できません。"
            Case "KK02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月跨りの指定は出来ません。"
            Case "KK02Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "印刷します。よろしいですか？"
            Case "KK02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上入金集計表を印刷に失敗しました。"
            Case "KK02E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額が有効桁数を超えています。"
            Case "KK03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "登録します。よろしいですか？"
            Case "KK03E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#月度情報がありませんでした。"
            Case "KK03E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録ができませんでした。"
            Case "KK03I04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録が完了しました。"
            Case "KK03E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額が有効桁数を超えています。"
            Case "KK04Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "印刷します。よろしいですか？"
            Case "KK04E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "集計年月は一年間を超える範囲指定はできません。"
            Case "KK04E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "店舗情報の管理年月が更新されています。"
            Case "KK05I01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#月度が終了していません。"
            Case "KK05Q02"
                btntyp = MsgBoxStyle.OkCancel
                msg = "月次締上げ処理を開始します。よろしいですか？"
            Case "KK05I03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上処理が終了しました。"
            Case "KK05E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で処理済みです。"
            Case "KK06Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "印刷します。よろしいですか？"
            Case "KK06E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "店舗情報の管理年月が更新されています。"
            Case "KK21E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "管理年月の入力に誤りがあります。"
            Case "KN01Q02"
                btntyp = MsgBoxStyle.YesNo
                msg = "期限切れデータを削除してもよろしいですか？"
            Case "KN01I03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除対象の期限切れデータはありませんでした。"
            Case "KN02E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ログインＩＤを入力してください。"
            Case "KN02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ログインＩＤが重複しています。"
            Case "KN02Q03"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "KN02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ログインＩＤは１件以上の登録が必要です。"
            Case "KN02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データが重複しています。登録に失敗しました。"
            Case "KN02Q07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "業務使用制限情報を登録します。よろしいですか？"
            Case "KN02E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パスワードは１文字以上必要です。"
            Case "KN03E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フロッピーディスクドライブが存在しません。&ローカルドライブを選択してください。"
            Case "KN03E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "バックアップ先ファイル名を正しく指定してください。"
            Case "KN03E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "このファイル名はバックアップ先に指定できません。"
            Case "KN03E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたフォルダは存在しません。"
            Case "KN03Q05"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "指定されたファイルはすでに存在します。&上書きしてよろしいですか？"
            Case "KN03E06"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "バックアップファイルの保存には、空のフロッピーディスクが必要です。&フロッピーディスクを入れ換えてください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN03E07"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "フロッピーディスクがライトプロテクトされています。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN03E08"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "フロッピーディスクドライブの準備ができていません。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN03E09"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "フロッピーディスクがフォーマットされていないかフロッピーディスクドライブに異常があります。"
            Case "KN03E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ディスクの空き容量が不足しています。"
            Case "KN03I11"
                btntyp = MsgBoxStyle.OkCancel
                msg = "バックアップファイルの保存には、空のフロッピーディスクが#枚必要です。1枚目のフロッピーディスクを挿入してＯＫを押してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN03I12"
                btntyp = MsgBoxStyle.OkCancel
                msg = "次のフロッピーディスクを挿入してＯＫを押してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN03I13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "バックアップファイルの作成を終了しました。"
            Case "KN03I14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "バックアップ先の指定で、フロッピーディスクを選択してください。"
            Case "KN03E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースの最適化に失敗しました。&#"
            Case "KN03E16"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "ディスクの空き容量が不足しています。&次のフロッピーディスクを挿入して再試行を押してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN04E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "リストアファイルが指定されていません。"
            Case "KN04Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "リストアを行うと、バックアップファイルの作成時点からのデータが失われます。&処理を続行してもよろしいですか？"
            Case "KN04E02"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "ＤＢが使用中の可能性があります。他の業務が使用中でないことを確認し、再試行を押してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN04E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたリストアファイルが見つかりません。&ファイル名を確認してください。& &ファイル名: #"
            Case "KN04I03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "リストアを終了しました。"
            Case "KN04E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "リストア元ファイル名を正しく指定してください。"
            Case "KN04I04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "リストアを中止しました。"
            Case "KN04E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "このファイル名は指定できません。"
            Case "KN04E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フロッピーディスクドライブが存在しません。&ローカルドライブを選択してください。"
            Case "KN04I07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#枚目のフロッピーディスクを挿入してＯＫを押してください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN04E08"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "フロッピーディスクドライブの準備ができていません。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN04E09"
                btntyp = MsgBoxStyle.RetryCancel
                msg = "このフロッピーディスクは #枚目ではありません。&ＦＤを交換するか、キャンセルを選択して下さい。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN04E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "解凍対象のファイルが存在しません。"
            Case "KN04E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルのコピーに失敗しました。"
            Case "KN04E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フロッピーディスクの読み込みに失敗しました。"
            Case "KN04E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "分割されたファイルの復元に失敗しました。"
            Case "KN04E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "リストアファイルの読み込みに失敗しました。&処理を中断します。"
            Case "KN04E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルの解凍に失敗しました。&処理を中断します。&#"
            Case "KN04E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力されたＦＤのうち、#枚目のＦＤの作成日付が誤っています。&#年#月#日に作成した#枚目のＦＤをセットしてください。&処理を中断します。"
            Case "KN04E18"
                btntyp = MsgBoxStyle.OkCancel
                msg = "リストアの準備が出来ました。&本当にリストアを開始してもよろしいですか？&&#&#&#&#"
            Case "KN04E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "選択されたリストアファイルは現在のシステムと異なる版数で作成されています。&バックアップ作成時点の版数のアプリケーションをインストールしてリストアを行ってください。&&  バックアップ作成版数：#     現在の版数         ：#"
            Case "KN05E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースのフォルダを入力してください。"
            Case "KN05E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースバックアップフォルダ１を入力してください。"
            Case "KN05E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＨＯＰＳデータ取込フォルダを入力してください。"
            Case "KN05E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＤＭラベルのフォルダを入力してください。"
            Case "KN05E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様情報一覧のフォルダを入力してください。"
            Case "KN05E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両情報一覧のフォルダを入力してください。"
            Case "KN05E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご商談メモのフォルダを入力してください。"
            Case "KN05E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理見積書のフォルダを入力してください。"
            Case "KN05E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責保険証のフォルダを入力してください。"
            Case "KN05E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責集計表のフォルダを入力してください。"
            Case "KN05E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録書類のフォルダを入力してください。"
            Case "KN05E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に指定されたフォルダは存在しません。"
            Case "KN05E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "環境設定ファイルへの登録に失敗しました。"
            Case "KN05E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースバックアップフォルダはハードディスクドライブから選択してください。"
            Case "KN05Q16"
                btntyp = MsgBoxStyle.OkCancel
                msg = "環境設定情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "KN05Q17"
                btntyp = MsgBoxStyle.OkCancel
                msg = "変更されたデータベースのフォルダに現在のデータベースを複写してもよろしいですか？"
            Case "KN05Q18"
                btntyp = MsgBoxStyle.YesNo
                msg = "指定されたフォルダには既にデータベースもしくはイメージファイルがあります。&既存のファイルを上書きしてもよろしいですか？"
            Case "KN05E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "環境設定情報の更新に失敗しました。"
            Case "KN05E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "部品用品クイック売上表のフォルダを入力してください。"
            Case "KN05E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご請求書のフォルダを入力してください。"
            Case "KN05I22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたデータベースのフォルダには既にデータベースがあります。&既存のデータベースのコピーは行いません。"
            Case "KN05E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたデータベースは現在システム設定等が動作しているため使用できません。登録を中断します。"
                '**** << 2009/01/27 YUKUTA-EDIT-START (VER 5.00) >> ****
            Case "KN05E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "APE連携ファイルのフォルダを入力してください。"
                '**** << 2009/01/27 YUKUTA-EDIT-E N D (VER 5.00) >> ****
            Case "MN01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ログインＩＤを入力して下さい。"
            Case "MN01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ログインＩＤ、またはパスワードが間違っています。&再入力してください。"
            Case "MN02I01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースが使用中です。&データベースの最適化をキャンセルしました。"
            Case "MN02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システムデータベースが存在しません。"
            Case "MN02I03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースが使用中です。&自動バックアップ操作をキャンセルしました。"
            Case "MN02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自動バックアップフォルダが存在しません。&自動バックアップ操作をキャンセルしました。"
            Case "MN02E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ネットワーク上のデータベースは自動バックアップできません。&自動バックアップ操作をキャンセルしました。&手動でデータベースのバックアップを行って下さい。"
            Case "MN02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システム設定または月締め処理が起動中のため、遷移先が判りません。&メニューを表示します。"
            Case "NM01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "納車待ち車両を選択してください。"
            Case "SH01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の商品機種は全角１５文字以内です。"
            Case "SH01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の商品タイプは全角１５文字以内です。"
            Case "SH01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の商品カラーは全角１５文字以内です。"
            Case "SH01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の年式は全角４文字以内です。"
            Case "SH01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の商品機種は全角１５文字以内です。"
            Case "SH01E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の商品タイプは全角１５文字以内です。"
            Case "SH01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の商品カラーは全角１５文字以内です。"
            Case "SH01E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の年式は全角４文字以内です。"
            Case "SH01E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品原価が不明で粗利が計算できません。商品選択または在庫選択を行ってください。"
            Case "SH01I18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "製品商談パターンは1件も登録されていません。"
            Case "SH01I19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現有車は一件も登録されていません。"
            Case "SH01Q20"
                btntyp = MsgBoxStyle.OkCancel
                msg = "製品商談を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01I21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "再計算されていません。再計算を行ってください。"
            Case "SH01Q22"
                btntyp = MsgBoxStyle.OkCancel
                msg = "製品商談は登録されていません。登録後、印刷を行います。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01Q23"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談を「成約」にします。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01Q24"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談を「売上」にします。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01Q25"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談の「#」を取り消して、「#」に戻します。よろしいですか？"
            Case "SH01Q26"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様が選択されていません。「上様」で登録してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01Q27"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "SH01E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払方法を選択してください。"
            Case "SH01E31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット支払金額は 30,000円以上・1000円単位で入力してください。"
            Case "SH01E32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払金額は 10,000円以上で入力してください。"
            Case "SH01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット会社を選択してください。"
            Case "SH01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット支払回数を入力してください。"
            Case "SH01E35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払回数を入力してください。"
            Case "SH01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払金額を入力してください。"
            Case "SH01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払方法「その他」を入力してください。"
            Case "SH01E39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジットの２回目以降支払金額が 3,000円以上になるように入力してください。"
            Case "SH01E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "見積有効期限は、ご商談日より新しい日付で入力してください。"
            Case "SH01Q45"
                btntyp = MsgBoxStyle.OkCancel
                msg = "新規見積画面を表示します。よろしいですか？"
            Case "SH01E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様が選択されていません。お客様を選択後に現有車選択を行ってください。"
            Case "SH01Q48"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された付属品明細行を削除します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SH01E49"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額を入力してください。"
            Case "SH01E50"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "項目を入力してください。"
            Case "SH01E51"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品明細の金額を入力してください。"
            Case "SH01E52"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品明細の品名を入力してください。"
            Case "SH01E53"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品明細の品名と金額を入力してください。"
            Case "SH01E54"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払プランがクレジット支払総額を超えています。お支払金額プランを変更してください。"
            Case "SH01Q54"
                btntyp = MsgBoxStyle.OkCancel
                msg = "成約を修正登録します。よろしいですか？"
            Case "SH01E55"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払額全合計が１億円を超えています。&１億円以内になるように入力してください。"
                '******< 2004/12/28 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            Case "SH01E57"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品明細の単価（込）を入力してください。"
            Case "SH01E60"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品明細の数量を入力してください。"
                '******< 2004/12/28 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
                '******< 2005/02/04 MOCHIZUKI-START (VER4.0 総額消費税対応) ******
            Case "SH01E73"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両本体価格を確認してください。"
                '******< 2005/02/04 MOCHIZUKI-E N D (VER4.0 総額消費税対応) ******
            Case "SH01Q55"
                btntyp = MsgBoxStyle.OkCancel
                msg = "変更を破棄して商談ステータスを「#」に戻します。よろしいですか？"
            Case "SH01E56"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "調整額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "SH01I57"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力されたパターン名は既に登録されています。パターン名を登録してください。"
            Case "SH01E58"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様選択を行ってください。"
            Case "SH01E59"
                btntyp = MsgBoxStyle.OkCancel
                msg = "上様では成約できません。お客様選択をおこなってください。"
            Case "SH01I60"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご希望車は成約または売上になっています。在庫選択を行ってください。"
            Case "SH01E61"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払額全合計とお支払い方法の合計が一致しません。"
            Case "SH01E62"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責証明書が発行済みです。「#」は行えません。"
            Case "SH01E63"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご希望車は在庫にありません。在庫選択をおこなってください。"
            Case "SH01E64"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日は月締め前に設定できません。"
            Case "SH01E65"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の商品区分を入力してください。"
            Case "SH01E66"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車のメーカーを入力してください。"
            Case "SH01E67"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車の機種を入力してください。"
            Case "SH01E68"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車のフレームナンバーを入力してください。"
            Case "SH01E69"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談のステータスが見積以外は削除できません。"
            Case "SH01E70"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "日付を入力してください。"
            Case "SH01E71"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様が選択されていません。&お客様を選択後現有車選択をおこなってください。"
            Case "SH01Q72"
                btntyp = MsgBoxStyle.OkCancel
                msg = "成約を修正登録します。よろしいですか？"
            Case "SH01Q73"
                btntyp = MsgBoxStyle.OkCancel
                msg = "変更を破棄して商談ステータスを「#」にもどします。よろしいですか？"
            Case "SH01E74"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締めされた商談は削除できません。"
            Case "SH01E75"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため#に失敗しました。"
            Case "SH01E76"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご希望車は、在庫から取得できません。"
            Case "SH01E77"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この商談は削除されました。"
            Case "SH01E78"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力されたフレームナンバーは存在しません。"
            Case "SH01E79"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車と下取車に同一の車両は指定できません。"
            Case "SH01E80"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "成約日にはご商談日以降の日付を指定してください。"
            Case "SH01E81"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日には成約日以降の日付を指定してください。"
            Case "SH01E82"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車検期限には初年度登録以降の日付を指定してください。"
            Case "SH01E83"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求額がマイナスの場合、クレジット払いは選択できません。"
            Case "SH01E84"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払プランの#を選択してください。"
            Case "SH01E85"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジットの初回支払金額が3,000円以上になるように入力してください。"
            Case "SH01E86"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は、所有者が存在しません。"
            Case "SH01E87"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は、他のお客様が所有しています。"
            Case "SH01E88"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は、在庫として存在します。"
            Case "SH01E89"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談登録後に印刷を行ってください。"
            Case "SH01E90"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名に「*」が含まれています。&パターン名を変更してください。"
            Case "SH01E91"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "担当者名を入力してください。"
            Case "SH01I92"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#しました。"
            Case "SH01I93"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "レジスト登録されていないため、見積以外の商談情報を表示できません。"
            Case "SH01I94"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車が既に入荷されています。&仕入管理にて入荷情報を削除後に売上取消を行ってください。"
            Case "SH01E95"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車のフレームナンバーを入力してください。"
            Case "SH01E96"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は存在しません。"
            Case "SH01E97"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は、他の商談にて既に登録されています。"
            Case "SH01E98"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両の保有開始年月日以前に売上日を設定できません。"
            Case "SH01E99"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車に設定されている車両は、既にお客様の保有車ではありません。"
            Case "SH01EA0"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車に設定されている車両は、自賠責証明書に登録された車両と一致しません。"
            Case "SH01EA1"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車に設定されている車両の仕入日以前に売上日を設定できません。"
            Case "SH01EA2"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "希望車に設定されている車両の入庫日以前に売上日を設定できません。"
            Case "SH01EA3"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責証明書が登録されていません。"
            Case "SH01EA4"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠責の有効期限が切れています。"
            Case "SH01EA5"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "見積日の未来日指定はできません。"
            Case "SH01EA6"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "成約日の未来日指定はできません。"
            Case "SH01EA7"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日の未来日指定はできません。"
            Case "SH01IA8"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書が既に印刷されています。&請求書を再度印刷してください。&　請求書番号：#"
            Case "SH01EA9"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上取消対象の車両は、既にお客様の車両ではありません。"
            Case "SH01EB0"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様は既に選択されています。"
            Case "SH01IB6"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "計算されていません。再度計算を行ってください。"
                '********<< 2002/06/07 NAGAI EDIT-START 故障対応（故障番号：HIT2-0019） >>********
            Case "SH01IB7"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車に設定されている車両は、他の商談にて下取車に設定されており　&下取車入荷待ちの状態です。"
                '********<< 2002/06/07 NAGAI EDIT-E N D 故障対応（故障番号：HIT2-0019） >>********
            Case "SH01IB8"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車が既に入荷されています。&仕入管理にて入荷情報を削除後に成約取消を行ってください。"
            Case "SH01EB9"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "既に削除されたお客様の商談です。「売上取消」は行えません。"
            Case "SH01QC0"
                btntyp = MsgBoxStyle.OkCancel
                msg = "月締め済みの製品売上情報を取消します。&取消した情報は削除され、元に戻せません。&売上取消を行いますか？"
            Case "SH01EC1"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上取消年月日に#は指定できません。"
                '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
            Case "SH01QC2"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "製品商談を修正します。よろしいですか？&　[はい]･･･現在の見積りを上書きします。&　[いいえ]･･･新規に見積りを作成します。&　[ｷｬﾝｾﾙ]･･･登録を行いません。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
                '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case "SH01QC3"
                btntyp = MsgBoxStyle.OkCancel
                msg = "付属品明細を全行削除します。よろしいですか？"
            Case "SH02E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "SH02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "SH02E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "SH02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "SH02Q08"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された製品商談情報を削除します。よろしいですか？"
            Case "SH02E69"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談のステータスが見積以外は削除できません。"
            Case "SH02E70"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "日付を入力してください。"
            Case "SH02E71"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様が選択されていません。&お客様を選択後現有車選択をおこなってください。"
            Case "SH02Q72"
                btntyp = MsgBoxStyle.OkCancel
                msg = "成約を修正登録します。よろしいですか？"
            Case "SH02Q73"
                btntyp = MsgBoxStyle.OkCancel
                msg = "変更を破棄して商談ステータスを「#」にもどします。よろしいですか？"
            Case "SH02E74"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締めされた商談は削除できません。"
            Case "SH02E75"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため#に失敗しました。"
            Case "SH02E76"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご希望車は、成約または売上になっています。&在庫選択をおこなってください。"
            Case "SH03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された製品商談パターンを削除します。よろしいですか？"
            Case "SH05E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "SH05E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "SH05E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "SH05E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC45対応_S /////
            Case "SH05Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "検索条件をクリアします。よろしいですか？"
                '/////修正 2003/12/09 江崎 Ver3.00 調整項目NoC45対応_E /////
            Case "SH06E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "SH06E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "SH06E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "SH06E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "SH08E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名を入力してください。"
            Case "SH08E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力したパターン名は、既に登録されています。パターン名を変更してください。"
            Case "SY01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "SY01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "SY01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "SY01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "SY01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理内容は全角４０文字以内です。"
            Case "SY01I10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理商談パターンは１件も登録されていません。"
            Case "SY01I11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現有車は１件も登録されていません。"
            Case "SY01Q12"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理商談を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "再計算されていません。再計算を行ってください。"
            Case "SY01I13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "再計算されていません。再計算を行ってください。"
            Case "SY01Q14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理商談は登録されていません。&登録後、印刷を行ってください。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01Q15"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談を「受付」にします。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01Q16"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談を「売上」にします。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01Q17"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ご商談の「 # 」を取り消して、「 # 」に戻します。よろしいですか？"
            Case "SY01Q18"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様が選択されていません。「上様」で登録してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01Q19"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "SY01E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット支払金額は 30,000円以上・1,000円単位で入力してください。"
            Case "SY01E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払金額は 10,000円以上で入力してください。"
            Case "SY01E25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット会社を選択してください。"
            Case "SY01E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット支払回数を選択してください。"
            Case "SY01E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払金額を入力してください。"
            Case "SY01E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ボーナス支払回数を入力してください。"
            Case "SY01E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払方法の「その他」を入力してください。"
            Case "SY01E31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジットの２回目以降支払金額が 3,000円以上になるように入力してください。"
            Case "SY01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の整備内容を入力してください。"
            Case "SY01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の分類を入力してください。"
            Case "SY01E35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の作業を入力してください。"
            Case "SY01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の単価を入力してください。"
            Case "SY01E37"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の数量を入力してください。"
            Case "SY01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理部品の合計金額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "SY01E39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の工賃を入力してください。"
            Case "SY01E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用A・B」は単価を入力してください。"
            Case "SY01E41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お預り品の項目名１を入力してください。"
            Case "SY01E42"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お預り品の項目名２を入力してください。"
            Case "SY01Q43"
                btntyp = MsgBoxStyle.OkCancel
                msg = "新規見積画面を表示します。よろしいですか？"
            Case "SY01E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＨＯＰＳデータにアクセスできません。ＨＯＰＳデータを設定してください。"
            Case "SY01E45"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＨＯＰＳデータのフォーマットが正しくありません。（行番号 = #）&正しいＨＯＰＳデータを設定してください。"
            Case "SY01E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "見積有効期限は、ご商談日より新しい日付で入力してください。"
            Case "SY01E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様が選択されていません。お客様を選択後に現有車選択を行ってください。"
            Case "SY01Q48"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された修理明細を削除します。よろしいですか？"
            Case "SY01E49"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払プランがクレジット支払総額を超えています。お支払プランを変更してください。"
            Case "SY01E50"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご請求金額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "SY01E51"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "調整額が１億円を超えています。&１億円以内になるように入力してください。"
            Case "SY01Q52"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理明細を上書きします。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "SY01E53"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "数量を数字で入力してください。"
            Case "SY01E54"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "工数を数字で入力してください。"
            Case "SY01E55"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払方法を選択してください。"
            Case "SY01E56"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "頭金と残金の合計をお支払方法の合計と合わせてください。"
            Case "SY01E57"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細にデータが存在しません。"
            Case "SY01E58"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様選択を行ってください。"
            Case "SY01Q59"
                btntyp = MsgBoxStyle.OkCancel
                msg = "画面の変更を破棄して商談ステータスを#に戻します。よろしいですか？"
            Case "SY01E72"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この商談は削除されました。"
            Case "SY01E73"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#には初年度登録以降の日付を指定してください。"
            Case "SY01E74"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "受付日にはご商談日以降の日付を指定してください。"
            Case "SY01E75"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日には受付日以降の日付を指定してください。"
            Case "SY01E76"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日は月締め前に設定できません。"
            Case "SY01E77"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求額がマイナスの場合、クレジット払いは選択できません。"
            Case "SY01E78"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お支払プランの#を選択してください。"
            Case "SY01E79"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご商談日は修理見積有効期限より未来日に設定はできません。"
            Case "SY01E80"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジットの初回支払金額が3,000円以上になるように入力してください。"
            Case "SY01E81"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用A・B」の数量は「1」しか入力できません。"
            Case "SY01E82"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用A・B」の工数は入力できません。"
            Case "SY01E83"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用A・B」の工賃は入力できません。"
            Case "SY01E84"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用A」は課税対象です。"
            Case "SY01E85"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細の「登録諸費用B」は非課税対象です。"
            Case "SY01E86"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日を入力してください。"
            Case "SY01E87"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "担当者名を入力してください。"
            Case "SY01I88"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#しました。"
            Case "SY01E89"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "分類が工賃の場合、単価は入力できません。"
            Case "SY01E90"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "分類が工賃の場合、数量は入力できません。"
            Case "SY01E91"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "見積日の未来日指定はできません。"
            Case "SY01E92"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "受付日の未来日指定はできません。"
            Case "SY01E93"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上日の未来日指定はできません。"
            Case "SY01E94"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理車両に設定された車両は、お客様の保有車ではありません。"
            Case "SY01I95"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書が既に印刷されています。&請求書を再度印刷してください。&　請求書番号：#"
            Case "SY01E96"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様は既に選択されています。"
            Case "SY01Q97"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理明細を全行削除します。よろしいですか？"
            Case "SY01E98"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理明細が最大値（120行）を超えるため、ファイルを取り込めません。"
            Case "SY01I99"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "計算されていません。再度計算を行ってください。"
                '**** << 2003/12/24 NAGAI-EDIT-START (VER 3.00) >> ****
            Case "SY01QA0"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "修理商談を修正します。よろしいですか？&　[はい]･･･現在の見積りを上書きします。&　[いいえ]･･･新規に見積りを作成します。&　[ｷｬﾝｾﾙ]･･･登録を行いません。"
                DefaultBtn = MsgBoxStyle.DefaultButton1
                '**** << 2003/12/24 NAGAI-EDIT-E N D (VER 3.00) >> ****
            Case "SY02Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された修理商談情報を削除します。よろしいですか？"
            Case "SY02I05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "条件に合致するデータは存在しません。"
            Case "SY02I06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締めされている商談は削除できません。"
            Case "SY02E69"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談のステータスが見積以外は削除できません。"
            Case "SY02E70"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分の入力は必須です。"
            Case "SY02E71"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理区分の入力は必須です。"
            Case "SY03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された修理商談パターンを削除します。よろしいですか？"
                '********<< 2004/12/14 SAGARA HITOS Var4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            Case "SY03Q02"
                btntyp = MsgBoxStyle.YesNo
                msg = "商談の車両情報をパターン登録データで上書きします。よろしいですか？"
                '********<< 2004/12/14 SAGARA HITOS Var4.00対応（調整項目５：商談パターン呼び出し時の上書き／登録抑制） >>********
            Case "SY04E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "パターン名を入力してください。"
            Case "SY04E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力したパターン名は、既に登録されています。パターン名を変更してください。"
            Case "TM02E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "販売店コードを入力してください。"
            Case "TM02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "販売店名を入力してください。"
            Case "TM02E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "拠点コードを入力してください。"
            Case "TM02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商談見積有効期限を入力してください。"
            Case "TM02E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理見積有効期限を入力してください。"
            Case "TM02E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "付属品原価率を入力してください。"
            Case "TM02E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "用品原価率を入力してください。"
            Case "TM02E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "部品原価率を入力してください。"
            Case "TM02E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "油脂類原価率を入力してください。"
            Case "TM02E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "消費税率を入力してください。"
            Case "TM02E11"
                btntyp = MsgBoxStyle.DefaultButton1
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                '            msg = "レバレートを入力してください。"
                msg = "レバレート(税込)を入力してください。"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            Case "TM02E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "電話番号を入力してください。"
            Case "TM02E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "郵便番号を入力してください。"
            Case "TM02E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（県市区郡町村）を入力してください。"
            Case "TM02E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "住所（番地）を入力してください。"
            Case "TM02E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "電話番号は数値とハイフンのみ入力可能です。"
            Case "TM02E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため、登録に失敗しました。"
            Case "TM02Q18"
                btntyp = MsgBoxStyle.OkCancel
                msg = "店舗情報を登録します。よろしいですか？"
                '/////追加 2005/01/05 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "TM02E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "e-JIBAI接続先ＧＷを設定してください。"
                '/////追加 2005/01/05 江崎 Ver4.00 調整項目No.a5対応_E /////
                '**** << 2009/01/27 YUKUTA-EDIT-START (VER 5.00) >> ****
            Case "TM02E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "FAX番号は数値とハイフンのみ入力可能です。"
                '**** << 2009/01/27 YUKUTA-EDIT-E N D (VER 5.00) >> ****
                '/////追加 2023/08/07 河内 Ver5.00 適格事業者登録番号　Msg /////
            Case "TM02E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "適格事業者登録番号は'T' + 13桁の数字を入力してください。"
            Case "TM03Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "担当者名情報を登録します。よろしいですか？"
            Case "TM03E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "担当者名を入力してください。"
            Case "TM03E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM04Q01"
                btntyp = MsgBoxStyle.YesNo
                msg = "新商品情報取込を終了しました。&&新商品情報：#件& 正常：#件& 異常：#件& 重複：#件&&未登録リストを出力しますか？"
            Case "TM04E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "取得するファイル名を正しく指定してください。"
            Case "TM04I02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "新商品情報取込を終了しました。&処理件数　#件"
            Case "TM04E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルオープンに失敗しました。"
            Case "TM04E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データが存在しません。"
            Case "TM04Q12"
                btntyp = MsgBoxStyle.YesNoCancel
                msg = "取込データに既登録データが含まれています。&上書き登録してもよろしいですか？&&「はい」 ： すべて上書き取込します&「いいえ」 ： 未登録データのみ取り込みます&「ｷｬﾝｾﾙ」 ： 処理を中止します"
            Case "TM05Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "接触事由情報を登録します。よろしいですか？"
            Case "TM05E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接触事由を入力してください。"
            Case "TM05E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM06Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "メーカー情報を登録します。よろしいですか？"
            Case "TM06E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "メーカー名を入力してください。"
            Case "TM06E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM06E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "コードを入力してください。"
            Case "TM07Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "保険会社情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM07E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険会社名を入力してください。"
            Case "TM07E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "支社名を入力してください。"
            Case "TM07E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "代理店名を入力してください。"
            Case "TM07E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "代理店枝番を入力してください。"
            Case "TM07E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "契約者コードを入力してください。"
            Case "TM07E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定金融機関名を入力してください。"
            Case "TM07E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "手数料を入力してください。"
            Case "TM07E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM08E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "会員種類を入力してください。"
            Case "TM08E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "会員区分を入力してください。"
            Case "TM08E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM08Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "会員種類区分情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM08E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため、登録に失敗しました。"
            Case "TM08E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため、処理に失敗しました。"
            Case "TM09Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "使用本拠地情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM09E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "使用本拠地名を入力してください。"
            Case "TM09E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM10Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理区分情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM10E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理区分を入力してください。"
            Case "TM10E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM11Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "在庫置場を登録します。よろしいですか？"
            Case "TM11E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫置場を入力してください。"
            Case "TM11E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM12Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "仕入先名情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM12E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入先名を入力してください。"
            Case "TM12E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM13E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クレジット会社を入力してください。"
            Case "TM13E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "利率区分名を入力してください。"
            Case "TM13E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM13E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "回数を入力してください。"
            Case "TM13E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "利率を入力してください。"
            Case "TM13Q08"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM13E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "回数が重複しています。"
            Case "TM13E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力のクレジット会社と利率区分の組み合わせは、既に登録されています。"
            Case "TM13Q11"
                btntyp = MsgBoxStyle.OkCancel
                msg = "クレジット利率情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM13E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため、登録に失敗しました。"
            Case "TM13E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で更新中のため、処理に失敗しました。"
            Case "TM14E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除期間を入力してください。"
            Case "TM14Q01"
                btntyp = MsgBoxStyle.YesNo
                msg = "見積情報を削除してもよろしいですか？"
            Case "TM14E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除期間のFromとToの指定に誤りがあります。"
            Case "TM14I03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除期限が設定されていません。環境設定で設定してください。"
            Case "TM14Q04"
                btntyp = MsgBoxStyle.YesNo
                msg = "本当に削除してもよろしいですか？"
            Case "TM14I05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "次の件数分、データを削除しました。& 製品商談情報:#& 修理商談情報:#& 実績集計結果情報:#"
            Case "TM14I06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースを大幅に操作しました。今後の為にバックアップを取得する事をお勧めします。"
            Case "TM14E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "管理年月が設定されていません。実績管理にて管理年月を設定してください。"
            Case "TM14E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除期間は、管理年月の25ヶ月前より未来を設定することはできません。"
            Case "TM14E09"
                btntyp = MsgBoxStyle.YesNo
                msg = "一度削除すると、復旧する事が出来なくなります。　事前にバックアップを取得しましたか？"
            Case "TM15Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理明細作業区分情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM15E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "作業区分記号を入力してください。"
            Case "TM15E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "作業内容を入力してください。"
            Case "TM15E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM16Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自賠責保険情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM16E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険区分名を入力してください。"
            Case "TM16E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM16E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険期間を入力してください。"
            Case "TM16E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険料を入力してください。"
            Case "TM16E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "排気量が指定されていません。"
            Case "TM16Q07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM16E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "排気量の範囲が重複しています。"
            Case "TM16E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "保険期間が重複しています。"
            Case "TM16Q09"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自賠責保険料情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM16E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "排気量のFromとToの指定に誤りがあります。"
            Case "TM17Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "職業情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM17E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "職業名を入力してください。"
            Case "TM17E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM17Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM18Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "免許種別情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM18E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "免許種別を入力してください。"
            Case "TM18E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM19Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "趣味情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM19E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "趣味を入力してください。"
            Case "TM19E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM19Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM20E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "個人その他項目名を入力してください。"
            Case "TM20E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "個人その他項目内容を入力してください。"
            Case "TM20E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "個人その他項目内容表示順を入力してください。"
            Case "TM20E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "法人その他項目名を入力してください。"
            Case "TM20E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "法人その他項目内容を入力してください。"
            Case "TM20E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "法人その他項目内容表示順を入力してください。"
            Case "TM20E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両その他項目名を入力してください。"
            Case "TM20E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両その他項目内容を入力してください。"
            Case "TM20E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両その他項目内容表示順を入力してください。"
            Case "TM20Q10"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM20Q11"
                btntyp = MsgBoxStyle.OkCancel
                msg = "お客様その他項目情報を登録します。よろしいですか？"
            Case "TM21E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "項目名を入力してください。"
            Case "TM21E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "項目内容を入力してください。"
            Case "TM21E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM21Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM21Q06"
                btntyp = MsgBoxStyle.OkCancel
                msg = "登録書類出力項目情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM22Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自店カテゴリ情報を登録します。よろしいですか？"
            Case "TM22E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自店カテゴリを入力してください。"
            Case "TM22E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM23Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "登録地区情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM23E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録地区を入力してください。"
            Case "TM23E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM24Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "商品区分情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM24E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分を入力してください。"
            Case "TM24E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM25Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自動車種別情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM25E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自動車種別を入力してください。"
            Case "TM25E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM26Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "特殊車用途情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM26E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "特殊車用途を入力してください。"
            Case "TM26E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM27Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自賠区分情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM27E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自賠区分を入力してください。"
            Case "TM27E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM28Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "修理内容情報を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM28E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理内容を入力してください。"
            Case "TM28E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM28Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
            Case "TM29E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品コードを入力してください。"
            Case "TM29E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分を選択してください。"
            Case "TM29E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "メーカーを選択してください。"
            Case "TM29E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自店カテゴリを選択してください。"
            Case "TM29E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "機種を入力してください。"
            Case "TM29E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "タイプを入力してください。"
            Case "TM29E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カラーを入力してください。"
            Case "TM29E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式を入力してください。"
            Case "TM29E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "社内機種を入力してください。"
            Case "TM29E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "社内タイプを入力してください。"
            Case "TM29E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "HES名を入力してください。"
            Case "TM29E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーHEADを入力してください。"
            Case "TM29E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "エンジンナンバーHEADを入力してください。"
            Case "TM29E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "排気量を入力してください。"
            Case "TM29E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "標準小売価格を入力してください。"
            Case "TM29E17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "基本仕切価格を入力してください。"
            Case "TM29E18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定された商品コードは、商品マスタ上に存在しません。"
            Case "TM29E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "同一の商品が、既に商品マスタ上に存在します。"
            Case "TM29Q20"
                btntyp = MsgBoxStyle.YesNo
                msg = "画面の内容が変更されています。処理を続行しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM29E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "新規データの追加は追加ボタンをクリックしてください。"
            Case "TM29E22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除データを選択してください。"
            Case "TM29E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自動登録のデータは削除できません。"
            Case "TM29Q24"
                btntyp = MsgBoxStyle.OkCancel
                msg = "商品情報を削除します。よろしいですか？"
            Case "TM29Q25"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力データをクリアします。よろしいですか？"
            Case "TM29Q26"
                btntyp = MsgBoxStyle.OkCancel
                msg = "自動登録された商品情報を削除します。よろしいですか？"
            Case "TM29E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "TM29E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "TM29E29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "TM29E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "TM30E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#"
            Case "TM31I01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#&#"
            Case "TM31E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#を入力してください。"
            Case "TM31Q03"
                btntyp = MsgBoxStyle.OkCancel
                msg = "バックアップ処理を実行した後、住所（市区郡町村）情報を更新します。&実行してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
            Case "TM32Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "e-JIBAI接続設定を登録します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TM32E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接続先名を入力してください。"
            Case "TM32E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "接続先ＵＲＬを入力してください。"
            Case "TM32E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "表示順を入力してください。"
            Case "TM32Q05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択されたレコードを削除します。よろしいですか？"
                '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
                '**** << 2009/01/27 YUKUTA-EDIT-START (VER 5.00) >> ****
            Case "TM33E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイル名を入力してください。"
            Case "TM33E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "出力対象年月日が入力されていません。"
            Case "TM33E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "出力対象データが存在しません。"
            Case "TM33E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルを作成できません。"
            Case "TM33E05"
                btntyp = MsgBoxStyle.OkCancel
                msg = "ファイルを上書きしますか。"
            Case "TM33E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "APE連携ファイルの出力先が設定されていません。環境設定にて設定してください。"
            Case "TM33I07"
                btntyp = MsgBoxStyle.YesNo
                msg = "APE連携ファイルを出力しました。フォルダを開きますか？"
                '**** << 2009/01/27 YUKUTA-EDIT-E N D (VER 5.00) >> ****
            Case "TR01Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "登録書類を印刷します。よろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "TR01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "電話番号は数値とハイフンのみ入力可能です。"
            Case "TR01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "システム設定が起動中です。登録書類発行画面を表示できません。"
            Case "TR01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#は全角１５文字以内です。"
            Case "UK00E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#は月次締上された日付を指定できません。日付を修正してください。"
            Case "UK00E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末で処理中です。もう一度登録を行ってください。"
            Case "UK00E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上された情報は選択できません。"
            Case "UK00E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "金額が有効桁数を超えています。"
            Case "UK01Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入金情報を登録します。よろしいですか？"
            Case "UK01Q02"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入金情報を削除します。よろしいですか？"
            Case "UK01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定されたお客様コードはデータベースに存在しません。"
            Case "UK01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様選択ボタンで検索するお客様を選択してください。"
            Case "UK01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入金額を入力してください。"
            Case "UK01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金充当額が前受金残高を超えています。前受金充当額を修正してください。"
            Case "UK01Q07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入金合計が売掛金合計を超えています。登録してもよろしいですか？"
            Case "UK01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "回収日を入力してください。"
            Case "UK01I09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録が完了しました。"
            Case "UK01E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他端末により更新されました。売掛金情報を再表示します。"
            Case "UK01E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除が完了しました。"
            Case "UK01Q12"
                btntyp = MsgBoxStyle.OkCancel
                msg = "他端末によりこのお客様の入金処理が行われました。登録してもよろしいですか？"
            Case "UK01E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "回収日に未来日は指定できません。"
            Case "UK01E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "日付を入力してください。"
            Case "UK01E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入金削除日に回収日より過去の日付は指定できません。"
            Case "UK01E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入金削除日に未来日は指定できません。"
            Case "UK01I17"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#までの請求書は発行済です。再発行する場合は、請求一覧照会画面から再発行してください。"
            Case "UK01E18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された領収書番号は既に発行済みです。&領収書番号を入力しなおしてください｡ "
            Case "UK11E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "クイックサービス売上情報を選択することはできません。"
            Case "UK11E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月次締上げされたデータは選択できません。"
            Case "UK11E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除済みデータは選択できません。"
            Case "UK12Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "検索を行なってもよろしいですか？"
            Case "UK12E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "締め日は#～#の範囲で指定してください。"
            Case "UK12E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "締め日は１ヶ月の範囲内で指定してください。"
            Case "UK12E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書出力処理中に他端末より売上情報またはお客様情報が更新されました。&再度検索後、印刷を行なってください。"
            Case "UK12E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "締め日の範囲を指定してください。"
            Case "UK12I06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定期間内の請求書を既に発行しているお客様が存在します。そのお客様については、新たに請求書は発行しません。"
            Case "UK12Q07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "請求書に反映する売上／入金情報に、請求書発行済#の情報が含まれています。その請求書は無効にし、新たに請求書を作成してもよろしいですか？"
            Case "UK12E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "期間内に売上情報はありません。"
            Case "UK12E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "随時請求の場合は、売上日の順で連続した売上情報を選択してください。"
            Case "UK12E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金充当額が請求額を超えています。"
            Case "UK12E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金充当額が前受金残高を超えています。"
            Case "UK13E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書出力処理中に他端末より売上情報またはお客様情報が更新されました。&再度検索後、印刷を行なってください。"
            Case "UK13E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "請求書発行対象外のお客様です。"
            Case "UK13E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ご請求金額がありません。"
            Case "UK14E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "現在前受金情報はありません。"
            Case "UK14E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金情報は１件も登録されていません。"
            Case "UK14E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "対象の年月を入力してください。"
            Case "UK14E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "未来の年月は指定できません。"
            Case "UK15Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "前受金情報を削除します。よろしいですか？"
            Case "UK15E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "払出金額は削除できません。&入金処理画面でマイナスの充当額を投入してください。"
            Case "UK15E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金情報が更新されています。前受金情報を確認してください。"
            Case "UK15Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "前受金情報を登録します。よろしいですか？"
            Case "UK15E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除済みデータは削除できません。"
            Case "UK15E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "受取日を入力してください。"
            Case "UK15E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "今回前受金額を入力してください。"
            Case "UK15E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金明細情報が存在しません。"
            Case "UK15E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "最終受取日以前のデータは登録はできません。"
            Case "UK15E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金残高がマイナスとなるため登録できません。"
            Case "UK15I11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "登録が完了しました。"
            Case "UK15I12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除が完了しました。"
            Case "UK15E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "最新の前受金データしか削除できません。"
            Case "UK15E14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金削除日に受取日より過去の日付は指定できません。"
            Case "UK15E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "前受金削除日に未来日は指定できません。"
            Case "UK15E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "受取日に未来日は指定できません。"
            Case "UK19Q01"
                btntyp = MsgBoxStyle.OkCancel
                msg = "請求書情報を削除します。よろしいですか？"
            Case "UK20E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分を入力してください。"
            Case "UK20E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "メーカーを入力してください。"
            Case "UK20E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種を入力してください。"
            Case "UK20E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自店カテゴリを入力してください。"
            Case "UK20E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入価格を入力してください。"
            Case "UK20E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "UK20Q07"
                btntyp = MsgBoxStyle.OkCancel
                msg = "下取車情報を登録します。よろしいですか？"
            Case "UK20E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入先を入力してください。"
            Case "UK20Q08"
                btntyp = MsgBoxStyle.OkCancel
                msg = "仕入情報を削除します。よろしいですか？"
            Case "UK20E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "UK20E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "タイプは全角１５文字以内です。"
            Case "UK20E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カラーは全角１５文字以内です。"
            Case "UK20E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "UK20I14"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取入荷が可能な車両は１件も存在しません。"
            Case "UK20E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入年月日を入力してください。"
            Case "UK20E17"
                btntyp = MsgBoxStyle.DefaultButton1
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                '            msg = "標準小売価格を入力してください。"
                msg = "標準小売価格(税抜)を入力してください。"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            Case "UK20E18"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車入荷情報の登録に失敗しました。&情報：#"
            Case "UK20E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この車両は既に在庫登録されているため、登録できません。"
            Case "UK20E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "タイプを入力してください。"
            Case "UK20E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カラーを入力してください。"
            Case "UK20E22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力の車両は車両情報に存在しています。買取は出来ません。"
            Case "UK20E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他のお客様が所有しています。&先の所有者を終了させてから仕入情報登録を行ってください。"
            Case "UK20E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両の下取りを行っている商談情報が存在しません。"
            Case "UK20E25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両の下取りを行っている商談情報が売上になっていません。"
            Case "UK20E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両を下取車とする商談が完了していません。"
            Case "UK20E27"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入庫年月日を入力してください。"
            Case "UK20E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に月締め済みの日付は指定できません。"
            Case "UK20E29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に未来日は指定できません。"
            Case "UK20E30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入年月日に入庫年月日より過去の日付は指定できません。"
            Case "UK20E31"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入区分を「買取」に変更してください。"
            Case "UK20E32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両は商談で下取車に指定されている車両です。"
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
            Case "UK20E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の仕入日は、その下取車を設定した商談の成約日より前の日付は設定できません。"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
            Case "UK21E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "実績管理で管理年月を設定してください。"
            Case "ZK01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品区分を入力してください。"
            Case "ZK01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入先を入力してください。"
            Case "ZK01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入年月日を入力してください。"
            Case "ZK01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "メーカーを入力してください。"
            Case "ZK01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "自店カテゴリを入力してください。"
            Case "ZK01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種を入力してください。"
            Case "ZK01E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "ZK01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "ZK01E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "ZK01E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "ZK01E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "フレームナンバーを入力してください。"
            Case "ZK01E13"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入価格を入力してください。"
            Case "ZK01E14"
                btntyp = MsgBoxStyle.DefaultButton1
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
                '            msg = "標準小売価格を入力してください。"
                msg = "標準小売価格(税抜)を入力してください。"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目a1：消費税個別総額表示対応） >>********
            Case "ZK01E15"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入情報の登録に失敗しました。&情報：#"
            Case "ZK01Q16"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#を登録します。よろしいですか？"
            Case "ZK01Q17"
                btntyp = MsgBoxStyle.OkCancel
                msg = "仕入情報を修正登録します。よろしいですか？"
            Case "ZK01Q18"
                btntyp = MsgBoxStyle.YesNo
                msg = "仕入情報を登録しました。同じ商品を続けて登録しますか？"
            Case "ZK01Q19"
                btntyp = MsgBoxStyle.OkCancel
                msg = "この車両は所有されています。所有を終了させ、在庫として登録します。よろしいですか？"
            Case "ZK01I20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入情報は登録されませんでした。"
            Case "ZK01E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この車両は既に在庫登録されているため、登録できません。"
            Case "ZK01Q22"
                btntyp = MsgBoxStyle.OkCancel
                msg = "仕入情報を削除します。よろしいですか？"
            Case "ZK01E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入情報の削除に失敗しました。&情報：#"
            Case "ZK01Q24"
                btntyp = MsgBoxStyle.OkCancel
                msg = "新規画面を表示します。よろしいですか？"
            Case "ZK01I25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締め処理後のデータの為、データの修正、削除はできません。"
            Case "ZK01I26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "売上済みデータの為、車両に関する情報の修正、データの削除はできません。"
            Case "ZK01E28"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入情報を修正登録してください。"
            Case "ZK01E29"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品原価が１億円以上になりました。&１億円以内になるように入力してください。"
            Case "ZK01I30"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "成約中のデータの為、車両に関する情報の修正、データの削除はできません。"
            Case "ZK01Q31"
                btntyp = MsgBoxStyle.OkCancel
                msg = "入力の商品情報は、商品情報マスタに存在しません。&この商品の情報を商品情報マスタに登録しますか？"
                DefaultBtn = MsgBoxStyle.DefaultButton1
            Case "ZK01E32"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "タイプを入力してください。"
            Case "ZK01E33"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "カラーを入力してください。"
            Case "ZK01E34"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力の車両は車両情報に存在しています。買取は出来ません。"
            Case "ZK01E35"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "他のお客様が所有しています。&先の所有者を終了させてから仕入情報登録を行ってください。"
            Case "ZK01E36"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両の下取りを行っている商談情報が存在しません。"
            Case "ZK01E37"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両の下取りを行っている商談情報が売上になっていません。"
            Case "ZK01E38"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除年月日を入力してください。"
            Case "ZK01E39"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に月締め済みの日付は指定できません。"
            Case "ZK01E40"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "#に未来日は指定できません。"
            Case "ZK01E41"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車両の取消は行えません。"
            Case "ZK01E42"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両を下取車とする商談が完了していません。"
            Case "ZK01E43"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入庫年月日を入力してください。"
            Case "ZK01E44"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入年月日に入庫年月日より過去の日付は指定できません。"
            Case "ZK01E45"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入区分を「買取」に変更してください。"
            Case "ZK01E46"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除年月日に#より過去の日付は指定できません。"
            Case "ZK01E47"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "この車両は加修済みのため削除できません。&先に加修登録画面から加修費の削除、又は相殺を行ってください。"
            Case "ZK01E48"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された車両は商談で下取車に指定されている車両です。"
            Case "ZK01Q49"
                btntyp = MsgBoxStyle.OkCancel
                msg = "#に０円が設定されています。続行してよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton2
            Case "ZK01Q50"
                btntyp = MsgBoxStyle.YesNo
                msg = "入力の機種は商品情報マスタに存在しません。このまま入力し、商品情報マスタに追加しますか？ &（ホンダ新製品はWEBから追加商品情報の取り込みを実施後、入荷処理してください。）"
                DefaultBtn = MsgBoxStyle.DefaultButton2
            Case "ZK01Q51"
                btntyp = MsgBoxStyle.YesNo
                msg = "入力の#で商品情報マスタの#を更新します。よろしいですか？"
            Case "ZK01E52"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "お客様名を入力してください。"
            Case "ZK01Q53"
                btntyp = MsgBoxStyle.OkCancel
                msg = "仕入対象の車両は選択されたお客様の保有車ではありません。&このまま仕入登録してもよろしいですか？"
                DefaultBtn = MsgBoxStyle.DefaultButton2
                '********<< 2004/12/28 SAGARA EDIT-START Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
            Case "ZK01E54"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "下取車の仕入日は、その下取車を設定した商談の成約日より前の日付は設定できません。"
                '********<< 2004/12/28 SAGARA EDIT-END   Ver4.0対応（調整項目21：下取車売上の日付ﾁｪｯｸ） >>********
            Case "ZK02E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫一覧表の印刷に失敗しました。"
            Case "ZK02E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "ZK02E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "ZK02E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "ZK02E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "ZK02Q06"
                btntyp = MsgBoxStyle.OkCancel
                msg = "在庫一覧表を印刷します。よろしいですか？"
            Case "ZK02E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "月締め後１ヶ月を経過した月の在庫検索は行えません。"
            Case "ZK02E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "成約中の車両は引当できません。"
            Case "ZK02E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "過去日指定では引当できません。"
            Case "ZK02E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫基準日に未来日は指定できません。"
            Case "ZK02E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "在庫を選択してください。"
            Case "ZK02I12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "選択した在庫には車両履歴がありません。"
            Case "ZK03Q04"
                btntyp = MsgBoxStyle.OkCancel
                msg = "加修実績集計表を印刷します。よろしいですか？"
            Case "ZK03E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修実績集計表の印刷に失敗しました。"
            Case "ZK04Q04"
                btntyp = MsgBoxStyle.YesNo
                msg = "仕入車両一覧表を印刷します。よろしいですか？"
            Case "ZK04E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入車両一覧表の印刷に失敗しました。"
            Case "ZK04E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "ZK04E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "ZK04E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "ZK04E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
            Case "ZK05E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "仕入車両情報を選択してください。"
            Case "ZK05E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "削除済みデータのため、選択できません。"
            Case "ZK05E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "ZK05E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "ZK05E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "ZK05E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"
                '/////追加 2005/01/07 高橋 Ver4.00 対応_S /////
            Case "ZK06E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "データベースアクセスに失敗しました。"
            Case "ZK06E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入力された検索条件に一致するデータは存在しません。"
            Case "ZK06E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "入出庫一覧表の印刷に失敗しました。"
                '/////追加 2005/01/07 高橋 Ver4.00 対応_E /////
            Case "ZK10E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細を入力してください。"
            Case "ZK10E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細の整備内容を入力してください。"
            Case "ZK10E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細の分類を入力してください。"
            Case "ZK10E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細の原価を入力してください。"
            Case "ZK10E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細の数量を入力してください。"
            Case "ZK10E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修明細の工賃を入力してください。"
            Case "ZK10E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "修理内容は全角３０文字以内です。"
            Case "ZK10Q11"
                btntyp = MsgBoxStyle.OkCancel
                msg = "新規登録画面を表示します。よろしいですか？"
            Case "ZK10E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修情報の登録に失敗しました。&情報：#"
            Case "ZK10Q13"
                btntyp = MsgBoxStyle.OkCancel
                msg = "加修情報を登録します。よろしいですか？"
            Case "ZK10Q14"
                btntyp = MsgBoxStyle.OkCancel
                msg = "加修情報を修正登録します。よろしいですか？"
            Case "ZK10Q15"
                btntyp = MsgBoxStyle.OkCancel
                msg = "加修情報を削除します。よろしいですか？"
            Case "ZK10E16"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修情報の削除に失敗しました。&情報：#"
            Case "ZK10Q17"
                btntyp = MsgBoxStyle.OkCancel
                msg = "選択された加修明細を削除します。よろしいですか？"
            Case "ZK10E19"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修の合計金額が１億円以上になりました。&１億円以内になるように入力してください。"
            Case "ZK10E20"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両に対する加修費が１億円以上になりました。&１億円以内になるように入力してください。"
            Case "ZK10E21"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "工賃入力時は、原価、数量は入力できません。"
            Case "ZK10E22"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品原価が１億円以上になりました。&１億円以内になるように入力してください。"
            Case "ZK10E23"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修日を入力してください。"
            Case "ZK10E24"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修日に月締め済みの日付は指定できません。"
            Case "ZK10E25"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修日に未来日は指定できません。"
            Case "ZK10E26"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修日に#より過去の日付は指定できません。"
            Case "ZK11E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "加修情報を選択してください。"
            Case "ZK21E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "車両情報を選択してください。"
            Case "ZK21E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品機種は全角１５文字以内です。"
            Case "ZK21E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品タイプは全角１５文字以内です。"
            Case "ZK21E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "商品カラーは全角１５文字以内です。"
            Case "ZK21E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "年式は全角４文字以内です。"

                '/////追加 2011/04/05 宇根 Ver5.00 対応_S /////

            Case "AP01E01"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "出力対象年月日が入力されていません。"
            Case "AP01E02"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "出力対象データが存在しません。"
            Case "AP01E03"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルを作成できません。"
            Case "AP01E04"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ファイルを上書きしますか？"
            Case "AP01E05"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "APE連携ファイルの出力先が設定されていません。環境設定にて設定してください。"
            Case "AP01E06"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "APE連携ファイルを出力しました。APE連携データ一覧表をご確認ください。"
            Case "AP01E07"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "指定された期間の全ての保有者情報にエラーが存在したため、APE連携ファイルは出力できません。"
            Case "AP01E08"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "抽出条件が多すぎます。条件を絞って下さい。"
            Case "AP01E09"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "未来日は指定できません。"
            Case "AP01E10"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "41日以上前は指定できません。"
            Case "AP01E11"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "終了日は開始日より後の日付を指定してください。"
                '2021/03/17 START
            Case "AP01E12"
                btntyp = MsgBoxStyle.DefaultButton1
                msg = "ＡＰＥ連携ファイルにエラーあるため、ファイル出力が行われませんでした。&詳細は下記に出力されたレポートをご確認ください。&&#"
                '2021/03/17 END
            Case Else
                getMessage = 2
                Err.Clear() 'エラーを初期化する
                Exit Function
        End Select

        getMessage = 0
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '   システムデータベースコネクション
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   vData           , I ,システムデータベースコネクション
    '履歴
    '   2001/10/05  鶴長
    '--------------------------------------
    Private ReadOnly Property objgetRes() As Object
        Get
            Dim asmCom As Assembly

            asmCom = Assembly.LoadFrom("hitosres.dll")
            '----- ｢リソース取得クラス｣インスタンス作成
            If gobjgetRes Is Nothing Then
                gobjgetRes = asmCom.CreateInstance("hitosres.clsZZ00_getRes")
                'gobjgetRes = CreateObject6("hitosres.clsZZ00_getRes")
            End If

            Return gobjgetRes

        End Get
    End Property

    '--------------------------------------
    '概要
    '   クラス作成時
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/05  鶴長
    '--------------------------------------
    Private Sub Class_Initialize_VB6()

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

    End Sub

    '--------------------------------------
    '概要
    '   クラス破棄時
    '担当者
    '   NTT-ITN 太田
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2001/10/05  鶴長
    '--------------------------------------
    Private Sub Class_Terminate_VB6()

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        '----- ｢リソース取得クラス｣インスタンス破棄
        If gobjgetRes IsNot Nothing Then
            gobjgetRes = Nothing
        End If

    End Sub

    '###############################################################################
    '関数名     :データ暗号化処理
    '関数内容   :引数に指定されたデータを暗号化する
    'パラメータ :InDat              IN      暗号化するデータ
    '戻り値     :暗号化された文字列
    '作成日付   :2001/02/07 松本    新規作成
    '修正履歴
    '###############################################################################
    Public Function Encode(ByVal ParamArray InDat() As Object) As String

        Dim Cnt As Integer
        Dim SerialString As String = ""
        Dim EncodeString As String = Join(InDat, "&")
        Dim RandomNum As Integer
        Dim SrlLen As Integer = Len6(GSERIALSTRING_CHAR)
        Dim ChrLen As Integer = -Int(-Math.Log(65535) / Math.Log(SrlLen))
        Dim ChrCde As Integer
        Dim ChkSum As Integer

        Randomize() '乱数を初期化する

        '######################
        '# 乱数のシード値算出 #
        '######################
        RandomNum = Int(Rnd() * SrlLen ^ 4)
        SerialString = gf10Base2nBase(RandomNum, 4)

        '######################
        '# データを暗号化する #
        '######################
        Cnt = Rnd(-RandomNum)
        For Cnt = 1 To Len6(EncodeString)
            ChrCde = Asc(Mid(EncodeString, Cnt, 1))

            If ChrCde < 0 Then ChrCde += 65536
            ChrCde = ChrCde + Int(Rnd() * SrlLen ^ ChrLen)
            If ChrCde >= SrlLen ^ ChrLen Then ChrCde -= SrlLen ^ ChrLen

            ChkSum += ChrCde

            SerialString &= gf10Base2nBase(ChrCde, ChrLen)
        Next

        SerialString &= VB.Right(gf10Base2nBase(ChkSum, 4), 4)

        Return SerialString

    End Function

    '###############################################################################
    '関数名     :データ復元処理
    '関数内容   :暗号化されたデータを復元する
    'パラメータ :Serial_Cde         IN      復元する暗号
    '           :InDat                  OUT 復元されたデータ
    '戻り値     :1つ目のデータ
    '作成日付   :2001/02/07 松本    新規作成
    '修正履歴
    '###############################################################################
    Public Function Decode(ByVal Serial_Cde As String, ByRef EncodeData As String) As Short
        ' TODO :	Public Function Decode(ByVal Serial_Cde As String, ByVal ParamArray EncodeData() As Object) As Short
        On Error GoTo gfDecodeSerialCde_Err

        Dim Cnt As Integer
        Dim SerialString As String = ""
        Dim EncodeString As String = ""
        Dim RandomNum As Integer = gfnBase210Base(Mid(Serial_Cde, 1, 4))
        Dim SrlLen As Integer = Len6(GSERIALSTRING_CHAR)
        Dim DatLen As Integer = Len6(Serial_Cde)
        Dim ChrLen As Integer = -Int(-Math.Log(65535) / Math.Log(SrlLen))
        Dim ChrCde As Integer
        Dim ChkSum As Integer
        Dim TempVar As Object = Nothing

        '######################
        '# 乱数のシード値取得 #
        '######################

        '####################
        '# データを復元する #
        '####################
        Cnt = Rnd(-RandomNum)
        For Cnt = 5 To Len6(Serial_Cde) - 4 Step ChrLen
            ChrCde = gfnBase210Base(Mid(Serial_Cde, Cnt, ChrLen))

            ChkSum += ChrCde

            ChrCde = ChrCde - Int(Rnd() * SrlLen ^ ChrLen)
            If ChrCde < 0 Then ChrCde += SrlLen ^ ChrLen
            If ChrCde > 32767 Then ChrCde -= 65536

            EncodeString &= Chr6(ChrCde)
        Next

        '######################
        '# チェックサムの検証 #
        '######################
        If VB.Right(Serial_Cde, 4) <> VB.Right(gf10Base2nBase(ChkSum, 4), 4) Then
            Return FAILURE
        End If

        ' MODIFIED esaki start
        EncodeData = EncodeString
        'TempVar = Split6(EncodeString, "&", -1, CompareMethod.Binary)
        'For Cnt = LBound6(TempVar) To UBound6(TempVar)
        '	On Error Resume Next
        '	EncodeData(Cnt) = TempVar(Cnt)
        '	On Error GoTo 0
        'Next
        ' MODIFIED esaki end

        Return SUCCESS

gfDecodeSerialCde_Err:

        Return FAILURE

    End Function

    '###############################################################################
    '関数名     :１０進→ｎ進
    '関数内容   :１０進数からｎ進数に変換する
    'パラメータ :InDat              IN      １０進
    '           :MaxLen             IN      ｎ進数時の桁数
    '戻り値     :ｎ進数
    '作成日付   :2001/02/07 松本    新規作成
    '修正履歴
    '###############################################################################
    Public Function gf10Base2nBase(ByVal InDat As Integer, Optional ByVal MaxLen As Integer = 0) As String

        Dim Cnt As Integer
        Dim OutDat As String = ""
        Dim Base As Integer = Len6(GSERIALSTRING_CHAR)

        Do While InDat > 0 Or Cnt < MaxLen
            Cnt += 1
            OutDat = Mid(GSERIALSTRING_CHAR, InDat Mod Base + 1, 1) & OutDat
            InDat = Int(InDat / Base)
        Loop

        Return OutDat

    End Function

    '###############################################################################
    '関数名     :ｎ進→１０進
    '関数内容   :ｎ進数から１０進数に変換する
    'パラメータ :InDat              IN      ｎ進
    '戻り値     :１０進数
    '作成日付   :2001/02/07 松本    新規作成
    '修正履歴
    '###############################################################################
    Public Function gfnBase210Base(ByVal InDat As String) As Integer

        Dim Cnt As Integer
        Dim OutDat As Integer
        Dim Base As Integer = Len6(GSERIALSTRING_CHAR)

        For Cnt = 1 To Len6(InDat)
            OutDat = OutDat * Base + InStr(1, GSERIALSTRING_CHAR, Mid(InDat, Cnt, 1), CompareMethod.Binary) - 1
        Next

        Return OutDat

    End Function

    '###############################################################################
    '関数名     :レジスト状態チェック
    '関数内容   :レジスト状態の有無をチェックする
    'パラメータ
    '戻り値     :0:エラー
    '           :1:STEP2
    '           :2:STEP1
    '           :3:レジスト未
    '作成日付   :2001/10/16 鶴長    新規作成
    '修正履歴   :2002/04/12 松本    Ver2.00対応
    '###############################################################################
    Public Function com_RegCheck(ByRef gdbsysconnection As ADODB.Connection) As Short

        On Error Resume Next

        Dim sTmp As String = Get_Key_Value("HITOS_REG_USER")
        Dim iTmp As Short
        Dim Work_String As String = ""
        Dim Work_Date As Date
        Dim Now_Date As Date
        Dim Rs As ADODB.RecordSet
        Dim gStore_Cd As String = ""

        com_RegCheck = 3 '戻り値：レジスト未

        '店舗コードをレジストリより取得
        If Len6(sTmp) = 0 Then '未登録
            Exit Function
        End If

        '店舗コードを複合化
        iTmp = Decode(sTmp, Work_String)
        If iTmp = FAILURE Then 'エラー
            Exit Function
        End If

        '店舗コードを店舗情報マスタより取得
        iTmp = com_makNewRecordset(gdbsysconnection, "SELECT store_cd FROM MTB_STOREINF", "", Rs)
        If iTmp <> 0 Then 'エラー
            Exit Function
        End If
        gStore_Cd = Rs.Fields("store_cd").Value
        Rs.Close()
        Rs = Nothing

        '店舗コードチェック
        If Work_String <> gStore_Cd Then '店舗コードが違う場合
            Exit Function
        End If

        '有効期間をレジストリより取得
        sTmp = Get_Key_Value("HITOS_REG_KEY")
        If Len6(sTmp) = 0 Then 'エラー
            Exit Function
        End If

        '有効期間を複合化
        iTmp = Decode(sTmp, Work_String)
        If iTmp = FAILURE Then 'エラー
            Exit Function
        End If

        '有効期間チェック
        If Work_String <> "HITOS_REGED" Then
            Work_Date = CDate6(Format6(Mid(Work_String, 1, 4) & "/" & Mid(Work_String, 5, 2) & "/" & Mid(Work_String, 7, 2), "YYYY/MM/DD"))
            If Err.Number <> 0 Then 'エラー
                Exit Function
            End If

            '2002/06/10 ↓変更 日立INS 松本 HIT2-0028により
            Now_Date = Today
            '2002/06/10 ↑変更 日立INS 松本 HIT2-0028により
            If Now_Date > Work_Date Then '期限切れ
                Exit Function
            End If
            '**** << 2007/03/14 ESAKI-EDIT-START (VER 4.10) >> ****
            '無期限レジストキー無効対応
        Else
            iTmp = Put_Key_Value("HITOS_REG_KEY", " ") 'レジストリの有効期間の値に空文字列を登録
            iTmp = Put_Key_Value("HITOS_REG_TYPE", " ") 'レジストリのキー種別の値に空文字列を登録
            iTmp = Put_Key_Value("HITOS_REG_USER", " ") 'レジストリの販売店コードの値に空文字列を登録
            Exit Function
            '**** << 2007/03/14 ESAKI-EDIT-E N D (VER 4.10) >> ****
        End If

        'キー種別をレジストリより取得
        sTmp = Get_Key_Value("HITOS_REG_TYPE")
        If Len6(sTmp) = 0 Then 'エラー
            Exit Function
        End If

        'キー種別を複合化
        iTmp = Decode(sTmp, Work_String)
        If iTmp = FAILURE Then 'エラー
            Exit Function
        End If

        'キー種別チェック
        Select Case VB.Left(Work_String, 1)
            Case "3" 'STEP1
                Return 2 '戻り値：STEP1

            Case "7" 'STEP2
                Return 1 '戻り値：STEP2

            Case Else
                Exit Function
        End Select

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '  無効請求書の有無チェック
    '担当者
    '  佐藤
    'パラメータ
    '　oDBConn          , I ,   ADODB.Connection
    '　sCstCd           , I ,   お客様コード
    '　dtRegDate        , I ,   登録日／削除日
    '　prHwnd           , I ,   フォームハンドル
    '　sChkStr          , O ,   無効になる請求書番号
    '　                         無効になる請求書がない場合は vbNullStringを返す
    '　prBuscd          , I ,   商談番号
    '　戻り値           , O ,   0: 成功
    '                           1: 対象データなし
    '                           2: ロックエラー
    '　                         3: その他エラー
    '履歴
    '  新規作成    2001/12/16
    '              2001/12/21　共通関数化（吉川）
    '---------------------------------------------------------------------------------------------------
    Public Function com_SeikyuCheck(ByRef oDBConn As ADODB.Connection, ByRef sCstCd As String, ByRef dtRegDate As Date, ByRef prHwnd As Integer, ByRef sChkStr As String, Optional ByRef prBuscd As String = "") As Short

        On Error Resume Next
        Err.Clear()

        '変数定義
        Dim nRet As Short
        Dim sSQL As String = ""
        Dim sSort As String = ""
        Dim rsTmp As ADODB.RecordSet
        Dim nRetButton As Short
        Dim sSeikyuNo As String = ""
        Dim wkReportFlg As String = ""
        Dim wkSeikyuNo As String = ""

        '----初期化処理-----
        com_SeikyuCheck = 0 '処理成功として初期化する

        '----商談番号がある場合の無効対象の請求書番号の取得----
        If prBuscd <> "" Then '商談番号ありの時
            sSQL = "SELECT bill_no , report_flg FROM TTB_BILLMNG " & "WHERE bill_no IN " & "(SELECT bill_no From TTB_BILLORDER WHERE bus_code ='" & prBuscd & "') " & "AND del_flg = 0"
            sSort = ""

            nRet = com_makNewRecordset(oDBConn, sSQL, sSort, rsTmp)

            'エラー処理
            Select Case nRet
                Case 1 '対象請求書がない場合は処理を抜ける
                    rsTmp = Nothing
                    Return 1
                Case 3 'システムエラー
                    rsTmp = Nothing
                    Return 3
            End Select

            wkReportFlg = rsTmp.Fields("report_flg").Value
            wkSeikyuNo = rsTmp.Fields("bill_no").Value

            '随時帳票の場合
            '単体帳票の場合は、再度チェックなし
            If wkReportFlg = "0" Then

                rsTmp = Nothing

                sSQL = "SELECT bill_no FROM TTB_BILLMNG " & "WHERE bill_no = '" & wkSeikyuNo & "' AND del_flg = 0 AND " & "#" & Format6(dtRegDate, "YYYY/MM/DD") & "# BETWEEN open_date AND close_date"
                sSort = ""

                nRet = com_makNewRecordset(oDBConn, sSQL, sSort, rsTmp)

                'エラー処理
                Select Case nRet
                    Case 1 '対象請求書がない場合は処理を抜ける
                        rsTmp = Nothing
                        Return 1
                    Case 3 'システムエラー
                        rsTmp = Nothing
                        Return 3
                End Select

            End If

            '----商談番号がない場合の無効対象請求書の取得-----
        Else

            sSQL = "SELECT bill_no FROM TTB_BILLMNG " & "WHERE cst_cd = '" & sCstCd & "' AND del_flg = 0 AND report_flg ='0' AND " & "#" & Format6(dtRegDate, "YYYY/MM/DD") & "# BETWEEN open_date AND close_date"
            sSort = ""

            nRet = com_makNewRecordset(oDBConn, sSQL, sSort, rsTmp)

            'エラー処理
            Select Case nRet
                Case 1 '対象請求書がない場合は処理を抜ける
                    rsTmp = Nothing
                    Return 1
                Case 3 'システムエラー
                    rsTmp = Nothing
                    Return 3
            End Select

        End If

        '----請求書番号の取得----
        '無効になる請求書番号の文字列を作成
        sChkStr = "" '表示用文字列の初期化
        sSeikyuNo = "" 'ＳＱＬ用文字列の初期化

        rsTmp.MoveFirst()

        Do Until rsTmp.EOF
            sChkStr = sChkStr & rsTmp.Fields("bill_no").Value & "," '表示用カンマ編集
            sSeikyuNo = sSeikyuNo & "'" & rsTmp.Fields("bill_no").Value & "'," 'ＳＱＬ用文字列カンマ編集
            rsTmp.MoveNext()
        Loop

        sChkStr = VB.Left(sChkStr, Len6(sChkStr) - 1) '最終カンマの削除
        sSeikyuNo = VB.Left(sSeikyuNo, Len6(sSeikyuNo) - 1) '最終カンマの削除

        'レコードセットの解放
        ' MODIFIED sugisawa 明示的にClose
        rsTmp.Close()
        rsTmp = Nothing

        '----対象請求書があった場合の警告メッセージを表示----
        nRet = com_showMessage("K000E40", prHwnd, nRetButton, sChkStr)

        '----請求書の無効化----
        '請求書の無効化（請求管理テーブル）
        sSQL = "UPDATE TTB_BILLMNG SET del_flg = -1 ,last_update = '" & Format6(Now, "YYYY/MM/DD hh:nn:ss") & "' " & "WHERE bill_no IN (" & sSeikyuNo & ")"
        sSort = ""

        nRet = com_makNewRecordset(oDBConn, sSQL, sSort, rsTmp)

        'エラー処理
        Select Case nRet
            Case 2 'ロックエラー
                rsTmp = Nothing
                Return 2
            Case 3 'システムエラー
                rsTmp = Nothing
                Return 3
        End Select

        'レコードセットの解放
        rsTmp = Nothing

        '請求書の無効化（売上管理テーブル）
        sSQL = "UPDATE TTB_SELLMNG SET dept_all = Null, dept_date = Null " & "WHERE dept_all IN (" & sSeikyuNo & ") AND cst_cd = '" & sCstCd & "'"
        sSort = ""

        nRet = com_makNewRecordset(oDBConn, sSQL, sSort, rsTmp)

        'エラー処理
        Select Case nRet
            Case 2 'ロックエラー
                rsTmp = Nothing
                Return 2
            Case 3 'システムエラー
                rsTmp = Nothing
                Return 3
        End Select

        rsTmp = Nothing
    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   システムデータベース及びImageディレクトリ配下のファイルを圧縮し指定されたディレクトリに保存する
    '担当者
    '   松本
    'パラメータ
    '　 戻り値          , O ,   0:成功
    '　                         1:ドライブエラー
    '                           2:排他エラー
    '                           3:空き容量不足
    '                           4:キャンセル
    '　                         9:その他エラー
    '履歴
    '   新規作成    2002/02/25  日立INS松本
    '---------------------------------------------------------------------------------------------------
    Public Function com_BackupDatabase(ByVal BackupDir As String, ByVal BackupFileName As String, ByVal DivType As Short, ByVal hWnd As Integer, Optional ByVal CheckNetwork As Boolean = False) As Short

        On Error Resume Next
        Err.Clear()

        Const BACKUP_DIV_DATAFILE As String = "BACKCHK.DAT"
        '分割時のデータファイル名
        Const FILE_ATTR As Short = FileAttribute.Normal + FileAttribute.ReadOnly + FileAttribute.Hidden + FileAttribute.System + FileAttribute.Archive

        Dim RetVal As Short '戻り値格納用
        Dim PshBtn As Short '押下ボタン格納用
        Dim Cnt As Short 'カウンタ
        Dim Flg As Boolean 'フラグ
        Dim FilePathSysMDB As String = "" 'ディレクトリ：システムデータベース
        Dim FilePathImage As String = "" 'ディレクトリ：イメージ
        Dim FilePathTemp As String = "" 'ディレクトリ：作業用
        Dim FilePathArchive As String = "" 'ディレクトリ：アーカイブ
        Dim FileName As String = "" 'ファイル名  ：汎用
        Dim FileNum As Short 'ファイル番号：汎用
        Dim FileCnt As Short 'ファイル数  ：汎用
        Dim SectorNum As Double 'セクタ数
        Dim SectorSize As Double 'セクタサイズ
        Dim FreeCluster As Double '空きクラスタ数
        Dim DriveSize As Double '空き容量

        '各ディレクトリを取得する
        'システムデータベースのディレクトリを取得
        RetVal = com_getEnvParam(PARAM_SYSMDB, FilePathSysMDB)
        If RetVal <> 0 Then 'エラー判定
            com_BackupDatabase = 9 'その他エラー
            Err.Clear()
            Exit Function
        End If

        'イメージディレクトリを取得
        FilePathImage = FilePathSysMDB & DR_NAME_IMG & "\"

        '作業用ディレクトリを取得
        If VB.Right(App6.Path, 1) = "\" Then
            FilePathTemp = App6.Path & DR_NAME_TMP & "\"
        Else
            FilePathTemp = App6.Path & "\" & DR_NAME_TMP & "\"
        End If

        'アーカイブディレクトリを取得
        If VB.Right(App6.Path, 1) = "\" Then
            FilePathArchive = App6.Path & DR_NAME_ARC & "\"
        Else
            FilePathArchive = App6.Path & "\" & DR_NAME_ARC & "\"
        End If

        '各ディレクトリのチェックを行う
        'システムデータベース格納ドライブの属性を取得する
        If CheckNetwork = True Then 'ネットワークドライブかどうかチェックする場合
            RetVal = com_getDriveAttr(FilePathSysMDB)
            Select Case RetVal 'エラー判定
                Case 1, 4 'ネットワークドライブの場合
                    '(x)ネットワーク上のデータベースは自動バックアップできません。&自動バックアップ操作をキャンセルしました。(OK)
                    RetVal = com_showMessage("MN02E05", hWnd, PshBtn)
                    com_BackupDatabase = 1 'ドライブエラー
                    Err.Clear()
                    Exit Function
            End Select
        End If

        'システムデータベースの排他処理
        If Len6(Dir6(FilePathSysMDB & VB.Left(DB_NAME_SYS, InStrRev(DB_NAME_SYS, ".", -1, CompareMethod.Binary)) & "ldb", FILE_ATTR)) <> 0 Then
            '(I)データベースが使用中です。&自動バックアップ操作をキャンセルしました。(OK)
            RetVal = com_showMessage("MN02I03", hWnd, PshBtn)
            com_BackupDatabase = 2 '排他エラー
            Err.Clear()
            Exit Function
        End If

        'Waitフォームを表示する
        With WaitForm
            Load6(WaitForm)
            .Label1(0).Caption = "バックアップ中です"
            .Label1(1).Caption = "しばらくお待ちください"
            .Show(VBRUN.FormShowConstants.vbModeless)
        End With
        Err.Clear()

        '各ディレクトリを用意する
        '作業用ディレクトリに存在するファイルを削除する
        Kill(FilePathTemp & "*.*")
        Kill(FilePathArchive & "*.*")
        Err.Clear() 'エラーを無視

        '作業用ディレクトリにバックアップ対象のファイルをコピーする
        'システムデータベースを作業用ディレクトリにコピーする
        DoEvents6()
        FileCopy(FilePathSysMDB & DB_NAME_SYS, FilePathTemp & DB_NAME_SYS)
        DoEvents6()
        If Err.Number <> 0 Then 'エラー判定
            Unload6(WaitForm)
            Kill(FilePathTemp & "*.*")
            Kill(FilePathArchive & "*.*")
            com_BackupDatabase = 9 'その他エラー
            Err.Clear()
            Exit Function
        End If

        'イメージディレクトリ配下のファイルを作業用ディレクトリにコピーする
        FileName = Dir6(FilePathImage & "*.*", FILE_ATTR)
        Do While Len6(FileName) <> 0
            DoEvents6()
            FileCopy(FilePathImage & FileName, FilePathTemp & FileName)
            DoEvents6()
            If Err.Number <> 0 Then 'エラー判定
                Unload6(WaitForm)
                Kill(FilePathTemp & "*.*")
                Kill(FilePathArchive & "*.*")
                com_BackupDatabase = 9 'その他エラー
                Err.Clear()
                Exit Function
            End If
            FileName = Dir6()
        Loop

        '作業用ディレクトリ配下のファイルをアーカイブディレクトリに圧縮して作成する
        RetVal = com_compArch(FilePathTemp & "*.*", FilePathArchive & BackupFileName, DivType, hWnd)
        If RetVal <> 0 Then 'エラー判定
            Unload6(WaitForm)
            Kill(FilePathTemp & "*.*")
            Kill(FilePathArchive & "*.*")
            com_BackupDatabase = 9 'その他エラー
            Err.Clear()
            Exit Function
        End If

        'バックアップ先ディレクトリを用意する
        Select Case DivType 'バックアップ先
            Case 0 'FD以外
                'バックアップ先ディレクトリの空き容量チェック
                RetVal = com_getDriveAttr(BackupDir, SectorNum, SectorSize, FreeCluster, DriveSize)
                If RetVal <> 1 Then '"\\"で始まるネットワーク以外の場合
                    If FileLen(FilePathArchive & BackupFileName) > DriveSize Then 'バックアップファイルが空き容量より大きい場合
                        Unload6(WaitForm)
                        '(x)ディスクの空き容量が不足しています。(OK)
                        RetVal = com_showMessage("KN03E10", hWnd, PshBtn)
                        Kill(FilePathTemp & "*.*")
                        Kill(FilePathArchive & "*.*")
                        com_BackupDatabase = 3 '空き容量不足
                        Err.Clear()
                        Exit Function
                    End If
                End If

                '同名ファイルの退避
                If Len6(Dir6(BackupDir & BackupFileName, FILE_ATTR)) <> 0 Then '既に同名のファイルが存在した場合
                    VB.Rename(BackupDir & BackupFileName, BackupDir & BackupFileName & ".bak") 'ファイル名を変更する
                    If Err.Number <> 0 Then 'エラー判定
                        Unload6(WaitForm)
                        VB.Rename(BackupDir & BackupFileName & ".bak", BackupDir & BackupFileName)
                        Kill(FilePathTemp & "*.*")
                        Kill(FilePathArchive & "*.*")
                        com_BackupDatabase = 9 'その他エラー
                        Err.Clear()
                        Exit Function
                    End If
                End If

                'バックアップ先ディレクトリに圧縮したファイルをコピーする
                DoEvents6()
                FileCopy(FilePathArchive & BackupFileName, BackupDir & BackupFileName)
                DoEvents6()
                If Err.Number <> 0 Then 'エラー判定
                    Unload6(WaitForm)
                    Kill(BackupDir & BackupFileName)
                    VB.Rename(BackupDir & BackupFileName & ".bak", BackupDir & BackupFileName)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '退避した同名ファイルの削除
                Kill(BackupDir & BackupFileName & ".bak")
                Err.Clear() 'エラーを無視

            Case 1, 2 'FD
                'FD用のデータファイルを作成する
                FileNum = FreeFile6()
                FileOpen6(FileNum, FilePathArchive & BACKUP_DIV_DATAFILE, OpenMode.Output, OpenAccess.Write, OpenShare.LockWrite, -1)
                FileCnt = 0
                FileName = Dir6(FilePathArchive & BackupFileName, FILE_ATTR)
                Do While Len6(FileName) <> 0
                    FilePrintLine6(FileNum, FileName & "," & Format6(FileDateTime6(FilePathArchive & FileName), "YYYYMMDD"))
                    FileCnt += 1
                    FileName = Dir6()
                Loop
                FileClose6(FileNum)
                If Err.Number <> 0 Then 'エラー判定
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                WaitForm.Visible = False
                '(I)バックアップファイルの保存には、空のフロッピーディスクが#枚必要です。1枚目のフロッピーディスクを挿入してＯＫを押してください。(OK,Cancel)
                RetVal = com_showMessage("KN03I11", hWnd, PshBtn, CStr(FileCnt))
                WaitForm.Visible = True
                If PshBtn = MsgBoxResult.Cancel Then 'キャンセルボタン押下時
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 4 'キャンセル
                    Err.Clear()
                    Exit Function
                End If

                'FDのチェックとバックアップ先ディレクトリに圧縮したファイルをコピーする
                For Cnt = 1 To FileCnt
                    Do While True 'FDチェックループ
                        'バックアップ先ディレクトリに圧縮したファイルをコピーする
                        RetVal = BackupDatabaseToFD(FilePathArchive & Replace(BackupFileName, "*", CStr(Cnt), 1, -1, CompareMethod.Binary), BackupDir & Replace(BackupFileName, "*", CStr(Cnt), 1, -1, CompareMethod.Binary), True, hWnd)
                        Select Case RetVal 'エラー判定
                            Case MsgBoxResult.Ok '正常時
                                Exit Do

                            Case MsgBoxResult.Cancel 'キャンセル時
                                Unload6(WaitForm)
                                Kill(FilePathTemp & "*.*")
                                Kill(FilePathArchive & "*.*")
                                com_BackupDatabase = 4 'キャンセル
                                Err.Clear()
                                Exit Function
                        End Select
                    Loop

                    If Cnt < FileCnt Then '最後のディスクではない場合
                        WaitForm.Visible = False
                        '(I)次のフロッピーディスクを挿入してＯＫを押してください。(OK,Cancel)
                        RetVal = com_showMessage("KN03I12", hWnd, PshBtn)
                        WaitForm.Visible = True
                        If PshBtn = MsgBoxResult.Cancel Then
                            Unload6(WaitForm)
                            Kill(FilePathTemp & "*.*")
                            Kill(FilePathArchive & "*.*")
                            Return 4 'キャンセル
                        End If
                    End If
                Next

                'FDのチェックとバックアップ先ディレクトリにFD用のデータファイルをコピーする
                Do While True 'FDチェックループ
                    'バックアップ先ディレクトリにFD用のデータファイルをコピーする
                    RetVal = BackupDatabaseToFD(FilePathArchive & BACKUP_DIV_DATAFILE, BackupDir & BACKUP_DIV_DATAFILE, False, hWnd)
                    Select Case RetVal 'エラー判定
                        Case MsgBoxResult.Ok '正常時
                            Exit Do

                        Case MsgBoxResult.Cancel 'キャンセル時
                            Unload6(WaitForm)
                            Kill(FilePathTemp & "*.*")
                            Kill(FilePathArchive & "*.*")
                            com_BackupDatabase = 4 'キャンセル
                            Err.Clear()
                            Exit Function
                    End Select
                Loop
        End Select

        'レジストリにバックアップ情報を登録する
        Select Case DivType 'バックアップ先
            Case 0 'FD以外
                '前回バックアップフルパス
                RetVal = Put_Key_Value("PATH_BACKUPBEFORE", BackupDir & BackupFileName)
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップ分割数
                RetVal = Put_Key_Value("DIV_BACKUPBEFORE", "1")
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップファイル名
                RetVal = Put_Key_Value("FILE_BACKUPBEFORE", BackupFileName)
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップ日
                RetVal = Put_Key_Value("DATE_BACKUPBEFORE", Format6(FileDateTime6(BackupDir & BackupFileName), "YYYYMMDD"))
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

            Case 1, 2 'FD
                '前回バックアップフルパス
                RetVal = Put_Key_Value("PATH_BACKUPBEFORE", "")
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップ分割数
                RetVal = Put_Key_Value("DIV_BACKUPBEFORE", CStr(FileCnt))
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップファイル名
                RetVal = Put_Key_Value("FILE_BACKUPBEFORE", "")
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If

                '前回バックアップ日
                RetVal = Put_Key_Value("DATE_BACKUPBEFORE", Format6(FileDateTime6(BackupDir & BACKUP_DIV_DATAFILE), "YYYYMMDD"))
                If RetVal <> 0 Then
                    Unload6(WaitForm)
                    Kill(FilePathTemp & "*.*")
                    Kill(FilePathArchive & "*.*")
                    com_BackupDatabase = 9 'その他エラー
                    Err.Clear()
                    Exit Function
                End If
        End Select

        '各ディレクトリの後始末
        Unload6(WaitForm)
        Kill(FilePathTemp & "*.*") '作業用ディレクトリのクリア
        Kill(FilePathArchive & "*.*") 'アーカイブディレクトリのクリア
        Err.Clear() 'エラーを無視

        Return 0 '成功

    End Function

    '---------------------------------------------------------------------------------------------------
    '概要
    '   指定されたファイルをFDにコピーする
    '担当者
    '   松本
    'パラメータ
    '   Source          , I ,   コピー元ファイル名
    '   Destination     , I ,   コピー先ファイル名
    '   FormatFlg       , I ,   コピー先ディスク削除フラグ
    '   hWnd            , I ,   ウィンドウハンドル
    '　 戻り値          , O ,   vbOK    :正常終了
    '　                         vbCancel:キャンセル
    '                           vbRetry :再試行
    '履歴
    '   新規作成    2002/02/27  日立INS松本
    '---------------------------------------------------------------------------------------------------
    Private Function BackupDatabaseToFD(ByVal Source As String, ByVal Destination As String, ByVal FormatFlg As Boolean, ByVal hWnd As Integer) As Short

        On Error Resume Next
        Err.Clear()

        Const BACKUP_DIV_DATAFILE As String = "BACKCHK.DAT"
        '分割時のデータファイル名
        Const FILE_ATTR As Short = FileAttribute.Normal + FileAttribute.ReadOnly + FileAttribute.Hidden + FileAttribute.System + FileAttribute.Archive

        Dim RetVal As Short '戻り値格納用
        Dim PshBtn As Short '押下ボタン格納用
        Dim FileName As String = Mid(Destination, InStrRev(Destination, "\", -1, CompareMethod.Binary) + 1) 'ファイル名  ：汎用
        Dim FilePath As String = VB.Left(Destination, InStrRev(Destination, "\", -1, CompareMethod.Binary)) 'ディレクトリ：汎用

        'ドライブとディスクの物理チェック
        Err.Clear()
        Dir6(FilePath & "*.*", FILE_ATTR)
        Select Case Err.Number 'エラー判定
            Case 0 '正常時

            Case 52 'アクセスエラー
                WaitForm.Visible = False
                '(x)フロッピーディスクドライブの準備ができていません。(再試行,Cancel)
                RetVal = com_showMessage("KN03E08", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select

            Case Else 'その他エラー
                WaitForm.Visible = False
                '(x)フロッピーディスクがフォーマットされていないかフロッピーディスクドライブに異常があります。(再試行,Cancel)
                RetVal = com_showMessage("KN03E09", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select
        End Select

        'ディスクの論理チェック
        If FormatFlg = True Then
            '過去のバックアップに使用したディスクの場合
            If Len6(Dir6(Destination, FILE_ATTR)) <> 0 Or Len6(Dir6(FilePath & BACKUP_DIV_DATAFILE, FILE_ATTR)) <> 0 Then
                WaitForm.Visible = False
                '(?)指定されたファイルはすでに存在します。&上書きしてよろしいですか？(はい,いいえ,Cancel)
                RetVal = com_showMessage("KN03Q05", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.No 'いいえボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select

                'ファイルが存在する場合
            ElseIf Len6(Dir6(FilePath & "*.*", FILE_ATTR)) <> 0 Then
                WaitForm.Visible = False
                '(?)バックアップファイルの保存には、空のフロッピーディスクが必要です。&フロッピーディスクを入れ換えてください。(再試行,Cancel)
                RetVal = com_showMessage("KN03E06", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select
            End If
        End If

        'バックアップ先ディレクトリのクリア
        If FormatFlg = True Then
            Kill(FilePath & "*.*")
            Err.Clear() 'エラーを無視
        End If

        'SourceをDestinationにコピーする
        DoEvents6()
        FileCopy(Source, Destination)
        DoEvents6()
        Select Case Err.Number 'エラー判定
            Case 0 '正常時

            Case 61 '空き容量不足の場合
                WaitForm.Visible = False
                '(x)ディスクの空き容量が不足しています。&次のフロッピーディスクを挿入して再試行を押してください。(再試行,Cancel)
                RetVal = com_showMessage("KN03E16", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select

            Case 68, 70, 71 '書き込み不可時
                WaitForm.Visible = False
                '(x)フロッピーディスクがライトプロテクトされています。(再試行,Cancel)
                RetVal = com_showMessage("KN03E07", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select

            Case Else 'その他エラー時
                WaitForm.Visible = False
                '(x)フロッピーディスクがフォーマットされていないかフロッピーディスクドライブに異常があります。(再試行,Cancel)
                RetVal = com_showMessage("KN03E09", hWnd, PshBtn)
                WaitForm.Visible = True
                Select Case PshBtn
                    Case MsgBoxResult.Retry '再試行ボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Retry '再試行
                        Err.Clear()
                        Exit Function

                    Case MsgBoxResult.Cancel 'キャンセルボタン押下時
                        BackupDatabaseToFD = MsgBoxResult.Cancel 'キャンセル
                        Err.Clear()
                        Exit Function
                End Select
        End Select

        BackupDatabaseToFD = MsgBoxResult.Ok 'OK

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '   登録番号（地区）追加
    '   各登録系業務にて手入力された登録番号（地区）が存在しない場合、
    '   登録番号（地区）をマスタに追加します。
    '   表示順は「9999」とする。
    '担当者
    '   江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '　 oDBConn         , I , ADODB.Connection
    '   RgtArea         , I , 登録番号（地区）のコンボボックスオブジェクト
    '   戻り値          , O , 処理結果(GRETVAL_OK:成功　GRETVAL_NG:失敗　GRETVAL_CANCEL:キャンセル)
    '履歴
    '   2004/01/08   新規作成
    '--------------------------------------
    Public Function com_setRgtArea(ByRef oDBConn As ADODB.Connection, ByRef objRgtArea As Object, ByRef hWnd As Integer) As Short

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim strSql As String = "" 'SQL格納変数
        Dim objRec As ADODB.RecordSet 'レコードセット
        Dim nRet As Short '戻り値
        Dim nMaxCd As Short '登録地区コードの最大値
        Dim Getbtn As Short 'ボタン戻り値
        Dim ComboData As String = "" 'コンボボックス内容
        Dim n As Short 'カウンタ

        com_setRgtArea = GRETVAL_NG

        '登録地区登録の要否確認
        If Len6(objRgtArea.Text) = 0 Then
            Return GRETVAL_OK
        End If

        '登録地区マスタチェック
        nRet = ChkRegArea(oDBConn, objRgtArea.Text)
        Select Case nRet
            Case GRETVAL_OK
                Return GRETVAL_OK
            Case GRETVAL_NG
                nRet = com_showMessage("K000E34", hWnd, Getbtn, "com_setRgtArea")
                Exit Function
            Case GRETVAL_CHKERR
                nRet = com_showMessage("K000Q44", hWnd, Getbtn)
                If Getbtn = MsgBoxResult.Cancel Then
                    Return GRETVAL_CANCEL
                End If
        End Select

        '登録地区コードの最大値取得
        nRet = GetMaxCode(oDBConn, nMaxCd)
        If nRet = FAILURE Then
            nRet = com_showMessage("K000E34", hWnd, Getbtn, "com_setRgtArea")
            Exit Function
        End If

        'トランザクション開始
        oDBConn.BeginTrans()
        strSql = "SELECT * FROM MTB_RGTAREA"
        nRet = com_makNewRecordset(oDBConn, strSql, "", objRec)
        Select Case nRet
            Case 2, 3 'ロックエラーとか
                'エラー時ロールバック
                oDBConn.RollbackTrans()
                objRec = Nothing
                nRet = com_showMessage("K000E34", hWnd, Getbtn, "com_setRgtArea")
                Exit Function
        End Select
        'レコード追加
        With objRec
            .AddNew()
            .Fields("rgtarea_cd").Value = nMaxCd + 1
            .Fields("rgtarea").Value = objRgtArea.Text
            .Fields("dsp_num").Value = 9999
            .Fields("del_flg").Value = 0
            .Fields("last_update").Value = Now
            .Update()
        End With
        If Err.Number <> 0 Then
            'エラー時ロールバック
            oDBConn.RollbackTrans()
            objRec.Close()
            objRec = Nothing
            nRet = com_showMessage("K000E34", hWnd, Getbtn, "com_setRgtArea")
            Exit Function
        End If

        'コミット
        oDBConn.CommitTrans()
        'レコードセットの解放
        objRec.Close()
        objRec = Nothing

        '登録地区コンボ再設定
        ComboData = objRgtArea.Text '現在表示されている内容を変数に格納
        strSql = "SELECT rgtarea_cd,rgtarea from MTB_RGTAREA Where del_flg = 0 ORDER BY dsp_num, rgtarea"
        nRet = com_setComboData(oDBConn, strSql, objRgtArea, , True)
        If nRet <> 0 Or Err.Number <> 0 Then
            Exit Function
        End If
        If ComboData <> "" Then
            For n = 0 To objRgtArea.ListCount - 1 'もともとの表示内容が""でない場合は
                If objRgtArea.ItemText(n) = ComboData Then 'それを表示（削除されているものは空白）
                    objRgtArea.ListIndex = n
                    Exit For
                End If
            Next
        End If

        com_setRgtArea = GRETVAL_OK
        Err.Clear() 'エラーを初期化する

    End Function

    '--------------------------------------
    '概要
    '最大コード取得処理
    '担当者
    '江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '　 oDBConn         , I , ADODB.Connection
    '   strRgtArea      , I , 登録番号（地区）
    '   戻り値          , O , 処理結果(GRETVAL_OK:成功　GRETVAL_NG:失敗　GRETVAL_CHKERR:チェックエラー)
    '履歴
    '       新規作成    2004/01/16
    '--------------------------------------
    Private Function ChkRegArea(ByRef oDBConn As ADODB.Connection, ByRef strRgtArea As String) As Short

        Dim RetVal As Short
        Dim strSql As String = "SELECT * FROM MTB_RGTAREA WHERE rgtarea = '" & strRgtArea & "' AND del_flg = 0"
        Dim objRec As ADODB.RecordSet
        Dim i As Short

        ChkRegArea = GRETVAL_NG

        'テーブルオープン

        RetVal = com_makNewRecordset(oDBConn, strSql, "", objRec)
        If RetVal = 0 Then
            objRec.Close()
            objRec = Nothing
            Return GRETVAL_OK
        ElseIf RetVal = 1 Then
            objRec.Close()
            objRec = Nothing
            Return GRETVAL_CHKERR
        Else
            objRec = Nothing
            Exit Function
        End If

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    '登録番号(地区)存在チェック
    '担当者
    '江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '　 oDBConn         , I   , ADODB.Connection
    '　 nMaxCd          , I/O , 最大コード
    '   戻り値          , O   , 処理結果(SUCCESS:成功　FAILURE:失敗)
    '履歴
    '       新規作成    2004/01/08
    '--------------------------------------
    Private Function GetMaxCode(ByRef oDBConn As ADODB.Connection, ByRef nMaxCd As Short) As Short

        Dim RetVal As Short
        Dim strSql As String = "SELECT Max(rgtarea_cd) as max_data FROM MTB_RGTAREA"
        Dim objRec As ADODB.RecordSet

        GetMaxCode = FAILURE

        'テーブルオープン

        RetVal = com_makNewRecordset(oDBConn, strSql, "", objRec)
        If RetVal <> 0 Then
            objRec = Nothing
            Exit Function
        End If

        nMaxCd = IIf(CShort(IsNull6(objRec.Fields("max_data").Value)), 0, objRec.Fields("max_data").Value)

        'テーブルクローズ
        objRec.Close()
        objRec = Nothing

        GetMaxCode = SUCCESS
        Err.Clear()

    End Function

    '**** << 2004/01/08 NAGAI-EDIT-START (VER 3.00) >> ****
    '--------------------------------------
    '概要
    'WindowStateを取得する
    '担当者
    '永井裕一
    'ﾊﾟﾗﾒｰﾀ
    '　 strFromName     , I , 画面ＩＤ
    '                           ("SH01":製品商談)
    '                           ("SY01":修理商談)
    '                           ("BY01":クイック)
    '                           ("ZK01":仕入管理)
    '                           ("TR01":登録書類)
    '                           ("KJ01":お客様登録)
    '                           ("KJ02":お客様検索)
    '                           ("KJ07":保有車登録)
    '   戻り値          , O , WindowState プロパティ
    '                           (0:VbNormal)
    '                           (1:VbMinimized) ←発生しない
    '                           (2:VbMaximized)
    '履歴
    '       新規作成    2004/01/08
    '--------------------------------------
    Public Function com_GetWindowState(ByRef strFormName As String) As Short

        On Error Resume Next
        Err.Clear()

        Dim strRegKey As String = "WindowState_" & strFormName
        Dim strRetVal As String = Get_Key_Value(strRegKey)
        Dim intRetVal As Short

        com_GetWindowState = FormWindowState.Maximized '----- デフォルト値（最大）

        '----- レジストリキー編集
        '----- レジストリ値取得

        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////
        If IsNumeric6(strRetVal) = False Then '***** レジストリ値が設定されていない場合
            'modified yukuta start
            'If strFormName = "KJ01" Or strFormName = "KJ02" Then '----- お客様系画面の場合のみ
            intRetVal = FileAttribute.Normal '----- デフォルト値（通常）
            'Else
            '    intRetVal = FormWindowState.Maximized '----- デフォルト値（最大）
            'End If
            'modified yukuta end
        Else '***** レジストリ値が設定されている場合
            intRetVal = CShort(strRetVal) '----- string → integer
        End If
        '///// 2004/02/26 江崎 Ver3.00 性能改善対応_S/////

        If (intRetVal <> FileAttribute.Normal) And (intRetVal <> FormWindowState.Maximized) Then '***** レジストリ値が通常・最大ではない場合
            intRetVal = FormWindowState.Maximized '----- デフォルト値（最大）
        End If

        Return intRetVal '----- 戻り値設定

    End Function

    '--------------------------------------
    '概要
    'WindowStateを設定する
    '担当者
    '永井裕一
    'ﾊﾟﾗﾒｰﾀ
    '　 strFromName     , I , 画面ＩＤ
    '                           ("SH01":製品商談)
    '                           ("SY01":修理商談)
    '                           ("BY01":クイック)
    '                           ("ZK01":仕入管理)
    '                           ("TR01":登録書類)
    '                           ("KJ01":お客様登録)
    '                           ("KJ02":お客様検索)
    '                           ("KJ07":保有車登録)
    '   WindowState     , I , WindowState プロパティ
    '                           (0:VbNormal)
    '                           (1:VbMinimized)
    '                           (2:VbMaximized)
    '   戻り値          , O , 処理結果
    '                           (0:正常)
    '                           (1:異常)
    '履歴
    '       新規作成    2004/01/08
    '--------------------------------------
    Public Function com_PutWindowState(ByRef strFormName As String, ByRef WindowState As Short) As Short

        On Error Resume Next
        Err.Clear()

        Dim strRegKey As String = ""

        com_PutWindowState = 1 '----- デフォルト値（異常）

        If (WindowState <> FileAttribute.Normal) And (WindowState <> FormWindowState.Maximized) Then '***** WindowStateが通常・最大ではない場合
            WindowState = FormWindowState.Maximized '----- デフォルト値（最大）
        End If

        strRegKey = "WindowState_" & strFormName '----- レジストリキー編集
        Return Put_Key_Value(strRegKey, CStr(WindowState)) '----- レジストリ値設定

    End Function

    '**** << 2004/01/08 NAGAI-EDIT-E N D (VER 3.00) >> ****

    '/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_S /////
    '--------------------------------------
    '概要
    '保険会社共同ＧＷのＵＲＬ取得
    '担当者
    '江崎泰光
    'ﾊﾟﾗﾒｰﾀ
    '　 oDBConn         , I , ADODB.Connection
    '   strGW_cd        , I , ＧＷコード
    '   strGW_cd        , O , ＧＷ-ＵＲＬ
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function com_getGW_URL(ByVal oDBConn As ADODB.Connection, ByVal strGW_cd As String) As String

        Dim RetVal As Short
        Dim strSql As String = "SELECT * FROM MTB_CALGW WHERE gw_cd = " & strGW_cd & " AND del_flg = 0"
        Dim objRec As ADODB.RecordSet

        'テーブルオープン

        RetVal = com_makNewRecordset(oDBConn, strSql, "", objRec)
        If RetVal = 0 Then
            com_getGW_URL = objRec.Fields("gw_url").Value
            objRec.Close()
            objRec = Nothing
            Exit Function
        ElseIf RetVal = 1 Then
            com_getGW_URL = ""
            objRec.Close()
            objRec = Nothing
            Exit Function
        Else
            objRec = Nothing
            Exit Function
        End If

        Err.Clear()

    End Function

    '--------------------------------------
    '概要
    'e-JBIAI起動
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '   str_kick_mode   ,I      ,e-JIBAI起動モード
    '   str_URL         ,I      ,e-JIBAIのＵＲＬ（保険会社共同ＧＷ）
    '   str_ejibai      ,I      ,e-JIBAIのデータ構造体
    '   戻り値          , O     ,処理結果(SUCCESS:成功　FAILURE:失敗)
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function com_kick_eJIBAI(ByRef str_kick_mode As String, ByRef str_URL As String, ByRef str_Ejibai As str_EJIBAI_PARAM) As Short

        Dim PushBtn As Short '----- 押下ボタン番号
        Dim Ret As Short
        Dim blnRet As Boolean
        Dim eJIBAI_URL As String = ""

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        com_kick_eJIBAI = FAILURE

        'GWのURLが設定されていなかったら処理終了
        If str_URL = vbNullString Then
            'エラーメッセージ追加
            Ret = com_showMessage("K000E46", 0, PushBtn) '----- メッセージ表示
            Exit Function
        End If

        'URL編集
        eJIBAI_URL = make_URL(str_kick_mode, str_URL, str_Ejibai)
        'URL長がIEの仕様を超えたらエラー
        If System.Text.Encoding.Default.GetByteCount(eJIBAI_URL) > 2083 Then
            Ret = com_showMessage("K000E48", 0, PushBtn) '----- メッセージ表示
            Exit Function
        End If

        'IEが立ち上がっているかチェック
        '立ち上がっていない場合はVBから起動
        If IE_check() = True Then
            blnRet = IE_open(eJIBAI_URL)
            Return SUCCESS
        Else
            'e-JIBAIの窓があったらエラー
            Ret = com_showMessage("K000E47", 0, PushBtn) '----- メッセージ表示
            Exit Function
        End If

    End Function

    '--------------------------------------
    '概要
    'e-JIBAIのURL編集
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '   str_kick_mode   ,I      ,e-JIBAI起動モード
    '   str_URL         ,I      ,e-JIBAIのＵＲＬ（保険会社共同ＧＷ）
    '   str_ejibai      ,I      ,e-JIBAIのデータ構造体
    '   戻り値          , O     ,編集されたＵＲＬ
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function make_URL(ByRef str_kick_mode As String, ByRef str_URL As String, ByRef str_Ejibai As str_EJIBAI_PARAM) As String

        Dim strTmp As String = ""
        Dim tmp_tel() As String
        Dim tmp_cstnm As String = ""
        Dim tmp_cstkn As String = ""

        On Error Resume Next 'エラーを抑止
        Err.Clear() 'エラーをクリア

        'e-JIBAI起動モードで処理分岐
        'e-JIBAI総合メニュー起動
        If str_kick_mode = EJIBAI_MMENU Then
            strTmp = str_URL
            strTmp &= "?METHOD=GET"
            strTmp = strTmp & "&DTESYS_CD=" & EJIBAI_DTESYS_CD
            strTmp = strTmp & "&_ControlID="
            strTmp = strTmp & "&_PageID="
            strTmp = strTmp & "&_ActionID="
            strTmp = strTmp & "&Req_ID="
            'e-JIBAI前契約引き込み起動
        ElseIf str_kick_mode = EJIBAI_RDATA Then

            '電話番号分割
            If str_Ejibai.tel_no <> vbNullString Then
                tmp_tel = Split6(str_Ejibai.tel_no, "-", , CompareMethod.Binary)
            Else
                tmp_tel(0) = vbNullString
            End If

            'お客様名連結
            tmp_cstnm = StrConv6(str_Ejibai.cst_nm1 & "　" & str_Ejibai.cst_nm2, VBA.VbStrConv.vbWide)
            tmp_cstkn = StrConv6(str_Ejibai.cst_nmkn1 & " " & str_Ejibai.cst_nmkn2, VBA.VbStrConv.vbNarrow)

            With str_Ejibai
                strTmp = str_URL
                strTmp &= "?METHOD=GET"
                strTmp = strTmp & "&DTESYS_CD=" & EJIBAI_DTESYS_CD
                strTmp = strTmp & "&_ControlID=" & EJIBAI_CONTROLID
                strTmp = strTmp & "&_PageID=" & EJIBAI_PAGEID
                strTmp = strTmp & "&_ActionID=" & EJIBAI_ACTIONID
                strTmp = strTmp & "&Req_ID=" & EJIBAI_REQID
                strTmp = strTmp & "&HG_CD=00"
                strTmp = strTmp & "&CNO_BRK="
                strTmp = strTmp & "&CNO_KN=" & UrlEncode(VB.Left(StrConv6(.regkana, VBA.VbStrConv.vbWide), 1))
                strTmp = strTmp & "&CNO_NO=" & UrlEncode(VB.Left(.regno, 5))
                strTmp = strTmp & "&MKB=" & UrlEncode(.bsn_date)
                strTmp = strTmp & "&CARNO=" & UrlEncode(VB.Left(.f_head & "-" & .f_no, 30))
                strTmp = strTmp & "&KKN=" & UrlEncode(.cal_term)
                strTmp = strTmp & "&KKN_MDK=" & UrlEncode(.md_kbn)
                strTmp = strTmp & "&SMB=" & UrlEncode(.motlmt)
                strTmp = strTmp & "&PNO_1=" & UrlEncode(.zip_no_1)
                strTmp = strTmp & "&PNO_2=" & UrlEncode(.zip_no_2)
                strTmp = strTmp & "&KNJADD_1=" & UrlEncode(VB.Left(StrConv6(.add_1, VBA.VbStrConv.vbWide), 15))
                strTmp = strTmp & "&KNJADD_2=" & UrlEncode(VB.Left(StrConv6(.add_2, VBA.VbStrConv.vbWide), 15))
                strTmp = strTmp & "&KNJADD_3=" & UrlEncode(VB.Left(StrConv6(.add_3, VBA.VbStrConv.vbWide), 15))
                strTmp = strTmp & "&KNJSMI_1=" & UrlEncode(VB.Left(tmp_cstnm, 15))
                If Len6(tmp_cstnm) > 15 Then
                    strTmp = strTmp & "&KNJSMI_2=" & UrlEncode(Mid(tmp_cstnm, 16, 15))
                End If
                If Len6(tmp_cstnm) > 30 Then
                    strTmp = strTmp & "&KNJSMI_3=" & UrlEncode(Mid(tmp_cstnm, 31, 10))
                End If
                strTmp = strTmp & "&KNASMI_1=" & UrlEncode(VB.Left(tmp_cstkn, 33))
                If Len6(tmp_cstnm) > 15 Then
                    strTmp = strTmp & "&KNASMI_2=" & UrlEncode(Mid(tmp_cstkn, 34, 33))
                End If
                Select Case UBound6(tmp_tel)
                    Case 0
                        strTmp = strTmp & "&TEL_KNO=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel)), 5)) '   電話番号3
                    Case 1
                        strTmp = strTmp & "&TEL_SNK=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel) - 1), 4)) '   電話番号2
                        strTmp = strTmp & "&TEL_KNO=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel)), 5)) '   電話番号3
                    Case 2
                        strTmp = strTmp & "&TEL_SGK=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel) - 2), 6)) '   電話番号1
                        strTmp = strTmp & "&TEL_SNK=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel) - 1), 4)) '   電話番号2
                        strTmp = strTmp & "&TEL_KNO=" & UrlEncode(VB.Right(tmp_tel(UBound6(tmp_tel)), 5)) '   電話番号3
                End Select
                strTmp = strTmp & "&JDS_CD=" & UrlEncode(.car_cd)
            End With
        Else
            Exit Function
        End If

        Return strTmp

    End Function

    '--------------------------------------
    '概要
    'ブラウザ起動
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '　 URL       , I , 対象ＵＲＬ
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function IE_open(ByRef URL As String) As Object
        Dim objIE As Object = Nothing

        On Error Resume Next
        Err.Clear()

        'Screen6.MousePointer = VBRUN.MousePointerConstants.vbHourglass

        '2013/04/19 IE起動方法改善 start
        ''IE Create Object
        'objIE = CreateObject6("InternetExplorer.application")

        ''URLを表示
        'Call objIE.Navigate(URL)

        'Do While objIE.Busy
        'Loop

        ''Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault

        ''IE View
        'objIE.Visible = True

        'IE起動
        System.Diagnostics.Process.Start(URL)

        '2013/04/19 IE起動方法改善 end

    End Function

    '--------------------------------------
    '概要
    'e-JIBAIブラウザ起動チェック
    '担当者
    '江崎
    'ﾊﾟﾗﾒｰﾀ
    '　 HDR       , I , ウインドウタイトル
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function IE_check() As Boolean
        Dim eJIBAI_exist As Boolean
        Dim i As Short
        Dim Zcnt As Short

        On Error Resume Next
        Err.Clear()

        Zcnt = -1
        IE_check = False

        'IEの窓がない場合は、ExitSub
        If sw.Count = 0 Then
            Return True
        Else
            For i = 0 To sw.Count - 1
                ie = sw.Item(i)
                'e-JIBAIの窓があったらエラーを返す
                If Not ie Is Nothing Then
                    If InStr(1, ie.LocationURL, eJIBAI_HDR) <> 0 And VB.Left(ie.LocationURL, 5) = "https" Then
                        Exit Function
                    End If
                End If
            Next
        End If

        'e-JIBAIの窓がないのでチェックOK
        Return True

    End Function

    '--------------------------------------
    '概要
    'URLエンコード
    'ﾊﾟﾗﾒｰﾀ
    '　 strSource       , I , 変換対象文字列
    '履歴
    '       新規作成    2004/12/21
    '--------------------------------------
    Public Function UrlEncode(ByRef strSource As String) As String
		' MODIFIED sugisawa string length from UTF-8 to SHIFT-JIS
        Dim lngLength As Integer = System.Text.Encoding.GetEncoding("SHIFT-JIS").GetByteCount(strSource) '文字列のサイズ(S-JIS 変換後)を格納する
		Dim bytSource() As Byte 'ANSI/S-JIS に変換した文字列を格納するバイト型配列
		Dim strBuffer As String = "" 'URL エンコードされた文字列を一時格納するバッファ
		Dim bytSingle As Byte '配列から抜き出した 1 バイトを格納する
		Dim strSingleHex As String = "" '文字コードを 16 進化した文字列を格納する
		Dim lngReadCount As Integer 'bytSource 読み込み位置カウンタ
		Dim lngWriteCount As Integer 'strBuffer 書き込み位置カウンタ
		
		'ANSI/S-JIS 変換後のサイズを求める
		If Not CBool(lngLength) Then Exit Function '0 バイトの場合関数を抜ける
		ReDim bytSource(lngLength) 'ANSI/S-JIS 変換文字列を格納する領域を確保
        'modified yukuta
        bytSource = System.Text.Encoding.Default.GetBytes(strSource) 'ANSI/S-JIS に変換し bytSource に格納

		strBuffer = String6(lngLength * 3, ControlChars.NullChar) 'URL エンコード文字列一時格納バッファを確保
		strSingleHex = "%00" '16 進化した文字コードを格納するバッファを確保
		lngWriteCount = 1 '書き込みカウンタは 1 から開始
		
		Do '文字列の終端までループ
			bytSingle = bytSource(lngReadCount) '配列から 1 バイト抜く(毎回参照するより速い？)
			If ((bytSingle >= &H81) And (bytSingle <= &H9F)) Or ((bytSingle >= &HE0) And (bytSingle <= &HEF)) Then 'Shift-JIS 2 バイト文字と確認された場合
				Mid(strSingleHex, 2, 2) = Hex(bytSingle) '文字コードを 16 進数に変換(上位バイト)
				Mid(strBuffer, lngWriteCount, 3) = strSingleHex 'URL エンコードされた文字列をバッファに書き込む
				lngReadCount += 1 '読み込みカウンタをインクリメント
				lngWriteCount += 3 '書き込みカウンタを 3 増やす
				If lngReadCount = lngLength Then Exit Do '文字列の終端に達した場合、ループを抜ける
				bytSingle = bytSource(lngReadCount) '配列から 1 バイト抜く
				Mid(strSingleHex, 2, 2) = Hex(bytSingle) '文字コードを 16 進数に変換(下位バイト)
				Mid(strBuffer, lngWriteCount, 3) = strSingleHex 'URL エンコードされた文字列をバッファに書き込む
				lngReadCount += 1 '読み込みカウンタをインクリメント
				lngWriteCount += 3 '書き込みカウンタを 3 増やす
			ElseIf bytSingle = &H20 Then '半角スペース文字(" ")の場合
				Mid(strBuffer, lngWriteCount, 1) = "+" '"+" を代わりに書き込む
				lngReadCount += 1 '読み込みカウンタをインクリメント
				lngWriteCount += 1 '書き込みカウンタを 1 増やす
			ElseIf ((bytSingle >= &H40) And (bytSingle <= &H5A)) Or ((bytSingle >= &H61) And (bytSingle <= &H7A)) Or ((bytSingle >= &H30) And (bytSingle <= &H39)) Or (bytSingle = &H2A) Or (bytSingle = &H2D) Or (bytSingle = &H2E) Or (bytSingle = &H5F) Then '無変換文字であった場合
				Mid(strBuffer, lngWriteCount, 1) = Chr6(bytSingle) '文字コードを文字列に戻して書き込む(^^;
				lngReadCount += 1 '読み込みカウンタをインクリメント
				lngWriteCount += 1 '書き込みカウンタを 1 増やす
			Else 'その他の文字の場合
				If bytSingle <= &HF Then 'Hex$() の結果が 1 文字になる場合
					Mid(strSingleHex, 2, 1) = "0" '0 を先頭に付加
					Mid(strSingleHex, 3, 1) = Hex(bytSingle) '文字コードを 16 進数に変換
				Else '0 を付加する必要がない場合
					Mid(strSingleHex, 2, 2) = Hex(bytSingle) '文字コードを 16 進数に変換
				End If
				Mid(strBuffer, lngWriteCount, 3) = strSingleHex 'URL エンコードされた文字列をバッファに書き込む
				lngReadCount += 1 '読み込みカウンタをインクリメント
				lngWriteCount += 3 '書き込みカウンタを 3 増やす
			End If
		Loop Until lngReadCount = lngLength
		
		Erase6(bytSource) 'バイト型配列を消去
		
		If lngWriteCount > 1 Then 'バッファに文字列が書き込まれた場合
			Return VB.Left(strBuffer, lngWriteCount - 1) 'バッファの余分な部分を削り、戻り値とする
		End If
		
	End Function

	'/////追加 2004/12/21 江崎 Ver4.00 調整項目No.a5対応_E /////
	
	#Region "Constructor"
	
	'A public default constructor
	Public Sub New()
		Class_Initialize_VB6()
		' Add initialization code here
	End Sub
	
	#End Region

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Shared Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region
	
	Protected Overrides Sub Finalize()
		Try
			Dispose(False)
		Catch ex As Exception When VB6Config.IgnoreExceptionsInFinalizers
			' ignore errors that might be caused by the finalization of objects that are already finalized
		End Try
	End Sub
	
	Public Sub Dispose() Implements System.IDisposable.Dispose
		Dispose(True)
		GC.SuppressFinalize(Me)
	End Sub
	
	Protected Overridable Sub Dispose(ByVal disposing As Boolean)
				Class_Terminate_VB6()
	End Sub

	'/////追加 2011/03/02 二野宮 マイグレーション /////
	Public Function SetGridVB6VSFlex(ByRef grid As Object, _
	 ByVal recordSet As ADODB.RecordSet _
	) As Integer

		If grid Is Nothing OrElse recordSet Is Nothing Then
			Return 1 ' Nothing OBJECT
		End If
		Dim colCount As Integer = 0	'recordSet.DataTable.Columns().Count
		Dim rowCount As Integer = 0	'recordSet.DataTable.Rows().Count
        Dim fld As ADODB.Field
        Dim itmp As Integer
		' MODIFIED sugisawa 既存データの消去
        If TypeOf grid Is VSFLEX7_WPOCX.VB6VSFlexGrid Then
            itmp = CType(grid, VSFLEX7_WPOCX.VB6VSFlexGrid).FixedRows
            CType(grid, VSFLEX7_WPOCX.VB6VSFlexGrid).Clear()
            CType(grid, VSFLEX7_WPOCX.VB6VSFlexGrid).Rows = itmp
            CType(grid, VSFLEX7_WPOCX.VB6VSFlexGrid).FixedRows = itmp
            ' 2013/07/22 ADD C1FlexGrid START
        ElseIf TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then
            CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
            ' 2013/07/22 ADD C1FlexGrid END
            ' 2013/08/06 START
            itmp = CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Rows.Fixed
            CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Rows.Count = itmp
            CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Rows.Fixed = itmp
            ' 2013/08/06 END
        Else
            itmp = CType(grid, VSFLEX7L_WPOCX.VB6VSFlexGrid).FixedRows
            CType(grid, VSFLEX7L_WPOCX.VB6VSFlexGrid).Clear()
            CType(grid, VSFLEX7L_WPOCX.VB6VSFlexGrid).Rows = itmp
            CType(grid, VSFLEX7L_WPOCX.VB6VSFlexGrid).FixedRows = itmp
        End If
        If TypeOf grid Is VSFLEX7_WPOCX.VB6VSFlexGrid _
        OrElse TypeOf grid Is VSFLEX7L_WPOCX.VB6VSFlexGrid Then
            While Not recordSet.EOF
                If rowCount + grid.FixedRows >= grid.Rows Then
                    grid.AddItem(String.Empty)
                End If
                For Each fld In recordSet.Fields
                    grid.TextMatrix(rowCount + grid.FixedRows, colCount) = fld.Value.ToString()
                    colCount += 1
                Next
                colCount = 0
                rowCount += 1
                recordSet.MoveNext()
            End While
            ' 2013/07/23 ADD C1FlexGrid START
        ElseIf TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then
            Dim workGrid As C1.Win.C1FlexGrid.C1FlexGrid = grid
            recordSet.MoveFirst()
            While Not recordSet.EOF
                If rowCount + workGrid.Rows.Fixed >= workGrid.Rows.Count Then
                    workGrid.AddItem(String.Empty)
                End If
                For Each fld In recordSet.Fields
                    ' 2013/08/01 START
                    CType(workGrid, hitoscom.C1FlexGrid.OvrFlxGrd.OvrFlxGrd).TextMatrix(rowCount + workGrid.Rows.Fixed, colCount) = fld.Value
                    ' 2013/08/01 END
                    colCount += 1
                Next
                colCount = 0
                rowCount += 1
                recordSet.MoveNext()
            End While
            recordSet.MoveFirst()
            ' 2013/07/23 ADD C1FlexGrid END
        Else
            Return 2 ' UNKNOWN OBJECT
        End If
        Return 0
    End Function

    ' rowStart	選択範囲の最初の行番号
    ' colStart	選択範囲の最初の列番号
    ' rowEnd	選択範囲の最後の行番号
    ' colEnd	選択範囲の最後の行番号
    Public Shared Function SetGridCellRangeVB6VSFlex(ByRef grid As Object, ByVal data As String, ByVal rowStart As Integer, ByVal colStart As Integer, ByVal rowEnd As Integer, ByVal colEnd As Integer) As Integer
        If grid Is Nothing OrElse grid Is Nothing Then
            Return 1 ' Nothing GRID OBJECT
        End If
        ' 2013/07/23 ADD C1FlexGrid START
        If Not TypeOf grid Is VSFLEX7_WPOCX.VB6VSFlexGrid AndAlso Not TypeOf grid Is VSFLEX7L_WPOCX.VB6VSFlexGrid AndAlso Not TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then
            ' 2013/07/23 ADD C1FlexGrid END
            Return 2 ' Unknown GRID OBJECT
        End If
        Dim rowNum, colNum As Integer
        Dim dataArray As String() = Split(data, vbLf)
        Dim countOfCurrentData As Integer = 0

        For rowNum = rowStart To rowEnd
            For colNum = colStart To colEnd ' セパレータは何がいいんだろう。制御記号？
                ' 2013/07/23 ADD C1FlexGrid START
                If TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then
                    CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Item(rowNum, colNum) = dataArray(countOfCurrentData)
                Else
                    grid.TextMatrix(rowNum, colNum) = dataArray(countOfCurrentData)
                End If
                ' 2013/07/23 ADD C1FlexGrid END

                countOfCurrentData += 1
                If countOfCurrentData >= dataArray.Length Then
                    If rowNum = rowEnd AndAlso colNum = colEnd Then
                        Return 0
                    Else
                        Return 3 ' No Match data
                    End If
                End If
            Next
        Next
        Return 0
    End Function

    Public Shared Function GetGridCellRangeVB6VSFlex(ByRef grid As Object, ByVal rowStart As Integer, ByVal colStart As Integer, ByVal rowEnd As Integer, ByVal colEnd As Integer) As String
        If grid Is Nothing OrElse grid Is Nothing Then
            Err.Raise(Number:=vbObjectError + 1001, Source:="hitoscom.GetGridCellRangeVB6VSFlex")
            Return Nothing ' Nothing GRID OBJECT
        End If
        ' 2013/08/21 ADD C1FlexGrid START
        If Not TypeOf grid Is VSFLEX7_WPOCX.VB6VSFlexGrid AndAlso Not TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then '**************AndAlso Not TypeOf grid Is VSFLEX7L_WPOCX.VB6VSFlexGrid Then
            ' 2013/08/21 ADD C1FlexGrid END
            Err.Raise(Number:=vbObjectError + 1002, Source:="hitoscom.GetGridCellRangeVB6VSFlex")
            Return Nothing ' Unknown GRID OBJECT
        End If
        Dim rowNum, colNum As Integer
        Dim result As String = vbNullString 'String.Empty
        Dim cellData As String
        For rowNum = rowStart To rowEnd
            For colNum = colStart To colEnd ' セパレータは何がいいんだろう。制御記号？

                ' 2013/07/23 ADD C1FlexGrid START
                'If TypeOf grid Is C1.Win.C1FlexGrid.C1FlexGrid Then
                '    cellData = CType(grid, C1.Win.C1FlexGrid.C1FlexGrid).Item(rowNum, colNum).ToString
                'Else
                cellData = grid.TextMatrix(rowNum, colNum)
                'End If
                ' 2013/07/23 ADD C1FlexGrid END

                If result Is Nothing Then
                    result = If(cellData Is Nothing, "", cellData)
                Else
                    result &= vbLf & If(cellData Is Nothing, "", cellData)
                End If
            Next
        Next
        Return result
    End Function

    'modified yukuta start
    '--------------------------------------
    '概要
    'グラデーションボタンの作成（画面上部メニューボタン）
    'ﾊﾟﾗﾒｰﾀ
    '　 なし
    '履歴
    '       新規作成    2011/05/16
    '--------------------------------------
    Public Sub com_MakeMenuButton(ByVal btnMenuArray As Object)
        Dim bmp As New Bitmap(160, 100)
        Dim g As Graphics = Graphics.FromImage(bmp)
        Dim os As System.OperatingSystem = System.Environment.OSVersion

        ' グラデーション・ブラシの作成
        Dim gradBrush As New LinearGradientBrush( _
            g.VisibleClipBounds, _
            Color.CornflowerBlue, _
            Color.MidnightBlue, _
            LinearGradientMode.ForwardDiagonal)

        ' ビットマップをグラデーション・ブラシで塗る
        g.FillRectangle(gradBrush, g.VisibleClipBounds)

        gradBrush.Dispose()
        g.Dispose()

        btnMenuArray.Picture = bmp
        btnMenuArray.BackColor = Color.SteelBlue
        btnMenuArray.ForeColor = Color.White

        'フォントの設定
        If os.Platform = System.PlatformID.Win32NT And os.Version.Major >= 6 Then
            'OSがVISTA以降
            btnMenuArray.FontName = "メイリオ"
            btnMenuArray.FontSize = 9
        Else
            'OSがVISTAより前
            btnMenuArray.FontName = "ＭＳ Ｐゴシック"
            btnMenuArray.FontSize = 9
        End If

        btnMenuArray.FontBold = True

    End Sub

    '--------------------------------------
    '概要
    'グラデーションボタンの作成（任意のサイズ）
    'ﾊﾟﾗﾒｰﾀ
    '　 なし
    '履歴
    '       新規作成    2013/11/06
    '--------------------------------------
    Public Sub com_MakeGradationButton(ByVal btnButton As Button)
        Dim bmp As New Bitmap(btnButton.Size.Width, btnButton.Size.Height)
        Dim g As Graphics = Graphics.FromImage(bmp)
        Dim os As System.OperatingSystem = System.Environment.OSVersion

        ' グラデーション・ブラシの作成
        Dim gradBrush As New LinearGradientBrush( _
            g.VisibleClipBounds, _
            Color.CornflowerBlue, _
            Color.MidnightBlue, _
            LinearGradientMode.ForwardDiagonal)

        ' ビットマップをグラデーション・ブラシで塗る
        g.FillRectangle(gradBrush, g.VisibleClipBounds)

        gradBrush.Dispose()
        g.Dispose()

        btnButton.Image = bmp
        btnButton.BackColor = Color.SteelBlue
        btnButton.ForeColor = Color.White

    End Sub

    '--------------------------------------
    '概要
    'ＩＭＥの制御（ImmSetConversionStatus（「無変換」「一般」切り替え）含む）
    'ﾊﾟﾗﾒｰﾀ
    '　 なし
    '履歴
    '       新規作成    2011/05/16
    '--------------------------------------
    Public Sub com_ChangeImeMode(ByVal handle As IntPtr, ByVal imeMode As ImeMode)
        Dim lngInputContextHandle As IntPtr
        Dim lngStatusIMEConversion As Integer
        Dim lngWin32apiResultCode As Boolean
        lngInputContextHandle = ImmGetContext(handle)
        If lngInputContextHandle <> New IntPtr(0) Then
            lngWin32apiResultCode = ImmSetOpenStatus(lngInputContextHandle, 1)
            Select Case imeMode
                Case imeMode.AlphaFull
                    lngStatusIMEConversion = IME_CMODE_FULLSHAPE
                Case imeMode.Hiragana
                    lngStatusIMEConversion = IME_CMODE_NATIVE Or IME_CMODE_FULLSHAPE
                Case imeMode.Katakana
                    lngStatusIMEConversion = IME_CMODE_NATIVE Or IME_CMODE_FULLSHAPE Or IME_CMODE_KATAKANA
                Case imeMode.KatakanaHalf
                    lngStatusIMEConversion = IME_CMODE_NATIVE Or IME_CMODE_KATAKANA
                Case Else
                    lngWin32apiResultCode = ImmSetOpenStatus(lngInputContextHandle, 0)
                    lngWin32apiResultCode = ImmReleaseContext(handle, lngInputContextHandle)
                    Exit Sub
            End Select
            lngWin32apiResultCode = ImmSetConversionStatus(lngInputContextHandle, lngStatusIMEConversion, IME_SMODE_SINGLECONVERT)
            lngWin32apiResultCode = ImmReleaseContext(handle, lngInputContextHandle)
        End If
    End Sub

    '--------------------------------------
    '概要
    'FlexGridへRecordSetの内容をセットする
    'ﾊﾟﾗﾒｰﾀ
    '　 fg  FlexGridオブジェクト
    '   ds  DataSetオブジェクト
    '   rs  レコードセット
    '   nm  ソーステーブル名
    '履歴
    '       新規作成    2013/06/26
    '--------------------------------------
    Public Shared Sub com_FlexGrid_SetDataSource(ByRef fg As C1.Win.C1FlexGrid.C1FlexGrid, _
                                          ByRef ds As System.Data.DataSet, _
                                          ByRef rs As ADODB.Recordset, _
                                          Optional ByVal nm As String = "Dummy")
        Dim objOleDbAdapter As OleDbDataAdapter = New OleDbDataAdapter()

        'ds.Clear
        Dim table As System.Data.DataTable
        For Each table In ds.Tables
            Console.WriteLine(table.TableName)
            If table.TableName = nm Then
                table.Clear()
            End If
        Next table
        objOleDbAdapter.Fill(ds, rs, nm)
        fg.DataSource = ds.Tables(nm)

    End Sub

    '--------------------------------------
    '概要
    '指定した文字列をバイト単位で抜き出す
    '（VB6の「MidB」関数を再現）
    'ﾊﾟﾗﾒｰﾀ
    '　 str     対象文字列
    '   Start   開始位置
    '   Length  抜き出す文字列の長さ（バイト数）
    '履歴
    '       新規作成    2014/06/30
    '--------------------------------------
    Public Function MidB(ByVal str As String, ByVal Start As Integer, Optional ByVal Length As Integer = 0) As String
        '▼空文字に対しては常に空文字を返す

        If str = "" Then
            Return ""
        End If

        '▼Lengthのチェック

        'Lengthが0か、Start以降のバイト数をオーバーする場合はStart以降の全バイトが指定されたものとみなす。

        Dim RestLength As Integer = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(str) - Start + 1

        If Length = 0 OrElse Length > RestLength Then
            Length = RestLength
        End If

        '▼切り抜き

        Dim SJIS As System.Text.Encoding = System.Text.Encoding.GetEncoding("Shift-JIS")
        Dim B() As Byte = CType(Array.CreateInstance(GetType(Byte), Length), Byte())

        Array.Copy(SJIS.GetBytes(str), Start - 1, B, 0, Length)

        Dim st1 As String = SJIS.GetString(B)

        '▼切り抜いた結果、最後の１バイトが全角文字の半分だった場合、その半分は切り捨てる。

        Dim ResultLength As Integer = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(st1) - Start + 1

        If Asc(Strings.Right(st1, 1)) = 0 Then
            'VB.NET2002,2003の場合、最後の１バイトが全角の半分の時
            Return st1.Substring(0, st1.Length - 1)
        ElseIf Length = ResultLength - 1 Then
            'VB2005の場合で最後の１バイトが全角の半分の時
            Return st1.Substring(0, st1.Length - 1)
        Else
            'その他の場合
            Return st1
        End If

    End Function

    'modified yukuta end

    '--------------------------------------
    '概要
    '大量レコードをDataSourceを用いて設定する
    'ﾊﾟﾗﾒｰﾀ
    '　 grid  C1FlexGridオブジェクト
    '   recordeSet  ADODB.Recordsetオブジェクト
    '戻り値：
    '    0:正常終了
    '    1:異常終了(Nothing Object)
    '履歴
    '       新規作成    2014/01/28
    '--------------------------------------
    Public Function SetGridManyData(ByRef grid As C1.Win.C1FlexGrid.C1FlexGrid, _
     ByVal recordSet As ADODB.Recordset _
    ) As Integer

        ' Nothing 判定
        If grid Is Nothing OrElse recordSet Is Nothing Then
            Return 1 ' Nothing OBJECT
        End If

        Dim itmp As Integer

        ' 既存データの消去
        grid.DataSource = Nothing
        grid.Clear(C1.Win.C1FlexGrid.ClearFlags.Content)
        itmp = grid.Rows.Fixed
        grid.Rows.Count = itmp
        grid.Rows.Fixed = itmp

        ' レコードセットコピー
        recordSet.MoveFirst()
        Dim cloneRs As Object = CreateObject("ADODB.Recordset")
        If recordSet.EOF Then
            Return 0
        Else
            Dim strm As Object = CreateObject("ADODB.Stream")
            recordSet.Save(strm)
            cloneRs.open(strm)
            strm.close()
        End If
        Dim myDA As OleDbDataAdapter = New OleDbDataAdapter
        Dim myDS As DataSet = New DataSet

        myDA.Fill(myDS, cloneRs, DATA_MENBER_NAME)
        grid.SetDataBinding(myDS, DATA_MENBER_NAME, False)

        ' 終了処理
        'cloneRs.close()
        Return 0

    End Function

    Public Function com_cnvDateToGengo(ByVal dateValue As DateTime, ByVal strFormat As String) As String
        Dim intWork As Integer

        com_cnvDateToGengo = ""

        If dateValue = Nothing Then Exit Function

        If Format(dateValue, "yyyy/MM/dd") < "2019/05/01" Then
            '旧元号の場合
            com_cnvDateToGengo = Format6(dateValue, strFormat)
        Else
            '新元号(令和)の場合
            Select Case strFormat
                Case "EE/MM/DD"
                    intWork = CInt(Format(dateValue, "yyyy")) - 2018
                    com_cnvDateToGengo = Format(intWork, "00") & "/" & Format(dateValue, "MM/dd")
                Case Else
                    '必要に応じて日付フォーマットを追加すること
                    com_cnvDateToGengo = Format6(dateValue, strFormat)
            End Select
        End If

    End Function

#Region "HITOS for .net Common Ctrl"
    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    '+++++++++++++++++++++++++++++HITOS for .net Common Ctrl+++++++++++++++++++++++++++++++++
    '++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    'イベント保持用辞書
    Private hitoscom_keypress_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    Private hitoscom_click_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    Private hitoscom_gotfocus_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    Private hitoscom_lostfocus_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    Private hitoscom_changetext_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    Private hitoscom_focusmove_v6_event_dictionary As New Dictionary(Of System.Windows.Forms.ComboBox, ArrayList)
    'イベント保持用辞書(for GrapeCity.Win.Editors.GcTextBox)
    Private hitoscom_change_GcTextBox_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcTextBox, ArrayList)
    Private hitoscom_gotfocus_GcTextBox_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcTextBox, ArrayList)
    Private hitoscom_lostfocus_GcTextBox_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcTextBox, ArrayList)
    Private hitoscom_keydown_GcTextBox_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcTextBox, ArrayList)
    'イベント保持用辞書(for GrapeCity.Win.Editors.GcNumber)
    Private hitoscom_change_GcNumber_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcNumber, ArrayList)
    Private hitoscom_gotfocus_GcNumber_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcNumber, ArrayList)
    Private hitoscom_lostfocus_GcNumber_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcNumber, ArrayList)
    Private hitoscom_keydown_GcNumber_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcNumber, ArrayList)
    Private hitoscom_keypress_GcNumber_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcNumber, ArrayList)
    'イベント保持用辞書(for GrapeCity.Win.Editors.GcDate)
    Private hitoscom_change_GcDate_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcDate, ArrayList)
    Private hitoscom_keypress_GcDate_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcDate, ArrayList)
    Private hitoscom_lostfocus_GcDate_event_dictionary As New Dictionary(Of GrapeCity.Win.Editors.GcDate, ArrayList)
    'イベント保持用辞書(for AxThreed.AxSSCommand)
    'Private hitoscom_click_AxSSCommand_event_dictionary As New Dictionary(Of AxThreed.AxSSCommand, ArrayList)

    'VB6:イベントタイプ Delegate
    Public Delegate Sub hitoscom_CombboxList_KeyPress_vb6(ByRef Index As Short, ByRef KeyAscii As Short)
    Public Delegate Sub hitoscom_CombboxList_Click_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_CombboxList_Gotfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_CombboxList_Lostfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_CombboxList_Changetext_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_CombboxList_Focusmove_vb6(ByRef Index As Short, ByRef Cancel As Boolean)
    'VB6:イベントタイプ Delegate(for GrapeCity.Win.Editors.GcTextBox)
    Public Delegate Sub hitoscom_GcTextBoxList_Change_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcTextBoxList_Gotfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcTextBoxList_Lostfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcTextBoxList_KeyDown_vb6(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)
    'VB6:イベントタイプ Delegate(for GrapeCity.Win.Editors.GcNumber)
    Public Delegate Sub hitoscom_GcNumberList_Change_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcNumberList_Gotfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcNumberList_Lostfocus_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcNumberList_KeyDown_vb6(ByRef Index As Short, ByRef KeyCode As Short, ByRef Shift As Short)
    Public Delegate Sub hitoscom_GcNumberList_KeyPress_vb6(ByRef Index As Short, ByRef KeyAscii As Short)
    'VB6:イベントタイプ Delegate(for GrapeCity.Win.Editors.GcDate)
    Public Delegate Sub hitoscom_GcDateList_Change_vb6(ByRef Index As Short)
    Public Delegate Sub hitoscom_GcDateList_KeyPress_vb6(ByRef Index As Short, ByRef KeyAscii As Short)
    Public Delegate Sub hitoscom_GcDateList_Lostfocus_vb6(ByRef Index As Short)
    'VB6:イベントタイプ Delegate(for AxThreed.AxSSCommand)
    'Public Delegate Sub hitoscom_AxSSCommandList_Click_vb6(ByRef Index As Short)

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のKeyPressに
    '   ユーザ定義コントロール配列KeyPress関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_KeyPress_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_KeyPress_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.KeyPress, AddressOf hitoscom_CombboxList_KeyPress_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_keypress_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_keypress_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_keypress_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_KeyPress_by_Index(ByVal sender As Object, ByVal ke As System.Windows.Forms.KeyPressEventArgs)
        Dim keyAscii As Short, KeyAscii_org As Short
        keyAscii = AscW(ke.KeyChar)
        KeyAscii_org = keyAscii
        If hitoscom_keypress_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_keypress_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_KeyPress_vb6)( _
            CInt(hitoscom_keypress_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)), keyAscii)
            If keyAscii <> KeyAscii_org Then
                ke.Handled = True
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のClickに
    '   ユーザ定義コントロール配列Click関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_Click_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_Click_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.Click, AddressOf hitoscom_CombboxList_Click_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_click_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_click_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_click_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_Click_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_click_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_click_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_Click_vb6)( _
            CInt(hitoscom_click_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のChangeTextに
    '   ユーザ定義コントロール配列ChangeText関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_Changetext_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_Changetext_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.TextChanged, AddressOf hitoscom_CombboxList_Changetext_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_changetext_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_changetext_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_changetext_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_Changetext_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_changetext_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_changetext_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_Changetext_vb6)( _
            CInt(hitoscom_changetext_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のGotFocusに
    '   ユーザ定義コントロール配列GotFocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_Gotfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_Gotfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.GotFocus, AddressOf hitoscom_CombboxList_Gotfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_gotfocus_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_gotfocus_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_gotfocus_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_Gotfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_gotfocus_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_gotfocus_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_Gotfocus_vb6)( _
            CInt(hitoscom_gotfocus_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のLostFocusに
    '   ユーザ定義コントロール配列LostFocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_Lostfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_Lostfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.LostFocus, AddressOf hitoscom_CombboxList_Lostfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_lostfocus_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_lostfocus_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_lostfocus_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_Lostfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_lostfocus_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_lostfocus_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_Lostfocus_vb6)( _
            CInt(hitoscom_lostfocus_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   .net 標準ComboBoxコントロール配列のFocusMoveに
    '   ユーザ定義コントロール配列FocusMove関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_CombboxList_Focusmove_register(ByRef clst As System.Collections.ObjectModel.Collection(Of System.Windows.Forms.ComboBox) _
                                                , ByVal vb6event As hitoscom_CombboxList_Focusmove_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each cbo As System.Windows.Forms.ComboBox In clst
            If cbo IsNot Nothing Then
                AddHandler cbo.SelectedIndexChanged, AddressOf hitoscom_CombboxList_Focusmove_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_focusmove_v6_event_dictionary.ContainsKey(cbo) Then
                    hitoscom_focusmove_v6_event_dictionary.Item(cbo) = arr
                Else
                    hitoscom_focusmove_v6_event_dictionary.Add(cbo, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_CombboxList_Focusmove_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim Cancel As Boolean = False
        If hitoscom_focusmove_v6_event_dictionary.ContainsKey(CType(sender, System.Windows.Forms.ComboBox)) Then
            CType(hitoscom_focusmove_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(0), hitoscom_CombboxList_Focusmove_vb6)( _
            CInt(hitoscom_focusmove_v6_event_dictionary.Item(CType(sender, System.Windows.Forms.ComboBox)).Item(1)), Cancel)
            If Cancel Then
                'unabled cancel.
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcTextBoxコントロール配列のChangeに
    '   ユーザ定義コントロール配列Change関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcTextBoxList_Change_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox) _
               , ByVal vb6event As hitoscom_GcTextBoxList_Change_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcTextBox In clst
            If txt IsNot Nothing Then
                AddHandler txt.TextChanged, AddressOf hitoscom_GcTextBoxList_Change_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_change_GcTextBox_event_dictionary.ContainsKey(txt) Then
                    hitoscom_change_GcTextBox_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_change_GcTextBox_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcTextBoxList_Change_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_change_GcTextBox_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcTextBox)) Then
            CType(hitoscom_change_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(0), hitoscom_GcTextBoxList_Change_vb6)( _
            CInt(hitoscom_change_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcTextBoxコントロール配列のGotfocusに
    '   ユーザ定義コントロール配列Gotfocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcTextBoxList_Gotfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox) _
               , ByVal vb6event As hitoscom_GcTextBoxList_Gotfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcTextBox In clst
            If txt IsNot Nothing Then
                AddHandler txt.GotFocus, AddressOf hitoscom_GcTextBoxList_Gotfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_gotfocus_GcTextBox_event_dictionary.ContainsKey(txt) Then
                    hitoscom_gotfocus_GcTextBox_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_gotfocus_GcTextBox_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcTextBoxList_Gotfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_gotfocus_GcTextBox_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcTextBox)) Then
            CType(hitoscom_gotfocus_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(0), hitoscom_GcTextBoxList_Gotfocus_vb6)( _
            CInt(hitoscom_gotfocus_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(1)))
        End If
    End Sub


    '--------------------------------------
    '概要
    '   GcTextBoxコントロール配列のLostfocusに
    '   ユーザ定義コントロール配列Lostfocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcTextBoxList_Lostfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox) _
               , ByVal vb6event As hitoscom_GcTextBoxList_Lostfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcTextBox In clst
            If txt IsNot Nothing Then
                AddHandler txt.LostFocus, AddressOf hitoscom_GcTextBoxList_Lostfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_lostfocus_GcTextBox_event_dictionary.ContainsKey(txt) Then
                    hitoscom_lostfocus_GcTextBox_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_lostfocus_GcTextBox_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcTextBoxList_Lostfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_lostfocus_GcTextBox_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcTextBox)) Then
            CType(hitoscom_lostfocus_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(0), hitoscom_GcTextBoxList_Lostfocus_vb6)( _
            CInt(hitoscom_lostfocus_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcTextBoxコントロール配列のKeyDownに
    '   ユーザ定義コントロール配列KeyDown関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcTextBoxList_KeyDown_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcTextBox) _
               , ByVal vb6event As hitoscom_GcTextBoxList_KeyDown_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcTextBox In clst
            If txt IsNot Nothing Then
                AddHandler txt.KeyDown, AddressOf hitoscom_GcTextBoxList_KeyDown_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_keydown_GcTextBox_event_dictionary.ContainsKey(txt) Then
                    hitoscom_keydown_GcTextBox_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_keydown_GcTextBox_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcTextBoxList_KeyDown_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_keydown_GcTextBox_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcTextBox)) Then
            CType(hitoscom_keydown_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(0), hitoscom_GcTextBoxList_KeyDown_vb6)( _
            CInt(hitoscom_keydown_GcTextBox_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcTextBox)).Item(1)), 0, 0)
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcNumberコントロール配列のChangeに
    '   ユーザ定義コントロール配列Change関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcNumberList_Change_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber) _
               , ByVal vb6event As hitoscom_GcNumberList_Change_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcNumber In clst
            If txt IsNot Nothing Then
                AddHandler txt.TextChanged, AddressOf hitoscom_GcNumberList_Change_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_change_GcNumber_event_dictionary.ContainsKey(txt) Then
                    hitoscom_change_GcNumber_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_change_GcNumber_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcNumberList_Change_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_change_GcNumber_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcNumber)) Then
            CType(hitoscom_change_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(0), hitoscom_GcNumberList_Change_vb6)( _
            CInt(hitoscom_change_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcNumberコントロール配列のGotfocusに
    '   ユーザ定義コントロール配列Gotfocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcNumberList_Gotfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber) _
               , ByVal vb6event As hitoscom_GcNumberList_Gotfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcNumber In clst
            If txt IsNot Nothing Then
                AddHandler txt.GotFocus, AddressOf hitoscom_GcNumberList_Gotfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_gotfocus_GcNumber_event_dictionary.ContainsKey(txt) Then
                    hitoscom_gotfocus_GcNumber_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_gotfocus_GcNumber_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcNumberList_Gotfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_gotfocus_GcNumber_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcNumber)) Then
            CType(hitoscom_gotfocus_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(0), hitoscom_GcNumberList_Gotfocus_vb6)( _
            CInt(hitoscom_gotfocus_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(1)))
        End If
    End Sub


    '--------------------------------------
    '概要
    '   GcNumberコントロール配列のLostfocusに
    '   ユーザ定義コントロール配列Lostfocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcNumberList_Lostfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber) _
               , ByVal vb6event As hitoscom_GcNumberList_Lostfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcNumber In clst
            If txt IsNot Nothing Then
                AddHandler txt.LostFocus, AddressOf hitoscom_GcNumberList_Lostfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_lostfocus_GcNumber_event_dictionary.ContainsKey(txt) Then
                    hitoscom_lostfocus_GcNumber_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_lostfocus_GcNumber_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcNumberList_Lostfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_lostfocus_GcNumber_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcNumber)) Then
            CType(hitoscom_lostfocus_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(0), hitoscom_GcNumberList_Lostfocus_vb6)( _
            CInt(hitoscom_lostfocus_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcNumberコントロール配列のKeyDownに
    '   ユーザ定義コントロール配列KeyDown関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcNumberList_KeyDown_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber) _
               , ByVal vb6event As hitoscom_GcNumberList_KeyDown_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcNumber In clst
            If txt IsNot Nothing Then
                AddHandler txt.KeyDown, AddressOf hitoscom_GcNumberList_KeyDown_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_keydown_GcNumber_event_dictionary.ContainsKey(txt) Then
                    hitoscom_keydown_GcNumber_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_keydown_GcNumber_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcNumberList_KeyDown_by_Index(ByVal sender As Object, ByVal ke As System.Windows.Forms.KeyEventArgs)
        Dim KeyCode As Short, KeyCode_org As Short
        KeyCode = AscW(ke.KeyCode)
        KeyCode_org = KeyCode
        If hitoscom_keydown_GcNumber_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcNumber)) Then
            CType(hitoscom_keydown_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(0), hitoscom_GcNumberList_KeyDown_vb6)( _
            CInt(hitoscom_keydown_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(1)), KeyCode, 0)
            If KeyCode <> KeyCode_org Then
                ke.Handled = True
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcNumberコントロール配列のKeyPressに
    '   ユーザ定義コントロール配列KeyPress関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcNumberList_KeyPress_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcNumber) _
               , ByVal vb6event As hitoscom_GcNumberList_KeyPress_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcNumber In clst
            If txt IsNot Nothing Then
                AddHandler txt.KeyPress, AddressOf hitoscom_GcNumberList_KeyPress_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_keypress_GcNumber_event_dictionary.ContainsKey(txt) Then
                    hitoscom_keypress_GcNumber_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_keypress_GcNumber_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcNumberList_KeyPress_by_Index(ByVal sender As Object, ByVal ke As System.Windows.Forms.KeyPressEventArgs)
        Dim keyAscii As Short, KeyAscii_org As Short
        keyAscii = AscW(ke.KeyChar)
        KeyAscii_org = keyAscii
        If hitoscom_keypress_GcNumber_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcNumber)) Then
            CType(hitoscom_keypress_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(0), hitoscom_GcNumberList_KeyPress_vb6)( _
            CInt(hitoscom_keypress_GcNumber_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcNumber)).Item(1)), keyAscii)
            If keyAscii <> KeyAscii_org Then
                ke.Handled = True
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcDateコントロール配列のChangeに
    '   ユーザ定義コントロール配列Change関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcDateList_Change_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate) _
      , ByVal vb6event As hitoscom_GcDateList_Change_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcDate In clst
            If txt IsNot Nothing Then
                AddHandler txt.TextChanged, AddressOf hitoscom_GcDateList_Change_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_change_GcDate_event_dictionary.ContainsKey(txt) Then
                    hitoscom_change_GcDate_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_change_GcDate_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcDateList_Change_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_change_GcDate_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcDate)) Then
            CType(hitoscom_change_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(0), hitoscom_GcDateList_Change_vb6)( _
            CInt(hitoscom_change_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcDateコントロール配列のKeyPressに
    '   ユーザ定義コントロール配列KeyPress関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcDateList_KeyPress_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate) _
      , ByVal vb6event As hitoscom_GcDateList_KeyPress_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcDate In clst
            If txt IsNot Nothing Then
                AddHandler txt.KeyPress, AddressOf hitoscom_GcDateList_KeyPress_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_keypress_GcDate_event_dictionary.ContainsKey(txt) Then
                    hitoscom_keypress_GcDate_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_keypress_GcDate_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcDateList_KeyPress_by_Index(ByVal sender As Object, ByVal ke As System.Windows.Forms.KeyPressEventArgs)
        Dim keyAscii As Short, KeyAscii_org As Short
        keyAscii = AscW(ke.KeyChar)
        KeyAscii_org = keyAscii
        If hitoscom_keypress_GcDate_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcDate)) Then
            CType(hitoscom_keypress_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(0), hitoscom_GcDateList_KeyPress_vb6)( _
            CInt(hitoscom_keypress_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(1)), keyAscii)
            If keyAscii <> KeyAscii_org Then
                ke.Handled = True
            End If
        End If
    End Sub

    '--------------------------------------
    '概要
    '   GcDateコントロール配列のLostfocusに
    '   ユーザ定義コントロール配列Lostfocus関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    Public Function hitoscom_GcDateList_Lostfocus_register(ByRef clst As System.Collections.ObjectModel.Collection(Of GrapeCity.Win.Editors.GcDate) _
      , ByVal vb6event As hitoscom_GcDateList_Lostfocus_vb6) As Integer
        Dim indx As Integer = 0
        'コントロールにイベント登録
        For Each txt As GrapeCity.Win.Editors.GcDate In clst
            If txt IsNot Nothing Then
                AddHandler txt.LostFocus, AddressOf hitoscom_GcDateList_Lostfocus_by_Index
                'ターゲットオブジェクトの辞書を作成
                'この辞書によって、ローカルイベントをIndex付きでDelegateする
                Dim arr As New ArrayList
                arr.Add(vb6event)
                arr.Add(indx)
                If hitoscom_lostfocus_GcDate_event_dictionary.ContainsKey(txt) Then
                    hitoscom_lostfocus_GcDate_event_dictionary.Item(txt) = arr
                Else
                    hitoscom_lostfocus_GcDate_event_dictionary.Add(txt, arr)
                End If
            End If
            indx += 1
        Next
        Return 0
    End Function
    Private Sub hitoscom_GcDateList_Lostfocus_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
        If hitoscom_lostfocus_GcDate_event_dictionary.ContainsKey(CType(sender, GrapeCity.Win.Editors.GcDate)) Then
            CType(hitoscom_lostfocus_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(0), hitoscom_GcDateList_Lostfocus_vb6)( _
            CInt(hitoscom_lostfocus_GcDate_event_dictionary.Item(CType(sender, GrapeCity.Win.Editors.GcDate)).Item(1)))
        End If
    End Sub

    '--------------------------------------
    '概要
    '   AxSSCommandコントロール配列のClickに
    '   ユーザ定義コントロール配列Click関数を付加する
    '担当者
    '   XXXXXXXX
    'ﾊﾟﾗﾒｰﾀ
    '   返り値          , O , 0:正常、1:異常（事実上発生しない）
    '履歴
    '   2011/03/11   新規作成
    '--------------------------------------
    'Public Function hitoscom_AxSSCommandList_Click_register(ByRef clst As System.Collections.ObjectModel.Collection(Of AxThreed.AxSSCommand) _
    '  , ByVal vb6event As hitoscom_AxSSCommandList_Click_vb6) As Integer
    '	Dim indx As Integer = 0
    '	'コントロールにイベント登録
    '	For Each cmd As AxThreed.AxSSCommand In clst
    '		If cmd IsNot Nothing Then
    '			AddHandler cmd.Click, AddressOf hitoscom_AxSSCommandList_Click_by_Index
    '			'ターゲットオブジェクトの辞書を作成
    '			'この辞書によって、ローカルイベントをIndex付きでDelegateする
    '			Dim arr As New ArrayList
    '			arr.Add(vb6event)
    '			arr.Add(indx)
    '			If hitoscom_click_AxSSCommand_event_dictionary.ContainsKey(cmd) Then
    '				hitoscom_click_AxSSCommand_event_dictionary.Item(cmd) = arr
    '			Else
    '				hitoscom_click_AxSSCommand_event_dictionary.Add(cmd, arr)
    '			End If
    '		End If
    '		indx += 1
    '	Next
    '	Return 0
    'End Function
    'Private Sub hitoscom_AxSSCommandList_Click_by_Index(ByVal sender As Object, ByVal e As System.EventArgs)
    '	If hitoscom_click_AxSSCommand_event_dictionary.ContainsKey(CType(sender, AxThreed.AxSSCommand)) Then
    '		CType(hitoscom_click_AxSSCommand_event_dictionary.Item(CType(sender, AxThreed.AxSSCommand)).Item(0), hitoscom_AxSSCommandList_Click_vb6)( _
    '		CInt(hitoscom_click_AxSSCommand_event_dictionary.Item(CType(sender, AxThreed.AxSSCommand)).Item(1)))
    '	End If
    'End Sub

#End Region
End Class

