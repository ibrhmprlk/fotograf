namespace FotoğrafRandevuSistemi
{
    partial class RandevuOnaylama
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
            dataGridView1 = new DataGridView();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            textBox3 = new TextBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            button1 = new Button();
            panel1 = new Panel();
            label9 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button2 = new Button();
            panel2 = new Panel();
            button4 = new Button();
            label10 = new Label();
            label6 = new Label();
            dataGridView2 = new DataGridView();
            textBox5 = new TextBox();
            panel3 = new Panel();
            label11 = new Label();
            label7 = new Label();
            dataGridView3 = new DataGridView();
            textBox6 = new TextBox();
            panel4 = new Panel();
            button3 = new Button();
            label8 = new Label();
            checkBox3 = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(547, 188);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(99, 56);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(254, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(99, 102);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(254, 27);
            textBox2.TabIndex = 2;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(103, 149);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(96, 197);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(257, 82);
            textBox3.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(33, 292);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(153, 24);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Randevuyu Onayla";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(192, 292);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(155, 24);
            checkBox2.TabIndex = 6;
            checkBox2.Text = "Randevuyu Reddet";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.Turquoise;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(96, 336);
            button1.Name = "button1";
            button1.Size = new Size(150, 60);
            button1.TabIndex = 7;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(textBox4);
            panel1.Location = new Point(10, 91);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 276);
            panel1.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(2, 2);
            label9.Name = "label9";
            label9.Size = new Size(217, 20);
            label9.TabIndex = 29;
            label9.Text = "Fotoğrafcı Ve Müşteri Bilgileri";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(5, 48);
            label5.Name = "label5";
            label5.Size = new Size(32, 20);
            label5.TabIndex = 24;
            label5.Text = "Bul";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(41, 45);
            textBox4.MaxLength = 10;
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Fotoğrafcı Adı veya Müşteri Adı ile Arama";
            textBox4.Size = new Size(512, 27);
            textBox4.TabIndex = 25;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 60);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 17;
            label1.Text = "Fotoğrafcı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 106);
            label2.Name = "label2";
            label2.Size = new Size(58, 20);
            label2.TabIndex = 18;
            label2.Text = "Müşteri";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 154);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 19;
            label3.Text = "Tarih";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 202);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 20;
            label4.Text = "Konum";
            // 
            // button2
            // 
            button2.BackColor = Color.Turquoise;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(1037, 12);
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
            panel2.Controls.Add(button4);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(dataGridView2);
            panel2.Controls.Add(textBox5);
            panel2.Location = new Point(12, 446);
            panel2.Name = "panel2";
            panel2.Size = new Size(563, 334);
            panel2.TabIndex = 26;
            // 
            // button4
            // 
            button4.BackColor = Color.Turquoise;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.ForeColor = SystemColors.ControlLightLight;
            button4.Location = new Point(8, 269);
            button4.Name = "button4";
            button4.Size = new Size(545, 60);
            button4.TabIndex = 31;
            button4.Text = "Çıktı Al";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(1, 1);
            label10.Name = "label10";
            label10.Size = new Size(166, 20);
            label10.TabIndex = 30;
            label10.Text = "Onaylanan Randevular";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(7, 45);
            label6.Name = "label6";
            label6.Size = new Size(32, 20);
            label6.TabIndex = 24;
            label6.Text = "Bul";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(8, 75);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(547, 188);
            dataGridView2.TabIndex = 0;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(43, 42);
            textBox5.MaxLength = 10;
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Fotoğrafcı Adı veya Müşteri Adı ile Arama";
            textBox5.Size = new Size(512, 27);
            textBox5.TabIndex = 25;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(dataGridView3);
            panel3.Controls.Add(textBox6);
            panel3.Location = new Point(584, 504);
            panel3.Name = "panel3";
            panel3.Size = new Size(563, 276);
            panel3.TabIndex = 27;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label11.Location = new Point(1, 1);
            label11.Name = "label11";
            label11.Size = new Size(170, 20);
            label11.TabIndex = 30;
            label11.Text = "Reddedilen Randevular";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(7, 45);
            label7.Name = "label7";
            label7.Size = new Size(32, 20);
            label7.TabIndex = 24;
            label7.Text = "Bul";
            // 
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(8, 75);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(547, 188);
            dataGridView3.TabIndex = 0;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(43, 42);
            textBox6.MaxLength = 10;
            textBox6.Name = "textBox6";
            textBox6.PlaceholderText = "Fotoğrafcı Adı veya Müşteri Adı ile Arama";
            textBox6.Size = new Size(512, 27);
            textBox6.TabIndex = 25;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(checkBox3);
            panel4.Controls.Add(button3);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(textBox3);
            panel4.Controls.Add(textBox1);
            panel4.Controls.Add(textBox2);
            panel4.Controls.Add(dateTimePicker1);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(checkBox1);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(checkBox2);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(button1);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(584, 91);
            panel4.Name = "panel4";
            panel4.Size = new Size(563, 407);
            panel4.TabIndex = 28;
            // 
            // button3
            // 
            button3.BackColor = Color.Turquoise;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.ForeColor = SystemColors.ControlLightLight;
            button3.Location = new Point(257, 336);
            button3.Name = "button3";
            button3.Size = new Size(150, 60);
            button3.TabIndex = 30;
            button3.Text = "Temizle";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(2, 2);
            label8.Name = "label8";
            label8.Size = new Size(305, 20);
            label8.TabIndex = 29;
            label8.Text = "Randevu Onaylama Ve Reddetme İşlemleri";
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(350, 292);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(197, 24);
            checkBox3.TabIndex = 31;
            checkBox3.Text = "Randevuyu Beklemeye Al";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // RandevuOnaylama
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 792);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(button2);
            Controls.Add(panel1);
            Cursor = Cursors.Hand;
            Name = "RandevuOnaylama";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Randevu Onaylama Ve Reddetme İşlemleri";
            Load += RandevuOnaylama_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox textBox1;
        private TextBox textBox2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox3;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private Button button1;
        private Panel panel1;
        private Label label5;
        private TextBox textBox4;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button2;
        private Panel panel2;
        private Label label6;
        private DataGridView dataGridView2;
        private TextBox textBox5;
        private Panel panel3;
        private Label label7;
        private DataGridView dataGridView3;
        private TextBox textBox6;
        private Panel panel4;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Button button3;
        private Button button4;
        private CheckBox checkBox3;
    }
}