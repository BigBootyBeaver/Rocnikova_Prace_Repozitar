using Godot;
using System;
using System.Collections.Generic;

public partial class Organismus : GodotObject
{
	// --- Pozice na mřížce ---
	public int X { get; set; }
	public int Y { get; set; }
	private static Random rng = new Random(); // pro pohyb a mutace
	
	
	// --- Aktuální stav (mění se každé kolo) ---
	private double _energie;
	public double Energie // Peníze v hotovosti (ATP)
	{ 
		get 
		{
			return _energie;
		}
		set 
		{
			if (value < 0.0)
			{
				_energie = 0.0;
			}
			else
			{
				_energie = value;
			}
		}
	}
	public double Hmotnost { get; set; } // Velikost těla. Když dosáhne limitu, organismus se rozdělí (teda pokud na to má také dostatek energie)
	public int Vek { get; set; } 
	public bool JeMrtvy
	{
		get
		{
			if (Energie == 0.0 || Vek >= GenMaxVek)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
	}
	
	// --- GENETICKÝ KÓD (Evoluční vlastnosti - dědí se a mutují) ---
	private double _genMiraFotosyntezy = Nastaveni.VychoziFotosynteza;
	private double _genMiraAbsorbce = Nastaveni.VychoziAbsorbce;
	private double _genRychlostPohybu = Nastaveni.VychoziRychlostPohybu;
	private double _genDeliciPomer = Nastaveni.VychoziDeliciPomer;
	private int _genMaxVek = Nastaveni.VychoziMaxVek;
	
	public double GenMiraFotosyntezy
	{
		get { return _genMiraFotosyntezy; }
		set { _genMiraFotosyntezy = Math.Clamp(value, Nastaveni.MinFotosynteza, Nastaveni.MaxFotosynteza); }
	}

	public double GenMiraAbsorbce
	{
		get { return _genMiraAbsorbce; }
		set { _genMiraAbsorbce = Math.Clamp(value, Nastaveni.MinAbsorbce, Nastaveni.MaxAbsorbce); }
	}

	public double GenRychlostPohybu
	{
		get { return _genRychlostPohybu; }
		set { _genRychlostPohybu = Math.Clamp(value, Nastaveni.MinRychlostPohybu, Nastaveni.MaxRychlostPohybu); }
	}

	public double GenDeliciPomer
	{
		get { return _genDeliciPomer; }
		set { _genDeliciPomer = Math.Clamp(value, Nastaveni.MinDeliciPomer, Nastaveni.MaxDeliciPomer); }
	}

	public int GenMaxVek
	{
		get { return _genMaxVek; }
		set { _genMaxVek = Math.Clamp(value, Nastaveni.MinMaxVek, Nastaveni.MaxMaxVek); }
	}
	
	
	// --- METABOLISMUS ---
	public double MiraMetabolismu // Fixní cena za existenci (bazální metabolismus) (PRÁVO NA ŽIVOT NENÍ ZDARMA)
	{ 
		get 
		{
			// 1. Fixní základní cena za to, že buňka vůbec žije
			double zaklad = Nastaveni.ZakladniMetabolismus; 
			
			// double danZaFotosyntezu = Math.Pow(GenMiraFotosyntezy, 2) * Nastaveni.DanZaFotosyntezu;  //Daň za fotosyntézu (čím výkonnější chloroplasty, tím dražší údržba)
			double danZaFotosyntezu = GenMiraFotosyntezy * Nastaveni.DanZaFotosyntezu;
			//
			//double danZaAbsorbci = Math.Pow(GenMiraAbsorbce, 2) * Nastaveni.DanZaAbsorbci;  // Daň za dravost (udržování receptorů, enzymů, zbraní)
			double danZaAbsorbci = GenMiraAbsorbce * Nastaveni.DanZaAbsorbci;
			//
			double danZaPohybovyAparat = GenRychlostPohybu * Nastaveni.DanZaPohybovyAparat;   //  Daň za POHYBOVÝ APARÁT
			// 
			double danZaHmotnost = Hmotnost * Nastaveni.DanZaHmotnost; // Daň za velikost (větší tělo spotřebuje víc energie na údržbu)
			// 
			double danZaDlouhovekost = GenMaxVek * Nastaveni.DanZaDlouhovekost; //  Daň za dlouhověkost (organismus musí vydávat energii ne vnitřní opravy, aby zpomalil stárnutí)

			return zaklad + danZaFotosyntezu + danZaAbsorbci + danZaPohybovyAparat + danZaHmotnost + danZaDlouhovekost;  
		}
		
		set {}
	} 

}


// --- AKCE ORGANISMU ---
public partial class Organismus : GodotObject 
{

	
	public void ZijJednoKolo(SimulationWorld world) // poznámka bacha na pojmenování inntenzita světla pro přehlednost (je to na víc místech jako vnitřní parametr funkce).
	{
		Vek++;
		// Organismus sám ví, kde stojí (protože ví, kde nestojí), a zeptá se světa na světlo na této pozici ("hello world?" - Organism)
		double intenzitaSvetlaLokal = world.GetLightIntensity(this.X, this.Y);
		Fotosyntetizuj(intenzitaSvetlaLokal);
		
		AbsorbujDetrit(world);
		
		ZkusSePohnout(world);
		
		Energie -= MiraMetabolismu;
		
		ZpracujToxicitu(world);
		
		Rost();
	}
	
