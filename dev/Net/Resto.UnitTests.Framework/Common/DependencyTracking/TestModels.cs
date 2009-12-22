using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Linq.Expressions;
using System.Linq;
using Resto.Framework.Common.DependencyTracking;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    public class TestModel : ModelBase<TestModel>
    {
        public static readonly DependencyProperty BeginProperty = Register(o => o.Begin);

        public int Begin
        {
            get { return (int)GetValue(BeginProperty); }
            set { SetValue(BeginProperty, value); }
        }

        public static readonly DependencyProperty DurationProperty = Register(o => o.Duration);

        public int Duration
        {
            get { return (int)GetValue(DurationProperty); }
            set { SetValue(DurationProperty, value); }
        }

        private static readonly DependencyPropertyKey EndPropertyKey = RegisterReadOnly(o => o.End);
        public static readonly DependencyProperty EndProperty = EndPropertyKey.DependencyProperty;

        public int End
        {
            get { return (int)GetValue(EndProperty); }
            private set { SetValue(EndPropertyKey, value); }
        }

        public DependenciesTracker<TestModel> Tracker { get; private set; }

        public TestModel()
        {
            Tracker = new DependenciesTracker<TestModel>();
            Tracker.AddDependency(EndPropertyKey, m => m.Begin + m.Duration,
                BeginProperty.CreatePath(), DurationProperty.CreatePath());
        }
    }

    public class TestModelWithStaticTracker : ModelBase<TestModelWithStaticTracker>
    {
        public static readonly DependencyProperty BeginProperty = Register(o => o.Begin);

        public int Begin
        {
            get { return (int)GetValue(BeginProperty); }
            set { SetValue(BeginProperty, value); }
        }

        public static readonly DependencyProperty DurationProperty = Register(o => o.Duration);

        public int Duration
        {
            get { return (int)GetValue(DurationProperty); }
            set { SetValue(DurationProperty, value); }
        }

        private static readonly DependencyPropertyKey EndPropertyKey = RegisterReadOnly(o => o.End);
        public static readonly DependencyProperty EndProperty = EndPropertyKey.DependencyProperty;

        public int End
        {
            get { return (int)GetValue(EndProperty); }
            private set { SetValue(EndPropertyKey, value); }
        }

        public static DependenciesTracker<TestModelWithStaticTracker> Tracker { get; private set; }

        static TestModelWithStaticTracker()
        {
            Tracker = new DependenciesTracker<TestModelWithStaticTracker>();
            Tracker.AddDependency(EndPropertyKey, m => m.Begin + m.Duration,
                BeginProperty.CreatePath(), DurationProperty.CreatePath());
        }
    }

    public sealed class DerivedModelSameTracker : TestModel
    {
        private static readonly DependencyPropertyKey BeginStringPropertyKey = RegisterReadOnly(GetPropertyExpression(m => m.BeginString));
        public static readonly DependencyProperty BeginStringProperty = BeginStringPropertyKey.DependencyProperty;

        public string BeginString
        {
            get { return (string)GetValue(BeginStringProperty); }
            private set { SetValue(BeginStringPropertyKey, value); }
        }

        public DerivedModelSameTracker()
        {
            Tracker.AddDependency(BeginStringPropertyKey, m => m.Begin.ToString(), ObjectPath.Create(EndProperty));
        }

        private static Expression<Func<DerivedModelSameTracker, T>> GetPropertyExpression<T>(Expression<Func<DerivedModelSameTracker, T>> propertyExpression)
        {
            return propertyExpression;
        }
    }

    public sealed class DerivedModelOtherTracker : TestModel
    {
        private static readonly DependencyPropertyKey BeginStringPropertyKey = RegisterReadOnly(GetPropertyExpression(m => m.BeginString));
        public static readonly DependencyProperty BeginStringProperty = BeginStringPropertyKey.DependencyProperty;

        public string BeginString
        {
            get { return (string)GetValue(BeginStringProperty); }
            private set { SetValue(BeginStringPropertyKey, value); }
        }

        public DependenciesTracker<DerivedModelOtherTracker> MyTracker { get; private set; }

        public DerivedModelOtherTracker()
        {
            MyTracker = new DependenciesTracker<DerivedModelOtherTracker>();
            MyTracker.AddDependency(BeginStringPropertyKey, m => m.Begin.ToString(), ObjectPath.Create(EndProperty));
        }

        private static Expression<Func<DerivedModelOtherTracker, T>> GetPropertyExpression<T>(Expression<Func<DerivedModelOtherTracker, T>> propertyExpression)
        {
            return propertyExpression;
        }
    }

    public sealed class CascadeDependenciesModel : ModelBase<CascadeDependenciesModel>
    {
        public DependenciesTracker<CascadeDependenciesModel> Tracker { get; private set; }

        public CascadeDependenciesModel()
        {
            Tracker = new DependenciesTracker<CascadeDependenciesModel>();
        }

        public void AddDependenciesDirectOrder()
        {
            Tracker
                .AddDependency(SecondPropertyKey, m => m.First + 1, ObjectPath.Create(FirstProperty))
                .AddDependency(ThirdPropertyKey, m => m.Second + 1, ObjectPath.Create(SecondProperty));
        }

        public void AddDependenciesReverseOrder()
        {
            Tracker
                .AddDependency(ThirdPropertyKey, m => m.Second + 1, ObjectPath.Create(SecondProperty))
                .AddDependency(SecondPropertyKey, m => m.First + 1, ObjectPath.Create(FirstProperty));
        }

        public static readonly DependencyProperty FirstProperty = Register(m => m.First);

        public int First
        {
            get { return (int)GetValue(FirstProperty); }
            set { SetValue(FirstProperty, value); }
        }

        private static readonly DependencyPropertyKey SecondPropertyKey = RegisterReadOnly(m => m.Second);
        public static readonly DependencyProperty SecondProperty = SecondPropertyKey.DependencyProperty;

        public int Second
        {
            get { return (int)GetValue(SecondProperty); }
            private set { SetValue(SecondPropertyKey, value); }
        }

        private static readonly DependencyPropertyKey ThirdPropertyKey = RegisterReadOnly(m => m.Third);
        public static readonly DependencyProperty ThirdProperty = ThirdPropertyKey.DependencyProperty;

        public int Third
        {
            get { return (int)GetValue(ThirdProperty); }
            private set { SetValue(ThirdPropertyKey, value); }
        }
    }

    public sealed class TypeMismatchModel : ModelBase<TypeMismatchModel>
    {
        private DependenciesTracker<TypeMismatchModel> Tracker { get; set; }

        public TypeMismatchModel()
        {
            Tracker = new DependenciesTracker<TypeMismatchModel>();
            Tracker.AddDependency(SecondPropertyKey, m => m.First, ObjectPath.Create(FirstProperty));
        }


        public static readonly DependencyProperty FirstProperty = Register(m => m.First);

        public int First
        {
            get { return (int)GetValue(FirstProperty); }
            set { SetValue(FirstProperty, value); }
        }

        private static readonly DependencyPropertyKey SecondPropertyKey = RegisterReadOnly(m => m.Second);
        public static readonly DependencyProperty SecondProperty = SecondPropertyKey.DependencyProperty;

        public string Second
        {
            get { return (string)GetValue(SecondProperty); }
            private set { SetValue(SecondPropertyKey, value); }
        }
    }

    public sealed class ImplicitTypeConversionModel : ModelBase<ImplicitTypeConversionModel>
    {
        private DependenciesTracker<ImplicitTypeConversionModel> Tracker { get; set; }

        public ImplicitTypeConversionModel()
        {
            Tracker = new DependenciesTracker<ImplicitTypeConversionModel>();
            Tracker.AddDependency(SecondPropertyKey, m => m.First, ObjectPath.Create(FirstProperty));
        }


        public static readonly DependencyProperty FirstProperty = Register(m => m.First);

        public int First
        {
            get { return (int)GetValue(FirstProperty); }
            set { SetValue(FirstProperty, value); }
        }

        private static readonly DependencyPropertyKey SecondPropertyKey = RegisterReadOnly(m => m.Second);
        public static readonly DependencyProperty SecondProperty = SecondPropertyKey.DependencyProperty;

        public double Second
        {
            get { return (double)GetValue(SecondProperty); }
            private set { SetValue(SecondPropertyKey, value); }
        }
    }

    public sealed class NotifyCollectionChangedModel : ModelBase<NotifyCollectionChangedModel>
    {
        public DependenciesTracker<NotifyCollectionChangedModel> Tracker { get; private set; }

        public ObservableCollection<int> Collection { get; private set; }


        public NotifyCollectionChangedModel()
        {
            Collection = new ObservableCollection<int>();

            Tracker = new DependenciesTracker<NotifyCollectionChangedModel>();
            Tracker.AddDependency(CountPropertyKey, m => m.Collection.Count, ObjectPath.Create<NotifyCollectionChangedModel>(m => m.Collection));
        }

        private static readonly DependencyPropertyKey CountPropertyKey = RegisterReadOnly(m => m.Count);
        public static readonly DependencyProperty CountProperty = CountPropertyKey.DependencyProperty;

        public int Count
        {
            get { return (int)GetValue(CountProperty); }
            private set { SetValue(CountPropertyKey, value); }
        }
    }

    public sealed class CollectionOwnerModel : ModelBase<CollectionOwnerModel>
    {
        public DependenciesTracker<CollectionOwnerModel> Tracker { get; private set;}

        public ObservableCollection<CollectionItemModel> Collection { get; private set; }

        private static readonly DependencyPropertyKey SumPropertyKey = RegisterReadOnly(m => m.Sum);
        public static readonly DependencyProperty SumProperty = SumPropertyKey.DependencyProperty;

        public int Sum
        {
            get { return (int)GetValue(SumProperty); }
            private set { SetValue(SumPropertyKey, value); }
        }

        public CollectionOwnerModel()
        {
            Collection = new ObservableCollection<CollectionItemModel>();

            Tracker = new DependenciesTracker<CollectionOwnerModel>();
            Tracker.AddDependency(SumPropertyKey, m => m.Collection.Sum(i => i.Value), 
                ObjectPath.Create<CollectionOwnerModel>(m => m.Collection).Combine(CollectionItemModel.ValueProperty));
        }
    }

    public sealed class CollectionItemModel : ModelBase<CollectionItemModel>
    {
        public static readonly DependencyProperty ValueProperty = Register(m => m.Value);

        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }
    }

    public sealed class ModelWithChild : ModelBase<ModelWithChild>
    {
        public DependenciesTracker<ModelWithChild> Tracker { get; private set; }

        private static readonly DependencyPropertyKey SumPropertyKey = RegisterReadOnly(m => m.Sum);
        public static readonly DependencyProperty SumProperty = SumPropertyKey.DependencyProperty;

        public int Sum
        {
            get { return (int)GetValue(SumProperty); }
            private set { SetValue(SumPropertyKey, value); }
        }

        public readonly CollectionItemModel Child = new CollectionItemModel();

        public ModelWithChild()
        {
            Tracker = new DependenciesTracker<ModelWithChild>();
            Tracker.AddDependency(SumPropertyKey, m => m.Child.Value + m.Child.Value,
                ObjectPath.Create<ModelWithChild>(m => m.Child).Combine(CollectionItemModel.ValueProperty));
        }
    }

    public sealed class EvaluatorFaultBehaviourModel : ModelBase<EvaluatorFaultBehaviourModel>
    {
        public static int Value;
        public static bool RaiseException;

        private static int Evaluator(EvaluatorFaultBehaviourModel o)
        {
            if (RaiseException)
                throw new InvalidOperationException("Exception");

            return Value;
        }

        private static readonly DependencyPropertyKey Prop1PropertyKey =
            RegisterReadOnly(m => m.Prop1);
        public static readonly DependencyProperty Prop1Property = Prop1PropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey Prop2PropertyKey =
            RegisterReadOnly(m => m.Prop2);
        public static readonly DependencyProperty Prop2Property = Prop2PropertyKey.DependencyProperty;

        public int Prop1
        {
            get { return (int)GetValue(Prop1Property); }
            private set { SetValue(Prop1PropertyKey, value); }
        }

        public int Prop2
        {
            get { return (int)GetValue(Prop2Property); }
            private set { SetValue(Prop2PropertyKey, value); }
        }


        public static readonly DependencyProperty Prop1SourceProperty = Register(m => m.Prop1Source);
        public static readonly DependencyProperty Prop2SourceProperty = Register(m => m.Prop2Source);

        public int Prop1Source
        {
            get { return (int)GetValue(Prop1SourceProperty); }
            set { SetValue(Prop1SourceProperty, value); }
        }

        public int Prop2Source
        {
            get { return (int)GetValue(Prop2SourceProperty); }
            set { SetValue(Prop2SourceProperty, value); }
        }


        private static readonly DependenciesTracker<EvaluatorFaultBehaviourModel> tracker;

        static EvaluatorFaultBehaviourModel()
        {
            tracker = new DependenciesTracker<EvaluatorFaultBehaviourModel>();

            tracker.AddDependency<int>(Prop1PropertyKey, Evaluator, false, Prop1SourceProperty.CreatePath());
            tracker.AddDependency(Prop2PropertyKey, Evaluator, 17, Prop2SourceProperty.CreatePath());
        }

        public EvaluatorFaultBehaviourModel()
        {
            tracker.Register(this);
        }
    }
}