namespace PelosELaços.Models
{
    public class Evento
    {
        public string NomeEvento { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; } 

        public DateTime DataFim { get; set; }

        public int NumeroParticipantes { get; set; }

        public string LocalEvento { get; set; } = string.Empty;

        public decimal CustoPorParticipante { get; set; }

        public TimeSpan Duracao
        {
            get
            {
                return DataFim - DataInicio;
            }
        }

        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoPorParticipante;
            }
        }
    }
}