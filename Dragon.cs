using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragonBattle_StartForm_
{
    public class Dragon
    {
        public string Type { get; set; }
        public string DragonName { get; set; }

        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }

        public int AttackDamage { get; set; }
        public int SpecialAttackDamage { get; set; }
        public int BlockDamage { get; set; }

        public int CurrentBlock { get; set; }
        public bool IsHelpless { get; set; }

        public Dragon(string type, string dragonName, int maxHP, int attackDamage, int specialAttackDamage, int blockDamage)
        {
            Type = type;
            DragonName = dragonName;
            MaxHP = maxHP;
            CurrentHP = maxHP;
            AttackDamage = attackDamage;
            SpecialAttackDamage = specialAttackDamage;
            BlockDamage = blockDamage;
            CurrentBlock = 0;
            IsHelpless = false;
        }

        public static Dragon CreateDragon(string type, string dragonName)
        {
            switch (type)
            {
                case "Ice Dragon":
                    return new Dragon("Ice Dragon", dragonName, 30, 4, 9, 5);

                case "Fire Dragon":
                    return new Dragon("Fire Dragon", dragonName, 20, 5, 12, 4);

                case "Wind Dragon":
                    return new Dragon("Wind Dragon", dragonName, 40, 3, 7, 5);

                case "Earth Dragon":
                    return new Dragon("Earth Dragon", dragonName, 50, 2, 5, 6);

                default:
                    return null;
            }
        }
    }
}
