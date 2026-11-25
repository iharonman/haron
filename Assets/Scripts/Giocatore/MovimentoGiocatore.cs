using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class MovimentoGiocatore : MonoBehaviour
{
    [SerializeField] private float velocita = 5f;

    private Rigidbody2D corpo;
    private Animator animatore;
    private InputAction azioneMovimento;
    private Vector2 direzione;

    private void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        animatore = GetComponent<Animator>();
        azioneMovimento = InputSystem.actions.FindAction("Player/Move", true);
    }

    private void Update()
    {
        direzione = azioneMovimento.ReadValue<Vector2>();
        direzione = Vector2.ClampMagnitude(direzione, 1f);

        bool inMovimento = direzione.sqrMagnitude > 0.001f;

        if (inMovimento)
        {
            Vector2 orientamento = direzione.normalized;
            animatore.SetFloat("MoveX", orientamento.x);
            animatore.SetFloat("MoveY", orientamento.y);
        }

        animatore.SetBool("isMoving", inMovimento);
    }

    private void FixedUpdate()
    {
        corpo.linearVelocity = direzione * velocita;
    }
}
