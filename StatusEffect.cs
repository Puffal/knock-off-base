using System;

public class StatusEffect
{

	public static MultiStatus FreezeStatus { get; private set;} = new MultiStatus("Freeze", 1, new List<StatusPart> { new StatusPart(1, Stat.Movement, OperatorHandler.Multiply, 0f), new StatusPart(1,Stat.DamageModifier, OperatorHandler.Multiply, 0f) });
	public static SingleStatus SlowStatus { get; private set; } = new SingleStatus("Slow", 1, Stat.Movement, OperatorHandler.Multiply, .5f);
    public static SingleStatus SilenceStatus { get; private set; } = new SingleStatus("Silence", 1, Stat.DamageModifier, OperatorHandler.Multiply, 0f);
	public static SingleStatus VulnerableStatus { get; private set; } = new SingleStatus("Vulnerable", 1, Stat.DamageReduction, OperatorHandler.Multiply, 0.5f);
	public static SingleStatus RootStatus { get; private set; } = new SingleStatus("Rooted", 1, Stat.Movement, OperatorHandler.Multiply, 0f);
	public static SingleStatus CucumberConsumable { get; private set; } = new SingleStatus("Cucumber California Roll", 3, Stat.CritChance, OperatorHandler.Add, .30f);
	public static TargetedStatus RageStatus { get; private set; } = new TargetedStatus("Rage", 1);
	public static TargetedStatus FearStatus { get; private set; } = new TargetedStatus("Fear", 1);

	public static MultiStatus CreateFreezeStatus()
	{
		var freezeStatus = new MultiStatus("Freeze", 1, new List<StatusPart> { new StatusPart(1, Stat.Movement, OperatorHandler.Multiply, 0f), new StatusPart(1, Stat.DamageModifier, OperatorHandler.Multiply, 0f) });
		return freezeStatus;
    }

    public static SingleStatus CreateSlowStatus()
    {
        var slowStatus = new SingleStatus("Slow", 1, Stat.Movement, OperatorHandler.Multiply, .5f);
        return slowStatus;
    }

    public static SingleStatus CreateSilenceStatus()
    {
        var silenceStatus = new SingleStatus("Silence", 1, Stat.DamageModifier, OperatorHandler.Multiply, 0f);
        return silenceStatus;
    }

    public static SingleStatus CreateVulnerableStatus()
    {
        var vulnerableStatus = new SingleStatus("Vulnerable", 1, Stat.DamageReduction, OperatorHandler.Multiply, 0.5f);
        return vulnerableStatus;
    }

    public static SingleStatus CreateRootStatus()
    {
        var rootStatus = new SingleStatus("Rooted", 1, Stat.Movement, OperatorHandler.Multiply, 0f);
        return rootStatus;
    }

    public static SingleStatus CreateCucumberConsumable()
    {
        var cucumberConsumable = new SingleStatus("Cucumber California Roll", 3, Stat.CritChance, OperatorHandler.Add, .30f);
        return cucumberConsumable;
    }

    public static TargetedStatus CreateRageStatus()
    {
        var rageStatus = new TargetedStatus("Rage", 1);
        return rageStatus;
    }

    public static TargetedStatus CreateFearStatus()
    {
        var fearStatus = new TargetedStatus("Fear", 1);
        return fearStatus;
    }


    public StatusEffect()
	{

	}
}
