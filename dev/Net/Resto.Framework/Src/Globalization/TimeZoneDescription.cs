using System;
using JetBrains.Annotations;

namespace Resto.Framework.Src.Globalization
{
    /// <summary>
    /// Информация о часовом поясе.
    /// </summary>
    public sealed class TimeZoneDescription
    {
        private readonly string frameworkId;
        private readonly string serializedString;
        private readonly Func<string> nameGetter;
        private TimeZoneInfo timeZoneInfo;

        public int Id { get; private set; }

        public string DisplayName
        {
            get { return nameGetter(); }
        }

        public TimeZoneInfo TimeZoneInfo
        {
            get { return timeZoneInfo ?? (timeZoneInfo = TimeZoneInfo.FromSerializedString(serializedString)); }
        }
        
        public TimeZoneDescription(int id, [NotNull] Func<string> nameGetter, [NotNull] string frameworkId, [NotNull] string serializedString)
        {
            if (nameGetter == null)
                throw new ArgumentNullException("nameGetter");
            if (frameworkId == null)
                throw new ArgumentNullException("frameworkId");
            if (serializedString == null)
                throw new ArgumentNullException("serializedString");

            Id = id;
            this.nameGetter = nameGetter;
            this.frameworkId = frameworkId;
            this.serializedString = serializedString;
        }
    }
}