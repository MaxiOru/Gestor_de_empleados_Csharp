using System.Collections.Generic;

namespace SistemaGestionEmpleados
{
    public abstract class Empleado : ICalculable
    {
        public string Nombre { get; set; }
        public int ID { get; set; }
        public decimal SalarioBase { get; set; }

        public Empleado(string nombre, int id, decimal salarioBase)
        {
            Nombre = nombre;
            ID = id;
            SalarioBase = salarioBase;
        }

        public abstract decimal CalcularSalario();
    }
}