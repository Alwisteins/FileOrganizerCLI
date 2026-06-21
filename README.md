# FileOrganizerCLI

CLI tool sederhana untuk merapikan folder yang berantakan (misalnya Downloads) secara otomatis — mengelompokkan file berdasarkan ekstensi ke dalam subfolder yang sesuai.

## Summary

Folder Downloads sering jadi tempat numpuk file dari berbagai jenis — gambar, video, dokumen, installer, semua campur jadi satu. **FileOrganizerCLI** scan folder target, mengenali tipe file dari ekstensinya, lalu memindahkan tiap file ke subfolder kategori yang sesuai (otomatis dibuat kalau belum ada).

## Fitur

- 📂 **Folder Scanner** — scan satu folder target dan ambil semua file di dalamnya beserta nama, ekstensi, dan ukurannya.
- 🗂️ **Extension Mapping** — mapping otomatis ekstensi file ke kategori folder (Images, Videos, Music, Documents, Archives, Installers, Code, Others).
- 📁 **Auto-create Subfolder** — subfolder kategori dibuat otomatis kalau belum ada di folder target.
- 🚚 **File Mover** — memindahkan file ke subfolder yang sesuai, dengan handling otomatis kalau ada file duplikat nama (akan diberi suffix `(1)`, `(2)`, dst).
- 📊 **Summary Log** — menampilkan ringkasan setelah proses selesai: jumlah file dipindah, jumlah folder dibuat, total ukuran yang diorganisir, dan jumlah file yang gagal/skip.

## Setup

### 1. Download / Clone

```bash
git clone https://github.com/Alwisteins/FileOrganizerCLI.git
cd FileOrganizerCLI
```

Atau download ZIP dari repository dan extract ke folder pilihan.

### 2. Requirement

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) atau lebih baru sudah terinstall.
- Visual Studio (opsional, bisa juga pakai `dotnet` CLI langsung).

### 3. Sesuaikan Folder Path

Buka `Program.cs`, cari baris berikut dan ganti sesuai folder yang ingin dirapikan:

```csharp
string targetFolder = @"C:\Users\[username]\Downloads";
```

Ganti `[username]` dengan username Windows kamu, atau ganti seluruh path ke folder lain yang ingin dirapikan.

### 4. Build Project

```bash
dotnet build
```

Atau buka `FileOrganizerCLI.sln` di Visual Studio dan tekan **Build**.

## Cara Pakai

### Jalankan via Visual Studio

Tekan **Run** (▶) atau `F5`.

### Jalankan via Terminal / PowerShell

```bash
dotnet run --project FileOrganizerCLI
```

### Output yang akan muncul

```
Berhasil menemukan 47 file untuk dikelompokkan!
- laporan.pdf - 245000 - (.pdf)
- foto.jpg - 1200000 - (.jpg)
...

✔ 47 files moved
📁 5 folders created
   - C:\Users\[username]\Downloads\Images
   - C:\Users\[username]\Downloads\Documents
   - C:\Users\[username]\Downloads\Videos
   - C:\Users\[username]\Downloads\Archives
   - C:\Users\[username]\Downloads\Others
💾 Total organized: 2.3 GB
```

## Struktur Project

```
FileOrganizerCLI/
├── FileOrganizerCLI.sln / .slnx
└── FileOrganizerCLI/
    ├── Program.cs              ← entry point
    ├── Organizer.cs            ← core logic: scan, kategorisasi, move
    ├── FileRules.cs            ← mapping ekstensi → nama folder
    ├── Models/
    │   ├── FileMetadata.cs     ← model data file hasil scan
    │   └── MoveSummary.cs      ← model hasil ringkasan operasi
    └── Helpers/
        └── Logger.cs           ← formatting output ke console
```

## Roadmap (V2)

- 🔍 Scan recursive ke seluruh drive, bukan hanya satu folder
- 🧩 Deteksi file duplikat (bukan cuma nama, tapi isi/hash)
- 💾 Storage hog detector — flag folder yang memakan space terbesar
- ⏰ Scheduled auto-clean via Windows Task Scheduler
- 🧪 Dry-run mode — preview perubahan tanpa benar-benar memindahkan file

## Disclaimer

Gunakan dengan hati-hati. Selalu backup atau coba di folder dummy dulu sebelum menjalankan di folder yang berisi data penting.
