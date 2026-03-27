using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System;

namespace proyectf.Clases
{
    // Clase interna (solo accesible dentro del ensamblado) que maneja la conexión a la base de datos.
    internal class CConexion
    {
        // Crea una conexión MySQL.
        MySqlConnection conex = new MySqlConnection();

        // Declaración de variables estáticas con los parámetros necesarios para conectarse a la base de datos.
        static string servidor = "localhost";              // Dirección del servidor de la base de datos.
        static string bd = "bitacora_viajes";              // Nombre de la base de datos.
        static string usuario = "root";                    // Usuario para acceder a la base de datos.
        static string password = "Antony";                 // Contraseña del usuario.
        static string puerto = "3306";                     // Puerto de conexión del servidor MySQL.

       
        string cadenaConexion = "server=" + servidor + ";" +
                                "port=" + puerto + ";" +
                                "user id=" + usuario + ";" +
                                "password=" + password + ";" +
                                "database=" + bd + ";";

        // Método que establece y devuelve la conexión a la base de datos.
        public MySqlConnection establecerConexion()
        {
            try
            {
                // Asigna la cadena de conexión a la instancia de conexión.
                conex.ConnectionString = cadenaConexion;
                // Intenta abrir la conexión.
                conex.Open();
                // Muestra un mensaje indicando que la conexión fue exitosa.
                MessageBox.Show("Se conectó la Base de Datos correctamente.");
            }
            catch (Exception ex)
            {
                // En caso de error, muestra un mensaje con la descripción del error.
                MessageBox.Show("No se conectó la Base de Datos. ERROR: " + ex.ToString());
            }
            // Devuelve la conexión (abierta o fallida según el resultado del try/catch).
            return conex;
        }

        // Método para cerrar la conexión a la base de datos.
        public void cerrarConexion()
        {
            // Cierra la conexión abierta.
            conex.Close();
        }
    }
}


