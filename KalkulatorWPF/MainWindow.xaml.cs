using System;
using System.Windows;
using System.Windows.Controls;

namespace KalkulatorWPF
{
    public partial class MainWindow : Window
    {
        private double? leftOperand = null;
        private double? rightOperandBufor = null;
        private string activeOperator = "";
        private string lastActiveOperator = "";
        private bool isNewEntry = true;

        public MainWindow()
        {
            InitializeComponent();
            ResetCalculator();
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string number = btn.Content.ToString();

            if (isNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = number;
                isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += number;
            }
        }

        private void Dot_Click(object sender, RoutedEventArgs e)
        {
            if (isNewEntry)
            {
                txtDisplay.Text = "0,";
                isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains(","))
            {
                txtDisplay.Text += ",";
            }
        }

        private void BinaryOperator_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;

            if (double.TryParse(txtDisplay.Text, out double currentNum))
            {
                if (!string.IsNullOrEmpty(activeOperator) && !isNewEntry)
                {
                    ExecuteOperation(currentNum);
                }
                else
                {
                    leftOperand = currentNum;
                }

                activeOperator = btn.Tag.ToString();
                rightOperandBufor = null;
                isNewEntry = true;
            }
        }

        private void UnaryOperator_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            string op = btn.Tag.ToString();

            if (double.TryParse(txtDisplay.Text, out double currentNum))
            {
                double result = 0;
                switch (op)
                {
                    case "Sqrt":
                        if (currentNum < 0) { MessageBox.Show("Nie można pierwiastkować liczb ujemnych!"); return; }
                        result = Math.Sqrt(currentNum);
                        break;
                    case "Sqr":
                        result = Math.Pow(currentNum, 2);
                        break;
                    case "Recip":
                        if (currentNum == 0) { MessageBox.Show("Nie można dzielić przez zero!"); return; }
                        result = 1 / currentNum;
                        break;
                }

                txtDisplay.Text = result.ToString();
                isNewEntry = true;
                leftOperand = result;
            }
        }

        private void Percent_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double currentNum))
            {
                double result;
                if (leftOperand.HasValue && !string.IsNullOrEmpty(activeOperator))
                {
                    result = leftOperand.Value * (currentNum / 100.0);
                }
                else
                {
                    result = currentNum / 100.0;
                }

                txtDisplay.Text = result.ToString();
            }
        }

        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtDisplay.Text, out double currentNum)) return;

            if (!string.IsNullOrEmpty(activeOperator))
            {
                rightOperandBufor = currentNum;
                lastActiveOperator = activeOperator;

                ExecuteOperation(rightOperandBufor.Value);
                activeOperator = "";
            }
            else if (leftOperand.HasValue && rightOperandBufor.HasValue && !string.IsNullOrEmpty(lastActiveOperator))
            {
                activeOperator = lastActiveOperator;
                ExecuteOperation(rightOperandBufor.Value);
                activeOperator = "";
            }
        }

        private void ExecuteOperation(double rightVal)
        {
            if (!leftOperand.HasValue) return;

            double result = 0;
            switch (activeOperator)
            {
                case "+": result = leftOperand.Value + rightVal; break;
                case "-": result = leftOperand.Value - rightVal; break;
                case "*": result = leftOperand.Value * rightVal; break;
                case "/":
                    if (rightVal == 0)
                    {
                        MessageBox.Show("Nie można dzielić przez zero!");
                        ResetCalculator();
                        return;
                    }
                    result = leftOperand.Value / rightVal;
                    break;
            }

            txtDisplay.Text = result.ToString();
            leftOperand = result;
            isNewEntry = true;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ResetCalculator();
        }

        private void ResetCalculator()
        {
            leftOperand = null;
            rightOperandBufor = null;
            activeOperator = "";
            lastActiveOperator = "";
            txtDisplay.Text = "0";
            isNewEntry = true;
        }
    }
}
