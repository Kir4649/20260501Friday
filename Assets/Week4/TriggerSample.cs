using UnityEngine;

public class TriggerSample : MonoBehaviour
{
    public Animator animator;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            animator.ResetTrigger("Animation–¼");
            animator.SetTrigger("Animation–¼");
        }
    }
}
