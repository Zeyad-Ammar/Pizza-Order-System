using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizaaProject
{

    enum enToppings
    {
        EXTRACHEES=0,MUSHROOMS,TOMATOES,ONION,OLIVES,GREENPEPPERS
    };
    public partial class Form1 : Form
    {
        private int TotalCost = 0;

        private int ExtraToppingCost = 5;
       
        private bool[] ToppingsWant= new bool[6];
        
       enum enPizzaSize
        {
            SMALL=30, MEDIUM=40, LARGE=50
        };

        public Form1()
        {
            InitializeComponent();
           
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void GBCrust_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void LBCrustType_Click(object sender, EventArgs e)
        {

        }

        private void LBTotalPrice_Click(object sender, EventArgs e)
        {

        }

        private void LBCrustTypeValue_Click(object sender, EventArgs e)
        {

        }

        private void RBSmallSize_CheckedChanged(object sender, EventArgs e)
        {
            if (RBSmallSize.Checked)
            {
                TotalCost += (Byte)enPizzaSize.SMALL;
                LBSizeValue.Text = "Small";
            }
            else
            {
                TotalCost -= (Byte)enPizzaSize.SMALL;
                LBSizeValue.Text = "";
            }
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void RBMediumSize_CheckedChanged(object sender, EventArgs e)
        {
            if (RBMediumSize.Checked)
            {
                TotalCost += (Byte)enPizzaSize.MEDIUM;
                LBSizeValue.Text = "Medium";
            }
            else
            {
                TotalCost -= (Byte)enPizzaSize.MEDIUM;
                LBSizeValue.Text = "";
            }
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void RBLargeSize_CheckedChanged(object sender, EventArgs e)
        {
            if (RBLargeSize.Checked)
            {
                TotalCost += (Byte)enPizzaSize.LARGE;
                LBSizeValue.Text = "Large";
            }
            else
            {
                TotalCost -= (Byte)enPizzaSize.LARGE;
                LBSizeValue.Text = "";
            }
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private string ToppingsValue()
        {
            string ToppingValue="";
            int cnt = 0;
            for(int i = 0; i < ToppingsWant.Length; i++)
            {
                if (ToppingsWant[i])
                {
                    

                    if (ToppingsWant[i] == true)
                    {
                        if (cnt>0&&cnt % 3 == 0)
                        {
                            ToppingValue += '\n';
                        }
                        else if(cnt>0)
                        {
                            ToppingValue += " , ";
                        }


                        ToppingValue += (enToppings)i;
                        cnt++;
                    }
                }
            }

            if (cnt == 0)
                ToppingValue = "NO Toppings";

            return ToppingValue;


        }
        private void CHKExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            if(CHKExtraChees.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.EXTRACHEES)] = true;

            }
            else
            {

                TotalCost -= ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.EXTRACHEES)] = false;

            }

            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();


        }

        private void CHKMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKMushrooms.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.MUSHROOMS)] = true;
            }
            else
            {
                TotalCost -= ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.MUSHROOMS)] = false;

            }
            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void CHKTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKTomatoes.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.TOMATOES)] = true;

            }
            else
            {
                TotalCost -= ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.TOMATOES)] = false;

            }
            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void CHKOnion_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKOnion.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.ONION)] = true;

            }
            else
            {
                TotalCost -= ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.ONION)] = false;

            }
            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void CHKOlives_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKOlives.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.OLIVES)] = true;

            }
            else
            {
                TotalCost -= ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.OLIVES)] = false;

            }
            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void CHKBreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKGreenPeppers.Checked)
            {
                TotalCost += ExtraToppingCost;
                ToppingsWant[Convert.ToByte(enToppings.GREENPEPPERS)] = true;

            }
            else
            {
                ToppingsWant[Convert.ToByte(enToppings.GREENPEPPERS)] = false;

                TotalCost -= ExtraToppingCost;
            }
            LBToppingsValue.Text = ToppingsValue();
            LBTotalPriceValue.Text = TotalCost.ToString();
        }

        private void RBThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            if(RBThinCrust.Checked)
            {
                LBCrustTypeValue.Text = "Thin Crust";
            }
            else
            {
                LBCrustTypeValue.Text = "";
            }

        }

        private void RBThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            if( RBThinkCrust.Checked)
            {
                TotalCost += ExtraToppingCost;
                LBCrustTypeValue.Text = "Think Crust";
            }
            else
            {
                TotalCost -= ExtraToppingCost;
                LBCrustTypeValue.Text = "";
            }
            LBTotalPriceValue.Text = TotalCost.ToString();

        }

        private void RBEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if( RBEatIn.Checked)
            {
                LBWhereToEatValue.Text = "Eate In";
            }
            else
            {
                LBWhereToEatValue.Text = "";

            }
        }

        private void RBTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (RBTakeOut.Checked)
            {
                LBWhereToEatValue.Text = "Take Out";

            }
            else
            {
                LBWhereToEatValue.Text = "";
            }
        }

        private void LBToppings_Click(object sender, EventArgs e)
        {

        }

        private void intializeDfaultOrder()
        {
            //initialize the default

            LBToppingsValue.Text = ToppingsValue();

            RBMediumSize.Checked = true;
            TotalCost = Convert.ToByte(enPizzaSize.MEDIUM);
            LBTotalPriceValue.Text = TotalCost.ToString();

            RBTakeOut.Checked = true;
            LBWhereToEatValue.Text = "Take out";
            RBThinCrust.Checked = true;
            LBCrustTypeValue.Text = "Thin Crust";

            BTNOrderPizza.Enabled = true;
        }
        private void BTNResetForm_Click(object sender, EventArgs e)
        {
        

            for(int i = 0;i<ToppingsWant.Length;i++)
            {
                ToppingsWant[i] = false;
            }


            //reset labels
            LBSizeValue.Text = "";
            LBCrustTypeValue.Text = "";
            LBToppingsValue.Text = ToppingsValue();
            LBWhereToEatValue.Text = "";
            


            //reset chek boxes
            CHKExtraChees.Checked= false;
            CHKMushrooms.Checked = false;
            CHKOlives.Checked = false;
            CHKOnion.Checked = false;
            CHKTomatoes.Checked = false;
            CHKGreenPeppers.Checked = false;


            //reset radio buttons

            //Where to eate Radio buttons
            RBEatIn.Checked = false;
            RBTakeOut.Checked = false;

            //Size Radio buttons

            RBSmallSize.Checked= false;
            RBMediumSize.Checked = false;
            RBLargeSize.Checked = false;


            //Crust Type Radio Buttons

            RBThinkCrust.Checked = false;
            RBThinCrust.Checked= false;


            TotalCost = 0;
            LBTotalPriceValue.Text = TotalCost.ToString();


            //enable the GB

            GBCrust.Enabled = true;
            GBSize.Enabled = true;
            GBWhereToEat.Enabled = true;
            GBToppinggs.Enabled = true;


            //default order

            intializeDfaultOrder();

        }

        private void BTNOrderPizza_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure to confirm the order", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                GBCrust.Enabled = false;
                GBSize.Enabled = false;
                GBWhereToEat.Enabled = false;
                GBToppinggs.Enabled = false;
                BTNOrderPizza.Enabled = false;

                MessageBox.Show($"Wait Only 20 Minutes And Ur Order Will Be Ready at {DateTime.Now.Add(new TimeSpan(0,20,0))}", "Order Is Cooked",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            intializeDfaultOrder();
        }
    }
}
