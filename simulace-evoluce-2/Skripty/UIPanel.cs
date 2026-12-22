
using Godot;
using System;
using System.Collections.Generic;

public partial class UIPanel : CanvasLayer
{
	private Simulace simulace;
	private Label labelStatistiky;
	private Button tlacitkoPauza;
	
	// Seznam akcí, které po resetu aktualizují zobrazené hodnoty na všech posuvnících
	private List<Action> aktualizacePosuvniku = new List<Action>();

	public void Inicializuj(Simulace sim)
	{
		this.simulace = sim;
		VytvorRozhrani();
	}

	public override void _Process(double delta)
	{
		if (simulace != null && labelStatistiky != null)
		{
			labelStatistiky.Text = simulace.ZiskejStatistikyText();
		}
	}

	private void VytvorRozhrani()
	{
		// Hlavní pozadí panelu napravo od oceánu (šířka oceánu je 1400 px) (na tohle bacha)
		PanelContainer hlavniPanel = new PanelContainer();
		hlavniPanel.Position = new Vector2(10, 10); 
		hlavniPanel.CustomMinimumSize = new Vector2(460, 980);
		AddChild(hlavniPanel);

		MarginContainer okraj = new MarginContainer();
		okraj.AddThemeConstantOverride("margin_left", 12);
		okraj.AddThemeConstantOverride("margin_right", 12);
		okraj.AddThemeConstantOverride("margin_top", 12);
		okraj.AddThemeConstantOverride("margin_bottom", 12);
		hlavniPanel.AddChild(okraj);

		VBoxContainer hlavniSloupec = new VBoxContainer();
		hlavniSloupec.AddThemeConstantOverride("separation", 8);
		okraj.AddChild(hlavniSloupec);

		// OVLÁDÁNÍ ČASU A RESTART
		HBoxContainer radekOvladani = new HBoxContainer();
		hlavniSloupec.AddChild(radekOvladani);

		tlacitkoPauza = new Button 
		{
			Text = "Pauza",
			SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
			FocusMode = Control.FocusModeEnum.None // Důležité! Zabrání tomu, aby mezerník znovu "klikl" na tlačítko
		};
		
		tlacitkoPauza.Pressed += () => simulace.PrepnoutPauzu();
		/*
		{
			simulace.JePauza = !simulace.JePauza;
			tlacitkoPauza.Text = simulace.JePauza ? "Pokračovat" : "Pauza";
		}; */
		
		// Kdykoli se změní stav pauzy (klávesou i myší), aktualizuje se text tlačítka
		simulace.ZmenaPauzy += (jePozastaveno) =>
		{
			tlacitkoPauza.Text = jePozastaveno ? "Pokračovat" : "Pauza";
		};
		radekOvladani.AddChild(tlacitkoPauza);

		Button btn1x = new Button { Text = "1x (0.1s)" };
		btn1x.Pressed += () => NastavRychlost(0.1);
		radekOvladani.AddChild(btn1x);

		Button btn10x = new Button { Text = "10x (0.01s)" };
		btn10x.Pressed += () => NastavRychlost(0.01);
		radekOvladani.AddChild(btn10x);

		Button btnMax = new Button { Text = "Max" };
		btnMax.Pressed += () => NastavRychlost(0.0001);
		radekOvladani.AddChild(btnMax);

		Button btnRestart = new Button { Text = "Restart světa" };
		btnRestart.Pressed += () => simulace.RestartujSvet();
		radekOvladani.AddChild(btnRestart);

		//  ŽIVÉ STATISTIKY
		labelStatistiky = new Label { Text = "Načítám statistiky..." };
		hlavniSloupec.AddChild(labelStatistiky);
		hlavniSloupec.AddChild(new HSeparator());

		// POSUVNÁ OBLAST PRO VŠECHNA NASTAVENÍ
		ScrollContainer scroll = new ScrollContainer();
		scroll.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
		hlavniSloupec.AddChild(scroll);
		
		MarginContainer okrajSeznamu = new MarginContainer();
		okrajSeznamu.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		okrajSeznamu.AddThemeConstantOverride("margin_right", 14);
		scroll.AddChild(okrajSeznamu);

		VBoxContainer seznamNastaveni = new VBoxContainer();
		seznamNastaveni.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
		seznamNastaveni.AddThemeConstantOverride("separation", 6);
		okrajSeznamu.AddChild(seznamNastaveni);

		// --- SEKCE: PROSTŘEDÍ A SVĚT ---
		PridejNadpis(seznamNastaveni, "PROSTŘEDÍ A SVĚT");
		PridejPosuvnik(seznamNastaveni, "Intenzita světla", 0.0, 3.0, 0.05, () => Nastaveni.GlobalniIntenzitaSvetla, v => { Nastaveni.GlobalniIntenzitaSvetla = v; simulace.World.AktualizujSvetlo(); simulace.QueueRedraw(); });
		PridejPosuvnik(seznamNastaveni, "Zakalení vody", 0.1, 6.0, 0.1, () => Nastaveni.ZakaleniVody, v => { Nastaveni.ZakaleniVody = v; simulace.World.AktualizujSvetlo(); simulace.QueueRedraw(); });
		PridejPosuvnik(seznamNastaveni, "Rozklad detritu (/kolo)", 0.0, 0.02, 0.0005, () => Nastaveni.SnizeniDetrituVCase, v => Nastaveni.SnizeniDetrituVCase = v);

		// --- SEKCE: DETRIT A TOXICITA ---
		PridejNadpis(seznamNastaveni, "DETRIT A TOXICITA");
		PridejPosuvnik(seznamNastaveni, "Maximální koncentrace detritu", 0.0, 600, 5, () => Nastaveni.MaxKoncentraceDetritu, v => Nastaveni.MaxKoncentraceDetritu = v);
		PridejPosuvnik(seznamNastaveni, "Hranice toxicity", 10.0, 600.0, 5.0, () => Nastaveni.HraniceToxicityDetritu, v => Nastaveni.HraniceToxicityDetritu = v);
		PridejPosuvnik(seznamNastaveni, "Síla toxicity", 0.0, 1.0, 0.01, () => Nastaveni.SilaToxicity, v => Nastaveni.SilaToxicity = v);
		PridejPosuvnik(seznamNastaveni, "Poměr převodu hmotnosti na organickou hmotu", 0.1, 1.0, 0.05, () => Nastaveni.PomerPrevoduNaOrganickouHmotu, v => Nastaveni.PomerPrevoduNaOrganickouHmotu = v);
		

		// --- SEKCE: METABOLISMUS A SATURACE ---
		PridejNadpis(seznamNastaveni, "METABOLISMUS A SATURACE");
		PridejPosuvnik(seznamNastaveni, "Základní metabolismus", 0.0, 5, 0.1, () => Nastaveni.ZakladniMetabolismus, v => Nastaveni.ZakladniMetabolismus = v);
		PridejPosuvnik(seznamNastaveni, "Rychlost absorbce", 0.5, 10.0, 0.5, () => Nastaveni.RychlostAbsorbce, v => Nastaveni.RychlostAbsorbce = v);
		PridejPosuvnik(seznamNastaveni, "Rychlost fotosyntézy", 1.0, 8.0, 0.1, () => Nastaveni.RychlostFotosyntezy, v => Nastaveni.RychlostFotosyntezy = v);
		PridejPosuvnik(seznamNastaveni, "Saturace fotosyntézy (K)", 0.1, 3.0, 0.1, () => Nastaveni.SaturaceFotosyntezy, v => Nastaveni.SaturaceFotosyntezy = v);
		PridejPosuvnik(seznamNastaveni, "Saturace absorbce (K)", 0.1, 3.0, 0.1, () => Nastaveni.SaturaceAbsorbce, v => Nastaveni.SaturaceAbsorbce = v);
		PridejPosuvnik(seznamNastaveni, "Stínění absorbcí", 0.0, 3.0, 0.1, () => Nastaveni.SilaStineniAbsorbci, v => Nastaveni.SilaStineniAbsorbci = v);
		PridejPosuvnik(seznamNastaveni, "Stínění fotosyntézou", 0.0, 3.0, 0.1, () => Nastaveni.SilaStineniFotosyntezou, v => Nastaveni.SilaStineniFotosyntezou = v);
		PridejPosuvnik(seznamNastaveni, "Daň za fotosyntézu", 0.0, 1.0, 0.02, () => Nastaveni.DanZaFotosyntezu, v => Nastaveni.DanZaFotosyntezu = v);
		PridejPosuvnik(seznamNastaveni, "Daň za absorbci", 0.0, 1.0, 0.02, () => Nastaveni.DanZaAbsorbci, v => Nastaveni.DanZaAbsorbci = v);
		PridejPosuvnik(seznamNastaveni, "Daň za pohybový aparát", 0.0, 1.0, 0.02, () => Nastaveni.DanZaPohybovyAparat, v => Nastaveni.DanZaPohybovyAparat = v);
		PridejPosuvnik(seznamNastaveni, "Odpor Prostředí", 0.0, 10.0, 0.02, () => Nastaveni.OdporProstredi, v => Nastaveni.OdporProstredi = v);
		PridejPosuvnik(seznamNastaveni, "Základní Cena Pohybu", 0.0, 10, 0.02, () => Nastaveni.OdporProstredi, v => Nastaveni.OdporProstredi = v);
		PridejPosuvnik(seznamNastaveni, "Daň za dlouhověkost", 0.0, 0.03, 0.001, () => Nastaveni.DanZaDlouhovekost, v => Nastaveni.DanZaDlouhovekost = v);

		// --- SEKCE: EVOLUCE A DĚLENÍ ---
		PridejNadpis(seznamNastaveni, "EVOLUCE A DĚLENÍ");
		PridejPosuvnik(seznamNastaveni, "Síla mutace (%)", 0.0, 0.3, 0.01, () => Nastaveni.SilaMutace, v => Nastaveni.SilaMutace = v);
		PridejPosuvnik(seznamNastaveni, "Pravděpodobnost mutace", 0.0, 1.0, 0.05, () => Nastaveni.PravdepodobnostMutace, v => Nastaveni.PravdepodobnostMutace = v);
		PridejPosuvnik(seznamNastaveni, "Limit hmotnosti dělení", 30.0, 150.0, 5.0, () => Nastaveni.LimitHmotnostiProDeleni, v => Nastaveni.LimitHmotnostiProDeleni = v);
		PridejPosuvnik(seznamNastaveni, "Cena energie dělení", 0.0, 30.0, 1.0, () => Nastaveni.CenaEnergieZaDeleni, v => Nastaveni.CenaEnergieZaDeleni = v);

		// TLAČÍTKO RESET NA VÝCHOZÍ
		hlavniSloupec.AddChild(new HSeparator());
		Button btnReset = new Button { Text = "Obnovit výchozí nastavení" };
		btnReset.Pressed += () =>
		{
			Nastaveni.ResetNaVychozi();
			simulace.World.AktualizujSvetlo();
			simulace.QueueRedraw();
			foreach (var aktualizuj in aktualizacePosuvniku)
			{
				aktualizuj();
			}
		};
		hlavniSloupec.AddChild(btnReset);
	}

