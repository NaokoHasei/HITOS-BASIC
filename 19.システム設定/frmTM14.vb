' --------------------------------------------------------------------------------
' Code generated automatically by Code Architects' VB Migration Partner
' --------------------------------------------------------------------------------

Option Strict Off      ' Code migrated from VB6 has Option Strict disabled by default

Imports VB = Microsoft.VisualBasic

Friend Class frmTM14

	'--------------------------------------
	'概要
	'   TM14 期限切れデータ削除
	'担当者
	'   鶴長
	'履歴
	'   2001/09/17
	'--------------------------------------
	
	Private Const PARAM_PATHSYSMDB As String = "PATH_SYSMDB"
	'システムデータベースパスの設定ファイルパラメータ名
	Private Const AUTOBACKUP_FNMSFX As String = "cab"
	'自動バックアップファイル名拡張子
	Private Const SYSMDBNAME As String = "HITOS.MDB"
	'システムデータベースファイル名
	Private Const TMPMDBNAME As String = "HITOSTMP.MDB"
	'作業用ＭＤＢ名
	Private AUTOBACKUP_FNM As String = "" '自動バックアップファイル名
	Private BEFORE_FNM As String = ""
	Private BEFORE0_FNM As String = ""
	Private BEFORE1_FNM As String = ""
	Private BEFORE2_FNM As String = ""
	
	Private Sub chkDelData_Click(ByRef Index As Short)
		
		If chkDelData(Index).Value = VBRUN.CheckBoxConstants.vbChecked Then
			Select Case Index
				Case 0
					chkDelData(1).Value = VBRUN.CheckBoxConstants.vbChecked
				Case 2
					chkDelData(3).Value = VBRUN.CheckBoxConstants.vbChecked
			End Select
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   閉じるボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub cmdClose_Click() Handles cmdClose.Click
		
		On Error Resume Next
		Err.Clear()
		
		Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   実行ボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub cmdDelete_Click() Handles cmdDelete.Click
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
        Dim fldField As ADODB.Field
		Dim SQLString As String = ""
		
		Dim ShCnt As Integer
		Dim SyCnt As Integer
		Dim KkCnt As Integer
		
		Dim DelTo As String = ""
        Dim strCstCd As String = ""
        Dim curURI As Decimal
        Dim curNYU As Decimal
        Dim intNextFLG As Short
		Dim cmpdate As String = ""
		
        If immDelDate.Value Is Nothing Then
            '(x)削除期間を入力してください。(OK)
            RetVal = ZZ00_Com.com_showMessage("TM14E01", Me.hWnd, PshBtn)
            immDelDate.Focus()
            Exit Sub
        End If
		
		SQLString = "SELECT ctl_date FROM MTB_STOREINF"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal > 0 Then
			'(x)管理年月が設定されていません。実績管理にて管理年月を設定してください。(OK)
			RetVal = ZZ00_Com.com_showMessage("TM14E07", Me.hWnd, PshBtn)
            immDelDate.Focus()
			Exit Sub
		End If
		If IsNull6(rstRecordset.Fields("ctl_date").Value) Then
			'(x)管理年月が設定されていません。実績管理にて管理年月を設定してください。(OK)
			RetVal = ZZ00_Com.com_showMessage("TM14E07", Me.hWnd, PshBtn)
            immDelDate.Focus()
			Exit Sub
		End If
		If Format6(DateAdd6("m", 25, immDelDate.Value), "YYYYMM") > rstRecordset.Fields("ctl_date").Value Then
			'(x)削除期間は、管理年月の25ヶ月前より未来は入力できません。(OK)
			RetVal = ZZ00_Com.com_showMessage("TM14E08", Me.hWnd, PshBtn)
            immDelDate.Focus()
			Exit Sub
		End If
		
		DelTo = Format6(DateAdd6("m", 1, immDelDate.Value), "YYYY/MM") & "/01"
		
		'(?)一度削除すると、復旧する事が出来なくなります。　事前にバックアップを取得しましたか？(はい,いいえ)
		RetVal = ZZ00_Com.com_showMessage("TM14E09", Me.hWnd, PshBtn)
		If PshBtn = MsgBoxResult.No Then
			Exit Sub
		End If
		
		'(?)本当に削除してもよろしいですか？(はい,いいえ)
		RetVal = ZZ00_Com.com_showMessage("TM14Q04", Me.hWnd, PshBtn)
		If PshBtn = MsgBoxResult.No Then
			Exit Sub
		End If
		
		'画面非活性化
		Me.Enabled = False
		Screen6.MousePointer = VBRUN.MousePointerConstants.vbHourglass
		
		AUTOBACKUP_FNM = "del" & Format6(DateAdd6("m", 1, immDelDate.Value), "YYYYMM")
		cmpdate = Format6(Format6(DateAdd6("m", 1, immDelDate.Value), "YYYYMM") & "01", "####/##/##")
		cmpdate = Format6(DateAdd6("m", -1, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		BEFORE_FNM = "del" & VB.Left(cmpdate, 4) & VB.Right(cmpdate, 2) '前月のバックアップファイル名（削除対象）
		cmpdate = Format6(Format6(DateAdd6("m", 1, immDelDate.Value), "YYYYMM") & "01", "####/##/##")
		cmpdate = Format6(DateAdd6("m", -2, cmpdate), "yyyy/mm/dd")
		cmpdate = VB.Left(cmpdate, 7)
		BEFORE0_FNM = "del" & VB.Left(cmpdate, 4) & VB.Right(cmpdate, 2) '前々月のバックアップファイル名（削除対象）
		Call BackUp_MDB()
		
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_S /////
		lbl_ProcExp(2).Caption = "データ削除処理中です．．．"
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_E /////
		
		'トランザクションの開始
		SysDb.BeginTrans()
		
		ShCnt = 0
		SyCnt = 0
		KkCnt = 0
		
		'お客様情報
		If chkDelData(0).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "DELETE HTB_CNTHST.* " & "FROM TTB_CSTSTD LEFT JOIN HTB_CNTHST ON TTB_CSTSTD.cst_cd = HTB_CNTHST.cst_cd " & "WHERE TTB_CSTSTD.del_flg <> 0 AND TTB_CSTSTD.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE TTB_CSTCO.* " & "FROM TTB_CSTSTD LEFT JOIN TTB_CSTCO ON TTB_CSTSTD.cst_cd = TTB_CSTCO.cst_cd " & "WHERE TTB_CSTSTD.del_flg <> 0 AND TTB_CSTSTD.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE TTB_CSTPSN.* " & "FROM TTB_CSTSTD LEFT JOIN TTB_CSTPSN ON TTB_CSTSTD.cst_cd = TTB_CSTPSN.cst_cd " & "WHERE TTB_CSTSTD.del_flg <> 0 AND TTB_CSTSTD.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE TTB_CSTMBR.* " & "FROM TTB_CSTSTD LEFT JOIN TTB_CSTMBR ON TTB_CSTSTD.cst_cd = TTB_CSTMBR.cst_cd " & "WHERE TTB_CSTSTD.del_flg <> 0 AND TTB_CSTSTD.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_CSTSTD " & "WHERE del_flg <> 0 AND last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'お客様接触情報
		If chkDelData(1).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "DELETE * " & "FROM HTB_CNTHST " & "WHERE cst_cntdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'車両情報
		If chkDelData(2).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "DELETE HST_OWNHST.* " & "FROM TTB_GDSINF LEFT JOIN HST_OWNHST ON (TTB_GDSINF.gds_frmno = HST_OWNHST.own_frmno) AND (TTB_GDSINF.gds_frmhed = HST_OWNHST.own_frmhed) " & "WHERE TTB_GDSINF.cst_cd Is Null AND TTB_GDSINF.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE HTB_GDSHST.* " & "FROM TTB_GDSINF LEFT JOIN HTB_GDSHST ON (TTB_GDSINF.gds_frmno = HTB_GDSHST.gds_frmno) AND (TTB_GDSINF.gds_frmhed = HTB_GDSHST.gds_frmhed) " & "WHERE TTB_GDSINF.cst_cd Is Null AND TTB_GDSINF.last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_GDSINF " & "WHERE cst_cd Is Null AND last_update < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'車両接触履歴情報
		If chkDelData(3).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "DELETE * " & "FROM HTB_GDSHST " & "WHERE gds_hstdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'製品商談（見積）情報
		If chkDelData(4).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '10' AND gds_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			ShCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_BSNAUXS.* " & "FROM TTB_BSNSTD LEFT JOIN DTB_BSNAUXS ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd " & "WHERE TTB_BSNSTD.bsn_statcd = '10' AND TTB_BSNSTD.gds_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '10' AND gds_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'製品商談（成約）情報
		If chkDelData(5).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '11' AND gds_agrdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			ShCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_BSNAUXS.* " & "FROM TTB_BSNSTD LEFT JOIN DTB_BSNAUXS ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd " & "WHERE TTB_BSNSTD.bsn_statcd = '11' AND TTB_BSNSTD.gds_agrdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '11' AND gds_agrdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'製品商談（売上）情報
		If chkDelData(6).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '12' AND gds_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			ShCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_BSNAUXS.* " & "FROM TTB_BSNSTD LEFT JOIN DTB_BSNAUXS ON TTB_BSNSTD.bsn_cd = DTB_BSNAUXS.bsn_cd " & "WHERE TTB_BSNSTD.bsn_statcd = '12' AND TTB_BSNSTD.gds_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_BSNSTD " & "WHERE bsn_statcd = '12' AND gds_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'修理商談（見積）情報
		If chkDelData(7).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '20' AND rpr_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			SyCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_RPRSTDDTL.* " & "FROM TTB_RPRSTD LEFT JOIN DTB_RPRSTDDTL ON TTB_RPRSTD.bsn_cd = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_RPRSTD.bsn_statcd = '20' AND TTB_RPRSTD.rpr_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '20' AND rpr_estdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'修理商談（受付）情報
		If chkDelData(8).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '21' AND rpr_sbcdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			SyCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_RPRSTDDTL.* " & "FROM TTB_RPRSTD LEFT JOIN DTB_RPRSTDDTL ON TTB_RPRSTD.bsn_cd = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_RPRSTD.bsn_statcd = '21' AND TTB_RPRSTD.rpr_sbcdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '21' AND rpr_sbcdate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'修理商談（売上）情報
		If chkDelData(9).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '22' AND rpr_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			SyCnt += rstRecordset.Fields("RecCnt").Value
			
			SQLString = "DELETE DTB_RPRSTDDTL.* " & "FROM TTB_RPRSTD LEFT JOIN DTB_RPRSTDDTL ON TTB_RPRSTD.bsn_cd = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_RPRSTD.bsn_statcd = '22' AND TTB_RPRSTD.rpr_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '22' AND rpr_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'部品用品クイックサービス情報
		If chkDelData(10).Value = VBRUN.CheckBoxConstants.vbChecked Then
			SQLString = "DELETE DTB_RPRSTDDTL.* " & "FROM TTB_RPRSTD LEFT JOIN DTB_RPRSTDDTL ON TTB_RPRSTD.bsn_cd = DTB_RPRSTDDTL.bsn_cd " & "WHERE TTB_RPRSTD.bsn_statcd = '32' AND TTB_RPRSTD.rpr_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
			
			SQLString = "DELETE * " & "FROM TTB_RPRSTD " & "WHERE bsn_statcd = '32' AND rpr_selldate < #" & DelTo & "#"
			RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
			If RetVal > 1 Then
				GoTo cmdDelete_Click_Err
			End If
		End If
		
		'請求／入金情報
		If chkDelData(11).Value = VBRUN.CheckBoxConstants.vbChecked Then
            '' 2013/01/26 ↓修正 d.sugisawa 削除対象年月以前で、売り掛け残金計算＝0ならばレコード削除
            ''                              レコード取得エラーをチェックするように修正
            RetVal = getTTB_TRDINFMNG(rstRecordset, DelTo) '取引管理TBLより対象期間の項目を取得
            If RetVal <> SUCCESS Then
                GoTo cmdDelete_Click_Err
            End If
			'' 2013/01/26 ↑修正 d.sugisawa 削除対象年月以前で、売り掛け残金計算＝0ならばレコード削除
			rstRecordset.MoveFirst()
            '' 2013/01/26 ↓修正 d.sugisawa 削除対象年月以前で、売り掛け残金計算＝0ならばレコード削除
            ''								顧客単位で「削除対象年月以前のレコード」にて「売掛残金＝０」ならば、削除とする
            ''                              2013/02/23 UK18:売掛残高有りお客様照会画面のSQLと抽出条件が異なっていたため、以下のように修正
            ''                                          （旧）SUM（借方：売上） ＝ SUM（借方：入金） にて削除判定
            ''                                          （新）SUM（借方：売上） ＝ SUM（貸方：売上） にて削除判定
            ''                                          また、SQLにて、削除対象顧客コードのみを取得するよう修正
            Do While Not rstRecordset.EOF
                '取引管理TBLのNULL値変換処理
                For Each fldField In rstRecordset.Fields
                    If IsNull6(fldField.Value) Then
                        fldField.Value = 0
                    End If
                Next

                Call delTTB_PAYMNG_FromTRDINFMNG(rstRecordset.Fields("cst_cd").Value, DelTo) '削除対象の取引管理データの商談№をキーとして、入金データを削除
                Call delTTB_TRDINFMNG(rstRecordset.Fields("cst_cd").Value, DelTo) '取引管理TBLのデータの削除(お客様コード単位)
                rstRecordset.MoveNext()
            Loop
            '' 2013/01/26 ↑修正 d.sugisawa 削除対象年月以前で、売り掛け残金計算＝0ならばレコード削除
            ''								顧客単位で「削除対象年月以前のレコード」にて「売掛残金＝０」ならば、削除とする
        End If


        '自賠責情報
        If chkDelData(12).Value = VBRUN.CheckBoxConstants.vbChecked Then
            SQLString = "DELETE * " & "FROM TTB_DPTMNG " & "WHERE dpt_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE * " & "FROM HTB_CALPUB " & "WHERE (IsNull(cal_cncldate) = False AND IsNull(cal_totaldate) = False) OR (IsNull(cal_cncldate) = True AND IsNull(cal_totaldate) = False AND ins_enddate < #" & DelTo & "#)"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If
        End If

        '仕入／在庫情報
        If chkDelData(13).Value = VBRUN.CheckBoxConstants.vbChecked Then
            SQLString = "DELETE DTB_STCRPRDTL.*, HTB_STCRPRINF.rpr_date " & "FROM (TTB_SPRSTCINF LEFT JOIN HTB_STCRPRINF ON TTB_SPRSTCINF.sprstc_cd = HTB_STCRPRINF.sprstc_cd) LEFT JOIN DTB_STCRPRDTL ON HTB_STCRPRINF.rpr_rprno = DTB_STCRPRDTL.rpr_rprno " & "WHERE TTB_SPRSTCINF.spr_selldate < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE HTB_STCRPRINF.* " & "FROM TTB_SPRSTCINF LEFT JOIN HTB_STCRPRINF ON TTB_SPRSTCINF.sprstc_cd = HTB_STCRPRINF.sprstc_cd " & "WHERE TTB_SPRSTCINF.spr_selldate < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE * " & "FROM TTB_SPRSTCINF " & "WHERE spr_selldate < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            '2002/06/10 ↓追加 日立INS 松本 HIT2-0019の修正
            SQLString = "DELETE * " & "FROM TTB_USEDCAR " & "WHERE sell_date < #" & DelTo & "# AND " & "del_flg <> 0"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If
            '2002/06/10 ↑追加 日立INS 松本 HIT2-0019の修正
        End If

        '実績集計結果情報
        If chkDelData(14).Value = VBRUN.CheckBoxConstants.vbChecked Then
            SQLString = "SELECT Count(*) As RecCnt " & "FROM TTB_SLSMNGCST " & "WHERE slsmngcst_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If
            KkCnt += rstRecordset.Fields("RecCnt").Value

            SQLString = "DELETE * " & "FROM TTB_SLSMNGCST " & "WHERE slsmngcst_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE * " & "FROM TTB_BUSRSLMTL " & "WHERE mng_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE * " & "FROM TTB_PICBUSRST " & "WHERE mng_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If

            SQLString = "DELETE * " & "FROM TTB_CTGBUSRST " & "WHERE mng_date < #" & DelTo & "#"
            RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
            If RetVal > 1 Then
                GoTo cmdDelete_Click_Err
            End If
        End If

        'トランザクションの終了
        SysDb.CommitTrans()

        '(I)次の件数分、データを削除しました。& 製品商談情報:#& 修理商談情報:#& 実績集計結果情報:#(OK)
        RetVal = ZZ00_Com.com_showMessage("TM14I05", Me.hWnd, PshBtn, ShCnt & "件", SyCnt & "件", KkCnt & "ヶ月分")

        '(I)データベースを大幅に操作しました。今後の為にバックアップを取得する事をお勧めします。(OK)
        RetVal = ZZ00_Com.com_showMessage("TM14I06", Me.hWnd, PshBtn)

        '/////修正 2004/10/07 江崎 HMJ様申告事象 対応_S /////
        lbl_ProcExp(2).Caption = ""
        '/////修正 2004/10/07 江崎 HMJ様申告事象 対応_E /////

        '画面活性化
        Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault
        Me.Enabled = True

        Exit Sub

cmdDelete_Click_Err:

        SysDb.RollbackTrans()

        '(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
        ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "TM14", "cmdDelete_Click", CStr(RetVal), "データ削除エラー")

        rstRecordset.Close()
        rstRecordset = Nothing

        Screen6.MousePointer = VBRUN.MousePointerConstants.vbDefault

        '/////修正 2004/10/07 江崎 HMJ様申告事象 対応_S /////
        lbl_ProcExp(2).Caption = ""
        '/////修正 2004/10/07 江崎 HMJ様申告事象 対応_E /////

        Me.Enabled = True

        Unload6(Me)
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームロード時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub Form_Load() Handles MyBase.Load
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = ""
		Dim MaxDate As Date
		Dim cnt As Integer
		
		On Error Resume Next
		Err.Clear()
		
		'Picture取得
		img_Logo.Picture = ZZ00_Com.com_getPicture(9000) 'タイトルバー
		If Err.Number <> 0 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W24", Me.hWnd, PshBtn, "TM14", "Form_Load.com_getPicture", CStr(Err.Number), Err.Description)
			Unload6(Me)
			Exit Sub
		End If
		
		'コマンドボタン初期化
		Call ZZ00_Com.com_initSSCommand(img_HdCopyIco, 9002, "表示中の画面を印刷します。") 'ハードコピーアイコン
		Call ZZ00_Com.com_initSSCommand(cmdClose, 9, "メニューへ戻ります。") 'メニューへ戻るボタン
		Call ZZ00_Com.com_initSSCommand(cmdDelete, 1, "期限切れのデータを削除します") '実行ボタン
		If Err.Number <> 0 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W24", Me.hWnd, PshBtn, "TM14", "Form_Load.com_showMessage", CStr(Err.Number), Err.Description)
			Unload6(Me)
			Exit Sub
		End If
		
		SQLString = "SELECT ctl_date FROM MTB_STOREINF"
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal > 0 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W01", Me.hWnd, PshBtn, "TM14", "Form_Load", CStr(RetVal), "店舗情報取得エラー")
			rstRecordset.Close()
			rstRecordset = Nothing
			Unload6(Me)
			Exit Sub
		End If
		
		'日付コントロールの入力規制
		If IsNull6(rstRecordset.Fields("ctl_date").Value) Then
			MaxDate = Now
		Else
			MaxDate = DateAdd6("d", -1, CDate6(VB.Left(rstRecordset.Fields("ctl_date").Value, 4) & "/" & Mid(rstRecordset.Fields("ctl_date").Value, 5, 2) & "/01"))
		End If
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'--------------------------------------
	'概要
	'   ×ボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub Form_QueryUnload(ByRef Cancel As Short, ByRef UnloadMode As Short) Handles MyBase.QueryUnload
		
		On Error Resume Next
		Err.Clear()
		
		'閉じるボタンがクリックされた場合、処理を実行する
		If UnloadMode = VBRUN.QueryUnloadConstants.vbFormControlMenu Then
			Call cmdClose_Click()
		End If
		
	End Sub

	'--------------------------------------
	'概要
	'   フォームアンロード時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub Form_Unload(ByRef Cancel As Short) Handles MyBase.Unload
		
		On Error Resume Next
		Err.Clear()
		
		'EXCLUDED: Me = Nothing
		
	End Sub

	'--------------------------------------
	'概要
	'   ハードコピーボタン押下時
	'担当者
	'   鶴長
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/09/12
	'--------------------------------------
	Private Sub img_HdCopyIco_Click() Handles img_HdCopyIco.Click
		
		On Error Resume Next 'エラー保留
		Err.Clear()
		
		'画面をキャプチャーし、印刷する
		ZZ00_Com.com_prtScreenImage '画面をキャプチャーし、印刷する
		
	End Sub

	'--------------------------------------
	'概要
	'   取引管理TBLより集計項目を取得
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
    '   rstRecordset        , O , レコードセット
    '   DelTo               , I , 削除対象年月
	'   返り値              , O ,       0:成功    1：失敗
	'履歴
	'   新規作成    2001/10/21
	'--------------------------------------
	Private Function getTTB_TRDINFMNG(ByRef rstRecordset As ADODB.RecordSet, ByVal DelTo As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
        Dim PshBtn As Short
        '' 旧処理では、借方金額（借方：売上 = 借方：入金）合計で、売掛残高をチェックしていたが
        '' このチェックのみで、削除を実行すると、削除指定年月を跨いで、入金処理 と 売上処理が発生した場合に
        '' 借方、貸方 が不一致となってしまう。そこで、以下の3段階のチェックをSQLにて実施する
        '' また、売掛残高を管理している場合、取引管理データのみ削除すると、売掛残高のみが残ってしまう状態
        '' になってしまうのを避けるため、売掛残高管理テーブルにデータが存在する取引、入金データは
        '' 削除対象としない
        '' 
        '' (1) 削除年月日以前の取引管理データにて、SUM(借方：売上) = SUM(貸方：売上) であること
        '' (2) 削除年月日以前の取引管理データにて、SUM(借方：売上）= SUM(借方：入金）であること
        '' (3) 売掛残高管理テーブルに、データが存在する場合、削除対象から除外する
        '' 
        '' この3段階のチェックを行なうことで、正しく「売掛残金＝０」を判定することが可能となる

        '' -- 旧SQL --
        ''Dim SQLString As String = "SELECT cst_cd, buycrd_cd, Sum(buycrd_amt) AS kungaku, Max(trd_date) AS MaxDate " & "FROM TTB_TRDINFMNG " & "WHERE trd_date < #" & DelTo & "# " & "GROUP BY cst_cd, buycrd_cd " & "HAVING buycrd_cd In (1031,1032,1033,1039,1011,5211) "

        '' -- 新SQL = 3段階のチェック

        '' (1) SUM（借方：売上）＝SUM（貸方：売上）
        Dim SQLString As String = "SELECT cst_cd "
        SQLString = SQLString & " FROM TTB_TRDINFMNG "
        SQLString = SQLString & " WHERE ((buycrd_cd IN (1031,1032,1033,1039)) OR (slscrd_cd IN (1031,1032,1033,1039))) AND spr1='0' "
        SQLString = SQLString & " AND trd_date < #" & DelTo & "# "
        SQLString = SQLString & " GROUP BY cst_cd "
        SQLString = SQLString & " HAVING Sum(buycrd_amt) = Sum(slscrd_amt) "

        '' (2) SUM（借方：売上）＝SUM（借方：入金）
        Dim SubSQLString As String
        SubSQLString = "SELECT cst_cd FROM (TTB_TRDINFMNG) "
        SubSQLString = SubSQLString & " WHERE trd_date < #" & DelTo & "# "
        SubSQLString = SubSQLString & " AND buycrd_cd In (1031,1032,1033,1039,1011,5211) "
        SubSQLString = SubSQLString & " GROUP BY cst_cd "
        SubSQLString = SubSQLString & " HAVING Sum(iif(buycrd_cd IN(1031,1032,1033,1039),buycrd_amt,0)) = "
        SubSQLString = SubSQLString & " Sum(iif(buycrd_cd IN(1011,5211),buycrd_amt,0)) "

        '' (1) と(2) のサブSQLをINNER JOIN することにより、(1)(2)両方のSQLで対象となった
        '' お客様コードのみが取得できる、このお客様コードについて、指定削除年月日以前の売掛残金が
        '' 一致していると判断できる
        Dim MargedSQLString As String
        MargedSQLString = "SELECT first_check.cst_cd FROM (" & SQLString & ") first_check INNER JOIN ( "
        MargedSQLString = MargedSQLString & SubSQLString & ") second_check ON first_check.cst_cd = second_check.cst_cd "
        MargedSQLString = MargedSQLString & " WHERE first_check.cst_cd NOT IN (SELECT dept_all.cst_cd FROM TTB_DEPTALL dept_all) "

        getTTB_TRDINFMNG = SUCCESS

		'レコードセットのオープン
        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, MargedSQLString, "cst_cd", rstRecordset)
		If RetVal > 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PshBtn, "TM14", "getTTB_TRDINFMNG", "取引管理TBL取得エラー")
			Return FAILURE
		End If
		
	End Function

	'--------------------------------------
	'概要
	'【月次締上処理】取引管理TBLより削除対象のお客様コードのデータ削除
	'担当者
	'櫻木
	'ﾊﾟﾗﾒｰﾀ
	'con        , I ,       コネクション
	'Rs         , I/O ,     レコードセット
	'cst_cd     , I ,       お客様コード
	'返り値     , O ,       0:成功    1：失敗
	'履歴
	'           新規作成　　2001/10/21
	'--------------------------------------
	Private Function delTTB_TRDINFMNG(ByVal cst_cd As String, ByVal DelTo As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = "DELETE * " & "FROM TTB_TRDINFMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " AND trd_date < #" & DelTo & "# "
		delTTB_TRDINFMNG = SUCCESS

		'レコードセットのオープン
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal > 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PshBtn, "TM14", "delTTB_TRDINFMNG", "取引管理TBL削除エラー")
			delTTB_TRDINFMNG = FAILURE
		End If
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
	End Function

	'--------------------------------------
	'概要
	'   入金管理TBLより削除対象のお客様コードのデータ削除
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   cst_cd          , I , お客様コード
	'   返り値          , O , 0:成功 1：失敗
	'履歴
	'   新規作成    2001/10/21
	'--------------------------------------
	Private Function delTTB_PAYMNG(ByVal cst_cd As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
		Dim SQLString As String = "DELETE * " & "FROM TTB_PAYMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & ""
		
		delTTB_PAYMNG = SUCCESS

		'レコードセットのオープン
		RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
		If RetVal > 1 Then
			'(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PshBtn, "TM14", "delTTB_PAYMNG", "入金管理TBL削除エラー")
			delTTB_PAYMNG = FAILURE
		End If
		
		rstRecordset.Close()
		rstRecordset = Nothing
		
	End Function
	'--------------------------------------
	'概要
	'   削除対象の取引管理データの商談№をキーとして、入金データを削除
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   cst_cd          , I , お客様コード
	'   DelTo           , I , 削除対象年月
	'   返り値          , O , 0:成功 1：失敗
	'履歴
	'   新規作成    2013/01/26
	'--------------------------------------
	Private Function delTTB_PAYMNG_FromTRDINFMNG(ByVal cst_cd As String, ByVal DelTo As String) As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim RetVal As Short
		Dim PshBtn As Short
		Dim rstRecordset As ADODB.RecordSet
        Dim SQLString As String = "DELETE * " & "FROM TTB_PAYMNG " & "WHERE cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & ""

        If cst_cd = "99999999999" Then
            '' お客様コードが“上様”の場合
            '' 取引管理テーブル.伝票番号(Qxxxxxxxx) = 入金管理テーブル.商談番号 が設定されている
            '' 伝票番号[Qxxxxxxxxxx]は一桁目も含めて一致する
            SQLString = SQLString & " AND bsn_cd IN (SELECT chk_no FROM TTB_TRDINFMNG WHERE cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " AND trd_date < #" & DelTo & "# )"
        Else
            '' お客様コードが“上様”以外の場合
            '' 取引管理テーブル.伝票番号(Nxxxxxxxx) = 入金管理テーブル.入金管理番号 が設定されている
            '' 伝票番号[Nxxxxxxxxxx]は一桁目がインクリメント数値として利用されるため
            '' 10の位まででリンクする()
            SQLString = SQLString & " AND LEFT(paymng_cd,LEN(paymng_cd) - 1) IN (SELECT LEFT(chk_no,LEN(chk_no) - 1) FROM TTB_TRDINFMNG WHERE cst_cd = " & ZZ00_Com.com_convSQL(cst_cd) & " AND trd_date < #" & DelTo & "# )"
        End If

        delTTB_PAYMNG_FromTRDINFMNG = SUCCESS

        'レコードセットのオープン
        RetVal = ZZ00_Com.com_makNewRecordset(SysDb, SQLString, "", rstRecordset)
        If RetVal > 1 Then
            '(x)処理に失敗しました。&画面ＩＤ：#&関数名：#&番号：#&データ：#(OK)
            ZZ00_Com.com_showMessage("K000W02", Me.hWnd, PshBtn, "TM14", "delTTB_PAYMNG", "入金管理TBL削除エラー")
            delTTB_PAYMNG_FromTRDINFMNG = FAILURE
        End If

        rstRecordset.Close()
        rstRecordset = Nothing

    End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】月次締上げ前バックアップ処理
	'担当者
	'   櫻木
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Sub BackUp_MDB()
		
		On Error Resume Next
		Err.Clear()
		
		Dim PathSysMDB As String = "" 'システムデータベースのパス
		Dim DrvAttr As Short 'ドライブ属性
		Dim ret As Short = ZZ00_Com.com_getEnvParam(PARAM_PATHSYSMDB, PathSysMDB) '関数戻り値格納用
		Dim BtnRet As Short '押ボタン値格納用
		
		Const MDLNM As String = "TM14"
		Const FUNCNM As String = "BackUp_MDB"
		
		'システムデータベースのパス取得
		If ret = 1 Or ret = 2 Then 'パラメータファイル無しまたは、パラメータなし時
			PathSysMDB = App6.Path 'カレントパスをシステムデータベースに設定
		ElseIf ret = 3 Then '実行時エラー発生時
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "システデータベースパス取得異常")
			Exit Sub
		End If
		
		DrvAttr = ZZ00_Com.com_getDriveAttr(PathSysMDB) 'システムデータベースのドライブ属性取得
		If Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "システデータベースパス属性取得異常")
			Exit Sub
		End If
		
		If DrvAttr = 1 Or DrvAttr = 4 Then 'ドライブ属性を判定
			ret = ZZ00_Com.com_showMessage("MN02E05", Me.hWnd, BtnRet)
			If ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "メッセージ出力:" & CStr(ret))
				Exit Sub
			End If
			
			Exit Sub
		End If
		
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_S /////
		lbl_ProcExp(2).Caption = "バックアップ処理中です．．．"
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_E /////
		DoEvents6()
		
		Call CloseDatabase() 'データベースを閉じる
		
		ret = Autobackup(PathSysMDB) '自動バックアップ処理を実行
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_S /////
		lbl_ProcExp(2).Caption = ""
		'/////修正 2004/10/07 江崎 HMJ様申告事象 対応_E /////
		If ret = 7 Or Err.Number <> 0 Then '実行時エラー発生時
			ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "予期しないエラー")
			Exit Sub
		End If
		
		Select Case ret
			Case 1 'パラメータ取得異常
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "パラメータ取得異常")
				Exit Sub
			Case 2 '自動バックアップフォルダなし
				ZZ00_Com.com_showMessage("MN02E04", Me.hWnd, BtnRet)
				Exit Sub
			Case 3 'MDB使用中
				ZZ00_Com.com_showMessage("MN02I03", Me.hWnd, BtnRet)
				Exit Sub
			Case 4 '圧縮処理異常
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "圧縮処理異常")
				Exit Sub
			Case 5 '作業用ディレクトリ書き込み異常
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "一時ディレクトリ書き込み異常")
				Call CloseDatabase()
				Call w32_ExitProcess(genumExitCode.genumExitCode_RecordsetNG)
				Exit Sub
			Case 6 '作業用DBコピー異常
				ZZ00_Com.com_showMessage("K000W02", Me.hWnd, BtnRet, MDLNM, FUNCNM, Err.Number, "一時ディレクトリコピー異常")
				Exit Sub
		End Select
		
		'正常終了した
		Call OpenDatabase()
		
		Me.ZOrder(VBRUN.ZOrderConstants.vbBringToFront)
		
	End Sub

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】自動バックアップ処理
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 0:正常、1:パラメータ取得異常、2:自動バックアップフォルダなし
	'                     3:MDB使用中、4:圧縮処理異常、5:作業用ディレクトリ書き込み異常、
	'                     6:作業用DBからのコピー異常、7:その他異常
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function Autobackup(ByVal PathSysMDB As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim ret As Short '関数戻り値格納用
		Dim BtnRet As Short '押ボタン値格納用
		Dim tgtFnm As String = "" 'バックアップ後ファイル名
		Dim tgtDir As String = "" 'バックアップ実行ディレクトリ
		Dim TmpDir As String = "" '作業用ディレクトリ
		Dim TmpFnm As String = "" '作業用バックアップファイル
		Dim LockFnm As String = "" 'データベースロックファイル名
		Dim mySysCon As ADODB.Connection 'システムデータベースコネクション（ロック用)
		Dim existTgtFnm As String = "" 'バックアップ対象ファイル存在フラグ
		Const FUNCNM As String = "Autobackup"
		
		DoEvents6()
		
		ret = getAutoBkupFlder(tgtDir) '自動バックアップフォルダの決定
		If Err.Number <> 0 Then '実行時エラー発生時
			Return 7
		End If
		If ret <> 0 Then '処理結果が正常でない場合
			Return ret
		End If
		
		tgtDir = convCorrectPath(tgtDir) 'バックアップ対象フォルダを変換する
		tgtFnm = tgtDir & AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX 'バックアップファイル名を作成する
		TmpDir = convCorrectPath(App6.Path) & "temp\" '作業用ディレクトリのパスを作成する
		TmpFnm = TmpDir & AUTOBACKUP_FNM & "." & AUTOBACKUP_FNMSFX '作業用バックアップファイル名を作成

		LockFnm = Mid(SYSMDBNAME, 1, Len6(SYSMDBNAME) - 3) & "ldb" 'データベースが使用中の場合
		If Len6(Dir6(PathSysMDB & LockFnm)) <> 0 Then
			Return 3
		End If
		
		DoEvents6()
		
		ret = cpyBkupFile(PathSysMDB, convCorrectPath(App6.Path) & "temp\") 'バックアップデータを作業用フォルダにコピー
		If ret = 1 Then '実行時エラー発生時
			Kill(TmpDir & "*.*")
			Autobackup = 5
			Err.Clear()
			Exit Function
		End If
		
		DoEvents6()
		
		'-=-=-=バックアップの実行=-=-=-
		ret = ZZ00_Com.com_compArch(TmpDir & "*.*", TmpFnm, 0, Me.hWnd) '作業用フォルダ配下のファイルを圧縮する
		If ret <> 0 Or Err.Number <> 0 Then '実行時エラー発生時
			Autobackup = 4
			Kill(TmpDir & "*.*")
			Kill(TmpFnm)
			Err.Clear()
			Exit Function
		End If
		
		DoEvents6()
		
		If Len6(Dir6(tgtFnm)) <> 0 Then 'バックアップファイルが既に存在する場合
			existTgtFnm = True
		Else
			existTgtFnm = False
		End If
		
		If existTgtFnm Then 'バックアップファイルが存在する場合
			VB.Rename(tgtFnm, tgtFnm & ".bak")
		End If
		
		DoEvents6()
		
		FileCopy(TmpFnm, tgtFnm) '正常時、一時フォルダのバックアップファイルをバックアップフォルダにコピーする
		If Err.Number <> 0 Then
			Autobackup = 6
			Kill(TmpDir & "*.*")
			Kill(tgtFnm)
			VB.Rename(tgtFnm & ".bak", tgtFnm) 'バックアップファイルを元に戻す
			Err.Clear()
			Exit Function
		End If
		
		DoEvents6()
		
		Kill(TmpDir & "*.*") '後処理
		If Err.Number <> 0 Then '実行時エラー発生時
			Autobackup = 7
			Kill(tgtFnm)
			VB.Rename(tgtFnm & ".bak", tgtFnm) 'バックアップファイルを元に戻す
			Exit Function
		End If
		
		If existTgtFnm Then '以前のバックアップファイルは成功したら削除する
			Kill(tgtFnm & ".bak")
		End If
		
		Return 0
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】自動バックアップフォルダ取得
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 0:正常、1:パラメータ取得異常、2:自動バックアップフォルダなし
	'                     7:その他異常
	'履歴
	'   2001/9/4    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function getAutoBkupFlder(ByRef tgtDir As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim ret As Short '関数戻り値格納用
		Dim Bkupdir1 As String = "" '自動バックアップフォルダ１
		Dim Bkupdir2 As String = "" '自動バックアップフフォルダ２
		Dim existFldr1 As Boolean = False 'バックアップフォルダ１存在フラグ
		Dim existFldr2 As Boolean 'バックアップフォルダ２存在フラグ
		Dim DrvAttr1 As String = 9 '自動バックアップフォルダ１の属性
		Dim DrvAttr2 As String = "" '自動バックアップフォルダ２の属性
		Dim Timestamp1 As String = "" '自動バックアップファイル１のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Timestamp2 As String = "" '自動バックアップファイル２のタイムスタンプ(YYYYMMDDHHMMSS)
		Dim Bkupfnm1 As String = "" 'バックアップファイル名１
		Dim Bkupfnm2 As String = "" 'バックアップファイル名２
		
		'----- 自動バックアップフォルダ１のパラメータ取得
		ret = ZZ00_Com.com_getEnvParam("PATH_BACKUPAUTO1", Bkupdir1) '自動バックアップフォルダ１を取得
		If ret = 1 Or ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir1 = ""
		ElseIf Err.Number <> 0 Or ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir1 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir1, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr1 = False
			Else
				existFldr1 = True
			End If
		End If
		
		'---- 自動バックアップフォルダ２のパラメータ取得 ---
		Bkupdir2 = ""
		existFldr2 = False
		DrvAttr2 = 9
		ret = ZZ00_Com.com_getEnvParam("PATH_BACKUPAUTO2", Bkupdir2) '自動バックアップフォルダ２を取得
		If ret = 1 Or ret = 2 Then '設定ファイルにパラメータが存在しないばあい
			Bkupdir2 = ""
		ElseIf Err.Number <> 0 Or ret = 3 Then '何らかのエラーが発生した場合
			Return 1
		End If
		
		If Bkupdir2 <> "" Then 'パスが取得できた場合
			If Len6(Dir6(Bkupdir2, FileAttribute.Directory)) = 0 Then 'フォルダが存在しない場合
				existFldr2 = False
			Else
				existFldr2 = True
			End If
		End If
		
		'----- 取得したパラメータの検証 -----
		If Bkupdir1 = "" And Bkupdir2 = "" Then 'バックアップフォルダ１，２がともに未設定
			Return 2
		End If

		'自動バックアップファイル１のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm1 = convCorrectPath(Bkupdir1) & BEFORE_FNM & "." & AUTOBACKUP_FNMSFX
		
		'自動バックアップファイル２のフルパスを作成
		'パス名の右1文字が”￥”で無い場合は”￥”を付与する
		Bkupfnm2 = convCorrectPath(Bkupdir2) & BEFORE_FNM & "." & AUTOBACKUP_FNMSFX

		'削除対象のバックアァプファイルのフルパス名称の生成
		BEFORE1_FNM = convCorrectPath(Bkupdir1) & BEFORE0_FNM & "." & AUTOBACKUP_FNMSFX 'バックアップファイル名を作成する
		BEFORE2_FNM = convCorrectPath(Bkupdir2) & BEFORE0_FNM & "." & AUTOBACKUP_FNMSFX 'バックアップファイル名を作成する

		If existFldr1 = False And existFldr2 = False Then 'バックアップフォルダ１、２がともに存在しない
			Return 2
		End If
		
		If existFldr1 And (Not existFldr2) Then 'ディレクトリ１が存在して、ドライブ２が存在しないとき
			tgtDir = Bkupdir1
			Return 0
		End If
		
		If (Not existFldr1) And existFldr2 Then 'ドライブ１の属性が正常で、ドライブ２の属性が異常のとき
			tgtDir = Bkupdir2
			Return 0
		End If
		
		'-----ドライブ１，２がともに正常なとき-----
		'自動バックアップファイル１のタイムスタンプ取得
		If Len6(Dir6(Bkupfnm1)) <> 0 Then
			Timestamp1 = Format6(FileDateTime6(Bkupfnm1), "YYYYMMDDHHMMSS")
		Else
			Timestamp1 = "00000000000000"
		End If
		If Len6(Dir6(Bkupfnm2)) <> 0 Then
			Timestamp2 = Format6(FileDateTime6(Bkupfnm2), "YYYYMMDDHHMMSS")
		Else
			Timestamp2 = "00000000000000"
		End If
		
		'---- 最新フォルダ判定 ----
		If Timestamp2 >= Timestamp1 Then '日付のチェックを行い最古の方にバックアップを作る
			tgtDir = Bkupdir1
		Else
			tgtDir = Bkupdir2
		End If
		
		If Err.Number <> 0 Then 'ＶＢエラーの判定
			Return 7
		Else
			Return 0
		End If
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】バックアップデータ退避
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   なし
	'   戻り値      , O , 0:正常、1:異常
	'履歴
	'   2001/9/13    新規作成
	'---------------------------------------------------------------------------------------------------
	Private Function cpyBkupFile(ByRef PathSysMDB As String, ByRef PathBkup As String) As Short
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		Dim Fname As String = ""
		
		'ディレクトリが有る場合ディレクトリの中身を全て削除する
		If Len6(Dir6(App6.Path & "temp\*.*")) <> 0 Then
			Kill(App6.Path & "temp\*.*")
		End If
		
		'エラー発生時
		If Err.Number <> 0 Then
			Return 1
		End If
		
		'バックアップ退避先にデータをコピー
		'データベースファイルをコピー
		Call FileCopy(PathSysMDB & "hitos.mdb", PathBkup & SYSMDBNAME)
		'エラー発生時
		If Err.Number <> 0 Then
			Return 1
		End If
		
		'画像データファイルをコピー
		Fname = Dir6(PathSysMDB & "image\*", FileAttribute.Normal)
		Do While Len6(Fname) <> 0
			Call FileCopy(PathSysMDB & "image\" & Fname, PathBkup & Fname)
			Fname = Dir6()
		Loop
		
		'エラー発生時
		If Err.Number <> 0 Then
			Return 1
		End If
		
		Return 0
		
	End Function

	'---------------------------------------------------------------------------------------------------
	'概要
	'【月次締上処理】パスの末尾に”￥”を付与する
	'担当者
	'   太田知克
	'ﾊﾟﾗﾒｰﾀ
	'   myPath          , I , Path文字列
	'   戻り値          , O , 修正後Path文字列
	'履歴
	'   2001/9/13   新規作成
	'---------------------------------------------------------------------------------------------------
	Public Function convCorrectPath(ByVal myPath As String) As String
		
		On Error Resume Next 'エラートラップ保留
		Err.Clear() 'エラーを初期化する
		
		If myPath = "" Then '文字列長が0文字の時
			Return "" '0文字として返却
		Else
			If VB.Right(myPath, 1) = "\" Then '右1文字が"\"
				Return myPath
			Else '右1文字が"\"でない
				Return myPath & "\"
			End If
		End If
		
	End Function

	Private Function OpenDatabase() As Short
		
		On Error Resume Next
		Err.Clear()
		
		Dim ret As Short = ZZ00_Com.com_dbStartSession(WORK_DB_ID, WorkDb, EXCLUSIVE_MODE)
		
		'作業用データベースのセッションを開始する
		If ret <> 0 Then
			Return FAILURE
		End If
		
		'システムデータベースのセッションを開始する
		ret = ZZ00_Com.com_dbStartSession(SYSTEM_DB_ID, SysDb, EXCLUSIVE_MODE)
		If ret <> 0 Then
			Return FAILURE
		End If
		
		Return SUCCESS
		
	End Function

	Private Sub CloseDatabase()
		
		On Error Resume Next
		Err.Clear()
		
		'作業用データベースのセッションを開始する
		WorkDb.Close()
		WorkDb = Nothing
		
		'システムデータベースのセッションを開始する
		SysDb.Close()
		SysDb = Nothing
		
	End Sub

End Class
