Public Class KV2_TicKeMau_Sub

    Dim p_aaaaRowCount As Integer = 0

    Private Sub xrLabelAAAA_BeforePrint(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs)

        Dim label As New DevExpress.XtraReports.UI.XRLabel
        label = CType(sender, DevExpress.XtraReports.UI.XRLabel)
        p_aaaaRowCount = p_aaaaRowCount + 1
        If p_aaaaRowCount = 1 Then
            label.Text = "Tên mặt hàng"
        Else
            label.Text = ""
        End If

        'label.Text = (_aaaaRowCount == 1) ? "AAAA" : string.Empty;
    End Sub

End Class