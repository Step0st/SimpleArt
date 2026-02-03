using UnityEngine;

public class LoadingCircle : MonoBehaviour {
    [SerializeField] private float rotateAngle = -45f;
    [SerializeField] private float rotateTime = 0.1f;
    private float timer = 0f;
    private bool nowLoading = false;
    private Transform cachedTransform;

    private void Awake() {
        cachedTransform = transform;
    }
    private void Update() {
        if (nowLoading) {
            timer += Time.deltaTime;

            if (timer > rotateTime) {
                cachedTransform.Rotate(0f, 0f, rotateAngle);
                timer = 0f;
            }
        }
    }

    private void OnEnable() {
        nowLoading = true;
    }

    private void OnDisable() {
        nowLoading = false;
    }
}