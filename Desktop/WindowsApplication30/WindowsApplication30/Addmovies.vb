Imports System.Data.SqlClient
Public Class Addmovies

    Dim connect As New SqlConnection("server=localhost ;database=MovieLib; Integrated security = True")
    Private Sub btnsave_Click(sender As Object, e As EventArgs)
        Dim title, director, description, year As String
        Dim genreid As Integer
        If ComboBox1.SelectedItem = "Action" Then
            genreid = 1
        ElseIf ComboBox1.SelectedItem = "Comedy" Then
            genreid = 2
        ElseIf ComboBox1.SelectedItem = "Drama" Then
            genreid = 3
        ElseIf ComboBox1.SelectedItem = "Sci-Fi" Then
            genreid = 4
        End If
        title = txttitle.Text
        director = txtdirector.Text
        description = txtdescription.Text
        year = txtyearofrelease.Text
        Try
            connect.Open()
            Dim checkmovie As New SqlCommand("SELECT COUNT(*) FROM movies WHERE title =@title AND yearofrelease = @year", connect)
            checkmovie.Parameters.AddWithValue("@title", title)
            checkmovie.Parameters.AddWithValue("@year", year)
            Dim count As Integer = Convert.ToInt32(checkmovie.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Movie already exist")

            Else
                Dim cmd As New SqlCommand("INSERT INTO movies(title,director,description,yearofrelease,genreid) VALUES(@title,@director,@description,@yearofrelease,@genreid)", connect)
                cmd.Parameters.AddWithValue("@title", title)
                cmd.Parameters.AddWithValue("@director", director)
                cmd.Parameters.AddWithValue("@description", description)
                cmd.Parameters.AddWithValue("@yearofrelease", year)
                cmd.Parameters.AddWithValue("@genreid", genreid)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Movie saved successfully")
            End If
        Catch ex As Exception
            MessageBox.Show("error" & ex.Message)
        End Try
        connect.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Addmovies_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub btnsave_Click_1(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim title, director, description, year As String
        Dim genreid As Integer
        If ComboBox1.SelectedItem = "Action" Then
            genreid = 1
        ElseIf ComboBox1.SelectedItem = "Comedy" Then
            genreid = 2
        ElseIf ComboBox1.SelectedItem = "Drama" Then
            genreid = 3
        ElseIf ComboBox1.SelectedItem = "Sci-Fi" Then
            genreid = 4
        End If
        title = txttitle.Text
        director = txtdirector.Text
        description = txtdescription.Text
        year = txtyearofrelease.Text
        Try
            connect.Open()
            Dim checkmovie As New SqlCommand("SELECT COUNT(*) FROM movies WHERE title =@title AND yearofrelease = @year", connect)
            checkmovie.Parameters.AddWithValue("@title", title)
            checkmovie.Parameters.AddWithValue("@year", year)
            Dim count As Integer = Convert.ToInt32(checkmovie.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Movie already exist")

            Else
                Dim cmd As New SqlCommand("INSERT INTO movies(title,director,description,yearofrelease,genreid) VALUES(@title,@director,@description,@yearofrelease,@genreid)", connect)
                cmd.Parameters.AddWithValue("@title", title)
                cmd.Parameters.AddWithValue("@director", director)
                cmd.Parameters.AddWithValue("@description", description)
                cmd.Parameters.AddWithValue("@yearofrelease", year)
                cmd.Parameters.AddWithValue("@genreid", genreid)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Movie saved successfully")
            End If
        Catch ex As Exception
            MessageBox.Show("error" & ex.Message)
        End Try
        connect.Close()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub txtdirector_TextChanged(sender As Object, e As EventArgs) Handles txtdirector.TextChanged

    End Sub
End Class