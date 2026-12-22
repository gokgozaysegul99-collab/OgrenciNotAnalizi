using System;

namespace OgrenciNotAnalizi
{
    struct Ogrenci
    {
        public string AdSoyad;
        public double Vize;
        public double Final;
        public double Ortalama;
        public string HarfNotu;
        public bool GectiMi;
    }

    internal class Program
    {
        const int MaxOgrenci = 50;

        static void Main()
        {
            Ogrenci[] ogrenciler = new Ogrenci[MaxOgrenci];
            int adet = 0;

            while (true)
            {
                Console.WriteLine("\n=== OGRENCI NOT VE BASARI ANALIZI ===");
                Console.WriteLine("1 - Ogrenci Ekle");
                Console.WriteLine("2 - Ogrencileri Listele");
                Console.WriteLine("3 - Isme Gore Ara");
                Console.WriteLine("4 - Ortalamaya Gore Sirala");
                Console.WriteLine("5 - Sinif Ozeti (Ozyinelemeli Toplam)");
                Console.WriteLine("0 - Cikis");
                Console.Write("Seciminiz: ");

                string secim = Console.ReadLine()?.Trim() ?? "";

                if (secim == "0")
                    break;

                switch (secim)
                {
                    case "1":
                        if (adet >= MaxOgrenci)
                        {
                            Console.WriteLine("Kapasite dolu.");
                            break;
                        }
                        ogrenciler[adet] = OgrenciOlustur();
                        adet++;
                        Console.WriteLine("Ogrenci kaydedildi.");
                        break;

                    case "2":
                        Listele(ogrenciler, adet);
                        break;

                    case "3":
                        Ara(ogrenciler, adet);
                        break;

                    case "4":
                        Sirala(ogrenciler, adet);
                        Listele(ogrenciler, adet);
                        break;

                    case "5":
                        SinifOzeti(ogrenciler, adet);
                        break;

                    default:
                        Console.WriteLine("Gecersiz secim.");
                        break;
                }
            }
        }

        static Ogrenci OgrenciOlustur()
        {
            Ogrenci o = new Ogrenci();
            Console.Write("Ad Soyad: ");
            o.AdSoyad = Console.ReadLine()?.Trim() ?? "Isimsiz";

            o.Vize = NotOku("Vize notu (0-100): ");
            o.Final = NotOku("Final notu (0-100): ");

            o.Ortalama = Math.Round(o.Vize * 0.4 + o.Final * 0.6, 2);
            o.HarfNotu = HarfNotuHesapla(o.Ortalama, out bool gecti);
            o.GectiMi = gecti;
            return o;
        }

        static double NotOku(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string girdi = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(girdi, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double not)
                    && not >= 0 && not <= 100)
                {
                    return not;
                }
                Console.WriteLine("0 ile 100 arasinda gecerli bir sayi girin.");
            }
        }

        static string HarfNotuHesapla(double ortalama, out bool gecti)
        {
            gecti = ortalama >= 50;
            if (ortalama >= 90) return "AA";
            if (ortalama >= 85) return "BA";
            if (ortalama >= 80) return "BB";
            if (ortalama >= 75) return "CB";
            if (ortalama >= 65) return "CC";
            if (ortalama >= 55) return "DC";
            if (ortalama >= 50) return "DD";
            return "FF";
        }

        static void Listele(Ogrenci[] liste, int adet)
        {
            if (adet == 0)
            {
                Console.WriteLine("Kayitli ogrenci yok.");
                return;
            }

            Console.WriteLine("\nAd Soyad | Vize | Final | Ort | Harf | Durum");
            for (int i = 0; i < adet; i++)
            {
                var o = liste[i];
                string durum = o.GectiMi ? "Gecti" : "Kaldi";
                Console.WriteLine($"{o.AdSoyad} | {o.Vize} | {o.Final} | {o.Ortalama} | {o.HarfNotu} | {durum}");
            }
        }

        static void Ara(Ogrenci[] liste, int adet)
        {
            Console.Write("Aranacak isim: ");
            string aranan = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            bool bulundu = false;

            for (int i = 0; i < adet; i++)
            {
                if (liste[i].AdSoyad.ToLowerInvariant().Contains(aranan))
                {
                    var o = liste[i];
                    Console.WriteLine($"{o.AdSoyad} - Ort: {o.Ortalama} ({o.HarfNotu})");
                    bulundu = true;
                }
            }

            if (!bulundu)
                Console.WriteLine("Eslesen ogrenci bulunamadi.");
        }

        static void Sirala(Ogrenci[] liste, int adet)
        {
            for (int i = 0; i < adet - 1; i++)
            {
                for (int j = 0; j < adet - i - 1; j++)
                {
                    if (liste[j].Ortalama < liste[j + 1].Ortalama)
                    {
                        Ogrenci gecici = liste[j];
                        liste[j] = liste[j + 1];
                        liste[j + 1] = gecici;
                    }
                }
            }
        }

        static double ToplamOrtalama(Ogrenci[] liste, int index)
        {
            if (index <= 0)
                return 0;
            return liste[index - 1].Ortalama + ToplamOrtalama(liste, index - 1);
        }

        static void SinifOzeti(Ogrenci[] liste, int adet)
        {
            if (adet == 0)
            {
                Console.WriteLine("Ozet icin kayit yok.");
                return;
            }

            int gecen = 0;
            for (int i = 0; i < adet; i++)
            {
                if (liste[i].GectiMi) gecen++;
            }

            double toplam = ToplamOrtalama(liste, adet);
            double genelOrt = Math.Round(toplam / adet, 2);

            Console.WriteLine($"Toplam Ogrenci: {adet}");
            Console.WriteLine($"Gecen: {gecen} | Kalan: {adet - gecen}");
            Console.WriteLine($"Genel Ortalama: {genelOrt}");
        }
    }
}
