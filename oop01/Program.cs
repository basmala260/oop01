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

            #region question2
            /*
             * a) 1)fields are public 
             *    2)there are no public set mrthod to validate data 
             *    3)there are no public get mrthod to retrive wanteddata only
             *    
             * b) 1)don't let anyone access data (by private fields)
             *    2)control any update ( public get,set)
             *    3)apply my validation on any update (validation on set method)
             */
            #endregion
        }
    }
}