	private void NastavRychlost(double novyInterval)
	{
		Nastaveni.IntervalKola = novyInterval;
		foreach (var aktualizuj in aktualizacePosuvniku) aktualizuj();
	}

	private void PridejNadpis(VBoxContainer rodic, string text)
	{
		Label nadpis = new Label { Text = $"\n--- {text} ---" };
		nadpis.AddThemeColorOverride("font_color", new Color(0.6f, 0.85f, 1.0f));
		rodic.AddChild(nadpis);
	}

	private void PridejPosuvnik(VBoxContainer rodic, string nazev, double min, double max, double krok, Func<double> getter, Action<double> setter)
	{
		VBoxContainer kontejner = new VBoxContainer();
		rodic.AddChild(kontejner);

		HBoxContainer horniRadek = new HBoxContainer();
		kontejner.AddChild(horniRadek);

		Label lblNazev = new Label { Text = nazev, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
		Label lblHodnota = new Label { Text = getter().ToString("0.####") };
		horniRadek.AddChild(lblNazev);
		horniRadek.AddChild(lblHodnota);

		HSlider slider = new HSlider
		{
			MinValue = min,
			MaxValue = max,
			Step = krok,
			Value = getter(),
			Scrollable = false,
		};
		kontejner.AddChild(slider);

		slider.ValueChanged += (double novaHodnota) =>
		{
			setter(novaHodnota);
			lblHodnota.Text = novaHodnota.ToString("0.####");
		};

		// Zaregistruje pro případ kliknutí na "Obnovit výchozí nastavení"
		aktualizacePosuvniku.Add(() =>
		{
			double vychozi = getter();
			slider.SetValueNoSignal(vychozi);
			lblHodnota.Text = vychozi.ToString("0.####");
		});
	}
}
