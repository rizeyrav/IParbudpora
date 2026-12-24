using IParbudpora.Domain.Common.Exceptions;

namespace IParbudpora.Domain.Kepegawaian;

public sealed record Nip
{
    public string Value { get; }
    private Nip(string value) => Value = value;

    public static Nip Create(string? input)
    {
        var value = input?.Trim() ?? string.Empty;

        if (value.Length != 18 || !value.All(char.IsAsciiDigit))
            throw new DomainException("NIP Harus 18 Digit Angka");
        
        return new Nip(value);
    }
    public override string ToString() => Value;
}