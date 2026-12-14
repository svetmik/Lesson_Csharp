
//using Lesson1;
//MMath _lclMath = new MMath();
//Console.WriteLine(_lclMath.factorial(5));
//Console.WriteLine(_lclMath.Max(new int[] {5, 6, 7, 8}));
//Console.WriteLine(_lclMath.Min(new int[] { 1, 2, 3}));


Console.WriteLine("Введите размер массива: ");

var count = int.Parse(Console.ReadLine());
var array = new int [count];


for (int i = 0; i < count; i++)
{
    array[i] = int.Parse(Console.ReadLine());
}

foreach (var elm in array)
{
    Console.WriteLine(elm);
}



