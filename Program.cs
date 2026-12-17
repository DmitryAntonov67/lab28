// Найди ошибку: копия изменила оригинал
// int[] source = { 3, 1, 2 };
// int[] copy = CopyArray(source);
// copy[0] = 100;
// Console.WriteLine($"Исходный: [{string.Join(" ", source)}]");
// Console.WriteLine($"Копия: [{string.Join(" ", copy)}]");

// // Найди ошибку: последний элемент не проверяется
// int[] testArr = { 4, 8, 12 };
// Console.WriteLine($"Индекс 12 в [4 8 12]: {LinearSearch(testArr, 12)}");
// Console.WriteLine($"Индекс 12 в: {LinearSearch(new int[] { 12 }, 12)}");
// Console.WriteLine($"Индекс 12 в []: {LinearSearch(new int[0], 12)}");

// // Найди ошибку: обмен потерял значение
// int[] swapTest = { 3, 1, 2 };
// BubbleSort(swapTest);
// Console.WriteLine($"После исправления обмена: [{string.Join(" ", swapTest)}]");

// Основная часть
int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}

int target = ReadIntInRange("Какое число найти: ", -100, 100);

int originalIndex = LinearSearch(numbers, target);

int[] bubbleSorted = CopyArray(numbers);
int[] selectionSorted = CopyArray(numbers);

BubbleSort(bubbleSorted);
SelectionSort(selectionSorted);

int sortedLinearIndex = LinearSearch(bubbleSorted, target);
int sortedBinaryIndex = BinarySearchFirst(bubbleSorted, target);

Console.WriteLine();
Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine();
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
Console.WriteLine();

PrintSearchResult("Линейный поиск в исходном массиве", originalIndex);
PrintSearchResult("Линейный поиск в отсортированном массиве", sortedLinearIndex);
PrintSearchResult("Двоичный поиск в отсортированном массиве", sortedBinaryIndex);

// самостоятельное задание (вариант 1)
int[] descendingSorted = CopyArray(numbers);
BubbleSortDescending(descendingSorted);
Console.WriteLine();
Console.WriteLine($"Сортировка по убыванию (самостоятельное задание): [{string.Join(" ", descendingSorted)}]");


int[] CopyArray(int[] source)
{
    int[] copy = new int[source.Length];
    for (int i = 0; i < source.Length; i++)
        copy[i] = source[i];
    return copy;
}

int LinearSearch(int[] array, int searchTarget)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == searchTarget)
            return i;
    }
    return -1;
}

int BinarySearchFirst(int[] array, int searchTarget)
{
    int left = 0;
    int right = array.Length - 1;
    int result = -1;

    while (left <= right)
    {
        int middle = left + (right - left) / 2;

        if (array[middle] == searchTarget)
        {
            result = middle;
            right = middle - 1;
        }
        else if (array[middle] < searchTarget)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }

    return result;
}

void BubbleSort(int[] array)
{
    for (int pass = 0; pass < array.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < array.Length - 1 - pass; i++)
        {
            if (array[i] > array[i + 1])
            {
                int temp = array[i];
                array[i] = array[i + 1];
                array[i + 1] = temp;
                swapped = true;
            }
        }

        if (!swapped)
            break;
    }
}

void SelectionSort(int[] array)
{
    for (int i = 0; i < array.Length - 1; i++)
    {
        int minIndex = i;

        for (int j = i + 1; j < array.Length; j++)
        {
            if (array[j] < array[minIndex])
                minIndex = j;
        }

        int temp = array[i];
        array[i] = array[minIndex];
        array[minIndex] = temp;
    }
}

int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}

void PrintSearchResult(string title, int index)
{
    if (index == -1)
        Console.WriteLine($"{title}: значение не найдено");
    else
        Console.WriteLine($"{title}: первый индекс {index}");
}

// самостоятельное задание (вариант 1)
void BubbleSortDescending(int[] array)
{
    for (int pass = 0; pass < array.Length - 1; pass++)
    {
        bool swapped = false;

        for (int i = 0; i < array.Length - 1 - pass; i++)
        {
            if (array[i] < array[i + 1])
            {
                int temp = array[i];
                array[i] = array[i + 1];
                array[i + 1] = temp;
                swapped = true;
            }
        }

        if (!swapped)
            break;
    }
}