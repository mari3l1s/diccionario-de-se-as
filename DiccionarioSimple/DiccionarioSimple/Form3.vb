Public Class Form3
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"a", ("A", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\a.png")},
        {"b", ("B", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\b.png")},
        {"c", ("C", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\c.png")},
        {"ch", ("CH", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\ch.png")},
        {"d", ("D", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\d.png")},
        {"e", ("E", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\e.png")},
        {"f", ("F", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\f.png")},
        {"g", ("G", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\g.png")},
        {"h", ("H", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\h.png")},
        {"i", ("I", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\i.png")},
        {"j", ("J", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\j.png")},
        {"k", ("K", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\k.png")},
        {"l", ("L", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\L.png")},
        {"ll", ("LL", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\ll.png")},
        {"m", ("M", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\m.png")},
        {"n", ("N", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\n.png")},
        {"ñ", ("Ñ", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\n-fuerte.png")},
        {"o", ("O", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\o.png")},
        {"p", ("P", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\p.png")},
        {"q", ("Q", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\q.png")},
        {"r", ("R", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\r.png")},
        {"rr", ("RR", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\rr-sinlogo.png")},
        {"s", ("S", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\s.png")},
        {"t", ("T", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\t.png")},
        {"u", ("U", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\u.png")},
        {"v", ("V", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\v.png")},
        {"w", ("W", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\w.png")},
        {"x", ("X", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\x.png")},
        {"y", ("Y", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\y.png")},
        {"z", ("Z", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\z.png")}
    }

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim panelExterno As New Panel()
        panelExterno.Dock = DockStyle.Fill
        panelExterno.Padding = New Padding(40, 100, 0, 20)
        Me.Controls.Add(panelExterno)


        Dim flowLayoutPanel As New FlowLayoutPanel()
        flowLayoutPanel.Dock = DockStyle.Fill
        panelExterno.Controls.Add(flowLayoutPanel)
        flowLayoutPanel.AutoScroll = True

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
    Private Sub FamiliaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FamiliaToolStripMenuItem.Click
        Dim FormularioF As New Form2
        FormularioF.Show()
    End Sub

    Private Sub AnimalesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AnimalesToolStripMenuItem.Click
        Dim FormularioA As New Form4()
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