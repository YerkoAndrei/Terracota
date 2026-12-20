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
    public BodyComponent lanza;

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
    }

    public void Iniciar()
    {
        activo = true;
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
        lanza.SpringFrequency = 0;

        // Cambia masa de colliders
        if (cuerpo.Collider is CompoundCollider compuesto)
            compuesto.Colliders[0].Mass = 0;

        activo = false;
        iPartida.DesactivarEstatua(jugador);
    }
}
