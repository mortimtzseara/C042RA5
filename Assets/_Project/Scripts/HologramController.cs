using UnityEngine;
using UnityEngine.InputSystem;
public class HologramController : MonoBehaviour
{
    Color colorOriginal;
    [SerializeField] Color colorNou;
    Material material;
    bool colorCanviat;
    const string nomReferenceColor = "_HologramColor";

	void Start()
    {
        material = GetComponent<Renderer>().material;
        colorOriginal = material.GetColor(nomReferenceColor);
    }
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            colorCanviat = !colorCanviat;
            material.SetColor(nomReferenceColor, colorCanviat ? colorNou : colorOriginal);
        }
    }
}
