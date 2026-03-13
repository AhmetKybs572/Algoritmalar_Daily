
/* START
    Kullanıcıdan iki kelime al
    Kelimelerin ikisinide küçük harflere çevir
    Her iki kelimenin uzunluklarını kontrol et eşit değilse "Anagram değildir" yazdır BİTİR
    Birinci kelimeyi sırala
    İkinci kelimeyi sırala 
    Eğer iki kelimenin sıralı halleri eşitse "Anagramdır" yazdır eğer eşit değilse "Anagram değildir" yazdır
*/ 
Console.WriteLine ("Birinci kelimeyi giriniz.");
string birinciKelime=Console.ReadLine().ToLower();
Console.WriteLine ("İkinci kelimeyi giriniz.");
string ikinciKelime=Console.ReadLine().ToLower();
if (birinciKelime.Length != ikinciKelime.Length)
{ 
  Console.WriteLine("Anagram değildir");  
    return;
}
char[] dizi1 = birinciKelime.ToCharArray();
char[] dizi2 = ikinciKelime.ToCharArray();
Array.Sort(dizi1);
Array.Sort(dizi2);
string sirala1 = new string(dizi1);
string sirala2 = new string(dizi2);
if (sirala1 ==sirala2)
{
    Console.WriteLine("Anagramdır.");

}
else
{
  Console.WriteLine("Anagram değildir.");  

}
