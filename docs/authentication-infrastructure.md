# Infrastruktur autentikasi

## Alur pencarian user

Login menerima NIP dan password. Repository mencari NIP melalui relasi:

`auth."user".pegawai_id = kepegawaian.pegawai.id`

Kemudian repository membaca `password_hash` dan seluruh `skema_id` dari `auth.user_skema`. Query menggunakan parameter NIP dan cancellation token.

## Struktur user_skema

DDL awal menggunakan `user_id` sebagai primary key sekaligus default sequence. Struktur ini tidak sesuai untuk relasi satu user ke banyak skema. Jalankan migration berikut setelah backup database:

```bash
psql "$DATABASE_URL" -v ON_ERROR_STOP=1 -f database/migrations/20261225_user_skema_composite_primary_key.sql
```

Migration akan:
- Menghentikan proses jika terdapat `skema_id NULL` atau pasangan `(user_id, skema_id)` duplikat.
- Menghapus default sequence dari `user_id`, karena nilainya harus berasal dari `auth.user.id`.
- Mengubah primary key menjadi `(user_id, skema_id)`.
- Menghapus sequence lama yang tidak lagi digunakan.
- Membuat index pada `auth.user(pegawai_id)` untuk mempercepat join saat login.

Migration ini tidak mengubah tabel `kepegawaian.pegawai`. Pastikan kolom `id` bertipe UUID, `nip` bertipe varchar(18), dan index unik NIP tersedia seperti pada DDL anda.

## Konfigurasi environment

Jangan simpan connection string atau JWT signing key di Git. Atur konfigurasi berikut pada environment aplikasi atau secret manager:

```dotenv
ConnectionStrings__DefaultConnection=Host=<db-host>;Port=5432;Database=<database>;Username=<db-user>;Password=<db-password>
Authentication__Jwt__Issuer=IParbudpora
Authentication__Jwt__Audience=IParbudpora.Client
Authentication__Jwt__SigningKey=<random-secret-minimum-32-bytes>
Authentication__Jwt__AccessTokenMinutes=15
```

Generate signing key acak, misalnya:

```bash
openssl rand -base64 48
```

Signing key minimal 32 byte. Masa berlaku token dibatasi 5 sampai 120 menit.

## Format password hash

Verifier menerima format:

```text
pbkdf2-sha256$v1$600000$<salt-base64>$<hash-base64>
```

Parameter:
- PBKDF2-HMAC-SHA256.
- Salt acak 16 byte.
- Hash 32 byte.
- Iterasi 600.000.
- Verifikasi menggunakan constant-time comparison.

Buat hash untuk proses pembuatan akun atau reset password melalui:

```csharp
var passwordHash = Pbkdf2PasswordVerifier.HashPassword("password-baru");
```

Simpan hasil hash ke `auth."user".password_hash`. Jangan menyimpan password asli. Hash lama yang NULL atau tidak sesuai format ini memerlukan reset atau migrasi password terkontrol. Tidak ada fallback plaintext.

## Batas implementasi

Infrastructure menerbitkan JWT HS256 dengan claim `sub`, `pegawai_id`, `jti`, dan satu claim `skema_id` untuk setiap skema. API masih perlu mengonfigurasi JWT Bearer authentication untuk memvalidasi token pada endpoint terproteksi. Endpoint login harus tetap anonymous.
