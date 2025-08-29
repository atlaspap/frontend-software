Public Class frmReport
    Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.WindowState = FormWindowState.Normal
        Me.StartPosition = FormStartPosition.CenterParent

        With Me.DocumentViewer1
            bbiZoom.EditValue = 400
        End With
    End Sub
End Class