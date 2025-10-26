Public Class frm_cadastro
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub frm_cadastro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conectar_banco()


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If txt_cpf.Text = "" Or txt_senha.Text = "" Or txt_email.Text = "" Or txt_nome.Text = "" Then
            MsgBox("Preencha todos os campos.", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")


        Else
            sql = $"select * from tb_clientes where cpf='{txt_cpf.Text}'"
            rs = db.Execute(sql)
            If rs.EOF = False Then
                MsgBox("CPF já cadastrado!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")

            Else
                sql = $"insert into tb_clientes (cpf,nome,email,senha,admin) values
                       ('{txt_cpf.Text}', '{txt_nome.Text}','{txt_email.Text}','{txt_senha.Text}',{CInt(ckb_adm.Checked)})"

                rs = db.Execute(UCase(sql))
                MsgBox("Conta criada com sucesso!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")
                resp = MsgBox("Deseja criar outra conta?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "ATENÇÃO")

                If resp = MsgBoxResult.Yes Then


                    txt_cpf.Clear()
                    txt_nome.Clear()
                    txt_email.Clear()
                    txt_senha.Clear()
                    ckb_adm.Checked = False
                    txt_cpf.Focus()
                Else
                    Me.Close()

                End If

            End If
        End If





    End Sub


End Class