Public Class Form5
    'diccionario
    Private diccionario As New Dictionary(Of String, (String, String)) From {
    {"abrazar", ("Abrazar", ".\lenguaje_de_señas\verbos\abrazar2.png")},
        {"amar", ("amar", ".\lenguaje_de_señas\verbos\amar2.png")},
        {"andar", ("andar", ".\lenguaje_de_señas\verbos\andar2.png")},
        {"aprender", ("aprender", ".\lenguaje_de_señas\verbos\aprender2.png")},
        {"ayudar", ("ayudar", ".\lenguaje_de_señas\verbos\ayudar2.png")},
        {"beber", ("beber", ".\lenguaje_de_señas\verbos\beber2.png")},
        {"besar", ("besar", ".\lenguaje_de_señas\verbos\andar2.png")},
        {"comer", ("comer", ".\lenguaje_de_señas\verbos\comer2.png")},
        {"comprar", ("comprar", ".\lenguaje_de_señas\verbos\comprar2.png")},
        {"conocer", ("conocer", ".\lenguaje_de_señas\verbos\conocer2.png")},
        {"contar", ("contar", ".\lenguaje_de_señas\verbos\contar2.png")},
        {"correr", ("correr", ".\lenguaje_de_señas\verbos\correr2.png")},
        {"cortar", ("cortar", ".\lenguaje_de_señas\verbos\cortar2.png")},
        {"crecer", ("crecer", ".\lenguaje_de_señas\verbos\crecer2.png")},
        {"planta", ("crecer-planta", ".\lenguaje_de_señas\verbos\crecer-planta2.png")},
        {"descansar", ("descansar", ".\lenguaje_de_señas\verbos\descansar2.png")},
        {"dormir", ("dormir", ".\lenguaje_de_señas\verbos\dormir2.png")},
        {"ducharse", ("ducharse", ".\lenguaje_de_señas\verbos\ducharse2.png")},
        {"entender", ("entender", ".\lenguaje_de_señas\verbos\entender2.png")},
        {"escribir", ("escribir", ".\lenguaje_de_señas\verbos\escribir2.png")},
        {"explicar", ("explicar", ".\lenguaje_de_señas\verbos\explicar2.png")},
        {"gritar", ("gritar", ".\lenguaje_de_señas\verbos\gritar2.png")},
        {"verbo", ("verbo", ".\lenguaje_de_señas\verbos\gustar2.png")},
        {"gustar", ("gustar", ".\lenguaje_de_señas\verbos\verbo2.png")}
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