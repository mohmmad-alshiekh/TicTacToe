namespace TicTacToe
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.player1Name = new System.Windows.Forms.TextBox();
            this.player2Name = new System.Windows.Forms.TextBox();
            this.player1Symbol = new System.Windows.Forms.ListBox();
            this.player2Symbol = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.startGame = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.gameWithComputer = new System.Windows.Forms.ListBox();
            this.save = new System.Windows.Forms.Button();
            this.player1Counter = new System.Windows.Forms.Label();
            this.player2Counter = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(12, 194);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "player\'s 1  name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label2.Location = new System.Drawing.Point(10, 268);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(264, 34);
            this.label2.TabIndex = 1;
            this.label2.Text = "player\'s 2  name :";
            // 
            // player1Name
            // 
            this.player1Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.player1Name.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.player1Name.ForeColor = System.Drawing.Color.White;
            this.player1Name.Location = new System.Drawing.Point(270, 198);
            this.player1Name.MaxLength = 10;
            this.player1Name.Name = "player1Name";
            this.player1Name.Size = new System.Drawing.Size(143, 32);
            this.player1Name.TabIndex = 5;
            this.player1Name.Text = "player1";
            this.player1Name.TextChanged += new System.EventHandler(this.player1Name_TextChanged);
            // 
            // player2Name
            // 
            this.player2Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.player2Name.Enabled = false;
            this.player2Name.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.player2Name.ForeColor = System.Drawing.Color.White;
            this.player2Name.Location = new System.Drawing.Point(270, 270);
            this.player2Name.MaxLength = 10;
            this.player2Name.Name = "player2Name";
            this.player2Name.Size = new System.Drawing.Size(143, 32);
            this.player2Name.TabIndex = 3;
            this.player2Name.Text = "computer";
            this.player2Name.TextChanged += new System.EventHandler(this.player2Name_TextChanged);
            // 
            // player1Symbol
            // 
            this.player1Symbol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.player1Symbol.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.player1Symbol.ForeColor = System.Drawing.Color.White;
            this.player1Symbol.FormattingEnabled = true;
            this.player1Symbol.ItemHeight = 24;
            this.player1Symbol.Items.AddRange(new object[] {
            "x",
            "o"});
            this.player1Symbol.Location = new System.Drawing.Point(430, 200);
            this.player1Symbol.Name = "player1Symbol";
            this.player1Symbol.Size = new System.Drawing.Size(46, 28);
            this.player1Symbol.TabIndex = 4;
            this.player1Symbol.SelectedIndexChanged += new System.EventHandler(this.player1Symbol_SelectedIndexChanged);
            // 
            // player2Symbol
            // 
            this.player2Symbol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.player2Symbol.Cursor = System.Windows.Forms.Cursors.Default;
            this.player2Symbol.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.player2Symbol.ForeColor = System.Drawing.Color.White;
            this.player2Symbol.FormattingEnabled = true;
            this.player2Symbol.ItemHeight = 24;
            this.player2Symbol.Items.AddRange(new object[] {
            "x",
            "o"});
            this.player2Symbol.Location = new System.Drawing.Point(430, 268);
            this.player2Symbol.Name = "player2Symbol";
            this.player2Symbol.Size = new System.Drawing.Size(46, 28);
            this.player2Symbol.TabIndex = 5;
            this.player2Symbol.SelectedIndexChanged += new System.EventHandler(this.player2Symbol_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label3.Location = new System.Drawing.Point(12, 361);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(364, 48);
            this.label3.TabIndex = 6;
            this.label3.Text = "Who do you want to start playing? \r\n\r\n";
            // 
            // startGame
            // 
            this.startGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.startGame.Cursor = System.Windows.Forms.Cursors.Default;
            this.startGame.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startGame.ForeColor = System.Drawing.Color.White;
            this.startGame.FormattingEnabled = true;
            this.startGame.ItemHeight = 24;
            this.startGame.Items.AddRange(new object[] {
            "player1",
            "player2"});
            this.startGame.Location = new System.Drawing.Point(365, 361);
            this.startGame.Name = "startGame";
            this.startGame.Size = new System.Drawing.Size(111, 28);
            this.startGame.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label4.Location = new System.Drawing.Point(12, 458);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(395, 48);
            this.label4.TabIndex = 8;
            this.label4.Text = "Do you want to play with a computer?\r\n\r\n";
            // 
            // gameWithComputer
            // 
            this.gameWithComputer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.gameWithComputer.Cursor = System.Windows.Forms.Cursors.Default;
            this.gameWithComputer.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gameWithComputer.ForeColor = System.Drawing.Color.White;
            this.gameWithComputer.FormattingEnabled = true;
            this.gameWithComputer.ItemHeight = 24;
            this.gameWithComputer.Items.AddRange(new object[] {
            "yes",
            "no"});
            this.gameWithComputer.Location = new System.Drawing.Point(404, 458);
            this.gameWithComputer.Name = "gameWithComputer";
            this.gameWithComputer.Size = new System.Drawing.Size(72, 28);
            this.gameWithComputer.TabIndex = 9;
            this.gameWithComputer.SelectedIndexChanged += new System.EventHandler(this.gameWithComputer_SelectedIndexChanged);
            // 
            // save
            // 
            this.save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.save.ForeColor = System.Drawing.Color.White;
            this.save.Location = new System.Drawing.Point(188, 546);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(120, 37);
            this.save.TabIndex = 12;
            this.save.Text = "save";
            this.save.UseVisualStyleBackColor = false;
            this.save.Click += new System.EventHandler(this.save_Click);
            // 
            // player1Counter
            // 
            this.player1Counter.AutoSize = true;
            this.player1Counter.BackColor = System.Drawing.Color.Transparent;
            this.player1Counter.ForeColor = System.Drawing.Color.White;
            this.player1Counter.Location = new System.Drawing.Point(376, 233);
            this.player1Counter.Name = "player1Counter";
            this.player1Counter.Size = new System.Drawing.Size(37, 17);
            this.player1Counter.TabIndex = 13;
            this.player1Counter.Text = "7/10\n";
            // 
            // player2Counter
            // 
            this.player2Counter.AutoSize = true;
            this.player2Counter.BackColor = System.Drawing.Color.Transparent;
            this.player2Counter.ForeColor = System.Drawing.Color.White;
            this.player2Counter.Location = new System.Drawing.Point(376, 305);
            this.player2Counter.Name = "player2Counter";
            this.player2Counter.Size = new System.Drawing.Size(37, 17);
            this.player2Counter.TabIndex = 14;
            this.player2Counter.Text = "8/10\n";
            // 
            // SettingsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(489, 604);
            this.Controls.Add(this.player2Counter);
            this.Controls.Add(this.player2Name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.player1Name);
            this.Controls.Add(this.player1Counter);
            this.Controls.Add(this.save);
            this.Controls.Add(this.gameWithComputer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.startGame);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.player2Symbol);
            this.Controls.Add(this.player1Symbol);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox player1Name;
        private System.Windows.Forms.TextBox player2Name;
        private System.Windows.Forms.ListBox player1Symbol;
        private System.Windows.Forms.ListBox player2Symbol;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox startGame;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox gameWithComputer;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.Label player1Counter;
        private System.Windows.Forms.Label player2Counter;
    }
}