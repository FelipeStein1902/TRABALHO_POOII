namespace MatchingGame
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            easy_button = new Button();
            label1 = new Label();
            Menu_text = new Label();
            medium_button = new Button();
            hard_button = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // easy_button
            // 
            easy_button.BackColor = Color.FromArgb(192, 255, 192);
            easy_button.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            easy_button.Location = new Point(639, 212);
            easy_button.Name = "easy_button";
            easy_button.Size = new Size(151, 62);
            easy_button.TabIndex = 0;
            easy_button.Text = "Fácil";
            easy_button.UseVisualStyleBackColor = false;
            easy_button.Click += easy_button_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 61);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 3;
            // 
            // Menu_text
            // 
            Menu_text.AutoSize = true;
            Menu_text.BackColor = SystemColors.InactiveCaption;
            Menu_text.Font = new Font("Microsoft Sans Serif", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Menu_text.Location = new Point(524, 96);
            Menu_text.Name = "Menu_text";
            Menu_text.Size = new Size(373, 42);
            Menu_text.TabIndex = 4;
            Menu_text.Text = "JOGO DA MEMÓRIA";
            Menu_text.Click += label2_Click;
            // 
            // medium_button
            // 
            medium_button.BackColor = Color.FromArgb(255, 255, 128);
            medium_button.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            medium_button.Location = new Point(639, 294);
            medium_button.Name = "medium_button";
            medium_button.Size = new Size(151, 62);
            medium_button.TabIndex = 5;
            medium_button.Text = "Médio";
            medium_button.UseVisualStyleBackColor = false;
            medium_button.Click += medium_button_Click;
            // 
            // hard_button
            // 
            hard_button.BackColor = Color.FromArgb(255, 128, 128);
            hard_button.Font = new Font("Segoe UI Emoji", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hard_button.Location = new Point(639, 374);
            hard_button.Name = "hard_button";
            hard_button.Size = new Size(151, 62);
            hard_button.TabIndex = 6;
            hard_button.Text = "Difícil";
            hard_button.UseVisualStyleBackColor = false;
            hard_button.Click += hard_button_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1447, 641);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1445, 634);
            Controls.Add(hard_button);
            Controls.Add(medium_button);
            Controls.Add(Menu_text);
            Controls.Add(label1);
            Controls.Add(easy_button);
            Controls.Add(pictureBox1);
            Name = "Menu";
            Text = "Menu";
            Load += Menu_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button easy_button;
        private Label label1;
        private Label Menu_text;
        private Button medium_button;
        private Button hard_button;
        private PictureBox pictureBox1;
    }
}