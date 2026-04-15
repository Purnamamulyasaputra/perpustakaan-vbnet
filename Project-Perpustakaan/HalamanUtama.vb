Public Class HalamanUtama
    Private Sub MToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MToolStripMenuItem.Click
        Me.IsMdiContainer = True
    End Sub

    Private Sub DATAANGGOTAToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DATAANGGOTAToolStripMenuItem.Click
        Data_Anggota.MdiParent = Me
        Data_Anggota.Visible = True
        MToolStripMenuItem.Enabled = True
        PEMINJAMANToolStripMenuItem.Enabled = True
        LAPORANToolStripMenuItem.Enabled = True
    End Sub

    Private Sub DATABUKUToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DATABUKUToolStripMenuItem.Click
        Data_Buku.MdiParent = Me
        Data_Buku.Visible = True
        MToolStripMenuItem.Enabled = True
        PEMINJAMANToolStripMenuItem.Enabled = True
        LAPORANToolStripMenuItem.Enabled = True
    End Sub

    Private Sub EXITToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXITToolStripMenuItem.Click
        Me.Close()
        Login.Show()
    End Sub

    Private Sub PEMINJAMANToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PEMINJAMANToolStripMenuItem.Click
        Peminjaman_Buku.Visible = True
        MToolStripMenuItem.Enabled = True
        PEMINJAMANToolStripMenuItem.Enabled = True
        LAPORANToolStripMenuItem.Enabled = True
    End Sub

    Private Sub DATABUKUToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DATABUKUToolStripMenuItem1.Click
        Dim objek As New Laporan
        objek.Show()
        'MToolStripMenuItem.Enabled = True
        'PEMINJAMANToolStripMenuItem.Enabled = True
        'LAPORANToolStripMenuItem.Enabled = True
    End Sub

    Private Sub DATAPETUGASToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DATAPETUGASToolStripMenuItem.Click
        Daftar_Petugas.MdiParent = Me
        Daftar_Petugas.Visible = True
        MToolStripMenuItem.Enabled = True
        PEMINJAMANToolStripMenuItem.Enabled = True
        LAPORANToolStripMenuItem.Enabled = True
    End Sub


End Class
