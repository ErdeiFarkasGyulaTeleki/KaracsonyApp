namespace KaracsonyApp
{
    public class Ajandek
    {
        public string Kod { get; set; }
        public string AjandekNev { get; set; }
        public string Kategoria { get; set; }
        public string Muhely { get; set; }

        public int SulyGramm { get; set; }
        public int GyartasiKoltsegEur { get; set; }

        public bool Becsomagolva { get; set; }

        public Ajandek(string _kod, string _ajandekNev, string _kategoria, string _muhely, int _sulyGramm, int _gyartasiKoltsegEur, bool _becsomagolva)
        {
            Kod = _kod;
            AjandekNev = _ajandekNev;
            Kategoria = _kategoria;
            Muhely = _muhely;
            SulyGramm = _sulyGramm;
            GyartasiKoltsegEur = _gyartasiKoltsegEur;
            Becsomagolva = _becsomagolva;
        }

        public override string ToString()
        {
            return $"[{Kod}] - {AjandekNev} ({Kategoria} | {Muhely}) - Súly: {SulyGramm} g | Költség: {GyartasiKoltsegEur} EUR";
        }
    }
}
