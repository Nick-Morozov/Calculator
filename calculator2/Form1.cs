using System;
using System.Globalization;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        private double OneValue = 0;
        private string currentOp = "";
        private bool Input = true;
        private bool DisplayResult = false;

        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            btn0.Click += btnClick;
            btn1.Click += btnClick;
            btn2.Click += btnClick;
            btn3.Click += btnClick;
            btn4.Click += btnClick;
            btn5.Click += btnClick;
            btn6.Click += btnClick;
            btn7.Click += btnClick;
            btn8.Click += btnClick;
            btn9.Click += btnClick;
            btnPlus.Click += btnOperatClick;
            btnMinus.Click += btnOperatClick;
            btnMultiply.Click += btnOperatClick;
            btnDivide.Click += btnOperatClick;
            btnRun.Click += btnRun_Click;
            btnC.Click += btnC_Click;
            btnCE.Click += btnCE_Click;
            btnDel.Click += btnDel_Click;
            btnSign.Click += btnSign_Click;
            btnComma.Click += btnComma_Click;
            btnPercent.Click += btnPercent_Click;
            btnReciprocal.Click += btnReciprocal_Click;
            btnSquare.Click += btnSquare_Click;
            btnSqrt.Click += btnSqrt_Click;
            btn0.MouseUp += NoH;
            btn1.MouseUp += NoH;
            btn2.MouseUp += NoH;
            btn3.MouseUp += NoH;
            btn4.MouseUp += NoH;
            btn5.MouseUp += NoH;
            btn6.MouseUp += NoH;
            btn7.MouseUp += NoH;
            btn8.MouseUp += NoH;
            btn9.MouseUp += NoH;
            btnPlus.MouseUp += NoH;
            btnMinus.MouseUp += NoH;
            btnMultiply.MouseUp += NoH;
            btnDivide.MouseUp += NoH;
            btnRun.MouseUp += NoH;
            btnC.MouseUp += NoH;
            btnCE.MouseUp += NoH;
            btnDel.MouseUp += NoH;
            btnSign.MouseUp += NoH;
            btnComma.MouseUp += NoH;
            btnPercent.MouseUp += NoH;
            btnReciprocal.MouseUp += NoH;
            btnSquare.MouseUp += NoH;
            btnSqrt.MouseUp += NoH;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left ||
                keyData == Keys.Right ||
                keyData == Keys.Up ||
                keyData == Keys.Down)
            {
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void NoH(object sender, MouseEventArgs e)
        {
            this.ActiveControl = null;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
            {
                SetZero((e.KeyCode - Keys.D0).ToString());
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            switch (e.KeyCode)
            {

                case Keys.Enter:
                    btnRun.PerformClick();
                    break;

                case Keys.Back:
                    btnDel.PerformClick();
                    break;

                case Keys.Delete:
                    btnC.PerformClick();
                    break;

            }

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private double Help()
        {
            double value;
            double.TryParse(txtDisplay.Text, out value);
            return value;
        }

        private void SetNumber(double value)
        {
            txtDisplay.Text = value.ToString();
        }

        private void SetZero(string digit)
        {
            if (txtDisplay.Text == "0" || Input || DisplayResult)
            {
                txtDisplay.Text = digit;
                Input = false;
                DisplayResult = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }
        }

        private void btnClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            SetZero(btn.Text);
        }

        private void btnComma_Click(object sender, EventArgs e)
        {
            string Comma = ",";

            if (Input || DisplayResult)
            {
                txtDisplay.Text = "0" + Comma;
                Input = false;
                DisplayResult = false;
            }
            else if (!txtDisplay.Text.Contains(Comma))
            {
                txtDisplay.Text += Comma;
            }
        }

        private void btnOperatClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            OneValue = Help();

            switch (btn.Text)
            {
                case "+":
                    currentOp = "+";
                    lblHistory.Text = OneValue.ToString() + " +";
                    break;

                case "–":
                    currentOp = "-";
                    lblHistory.Text = OneValue.ToString() + " -";
                    break;

                case "×":
                case "*":
                    currentOp = "*";
                    lblHistory.Text = OneValue.ToString() + " ×";
                    break;

                case "÷":
                case "/":
                    currentOp = "/";
                    lblHistory.Text = OneValue.ToString() + " ÷";
                    break;
            }

            Input = true;
            DisplayResult = false;
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            double TwoValue = Help();
            double result = 0;

            try
            {
                switch (currentOp)
                {
                    case "+":
                        lblHistory.Text = OneValue.ToString() + " + " + TwoValue.ToString() + " =";
                        result = OneValue + TwoValue;
                        break;

                    case "-":
                        lblHistory.Text = OneValue.ToString() + " - " + TwoValue.ToString() + " =";
                        result = OneValue - TwoValue;
                        break;

                    case "*":
                        lblHistory.Text = OneValue.ToString() + " × " + TwoValue.ToString() + " =";
                        result = OneValue * TwoValue;
                        break;

                    case "/":
                        if (TwoValue == 0)
                        {
                            lblHistory.Text = "Деление на ноль невозможно!";
                            return;
                        }
                        lblHistory.Text = OneValue.ToString() + " ÷ " + TwoValue.ToString() + " =";
                        result = OneValue / TwoValue;
                        break;

                    default:
                        return;
                }

                SetNumber(result);
                Input = true;
                DisplayResult = true;
            }
            catch
            {
                lblHistory.Text = "Ошибка вычисления!";
            }
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            lblHistory.Text = "";
            OneValue = 0;
            currentOp = "";
            Input = true;
            DisplayResult = false;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            Input = true;
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (Input || DisplayResult)
                return;

            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);

                if (txtDisplay.Text == "-" || txtDisplay.Text == "")
                    txtDisplay.Text = "0";
            }
            else
            {
                txtDisplay.Text = "0";
                Input = true;
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            double value = Help();
            value = -value;
            SetNumber(value);
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            double value = Help();
            lblHistory.Text = "sqr(" + value.ToString() + ")";
            SetNumber(value * value);
            Input = true;
            DisplayResult = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double value = Help();

            if (value < 0)
            {
                lblHistory.Text = "Нельзя извлечь корень из отрицательного числа!";
                return;
            }

            lblHistory.Text = "√(" + value.ToString() + ")";
            SetNumber(Math.Sqrt(value));
            Input = true;
            DisplayResult = true;
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            double value = Help();

            if (value == 0)
            {
                lblHistory.Text = "Деление на ноль невозможно!";
                return;
            }

            lblHistory.Text = "1/(" + value.ToString() + ")";
            SetNumber(1 / value);
            Input = true;
            DisplayResult = true;
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            double currentValue = Help();

            if (!string.IsNullOrEmpty(currentOp))
            {
                double percentValue = OneValue * currentValue / 100.0;
                lblHistory.Text = currentValue.ToString() + "% от " + OneValue.ToString();
                SetNumber(percentValue);
            }
            else
            {
                lblHistory.Text = currentValue.ToString() + "%";
                SetNumber(currentValue / 100.0);
            }

            Input = true;
            DisplayResult = true;
        }
    }
}