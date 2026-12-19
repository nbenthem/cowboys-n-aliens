// See https://aka.ms/new-console-template for more information
using Cowboys_Aliens;

{
    Random rand = new Random();

    int alienCount = 10; // Número de aliens
    List<Alien> aliens = new List<Alien>();
    for (int i = 0; i < alienCount; i++)
    {
        aliens.Add(new Alien(rand));
    }

    List<Cowboy> cowboys = new List<Cowboy>();
    for (int i = 0; i < alienCount * 3; i++)
    {
        cowboys.Add(new Cowboy(rand));
    }

    // Asignar líder de aliens
    Alien alienLeader = aliens[rand.Next(aliens.Count)];
    alienLeader.Name = "XT345P";
    alienLeader.Strength = 100;

    // Asignar líder de vaqueros
    Cowboy cowboyLeader = cowboys[rand.Next(cowboys.Count)];
    cowboyLeader.Name = "Woodrow Dolarhyde";
    cowboyLeader.Strength = 100;
    cowboyLeader.HasShotgun = false; // Tiene su propio revolver
    cowboyLeader.RidingHorse = false; // Caminante duro

    // Mostrar el estado inicial
    ShowInitialStates(aliens, cowboys);

    // Iniciar la batalla
    while (aliens.Count > 0 && cowboys.Count > 0)
    {
        // Turno de los vaqueros
        Cowboy selectedCowboy = cowboys[rand.Next(cowboys.Count)];
        Console.WriteLine($"El vaquero seleccionado es: {selectedCowboy}");

        if (selectedCowboy.Name == "Woodrow Dolarhyde")
        {
            // Exterminar un alien al azar
            Alien alienToExterminate = aliens[rand.Next(aliens.Count)];
            Console.WriteLine($"¡{selectedCowboy} extermina a {alienToExterminate}!");
            aliens.Remove(alienToExterminate);
        }
        else
        {
            Alien alienToAttack = aliens[rand.Next(aliens.Count)];
            Console.WriteLine($"El vaquero ataca al alien: {alienToAttack}");

            // Evaluar si se extermina al alien
            int attackRoll = rand.Next(0, 101);
            if (alienToAttack.Name == "XT345P")
            {
                if ((selectedCowboy.HasShotgun && attackRoll < 25) || (!selectedCowboy.HasShotgun && attackRoll < 10))
                {
                    Console.WriteLine($"¡{selectedCowboy} extermina al líder alienígena {alienToAttack}!");
                    aliens.Remove(alienToAttack);
                }
                else
                {
                    Console.WriteLine($"{selectedCowboy} no logra acabar con a {alienToAttack}! El vaquero es exterminado.");
                    cowboys.Remove(selectedCowboy);
                }
            }
            else
            {
                if ((selectedCowboy.HasShotgun && attackRoll < 50) || (!selectedCowboy.HasShotgun && attackRoll < 25))
                {
                    Console.WriteLine($"¡{selectedCowboy} extermina a {alienToAttack}!");
                    aliens.Remove(alienToAttack);
                }
                else
                {
                    Console.WriteLine($"{selectedCowboy} no logra acaabr con {alienToAttack}! El vaquero es exterminado.");
                    cowboys.Remove(selectedCowboy);
                }
            }
        }

        // Turno de los aliens
        if (aliens.Count > 0)
        {
            Alien selectedAlien = aliens[rand.Next(aliens.Count)];
            Console.WriteLine($"El alien seleccionado es: {selectedAlien}");

            if (selectedAlien.Name == "XT345P")
            {
                // Extermina a 3 vaqueros al azar
                for (int i = 0; i < 3 && cowboys.Count > 0; i++)
                {
                    Cowboy cowboyToExterminate = cowboys[rand.Next(cowboys.Count)];
                    Console.WriteLine($"{selectedAlien} extermina a {cowboyToExterminate}!");
                    cowboys.Remove(cowboyToExterminate);
                }
            }
            else
            {
                Cowboy cowboyToExterminate = cowboys[rand.Next(cowboys.Count)];
                Console.WriteLine($"{selectedAlien} ataca a {cowboyToExterminate}!");

                if (cowboyToExterminate.Name == "Woodrow Dolarhyde")
                {
                    // Si ataca a Woodrow, el alien muere
                    Console.WriteLine($"{selectedAlien} es exterminado por {cowboyToExterminate}!");
                    aliens.Remove(selectedAlien);
                }
                else
                {
                    int forceCheck = rand.Next(0, 101);
                    if (cowboyToExterminate.RidingHorse=true)
                    {
                        Console.WriteLine($"{cowboyToExterminate} pierde su caballo, pero sobrevive.");
                        cowboyToExterminate.RidingHorse = false;
                    }
                    else if (cowboyToExterminate.Strength < selectedAlien.Strength)
                    {
                        Console.WriteLine($"{cowboyToExterminate} es exterminado!");
                        cowboys.Remove(cowboyToExterminate);
                    }
                    else
                    {
                        Console.WriteLine($"{cowboyToExterminate} sobrevive al ataque.");
                    }
                }
            }
        }

        // Mostrar el estado después de cada turno
        Console.WriteLine($"Número de aliens restantes: {aliens.Count}");
        Console.WriteLine($"Número de vaqueros restantes: {cowboys.Count}");
    }

    // Determinar el equipo ganador
    if (cowboys.Count == 0)
    {
        Console.WriteLine("¡Los aliens ganan!");
    }
    else
    {
        Console.WriteLine("¡Los vaqueros ganan!");
    }
}

static void ShowInitialStates(List<Alien> aliens, List<Cowboy> cowboys)
{
    Console.WriteLine("\nEstado Inicial:");
    Console.WriteLine($"Número de aliens: {aliens.Count}");
    foreach (var alien in aliens)
    {
        Console.WriteLine($"Alien: {alien.Name}, Fuerza: {alien.Strength}");
    }

    Console.WriteLine($"Número de vaqueros: {cowboys.Count}");
    foreach (var cowboy in cowboys)
    {
        Console.WriteLine($"Vaquero: {cowboy}, Tiene Escopeta: {cowboy.HasShotgun}, Montando a Caballo: {cowboy.RidingHorse}");
    }
    Console.WriteLine();
}
    

    
    
