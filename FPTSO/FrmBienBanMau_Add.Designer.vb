<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmBienBanMau_Add
    Inherits U_CusForm.XtraCusForm1

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.TrueDBGrid2 = New U_TextBox.TrueDBGrid()
        Me.GridView2 = New U_TextBox.GridView()
        Me.ID = New U_TextBox.GridColumn()
        Me.MaHangHoa = New U_TextBox.GridColumn()
        Me.TenHangHoa = New U_TextBox.GridColumn()
        Me.BeXuat = New U_TextBox.GridColumn()
        Me.SoNiem = New U_TextBox.GridColumn()
        Me.SoNiem1 = New U_TextBox.GridColumn()
        Me.SoNiemHNTT = New U_TextBox.GridColumn()
        Me.SoTichKe = New U_TextBox.GridColumn()
        Me.SoBienBan = New U_TextBox.GridColumn()
        Me.NgayTichKe = New U_TextBox.GridColumn()
        Me.MaPhuongTien = New U_TextBox.GridColumn()
        Me.MaKhachHang = New U_TextBox.GridColumn()
        Me.TenKhachHang = New U_TextBox.GridColumn()
        Me.CrUser = New U_TextBox.GridColumn()
        Me.LoaiVC = New U_TextBox.GridColumn()
        Me.Client = New U_TextBox.GridColumn()
        Me.CHECKUPD = New U_TextBox.GridColumn()
        Me.U_ButtonCus2 = New U_TextBox.U_ButtonCus(Me.components)
        Me.SoTichKe0 = New U_TextBox.U_TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TuNgay = New U_TextBox.U_DateEdit()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MaPTien = New U_TextBox.U_TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.U_MaKhach = New U_TextBox.U_TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.U_TenKhach = New U_TextBox.U_TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.U_Client = New U_TextBox.U_TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.pv_LineRemove, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pv_TableEdit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pv_GridViewEdit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TrueDBGrid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SoTichKe0.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TuNgay.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TuNgay.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MaPTien.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.U_MaKhach.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.U_TenKhach.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.U_Client.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TrueDBGrid2
        '
        Me.TrueDBGrid2.DefaultRemove = True
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Append.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.CancelEdit.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Edit.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.EndEdit.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.First.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Last.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Next.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.NextPage.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Prev.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.PrevPage.Visible = False
        Me.TrueDBGrid2.EmbeddedNavigator.Buttons.Remove.Visible = False
        Me.TrueDBGrid2.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.TrueDBGrid2.Location = New System.Drawing.Point(5, 133)
        Me.TrueDBGrid2.MainView = Me.GridView2
        Me.TrueDBGrid2.Name = "TrueDBGrid2"
        Me.TrueDBGrid2.Size = New System.Drawing.Size(1050, 209)
        Me.TrueDBGrid2.TabIndex = 551
        Me.TrueDBGrid2.UseEmbeddedNavigator = True
        Me.TrueDBGrid2.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'GridView2
        '
        Me.GridView2.AllowInsert = True
        Me.GridView2.Appearance.ColumnFilterButton.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.ColumnFilterButtonActive.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.CustomizationFormHint.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.DetailTip.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.Empty.BackColor = System.Drawing.Color.White
        Me.GridView2.Appearance.Empty.BackColor2 = System.Drawing.Color.White
        Me.GridView2.Appearance.Empty.BorderColor = System.Drawing.Color.White
        Me.GridView2.Appearance.Empty.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.Empty.Options.UseBackColor = True
        Me.GridView2.Appearance.Empty.Options.UseBorderColor = True
        Me.GridView2.Appearance.EvenRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FilterCloseButton.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FilterPanel.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FixedLine.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FocusedCell.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.GroupButton.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.GroupFooter.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.HideSelectionRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.HorzLine.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.OddRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.Preview.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.RowSeparator.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.SelectedRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.TopNewRow.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.VertLine.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.ViewCaption.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.CheckUpd = True
        Me.GridView2.ColumnAutoWidth = False
        Me.GridView2.ColumnKey = ""
        Me.GridView2.ColumnKeyIns = True
        Me.GridView2.ColumnKeyType = "N"
        Me.GridView2.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.ID, Me.MaHangHoa, Me.TenHangHoa, Me.BeXuat, Me.SoNiem, Me.SoNiem1, Me.SoNiemHNTT, Me.SoTichKe, Me.SoBienBan, Me.NgayTichKe, Me.MaPhuongTien, Me.MaKhachHang, Me.TenKhachHang, Me.CrUser, Me.LoaiVC, Me.Client, Me.CHECKUPD})
        Me.GridView2.CompanyCode = ""
        Me.GridView2.DefaultRemove = True
        Me.GridView2.GetB1 = False
        Me.GridView2.GridControl = Me.TrueDBGrid2
        Me.GridView2.LastQuery = ""
        Me.GridView2.Name = "GridView2"
        Me.GridView2.ObjectChild = False
        Me.GridView2.OptionsCustomization.AllowSort = False
        Me.GridView2.OptionsView.ColumnAutoWidth = False
        Me.GridView2.OptionsView.ShowGroupPanel = False
        Me.GridView2.OrderBy = "MaHangHoa"
        Me.GridView2.ParentItem = Nothing
        Me.GridView2.RowNumber = ""
        Me.GridView2.TableName = "tblBienBanMau"
        Me.GridView2.ViewName = "tblBienBanMau_V"
        Me.GridView2.Where = "1=0"
        '
        'ID
        '
        Me.ID.AllowInsert = False
        Me.ID.AllowUpdate = False
        Me.ID.ButtonClick = True
        Me.ID.Caption = "ID"
        Me.ID.CFLColumnHide = ""
        Me.ID.CFLKeyField = ""
        Me.ID.CFLPage = False
        Me.ID.CFLReturn0 = ""
        Me.ID.CFLReturn1 = ""
        Me.ID.CFLReturn2 = ""
        Me.ID.CFLReturn3 = ""
        Me.ID.CFLReturn4 = ""
        Me.ID.CFLReturn5 = ""
        Me.ID.CFLReturn6 = ""
        Me.ID.CFLReturn7 = ""
        Me.ID.CFLShowLoad = False
        Me.ID.ChangeFormStatus = True
        Me.ID.ColumnKey = True
        Me.ID.ComboLine = 5
        Me.ID.CopyFromItem = ""
        Me.ID.DefaultButtonClick = False
        Me.ID.Digit = False
        Me.ID.FieldType = "N"
        Me.ID.FieldView = "ID"
        Me.ID.FormarNumber = True
        Me.ID.FormList = False
        Me.ID.KeyInsert = ""
        Me.ID.LocalDecimal = False
        Me.ID.Name = "ID"
        Me.ID.NoUpdate = ""
        Me.ID.NumberDecimal = 0
        Me.ID.ParentControl = ""
        Me.ID.RefreshSource = False
        Me.ID.Required = False
        Me.ID.SequenceName = ""
        Me.ID.ShowCalc = True
        Me.ID.ShowDataTime = False
        Me.ID.ShowOnlyTime = False
        Me.ID.SQLString = ""
        Me.ID.UpdateIfNull = ""
        Me.ID.UpdateWhenFormLock = False
        Me.ID.UpperValue = False
        Me.ID.ValidateValue = True
        Me.ID.Visible = True
        '
        'MaHangHoa
        '
        Me.MaHangHoa.AllowInsert = True
        Me.MaHangHoa.AllowUpdate = True
        Me.MaHangHoa.ButtonClick = True
        Me.MaHangHoa.Caption = "Mã hàng hóa"
        Me.MaHangHoa.CFLColumnHide = ""
        Me.MaHangHoa.CFLKeyField = ""
        Me.MaHangHoa.CFLPage = False
        Me.MaHangHoa.CFLReturn0 = ""
        Me.MaHangHoa.CFLReturn1 = ""
        Me.MaHangHoa.CFLReturn2 = ""
        Me.MaHangHoa.CFLReturn3 = ""
        Me.MaHangHoa.CFLReturn4 = ""
        Me.MaHangHoa.CFLReturn5 = ""
        Me.MaHangHoa.CFLReturn6 = ""
        Me.MaHangHoa.CFLReturn7 = ""
        Me.MaHangHoa.CFLShowLoad = False
        Me.MaHangHoa.ChangeFormStatus = True
        Me.MaHangHoa.ColumnKey = False
        Me.MaHangHoa.ComboLine = 5
        Me.MaHangHoa.CopyFromItem = ""
        Me.MaHangHoa.DefaultButtonClick = False
        Me.MaHangHoa.Digit = False
        Me.MaHangHoa.FieldType = "C"
        Me.MaHangHoa.FieldView = "MaHangHoa"
        Me.MaHangHoa.FormarNumber = True
        Me.MaHangHoa.FormList = False
        Me.MaHangHoa.KeyInsert = ""
        Me.MaHangHoa.LocalDecimal = False
        Me.MaHangHoa.Name = "MaHangHoa"
        Me.MaHangHoa.NoUpdate = ""
        Me.MaHangHoa.NumberDecimal = 0
        Me.MaHangHoa.OptionsColumn.ReadOnly = True
        Me.MaHangHoa.ParentControl = ""
        Me.MaHangHoa.RefreshSource = False
        Me.MaHangHoa.Required = False
        Me.MaHangHoa.SequenceName = ""
        Me.MaHangHoa.ShowCalc = True
        Me.MaHangHoa.ShowDataTime = False
        Me.MaHangHoa.ShowOnlyTime = False
        Me.MaHangHoa.SQLString = ""
        Me.MaHangHoa.UpdateIfNull = ""
        Me.MaHangHoa.UpdateWhenFormLock = False
        Me.MaHangHoa.UpperValue = False
        Me.MaHangHoa.ValidateValue = True
        Me.MaHangHoa.Visible = True
        Me.MaHangHoa.VisibleIndex = 0
        Me.MaHangHoa.Width = 110
        '
        'TenHangHoa
        '
        Me.TenHangHoa.AllowInsert = True
        Me.TenHangHoa.AllowUpdate = True
        Me.TenHangHoa.ButtonClick = True
        Me.TenHangHoa.Caption = "Tên hàng hóa"
        Me.TenHangHoa.CFLColumnHide = ""
        Me.TenHangHoa.CFLKeyField = ""
        Me.TenHangHoa.CFLPage = False
        Me.TenHangHoa.CFLReturn0 = ""
        Me.TenHangHoa.CFLReturn1 = ""
        Me.TenHangHoa.CFLReturn2 = ""
        Me.TenHangHoa.CFLReturn3 = ""
        Me.TenHangHoa.CFLReturn4 = ""
        Me.TenHangHoa.CFLReturn5 = ""
        Me.TenHangHoa.CFLReturn6 = ""
        Me.TenHangHoa.CFLReturn7 = ""
        Me.TenHangHoa.CFLShowLoad = False
        Me.TenHangHoa.ChangeFormStatus = True
        Me.TenHangHoa.ColumnKey = False
        Me.TenHangHoa.ComboLine = 5
        Me.TenHangHoa.CopyFromItem = ""
        Me.TenHangHoa.DefaultButtonClick = False
        Me.TenHangHoa.Digit = False
        Me.TenHangHoa.FieldType = "C"
        Me.TenHangHoa.FieldView = "TenHangHoa"
        Me.TenHangHoa.FormarNumber = True
        Me.TenHangHoa.FormList = False
        Me.TenHangHoa.KeyInsert = ""
        Me.TenHangHoa.LocalDecimal = False
        Me.TenHangHoa.Name = "TenHangHoa"
        Me.TenHangHoa.NoUpdate = ""
        Me.TenHangHoa.NumberDecimal = 0
        Me.TenHangHoa.OptionsColumn.ReadOnly = True
        Me.TenHangHoa.ParentControl = ""
        Me.TenHangHoa.RefreshSource = False
        Me.TenHangHoa.Required = False
        Me.TenHangHoa.SequenceName = ""
        Me.TenHangHoa.ShowCalc = True
        Me.TenHangHoa.ShowDataTime = False
        Me.TenHangHoa.ShowOnlyTime = False
        Me.TenHangHoa.SQLString = ""
        Me.TenHangHoa.UpdateIfNull = ""
        Me.TenHangHoa.UpdateWhenFormLock = False
        Me.TenHangHoa.UpperValue = False
        Me.TenHangHoa.ValidateValue = True
        Me.TenHangHoa.Visible = True
        Me.TenHangHoa.VisibleIndex = 1
        Me.TenHangHoa.Width = 200
        '
        'BeXuat
        '
        Me.BeXuat.AllowInsert = True
        Me.BeXuat.AllowUpdate = True
        Me.BeXuat.ButtonClick = True
        Me.BeXuat.Caption = "Bể xuất"
        Me.BeXuat.CFLColumnHide = ""
        Me.BeXuat.CFLKeyField = ""
        Me.BeXuat.CFLPage = False
        Me.BeXuat.CFLReturn0 = ""
        Me.BeXuat.CFLReturn1 = ""
        Me.BeXuat.CFLReturn2 = ""
        Me.BeXuat.CFLReturn3 = ""
        Me.BeXuat.CFLReturn4 = ""
        Me.BeXuat.CFLReturn5 = ""
        Me.BeXuat.CFLReturn6 = ""
        Me.BeXuat.CFLReturn7 = ""
        Me.BeXuat.CFLShowLoad = False
        Me.BeXuat.ChangeFormStatus = True
        Me.BeXuat.ColumnKey = False
        Me.BeXuat.ComboLine = 5
        Me.BeXuat.CopyFromItem = ""
        Me.BeXuat.DefaultButtonClick = False
        Me.BeXuat.Digit = False
        Me.BeXuat.FieldType = "C"
        Me.BeXuat.FieldView = "BeXuat"
        Me.BeXuat.FormarNumber = True
        Me.BeXuat.FormList = False
        Me.BeXuat.KeyInsert = ""
        Me.BeXuat.LocalDecimal = False
        Me.BeXuat.Name = "BeXuat"
        Me.BeXuat.NoUpdate = ""
        Me.BeXuat.NumberDecimal = 0
        Me.BeXuat.OptionsColumn.ReadOnly = True
        Me.BeXuat.ParentControl = ""
        Me.BeXuat.RefreshSource = False
        Me.BeXuat.Required = False
        Me.BeXuat.SequenceName = ""
        Me.BeXuat.ShowCalc = True
        Me.BeXuat.ShowDataTime = False
        Me.BeXuat.ShowOnlyTime = False
        Me.BeXuat.SQLString = ""
        Me.BeXuat.UpdateIfNull = ""
        Me.BeXuat.UpdateWhenFormLock = False
        Me.BeXuat.UpperValue = False
        Me.BeXuat.ValidateValue = True
        Me.BeXuat.Visible = True
        Me.BeXuat.VisibleIndex = 2
        Me.BeXuat.Width = 90
        '
        'SoNiem
        '
        Me.SoNiem.AllowInsert = True
        Me.SoNiem.AllowUpdate = True
        Me.SoNiem.ButtonClick = True
        Me.SoNiem.Caption = "Số niêm giao P tiện 1"
        Me.SoNiem.CFLColumnHide = ""
        Me.SoNiem.CFLKeyField = ""
        Me.SoNiem.CFLPage = False
        Me.SoNiem.CFLReturn0 = ""
        Me.SoNiem.CFLReturn1 = ""
        Me.SoNiem.CFLReturn2 = ""
        Me.SoNiem.CFLReturn3 = ""
        Me.SoNiem.CFLReturn4 = ""
        Me.SoNiem.CFLReturn5 = ""
        Me.SoNiem.CFLReturn6 = ""
        Me.SoNiem.CFLReturn7 = ""
        Me.SoNiem.CFLShowLoad = False
        Me.SoNiem.ChangeFormStatus = True
        Me.SoNiem.ColumnKey = False
        Me.SoNiem.ComboLine = 5
        Me.SoNiem.CopyFromItem = ""
        Me.SoNiem.DefaultButtonClick = False
        Me.SoNiem.Digit = False
        Me.SoNiem.FieldType = "C"
        Me.SoNiem.FieldView = "SoNiem"
        Me.SoNiem.FormarNumber = True
        Me.SoNiem.FormList = False
        Me.SoNiem.KeyInsert = ""
        Me.SoNiem.LocalDecimal = False
        Me.SoNiem.Name = "SoNiem"
        Me.SoNiem.NoUpdate = ""
        Me.SoNiem.NumberDecimal = 0
        Me.SoNiem.ParentControl = ""
        Me.SoNiem.RefreshSource = False
        Me.SoNiem.Required = False
        Me.SoNiem.SequenceName = ""
        Me.SoNiem.ShowCalc = True
        Me.SoNiem.ShowDataTime = False
        Me.SoNiem.ShowOnlyTime = False
        Me.SoNiem.SQLString = ""
        Me.SoNiem.UpdateIfNull = ""
        Me.SoNiem.UpdateWhenFormLock = False
        Me.SoNiem.UpperValue = False
        Me.SoNiem.ValidateValue = True
        Me.SoNiem.Visible = True
        Me.SoNiem.VisibleIndex = 3
        Me.SoNiem.Width = 200
        '
        'SoNiem1
        '
        Me.SoNiem1.AllowInsert = True
        Me.SoNiem1.AllowUpdate = True
        Me.SoNiem1.ButtonClick = True
        Me.SoNiem1.Caption = "Số niêm giao P tiện 1"
        Me.SoNiem1.CFLColumnHide = ""
        Me.SoNiem1.CFLKeyField = ""
        Me.SoNiem1.CFLPage = False
        Me.SoNiem1.CFLReturn0 = ""
        Me.SoNiem1.CFLReturn1 = ""
        Me.SoNiem1.CFLReturn2 = ""
        Me.SoNiem1.CFLReturn3 = ""
        Me.SoNiem1.CFLReturn4 = ""
        Me.SoNiem1.CFLReturn5 = ""
        Me.SoNiem1.CFLReturn6 = ""
        Me.SoNiem1.CFLReturn7 = ""
        Me.SoNiem1.CFLShowLoad = False
        Me.SoNiem1.ChangeFormStatus = True
        Me.SoNiem1.ColumnKey = False
        Me.SoNiem1.ComboLine = 5
        Me.SoNiem1.CopyFromItem = ""
        Me.SoNiem1.DefaultButtonClick = False
        Me.SoNiem1.Digit = False
        Me.SoNiem1.FieldType = "C"
        Me.SoNiem1.FieldView = "SoNiem1"
        Me.SoNiem1.FormarNumber = True
        Me.SoNiem1.FormList = False
        Me.SoNiem1.KeyInsert = ""
        Me.SoNiem1.LocalDecimal = False
        Me.SoNiem1.Name = "SoNiem1"
        Me.SoNiem1.NoUpdate = ""
        Me.SoNiem1.NumberDecimal = 0
        Me.SoNiem1.ParentControl = ""
        Me.SoNiem1.RefreshSource = False
        Me.SoNiem1.Required = False
        Me.SoNiem1.SequenceName = ""
        Me.SoNiem1.ShowCalc = True
        Me.SoNiem1.ShowDataTime = False
        Me.SoNiem1.ShowOnlyTime = False
        Me.SoNiem1.SQLString = ""
        Me.SoNiem1.UpdateIfNull = ""
        Me.SoNiem1.UpdateWhenFormLock = False
        Me.SoNiem1.UpperValue = False
        Me.SoNiem1.ValidateValue = True
        Me.SoNiem1.Visible = True
        Me.SoNiem1.VisibleIndex = 4
        Me.SoNiem1.Width = 200
        '
        'SoNiemHNTT
        '
        Me.SoNiemHNTT.AllowInsert = True
        Me.SoNiemHNTT.AllowUpdate = True
        Me.SoNiemHNTT.ButtonClick = True
        Me.SoNiemHNTT.Caption = "Số niêm giao HNTT"
        Me.SoNiemHNTT.CFLColumnHide = ""
        Me.SoNiemHNTT.CFLKeyField = ""
        Me.SoNiemHNTT.CFLPage = False
        Me.SoNiemHNTT.CFLReturn0 = ""
        Me.SoNiemHNTT.CFLReturn1 = ""
        Me.SoNiemHNTT.CFLReturn2 = ""
        Me.SoNiemHNTT.CFLReturn3 = ""
        Me.SoNiemHNTT.CFLReturn4 = ""
        Me.SoNiemHNTT.CFLReturn5 = ""
        Me.SoNiemHNTT.CFLReturn6 = ""
        Me.SoNiemHNTT.CFLReturn7 = ""
        Me.SoNiemHNTT.CFLShowLoad = False
        Me.SoNiemHNTT.ChangeFormStatus = True
        Me.SoNiemHNTT.ColumnKey = False
        Me.SoNiemHNTT.ComboLine = 5
        Me.SoNiemHNTT.CopyFromItem = ""
        Me.SoNiemHNTT.DefaultButtonClick = False
        Me.SoNiemHNTT.Digit = False
        Me.SoNiemHNTT.FieldType = "C"
        Me.SoNiemHNTT.FieldView = "SoNiemHNTT"
        Me.SoNiemHNTT.FormarNumber = True
        Me.SoNiemHNTT.FormList = False
        Me.SoNiemHNTT.KeyInsert = ""
        Me.SoNiemHNTT.LocalDecimal = False
        Me.SoNiemHNTT.Name = "SoNiemHNTT"
        Me.SoNiemHNTT.NoUpdate = ""
        Me.SoNiemHNTT.NumberDecimal = 0
        Me.SoNiemHNTT.ParentControl = ""
        Me.SoNiemHNTT.RefreshSource = False
        Me.SoNiemHNTT.Required = False
        Me.SoNiemHNTT.SequenceName = ""
        Me.SoNiemHNTT.ShowCalc = True
        Me.SoNiemHNTT.ShowDataTime = False
        Me.SoNiemHNTT.ShowOnlyTime = False
        Me.SoNiemHNTT.SQLString = ""
        Me.SoNiemHNTT.UpdateIfNull = ""
        Me.SoNiemHNTT.UpdateWhenFormLock = False
        Me.SoNiemHNTT.UpperValue = False
        Me.SoNiemHNTT.ValidateValue = True
        Me.SoNiemHNTT.Visible = True
        Me.SoNiemHNTT.VisibleIndex = 5
        Me.SoNiemHNTT.Width = 200
        '
        'SoTichKe
        '
        Me.SoTichKe.AllowInsert = True
        Me.SoTichKe.AllowUpdate = True
        Me.SoTichKe.ButtonClick = True
        Me.SoTichKe.Caption = "SoTichKe"
        Me.SoTichKe.CFLColumnHide = ""
        Me.SoTichKe.CFLKeyField = ""
        Me.SoTichKe.CFLPage = False
        Me.SoTichKe.CFLReturn0 = ""
        Me.SoTichKe.CFLReturn1 = ""
        Me.SoTichKe.CFLReturn2 = ""
        Me.SoTichKe.CFLReturn3 = ""
        Me.SoTichKe.CFLReturn4 = ""
        Me.SoTichKe.CFLReturn5 = ""
        Me.SoTichKe.CFLReturn6 = ""
        Me.SoTichKe.CFLReturn7 = ""
        Me.SoTichKe.CFLShowLoad = False
        Me.SoTichKe.ChangeFormStatus = True
        Me.SoTichKe.ColumnKey = False
        Me.SoTichKe.ComboLine = 5
        Me.SoTichKe.CopyFromItem = ""
        Me.SoTichKe.DefaultButtonClick = False
        Me.SoTichKe.Digit = False
        Me.SoTichKe.FieldType = "C"
        Me.SoTichKe.FieldView = "SoTichKe"
        Me.SoTichKe.FormarNumber = True
        Me.SoTichKe.FormList = False
        Me.SoTichKe.KeyInsert = ""
        Me.SoTichKe.LocalDecimal = False
        Me.SoTichKe.Name = "SoTichKe"
        Me.SoTichKe.NoUpdate = ""
        Me.SoTichKe.NumberDecimal = 0
        Me.SoTichKe.ParentControl = ""
        Me.SoTichKe.RefreshSource = False
        Me.SoTichKe.Required = False
        Me.SoTichKe.SequenceName = ""
        Me.SoTichKe.ShowCalc = True
        Me.SoTichKe.ShowDataTime = False
        Me.SoTichKe.ShowOnlyTime = False
        Me.SoTichKe.SQLString = ""
        Me.SoTichKe.UpdateIfNull = ""
        Me.SoTichKe.UpdateWhenFormLock = False
        Me.SoTichKe.UpperValue = False
        Me.SoTichKe.ValidateValue = True
        Me.SoTichKe.Visible = True
        '
        'SoBienBan
        '
        Me.SoBienBan.AllowInsert = True
        Me.SoBienBan.AllowUpdate = True
        Me.SoBienBan.ButtonClick = True
        Me.SoBienBan.Caption = "SoBienBan"
        Me.SoBienBan.CFLColumnHide = ""
        Me.SoBienBan.CFLKeyField = ""
        Me.SoBienBan.CFLPage = False
        Me.SoBienBan.CFLReturn0 = ""
        Me.SoBienBan.CFLReturn1 = ""
        Me.SoBienBan.CFLReturn2 = ""
        Me.SoBienBan.CFLReturn3 = ""
        Me.SoBienBan.CFLReturn4 = ""
        Me.SoBienBan.CFLReturn5 = ""
        Me.SoBienBan.CFLReturn6 = ""
        Me.SoBienBan.CFLReturn7 = ""
        Me.SoBienBan.CFLShowLoad = False
        Me.SoBienBan.ChangeFormStatus = True
        Me.SoBienBan.ColumnKey = False
        Me.SoBienBan.ComboLine = 5
        Me.SoBienBan.CopyFromItem = ""
        Me.SoBienBan.DefaultButtonClick = False
        Me.SoBienBan.Digit = False
        Me.SoBienBan.FieldType = "C"
        Me.SoBienBan.FieldView = "SoBienBan"
        Me.SoBienBan.FormarNumber = True
        Me.SoBienBan.FormList = False
        Me.SoBienBan.KeyInsert = ""
        Me.SoBienBan.LocalDecimal = False
        Me.SoBienBan.Name = "SoBienBan"
        Me.SoBienBan.NoUpdate = ""
        Me.SoBienBan.NumberDecimal = 0
        Me.SoBienBan.ParentControl = ""
        Me.SoBienBan.RefreshSource = False
        Me.SoBienBan.Required = False
        Me.SoBienBan.SequenceName = ""
        Me.SoBienBan.ShowCalc = True
        Me.SoBienBan.ShowDataTime = False
        Me.SoBienBan.ShowOnlyTime = False
        Me.SoBienBan.SQLString = ""
        Me.SoBienBan.UpdateIfNull = ""
        Me.SoBienBan.UpdateWhenFormLock = False
        Me.SoBienBan.UpperValue = False
        Me.SoBienBan.ValidateValue = True
        Me.SoBienBan.Visible = True
        '
        'NgayTichKe
        '
        Me.NgayTichKe.AllowInsert = True
        Me.NgayTichKe.AllowUpdate = True
        Me.NgayTichKe.ButtonClick = True
        Me.NgayTichKe.Caption = "NgayTichKe"
        Me.NgayTichKe.CFLColumnHide = ""
        Me.NgayTichKe.CFLKeyField = ""
        Me.NgayTichKe.CFLPage = False
        Me.NgayTichKe.CFLReturn0 = ""
        Me.NgayTichKe.CFLReturn1 = ""
        Me.NgayTichKe.CFLReturn2 = ""
        Me.NgayTichKe.CFLReturn3 = ""
        Me.NgayTichKe.CFLReturn4 = ""
        Me.NgayTichKe.CFLReturn5 = ""
        Me.NgayTichKe.CFLReturn6 = ""
        Me.NgayTichKe.CFLReturn7 = ""
        Me.NgayTichKe.CFLShowLoad = False
        Me.NgayTichKe.ChangeFormStatus = True
        Me.NgayTichKe.ColumnKey = False
        Me.NgayTichKe.ComboLine = 5
        Me.NgayTichKe.CopyFromItem = ""
        Me.NgayTichKe.DefaultButtonClick = False
        Me.NgayTichKe.Digit = False
        Me.NgayTichKe.FieldType = "D"
        Me.NgayTichKe.FieldView = "NgayTichKe"
        Me.NgayTichKe.FormarNumber = True
        Me.NgayTichKe.FormList = False
        Me.NgayTichKe.KeyInsert = ""
        Me.NgayTichKe.LocalDecimal = False
        Me.NgayTichKe.Name = "NgayTichKe"
        Me.NgayTichKe.NoUpdate = ""
        Me.NgayTichKe.NumberDecimal = 0
        Me.NgayTichKe.ParentControl = ""
        Me.NgayTichKe.RefreshSource = False
        Me.NgayTichKe.Required = False
        Me.NgayTichKe.SequenceName = ""
        Me.NgayTichKe.ShowCalc = True
        Me.NgayTichKe.ShowDataTime = False
        Me.NgayTichKe.ShowOnlyTime = False
        Me.NgayTichKe.SQLString = ""
        Me.NgayTichKe.UpdateIfNull = ""
        Me.NgayTichKe.UpdateWhenFormLock = False
        Me.NgayTichKe.UpperValue = False
        Me.NgayTichKe.ValidateValue = True
        Me.NgayTichKe.Visible = True
        '
        'MaPhuongTien
        '
        Me.MaPhuongTien.AllowInsert = True
        Me.MaPhuongTien.AllowUpdate = True
        Me.MaPhuongTien.ButtonClick = True
        Me.MaPhuongTien.Caption = "MaPhuongTien"
        Me.MaPhuongTien.CFLColumnHide = ""
        Me.MaPhuongTien.CFLKeyField = ""
        Me.MaPhuongTien.CFLPage = False
        Me.MaPhuongTien.CFLReturn0 = ""
        Me.MaPhuongTien.CFLReturn1 = ""
        Me.MaPhuongTien.CFLReturn2 = ""
        Me.MaPhuongTien.CFLReturn3 = ""
        Me.MaPhuongTien.CFLReturn4 = ""
        Me.MaPhuongTien.CFLReturn5 = ""
        Me.MaPhuongTien.CFLReturn6 = ""
        Me.MaPhuongTien.CFLReturn7 = ""
        Me.MaPhuongTien.CFLShowLoad = False
        Me.MaPhuongTien.ChangeFormStatus = True
        Me.MaPhuongTien.ColumnKey = False
        Me.MaPhuongTien.ComboLine = 5
        Me.MaPhuongTien.CopyFromItem = ""
        Me.MaPhuongTien.DefaultButtonClick = False
        Me.MaPhuongTien.Digit = False
        Me.MaPhuongTien.FieldType = "C"
        Me.MaPhuongTien.FieldView = "MaPhuongTien"
        Me.MaPhuongTien.FormarNumber = True
        Me.MaPhuongTien.FormList = False
        Me.MaPhuongTien.KeyInsert = ""
        Me.MaPhuongTien.LocalDecimal = False
        Me.MaPhuongTien.Name = "MaPhuongTien"
        Me.MaPhuongTien.NoUpdate = ""
        Me.MaPhuongTien.NumberDecimal = 0
        Me.MaPhuongTien.ParentControl = ""
        Me.MaPhuongTien.RefreshSource = False
        Me.MaPhuongTien.Required = False
        Me.MaPhuongTien.SequenceName = ""
        Me.MaPhuongTien.ShowCalc = True
        Me.MaPhuongTien.ShowDataTime = False
        Me.MaPhuongTien.ShowOnlyTime = False
        Me.MaPhuongTien.SQLString = ""
        Me.MaPhuongTien.UpdateIfNull = ""
        Me.MaPhuongTien.UpdateWhenFormLock = False
        Me.MaPhuongTien.UpperValue = False
        Me.MaPhuongTien.ValidateValue = True
        Me.MaPhuongTien.Visible = True
        '
        'MaKhachHang
        '
        Me.MaKhachHang.AllowInsert = True
        Me.MaKhachHang.AllowUpdate = True
        Me.MaKhachHang.ButtonClick = True
        Me.MaKhachHang.Caption = "MaKhachHang"
        Me.MaKhachHang.CFLColumnHide = ""
        Me.MaKhachHang.CFLKeyField = ""
        Me.MaKhachHang.CFLPage = False
        Me.MaKhachHang.CFLReturn0 = ""
        Me.MaKhachHang.CFLReturn1 = ""
        Me.MaKhachHang.CFLReturn2 = ""
        Me.MaKhachHang.CFLReturn3 = ""
        Me.MaKhachHang.CFLReturn4 = ""
        Me.MaKhachHang.CFLReturn5 = ""
        Me.MaKhachHang.CFLReturn6 = ""
        Me.MaKhachHang.CFLReturn7 = ""
        Me.MaKhachHang.CFLShowLoad = False
        Me.MaKhachHang.ChangeFormStatus = True
        Me.MaKhachHang.ColumnKey = False
        Me.MaKhachHang.ComboLine = 5
        Me.MaKhachHang.CopyFromItem = ""
        Me.MaKhachHang.DefaultButtonClick = False
        Me.MaKhachHang.Digit = False
        Me.MaKhachHang.FieldType = "C"
        Me.MaKhachHang.FieldView = "MaKhachHang"
        Me.MaKhachHang.FormarNumber = True
        Me.MaKhachHang.FormList = False
        Me.MaKhachHang.KeyInsert = ""
        Me.MaKhachHang.LocalDecimal = False
        Me.MaKhachHang.Name = "MaKhachHang"
        Me.MaKhachHang.NoUpdate = ""
        Me.MaKhachHang.NumberDecimal = 0
        Me.MaKhachHang.ParentControl = ""
        Me.MaKhachHang.RefreshSource = False
        Me.MaKhachHang.Required = False
        Me.MaKhachHang.SequenceName = ""
        Me.MaKhachHang.ShowCalc = True
        Me.MaKhachHang.ShowDataTime = False
        Me.MaKhachHang.ShowOnlyTime = False
        Me.MaKhachHang.SQLString = ""
        Me.MaKhachHang.UpdateIfNull = ""
        Me.MaKhachHang.UpdateWhenFormLock = False
        Me.MaKhachHang.UpperValue = False
        Me.MaKhachHang.ValidateValue = True
        Me.MaKhachHang.Visible = True
        '
        'TenKhachHang
        '
        Me.TenKhachHang.AllowInsert = True
        Me.TenKhachHang.AllowUpdate = True
        Me.TenKhachHang.ButtonClick = True
        Me.TenKhachHang.Caption = "TenKhachHang"
        Me.TenKhachHang.CFLColumnHide = ""
        Me.TenKhachHang.CFLKeyField = ""
        Me.TenKhachHang.CFLPage = False
        Me.TenKhachHang.CFLReturn0 = ""
        Me.TenKhachHang.CFLReturn1 = ""
        Me.TenKhachHang.CFLReturn2 = ""
        Me.TenKhachHang.CFLReturn3 = ""
        Me.TenKhachHang.CFLReturn4 = ""
        Me.TenKhachHang.CFLReturn5 = ""
        Me.TenKhachHang.CFLReturn6 = ""
        Me.TenKhachHang.CFLReturn7 = ""
        Me.TenKhachHang.CFLShowLoad = False
        Me.TenKhachHang.ChangeFormStatus = True
        Me.TenKhachHang.ColumnKey = False
        Me.TenKhachHang.ComboLine = 5
        Me.TenKhachHang.CopyFromItem = ""
        Me.TenKhachHang.DefaultButtonClick = False
        Me.TenKhachHang.Digit = False
        Me.TenKhachHang.FieldType = "C"
        Me.TenKhachHang.FieldView = "TenKhachHang"
        Me.TenKhachHang.FormarNumber = True
        Me.TenKhachHang.FormList = False
        Me.TenKhachHang.KeyInsert = ""
        Me.TenKhachHang.LocalDecimal = False
        Me.TenKhachHang.Name = "TenKhachHang"
        Me.TenKhachHang.NoUpdate = ""
        Me.TenKhachHang.NumberDecimal = 0
        Me.TenKhachHang.ParentControl = ""
        Me.TenKhachHang.RefreshSource = False
        Me.TenKhachHang.Required = False
        Me.TenKhachHang.SequenceName = ""
        Me.TenKhachHang.ShowCalc = True
        Me.TenKhachHang.ShowDataTime = False
        Me.TenKhachHang.ShowOnlyTime = False
        Me.TenKhachHang.SQLString = ""
        Me.TenKhachHang.UpdateIfNull = ""
        Me.TenKhachHang.UpdateWhenFormLock = False
        Me.TenKhachHang.UpperValue = False
        Me.TenKhachHang.ValidateValue = True
        Me.TenKhachHang.Visible = True
        '
        'CrUser
        '
        Me.CrUser.AllowInsert = True
        Me.CrUser.AllowUpdate = True
        Me.CrUser.ButtonClick = True
        Me.CrUser.Caption = "CrUser"
        Me.CrUser.CFLColumnHide = ""
        Me.CrUser.CFLKeyField = ""
        Me.CrUser.CFLPage = False
        Me.CrUser.CFLReturn0 = ""
        Me.CrUser.CFLReturn1 = ""
        Me.CrUser.CFLReturn2 = ""
        Me.CrUser.CFLReturn3 = ""
        Me.CrUser.CFLReturn4 = ""
        Me.CrUser.CFLReturn5 = ""
        Me.CrUser.CFLReturn6 = ""
        Me.CrUser.CFLReturn7 = ""
        Me.CrUser.CFLShowLoad = False
        Me.CrUser.ChangeFormStatus = True
        Me.CrUser.ColumnKey = False
        Me.CrUser.ComboLine = 5
        Me.CrUser.CopyFromItem = ""
        Me.CrUser.DefaultButtonClick = False
        Me.CrUser.Digit = False
        Me.CrUser.FieldType = "C"
        Me.CrUser.FieldView = "CrUser"
        Me.CrUser.FormarNumber = True
        Me.CrUser.FormList = False
        Me.CrUser.KeyInsert = ""
        Me.CrUser.LocalDecimal = False
        Me.CrUser.Name = "CrUser"
        Me.CrUser.NoUpdate = ""
        Me.CrUser.NumberDecimal = 0
        Me.CrUser.ParentControl = ""
        Me.CrUser.RefreshSource = False
        Me.CrUser.Required = False
        Me.CrUser.SequenceName = ""
        Me.CrUser.ShowCalc = True
        Me.CrUser.ShowDataTime = False
        Me.CrUser.ShowOnlyTime = False
        Me.CrUser.SQLString = ""
        Me.CrUser.UpdateIfNull = ""
        Me.CrUser.UpdateWhenFormLock = False
        Me.CrUser.UpperValue = False
        Me.CrUser.ValidateValue = True
        Me.CrUser.Visible = True
        '
        'LoaiVC
        '
        Me.LoaiVC.AllowInsert = True
        Me.LoaiVC.AllowUpdate = True
        Me.LoaiVC.ButtonClick = True
        Me.LoaiVC.Caption = "LoaiVC"
        Me.LoaiVC.CFLColumnHide = ""
        Me.LoaiVC.CFLKeyField = ""
        Me.LoaiVC.CFLPage = False
        Me.LoaiVC.CFLReturn0 = ""
        Me.LoaiVC.CFLReturn1 = ""
        Me.LoaiVC.CFLReturn2 = ""
        Me.LoaiVC.CFLReturn3 = ""
        Me.LoaiVC.CFLReturn4 = ""
        Me.LoaiVC.CFLReturn5 = ""
        Me.LoaiVC.CFLReturn6 = ""
        Me.LoaiVC.CFLReturn7 = ""
        Me.LoaiVC.CFLShowLoad = False
        Me.LoaiVC.ChangeFormStatus = True
        Me.LoaiVC.ColumnKey = False
        Me.LoaiVC.ComboLine = 5
        Me.LoaiVC.CopyFromItem = ""
        Me.LoaiVC.DefaultButtonClick = False
        Me.LoaiVC.Digit = False
        Me.LoaiVC.FieldType = "C"
        Me.LoaiVC.FieldView = "LoaiVC"
        Me.LoaiVC.FormarNumber = True
        Me.LoaiVC.FormList = False
        Me.LoaiVC.KeyInsert = ""
        Me.LoaiVC.LocalDecimal = False
        Me.LoaiVC.Name = "LoaiVC"
        Me.LoaiVC.NoUpdate = ""
        Me.LoaiVC.NumberDecimal = 0
        Me.LoaiVC.ParentControl = ""
        Me.LoaiVC.RefreshSource = False
        Me.LoaiVC.Required = False
        Me.LoaiVC.SequenceName = ""
        Me.LoaiVC.ShowCalc = True
        Me.LoaiVC.ShowDataTime = False
        Me.LoaiVC.ShowOnlyTime = False
        Me.LoaiVC.SQLString = ""
        Me.LoaiVC.UpdateIfNull = ""
        Me.LoaiVC.UpdateWhenFormLock = False
        Me.LoaiVC.UpperValue = False
        Me.LoaiVC.ValidateValue = True
        Me.LoaiVC.Visible = True
        '
        'Client
        '
        Me.Client.AllowInsert = True
        Me.Client.AllowUpdate = True
        Me.Client.ButtonClick = True
        Me.Client.Caption = "Client"
        Me.Client.CFLColumnHide = ""
        Me.Client.CFLKeyField = ""
        Me.Client.CFLPage = False
        Me.Client.CFLReturn0 = ""
        Me.Client.CFLReturn1 = ""
        Me.Client.CFLReturn2 = ""
        Me.Client.CFLReturn3 = ""
        Me.Client.CFLReturn4 = ""
        Me.Client.CFLReturn5 = ""
        Me.Client.CFLReturn6 = ""
        Me.Client.CFLReturn7 = ""
        Me.Client.CFLShowLoad = False
        Me.Client.ChangeFormStatus = True
        Me.Client.ColumnKey = False
        Me.Client.ComboLine = 5
        Me.Client.CopyFromItem = ""
        Me.Client.DefaultButtonClick = False
        Me.Client.Digit = False
        Me.Client.FieldType = "C"
        Me.Client.FieldView = "Client"
        Me.Client.FormarNumber = True
        Me.Client.FormList = False
        Me.Client.KeyInsert = ""
        Me.Client.LocalDecimal = False
        Me.Client.Name = "Client"
        Me.Client.NoUpdate = ""
        Me.Client.NumberDecimal = 0
        Me.Client.ParentControl = ""
        Me.Client.RefreshSource = False
        Me.Client.Required = False
        Me.Client.SequenceName = ""
        Me.Client.ShowCalc = True
        Me.Client.ShowDataTime = False
        Me.Client.ShowOnlyTime = False
        Me.Client.SQLString = ""
        Me.Client.UpdateIfNull = ""
        Me.Client.UpdateWhenFormLock = False
        Me.Client.UpperValue = False
        Me.Client.ValidateValue = True
        Me.Client.Visible = True
        '
        'CHECKUPD
        '
        Me.CHECKUPD.AllowInsert = True
        Me.CHECKUPD.AllowUpdate = True
        Me.CHECKUPD.ButtonClick = True
        Me.CHECKUPD.Caption = "CHECKUPD"
        Me.CHECKUPD.CFLColumnHide = ""
        Me.CHECKUPD.CFLKeyField = ""
        Me.CHECKUPD.CFLPage = False
        Me.CHECKUPD.CFLReturn0 = ""
        Me.CHECKUPD.CFLReturn1 = ""
        Me.CHECKUPD.CFLReturn2 = ""
        Me.CHECKUPD.CFLReturn3 = ""
        Me.CHECKUPD.CFLReturn4 = ""
        Me.CHECKUPD.CFLReturn5 = ""
        Me.CHECKUPD.CFLReturn6 = ""
        Me.CHECKUPD.CFLReturn7 = ""
        Me.CHECKUPD.CFLShowLoad = False
        Me.CHECKUPD.ChangeFormStatus = True
        Me.CHECKUPD.ColumnKey = False
        Me.CHECKUPD.ComboLine = 5
        Me.CHECKUPD.CopyFromItem = ""
        Me.CHECKUPD.DefaultButtonClick = False
        Me.CHECKUPD.Digit = False
        Me.CHECKUPD.FieldType = "C"
        Me.CHECKUPD.FieldView = "CHECKUPD"
        Me.CHECKUPD.FormarNumber = True
        Me.CHECKUPD.FormList = False
        Me.CHECKUPD.KeyInsert = ""
        Me.CHECKUPD.LocalDecimal = False
        Me.CHECKUPD.Name = "CHECKUPD"
        Me.CHECKUPD.NoUpdate = ""
        Me.CHECKUPD.NumberDecimal = 0
        Me.CHECKUPD.ParentControl = ""
        Me.CHECKUPD.RefreshSource = False
        Me.CHECKUPD.Required = False
        Me.CHECKUPD.SequenceName = ""
        Me.CHECKUPD.ShowCalc = True
        Me.CHECKUPD.ShowDataTime = False
        Me.CHECKUPD.ShowOnlyTime = False
        Me.CHECKUPD.SQLString = ""
        Me.CHECKUPD.UpdateIfNull = ""
        Me.CHECKUPD.UpdateWhenFormLock = False
        Me.CHECKUPD.UpperValue = False
        Me.CHECKUPD.ValidateValue = True
        Me.CHECKUPD.Visible = True
        '
        'U_ButtonCus2
        '
        Me.U_ButtonCus2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.U_ButtonCus2.Appearance.Options.UseFont = True
        Me.U_ButtonCus2.DefaultUpdate = True
        Me.U_ButtonCus2.EnableWhenFormLock = False
        Me.U_ButtonCus2.Location = New System.Drawing.Point(5, 357)
        Me.U_ButtonCus2.Name = "U_ButtonCus2"
        Me.U_ButtonCus2.Size = New System.Drawing.Size(184, 36)
        Me.U_ButtonCus2.TabIndex = 552
        Me.U_ButtonCus2.Text = "In biên bản"
        '
        'SoTichKe0
        '
        Me.SoTichKe0.AllowInsert = True
        Me.SoTichKe0.AllowUpdate = True
        Me.SoTichKe0.AutoKeyFix = ""
        Me.SoTichKe0.AutoKeyName = ""
        Me.SoTichKe0.BindingSourceName = ""
        Me.SoTichKe0.ChangeFormStatus = True
        Me.SoTichKe0.CopyFromItem = ""
        Me.SoTichKe0.DefaultValue = ""
        Me.SoTichKe0.FieldName = ""
        Me.SoTichKe0.FieldType = "C"
        Me.SoTichKe0.KeyInsert = "Y"
        Me.SoTichKe0.LinkLabel = ""
        Me.SoTichKe0.Location = New System.Drawing.Point(110, 7)
        Me.SoTichKe0.Name = "SoTichKe0"
        Me.SoTichKe0.NoUpdate = "N"
        Me.SoTichKe0.PrimaryKey = ""
        Me.SoTichKe0.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.SoTichKe0.Properties.Appearance.Options.UseFont = True
        Me.SoTichKe0.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.SoTichKe0.Properties.AppearanceDisabled.Options.UseFont = True
        Me.SoTichKe0.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.SoTichKe0.Properties.AppearanceFocused.Options.UseFont = True
        Me.SoTichKe0.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.SoTichKe0.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.SoTichKe0.Properties.AutoHeight = False
        Me.SoTichKe0.Required = "N"
        Me.SoTichKe0.Size = New System.Drawing.Size(118, 26)
        Me.SoTichKe0.TabIndex = 0
        Me.SoTichKe0.TableName = ""
        Me.SoTichKe0.UpdateIfNull = "Y"
        Me.SoTichKe0.UpdateWhenFormLock = False
        Me.SoTichKe0.UpperValue = False
        Me.SoTichKe0.ViewName = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(342, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Ngày tích kê"
        '
        'TuNgay
        '
        Me.TuNgay.AllowInsert = True
        Me.TuNgay.AllowUpdate = True
        Me.TuNgay.BindingSourceName = ""
        Me.TuNgay.ChangeFormStatus = True
        Me.TuNgay.CopyFromItem = ""
        Me.TuNgay.DefaultValue = ""
        Me.TuNgay.EditValue = Nothing
        Me.TuNgay.FieldName = ""
        Me.TuNgay.FieldType = "D"
        Me.TuNgay.KeyInsert = ""
        Me.TuNgay.LinkLabel = ""
        Me.TuNgay.Location = New System.Drawing.Point(444, 7)
        Me.TuNgay.Name = "TuNgay"
        Me.TuNgay.NoUpdate = ""
        Me.TuNgay.PrimaryKey = ""
        Me.TuNgay.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.TuNgay.Properties.Appearance.Options.UseFont = True
        Me.TuNgay.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.TuNgay.Properties.AppearanceDisabled.Options.UseFont = True
        Me.TuNgay.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.TuNgay.Properties.AppearanceFocused.Options.UseFont = True
        Me.TuNgay.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.TuNgay.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TuNgay.Properties.AutoHeight = False
        Me.TuNgay.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.TuNgay.Properties.DisplayFormat.FormatString = "dd/MM/yyyy"
        Me.TuNgay.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.TuNgay.Properties.Mask.EditMask = "dd/MM/yyyy"
        Me.TuNgay.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.TuNgay.Required = "N"
        Me.TuNgay.ShowDateTime = False
        Me.TuNgay.Size = New System.Drawing.Size(161, 26)
        Me.TuNgay.TabIndex = 555
        Me.TuNgay.TableName = ""
        Me.TuNgay.TabStop = False
        Me.TuNgay.UpdateIfNull = "Y"
        Me.TuNgay.UpdateWhenFormLock = False
        Me.TuNgay.ViewName = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 19)
        Me.Label1.TabIndex = 554
        Me.Label1.Text = "Số tích kê"
        '
        'MaPTien
        '
        Me.MaPTien.AllowInsert = True
        Me.MaPTien.AllowUpdate = True
        Me.MaPTien.AutoKeyFix = ""
        Me.MaPTien.AutoKeyName = ""
        Me.MaPTien.BindingSourceName = ""
        Me.MaPTien.ChangeFormStatus = True
        Me.MaPTien.CopyFromItem = ""
        Me.MaPTien.DefaultValue = ""
        Me.MaPTien.FieldName = ""
        Me.MaPTien.FieldType = "C"
        Me.MaPTien.KeyInsert = "Y"
        Me.MaPTien.LinkLabel = ""
        Me.MaPTien.Location = New System.Drawing.Point(110, 35)
        Me.MaPTien.Name = "MaPTien"
        Me.MaPTien.NoUpdate = "N"
        Me.MaPTien.PrimaryKey = ""
        Me.MaPTien.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.MaPTien.Properties.Appearance.Options.UseFont = True
        Me.MaPTien.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.MaPTien.Properties.AppearanceDisabled.Options.UseFont = True
        Me.MaPTien.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.MaPTien.Properties.AppearanceFocused.Options.UseFont = True
        Me.MaPTien.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.MaPTien.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.MaPTien.Properties.AutoHeight = False
        Me.MaPTien.Properties.ReadOnly = True
        Me.MaPTien.Required = "N"
        Me.MaPTien.Size = New System.Drawing.Size(149, 26)
        Me.MaPTien.TabIndex = 556
        Me.MaPTien.TableName = ""
        Me.MaPTien.TabStop = False
        Me.MaPTien.UpdateIfNull = "Y"
        Me.MaPTien.UpdateWhenFormLock = False
        Me.MaPTien.UpperValue = False
        Me.MaPTien.ViewName = ""
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 41)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(95, 19)
        Me.Label3.TabIndex = 557
        Me.Label3.Text = "Phương tiện"
        '
        'U_MaKhach
        '
        Me.U_MaKhach.AllowInsert = True
        Me.U_MaKhach.AllowUpdate = True
        Me.U_MaKhach.AutoKeyFix = ""
        Me.U_MaKhach.AutoKeyName = ""
        Me.U_MaKhach.BindingSourceName = ""
        Me.U_MaKhach.ChangeFormStatus = True
        Me.U_MaKhach.CopyFromItem = ""
        Me.U_MaKhach.DefaultValue = ""
        Me.U_MaKhach.FieldName = ""
        Me.U_MaKhach.FieldType = "C"
        Me.U_MaKhach.KeyInsert = "Y"
        Me.U_MaKhach.LinkLabel = ""
        Me.U_MaKhach.Location = New System.Drawing.Point(110, 63)
        Me.U_MaKhach.Name = "U_MaKhach"
        Me.U_MaKhach.NoUpdate = "N"
        Me.U_MaKhach.PrimaryKey = ""
        Me.U_MaKhach.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_MaKhach.Properties.Appearance.Options.UseFont = True
        Me.U_MaKhach.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_MaKhach.Properties.AppearanceDisabled.Options.UseFont = True
        Me.U_MaKhach.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_MaKhach.Properties.AppearanceFocused.Options.UseFont = True
        Me.U_MaKhach.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_MaKhach.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.U_MaKhach.Properties.AutoHeight = False
        Me.U_MaKhach.Properties.ReadOnly = True
        Me.U_MaKhach.Required = "N"
        Me.U_MaKhach.Size = New System.Drawing.Size(149, 26)
        Me.U_MaKhach.TabIndex = 558
        Me.U_MaKhach.TableName = ""
        Me.U_MaKhach.TabStop = False
        Me.U_MaKhach.UpdateIfNull = "Y"
        Me.U_MaKhach.UpdateWhenFormLock = False
        Me.U_MaKhach.UpperValue = False
        Me.U_MaKhach.ViewName = ""
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(9, 69)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 19)
        Me.Label4.TabIndex = 559
        Me.Label4.Text = "Mã khách"
        '
        'U_TenKhach
        '
        Me.U_TenKhach.AllowInsert = True
        Me.U_TenKhach.AllowUpdate = True
        Me.U_TenKhach.AutoKeyFix = ""
        Me.U_TenKhach.AutoKeyName = ""
        Me.U_TenKhach.BindingSourceName = ""
        Me.U_TenKhach.ChangeFormStatus = True
        Me.U_TenKhach.CopyFromItem = ""
        Me.U_TenKhach.DefaultValue = ""
        Me.U_TenKhach.FieldName = ""
        Me.U_TenKhach.FieldType = "C"
        Me.U_TenKhach.KeyInsert = "Y"
        Me.U_TenKhach.LinkLabel = ""
        Me.U_TenKhach.Location = New System.Drawing.Point(110, 91)
        Me.U_TenKhach.Name = "U_TenKhach"
        Me.U_TenKhach.NoUpdate = "N"
        Me.U_TenKhach.PrimaryKey = ""
        Me.U_TenKhach.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_TenKhach.Properties.Appearance.Options.UseFont = True
        Me.U_TenKhach.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_TenKhach.Properties.AppearanceDisabled.Options.UseFont = True
        Me.U_TenKhach.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_TenKhach.Properties.AppearanceFocused.Options.UseFont = True
        Me.U_TenKhach.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_TenKhach.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.U_TenKhach.Properties.AutoHeight = False
        Me.U_TenKhach.Properties.ReadOnly = True
        Me.U_TenKhach.Required = "N"
        Me.U_TenKhach.Size = New System.Drawing.Size(495, 26)
        Me.U_TenKhach.TabIndex = 560
        Me.U_TenKhach.TableName = ""
        Me.U_TenKhach.TabStop = False
        Me.U_TenKhach.UpdateIfNull = "Y"
        Me.U_TenKhach.UpdateWhenFormLock = False
        Me.U_TenKhach.UpperValue = False
        Me.U_TenKhach.ViewName = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(9, 97)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(82, 19)
        Me.Label5.TabIndex = 561
        Me.Label5.Text = "Tên khách"
        '
        'U_Client
        '
        Me.U_Client.AllowInsert = True
        Me.U_Client.AllowUpdate = True
        Me.U_Client.AutoKeyFix = ""
        Me.U_Client.AutoKeyName = ""
        Me.U_Client.BindingSourceName = ""
        Me.U_Client.ChangeFormStatus = True
        Me.U_Client.CopyFromItem = ""
        Me.U_Client.DefaultValue = ""
        Me.U_Client.FieldName = ""
        Me.U_Client.FieldType = "C"
        Me.U_Client.KeyInsert = "Y"
        Me.U_Client.LinkLabel = ""
        Me.U_Client.Location = New System.Drawing.Point(444, 39)
        Me.U_Client.Name = "U_Client"
        Me.U_Client.NoUpdate = "N"
        Me.U_Client.PrimaryKey = ""
        Me.U_Client.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_Client.Properties.Appearance.Options.UseFont = True
        Me.U_Client.Properties.AppearanceDisabled.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_Client.Properties.AppearanceDisabled.Options.UseFont = True
        Me.U_Client.Properties.AppearanceFocused.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_Client.Properties.AppearanceFocused.Options.UseFont = True
        Me.U_Client.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.U_Client.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.U_Client.Properties.AutoHeight = False
        Me.U_Client.Properties.ReadOnly = True
        Me.U_Client.Required = "N"
        Me.U_Client.Size = New System.Drawing.Size(49, 26)
        Me.U_Client.TabIndex = 562
        Me.U_Client.TableName = ""
        Me.U_Client.TabStop = False
        Me.U_Client.UpdateIfNull = "Y"
        Me.U_Client.UpdateWhenFormLock = False
        Me.U_Client.UpperValue = False
        Me.U_Client.ViewName = ""
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(402, 42)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 19)
        Me.Label6.TabIndex = 563
        Me.Label6.Text = "Kho"
        '
        'FrmBienBanMau_Add
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1060, 405)
        Me.Controls.Add(Me.U_Client)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.U_TenKhach)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.U_MaKhach)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.MaPTien)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.SoTichKe0)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TuNgay)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.U_ButtonCus2)
        Me.Controls.Add(Me.TrueDBGrid2)
        Me.DefaultSave = False
        Me.MaximizeBox = False
        Me.Name = "FrmBienBanMau_Add"
        Me.Text = "FrmBienBanMau_Add"
        Me.Controls.SetChildIndex(Me.TrueDBGrid2, 0)
        Me.Controls.SetChildIndex(Me.U_ButtonCus2, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.TuNgay, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.SoTichKe0, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.MaPTien, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.U_MaKhach, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.U_TenKhach, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.U_Client, 0)
        CType(Me.pv_LineRemove, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pv_TableEdit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pv_GridViewEdit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TrueDBGrid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SoTichKe0.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TuNgay.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TuNgay.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MaPTien.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.U_MaKhach.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.U_TenKhach.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.U_Client.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TrueDBGrid2 As U_TextBox.TrueDBGrid
    Friend WithEvents GridView2 As U_TextBox.GridView
    Friend WithEvents ID As U_TextBox.GridColumn
    Friend WithEvents MaHangHoa As U_TextBox.GridColumn
    Friend WithEvents TenHangHoa As U_TextBox.GridColumn
    Friend WithEvents BeXuat As U_TextBox.GridColumn
    Friend WithEvents SoNiem As U_TextBox.GridColumn
    Friend WithEvents U_ButtonCus2 As U_TextBox.U_ButtonCus
    Friend WithEvents SoTichKe0 As U_TextBox.U_TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TuNgay As U_TextBox.U_DateEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents MaPTien As U_TextBox.U_TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents U_MaKhach As U_TextBox.U_TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents U_TenKhach As U_TextBox.U_TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents SoTichKe As U_TextBox.GridColumn
    Friend WithEvents SoBienBan As U_TextBox.GridColumn
    Friend WithEvents NgayTichKe As U_TextBox.GridColumn
    Friend WithEvents MaPhuongTien As U_TextBox.GridColumn
    Friend WithEvents MaKhachHang As U_TextBox.GridColumn
    Friend WithEvents TenKhachHang As U_TextBox.GridColumn
    Friend WithEvents CrUser As U_TextBox.GridColumn
    Friend WithEvents LoaiVC As U_TextBox.GridColumn
    Friend WithEvents CHECKUPD As U_TextBox.GridColumn
    Friend WithEvents U_Client As U_TextBox.U_TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents SoNiem1 As U_TextBox.GridColumn
    Friend WithEvents SoNiemHNTT As U_TextBox.GridColumn
    Friend WithEvents Client As U_TextBox.GridColumn
End Class
