namespace NotificadorInatividade
{
    internal class RegistroLog
    {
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
                File.AppendAllText(Caminho, linha);
            }
            catch (Exception)
            {
            }
        }
    }
}
