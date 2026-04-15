Imports MySql.Data.MySqlClient

Public Class Daftar_Petugas

    Sub TampilDataGrid()
        ' Membuat data adapter untuk mengambil semua data dari tabel tb_petugas
        DA = New MySqlDataAdapter("SELECT * FROM tb_petugas", CONN)

        ' Membuat dataset untuk menampung hasil query
        DS = New DataSet

        ' Mengisi dataset dengan data dari database, dan memberi nama tabel "tb_petugas"
        DA.Fill(DS, "tb_petugas")

        ' Menampilkan data ke DataGridView dari dataset yang sudah diisi
        DataGridView1.DataSource = DS.Tables("tb_petugas")
    End Sub
    ' Sub prosedur untuk mengatur lebar kolom pada DataGridView
    Sub AturLebarKolomGrid()
        DataGridView1.Columns(0).HeaderText = "STATUS"
        DataGridView1.Columns(1).HeaderText = "PASSWORD"
        ' Mengatur lebar kolom pertama (index 0) menjadi 60 piksel
        DataGridView1.Columns(0).Width = 60

        ' Mengatur lebar kolom kedua (index 1) menjadi 100 piksel
        DataGridView1.Columns(1).Width = 100
    End Sub


    ' Subrutin untuk mengaktifkan kontrol input dan tombol simpan
    Sub Aktif()
        tbNamaPengguna.Enabled = True           ' Mengaktifkan textbox status
        tbKataKunci.Enabled = True         ' Mengaktifkan textbox password
        btnSimpan.Enabled = True              ' Mengaktifkan tombol simpan
        btnUbah.Enabled = True
        btnTambah.Text = "BATAL"              ' Mengubah teks tombol tambah menjadi "BATAL"
        tbNamaPengguna.Focus()                  ' Mengarahkan fokus ke textbox  status
    End Sub

    ' Subrutin untuk membersihkan isi semua textbox input
    Sub Bersih()
        tbNamaPengguna.Text = ""                ' Mengosongkan textbox status
        tbKataKunci.Text = ""              ' Mengosongkan textbox password
        tbCari.Text = ""                   ' Mengosongkan textbox Pencarian
    End Sub

    ' Subrutin untuk menonaktifkan kontrol input dan tombol
    Sub NonAktif()
        tbNamaPengguna.Enabled = False          ' Menonaktifkan textbox status
        tbKataKunci.Enabled = False        ' Menonaktifkan textbox pengguna
        btnHapus.Enabled = False              ' Menonaktifkan tombol hapus
        btnSimpan.Enabled = False             ' Menonaktifkan tombol simpan
        btnUbah.Enabled = False               ' Menonaktifkan tombol ubah
        btnTambah.Text = "TAMBAH"             ' Mengubah teks tombol tambah menjadi "TAMBAH"
    End Sub


    Private Sub Daftar_Petugas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Memanggil subrutin untuk membuka koneksi ke database
        Call Koneksi()

        ' Memanggil subrutin untuk menampilkan data ke DataGridView
        Call TampilDataGrid()

        ' Memanggil subrutin untuk mengatur lebar kolom pada DataGridView
        Call AturLebarKolomGrid()

        ' Memanggil subrutin untuk menonaktifkan kontrol input (form tidak bisa diedit)
        Call NonAktif()

        ' Mengatur agar DataGridView hanya bisa dibaca (tidak bisa diedit oleh pengguna)
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub btnTambah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTambah.Click
        ' Cek apakah teks tombol Button2 adalah "TAMBAH"
        If btnTambah.Text = "TAMBAH" Then
            ' Jika tombol Button2 bertuliskan "TAMBAH":
            ' 1. Memanggil subrutin Bersih() untuk mengosongkan semua inputan
            Call Bersih()

            ' 2. Memanggil subrutin Aktif() untuk mengaktifkan form input dan tombol simpan
            Call Aktif()

            ' 3. Memanggil subrutin TampilDataGrid() untuk menampilkan data di DataGridView
            Call TampilDataGrid()

            ' 4. Memanggil subrutin AturLebarKolomGrid() untuk mengatur lebar kolom DataGridView
            Call AturLebarKolomGrid()
        Else
            ' Jika teks tombol Button2 bukan "TAMBAH" (misalnya "BATAL"):
            ' 1. Memanggil subrutin NonAktif() untuk menonaktifkan kontrol input dan tombol
            Call NonAktif()

            ' 2. Memanggil subrutin Bersih() untuk mengosongkan semua inputan
            Call Bersih()

            ' 3. Memanggil subrutin TampilDataGrid() untuk menampilkan data di DataGridView
            Call TampilDataGrid()

            ' 4. Memanggil subrutin AturLebarKolomGrid() untuk mengatur lebar kolom DataGridView
            Call AturLebarKolomGrid()
        End If
    End Sub

    Private Sub btnSimpan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSimpan.Click
        ' Validasi data yang harus diisi dan tidak boleh kosong
        If tbNamaPengguna.Text = "" Or tbKataKunci.Text = "" Then
            ' Jika ada field yang kosong, tampilkan pesan peringatan
            MessageBox.Show("Data Harus Diisi!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            ' Menyiapkan query SQL untuk menyimpan data petugas ke database
            Dim SQLSimpan As String = "INSERT INTO tb_petugas (status, password) " &
                                      "VALUES (@status, @password)"

            ' Membuat perintah SQL menggunakan parameter untuk menghindari SQL Injection
            CMD = New MySqlCommand(SQLSimpan, CONN)

            ' Menambahkan parameter ke perintah SQL
            CMD.Parameters.AddWithValue("@status", tbNamaPengguna.Text)
            CMD.Parameters.AddWithValue("@password", tbKataKunci.Text)

            ' Menjalankan query untuk menyimpan data ke database
            CMD.ExecuteNonQuery()

            ' Menampilkan pesan bahwa data telah berhasil disimpan
            MessageBox.Show("Data Sudah Disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Memanggil fungsi untuk memperbarui tampilan DataGrid
            Call TampilDataGrid()
            Call AturLebarKolomGrid()
            Call NonAktif()
            Call Bersih()
        End If
    End Sub

    Private Sub btnUbah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUbah.Click
        ' Validasi input: pastikan semua kolom tidak ada yang kosong
        If tbNamaPengguna.Text = "" Or tbKataKunci.Text = "" Then
            ' Jika ada field yang kosong, tampilkan pesan peringatan
            MessageBox.Show("Data Harus Diisi!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            ' Menyusun perintah SQL untuk mengupdate data anggota berdasarkan status
            Dim SQLUpdate As String = "UPDATE tb_petugas SET " &
                             "password = '" & tbKataKunci.Text & "' " &
                             "WHERE status = '" & tbNamaPengguna.Text & "'"
            ' Membuat perintah SQL dengan koneksi ke database
            CMD = New MySqlCommand(SQLUpdate, CONN)

            ' Menjalankan perintah SQL untuk memperbarui data
            CMD.ExecuteNonQuery()

            ' Menampilkan pesan bahwa data berhasil diubah
            MessageBox.Show("Data Sudah DiUbah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Menampilkan ulang data yang terbaru ke dalam DataGridView
            Call TampilDataGrid()

            ' Mengatur ulang lebar kolom DataGridView agar tetap rapi
            Call AturLebarKolomGrid()

            ' Menonaktifkan kembali form input setelah update
            Call NonAktif()

            ' Membersihkan seluruh inputan setelah update
            Call Bersih()
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim baris As Integer

        ' Pastikan ada baris yang dipilih terlebih dahulu
        If DataGridView1.CurrentRow IsNot Nothing Then
            ' Ambil indeks baris yang dipilih
            baris = DataGridView1.CurrentRow.Index

            ' Mengambil nilai dari setiap kolom di baris yang dipilih dan menampilkannya pada textbox
            tbNamaPengguna.Text = DataGridView1.Item(0, baris).Value.ToString()
            tbKataKunci.Text = DataGridView1.Item(1, baris).Value.ToString()

            ' Mengaktifkan tombol untuk melakukan update atau hapus
            btnUbah.Enabled = True
            btnHapus.Enabled = True

            ' Memanggil subrutin untuk mengaktifkan form input
            Call Aktif()

            ' Menonaktifkan tombol simpan (karena akan melakukan update, bukan insert)
            btnSimpan.Enabled = False
        Else
            ' Menampilkan pesan jika tidak ada baris yang dipilih
            MessageBox.Show("Silakan pilih data terlebih dahulu!", "Peringatan", _
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub tbCari_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tbCari.TextChanged
        ' Mengambil koleksi tabel dari dataset DS
        Dim tables As DataTableCollection = DS.Tables

        ' Membuat objek BindingSource baru untuk mengatur sumber data
        Dim source1 As New BindingSource

        ' Membuat objek MySqlDataAdapter untuk mengambil semua data dari tabel tb_petugas
        DA = New MySqlDataAdapter("SELECT * FROM tb_petugas", CONN)

        ' Membuat dataset baru untuk menampung data dari database
        DS = New DataSet

        ' Mengisi dataset dengan data dari tabel tbanggota
        DA.Fill(DS, "tb_petugas")

        ' Membuat objek DataView untuk menampilkan data dari tabel pertama dalam dataset
        Dim tampil As New DataView(tables(0))

        ' Menetapkan sumber data ke BindingSource
        source1.DataSource = tampil

        ' Menampilkan data ke dalam DataGridView
        DataGridView1.DataSource = tampil

        ' Menyegarkan tampilan DataGridView agar menampilkan data terbaru
        DataGridView1.Refresh()

        ' --- Bagian pencarian berdasarkan status dari TxtCari ---

        ' Menyaring data yang ditampilkan hanya yang sesuai dengan status yang diketik di TxtCari
        tampil.RowFilter = "status = '" & tbCari.Text & "'"

        ' Menyegarkan ulang DataGridView setelah filter diterapkan
        DataGridView1.Refresh()
    End Sub

    Private Sub btnRefres_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRefres.Click
        ' Memanggil subrutin untuk menampilkan data petugas dari database ke DataGridView
        Call TampilDataGrid()

        ' Memanggil subrutin untuk mengatur lebar kolom-kolom pada DataGridView agar tampil lebih rapi
        Call AturLebarKolomGrid()

        ' Mengosongkan textbox pencarian agar kembali ke keadaan awal (tanpa filter pencarian)
        tbCari.Text = ""
    End Sub

    Private Sub btnHapus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnHapus.Click
        ' Cek apakah Txtstatus kosong
        If tbNamaPengguna.Text = "" Then
            ' Jika kosong, tampilkan pesan peringatan dan hentikan eksekusi prosedur
            MessageBox.Show("Pilih Kode Barang dengan Benar", "Peringatan", _
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub ' Keluar dari subrutin (tidak melanjutkan eksekusi kode selanjutnya)
        Else
            ' Menampilkan pesan konfirmasi untuk menghapus data
            If MessageBox.Show("Yakin akan dihapus?", "Konfirmasi", _
                               MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                ' Membuat perintah SQL untuk menghapus data dari tabel tb_petugas berdasarkan status
                Dim SQLDelete As String = "DELETE FROM tb_petugas WHERE status = @status"

                ' Membuat perintah SQL menggunakan parameterized query untuk mencegah SQL Injection
                CMD = New MySqlCommand(SQLDelete, CONN)
                CMD.Parameters.AddWithValue("@status", tbNamaPengguna.Text)

                ' Menjalankan perintah SQL untuk menghapus data
                CMD.ExecuteNonQuery()

                ' Memanggil beberapa subrutin untuk membersihkan form, memperbarui data grid, dan menonaktifkan kontrol
                Call Bersih()
                Call TampilDataGrid()
                Call NonAktif()
            Else
                ' Jika pengguna memilih "No", lakukan beberapa tindakan untuk menonaktifkan form dan membersihkan
                Call NonAktif()
                Call Bersih()
                Call TampilDataGrid()
            End If
        End If
    End Sub

    Private Sub btnKeluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKeluar.Click
        Me.Close()
        HalamanUtama.MToolStripMenuItem.Enabled = True
        HalamanUtama.PEMINJAMANToolStripMenuItem.Enabled = True
        HalamanUtama.LAPORANToolStripMenuItem.Enabled = True
    End Sub
End Class