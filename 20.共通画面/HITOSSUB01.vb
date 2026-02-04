' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default
Imports hitoscom.C1FlexGrid.OvrFlxGrd
Friend Module HITOSSUB01

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	
	'##############################################################################
	'                    定数及びグローバル宣言部
	'
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	
	'定数宣言
	'グローバル宣言
	Public gFrmID As String = "" 'フォームID（ﾊﾟﾗﾒｰﾀ）
	Public gStrCst_cd As String = "" 'お客様コード（ﾊﾟﾗﾒｰﾀ）
	Public gStrGds_FrmH As String = "" 'フレームナンバーHEAD（ﾊﾟﾗﾒｰﾀ）
	Public gStrGds_FrmN As String = "" 'フレームナンバー（ﾊﾟﾗﾒｰﾀ）
	Public gOut_Cst_cd As String = "" '出力用お客様コード（ﾊﾟﾗﾒｰﾀ）
	Public gOut_Frm_hed As String = "" '出力用フレームナンバーHEAD（ﾊﾟﾗﾒｰﾀ）
	Public gOut_Frm_no As String = "" '出力用フレームナンバー（ﾊﾟﾗﾒｰﾀ）
	
	Public gOut_Ptn_no As String = "" '出力用パターン番号（ﾊﾟﾗﾒｰﾀ）
	
	Public gStrCstSQL As String = "" 'お客様情報登録SQL(ﾊﾟﾗﾒｰﾀ)
	Public gStrGdsSQL As String = "" '車両情報登録SQL(ﾊﾟﾗﾒｰﾀ)
	
	Public gStrCst_Fnm As String = "" 'お客様姓（ﾊﾟﾗﾒｰﾀ）
	Public gStrCst_Lnm As String = "" 'お客様名（ﾊﾟﾗﾒｰﾀ）
	
	Public gStrGds_cd As String = "" '商品コード(ﾊﾟﾗﾒｰﾀ）
	Public gOut_Syohincd As String = "" '商品コード(ﾊﾟﾗﾒｰﾀ）
	
	Public gBtn_id As String = "" 'ボタンID
	Public gOut_Printnm As String = "" '出力用印刷ファイル名（ﾊﾟﾗﾒｰﾀ）
	Public gCsv_flg As Short 'CSVフラグ（0:CSVでない 1:CSV）
	
	Public gGdsType As String = "" '商品区分
	Public gGdsKindNM As String = "" '機種
	Public gColorNM As String = "" 'カラー
	Public gGroupNM As String = "" 'タイプ
	Public gMdy As String = "" '年式
	Public gMakerNM As String = "" 'メーカー（省略可）
	Public gTed As String = "" '排気量（省略可）
	
	Public gStrKJ_Ptn As String = "" 'パターン名保持（帳票出力：ﾊﾟﾗﾒｰﾀ）
	Public gEnd_flg As Short '画面遷移フラグ 0:通常画面遷移 1:KJ06・KJ08・KJ09の選択ボタン押下時
	Public gobjRecordset As ADODB.RecordSet 'レコードセットオブジェクト
	Public gErrNum As Short 'エラー発生時エラー情報
	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****
	Public gStrSQLWhere As String = "" '検索条件

	'##############################################################################
	'名称   ＤＬＬ呼出しメイン
	'ﾊﾟﾗﾒｰﾀ ：なし
	'戻り値 ：なし
	'概要   ：ＤＬＬの初期化等を行うが各クラスで行うので今回は空文。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	
	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

	<STAThread()> _
	Public Sub Main()
		
	End Sub

	'--------------------------------------
	'概要
	'   遷移元画面名取得処理
	'   テーブルメンテナンス、メニューは子画面を表示しないため、なし
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   AplID           , I , 画面ＩＤ
	'戻値
	'   なし
	'履歴
	'   2001/09/15  新規作成
	'--------------------------------------
	Public Function getAplNm(ByVal AplID As String) As String
		
		Select Case AplID
			Case "KJ01"
				Return "お客様情報設定"
			Case "KJ02"
				Return "お客様情報検索"
			Case "KJ03"
				Return "検索パターン呼出"
			Case "KJ04"
				Return "検索パターン登録"
			Case "KJ06"
				Return "お客様情報一覧(お客様別)"
			Case "KJ07"
				Return "保有車情報設定"
			Case "KJ08"
				Return "お客様情報一覧(車両別)"
			Case "KJ09"
				Return "車両保有車履歴"
			Case "KJ10"
				Return "印刷ファイル選択"
			Case "SH01"
				Return "製品商談"
			Case "SH02"
				Return "製品商談情報検索"
			Case "SH03"
				Return "製品商談パターン呼出"
			Case "SH08"
				Return "製品商談パターン登録"
			Case "SY01"
				Return "修理商談"
			Case "SY02"
				Return "修理商談検索"
			Case "SY03"
				Return "修理商談パターン呼出"
			Case "SY04"
				Return "修理商談パターン登録"
			Case "TR01"
				Return "登録書類発行"
			Case "JB01"
				Return "自賠責保険証発行"
			Case "JB04"
				Return "自賠責情報検索"
			Case Else
				Return ""
		End Select
		
	End Function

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
		Dim Cnt As Short '汎用カウンタ
		
		Err.Clear()
		On Error Resume Next
		
		For Each cboCombo In frmForm.Controls6
			With cboCombo
				If (TypeOf cboCombo Is xCombo_WPOCX.VB6xCombo) Or (TypeOf cboCombo Is xDrop_WPOCX.VB6xDrop) Then 'コントロールがxCombo Or xDropの場合
					.Font.Size = 9 'フォントのサイズを9ptに変更
					.CaptionFont.Size = 9 'キャプションフォントのサイズを9ptに変更
					
					For Cnt = 0 To .ListCount - 1
						.ItemFont(Cnt) = .Font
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
        Dim Cnt As Integer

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
    '   次コントロールフォーカス移動処理
    '担当者
    '   鶴長
    'ﾊﾟﾗﾒｰﾀ
    '   frmForm         , I , 対象フォーム
    '履歴
    '   2001/10/20  新規作成
    '--------------------------------------
    Public Sub MoveNextControl(ByVal frmForm As VB6Form)

        On Error Resume Next 'エラートラップ保留
        Err.Clear() 'エラーを初期化する

        Dim NowTabIndex As Integer = frmForm.ActiveControl.TabIndex '現在のタブインデックス

        Dim NxtTabIndex As Integer = frmForm.Controls6.Count '次回のタブインデックス
        Dim NxtControl As Object = Nothing '次回のコントロール

        Dim TmpTabIndex As Integer '汎用タブインデックス
        Dim TmpTabStop As Boolean '汎用タブストップ
        Dim TmpEnabled As Boolean '汎用活性状況
        Dim TmpVisible As Boolean '汎用表示状況
        Dim TmpControl As Object = Nothing '汎用コントロール

        '現在のタブインデックスを取得
        '次回のタブインデックスを取得

        Do
            For Each TmpControl In frmForm.Controls6
                With TmpControl
                    TmpTabIndex = -2 'タブインデックスを無効な数で初期化
                    TmpTabIndex = .TabIndex 'タブインデックスを取得

                    If TmpTabIndex > NowTabIndex Then '取得されたタブインデックスが現在のタブインデックスより大きい場合
                        If TmpTabIndex < NxtTabIndex Then '取得されたタブインデックスが次回のタブインデックスより小さい場合
                            TmpTabStop = False 'タブストップを初期化
                            TmpEnabled = False '活性状況を初期化
                            TmpVisible = False '表示状況を初期化

                            TmpTabStop = .TabStop 'タブストップを取得(エラーが出る場合が多々あります)
                            TmpEnabled = .Enabled '活性状況を取得(エラーが出る場合が多々あります)
                            TmpVisible = .Visible '表示状況を取得(エラーが出る場合が多々あります)

                            If TmpTabStop = True And TmpEnabled = True And TmpVisible = True Then 'コントロールがフォーカスを得ることができる場合
                                NxtTabIndex = TmpTabIndex 'タブインデックスを退避する
                                NxtControl = TmpControl 'コントロールを退避する
                            End If
                        End If
                    End If
                End With
            Next

            NowTabIndex = -1
        Loop While NxtControl Is Nothing

        NxtControl.SetFocus()
        NxtControl = Nothing

        Err.Clear() 'エラーを初期化する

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
        Dim Cnt As Integer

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
		
		Dim Cnt As Integer '処理位置
		
		'カーソルより右側の文字列を検索する
		For Cnt = CursorPos + 1 To Len6(InDat)
			If InStr(1, PickChr, Mid(InDat, Cnt, 1), CompareMethod.Binary) = 0 Then '処理位置にある文字が必要ない文字である場合
				Mid(InDat, Cnt, 1) = ControlChars.NullChar 'その文字をNull文字に変える
			End If
		Next
		
		'カーソルより左側の文字列を検索する
		For Cnt = 1 To CursorPos
			If InStr(1, PickChr, Mid(InDat, Cnt, 1), CompareMethod.Binary) = 0 Then '処理位置にある文字が必要ない文字である場合
				Mid(InDat, Cnt, 1) = ControlChars.NullChar 'その文字をNull文字に変える
				CursorPos -= 1 'カーソル位置を左にずらす
			End If
		Next
		
		'Null文字を削除する
		Return Replace(InDat, ControlChars.NullChar, "", 1, -1, CompareMethod.Binary)
		
	End Function

	'**** << 2004/01/13 NAGAI-EDIT-START (VER 3.00) >> ****
	'**** << 2004/01/13 NAGAI-EDIT-E N D (VER 3.00) >> ****

End Module
