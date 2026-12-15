// int dayNumber = 5;

// switch (dayNumber) {
//     case 5 or 6 or 7: Console.WriteLine("Выходной"); break;
//     default: Console.WriteLine("Будни"); break;
// }

// int score = 78;

// switch (score)
// {
//     case >= 0 and < 39:
//         Console.WriteLine("Неудовлетворительно");
//         break;
//     case >= 40 and < 59:
//         Console.WriteLine("Удовлетворительно");
//         break;
//     case >= 60 and < 79:
//         Console.WriteLine("Хорошо");
//         break;
//     case >= 80 and <= 100:
//         Console.WriteLine("Отлично");
//         break;
//     default:
//         Console.WriteLine("Некорректный балл");
//         break;
// }


// int score = -1;

// string result = score switch
// {
//     >= 35 => "Очень жарко",
//     >= 25 => "Жарко",
//     >= 15 => "Комфортно",
//     >= 0 => "Прохладно",
//     _ => "Мороз",

// };

// Console.WriteLine(result);

// string role = "teacher";

// string result = role switch
// {
//     "teacher" => "Доступ преподавателя",
//     "admin" => "Полный доступ",
//     _ => "Ограниченный доступ"
// };

// Console.WriteLine(result);

// int age = 20;
// bool hasTicket = true;

// switch (age)
// {
//     case >= 18 when hasTicket:
//         Console.WriteLine("Вход разрешён");
//         break;
//     case >= 18:
//         Console.WriteLine("Нет билета");
//         break;
//     default:
//         Console.WriteLine("Возраст не подходит");
//         break;
// }

// int level = 2;

// switch (level)
// {
//     case 1:
//         Console.WriteLine("Начальный уровень");
//         break;
//     case 2:
//         Console.WriteLine("Средний уровень");
//         goto case 1;
//     case 3:
//         Console.WriteLine("Продвинутый уровень");
//         break;
// }
// Задание А
// Console.Write("Ведите номер месяца: ");
// int month = int.Parse(Console.ReadLine());

// string season = month switch
// {
//     12 or 1 or 2 => "Зима",
//     3 or 4 or 5 => "Весна",
//     6 or 7 or 8 => "Лето",
//     9 or 10 or 11 => "Осень",
//     _ => "Неверный месяц"
// };

// Console.WriteLine($"Время года: {season}");

// Задание Б
// Console.Write("Введите ваш возраст: ");
// int age = int.Parse(Console.ReadLine());

// string category = age switch
// {
//     < 0 => "Ошибка",
//     >= 0 and < 7 => "Ребёнок",
//     >= 7 and < 18 => "Подросток",
//     >= 18 and < 65 => "Взрослый",
//     >= 65 => "Пенсионер"
// };

// Console.WriteLine($"Вы {category}");

// Вариант 2
// Console.WriteLine();
// Console.WriteLine("Вариант 2");
// Console.WriteLine();

// Console.Write("Введите ваш балл: ");
// int ball = int.Parse(Console.ReadLine());

// string category1 = ball switch
// {
//     >= 0 and < 40 => "Неудовлетворительно",
//     >= 40 and < 60 => "Удовлетворительно",
//     >= 60 and < 80 => "Хорошо",
//     >= 80 and < 100 => "Отлично",
//     _ => "Ошибка"
// };

// Console.WriteLine($"Ваша оценка: {category1}");

// Вариант 6
Console.WriteLine();
Console.WriteLine("Вариант 6");
Console.WriteLine();

Console.Write("Введите вашу роль: ");
string role = Console.ReadLine();
bool verification = true;

if (role == "teacher") {
    Console.Write("У вас подтвержденный аккаунт? (true или false): ");
    verification = bool.Parse(Console.ReadLine());
}

string access = role switch
{
    "admin" => "Полный доступ",
    "teacher" when (verification == true) => "Доступ преподавателя",
    "teacher" when (verification == false) => "Требуется подтверждение",
    "user" => "Ограниченный доступ",
    _ => "Доступ запрещён"
};

Console.WriteLine(access);