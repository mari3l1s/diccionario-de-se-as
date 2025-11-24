Public Class Form3
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"a", ("A", ".\lenguaje_de_señas\abc\a.png")},
        {"b", ("B", ".\lenguaje_de_señas\abc\b.png")},
        {"c", ("C", ".\lenguaje_de_señas\abc\c.png")},
        {"ch", ("CH", ".\lenguaje_de_señas\abc\ch.png")},
        {"d", ("D", ".\lenguaje_de_señas\abc\d.png")},
        {"e", ("E", ".\lenguaje_de_señas\abc\e.png")},
        {"f", ("F", ".\lenguaje_de_señas\abc\f.png")},
        {"g", ("G", ".\lenguaje_de_señas\abc\g.png")},
        {"h", ("H", ".\lenguaje_de_señas\abc\h.png")},
        {"i", ("I", ".\lenguaje_de_señas\abc\i.png")},
        {"j", ("J", ".\lenguaje_de_señas\abc\j.png")},
        {"k", ("K", ".\lenguaje_de_señas\abc\k.png")},
        {"l", ("L", ".\lenguaje_de_señas\abc\L.png")},
        {"ll", ("LL", ".\lenguaje_de_señas\abc\ll.png")},
        {"m", ("M", ".\lenguaje_de_señas\abc\m.png")},
        {"n", ("N", ".\lenguaje_de_señas\abc\n.png")},
        {"ñ", ("Ñ", ".\lenguaje_de_señas\abc\n-fuerte.png")},
        {"o", ("O", ".\lenguaje_de_señas\abc\o.png")},
        {"p", ("P", ".\lenguaje_de_señas\abc\p.png")},
        {"q", ("Q", ".\lenguaje_de_señas\abc\q.png")},
        {"r", ("R", ".\lenguaje_de_señas\abc\r.png")},
        {"rr", ("RR", ".\lenguaje_de_señas\abc\rr-sinlogo.png")},
        {"s", ("S", ".\lenguaje_de_señas\abc\s.png")},
        {"t", ("T", ".\lenguaje_de_señas\abc\t.png")},
        {"u", ("U", ".\lenguaje_de_señas\abc\u.png")},
        {"v", ("V", ".\lenguaje_de_señas\abc\v.png")},
        {"w", ("W", ".\lenguaje_de_señas\abc\w.png")},
        {"x", ("X", ".\lenguaje_de_señas\abc\x.png")},
        {"y", ("Y", ".\lenguaje_de_señas\abc\y.png")},
        {"z", ("Z", ".\lenguaje_de_señas\abc\z.png")}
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