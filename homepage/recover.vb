Imports System.Drawingv
Imports MySql.Data.MySqlClient

Public Class recover

    Private storedAnswer As String = ""
    Private storedPassword As String = ""


    Private Sub txtusename_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblusename.Click

    End Sub

    
    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tbanswer.TextChanged

    End Sub

    Private Sub txtusername_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtusername.TextChanged

    End Sub

    Private Sub lblresult_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblresult.Click

    End Sub

    Private Sub btbrecover_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btbrecover.Click
        If txtanswer.Text = "" Then
            lblresult.ForeColor = Color.Red
            lblresult.Text = "Please fill your answer."
            lblresult.Visible = True
            Return
        End If

        If String.Equals(txtanswer.Text, storedAnswer, StringComparison.OrdinalIgnoreCase) Then


            Dim resetForm As New ResetPassword()


            resetForm.UsernameToReset = txtusername.Text

            resetForm.Show()
            Me.Close()

        Else
            ' kapag mali
            lblresult.ForeColor = Color.Red
            lblresult.Text = "Try again. Incorrect answer."
            lblresult.Visible = True
        End If
    End Sub


    Private Sub recover_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim reg As New Form()

    End Sub

    Private Sub lblquestion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblquestion.Click

    End Sub

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class