using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Common.ObjectPaths;
using Wintellect.PowerCollections;

namespace Resto.UnitTests.Framework.Common.ObjectPaths
{
    internal sealed class PathsEventTracer
    {
        #region Inner Types
        internal sealed class PathEventData
        {
            #region Fields
            private readonly ObjectPath.Path path;
            private readonly DependencyObject dependencyObject;
            #endregion

            #region Ctor
            public PathEventData([NotNull] ObjectPath.Path path, [NotNull] DependencyObject dependencyObject)
            {
                Assert.IsNotNull(path);
                Assert.IsNotNull(dependencyObject);

                this.path = path;
                this.dependencyObject = dependencyObject;
            }
            #endregion

            #region Props
            public ObjectPath.Path Path
            {
                get { return path; }
            }

            public DependencyObject DependencyObject
            {
                get { return dependencyObject; }
            }
            #endregion

            #region Methods
            public bool Equals(PathEventData other)
            {
                if (ReferenceEquals(null, other))
                    return false;
                if (ReferenceEquals(this, other))
                    return true;
                return Equals(other.path, path) && Equals(other.dependencyObject, dependencyObject);
            }

            public override bool Equals(object obj)
            {
                if (ReferenceEquals(null, obj))
                    return false;
                if (ReferenceEquals(this, obj))
                    return true;
                if (obj.GetType() != typeof(PathEventData))
                    return false;
                return Equals((PathEventData)obj);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return ((path != null ? path.GetHashCode() : 0) * 397) ^ (dependencyObject != null ? dependencyObject.GetHashCode() : 0);
                }
            }
            #endregion
        }
        #endregion

        #region Fields
        private readonly List<PathEventData> log = new List<PathEventData>();
        private readonly MultiDictionary<ObjectPath.Path, DependencyObject> pathToObjects =
            new MultiDictionary<ObjectPath.Path, DependencyObject>(true);
        private readonly MultiDictionary<DependencyObject, ObjectPath.Path> objectToPaths =
            new MultiDictionary<DependencyObject, ObjectPath.Path>(true);
        #endregion

        #region Props
        public List<PathEventData> Log
        {
            get { return log; }
        }

        public MultiDictionary<ObjectPath.Path, DependencyObject> PathToObjects
        {
            get { return pathToObjects; }
        }

        public MultiDictionary<DependencyObject, ObjectPath.Path> ObjectToPaths
        {
            get { return objectToPaths; }
        }
        #endregion

        #region Methods
        public void Subscribe([NotNull] ObjectPath.Path path)
        {
            Assert.IsNotNull(path);

            path.PathDataChanged += PathDataChanged;
        }

        public void UnSubscribe([NotNull] ObjectPath.Path path)
        {
            Assert.IsNotNull(path);

            path.PathDataChanged -= PathDataChanged;
        }

        public void PathDataChanged(ObjectPath.Path path, DependencyObject dependencyObject)
        {
            log.Add(new PathEventData(path, dependencyObject));
            pathToObjects.Add(path, dependencyObject);
            objectToPaths.Add(dependencyObject, path);
        }

