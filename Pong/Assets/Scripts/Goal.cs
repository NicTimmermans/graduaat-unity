using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField]
    private bool _isNPCGoal = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Ball ball = collision.gameObject.GetComponent<Ball>();

        if (ball != null)
        {
            GameManager.Instance.ScorePoint(_isNPCGoal);
        }
    }
}
