<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblJudul = New Label()
        lblSubJudul = New Label()
        pnlTimer = New Panel()
        lblKeterangan = New Label()
        lblTahap = New Label()
        lblSisa = New Label()
        btnMulai = New Button()
        btnUlangi = New Button()
        btnRingkas = New Button()
        chkTeratas = New CheckBox()
        lblDurasi = New Label()
        lblMenit = New Label()
        lblDetik = New Label()
        nudMenit = New NumericUpDown()
        nudDetik = New NumericUpDown()
        chkBunyi = New CheckBox()
        lblShortcut = New Label()
        lblStatus = New Label()
        pnlTimer.SuspendLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Font = New Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblJudul.Location = New Point(148, 21)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(220, 31)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Asisten Presentasi"
        ' 
        ' lblSubJudul
        ' 
        lblSubJudul.AutoSize = True
        lblSubJudul.Location = New Point(148, 59)
        lblSubJudul.Name = "lblSubJudul"
        lblSubJudul.Size = New Size(297, 20)
        lblSubJudul.TabIndex = 1
        lblSubJudul.Text = "Jaga durasi tanpa meninggalkan slide Anda"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = Color.LightGoldenrodYellow
        pnlTimer.Controls.Add(lblKeterangan)
        pnlTimer.Controls.Add(lblTahap)
        pnlTimer.Controls.Add(lblSisa)
        pnlTimer.Location = New Point(197, 125)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(578, 142)
        pnlTimer.TabIndex = 2
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.Location = New Point(170, 113)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(266, 20)
        lblKeterangan.TabIndex = 2
        lblKeterangan.Text = "Atur durasi, lalu mulai ketika Anda siap"
        ' 
        ' lblTahap
        ' 
        lblTahap.AutoSize = True
        lblTahap.Location = New Point(236, 12)
        lblTahap.Name = "lblTahap"
        lblTahap.Size = New Size(109, 20)
        lblTahap.TabIndex = 1
        lblTahap.Text = "Siap presentasi"
        ' 
        ' lblSisa
        ' 
        lblSisa.AutoSize = True
        lblSisa.Font = New Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSisa.ForeColor = Color.Black
        lblSisa.Location = New Point(192, 32)
        lblSisa.Name = "lblSisa"
        lblSisa.Size = New Size(198, 81)
        lblSisa.TabIndex = 0
        lblSisa.Text = "05:00"
        ' 
        ' btnMulai
        ' 
        btnMulai.Location = New Point(197, 294)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(275, 41)
        btnMulai.TabIndex = 3
        btnMulai.Text = "Mulai Presentasi"
        btnMulai.UseVisualStyleBackColor = True
        ' 
        ' btnUlangi
        ' 
        btnUlangi.Location = New Point(681, 294)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(115, 41)
        btnUlangi.TabIndex = 4
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = True
        ' 
        ' btnRingkas
        ' 
        btnRingkas.Location = New Point(681, 349)
        btnRingkas.Name = "btnRingkas"
        btnRingkas.Size = New Size(115, 42)
        btnRingkas.TabIndex = 5
        btnRingkas.Text = "Mode Ringkas"
        btnRingkas.UseVisualStyleBackColor = True
        ' 
        ' chkTeratas
        ' 
        chkTeratas.AutoSize = True
        chkTeratas.Location = New Point(197, 359)
        chkTeratas.Name = "chkTeratas"
        chkTeratas.Size = New Size(198, 24)
        chkTeratas.TabIndex = 6
        chkTeratas.Text = "Tetap di atas aplikasi lain"
        chkTeratas.UseVisualStyleBackColor = True
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(169, 419)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(130, 20)
        lblDurasi.TabIndex = 7
        lblDurasi.Text = "Durasi presentasi"
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(174, 478)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(47, 20)
        lblMenit.TabIndex = 8
        lblMenit.Text = "Menit"
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(447, 483)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(44, 20)
        lblDetik.TabIndex = 9
        lblDetik.Text = "Detik"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(233, 476)
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(150, 27)
        nudMenit.TabIndex = 10
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(506, 478)
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(150, 27)
        nudDetik.TabIndex = 11
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Location = New Point(692, 482)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(146, 24)
        chkBunyi.TabIndex = 12
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' lblShortcut
        ' 
        lblShortcut.AutoSize = True
        lblShortcut.Location = New Point(174, 562)
        lblShortcut.Name = "lblShortcut"
        lblShortcut.Size = New Size(307, 40)
        lblShortcut.TabIndex = 13
        lblShortcut.Text = "Cltr+Alt+F9: Mulai/jeda" & vbCrLf & "Cltr+Alt+F10: Tombol tetap dapat digunakan"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(174, 628)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(459, 20)
        lblStatus.TabIndex = 14
        lblStatus.Text = "Timer siap. Aktifkan tetap di atas agar terlihat saat berganti aplikasi."
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightCyan
        ClientSize = New Size(946, 679)
        Controls.Add(lblStatus)
        Controls.Add(lblShortcut)
        Controls.Add(chkBunyi)
        Controls.Add(nudDetik)
        Controls.Add(nudMenit)
        Controls.Add(lblDetik)
        Controls.Add(lblMenit)
        Controls.Add(lblDurasi)
        Controls.Add(chkTeratas)
        Controls.Add(btnRingkas)
        Controls.Add(btnUlangi)
        Controls.Add(btnMulai)
        Controls.Add(pnlTimer)
        Controls.Add(lblSubJudul)
        Controls.Add(lblJudul)
        Name = "Form1"
        Text = "Form1"
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblSubJudul As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents lblSisa As Label
    Friend WithEvents btnMulai As Button
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblTahap As Label
    Friend WithEvents btnUlangi As Button
    Friend WithEvents btnRingkas As Button
    Friend WithEvents chkTeratas As CheckBox
    Friend WithEvents lblDurasi As Label
    Friend WithEvents lblMenit As Label
    Friend WithEvents lblDetik As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents lblShortcut As Label
    Friend WithEvents lblStatus As Label

End Class
