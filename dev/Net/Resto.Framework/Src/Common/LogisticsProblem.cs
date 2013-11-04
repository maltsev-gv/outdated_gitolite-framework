using System;
using System.Collections.Generic;
using Resto.Framework.Common;

namespace Resto.Framework.Src.Common
{
    /// <summary>
    /// Класс для работы с проблемами логистики (опаздание курьера, не верный адрес и т.п.).
    /// Временное решение, в скором будущем будет решаться отдельная задача по типизированию
    /// доставочных проблем.
    /// </summary>
    public static class LogistcsProblem
    {
        private const string TagOfProblem = "/./";

        /// <summary>
        /// Добавляем в начало теги проблемы логистики - /.//./.
        /// Если проблема уже была проставлена, то удаляем ее.
        /// </summary>
        public static string AddOrUpdateOldProblem(string oldProblem)
        {
            if (oldProblem == null)
                oldProblem = string.Empty;
            else if (IsContainsLogisticsProblem(oldProblem))
                oldProblem = RemoveLogisticsProblem(oldProblem);
            oldProblem = oldProblem.Insert(0, TagOfProblem +TagOfProblem);
            return oldProblem;
        }

        /// <summary>
        /// <returns></returns>
        /// Добавляем новую проблему между тегами - /./newProblem/./
        /// </summary>
        public static string AddProblem(string oldProblem, string newProblem)
        {
            var indexOfTags = IndexOfTags(oldProblem);
            return oldProblem.Insert(indexOfTags.Key + TagOfProblem.Length, string.Format(" {0};", newProblem));
        }

        public static bool IsContainsLogisticsProblem(string problem)
        {
            var indexOfTags = IndexOfTags(problem);
            return !problem.IsNullOrEmpty() && indexOfTags.Key != -1 && indexOfTags.Value != -1 &&
            indexOfTags.Key < indexOfTags.Value;
        }

        /// <summary>
        /// Удаляет проблему проставленную автоматически.
        /// </summary>
        public static string RemoveLogisticsProblem(string problem)
        {
            var indexOfTags = IndexOfTags(problem);
            return problem.Remove(indexOfTags.Key, indexOfTags.Value - indexOfTags.Key + TagOfProblem.Length);
        }

        public static bool IsOnlyLogisticsProblem(string problem)
        {
            return IsContainsLogisticsProblem(problem) && RemoveLogisticsProblem(problem).IsNullOrEmpty();
        }

        private static KeyValuePair<int, int> IndexOfTags(string problem)
        {
            if(problem.IsNullOrWhiteSpace())
                return new KeyValuePair<int, int>(-1, -1);
            var indexOfBegin = problem.IndexOf(TagOfProblem, StringComparison.Ordinal);
            var indexOfEnd = problem.IndexOf(TagOfProblem, indexOfBegin + TagOfProblem.Length, StringComparison.Ordinal);
            return new KeyValuePair<int, int>(indexOfBegin, indexOfEnd);
        }
    }
}
