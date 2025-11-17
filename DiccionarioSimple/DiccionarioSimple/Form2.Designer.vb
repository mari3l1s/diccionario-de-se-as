<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        MenuStrip1 = New MenuStrip()
        CccToolStripMenuItem = New ToolStripMenuItem()
        VerbosToolStripMenuItem = New ToolStripMenuItem()
        FamiliaToolStripMenuItem = New ToolStripMenuItem()
        AnimalesToolStripMenuItem = New ToolStripMenuItem()
        AbcToolStripMenuItem = New ToolStripMenuItem()
        BuscarToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.FromArgb(CByte(35), CByte(60), CByte(230))
        MenuStrip1.Font = New Font("Sorts Mill Goudy", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MenuStrip1.Items.AddRange(New ToolStripItem() {CccToolStripMenuItem, VerbosToolStripMenuItem, FamiliaToolStripMenuItem, AnimalesToolStripMenuItem, AbcToolStripMenuItem, BuscarToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.RightToLeft = RightToLeft.Yes
        MenuStrip1.Size = New Size(1370, 35)
        MenuStrip1.TabIndex = 12
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' CccToolStripMenuItem
        ' 
        CccToolStripMenuItem.Alignment = ToolStripItemAlignment.Right
        CccToolStripMenuItem.Font = New Font("Sorts Mill Goudy", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CccToolStripMenuItem.Image = CType(resources.GetObject("CccToolStripMenuItem.Image"), Image)
        CccToolStripMenuItem.Name = "CccToolStripMenuItem"
        CccToolStripMenuItem.Size = New Size(28, 31)
        CccToolStripMenuItem.Text = " "
        CccToolStripMenuItem.TextImageRelation = TextImageRelation.Overlay
        ' 
        ' VerbosToolStripMenuItem
        ' 
        VerbosToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        VerbosToolStripMenuItem.Name = "VerbosToolStripMenuItem"
        VerbosToolStripMenuItem.Size = New Size(67, 31)
        VerbosToolStripMenuItem.Text = "verbos"
        ' 
        ' FamiliaToolStripMenuItem
        ' 
        FamiliaToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        FamiliaToolStripMenuItem.Name = "FamiliaToolStripMenuItem"
        FamiliaToolStripMenuItem.Size = New Size(81, 31)
        FamiliaToolStripMenuItem.Text = "personas"
        ' 
        ' AnimalesToolStripMenuItem
        ' 
        AnimalesToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        AnimalesToolStripMenuItem.Name = "AnimalesToolStripMenuItem"
        AnimalesToolStripMenuItem.Size = New Size(80, 31)
        AnimalesToolStripMenuItem.Text = "animales"
        ' 
        ' AbcToolStripMenuItem
        ' 
        AbcToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        AbcToolStripMenuItem.Name = "AbcToolStripMenuItem"
        AbcToolStripMenuItem.Size = New Size(45, 31)
        AbcToolStripMenuItem.Text = "abc"
        ' 
        ' BuscarToolStripMenuItem
        ' 
        BuscarToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        BuscarToolStripMenuItem.Name = "BuscarToolStripMenuItem"
        BuscarToolStripMenuItem.Size = New Size(67, 31)
        BuscarToolStripMenuItem.Text = "Buscar"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(66), CByte(140), CByte(226))
        ClientSize = New Size(1370, 691)
        Controls.Add(MenuStrip1)
        ForeColor = SystemColors.ControlLightLight
        Name = "Form2"
        Text = "Familia"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CccToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VerbosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FamiliaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnimalesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AbcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BuscarToolStripMenuItem As ToolStripMenuItem
End Class
