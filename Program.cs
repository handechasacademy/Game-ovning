namespace Game_övning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameCharacter warriorChar = new Warrior("Sir Trips-A-Lot", 100, 1);
            GameCharacter mageChar = new Mage("Abracadabra Joe", 100, 1);
            GameCharacter archerChar = new Archer("Arrow McWrongway", 100, 1);

            warriorChar.Attack();
            mageChar.Attack();
            archerChar.Attack();

            warriorChar.SpecialAbility();
            mageChar.SpecialAbility();
            archerChar.SpecialAbility();

            warriorChar.DisplayInfo();
            mageChar.DisplayInfo();
            archerChar.DisplayInfo();
        }
    }
}
