using KatalogProduktow;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Katalog_produktow
{
    internal class MagazynPlikowy
    {
        /// <summary>
        /// zapis produktow json
        /// </summary>

        private static string sciezkaDoPliku =>
            Path.Combine(FileSystem.Current.AppDataDirectory, "bazaProduktow.json");


        public static async Task ZapiszAsync(List<Produkt> produkty)
        {
            string json = JsonSerializer.Serialize(produkty,


                                                        new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(sciezkaDoPliku, json);
        }

        public static async Task<List<Produkt>> WczytajAsync()
        {
            if (!File.Exists(sciezkaDoPliku))
            {
                return new List<Produkt>();
            }
            string json = await File.ReadAllTextAsync(sciezkaDoPliku);
            return JsonSerializer.Deserialize<List<Produkt>>(json) ?? new List<Produkt>();
        }

    }
}
