' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Module mdlUK01

	Public Const PESSIMISTIC As Short = -1
	'排他エラー時の戻り値
	Public Const NORECORD As Short = 2
	'対象レコードなしの戻り値
	
	Public Const KARIKATA As Short = 1
	'借方勘定として処理
	Public Const KASHIKATA As Short = 2
	'貸方勘定として処理
	
	Public Const SENTOU As Short = 1
	'入金管理番号が先頭のとき
	
	Public Const NOCUST As Short = 1
	'ボタン非活性モード：お客様コードなし
	Public Const ONLYCUST As Short = 2
	'ボタン非活性モード・お客様コードのみ
	Public Const CUSTANDNUM As Short = 3
	'ボタン非活性モード：お客様コード、入金管理番号あり
	Public Const SYSTEMERR As Short = 4
	'ボタン非活性モード：システムエラー時
	
	Public Const INITCUST As Short = 1
	'お客様情報の初期化
	Public Const OUTCUST As Short = 2
	'お客様情報の表示
	
	Public Const TOROKU As Short = 1
	'登録処理
	Public Const SAKUJO As Short = 2
	'削除処理
	
	Public Const OK As Short = 1
	'チェックがＯＫの時
	Public Const OFF As Short = 2
	'チェックで異常なとき

	Public nyStoreInf As TYP_STOREINF '店舗情報を格納する構造体の型定義
	
	Public rst As ADODB.RecordSet 'Recordsetオブジェクト
	
	'画面表示状態のデータを格納する変数
	Public gFrmUK01Data As String = "" '画面表示上のデータを格納する
	
	Friend Structure DEPTALL_DATA
	
		'売掛残高管理テーブル構造体
		Public m_cst_cd As String 'お客様コード
		Public m_bus_code As String '取引管理番号
		Public m_dept_cash As Decimal '現金売掛残高
		Public m_dept_crdt As Decimal 'クレジット売掛残高
		Public m_dept_trd As Decimal '下取売掛残高
		Public m_dept_oth As Decimal 'その他売掛残高
		Public m_dept_all As Decimal '売掛残高
	End Structure

	Public gRecDelDate As String = "" '削除日
	Public gRecDelName As String = "" '削除項目名

	'--------------------------------------
	'概要
	'入金処理：桁あふれチェック関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'curAmp   , I , チェックする金額
	'履歴
	'  2001/10/25 新規作成
	'--------------------------------------
	Public Function OverSizeChk(ByRef curAmp As Decimal) As Object
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim btnnum As Short '押下ボタン番号
		
		'表示金額が９９９９９９９９９以上なら
		If curAmp > 999999999 Then
			
			'NULLを返す
			Return Null6

			'表示金額が－９９９９９９９９９以下なら
		ElseIf curAmp < -999999999 Then
			
			'NULLを返す
			Return Null6

		End If
		
		'上記以外なら金額をそのまま返す
		Return curAmp
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：入力チェック関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'chkFlg    , O ,判定結果を格納
	'履歴
	'  2001/10/19 新規作成
	'--------------------------------------
	
	Public Sub InputChk(ByRef chkflg As Short)
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Wk_FrmData As String = Get_FrmUK01Data()
		
		'データ変更の確認
		'初期表示時、または登録後の状態と画面の内容が違っていたら
		'未登録データありの識別を返す
		
		'画面表示上のデータ取得
		
		'退避データとの比較
		If gFrmUK01Data = Wk_FrmData Then
			chkflg = OK '更新個所なし
		Else
			chkflg = OFF '更新個所あり
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：回収日チェック関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'datPayDate      , I ,チェックする日付
	'blnChk          , I ,チェック結果を格納する
	'
	'履歴
	'  2001/10/20 新規作成
	'--------------------------------------
	Public Function PayDateChk(ByRef datPayDate As Date, ByRef blnChk As Boolean) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim chkYearMonth As String = Format6(datPayDate, "YYYYMM") '比較対象の日付の年月部分を格納する
		
		'戻り値初期化
		PayDateChk = FAILURE
		
		'回収日を年月に変換する

		'回収日と管理年月の年月を比較
		If chkYearMonth < nyStoreInf.prCtldate Then '回収日が管理年月より前
			
			'チェック結果にFalseを格納して処理を抜ける
			blnChk = False
			Return SUCCESS
		Else
			blnChk = True
			
		End If
		
		'処理終了
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：0 をＮＵＬＬに変換する関数
	'
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'curKingaku      , I ,　変換対象の金額
	'
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	Public Function NullChang(ByRef curKingaku As Decimal) As String
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'条件が　0　なら
		If curKingaku = 0 Then
			
			Return "NULL"

		End If
		
		Return curKingaku
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：ＮＵＬＬを 0 に変換する関数
	'
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'curKingaku   , I ,　変換対象の金額
	'
	'履歴
	'  2001/10/28 新規作成
	'--------------------------------------
	Public Function ZeroChang(ByRef objKingaku As Object) As Decimal
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'条件が　0　なら
        If TypeOf objKingaku Is String AndAlso (objKingaku Is Nothing OrElse String.Empty.Equals(objKingaku) OrElse IsNull6(objKingaku)) Then
            Return 0
        End If
		
		Return objKingaku
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：コントロール状態設定関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'intMode      , I ,ボタンの非活性を判断する
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	
	Public Sub BtnMode(ByRef intMode As Short)
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim i As Short 'ループカウンタ
		
		Select Case intMode
				
			Case NOCUST 'お客様コードなし
				
				frmUK01.cmdCusSel.Enabled = True
				frmUK01.cmdSel.Enabled = True
				frmUK01.cmdSeimei.Enabled = False
				frmUK01.cmdSet.Enabled = False
				frmUK01.cmdDel.Enabled = False
				frmUK01.cmdMae.Enabled = False
				frmUK01.cmdSita.Enabled = False
				
				For i = 0 To 5
					frmUK01.imNumIn(i).Enabled = False
                    frmUK01.imNumIn(i).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
				Next
				
				frmUK01.txtRyoshu.Enabled = True
				frmUK01.txtRyoshu.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				frmUK01.imKaishuDate.Enabled = True
				frmUK01.imKaishuDate.BorderStyle = Windows.Forms.BorderStyle.Fixed3D

			Case ONLYCUST 'お客様コードのみ
				
				frmUK01.cmdCusSel.Enabled = True
				frmUK01.cmdSel.Enabled = True
				frmUK01.cmdSeimei.Enabled = True
				frmUK01.cmdSet.Enabled = True
				frmUK01.cmdDel.Enabled = False
				frmUK01.cmdMae.Enabled = True
				frmUK01.cmdSita.Enabled = True
				
				For i = 0 To 5
					frmUK01.imNumIn(i).Enabled = True
                    frmUK01.imNumIn(i).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				Next
				
				frmUK01.txtRyoshu.Enabled = True
				frmUK01.txtRyoshu.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				frmUK01.imKaishuDate.Enabled = True
				frmUK01.imKaishuDate.BorderStyle = Windows.Forms.BorderStyle.Fixed3D

			Case CUSTANDNUM 'お客様コード、入金管理番号あり
				
				frmUK01.cmdCusSel.Enabled = True
				frmUK01.cmdSel.Enabled = True
				frmUK01.cmdSeimei.Enabled = True
				frmUK01.cmdSet.Enabled = False
				frmUK01.cmdDel.Enabled = True
				frmUK01.cmdMae.Enabled = False
				frmUK01.cmdSita.Enabled = False
				
				For i = 0 To 5
					frmUK01.imNumIn(i).Enabled = False
                    frmUK01.imNumIn(i).BorderStyle = Windows.Forms.BorderStyle.FixedSingle
				Next
				
				frmUK01.txtRyoshu.Enabled = False
				frmUK01.txtRyoshu.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
				frmUK01.imKaishuDate.Enabled = False
				frmUK01.imKaishuDate.BorderStyle = Windows.Forms.BorderStyle.FixedSingle

			Case SYSTEMERR 'システムエラー時
				
				frmUK01.cmdCusSel.Enabled = False
				frmUK01.cmdSel.Enabled = False
				frmUK01.cmdSeimei.Enabled = False
				frmUK01.cmdSet.Enabled = False
				frmUK01.cmdDel.Enabled = False
				frmUK01.cmdMae.Enabled = False
				frmUK01.cmdSita.Enabled = False
				
				For i = 0 To 5
					frmUK01.imNumIn(i).Enabled = True
                    frmUK01.imNumIn(i).BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				Next
				
				frmUK01.txtRyoshu.Enabled = True
				frmUK01.txtRyoshu.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				frmUK01.imKaishuDate.Enabled = True
				frmUK01.imKaishuDate.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
				
		End Select

	End Sub

	'--------------------------------------
	'概要
	'入金処理：お客様情報表示関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'intMode      , I ,お客様情報に関する項目を状況別に判別するモード。
	'strCst_cd    , I ,お客様コード
	'blnFormChk   , I ,呼び出し元がフォームロードか否かをチェックする。
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	
	Public Function CustSet(ByRef intMode As Short, ByRef strCst_cd As String, Optional ByRef blnFormChk As Boolean = False) As Short

		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim strSQL As String = "" 'ＳＱＬ文
		Dim strFstname1 As String = "" 'お客様姓を格納する
		Dim strLstname1 As String = "" 'お客様名を格納する
		Dim strAddr1 As String = "" 'お客様住所１を格納する
		Dim strAddr2 As String = "" 'お客様住所２を格納する
		Dim strAddr3 As String = "" 'お客様住所３を格納する
		Dim strCstTel As String = "" '電話番号を格納する
		
		Dim btnnum As Short '押下ボタン番号
		Dim Ret As Short 'リターンコード

		'戻り値初期化
		CustSet = FAILURE
		
		Select Case intMode
				
				'お客様に関する表示を初期化
			Case INITCUST
				
				frmUK01.lblCust(0).Text = "" 'お客様名を空白
				frmUK01.lblCust(1).Text = "" 'お客様住所１を空白
				frmUK01.lblCust(2).Text = "" 'お客様住所２を空白
				frmUK01.lblCust(3).Text = "" 'お客様住所３を空白
				frmUK01.lblCust(4).Text = "" '電話番号を空白
				
				'金額入力項目の初期化
				Call initNumIn()
				
				'金額表示項目の初期化
				Call initNumOut()

			Case OUTCUST
				
				'お客様情報を取得するSQL文
				strSQL = "SELECT cst_fstname1,cst_lstname1,cst_addr1,cst_addr2,cst_addr3,cst_tel,del_flg "
				strSQL &= "FROM TTB_CSTSTD "
				strSQL = strSQL & "WHERE cst_cd =" & "" & ZZ00_Com.com_convSQL(strCst_cd) & ""

				'お客様情報テーブルにアクセスする
				Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
				
				'ＤＢエラー処理
				'システムエラーのとき
				If Ret = 3 Then
					
					'Recordsetオブジェクトの解放
					rst = Nothing

					'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける　********
					If blnFormChk = True Then
						
						Exit Function
						
					End If '*********

					'エラーメッセージの表示
					Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "CustSet", CStr(Ret), "お客様情報取得エラー")
					
					Exit Function
					
				End If

				'画面遷移中にお客様基本テーブルの対象レコードに削除フラグが立ったときの処理
				If blnFormChk = True And rst.Fields("del_flg").Value = -1 Then 'フォームロード中で削除フラグが -１
					
					'Recordsetオブジェクトのクローズと解放
					rst.Close()
					rst = Nothing
					
					'各表示項目を初期化する
					frmUK01.lblCust(0).Text = "" 'お客様名を空白
					frmUK01.lblCust(1).Text = "" 'お客様住所１を空白
					frmUK01.lblCust(2).Text = "" 'お客様住所２を空白
					frmUK01.lblCust(3).Text = "" 'お客様住所３を空白
					frmUK01.lblCust(4).Text = "" '電話番号を空白
					
					'金額入力項目の初期化
					Call initNumIn()
					
					'金額表示項目の初期化
					Call initNumOut()

					'対象レコードなしを返す
					Return NORECORD

				End If

				If rst.Fields("del_flg").Value = -1 Then '削除フラグが -１
					
					'Recordsetオブジェクトのクローズと解放
					rst.Close()
					rst = Nothing
					
					'対象レコードなしを返す
					Return NORECORD

				End If

				'各項目をＮＵＬＬチェックして表示
				With rst
					
					If IsNull6(.Fields("cst_fstname1").Value) = True Then
						strFstname1 = ""
					Else
						strFstname1 = .Fields("cst_fstname1").Value
					End If
					
					If IsNull6(.Fields("cst_lstname1").Value) = True Then
						strLstname1 = ""
					Else
						strLstname1 = .Fields("cst_lstname1").Value
					End If
					
					If IsNull6(.Fields("cst_addr1").Value) = True Then
						strAddr1 = ""
					Else
						strAddr1 = .Fields("cst_addr1").Value
					End If
					
					If IsNull6(.Fields("cst_addr2").Value) = True Then
						strAddr2 = ""
					Else
						strAddr2 = .Fields("cst_addr2").Value
					End If
					
					If IsNull6(.Fields("cst_addr3").Value) = True Then
						strAddr3 = ""
					Else
						strAddr3 = .Fields("cst_addr3").Value
					End If
					
					If IsNull6(.Fields("cst_tel").Value) = True Then
						strCstTel = ""
					Else
						strCstTel = .Fields("cst_tel").Value
					End If
					
				End With

				frmUK01.lblCust(0).Text = strFstname1 & "　" & strLstname1 'お客様名
				frmUK01.lblCust(1).Text = strAddr1 'お客様住所１
				frmUK01.lblCust(2).Text = strAddr2 'お客様住所２
				frmUK01.lblCust(3).Text = strAddr3 'お客様住所３
				frmUK01.lblCust(4).Text = strCstTel '電話番号

				'Recordsetオブジェクトのクローズと解放
				rst.Close()
				rst = Nothing
				
		End Select

		'処理終了
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入金処理：入金情報表示関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strPaymng    , I ,入金管理番号
	'datLastupdate   , O ,最終更新日時
	'履歴
	'  2001/10/24 新規作成
	'--------------------------------------
	Public Function NyukinSet(ByRef strPaymng As String, ByRef datLastupdate As Date) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim strSQL As String = "SELECT check_no,pay_date,pay_adv,pay_cash,pay_crdt,pay_trd,pay_oth,pay_disc,pay_sumamt,del_flg,last_update " 'ＳＱＬ文
		Dim strRyoshu As String = "" '領収書番号を格納する
		Dim btnnum As Short '押下ボタン番号
		Dim Ret As Short 'リターンコード

		'戻り値初期化
		NyukinSet = FAILURE
		
		'入金情報を取得するSQL文
		strSQL &= "FROM TTB_PAYMNG "
		strSQL = strSQL & "WHERE paymng_cd =" & "" & ZZ00_Com.com_convSQL(strPaymng) & ""
		
		'入金管理テーブルにアクセスする
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		'システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSet", CStr(Ret), "入金情報取得エラー")
			
			Exit Function
			
		End If
		
		'入金一覧照会からの遷移中に他端末により削除処理（削除フラグの更新）が行われたとき
		If rst.Fields("del_flg").Value = -1 Then
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'正常終了を返す
			Return PESSIMISTIC
			
			'入金一覧照会への遷移前の状態に戻る
			
		End If
		
		'各項目を表示
		frmUK01.lblNyukin.Caption = strPaymng '入金番号を表示

		'領収書番号をヌルチェック
		If IsNull6(rst.Fields("check_no").Value) = True Then
			strRyoshu = ""
		Else
			strRyoshu = rst.Fields("check_no").Value
		End If

		'各項目を表示
		With rst
			
			frmUK01.txtRyoshu.Text = strRyoshu '領収書番号を表示
			frmUK01.imKaishuDate.Value = .Fields("pay_date").Value '入金年月日を表示
			frmUK01.imNumOut(0).Value = ZeroChang(.Fields("pay_sumamt").Value) '入金合計を表示
			frmUK01.imNumIn(0).Value = ZeroChang(.Fields("pay_adv").Value) '前受金充当額を表示
			frmUK01.imNumIn(1).Value = ZeroChang(.Fields("pay_cash").Value) '現金入金額を表示
			frmUK01.imNumIn(2).Value = ZeroChang(.Fields("pay_crdt").Value) 'クレジット入金額を表示
			frmUK01.imNumIn(3).Value = ZeroChang(.Fields("pay_trd").Value) '下取車入金額を表示
			frmUK01.imNumIn(4).Value = ZeroChang(.Fields("pay_oth").Value) 'その他入金額を表示
			frmUK01.imNumIn(5).Value = ZeroChang(.Fields("pay_disc").Value) '回収時値引を表示
			
			'最終更新日時を格納
			datLastupdate = .Fields("last_update").Value
			
		End With
		
		'Recordsetオブジェクトのクローズと解放
		rst.Close()
		rst = Nothing
		
		'処理終了
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：入力項目初期化関数:入力項目に０を設定する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	
	Public Sub initNumIn()
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim i As Short 'ループカウンタ
		
		For i = 0 To 5
			frmUK01.imNumIn(i).Value = 0
		Next
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：表示項目初期化関数:表示項目に０と空白を設定する
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	
	Public Sub initNumOut()

		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()

		Dim i As Short 'ループカウンタ

		'金額表示欄に０をセット
		For i = 0 To 6
			frmUK01.imNumOut(i).Value = 0
			frmUK01.imNumOut(i).Tag = 0
		Next

		'入金後差引き売掛金額に空白をセット
		frmUK01.imNumOut(7).Value = 0
		frmUK01.imNumOut(7).Tag = 0
		
	End Sub

	'--------------------------------------
	'概要
	'入金処理：前受金残高表示関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCustCode    , I ,お客様コード
	'curMaeSum      , O ,前受金残高
	'datLastupdate  , O ,最終更新日時
	'履歴
	'  2001/10/18 新規作成
	'--------------------------------------
	Public Function getMaeZan(ByRef strCustCode As String, ByRef curMaeSum As Decimal, ByRef datLastupdate As Date, Optional ByRef blnFormChk As Boolean = False) As Short
		
		'エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnFlg As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "SELECT " 'ＳＱＬ文
		
		getMaeZan = FAILURE
		
		'０で初期化
		curMaeSum = 0

		'前受金残高と最終更新日時を取得するＳＱＬ文
		strSQL &= "TTB_ADVMNG.advrst_amt, " '前受金残高
		strSQL &= "TTB_ADVMNG.last_update " '最終更新日時
		strSQL &= "FROM TTB_ADVMNG "
		strSQL = strSQL & "WHERE TTB_ADVMNG.cst_cd = " & "" & ZZ00_Com.com_convSQL(strCustCode) & "" 'お客様コード

		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		Select Case Ret
				
				'ＤＢに対象レコードが存在しないとき
			Case 1
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'前受金残高に０を表示
				frmUK01.imNumOut(1).Value = curMaeSum
				
				datLastupdate = EmptyDate6
				
				Return SUCCESS

				'システムエラーのとき
			Case 3
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける
				If blnFormChk = True Then
					
					Exit Function
					
				End If
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnFlg, "UK01", "getMaeZan", CStr(Ret), "前受金情報取得エラー")
				Exit Function
				
		End Select
		
		With rst
			'ロストフォーカス計算のため格納
			curMaeSum = ZeroChang(.Fields("advrst_amt").Value)
			
			datLastupdate = .Fields("last_update").Value
			
		End With
		
		'前受金残高の表示
		frmUK01.imNumOut(1).Value = curMaeSum
		
		'Recordsetオブジェクトのクローズと解放
		rst.Close()
		rst = Nothing
		
		'処理終了
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：売掛金残高表示関数
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCustCode , I ,お客様コード
	'curUriSum   , O ,売掛金合計
	'履歴
	'  2001/10/19 新規作成
	'  2001/12/13 残高取得方法の変更（テーブルの追加）
	'--------------------------------------
	Public Function getUriZan(ByRef strCstcd As String, ByRef curUriSum As Decimal, Optional ByRef blnFormChk As Boolean = False) As Short
		
		'----エラートラップと初期化
		On Error Resume Next
		Err.Clear()
		
		'----変数定義
		Dim i As Short 'カウンタ変数
		Dim Ret As Short 'リターン値
		Dim btnnum As Short 'ボタンナンバー返却
		Dim strSQL As String = "SELECT * " 'ＳＱＬ文
		Dim rst As ADODB.RecordSet 'レコードセットオブジェクト
		Dim rsUrizan As ADODB.RecordSet '売上金残高レコードセットオブジェクト
		Dim MaxKanriNo As String = "" '締め月までの最大取引管理番号
		Dim GetUrizanData As mdlUK01.DEPTALL_DATA '売掛金残高構造体
		Dim AccountCode(4) As Integer '勘定科目コードを格納する
		Dim UrikakeZan(4) As Decimal '各売掛残高を格納する
		Dim WkKanriDate As String = "" '管理年月
		
		'----戻り値の初期化
		getUriZan = FAILURE
		
		'**************************************************
		'*  売掛残高管理テーブルよりデータ取得
		'**************************************************
		'----売掛残高管理テーブルより売掛残高を取得
		'売掛残高管理テーブルで管理している、お客様の売掛金残高を取得する
		strSQL &= "FROM TTB_DEPTALL "
		strSQL &= "WHERE "
		strSQL = strSQL & "cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " "
		
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rsUrizan)
		
		'----売掛金残高取得ＳＱＬの発行
		'ＤＢエラーチェック処理
		Select Case Ret
			Case 0
				'====================
				'正常取得
				'====================
				With GetUrizanData
					.m_cst_cd = rsUrizan.Fields("cst_cd").Value
					.m_bus_code = rsUrizan.Fields("bus_code").Value
					.m_dept_cash = rsUrizan.Fields("dept_cash").Value
					.m_dept_crdt = rsUrizan.Fields("dept_crdt").Value
					.m_dept_trd = rsUrizan.Fields("dept_trd").Value
					.m_dept_oth = rsUrizan.Fields("dept_oth").Value
					.m_dept_all = rsUrizan.Fields("dept_all").Value
				End With
			Case 1
				'====================
				'取得データなし
				'====================
				With GetUrizanData
					.m_cst_cd = strCstcd
					.m_bus_code = ""
					.m_dept_cash = 0
					.m_dept_crdt = 0
					.m_dept_trd = 0
					.m_dept_oth = 0
					.m_dept_all = 0
				End With
				
			Case 3
				'====================
				'システムエラー
				'====================
				rsUrizan = Nothing
				
				'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける
				If blnFormChk = True Then
					Exit Function
				End If
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "getUriZan", CStr(Ret), "売掛残高管理テーブルデータ取得エラー")
				
				Exit Function
		End Select
		
		'///////////注意//////////
		'rsUrizanのレコードセットは更新処理で使用するので解放しない
		'////////////////////////

		'**************************************************
		'*  取引管理テーブルよりデータ取得
		'**************************************************
		'----勘定科目コードの設定
		AccountCode(1) = 1031 '売掛現金
		AccountCode(2) = 1032 '売掛クレジット
		AccountCode(3) = 1033 '売掛下取
		AccountCode(4) = 1039 '売掛その他
		
		'----各売掛金の残高を算出する
		For i = 1 To 4
			
			'各売掛金残高を取得するＳＱＬ文
			strSQL = "SELECT IIF(Isnull(sum(TTB_TRDINFMNG.buycrd_amt)),0,sum(TTB_TRDINFMNG.buycrd_amt))" & "-IIF(Isnull(sum(TTB_TRDINFMNG.slscrd_amt)),0,sum(TTB_TRDINFMNG.slscrd_amt)) as Zandaka "
			strSQL &= "FROM TTB_TRDINFMNG "
			strSQL = strSQL & "WHERE cst_cd = " & "" & ZZ00_Com.com_convSQL(strCstcd) & ""
			strSQL &= "AND spr1 = '0' "
			strSQL = strSQL & "AND (buycrd_cd =" & AccountCode(i) & " OR slscrd_cd=" & AccountCode(i) & ") "
			
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
			'売掛残高TBLのMAX管理番号を[日付]+[取引管理番号]に変更
			'売掛残高テーブルに売掛残高が管理してある場合は、管理している以降のデータを取引管理から取得する
			If GetUrizanData.m_bus_code <> "" Then
				strSQL = strSQL & "AND FORMAT(CStr(trd_date),'YYYYMMDD') & CStr(trdmng_cd) > '" & GetUrizanData.m_bus_code & "'"
			End If
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////

			'取引管理テーブルにアクセスする
			Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
			
			'ＤＢエラー処理
			Select Case Ret
				Case 0
					'====================
					'正常取得
					'====================
					UrikakeZan(i) = rst.Fields("Zandaka").Value
					
				Case 1
					'====================
					'取得データなし
					'====================
					UrikakeZan(i) = 0
					
				Case 3
					'====================
					'システムエラー
					'====================
					rst = Nothing
					rsUrizan = Nothing
					
					'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける
					If blnFormChk = True Then
						Exit Function
					End If
					
					'エラーメッセージの表示
					Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "getUriZan", CStr(Ret), "取引管理テーブルデータ取得エラー")
					
					Exit Function
			End Select
			
		Next
		
		rst = Nothing
		
		'**************************************************
		'*  売掛残高の計算
		'**************************************************
		'----売掛残高の計算
		UrikakeZan(1) += GetUrizanData.m_dept_cash '現金
		UrikakeZan(2) += GetUrizanData.m_dept_crdt 'クレジット
		UrikakeZan(3) += GetUrizanData.m_dept_trd '下取
		UrikakeZan(4) += GetUrizanData.m_dept_oth 'その他
		
		'----画面の各売掛残高に表示して売掛金合計を求める
		curUriSum = 0
		For i = 1 To 4
			frmUK01.imNumOut(i + 2).Value = OverSizeChk(UrikakeZan(i))
			curUriSum += UrikakeZan(i)
		Next
		
		'----売掛金合計を画面に表示する
		frmUK01.imNumOut(2).Value = OverSizeChk(curUriSum)
		
		'----桁あふれ表示でNULLをValueプロパティに設定するので、別に売掛金額合計を確保
		frmUK01.imNumOut(2).Tag = curUriSum
		
		'**************************************************
		'*  店舗情報テーブルより管理年月を取得
		'**************************************************
		'管理年月の変換
		WkKanriDate = nyStoreInf.prCtldate
		WkKanriDate = Format6(WkKanriDate, "0000/00")
		
		'**************************************************
		'*  売掛残高管理テーブル更新処理
		'**************************************************
		'**************************************************
		'*  取引管理番号最大値取得
		'**************************************************
		'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
		'----取引管理テーブルデータ取得
		'取引管理テーブルより月締めされた月までの最大取引管理番号を取得する
		strSQL = "SELECT MAX(FORMAT(trd_date,'YYYYMMDD') & trdmng_cd) AS MaxNo "
		strSQL &= "FROM TTB_TRDINFMNG "
		strSQL &= "WHERE "
		strSQL = strSQL & "cst_cd = " & ZZ00_Com.com_convSQL(strCstcd) & " AND "
		strSQL = strSQL & "FORMAT(trd_date,'YYYYMM') < FORMAT('" & WkKanriDate & "','YYYYMM')"
		'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
		
		'----最大取引管理番号取得ＳＱＬの発行
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラーチェック処理
		Select Case Ret
			Case 0
				'====================
				'正常取得
				'====================
				If IsNull6(rst.Fields("MaxNo").Value) = True Then
					MaxKanriNo = ""
				Else
					'最大管理番号[日付]+[取引管理番号]
					MaxKanriNo = rst.Fields("MaxNo").Value
				End If
			Case 1
				'====================
				'取得データなし
				'====================
				MaxKanriNo = ""
				
			Case 3
				'====================
				'システムエラー
				'====================
				rst = Nothing
				rsUrizan = Nothing
				
				'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける
				If blnFormChk = True Then
					Exit Function
				End If
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "getUriZan", CStr(Ret), "取引管理番号最大値取得エラー")
				
				Exit Function
		End Select
		
		rst = Nothing
		
		'**************************************************
		'*  更新処理要否の判定
		'**************************************************
		'----更新処理要否の判定
		'取得した取引管理テーブルの取引管理番号と売掛残高管理テーブルの
		'取引管理番号が等しい場合は、既に更新処理済のため更新処理を行わない
		If MaxKanriNo = GetUrizanData.m_bus_code Then
			rsUrizan = Nothing
			Return SUCCESS
		End If
		
		'締め月までに売掛が発生していない場合は、更新処理を行わない
		'（更新データは締め月までのデータを対象とする）
		If MaxKanriNo = "" Then
			rsUrizan = Nothing
			Return SUCCESS
		End If
		
		'**************************************************
		'*  更新データの取得
		'**************************************************
		'----更新データの取得
		'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_S/////
		'最大管理番号を10→18桁(日付+管理番号)に変更
		'売掛残高管理テーブルにお客様のレコードが存在しない時には、
		'取引管理番号を仮に[000000000000000000]を入れる
		If GetUrizanData.m_bus_code = "" Then
			GetUrizanData.m_bus_code = "000000000000000000"
		End If
		
		For i = 1 To 4
			
			'各売掛金残高を取得するＳＱＬ文
			strSQL = "SELECT IIF(Isnull(sum(TTB_TRDINFMNG.buycrd_amt)),0,sum(TTB_TRDINFMNG.buycrd_amt))" & "-IIF(Isnull(sum(TTB_TRDINFMNG.slscrd_amt)),0,sum(TTB_TRDINFMNG.slscrd_amt)) as Zandaka "
			strSQL &= "FROM TTB_TRDINFMNG "
			strSQL = strSQL & "WHERE cst_cd = " & "" & ZZ00_Com.com_convSQL(strCstcd) & " "
			strSQL &= "AND spr1 = '0' "
			strSQL = strSQL & "AND (buycrd_cd =" & AccountCode(i) & " OR slscrd_cd=" & AccountCode(i) & ") "
			'///// 2003/04/02 江崎 Ver2.01 売掛故障　対応_S/////
			strSQL = strSQL & "AND FORMAT(trd_date,'YYYYMMDD') & trdmng_cd BETWEEN "
			strSQL = strSQL & "'" & Format6(VB.Left(GetUrizanData.m_bus_code, 17) & CStr(CShort(VB.Right(GetUrizanData.m_bus_code, 1) + 1)), "000000000000000000") & "' AND '" & MaxKanriNo & "'"
			'///// 2003/04/02 江崎 Ver2.01 売掛故障　対応_E/////
			'///// 2002/11/25 江崎 Ver2.01 売掛故障　対応_E/////
			
			'取引管理テーブルにアクセスする
			Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
			
			'ＤＢエラー処理
			Select Case Ret
					'正常時は残高表示する
				Case 0
					'====================
					'正常取得
					'====================
					UrikakeZan(i) = rst.Fields("Zandaka").Value
					
				Case 1
					'====================
					'取得データなし
					'====================
					UrikakeZan(i) = 0
					
				Case 3
					'====================
					'システムエラー
					'====================
					rst = Nothing
					rsUrizan = Nothing
					
					'フォームロードからの呼び出しのときはエラーメッセージを出さずに処理を抜ける
					If blnFormChk = True Then
						Exit Function
					End If
					
					'エラーメッセージの表示
					Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "getUriZan", CStr(Ret), "更新データ取得エラー")
					
					Exit Function
			End Select
			
		Next
		
		rst = Nothing
		
		'**************************************************
		'*  売掛金残高更新処理
		'**************************************************
		'=========================
		'トランザクションの開始
		'=========================
		SysDb.BeginTrans()
		
		'=========================
		'更新処理
		'=========================
		With rsUrizan
			
			'現在、売掛管理テーブルに無い場合は、新規追加を行う
			If GetUrizanData.m_bus_code = "000000000000000000" Then
				.AddNew()
				.Fields("cst_cd").Value = strCstcd
			End If
			
			'更新処理
			.Fields("bus_code").Value = MaxKanriNo
			.Fields("dept_cash").Value = UrikakeZan(1) + GetUrizanData.m_dept_cash '現金
			.Fields("dept_crdt").Value = UrikakeZan(2) + GetUrizanData.m_dept_crdt 'クレジット
			.Fields("dept_trd").Value = UrikakeZan(3) + GetUrizanData.m_dept_trd '下取
			.Fields("dept_oth").Value = UrikakeZan(4) + GetUrizanData.m_dept_oth 'その他
			.Fields("dept_all").Value = UrikakeZan(1) + UrikakeZan(2) + UrikakeZan(3) + UrikakeZan(4) + GetUrizanData.m_dept_all 'その他
			.Update()
		End With
		
		'=========================
		'エラーチェック
		'=========================
		If Err.Number <> 0 Then
			'=========================
			'異常終了
			'=========================
			SysDb.RollbackTrans() '*****ロールバック
			rsUrizan = Nothing
			
			If blnFormChk = True Then 'フォームロード時はエラーメッセージを出力しない
				Exit Function
			End If
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "getUriZan", CStr(Ret), "売掛金残高更新エラー")
		Else
			'=========================
			'正常終了
			'=========================
			SysDb.CommitTrans() '*****コミット
			rsUrizan = Nothing
			Return SUCCESS
		End If
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：入金管理テーブル登録時レコード追加関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCstcd       , I ,お客様コード
	'strPaymng      , O ,入金管理番号
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function NyukinSetIns(ByRef strCstcd As String, ByRef strPaymng As String) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "SELECT ('N'+ Format(Cstr(Clng(MID(IIF(IsNull(MAX(TTB_PAYMNG.paymng_cd)),'N000000000',MAX(TTB_PAYMNG.paymng_cd)),2,8)+1))+'0','000000000')) AS NyukinKanriBango" 'ＳＱＬ文
		Dim strRyoshu As String = "" '領収書番号を格納する
		Dim strNSIPaymng As String = "" '採番した入金管理番号を格納する
		Dim sChkStr As String = ""

		'戻り値の設定
		NyukinSetIns = FAILURE

		'入金管理番号を下1桁が０のなかでのＭＡＸ値＋１０で採番するＳＱＬ
		strSQL &= " FROM TTB_PAYMNG"

		'入金管理番号を取得
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'エラー処理
		If Ret = 3 Then
			
			'Recordsetオブジェクトのクローズと解放
			rst.Close()
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSetIns", CStr(Err.Number), "入金管理番号採番エラー")
			
			Exit Function
			
		End If
		
		'入金管理番号を格納する
		With rst
			
			strPaymng = .Fields("NyukinKanriBango").Value
			
		End With

		'レコード追加のSQL文
		strSQL = "INSERT INTO TTB_PAYMNG "
		strSQL &= "(paymng_cd,cst_cd,check_no,pay_date,pay_adv,pay_cash,pay_crdt,pay_trd,pay_oth,pay_disc,pay_sumamt,del_flg,last_update)"
		strSQL &= " VALUES ("
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strPaymng) & ","
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strCstcd) & ","
		strSQL = strSQL & ZZ00_Com.com_convSQL(frmUK01.txtRyoshu.Text) & "," '領収書番号
		strSQL = strSQL & "#" & Format6(frmUK01.imKaishuDate.Value, "YYYY/MM/DD") & "#," '回収日
		strSQL = strSQL & frmUK01.imNumIn(0).Value & "," '前受金充当額
		strSQL = strSQL & frmUK01.imNumIn(1).Value & "," '現金入金額
		strSQL = strSQL & frmUK01.imNumIn(2).Value & "," 'クレジット入金額
		strSQL = strSQL & frmUK01.imNumIn(3).Value & "," '前受金充当額
		strSQL = strSQL & frmUK01.imNumIn(4).Value & "," '下取車入金額
		strSQL = strSQL & frmUK01.imNumIn(5).Value & "," 'その他入金額
		strSQL = strSQL & frmUK01.imNumOut(0).Value + frmUK01.imNumIn(0).Value & "," '入金合計額
		strSQL = strSQL & 0 & "," '削除フラグ
		strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" & ")" '最終更新日時

		'入金管理テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理：キー重複エラー（他端末更新済時）
		If Ret = 2 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E28", frmUK01.hWnd, btnnum)
			
			'排他エラーを返す
			Return PESSIMISTIC

		End If

		'ＤＢエラー処理：システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSetIns", CStr(Err.Number), "入金管理テーブル追加エラー")
			
			Exit Function
			
		End If
		
		'###2001/12/16 INSERT(S)###
		'###2001/12/21 UPDATE(S)###　'共通化のため修正
		'無効化請求書チェック
		Ret = ZZ00_Com.com_SeikyuCheck(SysDb, strCstcd, frmUK01.imKaishuDate.Value, frmUK01.hWnd, sChkStr)
		
		'キー重複エラー（他端末更新済時）処理
		If Ret = 2 Then
			'Recordsetオブジェクトの解放
			rst = Nothing
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E28", frmUK01.hWnd, btnnum)
			'排他エラーを返す
			Return PESSIMISTIC
		End If
		'エラー処理
		If Ret = 3 Then
			'Recordsetオブジェクトの解放
			rst = Nothing
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSetIns", CStr(Err.Number), "売上管理テーブルアクセスエラー")
			Exit Function
		End If
		''     End If
		'###2001/12/16 INSERT(E)###
		'###2001/12/21 UPDATE(E)###

		'売上管理テーブルへのレコード追加
		'レコード追加のSQL文
		strSQL = "INSERT INTO TTB_SELLMNG (bus_code, cst_cd) " & "VALUES (" & ZZ00_Com.com_convSQL(strPaymng) & ", " & ZZ00_Com.com_convSQL(strCstcd) & ")"
		
		'売上管理テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理：キー重複エラー（他端末更新済時）
		If Ret = 2 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E28", frmUK01.hWnd, btnnum)
			
			'排他エラーを返す
			Return PESSIMISTIC

		End If

		'ＤＢエラー処理：システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSetIns", CStr(Err.Number), "入金管理テーブル追加エラー")
			
			Exit Function
			
		End If

		'処理終了
		Return SUCCESS
		
	End Function

	'--------------------------------------
	'概要
	'入金処理：入金管理テーブル削除時レコード追加関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCstcd       , I ,お客様コード
	'strPaymng      , I ,入金管理番号
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function NyukinDelIns(ByRef strCstcd As String, ByRef strPaymng As String) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "INSERT INTO TTB_PAYMNG (paymng_cd,cst_cd,check_no,pay_date,pay_adv,pay_cash,pay_crdt,pay_trd,pay_oth,pay_disc,pay_sumamt,del_flg,last_update)" 'ＳＱＬ文
		Dim strNewPaymng As String = "N" & Format6(CStr(CInt(Mid(strPaymng, 2, 10)) + 1), "000000000") '追加するレコードの入金管理番号
		Dim sChkStr As String = ""

		'戻り値の設定
		NyukinDelIns = FAILURE
		
		'追加するレコードの入金管理番号を採番する

		'レコード追加のSQL文
		strSQL &= "VALUES ("
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strNewPaymng) & ","
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strCstcd) & "," 'お客様コード
		strSQL = strSQL & ZZ00_Com.com_convSQL(frmUK01.txtRyoshu.Text) & "," '領収書番号
		strSQL = strSQL & "#" & Format6(gRecDelDate, "YYYY/MM/DD") & "#," '回収日
		strSQL = strSQL & -frmUK01.imNumIn(0).Value & "," '前受金充当額
		strSQL = strSQL & -frmUK01.imNumIn(1).Value & "," '現金入金額
		strSQL = strSQL & -frmUK01.imNumIn(2).Value & "," 'クレジット入金額
		strSQL = strSQL & -frmUK01.imNumIn(3).Value & "," '前受金充当額
		strSQL = strSQL & -frmUK01.imNumIn(4).Value & "," '下取車入金額
		strSQL = strSQL & -frmUK01.imNumIn(5).Value & "," 'その他入金額
		strSQL = strSQL & -frmUK01.imNumOut(0).Value & "," '入金合計額
		strSQL = strSQL & -1 & "," '削除フラグ
		strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#)" '最終更新日時
		
		'入金管理テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理：キー重複エラー（他端末更新済時）
		If Ret = 2 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
			
			'排他エラーを返す
			Return PESSIMISTIC

		End If
		
		'ＤＢエラー処理：システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinDelIns", CStr(Ret), "入金管理テーブル削除時追加エラー")
			
			Exit Function
			
		End If
		
		'###2001/12/16 INSERT(S)###
		'無効化請求書チェック
		Ret = ZZ00_Com.com_SeikyuCheck(SysDb, strCstcd, frmUK01.imKaishuDate.Value, frmUK01.hWnd, sChkStr)
		
		'キー重複エラー（他端末更新済時）処理
		If Ret = 2 Then
			'Recordsetオブジェクトの解放
			rst = Nothing
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
			'排他エラーを返す
			Return PESSIMISTIC
		End If
		If Ret = 3 Then
			'Recordsetオブジェクトの解放
			rst = Nothing
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinDelIns", CStr(Ret), "売上管理テーブルアクセスエラー")
			Exit Function
		End If
		
		'売上管理テーブルからのレコード削除
		'レコード追加のSQL文
		strSQL = "DELETE FROM TTB_SELLMNG " & "WHERE bus_code = " & ZZ00_Com.com_convSQL(strPaymng) & ""
		
		'売上管理テーブルから削除する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理：キー重複エラー（他端末更新済時）
		If Ret = 2 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000E28", frmUK01.hWnd, btnnum)
			
			'排他エラーを返す
			Return PESSIMISTIC

		End If

		'ＤＢエラー処理：システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinSetIns", CStr(Err.Number), "入金管理テーブル追加エラー")
			
			Exit Function
			
		End If
		'###2001/12/16 INSERT(E)###

		'戻り値の設定
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入金処理：入金管理テーブル更新関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strPaymng      , I ,入金管理番号
	'strCstcd       , I ,お客様コード
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function NyukinUpd(ByRef strPaymng As String, ByRef strCstcd As String, ByRef datLastupdate As Date) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "SELECT last_update FROM TTB_PAYMNG " 'ＳＱＬ文
		
		'戻り値の設定
		NyukinUpd = FAILURE
		
		'最終更新日時取得のためのＳＱＬ文
		strSQL = strSQL & "WHERE paymng_cd =" & "" & ZZ00_Com.com_convSQL(strPaymng) & "" '条件式
		
		'最終更新日時を取得する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		'システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinUpd", CStr(Ret), "入金情報最終更新日時取得エラー")
			
			Exit Function
			
		End If

		'最終更新日時を比較して入金管理テーブルのレコードに更新があったかどうかを判定する
		If Format6(datLastupdate, "YYYY/MM/DD hh:mm:ss") <> Format6(rst.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") Then
			
			'Recordsetオブジェクトのクローズと解放
			rst.Close()
			rst = Nothing
			
			'メッセージの表示
			Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
			
			Return PESSIMISTIC

		End If

		'レコード更新のSQL文
		strSQL = "UPDATE TTB_PAYMNG "
		strSQL = strSQL & "SET del_flg =" & -1 & "," '削除フラグ
		strSQL = strSQL & " last_update =" & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
		strSQL = strSQL & "WHERE paymng_cd =" & "" & ZZ00_Com.com_convSQL(strPaymng) & "" '条件式
		
		'入金管理テーブルを更新する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		
		Select Case Ret
				
				'排他エラーのとき
			Case 2
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
				
				Return PESSIMISTIC

				'システムエラーのとき
			Case 3
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "NyukinUpd", CStr(Err.Number), "入金管理テーブル更新エラー")
				
				Exit Function
				
		End Select

		'戻り値の設定
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入金処理：前受金テーブル更新関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'intMode        , I ,登録、削除モード
	'strCstcd       , I ,お客様コード
	'datLastUpDate  , I ,最終更新日時
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function MaeukeUpd(ByRef intMode As Short, ByRef strCstcd As String, ByRef datLastupdate As Date) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "SELECT (last_update) FROM TTB_ADVMNG " 'ＳＱＬ文
		
		'戻り値の設定
		MaeukeUpd = FAILURE
		
		'最終更新日時取得のためのＳＱＬ文
		strSQL = strSQL & "WHERE cst_cd =" & "" & ZZ00_Com.com_convSQL(strCstcd) & "" '条件式

		'最終更新日時を取得する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		If Ret = 3 Then
			
			Exit Function
			
		End If
		
		'最終更新日時を比較して前受金テーブルのレコードに更新があったかどうかを判定する
		If Format6(datLastupdate, "YYYY/MM/DD hh:mm:ss") <> Format6(rst.Fields("last_update").Value, "YYYY/MM/DD hh:mm:ss") Then
			
			'Recordsetオブジェクトのクローズと解放
			rst.Close()
			rst = Nothing
			
			'メッセージの表示
			Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
			
			Return PESSIMISTIC

		End If

		'レコード更新のSQL文
		strSQL = "UPDATE TTB_ADVMNG "
		
		If intMode = TOROKU Then '登録時
			
			strSQL = strSQL & "SET advpay_amt =IIF(IsNull(advpay_amt),0,advpay_amt) +" & NullChang(ByVal6(frmUK01.imNumIn(0).Value)) & "," '払出金額
			strSQL = strSQL & "advrst_amt =" & "IIF(IsNull(advrst_amt),0,advrst_amt) -" & NullChang(ByVal6(frmUK01.imNumIn(0).Value)) & "," '前受金残高
			
		End If
		
		If intMode = SAKUJO Then '削除時
			
			strSQL = strSQL & "SET advpay_amt =" & "IIF(IsNull(advpay_amt),0,advpay_amt) -" & NullChang(ByVal6(frmUK01.imNumIn(0).Value)) & "," '払出金額
			strSQL = strSQL & "advrst_amt =" & "IIF(IsNull(advrst_amt),0,advrst_amt) +" & NullChang(ByVal6(frmUK01.imNumIn(0).Value)) & "," '前受金残高
			
		End If
		
		strSQL = strSQL & "last_update =" & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
		strSQL = strSQL & " WHERE cst_cd =" & "" & ZZ00_Com.com_convSQL(strCstcd) & "" '条件式

		'前受金テーブルを更新する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		Select Case Ret
				
				'排他エラーのとき
			Case 2
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				If intMode = TOROKU Then '登録時
					
					'エラーメッセージの表示
					Call ZZ00_Com.com_showMessage("UK00E02", frmUK01.hWnd, btnnum)
					
				End If
				
				If intMode = SAKUJO Then '削除時
					
					'エラーメッセージの表示
					Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
					
				End If
				
				Return PESSIMISTIC

				'システムエラーのとき
			Case 3
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "MaeukeUpd", CStr(Ret), "前受金テーブル更新エラー")
				
				Exit Function
				
		End Select

		'戻り値の設定
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入金処理：前受金履歴テーブルレコード追加関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'intMode        , I ,登録か削除かを判別
	'strPaymng      , I ,入金管理番号
	'strCstcd       , I ,お客様コード
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function MaeukeRirekiIns(ByRef intMode As Short, ByRef strPaymng As String, ByRef strCstcd As String) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "INSERT INTO HTB_ADVMNG " 'ＳＱＬ文

		'戻り値の設定
		MaeukeRirekiIns = FAILURE

		'レコード追加のSQL文
		strSQL &= "(advhst_cd,advmng_cd,cst_cd,adv_date,advpay_amt,advrst_amt,del_flg,last_update)"

		If intMode = TOROKU Then '登録時
			
			strSQL = strSQL & " SELECT (Format(Cstr(Clng(MID(MAX(HTB_ADVMNG.advhst_cd),1,9)+1))+'0','0000000000'))," '前受金履歴番号
			
		End If
		
		If intMode = SAKUJO Then '削除時
			
			strSQL = strSQL & " SELECT (Format(Cstr(Clng(MAX(HTB_ADVMNG.advhst_cd))+1),'0000000000')),"
			
		End If
		
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strPaymng) & "," '前受金番号(入金管理番号）
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strCstcd) & "," 'お客様コード
		
		If intMode = TOROKU Then '登録時
			
			strSQL = strSQL & "#" & Format6(frmUK01.imKaishuDate.Value, "YYYY/MM/DD") & "#," '回収日
			strSQL = strSQL & NullChang(ByVal6(frmUK01.imNumIn(0).Value)) & "," '払出金額
			strSQL = strSQL & CStr(frmUK01.imNumOut(1).Value) & "," '前受金残高
			strSQL = strSQL & 0 & "," '削除フラグ
			strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
			strSQL &= " FROM HTB_ADVMNG"
			
		End If
		
		If intMode = SAKUJO Then '削除時
			
			'        strSQL = strSQL & "#" & Format(Now, "YYYY/MM/DD") & "#,"                                '回収日
			strSQL = strSQL & "#" & Format6(gRecDelDate, "YYYY/MM/DD") & "#," '回収日
			strSQL = strSQL & NullChang(-frmUK01.imNumIn(0).Value) & "," '払出金額
			strSQL = strSQL & NullChang(frmUK01.imNumIn(0).Value + frmUK01.imNumOut(1).Value) & "," '前受金残高
			strSQL = strSQL & 0 & "," '削除フラグ
			strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
			strSQL &= ""
			strSQL &= " FROM HTB_ADVMNG "
			strSQL = strSQL & "WHERE cst_cd= " & ZZ00_Com.com_convSQL(strCstcd) & ""
		End If

		'前受金履歴テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)

        'modified yukuta start
        'ＤＢエラー処理
        Select Ret

            Case 2      '排他エラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)

                Exit Function

                'modified yukuta end
            Case 3      'システムエラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "MaeukeRirekiIns", CStr(Err.Number), "前受金履歴テーブル追加エラー")

                Exit Function

        End Select

        '戻り値の設定
        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'入金処理：取引管理テーブル登録時レコード追加関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'intKashiKari   , I , 借方か貸方か判断する（必ず指定）
	'intMode        , I , 登録か削除か判断する（必ず指定）
	'strTrdmng      , I , 取引管理番号
	'strCstcd       , I , お客様コード
	'curAmp         , I , 金額
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	
	Public Function TorihikiIns(ByRef intKashiKari As Short, ByRef intMode As Short, ByRef strPaymng As String, ByRef strCstcd As String, ByRef AccountCode As Integer, ByRef curAmp As Decimal) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "INSERT INTO TTB_TRDINFMNG " 'ＳＱＬ文
		
		'戻り値の設定
		TorihikiIns = FAILURE

		'レコード追加のSQL文
		strSQL &= "(trdmng_cd,trd_date,cst_cd,"
		
		'借方勘定のとき
		If intKashiKari = KARIKATA Then
			strSQL &= "buycrd_cd,buycrd_amt," '借方勘定項目コード、借方金額
		End If
		
		'貸方勘定のとき
		If intKashiKari = KASHIKATA Then
			strSQL &= "slscrd_cd,slscrd_amt," '貸方勘定項目コード、貸方金額
		End If
		
		strSQL &= "chk_no, mng_date, spr1, last_update)"
		strSQL = strSQL & " SELECT (Format(Cstr(Clng(MID(IIF(IsNull(MAX(TTB_TRDINFMNG.trdmng_cd)),'0000000000',MAX(TTB_TRDINFMNG.trdmng_cd)),1,9)+1))+'0','0000000000'))," '取引管理番号
		strSQL = strSQL & "#" & Format6(frmUK01.imKaishuDate.Value, "YYYY/MM/DD") & "#," '確定年月日
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strCstcd) & "," 'お客様コード
		strSQL = strSQL & AccountCode & "," '勘定項目コード
		strSQL = strSQL & NullChang(curAmp) & "," '金額
		strSQL = strSQL & "" & ZZ00_Com.com_convSQL(strPaymng) & "," '伝票番号（入金管理番号）
		strSQL = strSQL & "'" & CStr(Format6(frmUK01.imKaishuDate.Value, "YYYYMM")) & "'," '管理年月
		strSQL = strSQL & 0 & "," '予備項目１(削除フラグに使用)
		strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
		strSQL &= " FROM TTB_TRDINFMNG"
		
		'取引管理テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)

        'modified yukuta start
        'ＤＢエラー処理
        Select Case Ret

            Case 2      '排他エラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)

                Exit Function

                'modified yukuta end
            Case 3      'システムエラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "TorihikiIns", CStr(Ret), "取引管理テーブル追加エラー")

                Exit Function

        End Select

        '戻り値の設定
        Return SUCCESS

    End Function
	
	'--------------------------------------
	'概要
	'入金処理：取引管理テーブル削除時レコード追加関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strPaymng      , I , 入金管理番号
	'履歴
	'  2001/10/24 新規作成
	'--------------------------------------
	Public Function TorihikiDelIns(ByRef strPaymng As String) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "INSERT INTO TTB_TRDINFMNG " 'ＳＱＬ文
		
		'戻り値の設定
		TorihikiDelIns = FAILURE
		
		'レコード追加のSQL文
		strSQL &= "(trdmng_cd, trd_date, cst_cd, buycrd_cd, buycrd_amt, slscrd_cd, slscrd_amt, chk_no, mng_date, spr1, last_update ) "
		strSQL = strSQL & "SELECT (format(Cstr(Clng(TTB_TRDINFMNG.trdmng_cd)+1),'0000000000')),"
		strSQL = strSQL & "#" & Format6(gRecDelDate, "YYYY/MM/DD") & "#,"
		strSQL = strSQL & "cst_cd, slscrd_cd, slscrd_amt, buycrd_cd, buycrd_amt, chk_no, mng_date,'-1' ,"
		strSQL = strSQL & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#"
		strSQL &= " FROM TTB_TRDINFMNG "
		strSQL = strSQL & "WHERE TTB_TRDINFMNG.chk_no =" & "" & ZZ00_Com.com_convSQL(strPaymng) & " AND "
		strSQL = strSQL & "TTB_TRDINFMNG.spr1='-1'"
		
		'取引管理テーブルに追加する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
        'modified yukuta start
        'ＤＢエラー処理
        Select Ret

            Case 2      '排他エラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)

                Exit Function

                'modified yukuta end
            Case 3      'システムエラーのとき

                'Recordsetオブジェクトの解放
                rst = Nothing

                'エラーメッセージの表示
                Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "TorihikiIns", CStr(Ret), "取引管理テーブル削除時追加エラー")

                Return FAILURE

        End Select

        '戻り値の設定
        Return SUCCESS

    End Function

	'--------------------------------------
	'概要
	'入金処理：取引管理テーブルレコード更新関数
	'ロールバックは呼び出し元で行う
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCstcd       , I , お客様コード
	'履歴
	'  2001/10/22 新規作成
	'--------------------------------------
	Public Function TorihikiUpd(ByRef strPaymng As String) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "UPDATE TTB_TRDINFMNG " 'ＳＱＬ文
		
		'戻り値の設定
		TorihikiUpd = FAILURE
		
		'レコード更新のSQL文
		strSQL = strSQL & "SET spr1 =" & "" & ZZ00_Com.com_convSQL(-1) & "," '削除フラグ
		strSQL = strSQL & "last_update =" & "#" & Format6(Now, "YYYY/MM/DD hh:mm:ss") & "#" '最終更新日時
		strSQL = strSQL & " WHERE TTB_TRDINFMNG.chk_no =" & "" & ZZ00_Com.com_convSQL(strPaymng) & "" '条件式
		
		'入金管理テーブルを更新する
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)

		'ＤＢエラー処理：排他エラーのとき
		Select Case Ret
				
			Case 2
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000E12", frmUK01.hWnd, btnnum)
				
				Return PESSIMISTIC

				'システムエラーのとき
			Case 3
				
				'Recordsetオブジェクトの解放
				rst = Nothing
				
				'エラーメッセージの表示
				Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "TorihikiUpd", CStr(Err.Number), "取引管理テーブル更新エラー")
				
				Exit Function
				
		End Select

		'戻り値の設定
		Return SUCCESS

	End Function

	'--------------------------------------
	'概要
	'入金管理テーブルレコード数取得関数
	'
	'担当者
	'石田
	'ﾊﾟﾗﾒｰﾀ
	'strCstcd                , I , お客様コード
	'lngPaymngRcdCount       , O , 入金管理テーブルのレコード数
	'履歴
	'  2001/10/30 新規作成
	'--------------------------------------
	Public Function PaymngRcdCnt(ByRef strCstcd As String, ByRef lngPaymngRcdCount As Integer) As Short
		
		'エラーのトラップと初期化
		On Error Resume Next
		Err.Clear()
		
		Dim Ret As Short 'リターンコード
		Dim btnnum As Short '押下ボタン番号（メッセージ表示）
		Dim strSQL As String = "SELECT COUNT(*) AS PaymngCount FROM TTB_PAYMNG WHERE cst_cd=" & "" & ZZ00_Com.com_convSQL(strCstcd) & "" 'ＳＱＬ文を格納する。

		'戻り値の設定
		PaymngRcdCnt = FAILURE

		'入金管理テーブルのレコード数を取得するＳＱＬ文

		'入金管理テーブルのレコード数の取得
		Ret = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rst)
		
		'ＤＢエラー処理
		'システムエラーのとき
		If Ret = 3 Then
			
			'Recordsetオブジェクトの解放
			rst = Nothing
			
			'エラーメッセージの表示
			Call ZZ00_Com.com_showMessage("K000W02", frmUK01.hWnd, btnnum, "UK01", "PaymngRcdCnt", CStr(Ret), "入金管理レコード数取得エラー")
			
			Exit Function
			
		End If

		lngPaymngRcdCount = rst.Fields("PaymngCount").Value

		'オブジェクトの解放
		rst = Nothing
		
		'戻り値の設定
		Return SUCCESS
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   画面データ表示データの取得
	'担当者
	'   吉川宣彦
	'パラメータ
	'    なし
	'履歴
	'       新規作成    2001/11/01
	'---------------------------------------------------------------------------------------------------
	Public Function Get_FrmUK01Data() As String
		On Error Resume Next
		Err.Clear()
		
		Dim i As Short 'カウンタ変数
		Dim Wk_FrmData As String = ""
		
		'数字インプット情報を取得
        For i = 0 To frmUK01.imNumIn.Count - 1
            Wk_FrmData &= frmUK01.imNumIn(i).Value
        Next
		
		'入金番号を取得
		Wk_FrmData &= frmUK01.lblNyukin.Caption
		
		'領収書番号を取得
		Wk_FrmData &= frmUK01.txtRyoshu.Text
		
		'回収日を取得
        Wk_FrmData &= frmUK01.imKaishuDate.Text
		
		'戻り値を返す
		Return Wk_FrmData
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'   領収書番号重複チェック
	'担当者
	'   江崎泰光
	'パラメータ
	'    strCheck_no        , I ,   領収書番号
	'履歴
	'       新規作成    2003/12/22   調整項目No1108-12 対応
	'---------------------------------------------------------------------------------------------------
	Public Function RyoshuChk(ByRef strCheck_no As Object) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim rsRec As ADODB.RecordSet
		Dim strSQL As String = "SELECT * FROM TTB_PAYMNG WHERE check_no = " & ZZ00_Com.com_convSQL(strCheck_no) & " AND del_flg = 0"
		Dim nRet As Short = ZZ00_Com.com_makNewRecordset(SysDb, strSQL, "", rsRec)
		
		'戻り値初期化
		RyoshuChk = GRETVAL_NG

		'エラー処理
		Select Case nRet
			Case 2, 3
				rsRec = Nothing
				Return GRETVAL_NG
		End Select
		
		If rsRec.RecordCount > 0 Then
			rsRec.Close()
			rsRec = Nothing
			Return GRETVAL_CHKERR
		End If
		
		Return GRETVAL_OK
		
	End Function

End Module
