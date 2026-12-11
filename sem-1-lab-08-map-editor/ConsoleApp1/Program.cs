using System;
using System.IO;

Map map;
if (File.Exists("map.txt"))
{
    map = Map.Load("map.txt");
}
else
{
    map = new Map(10, 6);
}
MapSnapshot snapshot = null;
while (true)
{
    Console.WriteLine("\n1 - Показать карту");
    Console.WriteLine("2 - Изменить клетку");
    Console.WriteLine("3 - Переместить игрока");
    Console.WriteLine("4 - Создать снимок карты");
    Console.WriteLine("5 - Восстановить снимок");
    Console.WriteLine("6 - Создать новую карту");
    Console.WriteLine("0 - Выход");
    string choice = Console.ReadLine();

    if (choice == "1")
    {
        map.PaintMap();
    }
    else if (choice == "2")
    {
        Console.Write("Введите координату X: ");
        int x = int.Parse(Console.ReadLine()!);
        Console.Write("Введите координату Y: ");
        int y = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Выберите тип: 1 - Земля, " +
        "2 - Стена, 3 - Вода, 4 - Лава");
        string t = Console.ReadLine();

        pole type = pole.ground;
        if (t == "2")
        { 
            type = pole.wall; 
        }
        else if (t == "3") 
        {
            type = pole.water; 
        }
        else if (t == "4")
        { 
            type = pole.lava; 
        }

        map.SetCell(new Position(x, y), type);
    }
    else if (choice == "3")
    {
        Console.Write("Новый X: ");
        int x = int.Parse(Console.ReadLine());
        Console.Write("Новый Y: ");
        int y = int.Parse(Console.ReadLine());

        map.MovePlayer(new Position(x, y));
    }
    else if (choice == "4")
    {
        snapshot = map.CreateSnapshot();
        Console.WriteLine("Снимок сохранён");
    }
    else if (choice == "5")
    {
        if (snapshot != null)
        {
            map.Restore(snapshot);
            Console.WriteLine("Снимок восстановлен");
        }
        else
        {
            Console.WriteLine("Сначала создайте снимок");
        }
    }
    else if (choice == "6")
    {
        Console.Write("Ширина: ");
        int w = int.Parse(Console.ReadLine()!);
        Console.Write("Высота: ");
        int h = int.Parse(Console.ReadLine()!);

        map = new Map(w, h);
        snapshot = null;
        Console.WriteLine("Новая карта создана");
    }
    else if (choice == "0")
    {
        break;
    }
}

public enum pole
{
    ground,
    lava,
    wall,
    water
}
public struct Position
{
    public int X;
    public int Y;
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}
    public struct Player
{
    public Position Position;
    public Player(Position position)
    {
        Position = position;
    }
}
public struct Cell
{
    public pole Type;
    public Cell(pole type)
    {
        Type = type;
    }
}
public class Map
{
    public int width;
    public int height;
    public Cell[,] cells;
    public Player Player;
    public Map(int w, int h)
    { 
        width = w;
        height = h;
        cells = new Cell[h, w];
        for(int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                cells[y, x] = new Cell(pole.ground);
            }
        }
        Player = new Player(new Position(0, 0));
    }
    public void PaintMap()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    if (cells[y, x].Type == pole.ground) Console.Write('.');
                    else if (cells[y, x].Type == pole.wall) Console.Write('#');
                    else if (cells[y, x].Type == pole.water) Console.Write('~');
                    else if (cells[y, x].Type == pole.lava) Console.Write('^');
                }
            }
            Console.WriteLine(); 
        }
    }
    public static Map Load(string file)
    {
        string[] line = File.ReadAllLines(file);
        string[] size = line[0].Split('|');
        int w = int.Parse(size[0]);
        int h = int.Parse(size[1]);
        Map map = new Map(w, h);
        for (int y = 0; y < h; y++)
        {
            string ch = line[y + 1];
            for (int x = 0; x < w; x++)
            {
                char symbol = ch[x];

                if (symbol == 'P')
                {
                    map.cells[y, x] = new Cell(pole.ground);
                    map.Player = new Player(new Position(x, y));
                }
                else if (symbol == '#')
                {
                    map.cells[y, x] = new Cell(pole.wall);
                }
                else if (symbol == 'W')
                {
                    map.cells[y, x] = new Cell(pole.water);
                }
                else if (symbol == '^')
                {
                    map.cells[y, x] = new Cell(pole.lava);
                }
                else
                {
                    map.cells[y, x] = new Cell(pole.ground);
                }
            }
        }

        return map;
    }
    public void SetCell(Position pos, pole type)
    {
        if (pos.X < 0 || pos.X >= width || pos.Y < 0 || pos.Y >= height)
        {
            Console.WriteLine("Координтаы указаны неверно");
            return;
        }
        cells[pos.Y, pos.X] = new Cell(type);
    }
    public void MovePlayer(Position newPos)
    {
        if (newPos.X < 0 || newPos.X >= width || newPos.Y < 0 || newPos.Y >= height)
        {
            Console.WriteLine("Нельзя выйти за рпеделы карты");
            return;
        }
        if (cells[newPos.Y, newPos.X].Type == pole.wall)
        {
            Console.WriteLine("Ты уперся в стену");
            return;
        }
        Player.Position = newPos;
    }
    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(cells, Player.Position);
    }
    public void Restore(MapSnapshot snapshot)
    {
        cells = (Cell[,])snapshot.Cells.Clone();
        height = cells.GetLength(0);
        width = cells.GetLength(1);
        Player.Position = snapshot.PlayerPosition;
    }
}
public class MapSnapshot
{
    public Cell[,] Cells;
    public Position PlayerPosition;
    public MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = (Cell[,])cells.Clone();
        PlayerPosition = playerPosition;
    }
}

