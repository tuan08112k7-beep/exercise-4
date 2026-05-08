// See https://aka.ms/new-console-template for more information
Console.OutputEncoding = System.Text.Encoding.UTF8;
//Exercise1
{
    Console.Write("Nhập số thứ nhất: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhập phép tính (+, -, *, /): ");
        char op = Convert.ToChar(Console.ReadLine());
        Console.Write("Nhập số thứ hai: ");
        double b = Convert.ToDouble(Console.ReadLine());

        if (op == '+') Console.WriteLine($"{a} + {b} = {a + b}");
        else if (op == '-') Console.WriteLine($"{a} - {b} = {a - b}");
        else if (op == '*') Console.WriteLine($"{a} * {b} = {a * b}");
        else if (op == '/')
        {
            if (b != 0) Console.WriteLine($"{a} / {b} = {a / b}");
            else Console.WriteLine("Không thể chia cho 0!");
        }
        else Console.WriteLine("Phép tính không hợp lệ!");
    }
//Exercise2
{
    Console.WriteLine("y \t x = y^2 + 2y + 1");
    Console.WriteLine("-------------------------");
    for (int y = -5; y <= 5; y++)
    {
        int x = y * y + 2 * y + 1;
        Console.WriteLine($"{y} \t {x}");
    }
}
//Exercise3
{
    Console.Write("Nhập khoảng cách (km): ");
    float distance = Convert.ToSingle(Console.ReadLine());
    Console.Write("Nhập giờ: ");
    float hr = Convert.ToSingle(Console.ReadLine());
    Console.Write("Nhập phút: ");
    float min = Convert.ToSingle(Console.ReadLine());
    Console.Write("Nhập giây: ");
    float sec = Convert.ToSingle(Console.ReadLine());

    float timeInHours = hr + (min / 60) + (sec / 3600);

    float kph = distance / timeInHours;
    float mph = kph / 1.609f;

    Console.WriteLine($"Vận tốc (km/h): {kph}");
    Console.WriteLine($"Vận tốc (miles/h): {mph}");
}
//Exercise4
{
    Console.Write("Nhập bán kính r: ");
    double r = Convert.ToDouble(Console.ReadLine());
    double pi = Math.PI;

    double surface = 4 * pi * Math.Pow(r, 2);
    double volume = (4.0 / 3.0) * pi * Math.Pow(r, 3);

    Console.WriteLine($"Diện tích bề mặt: {surface}");
    Console.WriteLine($"Thể tích: {volume}");
}
//Exercise5
{
    Console.Write("Nhập một ký tự: ");
    char ch = Console.ReadKey().KeyChar;
    Console.WriteLine();

    if (char.IsDigit(ch))
    {
        Console.WriteLine("Đây là một chữ số.");
    }
    else if ("aeiouAEIOU".Contains(ch))
    {
        Console.WriteLine("Đây là một nguyên âm.");
    }
    else
        Console.WriteLine("Đây là một ký hiệu hoặc phụ âm.");
}
//Exercise6
{
    Console.Write("Nhập một số nguyên: ");
    int num = Convert.ToInt32(Console.ReadLine());

    if (num % 2 == 0)
        Console.WriteLine($"{num} là số chẵn.");
    else
        Console.WriteLine($"{num} là số lẻ.");
}
//Exercise7
{
    Console.Write("Nhập số thứ nhất: ");
    int n1 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Nhập số thứ hai: ");
    int n2 = Convert.ToInt32(Console.ReadLine());
    Console.Write("Nhập số thứ ba: ");
    int n3 = Convert.ToInt32(Console.ReadLine());

    if (n1 >= n2 && n1 >= n3)
        Console.WriteLine($"Số lớn nhất là: {n1}");
    else if (n2 >= n1 && n2 >= n3)
        Console.WriteLine($"Số lớn nhất là: {n2}");
    else
        Console.WriteLine($"Số lớn nhất là: {n3}");
}
//Exercise8
{
    Console.Write("Input the value for X coordinate: ");
    int x = Convert.ToInt32(Console.ReadLine());
    Console.Write("Input the value for Y coordinate: ");
    int y = Convert.ToInt32(Console.ReadLine());

    if (x > 0 && y > 0)
        Console.WriteLine($"The coordinate point ({x},{y}) lies in the First quadrant.");
    else if (x < 0 && y > 0)
        Console.WriteLine($"The coordinate point ({x},{y}) lies in the Second quadrant.");
    else if (x < 0 && y < 0)
        Console.WriteLine($"The coordinate point ({x},{y}) lies in the Third quadrant.");
    else if (x > 0 && y < 0)
        Console.WriteLine($"The coordinate point ({x},{y}) lies in the Fourth quadrant.");
    else if (x == 0 && y == 0)
        Console.WriteLine($"The coordinate point ({x},{y}) is at the Origin.");
    else
        Console.WriteLine($"The coordinate point ({x},{y}) lies on an axis.");
}
//Exercise9
{
    Console.Write("Cạnh a: "); int a = int.Parse(Console.ReadLine());
    Console.Write("Cạnh b: "); int b = int.Parse(Console.ReadLine());
    Console.Write("Cạnh c: "); int c = int.Parse(Console.ReadLine());

    if (a == b && b == c) Console.WriteLine("Tam giác Đều.");
    else if (a == b || b == c || a == c) Console.WriteLine("Tam giác Cân.");
    else Console.WriteLine("Tam giác Thường.");
}
//Exercise10
{
    int sum = 0;
    for (int i = 1; i <= 10; i++)
    {
        Console.Write($"Nhập số thứ {i}: ");
        sum += int.Parse(Console.ReadLine());
    }
    Console.WriteLine($"Tổng: {sum}, Trung bình: {sum / 10.0}");
}
//Exercise11
{
    Console.Write("Nhập n: ");
    int n = int.Parse(Console.ReadLine());
    for (int i = 1; i <= 10; i++)
        Console.WriteLine($"{n} x {i} = {n * i}");
}
//Exercise12
{
    int k = 1;
    for (int i = 1; i <= 4; i++)
    {
        for (int j = 1; j <= i; j++)
            Console.Write($"{k++} ");
        Console.WriteLine();
    }
}
//Exercise13
{
    Console.Write("Nhập n terms: ");
    int n = int.Parse(Console.ReadLine());
    double s = 0;
    for (int i = 1; i <= n; i++)
    {
        s += 1.0 / i;
        Console.Write($"1/{i} " + (i < n ? "+ " : ""));
    }
    Console.WriteLine($"\nTổng là: {s}");
}
//Exercise14
{
    Console.Write("Nhập khoảng từ 1 đến: ");
    int max = int.Parse(Console.ReadLine());
    for (int num = 1; num <= max; num++)
    {
        int tempSum = 0;
        for (int i = 1; i < num; i++)
            if (num % i == 0) tempSum += i;
        if (tempSum == num) Console.Write($"{num} ");
    }
}
//Exercise15
{
    Console.Write("Nhập số: ");
    int p = int.Parse(Console.ReadLine());
    int count = 0;
    for (int i = 1; i <= p; i++)
        if (p % i == 0) count++;

    if (count == 2) Console.WriteLine("Là số nguyên tố.");
    else Console.WriteLine("Không phải số nguyên tố.");
}