using System;
using System.Windows.Forms;

namespace Calculator
{
    public class Form1 : Form
    {
        private TextBox display;
        private string currentInput = "";
        private string previousInput = "";
        private string operation = "";

        public Form1()
        {
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(320, 450);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);

            // Display box
            display = new TextBox();
            display.Size = new System.Drawing.Size(280, 50);
            display.Location = new System.Drawing.Point(10, 10);
            display.Font = new System.Drawing.Font("Arial", 22, System.Drawing.FontStyle.Bold);
            display.TextAlign = HorizontalAlignment.Right;
            display.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            display.ForeColor = System.Drawing.Color.White;
            display.ReadOnly = true;
            display.Text = "0";
            this.Controls.Add(display);

            // Button labels
            string[,] buttons = {
                { "C", "±", "%", "÷" },
                { "7", "8", "9", "×" },
                { "4", "5", "6", "−" },
                { "1", "2", "3", "+" },
                { "0", ".", "⌫", "=" }
            };

            int startX = 10, startY = 80;
            int btnW = 65, btnH = 60, gap = 5;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string label = buttons[row, col];
                    Button btn = new Button();
                    btn.Text = label;
                    btn.Size = new System.Drawing.Size(btnW, btnH);
                    btn.Location = new System.Drawing.Point(startX + col * (btnW + gap), startY + row * (btnH + gap));
                    btn.Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.ForeColor = System.Drawing.Color.White;

                    // Color coding
                    if (label == "=" )
                        btn.BackColor = System.Drawing.Color.FromArgb(255, 149, 0);
                    else if (label == "÷" || label == "×" || label == "−" || label == "+")
                        btn.BackColor = System.Drawing.Color.FromArgb(255, 149, 0);
                    else if (label == "C" || label == "±" || label == "%")
                        btn.BackColor = System.Drawing.Color.FromArgb(100, 100, 100);
                    else
                        btn.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);

                    btn.Click += Btn_Click;
                    this.Controls.Add(btn);
                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            string val = ((Button)sender).Text;

            if (val == "C")
            {
                currentInput = "";
                previousInput = "";
                operation = "";
                display.Text = "0";
            }
            else if (val == "⌫")
            {
                if (currentInput.Length > 0)
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                display.Text = currentInput == "" ? "0" : currentInput;
            }
            else if (val == "+" || val == "−" || val == "×" || val == "÷")
            {
                if (currentInput != "")
                {
                    previousInput = currentInput;
                    currentInput = "";
                    operation = val;
                }
            }
            else if (val == "=")
            {
                if (previousInput != "" && currentInput != "")
                {
                    double a = double.Parse(previousInput);
                    double b = double.Parse(currentInput);
                    double result = 0;

                    if (operation == "+") result = a + b;
                    else if (operation == "−") result = a - b;
                    else if (operation == "×") result = a * b;
                    else if (operation == "÷") result = b != 0 ? a / b : double.NaN;

                    display.Text = double.IsNaN(result) ? "Error" : result.ToString();
                    currentInput = result.ToString();
                    previousInput = "";
                    operation = "";
                }
            }
            else if (val == "±")
            {
                if (currentInput != "" && currentInput != "0")
                {
                    if (currentInput.StartsWith("-"))
                        currentInput = currentInput.Substring(1);
                    else
                        currentInput = "-" + currentInput;
                    display.Text = currentInput;
                }
            }
            else if (val == "%")
            {
                if (currentInput != "")
                {
                    double num = double.Parse(currentInput) / 100;
                    currentInput = num.ToString();
                    display.Text = currentInput;
                }
            }
            else if (val == ".")
            {
                if (!currentInput.Contains("."))
                {
                    currentInput += ".";
                    display.Text = currentInput;
                }
            }
            else
            {
                currentInput += val;
                display.Text = currentInput;
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
    }
}
