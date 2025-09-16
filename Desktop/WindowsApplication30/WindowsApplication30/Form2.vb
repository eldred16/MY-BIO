Imports System.Data.SqlClient
Public Class Form2
    Dim displaytitle, displaydirector, displayyearofrelease, displaydescription As String
    Dim movieID As Integer
    Dim connect As New SqlConnection("server=localhost; database=movielib; Integrated Security=True")

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim search As String = TxtSearch.Text
        Dim connect As New SqlConnection("server=localhost; database=MovieLib; integrated security=True")
        Dim cmd As New SqlCommand("select * from movies where title=@title", connect)
        cmd.Parameters.AddWithValue("@title", search)

        Try
            connect.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.HasRows Then
                While reader.Read
                    displaytitle = (reader("title").ToString)
                    displaydirector = (reader("director").ToString)
                    displayyearofrelease = (reader("yearofrelease").ToString)
                    displaydescription = (reader("description").ToString)
                    movieID = CInt(reader("movieid").ToString)

                End While
            Else
                MessageBox.Show("Movie doen't exist")
            End If
            
            reader.Close()
            connect.Close()

            Title.Text = displaytitle
            director.Text = displaydirector
            yearofrelease.Text = displayyearofrelease
            description.Text = displaydescription
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        displaytitle = Title.Text
        displaydirector = director.Text
        displayyearofrelease = yearofrelease.Text
        displaydescription = description.Text
        Dim connect As New SqlConnection("server=localhost; database=MovieLib; integrated security=True")
        Dim cmd As New SqlCommand("update movies set title=@title,director=@director,yearofrelease=@yearofrelease,description=@description where movieid=@movieid ", connect)
        cmd.Parameters.AddWithValue("@title", displaytitle)
        cmd.Parameters.AddWithValue("@director", displaydirector)
        cmd.Parameters.AddWithValue("@yearofrelease", displayyearofrelease)
        cmd.Parameters.AddWithValue("@description", displaydescription)
        cmd.Parameters.AddWithValue("@movieid", movieID)
        Try
            connect.Open()
            cmd.ExecuteNonQuery()
            MessageBox.Show("Movie updated successfully")
            connect.Close()
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
       
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class