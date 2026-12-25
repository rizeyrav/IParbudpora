namespace IParbudpora.Application.Auth;

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() 
        : base("NIP atau Password tidak valid")
    {
        
    }
}