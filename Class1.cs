using System;

namespace MyLibrary
{
    [Serializable]
    public class Sluzhbovets
    {
        public int Id { get; set; }
        public string Prizvyshche { get; set; }
        public string Pidrozdil { get; set; }
        public string Posada { get; set; }
        public double Oklad { get; set; }

        public Sluzhbovets() { }

        public Sluzhbovets(int id, string prizvyshche, string pidrozdil, string posada, double oklad)
        {
            Id = id;
            Prizvyshche = prizvyshche;
            Pidrozdil = pidrozdil;
            Posada = posada;
            Oklad = oklad;
        }

        public override string ToString()
        {
            return $"{Id} {Prizvyshche} {Pidrozdil} {Posada} {Oklad}";
        }
    }
}
