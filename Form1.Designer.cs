namespace Practica2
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
            components = new System.ComponentModel.Container();
            lblCronometro = new Label();
            btnIniciar = new Button();
            btnDetener = new Button();
            btnReiniciar = new Button();
            trmCronometro = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblCronometro
            // 
            lblCronometro.AutoSize = true;
            lblCronometro.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCronometro.Location = new Point(105, 35);
            lblCronometro.Name = "lblCronometro";
            lblCronometro.Size = new Size(202, 86);
            lblCronometro.TabIndex = 0;
            lblCronometro.Text = "00:00";
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.FromArgb(0, 192, 0);
            btnIniciar.Location = new Point(48, 165);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(77, 33);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.BackColor = Color.Red;
            btnDetener.Location = new Point(131, 165);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(81, 33);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = false;
            btnDetener.Click += btnDetener_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.BackColor = Color.Yellow;
            btnReiniciar.Location = new Point(228, 165);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(79, 33);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = false;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // trmCronometro
            // 
            trmCronometro.Enabled = true;
            trmCronometro.Interval = 200;
            trmCronometro.Tick += trmCronometro_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(443, 272);
            Controls.Add(btnReiniciar);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(lblCronometro);
            Name = "Form1";
            Text = "FrmCronometro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCronometro;
        private Button btnIniciar;
        private Button btnDetener;
        private Button btnReiniciar;
        private System.Windows.Forms.Timer trmCronometro;
    }
}
