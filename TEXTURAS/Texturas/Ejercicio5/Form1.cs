using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Ejercicio5
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=MapaTexturas;Integrated Security=True";
        Bitmap imagenOriginal;

        // Guardaremos las características de la textura seleccionada
        int texturaR = -1, texturaG = -1, texturaB = -1, texturaVar = -1;

        public Form1()
        {
            InitializeComponent();
            ConfigurarComboBox();
        }

        private void ConfigurarComboBox()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Cesped", "Tierra", "Cemento", "Asfalto" });
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(open.FileName);
                pictureBox1.Image = imagenOriginal;
            }
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (imagenOriginal == null) return;

            int realX = e.X * imagenOriginal.Width / pictureBox1.Width;
            int realY = e.Y * imagenOriginal.Height / pictureBox1.Height;

            if (realX >= 5 && realX < imagenOriginal.Width - 5 && realY >= 5 && realY < imagenOriginal.Height - 5)
            {
                // Analizar bloque de 10x10 alrededor del clic para extraer la textura (Firma Satelital)
                long sumR = 0, sumG = 0, sumB = 0;
                List<int> grises = new List<int>();

                for (int i = realX - 5; i < realX + 5; i++)
                {
                    for (int j = realY - 5; j < realY + 5; j++)
                    {
                        Color p = imagenOriginal.GetPixel(i, j);
                        sumR += p.R; sumG += p.G; sumB += p.B;
                        grises.Add((p.R + p.G + p.B) / 3);
                    }
                }

                texturaR = (int)(sumR / 100);
                texturaG = (int)(sumG / 100);
                texturaB = (int)(sumB / 100);

                // Calcular la variación (Rugosidad/Contraste de la textura)
                long sumaDiferencias = 0;
                int promedioGris = (texturaR + texturaG + texturaB) / 3;
                foreach (int g in grises)
                {
                    sumaDiferencias += Math.Abs(g - promedioGris);
                }
                texturaVar = (int)(sumaDiferencias / 100);

                labelResultado.Text = $"RGB: {texturaR},{texturaG},{texturaB} | Var: {texturaVar}";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1 || texturaR == -1)
            {
                MessageBox.Show("Seleccione una zona y capture una muestra en la imagen primero.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Texturas (NombreZona, R, G, B, Variacion) VALUES (@n, @r, @g, @b, @v)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@n", comboBox1.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@r", texturaR);
                cmd.Parameters.AddWithValue("@g", texturaG);
                cmd.Parameters.AddWithValue("@b", texturaB);
                cmd.Parameters.AddWithValue("@v", texturaVar);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show($"Firma de textura para '{comboBox1.SelectedItem}' guardada con éxito.");
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null) return;

            Bitmap resultado = new Bitmap(imagenOriginal.Width, imagenOriginal.Height);
            var dbTexturas = new List<(string zona, int r, int g, int b, int v)>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT NombreZona, R, G, B, Variacion FROM Texturas", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    dbTexturas.Add((dr[0].ToString(), (int)dr[1], (int)dr[2], (int)dr[3], (int)dr[4]));
                }
            }

            if (dbTexturas.Count == 0)
            {
                MessageBox.Show("La base de datos de firmas espectrales está vacía.");
                return;
            }

            // Clasificación por bloques (Ventana móvil)
            for (int x = 0; x < imagenOriginal.Width; x += 10)
            {
                for (int y = 0; y < imagenOriginal.Height; y += 10)
                {
                    int bW = (x + 10 > imagenOriginal.Width) ? imagenOriginal.Width - x : 10;
                    int bH = (y + 10 > imagenOriginal.Height) ? imagenOriginal.Height - y : 10;

                    long sR = 0, sG = 0, sB = 0;
                    List<int> grises = new List<int>();

                    for (int i = x; i < x + bW; i++)
                    {
                        for (int j = y; j < y + bH; j++)
                        {
                            Color p = imagenOriginal.GetPixel(i, j);
                            sR += p.R; sG += p.G; sB += p.B;
                            grises.Add((p.R + p.G + p.B) / 3);
                        }
                    }

                    int avgR = (int)(sR / (bW * bH));
                    int avgG = (int)(sG / (bW * bH));
                    int avgB = (int)(sB / (bW * bH));

                    long sDiv = 0;
                    int avgGris = (avgR + avgG + avgB) / 3;
                    foreach (int g in grises) { sDiv += Math.Abs(g - avgGris); }
                    int avgVar = (int)(sDiv / (bW * bH));

                    string mejorZona = "Desconocido";
                    double minDistance = 120; // Umbral de tolerancia espectral

                    foreach (var t in dbTexturas)
                    {
                        // Distancia Euclidea considerando Color (RGB) + Atributo de textura (Variación)
                        double dist = Math.Sqrt(
                            Math.Pow(avgR - t.r, 2) +
                            Math.Pow(avgG - t.g, 2) +
                            Math.Pow(avgB - t.b, 2) +
                            Math.Pow(avgVar - t.v, 2)
                        );

                        if (dist < minDistance)
                        {
                            minDistance = dist;
                            mejorZona = t.zona;
                        }
                    }

                    // Asignación de paleta de colores temáticos satelitales
                    Color colorFinal;
                    if (mejorZona == "Cesped") colorFinal = Color.FromArgb(0, 180, 0);       // Verde
                    else if (mejorZona == "Tierra") colorFinal = Color.FromArgb(139, 90, 43); // Marrón
                    else if (mejorZona == "Cemento") colorFinal = Color.FromArgb(200, 200, 200); // Gris claro
                    else if (mejorZona == "Asfalto") colorFinal = Color.FromArgb(50, 50, 50);    // Gris oscuro
                    else
                    {
                        // Si no pertenece a ninguno, se vuelve gris base (Fondo no clasificado)
                        int g = (avgR + avgG + avgB) / 3;
                        colorFinal = Color.FromArgb(g, g, g);
                    }

                    for (int i = x; i < x + bW; i++)
                    {
                        for (int j = y; j < y + bH; j++)
                        {
                            resultado.SetPixel(i, j, colorFinal);
                        }
                    }
                }
            }
            pictureBox2.Image = resultado;
            MessageBox.Show("Clasificación de cobertura de suelo finalizada.");
        }

        private void labelResultado_Click(object sender, EventArgs e)
        {
        }
    }
}