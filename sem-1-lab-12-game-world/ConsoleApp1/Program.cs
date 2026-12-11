World world;
if (File.Exists("world.txt"))
{
    world = World.Load("world.txt");
}
else
{
    world = new World(12, 7);
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Показать карту");
    Console.WriteLine("2 - Выбрать объект и показать информацию");
    Console.WriteLine("3 - Переместить объект");
    Console.WriteLine("4 - Изменить состояние объекта");
    Console.WriteLine("0 - Выход");
    string choice = Console.ReadLine();
    if (choice == "1")
    {
        world.PaintMap();
    }
    else if (choice == "2")
    {
        Console.Write("Введите координату X: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Введите координату Y: ");
        int y = int.Parse(Console.ReadLine());

        world.ShowObjectInfo(x, y);
    }
    else if (choice == "3")
    {
        Console.Write("Текущая координата X: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Текущая координата Y: ");
        int y = int.Parse(Console.ReadLine());
        Console.Write("Новая координата X: ");
        int newX = int.Parse(Console.ReadLine());
        Console.Write("Новая координата Y: ");
        int newY = int.Parse(Console.ReadLine());
        world.MoveObject(x, y, newX, newY);
        world.PaintMap();
    }
    else if (choice == "4")
    {
        Console.Write("Введите координату X: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Введите координату Y: ");
        int y = int.Parse(Console.ReadLine());

        world.InteractWithObject(x, y);
    }
    else if (choice == "0")
    {
        break;
    }
}


public class GameObject
{
    public int X;
    public int Y;
    public char Symvol;
    public GameObject(int x, int y, char symvol)
    {
        X = x;
        Y = y;
        Symvol= symvol;

    }
}
public class Player : GameObject
{
    public int Health;
    public int Experience;
    public int Gold;

    public Player(int x, int y) : base(x, y, 'P')
    {
    }
}
public class Monster : GameObject
{
    public int Health;
    public int Attack;

    public Monster(int x, int y) : base(x, y, 'M')
    {
    }
}
public class NPC: GameObject
{
    public int Gold;
    public NPC(int x, int y) : base(x, y, 'N')
    {
    }
}
public class Chest : GameObject
{
    public int KolvoItems;
    public bool Open;
    
    public Chest(int x, int y) : base(x, y, 'C')
    {
    }
}
public class Door : GameObject
{
    public bool Open;
    public Door(int x, int y) : base(x, y, 'D')
    {
    }
}
public class World
{
    public int width;
    public int height;
    public char[,] cells;
    public List<GameObject> Objects = new List<GameObject>();

