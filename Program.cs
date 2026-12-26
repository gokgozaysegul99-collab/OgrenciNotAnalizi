using System; // Temel giriş/çıkış (Console) işlemlerini kullanabilmek için gerekli kütüphane

class Program
{
    static string[] adlar = new string[100];      // Öğrenci ad ve soyadlarını tutan metin dizisi
    static int[] vizeler = new int[100];          // Öğrencilerin vize notlarını tutan tam sayı dizisi
    static int[] finaller = new int[100];         // Öğrencilerin final notlarını tutan tam sayı dizisi
    static int ogrenciSayisi = 0;                 // Sisteme o ana kadar eklenen toplam öğrenci sayacı
