using UnityEngine;

/*
 * Classe responsável pela gestão e apresentação da barra de vida dos inimigos.
 * Atualiza a quantidade de vida apresentada através de uma barra, acompanha a posição do inimigo
 * e ajusta a sua rotação para ficar alinhada com a câmara do jogo.
 */
public class EnemyHP : MonoBehaviour
{
    public float Health, MaxHealth, Width, Height;

    [SerializeField] private PlayerHP player_health;
    [SerializeField] private RectTransform healthBarEnemy;
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5.0f, 0f);

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        
        if (target == null && transform.parent != null)
        {
            target = transform.parent;
        }
        
        Health = MaxHealth;
    }

    void Update()
    {
        if (player_health.GetHealth() <= 0)
        {
            SetHealth(MaxHealth);
        }
        
        if (target != null)
        {
            transform.position = target.position + offset;
        }
        
        if (cam != null)
        {
            transform.rotation = cam.transform.rotation;
        }
    }

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth;
    }

    /*
     * Atualiza a vida atual do inimigo e a representação visual da barra.
     * Calcula a percentagem de vida restante em relação à vida máxima e utiliza esse
     * valor para ajustar a largura da barra de vida,
     */
    public void SetHealth(float health)
    {
        Health = health;
        
        if (MaxHealth <= 0) return;

        float percentage = Health / MaxHealth;
        float newWidth = percentage * Width;

        if (healthBarEnemy != null)
        {
            healthBarEnemy.sizeDelta = new Vector2(newWidth, Height);
        }
    }
}