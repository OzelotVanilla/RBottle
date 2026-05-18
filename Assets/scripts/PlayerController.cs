using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    static readonly int _isMoving = Animator.StringToHash("isMoving");
    Animator anim;
    Vector3 scale;

    void Start()
    {
        anim = GetComponent<Animator>();
        scale = anim.transform.localScale;
    }

    void Update()
    {
        anim.SetBool(_isMoving, Player.Velocity != 0);
        if (Player.Velocity < 0)
        {
            anim.transform.localScale = new Vector3(-scale.x, scale.y, scale.y);
        }
        else if (Player.Velocity > 0)
        {
            anim.transform.localScale = scale;
        }
        else
        {
            anim.Play($"Idle");
        }

    }
}
