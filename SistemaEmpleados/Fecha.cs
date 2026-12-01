namespace SistemaEmpleados
{
    public class Fecha
    {
        private int dia;
        private int mes;
        private int anio;

        public Fecha(int pDia, int pMes, int pAnio)
        {
            dia = pDia;
            mes = pMes;
            anio = pAnio;
        }

        public int GetDia()
        {
            return dia;
        }

        public int GetMes()
        {
            return mes;
        }

        public int GetAnio()
        {
            return anio;
        }

        public void SetDia(int nuevoDia)
        {
            dia = nuevoDia;
        }

        public void SetMes(int nuevoMes)
        {
            mes = nuevoMes;
        }

        public void SetAnio(int nuevoAnio)
        {
            anio = nuevoAnio;
        }

        public int CalcularDiferenciaEnAnios(Fecha otraFecha)
        {
            int anios = otraFecha.GetAnio() - anio;

            bool falta = otraFecha.GetMes() < mes ||
                         (otraFecha.GetMes() == mes &&
                          otraFecha.GetDia() < dia);

            if (falta)
            {
                anios = anios - 1;
            }

            return anios;
        }

        public static Fecha Hoy()
        {
            DateTime hoy = DateTime.Today;

            return new Fecha(hoy.Day, hoy.Month, hoy.Year);
        }

        public override string ToString()
        {
            return $"{dia:00}/{mes:00}/{anio}";
        }
    }
}