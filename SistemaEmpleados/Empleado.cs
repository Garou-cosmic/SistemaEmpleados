namespace SistemaEmpleados
{
    public class Empleado
    {
        public const char MASCULINO = 'M';
        public const char FEMENINO = 'F';

        private string nombre;
        private string apellido;
        private char sexo;
        private Fecha fechaNacimiento;
        private Fecha fechaIngreso;
        private decimal salarioBasico;

        public Empleado(string pNombre, string pApellido, char pSexo,
                       Fecha pFechaNacimiento, Fecha pFechaIngreso,
                       decimal pSalarioBasico)
        {
            nombre = pNombre;
            apellido = pApellido;
            sexo = pSexo;
            fechaNacimiento = pFechaNacimiento;
            fechaIngreso = pFechaIngreso;
            salarioBasico = pSalarioBasico;
        } 

        public string GetNombre()
        {
            return nombre;
        }

        public string GetApellido()
        {
            return apellido;
        }

        public char GetSexo()
        {
            return sexo;
        }

        public Fecha GetFechaNacimiento()
        {
            return fechaNacimiento;
        }

        public Fecha GetFechaIngreso()
        {
            return fechaIngreso;
        }

        public decimal GetSalarioBasico()
        {
            return salarioBasico;
        }

        public void SetNombre(string nuevoNombre)
        {
            nombre = nuevoNombre;
        }

        public void SetApellido(string nuevoApellido)
        {
            apellido = nuevoApellido;
        }

        public void SetSexo(char nuevoSexo)
        {
            sexo = nuevoSexo;
        }

        public void SetFechaNacimiento(Fecha nuevaFecha)
        {
            fechaNacimiento = nuevaFecha;
        }

        public void SetFechaIngreso(Fecha nuevaFecha)
        {
            fechaIngreso = nuevaFecha;
        }

        public void SetSalarioBasico(decimal nuevoSalario)
        {
            salarioBasico = nuevoSalario;
        }

        public int CalcularEdad(Fecha fechaActual)
        {
            return fechaNacimiento.CalcularDiferenciaEnAnios(fechaActual);
        }

        public int CalcularAntiguedad(Fecha fechaActual)
        {
            return fechaIngreso.CalcularDiferenciaEnAnios(fechaActual);
        }

        public decimal CalcularPrestaciones(Fecha fechaActual)
        {
            int antiguedad = CalcularAntiguedad(fechaActual);

            return (antiguedad * salarioBasico) / 12;
        }
    }
}
