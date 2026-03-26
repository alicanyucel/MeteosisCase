using System.ComponentModel.DataAnnotations;

namespace SehirService.Models
{
    public class Sehir
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double? Data1 { get; set; }
        public double? Data2 { get; set; }
        public double? Data3 { get; set; }
        public double? Data4 { get; set; }
        public double? Data5 { get; set; }
        public double? Data6 { get; set; }
        public double? Data7 { get; set; }
        public double? Data8 { get; set; }
        public double? Data9 { get; set; }
        public double? Data10 { get; set; }

        public double[] ToArray()
        {
            return new double?[] { Data1, Data2, Data3, Data4, Data5, Data6, Data7, Data8, Data9, Data10 }
                .Where(d => d.HasValue)
                .Select(d => d!.Value)
                .ToArray();
        }
    }
}