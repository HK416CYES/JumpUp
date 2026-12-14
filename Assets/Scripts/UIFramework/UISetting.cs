using System;
using System.Collections.Generic;
using UIFramework.Core;
using UnityEngine;

namespace UIFramework {
    [CreateAssetMenu(fileName = "UISetting", menuName = "UI/UI Setting")]
    public class UISetting : ScriptableObject {
        [SerializeField] private UIFrame templateUIPrefab;
        [SerializeField] private List<GameObject> screensToRegister = new();
        [SerializeField] private bool deactivateScreenGOs = true;
        [SerializeField] private List<GameObject> lruScreens = new();
        [SerializeField] [Min(0)] private int hiddenCapacity = 2;
        [SerializeField] [Min(0)] private float hiddenGraceSeconds = 5f;

        public UIFrame CreateUIInstance(bool instanceAndRegisterScreens = true) {
            if (!templateUIPrefab) throw new InvalidOperationException("Missing UIFrame prefab");
            var ids = new HashSet<string>();
            if (instanceAndRegisterScreens)
                foreach (var screen in screensToRegister) {
                    if (!screen || screen.GetComponent<IScreenController>() == null || !ids.Add(screen.name))
                        throw new InvalidOperationException("Missing controller or duplicate screen in " + name);
                    if (deactivateScreenGOs && screen.activeSelf)
                        throw new InvalidOperationException("Registered screen prefabs must be inactive: " + screen.name);
                }

            UIFrame frame = null;
            if (instanceAndRegisterScreens && lruScreens.Exists(p => !p || !screensToRegister.Contains(p)))
                throw new InvalidOperationException("Unknown LRU screen in " + name);
            try {
                frame = Instantiate(templateUIPrefab);
                frame.Initialize();
                frame.ConfigureCache(hiddenCapacity, hiddenGraceSeconds);
                if (instanceAndRegisterScreens)
                    foreach (var screen in screensToRegister) {
                        if (lruScreens.Contains(screen)) {
                            frame.RegisterLazy(screen);
                            continue;
                        }

                        var instance = Instantiate(screen, frame.transform);
                        frame.RegisterScreen(screen.name, instance.GetComponent<IScreenController>(), instance.transform);
                    }

                return frame;
            }
            catch {
                if (frame) Destroy(frame.gameObject);
                throw;
            }
        }

        private void OnValidate() {
            if (screensToRegister == null) screensToRegister = new List<GameObject>();
        }
    }
}