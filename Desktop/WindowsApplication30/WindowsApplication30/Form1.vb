Imports System.Data.SqlClient

Public Class Form1
    Dim connect As New SqlConnection("server=localhost; database=movielib; Integrated Security=True")
    
    Private Sub ENTER_Click(sender As Object, e As EventArgs) Handles ENTER.Click

        Dim search As String = Txtsearch.Text
        Dim cmd As New SqlCommand("SELECT * FROM Movies where title = @input", connect)
        cmd.Parameters.AddWithValue("@input", search)

        Try
            connect.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.HasRows Then
                While reader.Read
                    MessageBox.Show("THE MOVIE TITLE IS : " & reader("title") & vbNewLine &
                                    "THE DIRECTOR IS : " & reader("Director") & vbNewLine &
                                    "THE YEAR OF RELEASE IS : " & reader("yearofrelease") & vbNewLine &
                                    "AND THE MOVIE DESCRIPTION : " & reader("description").ToString)
                End While
            Else
                MessageBox.Show("Movie doesn't exist")
            End If
            connect.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Txtsearch_TextChanged(sender As Object, e As EventArgs) Handles Txtsearch.TextChanged

    End Sub

    Private Sub btndeleteform_Click(sender As Object, e As EventArgs) Handles btndeleteform.Click
        Dim deleteform As New Delete_Form
        deleteform.ShowDialog()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim form2 As New Form2
        form2.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        Dim Addmovies As New Addmovies
        Addmovies.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim viewform As New viewform
        viewform.ShowDialog()
    End Sub
End Class
