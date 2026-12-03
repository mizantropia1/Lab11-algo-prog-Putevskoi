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



