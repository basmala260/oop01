namespace oop01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region question1
            ///*
            // * a)when copy value any update will happen in one variable (copied)
            // * because  DeliveryAddress is struct(valuettype)
            // * b)when copy reference any update will happen in two variable 
            // * because  Customer  is class(referencetype)
            // */
            //#endregion

            //#region question2
            ///*
            // * a) 1)fields are public 
            // *    2)there are no public set mrthod to validate data 
            // *    3)there are no public get mrthod to retrive wanteddata only
            // *    
            // * b) 1)don't let anyone access data (by private fields)
            // *    2)control any update ( public get,set)
            // *    3)apply my validation on any update (validation on set method)
            // */
            //#endregion

            //#region question1_pratical
            //DeliveryAddress address1 = new DeliveryAddress("alex","...",3);
            //DeliveryAddress address2 = address1;
            //address2.setCity("aswan");
            //Console.WriteLine("=====before comparison=====");
            //Console.WriteLine($"city is: {address1.ReturnCity()}");
            //Console.WriteLine("===================================");
            //Console.WriteLine("=====after comparison=====");
            //Console.WriteLine($"city is: {address2.ReturnCity()}");
            //#endregion

            DeliveryCenter obj = new DeliveryCenter();
            #region getdata
            int shipNumber = 1;

            do
            {
                Console.WriteLine($" enter data for Shipment :{shipNumber}");
                //====================================================
                string?code;
                do
                {
                    Console.WriteLine("Tracking Code: ");
                    code = Console.ReadLine();
                } while (code == null || code.Trim().Length == 0);
                //===================================================
                string?description;
                do
                {
                    Console.WriteLine("Description: ");
                    description = Console.ReadLine();
                } while (description == null || description.Trim().Length == 0);
                //=========================================================
                bool is_parsed;
                int weight;
                do
                {
                    Console.WriteLine("Weight: ");
                    is_parsed = int.TryParse(Console.ReadLine(), out weight);
                } while (!is_parsed || weight < 0);
                //====================================================
                decimal fee;
                bool parsed;
                do
                {
                    Console.WriteLine("Delivery Fee: ");
                    parsed = decimal.TryParse(Console.ReadLine(), out fee);
                } while (!parsed || fee < 0);
                //========================================================
                Console.WriteLine("City: ");
                string city = Console.ReadLine();

                Console.WriteLine("Street: ");
                string street = Console.ReadLine();

                Console.WriteLine("building number: ");
                bool Numberparsed = int.TryParse(Console.ReadLine(), out int buildingnumber);

                DeliveryAddress dest = new DeliveryAddress(city, street, buildingnumber);

                //=================================================

                Shipment shipment = new Shipment(code, description, weight, fee, dest);
                shipNumber++;
                obj.AddShipment(shipment);

            } while (shipNumber <= 3);

            #endregion

            #region printshipment
            for (int i = 0; i < 3; i++)
            {
                if (obj[i] != null)
                {
                    obj[i].PrintShipment();
                }
                else
                {
                    Console.WriteLine("array is empty");
                }
            }
            #endregion

            #region stringindexer

            Console.WriteLine("Enter a tracking code ");
            string?searchCode = Console.ReadLine();
            Shipment?WantedShipment=null;

            if (!string.IsNullOrWhiteSpace(searchCode))
            {
                WantedShipment= obj[searchCode];
            }

            if (WantedShipment!= null)
            {
                Console.WriteLine("Shipment  found");
                WantedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }
            #endregion

            #region structcopybehaviour

            DeliveryAddress address = new DeliveryAddress("cairo", "TahrirStreet", 15);
            DeliveryAddress CopiedAddress =address;
            address.setCity("alex");

            Console.WriteLine($"original address {address.ReturnCity}");
            Console.WriteLine($"copied address {CopiedAddress.ReturnCity}");

            #endregion


        }
    }
}
