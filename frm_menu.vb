Public Class frm_menu
    Private Sub EditarContasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditarContasToolStripMenuItem.Click

    End Sub

    Private Sub NovaContaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NovaContaToolStripMenuItem.Click
        frm_cadastro.ShowDialog()
    End Sub

    Private Sub EditarContasToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles EditarContasToolStripMenuItem1.Click
        frm_editarcontas.ShowDialog()
    End Sub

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