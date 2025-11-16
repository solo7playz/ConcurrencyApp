using System;
using System.Numerics; 
using System.Threading;
using System.Windows.Forms;

namespace ConcurrencyApp
{
    public partial class Form1 : Form
    {
        private GroupBox grpPrimes;
        private Label lblMinPrime;
        private TextBox txtMinPrime;
        private Label lblMaxPrime;
        private TextBox txtMaxPrime;
        private ListBox lstPrimes;
        private Button btnStartPrimes;
        private Button btnStopPrimes;
        private Button btnPausePrimes;
        private Button btnResumePrimes;
        private Button btnRestartPrimes;

        private GroupBox grpFibonacci;
        private ListBox lstFibonacci;
        private Button btnStartFibonacci;
        private Button btnStopFibonacci;
        private Button btnPauseFibonacci;
        private Button btnResumeFibonacci;
        private Button btnRestartFibonacci;

        private Thread _primeThread;
        private bool _shouldStopPrimes = false;
        private ManualResetEvent _primePauseEvent = new ManualResetEvent(true);
        private long _currentPrimeMin = 2;
        private long _currentPrimeMax = long.MaxValue;

        private Thread _fibonacciThread;
        private bool _shouldStopFibonacci = false;
        private ManualResetEvent _fibonacciPauseEvent = new ManualResetEvent(true);
        private int _currentFibonacciA = 0;
        private int _currentFibonacciB = 1;

