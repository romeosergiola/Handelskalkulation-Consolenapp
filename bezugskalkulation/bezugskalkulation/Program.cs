using System;

namespace bezugskalkulation_1
{
    class Program
    {
        static void Zentrieren(string text)
        {
            int windowWidth = Console.WindowWidth;
            int left = (windowWidth - text.Length) / 2;
            Console.SetCursorPosition(left, Console.CursorTop);
            Console.WriteLine(text);
        }


        static void Main(string[] args)
        {
            Zentrieren("----> HANDELSKALKULATION II <----");
            Console.WriteLine();
            while (true)
            {
                Console.Write("Wähle eine Kalkulationsart (Bezugs- oder Verkaufskalkulation): ");
                string chooseTheType = Console.ReadLine();
                Console.WriteLine();


                if (chooseTheType.ToLower() == "bezugskalkulation")
                {
                    float listeneinkaufspreis;
                    float lieferrabatt;
                    float lieferskonto;
                    float bezugskosten;

                    while (true)
                    {
                        try
                        {
                            
                            Console.Write("Listeneinkaufspreis in EUR: ");
                            string eingabe1 = Console.ReadLine();
                            listeneinkaufspreis = float.Parse(eingabe1);

                        }
                        catch(FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while(true)
                    {
                        try
                        {
                            
                            Console.Write("Lieferrabatt in %: ");
                            string eingabe2 = Console.ReadLine();
                            lieferrabatt = float.Parse(eingabe2);
                        }
                        catch(FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while (true)
                    {
                        try
                        {
                            
                            Console.Write("Lieferskonto in %: ");
                            string eingabe3 = Console.ReadLine();
                            lieferskonto = float.Parse(eingabe3);
                        }
                        catch(FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while(true)
                    {
                        try
                        {
                            
                            Console.Write("Bezugskosten in EUR: ");
                            string eingabe4 = Console.ReadLine();
                            bezugskosten = float.Parse(eingabe4);
                        }
                        catch(FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }


                    Bezugskalkulation first = new Bezugskalkulation(
                        listeneinkaufspreis,
                        lieferrabatt,
                        lieferskonto,
                        bezugskosten);

                    Console.WriteLine("-----------------------------");
                    first.Zieleinkaufspreis();
                    first.Bareinkaufspreis();
                    first.Bezugspreis();

                    Console.WriteLine();
                    Console.Write("Willst du weitermachen? ( ja/nein ): ");
                    string weitermachen = Console.ReadLine();
                    Console.WriteLine();

                    if (weitermachen.ToLower() == "ja")
                    {
                        continue;
                    } else
                    {
                        Console.WriteLine("Bis bald :-)");
                        break;
                    }


                } 


                else if(chooseTheType.ToLower() == "verkaufskalkulation")
                {
                    float bezugspreis;
                    float handlungskosten;
                    float gewinnzuschlag;
                    float kundenskonto;
                    float kundenrabatt;
                    float umsatzsteuer;

                    while (true)
                    {
                        try
                        {
                            Console.Write("Bezugspreis in EUR: ");
                            string eingabe1 = Console.ReadLine();
                            bezugspreis = float.Parse(eingabe1);

                        }
                        catch(FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while (true)
                    {
                        try
                        {

                            Console.Write("Handlungskosten in %: ");
                            string eingabe2 = Console.ReadLine();
                            handlungskosten = float.Parse(eingabe2);


                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while (true)
                    {
                        try
                        {
                            Console.Write("Gewinnzuschlag in %: ");
                            string eingabe3 = Console.ReadLine();
                            gewinnzuschlag = float.Parse(eingabe3);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while (true)
                    {
                        try
                        {
                            Console.Write("Kundenskonto in %: ");
                            string eingabe4 = Console.ReadLine();
                            kundenskonto = float.Parse(eingabe4);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }


                    while (true)
                    {
                        try
                        {
                            Console.Write("Kundenrabatt in %: ");
                            string eingabe5 = Console.ReadLine();
                            kundenrabatt = float.Parse(eingabe5);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                    }

                    while (true)
                    {
                        try
                        {
                            Console.Write("Umsatzsteuer in %: ");
                            string eingabe6 = Console.ReadLine();
                            umsatzsteuer = float.Parse(eingabe6);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Ungültige Eingabe!!!");
                            Console.WriteLine();
                            continue;
                        }
                        break;
                        
                    }

                    Verkaufskalkulation second = new Verkaufskalkulation(
                        handlungskosten, 
                        gewinnzuschlag, 
                        kundenskonto, 
                        kundenrabatt,
                        umsatzsteuer, 
                        bezugspreis);

                    Console.WriteLine("-----------------------------");
                    second.Selbstkostenpreis();
                    second.Barverkaufspreis();
                    second.Zielverkaufspreis();
                    second.Nettolistenverkaufspreis();
                    second.Bruttolistenverkaufspreis();

                    Console.WriteLine();
                    Console.Write("Willst du weitermachen? ( ja/nein ): ");
                    string weitermachen = Console.ReadLine();
                    Console.WriteLine();

                    if (weitermachen.ToLower() == "ja")
                    {
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Bis bald :-)");
                        break;
                    }


                }


            }
            Console.ReadKey();
        }
    }

    class Bezugskalkulation
    {
        public float Listeneinkaufspreis { get; set;}
        public float Lieferrabatt { get; set; }
        public float Lieferskonto { get; set; }
        public float Bezugskosten { get; set; }

        public float zieleinkaufspreis { get; set; }
        public float bareinkaufspreis { get; set; }
        public float bezugspreis { get; set; }

        public Bezugskalkulation(float listeneinkaufspreis, float lieferrabatt, float lieferskonto, float bezugskosten)
        {
            Listeneinkaufspreis = listeneinkaufspreis;
            Lieferrabatt = lieferrabatt;
            Lieferskonto = lieferskonto;
            Bezugskosten = bezugskosten;

        }

        public void Zieleinkaufspreis()
        {
            zieleinkaufspreis = Listeneinkaufspreis - (Listeneinkaufspreis * Lieferrabatt / 100);
            Console.WriteLine("Zieleinkaufspreis: " + Math.Round(zieleinkaufspreis, 2) + " EUR");
        }

        public void Bareinkaufspreis()
        {
            bareinkaufspreis = zieleinkaufspreis - (zieleinkaufspreis * Lieferskonto / 100);
            Console.WriteLine("Bareinkaufspreis: " + Math.Round(bareinkaufspreis, 2) + " EUR");
        }

        public void Bezugspreis()
        {
            bezugspreis = bareinkaufspreis + Bezugskosten;
            Console.WriteLine("Bezugspreis: " + Math.Round(bezugspreis, 2) + " EUR");
        }
    }

    class Verkaufskalkulation
    {
        public float Bezugspreis { get; set; }
        public float Handlungskosten { get; set; }
        public float Gewinnzuschlag { get; set; }
        public float Kundenskonto { get; set; }
        public float Kundenrabatt { get; set; }
        public float Umsatzsteuer { get; set; }

        public float selbstkostenpreis { get; set; }
        public float barverkaufspreis { get; set; }
        public float zielverkaufspreis { get; set; }
        public float nettolistenverkaufspreis { get; set; }
        public float bruttolistenverkaufspreis { get; set; }

        public Verkaufskalkulation(float handlungskosten, float gewinnzuschlag, float kundenskonto, float kundenrabatt, float umsatzsteuer, float bezugspreis)
        {
            Handlungskosten = handlungskosten;
            Gewinnzuschlag = gewinnzuschlag;
            Kundenskonto = kundenskonto;
            Kundenrabatt = kundenrabatt;
            Umsatzsteuer = umsatzsteuer;
            Bezugspreis = bezugspreis;
        }

        public void Selbstkostenpreis()
        {
            selbstkostenpreis = Bezugspreis + (Bezugspreis * Handlungskosten / 100);
            Console.WriteLine("Selbstkostenpreis: " + Math.Round(selbstkostenpreis, 2) + " EUR");
        }
        public void Barverkaufspreis()
        {
            barverkaufspreis = selbstkostenpreis + (selbstkostenpreis * Gewinnzuschlag / 100);
            Console.WriteLine("Barverkaufspreis: " + Math.Round(barverkaufspreis, 2) + " EUR");
        }
        public void Zielverkaufspreis()
        {
            zielverkaufspreis = barverkaufspreis + (barverkaufspreis * Kundenskonto / (100 - Kundenskonto));
            Console.WriteLine("Zielverkaufspreis: " + Math.Round(zielverkaufspreis, 2) + " EUR");
        }
        public void Nettolistenverkaufspreis()
        {
            nettolistenverkaufspreis = zielverkaufspreis + (zielverkaufspreis * Kundenrabatt / (100 - Kundenrabatt));
            Console.WriteLine("Nettolistenverkaufpreis: " + Math.Round(nettolistenverkaufspreis, 2) + " EUR");
        }
        public void Bruttolistenverkaufspreis()
        {
            bruttolistenverkaufspreis = nettolistenverkaufspreis + (nettolistenverkaufspreis * Umsatzsteuer / 100);
            Console.WriteLine("Bruttolistenverkaufspreis: " + Math.Round(bruttolistenverkaufspreis, 2) + " EUR");
        }

    }
}
