using UnityEngine;
using UnityEngine.Video;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class VRVideoTrigger_MetaRig : MonoBehaviour
{
    [Header("References")]
    public Transform cameraRigRoot;   // OVRCameraRig (root)
    public Transform hmdCamera;       // CenterEyeAnchor (o Main Camera del rig)
    public Transform povAnchor;       // punto davanti al quad
    public VideoPlayer videoPlayer;   // il tuo "videoplyer" che scrive su RenderTexture

    [Header("Options")]
    public string playerTag = "Player";
    public float startDelay = 0f;
    public bool matchYawOnly = true;  // allinea solo yaw (comfort)

    private bool started = false;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag(playerTag)) return;

        if (!started) StartCoroutine(StartVideoOnce());
        TeleportRigToAnchor();
    }

    IEnumerator StartVideoOnce()
    {
        started = true;

        if (startDelay > 0f)
            yield return new WaitForSeconds(startDelay);

        if (videoPlayer && !videoPlayer.isPrepared)
        {
            videoPlayer.Prepare();
            while (!videoPlayer.isPrepared) yield return null;
        }

        if (videoPlayer)
        {
            videoPlayer.time = 0;  // togli questa riga se NON vuoi ripartire da inizio
            videoPlayer.Play();
        }
    }

    void TeleportRigToAnchor()
    {
        if (!cameraRigRoot || !hmdCamera || !povAnchor) return;

        // opzionale: ruota il rig per far guardare lo schermo (solo yaw per comfort)
        if (matchYawOnly)
        {
            Vector3 from = hmdCamera.forward; from.y = 0; from.Normalize();
            Vector3 to   = povAnchor.forward;  to.y = 0;   to.Normalize();
            if (from.sqrMagnitude > 0.001f && to.sqrMagnitude > 0.001f)
            {
                float yaw = Vector3.SignedAngle(from, to, Vector3.up);
                cameraRigRoot.Rotate(0, yaw, 0, Space.World);
            }
        }
        else
        {
            // allineamento full (meno confortevole): ruota il rig come l'anchor
            Vector3 eul = povAnchor.eulerAngles;
            cameraRigRoot.rotation = Quaternion.Euler(0f, eul.y, 0f);
        }

        // poi trasla in modo che l'HMD combaci con l'anchor
        Vector3 delta = povAnchor.position - hmdCamera.position;
        cameraRigRoot.position += delta;
    }
}