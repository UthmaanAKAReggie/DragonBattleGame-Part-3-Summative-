namespace DragonBattle_StartForm_
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.grpPlayer1 = new System.Windows.Forms.GroupBox();
            this.btnSavePlayer1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdoP1Wind = new System.Windows.Forms.RadioButton();
            this.rdoP1Earth = new System.Windows.Forms.RadioButton();
            this.rdoP1Ice = new System.Windows.Forms.RadioButton();
            this.rdoP1Fire = new System.Windows.Forms.RadioButton();
            this.txtPlayer1Name = new System.Windows.Forms.TextBox();
            this.txtDragon1Name = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grpPlayer2 = new System.Windows.Forms.GroupBox();
            this.btnSavePlayer2 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rdoP2Wind = new System.Windows.Forms.RadioButton();
            this.rdoP2Earth = new System.Windows.Forms.RadioButton();
            this.rdoP2Ice = new System.Windows.Forms.RadioButton();
            this.rdoP2Fire = new System.Windows.Forms.RadioButton();
            this.txtPlayer2Name = new System.Windows.Forms.TextBox();
            this.txtDragon2Name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblDragonStats = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.grpPlayer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpPlayer2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPlayer1
            // 
            this.grpPlayer1.BackColor = System.Drawing.Color.Transparent;
            this.grpPlayer1.Controls.Add(this.btnSavePlayer1);
            this.grpPlayer1.Controls.Add(this.groupBox2);
            this.grpPlayer1.Controls.Add(this.txtPlayer1Name);
            this.grpPlayer1.Controls.Add(this.txtDragon1Name);
            this.grpPlayer1.Controls.Add(this.label2);
            this.grpPlayer1.Controls.Add(this.label1);
            this.grpPlayer1.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPlayer1.ForeColor = System.Drawing.SystemColors.Control;
            this.grpPlayer1.Location = new System.Drawing.Point(22, 23);
            this.grpPlayer1.Name = "grpPlayer1";
            this.grpPlayer1.Size = new System.Drawing.Size(482, 412);
            this.grpPlayer1.TabIndex = 0;
            this.grpPlayer1.TabStop = false;
            this.grpPlayer1.Text = "Player 1";
            // 
            // btnSavePlayer1
            // 
            this.btnSavePlayer1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnSavePlayer1.Location = new System.Drawing.Point(9, 322);
            this.btnSavePlayer1.Name = "btnSavePlayer1";
            this.btnSavePlayer1.Size = new System.Drawing.Size(432, 51);
            this.btnSavePlayer1.TabIndex = 1;
            this.btnSavePlayer1.Text = "Save";
            this.btnSavePlayer1.UseVisualStyleBackColor = true;
            this.btnSavePlayer1.Click += new System.EventHandler(this.btnSavePlayer1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdoP1Wind);
            this.groupBox2.Controls.Add(this.rdoP1Earth);
            this.groupBox2.Controls.Add(this.rdoP1Ice);
            this.groupBox2.Controls.Add(this.rdoP1Fire);
            this.groupBox2.Location = new System.Drawing.Point(9, 119);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(432, 197);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dragon Type";
            // 
            // rdoP1Wind
            // 
            this.rdoP1Wind.AutoSize = true;
            this.rdoP1Wind.ForeColor = System.Drawing.Color.FloralWhite;
            this.rdoP1Wind.Location = new System.Drawing.Point(19, 97);
            this.rdoP1Wind.Name = "rdoP1Wind";
            this.rdoP1Wind.Size = new System.Drawing.Size(116, 23);
            this.rdoP1Wind.TabIndex = 1;
            this.rdoP1Wind.TabStop = true;
            this.rdoP1Wind.Text = "Wind Dragon";
            this.rdoP1Wind.UseVisualStyleBackColor = true;
            // 
            // rdoP1Earth
            // 
            this.rdoP1Earth.AutoSize = true;
            this.rdoP1Earth.ForeColor = System.Drawing.Color.ForestGreen;
            this.rdoP1Earth.Location = new System.Drawing.Point(19, 130);
            this.rdoP1Earth.Name = "rdoP1Earth";
            this.rdoP1Earth.Size = new System.Drawing.Size(115, 23);
            this.rdoP1Earth.TabIndex = 2;
            this.rdoP1Earth.TabStop = true;
            this.rdoP1Earth.Text = "Earth Dragon";
            this.rdoP1Earth.UseVisualStyleBackColor = true;
            // 
            // rdoP1Ice
            // 
            this.rdoP1Ice.AutoSize = true;
            this.rdoP1Ice.ForeColor = System.Drawing.Color.Cyan;
            this.rdoP1Ice.Location = new System.Drawing.Point(19, 65);
            this.rdoP1Ice.Name = "rdoP1Ice";
            this.rdoP1Ice.Size = new System.Drawing.Size(100, 23);
            this.rdoP1Ice.TabIndex = 3;
            this.rdoP1Ice.TabStop = true;
            this.rdoP1Ice.Text = "Ice Dragon";
            this.rdoP1Ice.UseVisualStyleBackColor = true;
            // 
            // rdoP1Fire
            // 
            this.rdoP1Fire.AutoSize = true;
            this.rdoP1Fire.ForeColor = System.Drawing.Color.IndianRed;
            this.rdoP1Fire.Location = new System.Drawing.Point(19, 32);
            this.rdoP1Fire.Name = "rdoP1Fire";
            this.rdoP1Fire.Size = new System.Drawing.Size(106, 23);
            this.rdoP1Fire.TabIndex = 4;
            this.rdoP1Fire.TabStop = true;
            this.rdoP1Fire.Text = "Fire Dragon";
            this.rdoP1Fire.UseVisualStyleBackColor = true;
            // 
            // txtPlayer1Name
            // 
            this.txtPlayer1Name.Location = new System.Drawing.Point(147, 23);
            this.txtPlayer1Name.Name = "txtPlayer1Name";
            this.txtPlayer1Name.Size = new System.Drawing.Size(237, 25);
            this.txtPlayer1Name.TabIndex = 3;
            // 
            // txtDragon1Name
            // 
            this.txtDragon1Name.Location = new System.Drawing.Point(147, 66);
            this.txtDragon1Name.Name = "txtDragon1Name";
            this.txtDragon1Name.Size = new System.Drawing.Size(237, 25);
            this.txtDragon1Name.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Dragon Name:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Player Name:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // grpPlayer2
            // 
            this.grpPlayer2.BackColor = System.Drawing.Color.Transparent;
            this.grpPlayer2.Controls.Add(this.btnSavePlayer2);
            this.grpPlayer2.Controls.Add(this.groupBox3);
            this.grpPlayer2.Controls.Add(this.txtPlayer2Name);
            this.grpPlayer2.Controls.Add(this.txtDragon2Name);
            this.grpPlayer2.Controls.Add(this.label3);
            this.grpPlayer2.Controls.Add(this.label4);
            this.grpPlayer2.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPlayer2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.grpPlayer2.Location = new System.Drawing.Point(530, 23);
            this.grpPlayer2.Name = "grpPlayer2";
            this.grpPlayer2.Size = new System.Drawing.Size(482, 412);
            this.grpPlayer2.TabIndex = 1;
            this.grpPlayer2.TabStop = false;
            this.grpPlayer2.Text = "Player 2";
            // 
            // btnSavePlayer2
            // 
            this.btnSavePlayer2.ForeColor = System.Drawing.SystemColors.Desktop;
            this.btnSavePlayer2.Location = new System.Drawing.Point(9, 322);
            this.btnSavePlayer2.Name = "btnSavePlayer2";
            this.btnSavePlayer2.Size = new System.Drawing.Size(432, 51);
            this.btnSavePlayer2.TabIndex = 1;
            this.btnSavePlayer2.Text = "Save";
            this.btnSavePlayer2.UseVisualStyleBackColor = true;
            this.btnSavePlayer2.Click += new System.EventHandler(this.btnSavePlayer2_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rdoP2Wind);
            this.groupBox3.Controls.Add(this.rdoP2Earth);
            this.groupBox3.Controls.Add(this.rdoP2Ice);
            this.groupBox3.Controls.Add(this.rdoP2Fire);
            this.groupBox3.Location = new System.Drawing.Point(9, 119);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(432, 197);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Dragon Type";
            // 
            // rdoP2Wind
            // 
            this.rdoP2Wind.AutoSize = true;
            this.rdoP2Wind.ForeColor = System.Drawing.Color.FloralWhite;
            this.rdoP2Wind.Location = new System.Drawing.Point(19, 97);
            this.rdoP2Wind.Name = "rdoP2Wind";
            this.rdoP2Wind.Size = new System.Drawing.Size(116, 23);
            this.rdoP2Wind.TabIndex = 1;
            this.rdoP2Wind.TabStop = true;
            this.rdoP2Wind.Text = "Wind Dragon";
            this.rdoP2Wind.UseVisualStyleBackColor = true;
            // 
            // rdoP2Earth
            // 
            this.rdoP2Earth.AutoSize = true;
            this.rdoP2Earth.ForeColor = System.Drawing.Color.ForestGreen;
            this.rdoP2Earth.Location = new System.Drawing.Point(19, 130);
            this.rdoP2Earth.Name = "rdoP2Earth";
            this.rdoP2Earth.Size = new System.Drawing.Size(115, 23);
            this.rdoP2Earth.TabIndex = 2;
            this.rdoP2Earth.TabStop = true;
            this.rdoP2Earth.Text = "Earth Dragon";
            this.rdoP2Earth.UseVisualStyleBackColor = true;
            // 
            // rdoP2Ice
            // 
            this.rdoP2Ice.AutoSize = true;
            this.rdoP2Ice.ForeColor = System.Drawing.Color.Cyan;
            this.rdoP2Ice.Location = new System.Drawing.Point(19, 65);
            this.rdoP2Ice.Name = "rdoP2Ice";
            this.rdoP2Ice.Size = new System.Drawing.Size(100, 23);
            this.rdoP2Ice.TabIndex = 3;
            this.rdoP2Ice.TabStop = true;
            this.rdoP2Ice.Text = "Ice Dragon";
            this.rdoP2Ice.UseVisualStyleBackColor = true;
            // 
            // rdoP2Fire
            // 
            this.rdoP2Fire.AutoSize = true;
            this.rdoP2Fire.ForeColor = System.Drawing.Color.IndianRed;
            this.rdoP2Fire.Location = new System.Drawing.Point(19, 32);
            this.rdoP2Fire.Name = "rdoP2Fire";
            this.rdoP2Fire.Size = new System.Drawing.Size(106, 23);
            this.rdoP2Fire.TabIndex = 4;
            this.rdoP2Fire.TabStop = true;
            this.rdoP2Fire.Text = "Fire Dragon";
            this.rdoP2Fire.UseVisualStyleBackColor = true;
            // 
            // txtPlayer2Name
            // 
            this.txtPlayer2Name.Location = new System.Drawing.Point(147, 23);
            this.txtPlayer2Name.Name = "txtPlayer2Name";
            this.txtPlayer2Name.Size = new System.Drawing.Size(237, 25);
            this.txtPlayer2Name.TabIndex = 3;
            // 
            // txtDragon2Name
            // 
            this.txtDragon2Name.Location = new System.Drawing.Point(147, 66);
            this.txtDragon2Name.Name = "txtDragon2Name";
            this.txtDragon2Name.Size = new System.Drawing.Size(237, 25);
            this.txtDragon2Name.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Dragon Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Player Name:";
            // 
            // lblDragonStats
            // 
            this.lblDragonStats.AutoSize = true;
            this.lblDragonStats.BackColor = System.Drawing.Color.Transparent;
            this.lblDragonStats.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDragonStats.ForeColor = System.Drawing.SystemColors.Control;
            this.lblDragonStats.Location = new System.Drawing.Point(1082, 36);
            this.lblDragonStats.Name = "lblDragonStats";
            this.lblDragonStats.Size = new System.Drawing.Size(99, 19);
            this.lblDragonStats.TabIndex = 2;
            this.lblDragonStats.Text = "Dragon Stats:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Cyan;
            this.label5.Location = new System.Drawing.Point(1082, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(180, 95);
            this.label5.TabIndex = 3;
            this.label5.Text = "Ice Dragon\nHP: 30\nAttack Damage: 4\nSpecial Attack Damage: 9\nBlock Damage: 5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.IndianRed;
            this.label6.Location = new System.Drawing.Point(1082, 176);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(188, 95);
            this.label6.TabIndex = 4;
            this.label6.Text = "Fire Dragon\nHP: 20\nAttack Damage: 5\nSpecial Attack Damage: 12\nBlock Damage: 4";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FloralWhite;
            this.label7.Location = new System.Drawing.Point(1082, 292);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(180, 95);
            this.label7.TabIndex = 5;
            this.label7.Text = "Wind Dragon\nHP: 40\nAttack Damage: 3\nSpecial Attack Damage: 7\nBlock Damage: 5";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.ForestGreen;
            this.label8.Location = new System.Drawing.Point(1082, 400);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(180, 95);
            this.label8.TabIndex = 6;
            this.label8.Text = "Earth Dragon\nHP: 50\nAttack Damage: 2\nSpecial Attack Damage: 5\nBlock Damage: 6";
            // 
            // btnStartGame
            // 
            this.btnStartGame.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnStartGame.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartGame.Location = new System.Drawing.Point(22, 466);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(990, 77);
            this.btnStartGame.TabIndex = 7;
            this.btnStartGame.Text = "Start Game";
            this.btnStartGame.UseVisualStyleBackColor = false;
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1314, 569);
            this.Controls.Add(this.btnStartGame);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblDragonStats);
            this.Controls.Add(this.grpPlayer2);
            this.Controls.Add(this.grpPlayer1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.grpPlayer1.ResumeLayout(false);
            this.grpPlayer1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpPlayer2.ResumeLayout(false);
            this.grpPlayer2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPlayer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPlayer1Name;
        private System.Windows.Forms.TextBox txtDragon1Name;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdoP1Fire;
        private System.Windows.Forms.RadioButton rdoP1Wind;
        private System.Windows.Forms.RadioButton rdoP1Earth;
        private System.Windows.Forms.RadioButton rdoP1Ice;
        private System.Windows.Forms.Button btnSavePlayer1;
        private System.Windows.Forms.GroupBox grpPlayer2;
        private System.Windows.Forms.Button btnSavePlayer2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton rdoP2Wind;
        private System.Windows.Forms.RadioButton rdoP2Earth;
        private System.Windows.Forms.RadioButton rdoP2Ice;
        private System.Windows.Forms.RadioButton rdoP2Fire;
        private System.Windows.Forms.TextBox txtPlayer2Name;
        private System.Windows.Forms.TextBox txtDragon2Name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblDragonStats;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnStartGame;
    }
}

