using System;

[Serializable]
public class Perk
{
	public string name;

	public string description;

	public bool unlocked;

	public PerkEffect[] effects;
}
