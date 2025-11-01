using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicode2_kravitz_yaeli
{
    public class HtmlElement
    {

        // מאפיינים של המחלקה
        public string Id { get; set; } // מזהה
        public string Name { get; set; } // שם התגית
        public List<string> Attributes { get; set; } // רשימה של Attributes
        public List<string> Classes { get; set; } // רשימה של Classes
        public string InnerHtml { get; set; } // תוכן פנימי של התגית
        public string TagName { get; set; } // הוספת המאפיין של שם התג


        // מאפיינים ליצירת עץ
        public HtmlElement Parent { get; set; } // ההורה של האלמנט
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();


        // קונסטרקטור
        public HtmlElement()
        {
            Attributes = new List<string>(); // אתחול רשימת Attributes
            Classes = new List<string>(); // אתחול רשימת Classes
            Children = new List<HtmlElement>(); // אתחול רשימת ילדים
        }

        public IEnumerable<HtmlElement> Query(string selector)
        {
            var parts = selector.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            var currentElements = new List<HtmlElement> { this };

            foreach (var part in parts)
            {
                var newElements = new List<HtmlElement>();

                if (part.Contains('#')) // חיפוש לפי id
                {
                    var id = part.Trim('#');
                    newElements = currentElements
                        .SelectMany(el => el.Children)
                        .Where(el => el.Id == id)
                        .ToList();
                }
                else if (part.StartsWith(".")) // חיפוש לפי class
                {
                    var className = part.Trim('.');
                    newElements = currentElements
                        .SelectMany(el => el.Children)
                        .Where(el => el.Classes.Contains(className))
                        .ToList();
                }
                else // חיפוש לפי תגית
                {
                    var tagName = part;
                    newElements = currentElements
                        .SelectMany(el => el.Children)
                        .Where(el => el.Name == tagName)
                        .ToList();
                }

                currentElements = newElements;
            }

            return currentElements;
        }

        // public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();

        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                HtmlElement current = queue.Dequeue();
                yield return current;

                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }

            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            HtmlElement current = this;
            while (current.Parent != null)
            {
                current = current.Parent;
                yield return current;

            }
        }

        // הוספת מתודת FindElements כאן
        public IEnumerable<HtmlElement> FindElements(Selector selector)
        {
            HashSet<HtmlElement> uniqueElements = new HashSet<HtmlElement>();
            FindElementsRecursive(this, selector, uniqueElements);
            return uniqueElements;
        }

        private void FindElementsRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> uniqueElements)
        {
            if (selector.Matches(element))
            {
                uniqueElements.Add(element); // HashSet ימנע כפילויות
            }

            foreach (var child in element.Children)
            {
                FindElementsRecursive(child, selector, uniqueElements);
            }
        }
    }
}
