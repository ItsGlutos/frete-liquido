// Frete Líquido — launcher do pacote portátil.
//
// Sobe os dois motores oficiais (JRE enxuto do jlink), o servidor Node e abre a
// interface em uma janela sem barra de navegador (Edge/Chrome em modo --app).
// Não exige .NET instalado: é compilado contra o .NET Framework 4.8, presente
// no Windows 10/11.
//
// Argumentos:
//   --porta N            porta da interface (padrão 5180)
//   --motor N            porta do motor regular (padrão 8080)
//   --motor-simples N    porta do motor do Simples (padrão 8082)
//   --sem-navegador      sobe tudo, mas não abre a janela
//   --verificar          sobe, testa a pilha, encerra e devolve código 0/1
//
// O launcher reaproveita serviços que já estejam saudáveis nas portas pedidas
// (útil durante o desenvolvimento) e só inicia o que falta.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Frete Líquido")]
[assembly: System.Reflection.AssemblyDescription("Simulador do pagador de frete — pacote portátil")]
[assembly: System.Reflection.AssemblyProduct("Frete Líquido")]
[assembly: System.Reflection.AssemblyCompany("Frete Líquido")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]

namespace FreteLiquido.Portatil
{
    internal sealed class Opcoes
    {
        public int Porta = 5180;
        public int Motor = 8080;
        public int MotorSimples = 8082;
        public bool SemNavegador;
        public bool Verificar;

        public static Opcoes Ler(string[] args)
        {
            Opcoes o = new Opcoes();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                switch (a)
                {
                    case "--porta":
                        o.Porta = LerInteiro(args, ref i, o.Porta);
                        break;
                    case "--motor":
                        o.Motor = LerInteiro(args, ref i, o.Motor);
                        break;
                    case "--motor-simples":
                        o.MotorSimples = LerInteiro(args, ref i, o.MotorSimples);
                        break;
                    case "--sem-navegador":
                        o.SemNavegador = true;
                        break;
                    case "--verificar":
                        o.Verificar = true;
                        o.SemNavegador = true;
                        break;
                }
            }
            return o;
        }

