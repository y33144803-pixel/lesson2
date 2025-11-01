//using practicode2_kravitz_yaeli;

//public class HtmlHelperBase
//{
//    public HtmlElement ParseHtml(string htmlString)
//    {
//        HtmlElement root = new HtmlElement() { Name = "root" };
//        HtmlElement currentElement = root;

//        var tags = htmlString.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);

//        foreach (var tag in tags)
//        {
//            string firstWord = tag.Trim('/');  // חותכים את התו '/'

//            if (firstWord == "html")
//            {
//                // סיום ה-HTML
//                break;
//            }
//            else if (firstWord.StartsWith("/"))
//            {
//                // תגית סוגרת
//                currentElement = currentElement.Parent;
//            }
//            else if (Array.Exists(AllTags, t => t == firstWord))
//            {
//                // תגית חדשה
//                HtmlElement newElement = new HtmlElement
//                {
//                    Name = firstWord,
//                    Parent = currentElement
//                };
//                currentElement.Children.Add(newElement);
//                currentElement = newElement;

//                // פריסה של Attributes
//                var attributeString = tag.Substring(firstWord.Length).Trim();
//                if (!string.IsNullOrWhiteSpace(attributeString))
//                {
//                    ParseAttributes(currentElement, attributeString);
//                }

//                // בדוק אם יש תגית סגירה עצמית
//                if (attributeString.EndsWith("/") || Array.Exists(SelfClosingTags, t => t == firstWord))
//                {
//                    currentElement = currentElement.Parent; // לא לשמור אלמנט חדש אם סגירה עצמית
//                }
//            }
//            else
//            {
//                // טקסט פנימי
//                currentElement.InnerHtml += tag; // הוסף טקסט פנימי
//            }
//        }

//        return root;
//    }
//}