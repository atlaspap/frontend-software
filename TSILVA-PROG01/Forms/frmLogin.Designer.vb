<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Me.UltraPictureBox1 = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.UltraPictureBox2 = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.UltraPictureBox4 = New Infragistics.Win.UltraWinEditors.UltraPictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TextEditCard = New DevExpress.XtraEditors.TextEdit()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.TextEditCard.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'UltraPictureBox1
        '
        Me.UltraPictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.UltraPictureBox1.BackColorInternal = System.Drawing.Color.Transparent
        Me.UltraPictureBox1.BorderShadowColor = System.Drawing.Color.Empty
        Me.UltraPictureBox1.Image = CType(resources.GetObject("UltraPictureBox1.Image"), Object)
        Me.UltraPictureBox1.ImageTransparentColor = System.Drawing.Color.Transparent
        Me.UltraPictureBox1.Location = New System.Drawing.Point(18, 19)
        Me.UltraPictureBox1.Name = "UltraPictureBox1"
        Me.UltraPictureBox1.Size = New System.Drawing.Size(680, 343)
        Me.UltraPictureBox1.TabIndex = 0
        '
        'UltraPictureBox2
        '
        Me.UltraPictureBox2.BackColor = System.Drawing.Color.White
        Me.UltraPictureBox2.BackColorInternal = System.Drawing.Color.White
        Me.UltraPictureBox2.BorderShadowColor = System.Drawing.Color.Empty
        Me.UltraPictureBox2.Image = CType(resources.GetObject("UltraPictureBox2.Image"), Object)
        Me.UltraPictureBox2.ImageTransparentColor = System.Drawing.Color.White
        Me.UltraPictureBox2.Location = New System.Drawing.Point(300, 41)
        Me.UltraPictureBox2.Name = "UltraPictureBox2"
        Me.UltraPictureBox2.Size = New System.Drawing.Size(104, 94)
        Me.UltraPictureBox2.TabIndex = 1
        '
        'UltraPictureBox4
        '
        Me.UltraPictureBox4.BackColor = System.Drawing.Color.White
        Me.UltraPictureBox4.BackColorInternal = System.Drawing.Color.White
        Me.UltraPictureBox4.BorderShadowColor = System.Drawing.Color.Empty
        Me.UltraPictureBox4.Image = CType(resources.GetObject("UltraPictureBox4.Image"), Object)
        Me.UltraPictureBox4.Location = New System.Drawing.Point(180, 244)
        Me.UltraPictureBox4.Name = "UltraPictureBox4"
        Me.UltraPictureBox4.Size = New System.Drawing.Size(344, 60)
        Me.UltraPictureBox4.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(318, 142)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 28)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "atlas"
        '
        'TextEditCard
        '
        Me.TextEditCard.Location = New System.Drawing.Point(203, 262)
        Me.TextEditCard.Name = "TextEditCard"
        Me.TextEditCard.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.TextEditCard.Properties.Appearance.Font = New System.Drawing.Font("Arial Rounded MT Bold", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextEditCard.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.TextEditCard.Properties.Appearance.Options.UseBackColor = True
        Me.TextEditCard.Properties.Appearance.Options.UseFont = True
        Me.TextEditCard.Properties.Appearance.Options.UseForeColor = True
        Me.TextEditCard.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.TextEditCard.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextEditCard.Size = New System.Drawing.Size(299, 20)
        Me.TextEditCard.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(297, 186)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(114, 18)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Olá Motorista"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Arial Rounded MT Bold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer), CType(CType(81, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(292, 204)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(121, 14)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Passe o seu cartão:"
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.DEMO_BACKOFFICE.My.Resources.Resources.BACKGROUND
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(704, 381)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextEditCard)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.UltraPictureBox4)
        Me.Controls.Add(Me.UltraPictureBox2)
        Me.Controls.Add(Me.UltraPictureBox1)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(720, 420)
        Me.MinimumSize = New System.Drawing.Size(720, 420)
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ATLAS"
        CType(Me.TextEditCard.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents UltraPictureBox1 As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents UltraPictureBox2 As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents UltraPictureBox4 As Infragistics.Win.UltraWinEditors.UltraPictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TextEditCard As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
End Class
