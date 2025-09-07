using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatchingGame
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            Menu_text.BackColor = System.Drawing.Color.Transparent;

        }

        private void easy_button_Click(object sender, EventArgs e)
        {
            Facil facil = new Facil();
            facil.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void medium_button_Click(object sender, EventArgs e)
        {
            Medio medio = new Medio();
            medio.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void hard_button_Click(object sender, EventArgs e)
        {
            Dificil dificil = new Dificil();
            dificil.Show();
            this.Hide();                                


        }
    }
}
