' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ07_Picture

	Public ZZ00_Com As Object 'HITOS共通関数オブジェクト
	Public gdbSysConnection As ADODB.Connection 'システムデータベースオブジェクト
	Public gdbTmpConnection As ADODB.Connection '作業用データベースオブジェクト
	
	'--------------------------------------
	'概要
	'   フォームロード処理
	'担当者
	'   小岩  貴志
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'戻値
	'   なし
	'履歴
	'   2001/08/24  新規作成
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		'画像表示位置の設定
		picLarge.Top = 0
		picLarge.Left = 0
		
		With Me
			'画像読込み
			picLarge.Picture = frmKJ07.imgPhoto.Picture
			
			'フォームサイズの調整
			.Width = picLarge.Width + (.Width - .ScaleWidth)
			.Height = picLarge.Height + (.Height - .ScaleHeight)
		End With
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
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
		
		'EXCLUDED: Me = Nothing
		
	End Sub

End Class
