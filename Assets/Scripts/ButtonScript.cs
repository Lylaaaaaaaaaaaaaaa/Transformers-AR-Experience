using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public Animator animator;
    public bool Transform;

    public void TransformFunc()
    {
        if (Transform == true)
        {
            Transform = false;
            animator.SetBool("Transform", false);
        }
        else
        {
            Transform = true;
            animator.SetBool("Transform", true);
        }
    }
}
