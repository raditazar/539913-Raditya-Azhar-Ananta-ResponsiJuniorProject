using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _539913_responsi_junpro
{
    public abstract class Entitas
    {
        public int Id { get; set; }
        public abstract int Skor();
    }

    public class Developer : Entitas
    {
        private string nama = "";
        public string Nama
        {
            get => nama;
            set => nama = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Nama wajib diisi") : value.Trim();
        }
        public bool Kontrak { get; set; }
        public int Fitur { get; set; }
        public int Bug { get; set; }
        public int IdProyek { get; set; }
        public override int Skor() => 10 * Fitur - 5 * Bug;
    }

    public class Freelance : Developer
    {
        public override int Skor() => 100 * (1 - (2 * Bug) / (3 * Fitur));
    }

}
