using System;

public class Smiley
{
    private double radiusR;
    private double radiusr;

    public Smiley()
    {
        radiusR = 0;
        radiusr = 0;
    }

    public Smiley(double R, double r)
    {
        radiusR = R;
        radiusr = r;
    }

    public double R
    {
        get { return radiusR; }
        set { radiusR = value; }
    }

    public double r
    {
        get { return radiusr; }
        set { radiusr = value; }
    }

    public double Area
    {
        get
        {
            return Math.PI * radiusR * radiusR;
        }
    }

    public override string ToString()
    {
        return $"Смайлик: R = {radiusR:F2}, r = {radiusr:F2}, Площа обличчя = {Area:F2}";
    }

    public static bool operator ==(Smiley s1, Smiley s2)
    {
        if (ReferenceEquals(s1, s2)) return true;
        if (ReferenceEquals(s1, null) || ReferenceEquals(s2, null)) return false;
        
        return s1.radiusR == s2.radiusR && s1.radiusr == s2.radiusr;
    }

    public static bool operator !=(Smiley s1, Smiley s2)
    {
        return !(s1 == s2);
    }

    public override bool Equals(object? obj)
    {
        if (obj is Smiley smiley)
        {
            return this == smiley;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(radiusR, radiusr);
    }
}

public class Task2
{
    public static void Run()
    {
        Console.WriteLine("=== Варіант 13: Клас Смайлик ===\n");

        Console.WriteLine("Перевірка a) екземпляр містить розмір радіусу особи R і радіуса r очей");
        Smiley smiley = new Smiley(10.0, 2.0);
        Console.WriteLine($"Створено смайлик з R = {smiley.R}, r = {smiley.r}");
        Console.WriteLine();

        Console.WriteLine("Перевірка b) конструктор без параметра й з параметрами");
        Smiley smiley1 = new Smiley();
        Console.WriteLine($"Конструктор без параметрів: R = {smiley1.R}, r = {smiley1.r}");
        Smiley smiley2 = new Smiley(15.0, 3.0);
        Console.WriteLine($"Конструктор з параметрами: R = {smiley2.R}, r = {smiley2.r}");
        Console.WriteLine();

        Console.WriteLine("Перевірка c) властивості дозволяють отримувати і привласнювати R, r і площу");
        smiley1.R = 8.0;
        smiley1.r = 1.5;
        Console.WriteLine($"Після встановлення: R = {smiley1.R}, r = {smiley1.r}");
        Console.WriteLine($"Площа обличчя: {smiley1.Area:F4}");
        Console.WriteLine();

        Console.WriteLine("Перевірка d) метод ToString() повертає рядок про R, r й площу");
        Console.WriteLine(smiley2.ToString());
        Console.WriteLine();

        Console.WriteLine("Перевірка e) оператор == повертає true, якщо R та r однакові");
        Smiley smiley3 = new Smiley(10.0, 2.0);
        Smiley smiley4 = new Smiley(10.0, 2.0);
        Smiley smiley5 = new Smiley(10.0, 3.0);
        Console.WriteLine($"smiley3 (R=10, r=2) == smiley4 (R=10, r=2): {smiley3 == smiley4}");
        Console.WriteLine($"smiley3 (R=10, r=2) == smiley5 (R=10, r=3): {smiley3 == smiley5}");
        Console.WriteLine();

        Console.WriteLine("=== Всі перевірки завершені ===\n");
    }
}
