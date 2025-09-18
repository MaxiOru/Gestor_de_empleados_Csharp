namespace SistemaGestionEmpleados
{
    public class EmpleadoTiempoCompleto : Empleado
    {
        public EmpleadoTiempoCompleto(string nombre, int id, decimal salarioBase)
            : base(nombre, id, salarioBase) { }

        public override decimal CalcularSalario()
        {
            return SalarioBase;
        }
    }
}