using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_övning
{
    public class Warrior : GameCharacter
    {
        public Warrior (string characterName, int health, int level) : base(characterName, health, level) { }
        public override void Attack()
        {
            Console.WriteLine($"{CharacterName} swings sword for 10 damage");
        }

        public override void SpecialAbility()
        {
            Console.WriteLine($"{CharacterName} uses shield bash.");
        }
    }
}
