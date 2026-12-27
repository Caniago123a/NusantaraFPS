using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NusantaraMapCatalog", menuName = "NusantaraFPS/Map Catalog")]
public class MapCatalog : ScriptableObject
{
    public MapEntry[] maps = new MapEntry[]
    {
        new MapEntry("aceh-kota-bersejarah", "Kota Bersejarah Banda Aceh", "Utama", "Aceh", "Distrik kota lama fiktif, rumah tradisional, kanal dan jalan perdagangan; masjid dan tempat ibadah tidak menjadi arena atau sasaran."),
        new MapEntry("medan-kota-lama", "Kota Lama Medan", "Utama", "Sumatera Utara", "Bangunan kota lama, pasar dan gang."),
        new MapEntry("bukittinggi", "Benteng Bukittinggi", "Utama", "Sumatera Barat", "Perbukitan, taman dan jalur bertingkat."),
        new MapEntry("kuto-besak", "Benteng Kuto Besak", "Utama", "Sumatera Selatan", "Tepi sungai, dermaga fiksi dan gudang."),
        new MapEntry("kota-tua-jakarta", "Kota Tua Jakarta", "Utama", "DKI Jakarta", "Alun-alun dan gang kota fiktif yang terinspirasi kawasan bersejarah Jakarta."),
        new MapEntry("bandung-bersejarah", "Bandung Bersejarah", "Utama", "Jawa Barat", "Jalan kota, taman dan bangunan klasik."),
        new MapEntry("kota-keraton", "Kota Keraton Yogyakarta", "Utama", "DI Yogyakarta", "Permukiman tradisional dan pasar fiktif; keraton dan area sakral berada di luar arena."),
        new MapEntry("kota-lama-semarang", "Kota Lama Semarang", "Utama", "Jawa Tengah", "Bangunan tua, kanal dan gudang."),
        new MapEntry("jembatan-merah", "Jembatan Merah", "Utama", "Jawa Timur", "Kawasan perdagangan kota lama dan jembatan."),
        new MapEntry("desa-tradisional-bali", "Desa Tradisional Bali", "Utama", "Bali", "Desa tropis fiktif, persawahan dan kebun; pura dan area sakral berada di luar arena."),
        new MapEntry("fort-rotterdam", "Fort Rotterdam", "Utama", "Sulawesi Selatan", "Inspirasi arsitektur benteng dan plaza pesisir fiksi."),
        new MapEntry("kesultanan-ternate", "Kesultanan Ternate", "Utama", "Maluku Utara", "Benteng, kebun rempah, lereng dan pesisir."),
        new MapEntry("pesisir-nusantara-timur", "Pesisir Nusantara Timur Papua", "Utama", "Papua", "Kampung pesisir fiktif, hutan tropis dan bukit; representasi tidak menggeneralisasi masyarakat Papua."),
        new MapEntry("turnamen-samudra", "Samudra", "Turnamen", "Pesisir Aceh", "Arena pesisir fiksi dengan jalur pantai dan gudang."),
        new MapEntry("turnamen-merapi", "Merapi", "Turnamen", "Dataran tinggi Yogyakarta", "Desa lereng gunung fiksi dan kebun."),
        new MapEntry("turnamen-teluk", "Teluk", "Turnamen", "Sulawesi Tengah", "Distrik pesisir fiksi dan jalur tepi air."),
        new MapEntry("turnamen-pesisir-selatan", "Pesisir Selatan", "Turnamen", "Jawa Barat", "Kampung pesisir fiksi, bukit dan kebun."),
        new MapEntry("turnamen-lereng-semeru", "Lereng Semeru", "Turnamen", "Jawa Timur", "Lanskap pegunungan fiksi, hutan dan jalur tanah.")
    };

    public MapEntry FindById(string id)
    {
        if (maps == null) return null;
        foreach (MapEntry map in maps)
            if (map != null && map.id == id) return map;
        return null;
    }
}

[Serializable]
public class MapEntry
{
    public string id;
    public string displayName;
    public string category;
    public string region;
    [TextArea(2, 4)] public string description;

    public MapEntry(string id, string displayName, string category, string region, string description)
    {
        this.id = id;
        this.displayName = displayName;
        this.category = category;
        this.region = region;
        this.description = description;
    }
}
