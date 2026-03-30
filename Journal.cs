using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace work
{
    internal class Journal<T> where T : IJournalEntry
    {
        private List<T> entries = new List<T>();

        public void Add(T entry)
        {
            entries.Add(entry);
        }
        public IEnumerable<T> GetAll()
        {
            return entries.AsReadOnly();
        }
        public void SaveToFile(string path)
        {
            var lines = entries.Select(e => e.ToLogLine()).ToList();
            File.WriteAllLines(path, lines);
        }
    }
}
