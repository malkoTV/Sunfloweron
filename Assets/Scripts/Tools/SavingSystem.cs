using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Tools
{
    public static class SavingSystem
    {
        private static string savePath = "/Saves";
        private static string saveName = "save";
        private static string saveFormat = ".sav";
        
        public static void Save(SaveData save)
        {
            save.Date = DateTime.Now.ToString("d/M/yy");
            
            BinaryFormatter formatter = GetBinaryFormatter();

            if (!Directory.Exists(Application.persistentDataPath + savePath))
            {
                Directory.CreateDirectory(Application.persistentDataPath + savePath);
            }

            string path = Application.persistentDataPath + savePath + 
                          "/" + saveName + save.ID + saveFormat;

            FileStream file = File.Create(path);
        
            formatter.Serialize(file, save);
        
            file.Close();
        }

        public static SaveData Load(int saveID)
        {
            string path = Application.persistentDataPath + savePath + 
                          "/" + saveName + saveID + saveFormat;
            
            if (!Directory.Exists(Application.persistentDataPath + savePath))
            {
                return null;
            }
            
            if (!File.Exists(path))
            {
                return null;
            }
        
            BinaryFormatter formatter = GetBinaryFormatter();

            FileStream file = File.Open(path, FileMode.Open);

            try
            {
                object save = formatter.Deserialize(file);
                file.Close();
                return (SaveData)save;
            }
            catch
            {
                Debug.LogErrorFormat($"Failed to load file at {path}");
                file.Close();
                return null;
            }
        }

        public static void Delete(int saveID)
        {
            string path = Application.persistentDataPath + savePath + 
                          "/" + saveName + saveID + saveFormat;
            
            if (!Directory.Exists(Application.persistentDataPath + savePath))
            {
                return;
            }
            
            if (!File.Exists(path))
            {
                return;
            }
            
            File.Delete(path);
        }
        
        private static BinaryFormatter GetBinaryFormatter()
        {
            BinaryFormatter formatter = new BinaryFormatter();

            SurrogateSelector selector = new SurrogateSelector();

            Vector2SerializationSurrogate vector2Surrogate = new Vector2SerializationSurrogate();
        
            selector.AddSurrogate(typeof(Vector2), new StreamingContext(StreamingContextStates.All), vector2Surrogate);

            formatter.SurrogateSelector = selector;
        
            return formatter;
        }
    }

    public class Vector2SerializationSurrogate : ISerializationSurrogate
    {
        public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
        {
            Vector2 v2 = (Vector2) obj;
            info.AddValue("x", v2.x);
            info.AddValue("y", v2.y);
        }

        public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
        {
            Vector2 v2 = (Vector2) obj;
            v2.x = (float) info.GetValue("x", typeof(float));
            v2.y = (float) info.GetValue("y", typeof(float));
            obj = v2;
            return obj;
        }
    }
}