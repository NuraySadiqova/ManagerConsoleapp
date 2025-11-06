namespace ManagerConsoleApp
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}, Ad: {Name}, Qiymət: {Price} AZN";
        }
    }
}
