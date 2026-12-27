using Godot;
using System;
using System.Collections.Generic; // aby to mohlo používat List atd.

public partial class Simulace : Node2D
{
	
	private SimulationWorld world;
	private double elapsedTime = 0.0; // <- zapomněl jsem, k čemu to je
	private double casovacKola = 0.0;
	// private bool simulaceBezi = true; // true = Na začátku se rovnou spustí. false = na začatku zastavený
	private int cisloKola = 0;
	private List<Organismus> seznamOrganismu = new List<Organismus>();
	
	
	
	
	public enum RezimyZobrazeni
	{
	Vychozi = 0,
	Rychlost = 1,
	Fotosynteza = 2,
	DeliciPomer = 3,
	Absorbce = 4,
	MaxVek = 5,
	Hmotnost = 6,
	Energie = 7
	}
	
	
	
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//if (!simulaceBezi) return;
		if (JePauza) return;
		
		casovacKola += delta;

		// Jakmile uplyne nastavený interval (např. 0.1 s), odehraje se jedno kolo
		if (casovacKola >= Nastaveni.IntervalKola)
		{
			casovacKola = 0; // Vynulujeme časovač pro další kolo
			ProvedKoloSimulace();
		}
	}
	
	private void ProvedKoloSimulace()
	{
		cisloKola++;
		world.RozlozDetritVCase(Nastaveni.SnizeniDetrituVCase); // pomalé snižování dedritu v prostředí
		
		for (int i = seznamOrganismu.Count - 1; i >= 0; i--) // prochází seznam odzadu kvůli posunování indexů během mazání organismů
		{
			Organismus org = seznamOrganismu[i];

			org.ZijJednoKolo(world);

			if (org.JeMrtvy)
			{
				world.PridejDetrit(org.X, org.Y, org.Hmotnost);
				world.OdeberOrganismus(org);
				seznamOrganismu.RemoveAt(i);
			}
			else
			{
				Organismus potomek = org.ZkusSeRozdelit(world);
				if (potomek != null)
				{
					seznamOrganismu.Add(potomek);
				}
			}
		}

		// Vypíšeme stav podle modulo, aby nebyl bordel v terminálu
		if (cisloKola % Nastaveni.PocetKolNaVypsaniStavu == 0)
		{
			GD.Print($"Kolo #{cisloKola}:");
			VypisStav();
		}

		QueueRedraw();
	}
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		RestartujSvet();
		
		// Pro ui panel
		UIPanel uiPanel = new UIPanel();
		AddChild(uiPanel);
		uiPanel.Inicializuj(this);
	
	}

	
	//mačkání mezerníku simulaci spouští a pozastavuje
	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && !keyEvent.Echo)
		{
			if (keyEvent.Pressed)
			{
				// MEZERNÍK: Přepíná Pauza / Běh
				if (keyEvent.Keycode == Key.Space)
				{
					//simulaceBezi = !simulaceBezi;
					PrepnoutPauzu();
					//GD.Print(simulaceBezi ? ">>> Simulace SPUŠTĚNA <<<" : "=== Simulace POZASTAVENA ===");
				}
				// ŠIPKA VPRAVO: Udělá 1 krok ručně v pauze
				else if (keyEvent.Keycode == Key.Right && JePauza)
				{
					ProvedKoloSimulace();
				}
			}
			QueueRedraw();
		}
	}
		
	// 1968 Invaze vojsk Varšavské smlouvy
	// Převede hodnotu z rozsahu [min, max] na číslo mezi 0.0  a 1.0
	private float Normalizuj(double hodnota, double min, double max) 
	{
		if (max <= min) return 0.0f;
		float pomer = (float)((hodnota - min) / (max - min));
		return Mathf.Clamp(pomer, 0.0f, 1.0f);
	}


	
	private Color ZiskejBarvuOrganismu(Organismus org)
	{
		if (AktualniRezim == RezimyZobrazeni.Rychlost)
		{
			float jas = Normalizuj(org.GenRychlostPohybu, Nastaveni.MinRychlostPohybu, Nastaveni.MaxRychlostPohybu);
			return Color.FromHsv(0.14f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.Fotosynteza)
		{
			float jas = Normalizuj(org.GenMiraFotosyntezy, Nastaveni.MinFotosynteza, Nastaveni.MaxFotosynteza);
			return Color.FromHsv(0.33f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.DeliciPomer)
		{
			float jas = Normalizuj(org.GenDeliciPomer, Nastaveni.MinDeliciPomer, Nastaveni.MaxDeliciPomer);
			return Color.FromHsv(0.52f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.Absorbce)
		{
			float jas = Normalizuj(org.GenMiraAbsorbce, Nastaveni.MinAbsorbce, Nastaveni.MaxAbsorbce);
			return Color.FromHsv(0.0f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.MaxVek)
		{
			float jas = Normalizuj(org.GenMaxVek, Nastaveni.MinMaxVek, Nastaveni.MaxMaxVek);
			return Color.FromHsv(0.72f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.Hmotnost)
		{
			float jas = Normalizuj(org.Hmotnost, 0.0, Nastaveni.MaxHmotnost);
			return Color.FromHsv(0.9f, 0.9f, jas);
		}
		else if (AktualniRezim == RezimyZobrazeni.Energie)
		{
			float jas = Normalizuj(org.Energie, 0.0, Nastaveni.MaxEnergie);
			return Color.FromHsv(0.7f, 0.9f, jas);
		}

		return Colors.LimeGreen;
	}
	
	/// <summary>
	/// S tímto kódem mi pomohla umělá inteligence. Hlavně z toho důvodu, že jsem nebyl obeznámen se syntaxí týkající se barev a vykreslování.
	/// Všechen kód vygenerovaný umělou inteligencí byl zkontrolován.
	/// </summary>
	public override void _Draw()
	{
		if (world == null) return;

		// 1. VRSTVA: Vykreslení vody a světla
		if (ZobrazitSvetlo)
		{
			for (int x = 0; x < Nastaveni.SirkaSveta; x++)
			{
				for (int y = 0; y < Nastaveni.VyskaSveta; y++)
				{
					float svetlo = (float)world.GetLightIntensity(x, y);
					Color barvaVody = Color.FromHsv(0.56f, 0.75f, 0.15f + (0.70f * svetlo));
					Rect2 policko = new Rect2(x * Nastaveni.VelikostPolicka, y * Nastaveni.VelikostPolicka, Nastaveni.VelikostPolicka, Nastaveni.VelikostPolicka);
					DrawRect(policko, barvaVody, true);
				}
			}
		}
		else
		{
			Rect2 celySvet = new Rect2(0, 0, Nastaveni.SirkaSveta * Nastaveni.VelikostPolicka, Nastaveni.VyskaSveta * Nastaveni.VelikostPolicka);
			DrawRect(celySvet, new Color(0.08f, 0.09f, 0.12f), true);
		}
	   //2. vrstva: detrit
		if (ZobrazitDetrit)
		{
			for (int x = 0; x < Nastaveni.SirkaSveta; x++)
			{
				for (int y = 0; y < Nastaveni.VyskaSveta; y++)
				{
					double mnozstvi = world.GetDetrit(x, y);
					if (mnozstvi > 1.0)
					{
						Rect2 obdelnik = new Rect2(
							x * Nastaveni.VelikostPolicka,
							y * Nastaveni.VelikostPolicka,
							Nastaveni.VelikostPolicka,
							Nastaveni.VelikostPolicka
						);

						float pruhlednost = Mathf.Clamp((float)(mnozstvi / 150.0), 0.05f, 0.65f);
						Color barvaDetritu = mnozstvi > Nastaveni.HraniceToxicityDetritu 
							? new Color(0.8f, 0.2f, 0.1f, pruhlednost)
							: new Color(0.55f, 0.4f, 0.2f, pruhlednost);

						DrawRect(obdelnik, barvaDetritu, true);
					}
				}
			}
		}
		
		// 3. VRSTVA: čáry mřížky (ALE DĚLÁ TO TROCHU BORDEL PŘI ODDÁLENÍ, NĚCO S TÍM UDĚLAT)
		float aktualniZoom1 = GetViewport().GetCanvasTransform().Scale.X;
		if (Nastaveni.VelikostPolicka * aktualniZoom1 >= 10.0f) // Pokud má políčko na monitoru aspoň 10 pixelů, mřížku to vykreslí
		{
			Color barvaCary = new Color(1f, 1f, 1f, 0.08f);
			float sirkaPx = Nastaveni.SirkaSveta * Nastaveni.VelikostPolicka;
			float vyskaPx = Nastaveni.VyskaSveta * Nastaveni.VelikostPolicka;

			for (int x = 0; x <= Nastaveni.SirkaSveta; x++)
			{
				float posX = x * Nastaveni.VelikostPolicka;
				DrawLine(new Vector2(posX, 0), new Vector2(posX, vyskaPx), barvaCary, -1.0f);
			}
			for (int y = 0; y <= Nastaveni.VyskaSveta; y++)
			{
				float posY = y * Nastaveni.VelikostPolicka;
				DrawLine(new Vector2(0, posY), new Vector2(sirkaPx, posY), barvaCary, -1.0f);
			}
		}
		// 4. VRSTVA: živé organismy navrch
		if (ZobrazitOrganismy)
		{
			float aktualniZoom2 = GetViewport().GetCanvasTransform().Scale.X;
			float okraj = 0.0f;
			if (Nastaveni.VelikostPolicka * aktualniZoom2 >= 8.0f)
			{
				okraj = 1.0f;
			}
			foreach (Organismus org in seznamOrganismu)
			{
				Rect2 obdelnikBunky = new Rect2(
					org.X * Nastaveni.VelikostPolicka + okraj,
					org.Y * Nastaveni.VelikostPolicka + okraj,
					Nastaveni.VelikostPolicka - (2.0f * okraj),
					Nastaveni.VelikostPolicka - (2.0f * okraj)
				);

				Color barvaOrganismu = ZiskejBarvuOrganismu(org);
				DrawRect(obdelnikBunky, barvaOrganismu, true);
			}
		}
		
	}
	
	private void VypisStav()
	{
		GD.Print($"=== AKTUÁLNÍ STAV ===");
		
		if (seznamOrganismu.Count == 0)
		{
			GD.Print("=== VŠECHNY ORGANISMY VYMŘELY ===");
			return;
		}

		double soucetRychlosti = 0;
		double soucetFotosyntezy = 0;
		double soucetDelicihoPomeru = 0;
		double soucetMaxVeku = 0;
		double soucetMiryAbsorbce =0;
		foreach (Organismus org in seznamOrganismu)
		{
			soucetRychlosti += org.GenRychlostPohybu;
			soucetFotosyntezy += org.GenMiraFotosyntezy;
			soucetDelicihoPomeru += org.GenDeliciPomer;
			soucetMaxVeku += org.GenMaxVek;
			soucetMiryAbsorbce += org.GenMiraAbsorbce;
			
		}

		int pocet = seznamOrganismu.Count;
		GD.Print($"Živých: {pocet}");
		GD.Print($"Průměr. rychlost: {(soucetRychlosti / pocet):F2}"); // F2 zaokrouhluje na 2 desetinná místa
		GD.Print($"Fotosyntéza: {(soucetFotosyntezy / pocet):F2}");
		GD.Print($"Dělící poměr: {(soucetDelicihoPomeru / pocet):F2}");
		GD.Print($"Max Věk: {(soucetMaxVeku / pocet):F2}");
		GD.Print($"Absorbce: {(soucetMiryAbsorbce / pocet):F2}");
		GD.Print("--------------------------------------------------"); 
	}
}


// VĚCI K UI PANELU
public partial class Simulace 
{
	// Zpřístupní svět a stav pauzy pro UIPanel
	public SimulationWorld World => world;
	
	public event Action<bool> ZmenaPauzy; // dá vědět ui panelu, jestli se pauza změnila (mezerník i talčítko v ui panelu)
	private bool jePauza = false;
	
	public bool JePauza 
	{ 
		get => jePauza;
		set
		{
			if (jePauza == value) return;
			jePauza = value;
			GD.Print(jePauza ? "=== Simulace POZASTAVENA ===" : ">>> Simulace SPUŠTĚNA <<<");
			ZmenaPauzy?.Invoke(jePauza);
		}
	}

	public void PrepnoutPauzu()
	{
		JePauza = !JePauza;
	}
	
	public int AktualniPohled { get; set; } = 1; 


	// Metoda pro úplný restart světa s aktuálními hodnotami v Nastaveni
	public void RestartujSvet()
	{
		cisloKola = 0;
		casovacKola = 0.0;
		seznamOrganismu.Clear();

		world = new SimulationWorld(Nastaveni.SirkaSveta, Nastaveni.VyskaSveta, Nastaveni.GlobalniIntenzitaSvetla);
		// je to rozdělené do dvou for cyklů kvůli experimentům, které jsem dělal (konkrétně experiment s vývinem genu dělícího poměru
		for (int i = 0; i < 100; i++) 
		{
			Organismus org = new Organismus();
			org.X = 0 + i;
			org.Y = 0;
			org.Energie = Nastaveni.VychoziEnergie;
			org.Hmotnost = Nastaveni.VychoziHmotnost;
			org.GenRychlostPohybu = 0.1;
			org.GenDeliciPomer = 0.3;
			org.Vek = 0;

			if (world.PridejOrganismus(org))
			{
				seznamOrganismu.Add(org);
			}
		}
		for (int i = 0; i < 100; i++) 
		{
			Organismus org = new Organismus();
			org.X = 100 + i;
			org.Y = 0;
			org.Energie = Nastaveni.VychoziEnergie;
			org.Hmotnost = Nastaveni.VychoziHmotnost;
			org.GenRychlostPohybu = 0.1;
			org.GenDeliciPomer = 0.3;
			org.Vek = 0;

			if (world.PridejOrganismus(org))
			{
				seznamOrganismu.Add(org);
			}
		}

		GD.Print("Experiment zahájen.");
		VypisStav();
		GD.Print("Stiskni MEZERNÍK pro další krok.");
		QueueRedraw();
	}

	public string ZiskejStatistikyText()
	{
		if (seznamOrganismu.Count == 0)
			return $"Kolo: {cisloKola}\nPopulace: 0 (VYHYNULO)";

		double sumFoto = 0, sumAbs = 0, sumPohyb = 0, sumDeleni = 0, sumVek = 0;
		foreach (var org in seznamOrganismu)
		{
			sumFoto += org.GenMiraFotosyntezy;
			sumAbs += org.GenMiraAbsorbce;
			sumPohyb += org.GenRychlostPohybu;
			sumDeleni += org.GenDeliciPomer;
			sumVek += org.GenMaxVek;
		}

		int pocet = seznamOrganismu.Count;
		return $"Kolo: {cisloKola}  |  Živých buněk: {pocet}\n" +
			   $"Prům. Fotosyntéza: {(sumFoto / pocet):F2}  |  Absorbce: {(sumAbs / pocet):F2}\n" +
			   $"Prům. Pohyb: {(sumPohyb / pocet):F2}  |  Dělení: {(sumDeleni / pocet):F2}  |  MaxVěk: {(sumVek / pocet):F0}";
	}
	
}



public partial class Simulace 
{
	// --- NASTAVENÍ VIZUALIZACE ---
	public RezimyZobrazeni AktualniRezim { get; private set; } = RezimyZobrazeni.Vychozi;
	public bool ZobrazitSvetlo { get; set; } = true;
	public bool ZobrazitDetrit { get; set; } = true;
	public bool ZobrazitOrganismy { get; set; } = true;

	// Událost, která informuje UIPanel, že se změnil režim (např. klávesnicí)
	public event Action<RezimyZobrazeni> ZmenaRezimuZobrazeni;

	public void NastavRezimZobrazeni(RezimyZobrazeni novyRezim)
	{
		// Pokud uživatel klikne/stiskne už aktivní režim znovu, vrátí se do Výchozího
		if (AktualniRezim == novyRezim)
			AktualniRezim = RezimyZobrazeni.Vychozi;
		else
			AktualniRezim = novyRezim;

		ZmenaRezimuZobrazeni?.Invoke(AktualniRezim);
		QueueRedraw();
	}
 
	
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
		{
			if (keyEvent.Keycode == Key.Key1)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.Rychlost);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key2)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.Fotosynteza);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key3)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.DeliciPomer);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key4)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.Absorbce);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key5)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.MaxVek);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key6)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.Hmotnost);
				GetViewport().SetInputAsHandled();
			}
			else if (keyEvent.Keycode == Key.Key7)
			{
				NastavRezimZobrazeni(RezimyZobrazeni.Energie);
				GetViewport().SetInputAsHandled();
			}
		}
	}
}
