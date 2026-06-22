using System;

internal class DiseñadorFreelance : Empleado
{
    public int HorasTrabajadas { get; set; }

    public DiseñadorFreelance(string nombre, int sueldoBasico, int horasTrabajadas) : base(nombre, sueldoBasico)
    {
        this.HorasTrabajadas = horasTrabajadas;
        
    }

    public override double CalcularSueldo()
    {
        return HorasTrabajadas * sueldoBasico;
    }

}