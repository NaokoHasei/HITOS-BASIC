' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

<System.Runtime.InteropServices.ProgID("hitossub.Sh07001")> _ 
<VB6Object("hitossub.Sh07001")> _
Public Class Sh07001

	'##############################################################################
	'                      ＨＩＴＯＳシステム
	'
	'##############################################################################
	
	'##############################################################################
	'名称   画面オープン（現有車選択）
	'ﾊﾟﾗﾒｰﾀ ：i_FrmID        フォーム名
	'       ：o_gds_frmhed   フレームナンバーHEAD
	'       ：o_gds_frmno    フレームナンバー
	'       ：i_CstCd        お客様コード（省略可）
	'返値   ：SUCCESS        正常
	'       ：FAILURE       異常
	'概要   ：現有車選択画面を起動する。
	'履歴   ：２００１年０９月１１日    新規作成
	'##############################################################################
	Public Function SH07_FormOpen(ByVal objCommon As Object, ByVal dbSysConnection As ADODB.Connection, ByVal dbTmpConnection As ADODB.Connection, ByVal i_FrmID As String, Optional ByVal i_CstCd As String = "") As Short
		
		Dim Ret As Short '返値
		Dim IntBtn As Short 'メッセージの押下ボタン番号
		
		On Error Resume Next 'エラーを抑止
		Err.Clear() 'エラークリア
		
		'グローバル領域にオブジェクトをあげる
		frmSH07.ZZ00_Com = objCommon '共通関数オブジェクトを設定
		frmSH07.gdbSysConnection = dbSysConnection 'システムデータベース接続オブジェクト設定
		frmSH07.gdbTmpConnection = dbTmpConnection '作業用データベース接続オブジェクト設定
		
		'グローバル領域に入力パラメータをあげる
		gFrmID = i_FrmID
		If Len6(i_CstCd) > 0 Then
			gStrCst_cd = i_CstCd
		Else
			gStrCst_cd = ""
		End If
		
		'グローバル領域の出力パラメータを初期化する
		gOut_Frm_hed = ""
		gOut_Frm_no = ""
		
		gErrNum = SUCCESS
		
		'画面を表示する
		frmSH07.Show(VBRUN.FormShowConstants.vbModal)
		If Err.Number <> 0 Then '画面オープン失敗
			objCommon.com_showMessage("K000E26", 0, IntBtn, "現有車選択画面") 'メッセージ表示
			SH07_FormOpen = FAILURE '画面オープン失敗
		Else
			SH07_FormOpen = gErrNum
		End If
		
		'ローカルのオブジェクトを切断する
		objCommon = Nothing '共通関数オブジェクト参照切断
		dbSysConnection = Nothing 'システムデータベース接続オブジェクト切断
		dbTmpConnection = Nothing '作業用データベース接続オブジェクト切断
		
		'グローバル領域のオブジェクトを破棄する
		frmSH07.ZZ00_Com = Nothing '共通関数オブジェクトを破棄
		frmSH07.gdbSysConnection = Nothing 'システムデータベース接続オブジェクト破棄
		frmSH07.gdbTmpConnection = Nothing '作業用データベース接続オブジェクト破棄
		
		Err.Clear() 'エラークリア
		
	End Function

	Public ReadOnly Property o_gds_frmhed() As String
		Get
			On Error Resume Next 'エラーを抑止
			Err.Clear() 'エラークリア
			
			Return gOut_Frm_hed
			
	 	End Get
	End Property

	Public ReadOnly Property o_gds_frmno() As String
		Get
			On Error Resume Next 'エラーを抑止
			Err.Clear() 'エラークリア
			
			Return gOut_Frm_no
			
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
