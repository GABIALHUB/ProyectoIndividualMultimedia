namespace Ejercicio5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            comboBox1 = new ComboBox();
            btnGuardar = new Button();
            btnProcesar = new Button();
            labelResultado = new Label();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(422, 281);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // pictureBox2
            // 
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(440, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(422, 281);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Agua", "Tierra", "Vegetacion" });
            comboBox1.Location = new Point(15, 344);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(150, 28);
            comboBox1.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(171, 344);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(143, 29);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnProcesar
            // 
            btnProcesar.Location = new Point(320, 344);
            btnProcesar.Name = "btnProcesar";
            btnProcesar.Size = new Size(154, 29);
            btnProcesar.TabIndex = 4;
            btnProcesar.Text = "DETECTAR";
            btnProcesar.UseVisualStyleBackColor = true;
            btnProcesar.Click += btnProcesar_Click;
            // 
            // labelResultado
            // 
            labelResultado.AutoSize = true;
            labelResultado.Location = new Point(15, 310);
            labelResultado.Name = "labelResultado";
            labelResultado.Size = new Size(68, 20);
            labelResultado.TabIndex = 5;
            labelResultado.Text = "RGB: -,-,-";
            labelResultado.Click += labelResultado_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(487, 344);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(174, 29);
            btnCargar.TabIndex = 6;
            btnCargar.Text = "CARGAR IMAGEN";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 391);
            Controls.Add(btnCargar);
            Controls.Add(labelResultado);
            Controls.Add(btnProcesar);
            Controls.Add(btnGuardar);
            Controls.Add(comboBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Detector de Texturas";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnProcesar;
        private System.Windows.Forms.Label labelResultado;
        private System.Windows.Forms.Button btnCargar;
    }
}