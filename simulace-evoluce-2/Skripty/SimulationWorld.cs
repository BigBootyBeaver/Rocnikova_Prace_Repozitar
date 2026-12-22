using Godot;
using System;
using System.Collections.Generic; // Důležité pro List<Vector2I>

public partial class SimulationWorld : GodotObject
{
	public int Width { get; private set; }
	public int Height { get; private set; }
	public double GlobalLightIntensity { get; private set; }
	private double[,] lightGrid;
	private Organismus[,] organismGrid; // ukládá pozice organismů
	private double[,] detrit; // Množství organické hmoty na každém políčku
}

public partial class SimulationWorld
{
	
	public SimulationWorld(int width, int height, double globalLightIntensity)
	{
		Width = width;
		Height = height;
		GlobalLightIntensity = globalLightIntensity;
		lightGrid = new double[width, height];
		organismGrid = new Organismus[width, height];
		detrit = new double[width, height];
		AktualizujSvetlo();
		
		// naplní celou mřížku výchozí hodnotou světla
		/*for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				lightGrid[x, y] = globalLightIntensity;
			}
		}
		*/
		// pro klesající itenzitu světla (POZDĚJI ZVÁŽIT ÚPRAVU NA REALISTIČTĚJŠÍ EXPONENCIÁLNÍ POKLES)
		/*for (int x = 0; x < width; x++) 
		{
			for (int y = 0; y < height; y++)
			{
				// hloubka jako číslo od 0 (hladina nahoře) do 1 (dno dole)
				double hloubkaPomer = (double)y / Math.Max(1, (height - 1)); //Math.Max, aby se zamezilo případnému dělení nulou, dkyby byl svět hodně úzký
				
				// Světlo klesá se čtvercem hloubky (POZDĚJI ZVÁŽIT ÚPRAVU NA REALISTIČTĚJŠÍ EXPONENCIÁLNÍ POKLES)
				//na hladině je 100 % světla, na úplném dně zbude jen 5% 
				double faktorSvetla = Math.Max(0.05, 1.0 - Math.Pow(hloubkaPomer, 1.5));
				
				lightGrid[x, y] = globalLightIntensity * faktorSvetla;
			}
		}*/
		
		// Beer-Lambertův zákon: exponenciální pokles světla s hloubkou
		//double zakaleniVody = Nastaveni.ZakaleniVody;; 

		/*for (int x = 0; x < width; x++) 
		{
			for (int y = 0; y < height; y++)
			{
				// Hloubka jako číslo od 0.0 (hladina nahoře) do 1.0 (dno dole)
				double hloubkaPomer = (double)y / Math.Max(1, (height - 1));
				
				// Exponenciální pokles podle Beer-Lambertova zákona
				double faktorSvetla = Math.Exp(-zakaleniVody * hloubkaPomer);

				// pojistka: v hluboké zóně pod 1.5 % spadne světlo na úplnou nulu
				if (faktorSvetla < 0.015)
				{
					faktorSvetla = 0.0;
				}
				
				lightGrid[x, y] = globalLightIntensity * faktorSvetla;
			}
		}*/
	}
	
	public void AktualizujSvetlo()
	{
		this.GlobalLightIntensity = Nastaveni.GlobalniIntenzitaSvetla;
		double zakaleniVody = Nastaveni.ZakaleniVody;

		for (int x = 0; x < Width; x++) 
		{
			for (int y = 0; y < Height; y++)
			{
				double hloubkaPomer = (double)y / Math.Max(1, (Height - 1));
				double faktorSvetla = Math.Exp(-zakaleniVody * hloubkaPomer);

				if (faktorSvetla < 0.015)
				{
					faktorSvetla = 0.0;
				} 
				
				lightGrid[x, y] = GlobalLightIntensity * faktorSvetla;
			}
		}
	}
	
	public double GetLightIntensity(int x, int y)
	{
		// Pojistka: pokud by organismus vylezl z mřížky, vrátí se 0 (ale to se nestane lol)
		if (x < 0 || x >= Width || y < 0 || y >= Height)
		{
			return 0.0;
		}
		return lightGrid[x, y];
	}
	
	public bool JeUvnitrSveta(int x, int y) 
	{
		return x >= 0 && x < Width && y >= 0 && y < Height; //vrátí true, pouze pokud všechno platí (hezký způsob na zkrácení) (až na to, že jsem ho mohl použít v kodu i někde jinde, ale na to jsem zapomněl)
	}
	
