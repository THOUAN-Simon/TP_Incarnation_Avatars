using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Rendering;
// TP1 : à l'approche du visiteur, l'opérateur interrompt son activité, se tourne vers lui,
// le regarde et lui parle. À placer sur la racine de l'opérateur, avec son Animator.
public class ReactionApproche : MonoBehaviour
{
 [SerializeField] float distanceEntree = 2.0f; // m : le visiteur entre dans la zone d'interaction
 [SerializeField] float distanceSortie = 2.6f; // m : plus grande, contre les va-et-vient
 [SerializeField] float delaiReaction = 0.4f; // s : le temps de « remarquer» le visiteur
 [SerializeField] float vitesseRotation = 180f; // °/s
[SerializeField] Animator animator;
[SerializeField] string parametreParle = "Parle"; // bool de l'Animator
[SerializeField] Rig rigRegard; // Rig 1, qui ne contient que le Multi-Aim de la tête
    [SerializeField] GameObject bulle; // Canvas en World Space audessus de la tête
[SerializeField] TMP_Text texteBulle;
[SerializeField, TextArea]
string phrase = "Bonjour ! Je découvre le nouvel environnement de stockage.";
[SerializeField] AudioSource voix; // facultatif
Transform visiteur; // caméra de l'XR Origin
Quaternion orientationPoste;
float entreeZone = -1f; // instant d'entrée dans la zone ; -1 : visiteur dehors
 bool engage;
    void OnEnable()
    {
        orientationPoste = transform.rotation; // orientation reprise quand le visiteur s'en va
    entreeZone = -1f;
    }
    void OnDisable()
    {
        if (engage) Basculer(false);
        if (rigRegard != null) rigRegard.weight = 0f;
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
        // hystérésis : on entre sous distanceEntree, on ne sort qu'au-delà de distanceSortie
        if (d < distanceEntree && entreeZone < 0f) entreeZone = Time.time;
        if (d > distanceSortie) entreeZone = -1f;
        bool doitEngager = entreeZone >= 0f && Time.time - entreeZone >= delaiReaction;
        if (doitEngager != engage) Basculer(doitEngager);
        // se tourner vers le visiteur, ou revenir à l'orientation du poste
        Quaternion vise = engage && d > 0.1f ? Quaternion.LookRotation(versVisiteur): orientationPoste;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, vise, vitesseRotation * Time.deltaTime);
        // le regard s'installe et se retire en une demi-seconde
        if (rigRegard != null)
            rigRegard.weight = Mathf.MoveTowards(rigRegard.weight, engage ? 1f : 0f,
           2f * Time.deltaTime);
        // la bulle fait face au visiteur
        if (bulle.activeSelf)
            bulle.transform.rotation = Quaternion.LookRotation(bulle.transform.position - visiteur.position);
    }
    void Basculer(bool versEngage)
    {
        engage = versEngage;
        animator.SetBool(parametreParle, engage);
        bulle.SetActive(engage);
        if (engage)
        {
            texteBulle.text = phrase;
            if (voix != null) voix.Play();
        }
        else if (voix != null) voix.Stop();
    }
}