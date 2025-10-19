using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tennis
{
    public class DirectionTransform : MonoBehaviour
    {
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 100);
        }
    }
}
