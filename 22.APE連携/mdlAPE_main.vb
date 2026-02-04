' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Imports System
Imports System.Text
'キー入力のクリア
Friend Structure POINTAPI

    Public x As Integer
    Public Y As Integer
End Structure

Friend Structure msg

    Public hwnd As Integer
    Public message As Integer
    Public wParam As Integer
    Public lParam As Integer
    Public time As Integer
    Public pt As POINTAPI
End Structure

Public Enum genmRetVal
    '***** 戻り値構造体
    genmRetVal_SUCCESS = 0 '----- 成功
    genmRetVal_FAILURE = 1 '----- 失敗
    genmRetVal_WARNING = 2 '----- 警告
End Enum

Friend Module mdlAPE_main

    '---------------------------------------------------------------------------------------------------
    '概要
    '   【APE連携】共通モジュール
    '担当者
    '   宇根 一博
    '履歴
    '   2011/3/15   新規作成
    '---------------------------------------------------------------------------------------------------

    '定数
    Public g_mng_date As String = "" '実績管理業務内での管理年月
    Public AP_hwnd As Integer 'フォームハンドル取得

    Public Const MDL_NAME As String = "mdlAPE_main"
    ' UPGRADE_INFO (#0561): The 'COM_OBJ_NAME' symbol was defined without an explicit "As" clause.
    Public Const COM_OBJ_NAME As String = "HITOSCOM.Common"
    '共通関数名
    ' UPGRADE_INFO (#0561): The 'SYSTEM_DB_ID' symbol was defined without an explicit "As" clause.
    Public Const SYSTEM_DB_ID As Short = 0
    'システムＤＢ識別子
    ' UPGRADE_INFO (#0561): The 'WORK_DB_ID' symbol was defined without an explicit "As" clause.
    Public Const WORK_DB_ID As Short = 1
    'ワークＤＢ識別子
    ' UPGRADE_INFO (#0561): The 'EXCLUSIVE_MODE' symbol was defined without an explicit "As" clause.
    Public Const EXCLUSIVE_MODE As Short = 1
    'オープンモード
    ' UPGRADE_INFO (#0561): The 'ARG_VALUE' symbol was defined without an explicit "As" clause.
    Public Const ARG_VALUE As String = "HITOS_HAND_OVER"
    '起動パラメータ
    ' UPGRADE_INFO (#0561): The 'SET_ARGV' symbol was defined without an explicit "As" clause.
    Public Const SET_ARGV As Short = 0
    'パラメータ設定識別子
    ' UPGRADE_INFO (#0561): The 'GET_ARGV' symbol was defined without an explicit "As" clause.
    Public Const GET_ARGV As Short = 1

    '外部変数
    Public ZZ00_Com As Object '共通関数
    Public SysDb As ADODB.Connection 'システムＤＢコネクション
    Public WorkDB As ADODB.Connection '作業ＤＢコネクション
    Public NextScreenId As String = "" '遷移先画面ＩＤ受け渡し用
    Public MenuOffset As Short 'メニューボタンのオフセット位置
    ' UPGRADE_INFO (#01F1): References to the 'Sleep' Declare have been replaced by calls to the 'System.Threading.Thread.Sleep' method. Check that this Declare is useless and then delete it.
    Public Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)

    Public gflgformload_AP01 As genmRetVal '----- フォームロードフラグ

    Public Const MAX_RECORD_COUNT As Long = 3960
    Public strRecKokyakuName As String
    Public strRecBBB As String
    Public strRecCheck As String
    Public strRecErrMsg As String
    Public errflg As Short            'エラー発生時フラグ
    Public strCus_nm As String        '顧客名
    Public strAddr_num As String      '自宅郵便番号
    Public strAddr1 As String         '自宅住所１
    Public strAddr2 As String         '自宅住所２
    '2021/02/08 START
    Public strAddr3 As String         '自宅住所３
    Public strAddr4 As String         '自宅住所４
    '2021/02/08 END
    Public strPhn_num_jita As String  '自宅
    Public strPhn_num_den As String   '電話
    Public strPhn_num_ban As String   '番号
    Public strKei_num_kei As String   '携帯
    Public intKei_num_den As String   '電話
    Public intKei_num_ban As String   '番号
    Public strReg_area As String      '登録地
    Public strReg_num As String       '登録番号
    Public strFrm_num As String       '車台番号
    Public strFrm_hed As String       '型式
    Public datBuy_dt As String        '最終お買上日
    Public datNosya_dt As String      '納車日
    Public strHosyo_id As String      '保証ＩＤ
    Public strCheck As String         'APEデータ一覧表出力の項目「CK」
    Public cus_strCheck As String     '顧客名CK
    Public postcd_strCheck As String  '自宅郵便番号CK
    Public add_strCheck As String     '自宅住所CK
    Public strErr_con As String       'APEデータ一覧表出力の項目「エラー内容」
    Public Const MAKER_H As Integer = 1
    Public Const MAKER_Y As Integer = 2
    Public Const MAKER_S As Integer = 3
    Public Const MAKER_K As Integer = 4
    '項目名用変数(APE連携ファイル)
    Public Const km_cus As String = "顧客名"
    Public Const km_addnum As String = "自宅郵便番号"
    '2021/05/18 START
    Public Const km_add1 As String = "自宅住所１（都道府県）"
    Public Const km_add2 As String = "自宅住所２（市町村）"
    Public Const km_add3 As String = "自宅住所３（番地）"
    Public Const km_add4 As String = "自宅住所４（マンション）"
    '    Public Const km_add1 As String = "自宅住所１"
    '    Public Const km_add2 As String = "自宅住所２"
    '    Public Const km_add3 As String = "自宅住所３"
    '    Public Const km_add4 As String = "自宅住所４"
    '2021/05/18 END
    Public Const km_jita As String = "自宅"
    Public Const km_jita_de As String = "電話"
    Public Const km_jita_ba As String = "番号"
    Public Const km_kei As String = "携帯"
    Public Const km_kei_de As String = "電話"
    Public Const km_kei_ba As String = "番号"
    Public Const km_regare As String = "登録地"
    Public Const km_regnum As String = "登録番号"
    Public Const km_frmnum As String = "車台番号"
    Public Const km_frmhed As String = "型式"
    Public Const km_buydt As String = "最終お買上日"
    Public Const km_nosdt As String = "納車日"
    Public Const km_hosyoid As String = "保証ID"
    '項目名用変数(APE連携データ一覧表)
    Public Const km_jitaku_addnum As String = "郵便"
    Public Const km_add As String = "住所"
    Public Const km_syadai_No As String = "車台No"
    Public Const km_lastbuydt As String = "最終買上日"
    Public Const km_ck As String = "CK"
    Public Const km_error_Con As String = "エラー内容"

    '2021/02/08 START
    '定数配列
    Public ReadOnly ro_arr_pref() As String = {"北海道", "青森県", "岩手県", "宮城県", "秋田県", "山形県", _
                                               "福島県", "茨城県", "栃木県", "群馬県", "埼玉県", "千葉県", _
                                               "東京都", "神奈川県", "新潟県", "富山県", "石川県", "福井県", _
                                               "山梨県", "長野県", "岐阜県", "静岡県", "愛知県", "三重県", _
                                               "滋賀県", "京都府", "大阪府", "兵庫県", "奈良県", "和歌山県", _
                                               "鳥取県", "島根県", "岡山県", "広島県", "山口県", "徳島県", _
                                               "香川県", "愛媛県", "高知県", "福岡県", "佐賀県", "長崎県", _
                                               "熊本県", "大分県", "宮崎県", "鹿児島県", "沖縄県"}
    '2021/02/08 END

    '---------------------------------------------------------------------------------------------------
    '概要
    '   ＡＰＥ連携ＥＸＥ実行時に呼ばれる関数。
    '   メニューＥＸＥより実行される。
    '   作業用ＭＤＢより、遷移先画面ＩＤを取得し、その画面のフォームをオープンする
    '担当者
    '   宇根 一博
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2011/03/11   新規作成
    '---------------------------------------------------------------------------------------------------

