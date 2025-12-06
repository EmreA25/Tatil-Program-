using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using PublicHolidayTracker; // 👈 bu satır Holiday.cs'e erişim sağlar


namespace PublicHolidayTracker
{
    class Program
    {
        static readonly HttpClient client = new HttpClient();
        static Dictionary<int, List<Holiday>> holidaysByYear = new Dictionary<int, List<Holiday>>();

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            await LoadHolidayData();

            while (true)
            {
                Console.WriteLine("\n===== PublicHolidayTracker =====");
                Console.WriteLine("1. Tatil listesini göster (yıl seçmeli)");
                Console.WriteLine("2. Tarihe göre tatil ara (gg-aa formatı)");
                Console.WriteLine("3. İsme göre tatil ara");
                Console.WriteLine("4. Tüm tatilleri 3 yıl boyunca göster (2023–2025)");
                Console.WriteLine("5. Çıkış");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowHolidaysByYear();
                        break;
                    case "2":
                        SearchByDate();
                        break;
                    case "3":
                        SearchByName();
                        break;
                    case "4":
                        ShowAllHolidays();
                        break;
                    case "5":
                        Console.WriteLine("Çıkış yapılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                        break;
                }
            }
        }

        static async Task LoadHolidayData()
        {
            int[] years = { 2023, 2024, 2025 };
            foreach (var year in years)
            {
                string url = $"https://date.nager.at/api/v3/PublicHolidays/{year}/TR";
                try
                {
                    var response = await client.GetStringAsync(url);
                    var holidays = JsonSerializer.Deserialize<List<Holiday>>(response, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    holidaysByYear[year] = holidays ?? new List<Holiday>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ {year} yılı verisi alınamadı: {ex.Message}");
                }
            }
            Console.WriteLine("✅ Tatil verileri yüklendi.");
        }

        static void ShowHolidaysByYear()
        {
            Console.Write("Yıl giriniz (2023, 2024, 2025): ");
            if (int.TryParse(Console.ReadLine(), out int year) && holidaysByYear.ContainsKey(year))
            {
                Console.WriteLine($"\n📅 {year} yılı resmi tatilleri:");
                foreach (var h in holidaysByYear[year])
                {
                    Console.WriteLine($"{h.date} - {h.localName} ({h.name})");
                }
            }
            else
            {
                Console.WriteLine("⚠️ Geçersiz yıl veya veri bulunamadı.");
            }
        }

        static void SearchByDate()
        {
            Console.Write("Tarih giriniz (gg-aa): ");
            string input = Console.ReadLine();
            bool found = false;

            foreach (var kv in holidaysByYear)
            {
                foreach (var h in kv.Value)
                {
                    if (DateTime.TryParse(h.date, out DateTime dt))
                    {
                        string formatted = dt.ToString("dd-MM");
                        if (formatted == input)
                        {
                            Console.WriteLine($"{kv.Key} - {h.date} - {h.localName}");
                            found = true;
                        }
                    }
                }
            }
            if (!found) Console.WriteLine("❌ Bu tarihe ait tatil bulunamadı.");
        }

        static void SearchByName()
        {
            Console.Write("Tatil ismi giriniz: ");
            string input = Console.ReadLine()?.ToLower();
            bool found = false;

            foreach (var kv in holidaysByYear)
            {
                foreach (var h in kv.Value)
                {
                    if (h.localName.ToLower().Contains(input) || h.name.ToLower().Contains(input))
                    {
                        Console.WriteLine($"{kv.Key} - {h.date} - {h.localName}");
                        found = true;
                    }
                }
            }
            if (!found) Console.WriteLine("❌ Bu isimde tatil bulunamadı.");
        }

        static void ShowAllHolidays()
        {
            Console.WriteLine("\n🌍 2023–2025 Tüm Resmi Tatiller:");
            foreach (var kv in holidaysByYear)
            {
                Console.WriteLine($"\n=== {kv.Key} ===");
                foreach (var h in kv.Value)
                {
                    Console.WriteLine($"{h.date} - {h.localName}");
                }
            }
        }
    }
}
