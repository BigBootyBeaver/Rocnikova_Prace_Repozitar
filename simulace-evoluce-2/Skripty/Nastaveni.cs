using Godot;
using System;


// V budoucnu přidat grafické rozhraní na možnost si s tím hrát během simulace)
public static class Nastaveni
{
	// SVĚT A VYKRESLOVÁNÍ 
	public const double IntervalKola = 0.01; // 0.1s = 10 kroků za sekundu 
	public const int PocetKolNaVypsaniStavu = 100;
	public const int SirkaSveta = 50;
	public const int VyskaSveta = 50;
	public const int VelikostPolicka = 14;
	public const double GlobalniIntenzitaSvetla = 1.8;

	
	
	// METABOLISMUS (násobí se tím výdaje na konci kola pro každý organismus)
	public const double ZakladniMetabolismus = 0.05;
	public const double DanZaFotosyntezu = 0.2;
	public const double DanZaAbsorbci = 0.5;
	public const double DanZaPohybovyAparat = 0.6;
	public const double DanZaHmotnost = 0.01;
	public const double DanZaDlouhovekost = 0.005;

	
	
	// POHYB (také platí pro všechny organismy)
	public const double ZakladniCenaPohybu = 0.1;
	public const double CenaPohybuZaHmotnost = 0.04;

	
	
	// ROZMNOŽOVÁNÍ A MUTACE (taky provšechny organismy) NĚCO Z TOHO POTOM NASTAVIT JAKO GENY
	public const double LimitHmotnostiProDeleni = 60;
	public const double MinimalniEnergieProDeleni = 40;
	public const double CenaEnergieZaDeleni = 10;
	public const double SilaMutace = 0.05; // o kolik se gen muže změnit v procentech
	public const double PravdepodobnostMutace = 0.2;
	
	
	
	//RŮST
	public const double HraniceEnergieProRust = 40; 
	public const double MaxEnergieNaRustZaKolo = 2.0; 
	 

	
	//LIMITY GENŮ (Min a Max hodnoty) 
	public const double MinFotosynteza = 0.0;
	public const double MaxFotosynteza = 3.0;

	public const double MinAbsorbce = 0.0;
	public const double MaxAbsorbce = 3.0;

	public const double MinRychlostPohybu = 0.0;
	public const double MaxRychlostPohybu = 1.0;

	public const double MinDeliciPomer = 0.1;
	public const double MaxDeliciPomer = 0.5;

	public const int MinMaxVek = 20;
	public const int MaxMaxVek = 300;
	
	
	
	// VÝCHOZÍ HODNOTY PRO PRVNÍ ORGANISMUS 
	public const double VychoziEnergie = 60.0;
	public const double VychoziHmotnost = 50.0;
	
	public const double VychoziFotosynteza = 1.4;
	public const double VychoziAbsorbce = 0.0;
	public const double VychoziRychlostPohybu = 0.1; //pravděpodobnost na provedení pohybu každé kolo (0.0 až 1.0)
	public const double VychoziDeliciPomer = 0.3;
	public const int VychoziMaxVek = 150;
	
}
