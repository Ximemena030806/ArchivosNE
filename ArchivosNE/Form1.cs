using System.IO;

namespace ArchivosNE
{
    public partial class Form1 : Form
    {
        string ruta = "datos.txt";
        string rutaTXT = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Id", "Id");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Calificacion", "Calificación");

            if (File.Exists(ruta))
                CargarTXT(ruta);
        }
        private void CargarTXT(string rutaArchivo)
        {
            dataGridView1.Rows.Clear();

            string[] lineas = File.ReadAllLines(rutaArchivo);

            foreach (string linea in lineas)
            {
                // Separar el texto manualmente
                string[] partes = linea.Split(' ');

                string id = partes[1];
                string nombre = partes[3];
                string calificacion = partes[5];

                dataGridView1.Rows.Add(id, nombre, calificacion);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtNombre.Text == "" || txtCalificacion.Text == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            dataGridView1.Rows.Add(
                txtId.Text,
                txtNombre.Text,
                txtCalificacion.Text
            );

            txtId.Clear();
            txtNombre.Clear();
            txtCalificacion.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            StreamWriter archivo = new StreamWriter(ruta);

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (!fila.IsNewRow)
                {
                    string linea =
                        "Id: " + fila.Cells[0].Value +
                        " Nombre: " + fila.Cells[1].Value +
                        " Calificación: " + fila.Cells[2].Value;

                    archivo.WriteLine(linea);
                }
            }

            archivo.Close();

            MessageBox.Show("Archivo guardado");
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Archivos TXT (*.txt)|*.txt";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                ruta = abrir.FileName;
                CargarTXT(ruta);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo TXT (*.txt)|*.txt";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                ruta = guardar.FileName;
                File.WriteAllText(ruta, "");

                MessageBox.Show("Archivo creado correctamente");
            }
        }
    }
}