	/*public void Fotosyntetizuj(double intenzitaSvetla)
	{
		
		double ziskanaEnergie = intenzitaSvetla * GenMiraFotosyntezy;
		Energie += ziskanaEnergie;
		// GD.Print($"Zisk fotosyntezy: {ziskanaEnergie}");
	}
	*/
	
	public void Fotosyntetizuj(double intenzitaSvetla)
	{
		if (GenMiraFotosyntezy <= 0.0 || intenzitaSvetla <= 0.0) return;

		// Michaelis-Mentenova saturace (klesající zisk při vysokém genu)    vzoreček: Ef = Gmax * G/(G+K)
		double efektivitaChloroplastu = GenMiraFotosyntezy / (GenMiraFotosyntezy + Nastaveni.SaturaceFotosyntezy);

		// trejd-off: silná membrána a enzymy pro absorpci stíní chloroplastům
		double propustnostMembrany = Math.Exp(-Nastaveni.SilaStineniAbsorbci * GenMiraAbsorbce);

		double ziskanaEnergie = intenzitaSvetla * Nastaveni.RychlostFotosyntezy * efektivitaChloroplastu * propustnostMembrany;
		Energie += ziskanaEnergie;
	}
	
	/*public void AbsorbujDetrit(SimulationWorld world)
	{
		if (GenMiraAbsorbce <= 0.0) return;

		double kapacitaTraveni = GenMiraAbsorbce * Nastaveni.RychlostAbsorbceZaklad;
		double snedeno = world.OdeberDetrit(this.X, this.Y, kapacitaTraveni);

		if (snedeno > 0)
		{
			Energie += snedeno * Nastaveni.EfektivitaAbsorbce;
		}
	}
	*/
	
