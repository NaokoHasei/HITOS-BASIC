' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Friend Class frmKJ01_Picture

	Private Sub Form_Load() Handles MyBase.Load
		
		'画像表示位置の設定
		picLarge.Top = 0
		picLarge.Left = 0
		
		'画像読込み
		picLarge.Picture = frmKJ01.picPicture.Picture
		
		'フォームサイズの調整
		Me.Width = picLarge.Width + (Me.Width - Me.ScaleWidth)
		Me.Height = picLarge.Height + (Me.Height - Me.ScaleHeight)
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

End Class
