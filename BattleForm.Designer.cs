namespace DragonBattle_StartForm_
{
    partial class BattleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BattleForm));
            this.lblTurnTitle = new System.Windows.Forms.Label();
            this.grpCurrentDragon = new System.Windows.Forms.GroupBox();
            this.lblCurrentDragon = new System.Windows.Forms.Label();
            this.btnBlock = new System.Windows.Forms.Button();
            this.btnSpecialAttack = new System.Windows.Forms.Button();
            this.btnAttack = new System.Windows.Forms.Button();
            this.lblCurrentHP = new System.Windows.Forms.Label();
            this.grpOpponent = new System.Windows.Forms.GroupBox();
            this.lblOpponentHP = new System.Windows.Forms.Label();
            this.lblOpponentDragon = new System.Windows.Forms.Label();
            this.grpBattleLog = new System.Windows.Forms.GroupBox();
            this.txtBattleLog = new System.Windows.Forms.TextBox();
            this.btnRest = new System.Windows.Forms.Button();
            this.grpCurrentDragon.SuspendLayout();
            this.grpOpponent.SuspendLayout();
            this.grpBattleLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTurnTitle
            // 
            this.lblTurnTitle.AutoSize = true;
            this.lblTurnTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTurnTitle.Name = "lblTurnTitle";
            this.lblTurnTitle.Size = new System.Drawing.Size(77, 13);
            this.lblTurnTitle.TabIndex = 0;
            this.lblTurnTitle.Text = "Player 1\'s Turn";
            // 
            // grpCurrentDragon
            // 
            this.grpCurrentDragon.BackColor = System.Drawing.Color.Transparent;
            this.grpCurrentDragon.Controls.Add(this.btnRest);
            this.grpCurrentDragon.Controls.Add(this.lblCurrentDragon);
            this.grpCurrentDragon.Controls.Add(this.btnBlock);
            this.grpCurrentDragon.Controls.Add(this.btnSpecialAttack);
            this.grpCurrentDragon.Controls.Add(this.btnAttack);
            this.grpCurrentDragon.Controls.Add(this.lblCurrentHP);
            this.grpCurrentDragon.Location = new System.Drawing.Point(15, 41);
            this.grpCurrentDragon.Name = "grpCurrentDragon";
            this.grpCurrentDragon.Size = new System.Drawing.Size(343, 277);
            this.grpCurrentDragon.TabIndex = 1;
            this.grpCurrentDragon.TabStop = false;
            this.grpCurrentDragon.Text = "Blaster, the Fire Dragon\'s Turn";
            // 
            // lblCurrentDragon
            // 
            this.lblCurrentDragon.AutoSize = true;
            this.lblCurrentDragon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentDragon.Location = new System.Drawing.Point(12, 35);
            this.lblCurrentDragon.Name = "lblCurrentDragon";
            this.lblCurrentDragon.Size = new System.Drawing.Size(56, 16);
            this.lblCurrentDragon.TabIndex = 4;
            this.lblCurrentDragon.Text = "Blaster";
            // 
            // btnBlock
            // 
            this.btnBlock.Location = new System.Drawing.Point(6, 203);
            this.btnBlock.Name = "btnBlock";
            this.btnBlock.Size = new System.Drawing.Size(331, 62);
            this.btnBlock.TabIndex = 4;
            this.btnBlock.Text = "Block";
            this.btnBlock.UseVisualStyleBackColor = true;
            this.btnBlock.Click += new System.EventHandler(this.btnBlock_Click);
            // 
            // btnSpecialAttack
            // 
            this.btnSpecialAttack.Location = new System.Drawing.Point(6, 135);
            this.btnSpecialAttack.Name = "btnSpecialAttack";
            this.btnSpecialAttack.Size = new System.Drawing.Size(331, 62);
            this.btnSpecialAttack.TabIndex = 3;
            this.btnSpecialAttack.Text = "Special Attack";
            this.btnSpecialAttack.UseVisualStyleBackColor = true;
            this.btnSpecialAttack.Click += new System.EventHandler(this.btnSpecialAttack_Click);
            // 
            // btnAttack
            // 
            this.btnAttack.Location = new System.Drawing.Point(6, 67);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(331, 62);
            this.btnAttack.TabIndex = 2;
            this.btnAttack.Text = "Attack";
            this.btnAttack.UseVisualStyleBackColor = true;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // lblCurrentHP
            // 
            this.lblCurrentHP.AutoSize = true;
            this.lblCurrentHP.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentHP.Location = new System.Drawing.Point(105, 29);
            this.lblCurrentHP.Name = "lblCurrentHP";
            this.lblCurrentHP.Size = new System.Drawing.Size(72, 24);
            this.lblCurrentHP.TabIndex = 2;
            this.lblCurrentHP.Text = "HP: 15";
            // 
            // grpOpponent
            // 
            this.grpOpponent.BackColor = System.Drawing.Color.Transparent;
            this.grpOpponent.Controls.Add(this.lblOpponentHP);
            this.grpOpponent.Controls.Add(this.lblOpponentDragon);
            this.grpOpponent.Location = new System.Drawing.Point(459, 128);
            this.grpOpponent.Name = "grpOpponent";
            this.grpOpponent.Size = new System.Drawing.Size(272, 110);
            this.grpOpponent.TabIndex = 2;
            this.grpOpponent.TabStop = false;
            this.grpOpponent.Text = "Opponent: Clive";
            // 
            // lblOpponentHP
            // 
            this.lblOpponentHP.AutoSize = true;
            this.lblOpponentHP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpponentHP.Location = new System.Drawing.Point(101, 64);
            this.lblOpponentHP.Name = "lblOpponentHP";
            this.lblOpponentHP.Size = new System.Drawing.Size(83, 25);
            this.lblOpponentHP.TabIndex = 1;
            this.lblOpponentHP.Text = "HP: 10";
            // 
            // lblOpponentDragon
            // 
            this.lblOpponentDragon.AutoSize = true;
            this.lblOpponentDragon.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpponentDragon.Location = new System.Drawing.Point(59, 22);
            this.lblOpponentDragon.Name = "lblOpponentDragon";
            this.lblOpponentDragon.Size = new System.Drawing.Size(177, 20);
            this.lblOpponentDragon.TabIndex = 0;
            this.lblOpponentDragon.Text = "Tidal, the Ice Dragon";
            // 
            // grpBattleLog
            // 
            this.grpBattleLog.Controls.Add(this.txtBattleLog);
            this.grpBattleLog.Location = new System.Drawing.Point(15, 338);
            this.grpBattleLog.Name = "grpBattleLog";
            this.grpBattleLog.Size = new System.Drawing.Size(773, 169);
            this.grpBattleLog.TabIndex = 3;
            this.grpBattleLog.TabStop = false;
            this.grpBattleLog.Text = "Battle Log";
            // 
            // txtBattleLog
            // 
            this.txtBattleLog.Location = new System.Drawing.Point(15, 33);
            this.txtBattleLog.Multiline = true;
            this.txtBattleLog.Name = "txtBattleLog";
            this.txtBattleLog.ReadOnly = true;
            this.txtBattleLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBattleLog.Size = new System.Drawing.Size(738, 20);
            this.txtBattleLog.TabIndex = 0;
            // 
            // btnRest
            // 
            this.btnRest.Location = new System.Drawing.Point(6, 59);
            this.btnRest.Name = "btnRest";
            this.btnRest.Size = new System.Drawing.Size(331, 215);
            this.btnRest.TabIndex = 4;
            this.btnRest.Text = "Rest";
            this.btnRest.UseVisualStyleBackColor = true;
            this.btnRest.Visible = false;
            this.btnRest.Click += new System.EventHandler(this.btnRest_Click);
            // 
            // BattleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 538);
            this.Controls.Add(this.grpBattleLog);
            this.Controls.Add(this.grpOpponent);
            this.Controls.Add(this.grpCurrentDragon);
            this.Controls.Add(this.lblTurnTitle);
            this.Name = "BattleForm";
            this.Text = "BattleForm";
            this.Load += new System.EventHandler(this.btnBlock_Click);
            this.grpCurrentDragon.ResumeLayout(false);
            this.grpCurrentDragon.PerformLayout();
            this.grpOpponent.ResumeLayout(false);
            this.grpOpponent.PerformLayout();
            this.grpBattleLog.ResumeLayout(false);
            this.grpBattleLog.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTurnTitle;
        private System.Windows.Forms.GroupBox grpCurrentDragon;
        private System.Windows.Forms.Label lblCurrentHP;
        private System.Windows.Forms.Button btnBlock;
        private System.Windows.Forms.Button btnSpecialAttack;
        private System.Windows.Forms.Button btnAttack;
        private System.Windows.Forms.GroupBox grpOpponent;
        private System.Windows.Forms.Label lblOpponentDragon;
        private System.Windows.Forms.Label lblOpponentHP;
        private System.Windows.Forms.GroupBox grpBattleLog;
        private System.Windows.Forms.TextBox txtBattleLog;
        private System.Windows.Forms.Label lblCurrentDragon;
        private System.Windows.Forms.Button btnRest;
    }
}