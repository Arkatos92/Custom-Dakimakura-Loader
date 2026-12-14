using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(MyCustomTextureMod.Core), "Custom Dakimakura Loader", "1.2.2", "Rasiell92")]
[assembly: MelonGame()]

namespace MyCustomTextureMod
{
    public class Core : MelonMod
    {
        private string customFolder;
        private readonly Dictionary<string, byte[]> dakiTextures = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<int> processedTextureIds = new();

        private float lastScanTime = 0f;
        private const float SCAN_INTERVAL = 1.5f; // Intervall gegen CPU-Lags

        public override void OnInitializeMelon()
        {
            customFolder = Path.Combine(Directory.GetCurrentDirectory(), "UserData", "CustomDakimakura");
            if (!Directory.Exists(customFolder))
            {
                Directory.CreateDirectory(customFolder);
            }
            LoadImageBytes();
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            processedTextureIds.Clear();
            LoadImageBytes();
            ReplaceTexturesInMemory();
        }

        public override void OnUpdate()
        {
            if (Time.time - lastScanTime >= SCAN_INTERVAL)
            {
                lastScanTime = Time.time;
                ReplaceTexturesInMemory();
            }
        }

        // ==========================================
        // TEXTUR-LADER
        // ==========================================
        private void LoadImageBytes()
        {
            dakiTextures.Clear();
            if (!Directory.Exists(customFolder)) return;

            string[] files = Directory.GetFiles(customFolder, "*.png");
            foreach (var file in files)
            {
                string key = Path.GetFileNameWithoutExtension(file);
                if (key.StartsWith("Daki_", StringComparison.OrdinalIgnoreCase))
                {
                    key = key.Substring(5);
                }

                if (!string.IsNullOrEmpty(key))
                {
                    dakiTextures[key] = File.ReadAllBytes(file);
                    MelonLogger.Msg($"[Texture Loader] '{Path.GetFileName(file)}' geladen (Key: {key})");
                }
            }
        }

