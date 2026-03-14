namespace Q2
{
    partial class cotacao
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cotacaoreal = new Label();
            txtCotacao = new TextBox();
            cotacaodolar = new Label();
            txtDolares = new TextBox();
            btnConverter = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // cotacaoreal
            // 
            cotacaoreal.AutoSize = true;
            cotacaoreal.Location = new Point(74, 121);
            cotacaoreal.Name = "cotacaoreal";
            cotacaoreal.Size = new Size(122, 15);
            cotacaoreal.TabIndex = 0;
            cotacaoreal.Text = "Cotação do dólar (R$)";
            // 
            // txtCotacao
            // 
            txtCotacao.Location = new Point(84, 166);
            txtCotacao.Name = "txtCotacao";
            txtCotacao.Size = new Size(100, 23);
            txtCotacao.TabIndex = 1;
            // 
            // cotacaodolar
            // 
            cotacaodolar.AutoSize = true;
            cotacaodolar.Location = new Point(212, 121);
            cotacaodolar.Name = "cotacaodolar";
            cotacaodolar.Size = new Size(166, 15);
            cotacaodolar.TabIndex = 2;
            cotacaodolar.Text = "“Quantidade em dólares (US$)";
            // 
            // txtDolares
            // 
            txtDolares.Location = new Point(240, 166);
            txtDolares.Name = "txtDolares";
            txtDolares.Size = new Size(100, 23);
            txtDolares.TabIndex = 3;
            // 
            // btnConverter
            // 
            btnConverter.Location = new Point(177, 227);
            btnConverter.Name = "btnConverter";
            btnConverter.Size = new Size(75, 23);
            btnConverter.TabIndex = 4;
            btnConverter.Text = "converter";
            btnConverter.UseVisualStyleBackColor = true;
            btnConverter.Click += btnConverter_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(199, 307);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(42, 15);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "-------";
            lblResultado.Click += lblResultado_Click;
            // 
            // cotacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 450);
            Controls.Add(lblResultado);
            Controls.Add(btnConverter);
            Controls.Add(txtDolares);
            Controls.Add(cotacaodolar);
            Controls.Add(txtCotacao);
            Controls.Add(cotacaoreal);
            Name = "cotacao";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label cotacaoreal;
        private TextBox txtCotacao;
        private Label cotacaodolar;
        private TextBox txtDolares;
        private Button btnConverter;
        private Label lblResultado;
    }
}
