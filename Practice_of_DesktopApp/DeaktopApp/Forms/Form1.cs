using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DeaktopApp.Forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            try
            {


                string price = priceBox.Text;
                string items = itemsBox.Text;

                if (price.Length == 0 || items.Length == 0)
                { return; }

                int p = int.Parse(price);
                int i = int.Parse(items);

                int sum = p * i;

                totalLabel.Text = "Total : " + sum;
            }
            catch (Exception ex)
            {
                Logger.log(ex.Message +"  " + ex.StackTrace);
            }


        }

        private void priceBox_KeyUp(object sender, KeyEventArgs e)
        {
            Calculate();
        }

        private void itemsBox_KeyUp(object sender, KeyEventArgs e)
        {
            Calculate();
        }
    }
}
