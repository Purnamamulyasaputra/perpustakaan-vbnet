Imports MySql.Data.MySqlClient

Public Class Peminjaman_Buku

    'Sub prosedur untuk membersihkan input
    Sub Bersih()
        TextBox1.Text = "" 'Mengosongkan TextBox kode pinjam
        TextBox2.Text = "" 'Mengosongkan TextBox ID Anggota
        TextBox3.Text = "" 'Mengosongkan TextBox Nama Anggota
        TextBox4.Text = "" 'mengosongkan TextBox Telepon
        DataGridView1.ClearSelection()      'DGSG
    End Sub

    'Sub prosedur untuk mengaktifkan komponen input
    Sub aktif()
        TextBox1.Enabled = True 'Mengaktifkan TextBox Kode Pinjam
        TextBox2.Enabled = True 'Mengaktifkan TextBox ID Anggota
        TextBox3.Enabled = True 'Mengaktifkan TextBox Nama Anggota
        TextBox4.Enabled = True 'Mengaktifkan TextBox Telepon
        btnTambah.Text = "BATAL" ' Mengubah teks tombol Tambah menjadi BATAL
        btnSimpan.Enabled = True ' Mengaktifkan tombol Simpan
        DataGridview1.Enabled = True 'Mengaktifkan DataGridview
        btnKeluar.Enabled = False 'Menonaktifkan tombol Keluar
    End Sub

    'Sub prosedur untuk menonaktifkan komponen input
    Sub NonAktif()
        TextBox1.Enabled = False ' Menonaktifkan TextBox Kode Pinjam
        TextBox2.Enabled = False ' Menonaktifkan TextBox ID Anggota
        TextBox3.Enabled = False ' Menonaktifkan TextBox Nama Anggota
        TextBox4.Enabled = False ' Menonaktifkan TextBox Telepon
        DataGridView1.Enabled = False 'Menonaktifkan DataGridView
        btnTambah.Text = "TAMBAH" 'Mengubah teks tombol Tambah menjadi TAMBAH
        btnSimpan.Enabled = False 'Menonaktifkan tombol Simpan
        btnKeluar.Enabled = True 'Mengaktifkan tombol Keluar
    End Sub

    'Sub prosedur untuk mengatur lebar kolom DataGridview
    Sub AturLebarGrid()
        DataGridView1.Columns(0).Width = 50 'Atur lebar kolom pertama(Kode Buku)
        DataGridView1.Columns(1).Width = 200 'Atur lebar kolom kedua(Judul Buku)
        DataGridView1.Columns(2).Width = 100 'Atur lebar kolom ketiga(Pengarang)
        DataGridView1.Columns(3).Width = 100 'Atur lebar kolom keempat (Penerbit)
    End Sub

    'Sub prosedur untuk membuat kolom baru di DataGridview
    Sub BuatKolomBaru()
        If DataGridView1.Columns.Count = 0 Then
            DataGridView1.Columns.Add("Kode", "Kode Buku")
            DataGridView1.Columns.Add("Judul", "Judul Buku")
            DataGridView1.Columns.Add("Pengarang", "Pengarang")
            DataGridView1.Columns.Add("Penerbit", "Penerbit")
            Call AturLebarGrid()
        End If
    End Sub

    Sub TampilkanDataGridView()
        Call koneksi()
        CMD = New MySqlCommand("SELECT * FROM tb_buku", CONN)
        RD = CMD.ExecuteReader()

        DataGridView1.Rows.Clear()

        While RD.Read()
            DataGridView1.Rows.Add(RD("kode_buku"), RD("judul_buku"), RD("pengarang"), RD("penerbit"))
        End While

        RD.Close()
    End Sub

    'Sub presedur untuk nenbuat kede pisjan otonatis
    Private Sub KodePinjamOtomatis()
        Call koneksi() 'Penanggll sub keneksi untuk nenbuka keneksl ke database

        'Mem
        CMD = New MySqlCommand("SELECT * FROM tb_pinjam WHERE kode_pinjam IN (SELECT MAX(kode_pinjam) FROM tb_pinjam) ORDER BY kode_pinjam DESC", CONN)

        Dim urutan As String  'Verlabel ntuk nenghitung urutas angka
        Dim hitung As Long     'Verlabel ntuk nenghitung urutas angka

        RD = CMD.ExecuteReader  'Penjalankan perintah dan nenyiapan hasiinya dl 0
        RD.Read() 'Penbece baris pertane hasil query

        'Mengecek apakah hasil query memiliki baris (data sudah ada sebelumnya)
        If Not RD.HasRows Then
            'sfs
            urutan = "PJM" + "0001" 'sd
        Else
            hitung = Microsoft.VisualBasic.Right(RD.GetString(0), 4) + 1
            'sf
            urutan = "PJM" + Microsoft.VisualBasic.Right("0000" & hitung, 4)
        End If


        TextBox1.Text = urutan  'sfa
    End Sub

    Private Sub Peminjaman_Buku_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call BuatKolomBaru()
        Call NonAktif()
        DateTimePicker1.Value = Today
        Call TampilkanDataGridView()
    End Sub

    Private Sub DataGridView1_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) _
        Handles DataGridView1.CellEndEdit
        Call koneksi()

        CMD = New MySqlCommand("select * from tbbuku where KodeBuku = '" & DataGridView1.Rows(e.RowIndex).Cells(0).Value & "'", CONN)
        RD = CMD.ExecuteReader 'F
        RD.Read()

        If RD.HasRows Then
            DataGridView1.Rows(e.RowIndex).Cells(1).Value = RD.Item(1)
            DataGridView1.Rows(e.RowIndex).Cells(2).Value = RD.Item(2)
            DataGridView1.Rows(e.RowIndex).Cells(3).Value = RD.Item(3)
        Else
            MessageBox.Show("Maaf buku tidak terdaftar", "PERINGATAN !", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        If e.KeyChar = Chr(13) Then ' Mengecek jika ID Anggota sudah dimasukkan
            Call Koneksi()

            CMD = New MySqlCommand("SELECT * FROM tb_anggota WHERE id_anggota = '" & TextBox2.Text & "'", CONN)

            RD = CMD.ExecuteReader
            RD.Read()

            If RD.HasRows Then
                TextBox3.Text = RD.GetString(1)
                TextBox4.Text = RD.GetString(3)
                DataGridView1.Focus()
            Else
                MessageBox.Show("Maaf, ID tidak terdaftar", "PERINGATAN !", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                TextBox2.Text = ""
                TextBox3.Text = ""
                TextBox4.Text = ""

                TextBox2.Focus()
            End If
            RD.Close()
        End If
    End Sub

    Private Sub btnTambah_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnTambah.Click
        If btnTambah.Text = "TAMBAH" Then
            Call BuatKolomBaru()
            Call Bersih()
            Call aktif()
            Call KodePinjamOtomatis()
            TextBox2.Focus()
        Else
            Call BuatKolomBaru()
            Call Bersih()
            Call NonAktif()
            DataGridView1.Columns.Clear()
        End If
    End Sub

    Private Sub btnSimpan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSimpan.Click
        Call Koneksi()

        'Mengecek apakah input wajib telah diisi (ID Anggota, Nama, Telepon)
        If TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
            'Menampilkan pesan peringatan jika data belum lengkap
            MessageBox.Show("Data belum lengkap", "PERINGATAN", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            ' MENYIMPAN KE TABEL TBPINJAM
            'Membuat perintah SQL untuk menyimpan data peminjaman (header)
            Dim sqlPinjam As String = "INSERT INTO tb_pinjam(kode_pinjam, id_anggota, tanggal_pinjam)" & "values('" & TextBox1.Text & "','" & TextBox2.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "')"

            CMD = New MySqlCommand(sqlPinjam, CONN) 'Membuat objek command untuk eksekusi query
            CMD.ExecuteNonQuery() 'Menjalankan query untuk menyimpan data ke tbpinjam

            ' MENYIMPAN KE TABEL TBDETILPINJAM
            'Melakukan loop untuk setiap baris yang diisi dalam DataGridview (kecuali baris kosong terakhir)
            For baris As Integer = 0 To DataGridView1.Rows.Count - 2
                'Membuat perintah SQL untuk menyimpan detail pinjam berdasarkan kode buku per baris
                Dim sqlSimpan As String = "INSERT INTO tb_detail_pinjam(kode_pinjam, kode_buku) VALUES('" & TextBox1.Text & "', '" & DataGridView1.Rows(baris).Cells(0).Value & "')"
                CMD = New MySqlCommand(sqlSimpan, CONN) 'Membuat command SQL
                CMD.ExecuteNonQuery() 'Menjalankan perintah untuk menyimpan detail peminjaman
            Next baris

            ' Menampilkan pesan sukses setelah semua data berhasil disimpan
            MessageBox.Show("Data telah disimpan", "INFORMASI", MessageBoxButtons.OK, MessageBoxIcon.Information)

            'Call TampilkanDataGridView()

            ' Membersihkan tampilan DataGridView
            'DataGridView1.Columns.Clear()

            'sfs
            'Call BuatKolomBaru()

            Call Bersih()
            Call NonAktif()

        End If
    End Sub

    Private Sub btnKeluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub
End Class