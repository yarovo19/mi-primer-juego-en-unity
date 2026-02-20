using UnityEngine;

public class InvasionGalaga : MonoBehaviour
{
    public GameObject enemigoPrefab; 
    public float tiempoEntreSpawns = 4f; 

    void Start()
    {
        
        InvokeRepeating("Spawn", 2f, tiempoEntreSpawns);
    }

    void Spawn()
    {
        Instantiate(enemigoPrefab, transform.position, transform.rotation);
    }
}