'Menimpor namespace untuk koneksi ke MySQL
Imports MySql.Data.MySqlClient

Module Module1

    'Deklarasi variabel koneksi ke database
    Public CONN As MySqlConnection

    'Deklarasi variabel untuk perintah SQL (query)
    Public CMD As MySqlCommand

    'Deklarasi variabel untuk membaca data dari database
    Public RD As MySqlDataReader

    'Deklarasi variabel untuk adapter data (digunakan untuk fill dataset)
    Public DA As MySqlDataAdapter

    'Deklarasi variabel dataset (penampung data dari database)
    Public DS As DataSet

    'Deklarasi variabel string untuk menyimpan koneksi (tidak digunakan dalam fungsi, jadi bisa dihapus jika tidak diperlukan)
    Public STR As String

    Sub Koneksi()
        Try
            'Menentukan string koneksi ke database MySQL
            Dim STR As String = "server=localhost;userid=root;password=;database=dbperpustakaan"

            'Membuat objek koneksi baru dengan string koneksi di atas
            CONN = New MySqlConnection(STR)

            'Mengecek apakah koneksi dalam keadaan tertutup
            If CONN.State = ConnectionState.Closed Then
                'Jika ya, maka koneksi dibuka
                CONN.Open()
            End If
        Catch ex As Exception
            'menangani error jika terjadi kesalahan saat membuka koneksi
            MessageBox.Show(ex.Message)
        End Try
    End Sub

End Module
