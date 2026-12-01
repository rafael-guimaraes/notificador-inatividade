namespace NotificadorInatividade
{
    internal class RegistroLog
    {
        private readonly object trava = new object();

        public string Caminho { get; private set; }

        public RegistroLog(string caminho)
        {
            Caminho = caminho;
        }

        public void Registrar(string mensagem)
        {
            string linha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " - " + mensagem + Environment.NewLine;

            try
            {
                lock (trava)
                {
                    File.AppendAllText(Caminho, linha);
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
