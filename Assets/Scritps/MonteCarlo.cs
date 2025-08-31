using UnityEngine;
using System.Collections;
using TMPro;

public class MonteCarlo : MonoBehaviour
{
    public GameObject prefab;           // Prefab a instanciar
    public Transform cubo;              // Cubo donde se instanciarán los objetos
    public int cantidadMaxima = 10;     // Cantidad máxima de objetos
    public float intervalo = 0.5f;      // Tiempo entre instancias

    public Collider figura;             // Asigna la figura interna desde el inspector
    public TextMeshProUGUI textoDentro; // Arrastra aquí el TMP para "dentro"
    public TextMeshProUGUI textoFuera;  // Arrastra aquí el TMP para "fuera"
    public TextMeshProUGUI textoDivision; // Arrastra aquí el TMP para la división
    public TextMeshProUGUI textoVolumen; // Arrastra aquí el TMP para el volumen
    public Material materialDentro;    // Asigna el material para los que están dentro
    public Material materialFuera;     // Asigna el material para los que están fuera

    private int dentro = 0;
    private int fuera = 0;

    void Start()
    {
        StartCoroutine(InstanciarObjetos());
    }

    IEnumerator InstanciarObjetos()
    {
        BoxCollider box = cubo.GetComponent<BoxCollider>();
        if (box == null)
        {
            Debug.LogError("El cubo debe tener un BoxCollider.");
            yield break;
        }

        Vector3 centro = box.center + cubo.position;
        Vector3 size = box.size * 0.5f;

        for (int i = 0; i < cantidadMaxima; i++)
        {
            float x = Random.Range(centro.x - size.x, centro.x + size.x);
            float y = Random.Range(centro.y - size.y, centro.y + size.y);
            float z = Random.Range(centro.z - size.z, centro.z + size.z);

            Vector3 posicion = new Vector3(x, y, z);
            GameObject instancia = Instantiate(prefab, posicion, Quaternion.identity, cubo);

            // Verifica si la posición está realmente dentro de la figura
            bool estaDentro = false;
            if (figura != null)
            {
                Vector3 puntoMasCercano = figura.ClosestPoint(posicion);
                estaDentro = Vector3.Distance(puntoMasCercano, posicion) < 1e-4f;
            }

            if (estaDentro)
            {
                dentro++;
                if (materialDentro != null)
                {
                    Renderer rend = instancia.GetComponent<Renderer>();
                    if (rend != null)
                        rend.material = materialDentro;
                }
            }
            else
            {
                fuera++;
                if (materialFuera != null)
                {
                    Renderer rend = instancia.GetComponent<Renderer>();
                    if (rend != null)
                        rend.material = materialFuera;
                }
            }

            // Actualiza los textos en tiempo real
            int total = dentro + fuera;
            if (textoDentro != null)
                textoDentro.text = $"Dentro: {dentro}";
            if (textoFuera != null)
                textoFuera.text = $"Fuera: {fuera}";
            if (textoDivision != null)
            {
                string division = fuera > 0 ? ((float)dentro / fuera).ToString("F2") : "∞";
                textoDivision.text = $"Dentro/Fuera: {division}";
            }
            if (textoVolumen != null)
            {
                float volumenCubo = box.size.x * box.size.y * box.size.z;
                float proporcion = total > 0 ? (float)dentro / total : 0f;
                float volumenEstimado = proporcion * volumenCubo;
                textoVolumen.text = $"Volumen estimado: {volumenEstimado:F4}";
            }

            yield return new WaitForSeconds(intervalo);
        }
    }
}
