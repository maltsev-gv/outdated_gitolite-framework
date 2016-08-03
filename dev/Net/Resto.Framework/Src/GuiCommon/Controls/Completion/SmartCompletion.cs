using System;
using System.Collections;
using System.Collections.Generic;
using DevExpress.Utils;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public delegate void ModelDataChanged();

    public class CompletionDataFilter
    {
        public delegate bool FilterFunction(object data);

        private readonly ToStringHandler filterText;
        private readonly FilterFunction filterFunction;

        public CompletionDataFilter(ToStringHandler filterText, FilterFunction filterFunction)
        {
            if (filterFunction == null) throw new NullReferenceException("filterFunction == null");

            this.filterText = filterText;
            this.filterFunction = filterFunction;
        }

        public bool IsIncluded(object obj)
        {
            return filterFunction(obj);
        }

        public string GetFilterText(object data)
        {
            return filterText(data);
        }
    }

    public enum CompletionSortOrder
    {
        NONE,
        ASC,
        DESC
    }

    public enum CompletionValueType
    {
        NONE,
        DECIMAL,
        STRING,
        INT,
        DATE,
        DATETIME
    }

    public class CompletionColumn
    {
        #region Data Members

        private readonly string name;
        private readonly string caption;
        private readonly ToStringHandler handler;
        private readonly int? width = null;
        private readonly HorzAlignment alignment = HorzAlignment.Default;
        private readonly bool searchable = false;
        private CompletionSortOrder sortOrder = CompletionSortOrder.NONE;
        private CompletionValueType valueType = CompletionValueType.NONE;

        #endregion

        #region Constructors

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        public CompletionColumn(string name, string caption, ToStringHandler handler)
        {
            if (handler == null)
                throw new NullReferenceException("handler == null");

            this.name = name;
            this.caption = caption;
            this.handler = handler;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        /// <param name="searchable">true - если по колонке необходимо производить поиск.</param>
        public CompletionColumn(string name, string caption, ToStringHandler handler, bool searchable)
        {
            this.name = name;
            this.caption = caption;
            this.handler = handler;
            this.searchable = searchable;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="width">Ширина колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        public CompletionColumn(string name, string caption, int? width, ToStringHandler handler)
            : this(name, caption, handler)
        {
            this.width = width;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="width">Ширина колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        /// <param name="alignment">Выравнивание данных в колонке.</param>
        public CompletionColumn(string name, string caption, int? width, ToStringHandler handler, HorzAlignment alignment)
            : this(name, caption, width, handler)
        {
            this.alignment = alignment;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        /// <param name="width">Ширина колонки.</param>
        /// <param name="searchable">true - если по колонке необходимо производить поиск.</param>
        public CompletionColumn(string name, string caption, ToStringHandler handler, int? width, bool searchable)
            : this(name, caption, width, handler)
        {
            this.searchable = searchable;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        /// <param name="sortOrder">Порядок сортировки в столбце.</param>
        /// <param name="valueType">Тип отображаемых данных.</param>
        public CompletionColumn(
            string name,
            string caption,
            ToStringHandler handler,
            CompletionSortOrder sortOrder,
            CompletionValueType valueType) : this(name, caption, null, handler)
        {
            this.sortOrder = sortOrder;
            this.valueType = valueType;
        }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя колонки. Нигде в UI не отображается, используется только для уникальной идентификации колонки в CompletionModel. 
        /// ВАЖНО: не должно совпадать с именами свойств отображаемых в комплишине.</param>
        /// <param name="caption">>Отображаемый в UI заголовок колонки.</param>
        /// <param name="alignment">Выравнивание данных в колонке.</param>
        /// <param name="handler">Хэндлер для получения значений, списка данных текущей колонки.</param>
        /// <param name="sortOrder">Порядок сортировки в столбце.</param>
        /// <param name="valueType">Тип отображаемых данных.</param>
        public CompletionColumn(
            string name,
            string caption,
            HorzAlignment alignment,
            ToStringHandler handler,
            CompletionSortOrder sortOrder,
            CompletionValueType valueType)
            : this(name, caption, handler, sortOrder, valueType)
        {
            this.alignment = alignment;
        }

        #endregion

        #region Methods

        public string GetText(object data)
        {
            return handler(data);
        }

        #endregion

        #region Properties

        public string Name
        {
            get { return name; }
        }

        public string Caption
        {
            get { return caption; }
        }

        public HorzAlignment Alignment
        {
            get { return alignment; }
        }

        public CompletionSortOrder SortOrder
        {
            get { return sortOrder; }
            set { sortOrder = value; }
        }

        public CompletionValueType ValueType
        {
            get { return valueType; }
            set { valueType = value; }
        }

        public int? Width
        {
            get { return width; }
        }

        public bool Searchable
        {
            get { return searchable; }
        }

        #endregion
    }

    public delegate int ComparerDelegate<T>(T x, T y);

    public class CompletionDataSorting<T>
    {
        private ToStringHandler column;
        private CompletionSortOrder sortOrder;
        private ComparerDelegate<T> comparer;
        private bool placeNullFirst = false;

        public CompletionDataSorting(ToStringHandler column, CompletionSortOrder sortOrder)
        {
            this.column = column;
            this.sortOrder = sortOrder;
        }

        public CompletionDataSorting(ToStringHandler column, CompletionSortOrder sortOrder,
            ComparerDelegate<T> comparer):this(column,sortOrder)
        {
            Comparer = comparer;
        }

        public CompletionDataSorting(ToStringHandler column, CompletionSortOrder sortOrder,
            bool placeNullFirst)
            : this(column, sortOrder)
        {
            PlaceNullFirst = placeNullFirst;
        }

        public ToStringHandler CompletionColumn
        {
            get { return column; }
            set { column = value; }
        }

        public CompletionSortOrder SortOrder
        {
            get { return sortOrder; }
            set { sortOrder = value; }
        }

        public ComparerDelegate<T> Comparer
        {
            get { return comparer; }
            set { comparer = value; }
        }

        /// <summary>
        /// Размещает значение null самым верхним в комбобоксе. Справедливо для случая, когда делегат Comparer == null
        /// </summary>
        public bool PlaceNullFirst
        {
            get { return placeNullFirst; }
            set { placeNullFirst = value; }
        }
    }

    public interface ISortable
    {
        bool CanSort();
        void SortData();
    }

    public interface ICompletionDataModel : IDisposable
    {
        IList Data { get; }

        ToStringHandler StringHandler { get; set; }

        /// <summary>
        /// Жёсткие фильтры которые работают и при полном совпадении,
        /// но если в поле уже изначально было отфильтрованное значение то оно отображается
        /// </summary>
        List<CompletionDataFilter> HardFilters { get; }

        /// <summary>
        /// Мягкие фильтры которые игнорируются при полном совпадении
        /// </summary>
        List<CompletionDataFilter> SoftFilters { get; }

        List<CompletionColumn> Columns { get; }

        IEntityEditFactoryNoGen EditorFactory { get; set; }

        /// <summary>
        /// Добавление "мягкого" фильтра
        /// </summary>
        void AddSoftFilter(CompletionDataFilter.FilterFunction filter);

        /// <summary>
        /// Добавление "жесткого" фильтра
        /// </summary>
        void AddHardFilter(CompletionDataFilter.FilterFunction filter);

        /// <summary>
        /// Проверка наличия элемента в списке
        /// </summary>
        bool Contains(object value);

        event ModelDataChanged OnDataChanged;
    }

    public delegate void ValueChanged(object oldValue, object newValue);

    public class RestoCompletionSortingComparer<T>:IComparer<T>
    {
        protected readonly List<CompletionDataSorting<T>> handlers;
        protected readonly CaseInsensitiveComparer Comparer = new CaseInsensitiveComparer();

        public RestoCompletionSortingComparer(List<CompletionDataSorting<T>> handlers)
        {
            this.handlers = handlers;
        }

        #region IComparer<T> Members

        public int Compare(T x, T y)
        {
            if (ReferenceEquals(x, y)) return 0;

            foreach (var handler in handlers)
            {
                var result = 0;
                if (handler.Comparer == null)
                {
                    if (handler.PlaceNullFirst)
                    {
                        if (x == null) result = -1;
                        else if (y == null) result = 1;
                        else result = Comparer.Compare(handler.CompletionColumn(x), handler.CompletionColumn(y));
                    }
                    else
                    {
                        result = Comparer.Compare(handler.CompletionColumn(x), handler.CompletionColumn(y));
                    }                    
                }
                else
                    result = handler.Comparer(x, y);
                if (result != 0)
                {
                    if (handler.SortOrder == CompletionSortOrder.ASC)
                    {
                        return result;
                    }
                    else if (handler.SortOrder == CompletionSortOrder.DESC)
                    {
                        return -result;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }
            return 0;

            //return Compare((object)x, (object)y);
        }

        #endregion
    }
}