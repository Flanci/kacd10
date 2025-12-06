using System;
using System.Collections.Generic;

public class MyVector<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;

    // Конструктор 1
    public MyVector(int initialCapacity, int capacityIncrement)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Начальная емкость не может быть отрицательной");

        if (capacityIncrement < 0)
            throw new ArgumentOutOfRangeException(nameof(capacityIncrement), "Приращение емкости не может быть отрицательным");

        this.elementData = new T[initialCapacity];
        this.capacityIncrement = capacityIncrement;
        this.elementCount = 0;
    }

    //2)для создания пустого вектора с начальной ёмкостью и значением приращения ёмкости по умолчанию
    public MyVector(int initialCapacity) : this(initialCapacity, 0)
    {
    }

    //3)для создания пустого вектора с начальной ёмкостью по умолчанию(10) и значением приращения ёмкости по умолчанию (0)
    public MyVector() : this(10, 0)
    {
    }

    //4) Конструктор  для создания вектора и заполнения его элементами из передаваемого массива a
    public MyVector(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        this.elementCount = a.Length;
        this.elementData = new T[elementCount];
        this.capacityIncrement = 0;
        Array.Copy(a, elementData, elementCount);
    }

    // Метод для вывода вектора в консоль
    public void Print(string message = null)
    {
        if (!string.IsNullOrEmpty(message))
            Console.Write($"{message}: ");

        Console.Write("[");
        for (int i = 0; i < elementCount; i++)
        {
            Console.Write(elementData[i]);
            if (i < elementCount - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");
    }

    // Метод для получения строкового представления вектора
    public override string ToString()
    {
        var elements = new string[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            elements[i] = elementData[i]?.ToString() ?? "null";
        }
        return $"[{string.Join(", ", elements)}] (Size: {elementCount}, Capacity: {elementData.Length})";
    }

    // 5) Метод для добавления элемента в конец вектора
    public void Add(T e)
    {
        EnsureCapacity(elementCount + 1);
        elementData[elementCount] = e;
        elementCount++;
    }

    // 6) Метод для добавления элементов из массива.
    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(elementCount + a.Length);
        Array.Copy(a, 0, elementData, elementCount, a.Length);
        elementCount += a.Length;
    }

    // 7) Метод для удаления всех элементов из вектора.
    public void Clear()
    {
        for (int i = 0; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = 0;
    }

    // 8) Метод для проверки, находится ли указанный объект 
    public bool Contains(object o)
    {
        return IndexOf(o) != -1;
    }

    // 9) Метод для проверки, содержатся ли указанные объекты
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            if (IndexOf(item) == -1)
                return false;
        }
        return true;
    }

    // 10) Метод для проверки пустоты
    public bool IsEmpty()
    {
        return elementCount == 0;
    }

    // 11) Метод для удаления указанного объекта
    public bool Remove(T o)
    {
        int index = IndexOf(o);
        if (index != -1)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    // 12) Метод для удаления указанных объектов
    public bool RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        for (int i = 0; i < a.Length; i++)
        {
            if (Remove(a[i]))
                modified = true;
        }
        return modified;
    }

    // 13) Метод для оставления только указанных объектов
    public bool RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        var retainSet = new HashSet<T>(a);

        for (int i = elementCount - 1; i >= 0; i--)
        {
            if (!retainSet.Contains(elementData[i]))
            {
                RemoveAt(i);
                modified = true;
            }
        }
        return modified;
    }

    // 14) Метод для получения размера
    public int Size()
    {
        return elementCount;
    }

    // 15) Метод для возвращения массива объектов
    public object[] ToArray()
    {
        object[] array = new object[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            array[i] = elementData[i];
        }
        return array;
    }

    // 16) Метод для возвращения массива объектов
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        if (a.Length < elementCount)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        Array.Copy(elementData, a, elementCount);
        if (a.Length > elementCount)
            a[elementCount] = default(T);

        return a;
    }

    // 17) Метод для добавления элемента в указанную позицию
    public void Add(int index, T e)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        EnsureCapacity(elementCount + 1);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
        }
        elementData[index] = e;
        elementCount++;
    }

    // 18) Метод для добавления элементов в указанную позицию
    public void AddAll(int index, T[] a)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        if (a == null)
            throw new ArgumentNullException(nameof(a));

        if (a.Length == 0)
            return;

        EnsureCapacity(elementCount + a.Length);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
        }
        Array.Copy(a, 0, elementData, index, a.Length);
        elementCount += a.Length;
    }

    // 19) Метод для возвращения элемента в указанной позиции
    public T Get(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        return elementData[index];
    }
    // 20) Метод для возвращения индекса указанного объекта
    public int IndexOf(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 21) Метод для нахождения последнего вхождения указанного объекта
    public int LastIndexOf(object o)
    {
        if (o == null)
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 22) Метод для удаления и возвращения элемента в указанной позиции
    public T Remove(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
        return oldValue;
    }

    // 23) Метод для замены элемента в указанной позиции
    public T Set(int index, T e)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        elementData[index] = e;
        return oldValue;
    }

    // 24) Метод для возвращения части вектора
    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Начальный индекс не может быть отрицательным");

        if (toIndex > elementCount)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Конечный индекс превышает размер вектора");

        if (fromIndex > toIndex)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        MyVector<T> subVector = new MyVector<T>(toIndex - fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subVector.Add(elementData[i]);
        }
        return subVector;
    }

    // 25) Метод для обращения к первому элементу вектора
    public T FirstElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[0];
    }

    // 26) Метод для обращения к последнему элементу
    public T LastElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[elementCount - 1];
    }

    // 27) Метод для удаления элемента в заданной позиции
    public void RemoveElementAt(int pos)
    {
        Remove(pos);
    }

    // 28) Метод для удаления нескольких подряд идущих элементов
    public void RemoveRange(int begin, int end)
    {
        if (begin < 0 || begin >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(begin), "Начальный индекс вне диапазона");

        if (end < 0 || end > elementCount)
            throw new ArgumentOutOfRangeException(nameof(end), "Конечный индекс вне диапазона");

        if (begin > end)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        if (begin == end)
            return;

        int numMoved = elementCount - end;
        Array.Copy(elementData, end, elementData, begin, numMoved);

        int newSize = elementCount - (end - begin);
        for (int i = newSize; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = newSize;
    }

    // Вспомогательный метод для увеличения емкости
    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity;
            if (capacityIncrement > 0)
            {
                newCapacity = elementData.Length + capacityIncrement;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }
            else
            {
                newCapacity = elementData.Length * 2;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }

    //метод для удаления по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
    }

    // Свойства для доступа к полям
    public int Capacity => elementData.Length;
    public int ElementCount => elementCount;

    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }
}

