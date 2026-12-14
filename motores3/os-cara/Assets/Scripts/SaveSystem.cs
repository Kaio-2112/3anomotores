using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    [Header("Configuração de Armazenamento")]
    [Tooltip("Prefixo dos arquivos gravados localmente no dispositivo.")]
    [SerializeField] private string filePrefix = "game_progress_slot_";

    [Space(8)]
    [Header("Slots de Progresso (0 = Automático | 1 = Manual)")]
    [SerializeField] private List<SaveData> saveDatas = new List<SaveData>();

    private string dataPath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InicializarSlots();
        dataPath = Path.Combine(Application.persistentDataPath, filePrefix);
    }

    private void InicializarSlots()
    {
        if (saveDatas == null)
            saveDatas = new List<SaveData>();

        while (saveDatas.Count < 2)
            saveDatas.Add(new SaveData());
    }

    private string ObterCaminhoSlot(int slot) => $"{dataPath}{slot}.dat";

    public SaveData GetSlotData(int slot) => saveDatas[slot];

    public bool ExisteSaveNoSlot(int slot) => File.Exists(ObterCaminhoSlot(slot));

    public void SalvarProgresso(int slot, string nomeFase, bool temCheckpoint, Vector3 posCheckpoint, int moedasNoCheckpoint, List<string> idsMoedasAteCheckpoint)
    {
        SaveData alvo = saveDatas[slot];
        alvo.nomeFase = nomeFase;
        alvo.checkpointAtivado = temCheckpoint;
        alvo.checkpointPos = posCheckpoint;
        alvo.moedasSalvas = moedasNoCheckpoint;
        alvo.moedasColetadasIDs = new List<string>(idsMoedasAteCheckpoint);

        SaveDataInFile(slot);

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
        string jsonPlano = saveDatas[slot].ToJson();
        string conteudoCifrado = Encryptor.Encrypt(jsonPlano);
        File.WriteAllText(ObterCaminhoSlot(slot), conteudoCifrado);
    }

    public bool LoadDataInFile(int slot = 0)
    {
        string caminho = ObterCaminhoSlot(slot);
        if (!File.Exists(caminho)) return false;

        string conteudoCifrado = File.ReadAllText(caminho);
        string jsonDecifrado = Encryptor.Decrypted(conteudoCifrado);
        saveDatas[slot].FromJson(jsonDecifrado);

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
        [Header("Estado da Fase")]
        public string nomeFase = "Fase01";
        public bool checkpointAtivado = false;
        public Vector3 checkpointPos = Vector3.zero;

        [Space(6)]
        [Header("Progresso de Coletáveis")]
        public int moedasSalvas = 0;
        public List<string> moedasColetadasIDs = new List<string>();

        public string ToJson() => JsonUtility.ToJson(this);
        public void FromJson(string json) => JsonUtility.FromJsonOverwrite(json, this);
    }

    private static class Encryptor
    {
        private static readonly byte[] IvBytes = Encoding.UTF8.GetBytes("9f8e7d6c5b4a3210");
        private static readonly byte[] KeyBytes = Encoding.UTF8.GetBytes("k9m2p5v8y/B?E(H+MbQeThWmZq4t7w!z");

        public static string Encrypt(string decrypted)
        {
            byte[] rawBytes = Encoding.UTF8.GetBytes(decrypted);

            using (Aes aes = Aes.Create())
            {
                aes.BlockSize = 128;
                aes.KeySize = 256;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.IV = IvBytes;
                aes.Key = KeyBytes;

                using (ICryptoTransform transform = aes.CreateEncryptor())
                {
                    byte[] encryptedBytes = transform.TransformFinalBlock(rawBytes, 0, rawBytes.Length);
                    return Convert.ToBase64String(encryptedBytes);
                }
            }
        }

        public static string Decrypted(string encrypted)
        {
            byte[] encryptedBytes = Convert.FromBase64String(encrypted);

            using (Aes aes = Aes.Create())
            {
                aes.BlockSize = 128;
                aes.KeySize = 256;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.IV = IvBytes;
                aes.Key = KeyBytes;

                using (ICryptoTransform transform = aes.CreateDecryptor())
                {
                    byte[] decryptedBytes = transform.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }
    }
}