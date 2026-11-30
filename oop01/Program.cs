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

            #region question1_pratical
            DeliveryAddress address1 = new DeliveryAddress("alex","...",3);
            DeliveryAddress address2 = address1;
            address2.setCity("aswan");
            Console.WriteLine("=====before comparison=====");
            Console.WriteLine($"city is: {address1.ReturnCity()}");
            Console.WriteLine("===================================");
            Console.WriteLine("=====after comparison=====");
            Console.WriteLine($"city is: {address2.ReturnCity()}");
            #endregion
        }
    }
}
