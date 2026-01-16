using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProgII_Inheritance_ZanderG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool isPlaying = true;

            Character player1;
            Character player2;

            int character = random.Next(1, 4);
            if(character == 1)
            {
                player1 = new Wizard(name: "Wizard1", health: 80, attackPower: 20, defense: 5);
                Console.WriteLine("WIZARD");
            }
            if(character == 2)
            {
                player1 = new Orc(name: "Orc1", health: 100, attackPower: 30, defense: 10);
            }
            else
            {
                player1 = new Archer(name: "Archer1", health: 90, attackPower: 25, defense: 8);
            }

            character = random.Next(1, 4);
            if (character == 1)
            {
                player2 = new Wizard(name: "Wizard2", health: 80, attackPower: 20, defense: 5);
                Console.WriteLine("WIZARD");
            }
            if (character == 2)
            {
                player2 = new Orc(name: "Orc2", health: 100, attackPower: 30, defense: 10);
            }
            else
            {
                player2 = new Archer(name: "Archer2", health: 90, attackPower: 25, defense: 8);
            }

            Console.WriteLine("WEI");
            Console.ReadKey();
            int playerTurn = 1;
            while (isPlaying)
            {
                if(playerTurn == 1)
                {
                    player1.Attack(player2);
                    playerTurn = 2;
                    Console.ReadKey();
                }
                if(playerTurn == 2)
                {
                    player1.Attack(player1);
                    playerTurn = 1;
                    Console.ReadKey();
                }
            }
        }
    }

    class Character
    {
        public int Health { get; set; }
        public string Name { get; set; }
        public int AttackPower { get; set; }
        public int Defense { get; set; }

        public Random random = new Random();

        public virtual void Attack(Character targetCharacter)
        {
            
            Console.WriteLine($"Attacking {targetCharacter.Name}");
            targetCharacter.TakeDamage(random.Next(1,AttackPower));
        }

        public virtual void TakeDamage(int damage)
        {
            if(damage < 0)
            {

            }
            else
            {
                Health -= damage;
            }
        }

        public Character(string name, int health, int attackPower, int defense)
        {
            Name = name;
            Health = health;
            AttackPower = attackPower;
            Defense = defense;
        }
    }

    class Wizard : Character
    {
        public Wizard(string name, int health, int attackPower, int defense) : base("Wizard", 80, 20, 5)
        {
        }

        public override void Attack(Character targetCharacter)
        {
            base.Attack(targetCharacter);

            int overPoweredBS = random.Next(int.MaxValue);

            if(overPoweredBS == 1)
            {
                Console.WriteLine("The Wizard said a bunch of random giberish that somehow translated into a stupidly overpowered spell, his opponents death is imminent");
                AttackPower = int.MaxValue;
            }
        }

        public override void TakeDamage(int damage)
        {
            int _overflow = damage - Defense;
            base.TakeDamage(_overflow);
        }
    }

    class Orc : Character
    {
        public Orc(string name, int health, int attackPower, int defense) : base("Orc", 100, 30, 10)
        {
        }

        public override void Attack(Character targetCharacter)
        {
            base.Attack(targetCharacter);
            Health += random.Next(1, 11);
        }

        public override void TakeDamage(int damage)
        {
            int _overflow = damage - Defense;
            base.TakeDamage(_overflow);
        }
    }

    class Archer : Character
    {
        public Archer(string name, int health, int attackPower, int defense) : base("Archer", 90, 25, 8)
        {
        }

        public override void Attack(Character targetCharacter)
        {
            base.Attack(targetCharacter);
            int secondChance = random.Next(1, 3);

            if(secondChance == 1)
            {
                base.Attack(targetCharacter);
            }
        }

        public override void TakeDamage(int damage)
        {
            int _overflow = damage - Defense;
            base.TakeDamage(_overflow);
        }
    }
}
