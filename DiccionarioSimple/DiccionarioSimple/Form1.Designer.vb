<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        MenuStrip1 = New MenuStrip()
        ToolStripButton = New ToolStripMenuItem()
        ToolStripTextBox = New ToolStripTextBox()
        CccToolStripMenuItem = New ToolStripMenuItem()
        VerbosToolStripMenuItem = New ToolStripMenuItem()
        FamiliaToolStripMenuItem = New ToolStripMenuItem()
        AnimalesToolStripMenuItem = New ToolStripMenuItem()
        AbcToolStripMenuItem = New ToolStripMenuItem()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.FromArgb(CByte(35), CByte(60), CByte(230))
        MenuStrip1.Font = New Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MenuStrip1.Items.AddRange(New ToolStripItem() {ToolStripButton, ToolStripTextBox, CccToolStripMenuItem, VerbosToolStripMenuItem, FamiliaToolStripMenuItem, AnimalesToolStripMenuItem, AbcToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Padding = New Padding(5, 2, 0, 2)
        MenuStrip1.RightToLeft = RightToLeft.Yes
        MenuStrip1.Size = New Size(913, 32)
        MenuStrip1.TabIndex = 11
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ToolStripButton
        ' 
        ToolStripButton.ForeColor = SystemColors.ControlLight
        ToolStripButton.Name = "ToolStripButton"
        ToolStripButton.Size = New Size(69, 28)
        ToolStripButton.Text = "buscar"
        ' 
        ' ToolStripTextBox
        ' 
        ToolStripTextBox.Name = "ToolStripTextBox"
        ToolStripTextBox.RightToLeft = RightToLeft.Yes
        ToolStripTextBox.Size = New Size(100, 28)
        ' 
        ' CccToolStripMenuItem
        ' 
        CccToolStripMenuItem.Alignment = ToolStripItemAlignment.Right
        CccToolStripMenuItem.Font = New Font("Microsoft Sans Serif", 14.2499981F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CccToolStripMenuItem.Image = CType(resources.GetObject("CccToolStripMenuItem.Image"), Image)
        CccToolStripMenuItem.Name = "CccToolStripMenuItem"
        CccToolStripMenuItem.Size = New Size(28, 28)
        CccToolStripMenuItem.Text = " "
        CccToolStripMenuItem.TextImageRelation = TextImageRelation.Overlay
        ' 
        ' VerbosToolStripMenuItem
        ' 
        VerbosToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        VerbosToolStripMenuItem.Name = "VerbosToolStripMenuItem"
        VerbosToolStripMenuItem.Size = New Size(68, 28)
        VerbosToolStripMenuItem.Text = "verbos"
        ' 
        ' FamiliaToolStripMenuItem
        ' 
        FamiliaToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        FamiliaToolStripMenuItem.Name = "FamiliaToolStripMenuItem"
        FamiliaToolStripMenuItem.Size = New Size(87, 28)
        FamiliaToolStripMenuItem.Text = "personas"
        ' 
        ' AnimalesToolStripMenuItem
        ' 
        AnimalesToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        AnimalesToolStripMenuItem.Name = "AnimalesToolStripMenuItem"
        AnimalesToolStripMenuItem.Size = New Size(84, 28)
        AnimalesToolStripMenuItem.Text = "animales"
        ' 
        ' AbcToolStripMenuItem
        ' 
        AbcToolStripMenuItem.ForeColor = SystemColors.ControlLightLight
        AbcToolStripMenuItem.Name = "AbcToolStripMenuItem"
        AbcToolStripMenuItem.Size = New Size(47, 28)
        AbcToolStripMenuItem.Text = "abc"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 36F)
        Label1.ForeColor = Color.FromArgb(CByte(35), CByte(60), CByte(230))
        Label1.Location = New Point(517, 218)
        Label1.Name = "Label1"
        Label1.Size = New Size(322, 65)
        Label1.TabIndex = 12
        Label1.Text = "WELCOME TO"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Microsoft Sans Serif", 45.7499962F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(35), CByte(60), CByte(230))
        Label2.Location = New Point(569, 281)
        Label2.Name = "Label2"
        Label2.Size = New Size(183, 70)
        Label2.TabIndex = 13
        Label2.Text = "SIGN"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 36F)
        Label3.ForeColor = Color.FromArgb(CByte(35), CByte(60), CByte(230))
        Label3.Location = New Point(526, 355)
        Label3.Name = "Label3"
        Label3.Size = New Size(301, 65)
        Label3.TabIndex = 14
        Label3.Text = "DICTIONARY"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.FromArgb(CByte(27), CByte(48), CByte(189))
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.ForeColor = Color.FromArgb(CByte(27), CByte(48), CByte(189))
        Label4.Location = New Point(442, 309)
        Label4.Name = "Label4"
        Label4.Size = New Size(132, 21)
        Label4.TabIndex = 15
        Label4.Text = "Label4                 a"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.FromArgb(CByte(27), CByte(48), CByte(189))
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.ForeColor = Color.FromArgb(CByte(27), CByte(48), CByte(189))
        Label5.Location = New Point(759, 309)
        Label5.Name = "Label5"
        Label5.Size = New Size(132, 21)
        Label5.TabIndex = 16
        Label5.Text = "Label4                 a"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(6F, 13F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(66), CByte(140), CByte(226))
        ClientSize = New Size(913, 426)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(MenuStrip1)
        Font = New Font("Microsoft Sans Serif", 8.25F)
        ForeColor = SystemColors.ControlLightLight
        MainMenuStrip = MenuStrip1
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        Text = "Form1"
        WindowState = FormWindowState.Maximized
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripTextBox As ToolStripTextBox
    Friend WithEvents ToolStripButton As ToolStripMenuItem
    Friend WithEvents CccToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents VerbosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FamiliaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AnimalesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AbcToolStripMenuItem As ToolStripMenuItem

End Class
