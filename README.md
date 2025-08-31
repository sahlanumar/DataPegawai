# Proyek Solusi Perusahaan

Proyek ini adalah solusi .NET untuk mengelola data pegawai, yang terdiri dari Web API dan aplikasi Web.

## Ringkasan Proyek

Solusi ini dibagi menjadi dua proyek utama:

1.  **Perusahaan.API**: Proyek ASP.NET Core Web API yang berfungsi sebagai backend. API ini menangani semua logika bisnis dan akses data terkait data pegawai.
2.  **Perusahaan.Web**: Proyek ASP.NET Core Razor Pages yang berfungsi sebagai frontend. Aplikasi ini menyediakan antarmuka pengguna untuk berinteraksi dengan API, khususnya untuk fitur unggah data.

## Fitur

### Perusahaan.API

*   **Operasi CRUD**: Menyediakan endpoint untuk membuat (Create), membaca (Read), memperbarui (Update), dan menghapus (Delete) data pegawai.
*   **Unggah Excel**: Memiliki endpoint khusus (`/api/pegawai/upload`) untuk menerima unggahan file Excel. API akan membaca file tersebut dan memperbarui data pegawai di database berdasarkan isi file.

### Perusahaan.Web

*   **Antarmuka Unggah**: Menyediakan halaman web di mana pengguna dapat memilih dan mengunggah file Excel.
*   **Interaksi API**: Aplikasi web akan mengirim file yang diunggah ke endpoint `Perusahaan.API` untuk diproses.
*   **Umpan Balik Status**: Memberikan pesan status kepada pengguna yang menunjukkan apakah proses unggah berhasil atau gagal.

## Cara Menjalankan Proyek

Untuk menjalankan solusi ini, Anda perlu menjalankan kedua proyek (`Perusahaan.API` dan `Perusahaan.Web`) secara bersamaan.

1.  Buka solusi (`PerusahaanSolution.sln`) di Visual Studio.
2.  Konfigurasikan solusi untuk menjalankan beberapa proyek startup:
    *   Klik kanan pada Solution di Solution Explorer -> **Properties**.
    *   Pilih **Multiple startup projects**.
    *   Atur **Action** untuk `Perusahaan.API` dan `Perusahaan.Web` ke **Start**.
3.  Tekan F5 atau klik tombol **Start** untuk menjalankan kedua proyek.

Aplikasi web akan terbuka di browser Anda, dan API akan berjalan di latar belakang untuk melayani permintaan dari aplikasi web.

## Struktur File Excel

Fitur unggah mengharapkan file Excel dengan format spesifik. Data harus dimulai dari baris kedua (baris pertama diasumsikan sebagai header). Kolom-kolom berikut diharapkan ada:

1.  **KodePegawai**
2.  **NamaPegawai**
3.  **KodeCabang**
4.  **KodeJabatan**
5.  **TanggalMulaiKontrak**
6.  **TanggalHabisKontrak**

Contoh file bernama `xlsx example.xlsx` tersedia di direktori root proyek.
