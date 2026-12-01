namespace Task6;

public class Monster
{
    public string Name;
    public int HP;

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        if (hp < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(hp));
        }

        Name = name;
        HP = hp;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
        }

        if (HP <= 0)
        {
            return;
        }

        HP = Math.Max(0, HP - damage);
        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}
