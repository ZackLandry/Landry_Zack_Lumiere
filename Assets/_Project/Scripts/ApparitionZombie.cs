using UnityEngine;
using UnityEngine.AI;

public class ApparitionZombie : MonoBehaviour
{
    [SerializeField] private GameObject prefabZombie;
    [SerializeField] private JoueurControleur joueur;

    [Header("Quand le zombie apparaît et disparaît")]
    [SerializeField] private BaliseLumineuse baliseDeclencheuse;
    [SerializeField] private BaliseLumineuse baliseArret;

    [Header("Apparition")]
    [SerializeField] private float distanceApparition = 18f;
    [SerializeField] private float rayonRechercheSol = 10f;
    [SerializeField] private AudioClip sonApparition;

    private GameObject zombie;
    private bool apparu = false;

    private void Update()
    {
        if (!apparu && baliseDeclencheuse.EstTerminee())
        {
            Apparaitre();
        }

        if (zombie != null && baliseArret.EstTerminee())
        {
            Destroy(zombie);
        }
    }

    private void Apparaitre()
    {
        Vector3 position = joueur.transform.position - joueur.transform.forward * distanceApparition;

        // Source : https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AI.NavMesh.SamplePosition.html
        NavMeshHit impact;
        if (!NavMesh.SamplePosition(position, out impact, rayonRechercheSol, NavMesh.AllAreas)) return;

        zombie = Instantiate(prefabZombie, impact.position, Quaternion.identity);
        zombie.GetComponent<ZombieSuiveur>().DefinirJoueur(joueur);
        apparu = true;

        if (sonApparition != null) AudioSource.PlayClipAtPoint(sonApparition, impact.position);
    }
}
