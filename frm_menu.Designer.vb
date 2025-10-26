<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_menu
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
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

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.CadastrarToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NovaContaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarContasToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditarContasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SairDaContaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EncerrarAplicativoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CadastrarToolStripMenuItem, Me.EditarContasToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 1, 0, 1)
        Me.MenuStrip1.Size = New System.Drawing.Size(533, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'CadastrarToolStripMenuItem
        '
        Me.CadastrarToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NovaContaToolStripMenuItem, Me.EditarContasToolStripMenuItem1})
        Me.CadastrarToolStripMenuItem.Name = "CadastrarToolStripMenuItem"
        Me.CadastrarToolStripMenuItem.Size = New System.Drawing.Size(66, 22)
        Me.CadastrarToolStripMenuItem.Text = "Cadastro"
        '
        'NovaContaToolStripMenuItem
        '
        Me.NovaContaToolStripMenuItem.Name = "NovaContaToolStripMenuItem"
        Me.NovaContaToolStripMenuItem.Size = New System.Drawing.Size(144, 22)
        Me.NovaContaToolStripMenuItem.Text = "Nova Conta"
        '
        'EditarContasToolStripMenuItem1
        '
        Me.EditarContasToolStripMenuItem1.Name = "EditarContasToolStripMenuItem1"
        Me.EditarContasToolStripMenuItem1.Size = New System.Drawing.Size(144, 22)
        Me.EditarContasToolStripMenuItem1.Text = "Editar Contas"
        '
        'EditarContasToolStripMenuItem
        '
        Me.EditarContasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SairDaContaToolStripMenuItem, Me.EncerrarAplicativoToolStripMenuItem})
        Me.EditarContasToolStripMenuItem.Name = "EditarContasToolStripMenuItem"
        Me.EditarContasToolStripMenuItem.Size = New System.Drawing.Size(38, 22)
        Me.EditarContasToolStripMenuItem.Text = "Sair"
        '
        'SairDaContaToolStripMenuItem
        '
        Me.SairDaContaToolStripMenuItem.Name = "SairDaContaToolStripMenuItem"
        Me.SairDaContaToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.SairDaContaToolStripMenuItem.Text = "Sair Da Conta"
        '
        'EncerrarAplicativoToolStripMenuItem
        '
        Me.EncerrarAplicativoToolStripMenuItem.Name = "EncerrarAplicativoToolStripMenuItem"
        Me.EncerrarAplicativoToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.EncerrarAplicativoToolStripMenuItem.Text = "Encerrar Aplicativo"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(26, 130)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(495, 42)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "TELA DE ADMINISTRADOR"
        '
        'frm_menu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(533, 292)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frm_menu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "menu"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CadastrarToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NovaContaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EditarContasToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents EditarContasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SairDaContaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents EncerrarAplicativoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
End Class
