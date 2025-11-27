<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.lbDados = New System.Windows.Forms.ListBox()
        Me.btnEstudantes = New System.Windows.Forms.Button()
        Me.btnCursos = New System.Windows.Forms.Button()
        Me.btnFiltrarAlunosPorCurso = New System.Windows.Forms.Button()
        Me.btnSair = New System.Windows.Forms.Button()
        Me.btnCombinarDados = New System.Windows.Forms.Button()
        Me.btnFiltrarCursos = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbDados
        '
        Me.lbDados.FormattingEnabled = True
        Me.lbDados.Location = New System.Drawing.Point(12, 12)
        Me.lbDados.Name = "lbDados"
        Me.lbDados.Size = New System.Drawing.Size(853, 342)
        Me.lbDados.TabIndex = 0
        '
        'btnEstudantes
        '
        Me.btnEstudantes.Location = New System.Drawing.Point(12, 381)
        Me.btnEstudantes.Name = "btnEstudantes"
        Me.btnEstudantes.Size = New System.Drawing.Size(258, 86)
        Me.btnEstudantes.TabIndex = 1
        Me.btnEstudantes.Text = "Obter Estudantes"
        Me.btnEstudantes.UseVisualStyleBackColor = True
        '
        'btnCursos
        '
        Me.btnCursos.Location = New System.Drawing.Point(306, 381)
        Me.btnCursos.Name = "btnCursos"
        Me.btnCursos.Size = New System.Drawing.Size(258, 86)
        Me.btnCursos.TabIndex = 2
        Me.btnCursos.Text = "Obter Cursos"
        Me.btnCursos.UseVisualStyleBackColor = True
        '
        'btnFiltrarAlunosPorCurso
        '
        Me.btnFiltrarAlunosPorCurso.Location = New System.Drawing.Point(607, 381)
        Me.btnFiltrarAlunosPorCurso.Name = "btnFiltrarAlunosPorCurso"
        Me.btnFiltrarAlunosPorCurso.Size = New System.Drawing.Size(258, 86)
        Me.btnFiltrarAlunosPorCurso.TabIndex = 3
        Me.btnFiltrarAlunosPorCurso.Text = "Filtrar Alunos por Curso"
        Me.btnFiltrarAlunosPorCurso.UseVisualStyleBackColor = True
        '
        'btnSair
        '
        Me.btnSair.Location = New System.Drawing.Point(607, 486)
        Me.btnSair.Name = "btnSair"
        Me.btnSair.Size = New System.Drawing.Size(258, 86)
        Me.btnSair.TabIndex = 6
        Me.btnSair.Text = "Sair"
        Me.btnSair.UseVisualStyleBackColor = True
        '
        'btnCombinarDados
        '
        Me.btnCombinarDados.Location = New System.Drawing.Point(306, 486)
        Me.btnCombinarDados.Name = "btnCombinarDados"
        Me.btnCombinarDados.Size = New System.Drawing.Size(258, 86)
        Me.btnCombinarDados.TabIndex = 5
        Me.btnCombinarDados.Text = "Combinar Dados"
        Me.btnCombinarDados.UseVisualStyleBackColor = True
        '
        'btnFiltrarCursos
        '
        Me.btnFiltrarCursos.Location = New System.Drawing.Point(12, 486)
        Me.btnFiltrarCursos.Name = "btnFiltrarCursos"
        Me.btnFiltrarCursos.Size = New System.Drawing.Size(258, 86)
        Me.btnFiltrarCursos.TabIndex = 4
        Me.btnFiltrarCursos.Text = "Filtrar Cursos"
        Me.btnFiltrarCursos.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(877, 600)
        Me.Controls.Add(Me.btnSair)
        Me.Controls.Add(Me.btnCombinarDados)
        Me.Controls.Add(Me.btnFiltrarCursos)
        Me.Controls.Add(Me.btnFiltrarAlunosPorCurso)
        Me.Controls.Add(Me.btnCursos)
        Me.Controls.Add(Me.btnEstudantes)
        Me.Controls.Add(Me.lbDados)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lbDados As ListBox
    Friend WithEvents btnEstudantes As Button
    Friend WithEvents btnCursos As Button
    Friend WithEvents btnFiltrarAlunosPorCurso As Button
    Friend WithEvents btnSair As Button
    Friend WithEvents btnCombinarDados As Button
    Friend WithEvents btnFiltrarCursos As Button
End Class
