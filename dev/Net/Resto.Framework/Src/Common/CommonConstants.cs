using System;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Магические константы.
    /// </summary>
    public static class CommonConstants
    {
        #region Front Common
        /// <summary>
        /// Максимальная длина комментариев во фронте (к удалению блюда, внесению/изъятию, к явкам и т.п.).
        /// </summary>
        public const int MaxCommentLength = 255;

        /// <summary>
        /// Точность по-умолчанию для цифрового нумпада.
        /// </summary>
        public const int DefaultDecimalPrecision = 9;
        #endregion

        #region Order
        /// <summary>
        /// Количество, устанавливаемое по умолчанию при добавлении нового элемента в заказ
        /// </summary>
        public const decimal InitialItemAmount = 1m;

        /// <summary>
        /// Минимальное количество элемента в заказе.
        /// </summary>
        public const decimal MinimumItemAmount = 0.001m;

        /// <summary>
        /// Максимальное количество элемента в заказе.
        /// </summary>
        public const decimal MaximumItemAmount = 999.999m;

        /// <summary>
        /// Максимальное количество модификатора у блюда в заказе.
        /// </summary>
        public const int MaximumModifierAmount = 99;

        /// <summary>
        /// Максимальное количество оплачиваемой по времени услуги в заказе (в минутах, 12 часов)
        /// </summary>
        public const decimal MaximumTimePayProductAmount = 12m * 60m;

        /// <summary>
        /// Максимальная продолжительность оплачиваемой по времени услуги в заказе
        /// </summary>
        public static readonly TimeSpan MaximumTimePayServiceDuration = new TimeSpan(12, 0, 0);

        /// <summary>
        /// Номер ячейки официанта, передаваемый при создании заказа, чтобы заказ добавился в первую свободную ячейку.
        /// </summary>
        public const int FirstFreeWaiterSlot = -1;

        /// <summary>
        /// Минимальный номер ячейки официанта
        /// </summary>
        public const int MinWaiterSlot = 0;

        /// <summary>
        /// Максимальный номер ячейки официанта
        /// </summary>
        public const int MaxWaiterSlot = 15;

        /// <summary>
        /// Максимальное количество гостей (OrderItemGuestModel) в заказе. При достижении максимума добавление гостей становится невозможным.
        /// </summary>
        public const int MaxGuestModelCount = 50;

        /// <summary>
        /// Максимально количество гостей (живых людей) в заказе.
        /// </summary>
        public const int MaxRealGuestCount = 1000;

        /// <summary>
        /// Количество гостей по умолчанию для нового заказа.
        /// </summary>
        public const int DefaultGuestsCount = 1;

        /// <summary>
        /// Промежуток времени, по прохождении которого приготовленное блюдо становится "умирающим".
        /// Используется в плагине штрихкодов.
        /// </summary>
        public static readonly TimeSpan CookedProductDeadDuration = new TimeSpan(0, 2, 0); // 2 minutes

        /// <summary>
        /// Точность, с которой задаётся время приготовления в бэке (1 минута)
        /// </summary>
        public static readonly TimeSpan CookingTimePrecision = new TimeSpan(0, 1, 0); // 1 минута

        /// <summary>
        /// Максимальное количество флаеров в заказе
        /// </summary>
        public const int MaxFlyersPerOrder = 100;

        /// <summary>
        /// Максимальная стоимость заказа, размер платежа.
        /// </summary>
        public const decimal MaxOrderSum = 9999999999999999999m;

        /// <summary>
        /// Номер подачи для непечатаемых позиций заказа (услуг, пополнений).
        /// </summary>
        public const int NonPrintableOrderItemsDefaultServeGroupNumber = 0;

        /// <summary>
        /// Максимальная длина комментария к элементу заказа.
        /// </summary>
        public const int MaxOrderItemCommentLength = 255;

        /// <summary>
        /// Номер курса по умолчанию.
        /// </summary>
        public const int DefaultCourse = 1;

        /// <summary>
        /// Наибольший максимальный курс.
        /// </summary>
        public const int HighestMaxCourse = 10;

        /// <summary>
        /// Максимальный размер внешних данных в строковом представлении для хранения в заказе.
        /// </summary>
        public const int MaxExternalPaymentItemDataLength = 5000;

        /// <summary>
        /// Максимальная длина номера предзаказа.
        /// </summary>
        public const int MaxPreliminaryOrderNumberLength = 50;
        #endregion

        #region Banquet, Reserve, Delivery
        /// <summary>
        /// Продолжительность резерва в минутах по умолчанию.
        /// </summary>
        public static readonly TimeSpan DefaultReserveDuration = TimeSpan.FromHours(2);

        /// <summary>
        /// Продолжительность банкета в минутах по умолчанию.
        /// </summary>
        public static readonly TimeSpan DefaultBanquetDuration = TimeSpan.FromHours(3);

        /// <summary>
        /// Минимальная продолжительность резерва.
        /// </summary>
        public static readonly TimeSpan MinReserveDuration = TimeSpan.FromMinutes(15);

        /// <summary>
        /// Максимальная продолжительность резерва.
        /// </summary>
        public static readonly TimeSpan MaxReserveDuration = new TimeSpan(23, 59, 00); // 23h 59m 00s (quick fix of RMS-14576)

        /// <summary>
        /// Минимальная продолжительность банкета.
        /// </summary>
        public static readonly TimeSpan MinBanquetDuration = TimeSpan.FromMinutes(30);

        /// <summary>
        /// Максимальная продолжительность банкета.
        /// </summary>
        public static readonly TimeSpan MaxBanquetDuration = new TimeSpan(23, 59, 00); // 23h 59m 00s (quick fix of RMS-14576)

        /// <summary>
        /// Количество гостей у резерва и банкета по умолчанию.
        /// </summary>
        public const int DefaultReserveBanquetGuestsNum = 2;

        /// <summary>
        /// Время до начала резерва, за которое нужно начать предупреждать о резерве.
        /// </summary>
        public static readonly TimeSpan ReserveWarningTime = TimeSpan.FromMinutes(60);

        /// <summary>
        /// Время до начала банкета, за которое нужно начать предупреждать о банкете.
        /// </summary>
        public static readonly TimeSpan BanquetWarningTime = TimeSpan.FromMinutes(360);

        /// <summary>
        /// Количество резервов, после которого эффективнее обновлять резервы пачкой
        /// </summary>
        public const int ReservesRequiredForBatchUpdate = 4;

        /// <summary>
        /// Точность до которой нужно округлить стартовое время банкета, 
        /// в случае если дефолтное время начала банкета прошло
        /// </summary>
        public const int ReservesStartTimeRoundValueAtMinutes = 15;

        public const int CityNameMaxLength = 60;

        public const int StreetNameMaxLength = 60;

        public const int MaxDeliveryRegionNameLength = 25;

        public const int MaxDeliveryProblemCommentLength = 1000;

        public const int MaxAddressAdditionalInfoLength = 500;

        public const int MaxCustomerCommentLength = 500;

        public const int MaxDeliveryCommentLength = 500;

        /// <summary>
        /// Максимальная длина адреса в карточке терминала доставки.
        /// </summary>
        public const int MaxDeliveryTerminalAddressLength = 255;

        /// <summary>
        /// Максимальная длина технической информации в карточке терминала доставки.
        /// </summary>
        public const int MaxDeliveryTerminalTechnicalInformationLength = 1000;

        /// <summary>
        /// Максимальная длина названия источника заказа.
        /// </summary>
        /// <remarks>
        /// При получении заказов из внешних систем плагины интеграции
        /// могут указывать название источника (веб-сайт, мобильный терминал и т.п.),
        /// что позволит строить отчёты в разрезе различных источников и анализировать их эффективность.
        /// </remarks>
        public const int MaxOrderOriginNameLength = 20;

        public const int MaxCustomerNameLength = 60;

        public const int MaxCustomerSurnameLength = 60;

        public const int MaxCustomerNickLength = 60;

        public const int MaxPhoneLength = 40;

        public const int MaxPhoneCommentLength = 255;

        public const int MaxEmailLength = 60;

        public const int MaxEmailCommentLength = 255;

        public const int MaxCustomerCardNumberLength = 60;

        public const int AddressHouseMaxLength = 10;

        public const int AddressBuildingMaxLength = 10;

        public const int AddressFlatMaxLength = 10;

        public const int AddressEntranceMaxLength = 10;

        public const int AddressFloorMaxLength = 10;

        public const int AddressDoorphoneMaxLength = 10;

        public const int AddressExternalCartographyIdMaxLength = 100;

        public static int MaxBlackListReasonLength = 500;

        public static int MarketingSourceMaxLength = 60;

        public static int MaxGuestNameLength = 255;

        public static int MaxCustomerOpinionLength = 1000;

        public static int MaxSurveyItemQuestionLength = 1000;
        #endregion

        #region Diagnostics
        /// <summary>
        /// 1 мебибайт в байтах.
        /// </summary>
        public const long MegabyteInBytes = 1 << 20;

        /// <summary>
        /// Порог свободного места на диске при работе фронта, когда выдаётся предупреждение (в мебибайтах).
        /// </summary>
        public const long MinimumFreeSpaceWarningMB = 200;

        /// <summary>
        /// Порог свободного места на диске при работе фронта, когда выдаётся критическое предупреждение (в мебибайтах).
        /// </summary>
        public const long MinimumFreeSpaceErrorMB = 10;

        /// <summary>
        /// Интервал времени, по прошествии которого снова повторяются диагностические сообщения (от Watchdog и во фронте),
        /// которые уже были отображены (если ошибки и предупреждения всё ещё имеют место).
        /// </summary>
        public static readonly TimeSpan RepeatDiagnosticMessagesInterval = new TimeSpan(0, 5, 0); // 5 minutes

        /// <summary>
        /// Интервал времени, по прошествии которого будет закрыто предупреждение.
        /// </summary>
        public static readonly TimeSpan RemoveWarningMessagesInterval = new TimeSpan(0, 0, 3); // 3 seconds
        #endregion

        #region Printing
        /// <summary>
        /// Ширина ленты при печати полного отчета.
        /// </summary>
        public const int FullReportTapeWidth = 50;

        /// <summary>
        /// Ширина ленты виртуального принтера.
        /// </summary>
        public const int VirtualPrinterTapeWidth = 40;

        /// <summary>
        /// Ширина ленты при печати в файл.
        /// </summary>
        public const int FilePrinterTapeWidth = 60;

        /// <summary>
        /// Ширина ленты при печати на экран.
        /// </summary>
        public const int ScreenPrinterTapeWidth = 50;

        /// <summary>
        /// Размер шрифта 0 при печати на экран.
        /// </summary>
        public const int ScreenPrinterFontSize0 = 12;

        /// <summary>
        /// Размер шрифта 1 при печати на экран.
        /// </summary>
        public const int ScreenPrinterFontSize1 = 16;

        /// <summary>
        /// Размер шрифта 2 при печати на экран.
        /// </summary>
        public const int ScreenPrinterFontSize2 = 20;
        #endregion

        #region UI
        /// <summary>
        /// Время, в течение которого должен показываться тултип (например, при нажатии на блюдо в заказе)
        /// </summary>
        public static readonly TimeSpan TooltupVisibilityDuration = new TimeSpan(0, 0, 5); //5 секунд
        #endregion

        #region Close cafe session
        /// <summary>
        /// Допустимая погрешность при контрольном пересчёте в рублях.
        /// </summary>
        public const decimal AllowedRecalculateTreshold = 0.1m; // 0 руб 10 коп

        /// <summary>
        /// Максимальная сумма при пересчете при закрытии смены.
        /// </summary>
        public const decimal MaxReculculateSum = 9999999999999999999m;
        #endregion

        #region Cash register
        /// <summary>
        /// Идентификатор регистра ФР по умолчанию.
        /// </summary>
        public const string DefaultPaymentRegisterId = "";

        /// <summary>
        /// Стандартный формат даты и времени.
        /// </summary>
        public const string CashRegisterDateTimeFormat = "yyyy-MM-dd";
        #endregion

        #region Correction Cheque
        public static int MaxCorrectionReasonLength = 100;
        public static int MaxDocumentNumberLength = 100;
        #endregion
    }
}