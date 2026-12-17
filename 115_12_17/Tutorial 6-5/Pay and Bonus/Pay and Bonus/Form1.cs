using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // Constant field for the contribution rate
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // The InputIsValid method converts the user input and stores
        // it in the arguments (passed by reference). If the conversion
        // is successful, the method returns true. Otherwise it returns
        // false.
        

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay=0m , // To hold the gross pay
                    bonus=0m; // To hold the bonus
            if (InputIsValid(ref grossPay, ref bonus))
            {
                // Calculate the contribution.
                decimal contribution = calculateContribution(grossPay, bonus);
                // Display the contribution.
                contributionLabel.Text = contribution.ToString("c");
            }
        }

        private decimal calculateContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {

            bool isValid = true;
            // Validate the gross pay.
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if (decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    if (bonus < 0)
                    {
                        isValid = false;
                        MessageBox.Show("獎金金額必須大於或等於 0。");
                    }
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金金額必須是有效的數字。");
                }
            }
            else
            {
                isValid = false;
                MessageBox.Show("薪資總額必須是有效的數字。");
            }

            return isValid;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
