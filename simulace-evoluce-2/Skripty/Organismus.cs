using Godot;
using System;
using System.Collections.Generic;

public partial class Organismus : GodotObject
{
	// --- Pozice na mřížce ---
	public int X { get; set; }
	public int Y { get; set; }
	private static Random rng = new Random();
	
	private double _energie;
	// --- Aktuální stav (mění se každé kolo) ---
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
	public double Hmotnost { get; set; } // Velikost těla. Když dosáhne limitu, organismus se rozdělí.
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
	public double GenMiraFotosyntezy { get; set; } = 1;      // Jak moc efektivně mění světlo na hmotu/energii
	public double GenMiraAbsorbce { get; set; } = 0;            // Jak efektivně tráví ostatní políčka (dravost)
	private double _genRychlostPohybu = 0.0;
	public double GenRychlostPohybu // Šance/frekvence pohybu na sousední políčko (0.0 až 1.0)
	{
		get 
		{ 
			return _genRychlostPohybu; 
		}
		set
		{
			if (value < 0.0)
			{
				_genRychlostPohybu = 0.0;
			}
			else if (value > 1.0)
			{
				_genRychlostPohybu = 1.0;
			}
			else
			{
				_genRychlostPohybu = value;
			}
		}
	}        
	public int GenMaxVek { get; set; } = 100;       // Přirozená délka života
	
	public double MiraMetabolismu // Fixní cena za existenci (bazální metabolismus)
	{ 
		get 
		{
			// 1. Fixní základní cena za to, že buňka vůbec žije
			double zaklad = 0.05; 
			// 2. Daň za fotosyntézu (čím výkonnější chloroplasty, tím dražší údržba)
			double danZaFotosyntezu = GenMiraFotosyntezy * 0.2; 
			// 3. Daň za dravost (udržování receptorů, enzymů, zbraní)
			double danZaAbsorbci = GenMiraAbsorbce * 0.5; // Lov je drahý, proto vyšší násobitel
			// 4. Daň za POHYBOVÝ APARÁT
			double danZaPohybovyAparat = GenRychlostPohybu * 0.6; // Vysoký násobitel, rychlý motor je drahý   // I když organismus zrovna stojí, udržovat bičíky a rychlé buněčné dýchání stojí energii.
			// 5. Daň za velikost (větší tělo spotřebuje víc energie na údržbu)
			double danZaHmotnost = Hmotnost * 0.01; 

			return zaklad + danZaFotosyntezu + danZaAbsorbci + danZaPohybovyAparat + danZaHmotnost;
		}
		
		set {}
	} 

}

public partial class Organismus : GodotObject 
{
	// --- METODY PRO SIMULACI ---
	/// <summary>
	/// Řasa nasává světlo z okolí a dělá z něj novou energii.
	/// </summary>
	
	public void ZijJednoKolo(SimulationWorld world) // poznámka bacha na pojmenování inntenzita světla pro přehlednost (je to na víc místech jako vnitřní parametr funkce).
	{
		Vek++;
		// Organismus sám ví, kde stojí, a zeptá se světa na světlo na této pozici
		double intenzitaSvetlaLokal = world.GetLightIntensity(this.X, this.Y);
		Fotosyntetizuj(intenzitaSvetlaLokal);
		
		ZkusSePohnout(world);
		
		Energie -= MiraMetabolismu;
		
	}
	 
	
	/// <summary>
	/// Volá se každé herní kolo (tick). Organismus zaplatí daň za život a zestárne.
	/// </summary>
	public void Fotosyntetizuj(double intenzitaSvetla)
	{
		
		double ziskanaEnergie = intenzitaSvetla * GenMiraFotosyntezy;
		Energie += ziskanaEnergie;
		GD.Print($"Zisk fotosyntezy: {ziskanaEnergie}");
	}


	/// <summary>
	/// Pokud se organismus v tomto kole rozhodne pohnout, zavolá se tato metoda.
	/// </summary>
	public void PohniSe(int noveX, int noveY, SimulationWorld world)
	{
		// Pokusíme se přesunout ve světě. Pokud je políčko obsazené nebo mimo mapu, nic se nestane.
		if (world.PresunOrganismus(this, noveX, noveY))
		{
			// AKTIVNÍ VÝDAJ se odečte jen tehdy, pokud se pohyb skutečně povedl
			double cenaZaPohyb = 0.3 + (Hmotnost * 0.05);
			Energie -= cenaZaPohyb;
		}
	}
	
	public void ZkusSePohnout(SimulationWorld world)
	{
		// Pokud se organismus vůbec nehýbe, nemá smysl hledat políčka (šetříme výkon)
		if (GenRychlostPohybu <= 0) return;

		// GenRychlostPohybu funguje jako pravděpodobnost (např. 0.5 = 50% šance na krok v tomto kole)
		if (rng.NextDouble() < GenRychlostPohybu) // NextDouble je metoda třídy Random, která vybírá čísla v rozmezí od 0 do 1
		{
			// 1. Zjistíme, kam vůbec můžeme šlápnout
			List<Vector2I> volnaMista = world.GetVolnaSousedniPolicka(this.X, this.Y);

			// 2. Pokud je kolem alespoň jedno volné políčko, jedno náhodně vybereme
			if (volnaMista.Count > 0)
			{
				int nahodnyIndex = rng.Next(volnaMista.Count);
				Vector2I cil = volnaMista[nahodnyIndex];

				// 3. Provedeme pohyb
				PohniSe(cil.X, cil.Y, world);
			}
		}
	}

}
