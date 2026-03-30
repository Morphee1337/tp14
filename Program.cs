using System;
using System.Collections.Generic;

namespace tp14
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Exercice 1
            Produit p1 = new Produit("A01", "Souris", 15.0);
            Console.WriteLine("Exercice 1 : ToString");
            Console.WriteLine(p1);
            Console.WriteLine(p1.ToString());
            Console.WriteLine();

            // Exercice 2
            Produit p2 = new Produit("A01", "Souris", 15.0);
            Console.WriteLine("Exercice 2 : Equals");
            Console.WriteLine($"p1.Equals(p2) => {p1.Equals(p2)}");
            Console.WriteLine($"p1 == p2 => {p1 == p2}");
            Console.WriteLine();

            // Exercice 3
            HashSet<Produit> panier = new HashSet<Produit>();
            panier.Add(p1);
            panier.Add(p2);
            Console.WriteLine("Exercice 3 : HashSet");
            Console.WriteLine($"panier.Count => {panier.Count}");
            Console.WriteLine();

            // Exercice 4
            Produit article = new ProduitPerissable("B05", "Lait", 15.0, 5);
            Console.WriteLine("Exercice 4 : GetType");
            Console.WriteLine(article.GetType());
            Console.WriteLine();

            // Exercice 5
            List<object> inventaire = new List<object> { 12, "Dépôt central", p1 };
            Console.WriteLine("Exercice 5 : Liste d'objets");
            foreach (object item in inventaire)
            {
                Console.WriteLine($"Type réel : {item.GetType().Name}");
                Console.WriteLine($"Description : {item}");

                if (item is Produit produit)
                {
                    Console.WriteLine($"Code article : {produit.GetCodeArticle()}");
                }

                Console.WriteLine();
            }
        }
    }

    internal class Produit
    {
        private readonly string codeArticle;
        private readonly string designation;
        private readonly double prix;

        public Produit(string code, string nom, double px)
        {
            codeArticle = code;
            designation = nom;
            prix = px;
        }

        public string GetCodeArticle()
        {
            return codeArticle;
        }

        public override string ToString()
        {
            return $"{GetType().Name} {{ codeArticle={codeArticle}, designation={designation}, prix={prix} }}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Produit autre)
            {
                return codeArticle == autre.codeArticle;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(codeArticle);
        }
    }

    internal class ProduitPerissable : Produit
    {
        private readonly int joursAvantPeremption;

        public ProduitPerissable(string c, string n, double p, int j)
            : base(c, n, p)
        {
            joursAvantPeremption = j;
        }

        public int GetJoursAvantPeremption()
        {
            return joursAvantPeremption;
        }
    }
}
