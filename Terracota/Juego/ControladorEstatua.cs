using Stride.Engine;
using Stride.BepuPhysics;
using Stride.BepuPhysics.Definitions.Colliders;
using Stride.BepuPhysics.Definitions.Contacts;

namespace Terracota;

using static Constantes;

public class ControladorEstatua : StartupScript, IContactHandler
{
    public bool NoContactResponse => true;

    public TipoJugador jugador;
    public BodyComponent cuerpo;
    public BodyComponent cabeza;

    private IPartida iPartida;
    private bool activo;

    public override void Start()
    {
        // Encuentra interface
        var controlador = Entity.Scene.Entities.FirstOrDefault(e => e.Name == "ControladorPartida");
        foreach (var componente in controlador.Components)
        {
            if (componente is IPartida)
            {
                iPartida = (IPartida)componente;
                break;
            }
        }

        // Necesario para posicionamiento
        cabeza.Awake = false;
    }

    public void Iniciar()
    {
        activo = true;
        cabeza.Awake = true;
    }

    void IContactHandler.OnStartedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        if (!activo)
            return;

        DesactivarEstatua();
    }

    private void DesactivarEstatua()
    {
        cuerpo.SpringFrequency = 0;

        // Cambia masa de collider
        if (cuerpo.Collider is CompoundCollider compuesto)
            compuesto.Colliders[0].Mass = 1000;

        activo = false;
        cabeza.Awake = false;
        iPartida.DesactivarEstatua(jugador);
    }
}
