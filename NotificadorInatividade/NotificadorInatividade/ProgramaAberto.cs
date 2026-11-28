namespace NotificadorInatividade
{
    internal class ProgramaAberto
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Titulo { get; private set; }
        public DateTime AbertoDesde { get; private set; }

        public ProgramaAberto(int id, string nome, string titulo, DateTime abertoDesde)
        {
            Id = id;
            Nome = nome;
            Titulo = titulo;
            AbertoDesde = abertoDesde;
        }

        public override string ToString()
        {
            return Nome + " (" + Titulo + ") - aberto desde " + AbertoDesde.ToString("dd/MM HH:mm:ss");
        }
    }
}
