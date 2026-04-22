// Defines the namespace for this project.
namespace EmployeeInterfaceAssignment
{
    // Creates an interface named IQuittable.
    // Any class that uses this interface must include a Quit() method.
    public interface IQuittable
    {
        // Declares a method named Quit that does not return anything.
        void Quit();
    }
}