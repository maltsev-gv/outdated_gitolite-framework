using System;
using System.Collections.Generic;
using System.Linq;
using Resto.Framework.Properties;

namespace Resto.Framework.Src.Globalization
{
    public static class TimeZoneHelper
    {
        // TODO: сделать автоопределение
        // Московский часовой пояс
        public const int DefaultTimeZoneId = 61;
        private static Dictionary<int, TimeZoneDescription> ZonesDescriptionsById { get; set; }

        public static TimeZoneDescription[] AllZonesDescriptions { get; private set; }

        static TimeZoneHelper()
        {
            Init();
        }

        public static void Init()
        {
            AllZonesDescriptions = new TimeZoneDescription[]
                {
                    new TimeZoneDescription(
                        1,
                        () => TimeZones.Zone1,
                        "Dateline Standard Time",
                        @"Dateline Standard Time;-720;(UTC-12:00) International Date Line West;Dateline Standard Time;Dateline Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        2,
                        () => TimeZones.Zone2,
                        "UTC-11",
                        @"UTC-11;-660;(UTC-11:00) Coordinated Universal Time-11;UTC-11;UTC-11;;"),
                    new TimeZoneDescription(
                        3,
                        () => TimeZones.Zone3,
                        "Hawaiian Standard Time",
                        @"Hawaiian Standard Time;-600;(UTC-10:00) Hawaii;Hawaiian Standard Time;Hawaiian Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        4,
                        () => TimeZones.Zone4,
                        "Alaskan Standard Time",
                        @"Alaskan Standard Time;-540;(UTC-09:00) Alaska;Alaskan Standard Time;Alaskan Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        5,
                        () => TimeZones.Zone5,
                        "Pacific Standard Time (Mexico)",
                        @"Pacific Standard Time (Mexico);-480;(UTC-08:00) Baja California;Pacific Standard Time (Mexico);Pacific Daylight Time (Mexico);[01:01:0001;12:31:9999;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        6,
                        () => TimeZones.Zone6,
                        "Pacific Standard Time",
                        @"Pacific Standard Time;-480;(UTC-08:00) Pacific Time (US & Canada);Pacific Standard Time;Pacific Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        7,
                        () => TimeZones.Zone7,
                        "US Mountain Standard Time",
                        @"US Mountain Standard Time;-420;(UTC-07:00) Arizona;US Mountain Standard Time;US Mountain Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        8,
                        () => TimeZones.Zone8,
                        "Mountain Standard Time (Mexico)",
                        @"Mountain Standard Time (Mexico);-420;(UTC-07:00) Chihuahua, La Paz, Mazatlan;Mountain Standard Time (Mexico);Mountain Daylight Time (Mexico);[01:01:0001;12:31:9999;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        9,
                        () => TimeZones.Zone9,
                        "Mountain Standard Time",
                        @"Mountain Standard Time;-420;(UTC-07:00) Mountain Time (US & Canada);Mountain Standard Time;Mountain Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        10,
                        () => TimeZones.Zone10,
                        "Central America Standard Time",
                        @"Central America Standard Time;-360;(UTC-06:00) Central America;Central America Standard Time;Central America Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        11,
                        () => TimeZones.Zone11,
                        "Central Standard Time",
                        @"Central Standard Time;-360;(UTC-06:00) Central Time (US & Canada);Central Standard Time;Central Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        12,
                        () => TimeZones.Zone12,
                        "Central Standard Time (Mexico)",
                        @"Central Standard Time (Mexico);-360;(UTC-06:00) Guadalajara, Mexico City, Monterrey;Central Standard Time (Mexico);Central Daylight Time (Mexico);[01:01:0001;12:31:9999;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        13,
                        () => TimeZones.Zone13,
                        "Canada Central Standard Time",
                        @"Canada Central Standard Time;-360;(UTC-06:00) Saskatchewan;Canada Central Standard Time;Canada Central Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        14,
                        () => TimeZones.Zone14,
                        "SA Pacific Standard Time",
                        @"SA Pacific Standard Time;-300;(UTC-05:00) Bogota, Lima, Quito;SA Pacific Standard Time;SA Pacific Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        15,
                        () => TimeZones.Zone15,
                        "Eastern Standard Time",
                        @"Eastern Standard Time;-300;(UTC-05:00) Eastern Time (US & Canada);Eastern Standard Time;Eastern Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        16,
                        () => TimeZones.Zone16,
                        "US Eastern Standard Time",
                        @"US Eastern Standard Time;-300;(UTC-05:00) Indiana (East);US Eastern Standard Time;US Eastern Daylight Time;[01:01:2006;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        17,
                        () => TimeZones.Zone17,
                        "Venezuela Standard Time",
                        @"Venezuela Standard Time;-270;(UTC-04:30) Caracas;Venezuela Standard Time;Venezuela Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        18,
                        () => TimeZones.Zone18,
                        "Paraguay Standard Time",
                        @"Paraguay Standard Time;-240;(UTC-04:00) Asuncion;Paraguay Standard Time;Paraguay Daylight Time;[01:01:0001;12:31:2008;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;3;2;6;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;3;1;6;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;1;6;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2017;12:31:2017;60;[0;23:59:59.999;9;5;6;];[0;23:59:59.999;4;2;6;];][01:01:2018;12:31:2018;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;1;6;];][01:01:2019;12:31:2019;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2020;12:31:2020;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];][01:01:2021;12:31:9999;60;[0;23:59:59.999;10;1;6;];[0;23:59:59.999;4;2;6;];];")
                    ,
                    new TimeZoneDescription(
                        19,
                        () => TimeZones.Zone19,
                        "Atlantic Standard Time",
                        @"Atlantic Standard Time;-240;(UTC-04:00) Atlantic Time (Canada);Atlantic Standard Time;Atlantic Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        20,
                        () => TimeZones.Zone20,
                        "Central Brazilian Standard Time",
                        @"Central Brazilian Standard Time;-240;(UTC-04:00) Cuiaba;Central Brazilian Standard Time;Central Brazilian Daylight Time;[01:01:0001;12:31:2006;60;[0;00:00:00;11;1;0;];[0;02:00:00;2;2;0;];][01:01:2007;12:31:2007;60;[0;00:00:00;10;2;0;];[0;00:00:00;2;5;0;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;10;3;6;];[0;00:00:00;2;3;0;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;2;6;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2017;12:31:2017;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2018;12:31:2018;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2019;12:31:2019;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2020;12:31:2020;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2021;12:31:2021;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2022;12:31:2022;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2023;12:31:2023;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2024;12:31:2024;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2025;12:31:2025;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2026;12:31:2026;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2027;12:31:2027;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2028;12:31:2028;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2029;12:31:2029;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2030;12:31:2030;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2031;12:31:2031;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2032;12:31:2032;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;2;6;];][01:01:2033;12:31:2033;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2034;12:31:2034;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2035;12:31:2035;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2036;12:31:2036;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2037;12:31:2037;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2038;12:31:2038;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2039;12:31:2039;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2040;12:31:9999;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];];")
                    ,
                    new TimeZoneDescription(
                        21,
                        () => TimeZones.Zone21,
                        "SA Western Standard Time",
                        @"SA Western Standard Time;-240;(UTC-04:00) Georgetown, La Paz, Manaus, San Juan;SA Western Standard Time;SA Western Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        22,
                        () => TimeZones.Zone22,
                        "Pacific SA Standard Time",
                        @"Pacific SA Standard Time;-240;(UTC-04:00) Santiago;Pacific SA Standard Time;Pacific SA Daylight Time;[01:01:0001;12:31:2007;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;3;2;6;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;3;5;6;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;3;2;6;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;4;1;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;8;3;6;];[0;23:59:59.999;5;1;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;9;1;6;];[0;23:59:59.999;4;5;6;];][01:01:2013;12:31:9999;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;3;2;6;];];")
                    ,
                    new TimeZoneDescription(
                        23,
                        () => TimeZones.Zone23,
                        "Newfoundland Standard Time",
                        @"Newfoundland Standard Time;-210;(UTC-03:30) Newfoundland;Newfoundland Standard Time;Newfoundland Daylight Time;[01:01:0001;12:31:2006;60;[0;00:01:00;4;1;0;];[0;00:01:00;10;5;0;];][01:01:2007;12:31:2007;60;[0;00:01:00;3;2;0;];[0;00:01:00;11;1;0;];][01:01:2008;12:31:2008;60;[0;00:01:00;3;2;0;];[0;00:01:00;11;1;0;];][01:01:2009;12:31:2009;60;[0;00:01:00;3;2;0;];[0;00:01:00;11;1;0;];][01:01:2010;12:31:2010;60;[0;00:01:00;3;2;0;];[0;00:01:00;11;1;0;];][01:01:2011;12:31:2011;60;[0;00:01:00;3;2;0;];[0;02:00:00;11;1;0;];][01:01:2012;12:31:9999;60;[0;02:00:00;3;2;0;];[0;02:00:00;11;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        24,
                        () => TimeZones.Zone24,
                        "E. South America Standard Time",
                        @"E. South America Standard Time;-180;(UTC-03:00) Brasilia;E. South America Standard Time;E. South America Daylight Time;[01:01:0001;12:31:2006;60;[0;00:00:00;11;1;0;];[0;02:00:00;2;2;0;];][01:01:2007;12:31:2007;60;[0;00:00:00;10;2;0;];[0;00:00:00;2;5;0;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;10;3;6;];[0;00:00:00;2;3;0;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;2;6;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2017;12:31:2017;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2018;12:31:2018;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2019;12:31:2019;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2020;12:31:2020;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2021;12:31:2021;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2022;12:31:2022;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2023;12:31:2023;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2024;12:31:2024;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2025;12:31:2025;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2026;12:31:2026;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2027;12:31:2027;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2028;12:31:2028;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2029;12:31:2029;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2030;12:31:2030;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2031;12:31:2031;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2032;12:31:2032;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;2;6;];][01:01:2033;12:31:2033;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2034;12:31:2034;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2035;12:31:2035;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2036;12:31:2036;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2037;12:31:2037;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2038;12:31:2038;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2039;12:31:2039;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2040;12:31:9999;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];];")
                    ,
                    new TimeZoneDescription(
                        25,
                        () => TimeZones.Zone25,
                        "Argentina Standard Time",
                        @"Argentina Standard Time;-180;(UTC-03:00) Buenos Aires;Argentina Standard Time;Argentina Daylight Time;[01:01:2007;12:31:2007;60;[0;00:00:00;12;5;0;];[0;00:00:00;1;1;1;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;10;3;6;];[0;00:00:00;3;3;0;];][01:01:2009;12:31:2009;60;[0;00:00:00;1;1;4;];[0;23:59:59.999;3;2;6;];];")
                    ,
                    new TimeZoneDescription(
                        26,
                        () => TimeZones.Zone26,
                        "SA Eastern Standard Time",
                        @"SA Eastern Standard Time;-180;(UTC-03:00) Cayenne, Fortaleza;SA Eastern Standard Time;SA Eastern Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        27,
                        () => TimeZones.Zone27,
                        "Greenland Standard Time",
                        @"Greenland Standard Time;-180;(UTC-03:00) Greenland;Greenland Standard Time;Greenland Daylight Time;[01:01:0001;12:31:2008;60;[0;02:00:00;4;1;0;];[0;02:00:00;10;5;0;];][01:01:2009;12:31:2009;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;4;6;];][01:01:2010;12:31:2010;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2011;12:31:2011;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2012;12:31:2012;60;[0;22:00:00;3;4;6;];[0;23:00:00;10;5;6;];][01:01:2013;12:31:2013;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2014;12:31:2014;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2015;12:31:2015;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;4;6;];][01:01:2016;12:31:2016;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2017;12:31:2017;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2018;12:31:2018;60;[0;22:00:00;3;4;6;];[0;23:00:00;10;5;6;];][01:01:2019;12:31:2019;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];][01:01:2020;12:31:2020;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;4;6;];][01:01:2021;12:31:9999;60;[0;22:00:00;3;5;6;];[0;23:00:00;10;5;6;];];")
                    ,
                    new TimeZoneDescription(
                        28,
                        () => TimeZones.Zone28,
                        "Montevideo Standard Time",
                        @"Montevideo Standard Time;-180;(UTC-03:00) Montevideo;Montevideo Standard Time;Montevideo Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;9;2;0;];[0;02:00:00;3;2;0;];][01:01:2007;12:31:9999;60;[0;02:00:00;10;1;0;];[0;02:00:00;3;2;0;];];")
                    ,
                    new TimeZoneDescription(
                        29,
                        () => TimeZones.Zone29,
                        "Bahia Standard Time",
                        @"Bahia Standard Time;-180;(UTC-03:00) Salvador;Bahia Standard Time;Bahia Daylight Time;[01:01:2011;12:31:2011;60;[0;23:59:59.999;10;3;6;];[0;00:00:00;1;1;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2017;12:31:2017;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2018;12:31:2018;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2019;12:31:2019;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2020;12:31:2020;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2021;12:31:2021;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2022;12:31:2022;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2023;12:31:2023;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2024;12:31:2024;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2025;12:31:2025;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2026;12:31:2026;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2027;12:31:2027;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2028;12:31:2028;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;3;6;];][01:01:2029;12:31:2029;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2030;12:31:2030;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2031;12:31:2031;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2032;12:31:2032;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;2;6;];][01:01:2033;12:31:2033;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2034;12:31:2034;60;[0;23:59:59.999;10;2;6;];[0;23:59:59.999;2;4;6;];][01:01:2035;12:31:2035;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2036;12:31:2036;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2037;12:31:2037;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2038;12:31:2038;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];][01:01:2039;12:31:2039;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;4;6;];][01:01:2040;12:31:9999;60;[0;23:59:59.999;10;3;6;];[0;23:59:59.999;2;3;6;];];")
                    ,
                    new TimeZoneDescription(
                        30,
                        () => TimeZones.Zone30,
                        "UTC-02",
                        @"UTC-02;-120;(UTC-02:00) Coordinated Universal Time-02;UTC-02;UTC-02;;"),
                    new TimeZoneDescription(
                        31,
                        () => TimeZones.Zone31,
                        "Mid-Atlantic Standard Time",
                        @"Mid-Atlantic Standard Time;-120;(UTC-02:00) Mid-Atlantic;Mid-Atlantic Standard Time;Mid-Atlantic Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;02:00:00;9;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        32,
                        () => TimeZones.Zone32,
                        "Azores Standard Time",
                        @"Azores Standard Time;-60;(UTC-01:00) Azores;Azores Standard Time;Azores Daylight Time;[01:01:0001;12:31:2012;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2013;12:31:9999;60;[0;00:00:00;3;5;0;];[0;01:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        33,
                        () => TimeZones.Zone33,
                        "Cape Verde Standard Time",
                        @"Cape Verde Standard Time;-60;(UTC-01:00) Cape Verde Is.;Cape Verde Standard Time;Cape Verde Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        34,
                        () => TimeZones.Zone34,
                        "Morocco Standard Time",
                        @"Morocco Standard Time;0;(UTC) Casablanca;Morocco Standard Time;Morocco Daylight Time;[01:01:2008;12:31:2008;60;[0;23:59:59.999;5;5;6;];[0;23:59:59.999;8;5;0;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;5;5;0;];[0;23:59:59.999;8;3;4;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;5;1;6;];[0;23:59:59.999;8;1;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;4;1;6;];[0;23:59:59.999;7;5;6;];][01:01:2012;12:31:9999;60;[0;02:00:00;4;5;0;];[0;03:00:00;9;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        35,
                        () => TimeZones.Zone35,
                        "UTC",
                        @"UTC;0;(UTC) Coordinated Universal Time;Coordinated Universal Time;Coordinated Universal Time;;")
                    ,
                    new TimeZoneDescription(
                        36,
                        () => TimeZones.Zone36,
                        "GMT Standard Time",
                        @"GMT Standard Time;0;(UTC) Dublin, Edinburgh, Lisbon, London;GMT Standard Time;GMT Daylight Time;[01:01:0001;12:31:9999;60;[0;01:00:00;3;5;0;];[0;02:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        37,
                        () => TimeZones.Zone37,
                        "Greenwich Standard Time",
                        @"Greenwich Standard Time;0;(UTC) Monrovia, Reykjavik;Greenwich Standard Time;Greenwich Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        38,
                        () => TimeZones.Zone38,
                        "W. Europe Standard Time",
                        @"W. Europe Standard Time;60;(UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna;W. Europe Standard Time;W. Europe Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        39,
                        () => TimeZones.Zone39,
                        "Central Europe Standard Time",
                        @"Central Europe Standard Time;60;(UTC+01:00) Belgrade, Bratislava, Budapest, Ljubljana, Prague;Central Europe Standard Time;Central Europe Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        40,
                        () => TimeZones.Zone40,
                        "Romance Standard Time",
                        @"Romance Standard Time;60;(UTC+01:00) Brussels, Copenhagen, Madrid, Paris;Romance Standard Time;Romance Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        41,
                        () => TimeZones.Zone41,
                        "Central European Standard Time",
                        @"Central European Standard Time;60;(UTC+01:00) Sarajevo, Skopje, Warsaw, Zagreb;Central European Standard Time;Central European Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        42,
                        () => TimeZones.Zone42,
                        "W. Central Africa Standard Time",
                        @"W. Central Africa Standard Time;60;(UTC+01:00) West Central Africa;W. Central Africa Standard Time;W. Central Africa Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        43,
                        () => TimeZones.Zone43,
                        "Namibia Standard Time",
                        @"Namibia Standard Time;60;(UTC+01:00) Windhoek;Namibia Standard Time;Namibia Daylight Time;[01:01:0001;12:31:2010;-60;[0;02:00:00;4;1;0;];[0;02:00:00;9;1;0;];][01:01:2011;12:31:9999;60;[0;02:00:00;9;1;0;];[0;02:00:00;4;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        44,
                        () => TimeZones.Zone44,
                        "Jordan Standard Time",
                        @"Jordan Standard Time;120;(UTC+02:00) Amman;Jordan Standard Time;Jordan Daylight Time;[01:01:0001;12:31:2006;60;[0;00:00:00;3;5;4;];[0;01:00:00;9;5;5;];][01:01:2007;12:31:9999;60;[0;23:59:59.999;3;5;4;];[0;01:00:00;10;5;5;];];")
                    ,
                    new TimeZoneDescription(
                        45,
                        () => TimeZones.Zone45,
                        "GTB Standard Time",
                        @"GTB Standard Time;120;(UTC+02:00) Athens, Bucharest;GTB Standard Time;GTB Daylight Time;[01:01:0001;12:31:9999;60;[0;03:00:00;3;5;0;];[0;04:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        46,
                        () => TimeZones.Zone46,
                        "Middle East Standard Time",
                        @"Middle East Standard Time;120;(UTC+02:00) Beirut;Middle East Standard Time;Middle East Daylight Time;[01:01:0001;12:31:2009;60;[0;00:00:00;3;5;0;];[0;00:00:00;10;5;0;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;3;4;6;];[0;23:59:59.999;10;5;6;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;4;6;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2017;12:31:2017;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2018;12:31:2018;60;[0;23:59:59.999;3;4;6;];[0;23:59:59.999;10;5;6;];][01:01:2019;12:31:2019;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];][01:01:2020;12:31:2020;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;4;6;];][01:01:2021;12:31:9999;60;[0;23:59:59.999;3;5;6;];[0;23:59:59.999;10;5;6;];];")
                    ,
                    new TimeZoneDescription(
                        47,
                        () => TimeZones.Zone47,
                        "Egypt Standard Time",
                        @"Egypt Standard Time;120;(UTC+02:00) Cairo;Egypt Standard Time;Egypt Daylight Time;[01:01:0001;12:31:2005;60;[0;00:00:00;4;5;5;];[0;23:59:59.999;9;5;4;];][01:01:2006;12:31:2006;60;[0;00:00:00;4;5;5;];[0;23:59:59.999;9;3;4;];][01:01:2007;12:31:2007;60;[0;23:59:59.999;4;5;4;];[0;23:59:59.999;9;1;4;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;4;5;4;];[0;23:59:59.999;8;5;4;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;4;4;4;];[0;23:59:59.999;8;3;4;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;4;5;4;];[0;23:59:59.999;9;5;4;];];")
                    ,
                    new TimeZoneDescription(
                        48,
                        () => TimeZones.Zone48,
                        "Syria Standard Time",
                        @"Syria Standard Time;120;(UTC+02:00) Damascus;Syria Standard Time;Syria Daylight Time;[01:01:0001;12:31:2006;60;[0;23:59:59.999;3;5;5;];[0;23:59:59.999;9;3;3;];][01:01:2007;12:31:2007;60;[0;23:59:59.999;3;5;4;];[0;23:59:59.999;11;1;4;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;5;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;3;5;4;];[0;23:59:59.999;10;5;4;];][01:01:2010;12:31:2010;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];][01:01:2011;12:31:2011;60;[0;23:59:59.999;3;5;4;];[0;23:59:59.999;10;5;4;];][01:01:2012;12:31:2012;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];][01:01:2013;12:31:2013;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];][01:01:2014;12:31:2014;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];][01:01:2015;12:31:2015;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];][01:01:2016;12:31:2016;60;[0;23:59:59.999;3;5;4;];[0;23:59:59.999;10;5;4;];][01:01:2017;12:31:9999;60;[0;23:59:59.999;4;1;4;];[0;23:59:59.999;10;5;4;];];")
                    ,
                    new TimeZoneDescription(
                        49,
                        () => TimeZones.Zone49,
                        "E. Europe Standard Time",
                        @"E. Europe Standard Time;120;(UTC+02:00) E. Europe;E. Europe Standard Time;E. Europe Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        50,
                        () => TimeZones.Zone50,
                        "South Africa Standard Time",
                        @"South Africa Standard Time;120;(UTC+02:00) Harare, Pretoria;South Africa Standard Time;South Africa Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        51,
                        () => TimeZones.Zone51,
                        "FLE Standard Time",
                        @"FLE Standard Time;120;(UTC+02:00) Helsinki, Kyiv, Riga, Sofia, Tallinn, Vilnius;FLE Standard Time;FLE Daylight Time;[01:01:0001;12:31:9999;60;[0;03:00:00;3;5;0;];[0;04:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        52,
                        () => TimeZones.Zone52,
                        "Turkey Standard Time",
                        @"Turkey Standard Time;120;(UTC+02:00) Istanbul;Turkey Standard Time;Turkey Daylight Time;[01:01:0001;12:31:2010;60;[0;03:00:00;3;5;0;];[0;04:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;03:00:00;3;5;1;];[0;04:00:00;10;5;0;];][01:01:2012;12:31:9999;60;[0;03:00:00;3;5;0;];[0;04:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        53,
                        () => TimeZones.Zone53,
                        "Israel Standard Time",
                        @"Israel Standard Time;120;(UTC+02:00) Jerusalem;Jerusalem Standard Time;Jerusalem Daylight Time;[01:01:2005;12:31:2005;60;[0;02:00:00;4;1;5;];[0;02:00:00;10;2;0;];][01:01:2006;12:31:2006;60;[0;02:00:00;3;5;5;];[0;02:00:00;10;1;0;];][01:01:2007;12:31:2007;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;3;0;];][01:01:2008;12:31:2008;60;[0;02:00:00;3;5;5;];[0;02:00:00;10;1;0;];][01:01:2009;12:31:2009;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;5;0;];][01:01:2010;12:31:2010;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;2;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;4;1;5;];[0;02:00:00;10;1;0;];][01:01:2012;12:31:2012;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;4;0;];][01:01:2013;12:31:2013;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;2;0;];][01:01:2014;12:31:2014;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;4;0;];][01:01:2015;12:31:2015;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;3;0;];][01:01:2016;12:31:2016;60;[0;02:00:00;4;1;5;];[0;02:00:00;10;2;0;];][01:01:2017;12:31:2017;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;4;0;];][01:01:2018;12:31:2018;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;3;0;];][01:01:2019;12:31:2019;60;[0;02:00:00;3;5;5;];[0;02:00:00;10;1;0;];][01:01:2020;12:31:2020;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;4;0;];][01:01:2021;12:31:2021;60;[0;02:00:00;3;5;5;];[0;02:00:00;9;2;0;];][01:01:2022;12:31:2022;60;[0;02:00:00;4;1;5;];[0;02:00:00;10;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        54,
                        () => TimeZones.Zone54,
                        "Arabic Standard Time",
                        @"Arabic Standard Time;180;(UTC+03:00) Baghdad;Arabic Standard Time;Arabic Daylight Time;[01:01:0001;12:31:2006;60;[0;03:00:00;4;1;0;];[0;04:00:00;10;1;0;];][01:01:2007;12:31:2007;60;[0;03:00:00;4;1;0;];[0;04:00:00;10;1;1;];];")
                    ,
                    new TimeZoneDescription(
                        55,
                        () => TimeZones.Zone55,
                        "Kaliningrad Standard Time",
                        @"Kaliningrad Standard Time;180;(UTC+03:00) Kaliningrad, Minsk;Kaliningrad Standard Time;Kaliningrad Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        56,
                        () => TimeZones.Zone56,
                        "Arab Standard Time",
                        @"Arab Standard Time;180;(UTC+03:00) Kuwait, Riyadh;Arab Standard Time;Arab Daylight Time;;"),
                    new TimeZoneDescription(
                        57,
                        () => TimeZones.Zone57,
                        "E. Africa Standard Time",
                        @"E. Africa Standard Time;180;(UTC+03:00) Nairobi;E. Africa Standard Time;E. Africa Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        58,
                        () => TimeZones.Zone58,
                        "Iran Standard Time",
                        @"Iran Standard Time;210;(UTC+03:30) Tehran;Iran Standard Time;Iran Daylight Time;[01:01:0001;12:31:2005;60;[0;02:00:00;3;1;0;];[0;02:00:00;9;4;2;];][01:01:2008;12:31:2008;60;[0;23:59:59.999;3;3;4;];[0;23:59:59.999;9;3;6;];][01:01:2009;12:31:9999;60;[0;23:59:59.999;3;3;6;];[0;23:59:59.999;9;3;1;];];")
                    ,
                    new TimeZoneDescription(
                        59,
                        () => TimeZones.Zone59,
                        "Arabian Standard Time",
                        @"Arabian Standard Time;240;(UTC+04:00) Abu Dhabi, Muscat;Arabian Standard Time;Arabian Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        60,
                        () => TimeZones.Zone60,
                        "Azerbaijan Standard Time",
                        @"Azerbaijan Standard Time;240;(UTC+04:00) Baku;Azerbaijan Standard Time;Azerbaijan Daylight Time;[01:01:0001;12:31:9999;60;[0;04:00:00;3;5;0;];[0;05:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        61,
                        () => TimeZones.Zone61,
                        "Russian Standard Time",
                        @"Russian Standard Time;240;(UTC+04:00) Moscow, St. Petersburg, Volgograd;Russian Standard Time;Russian Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        62,
                        () => TimeZones.Zone62,
                        "Mauritius Standard Time",
                        @"Mauritius Standard Time;240;(UTC+04:00) Port Louis;Mauritius Standard Time;Mauritius Daylight Time;[01:01:2008;12:31:2008;60;[0;02:00:00;10;5;0;];[0;00:00:00;1;1;2;];][01:01:2009;12:31:2009;60;[0;00:00:00;1;1;4;];[0;02:00:00;3;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        63,
                        () => TimeZones.Zone63,
                        "Georgian Standard Time",
                        @"Georgian Standard Time;240;(UTC+04:00) Tbilisi;Georgian Standard Time;Georgian Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        64,
                        () => TimeZones.Zone64,
                        "Caucasus Standard Time",
                        @"Caucasus Standard Time;240;(UTC+04:00) Yerevan;Caucasus Standard Time;Caucasus Daylight Time;[01:01:0001;12:31:2011;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        65,
                        () => TimeZones.Zone65,
                        "Afghanistan Standard Time",
                        @"Afghanistan Standard Time;270;(UTC+04:30) Kabul;Afghanistan Standard Time;Afghanistan Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        66,
                        () => TimeZones.Zone66,
                        "Pakistan Standard Time",
                        @"Pakistan Standard Time;300;(UTC+05:00) Islamabad, Karachi;Pakistan Standard Time;Pakistan Daylight Time;[01:01:2008;12:31:2008;60;[0;23:59:59.999;5;5;6;];[0;23:59:59.999;10;5;5;];][01:01:2009;12:31:2009;60;[0;23:59:59.999;4;2;2;];[0;23:59:59.999;10;5;6;];];")
                    ,
                    new TimeZoneDescription(
                        67,
                        () => TimeZones.Zone67,
                        "West Asia Standard Time",
                        @"West Asia Standard Time;300;(UTC+05:00) Tashkent;West Asia Standard Time;West Asia Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        68,
                        () => TimeZones.Zone68,
                        "India Standard Time",
                        @"India Standard Time;330;(UTC+05:30) Chennai, Kolkata, Mumbai, New Delhi;India Standard Time;India Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        69,
                        () => TimeZones.Zone69,
                        "Sri Lanka Standard Time",
                        @"Sri Lanka Standard Time;330;(UTC+05:30) Sri Jayawardenepura;Sri Lanka Standard Time;Sri Lanka Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        70,
                        () => TimeZones.Zone70,
                        "Nepal Standard Time",
                        @"Nepal Standard Time;345;(UTC+05:45) Kathmandu;Nepal Standard Time;Nepal Daylight Time;;"),
                    new TimeZoneDescription(
                        71,
                        () => TimeZones.Zone71,
                        "Central Asia Standard Time",
                        @"Central Asia Standard Time;360;(UTC+06:00) Astana;Central Asia Standard Time;Central Asia Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        72,
                        () => TimeZones.Zone72,
                        "Bangladesh Standard Time",
                        @"Bangladesh Standard Time;360;(UTC+06:00) Dhaka;Bangladesh Standard Time;Bangladesh Daylight Time;[01:01:2009;12:31:2009;60;[0;23:00:00;6;3;5;];[0;23:59:00;12;5;4;];];")
                    ,
                    new TimeZoneDescription(
                        73,
                        () => TimeZones.Zone73,
                        "Ekaterinburg Standard Time",
                        @"Ekaterinburg Standard Time;360;(UTC+06:00) Ekaterinburg;Ekaterinburg Standard Time;Ekaterinburg Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        74,
                        () => TimeZones.Zone74,
                        "Myanmar Standard Time",
                        @"Myanmar Standard Time;390;(UTC+06:30) Yangon (Rangoon);Myanmar Standard Time;Myanmar Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        75,
                        () => TimeZones.Zone75,
                        "SE Asia Standard Time",
                        @"SE Asia Standard Time;420;(UTC+07:00) Bangkok, Hanoi, Jakarta;SE Asia Standard Time;SE Asia Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        76,
                        () => TimeZones.Zone76,
                        "N. Central Asia Standard Time",
                        @"N. Central Asia Standard Time;420;(UTC+07:00) Novosibirsk;N. Central Asia Standard Time;N. Central Asia Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        77,
                        () => TimeZones.Zone77,
                        "China Standard Time",
                        @"China Standard Time;480;(UTC+08:00) Beijing, Chongqing, Hong Kong, Urumqi;China Standard Time;China Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        78,
                        () => TimeZones.Zone78,
                        "North Asia Standard Time",
                        @"North Asia Standard Time;480;(UTC+08:00) Krasnoyarsk;North Asia Standard Time;North Asia Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        79,
                        () => TimeZones.Zone79,
                        "Singapore Standard Time",
                        @"Singapore Standard Time;480;(UTC+08:00) Kuala Lumpur, Singapore;Malay Peninsula Standard Time;Malay Peninsula Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        80,
                        () => TimeZones.Zone80,
                        "W. Australia Standard Time",
                        @"W. Australia Standard Time;480;(UTC+08:00) Perth;W. Australia Standard Time;W. Australia Daylight Time;[01:01:2006;12:31:2006;60;[0;02:00:00;12;1;0;];[0;00:00:00;1;1;0;];][01:01:2007;12:31:2007;60;[0;02:00:00;10;5;0;];[0;03:00:00;3;5;0;];][01:01:2008;12:31:2008;60;[0;02:00:00;10;5;0;];[0;03:00:00;3;5;0;];][01:01:2009;12:31:2009;60;[0;00:00:00;1;1;4;];[0;03:00:00;3;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        81,
                        () => TimeZones.Zone81,
                        "Taipei Standard Time",
                        @"Taipei Standard Time;480;(UTC+08:00) Taipei;Taipei Standard Time;Taipei Daylight Time;;"),
                    new TimeZoneDescription(
                        82,
                        () => TimeZones.Zone82,
                        "Ulaanbaatar Standard Time",
                        @"Ulaanbaatar Standard Time;480;(UTC+08:00) Ulaanbaatar;Ulaanbaatar Standard Time;Ulaanbaatar Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        83,
                        () => TimeZones.Zone83,
                        "North Asia East Standard Time",
                        @"North Asia East Standard Time;540;(UTC+09:00) Irkutsk;North Asia East Standard Time;North Asia East Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        84,
                        () => TimeZones.Zone84,
                        "Tokyo Standard Time",
                        @"Tokyo Standard Time;540;(UTC+09:00) Osaka, Sapporo, Tokyo;Tokyo Standard Time;Tokyo Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        85,
                        () => TimeZones.Zone85,
                        "Korea Standard Time",
                        @"Korea Standard Time;540;(UTC+09:00) Seoul;Korea Standard Time;Korea Daylight Time;;"),
                    new TimeZoneDescription(
                        86,
                        () => TimeZones.Zone86,
                        "Cen. Australia Standard Time",
                        @"Cen. Australia Standard Time;570;(UTC+09:30) Adelaide;Cen. Australia Standard Time;Cen. Australia Daylight Time;[01:01:0001;12:31:2007;60;[0;02:00:00;10;5;0;];[0;03:00:00;3;5;0;];][01:01:2008;12:31:9999;60;[0;02:00:00;10;1;0;];[0;03:00:00;4;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        87,
                        () => TimeZones.Zone87,
                        "AUS Central Standard Time",
                        @"AUS Central Standard Time;570;(UTC+09:30) Darwin;AUS Central Standard Time;AUS Central Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        88,
                        () => TimeZones.Zone88,
                        "E. Australia Standard Time",
                        @"E. Australia Standard Time;600;(UTC+10:00) Brisbane;E. Australia Standard Time;E. Australia Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        89,
                        () => TimeZones.Zone89,
                        "AUS Eastern Standard Time",
                        @"AUS Eastern Standard Time;600;(UTC+10:00) Canberra, Melbourne, Sydney;AUS Eastern Standard Time;AUS Eastern Daylight Time;[01:01:0001;12:31:2007;60;[0;02:00:00;10;5;0;];[0;03:00:00;3;5;0;];][01:01:2008;12:31:9999;60;[0;02:00:00;10;1;0;];[0;03:00:00;4;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        90,
                        () => TimeZones.Zone90,
                        "West Pacific Standard Time",
                        @"West Pacific Standard Time;600;(UTC+10:00) Guam, Port Moresby;West Pacific Standard Time;West Pacific Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        91,
                        () => TimeZones.Zone91,
                        "Tasmania Standard Time",
                        @"Tasmania Standard Time;600;(UTC+10:00) Hobart;Tasmania Standard Time;Tasmania Daylight Time;[01:01:0001;12:31:2007;60;[0;02:00:00;10;1;0;];[0;03:00:00;3;5;0;];][01:01:2008;12:31:9999;60;[0;02:00:00;10;1;0;];[0;03:00:00;4;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        92,
                        () => TimeZones.Zone92,
                        "Yakutsk Standard Time",
                        @"Yakutsk Standard Time;600;(UTC+10:00) Yakutsk;Yakutsk Standard Time;Yakutsk Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        93,
                        () => TimeZones.Zone93,
                        "Central Pacific Standard Time",
                        @"Central Pacific Standard Time;660;(UTC+11:00) Solomon Is., New Caledonia;Central Pacific Standard Time;Central Pacific Daylight Time;;")
                    ,
                    new TimeZoneDescription(
                        94,
                        () => TimeZones.Zone94,
                        "Vladivostok Standard Time",
                        @"Vladivostok Standard Time;660;(UTC+11:00) Vladivostok;Vladivostok Standard Time;Vladivostok Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        95,
                        () => TimeZones.Zone95,
                        "New Zealand Standard Time",
                        @"New Zealand Standard Time;720;(UTC+12:00) Auckland, Wellington;New Zealand Standard Time;New Zealand Daylight Time;[01:01:0001;12:31:2006;60;[0;02:00:00;10;1;0;];[0;03:00:00;3;3;0;];][01:01:2007;12:31:2007;60;[0;02:00:00;9;5;0;];[0;03:00:00;3;3;0;];][01:01:2008;12:31:9999;60;[0;02:00:00;9;5;0;];[0;03:00:00;4;1;0;];];")
                    ,
                    new TimeZoneDescription(
                        96,
                        () => TimeZones.Zone96,
                        "UTC+12",
                        @"UTC+12;720;(UTC+12:00) Coordinated Universal Time+12;UTC+12;UTC+12;;"),
                    new TimeZoneDescription(
                        97,
                        () => TimeZones.Zone97,
                        "Fiji Standard Time",
                        @"Fiji Standard Time;720;(UTC+12:00) Fiji;Fiji Standard Time;Fiji Daylight Time;[01:01:2009;12:31:2009;60;[0;02:00:00;11;5;0;];[0;00:00:00;1;1;4;];][01:01:2010;12:31:2010;60;[0;02:00:00;10;4;0;];[0;03:00:00;3;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;10;4;0;];[0;03:00:00;3;1;0;];][01:01:2012;12:31:2012;60;[0;02:00:00;10;3;0;];[0;03:00:00;1;4;0;];][01:01:2013;12:31:2013;60;[0;02:00:00;10;4;0;];[0;03:00:00;1;3;0;];][01:01:2014;12:31:9999;60;[0;02:00:00;10;4;0;];[0;03:00:00;1;4;0;];];")
                    ,
                    new TimeZoneDescription(
                        98,
                        () => TimeZones.Zone98,
                        "Magadan Standard Time",
                        @"Magadan Standard Time;720;(UTC+12:00) Magadan;Magadan Standard Time;Magadan Daylight Time;[01:01:0001;12:31:2010;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];][01:01:2011;12:31:2011;60;[0;02:00:00;3;5;0;];[0;00:00:00;1;1;6;];];")
                    ,
                    new TimeZoneDescription(
                        99,
                        () => TimeZones.Zone99,
                        "Kamchatka Standard Time",
                        @"Kamchatka Standard Time;720;(UTC+12:00) Petropavlovsk-Kamchatsky - Old;Kamchatka Standard Time;Kamchatka Daylight Time;[01:01:0001;12:31:9999;60;[0;02:00:00;3;5;0;];[0;03:00:00;10;5;0;];];")
                    ,
                    new TimeZoneDescription(
                        100,
                        () => TimeZones.Zone100,
                        "Tonga Standard Time",
                        @"Tonga Standard Time;780;(UTC+13:00) Nuku'alofa;Tonga Standard Time;Tonga Daylight Time;;"),
                    new TimeZoneDescription(
                        101,
                        () => TimeZones.Zone101,
                        "Samoa Standard Time",
                        @"Samoa Standard Time;780;(UTC+13:00) Samoa;Samoa Standard Time;Samoa Daylight Time;[01:01:2010;12:31:2010;60;[0;23:59:59.999;9;5;6;];[0;00:00:00;1;1;5;];][01:01:2011;12:31:2011;60;[0;00:00:00;9;5;0;];[0;01:00:00;4;1;0;];][01:01:2012;12:31:9999;60;[0;00:00:00;9;5;0;];[0;01:00:00;4;1;0;];];")
                };
            ZonesDescriptionsById = AllZonesDescriptions.ToDictionary(description => description.Id);
        }

        public static TimeZoneInfo GetTimeZoneInfoById(int id)
        {
            if (!ZonesDescriptionsById.ContainsKey(id))
                throw new ArgumentOutOfRangeException("id", "Wrong time zone id");
            return ZonesDescriptionsById[id].TimeZoneInfo;
        }
    }
}