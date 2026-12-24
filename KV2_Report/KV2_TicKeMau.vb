Public Class KV2_TicKeMau

    Dim p_aaaaRowCount As Integer = 0

    'Private Sub dfvgf(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
    '    Dim label As New DevExpress.XtraReports.UI.XRLabel
    '    label = CType(sender, DevExpress.XtraReports.UI.XRLabel)
    '    p_aaaaRowCount = p_aaaaRowCount + 1
    '    If p_aaaaRowCount = 1 Then
    '        label.Text = "Tên mặt hàng"
    '    Else
    '        label.Text = ""
    '    End If

    '    'label.Text = (_aaaaRowCount == 1) ? "AAAA" : string.Empty;
    'End Sub


    Private Sub TenMatHang(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles Detail2.BeforePrint
        Dim label As New DevExpress.XtraReports.UI.XRLabel
        label = XrLabel8    ' CType(sender, DevExpress.XtraReports.UI.XRLabel)
        p_aaaaRowCount = p_aaaaRowCount + 1
        If p_aaaaRowCount = 1 Then
            label.Text = "Tên mặt hàng: "
        Else
            label.Text = ""
        End If

        'label.Text = (_aaaaRowCount == 1) ? "AAAA" : string.Empty;
    End Sub

    Private Sub Nhom(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles GroupHeader2.BeforePrint
        p_aaaaRowCount = 0
    End Sub
End Class