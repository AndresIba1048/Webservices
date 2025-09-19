using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class Services
    {
        /// <summary>
        /// Registra una nueva persona
        /// </summary>
        /// <param name="Nombre">Nombre de la Persona</param>
        /// <param name="Apellido">Apellido de la Persona</param>
        /// <param name="Descripcion">Detalles al momento de registrar la persona</param>
        /// <returns>Identificador de la Persona</returns>
        public int RegistraPersona(string Nombre, string Apellido, string Descripcion)
        {
            PersonaManager personaManager = new PersonaManager();
            Persona ObjPersona = new Persona 
            {
                apellido = Apellido,
                nombre = Nombre,
                descripcion = Descripcion
            };
            return personaManager.InsetarPersona(ObjPersona);
        }
    }
}
