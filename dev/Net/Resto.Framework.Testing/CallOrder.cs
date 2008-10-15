namespace Resto.Framework.Testing
{
    public class CallOrder
    {
        public int Current { get; private set; }
        public CallOrder()
        {
            Reset();
        }
        public void Increment()
        {
            Current++;
        }
        public void Reset()
        {
            Current = -1;
        }
        public static CallOrder operator ++(CallOrder callOrder)
        {
            callOrder.Increment();
            return callOrder;
        }
        public static implicit operator int(CallOrder callOrder)
        {
            return callOrder.Current;
        }
    }
}