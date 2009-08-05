package resto.licensing;

public class LicenseLimitException extends RuntimeException
{
    public LicenseLimitException(String message)
    {
        super(message);
    }

    public LicenseLimitException(String message, Throwable cause)
    {
        super(message, cause);
    }
}
