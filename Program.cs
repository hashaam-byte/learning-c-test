// See https://aka.ms/new-console-template for more information
//SECTION A
Console.WriteLine("enter any number that first comes to your head");
double number1 = double.Parse(Console.ReadLine()!);
Console.WriteLine("enter any number that comes to your head after the first number");
double number2 = double.Parse(Console.ReadLine()!);
Console.WriteLine($"Addition ({number1} + {number2}) = {number1 + number2}");
Console.WriteLine($"Subtraction ({number1} - {number2}) = {number1 - number2}");
Console.WriteLine($"Division ({number1} / {number2}) = {number1 / number2}");
Console.WriteLine($"Multiplication ({number1} * {number2}) = {number1 * number2}");
Console.WriteLine($"Modulus ({number1} % {number2}) = {number1 % number2}");
 // Console.Writeline enables me to be able to write any sentence in the bracket as done above ,
 // then double.parse enables it to change give me the answer to any of the equation below as a decimal or a whole number 
 // the exclamation mark after the read line tells it that the user would definitely write something and it would not be null
 // then addition is +, subtraction is - , multiplication is *, modulus is %,  and division is /

Console.WriteLine("write any number of your choice");
double number = double.Parse(Console.ReadLine()!);
Console.WriteLine($"square root ({number}) = {Math.Sqrt(number)}");
Console.WriteLine($"Rounded to 2 decimal place ({number}) = {Math.Round(Math.Sqrt(number),2)}");
Console.WriteLine($" biggest between the square root and the decimal number is \n{Math.Max(Math.Sqrt(number), Math.Round(Math.Sqrt(number),2))}");
// the Math.Sqrt enables me to be able to find the square root of a number.
// the Math.Round enables me to be able to round a number to a specified number of decimal places.
// the Math.Max enables me to be able to find the maximum value between two numbers.

//section B
Console.WriteLine("enter your full name");
string Name = Console.ReadLine()!;
Console.WriteLine($" changed to uppercase {Name.ToUpper()}");
Console.WriteLine($"length of name {Name.Length}");
Console.WriteLine($"contains 'a' {Name.Contains("a")}");
Console.WriteLine($"first three characters are {Name.Substring(0, 3)}");
Console.WriteLine($"enter your age pls");
int age = int.Parse(Console.ReadLine()!);
Console.WriteLine($"Hello, my name is {Name} and I am {age} years old.");

//Section C
Console.WriteLine("enter any number from 1 to 7");
int day = int.Parse(Console.ReadLine()!);
switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;
    case 2:
        Console.WriteLine("Tuesday");
        break;
    case 3:
        Console.WriteLine("Wednesday");
        break;
    case 4:
        Console.WriteLine("Thursday");
        break;
    case 5:
        Console.WriteLine("Friday");
        break;
    case 6:
        Console.WriteLine("Saturday");
        break;
    case 7:
        Console.WriteLine("Sunday");
        break;
    default:
        Console.WriteLine("Invalid day");
        break;
}
 //section D 
 Console.WriteLine("enter your weight ");
 double weight = double.Parse(Console.ReadLine()!);
 Console.WriteLine("enter  your height ");
 double height = double.Parse(Console.ReadLine()!);
 double bmi = weight / (height * height);
 if (bmi < 18.5) Console.WriteLine("Underweight");
 else if (bmi < 25) Console.WriteLine("Normal weight");
 else if (bmi < 30) Console.WriteLine("Overweight");
 else Console.WriteLine("Obesity");
 Console.WriteLine($"enter any integer number");
 int integer = int.Parse(Console.ReadLine()!);
 if (integer % 2 == 0) Console.WriteLine("Even");
 else Console.WriteLine("Odd");