class Program
{
    static void Main()
    {

        Console.WriteLine("1. Создание векторов:");
        MyVector<int> vector1 = new MyVector<int>();
        Console.WriteLine($"   Пустой вектор - {vector1}");

        MyVector<string> vector2 = new MyVector<string>(5);
        Console.WriteLine($"   Вектор емкостью 5 -> {vector2}");

        MyVector<double> vector3 = new MyVector<double>(3, 5);
        Console.WriteLine($"   Вектор с начальной емкостью 3 и приращением 5 - {vector3}");

        int[] initialArray = { 1, 2, 3, 4, 5 };
        MyVector<int> vector = new MyVector<int>(initialArray);
        Console.WriteLine($"   Вектор из массива - {vector}");
        vector.Print("   Вектор после создания");

        Console.WriteLine();

        Console.WriteLine("2. Добавление элементов:");
        vector.Add(6);
        vector.Print("  Добавление 6");

        vector.Add(7);
        vector.Add(8);
        vector.Print("   Добавление 7 и 8");

        vector.Add(2, 99);
        vector.Print("   Вставка 99 на позицию 2");

        int[] newArray = { 100, 101, 102 };
        vector.AddAll(newArray);
        vector.Print("   Добавление 100, 101, 102 из массива");

        Console.WriteLine($"   Размер вектора: {vector.Size()}");
        Console.WriteLine($"   Емкость вектора: {vector.Capacity}");

        Console.WriteLine();

        Console.WriteLine("3. Получение элементов:");
        Console.WriteLine($"   Первый элемент: {vector.FirstElement()}");
        Console.WriteLine($"   Последний элемент: {vector.LastElement()}");
        Console.WriteLine($"   Элемент по индексу 3: {vector.Get(3)}");
        Console.WriteLine($"   Элемент через индексатор [5]: {vector[5]}");

        Console.WriteLine();

        Console.WriteLine("4. Поиск элементов:");
        Console.WriteLine($"   Индекс числа 99: {vector.IndexOf(99)}");
        Console.WriteLine($"   Последний индекс числа 5: {vector.LastIndexOf(5)}");
        Console.WriteLine($"   Содержит 100: {vector.Contains(100)}");
        Console.WriteLine($"   Содержит 999: {vector.Contains(999)}");

        int[] checkArray = { 1, 2, 3 };
        Console.WriteLine($"   Содержит все {{1, 2, 3}}: {vector.ContainsAll(checkArray)}");

        Console.WriteLine();

        Console.WriteLine("5. Удаление элементов:");
        vector.Remove(2);
        vector.Print("  После удаления 99");


    }
}