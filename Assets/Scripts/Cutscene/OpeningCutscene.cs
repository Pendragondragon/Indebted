using System.Collections;
using UnityEngine;

public class OpeningCutscene : MonoBehaviour
{
    public Npc tax_collector;
    public Transform door_point;
    public float speed = 3.0f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WalkToDoor());
    }
    
    IEnumerator WalkToDoor()
    {
        PauseController.SetPause(true);

        while (Vector2.Distance(tax_collector.transform.position, door_point.position) > 0.5f)
        {
            tax_collector.transform.position = Vector2.MoveTowards(tax_collector.transform.position,
                door_point.position, speed * Time.deltaTime);
            yield return null;
        }
        
        if(tax_collector.CanInteract())
        {
           tax_collector.Interact(); 
        }
    }
    
}
