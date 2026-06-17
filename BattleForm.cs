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
    public partial class BattleForm : Form
    {
        // Part 1 - Player objects (kept for compatibility)
        private Player[] players = new Player[2];
        private int currentPlayerIndex = 0;

        // Q2.1 & Q2.5 - Arrays received from Form1
        // P1data/P2data: [0]=player name, [1]=dragon name, [2]=dragon type
        // P1values/P2values: [0]=HP, [1]=Attack, [2]=Special Attack, [3]=Block
        public string[] P1data;
        public string[] P2data;
        public int[] P1values;
        public int[] P2values;

        // Q2.6 - Random number generator for dice rolls
        private Random rng = new Random();

        // Battle tracking variables
        private bool[] isBlocking = new bool[2];    // Tracks if each player is currently blocking
        private int[] blockValues = new int[2];      // How much damage each player's block absorbs
        private bool[] isHelpless = new bool[2];     // Tracks if a player must rest next turn (after special attack)

        // Q3.2 - Round tracking: each round is 2 turns; re-roll initiative after every round
        private int turnCountInRound = 0;            // Counts turns taken within the current round (resets after 2)

        // Q3.3 - Tracks which player used a special attack and needs to rest next turn
        // -1 means nobody needs to rest; 0 = player 1, 1 = player 2
        private int needsRestIndex = -1;

        // Constructor - receives both Player objects and arrays from Form1
        public BattleForm(Player player1, Player player2,
                          string[] p1d, int[] p1v, string[] p2d, int[] p2v)
        {
            InitializeComponent();

            // Store Player objects for compatibility
            players[0] = player1;
            players[1] = player2;

            // Q2.5 - Store arrays passed from Form1
            P1data = p1d;
            P1values = p1v;
            P2data = p2d;
            P2values = p2v;
        }

        // Form Load - rolls initiative and starts the battle
        private void BattleForm_Load(object sender, EventArgs e)
        {
            StartBattle();
        }

        // StartBattle() - initialises all battle state and rolls first initiative
        private void StartBattle()
        {
            // Reset all battle flags to their starting values
            isBlocking[0] = false;
            isBlocking[1] = false;
            isHelpless[0] = false;
            isHelpless[1] = false;
            blockValues[0] = 0;
            blockValues[1] = 0;
            turnCountInRound = 0;
            needsRestIndex = -1;

            // Roll for initiative to determine which player goes first
            RollInitiative();

            // Begin the first turn
            BeginTurn();
        }

        // RollInitiative() - rolls dice to determine who has initiative this round
        // Logs the result and sets currentPlayerIndex accordingly
        private void RollInitiative()
        {
            int startingPlayer = takeInitiative();

            // Convert from 1-based result to 0-based array index
            currentPlayerIndex = startingPlayer - 1;

            // Log which player won initiative for this round
            string winnerName = (startingPlayer == 1) ? P1data[0] : P2data[0];
            string winnerDragon = (startingPlayer == 1) ? P1data[1] : P2data[1];
            AppendLog("**************************************************");
            AppendLog(winnerName + "'s dragon " + winnerDragon + " takes initiative!");
            AppendLog("**************************************************");
        }

        // Q2.6 - randomRoll() - returns a random number from 1 to 6 (simulates a dice roll)
        public int randomRoll()
        {
            return rng.Next(1, 7); // Next(1,7) gives 1 through 6 inclusive
        }

        // Q2.7 - takeInitiative() - both players roll until one gets a higher result
        // Returns 1 if player 1 wins initiative, 2 if player 2 wins
        public int takeInitiative()
        {
            int roll1, roll2;

            // Keep re-rolling while both players roll the same number (tie)
            do
            {
                roll1 = randomRoll();
                roll2 = randomRoll();
            } while (roll1 == roll2);

            // The player with the higher roll goes first
            return (roll1 > roll2) ? 1 : 2;
        }

        // BeginTurn() - sets up the current player's turn
        // Handles the Q3.1 dead dragon check and Q3.3 rest button logic
        private void BeginTurn()
        {
            // Clear any leftover block the current player had from a previous turn
            isBlocking[currentPlayerIndex] = false;
            blockValues[currentPlayerIndex] = 0;

            // Update the form to show the current player's info
            UpdateBattleScreen();

            // Q3.1 - Check if the current player's dragon is dead (HP <= 0)
            // If so, show their screen but disable all buttons and log a defeat message
            int[] currentValues = (currentPlayerIndex == 0) ? P1values : P2values;
            string[] currentData = (currentPlayerIndex == 0) ? P1data : P2data;
            int[] opponentValues = (currentPlayerIndex == 0) ? P2values : P1values;
            string[] opponentData = (currentPlayerIndex == 0) ? P2data : P1data;

            if (currentValues[0] <= 0)
            {
                // Log the defeat message in the battle log (no MessageBox)
                AppendLog(currentData[0] + "'s Turn:");
                AppendLog(currentData[1] + " is unable to continue. " + opponentData[1] + " is the victor!");
                AppendLog("**************************************************");

                // Disable all buttons so the game cannot continue
                DisableAllButtons();
                return; // Stop processing — game is over
            }

            // Q3.3 - If this player used a special attack last turn, they must rest
            // Hide normal action buttons and show only the Rest button
            if (needsRestIndex == currentPlayerIndex)
            {
                ShowRestButton();
                return; // Wait for the player to click Rest — do not auto-process
            }

            // Normal turn: show the standard action buttons
            ShowActionButtons();
        }

        // Q2.8 - UpdateBattleScreen() - refreshes all labels and group boxes
        // to show the current player's dragon on the left and the opponent on the right
        private void UpdateBattleScreen()
        {
            int opponentIndex = 1 - currentPlayerIndex;

            // Grab the relevant data arrays for current player and opponent
            string[] currentData = (currentPlayerIndex == 0) ? P1data : P2data;
            int[] currentValues = (currentPlayerIndex == 0) ? P1values : P2values;
            string[] opponentData = (opponentIndex == 0) ? P1data : P2data;
            int[] opponentValues = (opponentIndex == 0) ? P1values : P2values;

            // Set the window title to show whose turn it is
            this.Text = currentData[0] + "'s Turn";

            // Update the current player's dragon panel
            grpCurrentDragon.Text = currentData[1] + ", the " + currentData[2] + "'s Turn";
            lblCurrentDragon.Text = currentData[1] + ", the " + currentData[2];
            lblCurrentHP.Text = "HP: " + currentValues[0];

            // Update the opponent's dragon panel
            grpOpponent.Text = "Opponent: " + opponentData[0];
            lblOpponentDragon.Text = opponentData[1] + ", the " + opponentData[2];
            lblOpponentHP.Text = "HP: " + opponentValues[0];
        }

        // AppendLog() - adds a line of text to the battle log TextBox
        private void AppendLog(string message)
        {
            txtBattleLog.AppendText(message + Environment.NewLine);
        }

        // Q2.9 - Block() - current player chooses to block
        // Sets their blocking flag and records how much damage they will absorb
        public void Block()
        {
            // Read the current player's block value from their stats array
            int blockAmount = (currentPlayerIndex == 0) ? P1values[3] : P2values[3];

            // Activate the block for this player
            isBlocking[currentPlayerIndex] = true;
            blockValues[currentPlayerIndex] = blockAmount;

            // Log the block action
            string playerName = (currentPlayerIndex == 0) ? P1data[0] : P2data[0];
            string dragonName = (currentPlayerIndex == 0) ? P1data[1] : P2data[1];

            AppendLog(playerName + "'s turn:");
            AppendLog(dragonName + " chooses to block!");
            AppendLog(dragonName + " is blocking " + blockAmount + " incoming damage until the next turn.");
            AppendLog("------------------------------------------------");

            // Move on to the next player's turn
            EndTurn();
        }

        // Q2.9 - Attack() - current player performs a normal attack on the opponent
        // Reduces opponent HP, taking their block value into account if they are blocking
        public void Attack()
        {
            int opponentIndex = 1 - currentPlayerIndex;

            // Get the attacker's normal attack damage from their stats array
            int damage = (currentPlayerIndex == 0) ? P1values[1] : P2values[1];

            string attackerName = (currentPlayerIndex == 0) ? P1data[0] : P2data[0];
            string attackerDragon = (currentPlayerIndex == 0) ? P1data[1] : P2data[1];
            string defenderDragon = (opponentIndex == 0) ? P1data[1] : P2data[1];

            AppendLog(attackerName + "'s turn:");

            // If the opponent is blocking, reduce the incoming damage by their block value
            if (isBlocking[opponentIndex])
            {
                int blockAmount = blockValues[opponentIndex];
                damage -= blockAmount;

                // Damage cannot go below zero
                if (damage < 0) damage = 0;

                AppendLog(defenderDragon + " is blocking! Block absorbs " + blockAmount + " damage.");

                // Block is single-use — clear it after it has been applied
                isBlocking[opponentIndex] = false;
                blockValues[opponentIndex] = 0;
            }

            // Subtract the final damage from the opponent's HP
            if (opponentIndex == 0)
                P1values[0] -= damage;
            else
                P2values[0] -= damage;

            // Clamp HP so it never goes below 0
            if (P1values[0] < 0) P1values[0] = 0;
            if (P2values[0] < 0) P2values[0] = 0;

            int newHP = (opponentIndex == 0) ? P1values[0] : P2values[0];

            AppendLog(attackerDragon + " attacks " + defenderDragon + "!");
            AppendLog(defenderDragon + " takes " + damage + " damage and is now on " + newHP + " HP");
            AppendLog("------------------------------------------------");

            // Move on to the next player's turn
            EndTurn();
        }

        // Q2.9 - SpecialAttack() - current player unleashes a powerful special attack
        // Deals higher damage but leaves the attacker helpless (must rest) next turn
        public void SpecialAttack()
        {
            int opponentIndex = 1 - currentPlayerIndex;

            // Get the attacker's special attack damage from their stats array
            int damage = (currentPlayerIndex == 0) ? P1values[2] : P2values[2];

            string attackerName = (currentPlayerIndex == 0) ? P1data[0] : P2data[0];
            string attackerDragon = (currentPlayerIndex == 0) ? P1data[1] : P2data[1];
            string defenderDragon = (opponentIndex == 0) ? P1data[1] : P2data[1];

            AppendLog(attackerName + "'s turn:");

            // If the opponent is blocking, reduce damage by their block value
            if (isBlocking[opponentIndex])
            {
                int blockAmount = blockValues[opponentIndex];
                damage -= blockAmount;

                if (damage < 0) damage = 0;

                AppendLog(defenderDragon + " is blocking! Block absorbs " + blockAmount + " damage.");

                // Consume the block after it has absorbed damage
                isBlocking[opponentIndex] = false;
                blockValues[opponentIndex] = 0;
            }

            // Apply damage to the opponent
            if (opponentIndex == 0)
                P1values[0] -= damage;
            else
                P2values[0] -= damage;

            // Clamp HP to 0 minimum
            if (P1values[0] < 0) P1values[0] = 0;
            if (P2values[0] < 0) P2values[0] = 0;

            int newHP = (opponentIndex == 0) ? P1values[0] : P2values[0];

            AppendLog(attackerDragon + " uses SPECIAL ATTACK on " + defenderDragon + "!");
            AppendLog(defenderDragon + " takes " + damage + " damage and is now on " + newHP + " HP");

            // Q3.3 - Record that this player must rest on their next turn
            // (replaces the old isHelpless approach — now handled by the Rest button)
            needsRestIndex = currentPlayerIndex;
            AppendLog(attackerDragon + " is exhausted and will need to rest next turn!");

            AppendLog("------------------------------------------------");

            // Move on to the next player's turn
            EndTurn();
        }

        // Q3.3 - Rest() - called when the exhausted player clicks the Rest button
        // Resets their helpless state, logs the rest message, and ends their turn
        // Parameter: restingPlayerIndex - the index (0 or 1) of the player who is resting
        public void Rest(int restingPlayerIndex)
        {
            string dragonName = (restingPlayerIndex == 0) ? P1data[1] : P2data[1];
            string playerName = (restingPlayerIndex == 0) ? P1data[0] : P2data[0];

            AppendLog(playerName + "'s Turn:");
            AppendLog(dragonName + " is too tired to fight, and rests a while.");
            AppendLog("------------------------------------------------");

            // Clear the rest requirement now that the player has rested
            needsRestIndex = -1;

            // End this turn and pass play to the opponent
            EndTurn();
        }

        // Q2.10 - EndTurn() - wraps up the current turn
        // Q3.2: counts turns per round and re-rolls initiative after every 2 turns
        public void EndTurn()
        {
            // Refresh the screen to show the result of the last action
            UpdateBattleScreen();

            // Q3.1 - Check whether either dragon has been defeated before continuing
            if (CheckWinner())
                return;

            // Q3.2 - Increment the turn counter for the current round
            turnCountInRound++;

            // After every 2 turns (one full round), re-roll initiative for the next round
            if (turnCountInRound >= 2)
            {
                turnCountInRound = 0; // Reset the counter for the new round
                RollInitiative();     // Determine who goes first in the next round
            }
            else
            {
                // Still within the same round — simply switch to the other player
                currentPlayerIndex = 1 - currentPlayerIndex;
            }

            // Refresh the screen for the incoming player and start their turn
            UpdateBattleScreen();
            BeginTurn();
        }

        // Q3.1 - CheckWinner() - checks whether either dragon has reached 0 HP
        // Logs the victory message and disables all buttons if the game is over
        // Returns true if the game has ended, false if it continues
        private bool CheckWinner()
        {
            // Player 1's dragon is dead — Player 2 wins
            if (P1values[0] <= 0)
            {
                AppendLog(P2data[0] + " wins! " + P2data[1] + " is the victor!");
                DisableAllButtons();
                return true;
            }

            // Player 2's dragon is dead — Player 1 wins
            if (P2values[0] <= 0)
            {
                AppendLog(P1data[0] + " wins! " + P1data[1] + " is the victor!");
                DisableAllButtons();
                return true;
            }

            // No winner yet — the battle continues
            return false;
        }

        // DisableAllButtons() - disables every action button when the game ends
        // Prevents any further input after a victor has been declared
        private void DisableAllButtons()
        {
            btnAttack.Enabled = false;
            btnSpecialAttack.Enabled = false;
            btnBlock.Enabled = false;
            btnRest.Enabled = false;    // Also disable Rest in case it is visible
            btnRest.Visible = false;
        }

        // Q3.3 - ShowRestButton() - hides the normal action buttons and shows only Rest
        // Called at the start of a turn when the current player must rest
        private void ShowRestButton()
        {
            btnAttack.Visible = false;
            btnSpecialAttack.Visible = false;
            btnBlock.Visible = false;
            btnRest.Visible = true;
            btnRest.Enabled = true;
        }

        // ShowActionButtons() - shows the normal action buttons and hides Rest
        // Called at the start of every normal (non-rest) turn
        private void ShowActionButtons()
        {
            btnAttack.Visible = true;
            btnSpecialAttack.Visible = true;
            btnBlock.Visible = true;
            btnRest.Visible = false;
            btnRest.Enabled = false;
        }

        // --- Button Click Handlers ---
        // Each handler simply delegates to the corresponding battle method

        private void btnAttack_Click(object sender, EventArgs e)
        {
            Attack();
        }

        private void btnSpecialAttack_Click(object sender, EventArgs e)
        {
            SpecialAttack();
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            Block();
        }

        // Q3.3 - Rest button click handler
        // Passes the current player's index so Rest() knows who is resting
        private void btnRest_Click(object sender, EventArgs e)
        {
            Rest(currentPlayerIndex);
        }
    }
}