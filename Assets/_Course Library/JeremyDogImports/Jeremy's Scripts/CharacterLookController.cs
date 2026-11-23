
using UnityEngine;

public class CharacterLookController : MonoBehaviour
{

    [Header("References")]
    public Transform leftEye;
    public Transform rightEye;
    public Transform headBone;
    public Transform aimTarget;

    [Header("Forward Reference")]
    public Transform forwardReference;



    // FOV

    [Header("Field of View")]
    [Range(0f, 180f)]
    public float maxLookAngle = 60f;



    // Eye Tracking

    [Header("Eye Tracking")]

    [Header("Individual Eye Offsets")]
    public Vector3 leftEyeOffset = new Vector3(90, 0, 0);
    public Vector3 rightEyeOffset = new Vector3(90, 0, 0);

    public float trackingSpeed = 12f;


    // Eye Darting

    [Header("Eye Darts")]
    public float dartAngle = 2.5f;
    public float dartIntervalMin = 0.4f;
    public float dartIntervalMax = 2.5f;

    [Range(0f, 1f)]
    public float centerReturnChance = 0.2f;

    private Vector2 currentDart;
    private Vector2 targetDart;

    private float timer;
    private float nextDart;

    private bool darting;



    // Head Track

    [Header("Head Tracking")]

    [Range(0f, 1f)]
    public float headInfluence = 0.4f;

    public float followSpeed = 3f;

    [Header("Head Rotation Offset")]
    public Vector3 rotationOffset = Vector3.zero;


    // Script function begin

    void Start()
    {
        ScheduleNextDart();

        // Use this GameObject as the forward reference
        // if no other reference was assigned
        if (forwardReference == null)
        {
            forwardReference = transform;
        }
    }


    // Main function updating thing

    void LateUpdate()
    {
        UpdateEyeTracking();
        UpdateHeadTracking();
    }



    // Check if target is in the FOV range

    bool IsTargetInFOV()
    {
        if (aimTarget == null || forwardReference == null)
            return false;

        Vector3 directionToTarget =
            aimTarget.position - forwardReference.position;

        float angle = Vector3.Angle(
            forwardReference.forward,
            directionToTarget
        );

        return angle <= maxLookAngle;
    }



    // Eye tracking function

    void UpdateEyeTracking()
    {
        if (leftEye == null || rightEye == null ||
            aimTarget == null || forwardReference == null)
            return;

        // Find character's forward rotation
        Quaternion forwardRotation =
            Quaternion.LookRotation(forwardReference.forward);

        // Check if target is outside the FOV
        if (!IsTargetInFOV())
        {
            // If not in fov, return to forward rotation
            leftEye.rotation = Quaternion.Slerp(
                leftEye.rotation,
                forwardRotation * Quaternion.Euler(leftEyeOffset),
                Time.deltaTime * trackingSpeed
            );

            rightEye.rotation = Quaternion.Slerp(
                rightEye.rotation,
                forwardRotation * Quaternion.Euler(rightEyeOffset),
                Time.deltaTime * trackingSpeed
            );

            // Reset eye darting
            currentDart = Vector2.zero;
            targetDart = Vector2.zero;
            darting = false;

            return;
        }

        UpdateEyeDarts();

        // Additive dart offset (darts on top of the aim at target)
        Vector3 adjustedTarget =
            aimTarget.position +
            aimTarget.right * (currentDart.x * Mathf.Deg2Rad) +
            aimTarget.up * (currentDart.y * Mathf.Deg2Rad);

        // Track each eye independently
        TrackEye(leftEye, adjustedTarget, leftEyeOffset);
        TrackEye(rightEye, adjustedTarget, rightEyeOffset);
    }


    void TrackEye(Transform eye, Vector3 target, Vector3 eyeOffset)
    {
        Vector3 direction = target - eye.position;

        Quaternion trackingRotation =
            Quaternion.LookRotation(direction) *
            Quaternion.Euler(eyeOffset);

        eye.rotation = Quaternion.Slerp(
            eye.rotation,
            trackingRotation,
            Time.deltaTime * trackingSpeed
        );
    }



    // Eye dart functions

    void UpdateEyeDarts()
    {
        timer += Time.deltaTime;

        if (timer >= nextDart)
        {
            timer = 0f;

            if (Random.value < centerReturnChance)
            {
                targetDart = Vector2.zero;
            }
            else
            {
                targetDart =
                    Random.insideUnitCircle * dartAngle;
            }

            darting = true;

            nextDart = Random.Range(
                dartIntervalMin,
                dartIntervalMax
            );
        }

        if (darting)
        {
            currentDart = Vector2.MoveTowards(
                currentDart,
                targetDart,
                dartAngle * 50f * Time.deltaTime
            );

            if (Vector2.Distance(currentDart, targetDart) < 0.01f)
            {
                darting = false;
            }
        }
    }


    void ScheduleNextDart()
    {
        timer = 0f;

        nextDart = Random.Range(
            dartIntervalMin,
            dartIntervalMax
        );
    }



    // Head track functions

    void UpdateHeadTracking()
    {
        if (headBone == null || aimTarget == null ||
            forwardReference == null)
            return;

        //Find default forward rotation
        Quaternion forwardRotation =
            Quaternion.LookRotation(forwardReference.forward);

        // Make head rotation face forward rotation
        Quaternion influencedRotation =
            forwardRotation * Quaternion.Euler(rotationOffset);

        // Check that it's within the FOV
        if (IsTargetInFOV())
        {
            Vector3 direction =
                aimTarget.position - headBone.position;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction) *
                Quaternion.Euler(rotationOffset);

            // Blend between forward and default rotation
            influencedRotation = Quaternion.Slerp(
                influencedRotation,
                targetRotation,
                headInfluence
            );
        }

        // Applies rotation
        headBone.rotation = Quaternion.Slerp(
            headBone.rotation,
            influencedRotation,
            Time.deltaTime * followSpeed
        );
    }
}
