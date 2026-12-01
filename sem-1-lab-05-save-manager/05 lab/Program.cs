using Newtonsoft.Json;
using System.IO;

public class Program
{
    public static void Main()
    {
        Directory.CreateDirectory("saves");
        Directory.CreateDirectory("backups");
        List<SaveEntry> entries = LoadIndex("index.json");
        if (entries == null)
        {
            return;
        }
        while (true)
        {
            Console.WriteLine("                     Добро пожаловать в игру!");
            Console.WriteLine("========================================================================");
            Console.WriteLine("Нажмите 1, чтобы посмотреть список сохранений");
            Console.WriteLine("Нажмите 2, чтобы посмотреть данные сохранения");
            Console.WriteLine("Нажмите 3, чтобы изменить данные персонажа и записать обратно");
            Console.WriteLine("Нажмите 4, чтобы создать резервную копию");
            Console.WriteLine("Нажмите 5, чтобы восстановить резервную копию");
            Console.WriteLine("Нажмите 6, чтобы удалить сохранение");
            Console.WriteLine("Нажмите 7, чтобы выйти");
            Console.WriteLine("========================================================================");
            Console.WriteLine("      ");
            string vvod = Console.ReadLine();
            if (vvod == "1")
            {
                Console.WriteLine("Выбран 1 пункт");
                foreach (SaveEntry entry in entries)
                {
                    Console.WriteLine(entry.Name);
                }
            }
            else if (vvod == "2")
            {
                Console.WriteLine("Выбран 2 пункт");
                Console.WriteLine("Введите название сохранения:");
                string title = Console.ReadLine();
                SaveEntry entry = FindByName(entries, title);
                if (entry == null)
                {
                    Console.WriteLine("Файл не найден");
                    continue;
                }
                SaveData save = LoadSave("saves", entry);
                if (save == null)
                {
                    continue;
                }
                PrintSave(entry, save);
            }
            else if (vvod == "3")
            {
                Console.WriteLine("Выбран 3 пункт");
                Console.WriteLine("Введите название сохранения:");
                string title = Console.ReadLine();
                SaveEntry entry = FindByName(entries, title);
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                SaveData save = LoadSave("saves", entry);
                if (save == null)
                {
                    continue;
                }
                PrintSave(entry, save);

                Console.WriteLine($"Текущая карта: {save.Map}. Введите новую (или Enter, чтобы оставить все как есть):");
                string newMap = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newMap))
                {
                    save.Map = newMap;
                }

                Console.WriteLine($"Текущий X: {save.Position.X}. Введите новый (или Enter, чтобы оставить все как есть):");
                string newX = Console.ReadLine();
                if (int.TryParse(newX, out int x))
                {
                    save.Position.X = x;
                }
                Console.WriteLine($"Текущий Y: {save.Position.Y}. Введите новый (или Enter, чтобы оставить все как есть):");
                string newY = Console.ReadLine();
                if (int.TryParse(newY, out int y))
                {
                    save.Position.Y = y;
                }

                Console.WriteLine($"Текущее здоровье: {save.Health}. Введите новое (или Enter, чтобы оставить все как есть):");
                string newHealth = Console.ReadLine();
                if (int.TryParse(newHealth, out int health))
                {
                    save.Health = health;
                }

                Console.WriteLine("Введите предметы инвентаря через запятую (или Enter, чтобы оставить все как есть):");
                string newInv = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newInv))
                {
                    save.Inventory.Clear();
                    string[] items = newInv.Split(',');
                    foreach (string item in items)
                    {
                        save.Inventory.Add(item.Trim());
                    }
                }

                SaveGame("saves", entry, save);
                entry.UpdatedAt = DateTime.Now;
                SaveIndex("index.json", entries);
                Console.WriteLine("Данные обновлены!");
            }
            else if (vvod == "4")
            {
                Console.WriteLine("Введите название сохранения:");
                string title = Console.ReadLine();
                SaveEntry entry = FindByName(entries, title);

                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }
                CreateBackup("saves", "backups", entry);
            }
            else if (vvod == "5")
            {
                Console.WriteLine("Введите название сохранения:");
                string title = Console.ReadLine();
                SaveEntry entry = FindByName(entries, title);
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }
                RestoreBackup("saves", "backups", entry);
            }
            else if (vvod == "6")
            {
                Console.WriteLine("Введите название сохранения:");
                string title = Console.ReadLine();
                SaveEntry entry = FindByName(entries, title);
                if (entry == null)
                {
                    Console.WriteLine("Сохранение не найдено");
                    continue;
                }

                DeleteSave("saves", "index.json", entries, entry);
            }
            else if (vvod == "7")
            {
                Console.WriteLine("Выход осуществляется");
                return;
            }
        }
    }

    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        try
        {
            string js = File.ReadAllText(indexPath);
            List<SaveEntry> js1 = JsonConvert.DeserializeObject<List<SaveEntry>>(js);
            return js1;
        }
        catch
        {
            Console.WriteLine("Файл с информацией либо отсутствует либо сломан");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        try
        {
            string p = Path.Combine(savesDirectory, entry.FileName);
            string s = File.ReadAllText(p);
            SaveData s1 = JsonConvert.DeserializeObject<SaveData>(s);
            return s1;
        }
        catch
        {
            Console.WriteLine($"Файл {entry.FileName} либо отсутствует либо сломан");
            return null;
        }
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry entry in entries)
        {
            if (entry.Name.ToLower() == name.ToLower())
                return entry;
        }

        return null;
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        string x = "";
        foreach (string obj in save.Inventory)
        {
            x = x + ", " + obj;
        }
        if (x.Length > 0)
        {
            x = x.Substring(2);
        }
        Console.WriteLine($"Название сохранения: {entry.Name}");
        Console.WriteLine($"Имя персонажа: {save.Character}");
        Console.WriteLine($"Местонахождение: {save.Map}");
        Console.WriteLine($"Координаты: X:{save.Position.X} Y:{save.Position.Y}");
        Console.WriteLine($"Здоровье: {save.Health}");
        Console.WriteLine($"Инвентарь: {x}");
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        var settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            DateFormatString = "yyyy-MM-ddTHH:mm:ss"
        };
        string json = JsonConvert.SerializeObject(entries, settings);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string src = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(src))
        {
            Console.WriteLine("Файл сохранения не найден");
            return;
        }
        File.Copy(src, Path.Combine(backupsDirectory, entry.FileName), overwrite: true);
        Console.WriteLine("Резервная копия создана");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string backup = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(backup))
        {
            Console.WriteLine("Резервная копия не найдена");
            return;
        }
        File.Copy(backup, Path.Combine(savesDirectory, entry.FileName), overwrite: true);
        Console.WriteLine("Сохранение восстановлено");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            Console.WriteLine("Файл сохранения отсутствует на диске");
        }
        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine("Сохранение удалено");
    }
}
public class SaveEntry
{
    public string Name { get; set; }
    [JsonProperty("file")]
    public string FileName { get; set; }
    public DateTime UpdatedAt { get; set; }
}
public class Position
{
    public int X { get; set; }
    public int Y { get; set; }
}
public class SaveData
{
    public string Character { get; set; }
    public string Map { get; set; }
    public Position Position { get; set; }
    public int Health { get; set; }
    public List<string> Inventory { get; set; }
}