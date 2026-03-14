using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            string[] names = { "Mario Bitago", "Rich Dwayne Noble", "James Maverick", "Denver Serrano", "Glenn Clemente",
                "John Nathan Pomaris" };

            string result = "Item: Classmates\n";
            foreach (string name in names)
            { result += name + "\n"; }

            MessageBox.Show(result);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[,] letters = new string[2, 3]
            {
                { "A", "B", "C" },
                { "D", "F", "G" }
            };
            string result = "Item: 2D Array\n";
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    result += letters[i, j] + " ";
                }
                result += "\n";
            }
            MessageBox.Show(result);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string message = "Message Hello";
            string result = "Message: " + message + "\n\n";

            if (message.Contains("Hello"))
                result += "The message contains \"Hello\".";
            else
                result += "The message does not contains \"Hello\".";

            MessageBox.Show(result);
        }
    }
}
