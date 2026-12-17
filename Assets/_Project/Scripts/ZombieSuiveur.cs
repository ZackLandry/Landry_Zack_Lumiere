using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieSuiveur : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float vitesse = 3.2f;
    [SerializeField] private float distanceAttaque = 1.3f;
    [SerializeField] private float delaiAvantRecommencer = 1.5f;

    [Header("Audio")]
    [SerializeField] private AudioClip sonAttaque;

    private NavMeshAgent agent;
    private JoueurControleur joueur;
    private bool attrape = false;
    private float minuteur;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        agent.speed = vitesse;
    }

    public void DefinirJoueur(JoueurControleur nouveauJoueur)
    {
        joueur = nouveauJoueur;
    }

    private void Update()
    {
        if (joueur == null) return;

        if (attrape)
        {
            minuteur -= Time.deltaTime;
            if (minuteur <= 0f)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        agent.SetDestination(joueur.transform.position);

        if (animator != null)
        {
            animator.SetFloat("Vitesse", agent.velocity.magnitude);
        }

        if (Vector3.Distance(transform.position, joueur.transform.position) < distanceAttaque)
        {
            Attraper();
        }
    }

    private void Attraper()
    {
        attrape = true;
        minuteur = delaiAvantRecommencer;
        agent.isStopped = true;
        joueur.DefinirControlesActifs(false);

        if (animator != null) animator.SetFloat("Vitesse", 0f);
        if (sonAttaque != null) AudioSource.PlayClipAtPoint(sonAttaque, transform.position);
    }
}
