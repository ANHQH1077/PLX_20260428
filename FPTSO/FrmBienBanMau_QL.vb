Public Class FrmBienbanMau_QL

    Private Sub U_ButtonCus2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles U_ButtonCus2.Click
        Dim p_FrmVehicleCerAdd As New FrmBienBanMau_Add("BO")
        p_FrmVehicleCerAdd.p_XtraModuleObj = p_XtraModuleObj ' p_FptModule
        p_FrmVehicleCerAdd.g_XtraServicesObj = g_XtraServicesObj
        'FrmMenu.DefaultWhere = "DocEntry=" & p_DataRow.Item(Me.U_TrueDBGrid1.ColumnKey).ToString.Trim        
        p_FrmVehicleCerAdd.p_XtraToolTripLabel = g_ToolStripStatus
        p_FrmVehicleCerAdd.p_XtraDataSet_TrueGird = p_DataSet_TrueGird
        p_FrmVehicleCerAdd.p_XtraMessageStatusl = g_MessageStatus
        'p_TrangThai = p_FrmXacNhanThucXuat.p_Status
        p_FrmVehicleCerAdd.ShowDialog(Me)

        LoadData()
    End Sub



    Private Sub LoadData()
        Dim p_Where As String = ""
        Dim p_Values As String = ""
        p_Values = "20000101"
        If Not Me.TuNgay.EditValue Is Nothing Then
            p_Values = CDate(Me.TuNgay.EditValue).ToString("yyyyMMdd HH:mm:ss")
        End If
        p_Where = "NgayTichKe>='" & p_Values & "' "
        p_Values = "20400101"
        If Not Me.DenNgay.EditValue Is Nothing Then
            p_Values = CDate(Me.DenNgay.EditValue).ToString("yyyyMMdd HH:mm:ss")
        End If
        p_Where = p_Where & " and  NgayTichKe<='" & p_Values & "' "

        p_Values = ""
        If Not Me.SoTichKe0.EditValue Is Nothing Then
            If Me.SoTichKe0.EditValue.ToString.Trim <> "" Then
                p_Values = Me.SoTichKe0.EditValue.ToString.Trim
                p_Where = p_Where & " and  SoTichKe='" & p_Values & "' "

            End If
        End If
        Me.GridView2.Where = p_Where
        Me.DefaultFormLoad = True
        Me.LoadDataToForm()
        Me.DefaultFormLoad = False


    End Sub


    Private Sub U_ButtonCus1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles U_ButtonCus1.Click
        LoadData()

    End Sub

    Private Sub FrmVehicleCer_QL_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim p_column As U_TextBox.GridColumn

        p_column = Me.GridView2.Columns.ColumnByName("GridColumn12")
        Dim p_ColTypeButtonEdit As New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        p_ColTypeButtonEdit = p_column.ColumnEdit
        AddHandler p_ColTypeButtonEdit.ButtonClick, AddressOf Column_Button_Click

        p_column = Me.GridView2.Columns.ColumnByName("GridColumn13")
        Dim p_ColTypeButtonEditHuy As New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
        p_ColTypeButtonEditHuy = p_column.ColumnEdit
        AddHandler p_ColTypeButtonEditHuy.ButtonClick, AddressOf HuyColumn_Button_Click


    End Sub


    Public Sub HuyColumn_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim p_DataRow As DataRow
        Dim p_SoBienBan As String = ""
        Dim p_NgayThang As String = ""
        Dim p_SQL As String = ""
        Dim p_SoTichKe As String = ""
        Dim p_LoaiVC As String = ""
        p_DataRow = Me.GridView2.GetFocusedDataRow
        If Not p_DataRow Is Nothing Then
            p_SoTichKe = p_DataRow.Item("SoTichKe").ToString
            p_SoBienBan = p_DataRow.Item("SoBienBan").ToString
            p_LoaiVC = p_DataRow.Item("LoaiVC").ToString
            p_NgayThang = CDate(p_DataRow.Item("NgayTichKe")).ToString("yyyyMMdd")
            If p_SoBienBan <> "" And p_NgayThang <> "" And p_SoTichKe <> "" Then
                If MsgBox("Bạn có chắc chắn muốn hủy số biên bản " & p_SoBienBan & " không?", MsgBoxStyle.YesNo + MsgBoxStyle.DefaultButton2) = MsgBoxResult.Yes Then
                    p_SQL = "exec FPT_XoaBienBanMau '" & p_SoTichKe & "','" & p_NgayThang & "', '" & p_SoBienBan & "', '" & g_UserName & "' "
                    If g_Services.Sys_Execute(p_SQL, _
                                              p_SQL) = False Then
                        ShowMessageBox("", p_SQL)

                    End If
                    LoadData()
                End If

            End If


        End If

    End Sub


    Public Sub Column_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim p_DataRow As DataRow
        Dim p_SoBienBan As String = ""
        Dim p_NgayThang As String = ""
        Dim p_SoTichKe As String = ""
        Dim p_LoaiVC As String = ""
        p_DataRow = Me.GridView2.GetFocusedDataRow
        If Not p_DataRow Is Nothing Then
            p_SoTichKe = p_DataRow.Item("SoTichKe").ToString
            p_SoBienBan = p_DataRow.Item("SoBienBan").ToString
            p_LoaiVC = p_DataRow.Item("LoaiVC").ToString
            p_NgayThang = CDate(p_DataRow.Item("NgayTichKe")).ToString("yyyyMMdd")
            If p_SoBienBan <> "" And p_NgayThang <> "" And p_SoTichKe <> "" Then
                InBienBanMau(p_SoBienBan, p_NgayThang, p_SoTichKe, p_LoaiVC)
            End If


        End If

    End Sub

    Private Sub U_ButtonCus3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles U_ButtonCus3.Click
        Dim p_FrmVehicleCerAdd As New FrmBienBanMau_Add("THUY")
        p_FrmVehicleCerAdd.p_XtraModuleObj = p_XtraModuleObj ' p_FptModule
        p_FrmVehicleCerAdd.g_XtraServicesObj = g_XtraServicesObj
        'FrmMenu.DefaultWhere = "DocEntry=" & p_DataRow.Item(Me.U_TrueDBGrid1.ColumnKey).ToString.Trim        
        p_FrmVehicleCerAdd.p_XtraToolTripLabel = g_ToolStripStatus
        p_FrmVehicleCerAdd.p_XtraDataSet_TrueGird = p_DataSet_TrueGird
        p_FrmVehicleCerAdd.p_XtraMessageStatusl = g_MessageStatus
        'p_TrangThai = p_FrmXacNhanThucXuat.p_Status
        p_FrmVehicleCerAdd.ShowDialog(Me)

        LoadData()
    End Sub
End Class