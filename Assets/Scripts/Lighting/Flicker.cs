using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;

namespace Lighting {
    public class Flicker : MonoBehaviour {
        private Light2D light2D;
        private float baseIntensity;
        private float flickerAmount = 0.5f;
        private float flickerSpeed = 0.1f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Awake() {
            light2D = GetComponent<Light2D>();
            baseIntensity = light2D.intensity;
        }

        // Update is called once per frame
        private void Update() {
            //light2D.intensity = baseIntensity * (1 - Random.Range(0f, flickerAmount));
        }

        private IEnumerator FlickerLight() {
            while (true) {
                // 0 -> 0.2f up
                // 0.2f -> 0 down
                // 0.2f up
                // 0.2f down
                // 0.2f up
                // 0.2f up
                for (int i = 1; i <= 4; i++) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
                for (int i = 4; i >= 1; i--) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
                for (int i = 1; i <= 4; i++) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
                for (int i = 4; i >= 1; i--) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
                for (int i = 1; i <= 8; i++) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
                yield return new WaitForSeconds(0.05f);
                for (int i = 8; i >= 4; i--) {
                    light2D.intensity = baseIntensity * (i*0.25f);
                    yield return new WaitForSeconds(0.05f);
                }
            }
        }

        private void OnEnable() {
            StartCoroutine(FlickerLight());
        }

        private void OnDisable() {
            light2D.intensity = baseIntensity;
        }
    }
}