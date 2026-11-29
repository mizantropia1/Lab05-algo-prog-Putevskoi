Console.WriteLine("Шаг 1. Исходный код.");
int dayNumber = 6;

switch (dayNumber) {
    case 6 or 7: Console.WriteLine("Выходной"); break;
    default: Console.WriteLine("Будний"); break;
}



Console.WriteLine();
Console.WriteLine("Шаг 1. Выполненное задание.");
int dayNumber1 = 5;

switch (dayNumber1)
{
    case 5 or 6 or 7: Console.WriteLine("Выходной"); break;
    default: Console.WriteLine("Будний"); break;
}



Console.WriteLine();
Console.WriteLine("Шаг 2. Исходный код.");
int score = 78;

switch (score)
{
    case >= 0 and < 50:
        Console.WriteLine("Неудовлетворительно");
        break;
    case >= 50 and < 70:
        Console.WriteLine("Удовлетворительно");
        break;
    case >= 70 and < 85:
        Console.WriteLine("Хорошо");
        break;
    case >= 85 and <= 100:
        Console.WriteLine("Отлично");
        break;
    default:
        Console.WriteLine("Некорректный балл");
        break;
}



Console.WriteLine();
Console.WriteLine("Шаг 2. Выполненное задание.");
int score1 = 78;

switch (score1)
{
    case >= 0 and < 40:
        Console.WriteLine("Неудовлетворительно");
        break;
    case >= 40 and < 60:
        Console.WriteLine("Удовлетворительно");
        break;
    case >= 60 and < 80:
        Console.WriteLine("Хорошо");
        break;
    case >= 80 and <= 100:
        Console.WriteLine("Отлично");
        break;
    default:
        Console.WriteLine("Некорректный балл");
        break;
}



Console.WriteLine();
Console.WriteLine("Шаг 3. Исходный код.");
int score2 = 78;

string result = score2 switch {
    >= 85 => "Отлично",
    >= 70 => "Хорошо",
    >= 50 => "Удовлетворительно",
    >= 0 => "Неудовлетворительно",
    _ => "Некорректный балл"
};

Console.WriteLine(result);



Console.WriteLine();
Console.WriteLine("Шаг 3. Выполненное задание.");
int temp = 24;

string result1 = temp switch
{
    < 0 => "Мороз",
    >= 0 and <= 14 => "Прохладно",
    >= 15 and <= 24 => "Комфортно",
    >= 25 and <= 34 => "Жарко",
    >= 35 => "Очень жарко"
};

Console.WriteLine(result1);



Console.WriteLine();
Console.WriteLine("Шаг 4. Исходный код.");
string role = "user";

string result2 = role switch {
    "admin" => "Полный доступ",
    not "admin" => "Ограниченный доступ"
};

Console.WriteLine(result2);



Console.WriteLine();
Console.WriteLine("Шаг 4. Выполненное задание.");
string role1 = "teacher";

string result3 = role1 switch {
    "teacher" => "Доступ преподавателя",
    "admin" => "Полный доступ",
    not "admin" => "Ограниченный доступ"
};

Console.WriteLine(result3);



Console.WriteLine();
Console.WriteLine("Шаг when. Исходный код.");
int age = 20;
bool hasTicket = true;

switch (age) {
    case >= 18 when hasTicket:
        Console.WriteLine("Вход разрешён");
        break;
    case >= 18:
        Console.WriteLine("Нет билета");
        break;
    default:
        Console.WriteLine("Возраст не подходит");
        break;
}



Console.WriteLine();
Console.WriteLine("Шаг when. Выполненное задание.");
int age1 = 16;
bool hasTicket1 = true;

switch (age1) {
    case >= 18 when hasTicket1 == true:
        Console.WriteLine("Вход разрешён");
        break;
    case >= 18 when hasTicket1 == false:
        Console.WriteLine("Нет билета");
        break;
    default:
        Console.WriteLine("Возраст не подходит");
        break;
}



Console.WriteLine();
Console.WriteLine("Шаг 5. Исходный код.");
int level = 2;

switch (level)
{
    case 1:
        Console.WriteLine("Начальный уровень");
        break;
    case 2:
        Console.WriteLine("Средний уровень");
        goto case 1;
    case 3:
        Console.WriteLine("Продвинутый уровень");
        break;
}



Console.WriteLine();
Console.WriteLine("Задача А. Время года.");
Console.Write("Введите номер месяца: ");
int month = int.Parse(Console.ReadLine());

string season = month switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    9 or 10 or 11 => "Осень",
    _ => "Неверный месяц"
};

Console.WriteLine(season);



Console.WriteLine();
Console.WriteLine("Задача В. День недели.");
Console.Write("Введите номер дня недели: ");
int day = int.Parse(Console.ReadLine());

string result4 = day switch {
    1 or 2 or 3 or 4 or 5 => "Будний",
    6 or 7 => "Выходной",
    _ => "Некорректный день"
};

Console.WriteLine(result4);



Console.Write("Введите свою фамилию: "); 
string surname = Console.ReadLine()!.Trim(); 
 
if (string.IsNullOrEmpty(surname)) { 
    Console.WriteLine("Фамилия не введена. Завершение работы."); 
    return; 
} 
 
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear); 
 
var assigned = Enumerable.Range(1, 10) 
    .OrderBy(_ => rnd.Next()) 
    .Take(2) 
    .OrderBy(x => x) 
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}"); 



Console.WriteLine();
Console.WriteLine("Вариант 2. Категория результата.");
Console.Write("Введите результат (0–100): ");
int score3 = int.Parse(Console.ReadLine());

string category3 = score3 switch {
    >= 0 and <= 39 => "Неудовлетворительно",
    >= 40 and <= 59 => "Удовлетворительно",
    >= 60 and <= 79 => "Хорошо",
    >= 80 and <= 100 => "Отлично",
    _ => "Ошибка"
};

Console.WriteLine(category3);



Console.WriteLine();
Console.WriteLine("Вариант 7. Уровень игрока.");
Console.Write("Введите количество очков: ");
int points = int.Parse(Console.ReadLine());

string lvl = points switch {
    < 0 => "Ошибка",
    <= 999 => "Новичок",
    <= 4999 => "Опытный",
    <= 9999 => "Продвинутый",
    _ => "Мастер"
};

Console.WriteLine(lvl);



Console.WriteLine();
Console.WriteLine("Дополнительное задание. Первый вариант.");
int number5 = 42;

string result5 = number5 switch {
    < 0 => "Отрицательное",
    <= 9 => "Однозначное",
    <= 99 => "Двузначное",
    _ => "Трёхзначное или больше"
};

Console.WriteLine(result5);



Console.WriteLine();
Console.WriteLine("Дополнительное задание. Второй вариант.");
int number6 = 2;

string result6 = number6 switch {
    1 or 2 or 3 => "Маленькое число",
    < 0 => "Отрицательное",
    <= 9 => "Однозначное",
    <= 99 => "Двузначное",
    _ => "Трёхзначное или больше"
};

Console.WriteLine(result6);