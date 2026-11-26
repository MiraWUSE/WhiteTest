using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Задача 1. Меняй эти значения, чтобы выполнить тесты из отчёта.
int course = 1;              // 1 = Север, 2 = Северо-Восток, 3 = Восток.
bool reactor1 = true;        // Работает ли первый реактор?
bool reactor2 = true;        // Работает ли второй реактор?
bool iceBeltOk = true;       // Исправен ли ледовый пояс?
bool icebergsAhead = false;  // Есть ли айсберги впереди?

CheckIcebreaker(course, reactor1, reactor2, iceBeltOk, icebergsAhead);

Console.WriteLine();

// Задача 2. В исходном условии 18 противней.
int trays = 18;
CalculateBakery(trays);

static void CheckIcebreaker(int course, bool reactor1, bool reactor2,
    bool iceBeltOk, bool icebergsAhead)
{
    switch (course) // S01. Выбор курса: ветви B1, B2, B3, B4.
    {
        case 1: // B1.
            Console.WriteLine("Курс: Север"); // S02.
            break; // S03.
        case 2: // B2.
            Console.WriteLine("Курс: Северо-Восток"); // S04.
            break; // S05.
        case 3: // B3.
            Console.WriteLine("Курс: Восток"); // S06.
            break; // S07.
        default: // B4.
            Console.WriteLine("Ошибка: неверный курс."); // S08.
            return; // S09. Не проверяем полный ход при неверном курсе.
    }

    // MC/DC: F = A && B && C && D.
    // A = reactor1, B = reactor2, C = iceBeltOk, D = !icebergsAhead.
    if (reactor1 && reactor2 && iceBeltOk && !icebergsAhead) // S10. B5/B6.
    {
        Console.WriteLine("Полный ход разрешён."); // S11. B5.
    }
    else
    {
        Console.WriteLine("Полный ход запрещён."); // S12. B6.
    }
}

static void CalculateBakery(int trays)
{
    if (trays < 0 || trays > 18)
    {
        Console.WriteLine("Ошибка: число противней должно быть от 0 до 18.");
        return;
    }

    int butter = 0;
    int chocolate = 0;

    for (int i = 1; i <= trays; i++)
    {
        butter += 50; // Обычная порция на любой противень.

        if (i % 4 == 0) // Каждый четвёртый противень.
        {
            butter += 50; // Ещё 50 г, всего 100 г на этот противень.
            chocolate++;
        }
    }

    Console.WriteLine($"Количество противней: {trays}");
    Console.WriteLine($"Расход масла: {butter} г");
    Console.WriteLine($"Шоколадных партий: {chocolate}");
}
