using System;
using System.Collections.Generic;
using System.Text;

namespace tp2
{
    internal abstract class empleado
    {
        int legajo {  get; }
        string nombre { get; set;  }
        double sueldoBase {  get; set; }

        empleado(int legajo, string nombre, double sueldoBase)
        {
            this.legajo = legajo;
            this.nombre = nombre;
            this.sueldoBase = sueldoBase;
        }

        virtual abstract double calcularSueldo();


    }
}
