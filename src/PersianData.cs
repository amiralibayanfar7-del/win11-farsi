using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Win11Farsi
{
    public static class PersianDateHelper
    {
        private static readonly PersianCalendar Pc = new PersianCalendar();

        private static readonly string[] MonthNames =
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };

        private static readonly string[] DayNames =
        {
            "یکشنبه", "دوشنبه", "سه‌شنبه", "چهارشنبه", "پنج‌شنبه", "جمعه", "شنبه"
        };

        public static string ToPersianDigits(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var sb = new StringBuilder(input.Length);
            foreach (char ch in input)
            {
                if (ch >= '0' && ch <= '9')
                    sb.Append((char)('۰' + (ch - '0')));
                else
                    sb.Append(ch);
            }
            return sb.ToString();
        }

        public static string ToPersianDigits(int value)
        {
            return ToPersianDigits(value.ToString(CultureInfo.InvariantCulture));
        }

        public static string GetFullPersianDate(DateTime dt)
        {
            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            int d = Pc.GetDayOfMonth(dt);
            string dow = DayNames[(int)dt.DayOfWeek];
            return string.Format("{0}، {1} {2} {3}", dow, ToPersianDigits(d), MonthNames[m - 1], ToPersianDigits(y));
        }

        public static string GetShortPersianDate(DateTime dt)
        {
            int y = Pc.GetYear(dt);
            int m = Pc.GetMonth(dt);
            int d = Pc.GetDayOfMonth(dt);
            return string.Format("{0} {1} {2}", ToPersianDigits(d), MonthNames[m - 1], ToPersianDigits(y));
        }

        public static string GetPersianTime(DateTime dt, bool withSeconds = false)
        {
            string fmt = withSeconds ? dt.ToString("HH:mm:ss", CultureInfo.InvariantCulture) : dt.ToString("HH:mm", CultureInfo.InvariantCulture);
            return ToPersianDigits(fmt);
        }

        public static void GetYearMonthDay(DateTime dt, out int year, out int month, out int day)
        {
            year = Pc.GetYear(dt);
            month = Pc.GetMonth(dt);
            day = Pc.GetDayOfMonth(dt);
        }

        public static string GetMonthName(int month)
        {
            if (month < 1 || month > 12) return "";
            return MonthNames[month - 1];
        }

        public static int GetDaysInMonth(int year, int month)
        {
            return Pc.GetDaysInMonth(year, month);
        }

        public static int GetFirstDayOfWeekOffset(int year, int month)
        {
            DateTime first = Pc.ToDateTime(year, month, 1, 12, 0, 0, 0);
            int dow = (int)first.DayOfWeek;
            return (dow + 1) % 7;
        }
    }

    public class TodoItem
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public bool Done { get; set; }
    }

    public class AppConfig
    {
        public string Theme { get; set; }
        public string BarPosition { get; set; }
        public bool EnableLiveWallpaper { get; set; }
        public bool ShowSeconds { get; set; }
        public string CityName { get; set; }
        public double CityLat { get; set; }
        public double CityLon { get; set; }
        public List<TodoItem> Todos { get; set; }

        public AppConfig()
        {
            Theme = "BloomBlue";
            BarPosition = "Bottom";
            EnableLiveWallpaper = false;
            ShowSeconds = false;
            CityName = "تهران";
            CityLat = 35.6892;
            CityLon = 51.3890;
            Todos = new List<TodoItem>();
        }
    }

    public static class ConfigStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Win11Farsi");

        private static readonly string FilePath = Path.Combine(FolderPath, "config.json");
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        public static AppConfig Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string text = File.ReadAllText(FilePath, Encoding.UTF8);
                    var cfg = Json.Deserialize<AppConfig>(text);
                    if (cfg != null)
                    {
                        if (cfg.Todos == null) cfg.Todos = new List<TodoItem>();
                        return cfg;
                    }
                }
            }
            catch { }

            var def = new AppConfig();
            def.Todos.Add(new TodoItem { Id = Guid.NewGuid().ToString("N"), Text = "خوش آمدید به ویندوز ۱۱ فارسی!", Done = false });
            return def;
        }

        public static void Save(AppConfig cfg)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                string text = Json.Serialize(cfg);
                File.WriteAllText(FilePath, text, Encoding.UTF8);
            }
            catch { }
        }
    }

    public class WeatherInfo
    {
        public bool Success { get; set; }
        public string TempText { get; set; }
        public string Condition { get; set; }
        public string WindText { get; set; }
        public string HumidityText { get; set; }
        public string IconGlyph { get; set; }

        public WeatherInfo()
        {
            TempText = "--°";
            Condition = "در حال دریافت...";
            WindText = "";
            HumidityText = "";
            IconGlyph = "☀";
        }
    }

    public static class WeatherService
    {
        public static readonly Dictionary<string, Tuple<double, double>> Cities = new Dictionary<string, Tuple<double, double>>
        {
            { "تهران", Tuple.Create(35.6892, 51.3890) },
            { "مشهد", Tuple.Create(36.2605, 59.6168) },
            { "اصفهان", Tuple.Create(32.6539, 51.6660) },
            { "شیراز", Tuple.Create(29.5918, 52.5837) },
            { "تبریز", Tuple.Create(38.0962, 46.2738) },
            { "کرج", Tuple.Create(35.8400, 50.9391) },
            { "اهواز", Tuple.Create(31.3183, 48.6706) },
            { "رشت", Tuple.Create(37.2808, 49.5832) }
        };

        public static async Task<WeatherInfo> FetchAsync(double lat, double lon)
        {
            return await Task.Run(() =>
            {
                var info = new WeatherInfo();
                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | (SecurityProtocolType)3072;
                    string url = string.Format(
                        CultureInfo.InvariantCulture,
                        "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m&timezone=auto",
                        lat, lon);

                    using (var client = new WebClient())
                    {
                        client.Encoding = Encoding.UTF8;
                        client.Headers.Add("User-Agent", "Win11Farsi/1.0");
                        string json = client.DownloadString(url);
                        var ser = new JavaScriptSerializer();
                        var root = ser.Deserialize<Dictionary<string, object>>(json);
                        if (root != null && root.ContainsKey("current"))
                        {
                            var cur = root["current"] as Dictionary<string, object>;
                            if (cur != null)
                            {
                                double temp = Convert.ToDouble(cur["temperature_2m"], CultureInfo.InvariantCulture);
                                int hum = Convert.ToInt32(cur["relative_humidity_2m"], CultureInfo.InvariantCulture);
                                int code = Convert.ToInt32(cur["weather_code"], CultureInfo.InvariantCulture);
                                double wind = Convert.ToDouble(cur["wind_speed_10m"], CultureInfo.InvariantCulture);

                                info.TempText = PersianDateHelper.ToPersianDigits((int)Math.Round(temp)) + "°";
                                info.HumidityText = "رطوبت: " + PersianDateHelper.ToPersianDigits(hum) + "٪";
                                info.WindText = "باد: " + PersianDateHelper.ToPersianDigits((int)Math.Round(wind)) + " کیلومتر/ساعت";
                                string glyph;
                                info.Condition = DecodeWeatherCode(code, out glyph);
                                info.IconGlyph = glyph;
                                info.Success = true;
                            }
                        }
                    }
                }
                catch
                {
                    info.Condition = "عدم دسترسی به اینترنت";
                    info.TempText = "--°";
                }
                return info;
            });
        }

        private static string DecodeWeatherCode(int code, out string glyph)
        {
            if (code == 0) { glyph = "☀"; return "آفتابی و صاف"; }
            if (code >= 1 && code <= 3) { glyph = "⛅"; return "نیمه‌ابری"; }
            if (code == 45 || code == 48) { glyph = "🌫"; return "مه‌آلود"; }
            if (code >= 51 && code <= 67) { glyph = "🌧"; return "بارانی"; }
            if (code >= 71 && code <= 77) { glyph = "❄"; return "برفی"; }
            if (code >= 80 && code <= 82) { glyph = "🌦"; return "رگبار باران"; }
            if (code >= 95) { glyph = "⛈"; return "رعد و برق"; }
            glyph = "🌤";
            return "معتدل";
        }
    }
}
