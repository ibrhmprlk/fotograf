namespace FotoğrafRandevuSistemi
{
    partial class RandevuOluşturma
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            buttonKaydet = new Button();
            buttonGuncelle = new Button();
            buttonSil = new Button();
            panel1 = new Panel();
            label6 = new Label();
            label5 = new Label();
            textBox3 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            panel2 = new Panel();
            label7 = new Label();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(107, 43);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(250, 28);
            comboBox1.TabIndex = 0;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(107, 77);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(250, 28);
            comboBox2.TabIndex = 1;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(107, 111);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(107, 144);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(250, 86);
            textBox1.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(7, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(550, 188);
            dataGridView1.TabIndex = 7;
            // 
            // buttonKaydet
            // 
            buttonKaydet.BackColor = Color.Turquoise;
            buttonKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonKaydet.ForeColor = SystemColors.ControlLightLight;
            buttonKaydet.Location = new Point(106, 245);
            buttonKaydet.Name = "buttonKaydet";
            buttonKaydet.Size = new Size(105, 60);
            buttonKaydet.TabIndex = 12;
            buttonKaydet.Text = "Ekle";
            buttonKaydet.UseVisualStyleBackColor = false;
            buttonKaydet.Click += buttonKaydet_Click;
            // 
            // buttonGuncelle
            // 
            buttonGuncelle.BackColor = Color.Turquoise;
            buttonGuncelle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonGuncelle.ForeColor = SystemColors.ControlLightLight;
            buttonGuncelle.Location = new Point(106, 311);
            buttonGuncelle.Name = "buttonGuncelle";
            buttonGuncelle.Size = new Size(105, 60);
            buttonGuncelle.TabIndex = 13;
            buttonGuncelle.Text = "Güncelle";
            buttonGuncelle.UseVisualStyleBackColor = false;
            buttonGuncelle.Click += buttonGuncelle_Click;
            // 
            // buttonSil
            // 
            buttonSil.BackColor = Color.Turquoise;
            buttonSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            buttonSil.ForeColor = SystemColors.ControlLightLight;
            buttonSil.Location = new Point(217, 311);
            buttonSil.Name = "buttonSil";
            buttonSil.Size = new Size(105, 60);
            buttonSil.TabIndex = 14;
            buttonSil.Text = "Sil";
            buttonSil.UseVisualStyleBackColor = false;
            buttonSil.Click += buttonSil_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(textBox3);
            panel1.Location = new Point(8, 79);
            panel1.Name = "panel1";
            panel1.Size = new Size(569, 276);
            panel1.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(2, 3);
            label6.Name = "label6";
            label6.Size = new Size(213, 20);
            label6.TabIndex = 24;
            label6.Text = "Oluşturulan Randevu Bilgileri";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(9, 48);
            label5.Name = "label5";
            label5.Size = new Size(32, 20);
            label5.TabIndex = 22;
            label5.Text = "Bul";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(45, 45);
            textBox3.MaxLength = 10;
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Fotoğrafcı Adı veya Müşteri Adı ile Arama";
            textBox3.Size = new Size(512, 27);
            textBox3.TabIndex = 23;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 47);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 16;
            label1.Text = "Fotoğrafcı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 82);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 17;
            label2.Text = "Müşteri";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 115);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 18;
            label3.Text = "Tarih";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 148);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 19;
            label4.Text = "Konum";
            // 
            // button1
            // 
            button1.BackColor = Color.Turquoise;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(217, 245);
            button1.Name = "button1";
            button1.Size = new Size(105, 60);
            button1.TabIndex = 20;
            button1.Text = "Temizle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Turquoise;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(970, 9);
            button2.Name = "button2";
            button2.Size = new Size(105, 60);
            button2.TabIndex = 21;
            button2.Text = "Kapat";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(comboBox2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(buttonKaydet);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(buttonGuncelle);
            panel2.Controls.Add(buttonSil);
            panel2.Location = new Point(583, 79);
            panel2.Name = "panel2";
            panel2.Size = new Size(381, 384);
            panel2.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(3, 3);
            label7.Name = "label7";
            label7.Size = new Size(148, 20);
            label7.TabIndex = 25;
            label7.Text = "Randevu Oluşturma";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(192, 0, 0);
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(76, 361);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 23;
            button3.Text = "Reddedildi";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 192, 0);
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(188, 361);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 24;
            button4.Text = "Onaylandı";
            button4.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 192, 192);
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(306, 361);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 25;
            button5.Text = "Beklemede";
            button5.UseVisualStyleBackColor = false;
            // 
            // RandevuOluşturma
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1089, 471);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(panel1);
            Cursor = Cursors.Hand;
            Name = "RandevuOluşturma";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Randevu Oluşturma İşlemleri";
            Load += RandevuOluşturma_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private Button buttonKaydet;
        private Button buttonGuncelle;
        private Button buttonSil;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
        private Label label5;
        private TextBox textBox3;
        private Label label6;
        private Panel panel2;
        private Label label7;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}