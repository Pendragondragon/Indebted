using UnityEngine;

public static class Stats
{
  public static int max_health(Attributes attributes) => attributes.vitality * 5;
  public static int attack_damage(Attributes attributes) => attributes.strength * 2;
  public static float attack_speed(Attributes attributes) => attributes.dexterity * 0.2f;
}
