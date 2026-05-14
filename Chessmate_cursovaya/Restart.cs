using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chessmate_cursovaya
{
    public partial class Restart : Form
    {
        public Restart(int color, int f)
        {
            InitializeComponent();
            if (f == 1)
            {
                if (color == 1) label1.Text = "Мат! Победили Белые";
                else label1.Text = "Мат! Победили Черные";
            }
            else
            {
                label1.Text =  "Ничья";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
