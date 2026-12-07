# Duck Runner

Game 3D *endless runner* bergaya Subway Surfers / Temple Run, dibuat dengan **Unity 3D (C#)** untuk Final Project mata kuliah **Grafika Komputer** (Departemen Teknik Informatika, Institut Teknologi Sepuluh Nopember).

Pemain mengendalikan seekor bebek yang berlari di atas track tak berujung, berpindah lane, melompat, meluncur (slide), dan berguling (roll) untuk menghindari rintangan sambil mengumpulkan koin.

> Status: dalam pengerjaan. Lihat [`docs/TASK_DISTRIBUTION.md`](docs/TASK_DISTRIBUTION.md) untuk checklist pembagian tugas.

---

## Tim

| Nama | NRP | Peran | Akun |
|---|---|---| ---|
| Fathiya Nayla Husna Wibowo | 5025241204 | Dev A: Gameplay / C# | [@artificialangel](https://github.com/artificialangel) | 
| Jeihan Shawmy Prasetya | 5025241132 | Dev B: Visual / UI | [@jeipra](https://github.com/jeipra) | 

---

## Platform

- Unity 3D (C#), Universal Render Pipeline (URP)
- Versi Unity: 6.6

## Cara Menjalankan

1. Clone repository ini.
2. Buka folder proyek lewat Unity Hub dengan versi Unity yang sama.
3. Buka scene utama: `Assets/Scenes/` _(isi nama scene)_.
4. Tekan **Play**.

---

## Kontrol

| Tombol | Aksi |
|---|---|
| `A` / `←` | Pindah lane ke kiri |
| `D` / `→` | Pindah lane ke kanan |
| `Space` | Lompat |
| `S` / `Ctrl` | Slide / Roll |
| `Esc` | Pause |
| `H` | Tampilkan panduan (Help) |
| Mouse | Menekan tombol di menu dan UI |

_(Sesuaikan tabel ini dengan kontrol yang benar-benar diimplementasikan.)_

---

## Pemenuhan Persyaratan Minimum

| Persyaratan | Implementasi |
|---|---|
| Objek 3D (min. 5 aset berbeda) | Bebek, koin, rintangan, chunk track, pohon/bangunan |
| Transformasi | Translasi (pindah lane, track bergerak), rotasi (koin berputar), skala (efek ambil koin) |
| Kamera dan navigasi | Kamera third-person mengikuti pemain |
| Material dan tekstur | Tekstur track dan bangunan, material emisif untuk koin |
| Pencahayaan (min. 2 jenis) | Directional, Point, Spot |
| Animasi | Animasi bebek: lari, lompat, slide, roll |
| Interaksi pengguna (min. 2 jenis) | Keyboard (gerak, lompat, pause) dan mouse (menu/UI) |
| UI informatif | Skor, jumlah koin, kecepatan, menu pause, game over |
| Fitur bantuan | Layar Help berisi daftar kontrol |

## Fitur Bonus

| Fitur | Implementasi |
|---|---|
| Particle System | Debu langkah, kilau koin, efek tabrakan |
| Shader Programming | Shader *curved world* (Shader Graph) yang melengkungkan track ke bawah di horizon |
| Procedural Modeling | _(isi: contoh pembangkitan geometri bangunan/terowongan lewat kode)_ |

_(Perbarui tabel ini sesuai fitur bonus yang benar-benar selesai.)_

---

## Struktur Repository

```
.
├── Assets/            # Aset, script, scene, prefab Unity
├── docs/
│   └── TASK_DISTRIBUTION.md   # Checklist pembagian tugas
└── README.md
```

---

## Sumber Aset

Wajib dicantumkan sesuai ketentuan mata kuliah. Isi setiap aset yang dipakai.

| Aset | Sumber | Lisensi |
|---|---|---|
| _(contoh: model bebek)_ | _(URL)_ | _(contoh: CC0)_ |
| _(contoh: animasi lari)_ | _(contoh: Mixamo)_ | _(isi)_ |

## Penggunaan AI

Sesuai ketentuan, penggunaan AI generatif dicantumkan di sini. Seluruh anggota tim memahami dan dapat menjelaskan kode yang digunakan.

- Alat yang digunakan: _(contoh: Claude)_
- Digunakan untuk: _(contoh: brainstorming ide proyek, perencanaan tugas, bantuan penulisan kode)_

## Referensi

- _(isi tutorial, dokumentasi, atau repository acuan yang dipakai)_