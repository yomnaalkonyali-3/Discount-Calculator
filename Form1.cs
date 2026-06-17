using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DiscountLibrary;

namespace DiscountApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                // قراءة السعر ونسبة الخصم
                double price = double.Parse(guna2TextBox1.Text);
                double discountRate = double.Parse(guna2TextBox2.Text);

                // إنشاء كائن من المكون
                DiscountCalculator calc = new DiscountCalculator();
                double finalPrice = calc.CalculateDiscount(price, discountRate);

                // عرض الناتج
                guna2TextBox3.Text = finalPrice.ToString("0.00") + " د.ل";
            }
            catch (Exception ex)
            {
                MessageBox.Show("تأكد من إدخال أرقام صحيحة.\n" + ex.Message);
            }
        }


        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
