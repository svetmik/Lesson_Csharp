
using Lesson1;

MMath _lclMath = new MMath();


Console.WriteLine("Пользователь, введите размер массива: ");


var array = new int [int.Parse(Console.ReadLine())];


for (int i = 0; i < array.Length; i++)
{
    array[i] = int.Parse(Console.ReadLine());
}

foreach (var elm in array)
{
    Console.WriteLine(elm);
    Console.WriteLine(_lclMath.factorial(elm));
}


Console.WriteLine("Max: " + _lclMath.Max(array));
Console.WriteLine("Min: " + _lclMath.Min(array));
Console.WriteLine("Sum: " + _lclMath.Sum(array));


