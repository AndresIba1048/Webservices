using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PersonaManager
    {
        /// <summary>
        /// Regista un objeto persona
        /// </summary>
        /// <param name="ObjPersona">Datos de la persona</param>
        /// <returns>Devuelve el identificador de la persona</returns>
        public int InsetarPersona(Persona ObjPersona)
        {
           PruebaEntities BD = new PruebaEntities();
            int IdMax = 0;
            try 
            {
                IdMax = BD.Persona.Max(x => x.id);
            } catch { }
            
            ObjPersona.id = IdMax + 1;
            BD.Persona.Add(ObjPersona);
            BD.SaveChanges();
            return ObjPersona.id;
        }
    }
}
