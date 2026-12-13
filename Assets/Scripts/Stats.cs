using UnityEngine;

/*
 * Classe responsável pelo cálculo das estatísticas do jogador.
 * Utiliza os valores dos atributos para determinar a vida máxima, o dano de ataque
 * e a chance de realizar um ataque crítico.
 */
public static class Stats
{
  //Calcula a vida máxima do jogador com base na vitality.
  public static int max_health(Attributes attributes) => attributes.vitality * 5;
  
  //Calcula o dano de ataque do jogador com base na strength.
  public static int attack_damage(Attributes attributes) => attributes.strength * 2;
  
  //Calcula a probabilidade de realizar um ataque crítico com base na dexterity.
  public static float crit_chance(Attributes attributes) => attributes.dexterity * 0.01f;
}
