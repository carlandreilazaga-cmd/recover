<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class recover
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(recover))
        Me.lblusename = New System.Windows.Forms.Label
        Me.txtusername = New System.Windows.Forms.TextBox
        Me.lblquestion = New System.Windows.Forms.Label
        Me.txtanswer = New System.Windows.Forms.Label
        Me.tbanswer = New System.Windows.Forms.TextBox
        Me.btbrecover = New System.Windows.Forms.Button
        Me.lblresult = New System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblusename
        '
        Me.lblusename.AutoSize = True
        Me.lblusename.Location = New System.Drawing.Point(27, 185)
        Me.lblusename.Name = "lblusename"
        Me.lblusename.Size = New System.Drawing.Size(55, 13)
        Me.lblusename.TabIndex = 0
        Me.lblusename.Text = "Username"
        '
        'txtusername
        '
        Me.txtusername.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtusername.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtusername.Location = New System.Drawing.Point(91, 185)
        Me.txtusername.Name = "txtusername"
        Me.txtusername.Size = New System.Drawing.Size(139, 13)
        Me.txtusername.TabIndex = 1
        '
        'lblquestion
        '
        Me.lblquestion.AutoSize = True
        Me.lblquestion.BackColor = System.Drawing.SystemColors.ControlDark
        Me.lblquestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblquestion.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblquestion.Location = New System.Drawing.Point(91, 248)
        Me.lblquestion.Name = "lblquestion"
        Me.lblquestion.Size = New System.Drawing.Size(2, 21)
        Me.lblquestion.TabIndex = 2
        Me.lblquestion.Visible = False
        '
        'txtanswer
        '
        Me.txtanswer.AutoSize = True
        Me.txtanswer.Location = New System.Drawing.Point(43, 272)
        Me.txtanswer.Name = "txtanswer"
        Me.txtanswer.Size = New System.Drawing.Size(42, 13)
        Me.txtanswer.TabIndex = 3
        Me.txtanswer.Text = "Answer"
        '
        'tbanswer
        '
        Me.tbanswer.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.tbanswer.Enabled = False
        Me.tbanswer.Font = New System.Drawing.Font("Times New Roman", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbanswer.Location = New System.Drawing.Point(91, 272)
        Me.tbanswer.Name = "tbanswer"
        Me.tbanswer.Size = New System.Drawing.Size(139, 13)
        Me.tbanswer.TabIndex = 4
        '
        'btbrecover
        '
        Me.btbrecover.Enabled = False
        Me.btbrecover.Location = New System.Drawing.Point(83, 313)
        Me.btbrecover.Name = "btbrecover"
        Me.btbrecover.Size = New System.Drawing.Size(137, 20)
        Me.btbrecover.TabIndex = 5
        Me.btbrecover.Text = "Recover"
        Me.btbrecover.UseVisualStyleBackColor = True
        '
        'lblresult
        '
        Me.lblresult.AutoSize = True
        Me.lblresult.Location = New System.Drawing.Point(43, 349)
        Me.lblresult.Name = "lblresult"
        Me.lblresult.Size = New System.Drawing.Size(39, 13)
        Me.lblresult.TabIndex = 6
        Me.lblresult.Text = "Label2"
        Me.lblresult.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(193, 407)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(79, 28)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Back"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Controls.Add(Me.Panel2)
        Me.GroupBox1.Controls.Add(Me.Panel1)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.lblresult)
        Me.GroupBox1.Controls.Add(Me.btbrecover)
        Me.GroupBox1.Controls.Add(Me.tbanswer)
        Me.GroupBox1.Controls.Add(Me.txtanswer)
        Me.GroupBox1.Controls.Add(Me.lblquestion)
        Me.GroupBox1.Controls.Add(Me.txtusername)
        Me.GroupBox1.Controls.Add(Me.lblusename)
        Me.GroupBox1.Location = New System.Drawing.Point(517, 224)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(310, 501)
        Me.GroupBox1.TabIndex = 8
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Security Question"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.PictureBox1.Image = Global.homepage.My.Resources.Resources.lock
        Me.PictureBox1.Location = New System.Drawing.Point(91, 28)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(120, 74)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 11
        Me.PictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Panel2.Location = New System.Drawing.Point(91, 284)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(139, 1)
        Me.Panel2.TabIndex = 10
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Panel1.Location = New System.Drawing.Point(91, 197)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(139, 1)
        Me.Panel1.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(71, 133)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(170, 15)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "before creating new password."
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(58, 114)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(203, 19)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Please answer security question "
        '
        'recover
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.homepage.My.Resources.Resources.company_pic
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1284, 626)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "recover"
        Me.Text = "recover"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblusename As System.Windows.Forms.Label
    Friend WithEvents txtusername As System.Windows.Forms.TextBox
    Friend WithEvents lblquestion As System.Windows.Forms.Label
    Friend WithEvents txtanswer As System.Windows.Forms.Label
    Friend WithEvents tbanswer As System.Windows.Forms.TextBox
    Friend WithEvents btbrecover As System.Windows.Forms.Button
    Friend WithEvents lblresult As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
