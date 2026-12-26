# API authentication, authorization, dan login throttling

## JWT Bearer

API memvalidasi signature HS256, issuer, audience, lifetime, dan signing key. Claim mapping dinonaktifkan agar nama claim `sub`, `pegawai_id`, dan `skema_id` tetap konsisten. Clock skew maksimum 30 detik.

Konfigurasi menggunakan section `Authentication:Jwt` yang sama dengan token provider Infrastructure. Simpan signing key di secret manager/environment, bukan di repository.

## Authorization berdasarkan skema

Policy dinamis menggunakan format `Skema:<id>`.

Contoh:

```csharp
[Authorize(Policy = "Skema:12")]
[HttpGet("laporan")]
public IActionResult GetLaporan() => Ok();
```

Pengguna harus memiliki JWT valid dan minimal satu claim `skema_id` dengan nilai 12. Satu claim diterbitkan untuk setiap skema user. Endpoint login harus menggunakan `[AllowAnonymous]`.

Jika resource mengambil skema dari route atau query, jangan hanya mengandalkan policy statis. Cocokkan juga ID resource yang diminta dengan claim pengguna untuk mencegah IDOR.

## Rate limiting endpoint login

Endpoint login memakai fixed window per IP: maksimum 10 request per menit, tanpa antrean. Gunakan HTTPS.

Jika aplikasi berjalan di belakang reverse proxy/load balancer, konfigurasi Forwarded Headers hanya untuk proxy yang dipercaya. Jangan menerima X-Forwarded-For dari sembarang client karena client dapat memalsukan IP dan melewati pembatasan.

## Account lockout

Lima kegagalan login untuk NIP yang sama dalam jendela 15 menit menyebabkan lockout selama 15 menit. NIP disimpan sebagai HMAC-SHA256 menggunakan signing key, bukan sebagai cache key plaintext. Login berhasil menghapus penghitung.

State lockout saat ini berada di memory proses. Restart aplikasi menghapus state dan setiap instance memiliki penghitung sendiri. Untuk deployment multi-instance atau autoscaling, pindahkan implementasi `ILoginAttemptService` ke Redis atau distributed cache dengan operasi atomik. Rate limiter IP bawaan juga bersifat per-instance.

Respons lockout menggunakan HTTP 429. Kegagalan kredensial sebelum lockout tetap menggunakan HTTP 401 dengan pesan generik.