	public void AbsorbujDetrit(SimulationWorld world)
	{
		if (GenMiraAbsorbce <= 0.0) return;

		// Saturační křivka pro rychlost vstřebávání odpadu
		double efektivitaTraveni = GenMiraAbsorbce / (GenMiraAbsorbce + Nastaveni.SaturaceAbsorbce);
		double kapacitaTraveni = Nastaveni.RychlostAbsorbce * efektivitaTraveni * Math.Exp(-Nastaveni.SilaStineniFotosyntezou * GenMiraFotosyntezy); //* 2.0;--------------------------------------------------------------------------------------------------                                                                                           

		//double snedeno = world.OdeberDetrit(this.X, this.Y, kapacitaTraveni) + world.OdeberDetrit(this.X+1, this.Y, kapacitaTraveni) + world.OdeberDetrit(this.X-1, this.Y, kapacitaTraveni) + world.OdeberDetrit(this.X, this.Y+1, kapacitaTraveni) + world.OdeberDetrit(this.X, this.Y-1, kapacitaTraveni);
		
		double snedeno = 0.0;
		for (int i = 0; i < 3; i++) 
		{
			for (int j = 0; j < 3; j++) 
			{
				snedeno += world.OdeberDetrit(this.X - 1 +j, this.Y-1 + i, kapacitaTraveni);
			}
		}
		
		if (snedeno > 0)
		{
			Energie += snedeno ; //* Nastaveni.EfektivitaAbsorbce;
		}
	}
	
	
	private void ZpracujToxicitu(SimulationWorld world)
	{
		double mnozstviDetritu = world.GetDetrit(this.X, this.Y);
		if (mnozstviDetritu > Nastaveni.HraniceToxicityDetritu)
		{
			double prebytek = mnozstviDetritu - Nastaveni.HraniceToxicityDetritu;
			double poskozeni = prebytek * Nastaveni.SilaToxicity;
			Energie -= poskozeni;
		}
	}	
	/*
	public void PohniSe(int noveX, int noveY, SimulationWorld world) // ZVÁŽIT MOŽNOST 2X RYCHLOST = 2X VĚTŠÍ ENERGETICKÝ VÝDAJ ZA STEJNOU VZDÁLENOST
	{
		// Pokusí se přesunout ve světě. Pokud je políčko obsazené, tak se nic nestane
		if (world.PresunOrganismus(this, noveX, noveY))
		{
			// výdaj za to, že se pohyb skutečně povedl) 
			double cenaZaPohyb = Nastaveni.ZakladniCenaPohybu + (Hmotnost * Nastaveni.OdporProstredi);
			Energie -= cenaZaPohyb;
		}
	}
	*/
	public void PohniSe(int noveX, int noveY, SimulationWorld world)
	{
		if (world.PresunOrganismus(this, noveX, noveY))
		{
			// Poloměr buňky: r cca m^(1/3)
			double polomer = Math.Cbrt(Hmotnost);
		
			// Po vynásobení pravděpodobností pohybu v to dá celkem v^2 (treba když je v =0.2 tak se pohne v jedné pětině případů a v této jedné pětině, kdy se pohne, se cena za pohyb vynásobí v, tedy celkem v*v = v^2)
	   	 	double odporVody = polomer * GenRychlostPohybu * Nastaveni.OdporProstredi;
	   		double cenaZaPohyb = Nastaveni.ZakladniCenaPohybu + odporVody;
		
			Energie -= cenaZaPohyb;
		}
	}
	/*
	public void PohniSe(int noveX, int noveY, SimulationWorld world)
	{
		// plati pro vetší organismy
		if (world.PresunOrganismus(this, noveX, noveY))
		{
			// Čelní průřez těla: S cca m^(2/3)
			double celniPrurez = Math.Pow(Hmotnost, 2.0 / 3);
		
		
			// Po vynásobení pravděpodobností pohybu v to dá celkem v^3
			double odporVody = celniPrurez * Math.Pow(GenRychlostPohybu, 2) * Nastaveni.OdporProstredi;
			double cenaZaPohyb = Nastaveni.ZakladniCenaPohybu + odporVody;
		
			Energie -= cenaZaPohyb;
		}
	}
	*/
	
