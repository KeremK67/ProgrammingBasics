// WriteLine ekrana yazdırdıktan sonra alt satıra geçer.
Console.WriteLine("Merhaba!");
Console.WriteLine("");

Console.Write("Adınızı girin : ");
// string değişken ataması, burda alınacak veriyi kullanıcıdan alıyoruz.
string name = Console.ReadLine();
Console.Write("Soyadınızı girin : ");
string surname = Console.ReadLine();

// Ekrana yazdırma işlemi yaparken (+) işareti ile string değişkenleri birleştiriyoruz.
Console.WriteLine("");
Console.WriteLine("İyi günler! " + name + " " + surname);