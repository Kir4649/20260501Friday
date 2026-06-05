using UnityEngine;

public class Trash : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
       if(collision.gameObject.tag == "Box")
        {
            Destroy(collision.gameObject);
        }
    }
}
