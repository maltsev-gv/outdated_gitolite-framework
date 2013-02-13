using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Resto.Framework.Properties;

namespace Resto.Framework.Src.Localization
{
    /// <summary>
    /// Класс для получения локализованного, в зависимости от текущей культуры потока, названия часового пояса.
    /// </summary>
    public static class TimeZoneLocalizer
    {
        // Московский часовой пояс
        public const string DefaultTimeZoneId = "Russian Standard Time";

        private static Dictionary<string, Func<string>> ZonesLocalizedDisplayNames { get; set; }

        static TimeZoneLocalizer()
        {
            ZonesLocalizedDisplayNames = new Dictionary<string, Func<string>>();
            Init();
        }

        public static void Init()
        {
            ZonesLocalizedDisplayNames.Add("Dateline Standard Time", () => TimeZones.Zone1);
            ZonesLocalizedDisplayNames.Add("UTC-11", () => TimeZones.Zone2);
            ZonesLocalizedDisplayNames.Add("Hawaiian Standard Time", () => TimeZones.Zone3);
            ZonesLocalizedDisplayNames.Add("Alaskan Standard Time", () => TimeZones.Zone4);
            ZonesLocalizedDisplayNames.Add("Pacific Standard Time (Mexico)", () => TimeZones.Zone5);
            ZonesLocalizedDisplayNames.Add("Pacific Standard Time", () => TimeZones.Zone6);
            ZonesLocalizedDisplayNames.Add("US Mountain Standard Time", () => TimeZones.Zone7);
            ZonesLocalizedDisplayNames.Add("Mountain Standard Time (Mexico)", () => TimeZones.Zone8);
            ZonesLocalizedDisplayNames.Add("Mountain Standard Time", () => TimeZones.Zone9);
            ZonesLocalizedDisplayNames.Add("Central America Standard Time", () => TimeZones.Zone10);
            ZonesLocalizedDisplayNames.Add("Central Standard Time", () => TimeZones.Zone11);
            ZonesLocalizedDisplayNames.Add("Central Standard Time (Mexico)", () => TimeZones.Zone12);
            ZonesLocalizedDisplayNames.Add("Canada Central Standard Time", () => TimeZones.Zone13);
            ZonesLocalizedDisplayNames.Add("SA Pacific Standard Time", () => TimeZones.Zone14);
            ZonesLocalizedDisplayNames.Add("Eastern Standard Time", () => TimeZones.Zone15);
            ZonesLocalizedDisplayNames.Add("US Eastern Standard Time", () => TimeZones.Zone16);
            ZonesLocalizedDisplayNames.Add("Venezuela Standard Time", () => TimeZones.Zone17);
            ZonesLocalizedDisplayNames.Add("Paraguay Standard Time", () => TimeZones.Zone18);
            ZonesLocalizedDisplayNames.Add("Atlantic Standard Time", () => TimeZones.Zone19);
            ZonesLocalizedDisplayNames.Add("Central Brazilian Standard Time", () => TimeZones.Zone20);
            ZonesLocalizedDisplayNames.Add("SA Western Standard Time", () => TimeZones.Zone21);
            ZonesLocalizedDisplayNames.Add("Pacific SA Standard Time", () => TimeZones.Zone22);
            ZonesLocalizedDisplayNames.Add("Newfoundland Standard Time", () => TimeZones.Zone23);
            ZonesLocalizedDisplayNames.Add("E. South America Standard Time", () => TimeZones.Zone24);
            ZonesLocalizedDisplayNames.Add("Argentina Standard Time", () => TimeZones.Zone25);
            ZonesLocalizedDisplayNames.Add("SA Eastern Standard Time", () => TimeZones.Zone26);
            ZonesLocalizedDisplayNames.Add("Greenland Standard Time", () => TimeZones.Zone27);
            ZonesLocalizedDisplayNames.Add("Montevideo Standard Time", () => TimeZones.Zone28);
            ZonesLocalizedDisplayNames.Add("Bahia Standard Time", () => TimeZones.Zone29);
            ZonesLocalizedDisplayNames.Add("UTC-02", () => TimeZones.Zone30);
            ZonesLocalizedDisplayNames.Add("Mid-Atlantic Standard Time", () => TimeZones.Zone31);
            ZonesLocalizedDisplayNames.Add("Azores Standard Time", () => TimeZones.Zone32);
            ZonesLocalizedDisplayNames.Add("Cape Verde Standard Time", () => TimeZones.Zone33);
            ZonesLocalizedDisplayNames.Add("Morocco Standard Time", () => TimeZones.Zone34);
            ZonesLocalizedDisplayNames.Add("UTC", () => TimeZones.Zone35);
            ZonesLocalizedDisplayNames.Add("GMT Standard Time", () => TimeZones.Zone36);
            ZonesLocalizedDisplayNames.Add("Greenwich Standard Time", () => TimeZones.Zone37);
            ZonesLocalizedDisplayNames.Add("W. Europe Standard Time", () => TimeZones.Zone38);
            ZonesLocalizedDisplayNames.Add("Central Europe Standard Time", () => TimeZones.Zone39);
            ZonesLocalizedDisplayNames.Add("Romance Standard Time", () => TimeZones.Zone40);
            ZonesLocalizedDisplayNames.Add("Central European Standard Time", () => TimeZones.Zone41);
            ZonesLocalizedDisplayNames.Add("W. Central Africa Standard Time", () => TimeZones.Zone42);
            ZonesLocalizedDisplayNames.Add("Namibia Standard Time", () => TimeZones.Zone43);
            ZonesLocalizedDisplayNames.Add("Jordan Standard Time", () => TimeZones.Zone44);
            ZonesLocalizedDisplayNames.Add("GTB Standard Time", () => TimeZones.Zone45);
            ZonesLocalizedDisplayNames.Add("Middle East Standard Time", () => TimeZones.Zone46);
            ZonesLocalizedDisplayNames.Add("Egypt Standard Time", () => TimeZones.Zone47);
            ZonesLocalizedDisplayNames.Add("Syria Standard Time", () => TimeZones.Zone48);
            ZonesLocalizedDisplayNames.Add("E. Europe Standard Time", () => TimeZones.Zone49);
            ZonesLocalizedDisplayNames.Add("South Africa Standard Time", () => TimeZones.Zone50);
            ZonesLocalizedDisplayNames.Add("FLE Standard Time", () => TimeZones.Zone51);
            ZonesLocalizedDisplayNames.Add("Turkey Standard Time", () => TimeZones.Zone52);
            ZonesLocalizedDisplayNames.Add("Israel Standard Time", () => TimeZones.Zone53);
            ZonesLocalizedDisplayNames.Add("Arabic Standard Time", () => TimeZones.Zone54);
            ZonesLocalizedDisplayNames.Add("Kaliningrad Standard Time", () => TimeZones.Zone55);
            ZonesLocalizedDisplayNames.Add("Arab Standard Time", () => TimeZones.Zone56);
            ZonesLocalizedDisplayNames.Add("E. Africa Standard Time", () => TimeZones.Zone57);
            ZonesLocalizedDisplayNames.Add("Iran Standard Time", () => TimeZones.Zone58);
            ZonesLocalizedDisplayNames.Add("Arabian Standard Time", () => TimeZones.Zone59);
            ZonesLocalizedDisplayNames.Add("Azerbaijan Standard Time", () => TimeZones.Zone60);
            ZonesLocalizedDisplayNames.Add("Russian Standard Time", () => TimeZones.Zone61);
            ZonesLocalizedDisplayNames.Add("Mauritius Standard Time", () => TimeZones.Zone62);
            ZonesLocalizedDisplayNames.Add("Georgian Standard Time", () => TimeZones.Zone63);
            ZonesLocalizedDisplayNames.Add("Caucasus Standard Time", () => TimeZones.Zone64);
            ZonesLocalizedDisplayNames.Add("Afghanistan Standard Time", () => TimeZones.Zone65);
            ZonesLocalizedDisplayNames.Add("Pakistan Standard Time", () => TimeZones.Zone66);
            ZonesLocalizedDisplayNames.Add("West Asia Standard Time", () => TimeZones.Zone67);
            ZonesLocalizedDisplayNames.Add("India Standard Time", () => TimeZones.Zone68);
            ZonesLocalizedDisplayNames.Add("Sri Lanka Standard Time", () => TimeZones.Zone69);
            ZonesLocalizedDisplayNames.Add("Nepal Standard Time", () => TimeZones.Zone70);
            ZonesLocalizedDisplayNames.Add("Central Asia Standard Time", () => TimeZones.Zone71);
            ZonesLocalizedDisplayNames.Add("Bangladesh Standard Time", () => TimeZones.Zone72);
            ZonesLocalizedDisplayNames.Add("Ekaterinburg Standard Time", () => TimeZones.Zone73);
            ZonesLocalizedDisplayNames.Add("Myanmar Standard Time", () => TimeZones.Zone74);
            ZonesLocalizedDisplayNames.Add("SE Asia Standard Time", () => TimeZones.Zone75);
            ZonesLocalizedDisplayNames.Add("N. Central Asia Standard Time", () => TimeZones.Zone76);
            ZonesLocalizedDisplayNames.Add("China Standard Time", () => TimeZones.Zone77);
            ZonesLocalizedDisplayNames.Add("North Asia Standard Time", () => TimeZones.Zone78);
            ZonesLocalizedDisplayNames.Add("Singapore Standard Time", () => TimeZones.Zone79);
            ZonesLocalizedDisplayNames.Add("W. Australia Standard Time", () => TimeZones.Zone80);
            ZonesLocalizedDisplayNames.Add("Taipei Standard Time", () => TimeZones.Zone81);
            ZonesLocalizedDisplayNames.Add("Ulaanbaatar Standard Time", () => TimeZones.Zone82);
            ZonesLocalizedDisplayNames.Add("North Asia East Standard Time", () => TimeZones.Zone83);
            ZonesLocalizedDisplayNames.Add("Tokyo Standard Time", () => TimeZones.Zone84);
            ZonesLocalizedDisplayNames.Add("Korea Standard Time", () => TimeZones.Zone85);
            ZonesLocalizedDisplayNames.Add("Cen. Australia Standard Time", () => TimeZones.Zone86);
            ZonesLocalizedDisplayNames.Add("AUS Central Standard Time", () => TimeZones.Zone87);
            ZonesLocalizedDisplayNames.Add("E. Australia Standard Time", () => TimeZones.Zone88);
            ZonesLocalizedDisplayNames.Add("AUS Eastern Standard Time", () => TimeZones.Zone89);
            ZonesLocalizedDisplayNames.Add("West Pacific Standard Time", () => TimeZones.Zone90);
            ZonesLocalizedDisplayNames.Add("Tasmania Standard Time", () => TimeZones.Zone91);
            ZonesLocalizedDisplayNames.Add("Yakutsk Standard Time", () => TimeZones.Zone92);
            ZonesLocalizedDisplayNames.Add("Central Pacific Standard Time", () => TimeZones.Zone93);
            ZonesLocalizedDisplayNames.Add("Vladivostok Standard Time", () => TimeZones.Zone94);
            ZonesLocalizedDisplayNames.Add("New Zealand Standard Time", () => TimeZones.Zone95);
            ZonesLocalizedDisplayNames.Add("UTC+12", () => TimeZones.Zone96);
            ZonesLocalizedDisplayNames.Add("Fiji Standard Time", () => TimeZones.Zone97);
            ZonesLocalizedDisplayNames.Add("Magadan Standard Time", () => TimeZones.Zone98);
            ZonesLocalizedDisplayNames.Add("Kamchatka Standard Time", () => TimeZones.Zone99);
            ZonesLocalizedDisplayNames.Add("Tonga Standard Time", () => TimeZones.Zone100);
            ZonesLocalizedDisplayNames.Add("Samoa Standard Time", () => TimeZones.Zone101);
        }

        [NotNull]
        public static string GetLocalizedName([NotNull] string timeZoneId)
        {
            if (timeZoneId == null)
                throw new ArgumentNullException("timeZoneId");
            Func<string> nameGetter;
            if (ZonesLocalizedDisplayNames.TryGetValue(timeZoneId, out nameGetter))
                return nameGetter();
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId).DisplayName;
        }

        [NotNull]
        public static IList<KeyValuePair<string, string>> GetSystemTimeZonesNamesLocalized()
        {
            return TimeZoneInfo.GetSystemTimeZones()
                               .Select(tz => new KeyValuePair<string, string>(tz.Id, GetLocalizedName(tz.Id)))
                               .ToList();
        }
    }
}