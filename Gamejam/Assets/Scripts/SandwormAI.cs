

using UnityEngine;

using UnityEngine.SceneManagement;

public class WormFollow : MonoBehaviour

{

    public Transform player;

    public float speed = 3f;

    public float rotationSpeed = 360f;

    private bool playerKilled = false;

    void Update()

    {

        if (player == null || playerKilled) return;

        // Get direction towards player

        Vector2 direction = (player.position - transform.position).normalized;

        // Move towards player constantly

        transform.position = Vector2.MoveTowards(

            transform.position,

            player.position,

            speed * Time.deltaTime

        );

        // Rotate to face movement direction

        if (direction.sqrMagnitude > 0.001f)

        {

            float angle = Mathf.Atan2(

                direction.y,

                direction.x

            ) * Mathf.Rad2Deg;

            Quaternion targetRotation =

                Quaternion.Euler(0, 0, angle);

            transform.rotation = Quaternion.RotateTowards(

                transform.rotation,

                targetRotation,

                rotationSpeed * Time.deltaTime

            );

        }

    }

    private void OnTriggerEnter2D(Collider2D other)

    {

        if (playerKilled) return;

        if (other.transform == player || other.transform.IsChildOf(player))

        {

            KillPlayer();

        }

    }

    void KillPlayer()

    {

        playerKilled = true;

        Destroy(player.gameObject);

        // Reload the current scene

        SceneManager.LoadScene(

            SceneManager.GetActiveScene().buildIndex

        );

    }

}

