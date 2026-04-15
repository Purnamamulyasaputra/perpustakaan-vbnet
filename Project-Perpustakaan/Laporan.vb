Public Class Laporan

    Private Sub Laporan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'dbperpustakaan2DataSet.tb_buku' table. You can move, or remove it, as needed.
        Me.tb_bukuTableAdapter.Fill(Me.dbperpustakaan2DataSet.tb_buku)
    End Sub


    Private Sub btnKeluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnKeluar.Click
        Me.Close() ' Tutup form ini
        ' Aktifkan menu-menu utama di Form1
        HalamanUtama.MToolStripMenuItem.Enabled = True
        HalamanUtama.PEMINJAMANToolStripMenuItem.Enabled = True
        HalamanUtama.LAPORANToolStripMenuItem.Enabled = True
    End Sub
End Class