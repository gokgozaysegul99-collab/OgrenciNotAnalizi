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

    // Kullanıcıdan 0 ile 100 arasında geçerli bir not alınana kadar tekrar soran yardımcı metot
    static int NotAl(string mesaj)
    {
        Console.Write(mesaj); // Hangi notun istendiğini (Vize/Final) ekrana yazar
        int not = Convert.ToInt32(Console.ReadLine());

        // Girilen not 0'dan küçük veya 100'den büyük olduğu sürece döngü devam eder
        while (not < 0 || not > 100)
        {
            Console.Write("Not 0-100 arasında olmalı: ");
            not = Convert.ToInt32(Console.ReadLine());
        }

        return not; // Geçerli notu çağrıldığı yere geri döndürür
    }

    // Dizilere yeni bir öğrenci kaydı ekleyen metot
    static void OgrenciEkle()
    {
        // Dizi kapasitesinin (100) dolup dolmadığını kontrol eder
        if (ogrenciSayisi == 100)
        {
            Console.WriteLine("Liste dolu!");
        }
        else
        {
            Console.Write("Ad Soyad: ");
            adlar[ogrenciSayisi] = Console.ReadLine(); // Öğrenci adını mevcut boş indekse kaydeder
            vizeler[ogrenciSayisi] = NotAl("Vize notu: "); // Doğrulamadan geçen vize notunu kaydeder
            finaller[ogrenciSayisi] = NotAl("Final notu: "); // Doğrulamadan geçen final notunu kaydeder
            
            ogrenciSayisi++; // Bir sonraki öğrenci kaydı için sayacı 1 artırır
            Console.WriteLine("Öğrenci eklendi.");
        }
    }

    // Vizenin %40'ı ile finalin %60'ını toplayarak dönem sonu ortalamasını bulan metot
    static int OrtalamaHesapla(int vize, int final)
    {
        return (vize * 40 + final * 60) / 100; // Tam sayı bölmesi olduğu için küsurat atılır
    }

    // Hesaplanan ortalamaya ve final baraj notuna göre harf karşılığını döndüren metot
    static string HarfNotuBul(int ortalama, int final)
    {
        // Ortalama 50'nin altındaysa VEYA final notu 50 barajının altındaysa öğrenci doğrudan kalır (FF)
        if (ortalama < 50 || final < 50)
        {
            return "FF";
        }
        else if (ortalama >= 90)
        {
            return "AA";
        }
        else if (ortalama >= 80)
        {
            return "BA";
        }
        else if (ortalama >= 70)
        {
            return "BB";
        }
        else if (ortalama >= 65)
        {
            return "CB";
        }
        else if (ortalama >= 60)
        {
            return "CC";
        }
        else if (ortalama >= 55)
        {
            return "DC";
        }
        else
        {
            return "DD";
        }
    }

    // Parametre olarak aldığı indeksteki (i) tek bir öğrencinin tüm bilgilerini ekrana yazdırır
    static void OgrenciYazdir(int i)
    {
        int ortalama = OrtalamaHesapla(vizeler[i], finaller[i]);
        string harf = HarfNotuBul(ortalama, finaller[i]);
        string durum = "Geçti"; // Varsayılan durum "Geçti" olarak kabul edilir

        // Eğer harf notu FF ise öğrencinin durumu "Kaldı" olarak güncellenir
        if (harf == "FF")
        {
            durum = "Kaldı";
        }

        // Öğrencinin tüm bilgilerini tek satırda birleştirerek konsola yazar
        Console.WriteLine(adlar[i] + " | Vize: " + vizeler[i] + " | Final: " + finaller[i] +
                          " | Ortalama: " + ortalama + " | Harf: " + harf + " | " + durum);
    }

    // Sisteme kayıtlı olan tüm öğrencileri baştan sona listeleyen metot
    static void OgrencileriListele()
    {
        if (ogrenciSayisi == 0)
        {
            Console.WriteLine("Henüz öğrenci eklenmedi.");
        }

        // 0'dan başlayarak kayıtlı öğrenci sayısına kadar tüm kayıtları tek tek yazdırır
        for (int i = 0; i < ogrenciSayisi; i++)
        {
            OgrenciYazdir(i);
        }
    }

    // Kullanıcının girdiği tam ad ve soyada göre dizide arama yapan metot
    static void OgrenciAra()
    {
        Console.Write("Aranacak ad soyad: ");
        string aranan = Console.ReadLine();
        int bulunan = 0; // Eşleşen kayıt sayısını tutan sayaç

        for (int i = 0; i < ogrenciSayisi; i++)
        {
            // Dizideki isim ile aranan isim birebir eşleşirse öğrenci bilgilerini yazdırır
            if (adlar[i] == aranan)
            {
                OgrenciYazdir(i);
                bulunan++;
            }
        }

        // Döngü bittiğinde hiç eşleşme bulunamadıysa uyarı mesajı verir
        if (bulunan == 0)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
        }
    }

    // Tüm sınıfın not ortalamasını, geçen/kalan sayısını ve başarı yüzdesini hesaplayan metot
    static void SinifAnalizi()
    {
        // Kayıtlı öğrenci yoksa sıfıra bölme hatasını önlemek için metottan erken çıkılır
        if (ogrenciSayisi == 0)
        {
            Console.WriteLine("Henüz öğrenci eklenmedi.");
            return;
        }

        int toplam = 0;      // Sınıf ortalamasını bulmak için tüm ortalamaların toplamını tutar
        int gecen = 0;       // Dersten geçen öğrenci sayısını tutar
        int enYuksek = 0;    // En yüksek ortalamayı bulmak için başlangıç değeri (en düşük not 0)
        int enDusuk = 100;   // En düşük ortalamayı bulmak için başlangıç değeri (en yüksek not 100)

        // Tüm öğrencilerin notlarını tek tek tarayarak istatistikleri günceller
        for (int i = 0; i < ogrenciSayisi; i++)
        {
            int ortalama = OrtalamaHesapla(vizeler[i], finaller[i]);
            toplam = toplam + ortalama;

            // Harf notu FF değilse geçen öğrenci sayacını 1 artırır
            if (HarfNotuBul(ortalama, finaller[i]) != "FF")
            {
                gecen++;
            }

            // Mevcut öğrencinin ortalaması en yüksek değerden büyükse günceller
            if (ortalama > enYuksek)
            {
                enYuksek = ortalama;
            }

            // Mevcut öğrencinin ortalaması en düşük değerden küçükse günceller
            if (ortalama < enDusuk)
            {
                enDusuk = ortalama;
            }
        }

        // Hesaplanan tüm sınıf istatistiklerini ekrana raporlar
        Console.WriteLine("Öğrenci sayısı: " + ogrenciSayisi);
        Console.WriteLine("Sınıf ortalaması: " + toplam / ogrenciSayisi);
        Console.WriteLine("En yüksek ortalama: " + enYuksek);
        Console.WriteLine("En düşük ortalama: " + enDusuk);
        Console.WriteLine("Geçen sayısı: " + gecen);
        Console.WriteLine("Kalan sayısı: " + (ogrenciSayisi - gecen));
        Console.WriteLine("Başarı yüzdesi: %" + gecen * 100 / ogrenciSayisi);
    }
} // Program sınıfının sonu
