using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Cucina_GUI
{
    delegate Task AvanzaProgresso(int durataMs);
    delegate void AggiornamentoElenchi(int[] attesa, int attuale, int[] finiti);

    class Cucina
    {
        public SemaphoreSlim PianoCottura { get; } = new(1, 1);

        private EventHandler<string> stampa;
        private EventHandler inizioRichiesta;
        private EventHandler fineRichiesta;
        private AvanzaProgresso progresso;
        private AggiornamentoElenchi aggiornaElenchi;

        private List<int> inAttesa = new();
        private List<int> finiti = new();
        private int attuale = -1;

        public Cucina(
            EventHandler<string> stampa,
            EventHandler inizioRichiesta,
            EventHandler fineRichiesta,
            AvanzaProgresso progresso,
            AggiornamentoElenchi aggiornaElenchi)
        {
            this.stampa = stampa;
            this.inizioRichiesta = inizioRichiesta;
            this.fineRichiesta = fineRichiesta;
            this.progresso = progresso;
            this.aggiornaElenchi = aggiornaElenchi;
        }

        public async Task EseguiInsiemeDiPiatti(Cuoco[] cuochi)
        {
            foreach (var c in cuochi)
                inAttesa.Add(c.Id);

            aggiornaElenchi(inAttesa.ToArray(), attuale, finiti.ToArray());

            var tasks = new List<Task<int>>();
            foreach (var c in cuochi)
                tasks.Add(c.LavoraAsync());

            while (tasks.Count > 0)
            {
                var finito = await Task.WhenAny(tasks);
                tasks.Remove(finito);

                int id = await finito;
                finiti.Add(id);
                inAttesa.Remove(id);
                attuale = -1;

                aggiornaElenchi(inAttesa.ToArray(), attuale, finiti.ToArray());
            }

            stampa(this, "Tutti i cuochi hanno finito.");
        }

        public void NotificaInizioRichiesta(Cuoco c)
        {
            attuale = c.Id;
            inizioRichiesta?.Invoke(c, EventArgs.Empty);
            aggiornaElenchi(inAttesa.ToArray(), attuale, finiti.ToArray());
        }

        public void NotificaFineRichiesta(Cuoco c)
        {
            fineRichiesta?.Invoke(c, EventArgs.Empty);
        }

        public Task AvviaProgresso(int durata)
        {
            return progresso(durata);
        }

        public void Stampa(string msg)
        {
            stampa?.Invoke(this, msg);
        }
    }
}
