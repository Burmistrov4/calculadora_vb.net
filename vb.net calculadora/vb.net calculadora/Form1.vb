Imports System.ComponentModel

Public Class Form1
    Dim Operacion As String
    Dim ValorResultado As Nullable(Of Double) = Nothing
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SePresionaOperador As Boolean
    Dim Valor2 As Nullable(Of Double) = Nothing
    Dim SePresionoOperador As Boolean
    Private Sub cero_Click(sender As Object, e As EventArgs) Handles cero.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "0"
    End Sub

    Private Sub boton1_Click(sender As Object, e As EventArgs) Handles boton1.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "1"
    End Sub

    Private Sub boton2_Click(sender As Object, e As EventArgs) Handles boton2.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "2"
    End Sub

    Private Sub boton3_Click(sender As Object, e As EventArgs) Handles boton3.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "3"
    End Sub

    Private Sub boton4_Click(sender As Object, e As EventArgs) Handles boton4.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "4"
    End Sub

    Private Sub boton5_Click(sender As Object, e As EventArgs) Handles boton5.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "5"
    End Sub

    Private Sub boton6_Click(sender As Object, e As EventArgs) Handles boton6.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "6"
    End Sub

    Private Sub boton7_Click(sender As Object, e As EventArgs) Handles boton7.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "7"
    End Sub

    Private Sub boton8_Click(sender As Object, e As EventArgs) Handles boton8.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "8"
    End Sub

    Private Sub boton9_Click(sender As Object, e As EventArgs) Handles boton9.Click
        EvaluaRestriccionesParaConcatenar()
        Pantalla.Text = Pantalla.Text & "9"
    End Sub



    Private Sub dividir_Click(sender As Object, e As EventArgs) Handles dividir.Click
        EvaluayHazOperacion()
        Operacion = "/"
        SePresionoOperador = True
    End Sub

    Private Sub multi_Click(sender As Object, e As EventArgs) Handles multi.Click
        EvaluayHazOperacion()
        Operacion = "*"
        SePresionoOperador = True
    End Sub

    Private Sub sumar_Click(sender As Object, e As EventArgs) Handles sumar.Click
        EvaluayHazOperacion()
        Operacion = "+"
        SePresionoOperador = True
    End Sub

    Private Sub restar_Click(sender As Object, e As EventArgs) Handles restar.Click
        EvaluayHazOperacion()
        Operacion = "-"
        SePresionoOperador = True
    End Sub

    Private Sub resultado_Click(sender As Object, e As EventArgs) Handles resultado.Click
        EvaluayHazOperacion()
        Operacion = ""
    End Sub

    Private Sub coma_Click(sender As Object, e As EventArgs) Handles coma.Click
        EvaluaRestriccionesParaConcatenar()
        If InStr(Pantalla.Text, ".", CompareMethod.Text) = 0 Then
            Pantalla.Text = Pantalla.Text & "."
        End If

    End Sub
    Private Sub clr_Click(sender As Object, e As EventArgs) Handles clr.Click
        Pantalla.Text = "0"
        Valor2 = Nothing
        ValorResultado = Nothing
    End Sub
    Public Sub EvaluayHazOperacion()
        Valor2 = Val(Pantalla.Text)
        If ValorResultado Is Nothing Then
            ValorResultado = CDbl(Pantalla.Text)
        Else
            If Not SePresionoOperador Then
                Valor2 = CDbl(Pantalla.Text)
                Select Case Operacion
                    Case "+"
                        ValorResultado = ValorResultado + Valor2
                    Case "-"
                        ValorResultado = ValorResultado - Valor2
                    Case "*"
                        ValorResultado = ValorResultado * Valor2
                    Case "/"
                        If Valor2 = 0 Then
                            MessageBox.Show("No se puede dividir entre 0")
                            Limpiar()
                            Exit Sub
                        Else
                            ValorResultado = ValorResultado / Valor2
                        End If
                End Select
            End If
        End If
        Pantalla.Text = ValorResultado.ToString()
    End Sub
    Public Sub Limpiar()
        Pantalla.Text = ""
        Operacion = ""
        ValorResultado = Nothing
        Valor2 = Nothing
        SePresionoOperador = False
    End Sub

    Public Sub EvaluaRestriccionesParaConcatenar()
        If SePresionoOperador = True Then
            Pantalla.Text = ""
            SePresionoOperador = False
        ElseIf Pantalla.Text = "0" Then
            Pantalla.Text = ""
        End If
    End Sub


End Class
