using System;

List<ItemStack> inventory = new List<ItemStack>();
if (File.Exists("stacks.txt"))
{
    inventory = ItemStack.Load("stacks.txt");
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Создать стопку");
    Console.WriteLine("2 - Объединить стопки");
    Console.WriteLine("3 - Разделить стопку");
    Console.WriteLine("4 - Сравнить стопки");
    Console.WriteLine("5 - Показать все стопки");
    Console.WriteLine("0 - Выход");
    string choice = Console.ReadLine();

    try
    {
        if (choice == "1")
        {
            Console.Write("Название предмета: ");
            string item = Console.ReadLine();
            Console.Write("Количество: ");
            int count = int.Parse(Console.ReadLine());
            inventory.Add(new ItemStack(item, count));
            Console.WriteLine("Стопка добавлена");
        }
        else if (choice == "2")
        {
            ShowInventory(inventory);
            Console.Write("Номер первой стопки: ");
            int i1 = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Номер второй стопки: ");
            int i2 = int.Parse(Console.ReadLine()) - 1;
            ItemStack combined = inventory[i1] + inventory[i2];
            Console.WriteLine("Результат объединения: " + combined);

            if (i1 > i2)
            {
                inventory.RemoveAt(i1);
                inventory.RemoveAt(i2);
            }
            else
            {
                inventory.RemoveAt(i2);
                inventory.RemoveAt(i1);
            }
            inventory.Add(combined);
        }
        else if (choice == "3")
        {
            ShowInventory(inventory);
            Console.Write("Номер стопки для разделения: ");
            int index = int.Parse(Console.ReadLine()) - 1;
            Console.Write("На сколько частей разделить: ");
            int parts = int.Parse(Console.ReadLine());
            List<ItemStack> splitResult = inventory[index].Split(parts);
            inventory.RemoveAt(index);
            inventory.AddRange(splitResult);
            Console.WriteLine("Стопка разделена");
        }
        else if (choice == "4")
        {
            ShowInventory(inventory);
            Console.Write("Номер первой стопки: ");
            int i1 = int.Parse(Console.ReadLine()) - 1;
            Console.Write("Номер второй стопки: ");
            int i2 = int.Parse(Console.ReadLine()) - 1;
            if (inventory[i1] == inventory[i2])
            {
                Console.WriteLine("Стопки одинаковые");
            }
            else
            {
                Console.WriteLine("Стопки разные");
            }
        }
        else if (choice == "5")
        {
            ShowInventory(inventory);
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

static void ShowInventory(List<ItemStack> inventory)
{
    if (inventory.Count == 0)
    {
        Console.WriteLine("Инвентарь пуст");
        return;
    }

    for (int i = 0; i < inventory.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {inventory[i]}");
    }
}
public class ItemStack
{
    public string Item { get; }
    public int Count { get; }
    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new ArgumentException("Название предмета не может быть пустым");
        if (count <= 0)
            throw new ArgumentException("Колво предметов должно быть больше нуля");
        Item = item;
        Count = count;
    }

    public static List<ItemStack> Load(string file)
    {
        List<ItemStack> list = new List<ItemStack>();
        string[] lines = File.ReadAllLines(file);
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;
            string[] parts = lines[i].Split('|');
            string item = parts[0];
            int count = int.Parse(parts[1]);

            list.Add(new ItemStack(item, count));
        }

        return list;
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
            throw new ArgumentException("Недопустимое колво частей для разделения");
        int baseCount = Count / parts;
        int rem = Count % parts;
        List<ItemStack> result = new List<ItemStack>();
        for (int i = 0; i < parts; i++)
        {
            int currentCount = baseCount;
            if (i == 0)
            {
                currentCount += rem;
            }
            result.Add(new ItemStack(Item, currentCount));
        }
        return result;
    }
    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.Item != b.Item)
            throw new InvalidOperationException("Нельзя объединить разные предметы");
        return new ItemStack(a.Item, a.Count + b.Count);
    }
    public static ItemStack operator -(ItemStack a, int amount)
    {
        if (amount <= 0 || amount >= a.Count)
            throw new InvalidOperationException("Недопустимое колво для вычитания");
        return new ItemStack(a.Item, a.Count - amount);
    }
    public static bool operator ==(ItemStack a, ItemStack b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a is null || b is null)
            return false;
        return a.Item == b.Item && a.Count == b.Count;
    }
    public static bool operator !=(ItemStack a, ItemStack b)
    {
        return !(a == b);
    }
    public override bool Equals(object obj)
    {
        if (obj is ItemStack other)
            return this == other;

        return false;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }
    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}
