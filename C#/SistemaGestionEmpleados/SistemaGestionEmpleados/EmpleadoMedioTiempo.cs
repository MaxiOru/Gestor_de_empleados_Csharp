namespace SistemaGestionEmpleados
{
    public class EmpleadoMedioTiempo : Empleado
    {
        public EmpleadoMedioTiempo(string nombre, int id, decimal salarioBase)
            : base(nombre, id, salarioBase) { }

        public override decimal CalcularSalario()
        {
            return SalarioBase * 0.5m;
        }
    }
}