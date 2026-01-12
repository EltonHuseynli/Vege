namespace Vege.Models
{
    public class Product:BaseModel
    {
        public string Name { get; set; }
        public string imageURL { get; set; }
        public int Price { get; set; }
    }
}
