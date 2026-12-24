using IParbudpora.Domain.Common.Base;

namespace IParbudpora.Domain.Kepegawaian;

public sealed class Jabatan : AggregateRoot<int>
{
    private Jabatan() { }
    public string Nama { get; private set; } = string.Empty;
}