namespace NotificadorInatividade
{
    internal class PeriodoInatividade
    {
        public DateTime Inicio { get; private set; }
        public DateTime Fim { get; private set; }

        public TimeSpan Duracao
        {
            get { return Fim - Inicio; }
        }

        public PeriodoInatividade(DateTime inicio, DateTime fim)
        {
            Inicio = inicio;
            Fim = fim;
        }

        public override string ToString()
        {
            return Inicio.ToString("HH:mm:ss") + " até " + Fim.ToString("HH:mm:ss") + " (" + (int)Duracao.TotalSeconds + " s)";
        }
    }
}
