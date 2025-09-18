using System;
using SistemaGestionEmpleados;

class Program
{
    static void Main()
    {
        Empresa empresa = new Empresa();

        var emp1 = new EmpleadoTiempoCompleto("Ana", 1, 2000);
        var emp2 = new EmpleadoMedioTiempo("Luis", 2, 1500);
        var gerente = new Gerente("Marta", 3, 3000);
        gerente.Subordinados.Add(emp1);
        gerente.Subordinados.Add(emp2);

        empresa.AgregarEmpleado(emp1, "Ventas");
        empresa.AgregarEmpleado(emp2, "Soporte");
        empresa.AgregarEmpleado(gerente, "Dirección");

        Console.WriteLine(empresa.GenerarReporte());
    }
}