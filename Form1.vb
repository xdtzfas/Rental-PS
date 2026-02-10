Imports Microsoft.Data.Sqlite

Public Class Form1
    Dim connString As String = "Data Source=C:\Users\xdtzf\OneDrive\Documents\RentalPS\RentalPS\bin\Debug\net8.0-windows\RentalPS.db"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Using conn As New SqliteConnection(connString)
            Try
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM users WHERE username=@user AND password=@pass"
                Dim cmd As New SqliteCommand(query, conn)

                cmd.Parameters.AddWithValue("@user", txtUsername.Text)
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text)

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("Login Berhasil!")

                    Form2.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Username atau Password Salah!")
                End If

            Catch ex As Exception
                MessageBox.Show("Gagal Koneksi: " & ex.Message)
            End Try
        End Using
    End Sub
End Class