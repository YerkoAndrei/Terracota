using Stride.Engine;
using Stride.Core.Mathematics;
using Stride.BepuPhysics;
using Stride.BepuPhysics.Definitions.Colliders;
using Stride.BepuPhysics.Definitions.Contacts;

namespace Terracota;

using static Utilidades;
using static Constantes;

public class ControladorBola : StartupScript, IContactHandler
{
    public bool NoContactResponse => true;

    public TipoProyectil tipoProyectil;
    public TipoJugador tipoJugador;
    public int maxColisiones;
    public Prefab prefabPartículas;

    private BodyComponent cuerpo;
    private Vector3 posiciónInicial;
    private Vector3 escalaInicial;
    private float masaInicial;
    private float duraciónGuardado;
    private int colisiones;
    private bool activo;
    private bool guardando;

    private float fuerzaSonido;

    public override void Start()
    {
        cuerpo = Entity.Get<BodyComponent>();
        duraciónGuardado = 0.5f;

        // Valores iniciales
        posiciónInicial = Entity.Transform.Position;
        escalaInicial = Entity.Transform.Scale;
        if (cuerpo.Collider is CompoundCollider compuesto)
            masaInicial = compuesto.Colliders[0].Mass;

        _ = Ocultar();
    }

    void IContactHandler.OnStartedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        if (!activo)
            return;

        // Metralla con metralla no cuenta como colisión
        if (contactos.Other.CollisionLayer == CollisionLayer.Layer0)
            return;

        colisiones++;
        MostrarEfectos();

        // Solo suena cuando colisiona con estáticos
        if (contactos.EventSource.Entity.Get<ElementoSonido>() == null && contactos.Other.Entity.Get<ElementoSonido>() == null)
        {
            fuerzaSonido = ObtenerMayorFuerzaLinearNormalizada();
            SistemaSonido.SonarBola(fuerzaSonido);
        }

        // Evita colisiones innecesarias
        if (colisiones >= maxColisiones)
            _ = Guardar();
    }

    public async void Disparar(Vector3 posición, Vector3 rotación, float aleatorio, Vector3 fuerza)
    {
        // Espera posible diferencia
        if (activo)
            await Ocultar();

        colisiones = 0;
        guardando = false;
        activo = true;

        Entity.Transform.Position = posiciónInicial + posición;
        Entity.Transform.RotationEulerXYZ = rotación;
        Entity.Transform.Scale = escalaInicial;

        cuerpo.Awake = true;
        cuerpo.Kinematic = false;

        if (cuerpo.Collider is CompoundCollider compuesto)
            compuesto.Colliders[0].Mass = masaInicial + aleatorio;

        cuerpo.ApplyLinearImpulse(fuerza);

        // Tiempo de vida
        _ = ContarVida();
    }

    private void MostrarEfectos()
    {
        var partícula = prefabPartículas.Instantiate()[0];
        switch (tipoProyectil)
        {
            case TipoProyectil.bola:
                partícula.Transform.Scale *= 1.1f;
                break;
            case TipoProyectil.metralla:
                partícula.Transform.Scale *= 0.4f;
                break;
        }

        partícula.Transform.Position = Entity.Transform.Position;
        Entity.Scene.Entities.Add(partícula);

        // Posterior destrucción
        _ = ContarVidaPartícula(partícula);
    }

    private async Task ContarVidaPartícula(Entity partícula)
    {
        // Duración partícula
        await Task.Delay(1000);
        Entity.Scene.Entities.Remove(partícula);
    }

    private async Task ContarVida()
    {
        // Duración según tipo de juego
        var duración = duraciónTurnoLocal;

        if (SistemaRed.ObtenerJugando())
            duración = duraciónTurnoRemoto + 400;

        if (activo)
        {
            await Task.Delay(duración);
            await Guardar();
        }
    }

    private async Task Guardar()
    {
        if (guardando) return;
        guardando = true;

        float tiempoLerp = 0;
        float tiempo = 0;

        var inicial = Entity.Transform.Scale;
        while (tiempoLerp < duraciónGuardado && activo)
        {
            tiempo = SistemaAnimación.EvaluarRápido(tiempoLerp / duraciónGuardado);

            Entity.Transform.Scale = Vector3.Lerp(inicial, Vector3.Zero, tiempo);
            tiempoLerp += (float)Game.UpdateTime.WarpElapsed.TotalSeconds;
            await Task.Delay(1);
        }

        // Fin
        if (activo)
            await Ocultar();
    }

    private async Task Ocultar()
    {
        activo = false;

        cuerpo.Kinematic = true;
        cuerpo.LinearVelocity = Vector3.Zero;
        cuerpo.Awake = false;

        Entity.Transform.Scale = Vector3.Zero;
        Entity.Transform.Position = posiciónInicial - Vector3.UnitY;

        // Espera lerp
        await Task.Delay(3);
    }

    public float ObtenerMayorFuerzaLinearNormalizada()
    {
        // Encuentra mayor velocidad normalizada
        var velocidad = cuerpo.LinearVelocity;
        velocidad.Normalize();

        switch (tipoProyectil)
        {
            default:
            case TipoProyectil.bola:
                return ObtenerMayorValor(velocidad);
            case TipoProyectil.metralla:
                return ObtenerMayorValor(velocidad) * 0.4f;
        }
    }

    public void ActualizarFísicas(float[] matriz)
    {
        cuerpo.Entity.Transform.Position = new Vector3(matriz[1], matriz[2], matriz[3]);
        cuerpo.Entity.Transform.Rotation = new Quaternion(matriz[4], matriz[5], matriz[6], matriz[7]);
        cuerpo.Entity.Transform.Scale = new Vector3(matriz[8], matriz[9], matriz[10]);

        // Sonido
        if (matriz[0] > 0)
            SistemaSonido.SonarBola(fuerzaSonido);
    }

    public float[] ObtenerFísicas()
    {
        var sonido = fuerzaSonido;
        fuerzaSonido = 0;

        // Anfitrión obtiene físicas
        // Huésped actualiza sin física
        return new float[]
        {
            sonido,
            cuerpo.Entity.Transform.Position.X,
            cuerpo.Entity.Transform.Position.Y,
            cuerpo.Entity.Transform.Position.Z,
            cuerpo.Entity.Transform.Rotation.X,
            cuerpo.Entity.Transform.Rotation.Y,
            cuerpo.Entity.Transform.Rotation.Z,
            cuerpo.Entity.Transform.Rotation.W,
            cuerpo.Entity.Transform.Scale.X,
            cuerpo.Entity.Transform.Scale.Y,
            cuerpo.Entity.Transform.Scale.Z
        };
    }
}
