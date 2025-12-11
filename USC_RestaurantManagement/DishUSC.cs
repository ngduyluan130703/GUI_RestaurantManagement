using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace USC_RestaurantManagement
{
    public partial class DishUSC : UserControl
    {
        public string id;
        public float price;
        public int number;
        public NumericUpDown numericUpDown;
        public PictureBox pictureBox;
        public DishUSC(string id, float price, string name)
        {
            InitializeComponent();
            numericUpDown1.DecimalPlaces = 0; // No decimal places
            numericUpDown1.Increment = 1; // Increment by 1
            numericUpDown1.Minimum = 0; // Minimum value
            numericUpDown1.Maximum = 100; // Maximum value
            groupBox1.Text = name;
            labelPrice.Text = price.ToString();
            numericUpDown = numericUpDown1;
            this.id = id;
            pictureBox = pictureBox1;
        }

        public DishUSC(string id, float price, string name, int number)
        {
            InitializeComponent();
            numericUpDown1.DecimalPlaces = 0; // No decimal places
            numericUpDown1.Increment = 1; // Increment by 1
            numericUpDown1.Minimum = 0; // Minimum value
            numericUpDown1.Maximum = 100; // Maximum value
            groupBox1.Text = name;
            labelPrice.Text = price.ToString();
            numericUpDown = numericUpDown1;
            numericUpDown1.Value = number;
            this.id = id;
            pictureBox = pictureBox1;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            number = Convert.ToInt32(numericUpDown1.Value);
            if (SubmitClicked != null)
            {
                SubmitClicked(sender, e);
            }
        }

        public delegate void SubmitClickedHandler(object sender, EventArgs e);
        public event SubmitClickedHandler SubmitClicked;
    }
}
