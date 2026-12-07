using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Microsoft.Win32;

namespace Datos.BD
{
    public partial class MinisuperDBDataContext
    {
        private const string VariableServidorSql = "FACTURAMARKET_SQL_SERVER";
        private static readonly object BloqueoConexion = new object();
        private static string _cadenaConexionResuelta;

        private static string ObtenerCadenaConfigurada()
        {
            ConnectionStringSettings configuracion = ConfigurationManager.ConnectionStrings["MinisuperDB"];
            if (configuracion != null && !string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                return configuracion.ConnectionString;
            }

            return global::Datos.Properties.Settings.Default.MinisuperDBConnectionString;
        }

        private static string ObtenerCadenaConexion()
        {
            if (!string.IsNullOrWhiteSpace(_cadenaConexionResuelta))
            {
                return _cadenaConexionResuelta;
            }

            lock (BloqueoConexion)
            {
                if (!string.IsNullOrWhiteSpace(_cadenaConexionResuelta))
                {
                    return _cadenaConexionResuelta;
                }

                string cadenaBase = ObtenerCadenaConfigurada();
                string resuelta = ResolverCadenaConexionLocal(cadenaBase, out bool verificada);
                if (verificada)
                {
                    _cadenaConexionResuelta = resuelta;
                }

                return resuelta;
            }
        }

        private static string ResolverCadenaConexionLocal(string cadenaBase, out bool verificada)
        {
            verificada = false;

            if (string.IsNullOrWhiteSpace(cadenaBase))
            {
                return cadenaBase;
            }

            SqlConnectionStringBuilder builder;
            try
            {
                builder = new SqlConnectionStringBuilder(cadenaBase);
            }
            catch
            {
                return cadenaBase;
            }

            string servidorEnv = Environment.GetEnvironmentVariable(VariableServidorSql);
            if (!string.IsNullOrWhiteSpace(servidorEnv))
            {
                builder.DataSource = servidorEnv.Trim();
                verificada = true;
                return builder.ConnectionString;
            }

            string dataSourceConfigurado = (builder.DataSource ?? string.Empty).Trim();
            if (!EsServidorLocal(dataSourceConfigurado))
            {
                verificada = true;
                return builder.ConnectionString;
            }

            List<string> candidatos = ConstruirCandidatosLocales(dataSourceConfigurado);
            foreach (string candidato in candidatos)
            {
                if (ProbarConexion(builder, candidato))
                {
                    builder.DataSource = candidato;
                    verificada = true;
                    return builder.ConnectionString;
                }
            }

            return builder.ConnectionString;
        }

        private static bool EsServidorLocal(string dataSource)
        {
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                return true;
            }

            string normalizado = dataSource.Trim();
            return normalizado.Equals(".", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("(local)", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase)
                || normalizado.StartsWith(".\\", StringComparison.OrdinalIgnoreCase)
                || normalizado.StartsWith("localhost\\", StringComparison.OrdinalIgnoreCase)
                || normalizado.StartsWith("(local)\\", StringComparison.OrdinalIgnoreCase)
                || normalizado.StartsWith("(localdb)\\", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EsServidorLocalGenerico(string dataSource)
        {
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                return true;
            }

            string normalizado = dataSource.Trim();
            return normalizado.Equals(".", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("(local)", StringComparison.OrdinalIgnoreCase)
                || normalizado.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase);
        }

        private static List<string> ConstruirCandidatosLocales(string dataSourceConfigurado)
        {
            List<string> instalados = ObtenerInstanciasLocalesInstaladas();
            bool tieneInstanciaPredeterminada = ContieneInstancia(instalados, ".");
            List<string> candidatos = new List<string>();

            if (!EsServidorLocalGenerico(dataSourceConfigurado) || tieneInstanciaPredeterminada)
            {
                AgregarSiNoExiste(candidatos, dataSourceConfigurado);
            }

            foreach (string instancia in instalados)
            {
                AgregarSiNoExiste(candidatos, instancia);
            }

            AgregarSiNoExiste(candidatos, dataSourceConfigurado);
            AgregarSiNoExiste(candidatos, ".");
            AgregarSiNoExiste(candidatos, ".\\SQLEXPRESS");
            AgregarSiNoExiste(candidatos, "(localdb)\\MSSQLLocalDB");

            return candidatos;
        }

        private static List<string> ObtenerInstanciasLocalesInstaladas()
        {
            List<string> instancias = new List<string>();
            RegistryView[] vistas = { RegistryView.Registry64, RegistryView.Registry32 };

            foreach (RegistryView vista in vistas)
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, vista))
                    using (RegistryKey claveSql = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL"))
                    {
                        if (claveSql == null)
                        {
                            continue;
                        }

                        foreach (string nombreInstancia in claveSql.GetValueNames())
                        {
                            if (string.IsNullOrWhiteSpace(nombreInstancia))
                            {
                                continue;
                            }

                            string origen = nombreInstancia.Equals("MSSQLSERVER", StringComparison.OrdinalIgnoreCase)
                                ? "."
                                : ".\\" + nombreInstancia;

                            AgregarSiNoExiste(instancias, origen);
                        }
                    }
                }
                catch
                {
                    // Si el entorno restringe el acceso al registro, se usaran los candidatos locales por defecto.
                }
            }

            return instancias;
        }

        private static bool ProbarConexion(SqlConnectionStringBuilder builderBase, string dataSource)
        {
            try
            {
                SqlConnectionStringBuilder prueba = new SqlConnectionStringBuilder(builderBase.ConnectionString)
                {
                    DataSource = dataSource,
                    ConnectTimeout = 2,
                    Pooling = false
                };

                using (SqlConnection conexion = new SqlConnection(prueba.ConnectionString))
                {
                    conexion.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool ContieneInstancia(List<string> lista, string valor)
        {
            foreach (string item in lista)
            {
                if (item.Equals(valor, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static void AgregarSiNoExiste(List<string> lista, string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return;
            }

            string limpio = valor.Trim();
            if (!ContieneInstancia(lista, limpio))
            {
                lista.Add(limpio);
            }
        }

        public static MinisuperDBDataContext Crear()
        {
            return new MinisuperDBDataContext(ObtenerCadenaConexion());
        }
    }
}
