class Player : ISubject
{
    public string Name { get; set; }

    public int HealthPoints { get; set; } = 100;

    private List<IObserver> observers = new List<IObserver>();

    public Player(string name)
    {
        this.Name = name;
    }

    public void TakesDamage()
    {
        Random random = new Random();
        int damage = random.Next(10, 41);
        this.HealthPoints -= damage;
        this.HealthPoints = Math.Max(this.HealthPoints, 0);
        Notify(-damage);
    }

    public void Heal()
    {
        Random random = new Random();
        int heal = random.Next(5, 16);
        this.HealthPoints += heal;
        this.HealthPoints = Math.Min(this.HealthPoints, 100);
        Notify(heal);
    }

    public void Attach(IObserver observer)
    {
        observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        observers.Remove(observer);
    }

    public void Notify(int deltaHp)
    {
        foreach (IObserver observer in observers)
        {
            observer.Update(deltaHp, this.HealthPoints);
        }
    }
}