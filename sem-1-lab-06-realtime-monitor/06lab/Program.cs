using System.IO;
using System.Threading.Channels;
using System;

public class Program
{
    static double[] cpu = new double[20];
    static double[] ram = new double[20];
    static double[] temperature = new double[20];
    static int index = 0;
    static int klv = 0;
    public static void Main()
    {
       
        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += SaveData;
        monitor.Start();
        Console.ReadKey();
        monitor.Stop();
    }
    public static void SaveData(double ncpu, double nram, double ntemperature)
    {
        if (klv < 20)
        {
            cpu[klv] = ncpu;
            ram[klv] = nram;
            temperature[klv] = ntemperature;
            klv++;
        }
        else
        {
            for (int i = 0; i < 19; i++)
            {
                cpu[i] = cpu[i + 1];
                ram[i] = ram[i + 1];
                temperature[i] = temperature[i + 1];
            }
            cpu[19] = ncpu;
            ram[19] = nram;
            temperature[19] = ntemperature;
        }

        Console.Clear();
        Console.WriteLine("========================Сводка информации о состоянии пк==========================");
        Console.WriteLine($"CPU ({ncpu}%):  {Monitor.RenderGraph(cpu, klv)}");
        Console.WriteLine($"RAM ({nram}%):  {Monitor.RenderGraph(ram, klv)}");
        Console.WriteLine($"Temp ({ntemperature}°C): {Monitor.RenderGraph(temperature, klv, 30, 95)}");
        Console.WriteLine(" ");
        Console.WriteLine(" ");
        Console.WriteLine("CPU");
        DrawGraph(cpu, 100, 0, 5);
        Console.WriteLine(" ");
        Console.WriteLine("RAM");
        DrawGraph(ram, 100, 10, 5);
        Console.WriteLine(" ");
        Console.WriteLine("Temperature");
        DrawGraph(temperature, 95, 30, 5);
    }
    public static void DrawGraph(double[] mass, int max, int min, int step)
    {
        for (int lvl = max; lvl >= min; lvl -= step)
        {
            for (int i = 0; i < klv; i++)
            {
                if (mass[i] >= lvl)
                {
                    Console.Write("#");
                }
                else
                {
                    Console.Write(" ");
                }

            }
            Console.WriteLine($" | {lvl}");

        }
        Console.WriteLine("--------------------");
        
        
        for (int i = 0; i < klv; i++)
        {

            int sec = i + 1;
            if (sec < 10)
            {
                Console.Write(" ");
            }
            else
            {
                Console.Write(sec / 10);
            }
        }
        Console.WriteLine();
        for (int i = 0; i < klv; i++)
        {
            int sec = i + 1;
            Console.Write(sec % 10);
        }
        Console.WriteLine();
    }

}
public class Monitor
{
    public static string RenderGraph( int[] values)
    {
        int k = 0;
        if (values.Length > 0)
        { k = values[values.Length - 1]; }
        int hashes = k / 5;
        string result = "";
        for (int i = 0; i < 20; i++)
        {
            if (i < hashes)
                result += "#";
            else
                result += ".";
        }
        return result;
    }
    public static string RenderGraph(double[] n, int count, int min = 0, int max = 100)
    {
        if (count == 0) return "....................";
        double k = n[count - 1];
        int percent = (int)Math.Round((k - min) / (max - min) * 100);
        return RenderGraph(new int[] { percent });
    }

}