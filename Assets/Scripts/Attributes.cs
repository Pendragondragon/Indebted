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
    
}

public enum AttributeType
{
    Vitality,
    Strength,
    Dexterity,
}