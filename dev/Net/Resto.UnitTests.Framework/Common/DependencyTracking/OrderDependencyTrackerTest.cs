using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.DependencyTracking;
using System.Linq;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    public sealed class TestOrderItem : ModelBase<TestOrderItem>, IDisposable
    {
        #region Dependency Properties
        public static readonly DependencyProperty PriceProperty = Register(m => m.Price, 0m);
        public static readonly DependencyProperty AmountProperty = Register(m => m.Amount, 0m);
        public static readonly DependencyProperty DeletedProperty = Register(m => m.Deleted);

        private static readonly DependencyPropertyKey NamePropertyKey = RegisterReadOnly(m => m.Name);
        public static readonly DependencyProperty NameProperty = NamePropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey ExpensivePropertyKey = RegisterReadOnly(m => m.Expensive);
        public static readonly DependencyProperty ExpensiveProperty = ExpensivePropertyKey.DependencyProperty;
        #endregion

        #region Dependency Tracking
        private static readonly DependenciesTracker<TestOrderItem> tracker;

        static TestOrderItem()
        {
            tracker = new DependenciesTracker<TestOrderItem>();

            tracker.AddDependency(ExpensivePropertyKey,
                                  item => item.Price * item.Amount > 500m,
                                  PriceProperty.CreatePath(), AmountProperty.CreatePath());
        }
        #endregion

        #region Ctor and Disposing
        public TestOrderItem(string name, decimal price, decimal amount)
        {
            Name = name;
            Price = price;
            Amount = amount;

            tracker.Register(this);
        }

        public void Dispose()
        {
            tracker.UnRegister(this);
        }
        #endregion

        #region Props
        public decimal Price
        {
            get { return (decimal)GetValue(PriceProperty); }
            set { SetValue(PriceProperty, value); }
        }

        public decimal Amount
        {
            get { return (decimal)GetValue(AmountProperty); }
            set { SetValue(AmountProperty, value); }
        }

        public bool Deleted
        {
            get { return (bool)GetValue(DeletedProperty); }
            set { SetValue(DeletedProperty, value); }
        }

        public string Name
        {
            get { return (string)GetValue(NameProperty); }
            private set { SetValue(NamePropertyKey, value); }
        }

        public bool Expensive
        {
            get { return (bool)GetValue(ExpensiveProperty); }
        }
        #endregion
    }

    public sealed class TestIncreaseDiscountInfo : ModelBase<TestIncreaseDiscountInfo>
    {
        #region Dependency Properties
        public static readonly DependencyProperty IncreaseProperty = Register(m => m.Increase);
        public static readonly DependencyProperty DiscountProperty = Register(m => m.Discount);
        #endregion

        #region Props
        public decimal Increase
        {
            get { return (decimal)GetValue(IncreaseProperty); }
            set { SetValue(IncreaseProperty, value); }
        }

        public decimal Discount
        {
            get { return (decimal)GetValue(DiscountProperty); }
            set { SetValue(DiscountProperty, value); }
        }
        #endregion

        #region Methods
        public decimal ApplyTo(decimal cost)
        {
            var increaseFactor = Increase / 100m + 1m;
            var discountFactor = 1m - Discount / 100m;

            return cost * increaseFactor * discountFactor;
        }
        #endregion
    }

    public sealed class TestOrder : ModelBase<TestOrder>, IDisposable
    {
        #region Dependency Properties
        private static readonly DependencyPropertyKey CostPropertyKey = RegisterReadOnly(m => m.Cost);
        public static readonly DependencyProperty CostProperty = CostPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey FinalCostPropertyKey = RegisterReadOnly(m => m.FinalCost);
        public static readonly DependencyProperty FinalCostProperty = FinalCostPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey ItemsCountPropertyKey = RegisterReadOnly(m => m.ItemsCount);
        public static readonly DependencyProperty ItemsCountProperty = ItemsCountPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey IsEmptyPropertyKey = RegisterReadOnly(m => m.IsEmpty);
        public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;

        private static readonly DependencyPropertyKey ItemsStringReprPropertyKey = RegisterReadOnly(m => m.ItemsStringRepr, string.Empty);
        public static readonly DependencyProperty ItemsStringReprProperty = ItemsStringReprPropertyKey.DependencyProperty;
        #endregion

        #region Dependency Tracking
        private static readonly DependenciesTracker<TestOrder> tracker;

        static TestOrder()
        {
            tracker = new DependenciesTracker<TestOrder>();

            // Путь к коллекции элементов заказа
            var orderItemsPath = ObjectPath.Create<TestOrder>(m => m.items);

            // Пути к свойствам элемента заказа
            var orderItemPricePath = orderItemsPath.Combine(TestOrderItem.PriceProperty);
            var orderItemAmountPath = orderItemsPath.Combine(TestOrderItem.AmountProperty);
            var orderItemDeletedPath = orderItemsPath.Combine(TestOrderItem.DeletedProperty);

            // Путь к скидке и надбавке
            var increaseDiscountObjectPath = ObjectPath.Create<TestOrder>(m => m.increaseDiscountInfo);
            var increasePath = increaseDiscountObjectPath.Combine(TestIncreaseDiscountInfo.IncreaseProperty);
            var discountPath = increaseDiscountObjectPath.Combine(TestIncreaseDiscountInfo.DiscountProperty);
            var increaseAndDiscountPath = increasePath.Merge(discountPath);

            // Вычисление стоимости заказа
            tracker.AddDependency(CostPropertyKey,
                                  order => order.Items.Where(item => !item.Deleted).Sum(item => item.Price * item.Amount), 
                                  orderItemDeletedPath, orderItemPricePath, orderItemAmountPath);

            // Вычисление стоимости заказа со скидкой и надбавкой
            tracker.AddDependency(FinalCostPropertyKey,
                                  order => order.IncreaseDiscountInfo.ApplyTo(order.Cost),
                                  CostProperty.CreatePath(), increaseAndDiscountPath);

            // Вычисление количества элементов (как удалённых, так и не удалённых) в заказе
            tracker.AddDependency(ItemsCountPropertyKey, order => order.Items.Count, orderItemsPath);

            // Вычисление IsEmpty
            tracker.AddDependency(IsEmptyPropertyKey, order => order.ItemsCount == 0, ItemsCountProperty.CreatePath());

            // Вычисление текстового представления содержимого заказа
            tracker.AddDependency(ItemsStringReprPropertyKey,
                                  order => string.Join(", ", order.Items
                                      .Where(item => !item.Deleted)
                                      .Select(item => string.Format(CultureInfo.InvariantCulture, "{0} x {1}", item.Amount, item.Name))
                                      .ToArray()),
                                  orderItemDeletedPath, orderItemAmountPath);
        }
        #endregion

        #region Fields
        private readonly ObservableCollection<TestOrderItem> items = new ObservableCollection<TestOrderItem>();
        private readonly TestIncreaseDiscountInfo increaseDiscountInfo = new TestIncreaseDiscountInfo();
        #endregion

        #region Ctor and Disposing
        public void Dispose()
        {
            tracker.UnRegister(this);
        }
        #endregion

        #region Props
        public ObservableCollection<TestOrderItem> Items
        {
            get { return items; }
        }

        public TestIncreaseDiscountInfo IncreaseDiscountInfo
        {
            get { return increaseDiscountInfo; }
        }

        public decimal Cost
        {
            get { return (decimal)GetValue(CostProperty); }
        }

        public decimal FinalCost
        {
            get { return (decimal)GetValue(FinalCostProperty); }
        }

        public int ItemsCount
        {
            get { return (int)GetValue(ItemsCountProperty); }
        }

        public bool IsEmpty
        {
            get { return (bool)GetValue(IsEmptyProperty); }
        }

        public string ItemsStringRepr
        {
            get { return (string)GetValue(ItemsStringReprProperty); }
        }
        #endregion

        #region Methods
        public void Update([NotNull] IEnumerable<TestOrderItem> orderItems)
        {
            var registered = tracker.IsRegistered(this);

            using (tracker.WithoutTrackingOf(this))
            {
                Items.Clear();

                foreach (var orderItem in orderItems)
                {
                    Items.Add(orderItem);
                }
            }

            if (!registered)
                tracker.Register(this);
        }

        public void DoubleItems()
        {
            using (tracker.WithoutTrackingOf(this))
            {
                foreach (var orderItem in Items.Where(i => !i.Deleted))
                {
                    orderItem.Amount *= 2m;
                }
            }
        }
        #endregion
    }

    [TestClass]
    public sealed class OrderDependencyTrackerTest
    {
        [TestMethod]
        public void OrderItemTest()
        {
            var item = new TestOrderItem("Coffee", 50m, 1m);

            Assert.IsFalse(item.Expensive);

            item.Price = 640m;
            Assert.IsTrue(item.Expensive);

            item.Amount = 0.5m;
            Assert.IsFalse(item.Expensive);

            item.Price = 70m;
            Assert.IsFalse(item.Expensive);

            item.Amount = 25m;
            Assert.IsTrue(item.Expensive);
        }

        [TestMethod]
        public void OrderTest()
        {
            var coffee = new TestOrderItem("Coffee", 50m, 1m);
            var iceCream = new TestOrderItem("Popsicle", 30m, 3m);
            var chocolate = new TestOrderItem("Mars", 25m, 5m);

            var order = new TestOrder();


            order.Update(new [] {coffee, iceCream, chocolate});
            Assert.AreEqual(265m, order.Cost);
            Assert.AreEqual(265m, order.FinalCost);
            Assert.AreEqual(3, order.ItemsCount);
            Assert.IsFalse(order.IsEmpty);
            Assert.AreEqual("1 x Coffee, 3 x Popsicle, 5 x Mars", order.ItemsStringRepr);


            order.DoubleItems();
            Assert.AreEqual(530m, order.Cost);
            Assert.AreEqual(530m, order.FinalCost);
            Assert.AreEqual(3, order.ItemsCount);
            Assert.IsFalse(order.IsEmpty);
            Assert.AreEqual("2 x Coffee, 6 x Popsicle, 10 x Mars", order.ItemsStringRepr);


            order.IncreaseDiscountInfo.Discount = 10m;
            Assert.AreEqual(530m, order.Cost);
            Assert.AreEqual(477m, order.FinalCost);


            iceCream.Deleted = true;
            Assert.AreEqual(350m, order.Cost);
            Assert.AreEqual(315m, order.FinalCost);
            Assert.AreEqual(3, order.ItemsCount);
            Assert.IsFalse(order.IsEmpty);
            Assert.AreEqual("2 x Coffee, 10 x Mars", order.ItemsStringRepr);


            order.IncreaseDiscountInfo.Increase = 20m;
            Assert.AreEqual(350m, order.Cost);
            Assert.AreEqual(378m, order.FinalCost);


            coffee.Price = 100m;
            Assert.AreEqual(450m, order.Cost);
            Assert.AreEqual(486m, order.FinalCost);


            order.Items.Clear();
            Assert.AreEqual(0m, order.Cost);
            Assert.AreEqual(0m, order.FinalCost);
            Assert.AreEqual(0, order.ItemsCount);
            Assert.IsTrue(order.IsEmpty);
            Assert.AreEqual("", order.ItemsStringRepr);
        }
    }
}
