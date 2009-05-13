namespace System.Collections.Generic
{
    public interface IClonebleDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICloneable
    {
    }

    public interface IClonebleList<T> : IList<T>, ICloneable
    {
    }
}