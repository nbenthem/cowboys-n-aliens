using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cowboys_Aliens
{
    internal class Cowboy
    {
        private int strength;
        private string name;
        private bool hasShotgun;
        private bool ridingHorse;

        // Lista de nombres para cowboys
        private static readonly List<string> cowboyNames = new List<string>
    {
        "Woodrow Dolarhyde", "Billy the Kid", "Doc Holliday", "Jesse James", "Wyatt Earp"
        };

        public Cowboy(Random rand)
        {
            strength = rand.Next(0, 51); // Fuerza aleatoria entre 0 y 50
            hasShotgun = rand.Next(2) == 0; // Aleatorio true o false
            ridingHorse = rand.Next(2) == 0; // Aleatorio true o false
            name = cowboyNames[rand.Next(cowboyNames.Count)];
        }

        public int Strength { get => strength; set => strength = value; }
        public string Name { get => name; set => name = value; }
        public bool HasShotgun { get => hasShotgun; set => hasShotgun = value; }
        public bool RidingHorse { get => ridingHorse; set => ridingHorse = value; }

        public override string ToString()
        {
            return $" {name}, Fuerza: {strength},";
        }

    }
}
