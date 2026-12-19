MONITOR JARINGAN (VB.NET, Windows Forms, .NET 8)

CARA MENJALANKAN
1. Butuh Visual Studio 2022 dengan workload ".NET desktop development".
2. Ekstrak ZIP, buka MonitorJaringan.sln, tekan F5.

LETAK KOMPONEN YANG DIMINTA
Common controls    : Button, Label, TextBox, ComboBox, CheckBox, ListBox,
                     ProgressBar, DataGridView, NumericUpDown, Timer
Container controls : GroupBox, Panel, TabControl, FlowLayoutPanel, TableLayoutPanel
Button events      : semua *.vb (Handles ...Click)
Menu events        : FormUtama (MenuStrip), FormPerangkat (klik kanan)
Message box        : konfirmasi keluar, hapus riwayat, error, info
Form               : FormUtama, FormKecepatan, FormDurasi, FormPerangkat
Custom dialog      : DialogPengaturan (menu File > Pengaturan)
Variabel/konstanta : Global.vb
Operator aritmatika: hitung Mbps, rata-rata ping, paket hilang, persentase online
Enumeration        : KualitasKoneksi, StatusInternet, JenisPerangkat (Global.vb)

CATATAN
- "Online selama aplikasi memantau" dihitung sejak aplikasi dibuka.
- "Tersambung ke jaringan" diambil dari log Windows (perkiraan).
- "Komputer menyala" bisa mencakup waktu sleep / Fast Startup.
- Pemindaian mencakup subnet /24. HP yang sedang tidur bisa tidak terdeteksi.
- Pindai hanya jaringan milik sendiri atau yang diizinkan.
