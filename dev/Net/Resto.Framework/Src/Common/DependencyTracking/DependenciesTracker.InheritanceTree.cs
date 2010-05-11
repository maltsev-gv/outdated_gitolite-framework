using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    internal static class TypeExtensions
    {
        /// <summary>
        /// Является ли класс <paramref name="type"/> классом <paramref name="otherType"/> или его подклассом.
        /// </summary>
        internal static bool IsSameClassOrSubclassOf([NotNull] this Type type, [NotNull] Type otherType)
        {
            if (type == null)
                throw new ArgumentNullException("type");
            if (otherType == null)
                throw new ArgumentNullException("otherType");

            if (!type.IsClass || !otherType.IsClass)
                return false;

            return type == otherType || type.IsSubclassOf(otherType);
        }
    }

    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        /// <summary>
        /// Дерево наследования
        /// </summary>
        private sealed class InheritanceTree
        {
            #region Inner Types
            /// <summary>
            /// Узел дерева иерархии классов
            /// </summary>
            internal sealed class TypeNode : IEnumerable<TypeNode>
            {
                #region Fields
                private readonly HashSet<TypeNode> children = new HashSet<TypeNode>();

                private readonly Type type;

                private readonly PropertiesDependenciesMapping propertiesDependenciesMapping =
                    new PropertiesDependenciesMapping();
                private readonly HashSet<T> registeredObjects = new HashSet<T>();

                private readonly object wrapper;
                #endregion

                #region Ctor
                internal TypeNode([NotNull] Type type)
                {
                    Debug.Assert(type != null);

                    this.type = type;
                }

                private TypeNode([NotNull] Type type, [NotNull] TypeNode parent, [NotNull] object wrapper)
                    : this(type)
                {
                    Parent = parent;
                    this.wrapper = wrapper;
                }
                #endregion

                #region Props
                /// <summary>
                /// Родитель узла
                /// </summary>
                internal TypeNode Parent { get; private set; }

                /// <summary>
                /// Дочерние узлы
                /// </summary>
                internal IEnumerable<TypeNode> Children
                {
                    get { return children; }
                }

                /// <summary>
                /// Класс, который представляет узел
                /// </summary>
                internal Type Type
                {
                    get { return type; }
                }

                /// <summary>
                /// Зависимости свойств, заданные и переопределённые на уровне иерархии, представляемой узлом
                /// </summary>
                internal PropertiesDependenciesMapping PropsDepsMapping
                {
                    get { return propertiesDependenciesMapping; }
                }

                /// <summary>
                /// Зарегистрированные на этом уровне иерархии объекты
                /// </summary>
                internal HashSet<T> RegisteredObjects
                {
                    get { return registeredObjects; }
                }

                /// <summary>
                /// Является ли узел корневым
                /// </summary>
                internal bool IsRoot
                {
                    get { return Parent == null; }
                }

                /// <summary>
                /// Обёртка над трекером для типа, представялемого узлом. Только для некорневых узлов.
                /// </summary>
                internal IDependenciesTrackerInheritanceWrapper<TDerived> GetWrapper<TDerived>() where TDerived : T
                {
                    Debug.Assert(wrapper != null);
                    Debug.Assert(typeof(TDerived) == type);

                    return (IDependenciesTrackerInheritanceWrapper<TDerived>)wrapper;
                }

                /// <summary>
                /// Предки узла
                /// </summary>
                internal IEnumerable<TypeNode> Ancestors
                {
                    get { return IsRoot ? Enumerable.Empty<TypeNode>() : Parent.WithAncestors; }
                }

                /// <summary>
                /// Узел и его предки
                /// </summary>
                internal IEnumerable<TypeNode> WithAncestors
                {
                    get { return Ancestors.SequenceAddFirst(this); }
                }

                /// <summary>
                /// Потомки узла
                /// </summary>
                internal IEnumerable<TypeNode> Descendants
                {
                    get { return children.Count == 0 ? Enumerable.Empty<TypeNode>() : children.Concat(children.SelectMany(n => n.Descendants)); }
                }
                #endregion

                #region IEnumerable Implementation
                IEnumerator IEnumerable.GetEnumerator()
                {
                    return GetEnumerator();
                }

                /// <summary>
                /// Возвращает узел и его потомков
                /// </summary>
                public IEnumerator<TypeNode> GetEnumerator()
                {
                    return Descendants.SequenceAddFirst(this).GetEnumerator();
                }
                #endregion

                #region Methods
                /// <summary>
                /// Добавляет дочерний узел для класса <paramref name="childType"/> и возвращает добавленный узел
                /// </summary>
                internal TypeNode AddChild([NotNull] Type childType, [NotNull] object childTypeWrapper)
                {
                    Debug.Assert(childType.IsSubclassOf(type));
                    Debug.Assert(children.All(n => !childType.IsSameClassOrSubclassOf(n.type)));

                    var descendants = children.Where(n => n.type.IsSubclassOf(childType)).ToList();
                    children.RemoveWhere(n => n.type.IsSubclassOf(childType));

                    var child = new TypeNode(childType, this, childTypeWrapper);
                    children.Add(child);

                    foreach (var descendant in descendants)
                        descendant.Parent = child;

                    child.children.UnionWith(descendants);

                    return child;
                }
                #endregion
            }
            #endregion

            #region Fields
            private readonly TypeNode root = new TypeNode(typeof(T));
            #endregion

            #region Props
            /// <summary>
            /// Корневой узел
            /// </summary>
            internal TypeNode Root
            {
                get { return root; }
            }
            #endregion

            #region Methods
            #region Tree Manipulation Methods
            /// <summary>
            /// Возвращает существующий узел для класса <typeparamref name="TDerived"/>, наследника класса T
            /// </summary>
            internal TypeNode GetInheritorNodeFor<TDerived>() where TDerived : T
            {
                Debug.Assert(typeof(TDerived) != typeof(T));

                return GetInheritorNodeFor<TDerived>(root.Children);
            }

            /// <summary>
            /// Возвращает существующий узел для класса <typeparamref name="TNodeType"/>
            /// </summary>
            internal TypeNode GetNodeFor<TNodeType>() where TNodeType : T
            {
                return typeof(TNodeType) == typeof(T) ? root : GetInheritorNodeFor<TNodeType>();
            }

            /// <summary>
            /// Возвращает узел для класса, ближайщего к классу объекта <paramref name="obj"/>
            /// </summary>
            internal TypeNode GetNearestNodeForObject([NotNull] T obj)
            {
                Debug.Assert(obj != null);

                return GetNearestNodeForObject(obj, root);
            }

            /// <summary>
            /// Добавляет в дерево узел, представялющий класс <typeparamref name="TDerived"/> и возвращает добавленный узел
            /// </summary>
            internal TypeNode AddNode<TDerived>([NotNull] IDependenciesTrackerInheritanceWrapper<TDerived> wrapper)
                where TDerived : T
            {
                Debug.Assert(wrapper != null);
                Debug.Assert(typeof(TDerived) != typeof(T));
                Debug.Assert(GetInheritorNodeFor<TDerived>() == null);

                return AddNode(wrapper, root);
            }

            /// <summary>
            /// Проверяет, зарегистрирован ли объект <paramref name="obj"/> на всех уровнях иерархии
            /// </summary>
            internal bool IsObjectRegisteredOnAllLevelsOfHierarhy([NotNull] T obj)
            {
                Debug.Assert(obj != null);

                var node = GetNearestNodeForObject(obj);

                return node.WithAncestors.All(n => n.RegisteredObjects.Contains(obj));
            }
            #endregion

            #region Verification
            /// <summary>
            /// Проверяет, можно ли добавить зависимость для свойства <paramref name="dependentProperty"/> на уровне класса <typeparamref name="TNodeType"/>.
            /// В случае неуспешной проверки генерирует исключение.
            /// </summary>
            internal void VerifyCanAddDependency<TNodeType>([NotNull] DependencyPropertyKey dependentProperty) where TNodeType : T
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(typeof(TNodeType) == typeof(T) || GetInheritorNodeFor<TNodeType>() != null);

                var node = GetNodeFor<TNodeType>();

                var conflictNode = 
                    node.WithAncestors
                        .FirstOrDefault(n => n.PropsDepsMapping.ContainsProperty(dependentProperty))
                    ?? node.Descendants
                        .Where(n => n.PropsDepsMapping.ContainsProperty(dependentProperty))
                        .FirstOrDefault(n => n.PropsDepsMapping[dependentProperty].IsDeclaration);

                if (conflictNode != null)
                {
                    var errorTemplate = conflictNode.IsRoot
                                            ? "Dependency for property {0} of class {1} has been already added via tracker for class {2}. Not allowed add dependency for one property twice."
                                            : conflictNode.PropsDepsMapping[dependentProperty].IsDeclaration
                                                  ? "Dependency for property {0} of class {1} has been already added via wrapper for class {2}. Not allowed add dependency for one property twice."
                                                  : "Dependency for property {0} of class {1} has been overriden via wrapper for class {2}. Not allowed add dependency for property with dependency overriden on same or previous levels of hierarchy.";

                    throw new InvalidOperationException(string.Format(errorTemplate,
                        dependentProperty.DependencyProperty.Name, dependentProperty.DependencyProperty.OwnerType, conflictNode.Type));
                }

                VerifyRegisteredObjectsNotExists(node);
            }

            /// <summary>
            /// Проверяет, можно ли переопределить зависимость для свойства <paramref name="dependentProperty"/> на уровне класса <typeparamref name="TDerived"/>.
            /// В случае неуспешной проверки генерирует исключение.
            /// </summary>
            internal void VerifyCanOverrideDependency<TDerived>([NotNull] DependencyPropertyKey dependentProperty) where TDerived : T
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(typeof(TDerived) != typeof(T));
                Debug.Assert(GetInheritorNodeFor<TDerived>() != null);

                var node = GetInheritorNodeFor<TDerived>();

                var conflictNode = node.PropsDepsMapping.ContainsProperty(dependentProperty)
                                       ? node
                                       : node.Descendants
                                             .Where(n => n.PropsDepsMapping.ContainsProperty(dependentProperty))
                                             .FirstOrDefault(n => n.PropsDepsMapping[dependentProperty].IsDeclaration);

                if (conflictNode != null)
                {
                    var errorTemplate = conflictNode.PropsDepsMapping[dependentProperty].IsDeclaration
                                            ? "Dependency for property {0} of class {1} has been added via wrapper for class {2}. Not allowed override dependency for property with dependency added on same or next levels of hierarchy."
                                            : "Dependency for property {0} of class {1} has been already overriden via wrapper for class {2}. Not allowed override dependency for one property on the same level of hierarchy twice.";

                    throw new InvalidOperationException(string.Format(errorTemplate,
                        dependentProperty.DependencyProperty.Name, dependentProperty.DependencyProperty.OwnerType, conflictNode.Type));
                }

                VerifyRegisteredObjectsNotExists(node);
            }

            /// <summary>
            /// Поверяет, существуют ли зарегистрированные объекты на уровне, представляемом узлом <paramref name="node"/> и ниже.
            /// Если существуют — генерируется исключение.
            /// </summary>
            private static void VerifyRegisteredObjectsNotExists([NotNull] TypeNode node)
            {
                Debug.Assert(node != null);

                var conflictNode = node.RegisteredObjects.Count > 0
                                       ? node
                                       : node.Descendants.FirstOrDefault(n => n.RegisteredObjects.Count > 0);

                if (conflictNode != null)
                {
                    throw new InvalidOperationException(string.Format("At the level of class {0} {1} registered object(s) exist(s). Not allowed add or override dependency with existing registered objects on the same or next levels of hierarchy.",
                        conflictNode.Type, conflictNode.RegisteredObjects.Count));
                }
            }

            /// <summary>
            /// Проверяет, можно ли добавить узел для типа <typeparamref name="TDerived"/> в дерево.
            /// В случае неуспешной проверки генерирует исключение.
            /// </summary>
            internal void VerifyCanAddNodeFor<TDerived>() where TDerived : T
            {
                Debug.Assert(typeof(TDerived) != typeof(T));
                Debug.Assert(GetInheritorNodeFor<TDerived>() == null);

                var typesOfRegisteredObjects = root
                    .SelectMany(n => n.RegisteredObjects)
                    .Distinct()
                    .Select(obj => obj.GetType())
                    .Distinct();

                if (!typesOfRegisteredObjects.Any(type => type.IsSameClassOrSubclassOf(typeof(TDerived))))
                    return;
                
                var registeredInstanceType = typesOfRegisteredObjects.First(type => type.IsSameClassOrSubclassOf(typeof(TDerived)));
                var error = 
                    string.Format(
                        "Instance of class '{0}' has been registered. Instances of class '{1}' or its inheritors must be registered after requesting wrapper for class '{1}'.",
                        registeredInstanceType, typeof(TDerived));
                throw new InvalidOperationException(error);
            }

            /// <summary>
            /// Проверяет, можно ли зарегистрировать объект на уровне <typeparamref name="TNodeType"/>.
            /// В случае неуспешной проверки генерирует исключение.
            /// </summary>
            internal void VerifyCanRegisterObjectFor<TNodeType>() where TNodeType : T
            {
                Debug.Assert(typeof(TNodeType) == typeof(T) || GetInheritorNodeFor<TNodeType>() != null);

                if (typeof(TNodeType) == typeof(T))
                    return;

                var node = GetNodeFor<TNodeType>();

                var overridings =
                    from n in node.WithAncestors.Except(root.AsSequence())
                    let pdm = n.PropsDepsMapping
                    from prop in pdm.DependentProperties
                    where pdm[prop].IsOverriding
                    select prop;

                var declarations =
                    from n in node.Ancestors
                    let pdm = n.PropsDepsMapping
                    from prop in pdm.DependentProperties
                    where pdm[prop].IsDeclaration
                    select prop;

                var incompleteDependencies = overridings.Except(declarations);

                if (!incompleteDependencies.Any())
                    return;

                var errorTemplate =
                    "Tracker contains incomplete dependencies (dependencies, wich was overriden, but was not added via 'AddDependency') on level from root type ({0}) to type {1}. Not allowed to register objects on levels with incomplete dependecies. Incomplete dependencies are:"
                    + Environment.NewLine
                    + incompleteDependencies
                          .Select(dpk => string.Format("property {0} of type {1}", dpk.DependencyProperty.Name, dpk.DependencyProperty.OwnerType))
                          .Join(";" + Environment.NewLine)
                    + ".";

                throw new InvalidOperationException(string.Format(errorTemplate, root.Type, typeof(TNodeType)));
            }
            #endregion

            #region Helpers
            private static TypeNode GetInheritorNodeFor<TDerived>([NotNull] IEnumerable<TypeNode> nodes) where TDerived : T
            {
                Debug.Assert(nodes != null);

                if (!nodes.Any())
                    return null;

                return
                    nodes.FirstOrDefault(node => node.Type == typeof(TDerived)) ??
                    GetInheritorNodeFor<TDerived>(nodes.SelectMany(node => node.Children));
            }

            private static TypeNode AddNode<TDerived>([NotNull] IDependenciesTrackerInheritanceWrapper<TDerived> wrapper,
                [NotNull] TypeNode node) where TDerived : T
            {
                Debug.Assert(wrapper != null);
                Debug.Assert(node != null);

                var ancestor = node.Children.SingleOrDefault(n => typeof(TDerived).IsSubclassOf(n.Type));
                return ancestor != null ? AddNode(wrapper, ancestor) : node.AddChild(typeof(TDerived), wrapper);
            }

            private static TypeNode GetNearestNodeForObject([NotNull] T obj, [NotNull] TypeNode node)
            {
                Debug.Assert(obj != null);
                Debug.Assert(node != null);

                var objectType = obj.GetType();
                
                if (objectType == node.Type)
                    return node;

                var childNode = node.Children.SingleOrDefault(n => objectType.IsSameClassOrSubclassOf(n.Type));
                return childNode == null ? node : GetNearestNodeForObject(obj, childNode);
            }
            #endregion
            #endregion
        }
    }
}
