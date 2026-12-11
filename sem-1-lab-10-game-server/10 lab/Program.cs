using System.Diagnostics;

GameServer server;
if (File.Exists("players.csv"))
{
    server = GameServer.Load("players.csv");
}
else
{
    server = new GameServer();
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Подключить игрока");
    Console.WriteLine("2 - Отключить игрока");
    Console.WriteLine("3 - Показать всех игроков");
    Console.WriteLine("4 - Найти игрока");
    Console.WriteLine("5 - Изменить характеристики");
    Console.WriteLine("6 - Показать информацию об игроке");
    Console.WriteLine("7 - Сравнить скорость поиска (Список vs Словарь)");
    Console.WriteLine("0 - Выход");

    string choice = Console.ReadLine();
    try
    {
        if (choice == "1")
        {
            Console.Write("Логин: ");
            string login = Console.ReadLine();
            Console.Write("Уровень: ");
            int level = int.Parse(Console.ReadLine());
            Console.Write("Здоровье: ");
            int health = int.Parse(Console.ReadLine());

            server.ConnectPlayer(login, level, health);
            Console.WriteLine("Игрок подключен");
        }
        else if (choice == "2")
        {
            Console.Write("Логин игрока для отключения: ");
            string login = Console.ReadLine();

            server.DisconnectPlayer(login);
            Console.WriteLine("Игрок отключен");
        }
        else if (choice == "3")
        {
            server.ShowAllPlayers();
        }
        else if (choice == "4")
        {
            Console.Write("Введите логин для поиска: ");
            string login = Console.ReadLine();

            Player player = server.FindByLogin(login);
            if (player != null)
            {
                Console.WriteLine($"Найден: {player.Login} | Уровень: {player.Level} | Здоровье: {player.Health} | Онлайн: {player.IsOnline}");
            }
            else
            {
                Console.WriteLine("Игрок не найден");
            }
        }
        else if (choice == "5")
        {
            Console.Write("Логин игрока: ");
            string login = Console.ReadLine();
            Console.Write("Новый уровень: ");
            int level = int.Parse(Console.ReadLine());
            Console.Write("Новое здоровье: ");
            int health = int.Parse(Console.ReadLine());

            server.ChangePlayerStats(login, level, health);
            Console.WriteLine("Характеристики обновлены");
        }
        else if (choice == "6")
        {
            Console.Write("Логин игрока: ");
            string login = Console.ReadLine();

            server.ShowPlayerInfo(login);
        }
        else if (choice == "7")
        {
            Console.Write("Введите логин для теста скорости (например, OldMiner): ");
            string login = Console.ReadLine();
            server.MeasureSearchSpeed(login);
        }
        else if (choice == "0")
        {
            break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка: " + ex.Message);
    }
}

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }
    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Логин не может быть пустым");
        if (level < 1)
            throw new ArgumentException("Уровень не может быть меньше 1");
        if (health < 0)
            throw new ArgumentException("Здоровье не может быть отрицательным");

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }
    public void SetOnline(bool status)
    {
        IsOnline = status;
    }
    public void UpdateStats(int level, int health)
    {
        if (level < 1)
            throw new ArgumentException("Уровень не может быть меньше 1.");

        if (health < 0)
            throw new ArgumentException("Здоровье не может быть отрицательным.");

        Level = level;
        Health = health;
    }
}
public class GameServer
{
    private List<Player> playersList = new List<Player>();
    private Dictionary<string, Player> playersDictionary = new Dictionary<string, Player>();
    public static GameServer Load(string file)
    {
        GameServer server = new GameServer();
        string[] lines = File.ReadAllLines(file);

        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            string[] parts = lines[i].Split('|');
            string login = parts[0];
            int level = int.Parse(parts[1]);
            int health = int.Parse(parts[2]);
            bool isOnline = bool.Parse(parts[3]);

            Player player = new Player(login, level, health, isOnline);
            server.AddPlayerInternal(player);
        }

        return server;
    }
    private void AddPlayerInternal(Player player)
    {
        if (playersDictionary.ContainsKey(player.Login))
            throw new InvalidOperationException("Игрок с таким логином уже существует");

        playersList.Add(player);
        playersDictionary.Add(player.Login, player);
    }

    public void ConnectPlayer(string login, int level, int health)
    {
        if (playersDictionary.ContainsKey(login))
        {
            Player existing = playersDictionary[login];
            existing.SetOnline(true);
            return;
        }

        Player newPlayer = new Player(login, level, health, true);
        AddPlayerInternal(newPlayer);
    }
    public void DisconnectPlayer(string login)
    {
        Player player = FindByLogin(login);
        if (player == null)
            throw new InvalidOperationException("Игрок не найден");

        player.SetOnline(false);
    }
    public Player FindByLogin(string login)
    {
        if (playersDictionary.ContainsKey(login))
            return playersDictionary[login];

        return null;
    }
    public Player FindByLoginInList(string login)
    {
        for (int i = 0; i < playersList.Count; i++)
        {
            if (playersList[i].Login == login)
                return playersList[i];
        }

        return null;
    }
    public void ChangePlayerStats(string login, int newLevel, int newHealth)
    {
        Player player = FindByLogin(login);
        if (player == null)
            throw new InvalidOperationException("Игрок не найден");

        player.UpdateStats(newLevel, newHealth);
    }
    public void ShowAllPlayers()
    {
        if (playersList.Count == 0)
        {
            Console.WriteLine("На сервере нет игроков");
            return;
        }
        for (int i = 0; i < playersList.Count; i++)
        {
            Player p = playersList[i];
            Console.WriteLine($"{p.Login} | Уровень: {p.Level} | HP: {p.Health} | Онлайн: {p.IsOnline}");
        }
    }
    public void ShowPlayerInfo(string login)
    {
        Player p = FindByLogin(login);
        if (p == null)
            throw new InvalidOperationException("Игрок не найден");

        Console.WriteLine($"Логин: {p.Login}");
        Console.WriteLine($"Уровень: {p.Level}");
        Console.WriteLine($"Здоровье: {p.Health}");
        Console.WriteLine($"Статус: {(p.IsOnline ? "В сети" : "Не в сети")}");
    }
    public void MeasureSearchSpeed(string login)
    {
        int iterations = 10000;

        Stopwatch List = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            FindByLoginInList(login);
        }
        List.Stop();

        Stopwatch Dict = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            FindByLogin(login);
        }
        Dict.Stop();

        Console.WriteLine($"Поиск в списке ({iterations} раз): {List.Elapsed.TotalMilliseconds} мс");
        Console.WriteLine($"Поиск в словаре ({iterations} раз): {Dict.Elapsed.TotalMilliseconds} мс");
    }
}
