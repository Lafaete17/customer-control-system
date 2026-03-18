namespace CustomerRegistration
{
    public class LegalPerson : Customer
    {
        public string cnpj {get; set;}
        public string ie {get; set;}

        public override void PayTax(float v)
        {
            this.value = v;
            this.TaxValue = this.value * 20 /100;
            this.total = this.value + this.TaxValue;

        }

    }
}