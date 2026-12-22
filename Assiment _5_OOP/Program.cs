namespace Assiment__5_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What happens when you assign one object variable to another object variable?
            //both refrence variable point to the same object at heap.

            //b) Does assigning one object to another create a new object? Explain.
            // No ,not create a new object the assigning do copy from reference 

            //c) What is the difference between copying an object and copying its reference?
            // copying an object => you create new object the same data
            //copying its reference => you point to the old object without create a new object
            #endregion

            #region Question2
            //a) What is a Shallow Copy?
            // create a new object and copy a value type field;
            //for reference type i create the ref only and both ref point to object

            //b) What is a Deep Copy?
            // create a new object and create a new reference for object
            // simply original and copy are independent

            //c) What happens to reference-type members when a Shallow Copy is created?
            // copy references not create two objects in the heap both ref point to the same object

            //d) What happens to reference-type members when a Deep Copy is created?
            // create a new ref point to a new object ,two copies independent

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // when we have value type safe , ref contain the ref => class person ,class address
            //if icreate it do the problem because donot there independent copy 
            #endregion

        }
    }
}
