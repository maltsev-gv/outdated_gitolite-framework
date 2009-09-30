namespace System.Collections.Generic
{
    public interface IClonebleDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICloneable
    {
        IClonebleDictionary<TKey, TValue> CloneTyped();
    }

    public interface IClonebleList<T> : IList<T>, ICloneable
    {
    }
}