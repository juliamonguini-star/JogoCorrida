namespace JogoCorridaWinFormsApp
{
    partial class formInicio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonFacil = new Button();
            buttonMedio = new Button();
            buttonDificil = new Button();
            buttonSair = new Button();
            labelSelectNivel = new Label();
            SuspendLayout();
            // 
            // buttonFacil
            // 
            buttonFacil.BackColor = SystemColors.GradientInactiveCaption;
            buttonFacil.Location = new Point(113, 240);
            buttonFacil.Name = "buttonFacil";
            buttonFacil.Size = new Size(159, 50);
            buttonFacil.TabIndex = 0;
            buttonFacil.Text = "Fácil";
            buttonFacil.UseVisualStyleBackColor = false;
            buttonFacil.Click += buttonFacil_Click;
            // 
            // buttonMedio
            // 
            buttonMedio.BackColor = SystemColors.GradientActiveCaption;
            buttonMedio.Location = new Point(312, 240);
            buttonMedio.Name = "buttonMedio";
            buttonMedio.Size = new Size(159, 50);
            buttonMedio.TabIndex = 1;
            buttonMedio.Text = "Médio";
            buttonMedio.UseVisualStyleBackColor = false;
            buttonMedio.Click += buttonMedio_Click;
            // 
            // buttonDificil
            // 
            buttonDificil.BackColor = SystemColors.ActiveCaption;
            buttonDificil.Location = new Point(514, 240);
            buttonDificil.Name = "buttonDificil";
            buttonDificil.Size = new Size(159, 50);
            buttonDificil.TabIndex = 2;
            buttonDificil.Text = "Difícil";
            buttonDificil.UseVisualStyleBackColor = false;
            buttonDificil.Click += buttonDificil_Click;
            // 
            // buttonSair
            // 
            buttonSair.BackColor = SystemColors.Desktop;
            buttonSair.Location = new Point(341, 343);
            buttonSair.Name = "buttonSair";
            buttonSair.Size = new Size(94, 29);
            buttonSair.TabIndex = 3;
            buttonSair.Text = "Sair";
            buttonSair.UseVisualStyleBackColor = false;
            buttonSair.Click += buttonSair_Click;
            // 
            // labelSelectNivel
            // 
            labelSelectNivel.AutoSize = true;
            labelSelectNivel.Location = new Point(323, 148);
            labelSelectNivel.Name = "labelSelectNivel";
            labelSelectNivel.Size = new Size(133, 20);
            labelSelectNivel.TabIndex = 4;
            labelSelectNivel.Text = "Selecione um nível";
            labelSelectNivel.TextAlign = ContentAlignment.MiddleRight;
            labelSelectNivel.Click += labelSelectNivel_Click;
            // 
            // formInicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelSelectNivel);
            Controls.Add(buttonSair);
            Controls.Add(buttonDificil);
            Controls.Add(buttonMedio);
            Controls.Add(buttonFacil);
            Name = "formInicio";
            Text = "formInicio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonFacil;
        private Button buttonMedio;
        private Button buttonDificil;
        private Button buttonSair;
        private Label labelSelectNivel;
    }
}