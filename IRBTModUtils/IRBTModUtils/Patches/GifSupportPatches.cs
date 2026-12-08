using BattleTech.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BattleTech.Save.Core.ThreadedSaveManagerRequest;
using UnityEngine;
using System.IO;

namespace IRBTModUtils.Patches
{

    // WARNING: Destructive prefix patch! Stops execution of the original.
    [HarmonyPatch(typeof(DataManager.SpriteLoadRequest), "SpriteFromDisk")]
    [HarmonyPatch([typeof(string)])]
    public static class SpriteLoadRequest_SpriteFromDisk
    {
        public static void Prefix(ref bool __runOriginal, DataManager.SpriteLoadRequest __instance, string assetPath, ref Sprite __result)
        {
            __result = null; // Result has not been created at this point, so default init'ing it for ref needs
            __runOriginal = false; // we ALWAYS prevent the original from executing

            try
            {
                if (!File.Exists(assetPath)) 
                {
                    Mod.Log.Info?.Log($"AssetPath: '{assetPath}' does not exist, skipping SpriteFromDisk request.");
                    return; 
                }
            }
            catch (Exception e)
            {
                __instance.dataManager.logger.LogException(e);
                return;
            }

            try
            {
                byte[] numArray = File.ReadAllBytes(assetPath);
                Mod.Log.Debug?.Log($"Loading Sprite:'{__instance.resourceId}' from path: '{assetPath}'");
                Texture2D texture2D = null;
                // This is the core of the patch, added to support animated figs
                if (numArray.IsGIF())
                {
                    try
                    {
                        UniGif.GifImage gif = UniGif.GetTexturesList(numArray);
                        Mod.Log.Info?.Log($"  File is GIF: frames: {gif.frames.Count} loop: {gif.loopCount} size: {gif.width}w x {gif.height}h");
                        gif.Register(__instance.resourceId);
                        UniGif.GifSprites gifSprites = new(gif);
                        gifSprites.Register(__instance.resourceId);
                        texture2D = gif.frames.Count > 0 ? gif.frames[0].m_texture2d : new Texture2D(1, 1);
                    }
                    catch (Exception e)
                    {
                        Mod.Log.Warning?.Log(assetPath, e);
                        __instance.dataManager.logger.LogException(e);
                        return;
                    }
                }
                else
                {
                    // NOTE: Clone of HBS logic
                    if (TextureManager.IsDDS(numArray))
                    {
                        texture2D = TextureManager.LoadTextureDXT(numArray);
                    }
                    else if (TextureManager.IsPNG(numArray) || TextureManager.IsJPG(numArray))
                    {
                        // Minimum input texture size for DXT5 is 16 bytes. U2018 silently supports other values, but correct to higher unity versions.
                        texture2D = new Texture2D(4, 4, TextureFormat.DXT5, false);
                        if (!texture2D.LoadImage(numArray))
                        {
                            Mod.Log.Warning?.Log($"Sprite at path: '{assetPath}' could not be loaded into a texture2D array, skipping!");
                            return;
                        }
                    }
                    else
                    {
                        Mod.Log.Warning?.Log($"File at path: '{assetPath}' is unknown type, not DDS, PNG, or JPG. Skipping.");
                        return;
                    }
                }
                __result = Sprite.Create(texture2D, 
                    new Rect(0.0f, 0.0f, (float)texture2D.width, (float)texture2D.height), 
                    new Vector2(0.5f, 0.5f), 100f, 0U, SpriteMeshType.FullRect, Vector4.zero);

                return;
            }
            catch (Exception ex)
            {
                Mod.Log.Warning?.Log($"Unable to load image: {assetPath}", ex);
                __instance.dataManager.logger.LogException(ex);
                return;
            }
        }
    }

    [HarmonyPatch(typeof(TextureManager), "ProcessCompletedRequest")]
    [HarmonyPatch([typeof(TextureManager.TextureLoadRequest)])]
    public static class TextureManager_ProcessCompletedRequest
    {
        public static void Prefix(ref bool __runOriginal, TextureManager __instance, TextureManager.TextureLoadRequest completed)
        {
            try
            {
                if (__runOriginal == false) { return; }
                Mod.Log.Info?.Log($"TextureManager.ProcessCompletedRequest:{completed.loadRequest.Id}:{completed.loadRequest.Path}");
                string message = "";
                if (completed.loadRequest.IsError(out message))
                {
                    string error = string.Format("Failed to load texture {0} with error {1}", (object)completed.loadRequest.Id, (object)message);
                    Mod.Log.Warning?.Log(error);
                    if (completed.error == null) { __runOriginal = false;  return; }
                    completed.error(error);
                }
                else
                {
                    Texture2D texture;
                    if (__instance.loadedTextures.ContainsKey(completed.loadRequest.Id))
                    {
                        Mod.Log.Info?.Log($" cached");
                        texture = __instance.loadedTextures[completed.loadRequest.Id];
                    }
                    else
                    {
                        Mod.Log.Info?.Log($" non cached");
                        byte[] data = completed.loadRequest.GetBytes();
                        Mod.Log.Info?.Log($" is GIF:{data.IsGIF()}");
                        if (data.IsGIF())
                        {
                            try
                            {
                                UniGif.GifImage gif = UniGif.GetTexturesList(data);
                                Mod.Log.Info?.Log($" frames:{gif.frames.Count} loop:{gif.loopCount} size:{gif.width}x{gif.height}");
                                gif.Register(completed.loadRequest.Id);
                                texture = gif.frames.Count > 0 ? gif.frames[0].m_texture2d : new Texture2D(1, 1);
                            }
                            catch (Exception e)
                            {
                                Mod.Log.Warning?.Log($"{completed.loadRequest.Id}:{completed.loadRequest.Path}", e);
                                texture = TextureManager.TextureFromBytes(data);
                            }
                        }
                        else
                        {
                            texture = TextureManager.TextureFromBytes(data);
                        }
                        __instance.loadedTextures.Add(completed.loadRequest.Id, texture);
                    }
                    if (completed.callback == null) { __runOriginal = false; return; }
                    Mod.Log.Info?.Log($" completed.callback");
                    completed.callback(texture);
                }
                __runOriginal = false; return;
            }
            catch (Exception e)
            {
                Mod.Log.Error?.Log("Error processing texture manager request!", e);
                return;
            }
        }
    }
}
