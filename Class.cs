using System;

static void PrintTable(string[] teams, double[] avgSpeeds, int n)
{
    for (int i = 0; i < n; i++)
    {
        Console.WriteLine($"Номер команды: {i + 1}");
        Console.WriteLine($"Команда: {teams[i]}");
        Console.WriteLine($"Средняя скорость: {avgSpeeds[i]}");
    }
}
Console.WriteLine("Начните работу нажав любую кнопку, для выхода нажмите exit");
while (Console.ReadLine() != "exit")
{
    Console.WriteLine("Введите количество участников квалификации:");
    int count_teams = int.Parse(Console.ReadLine());
    string[] teams = new string[count_teams];
    double[] avgSpeeds = new double[count_teams];
    for (int i = 0; i < count_teams; i++)
    {
        Console.WriteLine($"Участник #{i + 1}");
        Console.Write("Название команды: ");
        teams[i] = Console.ReadLine();
        Console.Write("Средняя скорость на круге: ");
        avgSpeeds[i] = double.Parse(Console.ReadLine());
        Console.WriteLine();
    }
    Console.WriteLine();
    PrintTable(teams, avgSpeeds, count_teams);
    Console.WriteLine();
    for (int i = 0; i < count_teams; i++)
    {
        for (int j = i + 1; j < count_teams; j++)
        {
            if (avgSpeeds[i] <= avgSpeeds[j])
            {
                double n = avgSpeeds[i];
                avgSpeeds[i] = avgSpeeds[j];
                avgSpeeds[j] = n;
                string b = teams[i];
                teams[i] = teams[j];
                teams[j] = b;
            }
        }
    }
    Console.WriteLine();
    Console.WriteLine("Отсортированный массив по скорости");
    Console.WriteLine();
    PrintTable(teams, avgSpeeds, count_teams);
    Console.WriteLine();
    double sum_speeds = 0;
    for (int i = 0; i < count_teams; i++)
    {
        sum_speeds += avgSpeeds[i];
    }
    Console.WriteLine("Данные о скоростях");
    Console.WriteLine($"Самый быстрый болид: {teams[0]} {avgSpeeds[0]}");
    Console.WriteLine($"Самый медленный болид: {teams[count_teams - 1]} {avgSpeeds[count_teams-1]}");
    Console.WriteLine($"Средняя скорость на круге: {sum_speeds/count_teams}");
    Console.WriteLine();
    Console.WriteLine("Начните работу нажав любую кнопку, для выхода нажмите exit");
}