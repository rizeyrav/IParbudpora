// Folder Abstractions untuk Menyimpan kontrak atau interface yang dibutuhkan Application Layer.
using System.Data.Common;
// merupakan abstraksi koneksi database dari .NET.

namespace IParbudpora.Application.Common.Abstractions;

public interface IDbConnectionFactory{
    // mendukung operasi asynchronous tanpa harus selalu membuat objek Task tambahan.
    ValueTask<DbConnection> CreateConnectionAsync(
        CancellationToken cancellationToken = default 
        //Agar proses pembukaan koneksi dapat dibatalkan ketika request dibatalkan atau dibatasi waktu.
    );
}