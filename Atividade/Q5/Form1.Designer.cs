namespace Q5
{
    partial class Form1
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
            txtNome = new Label();
            txtnovaspessoas = new TextBox();
            txtIdade = new Label();
            txtNovasIdades = new TextBox();
            btnAdicionar = new Button();
            Lstpessoas = new ListBox();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.AutoSize = true;
            txtNome.Location = new Point(127, 58);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(40, 15);
            txtNome.TabIndex = 0;
            txtNome.Text = "Nome";
            // 
            // txtnovaspessoas
            // 
            txtnovaspessoas.Location = new Point(102, 76);
            txtnovaspessoas.Name = "txtnovaspessoas";
            txtnovaspessoas.Size = new Size(100, 23);
            txtnovaspessoas.TabIndex = 1;
            // 
            // txtIdade
            // 
            txtIdade.AutoSize = true;
            txtIdade.Location = new Point(127, 115);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(36, 15);
            txtIdade.TabIndex = 2;
            txtIdade.Text = "Idade";
            txtIdade.Click += label2_Click;
            // 
            // txtNovasIdades
            // 
            txtNovasIdades.Location = new Point(102, 142);
            txtNovasIdades.Name = "txtNovasIdades";
            txtNovasIdades.Size = new Size(100, 23);
            txtNovasIdades.TabIndex = 3;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(116, 188);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(75, 23);
            btnAdicionar.TabIndex = 4;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // Lstpessoas
            // 
            Lstpessoas.FormattingEnabled = true;
            Lstpessoas.ItemHeight = 15;
            Lstpessoas.Location = new Point(67, 232);
            Lstpessoas.Name = "Lstpessoas";
            Lstpessoas.Size = new Size(171, 124);
            Lstpessoas.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 450);
            Controls.Add(Lstpessoas);
            Controls.Add(btnAdicionar);
            Controls.Add(txtNovasIdades);
            Controls.Add(txtIdade);
            Controls.Add(txtnovaspessoas);
            Controls.Add(txtNome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtNome;
        private TextBox txtnovaspessoas;
        private Label txtIdade;
        private TextBox txtNovasIdades;
        private Button btnAdicionar;
        private ListBox Lstpessoas;
    }
}
