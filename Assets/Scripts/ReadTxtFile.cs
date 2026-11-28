using System;
using System.IO;
using UnityEngine;

public class ReadTxtFile : MonoBehaviour
{
    public static ReadTxtFile Instance {  get; private set; }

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
        else { return "ERROR: NO LINES LEFT"; }
    }

    public string NextLine()
    {
        lineIndex ++;
        return GetLineAtIndex(lineIndex);
    }
}
