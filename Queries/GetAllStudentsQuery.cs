using MediatR;
using StudentManagementSystemUsingCQRS.Models;

namespace StudentManagementSystemUsingCQRS.Queries
{
    public record GetAllStudentsQuery() : IRequest<IEnumerable<Student>>;
    

    
    
    
}
