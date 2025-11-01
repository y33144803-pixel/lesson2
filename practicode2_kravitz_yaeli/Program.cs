// See https://aka.ms/new-console-template for more information
using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq.Expressions;

Console.WriteLine("Hello, World!");




//public class HtmlParser
{
    async Task<string> Load(string url)
    {
        HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        var html = await response.Content.ReadAsStringAsync();
        return html;
    }

    List<string> ParseHtml(string html)
    {
        // שימוש ב-Regex כדי לחפש את כל התגיות
        string pattern = @"<[^>]+>"; // מחפש תגיות HTML
        MatchCollection matches = Regex.Matches(html, pattern);

        List<string> elements = new List<string>();

        // הוספת כל התגיות שנמצאו לרשימה
        foreach (Match match in matches)
        {
            string tag = match.Value.Trim();
            // בדיקה אם התגית לא ריקה ולא מכילה רק רווחים
            if (!string.IsNullOrEmpty(tag))
            {
                elements.Add(tag);
            }
        }

        return elements; // מחזירה אוסף של תגיות HTML
    }
}
//}
