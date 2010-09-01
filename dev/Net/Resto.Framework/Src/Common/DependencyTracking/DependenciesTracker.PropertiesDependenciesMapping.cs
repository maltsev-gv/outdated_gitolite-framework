using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using Resto.Framework.Common.ObjectPaths;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        private sealed class DependentPropertyEvaluator
        {
            #region Fields
            private readonly Func<T, object> evaluator;
            private readonly Func<T, Func<object>, object> overridenEvaluator;
            private readonly InheritanceTree.TypeNode node;
            #endregion

            #region Ctors
            internal DependentPropertyEvaluator([NotNull] Func<T, object> evaluator)
            {
                Debug.Assert(evaluator != null);

                this.evaluator = evaluator;
            }

            internal DependentPropertyEvaluator([NotNull] Func<T, Func<object>, object> overridenEvaluator, [NotNull] InheritanceTree.TypeNode node)
            {
                Debug.Assert(overridenEvaluator != null);
                Debug.Assert(node != null);
                Debug.Assert(!node.IsRoot);

                this.overridenEvaluator = overridenEvaluator;
                this.node = node;
            }
            #endregion

            #region Props
            internal bool IsOverriding
            {
                get { return evaluator == null; }
            }

            internal bool IsDeclaration
            {
                get { return evaluator != null; }
            }
            #endregion

            #region Methods
            internal void RecalculatePropertyValue([NotNull] DependencyPropertyKey dependentProperty, [NotNull] T dependencyObject)
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(dependencyObject != null);

                if (IsDeclaration)
                    DeclarationRecalculatePropertyValue(dependentProperty, dependencyObject);
                else
                    OverridenRecalculatePropertyValue(dependentProperty, dependencyObject);
            }

            private void DeclarationRecalculatePropertyValue([NotNull] DependencyPropertyKey dependentProperty, [NotNull] T dependencyObject)
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(dependencyObject != null);
                Debug.Assert(evaluator != null);

                dependencyObject.SetValue(dependentProperty, evaluator(dependencyObject));
            }

            private void OverridenRecalculatePropertyValue([NotNull] DependencyPropertyKey dependentProperty, [NotNull] T dependencyObject)
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(dependencyObject != null);
                Debug.Assert(node != null);
                Debug.Assert(!node.IsRoot);
                Debug.Assert(overridenEvaluator != null);

                dependencyObject.SetValue(dependentProperty, overridenEvaluator(dependencyObject, () => GetBaseEvaluator(dependentProperty, node)(dependencyObject)));
            }

            private static Func<T, object> GetBaseEvaluator([NotNull] DependencyPropertyKey dependentProperty, [NotNull] InheritanceTree.TypeNode node)
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(node != null);
                Debug.Assert(!node.IsRoot);

                var ancestor = node.Ancestors.First(n => n.PropsDepsMapping.ContainsProperty(dependentProperty));

                var propertyEvaluator = ancestor.PropsDepsMapping[dependentProperty];
                if (propertyEvaluator.IsDeclaration)
                    return propertyEvaluator.evaluator;

                return obj => propertyEvaluator.overridenEvaluator(obj, () => GetBaseEvaluator(dependentProperty, ancestor)(obj));
            }
            #endregion
        }

        private sealed class PropertiesDependenciesMapping
        {
            #region Fields
            private readonly Dictionary<DependencyPropertyKey, DependentPropertyEvaluator> evaluators =
                new Dictionary<DependencyPropertyKey, DependentPropertyEvaluator>();

            private readonly HashSet<DependencyPropertyKey> dependentProperties = new HashSet<DependencyPropertyKey>();

            private readonly HashSetMultiDictionary<ObjectPath.Path, DependencyPropertyKey> pathToDependentProperties =
                new HashSetMultiDictionary<ObjectPath.Path, DependencyPropertyKey>();

            private readonly HashSet<ObjectPath.Path> paths = new HashSet<ObjectPath.Path>();
            #endregion

            #region Methods
            internal bool ContainsProperty(DependencyPropertyKey dependentProperty)
            {
                return dependentProperties.Contains(dependentProperty);
            }

            internal bool ContainsPath([NotNull] ObjectPath.Path path)
            {
                Debug.Assert(path != null);

                return paths.Contains(path);
            }

            internal void Add([NotNull] DependencyPropertyKey dependentProperty,
                              ObjectPath.Path path, [NotNull] DependentPropertyEvaluator evaluator)
            {
                Debug.Assert(dependentProperty != null);
                Debug.Assert(evaluator != null);
                Debug.Assert(!dependentProperties.Contains(dependentProperty));

                evaluators.Add(dependentProperty, evaluator);
                dependentProperties.Add(dependentProperty);
                
                if (path != null)
                {
                    pathToDependentProperties.Add(path, dependentProperty);
                    paths.Add(path);
                }
            }
            #endregion

            #region Props
            internal DependentPropertyEvaluator this[[NotNull] DependencyPropertyKey dependentProperty]
            {
                get
                {
                    Debug.Assert(dependentProperty != null);
                    Debug.Assert(dependentProperties.Contains(dependentProperty));
                    return evaluators[dependentProperty];
                }
            }

            internal IEnumerable<DependencyPropertyKey> this[[NotNull] ObjectPath.Path path]
            {
                get
                {
                    Debug.Assert(path != null);
                    Debug.Assert(paths.Contains(path));
                    return pathToDependentProperties[path];
                }
            }

            internal IEnumerable<DependencyPropertyKey> DependentProperties
            {
                get { return dependentProperties; }
            }

            internal IEnumerable<ObjectPath.Path> Paths
            {
                get { return paths; }
            }
            #endregion
        }
    }
}