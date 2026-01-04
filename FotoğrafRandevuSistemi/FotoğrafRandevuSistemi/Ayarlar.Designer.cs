namespace FotoğrafRandevuSistemi
{
    partial class Ayarlar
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
            button1 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(137, 66);
            button1.Name = "button1";
            button1.Size = new Size(110, 60);
            button1.TabIndex = 1;
            button1.Text = "Renk Seç";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Ayarlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 191);
            Controls.Add(button1);
            Cursor = Cursors.Hand;
            Name = "Ayarlar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ayarlar";
            Load += Ayarlar_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
    }
}