namespace Zajednicki
{
    public enum Operacija
    {
        Login,
        ValidirajCifre
    }
    public class Poruka
    {
        public string Email { get; set; }
        public string Sifra { get; set; }
        public string Ime {  get; set; }
        public string Prezime {  get; set; }

        public int[] Pokusaj { get; set; }
        public int[] NaMestuVanMesta { get; set; }

        
        public Operacija Operacija { get; set; }
        public bool Uspesno {  get; set; }


    }
}
