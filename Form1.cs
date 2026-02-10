namespace Practica2
{
    public partial class Form1 : Form
    {
        int segundos = 0;
        int minutos = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void trmCronometro_Tick(object sender, EventArgs e)
        {
            segundos++;
            if (segundos == 60)
            {
                minutos++;
                segundos = 0;
            }
            lblCronometro.Text = $"{minutos:00}:{segundos:00}";
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            trmCronometro.Start();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            segundos = 0;
            minutos = 0;
            lblCronometro.Text = "00:00";
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            trmCronometro.Stop();
        }
    }
}
