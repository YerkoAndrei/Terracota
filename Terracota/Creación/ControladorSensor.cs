using Stride.Engine;
using Stride.BepuPhysics.Definitions.Contacts;
using Stride.Core.Mathematics;

namespace Terracota;

using static Constantes;

public class ControladorSensor : StartupScript, IContactHandler
{
    public bool NoContactResponse => true;
    public List<ElementoSensor> sensores = new List<ElementoSensor> { };

    private TipoBloque tipoBloqueActual;
    private List<string> colisiones;

    public override void Start()
    {
        colisiones = new List<string>();
    }

    void IContactHandler.OnStartedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        colisiones.Add(contactos.Other.Entity.Name);
    }

    void IContactHandler.OnStoppedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        colisiones.Remove(contactos.Other.Entity.Name);
    }

    public void ActualizarPosición(Vector3 nuevaPosición)
    {
        nuevaPosición.Y = 0;
        Entity.Transform.Position = nuevaPosición;
    }

    public int ObtenerAltura(Entity bloqueActual)
    {
        // Estatua solo toca piso
        if (tipoBloqueActual == TipoBloque.estatua)
            return 0;

        // Si bloque toca Estatua, también 0
        if (sensores[0].ObtenerColisiones().Where(o => (o.GetParent().Get<ElementoCreación>() != null && o.GetParent().Get<ElementoCreación>().tipoBloque == TipoBloque.estatua) ||
                                              (o.GetParent().Get<ElementoCreación>() != null && o.GetParent().Get<ElementoCreación>().tipoBloque == TipoBloque.estatua)).ToArray().Length > 0)
            return 0;

        // Controla posiciones
        if (sensores[2].ObtenerColisiones().Count > 1 && sensores[3].ObtenerColisiones().Count == 0)
            return VerificarSuelo(bloqueActual, 3);
        if (sensores[1].ObtenerColisiones().Count > 1 && sensores[2].ObtenerColisiones().Count == 0)
            return VerificarSuelo(bloqueActual, 2);
        if (sensores[0].ObtenerColisiones().Count > 1 && sensores[1].ObtenerColisiones().Count == 0)
            return VerificarSuelo(bloqueActual, 1);

        if (sensores[2].ObtenerColisiones().Count > 0 && sensores[3].ObtenerColisiones().Count > 0)
            return VerificarSuelo(bloqueActual, 3);
        if (sensores[1].ObtenerColisiones().Count > 0 && sensores[2].ObtenerColisiones().Count > 0)
            return VerificarSuelo(bloqueActual, 2);
        if (sensores[0].ObtenerColisiones().Count > 0 && sensores[1].ObtenerColisiones().Count > 0)
            return VerificarSuelo(bloqueActual, 1);

        return 0;
    }

    public int VerificarSuelo(Entity bloqueActual, int altura)
    {
        // Revisa colisiones, excepto bloque actual, para forzar altura actual
        var colisiones0 = sensores[0].ObtenerColisiones().Where(o => o.GetParent() != bloqueActual && o.GetParent() != bloqueActual).ToArray();
        var colisiones1 = sensores[1].ObtenerColisiones().Where(o => o.GetParent() != bloqueActual && o.GetParent() != bloqueActual).ToArray();
        var colisiones2 = sensores[2].ObtenerColisiones().Where(o => o.GetParent() != bloqueActual && o.GetParent() != bloqueActual).ToArray();
        var colisiones3 = sensores[3].ObtenerColisiones().Where(o => o.GetParent() != bloqueActual && o.GetParent() != bloqueActual).ToArray();

        // ¿Optimizar?
        if (colisiones0.Length == 0)
            return 0;
        if (colisiones1.Length == 0)
            return 1;
        if (colisiones2.Length == 0)
            return 2;
        if (colisiones3.Length == 0)
            return 3;

        return altura;
    }

    public void ReiniciarCuerpo(TipoBloque tipoBloque, Quaternion rotación)
    {
        Entity.Transform.Rotation = rotación;
        tipoBloqueActual = tipoBloque;
        switch (tipoBloque)
        {
            case TipoBloque.estatua:
                Entity.Transform.Scale = new Vector3(1.5f, 1, 1.5f);
                break;
            case TipoBloque.corto:
                Entity.Transform.Scale = new Vector3(1, 1, 1);
                break;
            case TipoBloque.largo:
                Entity.Transform.Scale = new Vector3(2, 1, 1);
                break;
        }
    }

    public bool EsPosibleColocar()
    {
        return colisiones.Count(o => o.Contains("Límite")) <= 0;
    }

    public void Rotar(float rotación)
    {
        Entity.Transform.Rotation *= Quaternion.RotationY(MathUtil.DegreesToRadians(rotación));
    }
}
