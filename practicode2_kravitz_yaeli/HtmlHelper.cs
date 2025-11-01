using practicode2_kravitz_yaeli;
using System.Text.Json;
using System.Text.RegularExpressions;

using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

public class HtmlHelper 
{
    private static HtmlHelper _instance;

    private HtmlHelper(string allTagsFilePath, string selfClosingTagsFilePath)
    {
        AllTags = LoadTagsFromFile(allTagsFilePath);
        SelfClosingTags = LoadTagsFromFile(selfClosingTagsFilePath);
    }

    public string[] AllTags { get; private set; }
    public string[] SelfClosingTags { get; private set; }

    public static HtmlHelper GetInstance(string allTagsFilePath, string selfClosingTagsFilePath)
    {
        if (_instance == null)
        {
            _instance = new HtmlHelper(allTagsFilePath, selfClosingTagsFilePath);
        }
        return _instance;
    }

    private string[] LoadTagsFromFile(string filePath)
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<string[]>(json);
    }

    private void ParseAttributes(HtmlElement element, string attributeString)
    {
        var attributes = Regex.Split(attributeString, @"\s+");

        foreach (var attr in attributes)
        {
            if (attr.StartsWith("class="))
            {
                var classes = attr.Substring(6).Trim('"').Split(' ');
                element.Classes.AddRange(classes);
            }
            else if (attr.StartsWith("id="))
            {
                element.Id = attr.Substring(4).Trim('"');
            }
        }
    }
}