using Microsoft.EntityFrameworkCore;
using Mvc_codefirst.Models;

namespace Mvc_codefirst.data
{
    public class employeecontext :DbContext
    {

      public employeecontext(DbContextOptions<employeecontext> options) : 
            base(options)
        {


        }

        public DbSet<Employee> Employees { get; set; }  
    }
}
