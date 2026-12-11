public class Program
{
    public static void Main()
    {
        Console.WriteLine("========================Сбор информации о сервере ====================");
        Console.WriteLine("Введите кол-во памяти в гб: ");
        int ram = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите кол-во игроков: ");
        int players = int.Parse(Console.ReadLine());
        Console.Write("Сервер публичный? (true/false): ");
        string publServ = Console.ReadLine();
        Console.Write("Сервер защищен поролем? (true/false): ");
        string porol = Console.ReadLine();
        string verdict = CheckServer(ram, players, publServ, porol);
        if (verdict != "Сервер полностью исправен и готов к запуску" &&
            verdict != "Памяти маловато для такого кол-во пользоватей, но не критично")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(verdict);
            return;
        }
        Console.WriteLine("========================Итоговое окно====================");
        Console.WriteLine($"Колво памяти: {ram}");
        Console.WriteLine($"Колво людей на сервере: {players}");
        Console.WriteLine($"Сервер публичный?: {publServ}");
        Console.WriteLine($"Сервер защищен поролем?: {porol}");
        Console.WriteLine("==========================================================");
        Console.WriteLine("Вердикт:");
        Console.WriteLine(verdict);
    }
    public static string CheckServer(int ram, int players, string publServ, string porol)
    {
        int playersPerGb = 20;
        int minWarningDiff = -5;
        int maxWarningDiff = -19;
        if (ram <= 0)
            return "Памяти недостаточно";
        if (players < 0)
            return "Некорректное количество игроков";
        int diff = ram * playersPerGb - players;
        if (diff <= maxWarningDiff)
            return "Памяти недостаточно";
        if (publServ == "false")
            return "Доступ невозможен тк сервер частный";
        if (porol == "true")
            return "Доступ невозможен тк сервер защищен поролем";
        if (ram > 1 && diff < minWarningDiff && diff > maxWarningDiff)
            return "Памяти маловато для такого кол-во пользоватей, но не критично";
        return "Сервер полностью исправен и готов к запуску";
    }
}
