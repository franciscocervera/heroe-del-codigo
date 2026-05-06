using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Renderer fondo;
    private Material fondoMaterial;

    void Start()
    {
        if (fondo != null)
        {
            // Clona el material para evitar modificar el material compartido
            fondoMaterial = fondo.material;
        }
        else
        {
            Debug.LogWarning("No se asignó el Renderer del fondo en el Inspector.");
        }
    }

    void Update()
    {
        if (fondoMaterial != null)
        {
            // Mueve la textura en el eje X suavemente
            Vector2 offset = fondoMaterial.mainTextureOffset;
            offset.x += 0.02f * Time.deltaTime;
            fondoMaterial.mainTextureOffset = offset;
        }
    }
}