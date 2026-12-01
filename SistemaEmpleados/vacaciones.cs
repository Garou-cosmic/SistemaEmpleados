using System;
using System.Windows.Forms;

namespace SistemaEmpleados
{
    public class Vacaciones
    {
        private Empleado empleado;

        public Vacaciones(Empleado pEmpleado)
        {
            empleado = pEmpleado;
        }

        public void CalcularMesesTrabajados()
        {
            Fecha fechaIngreso = empleado.GetFechaIngreso();

            DateTime ingreso = new DateTime(
                fechaIngreso.GetAnio(),
                fechaIngreso.GetMes(),
                fechaIngreso.GetDia());

            DateTime hoy = DateTime.Today;

            int meses = (hoy.Year - ingreso.Year) * 12
                      + hoy.Month - ingreso.Month;

            if (hoy.Day < ingreso.Day)
            {
                meses--;
            }
        
            MessageBox.Show(
                "Meses trabajados: " + meses,
                "Vacaciones",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}