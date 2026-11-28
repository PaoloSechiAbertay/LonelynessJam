using System;
using System.IO;
using UnityEngine;

public class ReadTxtFile : MonoBehaviour
{
    public static ReadTxtFile Instance { get; private set; }

    [SerializeField] private string filepath;
    private int lineIndex = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private string GetLineAtIndex(int index)
    {
        string[] lines = File.ReadAllLines(filepath);

        if (index < lines.Length)
        {
            return lines[index];
        }
        else 
        { Debug.Log( "ERROR: NO LINES LEFT");
            return null;
        }
    }

    public string NextLine()
    {
        string line = GetLineAtIndex(lineIndex);
        lineIndex++;
        return line;
    }

    public string GetLine()
    {
        string line = GetLineAtIndex(lineIndex);
        return line;
    }

    public string[] SplitLineCodes(string line)
    {
        return line.Split('%');
    }
}
