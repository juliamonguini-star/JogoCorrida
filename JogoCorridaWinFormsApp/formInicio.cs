using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JogoCorridaWinFormsApp
{
    public partial class formInicio : Form
    {
        public formInicio()
        {
            InitializeComponent();
        }

        private void labelSelectNivel_Click(object sender, EventArgs e)
        {

        }

        private void buttonFacil_Click(object sender, EventArgs e)
        {
            var jogo = new Pista("Fácil");
            jogo.ShowDialog();

        }
        private void buttonMedio_Click(object sender, EventArgs e)
        {
            var jogo = new Pista("Médio");
            jogo.ShowDialog();
        }

        private void buttonDificil_Click(object sender, EventArgs e)
        {
            var jogo = new Pista("Difícil");
            jogo.ShowDialog();
        }
        private void buttonSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        }
    }
