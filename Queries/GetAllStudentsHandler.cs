using NuGet.Protocol.Plugins;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystemUsingCQRS.Models;
using StudentManagementSystemUsingCQRS.Data;


namespace StudentManagementSystemUsingCQRS.Queries
{
    public record GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, IEnumerable<Student>>
    {
        private readonly AppDbcontext _context;
        public GetAllStudentsHandler(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Students.AsNoTracking().ToListAsync(cancellationToken);
        }
    }
}
