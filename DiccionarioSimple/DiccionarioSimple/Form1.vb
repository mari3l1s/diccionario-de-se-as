Imports Windows.Win32.UI.Input

Public Class Form1
    'diccionario
    Private diccionario As New Dictionary(Of String, (String, String)) From {
        {"casa", ("Casa", ".\lenguaje_de_señas\familia\casa.png")},
       {"familia", ("Familia", ".\lenguaje_de_señas\familia\familia2.png")}, 'familia
        {"abuelo", ("abuelo", ".\lenguaje_de_señas\familia\abuelo.png")},
        {"amigo", ("amigo/amiga", "C.\lenguaje_de_señas\familia\amigo.png")},
        {"bebé", ("bebé", ".\lenguaje_de_señas\familia\bebe.png")},
        {"hermano", ("hermano/hermana", "C.\lenguaje_de_señas\familia\hermano.png")},
        {"mamá", ("mamá", ".\lenguaje_de_señas\familia\mama.png")},
        {"niña", ("niña", ".\lenguaje_de_señas\familia\nina.png")},
        {"niño", ("niño", ".\lenguaje_de_señas\familia\nino.png")},
        {"papá", ("papá", ".\lenguaje_de_señas\familia\papa.png")},
        {"persona", ("persona", ".\lenguaje_de_señas\familia\persona.png")},
        {"primo", ("primo/prima", ".\lenguaje_de_señas\familia\primo.png")},
        {"tio", ("tio/tia", ".\lenguaje_de_señas\familia\tio.png")},
        {"ciego", ("ciego/ciega", ".\lenguaje_de_señas\familia\ciego.png")},
        {"sordo", ("sordo/sorda", ".\lenguaje_de_señas\familia\sordo.png")},
        {"a", ("a", ".\lenguaje_de_señas\abc\a.png")}, 'abc
        {"b", ("b", ".\lenguaje_de_señas\abc\b.png")},
        {"c", ("c", ".\lenguaje_de_señas\abc\c.png")},
        {"ch", ("ch", ".\lenguaje_de_señas\abc\ch.png")},
        {"d", ("d", ".\lenguaje_de_señas\abc\d.png")},
        {"e", ("e", ".\lenguaje_de_señas\abc\e.png")},
        {"f", ("f", ".\lenguaje_de_señas\abc\f.png")},
        {"g", ("g", ".\lenguaje_de_señas\abc\g.png")},
        {"h", ("h", ".\lenguaje_de_señas\abc\h.png")},
        {"i", ("i", ".\lenguaje_de_señas\abc\i.png")},
        {"j", ("j", ".\lenguaje_de_señas\abc\j.png")},
        {"k", ("k", ".\lenguaje_de_señas\abc\k.png")},
        {"l", ("l", ".\lenguaje_de_señas\abc\L.png")},
        {"ll", ("ll", ".\lenguaje_de_señas\abc\ll.png")},
        {"m", ("m", ".\lenguaje_de_señas\abc\m.png")},
        {"n", ("n", ".\lenguaje_de_señas\abc\n.png")},
        {"ñ", ("ñ", ".\lenguaje_de_señas\abc\n-fuerte.png")},
        {"o", ("o", ".\lenguaje_de_señas\abc\o.png")},
        {"p", ("p", ".\lenguaje_de_señas\abc\p.png")},
        {"q", ("q", ".\lenguaje_de_señas\abc\q.png")},
        {"r", ("r", ".\lenguaje_de_señas\abc\r.png")},
        {"rr", ("rr", ".\lenguaje_de_señas\abc\rr-sinlogo.png")},
        {"s", ("s", ".\lenguaje_de_señas\abc\s.png")},
        {"t", ("t", ".\lenguaje_de_señas\abc\t.png")},
        {"u", ("u", ".\lenguaje_de_señas\abc\u.png")},
        {"v", ("v", ".\lenguaje_de_señas\abc\v.png")},
        {"w", ("w", ".\lenguaje_de_señas\abc\w.png")},
        {"x", ("x", ".\lenguaje_de_señas\abc\x.png")},
        {"y", ("y", ".\lenguaje_de_señas\abc\y.png")},
        {"z", ("z", ".\lenguaje_de_señas\abc\z.png")},
        {"¿cómo?", ("¿cómo?", ".\lenguaje_de_señas\preguntas\como.png")}, 'preguntas
        {"¿cómo se dice?", ("¿cómo se dice?", ".\lenguaje_de_señas\preguntas\como-se-dice2.png")},
        {"¿cómo se signa?", ("¿cómo se signa?", ".\lenguaje_de_señas\preguntas\como-se-signa2.png")},
        {"¿cuál?", ("¿cuál?", ".\lenguaje_de_señas\preguntas\cual.png")},
        {"¿cuando? ", ("¿cuándo? (pasado)", ".\lenguaje_de_señas\preguntas\cuando-pasado.png")},
        {"animal", ("animal", ".\lenguaje_de_señas\animales\animal2.png")}, 'animales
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
        {"tiburon", ("tiburon", ".\lenguaje_de_señas\animales\tiburon2.png")},
        {"abrazar", ("Abrazar", ".\lenguaje_de_señas\verbos\abrazar2.png")}, 'verbos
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
        {"planta", ("planta", ".\lenguaje_de_señas\verbos\crecer-planta2.png")},
        {"descansar", ("descansar", ".\lenguaje_de_señas\verbos\descansar2.png")},
        {"dormir", ("dormir", ".\lenguaje_de_señas\verbos\dormir2.png")},
        {"ducharse", ("ducharse", ".\lenguaje_de_señas\verbos\ducharse2.png")},
        {"entender", ("entender", ".\lenguaje_de_señas\verbos\entender2.png")},
        {"escribir", ("escribir", ".\lenguaje_de_señas\verbos\escribir2.png")},
        {"explicar", ("explicar", ".\lenguaje_de_señas\verbos\explicar2.png")},
        {"gritar", ("gritar", ".\lenguaje_de_señas\verbos\gritar2.png")},
        {"verbo", ("verbo", ".\lenguaje_de_señas\verbos\gustar2.png")},
        {"gustar", ("gustar", ".\lenguaje_de_señas\verbos\verbo2.png")},
        {"saludo", ("saludp", ".\lenguaje_de_señas\verbos\saludo.png")},
        {"adiós", ("adiós", ".\lenguaje_de_señas\verbos\adios.png")},
        {"hola", ("hola", ".\lenguaje_de_señas\verbos\hola.png")},
        {"por favor", ("por favor", ".\lenguaje_de_señas\verbos\por-favor2.png")},
        {"gracias", ("gracias", ".\lenguaje_de_señas\verbos\gracias2.png")},
        {"de nada", ("de nada", ".\lenguaje_de_señas\verbos\de-nada.png")},
        {"sí", ("sí", ".\lenguaje_de_señas\verbos\si.png")},
        {"no", ("no", ".\lenguaje_de_señas\verbos\no.png")},
        {"adjetivo", ("adjetivo", ".\lenguaje_de_señas\adjetivo\adjetivos.png")},
        {"aburrido", ("aburrido/aburrida", ".\lenguaje_de_señas\adjetivo\aburrido2.png")},
        {"agradable", ("agradable", ".\lenguaje_de_señas\adjetivo\agradable2.png")},
        {"alegre", ("alegre", ".\lenguaje_de_señas\adjetivo\alegre2.png")}
    }


    Public Sub ToolStripButton_Click(sender As Object, e As EventArgs) Handles ToolStripButton.Click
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
