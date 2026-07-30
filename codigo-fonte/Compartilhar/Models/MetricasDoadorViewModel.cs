namespace Compartilhar.Models
{
    public class MetricasDoadorViewModel
    {
        public Doador Doador { get; set; }
        public int TotalDoacoes { get; set; }
        public int TotalAtivas { get; set; }
        public int TotalAgendada { get; set; }
        public int TotalRetirada { get; set; }
        public int TotalExpirada { get; set; }
        public int TotalCancelada { get; set; }
        public decimal TaxaSucesso { get; set; }
        public int TotalDePessoas { get; set; }
        
        public Dictionary<string,int> DoacoesPorMes { get; set; }
        public Dictionary<int, int> DoacoesPorCategoria { get; set; }
        public Dictionary<int, string> CategoriaNomes { get; set; }

        public string ClasseTaxa => TaxaSucesso <= 50 ? "text-danger" :
                                    TaxaSucesso <= 70 ? "text-warning" : "text-success";

        public string LabelTaxa => TaxaSucesso <= 50 ? "Ruim!" :
                                   TaxaSucesso <= 70 ? "Bom!" : "Exelente!";


    }
}