using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Tyuiu.kkhalid.Sprint7.Task0.V9.Lib
{
    public class VideoClip_KH 
    {
        public string Code_KH { get; set; }
        public DateTime RecordDate_KH { get; set; }
        public TimeSpan Duration_KH { get; set; }
        public string Theme_KH { get; set; }
        public decimal Cost_KH { get; set; }
        public string ActorLastName_KH { get; set; }
        public string ActorFirstName_KH { get; set; }
        public string ActorMiddleName_KH { get; set; }
        public string ActorRole_KH { get; set; }

        public override string ToString()
        {
            return $"{Code_KH},{RecordDate_KH:yyyy-MM-dd},{Duration_KH:hh\\:mm\\:ss},{Theme_KH}," +
                   $"{Cost_KH.ToString(CultureInfo.InvariantCulture)},{ActorLastName_KH}," +
                   $"{ActorFirstName_KH},{ActorMiddleName_KH},{ActorRole_KH}";
        }

        public static VideoClip_KH FromCsv_KH(string csvLine)
        {
            if (string.IsNullOrWhiteSpace(csvLine))
                throw new ArgumentException("Пустая строка CSV");

            string[] values = csvLine.Split(',');

            if (values.Length < 9)
                throw new FormatException($"Неверный формат строки видеоклипа: {csvLine}");

            return new VideoClip_KH
            {
                Code_KH = values[0].Trim(),
                RecordDate_KH = DateTime.Parse(values[1].Trim()),
                Duration_KH = TimeSpan.Parse(values[2].Trim()),
                Theme_KH = values[3].Trim(),
                Cost_KH = decimal.Parse(values[4].Trim(), CultureInfo.InvariantCulture),
                ActorLastName_KH = values[5].Trim(),
                ActorFirstName_KH = values[6].Trim(),
                ActorMiddleName_KH = values[7].Trim(),
                ActorRole_KH = values[8].Trim()
            };
        }
    }

    public interface IVideoCatalogService_KH
    {
        List<VideoClip_KH> GetAllClips_KH();
        void AddClip_KH(VideoClip_KH clip);
        void UpdateClip_KH(string code, VideoClip_KH clip);
        void DeleteClip_KH(string code);
        VideoClip_KH GetClipByCode_KH(string code);
        List<VideoClip_KH> SearchByTheme_KH(string theme);
        List<VideoClip_KH> SearchByActor_KH(string actorName);
        List<VideoClip_KH> FilterByDate_KH(DateTime startDate, DateTime endDate);
        List<VideoClip_KH> FilterByCost_KH(decimal minCost, decimal maxCost);
        List<VideoClip_KH> SortByDate_KH(bool ascending = true);
        List<VideoClip_KH> SortByCost_KH(bool ascending = true);
        List<VideoClip_KH> SortByDuration_KH(bool ascending = true);
        decimal GetTotalCost_KH();
        decimal GetAverageCost_KH();
        decimal GetMaxCost_KH();
        decimal GetMinCost_KH();
        TimeSpan GetTotalDuration_KH();
        TimeSpan GetAverageDuration_KH();
        int GetClipsCount_KH();
        List<string> GetAllThemes_KH();
        List<string> GetAllRoles_KH();
        Dictionary<string, int> GetThemeStatistics_KH();
        Dictionary<string, int> GetRoleStatistics_KH();
    }

    public class VideoCatalogService_KH : IVideoCatalogService_KH
    {
        private string dataPath_KH;
        private const string CatalogFile_KH = "videoclips.csv";

        public VideoCatalogService_KH()
        {
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            dataPath_KH = Path.Combine(appDirectory, "Data");

            if (!Directory.Exists(dataPath_KH))
            {
                Directory.CreateDirectory(dataPath_KH);
            }

            CreateSampleDataIfNeeded_KH();
        }

        public VideoCatalogService_KH(string customPath)
        {
            dataPath_KH = customPath;

            if (!Directory.Exists(dataPath_KH))
            {
                Directory.CreateDirectory(dataPath_KH);
            }

            CreateSampleDataIfNeeded_KH();
        }

        private void CreateSampleDataIfNeeded_KH()
        {
            string catalogFilePath = Path.Combine(dataPath_KH, CatalogFile_KH);

            if (!File.Exists(catalogFilePath))
            {
                File.WriteAllLines(catalogFilePath, new string[] {
                    "Код,ДатаЗаписи,Длительность,Тема,Стоимость,Фамилия,Имя,Отчество,Амплуа",
                    "VC001,2024-01-15,01:30:00,Комедия,1500.50,Иванов,Иван,Иванович,Главная роль",
                    "VC002,2024-02-20,02:15:00,Драма,2000.00,Петров,Петр,Петрович,Второстепенная роль",
                    "VC003,2024-03-10,01:45:00,Боевик,1800.75,Сидоров,Сидор,Сидорович,Главная роль",
                    "VC004,2024-03-15,02:00:00,Мелодрама,1700.25,Кузнецова,Анна,Сергеевна,Главная роль",
                    "VC005,2024-04-01,01:20:00,Фантастика,2200.50,Смирнов,Алексей,Владимирович,Второстепенная роль"
                });
            }
        }

        public List<VideoClip_KH> GetAllClips_KH()
        {
            var clips = new List<VideoClip_KH>();
            string filePath = Path.Combine(dataPath_KH, CatalogFile_KH);

            if (!File.Exists(filePath))
                return clips;

            try
            {
                var lines = File.ReadAllLines(filePath).Skip(1);
                foreach (var line in lines)
                {
                    try
                    {
                        clips.Add(VideoClip_KH.FromCsv_KH(line));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка парсинга строки: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
            }

            return clips;
        }

        public void AddClip_KH(VideoClip_KH clip)
        {
            if (clip == null)
                throw new ArgumentNullException(nameof(clip));

            string filePath = Path.Combine(dataPath_KH, CatalogFile_KH);
            bool fileExists = File.Exists(filePath);

            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                if (!fileExists)
                    sw.WriteLine("Код,ДатаЗаписи,Длительность,Тема,Стоимость,Фамилия,Имя,Отчество,Амплуа");

                sw.WriteLine(clip.ToString());
            }
        }

        public void UpdateClip_KH(string code, VideoClip_KH clip)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Код не может быть пустым");

            if (clip == null)
                throw new ArgumentNullException(nameof(clip));

            var clips = GetAllClips_KH();
            var existingClip = clips.FirstOrDefault(c => c.Code_KH == code);

            if (existingClip == null)
                throw new KeyNotFoundException($"Клип с кодом {code} не найден");

            // Удаляем старый клип
            clips.RemoveAll(c => c.Code_KH == code);

            // Добавляем обновленный
            clips.Add(clip);

            SaveAllClips_KH(clips);
        }

        private void SaveAllClips_KH(List<VideoClip_KH> clips)
        {
            string filePath = Path.Combine(dataPath_KH, CatalogFile_KH);

            using (StreamWriter sw = new StreamWriter(filePath, false))
            {
                sw.WriteLine("Код,ДатаЗаписи,Длительность,Тема,Стоимость,Фамилия,Имя,Отчество,Амплуа");
                foreach (var clip in clips)
                {
                    sw.WriteLine(clip.ToString());
                }
            }
        }

        public void DeleteClip_KH(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Код не может быть пустым");

            var clips = GetAllClips_KH();
            clips.RemoveAll(c => c.Code_KH == code);
            SaveAllClips_KH(clips);
        }

        public VideoClip_KH GetClipByCode_KH(string code)
        {
            return GetAllClips_KH().FirstOrDefault(c => c.Code_KH == code);
        }

        public List<VideoClip_KH> SearchByTheme_KH(string theme)
        {
            return GetAllClips_KH()
                .Where(c => c.Theme_KH.Contains(theme, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<VideoClip_KH> SearchByActor_KH(string actorName)
        {
            return GetAllClips_KH()
                .Where(c => c.ActorLastName_KH.Contains(actorName, StringComparison.OrdinalIgnoreCase) ||
                           c.ActorFirstName_KH.Contains(actorName, StringComparison.OrdinalIgnoreCase) ||
                           c.ActorMiddleName_KH.Contains(actorName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<VideoClip_KH> FilterByDate_KH(DateTime startDate, DateTime endDate)
        {
            return GetAllClips_KH()
                .Where(c => c.RecordDate_KH >= startDate && c.RecordDate_KH <= endDate)
                .ToList();
        }

        public List<VideoClip_KH> FilterByCost_KH(decimal minCost, decimal maxCost)
        {
            return GetAllClips_KH()
                .Where(c => c.Cost_KH >= minCost && c.Cost_KH <= maxCost)
                .ToList();
        }

        public List<VideoClip_KH> SortByDate_KH(bool ascending = true)
        {
            var clips = GetAllClips_KH();
            return ascending ?
                clips.OrderBy(c => c.RecordDate_KH).ToList() :
                clips.OrderByDescending(c => c.RecordDate_KH).ToList();
        }

        public List<VideoClip_KH> SortByCost_KH(bool ascending = true)
        {
            var clips = GetAllClips_KH();
            return ascending ?
                clips.OrderBy(c => c.Cost_KH).ToList() :
                clips.OrderByDescending(c => c.Cost_KH).ToList();
        }

        public List<VideoClip_KH> SortByDuration_KH(bool ascending = true)
        {
            var clips = GetAllClips_KH();
            return ascending ?
                clips.OrderBy(c => c.Duration_KH).ToList() :
                clips.OrderByDescending(c => c.Duration_KH).ToList();
        }

        public decimal GetTotalCost_KH()
        {
            return GetAllClips_KH().Sum(c => c.Cost_KH);
        }

        public decimal GetAverageCost_KH()
        {
            var clips = GetAllClips_KH();
            return clips.Any() ? clips.Average(c => c.Cost_KH) : 0;
        }

        public decimal GetMaxCost_KH()
        {
            var clips = GetAllClips_KH();
            return clips.Any() ? clips.Max(c => c.Cost_KH) : 0;
        }

        public decimal GetMinCost_KH()
        {
            var clips = GetAllClips_KH();
            return clips.Any() ? clips.Min(c => c.Cost_KH) : 0;
        }

        public TimeSpan GetTotalDuration_KH()
        {
            return TimeSpan.FromSeconds(GetAllClips_KH().Sum(c => c.Duration_KH.TotalSeconds));
        }

        public TimeSpan GetAverageDuration_KH()
        {
            var clips = GetAllClips_KH();
            return clips.Any() ?
                TimeSpan.FromSeconds(clips.Average(c => c.Duration_KH.TotalSeconds)) :
                TimeSpan.Zero;
        }

        public int GetClipsCount_KH()
        {
            return GetAllClips_KH().Count;
        }

        public List<string> GetAllThemes_KH()
        {
            return GetAllClips_KH()
                .Select(c => c.Theme_KH)
                .Distinct()
                .ToList();
        }

        public List<string> GetAllRoles_KH()
        {
            return GetAllClips_KH()
                .Select(c => c.ActorRole_KH)
                .Distinct()
                .ToList();
        }

        public Dictionary<string, int> GetThemeStatistics_KH()
        {
            return GetAllClips_KH()
                .GroupBy(c => c.Theme_KH)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetRoleStatistics_KH()
        {
            return GetAllClips_KH()
                .GroupBy(c => c.ActorRole_KH)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }

    // Для тестирования
    public class MemoryVideoCatalogService_KH : IVideoCatalogService_KH
    {
        private List<VideoClip_KH> clips_KH = new List<VideoClip_KH>
        {
            new VideoClip_KH
            {
                Code_KH = "VC001",
                RecordDate_KH = new DateTime(2024, 1, 15),
                Duration_KH = TimeSpan.FromHours(1).Add(TimeSpan.FromMinutes(30)),
                Theme_KH = "Комедия",
                Cost_KH = 1500.50m,
                ActorLastName_KH = "Иванов",
                ActorFirstName_KH = "Иван",
                ActorMiddleName_KH = "Иванович",
                ActorRole_KH = "Главная роль"
            },
            new VideoClip_KH
            {
                Code_KH = "VC002",
                RecordDate_KH = new DateTime(2024, 2, 20),
                Duration_KH = TimeSpan.FromHours(2).Add(TimeSpan.FromMinutes(15)),
                Theme_KH = "Драма",
                Cost_KH = 2000.00m,
                ActorLastName_KH = "Петров",
                ActorFirstName_KH = "Петр",
                ActorMiddleName_KH = "Петрович",
                ActorRole_KH = "Второстепенная роль"
            }
        };

        public List<VideoClip_KH> GetAllClips_KH() => new List<VideoClip_KH>(clips_KH);
        public void AddClip_KH(VideoClip_KH clip) => clips_KH.Add(clip);
        public void UpdateClip_KH(string code, VideoClip_KH clip)
        {
            var index = clips_KH.FindIndex(c => c.Code_KH == code);
            if (index >= 0) clips_KH[index] = clip;
        }
        public void DeleteClip_KH(string code) => clips_KH.RemoveAll(c => c.Code_KH == code);
        public VideoClip_KH GetClipByCode_KH(string code) => clips_KH.FirstOrDefault(c => c.Code_KH == code);
        public List<VideoClip_KH> SearchByTheme_KH(string theme) =>
            clips_KH.Where(c => c.Theme_KH.Contains(theme, StringComparison.OrdinalIgnoreCase)).ToList();
        public List<VideoClip_KH> SearchByActor_KH(string actorName) =>
            clips_KH.Where(c => c.ActorLastName_KH.Contains(actorName, StringComparison.OrdinalIgnoreCase)).ToList();
        public List<VideoClip_KH> FilterByDate_KH(DateTime startDate, DateTime endDate) =>
            clips_KH.Where(c => c.RecordDate_KH >= startDate && c.RecordDate_KH <= endDate).ToList();
        public List<VideoClip_KH> FilterByCost_KH(decimal minCost, decimal maxCost) =>
            clips_KH.Where(c => c.Cost_KH >= minCost && c.Cost_KH <= maxCost).ToList();
        public List<VideoClip_KH> SortByDate_KH(bool ascending = true) =>
            ascending ? clips_KH.OrderBy(c => c.RecordDate_KH).ToList() :
                       clips_KH.OrderByDescending(c => c.RecordDate_KH).ToList();
        public List<VideoClip_KH> SortByCost_KH(bool ascending = true) =>
            ascending ? clips_KH.OrderBy(c => c.Cost_KH).ToList() :
                       clips_KH.OrderByDescending(c => c.Cost_KH).ToList();
        public List<VideoClip_KH> SortByDuration_KH(bool ascending = true) =>
            ascending ? clips_KH.OrderBy(c => c.Duration_KH).ToList() :
                       clips_KH.OrderByDescending(c => c.Duration_KH).ToList();
        public decimal GetTotalCost_KH() => clips_KH.Sum(c => c.Cost_KH);
        public decimal GetAverageCost_KH() => clips_KH.Any() ? clips_KH.Average(c => c.Cost_KH) : 0;
        public decimal GetMaxCost_KH() => clips_KH.Any() ? clips_KH.Max(c => c.Cost_KH) : 0;
        public decimal GetMinCost_KH() => clips_KH.Any() ? clips_KH.Min(c => c.Cost_KH) : 0;
        public TimeSpan GetTotalDuration_KH() =>
            TimeSpan.FromSeconds(clips_KH.Sum(c => c.Duration_KH.TotalSeconds));
        public TimeSpan GetAverageDuration_KH() =>
            clips_KH.Any() ? TimeSpan.FromSeconds(clips_KH.Average(c => c.Duration_KH.TotalSeconds)) : TimeSpan.Zero;
        public int GetClipsCount_KH() => clips_KH.Count;
        public List<string> GetAllThemes_KH() => clips_KH.Select(c => c.Theme_KH).Distinct().ToList();
        public List<string> GetAllRoles_KH() => clips_KH.Select(c => c.ActorRole_KH).Distinct().ToList();
        public Dictionary<string, int> GetThemeStatistics_KH() =>
            clips_KH.GroupBy(c => c.Theme_KH).ToDictionary(g => g.Key, g => g.Count());
        public Dictionary<string, int> GetRoleStatistics_KH() =>
            clips_KH.GroupBy(c => c.ActorRole_KH).ToDictionary(g => g.Key, g => g.Count());
    }
}