using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab02_SO
{
    public partial class Form1 : Form
    {
        const uint TH32CS_SNAPPROCESS = 0x00000002;                                                 //flag pentru snapshot cu procese, pentru a le afisa pe toate
        const int PROCESS_TERMINATE = 0x0001;                                                       //drept de acces (permission flag) pentru terminarea procesului
        public Form1()
        {
            InitializeComponent();

            dataGridView1.CellClick += dataGridView1_CellClick;                                     //cand dam click pe o celula apelam functia dataGridView1_CellClick care pune pid-ul procesului in textbox

            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "PID";
            dataGridView1.Columns[1].Name = "Nume Executabil";

            LoadProcesses();
        }

        void LoadProcesses()
        {
            dataGridView1.Rows.Clear();
            IntPtr hSnapshot = WinApiClass.CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);//snapshot cu toate procesele

            if (hSnapshot == IntPtr.Zero || hSnapshot.ToInt64() == -1)//daca snapshot-ul nu a fost creat corect, se afiseaza o eroare
            {
                MessageBox.Show("Eroare la crearea snapshot-ului!");
                return;
            }

            WinApiClass.PROCESSENTRY32 procEntry = new WinApiClass.PROCESSENTRY32(); //structura date proces unde sunt puse datele procesului curent
            procEntry.dwSize = (uint)Marshal.SizeOf(typeof(WinApiClass.PROCESSENTRY32)); //dim structura

            if (WinApiClass.Process32First(hSnapshot, ref procEntry))//ia primul proces din snapshot, daca exista, si afiseaza datele lui in grid, apoi trece la urmatorul proces pana nu mai sunt procese
            {
                do
                {
                    dataGridView1.Rows.Add(procEntry.th32ProcessID, procEntry.szExeFile);//adauga pid si nume proces in grid
                } while (WinApiClass.Process32Next(hSnapshot, ref procEntry));
            }
            WinApiClass.CloseHandle((uint)hSnapshot.ToInt32());//eliberare resursa adica inchide snapshotul
        }

        void KillProcess(int pid)
        {
            IntPtr hProcess = WinApiClass.OpenProcess(PROCESS_TERMINATE, false, pid);//incearca deschiderea procesului cu drepturi de terminare, daca nu se poate, se afiseaza o eroare, altfel se incearca inchiderea lui
            if (hProcess != IntPtr.Zero)//daca s-a putut deschide procesul cu drepturi de terminare, se incearca inchiderea lui, daca e inchis corect se afiseaza un mesaj de succes, altfel se afiseaza eroarea, apoi se inchide handle-ul procesului
            {
                if (WinApiClass.TerminateProcess(hProcess, 0))//inchiderea pr zisa a procesului, daca e inchis corect se afiseaza un mesaj de succes, altfel se afiseaza eroarea, apoi se inchide handle-ul procesului
                {
                    MessageBox.Show($"Procesul cu PID {pid} a fost inchis.");
                }
                else
                {
                    MessageBox.Show("Eroare: " + WinApiClass.GetLastError());
                }
                WinApiClass.CloseHandle((uint)hProcess.ToInt32());//eliberare resursa adica inchide handle-ul procesului
            }
            else
            {
                MessageBox.Show("Nu s-a putut deschide procesul (drepturi insuficiente).");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)//daca s-a dat click pe un rand valid, se afiseaza pid-ul procesului in textbox
            {
                txtPID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)//la apasarea butonului de refresh, se reincarca lista de procese adica snapshot nou
        {
            LoadProcesses();
        }

        private void btnTerminate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtPID.Text, out int pid))                                     //ia pid din textbox, daca e valid, se incearca inchiderea procesului cu pid-ul respectiv, apoi se reincarca lista de procese
            {
                KillProcess(pid);
                LoadProcesses();
            }
        }
    }
}
