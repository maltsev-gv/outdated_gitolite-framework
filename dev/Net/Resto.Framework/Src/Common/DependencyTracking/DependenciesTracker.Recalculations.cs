using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.Framework.Common.DependencyTracking
{
    // Пересчёт значений зависимых свойств
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        private readonly Dictionary<Type, ListMultiDictionary<ObjectPath.Path, Action<T>>> evaluatorsByPathCache =
            new Dictionary<Type, ListMultiDictionary<ObjectPath.Path, Action<T>>>();
        private readonly ListMultiDictionary<Type, Action<T>> allTypeEvaluatorsCache =
            new ListMultiDictionary<Type, Action<T>>();

        private void InvalidateRecalculationCaches()
        {
            evaluatorsByPathCache.Clear();
            allTypeEvaluatorsCache.Clear();
        }

        private IEnumerable<Action<T>> GetEvaluatorsFor([NotNull] T dependencyObject)
        {
            Debug.Assert(dependencyObject != null);

            var evaluators = allTypeEvaluatorsCache[dependencyObject.GetType()];

            if (evaluators.Count == 0)
            {
                FillCache(evaluators, tree.GetNearestNodeForObject(dependencyObject),
                    n => n.PropsDepsMapping.DependentProperties);
            }

            return evaluators;
        }

        private IEnumerable<Action<T>> GetEvaluatorsFor([NotNull] T dependencyObject, [NotNull] ObjectPath.Path path)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(path != null);

            ListMultiDictionary<ObjectPath.Path, Action<T>> typeEvaluators;
            if (!evaluatorsByPathCache.TryGetValue(dependencyObject.GetType(), out typeEvaluators))
            {
                typeEvaluators = new ListMultiDictionary<ObjectPath.Path, Action<T>>();
                evaluatorsByPathCache.Add(dependencyObject.GetType(), typeEvaluators);
            }

            var evaluators = typeEvaluators[path];

            if (evaluators.Count == 0)
            {
                FillCache(evaluators, tree.GetNearestNodeForObject(dependencyObject),
                    n => n.PropsDepsMapping.ContainsPath(path) ? n.PropsDepsMapping[path] : Enumerable.Empty<DependencyPropertyKey>());
            }

            return evaluators;
        }

        private void RecalculateDependentPropertiesValues([NotNull] T dependencyObject, [NotNull] ObjectPath.Path path)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(path != null);

            GetEvaluatorsFor(dependencyObject, path).ForEach(evaluator => evaluator(dependencyObject));
        }

        private void RecalculateDependentPropertiesValues([NotNull] T dependencyObject)
        {
            Debug.Assert(dependencyObject != null);

            GetEvaluatorsFor(dependencyObject).ForEach(evaluator => evaluator(dependencyObject));
        }

        private static void FillCache([NotNull] ICollection<Action<T>> evaluators, [NotNull] InheritanceTree.TypeNode node,
            [NotNull] Func<InheritanceTree.TypeNode, IEnumerable<DependencyPropertyKey>> dependentPropertiesAccessor)
        {
            Debug.Assert(evaluators != null);
            Debug.Assert(node != null);
            Debug.Assert(dependentPropertiesAccessor != null);

            FillCache(evaluators, node, new HashSet<DependencyPropertyKey>(node.WithAncestors.SelectMany(dependentPropertiesAccessor)));
        }

        private static void FillCache([NotNull] ICollection<Action<T>> evaluators, [NotNull] InheritanceTree.TypeNode node,
            [NotNull] HashSet<DependencyPropertyKey> props)
        {
            Debug.Assert(evaluators != null);
            Debug.Assert(node != null);
            Debug.Assert(props != null);

            if (props.Count == 0)
                return;

            var propsToProcess = props.Intersect(node.PropsDepsMapping.DependentProperties).Memoize();

            foreach (var dependentProperty in propsToProcess)
            {
                var dpk = dependentProperty;
                evaluators.Add(dependencyObject => node.PropsDepsMapping[dpk].RecalculatePropertyValue(dpk, dependencyObject));
            }

            props.ExceptWith(propsToProcess);

            if (props.Count > 0)
            {
                Debug.Assert(!node.IsRoot);
                FillCache(evaluators, node.Parent, props);
            }
        }
    }
}
