using MediatR;
namespace StudentManagementSystemUsingCQRS.Commands.DeleteStudent
{
    public record DeleteStudentCommand(int id) : IRequest<int>
    {
    }
}
