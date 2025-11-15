// See https://aka.ms/new-console-template for more information
static void RunLoop()
{
    Player player = new Player("Madrid Lezore");

    HealthBar healthBar = new HealthBar();
    SoundManager soundManager = new SoundManager();

    player.Attach(healthBar);
    player.Attach(soundManager);

    AICompanion aiCompanion = new AICompanion(player);

    Console.WriteLine("\nPress 'd' to take damage, 'h' to heal");
    while (player.HealthPoints > 0)
    {
        char input = Console.ReadKey(true).KeyChar;

        if (input == 'd')
        {
            player.TakesDamage();
        }
        else if (input == 'h')
        {
            player.Heal();
        }
        else if (input == 'q')
        {
            break;
        }
        Console.WriteLine();
    }

    Console.WriteLine("Game Over!");
    char input2 = Console.ReadKey(true).KeyChar;
}

RunLoop();
