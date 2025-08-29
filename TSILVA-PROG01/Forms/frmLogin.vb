Public Class frmLogin

    Public mFLG_Entidade As String = "C"
    Public mCard_Entidade As String
    Private Sub picLogin_Click(sender As Object, e As EventArgs)
        cmdLogin()
    End Sub
    Sub cmdLogin()
        If TextEditCard.Text <> "" Then
            Dim mLogins As ClsEntidades = ClsEntidades.GetEntidadesByCard(TextEditCard.Text)

            If mLogins.Login Is Nothing Then
                MsgBox("Não foi possível localizar a conta associada a este cartão ou ela não pertence a um motorista..")
                TextEditCard.Text = ""
            Else
                mFLG_Entidade = mLogins.FLG_Entidade
                mCard_Entidade = mLogins.Num_Cartao

                If mFLG_Entidade = "M" Then

                    frmMain.Show()
                    Me.Hide()

                    TextEditCard.Text = ""
                Else
                    MsgBox("Não foi possível localizar a conta associada a este cartão ou ela não pertence a um motorista..")
                    TextEditCard.Text = ""
                End If
            End If
        End If
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        TextEditCard.Focus()
    End Sub

    Private Sub TextEditPassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextEditCard.KeyPress
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            SendKeys.Send("{TAB}")
            e.Handled = True
            cmdLogin()
        End If
    End Sub
End Class