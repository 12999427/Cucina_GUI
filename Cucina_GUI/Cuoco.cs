using System.Threading;
using System.Threading.Tasks;

namespace Cucina_GUI
{
    class Cuoco
    {
        public int Id { get; }
        private int tempoPreparazione;
        private Cucina cucina;

        public Cuoco(int id, int tempoPreparazione, Cucina cucina)
        {
            Id = id;
            this.tempoPreparazione = tempoPreparazione;
            this.cucina = cucina;
        }

        public async Task<int> LavoraAsync()
        {
            cucina.NotificaInizioRichiesta(this);
            await RichiediPiano();
            cucina.NotificaFineRichiesta(this);

            var taskProgress = cucina.AvviaProgresso(tempoPreparazione);
            await PreparaPiatto();
            await taskProgress;

            RilasciaPiano();
            return Id;
        }

        private async Task RichiediPiano()
        {
            await Task.Delay(Random.Shared.Next(0, 500));
            cucina.Stampa($"Cuoco {Id} richiede il piano...");
            await cucina.PianoCottura.WaitAsync();
            cucina.Stampa($"Cuoco {Id} ha ottenuto il piano.");
        }

        private async Task PreparaPiatto()
        {
            cucina.Stampa($"Cuoco {Id} prepara il piatto ({tempoPreparazione} ms)");
            await Task.Delay(tempoPreparazione);
            cucina.Stampa($"Cuoco {Id} ha finito il piatto");
        }

        private void RilasciaPiano()
        {
            cucina.PianoCottura.Release();
            cucina.Stampa($"Cuoco {Id} rilascia il piano\n");
        }
    }
}
