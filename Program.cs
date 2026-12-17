PrintHeader("Антон");

Console.Write("Сколько оценок ввести? ");
int count = int.Parse(Console.ReadLine());
int[] grades = new int[count];

for (int i = 0; i < count; i++)
{
    Console.Write($"Оценка {i + 1} (от 2 до 5): ");
    int grade = int.Parse(Console.ReadLine());
    if (grade < 2 || grade > 5)
    {
        Console.WriteLine("Такой оценки не бывает, повторите ввод");
        i--;
        continue;
    }
    grades[i] = grade;
}

Console.WriteLine("Оценки в обратном порядке:");
for (int i = grades.Length - 1; i >= 0; i--)
{
    Console.WriteLine(grades[i]);
}

double average = CalculateAverage(grades);
int fives = CountFives(grades);
Console.WriteLine($"Средний балл: {average}, пятёрок: {fives}");
if (average >= 4.5)
{
    Console.WriteLine("Отличный результат!");
}
else
{
    Console.WriteLine("Есть куда расти");
}

Console.WriteLine("Поиск оценки (для выхода введите -1)");
while (true)
{
    Console.Write("Какую оценку найти? ");
    int target = int.Parse(Console.ReadLine());
    if (target == -1) break;
    int index = FindGrade(grades, target);
    if (index == -1) Console.WriteLine("Такой оценки в журнале нет");
    else Console.WriteLine($"Оценка найдена на позиции {index + 1}");
}

PrintFooter();


void PrintHeader(string name)
{
    Console.WriteLine("^_^");
    Console.WriteLine($"Журнал успеваемости студента {name}");
}

double CalculateAverage(int[] grades)
{
    int sum = 0;
    foreach (int grade in grades)
    {
        sum += grade;
    }
    return (double)sum / grades.Length;
}

int CountFives(int[] grades)
{
    int counter = 0;
    foreach (int grade in grades)
    {
        if (grade == 5) counter++;
    }
    return counter;
}

int FindGrade(int[] grades, int target)
{
    for (int i = 0; i < grades.Length; i++)
    {
        if (grades[i] == target) { return i; }
    }
    return -1;
}

void PrintFooter()
{
    Console.WriteLine("Конец работы");
}
