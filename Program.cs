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
if (!hasDuplicates1) {
    Console.WriteLine("Все номера уникальны");
}