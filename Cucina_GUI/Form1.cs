namespace Cucina_GUI
{
    public partial class Form1 : Form
    {
        private Cucina cucina;
        private Cuoco[] cuochi;

        public Form1()
        {
            InitializeComponent();

            cucina = new Cucina(
                StampaMessaggioLog,
                IniziaAnimazioneRichiesta,
                TerminaAnimazioneRichiesta,
                AvanzaProgressBarAsync,
                AggiornaElenchi
            );

            cuochi = new Cuoco[]
            {
                new Cuoco(1, 1500, cucina),
                new Cuoco(2, 3000, cucina),
                new Cuoco(3, 1000, cucina),
                new Cuoco(4, 2500, cucina)
            };
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await cucina.EseguiInsiemeDiPiatti(cuochi);
        }

        private void StampaMessaggioLog(object? sender, string msg)
        {
            lst_Logs.Items.Add(msg);
        }

        private void IniziaAnimazioneRichiesta(object? sender, EventArgs e)
        {
            prg_Attuale.Value = 50;
        }

        private void TerminaAnimazioneRichiesta(object? sender, EventArgs e)
        {
            prg_Attuale.Value = 0;
        }

        private async Task AvanzaProgressBarAsync(int durataMs)
        {
            prg_Attuale.Value = 0;
            prg_Attuale.Maximum = durataMs;

            int step = 50;
            for (int t = 0; t < durataMs; t += step)
            {
                await Task.Delay(step);
                prg_Attuale.Value = Math.Min(t, durataMs);
            }

            prg_Attuale.Value = durataMs;
        }

        private void AggiornaElenchi(int[] attesa, int attuale, int[] finiti)
        {
            lbl_Attuale.Text = $"Cuoco {attuale}";

            lst_DaFare.Items.Clear();
            foreach (var i in attesa)
                lst_DaFare.Items.Add($"Cuoco {i}");

            lst_Completati.Items.Clear();
            foreach (var i in finiti)
                lst_Completati.Items.Add($"Cuoco {i}");
        }
    }
}
