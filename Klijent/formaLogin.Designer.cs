namespace Klijent
{
    partial class formaLogin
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
            btnPrijaviSe = new Button();
            label1 = new Label();
            label2 = new Label();
            tbEmail = new TextBox();
            tbSifra = new TextBox();
            SuspendLayout();
            // 
            // btnPrijaviSe
            // 
            btnPrijaviSe.Font = new Font("Segoe UI", 15F);
            btnPrijaviSe.Location = new Point(114, 155);
            btnPrijaviSe.Name = "btnPrijaviSe";
            btnPrijaviSe.Size = new Size(131, 40);
            btnPrijaviSe.TabIndex = 0;
            btnPrijaviSe.Text = "Prijavi se";
            btnPrijaviSe.UseVisualStyleBackColor = true;
            btnPrijaviSe.Click += btnPrijaviSe_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F);
            label1.Location = new Point(62, 50);
            label1.Name = "label1";
            label1.Size = new Size(63, 28);
            label1.TabIndex = 1;
            label1.Text = "Email:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(62, 95);
            label2.Name = "label2";
            label2.Size = new Size(55, 28);
            label2.TabIndex = 2;
            label2.Text = "Sifra:";
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(151, 55);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(139, 23);
            tbEmail.TabIndex = 3;
            // 
            // tbSifra
            // 
            tbSifra.Location = new Point(151, 100);
            tbSifra.Name = "tbSifra";
            tbSifra.PasswordChar = '*';
            tbSifra.Size = new Size(139, 23);
            tbSifra.TabIndex = 4;
            // 
            // formaLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(369, 263);
            Controls.Add(tbSifra);
            Controls.Add(tbEmail);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnPrijaviSe);
            Name = "formaLogin";
            Text = "formaLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPrijaviSe;
        private Label label1;
        private Label label2;
        private TextBox tbEmail;
        private TextBox tbSifra;
    }
}