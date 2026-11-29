using System.Collections; // Coroutines et array
using System.Collections.Generic; //Liste
using System.Linq; // ToList
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum EtatJeu
{
    JEU,
    FIN
}

public class GestionnaireJeu : MonoBehaviour
{
    public static GestionnaireJeu instance;

    public EtatJeu etatJeu;
    [SerializeField] TMP_Text texteCibles;
    [SerializeField] TMP_Text texteFin;
    [SerializeField] Color[] listeCouleurs;
    [SerializeField] List<int> listeEntier;
    [SerializeField] List<GameObject> listeCibles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //yield return null;
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
        // Pour les arrays [], la longueur se trouve avec Length
        Color couleurAleatoire = listeCouleurs[Random.Range(0, listeCouleurs.Length)];
        Debug.Log(couleurAleatoire);

        //Pour les list<>, la longueur se trouve avec Count
        int entierAleatoire = listeEntier[Random.Range(0, listeEntier.Count)];
        //Ajouter et retirer d'une liste
        listeEntier.Add(5);
        listeEntier.Remove(5);

        listeCibles = GameObject.FindGameObjectsWithTag("cible").ToList();
        /*for (int i = 0; i < listeCibles.Count; i++)
        {
            GameObject cible = listeCibles[i];
            cible.SetActive(true);
        }*/
    }

    public void Update()
    {
        texteCibles.text = $"{listeCibles.Count}";

        //TODO mettre à jour la quantité d'élément dans le UI
    }

    public void DetruireCible(GameObject cible)
    {
        if (listeCibles.Contains(cible))
        {
            listeCibles.Remove(cible);
        }


        texteCibles.text = $"{listeCibles.Count}";

        // S'il n'y a pas de cibles, démarrer la coroutine de fin de jeu

        if (listeCibles.Count <= 0)
        {
            StartCoroutine(FinJeu());
        }
    }

    IEnumerator FinJeu()
    {
        etatJeu = EtatJeu.FIN;
        texteFin.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.5f);

        SceneManager.LoadScene("Ex4");
        // Reste de la logique pour terminer le jeu
        // Ex: Afficher un panneau, changer de scène, cinématique, etc. 
    }
}
