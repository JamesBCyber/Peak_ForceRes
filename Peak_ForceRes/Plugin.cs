using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Peak_ForceRes
{
    [BepInPlugin("xyz.jamesbcyber.ForceRes", "ForceRes", "0.0.0.1")]
    public class Plugin : BaseUnityPlugin
    {

        private static ManualLogSource logSource;
        public static ConfigEntry<int> x_res;
        public static ConfigEntry<int> y_res;

        private void Awake()
        {
            base.Logger.LogInfo("[Resolution Manager] Plugin loaded and initialized.");
            logSource = new ManualLogSource("Resolution Manager");
            x_res = Config.Bind("Resolution", "X Resolution", 800, "");
            y_res = Config.Bind("Resolution", "Y Resolution", 450, "");
            
        }
        private void Start()
        {
            ProxyScreen(Plugin.x_res.Value, Plugin.y_res.Value, true);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                ProxyScreen(450, 250, true);
            }
            if (Input.GetKeyDown(KeyCode.F4))
            {
                ProxyScreen(640, 360, true);
            }
            if (Input.GetKeyDown(KeyCode.F3))
            {
                ProxyScreen(800, 450, true);
            }
            if (Input.GetKeyDown(KeyCode.F2))
            {
                ProxyScreen(960, 540, true);
            }
            if (Input.GetKeyDown(KeyCode.F1))
            {
                ProxyScreen(1280, 720, true);
            }
        }
        public void ProxyScreen(int x, int y, bool idk)
        {
            Screen.SetResolution(x, y, idk);
            logSource.LogInfo($"Resolution set to {x}x{y}");
            Plugin.x_res.Value = x;
            Plugin.y_res.Value = y;
        }
    }
}
