using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Project
{
    public partial class Form1 : Form
    {
        public void  CalculateTotalPrice()
        {
            Int16 totalPrice = 0;
            if (rdSmall.Checked)
                totalPrice += 10;
            else if (rdMeduim.Checked)
                totalPrice += 20;
            else if (rdLarge.Checked)
                totalPrice += 30;

            if (rdThik.Checked)
                totalPrice += 30;
            else if (rdThin.Checked)
                totalPrice += 15;

            if (chkChees.Checked)
            {
                totalPrice += 5;
            }

            if (chkMushrooms.Checked)
            {
                totalPrice += 5;
            }

            if (chkTomatoes.Checked)
            {
                totalPrice += 5;
            }

            if (chkOnion.Checked)
            {
                totalPrice += 5;
            }

            if (chkOlives.Checked)
            {
                totalPrice += 5;
            }

            if (chkGreenPeppers.Checked)
            {
                totalPrice += 5;
            }
            short quantity = (short)numericUpDown1.Value;

            totalPrice *= quantity;

            lbTotalValue.Text = "$"+ totalPrice.ToString();
        }
        public void UpdateToppingsSummary()
        {
            Int16 toppingsCount = 0;
            lbToppingValue.Text = "";
            if (chkChees.Checked)
            {
                lbToppingValue.Text += "Extra Chees";
                toppingsCount++;
            }

            if (chkMushrooms.Checked)
            {
                if (lbToppingValue.Text != "")
                    lbToppingValue.Text += ", ";
                lbToppingValue.Text += "Mushrooms";
                toppingsCount++;
            }

            if (chkTomatoes.Checked)
            {
                if (lbToppingValue.Text != "")
                    lbToppingValue.Text += ", ";
                if (toppingsCount  == 3)
                    lbToppingValue.Text += "\n";
                lbToppingValue.Text += "Tomatoes";
                toppingsCount++;
            }

            if (chkOnion.Checked)
            {
                if (lbToppingValue.Text != "")
                    lbToppingValue.Text += ", ";
                if (toppingsCount  == 3)
                    lbToppingValue.Text += "\n";
                lbToppingValue.Text += "Onions";
                toppingsCount++;
            }

            if (chkOlives.Checked)
            {
                if (lbToppingValue.Text != "")
                    lbToppingValue.Text += ", ";
                if (toppingsCount == 3 )
                    lbToppingValue.Text += "\n";
                lbToppingValue.Text += "Olives";
                toppingsCount++;
            }

            if (chkGreenPeppers.Checked)
            {
                if (lbToppingValue.Text != "")
                    lbToppingValue.Text += ", ";
                if (toppingsCount  == 3 )
                    lbToppingValue.Text += "\n";
                lbToppingValue.Text += "Green Peppers";
                toppingsCount++;
            }
            lbToppingValue.Text += ".";
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void rdSmall_CheckedChanged(object sender, EventArgs e)
        {
            if (rdSmall.Checked)
            {
                lbSizeValue.Text = "Small";
                CalculateTotalPrice();
            }

        }

        private void lbTotalValue_Click(object sender, EventArgs e)
        {
            
        }

        private void rdMeduim_CheckedChanged(object sender, EventArgs e)
        {
            if (rdMeduim.Checked)
            {
                lbSizeValue.Text = "Meduim";
                CalculateTotalPrice();
            }

        }

        private void rdLarge_CheckedChanged(object sender, EventArgs e)
        {
            if (rdLarge.Checked)
            {
                lbSizeValue.Text = "Large";
                CalculateTotalPrice();

            }

        }

        private void rdThin_CheckedChanged(object sender, EventArgs e)
        {
            if (rdThin.Checked)
            {
                lbCrustValue.Text = "Thin Crust";
                CalculateTotalPrice();

            }

        }

        private void rdThik_CheckedChanged(object sender, EventArgs e)
        {
            if (rdThik.Checked)
            {
                lbCrustValue.Text = "Thik Crust";
                CalculateTotalPrice();
            }

        }

        private void ibWhereToEatValue_Click(object sender, EventArgs e)
        {

        }

        private void rdEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rdEatIn.Checked)
            {
                lbWhereToEatValue.Text = "Eat In";
            }

        }

        private void rdTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rdTakeOut.Checked)
            {
                lbWhereToEatValue.Text = "Take Out";
            }
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
            CalculateTotalPrice();
        }

        private void lbSizeValue_Click(object sender, EventArgs e)
        {

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Your Successfully Ordered Yout Pizza","Message",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)== DialogResult.OK)
            {
                btnOrder.Enabled = false;
                gbCrustType.Enabled = false;
                gbSize.Enabled = false;
                gbSummary.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
            ;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            btnOrder.Enabled = true;
            gbCrustType.Enabled = true;
            gbSize.Enabled = true;
            gbSummary.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            if (rdSmall.Checked){
                rdSmall.Checked = false;
                lbSizeValue.Text = "";
            }
            else if (rdMeduim.Checked){
                rdMeduim.Checked = false;
                lbSizeValue.Text = "";
            }

            else if (rdLarge.Checked){
                rdLarge.Checked = false;
                lbSizeValue.Text = "";
            }

            if (rdThik.Checked){
                rdThik.Checked = false;
                lbCrustValue.Text = "";
            }
            else if (rdThin.Checked){
                rdThin.Checked = false;
                lbCrustValue.Text = "";
            }

            if (rdTakeOut.Checked){
                rdTakeOut.Checked = false;
                lbWhereToEatValue.Text = "";
            }
            else if (rdEatIn.Checked){
                rdEatIn.Checked = false;
                lbWhereToEatValue.Text = "";
            }

            if (chkChees.Checked)
            {
                chkChees.Checked = false;
            }

            if (chkMushrooms.Checked)
            {
                chkMushrooms.Checked = false;
            }

            if (chkTomatoes.Checked)
            {
                chkTomatoes.Checked = false;
            }

            if (chkOnion.Checked)
            {
                chkOnion.Checked = false;
            }

            if (chkOlives.Checked)
            {
                chkOlives.Checked = false;
            }

            if (chkGreenPeppers.Checked)
            {
                chkGreenPeppers.Checked = false;
            }

            numericUpDown1.Value = 1;
            lbTotalValue.Text = "$0";
            lbToppingValue.Text = "";
        }

        private void lbWhereToEat_Click(object sender, EventArgs e)
        {

        }

        private void gbSummary_Enter(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }
    }
}
