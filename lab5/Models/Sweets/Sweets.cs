namespace NewYearGiftProject.Models.Sweets
{
    public class ChocolateCandy : Sweet
    {
        public double CocoaPercentage { get; private set; }

        public ChocolateCandy(string name, double weight, double sugarContent, double cocoaPercentage)
            : base(name, weight, sugarContent)
        {
            CocoaPercentage = cocoaPercentage;
        }

        public override string GetDetails() =>
            $"Шоколадная конфета '{Name}' (Какао: {CocoaPercentage}%, Вес: {Weight}г, Сахар: {SugarContent}г)";
    }
}