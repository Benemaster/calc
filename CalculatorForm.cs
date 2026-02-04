using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public class CalculatorForm : Form
    {
        private TextBox displayBox;
        private string operation = "";
        private double firstOperand = 0;
        private bool isNewInput = true;

        public CalculatorForm()
        {
            displayBox = new TextBox();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Form settings
            this.Text = "Calculator";
            this.Size = new Size(300, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Display box
            displayBox.Location = new Point(20, 20);
            displayBox.Size = new Size(240, 40);
            displayBox.Font = new Font("Arial", 16, FontStyle.Bold);
            displayBox.TextAlign = HorizontalAlignment.Right;
            displayBox.ReadOnly = true;
            displayBox.Text = "0";
            this.Controls.Add(displayBox);

            // Button layout
            string[,] buttonLayout = new string[,]
            {
                { "7", "8", "9", "/" },
                { "4", "5", "6", "*" },
                { "1", "2", "3", "-" },
                { "0", "C", "=", "+" }
            };

            int buttonSize = 50;
            int margin = 10;
            int startX = 20;
            int startY = 80;

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    string buttonText = buttonLayout[row, col];
                    Button btn = new Button
                    {
                        Text = buttonText,
                        Size = new Size(buttonSize, buttonSize),
                        Location = new Point(startX + col * (buttonSize + margin), startY + row * (buttonSize + margin)),
                        Font = new Font("Arial", 14, FontStyle.Bold)
                    };
                    btn.Click += Button_Click;
                    this.Controls.Add(btn);
                }
            }
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            if (sender == null) return;
            
            Button? btn = sender as Button;
            if (btn == null) return;

            string buttonText = btn.Text;

            // Number buttons
            if (double.TryParse(buttonText, out _))
            {
                if (isNewInput)
                {
                    displayBox.Text = buttonText;
                    isNewInput = false;
                }
                else
                {
                    if (displayBox.Text == "0")
                        displayBox.Text = buttonText;
                    else
                        displayBox.Text += buttonText;
                }
            }
            // Clear button
            else if (buttonText == "C")
            {
                displayBox.Text = "0";
                operation = "";
                firstOperand = 0;
                isNewInput = true;
            }
            // Equals button
            else if (buttonText == "=")
            {
                if (operation != "" && !isNewInput)
                {
                    double secondOperand = double.Parse(displayBox.Text);
                    double result = PerformOperation(firstOperand, secondOperand, operation);
                    displayBox.Text = result.ToString();
                    operation = "";
                    isNewInput = true;
                }
            }
            // Operation buttons
            else if (buttonText == "+" || buttonText == "-" || buttonText == "*" || buttonText == "/")
            {
                if (operation != "" && !isNewInput)
                {
                    double secondOperand = double.Parse(displayBox.Text);
                    firstOperand = PerformOperation(firstOperand, secondOperand, operation);
                    displayBox.Text = firstOperand.ToString();
                }
                else
                {
                    firstOperand = double.Parse(displayBox.Text);
                }
                operation = buttonText;
                isNewInput = true;
            }
        }

        private double PerformOperation(double first, double second, string op)
        {
            switch (op)
            {
                case "+":
                    return first + second;
                case "-":
                    return first - second;
                case "*":
                    return first * second;
                case "/":
                    if (second != 0)
                        return first / second;
                    else
                    {
                        MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return 0;
                    }
                default:
                    return 0;
            }
        }
    }
}
