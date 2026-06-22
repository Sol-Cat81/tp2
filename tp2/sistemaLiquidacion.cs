using System;

internal class SistemaLiquidacion{

    private List<Empleado> Empleados = new List<Empleado>();
    
    public void AgregarEmpleado(Empleado empleado) {
        Empleados.Add(empleado);
    }

    public void MostrarEmpleados(){

        Console.WriteLine("empleados registrados");

        foreach (Empleado empleado in Empleados)
        {
            Console.WriteLine($"- {empleado.nombre} (Legajo: {empleado.Legajo})");
        }
    }

}