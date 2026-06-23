using System;

internal abstract class Empleado
{                                            //guid genera textoalfanumerico la N elimina los guiones y substring corta el texto a 10 caracteres
	public string  Legajo { get; } = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

    public string nombre { get; set; }

	public double sueldoBasico { get; set; }

	public Empleado(string nombre, double sueldoBasico)
    {
        this.nombre = nombre;
        this.sueldoBasico = sueldoBasico;
    }

    public abstract double CalcularSueldo();


}
