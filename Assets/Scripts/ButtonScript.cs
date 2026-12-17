using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    private Animator animator;
    private bool Transform;
    private GameObject Transformer;
    private Transform transformerPosition;
    public AudioClip transformationNoise;
    public AudioClip talkNoise;

    private void FixedUpdate()
    {
        Transformer = GameObject.FindWithTag("Transformer");
        animator = Transformer.GetComponent<Animator>();
        transformerPosition = Transformer.GetComponent<Transform>();
    }
    public void TransformFunc()
    {
        if (Transform == true)
        {
            Transform = false;
            animator.SetBool("Transformed", false);
        }
        else
        {
            Transform = true;
            animator.SetBool("Transformed", true);
        }
        AudioSource.PlayClipAtPoint(transformationNoise,transformerPosition.position);
    }
    public void TalkFunc()
    {
        AudioSource.PlayClipAtPoint(talkNoise,transformerPosition.position);
    }
}
