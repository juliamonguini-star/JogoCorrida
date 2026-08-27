using JogoCorrida;
using JogoCorridaWinFormsApp.Properties;
using System.Drawing.Text;
using System.Media;
using System.Resources;
using System.Windows.Forms;

namespace JogoCorridaWinFormsApp
{
    public partial class Pista : Form
    {
        Jogo jogo;
        DateTime temporUltimaMovimentacao = DateTime.Now;
        List<PictureBox> pictureBoxes = [];

        public Pista(string nivel) //método construtor que vai dar nascimento para o projeto
        {
            DoubleBuffered = true;
            InitializeComponent();

            TocarSomCorrida();

       
            jogo = new Jogo(); //aqui instanciamos o objeto jogo da classe Jogo
            jogo.Faixa1Inicio = 150;
            jogo.Faixa1Fim = 350;
            jogo.Faixa2Inicio = 400;
            jogo.Faixa2Fim = 600;

            jogo.IniciaJogo();
            jogo.Carro.PosicaoX = jogo.PosicionaObjeto(1);
            jogo.Carro.PosicaoY = 800;
            jogo.YMaximo = 900;

            if (nivel == "Fácil")
            {
                jogo.Velocidade = 200;
                jogo.ColisoesPermitidas = 3;
            }
            else if (nivel == "Médio")
            {
                jogo.Velocidade = 100;
                jogo.ColisoesPermitidas = 3;
            }
            else if (nivel == "Difícil")
            {
                jogo.Velocidade = 60;
                jogo.ColisoesPermitidas = 3;
            }

            var tempoUltimaMovimentaCarro = DateTime.Now;
            pictureBoxes = new List<PictureBox>();

            foreach (var obj in jogo.Obstaculos)
            {
                var picOb = new PictureBox();
                picOb.BackColor = Color.Transparent;
                picOb.SizeMode = PictureBoxSizeMode.StretchImage;
                picOb.Size = new Size(150, 150);
                picOb.Image = fotoObjeto.Image;
                pictureBoxes.Add(picOb);
                this.Controls.Add(picOb);
            }
            timerJogo.Enabled = true;
        }


        private void Pista_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                jogo.Carro.PosicaoX = jogo.PosicionaObjeto(1);
            }
            if (e.KeyCode == Keys.Right)
            {
                jogo.Carro.PosicaoX = jogo.PosicionaObjeto(2);
            }
        }

        private void timerJogo_Tick(object sender, EventArgs e)
        {
            picCarro.Location = new Point(jogo.Carro.PosicaoX, jogo.Carro.PosicaoY);

            if ((DateTime.Now - temporUltimaMovimentacao).Milliseconds >= jogo.Velocidade)
            {
                temporUltimaMovimentacao = DateTime.Now;
                jogo.MovimentaObstaculos();
            }

            for (int i = 0; i < jogo.Obstaculos.Count; i++)
            {
                var ob = jogo.Obstaculos[i];

                if (ob.PosicaoY >= -200)
                {
                    pictureBoxes[i].Location = new Point(ob.PosicaoX, ob.PosicaoY);
                }
            }

            if (jogo.ChecarColisao())
            {
                timerJogo.Enabled = false;
                TocarSomBatida();
                MessageBox.Show("Pei pei pei", "Fim de Jogo");
                Application.Restart();
            }
        }
        private void TocarSomCorrida()
        {
            SoundPlayer sp = new SoundPlayer();
            sp.SoundLocation = "C:\\Users\\julia\\Downloads\\gunsWelcomeJungleSom.wav";
            sp.PlayLooping();
        }

        private void TocarSomBatida()
        {
            SoundPlayer sp = new SoundPlayer();
            sp.SoundLocation = "C:\\Users\\julia\\Downloads\\escorregaSom.wav";
            sp.Play();
            Thread.Sleep(1000);
        }
    }
    }
