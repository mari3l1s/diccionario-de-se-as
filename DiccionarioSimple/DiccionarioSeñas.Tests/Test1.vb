
Imports System.Windows.Forms
Imports DiccionarioSimple
Imports Microsoft.VisualStudio.TestTools.UnitTesting

Namespace DiccionarioSeñas.Tests

    <TestClass>
    Public Class Form1IntegrationTests

        <TestMethod>
        Public Sub BuscarPalabra_DeberiaMostrarLabelYPictureBox()


            Dim frm As New Form1()
            frm.Show()
            Application.DoEvents()


            Dim txtBuscar = CType(frm.MainMenuStrip.Items(1), ToolStripTextBox)
            txtBuscar.Text = "casa"

            frm.ToolStripButton_Click(Nothing, EventArgs.Empty)

            Dim lblResultado As Label = CType(frm.Controls("Label"), Label)
            Dim picResultado As PictureBox = CType(frm.Controls("picturebox"), PictureBox)


            Assert.IsNotNull(lblResultado, "El Label dinámico no fue creado.")


            Assert.AreEqual("Casa", lblResultado.Text)


            Assert.IsNotNull(picResultado, "El PictureBox dinámico no fue creado.")

            Assert.IsNotNull(picResultado.Image, "La imagen no fue cargada en PictureBox.")

            frm.Close()
        End Sub

    End Class

End Namespace
