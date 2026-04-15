using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        Can can = other.collider.GetComponent<Can>();

        if (can != null)
        {
            GameManager.Instance.AddScore(can.points);
        }
    }
}