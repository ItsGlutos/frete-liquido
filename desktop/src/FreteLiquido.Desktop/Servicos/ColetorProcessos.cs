using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace FreteLiquido.Desktop.Servicos;

/// <summary>
/// Mantém os processos-filho sob um Job Object do Windows. Se o app encerrar
/// normalmente, os processos são mortos; se o app crashar, o job fecha junto e
/// o Windows mata os filhos — nenhum Java ou Node fica órfão.
/// </summary>
public sealed class ColetorProcessos : IDisposable
{
    private const uint KillOnJobClose = 0x2000;
    private const int JobObjectExtendedLimitInformation = 9;

    private readonly object _trava = new();
    private readonly List<Process> _processos = new();
    private readonly List<StreamWriter> _logs = new();
    private readonly IntPtr _job;
    private bool _encerrado;

    public ColetorProcessos()
    {
        _job = CriarJob();
    }

    public void Adicionar(Process processo, StreamWriter log)
    {
        lock (_trava)
        {
            if (_encerrado)
            {
                try { processo.Kill(entireProcessTree: true); } catch { }
                log.Dispose();
                return;
            }

            _processos.Add(processo);
            _logs.Add(log);
            if (_job != IntPtr.Zero)
            {
                try { AssignProcessToJobObject(_job, processo.Handle); }
                catch { }
            }
        }
    }

    public void Encerrar()
    {
        lock (_trava)
        {
            if (_encerrado)
            {
                return;
            }

            _encerrado = true;
            for (var i = _processos.Count - 1; i >= 0; i--)
            {
                var processo = _processos[i];
                try
                {
                    if (!processo.HasExited)
                    {
                        processo.Kill(entireProcessTree: true);
                        processo.WaitForExit(5000);
                    }
                }
                catch { }
                finally
                {
                    processo.Dispose();
                }
            }

            foreach (var log in _logs)
            {
                try { log.Dispose(); } catch { }
            }

            _processos.Clear();
            _logs.Clear();

            if (_job != IntPtr.Zero)
            {
                CloseHandle(_job);
            }
        }
    }

    /// <summary>Arquivo de log compartilhado com os handlers de saída do processo.</summary>
    public static StreamWriter AbrirLog(string caminho)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(caminho)!);
        return new StreamWriter(caminho, append: false, new UTF8Encoding(false))
        {
            AutoFlush = true,
        };
    }

    private static IntPtr CriarJob()
    {
        var job = CreateJobObject(IntPtr.Zero, null);
        if (job == IntPtr.Zero)
        {
            return IntPtr.Zero;
        }

        var informacao = new JOBOBJECT_EXTENDED_LIMIT_INFORMATION();
        informacao.BasicLimitInformation.LimitFlags = KillOnJobClose;
        var tamanho = Marshal.SizeOf<JOBOBJECT_EXTENDED_LIMIT_INFORMATION>();
        var ponteiro = Marshal.AllocHGlobal(tamanho);
        try
        {
            Marshal.StructureToPtr(informacao, ponteiro, false);
            if (!SetInformationJobObject(job, JobObjectExtendedLimitInformation, ponteiro, (uint)tamanho))
            {
                CloseHandle(job);
                return IntPtr.Zero;
            }
        }
        finally
        {
            Marshal.FreeHGlobal(ponteiro);
        }

        return job;
    }

    public void Dispose() => Encerrar();

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr CreateJobObject(IntPtr atributos, string? nome);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool SetInformationJobObject(IntPtr job, int classe, IntPtr informacao, uint tamanho);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr processo);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    [StructLayout(LayoutKind.Sequential)]
    private struct JOBOBJECT_BASIC_LIMIT_INFORMATION
    {
        public long PerProcessUserTimeLimit;
        public long PerJobUserTimeLimit;
        public uint LimitFlags;
        public UIntPtr MinimumWorkingSetSize;
        public UIntPtr MaximumWorkingSetSize;
        public uint ActiveProcessLimit;
        public UIntPtr Affinity;
        public uint PriorityClass;
        public uint SchedulingClass;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct IO_COUNTERS
    {
        public ulong ReadOperationCount;
        public ulong WriteOperationCount;
        public ulong OtherOperationCount;
        public ulong ReadTransferCount;
        public ulong WriteTransferCount;
        public ulong OtherTransferCount;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct JOBOBJECT_EXTENDED_LIMIT_INFORMATION
    {
        public JOBOBJECT_BASIC_LIMIT_INFORMATION BasicLimitInformation;
        public IO_COUNTERS IoInfo;
        public UIntPtr ProcessMemoryLimit;
        public UIntPtr JobMemoryLimit;
        public UIntPtr PeakProcessMemoryUsed;
        public UIntPtr PeakJobMemoryUsed;
    }
}
