using System.Collections.Generic;
using System.Text.Json;
using UnityEngine;

public class WordManager : MonoBehaviour
{
    private TextAsset jsonFile;
    private Dictionary<string, string> definitions;
    private readonly string JSON_FILE_NAME = "tagalog_definitions";

    void Awake()
    {
        LoadDictionary();
    }

    private void LoadDictionary()
    {
        jsonFile = Resources.Load<TextAsset>(JSON_FILE_NAME);

        if (jsonFile != null)
        {
            definitions = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonFile.text);
            Debug.Log($"Loaded {definitions.Count} Tagalog words.");
        }
    }

    public string GetDefinition(string word)
    {
        if (definitions == null || string.IsNullOrWhiteSpace(word))
        {
            return null;
        } 

        string key = word.Trim().ToLowerInvariant();

        if (definitions.TryGetValue(key, out string definition))
        {
            return definition;
        }

        return null;
    }

    public bool HasDefinition(string word)
    {
        if (definitions == null || string.IsNullOrWhiteSpace(word))
        {
            return false;
        }

        return definitions.ContainsKey(word.Trim().ToLowerInvariant());
    }
}
