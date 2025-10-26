Public Class frm_usuario
    Private Sub SairDaContaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SairDaContaToolStripMenuItem.Click
        resp = MsgBox("Deseja realmente Sair?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "ATENÇÃO")
        If resp = MsgBoxResult.Yes Then
            Me.Close()
        End If

    End Sub

    Private Sub EncerrarAplicativoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EncerrarAplicativoToolStripMenuItem.Click
        resp = MsgBox("Deseja realmente Fechar o Aplicativo?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "ATENÇÃO")
        If resp = MsgBoxResult.Yes Then
            Application.Exit()

        End If
    End Sub
End Class