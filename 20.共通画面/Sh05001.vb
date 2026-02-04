' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitossub.Sh05001")> _ 
<VB6Object("hitossub.Sh05001")> _
Public Class Sh05001

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	Private Declare Sub Sleep Lib "kernel32" (ByVal dwMilliseconds As Integer)
	
	'##############################################################################
	'名称   画面オープン（商品選択）
	'ﾊﾟﾗﾒｰﾀ ：i_FrmID        フォーム名
	'       ：i_GdsType      商品区分
	'       ：i_GdsKindNM    機種
	'       ：I_ColorNM      カラー
	'       ：i_GroupNM      タイプ
	'       ：i_Mdy          年式
	'       ：o_Syohin_cd    商品コード
	'       ：i_MakerNM      メーカー（省略可）
	'       ：i_Ted          排気量（省略可）
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：商品選択画面を起動する。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public Function SH05_FormOpen(ByVal objCommon As Object, ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal i_FrmID As String, ByVal i_GdsType As String, ByVal i_GdsKindNM As String, ByVal i_ColorNM As String, ByVal i_GroupNM As String, ByVal i_Mdy As String, Optional ByVal i_MakerNM As String = vbNullString, Optional ByVal i_Ted As String = vbNullString) As Short
		
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
		Dim Num As Short
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'グローバル領域にオブジェクトをあげる
		frmSH05.ZZ00_Com = objCommon '共通関数オブジェクトを設定
		frmSH05.gdbSysConnection = dbSysConnection 'システムデータベース接続オブジェクト設定
		frmSH05.gdbTmpConnection = dbTmpConnection '作業用データベース接続オブジェクト設定
		
		'グローバル領域に入力パラメータをあげる
		gFrmID = i_FrmID
		gGdsType = i_GdsType
		gGdsKindNM = i_GdsKindNM
		gColorNM = i_ColorNM
		gGroupNM = i_GroupNM
		gMdy = i_Mdy
		gMakerNM = i_MakerNM
		gTed = i_Ted
		
		'グローバル領域の出力パラメータを初期化する
		gOut_Syohincd = ""
		
		gErrNum = SUCCESS
		
		'画面を表示する
		frmSH05.Show(VBRUN.FormShowConstants.vbModal)
		If Err.Number <> 0 Then '画面オープン失敗
			objCommon.com_showMessage("K000E26", 0, IntBtn, "商品選択画面") 'メッセージ表示
			SH05_FormOpen = FAILURE '画面オープン失敗
		Else
			SH05_FormOpen = gErrNum
		End If
		
		'ローカルのオブジェクトを切断する
		objCommon = Nothing '共通関数オブジェクト参照切断
		dbSysConnection = Nothing 'システムデータベース接続オブジェクト切断
		dbTmpConnection = Nothing '作業用データベース接続オブジェクト切断
		
		'グローバル領域のオブジェクトを破棄する
		frmSH05.ZZ00_Com = Nothing '共通関数オブジェクトを破棄
		frmSH05.gdbSysConnection = Nothing 'システムデータベース接続オブジェクト破棄
		frmSH05.gdbTmpConnection = Nothing '作業用データベース接続オブジェクト破棄
		
		Err.Clear() 'エラークリア
		
	End Function

	Public ReadOnly Property o_Syohin_cd() As String
		Get
			On Error Resume Next 'エラーを抑止
			Err.Clear() 'エラークリア
			
			Return gOut_Syohincd
			
	 	End Get
	End Property

	#Region "Constructor"
	
	'A public default constructor
	Public Sub New()
		' Add initialization code here
	End Sub
	
	#End Region

	#Region "Static constructor"
	
	' This static constructor ensures that the VB6 support library be initialized before using current class.
	Shared Sub New()
		EnsureVB6LibraryInitialization()
	End Sub
	
	#End Region

End Class
