using Godot;
using System;


// V budoucnu přidat grafické rozhraní na možnost si s tím hrát během simulace)
public static class Nastaveni
{
	// --- SVĚT A VYKRESLOVÁNÍ ---
	public static double IntervalKola { get; set; }
	public static int PocetKolNaVypsaniStavu { get; set; }
	public static int SirkaSveta { get; set; }
	public static int VyskaSveta { get; set; }
	public static int VelikostPolicka { get; set; }
	public static double GlobalniIntenzitaSvetla { get; set; }
	public static double ZakaleniVody { get; set; }
	public static double SnizeniDetrituVCase { get; set; }

	// --- METABOLISMUS ---
	public static double ZakladniMetabolismus { get; set; }
	public static double DanZaFotosyntezu { get; set; }
	public static double DanZaAbsorbci { get; set; }
	public static double DanZaPohybovyAparat { get; set; }
	public static double DanZaHmotnost { get; set; }
	public static double DanZaDlouhovekost { get; set; }

	// --- POHYB ---
	public static double ZakladniCenaPohybu { get; set; }
	public static double CenaPohybuZaHmotnost { get; set; }

	// --- ROZMNOŽOVÁNÍ A MUTACE ---
	public static double LimitHmotnostiProDeleni { get; set; }
	public static double MinimalniEnergieProDeleni { get; set; }
	public static double CenaEnergieZaDeleni { get; set; }
	public static double SilaMutace { get; set; }
	public static double PravdepodobnostMutace { get; set; }

	// --- RŮST ---
	public static double HraniceEnergieProRust { get; set; }
	public static double MaxEnergieNaRustZaKolo { get; set; }

	// --- LIMITY GENŮ (Min a Max hodnoty) ---
	public static double MinFotosynteza { get; set; }
	public static double MaxFotosynteza { get; set; }

	public static double MinAbsorbce { get; set; }
	public static double MaxAbsorbce { get; set; }

	public static double MinRychlostPohybu { get; set; }
	public static double MaxRychlostPohybu { get; set; }

	public static double MinDeliciPomer { get; set; }
	public static double MaxDeliciPomer { get; set; }

	public static int MinMaxVek { get; set; }
	public static int MaxMaxVek { get; set; }

	// --- VÝCHOZÍ HODNOTY PRO PRVNÍ ORGANISMUS ---
	public static double VychoziEnergie { get; set; }
	public static double VychoziHmotnost { get; set; }

	public static double VychoziFotosynteza { get; set; }
	public static double VychoziAbsorbce { get; set; }
	public static double VychoziRychlostPohybu { get; set; }
	public static double VychoziDeliciPomer { get; set; }
	public static int VychoziMaxVek { get; set; }

	// --- ORGANICKÁ HMOTA (DETRIT) A TOXICITA ---
	public static double HraniceToxicityDetritu { get; set; }
	public static double SilaToxicity { get; set; }
	public static double MaxKoncentraceDetritu { get; set; }	
	public static double EfektivitaAbsorbce { get; set; }
	public static double PomerPrevoduNaOrganickouHmotu { get; set; }	
	

	// --- NELINEÁRNÍ METABOLISMUS A SATURACE ---
	public static double RychlostAbsorbce { get; set; } // RychlostAbsorbceZaklad 
	public static double RychlostFotosyntezy { get; set; } //MaxZiskFotosyntezy
	public static double SaturaceFotosyntezy { get; set; }
	public static double SaturaceAbsorbce { get; set; }
	public static double SilaStineniAbsorbci { get; set; }
	public static double SilaStineniFotosyntezou { get; set; }

	// statický konstruktor (automaticky načte výchozí hodnoty při spuštění programu)
	static Nastaveni()
	{
		ResetNaVychozi();
	}

	// BACHA moc nesahat (jsou tu uložené výchozí parametry, prři nichž simulace jakž takž funguje)
	public static void ResetNaVychozi()
	{
		// SVĚT A VYKRESLOVÁNÍ
		IntervalKola = 0.01;
		PocetKolNaVypsaniStavu = 100;
		SirkaSveta = 100;
		VyskaSveta = 100;
		VelikostPolicka = 14;
		GlobalniIntenzitaSvetla = 1.3;
		ZakaleniVody = 1.0;
		SnizeniDetrituVCase = 0.001;

		// METABOLISMUS
		ZakladniMetabolismus = 0.05;
		DanZaFotosyntezu = 0.2;
		DanZaAbsorbci = 0.2;
		DanZaPohybovyAparat = 0.15;
		DanZaHmotnost = 0.01;
		DanZaDlouhovekost = 0.007;

		// POHYB
		ZakladniCenaPohybu = 0.05;
		CenaPohybuZaHmotnost = 0.04;

		// ROZMNOŽOVÁNÍ A MUTACE
		LimitHmotnostiProDeleni = 60.0;
		MinimalniEnergieProDeleni = 40.0;
		CenaEnergieZaDeleni = 10.0;
		SilaMutace = 0.15;
		PravdepodobnostMutace = 0.2;

		// RŮST
		HraniceEnergieProRust = 40.0;
		MaxEnergieNaRustZaKolo = 5.0;

		// LIMITY GENŮ
		MinFotosynteza = 0.0;
		MaxFotosynteza = 2.0;

		MinAbsorbce = 0.0;
		MaxAbsorbce = 1.0;

		MinRychlostPohybu = 0.0;
		MaxRychlostPohybu = 1.0;

		MinDeliciPomer = 0.1;
		MaxDeliciPomer = 0.5;

		MinMaxVek = 20;
		MaxMaxVek = 300;

		// VÝCHOZÍ HODNOTY PRO PRVNÍ ORGANISMUS
		VychoziEnergie = 60.0;
		VychoziHmotnost = 50.0;

		VychoziFotosynteza = 1.8;
		VychoziAbsorbce = 0.1;
		VychoziRychlostPohybu = 0.0;
		VychoziDeliciPomer = 0.3;
		VychoziMaxVek = 120;

		// ORGANICKÁ HMOTA (DETRIT) A TOXICITA
		HraniceToxicityDetritu = 80.0;
		SilaToxicity = 0.05;
		MaxKoncentraceDetritu = 300;
		// EfektivitaAbsorbce = 0.5;
		PomerPrevoduNaOrganickouHmotu = 0.5;
		
		// NELINEÁRNÍ METABOLISMUS A SATURACE
		RychlostAbsorbce = 4.0;
		RychlostFotosyntezy = 3.5; //MaxZiskFotosyntezy
		SaturaceFotosyntezy = 1.0;
		SaturaceAbsorbce = 1.0;
		SilaStineniAbsorbci = 1;
		SilaStineniFotosyntezou = 1;
	}
}
