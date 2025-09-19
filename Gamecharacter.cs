using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_övning
{
    public class GameCharacter
    {
        public string CharacterName { get; set; }
        public int Health { get; set; }
        public int Level { get; set; }

        public GameCharacter (string characterName, int health, int level)
        {
            CharacterName = characterName;
            Health = health;
            Level = level;
        }

        public virtual void Attack()
        {
            Console.WriteLine($"{CharacterName} attacks.");
        }

        public virtual void SpecialAbility()
        {
            Console.WriteLine($"{CharacterName} uses special ability.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{CharacterName}'s HP: {Health}, Level: {Level}");
        }
    }
}
