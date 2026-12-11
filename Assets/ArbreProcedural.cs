using System;
using UnityEngine;

public class ArbreProcedural : MonoBehaviour
{
    [SerializeField] private int graine = 42;
    [SerializeField] private bool utiliserGraineFixe = true;

    [SerializeField] private Color bois = new Color(0.38f, 0.22f, 0.11f);
    [SerializeField] private Color feuillesFoncees = new Color(0.12f, 0.35f, 0.15f);
    [SerializeField] private Color feuillesClaires = new Color(0.48f, 0.72f, 0.23f);

    private void Start()
    {
        int graineUtilisee = utiliserGraineFixe
            ? graine
            : UnityEngine.Random.Range(0, int.MaxValue);

        var hasard = new System.Random(graineUtilisee);
        Debug.Log($"Graine de l’arbre : {graineUtilisee}");

        float hauteur = Tirer(hasard, 3f, 5f);
        float diametre = Tirer(hasard, 0.35f, 0.65f);
        int nombreBranches = hasard.Next(4, 9);

        CreerSegment(Vector3.zero, Vector3.up * hauteur, diametre);

        float angleDeDepart = Tirer(hasard, 0f, 360f);

        for (int i = 0; i < nombreBranches; i++)
        {
            float niveau = Mathf.Lerp(0.45f, 0.90f, i / (nombreBranches - 1f));
            Vector3 depart = Vector3.up * (hauteur * niveau);

            float angle = angleDeDepart + i * 137.5f + Tirer(hasard, -20f, 20f);
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            float longueur = Tirer(hasard, 0.7f, 1.6f);
            float montee = Tirer(hasard, 0.35f, 0.9f);
            Vector3 bout = depart + direction * longueur + Vector3.up * montee;

            CreerSegment(depart, bout, diametre * 0.35f);
            CreerFeuillage(bout, hasard);
        }

        CreerFeuillage(Vector3.up * hauteur, hasard);
    }

    // Crée un cylindre entre les deux points pour former le tronc ou une branche.
    private void CreerSegment(Vector3 depart, Vector3 arrivee, float diametre)
    {
        GameObject segment = CreerForme(PrimitiveType.Cylinder, bois);
        Vector3 direction = arrivee - depart;

        segment.transform.localPosition = (depart + arrivee) / 2f;
        segment.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
        segment.transform.localScale = new Vector3(diametre, direction.magnitude / 2f, diametre);
    }

    // Place un rond de feuilles dont la taille et la teinte sont tirées à partir de la graine.
    private void CreerFeuillage(Vector3 position, System.Random hasard)
    {
        float taille = Tirer(hasard, 0.8f, 1.5f);
        Color teinte = Color.Lerp(
            feuillesFoncees, feuillesClaires, (float)hasard.NextDouble());

        GameObject feuillage = CreerForme(PrimitiveType.Sphere, teinte);
        feuillage.transform.localPosition = position;
        feuillage.transform.localScale = new Vector3(taille, taille * 0.8f, taille);
    }

    // Crée une primitive, l’attache à l’arbre et lui applique la couleur demandée.
    private GameObject CreerForme(PrimitiveType forme, Color couleur)
    {
        GameObject objet = GameObject.CreatePrimitive(forme);
        objet.transform.SetParent(transform, false);

        // Désactive le collider de cet élément décoratif.
        objet.GetComponent<Collider>().enabled = false;

        var proprietes = new MaterialPropertyBlock();
        proprietes.SetColor("_BaseColor", couleur); // URP
        proprietes.SetColor("_Color", couleur);     // Matériau Standard
        objet.GetComponent<Renderer>().SetPropertyBlock(proprietes);

        return objet;
    }

    private static float Tirer(System.Random hasard, float min, float max)
    {
        return Mathf.Lerp(min, max, (float)hasard.NextDouble());
    }
}