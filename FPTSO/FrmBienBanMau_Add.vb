Public Class FrmBienBanMau_Add
    Private g_LoaiVC As String = "BO"
    Private Sub FrmBienBanMau_Add_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.TuNgay.EditValue = Now.Date
        Me.SoTichKe0.Focus()
        getdata()

        If g_LoaiVC = "BO" Then
            Me.Width = 683
            Me.TrueDBGrid2.Width = 658
            Me.Text = "Biên bản lấy mẫu - Bộ"
            Me.GridView2.Columns.Item("SoNiem1").VisibleIndex = -1
            Me.GridView2.Columns.Item("SoNiemHNTT").VisibleIndex = -1
        Else
            Me.Width = 1076
            Me.TrueDBGrid2.Width = 1050
            Me.Text = "Biên bản lấy mẫu - Thủy"
           
        End If
    End Sub

    Public Sub New(ByVal p_LoaiVC As String)

        ' This call is required by the designer.
        InitializeComponent()

        g_LoaiVC = p_LoaiVC

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub getdata()
        Dim p_SQL As String = ""
        Dim p_SoTichKe As String = ""
        Dim p_NgayThang As String = ""
        If Not Me.SoTichKe0.EditValue Is Nothing Then
            p_SoTichKe = Me.SoTichKe0.EditValue.ToString.Trim
        End If
        If Not Me.TuNgay.EditValue Is Nothing Then
            p_NgayThang = CDate(Me.TuNgay.EditValue).ToString("yyyyMMdd")
        End If
        If p_SoTichKe = "" Or p_NgayThang = "" Then
            Exit Sub
        End If
        p_SQL = "SoTichKe='" & p_SoTichKe & "' and convert(date,NgayTichKe) = '" & p_NgayThang & "'"
        Me.GridView2.Where = p_SQL
        Me.DefaultFormLoad = True
        Me.LoadDataToForm()
        Me.DefaultFormLoad = False
    End Sub

    Private Sub ThongTinBB()
        Dim p_SoTichKe As String = ""
        Dim p_NgayThang As String = ""
        Dim p_SQL As String = ""
        Dim p_Table, p_tableNum As DataTable
        Dim p_Int As Integer = 0
        Dim p_DataRow As DataRow
        ' Dim p_Client As String = ""
        If Not Me.SoTichKe0.EditValue Is Nothing Then
            p_SoTichKe = Me.SoTichKe0.EditValue.ToString.Trim
        End If
        If Not Me.TuNgay.EditValue Is Nothing Then
            p_NgayThang = CDate(Me.TuNgay.EditValue).ToString("yyyyMMdd")
        End If
        If p_SoTichKe = "" Or p_NgayThang = "" Then
            'ShowMessageBox("", "Số tích kê và Ngày tích kê không được trống")
            Exit Sub
        End If
        
        p_SQL = "exec ThongTinBienBanMau '" & g_LoaiVC & "','" & p_SoTichKe & "','" & p_NgayThang & "'"
        p_Table = GetDataTable(p_SQL, p_SQL)

        If Not p_Table Is Nothing Then
            If p_Table.Rows.Count > 0 Then
                Me.SoTichKe0.EditValue = p_Table.Rows(0).Item("SoTichKe").ToString
                Me.TuNgay.EditValue = CDate(p_Table.Rows(0).Item("NgayTichKe")).ToString("yyyy/MM/dd")
                Me.MaPTien.EditValue = p_Table.Rows(0).Item("MaPhuongTien").ToString
                Me.U_MaKhach.EditValue = p_Table.Rows(0).Item("MaKhachHang").ToString
                Me.U_TenKhach.EditValue = p_Table.Rows(0).Item("TenKhachHang").ToString
                Me.U_Client.EditValue = p_Table.Rows(0).Item("Client").ToString

                For p_Int = 0 To p_Table.Rows.Count - 1
                    Me.GridView2.AddNewRow()
                    ' p_DataRow = Me.GridView2.get
                    Me.GridView2.SetFocusedRowCellValue("SoTichKe", p_Table.Rows(p_Int).Item("SoTichKe").ToString)
                    Me.GridView2.SetFocusedRowCellValue("NgayTichKe", CDate(p_Table.Rows(p_Int).Item("NgayTichKe")).ToString("yyyy/MM/dd"))

                    Me.GridView2.SetFocusedRowCellValue("MaPhuongTien", p_Table.Rows(p_Int).Item("MaPhuongTien").ToString)
                    Me.GridView2.SetFocusedRowCellValue("MaKhachHang", p_Table.Rows(p_Int).Item("MaKhachHang").ToString)
                    Me.GridView2.SetFocusedRowCellValue("TenKhachHang", p_Table.Rows(p_Int).Item("TenKhachHang").ToString)
                    Me.GridView2.SetFocusedRowCellValue("MaHangHoa", p_Table.Rows(p_Int).Item("MaHangHoa").ToString)
                    Me.GridView2.SetFocusedRowCellValue("TenHangHoa", p_Table.Rows(p_Int).Item("TenHangHoa").ToString)
                    Me.GridView2.SetFocusedRowCellValue("BeXuat", p_Table.Rows(p_Int).Item("BeXuat").ToString)
                    Me.GridView2.SetFocusedRowCellValue("Client", p_Table.Rows(p_Int).Item("Client").ToString)

                    Me.GridView2.SetFocusedRowCellValue("CHECKUPD", "Y")
                    Me.GridView2.SetFocusedRowCellValue("CrUser", g_UserName)
                    Me.GridView2.SetFocusedRowCellValue("LoaiVC", g_LoaiVC)
                   
                Next
                Me.GridView2.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
                Me.GridView2.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
                Exit Sub
            End If
        End If
        ShowMessageBox("", "Số tích kê không xác định")
    End Sub

    Private Sub SoTichKe0_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SoTichKe0.EditValueChanged
     
    End Sub

    Private Sub SoTichKe0_EditValueChanging(ByVal sender As Object, ByVal e As DevExpress.XtraEditors.Controls.ChangingEventArgs) Handles SoTichKe0.EditValueChanging

    End Sub

    Private Sub SoTichKe0_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles SoTichKe0.Validated

    End Sub

    Private Sub SoTichKe0_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles SoTichKe0.Validating
        Dim p_SoTichKe As U_TextBox.U_TextBox
        p_SoTichKe = CType(sender, U_TextBox.U_TextBox)
        If p_SoTichKe.IsModified Then
            ThongTinBB()
        End If
    End Sub

    Private Sub TuNgay_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles TuNgay.Validating
        Dim p_SoTichKe As U_TextBox.U_DateEdit
        p_SoTichKe = CType(sender, U_TextBox.U_DateEdit)
        If p_SoTichKe.IsModified Then
            ThongTinBB()
        End If
    End Sub


    Private Sub U_ButtonCus2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles U_ButtonCus2.Click
        Dim p_Int As Integer = 0
        Dim p_SoBienBan As String = ""
        Dim p_table As DataTable
        Dim p_SQL As String = ""
        Dim p_Client As String = ""
        Dim p_SoTichKe As String = ""
        Dim p_NgayThang As String = ""
        If Not Me.SoTichKe0.EditValue Is Nothing Then
            p_SoTichKe = Me.SoTichKe0.EditValue.ToString.Trim
        End If
        If Not Me.TuNgay.EditValue Is Nothing Then
            p_NgayThang = CDate(Me.TuNgay.EditValue).ToString("yyyyMMdd")
        End If
        If p_SoTichKe = "" Or p_NgayThang = "" Then
            ShowMessageBox("", "Số tích kê và Ngày tích kê không được trống")
            Exit Sub
        End If
        If Not Me.U_Client.EditValue Is Nothing Then
            p_Client = Me.U_Client.EditValue.ToString.Trim
            If g_LoaiVC = "BO" Then
                p_SQL = "[FPT_BienBanMauNum] '" & p_Client & "', '" & g_UserName & "'"
                p_table = GetDataTable(p_SQL, p_SQL)
                If Not p_table Is Nothing Then
                    If p_table.Rows.Count > 0 Then
                        p_SoBienBan = p_table.Rows(0).Item(0).ToString.Trim
                    End If
                End If
            Else
                p_SQL = "[FPT_BienBanMauNum_Thuy] '" & p_Client & "', '" & g_UserName & "'"
                p_table = GetDataTable(p_SQL, p_SQL)
                If Not p_table Is Nothing Then
                    If p_table.Rows.Count > 0 Then
                        p_SoBienBan = p_table.Rows(0).Item(0).ToString.Trim
                    End If
                End If
            End If
        End If
        If Me.GridView2.RowCount > 0 And p_Client <> "" And p_SoBienBan <> "" Then
            Me.GridView2.MoveFirst()

            For p_Int = Me.GridView2.RowCount To 1 Step -1
                Try
                    If Me.GridView2.GetFocusedRowCellValue("SoNiem").ToString = "" Then
                        ShowMessageBox("", "Số niêm chưa nhập")
                        Exit Sub
                    End If
                    If Me.GridView2.GetFocusedRowCellValue("MaHangHoa").ToString <> "" Then
                        Me.GridView2.SetFocusedRowCellValue("SoBienBan", p_SoBienBan)
                    End If
                Catch ex As Exception

                End Try
                Me.GridView2.MoveNext()

            Next

            Me.DefaultSave = True
            Me.UpdateToDatabase(Me)
            Me.DefaultSave = False
            getdata()
            Me.GridView2.Columns.Item("SoNiem").OptionsColumn.ReadOnly = True
            Me.GridView2.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False
            Me.SoTichKe0.Properties.ReadOnly = True
            Me.SoTichKe0.Focus()
            Me.U_ButtonCus2.Enabled = False
            If p_SoBienBan <> "" And p_NgayThang <> "" And p_SoTichKe <> "" Then
                InBienBanMau(p_SoBienBan, p_NgayThang, p_SoTichKe, g_LoaiVC)
            End If

        Else
            ShowMessageBox("", "Lỗi khi thực hiện")
        End If
    End Sub


End Class