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

			// Organismus odehraje své kolo
			org.ZijJednoKolo(world);

			// 2. Kontrola smrti nebo rozmnožení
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

			// Kdykoli se zmáčkne nebo pustí klávesa (např. 1, 2, 3, 4 atd. (jsou to čísla nahoře, ne na numerické klávesnici) překreslí se obraz
			QueueRedraw();
		}
	}
	
	
	// 1968 Invaze vojsk Varšavské smlouvy
	// Převede hodnotu z rozsahu [min, max] na číslo mezi 0.0 (minimum) a 1.0 (maximum).
	private float Normalizuj(double hodnota, double min, double max) 
	{
		if (max <= min) return 0.0f;
		float pomer = (float)((hodnota - min) / (max - min));
		return Mathf.Clamp(pomer, 0.0f, 1.0f);
	}

	private Color ZiskejBarvuOrganismu(Organismus org)
	{
		// KLÁVESA 1: RYCHLOST POHYBU (žlutá)
		if (Input.IsKeyPressed(Key.Key1))
		{
			float jas = Normalizuj(org.GenRychlostPohybu, Nastaveni.MinRychlostPohybu, Nastaveni.MaxRychlostPohybu);
			return Color.FromHsv(0.14f, 0.9f, jas);
		}
		// KLÁVESA 2: FOTOSYNTÉZA (zelená)
		if (Input.IsKeyPressed(Key.Key2))
		{
			float jas = Normalizuj(org.GenMiraFotosyntezy, Nastaveni.MinFotosynteza, Nastaveni.MaxFotosynteza);
			return Color.FromHsv(0.33f, 0.9f, jas);
		}
		// KLÁVESA 3: DĚLÍCÍ POMĚR (tyrkysová)
		if (Input.IsKeyPressed(Key.Key3))
		{
			float jas = Normalizuj(org.GenDeliciPomer, Nastaveni.MinDeliciPomer, Nastaveni.MaxDeliciPomer);
			return Color.FromHsv(0.52f, 0.9f, jas);
		}
		// KLÁVESA 4: ABSORBCE (červená)
		if (Input.IsKeyPressed(Key.Key4))
		{
			float jas = Normalizuj(org.GenMiraAbsorbce, Nastaveni.MinAbsorbce, Nastaveni.MaxAbsorbce);
			return Color.FromHsv(0.0f, 0.9f, jas);
		}
		// KLÁVESA 5: MAXIMÁLNÍ VĚK (fialová)
		if (Input.IsKeyPressed(Key.Key5))
		{
			float jas = Normalizuj(org.GenMaxVek, Nastaveni.MinMaxVek, Nastaveni.MaxMaxVek);
			return Color.FromHsv(0.72f, 0.9f, jas);
		}

		// VÝCHOZÍ VZHLED
		return Colors.LimeGreen;
	}
	
	
	public override void _Draw()
	{
		if (world == null) return;

		// 1. VRSTVA: Vykreslení vody a slábnoucího světla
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
		// 2. VRSTVA: Organická hmota (detrit) na políčkách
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

					// Čím víc detritu, tím méně průhledná hnědá (při překročení toxicity přechází do varovné oranžovo-červené)
					float pruhlednost = Mathf.Clamp((float)(mnozstvi / 150.0), 0.05f, 0.65f);
					Color barvaDetritu = mnozstvi > Nastaveni.HraniceToxicityDetritu 
						? new Color(0.8f, 0.2f, 0.1f, pruhlednost)  // Toxická zóna
						: new Color(0.55f, 0.4f, 0.2f, pruhlednost); // Běžný organický odpad

					DrawRect(obdelnik, barvaDetritu, true);
				}
			}
		}
		// 3. VRSTVA: čáry mřížky (ALE DĚLÁ TO TROCHU BORDEL PŘI ODDÁLENÍ, NĚCO S TÍM UDĚLAT)
		Color barvaCary = new Color(1f, 1f, 1f, 0.08f); // formát RGB - bílá. čtvrtý číslo nastavuje 8% viditelnost
		for (int x = 0; x <= Nastaveni.SirkaSveta; x++)
		{
			DrawLine(new Vector2(x * Nastaveni.VelikostPolicka, 0), new Vector2(x * Nastaveni.VelikostPolicka, Nastaveni.VyskaSveta * Nastaveni.VelikostPolicka), barvaCary, 1.0f);
		}
		for (int y = 0; y <= Nastaveni.VyskaSveta; y++)
		{
			DrawLine(new Vector2(0, y * Nastaveni.VelikostPolicka), new Vector2(Nastaveni.SirkaSveta * Nastaveni.VelikostPolicka, y * Nastaveni.VelikostPolicka), barvaCary, 1.0f);
		}

		// 4. VRSTVA: živé organismy navrch
		foreach (Organismus org in seznamOrganismu)
		{
			Rect2 obdelnikBunky = new Rect2(
				org.X * Nastaveni.VelikostPolicka + 1,
				org.Y * Nastaveni.VelikostPolicka + 1,
				Nastaveni.VelikostPolicka - 2,
				Nastaveni.VelikostPolicka - 2
			);

			Color barvaOrganismu = ZiskejBarvuOrganismu(org);
			DrawRect(obdelnikBunky, barvaOrganismu, true);
		}
	}
	
	private void VypisStav()
	{
		GD.Print($"=== AKTUÁLNÍ STAV ===");
	
		// vypíše detaily pro každý organizmus 
		/*for (int i = 0; i < seznamOrganismu.Count; i++)
		{
			Organismus org = seznamOrganismu[i];
			
			GD.Print($"Organismus #{i} na pozici [{org.X}, {org.Y}]:");
			GD.Print($"  -> Energie: {org.Energie:F1} | Spotřeba metabolismu: {org.MiraMetabolismu:F2} | Hmotnost: {org.Hmotnost:F1} ");
			GD.Print($"  -> Věk: {org.Vek}/{org.GenMaxVek}");
			GD.Print($"  -> GenRychlostPohybu: {org.GenRychlostPohybu}");
		}
		
		GD.Print("--------------------------------------------------"); */
		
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
	
	public int AktualniPohled { get; set; } = 1; // 1 = výchozí, 2 = foto, 3 = pohyb, 4 = absorbce, 5 = věk


	// Metoda pro úplný restart světa s aktuálními hodnotami v Nastaveni
	public void RestartujSvet()
	{
		cisloKola = 0;
		casovacKola = 0.0;
		seznamOrganismu.Clear();

		world = new SimulationWorld(Nastaveni.SirkaSveta, Nastaveni.VyskaSveta, Nastaveni.GlobalniIntenzitaSvetla);

		for (int i = 0; i < 4; i++) 
		{
			Organismus org = new Organismus();
			org.X = 1 + i * 20;
			org.Y = 0;
			org.Energie = Nastaveni.VychoziEnergie;
			org.Hmotnost = Nastaveni.VychoziHmotnost;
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

	// Metoda pro získání živých statistik do UI panelu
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
