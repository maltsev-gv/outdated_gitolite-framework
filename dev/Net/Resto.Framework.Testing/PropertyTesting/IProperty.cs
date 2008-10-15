namespace Resto.Framework.Testing.PropertyTesting
{
    public interface IProperty
    {
        void SetOldValue();
        void SetNewValue();
        void CheckNewValue();
        void CheckOldValue();
    }
}