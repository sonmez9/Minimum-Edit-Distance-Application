using System;
using System.Collections.Generic;

namespace NLP_Assignment_2 // Proje ismin farklıysa burayı düzelt!
{
    public class MedLogic
    {
        // Sonuçları döndürecek paket yapısı
        public struct MedResult
        {
            public int Cost;                // Toplam MED skoru
            public int[,] Matrix;           // Ekrana çizilecek matris
            public List<string> Operations; // İşlem adımları (Insert, Delete vb.)
        }

        public MedResult ComputeMED(string source, string target)
        {
            // Boş gelirse hata vermemesi için önlem
            if (source == null) source = "";
            if (target == null) target = "";

            int n = source.Length;
            int m = target.Length;

            // Adım 1: Matrisi oluştur
            // Boyutlar n+1 ve m+1 (boşluk karakteri için)
            int[,] distance = new int[n + 1, m + 1];

            // Adım 2: İlk satır ve sütunu doldur (Initialization)
            // Kaynaktan boşluğa gitmek (hepsi silme maliyeti: 1)
            for (int i = 0; i <= n; i++) distance[i, 0] = i;

            // Boşluktan hedefe gitmek (hepsi ekleme maliyeti: 1)
            for (int j = 0; j <= m; j++) distance[0, j] = j;

            // Adım 3: Matrisi doldur (Dinamik Programlama)
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    // Hocanın kuralı (Slayt Sayfa 28-29): 
                    // Harfler aynıysa maliyet 0, farklıysa (Substitution) maliyet 2
                    int cost = (source[i - 1] == target[j - 1]) ? 0 : 2;

                    // Formül: Min(Silme, Ekleme, Yer Değiştirme)
                    // Delete Cost: 1, Insert Cost: 1
                    distance[i, j] = Math.Min(
                        Math.Min(distance[i - 1, j] + 1,    // Deletion
                                 distance[i, j - 1] + 1),   // Insertion
                        distance[i - 1, j - 1] + cost);     // Substitution/Match
                }
            }

            // Adım 4: Geriye dönük iz sürme (Backtrace)
            List<string> operations = GetBacktrace(distance, source, target);

            return new MedResult
            {
                Cost = distance[n, m],
                Matrix = distance,
                Operations = operations
            };
        }

        // Matrisin sağ-alt köşesinden sol-üst köşesine giderek yolu bulur
        private List<string> GetBacktrace(int[,] d, string source, string target)
        {
            List<string> ops = new List<string>();
            int i = source.Length;
            int j = target.Length;

            while (i > 0 || j > 0)
            {
                // 1. Durum: Substitution veya Match (Çaprazdan gelme)
                if (i > 0 && j > 0)
                {
                    int subCost = (source[i - 1] == target[j - 1]) ? 0 : 2;
                    // Eğer şu anki değer, çaprazdaki değer + maliyete eşitse oradan gelmişizdir.
                    if (d[i, j] == d[i - 1, j - 1] + subCost)
                    {
                        if (subCost == 0)
                            ops.Add($"Match '{source[i - 1]}'"); // Harfler aynı (Cost 0)
                        else
                            ops.Add($"Substitute '{source[i - 1]}' -> '{target[j - 1]}' (Cost 2)"); // Farklı (Cost 2)

                        i--; j--;
                        continue;
                    }
                }

                // 2. Durum: Deletion (Yukarıdan gelme) - Cost 1
                if (i > 0 && d[i, j] == d[i - 1, j] + 1)
                {
                    ops.Add($"Delete '{source[i - 1]}' (Cost 1)");
                    i--;
                    continue;
                }

                // 3. Durum: Insertion (Soldan gelme) - Cost 1
                if (j > 0 && d[i, j] == d[i, j - 1] + 1)
                {
                    ops.Add($"Insert '{target[j - 1]}' (Cost 1)");
                    j--;
                    continue;
                }
            }

            // Listeyi ters çevir (Sondan başa doğru bulmuştuk, başa dönelim)
            ops.Reverse();
            return ops;
        }
    }
}