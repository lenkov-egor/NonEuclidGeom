using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal_collider : MonoBehaviour
{
    public Portal portal;

    private void OnTriggerEnter(Collider coll)
    {
        if (coll.gameObject.CompareTag("Player") && !portal.travellers.Contains(coll.gameObject)) portal.travellers.Add(coll.gameObject);
    }

    private void OnTriggerExit(Collider coll)
    {
        //travellers_old_pos.RemoveAt(travellers.IndexOf(coll.gameObject));
        if (portal.travellers.Contains(coll.gameObject))
        {
            portal.travellers.Remove(coll.gameObject);
        }
    }
}
