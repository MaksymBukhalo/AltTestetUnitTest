using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PullBall : MonoBehaviour
{
    [SerializeField] private Rigidbody _ball;


    public void KiclBall()
    {
        _ball.position = transform.position;
        _ball.AddForce(transform.forward);
    }
}
