using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicode2_kravitz_yaeli
{
    public class Selector
    {
        public string TagName { get; set; }

        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = null;
            Selector current = null;

            foreach (var part in parts)
            {
                var newSelector = new Selector();

                // פיצול לחלקים לפי # ו-.
                var classOrIdParts = part.Split(new[] { '#', '.' }, StringSplitOptions.RemoveEmptyEntries);

                // אם יש חלקים, נעדכן את המאפיינים
                if (classOrIdParts.Length > 0)
                {
                    // עדכון TagName אם הוא תקין
                    if (IsValidTagName(classOrIdParts[0]))
                    {
                        newSelector.TagName = classOrIdParts[0];
                    }

                    // עדכון Id ו-Class
                    for (int i = 1; i < classOrIdParts.Length; i++)
                    {
                        if (part.Contains('#'))
                        {
                            newSelector.Id = classOrIdParts[i];
                        }
                        else if (part.Contains('.'))
                        {
                            newSelector.Classes.Add(classOrIdParts[i]);
                        }
                    }
                }

                // בניית העץ
                if (root == null)
                {
                    root = newSelector; // הסלקטור הראשון הוא השורש
                }
                else
                {
                    current.Child = newSelector; // הוספת בן חדש
                    newSelector.Parent = current;  // הגדרת האב
                }

                current = newSelector; // עדכון הסלקטור הנוכחי
            }

            return root; // החזרת השורש
        }

        // פונקציה לבדוק אם שם התגית תקין
        private static bool IsValidTagName(string tagName)
        {
            // ניתן לשנות את הבדיקה בהתאם לצורך (למשל, לבדוק אם הוא נמצא ברשימת תגי HTML תקינים)
            var validTags = new List<string> { "div", "span", "p", "a", "ul", "li" }; // דוגמה לתגיות חוקיות
            return validTags.Contains(tagName);
        }


        public bool Matches(HtmlElement element)
        {
            return element.TagName == this.TagName; // לדוגמה, השווה בשם התג
        }

        public Selector GetNextSelector()
        {
            // לוגיקה לקבלת הסלקטור הבא אם יש, או null אם הגעת לסוף
            return null;
        }
        

    }

}
