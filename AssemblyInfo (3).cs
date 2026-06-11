using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;

namespace DataFusion.Core.FileLoaders
{
    public class CsvLoader : IDataFileLoader
    {
        public List<DataItem> Load(string path)
        {
            var items = new List<DataItem>();

            if (!File.Exists(path))
                throw new FileNotFoundException("Archivo no encontrado.");

            var lines = File.ReadAllLines(path);

            int autoId = 1;
            // Saltar cabecera (empieza en 1)
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                if (parts.Length >= 4)
                {
                    int parsedId;
                    if (!int.TryParse(parts[0].Trim(), out parsedId))
                        parsedId = autoId;

                    double value = 0;
                    double.TryParse(parts[3].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out value);

                    items.Add(new DataItem
                    {
                        Id = parsedId,
                        Name = parts[1].Trim(),
                        Category = parts[2].Trim(),
                        Value = value,
                        Source = "CSV"
                    });
                    autoId++;
                }
            }

            return items;
        }
    }
}
