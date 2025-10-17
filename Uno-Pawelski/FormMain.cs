using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Uno_Pawelski
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Rectangle r = new Rectangle(0, 0, 242, 362);
            pictureBox1.Image = Properties.Resources.UNO_cards_deck.Clone(r, Properties.Resources.UNO_cards_deck.PixelFormat);

        }
    }
}
