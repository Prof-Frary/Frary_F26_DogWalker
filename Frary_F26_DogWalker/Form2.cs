using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Frary_F26_DogWalker
{
    public partial class Form2 : Form
    {
        // this should really be a property but adding a property to
        // Forms is not allowed since .NET 9

        internal string petServiceCFG = "PetServicesCFG.txt";
        public Form2()
        {
            InitializeComponent();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            /* repplacing parse with tryparse
            DogWalker.WalkServiceCost = decimal.Parse(txtDogWalkPrice.Text);
            DogWalker.ParkServiceCost = decimal.Parse(txtDogParkPrice.Text);
            DogWalker.SittingServiceCost = decimal.Parse(txtPetSittingPrice.Text);
            */
            bool validWalk, validPark, validSitting;
            lblError.Text = "";
            decimal temp;
            validWalk = decimal.TryParse(txtDogWalkPrice.Text, out temp);
            if (validWalk)
            {
                DogWalker.WalkServiceCost = temp;
            }
            else
            {
                lblError.Text = "Dog Walk Price is not a valid number \n";
            }
            validPark = decimal.TryParse(txtDogParkPrice.Text, out temp);
            if (validPark)
            {
                DogWalker.ParkServiceCost = temp;
            }
            else
            {
                lblError.Text += "Dog Park Price is not a valid number\n";
            }
            validSitting = decimal.TryParse(txtPetSittingPrice.Text, out temp);
            if (validSitting)
            {
                DogWalker.SittingServiceCost = temp;
            }
            else
            {
                lblError.Text += "Pet Sitting Price is not a valid number";
            }


            StreamWriter sw = File.CreateText(petServiceCFG);
            sw.WriteLine(DogWalker.WalkServiceCost);
            sw.WriteLine(DogWalker.ParkServiceCost);
            sw.WriteLine(DogWalker.SittingServiceCost);

            sw.Close();
            if (validWalk && validPark && validSitting)
            {
                this.Hide();
            }

        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            txtDogWalkPrice.Text = DogWalker.WalkServiceCost.ToString();
            txtDogParkPrice.Text = DogWalker.ParkServiceCost.ToString();
            txtPetSittingPrice.Text = DogWalker.SittingServiceCost.ToString();

        }
        // we are not oimplementing this way this is just to show you
        // there is another eway to do this

        private void txtDogWalkPrice_Leave(object sender, EventArgs e)
        {
            bool validWalk;
            decimal temp;
            validWalk = decimal.TryParse(txtDogWalkPrice.Text, out temp);
            if (validWalk)
            {
                DogWalker.WalkServiceCost = temp;
            }
            else
            {
                lblError.Text = "Dog Walk Price is not a valid number \n";
                txtDogWalkPrice.Focus();
            }
        }
    }
}
