Public Class Form4
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"animal", ("animal", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\animal2.png")},
        {"abeja", ("abeja", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\abeja2.png")},
        {"aguila", ("aguila", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\aguila2.png")},
        {"ballena", ("ballena", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\ballena2.png")},
        {"burro", ("burro/burra", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\burro2.png")},
        {"caballo", ("caballo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\caballo2.png")},
        {"cabra", ("cabra", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\cabra2.png")},
        {"camello", ("camello", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\camello2.png")},
        {"cerdo", ("cerdo/cerda", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\cerdo2.png")},
        {"cocodrilo", ("cocodrilo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\cocodrilo2.png")},
        {"conejo", ("coneja", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\conejo2.png")},
        {"delfin", ("delfin", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\delfin2.png")},
        {"elefante", ("elefante", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\elefante2.png")},
        {"foca", ("foca", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\foca2.png")},
        {"gallina", ("gallina", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\gallina2.png")},
        {"gato", ("gato/gata", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\gato2.png")},
        {"granja", ("granja", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\granja2.png")},
        {"jirafa", ("jirafa", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\jirafa2.png")},
        {"león", ("león/leona", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\leon2.png")},
        {"loro", ("loro", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\loro2.png")},
        {"perro", ("perro", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\perro2.png")},
        {"tiburon", ("tiburon", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\tiburon2.png")}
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