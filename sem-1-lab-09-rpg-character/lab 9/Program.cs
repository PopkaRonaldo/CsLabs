using System;
using System.Collections.Generic;
using System.IO;

Character hero;
if (File.Exists("character.txt"))
{
    hero = Character.Load("character.txt");
}
else
{
    hero = new Character("Aria", 100);
}

while (true)
{
    Console.WriteLine("\n1 - Показать информацию о персонаже");
    Console.WriteLine("2 - Получить урон");
    Console.WriteLine("3 - Восстановить здоровье");
    Console.WriteLine("4 - Получить опыт");
    Console.WriteLine("5 - Получить золото");
    Console.WriteLine("6 - Потратить золото");
    Console.WriteLine("7 - Повысить уровень");
    Console.WriteLine("8 - Добавить предмет в инвентарь");
    Console.WriteLine("9 - Удалить предмет из инвентаря");
    Console.WriteLine("0 - Выход");
    string choice = Console.ReadLine();
    try
    {
        if (choice == "1")
        {
            hero.ShowInfo();
        }
        else if (choice == "2")
        {
            Console.Write("Введите количество урона: ");
            int damage = int.Parse(Console.ReadLine());
            hero.TakeDamage(damage);
        }
        else if (choice == "3")
        {
            Console.Write("Введите колво хилла: ");
            int amount = int.Parse(Console.ReadLine());
            hero.Heal(amount);
        }
        else if (choice == "4")
        {
            Console.Write("Введите количество опыта: ");
            int exp = int.Parse(Console.ReadLine());
            hero.GainExperience(exp);
        }
        else if (choice == "5")
        {
            Console.Write("Введите количество полученного золота: ");
            int gold = int.Parse(Console.ReadLine());
            hero.AddGold(gold);
        }
        else if (choice == "6")
        {
            Console.Write("Введите количество потраченного золота: ");
            int gold = int.Parse(Console.ReadLine());
            hero.SpendGold(gold);
        }
        else if (choice == "7")
        {
            hero.LevelUp();
        }
        else if (choice == "8")
        {
            Console.Write("Название предмета: ");
            string item = Console.ReadLine();
            hero.AddItem(item);
        }
        else if (choice == "9")
        {
            Console.Write("Название предмета для удаления: ");
            string item = Console.ReadLine();
            hero.RemoveItem(item);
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

public class Character
{
    private readonly List<string> inventory = new List<string>();
    public string Name { get; }
    public string CharacterClass { get; }
    public int MaxHealth { get; }

    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }
    public IReadOnlyList<string> Inventory
    {
        get { return inventory.AsReadOnly(); }
    }
    public Character(string name, int maxHealth)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустотой");

        if (maxHealth <= 0)
            throw new ArgumentException("Максимальное здоровье должно быть больше 0");

        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        CharacterClass = "Warrior";
        Level = 1;
        Experience = 0;
        Gold = 0;
        Strength = 10;
        Defense = 5;
    }

    public Character(string name, string сlass, int maxHealth, int level, int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустым");
        if (maxHealth <= 0)
            throw new ArgumentException("Максимальное здоровье должно быть больше нуля");
        if (level < 1)
            throw new ArgumentException("Уровень не может быть меньше 1");
        if (experience < 0 || gold < 0)
            throw new ArgumentException("Опыт и золото не могут быть отрицательными");

        Name = name;
        CharacterClass = сlass;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public static Character Load(string file)
    {
        string line = File.ReadAllText(file).Trim();
        string[] parts = line.Split('|');

        string name = parts[0];
        string сlass = parts[1];
        int maxHealth = int.Parse(parts[2]);
        int level = int.Parse(parts[3]);
        int experience = int.Parse(parts[4]);
        int gold = int.Parse(parts[5]);
        int strength = int.Parse(parts[6]);
        int defense = int.Parse(parts[7]);
        return new Character(name, сlass, maxHealth, level, experience, gold, strength, defense);
    }
    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentException("Урон не может быть минусовым");
        Health -= damage;
        if (Health < 0)
            Health = 0;
    }

    public void Heal(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Лечение не может быть минусовым");

        Health += amount;
        if (Health > MaxHealth)
            Health = MaxHealth;
    }
    public void GainExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Опыт не может быть минусовым");

        Experience += amount;
    }
    public void LevelUp()
    {
        Level++;
        Strength += 2;
        Defense += 1;
        Health = MaxHealth;
    }
    public void AddGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Количество золота не может быть минкусовым");

        Gold += amount;
    }
    public void SpendGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Сумма траты не может быть минусовой");

        if (amount > Gold)
            throw new InvalidOperationException("Недостаточно средств");

        Gold -= amount;
    }
    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new InvalidOperationException("Название предмета не может быть пустым");

        inventory.Add(item);
    }
    public void RemoveItem(string item)
    {
        if (!inventory.Remove(item))
            throw new InvalidOperationException("Такого предмета нет в инвентаре");
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Имя: {Name} | Класс: {CharacterClass} | Уровень: {Level}");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth} | Опыт: {Experience} | Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength} | Защита: {Defense}");
        Console.WriteLine("Инвентарь: " + (inventory.Count > 0 ? string.Join(", ", inventory) : "пусто"));
    }
}
