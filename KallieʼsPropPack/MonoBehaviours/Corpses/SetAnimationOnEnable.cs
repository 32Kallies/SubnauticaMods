using UnityEngine;

namespace KallieʼsPropPack.MonoBehaviours.Corpses;

public class SetAnimationOnEnable : MonoBehaviour
{
    public Animator animator;
    public string animationParameter;
    public bool animationValue = true;
    public float animationSpeed = 1f;

    private void Start()
    {
        SetAnimation();
    }

    private void OnEnable()
    {
        SetAnimation();
    }

    private void SetAnimation()
    {
        animator.speed = animationSpeed;
        animator.SetBool(animationParameter, animationValue);
    }
}