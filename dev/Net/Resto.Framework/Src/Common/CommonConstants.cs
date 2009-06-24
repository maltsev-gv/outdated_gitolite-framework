namespace Resto.Framework.Common
{
    /// <summary>
    /// Магические константы.
    /// </summary>
    public class CommonConstants
    {
        /// <summary>
        /// Минимальное количество элемента в заказе.
        /// </summary>
        public const decimal MINIMUM_ITEM_AMOUNT = 0.001m;

        /// <summary>
        /// Максимальное количество элемента в заказе.
        /// </summary>
        public const decimal MAXIMUM_ITEM_AMOUNT = 999.999m;

        /// <summary>
        /// Номер ячейки официанта, передаваемый при создании заказа, чтобы заказ добавился в первую свободную ячейку.
        /// </summary>
        public const int FIRST_FREE_WAITER_SLOT = -1;

        /// <summary>
        /// Максимальное количество гостей в заказе. При достижении максимума добавление гостей становится невозможным.
        /// Можно получить больше гостей в заказе, если их объединять.
        /// </summary>
        public const int MAX_GUEST_COUNT = 50;

        /// <summary>
        /// Максимальное количество гостей в заказе при создании. Если при добавлении заказа вводится большее число гостей,
        /// то запоминается введённое число (фактические гости), но в заказ добавляется только заданный максимум (гости для чека).
        /// </summary>
        public const int MAX_INITIAL_REAL_GUEST_COUNT = 5;

        /// <summary>
        /// Продолжительность резерва в минутах по умолчанию.
        /// </summary>
        public const int DEFAULT_RESERVE_DURATION_MINUTES = 2 * 60;

        /// <summary>
        /// Продолжительность банкета в минутах по умолчанию.
        /// </summary>
        public const int DEFAULT_BANQUET_DURATION_MINUTES = 3 * 60;

        /// <summary>
        /// Количество гостей у резерва и банкета по умолчанию.
        /// </summary>
        public const int DEFAULT_RESERVE_BANQUET_GUESTS_NUM = 2;
    }
}
