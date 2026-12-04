using System;
using UnityEngine;

public class PlayerProgressionState
{
    public static PlayerProgressionState Instance { get; } = new PlayerProgressionState();

    public event Action Changed;

    public Attributes BaseAttributes { get; private set; }
    public int AvailablePoints { get; private set; }

    public PlayerProgressionState()
    {
        BaseAttributes = new Attributes();
        AvailablePoints = 0;
    }

    public void Commit(Attributes newBaseAttributes, int remainingPoints)
    {
        BaseAttributes = newBaseAttributes != null ? newBaseAttributes.Clone() : new Attributes();
        AvailablePoints = Mathf.Max(0, remainingPoints);
        Changed?.Invoke();
    }

    public void SetAvailablePoints(int points)
    {
        AvailablePoints = Mathf.Max(0, points);
        Changed?.Invoke();
    }

    public void AddPoints(int pointsToAdd)
    {
        if (pointsToAdd <= 0)
        {
            return;
        }

        AvailablePoints += pointsToAdd;
        Changed?.Invoke();
    }

    #region Save and Load
    public void Save(ref ProgressionSaveData data)
    {
        data.AvailablePoints = AvailablePoints;
        data.Attributes = BaseAttributes != null ? BaseAttributes.Clone() : new Attributes();
    }

    public void Load(ProgressionSaveData data)
    {
        BaseAttributes = data.Attributes != null ? data.Attributes.Clone() : new Attributes();
        AvailablePoints = Mathf.Max(0, data.AvailablePoints);
        Changed?.Invoke();
    }
    #endregion
}

[Serializable]
public struct ProgressionSaveData
{
    public int AvailablePoints;
    public Attributes Attributes;
}