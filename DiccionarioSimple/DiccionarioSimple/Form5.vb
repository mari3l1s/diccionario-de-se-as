Public Class Form5
    'diccionario
    Private diccionario As New Dictionary(Of String, (String, String)) From {
    {"abrazar", ("Abrazar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\abrazar2.png")},
        {"amar", ("amar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\amar2.png")},
        {"andar", ("andar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\andar2.png")},
        {"aprender", ("aprender", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\aprender2.png")},
        {"ayudar", ("ayudar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\ayudar2.png")},
        {"beber", ("beber", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\beber2.png")},
        {"besar", ("besar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\andar2.png")},
        {"comer", ("comer", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\comer2.png")},
        {"comprar", ("comprar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\comprar2.png")},
        {"conocer", ("conocer", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\conocer2.png")},
        {"contar", ("contar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\contar2.png")},
        {"correr", ("correr", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\correr2.png")},
        {"cortar", ("cortar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\cortar2.png")},
        {"crecer", ("crecer", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\crecer2.png")},
        {"planta", ("crecer-planta", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\crecer-planta2.png")},
        {"descansar", ("descansar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\descansar2.png")},
        {"dormir", ("dormir", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\dormir2.png")},
        {"ducharse", ("ducharse", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\ducharse2.png")},
        {"entender", ("entender", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\entender2.png")},
        {"escribir", ("escribir", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\escribir2.png")},
        {"explicar", ("explicar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\explicar2.png")},
        {"gritar", ("gritar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\gritar2.png")},
        {"verbo", ("verbo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\gustar2.png")},
        {"gustar", ("gustar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\verbo2.png")}
    }

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub FamiliaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FamiliaToolStripMenuItem.Click
        Dim FormularioF As New Form2
        FormularioF.Show()
    End Sub

    Private Sub BuscarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BuscarToolStripMenuItem.Click
        Dim formB As New Form1
        formB.Show()
    End Sub
End Class