    public World(int w, int h)
    {
        width = w;
        height = h;
        cells = new char[h, w];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                cells[y, x] = '.';
            }
        }
    }

    public static World Load(string file)
    {
        string[] line = File.ReadAllLines(file);
        string[] size = line[0].Split('|');
        int w = int.Parse(size[0]);
        int h = int.Parse(size[1]);

        World world = new World(w, h);

        for (int y = 0; y < h; y++)
        {
            string ch = line[y + 1];
            for (int x = 0; x < w; x++)
            {
                char symbol = ch[x];

                if (symbol == '#')
                {
                    world.cells[y, x] = '#';
                }
                else
                {
                    world.cells[y, x] = '.';

                    if (symbol == 'P') world.Objects.Add(new Player(x, y));
                    else if (symbol == 'M') world.Objects.Add(new Monster(x, y));
                    else if (symbol == 'N') world.Objects.Add(new NPC(x, y));
                    else if (symbol == 'C') world.Objects.Add(new Chest(x, y));
                    else if (symbol == 'D') world.Objects.Add(new Door(x, y));
                }
            }
        }

        return world;
    }

    public GameObject GetAt(int x, int y)
    {
        for (int i = 0; i < Objects.Count; i++)
        {
            if (Objects[i].X == x && Objects[i].Y == y)
                return Objects[i];
        }
        return null;
    }

    public void PaintMap()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                GameObject obj = GetAt(x, y);
                if (obj != null)
                {
                    Console.Write(obj.Symvol);
                }
                else
                {
                    Console.Write(cells[y, x]);
                }
            }
            Console.WriteLine();
        }
    }
    public void MoveObject(int x, int y, int newX, int newY)
    {
        GameObject obj = GetAt(x, y);
        if (obj == null)
        {
            Console.WriteLine("Объект не найден");
            return;
        }

        if (newX < 0 || newX >= width || newY < 0 || newY >= height)
        {
            Console.WriteLine("Нельзя выйти за пределы карты");
            return;
        }

        if (cells[newY, newX] == '#' || GetAt(newX, newY) != null)
        {
            Console.WriteLine("Клетка занята или там стена");
            return;
        }

        obj.X = newX;
        obj.Y = newY;
        Console.WriteLine("Объект перемещён");
    }

    public void ShowObjectInfo(int x, int y)
    {
        GameObject obj = GetAt(x, y);
        if (obj == null)
        {
            Console.WriteLine("В этой клетке нет объекта");
            return;
        }

        if (obj is Player p)
        {
            Console.WriteLine($"Игрок | Координаты: ({p.X}, {p.Y}) | Здоровье: {p.Health} | Опыт: {p.Experience} | Золото: {p.Gold}");
        }
        else if (obj is Monster m)
        {
            Console.WriteLine($"Монстр | Координаты: ({m.X}, {m.Y}) | Здоровье: {m.Health} | Атака: {m.Attack}");
        }
        else if (obj is NPC n)
        {
            Console.WriteLine($"Торговец | Координаты: ({n.X}, {n.Y}) | Золото: {n.Gold}");
        }
        else if (obj is Chest c)
        {
            string status;
            if (c.Open)
            {
                status = "Да";
            }
            else
            {
                status = "Нет";
            }
            Console.WriteLine($"Сундук | Координаты: ({c.X}, {c.Y}) | Предметов: {c.KolvoItems} | Открыт: {status}");
        }
        else if (obj is Door d)
        {
            string status;
            if (d.Open)
            {
                status = "Да";
            }
            else
            {
                status = "Нет";
            }
            Console.WriteLine($"Дверь | Координаты: ({d.X}, {d.Y}) | Открыта: {status}");
        }
    }

    public void InteractWithObject(int x, int y)
    {
        GameObject obj = GetAt(x, y);
        if (obj == null)
        {
            Console.WriteLine("В этой клетке нет объекта");
            return;
        }

        if (obj is Player p)
        {
            Console.Write("Введите изменение здоровья (например, -20 или 30): ");
            int delta = int.Parse(Console.ReadLine());
            p.Health += delta;
            Console.WriteLine($"Новое здоровье игрока: {p.Health}");
        }
        else if (obj is Monster m)
        {
            Console.Write("Введите полученный урон: ");
            int damage = int.Parse(Console.ReadLine());
            m.Health -= damage;
            Console.WriteLine($"Новое здоровье монстра: {m.Health}");
        }
        else if (obj is NPC n)
        {
            Console.Write("Введите новое количество золота торговца: ");
            n.Gold = int.Parse(Console.ReadLine());
            Console.WriteLine($"Новое колво золота у торговца: {n.Gold}");
        }
        else if (obj is Chest c)
        {
            c.Open = !c.Open;
            if (c.Open)
            {
                Console.WriteLine("Сундук теперь открыт");
            }
            else
            {
                Console.WriteLine("Сундук теперь закрыт");
            }
        }
        else if (obj is Door d)
        {
            d.Open = !d.Open;
            if (d.Open)
            {
                Console.WriteLine("Дверь теперь открыта");
            }
            else
            {
                Console.WriteLine("Дверь теперь закрыта");
            }
        }

    }
}

