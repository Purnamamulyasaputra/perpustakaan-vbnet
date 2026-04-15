' Mengimpor namespace untuk koneksi ke database MySQL
Imports MySql.Data.MySqlClient

Public Class Login

    Private Sub tbNama_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles tbNama.KeyPress
        ' Mengecek apakah tombol Enter (Chr(13)) ditekan
        If e.KeyChar = Chr(13) Then
            ' Jika iya, fokus pindah ke TextBox2
            tbKunci.Focus()
        End If
    End Sub

    Private Sub tbKunci_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles tbKunci.KeyPress
        ' Mengecek apakah tombol Enter (Chr(13)) ditekan
        If e.KeyChar = Chr(13) Then
            'jika iya, fokus pindah ke btnMasuk
            btnMasuk.Focus()
        End If
    End Sub

    Private Sub btnMasuk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMasuk.Click
        ' Membuka koneksi ke database
        Koneksi()

        ' Membuat perintah SQL dengan parameter untuk mencegah SQL Injection
        CMD = New MySqlCommand("SELECT * FROM tb_petugas WHERE status = @status AND password = @password", CONN)
        CMD.Parameters.AddWithValue("@status", tbNama.Text)
        CMD.Parameters.AddWithValue("@password", tbKunci.Text)

        ' Menjalankan perintah dan membaca hasilnya
        RD = CMD.ExecuteReader()
        RD.Read()

        ' Cek apakah data ditemukan
        If RD.HasRows Then
            ' Jika login berhasil
            Me.Visible = False        ' Sembunyikan form login
            HalamanUtama.Show()              ' Tampilkan form utama
        Else
            ' Jika login gagal
            MessageBox.Show("Periksa Kembali nama pengguna dan kata kunci", "PERINGATAN", _
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            tbNama.Focus()          ' Kembalikan fokus ke TextBox1
            tbNama.Text = ""        ' Kosongkan input username
            tbKunci.Text = ""        ' Kosongkan input password
        End If
    End Sub

    Private Sub btnBatal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBatal.Click
        End
    End Sub
End Class