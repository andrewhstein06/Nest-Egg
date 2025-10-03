<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.lstOutputList = New System.Windows.Forms.ListBox()
        Me.txtTotalSavings = New System.Windows.Forms.TextBox()
        Me.txtIntrestRate = New System.Windows.Forms.TextBox()
        Me.txtYearsOfInterest = New System.Windows.Forms.TextBox()
        Me.lblSavings = New System.Windows.Forms.Label()
        Me.lblIntrestRate = New System.Windows.Forms.Label()
        Me.lblYearsOfIntrest = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lblGoal = New System.Windows.Forms.Label()
        Me.txtGoal = New System.Windows.Forms.TextBox()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(219, 177)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(100, 35)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "GO"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'lstOutputList
        '
        Me.lstOutputList.FormattingEnabled = True
        Me.lstOutputList.Location = New System.Drawing.Point(12, 39)
        Me.lstOutputList.Name = "lstOutputList"
        Me.lstOutputList.Size = New System.Drawing.Size(193, 173)
        Me.lstOutputList.TabIndex = 1
        '
        'txtTotalSavings
        '
        Me.txtTotalSavings.Location = New System.Drawing.Point(219, 44)
        Me.txtTotalSavings.Name = "txtTotalSavings"
        Me.txtTotalSavings.Size = New System.Drawing.Size(100, 20)
        Me.txtTotalSavings.TabIndex = 2
        '
        'txtIntrestRate
        '
        Me.txtIntrestRate.Location = New System.Drawing.Point(219, 80)
        Me.txtIntrestRate.Name = "txtIntrestRate"
        Me.txtIntrestRate.Size = New System.Drawing.Size(100, 20)
        Me.txtIntrestRate.TabIndex = 3
        '
        'txtYearsOfInterest
        '
        Me.txtYearsOfInterest.Location = New System.Drawing.Point(219, 115)
        Me.txtYearsOfInterest.Name = "txtYearsOfInterest"
        Me.txtYearsOfInterest.Size = New System.Drawing.Size(100, 20)
        Me.txtYearsOfInterest.TabIndex = 4
        '
        'lblSavings
        '
        Me.lblSavings.AutoSize = True
        Me.lblSavings.Location = New System.Drawing.Point(234, 31)
        Me.lblSavings.Name = "lblSavings"
        Me.lblSavings.Size = New System.Drawing.Size(72, 13)
        Me.lblSavings.TabIndex = 5
        Me.lblSavings.Text = "Total Savings"
        '
        'lblIntrestRate
        '
        Me.lblIntrestRate.AutoSize = True
        Me.lblIntrestRate.Location = New System.Drawing.Point(238, 64)
        Me.lblIntrestRate.Name = "lblIntrestRate"
        Me.lblIntrestRate.Size = New System.Drawing.Size(62, 13)
        Me.lblIntrestRate.TabIndex = 6
        Me.lblIntrestRate.Text = "Intrest Rate"
        '
        'lblYearsOfIntrest
        '
        Me.lblYearsOfIntrest.AutoSize = True
        Me.lblYearsOfIntrest.Location = New System.Drawing.Point(231, 100)
        Me.lblYearsOfIntrest.Name = "lblYearsOfIntrest"
        Me.lblYearsOfIntrest.Size = New System.Drawing.Size(78, 13)
        Me.lblYearsOfIntrest.TabIndex = 7
        Me.lblYearsOfIntrest.Text = "Years of Intrest"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(331, 24)
        Me.MenuStrip1.TabIndex = 8
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CloseToolStripMenuItem, Me.ClearToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'lblGoal
        '
        Me.lblGoal.AutoSize = True
        Me.lblGoal.Location = New System.Drawing.Point(254, 136)
        Me.lblGoal.Name = "lblGoal"
        Me.lblGoal.Size = New System.Drawing.Size(29, 13)
        Me.lblGoal.TabIndex = 10
        Me.lblGoal.Text = "Goal"
        '
        'txtGoal
        '
        Me.txtGoal.Location = New System.Drawing.Point(219, 151)
        Me.txtGoal.Name = "txtGoal"
        Me.txtGoal.Size = New System.Drawing.Size(100, 20)
        Me.txtGoal.TabIndex = 9
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(331, 221)
        Me.Controls.Add(Me.lblGoal)
        Me.Controls.Add(Me.txtGoal)
        Me.Controls.Add(Me.lblYearsOfIntrest)
        Me.Controls.Add(Me.lblIntrestRate)
        Me.Controls.Add(Me.lblSavings)
        Me.Controls.Add(Me.txtYearsOfInterest)
        Me.Controls.Add(Me.txtIntrestRate)
        Me.Controls.Add(Me.txtTotalSavings)
        Me.Controls.Add(Me.lstOutputList)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Nest Egg"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents lstOutputList As ListBox
    Friend WithEvents txtTotalSavings As TextBox
    Friend WithEvents txtIntrestRate As TextBox
    Friend WithEvents txtYearsOfInterest As TextBox
    Friend WithEvents lblSavings As Label
    Friend WithEvents lblIntrestRate As Label
    Friend WithEvents lblYearsOfIntrest As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblGoal As Label
    Friend WithEvents txtGoal As TextBox
End Class
