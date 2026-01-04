namespace FotoğrafRandevuSistemi
{
    partial class MüşteriEkle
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
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            textBox4 = new TextBox();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 72);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(541, 188);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // button4
            // 
            button4.BackColor = Color.Turquoise;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.ForeColor = SystemColors.ControlLightLight;
            button4.Location = new Point(962, 12);
            button4.Name = "button4";
            button4.Size = new Size(105, 60);
            button4.TabIndex = 12;
            button4.Text = "Kapat";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Turquoise;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.ForeColor = SystemColors.ControlLightLight;
            button3.Location = new Point(241, 210);
            button3.Name = "button3";
            button3.Size = new Size(105, 60);
            button3.TabIndex = 11;
            button3.Text = "Sil";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Turquoise;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(130, 210);
            button2.Name = "button2";
            button2.Size = new Size(105, 60);
            button2.TabIndex = 10;
            button2.Text = "Güncelle";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Turquoise;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(130, 145);
            button1.Name = "button1";
            button1.Size = new Size(105, 60);
            button1.TabIndex = 9;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(123, 76);
            textBox2.MaxLength = 10;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(223, 27);
            textBox2.TabIndex = 8;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(123, 43);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(223, 27);
            textBox1.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(123, 109);
            textBox3.MaxLength = 256;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(223, 27);
            textBox3.TabIndex = 14;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(12, 111);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 276);
            panel1.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(1, 1);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 20;
            label5.Text = "Müşteriler";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(9, 43);
            label4.Name = "label4";
            label4.Size = new Size(32, 20);
            label4.TabIndex = 14;
            label4.Text = "Bul";
            label4.Click += label4_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(43, 39);
            textBox4.MaxLength = 10;
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Müşteri Adı ile Arama";
            textBox4.Size = new Size(510, 27);
            textBox4.TabIndex = 15;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // button5
            // 
            button5.BackColor = Color.Turquoise;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = SystemColors.ControlLightLight;
            button5.Location = new Point(241, 145);
            button5.Name = "button5";
            button5.Size = new Size(105, 60);
            button5.TabIndex = 16;
            button5.Text = "Temizle";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 46);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 17;
            label1.Text = "Müşteri Adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(5, 82);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 18;
            label2.Text = "Gsm Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 116);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 19;
            label3.Text = "E-Mail";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(textBox3);
            panel2.Location = new Point(593, 111);
            panel2.Name = "panel2";
            panel2.Size = new Size(366, 276);
            panel2.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(3, 3);
            label6.Name = "label6";
            label6.Size = new Size(127, 20);
            label6.TabIndex = 21;
            label6.Text = "Müşteri İşlemleri";
            // 
            // MüşteriEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1076, 399);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button4);
            Cursor = Cursors.Hand;
            Name = "MüşteriEkle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Müşteri İşlemleri";
            Load += MüşteriEkle_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox textBox3;
        private Panel panel1;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox4;
        private Label label5;
        private Panel panel2;
        private Label label6;
    }
}