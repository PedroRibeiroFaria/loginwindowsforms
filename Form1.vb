Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If txt_usuario.Text = "" Or txt_senha.Text = "" Then
            MsgBox("Preencha todos os campos.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")

        ElseIf txt_usuario.Text = "admin" And txt_senha.Text = "admin" Then
            MsgBox("ADM logado com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "ATENÇÃO")
            frm_menu.ShowDialog()
            txt_usuario.Clear()
            txt_senha.Clear()


        Else
            sql = $"select * from tb_clientes where email = '{txt_usuario.Text}' and senha = '{txt_senha.Text}' and admin = True"
            rs = db.Execute(sql)
            If rs.EOF = False Then
                MsgBox("ADM logado com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "AVISO")
                frm_menu.ShowDialog()
                txt_usuario.Clear()
                txt_senha.Clear()
            Else
                sql = $"select * from tb_clientes where email = '{txt_usuario.Text}' and senha = '{txt_senha.Text}' and admin = False"
                rs = db.Execute(sql)
                If rs.EOF = False Then
                    MsgBox("Login realizado com sucesso!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "AVISO")
                    txt_usuario.Clear()
                    txt_senha.Clear()
                    frm_usuario.ShowDialog()


                Else
                    MsgBox("Usuário ou senha incorretos!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")
                End If
            End If
        End If







    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        conectar_banco()
    End Sub
End Class
