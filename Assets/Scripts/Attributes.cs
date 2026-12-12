using UnityEngine;

/*
 * Classe responsável pela gestão dos atributos do jogador.
 * Armazena os valores de Vitality, strength e dexterity, permitindo consultar,
 * alterar, copiar e guardar os atributos.
 */
[System.Serializable]
public class Attributes
{
    public int vitality = 10;
    public int strength = 10;
    public int dexterity = 10;
    
    //Copia os valores de vitality, strength e dexterity para uma nova instância da classe Attributes.
    public Attributes Clone()
    {
        return new Attributes
        {
            vitality = this.vitality,
            strength = this.strength,
            dexterity = this.dexterity,
        };
    }

    //Devolve o valor do atributo indicado.
    public int Get(AttributeType type)
    {
        return type switch
        {
            AttributeType.Vitality => vitality,
            AttributeType.Strength => strength,
            AttributeType.Dexterity => dexterity,
            _ => 0
        };
    }

    //Altera o valor do atributo indicado.
    public void Set(AttributeType type, int value)
    {
        switch (type)
        {
            case AttributeType.Vitality:
                vitality = value;
                break;
            case AttributeType.Strength:
                strength = value;
                break;
            case AttributeType.Dexterity:
                dexterity = value;
                break;
        }
    }

    #region Save and Load
    
    // Guarda os valores atuais dos atributos na estrutura AttributesSaveData.
    public void Save(ref AttributesSaveData data)
    {
        data.vitality = vitality;
        data.strength = strength;
        data.dexterity = dexterity;
    }
    
    //Recupera os valores dos atributos a partir dos dados guardados na estrutura AttributesSaveData.
    public void Load(AttributesSaveData data)
    {
        vitality = data.vitality;
        strength = data.strength;
        dexterity = data.dexterity;
    }
    #endregion
}

//Enumeração responsável por identificar os diferentes tipos de atributos do jogador.
public enum AttributeType
{
    Vitality,
    Strength,
    Dexterity,
}

/*
 * Estrutura responsável por armazenar os valores dos atributos.
 * Permite guardar e recuperar os atributos do jogador.
 */
[System.Serializable]
public struct AttributesSaveData
{
    public int vitality;
    public int strength;
    public int dexterity;
}