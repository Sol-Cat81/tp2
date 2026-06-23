using System;

internal class DiseñadorFreelance : Empleado
{
    public double HorasTrabajadas { get; set; }

    public DiseñadorFreelance(string nombre, int sueldoBasico, double horasTrabajadas) : base(nombre, sueldoBasico)
    {
        this.HorasTrabajadas = horasTrabajadas;
        
    }

    public override double CalcularSueldo()
    {
        return HorasTrabajadas * sueldoBasico;
    }

}