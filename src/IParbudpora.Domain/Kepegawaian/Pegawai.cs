using IParbudpora.Domain.Common.Base;

namespace IParbudpora.Domain.Kepegawaian;

public sealed class Pegawai:AggregateRoot<Guid>
{
    private Pegawai() { }
    public string Nama { get; private set; } = string.Empty;
    public Nip? Nip { get; private set; }
    public int? JabatanId { get; private set; }
    // return new Pegawai();
}