using System; // Temel giriş/çıkış (Console) işlemlerini kullanabilmek için gerekli kütüphane

class Program
{
    static string[] adlar = new string[100];      // Öğrenci ad ve soyadlarını tutan metin dizisi
    static int[] vizeler = new int[100];          // Öğrencilerin vize notlarını tutan tam sayı dizisi
    static int[] finaller = new int[100];         // Öğrencilerin final notlarını tutan tam sayı dizisi
    static int ogrenciSayisi = 0;                 // Sisteme o ana kadar eklenen toplam öğrenci sayacı
    

    static void Main(string[] args)
    {
        int secim = -1; // Döngünün ilk etapta çalışabilmesi için 0'dan farklı bir başlangıç değeri atanır

        // Kullanıcı '0' (Çıkış) seçeneğini girene kadar program çalışmaya devam eder
        while (secim != 0)
        {
            MenuGoster(); // Kullanıcıya seçenekleri ekranda gösterir
            secim = Convert.ToInt32(Console.ReadLine()); // Kullanıcının girdiği değeri tam sayıya çevirir

            // Kullanıcının seçimine göre ilgili işlev metodunu çağırır
            if (secim == 1)
            {
                OgrenciEkle();
            }
            else if (secim == 2)
            {
                OgrencileriListele();
            }
            else if (secim == 3)
            {
                OgrenciAra();
            }
            else if (secim == 4)
            {
                SinifAnalizi();
            }
            else if (secim == 0)
            {
                Console.WriteLine("Programdan çıkılıyor...");
            }
            else
            {
                // 0-4 dışında bir sayı girilirse kullanıcıyı uyarır
                Console.WriteLine("Hatalı seçim!");
            }
        }
    }

    // Ekrana ana menü seçeneklerini düzenli bir şekilde yazdıran metot
    static void MenuGoster()
    {
        Console.WriteLine();
        Console.WriteLine("=== ÖĞRENCİ NOT VE BAŞARI ANALİZ SİSTEMİ ===");
        Console.WriteLine("1 - Öğrenci Ekle");
        Console.WriteLine("2 - Öğrencileri Listele");
        Console.WriteLine("3 - Öğrenci Ara");
        Console.WriteLine("4 - Sınıf Analizi");
        Console.WriteLine("0 - Çıkış");
        Console.Write("Seçiminiz: ");
    }