        public Form1()
        {
            this.Size = new System.Drawing.Size(900, 900);
            grpPrimes = new GroupBox();
            grpPrimes.Text = "Генерация простых чисел";
            grpPrimes.Location = new System.Drawing.Point(10, 10);
            grpPrimes.Size = new System.Drawing.Size(370, 540);
            this.Controls.Add(grpPrimes);

            lblMinPrime = new Label();
            lblMinPrime.Text = "Нижняя граница:";
            lblMinPrime.Location = new System.Drawing.Point(10, 25);
            lblMinPrime.AutoSize = true;
            grpPrimes.Controls.Add(lblMinPrime);

            txtMinPrime = new TextBox();
            txtMinPrime.Location = new System.Drawing.Point(120, 22);
            txtMinPrime.Size = new System.Drawing.Size(100, 20);
            txtMinPrime.Text = "2"; 
            grpPrimes.Controls.Add(txtMinPrime);

            lblMaxPrime = new Label();
            lblMaxPrime.Text = "Верхняя граница:";
            lblMaxPrime.Location = new System.Drawing.Point(10, 55);
            lblMaxPrime.AutoSize = true;
            grpPrimes.Controls.Add(lblMaxPrime);

            txtMaxPrime = new TextBox();
            txtMaxPrime.Location = new System.Drawing.Point(120, 52);
            txtMaxPrime.Size = new System.Drawing.Size(100, 20);
            txtMaxPrime.Text = ""; 
            grpPrimes.Controls.Add(txtMaxPrime);

            lstPrimes = new ListBox();
            lstPrimes.Location = new System.Drawing.Point(10, 80);
            lstPrimes.Size = new System.Drawing.Size(350, 300);
            grpPrimes.Controls.Add(lstPrimes);

            btnStartPrimes = new Button();
            btnStartPrimes.Text = "Старт Простые";
            btnStartPrimes.Location = new System.Drawing.Point(10, 390);
            btnStartPrimes.Size = new System.Drawing.Size(110, 30);
            btnStartPrimes.Click += btnStartPrimes_Click;
            grpPrimes.Controls.Add(btnStartPrimes);

            btnStopPrimes = new Button();
            btnStopPrimes.Text = "Стоп Простые";
            btnStopPrimes.Location = new System.Drawing.Point(130, 390);
            btnStopPrimes.Size = new System.Drawing.Size(110, 30);
            btnStopPrimes.Click += btnStopPrimes_Click;
            grpPrimes.Controls.Add(btnStopPrimes);

            btnPausePrimes = new Button();
            btnPausePrimes.Text = "Пауза Простые";
            btnPausePrimes.Location = new System.Drawing.Point(10, 430);
            btnPausePrimes.Size = new System.Drawing.Size(110, 30);
            btnPausePrimes.Click += btnPausePrimes_Click;
            grpPrimes.Controls.Add(btnPausePrimes);

            btnResumePrimes = new Button();
            btnResumePrimes.Text = "Продолжить Простые";
            btnResumePrimes.Location = new System.Drawing.Point(130, 430);
            btnResumePrimes.Size = new System.Drawing.Size(110, 30);
            btnResumePrimes.Click += btnResumePrimes_Click;
            grpPrimes.Controls.Add(btnResumePrimes);

            btnRestartPrimes = new Button();
            btnRestartPrimes.Text = "Рестарт Простые";
            btnRestartPrimes.Location = new System.Drawing.Point(10, 470);
            btnRestartPrimes.Size = new System.Drawing.Size(110, 30);
            btnRestartPrimes.Click += btnRestartPrimes_Click;
            grpPrimes.Controls.Add(btnRestartPrimes);

            grpFibonacci = new GroupBox();
            grpFibonacci.Text = "Генерация чисел Фибоначчи";
            grpFibonacci.Location = new System.Drawing.Point(400, 10);
            grpFibonacci.Size = new System.Drawing.Size(370, 540);
            this.Controls.Add(grpFibonacci);

            lstFibonacci = new ListBox();
            lstFibonacci.Location = new System.Drawing.Point(10, 25);
            lstFibonacci.Size = new System.Drawing.Size(350, 355); 
            grpFibonacci.Controls.Add(lstFibonacci);

            btnStartFibonacci = new Button();
            btnStartFibonacci.Text = "Старт Фибоначчи";
            btnStartFibonacci.Location = new System.Drawing.Point(10, 390);
            btnStartFibonacci.Size = new System.Drawing.Size(110, 30);
            btnStartFibonacci.Click += btnStartFibonacci_Click;
            grpFibonacci.Controls.Add(btnStartFibonacci);

            btnStopFibonacci = new Button();
            btnStopFibonacci.Text = "Стоп Фибоначчи";
            btnStopFibonacci.Location = new System.Drawing.Point(130, 390);
            btnStopFibonacci.Size = new System.Drawing.Size(110, 30);
            btnStopFibonacci.Click += btnStopFibonacci_Click;
            grpFibonacci.Controls.Add(btnStopFibonacci);

            btnPauseFibonacci = new Button();
            btnPauseFibonacci.Text = "Пауза Фибоначчи";
            btnPauseFibonacci.Location = new System.Drawing.Point(10, 430);
            btnPauseFibonacci.Size = new System.Drawing.Size(110, 30);
            btnPauseFibonacci.Click += btnPauseFibonacci_Click;
            grpFibonacci.Controls.Add(btnPauseFibonacci);

            btnResumeFibonacci = new Button();
            btnResumeFibonacci.Text = "Продолжить Фибоначчи";
            btnResumeFibonacci.Location = new System.Drawing.Point(130, 430);
            btnResumeFibonacci.Size = new System.Drawing.Size(110, 30);
            btnResumeFibonacci.Click += btnResumeFibonacci_Click;
            grpFibonacci.Controls.Add(btnResumeFibonacci);

            btnRestartFibonacci = new Button();
            btnRestartFibonacci.Text = "Рестарт Фибоначчи";
            btnRestartFibonacci.Location = new System.Drawing.Point(10, 470);
            btnRestartFibonacci.Size = new System.Drawing.Size(110, 30);
            btnRestartFibonacci.Click += btnRestartFibonacci_Click;
            grpFibonacci.Controls.Add(btnRestartFibonacci);
            this.Text = "Генератор чисел и Фибоначчи";
            //Controls.AddRange(new Control[] { grpFibonacci, grpPrimes, lblMaxPrime, lblMinPrime, lstPrimes, lstFibonacci, txtMaxPrime, txtMinPrime, btnStartFibonacci, btnResumeFibonacci, btnPauseFibonacci, btnPausePrimes, btnRestartFibonacci, btnRestartPrimes, btnResumeFibonacci, btnResumePrimes, btnStartFibonacci, btnStartPrimes, btnStopFibonacci, btnStopPrimes });
            SetInitialButtonStates();
        }
        private void SetInitialButtonStates()
        {
            btnStartPrimes.Enabled = true;
            btnStopPrimes.Enabled = false;
            btnPausePrimes.Enabled = false;
            btnResumePrimes.Enabled = false;
            btnRestartPrimes.Enabled = false;

            btnStartFibonacci.Enabled = true;
            btnStopFibonacci.Enabled = false;
            btnPauseFibonacci.Enabled = false;
            btnResumeFibonacci.Enabled = false;
            btnRestartFibonacci.Enabled = false;
        }

