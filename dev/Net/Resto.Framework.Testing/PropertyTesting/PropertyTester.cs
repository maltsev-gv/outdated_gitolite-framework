namespace Resto.Framework.Testing.PropertyTesting
{
    public class PropertyTester
    {
        public static void VerifyPropertySet(PropertyList properties)
        {
            properties.ForEach(p => p.SetOldValue());
            properties.ForEach(p => p.SetNewValue());
            properties.ForEach(p => p.CheckNewValue());
            Rand.ShuffleInPlace(properties);
            properties.ForEach(p => p.SetOldValue());
            properties.ForEach(p => p.CheckOldValue());
        }

        public static void VerifyPropertySet(PropertyList properties, ReadOnlyPropertyList readOnlyPropertyGetters)
        {
            properties.ForEach(p => p.SetOldValue());
            readOnlyPropertyGetters.ForEach(p => p.SaveValue());
            properties.ForEach(p => p.SetNewValue());
            properties.ForEach(p => p.CheckNewValue());
            Rand.ShuffleInPlace(properties);
            properties.ForEach(p => p.SetOldValue());
            properties.ForEach(p => p.CheckOldValue());
            readOnlyPropertyGetters.ForEach(p => p.CheckValue());
        }
    }
}