using EmployeeDataBaseManagement01.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace EmployeeDataBaseManagement01.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() :
        base("EmployeeMVC")

        {
        }
        public DbSet<Employee> Employees { get; set; }
    }
}