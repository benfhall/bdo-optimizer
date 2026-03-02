public enum CrowdControl { Stiffness, Floating, Knockdown, Knockback, Bound, Stun}
public enum Protection { SuperArmor, Invincible, FrontalGuard }
public class Skill
{
	public int Id { get; set; }
	public string? Name { get; set; }
	public int ClassId { get; set; }
	public int FlowOf { get; set; }
	public List<int>? Flows { get; set; }
	public bool DownAttack { get; set; }
	public bool AirAttack { get; set; }
	public float? RageAmount { get; set; } = 0;

	// Multiple Parts
	public required int[] Modifiers { get; set; }
    public required int[] NumHits { get; set; }
    public required double[] CriticalRate {  get; set; }
	public required double[] PlayerCriticalRate { get; set; }
	public required double[] PlayerReduction { get; set; }

	public required CrowdControl[] CrowdControls { get; set; }
	public required Protection[] Protections { get; set; }

	public double[] calculateDamage(double AddCritRate, double CritMod, double DownMod, double AirMod)
	{
        double[] damage = new double[this.Modifiers.Length];
		for (int i = 0; i < this.Modifiers.Length; i++)
		{
			double CriticalRate = Math.Min(1, AddCritRate + this.CriticalRate[i]);
			damage[i] = this.Modifiers[i] * this.NumHits[i] *
                (Math.Max(1, (CritMod * CriticalRate))) *
				(Math.Max(1, (DownAttack ? 1 : 0 * DownMod))) *
                (Math.Max(1, (AirAttack ? 1 : 0 * AirMod)));
		}
		return damage;
	}

}
