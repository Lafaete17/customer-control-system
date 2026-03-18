namespace CustomerRegistration
{
    public class Customer
    {
        public string name { get; set; }
        public string address { get; set; }

        public float value { get; protected set; }
        public float TaxValue { get; protected set; }
        public float total { get; protected set; }

        public virtual void PayTax(float v)
        {
            this.value = v;
            this.TaxValue = this.value * 10 / 100;
            this.total = this.value + this.TaxValue;
        }
    }
}