namespace Resto.Framework.Common
{
    public struct Triplet<T1, T2, T3>
    {
        private readonly T1 first;
        private readonly T2 second;
        private readonly T3 third;

        public Triplet(T1 first, T2 second, T3 third)
        {
            this.first = first;
            this.second = second;
            this.third = third;
        }

        public T1 First
        {
            get { return first; }
        }

        public T2 Second
        {
            get { return second; }
        }

        public T3 Third
        {
            get { return third; }
        }
    }
}
