Public Class frm_editarcontas
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles ckb_adm.CheckedChanged

    End Sub



    Private Sub dgv_dados_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_dados.CellContentClick
        With dgv_dados
            If .CurrentRow.Cells(3).Selected = True Then
                aux_cpf = .CurrentRow.Cells(1).Value
                sql = $"select * from tb_clientes where cpf ='{aux_cpf}'"
                rs = db.Execute(sql)
                txt_cpf.Text = rs.Fields(1).Value
                txt_nome.Text = rs.Fields(2).Value
                txt_email.Text = rs.Fields(3).Value
                txt_senha.Text = rs.Fields(4).Value
                ckb_adm.Checked = Convert.ToBoolean(rs.Fields(5).Value)

            ElseIf .CurrentRow.Cells(4).Selected = True Then
                aux_cpf = .CurrentRow.Cells(1).Value
                resp = MsgBox("Deseja realmente Excluir?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "ATENÇÃO")

                If resp = MsgBoxResult.Yes Then
                    sql = $"delete from tb_clientes where cpf='{aux_cpf}'"
                    rs = db.Execute(sql)
                    carregar_dados()

                End If
            Else
                Exit Sub
            End If
        End With
    End Sub

    Private Sub frm_editarcontas_Load(sender As Object, e As EventArgs) Handles Me.Load
        conectar_banco()
        carregar_dados()
    End Sub

    Private Sub btn_salvar_Click(sender As Object, e As EventArgs) Handles btn_salvar.Click

        sql = $"select * from tb_clientes where cpf='{txt_cpf.Text}'"
        rs = db.Execute(sql)
        If rs.EOF = False Then
            sql = $"update tb_clientes set nome='{txt_nome.Text}', " &
                            $"email='{txt_email.Text}', " &
                            $"senha='{txt_senha.Text}', " &
                            $"admin={CInt(ckb_adm.Checked)} " &
                            $"WHERE cpf='{txt_cpf.Text}'"

            rs = db.Execute(UCase(sql))
            MsgBox("Dados alterados com sucesso!", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "ATENÇÃO")
        End If
        txt_cpf.Clear()
        txt_nome.Clear()
        txt_email.Clear()
        txt_senha.Clear()
        ckb_adm.Checked = False
        txt_cpf.Focus()
        carregar_dados()
    End Sub
End Class