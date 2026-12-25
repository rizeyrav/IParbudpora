# Konfigurasi Infrastruktur Login

## Asumsi database

Implementasi login menggunakan struktur berikut:

- `auth."user".id`: integer primary key.
- `auth."user".pegawai_id`: UUID foreign key ke `kepegawaian.pegawai.id`.
- `auth."user".password_hash`: hash password PBKDF2.
- `kepegawaian.pegawai.nip`: varchar(18), unique.
- `auth.user_skema`: relasi many-to-many dengan primary key gabungan `(user_id, skema_id)`.

Repository mengambil user berdasarkan NIP melalui join dengan tabel pegawai, lalu memuat semua `skema_id`.

## Migrasi kepegawaian.pegawai

Tabel pegawai menggunakan `id UUID PRIMARY KEY DEFAULT gen_random_uuid()` dan `nip VARCHAR(18) NOT NULL` dengan unique index. Migration ini membuat tabel pada database baru. Jika tabel sudah ada, migration memvalidasi tipe UUID, primary key `id`, NIP tidak NULL, dan tidak ada NIP duplikat. Migration sengaja gagal jika skema lama memakai ID selain UUID. Migrasikan ID lama beserta seluruh foreign key secara terencana sebelum menjalankannya.

Backup database terlebih dahulu. Jalankan migration:

```bash
psql "$DATABASE_URL" -v ON_ERROR_STOP=1 -f database/migrations/20261225_kepegawaian_pegawai_uuid_nip_unique.sql
```

## Migrasi user_skema

Tabel `auth.user_skema` memakai primary key gabungan `(user_id, skema_id)`. Pola ini memungkinkan satu user memiliki banyak `skema_id` tanpa batas jumlah tetap. Repository memuat seluruh baris relasi tersebut dan API/JWT mengirimkannya sebagai array.

Setelah migration pegawai, jalankan migration berikut:

```bash
psql "$DATABASE_URL" -v ON_ERROR_STOP=1 -f database/migrations/20261225_user_skema_composite_primary_key.sql
```

Migration menghentikan proses jika terdapat `skema_id NULL` atau pasangan `(user_id, skema_id)` duplikat. Bersihkan data tersebut secara terkontrol sebelum menjalankan ulang migration.

Migration menghapus default sequence yang sebelumnya terpasang pada `user_skema.user_id`. Kolom tersebut adalah foreign key ke user, sehingga nilainya harus berasal dari `auth.user.id`, bukan dari sequence tersendiri.

## Environment variables

Jangan menyimpan credential atau signing key di repository. Konfigurasikan environment berikut pada host aplikasi atau secret manager:

```dotenv
ConnectionStrings__DefaultConnection=Host=<db-host>;Port=5432;Database=<database>;Username=<db-user>;Password=<db-password>
Authentication__Jwt__Issuer=IParbudpora
Authentication__Jwt__Audience=IParbudpora.Client
Authentication__Jwt__SigningKey=<random-secret-minimum-32-bytes>
Authentication__Jwt__AccessTokenMinutes=15
```

Generate signing key acak, misalnya dengan `openssl rand -base64 48`. Gunakan secret yang sama pada proses penerbitan dan validasi JWT.

## Format password hash

Verifier menerima format berikut:

```text
pbkdf2-sha256$v1$600000$<salt-base64>$<hash-base64>
```

Hash dibuat dengan PBKDF2-HMAC-SHA256, salt acak 16 byte, dan output 32 byte. Verifikasi memakai perbandingan constant-time.

Contoh pembuatan hash melalui kode aplikasi/utility internal:

```csharp
var passwordHash = Pbkdf2PasswordVerifier.HashPassword("password-baru");
```

Simpan hasil hash ke `auth."user".password_hash` melalui proses administrasi yang aman. Jangan pernah menyimpan atau mencatat password asli.

Nilai `password_hash` lama yang NULL atau bukan format PBKDF2 di database tidak akan lolos verifikasi. Akun tersebut memerlukan reset password atau proses migrasi hash yang terkontrol. Jangan menambahkan fallback plaintext.

## Catatan integrasi

Infrastructure menerbitkan JWT HS256 dengan claim `sub`, `pegawai_id`, dan array `skema`. API masih perlu mengonfigurasi JWT Bearer authentication untuk memvalidasi token pada endpoint yang memerlukan autentikasi. Endpoint login sendiri harus tetap anonymous.
