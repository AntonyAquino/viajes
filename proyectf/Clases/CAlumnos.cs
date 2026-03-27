using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace proyectf.Clases
{
    // Clase que contiene métodos CRUD para trabajar con la tabla 
    internal class CAlumnos
    {
        // Método para mostrar todos los registros de la tabla 'viajes' en un DataGridView
        public void mostrarAlumnos(DataGridView tablaAlumnos)
        {
            try
            {
                CConexion objetoConexion = new CConexion(); // conexión a la base de datos

                // Consulta en BDMSQL para obtener los datos
                string query = "SELECT lugar, descripcion, fecha, numero_viaje, costo FROM viajes";

                // Adaptador para ejecutar la consulta y llenar el DataTable
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, objetoConexion.establecerConexion());
                DataTable dt = new DataTable();
                adapter.Fill(dt); // Se llenan los datos en la tabla temporal

                // Se asignan los datos al DataGridView
                tablaAlumnos.DataSource = dt;

                objetoConexion.cerrarConexion(); // Se cierra la conexión
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se mostraron los datos de la base de datos. ERROR: " + ex.Message);
            }
        }

        // Método para guardar un nuevo registro en la tabla 'viajes'
        public void guardarViaje(TextBox lugar, TextBox descripcion, TextBox fecha, TextBox numeroViaje, TextBox costo)
        {
            try
            {
                CConexion objetoConexion = new CConexion();

                // Consulta BDMSQL con parámetros
                string query = "INSERT INTO viajes (lugar, descripcion, fecha, numero_viaje, costo) " +
                               "VALUES (@lugar, @descripcion, @fecha, @numero_viaje, @costo);";

                MySqlCommand myCommand = new MySqlCommand(query, objetoConexion.establecerConexion());

                // Validación del formato de la fecha
                if (!DateTime.TryParseExact(fecha.Text, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime fechaConvertida))
                {
                    MessageBox.Show("La fecha ingresada no es válida. Usa el formato: yyyy-MM-dd");
                    return;
                }

                // Se pasan los valores como parámetros a la consulta
                myCommand.Parameters.AddWithValue("@lugar", lugar.Text);
                myCommand.Parameters.AddWithValue("@descripcion", descripcion.Text);
                myCommand.Parameters.AddWithValue("@fecha", fechaConvertida.ToString("yyyy-MM-dd"));
                myCommand.Parameters.AddWithValue("@numero_viaje", Convert.ToInt32(numeroViaje.Text));
                myCommand.Parameters.AddWithValue("@costo", Convert.ToDouble(costo.Text));

                // Se ejecuta la consulta
                myCommand.ExecuteNonQuery();
                MessageBox.Show("Se guardó correctamente");

                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en la base de datos: " + ex.Message);
            }
        }

        // Método para cargar los datos de una fila seleccionada del DataGridView a los TextBoxes
        public void seleccionarAlumnos(DataGridView tablaAlumnos, TextBox lugar, TextBox descripcion, TextBox fecha, TextBox numeroViaje, TextBox costo)
        {
            try
            {
                // Obtiene los valores de la fila actual y los asigna a los TextBoxes
                lugar.Text = tablaAlumnos.CurrentRow.Cells[0].Value.ToString();
                descripcion.Text = tablaAlumnos.CurrentRow.Cells[1].Value.ToString();

                // Convierte y muestra la fecha en formato yyyy-MM-dd
                DateTime fechaConvertida = Convert.ToDateTime(tablaAlumnos.CurrentRow.Cells[2].Value);
                fecha.Text = fechaConvertida.ToString("yyyy-MM-dd");

                numeroViaje.Text = tablaAlumnos.CurrentRow.Cells[3].Value.ToString();
                costo.Text = tablaAlumnos.CurrentRow.Cells[4].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo seleccionar. ERROR: " + ex.Message);
            }
        }

        // Método para editar un viaje existente en la base de datos
        public void editarViaje(TextBox lugar, TextBox descripcion, TextBox fecha, TextBox numeroViaje, TextBox costo)
        {
            try
            {
                CConexion objetoConexion = new CConexion();

                // Consulta SQL de actualización
                string query = "UPDATE viajes SET lugar = @lugar, descripcion = @descripcion, fecha = @fecha, costo = @costo " +
                               "WHERE numero_viaje = @numero_viaje;";

                MySqlCommand myCommand = new MySqlCommand(query, objetoConexion.establecerConexion());

                // Validación del formato de la fecha
                if (!DateTime.TryParseExact(fecha.Text, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime fechaConvertida))
                {
                    MessageBox.Show("La fecha ingresada no es válida. Usa el formato: yyyy-MM-dd");
                    return;
                }

                // Asignación de parámetros
                myCommand.Parameters.AddWithValue("@lugar", lugar.Text);
                myCommand.Parameters.AddWithValue("@descripcion", descripcion.Text);
                myCommand.Parameters.AddWithValue("@fecha", fechaConvertida.ToString("yyyy-MM-dd"));
                myCommand.Parameters.AddWithValue("@costo", Convert.ToDouble(costo.Text));
                myCommand.Parameters.AddWithValue("@numero_viaje", Convert.ToInt32(numeroViaje.Text));

                int filasAfectadas = myCommand.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    MessageBox.Show("Registro actualizado correctamente.");
                }
                else
                {
                    MessageBox.Show("No se encontró el registro para actualizar.");
                }

                objetoConexion.cerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar en la base de datos: " + ex.Message);
            }
        }

        // Método para eliminar un viaje seleccionado desde el DataGridView
        public void eliminarViajePorSeleccion(DataGridView tablaAlumnos)
        {
            try
            {
                // Verifica si hay una fila seleccionada
                if (tablaAlumnos.SelectedRows.Count > 0)
                {
                    // Obtiene el número de viaje de la fila seleccionada
                    int numeroViaje = Convert.ToInt32(tablaAlumnos.SelectedRows[0].Cells["numero_viaje"].Value);

                    CConexion objetoConexion = new CConexion();

                    // Consulta SQL para eliminar el registro
                    string query = "DELETE FROM viajes WHERE numero_viaje = @numero_viaje";
                    MySqlCommand command = new MySqlCommand(query, objetoConexion.establecerConexion());
                    command.Parameters.AddWithValue("@numero_viaje", numeroViaje);

                    int filasAfectadas = command.ExecuteNonQuery();

                    objetoConexion.cerrarConexion();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Viaje eliminado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró el viaje.");
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona una fila completa para eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar viaje: " + ex.Message);
            }
        }
    }
}


