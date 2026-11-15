using Godot;
using System;

public partial class KameraOvladac2d : Camera2D
{
	// nastavení citlivosti a limitů zoomu
	private float rychlostZoomu = 0.1f;
	private float minZoom = 0.3f; // Maximální oddálení
	private float maxZoom = 4.0f; // Maximální přiblížení

	private bool tahneMysi = false;

	public override void _Ready() //MUSÍM TO UDĚLAT DYNAMICKÉ, TEĎ TO JE JEN JEDNA HODNOTA
	{
		// Na začátku kameru vycentrujeme na střed mřížky (50 políček * 14 px = 700 px -> střed je 350, 350) 
		Position = new Vector2(350, 350);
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

		// posun kamer při pohybu myší
		if (@event is InputEventMouseMotion mouseMotion && tahneMysi)
		{
			// Pohyb myši musíme vydělit aktuálním zoomem, aby mapa "neujížděla" jinou rychlostí než kurzor
			Position -= mouseMotion.Relative / Zoom;
		}
	}

	private void ZmenZoom(float nasobitel)
	{
		float novyZoom = Math.Clamp(Zoom.X * nasobitel, minZoom, maxZoom);
		Zoom = new Vector2(novyZoom, novyZoom);
	}
}
