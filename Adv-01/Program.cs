using System.Reflection.Metadata;

namespace Adv_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q&A
            #region Q1
            //What is a generic class? Why use generics?
            //Generic class allows you to use Type parameters to declare the generic class which allows u the specifi the type when creating an abject.
            //the usage of generics :
            //for type saftey: to detect errors during compiler time not runtime,
            //for better performance: which boxing and unboxin are avoided,
            //for resuability: write once ->use with many types,
            //and for cleaner code.
            #endregion

            #region Q2
            //Container<int> intcontainer = new Container<int>();
            //intcontainer.Add(25);
            //Console.WriteLine(intcontainer.Get());

            //Container<string> stringcontainer = new Container<string>();
            //stringcontainer.Add("ahmed");
            //Console.WriteLine(stringcontainer.Get());


            #endregion

            #region Q3
            //Q3:What are multiple type parameters? Write Pair<TKey, TValue >.
            //multiple type parametrer that a generic class can have more than one parameter wit different data type.



            //Pair<int, string> student = new Pair<int, string>(1, "Nancy");
            //student.Print();





            #endregion

            #region Q4
            //Q4: What is a generic method? Write Swap<T> method.
            //generic method: method can use type parameters which can be used with any type of data, it can be in a generic or non generic class.

            // static void Swap<T>(ref T first, ref  T second)
            //{
            //    T temp = first;
            //    first = second;
            //    second = temp;
            //}
            //int x = 5;
            //int y = 6;
            //Swap<int>(ref x, ref y);
            //Console.WriteLine(x);
            //Console.WriteLine(y);




            #endregion

            #region Q5
            // Write a generic method FindMax < T > that finds maximum value

            // static T FindMax<T>(T a, T b) where T : IComparable<T>
            // {
            //     if (a.CompareTo(b) > 0)

            //         return a;

            //     else
            //         return b;

            // }


            //int result =  FindMax<int>(20, 25);
            // Console.WriteLine(result);

            // double max = FindMax<double>(2.5, 4.5);
            // Console.WriteLine(max);

            // string maxstring = FindMax<string>("ahmed", "huda");
            // Console.WriteLine(maxstring);



            #endregion

            #region Q6
            //Q6: What is a generic interface? Write IRepository<T>
            // that any class can implement the generic interfce must specify the type arguments.

            //The struct constraint specifies that the Generic Type Parameter (T) must be a Value Type.
            //Container<int> numbers = new Container<int>();
            //numbers.Add(10);
            //Console.WriteLine(numbers.Get());

            // Container<string> name = new Container<string>();//invalid as only value typ are allowed




            #endregion

            #region Q7
            //Q8: What is the 'class' constraint? Write an example.
            //The class constraint specifies that the Generic Type Parameter (T) must be a Reference Type.
            //if we consider that we made Class Contatiner T where T : class

            //The struct constraint specifies that the Generic Type Parameter (T) must be a Value Type.
            //Container<int> numbers = new Container<int>(); /// Invalid as only reference Type are allowed
            //numbers.Add(10);
            //Console.WriteLine(numbers.Get());

            // Container<string> name = new Container<string>();//Valid


            #endregion

            #region Q8
            //Q9: What is the 'new()' constraint? Write an example.
            //The new() constraint specifies that the Generic Type Parameter (T) must have a public parameterless constructor.

            //Factory<Student> factory = new Factory<Student>();
            //Student stdudent = factory.Create();


            #endregion

            #region Q9
            //The interface constraint specifies that the Generic Type Parameter (T) must implement a specific interface.

            //static void PrintItem<T>(T item) where T : IPrintable
            //{
            //    item.Print();
            //}
            //Student student = new Student
            //{
            //    Name = "Nancy"
            //};

            //PrintItem(student);

            #endregion

            #region Q10
            //Q11: What is the base class constraint? Write an example.
            //The Base Class Constraint specifies that the Generic Type Parameter (T) must inherit from a specific base class.
            //static void Display<T>(T item) where T : Person
            //{
            //    Console.WriteLine(item.Id);
            //}
            //Student student = new Student
            //{
            //    Id = 1,
            //    Name = "Nancy"
            //};

            //Display(student);


            #endregion

            #region Q11
            //Multiple constrians
            //Factory<Student> factory = new Factory<Student>();

            //Student student = factory.Create();

            //student.Name = "Nancy";
            //student.Id = 10;

            //factory.Print(student);


            #endregion

            #region Q12

            //Q13: What does the 'default' keyword do in generics?
            //The default keyword returns the default value of a type.



            #endregion

            #region Q13
            //Q14: Write a SafeList<T> that returns default when the index is invalid.

            //SafeList<int> numbers = new SafeList<int>();

            //numbers.Add(10);
            //numbers.Add(20);
            //numbers.Add(30);

            //Console.WriteLine(numbers.Get(1));  
            //Console.WriteLine(numbers.Get(5));  
            //Console.WriteLine(numbers.Get(-1));

            //SafeList<string> names = new SafeList<string>();

            //names.Add("Nancy");

            //Console.WriteLine(names.Get(5)); //null


            #endregion

            #region Q14
            ///- Covariance: Allows assigning a generic type with a derived type to a generic type with a base type.
            /// out: Enables covariance in generic interfaces and delegates by allowing the type parameter to be used as a return type

            #endregion

            #region Q15
            /*
             Contravariance allows a generic type to use a less derived type (base class) instead of a more derived type (child class).

            The in keyword enables contravariance in generic interfaces and delegates. It allows the generic type parameter to be used as a method parameter (input), not as a return type.*/


            #endregion

            #region Q16
            //- Covariance (out): Allows using a more derived type (child class) instead of a less derived type (base class). It is used for output (return values).
            //-Contravariance(in): Allows using a less derived type(base class) instead of a more derived type(child class). It is used for input(method parameters).

            #endregion

            #region Q17
            //Static members in generic types are shared by all instances of the same closed constructed type, but each different type argument has its own separate copy.

            #endregion

            #region Q18
            //A class can inherit from a generic class by specifying a type argument for the generic type parameter.

            #endregion

            #region Q20
            //Cache<int, string> cache = new Cache<int, string>();

            //cache.Add(1, "Nancy", 5);
            //cache.Add(2, "Ahmed", 10);

            //Console.WriteLine(cache.Get(1));

            //Console.WriteLine(cache.Contains(2));

            //cache.Remove(1);

            //Console.WriteLine(cache.Contains(1));


            #endregion




            #endregion
        }
    }
}
