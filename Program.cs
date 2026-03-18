using System;

namespace CustomerRegistration
{
    class Program
    {
        static void Main(string[] args)
        {
            float AmountPaid;

            Console.WriteLine("Inform name:");
            string var_Name = Console.ReadLine();

            Console.WriteLine("Inform address:");
            string var_Address = Console.ReadLine();

            Console.WriteLine("Natural person (n) or Legal person (l):");
            string var_Type = Console.ReadLine();

            if (var_Type == "n")
            {
                //-------Natural Person-------
                NaturalPerson np = new NaturalPerson();

                np.name = var_Name;
                np.address = var_Address;

                Console.WriteLine("Inform CPF:");
                np.cpf = Console.ReadLine();

                Console.WriteLine("Inform RG:");
                np.rg = Console.ReadLine();

                Console.WriteLine("Please provide the purchase amount:");
                AmountPaid = float.Parse(Console.ReadLine());

                np.PayTax(AmountPaid);

                Console.WriteLine("--------Natural Person--------");
                Console.WriteLine("Name: " + np.name);
                Console.WriteLine("Address: " + np.address);
                Console.WriteLine("CPF: " + np.cpf);
                Console.WriteLine("RG: " + np.rg);
                Console.WriteLine("Purchase value: " + np.value.ToString("C"));
                Console.WriteLine("Tax: " + np.TaxValue.ToString("C"));
                Console.WriteLine("Total: " + np.total.ToString("C"));
            }
            else if (var_Type == "l")
            {
                //-------Legal Person-------
                LegalPerson lp = new LegalPerson();

                lp.name = var_Name;
                lp.address = var_Address;

                Console.WriteLine("Inform CNPJ:");
                lp.cnpj = Console.ReadLine();

                Console.WriteLine("Inform IE:");
                lp.ie = Console.ReadLine();

                Console.WriteLine("Please provide the purchase amount:");
                AmountPaid = float.Parse(Console.ReadLine());

                lp.PayTax(AmountPaid);

                Console.WriteLine("--------Legal Person--------");
                Console.WriteLine("Name: " + lp.name);
                Console.WriteLine("Address: " + lp.address);
                Console.WriteLine("CNPJ: " + lp.cnpj);
                Console.WriteLine("IE: " + lp.ie);
                Console.WriteLine("Purchase value: " + lp.value.ToString("C"));
                Console.WriteLine("Tax: " + lp.TaxValue.ToString("C"));
                Console.WriteLine("Total: " + lp.total.ToString("C"));
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}