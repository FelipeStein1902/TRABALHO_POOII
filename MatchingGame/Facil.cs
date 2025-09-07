namespace MatchingGame
{
    public partial class Facil : Form
    {
        Image[] pokemon = {
            Properties.Resources.abra,
            Properties.Resources.articuno,
            Properties.Resources.bellsprout,
            Properties.Resources.bulbasaur,
            Properties.Resources.caterpie,
            Properties.Resources.charmander,
            Properties.Resources.charmander__2_,
            Properties.Resources.dratini,
            Properties.Resources.eevee,
            Properties.Resources.jigglypuff,
            Properties.Resources.mankey,
            Properties.Resources.meowth,
            Properties.Resources.mew,
            Properties.Resources.pidgey,
            Properties.Resources.pikachu,
            Properties.Resources.psyduck,
            Properties.Resources.rattata,
            Properties.Resources.snorlax,
            Properties.Resources.squirtle,
            Properties.Resources.venonat,
            Properties.Resources.weedle
        };

        int[] index = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5 };
        Button firstPokemon;
        int firstIndex, found, movement;

        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private int elapsedSeconds = 0;
        private bool timerStarted = false;

        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            found = 0;
            movement = 0;
            tableLayoutPanel1.Enabled = true;
            ajudaToolStripMenuItem.Enabled = true;

            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button)
                {
                    button.Visible = true;
                    button.Enabled = true;
                    button.BackgroundImage = null;
                }
            }

            updateCards();

            // Reinicia o contador e o estado do timer
            elapsedSeconds = 0;
            timerStarted = false;
            AtualizarDuracaoNaUI();
            gameTimer.Stop();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            updateCards();
        }

        private void updateCards()
        {
            Random rnd = new Random();
            for (int i = 0; i < index.Length; i++)
            {
                int number = rnd.Next(0, index.Length);
                int temp = index[i];
                index[i] = index[number];
                index[number] = temp;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Inicia o timer ao clicar na primeira carta
            if (!timerStarted)
            {
                gameTimer.Start();
                timerStarted = true;
            }

            Button button = (Button)sender;
            button.Enabled = false;

            int buttonNo = int.Parse(button.Name.Substring(6));
            if (buttonNo < 1 || buttonNo > index.Length)
            {
                MessageBox.Show("Botão inválido ou fora do intervalo permitido.");
                button.Enabled = true;
                return;
            }

            int indexNo = index[buttonNo - 1];
            button.BackgroundImage = pokemon[indexNo];
            button.Refresh();

            if (firstPokemon == null)
            {
                firstPokemon = button;
                firstIndex = indexNo;
                movement++;
            }
            else
            {
                System.Threading.Thread.Sleep(1000);

                if (firstIndex == indexNo)
                {
                    firstPokemon.Enabled = false;
                    button.Enabled = false;
                    found++;

                    if (found == 6)
                    {
                        int minutos = elapsedSeconds / 60;
                        int segundos = elapsedSeconds % 60;

                        MessageBox.Show(
                            "Parabéns! Você ganhou!\n" +
                            "Número de tentativas: " + movement +
                            $"\nDuração: {minutos:D2}:{segundos:D2}"
                        );

                        tableLayoutPanel1.Enabled = false;
                        gameTimer.Stop();
                    }

                }
                else
                {
                    firstPokemon.BackgroundImage = null;
                    button.BackgroundImage = null;
                    firstPokemon.Enabled = true;
                    button.Enabled = true;
                }

                firstPokemon = null;
            }
        }

        public Facil()
        {
            InitializeComponent();
            updateCards();

            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            AtualizarDuracaoNaUI();
        }

        private void AtualizarDuracaoNaUI()
        {
            int minutos = elapsedSeconds / 60;
            int segundos = elapsedSeconds % 60;
            duraçãoToolStripMenuItem.Text = $"{minutos:D2}:{segundos:D2}";
        }

        private void Back_button_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        

        private void retornarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        private async void ajudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button && button.Enabled)
                {
                    int buttonNo = int.Parse(button.Name.Substring(6));
                    int indexNo = index[buttonNo - 1];
                    button.BackgroundImage = pokemon[indexNo];
                }
            }

            await Task.Delay(1000);

            foreach (Control control in tableLayoutPanel1.Controls)
            {
                if (control is Button button && button.Enabled)
                {
                    button.BackgroundImage = null;
                }
            }

            ajudaToolStripMenuItem.Enabled = false;
        }

        private void duraçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int minutos = elapsedSeconds / 60;
            int segundos = elapsedSeconds % 60;
            MessageBox.Show($"Tempo atual: {minutos:D2}:{segundos:D2}", "Tempo de Jogo");
        }
    }
}

