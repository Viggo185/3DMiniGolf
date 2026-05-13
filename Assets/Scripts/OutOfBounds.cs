using System.Collections;
using UnityEngine;


public class OutOfBounds : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            BallController ball = other.GetComponent<BallController>();

            if (ball != null)
            {
                StartCoroutine(ResetDelay(ball));
                ball.ResetBall();
                ball.AddPenalty();
            }
        }
    }
    IEnumerator ResetDelay(BallController ball)
    {
        yield return new WaitForSeconds(0.5f);
        ball.ResetBall();
    }

}