        private static int LerInteiro(string[] args, ref int i, int padrao)
        {
            if (i + 1 >= args.Length) return padrao;
            int valor;
            if (!int.TryParse(args[i + 1], out valor)) return padrao;
            i++;
            return valor;
        }
    }

    internal sealed class Resultado
    {
        public string Url;
        public int Porta;
        public int Motor;
        public int MotorSimples;
        public bool ReutilizouApp;
    }

    internal static class Programa
    {
        internal const string Versao = "1.0.0";
        private const string NomeMutex = @"Global\FreteLiquidoPortatil";

        internal static string Raiz;
        internal static string PastaLogs;
        internal static string PastaDados;
        internal static Resultado Pronto;
        internal static Exception Erro;
        internal static volatile bool Cancelado;
        internal static bool Concluido;

        private static readonly List<ProcessoControlado> Processos = new List<ProcessoControlado>();
        private static Mutex _mutex;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static int Main(string[] args)
        {
            try { SetProcessDPIAware(); }
            catch { }

            Raiz = Path.GetDirectoryName(Application.ExecutablePath);
            PastaLogs = Path.Combine(Raiz, "logs");
            PastaDados = Path.Combine(Raiz, "dados");
            Directory.CreateDirectory(PastaLogs);
            Directory.CreateDirectory(PastaDados);

            Opcoes opcoes = Opcoes.Ler(args);

            if (opcoes.Verificar)
            {
                return Verificar(opcoes);
            }

            bool criado;
            _mutex = new Mutex(true, NomeMutex, out criado);
            if (!criado)
            {
                ReabrirInstanciaExistente();
                return 0;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Splash tela = new Splash();
            Application.Run(tela);

            if (Erro != null)
            {
                EncerrarProcessos();
                MessageBox.Show(
                    "Não foi possível iniciar o Frete Líquido.\n\n" + Erro.Message +
                    "\n\nOs detalhes estão em:\n" + PastaLogs,
                    "Frete Líquido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            if (Pronto == null)
            {
                EncerrarProcessos();
                return 0;
            }

            if (!opcoes.SemNavegador)
            {
                AbrirInterface(Pronto.Url);
            }

            Application.Run(new Bandeja());

            EncerrarProcessos();
            GC.KeepAlive(_mutex);
            return 0;
        }

        private static int Verificar(Opcoes opcoes)
        {
            Console.WriteLine("Frete Líquido " + Versao + " — verificação do pacote");
            try
            {
                Pronto = Executar(opcoes, null);

                string html = HttpTexto(Pronto.Url + "/", 8000);
                bool tema = html != null && html.IndexOf("tema-escuro.css", StringComparison.OrdinalIgnoreCase) >= 0;
                bool opcoesOk = HttpOk(Pronto.Url + "/api/opcoes", 15000);
                bool motorOk = HttpOk("http://127.0.0.1:" + Pronto.Motor + "/api/calculadora/frete/parametros", 8000);
                bool simplesOk = HttpOk("http://127.0.0.1:" + Pronto.MotorSimples + "/api/versao", 8000);
                bool ok = tema && opcoesOk && motorOk && simplesOk;

                StringBuilder rel = new StringBuilder();
                rel.AppendLine("Frete Líquido " + Versao);
                rel.AppendLine("Data: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                rel.AppendLine("Interface: " + Pronto.Url + (HttpOk(Pronto.Url + "/api/saude", 8000) ? " (saúde OK)" : " (saúde FALHOU)"));
                rel.AppendLine("Tema escuro no HTML: " + (tema ? "sim" : "NÃO"));
                rel.AppendLine("GET /api/opcoes: " + (opcoesOk ? "200" : "FALHOU"));
                rel.AppendLine("Motor regular (:" + Pronto.Motor + "): " + (motorOk ? "200" : "FALHOU"));
                rel.AppendLine("Motor Simples (:" + Pronto.MotorSimples + "): " + (simplesOk ? "200" : "FALHOU"));
                rel.AppendLine("Resultado: " + (ok ? "OK" : "FALHA"));

                string texto = rel.ToString();
                File.WriteAllText(Path.Combine(PastaLogs, "verificacao.txt"), texto, Encoding.UTF8);
                Console.WriteLine(texto);
                return ok ? 0 : 1;
            }
            catch (Exception ex)
            {
                string texto = "Frete Líquido " + Versao + "\r\nFALHA: " + ex + "\r\n";
                File.WriteAllText(Path.Combine(PastaLogs, "verificacao.txt"), texto, Encoding.UTF8);
                Console.WriteLine(texto);
                return 1;
            }
            finally
            {
                EncerrarProcessos();
            }
        }

        /// <summary>Sobe a pilha e devolve o endereço da interface.</summary>
        internal static Resultado Executar(Opcoes opcoes, Splash tela)
        {
            ValidarArquivos();

            Status(tela, "Conferindo portas…");
            int portaApp = opcoes.Porta;
            if (PortaAberta(portaApp))
            {
                if (AppSaudavel(portaApp))
                {
                    Resultado existente = new Resultado();
                    existente.Porta = portaApp;
                    existente.Url = UrlDe(portaApp);
                    existente.Motor = opcoes.Motor;
                    existente.MotorSimples = opcoes.MotorSimples;
                    existente.ReutilizouApp = true;
                    SalvarPorta(portaApp);
                    Status(tela, "A interface já estava no ar.");
                    return existente;
                }
                portaApp = PortaLivre(portaApp + 1);
            }

            int portaMotor = opcoes.Motor;
            bool motorProprio = true;
            if (PortaAberta(portaMotor))
            {
                if (MotorSaudavel(portaMotor, false))
                {
                    motorProprio = false;
                }
                else
                {
                    portaMotor = PortaLivre(portaMotor + 1);
                }
            }

            int portaSimples = opcoes.MotorSimples;
            bool simplesProprio = true;
            if (PortaAberta(portaSimples))
            {
                if (MotorSaudavel(portaSimples, true))
                {
                    simplesProprio = false;
                }
                else
                {
                    portaSimples = PortaLivre(portaSimples + 1);
                }
            }

            int gerenciaMotor = PortaLivre(19101);
            int gerenciaSimples = PortaLivre(gerenciaMotor + 1);

            if (motorProprio)
            {
                Cancao(tela, "Iniciando o motor do regime regular…");
                IniciarMotor("api-regime-geral.jar", "motor-regular.log", portaMotor, gerenciaMotor);
            }
            else
            {
                Status(tela, "Motor regular já estava no ar.");
            }

            if (simplesProprio)
            {
                Cancao(tela, "Iniciando o motor do Simples Nacional…");
                IniciarMotor("api-simples-nacional.jar", "motor-simples.log", portaSimples, gerenciaSimples);
            }
            else
            {
                Status(tela, "Motor do Simples já estava no ar.");
            }

            if (motorProprio)
            {
                Aguardar(tela, "Aguardando o motor regular", delegate { return MotorSaudavel(portaMotor, false); }, 150000);
            }
            if (simplesProprio)
            {
                Aguardar(tela, "Aguardando o motor do Simples", delegate { return MotorSaudavel(portaSimples, true); }, 150000);
            }

            Cancao(tela, "Abrindo a interface…");
            IniciarNode(portaApp, portaMotor, portaSimples);
            Aguardar(tela, "Aguardando a interface", delegate { return AppSaudavel(portaApp); }, 90000);

            Resultado r = new Resultado();
            r.Porta = portaApp;
            r.Url = UrlDe(portaApp);
            r.Motor = portaMotor;
            r.MotorSimples = portaSimples;
            SalvarPorta(portaApp);
            return r;
        }

        private static void ValidarArquivos()
        {
            string[] obrigatorios = new string[]
            {
                Path.Combine(Raiz, @"runtime\bin\java.exe"),
                Path.Combine(Raiz, @"node\node.exe"),
                Path.Combine(Raiz, @"app\server.js"),
                Path.Combine(Raiz, @"motores\api-regime-geral.jar"),
                Path.Combine(Raiz, @"motores\api-simples-nacional.jar"),
                Path.Combine(Raiz, @"calculadora\db\calculadora-pro.db")
            };

            List<string> faltando = new List<string>();
            foreach (string caminho in obrigatorios)
            {
                if (!File.Exists(caminho)) faltando.Add(caminho.Substring(Raiz.Length).TrimStart('\\'));
            }
            if (faltando.Count > 0)
            {
                throw new Exception("Arquivos do pacote ausentes: " + string.Join(", ", faltando.ToArray()) +
                                    ". Regenere o pacote com scripts\\build-portatil.ps1.");
            }
        }

        private static void IniciarMotor(string jar, string log, int porta, int gerencia)
        {
            ProcessoControlado p = NovoProcesso(
                Path.Combine(Raiz, @"runtime\bin\java.exe"),
                "-Xms64m -Xmx512m -Dspring.profiles.active=offline -jar \"" +
                    Path.Combine(Raiz, @"motores\" + jar) + "\"",
                log);
            p.Processo.StartInfo.EnvironmentVariables["SERVER_PORT"] = porta.ToString();
            p.Processo.StartInfo.EnvironmentVariables["SERVER_ADDRESS"] = "127.0.0.1";
            p.Processo.StartInfo.EnvironmentVariables["MANAGEMENT_SERVER_PORT"] = gerencia.ToString();
            p.Processo.StartInfo.EnvironmentVariables["MANAGEMENT_SERVER_ADDRESS"] = "127.0.0.1";
            Iniciar(p, jar);
        }

        private static void IniciarNode(int porta, int motor, int simples)
        {
            ProcessoControlado p = NovoProcesso(
                Path.Combine(Raiz, @"node\node.exe"),
                "\"" + Path.Combine(Raiz, @"app\server.js") + "\"",
                "app.log");
            p.Processo.StartInfo.EnvironmentVariables["PORT"] = porta.ToString();
            p.Processo.StartInfo.EnvironmentVariables["HOST"] = "127.0.0.1";
            p.Processo.StartInfo.EnvironmentVariables["MOTOR_URL"] = "http://127.0.0.1:" + motor;
            p.Processo.StartInfo.EnvironmentVariables["MOTOR_SIMPLES_URL"] = "http://127.0.0.1:" + simples;
            p.Processo.StartInfo.EnvironmentVariables["NODE_OPTIONS"] = "";
            Iniciar(p, "interface");
        }

        private static ProcessoControlado NovoProcesso(string arquivo, string argumentos, string log)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = arquivo;
            info.Arguments = argumentos;
            info.WorkingDirectory = Raiz;
            info.UseShellExecute = false;
            info.CreateNoWindow = true;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;

            ProcessoControlado p = new ProcessoControlado();
            p.Processo = new Process();
            p.Processo.StartInfo = info;
            p.Log = new StreamWriter(Path.Combine(PastaLogs, log), false, new UTF8Encoding(false));
            p.Log.AutoFlush = true;
            p.Nome = log;

            ProcessoControlado dono = p;
            p.Processo.OutputDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) dono.Escrever(e.Data);
            };
            p.Processo.ErrorDataReceived += delegate(object s, DataReceivedEventArgs e)
            {
                if (e.Data != null) dono.Escrever(e.Data);
            };
            return p;
        }

        private static void Iniciar(ProcessoControlado p, string descricao)
        {
            try
            {
                p.Processo.Start();
                p.Processo.BeginOutputReadLine();
                p.Processo.BeginErrorReadLine();
                Processos.Add(p);
            }
            catch (Exception ex)
            {
                try { p.Log.Dispose(); } catch { }
                throw new Exception("Falha ao iniciar " + descricao + ": " + ex.Message);
            }
        }

        private static void Aguardar(Splash tela, string etapa, Func<bool> pronto, int limiteMs)
        {
            Stopwatch relogio = Stopwatch.StartNew();
            long ultimoSegundo = -1;
            while (relogio.ElapsedMilliseconds < limiteMs)
            {
                if (Cancelado) throw new OperationCanceledException();
                if (pronto()) return;
                long segundo = relogio.ElapsedMilliseconds / 1000;
                if (segundo != ultimoSegundo)
                {
                    Status(tela, etapa + "… " + segundo + "s");
                    ultimoSegundo = segundo;
                }
                Thread.Sleep(350);
            }
            throw new Exception(etapa + " não respondeu em " + (limiteMs / 1000) + "s. Veja a pasta logs.");
        }

        internal static void EncerrarProcessos()
        {
            for (int i = Processos.Count - 1; i >= 0; i--)
            {
                ProcessoControlado p = Processos[i];
                try
                {
                    if (!p.Processo.HasExited)
                    {
                        p.Processo.Kill();
                        p.Processo.WaitForExit(5000);
                    }
                }
                catch { }
                try { p.Log.Flush(); p.Log.Dispose(); } catch { }
            }
            Processos.Clear();
        }

        internal static void AbrirInterface(string url)
        {
            try
            {
                string navegador = LocalizarNavegador();
                if (navegador != null)
                {
                    ProcessStartInfo info = new ProcessStartInfo();
                    info.FileName = navegador;
                    info.Arguments = "--app=" + url + " --window-size=1440,980 --no-first-run";
                    info.UseShellExecute = false;
                    Process.Start(info);
                }
                else
                {
                    Process.Start(url);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("A interface está em " + url + ", mas não foi possível abrir a janela.\n\n" + ex.Message,
                    "Frete Líquido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string LocalizarNavegador()
        {
            string[] candidatos = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    @"Google\Chrome\Application\chrome.exe")
            };
            foreach (string caminho in candidatos)
            {
                if (File.Exists(caminho)) return caminho;
            }
            return null;
        }

        private static void ReabrirInstanciaExistente()
        {
            int porta = LerPortaSalva();
            if (AppSaudavel(porta))
            {
                AbrirInterface(UrlDe(porta));
                return;
            }
            MessageBox.Show("O Frete Líquido já está aberto. Use o ícone na bandeja do sistema para abrir a interface.",
                "Frete Líquido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        internal static void SalvarPorta(int porta)
        {
            try { File.WriteAllText(Path.Combine(PastaDados, "porta.txt"), porta.ToString()); }
            catch { }
        }

        private static int LerPortaSalva()
        {
            try
            {
                int porta;
                if (int.TryParse(File.ReadAllText(Path.Combine(PastaDados, "porta.txt")).Trim(), out porta)) return porta;
            }
            catch { }
            return 5180;
        }

        private static void Status(Splash tela, string texto)
        {
            if (tela != null) tela.DefinirStatus(texto);
            else Console.WriteLine(texto);
        }

        private static void Cancao(Splash tela, string texto)
        {
            if (Cancelado) throw new OperationCanceledException();
            Status(tela, texto);
        }

        internal static string UrlDe(int porta)
        {
            return "http://127.0.0.1:" + porta;
        }

        internal static bool AppSaudavel(int porta)
        {
            string texto = HttpTexto(UrlDe(porta) + "/api/saude", 6000);
            return texto != null && texto.Replace(" ", "").IndexOf("\"ok\":true", StringComparison.Ordinal) >= 0;
        }

        internal static bool MotorSaudavel(int porta, bool simples)
        {
            string caminho = simples ? "/api/versao" : "/api/calculadora/frete/parametros";
            return HttpOk("http://127.0.0.1:" + porta + caminho, 4000);
        }

        internal static bool PortaAberta(int porta)
        {
            TcpClient cliente = new TcpClient();
            try
            {
                IAsyncResult conexao = cliente.BeginConnect("127.0.0.1", porta, null, null);
                bool abriu = conexao.AsyncWaitHandle.WaitOne(250);
                if (abriu) cliente.EndConnect(conexao);
                return abriu;
            }
            catch { return false; }
            finally { cliente.Close(); }
        }

        internal static int PortaLivre(int inicio)
        {
            for (int porta = inicio; porta < inicio + 60; porta++)
            {
                if (!PortaAberta(porta)) return porta;
            }
            throw new Exception("Não encontrei porta livre a partir de " + inicio + ".");
        }

        internal static bool HttpOk(string url, int limiteMs)
        {
            try
            {
                HttpWebRequest pedido = (HttpWebRequest)WebRequest.Create(url);
                pedido.Timeout = limiteMs;
                pedido.ReadWriteTimeout = limiteMs;
                pedido.Proxy = null;
                using (HttpWebResponse resposta = (HttpWebResponse)pedido.GetResponse())
                {
                    return (int)resposta.StatusCode >= 200 && (int)resposta.StatusCode < 300;
                }
            }
            catch { return false; }
        }

        internal static string HttpTexto(string url, int limiteMs)
        {
            try
            {
                HttpWebRequest pedido = (HttpWebRequest)WebRequest.Create(url);
                pedido.Timeout = limiteMs;
                pedido.ReadWriteTimeout = limiteMs;
                pedido.Proxy = null;
                using (HttpWebResponse resposta = (HttpWebResponse)pedido.GetResponse())
                using (Stream fluxo = resposta.GetResponseStream())
                using (StreamReader leitor = new StreamReader(fluxo, Encoding.UTF8))
                {
                    return leitor.ReadToEnd();
                }
            }
            catch { return null; }
        }
    }

    internal sealed class ProcessoControlado
    {
        public Process Processo;
        public StreamWriter Log;
        public string Nome;

        public void Escrever(string linha)
        {
            try { Log.WriteLine(linha); }
            catch { }
        }
    }

    internal sealed class Splash : Form
    {
        private readonly Label _status;
        private readonly System.Windows.Forms.Timer _animacao;
        private float _fase;
        private int _direcao = 1;

        public Splash()
        {
            Text = "Frete Líquido";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(480, 224);
            BackColor = Color.FromArgb(7, 11, 17);
            ShowInTaskbar = true;
            TopMost = true;
            DoubleBuffered = true;

            Label titulo = new Label();
            titulo.Text = "Frete Líquido";
            titulo.Font = new Font("Segoe UI Semibold", 19f, FontStyle.Regular, GraphicsUnit.Point);
            titulo.ForeColor = Color.FromArgb(232, 238, 246);
            titulo.BackColor = Color.Transparent;
            titulo.AutoSize = true;
            titulo.Location = new Point(50, 30);
            Controls.Add(titulo);

            Label subtitulo = new Label();
            subtitulo.Text = "Custo líquido do frete · motores oficiais";
            subtitulo.Font = new Font("Segoe UI", 9f);
            subtitulo.ForeColor = Color.FromArgb(138, 151, 168);
            subtitulo.BackColor = Color.Transparent;
            subtitulo.AutoSize = true;
            subtitulo.Location = new Point(52, 70);
            Controls.Add(subtitulo);

            _status = new Label();
            _status.Text = "Preparando…";
            _status.Font = new Font("Segoe UI", 9.5f);
            _status.ForeColor = Color.FromArgb(201, 211, 224);
            _status.BackColor = Color.Transparent;
            _status.AutoSize = false;
            _status.Location = new Point(32, 136);
            _status.Size = new Size(416, 22);
            _status.AutoEllipsis = true;
            Controls.Add(_status);

            Button cancelar = new Button();
            cancelar.Text = "Cancelar";
            cancelar.FlatStyle = FlatStyle.Flat;
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 28, 40);
            cancelar.BackColor = Color.FromArgb(7, 11, 17);
            cancelar.ForeColor = Color.FromArgb(138, 151, 168);
            cancelar.Font = new Font("Segoe UI", 8.5f);
            cancelar.Location = new Point(382, 190);
            cancelar.Size = new Size(66, 24);
            cancelar.Cursor = Cursors.Hand;
            cancelar.Click += delegate
            {
                Programa.Cancelado = true;
                Close();
            };
            Controls.Add(cancelar);

            _animacao = new System.Windows.Forms.Timer();
            _animacao.Interval = 16;
            _animacao.Tick += delegate
            {
                _fase += 0.012f * _direcao;
                if (_fase >= 1f) { _fase = 1f; _direcao = -1; }
                if (_fase <= 0f) { _fase = 0f; _direcao = 1; }
                Invalidate();
            };

            Shown += delegate
            {
                _animacao.Start();
                Thread trabalho = new Thread(Trabalhar);
                trabalho.IsBackground = true;
                trabalho.Start();
            };

            FormClosing += delegate
            {
                if (!Programa.Concluido) Programa.Cancelado = true;
                _animacao.Stop();
            };
        }

        private void Trabalhar()
        {
            try
            {
                Programa.Pronto = Programa.Executar(Opcoes.Ler(Environment.GetCommandLineArgs()), this);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Programa.Erro = ex;
            }
            finally
            {
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        Programa.Concluido = true;
                        Close();
                    });
                }
                catch { }
            }
        }

        public void DefinirStatus(string texto)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke((MethodInvoker)delegate { DefinirStatus(texto); }); }
                catch { }
            }
            else
            {
                _status.Text = texto;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen borda = new Pen(Color.FromArgb(27, 38, 52)))
            {
                e.Graphics.DrawRectangle(borda, 0, 0, Width - 1, Height - 1);
                e.Graphics.DrawLine(borda, 32, 112, Width - 32, 112);
            }
            using (SolidBrush marca = new SolidBrush(Color.FromArgb(255, 106, 44)))
            {
                e.Graphics.FillRectangle(marca, 32, 32, 4, 44);
            }
            using (SolidBrush trilho = new SolidBrush(Color.FromArgb(27, 38, 52)))
            {
                e.Graphics.FillRectangle(trilho, 32, 174, Width - 64, 3);
            }
            int largura = 96;
            int x = 32 + (int)((Width - 64 - largura) * _fase);
            using (SolidBrush bloco = new SolidBrush(Color.FromArgb(255, 106, 44)))
            {
                e.Graphics.FillRectangle(bloco, x, 174, largura, 3);
            }
        }
    }

    internal sealed class Bandeja : ApplicationContext
    {
        private readonly NotifyIcon _icone;
        private bool _saindo;

        public Bandeja()
        {
            _icone = new NotifyIcon();
            try
            {
                _icone.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { }
            if (_icone.Icon == null) _icone.Icon = SystemIcons.Application;
            _icone.Text = "Frete Líquido";
            _icone.Visible = true;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Abrir interface", null, delegate { Programa.AbrirInterface(Programa.Pronto.Url); });
            menu.Items.Add("Abrir pasta de logs", null, delegate
            {
                try { Process.Start("explorer.exe", Programa.PastaLogs); } catch { }
            });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Encerrar", null, delegate { Sair(); });
            _icone.ContextMenuStrip = menu;
            _icone.DoubleClick += delegate { Programa.AbrirInterface(Programa.Pronto.Url); };

            _icone.BalloonTipTitle = "Frete Líquido";
            _icone.BalloonTipText = "Interface em " + Programa.Pronto.Url + " · clique para abrir";
            _icone.ShowBalloonTip(2500);
        }

        private void Sair()
        {
            if (_saindo) return;
            _saindo = true;
            _icone.Visible = false;
            _icone.Dispose();
            Programa.EncerrarProcessos();
            ExitThread();
        }
    }
}
