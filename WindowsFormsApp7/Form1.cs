using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            {
                int n = int.Parse(textBox1.Text);

                if (n < 5 && n % 2 == 0)
                    label1.Text = "5より小さい2の倍数";
                else if (n < 5)
                    label1.Text = "5より小さい2の倍数ではない";
                else if (n % 2 == 0)
                    label1.Text = "5以上　2の倍数";
                else
                    label1.Text = "5以上　2の倍数ではない";
            }
        }

            private void textBox1_TextChanged(object sender, EventArgs e)
            {
                TextBox tb = (TextBox)sender;


                if (string.IsNullOrEmpty(tb.Text))
                    return;

                if (!tb.Text.All(char.IsDigit))
                {
                    int pos = tb.SelectionStart - 1;
                    tb.Text = new string(tb.Text.Where(char.IsDigit).ToArray());
                    tb.SelectionStart = Math.Max(pos, 0);
                }
            }
        }
    }