        private void SetPrimeButtonStates(bool running)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetPrimeButtonStates(running)));
                return;
            }
            btnStartPrimes.Enabled = !running;
            btnStopPrimes.Enabled = running;
            btnPausePrimes.Enabled = running;
            btnResumePrimes.Enabled = running;
            btnRestartPrimes.Enabled = running;
        }

        private void SetFibonacciButtonStates(bool running)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetFibonacciButtonStates(running)));
                return;
            }
            btnStartFibonacci.Enabled = !running;
            btnStopFibonacci.Enabled = running;
            btnPauseFibonacci.Enabled = running;
            btnResumeFibonacci.Enabled = running;
            btnRestartFibonacci.Enabled = running;
        }
        private bool IsPrime(long number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            for (long i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private void GeneratePrimesLogic()
        {
            long startFrom = 2;
            if (long.TryParse(txtMinPrime.Text, out long minVal) && minVal >= 2)
            {
                startFrom = minVal;
            }
            _currentPrimeMin = startFrom;

            long stopAt = long.MaxValue;
            if (long.TryParse(txtMaxPrime.Text, out long maxVal) && maxVal >= _currentPrimeMin)
            {
                stopAt = maxVal;
            }
            _currentPrimeMax = stopAt; 

            for (long i = _currentPrimeMin; i <= _currentPrimeMax; i++)
            {
                _primePauseEvent.WaitOne(); 
                if (_shouldStopPrimes) 
                {
                    break;
                }

                if (IsPrime(i))
                {
                    AddPrimeToListBox(i);
                }
                Thread.Sleep(50); 
            }

            SetPrimeButtonStates(false); 
        }

        private void AddPrimeToListBox(long number)
        {
            if (lstPrimes.InvokeRequired)
            {
                lstPrimes.Invoke(new Action(() => lstPrimes.Items.Add(number)));
            }
            else
            {
                lstPrimes.Items.Add(number);
            }
        }
        private void GenerateFibonacciLogic()
        {
            int a = _currentFibonacciA;
            int b = _currentFibonacciB;

            if (lstFibonacci.Items.Count == 0 || (int)lstFibonacci.Items[0] != a)
            {
                AddFibonacciToListBox(a);
            }
            if (lstFibonacci.Items.Count <= 1 || (int)lstFibonacci.Items[1] != b)
            {
                AddFibonacciToListBox(b);
            }

            while (!_shouldStopFibonacci)
            {
                _fibonacciPauseEvent.WaitOne(); 

                if (_shouldStopFibonacci) 
                {
                    break;
                }

                int next = a + b;

                if (next < a) 
                {
                    MessageBox.Show("Достигнут предел чисел Фибоначчи (слишком большие значения).", "Переполнение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _shouldStopFibonacci = true;
                    break;
                }

                AddFibonacciToListBox(next);
                a = b;
                b = next;
                Thread.Sleep(100);
            }
            SetFibonacciButtonStates(false); 
        }

        private void AddFibonacciToListBox(int number)
        {
            if (lstFibonacci.InvokeRequired)
            {
                lstFibonacci.Invoke(new Action(() => lstFibonacci.Items.Add(number)));
            }
            else
            {
                lstFibonacci.Items.Add(number);
            }
        }
        private void btnStartPrimes_Click(object sender, EventArgs e)
        {
            if (_primeThread != null && _primeThread.IsAlive)
            {
                return;
            }

            lstPrimes.Items.Clear();
            _shouldStopPrimes = false;
            _primePauseEvent.Set(); 

            _primeThread = new Thread(GeneratePrimesLogic);
            _primeThread.IsBackground = true;
            _primeThread.Start();
            SetPrimeButtonStates(true);
        }

        private void btnStopPrimes_Click(object sender, EventArgs e)
        {
            _shouldStopPrimes = true; 
            _primePauseEvent.Set(); 
            SetPrimeButtonStates(false);
        }

        private void btnPausePrimes_Click(object sender, EventArgs e)
        {
            _primePauseEvent.Reset(); 
            btnPausePrimes.Enabled = false; 
            btnResumePrimes.Enabled = true; 
        }

        private void btnResumePrimes_Click(object sender, EventArgs e)
        {
            _primePauseEvent.Set();
            btnPausePrimes.Enabled = true; 
            btnResumePrimes.Enabled = false; 
        }

        private void btnRestartPrimes_Click(object sender, EventArgs e)
        {
            if (_primeThread != null && _primeThread.IsAlive)
            {
                _shouldStopPrimes = true;
                _primePauseEvent.Set();
                _primeThread.Join(1000);
                if (_primeThread.IsAlive)
                {
                    _primeThread.Abort();
                }
            }
            lstPrimes.Items.Clear();
            _currentPrimeMin = 2; 
            _currentPrimeMax = long.MaxValue;
            _shouldStopPrimes = false;
            _primePauseEvent.Set();

            _primeThread = new Thread(GeneratePrimesLogic);
            _primeThread.IsBackground = true;
            _primeThread.Start();
            SetPrimeButtonStates(true);
        }
        private void btnStartFibonacci_Click(object sender, EventArgs e)
        {
            if (_fibonacciThread != null && _fibonacciThread.IsAlive)
            {
                return;
            }

            lstFibonacci.Items.Clear();
            _currentFibonacciA = 0;
            _currentFibonacciB = 1;
            _shouldStopFibonacci = false; 
            _fibonacciPauseEvent.Set(); 

            _fibonacciThread = new Thread(GenerateFibonacciLogic);
            _fibonacciThread.IsBackground = true;
            _fibonacciThread.Start();
            SetFibonacciButtonStates(true);
        }

        private void btnStopFibonacci_Click(object sender, EventArgs e)
        {
            _shouldStopFibonacci = true; 
            _fibonacciPauseEvent.Set(); 
            SetFibonacciButtonStates(false);
        }

        private void btnPauseFibonacci_Click(object sender, EventArgs e)
        {
            _fibonacciPauseEvent.Reset(); 
            btnPauseFibonacci.Enabled = false;
            btnResumeFibonacci.Enabled = true;
        }

        private void btnResumeFibonacci_Click(object sender, EventArgs e)
        {
            _fibonacciPauseEvent.Set(); 
            btnPauseFibonacci.Enabled = true;
            btnResumeFibonacci.Enabled = false;
        }

        private void btnRestartFibonacci_Click(object sender, EventArgs e)
        {
            if (_fibonacciThread != null && _fibonacciThread.IsAlive)
            {
                _shouldStopFibonacci = true;
                _fibonacciPauseEvent.Set();
                _fibonacciThread.Join(1000);
                if (_fibonacciThread.IsAlive)
                {
                    _fibonacciThread.Abort();
                }
            }
            lstFibonacci.Items.Clear();
            _currentFibonacciA = 0;
            _currentFibonacciB = 1;
            _shouldStopFibonacci = false;
            _fibonacciPauseEvent.Set();

            _fibonacciThread = new Thread(GenerateFibonacciLogic);
            _fibonacciThread.IsBackground = true;
            _fibonacciThread.Start();
            SetFibonacciButtonStates(true);
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_primeThread != null && _primeThread.IsAlive)
            {
                _shouldStopPrimes = true;
                _primePauseEvent.Set();
                _primeThread.Join(500);
            }
            if (_fibonacciThread != null && _fibonacciThread.IsAlive)
            {
                _shouldStopFibonacci = true;
                _fibonacciPauseEvent.Set(); 
                _fibonacciThread.Join(500);
            }
        }
    }
}