        public void Clear()
        {
            log.Clear();
            pathToObjects.Clear();
            objectToPaths.Clear();
        }
        #endregion
    }

    [TestFixture]
    public sealed class ObjectPathsTest
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void PathCreateObservableFor_NullObject_Test()
        {
            var obj = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj.DP1);
            path.CreateObservableFor<PropertyTestModel<int>>(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void PathCreateObservableFor_NotDependencyObject_Test()
        {
            var obj = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj.DP1);
            path.CreateObservableFor("Foo");
        }

        [Test]
        public void PathCreateObservableForTest()
        {
            var obj1 = new PropertyTestModel<int>();
            var obj2 = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj1.DP1);
            var onNextCounter1 = 0;
            DependencyObject notificationObject1 = null;
            var onNextCounter2 = 0;
            DependencyObject notificationObject2 = null;

            var subscription1 = path.CreateObservableFor(obj1).Subscribe(arg => { notificationObject1 = arg; onNextCounter1++; });
            path.CreateObservableFor(obj1).Subscribe(arg => { notificationObject2 = arg; onNextCounter2++; });
            path.StartTrackingChanges(obj2);


            obj2.Property1++;
            Assert.IsNull(notificationObject1);
            Assert.IsNull(notificationObject2);
            Assert.AreEqual(0, onNextCounter1);
            Assert.AreEqual(0, onNextCounter2);

            obj1.Property1++;
            Assert.AreSame(obj1, notificationObject1);
            Assert.AreSame(obj1, notificationObject2);
            Assert.AreEqual(1, onNextCounter1);
            Assert.AreEqual(1, onNextCounter2);
            notificationObject1 = null;
            notificationObject2 = null;

            obj1.Property1++;
            Assert.AreSame(obj1, notificationObject1);
            Assert.AreSame(obj1, notificationObject2);
            Assert.AreEqual(2, onNextCounter1);
            Assert.AreEqual(2, onNextCounter2);
            notificationObject1 = null;
            notificationObject2 = null;

            subscription1.Dispose();

            obj1.Property1++;
            Assert.IsNull(notificationObject1);
            Assert.AreSame(obj1, notificationObject2);
            Assert.AreEqual(2, onNextCounter1);
            Assert.AreEqual(3, onNextCounter2);
            notificationObject2 = null;

            path.CreateObservableFor(obj1).Subscribe(arg => { notificationObject1 = arg; onNextCounter1++; });

            obj1.Property1++;
            Assert.AreSame(obj1, notificationObject1);
            Assert.AreSame(obj1, notificationObject2);
            Assert.AreEqual(3, onNextCounter1);
            Assert.AreEqual(4, onNextCounter2);
        }

        [Test]
        public void DOToDPPathTest()
        {
            var obj1 = new PropertyTestModel<int>();
            var obj2 = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj1.DP1);
            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(obj1);
            path.StartTrackingChanges(obj2);

            obj1.Property1 = 7;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj1, tracer.Log[0].DependencyObject);

            tracer.Clear();
            obj2.Property1 = 4;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj2, tracer.Log[0].DependencyObject);

            tracer.Clear();
            obj2.Property1 = 4;
            Assert.AreEqual(0, tracer.Log.Count);

            obj1.Property1 = 12;
            obj2.Property1 = 0;
            Assert.AreEqual(2, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj1, tracer.Log[0].DependencyObject);
            Assert.AreEqual(path, tracer.Log[1].Path);
            Assert.AreEqual(obj2, tracer.Log[1].DependencyObject);

            tracer.Clear();
            path.StopTrackingChanges(obj1);
            obj1.Property1 = 9;
            Assert.AreEqual(0, tracer.Log.Count);
        }

        [Test]
        public void DOToDOPathTest()
        {
            var root = new ReferenceTestModel<PropertyTestModel<int>>();
            var child = new PropertyTestModel<int>();
            root.Reference1 = child;
            var path = ObjectPath.Create<ReferenceTestModel<PropertyTestModel<int>>>(o => o.Reference1).Combine(child.DP1);
            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(root);

            child.Property1 = 4;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);

            tracer.Clear();
            child.Property1 = 4;
            Assert.AreEqual(0, tracer.Log.Count);

            child.Property1 = 5;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);

            tracer.Clear();
            path.StopTrackingChanges(root);
            child.Property1 = 9;
            Assert.AreEqual(0, tracer.Log.Count);
        }

        [Test]
        public void DOToCollectionPath()
        {
            var obj = new CollectionTestModel<ObservableCollection<int>, int>
                          {
                              Collection1 = new ObservableCollection<int>()
                          };
            var path = ObjectPath.Create<CollectionTestModel<ObservableCollection<int>, int>>(o => o.Collection1);
            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(obj);

            obj.Collection1.Add(1);
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj, tracer.Log[0].DependencyObject);

            tracer.Clear();
            obj.Collection1.Clear();
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj, tracer.Log[0].DependencyObject);

            tracer.Clear();
            obj.Collection1.Add(1);
            obj.Collection1.Add(2);
            obj.Collection1.Move(1, 0);

            Assert.AreEqual(3, tracer.Log.Count);
            Assert.IsTrue(tracer.Log.Distinct().Count() == 1);
        }

        [Test]
        public void RecursiveRegistrationTest()
        {
            var obj = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj.DP1);
            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(obj);
            path.StartTrackingChanges(obj);

            obj.Property1 = 7;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj, tracer.Log[0].DependencyObject);

            tracer.Clear();
            obj.Property1 = 7;
            Assert.AreEqual(0, tracer.Log.Count);

            obj.Property1 = 12;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj, tracer.Log[0].DependencyObject);

            tracer.Clear();
            path.StopTrackingChanges(obj);
            obj.Property1 = 9;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.AreEqual(obj, tracer.Log[0].DependencyObject);

            tracer.Clear();
            path.StopTrackingChanges(obj);
            obj.Property1 = 6;
            Assert.AreEqual(0, tracer.Log.Count);
        }

        [Test]
        public void ChainPathTest()
        {
            var root = new CollectionTestModel<ObservableCollection<PropertyTestModel<int>>, PropertyTestModel<int>>
                           {
                               Collection1 = new ObservableCollection<PropertyTestModel<int>>()
                           };
            var child1 = new PropertyTestModel<int>();
            var child2 = new PropertyTestModel<int>();

            var path = ObjectPath
                .Create<CollectionTestModel<ObservableCollection<PropertyTestModel<int>>, PropertyTestModel<int>>>(o => o.Collection1)
                .Combine(child1.DP1);

            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);
            path.StartTrackingChanges(root);

            root.Collection1.Add(child1);
            root.Collection1.Add(child2);
            Assert.AreEqual(2, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.IsTrue(tracer.Log.Distinct().Count() == 1);

            tracer.Clear();
            child1.Property1 = 1;
            child1.Property1 = 2;
            child2.Property1 = 2;
            Assert.AreEqual(3, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(path, tracer.Log[0].Path);
            Assert.IsTrue(tracer.Log.Distinct().Count() == 1);
        }

        [Test]
        public void PathCompositionTest()
        {
            var obj = new PropertyTestModel<int>();
            var path = ObjectPath.Create(obj.DP1).Merge(ObjectPath.Create(obj.DP2));
            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(obj);

            obj.Property1 = 1;
            obj.Property2 = 1;
            Assert.AreEqual(2, tracer.Log.Count);
            Assert.IsTrue(tracer.Log.Distinct().Count() == 1);

            tracer.Clear();
            path.StopTrackingChanges(obj);
            obj.Property1 = 2;
            obj.Property2 = 2;
            Assert.AreEqual(0, tracer.Log.Count);
        }

        [Test]
        public void ReferenceToSameObjectTest()
        {
            var root1 = new ReferenceTestModel<PropertyTestModel<int>>();
            var root2 = new ReferenceTestModel<PropertyTestModel<int>>();
            var child = new PropertyTestModel<int>();
            root1.Reference1 = child;
            root1.Reference2 = child;
            root2.Reference1 = child;

            var ref1PropPath = ObjectPath
                .Create<ReferenceTestModel<PropertyTestModel<int>>>(o => o.Reference1)
                .Combine(child.DP1);
            var ref2PropPath = ObjectPath
                .Create<ReferenceTestModel<PropertyTestModel<int>>>(o => o.Reference2)
                .Combine(child.DP1);
            var composedPath = ref1PropPath.Merge(ref2PropPath);

            var ref1PropPathTracer = new PathsEventTracer();
            var ref2PropPathTracer = new PathsEventTracer();
            var composedPathTracer = new PathsEventTracer();

            ref1PropPathTracer.Subscribe(ref1PropPath);
            ref2PropPathTracer.Subscribe(ref2PropPath);
            composedPathTracer.Subscribe(composedPath);

            ref1PropPath.StartTrackingChanges(root1);
            ref2PropPath.StartTrackingChanges(root1);
            composedPath.StartTrackingChanges(root1);
            ref1PropPath.StartTrackingChanges(root2);

            child.Property1 = 1;

            Assert.AreEqual(1, ref1PropPathTracer.ObjectToPaths[root1].Count);
            Assert.AreEqual(1, ref1PropPathTracer.ObjectToPaths[root2].Count);
            Assert.AreEqual(1, ref2PropPathTracer.ObjectToPaths[root1].Count);
            Assert.AreEqual(2, composedPathTracer.ObjectToPaths[root1].Count);
        }

        [Test]
        public void TreePathTest()
        {
            var root = new PropertyTestModel<PropertyTestModel<int>>();
            var child = new PropertyTestModel<int>();

            var objToRefPath = ObjectPath.Create(root.DP1);
            var treePath = objToRefPath.Combine(child.DP1).Merge(objToRefPath.Combine(child.DP2));

            var tracer = new PathsEventTracer();
            tracer.Subscribe(treePath);

            treePath.StartTrackingChanges(root);


            child.Property1 = 1;
            Assert.AreEqual(0, tracer.Log.Count);

            root.Property1 = child;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(treePath, tracer.Log[0].Path);
            tracer.Clear();

            child.Property2 = 4;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(treePath, tracer.Log[0].Path);
            tracer.Clear();

            child.Property1 = 9;
            child.Property2 = 0;
            Assert.AreEqual(2, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(treePath, tracer.Log[0].Path);
            Assert.IsTrue(tracer.Log.Distinct().Count() == 1);
            tracer.Clear();

            root.Property1 = null;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root, tracer.Log[0].DependencyObject);
            Assert.AreEqual(treePath, tracer.Log[0].Path);
            tracer.Clear();

            child.Property1 = -8;
            Assert.AreEqual(0, tracer.Log.Count);
        }

        [Test]
        public void DuplicatesInCollectionTest()
        {
            var collItem = new PropertyTestModel<int>();
            var root1 = new CollectionTestModel<ObservableCollection<PropertyTestModel<int>>, PropertyTestModel<int>>();
            var root2 = new CollectionTestModel<ObservableCollection<PropertyTestModel<int>>, PropertyTestModel<int>>();

            root1.Collection1 = new ObservableCollection<PropertyTestModel<int>>();
            root2.Collection1 = new ObservableCollection<PropertyTestModel<int>>();

            var path = ObjectPath
                .Create<CollectionTestModel<ObservableCollection<PropertyTestModel<int>>, PropertyTestModel<int>>>(o => o.Collection1)
                .Combine(collItem.DP1);

            var tracer = new PathsEventTracer();
            tracer.Subscribe(path);

            path.StartTrackingChanges(root1);
            path.StartTrackingChanges(root2);


            root1.Collection1.Add(collItem);
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root1, tracer.Log[0].DependencyObject);
            tracer.Clear();

            collItem.Property1++;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root1, tracer.Log[0].DependencyObject);
            tracer.Clear();

            root1.Collection1.Add(new PropertyTestModel<int>());
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root1, tracer.Log[0].DependencyObject);
            tracer.Clear();

            root1.Collection1.Add(collItem);
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root1, tracer.Log[0].DependencyObject);
            tracer.Clear();

            collItem.Property1++;
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root1, tracer.Log[0].DependencyObject);
            tracer.Clear();

            root2.Collection1.Add(collItem);
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(root2, tracer.Log[0].DependencyObject);
            tracer.Clear();

            collItem.Property1++;
            Assert.AreEqual(2, tracer.Log.Count);
            CollectionAssert.AreEquivalent(new [] {root1, root2}, tracer.PathToObjects[path].ToList());
        }

        #region Bugs RMS-17024, RMS-18402
        internal sealed class Item : ModelBase<Item>
        {
            public static readonly DependencyProperty OrderProperty = Register(m => m.Order);

            public Order Order
            {
                get { return (Order)GetValue(OrderProperty); }
                set { SetValue(OrderProperty, value); }
            }

            public string Name;

            public override string ToString()
            {
                return Name;
            }
        }

        internal sealed class Order : ModelBase<Order>
        {
            public static readonly DependencyProperty TableProperty = Register(m => m.Table);

            public Table Table
            {
                get { return (Table)GetValue(TableProperty); }
                set { SetValue(TableProperty, value); }
            }

            public readonly ObservableCollection<Table> Tables = new ObservableCollection<Table>();

            public string Name;

            public override string ToString()
            {
                return Name;
            }
        }

        internal sealed class Table : ModelBase<Table>
        {
            public static readonly DependencyProperty NumberProperty = Register(m => m.Number);

            public int Number
            {
                get { return (int)GetValue(NumberProperty); }
                set { SetValue(NumberProperty, value); }
            }

            public string Name;

            public override string ToString()
            {
                return Name;
            }
        }

        [Test]
        public void ReverseTreeObjectGraphTest1()
        {
            var path = Item.OrderProperty.CreatePath().Combine(Order.TableProperty).Combine(Table.NumberProperty);
            var objects = new CountingHashSet<DependencyObject>();
            PathDataChangedHandler handler = (path1, dependencyObject) => objects.AddOne(dependencyObject);
            path.PathDataChanged += handler;

            var item1 = new Item { Name = "item 1" };
            var item2 = new Item { Name = "item 2" };
            var order1 = new Order { Name = "order 1" };
            var order2 = new Order { Name = "order 2" };
            var table1 = new Table { Name = "table 1" };
            var table2 = new Table { Name = "table 2" };
            var table3 = new Table { Name = "table 3" };

            path.StartTrackingChanges(item1);
            path.StartTrackingChanges(item2);

            order1.Table = table1;
            item1.Order = order1;
            item2.Order = order1;
            Assert.AreEqual(1, objects.CountOf(item1));
            Assert.AreEqual(1, objects.CountOf(item2));

            order1.Table = table2;
            Assert.AreEqual(2, objects.CountOf(item1));
            Assert.AreEqual(2, objects.CountOf(item2));

            order2.Table = table3;
            item2.Order = order2;
            Assert.AreEqual(2, objects.CountOf(item1));
            Assert.AreEqual(3, objects.CountOf(item2));

            path.StopTrackingChanges(item1);
            path.StopTrackingChanges(item2);

            path.PathDataChanged -= handler;
        }

        [Test]
        public void ReverseTreeObjectGraphTest2()
        {
            var path = Item.OrderProperty.CreatePath().Combine(Order.TableProperty).Combine(Table.NumberProperty);
            var objects = new CountingHashSet<DependencyObject>();
            PathDataChangedHandler handler = (path1, dependencyObject) => objects.AddOne(dependencyObject);
            path.PathDataChanged += handler;

            var item1 = new Item { Name = "item 1" };
            var item2 = new Item { Name = "item 2" };
            var order1 = new Order { Name = "order 1" };
            var order2 = new Order { Name = "order 2" };
            var table1 = new Table { Name = "table 1" };
            var table2 = new Table { Name = "table 2" };
            var table3 = new Table { Name = "table 3" };

            path.StartTrackingChanges(item1);
            path.StartTrackingChanges(item2);

            order1.Table = table1;
            item1.Order = order1;
            item2.Order = order1;
            Assert.AreEqual(1, objects.CountOf(item1));
            Assert.AreEqual(1, objects.CountOf(item2));

            order1.Table = null;
            order1.Table = table2;
            Assert.AreEqual(3, objects.CountOf(item1));
            Assert.AreEqual(3, objects.CountOf(item2));

            order2.Table = table3;
            item2.Order = order2;
            Assert.AreEqual(3, objects.CountOf(item1));
            Assert.AreEqual(4, objects.CountOf(item2));

            path.StopTrackingChanges(item1);
            path.StopTrackingChanges(item2);

            path.PathDataChanged -= handler;
        }

        [Test]
        public void ReverseTreeObjectGraphTest3()
        {
            var path = Item.OrderProperty.CreatePath().Combine((Order sec) => sec.Tables).Combine(Table.NumberProperty);
            var objects = new CountingHashSet<DependencyObject>();
            PathDataChangedHandler handler = (path1, dependencyObject) => objects.AddOne(dependencyObject);
            path.PathDataChanged += handler;

            var item1 = new Item { Name = "item 1" };
            var item2 = new Item { Name = "item 2" };
            var order1 = new Order { Name = "order 1" };
            var order2 = new Order { Name = "order 2" };
            var table1 = new Table { Name = "table 1" };
            var table2 = new Table { Name = "table 2" };
            var table3 = new Table { Name = "table 3" };

            path.StartTrackingChanges(item1);
            path.StartTrackingChanges(item2);

            order1.Tables.Add(table1);
            item1.Order = order1;
            item2.Order = order1;
            Assert.AreEqual(1, objects.CountOf(item1));
            Assert.AreEqual(1, objects.CountOf(item2));

            order1.Tables[0] = table2;
            Assert.AreEqual(2, objects.CountOf(item1));
            Assert.AreEqual(2, objects.CountOf(item2));

            order2.Tables.Add(table3);
            item2.Order = order2;
            Assert.AreEqual(2, objects.CountOf(item1));
            Assert.AreEqual(3, objects.CountOf(item2));

            path.StopTrackingChanges(item1);
            path.StopTrackingChanges(item2);

            path.PathDataChanged -= handler;
        }

        [Test]
        public void ReverseTreeObjectGraphTest4()
        {
            var path = Item.OrderProperty.CreatePath().Combine((Order sec) => sec.Tables).Combine(Table.NumberProperty);
            var objects = new CountingHashSet<DependencyObject>();
            PathDataChangedHandler handler = (path1, dependencyObject) => objects.AddOne(dependencyObject);
            path.PathDataChanged += handler;

            var item1 = new Item { Name = "item 1" };
            var item2 = new Item { Name = "item 2" };
            var order1 = new Order { Name = "order 1" };
            var order2 = new Order { Name = "order 2" };
            var table1 = new Table { Name = "table 1" };
            var table2 = new Table { Name = "table 2" };
            var table3 = new Table { Name = "table 3" };

            path.StartTrackingChanges(item1);
            path.StartTrackingChanges(item2);

            order1.Tables.Add(table1);
            item1.Order = order1;
            item2.Order = order1;
            Assert.AreEqual(1, objects.CountOf(item1));
            Assert.AreEqual(1, objects.CountOf(item2));

            order1.Tables.Clear();
            order1.Tables.Add(table2);
            Assert.AreEqual(3, objects.CountOf(item1));
            Assert.AreEqual(3, objects.CountOf(item2));

            order2.Tables.Add(table3);
            item2.Order = order2;
            Assert.AreEqual(3, objects.CountOf(item1));
            Assert.AreEqual(4, objects.CountOf(item2));

            path.StopTrackingChanges(item1);
            path.StopTrackingChanges(item2);

            path.PathDataChanged -= handler;
        }
        #endregion

        #region Bug RMS-18653
        private sealed class Child : ModelBase<Child>
        {
            public static readonly DependencyProperty ValueProperty = Register(m => m.Value);

            public int Value
            {
                get { return (int)GetValue(ValueProperty); }
                set { SetValue(ValueProperty, value); }
            }
        }

        private sealed class Parent : ModelBase<Parent>
        {
            public static readonly DependencyProperty ChildProperty = Register(m => m.Child);

            public static readonly ObjectPath.LinearPath PathToChild = ChildProperty.CreatePath();
            public static readonly ObjectPath.Path PathToChildValue = PathToChild.Combine(Child.ValueProperty);

            public Child Child
            {
                get { return (Child)GetValue(ChildProperty); }
                set { SetValue(ChildProperty, value); }
            }
        }

        [Test]
        public void PathContinuationTest1()
        {
            var parent = new Parent();

            Parent.PathToChildValue.StartTrackingChanges(parent);
            Parent.PathToChild.StartTrackingChanges(parent);

            parent.Child = new Child();

            Parent.PathToChild.StopTrackingChanges(parent);
            Parent.PathToChildValue.StopTrackingChanges(parent);
        }

        [Test]
        public void PathContinuationTest2()
        {
            var parent = new Parent();

            var tracer = new PathsEventTracer();
            tracer.Subscribe(Parent.PathToChild);
            tracer.Subscribe(Parent.PathToChildValue);

            Parent.PathToChildValue.StartTrackingChanges(parent);

            parent.Child = new Child();
            Assert.AreEqual(1, tracer.Log.Count);
            Assert.AreEqual(Parent.PathToChildValue, tracer.Log[0].Path);

            Parent.PathToChildValue.StopTrackingChanges(parent);
        }
        #endregion
    }
}
