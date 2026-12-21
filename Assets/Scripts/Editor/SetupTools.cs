using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Small helpers shared by the editor tools that build the scene and the prefabs.</summary>
public static class SetupTools
{
    /// <summary>Loads a ScriptableObject asset, and creates it with default values if it doesn't exist yet.</summary>
    public static T Asset<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }
        return asset;
    }

    /// <summary>Loads an asset and writes an error if it is missing, so a wrong path is noticed right away.</summary>
    public static T Load<T>(string path) where T : Object
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
        {
            Debug.LogError($"Missing asset: {path}");
        }
        return asset;
    }

    /// <summary>Sets a private [SerializeField] reference, the same way dragging into the Inspector does.</summary>
    public static void SetField(Object target, string field, Object value)
    {
        SerializedObject fields = new SerializedObject(target);
        SerializedProperty property = fields.FindProperty(field);
        if (property == null)
        {
            Debug.LogError($"{target.GetType().Name} has no field called {field}.");
            return;
        }
        property.objectReferenceValue = value;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Sets a private [SerializeField] array of references.</summary>
    public static void SetArray(Object target, string field, Object[] values)
    {
        SerializedObject fields = new SerializedObject(target);
        SerializedProperty property = fields.FindProperty(field);
        if (property == null)
        {
            Debug.LogError($"{target.GetType().Name} has no field called {field}.");
            return;
        }
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Sets a private [SerializeField] number, the same way typing into the Inspector does.</summary>
    public static void SetNumber(Object target, string field, float value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            // A whole-number field and a decimal field are saved in different ways.
            // A choice from a list (an enum) and a choice of layers are saved as whole numbers.
            if (property.propertyType == SerializedPropertyType.Integer || property.propertyType == SerializedPropertyType.Enum
                || property.propertyType == SerializedPropertyType.LayerMask)
            {
                property.intValue = Mathf.RoundToInt(value);
            }
            else
            {
                property.floatValue = value;
            }
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] text.</summary>
    public static void SetText(Object target, string field, string value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.stringValue = value;
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] yes or no.</summary>
    public static void SetFlag(Object target, string field, bool value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.boolValue = value;
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] array of texts.</summary>
    public static void SetTexts(Object target, string field, string[] values)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).stringValue = values[i];
            }
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] array of numbers.</summary>
    public static void SetNumbers(Object target, string field, float[] values)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).floatValue = values[i];
            }
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] color.</summary>
    public static void SetColor(Object target, string field, Color value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.colorValue = value;
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Finds a serialized field by name, and writes an error if the script has no such field.</summary>
    private static SerializedProperty Property(Object target, string field)
    {
        SerializedProperty property = new SerializedObject(target).FindProperty(field);
        if (property == null)
        {
            Debug.LogError($"{target.GetType().Name} has no field called {field}.");
        }
        return property;
    }

    /// <summary>
    /// Makes an object a thing the hero can use with the action key: the words on the screen, how long the key is held
    /// (0 for one press), and whether it works one time only.
    /// </summary>
    public static Interactable MakeUsable(GameObject thing, string prompt, float holdSeconds, bool worksOnce)
    {
        Interactable interactable = thing.AddComponent<Interactable>();
        SetText(interactable, "prompt", prompt);
        SetNumber(interactable, "holdSeconds", holdSeconds);
        SetFlag(interactable, "worksOnce", worksOnce);
        return interactable;
    }

    /// <summary>Sets a private [SerializeField] vector.</summary>
    public static void SetVector(Object target, string field, Vector3 value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.vector3Value = value;
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] vector of the screen.</summary>
    public static void SetVector2(Object target, string field, Vector2 value)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.vector2Value = value;
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Sets a private [SerializeField] array of vectors.</summary>
    public static void SetVectors(Object target, string field, Vector3[] values)
    {
        SerializedProperty property = Property(target, field);
        if (property != null)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).vector3Value = values[i];
            }
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>A new object that is a child of the parent (or a root object when the parent is null).</summary>
    public static GameObject Child(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child;
    }
}
