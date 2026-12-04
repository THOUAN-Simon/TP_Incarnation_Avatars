using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using TMPro;

// TP1 : à l'approche du visiteur, l'opérateur interrompt son activité, se tourne vers lui,
// le regarde et lui parle. À placer sur la racine de l'opérateur, avec son Animator.
// [EDIT] : exclusion mutuelle entre opérateurs et sélection par le regard du visiteur.
public class ReactionApproche : MonoBehaviour
{
    [SerializeField] float distanceEntree = 2.0f;
    [SerializeField] float distanceSortie = 2.6f;
    [SerializeField] float delaiReaction = 0.4f;
    [SerializeField] float vitesseRotation = 180f;

    [SerializeField] Animator animator;
    [SerializeField] string parametreParle = "Parle";
    [SerializeField] Rig rigRegard;
    [SerializeField] GameObject bulle;
    [SerializeField] TMP_Text texteBulle;
    [SerializeField, TextArea] string phrase = "Bonjour ! Je vérifie la nouvelle implantation des rayonnages.";
    [SerializeField] AudioSource voix;

    // [EDIT] : référence vers l'os de la tête pour mesurer l'angle du regard
    [SerializeField] Transform tete;

    // [EDIT] : registre partagé et verrou pour qu'un seul opérateur parle à la fois
    static readonly List<ReactionApproche> tous = new();
    static ReactionApproche interlocuteurActif;

    Transform visiteur;
    Quaternion orientationPoste;
    float entreeZone = -1f;
    bool engage;

    void OnEnable()
    {
        orientationPoste = transform.rotation;
        entreeZone = -1f;
        // [EDIT] : inscription dans le registre
        if (!tous.Contains(this)) tous.Add(this);
    }

    void OnDisable()
    {
        if (engage) Basculer(false);
        if (rigRegard != null) rigRegard.weight = 0f;
        // [EDIT] : désinscription et libération du verrou si besoin
        tous.Remove(this);
        if (interlocuteurActif == this) interlocuteurActif = null;
    }

    void Start()
    {
        visiteur = Camera.main.transform;
        if (animator == null) animator = GetComponent<Animator>();
        bulle.SetActive(false);
        if (rigRegard != null) rigRegard.weight = 0f;
    }

    void Update()
    {
        Vector3 versVisiteur = visiteur.position - transform.position;
        versVisiteur.y = 0f;
        float d = versVisiteur.magnitude;

        // [EDIT] : hystérésis couplée à l'exclusion mutuelle et au critère de regard
        if (engage)
        {
            if (d > distanceSortie) entreeZone = -1f;
        }
        else
        {
            bool libre = interlocuteurActif == null || interlocuteurActif == this;
            if (libre && d < distanceEntree && EstMeilleurCandidat())
            {
                if (entreeZone < 0f) entreeZone = Time.time;
            }
            else
            {
                entreeZone = -1f;
            }
        }

        bool doitEngager = entreeZone >= 0f && Time.time - entreeZone >= delaiReaction;
        if (doitEngager != engage) Basculer(doitEngager);

        Quaternion vise = engage && d > 0.1f
            ? Quaternion.LookRotation(versVisiteur)
            : orientationPoste;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, vise, vitesseRotation * Time.deltaTime);

        if (rigRegard != null)
            rigRegard.weight = Mathf.MoveTowards(rigRegard.weight, engage ? 1f : 0f, 2f * Time.deltaTime);

        if (bulle.activeSelf)
            bulle.transform.rotation = Quaternion.LookRotation(bulle.transform.position - visiteur.position);
    }

    // [EDIT] : angle entre la direction du regard du visiteur et la tête de cet opérateur
    float AngleRegard()
    {
        Vector3 cible = tete != null ? tete.position : transform.position + Vector3.up * 1.6f;
        return Vector3.Angle(visiteur.forward, cible - visiteur.position);
    }

    // [EDIT] : retourne vrai si cet opérateur est le plus regardé parmi ceux à portée
    bool EstMeilleurCandidat()
    {
        ReactionApproche meilleur = null;
        float meilleurAngle = float.MaxValue;
        float meilleureDist = float.MaxValue;

        foreach (ReactionApproche op in tous)
        {
            if (op == null || op.visiteur == null) continue;

            Vector3 v = op.visiteur.position - op.transform.position;
            v.y = 0f;
            float dist = v.magnitude;
            if (dist >= op.distanceEntree) continue;

            float angle = op.AngleRegard();
            if (angle < meilleurAngle - 0.01f || (Mathf.Abs(angle - meilleurAngle) <= 0.01f && dist < meilleureDist))
            {
                meilleurAngle = angle;
                meilleureDist = dist;
                meilleur = op;
            }
        }

        return meilleur == this;
    }

    void Basculer(bool versEngage)
    {
        engage = versEngage;
        // [EDIT] : prise ou libération du verrou d'interlocuteur
        if (engage) interlocuteurActif = this;
        else if (interlocuteurActif == this) interlocuteurActif = null;

        animator.SetBool(parametreParle, engage);
        bulle.SetActive(engage);

        if (engage)
        {
            texteBulle.text = phrase;
            if (voix != null) voix.Play();
        }
        else if (voix != null)
        {
            voix.Stop();
        }
    }
}