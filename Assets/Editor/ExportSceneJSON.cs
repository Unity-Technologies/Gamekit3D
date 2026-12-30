using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ExportSceneJSON
{
    [Serializable]
    public class ObjectEntry
    {
        public int ID;
        public string Position;
        public string Rotation;
        public string Scale;
        public bool IsPrefabRoot;
        public bool IsPartOfPrefab;
        public string Name;
        public string PrefabName;

        public List<int> Children;
    }

    [Serializable]
    public class ExportData
    {
        public List<ObjectEntry> Data;
    }

    static List<ObjectEntry> s_SceneData = new();

    [MenuItem("Tools/Export Scene As JSON Data")]
    static void ExportAsJSON()
    {
        s_SceneData = new();

        foreach(var o in Selection.gameObjects)
        {
            var entry = CreateEntry(o);
            if(entry != null)
                AddNewEntry(entry);
        }

        var export = new ExportData();
        export.Data = s_SceneData;

        var json = JsonUtility.ToJson(export, true);
        File.WriteAllText(Application.dataPath+"/../leveldata.json", json);
    }

    //return true if this need to be added
    static ObjectEntry CreateEntry(GameObject obj)
    {
        var isRootPrefab = PrefabUtility.IsAnyPrefabInstanceRoot(obj);
        var isPartOfPrefab = PrefabUtility.IsPartOfAnyPrefab(obj);
        var isAddedGOOverride = PrefabUtility.IsAddedGameObjectOverride(obj);
        var prefabName = "";
        if(isRootPrefab)
        {
            var path = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(obj);
            prefabName = Path.GetFileNameWithoutExtension(path);
        }

        var newEntry = new ObjectEntry()
        {
          Name = obj.name,
          Position = Vec3ToStr(obj.transform.position),
          Rotation = QuatToString(obj.transform.rotation),
          Scale = Vec3ToStr(obj.transform.localScale),
          IsPrefabRoot = isRootPrefab,
          IsPartOfPrefab = isPartOfPrefab,
          PrefabName = prefabName,
          Children = new()
        };

        //only add it to parent list if it's a prefab root or not part of a prefab
        bool needToBeAdded = isRootPrefab || !isPartOfPrefab || isAddedGOOverride;
        foreach(Transform t in obj.transform)
        {
            var entry = CreateEntry(t.gameObject);

            if(entry != null)
            {
                //one of the children add to be added, so this one need to be added,
                //even if just part of prefab and not a root to keep hiearchy
                var id = AddNewEntry(entry);
                newEntry.Children.Add(id);
                needToBeAdded = true;
            }
        }

        if(needToBeAdded)
            return newEntry;
        else
            return null;
    }

    static int AddNewEntry(ObjectEntry entry)
    {
        int id = s_SceneData.Count;
        entry.ID = id;
        s_SceneData.Add(entry);
        return id;
    }

    static string Vec3ToStr(Vector3 v)
    {
        return v.x.ToString("0.00")+','+v.y.ToString("0.00")+','+v.z.ToString("0.00");
    }

    static string QuatToString(Quaternion q)
    {
        return q.x.ToString("0.00")+','+q.y.ToString("0.00")+','+q.z.ToString("0.00")+','+q.w.ToString("0.00");
    }
}
