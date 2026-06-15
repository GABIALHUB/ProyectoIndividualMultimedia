
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient; // Si usas .NET 10 y te da warnings, puedes cambiarlo por Microsoft.Data.SqlClient

namespace FILTROSua
{
    public partial class Form1 : Form
    {
        // Cadena de conexión corregida y validada para tu entorno local
        private string connectionString = @"Server=laptop-m1nfrjkl\sqlexpress;Database=ProcesamientoImagenesDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        // Evento para cargar la imagen original del disco duro
        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imágenes (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBoxOriginal.Image = new Bitmap(openFileDialog.FileName);
                pictureBoxFiltrada.Image = null; // Limpiar el resultado anterior si existiera
            }
        }

        // Procesamiento matemático de suavizado mediante matriz de convolución de 3x3
        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            if (pictureBoxOriginal.Image == null)
            {
                MessageBox.Show("Por favor, cargue una imagen antes de aplicar el filtro.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bitmap bmpOriginal = new Bitmap(pictureBoxOriginal.Image);
            Bitmap bmpFiltrado = new Bitmap(bmpOriginal.Width, bmpOriginal.Height);

            // Los límites evitan desbordamientos de memoria en los bordes periféricos de la imagen
            for (int x = 1; x < bmpOriginal.Width - 1; x++)
            {
                for (int y = 1; y < bmpOriginal.Height - 1; y++)
                {
                    int sumaR = 0, sumaG = 0, sumaB = 0;

                    // Ventana móvil de 3x3 píxeles vecinos
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color pixelVecino = bmpOriginal.GetPixel(x + i, y + j);
                            sumaR += pixelVecino.R;
                            sumaG += pixelVecino.G;
                            sumaB += pixelVecino.B;
                        }
                    }

                    // Se calcula el promedio dividiendo entre la densidad de la ventana (9)
                    int promedioR = sumaR / 9;
                    int promedioG = sumaG / 9;
                    int promedioB = sumaB / 9;

                    bmpFiltrado.SetPixel(x, y, Color.FromArgb(promedioR, promedioG, promedioB));
                }
            }

            pictureBoxFiltrada.Image = bmpFiltrado;
            MessageBox.Show("Filtro de suavizado aplicado con éxito.", "Proceso Terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Conversión y almacenamiento en el SGBD como flujo de bytes binarios
        private void btnGuardarBD_Click(object sender, EventArgs e)
        {
            if (pictureBoxFiltrada.Image == null)
            {
                MessageBox.Show("No hay ninguna imagen filtrada para guardar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                byte[] imagenBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    // Guardamos el mapa de bits en el flujo de memoria como formato PNG estándar
                    pictureBoxFiltrada.Image.Save(ms, ImageFormat.Png);
                    imagenBytes = ms.ToArray();
                }

                using (SqlConnection conexion = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO ImagenesFiltradas (Nombre, ImagenBinaria) VALUES (@Nombre, @ImagenBinaria)";

                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", "Imagen_Suavizada_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                        comando.Parameters.AddWithValue("@ImagenBinaria", imagenBytes);

                        conexion.Open();
                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("La imagen con el filtro se guardó correctamente en SQL Server.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de comunicación con el SGBD: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}