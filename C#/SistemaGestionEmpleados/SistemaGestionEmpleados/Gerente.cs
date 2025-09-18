using System.Collections.Generic;

namespace SistemaGestionEmpleados
{
    public class Gerente : Empleado
    {
        public List<Empleado> Subordinados { get; set; }

        public Gerente(string nombre, int id, decimal salarioBase)
            : base(nombre, id, salarioBase)
        {
            Subordinados = new List<Empleado>();
        }

        public override decimal CalcularSalario()
        {
            // Ejemplo: bono por cada subordinado
            return SalarioBase + (Subordinados.Count * 100);
        }
    }
}