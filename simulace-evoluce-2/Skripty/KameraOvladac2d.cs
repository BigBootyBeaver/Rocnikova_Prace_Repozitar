using Godot;
using System;

/// <summary>
/// Část následujícího kódu byla vytvořena s pomocí gnerativní umělé inteligence. Zároveň byly přidány autorské úpravy. 
/// Všechen kód vygenerovaný umělou inteligencí byl zkontrolován.
/// </summary>
public partial class KameraOvladac2d : Camera2D
{
	// nastavení citlivosti a limitů zoomu
	private float rychlostZoomu = 0.1f;
	private float minZoom = 0.3f; 
	private float maxZoom = 4.0f; 
	private int stredSirky = Nastaveni.SirkaSveta * Nastaveni.VelikostPolicka / 2;
	private int stredVysky = Nastaveni.VyskaSveta * Nastaveni.VelikostPolicka / 2;
	private bool tahneMysi = false;

	public override void _Ready() 
	{
		Position = new Vector2(stredSirky, stredVysky);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// zoomování kolečkem
		if (@event is InputEventMouseButton mouseButton)
		
		{
			if (mouseButton.ButtonIndex == MouseButton.WheelUp && mouseButton.Pressed)
			{
				ZmenZoom(1.0f + rychlostZoomu);
			}
			else if (mouseButton.ButtonIndex == MouseButton.WheelDown && mouseButton.Pressed)
			{
				ZmenZoom(1.0f - rychlostZoomu);
			}
			//start/konec tažení (levé nebo prostřední tlačítko myši)
			else if (mouseButton.ButtonIndex == MouseButton.Left || mouseButton.ButtonIndex == MouseButton.Middle)
			{
				tahneMysi = mouseButton.Pressed;
			}
		}

		// posune kamer při pohybu myší
		if (@event is InputEventMouseMotion mouseMotion && tahneMysi)
		{
			// pohyb myši je vydělen aktuálním zoomem, aby se obraz nepohyboval různou rychlostí při posunování
			Position -= mouseMotion.Relative / Zoom;
		}
	}

	private void ZmenZoom(float nasobitel)
	{
		float novyZoom = Math.Clamp(Zoom.X * nasobitel, minZoom, maxZoom);
		Zoom = new Vector2(novyZoom, novyZoom);
		GetParent<Node2D>()?.QueueRedraw(); // <- tohle se zbavuje divnýho efektu při oddalování kamery
	}
}
