/* Sistema de liquidacion de sueldo para tecno tuc
Una empresa de desarrollo de sofware necesita un sistema interno, lo necesitan en consola para automatizar el calculo
y la liquidacion de sueldos mensuales de su equipo la empresa cuenta con diferentes tipos de contratos
y cada uno calcular su salario de forma distinta compartiendo algunos datos base. El sistema debe cumplir con las siguientes reglas del negocio
 1. datos generales, todos los empleados tienen un legajo unico,nombre, y un sueldo basico. el legajo es una credencial unica que se
asigna en el momento de la contratacion y no debe modificarse jamas desde fuera del sistema
 2. tipos de empleado:
  . desarrolador de planta, resibe su sueldo base de forma fija, sin embargo para motibar el equipo se le asigna un bono por 
    objetivos cumplidos
  . diseñador freelance no tiene un horario fijo. Su sueldo base actua como el pago por hora
 3. el sistema de liquidacion:
  . La empresa debe registrar a todos los empleados en una unica lista
  . El sistema debe generar un reporte de pago, este reporte debe mostrar a los empleados con su respectivo sueldo
  . el sistema debe mostrar de forma automatica el gasto total de todos los sueldos
 */


internal class Program
{
    static void Main()
    {
        SistemaLiquidacion sistema = new SistemaLiquidacion();
        while (true){
        
            Console.WriteLine("================================");
            Console.WriteLine("Sistema de liquidacion de sueldos");
            Console.WriteLine("1. Registrar Desarrollador de planta");
            Console.WriteLine("2. Registrar Diseñador freelance");
            Console.WriteLine("3. Cargar objetivos");
            Console.WriteLine("4. cargar horas trabajadas");
            Console.WriteLine("5. Mostrar empleados registrados");
            Console.WriteLine("6. Generar reporte de pago");
            Console.WriteLine("7. Mostrar gastos totales");
            Console.WriteLine("8. Salir");
            Console.WriteLine("================================");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion) {

                case 1:
                    Console.WriteLine("ingrese el nombre del desarrollador:");
                    string nombreDesarrollador = Console.ReadLine();
                    Console.WriteLine("ingrese el sueldo base del desarrollador:");
                    int sueldoBaseDesarrollador = int.Parse(Console.ReadLine());

                    DesarrolladorDePlanta desarrolladorDePlanta1 = new DesarrolladorDePlanta(nombreDesarrollador, sueldoBaseDesarrollador, "", 0);
                    sistema.AgregarEmpleado(desarrolladorDePlanta1);
                    break;
                case 2:
                    Console.WriteLine("ingrese el nombre del diseñador:");
                    string nombreDiseñador = Console.ReadLine();
                    Console.WriteLine("ingrese el sueldo base del diseñador:");
                    int sueldoBaseDiseñador = int.Parse(Console.ReadLine());

                    DiseñadorFreelance diseñadorFreelance1 = new DiseñadorFreelance(nombreDiseñador, sueldoBaseDiseñador, 0);

                    sistema.AgregarEmpleado(diseñadorFreelance1);
                    break;
                case 3:
                break; 
                case 4: 
                break; 
                case 5:  
                break;
                case 6:
                break; 
                case 7:
                break; 
                case 8:
                return;
            }
        }
    }
}