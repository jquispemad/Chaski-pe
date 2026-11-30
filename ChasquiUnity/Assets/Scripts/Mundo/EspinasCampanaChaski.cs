using UnityEngine;

public sealed class EspinasCampanaChaski : MonoBehaviour
{
    public NivelCampanaChaski nivel;

    void OnTriggerEnter(Collider otro) => Tocar(otro);
    void OnTriggerStay(Collider otro) => Tocar(otro);

    void Tocar(Collider otro)
    {
        if (nivel != null && otro.GetComponent<ChasquiMovimiento>() == nivel.jugador)
            nivel.RecibirDano(17);
    }
}
