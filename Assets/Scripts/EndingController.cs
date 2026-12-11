using System;
using UnityEngine;
using UnityEngine.UI;

public class EndingController : MonoBehaviour
{
    private Image image;
    [SerializeField] private Sprite pacifist_sprite;
    [SerializeField] private Sprite victory_sprite;
    [SerializeField] private Sprite defeated_sprite;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Start()
    {
        switch (NarrativeManager.current_ending)
        {
            case NarrativeManager.Endings.Pacifist:
                image.sprite = pacifist_sprite;
                break;
            case NarrativeManager.Endings.Victory:
                image.sprite = victory_sprite;
                break;
            case NarrativeManager.Endings.Defeat:
                image.sprite = defeated_sprite;
                break;
        }
    }
}
