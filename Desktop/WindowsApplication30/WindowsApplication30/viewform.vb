Imports System.Data.SqlClient
Public Class viewform
     
    
    Private Sub viewform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using conn As New SqlConnection("server=localhost; database=MovieLib; Integrated Security=True")

                Dim table As New DataTable
                Dim view As New SqlDataAdapter("SELECT m.movieid,m.title, m.director,m.yearofrelease,m.description,g.genrename FROM Movies m INNER JOIN genres g ON m.genreid=g.genreid", conn)
                conn.Open()
                view.Fill(table)
                DataGridView1.DataSource = table
            End Using

        Catch ex As Exception
            MessageBox.Show("Error:" & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class