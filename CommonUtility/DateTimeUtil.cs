using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.DataVisualization.Charting;

namespace CommonUtility
{
    public enum TimeZones
    {
        /// <summary>
        /// NoTimeZone is used as a flag to indicate do not perform any time conversion
        /// </summary>
        NoTimeZone = 0,
        DatelineStandardTime = 1,
        UTC11 = 2,
        HawaiianStandardTime = 3,
        AlaskanStandardTime = 4,
        PacificStandardTimeMexico = 5,
        PacificStandardTime = 6,
        USMountainStandardTime = 7,
        MountainStandardTimeMexico = 8,
        MountainStandardTime = 9,
        CentralAmericaStandardTime = 10,
        CentralStandardTime = 11,
        CentralStandardTimeMexico = 12,
        CanadaCentralStandardTime = 13,
        SAPacificStandardTime = 14,
        EasternStandardTime = 15,
        USEasternStandardTime = 16,
        VenezuelaStandardTime = 17,
        ParaguayStandardTime = 18,
        AtlanticStandardTime = 19,
        CentralBrazilianStandardTime = 20,
        SAWesternStandardTime = 21,
        PacificSAStandardTime = 22,
        NewfoundlandStandardTime = 23,
        ESouthAmericaStandardTime = 24,
        ArgentinaStandardTime = 25,
        SAEasternStandardTime = 26,
        GreenlandStandardTime = 27,
        MontevideoStandardTime = 28,
        BahiaStandardTime = 29,
        UTC02 = 30,
        MidAtlanticStandardTime = 31,
        AzoresStandardTime = 32,
        CapeVerdeStandardTime = 33,
        MoroccoStandardTime = 34,
        UTC = 35,
        GMTStandardTime = 36,
        GreenwichStandardTime = 37,
        WEuropeStandardTime = 38,
        CentralEuropeStandardTime = 39,
        RomanceStandardTime = 40,
        CentralEuropeanStandardTime = 41,
        WCentralAfricaStandardTime = 42,
        NamibiaStandardTime = 43,
        GTBStandardTime = 44,
        MiddleEastStandardTime = 45,
        EgyptStandardTime = 46,
        SyriaStandardTime = 47,
        EEuropeStandardTime = 48,
        SouthAfricaStandardTime = 49,
        FLEStandardTime = 50,
        TurkeyStandardTime = 51,
        IsraelStandardTime = 52,
        LibyaStandardTime = 53,
        JordanStandardTime = 54,
        ArabicStandardTime = 55,
        KaliningradStandardTime = 56,
        ArabStandardTime = 57,
        EAfricaStandardTime = 58,
        IranStandardTime = 59,
        ArabianStandardTime = 60,
        AzerbaijanStandardTime = 61,
        RussianStandardTime = 62,
        MauritiusStandardTime = 63,
        GeorgianStandardTime = 64,
        CaucasusStandardTime = 65,
        AfghanistanStandardTime = 66,
        WestAsiaStandardTime = 67,
        PakistanStandardTime = 68,
        IndiaStandardTime = 69,
        SriLankaStandardTime = 70,
        NepalStandardTime = 71,
        CentralAsiaStandardTime = 72,
        BangladeshStandardTime = 73,
        EkaterinburgStandardTime = 74,
        MyanmarStandardTime = 75,
        SEAsiaStandardTime = 76,
        NCentralAsiaStandardTime = 77,
        ChinaStandardTime = 78,
        NorthAsiaStandardTime = 79,
        SingaporeStandardTime = 80,
        WAustraliaStandardTime = 81,
        TaipeiStandardTime = 82,
        UlaanbaatarStandardTime = 83,
        NorthAsiaEastStandardTime = 84,
        TokyoStandardTime = 85,
        KoreaStandardTime = 86,
        CenAustraliaStandardTime = 87,
        AUSCentralStandardTime = 88,
        EAustraliaStandardTime = 89,
        AUSEasternStandardTime = 90,
        WestPacificStandardTime = 91,
        TasmaniaStandardTime = 92,
        YakutskStandardTime = 93,
        CentralPacificStandardTime = 94,
        VladivostokStandardTime = 95,
        NewZealandStandardTime = 96,
        UTC12 = 97,
        FijiStandardTime = 98,
        MagadanStandardTime = 99,
        KamchatkaStandardTime = 100,
        TongaStandardTime = 101,
        SamoaStandardTime = 102
    }

