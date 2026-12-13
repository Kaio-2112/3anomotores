using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private string dataPath;
    [SerializeField] private List<SaveData> saveDatas;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            saveDatas = new List<SaveData>
            {
                new SaveData(), // Slot 0 (Autosave)
                new SaveData()  // Slot 1 (Save Manual)
            };

            dataPath = Path.Combine(Application.persistentDataPath, "save_slot_");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public SaveData GetSlotData(int slot) => saveDatas[slot];

    public bool ExisteSaveNoSlot(int slot) => File.Exists(dataPath + slot);

    public void SalvarProgresso(int slot, string nomeFase, bool temCheckpoint, Vector3 posCheckpoint, int moedasNoCheckpoint, List<string> idsMoedasAteCheckpoint)
    {
        SaveData data = saveDatas[slot];
        data.nomeFase = nomeFase;
        data.checkpointAtivado = temCheckpoint;
        data.checkpointPos = posCheckpoint;
        data.moedasSalvas = moedasNoCheckpoint;
        data.moedasColetadasIDs = new List<string>(idsMoedasAteCheckpoint);

        SaveDataInFile(slot);

        // Salvar no Slot 1 replica automaticamente no Slot 0
        if (slot == 1)
        {
            CopiarSlot(1, 0);
            SaveDataInFile(0);
        }
    }

    public void CopiarSlot(int origem, int destino)
    {
        saveDatas[destino].FromJson(saveDatas[origem].ToJson());
    }

    public void SaveDataInFile(int slot = 0)
    {
        File.WriteAllText(dataPath + slot, Encryptor.Encrypt(saveDatas[slot].ToJson()));
    }

    public bool LoadDataInFile(int slot = 0)
    {
        if (!File.Exists(dataPath + slot)) return false;

        string decrypted = Encryptor.Decrypted(File.ReadAllText(dataPath + slot));
        saveDatas[slot].FromJson(decrypted);

        // Carregar o Slot 1 replica automaticamente no Slot 0
        if (slot == 1)
        {
            CopiarSlot(1, 0);
            SaveDataInFile(0);
        }

        return true;
    }

    [Serializable]
    public class SaveData
    {
        public string nomeFase = "Fase1";
        public bool checkpointAtivado = false;
        public Vector3 checkpointPos = Vector3.zero;
        public int moedasSalvas = 0;
        public List<string> moedasColetadasIDs = new List<string>();

        public string ToJson() => JsonUtility.ToJson(this);
        public void FromJson(string json) => JsonUtility.FromJsonOverwrite(json, this);
    }

    private class Encryptor
    {
        public static string IV = "1a1a1a1a1a1a1a1a";
        public static string Key = "1a1a1a1a1a1a1a1a1a1a1a1a1a1a1a13";

        public static string Encrypt(string decrypted)
        {
            byte[] textbytes = Encoding.UTF8.GetBytes(decrypted);
            using (AesCryptoServiceProvider endec = new AesCryptoServiceProvider())
            {
                endec.BlockSize = 128;
                endec.KeySize = 256;
                endec.IV = Encoding.UTF8.GetBytes(IV);
                endec.Key = Encoding.UTF8.GetBytes(Key);
                endec.Padding = PaddingMode.PKCS7;
                endec.Mode = CipherMode.CBC;
                using (ICryptoTransform icrypt = endec.CreateEncryptor(endec.Key, endec.IV))
                {
                    byte[] enc = icrypt.TransformFinalBlock(textbytes, 0, textbytes.Length);
                    return Convert.ToBase64String(enc);
                }
            }
        }

        public static string Decrypted(string encrypted)
        {
            byte[] textbytes = Convert.FromBase64String(encrypted);
            using (AesCryptoServiceProvider endec = new AesCryptoServiceProvider())
            {
                endec.BlockSize = 128;
                endec.KeySize = 256;
                endec.IV = Encoding.UTF8.GetBytes(IV);
                endec.Key = Encoding.UTF8.GetBytes(Key);
                endec.Padding = PaddingMode.PKCS7;
                endec.Mode = CipherMode.CBC;
                using (ICryptoTransform icrypt = endec.CreateDecryptor(endec.Key, endec.IV))
                {
                    byte[] enc = icrypt.TransformFinalBlock(textbytes, 0, textbytes.Length);
                    return Encoding.UTF8.GetString(enc);
                }
            }
        }
    }
}