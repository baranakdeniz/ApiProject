namespace ApiProject.WebApi.Entities
{
    public class RestaurantTable
    {
        public int RestaurantTableID { get; set; }
        public string TableName { get; set; } // "Masa 1", "Masa 2" 
        public int Capacity { get; set; }
        public bool Status { get; set; } // O anki anlık durumu (Admin eleyle değiştirecek)
    }
}
