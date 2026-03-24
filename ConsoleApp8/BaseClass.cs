// BaseClass: A simple base class with one virtual method
public class BaseClass
{
    // Virtual method that can be overridden in derived classes
    // Currently always returns false
    public virtual bool IsValidated()
    {
        return false;
    }
}
