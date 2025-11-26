using UnityEngine;
using System.Collections;

public class AparicionConductor : MonoBehaviour
{
    [Header("Objetos del bus")]
    public GameObject cuerpoConductor;
    public Animator animPuertasBus;
    public Animator animTransmilenio;

    [Header("UI Mision 1")]
    public MissionManager missionManager;
    public float delayMision = 1.5f;
    private float delayConductor = 0.2f;

    [Header("Ambiente")]
    public bool activarFog = true;
    public float fogTargetDensity = 0.1f;
    public float fogTransitionSpeed = 0.5f;

    [Header("Simulación de movimiento")]
    public GameObject imagenesMovimiento;
    public float delayActivarMovimiento = 2f;

    [Header("Trigger de Activación")]
    public GameObject TriggerMision1;

    [Header("Configuración Animación")]
    [Tooltip("Nombre del AnimationClip (no del estado). Revisa en Animations folder")]
    public string nombreClipAnimacion = "Arrancar";
    [Tooltip("Margen de seguridad después de terminar (segundos)")]
    public float margenSeguridad = 0.3f;

    private CharacterController playerCC;
    private Transform player;
    private bool jugadorEnProceso = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !jugadorEnProceso)
        {
            jugadorEnProceso = true;
            player = other.transform;

            playerCC = player.GetComponent<CharacterController>();

            if (playerCC == null)
            {
                Debug.LogError("❌ El jugador no tiene CharacterController!");
                jugadorEnProceso = false;
                return;
            }

            if (animTransmilenio == null)
            {
                Debug.LogError("❌ Falta asignar el Animator del Transmilenio!");
                jugadorEnProceso = false;
                return;
            }

            animPuertasBus?.SetTrigger("Cerrar");

            StartCoroutine(ActivarConductorConDelay());
            StartCoroutine(ActivarMisionConDelay());
            if (activarFog) StartCoroutine(TransicionFog());
            StartCoroutine(ActivarMovimiento());
            StartCoroutine(DesactivarTrigger());

            StartCoroutine(SecuenciaCompletaJugador());
        }
    }

    private IEnumerator ActivarConductorConDelay()
    {
        yield return new WaitForSeconds(delayConductor);
        cuerpoConductor.SetActive(true);
    }

    private IEnumerator ActivarMisionConDelay()
    {
        yield return new WaitForSeconds(delayMision);
        missionManager.ActivarMision("Busca el martillo de emergencia");
    }

    private IEnumerator TransicionFog()
    {
        float startFog = RenderSettings.fogDensity;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * fogTransitionSpeed;
            RenderSettings.fogDensity = Mathf.Lerp(startFog, fogTargetDensity, t);
            yield return null;
        }
    }

    private IEnumerator ActivarMovimiento()
    {
        yield return new WaitForSeconds(delayActivarMovimiento);
        imagenesMovimiento?.SetActive(true);
    }

    private IEnumerator DesactivarTrigger()
    {
        yield return new WaitForSeconds(3);
        TriggerMision1.SetActive(false);
    }

    private IEnumerator SecuenciaCompletaJugador()
    {
        Debug.Log("=== INICIANDO SECUENCIA ===");
        yield return new WaitForSeconds(0.5f);

        // Activar animación
        animTransmilenio.SetTrigger("Arrancar");
        Debug.Log("🎬 Trigger 'Arrancar' activado");

        // Esperar que se active
        yield return new WaitForSeconds(0.1f);

        // Parentar y desactivar control
        Debug.Log("🚌 Parentando jugador al bus");
        Debug.Log($"   Player antes: parent = {player.parent?.name ?? "null"}");

        player.SetParent(animTransmilenio.transform);
        playerCC.enabled = false;

        Debug.Log($"   Player después: parent = {player.parent?.name ?? "null"}");
        Debug.Log($"   CharacterController.enabled = {playerCC.enabled}");

        // OBTENER DURACIÓN REAL DE LA ANIMACIÓN
        float duracionReal = ObtenerDuracionAnimacion();

        if (duracionReal > 0)
        {
            Debug.Log($"⏱️ Duración detectada: {duracionReal}s (+ {margenSeguridad}s margen)");
            yield return new WaitForSeconds(duracionReal + margenSeguridad);
        }
        else
        {
            Debug.LogWarning("⚠️ No se pudo obtener duración. Usando 3s por defecto");
            yield return new WaitForSeconds(3f);
        }

        Debug.Log("✅ Tiempo cumplido - Liberando jugador");
        LiberarJugador();
    }

    /// <summary>
    /// Obtiene la duración real del AnimationClip
    /// </summary>
    private float ObtenerDuracionAnimacion()
    {
        if (animTransmilenio == null || animTransmilenio.runtimeAnimatorController == null)
        {
            Debug.LogError("❌ Animator o RuntimeAnimatorController es null");
            return -1f;
        }

        RuntimeAnimatorController ac = animTransmilenio.runtimeAnimatorController;

        foreach (AnimationClip clip in ac.animationClips)
        {
            Debug.Log($"🔍 Clip encontrado: '{clip.name}' (duración: {clip.length}s)");

            if (clip.name == nombreClipAnimacion ||
                clip.name.Contains(nombreClipAnimacion))
            {
                Debug.Log($"✅ ¡Clip '{clip.name}' coincide! Duración: {clip.length}s");
                return clip.length;
            }
        }

        Debug.LogWarning($"⚠️ No se encontró clip con nombre '{nombreClipAnimacion}'");
        Debug.Log("💡 Clips disponibles:");
        foreach (AnimationClip clip in ac.animationClips)
        {
            Debug.Log($"   - {clip.name}");
        }

        return -1f;
    }

    /// <summary>
    /// Libera al jugador del bus y reactiva el CharacterController
    /// </summary>
    private void LiberarJugador()
    {
        Debug.Log("=== LIBERANDO JUGADOR ===");

        if (player == null)
        {
            Debug.LogError("❌ Player es null!");
            jugadorEnProceso = false;
            return;
        }

        if (playerCC == null)
        {
            Debug.LogError("❌ CharacterController es null!");
            jugadorEnProceso = false;
            return;
        }

        Debug.Log($"   Player antes: parent = {player.parent?.name ?? "null"}");
        Debug.Log($"   CharacterController.enabled antes = {playerCC.enabled}");

        // Guardar posición world
        Vector3 posicionMundo = player.position;
        Quaternion rotacionMundo = player.rotation;

        // DESPARENTAR PRIMERO
        player.SetParent(null);
        Debug.Log($"✅ Parent eliminado: {player.parent == null}");

        // Asegurar posición
        player.position = posicionMundo;
        player.rotation = rotacionMundo;

        // MÉTODO 1: Reactivar directamente
        playerCC.enabled = true;
        Debug.Log($"   Método 1 - CharacterController.enabled = {playerCC.enabled}");

        // MÉTODO 2: Si no funciona, forzar con SetActive
        if (!playerCC.enabled)
        {
            Debug.LogWarning("⚠️ Método 1 falló, usando Método 2...");
            player.gameObject.SetActive(false);
            player.gameObject.SetActive(true);

            // Re-obtener referencia por si acaso
            playerCC = player.GetComponent<CharacterController>();
            playerCC.enabled = true;
            Debug.Log($"   Método 2 - CharacterController.enabled = {playerCC.enabled}");
        }

        // Verificación final
        Debug.Log("=== ESTADO FINAL ===");
        Debug.Log($"   Player.parent = {player.parent?.name ?? "null"}");
        Debug.Log($"   GameObject.activeSelf = {player.gameObject.activeSelf}");
        Debug.Log($"   CharacterController.enabled = {playerCC.enabled}");
        Debug.Log($"   CharacterController.isGrounded = {playerCC.isGrounded}");

        if (player.parent == null && playerCC.enabled)
        {
            Debug.Log("✅✅✅ JUGADOR LIBERADO CORRECTAMENTE ✅✅✅");
        }
        else
        {
            Debug.LogError("❌❌❌ ALGO SALIÓ MAL ❌❌❌");
        }

        jugadorEnProceso = false;
    }

    // MÉTODO DE DEBUG
    [ContextMenu("Debug - Info Completa")]
    private void DebugInfoCompleta()
    {
        if (animTransmilenio == null)
        {
            Debug.LogWarning("❌ No hay Animator asignado");
            return;
        }

        Debug.Log("=== INFORMACIÓN DEL ANIMATOR ===");
        Debug.Log($"Nombre: {animTransmilenio.name}");
        Debug.Log($"Capas: {animTransmilenio.layerCount}");

        RuntimeAnimatorController ac = animTransmilenio.runtimeAnimatorController;

        if (ac != null)
        {
            Debug.Log("\n=== ANIMATION CLIPS ===");
            foreach (AnimationClip clip in ac.animationClips)
            {
                Debug.Log($"📹 '{clip.name}' - {clip.length}s - Loop: {clip.isLooping}");
            }
        }

        if (player != null)
        {
            Debug.Log("\n=== INFO DEL JUGADOR ===");
            Debug.Log($"Nombre: {player.name}");
            Debug.Log($"Parent: {player.parent?.name ?? "null"}");
            Debug.Log($"Position: {player.position}");

            if (playerCC != null)
            {
                Debug.Log($"CharacterController.enabled: {playerCC.enabled}");
                Debug.Log($"CharacterController.isGrounded: {playerCC.isGrounded}");
            }
        }
    }

    [ContextMenu("Debug - Forzar Liberación")]
    private void ForzarLiberacion()
    {
        if (player != null)
        {
            LiberarJugador();
        }
        else
        {
            Debug.LogWarning("No hay jugador para liberar");
        }
    }
}