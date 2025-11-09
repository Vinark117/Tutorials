using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

[CustomEditor(typeof(Rune), editorForChildClasses:true)] //Replace "Rune" with your item type
public class EditorCustomItemIcon : Editor
{
    static Type t = GetType("UnityEditor.SpriteUtility");
    static MethodInfo method = t.GetMethod("RenderStaticPreview", new[] { typeof(Sprite), typeof(Color), typeof(int), typeof(int) });

    public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
    {
        Sprite item_icon = (target as Rune).Icon; //Replace "Rune" with your item's type, and '.Icon" with the icon field.
        if (item_icon == null) return base.RenderStaticPreview(assetPath, subAssets, width, height);

        if ((t = GetType("UnityEditor.SpriteUtility")) == null && (method = t.GetMethod("RenderStaticPreview", new[] { typeof(Sprite), typeof(Color), typeof(int), typeof(int) })) == null) 
            return base.RenderStaticPreview(assetPath, subAssets, width, height);

        object ret = method.Invoke("RenderStaticPreview", new object[] { item_icon, Color.white, width, height });
        if (ret is Texture2D) return ret as Texture2D;

        return base.RenderStaticPreview(assetPath, subAssets, width, height);
    }

    private static Type GetType(string typeName)
    {
        var type = Type.GetType(typeName);
        if (type != null) return type;

        var currentAssembly = Assembly.GetExecutingAssembly();
        var referencedAssemblies = currentAssembly.GetReferencedAssemblies();
        foreach (var assemblyName in referencedAssemblies)
        {
            var assembly = Assembly.Load(assemblyName);
            if (assembly == null) continue;

            type = assembly.GetType(typeName);
            if (type != null) return type;
        }

        return null;
    }
}
