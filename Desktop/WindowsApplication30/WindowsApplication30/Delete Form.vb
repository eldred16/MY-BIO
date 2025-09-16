Imports system.data.SqlClient
Public Class Delete_Form
    Dim movieID As Integer
    Private Sub btnsearch_Click(sender As Object, e As EventArgs) Handles btnsearch.Click
        Dim Search As String = txtmovies.Text
        Dim connect As New SqlConnection("server=localhost; database=MovieLib; integrated security=True")
        Dim cmd As New SqlCommand("select * from movies where title=@title", connect)
        cmd.Parameters.AddWithValue("@title", Search)

        Try
            connect.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.HasRows Then
                While reader.Read
                    MessageBox.Show("Title:" & reader("title").ToString & vbNewLine &
                                    "Director:" & reader("director").ToString & vbNewLine &
                                    "Year of release:" & reader("yearofrelease").ToString & vbNewLine &
                                    "Description:" & reader("description").ToString & vbNewLine &
                                    "Movieid:" & reader("movieid").ToString)
                    movieID = CInt(reader("movieid").ToString)
                End While
            Else
                MessageBox.Show("Movie doesn't exist")
            End If
            
            reader.Close()
            connect.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try


    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        Dim connect As New SqlConnection("server=localhost; database=MovieLib; integrated security=True")
        Dim cmd As New SqlCommand("delete from movies where movieid=@movieid", connect)
        cmd.Parameters.AddWithValue("@movieid", movieID)
        Try
            connect.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("movie deleted successfully")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub Delete_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


End Class