	//PŘEDĚLAT POHYB POMOCÍ GenNahodnostPohybu (gen ještě není přidaný)
	public void ZkusSePohnout(SimulationWorld world) // Vypočítá pravděpodobnost uskutečnění pohybu v závislosti na GenRychlostPohybu a zavolá PohniSe()
	{
		// když se organismus s vůbec nehýbe, nemá smysl hledat políčka (šetří výkon)
		if (this.GenRychlostPohybu <= 0) return;

		// GenRychlostPohybu funguje jako pravděpodobnost na pohyb. třeba 0.5 = 50% šance
		if (rng.NextDouble() < this.GenRychlostPohybu) // NextDouble je metoda třídy Random, která vybírá čísla v rozmezí od 0 do 1
		{
			// 1. Zjistíme, kam vůbec může šlápnout
			List<Vector2I> volnaMista = world.GetVolnaSousedniPolicka(this.X, this.Y);

			// 2. Pokud je kolem alespoň jedno volné políčko, jedno náhodně vybereme
			if (volnaMista.Count > 0)
			{
				int nahodnyIndex = rng.Next(volnaMista.Count);
				Vector2I cil = volnaMista[nahodnyIndex];

				// 3. Provede pohyb
				PohniSe(cil.X, cil.Y, world);
			}
		}
	}
	
	
	// pŘEBYTEČNÁ energie se přemění na hmotnost
	public void Rost() // Rozkazovací způsob od slovesa "růst" je divný slovo (ROSŤ! Dělej a rosť!)
	{
		if (Energie > Nastaveni.HraniceEnergieProRust && Hmotnost < Nastaveni.LimitHmotnostiProDeleni)
		{
			double prebytekEnergie = Energie - Nastaveni.HraniceEnergieProRust;
			//organismus investuje do růstu maximálně Nastaveni.MaxEnergieNaRustZaKolo jednotky za kolo (aby to bylo plynulé)
			double prirustek = Math.Min(prebytekEnergie, Nastaveni.MaxEnergieNaRustZaKolo);
			
			Energie -= prirustek;
			Hmotnost += prirustek;
		}
	}
	
	
	// Pokud má buňka dostatečnou hmotnost, energii a volné místo vedle sebe, rozdělí se a vrátí potomka.
	public Organismus ZkusSeRozdelit(SimulationWorld world)
	{
		//  Kontrola podmínek pro dělení
		if (Hmotnost < Nastaveni.LimitHmotnostiProDeleni) return null;
		if (Energie <= Nastaveni.CenaEnergieZaDeleni + 5.0) return null; // musí zbýt aspoň trochu energie pro oba

		// hledání volnéh políčka v okolí
		List<Vector2I> volnaMista = world.GetVolnaSousedniPolicka(this.X, this.Y);
		if (volnaMista.Count == 0) return null; // Není kam odložit potomka

		// Vybere náhodné volné sousední políčko
		Vector2I pozicePotomka = volnaMista[rng.Next(volnaMista.Count)];

		// Děti nejsou zdarma (zaplatí vcenu za dělení)
		Energie -= Nastaveni.CenaEnergieZaDeleni;

		// Rozdělí hmotnost a zbývající energii podle genu GenDeliciPomer (něco zůstane rodiči a něco dostane potomek)
		double hmotnostPotomka = this.Hmotnost * this.GenDeliciPomer;
		this.Hmotnost -= hmotnostPotomka; // rodiči zůstane zbytek (50 % až 90 %). potomek může mít jen 10% až 50 %

		double energiePotomka = this.Energie * this.GenDeliciPomer;
		this.Energie -= energiePotomka;

		//  vytvoření potomka potomka 
		Organismus potomek = new Organismus();
		potomek.X = pozicePotomka.X;
		potomek.Y = pozicePotomka.Y;
		potomek.Hmotnost = hmotnostPotomka;
		potomek.Energie = energiePotomka;
		potomek.Vek = 0;

		// mutace (bere v potaz rozpětí hodnot genu, aby docházelo u všech gunů ke stejné procentuální změně)
		potomek.GenMiraFotosyntezy = MutujGen(this.GenMiraFotosyntezy, Nastaveni.MinFotosynteza, Nastaveni.MaxFotosynteza);
		potomek.GenMiraAbsorbce = MutujGen(this.GenMiraAbsorbce, Nastaveni.MinAbsorbce, Nastaveni.MaxAbsorbce);
		potomek.GenRychlostPohybu = MutujGen(this.GenRychlostPohybu, Nastaveni.MinRychlostPohybu, Nastaveni.MaxRychlostPohybu);
		potomek.GenDeliciPomer = MutujGen(this.GenDeliciPomer, Nastaveni.MinDeliciPomer, Nastaveni.MaxDeliciPomer);
		potomek.GenMaxVek = (int)Math.Round(MutujGen(this.GenMaxVek, Nastaveni.MinMaxVek, Nastaveni.MaxMaxVek));

		// POTOMEK UZŘE SVĚTLO SVĚTA!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
		world.PridejOrganismus(potomek);

		return potomek;
	}
	
	private double MutujGen(double puvodniHodnota, double min, double max)
	{
		if (rng.NextDouble() < Nastaveni.PravdepodobnostMutace)
		{
			double rozpeti = max - min;
			double maxZmena = rozpeti * Nastaveni.SilaMutace;
			
			double zmena = (rng.NextDouble() * 2.0 - 1.0) * maxZmena; // náhodné číslo od -1 do +1 vynásobené maximální změnou pro tento konkrétní gen
			
			return puvodniHodnota + zmena; // Kdyby něco: return Math.Max(0.0, puvodniHodnota + zmena); Pojistka proti záporným genům (to je ale už ošetřené ve vlastnostech get, set daných genů)
		}
		return puvodniHodnota;
	}
	
}
