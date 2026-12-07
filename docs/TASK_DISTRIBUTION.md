# Pembagian Tugas (Task Distribution)

Proyek: **Duck Runner** (Unity 3D, C#)
Pola kerja: **berurutan**. Dev A mengerjakan gameplay dengan objek placeholder, lalu menyerahkan ke Dev B untuk visual dan UI.

| Peran | Nama | Fokus |
|---|---|---|
| Dev A | Fathiya Nayla Husna Wibowo | Gameplay dan logika C# |
| Dev B | Jeihan Shawmy Prasety | Visual, shader, partikel, UI |

Centang `[x]` jika tugas selesai.

---

## Fase 1: Gameplay dengan placeholder (Hari 1-6) — Dev A

### Setup
- [x] Buat proyek Unity (URP) dan repository Git
- [x] Buat struktur folder `Assets/` dan branch masing-masing

### Gerak pemain
- [ ] Gerak pindah 3 lane (kiri/kanan)
- [ ] Lompat
- [ ] Slide
- [ ] Roll
- [ ] Kamera third-person mengikuti pemain

### Track
- [ ] Script `TrackSpawner` (spawn chunk di depan, daur ulang yang di belakang)
- [ ] Object pooling untuk chunk
- [ ] Chunk placeholder (minimal 3 varian)
- [ ] Peningkatan kecepatan bertahap

### Rintangan dan koin
- [ ] Spawn rintangan di lane acak
- [ ] Spawn koin
- [ ] Deteksi tabrakan rintangan
- [ ] Pengumpulan koin

### Alur game
- [ ] Skor dan penghitung koin
- [ ] Game over
- [ ] Restart
- [ ] Event untuk dipakai Dev B: `OnJump`, `OnSlide`, `OnCoinCollected`, `OnCrash`

### Persiapan serah terima (Hari 6)
- [ ] Semua objek dibuat sebagai prefab bernama jelas (`Duck`, `Coin`, `Obstacle_*`, `TrackChunk_*`)
- [ ] Model dipisah sebagai child dari objek ber-script
- [ ] Tulis catatan singkat: daftar script dan parameter di Inspector
- [ ] Merge ke `main` dan beri tahu Dev B

---

## Fase 2: Visual, UI, dan bonus (Hari 7-12) — Dev B

### Aset dan bebek
- [ ] Cek model bebek beranimasi (disarankan sudah dicek sejak Hari 1)
- [ ] Ganti placeholder bebek dengan model bebek
- [ ] Animator: lari, lompat, slide, roll
- [ ] Ganti placeholder koin, rintangan, dan chunk track dengan aset asli
- [ ] Catat sumber dan lisensi setiap aset

### Materi dan pencahayaan
- [ ] Material dan tekstur track, bangunan, koin (emisif)
- [ ] Directional light
- [ ] Point light (koin atau lampu)
- [ ] Spot light (terowongan atau power-up)

### Bonus
- [ ] Shader curved-world (Shader Graph)
- [ ] Partikel: debu langkah
- [ ] Partikel: kilau koin
- [ ] Partikel: efek tabrakan
- [ ] Procedural Modeling: geometri dibangkitkan lewat kode (tinggi bangunan atau terowongan)

### UI
- [ ] HUD: skor, koin, kecepatan
- [ ] Menu utama
- [ ] Menu pause
- [ ] Layar game over
- [ ] Layar Help (daftar kontrol)

### Tambahan
- [ ] Tema lingkungan kedua (pergantian warna atau material)

---

## Fase 3: Finalisasi (Hari 13-14) — Berdua

- [ ] Playtest dan perbaikan bug
- [ ] Verifikasi checklist persyaratan minimum (lihat README)
- [ ] Rekam video demonstrasi
- [ ] Susun slide presentasi (15 menit, sesuai format di dokumen tugas)
- [ ] Lengkapi README: sumber aset, penggunaan AI, referensi
- [ ] Build akhir dan push ke GitHub

---

## Risiko yang perlu dipantau

- [ ] Model bebek dengan animasi sudah dipastikan tersedia
- [ ] Shader curved-world berjalan, atau sudah ada rencana cadangan (track datar)
- [ ] Tidak ada fitur tambahan di luar daftar sebelum Hari 11 selesai