Imports Microsoft.Data.Sqlite

Public Class Form2
    Private ReadOnly connString As String = "Data Source=C:\Users\xdtzf\OneDrive\Documents\RentalPS\RentalPS\RentalPS.db"

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUnitPS()
    End Sub

    Private Sub ExecuteNonQuery(query As String, params As SqliteParameter())
        Dim conn As New SqliteConnection(connString)
        Try
            conn.Open()
            Using cmd As New SqliteCommand(query, conn)
                If params IsNot Nothing Then
                    For Each p In params
                        cmd.Parameters.Add(p)
                    Next
                End If
                cmd.ExecuteNonQuery()
            End Using        Catch ex As Exception
            MessageBox.Show("DB Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        If String.IsNullOrEmpty(txtNoUnit.Text) Then
            MessageBox.Show("Pilih unit terlebih dahulu!")
            Return
        End If

        Try
            Dim jamMulai As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            ExecuteNonQuery("UPDATE ps_unit SET status = 'Dipakai', waktu_mulai = @waktu WHERE nomor_unit = @no",
                          {New SqliteParameter("@waktu", jamMulai),
                           New SqliteParameter("@no", txtNoUnit.Text)})

            lblWaktuMulai.Text = jamMulai
            TimerDurasi.Start()
            LoadUnitPS()
            Application.DoEvents()
        Catch ex As Exception
            MessageBox.Show("Gagal Start: " & ex.Message)
        End Try
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        If lblWaktuMulai.Text = "-" Or String.IsNullOrEmpty(lblWaktuMulai.Text) Then
            MessageBox.Show("Pilih unit Merah yang ingin dihentikan!")
            Return
        End If

        Try
            Dim waktuMulai As DateTime = DateTime.Parse(lblWaktuMulai.Text)
            Dim selisih As TimeSpan = DateTime.Now - waktuMulai

            Dim biayaFinal As Double = HitungBiayaPerDetik(selisih.TotalSeconds, cmbTipePS.Text)
            Dim durasiTeks As String = String.Format("{0}j {1}m {2}d", selisih.Hours, selisih.Minutes, selisih.Seconds)

            SimpanKeRiwayat(waktuMulai, DateTime.Now, durasiTeks, biayaFinal)

            ExecuteNonQuery("UPDATE ps_unit SET status = 'Tersedia', waktu_mulai = NULL WHERE nomor_unit = @no",
                          {New SqliteParameter("@no", txtNoUnit.Text)})

            lblWaktuMulai.Text = "-"
            Label3.Text = "00:00:00"
            TimerDurasi.Stop()
            LoadUnitPS()
            Application.DoEvents()

            MessageBox.Show($"Sewa Selesai!{vbCrLf}Durasi: {durasiTeks}{vbCrLf}Total: Rp {biayaFinal:N0}")
        Catch ex As Exception
            MessageBox.Show("Gagal Stop: " & ex.Message)
        End Try
    End Sub

    ' --- LOGIKA PER DETIK ---
    Private Function HitungBiayaPerDetik(totalDetik As Double, tipe As String) As Double
        Dim tarifPerJam As Double = If(tipe = "PS5", 10000, If(tipe = "PS4", 7000, 5000))
        Dim biaya As Double = (tarifPerJam / 3600) * totalDetik
        Return Math.Ceiling(biaya)
    End Function

    Public Sub LoadUnitPS()
        FlowLayoutPanel1.Controls.Clear()
        Using conn As New SqliteConnection(connString)
            conn.Open()
            Dim cmd As New SqliteCommand("SELECT tipe_ps, nomor_unit, status, IFNULL(waktu_mulai, '-') as jam FROM ps_unit", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim pnl As New Panel With {.Width = 120, .Height = 80, .BorderStyle = BorderStyle.FixedSingle, .Margin = New Padding(5), .Cursor = Cursors.Hand}
                    Dim stat As String = reader("status").ToString()
                    Dim jam As String = reader("jam").ToString()
                    Dim tipe As String = reader("tipe_ps").ToString()
                    Dim nomor As String = reader("nomor_unit").ToString()

                    pnl.BackColor = If(stat = "Dipakai", Color.Crimson, Color.LimeGreen)
                    pnl.Tag = $"{tipe}|{nomor}|{stat}|{jam}"

                    Dim lbl As New Label With {.Text = "UNIT " & nomor & vbCrLf & tipe, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter, .Enabled = False}
                    pnl.Controls.Add(lbl)

                    AddHandler pnl.Click, Sub(sender, e)
                                              Dim d = DirectCast(sender, Panel).Tag.ToString().Split("|"c)
                                              cmbTipePS.Text = d(0)
                                              txtNoUnit.Text = d(1)
                                              lblWaktuMulai.Text = d(3)
                                              If d(2) = "Dipakai" And d(3) <> "-" Then TimerDurasi.Start() Else TimerDurasi.Stop()
                                          End Sub
                    FlowLayoutPanel1.Controls.Add(pnl)
                End While
            End Using
        End Using
    End Sub

    Private Sub SimpanKeRiwayat(start As DateTime, selesai As DateTime, durasi As String, biaya As Double)
        ExecuteNonQuery("INSERT INTO sewa (tipe_ps, nomor_unit, start_time, end_time, durasi, biaya, tanggal) VALUES (@tipe, @no, @start, @end, @durasi, @biaya, @tgl)",
                      {New SqliteParameter("@tipe", cmbTipePS.Text), New SqliteParameter("@no", txtNoUnit.Text),
                       New SqliteParameter("@start", start.ToString("HH:mm:ss")), New SqliteParameter("@end", selesai.ToString("HH:mm:ss")),
                       New SqliteParameter("@durasi", durasi), New SqliteParameter("@biaya", biaya),
                       New SqliteParameter("@tgl", DateTime.Now.ToString("yyyy-MM-dd"))})
    End Sub

    Private Sub TimerDurasi_Tick(sender As Object, e As EventArgs) Handles TimerDurasi.Tick
        If lblWaktuMulai.Text <> "-" Then
            Dim selisih = DateTime.Now - DateTime.Parse(lblWaktuMulai.Text)
            Label3.Text = selisih.ToString("hh\:mm\:ss")
        End If
    End Sub
End Class