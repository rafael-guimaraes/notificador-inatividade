using System.Diagnostics;

namespace NotificadorInatividade
{
    internal class MonitorProgramas
    {
        private Dictionary<int, ProgramaAberto> programasConhecidos = new Dictionary<int, ProgramaAberto>();

        public List<ProgramaAberto> ListarProgramasAbertos()
        {
            List<ProgramaAberto> programas = new List<ProgramaAberto>();

            foreach (Process processo in Process.GetProcesses())
            {
                if (processo.MainWindowTitle == "")
                {
                    continue;
                }

                try
                {
                    programas.Add(new ProgramaAberto(processo.Id, processo.ProcessName, processo.MainWindowTitle, processo.StartTime));
                }
                catch (Exception)
                {
                }
            }

            programas.Sort((a, b) => a.AbertoDesde.CompareTo(b.AbertoDesde));
            return programas;
        }

        public void LimparHistorico()
        {
            programasConhecidos.Clear();
        }

        public List<string> VerificarMudancas()
        {
            List<string> mudancas = new List<string>();
            Dictionary<int, ProgramaAberto> programasAtuais = new Dictionary<int, ProgramaAberto>();

            foreach (ProgramaAberto programa in ListarProgramasAbertos())
            {
                programasAtuais[programa.Id] = programa;

                if (!programasConhecidos.ContainsKey(programa.Id))
                {
                    mudancas.Add("Programa aberto: " + programa.ToString());
                }
            }

            foreach (ProgramaAberto programa in programasConhecidos.Values)
            {
                if (!programasAtuais.ContainsKey(programa.Id))
                {
                    mudancas.Add("Programa fechado: " + programa.ToString());
                }
            }

            programasConhecidos = programasAtuais;
            return mudancas;
        }
    }
}
