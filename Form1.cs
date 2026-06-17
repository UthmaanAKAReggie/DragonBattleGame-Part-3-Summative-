using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DragonBattle_StartForm_
{
    public partial class Form1 : Form
    {
         
        // Q2.1 - Four arrays to store player data
        // String arrays: [0]=player name, [1]=dragon name, [2]=dragon type
        // Int arrays: [0]=HP, [1]=Attack, [2]=Special Attack, [3]=Block
         
        public string[] P1data = new string[3];
        public string[] P2data = new string[3];
        public int[] P1values = new int[4];
        public int[] P2values = new int[4];

         
        // Q2.2 - Constants for all four dragon stats and types
        // Each dragon has 5 constants: 1 string (name) and 4 integers (stats)
         

        // Fire Dragon constants
        const string FIRE_DRAG_NAME = "Fire Dragon";
        const int FIRE_DRAG_HP = 20;
        const int FIRE_DRAG_ATK = 5;
        const int FIRE_DRAG_SPATK = 12;
        const int FIRE_DRAG_BLOCK = 4;

        // Ice Dragon constants
        const string ICE_DRAG_NAME = "Ice Dragon";
        const int ICE_DRAG_HP = 30;
        const int ICE_DRAG_ATK = 4;
        const int ICE_DRAG_SPATK = 9;
        const int ICE_DRAG_BLOCK = 5;

        // Wind Dragon constants
        const string WIND_DRAG_NAME = "Wind Dragon";
        const int WIND_DRAG_HP = 40;
        const int WIND_DRAG_ATK = 3;
        const int WIND_DRAG_SPATK = 7;
        const int WIND_DRAG_BLOCK = 5;

        // Earth Dragon constants
        const string EARTH_DRAG_NAME = "Earth Dragon";
        const int EARTH_DRAG_HP = 50;
        const int EARTH_DRAG_ATK = 2;
        const int EARTH_DRAG_SPATK = 5;
        const int EARTH_DRAG_BLOCK = 6;

         
        // Part 1 code - keeping Player objects for compatibility
         
        private Player savedPlayer1;
        private Player savedPlayer2;

        public Form1()
        {
            InitializeComponent();
            LoadDragonStats();

            // Q2.4 - Start Game button initially disabled
            btnStartGame.Enabled = false;
        }

         
        // Load dragon stats display on form
         
        private void LoadDragonStats()
        {
            lblDragonStats.Text =
                "Dragon Stats:\r\n\r\n" +
                "Ice Dragon\r\n" +
                "30HP\r\n" +
                "4 Attack Damage\r\n" +
                "9 Special Attack Damage\r\n" +
                "5 Block Damage\r\n\r\n" +
                "Fire Dragon\r\n" +
                "20HP\r\n" +
                "5 Attack Damage\r\n" +
                "12 Special Attack Damage\r\n" +
                "4 Block Damage\r\n\r\n" +
                "Wind Dragon\r\n" +
                "40HP\r\n" +
                "3 Attack Damage\r\n" +
                "7 Special Attack Damage\r\n" +
                "5 Block Damage\r\n\r\n" +
                "Earth Dragon\r\n" +
                "50HP\r\n" +
                "2 Attack Damage\r\n" +
                "5 Special Attack Damage\r\n" +
                "6 Block Damage";
        }

         
        // Get dragon type from radio buttons for Player 1
         
        private string GetPlayer1DragonType()
        {
            if (rdoP1Fire.Checked) return "Fire Dragon";
            if (rdoP1Ice.Checked) return "Ice Dragon";
            if (rdoP1Wind.Checked) return "Wind Dragon";
            if (rdoP1Earth.Checked) return "Earth Dragon";
            return "";
        }

         
        // Get dragon type from radio buttons for Player 2
         
        private string GetPlayer2DragonType()
        {
            if (rdoP2Fire.Checked) return "Fire Dragon";
            if (rdoP2Ice.Checked) return "Ice Dragon";
            if (rdoP2Wind.Checked) return "Wind Dragon";
            if (rdoP2Earth.Checked) return "Earth Dragon";
            return "";
        }

         
        // Q2.3 - Generic saveValues() method
        // Receives parameters and is as generic as possible
        // Populates the arrays based on dragon selection
         
        public void saveValues(string playerName, string dragonName, string dragonType,
                               string[] dataArray, int[] valuesArray)
        {
            // Fill the string array with player data
            dataArray[0] = playerName;      // Player name
            dataArray[1] = dragonName;      // Dragon name
            dataArray[2] = dragonType;      // Dragon type

            // Fill the integer array with stats based on dragon type using constants
            switch (dragonType)
            {
                case "Fire Dragon":
                    valuesArray[0] = FIRE_DRAG_HP;
                    valuesArray[1] = FIRE_DRAG_ATK;
                    valuesArray[2] = FIRE_DRAG_SPATK;
                    valuesArray[3] = FIRE_DRAG_BLOCK;
                    break;

                case "Ice Dragon":
                    valuesArray[0] = ICE_DRAG_HP;
                    valuesArray[1] = ICE_DRAG_ATK;
                    valuesArray[2] = ICE_DRAG_SPATK;
                    valuesArray[3] = ICE_DRAG_BLOCK;
                    break;

                case "Wind Dragon":
                    valuesArray[0] = WIND_DRAG_HP;
                    valuesArray[1] = WIND_DRAG_ATK;
                    valuesArray[2] = WIND_DRAG_SPATK;
                    valuesArray[3] = WIND_DRAG_BLOCK;
                    break;

                case "Earth Dragon":
                    valuesArray[0] = EARTH_DRAG_HP;
                    valuesArray[1] = EARTH_DRAG_ATK;
                    valuesArray[2] = EARTH_DRAG_SPATK;
                    valuesArray[3] = EARTH_DRAG_BLOCK;
                    break;

                default:
                    MessageBox.Show("Invalid dragon type selected.");
                    break;
            }
        }

         
        // Save Player 1 button click handler
         
        private void btnSavePlayer1_Click(object sender, EventArgs e)
        {
            string playerName = txtPlayer1Name.Text.Trim();
            string dragonName = txtDragon1Name.Text.Trim();
            string dragonType = GetPlayer1DragonType();

            // Validate all fields are filled
            if (playerName == "" || dragonName == "" || dragonType == "")
            {
                MessageBox.Show("Please complete all Player 1 details.");
                return;
            }

            // Q2.3 - Call saveValues() to populate Player 1 arrays
            saveValues(playerName, dragonName, dragonType, P1data, P1values);

            // Part 1 compatibility - also create Player object
            Dragon dragon = Dragon.CreateDragon(dragonType, dragonName);
            savedPlayer1 = new Player(playerName, dragon);

            // Q2.4 - Disable Save button after saving
            btnSavePlayer1.Enabled = false;

            // Q2.4 - Check if both players saved, enable Start Game
            CheckEnableStartGame();

            MessageBox.Show("Player 1 saved! Start button enabled: " + btnStartGame.Enabled);
        }

         
        // Save Player 2 button click handler
         
        private void btnSavePlayer2_Click(object sender, EventArgs e)
        {
            string playerName = txtPlayer2Name.Text.Trim();
            string dragonName = txtDragon2Name.Text.Trim();
            string dragonType = GetPlayer2DragonType();

            // Validate all fields are filled
            if (playerName == "" || dragonName == "" || dragonType == "")
            {
                MessageBox.Show("Please complete all Player 2 details.");
                return;
            }

            // Q2.3 - Call saveValues() to populate Player 2 arrays
            saveValues(playerName, dragonName, dragonType, P2data, P2values);

            // Part 1 compatibility - also create Player object
            Dragon dragon = Dragon.CreateDragon(dragonType, dragonName);
            savedPlayer2 = new Player(playerName, dragon);

            // Q2.4 - Disable Save button after saving
            btnSavePlayer2.Enabled = false;

            // Q2.4 - Check if both players saved, enable Start Game
            CheckEnableStartGame();

            MessageBox.Show("Player 2 saved! Start button enabled: " + btnStartGame.Enabled);
        }

         
        // Q2.4 - Method to check if both players are saved
        // and enable Start Game button
         
        private void CheckEnableStartGame()
        {
            if (!btnSavePlayer1.Enabled && !btnSavePlayer2.Enabled)
            {
                btnStartGame.Enabled = true;
            }
        }

         
        // Q2.5 & Q2.8 - Start Game button click handler
        // Pass arrays to BattleForm and switch forms
         
        private void btnStartGame_Click(object sender, EventArgs e)
        {
            // Validate both players are saved
            if (savedPlayer1 == null || savedPlayer2 == null)
            {
                MessageBox.Show("Please save both players before starting the game.");
                return;
            }

            // Q2.5 - Pass arrays into BattleForm constructor
            // Also pass Player objects for backward compatibility
            BattleForm battleForm = new BattleForm(savedPlayer1, savedPlayer2,
                                                    P1data, P1values, P2data, P2values);
            battleForm.Show();

            // Q2.8 - Hide the Start Game form
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}