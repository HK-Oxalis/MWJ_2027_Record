using UnityEngine;
using UnityEngine.InputSystem;

public class PhotographyController : MonoBehaviour
{
    
    [SerializeField] private float maxDistance = 100;
    private float searchSize = 3;


    public void OnPhotographTaken(InputAction.CallbackContext context)
    {
        if(context.performed != true){return;}
        
        Collider[] colliders = Physics.OverlapBox(
            transform.position + (searchSize / 2 * transform.forward), 
            new Vector3(searchSize / 2, searchSize / 2, maxDistance / 2), 
            Quaternion.identity, 
            LayerMask.GetMask("Creatures"));


        if (colliders.Length == 0)
        {
            return;}
        
        float distance = maxDistance;
        CreatureEntity closestCreature = null;
        
        foreach (Collider coll in colliders)
        {
            CreatureEntity creature = coll.GetComponent<CreatureEntity>();

            if(creature == null){continue;}
            
            if (creature.isOnCamera == false)
            {
                continue;
            }

            float creatureDistance = Vector3.Distance(creature.transform.position, transform.position);

            if (creatureDistance < distance)
            {
                closestCreature = creature;
                distance = creatureDistance;
            }
        }

        if (closestCreature == null)
        { return;}
        
        Debug.Log("Photograph of " + closestCreature.data.name + " taken");

    }
}
