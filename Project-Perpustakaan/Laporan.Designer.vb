<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Laporan
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim ReportDataSource1 As Microsoft.Reporting.WinForms.ReportDataSource = New Microsoft.Reporting.WinForms.ReportDataSource()
        Me.tb_bukuBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.dbperpustakaan2DataSet = New Project_Perpustakaan.dbperpustakaan2DataSet()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.tb_bukuTableAdapter = New Project_Perpustakaan.dbperpustakaan2DataSetTableAdapters.tb_bukuTableAdapter()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        CType(Me.tb_bukuBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dbperpustakaan2DataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tb_bukuBindingSource
        '
        Me.tb_bukuBindingSource.DataMember = "tb_buku"
        Me.tb_bukuBindingSource.DataSource = Me.dbperpustakaan2DataSet
        '
        'dbperpustakaan2DataSet
        '
        Me.dbperpustakaan2DataSet.DataSetName = "dbperpustakaan2DataSet"
        Me.dbperpustakaan2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'btnKeluar
        '
        Me.btnKeluar.Location = New System.Drawing.Point(347, 298)
        Me.btnKeluar.Margin = New System.Windows.Forms.Padding(2)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(97, 30)
        Me.btnKeluar.TabIndex = 1
        Me.btnKeluar.Text = "KELUAR"
        Me.btnKeluar.UseVisualStyleBackColor = True
        '
        'tb_bukuTableAdapter
        '
        Me.tb_bukuTableAdapter.ClearBeforeFill = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(313, 6)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(133, 29)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "LAPORAN"
        '
        'ReportViewer1
        '
        ReportDataSource1.Name = "DataSet1"
        ReportDataSource1.Value = Me.tb_bukuBindingSource
        Me.ReportViewer1.LocalReport.DataSources.Add(ReportDataSource1)
        Me.ReportViewer1.LocalReport.ReportEmbeddedResource = "Project_Perpustakaan.Report1.rdlc"
        Me.ReportViewer1.Location = New System.Drawing.Point(49, 42)
        Me.ReportViewer1.Margin = New System.Windows.Forms.Padding(2)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.Size = New System.Drawing.Size(691, 251)
        Me.ReportViewer1.TabIndex = 0
        '
        'Laporan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(783, 335)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnKeluar)
        Me.Controls.Add(Me.ReportViewer1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "Laporan"
        Me.Text = " "
        CType(Me.tb_bukuBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dbperpustakaan2DataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents tb_bukuBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents dbperpustakaan2DataSet As Project_Perpustakaan.dbperpustakaan2DataSet
    Friend WithEvents tb_bukuTableAdapter As Project_Perpustakaan.dbperpustakaan2DataSetTableAdapters.tb_bukuTableAdapter
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
End Class
