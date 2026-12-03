Console.WriteLine("Шаг 1. Исходный код.");
int[] recordBooks = { 1042, 1058, 1071, 1093, 1105 };
int target = 1071;
bool found = false;

foreach (int number in recordBooks) {
    if (number == target) {
        found = true;
        break;
    }
}
Console.WriteLine(found ? "Студент найден" : "Студент не найден");



Console.WriteLine();
Console.WriteLine("Шаг 1. Выполненное задание.");
int[] recordBooks1 = { 1042, 1058, 1071, 1093, 1105 };
int target1 = 1100;
bool found1 = false;

foreach (int number1 in recordBooks1) {
    if (number1 == target1) {
        found1 = true;
        break;
    }
}
Console.WriteLine(found1 ? "Студент найден" : "Студент не найден");



Console.WriteLine();
Console.WriteLine("Шаг 2. Исходный код.");
int variant = 17;
bool isPrime = true;

for (int divisor = 2; divisor < variant; divisor++) {
    if (variant % divisor == 0) {
        isPrime = false;
        break;
    }
}

Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");



Console.WriteLine();
Console.WriteLine("Шаг 2. Выполненное задание.");
int variant1 = 1;
bool isPrime1 = true;

if (variant1 < 2) {
    Console.WriteLine("Единица - ни простое, ни составное число");
} else {
    for (int divisor1 = 2; divisor1 < variant1; divisor1++) {
        if (variant1 % divisor1 == 0) {
            isPrime1 = false;
            break;
        }
    }
    Console.WriteLine(isPrime1 ? "Номер варианта простой" : "Номер варианта составной");
}



Console.WriteLine();
Console.WriteLine("Шаг 3. Исходный код.");
int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
int sum = 0;

foreach (int points in pointsPerLab) {
    if (points < 0) {
        continue; // -1 означает несданную работу
    }
    sum += points;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum}");



Console.WriteLine();
Console.WriteLine("Шаг 3. Выполненное задание.");
int[] pointsPerLab1 = { 8, -1, 10, 9, -1, 7 };
int sum1 = 0;
int submitted1 = 0;

foreach (int points1 in pointsPerLab1) {
    if (points1 < 0) {
        continue;
    }
    sum1 += points1;
    submitted1++;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum1}");
Console.WriteLine($"Количество сданных работ: {submitted1}");



Console.WriteLine();
Console.WriteLine("Шаг 4. Исходный код.");
int[] groupIds = { 101, 104, 107, 104, 110 };
bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length; i++) {
    for (int j = i + 1; j < groupIds.Length; j++) {
        if (groupIds[i] == groupIds[j]) {
            hasDuplicates = true;
            break;
        }
    }
}

Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");



Console.WriteLine();
Console.WriteLine("Шаг 4. Выполненное задание.");
int[] groupIds1 = { 101, 104, 107, 104, 110 };
bool hasDuplicates1 = false;
for (int i = 0; i < groupIds1.Length && !hasDuplicates1; i++) {
    for (int j = i + 1; j < groupIds1.Length; j++) {
        if (groupIds1[i] == groupIds1[j]) {
            Console.WriteLine($"Повторяющиеся номера зачётки: {groupIds1[i]} и {groupIds1[j]}");
            hasDuplicates1 = true;
            break;
        }
    }
}
if (!hasDuplicates1) 
{
    Console.WriteLine("Все номера уникальны");
}



Console.WriteLine();
Console.WriteLine("Шаг 5. Исходный код.");
int days3 = 5;
int lessonsPerDay3 = 6;
bool found3 = false;

for (int day3 = 1; day3 <= days3 && !found3; day3++) {
    for (int lesson3 = 1; lesson3 <= lessonsPerDay3; lesson3++) {
        bool isFree3 = (day3 == 3 && lesson3 == 4); // заглушка: окно только тут

        if (isFree3) {
            Console.WriteLine($"Свободный слот: день {day3}, урок {lesson3}");
            found3 = true;
            break;
        }
    }
}

if (!found3)
{
    Console.WriteLine("Свободных слотов нет");
}



Console.WriteLine();
Console.WriteLine("Задача А.");
int[] numbers2 = { 7, 14, 21, 28, 35 };
int target2 = 28;
int foundIndex2 = -1;
for (int i = 0; i < numbers2.Length; i++) {
    if (numbers2[i] == target2) {
        foundIndex2 = i;
        break;
    }
}
Console.WriteLine(foundIndex2 >= 0 ? $"Число найдено, индекс {foundIndex2}" : "Числа нет в массиве");



Console.WriteLine();
Console.WriteLine("Задача В.");
int[] values = { 12, 7, 8, 5, 20, 3, 10 };
int evenSum = 0;

foreach (int value in values) {
    if (value % 2 != 0) {
        continue;
    }
    evenSum += value;
}

Console.WriteLine($"Сумма чётных чисел: {evenSum}");



Console.WriteLine();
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
Console.WriteLine("Вариант 3. Сумма без кратных трём.");
int[] nums = { 3, 8, 9, 12, 5, 14, 6 };
int total3 = 0;

foreach (int n in nums) {
    if (n % 3 == 0) {
        continue;
    }
    total3 += n;
}

Console.WriteLine($"Сумма чисел, не кратных трём: {total3}");



Console.WriteLine();
Console.WriteLine("Вариант 8. Общий элемент двух массивов.");
int[] mas1 = { 5, 12, 20, 33 };
int[] mas2 = { 8, 33, 41 };
bool flag = false;

for (int i = 0; i < mas1.Length && !flag; i++) {
    for (int j = 0; j < mas2.Length; j++) {
        if (mas1[i] == mas2[j]) {
            Console.WriteLine($"Общее число: {mas1[i]}");
            flag = true;
            break;
        }
    }
}

if (!flag)
{
    Console.WriteLine("Общих чисел нет");
}



Console.WriteLine();
Console.WriteLine("Дополнительное задание. Пара чисел с заданной суммой.");
int[] mas = { 3, 8, 2, 11, 5, 6 };
int targetB = 13;
bool pairFound = false;
for (int i = 0; i < mas.Length && !pairFound; i++) {
    for (int j = i + 1; j < mas.Length; j++) {
        if (mas[i] + mas[j] == targetB) {
            Console.WriteLine($"Пара с суммой {targetB}: индексы {i} и {j} (числа {mas[i]} и {mas[j]})");
            pairFound = true;
            break;
        }
    }
}
if (!pairFound) {
    Console.WriteLine("Пара не найдена");
}