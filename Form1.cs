using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DataFusion.Core.Models;

namespace DataFusion.Core.Services
{
    public class FileReaderService
    {
        public List<DataItem> ReadTxt(string path)
        {
            var items = new List<DataItem>();
            var lines = File.ReadAllLines(path);

            int id = 1;
            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts.Length >= 3)
                {
                    double value = 0;
                    double.TryParse(parts.Length >= 4 ? parts[3].Trim() : parts[2].Trim(),
                        NumberStyles.Any, CultureInfo.InvariantCulture, out value);

                    var item = new DataItem
                    {
                        Id = id,
                        Name = parts.Length >= 4 ? parts[1].Trim() : parts[0].Trim(),
                        Category = parts.Length >= 4 ? parts[2].Trim() : parts[1].Trim(),
                        Value = value,
                        Source = "TXT"
                    };

                    items.Add(item);
                    id++;
                }
            }

            return items;
        }
    }
}
