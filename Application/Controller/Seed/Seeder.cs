using Microsoft.EntityFrameworkCore;
using api_generic.Infrastructure.Persistence;
using api_generic.Domain.Entities;
using api_generic.Infrastructure.Services;


using BCrypt.Net;
namespace api_generic.seeder
{
    public class Seeder
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;
        public Seeder(AppDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<bool> Run()
        {
            // Clear existing data
            _context.Roles.RemoveRange(_context.Roles);
            _context.Users.RemoveRange(_context.Users);
            await _context.SaveChangesAsync();



            // Lista de roles disponibles
            List<string> roles = new List<string>
            {
                AppStrings.SuperAdmin,
                AppStrings.DepartmentAdmin,
                AppStrings.Editor,
                AppStrings.Viewer,
                AppStrings.Guest,
                AppStrings.User,
                AppStrings.Admin,
            };

            // Lista de departamentos disponibles
            List<string> departments = new List<string>
            {
                AppStrings.DgAdministracion,
                AppStrings.DgEgreso,
                AppStrings.DgIngreso,
                AppStrings.DgCuentaUnica,
                AppStrings.DgTecnologiaInformacion,
                AppStrings.DgPlanificacionAnalisisFinanciero,
                AppStrings.DgRecursosHumanos,
                AppStrings.DgInversionesYValores,
                AppStrings.DgConsultoriaJuridica,
            };

            // Lista de cargos disponibles
            List<string> positions = new List<string>
            {
                AppStrings.Coordinador,
                AppStrings.DirectorGeneral,
                AppStrings.DirectorLinea,
                AppStrings.Asistente,
                AppStrings.Analista,
                AppStrings.Asesor,
                AppStrings.Consultor,
                AppStrings.Hp,
                AppStrings.Otro,
            };



            List<User> users = new List<User>
            {
                 
                new User {
                    Email = "daniel@gmail.com",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "daniel quintero",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                //******************************************************/
                new User{
                    Email = "darchi@gmail.com",
                    Password =  _passwordService.Hash("123456"),
                    Name = "darchi darchi",
                    Department = AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role = AppStrings.User,
                    Position = AppStrings.Analista,
                },
                 new User {
                    Email = "adrian@gmail.com",
                    Password =   _passwordService.Hash("123456"),
                    Name =  "adrian adrian",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Coordinador
                },
                new User {
                    Email = "crnoguera@ont.gob.ve",
                    Password =   _passwordService.Hash("123456"),
                    Name =  "carlos noguera",
                    Department =  AppStrings.DgTecnologiaInformacion,
                    Role =  AppStrings.SuperAdmin,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "nelson@gmail.com",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Nelson Arenas",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Coordinador
                },
                new User {
                    Email = "kalmanza@ont.gob.ve",
                    Password =   _passwordService.Hash("123456"),
                    Name =  "Keila Almanza",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "dsoto@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Darchy Soto",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "cmadriz@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Carlos Madriz",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.DirectorGeneral
                },
                new User {
                    Email = "hcolmenarez@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Henry Colmenarez",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.DirectorLinea
                },
                new User {
                    Email = "lsanchez@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Luisa Sanchez",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista

                },
                new User {
                    Email = "dnleon@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Duaving Leon",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista

                },
                new User {
                    Email = "mbarreto@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Maria Barreto",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "vdiaz@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "Victor Diaz",
                    Department =  AppStrings.DgPlanificacionAnalisisFinanciero,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista

                },
                new User {
                    Email = "mcardenas@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "moises cardenas",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
 
                },
                new User {
                    Email = "ycastillo@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "yasmin castillo",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "emoreno@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "eilen moreno",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "aegreso@gmail.com",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "alberth egreso",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                },
                new User {
                    Email = "arodriguez@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "adrián rodriguez",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Coordinador
                },
                new User {
                    Email = "gmarcano@ont.gob.ve",
                    Password =  _passwordService.Hash("123456"),
                    Name =  "grecia marcano",
                    Department =  AppStrings.DgEgreso,
                    Role =  AppStrings.User,
                    Position =  AppStrings.Analista
                }
            };

            foreach (var user in users)
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }


            foreach (var rol in roles)
            {
                var _rol = new Role(rol);
                _context.Roles.AddRange(_rol);
                await _context.SaveChangesAsync();
            }

            return true;

            
        }
           
    }
}