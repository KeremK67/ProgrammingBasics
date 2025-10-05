Console.WriteLine("Not ortalaması hesaplayan programı açtınız.");
Console.WriteLine("");

Console.Write("Birinci vize notunuzu girin : ");
double midterm1 = Convert.ToDouble(Console.ReadLine());
Console.Write("İkinci vize notunuzu girin : ");
double midterm2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Final notunuzu girin : ");
double final = Convert.ToDouble(Console.ReadLine());

double average = (midterm1 * 0.3) + (midterm2 * 0.3) + (final * 0.4);
Console.WriteLine("");

// if komutu ile not aralıklarını belirleyip harf notunu ekrana yazdırma
if (average < 55)
{
    Console.WriteLine("Harf notunuz : F");
}

// else if komutu else komutunu yazmadan önce de koşul belirtmemize olanak sağlar.
// Ancak if komutu çalışmazsa else if kontrol edilir.
else if (average < 60)
{
    Console.WriteLine("Harf notunuz : D");
}

else if (average < 65)
{
    Console.WriteLine("Harf notunuz : C3");
}

else if (average < 70)
{
    Console.WriteLine("Harf notunuz : C2");
}

else if (average < 75)
{
    Console.WriteLine("Harf notunuz : C1");
}

else if (average < 80)
{
    Console.WriteLine("Harf notunuz : B3");
}

else if (average < 83)
{
    Console.WriteLine("Harf notunuz : B2");
}

else if (average < 85)
{
    Console.WriteLine("Harf notunuz : B1");
}

else if (average < 90)
{
    Console.WriteLine("Harf notunuz : A3");
}

else if (average < 95)
{
    Console.WriteLine("Harf notunuz : A2");
}

else if (average < 101)
{
    Console.WriteLine("Harf notunuz : A1");
}

else
{
    Console.WriteLine("Hatalı değer girdiniz!");
}