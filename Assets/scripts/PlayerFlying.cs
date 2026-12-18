using UnityEngine;

public class PlayerFlying : MonoBehaviour
{
    public Animator animator;
    public bool isFlying;

    void Update()
    {
        if (Input.GetKey(KeyCode.V))
        {
            isFlying = true;
        }
        else
        {
            isFlying = false;
        }

        animator.SetBool("isFlying", isFlying);
    }
}