namespace NewYearGiftProject.Models
{
    public abstract class Sweet
    {
        public string Name { get; protected set; }
        public double Weight { get; protected set; }
        public double SugarContent { get; protected set; }

        protected Sweet(string name, double weight, double sugarContent)
        {
            Name = name;
            Weight = weight;
            SugarContent = sugarContent;
        }

        public abstract string GetDetails();
    }
}