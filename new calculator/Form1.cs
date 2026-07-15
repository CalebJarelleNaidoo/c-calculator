using System;
using System.Drawing;
using System.Windows.Forms;

namespace new_calculator
{
    public partial class Form1 : Form
    {
        private TextBox display;

        private double firstNumber = 0;
        private string operation = "";
        private bool newNumber = true;

        public Form1()
        {
            InitializeComponent();
            BuildCalculator();
        }

        private void BuildCalculator()
        {
            this.Text = "Calculator";
            this.Size = new Size(400, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 35);

            display = new TextBox();

            display.Text = "0";
            display.Font = new Font(
                "Segoe UI",
                26,
                FontStyle.Bold
            );

            display.TextAlign = HorizontalAlignment.Right;
            display.ReadOnly = true;
            display.BackColor = Color.White;

            display.Size = new Size(340, 60);
            display.Location = new Point(25, 25);

            this.Controls.Add(display);

            string[,] buttons =
            {
                { "C", "÷", "×", "-" },
                { "7", "8", "9", "+" },
                { "4", "5", "6", "=" },
                { "1", "2", "3", "." },
                { "0", "", "", "" }
            };

            int buttonWidth = 75;
            int buttonHeight = 65;

            int startX = 25;
            int startY = 110;

            for (int row = 0; row < buttons.GetLength(0); row++)
            {
                for (int col = 0; col < buttons.GetLength(1); col++)
                {
                    string buttonText = buttons[row, col];

                    if (buttonText == "")
                    {
                        continue;
                    }

                    Button button = new Button();

                    button.Text = buttonText;

                    button.Font = new Font(
                        "Segoe UI",
                        18,
                        FontStyle.Bold
                    );

                    button.Size = new Size(
                        buttonWidth,
                        buttonHeight
                    );

                    button.Location = new Point(
                        startX + col * 80,
                        startY + row * 75
                    );

                    button.FlatStyle = FlatStyle.Flat;
                    button.ForeColor = Color.White;

                    if (buttonText == "C")
                    {
                        button.BackColor = Color.Red;
                    }
                    else if (
                        buttonText == "+" ||
                        buttonText == "-" ||
                        buttonText == "×" ||
                        buttonText == "÷" ||
                        buttonText == "="
                    )
                    {
                        button.BackColor =
                            Color.FromArgb(0, 120, 215);
                    }
                    else
                    {
                        button.BackColor =
                            Color.FromArgb(70, 70, 70);
                    }

                    button.Click += Button_Click;

                    this.Controls.Add(button);
                }
            }
        }

        private void Button_Click(
            object sender,
            EventArgs e
        )
        {
            Button button = (Button)sender;

            string value = button.Text;

            if (double.TryParse(value, out _))
            {
                if (newNumber || display.Text == "0")
                {
                    display.Text = value;
                    newNumber = false;
                }
                else
                {
                    display.Text += value;
                }
            }

            else if (value == ".")
            {
                if (!display.Text.Contains("."))
                {
                    display.Text += ".";
                    newNumber = false;
                }
            }

            else if (value == "C")
            {
                display.Text = "0";
                firstNumber = 0;
                operation = "";
                newNumber = true;
            }

            else if (
                value == "+" ||
                value == "-" ||
                value == "×" ||
                value == "÷"
            )
            {
                firstNumber =
                    double.Parse(display.Text);

                operation = value;
                newNumber = true;
            }

            // EQUALS
            else if (value == "=")
            {
                double secondNumber =
                    double.Parse(display.Text);

                double result = 0;

                switch (operation)
                {
                    case "+":
                        result =
                            firstNumber + secondNumber;
                        break;

                    case "-":
                        result =
                            firstNumber - secondNumber;
                        break;

                    case "×":
                        result =
                            firstNumber * secondNumber;
                        break;

                    case "÷":

                        if (secondNumber == 0)
                        {
                            MessageBox.Show(
                                "Cannot divide by zero!"
                            );

                            return;
                        }

                        result =
                            firstNumber / secondNumber;

                        break;
                }

                display.Text = result.ToString();

                newNumber = true;
            }
        }
    }
}