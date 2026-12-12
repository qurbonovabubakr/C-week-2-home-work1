// 1)
// int n = int.Parse(Console.ReadLine());

// Console.WriteLine($"Even : {EvenCount(n)}");
// Console.WriteLine($"Odd : {OddCount(n)}");
// Console.WriteLine($"Zeros : {ZeroCount(n)}");
// Console.WriteLine($"Digits : {DigitCount(n)}");
// Console.WriteLine($"Min : {MinDigit(n)}");
// Console.WriteLine($"Max : {MaxDigit(n)}");
// Console.WriteLine($"Sum of Digits: {SumDigit(n)}");

// int EvenCount(int n)
// {
//     int cnt = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int d = i % 10;
//         if (d != 0 && d % 2 == 0)
//         {
//             cnt++;
//         }
//     }
//     return cnt;
// }

// int OddCount(int n)
// {
//     int cnt = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int d = i % 10;
//         if (d % 2 != 0)
//         {
//             cnt++;
//         }
//     }
//     return cnt;
// }

// int ZeroCount(int n)
// {
//     if (n == 0) return 1;
//     int cnt = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         if (i % 10 == 0)
//         {
//             cnt++;
//         }
//     }
//     return cnt;
// }

// int DigitCount(int n)
// {
//     if (n == 0) return 1;
//     int cnt = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         cnt++;
//     }
//     return cnt;
// }

// int MinDigit(int n)
// {
//     if (n == 0) return 0;
//     int mn = 9;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int d = i % 10;
//         if (d < mn)
//         {
//             mn = d;
//         }
//     }
//     return mn;
// }

// int MaxDigit(int n)
// {
//     int mx = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         int d = i % 10;
//         if (d > mx)
//         {
//             mx = d;
//         }
//     }
//     return mx;
// }

// int SumDigit(int n)
// {
//     int sum = 0;
//     for (int i = n; i > 0; i /= 10)
//     {
//         sum += i % 10;
//     }
//     return sum;
// }


// 2)
// int grade = int.Parse(Console.ReadLine());
// Console.WriteLine(CheckGrade(grade));

// char CheckGrade(int grade)
// {
//     if (grade >= 90 && grade <= 100)
//     {
//         return 'A';
//     }
//     else if (grade >= 80 && grade <= 89)
//     {
//         return 'B';
//     }
//     else if (grade >= 70 && grade <= 79)
//     {
//         return 'C';
//     }
//     else if (grade >= 60 && grade <= 69)
//     {
//         return 'D';
//     }
//     else
//     {
//         return 'F';
//     }
// }


// 3)
// int n = int.Parse(Console.ReadLine());

// int neg = 0;
// int pos = 0;
// int zero = 0;
// int even = 0;
// int odd = 0;
// int mx = int.MinValue;
// int mn = int.MaxValue;
// int sum = 0;

// for (int i = 0; i < n; i++)
// {
//     int a = int.Parse(Console.ReadLine());

//     if (a < 0) neg++;
//     else if (a > 0) pos++;
//     else zero++;

//     if (a % 2 == 0) even++;
//     else odd++;

//     if (a > mx) mx = a;
//     if (a < mn) mn = a;

//     sum += a;
// }

// Console.WriteLine($"Negative = {neg}");
// Console.WriteLine($"Positive = {pos}");
// Console.WriteLine($"Zeros = {zero}");
// Console.WriteLine($"Even = {even}");
// Console.WriteLine($"Odd = {odd}");
// Console.WriteLine($"Max = {mx}");
// Console.WriteLine($"Min = {mn}");
// Console.WriteLine($"Sum of Digits = {sum}");


// 4)
// int n = int.Parse(Console.ReadLine());
// int[] a = new int[n];
// for (int i = 0; i < n; i++)
// {
//     a[i] = int.Parse(Console.ReadLine());
// }
// for (int i = 0; i < n; i += 2)
//     Console.Write(a[i] + " ");

// 5)
// int n = int.Parse(Console.ReadLine());
// int[] a = new int[n];
// for (int i = 0; i < n; i++)
// {
//     a[i] = int.Parse(Console.ReadLine());
// }

// int cnt = 0;
// for (int i = 1; i < n; i++)
// {
//     if (a[i] > a[i - 1])
//     {
//         cnt++;
//     }

// }
// Console.WriteLine(cnt);


// 6)
// 


// 7)
// Console.Write("From = ");
// int x = int.Parse(Console.ReadLine());
// Console.Write("To = ");
// int y = int.Parse(Console.ReadLine());

// int[] a = new int[y - x + 1];
// for (int i = 0; i < a.Length; i++)
// {
//     a[i] = x + i;
//     Console.WriteLine("----------------------------------------");
//     for (int j = 1; j <= 10; j++)
//         Console.WriteLine($"{a[i]}x{j}= {a[i] * j}");
// }
// Console.WriteLine("----------------------------------------");


// 8)
// Console.Write("The first number is: ");
// int a = int.Parse(Console.ReadLine());
// Console.Write("The operation is: ");
// string op = Console.ReadLine();
// Console.Write("The first number is: ");
// int b = int.Parse(Console.ReadLine());

// if (op == "+") Console.WriteLine($"{a} + {b} = {Sum(a, b)}");
// else if (op == "-")
// {
//     Console.WriteLine($"{a} - {b} = {Subtract(a, b)}");
// }
// else if (op == "*")
// {
//     Console.WriteLine($"{a} * {b} = {Multiplication(a, b)}");
// }

// else if (op == "/")
// {
//     Console.WriteLine($"{a} / {b} = {Division(a, b)}");
// }

// int Sum(int x, int y)
// {
//     return x + y;
// }

// int Subtract(int x, int y)
// {
//     return x - y;
// }

// int Multiplication(int x, int y)
// {
//     return x * y;
// }

// int Division(int x, int y)
// {
//     return x / y;
// }

// 9)
// Console.Write("Input the base value : ");
// int a = int.Parse(Console.ReadLine());
// Console.Write("Input the exponent : ");
// int b = int.Parse(Console.ReadLine());

// Console.WriteLine($"The value of {a} to the power of {b} is : {Power(a, b)}");

// int Power(int x, int y)
// {
//     if (y == 0)
//     {
//         return 1;
//     }
//     return x * Power(x, y - 1);
// }


// 10)
// Console.Write("Input number of terms for the Fibonacci series : ");
// int n = int.Parse(Console.ReadLine());

// Console.Write($"The Fibonacci series of {n} terms is : ");
// for (int i = 0; i < n; i++)
// {
//     Console.Write(Fib(i) + " ");
// }

// int Fib(int k)
// {
//     if (k == 0)
//     {
//         return 0;
//     }
//     if (k == 1)
//     {
//         return 1;
//     }
//     return Fib(k - 1) + Fib(k - 2);
// }
