Console.WriteLine("Alan ve çevre hesaplama programını açtınız.");
Console.WriteLine("");

Console.Write("Birinci kenarı girin : ");
int edge1 = Convert.ToInt32(Console.ReadLine());
Console.Write("İkinci kenarı girin : ");
int edge2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("");
Console.WriteLine("İlgili şeklin alanı : " + (edge1*edge2));
Console.WriteLine("İlgili şeklin çevresi : " + (2*(edge1+edge2)));
