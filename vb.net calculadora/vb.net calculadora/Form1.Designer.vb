<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        TableLayoutPanel1 = New TableLayoutPanel()
        Pantalla = New RichTextBox()
        clr = New Button()
        Panel1 = New Panel()
        TableLayoutPanel2 = New TableLayoutPanel()
        restar = New Button()
        resultado = New Button()
        coma = New Button()
        cero = New Button()
        sumar = New Button()
        boton3 = New Button()
        boton2 = New Button()
        boton1 = New Button()
        multi = New Button()
        boton6 = New Button()
        boton5 = New Button()
        boton4 = New Button()
        dividir = New Button()
        boton9 = New Button()
        boton8 = New Button()
        boton7 = New Button()
        TableLayoutPanel1.SuspendLayout()
        Panel1.SuspendLayout()
        TableLayoutPanel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 80F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20F))
        TableLayoutPanel1.Controls.Add(Pantalla, 0, 0)
        TableLayoutPanel1.Controls.Add(clr, 1, 0)
        TableLayoutPanel1.Dock = DockStyle.Top
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 1
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanel1.Size = New Size(548, 81)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Pantalla
        ' 
        Pantalla.Dock = DockStyle.Top
        Pantalla.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Pantalla.Location = New Point(3, 3)
        Pantalla.Name = "Pantalla"
        Pantalla.RightToLeft = RightToLeft.Yes
        Pantalla.Size = New Size(432, 75)
        Pantalla.TabIndex = 0
        Pantalla.Text = "0"
        ' 
        ' clr
        ' 
        clr.Dock = DockStyle.Fill
        clr.Font = New Font("Segoe UI", 18F)
        clr.Location = New Point(441, 3)
        clr.Name = "clr"
        clr.Size = New Size(104, 75)
        clr.TabIndex = 1
        clr.Text = "clr"
        clr.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(TableLayoutPanel2)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 81)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(548, 339)
        Panel1.TabIndex = 1
        ' 
        ' TableLayoutPanel2
        ' 
        TableLayoutPanel2.BackgroundImage = My.Resources.Resources._360_F_730341345_du2Q1XAowsbQOrPgvt8w31k96e8s9nhz
        TableLayoutPanel2.ColumnCount = 4
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.Controls.Add(restar, 3, 3)
        TableLayoutPanel2.Controls.Add(resultado, 2, 3)
        TableLayoutPanel2.Controls.Add(coma, 1, 3)
        TableLayoutPanel2.Controls.Add(cero, 0, 3)
        TableLayoutPanel2.Controls.Add(sumar, 3, 2)
        TableLayoutPanel2.Controls.Add(boton3, 2, 2)
        TableLayoutPanel2.Controls.Add(boton2, 1, 2)
        TableLayoutPanel2.Controls.Add(boton1, 0, 2)
        TableLayoutPanel2.Controls.Add(multi, 3, 1)
        TableLayoutPanel2.Controls.Add(boton6, 2, 1)
        TableLayoutPanel2.Controls.Add(boton5, 1, 1)
        TableLayoutPanel2.Controls.Add(boton4, 0, 1)
        TableLayoutPanel2.Controls.Add(dividir, 3, 0)
        TableLayoutPanel2.Controls.Add(boton9, 2, 0)
        TableLayoutPanel2.Controls.Add(boton8, 1, 0)
        TableLayoutPanel2.Controls.Add(boton7, 0, 0)
        TableLayoutPanel2.Dock = DockStyle.Fill
        TableLayoutPanel2.ForeColor = SystemColors.HotTrack
        TableLayoutPanel2.Location = New Point(0, 0)
        TableLayoutPanel2.Name = "TableLayoutPanel2"
        TableLayoutPanel2.RowCount = 4
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Percent, 25F))
        TableLayoutPanel2.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel2.Size = New Size(548, 339)
        TableLayoutPanel2.TabIndex = 0
        ' 
        ' restar
        ' 
        restar.Dock = DockStyle.Fill
        restar.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        restar.Location = New Point(414, 255)
        restar.Name = "restar"
        restar.Size = New Size(131, 81)
        restar.TabIndex = 15
        restar.Text = "-"
        restar.UseVisualStyleBackColor = True
        ' 
        ' resultado
        ' 
        resultado.Dock = DockStyle.Fill
        resultado.Font = New Font("Segoe UI", 18F)
        resultado.Location = New Point(277, 255)
        resultado.Name = "resultado"
        resultado.Size = New Size(131, 81)
        resultado.TabIndex = 14
        resultado.Text = "="
        resultado.UseVisualStyleBackColor = True
        ' 
        ' coma
        ' 
        coma.Dock = DockStyle.Fill
        coma.Font = New Font("Segoe UI", 18F)
        coma.Location = New Point(140, 255)
        coma.Name = "coma"
        coma.Size = New Size(131, 81)
        coma.TabIndex = 13
        coma.Text = "."
        coma.UseVisualStyleBackColor = True
        ' 
        ' cero
        ' 
        cero.Dock = DockStyle.Fill
        cero.Font = New Font("Segoe UI", 18F)
        cero.Location = New Point(3, 255)
        cero.Name = "cero"
        cero.Size = New Size(131, 81)
        cero.TabIndex = 12
        cero.Text = "0"
        cero.UseVisualStyleBackColor = True
        ' 
        ' sumar
        ' 
        sumar.Dock = DockStyle.Fill
        sumar.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        sumar.Location = New Point(414, 171)
        sumar.Name = "sumar"
        sumar.Size = New Size(131, 78)
        sumar.TabIndex = 11
        sumar.Text = "+"
        sumar.UseVisualStyleBackColor = True
        ' 
        ' boton3
        ' 
        boton3.Dock = DockStyle.Fill
        boton3.Font = New Font("Segoe UI", 18F)
        boton3.Location = New Point(277, 171)
        boton3.Name = "boton3"
        boton3.Size = New Size(131, 78)
        boton3.TabIndex = 10
        boton3.Text = "3"
        boton3.UseVisualStyleBackColor = True
        ' 
        ' boton2
        ' 
        boton2.Dock = DockStyle.Fill
        boton2.Font = New Font("Segoe UI", 18F)
        boton2.Location = New Point(140, 171)
        boton2.Name = "boton2"
        boton2.Size = New Size(131, 78)
        boton2.TabIndex = 9
        boton2.Text = "2"
        boton2.UseVisualStyleBackColor = True
        ' 
        ' boton1
        ' 
        boton1.Dock = DockStyle.Fill
        boton1.Font = New Font("Segoe UI", 18F)
        boton1.Location = New Point(3, 171)
        boton1.Name = "boton1"
        boton1.Size = New Size(131, 78)
        boton1.TabIndex = 8
        boton1.Text = "1"
        boton1.UseVisualStyleBackColor = True
        ' 
        ' multi
        ' 
        multi.Dock = DockStyle.Fill
        multi.Font = New Font("Segoe UI", 18F)
        multi.Location = New Point(414, 87)
        multi.Name = "multi"
        multi.Size = New Size(131, 78)
        multi.TabIndex = 7
        multi.Text = "*"
        multi.UseVisualStyleBackColor = True
        ' 
        ' boton6
        ' 
        boton6.Dock = DockStyle.Fill
        boton6.Font = New Font("Segoe UI", 18F)
        boton6.Location = New Point(277, 87)
        boton6.Name = "boton6"
        boton6.Size = New Size(131, 78)
        boton6.TabIndex = 6
        boton6.Text = "6"
        boton6.UseVisualStyleBackColor = True
        ' 
        ' boton5
        ' 
        boton5.Dock = DockStyle.Fill
        boton5.Font = New Font("Segoe UI", 18F)
        boton5.Location = New Point(140, 87)
        boton5.Name = "boton5"
        boton5.Size = New Size(131, 78)
        boton5.TabIndex = 5
        boton5.Text = "5"
        boton5.UseVisualStyleBackColor = True
        ' 
        ' boton4
        ' 
        boton4.Dock = DockStyle.Fill
        boton4.Font = New Font("Segoe UI", 18F)
        boton4.Location = New Point(3, 87)
        boton4.Name = "boton4"
        boton4.Size = New Size(131, 78)
        boton4.TabIndex = 4
        boton4.Text = "4"
        boton4.UseVisualStyleBackColor = True
        ' 
        ' dividir
        ' 
        dividir.Dock = DockStyle.Fill
        dividir.Font = New Font("Segoe UI", 18F)
        dividir.Location = New Point(414, 3)
        dividir.Name = "dividir"
        dividir.Size = New Size(131, 78)
        dividir.TabIndex = 3
        dividir.Text = "/"
        dividir.UseVisualStyleBackColor = True
        ' 
        ' boton9
        ' 
        boton9.Dock = DockStyle.Fill
        boton9.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        boton9.Location = New Point(277, 3)
        boton9.Name = "boton9"
        boton9.Size = New Size(131, 78)
        boton9.TabIndex = 2
        boton9.Text = "9"
        boton9.UseVisualStyleBackColor = True
        ' 
        ' boton8
        ' 
        boton8.Dock = DockStyle.Fill
        boton8.Font = New Font("Segoe UI", 18F)
        boton8.Location = New Point(140, 3)
        boton8.Name = "boton8"
        boton8.Size = New Size(131, 78)
        boton8.TabIndex = 1
        boton8.Text = "8"
        boton8.UseVisualStyleBackColor = True
        ' 
        ' boton7
        ' 
        boton7.Dock = DockStyle.Fill
        boton7.Font = New Font("Segoe UI", 18F)
        boton7.Location = New Point(3, 3)
        boton7.Name = "boton7"
        boton7.Size = New Size(131, 78)
        boton7.TabIndex = 0
        boton7.Text = "7"
        boton7.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(548, 420)
        Controls.Add(Panel1)
        Controls.Add(TableLayoutPanel1)
        ForeColor = SystemColors.ControlText
        Name = "Form1"
        Text = "Form1"
        TableLayoutPanel1.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        TableLayoutPanel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Pantalla As RichTextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents boton7 As Button
    Friend WithEvents restar As Button
    Friend WithEvents resultado As Button
    Friend WithEvents coma As Button
    Friend WithEvents cero As Button
    Friend WithEvents sumar As Button
    Friend WithEvents boton3 As Button
    Friend WithEvents boton2 As Button
    Friend WithEvents boton1 As Button
    Friend WithEvents multi As Button
    Friend WithEvents boton6 As Button
    Friend WithEvents boton5 As Button
    Friend WithEvents boton4 As Button
    Friend WithEvents dividir As Button
    Friend WithEvents boton9 As Button
    Friend WithEvents boton8 As Button
    Friend WithEvents clr As Button

End Class
