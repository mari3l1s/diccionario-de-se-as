Public Class Form4
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"animal", ("animal", ".\lenguaje_de_señas\animales\animal2.png")},
        {"abeja", ("abeja", ".\lenguaje_de_señas\animales\abeja2.png")},
        {"aguila", ("aguila", ".\lenguaje_de_señas\animales\aguila2.png")},
        {"ballena", ("ballena", ".\lenguaje_de_señas\animales\ballena2.png")},
        {"burro", ("burro/burra", ".\lenguaje_de_señas\animales\burro2.png")},
        {"caballo", ("caballo", ".\lenguaje_de_señas\animales\caballo2.png")},
        {"cabra", ("cabra", ".\lenguaje_de_señas\animales\cabra2.png")},
        {"camello", ("camello", ".\lenguaje_de_señas\animales\camello2.png")},
        {"cerdo", ("cerdo/cerda", ".\lenguaje_de_señas\animales\cerdo2.png")},
        {"cocodrilo", ("cocodrilo", ".\lenguaje_de_señas\animales\cocodrilo2.png")},
        {"conejo", ("coneja", ".\lenguaje_de_señas\animales\conejo2.png")},
        {"delfin", ("delfin", ".\lenguaje_de_señas\animales\delfin2.png")},
        {"elefante", ("elefante", ".\lenguaje_de_señas\animales\elefante2.png")},
        {"foca", ("foca", ".\lenguaje_de_señas\animales\foca2.png")},
        {"gallina", ("gallina", ".\lenguaje_de_señas\animales\gallina2.png")},
        {"gato", ("gato/gata", ".\lenguaje_de_señas\animales\gato2.png")},
        {"granja", ("granja", ".\lenguaje_de_señas\animales\granja2.png")},
        {"jirafa", ("jirafa", ".\lenguaje_de_señas\animales\jirafa2.png")},
        {"león", ("león/leona", ".\lenguaje_de_señas\animales\leon2.png")},
        {"loro", ("loro", ".\lenguaje_de_señas\animales\loro2.png")},
        {"perro", ("perro", ".\lenguaje_de_señas\animales\perro2.png")},
        {"tiburon", ("tiburon", ".\lenguaje_de_señas\animales\tiburon2.png")}
        }

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim panelExterno As New Panel()
        panelExterno.Dock = DockStyle.Fill
        panelExterno.Padding = New Padding(40, 100, 0, 20)
        Me.Controls.Add(panelExterno)


        Dim flowLayoutPanel As New FlowLayoutPanel()
        flowLayoutPanel.Dock = DockStyle.Fill
        flowLayoutPanel.AutoScroll = True
        panelExterno.Controls.Add(flowLayoutPanel)


        For Each kvp In diccionario
            Dim palabra As String = kvp.Key
            Dim info As (String, String) = kvp.Value


            Dim panelImagen As New Panel()
            panelImagen.Size = New Size(100, 120)
            panelImagen.Location = New Point(0, 0)

            Dim pictureBox As New PictureBox()
            pictureBox.Size = New Size(200, 200)
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom
            pictureBox.ImageLocation = info.Item2
            pictureBox.Load()
            Dim label As New Label()
            label.Text = info.Item1
            label.TextAlign = ContentAlignment.MiddleCenter
            label.BackColor = Color.FromArgb(128, Color.White)
            label.Dock = DockStyle.Bottom
            label.Height = 20


            flowLayoutPanel.Controls.Add(pictureBox)
            flowLayoutPanel.Controls.Add(label)
            flowLayoutPanel.Controls.Add(panelImagen)
        Next
    End Sub



    Private Sub AbcToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AbcToolStripMenuItem.Click
        Dim FormularioABC As New Form3
        FormularioABC.Show()
    End Sub

    Private Sub FamiliaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FamiliaToolStripMenuItem.Click
        Dim FormularioF As New Form2
        FormularioF.Show()
    End Sub

    Private Sub VerbosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerbosToolStripMenuItem.Click
        Dim FormularioV As New Form5
        FormularioV.Show()
    End Sub

    Private Sub BuscarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BuscarToolStripMenuItem.Click
        Dim formB As New Form1
        formB.Show()
    End Sub
End Class