    public static class DateTimeUtil
    {
        /// <summary>
        /// contains system time zone names
        /// </summary>
        public static Dictionary<TimeZones, string> TimeZoneDisplayNames = new Dictionary<TimeZones, string>();
        public const string DATERANGE_ERRORMESSAGE = "The \"From\" date cannot be greater than the \"To\" date";


        static DateTimeUtil()
        {
            TimeZoneDisplayNames.Add(TimeZones.DatelineStandardTime, "Dateline Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.UTC11, "UTC-11");
            TimeZoneDisplayNames.Add(TimeZones.HawaiianStandardTime, "Hawaiian Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AlaskanStandardTime, "Alaskan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.PacificStandardTimeMexico, "Pacific Standard Time (Mexico)");
            TimeZoneDisplayNames.Add(TimeZones.PacificStandardTime, "Pacific Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.USMountainStandardTime, "US Mountain Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MountainStandardTimeMexico, "Mountain Standard Time (Mexico)");
            TimeZoneDisplayNames.Add(TimeZones.MountainStandardTime, "Mountain Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralAmericaStandardTime, "Central America Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralStandardTime, "Central Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralStandardTimeMexico, "Central Standard Time (Mexico)");
            TimeZoneDisplayNames.Add(TimeZones.CanadaCentralStandardTime, "Canada Central Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SAPacificStandardTime, "SA Pacific Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EasternStandardTime, "Eastern Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.USEasternStandardTime, "US Eastern Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.VenezuelaStandardTime, "Venezuela Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ParaguayStandardTime, "Paraguay Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AtlanticStandardTime, "Atlantic Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralBrazilianStandardTime, "Central Brazilian Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SAWesternStandardTime, "SA Western Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.PacificSAStandardTime, "Pacific SA Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NewfoundlandStandardTime, "Newfoundland Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ESouthAmericaStandardTime, "E. South America Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ArgentinaStandardTime, "Argentina Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SAEasternStandardTime, "SA Eastern Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.GreenlandStandardTime, "Greenland Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MontevideoStandardTime, "Montevideo Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.BahiaStandardTime, "Bahia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.UTC02, "UTC-02");
            TimeZoneDisplayNames.Add(TimeZones.MidAtlanticStandardTime, "Mid-Atlantic Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AzoresStandardTime, "Azores Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CapeVerdeStandardTime, "Cape Verde Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MoroccoStandardTime, "Morocco Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.UTC, "UTC");
            TimeZoneDisplayNames.Add(TimeZones.GMTStandardTime, "GMT Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.GreenwichStandardTime, "Greenwich Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.WEuropeStandardTime, "W. Europe Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralEuropeStandardTime, "Central Europe Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.RomanceStandardTime, "Romance Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralEuropeanStandardTime, "Central European Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.WCentralAfricaStandardTime, "W. Central Africa Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NamibiaStandardTime, "Namibia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.GTBStandardTime, "GTB Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MiddleEastStandardTime, "Middle East Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EgyptStandardTime, "Egypt Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SyriaStandardTime, "Syria Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EEuropeStandardTime, "E. Europe Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SouthAfricaStandardTime, "South Africa Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.FLEStandardTime, "FLE Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.TurkeyStandardTime, "Turkey Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.IsraelStandardTime, "Israel Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.LibyaStandardTime, "Libya Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.JordanStandardTime, "Jordan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ArabicStandardTime, "Arabic Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.KaliningradStandardTime, "Kaliningrad Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ArabStandardTime, "Arab Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EAfricaStandardTime, "E. Africa Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.IranStandardTime, "Iran Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ArabianStandardTime, "Arabian Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AzerbaijanStandardTime, "Azerbaijan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.RussianStandardTime, "Russian Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MauritiusStandardTime, "Mauritius Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.GeorgianStandardTime, "Georgian Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CaucasusStandardTime, "Caucasus Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AfghanistanStandardTime, "Afghanistan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.WestAsiaStandardTime, "West Asia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.PakistanStandardTime, "Pakistan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.IndiaStandardTime, "India Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SriLankaStandardTime, "Sri Lanka Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NepalStandardTime, "Nepal Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralAsiaStandardTime, "Central Asia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.BangladeshStandardTime, "Bangladesh Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EkaterinburgStandardTime, "Ekaterinburg Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MyanmarStandardTime, "Myanmar Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SEAsiaStandardTime, "SE Asia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NCentralAsiaStandardTime, "N. Central Asia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.ChinaStandardTime, "China Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NorthAsiaStandardTime, "North Asia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SingaporeStandardTime, "Singapore Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.WAustraliaStandardTime, "W. Australia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.TaipeiStandardTime, "Taipei Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.UlaanbaatarStandardTime, "Ulaanbaatar Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NorthAsiaEastStandardTime, "North Asia East Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.TokyoStandardTime, "Tokyo Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.KoreaStandardTime, "Korea Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CenAustraliaStandardTime, "Cen. Australia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AUSCentralStandardTime, "AUS Central Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.EAustraliaStandardTime, "E. Australia Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.AUSEasternStandardTime, "AUS Eastern Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.WestPacificStandardTime, "West Pacific Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.TasmaniaStandardTime, "Tasmania Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.YakutskStandardTime, "Yakutsk Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.CentralPacificStandardTime, "Central Pacific Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.VladivostokStandardTime, "Vladivostok Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.NewZealandStandardTime, "New Zealand Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.UTC12, "UTC+12");
            TimeZoneDisplayNames.Add(TimeZones.FijiStandardTime, "Fiji Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.MagadanStandardTime, "Magadan Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.KamchatkaStandardTime, "Kamchatka Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.TongaStandardTime, "Tonga Standard Time");
            TimeZoneDisplayNames.Add(TimeZones.SamoaStandardTime, "Samoa Standard Time");
        }

        /// <summary>
        /// Converts PST datetime to target time zone datetime
        /// </summary>
        /// <param name="pstTime">PST date time</param>
        /// <param name="targetTimeZone">target timezone to convert PST date time to</param>
        /// <returns></returns>
        public static DateTime ConvertPSTToUserTime(this DateTime pstTime, TimeZones targetTimeZone)
        {
            DateTime date = pstTime;

            if (targetTimeZone != TimeZones.NoTimeZone)
            {
                TimeZoneInfo LoggedonUserTimeZone = TimeZoneInfo.FindSystemTimeZoneById(DateTimeUtil.TimeZoneDisplayNames[targetTimeZone]);
                TimeZoneInfo SystemTimeZone = TimeZoneInfo.FindSystemTimeZoneById(DateTimeUtil.TimeZoneDisplayNames[TimeZones.PacificStandardTime]);
                if (!SystemTimeZone.IsInvalidTime(pstTime))
                {
                    date = TimeZoneInfo.ConvertTime(pstTime, SystemTimeZone, LoggedonUserTimeZone);
                }
            }

            return date;
        }

        /// <summary>
        /// Converts user date time to PST date time
        /// </summary>
        /// <param name="userTime">user date time</param>
        /// <param name="userTimeZone">user time zone</param>
        /// <returns></returns>
        public static DateTime ConvertUserTimeToPST(this DateTime userTime, TimeZones userTimeZone)
        {
            DateTime date = userTime;
            TimeZoneInfo LoggedonUserTimeZone = TimeZoneInfo.FindSystemTimeZoneById(DateTimeUtil.TimeZoneDisplayNames[userTimeZone]);
            TimeZoneInfo SystemTimeZone = TimeZoneInfo.FindSystemTimeZoneById(DateTimeUtil.TimeZoneDisplayNames[TimeZones.PacificStandardTime]);
            if (!LoggedonUserTimeZone.IsInvalidTime(userTime))
            {
                 date = TimeZoneInfo.ConvertTime(userTime, LoggedonUserTimeZone, SystemTimeZone);
            }
            return date;
        }
        public static DateTime AddDate(int period, DateTimeIntervalType interval, DateTime dateTime)
        {
            switch (interval)
            {
                case DateTimeIntervalType.Years:
                    return dateTime.AddYears(period);
                case DateTimeIntervalType.Months:
                    return dateTime.AddMonths(period);
                case DateTimeIntervalType.Days:
                    return dateTime.AddDays(period);
                case DateTimeIntervalType.Hours:
                    return dateTime.AddHours(period);
                case DateTimeIntervalType.Minutes:
                    return dateTime.AddMinutes(period);
                case DateTimeIntervalType.Seconds:
                    return dateTime.AddSeconds(period);
                default:
                    return dateTime;
            }
        }
        public static bool ValidateRangeDates(string startDate, string endDate)
        {
            DateTime fromDate;
            DateTime toDate;

            if ((!string.IsNullOrWhiteSpace(startDate) && DateTime.TryParse(startDate, out fromDate)) &&
                (!string.IsNullOrWhiteSpace(endDate) && DateTime.TryParse(endDate, out toDate)))
            {
                //begin date cannot be greater than the end date.
                if (fromDate.CompareTo(toDate) > 0)
                    return false;
            }

            return true;
        }
    }
}
