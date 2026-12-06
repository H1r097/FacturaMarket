using System.Configuration;

namespace Datos.BD
{
    public partial class MinisuperDBDataContext
    {
        private static string ObtenerCadenaConexion()
        {
            ConnectionStringSettings configuracion = ConfigurationManager.ConnectionStrings["MinisuperDB"];
            if (configuracion != null && !string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                return configuracion.ConnectionString;
            }

            return global::Datos.Properties.Settings.Default.MinisuperDBConnectionString;
        }

        public static MinisuperDBDataContext Crear()
        {
            return new MinisuperDBDataContext(ObtenerCadenaConexion());
        }
    }
}
