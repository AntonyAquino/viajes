using System;
using System.Windows.Forms;

namespace proyectf
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent(); 
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            // Carga inicial de los datos en el DataGridView al abrir el formulario
            Clases.CAlumnos objetoAlumnos = new Clases.CAlumnos();
            objetoAlumnos.mostrarAlumnos(dataGridView1);
        }

        // Botón para probar la conexión a la base de datos (PRUEBA)
        private void button5_Click(object sender, EventArgs e)
        {
            Clases.CConexion objetoConexion = new Clases.CConexion();
            objetoConexion.establecerConexion(); // Solo establece la conexión, útil para depuración
        }

        // Botón para guardar un nuevo viaje (GUARDAR)
        private void button1_Click(object sender, EventArgs e)
        {
            Clases.CAlumnos objetoAlumnos = new Clases.CAlumnos();
            objetoAlumnos.guardarViaje(textBox1, textBox2, textBox4, textBox3, textBox5); // Guarda un nuevo viaje
            objetoAlumnos.mostrarAlumnos(dataGridView1); // Refresca la tabla con los nuevos datos
        }

     
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        //  se ejecuta al hacer doble clic en una fila del DataGridView
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Clases.CAlumnos objetoAlumnos = new Clases.CAlumnos();
            // Rellena los TextBoxes con la información del viaje seleccionado
            objetoAlumnos.seleccionarAlumnos(dataGridView1, textBox1, textBox2, textBox4, textBox3, textBox5);
        }

        // Botón para editar un viaje (EDITAR)
        private void button2_Click(object sender, EventArgs e)
        {
            Clases.CAlumnos objetoAlumnos = new Clases.CAlumnos();
            objetoAlumnos.editarViaje(textBox1, textBox2, textBox4, textBox3, textBox5); // Edita el viaje
            objetoAlumnos.mostrarAlumnos(dataGridView1); // Actualiza los datos en el DATAgrid
        }

        // Botón para eliminar un viaje (Eliminar)
        private void button4_Click(object sender, EventArgs e)
        {
            Clases.CAlumnos objetoAlumnos = new Clases.CAlumnos();
            objetoAlumnos.eliminarViajePorSeleccion(dataGridView1); // Elimina el viaje seleccionado
            objetoAlumnos.mostrarAlumnos(dataGridView1); // Actualiza la tabla después de eliminar
        }
        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
