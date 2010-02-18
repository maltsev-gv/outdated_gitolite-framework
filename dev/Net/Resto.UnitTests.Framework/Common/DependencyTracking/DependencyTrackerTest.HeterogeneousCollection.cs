using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Resto.Framework.Common;
using Resto.Framework.Common.DependencyTracking;
using Resto.Framework.Common.ObjectPaths;
using System.Linq.Expressions;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    public partial class DependencyTrackerTest
    {
        /// <summary>
        /// Проверить Tracker на коллекции, содержащей разнородные элементы
        /// </summary>
        [TestMethod]
        [Ignore]
        public void DependencyTracker_HeterogeneousCollectionTest()
        {
            new CollectionHolder().Dispose();
        }
    }

    class CollectionHolder : DependencyObject, IDisposable
    {
        private static readonly DependenciesTracker<CollectionHolder> Tracker = new DependenciesTracker<CollectionHolder>();
        public ObservableCollection<CollectionItemA> items = new ObservableCollection<CollectionItemA>(new[] { new CollectionItemA(), new CollectionItemB() });

        internal static readonly DependencyPropertyKey HasDeletedItemPropertyKey = RegisterReadOnly(o => o.HasDeletedItem, false);
        public static readonly DependencyProperty HasDeletedItemProperty = HasDeletedItemPropertyKey.DependencyProperty;

        static CollectionHolder()
        {
            Tracker.AddDependency(HasDeletedItemPropertyKey, x => x.items.Any(y => y.Deleted),
                ObjectPath.Create<CollectionHolder>(x => x.items).Combine(CollectionItemBase.DeletedProperty));
        }

        public bool HasDeletedItem
        {
            get { return (bool)GetValue(HasDeletedItemProperty); }
        }

        public CollectionHolder()
        {
            Tracker.Register(this);
        }

        public void Dispose()
        {
            Tracker.UnRegister(this);
        }

        static DependencyPropertyKey RegisterReadOnly<TProp>(Expression<Func<CollectionHolder, TProp>> expression, TProp defaultValue)
        {
            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(CollectionHolder), new HandleChangesPropertyMetadata(defaultValue));
        }
    }

    // аналог OrderItemModel
    abstract class CollectionItemBase : DependencyObject
    {
        internal static readonly DependencyPropertyKey DeletedPropertyKey = RegisterReadOnly(o => o.Deleted, false);
        public static readonly DependencyProperty DeletedProperty = DeletedPropertyKey.DependencyProperty;

        public bool Deleted
        {
            get { return (bool)GetValue(DeletedProperty); }
        }

        static DependencyPropertyKey RegisterReadOnly<TProp>(Expression<Func<CollectionItemBase, TProp>> expression, TProp defaultValue)
        {
            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(CollectionItemBase), new HandleChangesPropertyMetadata(defaultValue));
        }
    }

    // аналог OrderItemProductModel
    class CollectionItemA : CollectionItemBase { }

    // аналог PetrolOrderItemProductModel
    class CollectionItemB : CollectionItemA { }
}