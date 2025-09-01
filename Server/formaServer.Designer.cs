namespace Server
{
    partial class formaServer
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
            btnStart = new Button();
            btnStop = new Button();
            btnPokreniIgru = new Button();
            btnSacuvajIgru = new Button();
            lblBroj1 = new Label();
            lblBroj2 = new Label();
            lblBroj3 = new Label();
            lblBroj4 = new Label();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Segoe UI", 20F);
            btnStart.Location = new Point(176, 87);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(125, 52);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Font = new Font("Segoe UI", 20F);
            btnStop.Location = new Point(385, 87);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(125, 52);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnPokreniIgru
            // 
            btnPokreniIgru.Font = new Font("Segoe UI", 20F);
            btnPokreniIgru.Location = new Point(231, 263);
            btnPokreniIgru.Name = "btnPokreniIgru";
            btnPokreniIgru.Size = new Size(198, 52);
            btnPokreniIgru.TabIndex = 2;
            btnPokreniIgru.Text = "Pokreni igru";
            btnPokreniIgru.UseVisualStyleBackColor = true;
            btnPokreniIgru.Click += btnPokreniIgru_Click;
            // 
            // btnSacuvajIgru
            // 
            btnSacuvajIgru.Font = new Font("Segoe UI", 20F);
            btnSacuvajIgru.Location = new Point(202, 338);
            btnSacuvajIgru.Name = "btnSacuvajIgru";
            btnSacuvajIgru.Size = new Size(264, 52);
            btnSacuvajIgru.TabIndex = 3;
            btnSacuvajIgru.Text = "Sacuvaj igru";
            btnSacuvajIgru.UseVisualStyleBackColor = true;
            // 
            // lblBroj1
            // 
            lblBroj1.AutoSize = true;
            lblBroj1.Font = new Font("Segoe UI", 30F);
            lblBroj1.Location = new Point(176, 172);
            lblBroj1.Name = "lblBroj1";
            lblBroj1.Size = new Size(0, 54);
            lblBroj1.TabIndex = 4;
            // 
            // lblBroj2
            // 
            lblBroj2.AutoSize = true;
            lblBroj2.Font = new Font("Segoe UI", 30F);
            lblBroj2.Location = new Point(275, 172);
            lblBroj2.Name = "lblBroj2";
            lblBroj2.Size = new Size(0, 54);
            lblBroj2.TabIndex = 5;
            // 
            // lblBroj3
            // 
            lblBroj3.AutoSize = true;
            lblBroj3.Font = new Font("Segoe UI", 30F);
            lblBroj3.Location = new Point(368, 172);
            lblBroj3.Name = "lblBroj3";
            lblBroj3.Size = new Size(0, 54);
            lblBroj3.TabIndex = 6;
            // 
            // lblBroj4
            // 
            lblBroj4.AutoSize = true;
            lblBroj4.Font = new Font("Segoe UI", 30F);
            lblBroj4.Location = new Point(448, 172);
            lblBroj4.Name = "lblBroj4";
            lblBroj4.Size = new Size(0, 54);
            lblBroj4.TabIndex = 7;
            // 
            // formaServer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblBroj4);
            Controls.Add(lblBroj3);
            Controls.Add(lblBroj2);
            Controls.Add(lblBroj1);
            Controls.Add(btnSacuvajIgru);
            Controls.Add(btnPokreniIgru);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Name = "formaServer";
            Text = "formaServer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnStop;
        private Button btnPokreniIgru;
        private Button btnSacuvajIgru;
        private Label lblBroj1;
        private Label lblBroj2;
        private Label lblBroj3;
        private Label lblBroj4;
    }
}