//Write a program in C# that calculates the result of adding, subtracting,multiplying and dividing two numbers entered by the user.
//- In addition you should also calculate the rest of the division on the last line.
//- Input
//• 12
//• 3
//- Output
//• 12 + 3 = 15
//• 12 - 3 = 9
//• 12 x 3 = 36
//• 12 / 3 = 4
//• 12 mod 3 = 0//

using System;
class program1
{
    static void Main()
    {
        Console.Write("nhap so thu nhat:");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write("nhap so thu hai:");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");

        if (num2 != 0)
        {
            Console.WriteLine($"{num1}/ {num2}= {num1 / num2}");
            Console.WriteLine($"{num1} mod  {num2}= {num1 % num2}");
        }
        else
        {
            Console.WriteLine("khong the chia cho 0.");
        }
    }
}
