Imports Windows.Win32.UI.Input

Public Class Form1
    'diccionario
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"casa", ("Casa", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\casa.png")},
       {"familia", ("Familia", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\familia2.png")}, 'familia
        {"abuelo", ("abuelo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\abuelo.png")},
        {"amigo", ("amigo/amiga", "CC:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\amigo.png")},
        {"bebé", ("bebé", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\bebe.png")},
        {"hermano", ("hermano/hermana", "CC:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\hermano.png")},
        {"mamá", ("mamá", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\mama.png")},
        {"niña", ("niña", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\nina.png")},
        {"niño", ("niño", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\nino.png")},
        {"papá", ("papá", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\papa.png")},
        {"persona", ("persona", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\persona.png")},
        {"primo", ("primo/prima", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\primo.png")},
        {"tio", ("tio/tia", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\tio.png")},
        {"ciego", ("ciego/ciega", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\ciego.png")},
        {"sordo", ("sordo/sorda", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\familia\sordo.png")},
        {"a", ("a", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\a.png")}, 'abc
        {"b", ("b", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\b.png")},
        {"c", ("c", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\c.png")},
        {"ch", ("ch", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\ch.png")},
        {"d", ("d", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\d.png")},
        {"e", ("e", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\e.png")},
        {"f", ("f", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\f.png")},
        {"g", ("g", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\g.png")},
        {"h", ("h", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\h.png")},
        {"i", ("i", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\i.png")},
        {"j", ("j", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\j.png")},
        {"k", ("k", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\k.png")},
        {"l", ("l", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\L.png")},
        {"ll", ("ll", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\ll.png")},
        {"m", ("m", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\m.png")},
        {"n", ("n", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\n.png")},
        {"ñ", ("ñ", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\n-fuerte.png")},
        {"o", ("o", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\o.png")},
        {"p", ("p", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\p.png")},
        {"q", ("q", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\q.png")},
        {"r", ("r", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\r.png")},
        {"rr", ("rr", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\rr-sinlogo.png")},
        {"s", ("s", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\s.png")},
        {"t", ("t", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\t.png")},
        {"u", ("u", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\u.png")},
        {"v", ("v", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\v.png")},
        {"w", ("w", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\w.png")},
        {"x", ("x", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\x.png")},
        {"y", ("y", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\y.png")},
        {"z", ("z", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\abc\z.png")},
        {"¿cómo?", ("¿cómo?", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\preguntas\como.png")}, 'preguntas
        {"¿cómo se dice?", ("¿cómo se dice?", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\preguntas\como-se-dice2.png")},
        {"¿cómo se signa?", ("¿cómo se signa?", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\preguntas\como-se-signa2.png")},
        {"¿cuál?", ("¿cuál?", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\preguntas\cual.png")},
        {"¿cuando? ", ("¿cuándo? (pasado)", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\preguntas\cuando-pasado.png")},
        {"animal", ("animal", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\animal2.png")}, 'animales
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
        {"tiburon", ("tiburon", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\animales\tiburon2.png")},
        {"abrazar", ("Abrazar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\abrazar2.png")}, 'verbos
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
        {"planta", ("planta", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\crecer-planta2.png")},
        {"descansar", ("descansar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\descansar2.png")},
        {"dormir", ("dormir", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\dormir2.png")},
        {"ducharse", ("ducharse", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\ducharse2.png")},
        {"entender", ("entender", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\entender2.png")},
        {"escribir", ("escribir", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\escribir2.png")},
        {"explicar", ("explicar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\explicar2.png")},
        {"gritar", ("gritar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\gritar2.png")},
        {"verbo", ("verbo", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\gustar2.png")},
        {"gustar", ("gustar", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\verbo2.png")},
        {"saludo", ("saludp", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\saludo.png")},
        {"adiós", ("adiós", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\adios.png")},
        {"hola", ("hola", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\hola.png")},
        {"por favor", ("por favor", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\por-favor2.png")},
        {"gracias", ("gracias", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\gracias2.png")},
        {"de nada", ("de nada", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\de-nada.png")},
        {"sí", ("sí", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\si.png")},
        {"no", ("no", "C:\Users\Usuario\source\repos\Diccionario de señas\lenguaje de señas\verbos\no.png")},
        {"adjetivo", ("adjetivo", "C:\Users\user\Desktop\lenguaje de señas\adjetivo\adjetivos.png")},
        {"aburrido", ("aburrido/aburrida", "C:\Users\user\Desktop\lenguaje de señas\adjetivo\aburrido2.png")},
        {"agradable", ("agradable", "C:\Users\user\Desktop\lenguaje de señas\adjetivo\agradable2.png")},
        {"alegre", ("alegre", "C:\Users\user\Desktop\lenguaje de señas\adjetivo\alegre2.png")}
    }


    Private Sub ToolStripButton_Click(sender As Object, e As EventArgs) Handles ToolStripButton.Click
        Dim pictureBox2 As PictureBox

        pictureBox2 = CType(Controls("picturebox"), PictureBox)
        If pictureBox2 Is Nothing Then
            pictureBox2 = New PictureBox
            pictureBox2.Name = "picturebox"
            pictureBox2.Size = New Size(500, 500)
            pictureBox2.Location = New Point(440, 64)
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom
            Controls.Add(pictureBox2)
        End If


        Dim label As Label
        label = CType(Controls("Label"), Label)
        If label Is Nothing Then
            label = New Label
            label.Name = "Label"
            label.Location = New Point(655, 600)
            label.AutoSize = True
            label.BringToFront()
            Controls.Add(label)
        End If



        Dim newFontFamily = "Sorts Mill Goudy"
        Dim newFontSize = 20.0F
        Dim newFontStyle = FontStyle.Bold
        label.Font = New Font(newFontFamily, newFontSize, newFontStyle)

        Dim palabra = CType(MainMenuStrip.Items(1), ToolStripTextBox).Text.ToLower

        If diccionario.ContainsKey(palabra) Then
            Dim info = diccionario(palabra)
            label.Text = info.Item1
            pictureBox2.ImageLocation = info.Item2
            pictureBox2.Load()
        Else
            label.Text = "Palabra no encontrada."
            pictureBox2.Image = Nothing
        End If


        Label1.Hide()
        Label2.Hide()
        Label3.Hide()
        Label4.Hide()
        Label5.Hide()

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub FamiliaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FamiliaToolStripMenuItem.Click
        Dim FormularioF As New Form2
        FormularioF.Show()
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

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
