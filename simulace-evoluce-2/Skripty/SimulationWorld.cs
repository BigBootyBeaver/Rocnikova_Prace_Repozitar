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
	
	
	public SimulationWorld(int width, int height, double globalLightIntensity)
	{
		Width = width;
		Height = height;
		GlobalLightIntensity = globalLightIntensity;
		lightGrid = new double[width, height];
		organismGrid = new Organismus[width, height];
		
		// Naplní celou mřížku výchozí hodnotou světla
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				lightGrid[x, y] = globalLightIntensity;
			}
		}
	}
	public double GetLightIntensity(int x, int y)
	{
		// Pojistka: pokud by organismus vylezl z mřížky, vrátíme 0 (tmu) místo pádu programu
		if (x < 0 || x >= Width || y < 0 || y >= Height)
		{
			return 0.0;
		}
		return lightGrid[x, y];
	}
	
	public bool JeUvnitrSveta(int x, int y) 
	{
		return x >= 0 && x < Width && y >= 0 && y < Height; //vrátí true, pouze pokud všechno platí
	}
	
	// Vrátí organismus na dané pozici, nebo null, pokud je políčko prázdné (nebo mimo mapu)
	public Organismus GetOrganismus(int x, int y)
	{
		if (!JeUvnitrSveta(x, y)) return null;
		return organismGrid[x, y];
	}

	// Zjistí, zda je políčko uvnitř světa a zároveň na něm nikdo nestojí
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

	// Odebere organismus z mřížky (např. při úmrtí)
	public void OdeberOrganismus(Organismus org)
	{
		// Pojistka: smažeme ho jen tehdy, pokud na tom políčku skutečně je zapsaný tento konkrétní jedinec
		if (JeUvnitrSveta(org.X, org.Y) && organismGrid[org.X, org.Y] == org)
		{
			organismGrid[org.X, org.Y] = null;
		}
	}

	// Bezpečně přesune organismus ze staré pozice na novou
	public bool PresunOrganismus(Organismus org, int noveX, int noveY)
	{
		if (!JePolickoVolne(noveX, noveY)) return false;

		// 1. Uvolníme staré políčko
		organismGrid[org.X, org.Y] = null;
		
		// 2. Obsadíme nové políčko
		organismGrid[noveX, noveY] = org;
		
		// 3. Aktualizujeme souřadnice uvnitř samotného organismu
		org.X = noveX;
		org.Y = noveY;

		return true;
	}
	
	/// <summary>
	/// Vrátí seznam souřadnic všech volných sousedních políček (nahoru, dolů, doleva, doprava).
	/// </summary>
	public List<Vector2I> GetVolnaSousedniPolicka(int x, int y)
	{
		List<Vector2I> volnaPolicka = new List<Vector2I>();

		// Definujeme 4 základní směry (posuny o 1 políčko)
		Vector2I[] smery = new Vector2I[]
		{
			new Vector2I(0, -1), // Nahoru
			new Vector2I(0, 1),  // Dolů
			new Vector2I(-1, 0), // Doleva
			new Vector2I(1, 0)   // Doprava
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
