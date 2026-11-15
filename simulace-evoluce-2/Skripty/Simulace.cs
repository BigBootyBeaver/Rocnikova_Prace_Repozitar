using Godot;
using System;
using System.Collections.Generic; // aby to mohlo používat List atd.

public partial class Simulace : Node2D
{
	
	private SimulationWorld world;
	private double elapsedTime = 0.0;
	private const int SirkaSveta = 50;
	private const int VyskaSveta = 50;
	private const double GlobalniIntenzitaSvetla = 1;
	private const int VelikostPolicka = 14; // Velikost jednoho čtverce v pixelech
	
	private List<Organismus> seznamOrganismu = new List<Organismus>();
	
	
	
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
		world = new SimulationWorld(SirkaSveta, VyskaSveta, GlobalniIntenzitaSvetla);
		
		for (int i = 0; i < 3; i++) 
		{
			Organismus org = new Organismus();
			org.X = 1 + i*5;
			org.Y = 5 + i*15;
			org.GenRychlostPohybu = 0.2;
			org.Energie = 50 + (i * 30);
			org.Hmotnost = 50;
			org.Vek = 0;
			
			org.GenMaxVek = 500 + (i * 20);
			
			if (world.PridejOrganismus(org)) // Přidá organismus do mřížky na ukládání polohy a pouze pokud se to povede, přiá ho i do seznnamOrganismu
			{
				seznamOrganismu.Add(org);
			}
		}
		
		
		GD.Print("Experiment zahájen.");
		VypisStav();
		GD.Print("Stiskni MEZERNÍK pro další krok.");
		QueueRedraw();
	
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		elapsedTime += delta;
	}
	
	public override void _UnhandledKeyInput(InputEvent @event) //mačkání mezerníku posouvá simulaci o jeden krok
	{
		if (@event is InputEventKey keyEvent
			&& keyEvent.Keycode == Key.Space
			&& keyEvent.Pressed
			&& !keyEvent.Echo)
		{
			// Procházíme seznam ODZADU (od nejvyššího indexu po nulu).
			// Důvod: Pokud bychom šli odpředu a nějaký organismus smazali, 
			// posunuly by se indexy a program by přeskočil následující organismus nebo spadl.
			for (int i = seznamOrganismu.Count - 1; i >= 0; i--)
			{
				Organismus org = seznamOrganismu[i];

				// odehrání kola
				org.ZijJednoKolo(world);

				// pokud organismus pošel, tak ho smažem
				if (org.JeMrtvy)
				{
					GD.Print($"[-] Organismus na [{org.X}, {org.Y}] zemřel (Věk: {org.Vek}, Energie: {org.Energie}).");
					world.OdeberOrganismus(org); // uvolní políčko v mřížce
					seznamOrganismu.RemoveAt(i); // Odstranění ze seznamu živých
				}
			}
			VypisStav();
			QueueRedraw();
		}
	}
	
	
	public override void _Draw()
	{
		if (world == null) return;

		// 1. VRSTVA: Vykreslení vody a slábnoucího světla
		for (int x = 0; x < SirkaSveta; x++)
		{
			for (int y = 0; y < VyskaSveta; y++)
			{
				float svetlo = (float)world.GetLightIntensity(x, y);
				
				Color barvaVody = Color.FromHsv(0.56f, 0.75f, 0.15f + (0.70f * svetlo));
				
				Rect2 policko = new Rect2(x * VelikostPolicka, y * VelikostPolicka, VelikostPolicka, VelikostPolicka);
				DrawRect(policko, barvaVody, true);
			}
		}

		// 2. VRSTVA: čáry mřížky (ALE DĚLÁ TO TROCHU BORDEL PŘI ODDÁLENÍ, NĚCO S TÍM UDĚLAT)
		Color barvaCary = new Color(1f, 1f, 1f, 0.08f); // Průhledná bílá (8 % viditelnost)
		for (int x = 0; x <= SirkaSveta; x++)
		{
			DrawLine(new Vector2(x * VelikostPolicka, 0), new Vector2(x * VelikostPolicka, VyskaSveta * VelikostPolicka), barvaCary, 1.0f);
		}
		for (int y = 0; y <= VyskaSveta; y++)
		{
			DrawLine(new Vector2(0, y * VelikostPolicka), new Vector2(SirkaSveta * VelikostPolicka, y * VelikostPolicka), barvaCary, 1.0f);
		}

		// 3. VRSTVA: živé organismy navrch
		foreach (Organismus org in seznamOrganismu)
		{
			Rect2 obdelnikBunky = new Rect2(
				org.X * VelikostPolicka + 1,
				org.Y * VelikostPolicka + 1,
				VelikostPolicka - 2,
				VelikostPolicka - 2
			);

			// Barva podle pohyblivosti (nepohyblivá řasa = zelená, pohyblivá = oranžová/žlutá)
			Color barvaOrganismu = org.GenRychlostPohybu > 0 ? Colors.Gold : Colors.LimeGreen;
			
			DrawRect(obdelnikBunky, barvaOrganismu, true);
		}
	}
	
	private void VypisStav()
	{
		GD.Print($"=== AKTUÁLNÍ STAV (Počet živých: {seznamOrganismu.Count}) ===");
	
		// vypíše detaily pro každý organizmus 
		for (int i = 0; i < seznamOrganismu.Count; i++)
		{
			Organismus org = seznamOrganismu[i];
			
			GD.Print($"Organismus #{i} na pozici [{org.X}, {org.Y}]:");
			GD.Print($"  -> Energie: {org.Energie:F1}");
			GD.Print($"  -> Spotřeba metabolismu: {org.MiraMetabolismu:F2}");
			GD.Print($"  -> Věk: {org.Vek}/{org.GenMaxVek} | Hmotnost: {org.Hmotnost:F1}");
		}
		
		GD.Print("--------------------------------------------------");
			
	}

}
