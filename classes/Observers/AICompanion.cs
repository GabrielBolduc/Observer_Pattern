class AICompanion : IObserver
{
    private readonly Player player;

    public AICompanion(Player player)
    {
        this.player = player;
        player.Attach(this);
    }

    public void Update(int delta, int healthPoints)
    {
        if (healthPoints <= 30 && delta < 0 && healthPoints != 0)
        {
            player.Heal();
            Console.WriteLine("AI Companion: Healing you!");
        }
    }
}