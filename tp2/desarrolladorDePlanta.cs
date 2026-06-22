using System;

internal class DesarrolladorDePlanta : Empleado
{
	public string ObjetivoCumplidos { get; set; }

	public double BonoPorObjetivo { get; set; }

	public DesarrolladorDePlanta(string nombre, int sueldoBasico, string objetivoCumplidos, double bonoPorObjetivo) : base(nombre, sueldoBasico)
	{
		this.ObjetivoCumplidos = objetivoCumplidos;
		this.BonoPorObjetivo = bonoPorObjetivo;
	}

	public override double CalcularSueldo()
	{
		return sueldoBasico + BonoPorObjetivo;
	}

}
