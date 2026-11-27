using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace q2_ITDCA
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Create a new instance of the binary search tree for history entries.
            q2_BST<q2_HistoryEntry> bst = new q2_BST<q2_HistoryEntry>();

            bst.Insert(new q2_HistoryEntry { url = "https://www.example.com", pageTitle = "Example Page", visitTime = "06:52" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.google.com", pageTitle = "Google Search", visitTime = "08:00" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.github.com", pageTitle = "GitHub", visitTime = "08:05" });
            bst.Insert(new q2_HistoryEntry { url = "https://stackoverflow.com", pageTitle = "Stack Overflow", visitTime = "08:12" });
            bst.Insert(new q2_HistoryEntry { url = "https://docs.microsoft.com", pageTitle = "Microsoft Docs", visitTime = "08:20" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.w3schools.com", pageTitle = "W3Schools", visitTime = "08:31" });
            bst.Insert(new q2_HistoryEntry { url = "https://leetcode.com", pageTitle = "LeetCode", visitTime = "08:45" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.reddit.com", pageTitle = "Reddit", visitTime = "09:00" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.youtube.com", pageTitle = "YouTube", visitTime = "09:15" });
            bst.Insert(new q2_HistoryEntry { url = "https://www.codewars.com", pageTitle = "Codewars", visitTime = "09:45" });
        

            bst.Height();
            bst.Delete("https://www.github.com");
            Console.WriteLine("Search Result: " + bst.Search("https://www.google.com"));
            Console.WriteLine("In-Order Traversal:");
            bst.InOrder();

        }
    }
}
