using System;
using System.Collections.Generic;
using System.Transactions;

namespace Gestion_Bancaire.Models
{
    public class Comptes
    {
        public string Id { get; set; }
        public string NumeroDeCompte { get; set; }
        public double Solde { get; set; }
        public TypeDeCompte Type { get; set; }
        public int? DureeDeblocage { get; set; }
        public List<Transaction> Transactions { get; }

        public Comptes(string numero, double solde, TypeDeCompte type, int? duree = null)
        {
            NumeroDeCompte = numero;
            Solde = solde;
            Type = type;
            DureeDeblocage = duree;
            Transactions = new List<Transaction>();
        }

        public bool IsCompteEpargne()
            => Type == TypeDeCompte.COMPTE_EPARGNE;

        public bool IsCompteCheque()
            => Type == TypeDeCompte.COMPTE_CHEQUE;

        public double GetFraisTransaction(double montant)
            => IsCompteCheque() ? montant * 0.8 : 0;

        public override string ToString()
        {
            var info = $"Num: {NumeroDeCompte}, Type: {Type}, Solde: {Solde}";

            if (DureeDeblocage != null)
                info += $", Durée blocage: {DureeDeblocage} mois";

            return info;
        }
    }
}
