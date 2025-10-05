// Not : cw yazıp tab tuşuna basarak Console.WriteLine() kısayolunu kullanabilirsiniz.
Console.WriteLine("İki sayıyı toplayan programı açtınız.");
Console.WriteLine("");

Console.Write("İlk sayıyı girin : ");
// Console.ReadLine() metodu string veri alır. Bunu int'e çevirmemiz gerekiyor.
// Bunu yapmak için Convert.ToInt32() metodunu kullanabiliriz.
int number1 = Convert.ToInt32(Console.ReadLine());
Console.Write("İkinci sayıyı girin : ");
int number2 = Convert.ToInt32(Console.ReadLine());

// Toplama işlemi yaparken parantez kullanmamız gerekiyor. Aksi takdirde string birleştirme işlemi yapar.
// Ayrıca kullanılan operatörü(+) değiştirerek işlemi değiştirebiliriz.
Console.WriteLine("");
Console.WriteLine("İki sayının toplamı : " + (number1+number2));
// (number1-number2) gibi.