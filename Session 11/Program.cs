namespace Session_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P1 Q1

            /*
             * Abstraction is to create a class that contains only how to concrete class looks like something like a contract (used to decrease coupling)
             * encapsulation is to hide the data and the implementation
             * 
             * example:
             * encapsulation used to manage where the data accessed like properties and functions in a class
             * abstraction used to create a class like a contract like the interface but can have properties and contractor in it
             */
            #endregion
            #region P1 Q2
           
            /*
             * Abstract class can have both abstract and non-abstract members, can have constructors, can have access modifiers, can have fields and cant be used for multiple inheritance
             * 
             * Interface can only have abstract members, can be used in multiple implementations
             * 
             * If i need multiple inheritance i will use interface but if i need to share some implementation between classes i will use abstract class
             */
            #endregion
            #region P1 Q3
            /*
             * 
             */
            /*
             * a) No we cant because Appliance is an abstract class (cant create instance of it)
             * 
             * b) 
             *      PowerConsumption() -> abstract method (must be implemented in the concrete class)
             *      Status() -> Virtual method and already have implementation but can be overridden in the concrete class if needed
             *      Label() -> Concrete method (implemented) - its implementation is shared between all child classes and cant be overridden
             * 
             * c) it will return -> Standby (because the default implementation of it in the parent class is Standby and its not overridden)
             */
            #endregion
            #region P1 Q4
            /*
             * a) 
             * partial class is a class that can be split into multiple files and the compiler will combine them into one class during compilation
             * its used to split very large classes into multiple files or with auto generated code to separate the auto generated code from the user code
             * - user may split it to add related parts of the class in different files to make it more organized
             */

            /* b) 
            * partial method is a method that can be declared in a partial class and its implementation can be provided in another part of the partial class or it can be left without implementation (the compiler will ignore it if its not implemented)
            * - the Compiler will Ignore it
            */

            /* c) 
            * extension method is used to add new methods to an existing type without modifying the original type (file)
            * 
            * rules of extension method:
            * 1. must be defined in a static class
            * 2. must be a static method
            * 3. the first parameter must have the "this" modifier followed by the type that we want to extend
            */

            /* d)
             * Log: result = 20
             * 20.00
             */
            #endregion
        }
    }
}
