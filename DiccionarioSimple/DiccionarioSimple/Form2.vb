Public Class Form2
    Private diccionario As New Dictionary(Of String, (String, String)) From {
           {"familia", ("Familia", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\familia2.png")},
           {"abuelo", ("Abuelo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\abuelo.png")},
        {"amigo", ("Amigo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\amigo.png")},
        {"bebé", ("bebé", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\bebe.png")},
        {"hermano", ("hermano", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\hermano.png")},
        {"mamá", ("mamá", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\mama.png")},
        {"niña", ("niña", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\nina.png")},
        {"niño", ("niño", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\nino.png")},
        {"papá", ("papá", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\papa.png")},
        {"persona", ("persona", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\persona.png")},
        {"primo", ("primo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\primo.png")},
        {"tio", ("tio", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\tio.png")},
        {"ciego", ("ciego", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\ciego.png")},
        {"sordo", ("sordo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\sordo.png")}
           }

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub AnimalesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnimalesToolStripMenuItem.Click
        Dim FormularioA As New Form4
        FormularioA.Show()
    End Sub

    Private Sub VerbosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VerbosToolStripMenuItem.Click
        Dim formv As New Form5
        formv.Show()
    End Sub

    Private Sub BuscarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BuscarToolStripMenuItem.Click
        Dim formB As New Form1
        formB.Show()
    End Sub


End Class