using UnityEngine;

public class CeilingDetection : LemmingPart
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_lemming.MovementState == MovementState.Climbing && collision.gameObject.tag == "Terrain")
        {
            _lemming.CancelClimbing();
        }
    }
}
