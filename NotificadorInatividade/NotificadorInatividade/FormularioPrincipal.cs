using System.Diagnostics;
using System.Media;

namespace NotificadorInatividade
{
    public partial class FormularioPrincipal : Form
    {
        private MonitorInatividade monitorInatividade = new MonitorInatividade();
        private MonitorProgramas monitorProgramas = new MonitorProgramas();
        private RegistroLog log;
        private EnviadorEmail enviadorEmail;
        private Thread threadMonitoramento;
        private bool monitorando = false;
        private bool avisoAberto = false;
        private int limiteSegundos;
        private int limiteEmailSegundos;

        public FormularioPrincipal()
        {
            InitializeComponent();
            log = new RegistroLog(Path.Combine(Application.StartupPath, "log_inatividade.txt"));
        }

        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            AtualizarListaProgramas(monitorProgramas.ListarProgramasAbertos());
        }

        private void botaoIniciar_Click(object sender, EventArgs e)
        {
            limiteSegundos = (int)numLimite.Value;
            limiteEmailSegundos = (int)numLimiteEmail.Value;

            if (txtEmail.Text != "" && txtSenha.Text != "")
            {
                enviadorEmail = new EnviadorEmail(txtEmail.Text, txtSenha.Text);
            }
            else
            {
                enviadorEmail = null;
            }

            log.Registrar("Monitoramento iniciado (aviso após " + limiteSegundos + " s, e-mail após " + limiteEmailSegundos + " s)");

            monitorProgramas.LimparHistorico();
            foreach (string mudanca in monitorProgramas.VerificarMudancas())
            {
                log.Registrar(mudanca);
            }

            monitorando = true;
            threadMonitoramento = new Thread(() => Monitorar());
            threadMonitoramento.Start();

            botaoIniciar.Enabled = false;
            botaoParar.Enabled = true;
            grupoConfiguracoes.Enabled = false;
            lblStatus.Text = "Monitorando";
            lblStatus.ForeColor = Color.Green;
        }

        private void botaoParar_Click(object sender, EventArgs e)
        {
            PararMonitoramento();
        }

        private void botaoAbrirLog_Click(object sender, EventArgs e)
        {
            if (File.Exists(log.Caminho))
            {
                Process.Start("notepad.exe", "\"" + log.Caminho + "\"");
            }
            else
            {
                MessageBox.Show("O log ainda está vazio.", "Log", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PararMonitoramento()
        {
            if (!monitorando)
            {
                return;
            }

            monitorando = false;
            threadMonitoramento.Join();
            log.Registrar("Monitoramento parado");

            botaoIniciar.Enabled = true;
            botaoParar.Enabled = false;
            grupoConfiguracoes.Enabled = true;
            lblStatus.Text = "Monitoramento parado";
            lblStatus.ForeColor = Color.Gray;
        }

        private void Monitorar()
        {
            bool inativo = false;
            bool emailEnviado = false;
            DateTime inicioInatividade = DateTime.Now;
            int contador = 0;

            while (monitorando)
            {
                int segundos = monitorInatividade.ObterSegundosInativo();

                if (!inativo && segundos >= limiteSegundos)
                {
                    inativo = true;
                    emailEnviado = false;
                    inicioInatividade = DateTime.Now.AddSeconds(-segundos);
                    log.Registrar("Inatividade detectada desde " + inicioInatividade.ToString("HH:mm:ss"));
                    BeginInvoke(new Action(() => MostrarAviso(segundos)));
                }
                else if (inativo && segundos < limiteSegundos)
                {
                    inativo = false;
                    PeriodoInatividade periodo = new PeriodoInatividade(inicioInatividade, DateTime.Now.AddSeconds(-segundos));
                    log.Registrar("Fim da inatividade: " + periodo.ToString());
                    BeginInvoke(new Action(() => listBoxPeriodos.Items.Add(periodo.ToString())));
                }

                if (inativo && !emailEnviado && segundos >= limiteEmailSegundos)
                {
                    emailEnviado = true;
                    EnviarEmail(inicioInatividade, segundos);
                }

                contador++;
                if (contador % 10 == 0)
                {
                    foreach (string mudanca in monitorProgramas.VerificarMudancas())
                    {
                        log.Registrar(mudanca);
                    }

                    List<ProgramaAberto> programas = monitorProgramas.ListarProgramasAbertos();
                    BeginInvoke(new Action(() => AtualizarListaProgramas(programas)));
                }

                BeginInvoke(new Action(() => AtualizarTempo(segundos)));
                Thread.Sleep(1000);
            }

            if (inativo)
            {
                PeriodoInatividade periodo = new PeriodoInatividade(inicioInatividade, DateTime.Now);
                log.Registrar("Fim da inatividade (monitoramento parado): " + periodo.ToString());
                BeginInvoke(new Action(() => listBoxPeriodos.Items.Add(periodo.ToString())));
            }
        }

        private void EnviarEmail(DateTime inicioInatividade, int segundos)
        {
            if (enviadorEmail == null)
            {
                log.Registrar("Inatividade longa detectada, mas o e-mail não foi configurado");
                return;
            }

            string corpo = "Inatividade longa detectada.\r\n\r\n";
            corpo += "Inativo desde: " + inicioInatividade.ToString("dd/MM/yyyy HH:mm:ss") + "\r\n";
            corpo += "Tempo inativo: " + segundos / 60 + " min " + segundos % 60 + " s\r\n\r\n";
            corpo += "Programas abertos:\r\n";

            foreach (ProgramaAberto programa in monitorProgramas.ListarProgramasAbertos())
            {
                corpo += programa.ToString() + "\r\n";
            }

            try
            {
                enviadorEmail.Enviar("[AFK] Inatividade longa detectada", corpo);
                log.Registrar("E-mail de inatividade enviado");
            }
            catch (Exception ex)
            {
                string detalhe = ex.Message;
                if (ex.InnerException != null)
                {
                    detalhe += " (" + ex.InnerException.Message + ")";
                }
                log.Registrar("Falha ao enviar e-mail: " + detalhe);
            }
        }

        private void MostrarAviso(int segundos)
        {
            SystemSounds.Exclamation.Play();

            if (avisoAberto)
            {
                return;
            }

            avisoAberto = true;

            // A caixa com DefaultDesktopOnly trava a thread que chama o Show até o usuário clicar em OK.
            // Por isso ela abre numa thread separada, e a tela e o monitoramento continuam funcionando.
            Thread threadAviso = new Thread(() =>
            {
                MessageBox.Show("Você está inativo há " + segundos + " segundos.", "Aviso de inatividade", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                avisoAberto = false;
            });
            threadAviso.IsBackground = true;
            threadAviso.Start();
        }

        private void AtualizarTempo(int segundos)
        {
            if (!monitorando)
            {
                return;
            }

            lblTempoInativo.Text = "Tempo inativo: " + segundos + " s";

            if (segundos >= limiteSegundos)
            {
                lblStatus.Text = "Inativo!";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblStatus.Text = "Monitorando";
                lblStatus.ForeColor = Color.Green;
            }
        }

        private void AtualizarListaProgramas(List<ProgramaAberto> programas)
        {
            listBoxProgramas.Items.Clear();

            foreach (ProgramaAberto programa in programas)
            {
                listBoxProgramas.Items.Add(programa.ToString());
            }
        }

        private void FormularioPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            PararMonitoramento();
        }
    }
}