	// Vrátí organismus na dané pozici, nebo null, pokud je políčko prázdné (nebo mimo mapu)
	public Organismus GetOrganismus(int x, int y)
	{
		if (!JeUvnitrSveta(x, y)) return null;
		return organismGrid[x, y];
	}

	//Zjistí, zda je políčko uvnitř světa a zároveň na něm nikdo nestojí
	public bool JePolickoVolne(int x, int y)
	{
		if (!JeUvnitrSveta(x, y)) return false;
		return organismGrid[x, y] == null;
	}

	// Umístí nový organismus do světa (vrátí false, pokud je místo obsazené)
	public bool PridejOrganismus(Organismus org)
	{
		if (!JePolickoVolne(org.X, org.Y)) return false;
		
		organismGrid[org.X, org.Y] = org;
		return true;
	}

	public void OdeberOrganismus(Organismus org)
	{
		// Pojistka: smaže ho jen když je na políčku zapsaný konrétní organismus, kdyby něco
		if (JeUvnitrSveta(org.X, org.Y) && organismGrid[org.X, org.Y] == org)
		{
			organismGrid[org.X, org.Y] = null;
		}
	}

	public bool PresunOrganismus(Organismus org, int noveX, int noveY)
	{
		if (!JePolickoVolne(noveX, noveY)) return false;

		organismGrid[org.X, org.Y] = null;
		
		organismGrid[noveX, noveY] = org;
		
		org.X = noveX;
		org.Y = noveY;

		return true;
	}
	

	// (nahoru, dolů, doleva, doprava).
	public List<Vector2I> GetVolnaSousedniPolicka(int x, int y)
	{
		List<Vector2I> volnaPolicka = new List<Vector2I>();

		// definujeme 4 základní směry (posuny o 1 políčko)
		Vector2I[] smery = new Vector2I[]
		{
			new Vector2I(0, -1), // nahoru
			new Vector2I(0, 1),  // dolů
			new Vector2I(-1, 0), // Doleva
			new Vector2I(1, 0)   // doprava
		};

		foreach (Vector2I smer in smery)
		{
			int sousedX = x + smer.X;
			int sousedY = y + smer.Y;

			// Zkontrolujeme, jestli je políčko uvnitř mapy a zároveň prázdné
			if (JePolickoVolne(sousedX, sousedY))
			{
				volnaPolicka.Add(new Vector2I(sousedX, sousedY));
			}
		}

		return volnaPolicka;
	}

}	

public partial class SimulationWorld 
{
	public double GetDetrit(int x, int y)
	{
		if (x < 0 || x >= Width || y < 0 || y >= Height) return 0.0;
		return detrit[x, y];
	}

	public void PridejDetrit(int x, int y, double mnozstvi)
	{
		if (x < 0 || x >= Width || y < 0 || y >= Height || mnozstvi <= 0) return;
		
		double novaKoncentrace = mnozstvi * Nastaveni.PomerPrevoduNaOrganickouHmotu;

		detrit[x, y] = Math.Min(Nastaveni.MaxKoncentraceDetritu, detrit[x, y] + novaKoncentrace);
		/*
		if (novaKoncentrace <= Nastaveni.MaxKoncentraceDetritu) 
		{
			detrit[x, y] += novaKoncentrace;
		}
		else 
		{
			detrit[x, y] = Nastaveni.MaxKoncentraceDetritu;
		}*/
		
	}

	
	public double OdeberDetrit(int x, int y, double pozadovaneMnozstvi)
	{
		if (x < 0 || x >= Width || y < 0 || y >= Height || pozadovaneMnozstvi <= 0) return 0.0;

		double dostupne = detrit[x, y];
		double odebrano = Math.Min(dostupne, pozadovaneMnozstvi);
		detrit[x, y] -= odebrano;
		return odebrano;
	}
	
	public void RozlozDetritVCase(double snizeniDetritu)
	{
		for (int x = 0; x < Width; x++)
		{
			for (int y = 0; y < Height; y++)
			{
				if (detrit[x, y] > 0)
				{
					// Každé kolo zmizí procento aktuálního detritu 
					detrit[x, y] *= 1 - snizeniDetritu;
					if (detrit[x, y] < 0.1) detrit[x, y] = 0.0;
				}
			}
		}
	}
	
	
}
