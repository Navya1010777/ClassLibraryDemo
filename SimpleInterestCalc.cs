namespace ClassLibraryDemo
{
    public class SimpleInterestCalc
    {
        public SimpleInterestCalc() { }

        public double SimpleInterest(double principal, double rate, double years)
        {
            double simpleInterest = (principal * rate * years) / 100;
            return simpleInterest;
        }

    }
}
