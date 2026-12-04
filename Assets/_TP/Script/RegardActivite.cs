using UnityEngine;
using UnityEngine.Animations.Rigging;

// TP1 (adaptation TD2) : oriente le regard de l'opérateur vers un point précis
// uniquement pendant l'état d'activité (Looking_Down), de concert avec ReactionApproche.
// Principe mobilisé : Multi-Aim Constraint sur un Rig dédié et fondu de poids (TD2).
public class RegardActivite : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Rig rigActivite;
    [SerializeField] string nomEtatActivite = "Looking_Down";
    [SerializeField] float dureeFondu = 0.3f; // s pour passer de 0 à 1

    int hashEtat;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        hashEtat = Animator.StringToHash(nomEtatActivite);
    }

    void Start()
    {
        if (rigActivite != null) rigActivite.weight = 0f;
    }

    void Update()
    {
        if (animator == null || rigActivite == null) return;

        bool enTransition = animator.IsInTransition(0);
        bool actif = (!enTransition && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == hashEtat)
                  || (enTransition && animator.GetNextAnimatorStateInfo(0).shortNameHash == hashEtat);

        float cible = actif ? 1f : 0f;
        float vitesse = dureeFondu > 0f ? 1f / dureeFondu : 10f;
        rigActivite.weight = Mathf.MoveTowards(rigActivite.weight, cible, vitesse * Time.deltaTime);
    }
}