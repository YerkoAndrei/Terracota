using Stride.Engine;
using Stride.BepuPhysics.Definitions.Contacts;

namespace Terracota;

public class ElementoSensor : StartupScript, IContactHandler
{
    public bool NoContactResponse => true;

    private List<Entity> colisiones;

    public override void Start()
    {
        colisiones = new List<Entity>();
    }

    void IContactHandler.OnStartedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        colisiones.Add(contactos.Other.Entity);
    }

    void IContactHandler.OnStoppedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        colisiones.Remove(contactos.Other.Entity);
    }

    public List<Entity> ObtenerColisiones()
    {
        return colisiones;
    }
}
