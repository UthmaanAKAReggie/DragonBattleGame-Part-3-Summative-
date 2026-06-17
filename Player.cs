using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragonBattle_StartForm_
{
    public class Player
    {
        public string PlayerName { get; set; }
        public Dragon Dragon { get; set; }

        public Player(string playerName, Dragon dragon)
        {
            PlayerName = playerName;
            Dragon = dragon;
        }
    }
}
