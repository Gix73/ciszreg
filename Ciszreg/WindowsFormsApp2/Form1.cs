using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form       

    {

        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

        // Константы для нажатия мыши
        private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        private const uint MOUSEEVENTF_LEFTUP = 0x04;

        public static void ClickLeftMouseButton()
        {
            // Нажатие и отпускание левой кнопки
            mouse_event(MOUSEEVENTF_LEFTDOWN | MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
        }

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessageW(IntPtr hWnd, int Msg,
            IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        public static extern int GetAsyncKeyState(Int32 i);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9; // Команда для восстановления окна

        public Form1()
        {
            InitializeComponent();
            while (true)
            {
                Thread.Sleep(100);
                for (int i = 0; i < 255; i++)
                {
                    int state = GetAsyncKeyState(i);
                    if (state != 0)
                    {
                        if (((Keys)i) == Keys.Scroll)
                        {
            
                            string processName = "notepad"; // Имя процесса (без .exe ) NTClientSoftware

                            Process[] processes = Process.GetProcessesByName(processName);
                            if (processes.Length > 0)
                            {
                                IntPtr handle = processes[0].MainWindowHandle;
                                if (handle != IntPtr.Zero)
                                {
                                    ShowWindow(handle, SW_RESTORE); // Развернуть, если свернуто
                                    SetForegroundWindow(handle);    // Вывести на передний план
                               
                                }
                                SendKeys.SendWait("{TAB}");
                                SendKeys.SendWait("{TAB}");
                                SendKeys.SendWait("{ENTER}");
                                Thread.Sleep(1000);
                                SendKeys.SendWait("12345678");
                                SendKeys.SendWait("{ENTER}");
                               // processes = null;
                            }
                   
                        }            

                    }
                }
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Visible = false;
            this.ShowInTaskbar = false;            
        }
    }
}

