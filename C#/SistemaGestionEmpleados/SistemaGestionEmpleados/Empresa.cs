using System.Collections.Generic;
using System.Linq;

namespace SistemaGestionEmpleados
{
    public class Departamento
    {
        public string Nombre { get; set; }
        public List<Empleado> Empleados { get; set; }

        public Departamento(string nombre)
        {
            Nombre = nombre;
            Empleados = new List<Empleado>();
        }
    }

    public class Empresa
    {
        public List<Empleado> Empleados { get; set; }
        public List<Departamento> Departamentos { get; set; }

        public Empresa()
        {
            Empleados = new List<Empleado>();
            Departamentos = new List<Departamento>();
        }

        public void AgregarEmpleado(Empleado empleado, string nombreDepartamento)
        {
            Empleados.Add(empleado);
            var depto = Departamentos.FirstOrDefault(d => d.Nombre == nombreDepartamento);
            if (depto == null)
            {
                depto = new Departamento(nombreDepartamento);
                Departamentos.Add(depto);
            }
            depto.Empleados.Add(empleado);
        }

        public decimal CalcularTotalSalarios()
        {
            return Empleados.Sum(e => e.CalcularSalario());
        }

        public string GenerarReporte()
        {
            var reporte = "--- Reporte de Empleados ---\n";
            foreach (var emp in Empleados)
            {
                reporte += $"ID: {emp.ID}, Nombre: {emp.Nombre}, Salario: {emp.CalcularSalario()}\n";
            }
            reporte += $"Total Salarios: {CalcularTotalSalarios()}\n";
            return reporte;
        }
    }
}