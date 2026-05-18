namespace ArabaOtomasyonu.Models
{
    public class Arac
    {
        public int Id { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Fiyat { get; set; }
        public bool KiralandiMi { get; set; }

        public int GunSayisi { get; set; }
    }
}