using UnityEngine;

[System.Serializable]
public class Attributes
{
    public int vitality = 10;
    public int strength = 10;
    public int dexterity = 10;

    public Attributes Clone()
    {
        return new Attributes
        {
            vitality = this.vitality,
            strength = this.strength,
            dexterity = this.dexterity,
        };
    }

    public int Get(AttributeType type)
    {
        return type switch
        {
            AttributeType.Vitality => vitality,
            AttributeType.Strength => strength,
            AttributeType.Dexterity => dexterity,
            // when its other is 0
            _ => 0
        };
    }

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
    public void Save(ref AttributesSaveData data)
    {
        data.vitality = vitality;
        data.strength = strength;
        data.dexterity = dexterity;
    }

    public void Load(AttributesSaveData data)
    {
        vitality = data.vitality;
        strength = data.strength;
        dexterity = data.dexterity;
    }
    #endregion
}

public enum AttributeType
{
    Vitality,
    Strength,
    Dexterity,
}

[System.Serializable]
public struct AttributesSaveData
{
    public int vitality;
    public int strength;
    public int dexterity;
}