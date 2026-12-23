using Stride.Engine;
using Stride.Audio;
using Stride.Core.Mathematics;
using Stride.BepuPhysics;
using Stride.BepuPhysics.Definitions.Contacts;

namespace Terracota;

using static Utilidades;
using static Constantes;

public class ElementoSonido : StartupScript, IContactHandler
{
    public bool NoContactResponse => false;

    private BodyComponent cuerpo;
    private SoundInstance instanciaSonido;
    private IPartida iPartida;

    private float fuerzaSonido;
    private float sensiblidadLinear;
    private float sensiblidadAngular;

    public override void Start()
    {
        var controlador = Entity.Scene.Entities.FirstOrDefault(o => o.Name == "ControladorPartida");
        foreach (var componente in controlador.Components)
        {
            if (componente is IPartida)
            {
                iPartida = (IPartida)componente;
                break;
            }
        }

        var elemento = Entity.Get<ElementoBloque>();

        cuerpo = elemento.cuerpo;
        instanciaSonido = SistemaSonido.CrearInstancia(elemento.tipoBloque);

        // Sensibilidades para que suene
        sensiblidadLinear = 0.025f;
        sensiblidadAngular = 0.02f;
        fuerzaSonido = 0;
    }

    void IContactHandler.OnStartedTouching<TManifold>(Contacts<TManifold> contactos)
    {
        // Obtiene controlador bola
        var controladorBola = contactos.EventSource.Entity.Get<ControladorBola>();
        if (controladorBola == null)
            controladorBola = contactos.Other.Entity.Get<ControladorBola>();

        // Solo suena con cierta fuerza
        if (ObtenerMayorFuerzaLinear() >= sensiblidadLinear && controladorBola == null)
        {
            // Volumen base velocidad linear
            fuerzaSonido = ObtenerMayorFuerzaLinearNormalizada();
        }
        else if (ObtenerMayorFuerzaLinear() < sensiblidadLinear && ObtenerMayorFuerzaAngular() >= sensiblidadAngular && controladorBola == null)
        {
            // Volumen base velocidad angular
            fuerzaSonido = ObtenerMayorFuerzaAngularNormalizada();
        }
        else if (controladorBola != null)
        {
            // Volumen base velocidad bola
            var multiplicador = 1f;
            if (controladorBola.tipoProyectil == TipoProyectil.metralla)
                multiplicador = 0.4f;

            fuerzaSonido = controladorBola.ObtenerMayorFuerzaLinearNormalizada() * multiplicador;
        }

        if (fuerzaSonido > 0)
            SonarBloqueFísico(fuerzaSonido);
    }

    public void SonarBloqueFísico(float fuerza)
    {
        if (instanciaSonido.PlayState == Stride.Media.PlayState.Playing || !iPartida.ObtenerActivo())
            return;

        // Volumen y pitch aleatorio da más vida a los sonidos
        var volumen = (SistemaSonido.ObtenerVolumen(Configuraciones.volumenEfectos) * fuerza) - RangoAleatorio(0, 0.4f);
        instanciaSonido.Volume = MathUtil.Clamp(volumen, 0, 1);
        instanciaSonido.Pitch = RangoAleatorio(0.8f, 1.2f);
        instanciaSonido.Play();
    }

    // Encuentra mayor velocidad sin normalizar
    public float ObtenerMayorFuerzaLinear()
    {
        var velocidad = cuerpo.LinearVelocity;
        return ObtenerMayorValor(velocidad);
    }

    public float ObtenerMayorFuerzaAngular()
    {
        var velocidad = cuerpo.AngularVelocity;
        return ObtenerMayorValor(velocidad);
    }

    // Encuentra mayor velocidad normalizada
    public float ObtenerMayorFuerzaLinearNormalizada()
    {
        var velocidad = cuerpo.LinearVelocity;
        velocidad.Normalize();
        return ObtenerMayorValor(velocidad);
    }

    public float ObtenerMayorFuerzaAngularNormalizada()
    {
        var velocidad = cuerpo.AngularVelocity;
        velocidad.Normalize();
        return ObtenerMayorValor(velocidad);
    }

    public float ObtenerFuerzaSonido()
    {
        var sonido = fuerzaSonido;
        fuerzaSonido = 0;
        return sonido;
    }
}
