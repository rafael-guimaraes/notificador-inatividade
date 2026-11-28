using System.Net;
using System.Net.Mail;

namespace NotificadorInatividade
{
    internal class EnviadorEmail
    {
        private string email;
        private string senhaApp;

        public EnviadorEmail(string email, string senhaApp)
        {
            this.email = email;
            this.senhaApp = senhaApp;
        }

        public void Enviar(string assunto, string corpo)
        {
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.EnableSsl = true;
            smtpClient.Timeout = 15000;
            smtpClient.Credentials = new NetworkCredential(email, senhaApp);

            MailMessage mensagem = new MailMessage();
            mensagem.From = new MailAddress(email);
            mensagem.Subject = assunto + " - " + DateTime.Now.ToString();
            mensagem.Body = corpo;
            mensagem.To.Add(new MailAddress(email));

            smtpClient.Send(mensagem);
        }
    }
}
