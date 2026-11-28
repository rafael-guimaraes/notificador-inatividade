using System.Runtime.InteropServices;

namespace NotificadorInatividade
{
    internal class MonitorInatividade
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        public int ObterSegundosInativo()
        {
            LASTINPUTINFO info = new LASTINPUTINFO();
            info.cbSize = (uint)Marshal.SizeOf(info);
            GetLastInputInfo(ref info);

            int agora = Environment.TickCount;
            int ultimaEntrada = (int)info.dwTime;
            int milissegundos = agora - ultimaEntrada;

            if (milissegundos < 0)
            {
                milissegundos = 0;
            }

            return milissegundos / 1000;
        }
    }
}