        // ==========================================
        // HAUPTLOGIK: TEXTUR-AUSTAUSCH
        // ==========================================
        private void ReplaceTexturesInMemory()
        {
            if (dakiTextures.Count == 0) return;

            var allTextures = Resources.FindObjectsOfTypeAll<Texture2D>();
            var sortedKeys = dakiTextures.Keys.OrderByDescending(k => k.Length);

            foreach (var tex in allTextures)
            {
                if (tex == null) continue;
                int id = tex.GetInstanceID();
                if (processedTextureIds.Contains(id)) continue;

                string tName = tex.name;

                foreach (var key in sortedKeys)
                {
                    byte[] bytes = dakiTextures[key];

                    if (IsMatchingName(tName, key))
                    {
                        bool isIcon = false;

                        // 1. Explizite Icon-Namen
                        if (tName.IndexOf("icon", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            tName.IndexOf("thumb", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            isIcon = true;
                        }
                        // 2. Preisschilder/Icons (Base Game & DLCs)
                        else if (tName.StartsWith("Dakimakura_", StringComparison.OrdinalIgnoreCase))
                        {
                            if (tex.width <= 512 && tex.height <= 512 && tex.mipmapCount <= 1)
                            {
                                isIcon = true;
                            }
                        }

                        if (isIcon)
                        {
                            ApplyPillowIconAuto(tex, bytes, id, tName);
                        }
                        else
                        {
                            ApplyRawTexture(tex, bytes, id, tName);
                        }
                        break;
                    }
                }
            }
        }

        // ==========================================
        // FILTER & NAMENSMATCHING
        // ==========================================
        private bool IsMatchingName(string textureName, string key)
        {
            // 1. Blacklist für Texturtypen sowie Kleidung/Outfits
            if (textureName.IndexOf("_normal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("_bump", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("_specular", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("atlas", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("outfit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("cloth", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("costume", StringComparison.OrdinalIgnoreCase) >= 0 ||
                textureName.IndexOf("dress", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return false;
            }

            // 2. Nur echte Dakimakura-Texturen zulassen (Präfix-Prüfung)
            if (!textureName.StartsWith("Dakimakura_", StringComparison.OrdinalIgnoreCase) &&
                !textureName.StartsWith("Daki_", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string sub = CleanTextureName(textureName);

            // Spezialfall Cow vs. Cowboy
            if (key.Equals("Cow", StringComparison.OrdinalIgnoreCase) &&
                sub.StartsWith("Cowboy", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (sub.Equals(key, StringComparison.OrdinalIgnoreCase)) return true;

            if (sub.StartsWith(key, StringComparison.OrdinalIgnoreCase))
            {
                int keyLen = key.Length;
                if (sub.Length > keyLen && char.IsLetterOrDigit(sub[keyLen]))
                {
                    return false;
                }
                return true;
            }

            return false;
        }

        private string CleanTextureName(string name)
        {
            string cleaned = name;
            if (cleaned.StartsWith("Dakimakura_Daki_", StringComparison.OrdinalIgnoreCase))
                cleaned = cleaned.Substring("Dakimakura_Daki_".Length);
            else if (cleaned.StartsWith("Dakimakura_", StringComparison.OrdinalIgnoreCase))
                cleaned = cleaned.Substring("Dakimakura_".Length);
            else if (cleaned.StartsWith("Daki_", StringComparison.OrdinalIgnoreCase))
                cleaned = cleaned.Substring("Daki_".Length);

            return cleaned.TrimStart('_', ' ');
        }

        // ==========================================
        // APPLY-METHODEN
        // ==========================================
        private void ApplyRawTexture(Texture2D targetTex, byte[] data, int id, string name)
        {
            if (ImageConversion.LoadImage(targetTex, data))
            {
                targetTex.wrapMode = TextureWrapMode.Clamp;
                targetTex.filterMode = FilterMode.Bilinear;

                if (targetTex.isReadable)
                {
                    targetTex.Apply(true, false);
                }

                processedTextureIds.Add(id);
            }
        }

        private void ApplyPillowIconAuto(Texture2D targetTex, byte[] rawBytes, int id, string name)
        {
            try
            {
                Texture2D sourceTex = new Texture2D(2, 2);
                if (!ImageConversion.LoadImage(sourceTex, rawBytes)) return;

                int tw = targetTex.width > 0 ? targetTex.width : 512;
                int th = targetTex.height > 0 ? targetTex.height : 512;

                Color[] pixels = new Color[tw * th];

                Color bgColor = new Color(0.93f, 0.91f, 0.86f, 1f);
                Color shadowColor = new Color(0.1f, 0.1f, 0.1f, 0.35f);
                Color pillowFabricColor = new Color(0.98f, 0.98f, 0.98f, 1f);

                float cx = tw * 0.5f;
                float cy = th * 0.5f;

                float pillowLength = th * 0.80f;
                float pillowWidth = pillowLength * 0.38f;
                float hL = pillowLength * 0.5f;
                float hW = pillowWidth * 0.5f;

                float printHL = hL * 0.95f;
                float printHW = hW * 0.88f;

                float cos45 = 0.707107f;
                float sin45 = 0.707107f;

                for (int y = 0; y < th; y++)
                {
                    float dy = y - cy;
                    for (int x = 0; x < tw; x++)
                    {
                        float dx = x - cx;

                        float ry = dx * sin45 + dy * cos45;
                        float rx = -dx * cos45 + dy * sin45;

                        bool inShadow = (Mathf.Abs(rx + 4f) <= hW) && (Mathf.Abs(ry - 5f) <= hL);
                        bool inPillow = (Mathf.Abs(rx) <= hW) && (Mathf.Abs(ry) <= hL);

                        if (inPillow)
                        {
                            Color pixelColor = pillowFabricColor;

                            if ((Mathf.Abs(rx) <= printHW) && (Mathf.Abs(ry) <= printHL))
                            {
                                float normU = (rx + printHW) / (2f * printHW);
                                float normV = (ry + printHL) / (2f * printHL);

                                float u = Mathf.Lerp(0.00f, 0.38f, normU);
                                float v = Mathf.Clamp01(normV);

                                Color imgColor = sourceTex.GetPixelBilinear(u, v);
                                pixelColor = Color.Lerp(pillowFabricColor, imgColor, imgColor.a);
                            }

                            float xDistNorm = Mathf.Clamp01(Mathf.Abs(rx) / hW);
                            float yDistNorm = Mathf.Clamp01(Mathf.Abs(ry) / hL);
                            float shade = Mathf.Cos(xDistNorm * Mathf.PI * 0.45f) * Mathf.Cos(yDistNorm * Mathf.PI * 0.45f);
                            float lightFactor = 0.72f + 0.28f * shade;

                            pixelColor.r *= lightFactor;
                            pixelColor.g *= lightFactor;
                            pixelColor.b *= lightFactor;

                            pixels[y * tw + x] = pixelColor;
                        }
                        else if (inShadow)
                        {
                            pixels[y * tw + x] = Color.Lerp(bgColor, shadowColor, 0.25f);
                        }
                        else
                        {
                            pixels[y * tw + x] = bgColor;
                        }
                    }
                }

                Texture2D tempTex = new Texture2D(tw, th, TextureFormat.RGBA32, false);
                tempTex.SetPixels(pixels);
                tempTex.Apply();

                byte[] generatedBytes = tempTex.EncodeToPNG();
                if (ImageConversion.LoadImage(targetTex, generatedBytes))
                {
                    targetTex.wrapMode = TextureWrapMode.Clamp;
                    targetTex.filterMode = FilterMode.Bilinear;

                    if (targetTex.isReadable)
                    {
                        targetTex.Apply(true, false);
                    }

                    processedTextureIds.Add(id);
                }

                UnityEngine.Object.Destroy(sourceTex);
                UnityEngine.Object.Destroy(tempTex);
            }
            catch (Exception ex)
            {
                processedTextureIds.Add(id);
                MelonLogger.Error($"Fehler beim Erstellen des Icons '{name}': {ex.Message}");
            }
        }
    }
}