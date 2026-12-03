# Pertemuan 11 -- Demo Windows API

## Tujuan Praktikum

Pada pertemuan ini dibuat aplikasi Timer Presentasi menggunakan VB.NET
Windows Forms. Praktikum ini mengenalkan penggunaan Windows API untuk
mengatur jendela aplikasi, membuat shortcut keyboard global, menghitung
waktu, dan memberikan notifikasi ketika waktu habis.

## 1. Windows API

Windows API (Application Programming Interface) merupakan kumpulan
fungsi yang disediakan oleh sistem operasi Windows agar aplikasi dapat
berinteraksi dengan fitur-fitur Windows.

Pada project ini, Windows API digunakan untuk: - Mengatur posisi jendela
agar selalu berada di atas jendela aplikasi lain. - Mendaftarkan dan
menghapus shortcut keyboard global. - Mengambil informasi waktu
sistem. - Menampilkan bunyi notifikasi ketika timer selesai.

## 2. Menghubungkan VB.NET dengan Windows API

Untuk menggunakan fungsi Windows API dari VB.NET, project menggunakan
namespace berikut:

``` vb
Imports System.Runtime.InteropServices
```

Namespace tersebut menyediakan atribut seperti `DllImport` yang
digunakan untuk memanggil fungsi dari library Windows.

Contoh deklarasi fungsi:

``` vb
<DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>
Public Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr,
    x As Integer, y As Integer, cx As Integer, cy As Integer,
    uFlags As UInteger) As Boolean
End Function
```

Fungsi `SetWindowPos` digunakan untuk mengatur posisi atau urutan
jendela aplikasi.

## 3. Fungsi Windows API yang Digunakan

### a. GetTickCount64

``` vb
Public Declare Function GetTickCount64 Lib "kernel32.dll" () As ULong
```

Digunakan untuk memperoleh jumlah milidetik sejak Windows mulai
berjalan. Pada aplikasi ini, fungsi tersebut dipakai untuk menghitung
waktu yang telah berlalu pada timer.

### b. MessageBeep

``` vb
Public Declare Function MessageBeep Lib "user32.dll" (
    uType As UInteger) As Boolean
```

Digunakan untuk memutar bunyi notifikasi Windows. Fungsi ini dipanggil
ketika waktu presentasi habis apabila pilihan bunyi diaktifkan.

### c. SetWindowPos

Digunakan untuk mengubah posisi jendela. Project menyediakan pilihan
agar jendela timer tetap berada di atas jendela aplikasi biasa (*Always
on Top*).

Konstanta yang digunakan antara lain: - `HWND_TOPMOST`: menempatkan
jendela di atas jendela biasa. - `HWND_NOTOPMOST`: mengembalikan jendela
ke urutan biasa. - `SWP_NOMOVE`: tidak mengubah posisi jendela. -
`SWP_NOSIZE`: tidak mengubah ukuran jendela. - `SWP_NOACTIVATE`: tidak
mengaktifkan jendela.

### d. RegisterHotKey dan UnregisterHotKey

`RegisterHotKey` digunakan untuk mendaftarkan shortcut keyboard yang
dapat dikenali Windows meskipun aplikasi tidak sedang aktif.

`UnregisterHotKey` digunakan untuk melepaskan shortcut yang sebelumnya
telah didaftarkan.

Shortcut pada aplikasi: - `Ctrl + Alt + F9`: mulai atau jeda timer. -
`Ctrl + Alt + F10`: mengulangi atau mengatur ulang timer.

## 4. Pesan Windows dan WndProc

Windows mengirimkan pesan kepada aplikasi ketika terjadi suatu
peristiwa. Pada project ini, pesan `WM_HOTKEY` digunakan untuk
mengetahui ketika shortcut keyboard ditekan.

Contoh bagian kode:

``` vb
Protected Overrides Sub WndProc(ByRef m As Message)
    If m.Msg = WM_HOTKEY Then
        If m.WParam.ToInt32() = ID_MULAI AndAlso shortcutMulai Then
            MulaiAtauJeda()
        End If

        If m.WParam.ToInt32() = ID_ULANGI AndAlso shortcutUlangi Then
            UlangiTimer()
        End If
    End If

    MyBase.WndProc(m)
End Sub
```

`WndProc` merupakan prosedur yang menangani pesan Windows yang diterima
oleh form.

## 5. Alur Kerja Timer Presentasi

Aplikasi memiliki beberapa proses utama:

1.  Pengguna mengatur durasi timer melalui input menit dan detik.
2.  Pengguna menekan tombol Mulai Presentasi atau shortcut
    `Ctrl + Alt + F9`.
3.  Timer mulai menghitung waktu yang tersisa.
4.  Pengguna dapat menjeda timer dan melanjutkannya kembali.
5.  Ketika waktu habis, aplikasi menampilkan status bahwa waktu
    presentasi telah selesai.
6.  Jika pilihan bunyi diaktifkan, aplikasi memanggil `MessageBeep`.
7.  Pengguna dapat memilih tombol Ulangi atau shortcut
    `Ctrl + Alt + F10` untuk memulai sesi baru.

## 6. Perhitungan Waktu

Project menggunakan beberapa variabel untuk mengelola timer:

-   `durasi`: total durasi timer dalam milidetik.
-   `terpakai`: waktu yang telah digunakan sebelum timer dijeda.
-   `mulaiTick`: nilai waktu sistem ketika timer mulai berjalan.
-   `berjalan`: menandakan apakah timer sedang berjalan.
-   `selesai`: menandakan apakah waktu timer sudah habis.

Sisa waktu dihitung dengan fungsi `HitungSisa`:

``` vb
Public Function HitungSisa(durasi As ULong, terpakai As ULong) As ULong
    If terpakai >= durasi Then Return 0UL
    Return durasi - terpakai
End Function
```

Fungsi `FormatSisa` digunakan untuk mengubah sisa waktu dalam milidetik
menjadi format menit dan detik (`MM:SS`).

## 7. Mode Ringkas dan Tampilan Selalu di Atas

Aplikasi menyediakan fitur tambahan untuk membantu pengguna saat
melakukan presentasi:

-   **Mode ringkas:** menyembunyikan panel pengaturan agar tampilan
    timer lebih sederhana.
-   **Tetap di atas:** menjaga jendela timer tetap terlihat di atas
    jendela aplikasi biasa.
-   **Notifikasi waktu habis:** mengubah tampilan status dan warna panel
    ketika durasi selesai.
-   **Shortcut keyboard:** mengontrol timer tanpa harus kembali memilih
    tombol pada aplikasi.

## 8. Kesimpulan

Melalui praktikum ini, dipelajari cara menghubungkan aplikasi VB.NET
dengan Windows API menggunakan deklarasi fungsi dan `DllImport`. Windows
API memungkinkan aplikasi mengakses beberapa fitur sistem operasi,
seperti pengaturan posisi jendela, shortcut keyboard global, pengambilan
waktu sistem, dan bunyi notifikasi.

Project Timer Presentasi menjadi contoh penerapan Windows API dalam
aplikasi Windows Forms agar pengguna dapat mengatur waktu presentasi
dengan lebih mudah.