#Region "Static constructor"

    ' This static constructor ensures that the VB6 support library be initialized before using current class.
    Sub New()
        EnsureVB6LibraryInitialization()
    End Sub

#End Region

    <STAThread()> _
    Public Sub Main()

        On Error Resume Next
        Const FUNC_NAME As String = "Main"
        Dim Ret As Short '処理結果格納用
        Dim Reg_Flg As Short
        Dim nState As Short '----- フォームの状態

        ' MODIFIED nagano
        Dim asmCom As System.Reflection.Assembly
        ' MODIFIED nagano

        ' MODIFIED esaki
        If InitializeFormChaining6() Then Exit Sub

        '<<< 初期処理 >>>
        AP_hwnd = 0
        '共通関数オブジェクトを生成する
        ' MODIFIED nagano START
        ' TODO: ZZ00_Com = CreateObject6(COM_OBJ_NAME)
        asmCom = System.Reflection.Assembly.LoadFrom("hitoscom.dll")
        ZZ00_Com = asmCom.CreateInstance("hitoscom.Common")
        ' MODIFIED nagano END

        If Err.Number <> 0 Then
            Call w32_ExitProcess(genumExitCode.genumExitCode_CreateObjectNG)
            ApplicationExit6() : End
        End If

        '===================最終的には、作動させる============================
        ''起動パラメータが規定値であるか確認する
        'If Command() <> ARG_VALUE Then
        '    Call MsgBox6("システムの起動にはHITOS.exeを実行してください｡", MsgBoxStyle.Exclamation + MsgBoxStyle.DefaultButton1, "H.I.T.O.S.販売管理")
        '    ZZ00_Com = Nothing
        '    Call w32_ExitProcess(genumExitCode.genumExitCode_HitosHandOverNG)
        '    ApplicationExit6() : End
        'End If
        '====================================================================

        '作業用データベースのセッションを開始する(共有モード)
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, 0)'. Consider using the GetDefaultMember6 helper method.
        Ret = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDB, 0)
        If Ret <> 0 Then
            ZZ00_Com = Nothing
            Call CloseDatabase()
            Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
            ApplicationExit6() : End
        End If

        'システムデータベースのセッションを開始する(共有モード)
        ' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)'. Consider using the GetDefaultMember6 helper method.
        Ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, 0)
        If Ret <> 0 Then
            ZZ00_Com = Nothing
            Call CloseDatabase()
            Call w32_ExitProcess(genumExitCode.genumExitCode_DBSessionOtherNG)
            ApplicationExit6() : End
        End If

        '===================最終的には、作動させる============================
        ''メニュー処理がセットした引継ぎ情報を取得する
        '' UPGRADE_WARNING (#0354): Unable to read default member of symbol 'ZZ00_Com.com_SetARGV(GET_ARGV, NextScreenId, WorkDB, Reg_Flg)'. Consider using the GetDefaultMember6 helper method.
        'Ret = ZZ00_Com.com_SetARGV(GET_ARGV, NextScreenId, WorkDB, Reg_Flg)
        'If Ret <> 0 Or Err.Number <> 0 Then
        '    ZZ00_Com = Nothing
        '    Call CloseDatabase()
        '    Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG)
        '    ApplicationExit6() : End
        'End If
        '====================================================================

        'メニューオフセット位置のクリア
        MenuOffset = 0

        ''画面ＩＤチェック
        'If NextScreenId <> "AP01" Then '***** 製品商談・修理商談以外の場合
        '    Unload6(WaitForm) '----- 実行待ち画面のアンロード
        '    Call CloseDatabase() '----- DBコネクション開放
        '    ZZ00_Com = Nothing '----- オブジェクトの開放（共通関数）
        '    Call w32_ExitProcess(genumExitCode.genumExitCode_ChkArgvNG) '----- 引継パラメータチェックエラー
        'End If

        'フォーム表示
        frmAP01.Show(VBRUN.FormShowConstants.vbModeless) '***** APE連携画面表示
        If gflgformload_AP01 <> genmRetVal.genmRetVal_SUCCESS Then '***** フォームロードエラー時
            'Unload6(WaitForm) '----- 実行待ち画面のアンロード
            Call CloseDatabase() '----- DBコネクション開放
            ZZ00_Com = Nothing '----- オブジェクトの開放（共通関数）
            Call w32_ExitProcess(7) '----- レコードセット作成時のその他エラー
        End If

        '監視ループ
        Do
            DoEvents6()
            nState = DoEvents6()
            If nState <> 0 Then
                System.Threading.Thread.Sleep((50)) '----- スリープタイマー
            Else
                Exit Do '----- ループ終了
            End If
        Loop

        'リソースを開放してプログラムを終了する
        ZZ00_Com = Nothing
        Call CloseDatabase()

        '===================最終的には、作動させる============================
        'Call w32_ExitProcess(genumExitCode.genumExitCode_OK) '正常終了
        '====================================================================

        ApplicationExit6() : End

    End Sub

    '---------------------------------------------------------------------------------------------------
    '概要
    '   データベースクローズ
    '   データベースをクローズし、共通関数のインスタンスを破棄する
    '担当者
    '   宇根
    'ﾊﾟﾗﾒｰﾀ
    '   なし
    '履歴
    '   2011/03/11  新規作成
    '---------------------------------------------------------------------------------------------------
    Public Sub CloseDatabase()
        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する
        'システムデータベースクローズ
        If SysDb IsNot Nothing Then 'システムデータベース接続オブジェクトインスタンス存在時
            SysDb.Close() '閉じる
            SysDb = Nothing '破棄する
        End If
        '作業用データベースクローズ
        If WorkDB IsNot Nothing Then '作業用データベース接続オブジェクトインスタンス存在時
            WorkDB.Close() '閉じる
            WorkDB = Nothing '破棄する
        End If
    End Sub

    '全角の最大桁が1桁超えてしまうかのチェック///////////////////////////////////////////////////////////////////////////////
    Public Function fncZenkakuCut(ByVal strTaisyo As String, ByVal intKeta As Integer) As String

        Dim sjisEnc As Encoding = Encoding.GetEncoding("Shift_JIS")
        Dim strWork As String = strTaisyo
        Dim str1moji As String

        fncZenkakuCut = Left(strTaisyo, intKeta / 2)

        If sjisEnc.GetByteCount(fncZenkakuCut) <= intKeta / 2 Then Exit Function

        Do Until sjisEnc.GetByteCount(fncZenkakuCut) > intKeta

            fncZenkakuCut = Left(strTaisyo, Len(fncZenkakuCut) + 1)

            If sjisEnc.GetByteCount(fncZenkakuCut) >= intKeta Then
                str1moji = Right(fncZenkakuCut, 1)
                If sjisEnc.GetByteCount(str1moji) > 1 And _
                   sjisEnc.GetByteCount(fncZenkakuCut) > intKeta Then
                    fncZenkakuCut = Left(fncZenkakuCut, Len(fncZenkakuCut) - 1)
                End If
                Exit Do
            End If

            If Len(strTaisyo) = Len(fncZenkakuCut) Then Exit Do

        Loop

    End Function


    '半角数字チェック////////////////////////////////////////////////////////////////////////////////////////////////////////
    Public Function hankakuSuujiChk(ByVal objectString As String, ByRef hankakuChkFlg As Short) As String

        Dim sjisEnc As Encoding = Encoding.GetEncoding("Shift_JIS")
        Dim strWork As String = objectString
        Dim str1moji As String

        hankakuSuujiChk = ""
        hankakuChkFlg = 0

        Do Until Len(strWork) = 0

            str1moji = Left(strWork, 1)
            strWork = Mid(strWork, 2)

            If sjisEnc.GetByteCount(str1moji) = 1 Then
                '半角である
                If IsNumeric(str1moji) Then
                    '数字である
                    hankakuSuujiChk = hankakuSuujiChk & str1moji
                Else
                    hankakuChkFlg = 1
                End If
            Else
                hankakuChkFlg = 1
            End If
        Loop

    End Function


    'DB取得時の項目ごとのNULLチェック
    Public Function nullChk(ByVal objectString As Object) As String

        If IsDBNull(objectString) Then
            nullChk = ""
        Else
            nullChk = objectString.ToString
        End If

    End Function

    '2021/02/08 START
    '都道府県分割処理
    Public Function funcPrefSplit(ByVal spStr As String, ByRef strCities As String) As String
        '宣言
        Dim strSea As String

        '初期化
        funcPrefSplit = ""
        strCities = spStr
        strSea = ""

        '文字列検索
        For Each strSea In ro_arr_pref
            '都道府県ヒット時
            If spStr.IndexOf(strSea) = 0 Then
                '都道府県を設定
                funcPrefSplit = strSea
                '都道府県以降の文字列を設定
                strCities = spStr.Substring(strSea.Length)
                Exit For
            End If
        Next
    End Function


End Module
