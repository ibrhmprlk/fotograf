namespace FotoğrafRandevuSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Turquoise;
            button1.ForeColor = SystemColors.ControlLightLight;
            button1.Location = new Point(120, 114);
            button1.Name = "button1";
            button1.Size = new Size(169, 70);
            button1.TabIndex = 0;
            button1.Text = "Fotoğrafcı İşlemleri";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Turquoise;
            button2.ForeColor = SystemColors.ControlLightLight;
            button2.Location = new Point(309, 114);
            button2.Name = "button2";
            button2.Size = new Size(169, 70);
            button2.TabIndex = 1;
            button2.Text = "Müşteri İşlemleri";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Turquoise;
            button3.ForeColor = SystemColors.ControlLightLight;
            button3.Location = new Point(120, 190);
            button3.Name = "button3";
            button3.Size = new Size(169, 70);
            button3.TabIndex = 2;
            button3.Text = "Randevu Oluşturma";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Turquoise;
            button4.ForeColor = SystemColors.ControlLightLight;
            button4.Location = new Point(309, 190);
            button4.Name = "button4";
            button4.Size = new Size(169, 70);
            button4.TabIndex = 3;
            button4.Text = "Randevu Onaylama ve Reddetme İşlemleri";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Turquoise;
            button5.ForeColor = SystemColors.ControlLightLight;
            button5.Location = new Point(120, 266);
            button5.Name = "button5";
            button5.Size = new Size(169, 70);
            button5.TabIndex = 4;
            button5.Text = "Kullanıcı İşlemleri";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Turquoise;
            button6.ForeColor = SystemColors.ControlLightLight;
            button6.Location = new Point(500, 12);
            button6.Name = "button6";
            button6.Size = new Size(118, 60);
            button6.TabIndex = 12;
            button6.Text = "Uygulamayı Kapat";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click_1;
            // 
            // button7
            // 
            button7.BackColor = Color.Turquoise;
            button7.ForeColor = SystemColors.ControlLightLight;
            button7.Location = new Point(214, 342);
            button7.Name = "button7";
            button7.Size = new Size(169, 70);
            button7.TabIndex = 13;
            button7.Text = "Ayarlar";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click_1;
            // 
            // button8
            // 
            button8.BackColor = Color.Turquoise;
            button8.ForeColor = SystemColors.ControlLightLight;
            button8.Location = new Point(309, 266);
            button8.Name = "button8";
            button8.Size = new Size(169, 70);
            button8.TabIndex = 14;
            button8.Text = "İletişim Bölümü";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(631, 466);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ana Menü";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
    }
}
