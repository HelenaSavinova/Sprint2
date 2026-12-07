
using System;
using System.Collections.Generic;

public class SlotsValidator
{
    public bool IsValidSlots(string? slots)
    {
        if (string.IsNullOrWhiteSpace(slots))
        {
            return true;
        }

        Dictionary<string, bool> modelCodes = new();

        string[] boardSlots = SplitBoardSlots(slots);

        foreach (string boardSlot in boardSlots)
        {
            string modelCode = GetModelCode(boardSlot);

            if (string.IsNullOrEmpty(modelCode))
            {
                continue;
            }

            bool hasConfiguration = HasConfiguration(boardSlot);

            if (modelCodes.TryGetValue(modelCode, out bool existingConfiguration))
            {
                if (existingConfiguration != hasConfiguration)
                {
                    return false;
                }
            }
            else
            {
                modelCodes.Add(modelCode, hasConfiguration);
            }
        }

        return true;
    }

    private string[] SplitBoardSlots(string slots)
    {
        List<string> result = new();

        int parenthesesLevel = 0;
        int startIndex = 0;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == '(')
            {
                parenthesesLevel++;
            }
            else if (slots[i] == ')')
            {
                parenthesesLevel--;
            }
            else if (slots[i] == ';' && parenthesesLevel == 0)
            {
                result.Add(slots.Substring(startIndex, i - startIndex));
                startIndex = i + 1;
            }
        }

        result.Add(slots.Substring(startIndex));

        return result.ToArray();
    }

    private string GetModelCode(string boardSlot)
    {
        string trimmed = boardSlot.Trim();

        int endIndex = 0;

        while (endIndex < trimmed.Length &&
               !char.IsWhiteSpace(trimmed[endIndex]) &&
               trimmed[endIndex] != '(' &&
               trimmed[endIndex] != '[')
        {
            endIndex++;
        }

        return trimmed.Substring(0, endIndex);
    }

    private bool HasConfiguration(string boardSlot)
    {
        return boardSlot.Contains('(');
    }
}
